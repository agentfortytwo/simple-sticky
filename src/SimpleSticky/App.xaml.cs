using System.IO;
using System.Windows;
using System.Windows.Threading;
using SimpleSticky.Core;
using Forms = System.Windows.Forms;

namespace SimpleSticky;

public partial class App : System.Windows.Application
{
    private const string MutexName = "SimpleSticky.SingleInstance";
    private const string ShowEventName = "SimpleSticky.ShowOverview";

    private readonly Dictionary<Guid, StickyWindow> _windows = new();
    private JsonStore<AppData> _store = null!;
    private GlobalHotkey _hotkey = null!;
    private GlobalHotkey _clipboardHotkey = null!;
    private Forms.NotifyIcon? _tray;
    private OverviewWindow? _overview;
    private DispatcherTimer? _saveTimer;
    private DispatcherTimer? _trayClickTimer;
    private Mutex? _mutex;
    private EventWaitHandle? _showEvent;
    private bool _isFirstRun;

    public AppData Data { get; private set; } = new();
    public bool IsExiting { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var args = e.Args.Select(a => a.ToLowerInvariant()).ToHashSet();
        // Packaged (Store) builds are launched by the StartupTask without
        // arguments, so detect that activation kind as a background start too.
        var background = args.Contains("--background") ||
                         Autostart.LaunchedByStartupTask;

        // Single instance: a second launch just asks the first to show itself.
        _mutex = new Mutex(initiallyOwned: true, MutexName, out var isFirstInstance);
        if (!isFirstInstance)
        {
            try
            {
                using var existing = EventWaitHandle.OpenExisting(ShowEventName);
                existing.Set();
            }
            catch
            {
                // The first instance may still be starting up.
            }
            Shutdown();
            return;
        }

        _showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ShowEventName);
        ThreadPool.RegisterWaitForSingleObject(_showEvent, (_, _) =>
            Dispatcher.BeginInvoke(ShowOverview), null, Timeout.Infinite, false);

        var dataDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SimpleSticky");
        _store = new JsonStore<AppData>(Path.Combine(dataDirectory, "data.json"));
        _isFirstRun = !_store.Exists;
        Data = _store.Load();
        Data.Settings ??= new AppSettings();
        Data.Settings.Hotkey ??= new HotkeySettings();
        Data.Settings.ClipboardHotkey ??= new HotkeySettings
        {
            Key = "V",
            VirtualKey = 0x56
        };
        Data.Notes ??= new List<StickyNote>();

        _saveTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
        _saveTimer.Tick += (_, _) =>
        {
            _saveTimer.Stop();
            SaveNow();
        };

        _hotkey = new GlobalHotkey();
        _hotkey.Pressed += () => Dispatcher.BeginInvoke(() => CreateSticky());
        _hotkey.Register(Data.Settings.Hotkey);

        _clipboardHotkey = new GlobalHotkey(0x5354); // "ST"
        _clipboardHotkey.Pressed += () =>
            Dispatcher.BeginInvoke(() => CreateStickyFromClipboard());
        _clipboardHotkey.Register(Data.Settings.ClipboardHotkey);

        Autostart.Apply(Data.Settings.Autostart);
        CreateTrayIcon();

        if (_isFirstRun && Data.Notes.Count == 0)
        {
            var welcome = new StickyNote
            {
                Text = Strings.WelcomeText(Data.Settings.Hotkey.Display,
                    Data.Settings.ClipboardHotkey.Display),
                Left = SystemParameters.WorkArea.Width / 2 - 160,
                Top = SystemParameters.WorkArea.Height / 2 - 180,
                Width = 340,
                Height = 360
            };
            Data.Notes.Add(welcome);
            SaveNow();
            ShowSticky(welcome, focus: false);
            _tray?.ShowBalloonTip(4000, "Sticky42",
                Strings.TrayTip(Data.Settings.Hotkey.Display),
                Forms.ToolTipIcon.Info);
        }
        else
        {
            foreach (var note in Data.Notes.Where(n => n.IsVisible).ToList())
                ShowSticky(note, focus: false);

            // A manual launch should always show something; an autostart
            // launch with no visible stickies stays quietly in the tray.
            if (!background && _windows.Count == 0)
                ShowOverview();
        }

        if (args.Contains("--new"))
            CreateSticky();
        else if (args.Contains("--overview"))
            ShowOverview();
    }

    private void CreateTrayIcon()
    {
        var menu = new Forms.ContextMenuStrip();

        var newItem = new Forms.ToolStripMenuItem(
            $"{Strings.NewSticky}  ({Data.Settings.Hotkey.Display})");
        newItem.Click += (_, _) => Dispatcher.BeginInvoke(() => CreateSticky());
        menu.Items.Add(newItem);

        var clipboardItem = new Forms.ToolStripMenuItem(
            $"{Strings.NewStickyFromClipboard}  ({Data.Settings.ClipboardHotkey.Display})");
        clipboardItem.Click += (_, _) =>
            Dispatcher.BeginInvoke(() => CreateStickyFromClipboard());
        menu.Items.Add(clipboardItem);

        var overviewItem = new Forms.ToolStripMenuItem(Strings.AllStickies);
        overviewItem.Click += (_, _) => Dispatcher.BeginInvoke(ShowOverview);
        menu.Items.Add(overviewItem);

        var hideAllItem = new Forms.ToolStripMenuItem(Strings.HideAll);
        hideAllItem.Click += (_, _) => Dispatcher.BeginInvoke(HideAllStickies);
        menu.Items.Add(hideAllItem);

        var showAllItem = new Forms.ToolStripMenuItem(Strings.ShowAll);
        showAllItem.Click += (_, _) => Dispatcher.BeginInvoke(ShowAllStickies);
        menu.Items.Add(showAllItem);

        menu.Items.Add(new Forms.ToolStripSeparator());

        var aboutItem = new Forms.ToolStripMenuItem(Strings.About);
        aboutItem.Click += (_, _) => Dispatcher.BeginInvoke(ShowAbout);
        menu.Items.Add(aboutItem);

        var exitItem = new Forms.ToolStripMenuItem(Strings.Exit);
        exitItem.Click += (_, _) => Dispatcher.BeginInvoke(ExitApp);
        menu.Items.Add(exitItem);

        _tray = new Forms.NotifyIcon
        {
            Icon = IconFactory.CreateTrayIcon(),
            Text = "Sticky42",
            Visible = true,
            ContextMenuStrip = menu
        };
        // Single click creates a new sticky, double click opens the
        // overview. A short timer tells the two apart: the single-click
        // action only runs when no second click follows in time.
        _tray.MouseClick += (_, e) =>
        {
            if (e.Button != Forms.MouseButtons.Left)
                return;
            _trayClickTimer?.Stop();
            _trayClickTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(
                    Forms.SystemInformation.DoubleClickTime)
            };
            _trayClickTimer.Tick += (_, _) =>
            {
                _trayClickTimer?.Stop();
                CreateSticky();
            };
            _trayClickTimer.Start();
        };
        _tray.DoubleClick += (_, _) =>
        {
            _trayClickTimer?.Stop();
            Dispatcher.BeginInvoke(ShowOverview);
        };
    }

    public async void CreateStickyFromClipboard()
    {
        // First try the text selected in the foreground app (simulated
        // Ctrl+C, clipboard restored afterwards). When nothing is
        // selected, fall back to the current clipboard text.
        var text = await SelectionCapture.CaptureSelectedTextAsync();
        if (text is null)
        {
            try
            {
                if (System.Windows.Clipboard.ContainsText())
                    text = System.Windows.Clipboard.GetText();
            }
            catch
            {
                // The clipboard can be locked by another app; fall back to
                // an empty sticky instead of failing.
            }
        }
        CreateSticky(string.IsNullOrWhiteSpace(text) ? null : text);
    }

    public StickyWindow CreateSticky(string? initialText = null)
    {
        // Cascade new stickies so they don't stack exactly on top of each other.
        var offset = (Data.Notes.Count % 8) * 28;
        var note = new StickyNote
        {
            Text = initialText ?? string.Empty,
            Left = Math.Min(SystemParameters.WorkArea.Width - 360, 140 + offset),
            Top = Math.Min(SystemParameters.WorkArea.Height - 360, 120 + offset)
        };
        Data.Notes.Add(note);
        SaveNow();
        var window = ShowSticky(note, focus: true);
        RefreshOverview();
        return window;
    }

    public StickyWindow ShowSticky(StickyNote note, bool focus)
    {
        ClampToWorkArea(note);
        note.IsVisible = true;

        if (!_windows.TryGetValue(note.Id, out var window))
        {
            window = new StickyWindow(note);
            _windows[note.Id] = window;
        }

        if (!window.IsVisible)
            window.Show();
        if (focus)
            window.FocusEditor();
        else
            window.Activate();

        SaveSoon();
        RefreshOverview();
        return window;
    }

    public void HideSticky(StickyNote note)
    {
        note.IsVisible = false;
        if (_windows.TryGetValue(note.Id, out var window))
            window.Hide();
        SaveNow();
        RefreshOverview();
    }

    /// <summary>Hides every sticky without deleting anything.</summary>
    public void HideAllStickies()
    {
        foreach (var note in Data.Notes)
        {
            note.IsVisible = false;
            if (_windows.TryGetValue(note.Id, out var window))
                window.Hide();
        }
        SaveNow();
        RefreshOverview();
    }

    public void ShowAllStickies()
    {
        foreach (var note in Data.Notes.ToList())
            ShowSticky(note, focus: false);
        RefreshOverview();
    }

    public void ShowAbout()
    {
        var about = new AboutWindow();
        about.Show();
        about.Activate();
    }

    public void ConfirmDeleteSticky(StickyNote note, Window? anchor = null)
    {
        // Confirmation appears right over the sticky (or over the window
        // the delete was triggered from, e.g. the overview), never in the
        // middle of the screen.
        Window? owner = anchor;
        if (owner is null &&
            _windows.TryGetValue(note.Id, out var sticky) && sticky.IsVisible)
            owner = sticky;
        if (owner is null && _overview is { IsVisible: true })
            owner = _overview;

        if (owner is not null)
        {
            var dialog = new ConfirmDeleteWindow(owner);
            if (dialog.ShowDialog() != true)
                return;
        }
        else
        {
            var result = System.Windows.MessageBox.Show(
                Strings.DeleteConfirm, "Sticky42",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
                return;
        }

        Data.Notes.Remove(note);
        if (_windows.TryGetValue(note.Id, out var window))
        {
            _windows.Remove(note.Id);
            window.ForceClose = true;
            window.Close();
        }
        SaveNow();
        RefreshOverview();
    }

    public void ShowOverview()
    {
        _overview ??= new OverviewWindow();
        _overview.Refresh();
        if (!_overview.IsVisible)
            _overview.Show();
        _overview.Activate();
    }

    public void RefreshOverview()
    {
        if (_overview is { IsVisible: true })
            _overview.Refresh();
    }

    public bool TrySetHotkey(HotkeySettings candidate) =>
        TrySetHotkey(candidate, clipboard: false);

    public bool TrySetClipboardHotkey(HotkeySettings candidate) =>
        TrySetHotkey(candidate, clipboard: true);

    private bool TrySetHotkey(HotkeySettings candidate, bool clipboard)
    {
        // The two shortcuts must not collide with each other.
        var other = clipboard
            ? Data.Settings.Hotkey
            : Data.Settings.ClipboardHotkey;
        if (SameHotkey(candidate, other))
            return false;

        var hotkey = clipboard ? _clipboardHotkey : _hotkey;
        var previous = clipboard
            ? Data.Settings.ClipboardHotkey
            : Data.Settings.Hotkey;
        if (!hotkey.Register(candidate))
        {
            hotkey.Register(previous);
            return false;
        }
        if (clipboard)
            Data.Settings.ClipboardHotkey = candidate;
        else
            Data.Settings.Hotkey = candidate;
        SaveNow();
        CreateTrayIconRefresh();
        return true;
    }

    private static bool SameHotkey(HotkeySettings a, HotkeySettings b) =>
        a.Ctrl == b.Ctrl && a.Alt == b.Alt && a.Shift == b.Shift &&
        a.Win == b.Win && a.VirtualKey == b.VirtualKey;

    private void CreateTrayIconRefresh()
    {
        // Recreate the tray menu so it shows the new shortcut.
        if (_tray is null)
            return;
        _tray.Visible = false;
        _tray.Dispose();
        _tray = null;
        CreateTrayIcon();
    }

    public void SetAutostart(bool enabled)
    {
        Data.Settings.Autostart = enabled;
        Autostart.Apply(enabled);
        SaveNow();
    }

    public void SaveSoon()
    {
        if (_saveTimer is null)
            return;
        _saveTimer.Stop();
        _saveTimer.Start();
    }

    public void SaveNow()
    {
        try
        {
            _store?.Save(Data);
        }
        catch
        {
            // Retried on the next change / at exit; never crash while typing.
        }
    }

    public void ExitApp()
    {
        IsExiting = true;
        SaveNow();
        _hotkey?.Dispose();
        _clipboardHotkey?.Dispose();
        if (_tray is not null)
        {
            _tray.Visible = false;
            _tray.Dispose();
        }
        foreach (var window in _windows.Values.ToList())
            window.Close();
        _overview?.Close();
        Shutdown();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        SaveNow();
        _showEvent?.Dispose();
        _mutex?.Dispose();
        base.OnExit(e);
    }

    private static void ClampToWorkArea(StickyNote note)
    {
        var area = SystemParameters.VirtualScreenWidth > 0
            ? new Rect(SystemParameters.VirtualScreenLeft,
                       SystemParameters.VirtualScreenTop,
                       SystemParameters.VirtualScreenWidth,
                       SystemParameters.VirtualScreenHeight)
            : SystemParameters.WorkArea;

        note.Width = Math.Clamp(note.Width, 220, Math.Max(220, area.Width));
        note.Height = Math.Clamp(note.Height, 180, Math.Max(180, area.Height));
        note.Left = Math.Clamp(note.Left, area.Left, Math.Max(area.Left, area.Right - 80));
        note.Top = Math.Clamp(note.Top, area.Top, Math.Max(area.Top, area.Bottom - 60));
    }
}

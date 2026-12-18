using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using SimpleSticky.Core;

namespace SimpleSticky;

public partial class OverviewWindow : Window
{
    private bool _loading = true;

    public OverviewWindow()
    {
        InitializeComponent();
        TitleText.Text = Strings.AllStickies;
        NewButton.Content = "+  " + Strings.NewSticky;
        SearchPlaceholder.Text = Strings.Search;
        HotkeyLabel.Text = Strings.HotkeyLabel;
        HotkeyHint.Text = Strings.HotkeyHint;
        ClipboardHotkeyLabel.Text = Strings.ClipboardHotkeyLabel;
        ClipboardHotkeyHint.Text = Strings.HotkeyHint;
        AutostartBox.Content = Strings.Autostart;
        LocalOnlyText.Text = Strings.LocalOnly;
        ExitButton.Content = Strings.Exit;
        HideAllButton.Content = Strings.HideAll;
        ShowAllButton.Content = Strings.ShowAll;
        AboutButton.Content = Strings.About;
        _loading = false;
    }

    private static App App => (App)System.Windows.Application.Current;

    public void Refresh()
    {
        HotkeyBox.Text = App.Data.Settings.Hotkey.Display;
        ClipboardHotkeyBox.Text = App.Data.Settings.ClipboardHotkey.Display;
        _loading = true;
        AutostartBox.IsChecked = App.Data.Settings.Autostart;
        _loading = false;

        SearchPlaceholder.Visibility = string.IsNullOrEmpty(SearchBox.Text)
            ? Visibility.Visible
            : Visibility.Collapsed;

        var query = SearchBox.Text.Trim();
        var notes = App.Data.Notes
            .Where(n => query.Length == 0 ||
                        n.Text.Contains(query, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(n => n.UpdatedAt)
            .ToList();

        CardsPanel.Children.Clear();
        if (notes.Count == 0)
        {
            CardsPanel.Children.Add(new TextBlock
            {
                Text = App.Data.Notes.Count == 0 ? Strings.NoStickies : Strings.NoResults,
                Foreground = new SolidColorBrush(Color.FromRgb(0x8E, 0x8E, 0x93)),
                FontSize = 14,
                Margin = new Thickness(2, 10, 0, 0)
            });
            return;
        }

        foreach (var note in notes)
            CardsPanel.Children.Add(BuildCard(note));

        _ = SyncAutostartCheckBoxAsync();
    }

    /// <summary>
    /// In the Store version the real autostart state lives in Windows
    /// (StartupTask) and can differ from our setting, e.g. when the user
    /// disabled it in Task Manager. Reflect the actual state.
    /// </summary>
    private async Task SyncAutostartCheckBoxAsync()
    {
        var enabled = await Autostart.GetEnabledAsync();
        if (enabled is null || AutostartBox.IsChecked == enabled)
            return;
        _loading = true;
        AutostartBox.IsChecked = enabled;
        _loading = false;
    }

    private Border BuildCard(StickyNote note)
    {
        var color = NoteColors.Get(note.Color);
        var preview = string.IsNullOrWhiteSpace(note.Text)
            ? Strings.EmptyNote
            : note.Text.Trim();

        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(6) });
        grid.ColumnDefinitions.Add(new ColumnDefinition());
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var stripe = new Border
        {
            Background = NoteColors.Brush(color.Header),
            CornerRadius = new CornerRadius(10, 0, 0, 10)
        };
        Grid.SetColumn(stripe, 0);
        grid.Children.Add(stripe);

        var texts = new StackPanel { Margin = new Thickness(12, 10, 8, 10) };
        texts.Children.Add(new TextBlock
        {
            Text = preview,
            FontSize = 14,
            Foreground = new SolidColorBrush(Color.FromRgb(0x1C, 0x1C, 0x1E)),
            TextWrapping = TextWrapping.Wrap,
            MaxHeight = 62,
            TextTrimming = TextTrimming.CharacterEllipsis
        });
        texts.Children.Add(new TextBlock
        {
            Text = note.UpdatedAt.LocalDateTime.ToString("g") +
                   (note.IsVisible ? "  •  ●" : string.Empty),
            FontSize = 11,
            Foreground = new SolidColorBrush(Color.FromRgb(0x8E, 0x8E, 0x93)),
            Margin = new Thickness(0, 5, 0, 0)
        });
        Grid.SetColumn(texts, 1);
        grid.Children.Add(texts);

        var delete = new Button
        {
            Content = "🗑",
            ToolTip = Strings.Delete,
            Style = (Style)FindResource("IconButton"),
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, 6, 6, 0),
            Tag = note
        };
        delete.Click += (_, e) =>
        {
            e.Handled = true;
            App.ConfirmDeleteSticky(note, anchor: this);
        };
        Grid.SetColumn(delete, 2);
        grid.Children.Add(delete);

        var card = new Border
        {
            Background = Brushes.White,
            CornerRadius = new CornerRadius(10),
            BorderBrush = new SolidColorBrush(Color.FromRgb(0xE5, 0xE5, 0xEA)),
            BorderThickness = new Thickness(1),
            Margin = new Thickness(0, 0, 0, 10),
            Cursor = Cursors.Hand,
            Child = grid,
            Tag = note
        };
        card.MouseLeftButtonDown += (_, _) => App.ShowSticky(note, focus: true);
        return card;
    }

    private void NewButton_Click(object sender, RoutedEventArgs e) => App.CreateSticky();

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => Refresh();

    private void AutostartBox_Changed(object sender, RoutedEventArgs e)
    {
        if (_loading)
            return;
        App.SetAutostart(AutostartBox.IsChecked == true);
    }

    private void ExitButton_Click(object sender, RoutedEventArgs e) => App.ExitApp();

    private void HideAllButton_Click(object sender, RoutedEventArgs e) =>
        App.HideAllStickies();

    private void ShowAllButton_Click(object sender, RoutedEventArgs e) =>
        App.ShowAllStickies();

    private void AboutButton_Click(object sender, RoutedEventArgs e) =>
        App.ShowAbout();

    private void HotkeyBox_PreviewKeyDown(object sender, KeyEventArgs e) =>
        HandleHotkeyKeyDown(e, clipboard: false);

    private void ClipboardHotkeyBox_PreviewKeyDown(object sender, KeyEventArgs e) =>
        HandleHotkeyKeyDown(e, clipboard: true);

    private void HandleHotkeyKeyDown(KeyEventArgs e, bool clipboard)
    {
        e.Handled = true;
        var key = e.Key == Key.System ? e.SystemKey : e.Key;

        // Ignore presses of modifier keys alone.
        if (key is Key.LeftCtrl or Key.RightCtrl or Key.LeftAlt or Key.RightAlt
            or Key.LeftShift or Key.RightShift or Key.LWin or Key.RWin)
            return;

        var candidate = new HotkeySettings
        {
            Ctrl = Keyboard.Modifiers.HasFlag(ModifierKeys.Control),
            Alt = Keyboard.Modifiers.HasFlag(ModifierKeys.Alt),
            Shift = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift),
            Win = Keyboard.Modifiers.HasFlag(ModifierKeys.Windows),
            Key = key.ToString(),
            VirtualKey = KeyInterop.VirtualKeyFromKey(key)
        };

        if (!candidate.HasModifier || candidate.VirtualKey == 0)
        {
            HotkeyError.Text = Strings.HotkeyHint;
            HotkeyError.Visibility = Visibility.Visible;
            return;
        }

        var box = clipboard ? ClipboardHotkeyBox : HotkeyBox;
        var applied = clipboard
            ? App.TrySetClipboardHotkey(candidate)
            : App.TrySetHotkey(candidate);
        if (applied)
        {
            HotkeyError.Visibility = Visibility.Collapsed;
            box.Text = candidate.Display;
        }
        else
        {
            HotkeyError.Text = Strings.HotkeyTaken;
            HotkeyError.Visibility = Visibility.Visible;
            box.Text = (clipboard
                ? App.Data.Settings.ClipboardHotkey
                : App.Data.Settings.Hotkey).Display;
        }
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        // The app keeps running in the tray; quitting is explicit.
        if (!App.IsExiting)
        {
            e.Cancel = true;
            Hide();
        }
        base.OnClosing(e);
    }
}

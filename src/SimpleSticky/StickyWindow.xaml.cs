using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using SimpleSticky.Core;

namespace SimpleSticky;

public partial class StickyWindow : Window
{
    private bool _loading = true;

    public StickyWindow(StickyNote note)
    {
        Note = note;
        InitializeComponent();

        Left = note.Left;
        Top = note.Top;
        Width = Math.Max(MinWidth, note.Width);
        Height = Math.Max(MinHeight, note.Height);
        Topmost = note.AlwaysOnTop;

        Editor.Text = note.Text;
        Placeholder.Text = Strings.Placeholder;
        NewButton.ToolTip = Strings.NewSticky;
        ColorButton.ToolTip = Strings.Color;
        PinButton.ToolTip = Strings.AlwaysOnTop;
        HideButton.ToolTip = Strings.Hide;
        MinimizeButton.ToolTip = Strings.Hide;

        ApplyColor();
        RefreshLinks();
        UpdatePlaceholder();
        _loading = false;
    }

    public StickyNote Note { get; }

    /// <summary>Set when the note is deleted, so the window really closes.</summary>
    public bool ForceClose { get; set; }

    private static App App => (App)System.Windows.Application.Current;

    public void FocusEditor()
    {
        Activate();
        Editor.Focus();
        Editor.CaretIndex = Editor.Text.Length;
    }

    private void ApplyColor()
    {
        var color = NoteColors.Get(Note.Color);
        Root.Background = NoteColors.Brush(color.Background);
        Header.Background = NoteColors.Brush(color.Header);
        Editor.Foreground = NoteColors.Brush(color.Text);
        Editor.CaretBrush = NoteColors.Brush(color.Text);
        Placeholder.Foreground = NoteColors.Brush(color.Text);
        PinButton.Opacity = Note.AlwaysOnTop ? 1.0 : 0.45;
        PinButton.Foreground = NoteColors.Brush(color.Text);
        NewButton.Foreground = NoteColors.Brush(color.Text);
        ColorButton.Foreground = NoteColors.Brush(color.Text);
        MenuButton.Foreground = NoteColors.Brush(color.Text);
        HideButton.Foreground = NoteColors.Brush(color.Text);
        MinimizeButton.Foreground = NoteColors.Brush(color.Text);
    }

    private void UpdatePlaceholder() =>
        Placeholder.Visibility = string.IsNullOrEmpty(Editor.Text)
            ? Visibility.Visible
            : Visibility.Collapsed;

    private void RefreshLinks()
    {
        var links = LinkDetector.FindDistinct(Editor.Text);
        LinkList.Items.Clear();
        foreach (var link in links)
        {
            var button = new Button
            {
                Content = "↗ " + link.Display,
                ToolTip = link.Url,
                Tag = link.Url,
                Margin = new Thickness(0, 0, 6, 6),
                Padding = new Thickness(9, 3, 9, 4),
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = 12,
                Cursor = Cursors.Hand,
                Background = new SolidColorBrush(Color.FromArgb(0x22, 0, 0, 0)),
                Foreground = Editor.Foreground,
                BorderThickness = new Thickness(0)
            };
            button.Click += (_, _) => OpenUrl((string)button.Tag);
            LinkList.Items.Add(button);
        }
        LinkBar.Visibility = links.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    internal static void OpenUrl(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch
        {
            // A broken link should never take the app down.
        }
    }

    private void Editor_TextChanged(object sender, TextChangedEventArgs e)
    {
        UpdatePlaceholder();
        RefreshLinks();
        if (_loading)
            return;
        Note.Text = Editor.Text;
        Note.UpdatedAt = DateTimeOffset.Now;
        App.SaveSoon();
        App.RefreshOverview();
    }

    private void Editor_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (!Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
            return;

        var index = Editor.GetCharacterIndexFromPoint(e.GetPosition(Editor), true);
        var link = LinkDetector.FindAt(Editor.Text, index);
        if (link is not null)
        {
            OpenUrl(link.Url);
            e.Handled = true;
        }
    }

    private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
            DragMove();
    }

    private void NewButton_Click(object sender, RoutedEventArgs e) => App.CreateSticky();

    private void HideButton_Click(object sender, RoutedEventArgs e) => App.HideSticky(Note);

    private void DeleteButton_Click(object sender, RoutedEventArgs e) =>
        App.ConfirmDeleteSticky(Note);

    private void PinButton_Click(object sender, RoutedEventArgs e)
    {
        Note.AlwaysOnTop = !Note.AlwaysOnTop;
        Topmost = Note.AlwaysOnTop;
        ApplyColor();
        App.SaveSoon();
    }

    private void ColorButton_Click(object sender, RoutedEventArgs e)
    {
        var menu = new ContextMenu();
        foreach (var color in NoteColors.All)
        {
            var item = new MenuItem
            {
                Header = "●  " + Strings.ColorName(color.Key),
                Foreground = NoteColors.Brush(
                    color.Key == "Graphite" ? "#3A3A3C" : color.Header),
                Tag = color.Key
            };
            item.Click += (_, _) =>
            {
                Note.Color = (string)item.Tag;
                Note.UpdatedAt = DateTimeOffset.Now;
                ApplyColor();
                RefreshLinks();
                App.SaveSoon();
                App.RefreshOverview();
            };
            menu.Items.Add(item);
        }
        menu.PlacementTarget = ColorButton;
        menu.IsOpen = true;
    }

    private void MenuButton_Click(object sender, RoutedEventArgs e)
    {
        var menu = new ContextMenu();

        var overview = new MenuItem { Header = Strings.AllStickies };
        overview.Click += (_, _) => App.ShowOverview();
        menu.Items.Add(overview);

        var pin = new MenuItem
        {
            Header = Strings.AlwaysOnTop,
            IsCheckable = true,
            IsChecked = Note.AlwaysOnTop
        };
        pin.Click += (_, _) => PinButton_Click(sender, e);
        menu.Items.Add(pin);

        menu.Items.Add(new Separator());

        var hide = new MenuItem { Header = Strings.Hide };
        hide.Click += (_, _) => App.HideSticky(Note);
        menu.Items.Add(hide);

        var hideAll = new MenuItem { Header = Strings.HideAll };
        hideAll.Click += (_, _) => App.HideAllStickies();
        menu.Items.Add(hideAll);

        menu.Items.Add(new Separator());

        var delete = new MenuItem { Header = Strings.Delete };
        delete.Click += (_, _) => App.ConfirmDeleteSticky(Note);
        menu.Items.Add(delete);

        menu.PlacementTarget = MenuButton;
        menu.IsOpen = true;
    }

    private void ResizeGrip_DragDelta(object sender, DragDeltaEventArgs e)
    {
        Width = Math.Max(MinWidth, Width + e.HorizontalChange);
        Height = Math.Max(MinHeight, Height + e.VerticalChange);
    }

    protected override void OnLocationChanged(EventArgs e)
    {
        base.OnLocationChanged(e);
        if (_loading || WindowState != WindowState.Normal)
            return;
        Note.Left = Left;
        Note.Top = Top;
        App.SaveSoon();
    }

    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        if (_loading)
            return;
        Note.Width = Width;
        Note.Height = Height;
        App.SaveSoon();
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        // Closing a sticky only hides it. Deleting is always explicit,
        // except when the whole app is quitting.
        if (!App.IsExiting && !ForceClose)
        {
            e.Cancel = true;
            App.HideSticky(Note);
        }
        base.OnClosing(e);
    }
}

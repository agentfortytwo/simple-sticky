using System.Windows;

namespace SimpleSticky;

/// <summary>
/// Small delete confirmation that appears right over the sticky it belongs
/// to, instead of in the middle of the screen like a MessageBox.
/// </summary>
public partial class ConfirmDeleteWindow : Window
{
    public ConfirmDeleteWindow(Window owner)
    {
        InitializeComponent();
        MessageText.Text = Strings.DeleteConfirm;
        YesButton.Content = Strings.Yes;
        NoButton.Content = Strings.No;

        // Center over the sticky, clamped to the visible work area so the
        // dialog stays fully on screen even for stickies at the edge.
        var work = SystemParameters.WorkArea;
        Left = Math.Clamp(
            owner.Left + (owner.Width - Width) / 2,
            work.Left, Math.Max(work.Left, work.Right - Width));
        Top = Math.Clamp(
            owner.Top + 40,
            work.Top, Math.Max(work.Top, work.Bottom - 180));
    }

    private void YesButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }

    private void NoButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}

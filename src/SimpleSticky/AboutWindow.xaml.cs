using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Navigation;

namespace SimpleSticky;

public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
        Title = Strings.About;
        var version = Assembly.GetExecutingAssembly().GetName().Version;
        VersionText.Text = version is null
            ? string.Empty
            : $"Version {version.Major}.{version.Minor}.{version.Build}";
        AboutText.Text = Strings.AboutText;
        WebsiteRun.Text = $"{Strings.Website}: agentfortytwo.com";
        PrivacyRun.Text = Strings.PrivacyPolicy;
        SupportRun.Text = Strings.Support;
        CopyrightText.Text = Strings.Copyright;
    }

    private void Link_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri)
            {
                UseShellExecute = true
            });
        }
        catch
        {
            // A broken link should never take the app down.
        }
        e.Handled = true;
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
}

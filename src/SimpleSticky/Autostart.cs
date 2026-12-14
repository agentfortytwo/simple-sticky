using Microsoft.Win32;

namespace SimpleSticky;

/// <summary>
/// Per-user autostart via HKCU Run key — no admin rights required.
/// The --background flag tells the app it was started by Windows, so it
/// stays quietly in the tray instead of opening the overview.
/// </summary>
public static class Autostart
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "SimpleSticky";

    public static void Apply(bool enabled)
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(RunKey);
            if (key is null)
                return;

            if (enabled)
            {
                var exe = Environment.ProcessPath;
                if (!string.IsNullOrEmpty(exe))
                    key.SetValue(ValueName, $"\"{exe}\" --background");
            }
            else
            {
                key.DeleteValue(ValueName, throwOnMissingValue: false);
            }
        }
        catch
        {
            // Autostart is a convenience; never crash the app over it.
        }
    }
}

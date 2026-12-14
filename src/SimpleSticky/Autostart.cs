using System.Runtime.InteropServices;
using Microsoft.Win32;
using Windows.ApplicationModel;

namespace SimpleSticky;

/// <summary>
/// Autostart for both distribution channels:
/// - Unpackaged (installer/portable): per-user HKCU Run key, no admin rights.
///   The --background flag tells the app it was started by Windows, so it
///   stays quietly in the tray instead of opening the overview.
/// - Packaged (Microsoft Store MSIX): the StartupTask declared in the package
///   manifest. Registry writes are virtualized in a package and would not
///   reliably start the app, so the official API is used instead.
/// </summary>
public static class Autostart
{
    public const string StartupTaskId = "SimpleStickyStartup";

    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "SimpleSticky";
    private const int AppModelErrorNoPackage = 15700;

    public static bool IsPackaged
    {
        get
        {
            var length = 0;
            var result = GetCurrentPackageFullName(ref length, null);
            return result != AppModelErrorNoPackage;
        }
    }

    /// <summary>True when Windows launched us via the packaged StartupTask.</summary>
    public static bool LaunchedByStartupTask
    {
        get
        {
            if (!IsPackaged)
                return false;
            try
            {
                var args = AppInstance.GetActivatedEventArgs();
                return args?.Kind ==
                       Windows.ApplicationModel.Activation.ActivationKind.StartupTask;
            }
            catch
            {
                return false;
            }
        }
    }

    public static void Apply(bool enabled)
    {
        if (IsPackaged)
        {
            _ = ApplyPackagedAsync(enabled);
            return;
        }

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

    private static async Task ApplyPackagedAsync(bool enabled)
    {
        try
        {
            var task = await StartupTask.GetAsync(StartupTaskId);
            if (enabled)
            {
                // No-op if the user disabled it in Task Manager/Settings;
                // Windows intentionally does not let apps override that.
                await task.RequestEnableAsync();
            }
            else
            {
                task.Disable();
            }
        }
        catch
        {
            // See above: never crash over autostart.
        }
    }

    /// <summary>Actual autostart state, or null when it cannot be determined.</summary>
    public static async Task<bool?> GetEnabledAsync()
    {
        if (!IsPackaged)
            return null;
        try
        {
            var task = await StartupTask.GetAsync(StartupTaskId);
            return task.State is StartupTaskState.Enabled
                or StartupTaskState.EnabledByPolicy;
        }
        catch
        {
            return null;
        }
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetCurrentPackageFullName(
        ref int packageFullNameLength, char[]? packageFullName);
}

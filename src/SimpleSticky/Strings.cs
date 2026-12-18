namespace SimpleSticky;

/// <summary>All user-facing strings (English only).</summary>
public static class Strings
{
    public static string NewSticky => "New sticky";
    public static string NewStickyFromClipboard =>
        "New sticky from selection / clipboard";
    public static string Overview => "Overview";
    public static string AllStickies => "All stickies";
    public static string Search => "Search…";
    public static string NoStickies => "No stickies yet. Create your first one!";
    public static string NoResults => "No matches for this search.";
    public static string EmptyNote => "(empty)";
    public static string Placeholder =>
        "Just start typing… Links are detected automatically.";
    public static string Hide => "Hide";
    public static string Delete => "Delete";
    public static string DeleteConfirm => "Permanently delete this sticky?";
    public static string Yes => "Yes";
    public static string No => "No";
    public static string AlwaysOnTop => "Always on top";
    public static string Color => "Color";
    public static string Exit => "Quit Sticky42";
    public static string Autostart => "Start automatically with Windows";
    public static string HotkeyLabel => "Keyboard shortcut for a new sticky:";
    public static string HotkeyHint =>
        "Click the field and press the combination you want (with Ctrl, Alt or Win).";
    public static string ClipboardHotkeyLabel =>
        "Keyboard shortcut for a new sticky from selected text / clipboard:";
    public static string HotkeyTaken =>
        "This combination is already used by another program.";
    public static string LocalOnly => "All stickies stay locally on this PC.";
    public static string CtrlClickLink => "Ctrl + click opens the link";
    public static string TrayTip(string hotkey) =>
        $"Sticky42 is running in the background. {hotkey} creates a new sticky.";

    public static string WelcomeText(string hotkey, string clipboardHotkey) =>
        $"Welcome to Sticky42!\n\n• {hotkey} creates a new sticky anytime.\n• {clipboardHotkey} creates a sticky from selected text or the clipboard.\n• Just type text and links – links appear as buttons below.\n• The X only hides a sticky; deleting happens via the menu.\n• Everything stays saved until you delete it.";

    public static string HideAll => "Hide all stickies";
    public static string ShowAll => "Show all stickies";
    public static string About => "About Sticky42";
    public static string Website => "Website";
    public static string PrivacyPolicy => "Privacy policy";
    public static string Support => "Support";
    public static string Copyright =>
        "© 2026 AgentFortyTwo. All rights reserved.";
    public static string AboutText =>
        "Very simple sticky notes for Windows. No account, no cloud — " +
        "your stickies stay locally on this PC.";

    public static string ColorName(string key) => key;
}

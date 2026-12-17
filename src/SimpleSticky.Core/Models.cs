namespace SimpleSticky.Core;

public sealed class AppData
{
    public AppSettings Settings { get; set; } = new();
    public List<StickyNote> Notes { get; set; } = new();
}

public sealed class AppSettings
{
    public HotkeySettings Hotkey { get; set; } = new();
    public HotkeySettings ClipboardHotkey { get; set; } = new()
    {
        Key = "V",
        VirtualKey = 0x56
    };
    public bool Autostart { get; set; } = true;
}

public sealed class HotkeySettings
{
    public bool Ctrl { get; set; } = true;
    public bool Alt { get; set; } = true;
    public bool Shift { get; set; }
    public bool Win { get; set; }

    /// <summary>WPF Key enum name, e.g. "N".</summary>
    public string Key { get; set; } = "N";

    /// <summary>Win32 virtual-key code, e.g. 0x4E for N.</summary>
    public int VirtualKey { get; set; } = 0x4E;

    public string Display
    {
        get
        {
            var parts = new List<string>();
            if (Ctrl) parts.Add("Ctrl");
            if (Alt) parts.Add("Alt");
            if (Shift) parts.Add("Shift");
            if (Win) parts.Add("Win");
            parts.Add(Key);
            return string.Join(" + ", parts);
        }
    }

    public bool HasModifier => Ctrl || Alt || Win;

    public HotkeySettings Clone() => new()
    {
        Ctrl = Ctrl,
        Alt = Alt,
        Shift = Shift,
        Win = Win,
        Key = Key,
        VirtualKey = VirtualKey
    };
}

public sealed class StickyNote
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Text { get; set; } = string.Empty;
    public string Color { get; set; } = "Yellow";
    public double Left { get; set; } = 120;
    public double Top { get; set; } = 120;
    public double Width { get; set; } = 320;
    public double Height { get; set; } = 320;
    public bool IsVisible { get; set; } = true;
    public bool AlwaysOnTop { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.Now;
}

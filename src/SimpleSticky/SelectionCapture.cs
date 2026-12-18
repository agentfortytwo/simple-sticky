using System.Runtime.InteropServices;
using System.Windows;

namespace SimpleSticky;

/// <summary>
/// Grabs the text currently selected in the foreground app by simulating
/// Ctrl+C, then restores whatever was on the clipboard before, so the
/// user's clipboard is left untouched.
/// </summary>
public static class SelectionCapture
{
    private const ushort VkControl = 0x11;
    private const ushort VkMenu = 0x12; // Alt
    private const ushort VkShift = 0x10;
    private const ushort VkC = 0x43;
    private const uint KeyEventFKeyUp = 0x0002;
    private const uint InputKeyboard = 1;

    /// <summary>
    /// Returns the selected text, or null when nothing was selected or the
    /// foreground app did not react to the simulated copy.
    /// </summary>
    public static async Task<string?> CaptureSelectedTextAsync()
    {
        IDataObject? previous = null;
        uint sequenceBefore;
        try
        {
            previous = CloneClipboard();
            sequenceBefore = GetClipboardSequenceNumber();
        }
        catch
        {
            return null;
        }

        SendCopyKeystroke();

        // Give the foreground app a moment to place the selection on the
        // clipboard; a changed sequence number means it reacted.
        var changed = false;
        for (var i = 0; i < 10; i++)
        {
            await Task.Delay(50);
            if (GetClipboardSequenceNumber() != sequenceBefore)
            {
                changed = true;
                break;
            }
        }

        if (!changed)
            return null;

        string? text = null;
        try
        {
            if (Clipboard.ContainsText())
                text = Clipboard.GetText();
        }
        catch
        {
            // Locked clipboard: treat as no selection.
        }

        // Put the user's original clipboard content back.
        try
        {
            if (previous is not null)
                Clipboard.SetDataObject(previous, copy: true);
            else
                Clipboard.Clear();
        }
        catch
        {
            // Restoring is best effort; the captured text still counts.
        }

        return string.IsNullOrWhiteSpace(text) ? null : text;
    }

    private static IDataObject? CloneClipboard()
    {
        var source = Clipboard.GetDataObject();
        if (source is null)
            return null;

        var clone = new DataObject();
        var copied = false;
        foreach (var format in source.GetFormats(autoConvert: false))
        {
            try
            {
                var data = source.GetData(format, autoConvert: false);
                if (data is null)
                    continue;
                clone.SetData(format, data);
                copied = true;
            }
            catch
            {
                // Skip formats that cannot be read or cloned.
            }
        }
        return copied ? clone : null;
    }

    private static void SendCopyKeystroke()
    {
        // Release modifiers the user may still hold from the hotkey, then
        // send a clean Ctrl+C to the foreground app.
        var inputs = new[]
        {
            Key(VkMenu, up: true),
            Key(VkShift, up: true),
            Key(VkControl, up: false),
            Key(VkC, up: false),
            Key(VkC, up: true),
            Key(VkControl, up: true)
        };
        SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<Input>());
    }

    private static Input Key(ushort virtualKey, bool up) => new()
    {
        Type = InputKeyboard,
        Union = new InputUnion
        {
            Keyboard = new KeyboardInput
            {
                VirtualKey = virtualKey,
                Flags = up ? KeyEventFKeyUp : 0
            }
        }
    };

    [DllImport("user32.dll")]
    private static extern uint GetClipboardSequenceNumber();

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint SendInput(uint count, Input[] inputs, int size);

    [StructLayout(LayoutKind.Sequential)]
    private struct Input
    {
        public uint Type;
        public InputUnion Union;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct InputUnion
    {
        [FieldOffset(0)] public MouseInput Mouse;
        [FieldOffset(0)] public KeyboardInput Keyboard;
        [FieldOffset(0)] public HardwareInput Hardware;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MouseInput
    {
        public int X;
        public int Y;
        public uint MouseData;
        public uint Flags;
        public uint Time;
        public IntPtr ExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KeyboardInput
    {
        public ushort VirtualKey;
        public ushort ScanCode;
        public uint Flags;
        public uint Time;
        public IntPtr ExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct HardwareInput
    {
        public uint Message;
        public ushort ParamL;
        public ushort ParamH;
    }
}

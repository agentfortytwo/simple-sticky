using System.Runtime.InteropServices;
using System.Windows.Interop;
using SimpleSticky.Core;

namespace SimpleSticky;

/// <summary>Registers one system-wide hotkey via Win32 RegisterHotKey.</summary>
public sealed class GlobalHotkey : IDisposable
{
    private const int WmHotkey = 0x0312;
    private readonly int _hotkeyId;
    private const uint ModAlt = 0x0001;
    private const uint ModControl = 0x0002;
    private const uint ModShift = 0x0004;
    private const uint ModWin = 0x0008;
    private const uint ModNoRepeat = 0x4000;

    private HwndSource? _source;
    private bool _registered;

    public GlobalHotkey(int hotkeyId = 0x5353) // "SS"
    {
        _hotkeyId = hotkeyId;
    }

    public event Action? Pressed;

    public bool Register(HotkeySettings settings)
    {
        EnsureSource();
        Unregister();

        uint modifiers = ModNoRepeat;
        if (settings.Alt) modifiers |= ModAlt;
        if (settings.Ctrl) modifiers |= ModControl;
        if (settings.Shift) modifiers |= ModShift;
        if (settings.Win) modifiers |= ModWin;

        _registered = RegisterHotKey(_source!.Handle, _hotkeyId, modifiers,
            (uint)settings.VirtualKey);
        return _registered;
    }

    public void Unregister()
    {
        if (_registered && _source is not null)
            UnregisterHotKey(_source.Handle, _hotkeyId);
        _registered = false;
    }

    private void EnsureSource()
    {
        if (_source is not null)
            return;

        var parameters = new HwndSourceParameters("SimpleStickyHotkey")
        {
            Width = 0,
            Height = 0,
            WindowStyle = 0 // hidden message-only style window
        };
        _source = new HwndSource(parameters);
        _source.AddHook(WndProc);
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam,
        ref bool handled)
    {
        if (msg == WmHotkey && wParam.ToInt32() == _hotkeyId)
        {
            handled = true;
            Pressed?.Invoke();
        }
        return IntPtr.Zero;
    }

    public void Dispose()
    {
        Unregister();
        _source?.Dispose();
        _source = null;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id,
        uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
}

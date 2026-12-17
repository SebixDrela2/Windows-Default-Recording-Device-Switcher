using System.ComponentModel;
using System.Runtime.InteropServices;

namespace AudioSwitcher;

internal sealed class HotkeyWindow : NativeWindow, IDisposable
{
    private const int WM_HOTKEY = 0x0312;
    private const uint MOD_NOREPEAT = 0x4000;
    private const uint VK_FUNCTIONF7 = 0x76;
    private const int HotkeyId = 1;
    private bool _registered;

    public event EventHandler? HotkeyPressed;

    public HotkeyWindow()
    {
        CreateHandle(new CreateParams());

        _registered = Interop.RegisterHotKey(Handle, HotkeyId, MOD_NOREPEAT, VK_FUNCTIONF7);

        if (!_registered)
        {
            throw new Win32Exception(
                Marshal.GetLastWin32Error(),
                "Failed to register Function F7. Another application may already own this hotkey.");
        }
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg is WM_HOTKEY && m.WParam.ToInt32() == HotkeyId)
        {
            HotkeyPressed?.Invoke(this, EventArgs.Empty);
            return;
        }

        base.WndProc(ref m);
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _registered, false))
        {
            Interop.UnregisterHotKey(Handle, HotkeyId);
        }

        DestroyHandle();
    }
}
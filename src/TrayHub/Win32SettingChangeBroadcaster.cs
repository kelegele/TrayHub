using System.Runtime.InteropServices;

namespace TrayHub;

/// <summary>Win32 实现：SendMessageTimeout(HWND_BROADCAST, WM_SETTINGCHANGE, lParam=setting)。</summary>
public sealed class Win32SettingChangeBroadcaster : ISettingChangeBroadcaster
{
    private const uint HWND_BROADCAST = 0xFFFF;
    private const uint WM_SETTINGCHANGE = 0x001A;
    private const uint SMTO_ABORTIFHUNG = 0x0002;
    private const uint TimeoutMs = 1000;

    public void Broadcast(string setting)
    {
        SendMessageTimeout(new IntPtr(HWND_BROADCAST), WM_SETTINGCHANGE, IntPtr.Zero, setting, SMTO_ABORTIFHUNG, TimeoutMs, out _);
    }

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint msg, IntPtr wParam, string lParam, uint fuFlags, uint uTimeout, out IntPtr lpdwResult);
}

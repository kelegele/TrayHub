using System.Runtime.InteropServices;

namespace TrayHub;

/// <summary>Win32 实现：SendMessageTimeout(HWND_BROADCAST, WM_SETTINGCHANGE, lParam=setting)。</summary>
public sealed class Win32SettingChangeBroadcaster : ISettingChangeBroadcaster
{
    private const uint HWND_BROADCAST = 0xFFFF;
    private const uint WM_SETTINGCHANGE = 0x001A;
    private const uint SMTO_ABORTIFHUNG = 0x0002;
    private const uint TimeoutMs = 1000;

    // 广播消息被投递到各窗口队列后才会被处理，lParam 字符串必须存活到那时；
    // P/Invoke 的临时封送缓冲在调用返回时即释放，接收方读到的是已释放内存（会崩溃）。
    // 因此每个设置名只分配一次并常驻进程生命周期（几十字节，刻意不释放）。
    private readonly Dictionary<string, IntPtr> _lparams = new(StringComparer.Ordinal);

    public void Broadcast(string setting)
    {
        if (!_lparams.TryGetValue(setting, out var lParam))
        {
            lParam = Marshal.StringToHGlobalUni(setting);
            _lparams[setting] = lParam;
        }
        SendMessageTimeout(new IntPtr(HWND_BROADCAST), WM_SETTINGCHANGE, IntPtr.Zero, lParam, SMTO_ABORTIFHUNG, TimeoutMs, out _);
    }

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam, uint fuFlags, uint uTimeout, out IntPtr lpdwResult);
}

using TrayHub;
using TrayHub.Features;

namespace TrayHub;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();

        using var mutex = new Mutex(initiallyOwned: true, @"Global\TrayHub_SingleInstance", out var createdNew);
        if (!createdNew)
        {
            return; // 已有实例在运行：静默退出
        }

        var settings = new RegistryThemeSettings();
        var broadcaster = new Win32SettingChangeBroadcaster();
        ITrayFeature[] features = { new ThemeFeature(settings, broadcaster) };
        Application.Run(new TrayContext(features));
    }
}

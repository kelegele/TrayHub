using System.Reflection;
using TrayHub;
using TrayHub.Features;

namespace TrayHub;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        TraceLog.Write($"start v={Assembly.GetExecutingAssembly().GetName().Version}");
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            TraceLog.Exception("AppDomain.UnhandledException", (Exception)e.ExceptionObject);
        Application.ThreadException += (_, e) =>
            TraceLog.Exception("Application.ThreadException", e.Exception);
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();

        using var mutex = new Mutex(initiallyOwned: true, @"Global\TrayHub_SingleInstance", out var createdNew);
        TraceLog.Write($"mutex createdNew={createdNew}");
        if (!createdNew)
        {
            return; // 已有实例在运行：静默退出
        }

        var settings = new RegistryThemeSettings();
        var broadcaster = new Win32SettingChangeBroadcaster();
        ITrayFeature[] features = { new ThemeFeature(settings, broadcaster), new RgbFeature(), new GlobalSettingsFeature() };
        Application.Run(new TrayContext(features));
        TraceLog.Write("Application.Run RETURNED (message loop ended)");
    }
}

using System.Reflection;
using TrayHub;
using TrayHub.Features;

namespace TrayHub;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        TraceLog.Write($"start v={Assembly.GetExecutingAssembly().GetName().Version}");
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            TraceLog.Exception("AppDomain.UnhandledException", (Exception)e.ExceptionObject);
        Application.ThreadException += (_, e) =>
            TraceLog.Exception("Application.ThreadException", e.Exception);
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();

        // --menu-preview：钉住主菜单供截图审查（AutoClose=false，Esc 关闭；跳过互斥可共存）
        if (args.Any(a => a == "--menu-preview"))
        {
            TraceLog.Write("menu preview mode");
            ITrayFeature[] previewFeatures =
            {
                new ThemeFeature(new RegistryThemeSettings(), new Win32SettingChangeBroadcaster()),
                new RgbFeature { EnableAutomation = false },
                new GlobalSettingsFeature(),
            };
            var menu = TrayContext.BuildMenuFor(previewFeatures);
            menu.AutoClose = false;
            menu.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                {
                    TraceLog.Write("menu preview exit (esc)");
                    menu.Close();
                    Application.Exit();
                }
            };
            menu.Show(new Point(300, 200));
            Application.Run();
            return;
        }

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

using AntdUI;
using Microsoft.Win32;
using System.Windows.Forms;

namespace TrayHub.Features;

/// <summary>全局设置对话框（原生窗口框架 + AntdUI 控件，跟随系统深浅色）：开关即时生效。</summary>
public sealed class GlobalSettingsDialog : Form
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string RunValueName = "TrayHub";

    private readonly Switch _autostart;

    public GlobalSettingsDialog()
    {
        // AutoScaleMode 在构造时 DPI 已到位、缩放比为 1 不会生效：手动按屏幕 DPI 缩放布局
        float s = DeviceDpi / 96f;
        int D(int v) => (int)(v * s);

        Text = "设置";
        Icon = AppIcon.Load();
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterScreen;
        TopMost = true;
        AutoScaleMode = AutoScaleMode.None;
        KeyPreview = true;
        Config.IsDark = IsSystemDark();
        BackColor = Style.Db.BgContainer;
        ClientSize = new Size(D(400), D(132));

        var label = new AntdUI.Label
        {
            Text = "开机自启",
            Location = new Point(D(36), D(58)),
            AutoSize = true,
        };

        _autostart = new Switch
        {
            Size = new Size(D(56), D(28)),
            Location = new Point(D(308), D(52)),
        };
        _autostart.Checked = AutostartEnabled;   // 先置初值再挂事件，避免初始化触发写注册表
        _autostart.CheckedChanged += (_, _) => SetAutostart(_autostart.Checked);

        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        };

        Controls.Add(label);
        Controls.Add(_autostart);
    }

    /// <summary>读注册表当前应用主题（与 RegistryThemeSettings 同键），决定 AntdUI 深浅色。</summary>
    private static bool IsSystemDark()
    {
        using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
        return (key?.GetValue("AppsUseLightTheme") as int?) == 0;
    }

    private static bool AutostartEnabled
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath);
            return key?.GetValue(RunValueName) != null;
        }
    }

    private static void SetAutostart(bool enable)
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(RunKeyPath, writable: true);
            if (enable)
            {
                var path = Environment.ProcessPath
                    ?? throw new InvalidOperationException("无法获取当前 exe 路径");
                key.SetValue(RunValueName, path, RegistryValueKind.String);
                TraceLog.Write($"autostart enabled: {path}");
            }
            else
            {
                key.DeleteValue(RunValueName, throwOnMissingValue: false);
                TraceLog.Write("autostart disabled");
            }
        }
        catch (Exception ex)
        {
            TraceLog.Exception("GlobalSettings.SetAutostart", ex);
        }
    }
}

using TrayHub.UI;
using TrayHub.UI.Controls;

namespace TrayHub.Features;

/// <summary>全局设置对话框（自绘外壳 + 卡片设置行，跟随系统深浅色）：开关即时生效。
/// 静态文案直接绘制（不用 Label 控件，避免子控件背景色块）。</summary>
public sealed class GlobalSettingsDialog : DialogShell
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string RunValueName = "TrayHub";

    private readonly ToggleSwitch _autostart;
    private readonly Rectangle _cardRect;
    private readonly Point _labelPos;
    private readonly Point _subPos;

    public GlobalSettingsDialog(bool? previewDark = null) : base("设置", previewDark)
    {
        ClientSize = new Size(D(400), D(128));

        // 设置行卡片（vibe 设置页同款）：卡片内左文案块、右开关，二者同轴垂直居中
        _autostart = new ToggleSwitch(P);
        _cardRect = new Rectangle(D(16), D(48), ClientSize.Width - D(32), D(64));
        int blockTop = _cardRect.Y + (_cardRect.Height - D(39)) / 2;   // 文案块 17+6+16 = 39
        _labelPos = new Point(_cardRect.X + D(16), blockTop);
        _subPos = new Point(_cardRect.X + D(16), blockTop + D(17) + D(6));

        _autostart.Location = new Point(_cardRect.Right - D(16) - _autostart.Width,
            _cardRect.Y + (_cardRect.Height - _autostart.Height) / 2);
        _autostart.Checked = AutostartEnabled;   // 先置初值再挂事件，避免初始化触发写注册表
        _autostart.CheckedChanged += (_, _) => SetAutostart(_autostart.Checked);

        Controls.Add(_autostart);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        DrawCard(e.Graphics, _cardRect);
        TextRenderer.DrawText(e.Graphics, "开机自启", Ui.UiFont(DeviceDpi), _labelPos, P.Text.ToColor());
        TextRenderer.DrawText(e.Graphics, "开机自动运行 TrayHub，拨动即生效", Ui.SmallFont(DeviceDpi),
            _subPos, P.TextTertiary.ToColor());
    }

    private static bool AutostartEnabled
    {
        get
        {
            using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RunKeyPath);
            return key?.GetValue(RunValueName) != null;
        }
    }

    private static void SetAutostart(bool enable)
    {
        try
        {
            using var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(RunKeyPath, writable: true);
            if (enable)
            {
                var path = Environment.ProcessPath
                    ?? throw new InvalidOperationException("无法获取当前 exe 路径");
                key.SetValue(RunValueName, path, Microsoft.Win32.RegistryValueKind.String);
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

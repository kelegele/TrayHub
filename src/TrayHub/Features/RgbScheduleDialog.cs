using AntdUI;
using Microsoft.Win32;
using System.Windows.Forms;

namespace TrayHub.Features;

/// <summary>RGB 定时设置对话框（原生窗口框架 + AntdUI 控件，跟随系统深浅色）：HH:mm 双时间选择 + 冲突规则说明。两时间相等＝恒亮，支持跨午夜窗口。</summary>
public sealed class RgbScheduleDialog : Form
{
    private readonly TimePicker _onPicker;
    private readonly TimePicker _offPicker;
    private readonly AntdUI.Button _ok;
    private readonly AntdUI.Button _cancel;

    public int OnMinutes { get; private set; }
    public int OffMinutes { get; private set; }

    public RgbScheduleDialog(int onMinutes, int offMinutes)
    {
        // AutoScaleMode 在构造时 DPI 已到位、缩放比为 1 不会生效：手动按屏幕 DPI 缩放布局
        float s = DeviceDpi / 96f;
        int D(int v) => (int)(v * s);

        Text = "RGB 定时设置";
        Icon = AppIcon.Load();
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterScreen;
        TopMost = true;
        AutoScaleMode = AutoScaleMode.None;
        Config.IsDark = IsSystemDark();
        BackColor = Style.Db.BgContainer;
        ClientSize = new Size(D(440), D(292));

        _onPicker = MakePicker(D);
        _offPicker = MakePicker(D);
        _ok = MakeButton("确定", primary: true, D);
        _cancel = MakeButton("取消", primary: false, D);

        _onPicker.Value = TimeSpan.FromMinutes(onMinutes);
        _offPicker.Value = TimeSpan.FromMinutes(offMinutes);
        _onPicker.Location = new Point(D(124), D(32));
        _offPicker.Location = new Point(D(124), D(94));

        var onLabel = MakeLabel("亮灯时间", D(36), D(46));
        var offLabel = MakeLabel("熄灯时间", D(36), D(108));

        var hint = new AntdUI.Label
        {
            Text = "期间手动开启/关闭将忽视定时设置，直到下个时间点时自动生效",
            Location = new Point(D(36), D(160)),
            Size = new Size(D(368), D(30)),
            ForeColor = Style.Db.TextTertiary,
        };

        // Windows 规范：确定左、取消右；左右边距 36 对称，间距 10
        _ok.Location = new Point(D(186), D(214));
        _cancel.Location = new Point(D(300), D(214));

        AcceptButton = _ok;     // Enter = 确定
        CancelButton = _cancel; // Esc = 取消

        _ok.Click += (_, _) =>
        {
            OnMinutes = (int)(_onPicker.Value?.TotalMinutes ?? 0);
            OffMinutes = (int)(_offPicker.Value?.TotalMinutes ?? 0);
            DialogResult = DialogResult.OK;
        };
        _cancel.Click += (_, _) => DialogResult = DialogResult.Cancel;

        Controls.AddRange(new Control[] { onLabel, _onPicker, offLabel, _offPicker, hint, _ok, _cancel });
    }

    /// <summary>读注册表当前应用主题（与 RegistryThemeSettings 同键），决定 AntdUI 深浅色。</summary>
    private static bool IsSystemDark()
    {
        using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
        return (key?.GetValue("AppsUseLightTheme") as int?) == 0;
    }

    private static TimePicker MakePicker(Func<int, int> d) => new()
    {
        Format = "HH:mm",
        Size = new Size(d(128), d(42)),
    };

    private static AntdUI.Label MakeLabel(string text, int x, int y) => new()
    {
        Text = text,
        Location = new Point(x, y),
        AutoSize = true,
    };

    private static AntdUI.Button MakeButton(string text, bool primary, Func<int, int> d)
    {
        var btn = new AntdUI.Button
        {
            Text = text,
            Type = primary ? TTypeMini.Primary : TTypeMini.Default,
            Size = new Size(d(104), d(42)),
            Radius = d(4),   // Windows 11 风格小圆角，非 web 大圆角
            BorderWidth = primary ? 0 : 1,
        };
        if (primary)
        {
            // 与系统强调色同源（同标题栏），避免 Antd 蓝与系统蓝两套色打架
            var accent = GetAccentColor();
            btn.BackColor = accent;
            btn.BackHover = Shift(accent, 0.15f);
            btn.BackActive = Shift(accent, -0.12f);
            btn.ForeColor = Color.White;
        }
        else
        {
            var bg = Style.Db.BgContainer;   // AntdUI 填充令牌带 alpha，铺成不透明色防止过暗
            btn.BackColor = Opaque(Style.Db.Fill, bg);
            btn.BackHover = Opaque(Style.Db.FillSecondary, bg);
            btn.BackActive = Opaque(Style.Db.FillTertiary, bg);
            btn.ForeColor = Style.Db.Text;
        }
        return btn;
    }

    /// <summary>半透明前景按背景混合成不透明色。</summary>
    private static Color Opaque(Color fg, Color bg) => Color.FromArgb(255,
        (fg.R * fg.A + bg.R * (255 - fg.A)) / 255,
        (fg.G * fg.A + bg.G * (255 - fg.A)) / 255,
        (fg.B * fg.A + bg.B * (255 - fg.A)) / 255);

    /// <summary>Win11 系统强调色（HKCU DWM AccentColor，COLORREF 0x00BBGGRR），未设置回退系统蓝。</summary>
    private static Color GetAccentColor()
    {
        using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\DWM");
        if (key?.GetValue("AccentColor") is int c)
            return Color.FromArgb(255, c & 0xFF, (c >> 8) & 0xFF, (c >> 16) & 0xFF);
        return Color.FromArgb(0, 120, 212);
    }

    /// <summary>向白（正）或黑（负）按比例偏移，生成悬停/按下色。</summary>
    private static Color Shift(Color c, float amount)
    {
        int Ch(int v) => amount >= 0
            ? (int)Math.Round(v + (255 - v) * amount)
            : (int)Math.Round(v * (1 + amount));
        return Color.FromArgb(c.A, Math.Clamp(Ch(c.R), 0, 255), Math.Clamp(Ch(c.G), 0, 255), Math.Clamp(Ch(c.B), 0, 255));
    }
}

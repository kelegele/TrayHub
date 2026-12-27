using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using TrayHub.Features;
using TrayHub.UI;

namespace TrayHub;

/// <summary>
/// 不可见的后台窗口：承载托盘图标、右键菜单容器、消息循环与 WM_SETTINGCHANGE 分发。
/// 只负责壳，业务在 <see cref="ITrayFeature"/> 模块里。
/// </summary>
public sealed class TrayContext : Form
{
    private const int WM_SETTINGCHANGE = 0x001A;
    private const string ThemeSettingName = "ImmersiveColorSet";

    private readonly IReadOnlyList<ITrayFeature> _features;
    private readonly NotifyIcon _notifyIcon;
    private readonly Icon _appIcon;

    public TrayContext(IEnumerable<ITrayFeature> features)
    {
        _features = features.ToList();
        _appIcon = AppIcon.Load();
        _notifyIcon = new NotifyIcon
        {
            Text = "TrayHub",
            Visible = true,
            Icon = _appIcon,
            ContextMenuStrip = BuildMenu(),
        };
    }

    private ContextMenuStrip BuildMenu() => BuildMenuFor(_features);

    /// <summary>构建托盘菜单（含自绘渲染器与间距）；--menu-preview 复用。</summary>
    internal static ContextMenuStrip BuildMenuFor(IEnumerable<ITrayFeature> features)
    {
        // 全自绘菜单：底色/悬停/分隔线/箭头走 TrayMenuRenderer；跟随系统深浅色（Opening 时刷新色板）
        var renderer = new TrayMenuRenderer(Theme.Current);
        var menu = new ContextMenuStrip
        {
            Renderer = renderer,
            ShowImageMargin = true,
            // 10pt：菜单行高随字体自然增长（~29 逻辑，vibe 同级），文字保持垂直居中；
            // 垂直 Padding/Margin 不参与 AutoSize 高度（会致文字贴顶），禁止
            Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Regular, GraphicsUnit.Point),
        };
        foreach (var feature in features)
        {
            feature.PopulateMenu(menu);
        }
        if (menu.Items.Count > 0)
        {
            menu.Items.Add(new ToolStripSeparator());
        }
        var exit = new ToolStripMenuItem("退出");
        exit.Click += (_, _) =>
        {
            TraceLog.Write("exit menu clicked");
            Application.Exit();
        };
        menu.Items.Add(exit);
        menu.Opening += (_, _) => renderer.SetPalette(Theme.Current);
        SpaceItems(menu);
        // 菜单四周内边距（含上下，末项文案不贴边）+ DWM 圆角（每次打开重设，防止句柄重建丢失）
        menu.Padding = new Padding(6, 6, 6, 6);
        // ToolStripDropDown 在 PMv2 下不随显示器 DPI 缩放（160×136 vs vibe 259×211 的根因）：
        // 每次打开时按当前 DeviceDpi 重设字号（10pt 为 96-DPI 基准），行高/宽度随之自然增长
        menu.Font = new Font("Microsoft YaHei UI", 11f, FontStyle.Regular, GraphicsUnit.Point); // 点数物理恒定，行高自然居中
        menu.HandleCreated += (_, _) => RoundMenuWindow(menu);
        menu.VisibleChanged += (_, _) => { if (menu.Visible) { RoundMenuWindow(menu); } };
        return menu;
    }

    /// <summary>按系统 DPI 缩放菜单字号（10pt @96-DPI 基准）。
    /// ToolStripDropDown.DeviceDpi 不随显示器缩放更新（恒 96），改取桌面 DC 的 DpiX。</summary>
    internal static void ApplyScaledFont(ContextMenuStrip menu)
    {
        float dpi;
        using (var g = Graphics.FromHwnd(IntPtr.Zero))
        {
            dpi = g.DpiX;
        }
        var target = 10f * dpi / 96f;
        if (Math.Abs(menu.Font.Size - target) > 0.5f)
        {
            menu.Font = new Font("Microsoft YaHei UI", target, FontStyle.Regular, GraphicsUnit.Point);
            TraceLog.Write($"ApplyScaledFont -> {menu.Font.Size}pt");
        }
    }

    private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    private const int DWMWCP_ROUND = 2;

    [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    private static void RoundMenuWindow(ContextMenuStrip menu)
    {
        var preference = DWMWCP_ROUND;
        _ = DwmSetWindowAttribute(menu.Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref preference, sizeof(int));
    }



    private static Bitmap? _rowSpacer;

    /// <summary>行高撑杆：透明占位图让 AutoSize 行高取 max(字体, 图像)，
    /// 与文字字号解耦（垂直 Padding/Margin 均不参与高度且会致文字贴顶，禁用）。
    /// 占位图同时充当图标列 = 左侧留白（vibe 同款 ~19 逻辑）。</summary>
    private static void SpaceItems(ContextMenuStrip menu)
    {
        int dpi = menu.DeviceDpi > 0 ? menu.DeviceDpi : 96;
        // 占位图按物理像素：30 逻辑高（150% 屏 = 45px ≈ vibe 行高 43.5）
        _rowSpacer ??= new Bitmap((int)Math.Round(16 * dpi / 96f), (int)Math.Round(30 * dpi / 96f));
        SpaceItems(menu.Items, _rowSpacer);
    }

    private static void SpaceItems(ToolStripItemCollection items, Bitmap spacer)
    {
        foreach (ToolStripItem item in items)
        {
            if (item is ToolStripMenuItem menuItem)
            {
                menuItem.Image = spacer;
                menuItem.ImageScaling = ToolStripItemImageScaling.None;
                menuItem.ImageAlign = ContentAlignment.MiddleLeft;
                menuItem.Padding = new Padding(2, 0, 6, 0);
                if (menuItem.HasDropDownItems)
                {
                    SpaceItems(menuItem.DropDownItems, spacer);
                }
            }
        }
    }

    /// <summary>
    /// Application.Run(form) 默认会把窗体设为可见；托盘壳必须永不可见。
    /// 但要保留窗体句柄（用于 WndProc 接收 WM_SETTINGCHANGE 广播），故在首次设可见时创建句柄。
    /// </summary>
    protected override void SetVisibleCore(bool value)
    {
        if (!IsHandleCreated)
        {
            CreateHandle();
        }
        base.SetVisibleCore(false);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg is 0x0010 or 0x0011 or 0x0012 or 0x0016) // WM_CLOSE/QUERYENDSESSION/QUIT/ENDSESSION
        {
            TraceLog.Write($"received suspicious message 0x{m.Msg:X4}");
        }
        base.WndProc(ref m);
        if (m.Msg == WM_SETTINGCHANGE)
        {
            var s = Marshal.PtrToStringAuto(m.LParam) ?? "<null>";
            TraceLog.Write($"WM_SETTINGCHANGE received: '{s}'");
            if (s == ThemeSettingName)
            {
                foreach (var feature in _features)
                {
                    feature.OnSystemSettingChanged(ThemeSettingName);
                }
            }
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        TraceLog.Write("form OnClosed");
        base.OnClosed(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _notifyIcon.Visible = false;
            _notifyIcon.Icon = null;
            _notifyIcon.Dispose();
            foreach (var feature in _features)
            {
                if (feature is IDisposable disposable)
                {
                    disposable.Dispose();
                }
            }
            _appIcon.Dispose();
        }
        base.Dispose(disposing);
    }
}

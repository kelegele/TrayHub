using System.Runtime.InteropServices;
using System.Windows.Forms;
using TrayHub.Features;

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

    private ContextMenuStrip BuildMenu()
    {
        var menu = new ContextMenuStrip();
        foreach (var feature in _features)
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
        return menu;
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

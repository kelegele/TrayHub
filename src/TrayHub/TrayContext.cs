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

    public TrayContext(IEnumerable<ITrayFeature> features)
    {
        _features = features.ToList();
        _notifyIcon = new NotifyIcon
        {
            Text = "TrayHub",
            Visible = true,
            ContextMenuStrip = BuildMenu(),
        };
        foreach (var feature in _features)
        {
            feature.IconChanged += RefreshIcon;
        }
        RefreshIcon();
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
        exit.Click += (_, _) => Application.Exit();
        menu.Items.Add(exit);
        return menu;
    }

    /// <summary>图标所有权归各 feature（创建与释放），托盘壳只引用不释放。</summary>
    private void RefreshIcon()
    {
        var next = _features.Select(f => f.CurrentIcon).FirstOrDefault(i => i is not null);
        if (next is not null)
        {
            _notifyIcon.Icon = next;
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
        base.WndProc(ref m);
        if (m.Msg == WM_SETTINGCHANGE && Marshal.PtrToStringAuto(m.LParam) == ThemeSettingName)
        {
            foreach (var feature in _features)
            {
                feature.OnSystemSettingChanged(ThemeSettingName);
            }
        }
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
        }
        base.Dispose(disposing);
    }
}

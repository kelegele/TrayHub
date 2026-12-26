using System.Windows.Forms;
using TrayHub;

namespace TrayHub.Features;

/// <summary>深浅色切换模块：节标题 + 状态行 + 一键切换行。</summary>
public sealed class ThemeFeature : ITrayFeature
{
    private const string SettingName = "ImmersiveColorSet";

    private readonly IThemeSettings _settings;
    private readonly ISettingChangeBroadcaster _broadcaster;
    private readonly ToolStripMenuItem _root = new("深浅色切换");
    private readonly ToolStripMenuItem _status = new("当前：浅色模式") { Enabled = false };
    private readonly ToolStripMenuItem _action = new("切换为深色模式");

    public ThemeFeature(IThemeSettings settings, ISettingChangeBroadcaster broadcaster)
    {
        _settings = settings;
        _broadcaster = broadcaster;
        _action.Click += (_, _) => SwitchTo(ThemeController.Next(ThemeController.GetCurrent(_settings)));
    }

    public void PopulateMenu(ContextMenuStrip menu)
    {
        _root.DropDownItems.Add(_status);
        _root.DropDownItems.Add(_action);
        menu.Items.Add(_root);
        menu.Opening += (_, _) => RefreshStatus();
        RefreshStatus();
    }

    public void OnSystemSettingChanged(string setting)
    {
        if (setting == SettingName)
        {
            RefreshStatus();
        }
    }

    private void SwitchTo(ThemeMode mode)
    {
        TraceLog.Write($"SwitchTo {mode} begin");
        ThemeController.Apply(_settings, mode);
        TraceLog.Write("registry written");
        _broadcaster.Broadcast(SettingName);
        TraceLog.Write("broadcast done");
        RefreshStatus();
        TraceLog.Write("SwitchTo done");
    }

    private void RefreshStatus()
    {
        var mode = ThemeController.GetCurrent(_settings);
        _status.Text = mode == ThemeMode.Dark ? "当前：深色模式" : "当前：浅色模式";
        _action.Text = mode == ThemeMode.Dark ? "切换为浅色模式" : "切换为深色模式";
    }
}

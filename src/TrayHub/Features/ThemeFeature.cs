using System.Windows.Forms;
using TrayHub;

namespace TrayHub.Features;

/// <summary>第一个功能模块：通过右键菜单切换系统深色/浅色模式。</summary>
public sealed class ThemeFeature : ITrayFeature
{
    private const string SettingName = "ImmersiveColorSet";

    private readonly IThemeSettings _settings;
    private readonly ISettingChangeBroadcaster _broadcaster;
    private ToolStripMenuItem? _darkItem;
    private ToolStripMenuItem? _lightItem;

    public ThemeFeature(IThemeSettings settings, ISettingChangeBroadcaster broadcaster)
    {
        _settings = settings;
        _broadcaster = broadcaster;
    }

    public void PopulateMenu(ContextMenuStrip menu)
    {
        _darkItem = new ToolStripMenuItem("深色模式");
        _lightItem = new ToolStripMenuItem("浅色模式");
        _darkItem.Click += (_, _) => SwitchTo(ThemeMode.Dark);
        _lightItem.Click += (_, _) => SwitchTo(ThemeMode.Light);
        menu.Items.Add(_darkItem);
        menu.Items.Add(_lightItem);
        RefreshChecks();
    }

    public void OnSystemSettingChanged(string setting)
    {
        if (setting == SettingName)
        {
            RefreshChecks();
        }
    }

    private void SwitchTo(ThemeMode mode)
    {
        ThemeController.Apply(_settings, mode);
        _broadcaster.Broadcast(SettingName);
        RefreshChecks(mode);
    }

    private void RefreshChecks(ThemeMode? current = null)
    {
        if (_darkItem is null || _lightItem is null)
        {
            return;
        }
        var mode = current ?? ThemeController.GetCurrent(_settings);
        _darkItem.Checked = mode == ThemeMode.Dark;
        _lightItem.Checked = mode == ThemeMode.Light;
    }
}

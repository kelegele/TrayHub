using System.Windows.Forms;
using TrayHub;

namespace TrayHub.Features;

/// <summary>第一个功能模块：切换系统深色/浅色模式。左键单击直接切换，右键菜单可指定目标模式。</summary>
public sealed class ThemeFeature : ITrayFeature, IDisposable
{
    private const string SettingName = "ImmersiveColorSet";

    private readonly IThemeSettings _settings;
    private readonly ISettingChangeBroadcaster _broadcaster;
    private ToolStripMenuItem? _darkItem;
    private ToolStripMenuItem? _lightItem;
    private Icon? _icon;

    public ThemeFeature(IThemeSettings settings, ISettingChangeBroadcaster broadcaster)
    {
        _settings = settings;
        _broadcaster = broadcaster;
        UpdateIcon(ThemeController.GetCurrent(_settings));
    }

    public event Action? IconChanged;

    public Icon? CurrentIcon => _icon;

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

    public void OnLeftClick()
    {
        SwitchTo(ThemeController.Next(ThemeController.GetCurrent(_settings)));
    }

    public void OnSystemSettingChanged(string setting)
    {
        if (setting == SettingName)
        {
            Refresh();
        }
    }

    public void Dispose()
    {
        var old = _icon;
        _icon = null;
        old?.Dispose();
    }

    private void SwitchTo(ThemeMode mode)
    {
        ThemeController.Apply(_settings, mode);
        _broadcaster.Broadcast(SettingName);
        Refresh();
    }

    private void Refresh()
    {
        var current = ThemeController.GetCurrent(_settings);
        RefreshChecks(current);
        UpdateIcon(current);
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

    private void UpdateIcon(ThemeMode mode)
    {
        var old = _icon;
        _icon = ThemeIconFactory.Create(mode);
        old?.Dispose();
        IconChanged?.Invoke();
    }
}

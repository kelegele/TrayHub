using System.Windows.Forms;

namespace TrayHub.Features;

/// <summary>托盘功能模块接缝：新功能实现此接口并在 Program.cs 注册即可。</summary>
public interface ITrayFeature
{
    /// <summary>向托盘右键菜单注册自己的菜单项，并自行维护勾选状态。</summary>
    void PopulateMenu(ContextMenuStrip menu);

    /// <summary>用户左键单击托盘图标。</summary>
    void OnLeftClick();

    /// <summary>系统广播 WM_SETTINGCHANGE，setting 为 lParam 字符串。</summary>
    void OnSystemSettingChanged(string setting);

    /// <summary>当前托盘图标；null 表示该功能不提供图标。</summary>
    Icon? CurrentIcon { get; }

    /// <summary>功能状态变化（应刷新托盘图标）时触发。</summary>
    event Action? IconChanged;
}

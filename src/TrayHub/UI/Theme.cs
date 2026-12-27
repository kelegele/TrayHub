using Microsoft.Win32;

namespace TrayHub.UI;

/// <summary>当前主题解析（design.md §6）：跟随系统 AppsUseLightTheme，与 RegistryThemeSettings 同键。</summary>
public static class Theme
{
    private const string PersonalizeKey = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

    public static bool SystemIsDark()
    {
        using var key = Registry.CurrentUser.OpenSubKey(PersonalizeKey);
        return (key?.GetValue("AppsUseLightTheme") as int?) == 0;
    }

    public static Palette Current => Palette.For(!SystemIsDark());
}

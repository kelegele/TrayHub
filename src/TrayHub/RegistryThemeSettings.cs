using Microsoft.Win32;

namespace TrayHub;

/// <summary>真实注册表存取：HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize。</summary>
public sealed class RegistryThemeSettings : IThemeSettings
{
    private const string KeyPath = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
    private const string AppsUseLightTheme = "AppsUseLightTheme";
    private const string SystemUsesLightTheme = "SystemUsesLightTheme";

    public int? GetAppsUseLightTheme()
    {
        using var key = Registry.CurrentUser.OpenSubKey(KeyPath);
        var value = key?.GetValue(AppsUseLightTheme) as int?;
        return value;
    }

    public void SetAppsAndSystemLight(int value)
    {
        using var key = Registry.CurrentUser.CreateSubKey(KeyPath, writable: true);
        key.SetValue(AppsUseLightTheme, value, RegistryValueKind.DWord);
        key.SetValue(SystemUsesLightTheme, value, RegistryValueKind.DWord);
    }
}

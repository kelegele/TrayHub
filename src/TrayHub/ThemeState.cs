namespace TrayHub;

public enum ThemeMode
{
    Dark,
    Light,
}

/// <summary>主题设置存取抽象（HKCU Themes\Personalize），便于单元测试。</summary>
public interface IThemeSettings
{
    /// <summary>读 AppsUseLightTheme；值不存在返回 null。</summary>
    int? GetAppsUseLightTheme();

    /// <summary>AppsUseLightTheme 与 SystemUsesLightTheme 一起写。</summary>
    void SetAppsAndSystemLight(int value);
}

public static class ThemeController
{
    public static ThemeMode GetCurrent(IThemeSettings settings)
    {
        var value = settings.GetAppsUseLightTheme();
        return value == 0 ? ThemeMode.Dark : ThemeMode.Light;
    }

    public static void Apply(IThemeSettings settings, ThemeMode mode)
    {
        settings.SetAppsAndSystemLight(mode == ThemeMode.Light ? 1 : 0);
    }

    public static ThemeMode Next(ThemeMode mode)
    {
        return mode == ThemeMode.Light ? ThemeMode.Dark : ThemeMode.Light;
    }
}

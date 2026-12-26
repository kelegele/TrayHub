using System.Text.Json;

namespace TrayHub;

/// <summary>RGB 定时配置：亮/熄时间（自 0 点起算的分钟数）。两者相等＝恒亮。</summary>
public sealed class RgbScheduleSettings
{
    public int OnMinutes { get; set; } = 8 * 60;
    public int OffMinutes { get; set; } = 23 * 60 + 30;
}

/// <summary>settings.json 存取（%LOCALAPPDATA%\TrayHub\settings.json），文件缺失或损坏时回退默认。</summary>
public static class RgbScheduleStore
{
    public static string DefaultPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TrayHub", "settings.json");

    public static RgbScheduleSettings Load(string path)
    {
        try
        {
            if (!File.Exists(path))
            {
                return new RgbScheduleSettings();
            }
            return JsonSerializer.Deserialize<RgbScheduleSettings>(File.ReadAllText(path)) ?? new RgbScheduleSettings();
        }
        catch
        {
            return new RgbScheduleSettings();
        }
    }

    public static void Save(RgbScheduleSettings settings, string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path,
            JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true }));
    }
}

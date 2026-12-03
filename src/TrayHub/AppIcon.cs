using System.Drawing;
using System.Reflection;

namespace TrayHub;

/// <summary>应用图标（assets/icon.ico 嵌入资源）。托盘固定显示它，与 exe 图标同源。</summary>
public static class AppIcon
{
    private const string ResourceName = "TrayHub.icon.ico";

    public static Icon Load()
    {
        var assembly = Assembly.GetExecutingAssembly();
        using var stream = assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"嵌入资源 {ResourceName} 不存在");
        return new Icon(stream, 32, 32);
    }
}

using System.Drawing;
using TrayHub;

public class AppIconTests
{
    [Fact]
    public void Load_returns_32x32_icon_from_embedded_resource()
    {
        using var icon = AppIcon.Load();
        Assert.NotNull(icon);
        Assert.Equal(32, icon.Width);
        Assert.Equal(32, icon.Height);
    }

    [Fact]
    public void Load_returns_fresh_instance_each_call()
    {
        using var a = AppIcon.Load();
        using var b = AppIcon.Load();
        Assert.NotSame(a, b);
    }
}

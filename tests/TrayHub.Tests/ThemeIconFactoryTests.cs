using System.Drawing;
using TrayHub;

public class ThemeIconFactoryTests
{
    [Theory]
    [InlineData(ThemeMode.Light)]
    [InlineData(ThemeMode.Dark)]
    public void Create_returns_32x32_icon(ThemeMode m)
    {
        using var icon = ThemeIconFactory.Create(m);
        Assert.NotNull(icon);
        Assert.Equal(32, icon.Width);
        Assert.Equal(32, icon.Height);
    }

    [Fact]
    public void Sun_center_is_yellowish()
    {
        using var icon = ThemeIconFactory.Create(ThemeMode.Light);
        using var bmp = icon.ToBitmap();
        var c = bmp.GetPixel(16, 16);
        Assert.True(c.A > 200 && c.R > 200 && c.G > 150 && c.B < 120, $"sun center: {c}");
    }

    [Fact]
    public void Sun_and_moon_look_different()
    {
        using var a = ThemeIconFactory.Create(ThemeMode.Light).ToBitmap();
        using var b = ThemeIconFactory.Create(ThemeMode.Dark).ToBitmap();
        bool differs = false;
        for (int y = 0; y < 32 && !differs; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                if (a.GetPixel(x, y) != b.GetPixel(x, y)) { differs = true; break; }
            }
        }
        Assert.True(differs);
    }
}

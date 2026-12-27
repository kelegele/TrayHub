using System.Drawing;

namespace TrayHub.UI;

/// <summary>UI 层小工具：token → Color、字体（design.md §2）。</summary>
public static class Ui
{
    /// <summary>0xAARRGGBB token → Color。</summary>
    public static Color ToColor(this uint argb) => Color.FromArgb(unchecked((int)argb));

    /// <summary>UI 正文字体（14 逻辑像素，与菜单 11pt 同级；150% 屏 21px 物理）。</summary>
    public static Font UiFont(int deviceDpi) => Body(deviceDpi, FontStyle.Regular);

    /// <summary>UI 标题字体（正文同号加粗，窗体标题）。</summary>
    public static Font UiFontBold(int deviceDpi) => Body(deviceDpi, FontStyle.Bold);

    /// <summary>小号辅助文字（12 逻辑像素，与正文 14 拉开层级）。</summary>
    public static Font SmallFont(int deviceDpi) => PixelFont("Microsoft YaHei UI", 12, deviceDpi, FontStyle.Regular);

    /// <summary>等宽数字/时间字体（JetBrains Mono，无则 Consolas；15 逻辑像素）。</summary>
    public static Font MonoFont(int deviceDpi, float px = 15) =>
        PixelFont(MonoFamily(), px, deviceDpi, FontStyle.Regular);

    private static Font Body(int deviceDpi, FontStyle style) =>
        PixelFont("Microsoft YaHei UI", 14, deviceDpi, style);

    private static Font PixelFont(string family, float px, int deviceDpi, FontStyle style) =>
        new(family, px * deviceDpi / 96f, style, GraphicsUnit.Pixel);

    private static float Px(float px, int deviceDpi) => px * deviceDpi / 96f;

    private static string MonoFamily()
    {
        try
        {
            using var probe = new Font("JetBrains Mono", 10f);
            if (string.Equals(probe.FontFamily.Name, "JetBrains Mono", StringComparison.Ordinal))
            {
                return "JetBrains Mono";
            }
        }
        catch
        {
            // 字体族不存在时 Font 不抛异常而是回退，这里兜底即可
        }
        return "Consolas";
    }

    /// <summary>圆角矩形路径（圆角 0 或矩形过小时退化为直角）。</summary>
    public static System.Drawing.Drawing2D.GraphicsPath Rounded(Rectangle r, int radius)
    {
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        if (r.Width <= 0 || r.Height <= 0)
        {
            path.AddRectangle(new Rectangle(r.X, r.Y, Math.Max(1, r.Width), Math.Max(1, r.Height)));
            return path;
        }
        var d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
        if (d <= 0)
        {
            path.AddRectangle(r);
            return path;
        }
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    /// <summary>向白提亮 f（0..1）：每通道 c + (255-c)×f，返回不透明 ARGB。</summary>
    public static uint Lighten(uint rgb, double f)
    {
        f = Math.Clamp(f, 0, 1);
        uint r = (rgb >> 16) & 0xFF, g = (rgb >> 8) & 0xFF, b = rgb & 0xFF;
        r = (uint)Math.Round(r + (255 - r) * f);
        g = (uint)Math.Round(g + (255 - g) * f);
        b = (uint)Math.Round(b + (255 - b) * f);
        return 0xFF000000 | (r << 16) | (g << 8) | b;
    }
}

/// <summary>可随主题换色板的自绘控件（DialogShell.OnRetint 时逐个通知）。</summary>
public interface IThemeAware
{
    void Retint(Palette palette);
}

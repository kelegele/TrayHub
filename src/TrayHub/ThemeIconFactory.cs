using System.Drawing;
using System.Drawing.Drawing2D;

namespace TrayHub;

/// <summary>程序化绘制托盘主题图标：浅色=太阳，深色=月牙。32×32，透明背景，每次返回新实例。</summary>
public static class ThemeIconFactory
{
    private const int Size = 32;
    private static readonly Color SunColor = Color.FromArgb(255, 201, 77);   // #FFC94D
    private static readonly Color MoonColor = Color.FromArgb(233, 238, 247); // #E9EEF7

    public static Icon Create(ThemeMode mode)
    {
        using var bmp = new Bitmap(Size, Size, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (mode == ThemeMode.Light)
            {
                DrawSun(g);
            }
            else
            {
                DrawMoon(g);
            }
        }
        return Icon.FromHandle(bmp.GetHicon());
    }

    private static void DrawSun(Graphics g)
    {
        using var brush = new SolidBrush(SunColor);
        using var pen = new Pen(SunColor, 2) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        const float center = Size / 2f;
        const float discRadius = 9f;
        g.FillEllipse(brush, center - discRadius, center - discRadius, discRadius * 2, discRadius * 2);
        for (int angle = 0; angle < 360; angle += 45)
        {
            double rad = angle * Math.PI / 180;
            float sin = (float)Math.Sin(rad), cos = (float)Math.Cos(rad);
            g.DrawLine(pen, center + 12 * cos, center + 12 * sin, center + 15 * cos, center + 15 * sin);
        }
    }

    private static void DrawMoon(Graphics g)
    {
        using var brush = new SolidBrush(MoonColor);
        // 大圆为月亮主体，用 SourceCopy 抠掉偏移圆得到月牙（开口朝右上）。
        g.FillEllipse(brush, 6, 6, 20, 20);
        var previous = g.CompositingMode;
        g.CompositingMode = CompositingMode.SourceCopy;
        g.FillEllipse(Brushes.Transparent, 14, 4, 20, 20);
        g.CompositingMode = previous;
    }
}

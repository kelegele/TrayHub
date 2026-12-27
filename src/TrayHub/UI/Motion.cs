namespace TrayHub.UI;

/// <summary>动效常数与缓动（design.md §5）。纯数学、可测试；时长与曲线改这里。</summary>
public static class Motion
{
    public const int DialogOpenMs = 180;
    public const int DialogCloseMs = 120;
    public const int SlideMs = 150;

    /// <summary>cubic-bezier(x1,y1,x2,y2) 求值：18 次二分解 x(t)=x（vibe 同款算法），返回 y。</summary>
    public static double CubicBezier(double x1, double y1, double x2, double y2, double x)
    {
        if (x <= 0)
        {
            return 0;
        }
        if (x >= 1)
        {
            return 1;
        }
        double lo = 0, hi = 1;
        for (var i = 0; i < 18; i++)
        {
            var u = (lo + hi) / 2;
            if (Cubic(u, x1, x2) < x)
            {
                lo = u;
            }
            else
            {
                hi = u;
            }
        }
        return Cubic((lo + hi) / 2, y1, y2);
    }

    private static double Cubic(double u, double p1, double p2) =>
        3 * (1 - u) * u * ((1 - u) * p1 + u * p2) + u * u * u;
}

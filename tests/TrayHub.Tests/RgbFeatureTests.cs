using TrayHub.Features;

public class RgbFeatureTests
{
    private static DateTime T(string hhmm) =>
        new(2026, 12, 27, int.Parse(hhmm.Split(':')[0]), int.Parse(hhmm.Split(':')[1]), 0);

    [Theory]
    [InlineData("00:00", false)]
    [InlineData("07:59", false)]
    [InlineData("08:00", true)]
    [InlineData("12:00", true)]
    [InlineData("23:29", true)]
    [InlineData("23:30", false)]
    [InlineData("23:59", false)]
    public void ShouldBeOn_follows_default_day_window(string hhmm, bool expected)
    {
        Assert.Equal(expected, RgbFeature.ShouldBeOn(T(hhmm), onMinutes: 480, offMinutes: 1410));
    }

    [Theory]
    [InlineData("21:59", false)]
    [InlineData("22:00", true)]
    [InlineData("23:59", true)]
    [InlineData("05:59", true)]
    [InlineData("06:00", false)]
    [InlineData("12:00", false)]
    public void ShouldBeOn_supports_overnight_window(string hhmm, bool expected)
    {
        // 22:00 亮 → 次日 06:00 灭（off < on 即跨午夜窗口）
        Assert.Equal(expected, RgbFeature.ShouldBeOn(T(hhmm), onMinutes: 1320, offMinutes: 360));
    }

    [Fact]
    public void ShouldBeOn_equal_minutes_means_always_on()
    {
        Assert.True(RgbFeature.ShouldBeOn(T("03:00"), 480, 480));
        Assert.True(RgbFeature.ShouldBeOn(T("15:00"), 480, 480));
        Assert.True(RgbFeature.ShouldBeOn(T("23:59"), 480, 480));
    }

    [Fact]
    public void ShouldBeOn_at_exact_boundaries_is_half_open()
    {
        // 含头不含尾：起点分钟为亮，终点分钟为灭
        Assert.True(RgbFeature.ShouldBeOn(T("08:00"), 480, 1410));
        Assert.False(RgbFeature.ShouldBeOn(T("23:30"), 480, 1410));
        Assert.True(RgbFeature.ShouldBeOn(T("22:00"), 1320, 360));
        Assert.False(RgbFeature.ShouldBeOn(T("06:00"), 1320, 360));
    }
}

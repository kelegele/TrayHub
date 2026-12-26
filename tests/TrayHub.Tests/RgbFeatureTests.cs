using TrayHub.Features;

public class RgbFeatureTests
{
    [Theory]
    [InlineData("00:00", false)]
    [InlineData("07:59", false)]
    [InlineData("08:00", true)]
    [InlineData("12:00", true)]
    [InlineData("23:29", true)]
    [InlineData("23:30", false)]
    [InlineData("23:59", false)]
    public void ShouldBeOn_follows_time_window(string hhmm, bool expected)
    {
        var parts = hhmm.Split(':');
        var t = new DateTime(2026, 12, 26, int.Parse(parts[0]), int.Parse(parts[1]), 0);
        Assert.Equal(expected, RgbFeature.ShouldBeOn(t));
    }
}

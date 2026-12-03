using TrayHub;

public class ThemeStateTests
{
    private class FakeSettings : IThemeSettings
    {
        public int? Value { get; set; }
        public int? GetAppsUseLightTheme() => Value;
        public void SetAppsAndSystemLight(int value) => Value = value;
    }

    [Fact]
    public void Missing_value_means_Light()
    {
        Assert.Equal(ThemeMode.Light, ThemeController.GetCurrent(new FakeSettings { Value = null }));
    }

    [Theory]
    [InlineData(1, ThemeMode.Light)]
    [InlineData(0, ThemeMode.Dark)]
    public void GetCurrent_maps_registry_value(int value, ThemeMode expected)
    {
        Assert.Equal(expected, ThemeController.GetCurrent(new FakeSettings { Value = value }));
    }

    [Fact]
    public void Apply_Dark_writes_0()
    {
        var s = new FakeSettings();
        ThemeController.Apply(s, ThemeMode.Dark);
        Assert.Equal(0, s.Value);
    }

    [Fact]
    public void Apply_Light_writes_1()
    {
        var s = new FakeSettings();
        ThemeController.Apply(s, ThemeMode.Light);
        Assert.Equal(1, s.Value);
    }

    [Theory]
    [InlineData(ThemeMode.Dark, ThemeMode.Light)]
    [InlineData(ThemeMode.Light, ThemeMode.Dark)]
    public void Next_toggles(ThemeMode m, ThemeMode expected)
    {
        Assert.Equal(expected, ThemeController.Next(m));
    }
}

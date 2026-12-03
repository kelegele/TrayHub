using System.Windows.Forms;
using TrayHub;
using TrayHub.Features;

public class ThemeFeatureTests
{
    private class FakeSettings : IThemeSettings
    {
        public int? Value { get; set; } = 1;
        public int? GetAppsUseLightTheme() => Value;
        public void SetAppsAndSystemLight(int value) => Value = value;
    }

    private class FakeBroadcaster : ISettingChangeBroadcaster
    {
        public List<string> Sent { get; } = new();
        public void Broadcast(string setting) => Sent.Add(setting);
    }

    private static (ThemeFeature Feature, FakeSettings Settings, FakeBroadcaster Broadcaster, ContextMenuStrip Menu) Build(int? initial = 1)
    {
        var settings = new FakeSettings { Value = initial };
        var broadcaster = new FakeBroadcaster();
        var feature = new ThemeFeature(settings, broadcaster);
        var menu = new ContextMenuStrip();
        feature.PopulateMenu(menu);
        return (feature, settings, broadcaster, menu);
    }

    [Fact]
    public void PopulateMenu_starts_Light_when_current_is_Light()
    {
        var (_, _, _, menu) = Build();
        Assert.Equal(2, menu.Items.Count);
        Assert.Equal("深色模式", menu.Items[0].Text);
        Assert.Equal("浅色模式", menu.Items[1].Text);
        Assert.False(((ToolStripMenuItem)menu.Items[0]).Checked);
        Assert.True(((ToolStripMenuItem)menu.Items[1]).Checked);
    }

    [Fact]
    public void PopulateMenu_starts_Dark_when_current_is_Dark()
    {
        var (_, _, _, menu) = Build(initial: 0);
        Assert.True(((ToolStripMenuItem)menu.Items[0]).Checked);
        Assert.False(((ToolStripMenuItem)menu.Items[1]).Checked);
    }

    [Fact]
    public void ClickDark_writes_0_broadcasts_once_and_updates_checks()
    {
        var (feature, settings, broadcaster, menu) = Build();
        menu.Items[0].PerformClick();
        Assert.Equal(0, settings.Value);
        Assert.Equal(new[] { "ImmersiveColorSet" }, broadcaster.Sent);
        Assert.True(((ToolStripMenuItem)menu.Items[0]).Checked);
        Assert.False(((ToolStripMenuItem)menu.Items[1]).Checked);
        feature.Dispose();
    }

    [Fact]
    public void ClickLight_writes_1_and_broadcasts_once()
    {
        var (feature, settings, broadcaster, menu) = Build(initial: 0);
        menu.Items[1].PerformClick();
        Assert.Equal(1, settings.Value);
        Assert.Equal(new[] { "ImmersiveColorSet" }, broadcaster.Sent);
        feature.Dispose();
    }

    [Fact]
    public void LeftClick_toggles_mode_and_broadcasts_once()
    {
        var (feature, settings, broadcaster, _) = Build();
        feature.OnLeftClick();
        Assert.Equal(0, settings.Value);
        Assert.Equal(new[] { "ImmersiveColorSet" }, broadcaster.Sent);
        feature.Dispose();
    }

    [Fact]
    public void SystemSettingChange_refreshes_checks_without_broadcast()
    {
        var (feature, settings, broadcaster, menu) = Build();
        settings.Value = 0; // 模拟用户在 Windows 设置里改了主题
        feature.OnSystemSettingChanged("ImmersiveColorSet");
        Assert.True(((ToolStripMenuItem)menu.Items[0]).Checked);
        Assert.False(((ToolStripMenuItem)menu.Items[1]).Checked);
        Assert.Empty(broadcaster.Sent);

        feature.OnSystemSettingChanged("Other"); // 无关设置变更：无异常、无变化
        Assert.True(((ToolStripMenuItem)menu.Items[0]).Checked);
        Assert.Empty(broadcaster.Sent);
        feature.Dispose();
    }

    [Fact]
    public void IconChanged_fires_and_CurrentIcon_changes_on_switch()
    {
        var (feature, _, _, menu) = Build();
        Assert.NotNull(feature.CurrentIcon);
        var before = feature.CurrentIcon;
        int fired = 0;
        feature.IconChanged += () => fired++;
        menu.Items[0].PerformClick();
        Assert.Equal(1, fired);
        Assert.NotSame(before, feature.CurrentIcon);
        feature.Dispose();
    }
}

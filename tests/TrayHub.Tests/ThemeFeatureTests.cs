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

    private static (ThemeFeature Feature, FakeSettings Settings, FakeBroadcaster Broadcaster, ContextMenuStrip Menu, ToolStripMenuItem Root) Build(int? initial = 1)
    {
        var settings = new FakeSettings { Value = initial };
        var broadcaster = new FakeBroadcaster();
        var feature = new ThemeFeature(settings, broadcaster);
        var menu = new ContextMenuStrip();
        feature.PopulateMenu(menu);
        var root = (ToolStripMenuItem)menu.Items[0];
        return (feature, settings, broadcaster, menu, root);
    }

    [Fact]
    public void PopulateMenu_builds_submenu_with_status_and_action_for_Light()
    {
        var (_, _, _, menu, root) = Build();
        Assert.Single(menu.Items);
        Assert.Equal("深浅色切换", root.Text);
        Assert.Equal(2, root.DropDownItems.Count);
        Assert.Equal("当前：浅色模式", root.DropDownItems[0].Text);
        Assert.False(((ToolStripMenuItem)root.DropDownItems[0]).Enabled);
        Assert.Equal("切换为深色模式", root.DropDownItems[1].Text);
    }

    [Fact]
    public void PopulateMenu_shows_Dark_when_current_is_Dark()
    {
        var (_, _, _, _, root) = Build(initial: 0);
        Assert.Equal("当前：深色模式", root.DropDownItems[0].Text);
        Assert.Equal("切换为浅色模式", root.DropDownItems[1].Text);
    }

    [Fact]
    public void ClickAction_toggles_to_Dark_broadcasts_once_and_updates_rows()
    {
        var (_, settings, broadcaster, _, root) = Build();
        ((ToolStripMenuItem)root.DropDownItems[1]).PerformClick();
        Assert.Equal(0, settings.Value);
        Assert.Equal(new[] { "ImmersiveColorSet" }, broadcaster.Sent);
        Assert.Equal("当前：深色模式", root.DropDownItems[0].Text);
        Assert.Equal("切换为浅色模式", root.DropDownItems[1].Text);
    }

    [Fact]
    public void ClickAction_toggles_back_to_Light()
    {
        var (_, settings, _, _, root) = Build(initial: 0);
        ((ToolStripMenuItem)root.DropDownItems[1]).PerformClick();
        Assert.Equal(1, settings.Value);
        Assert.Equal("当前：浅色模式", root.DropDownItems[0].Text);
        Assert.Equal("切换为深色模式", root.DropDownItems[1].Text);
    }

    [Fact]
    public void SystemSettingChange_refreshes_status_without_broadcast()
    {
        var (feature, settings, broadcaster, _, root) = Build();
        settings.Value = 0; // 模拟用户在 Windows 设置里改了主题
        feature.OnSystemSettingChanged("ImmersiveColorSet");
        Assert.Equal("当前：深色模式", root.DropDownItems[0].Text);
        Assert.Equal("切换为浅色模式", root.DropDownItems[1].Text);
        Assert.Empty(broadcaster.Sent);

        feature.OnSystemSettingChanged("Other"); // 无关设置变更：无异常、无变化
        Assert.Equal("当前：深色模式", root.DropDownItems[0].Text);
        Assert.Empty(broadcaster.Sent);
    }
}

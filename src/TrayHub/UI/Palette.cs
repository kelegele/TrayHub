namespace TrayHub.UI;

/// <summary>
/// 色板（design.md §1）：纯数据类，不引用任何 UI 框架，可测试钉值。
/// 所有输出为 0xAARRGGBB；派生色 = 基色 × alpha 分数（WithAlpha 四舍五入到 byte）。
/// 换主题 = 换实例 + 重建/重绘 UI。改色请改这里和 design.md，不要散落在组件里。
/// </summary>
public sealed class Palette
{
    public required bool IsDark { get; init; }

    // ── 表面 ──
    public required uint Panel { get; init; }        // 对话框/菜单底色
    public required uint PanelEdge { get; init; }    // 窗体 1px 外描边
    public required uint CardTop { get; init; }      // 卡片渐变顶
    public required uint CardBottom { get; init; }   // 卡片渐变底

    // ── 文字（TextBase 派生链）──
    public required uint TextBase { get; init; }
    public required uint Text { get; init; }          // ×1.00 主文字
    public required uint TextStrong { get; init; }    // ×0.86 标题/强调
    public required uint TextSecondary { get; init; } // ×0.62 次要
    public required uint TextTertiary { get; init; }  // ×0.50 辅助说明
    public required uint TextMuted { get; init; }     // ×0.30 弱化/禁用

    // ── 线与状态 ──
    public required uint Hairline { get; init; }      // ×0.16 控件边框（近黑底上 10% 不可见，2026-12-27 调整）
    public required uint Separator { get; init; }     // ×0.14 分隔线
    public required uint HoverWash { get; init; }     // ×0.06 悬停底
    public required uint PressedWash { get; init; }   // ×0.12 按下底
    public required uint TrackOff { get; init; }      // ×0.20 开关 off 轨道
    public required uint LedOff { get; init; }        // ×0.13 时间窗灭灯段

    // ── 品牌与语义 ──
    public required uint Accent { get; init; }
    public required uint AccentPressed { get; init; }
    public required uint OnAccent { get; init; }
    public required uint Success { get; init; }
    public required uint Danger { get; init; }
    public required uint Warn { get; init; }

    /// <summary>rgb 按alpha 合成，四舍五入到 byte（与 vibe 同款舍入）。</summary>
    public static uint WithAlpha(uint rgb, double alpha)
    {
        var a = (uint)Math.Round(Math.Clamp(alpha, 0, 1) * 255);
        return (a << 24) | (rgb & 0xFFFFFF);
    }

    private static uint Opaque(uint rgb) => WithAlpha(rgb, 1);

    public static readonly Palette Dark = MakeDark();
    public static readonly Palette Light = MakeLight();

    public static Palette For(bool light) => light ? Light : Dark;

    private static Palette MakeDark()
    {
        const uint baseRgb = 0xECECF4;
        return new Palette
        {
            IsDark = true,
            Panel = Opaque(0x121216),
            PanelEdge = WithAlpha(0xFFFFFF, 0.10),
            CardTop = Opaque(0x1C1C23),
            CardBottom = Opaque(0x17171D),
            TextBase = Opaque(baseRgb),
            Text = Opaque(baseRgb),
            TextStrong = WithAlpha(baseRgb, 0.86),
            TextSecondary = WithAlpha(baseRgb, 0.62),
            TextTertiary = WithAlpha(baseRgb, 0.50),
            TextMuted = WithAlpha(baseRgb, 0.30),
            Hairline = WithAlpha(baseRgb, 0.16),
            Separator = WithAlpha(baseRgb, 0.14),
            HoverWash = WithAlpha(baseRgb, 0.06),
            PressedWash = WithAlpha(baseRgb, 0.12),
            TrackOff = WithAlpha(baseRgb, 0.20),
            LedOff = WithAlpha(baseRgb, 0.13),
            Accent = Opaque(0x8F82F5),
            AccentPressed = Opaque(0x7A6EE0),
            OnAccent = Opaque(0xFFFFFF),
            Success = Opaque(0x4CC38A),
            Danger = Opaque(0xE5695E),
            Warn = Opaque(0xE0A64E),
        };
    }

    private static Palette MakeLight()
    {
        const uint baseRgb = 0x1D1D26;
        return new Palette
        {
            IsDark = false,
            Panel = Opaque(0xECECF0),
            PanelEdge = WithAlpha(baseRgb, 0.12),
            CardTop = Opaque(0xF7F7FA),
            CardBottom = Opaque(0xF1F1F6),
            TextBase = Opaque(baseRgb),
            Text = Opaque(baseRgb),
            TextStrong = WithAlpha(baseRgb, 0.86),
            TextSecondary = WithAlpha(baseRgb, 0.62),
            TextTertiary = WithAlpha(baseRgb, 0.50),
            TextMuted = WithAlpha(baseRgb, 0.30),
            Hairline = WithAlpha(baseRgb, 0.16),
            Separator = WithAlpha(baseRgb, 0.14),
            HoverWash = WithAlpha(baseRgb, 0.06),
            PressedWash = WithAlpha(baseRgb, 0.12),
            TrackOff = WithAlpha(baseRgb, 0.20),
            LedOff = WithAlpha(baseRgb, 0.13),
            Accent = Opaque(0x5F55D6),
            AccentPressed = Opaque(0x4E44C2),
            OnAccent = Opaque(0xFFFFFF),
            Success = Opaque(0x2E9E6B),
            Danger = Opaque(0xB8453B),
            Warn = Opaque(0xA8732B),
        };
    }
}

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TrayHub.UI;

/// <summary>
/// 托盘菜单全自绘渲染器（design.md §4.6）：Panel 底 + PanelEdge 边、项高由 items Margin 控制，
/// 悬停 HoverWash 圆角 4 内衬、分隔线 Separator、箭头自绘；退出项悬停 Danger；
/// Opening 时 SetPalette(Theme.Current) 跟随主题。
/// </summary>
public sealed class TrayMenuRenderer : ToolStripRenderer
{
    private Palette _p;

    public TrayMenuRenderer(Palette palette)
    {
        _p = palette;
    }

    public void SetPalette(Palette palette) => _p = palette;

    private int D(ToolStrip toolStrip, int v) => (int)Math.Round(v * toolStrip.DeviceDpi / 96f);

    protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
    {
        e.Graphics.Clear(_p.Panel.ToColor());
    }

    protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
    {
        // 不画渐变图边：与底色一致
        e.Graphics.Clear(_p.Panel.ToColor());
    }

    protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
    {
        var g = e.Graphics;
        using var pen = new Pen(_p.PanelEdge.ToColor());
        var r = new Rectangle(0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
        g.DrawRectangle(pen, r);
    }

    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
    {
        if (e.Item is ToolStripSeparator || !e.Item.Selected || !e.Item.Enabled)
        {
            return;
        }
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var r = new Rectangle(2, 1, e.Item.Width - 5, e.Item.Height - 2);
        using var path = Ui.Rounded(r, D(e.ToolStrip, 4));
        using var brush = new SolidBrush(_p.HoverWash.ToColor());
        g.FillPath(brush, path);
    }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        // 文字按项内 0 基坐标绘制并垂直居中（每项有独立裁剪，用条级 Bounds 会只渲染首行）
        var g = e.Graphics;
        var color = ItemTextColor(e.Item);
        var rect = new Rectangle(D(e.ToolStrip, 10), 0, Math.Max(10, e.Item.Width - D(e.ToolStrip, 10) - D(e.ToolStrip, 10)), e.Item.Height);
        TextRenderer.DrawText(g, e.Item.Text, e.Item.Font, rect, color,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
    }

    private Color ItemTextColor(ToolStripItem item)
    {
        if (!item.Enabled)
        {
            return _p.TextMuted.ToColor();
        }
        return _p.Text.ToColor();
    }

    protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
    {
        // ✓ 用 GDI 画线（design.md：不用 emoji 字符）；勾色 Accent
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var r = e.ImageRectangle;
        float cx = r.Left + r.Width / 2f, cy = r.Top + r.Height / 2f;
        float half = Math.Max(4f, r.Width / 5f);
        using var pen = new Pen(_p.Accent.ToColor(), 1.8f * e.ToolStrip!.DeviceDpi / 96f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
        };
        g.DrawLine(pen, cx - half, cy, cx - half * 0.25f, cy + half * 0.75f);
        g.DrawLine(pen, cx - half * 0.25f, cy + half * 0.75f, cx + half, cy - half * 0.75f);
    }

    protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
    {
        var g = e.Graphics;
        using var pen = new Pen(_p.Separator.ToColor());
        int y = e.Item.Height / 2;
        g.DrawLine(pen, 8, y, e.Item.Width - 8, y);
    }

    protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
    {
        e.ArrowColor = (e.Item.Selected && e.Item.Enabled ? _p.Text : _p.TextSecondary).ToColor();
        base.OnRenderArrow(e);
    }
}

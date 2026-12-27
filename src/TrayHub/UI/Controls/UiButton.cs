using System.Drawing;
using System.Drawing.Drawing2D;

namespace TrayHub.UI.Controls;

/// <summary>自绘按钮（design.md §4.2）：Primary（Accent 底）/ Ghost（Hairline 边 + 悬停 wash）。
/// 实现 IButtonControl 以支持 AcceptButton/CancelButton（Enter/Esc）。</summary>
public sealed class UiButton : Control, IButtonControl, IThemeAware
{
    private Palette _p;
    private bool _hover;
    private bool _pressed;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool Primary { get; set; }

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public DialogResult DialogResult { get; set; } = DialogResult.None;
    public void NotifyDefault(bool value) { }

    /// <summary>供 AcceptButton/CancelButton 触发（Enter/Esc），与鼠标点击同路径。</summary>
    public void PerformClick() => OnClick(EventArgs.Empty);

    public UiButton(Palette palette, string text, bool primary)
    {
        _p = palette;
        Primary = primary;
        Text = text;
        Font = Ui.UiFont(DeviceDpi);
        Size = new Size(88, 32);
        SetStyle(ControlStyles.UserPaint
                 | ControlStyles.AllPaintingInWmPaint
                 | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.ResizeRedraw, true);
    }

    private int D(int v) => (int)Math.Round(v * DeviceDpi / 96f);

    public void Retint(Palette palette)
    {
        _p = palette;
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _hover = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hover = false;
        _pressed = false;
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left)
        {
            _pressed = true;
            Invalidate();
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        var wasPressed = _pressed;
        _pressed = false;
        Invalidate();
        if (wasPressed && ClientRectangle.Contains(e.Location) && Enabled)
        {
            PerformClick();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        Color bg;
        Color textColor;
        if (!Enabled)
        {
            bg = _p.TrackOff.ToColor();
            textColor = _p.TextMuted.ToColor();
        }
        else if (Primary)
        {
            bg = (_pressed ? _p.AccentPressed : _hover ? Ui.Lighten(_p.Accent, 0.08) : _p.Accent).ToColor();
            textColor = _p.OnAccent.ToColor();
        }
        else
        {
            bg = _pressed ? _p.PressedWash.ToColor()
               : _hover ? _p.HoverWash.ToColor()
               : Color.Transparent;
            textColor = _p.TextStrong.ToColor();
        }

        using (var path = Ui.Rounded(rect, D(4)))
        {
            using var brush = new SolidBrush(bg);
            g.FillPath(brush, path);
        }
        if (!Primary && Enabled)
        {
            using var border = new Pen(_p.Hairline.ToColor());
            g.DrawPath(border, Ui.Rounded(rect, D(4)));
        }

        TextRenderer.DrawText(g, Text, Font, rect, textColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }
}

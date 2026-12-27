using System.Drawing;
using System.Drawing.Drawing2D;

namespace TrayHub.UI.Controls;

/// <summary>自绘开关（design.md §4.3）：44×24 轨道 + 18 滑块，150ms 直线滑动；拨动即触发 CheckedChanged。</summary>
public sealed class ToggleSwitch : Control, IThemeAware
{
    private Palette _p;
    private double _pos = 1; // 滑块位置 0..1（动画值）
    private readonly System.Windows.Forms.Timer _anim = new() { Interval = 15 };
    private int _animStart;
    private double _from;

    private bool _checked;

    /// <summary>直接赋值不触发事件、不播放动画（初值预置用）；点击切换走 OnClick。</summary>
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool Checked
    {
        get => _checked;
        set
        {
            _checked = value;
            _pos = value ? 1 : 0;
            _anim.Stop();
            Invalidate();
        }
    }

    public event EventHandler? CheckedChanged;

    public ToggleSwitch(Palette palette, bool check = false)
    {
        _p = palette;
        Checked = check;
        Size = new Size((int)Math.Round(44 * DeviceDpi / 96f), (int)Math.Round(24 * DeviceDpi / 96f));
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.UserPaint
                 | ControlStyles.AllPaintingInWmPaint
                 | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.ResizeRedraw, true);
        _anim.Tick += AnimTick;
    }

    private int D(int v) => (int)Math.Round(v * DeviceDpi / 96f);

    public void Retint(Palette palette)
    {
        _p = palette;
        Invalidate();
    }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        _checked = !_checked;
        _from = _pos;
        _animStart = Environment.TickCount;
        _anim.Start();
        CheckedChanged?.Invoke(this, EventArgs.Empty);
    }

    private void AnimTick(object? sender, EventArgs e)
    {
        var t = Math.Min(1.0, (Environment.TickCount - _animStart) / (double)Motion.SlideMs);
        var target = Checked ? 1.0 : 0.0;
        _pos = _from + (target - _from) * t;
        if (t >= 1)
        {
            _pos = target;
            _anim.Stop();
        }
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var track = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var path = Ui.Rounded(track, D(12)))
        {
            using var brush = new SolidBrush((Checked ? _p.Accent : _p.TrackOff).ToColor());
            g.FillPath(brush, path);
        }

        var knob = D(18);
        var inset = D(3);
        var x = (int)Math.Round(inset + (Width - knob - inset * 2) * _pos);
        var y = (Height - knob) / 2;
        var rect = new Rectangle(x, y, knob, knob);
        using (var knobBrush = new SolidBrush(Color.White))
        {
            g.FillEllipse(knobBrush, rect);
        }
        using (var outline = new Pen(Color.FromArgb(51, Color.Black)))
        {
            g.DrawEllipse(outline, rect);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _anim.Dispose();
        }
        base.Dispose(disposing);
    }
}

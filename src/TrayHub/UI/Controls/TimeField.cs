using System.Drawing;
using System.Drawing.Drawing2D;

namespace TrayHub.UI.Controls;

/// <summary>
/// HH:mm 时间输入（design.md §4.5）：MaskedTextBox 00:00 + 自绘边框。
/// 常态 Hairline 1px，聚焦 Accent 2px，无效 Danger；↑/↓ 步进（时 ±1 圈，分按 15min 网格圈）。
/// </summary>
public sealed class TimeField : Control, IThemeAware
{
    private readonly MaskedTextBox _edit;
    private Palette _p;
    private bool _focused;

    public TimeField(Palette palette)
    {
        _p = palette;
        Size = new Size(D(76), D(32));
        // 透明底：凹槽由 OnPaint 自绘圆角，避免矩形色块压在卡片渐变上
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;

        _edit = new MaskedTextBox
        {
            Mask = "00:00",
            BeepOnError = false,
            BorderStyle = BorderStyle.None,
            Font = Ui.MonoFont(DeviceDpi),
            BackColor = _p.CardBottom.ToColor(),
            ForeColor = _p.Text.ToColor(),
            Size = new Size(D(60), D(22)),
            Location = new Point(D(8), D(5)),
            TabIndex = 0,
        };
        _edit.GotFocus += (_, _) => { _focused = true; Invalidate(); };
        _edit.LostFocus += (_, _) => { _focused = false; Invalidate(); };
        _edit.KeyDown += EditOnKeyDown;
        _edit.TextChanged += (_, _) => Invalidate();

        Controls.Add(_edit);
        SetStyle(ControlStyles.ResizeRedraw, true);
        LayoutEdit();
    }

    private int D(int v) => (int)Math.Round(v * DeviceDpi / 96f);

    /// <summary>当前文本是否为合法 HH:mm（时 ≤23、分 ≤59）。</summary>
    public bool IsValid => TryParse(out _);

    /// <summary>合法时返回时间；非法返回 null（调用方决定回退/不提交）。</summary>
    public TimeSpan? Value => TryParse(out var t) ? t : null;

    public void SetValue(TimeSpan time) => _edit.Text = time.ToString(@"hh\:mm");

    public void FocusEditor() => _edit.Focus();

    public void Retint(Palette palette)
    {
        _p = palette;
        BackColor = _p.Panel.ToColor();
        _edit.BackColor = BackColor;
        _edit.ForeColor = _p.Text.ToColor();
        Invalidate();
    }

    /// <summary>子输入框钳制在父控件内（DPI 缩放后可能溢出，溢出会用背景色盖掉边框）。</summary>
    private void LayoutEdit()
    {
        if (_edit is null)
        {
            return; // 构造期间 Size 赋值会先触发 OnResize
        }
        var h = Math.Min(_edit.PreferredHeight, Height - 2);
        var y = Math.Max(1, (Height - h) / 2);
        var w = Math.Max(10, Width - 2 * D(8));
        _edit.SetBounds(D(8), y, w, h);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        LayoutEdit();
    }

    private bool TryParse(out TimeSpan time)
    {
        time = default;
        return TimeSpan.TryParseExact(_edit.Text, @"hh\:mm", null, out time)
               && time >= TimeSpan.Zero
               && time < TimeSpan.FromDays(1);
    }

    private void EditOnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode is not (Keys.Up or Keys.Down))
        {
            return;
        }
        e.Handled = true;
        e.SuppressKeyPress = true;
        var dir = e.KeyCode == Keys.Up ? 1 : -1;

        // 掩码文本固定 5 字符；光标 ≤2 视为时字段，否则分字段
        var hourSeg = _edit.SelectionStart <= 2;
        var text = _edit.Text;
        if (!int.TryParse(text.AsSpan(0, 2), out var h) || !int.TryParse(text.AsSpan(3, 2), out var m))
        {
            return;
        }
        if (hourSeg)
        {
            h = ((h + dir) % 24 + 24) % 24;
        }
        else
        {
            m = m / 15 * 15; // 吸附 15min 网格
            m = ((m + dir * 15) % 60 + 60) % 60;
        }
        var caret = _edit.SelectionStart;
        _edit.Text = $"{h:00}:{m:00}";
        _edit.SelectionStart = caret;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var radius = D(4);
        // 凹槽底（inset well）：黑 ×0.20，vibe ModernInsetWell 同款
        using (var well = new SolidBrush(Color.FromArgb(51, Color.Black)))
        {
            g.FillPath(well, Ui.Rounded(new Rectangle(0, 0, Width - 1, Height - 1), radius));
        }
        if (!IsValid)
        {
            using var danger = new Pen(_p.Danger.ToColor());
            g.DrawPath(danger, Ui.Rounded(new Rectangle(0, 0, Width - 1, Height - 1), radius));
        }
        else if (_focused)
        {
            using var accent = new Pen(_p.Accent.ToColor(), 2f);
            g.DrawPath(accent, Ui.Rounded(new Rectangle(1, 1, Width - 3, Height - 3), radius));
        }
        else
        {
            using var hairline = new Pen(_p.Hairline.ToColor());
            g.DrawPath(hairline, Ui.Rounded(new Rectangle(0, 0, Width - 1, Height - 1), radius));
        }
    }
}

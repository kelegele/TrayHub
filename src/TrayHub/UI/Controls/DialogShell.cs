using System.Runtime.InteropServices;
using Microsoft.Win32;
using TrayHub.UI;

namespace TrayHub.UI.Controls;

/// <summary>
/// 自绘对话框外壳（design.md §4.1）：无边框 + DWM 圆角 + CS_DROPSHADOW，
/// 自绘标题行/关闭钮/1px 外描边；拖动走 WM_NCHITTEST；开关动画常数在 Motion。
/// 子类在构造里用 <see cref="D"/> 布局，用 <see cref="P"/> 取色；跟随系统深浅色（WM_SETTINGCHANGE 重绘）。
/// </summary>
public abstract class DialogShell : Form
{
    private const int WM_SETTINGCHANGE = 0x001A;
    private const string ThemeSettingName = "ImmersiveColorSet";
    private const int WM_NCHITTEST = 0x0084;
    private const int HTCLIENT = 1;
    private const int HTCAPTION = 2;
    private const int CS_DROPSHADOW = 0x00020000;
    private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    private const int DWMWCP_ROUND = 2;

    private readonly string _title;
    private readonly bool? _previewDark;
    private Palette _p;
    private readonly System.Windows.Forms.Timer _anim;
    private int _animStart;
    private int _animKind;              // 0=open 1=close
    private DialogResult _pendingResult;
    private int _baseTop;
    private bool _animating;
    private bool _hoverClose;

    protected DialogShell(string title, bool? previewDark = null)
    {
        _title = title;
        _previewDark = previewDark;
        bool dark = previewDark ?? Theme.SystemIsDark();
        _p = Palette.For(!dark);

        FormBorderStyle = FormBorderStyle.None;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterScreen;
        TopMost = true;
        AutoScaleMode = AutoScaleMode.None;
        KeyPreview = true;
        DoubleBuffered = true;
        BackColor = _p.Panel.ToColor();
        Font = Ui.UiFont(DeviceDpi);
        Opacity = 0; // OnLoad 里启动淡入；动画被禁用时立即恢复

        _anim = new System.Windows.Forms.Timer { Interval = 15 };
        _anim.Tick += AnimTick;
    }

    /// <summary>当前色板（子类布局/绘制取色用）。</summary>
    protected Palette P => _p;

    /// <summary>96 基准像素 → 本屏 DPI 像素。</summary>
    protected int D(int v) => (int)Math.Round(v * DeviceDpi / 96f);

    /// <summary>关闭按钮命中区（右上角）。</summary>
    private Rectangle CloseRect => new(ClientSize.Width - D(12) - D(24), D(9), D(24), D(24));

    /// <summary>系统动画是否开启（SPI_GETNONCLIENTANIMATION；关闭时直接落终值，design.md §5）。</summary>
    private static bool AnimationsEnabled
    {
        get
        {
            var enabled = true;
            _ = SystemParametersInfo(SPI_GETNONCLIENTANIMATION, 0, ref enabled, 0);
            return enabled;
        }
    }

    private const uint SPI_GETNONCLIENTANIMATION = 0x104C;

    [DllImport("user32.dll")]
    private static extern bool SystemParametersInfo(uint action, uint param, ref bool value, uint init);

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ClassStyle |= CS_DROPSHADOW;
            return cp;
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        var preference = DWMWCP_ROUND;
        _ = DwmSetWindowAttribute(Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref preference, sizeof(int));
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!AnimationsEnabled)
        {
            Opacity = 1;
            return;
        }
        _baseTop = Top;
        _animating = true;
        _animKind = 0;
        _animStart = Environment.TickCount;
        _anim.Start();
    }

    /// <summary>带关闭动画的结果式关闭；ShowDialog 语义不变。</summary>
    public void Close(DialogResult result)
    {
        if (_animating && _animKind == 1)
        {
            return;
        }
        if (!AnimationsEnabled)
        {
            DialogResult = result;
            return;
        }
        _pendingResult = result;
        _animating = true;
        _animKind = 1;
        _animStart = Environment.TickCount;
        _anim.Start();
    }

    private void AnimTick(object? sender, EventArgs e)
    {
        var ms = _animKind == 0 ? Motion.DialogOpenMs : Motion.DialogCloseMs;
        var t = Math.Min(1.0, Math.Max(0.0, (Environment.TickCount - _animStart) / (double)ms));
        if (_animKind == 0)
        {
            var eased = Motion.CubicBezier(0.22, 1.0, 0.36, 1.0, t);
            Opacity = eased;
            Top = _baseTop - (int)Math.Round(D(4) * (1 - eased));
            if (t >= 1)
            {
                _animating = false;
                _anim.Stop();
            }
        }
        else
        {
            var p = Motion.CubicBezier(0.5, 0.0, 0.9, 0.4, t);
            Opacity = 1 - p;
            if (t >= 1)
            {
                _animating = false;
                _anim.Stop();
                Opacity = 1;
                DialogResult = _pendingResult;
            }
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        // 1px 外描边（DWM 圆角会裁掉方角，保留直边描边即可）
        using (var border = new Pen(_p.PanelEdge.ToColor()))
        {
            g.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
        }

        // 标题
        TextRenderer.DrawText(g, _title, Ui.UiFontBold(DeviceDpi), new Point(D(24), D(12)),
            _p.TextStrong.ToColor());

        // 关闭钮：悬停 = HoverWash 圆底 + 强字形
        var r = CloseRect;
        if (_hoverClose)
        {
            using var path = Ui.Rounded(r, D(4));
            using var wash = new SolidBrush(_p.HoverWash.ToColor());
            g.FillPath(wash, path);
        }
        float penWidth = 1.6f * DeviceDpi / 96f;
        using (var x = new Pen((_hoverClose ? _p.TextStrong : _p.TextSecondary).ToColor(), penWidth))
        {
            x.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            x.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            float c = r.Left + r.Width / 2f, cy = r.Top + r.Height / 2f, h = D(5);
            g.DrawLine(x, c - h, cy - h, c + h, cy + h);
            g.DrawLine(x, c - h, cy + h, c + h, cy - h);
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var hot = CloseRect.Contains(e.Location);
        if (hot != _hoverClose)
        {
            _hoverClose = hot;
            Invalidate(CloseRect);
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hoverClose)
        {
            _hoverClose = false;
            Invalidate(CloseRect);
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_hoverClose && CloseRect.Contains(e.Location))
        {
            Close(DialogResult.Cancel);
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Escape && CancelButton is null)
        {
            Close(DialogResult.Cancel);
        }
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_NCHITTEST)
        {
            base.WndProc(ref m);
            if (m.Result == HTCLIENT)
            {
                long lp = (long)m.LParam;
                var pt = PointToClient(new Point((short)lp, (short)(lp >> 16)));
                if (pt.Y <= D(40) && !CloseRect.Contains(pt))
                {
                    m.Result = HTCAPTION; // 标题带拖动（原生，无自实现移动逻辑）
                }
            }
            return;
        }
        base.WndProc(ref m);
        if (m.Msg == WM_SETTINGCHANGE)
        {
            var s = Marshal.PtrToStringAuto(m.LParam);
            if (s == ThemeSettingName && !_previewDark.HasValue)
            {
                _p = Theme.Current;
                BackColor = _p.Panel.ToColor();
                Invalidate(true);
                OnRetint();
            }
        }
    }

    /// <summary>卡片（design.md §4.3/§1）：渐变底 + 圆角 6 + Hairline 边。</summary>
    protected void DrawCard(System.Drawing.Graphics g, System.Drawing.Rectangle rect)
    {
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var path = Ui.Rounded(rect, D(6));
        using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
            rect, _p.CardTop.ToColor(), _p.CardBottom.ToColor(), 90f);
        g.FillPath(brush, path);
        using var pen = new Pen(_p.Hairline.ToColor());
        g.DrawPath(pen, path);
    }

    /// <summary>系统深浅色变化后通知子控件换色板（design.md §6：换实例 + 重绘）。</summary>
    protected virtual void OnRetint() { }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _anim.Dispose();
        }
        base.Dispose(disposing);
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);
}

using TrayHub.UI;
using TrayHub.UI.Controls;

namespace TrayHub.Features;

/// <summary>
/// RGB 定时设置对话框（自绘外壳 + 自绘时间输入，跟随系统深浅色）：
/// HH:mm 双时间输入 + 冲突规则说明。两时间相等＝恒亮，支持跨午夜窗口。
/// SegmentedBar 时间窗可视化按 design.md §8 属 P2。
/// </summary>
public sealed class RgbScheduleDialog : DialogShell
{
    private readonly TimeField _onField;
    private Rectangle _cardRect;
    private readonly TimeField _offField;
    private readonly Point _onLabelPos;
    private readonly Point _offLabelPos;
    private readonly Point _hintPos;

    public int OnMinutes { get; private set; }
    public int OffMinutes { get; private set; }

    public RgbScheduleDialog(int onMinutes, int offMinutes, bool? previewDark = null)
        : base("RGB 定时设置", previewDark)
    {
        ClientSize = new Size(D(440), D(252));

        // 设置行卡片（vibe 设置页同款）：两行各 44，行间发丝分隔，文案与输入框同轴垂直居中
        _cardRect = new Rectangle(D(16), D(48), ClientSize.Width - D(32), D(112));
        int row1Top = _cardRect.Y + D(12);
        int row2Top = row1Top + D(44);
        _onLabelPos = new Point(_cardRect.X + D(16), row1Top + D(6) + D(7));
        _offLabelPos = new Point(_cardRect.X + D(16), row2Top + D(6) + D(7));
        _onField = MakeField(_cardRect.X + D(116), row1Top + D(6), TimeSpan.FromMinutes(onMinutes));
        _offField = MakeField(_cardRect.X + D(116), row2Top + D(6), TimeSpan.FromMinutes(offMinutes));
        _hintPos = new Point(D(24), _cardRect.Bottom + D(12));

        // Windows 规范：确定左、取消右；右边距 24，间距 10
        var cancel = new UiButton(P, "取消", primary: false)
        {
            DialogResult = DialogResult.Cancel,
            Location = new Point(ClientSize.Width - D(24) - D(88), ClientSize.Height - D(20) - D(32)),
        };
        var ok = new UiButton(P, "确定", primary: true)
        {
            DialogResult = DialogResult.OK,
            Location = new Point(cancel.Left - D(10) - D(88), cancel.Top),
        };
        ok.Click += (_, _) => TrySubmit();
        cancel.Click += (_, _) => Close(DialogResult.Cancel);

        AcceptButton = ok;     // Enter = 确定
        CancelButton = cancel; // Esc = 取消

        Controls.AddRange(new Control[] { _onField, _offField, ok, cancel });
    }

    protected override void OnRetint()
    {
        _onField.Retint(P);
        _offField.Retint(P);
        Invalidate(true);
    }

    /// <summary>两字段都合法才提交；否则聚焦第一个非法字段（Danger 边框已提示），不关闭。</summary>
    private void TrySubmit()
    {
        if (!_onField.IsValid)
        {
            _onField.FocusEditor();
            return;
        }
        if (!_offField.IsValid)
        {
            _offField.FocusEditor();
            return;
        }
        OnMinutes = (int)_onField.Value!.Value.TotalMinutes;
        OffMinutes = (int)_offField.Value!.Value.TotalMinutes;
        Close(DialogResult.OK);
    }

    private TimeField MakeField(int x, int y, TimeSpan initial)
    {
        var field = new TimeField(P) { Location = new Point(x, y) };
        field.SetValue(initial);
        return field;
    }

    /// <summary>label 与 32 高输入框同轴垂直居中（label 高 17 → 偏移 7）。</summary>
    private Label MakeLabel(string text, int x, int rowTop) => new()
    {
        Text = text,
        AutoSize = true,
        Font = Ui.UiFont(DeviceDpi),
        ForeColor = P.Text.ToColor(),
        Location = new Point(x, rowTop + D(6) + D(8)),
    };

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        DrawCard(e.Graphics, _cardRect);
        var g = e.Graphics;
        TextRenderer.DrawText(g, "亮灯时间", Ui.UiFont(DeviceDpi), _onLabelPos, P.Text.ToColor());
        TextRenderer.DrawText(g, "熄灯时间", Ui.UiFont(DeviceDpi), _offLabelPos, P.Text.ToColor());
        TextRenderer.DrawText(g, "ℹ 期间手动开启/关闭将忽视定时设置，直到下个时间点时自动生效",
            Ui.SmallFont(DeviceDpi), _hintPos, P.TextTertiary.ToColor());
        using var pen = new Pen(P.Hairline.ToColor());
        int y = _cardRect.Y + D(12) + D(44);
        g.DrawLine(pen, _cardRect.X + D(16), y, _cardRect.Right - D(16), y);
    }
}

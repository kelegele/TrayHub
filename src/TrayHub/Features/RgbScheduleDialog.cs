using System.Windows.Forms;

namespace TrayHub.Features;

/// <summary>RGB 定时设置对话框：HH:mm 双时间选择 + 冲突规则说明。两时间相等＝恒亮，支持跨午夜窗口。</summary>
public sealed class RgbScheduleDialog : Form
{
    private readonly DateTimePicker _onPicker;
    private readonly DateTimePicker _offPicker;
    private readonly Button _ok = MakeButton("确定", primary: true);
    private readonly Button _cancel = MakeButton("取消", primary: false);

    public int OnMinutes { get; private set; }
    public int OffMinutes { get; private set; }

    public RgbScheduleDialog(int onMinutes, int offMinutes)
    {
        Text = "RGB 定时设置";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterScreen;
        TopMost = true;
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        Font = new Font("Microsoft YaHei UI", 9F);
        ClientSize = new Size(384, 216);

        _onPicker = MakePicker();
        _offPicker = MakePicker();

        var onLabel = MakeLabel("亮灯时间", 28, 32);
        _onPicker.Location = new Point(104, 28);
        var offLabel = MakeLabel("熄灯时间", 28, 76);
        _offPicker.Location = new Point(104, 72);
        _onPicker.Value = DateTime.Today.AddMinutes(onMinutes);
        _offPicker.Value = DateTime.Today.AddMinutes(offMinutes);

        var hint = new Label
        {
            Text = "ℹ 手动开关优先，到下一个时间点自动接管\nℹ 相等＝恒亮；支持跨午夜（如 22:00–06:00）\nℹ 保存后立即生效",
            Location = new Point(28, 112),
            Size = new Size(336, 54),
            ForeColor = Color.FromArgb(108, 112, 120),
        };

        _ok.Location = new Point(180, 172);
        _cancel.Location = new Point(282, 172);
        AcceptButton = _ok;
        CancelButton = _cancel;
        _ok.Click += (_, _) =>
        {
            OnMinutes = _onPicker.Value.Hour * 60 + _onPicker.Value.Minute;
            OffMinutes = _offPicker.Value.Hour * 60 + _offPicker.Value.Minute;
            DialogResult = DialogResult.OK;
        };

        Controls.AddRange(new Control[] { onLabel, _onPicker, offLabel, _offPicker, hint, _ok, _cancel });
    }

    private static DateTimePicker MakePicker() => new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "HH:mm",
        ShowUpDown = true,
        Width = 84,
    };

    private static Label MakeLabel(string text, int x, int y) => new()
    {
        Text = text,
        Location = new Point(x, y),
        AutoSize = true,
        ForeColor = Color.FromArgb(52, 56, 64),
    };

    private static Button MakeButton(string text, bool primary) => new()
    {
        Text = text,
        Size = new Size(94, 32),
        FlatStyle = FlatStyle.Flat,
        BackColor = primary ? Color.FromArgb(0, 120, 212) : Color.FromArgb(236, 239, 243),
        ForeColor = primary ? Color.White : Color.FromArgb(52, 56, 64),
        Cursor = Cursors.Hand,
    };
}

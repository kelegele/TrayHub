using System.Windows.Forms;

namespace TrayHub.Features;

/// <summary>RGB 定时设置对话框：两个 HH:mm 时间选择 + 确定/取消。两者相等＝恒亮，支持跨午夜窗口。</summary>
public sealed class RgbScheduleDialog : Form
{
    private readonly DateTimePicker _onPicker = new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "HH:mm",
        ShowUpDown = true,
        Width = 80,
    };
    private readonly DateTimePicker _offPicker = new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "HH:mm",
        ShowUpDown = true,
        Width = 80,
    };
    private readonly Button _ok = new() { Text = "确定" };
    private readonly Button _cancel = new() { Text = "取消" };

    public int OnMinutes { get; private set; }
    public int OffMinutes { get; private set; }

    public RgbScheduleDialog(int onMinutes, int offMinutes)
    {
        Text = "RGB 定时设置";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        TopMost = true;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(300, 140);

        var onLabel = new Label { Text = "亮灯时间", Location = new Point(24, 24), AutoSize = true };
        _onPicker.Location = new Point(120, 20);
        var offLabel = new Label { Text = "熄灯时间", Location = new Point(24, 64), AutoSize = true };
        _offPicker.Location = new Point(120, 60);
        _onPicker.Value = DateTime.Today.AddMinutes(onMinutes);
        _offPicker.Value = DateTime.Today.AddMinutes(offMinutes);

        _ok.Location = new Point(110, 100);
        _cancel.Location = new Point(205, 100);
        AcceptButton = _ok;
        CancelButton = _cancel;
        _ok.Click += (_, _) =>
        {
            OnMinutes = _onPicker.Value.Hour * 60 + _onPicker.Value.Minute;
            OffMinutes = _offPicker.Value.Hour * 60 + _offPicker.Value.Minute;
            DialogResult = DialogResult.OK;
        };

        Controls.AddRange(new Control[] { onLabel, _onPicker, offLabel, _offPicker, _ok, _cancel });
    }
}

using System.Windows.Forms;

namespace TrayHub.Features;

/// <summary>一级「设置」独立分组：全局设置入口（开机自启等，按需扩充）。</summary>
public sealed class GlobalSettingsFeature : ITrayFeature
{
    private readonly ToolStripMenuItem _root = new("设置");
    private GlobalSettingsDialog? _settingsDialog;

    public void PopulateMenu(ContextMenuStrip menu)
    {
        menu.Items.Add(new ToolStripSeparator());
        _root.Click += (_, _) => OpenSettingsDialog();
        menu.Items.Add(_root);
    }

    public void OnSystemSettingChanged(string setting)
    {
        // 全局设置无系统广播依赖。
    }

    private void OpenSettingsDialog()
    {
        // ShowDialog 关闭后窗体只是隐藏而非销毁：只有仍在显示才前置，否则销毁重建（与 RgbFeature 同模式）
        if (_settingsDialog is { IsDisposed: false, Visible: true })
        {
            _settingsDialog.Activate();
            return;
        }
        _settingsDialog?.Dispose();
        _settingsDialog = null;

        var dlg = new GlobalSettingsDialog();
        _settingsDialog = dlg;
        dlg.ShowDialog();
        _settingsDialog = null;
    }
}

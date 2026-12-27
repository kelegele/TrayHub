using System.Diagnostics;
using System.Windows.Forms;

namespace TrayHub.Features;

/// <summary>
/// RGB 开关 + 深浅时间窗自动调度（08:00–23:30 亮，其余灭；开机按当前窗对齐）。
/// 提权执行委托计划任务 RGB_Lights_Off/On（S4U+Highest 多动作：sc 控服务 + OpenRGB 写黑），
/// 本模块只做决策、触发与状态轮询，运行时零脚本。
/// </summary>
public sealed class RgbFeature : ITrayFeature
{
    private const string ServiceName = "LightingService";
    private const string OffTask = "RGB_Lights_Off";
    private const string OnTask = "RGB_Lights_On";

    private readonly ToolStripMenuItem _root = new("RGB 开关");
    private readonly ToolStripMenuItem _status = new("当前：RGB 已开启") { Enabled = false };
    private readonly ToolStripMenuItem _action = new("关闭 RGB（约需 5 秒）");
    private readonly ToolStripMenuItem _scheduleItem = new("定时设置…");
    private RgbScheduleSettings _schedule = new();
    private RgbScheduleDialog? _settingsDialog;
    private SynchronizationContext? _ui;
    private readonly System.Threading.Timer _windowTimer;
    private bool _lastWindowOn;  // 最近识别的时间窗状态，用于检测窗口跨越
    private bool _started;
    private int _flight;         // 0=空闲 1=执行中（菜单切换与自动调度共用单飞闸）

    public RgbFeature()
    {
        _schedule = RgbScheduleStore.Load(RgbScheduleStore.DefaultPath);
        _action.Click += (_, _) => Toggle();
        _scheduleItem.Click += (_, _) => OpenSettingsDialog();
        _windowTimer = new System.Threading.Timer(_ => WindowTick());
    }

    public void PopulateMenu(ContextMenuStrip menu)
    {
        // 此刻 WinForms 控件已创建，SynchronizationContext 可用（构造函数里还是 null）
        _ui ??= SynchronizationContext.Current;
        _root.DropDownItems.Add(_status);
        _root.DropDownItems.Add(_action);
        _root.DropDownItems.Add(_scheduleItem);
        menu.Items.Add(_root);
        menu.Opening += (_, _) => RefreshStatus();
        RefreshStatus();
        StartAutomation();
    }

    public void OnSystemSettingChanged(string setting)
    {
        // RGB 状态无系统广播，靠菜单打开与调度器刷新。
    }

    /// <summary>按当前配置的时间窗判断应为亮还是灭。窗口可配置且支持跨午夜；两者相等＝恒亮。</summary>
    public static bool ShouldBeOn(DateTime t, int onMinutes, int offMinutes)
    {
        var m = t.Hour * 60 + t.Minute;
        if (onMinutes == offMinutes)
        {
            return true;
        }
        return onMinutes < offMinutes
            ? m >= onMinutes && m < offMinutes
            : m >= onMinutes || m < offMinutes;
    }

    private bool ShouldBeOnNow(DateTime t) => ShouldBeOn(t, _schedule.OnMinutes, _schedule.OffMinutes);

    /// <summary>预览/调试模式可关闭自动调度（避免预览实例真的去切灯）。</summary>
    public bool EnableAutomation { get; set; } = true;

    /// <summary>启动即对齐一次时间窗（替代原 RGB_Boot_State 开机任务），随后每 30s 检测窗口跨越。</summary>
    private void StartAutomation()
    {
        if (_started || !EnableAutomation)
        {
            if (!EnableAutomation) { TraceLog.Write("RGB automation disabled (preview)"); }
            return;
        }
        _started = true;
        Task.Run(() =>
        {
            _lastWindowOn = ShouldBeOnNow(DateTime.Now);
            TraceLog.Write($"RGB scheduler start, window={(_lastWindowOn ? "ON" : "OFF")} (on={_schedule.OnMinutes} off={_schedule.OffMinutes})");
            RunFlow(_lastWindowOn);
            _windowTimer.Change(30_000, 30_000);
        });
    }

    private void WindowTick()
    {
        if (Interlocked.CompareExchange(ref _flight, 1, 0) != 0)
        {
            return; // 有操作在跑，下个 tick 再看（不更新 _lastWindowOn，跨越不会丢）
        }
        var desired = ShouldBeOnNow(DateTime.Now);
        if (desired == _lastWindowOn)
        {
            _flight = 0;
            return;
        }
        _lastWindowOn = desired;
        TraceLog.Write($"RGB window crossing -> {(desired ? "ON" : "OFF")}");
        Task.Run(() => RunFlow(desired));
    }

    private void Toggle()
    {
        if (Interlocked.CompareExchange(ref _flight, 1, 0) != 0)
        {
            return;
        }
        _action.Enabled = false;
        _status.Text = "RGB 切换中…（约需 5 秒）";
        TraceLog.Write("RGB toggle begin (menu)");
        Task.Run(() =>
        {
            var desired = !IsRgbOn();
            _lastWindowOn = desired; // 手动切换视为已对齐，调度器不会立即改回
            RunFlow(desired);
        });
    }

    /// <summary>调用方已持有 _flight；将实际状态推到 desired，失败自动重试一次，完成后释放闸并刷新 UI。</summary>
    private void RunFlow(bool desiredOn)
    {
        try
        {
            for (var attempt = 1; attempt <= 2; attempt++)
            {
                if (IsRgbOn() == desiredOn)
                {
                    return;
                }
                RunTask(desiredOn ? OnTask : OffTask);
                var deadline = Environment.TickCount + 10_000;
                while (Environment.TickCount < deadline && IsRgbOn() != desiredOn)
                {
                    Thread.Sleep(1000);
                }
                if (IsRgbOn() == desiredOn)
                {
                    return;
                }
                TraceLog.Write($"RGB attempt {attempt} did not reach desired state{(attempt == 1 ? ", retrying" : ", giving up")}");
            }
        }
        catch (Exception ex)
        {
            TraceLog.Exception("RgbFeature.RunFlow", ex);
        }
        finally
        {
            _flight = 0;
            var finalOn = IsRgbOn();
            _ui?.Post(_ => ApplyStatus(finalOn), null);
        }
    }

    private void OpenSettingsDialog()
    {
        // ShowDialog 关闭后窗体只是隐藏而非销毁（IsDisposed 仍为 false）：
        // 只有「仍在显示中」才走前置聚焦，否则销毁旧实例重建，否则永远打不开
        if (_settingsDialog is { IsDisposed: false, Visible: true })
        {
            _settingsDialog.Activate();
            return;
        }
        _settingsDialog?.Dispose();
        _settingsDialog = null;

        using var dlg = new RgbScheduleDialog(_schedule.OnMinutes, _schedule.OffMinutes);
        _settingsDialog = dlg;
        var result = dlg.ShowDialog();
        if (result == DialogResult.OK)
        {
            _schedule.OnMinutes = dlg.OnMinutes;
            _schedule.OffMinutes = dlg.OffMinutes;
            try
            {
                RgbScheduleStore.Save(_schedule, RgbScheduleStore.DefaultPath);
            }
            catch (Exception ex)
            {
                TraceLog.Exception("RgbScheduleStore.Save", ex);
            }
            TraceLog.Write($"RGB schedule updated: on={_schedule.OnMinutes} off={_schedule.OffMinutes}");
            // 优先级：最新保存配置 > 最新手动开关 > 配置定时点。手动切换后保存，此 tick 亦按新配置立即对齐（覆盖手动态）
            _windowTimer.Change(1_000, 30_000); // 1 秒后按新窗口对齐
        }
        _settingsDialog = null;
    }

    /// <summary>LightingService 运行中＝灯效开启；停止/禁用＝灯效关闭。</summary>
    internal static bool IsRgbOn()
    {
        var output = RunCapture("sc.exe", $"query {ServiceName}");
        return output.Contains("RUNNING", StringComparison.Ordinal);
    }

    private static void RunTask(string task)
    {
        try
        {
            using var p = Process.Start(new ProcessStartInfo
            {
                FileName = "schtasks.exe",
                Arguments = $"/Run /TN \"{task}\"",
                UseShellExecute = false,
                CreateNoWindow = true,
            });
            if (p is null)
            {
                TraceLog.Write("schtasks start failed (null process)");
                return;
            }
            p.WaitForExit(8000);
            TraceLog.Write($"schtasks /Run {task} exit={p.ExitCode}");
        }
        catch (Exception ex)
        {
            TraceLog.Exception("RunTask " + task, ex);
        }
    }

    private static string RunCapture(string fileName, string arguments)
    {
        try
        {
            using var p = Process.Start(new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                CreateNoWindow = true,
            });
            var output = p?.StandardOutput.ReadToEnd() ?? "";
            p?.WaitForExit(3000);
            return output;
        }
        catch (Exception ex)
        {
            TraceLog.Exception("RunCapture " + fileName, ex);
            return "";
        }
    }

    private void RefreshStatus()
    {
        try
        {
            ApplyStatus(IsRgbOn());
        }
        catch (Exception ex)
        {
            TraceLog.Exception("RgbFeature.RefreshStatus", ex);
        }
    }

    private void ApplyStatus(bool on)
    {
        _status.Text = on ? "当前：RGB 已开启" : "当前：RGB 已关闭";
        _action.Text = on ? "关闭 RGB（约需 5 秒）" : "开启 RGB（约需 5 秒）";
        _action.Enabled = true;
        TraceLog.Write($"RGB status refreshed: {(on ? "on" : "off")}");
    }
}

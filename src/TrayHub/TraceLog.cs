namespace TrayHub;

/// <summary>诊断追踪日志：主路径 %LOCALAPPDATA%\TrayHub\trace.log，失败时回退 %TEMP%\trayhub-trace.log。</summary>
internal static class TraceLog
{
    private static readonly string Primary = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TrayHub", "trace.log");
    private static readonly string Fallback = Path.Combine(Path.GetTempPath(), "trayhub-trace.log");

    private static readonly object Gate = new();

    internal static void Write(string line)
    {
        var stamped = $"{DateTime.Now:HH:mm:ss.fff} [{Environment.CurrentManagedThreadId}] {line}\r\n";
        lock (Gate)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Primary)!);
                File.AppendAllText(Primary, stamped);
                return;
            }
            catch (Exception ex)
            {
                try
                {
                    File.AppendAllText(Fallback, $"[primary failed: {ex.Message}] {stamped}");
                }
                catch
                {
                    // 双路径都失败时放弃（不影响主流程）
                }
            }
        }
    }

    internal static void Exception(string where, Exception ex)
    {
        Write($"!! EXCEPTION at {where}: {ex.GetType().FullName}: {ex.Message}\r\n{ex.StackTrace}");
    }
}

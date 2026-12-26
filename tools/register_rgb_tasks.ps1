# RGB 提权扳手任务注册（唯一维护入口）
# RGB_Lights_Off / RGB_Lights_On：无时间触发器，仅由 TrayHub 非提权 schtasks /Run 触发。
# 多动作内联 sc 控服务 + OpenRGB 写黑，运行时零脚本。RGB_Boot_State 已废弃（TrayHub 启动自查）。
$ErrorActionPreference = 'Continue'
$base = 'F:\dev\TrayHub\scheduler'
$log  = "$base\register_result.txt"
'' | Set-Content -Path $log

function Log($msg) {
    $line = "[{0}] {1}" -f (Get-Date -Format 'HH:mm:ss'), $msg
    Add-Content -Path $log -Value $line
}

try {
    $principal = New-ScheduledTaskPrincipal -UserId "$env:COMPUTERNAME\$env:USERNAME" -LogonType S4U -RunLevel Highest
    $settings = New-ScheduledTaskSettingsSet -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -ExecutionTimeLimit (New-TimeSpan -Minutes 10)

    $offActions = @(
        (New-ScheduledTaskAction -Execute 'sc.exe' -Argument 'stop LightingService'),
        (New-ScheduledTaskAction -Execute 'sc.exe' -Argument 'config LightingService start= disabled'),
        (New-ScheduledTaskAction -Execute "$base\OpenRGB\OpenRGB.exe" -Argument '--device "4070" --mode static --color 000000 --device "B760M" --zone 1 --size 64 --device "B760M" --zone 2 --size 64 --device "B760M" --zone 3 --size 64 --device "B760M" --mode static --color 000000')
    )
    $onActions = @(
        (New-ScheduledTaskAction -Execute 'sc.exe' -Argument 'config LightingService start= auto'),
        (New-ScheduledTaskAction -Execute 'sc.exe' -Argument 'start LightingService')
    )

    Register-ScheduledTask -TaskName 'RGB_Lights_Off' -Action $offActions -Settings $settings -Principal $principal -Force | Out-Null
    Log 'RGB_Lights_Off registered (no trigger, S4U+Highest, 3 actions)'
    Register-ScheduledTask -TaskName 'RGB_Lights_On' -Action $onActions -Settings $settings -Principal $principal -Force | Out-Null
    Log 'RGB_Lights_On registered (no trigger, S4U+Highest, 2 actions)'

    Unregister-ScheduledTask -TaskName 'RGB_Boot_State' -Confirm:$false -ErrorAction SilentlyContinue
    Log 'RGB_Boot_State unregistered (TrayHub startup self-check replaces it)'

    # 非提权触发的前提：任务 SD 显式授予当前用户 SID（UAC 过滤令牌下 Administrators 为 deny-only）
    $sid = $null
    try { $sid = [System.Security.Principal.WindowsIdentity]::GetCurrent().User.Value; Log "  SID via identity: $sid" } catch { Log "  identity SID failed: $($_.Exception.Message)" }
    if ([string]::IsNullOrEmpty($sid)) {
        try { $sid = (New-Object System.Security.Principal.NTAccount($env:USERNAME)).Translate([System.Security.Principal.SecurityIdentifier]).Value; Log "  SID via ntaccount: $sid" } catch { Log "  ntaccount SID failed: $($_.Exception.Message)" }
    }
    $svc = New-Object -ComObject Schedule.Service
    $svc.Connect()
    $folder = $svc.GetFolder('\')
    foreach ($n in 'RGB_Lights_Off', 'RGB_Lights_On') {
        $task = $folder.GetTask($n)
        $sddl = if ($sid) { "D:P(A;OICI;GA;;;$sid)" } else { 'D:P(A;OICI;GA;;;IU)' }
        try {
            $task.SetSecurityDescriptor($sddl, 0)
            Log "  SD set ($sddl) : $n"
        } catch {
            Log "  SetSecurityDescriptor failed: $($_.Exception.Message)"
        }
    }

    foreach ($n in 'RGB_Lights_Off', 'RGB_Lights_On') {
        $info = Get-ScheduledTask -TaskName $n -EA SilentlyContinue
        if ($info) { Log ("  OK: " + $n + " state=" + $info.State + " triggers=" + $info.Triggers.Count) }
        else { Log ("  MISSING: " + $n) }
    }
    $boot = Get-ScheduledTask -TaskName 'RGB_Boot_State' -EA SilentlyContinue
    if ($boot) { Log '  WARN: RGB_Boot_State still present' } else { Log '  OK: RGB_Boot_State removed' }
}
catch {
    Log ("ERROR: " + $_.Exception.Message)
}
finally {
    Log 'REGISTER DONE.'
}

$ErrorActionPreference = 'Stop'
$p = "$env:APPDATA\OpenRGB\OpenRGB.json"
if (-not (Test-Path "$p.bak")) { Copy-Item $p "$p.bak" -Force }
Write-Output "backup: $p.bak"

$keep = @('ASUS Aura Motherboard', 'ASUS TUF GeForce RTX 4070 Gaming OC', 'Nvidia NvAPI Illumination')
$lines = [System.IO.File]::ReadAllLines($p)

# Detectors 区间：第 2 行（index 1）到 "Gigabyte RGB Fusion 2 SMBus" 之前
$end = 0
for ($i = 1; $i -lt $lines.Count; $i++) {
    if ($lines[$i] -match '"Gigabyte RGB Fusion 2 SMBus"') { $end = $i; break }
}
if ($end -eq 0) { throw 'Detectors section end not found' }

$on = 0; $off = 0
for ($i = 1; $i -lt $end; $i++) {
    if ($lines[$i] -match '^(\s+)"([^"]+)": true,?\s*$') {
        if ($keep -contains $Matches[2]) {
            $on++
        } else {
            $lines[$i] = $lines[$i] -replace ': true', ': false'
            $off++
        }
    }
}

[System.IO.File]::WriteAllLines($p, $lines, (New-Object System.Text.UTF8Encoding($false)))
Write-Output "kept enabled: $on; disabled: $off (lines 2..$end)"
Write-Output "--- verify: still true in Detectors ---"
[System.IO.File]::ReadAllLines($p)[1..($end-1)] |
    Where-Object { $_ -match ': true' } |
    ForEach-Object { Write-Output ("  " + $_.Trim()) }

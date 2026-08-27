$ErrorActionPreference = 'Stop'

$source = "C:\174\RAE\Rody's Angelica Editor\bin\Release\net481\Universal data Editor.exe"
$destination = "C:\174\RAE\Rody's Angelica Editor\bin\OrpheaCore-1.7.4\Universal data Editor.exe"
$log = "C:\174\RAE\Rody's Angelica Editor\bin\OrpheaCore-1.7.4\update-status.txt"

while (Get-Process -Name 'Universal data Editor' -ErrorAction SilentlyContinue) {
    Start-Sleep -Milliseconds 500
}

Copy-Item -LiteralPath $source -Destination $destination -Force
$hash = (Get-FileHash -LiteralPath $destination -Algorithm SHA256).Hash
"UPDATED $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss') SHA256=$hash" | Set-Content -LiteralPath $log -Encoding UTF8

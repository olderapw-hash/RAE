param(
    [string]$OutputDirectory = (Join-Path $PSScriptRoot "..\bin\Release\net481"),
    [string]$ExpectedVersion = "2025.54.0.63"
)

$ErrorActionPreference = "Stop"
$output = [System.IO.Path]::GetFullPath($OutputDirectory)
$exe = Join-Path $output "Orphea Core 1.5.3.exe"
$config = Join-Path $output "configs\config.ini"
$language = Join-Path $output "localization\language_br.txt"
$instance = Join-Path $output "localization\instance_br.txt"
$buff = Join-Path $output "localization\buff_str.txt"
$images = Join-Path $output "images"

$requiredPaths = @($exe, $config, $language, $instance, $buff, $images)
foreach ($path in $requiredPaths) {
    if (-not (Test-Path -LiteralPath $path)) {
        throw "Runtime incompleto: arquivo ou pasta obrigatoria ausente: $path"
    }
}

$actualVersion = [System.Diagnostics.FileVersionInfo]::GetVersionInfo($exe).FileVersion
if ($actualVersion -ne $ExpectedVersion) {
    throw "Versao interna divergente. Esperada: $ExpectedVersion; encontrada: $actualVersion"
}

$configText = Get-Content -LiteralPath $config -Raw
if ($configText -notmatch '(?m)^LangTag3\s*=\s*br\s*$') {
    throw "config.ini nao registra o idioma PT-BR (LangTag3 = br)."
}

$languageText = Get-Content -LiteralPath $language -Raw
$requiredKeys = @(
    1, 6, 61, 73, 75, 80, 101, 120, 121, 123, 124, 125, 126,
    129, 130, 135, 139, 141, 150, 151, 499, 1000, 1003, 1004,
    1005, 1007, 1008, 1009, 1010, 1012, 1013, 1014, 1015, 1016,
    1017, 1018, 1019, 1020, 1021, 1022, 1023, 1024, 1031, 1318,
    1347, 1348, 1349, 1350, 1379, 1604, 1605, 1606, 1607, 1608,
    2020, 3840, 5000, 5001, 5002, 5003, 5004, 5005, 5010, 8009, 8011
)

$missingKeys = @()
foreach ($key in $requiredKeys) {
    if ($languageText -notmatch ("(?m)^" + [regex]::Escape([string]$key) + "\s+")) {
        $missingKeys += $key
    }
}

if ($missingKeys.Count -gt 0) {
    throw "Localizacao PT-BR incompleta. Chaves ausentes: $($missingKeys -join ', ')"
}

$localizationFiles = Get-ChildItem -LiteralPath (Join-Path $output "localization") -File
if ($localizationFiles.Count -lt 9) {
    throw "Pasta localization incompleta: apenas $($localizationFiles.Count) arquivo(s)."
}

Write-Host "RUNTIME_OK"
Write-Host "Output=$output"
Write-Host "Version=$actualVersion"
Write-Host "LocalizationFiles=$($localizationFiles.Count)"
Write-Host "RequiredPtBrKeys=$($requiredKeys.Count)"

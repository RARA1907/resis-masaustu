param(
    [string]$AppSourcePath = "..\RESISFRONT\bin\x86\Debug",
    [string]$OutputDir = "..\Paket"
)

function Ensure-Directory([string]$Path) {
    if (-not (Test-Path $Path)) {
        New-Item -ItemType Directory -Path $Path | Out-Null
    }
}

Write-Host "Paket olusturuluyor..."
Ensure-Directory $OutputDir

Write-Host "1) installer klasoru kopyalaniyor..."
$installerTarget = Join-Path $OutputDir "installer"
if (Test-Path $installerTarget) { Remove-Item $installerTarget -Recurse -Force }
Copy-Item -Path (Join-Path $PSScriptRoot "*") -Destination $installerTarget -Recurse -Force

Write-Host "2) uygulama ciktilari kopyalaniyor..."
$appTarget = Join-Path $OutputDir "RESISFRONT\bin\x86\Debug"
Ensure-Directory $appTarget
Copy-Item -Path (Join-Path $AppSourcePath "*") -Destination $appTarget -Recurse -Force

Write-Host "Paket hazir: $OutputDir"

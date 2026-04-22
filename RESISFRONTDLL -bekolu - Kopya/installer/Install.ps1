param(
    [string]$AppSourcePath = "..\RESISFRONT\bin\x86\Debug",
    [string]$InstallDir = "C:\Program Files\Fayda Resis\On yuz",
    [string]$BackOfficeSourcePath = "",
    [string]$BackOfficeInstallDir = "C:\Program Files\Fayda Resis\BackOffice",
    [string]$ResisConfigDir = "C:\ResisRaporlar",
    [string]$SqlServer = "localhost",
    [int]$SqlPort = 1433,
    [string]$DbName = "resis",
    [string]$SqlUser = "sa",
    [string]$SqlPassword = "123456",
    [string]$DbInitScriptPath = "",
    [string]$DbBackupPath = "",
    [switch]$SkipDb
)

function Assert-Admin {
    $isAdmin = ([Security.Principal.WindowsPrincipal] `
        [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole(`
        [Security.Principal.WindowsBuiltInRole]::Administrator)
    if (-not $isAdmin) {
        Write-Host "Bu kurulum yonetici yetkisi ile calistirilmalidir."
        exit 1
    }
}

function Ensure-Directory([string]$Path) {
    if (-not (Test-Path $Path)) {
        New-Item -ItemType Directory -Path $Path | Out-Null
    }
}

function Write-ResisAgXml {
    param(
        [string]$TargetPath,
        [string]$Server,
        [string]$User,
        [string]$Password,
        [string]$Database,
        [int]$Port
    )
    $xml = @"
<NewDataSet>
  <Table>
    <Server>$Server</Server>
    <User>$User</User>
    <Password>$Password</Password>
    <Database>$Database</Database>
    <Port>$Port</Port>
  </Table>
</NewDataSet>
"@
    $xml | Out-File -FilePath $TargetPath -Encoding UTF8
}

function Invoke-SqlCmdText {
    param(
        [string]$Server,
        [int]$Port,
        [string]$User,
        [string]$Password,
        [string]$Query
    )
    $serverInstance = "$Server,$Port"
    & sqlcmd -S $serverInstance -U $User -P $Password -Q $Query
}

function Invoke-SqlCmdFile {
    param(
        [string]$Server,
        [int]$Port,
        [string]$User,
        [string]$Password,
        [string]$FilePath
    )
    $serverInstance = "$Server,$Port"
    & sqlcmd -S $serverInstance -U $User -P $Password -i $FilePath
}

Assert-Admin

Write-Host "1) Uygulama dosyalari kopyalaniyor..."
Ensure-Directory $InstallDir
Copy-Item -Path (Join-Path $AppSourcePath "*") -Destination $InstallDir -Recurse -Force

if ($BackOfficeSourcePath -ne "" -and (Test-Path $BackOfficeSourcePath)) {
    Write-Host "1.1) BackOffice dosyalari kopyalaniyor..."
    Ensure-Directory $BackOfficeInstallDir
    Copy-Item -Path (Join-Path $BackOfficeSourcePath "*") -Destination $BackOfficeInstallDir -Recurse -Force
}

Write-Host "2) Baglanti dosyasi olusturuluyor..."
Ensure-Directory $ResisConfigDir
$resisAgPath = Join-Path $ResisConfigDir "ResisAg.xml"
Write-ResisAgXml -TargetPath $resisAgPath -Server $SqlServer -User $SqlUser `
    -Password $SqlPassword -Database $DbName -Port $SqlPort

if (-not $SkipDb) {
    Write-Host "3) Veritabani kurulumu baslatiliyor..."
    $sqlcmdExists = Get-Command sqlcmd -ErrorAction SilentlyContinue
    if (-not $sqlcmdExists) {
        Write-Host "sqlcmd bulunamadi. SQL Server tools kurulu olmali."
        exit 1
    }

    Invoke-SqlCmdText -Server $SqlServer -Port $SqlPort -User $SqlUser -Password $SqlPassword `
        -Query "IF DB_ID('$DbName') IS NULL CREATE DATABASE [$DbName];"

    if ($DbInitScriptPath -ne "" -and (Test-Path $DbInitScriptPath)) {
        Write-Host "Veritabani scripti calistiriliyor: $DbInitScriptPath"
        Invoke-SqlCmdFile -Server $SqlServer -Port $SqlPort -User $SqlUser -Password $SqlPassword `
            -FilePath $DbInitScriptPath
    } elseif ($DbBackupPath -ne "" -and (Test-Path $DbBackupPath)) {
        Write-Host "Backup dosyasi bulundu ancak otomatik restore icin veri yolu gereklidir."
        Write-Host "Lutfen DB restore adimini manuel tamamlayin: $DbBackupPath"
    } else {
        Write-Host "DB init script veya backup bulunamadi, sadece database olusturuldu."
    }
}

Write-Host "Kurulum tamamlandi."

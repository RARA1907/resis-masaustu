# Setup Paket Notlari

Bu klasor, tek tik ile kurulum icin PowerShell tabanli setup icerir.

## Gerekli Dosyalar

- Uygulama cikti klasoru (varsayilan):
  - `RESISFRONT\bin\x86\Debug`
- Veritabani kurulum dosyasi (opsiyonel):
  - `db\init.sql` (yapilandirma scripti)
  - veya `db\backup.bak` (SQL Server yedegi)

## Calistirma

PowerShell'i **Yonetici** olarak acip:

```
.\Install.ps1 `
  -AppSourcePath "..\RESISFRONT\bin\x86\Debug" `
  -BackOfficeSourcePath "..\RESISBACKDLL\bin\Debug" `
  -SqlServer "localhost" `
  -SqlPort 1433 `
  -DbName "resis" `
  -SqlUser "sa" `
  -SqlPassword "123456" `
  -DbInitScriptPath ".\db\init.sql"

## Tek Tik (Musteri)

- Musteri tarafinda sadece `Install.cmd` calistirilir.
- `Install.cmd` otomatik olarak `Install.ps1` calistirir.

## Paket Hazirlama

Gelistirici makinesinde tek klasor paket icin:

```
.\MakePackage.ps1 -AppSourcePath "..\RESISFRONT\bin\x86\Debug" -OutputDir "..\Paket"
```
```

## Notlar

- `ResisAg.xml` dosyasi otomatik olusturulur: `C:\ResisRaporlar\ResisAg.xml`
- Veritabani scripti yoksa sadece uygulama kopyalanir ve baglanti dosyasi yazilir.

## Müşteri ekranı (WebView2)

Ana program klasöründe **tüm çıktı** olmalı (yalnızca EXE değil):

- `Microsoft.Web.WebView2.Core.dll`, `Microsoft.Web.WebView2.WinForms.dll`
- `runtimes\win-x86\native\WebView2Loader.dll` (uygulama 32 bit ise)

Ayrıca hedefte **Microsoft Edge WebView2 Runtime** (Evergreen) kurulu olsun.  
Eksik DLL veya yanlış mimari “yüklenemedi / bütünleştirilmiş kod” benzeri hatalara yol açar.


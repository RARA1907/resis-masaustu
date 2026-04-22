# Çalıştırma Talimatı

Bu doküman test ekibinin uygulamayı hızlıca çalıştırabilmesi için hazırlanmıştır.

## Ön Koşullar

- Windows 10/11
- .NET Framework 4.8
- POS entegrasyonu için gerekli DLL’ler:
  - `Bukka.PosIntegration.dll`
  - `IntegrationHub.dll`
  - `IntegrationHubCpp.dll`
- Platform: **x86**

## Kurulum / Kopyalama

1) `RESISFRONT` ve `RESISFRONTDLL` projelerini **x86** hedefiyle derleyin.
2) Aşağıdaki DLL’lerin uygulama çıktısında olduğundan emin olun:
   - `RESISFRONT\bin\x86\Debug\Bukka.PosIntegration.dll`
   - `RESISFRONT\bin\x86\Debug\IntegrationHub.dll`
   - `RESISFRONT\bin\x86\Debug\IntegrationHubCpp.dll`
3) Çalıştırma dosyası:
   - `RESISFRONT\bin\x86\Debug\RESISFRONT.exe`

## Çalıştırma

1) POS cihazını bağlayın.
2) c:\program files \Fayda REsis\On yuz\`RESISFRONT.exe` çalıştırın.
3)Masa seçimi yapın kullanıc kodu 3 ile giriş yapın açılan ürün ekleme ekranından istediğiniz ürünleri ekleyip gönder yapın 
4)sonrasında msa seçip hespa kapat yapıp oradan ödeme şeklini seçin hesap kapat derseniz direk tuatrı ile yazarkasaya gönderdirir,
5)aşağıdan rakam girip ödeme tipi seçip ekle derseniz paraçalı öde yapaıp ekleme yapar tüm hesap kapandığında yazarksaya gönderim sağlar

## Tek Tik Kurulum (Opsiyonel)

- `installer\Install.ps1` ile uygulama dosyalari kopyalanir ve `ResisAg.xml` olusturulur.
- DB init icin `installer\db\init.sql` veya `DbInitScriptPath` kullanilabilir.



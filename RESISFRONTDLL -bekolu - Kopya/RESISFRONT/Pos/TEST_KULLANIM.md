# POS Entegrasyon Test Formu Kullanım Kılavuzu

## Test Formunu Açma

### Yöntem 1: Ana Formdan Buton Ekle
Ana formda bir buton ekleyip şu kodu yazın:

```csharp
private void btnPosTest_Click(object sender, EventArgs e)
{
    frmPosTest frm = new frmPosTest();
    frm.ShowDialog();
}
```

### Yöntem 2: Direkt Kod ile Açma
Program.cs veya herhangi bir yerden:

```csharp
Application.Run(new frmPosTest());
```

### Yöntem 3: Visual Studio'dan
1. Solution Explorer'da `frmPosTest.cs` dosyasına sağ tık
2. "Set as StartUp Object" seç (geçici test için)

## Test Adımları

### 1. POS Bağlantı Ayarları

**Hugin için:**
- POS Tipi: Hugin (1)
- Device ID (CID): `FT30030833` (örnek)
- Password: `123456` (örnek)
- API URL: `https://hugin.bukkasoft.com/hugintps/TPSService`

**Pavo için:**
- POS Tipi: Pavo (2)
- Device ID: (boş bırakılabilir)
- Password: API Key
- API URL: `https://api.pavopay.dev/api/v1`

**Beko için:**
- POS Tipi: Beko (3)
- Device ID: OKC ID
- Password: API Key veya Token
- API URL: `https://api.tokeninc.com/api/v1`

**"Bağlan" butonuna bas** → Bağlantı durumu gösterilir

### 2. Tam Adisyon Gönderme Testi

1. Adisyon No seç (dropdown'dan)
2. **"Tam Adisyon Gönder"** butonuna bas
3. Sonuç ekranda görünecek

### 3. Parça Parça Ödeme Testi

1. Adisyon No seç
2. Ödeme Tutarı gir (ör: 300)
3. Ödeme Tipi seç (Nakit/Kredi Kartı)
4. **"Parça Parça Ödeme Gönder"** butonuna bas
5. Sonuç ekranda görünecek

**NOT:** Bu işlem `odeme_tbl`'a kayıt yapar ve POS'a gönderir.

### 4. Fiş Kesilmemiş Ödemeler

1. **"Fiş Kesilmemiş Ödemeler"** butonuna bas
2. DataGrid'de listelenir
3. Hangi ödemelerin fiş kesilmediğini görebilirsin

### 5. X Raporu Karşılaştırma

1. Başlangıç ve Bitiş tarihlerini seç
2. POS cihazından alınan **fiş sayısını** gir
3. **"X Raporu Karşılaştır"** butonuna bas
4. Sonuç gösterilir:
   - ✅ Eşleşiyor veya eksik → Sorun yok
   - ⚠️ Fazla fiş var → **VERGİ RİSKİ!**

## Önemli Notlar

1. **Veritabanı Kontrolü:**
   - `odeme_tbl` tablosunda `odeme_fis_kesildi` kolonu olmalı
   - Yoksa SQL hatası alırsın

2. **Test Öncesi:**
   - Gerçek POS cihazına bağlanmadan önce test ortamında dene
   - Yanlış fiş kesilmesini önlemek için

3. **Hata Durumları:**
   - Bağlantı hatası → API URL veya credentials kontrol et
   - SQL hatası → Veritabanı bağlantısını kontrol et
   - Fiş kesme hatası → POS cihazının durumunu kontrol et

## Test Senaryoları

### Senaryo 1: Basit Adisyon Gönderme
1. Hugin seç
2. Device ID ve Password gir
3. Bağlan
4. Bir adisyon seç
5. "Tam Adisyon Gönder" → Başarılı mı?

### Senaryo 2: Parça Parça Ödeme
1. Bağlan
2. Adisyon seç
3. 300 TL ödeme gir
4. "Parça Parça Ödeme Gönder" → Başarılı mı?
5. `odeme_tbl`'da `odeme_fis_kesildi = 1` olmuş mu kontrol et

### Senaryo 3: Fiş Kesilmemiş Ödemeler
1. Birkaç ödeme ekle (fiş kesmeden)
2. "Fiş Kesilmemiş Ödemeler" → Listeleniyor mu?

### Senaryo 4: X Raporu
1. Birkaç fiş kes
2. POS cihazından X raporu al
3. Fiş sayısını gir
4. Karşılaştır → Sonuç doğru mu?

## Sorun Giderme

**"Bağlantı başarısız" hatası:**
- API URL doğru mu?
- Internet bağlantısı var mı?
- Firewall engelliyor mu?

**"Adisyon bulunamadı" hatası:**
- Veritabanında adisyon var mı?
- `sip_detay_tbl` tablosunu kontrol et

**"odeme_fis_kesildi kolonu yok" hatası:**
- SQL script'i çalıştır:
```sql
ALTER TABLE odeme_tbl ADD odeme_fis_kesildi BIT DEFAULT 0;
```


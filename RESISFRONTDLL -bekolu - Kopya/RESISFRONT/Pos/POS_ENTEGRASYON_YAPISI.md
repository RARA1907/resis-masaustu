# POS Entegrasyon Yapısı - Parça Parça Ödeme Desteği

## Senaryolar

### Senaryo 1: Parça Parça Ödeme (Hesap Ekle)
**Akış:**
1. Müşteri "300 TL ödeyeceğim" diyor
2. Hesap kapat formunda "Hesap Ekle" butonuna basılıyor
3. Ödeme tipi seçiliyor (Nakit/Kredi Kartı)
4. **ÖNEMLİ: Hesap Ekle'de direk fiş kesilmez!**
   - Sadece `odeme_tbl`'a ödeme kaydı yapılır
   - `odeme_fis_kesildi = 0` olarak kaydedilir
   - Fiş kesimi ayrı bir işlemdir (kullanıcı seçer)
5. Diğer müşteriler de aynı şekilde ödeme ekleyebilir
6. **POS'a Gönderim:** Kullanıcı istediği zaman seçili ödemeler için POS'a gönderebilir
   - Tek ödeme için gönderilebilir
   - Birden fazla ödeme için gönderilebilir
   - Adisyon parçalama ile birlikte gönderilebilir

**NOT:** Tutar bazlı ödeme - hangi ürünlerden olduğu önemli değil. 
- Örnek: 1300 TL hesap, birisi 300 TL, birisi 500 TL, birisi 500 TL ödeyebilir
- Sadece tutar gönderilir, ürün detayı yok

### Senaryo 2: Adisyon Parçalama
**Akış:**
1. Hesap kapat formunda "Adisyon Parçala" butonuna basılıyor
2. Ürünler seçiliyor (2 kahve + 1 tavuk)
3. "Şu kadar ödeme" yapılıyor (ör: 50 TL)
4. Ödeme tipi seçiliyor (Nakit/Kredi Kartı)
5. **"POS'a Gönder" checkbox'ı kontrol ediliyor**
   - ✅ İşaretli ise → **Seçilen ürünler için POS'a gönderiliyor, fiş kesiliyor**
   - ❌ İşaretli değilse → Sadece ödeme kaydı yapılıyor, fiş kesilmiyor
6. Seçilen ürünler adisyondan düşüyor (`sip_temp_bolunen` güncelleniyor)
7. `odeme_tbl`'a kayıt yapılıyor
   - `odeme_fis_kesildi = 1` (eğer POS'a gönderildiyse)
   - `odeme_fis_kesildi = 0` (eğer gönderilmediyse)
8. Sonraki müşteriler aynı şekilde devam edebilir

**NOT:** Adisyon parçalamada ürün bazlı gönderim yapılır - seçilen ürünler detaylı olarak gönderilir

## Veritabanı Değişiklikleri

### `odeme_tbl` Tablosuna Eklenecek Kolon
```sql
ALTER TABLE odeme_tbl ADD odeme_fis_kesildi BIT DEFAULT 0;
```

**Açıklama:**
- `0` = Fiş kesilmedi (POS'a gönderilmedi)
- `1` = Fiş kesildi (POS'a gönderildi)

### Yeni Tablo: `odeme_pos_fis_tbl` (OPSİYONEL - İleride takip için)
```sql
CREATE TABLE odeme_pos_fis_tbl (
    fis_id INT PRIMARY KEY IDENTITY(1,1),
    odeme_id INT, -- odeme_tbl referansı
    pos_tipi INT, -- 1: Hugin, 2: Pavo, 3: Beko
    pos_device_id NVARCHAR(50),
    fis_no NVARCHAR(100), -- POS'tan dönen fiş numarası
    fis_tarih DATETIME,
    gonderim_tarihi DATETIME,
    gonderim_durumu BIT, -- 0: Başarısız, 1: Başarılı
    hata_mesaji NVARCHAR(MAX)
);
```

## Kod Yapısı

### 1. `PosOrderHelper` Güncellemeleri

#### Yeni Metod: `BuildOrderRequestFromPaymentAsync`
- Bir ödeme kaydı için POS request oluşturur
- Parça parça ödeme için kullanılır

#### Yeni Metod: `BuildOrderRequestFromSplitItemsAsync`
- Adisyon parçalama için seçilen ürünlerden POS request oluşturur
- Sadece seçilen ürünleri içerir

### 2. `frmHesapKapat` Güncellemeleri

#### `Ekle()` Metoduna Eklenecekler:
```csharp
// Ödeme kaydı yapıldıktan sonra
if (chkPosGonder.Checked && (SecilenOdemeTip == "1" || SecilenOdemeTip == "2"))
{
    // POS'a gönder
    var response = await PosOrderHelper.SendPaymentToPosAsync(...);
    if (response.IsSuccess)
    {
        // odeme_fis_kesildi = 1 yap
        UpdateOdemeFisKesildi(odeme_id, true);
    }
}
```

### 3. Adisyon Parçalama Güncellemeleri

#### `frmadisyoparcala` veya `frmAdisyonBol` Formuna:
- "POS'a Gönder" checkbox'ı eklenecek
- Parçalama işlemi sonrası POS'a gönderim yapılacak

## POS Gönderim Mantığı

### Parça Parça Ödeme İçin:
1. **Tutar bazlı:** Sadece ödenen tutar kadar gönderilir
2. **Ürün detayı YOK:** Hangi ürünlerden olduğu önemli değil
   - Örnek: 1300 TL adisyon, 300 TL ödeme → Sadece "PARÇALI ÖDEME - 300 TL" gönderilir
   - Ürün detayı gönderilmez, sadece tutar gönderilir
   - KDV: Varsayılan %10 (veya adisyonun genel KDV oranı)

### Adisyon Parçalama İçin:
1. **Ürün bazlı:** Sadece seçilen ürünler gönderilir
2. **Miktar bazlı:** Seçilen miktarlar gönderilir
   - Örnek: 2 kahve + 1 tavuk seçildi → Sadece bunlar detaylı olarak gönderilir
   - Her ürünün adı, miktarı, fiyatı ayrı ayrı gönderilir

## POS Gönderim Seçenekleri

### 1. Tek Ödeme İçin Gönderim
- Hesap kapat formunda seçili ödeme için "POS'a Gönder" butonu
- Sadece o ödeme için fiş kesilir

### 2. Birden Fazla Ödeme İçin Gönderim
- Seçili ödemeler için toplu gönderim
- Her ödeme ayrı fiş olarak kesilir

### 3. Adisyon Parçalama ile Gönderim
- Parçalama işlemi sırasında "POS'a Gönder" seçili ise
- Seçilen ürünler için fiş kesilir

## Önemli Notlar

1. **Fiş Kesme İşlemi - MANUEL:**
   - **Garson/Kasiyer tarafından manuel yapılır** (müşteri değil!)
   - "POS'a Gönder" butonu ile manuel olarak fiş kesilir
   - Otomatik fiş kesilmez, her zaman kullanıcı seçimi ile yapılır

2. **Fiş Kesildi Alanının Amacı:**
   - Bazı işlemler **hiç fiş kesmeden kapatılıyor** (ör: özel durumlar, açık hesap, vb.)
   - Bu durumu raporlarda göstermemiz lazım
   - `odeme_fis_kesildi = 0` olan kayıtlar → Fiş kesilmemiş ödemeler
   - `odeme_fis_kesildi = 1` olan kayıtlar → Fiş kesilmiş ödemeler

3. **X Raporu Kontrolü:**
   - POS cihazından alınan **X raporu** ile sistemdeki fiş sayısı karşılaştırılmalı
   - **Eksik fiş:** Sorun değil (bazı ödemeler fiş kesilmemiş olabilir)
   - **Fazla fiş:** **Vergi sorunu!** - Vergiciler ceza keser
   - Sistemdeki fiş sayısı ≤ POS cihazındaki fiş sayısı olmalı

4. **Adisyon Durumu:**
   - Parça parça ödeme yapıldığında adisyon kapanmaz
   - Sadece kalan tutar kadar ödeme yapılabilir
   - Son ödeme ile adisyon tamamen kapatılır

5. **Hesap Ekle vs POS Gönderim:**
   - **Hesap Ekle:** Sadece ödeme kaydı yapar, fiş kesilmez
   - **POS'a Gönderim:** Ayrı bir işlemdir, **garson/kasiyer manuel olarak yapar**
   - Bu sayede adisyonu parçalayıp tek seferde de fiş kesilebilir

6. **Tutar Bazlı Ödeme:**
   - Hangi ürünlerden olduğu önemli değil
   - Sadece tutar gönderilir
   - Ürün detayı gönderilmez

7. **POS Cihaz Seçimi:**
   - Her ödeme için aktif POS cihazı kullanılır
   - `YazarKasaTanim` tablosundan aktif cihaz alınır

8. **Hata Durumları:**
   - POS'a gönderim başarısız olursa `odeme_fis_kesildi = 0` kalır
   - Kullanıcıya hata mesajı gösterilir
   - Ödeme kaydı yine de yapılır (sonra tekrar gönderilebilir)

9. **Raporlama:**
   - Fiş kesilmemiş ödemeler raporu
   - Fiş kesilmiş ödemeler raporu
   - X raporu ile karşılaştırma raporu
   - Fazla fiş uyarısı (vergi riski)


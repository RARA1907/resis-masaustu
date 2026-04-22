# Beko POS Entegrasyonu - Kullanım Örnekleri

## Senaryo: Adisyon Seç Butonundan Gönderim

### Durum:
- Adisyon seç butonuna tıklandığında
- Yazarkasa tipi kontrolü yapılacak
- **Tip 3 = Beko'ya gönder**
- **Diğerleri = Hugin'e gönder** (mevcut sistem)

---

## Örnek 1: Basit Entegrasyon

```csharp
using Bukka.PosIntegration;
using Bukka.PosIntegration.Models;

// Form'unuzda
private int yazarkasaTipi = 3; // 3 = Beko
private readonly BukkaPosIntegration _bekoPos = BukkaPosIntegration.Instance;

private void btnAdisyonSec_Click(object sender, EventArgs e)
{
    // Yazarkasa tipine göre yönlendir
    if (yazarkasaTipi == 3)
    {
        BekoPosGonder();
    }
    else
    {
        HuginPosGonder(); // Mevcut sistem
    }
}

private void BekoPosGonder()
{
    // Adisyon bilgilerini hazırla
    var request = new SaleRequest
    {
        Items = new List<SaleItem>
        {
            new SaleItem
            {
                Name = "Hamburger",
                Price = 50.00m,
                VatRate = 20m,
                Quantity = 1
            }
        },
        Payment = new PaymentInfo
        {
            PaymentType = PaymentType.Cash,
            Amount = 50.00m
        }
    };

    // Beko'ya gönder
    SaleResult result = _bekoPos.ProcessSale(request);

    if (result.Success)
    {
        MessageBox.Show("✅ Başarılı!");
    }
    else
    {
        MessageBox.Show($"❌ Hata: {result.Message}");
    }
}
```

---

## Örnek 2: DataGridView'den Veri Alma

```csharp
private SaleRequest GetAdisyonFromDataGridView()
{
    var request = new SaleRequest
    {
        Items = new List<SaleItem>(),
        Payment = new PaymentInfo()
    };

    // DataGridView'den ürünleri al
    foreach (DataGridViewRow row in dgvAdisyon.Rows)
    {
        if (row.IsNewRow) continue;

        request.Items.Add(new SaleItem
        {
            Name = row.Cells["UrunAdi"].Value.ToString(),
            Price = Convert.ToDecimal(row.Cells["Fiyat"].Value),
            VatRate = Convert.ToDecimal(row.Cells["KDV"].Value),
            Quantity = Convert.ToInt32(row.Cells["Miktar"].Value),
            PluNo = row.Cells["PLU"].Value != null 
                ? Convert.ToInt32(row.Cells["PLU"].Value) 
                : null
        });
    }

    // Toplam tutarı hesapla
    decimal toplam = request.Items.Sum(i => i.TotalPrice);

    // Ödeme tipini al
    PaymentType odemeTipi = PaymentType.Cash;
    if (radioKart.Checked)
        odemeTipi = PaymentType.CreditCard;
    else if (radioYemekKarti.Checked)
        odemeTipi = PaymentType.FoodCard;

    request.Payment = new PaymentInfo
    {
        PaymentType = odemeTipi,
        Amount = toplam
    };

    // İndirim varsa ekle
    if (txtIndirim.Text != "" && decimal.TryParse(txtIndirim.Text, out decimal indirim))
    {
        request.DiscountAmount = indirim;
        request.DiscountType = 0; // Sabit tutar
        request.DiscountIsSurcharge = false;
        request.DiscountDescription = "Müşteri İndirimi";
    }

    return request;
}
```

---

## Örnek 3: Veritabanından Veri Alma

```csharp
private SaleRequest GetAdisyonFromDatabase(int adisyonId)
{
    // Veritabanından adisyon bilgilerini al
    var adisyon = db.Adisyonlar.FirstOrDefault(a => a.Id == adisyonId);
    var urunler = db.AdisyonUrunleri.Where(u => u.AdisyonId == adisyonId).ToList();

    var request = new SaleRequest
    {
        Items = new List<SaleItem>(),
        Payment = new PaymentInfo(),
        Note = adisyon.Not
    };

    // Ürünleri ekle
    foreach (var urun in urunler)
    {
        request.Items.Add(new SaleItem
        {
            Name = urun.UrunAdi,
            Price = urun.BirimFiyat,
            VatRate = urun.KDVOrani,
            Quantity = urun.Miktar,
            PluNo = urun.PluNo
        });
    }

    // Ödeme bilgisi
    request.Payment = new PaymentInfo
    {
        PaymentType = OdemeTipiToPaymentType(adisyon.OdemeTipi),
        Amount = adisyon.ToplamTutar
    };

    // İndirim
    if (adisyon.IndirimTutari > 0)
    {
        request.DiscountAmount = adisyon.IndirimTutari;
        request.DiscountType = adisyon.IndirimTipi;
        request.DiscountIsSurcharge = false;
        request.DiscountDescription = adisyon.IndirimAciklama;
    }

    return request;
}

private PaymentType OdemeTipiToPaymentType(string tip)
{
    switch (tip)
    {
        case "Nakit": return PaymentType.Cash;
        case "KrediKarti": return PaymentType.CreditCard;
        case "YemekKarti": return PaymentType.FoodCard;
        default: return PaymentType.Cash;
    }
}
```

---

## Örnek 4: Async Kullanım (UI Thread'i Bloklamamak İçin)

```csharp
private async void btnAdisyonSec_Click(object sender, EventArgs e)
{
    btnAdisyonSec.Enabled = false;
    Cursor = Cursors.WaitCursor;

    try
    {
        if (yazarkasaTipi == 3)
        {
            // Async olarak Beko'ya gönder
            SaleResult result = await Task.Run(() =>
            {
                var request = GetAdisyonBilgileri();
                return _bekoPos.ProcessSale(request);
            });

            if (result.Success)
            {
                MessageBox.Show("✅ Başarılı!");
            }
            else
            {
                MessageBox.Show($"❌ Hata: {result.Message}");
            }
        }
        else
        {
            HuginPosGonder();
        }
    }
    finally
    {
        btnAdisyonSec.Enabled = true;
        Cursor = Cursors.Default;
    }
}
```

---

## Örnek 5: Yazarkasa Tipi Ayarı

```csharp
// Ayar dosyasından veya veritabanından oku
private int GetYazarkasaTipi()
{
    // Örnek 1: Ayar dosyasından
    // return Properties.Settings.Default.YazarkasaTipi;

    // Örnek 2: Veritabanından
    // return db.Ayarlar.FirstOrDefault()?.YazarkasaTipi ?? 1;

    // Örnek 3: ComboBox'tan
    // return (int)cmbYazarkasaTipi.SelectedValue;

    // Şimdilik sabit
    return 3; // 3 = Beko
}

private void btnAdisyonSec_Click(object sender, EventArgs e)
{
    int yazarkasaTipi = GetYazarkasaTipi();

    if (yazarkasaTipi == 3)
    {
        BekoPosGonder();
    }
    else
    {
        HuginPosGonder();
    }
}
```

---

## Örnek 6: Hata Yönetimi ve Loglama

```csharp
private void BekoPosGonder()
{
    try
    {
        var request = GetAdisyonBilgileri();
        SaleResult result = _bekoPos.ProcessSale(request);

        if (result.Success)
        {
            // Başarılı - logla
            Logger.Info($"Adisyon {request.Note} başarıyla gönderildi. Fiş No: {result.ReceiptNo}");

            // Veritabanına kaydet
            SavePaymentToDatabase(result);

            MessageBox.Show("✅ Satış başarılı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            // Hata - logla
            Logger.Error($"Adisyon gönderim hatası: {result.Message}");

            // Ödeme reddi kontrolü
            if (result.PaymentResult != null && !result.PaymentResult.Approved)
            {
                Logger.Warning($"Kart ödemesi reddedildi: {result.PaymentResult.Message}");
            }

            MessageBox.Show($"❌ Hata: {result.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    catch (Exception ex)
    {
        // Exception - logla
        Logger.Error($"Beko POS exception: {ex.Message}", ex);
        MessageBox.Show($"Sistem hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

private void SavePaymentToDatabase(SaleResult result)
{
    // Örnek: Veritabanına kaydet
    // db.PosIslemleri.Add(new PosIslem
    // {
    //     FişNo = result.ReceiptNo,
    //     OnayKodu = result.PaymentResult?.AuthCode,
    //     Tarih = DateTime.Now,
    //     Basarili = result.Success
    // });
    // db.SaveChanges();
}
```

---

## Örnek 7: İndirimli Satış

```csharp
private SaleRequest GetAdisyonBilgileri()
{
    var request = new SaleRequest
    {
        Items = GetUrunler(),
        Payment = GetOdemeBilgisi()
    };

    // İndirim kontrolü
    decimal indirimTutari = GetIndirimTutari();
    if (indirimTutari > 0)
    {
        request.DiscountAmount = indirimTutari;
        request.DiscountType = GetIndirimTipi(); // 0 = Sabit, 1 = Yüzde
        request.DiscountIsSurcharge = false;
        request.DiscountDescription = GetIndirimAciklama();
    }

    return request;
}

private decimal GetIndirimTutari()
{
    // Form'dan al
    if (decimal.TryParse(txtIndirim.Text, out decimal indirim))
        return indirim;

    // Veya veritabanından
    // return db.Adisyonlar.FirstOrDefault(a => a.Id == adisyonId)?.IndirimTutari ?? 0;

    return 0;
}
```

---

## Test Senaryosu

### Test 1: Basit Nakit Satış
```csharp
// Yazarkasa tipi = 3 (Beko)
yazarkasaTipi = 3;
btnAdisyonSec_Click(null, null);
// Beklenen: Beko POS'a gönderilmeli
```

### Test 2: Kart Ödemesi
```csharp
// Kart ödemesi seçili
radioKart.Checked = true;
yazarkasaTipi = 3;
btnAdisyonSec_Click(null, null);
// Beklenen: Beko POS'a gönderilmeli, POS cevabı beklenmeli
```

### Test 3: Hugin'e Gönderim
```csharp
// Yazarkasa tipi = 1 (Hugin)
yazarkasaTipi = 1;
btnAdisyonSec_Click(null, null);
// Beklenen: Hugin POS'a gönderilmeli (mevcut sistem)
```

---

## Kontrol Listesi

- [ ] `Bukka.PosIntegration.dll` referansı eklendi
- [ ] Using direktifleri eklendi
- [ ] Yazarkasa tipi kontrolü yapılıyor
- [ ] Tip 3 ise Beko'ya gönderiliyor
- [ ] Diğer tiplerde Hugin'e gönderiliyor
- [ ] Hata yönetimi yapılıyor
- [ ] UI thread bloklanmıyor (async kullanım)
- [ ] Sonuç kontrolü yapılıyor
- [ ] Loglama yapılıyor (opsiyonel)

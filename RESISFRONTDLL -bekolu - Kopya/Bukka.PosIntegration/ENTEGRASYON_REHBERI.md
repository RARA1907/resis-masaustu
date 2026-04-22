# 🚀 Bukka.PosIntegration - Hızlı Entegrasyon Rehberi

## 📦 ADIM 1: DLL'leri Yükleme

### Gerekli Dosyalar:
1. `Bukka.PosIntegration.dll` - Ana DLL
2. `IntegrationHub.dll` - Beko POS iletişim DLL'i
3. Native DLL'ler (cihazla birlikte gelir)

### Visual Studio'da Referans Ekleme:

1. **Solution Explorer**'da projenize sağ tıklayın
2. **"Add" → "Reference" → "Browse"** seçin
3. `Bukka.PosIntegration.dll` dosyasını seçin
4. **"OK"** tıklayın

### ⚠️ ÖNEMLİ: Platform Ayarı

Projenizin **Platform Target** ayarını kontrol edin:
- Visual Studio: **Proje Özellikleri → Build → Platform Target → x86**
- Bu DLL x86 (32-bit) için derlenmiştir

---

## 📝 ADIM 2: Using Direktifi Ekleme

Kod dosyanızın en üstüne ekleyin:

```csharp
using Bukka.PosIntegration;
using Bukka.PosIntegration.Models;
```

---

## 💻 ADIM 3: Temel Kullanım - Tek Satış

### Basit Örnek (Nakit Ödeme):

```csharp
// 1. DLL Instance'ını al (Singleton - her zaman aynı)
var posIntegration = BukkaPosIntegration.Instance;

// 2. Satış isteği hazırla
var request = new SaleRequest
{
    Items = new List<SaleItem>
    {
        new SaleItem
        {
            Name = "Hamburger Menü",
            Price = 45.50m,        // TL cinsinden
            VatRate = 20m,         // %20 KDV
            Quantity = 2,          // 2 adet
            PluNo = 1001           // Opsiyonel: PLU numarası
        },
        new SaleItem
        {
            Name = "Kola",
            Price = 8.00m,
            VatRate = 20m,
            Quantity = 1
        }
    },
    Payment = new PaymentInfo
    {
        PaymentType = PaymentType.Cash,  // Nakit
        Amount = 99.00m                   // Toplam: (45.50 × 2) + 8.00
    }
};

// 3. Satışı işle
SaleResult result = posIntegration.ProcessSale(request);

// 4. Sonucu kontrol et
if (result.Success)
{
    Console.WriteLine("✅ Satış başarılı!");
    Console.WriteLine($"Fiş No: {result.ReceiptNo}");
    Console.WriteLine($"Mesaj: {result.Message}");
}
else
{
    Console.WriteLine($"❌ Hata: {result.Message}");
}
```

---

## 💳 ADIM 4: Kart Ödemesi

```csharp
var request = new SaleRequest
{
    Items = new List<SaleItem>
    {
        new SaleItem
        {
            Name = "Pizza",
            Price = 75.00m,
            VatRate = 20m,
            Quantity = 1
        }
    },
    Payment = new PaymentInfo
    {
        PaymentType = PaymentType.CreditCard,  // Kredi Kartı
        Amount = 75.00m
    }
};

// ⚠️ ÖNEMLİ: Kart ödemelerinde metod POS cevabı gelene kadar BEKLER (max 30 saniye)
SaleResult result = posIntegration.ProcessSale(request);

if (result.Success && result.PaymentResult?.Approved == true)
{
    Console.WriteLine("✅ Kart onaylandı!");
    Console.WriteLine($"Onay Kodu: {result.PaymentResult.AuthCode}");
}
else
{
    Console.WriteLine($"❌ Kart reddedildi: {result.Message}");
}
```

---

## 🎁 ADIM 5: İndirimli Satış

### Sabit Tutar İndirimi (10 TL):

```csharp
var request = new SaleRequest
{
    Items = new List<SaleItem>
    {
        new SaleItem
        {
            Name = "Hamburger Menü",
            Price = 45.50m,
            VatRate = 20m,
            Quantity = 2
        }
    },
    Payment = new PaymentInfo
    {
        PaymentType = PaymentType.Cash,
        Amount = 81.00m  // (45.50 × 2) - 10 TL = 81 TL
    },
    // İndirim bilgileri
    DiscountAmount = 10.00m,        // 10 TL indirim
    DiscountType = 0,                // 0 = Sabit tutar
    DiscountIsSurcharge = false,     // false = İndirim
    DiscountDescription = "Müşteri İndirimi"
};

SaleResult result = posIntegration.ProcessSale(request);
```

### Yüzde İndirimi (%10):

```csharp
var request = new SaleRequest
{
    Items = new List<SaleItem> { /* ürünler */ },
    Payment = new PaymentInfo { /* ödeme */ },
    DiscountAmount = 10m,            // %10 indirim
    DiscountType = 1,                 // 1 = Yüzde
    DiscountIsSurcharge = false,      // false = İndirim
    DiscountDescription = "Kampanya İndirimi"
};

SaleResult result = posIntegration.ProcessSale(request);
```

---

## 🔄 ADIM 6: Gerçek Senaryo - Restoran Otomasyonu

```csharp
public class PosService
{
    private readonly BukkaPosIntegration _posIntegration;

    public PosService()
    {
        _posIntegration = BukkaPosIntegration.Instance;
    }

    /// <summary>
    /// Siparişi POS'a gönder ve ödeme al
    /// </summary>
    public bool ProcessOrder(Order order, PaymentType paymentType, decimal discountAmount = 0)
    {
        try
        {
            // SaleRequest hazırla
            var request = new SaleRequest
            {
                Items = order.Items.Select(item => new SaleItem
                {
                    Name = item.ProductName,
                    Price = item.UnitPrice,
                    VatRate = item.VatRate,
                    Quantity = item.Quantity,
                    PluNo = item.PluNo
                }).ToList(),
                Payment = new PaymentInfo
                {
                    PaymentType = paymentType,
                    Amount = order.TotalAmount - discountAmount
                },
                Note = order.Note  // Fiş notu (opsiyonel)
            };

            // İndirim varsa ekle
            if (discountAmount > 0)
            {
                request.DiscountAmount = discountAmount;
                request.DiscountType = 0;  // Sabit tutar
                request.DiscountIsSurcharge = false;
                request.DiscountDescription = "Sipariş İndirimi";
            }

            // POS'a gönder
            SaleResult result = _posIntegration.ProcessSale(request);

            if (result.Success)
            {
                // Başarılı - veritabanına kaydet
                SavePaymentToDatabase(order.Id, result);
                return true;
            }
            else
            {
                // Hata - logla
                LogError($"POS hatası: {result.Message}");
                return false;
            }
        }
        catch (Exception ex)
        {
            LogError($"POS işlemi hatası: {ex.Message}");
            return false;
        }
    }
}
```

---

## 📊 ADIM 7: Sonuç Kontrolü

```csharp
SaleResult result = posIntegration.ProcessSale(request);

// Başarı kontrolü
if (result.Success)
{
    // ✅ Başarılı
    string receiptNo = result.ReceiptNo;  // Fiş numarası (varsa)
    string message = result.Message;      // Başarı mesajı
    
    // Ödeme detayları (varsa)
    if (result.PaymentResult != null)
    {
        bool approved = result.PaymentResult.Approved;
        PaymentType paymentType = result.PaymentResult.PaymentType;
        string authCode = result.PaymentResult.AuthCode;  // Kart onay kodu
        string paymentMessage = result.PaymentResult.Message;
    }
}
else
{
    // ❌ Hata
    string errorMessage = result.Message;  // Hata mesajı
    // Kullanıcıya göster veya logla
}
```

---

## ⚠️ ÖNEMLİ NOTLAR

### 1. Thread Safety
- DLL thread-safe çalışır
- Aynı anda sadece **bir satış** işlenir
- İkinci çağrı reddedilir (1 saniye timeout)

### 2. Kart Ödemeleri
- `ProcessSale()` metodu **POS cevabı gelene kadar BEKLER**
- Maksimum 30 saniye timeout
- UI thread'ini bloklar - `Task.Run()` içinde çağırın:

```csharp
await Task.Run(() =>
{
    var result = posIntegration.ProcessSale(request);
    // UI güncellemesi
});
```

### 3. Nakit Ödemeler
- Hemen döner (POS cevabı beklemez)
- Fiş otomatik kesilir

### 4. Cihaz Bağlantısı
- DLL **otomatik olarak** cihaza bağlanır
- Manuel bağlantı yönetimi **GEREKMEZ**
- Cihaz koparsa otomatik yeniden bağlanır

### 5. Fiyat Formatı
- Tüm fiyatlar **TL cinsinden** gönderilir
- DLL otomatik olarak kuruş cinsine çevirir
- **KURUŞ cinsine çevirmeyin!**

---

## 🔧 Hata Durumları

### Cihaz Bağlı Değil
```csharp
{
    Success = false,
    Message = "POS cihazına bağlanılamadı. Lütfen cihazın bağlı ve açık olduğundan emin olun."
}
```

### Kart Reddedildi
```csharp
{
    Success = false,
    Message = "Kart ödemesi reddedildi: Yetersiz bakiye",
    PaymentResult = {
        Approved = false,
        PaymentType = CreditCard
    }
}
```

### Sepet Boş
```csharp
{
    Success = false,
    Message = "Sepet boş! En az bir ürün eklenmelidir."
}
```

---

## 📞 Örnek Kullanım Senaryoları

### Senaryo 1: Basit Nakit Satış
```csharp
var request = new SaleRequest
{
    Items = new List<SaleItem>
    {
        new SaleItem { Name = "Çay", Price = 5.00m, VatRate = 20m, Quantity = 1 }
    },
    Payment = new PaymentInfo { PaymentType = PaymentType.Cash, Amount = 5.00m }
};

var result = BukkaPosIntegration.Instance.ProcessSale(request);
```

### Senaryo 2: Çoklu Ürün + İndirim
```csharp
var request = new SaleRequest
{
    Items = new List<SaleItem>
    {
        new SaleItem { Name = "Hamburger", Price = 50.00m, VatRate = 20m, Quantity = 2 },
        new SaleItem { Name = "Kola", Price = 8.00m, VatRate = 20m, Quantity = 2 }
    },
    Payment = new PaymentInfo { PaymentType = PaymentType.CreditCard, Amount = 98.00m },
    DiscountAmount = 10.00m,
    DiscountType = 0,
    DiscountIsSurcharge = false,
    DiscountDescription = "Müşteri İndirimi"
};

var result = BukkaPosIntegration.Instance.ProcessSale(request);
```

### Senaryo 3: Yemek Kartı Ödemesi
```csharp
var request = new SaleRequest
{
    Items = new List<SaleItem>
    {
        new SaleItem { Name = "Öğle Menüsü", Price = 35.00m, VatRate = 10m, Quantity = 1 }
    },
    Payment = new PaymentInfo { PaymentType = PaymentType.FoodCard, Amount = 35.00m }
};

var result = BukkaPosIntegration.Instance.ProcessSale(request);
```

---

## ✅ Kontrol Listesi

Entegrasyon öncesi kontrol edin:

- [ ] `Bukka.PosIntegration.dll` referansı eklendi
- [ ] Platform Target = **x86** olarak ayarlandı
- [ ] `IntegrationHub.dll` ve native DLL'ler mevcut
- [ ] POS cihazı bağlı ve açık
- [ ] Using direktifleri eklendi
- [ ] `BukkaPosIntegration.Instance` kullanılıyor
- [ ] Fiyatlar TL cinsinden gönderiliyor
- [ ] Hata kontrolü yapılıyor (`result.Success`)

---

**Son Güncelleme:** 2024

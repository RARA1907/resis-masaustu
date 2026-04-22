# Bukka.PosIntegration - Kullanım Kılavuzu

## 📋 İçindekiler

1. [Genel Bakış](#genel-bakış)
2. [Kurulum](#kurulum)
3. [Otomatik Cihaz Bağlantısı](#otomatik-cihaz-bağlantısı)
4. [Temel Satış Akışı](#temel-satış-akışı)
5. [Veri Modelleri](#veri-modelleri)
6. [Ödeme Türlerine Göre Davranış](#ödeme-türlerine-göre-davranış)
7. [Örnek Kullanım](#örnek-kullanım)
8. [Hata Senaryoları](#hata-senaryoları)
9. [En Sık Yapılan Hatalar](#en-sık-yapılan-hatalar)
10. [Canlı Ortam Notları](#canlı-ortam-notları)

---

## 1. Genel Bakış

### DLL Ne Yapar?

`Bukka.PosIntegration` DLL'i, restoran otomasyonunuz ile Beko yazar kasa arasında köprü görevi görür. Restoran programınızın POS cihazı detaylarını bilmesine gerek kalmaz. Tek bir metod çağrısı ile:

- Ürünleri POS cihazına gönderir
- Fişi bastırır
- Ödeme alır (nakit, kredi kartı, yemek kartı)
- Sonucu geri döndürür

### Hangi Problemi Çözer?

**Önceki Durum:**
- Restoran programı POS protokolünü bilmek zorundaydı
- Her ödeme türü için farklı kod yazılıyordu
- Kart ödemelerinde POS cevabı bekleme mantığı her yerde tekrarlanıyordu
- Cihaz bağlantı yönetimi karmaşıktı

**DLL ile:**
- Restoran programı sadece `ProcessSale()` metodunu çağırır
- Tüm POS detayları DLL içinde gizlenir
- Otomatik bağlantı yönetimi
- Thread-safe çalışma garantisi

### Hangi POS Cihazları İçin Tasarlanmıştır?

- **Beko yazar kasa** (kablolu bağlantı)
- `IntegrationHub.dll` kullanarak çalışır
- Windows x86 (32-bit) platform hedeflidir

---

## 2. Kurulum

### Gerekli DLL'ler

1. **Bukka.PosIntegration.dll** - Ana DLL
2. **IntegrationHub.dll** - Beko POS ile iletişim için (DLL içinde otomatik kopyalanır)
3. **Native bağımlılıklar** - IntegrationHub.dll'in gerektirdiği native DLL'ler (cihazla birlikte gelir)

### Platform Uyarıları

⚠️ **ÖNEMLİ:** Bu DLL **x86 (32-bit)** platform için derlenmiştir.

- Projeniz **x64** ise, `AnyCPU` veya `x86` olarak değiştirin
- Visual Studio'da: Proje Özellikleri → Build → Platform Target → **x86**
- .NET CLI'de: `dotnet build -p:PlatformTarget=x86`

### Projeye Referans Ekleme

#### Visual Studio ile:

1. Solution Explorer'da projenize sağ tıklayın
2. "Add" → "Reference" → "Browse"
3. `Bukka.PosIntegration.dll` dosyasını seçin
4. "OK" tıklayın

#### .NET CLI ile:

```bash
dotnet add reference "path/to/Bukka.PosIntegration.dll"
```

### NuGet Paketi (Gelecek)

Şu an için DLL dosyasını doğrudan referans olarak eklemeniz gerekir. Gelecekte NuGet paketi olarak dağıtılabilir.

---

## 3. Otomatik Cihaz Bağlantısı

### DLL Cihazı Ne Zaman Bağlar?

DLL, **ilk kullanımda otomatik olarak** cihaza bağlanmaya çalışır:

```csharp
// İlk çağrıda otomatik bağlantı başlatılır
var integration = BukkaPosIntegration.Instance;
```

### Zaten Bağlıysa Ne Yapar?

- DLL, cihazın zaten bağlı olup olmadığını kontrol eder
- Bağlıysa **yeniden bağlanmaya çalışmaz**
- Mevcut bağlantıyı kullanır

### Cihaz Koparsa Davranış

- `ProcessSale()` çağrıldığında cihaz bağlı değilse:
  - DLL otomatik olarak yeniden bağlanmaya çalışır
  - 20 saniye içinde bağlanamazsa `Success = false` döner
  - `Message` alanında hata detayı bulunur

### Manuel Bağlantı Yönetimi

⚠️ **ÖNEMLİ:** DLL otomatik bağlantı yönetir. Manuel olarak bağlantı açıp kapatmanıza gerek **YOKTUR**.

---

## 4. Temel Satış Akışı

### ProcessSale Metodu Ne Yapar?

`ProcessSale()` metodu, satış işleminin **tamamını** yönetir:

1. **Cihaz Kontrolü**
   - Cihaz bağlı mı kontrol eder
   - Bağlı değilse otomatik bağlanır

2. **Sepet Oluşturma**
   - `SaleRequest.Items` içindeki ürünleri POS formatına çevirir
   - Fiyatları kuruş cinsine dönüştürür (TL × 100)

3. **Ödeme İşleme**
   - Ödeme türüne göre farklı akış uygular:
     - **Nakit:** Ürünler + ödeme tek seferde gönderilir
     - **Kart/Yemek Kartı:** Ürünler önce, ödeme sonra gönderilir

4. **POS Cevabı Bekleme**
   - Kart/yemek kartı ödemelerinde POS cevabı beklenir
   - Nakit ödemelerde bekleme yoktur

5. **Fiş Kapatma**
   - Ödeme başarılıysa fiş otomatik kapatılır
   - Kart reddedilirse fiş açık kalır

### İçeride Hangi Adımlar Çalışır?

```
ProcessSale() çağrıldığında:

1. Thread-safe kontrol (aynı anda tek satış)
   ↓
2. Cihaz bağlantı kontrolü
   ↓
3. SaleRequest validasyonu
   ↓
4. Internal modellere dönüşüm
   ↓
5. Ödeme türüne göre akış:
   
   NAKİT:
   ├─ Ürünler + nakit ödeme → TEK basket
   ├─ POS'a gönder
   └─ Başarılı → Sonuç dön
   
   KART/YEMEK KARTI:
   ├─ Ürünler → POS'a gönder
   ├─ Kart ödemesi → POS'a gönder
   ├─ POS cevabı BEKLE (30 saniye timeout)
   ├─ Onay → Fişi kapat
   └─ Ret → Hata dön, fiş açık kal
```

---

## 5. Veri Modelleri

### SaleRequest (Giriş)

Restoran programınızdan DLL'e gönderilecek veri modeli.

#### SaleItem

| Alan | Tip | Zorunlu | Açıklama |
|------|-----|---------|----------|
| `Name` | `string` | ✅ | Ürün adı (fişte görünecek) |
| `PluNo` | `int?` | ❌ | PLU numarası (varsa) |
| `Price` | `decimal` | ✅ | Birim fiyat (TL cinsinden) |
| `VatRate` | `decimal` | ✅ | KDV oranı (örn: 20 = %20) |
| `Quantity` | `int` | ✅ | Miktar (adet) |

**Örnek:**
```csharp
new SaleItem
{
    Name = "Hamburger Menü",
    PluNo = 1001,
    Price = 45.50m,
    VatRate = 20m,  // %20 KDV
    Quantity = 2
}
```

#### PaymentInfo

| Alan | Tip | Zorunlu | Açıklama |
|------|-----|---------|----------|
| `PaymentType` | `PaymentType` | ✅ | Ödeme tipi (Cash, CreditCard, FoodCard) |
| `Amount` | `decimal` | ✅ | Ödeme tutarı (TL cinsinden) |

**Örnek:**
```csharp
new PaymentInfo
{
    PaymentType = PaymentType.CreditCard,
    Amount = 91.00m  // 2 × 45.50 TL
}
```

#### SaleRequest

| Alan | Tip | Zorunlu | Açıklama |
|------|-----|---------|----------|
| `Items` | `List<SaleItem>` | ✅ | Satış öğeleri (en az 1 adet) |
| `Payment` | `PaymentInfo` | ✅ | Ödeme bilgisi |
| `IsInvoice` | `bool` | ❌ | Fatura mı? (varsayılan: false) |
| `DiscountAmount` | `decimal` | ❌ | İndirim/Arttırım tutarı (TL veya yüzde) |
| `DiscountType` | `int` | ❌ | 0 = Sabit tutar (TL), 1 = Yüzde |
| `DiscountIsSurcharge` | `bool` | ❌ | true = Arttırım, false = İndirim (varsayılan: false) |
| `DiscountDescription` | `string` | ❌ | İndirim/Arttırım açıklaması (varsayılan: "INDIRIM") |
| `Note` | `string` | ❌ | Fiş notu |

### SaleResult (Çıkış)

DLL'den restoran programınıza dönen sonuç modeli.

#### SaleResult

| Alan | Tip | Açıklama |
|------|-----|----------|
| `Success` | `bool` | İşlem başarılı mı? |
| `Message` | `string` | Sonuç mesajı (başarı/hata) |
| `ReceiptNo` | `string?` | Fiş numarası (varsa) |
| `PaymentResult` | `PaymentResult?` | Ödeme detayları (varsa) |

#### PaymentResult

| Alan | Tip | Açıklama |
|------|-----|----------|
| `Approved` | `bool` | Ödeme onaylandı mı? |
| `PaymentType` | `PaymentType` | Ödeme tipi |
| `Message` | `string` | Ödeme mesajı |
| `AuthCode` | `string?` | Onay kodu (kart ise) |

### PaymentType Enum

```csharp
public enum PaymentType
{
    Cash = 0,        // Nakit
    CreditCard = 1,  // Kredi Kartı
    FoodCard = 2     // Yemek Kartı
}
```

---

## 6. Ödeme Türlerine Göre Davranış

### Nakit Ödeme

**Davranış:**
- Ürünler ve nakit ödeme **TEK basket** içinde POS'a gönderilir
- POS fiziksel tuş istemeden fişi otomatik keser
- Hesap otomatik kapanır
- POS cevabı beklenmez (anında başarılı kabul edilir)

**Neden Otomatik Kapanır?**
- Nakit ödeme fiziksel bir işlem değildir
- POS cihazından onay beklenmez
- Basket içinde ödeme bilgisi olduğu için POS otomatik fişi keser

**Örnek Akış:**
```
1. ProcessSale() çağrılır (PaymentType = Cash)
2. Ürünler + nakit ödeme → TEK JSON basket
3. POS'a gönderilir
4. 500ms bekleme
5. Success = true döner
```

### Kredi Kartı Ödeme

**Davranış:**
- Ürünler **önce** POS'a gönderilir (fiş satırları oluşur)
- Kart ödemesi **ayrı** gönderilir
- **POS cevabı BEKLENİR** (30 saniye timeout)
- Onay gelirse → fiş kapatılır
- Ret gelirse → fiş açık kalır, hata döner

**Neden POS Cevabı Beklenir?**
- Kart ödemesi banka onayı gerektirir
- POS cihazı banka ile iletişime geçer
- Onay/ret cevabı gelene kadar işlem tamamlanmış sayılmaz
- `ProcessSale()` metodu **POS cevabı gelene kadar dönmez**

**Örnek Akış:**
```
1. ProcessSale() çağrılır (PaymentType = CreditCard)
2. Ürünler → POS'a gönderilir
3. Kart ödemesi → POS'a gönderilir
4. ⏳ POS cevabı beklenir (30 saniye)
5a. Onay gelirse:
    ├─ Fiş kapatılır
    └─ Success = true, AuthCode dolu
5b. Ret gelirse:
    ├─ Fiş açık kalır
    └─ Success = false, Message = "Kart reddedildi"
```

### Yemek Kartı Ödeme

**Davranış:**
- Kredi kartı ile **aynı** akış
- Ürünler önce, ödeme sonra
- POS cevabı beklenir
- Onay → fiş kapatılır
- Ret → fiş açık kalır

**Fark:**
- `PaymentType = FoodCard` kullanılır
- POS cihazı yemek kartı terminali ile iletişime geçer

---

## 7. Örnek Kullanım

### Temel Kullanım

**Adım 1: DLL Instance'ı Al**

```csharp
// Singleton pattern - her zaman aynı instance
var posIntegration = BukkaPosIntegration.Instance;
```

**Adım 2: SaleRequest Hazırla**

```csharp
var request = new SaleRequest
{
    Items = new List<SaleItem>
    {
        new SaleItem
        {
            Name = "Hamburger Menü",
            PluNo = 1001,
            Price = 45.50m,
            VatRate = 20m,
            Quantity = 2
        },
        new SaleItem
        {
            Name = "Kola",
            PluNo = 2001,
            Price = 8.00m,
            VatRate = 20m,
            Quantity = 2
        }
    },
    Payment = new PaymentInfo
    {
        PaymentType = PaymentType.CreditCard,
        Amount = 107.00m  // (45.50 × 2) + (8.00 × 2)
    }
};
```

**Adım 3: ProcessSale Çağır**

```csharp
SaleResult result = posIntegration.ProcessSale(request);
```

**Adım 4: Sonucu Kontrol Et**

```csharp
if (result.Success)
{
    // Başarılı
    Console.WriteLine($"Fiş No: {result.ReceiptNo}");
    Console.WriteLine($"Mesaj: {result.Message}");
    
    if (result.PaymentResult != null)
    {
        Console.WriteLine($"Ödeme Onaylandı: {result.PaymentResult.Approved}");
        if (result.PaymentResult.AuthCode != null)
        {
            Console.WriteLine($"Onay Kodu: {result.PaymentResult.AuthCode}");
        }
    }
}
else
{
    // Hata
    Console.WriteLine($"Hata: {result.Message}");
}
```

### Restoran Otomasyonu Entegrasyonu

**Senaryo:** Sipariş tamamlandı, ödeme alınacak.

```csharp
// Restoran programınızdan gelen sipariş verisi
var order = GetOrderFromDatabase(orderId);

// SaleRequest oluştur
var saleRequest = new SaleRequest
{
    Items = order.Items.Select(item => new SaleItem
    {
        Name = item.ProductName,
        PluNo = item.PluNo,
        Price = item.UnitPrice,
        VatRate = item.VatRate,
        Quantity = item.Quantity
    }).ToList(),
    Payment = new PaymentInfo
    {
        PaymentType = order.PaymentType == "Cash" 
            ? PaymentType.Cash 
            : PaymentType.CreditCard,
        Amount = order.TotalAmount
    }
};

// POS'a gönder
var result = BukkaPosIntegration.Instance.ProcessSale(saleRequest);

// Sonucu veritabanına kaydet
if (result.Success)
{
    SavePaymentToDatabase(orderId, result);
    MarkOrderAsPaid(orderId);
}
else
{
    LogError($"POS hatası: {result.Message}");
    ShowErrorToUser(result.Message);
}
```

### Nakit Ödeme Örneği

```csharp
var cashRequest = new SaleRequest
{
    Items = new List<SaleItem> { /* ... */ },
    Payment = new PaymentInfo
    {
        PaymentType = PaymentType.Cash,
        Amount = 100.00m
    }
};

var result = BukkaPosIntegration.Instance.ProcessSale(cashRequest);
// Nakit ödemede hemen döner (POS cevabı beklemez)
```

### Kart Ödeme Örneği

```csharp
var cardRequest = new SaleRequest
{
    Items = new List<SaleItem> { /* ... */ },
    Payment = new PaymentInfo
    {
        PaymentType = PaymentType.CreditCard,
        Amount = 100.00m
    }
};

var result = BukkaPosIntegration.Instance.ProcessSale(cardRequest);
// Kart ödemede POS cevabı gelene kadar bekler (max 30 saniye)
// Bu süre içinde metod dönmez
```

### İndirim Örneği

**Sabit Tutar İndirimi (10 TL indirim):**
```csharp
var requestWithDiscount = new SaleRequest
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
        Amount = 81.00m  // (45.50 × 2) - 10 TL indirim = 81 TL
    },
    DiscountAmount = 10.00m,        // 10 TL indirim
    DiscountType = 0,                // 0 = Sabit tutar
    DiscountIsSurcharge = false,     // false = İndirim
    DiscountDescription = "Müşteri İndirimi"
};

var result = BukkaPosIntegration.Instance.ProcessSale(requestWithDiscount);
```

**Yüzde İndirimi (%10 indirim):**
```csharp
var requestWithPercentDiscount = new SaleRequest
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
        PaymentType = PaymentType.CreditCard,
        Amount = 81.90m  // (45.50 × 2) - %10 = 81.90 TL
    },
    DiscountAmount = 10m,            // %10 indirim
    DiscountType = 1,                 // 1 = Yüzde
    DiscountIsSurcharge = false,      // false = İndirim
    DiscountDescription = "Kampanya İndirimi"
};

var result = BukkaPosIntegration.Instance.ProcessSale(requestWithPercentDiscount);
```

**Arttırım Örneği (Servis Ücreti):**
```csharp
var requestWithSurcharge = new SaleRequest
{
    Items = new List<SaleItem> { /* ... */ },
    Payment = new PaymentInfo { /* ... */ },
    DiscountAmount = 5.00m,           // 5 TL arttırım
    DiscountType = 0,                 // 0 = Sabit tutar
    DiscountIsSurcharge = true,       // true = Arttırım
    DiscountDescription = "Servis Ücreti"
};

var result = BukkaPosIntegration.Instance.ProcessSale(requestWithSurcharge);
```

**Önemli Notlar:**
- İndirim/Arttırım **otomatik olarak** POS cihazına gönderilir
- `DiscountAmount <= 0` ise indirim gönderilmez
- Yüzde indirimlerde `DiscountAmount` tam sayı olarak yuvarlanır (örn: 10.5 → 11)
- Sabit tutar indirimlerde `DiscountAmount` TL cinsinden gönderilir (kuruş cinsine otomatik çevrilir)

---

## 8. Hata Senaryoları

### POS Bağlı Değil

**Durum:** Cihaz fiziksel olarak bağlı değil veya kapalı.

**DLL Davranışı:**
- Otomatik bağlanmaya çalışır
- 20 saniye içinde bağlanamazsa hata döner

**Dönen Sonuç:**
```csharp
{
    Success = false,
    Message = "POS cihazına bağlanılamadı. Lütfen cihazın bağlı ve açık olduğundan emin olun.",
    ReceiptNo = null,
    PaymentResult = null
}
```

**Uygulama Ne Yapmalı?**
- Kullanıcıya hata mesajını göster
- Cihaz kontrolü yapmasını iste
- Tekrar deneme seçeneği sun

### Kart Reddi

**Durum:** Kart ödemesi banka tarafından reddedildi.

**DLL Davranışı:**
- POS cevabı beklenir
- Ret cevabı gelirse fiş **açık kalır**
- `Success = false` döner

**Dönen Sonuç:**
```csharp
{
    Success = false,
    Message = "Kart ödemesi reddedildi: Yetersiz bakiye",
    ReceiptNo = null,
    PaymentResult = {
        Approved = false,
        PaymentType = CreditCard,
        Message = "Kart ödemesi reddedildi: Yetersiz bakiye",
        AuthCode = null
    }
}
```

**Uygulama Ne Yapmalı?**
- Kullanıcıya ret mesajını göster
- Farklı ödeme yöntemi seçeneği sun
- Siparişi iptal etme seçeneği sun
- **ÖNEMLİ:** Sipariş veritabanında "ödeme bekliyor" olarak işaretle

### POS Cevap Vermedi

**Durum:** Kart ödemesi gönderildi ama 30 saniye içinde cevap gelmedi.

**DLL Davranışı:**
- 30 saniye timeout
- Timeout sonrası `Success = false` döner
- Fiş açık kalır

**Dönen Sonuç:**
```csharp
{
    Success = false,
    Message = "Kart ödemesi için POS cevabı alınamadı (timeout)",
    ReceiptNo = null,
    PaymentResult = {
        Approved = false,
        PaymentType = CreditCard,
        Message = "POS cevabı alınamadı",
        AuthCode = null
    }
}
```

**Uygulama Ne Yapmalı?**
- Kullanıcıya timeout mesajını göster
- POS cihazını kontrol etmesini iste
- Tekrar deneme seçeneği sun
- **ÖNEMLİ:** Sipariş durumunu "belirsiz" olarak işaretle

### Native DLL Bulunamadı

**Durum:** `IntegrationHub.dll` veya native bağımlılıklar bulunamadı.

**DLL Davranışı:**
- `ProcessSale()` çağrıldığında exception fırlatır
- `Success = false` döner

**Dönen Sonuç:**
```csharp
{
    Success = false,
    Message = "Satış işlemi sırasında hata: IntegrationHub.dll bulunamadı",
    ReceiptNo = null,
    PaymentResult = null
}
```

**Uygulama Ne Yapmalı?**
- DLL dosyalarının doğru konumda olduğunu kontrol et
- Native bağımlılıkların yüklü olduğunu kontrol et
- Sistem yöneticisine bildir

### Sepet Boş

**Durum:** `SaleRequest.Items` boş veya null.

**DLL Davranışı:**
- Validasyon hatası
- `Success = false` döner

**Dönen Sonuç:**
```csharp
{
    Success = false,
    Message = "Sepet boş! En az bir ürün eklenmelidir.",
    ReceiptNo = null,
    PaymentResult = null
}
```

**Uygulama Ne Yapmalı?**
- Sepet kontrolü yap
- Kullanıcıya "Sepet boş" mesajı göster

### Aynı Anda İki Satış

**Durum:** `ProcessSale()` aynı anda iki kez çağrıldı.

**DLL Davranışı:**
- Thread-safe mekanizma devreye girer
- İkinci çağrı 1 saniye içinde lock alamazsa hata döner

**Dönen Sonuç:**
```csharp
{
    Success = false,
    Message = "Başka bir satış işlemi devam ediyor, lütfen bekleyin.",
    ReceiptNo = null,
    PaymentResult = null
}
```

**Uygulama Ne Yapmalı?**
- Kullanıcıya "Lütfen bekleyin" mesajı göster
- İlk satış tamamlanana kadar butonları devre dışı bırak

---

## 9. En Sık Yapılan Hatalar

### ❌ Hata 1: Kart Ödemeyi Basket ile Göndermek

**Yanlış Düşünce:**
> "Kart ödemesini de basket içine koyup tek seferde göndereyim."

**Neden Yanlış?**
- Kart ödemesi POS cevabı gerektirir
- Basket içinde kart ödemesi varsa POS cevabı bekleme mekanizması çalışmaz
- DLL otomatik olarak kart ödemelerini ayrı gönderir

**Doğru Kullanım:**
```csharp
// DLL otomatik olarak doğru akışı uygular
var request = new SaleRequest
{
    Items = items,
    Payment = new PaymentInfo
    {
        PaymentType = PaymentType.CreditCard,  // DLL bunu algılar
        Amount = total
    }
};
// ProcessSale() çağrısı yeterli
```

### ❌ Hata 2: POS Cevabı Beklemeden Success Kabul Etmek

**Yanlış Kod:**
```csharp
var result = posIntegration.ProcessSale(request);
if (result.Success)  // ❌ YANLIŞ - Kart ödemesinde henüz cevap gelmemiş olabilir
{
    // Hemen siparişi "ödendi" olarak işaretle
}
```

**Neden Yanlış?**
- `ProcessSale()` kart ödemelerinde POS cevabı gelene kadar **dönmez**
- Eğer döndüyse zaten cevap gelmiş demektir
- Ancak `Success = false` ise ret gelmiş demektir

**Doğru Kullanım:**
```csharp
var result = posIntegration.ProcessSale(request);
if (result.Success && result.PaymentResult?.Approved == true)
{
    // Gerçekten onaylandı
    MarkOrderAsPaid();
}
else
{
    // Ret veya hata
    ShowError(result.Message);
}
```

### ❌ Hata 3: Aynı Anda İki Satış Başlatmak

**Yanlış Kod:**
```csharp
// UI'da iki butona aynı anda tıklandı
Task.Run(() => posIntegration.ProcessSale(request1));
Task.Run(() => posIntegration.ProcessSale(request2));  // ❌ Çakışma
```

**Neden Yanlış?**
- POS cihazı aynı anda iki satış işleyemez
- DLL thread-safe ama ikinci çağrı reddedilir

**Doğru Kullanım:**
```csharp
// UI'da butonları devre dışı bırak
btnProcessSale.Enabled = false;

var result = posIntegration.ProcessSale(request);
// Sonuç geldikten sonra butonu tekrar aktif et
btnProcessSale.Enabled = true;
```

### ❌ Hata 4: Manuel Bağlantı Yönetimi

**Yanlış Düşünce:**
> "Önce bağlan, sonra satış yap, sonra bağlantıyı kes."

**Neden Yanlış?**
- DLL otomatik bağlantı yönetir
- Manuel bağlantı açıp kapatmak gereksizdir
- Hatta sorun çıkarabilir

**Doğru Kullanım:**
```csharp
// Sadece ProcessSale() çağır, DLL gerisini halleder
var result = BukkaPosIntegration.Instance.ProcessSale(request);
```

### ❌ Hata 5: Fiyatları Kuruş Cinsine Çevirmek

**Yanlış Kod:**
```csharp
new SaleItem
{
    Price = 45.50m * 100  // ❌ YANLIŞ - DLL zaten çeviriyor
}
```

**Neden Yanlış?**
- DLL içinde fiyatlar otomatik kuruş cinsine çevrilir
- Siz TL cinsinden gönderin

**Doğru Kullanım:**
```csharp
new SaleItem
{
    Price = 45.50m  // ✅ DOĞRU - TL cinsinden
}
```

---

## 10. Canlı Ortam Notları

### Performans

**Beklenen Süreler:**
- **Nakit ödeme:** ~500ms - 1 saniye
- **Kart ödemesi:** ~3-10 saniye (banka cevabına bağlı)
- **Timeout:** 30 saniye (kart ödemeleri için)

**Optimizasyon İpuçları:**
- `ProcessSale()` senkron bir metod olduğu için UI thread'ini bloklar
- UI uygulamalarında `Task.Run()` içinde çağırın:
  ```csharp
  await Task.Run(() => 
  {
      var result = posIntegration.ProcessSale(request);
      // UI güncellemesi
  });
  ```

### Günlük Kullanım

**Sabah Açılış:**
- İlk `ProcessSale()` çağrısı biraz daha uzun sürebilir (otomatik bağlantı)
- Sonraki çağrılar daha hızlıdır

**Gün İçi:**
- Cihaz koparsa DLL otomatik yeniden bağlanır
- Kullanıcı müdahalesi gerekmez

**Akşam Kapanış:**
- DLL'den bağlantıyı kapatmanıza gerek yok
- Uygulama kapanınca otomatik temizlenir

### Kasa Başı Davranışı

**Kart Ödemesi Sırasında:**
- `ProcessSale()` çağrıldığında metod **POS cevabı gelene kadar dönmez**
- Bu süre içinde UI donabilir (normal)
- Kullanıcıya "Kart işlemi yapılıyor, lütfen bekleyin" mesajı gösterin

**Nakit Ödemesi:**
- Hemen döner
- Fiş otomatik kesilir

**Hata Durumunda:**
- Ret mesajını kullanıcıya gösterin
- Farklı ödeme yöntemi seçeneği sunun
- Siparişi iptal etme seçeneği sunun

### Loglama

DLL içinde loglama yapılmaz (production için). Hata durumlarında `SaleResult.Message` alanını kullanın:

```csharp
var result = posIntegration.ProcessSale(request);
if (!result.Success)
{
    // Loglama sisteminize kaydedin
    Logger.LogError($"POS hatası: {result.Message}");
}
```

### Thread Safety

- DLL thread-safe çalışır
- Aynı anda sadece bir `ProcessSale()` çağrısı işlenir
- İkinci çağrı reddedilir (1 saniye timeout)

### Exception Handling

DLL içinde tüm exception'lar yakalanır ve `SaleResult` içine konur. Dışarıya exception fırlatılmaz:

```csharp
// Try-catch gerekmez (ama önerilir)
var result = posIntegration.ProcessSale(request);
// Exception fırlatılmaz, result.Success kontrol edin
```

---

## 📞 Destek

Sorularınız için:
- Kod içindeki XML dokümantasyonları okuyun
- `SaleResult.Message` alanındaki hata mesajlarını kontrol edin
- POS cihazının bağlı ve açık olduğundan emin olun

---

**Son Güncelleme:** 2024



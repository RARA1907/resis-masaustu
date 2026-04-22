# POS Entegrasyon Katmanı

Bu katman, restoran otomasyonu için çoklu POS (Point of Sale) entegrasyonlarını yönetmek üzere tasarlanmıştır.

## Özellikler

- ✅ **Çoklu POS Desteği**: Hugin, Pavo ve Beko (Token) entegrasyonları
- ✅ **Unified Interface**: Tüm POS sistemleri için ortak arayüz
- ✅ **Factory Pattern**: Kolay provider seçimi ve oluşturma
- ✅ **Local & Cloud Support**: Hem yerel hem bulut entegrasyonları
- ✅ **Döviz Desteği**: Beko için döviz ile ödeme desteği
- ✅ **E-Fatura Desteği**: E-fatura özellikleri

## Yapı

```
RESISFRONT/Pos/
├── Interfaces/
│   └── IPosProvider.cs          # Ana interface
├── Base/
│   └── BasePosProvider.cs       # Base abstract class
├── Providers/
│   ├── HuginPosProvider.cs      # Hugin entegrasyonu
│   ├── PavoPosProvider.cs       # Pavo entegrasyonu
│   └── BekoPosProvider.cs       # Beko (Token) entegrasyonu
├── PosProviderFactory.cs        # Factory pattern
├── PosOrderHelper.cs            # Helper metodlar
└── PosIntegrationExample.cs    # Kullanım örnekleri

RESISFRONT/Models/Pos/Common/
├── PosOrderItem.cs              # Sipariş kalemi modeli
├── PosPaymentItem.cs            # Ödeme kalemi modeli
├── PosCustomerInfo.cs           # Müşteri bilgileri modeli
├── PosOrderRequest.cs           # Sipariş isteği modeli
├── PosOrderResponse.cs          # Sipariş yanıtı modeli
└── PosConfiguration.cs          # POS konfigürasyon modeli
```

## Kullanım

### 1. Basit Kullanım (Hugin)

```csharp
// Konfigürasyon
var config = new PosConfiguration
{
    DeviceId = "FT30030833",
    Password = "123456",
    PosType = 1, // Hugin
    IsLocal = false
};

// Provider oluştur
IPosProvider provider = new HuginPosProvider();
provider.SetConfiguration(config);

// Sipariş gönder
var request = await PosOrderHelper.BuildOrderRequestFromAdisyonAsync(sqlCon, adisyonNo);
var response = await provider.SendOrderAsync(request);

if (response.IsSuccess)
    MessageBox.Show("✅ Başarılı: " + response.Message);
else
    MessageBox.Show("❌ Hata: " + response.Message);
```

### 2. Factory ile Kullanım

```csharp
// Factory ile provider oluştur
var config = new PosConfiguration
{
    DeviceId = cid,
    Password = password,
    PosType = 1 // 1: Hugin, 2: Pavo, 3: Beko
};

IPosProvider provider = PosProviderFactory.CreateProvider(
    PosProviderFactory.PosProviderType.Hugin, 
    config
);

// Helper ile sipariş gönder
var response = await PosOrderHelper.SendOrderToPosAsync(provider, sqlCon, adisyonNo);
```

### 3. Veritabanından POS Bilgisi ile Kullanım

```csharp
// Veritabanından POS bilgilerini çek
SqlCommand cmd = new SqlCommand(@"
    SELECT YazarKasaCid, YazarKasaPass, YazarKasaTip 
    FROM YazarKasaTanim 
    WHERE YazarKasaId = @id", sqlCon);
cmd.Parameters.AddWithValue("@id", yazarKasaId);

using (SqlDataReader dr = cmd.ExecuteReader())
{
    if (dr.Read())
    {
        var config = new PosConfiguration
        {
            DeviceId = dr["YazarKasaCid"].ToString(),
            Password = dr["YazarKasaPass"].ToString(),
            PosType = Convert.ToInt32(dr["YazarKasaTip"])
        };

        IPosProvider provider = PosProviderFactory.CreateProvider(
            (PosProviderFactory.PosProviderType)config.PosType, 
            config
        );

        var response = await PosOrderHelper.SendOrderToPosAsync(provider, sqlCon, adisyonNo);
    }
}
```

### 4. Döviz ile Ödeme (Beko)

```csharp
var config = new PosConfiguration
{
    DeviceId = deviceId,
    Password = password,
    PosType = 3 // Beko
};

IPosProvider provider = new BekoPosProvider();
provider.SetConfiguration(config);

var request = await PosOrderHelper.BuildOrderRequestFromAdisyonAsync(sqlCon, adisyonNo);

// Döviz ödemesi ekle (USD)
request.Payments.Clear();
request.Payments.Add(new PosPaymentItem
{
    Amount = request.TotalAmount - request.DiscountAmount,
    PaymentType = PosPaymentType.CurrencyCreditCard,
    CurrencyId = 1 // 1: USD, 2: EUR, 3: GBP, 4: RUB, 5: JPY
});

var response = await provider.SendOrderAsync(request);
```

## Mevcut Kod Entegrasyonu

Mevcut `Huginonlinebas()` metodunu şu şekilde güncelleyebilirsiniz:

```csharp
private async void Huginonlinebas()
{
    string adisyonNo = frmAnaForm.adisyonNo;
    string cid = GetSelectedCid();
    string password = GetSelectedPassword();

    if (string.IsNullOrEmpty(cid))
    {
        MessageBox.Show("Lütfen geçerli bir yazar kasa seçin.");
        return;
    }

    if (sqlCon.State == ConnectionState.Closed)
        sqlCon.Open();

    // YENİ YAPI İLE KULLANIM
    var config = new PosConfiguration
    {
        DeviceId = cid,
        Password = password,
        PosType = 1, // Hugin
        IsLocal = false
    };

    IPosProvider provider = new HuginPosProvider();
    provider.SetConfiguration(config);

    var response = await PosOrderHelper.SendOrderToPosAsync(provider, sqlCon, adisyonNo);

    if (response.IsSuccess)
        MessageBox.Show("✅ Adisyon yazarkasaya aktarıldı.", "Başarılı", 
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    else
        MessageBox.Show("❌ Aktarılamadı.\nHata: " + response.Message, "Hata", 
            MessageBoxButtons.OK, MessageBoxIcon.Error);
}
```

## POS Tipleri

| Tip | Değer | Provider | Notlar |
|-----|-------|----------|--------|
| Hugin | 1 | HuginPosProvider | Mevcut entegrasyon |
| Pavo | 2 | PavoPosProvider | Cloud API |
| Beko | 3 | BekoPosProvider | Token X Platform, döviz desteği |

## Ödeme Tipleri

- `Cash` (0): Nakit
- `CreditCard` (1): Kredi kartı
- `FoodCard` (2): Yemek kartı
- `Check` (3): Çek
- `Currency` (4): Döviz nakit
- `CurrencyCreditCard` (5): Döviz kredi kartı

## Döviz Tipleri (Beko)

- 1: ABD Doları (USD)
- 2: Euro (EUR)
- 3: İngiliz Sterlini (GBP)
- 4: Rus Rublesi (RUB)
- 5: Japon Yeni (JPY)

## Veritabanı Yapısı

POS cihazları `YazarKasaTanim` tablosunda saklanır:

```sql
CREATE TABLE YazarKasaTanim (
    YazarKasaId INT PRIMARY KEY,
    YazarKasaAdi NVARCHAR(100),
    YazarKasaCid NVARCHAR(50),      -- Device ID
    YazarKasaPass NVARCHAR(50),     -- Password/API Key
    YazarKasaTip INT                -- 1: Hugin, 2: Pavo, 3: Beko
)
```

## Yeni POS Entegrasyonu Ekleme

Yeni bir POS entegrasyonu eklemek için:

1. `IPosProvider` interface'ini implement eden yeni bir class oluşturun
2. `BasePosProvider`'dan türetin
3. `PosProviderFactory`'ye yeni tipi ekleyin
4. Provider'ı `Providers/` klasörüne ekleyin

Örnek:

```csharp
public class NewPosProvider : BasePosProvider
{
    public override string ProviderName => "NewPOS";
    
    public override async Task<PosOrderResponse> SendOrderAsync(PosOrderRequest request)
    {
        // Implementasyon
    }
}
```

## Notlar

- Sistemler genelde local'de çalışıyor, bu yüzden IP/Port desteği de mevcut
- Cloud entegrasyonlar için API URL ve authentication key kullanılıyor
- E-fatura desteği 9900 TL üzeri için otomatik aktif oluyor
- Tüm provider'lar async/await pattern kullanıyor


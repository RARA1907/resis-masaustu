namespace Bukka.PosIntegration.Models
{
    /// <summary>
    /// Ödeme isteği modeli
    /// </summary>
    public class PaymentRequest
    {
        /// <summary>
        /// Fiş tutarı (kuruş cinsinden)
        /// </summary>
        public decimal FisTutari { get; set; }

        /// <summary>
        /// Fatura tutarı (kuruş cinsinden, fatura kesiliyorsa)
        /// </summary>
        public decimal? FaturaTutari { get; set; }

        /// <summary>
        /// Ödeme tipi
        /// </summary>
        public OdemeTipi OdemeTipi { get; set; }

        /// <summary>
        /// Fatura kesilecek mi?
        /// </summary>
        public bool IsFatura { get; set; }

        /// <summary>
        /// Sipariş numarası (opsiyonel)
        /// </summary>
        public string SiparisNo { get; set; }

        /// <summary>
        /// Açıklama (opsiyonel)
        /// </summary>
        public string Description { get; set; }
    }

    /// <summary>
    /// Ürün gönderme isteği modeli
    /// </summary>
    public class ProductRequest
    {
        /// <summary>
        /// Ürün kodu
        /// </summary>
        public string UrunKodu { get; set; } = string.Empty;

        /// <summary>
        /// Ürün adı
        /// </summary>
        public string UrunAdi { get; set; } = string.Empty;

        /// <summary>
        /// Fiyat (kuruş cinsinden)
        /// </summary>
        public decimal Fiyat { get; set; }

        /// <summary>
        /// KDV oranı (yüzde, örn: 20 için %20 KDV)
        /// </summary>
        public int KdvOrani { get; set; }

        /// <summary>
        /// Grup kodu (section number)
        /// </summary>
        public int GrupKodu { get; set; }

        /// <summary>
        /// PLU numarası
        /// </summary>
        public int PluNo { get; set; }

        /// <summary>
        /// Miktar (opsiyonel, varsayılan 1)
        /// </summary>
        public decimal Quantity { get; set; } = 1m;
    }

    /// <summary>
    /// PLU tanımlama isteği modeli
    /// </summary>
    public class PluRequest
    {
        /// <summary>
        /// PLU numarası
        /// </summary>
        public int PluNo { get; set; }

        /// <summary>
        /// Ürün adı
        /// </summary>
        public string UrunAdi { get; set; } = string.Empty;

        /// <summary>
        /// Fiyat (kuruş cinsinden)
        /// </summary>
        public decimal Fiyat { get; set; }

        /// <summary>
        /// KDV oranı (yüzde)
        /// </summary>
        public int KdvOrani { get; set; }

        /// <summary>
        /// Grup kodu (section number)
        /// </summary>
        public int GrupKodu { get; set; }

        /// <summary>
        /// Barkod (opsiyonel)
        /// </summary>
        public string Barcode { get; set; }
    }

    /// <summary>
    /// Grup tanımlama isteği modeli
    /// </summary>
    public class GroupRequest
    {
        /// <summary>
        /// Grup kodu (section number)
        /// </summary>
        public int GrupKodu { get; set; }

        /// <summary>
        /// Grup adı
        /// </summary>
        public string GrupAdi { get; set; } = string.Empty;

        /// <summary>
        /// KDV oranı (yüzde)
        /// </summary>
        public int KdvOrani { get; set; }

        /// <summary>
        /// Varsayılan fiyat (kuruş cinsinden, opsiyonel)
        /// </summary>
        public decimal? VarsayilanFiyat { get; set; }
    }

    /// <summary>
    /// Bağlantı seçenekleri
    /// </summary>
    public class ConnectOptions
    {
        /// <summary>
        /// Bağlantı tipi (Kablolu/Kablosuz)
        /// </summary>
        public ConnectionType ConnectionType { get; set; }

        /// <summary>
        /// Cihaz adı/ID (kablolu için)
        /// </summary>
        public string DeviceIdentifier { get; set; }

        /// <summary>
        /// API endpoint URL (kablosuz için)
        /// </summary>
        public string ApiEndpoint { get; set; }

        /// <summary>
        /// API key (kablosuz için)
        /// </summary>
        public string ApiKey { get; set; }

        /// <summary>
        /// Timeout süresi (saniye, varsayılan 30)
        /// </summary>
        public int TimeoutSeconds { get; set; } = 30;

        /// <summary>
        /// Simülatör modunda çalış (test için)
        /// </summary>
        public bool UseSimulator { get; set; } = false;
    }
}




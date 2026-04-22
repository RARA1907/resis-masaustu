namespace Bukka.PosIntegration.Models
{
    /// <summary>
    /// Bağlantı sonucu
    /// </summary>
    public class ConnectResult
    {
        /// <summary>
        /// İşlem başarılı mı?
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Hata kodu (varsa)
        /// </summary>
        public string ErrorCode { get; set; }

        /// <summary>
        /// Hata mesajı (varsa)
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Cihaz ID
        /// </summary>
        public string DeviceId { get; set; }

        /// <summary>
        /// Ham cevap (debug için)
        /// </summary>
        public string RawResponse { get; set; }
    }

    /// <summary>
    /// Temel response modeli
    /// </summary>
    public class BaseResponse
    {
        /// <summary>
        /// İşlem başarılı mı?
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Hata kodu (varsa)
        /// </summary>
        public string ErrorCode { get; set; }

        /// <summary>
        /// Hata mesajı (varsa)
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Ham cevap (debug için)
        /// </summary>
        public string RawResponse { get; set; }
    }

    /// <summary>
    /// Ödeme response modeli
    /// </summary>
    public class PaymentResponse : BaseResponse
    {
        /// <summary>
        /// Fiş numarası
        /// </summary>
        public string ReceiptNo { get; set; }

        /// <summary>
        /// Z raporu numarası
        /// </summary>
        public int? ZNo { get; set; }

        /// <summary>
        /// İşlem numarası
        /// </summary>
        public string TransactionNo { get; set; }

        /// <summary>
        /// Fatura numarası (fatura kesildiyse)
        /// </summary>
        public string InvoiceNo { get; set; }
    }

    /// <summary>
    /// Ürün gönderme response modeli
    /// </summary>
    public class ProductResponse : BaseResponse
    {
        /// <summary>
        /// Gönderilen ürün kodu
        /// </summary>
        public string UrunKodu { get; set; }

        /// <summary>
        /// Toplam tutar (kuruş cinsinden)
        /// </summary>
        public decimal? TotalAmount { get; set; }
    }

    /// <summary>
    /// PLU tanımlama response modeli
    /// </summary>
    public class PluResponse : BaseResponse
    {
        /// <summary>
        /// Tanımlanan PLU numarası
        /// </summary>
        public int? PluNo { get; set; }
    }

    /// <summary>
    /// Grup tanımlama response modeli
    /// </summary>
    public class GroupResponse : BaseResponse
    {
        /// <summary>
        /// Tanımlanan grup kodu
        /// </summary>
        public int? GrupKodu { get; set; }
    }
}




namespace Bukka.PosIntegration.Models
{
    /// <summary>
    /// Satış sonucu - dışarıya dönen veri
    /// </summary>
    public class SaleResult
    {
        /// <summary>
        /// İşlem başarılı mı?
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Mesaj
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Fiş numarası (varsa)
        /// </summary>
        public string ReceiptNo { get; set; }

        /// <summary>
        /// Ödeme sonucu
        /// </summary>
        public PaymentResult PaymentResult { get; set; }
    }

    /// <summary>
    /// Ödeme sonucu
    /// </summary>
    public class PaymentResult
    {
        /// <summary>
        /// Ödeme onaylandı mı?
        /// </summary>
        public bool Approved { get; set; }

        /// <summary>
        /// Ödeme tipi
        /// </summary>
        public PaymentType PaymentType { get; set; }

        /// <summary>
        /// Mesaj
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Onay kodu (kart ise)
        /// </summary>
        public string AuthCode { get; set; }
    }
}



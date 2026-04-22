namespace Bukka.PosIntegration.Models
{
    /// <summary>
    /// Ödeme sonucu - dışarıya döndürülecek detaylı bilgi
    /// </summary>
    public class PaymentResult
    {
        public bool Success { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentSummary { get; set; } = string.Empty;
        public List<PaymentDetail> PaymentDetails { get; set; } = new List<PaymentDetail>();
        public string RawDeviceResponse { get; set; } = string.Empty;
        public string ReceiptNo { get; set; }
        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// Ödeme detayı
    /// </summary>
    public class PaymentDetail
    {
        public PaymentType PaymentType { get; set; }
        public decimal Amount { get; set; }
        public bool Status { get; set; }
        public string BankName { get; set; }
        public string CardType { get; set; }
        public string AuthCode { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}


namespace Bukka.PosIntegration.Models
{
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

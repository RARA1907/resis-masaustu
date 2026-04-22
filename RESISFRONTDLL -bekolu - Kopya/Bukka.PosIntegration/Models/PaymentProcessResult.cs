using System.Collections.Generic;

namespace Bukka.PosIntegration.Models
{
    /// <summary>
    /// Ödeme işleme sonucu
    /// </summary>
    public class PaymentProcessResult
    {
        public bool Success { get; set; }
        public bool HasCardPayment { get; set; }
        public bool AllPaymentsApproved { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<PaymentDetail> PaymentDetails { get; set; }
    }
}


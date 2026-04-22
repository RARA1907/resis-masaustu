namespace Bukka.PosIntegration.Models
{
    /// <summary>
    /// Ödeme durumu
    /// </summary>
    public enum PaymentState
    {
        /// <summary>
        /// Beklemede - POS'a gönderildi, cevap bekleniyor
        /// </summary>
        Pending = 0,

        /// <summary>
        /// Onaylandı - POS'tan onay geldi
        /// </summary>
        Approved = 1,

        /// <summary>
        /// Reddedildi - POS'tan ret geldi
        /// </summary>
        Declined = 2
    }
}


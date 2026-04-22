namespace Bukka.PosIntegration.Models
{
    /// <summary>
    /// Dışarıdan gelecek ödeme giriş modeli
    /// </summary>
    public class PaymentInputModel
    {
        public decimal TotalAmount { get; set; }
        public List<PaymentPart> PaymentParts { get; set; } = new List<PaymentPart>();
    }

    /// <summary>
    /// Ödeme parçası (parçalı ödeme için)
    /// </summary>
    public class PaymentPart
    {
        public PaymentType PaymentType { get; set; }
        public decimal Amount { get; set; }
    }

    /// <summary>
    /// Ödeme türü
    /// </summary>
    public enum PaymentType
    {
        Nakit = 1,
        KrediKarti = 3,
        YemekKarti = 7
    }
}


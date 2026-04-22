using System;

namespace RESISFRONT.Models.Pos.Common
{
    /// <summary>
    /// Ödeme kalemi - tüm POS sistemleri için ortak model
    /// </summary>
    public class PosPaymentItem
    {
        public decimal Amount { get; set; }
        public PosPaymentType PaymentType { get; set; }
        public int? CurrencyId { get; set; } // Döviz kullanılıyorsa (1:USD, 2:EUR, 3:GBP, 4:RUB, 5:JPY)
        public int InstallmentNo { get; set; } // Taksit sayısı
        public string ReferenceCode { get; set; }
        public string CardNumber { get; set; }
    }

    /// <summary>
    /// Ödeme tipleri
    /// </summary>
    public enum PosPaymentType
    {
        Cash = 0,              // Nakit
        CreditCard = 1,        // Kredi kartı
        FoodCard = 2,          // Yemek kartı
        Check = 3,             // Çek
        Currency = 4,          // Döviz nakit
        CurrencyCreditCard = 5 // Döviz kredi kartı
    }
}


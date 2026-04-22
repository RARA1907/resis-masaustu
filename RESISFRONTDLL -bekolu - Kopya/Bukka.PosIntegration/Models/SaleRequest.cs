using System.Collections.Generic;

namespace Bukka.PosIntegration.Models
{
    /// <summary>
    /// Satış isteği - dışarıdan gelen veri
    /// </summary>
    public class SaleRequest
    {
        /// <summary>
        /// Satış öğeleri
        /// </summary>
        public List<SaleItem> Items { get; set; } = new List<SaleItem>();

        /// <summary>
        /// Ödeme bilgisi
        /// </summary>
        public PaymentInfo Payment { get; set; } = new PaymentInfo();

        /// <summary>
        /// Parçalı ödemeler (opsiyonel)
        /// </summary>
        public List<PaymentInfo> Payments { get; set; } = new List<PaymentInfo>();

        /// <summary>
        /// Fatura mı? (opsiyonel)
        /// </summary>
        public bool IsInvoice { get; set; } = false;

        /// <summary>
        /// Fiş notu (opsiyonel)
        /// </summary>
        public string Note { get; set; } = string.Empty;

        /// <summary>
        /// İndirim/Arttırım tutarı (TL)
        /// </summary>
        public decimal DiscountAmount { get; set; }

        /// <summary>
        /// 0 = Sabit tutar, 1 = Yüzde
        /// </summary>
        public int DiscountType { get; set; }

        /// <summary>
        /// true = Arttırım, false = İndirim
        /// </summary>
        public bool DiscountIsSurcharge { get; set; }

        /// <summary>
        /// İndirim/Arttırım açıklaması
        /// </summary>
        public string DiscountDescription { get; set; } = string.Empty;
    }

    /// <summary>
    /// Satış öğesi
    /// </summary>
    public class SaleItem
    {
        /// <summary>
        /// Ürün adı
        /// </summary>
        public string Name { get; set; } = string.Empty;

        // Backward-compatible aliases for internal services
        public string ProductName
        {
            get => Name;
            set => Name = value ?? string.Empty;
        }

        /// <summary>
        /// PLU numarası (opsiyonel)
        /// </summary>
        public int? PluNo { get; set; }

        public int PluNoValue
        {
            get => PluNo ?? 0;
            set => PluNo = value;
        }

        /// <summary>
        /// Fiyat (TL cinsinden)
        /// </summary>
        public decimal Price { get; set; }

        public decimal UnitPrice
        {
            get => Price;
            set => Price = value;
        }

        /// <summary>
        /// KDV oranı
        /// </summary>
        public decimal VatRate { get; set; }

        public int TaxPercent
        {
            get => (int)VatRate;
            set => VatRate = value;
        }

        public int SectionNo { get; set; } = 1;

        /// <summary>
        /// Miktar
        /// </summary>
        public int Quantity { get; set; }

        public decimal TotalPrice => Price * Quantity;
    }

    /// <summary>
    /// Ödeme bilgisi
    /// </summary>
    public class PaymentInfo
    {
        /// <summary>
        /// Ödeme tipi
        /// </summary>
        public PaymentType PaymentType { get; set; }

        /// <summary>
        /// Tutar (TL cinsinden)
        /// </summary>
        public decimal Amount { get; set; }
    }

    /// <summary>
    /// Satış ödeme kalemi (internal flow için)
    /// </summary>
    public class SalePayment
    {
        public PaymentType PaymentType { get; set; }
        public decimal Amount { get; set; }
        public PaymentState State { get; set; } = PaymentState.Pending;
        public string Message { get; set; }
        public string AuthCode { get; set; }
    }

    /// <summary>
    /// Ödeme tipi
    /// </summary>
    public enum PaymentType
    {
        Cash = 0,
        CreditCard = 1,
        FoodCard = 2
    }
}



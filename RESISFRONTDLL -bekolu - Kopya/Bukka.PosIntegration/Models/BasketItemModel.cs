namespace Bukka.PosIntegration.Models
{
    /// <summary>
    /// Sepet öğesi modeli
    /// </summary>
    public class BasketItemModel
    {
        public int PluNo { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; } // 1000 = 1 adet (minor units)
        public decimal TotalPrice { get; set; }
        public int TaxPercent { get; set; }
        public int SectionNo { get; set; }
    }
}


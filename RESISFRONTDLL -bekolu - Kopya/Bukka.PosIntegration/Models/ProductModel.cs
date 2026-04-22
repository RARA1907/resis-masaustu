namespace Bukka.PosIntegration.Models
{
    /// <summary>
    /// Dışarıdan gelecek ürün modeli
    /// </summary>
    public class ProductModel
    {
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal VatRate { get; set; }
        public int PluNo { get; set; }
        public string GroupCode { get; set; } = string.Empty;
    }
}


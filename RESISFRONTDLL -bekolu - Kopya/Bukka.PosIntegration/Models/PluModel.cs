namespace Bukka.PosIntegration.Models
{
    /// <summary>
    /// PLU tanımlama modeli
    /// </summary>
    public class PluModel
    {
        public int PluNo { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal VatRate { get; set; }
        public string GroupCode { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public int SectionNo { get; set; } = 1; // Varsayılan bölüm
    }
}


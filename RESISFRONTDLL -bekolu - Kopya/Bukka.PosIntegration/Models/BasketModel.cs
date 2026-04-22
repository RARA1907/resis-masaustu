using System.Collections.Generic;

namespace Bukka.PosIntegration.Models
{
    /// <summary>
    /// Dışarıdan gelecek sepet modeli
    /// </summary>
    public class BasketModel
    {
        public List<BasketItem> Items { get; set; } = new List<BasketItem>();
    }

    /// <summary>
    /// Sepet öğesi
    /// </summary>
    public class BasketItem
    {
        public string ProductCode { get; set; } = string.Empty;
        public int PluNo { get; set; }
        public int Quantity { get; set; } // 1000 = 1 adet (minor units)
        public decimal UnitPrice { get; set; }
    }
}


using System;
using System.Collections.Generic;

namespace RESISFRONT.Models.Pos.Common
{
    /// <summary>
    /// Sipariş kalemi - tüm POS sistemleri için ortak model
    /// </summary>
    public class PosOrderItem
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public decimal Quantity { get; set; }
        public decimal Amount { get; set; }
        public int TaxPercent { get; set; } // KDV yüzdesi (ör: 10, 20)
        public int DepartmentId { get; set; } // Bölüm/Departman ID
        public string Barcode { get; set; }
        public string ReferenceCode { get; set; }
        public string Description { get; set; }
        public List<string> Notes { get; set; }
        
        public PosOrderItem()
        {
            Notes = new List<string>();
        }
    }
}


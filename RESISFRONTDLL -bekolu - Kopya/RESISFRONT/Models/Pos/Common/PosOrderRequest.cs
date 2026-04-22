using System;
using System.Collections.Generic;

namespace RESISFRONT.Models.Pos.Common
{
    /// <summary>
    /// POS sipariş isteği - tüm POS sistemleri için ortak model
    /// </summary>
    public class PosOrderRequest
    {
        public string OrderCode { get; set; } // Adisyon no
        public int OrderId { get; set; } // Adisyon no (sayısal, checkNumber vb.)
        public DateTime OrderDate { get; set; }
        public string TableName { get; set; } // Masa adı
        public List<PosOrderItem> Items { get; set; }
        public List<PosPaymentItem> Payments { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal DiscountPercent { get; set; }
        public PosCustomerInfo CustomerInfo { get; set; }
        public bool IsEInvoice { get; set; } // E-fatura mı?
        public List<string> FooterNotes { get; set; }
        public string CashierNumber { get; set; }
        public int SalesPerson { get; set; }
        
        public PosOrderRequest()
        {
            Items = new List<PosOrderItem>();
            Payments = new List<PosPaymentItem>();
            FooterNotes = new List<string>();
            OrderDate = DateTime.Now;
        }
    }
}


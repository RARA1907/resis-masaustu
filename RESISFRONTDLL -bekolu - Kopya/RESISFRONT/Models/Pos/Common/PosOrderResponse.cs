using System;

namespace RESISFRONT.Models.Pos.Common
{
    /// <summary>
    /// POS sipariş yanıtı - tüm POS sistemleri için ortak model
    /// </summary>
    public class PosOrderResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string ErrorCode { get; set; }
        public string InvoiceNumber { get; set; }
        public string ZReportNumber { get; set; }
        public DateTime? ResponseDate { get; set; }
        public string RawResponse { get; set; } // Ham yanıt (debug için)
        
        public PosOrderResponse()
        {
            IsSuccess = false;
            ResponseDate = DateTime.Now;
        }
    }
}


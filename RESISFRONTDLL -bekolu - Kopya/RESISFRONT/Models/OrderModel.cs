using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RESISFRONT.Models
{
    public class OrderDocument
    {
        public string OkcId { get; set; }
        public string OkcPassword { get; set; }
        public int DocumentType { get; set; }
        public int DocumentNo { get; set; }
        public DateTime DocumentDate { get; set; }
        public int ZNo { get; set; }
        public string CashierNum { get; set; }
        public string OrderCode { get; set; }
    }

    public class OrderModel
    {
        public OrderDocument Document { get; set; }
    }

}

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace RESISFRONT.Models
{
    public class HuginRequest
    {
        public string okc_id { get; set; }
        public string password { get; set; }
        public SalesDocument SalesDocument { get; set; }
    }

    public class SalesDocument
    {
        public Document Document { get; set; }
        public List<SaleItem> SaleItems { get; set; }
        public List<PayItem> PayItems { get; set; }
        public double SalesTotal { get; set; }
        public string DiscountCode { get; set; }
        public DiscountInfo DiscountInfo { get; set; }
        public CustomerInfo CustomerInfo { get; set; }
        public int SalesPerson { get; set; }
        public string InvoiceNo { get; set; }
        public int PacketNumber { get; set; }
    }


    public class SalesInfo
    {
        public Document Document { get; set; }
        public List<SaleItem> SaleItems { get; set; }
        public List<PayItem> PayItems { get; set; }
        public double SalesTotal { get; set; }
        public string DiscountCode { get; set; }
        public DiscountInfo DiscountInfo { get; set; }
        public CustomerInfo CustomerInfo { get; set; }
        public int SalesPerson { get; set; }
        public string InvoiceNo { get; set; }
        public int PacketNumber { get; set; }
    }

    public class Document
    {
        public string OkcId { get; set; }
        public string OkcPassword { get; set; }
        public int DocumentType { get; set; }
        public int DocumentNo { get; set; }
        public DateTime DocumentDate { get; set; }
        public int ZNo { get; set; }
        public string CashierNum { get; set; }
        public List<string> FooterNotes { get; set; }
        public string OrderCode { get; set; }
        public string TokenId { get; set; }
        public List<object> CustomTags { get; set; }
        public int DocumentStatus { get; set; }
    }

    public class SaleItem
    {
        public double Quantity { get; set; }
        public double Amount { get; set; }
        public int PLUNo { get; set; }
        public int DepartmentId { get; set; }
        public int VatRate { get; set; }
        public string Definition { get; set; }
        public string Barcode { get; set; }
        public string ReferenceCode { get; set; }
        public DiscountInfo DiscountInfo { get; set; }
        public string Weighable { get; set; }
        public double Price { get; set; }
        public int SalesPerson { get; set; }
        public List<string> ItemNotes { get; set; }
        public string ProductSerialNum { get; set; }
        public int StockControl { get; set; }
        public List<CustomTag> CustomTags { get; set; }
        public string OwnerCode { get; set; }
    }

    public class DiscountInfo
    {
        public double DiscountTotal { get; set; }
        public int DiscountRate { get; set; }
        public List<string> DiscountNotes { get; set; }
    }

    public class CustomTag
    {
        public int Type { get; set; }
        public string Value { get; set; }
    }

    public class PayItem
    {
        public double Amount { get; set; }
        public int PaymentType { get; set; }
        public int InstallmentNo { get; set; }
        public int CreditId { get; set; }
        public string Definition { get; set; }
        public string ReferenceCode { get; set; }
        public string IssuerId { get; set; }
        public string CardNumber { get; set; }
        public string AcquireId { get; set; }
        public string CreditCardHolder { get; set; }
        public int PaymentSubType { get; set; }
        public string AcquirerId { get; set; }
    }

    public class CustomerInfo
    {
        public string Name { get; set; }
        public string ID { get; set; }
    }




}

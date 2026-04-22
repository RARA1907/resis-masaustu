using Newtonsoft.Json;
using RESISFRONT.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RESISFRONT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        //private async void btnSendOrder_Click(object sender, EventArgs e)
        //{
        //    var httpClient = new HttpClient();
        //    var url = "https://hugin.bukkasoft.com/hugintps/TPSService/order?okc_id=FT30030833&password=123456";

        //    var order = new SalesInfo
        //    {
        //        Document = new Document
        //        {
        //            OkcId = "FT30030833",
        //            OkcPassword = "123456",
        //            DocumentType = 1,
        //            DocumentNo = 31,
        //            DocumentDate = DateTime.Now,
        //            ZNo = 212,
        //            CashierNum = "9",
        //            FooterNotes = new List<string> { "TEST", "KAMPANYA" },
        //            OrderCode = "ABC12345678",
        //            TokenId = "ABC123",
        //            CustomTags = new List<object>(),
        //            DocumentStatus = 0
        //        },
        //        SaleItems = new List<SaleItem>
        //{
        //    new SaleItem
        //    {
        //        Quantity = 1,
        //        Amount = 50,
        //        PLUNo = 0,
        //        DepartmentId = 3,
        //        VatRate = 10,
        //        Definition = "TEST ÜRÜN",
        //        Barcode = "5354545445",
        //        ReferenceCode = "",
        //        DiscountInfo = new DiscountInfo
        //        {
        //            DiscountTotal = 0,
        //            DiscountRate = 0,
        //            DiscountNotes = new List<string>()
        //        },
        //        Weighable = "",
        //        Price = 50,
        //        SalesPerson = 0,
        //        ItemNotes = new List<string> { "NOTE" },
        //        ProductSerialNum = "",
        //        StockControl = 0,
        //        CustomTags = new List<CustomTag> { new CustomTag { Type = 11, Value = "25" } },
        //        OwnerCode = "001"
        //    }
        //},
        //        PayItems = new List<PayItem>
        //{
        //    new PayItem
        //    {
        //        Amount = 50,
        //        PaymentType = 1,
        //        InstallmentNo = 0,
        //        CreditId = 0,
        //        Definition = "",
        //        ReferenceCode = "",
        //        IssuerId = "",
        //        CardNumber = null,
        //        CreditCardHolder = null,
        //        AcquireId = "1234",
        //        PaymentSubType = "0",
        //        AcquirerId = "1234"
        //    }
        //},
        //        SalesTotal = 50,
        //        DiscountCode = "",
        //        DiscountInfo = new DiscountInfo
        //        {
        //            DiscountTotal = 0,
        //            DiscountRate = 0,
        //            DiscountNotes = new List<string>()
        //        },
        //        CustomerInfo = new CustomerInfo
        //        {
        //            Name = "musteri",
        //            ID = "12345678"
        //        },
        //        SalesPerson = 0,
        //        InvoiceNo = "0001",
        //        PacketNumber = 1
        //    };

        //    var json = JsonConvert.SerializeObject(order);
        //    var content = new StringContent(json, Encoding.UTF8, "application/json");

        //    var response = await httpClient.PostAsync(url, content);
        //    var result = await response.Content.ReadAsStringAsync();

        //    MessageBox.Show("POST /order\nStatus: " + response.StatusCode + "\nYanıt: " + result);
        //}



        private async void btnSendOrder_Click(object sender, EventArgs e)
        {
            var httpClient = new HttpClient();
            var url = "https://hugin.bukkasoft.com/hugintps/TPSService/order?okc_id=FT30030833&password=123456";

            var order = new SalesInfo
            {
                Document = new Document
                {
                    OkcId = "FT30030833",
                    OkcPassword = "123456",
                    DocumentType = 1,
                    DocumentNo = 31,
                    DocumentDate = DateTime.Now,
                    ZNo = 212,
                    CashierNum = "9",
                    FooterNotes = new List<string> { "TEST ÜRÜN", "KAMPANYA" },
                    OrderCode = "0.sip",  // 🟢 CİHAZIN BEKLEDİĞİ order_id
                    TokenId = "0.sip",
                    CustomTags = new List<object>(),
                    DocumentStatus = 0
                },
                SaleItems = new List<SaleItem>
        {
            new SaleItem
            {
                Quantity = 1.0,
                Amount =10.0,
                PLUNo = 1,
                DepartmentId = 1,
                VatRate = 1,
                Definition = "TEST ÜRÜN 333",
                Barcode = "123",
                ReferenceCode = "",
                DiscountInfo = new DiscountInfo
                {
                    DiscountTotal = 0.0,
                    DiscountRate = 0,
                    DiscountNotes = new List<string>()
                },
                Weighable = "",
                Price = 10.0,
                SalesPerson = 0,
                ItemNotes = new List<string> { "3 AL 2 ÖDE" },
                ProductSerialNum = "",
                StockControl = 1,
                CustomTags = new List<CustomTag>
                {
                    new CustomTag { Type = 11, Value = "25" }
                }
                // OwnerCode boşsa ekleme
            }
        },
                PayItems = new List<PayItem>
        {
            new PayItem
            {
                Amount = 10.0,
                PaymentType = 1,
                InstallmentNo = 0,
                CreditId = 0,
                Definition = "",
                ReferenceCode = "",
                IssuerId = "",
                CardNumber = "",
                AcquireId = "",
                CreditCardHolder = "",
                PaymentSubType = 1,
                AcquirerId = ""
            }
        },
                SalesTotal = 10.0,
                DiscountCode = "",
                DiscountInfo = new DiscountInfo
                {
                    DiscountTotal = 0.0,
                    DiscountRate = 0,
                    DiscountNotes = new List<string>()
                },
                CustomerInfo = new CustomerInfo
                {
                    Name = "",
                    ID = ""
                },
                SalesPerson = 0,
                InvoiceNo = "",
                PacketNumber = 1
            };

            var json = JsonConvert.SerializeObject(order, Formatting.Indented);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync(url, content);
            var result = await response.Content.ReadAsStringAsync();

            MessageBox.Show($"POST /order\nStatus: {response.StatusCode}\nYanıt: {result}");
        }



        private async void btnGetOrder_Click(object sender, EventArgs e)
        {
            var httpClient = new HttpClient();
            var url = "https://hugin.bukkasoft.com/hugintps/order";

            var response = await httpClient.GetAsync(url);
            var result = await response.Content.ReadAsStringAsync();

            MessageBox.Show("GET /order\nStatus: " + response.StatusCode + "\nYanıt: " + result);
        }

      

        private async void btnPutOrderAck_Click(object sender, EventArgs e)
        {
            var httpClient = new HttpClient();
            var url = "https://hugin.bukkasoft.com/hugintps/orderack?okc_id=FT30030833&password=123456&order_id=FT30030833_250328_162907.json&error_code=0&error_desc=OK";

            var response = await httpClient.PutAsync(url, null);
            var result = await response.Content.ReadAsStringAsync();

            MessageBox.Show("PUT /orderack\nStatus: " + response.StatusCode + "\nYanıt: " + result);
        }

        private async void btnSendProducts_Click(object sender, EventArgs e)
        {
            var httpClient = new HttpClient();
            var url = "https://hugin.bukkasoft.com/hugintps/TPSService/products?okc_id=FT30030833&password=123456";

            var productList = new
            {
                ProductList = new List<object>
        {
            new {
                PLUNo = 1,
                DepartmentId = 1,
                Barcode = "123",
                Definition = "KOLA 330ml",
                Price = 10.0,
                VatRate = 8
            },
            new {
                PLUNo = 2,
                DepartmentId = 1,
                Barcode = "1234",
                Definition = "PZTATES",
                Price = 15.0,
                VatRate = 1
            },
            new {
                PLUNo = 3,
                DepartmentId = 1,
                Barcode = "1230000000011",
                Definition = "SU 0.5L",
                Price = 10.0,
                VatRate = 1
            }
        }
            };

            var json = JsonConvert.SerializeObject(productList, Formatting.Indented);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync(url, content);
            var result = await response.Content.ReadAsStringAsync();

            MessageBox.Show($"POST /products\nStatus: {response.StatusCode}\nYanıt: {result}");
        }

       
            private async void button2_Click(object sender, EventArgs e)
        {
            var httpClient = new HttpClient();
            var url = "https://hugin.bukkasoft.com/hugintps/TPSService/order?okc_id=FT30030833&password=123456";

            var order = new SalesInfo
            {
                Document = new Document
                {
                    OkcId = "FT30030833",
                    OkcPassword = "123456",
                    DocumentType = 1,
                    DocumentNo = 1,
                    DocumentDate = DateTime.Now,
                    ZNo = 1,
                    CashierNum = "9",
                    FooterNotes = new List<string> (),
                    OrderCode = "test1",
                    TokenId = "masa-1",
                    CustomTags = new List<object>(),
                    DocumentStatus = 0
                },
                SaleItems = new List<SaleItem>
        {
            new SaleItem
            {
                Quantity = 1.0,
                Amount = 10,
                PLUNo = 0,
                DepartmentId = 1,
                VatRate = 10,
                Definition = "KOLA", // ← TANIM BURASI!
                Barcode = "123",     // ← Barkod doğru!
                ReferenceCode = "",
                DiscountInfo = new DiscountInfo { DiscountTotal = 0, DiscountRate = 0, DiscountNotes = new List<string>() },
                Weighable = "",
                Price = 10.0,
                SalesPerson = 0,
                ItemNotes = new List<string>(),
                ProductSerialNum = "",
                StockControl = 0,
                CustomTags = new List<CustomTag>(),
               
            }
        },
                PayItems = new List<PayItem>
                {
                        new PayItem
                        {
                            Amount = 10,
                            PaymentType = 0,
                            InstallmentNo = 0,
                            CreditId = 0,
                            Definition = "",
                            ReferenceCode = "",
                            IssuerId = "",
                            CardNumber = "",
                            AcquireId = "",
                            CreditCardHolder = "",
                            PaymentSubType = 1,
                            AcquirerId = ""
                        }
                    } ,
                    SalesTotal = 10,
                    DiscountCode = "DSC",
                    DiscountInfo = new DiscountInfo { DiscountTotal = 0, DiscountRate = 0, DiscountNotes = new List<string>() },
                    CustomerInfo = new CustomerInfo { Name = "", ID = "" },
                    SalesPerson = 0,
                    InvoiceNo = "",
                    PacketNumber = 1
                        
                
            };

            var json = JsonConvert.SerializeObject(order);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync(url, content);
            var result = await response.Content.ReadAsStringAsync();

            MessageBox.Show("Status: " + response.StatusCode + "\nYanıt: " + result);
        }

    
}

}


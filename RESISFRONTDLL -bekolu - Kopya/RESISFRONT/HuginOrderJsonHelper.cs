using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

using Newtonsoft.Json;
namespace RESISFRONT
{
    public class HuginOrderJsonHelper
    {
        // Ana JSON nesnesi


       //Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);// sonradan eklendi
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
            public string InvoiceDate { get; set; }
            public PharmacyInfo PharmacyInfo { get; set; }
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
            public double VatRate { get; set; }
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

        public class PharmacyInfo
        {
            public string SSNNumber { get; set; }
            public double ContributionAmount { get; set; }
        }

        public class DiscountInfo
        {
            public double DiscountTotal { get; set; }
            public double DiscountRate { get; set; }
            public List<string> DiscountNotes { get; set; }
        }

        public class CustomerInfo
        {
            public string Name { get; set; }
            public string ID { get; set; }
            public string TaxNumber { get; set; }
            public string Email { get; set; }
            public string TaxOffice { get; set; }

        }

        public class CustomTag
        {
            public string Key { get; set; }
            public string Value { get; set; }
            public int? Type { get; set; }
        }
        //    public static async Task<string> SendHuginOrderAsync(SqlConnection sqlCon, string adisyonNo, string cid, string password)
        //    {
        //        string masa = "";
        //        double toplamTutar = 0;
        //        double indirimTutar = 0;

        //        // 1. Üst bilgiler (masa, toplam, indirim)
        //        SqlCommand cmd1 = new SqlCommand(@"
        //    SELECT masa_ad, sip_detay_tutar, sip_detay_indirim_tutar 
        //    FROM sip_detay_tbl 
        //    INNER JOIN masa_tbl ON masa_id = sip_detay_masa_id 
        //    WHERE sip_detay_adisyon_no = @adisyon", sqlCon);
        //        cmd1.Parameters.AddWithValue("@adisyon", adisyonNo);

        //        using (SqlDataReader dr = cmd1.ExecuteReader())
        //        {
        //            if (dr.Read())
        //            {
        //                masa = dr["masa_ad"].ToString();
        //                toplamTutar = Convert.ToDouble(dr["sip_detay_tutar"]);
        //                indirimTutar = Convert.ToDouble(dr["sip_detay_indirim_tutar"]);
        //            }
        //        }






        //        // 2. Ürünler: fatura tipine göre gruplu
        //        SqlCommand cmd2 = new SqlCommand(@"
        //    SELECT 
        //        SUM(sip_temp_tutar) AS tutar, 
        //        stk_krt_fatura_tip 
        //    FROM sip_detay_tbl 
        //    INNER JOIN sip_temp_tbl ON sip_temp_adisyon_no = sip_detay_adisyon_no 
        //    INNER JOIN stk_krt_tbl ON sip_temp_stk_krt_id = stk_krt_id 
        //    WHERE sip_detay_adisyon_no = @adisyon 
        //    GROUP BY stk_krt_fatura_tip 
        //    ORDER BY stk_krt_fatura_tip DESC", sqlCon);
        //        cmd2.Parameters.AddWithValue("@adisyon", adisyonNo);

        //        List<SaleItem> saleItems = new List<SaleItem>();

        //        using (SqlDataReader dr2 = cmd2.ExecuteReader())
        //        {
        //            while (dr2.Read())
        //            {
        //                string faturaTipi = dr2["stk_krt_fatura_tip"].ToString();
        //                double tutar = Convert.ToDouble(dr2["tutar"]);

        //                int department = 1;
        //                int kdv = 10;

        //                if (faturaTipi == "YEMEK BEDELİ")
        //                {
        //                    department = 1;
        //                    kdv = 10;
        //                }
        //                else if (faturaTipi == "ALKOLSUZ İÇECEK")
        //                {
        //                    department = 2;
        //                    kdv = 10;
        //                }
        //                else if (faturaTipi == "ALKOLLÜ İÇECEK")
        //                {
        //                    department = 3;
        //                    kdv = 20;
        //                }
        //                SaleItem item = new SaleItem();
        //                item.Definition = faturaTipi; // ürün adı olarak fatura tipi
        //                item.Quantity = 1;
        //                item.Amount = tutar;
        //                item.Price = tutar;
        //                item.VatRate = kdv;
        //                item.DepartmentId = department;
        //                item.PLUNo = 0;
        //                item.Barcode = "123";
        //                item.ReferenceCode = "";
        //                item.Weighable = "";
        //                item.SalesPerson = 0;
        //                item.ProductSerialNum = "";
        //                item.StockControl = 0;
        //                item.ItemNotes = new List<string>();
        //                item.CustomTags = new List<CustomTag>();
        //                item.DiscountInfo = new DiscountInfo
        //                {
        //                    DiscountRate = 0,
        //                    DiscountTotal = 0,
        //                    DiscountNotes = new List<string>()
        //                };

        //                saleItems.Add(item);
        //            }
        //        }

        //        double netToplam = toplamTutar - indirimTutar;

        //        // 3. JSON nesnesi
        //        SalesInfo order = new SalesInfo();
        //        order.Document = new Document();
        //        order.Document.OkcId = cid;
        //        order.Document.OkcPassword = password;
        //        order.Document.DocumentType = 1;
        //        order.Document.DocumentNo = 1;
        //        order.Document.DocumentDate = DateTime.Now;
        //        order.Document.ZNo = 1;
        //        order.Document.CashierNum = "9";
        //        order.Document.FooterNotes = new List<string>();
        //        order.Document.OrderCode = adisyonNo; // ← buraya adisyon no
        //        order.Document.TokenId = masa;
        //        order.Document.CustomTags = new List<object>();
        //        order.Document.DocumentStatus = 0;

        //        order.SaleItems = saleItems;

        //        order.PayItems = new List<PayItem>
        //{
        //    new PayItem
        //    {
        //        Amount = netToplam,
        //        PaymentType = 0,
        //        InstallmentNo = 0,
        //        CreditId = 0,
        //        Definition = "",
        //        ReferenceCode = "",
        //        IssuerId = "",
        //        CardNumber = "",
        //        AcquireId = "",
        //        CreditCardHolder = "",
        //        PaymentSubType = 1,
        //        AcquirerId = ""
        //    }
        //};

        //        order.SalesTotal = netToplam;
        //        order.DiscountCode = "DSC";
        //        order.DiscountInfo = new DiscountInfo
        //        {
        //            DiscountRate = 0,
        //            DiscountTotal = indirimTutar,
        //            DiscountNotes = new List<string>()
        //        };
        //        order.CustomerInfo = new CustomerInfo
        //        {
        //            Name = "",
        //            ID = ""
        //        };
        //        order.SalesPerson = 0;
        //        order.InvoiceNo = "";
        //        order.PacketNumber = 1;

        //        string json = JsonConvert.SerializeObject(order, Formatting.Indented);

        //        using (HttpClient client = new HttpClient())
        //        {
        //            string url = "https://hugin.bukkasoft.com/hugintps/TPSService/order?okc_id=" + cid + "&password=" + password;
        //            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

        //            HttpResponseMessage response = await client.PostAsync(url, content);
        //            string result = await response.Content.ReadAsStringAsync();

        //            return "Status: " + response.StatusCode + Environment.NewLine + "Yanıt: " + result;
        //        }
        //    }



        public static async Task<string> SendHuginOrderAsync(SqlConnection sqlCon, string adisyonNo, string cid, string password)
        {


           
            string masa = "";
            double toplamTutar = 0;
            double indirimTutar = 0;

            // 1. Üst bilgiler (masa, toplam, indirim)
            SqlCommand cmd1 = new SqlCommand(@"
                        SELECT masa_ad, sip_detay_tutar, sip_detay_indirim_tutar 
                        FROM sip_detay_tbl 
                        INNER JOIN masa_tbl ON masa_id = sip_detay_masa_id 
                        WHERE sip_detay_adisyon_no = @adisyon", sqlCon);
            cmd1.Parameters.AddWithValue("@adisyon", adisyonNo);

            using (SqlDataReader dr = cmd1.ExecuteReader())
            {
                if (dr.Read())
                {
                    masa = dr["masa_ad"].ToString();
                    toplamTutar = Convert.ToDouble(dr["sip_detay_tutar"]);
                    indirimTutar = Convert.ToDouble(dr["sip_detay_indirim_tutar"]);
                }
            }
            SqlCommand cmd4 = new SqlCommand(@"
                        SELECT 
                            SUM(sip_temp_tutar) AS tutar 
                           
                        FROM sip_detay_tbl 
                        INNER JOIN sip_temp_tbl ON sip_temp_adisyon_no = sip_detay_adisyon_no 
                        INNER JOIN stk_krt_tbl ON sip_temp_stk_krt_id = stk_krt_id 
                        WHERE sip_detay_adisyon_no = @adisyon 
                  ", sqlCon);
            cmd4.Parameters.AddWithValue("@adisyon", adisyonNo);
            double diptutar = 0;
            double ekletutar = 0;
            using (SqlDataReader dr4 = cmd4.ExecuteReader())
            {
                while (dr4.Read())
                {
                    diptutar = Convert.ToDouble(dr4["tutar"]);

                }
            }
           
            if (toplamTutar > diptutar)
                ekletutar = toplamTutar - diptutar;




                    // 2. Ürünler: fatura tipine göre gruplu
                    SqlCommand cmd2 = new SqlCommand(@"
                        SELECT 
                            SUM(sip_temp_tutar) AS tutar, 
                            stk_krt_fatura_tip,
                            ISNULL(y.YazarkasaTipDepId, 1) as DepartmanId
                        FROM sip_detay_tbl 
                        INNER JOIN sip_temp_tbl ON sip_temp_adisyon_no = sip_detay_adisyon_no 
                        INNER JOIN stk_krt_tbl ON sip_temp_stk_krt_id = stk_krt_id 
                        LEFT JOIN YazarkasaTip y ON stk_krt_fatura_tip = y.YazarkasaTipAciklama
                        WHERE sip_detay_adisyon_no = @adisyon 
                        GROUP BY stk_krt_fatura_tip, y.YazarkasaTipDepId
                        ORDER BY stk_krt_fatura_tip DESC", sqlCon);
            cmd2.Parameters.AddWithValue("@adisyon", adisyonNo);

            List<SaleItem> saleItems = new List<SaleItem>();
            
            // Barcode için benzersiz değer oluştur (saat, dakika, saniye, milisaniye)
            DateTime now = DateTime.Now;
            string barcodeBase = now.ToString("HHmmss") + now.Millisecond.ToString("D3");
            int barcodeIndex = 0;

            using (SqlDataReader dr2 = cmd2.ExecuteReader())
            {
                while (dr2.Read())
                {
                    string faturaTipi = dr2["stk_krt_fatura_tip"].ToString();
                    double tutar = Convert.ToDouble(dr2["tutar"]);

                    int department = 1;
                    double kdv = 10.0;
                    
                    // Departman ID'sini veritabanından al (eğer varsa)
                    if (dr2["DepartmanId"] != null && dr2["DepartmanId"] != DBNull.Value)
                    {
                        department = Convert.ToInt32(dr2["DepartmanId"]);
                    }

                    if (faturaTipi == "YEMEK BEDELİ")
                    {
                        if (ekletutar > 0)
                            tutar = ekletutar + tutar;

                        if (department == 1) // Eğer departman ID yoksa varsayılan
                            department = 1;
                        kdv = 10.0;
                    }
                    else if (faturaTipi == "ALKOLSUZ İÇECEK")
                    {
                        if (department == 1) // Eğer departman ID yoksa varsayılan
                            department = 2;
                        kdv = 10.0;
                    }
                    else if (faturaTipi == "ALKOLLÜ İÇECEK")
                    {
                        if (department == 1) // Eğer departman ID yoksa varsayılan
                            department = 3;
                        kdv = 20.0;
                    }
                    else if (faturaTipi == "NARGİLE")
                    {
                        if (department == 1) // Eğer departman ID yoksa varsayılan
                            department = 4;
                        kdv = 20.0;
                    }
                    
                    // Her ürün için benzersiz barcode oluştur
                    string uniqueBarcode = barcodeBase + barcodeIndex.ToString("D2");
                    barcodeIndex++;
                    
                    SaleItem item = new SaleItem
                    {
                        Definition = faturaTipi,
                        Quantity = 1,
                        Amount = tutar,
                        Price = tutar,
                        VatRate = kdv,
                        DepartmentId = department,
                        PLUNo = 0,
                        Barcode = uniqueBarcode,
                        ReferenceCode = "",
                        Weighable = "",
                        SalesPerson = 0,
                        ProductSerialNum = "",
                        StockControl = 0,
                        ItemNotes = new List<string>(),
                        CustomTags = new List<CustomTag>(),
                        DiscountInfo = new DiscountInfo
                        {
                            DiscountRate = 0,
                            DiscountTotal = 0,
                            DiscountNotes = new List<string>()
                        }
                    };

                    saleItems.Add(item);
                }
            }

            double netToplam = toplamTutar - indirimTutar;
            double yazarkasaLimit = (double)frmAnaForm.GetSirketYazarkasaLimitAsDecimal();
            bool isEArsiv = netToplam >= yazarkasaLimit;

            SalesInfo order = new SalesInfo
            {
                Document = new Document
                {
                    OkcId = cid,
                    OkcPassword = password,
                    DocumentType = isEArsiv ? 4 : 1,
                    DocumentNo = 1,
                    DocumentDate = DateTime.Now,
                    ZNo = 1,
                    CashierNum = "1",
                      // FooterNotes = new List<string>(),
                   FooterNotes = new List<string> { adisyonNo },
                    OrderCode = adisyonNo,
                    TokenId = masa,
                    CustomTags = new List<object>(),
                    DocumentStatus = 0
                },
                SaleItems = saleItems,
                PayItems = new List<PayItem>
                        {
                            new PayItem
                            {
                                Amount = netToplam,
                                PaymentType = 0,
                                InstallmentNo = 0,
                                PaymentSubType = 0
                            }
                        },
                SalesTotal = netToplam,
                DiscountCode = "DSC",
                DiscountInfo = new DiscountInfo
                {
                    DiscountRate = 0,
                    DiscountTotal = indirimTutar,
                    DiscountNotes = new List<string>()
                },
                CustomerInfo = isEArsiv ? new CustomerInfo
                {
                    Name = "musteri",
                    ID = "11111111111",
                    TaxNumber = "11111111111",
                    Email = "email@email.com",
                    TaxOffice = "Kadıköy"
                } : new CustomerInfo
                {
                    Name = "",
                    TaxNumber = "",
                    Email = "",
                    TaxOffice = "",
                    ID = ""
                },
                SalesPerson = 0,
                InvoiceNo = "",
                PacketNumber = 1,
                InvoiceDate = "",
                PharmacyInfo = new PharmacyInfo
                {
                    SSNNumber = "",
                    ContributionAmount = 0.0
                }
            };

            //bunlar yeni

           //Encoding encoding = Encoding.GetEncoding("windows-1254");
           //string json = JsonConvert.SerializeObject(order, Formatting.Indented);
           //StringContent content = new StringContent(json, encoding, "application/json");


           string json = JsonConvert.SerializeObject(order, new JsonSerializerSettings
           {
               Formatting = Formatting.Indented,
               StringEscapeHandling = StringEscapeHandling.Default
           });

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.AcceptCharset.Add(new StringWithQualityHeaderValue("utf-8"));
                
                string url = "https://hugin.bukkasoft.com/hugintps/TPSService/order?okc_id=" + cid + "&password=" + password;
                
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                content.Headers.ContentType.CharSet = "utf-8";

                HttpResponseMessage response = await client.PostAsync(url, content);
                string result = await response.Content.ReadAsStringAsync();

                return "Status: " + response.StatusCode + Environment.NewLine + "Yanıt: " + result;
            }
           
            //using (HttpClient client = new HttpClient())
            //{
            //    string url = "https://hugin.bukkasoft.com/hugintps/TPSService/order?okc_id=" + cid + "&password=" + password;
            //    HttpResponseMessage response = await client.PostAsync(url, content);
            //    string result = await response.Content.ReadAsStringAsync();

            //    return "Status: " + response.StatusCode + Environment.NewLine + "Yanıt: " + result;
            //}
        }

        // Sale result'ı almak için metod
        public static async Task<SalesInfo> GetSaleResultAsync(string cid, string orderCode)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    
                    // URL encoding için
                    string encodedCid = Uri.EscapeDataString(cid);
                    string encodedOrderCode = Uri.EscapeDataString(orderCode);
                    string url = $"https://hugin.bukkasoft.com/hugintps/TPSService/saleresult?okc_id={encodedCid}&order_code={encodedOrderCode}";
                    
                    System.Diagnostics.Debug.WriteLine($"Sale result URL: {url}");
                    
                    HttpResponseMessage response = await client.GetAsync(url);
                    string result = await response.Content.ReadAsStringAsync();
                    
                    System.Diagnostics.Debug.WriteLine($"Sale result Status: {response.StatusCode}");
                    System.Diagnostics.Debug.WriteLine($"Sale result Response Length: {result.Length}");
                    System.Diagnostics.Debug.WriteLine($"Sale result Response: {result}");
                    
                    if (response.IsSuccessStatusCode && !string.IsNullOrEmpty(result))
                    {
                        int jsonStart = result.IndexOf('{');
                        int jsonEnd = result.LastIndexOf('}');
                        
                        if (jsonStart != -1 && jsonEnd != -1 && jsonEnd > jsonStart)
                        {
                            string jsonString = result.Substring(jsonStart, jsonEnd - jsonStart + 1);
                            System.Diagnostics.Debug.WriteLine($"Parsed JSON Length: {jsonString.Length}");
                            System.Diagnostics.Debug.WriteLine($"Parsed JSON: {jsonString}");
                            
                            // JSON'da PayItems var mı kontrol et
                            bool hasPayItems = jsonString.Contains("\"PayItems\"") || jsonString.Contains("'PayItems'");
                            System.Diagnostics.Debug.WriteLine($"JSON'da PayItems var mı: {hasPayItems}");
                            
                            JsonSerializerSettings settings = new JsonSerializerSettings
                            {
                                NullValueHandling = NullValueHandling.Include,
                                MissingMemberHandling = MissingMemberHandling.Ignore
                            };
                            
                            SalesInfo saleResult = JsonConvert.DeserializeObject<SalesInfo>(jsonString, settings);
                            
                            if (saleResult != null)
                            {
                                System.Diagnostics.Debug.WriteLine($"SaleResult deserialized. PayItems count: {(saleResult.PayItems != null ? saleResult.PayItems.Count.ToString() : "NULL")}");
                                
                                // Eğer PayItems null ise, JSON'dan manuel olarak parse etmeyi dene
                                if (saleResult.PayItems == null && hasPayItems)
                                {
                                    System.Diagnostics.Debug.WriteLine("PayItems NULL ama JSON'da var! Manuel parse deniyor...");
                                    
                                    try
                                    {
                                        int payItemsStart = jsonString.IndexOf("\"PayItems\"");
                                        if (payItemsStart == -1) payItemsStart = jsonString.IndexOf("'PayItems'");
                                        
                                        if (payItemsStart != -1)
                                        {
                                            int arrayStart = jsonString.IndexOf('[', payItemsStart);
                                            if (arrayStart != -1)
                                            {
                                                int bracketCount = 0;
                                                int arrayEnd = arrayStart;
                                                for (int i = arrayStart; i < jsonString.Length; i++)
                                                {
                                                    if (jsonString[i] == '[') bracketCount++;
                                                    if (jsonString[i] == ']') bracketCount--;
                                                    if (bracketCount == 0)
                                                    {
                                                        arrayEnd = i;
                                                        break;
                                                    }
                                                }
                                                
                                                if (arrayEnd > arrayStart)
                                                {
                                                    string payItemsJson = jsonString.Substring(arrayStart, arrayEnd - arrayStart + 1);
                                                    System.Diagnostics.Debug.WriteLine($"PayItems JSON: {payItemsJson}");
                                                    
                                                    saleResult.PayItems = JsonConvert.DeserializeObject<List<PayItem>>(payItemsJson, settings);
                                                    System.Diagnostics.Debug.WriteLine($"Manuel parse sonrası PayItems count: {(saleResult.PayItems != null ? saleResult.PayItems.Count.ToString() : "NULL")}");
                                                }
                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        System.Diagnostics.Debug.WriteLine($"Manuel parse hatası: {ex.Message}");
                                    }
                                }
                                
                                if (saleResult.PayItems != null && saleResult.PayItems.Count > 0)
                                {
                                    foreach (var payItem in saleResult.PayItems)
                                    {
                                        System.Diagnostics.Debug.WriteLine($"  PayItem - PaymentType: {payItem.PaymentType}, Amount: {payItem.Amount}, Definition: {payItem.Definition ?? "NULL"}");
                                    }
                                }
                                else
                                {
                                    System.Diagnostics.Debug.WriteLine("PayItems NULL veya BOŞ!");
                                }
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine("SaleResult NULL!");
                            }
                            
                            return saleResult;
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine("JSON formatı bulunamadı. Response: " + result);
                        }
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"HTTP Status: {response.StatusCode}, Response: {result}");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Sale result alınamadı: " + ex.Message);
                System.Diagnostics.Debug.WriteLine("Stack trace: " + ex.StackTrace);
            }
            
            return null;
        }

        // Sales result'ı silmek için metod
        public static async Task<string> DeleteSaleResultAsync(string cid, string orderCode)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    
                    string fileName = $"{cid}_{orderCode}_result.json";
                    string url = "https://hugin.bukkasoft.com/hugintps/TPSService/deletejson";
                    string json = JsonConvert.SerializeObject(fileName);
                    
                    System.Diagnostics.Debug.WriteLine($"Delete sale result URL: {url}");
                    System.Diagnostics.Debug.WriteLine($"Delete sale result fileName: {fileName}");
                    
                    StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                    
                    HttpResponseMessage response = await client.PostAsync(url, content);
                    string result = await response.Content.ReadAsStringAsync();
                    
                    System.Diagnostics.Debug.WriteLine($"Delete sale result Status: {response.StatusCode}");
                    System.Diagnostics.Debug.WriteLine($"Delete sale result Response: {result}");
                    
                    return result;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Sale result silinemedi: " + ex.Message);
                System.Diagnostics.Debug.WriteLine("Stack trace: " + ex.StackTrace);
                return "HATA: " + ex.Message;
            }
        }

    }
}


        //public static async Task<string> SendHuginOrderAsync(SqlConnection sqlCon, string adisyonNo, string cid, string password)
        //{
        //    string masa = "";
        //    double toplamTutar = 0;
        //    double indirimTutar = 0;

        //    SqlCommand cmd1 = new SqlCommand(@"
        //SELECT masa_ad, sip_detay_tutar, sip_detay_indirim_tutar 
        //FROM sip_detay_tbl 
        //INNER JOIN masa_tbl ON masa_id = sip_detay_masa_id 
        //WHERE sip_detay_adisyon_no = @adisyon", sqlCon);
        //    cmd1.Parameters.AddWithValue("@adisyon", adisyonNo);

        //    using (SqlDataReader dr = cmd1.ExecuteReader())
        //    {
        //        if (dr.Read())
        //        {
        //            masa = dr["masa_ad"].ToString();
        //            toplamTutar = Convert.ToDouble(dr["sip_detay_tutar"]);
        //            indirimTutar = Convert.ToDouble(dr["sip_detay_indirim_tutar"]);
        //        }
        //    }

        //    SqlCommand cmd2 = new SqlCommand(@"
        //SELECT 
        //    SUM(sip_temp_tutar) AS tutar, 
        //    stk_krt_fatura_tip 
        //FROM sip_detay_tbl 
        //INNER JOIN sip_temp_tbl ON sip_temp_adisyon_no = sip_detay_adisyon_no 
        //INNER JOIN stk_krt_tbl ON sip_temp_stk_krt_id = stk_krt_id 
        //WHERE sip_detay_adisyon_no = @adisyon 
        //GROUP BY stk_krt_fatura_tip 
        //ORDER BY stk_krt_fatura_tip DESC", sqlCon);
        //    cmd2.Parameters.AddWithValue("@adisyon", adisyonNo);

        //    List<SaleItem> saleItems = new List<SaleItem>();

        //    using (SqlDataReader dr2 = cmd2.ExecuteReader())
        //    {
        //        while (dr2.Read())
        //        {
        //            string faturaTipi = dr2["stk_krt_fatura_tip"].ToString();
        //            double tutar = Convert.ToDouble(dr2["tutar"]);

        //            int department = 1;
        //            int kdv = 10;

        //            if (faturaTipi == "ALKOLSUZ İÇECEK") { department = 2; kdv = 10; }
        //            else if (faturaTipi == "ALKOLLÜ İÇECEK") { department = 3; kdv = 20; }
        //            else if (faturaTipi == "NARGİLE") { department = 4; kdv = 20; }

        //            SaleItem item = new SaleItem
        //            {
        //                Definition = faturaTipi,
        //                Quantity = 1,
        //                Amount = tutar,
        //                Price = tutar,
        //                VatRate = kdv,
        //                DepartmentId = department,
        //                PLUNo = 0,
        //                Barcode = "123",
        //                ReferenceCode = "",
        //                Weighable = null,
        //                SalesPerson = 0,
        //                ProductSerialNum = null,
        //                StockControl = 0,
        //                ItemNotes = null,
        //                CustomTags = null,
        //                DiscountInfo = null
        //            };
        //            saleItems.Add(item);
        //        }
        //    }

        //    double netToplam = toplamTutar - indirimTutar;
        //    bool isEArsiv = netToplam >= 9900;

        //    SalesInfo order = new SalesInfo
        //    {
        //        Document = new Document
        //        {
        //            OkcId = cid,
        //            OkcPassword = password,
        //            DocumentType = isEArsiv ? 4 : 1,
        //            DocumentNo = 1,
        //            DocumentDate = DateTime.Now,
        //            ZNo = 1,
        //            CashierNum = "9",
        //            FooterNotes = new List<string> { "*********", "Afiyet Olsun", "*********" },
        //            OrderCode = adisyonNo,
        //            TokenId = masa,
        //            CustomTags = null,
        //            DocumentStatus = 0
        //        },
        //        SaleItems = saleItems,
        //        PayItems = new List<PayItem>
        //{
        //    new PayItem
        //    {
        //        Amount = netToplam,
        //        PaymentType = 0,
        //        InstallmentNo = 0,
        //        PaymentSubType = 1
        //    }
        //},
        //        SalesTotal = netToplam,
        //        DiscountCode = "DSC",
        //        DiscountInfo = new DiscountInfo
        //        {
        //            DiscountRate = 0,
        //            DiscountTotal = indirimTutar,
        //            DiscountNotes = null
        //        },
        //        CustomerInfo = isEArsiv ? new CustomerInfo
        //        {
        //            Name = "musteri",
        //            ID = "11111111111",
        //            TaxNumber = "11111111111",
        //            Email = "email@email.com",
        //            TaxOffice = "Kadıköy"
        //        } : new CustomerInfo
        //        {
        //            Name = "",
        //            TaxNumber = "",
        //            Email = "",
        //            TaxOffice = "",
        //            ID = ""
        //        },
        //        SalesPerson = 0,
        //        InvoiceNo = "",
        //        PacketNumber = 1
        //    };

        //    string json = JsonConvert.SerializeObject(order, new JsonSerializerSettings
        //    {
        //        Formatting = Formatting.None,
        //        NullValueHandling = NullValueHandling.Include
        //    });

        //    using (HttpClient client = new HttpClient())
        //    {
        //        string url = "https://hugin.bukkasoft.com/hugintps/TPSService/order?okc_id=" + cid + "&password=" + password;
        //        StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

        //        HttpResponseMessage response = await client.PostAsync(url, content);
        //        string result = await response.Content.ReadAsStringAsync();

        //        return "Status: " + response.StatusCode + Environment.NewLine + "Yanıt: " + result;
        //    }
        //}
//    }
//}
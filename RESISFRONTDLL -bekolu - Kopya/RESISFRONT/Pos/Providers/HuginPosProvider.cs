using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using RESISFRONT.Models;
using RESISFRONT.Models.Pos.Common;
using RESISFRONT.Pos.Base;
using RESISFRONT;

namespace RESISFRONT.Pos.Providers
{
    /// <summary>
    /// Hugin POS Provider - Mevcut Hugin entegrasyonunu yeni yapıya adapte eder
    /// </summary>
    public class HuginPosProvider : BasePosProvider
    {
        private readonly HttpClient _httpClient;

        public override string ProviderName => "Hugin";

        public HuginPosProvider()
        {
            _httpClient = new HttpClient();
        }

        public override async Task<PosOrderResponse> SendOrderAsync(PosOrderRequest request)
        {
            ValidateConfiguration();
            ValidateRequest(request);

            try
            {
                // Ortak modeli Hugin formatına dönüştür
                var huginOrder = ConvertToHuginFormat(request);

                // JSON'a serialize et
                string json = JsonConvert.SerializeObject(huginOrder, Formatting.Indented);

                // HTTP POST isteği gönder
                string url = $"https://hugin.bukkasoft.com/hugintps/TPSService/order?okc_id={_config.DeviceId}&password={_config.Password}";
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(url, content);
                string result = await response.Content.ReadAsStringAsync();

                // Yanıtı parse et
                return ParseResponse(result, response.StatusCode);
            }
            catch (Exception ex)
            {
                return new PosOrderResponse
                {
                    IsSuccess = false,
                    Message = $"Hugin order send error: {ex.Message}",
                    ErrorCode = "EXCEPTION",
                    RawResponse = ex.ToString()
                };
            }
        }

        /// <summary>
        /// Ortak modeli Hugin formatına dönüştürür
        /// </summary>
        private HuginOrderJsonHelper.SalesInfo ConvertToHuginFormat(PosOrderRequest request)
        {
            var salesInfo = new HuginOrderJsonHelper.SalesInfo
            {
                Document = new HuginOrderJsonHelper.Document
                {
                    OkcId = _config.DeviceId,
                    OkcPassword = _config.Password,
                    DocumentType = request.IsEInvoice ? 4 : 1, // 1: Fiş, 4: E-Fatura
                    DocumentNo = 1,
                    DocumentDate = request.OrderDate,
                    ZNo = 1,
                    CashierNum = request.CashierNumber ?? "9",
                    FooterNotes = request.FooterNotes ?? new List<string>(),
                    OrderCode = request.OrderCode,
                    TokenId = request.TableName ?? "",
                    CustomTags = new List<object>(),
                    DocumentStatus = 0
                },
                SaleItems = request.Items.Select(item => new HuginOrderJsonHelper.SaleItem
                {
                    Definition = item.Name,
                    Quantity = (double)item.Quantity,
                    Amount = (double)item.Amount,
                    Price = (double)item.Price,
                    VatRate = item.TaxPercent,
                    DepartmentId = item.DepartmentId,
                    PLUNo = 0,
                    Barcode = item.Barcode ?? "",
                    ReferenceCode = item.ReferenceCode ?? "",
                    Weighable = "",
                    SalesPerson = request.SalesPerson,
                    ProductSerialNum = "",
                    StockControl = 0,
                    ItemNotes = item.Notes ?? new List<string>(),
                    CustomTags = new List<HuginOrderJsonHelper.CustomTag>(),
                    DiscountInfo = new HuginOrderJsonHelper.DiscountInfo
                    {
                        DiscountRate = 0,
                        DiscountTotal = 0,
                        DiscountNotes = new List<string>()
                    }
                }).ToList(),
                PayItems = request.Payments.Select(payment => new HuginOrderJsonHelper.PayItem
                {
                    Amount = (double)payment.Amount,
                    PaymentType = (int)payment.PaymentType,
                    InstallmentNo = payment.InstallmentNo,
                    PaymentSubType = payment.PaymentType == PosPaymentType.Cash ? 1 : 0,
                    Definition = "",
                    ReferenceCode = payment.ReferenceCode ?? "",
                    IssuerId = "",
                    CardNumber = payment.CardNumber ?? "",
                    AcquireId = "",
                    CreditCardHolder = "",
                    AcquirerId = ""
                }).ToList(),
                SalesTotal = (double)request.TotalAmount,
                DiscountCode = request.DiscountAmount > 0 ? "DSC" : "",
                DiscountInfo = new HuginOrderJsonHelper.DiscountInfo
                {
                    DiscountRate = (int)request.DiscountPercent,
                    DiscountTotal = (double)request.DiscountAmount,
                    DiscountNotes = new List<string>()
                },
                CustomerInfo = request.CustomerInfo != null ? new HuginOrderJsonHelper.CustomerInfo
                {
                    Name = request.CustomerInfo.Name ?? "",
                    ID = request.CustomerInfo.TaxNumber ?? "",
                    TaxNumber = request.CustomerInfo.TaxNumber ?? "",
                    Email = request.CustomerInfo.Email ?? "",
                    TaxOffice = request.CustomerInfo.TaxOffice ?? ""
                } : new HuginOrderJsonHelper.CustomerInfo
                {
                    Name = "",
                    ID = "",
                    TaxNumber = "",
                    Email = "",
                    TaxOffice = ""
                },
                SalesPerson = request.SalesPerson,
                InvoiceNo = "",
                PacketNumber = 1
            };

            return salesInfo;
        }

        /// <summary>
        /// Hugin yanıtını parse eder
        /// </summary>
        private PosOrderResponse ParseResponse(string rawResponse, System.Net.HttpStatusCode statusCode)
        {
            var response = new PosOrderResponse
            {
                RawResponse = rawResponse,
                IsSuccess = statusCode == System.Net.HttpStatusCode.OK
            };

            try
            {
                // JSON yanıtını parse etmeye çalış
                int jsonStart = rawResponse.IndexOf('{');
                int jsonEnd = rawResponse.LastIndexOf('}');

                if (jsonStart != -1 && jsonEnd != -1 && jsonEnd > jsonStart)
                {
                    string jsonString = rawResponse.Substring(jsonStart, jsonEnd - jsonStart + 1);
                    dynamic jsonResponse = JsonConvert.DeserializeObject(jsonString);

                    if (jsonResponse != null)
                    {
                        response.IsSuccess = jsonResponse.ErrorCode == 0 || jsonResponse.ErrorCode == null;
                        response.Message = jsonResponse.ErrorMessage?.ToString() ?? jsonResponse.Message?.ToString() ?? "Order sent successfully";
                        response.ErrorCode = jsonResponse.ErrorCode?.ToString() ?? "0";
                        response.InvoiceNumber = jsonResponse.InvoiceNumber?.ToString() ?? "";
                    }
                }
                else
                {
                    response.Message = rawResponse;
                }
            }
            catch (Exception ex)
            {
                response.Message = $"Parse error: {ex.Message}. Raw response: {rawResponse}";
            }

            return response;
        }

        public override async Task<bool> TestConnectionAsync()
        {
            ValidateConfiguration();

            try
            {
                // Basit bir test isteği gönder
                string url = $"https://hugin.bukkasoft.com/hugintps/TPSService/test?okc_id={_config.DeviceId}";
                var response = await _httpClient.GetAsync(url);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Mevcut SendHuginOrderAsync metodunu kullanarak sipariş gönderir (geriye dönük uyumluluk)
        /// </summary>
        public async Task<PosOrderResponse> SendOrderFromSqlAsync(SqlConnection sqlCon, string adisyonNo)
        {
            ValidateConfiguration();

            try
            {
                // Mevcut HuginOrderJsonHelper metodunu kullan
                string result = await HuginOrderJsonHelper.SendHuginOrderAsync(sqlCon, adisyonNo, _config.DeviceId, _config.Password);

                return ParseResponse(result, System.Net.HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return new PosOrderResponse
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}",
                    ErrorCode = "EXCEPTION",
                    RawResponse = ex.ToString()
                };
            }
        }
    }
}


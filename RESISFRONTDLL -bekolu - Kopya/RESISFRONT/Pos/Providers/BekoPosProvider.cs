using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using RESISFRONT.Models.Pos.Common;
using RESISFRONT.Pos.Base;

namespace RESISFRONT.Pos.Providers
{
    /// <summary>
    /// Beko (Token) POS Provider
    /// Dokümantasyon: https://developer.tokeninc.com/token-developer-portal-1/x-platform
    /// </summary>
    public class BekoPosProvider : BasePosProvider
    {
        private readonly HttpClient _httpClient;

        public override string ProviderName => "Beko";

        public BekoPosProvider()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        public override async Task<PosOrderResponse> SendOrderAsync(PosOrderRequest request)
        {
            ValidateConfiguration();
            ValidateRequest(request);

            try
            {
                // Beko (Token) formatına dönüştür
                var bekoOrder = ConvertToBekoFormat(request);

                // JSON'a serialize et
                string json = JsonConvert.SerializeObject(bekoOrder, Formatting.None);
                
                // Debug: JSON'u logla
                System.Diagnostics.Debug.WriteLine($"=== Beko API Request ===");
                System.Diagnostics.Debug.WriteLine($"URL: {_config.ApiUrl ?? "https://api.tokeninc.com/api/v1/basket"}");
                System.Diagnostics.Debug.WriteLine($"DeviceId: {_config.DeviceId ?? "(empty)"}");
                System.Diagnostics.Debug.WriteLine($"JSON: {json}");
                System.Diagnostics.Debug.WriteLine($"========================");

                // HTTP POST isteği gönder
                // Beko API endpoint'i (dokümantasyona göre güncellenebilir)
                string url = _config.ApiUrl ?? "https://api.tokeninc.com/api/v1/basket";
                
                if (!string.IsNullOrEmpty(_config.DeviceId))
                {
                    url += $"?okc_id={_config.DeviceId}";
                }

                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                
                // Authentication header ekle
                _httpClient.DefaultRequestHeaders.Clear(); // Önceki header'ları temizle
                if (!string.IsNullOrEmpty(_config.Password))
                {
                    _httpClient.DefaultRequestHeaders.Authorization = 
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _config.Password);
                }
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
                // NOT: Content-Type zaten StringContent oluşturulurken ekleniyor, buraya eklemeye gerek yok!

                HttpResponseMessage response = await _httpClient.PostAsync(url, content);
                string result = await response.Content.ReadAsStringAsync();
                
                // Debug: Response'u logla
                System.Diagnostics.Debug.WriteLine($"=== Beko API Response ===");
                System.Diagnostics.Debug.WriteLine($"Status Code: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"Response: {result}");
                System.Diagnostics.Debug.WriteLine($"========================");

                return ParseResponse(result, response.StatusCode);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== Beko Exception ===");
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack: {ex.StackTrace}");
                System.Diagnostics.Debug.WriteLine($"======================");
                
                return new PosOrderResponse
                {
                    IsSuccess = false,
                    Message = $"Beko order send error: {ex.Message}",
                    ErrorCode = "EXCEPTION",
                    RawResponse = ex.ToString()
                };
            }
        }

        /// <summary>
        /// Ortak modeli Beko (Token) formatına dönüştürür
        /// Beko dokümantasyonuna göre: basketID, currencyId, items, paymentItems
        /// </summary>
        private object ConvertToBekoFormat(PosOrderRequest request)
        {
            // Beko basket formatı (Token X Platform dokümantasyonuna göre)
            var bekoOrder = new
            {
                basketID = Guid.NewGuid().ToString(), // Benzersiz basket ID
                currencyId = request.Payments.FirstOrDefault()?.CurrencyId ?? null, // Döviz kullanılıyorsa
                items = request.Items.Select(item => new
                {
                    name = item.Name,
                    price = (int)(item.Price * 100), // Kuruş cinsinden (ör: 500 = 5.00 TL)
                    sectionNo = item.DepartmentId,
                    taxPercent = item.TaxPercent * 10, // Beko formatında (ör: 1000 = %10)
                    quantity = (int)(item.Quantity * 1000) // Beko formatında (ör: 1000 = 1 adet)
                }).ToList(),
                paymentItems = request.Payments.Select(payment => new
                {
                    type = GetBekoPaymentType(payment.PaymentType),
                    currencyId = payment.CurrencyId,
                    amount = (int)(payment.Amount * 100) // Kuruş cinsinden
                }).ToList()
            };

            return bekoOrder;
        }

        /// <summary>
        /// Beko ödeme tipi mapping
        /// Dokümantasyona göre:
        /// type = 5 (PAYMENT_CURRENCY) - Döviz nakit
        /// type = 3 (PAYMENT_CREDITCARD) - Kredi kartı
        /// </summary>
        private int GetBekoPaymentType(PosPaymentType paymentType)
        {
            switch (paymentType)
            {
                case PosPaymentType.Cash:
                    return 1; // PAYMENT_CASH
                case PosPaymentType.CreditCard:
                    return 3; // PAYMENT_CREDITCARD
                case PosPaymentType.Currency:
                    return 5; // PAYMENT_CURRENCY (Döviz nakit)
                case PosPaymentType.CurrencyCreditCard:
                    return 3; // PAYMENT_CREDITCARD (currencyId ile birlikte kullanılır)
                case PosPaymentType.FoodCard:
                    return 2; // PAYMENT_FOODCARD (varsayılan)
                default:
                    return 1; // PAYMENT_CASH
            }
        }

        private PosOrderResponse ParseResponse(string rawResponse, System.Net.HttpStatusCode statusCode)
        {
            var response = new PosOrderResponse
            {
                RawResponse = rawResponse,
                IsSuccess = statusCode == System.Net.HttpStatusCode.OK || statusCode == System.Net.HttpStatusCode.Created
            };

            try
            {
                dynamic jsonResponse = JsonConvert.DeserializeObject(rawResponse);

                if (jsonResponse != null)
                {
                    response.IsSuccess = jsonResponse.success == true || jsonResponse.status == "success" || jsonResponse.errorCode == 0;
                    response.Message = jsonResponse.message?.ToString() ?? jsonResponse.errorMessage?.ToString() ?? "Order processed";
                    response.ErrorCode = jsonResponse.errorCode?.ToString() ?? "";
                    response.InvoiceNumber = jsonResponse.invoiceNumber?.ToString() ?? jsonResponse.basketID?.ToString() ?? "";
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

        public override async Task<object> GetFiscalInfoAsync()
        {
            ValidateConfiguration();

            try
            {
                // Beko dokümantasyonuna göre getFiscalInfo ile günlük kurları alınabilir
                string url = _config.ApiUrl ?? "https://api.tokeninc.com/api/v1/fiscal-info";
                
                if (!string.IsNullOrEmpty(_config.DeviceId))
                {
                    url += $"?okc_id={_config.DeviceId}";
                }

                if (!string.IsNullOrEmpty(_config.Password))
                {
                    _httpClient.DefaultRequestHeaders.Authorization = 
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _config.Password);
                }

                var response = await _httpClient.GetAsync(url);
                string result = await response.Content.ReadAsStringAsync();

                return JsonConvert.DeserializeObject(result);
            }
            catch (Exception ex)
            {
                return new { error = ex.Message };
            }
        }

        public override async Task<bool> TestConnectionAsync()
        {
            ValidateConfiguration();

            try
            {
                string url = _config.ApiUrl ?? "https://api.tokeninc.com/api/v1/health";
                
                if (!string.IsNullOrEmpty(_config.Password))
                {
                    _httpClient.DefaultRequestHeaders.Authorization = 
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _config.Password);
                }

                var response = await _httpClient.GetAsync(url);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}


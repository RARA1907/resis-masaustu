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
    /// Pavo POS Provider
    /// Dokümantasyon: https://developer.pavopay.dev/
    /// </summary>
    public class PavoPosProvider : BasePosProvider
    {
        private readonly HttpClient _httpClient;

        public override string ProviderName => "Pavo";

        public PavoPosProvider()
        {
            _httpClient = new HttpClient();
            // Timeout ayarı
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        public override async Task<PosOrderResponse> SendOrderAsync(PosOrderRequest request)
        {
            ValidateConfiguration();
            ValidateRequest(request);

            try
            {
                // Pavo formatına dönüştür
                var pavoOrder = ConvertToPavoFormat(request);

                // JSON'a serialize et
                string json = JsonConvert.SerializeObject(pavoOrder, Formatting.None);

                // HTTP POST isteği gönder
                string url = _config.ApiUrl ?? "https://api.pavopay.dev/api/v1/orders"; // Varsayılan URL
                
                if (!string.IsNullOrEmpty(_config.DeviceId))
                {
                    url += $"?device_id={_config.DeviceId}";
                }

                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                
                // Authentication header ekle (gerekirse)
                if (!string.IsNullOrEmpty(_config.Password))
                {
                    _httpClient.DefaultRequestHeaders.Authorization = 
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _config.Password);
                }

                HttpResponseMessage response = await _httpClient.PostAsync(url, content);
                string result = await response.Content.ReadAsStringAsync();

                return ParseResponse(result, response.StatusCode);
            }
            catch (Exception ex)
            {
                return new PosOrderResponse
                {
                    IsSuccess = false,
                    Message = $"Pavo order send error: {ex.Message}",
                    ErrorCode = "EXCEPTION",
                    RawResponse = ex.ToString()
                };
            }
        }

        /// <summary>
        /// Ortak modeli Pavo formatına dönüştürür
        /// </summary>
        private object ConvertToPavoFormat(PosOrderRequest request)
        {
            // Pavo API formatına göre düzenle (dokümantasyona göre)
            var pavoOrder = new
            {
                order_code = request.OrderCode,
                order_date = request.OrderDate.ToString("yyyy-MM-dd HH:mm:ss"),
                table_name = request.TableName,
                items = request.Items.Select(item => new
                {
                    name = item.Name,
                    price = item.Price,
                    quantity = item.Quantity,
                    amount = item.Amount,
                    tax_percent = item.TaxPercent,
                    department_id = item.DepartmentId,
                    barcode = item.Barcode,
                    description = item.Description
                }).ToList(),
                payments = request.Payments.Select(payment => new
                {
                    amount = payment.Amount,
                    payment_type = GetPavoPaymentType(payment.PaymentType),
                    currency_id = payment.CurrencyId,
                    installment_no = payment.InstallmentNo
                }).ToList(),
                total_amount = request.TotalAmount,
                discount_amount = request.DiscountAmount,
                discount_percent = request.DiscountPercent,
                customer = request.CustomerInfo != null ? new
                {
                    name = request.CustomerInfo.Name,
                    tax_number = request.CustomerInfo.TaxNumber,
                    tax_office = request.CustomerInfo.TaxOffice,
                    email = request.CustomerInfo.Email,
                    address = request.CustomerInfo.Address
                } : null,
                is_e_invoice = request.IsEInvoice,
                footer_notes = request.FooterNotes,
                cashier_number = request.CashierNumber
            };

            return pavoOrder;
        }

        private string GetPavoPaymentType(PosPaymentType paymentType)
        {
            switch (paymentType)
            {
                case PosPaymentType.Cash:
                    return "cash";
                case PosPaymentType.CreditCard:
                    return "credit_card";
                case PosPaymentType.FoodCard:
                    return "food_card";
                case PosPaymentType.Currency:
                    return "currency";
                case PosPaymentType.CurrencyCreditCard:
                    return "currency_credit_card";
                default:
                    return "cash";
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
                    response.IsSuccess = jsonResponse.success == true || jsonResponse.status == "success";
                    response.Message = jsonResponse.message?.ToString() ?? jsonResponse.error?.ToString() ?? "Order processed";
                    response.ErrorCode = jsonResponse.error_code?.ToString() ?? "";
                    response.InvoiceNumber = jsonResponse.invoice_number?.ToString() ?? jsonResponse.order_id?.ToString() ?? "";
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
                string url = _config.ApiUrl ?? "https://api.pavopay.dev/api/v1/health";
                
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


using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using RESISFRONT.Models.Pos.Common;
using RESISFRONT.Pos.Base;

namespace RESISFRONT.Pos.Providers
{
    /// <summary>
    /// Kablosuz POS Provider - Beko yazarkasa kablosuz bağlantı (Token Integration API).
    /// Token X Connect Cloud: Basic Auth ile OAuth token alır, /v1/basket ile fiş gönderir.
    /// Kimlik bilgileri: önce PosConfiguration (DeviceId=Client ID, Password=Client Secret),
    /// yoksa App.config appSettings (KablosuzClientId, KablosuzClientSecret) kullanılır.
    /// </summary>
    public class KablosuzPosProvider : BasePosProvider
    {
        private readonly HttpClient _httpClient;
        private string _accessToken;
        private DateTime _tokenExpiry;

        public override string ProviderName => "Kablosuz";

        private static string GetAppSetting(string key, string defaultValue = null)
        {
            try
            {
                var v = ConfigurationManager.AppSettings[key];
                return string.IsNullOrWhiteSpace(v) ? defaultValue : v.Trim();
            }
            catch { return defaultValue; }
        }

        public KablosuzPosProvider()
        {
            // ✅ FIX 1: TLS 1.2 zorunlu olarak aç (.NET Framework 4.x varsayılan olarak kapalı)
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
                                                 | SecurityProtocolType.Tls11
                                                 | SecurityProtocolType.Tls;

            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(60);
        }

        /// <summary>
        /// OAuth token alır - Basic Auth yöntemi (Token dokümantasyonuna göre)
        /// </summary>
        private async Task<string> GetAccessTokenAsync()
        {
            // Token hâlâ geçerliyse tekrar istek atma
            if (!string.IsNullOrEmpty(_accessToken) && DateTime.Now < _tokenExpiry)
            {
                System.Diagnostics.Debug.WriteLine("Mevcut token kullanılıyor (cache).");
                return _accessToken;
            }

            try
            {
                string clientId = !string.IsNullOrWhiteSpace(_config?.DeviceId) ? _config.DeviceId : GetAppSetting("KablosuzClientId");
                string clientSecret = !string.IsNullOrWhiteSpace(_config?.Password) ? _config.Password : GetAppSetting("KablosuzClientSecret");
                string tokenUrl = GetAppSetting("KablosuzTokenUrl", "https://test-api.devtokeninc.com/app-store/external/v1/auth/token");
                if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
                    throw new InvalidOperationException("Kablosuz API kimlik bilgileri tanımlı değil. App.config (KablosuzClientId, KablosuzClientSecret) veya yazarkasa tanımındaki CID/Şifre alanlarını doldurun.");

                System.Diagnostics.Debug.WriteLine("========================================");
                System.Diagnostics.Debug.WriteLine("=== KABLOSUZ OAUTH TOKEN İSTEĞİ ===");
                System.Diagnostics.Debug.WriteLine($"Token URL: {tokenUrl}");
                System.Diagnostics.Debug.WriteLine($"Client ID: {clientId}");
                System.Diagnostics.Debug.WriteLine("========================================");

                // Token API dokümantasyonuna göre client credentials Basic Auth header'da gönderilir.
                string basicCredentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}"));
                var formData = new Dictionary<string, string>
                {
                    { "grant_type", "client_credentials" }
                };
                var authRequest = new HttpRequestMessage(HttpMethod.Post, tokenUrl);
                authRequest.Headers.Authorization = new AuthenticationHeaderValue("Basic", basicCredentials);
                authRequest.Content = new FormUrlEncodedContent(formData);

                System.Diagnostics.Debug.WriteLine("OAuth token isteği gönderiliyor...");
                var response = await _httpClient.SendAsync(authRequest);
                string result = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"OAuth Token Response Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"OAuth Token Response: {result}");

                if (response.IsSuccessStatusCode)
                {
                    dynamic tokenResponse = JsonConvert.DeserializeObject(result);
                    dynamic tokenResult = tokenResponse.result ?? tokenResponse;
                    _accessToken = (tokenResult.accessToken ?? tokenResult.access_token)?.ToString();

                    int expiresIn = tokenResult.expiresIn != null ? (int)tokenResult.expiresIn : 3600;
                    _tokenExpiry = DateTime.Now.AddSeconds(expiresIn - 60); // 1 dk erken yenile

                    System.Diagnostics.Debug.WriteLine($"Token başarıyla alındı. Geçerlilik: {expiresIn} saniye");
                    return _accessToken;
                }
                else
                {
                    throw new Exception($"Token alınamadı (HTTP {(int)response.StatusCode}): {result}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("========================================");
                System.Diagnostics.Debug.WriteLine("=== KABLOSUZ OAUTH TOKEN HATASI ===");
                System.Diagnostics.Debug.WriteLine($"Hata: {ex.Message}");
                if (ex.InnerException != null)
                    System.Diagnostics.Debug.WriteLine($"İç Hata: {ex.InnerException.Message}");
                System.Diagnostics.Debug.WriteLine("========================================");

                throw new Exception($"OAuth token hatası: {ex.Message}", ex);
            }
        }

        public override async Task<PosOrderResponse> SendOrderAsync(PosOrderRequest request)
        {
            ValidateConfiguration();
            ValidateRequest(request);

            try
            {
                // Daha önce ödendi mi kontrol et
                try
                {
                    string adisyonEscCheck = Uri.EscapeDataString(request.OrderCode ?? "");
                    using (var checkClient = new HttpClient())
                    {
                        var paidCheckResp = await checkClient.GetAsync(
                            $"https://hugin.bukkasoft.com/test/bekocheck?adisyonNo={adisyonEscCheck}");
                        string paidCheckJson = await paidCheckResp.Content.ReadAsStringAsync();
                        dynamic paidCheckData = JsonConvert.DeserializeObject(paidCheckJson);

                        bool paid = paidCheckData?.paid == true;
                        if (paid)
                        {
                            string receiptNo = paidCheckData?.receiptNo?.ToString() ?? "";
                            return new PosOrderResponse
                            {
                                IsSuccess = false,
                                Message = $"Bu adisyon zaten yazarkasada ödendi! Fiş No: {receiptNo}",
                                ErrorCode = "ALREADY_PAID",
                                InvoiceNumber = receiptNo
                            };
                        }
                    }
                }
                catch { } // Kontrol başarısız olursa devam et

                // 1) Token al
                string accessToken = await GetAccessTokenAsync();
                if (string.IsNullOrEmpty(accessToken))
                {
                    return new PosOrderResponse
                    {
                        IsSuccess = false,
                        Message = "OAuth token alınamadı",
                        ErrorCode = "AUTH_ERROR"
                    };
                }

                // 2) Basket oluştur
                var kablosuzOrder = ConvertToKablosuzFormat(request);
                string json = JsonConvert.SerializeObject(kablosuzOrder, Formatting.None);

                System.Diagnostics.Debug.WriteLine("========================================");
                System.Diagnostics.Debug.WriteLine("=== KABLOSUZ BASKET JSON (GÖNDERİLEN) ===");
                System.Diagnostics.Debug.WriteLine(JsonConvert.SerializeObject(kablosuzOrder, Formatting.Indented));
                System.Diagnostics.Debug.WriteLine("========================================");

                string baseUrl = GetAppSetting("KablosuzBaseUrl", "https://test-api.devtokeninc.com/dtokc/integration");
                string basketUrl = $"{baseUrl.TrimEnd('/')}/v1/basket";

                System.Diagnostics.Debug.WriteLine($"Basket URL: {basketUrl}");

                // Önceki basket varsa sil
                string existingBasketUrl = GetAppSetting("KablosuzBaseUrl",
                    "https://test-api.devtokeninc.com/dtokc/integration");

                string adisyonEsc = Uri.EscapeDataString(request.OrderCode ?? "");
                string checkUrl = $"https://hugin.bukkasoft.com/test/bekobasket?adisyonNo={adisyonEsc}";
                var checkReq = new HttpRequestMessage(HttpMethod.Get, checkUrl);
                var checkResp = await _httpClient.SendAsync(checkReq);
                string checkResult = await checkResp.Content.ReadAsStringAsync();

                dynamic checkData = JsonConvert.DeserializeObject(checkResult);
                string existingBasketId = checkData?.basketId?.ToString() ?? "";

                if (!string.IsNullOrWhiteSpace(existingBasketId))
                {
                    // Önce sil
                    var deleteReq = new HttpRequestMessage(HttpMethod.Delete,
                        $"{existingBasketUrl.TrimEnd('/')}/v1/basket/{existingBasketId}");
                    deleteReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                    await _httpClient.SendAsync(deleteReq);

                    System.Diagnostics.Debug.WriteLine($"Eski basket silindi: {existingBasketId}");

                    // basket dosyasını da sil
                    var deleteFileReq = new HttpRequestMessage(HttpMethod.Delete,
                        $"https://hugin.bukkasoft.com/test/bekobasket?adisyonNo={adisyonEsc}");
                    await _httpClient.SendAsync(deleteFileReq);
                }

                foreach (var item in request.Items)
                {
                    System.Diagnostics.Debug.WriteLine($"Item: {item.Name}, TaxPercent: {item.TaxPercent}, DepartmentId: {item.DepartmentId}");
                }

                // 3) İstek gönder
                var basketRequest = new HttpRequestMessage(HttpMethod.Post, basketUrl);
                basketRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                basketRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                System.Diagnostics.Debug.WriteLine($"BranchId: {_config?.BranchId}");
                if (!string.IsNullOrWhiteSpace(_config.BranchId))
                    basketRequest.Headers.TryAddWithoutValidation("branch-id", _config.BranchId.Trim());
                basketRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.SendAsync(basketRequest);
                string result = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"Basket Response Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"Basket Response: {result}");

                PosOrderResponse posResponse = ParseResponse(result, response.StatusCode);

                // BasketId'yi sunucuya kaydet (adisyonNo eşleşmesi için)
                if (posResponse.IsSuccess || response.StatusCode == System.Net.HttpStatusCode.Created)
                {
                    try
                    {
                        string basketIdToSave = kablosuzOrder.GetType().GetProperty("basketID")?.GetValue(kablosuzOrder)?.ToString();
                        string adisyonNoToSave = request.OrderCode;

                        if (!string.IsNullOrWhiteSpace(basketIdToSave) && !string.IsNullOrWhiteSpace(adisyonNoToSave))
                        {
                            var saveBody = new { adisyonNo = adisyonNoToSave, basketId = basketIdToSave };
                            string saveJson = JsonConvert.SerializeObject(saveBody);

                            var saveReq = new HttpRequestMessage(HttpMethod.Post,
                                "https://hugin.bukkasoft.com/test/bekobasket");
                            saveReq.Content = new StringContent(saveJson, Encoding.UTF8, "application/json");

                            await _httpClient.SendAsync(saveReq);
                            System.Diagnostics.Debug.WriteLine($"BasketId kaydedildi: {basketIdToSave} → AdisyonNo: {adisyonNoToSave}");
                        }
                    }
                    catch (Exception saveEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"BasketId kayıt hatası: {saveEx.Message}");
                    }
                }

                return posResponse;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== KABLOSUZ BEKO HATA ===");
                System.Diagnostics.Debug.WriteLine($"Adisyon No: {request.OrderCode}");
                System.Diagnostics.Debug.WriteLine($"Hata: {ex.Message}");

                return new PosOrderResponse
                {
                    IsSuccess = false,
                    Message = $"Kablosuz order send error: {ex.Message}",
                    ErrorCode = "EXCEPTION",
                    RawResponse = ex.ToString()
                };
            }
        }

        /// <summary>
        /// Token X Platform Send Basket formatı
        /// Dokümantasyon: https://developer.tokeninc.com → Token X Connect Cloud
        /// </summary>
        private object ConvertToKablosuzFormat(PosOrderRequest request)
        {
            var basket = new
            {
                basketID = Guid.NewGuid().ToString(),
                createInvoice = false,
                documentType = 0,
                isVoid = false,
                checkNumber = request.OrderId,
                title = request.TableName ?? request.OrderCode,
                items = request.Items
                    .Where(item => !string.IsNullOrWhiteSpace(item.Name))
                    .Select(item => new
                    {
                        barcode = item.Barcode ?? "",
                        name = item.Name,
                        pluNo = 0,
                        price = (int)(item.Price * 100),        // ₺15.00 → 1500
                        sectionNo = item.DepartmentId,
                        taxPercent = item.TaxPercent * 100,
                        type = 0,
                        limit = 0,
                        quantity = (int)(item.Quantity * 1000)     // 1 adet → 1000
                    }).ToList(),
                adjust = request.DiscountAmount > 0 ? new
                {
                    description = "İndirim",
                    discountOrSurcharge = 0,
                    type = 0,
                    value = (int)(request.DiscountAmount * 100)
                } : (object)null
            };

            return basket;
        }

        /// <summary>
        /// Token Cloud API yanıtını parse eder
        /// Başarılı: { "status": 0, "message": "OK", "receiptNo": 2, ... }
        /// Başarısız: { "status": -1, "message": "CANCELLED" }
        /// </summary>
        private PosOrderResponse ParseResponse(string rawResponse, HttpStatusCode statusCode)
        {
            var posResponse = new PosOrderResponse { RawResponse = rawResponse };

            try
            {
                dynamic json = JsonConvert.DeserializeObject(rawResponse);

                if (json != null)
                {
                    // Token Cloud API: status 0 = başarılı, -1 = başarısız
                    int status = json.status != null ? (int)json.status : -1;
                    posResponse.IsSuccess = (status == 0);
                    posResponse.Message = json.message?.ToString() ?? rawResponse;
                    posResponse.ErrorCode = status.ToString();
                    posResponse.InvoiceNumber = json.receiptNo?.ToString()
                                             ?? json.UUID?.ToString()
                                             ?? "";
                }
                else
                {
                    posResponse.IsSuccess = false;
                    posResponse.Message = rawResponse;
                }
            }
            catch (Exception ex)
            {
                posResponse.IsSuccess = false;
                posResponse.Message = $"Parse hatası: {ex.Message}. Ham yanıt: {rawResponse}";
            }

            return posResponse;
        }

        public override async Task<bool> TestConnectionAsync()
        {
            ValidateConfiguration();
            try
            {
                string token = await GetAccessTokenAsync();
                return !string.IsNullOrEmpty(token);
            }
            catch
            {
                return false;
            }
        }

        public override async Task<object> GetFiscalInfoAsync()
        {
            ValidateConfiguration();
            try
            {
                string accessToken = await GetAccessTokenAsync();
                if (string.IsNullOrEmpty(accessToken))
                    return new { error = "Token alınamadı" };

                string baseUrl = GetAppSetting("KablosuzBaseUrl", "https://test-api.devtokeninc.com/dtokc/integration");
                string url = $"{baseUrl.TrimEnd('/')}/v1/fiscal-parameters";

                var req = new HttpRequestMessage(HttpMethod.Get, url);
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                var response = await _httpClient.SendAsync(req);
                string result = await response.Content.ReadAsStringAsync();

                return JsonConvert.DeserializeObject(result);
            }
            catch (Exception ex)
            {
                return new { error = ex.Message };
            }
        }
    }
}

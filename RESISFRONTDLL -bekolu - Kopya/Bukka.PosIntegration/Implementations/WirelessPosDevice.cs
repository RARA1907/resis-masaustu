using Bukka.PosIntegration.Common;
using Bukka.PosIntegration.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Bukka.PosIntegration.Implementations
{
    /// <summary>
    /// Kablosuz POS cihaz implementasyonu
    /// Token X Connect Cloud API kullanır
    /// </summary>
    public class WirelessPosDevice : BasePosDevice
    {
        private static readonly Random _random = new Random();
        private readonly HttpClient _httpClient;
        private string _apiEndpoint;
        private string _apiKey;

        public WirelessPosDevice(string apiEndpoint, string apiKey, ILogger logger = null, HttpClient httpClient = null) : base(logger)
        {
            _apiEndpoint = apiEndpoint;
            _apiKey = apiKey;
            _httpClient = httpClient ?? new HttpClient();
            
            if (!string.IsNullOrEmpty(_apiKey))
            {
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
            }
            _httpClient.DefaultRequestHeaders.Add("Content-Type", "application/json");
        }

        public override async Task<ConnectResult> ConnectAsync(ConnectOptions options, CancellationToken ct)
        {
            CurrentOptions = options;
            if (string.IsNullOrEmpty(_apiEndpoint))
            {
                _apiEndpoint = options.ApiEndpoint;
            }

            if (string.IsNullOrEmpty(_apiKey))
            {
                _apiKey = options.ApiKey;
            }

            try
            {
                Logger?.LogInformation("Kablosuz cihaza bağlanılıyor... Endpoint: {Endpoint}", _apiEndpoint);

                if (string.IsNullOrEmpty(_apiEndpoint))
                {
                    throw new ArgumentException("API Endpoint belirtilmelidir");
                }

                // Mock bağlantı kontrolü - gerçek implementasyonda API'ye ping atılır
                await ExecuteWithTimeoutAsync(async () =>
                {
                    // Simüle edilmiş API çağrısı
                    // Gerçek implementasyonda: await _httpClient.GetAsync($"{_apiEndpoint}/health", ct)
                    await Task.Delay(500, ct).ConfigureAwait(false);
                    return new ConnectResult
                    {
                        Success = true,
                        DeviceId = "WIRELESS-DEVICE-001"
                    };
                }, options.TimeoutSeconds, ct);

                IsConnected = true;
                Logger?.LogInformation("Kablosuz cihaza bağlanıldı");
                
                return new ConnectResult
                {
                    Success = true,
                    DeviceId = "WIRELESS-DEVICE-001",
                    RawResponse = JsonConvert.SerializeObject(new { endpoint = _apiEndpoint, connected = true })
                };
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "Kablosuz bağlantı hatası");
                return new ConnectResult
                {
                    Success = false,
                    ErrorCode = "WIRELESS_CONNECTION_ERROR",
                    ErrorMessage = ex.Message
                };
            }
        }

        public override async Task<PaymentResponse> SendPaymentAsync(PaymentRequest request, CancellationToken ct)
        {
            EnsureConnected();

            try
            {
                Logger?.LogInformation("Ödeme gönderiliyor (kablosuz): {Amount} {Type}", request.FisTutari, request.OdemeTipi);

                var paymentData = new
                {
                    amount = (int)(request.FisTutari * 100),
                    paymentType = (int)request.OdemeTipi,
                    description = request.Description ?? GetPaymentDescription(request.OdemeTipi),
                    isInvoice = request.IsFatura,
                    invoiceAmount = request.FaturaTutari != null ? (int)(request.FaturaTutari.Value * 100) : (int?)null,
                    orderNumber = request.SiparisNo
                };

                string json = JsonConvert.SerializeObject(paymentData);
                Logger?.LogDebug("Ödeme JSON: {Json}", json);

                // Mock API çağrısı - gerçek implementasyonda HTTP POST yapılır
                var response = await ExecuteWithTimeoutAsync(async () =>
                {
                    // Simüle edilmiş API çağrısı
                    // var content = new StringContent(json, Encoding.UTF8, "application/json");
                    // var httpResponse = await _httpClient.PostAsync($"{_apiEndpoint}/payment", content, ct);
                    // var responseJson = await httpResponse.Content.ReadAsStringAsync(ct);
                    
                    await Task.Delay(1500, ct).ConfigureAwait(false);
                    
                    // Mock response
                    return new PaymentResponse
                    {
                        Success = true,
                        ReceiptNo = $"RCP-W-{DateTime.Now:yyyyMMdd}-{_random.Next(1000, 9999)}",
                        ZNo = _random.Next(1, 100),
                        TransactionNo = Guid.NewGuid().ToString(),
                        InvoiceNo = request.IsFatura ? $"INV-W-{DateTime.Now:yyyyMMdd}-{_random.Next(100, 999)}" : null,
                        RawResponse = json
                    };
                }, CurrentOptions?.TimeoutSeconds ?? 30, ct);

                Logger?.LogInformation("Ödeme başarılı (kablosuz): {ReceiptNo}", response.ReceiptNo);
                return response;
            }
            catch (TimeoutException ex)
            {
                Logger?.LogError(ex, "Ödeme zaman aşımına uğradı (kablosuz)");
                return CreateErrorResponse<PaymentResponse>("TIMEOUT", ex.Message);
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "Ödeme hatası (kablosuz)");
                return CreateErrorResponse<PaymentResponse>("WIRELESS_PAYMENT_ERROR", ex.Message);
            }
        }

        public override async Task<ProductResponse> SendProductAsync(ProductRequest request, CancellationToken ct)
        {
            EnsureConnected();

            try
            {
                Logger?.LogInformation("Ürün gönderiliyor (kablosuz): {ProductName} - {Price}", request.UrunAdi, request.Fiyat);

                var productData = new
                {
                    productCode = request.UrunKodu,
                    name = request.UrunAdi,
                    price = (int)(request.Fiyat * 100),
                    taxRate = request.KdvOrani,
                    groupCode = request.GrupKodu,
                    pluNo = request.PluNo,
                    quantity = (int)(request.Quantity * 1000)
                };

                string json = JsonConvert.SerializeObject(productData);
                Logger?.LogDebug("Ürün JSON: {Json}", json);

                // Mock API çağrısı
                var response = await ExecuteWithTimeoutAsync(async () =>
                {
                    await Task.Delay(800, ct).ConfigureAwait(false);
                    
                    return new ProductResponse
                    {
                        Success = true,
                        UrunKodu = request.UrunKodu,
                        TotalAmount = request.Fiyat * request.Quantity,
                        RawResponse = json
                    };
                }, CurrentOptions?.TimeoutSeconds ?? 30, ct);

                Logger?.LogInformation("Ürün gönderildi (kablosuz): {ProductCode}", request.UrunKodu);
                return response;
            }
            catch (TimeoutException ex)
            {
                Logger?.LogError(ex, "Ürün gönderme zaman aşımına uğradı (kablosuz)");
                return CreateErrorResponse<ProductResponse>("TIMEOUT", ex.Message);
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "Ürün gönderme hatası (kablosuz)");
                return CreateErrorResponse<ProductResponse>("WIRELESS_PRODUCT_ERROR", ex.Message);
            }
        }

        public override async Task<PluResponse> DefinePluAsync(PluRequest request, CancellationToken ct)
        {
            EnsureConnected();

            try
            {
                Logger?.LogInformation("PLU tanımlanıyor (kablosuz): {PluNo} - {Name}", request.PluNo, request.UrunAdi);

                var pluData = new
                {
                    pluNo = request.PluNo,
                    name = request.UrunAdi,
                    price = (int)(request.Fiyat * 100),
                    taxRate = request.KdvOrani,
                    groupCode = request.GrupKodu,
                    barcode = request.Barcode
                };

                string json = JsonConvert.SerializeObject(pluData);
                Logger?.LogDebug("PLU JSON: {Json}", json);

                // Mock API çağrısı
                var response = await ExecuteWithTimeoutAsync(async () =>
                {
                    await Task.Delay(500, ct).ConfigureAwait(false);
                    return new PluResponse { Success = true, PluNo = request.PluNo, RawResponse = json };
                }, CurrentOptions?.TimeoutSeconds ?? 30, ct);

                Logger?.LogInformation("PLU tanımlandı (kablosuz): {PluNo}", request.PluNo);
                return response;
            }
            catch (TimeoutException ex)
            {
                Logger?.LogError(ex, "PLU tanımlama zaman aşımına uğradı (kablosuz)");
                return CreateErrorResponse<PluResponse>("TIMEOUT", ex.Message);
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "PLU tanımlama hatası (kablosuz)");
                return CreateErrorResponse<PluResponse>("WIRELESS_PLU_ERROR", ex.Message);
            }
        }

        public override async Task<GroupResponse> DefineGroupAsync(GroupRequest request, CancellationToken ct)
        {
            EnsureConnected();

            try
            {
                Logger?.LogInformation("Grup tanımlanıyor (kablosuz): {GrupKodu} - {Name}", request.GrupKodu, request.GrupAdi);

                var groupData = new
                {
                    groupCode = request.GrupKodu,
                    name = request.GrupAdi,
                    taxRate = request.KdvOrani,
                    defaultPrice = request.VarsayilanFiyat != null ? (int)(request.VarsayilanFiyat.Value * 100) : (int?)null
                };

                string json = JsonConvert.SerializeObject(groupData);
                Logger?.LogDebug("Grup JSON: {Json}", json);

                // Mock API çağrısı
                var response = await ExecuteWithTimeoutAsync(async () =>
                {
                    await Task.Delay(500, ct).ConfigureAwait(false);
                    return new GroupResponse { Success = true, GrupKodu = request.GrupKodu, RawResponse = json };
                }, CurrentOptions?.TimeoutSeconds ?? 30, ct);

                Logger?.LogInformation("Grup tanımlandı (kablosuz): {GrupKodu}", request.GrupKodu);
                return response;
            }
            catch (TimeoutException ex)
            {
                Logger?.LogError(ex, "Grup tanımlama zaman aşımına uğradı (kablosuz)");
                return CreateErrorResponse<GroupResponse>("TIMEOUT", ex.Message);
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "Grup tanımlama hatası (kablosuz)");
                return CreateErrorResponse<GroupResponse>("WIRELESS_GROUP_ERROR", ex.Message);
            }
        }

        public override async Task DisconnectAsync(CancellationToken ct)
        {
            try
            {
                Logger?.LogInformation("Kablosuz cihazdan bağlantı kesiliyor...");
                
                IsConnected = false;
                
                // Gerçek implementasyonda API'ye disconnect çağrısı yapılabilir
                await Task.CompletedTask.ConfigureAwait(false);
                
                Logger?.LogInformation("Kablosuz bağlantı kesildi");
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "Bağlantı kesme hatası (kablosuz)");
            }
        }

        private static string GetPaymentDescription(OdemeTipi tipi)
        {
            switch (tipi)
            {
                case OdemeTipi.Nakit:
                    return "NAKIT";
                case OdemeTipi.KrediKarti:
                    return "KREDI KARTI";
                case OdemeTipi.YemekKarti:
                    return "YEMEK KARTI";
                default:
                    return "DIGER";
            }
        }
    }
}


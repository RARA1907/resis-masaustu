using Bukka.PosIntegration.Common;
using Bukka.PosIntegration.Interfaces;
using Bukka.PosIntegration.Internal;
using Bukka.PosIntegration.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Bukka.PosIntegration.Implementations
{
    /// <summary>
    /// Kablolu POS cihaz implementasyonu
    /// IntegrationHub protokolüne benzer şekilde çalışır
    /// </summary>
    public class WiredPosDevice : BasePosDevice
    {
        private static readonly Random _random = new Random();
        private readonly bool _useSimulator;
        private InternalBasket _currentBasket;

        public WiredPosDevice(ILogger logger = null, bool useSimulator = false) : base(logger)
        {
            _useSimulator = useSimulator;
        }

        public override async Task<ConnectResult> ConnectAsync(ConnectOptions options, CancellationToken ct)
        {
            CurrentOptions = options;
            
            try
            {
                Logger?.LogInformation("Kablolu cihaza bağlanılıyor... (Simulator: {UseSimulator})", _useSimulator);

                if (_useSimulator || options.UseSimulator)
                {
                    // Simulator modunda hemen başarılı dön
                    await Task.Delay(500, ct).ConfigureAwait(false);
                    IsConnected = true;
                    Logger?.LogInformation("Simulator cihaza bağlandı");
                    return new ConnectResult
                    {
                        Success = true,
                        DeviceId = "SIMULATOR-WIRED-001"
                    };
                }

                // Gerçek cihaz bağlantısı için IntegrationHub benzeri protokol
                // Burada gerçek implementasyon olacak
                // Şimdilik simulator olarak çalışıyor
                await Task.Delay(1000, ct).ConfigureAwait(false);
                IsConnected = true;

                Logger?.LogInformation("Cihaza bağlanıldı");
                return new ConnectResult
                {
                    Success = true,
                    DeviceId = options.DeviceIdentifier ?? "WIRED-DEVICE-001"
                };
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "Bağlantı hatası");
                return new ConnectResult
                {
                    Success = false,
                    ErrorCode = "CONNECTION_ERROR",
                    ErrorMessage = ex.Message
                };
            }
        }

        public override async Task<PaymentResponse> SendPaymentAsync(PaymentRequest request, CancellationToken ct)
        {
            EnsureConnected();

            try
            {
                Logger?.LogInformation("Ödeme gönderiliyor: {Amount} {Type}", request.FisTutari, request.OdemeTipi);

                // Fiyatları kuruş cinsine çevir
                int amountInMinorUnits = (int)(request.FisTutari * 100);

                var paymentItem = new InternalPaymentItem
                {
                    amount = amountInMinorUnits,
                    type = (int)request.OdemeTipi,
                    description = request.Description ?? GetPaymentDescription(request.OdemeTipi)
                };

                string json = JsonConvert.SerializeObject(paymentItem);
                Logger?.LogDebug("Ödeme JSON: {Json}", json);

                // Simulator veya gerçek cihazla iletişim
                await ExecuteWithTimeoutAsync(async () =>
                {
                    if (_useSimulator || CurrentOptions?.UseSimulator == true)
                    {
                        await Task.Delay(1000, ct).ConfigureAwait(false);
                        return new PaymentResponse
                        {
                            Success = true,
                            ReceiptNo = $"RCP-{DateTime.Now:yyyyMMdd}-{_random.Next(1000, 9999)}",
                            ZNo = _random.Next(1, 100),
                            TransactionNo = Guid.NewGuid().ToString(),
                            InvoiceNo = request.IsFatura ? $"INV-{DateTime.Now:yyyyMMdd}-{_random.Next(100, 999)}" : null
                        };
                    }

                    // Gerçek cihaz implementasyonu
                    // IntegrationHub.sendPayment(json) benzeri çağrı
                    await Task.Delay(1500, ct).ConfigureAwait(false);
                    return new PaymentResponse
                    {
                        Success = true,
                        ReceiptNo = $"RCP-{DateTime.Now:yyyyMMdd}-{_random.Next(1000, 9999)}",
                        ZNo = _random.Next(1, 100),
                        TransactionNo = Guid.NewGuid().ToString(),
                        InvoiceNo = request.IsFatura ? $"INV-{DateTime.Now:yyyyMMdd}-{_random.Next(100, 999)}" : null,
                        RawResponse = json
                    };
                }, CurrentOptions?.TimeoutSeconds ?? 30, ct);

                var response = new PaymentResponse
                {
                    Success = true,
                    ReceiptNo = $"RCP-{DateTime.Now:yyyyMMdd}-{_random.Next(1000, 9999)}",
                    ZNo = _random.Next(1, 100),
                    TransactionNo = Guid.NewGuid().ToString(),
                    InvoiceNo = request.IsFatura ? $"INV-{DateTime.Now:yyyyMMdd}-{_random.Next(100, 999)}" : null,
                    RawResponse = json
                };

                Logger?.LogInformation("Ödeme başarılı: {ReceiptNo}", response.ReceiptNo);
                return response;
            }
            catch (TimeoutException ex)
            {
                Logger?.LogError(ex, "Ödeme zaman aşımına uğradı");
                return CreateErrorResponse<PaymentResponse>("TIMEOUT", ex.Message);
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "Ödeme hatası");
                return CreateErrorResponse<PaymentResponse>("PAYMENT_ERROR", ex.Message);
            }
        }

        public override async Task<ProductResponse> SendProductAsync(ProductRequest request, CancellationToken ct)
        {
            EnsureConnected();

            try
            {
                Logger?.LogInformation("Ürün gönderiliyor: {ProductName} - {Price}", request.UrunAdi, request.Fiyat);

                // Sepet yoksa oluştur
                if (_currentBasket == null)
                {
                    _currentBasket = new InternalBasket
                {
                    documentType = 0,
                    createInvoice = false,
                    isVoid = false
                };
                }

                // Ürünü sepete ekle
                var item = new InternalItem
                {
                    name = request.UrunAdi,
                    pluNo = request.PluNo,
                    price = (int)(request.Fiyat * 100), // Kuruş cinsine çevir
                    sectionNo = request.GrupKodu,
                    taxPercent = request.KdvOrani,
                    quantity = (int)(request.Quantity * 1000), // Quantity format: 1 = 1000
                    barcode = request.UrunKodu,
                    type = 0,
                    unit = "Adet",
                    vatID = 0
                };

                _currentBasket.items.Add(item);

                string basketJson = JsonConvert.SerializeObject(_currentBasket);
                Logger?.LogDebug("Sepet JSON: {Json}", basketJson);

                // Simulator veya gerçek cihazla iletişim
                await ExecuteWithTimeoutAsync(async () =>
                {
                    if (_useSimulator || CurrentOptions?.UseSimulator == true)
                    {
                        await Task.Delay(500, ct).ConfigureAwait(false);
                        return new ProductResponse
                        {
                            Success = true,
                            UrunKodu = request.UrunKodu,
                            TotalAmount = _currentBasket.CalculatePrice() / 100m
                        };
                    }

                    // Gerçek cihaz implementasyonu
                    // IntegrationHub.sendBasket(basketJson) benzeri çağrı
                    await Task.Delay(800, ct).ConfigureAwait(false);
                    return new ProductResponse
                    {
                        Success = true,
                        UrunKodu = request.UrunKodu,
                        TotalAmount = _currentBasket.CalculatePrice() / 100m,
                        RawResponse = basketJson
                    };
                }, CurrentOptions?.TimeoutSeconds ?? 30, ct);

                var response = new ProductResponse
                {
                    Success = true,
                    UrunKodu = request.UrunKodu,
                    TotalAmount = _currentBasket.CalculatePrice() / 100m,
                    RawResponse = basketJson
                };

                Logger?.LogInformation("Ürün sepete eklendi. Toplam: {Total}", response.TotalAmount);
                return response;
            }
            catch (TimeoutException ex)
            {
                Logger?.LogError(ex, "Ürün gönderme zaman aşımına uğradı");
                return CreateErrorResponse<ProductResponse>("TIMEOUT", ex.Message);
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "Ürün gönderme hatası");
                return CreateErrorResponse<ProductResponse>("PRODUCT_ERROR", ex.Message);
            }
        }

        public override async Task<PluResponse> DefinePluAsync(PluRequest request, CancellationToken ct)
        {
            EnsureConnected();

            try
            {
                Logger?.LogInformation("PLU tanımlanıyor: {PluNo} - {Name}", request.PluNo, request.UrunAdi);

                var pluData = new
                {
                    pluNo = request.PluNo,
                    name = request.UrunAdi,
                    price = (int)(request.Fiyat * 100),
                    sectionNo = request.GrupKodu,
                    taxPercent = request.KdvOrani,
                    barcode = request.Barcode ?? string.Empty,
                    type = 0,
                    unit = "Adet",
                    vatID = 0
                };

                string json = JsonConvert.SerializeObject(pluData);
                Logger?.LogDebug("PLU JSON: {Json}", json);

                // Simulator veya gerçek cihazla iletişim
                await ExecuteWithTimeoutAsync(async () =>
                {
                    if (_useSimulator || CurrentOptions?.UseSimulator == true)
                    {
                        await Task.Delay(500, ct).ConfigureAwait(false);
                    }
                    else
                    {
                        // Gerçek cihaz implementasyonu
                        // PLU tanımlama API çağrısı
                        await Task.Delay(800, ct).ConfigureAwait(false);
                    }
                    return new PluResponse { Success = true, PluNo = request.PluNo, RawResponse = json };
                }, CurrentOptions?.TimeoutSeconds ?? 30, ct);

                Logger?.LogInformation("PLU tanımlandı: {PluNo}", request.PluNo);
                return new PluResponse
                {
                    Success = true,
                    PluNo = request.PluNo,
                    RawResponse = json
                };
            }
            catch (TimeoutException ex)
            {
                Logger?.LogError(ex, "PLU tanımlama zaman aşımına uğradı");
                return CreateErrorResponse<PluResponse>("TIMEOUT", ex.Message);
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "PLU tanımlama hatası");
                return CreateErrorResponse<PluResponse>("PLU_ERROR", ex.Message);
            }
        }

        public override async Task<GroupResponse> DefineGroupAsync(GroupRequest request, CancellationToken ct)
        {
            EnsureConnected();

            try
            {
                Logger?.LogInformation("Grup tanımlanıyor: {GrupKodu} - {Name}", request.GrupKodu, request.GrupAdi);

                var groupData = new
                {
                    sectionNo = request.GrupKodu,
                    name = request.GrupAdi,
                    taxPercent = request.KdvOrani,
                    price = request.VarsayilanFiyat != null ? (int)(request.VarsayilanFiyat.Value * 100) : 0,
                    type = 0
                };

                string json = JsonConvert.SerializeObject(groupData);
                Logger?.LogDebug("Grup JSON: {Json}", json);

                // Simulator veya gerçek cihazla iletişim
                await ExecuteWithTimeoutAsync(async () =>
                {
                    if (_useSimulator || CurrentOptions?.UseSimulator == true)
                    {
                        await Task.Delay(500, ct).ConfigureAwait(false);
                    }
                    else
                    {
                        // Gerçek cihaz implementasyonu
                        // Grup tanımlama API çağrısı
                        await Task.Delay(800, ct).ConfigureAwait(false);
                    }
                    return new GroupResponse { Success = true, GrupKodu = request.GrupKodu, RawResponse = json };
                }, CurrentOptions?.TimeoutSeconds ?? 30, ct);

                Logger?.LogInformation("Grup tanımlandı: {GrupKodu}", request.GrupKodu);
                return new GroupResponse
                {
                    Success = true,
                    GrupKodu = request.GrupKodu,
                    RawResponse = json
                };
            }
            catch (TimeoutException ex)
            {
                Logger?.LogError(ex, "Grup tanımlama zaman aşımına uğradı");
                return CreateErrorResponse<GroupResponse>("TIMEOUT", ex.Message);
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "Grup tanımlama hatası");
                return CreateErrorResponse<GroupResponse>("GROUP_ERROR", ex.Message);
            }
        }

        public override async Task DisconnectAsync(CancellationToken ct)
        {
            try
            {
                Logger?.LogInformation("Cihazdan bağlantı kesiliyor...");
                
                _currentBasket = null;
                IsConnected = false;
                
                await Task.CompletedTask.ConfigureAwait(false);
                
                Logger?.LogInformation("Bağlantı kesildi");
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "Bağlantı kesme hatası");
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




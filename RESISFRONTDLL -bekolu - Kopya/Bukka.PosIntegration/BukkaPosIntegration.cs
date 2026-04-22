using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Bukka.PosIntegration.Models;
using Bukka.PosIntegration.Services;
using Bukka.PosIntegration.Helpers;

namespace Bukka.PosIntegration
{
    /// <summary>
    /// Beko POS entegrasyonu - Public API
    /// </summary>
    public class BukkaPosIntegration
    {
        private static BukkaPosIntegration _instance;
        private static readonly object _instanceLock = new object();
        private static readonly SemaphoreSlim _saleSemaphore = new SemaphoreSlim(1, 1); // Aynı anda tek satış

        private readonly PosDeviceService _posDeviceService;
        private readonly SaleFlowService _saleFlowService;
        private bool _isInitialized = false;
        private readonly object _initLock = new object();

        /// <summary>
        /// Singleton instance
        /// </summary>
        public static BukkaPosIntegration Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_instanceLock)
                    {
                        if (_instance == null)
                        {
                            _instance = new BukkaPosIntegration();
                        }
                    }
                }
                return _instance;
            }
        }

        private BukkaPosIntegration()
        {
            _posDeviceService = new PosDeviceService();
            var fiscalInfoService = new FiscalInfoService(_posDeviceService, null);
            _saleFlowService = new SaleFlowService(_posDeviceService, fiscalInfoService, null);

            // Otomatik bağlantı başlat
            Task.Run(async () => await InitializeConnectionAsync());
        }

        /// <summary>
        /// Otomatik bağlantı başlat
        /// </summary>
        private async Task InitializeConnectionAsync()
        {
            lock (_initLock)
            {
                if (_isInitialized)
                    return;
                _isInitialized = true;
            }

            try
            {
                // Cihaz varsa otomatik bağlan
                if (!_posDeviceService.IsConnected)
                {
                    await _posDeviceService.ConnectAsync();
                }
            }
            catch
            {
                // Sessizce başarısız olabilir, cihaz yoksa
            }
        }

        /// <summary>
        /// Satış işlemi - TEK PUBLIC METOD
        /// </summary>
        public SaleResult ProcessSale(SaleRequest request)
        {
            // Thread-safe: Aynı anda tek satış
            if (!_saleSemaphore.Wait(TimeSpan.FromSeconds(1)))
            {
                return new SaleResult
                {
                    Success = false,
                    Message = "Başka bir satış işlemi devam ediyor, lütfen bekleyin."
                };
            }

            try
            {
                return ProcessSaleInternal(request).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                return new SaleResult
                {
                    Success = false,
                    Message = $"Satış işlemi sırasında hata: {ex.Message}"
                };
            }
            finally
            {
                _saleSemaphore.Release();
            }
        }

        /// <summary>
        /// Fiş iptal (300TR için)
        /// </summary>
        public SaleResult CancelReceipt()
        {
            try
            {
                if (!_posDeviceService.IsConnected)
                {
                    return new SaleResult
                    {
                        Success = false,
                        Message = "POS cihazı bağlı değil!"
                    };
                }

                string responseMessage = null;
                bool hasResponse = false;
                ManualResetEventSlim waitHandle = new ManualResetEventSlim(false);

                Action<int, string> handler = (type, value) =>
                {
                    if (hasResponse)
                    {
                        return;
                    }

                    bool looksLikeReceiptInfo = !string.IsNullOrEmpty(value)
                        && (value.IndexOf("\"receiptNo\"", StringComparison.OrdinalIgnoreCase) >= 0
                            || value.IndexOf("\"status\"", StringComparison.OrdinalIgnoreCase) >= 0);

                    if (type == 9 || looksLikeReceiptInfo)
                    {
                        hasResponse = true;
                        responseMessage = value;
                        waitHandle.Set();
                    }
                };

                _posDeviceService.SerialDataReceived += handler;
                try
                {
                    // Önce ödeme iptal komutunu dene
                    _posDeviceService.SendPayment("{\"isVoid\": true}");

                    // Alternatif olarak boş iptal sepeti de gönder (X30TR için)
                    var voidBasket = BasketConverter.CreateVoidBasket();
                    string json = BasketConverter.ToJson(voidBasket);
                    _posDeviceService.SendBasket(json);

                    // Kısa süre cihaz cevabı bekle
                    waitHandle.Wait(TimeSpan.FromSeconds(5));
                }
                finally
                {
                    _posDeviceService.SerialDataReceived -= handler;
                }

                if (hasResponse && !string.IsNullOrEmpty(responseMessage))
                {
                    return new SaleResult
                    {
                        Success = true,
                        Message = "Fiş iptal cevabı: " + responseMessage
                    };
                }

                return new SaleResult
                {
                    Success = true,
                    Message = "Fiş iptal komutu POS'a gönderildi. Cihaz desteklemiyorsa iptal gerçekleşmeyebilir."
                };
            }
            catch (Exception ex)
            {
                return new SaleResult
                {
                    Success = false,
                    Message = $"Fiş iptal hatası: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Satış işlemi iç mantığı
        /// </summary>
        private async Task<SaleResult> ProcessSaleInternal(SaleRequest request)
        {
            try
            {
                // A) CİHAZ KONTROLÜ
                if (!_posDeviceService.IsConnected)
                {
                    var connected = await _posDeviceService.ConnectAsync();
                    if (!connected)
                    {
                        return new SaleResult
                        {
                            Success = false,
                            Message = "POS cihazına bağlanılamadı. Lütfen cihazın bağlı ve açık olduğundan emin olun."
                        };
                    }
                }

                // B) SEPET OLUŞTUR
                if (request.Items == null || request.Items.Count == 0)
                {
                    return new SaleResult
                    {
                        Success = false,
                        Message = "Sepet boş! En az bir ürün eklenmelidir."
                    };
                }

                if (request.Payment == null)
                {
                    return new SaleResult
                    {
                        Success = false,
                        Message = "Ödeme bilgisi eksik!"
                    };
                }

                var saleItems = request.Items ?? new List<SaleItem>();
                var salePayments = new List<SalePayment>();
                if (request.Payments != null && request.Payments.Count > 0)
                {
                    foreach (var p in request.Payments)
                    {
                        salePayments.Add(new SalePayment
                    {
                            PaymentType = p.PaymentType,
                            Amount = p.Amount,
                            State = PaymentState.Pending
                        });
                    }
                }
                else
                {
                    salePayments.Add(new SalePayment
                    {
                        PaymentType = request.Payment.PaymentType,
                        Amount = request.Payment.Amount,
                        State = PaymentState.Pending
                    });
                }

                var adjust = BuildAdjustFromRequest(request);
                // Satışı başlat
                _saleFlowService.BeginSale(saleItems, salePayments, request.Note, adjust);

                bool hasExplicitPayments = request.Payments != null && request.Payments.Count > 0;

                // C) Ödeme listesi geldiyse: ürün + ödeme basket ile gönder, direkt kapat
                if (hasExplicitPayments)
                {
                    _saleFlowService.SendItemsAndPaymentsAsBasket(salePayments, markApproved: false);

                    var approvalResult = await _saleFlowService.WaitPaymentsApprovalIfNeededAsync(salePayments);
                    if (!approvalResult.Success)
                    {
                        return new SaleResult
                        {
                            Success = false,
                            Message = approvalResult.Message
                        };
                    }

                    return new SaleResult
                    {
                        Success = true,
                        Message = "Ödemeler onaylandı, satış başarıyla tamamlandı",
                        PaymentResult = new PaymentResult
                        {
                            Approved = true,
                            PaymentType = salePayments[0].PaymentType,
                            Message = approvalResult.Message,
                            AuthCode = approvalResult.AuthCode
                        }
                    };
                }

                if (request.Payment.PaymentType == PaymentType.Cash)
                {
                    // NAKİT: Ürünler + nakit ödeme TEK BASKET içinde gönder
                    return await ProcessCashSaleAsync(saleItems, salePayments[0]);
                }
                else
                {
                    // KREDİ KARTI / YEMEK KARTI: Basket SADECE ürünlerle gönder, sonra ödeme AYRI gönder
                    return await ProcessCardSaleAsync(saleItems, salePayments[0]);
                }
            }
            catch (Exception ex)
            {
                return new SaleResult
                {
                    Success = false,
                    Message = $"Satış işlemi sırasında hata: {ex.Message}"
                };
            }
        }

        private BasketConverter.SaleAdjustInternal BuildAdjustFromRequest(SaleRequest request)
        {
            if (request == null)
            {
                return null;
            }

            if (request.DiscountAmount <= 0)
            {
                return null;
            }

            int value = request.DiscountType == 1
                ? (int)Math.Round(request.DiscountAmount, 0, MidpointRounding.AwayFromZero)  // Yüzde için tam sayı
                : MoneyHelper.ToKurus(request.DiscountAmount);  // Sabit tutar için kuruş

            return new BasketConverter.SaleAdjustInternal
            {
                description = string.IsNullOrEmpty(request.DiscountDescription) ? "INDIRIM" : request.DiscountDescription,
                discountOrSurcharge = request.DiscountIsSurcharge ? 1 : 0,
                type = request.DiscountType,
                value = value
            };
        }

        /// <summary>
        /// Nakit satış işlemi
        /// </summary>
        private async Task<SaleResult> ProcessCashSaleAsync(List<SaleItem> items, SalePayment payment)
        {
            try
            {
                // 1) Basket SADECE ürünlerle gönder
                var itemsResult = await _saleFlowService.SendItemsToPosAsync();
                if (!itemsResult.Success)
                {
                    return new SaleResult
                    {
                        Success = false,
                        Message = $"Ürünler gönderilemedi: {itemsResult.Message}"
                    };
                }

                // 2) Nakit ödemeyi gönder
                // Sepet gönderildikten hemen sonra nakit ödeme gönder (tüm cihazlarda)
                payment.PaymentType = PaymentType.Cash;
                bool sentAsBasket = _saleFlowService.SendPaymentToPos(payment, forceDirectPayment: true);

                // 3) Hesabı kapat (basket ile gönderilmediyse)
                if (!sentAsBasket)
                {
                    var closeResult = await _saleFlowService.CloseReceiptAsync();
                    if (!closeResult.Success)
                {
                        return new SaleResult
                        {
                            Success = false,
                            Message = $"Hesap kapatılamadı: {closeResult.Message}"
                        };
                    }
                }

                    return new SaleResult
                    {
                        Success = true,
                        Message = "Nakit ödeme ile satış başarıyla tamamlandı",
                        PaymentResult = new PaymentResult
                        {
                            Approved = true,
                            PaymentType = PaymentType.Cash,
                            Message = "Nakit ödeme başarılı"
                        }
                    };
            }
            catch (Exception ex)
            {
                return new SaleResult
                {
                    Success = false,
                    Message = $"Nakit satış işlemi sırasında hata: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Kart/Yemek kartı satış işlemi
        /// </summary>
        private async Task<SaleResult> ProcessCardSaleAsync(List<SaleItem> items, SalePayment payment)
        {
            try
            {
                // 1) Basket SADECE ürünlerle gönder
                var itemsResult = await _saleFlowService.SendItemsToPosAsync();
                if (!itemsResult.Success)
                {
                    return new SaleResult
                    {
                        Success = false,
                        Message = $"Ürünler gönderilemedi: {itemsResult.Message}"
                    };
                }

                // 2) Kart/Yemek kartı ödemesini gönder
                bool sentAsBasket = _saleFlowService.SendPaymentToPos(payment);

                // 3) POS cevabı BEKLENMELİ - ProcessSale METODU DÖNMESİN
                var approvalResult = await _saleFlowService.WaitCardApprovalIfNeededAsync(payment);

                if (approvalResult.Success && payment.State == PaymentState.Approved)
                {
                    // Onay → fişi kapat (basket ile gönderilmediyse)
                    if (sentAsBasket)
                    {
                        return new SaleResult
                        {
                            Success = true,
                            Message = "Kart ödemesi ile satış başarıyla tamamlandı",
                            PaymentResult = new PaymentResult
                            {
                                Approved = true,
                                PaymentType = payment.PaymentType,
                                Message = approvalResult.Message,
                                AuthCode = approvalResult.AuthCode
                            }
                        };
                    }
                    else
                    {
                        var closeResult = await _saleFlowService.CloseReceiptAsync();
                        if (closeResult.Success)
                        {
                            return new SaleResult
                            {
                                Success = true,
                                Message = "Kart ödemesi ile satış başarıyla tamamlandı",
                                PaymentResult = new PaymentResult
                                {
                                    Approved = true,
                                    PaymentType = payment.PaymentType,
                                    Message = approvalResult.Message,
                                    AuthCode = approvalResult.AuthCode
                                }
                            };
                        }

                        return new SaleResult
                        {
                            Success = false,
                            Message = $"Hesap kapatılamadı: {closeResult.Message}"
                        };
                    }
                }
                else
                {
                    // Ret → fişi kapatma, hata dön
                    return new SaleResult
                    {
                        Success = false,
                        Message = approvalResult.Message ?? "Kart ödemesi reddedildi",
                        PaymentResult = new PaymentResult
                        {
                            Approved = false,
                                PaymentType = payment.PaymentType,
                            Message = approvalResult.Message ?? "Kart ödemesi reddedildi",
                            AuthCode = approvalResult.AuthCode
                        }
                    };
                }
            }
            catch (Exception ex)
            {
                return new SaleResult
                {
                    Success = false,
                    Message = $"Kart satış işlemi sırasında hata: {ex.Message}"
                };
            }
        }

    }
}



using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bukka.PosIntegration.Models;
using Bukka.PosIntegration.Helpers;
using Newtonsoft.Json;

namespace Bukka.PosIntegration.Services
{
    /// <summary>
    /// Satış akış servisi - ürün gönderme, ödeme ve hesap kapatma akışını yönetir
    /// </summary>
    public class SaleFlowService
    {
        private readonly PosDeviceService _posDeviceService;
        private readonly FiscalInfoService _fiscalInfoService;
        private readonly PaymentResponseHandler _paymentResponseHandler;
        private readonly Action<string> _logger;

        private List<SaleItem> _currentItems = new List<SaleItem>();
        private List<SalePayment> _currentPayments = new List<SalePayment>();
        private decimal _saleTotal = 0;
        private PaymentResponseResult _pendingPaymentResponse;
        private string _currentNote;
        private BasketConverter.SaleAdjustInternal _currentAdjust;
        private readonly object _paymentResponseLock = new object();

        public SaleFlowService(PosDeviceService posDeviceService, FiscalInfoService fiscalInfoService, Action<string> logger = null)
        {
            _posDeviceService = posDeviceService;
            _fiscalInfoService = fiscalInfoService;
            _paymentResponseHandler = new PaymentResponseHandler(logger);
            _logger = logger;

            // POS'tan gelen cevapları dinle
            _posDeviceService.SerialDataReceived += OnSerialDataReceived;
        }

        /// <summary>
        /// SerialDataReceived event handler - IntegrationHub'dan gelen veriler
        /// </summary>
        private void OnSerialDataReceived(int type, string value)
        {
            try
            {
                _logger?.Invoke($"\n📨 Cihazdan veri alındı - Type: {type}");
                _logger?.Invoke($"   Veri: {value}");

                // Type 3 = Ödeme sonucu (ReceiptInfo)
                // Bazı cihazlarda farklı type gelebiliyor, ReceiptInfo JSON'u yakala
                bool looksLikeReceiptInfo = !string.IsNullOrEmpty(value)
                    && (value.IndexOf("\"paymentItems\"", StringComparison.OrdinalIgnoreCase) >= 0
                        || value.IndexOf("\"receiptNo\"", StringComparison.OrdinalIgnoreCase) >= 0);

                if (type == 3 || looksLikeReceiptInfo)
                {
                    lock (_paymentResponseLock)
                    {
                        var pendingPayments = _currentPayments.Where(p => p.State == PaymentState.Pending).ToList();
                        if (pendingPayments.Count > 0)
                        {
                            var result = _paymentResponseHandler.ParseReceiptInfo(value, _currentPayments);
                            _pendingPaymentResponse = result;

                            // Ödeme durumlarını güncelle
                            if (result.PaymentUpdates != null)
                            {
                                foreach (var update in result.PaymentUpdates)
                                {
                                    if (update.PaymentIndex >= 0 && update.PaymentIndex < _currentPayments.Count)
                                    {
                                        UpdatePaymentState(update.PaymentIndex, update.State, update.Message, update.AuthCode);
                                    }
                                }
                            }
                        }
                    }
                }
                // Type 9 = Hata
                else if (type == 9)
                {
                    _logger?.Invoke($"⚠️ Cihaz hatası: {value}");
                }
            }
            catch (Exception ex)
            {
                _logger?.Invoke($"❌ Veri parse hatası: {ex.Message}");
            }
        }

        /// <summary>
        /// Satışı başlat
        /// </summary>
        public void BeginSale(List<SaleItem> items, List<SalePayment> payments, string note, BasketConverter.SaleAdjustInternal adjust)
        {
            _currentItems = new List<SaleItem>(items);
            _currentPayments = new List<SalePayment>(payments);
            _saleTotal = items.Sum(i => i.TotalPrice);
            _pendingPaymentResponse = null;
            _currentNote = note;
            _currentAdjust = adjust;

            _logger?.Invoke("\n=== SATIŞ BAŞLATILDI ===");
            _logger?.Invoke($"Ürün sayısı: {_currentItems.Count}");
            _logger?.Invoke($"Ödeme sayısı: {_currentPayments.Count}");
            _logger?.Invoke($"Toplam: {_saleTotal:F2} TL");
        }

        /// <summary>
        /// Ürün satırlarını POS'a gönder (fiş satırları oluştur)
        /// </summary>
        public async Task<SaleFlowResult> SendItemsToPosAsync()
        {
            try
            {
                if (!_posDeviceService.IsConnected)
                {
                    throw new Exception("POS cihazı bağlı değil!");
                }

                if (_currentItems.Count == 0)
                {
                    throw new Exception("Sepet boş!");
                }

                _logger?.Invoke("\n=== ÜRÜN SATIRLARI POS'A GÖNDERİLİYOR ===");

                // IntegrationHub Basket formatına çevir (SADECE ürünler, ödeme YOK)
                var basket = BasketConverter.ConvertItemsToBasket(_currentItems, _currentNote, _currentAdjust);
                string json = BasketConverter.ToJson(basket);
                _logger?.Invoke($"📦 Ürün JSON: {json}");

                // Yazar kasaya gönder
                int result = _posDeviceService.SendBasket(json);

                if (result == 1)
                {
                    _logger?.Invoke("✅ Ürün satırları POS'a gönderildi");
                    _logger?.Invoke("📄 Fiş satırları oluşturuldu");

                    // Kısa bir bekleme (POS'un işlemesi için)
                    await Task.Delay(500);

                    return new SaleFlowResult
                    {
                        Success = true,
                        Message = "Ürün satırları başarıyla gönderildi, fiş oluşturuldu"
                    };
                }
                else
                {
                    _logger?.Invoke("⚠️ Ürün satırları sıraya eklendi (cihaz bağlantısı yok)");
                    return new SaleFlowResult
                    {
                        Success = false,
                        Message = "Ürün satırları sıraya eklendi"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger?.Invoke($"❌ Ürün gönderme hatası: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Ödemeyi POS'a gönder (Nakit için de POS'a gönderilir - fiziksel tuş gerektirmez)
        /// </summary>
        public bool SendPaymentToPos(SalePayment payment, bool forceDirectPayment = false)
        {
            try
            {
                if (!_posDeviceService.IsConnected)
                {
                    throw new Exception("POS cihazı bağlı değil!");
                }

                int activeDeviceIndex = _posDeviceService.GetActiveDeviceIndex();
                if (!forceDirectPayment && activeDeviceIndex != 1)
                {
                    var basket = BasketConverter.ConvertItemsAndPaymentsToBasket(
                        _currentItems,
                        new List<SalePayment> { payment },
                        true,
                        _currentNote,
                        _currentAdjust);

                    string json = BasketConverter.ToJson(basket);
                    _logger?.Invoke($"📦 Ödeme Basket JSON: {json}");

                    int result = _posDeviceService.SendBasket(json);
                    if (result != 1)
                    {
                        throw new Exception("Ödeme basket'i sıraya eklendi veya gönderilemedi");
                    }

                    _logger?.Invoke("✅ Ödeme basket'i POS'a gönderildi");
                    return true;
                }

                var paymentType = payment.PaymentType;
                var amount = payment.Amount;

                _logger?.Invoke($"\n=== ÖDEME GÖNDERİLİYOR ===");
                _logger?.Invoke($"Tip: {PaymentHelper.GetPaymentTypeName(paymentType)}");
                _logger?.Invoke($"Tutar: {amount:F2} TL");

                // TL'yi kuruş cinsine çevir
                int amountInKurus = MoneyHelper.ToKurus(amount);

                // Nakit ödeme için özel format - PROGRAMATİK gönderim (fiziksel tuş gerektirmez)
                if (paymentType == PaymentType.Cash)
                {
                    _logger?.Invoke("💵 Nakit ödeme POS'a gönderiliyor (programatik, fiziksel tuş gerektirmez)...");
                    
                    var paymentItem = BasketConverter.CreatePaymentItem(paymentType, amountInKurus);

                    string json = JsonConvert.SerializeObject(paymentItem);
                    _logger?.Invoke($"📦 Nakit Ödeme JSON: {json}");
                    _logger?.Invoke($"   Tutar (kuruş): {amountInKurus} = {amount:F2} TL");
                    _logger?.Invoke($"   Type: 1 (Nakit - programatik gönderim)");

                    // Nakit ödemeyi POS'a gönder (sendPayment - fiziksel tuş gerektirmez)
                    _posDeviceService.SendPayment(json);
                    
                    // Nakit ödeme için anında onayla (POS'tan cevap beklenmez, nakit için genellikle anında başarılı)
                    payment.State = PaymentState.Approved;
                    _logger?.Invoke("✅ Nakit ödeme POS'a gönderildi ve onaylandı");
                    _logger?.Invoke("   (Fiziksel 'NAKİT' tuşuna basmaya gerek yok)");
                    return false;
                }

                // Kart/Yemek çeki ödemelerini POS'a gönder
                if (paymentType == PaymentType.CreditCard || paymentType == PaymentType.FoodCard)
                {
                    var paymentItem = BasketConverter.CreatePaymentItem(paymentType, amountInKurus);

                    string json = JsonConvert.SerializeObject(paymentItem);
                    _logger?.Invoke($"📦 Ödeme JSON: {json}");

                    // sendPayment hemen döner, cevap callback'ten gelecek
                    _posDeviceService.SendPayment(json);
                    _logger?.Invoke("⏳ Kart ödemesi POS'a gönderildi, onay bekleniyor...");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger?.Invoke($"❌ Ödeme gönderme hatası: {ex.Message}");
                throw;
            }
            return false;
        }

        public bool SendItemsAndPaymentsAsBasket(List<SalePayment> payments, bool markApproved)
        {
            try
            {
                if (!_posDeviceService.IsConnected)
                {
                    throw new Exception("POS cihazı bağlı değil!");
                }

                if (markApproved)
                {
                    foreach (var payment in payments)
                    {
                        payment.State = PaymentState.Approved;
                    }
                }

                var basket = BasketConverter.ConvertItemsAndPaymentsToBasket(
                    _currentItems,
                    payments,
                    true,
                    _currentNote,
                    _currentAdjust);

                string json = BasketConverter.ToJson(basket);
                _logger?.Invoke($"📦 Parçalı Ödeme Basket JSON: {json}");

                int result = _posDeviceService.SendBasket(json);
                if (result != 1)
                {
                    throw new Exception("Ödeme basket'i sıraya eklendi veya gönderilemedi");
                }

                _logger?.Invoke("✅ Parçalı ödeme basket'i POS'a gönderildi");
                return true;
            }
            catch (Exception ex)
            {
                _logger?.Invoke($"❌ Parçalı ödeme basket gönderme hatası: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Kart/Yemek kartı varsa onay bekle
        /// </summary>
        public async Task<SaleFlowResult> WaitCardApprovalIfNeededAsync(SalePayment payment)
        {
            if (payment.PaymentType != PaymentType.CreditCard && payment.PaymentType != PaymentType.FoodCard)
            {
                // Nakit için bekleme yok
                return new SaleFlowResult
                {
                    Success = true,
                    Message = "Nakit ödeme, onay gerekmiyor"
                };
            }

            _logger?.Invoke("\n⏳ Kart onayı bekleniyor...");

            // POS cevabını bekle (callback'ten gelecek)
            lock (_paymentResponseLock)
            {
                _pendingPaymentResponse = null;
            }

            var startTime = DateTime.UtcNow;
            var timeout = TimeSpan.FromSeconds(30);

            while (true)
            {
                lock (_paymentResponseLock)
                {
                    if (_pendingPaymentResponse != null)
                    {
                        var result = _pendingPaymentResponse;
                        _pendingPaymentResponse = null;

                        // Ödeme durumunu kontrol et
                        if (payment.State == PaymentState.Approved)
                        {
                            _logger?.Invoke("✅ Kart onaylandı");
                            if (!string.IsNullOrEmpty(payment.AuthCode))
                            {
                                _logger?.Invoke($"   Onay Kodu: {payment.AuthCode}");
                            }

                            return new SaleFlowResult
                            {
                                Success = true,
                                Message = "Kart onaylandı",
                                AuthCode = payment.AuthCode
                            };
                        }
                        else if (payment.State == PaymentState.Declined)
                        {
                            _logger?.Invoke($"❌ Kart reddedildi: {payment.Message ?? "Bilinmeyen hata"}");

                            return new SaleFlowResult
                            {
                                Success = false,
                                Message = payment.Message ?? "Kart reddedildi",
                                ErrorCode = "DECLINED"
                            };
                        }
                    }
                }

                if ((DateTime.UtcNow - startTime) > timeout)
                {
                    payment.State = PaymentState.Declined;
                    payment.Message = "POS cevabı alınamadı (timeout)";
                    _logger?.Invoke("❌ POS cevabı alınamadı (timeout)");

                    return new SaleFlowResult
                    {
                        Success = false,
                        Message = "POS cevabı alınamadı (timeout)",
                        ErrorCode = "TIMEOUT"
                    };
                }

                await Task.Delay(100);
            }
        }

        /// <summary>
        /// Parçalı ödeme için kart/yemek kartı onaylarını bekle
        /// </summary>
        public async Task<SaleFlowResult> WaitPaymentsApprovalIfNeededAsync(List<SalePayment> payments)
        {
            bool hasCardPayment = false;
            foreach (var payment in payments)
            {
                if (payment.PaymentType == PaymentType.CreditCard || payment.PaymentType == PaymentType.FoodCard)
                {
                    hasCardPayment = true;
                    break;
                }
            }

            if (!hasCardPayment)
            {
                return new SaleFlowResult
                {
                    Success = true,
                    Message = "Kart ödeme yok, onay gerekmiyor"
                };
            }

            _logger?.Invoke("\n⏳ Kart onayı bekleniyor (parçalı ödeme)...");

            lock (_paymentResponseLock)
            {
                _pendingPaymentResponse = null;
            }

            var startTime = DateTime.UtcNow;
            var timeout = TimeSpan.FromSeconds(60);

            while (true)
            {
                bool anyDeclined = false;
                bool allApproved = true;
                string firstAuthCode = null;
                PaymentResponseResult receiptResult = null;

                lock (_paymentResponseLock)
                {
                    if (_pendingPaymentResponse != null)
                    {
                        receiptResult = _pendingPaymentResponse;
                        _pendingPaymentResponse = null;
                    }
                }

                if (receiptResult != null)
                {
                    if (receiptResult.Success)
                    {
                        foreach (var payment in payments)
                        {
                            if (payment.PaymentType == PaymentType.CreditCard || payment.PaymentType == PaymentType.FoodCard)
                            {
                                payment.State = PaymentState.Approved;
                                if (string.IsNullOrEmpty(firstAuthCode))
                                {
                                    firstAuthCode = payment.AuthCode;
                                }
                            }
                        }

                        return new SaleFlowResult
                        {
                            Success = true,
                            Message = "Kart ödemesi onaylandı",
                            AuthCode = firstAuthCode
                        };
                    }

                    return new SaleFlowResult
                    {
                        Success = false,
                        Message = receiptResult.ErrorMessage ?? "Kart ödemesi reddedildi",
                        ErrorCode = receiptResult.ErrorCode ?? "DECLINED"
                    };
                }

                foreach (var payment in payments)
                {
                    if (payment.PaymentType != PaymentType.CreditCard && payment.PaymentType != PaymentType.FoodCard)
                    {
                        continue;
                    }

                    if (payment.State == PaymentState.Declined)
                    {
                        anyDeclined = true;
                        allApproved = false;
                        break;
                    }

                    if (payment.State != PaymentState.Approved)
                    {
                        allApproved = false;
                    }
                    else if (string.IsNullOrEmpty(firstAuthCode))
                    {
                        firstAuthCode = payment.AuthCode;
                    }
                }

                if (anyDeclined)
                {
                    return new SaleFlowResult
                    {
                        Success = false,
                        Message = "Kart ödemesi reddedildi",
                        ErrorCode = "DECLINED"
                    };
                }

                if (allApproved)
                {
                    return new SaleFlowResult
                    {
                        Success = true,
                        Message = "Kart ödemesi onaylandı",
                        AuthCode = firstAuthCode
                    };
                }

                if ((DateTime.UtcNow - startTime) > timeout)
                {
                    return new SaleFlowResult
                    {
                        Success = false,
                        Message = "POS cevabı alınamadı (timeout)",
                        ErrorCode = "TIMEOUT"
                    };
                }

                await Task.Delay(100);
            }
        }

        /// <summary>
        /// Hesabı/Fişi kapat
        /// </summary>
        public async Task<SaleFlowResult> CloseReceiptAsync()
        {
            try
            {
                if (!_posDeviceService.IsConnected)
                {
                    throw new Exception("POS cihazı bağlı değil!");
                }

                _logger?.Invoke("\n=== HESAP KAPATILIYOR ===");

                // Tüm ödemeleri içeren basket oluştur (ürünler + ödemeler)
                var basket = BasketConverter.ConvertItemsAndPaymentsToBasket(_currentItems, _currentPayments, false, _currentNote, _currentAdjust);
                string json = BasketConverter.ToJson(basket);
                _logger?.Invoke($"📦 Kapatma JSON: {json}");

                // Yazar kasaya gönder
                int result = _posDeviceService.SendBasket(json);

                if (result == 1)
                {
                    _logger?.Invoke("✅ Hesap kapatıldı, fiş kesildi");
                    _logger?.Invoke("   (Fiziksel tuş gerektirmez, programatik olarak kapatıldı)");

                    // Kısa bir bekleme (POS'un işlemesi için)
                    await Task.Delay(500);

                    return new SaleFlowResult
                    {
                        Success = true,
                        Message = "Hesap başarıyla kapatıldı"
                    };
                }
                else
                {
                    _logger?.Invoke("⚠️ Hesap kapatma sıraya eklendi");
                    return new SaleFlowResult
                    {
                        Success = false,
                        Message = "Hesap kapatma sıraya eklendi"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger?.Invoke($"❌ Hesap kapatma hatası: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Ödeme durumunu güncelle
        /// </summary>
        private void UpdatePaymentState(int paymentIndex, PaymentState state, string message, string authCode)
        {
            if (paymentIndex < 0 || paymentIndex >= _currentPayments.Count)
            {
                return;
            }

            var payment = _currentPayments[paymentIndex];
            payment.State = state;
            payment.Message = message;
            payment.AuthCode = authCode;
        }

        /// <summary>
        /// Ürünleri IntegrationHub Basket formatına çevir (SADECE ürünler)
        /// </summary>
        private SaleBasket ConvertItemsToBasket()
        {
            var basket = new SaleBasket
            {
                basketID = Guid.NewGuid().ToString(),
                documentType = 0,
                taxFreeAmount = 0,
                isVoid = false,
                createInvoice = false,
                isWayBill = false,
                items = new List<SaleItemInternal>(),
                paymentItems = new List<SalePaymentInternal>() // Boş - ödeme yok
            };

            // Ürünleri ekle
            foreach (var item in _currentItems)
            {
                int priceInKurus = MoneyHelper.ToKurus(item.UnitPrice);
                // Quantity IntegrationHub'da 1000 = 1 adet formatında
                int quantityInMinorUnits = item.Quantity * 1000;

                basket.items.Add(new SaleItemInternal
                {
                    barcode = "",
                    name = item.ProductName,
                    pluNo = item.PluNo ?? 0,
                    price = priceInKurus, // KURUŞ cinsinden
                    quantity = quantityInMinorUnits, // 1000 = 1 adet
                    sectionNo = item.SectionNo,
                    taxPercent = item.TaxPercent,
                    type = 0,
                    unit = "Adet",
                    vatID = 0,
                    limit = 0,
                    paymentType = 0
                });
            }

            return basket;
        }

        /// <summary>
        /// Ürünleri ve ödemeleri IntegrationHub Basket formatına çevir (kapatma için)
        /// </summary>
        private SaleBasket ConvertItemsAndPaymentsToBasket()
        {
            var basket = ConvertItemsToBasket();

            // Sadece onaylanmış ödemeleri ekle
            foreach (var payment in _currentPayments.Where(p => p.State == PaymentState.Approved))
            {
                int amountInKurus = MoneyHelper.ToKurus(payment.Amount);

                string paymentDescription = PaymentHelper.GetPaymentDescription(payment.PaymentType);
                int paymentType = PaymentHelper.GetPaymentTypeValue(payment.PaymentType);

                basket.paymentItems.Add(new SalePaymentInternal
                {
                    description = paymentDescription,
                    amount = amountInKurus,
                    type = paymentType
                });
            }

            return basket;
        }


        // Internal classes for IntegrationHub compatibility
        private class SaleBasket
        {
            public string basketID { get; set; } = string.Empty;
            public int documentType { get; set; }
            public int taxFreeAmount { get; set; }
            public bool isVoid { get; set; }
            public bool createInvoice { get; set; }
            public bool isWayBill { get; set; }
            public List<SaleItemInternal> items { get; set; } = new List<SaleItemInternal>();
            public List<SalePaymentInternal> paymentItems { get; set; } = new List<SalePaymentInternal>();
        }

        private class SaleItemInternal
        {
            public string barcode { get; set; } = string.Empty;
            public string name { get; set; } = string.Empty;
            public int pluNo { get; set; }
            public int price { get; set; }
            public int quantity { get; set; }
            public int sectionNo { get; set; }
            public int taxPercent { get; set; }
            public int type { get; set; }
            public string unit { get; set; } = string.Empty;
            public int vatID { get; set; }
            public int limit { get; set; }
            public int paymentType { get; set; }
        }

        private class SalePaymentInternal
        {
            public string description { get; set; } = string.Empty;
            public int amount { get; set; }
            public int type { get; set; }
        }
    }

    /// <summary>
    /// Satış akış sonucu
    /// </summary>
    public class SaleFlowResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string ErrorCode { get; set; }
        public string AuthCode { get; set; }
    }
}


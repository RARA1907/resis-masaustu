using System;
using System.Collections.Generic;
using System.Linq;
using Bukka.PosIntegration.Models;
using Bukka.PosIntegration.Helpers;
using Newtonsoft.Json;

namespace Bukka.PosIntegration.Services
{
    /// <summary>
    /// POS ödeme cevabı işleyici
    /// </summary>
    public class PaymentResponseHandler
    {
        private readonly Action<string> _logger;

        public PaymentResponseHandler(Action<string> logger = null)
        {
            _logger = logger;
        }

        /// <summary>
        /// POS'tan gelen ReceiptInfo JSON'unu parse et ve ödeme durumlarını belirle
        /// </summary>
        public PaymentResponseResult ParseReceiptInfo(string json, List<SalePayment> payments)
        {
            try
            {
                var receiptInfo = JsonConvert.DeserializeObject<InternalReceiptInfo>(json);
                if (receiptInfo == null)
                {
                    return new PaymentResponseResult
                    {
                        Success = false,
                        ErrorMessage = "ReceiptInfo parse edilemedi"
                    };
                }

                bool hasItems = receiptInfo.paymentItems != null && receiptInfo.paymentItems.Count > 0;
                bool statusSuccess = receiptInfo.status == 0;

                var result = new PaymentResponseResult
                {
                    Success = statusSuccess,
                    ReceiptNo = receiptInfo.receiptNo.ToString(),
                    RawDeviceResponse = json
                };

                if (receiptInfo.paymentItems != null && receiptInfo.paymentItems.Count > 0)
                {
                    var paymentDetails = new List<PaymentDetail>();
                    var paymentUpdates = new List<PaymentStateUpdate>();

                    // POS'tan gelen ödemeleri mevcut ödemelerle eşleştir
                    foreach (var paymentItem in receiptInfo.paymentItems)
                    {
                        var paymentType = PaymentHelper.GetPaymentTypeFromDeviceValue(paymentItem.type);
                        // Kuruşu TL'ye çevir (100'e böl)
                        var amount = MoneyHelper.FromKurus((int)paymentItem.amount);
                        var isSuccess = paymentItem.status == 0 || paymentItem.TxnNo > 0; // 0 veya TxnNo varsa başarılı

                        // Pending ödemelerden eşleşeni bul
                        var matchingPayment = payments
                            .Where(p => p.State == PaymentState.Pending)
                            .FirstOrDefault(p => p.PaymentType == paymentType && Math.Abs(p.Amount - amount) < 0.01m);

                        if (matchingPayment == null)
                        {
                            // Tutar eşleşmediyse aynı tipte ilk pending'i al
                            matchingPayment = payments
                                .Where(p => p.State == PaymentState.Pending && p.PaymentType == paymentType)
                                .FirstOrDefault();
                        }

                        var state = isSuccess ? PaymentState.Approved : PaymentState.Declined;
                        var message = isSuccess 
                            ? $"{GetPaymentTypeName(paymentType)} ile ödeme başarılı" 
                            : $"{GetPaymentTypeName(paymentType)} ile ödeme reddedildi";

                        paymentDetails.Add(new PaymentDetail
                        {
                            PaymentType = paymentType,
                            Amount = amount,
                            Status = isSuccess,
                            Message = message,
                            AuthCode = paymentItem.TxnNo > 0 ? paymentItem.TxnNo.ToString() : null
                        });

                        // Eşleşen ödeme varsa durumunu güncelle
                        if (matchingPayment != null)
                        {
                            var paymentIndex = payments.IndexOf(matchingPayment);
                            paymentUpdates.Add(new PaymentStateUpdate
                            {
                                PaymentIndex = paymentIndex,
                                State = state,
                                Message = message,
                                AuthCode = paymentItem.TxnNo > 0 ? paymentItem.TxnNo.ToString() : null
                            });
                        }
                    }

                    result.PaymentDetails = paymentDetails;
                    result.PaymentUpdates = paymentUpdates;

                    // Toplam tutarı hesapla (sadece onaylanmış ödemeler)
                    var approvedTotal = paymentDetails
                        .Where(p => p.Status)
                        .Sum(p => p.Amount);
                    result.TotalAmount = approvedTotal;
                }
                else
                {
                    // Ödeme detayı yoksa, receipt status'a göre kartları onayla/ret et
                    if (statusSuccess)
                    {
                        var paymentUpdates = new List<PaymentStateUpdate>();
                        for (int i = 0; i < payments.Count; i++)
                        {
                            var p = payments[i];
                            if (p.PaymentType == PaymentType.CreditCard || p.PaymentType == PaymentType.FoodCard)
                            {
                                paymentUpdates.Add(new PaymentStateUpdate
                                {
                                    PaymentIndex = i,
                                    State = PaymentState.Approved,
                                    Message = "Kart ödemesi onaylandı",
                                    AuthCode = string.Empty
                                });
                            }
                        }

                        result.PaymentUpdates = paymentUpdates;
                }
                else
                {
                    result.ErrorMessage = "Ödeme detayı bulunamadı";
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger?.Invoke($"❌ ReceiptInfo parse hatası: {ex.Message}");
                return new PaymentResponseResult
                {
                    Success = false,
                    RawDeviceResponse = json,
                    ErrorMessage = $"Parse hatası: {ex.Message}"
                };
            }
        }

        private string GetPaymentTypeName(PaymentType paymentType)
        {
            switch (paymentType)
            {
                case PaymentType.Cash:
                    return "Nakit";
                case PaymentType.CreditCard:
                    return "Kredi Kartı";
                case PaymentType.FoodCard:
                    return "Yemek Kartı";
                default:
                    return "Bilinmeyen";
            }
        }
    }

    /// <summary>
    /// Ödeme cevabı sonucu
    /// </summary>
    public class PaymentResponseResult
    {
        public bool Success { get; set; }
        public decimal TotalAmount { get; set; }
        public string ReceiptNo { get; set; }
        public List<PaymentDetail> PaymentDetails { get; set; }
        public List<PaymentStateUpdate> PaymentUpdates { get; set; }
        public string RawDeviceResponse { get; set; }
        public string ErrorMessage { get; set; }
        public string ErrorCode { get; set; }
    }

    /// <summary>
    /// Ödeme durumu güncelleme bilgisi
    /// </summary>
    public class PaymentStateUpdate
    {
        public int PaymentIndex { get; set; }
        public PaymentState State { get; set; }
        public string Message { get; set; }
        public string AuthCode { get; set; }
    }

    /// <summary>
    /// IntegrationHub ReceiptInfo formatı
    /// </summary>
    public class InternalReceiptInfo
    {
        public string basketID { get; set; } = string.Empty;
        public int documentType { get; set; }
        public string InstanceIdentifier { get; set; } = string.Empty;
        public string invoiceID { get; set; } = string.Empty;
        public string message { get; set; } = string.Empty;
        public int paymentCount { get; set; }
        public List<InternalPaymentItemReceipt> paymentItems { get; set; } = new List<InternalPaymentItemReceipt>();
        public int receiptNo { get; set; }
        public string UUID { get; set; } = string.Empty;
        public int zNo { get; set; }
        public int status { get; set; }
    }

    public class InternalPaymentItemReceipt
    {
        public decimal amount { get; set; }
        public int BatchNo { get; set; }
        public int currencyId { get; set; }
        public string description { get; set; } = string.Empty;
        public int operatorId { get; set; }
        public int status { get; set; } // 0 = başarılı, diğer = hata/ret
        public int TxnNo { get; set; }
        public int type { get; set; }
    }
}


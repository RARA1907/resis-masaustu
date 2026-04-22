using System;
using System.Collections.Generic;
using System.Linq;
using Bukka.PosIntegration.Models;
using Bukka.PosIntegration.Services;
using Newtonsoft.Json;

namespace Bukka.PosIntegration.Helpers
{
    /// <summary>
    /// IntegrationHub Basket formatına dönüştürme yardımcı sınıfı
    /// </summary>
    public static class BasketConverter
    {
        /// <summary>
        /// Fiş iptal için boş sepet oluştur
        /// </summary>
        public static SaleBasket CreateVoidBasket()
        {
            return new SaleBasket
            {
                basketID = Guid.NewGuid().ToString(),
                documentType = 0,
                taxFreeAmount = 0,
                isVoid = true,
                createInvoice = false,
                isWayBill = false,
                items = new List<SaleItemInternal>(),
                paymentItems = new List<SalePaymentInternal>()
            };
        }
        /// <summary>
        /// Ürünleri IntegrationHub Basket formatına çevir (SADECE ürünler, ödeme yok)
        /// </summary>
        public static SaleBasket ConvertItemsToBasket(List<SaleItem> items, string note = null, SaleAdjustInternal adjust = null)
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

            if (!string.IsNullOrEmpty(note))
            {
                basket.note = note;
            }
            if (adjust != null)
            {
                basket.adjust = adjust;
            }

            // Ürünleri ekle
            foreach (var item in items)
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
        public static SaleBasket ConvertItemsAndPaymentsToBasket(List<SaleItem> items, List<SalePayment> payments)
        {
            return ConvertItemsAndPaymentsToBasket(items, payments, false, null);
        }

        /// <summary>
        /// Ürünleri ve ödemeleri IntegrationHub Basket formatına çevir
        /// </summary>
        public static SaleBasket ConvertItemsAndPaymentsToBasket(List<SaleItem> items, List<SalePayment> payments, bool includePendingPayments)
        {
            return ConvertItemsAndPaymentsToBasket(items, payments, includePendingPayments, null);
        }

        /// <summary>
        /// Ürünleri ve ödemeleri IntegrationHub Basket formatına çevir
        /// </summary>
        public static SaleBasket ConvertItemsAndPaymentsToBasket(List<SaleItem> items, List<SalePayment> payments, bool includePendingPayments, string note)
        {
            var basket = ConvertItemsToBasket(items, note);

            IEnumerable<SalePayment> paymentList = payments;
            if (!includePendingPayments)
            {
                paymentList = payments.Where(p => p.State == PaymentState.Approved);
            }

            foreach (var payment in paymentList)
            {
                int amountInKurus = MoneyHelper.ToKurus(payment.Amount);

                basket.paymentItems.Add(new SalePaymentInternal
                {
                    description = PaymentHelper.GetPaymentDescription(payment.PaymentType),
                    amount = amountInKurus,
                    type = PaymentHelper.GetPaymentTypeValue(payment.PaymentType)
                });
            }

            return basket;
        }

        public static SaleBasket ConvertItemsAndPaymentsToBasket(List<SaleItem> items, List<SalePayment> payments, bool includePendingPayments, string note, SaleAdjustInternal adjust)
        {
            var basket = ConvertItemsToBasket(items, note, adjust);

            IEnumerable<SalePayment> paymentList = payments;
            if (!includePendingPayments)
            {
                paymentList = payments.Where(p => p.State == PaymentState.Approved);
            }

            foreach (var payment in paymentList)
            {
                int amountInKurus = MoneyHelper.ToKurus(payment.Amount);

                basket.paymentItems.Add(new SalePaymentInternal
                {
                    description = PaymentHelper.GetPaymentDescription(payment.PaymentType),
                    amount = amountInKurus,
                    type = PaymentHelper.GetPaymentTypeValue(payment.PaymentType)
                });
            }

            return basket;
        }

        /// <summary>
        /// Basket'i JSON'a çevir
        /// </summary>
        public static string ToJson(SaleBasket basket)
        {
            return JsonConvert.SerializeObject(basket, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });
        }

        /// <summary>
        /// Ödeme item'ı oluştur (sendPayment için)
        /// </summary>
        public static SalePaymentInternal CreatePaymentItem(PaymentType paymentType, int amountInKurus)
        {
            return new SalePaymentInternal
            {
                description = PaymentHelper.GetPaymentDescription(paymentType),
                amount = amountInKurus,
                type = PaymentHelper.GetPaymentTypeValue(paymentType)
            };
        }

        /// <summary>
        /// İndirim/Arttırım bilgisi (nested class)
        /// </summary>
        public class SaleAdjustInternal
        {
            public string description { get; set; } = string.Empty;
            public int discountOrSurcharge { get; set; } // 0 = indirim, 1 = arttırım
            public int type { get; set; } // 0 = tutar, 1 = yüzde
            public int value { get; set; } // kuruş veya yüzde
        }
    }

    // Internal classes for IntegrationHub compatibility (shared across services)
    public class SaleBasket
    {
        public string basketID { get; set; } = string.Empty;
        public int documentType { get; set; }
        public int taxFreeAmount { get; set; }
        public bool isVoid { get; set; }
        public bool createInvoice { get; set; }
        public bool isWayBill { get; set; }
        public string note { get; set; }
        public BasketConverter.SaleAdjustInternal adjust { get; set; }
        public List<SaleItemInternal> items { get; set; } = new List<SaleItemInternal>();
        public List<SalePaymentInternal> paymentItems { get; set; } = new List<SalePaymentInternal>();
    }

    public class SaleItemInternal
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

    public class SalePaymentInternal
    {
        public string description { get; set; } = string.Empty;
        public int amount { get; set; }
        public int type { get; set; }
    }
}


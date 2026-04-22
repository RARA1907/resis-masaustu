using System;
using System.Collections.Generic;
using System.Linq;

namespace Bukka.PosIntegration.Internal
{
    /// <summary>
    /// Internal basket model for device communication
    /// TokenX protokolüne uygun format
    /// </summary>
    internal class InternalBasket
    {
        public string basketID { get; set; } = Guid.NewGuid().ToString();
        public bool createInvoice { get; set; }
        public int documentType { get; set; }
        public int taxFreeAmount { get; set; }
        public bool isVoid { get; set; }
        public List<InternalItem> items { get; set; } = new List<InternalItem>();
        public InternalCustomerInfo customerInfo { get; set; }
        public List<InternalPaymentItem> paymentItems { get; set; } = new List<InternalPaymentItem>();
        public InternalAdjust adjust { get; set; }
        public string note { get; set; }

        public int CalculatePrice()
        {
            int basketTotal = items.Sum(item => item.price);
            
            if (adjust == null)
                return basketTotal;

            if (adjust.discountOrSurcharge == 0) // discount
            {
                if (adjust.type == 0) // fixed amount
                    return basketTotal - adjust.value;
                else // percentage
                    return (basketTotal * (100 - adjust.value / 100)) / 100;
            }
            else // surcharge
            {
                if (adjust.type == 0) // fixed amount
                    return basketTotal + adjust.value;
                else // percentage
                    return (basketTotal * (100 + adjust.value / 100)) / 100;
            }
        }
    }

    internal class InternalItem
    {
        public string barcode { get; set; } = string.Empty;
        public string name { get; set; } = string.Empty;
        public int pluNo { get; set; }
        public int price { get; set; } // Price in minor units (kuruş)
        public int sectionNo { get; set; }
        public int taxPercent { get; set; }
        public int type { get; set; }
        public string unit { get; set; } = "Adet";
        public int vatID { get; set; }
        public int limit { get; set; }
        public int quantity { get; set; } = 1000; // Quantity in minor units (1 = 1000)
        public int paymentType { get; set; }
    }

    internal class InternalCustomerInfo
    {
        public string name { get; set; }
        public string taxID { get; set; }
        public string email { get; set; }
        public string telephone { get; set; }
        public string buildingName { get; set; }
        public string buildingNumber { get; set; }
        public string cityName { get; set; }
        public string street { get; set; }
        public string postalZone { get; set; }
    }

    internal class InternalPaymentItem
    {
        public string description { get; set; } = "NAKIT";
        public int amount { get; set; } // Amount in minor units
        public int type { get; set; }
    }

    internal class InternalAdjust
    {
        public string description { get; set; } = string.Empty;
        public int discountOrSurcharge { get; set; } // 0 = discount, 1 = surcharge
        public int type { get; set; } // 0 = fixed, 1 = percentage
        public int value { get; set; } // Value in minor units or percentage
    }
}




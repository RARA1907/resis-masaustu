using Bukka.PosIntegration.Models;

namespace Bukka.PosIntegration.Helpers
{
    /// <summary>
    /// Ödeme tipi yardımcı metodları
    /// </summary>
    public static class PaymentHelper
    {
        /// <summary>
        /// Ödeme tipi adını al
        /// </summary>
        public static string GetPaymentTypeName(PaymentType paymentType)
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
                    return "Diğer";
            }
        }

        /// <summary>
        /// Ödeme tipi IntegrationHub type değerini al
        /// </summary>
        public static int GetPaymentTypeValue(PaymentType paymentType)
        {
            switch (paymentType)
            {
                case PaymentType.Cash:
                    return 1; // Log'larda type:1 görünüyor
                case PaymentType.CreditCard:
                    return 3;
                case PaymentType.FoodCard:
                    return 7;
                default:
                    return 0;
            }
        }

        /// <summary>
        /// Cihazdan gelen ödeme tipi değerini PaymentType'a çevir
        /// </summary>
        public static PaymentType GetPaymentTypeFromDeviceValue(int deviceType)
        {
            switch (deviceType)
            {
                case 1:
                    return PaymentType.Cash;
                case 3:
                    return PaymentType.CreditCard;
                case 7:
                    return PaymentType.FoodCard;
                default:
                    return PaymentType.Cash;
            }
        }

        /// <summary>
        /// Ödeme tipi IntegrationHub description değerini al
        /// </summary>
        public static string GetPaymentDescription(PaymentType paymentType)
        {
            switch (paymentType)
            {
                case PaymentType.Cash:
                    return "Nakit";
                default:
                    return GetPaymentTypeName(paymentType);
            }
        }
    }
}


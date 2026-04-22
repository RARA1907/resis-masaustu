using System;

namespace Bukka.PosIntegration.Helpers
{
    /// <summary>
    /// Para birimi yardımcı sınıfı
    /// </summary>
    public static class MoneyHelper
    {
        /// <summary>
        /// TL'yi kuruş cinsine çevir
        /// </summary>
        /// <param name="amount">TL cinsinden tutar</param>
        /// <returns>Kuruş cinsinden tutar</returns>
        public static int ToKurus(decimal amount)
        {
            // Yuvarlama hatası olmaması için Math.Round kullan
            return (int)Math.Round(amount * 100, 0, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// Kuruşu TL'ye çevir
        /// </summary>
        /// <param name="kurus">Kuruş cinsinden tutar</param>
        /// <returns>TL cinsinden tutar</returns>
        public static decimal FromKurus(int kurus)
        {
            return kurus / 100m;
        }
    }
}


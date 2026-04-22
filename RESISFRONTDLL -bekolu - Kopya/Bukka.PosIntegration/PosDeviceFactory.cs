using Bukka.PosIntegration.Interfaces;
using Bukka.PosIntegration.Models;
using Bukka.PosIntegration.Implementations;
using Microsoft.Extensions.Logging;
using System;

namespace Bukka.PosIntegration
{
    /// <summary>
    /// POS cihaz factory sınıfı
    /// Bağlantı tipine göre uygun implementasyonu döndürür
    /// </summary>
    public static class PosDeviceFactory
    {
        /// <summary>
        /// Bağlantı seçeneklerine göre uygun POS cihaz instance'ı oluşturur
        /// </summary>
        /// <param name="options">Bağlantı seçenekleri</param>
        /// <param name="logger">Logger (opsiyonel)</param>
        /// <returns>IPosDevice instance</returns>
        public static IPosDevice Create(ConnectOptions options, ILogger logger = null)
        {
            switch (options.ConnectionType)
            {
                case ConnectionType.Wired:
                    return new WiredPosDevice(logger, options.UseSimulator);
                case ConnectionType.Wireless:
                    return new WirelessPosDevice(
                    options.ApiEndpoint,
                    options.ApiKey,
                    logger
                    );
                default:
                    throw new ArgumentException($"Bilinmeyen bağlantı tipi: {options.ConnectionType}");
            }
        }

        /// <summary>
        /// Kablolu cihaz oluşturur (simulator ile)
        /// </summary>
        public static IPosDevice CreateWired(ILogger logger = null, bool useSimulator = true)
        {
            return new WiredPosDevice(logger, useSimulator);
        }

        /// <summary>
        /// Kablosuz cihaz oluşturur
        /// </summary>
        public static IPosDevice CreateWireless(string apiEndpoint, string apiKey = null, ILogger logger = null)
        {
            return new WirelessPosDevice(apiEndpoint, apiKey, logger);
        }
    }
}


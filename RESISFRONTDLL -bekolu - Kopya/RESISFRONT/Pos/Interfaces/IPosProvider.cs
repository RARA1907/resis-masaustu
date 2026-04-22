using System.Threading.Tasks;
using RESISFRONT.Models.Pos.Common;

namespace RESISFRONT.Pos.Interfaces
{
    /// <summary>
    /// POS Provider interface - Tüm POS entegrasyonları bu interface'i implement eder
    /// </summary>
    public interface IPosProvider
    {
        /// <summary>
        /// Provider adı (Hugin, Pavo, Beko vb.)
        /// </summary>
        string ProviderName { get; }

        /// <summary>
        /// Konfigürasyonu set eder
        /// </summary>
        void SetConfiguration(PosConfiguration config);

        /// <summary>
        /// Sipariş gönderir
        /// </summary>
        Task<PosOrderResponse> SendOrderAsync(PosOrderRequest request);

        /// <summary>
        /// Cihaz bilgilerini alır (fiscal info)
        /// </summary>
        Task<object> GetFiscalInfoAsync();

        /// <summary>
        /// Bağlantıyı test eder
        /// </summary>
        Task<bool> TestConnectionAsync();

        /// <summary>
        /// Siparişi iptal eder
        /// </summary>
        Task<PosOrderResponse> CancelOrderAsync(string orderCode);

        /// <summary>
        /// Günlük raporu alır (Z raporu)
        /// </summary>
        Task<PosOrderResponse> GetDailyReportAsync();
    }
}


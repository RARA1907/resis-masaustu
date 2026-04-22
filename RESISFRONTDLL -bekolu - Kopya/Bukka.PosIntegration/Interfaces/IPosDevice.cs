using Bukka.PosIntegration.Models;
using System.Threading;
using System.Threading.Tasks;

namespace Bukka.PosIntegration.Interfaces
{
    /// <summary>
    /// POS cihazı ile iletişim interface'i
    /// Ana program bu interface üzerinden DLL'yi kullanacak
    /// </summary>
    public interface IPosDevice
    {
        /// <summary>
        /// Cihaza bağlan
        /// </summary>
        /// <param name="options">Bağlantı seçenekleri</param>
        /// <param name="ct">İptal token'ı</param>
        /// <returns>Bağlantı sonucu</returns>
        Task<ConnectResult> ConnectAsync(ConnectOptions options, CancellationToken ct);

        /// <summary>
        /// Ödeme gönder
        /// </summary>
        /// <param name="request">Ödeme isteği</param>
        /// <param name="ct">İptal token'ı</param>
        /// <returns>Ödeme sonucu</returns>
        Task<PaymentResponse> SendPaymentAsync(PaymentRequest request, CancellationToken ct);

        /// <summary>
        /// Ürün gönder (sepete ekle)
        /// </summary>
        /// <param name="request">Ürün isteği</param>
        /// <param name="ct">İptal token'ı</param>
        /// <returns>Ürün gönderme sonucu</returns>
        Task<ProductResponse> SendProductAsync(ProductRequest request, CancellationToken ct);

        /// <summary>
        /// PLU tanımla
        /// </summary>
        /// <param name="request">PLU isteği</param>
        /// <param name="ct">İptal token'ı</param>
        /// <returns>PLU tanımlama sonucu</returns>
        Task<PluResponse> DefinePluAsync(PluRequest request, CancellationToken ct);

        /// <summary>
        /// Grup tanımla
        /// </summary>
        /// <param name="request">Grup isteği</param>
        /// <param name="ct">İptal token'ı</param>
        /// <returns>Grup tanımlama sonucu</returns>
        Task<GroupResponse> DefineGroupAsync(GroupRequest request, CancellationToken ct);

        /// <summary>
        /// Cihazdan bağlantıyı kes
        /// </summary>
        /// <param name="ct">İptal token'ı</param>
        /// <returns></returns>
        Task DisconnectAsync(CancellationToken ct);
    }
}




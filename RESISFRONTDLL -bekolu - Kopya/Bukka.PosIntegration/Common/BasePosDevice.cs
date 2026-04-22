using Bukka.PosIntegration.Interfaces;
using Bukka.PosIntegration.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Bukka.PosIntegration.Common
{
    /// <summary>
    /// Base POS device implementation
    /// Ortak işlevler burada tanımlanır
    /// </summary>
    public abstract class BasePosDevice : IPosDevice
    {
        protected readonly ILogger Logger;
        protected bool IsConnected { get; set; }
        protected ConnectOptions CurrentOptions { get; set; }

        protected BasePosDevice(ILogger logger = null)
        {
            Logger = logger;
        }

        public abstract Task<ConnectResult> ConnectAsync(ConnectOptions options, CancellationToken ct);
        public abstract Task<PaymentResponse> SendPaymentAsync(PaymentRequest request, CancellationToken ct);
        public abstract Task<ProductResponse> SendProductAsync(ProductRequest request, CancellationToken ct);
        public abstract Task<PluResponse> DefinePluAsync(PluRequest request, CancellationToken ct);
        public abstract Task<GroupResponse> DefineGroupAsync(GroupRequest request, CancellationToken ct);
        public abstract Task DisconnectAsync(CancellationToken ct);

        /// <summary>
        /// Bağlantı kontrolü yap
        /// </summary>
        protected void EnsureConnected()
        {
            if (!IsConnected)
            {
                throw new InvalidOperationException("Cihaz bağlı değil. Önce ConnectAsync() çağrılmalı.");
            }
        }

        /// <summary>
        /// Timeout kontrolü ile task çalıştır
        /// </summary>
        protected async Task<T> ExecuteWithTimeoutAsync<T>(Func<Task<T>> operation, int timeoutSeconds, CancellationToken ct)
        {
            using (var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct))
            {
                timeoutCts.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));

                try
                {
                    return await operation().ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested && !ct.IsCancellationRequested)
                {
                    Logger?.LogWarning("İşlem zaman aşımına uğradı ({TimeoutSeconds} saniye)", timeoutSeconds);
                    throw new TimeoutException($"İşlem {timeoutSeconds} saniye içinde tamamlanamadı.");
                }
            }
        }

        /// <summary>
        /// Hata response'u oluştur
        /// </summary>
        protected T CreateErrorResponse<T>(string errorCode, string errorMessage) where T : BaseResponse, new()
        {
            Logger?.LogError("Hata: {ErrorCode} - {ErrorMessage}", errorCode, errorMessage);
            return new T
            {
                Success = false,
                ErrorCode = errorCode,
                ErrorMessage = errorMessage
            };
        }

        /// <summary>
        /// Başarılı response oluştur
        /// </summary>
        protected T CreateSuccessResponse<T>(string rawResponse = null) where T : BaseResponse, new()
        {
            return new T
            {
                Success = true,
                RawResponse = rawResponse
            };
        }

    }
}




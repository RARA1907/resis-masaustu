using System;
using System.Threading.Tasks;
using RESISFRONT.Models.Pos.Common;
using RESISFRONT.Pos.Interfaces;

namespace RESISFRONT.Pos.Base
{
    /// <summary>
    /// Base POS Provider - Tüm POS provider'ları bu sınıftan türer
    /// </summary>
    public abstract class BasePosProvider : IPosProvider
    {
        protected PosConfiguration _config;
        protected bool _isInitialized = false;

        public abstract string ProviderName { get; }

        public virtual void SetConfiguration(PosConfiguration config)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            _config = config;
            _isInitialized = true;
        }

        public abstract Task<PosOrderResponse> SendOrderAsync(PosOrderRequest request);

        public virtual Task<object> GetFiscalInfoAsync()
        {
            return Task.FromResult<object>(null);
        }

        public virtual Task<bool> TestConnectionAsync()
        {
            return Task.FromResult(false);
        }

        public virtual Task<PosOrderResponse> CancelOrderAsync(string orderCode)
        {
            var response = new PosOrderResponse
            {
                IsSuccess = false,
                Message = "Cancel order not implemented for this provider"
            };
            return Task.FromResult(response);
        }

        public virtual Task<PosOrderResponse> GetDailyReportAsync()
        {
            var response = new PosOrderResponse
            {
                IsSuccess = false,
                Message = "Daily report not implemented for this provider"
            };
            return Task.FromResult(response);
        }

        protected void ValidateConfiguration()
        {
            if (!_isInitialized || _config == null)
                throw new InvalidOperationException($"Configuration not set for {ProviderName} provider");
        }

        protected void ValidateRequest(PosOrderRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (string.IsNullOrEmpty(request.OrderCode))
                throw new ArgumentException("OrderCode cannot be null or empty", nameof(request));

            if (request.Items == null || request.Items.Count == 0)
                throw new ArgumentException("Order must have at least one item", nameof(request));

            if (request.Payments == null || request.Payments.Count == 0)
                throw new ArgumentException("Order must have at least one payment", nameof(request));
        }
    }
}


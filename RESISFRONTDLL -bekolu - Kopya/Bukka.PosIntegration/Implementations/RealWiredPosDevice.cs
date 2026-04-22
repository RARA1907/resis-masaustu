using Bukka.PosIntegration.Common;
using Bukka.PosIntegration.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Bukka.PosIntegration.Implementations
{
    /// <summary>
    /// Gerçek Beko yazar kasa ile kablolu bağlantı
    /// IntegrationHub.dll kullanır
    /// </summary>
    public class RealWiredPosDevice : BasePosDevice
    {
        private object _posCommunication;
        private bool _isDeviceConnected = false;
        private string _deviceId;
        private readonly ManualResetEventSlim _connectionEvent = new ManualResetEventSlim(false);
        private const int CONNECTION_TIMEOUT_MS = 15000; // 15 saniye

        public RealWiredPosDevice(ILogger logger = null) : base(logger)
        {
        }

        public override async Task<ConnectResult> ConnectAsync(ConnectOptions options, CancellationToken ct)
        {
            CurrentOptions = options;

            try
            {
                Logger?.LogInformation("Gerçek Beko yazar kasaya bağlanılıyor...");
                Console.WriteLine("IntegrationHub.dll yükleniyor...");

                // IntegrationHub.POSCommunication instance'ını al
                await Task.Run(() =>
                {
                    try
                    {
                        // IntegrationHub DLL'sinden direkt kullanım
                        // Örnek kod: IntegrationHub.POSCommunication.getInstance("APP_NAME")
                        // DLL path'i - önce çalışma dizininde ara, sonra assembly dizininde
                        string dllPath = "IntegrationHub.dll";
                        if (!System.IO.File.Exists(dllPath))
                        {
                            // Assembly dizininde ara
                            string assemblyDir = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) ?? "";
                            dllPath = System.IO.Path.Combine(assemblyDir, "IntegrationHub.dll");
                        }
                        
                        if (!System.IO.File.Exists(dllPath))
                        {
                            throw new InvalidOperationException($"IntegrationHub.dll dosyası bulunamadı. Lütfen DLL dosyasının çalışma dizininde veya assembly dizininde olduğundan emin olun.");
                        }
                        
                        var assembly = System.Reflection.Assembly.LoadFrom(dllPath);
                        var posCommunicationType = assembly.GetType("IntegrationHub.POSCommunication");
                        
                        if (posCommunicationType == null)
                        {
                            throw new InvalidOperationException("IntegrationHub.POSCommunication tipi bulunamadı. IntegrationHub.dll dosyasının doğru yüklendiğinden emin olun.");
                        }

                        var getInstanceMethod = posCommunicationType.GetMethod("getInstance", 
                            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                        if (getInstanceMethod == null)
                        {
                            throw new InvalidOperationException("getInstance metodu bulunamadı.");
                        }

                        _posCommunication = getInstanceMethod.Invoke(null, new object[] { "BUKKA POS INTEGRATION" });
                        
                        if (_posCommunication == null)
                        {
                            throw new InvalidOperationException("IntegrationHub.POSCommunication instance'ı oluşturulamadı.");
                        }

                        Logger?.LogInformation("IntegrationHub instance'ı oluşturuldu");
                        Console.WriteLine("✅ IntegrationHub instance'ı oluşturuldu");

                        // Callback'leri ayarla - dynamic kullanarak
                        dynamic posComm = _posCommunication;
                        Action<bool, string> deviceStateCallback = OnDeviceStateChanged;
                        posComm.setDeviceStateCallback(deviceStateCallback);

                        Logger?.LogInformation("Callback'ler ayarlandı, cihaz bağlantısı bekleniyor...");
                        Console.WriteLine("Callback'ler ayarlandı, cihaz bağlantısı bekleniyor...");
                        Console.WriteLine("(Lütfen cihazın bağlı ve açık olduğundan emin olun)");

                        // Bağlantı callback'ini bekle (max 15 saniye)
                        _connectionEvent.Reset();
                        var waitResult = _connectionEvent.Wait(CONNECTION_TIMEOUT_MS);
                        
                        if (!waitResult)
                        {
                            throw new TimeoutException($"Cihaz bağlantısı {CONNECTION_TIMEOUT_MS / 1000} saniye içinde gerçekleşmedi. Lütfen cihazın bağlı ve açık olduğundan emin olun.");
                        }

                        if (!_isDeviceConnected)
                        {
                            throw new InvalidOperationException("Cihaz bağlantısı kurulamadı. Cihaz bağlı değil veya kapalı olabilir.");
                        }

                        Logger?.LogInformation("Cihaz bağlantısı başarılı! Device ID: {DeviceId}", _deviceId);
                        Console.WriteLine($"✅ Cihaz bağlantısı başarılı! Device ID: {_deviceId}");
                    }
                    catch (Exception ex)
                    {
                        Logger?.LogError(ex, "IntegrationHub başlatma hatası");
                        Console.WriteLine($"❌ Hata: {ex.Message}");
                        throw;
                    }
                }, ct);

                IsConnected = _isDeviceConnected;
                
                return new ConnectResult
                {
                    Success = true,
                    DeviceId = _deviceId,
                    RawResponse = $"Connected to device: {_deviceId}"
                };
            }
            catch (TimeoutException ex)
            {
                Logger?.LogError(ex, "Bağlantı zaman aşımı");
                return new ConnectResult
                {
                    Success = false,
                    ErrorCode = "CONNECTION_TIMEOUT",
                    ErrorMessage = ex.Message
                };
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "Bağlantı hatası");
                return new ConnectResult
                {
                    Success = false,
                    ErrorCode = "CONNECTION_ERROR",
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Cihaz durumu değiştiğinde çağrılır
        /// IntegrationHub callback'i tarafından çağrılır
        /// </summary>
        public void OnDeviceStateChanged(bool isConnected, string id)
        {
            Logger?.LogInformation("Cihaz durumu değişti: Connected={IsConnected}, DeviceId={DeviceId}", isConnected, id);
            Console.WriteLine($"[Callback] Cihaz durumu: Connected={isConnected}, DeviceId={id}");
            
            _isDeviceConnected = isConnected;
            _deviceId = id;

            if (isConnected)
            {
                Logger?.LogInformation("✅ Cihaz bağlandı! Device ID: {DeviceId}", id);
                Console.WriteLine($"✅ [Callback] Cihaz bağlandı! Device ID: {id}");
                _connectionEvent.Set();
            }
            else
            {
                Logger?.LogWarning("❌ Cihaz bağlantısı kesildi");
                Console.WriteLine($"❌ [Callback] Cihaz bağlantısı kesildi");
                _connectionEvent.Set(); // Bağlantı kesildiğinde de event'i set et (timeout için)
            }
        }

        public override Task<PaymentResponse> SendPaymentAsync(PaymentRequest request, CancellationToken ct)
        {
            throw new NotImplementedException("Şu an sadece bağlantı testi yapılıyor. Ödeme işlemleri henüz implement edilmedi.");
        }

        public override Task<ProductResponse> SendProductAsync(ProductRequest request, CancellationToken ct)
        {
            throw new NotImplementedException("Şu an sadece bağlantı testi yapılıyor. Ürün gönderme henüz implement edilmedi.");
        }

        public override Task<PluResponse> DefinePluAsync(PluRequest request, CancellationToken ct)
        {
            throw new NotImplementedException("Şu an sadece bağlantı testi yapılıyor. PLU tanımlama henüz implement edilmedi.");
        }

        public override Task<GroupResponse> DefineGroupAsync(GroupRequest request, CancellationToken ct)
        {
            throw new NotImplementedException("Şu an sadece bağlantı testi yapılıyor. Grup tanımlama henüz implement edilmedi.");
        }

        public override async Task DisconnectAsync(CancellationToken ct)
        {
            try
            {
                Logger?.LogInformation("Cihazdan bağlantı kesiliyor...");

                if (_posCommunication != null)
                {
                    await Task.Run(() =>
                    {
                        try
                        {
                            var type = _posCommunication.GetType();
                            var deleteMethod = type.GetMethod("deleteCommunication");
                            if (deleteMethod != null)
                            {
                                deleteMethod.Invoke(_posCommunication, null);
                            }
                        }
                        catch (Exception ex)
                        {
                            Logger?.LogError(ex, "Bağlantı kesme hatası");
                        }
                    }, ct);
                }

                _connectionEvent.Dispose();
                IsConnected = false;
                _isDeviceConnected = false;
                _deviceId = null;

                Logger?.LogInformation("Bağlantı kesildi");
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "Bağlantı kesme hatası");
            }
        }
    }
}


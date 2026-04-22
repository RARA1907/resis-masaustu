using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace Bukka.PosIntegration.Services
{
    /// <summary>
    /// IntegrationHub POS cihaz servisi - bağlantı yönetimi
    /// </summary>
    public class PosDeviceService
    {
        private object _posCommunication;
        private Type _posCommunicationType;
        private Delegate _deviceStateCallbackDelegate;
        private Delegate _serialInCallbackDelegate;
        private bool _isConnected = false;
        private string _deviceId;
        private const string INSTANCE_IDENTIFIER = "POS_RESTAURANT_TEST";

        public bool IsConnected => _isConnected;
        public string DeviceId => _deviceId;

        public event Action<bool, string> DeviceStateChanged;
        public event Action<int, string> SerialDataReceived;

        /// <summary>
        /// Aktif cihaz index bilgisini al (IntegrationHub destekliyorsa)
        /// </summary>
        public int GetActiveDeviceIndex()
        {
            try
            {
                if (_posCommunication == null || _posCommunicationType == null)
                {
                    return 1;
                }

                var method = _posCommunicationType.GetMethod("getActiveDeviceIndex");
                if (method == null)
                {
                    return 1;
                }

                object result = method.Invoke(_posCommunication, null);
                if (result == null)
                {
                    return 1;
                }

                return Convert.ToInt32(result);
            }
            catch
            {
                return 1;
            }
        }

        /// <summary>
        /// Bağlantı kur
        /// </summary>
        //public async Task<bool> ConnectAsync(CancellationToken ct = default)
        //{
        //    return await Task.Run(() =>
        //    {
        //        try
        //        {
        //            string assemblyDir = System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "";
        //            string dllPath = System.IO.Path.Combine(assemblyDir, "IntegrationHub.dll");

        //            if (!System.IO.File.Exists(dllPath))
        //            {
        //                throw new Exception($"IntegrationHub.dll bulunamadı: {dllPath}");
        //            }

        //            var assembly = Assembly.LoadFrom(dllPath);
        //            _posCommunicationType = assembly.GetType("IntegrationHub.POSCommunication");

        //            if (_posCommunicationType == null)
        //            {
        //                throw new Exception("IntegrationHub.POSCommunication tipi bulunamadı!");
        //            }

        //            var getInstanceMethod = _posCommunicationType.GetMethod("getInstance",
        //                BindingFlags.Public | BindingFlags.Static);

        //            if (getInstanceMethod == null)
        //            {
        //                throw new Exception("getInstance metodu bulunamadı!");
        //            }

        //            string identifier = $"{INSTANCE_IDENTIFIER}_{DateTime.UtcNow.Ticks}";
        //            _posCommunication = getInstanceMethod.Invoke(null, new object[] { identifier });

        //            if (_posCommunication == null)
        //            {
        //                throw new Exception("IntegrationHub instance'ı oluşturulamadı!");
        //            }

        //            // DeviceStateCallback ayarla
        //            var deviceStateCallbackType = _posCommunicationType.GetNestedType("DeviceStateCallback");
        //            if (deviceStateCallbackType == null)
        //            {
        //                throw new Exception("DeviceStateCallback delegate tipi bulunamadı!");
        //            }

        //            var callbackMethod = this.GetType().GetMethod("OnDeviceStateChanged",
        //                BindingFlags.NonPublic | BindingFlags.Instance);
        //            if (callbackMethod == null)
        //            {
        //                throw new Exception("OnDeviceStateChanged metodu bulunamadı!");
        //            }

        //            _deviceStateCallbackDelegate = Delegate.CreateDelegate(deviceStateCallbackType, this, callbackMethod);

        //            var setCallbackMethod = _posCommunicationType.GetMethod("setDeviceStateCallback");
        //            if (setCallbackMethod == null)
        //            {
        //                throw new Exception("setDeviceStateCallback metodu bulunamadı!");
        //            }

        //            setCallbackMethod.Invoke(_posCommunication, new object[] { _deviceStateCallbackDelegate });

        //            // SerialInCallback ayarla
        //            var serialInCallbackType = _posCommunicationType.GetNestedType("SerialInCallback");
        //            if (serialInCallbackType != null)
        //            {
        //                var serialCallbackMethod = this.GetType().GetMethod("OnSerialDataReceived",
        //                    BindingFlags.NonPublic | BindingFlags.Instance);
        //                if (serialCallbackMethod != null)
        //                {
        //                    _serialInCallbackDelegate = Delegate.CreateDelegate(serialInCallbackType, this, serialCallbackMethod);

        //                    var setSerialCallbackMethod = _posCommunicationType.GetMethod("setSerialInCallback");
        //                    setSerialCallbackMethod?.Invoke(_posCommunication, new object[] { _serialInCallbackDelegate });
        //                }
        //            }

        //            // Bağlantı için bekle (callback'ten gelecek)
        //            var connectionEvent = new ManualResetEventSlim(false);
        //            var timeout = TimeSpan.FromSeconds(15);
        //            var startTime = DateTime.UtcNow;

        //            while (!_isConnected && (DateTime.UtcNow - startTime) < timeout)
        //            {
        //                if (ct.IsCancellationRequested)
        //                {
        //                    return false;
        //                }
        //                Thread.Sleep(100);
        //            }

        //            return _isConnected;
        //        }
        //        catch (Exception ex)
        //        {
        //            throw new Exception($"Bağlantı hatası: {ex.Message}", ex);
        //        }
        //    }, ct);
        //}


        public async Task<bool> ConnectAsync(CancellationToken ct = default)
        {
            return await Task.Run(() =>
            {
                try
                {
                    string assemblyDir = System.IO.Path.GetDirectoryName(
                        Assembly.GetExecutingAssembly().Location) ?? "";
                    string dllPath = System.IO.Path.Combine(assemblyDir, "IntegrationHub.dll");

                    if (!System.IO.File.Exists(dllPath))
                        throw new Exception($"IntegrationHub.dll bulunamadı: {dllPath}");

                    var assembly = Assembly.LoadFrom(dllPath);
                    _posCommunicationType = assembly.GetType("IntegrationHub.POSCommunication");

                    if (_posCommunicationType == null)
                        throw new Exception("POSCommunication tipi bulunamadı!");

                    var getInstanceMethod = _posCommunicationType.GetMethod("getInstance",
                        BindingFlags.Public | BindingFlags.Static);

                    if (getInstanceMethod == null)
                        throw new Exception("getInstance metodu bulunamadı!");

                    // SABİT IDENTIFIER — Ticks kaldırıldı
                    string identifier = INSTANCE_IDENTIFIER;
                    _posCommunication = getInstanceMethod.Invoke(null, new object[] { identifier });

                    if (_posCommunication == null)
                        throw new Exception("Instance oluşturulamadı!");

                    // DeviceStateCallback
                    var deviceStateCallbackType = _posCommunicationType.GetNestedType("DeviceStateCallback");
                    if (deviceStateCallbackType == null)
                        throw new Exception("DeviceStateCallback bulunamadı!");

                    var callbackMethod = this.GetType().GetMethod("OnDeviceStateChanged",
                        BindingFlags.NonPublic | BindingFlags.Instance);

                    _deviceStateCallbackDelegate = Delegate.CreateDelegate(
                        deviceStateCallbackType, this, callbackMethod);

                    var setCallbackMethod = _posCommunicationType.GetMethod("setDeviceStateCallback");
                    setCallbackMethod.Invoke(_posCommunication, new object[] { _deviceStateCallbackDelegate });

                    // SerialInCallback
                    var serialInCallbackType = _posCommunicationType.GetNestedType("SerialInCallback");
                    if (serialInCallbackType != null)
                    {
                        var serialCallbackMethod = this.GetType().GetMethod("OnSerialDataReceived",
                            BindingFlags.NonPublic | BindingFlags.Instance);
                        if (serialCallbackMethod != null)
                        {
                            _serialInCallbackDelegate = Delegate.CreateDelegate(
                                serialInCallbackType, this, serialCallbackMethod);

                            var setSerialCallbackMethod = _posCommunicationType.GetMethod("setSerialInCallback");
                            setSerialCallbackMethod?.Invoke(_posCommunication,
                                new object[] { _serialInCallbackDelegate });
                        }
                    }

                    // Bağlantı bekle — 30 saniyeye çıkarıldı
                    var startTime = DateTime.UtcNow;
                    var timeout = TimeSpan.FromSeconds(30);

                    while (!_isConnected && (DateTime.UtcNow - startTime) < timeout)
                    {
                        if (ct.IsCancellationRequested)
                            return false;

                        Thread.Sleep(100);
                    }

                    return _isConnected;
                }
                catch (Exception ex)
                {
                    throw new Exception($"Bağlantı hatası: {ex.Message}", ex);
                }
            }, ct);
        }



        /// <summary>
        /// Bağlantıyı kes
        /// </summary>
        public void Disconnect()
        {
            try
            {
                _isConnected = false;
                _deviceId = null;

                if (_posCommunication != null && _posCommunicationType != null)
                {
                    // Callback'leri temizle
                    var setCallbackMethod = _posCommunicationType.GetMethod("setDeviceStateCallback");
                    setCallbackMethod?.Invoke(_posCommunication, new object[] { null });

                    var setSerialCallbackMethod = _posCommunicationType.GetMethod("setSerialInCallback");
                    setSerialCallbackMethod?.Invoke(_posCommunication, new object[] { null });

                    // deleteCommunication çağır
                    var deleteMethod = _posCommunicationType.GetMethod("deleteCommunication");
                    deleteMethod?.Invoke(_posCommunication, null);
                }

                _deviceStateCallbackDelegate = null;
                _serialInCallbackDelegate = null;
                _posCommunication = null;
                _posCommunicationType = null;

                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                Thread.Sleep(2000);
            }
            catch (Exception ex)
            {
                throw new Exception($"Disconnect hatası: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// DeviceStateCallback - IntegrationHub'dan çağrılır
        /// </summary>
        private void OnDeviceStateChanged(bool isConnected, string id)
        {
            _isConnected = isConnected;
            _deviceId = id;
            DeviceStateChanged?.Invoke(isConnected, id);
        }

        /// <summary>
        /// SerialInCallback - IntegrationHub'dan çağrılır
        /// </summary>
        private void OnSerialDataReceived(int type, string value)
        {
            SerialDataReceived?.Invoke(type, value);
        }

        /// <summary>
        /// Sepet gönder
        /// </summary>
        public int SendBasket(string json)
        {
            if (_posCommunication == null || _posCommunicationType == null)
            {
                throw new Exception("POS cihazı bağlı değil!");
            }

            var sendBasketMethod = _posCommunicationType.GetMethod("sendBasket");
            if (sendBasketMethod == null)
            {
                throw new Exception("sendBasket metodu bulunamadı!");
            }

            var result = sendBasketMethod.Invoke(_posCommunication, new object[] { json });
            return result is int intResult ? intResult : 0;
        }

        /// <summary>
        /// Ödeme gönder
        /// </summary>
        public void SendPayment(string json)
        {
            if (_posCommunication == null || _posCommunicationType == null)
            {
                throw new Exception("POS cihazı bağlı değil!");
            }

            var sendPaymentMethod = _posCommunicationType.GetMethod("sendPayment");
            if (sendPaymentMethod == null)
            {
                throw new Exception("sendPayment metodu bulunamadı!");
            }

            sendPaymentMethod.Invoke(_posCommunication, new object[] { json });
        }

        /// <summary>
        /// POS communication instance'ını döndür (reflection için)
        /// </summary>
        public object GetPosCommunicationInstance()
        {
            return _posCommunication;
        }

        /// <summary>
        /// POS communication type'ını döndür (reflection için)
        /// </summary>
        public Type GetPosCommunicationType()
        {
            return _posCommunicationType;
        }

        /// <summary>
        /// Fiscal bilgileri al (PLU'lar, bölümler, KDV oranları)
        /// </summary>
        public string GetFiscalInfo()
        {
            if (_posCommunication == null || _posCommunicationType == null)
            {
                throw new Exception("POS cihazı bağlı değil!");
            }

            var getFiscalInfoMethod = _posCommunicationType.GetMethod("getFiscalInfo");
            if (getFiscalInfoMethod == null)
            {
                throw new Exception("getFiscalInfo metodu bulunamadı!");
            }

            var result = getFiscalInfoMethod.Invoke(_posCommunication, null);
            return result as string;
        }
    }
}


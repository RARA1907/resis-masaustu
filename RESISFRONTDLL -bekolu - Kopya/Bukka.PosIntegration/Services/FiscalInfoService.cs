using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bukka.PosIntegration.Models;
using Newtonsoft.Json;

namespace Bukka.PosIntegration.Services
{
    /// <summary>
    /// Fiscal bilgileri yöneten servis (PLU'lar, bölümler, KDV oranları)
    /// </summary>
    public class FiscalInfoService
    {
        private readonly PosDeviceService _posDeviceService;
        private readonly Action<string> _logger;
        private FiscalInfo _cachedFiscalInfo;
        private Dictionary<int, PluInfo> _pluCache = new Dictionary<int, PluInfo>();
        private Dictionary<int, SectionInfo> _sectionCache = new Dictionary<int, SectionInfo>();

        public FiscalInfoService(PosDeviceService posDeviceService, Action<string> logger = null)
        {
            _posDeviceService = posDeviceService;
            _logger = logger;
        }

        /// <summary>
        /// Cihazdan fiscal bilgileri al ve cache'le
        /// </summary>
        public async Task<FiscalInfo> GetFiscalInfoAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    if (!_posDeviceService.IsConnected)
                    {
                        throw new Exception("POS cihazı bağlı değil!");
                    }

                    _logger?.Invoke("📥 Cihazdan fiscal bilgileri alınıyor...");

                    string fiscalInfoJson = _posDeviceService.GetFiscalInfo();

                    if (string.IsNullOrEmpty(fiscalInfoJson))
                    {
                        throw new Exception("Fiscal bilgileri alınamadı!");
                    }

                    _logger?.Invoke($"✅ Fiscal bilgileri alındı ({fiscalInfoJson.Length} karakter)");

                    var fiscalInfo = JsonConvert.DeserializeObject<FiscalInfo>(fiscalInfoJson);
                    if (fiscalInfo == null)
                    {
                        throw new Exception("Fiscal bilgileri parse edilemedi!");
                    }

                    // Cache'le
                    _cachedFiscalInfo = fiscalInfo;

                    // PLU cache'i oluştur
                    _pluCache.Clear();
                    if (fiscalInfo.plus != null)
                    {
                        foreach (var plu in fiscalInfo.plus)
                        {
                            _pluCache[plu.pluNo] = plu;
                        }
                        _logger?.Invoke($"📦 {fiscalInfo.plus.Count} PLU cache'lendi");
                    }

                    // Section cache'i oluştur
                    _sectionCache.Clear();
                    if (fiscalInfo.sections != null)
                    {
                        foreach (var section in fiscalInfo.sections)
                        {
                            _sectionCache[section.sectionNo] = section;
                        }
                        _logger?.Invoke($"📁 {fiscalInfo.sections.Count} bölüm cache'lendi");
                    }

                    return fiscalInfo;
                }
                catch (Exception ex)
                {
                    _logger?.Invoke($"❌ Fiscal bilgileri alma hatası: {ex.Message}");
                    throw;
                }
            });
        }

        /// <summary>
        /// PLU bilgisini al (cache'den)
        /// </summary>
        public PluInfo GetPluInfo(int pluNo)
        {
            return _pluCache.TryGetValue(pluNo, out var plu) ? plu : null;
        }

        /// <summary>
        /// Bölüm bilgisini al (cache'den)
        /// </summary>
        public SectionInfo GetSectionInfo(int sectionNo)
        {
            return _sectionCache.TryGetValue(sectionNo, out var section) ? section : null;
        }

        /// <summary>
        /// PLU'nun KDV oranını al
        /// </summary>
        public int GetPluTaxPercent(int pluNo)
        {
            var plu = GetPluInfo(pluNo);
            if (plu != null)
            {
                return plu.taxPercent;
            }

            // PLU bulunamazsa bölümden al
            var section = GetSectionInfo(1); // Varsayılan bölüm
            return section?.taxPercent ?? 20; // Varsayılan %20
        }

        /// <summary>
        /// PLU'nun bölüm numarasını al
        /// </summary>
        public int GetPluSectionNo(int pluNo)
        {
            var plu = GetPluInfo(pluNo);
            return plu?.sectionNo ?? 1; // Varsayılan bölüm 1
        }

        /// <summary>
        /// Cache'i temizle
        /// </summary>
        public void ClearCache()
        {
            _cachedFiscalInfo = null;
            _pluCache.Clear();
            _sectionCache.Clear();
        }
    }
}


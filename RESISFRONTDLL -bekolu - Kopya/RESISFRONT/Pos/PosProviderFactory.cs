using System;
using RESISFRONT.Models.Pos.Common;
using RESISFRONT.Pos.Interfaces;
using RESISFRONT.Pos.Providers;

namespace RESISFRONT.Pos
{
    /// <summary>
    /// POS Provider Factory - Provider seçimi ve oluşturma için
    /// </summary>
    public static class PosProviderFactory
    {
        /// <summary>
        /// POS tipi enum
        /// </summary>
        public enum PosProviderType
        {
            Hugin = 1,
            Pavo = 2,
            Beko = 3,
            Kablosuz = 4
        }

        /// <summary>
        /// Provider tipine göre instance oluşturur
        /// </summary>
        public static IPosProvider CreateProvider(PosProviderType providerType)
        {
            switch (providerType)
            {
                case PosProviderType.Hugin:
                    return new HuginPosProvider();
                case PosProviderType.Pavo:
                    return new PavoPosProvider();
                case PosProviderType.Beko:
                    return new BekoPosProvider();
                case PosProviderType.Kablosuz:
                    return new KablosuzPosProvider();
                default:
                    throw new ArgumentException($"Unknown POS provider type: {providerType}");
            }
        }

        /// <summary>
        /// Provider tipine göre instance oluşturur ve konfigürasyonu set eder
        /// </summary>
        public static IPosProvider CreateProvider(PosProviderType providerType, PosConfiguration config)
        {
            var provider = CreateProvider(providerType);
            provider.SetConfiguration(config);
            return provider;
        }

        /// <summary>
        /// String tipinden provider oluşturur (veritabanından gelen değerler için)
        /// </summary>
        public static IPosProvider CreateProviderFromString(string providerType, PosConfiguration config)
        {
            PosProviderType type;
            
            if (int.TryParse(providerType, out int typeInt))
            {
                type = (PosProviderType)typeInt;
            }
            else if (Enum.TryParse(providerType, true, out PosProviderType parsedType))
            {
                type = parsedType;
            }
            else
            {
                throw new ArgumentException($"Invalid POS provider type: {providerType}");
            }

            return CreateProvider(type, config);
        }

        /// <summary>
        /// Provider adına göre tip döndürür
        /// </summary>
        public static PosProviderType GetProviderTypeFromName(string providerName)
        {
            if (string.IsNullOrEmpty(providerName))
                throw new ArgumentException("Provider name cannot be null or empty");

            string name = providerName.ToLower().Trim();

            if (name.Contains("hugin"))
                return PosProviderType.Hugin;
            else if (name.Contains("pavo"))
                return PosProviderType.Pavo;
            else if (name.Contains("beko") || name.Contains("token"))
                return PosProviderType.Beko;
            else
                throw new ArgumentException($"Unknown provider name: {providerName}");
        }
    }
}


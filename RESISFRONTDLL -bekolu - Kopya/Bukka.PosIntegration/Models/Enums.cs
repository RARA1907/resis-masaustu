namespace Bukka.PosIntegration.Models
{
    /// <summary>
    /// Ödeme tipi enum'ları
    /// </summary>
    public enum OdemeTipi
    {
        /// <summary>
        /// Nakit ödeme
        /// </summary>
        Nakit = 1,

        /// <summary>
        /// Kredi kartı ödemesi
        /// </summary>
        KrediKarti = 3,

        /// <summary>
        /// Yemek kartı ödemesi
        /// </summary>
        YemekKarti = 7,

        /// <summary>
        /// Diğer ödeme tipleri
        /// </summary>
        Diger = 99
    }

    /// <summary>
    /// Bağlantı tipi
    /// </summary>
    public enum ConnectionType
    {
        /// <summary>
        /// Kablolu bağlantı (USB/Ethernet)
        /// </summary>
        Wired = 0,

        /// <summary>
        /// Kablosuz bağlantı (Wi-Fi/Cloud API)
        /// </summary>
        Wireless = 1
    }
}




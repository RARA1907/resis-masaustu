namespace RESISFRONT.Models.Pos.Common
{
    /// <summary>
    /// POS cihaz konfigürasyonu
    /// </summary>
    public class PosConfiguration
    {
        public string DeviceId { get; set; } // CID, OKC ID, vb.
        public string Password { get; set; }
        public string ApiUrl { get; set; } // Cloud entegrasyonlar için
        public string IpAddress { get; set; } // Local entegrasyonlar için
        public int? Port { get; set; }
        public bool IsLocal { get; set; } // Local mi, Cloud mu?
        public string Name { get; set; } // Cihaz adı
        public int PosType { get; set; } // 1: Hugin, 2: Pavo, 3: Beko, 4: Kablosuz
        public string TerminalId { get; set; }
        public string BranchId { get; set; }
    }
}


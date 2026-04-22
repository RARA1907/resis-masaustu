using System.Collections.Generic;

namespace Bukka.PosIntegration.Models
{
    /// <summary>
    /// Cihazdan alınan fiscal bilgiler
    /// </summary>
    public class FiscalInfo
    {
        public int businessMode { get; set; }
        public int pluCount { get; set; }
        public List<PluInfo> plus { get; set; } = new List<PluInfo>();
        public object receiptLimit { get; set; }
        public int sectionCount { get; set; }
        public List<SectionInfo> sections { get; set; } = new List<SectionInfo>();
    }

    /// <summary>
    /// PLU bilgisi (cihazdan alınan)
    /// </summary>
    public class PluInfo
    {
        public string barcode { get; set; } = string.Empty;
        public string name { get; set; } = string.Empty;
        public int pluNo { get; set; }
        public int price { get; set; }
        public int sectionNo { get; set; }
        public int taxPercent { get; set; }
        public int type { get; set; }
        public string unit { get; set; } = string.Empty;
        public int vatID { get; set; }
    }

    /// <summary>
    /// Bölüm bilgisi (cihazdan alınan)
    /// </summary>
    public class SectionInfo
    {
        public int limit { get; set; }
        public string name { get; set; } = string.Empty;
        public int price { get; set; }
        public int sectionNo { get; set; }
        public int taxPercent { get; set; }
        public int type { get; set; }
    }
}


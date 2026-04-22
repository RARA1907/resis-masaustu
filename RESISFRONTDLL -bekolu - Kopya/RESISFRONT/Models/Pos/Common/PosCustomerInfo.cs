namespace RESISFRONT.Models.Pos.Common
{
    /// <summary>
    /// Müşteri bilgileri - e-fatura için gerekli
    /// </summary>
    public class PosCustomerInfo
    {
        public string Name { get; set; }
        public string TaxNumber { get; set; } // Vergi numarası / TC No
        public string TaxOffice { get; set; } // Vergi dairesi
        public string Email { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string PostalCode { get; set; }
    }
}


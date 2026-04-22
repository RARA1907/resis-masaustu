using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Bukka.PosIntegration;
using Bukka.PosIntegration.Models;

namespace RestoranOtomasyonu
{
    /// <summary>
    /// Beko POS entegrasyonu - Detaylı örnek
    /// Adisyon seç butonundan gönderim için
    /// </summary>
    public class BekoPosEntegrasyonu
    {
        private readonly BukkaPosIntegration _bekoPosIntegration;
        private int _yazarkasaTipi;

        public BekoPosEntegrasyonu()
        {
            _bekoPosIntegration = BukkaPosIntegration.Instance;
        }

        /// <summary>
        /// Adisyonu POS'a gönder (yazarkasa tipine göre)
        /// </summary>
        /// <param name="yazarkasaTipi">3 = Beko, diğerleri = Hugin</param>
        /// <param name="adisyonBilgileri">Adisyon verileri</param>
        /// <returns>İşlem sonucu</returns>
        public bool AdisyonGonder(int yazarkasaTipi, AdisyonData adisyonBilgileri)
        {
            _yazarkasaTipi = yazarkasaTipi;

            if (yazarkasaTipi == 3)
            {
                // Beko'ya gönder
                return BekoPosGonder(adisyonBilgileri);
            }
            else
            {
                // Hugin'e gönder (mevcut sistem)
                return HuginPosGonder(adisyonBilgileri);
            }
        }

        /// <summary>
        /// Beko POS'a gönder
        /// </summary>
        private bool BekoPosGonder(AdisyonData adisyonData)
        {
            try
            {
                // Adisyon verilerini SaleRequest formatına çevir
                var request = AdisyonDataToSaleRequest(adisyonData);

                if (request == null || request.Items == null || request.Items.Count == 0)
                {
                    throw new Exception("Adisyon boş! Lütfen ürün ekleyin.");
                }

                // Beko POS'a gönder
                SaleResult result = _bekoPosIntegration.ProcessSale(request);

                if (result.Success)
                {
                    // Başarılı - adisyonu işaretle
                    OnAdisyonBasarili(result, adisyonData);
                    return true;
                }
                else
                {
                    // Hata
                    OnAdisyonHatasi(result, adisyonData);
                    return false;
                }
            }
            catch (Exception ex)
            {
                OnHata(ex, adisyonData);
                return false;
            }
        }

        /// <summary>
        /// Hugin POS'a gönder (mevcut sistem)
        /// </summary>
        private bool HuginPosGonder(AdisyonData adisyonData)
        {
            // TODO: Mevcut Hugin entegrasyon kodunuzu buraya ekleyin
            // Örnek:
            // return HuginPosService.SendAdisyon(adisyonData);
            
            MessageBox.Show("Hugin POS'a gönderiliyor...", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }

        /// <summary>
        /// Adisyon verilerini SaleRequest formatına çevir
        /// </summary>
        private SaleRequest AdisyonDataToSaleRequest(AdisyonData adisyonData)
        {
            var request = new SaleRequest
            {
                Items = new List<SaleItem>(),
                Payment = new PaymentInfo(),
                Note = adisyonData.Not ?? string.Empty
            };

            // Ürünleri ekle
            foreach (var item in adisyonData.Urunler)
            {
                request.Items.Add(new SaleItem
                {
                    Name = item.UrunAdi,
                    Price = item.BirimFiyat,
                    VatRate = item.KDVOrani,
                    Quantity = item.Miktar,
                    PluNo = item.PluNo,
                    SectionNo = item.BolumNo
                });
            }

            // Ödeme bilgisi
            request.Payment = new PaymentInfo
            {
                PaymentType = OdemeTipiToPaymentType(adisyonData.OdemeTipi),
                Amount = adisyonData.ToplamTutar
            };

            // İndirim varsa ekle
            if (adisyonData.IndirimTutari > 0)
            {
                request.DiscountAmount = adisyonData.IndirimTutari;
                request.DiscountType = adisyonData.IndirimTipi; // 0 = Sabit, 1 = Yüzde
                request.DiscountIsSurcharge = false;
                request.DiscountDescription = adisyonData.IndirimAciklama ?? "İndirim";
            }

            return request;
        }

        /// <summary>
        /// Ödeme tipini PaymentType enum'ına çevir
        /// </summary>
        private PaymentType OdemeTipiToPaymentType(string odemeTipi)
        {
            switch (odemeTipi?.ToUpper())
            {
                case "NAKIT":
                case "CASH":
                    return PaymentType.Cash;
                case "KREDIKARTI":
                case "CREDITCARD":
                case "KART":
                    return PaymentType.CreditCard;
                case "YEMEKKARTI":
                case "FOODCARD":
                    return PaymentType.FoodCard;
                default:
                    return PaymentType.Cash; // Varsayılan
            }
        }

        /// <summary>
        /// Adisyon başarılı olduğunda
        /// </summary>
        private void OnAdisyonBasarili(SaleResult result, AdisyonData adisyonData)
        {
            // Örnek: Veritabanına kaydet
            // AdisyonService.MarkAsPaid(adisyonData.AdisyonId, result);

            string mesaj = "✅ Satış başarıyla tamamlandı!\n\n";
            mesaj += $"Mesaj: {result.Message}\n";

            if (!string.IsNullOrEmpty(result.ReceiptNo))
            {
                mesaj += $"Fiş No: {result.ReceiptNo}\n";
            }

            if (result.PaymentResult != null && result.PaymentResult.Approved)
            {
                mesaj += $"Ödeme: Onaylandı\n";
                if (!string.IsNullOrEmpty(result.PaymentResult.AuthCode))
                {
                    mesaj += $"Onay Kodu: {result.PaymentResult.AuthCode}\n";
                }
            }

            MessageBox.Show(mesaj, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Adisyon hatası olduğunda
        /// </summary>
        private void OnAdisyonHatasi(SaleResult result, AdisyonData adisyonData)
        {
            string hataMesaji = $"❌ Satış işlemi başarısız!\n\n";
            hataMesaji += $"Hata: {result.Message}\n";

            if (result.PaymentResult != null && !result.PaymentResult.Approved)
            {
                hataMesaji += $"\nÖdeme Red Sebebi: {result.PaymentResult.Message}";
            }

            MessageBox.Show(hataMesaji, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>
        /// Genel hata olduğunda
        /// </summary>
        private void OnHata(Exception ex, AdisyonData adisyonData)
        {
            MessageBox.Show($"Beko POS gönderim hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    #region Veri Modelleri

    /// <summary>
    /// Adisyon veri modeli (gerçek projenizdeki modeli kullanın)
    /// </summary>
    public class AdisyonData
    {
        public int AdisyonId { get; set; }
        public List<AdisyonUrun> Urunler { get; set; } = new List<AdisyonUrun>();
        public string OdemeTipi { get; set; } // "Nakit", "KrediKarti", "YemekKarti"
        public decimal ToplamTutar { get; set; }
        public decimal IndirimTutari { get; set; }
        public int IndirimTipi { get; set; } // 0 = Sabit, 1 = Yüzde
        public string IndirimAciklama { get; set; }
        public string Not { get; set; }
    }

    public class AdisyonUrun
    {
        public string UrunAdi { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal KDVOrani { get; set; }
        public int Miktar { get; set; }
        public int? PluNo { get; set; }
        public int BolumNo { get; set; } = 1;
    }

    #endregion
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Bukka.PosIntegration;
using Bukka.PosIntegration.Models;

namespace RestoranOtomasyonu
{
    /// <summary>
    /// Beko POS entegrasyonu örneği
    /// Adisyon seç butonundan gönderim için
    /// </summary>
    public partial class AdisyonForm : Form
    {
        private RadioButton radioCek;
        private Button btnOdemeBilgileri;
        private Button btnAdisyonSec;
        
        // Yazarkasa tipi (3 = Beko, diğerleri = Hugin)
        private int yazarkasaTipi = 3; // Örnek: 3 = Beko
        
        // Beko POS entegrasyonu
        private readonly BukkaPosIntegration _bekoPosIntegration;

        public AdisyonForm()
        {
            InitializeComponent();
            
            // Beko POS instance'ı al
            _bekoPosIntegration = BukkaPosIntegration.Instance;
            
            // Event'leri bağla
            if (radioCek != null)
            {
                radioCek.CheckedChanged += RadioCek_CheckedChanged;
            }
            
            if (btnAdisyonSec != null)
            {
                btnAdisyonSec.Click += BtnAdisyonSec_Click;
            }
        }

        /// <summary>
        /// Çek radio button değiştiğinde
        /// </summary>
        private void RadioCek_CheckedChanged(object sender, EventArgs e)
        {
            if (radioCek.Checked)
            {
                btnOdemeBilgileri.Visible = true;
            }
        }

        /// <summary>
        /// Adisyon seç butonuna tıklandığında
        /// </summary>
        private void BtnAdisyonSec_Click(object sender, EventArgs e)
        {
            try
            {
                // Yazarkasa tipine göre yönlendir
                if (yazarkasaTipi == 3)
                {
                    // Beko'ya gönder
                    BekoPosGonder();
                }
                else
                {
                    // Hugin'e gönder (mevcut sistem)
                    HuginPosGonder();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "POS Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Beko POS'a gönder
        /// </summary>
        private void BekoPosGonder()
        {
            try
            {
                // Adisyon bilgilerini al (örnek - gerçek verilerinizi buraya alın)
                var adisyonBilgileri = GetAdisyonBilgileri();
                
                if (adisyonBilgileri == null || adisyonBilgileri.Items == null || adisyonBilgileri.Items.Count == 0)
                {
                    MessageBox.Show("Adisyon boş! Lütfen ürün ekleyin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Progress göster (kart ödemelerinde uzun sürebilir)
                Cursor = Cursors.WaitCursor;
                btnAdisyonSec.Enabled = false;

                // Beko POS'a gönder
                SaleResult result = _bekoPosIntegration.ProcessSale(adisyonBilgileri);

                // Sonucu kontrol et
                if (result.Success)
                {
                    // Başarılı
                    string mesaj = "✅ Satış başarıyla tamamlandı!\n\n";
                    mesaj += $"Mesaj: {result.Message}\n";
                    
                    if (!string.IsNullOrEmpty(result.ReceiptNo))
                    {
                        mesaj += $"Fiş No: {result.ReceiptNo}\n";
                    }

                    // Ödeme detayları
                    if (result.PaymentResult != null)
                    {
                        if (result.PaymentResult.Approved)
                        {
                            mesaj += $"Ödeme: Onaylandı\n";
                            if (!string.IsNullOrEmpty(result.PaymentResult.AuthCode))
                            {
                                mesaj += $"Onay Kodu: {result.PaymentResult.AuthCode}\n";
                            }
                        }
                        else
                        {
                            mesaj += $"Ödeme: Reddedildi\n";
                            mesaj += $"Sebep: {result.PaymentResult.Message}\n";
                        }
                    }

                    MessageBox.Show(mesaj, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Başarılı olduysa adisyonu kapat veya temizle
                    AdisyonBasarili();
                }
                else
                {
                    // Hata
                    string hataMesaji = $"❌ Satış işlemi başarısız!\n\n";
                    hataMesaji += $"Hata: {result.Message}\n";
                    
                    // Ödeme reddi kontrolü
                    if (result.PaymentResult != null && !result.PaymentResult.Approved)
                    {
                        hataMesaji += $"\nÖdeme Red Sebebi: {result.PaymentResult.Message}";
                    }

                    MessageBox.Show(hataMesaji, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Beko POS gönderim hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnAdisyonSec.Enabled = true;
            }
        }

        /// <summary>
        /// Hugin POS'a gönder (mevcut sistem)
        /// </summary>
        private void HuginPosGonder()
        {
            // Mevcut Hugin entegrasyon kodunuz buraya gelecek
            // Örnek:
            MessageBox.Show("Hugin POS'a gönderiliyor...", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            // TODO: Hugin POS gönderim kodunuzu buraya ekleyin
            // Örnek:
            // HuginPosService.SendAdisyon(GetAdisyonBilgileri());
        }

        /// <summary>
        /// Adisyon bilgilerini hazırla (SaleRequest formatına çevir)
        /// </summary>
        private SaleRequest GetAdisyonBilgileri()
        {
            // ÖRNEK: Gerçek verilerinizi buraya alın
            // Veritabanından, form kontrollerinden veya başka bir kaynaktan
            
            var request = new SaleRequest
            {
                Items = new List<SaleItem>(),
                Payment = new PaymentInfo(),
                Note = string.Empty
            };

            // ÖRNEK 1: Form kontrollerinden al
            // foreach (DataGridViewRow row in dgvAdisyon.Rows)
            // {
            //     request.Items.Add(new SaleItem
            //     {
            //         Name = row.Cells["UrunAdi"].Value.ToString(),
            //         Price = Convert.ToDecimal(row.Cells["Fiyat"].Value),
            //         VatRate = Convert.ToDecimal(row.Cells["KDV"].Value),
            //         Quantity = Convert.ToInt32(row.Cells["Miktar"].Value),
            //         PluNo = row.Cells["PLU"].Value != null ? Convert.ToInt32(row.Cells["PLU"].Value) : null
            //     });
            // }

            // ÖRNEK 2: Test verisi (gerçek projede kaldırın)
            request.Items.Add(new SaleItem
            {
                Name = "Hamburger Menü",
                Price = 45.50m,
                VatRate = 20m,
                Quantity = 2,
                PluNo = 1001
            });

            request.Items.Add(new SaleItem
            {
                Name = "Kola",
                Price = 8.00m,
                VatRate = 20m,
                Quantity = 1,
                PluNo = 2001
            });

            // Ödeme bilgisi
            // ÖRNEK: Form kontrollerinden al
            if (radioCek != null && radioCek.Checked)
            {
                // Çek ödemesi - ödeme bilgileri butonundan alınacak
                // Şimdilik örnek:
                request.Payment = new PaymentInfo
                {
                    PaymentType = PaymentType.Cash, // veya CreditCard, FoodCard
                    Amount = request.Items.Sum(i => i.TotalPrice)
                };
            }
            else
            {
                // Diğer ödeme tipleri
                request.Payment = new PaymentInfo
                {
                    PaymentType = PaymentType.Cash, // Form'dan alınacak
                    Amount = request.Items.Sum(i => i.TotalPrice)
                };
            }

            // İndirim varsa ekle
            // decimal indirimTutari = GetIndirimTutari(); // Form'dan veya veritabanından
            // if (indirimTutari > 0)
            // {
            //     request.DiscountAmount = indirimTutari;
            //     request.DiscountType = 0; // 0 = Sabit tutar, 1 = Yüzde
            //     request.DiscountIsSurcharge = false;
            //     request.DiscountDescription = "Adisyon İndirimi";
            // }

            // Fiş notu
            // request.Note = txtNot.Text; // Form'dan alınacak

            return request;
        }

        /// <summary>
        /// Adisyon başarılı olduğunda yapılacak işlemler
        /// </summary>
        private void AdisyonBasarili()
        {
            // Örnek işlemler:
            // - Adisyonu veritabanında "ödendi" olarak işaretle
            // - Form'u temizle
            // - Yeni adisyon aç
            // - Rapor güncelle
            
            // TODO: Gerçek işlemlerinizi buraya ekleyin
            MessageBox.Show("Adisyon başarıyla işlendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Yazarkasa tipini ayarla (ayarlardan veya veritabanından alınabilir)
        /// </summary>
        public void SetYazarkasaTipi(int tip)
        {
            yazarkasaTipi = tip;
        }

        /// <summary>
        /// Yazarkasa tipini al
        /// </summary>
        public int GetYazarkasaTipi()
        {
            return yazarkasaTipi;
        }
    }
}

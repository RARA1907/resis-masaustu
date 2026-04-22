using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Bukka.PosIntegration;
using Bukka.PosIntegration.Models;

namespace RestoranOtomasyonu
{
    /// <summary>
    /// Test için basit örnek
    /// Adisyon seç butonundan gönderim
    /// </summary>
    public partial class TestForm : Form
    {
        private RadioButton radioCek;
        private Button btnOdemeBilgileri;
        private Button btnAdisyonSec;
        
        // Yazarkasa tipi: 3 = Beko, diğerleri = Hugin
        private int yazarkasaTipi = 3;
        
        // Beko POS
        private readonly BukkaPosIntegration _bekoPos;

        public TestForm()
        {
            InitializeComponent();
            _bekoPos = BukkaPosIntegration.Instance;
        }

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
                // Test için basit veri
                var request = new SaleRequest
                {
                    Items = new List<SaleItem>
                    {
                        new SaleItem
                        {
                            Name = "Test Ürün",
                            Price = 50.00m,
                            VatRate = 20m,
                            Quantity = 1
                        }
                    },
                    Payment = new PaymentInfo
                    {
                        PaymentType = PaymentType.Cash,
                        Amount = 50.00m
                    },
                    Note = "Test Adisyon"
                };

                // UI'ı devre dışı bırak
                btnAdisyonSec.Enabled = false;
                Cursor = Cursors.WaitCursor;

                // Beko'ya gönder
                SaleResult result = _bekoPos.ProcessSale(request);

                // Sonucu göster
                if (result.Success)
                {
                    string mesaj = "✅ Beko POS'a gönderildi!\n\n";
                    mesaj += $"Mesaj: {result.Message}\n";
                    
                    if (!string.IsNullOrEmpty(result.ReceiptNo))
                    {
                        mesaj += $"Fiş No: {result.ReceiptNo}\n";
                    }

                    if (result.PaymentResult != null && result.PaymentResult.Approved)
                    {
                        mesaj += "Ödeme: Onaylandı\n";
                        if (!string.IsNullOrEmpty(result.PaymentResult.AuthCode))
                        {
                            mesaj += $"Onay Kodu: {result.PaymentResult.AuthCode}\n";
                        }
                    }

                    MessageBox.Show(mesaj, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string hata = $"❌ Hata: {result.Message}";
                    
                    if (result.PaymentResult != null && !result.PaymentResult.Approved)
                    {
                        hata += $"\n\nÖdeme Red: {result.PaymentResult.Message}";
                    }

                    MessageBox.Show(hata, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Beko POS hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAdisyonSec.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        /// <summary>
        /// Hugin POS'a gönder (mevcut sistem)
        /// </summary>
        private void HuginPosGonder()
        {
            // Mevcut Hugin kodunuz buraya gelecek
            MessageBox.Show("Hugin POS'a gönderiliyor...", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Yazarkasa tipini ayarla
        /// </summary>
        public void SetYazarkasaTipi(int tip)
        {
            yazarkasaTipi = tip;
        }
    }
}

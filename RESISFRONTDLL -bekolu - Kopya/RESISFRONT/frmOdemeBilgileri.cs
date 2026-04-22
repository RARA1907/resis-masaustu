using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RESISFRONT
{
    public partial class frmOdemeBilgileri : Form
    {
        private HuginOrderJsonHelper.SalesInfo saleResult;

        public frmOdemeBilgileri(HuginOrderJsonHelper.SalesInfo saleResult)
        {
            InitializeComponent();
            this.saleResult = saleResult;
            OdemeBilgileriniGoster();
        }

        private void OdemeBilgileriniGoster()
        {
            if (saleResult == null)
            {
                lblBilgi.Text = "Ödeme bilgisi bulunamadı.";
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("═══════════════════════════════════");
            sb.AppendLine("        ÖDEME BİLGİLERİ");
            sb.AppendLine("═══════════════════════════════════");
            sb.AppendLine();

            // Tarih bilgisi
            if (saleResult.Document != null)
            {
                sb.AppendLine($"Tarih: {saleResult.Document.DocumentDate:dd.MM.yyyy HH:mm:ss}");
                sb.AppendLine();
            }

            // Ödeme bilgileri
            if (saleResult.PayItems != null && saleResult.PayItems.Count > 0)
            {
                foreach (var payItem in saleResult.PayItems)
                {
                    string odemeTipi = "";
                    if (payItem.PaymentType == 1)
                        odemeTipi = "NAKİT";
                    else if (payItem.PaymentType == 2)
                        odemeTipi = "KREDİ KARTI";
                    else if (payItem.PaymentType == 3)
                        odemeTipi = "EFTPOS / KREDİ KARTI";
                    else if (payItem.PaymentType == 0)
                        odemeTipi = "BELİRTİLMEMİŞ";
                    else
                        odemeTipi = (!string.IsNullOrEmpty(payItem.Definition) ? payItem.Definition : "DİĞER");

                    sb.AppendLine($"Ödeme Tipi: {odemeTipi}");
                    sb.AppendLine($"Tutar: {payItem.Amount:N2} TL");
                    sb.AppendLine();
                }
            }
            else
            {
                sb.AppendLine("Ödeme bilgisi bulunamadı.");
            }

            lblBilgi.Text = sb.ToString();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmOdemeBilgileri_Load(object sender, EventArgs e)
        {

        }
    }
}

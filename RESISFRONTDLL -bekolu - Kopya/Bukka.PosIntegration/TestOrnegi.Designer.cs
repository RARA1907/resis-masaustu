using System.Drawing;

namespace RestoranOtomasyonu
{
    partial class TestForm
    {
        private void InitializeComponent()
        {
            this.radioCek = new System.Windows.Forms.RadioButton();
            this.btnOdemeBilgileri = new System.Windows.Forms.Button();
            this.btnAdisyonSec = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // radioCek
            //
            this.radioCek = new System.Windows.Forms.RadioButton();
            this.radioCek.Name = "radioCek";
            this.radioCek.Text = "Çek";
            this.radioCek.AutoSize = true;
            this.radioCek.Location = new System.Drawing.Point(20, 20);
            this.radioCek.CheckedChanged += RadioCek_CheckedChanged;
            //
            // btnOdemeBilgileri
            //
            this.btnOdemeBilgileri = new System.Windows.Forms.Button();
            this.btnOdemeBilgileri.Name = "btnOdemeBilgileri";
            this.btnOdemeBilgileri.Text = "Ödeme Bilgileri";
            this.btnOdemeBilgileri.Location = new System.Drawing.Point(20, 50);
            this.btnOdemeBilgileri.Visible = false;
            //
            // btnAdisyonSec
            //
            this.btnAdisyonSec = new System.Windows.Forms.Button();
            this.btnAdisyonSec.Name = "btnAdisyonSec";
            this.btnAdisyonSec.Text = "Adisyon Seç";
            this.btnAdisyonSec.Location = new System.Drawing.Point(20, 90);
            this.btnAdisyonSec.Click += BtnAdisyonSec_Click;
            //
            // TestForm
            //
            this.Controls.Add(this.radioCek);
            this.Controls.Add(this.btnOdemeBilgileri);
            this.Controls.Add(this.btnAdisyonSec);
            this.Text = "Test Form";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

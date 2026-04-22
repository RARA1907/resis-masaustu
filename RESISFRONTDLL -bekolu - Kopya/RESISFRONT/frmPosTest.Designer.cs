using System;
using System.Drawing;
using System.Windows.Forms;

namespace RESISFRONT
{
    partial class frmPosTest
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox gbBaglanti;
        private System.Windows.Forms.Label lblPosTip;
        private System.Windows.Forms.ComboBox cmbPosTip;
        private System.Windows.Forms.Label lblDeviceId;
        private System.Windows.Forms.TextBox txtDeviceId;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblApiUrl;
        private System.Windows.Forms.TextBox txtApiUrl;
        private System.Windows.Forms.Button btnBaglan;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.GroupBox gbTest;
        private System.Windows.Forms.Label lblAdisyon;
        private System.Windows.Forms.ComboBox cmbAdisyon;
        private System.Windows.Forms.Button btnTestAdisyon;
        private System.Windows.Forms.Label lblOdemeTutar;
        private System.Windows.Forms.TextBox txtOdemeTutar;
        private System.Windows.Forms.Label lblOdemeTip;
        private System.Windows.Forms.ComboBox cmbOdemeTip;
        private System.Windows.Forms.Button btnTestOdeme;
        private System.Windows.Forms.GroupBox gbRapor;
        private System.Windows.Forms.Button btnFisKesilmeyenler;
        private System.Windows.Forms.Button btnXRaporuKarsilastir;
        private System.Windows.Forms.Label lblPosFisSayisi;
        private System.Windows.Forms.TextBox txtPosFisSayisi;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.Label lblBaslangic;
        private System.Windows.Forms.Label lblBitis;
        private System.Windows.Forms.TextBox txtSonuc;
        private System.Windows.Forms.DataGridView dgvSonuc;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.gbBaglanti = new System.Windows.Forms.GroupBox();
            this.lblPosTip = new System.Windows.Forms.Label();
            this.cmbPosTip = new System.Windows.Forms.ComboBox();
            this.lblDeviceId = new System.Windows.Forms.Label();
            this.txtDeviceId = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblApiUrl = new System.Windows.Forms.Label();
            this.txtApiUrl = new System.Windows.Forms.TextBox();
            this.btnBaglan = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.lblDurum = new System.Windows.Forms.Label();
            this.gbTest = new System.Windows.Forms.GroupBox();
            this.lblAdisyon = new System.Windows.Forms.Label();
            this.cmbAdisyon = new System.Windows.Forms.ComboBox();
            this.btnTestAdisyon = new System.Windows.Forms.Button();
            this.lblOdemeTutar = new System.Windows.Forms.Label();
            this.txtOdemeTutar = new System.Windows.Forms.TextBox();
            this.lblOdemeTip = new System.Windows.Forms.Label();
            this.cmbOdemeTip = new System.Windows.Forms.ComboBox();
            this.btnTestOdeme = new System.Windows.Forms.Button();
            this.gbRapor = new System.Windows.Forms.GroupBox();
            this.btnFisKesilmeyenler = new System.Windows.Forms.Button();
            this.btnXRaporuKarsilastir = new System.Windows.Forms.Button();
            this.lblPosFisSayisi = new System.Windows.Forms.Label();
            this.txtPosFisSayisi = new System.Windows.Forms.TextBox();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.lblBaslangic = new System.Windows.Forms.Label();
            this.lblBitis = new System.Windows.Forms.Label();
            this.txtSonuc = new System.Windows.Forms.TextBox();
            this.dgvSonuc = new System.Windows.Forms.DataGridView();
            this.gbBaglanti.SuspendLayout();
            this.gbTest.SuspendLayout();
            this.gbRapor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSonuc)).BeginInit();
            this.SuspendLayout();
            
            // gbBaglanti
            this.gbBaglanti.Controls.Add(this.lblPosTip);
            this.gbBaglanti.Controls.Add(this.cmbPosTip);
            this.gbBaglanti.Controls.Add(this.lblDeviceId);
            this.gbBaglanti.Controls.Add(this.txtDeviceId);
            this.gbBaglanti.Controls.Add(this.lblPassword);
            this.gbBaglanti.Controls.Add(this.txtPassword);
            this.gbBaglanti.Controls.Add(this.lblApiUrl);
            this.gbBaglanti.Controls.Add(this.txtApiUrl);
            this.gbBaglanti.Controls.Add(this.btnBaglan);
            this.gbBaglanti.Controls.Add(this.btnTemizle);
            this.gbBaglanti.Location = new System.Drawing.Point(12, 12);
            this.gbBaglanti.Name = "gbBaglanti";
            this.gbBaglanti.Size = new System.Drawing.Size(400, 215);
            this.gbBaglanti.TabIndex = 0;
            this.gbBaglanti.TabStop = false;
            this.gbBaglanti.Text = "POS Bağlantı Ayarları";
            
            // lblPosTip
            this.lblPosTip.Location = new System.Drawing.Point(10, 25);
            this.lblPosTip.Name = "lblPosTip";
            this.lblPosTip.Size = new System.Drawing.Size(100, 20);
            this.lblPosTip.Text = "POS Tipi:";
            
            // cmbPosTip
            this.cmbPosTip.Location = new System.Drawing.Point(120, 22);
            this.cmbPosTip.Name = "cmbPosTip";
            this.cmbPosTip.Size = new System.Drawing.Size(250, 21);
            this.cmbPosTip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            
            // lblDeviceId
            this.lblDeviceId.Location = new System.Drawing.Point(10, 55);
            this.lblDeviceId.Name = "lblDeviceId";
            this.lblDeviceId.Size = new System.Drawing.Size(100, 20);
            this.lblDeviceId.Text = "Device ID (CID):";
            
            // txtDeviceId
            this.txtDeviceId.Location = new System.Drawing.Point(120, 52);
            this.txtDeviceId.Name = "txtDeviceId";
            this.txtDeviceId.Size = new System.Drawing.Size(250, 20);
            this.txtDeviceId.Text = "FT30030833"; // Örnek
            
            // lblPassword
            this.lblPassword.Location = new System.Drawing.Point(10, 85);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(100, 20);
            this.lblPassword.Text = "Password:";
            
            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(120, 82);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(250, 20);
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Text = "123456"; // Örnek
            
            // lblApiUrl
            this.lblApiUrl.Location = new System.Drawing.Point(10, 115);
            this.lblApiUrl.Name = "lblApiUrl";
            this.lblApiUrl.Size = new System.Drawing.Size(100, 20);
            this.lblApiUrl.Text = "API URL:";
            
            // txtApiUrl
            this.txtApiUrl.Location = new System.Drawing.Point(120, 112);
            this.txtApiUrl.Name = "txtApiUrl";
            this.txtApiUrl.Size = new System.Drawing.Size(250, 20);
            this.txtApiUrl.Text = "https://hugin.bukkasoft.com/hugintps/TPSService";
            
            // btnBaglan
            this.btnBaglan.Location = new System.Drawing.Point(120, 145);
            this.btnBaglan.Name = "btnBaglan";
            this.btnBaglan.Size = new System.Drawing.Size(150, 30);
            this.btnBaglan.Text = "Bağlan";
            this.btnBaglan.Click += new System.EventHandler(this.btnBaglan_Click);
            
            // btnTemizle
            this.btnTemizle.Location = new System.Drawing.Point(10, 178);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(380, 28);
            this.btnTemizle.Text = "Bekleyen Sepetleri Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            
            // lblDurum
            this.lblDurum.Location = new System.Drawing.Point(12, 235);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(400, 20);
            this.lblDurum.Text = "Bağlantı bekleniyor...";
            this.lblDurum.ForeColor = System.Drawing.Color.Blue;
            
            // gbTest
            this.gbTest.Controls.Add(this.lblAdisyon);
            this.gbTest.Controls.Add(this.cmbAdisyon);
            this.gbTest.Controls.Add(this.btnTestAdisyon);
            this.gbTest.Controls.Add(this.lblOdemeTutar);
            this.gbTest.Controls.Add(this.txtOdemeTutar);
            this.gbTest.Controls.Add(this.lblOdemeTip);
            this.gbTest.Controls.Add(this.cmbOdemeTip);
            this.gbTest.Controls.Add(this.btnTestOdeme);
            this.gbTest.Location = new System.Drawing.Point(12, 265);
            this.gbTest.Name = "gbTest";
            this.gbTest.Size = new System.Drawing.Size(400, 200);
            this.gbTest.TabIndex = 1;
            this.gbTest.TabStop = false;
            this.gbTest.Text = "Test İşlemleri";
            
            // lblAdisyon
            this.lblAdisyon.Location = new System.Drawing.Point(10, 25);
            this.lblAdisyon.Name = "lblAdisyon";
            this.lblAdisyon.Size = new System.Drawing.Size(100, 20);
            this.lblAdisyon.Text = "Adisyon No:";
            
            // cmbAdisyon
            this.cmbAdisyon.Location = new System.Drawing.Point(120, 22);
            this.cmbAdisyon.Name = "cmbAdisyon";
            this.cmbAdisyon.Size = new System.Drawing.Size(250, 21);
            
            // btnTestAdisyon
            this.btnTestAdisyon.Location = new System.Drawing.Point(120, 55);
            this.btnTestAdisyon.Name = "btnTestAdisyon";
            this.btnTestAdisyon.Size = new System.Drawing.Size(150, 30);
            this.btnTestAdisyon.Text = "Tam Adisyon Gönder";
            this.btnTestAdisyon.Enabled = false;
            this.btnTestAdisyon.Click += new System.EventHandler(this.btnTestAdisyon_Click);
            
            // lblOdemeTutar
            this.lblOdemeTutar.Location = new System.Drawing.Point(10, 95);
            this.lblOdemeTutar.Name = "lblOdemeTutar";
            this.lblOdemeTutar.Size = new System.Drawing.Size(100, 20);
            this.lblOdemeTutar.Text = "Ödeme Tutarı:";
            
            // txtOdemeTutar
            this.txtOdemeTutar.Location = new System.Drawing.Point(120, 92);
            this.txtOdemeTutar.Name = "txtOdemeTutar";
            this.txtOdemeTutar.Size = new System.Drawing.Size(100, 20);
            
            // lblOdemeTip
            this.lblOdemeTip.Location = new System.Drawing.Point(10, 125);
            this.lblOdemeTip.Name = "lblOdemeTip";
            this.lblOdemeTip.Size = new System.Drawing.Size(100, 20);
            this.lblOdemeTip.Text = "Ödeme Tipi:";
            
            // cmbOdemeTip
            this.cmbOdemeTip.Location = new System.Drawing.Point(120, 122);
            this.cmbOdemeTip.Name = "cmbOdemeTip";
            this.cmbOdemeTip.Size = new System.Drawing.Size(150, 21);
            this.cmbOdemeTip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            
            // btnTestOdeme
            this.btnTestOdeme.Location = new System.Drawing.Point(120, 155);
            this.btnTestOdeme.Name = "btnTestOdeme";
            this.btnTestOdeme.Size = new System.Drawing.Size(150, 30);
            this.btnTestOdeme.Text = "Parça Parça Ödeme Gönder";
            this.btnTestOdeme.Enabled = false;
            this.btnTestOdeme.Click += new System.EventHandler(this.btnTestOdeme_Click);
            
            // gbRapor
            this.gbRapor.Controls.Add(this.btnFisKesilmeyenler);
            this.gbRapor.Controls.Add(this.btnXRaporuKarsilastir);
            this.gbRapor.Controls.Add(this.lblPosFisSayisi);
            this.gbRapor.Controls.Add(this.txtPosFisSayisi);
            this.gbRapor.Controls.Add(this.dtpBaslangic);
            this.gbRapor.Controls.Add(this.dtpBitis);
            this.gbRapor.Controls.Add(this.lblBaslangic);
            this.gbRapor.Controls.Add(this.lblBitis);
            this.gbRapor.Location = new System.Drawing.Point(430, 12);
            this.gbRapor.Name = "gbRapor";
            this.gbRapor.Size = new System.Drawing.Size(400, 200);
            this.gbRapor.TabIndex = 2;
            this.gbRapor.TabStop = false;
            this.gbRapor.Text = "Raporlar";
            
            // btnFisKesilmeyenler
            this.btnFisKesilmeyenler.Location = new System.Drawing.Point(10, 25);
            this.btnFisKesilmeyenler.Name = "btnFisKesilmeyenler";
            this.btnFisKesilmeyenler.Size = new System.Drawing.Size(180, 30);
            this.btnFisKesilmeyenler.Text = "Fiş Kesilmemiş Ödemeler";
            this.btnFisKesilmeyenler.Click += new System.EventHandler(this.btnFisKesilmeyenler_Click);
            
            // lblBaslangic
            this.lblBaslangic.Location = new System.Drawing.Point(10, 65);
            this.lblBaslangic.Name = "lblBaslangic";
            this.lblBaslangic.Size = new System.Drawing.Size(80, 20);
            this.lblBaslangic.Text = "Başlangıç:";
            
            // dtpBaslangic
            this.dtpBaslangic.Location = new System.Drawing.Point(100, 62);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(150, 20);
            this.dtpBaslangic.Value = System.DateTime.Today;
            
            // lblBitis
            this.lblBitis.Location = new System.Drawing.Point(10, 95);
            this.lblBitis.Name = "lblBitis";
            this.lblBitis.Size = new System.Drawing.Size(80, 20);
            this.lblBitis.Text = "Bitiş:";
            
            // dtpBitis
            this.dtpBitis.Location = new System.Drawing.Point(100, 92);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(150, 20);
            this.dtpBitis.Value = System.DateTime.Today;
            
            // lblPosFisSayisi
            this.lblPosFisSayisi.Location = new System.Drawing.Point(10, 125);
            this.lblPosFisSayisi.Name = "lblPosFisSayisi";
            this.lblPosFisSayisi.Size = new System.Drawing.Size(100, 20);
            this.lblPosFisSayisi.Text = "POS Fiş Sayısı:";
            
            // txtPosFisSayisi
            this.txtPosFisSayisi.Location = new System.Drawing.Point(120, 122);
            this.txtPosFisSayisi.Name = "txtPosFisSayisi";
            this.txtPosFisSayisi.Size = new System.Drawing.Size(100, 20);
            
            // btnXRaporuKarsilastir
            this.btnXRaporuKarsilastir.Location = new System.Drawing.Point(10, 155);
            this.btnXRaporuKarsilastir.Name = "btnXRaporuKarsilastir";
            this.btnXRaporuKarsilastir.Size = new System.Drawing.Size(180, 30);
            this.btnXRaporuKarsilastir.Text = "X Raporu Karşılaştır";
            this.btnXRaporuKarsilastir.Click += new System.EventHandler(this.btnXRaporuKarsilastir_Click);
            
            // txtSonuc
            this.txtSonuc.Location = new System.Drawing.Point(430, 265);
            this.txtSonuc.Multiline = true;
            this.txtSonuc.Name = "txtSonuc";
            this.txtSonuc.ReadOnly = true;
            this.txtSonuc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSonuc.Size = new System.Drawing.Size(400, 200);
            
            // dgvSonuc
            this.dgvSonuc.Location = new System.Drawing.Point(12, 485);
            this.dgvSonuc.Name = "dgvSonuc";
            this.dgvSonuc.Size = new System.Drawing.Size(818, 200);
            this.dgvSonuc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSonuc.ReadOnly = true;
            
            // Form
            this.ClientSize = new System.Drawing.Size(850, 705);
            this.Controls.Add(this.gbBaglanti);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.gbTest);
            this.Controls.Add(this.gbRapor);
            this.Controls.Add(this.txtSonuc);
            this.Controls.Add(this.dgvSonuc);
            this.Text = "POS Entegrasyon Test Formu";
            this.Load += new System.EventHandler(this.frmPosTest_Load);
            
            this.gbBaglanti.ResumeLayout(false);
            this.gbTest.ResumeLayout(false);
            this.gbRapor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSonuc)).EndInit();
            this.ResumeLayout(false);
        }
    }
}


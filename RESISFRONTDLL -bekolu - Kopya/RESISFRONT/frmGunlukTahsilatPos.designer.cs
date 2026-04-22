namespace RESISFRONT
{
    partial class frmGunlukTahsilatPos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGunlukTahsilatPos));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbTarihSec = new System.Windows.Forms.ComboBox();
            this.chkPaket = new System.Windows.Forms.CheckBox();
            this.chkHizli = new System.Windows.Forms.CheckBox();
            this.txtkatAdi = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.pnKurye = new System.Windows.Forms.Panel();
            this.cmbKurye = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbKasiyer = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpSaat2 = new System.Windows.Forms.DateTimePicker();
            this.dtpSaat1 = new System.Windows.Forms.DateTimePicker();
            this.dtpTarih2 = new System.Windows.Forms.DateTimePicker();
            this.dtpTarih1 = new System.Windows.Forms.DateTimePicker();
            this.cmbOdemeSekli = new System.Windows.Forms.ComboBox();
            this.cmbIslemTip = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnKapat = new System.Windows.Forms.Button();
            this.btnRaporla = new System.Windows.Forms.Button();
            this.sqlCon = new System.Data.SqlClient.SqlConnection();
            this.sqlCmd = new System.Data.SqlClient.SqlCommand();
            this.sqlAdp = new System.Data.SqlClient.SqlDataAdapter();
            this.dsRapor = new System.Data.DataSet();
            this.raporTbl = new System.Data.DataTable();
            this.dataColumn1 = new System.Data.DataColumn();
            this.dataColumn2 = new System.Data.DataColumn();
            this.dataColumn3 = new System.Data.DataColumn();
            this.dataColumn4 = new System.Data.DataColumn();
            this.dataColumn5 = new System.Data.DataColumn();
            this.dataColumn6 = new System.Data.DataColumn();
            this.dataColumn7 = new System.Data.DataColumn();
            this.dataColumn8 = new System.Data.DataColumn();
            this.dataColumn9 = new System.Data.DataColumn();
            this.dataColumn10 = new System.Data.DataColumn();
            this.dataColumn11 = new System.Data.DataColumn();
            this.chkIndirim = new System.Windows.Forms.CheckBox();
            this.groupBox1.SuspendLayout();
            this.pnKurye.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dsRapor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.raporTbl)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.cmbTarihSec);
            this.groupBox1.Controls.Add(this.chkPaket);
            this.groupBox1.Controls.Add(this.chkHizli);
            this.groupBox1.Controls.Add(this.txtkatAdi);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.pnKurye);
            this.groupBox1.Controls.Add(this.cmbKasiyer);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.dtpSaat2);
            this.groupBox1.Controls.Add(this.dtpSaat1);
            this.groupBox1.Controls.Add(this.dtpTarih2);
            this.groupBox1.Controls.Add(this.dtpTarih1);
            this.groupBox1.Controls.Add(this.cmbOdemeSekli);
            this.groupBox1.Controls.Add(this.cmbIslemTip);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(449, 327);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "ARAMA KRİTERLERİ";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(62, 175);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(322, 13);
            this.label11.TabIndex = 84;
            this.label11.Text = "Tarih Kriterinde İşlem Kapanış Tarihi Baz Alınmaktadır.";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(130, 196);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(0, 13);
            this.label10.TabIndex = 71;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(132, 144);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(0, 13);
            this.label9.TabIndex = 70;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(17, 45);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(75, 13);
            this.label8.TabIndex = 69;
            this.label8.Text = "Tarih Kriteri";
            this.label8.Visible = false;
            // 
            // cmbTarihSec
            // 
            this.cmbTarihSec.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTarihSec.FormattingEnabled = true;
            this.cmbTarihSec.Location = new System.Drawing.Point(121, 40);
            this.cmbTarihSec.Name = "cmbTarihSec";
            this.cmbTarihSec.Size = new System.Drawing.Size(309, 21);
            this.cmbTarihSec.TabIndex = 68;
            this.cmbTarihSec.Visible = false;
            this.cmbTarihSec.SelectedIndexChanged += new System.EventHandler(this.cmbTarihSec_SelectedIndexChanged);
            // 
            // chkPaket
            // 
            this.chkPaket.AutoSize = true;
            this.chkPaket.Location = new System.Drawing.Point(218, 302);
            this.chkPaket.Name = "chkPaket";
            this.chkPaket.Size = new System.Drawing.Size(131, 17);
            this.chkPaket.TabIndex = 18;
            this.chkPaket.Text = "Paket Servis Hariç";
            this.chkPaket.UseVisualStyleBackColor = true;
            this.chkPaket.Visible = false;
            // 
            // chkHizli
            // 
            this.chkHizli.AutoSize = true;
            this.chkHizli.Location = new System.Drawing.Point(65, 302);
            this.chkHizli.Name = "chkHizli";
            this.chkHizli.Size = new System.Drawing.Size(114, 17);
            this.chkHizli.TabIndex = 17;
            this.chkHizli.Text = "Hızlı Şatış Hariç";
            this.chkHizli.UseVisualStyleBackColor = true;
            this.chkHizli.Visible = false;
            // 
            // txtkatAdi
            // 
            this.txtkatAdi.Location = new System.Drawing.Point(182, 432);
            this.txtkatAdi.Name = "txtkatAdi";
            this.txtkatAdi.Size = new System.Drawing.Size(182, 21);
            this.txtkatAdi.TabIndex = 16;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(26, 175);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(0, 13);
            this.label7.TabIndex = 15;
            this.label7.Visible = false;
            // 
            // pnKurye
            // 
            this.pnKurye.Controls.Add(this.cmbKurye);
            this.pnKurye.Controls.Add(this.label6);
            this.pnKurye.Location = new System.Drawing.Point(376, 272);
            this.pnKurye.Name = "pnKurye";
            this.pnKurye.Size = new System.Drawing.Size(10, 30);
            this.pnKurye.TabIndex = 14;
            this.pnKurye.Visible = false;
            // 
            // cmbKurye
            // 
            this.cmbKurye.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKurye.FormattingEnabled = true;
            this.cmbKurye.Location = new System.Drawing.Point(136, 3);
            this.cmbKurye.Name = "cmbKurye";
            this.cmbKurye.Size = new System.Drawing.Size(182, 21);
            this.cmbKurye.TabIndex = 13;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(17, 7);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(45, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "KURYE";
            // 
            // cmbKasiyer
            // 
            this.cmbKasiyer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKasiyer.FormattingEnabled = true;
            this.cmbKasiyer.Location = new System.Drawing.Point(182, 245);
            this.cmbKasiyer.Name = "cmbKasiyer";
            this.cmbKasiyer.Size = new System.Drawing.Size(182, 21);
            this.cmbKasiyer.TabIndex = 11;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(62, 249);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "KASİYER";
            // 
            // dtpSaat2
            // 
            this.dtpSaat2.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpSaat2.Location = new System.Drawing.Point(282, 144);
            this.dtpSaat2.Name = "dtpSaat2";
            this.dtpSaat2.ShowUpDown = true;
            this.dtpSaat2.Size = new System.Drawing.Size(82, 21);
            this.dtpSaat2.TabIndex = 9;
            // 
            // dtpSaat1
            // 
            this.dtpSaat1.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpSaat1.Location = new System.Drawing.Point(282, 115);
            this.dtpSaat1.Name = "dtpSaat1";
            this.dtpSaat1.ShowUpDown = true;
            this.dtpSaat1.Size = new System.Drawing.Size(82, 21);
            this.dtpSaat1.TabIndex = 8;
            // 
            // dtpTarih2
            // 
            this.dtpTarih2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTarih2.Location = new System.Drawing.Point(182, 144);
            this.dtpTarih2.Name = "dtpTarih2";
            this.dtpTarih2.Size = new System.Drawing.Size(94, 21);
            this.dtpTarih2.TabIndex = 7;
            // 
            // dtpTarih1
            // 
            this.dtpTarih1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTarih1.Location = new System.Drawing.Point(182, 115);
            this.dtpTarih1.Name = "dtpTarih1";
            this.dtpTarih1.Size = new System.Drawing.Size(94, 21);
            this.dtpTarih1.TabIndex = 6;
            // 
            // cmbOdemeSekli
            // 
            this.cmbOdemeSekli.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOdemeSekli.FormattingEnabled = true;
            this.cmbOdemeSekli.Items.AddRange(new object[] {
            "TÜMÜ",
            "ÖDENMEZ",
            "NAKİT",
            "KREDİ KARTI",
            "YEMEK ÇEKİ",
            "AÇIK HESAP"});
            this.cmbOdemeSekli.Location = new System.Drawing.Point(182, 218);
            this.cmbOdemeSekli.Name = "cmbOdemeSekli";
            this.cmbOdemeSekli.Size = new System.Drawing.Size(182, 21);
            this.cmbOdemeSekli.TabIndex = 5;
            // 
            // cmbIslemTip
            // 
            this.cmbIslemTip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIslemTip.FormattingEnabled = true;
            this.cmbIslemTip.Items.AddRange(new object[] {
            "TÜMÜ",
            "MASA SİPARİŞ",
            "HIZLI SATIŞ",
            "PAKET SERVİS"});
            this.cmbIslemTip.Location = new System.Drawing.Point(182, 85);
            this.cmbIslemTip.Name = "cmbIslemTip";
            this.cmbIslemTip.Size = new System.Drawing.Size(182, 21);
            this.cmbIslemTip.TabIndex = 4;
            this.cmbIslemTip.SelectedIndexChanged += new System.EventHandler(this.cmbIslemTip_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(62, 222);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "ÖDEME ŞEKLİ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(62, 146);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "BİTİŞ TARİHİ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(62, 117);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "BAŞLAMA TARİHİ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(62, 88);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "İŞLEM TİPİ";
            // 
            // btnKapat
            // 
            this.btnKapat.BackColor = System.Drawing.Color.Gray;
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.ForeColor = System.Drawing.Color.White;
            this.btnKapat.Location = new System.Drawing.Point(356, 376);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(105, 38);
            this.btnKapat.TabIndex = 12;
            this.btnKapat.Text = "KAPAT (ESC)";
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // btnRaporla
            // 
            this.btnRaporla.BackColor = System.Drawing.Color.Gray;
            this.btnRaporla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporla.ForeColor = System.Drawing.Color.White;
            this.btnRaporla.Location = new System.Drawing.Point(245, 376);
            this.btnRaporla.Name = "btnRaporla";
            this.btnRaporla.Size = new System.Drawing.Size(105, 38);
            this.btnRaporla.TabIndex = 11;
            this.btnRaporla.Text = "RAPORLA (F1)";
            this.btnRaporla.UseVisualStyleBackColor = false;
            this.btnRaporla.Click += new System.EventHandler(this.btnRaporla_Click);
            // 
            // sqlCon
            // 
            this.sqlCon.ConnectionString = "server=localhost";
            this.sqlCon.FireInfoMessageEventOnUserErrors = false;
            // 
            // sqlCmd
            // 
            this.sqlCmd.CommandTimeout = 0;
            this.sqlCmd.Connection = this.sqlCon;
            // 
            // sqlAdp
            // 
            this.sqlAdp.SelectCommand = this.sqlCmd;
            // 
            // dsRapor
            // 
            this.dsRapor.DataSetName = "NewDataSet";
            this.dsRapor.Tables.AddRange(new System.Data.DataTable[] {
            this.raporTbl});
            // 
            // raporTbl
            // 
            this.raporTbl.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn1,
            this.dataColumn2,
            this.dataColumn3,
            this.dataColumn4,
            this.dataColumn5,
            this.dataColumn6,
            this.dataColumn7,
            this.dataColumn8,
            this.dataColumn9,
            this.dataColumn10,
            this.dataColumn11});
            this.raporTbl.TableName = "raporTbl";
            // 
            // dataColumn1
            // 
            this.dataColumn1.ColumnName = "id";
            // 
            // dataColumn2
            // 
            this.dataColumn2.ColumnName = "adisyonNo";
            this.dataColumn2.DataType = typeof(long);
            // 
            // dataColumn3
            // 
            this.dataColumn3.ColumnName = "acilisTarih";
            // 
            // dataColumn4
            // 
            this.dataColumn4.ColumnName = "kapanisTarih";
            // 
            // dataColumn5
            // 
            this.dataColumn5.ColumnName = "masa";
            // 
            // dataColumn6
            // 
            this.dataColumn6.ColumnName = "garson";
            // 
            // dataColumn7
            // 
            this.dataColumn7.ColumnName = "odemeTip";
            // 
            // dataColumn8
            // 
            this.dataColumn8.ColumnName = "sipTutar";
            this.dataColumn8.DataType = typeof(double);
            this.dataColumn8.DefaultValue = 0;
            // 
            // dataColumn9
            // 
            this.dataColumn9.ColumnName = "indTutar";
            this.dataColumn9.DataType = typeof(double);
            this.dataColumn9.DefaultValue = 0;
            // 
            // dataColumn10
            // 
            this.dataColumn10.ColumnName = "odemeTutar";
            this.dataColumn10.DataType = typeof(double);
            this.dataColumn10.DefaultValue = 0;
            // 
            // dataColumn11
            // 
            this.dataColumn11.ColumnName = "islemTip";
            // 
            // chkIndirim
            // 
            this.chkIndirim.AutoSize = true;
            this.chkIndirim.Location = new System.Drawing.Point(12, 388);
            this.chkIndirim.Name = "chkIndirim";
            this.chkIndirim.Size = new System.Drawing.Size(130, 17);
            this.chkIndirim.TabIndex = 15;
            this.chkIndirim.Text = "İndirimler Dahildir";
            this.chkIndirim.UseVisualStyleBackColor = true;
            this.chkIndirim.Visible = false;
            // 
            // frmGunlukTahsilatPos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(473, 426);
            this.Controls.Add(this.chkIndirim);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.btnRaporla);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmGunlukTahsilatPos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GÜNLÜK TAHSİLAT RAPORU (POS FORMAT)";
            this.Load += new System.EventHandler(this.frmGunlukTahsilat_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmGunlukTahsilat_FormClosing);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.pnKurye.ResumeLayout(false);
            this.pnKurye.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dsRapor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.raporTbl)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cmbOdemeSekli;
        private System.Windows.Forms.ComboBox cmbIslemTip;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnKapat;
        private System.Data.SqlClient.SqlConnection sqlCon;
        private System.Data.SqlClient.SqlCommand sqlCmd;
        private System.Data.SqlClient.SqlDataAdapter sqlAdp;
        private System.Data.DataSet dsRapor;
        private System.Data.DataTable raporTbl;
        private System.Data.DataColumn dataColumn1;
        private System.Data.DataColumn dataColumn2;
        private System.Data.DataColumn dataColumn3;
        private System.Data.DataColumn dataColumn4;
        private System.Data.DataColumn dataColumn5;
        private System.Data.DataColumn dataColumn6;
        private System.Data.DataColumn dataColumn7;
        private System.Data.DataColumn dataColumn8;
        private System.Data.DataColumn dataColumn9;
        private System.Data.DataColumn dataColumn10;
        private System.Data.DataColumn dataColumn11;
        private System.Windows.Forms.ComboBox cmbKasiyer;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel pnKurye;
        private System.Windows.Forms.ComboBox cmbKurye;
        private System.Windows.Forms.Label label6;
        public System.Windows.Forms.DateTimePicker dtpSaat2;
        public System.Windows.Forms.DateTimePicker dtpSaat1;
        public System.Windows.Forms.DateTimePicker dtpTarih2;
        public System.Windows.Forms.DateTimePicker dtpTarih1;
        public System.Windows.Forms.Button btnRaporla;
        private System.Windows.Forms.CheckBox chkIndirim;
        private System.Windows.Forms.TextBox txtkatAdi;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckBox chkPaket;
        private System.Windows.Forms.CheckBox chkHizli;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmbTarihSec;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label11;
    }
}
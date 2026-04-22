namespace RESISFRONT
{
    partial class frmAdisyonSec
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAdisyonSec));
            this.panel1 = new System.Windows.Forms.Panel();
            this.PnlYazarKasa = new System.Windows.Forms.Panel();
            this.btnYazarkasaKaldir = new System.Windows.Forms.Button();
            this.CboYazarKasa = new System.Windows.Forms.ComboBox();
            this.radioCek = new System.Windows.Forms.RadioButton();
            this.btn_uyeadisyon = new System.Windows.Forms.Button();
            this.btnResmi = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnMusteri = new System.Windows.Forms.Button();
            this.btnOdemeBilgileri = new System.Windows.Forms.Button();
            this.lblEuro = new System.Windows.Forms.Label();
            this.lblDolar = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTnmId = new System.Windows.Forms.Label();
            this.btnindirimsiz = new System.Windows.Forms.Button();
            this.btnIndirim2 = new System.Windows.Forms.Button();
            this.btnIndirim1 = new System.Windows.Forms.Button();
            this.ds1 = new System.Data.DataSet();
            this.tbl_adisyon_dizayn = new System.Data.DataTable();
            this.dataColumn1 = new System.Data.DataColumn();
            this.dataColumn2 = new System.Data.DataColumn();
            this.dataColumn3 = new System.Data.DataColumn();
            this.sqlCon = new System.Data.SqlClient.SqlConnection();
            this.sqlAdp = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlCom = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
            this.printDocument2 = new System.Drawing.Printing.PrintDocument();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printDocument5 = new System.Drawing.Printing.PrintDocument();
            this.printDocument3 = new System.Drawing.Printing.PrintDocument();
            this.panel1.SuspendLayout();
            this.PnlYazarKasa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ds1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbl_adisyon_dizayn)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.AccessibleName = "ADISYON_SECINIZ";
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.PnlYazarKasa);
            this.panel1.Controls.Add(this.btn_uyeadisyon);
            this.panel1.Controls.Add(this.btnResmi);
            this.panel1.Controls.Add(this.btnCikis);
            this.panel1.Controls.Add(this.btnMusteri);
            this.panel1.Controls.Add(this.btnOdemeBilgileri);
            this.panel1.Controls.Add(this.lblEuro);
            this.panel1.Controls.Add(this.lblDolar);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lblTnmId);
            this.panel1.Controls.Add(this.btnindirimsiz);
            this.panel1.Controls.Add(this.btnIndirim2);
            this.panel1.Controls.Add(this.btnIndirim1);
            this.panel1.Location = new System.Drawing.Point(-6, -28);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(533, 745);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // PnlYazarKasa
            // 
            this.PnlYazarKasa.Controls.Add(this.btnYazarkasaKaldir);
            this.PnlYazarKasa.Controls.Add(this.CboYazarKasa);
            this.PnlYazarKasa.Controls.Add(this.radioCek);
            this.PnlYazarKasa.Location = new System.Drawing.Point(18, 573);
            this.PnlYazarKasa.Name = "PnlYazarKasa";
            this.PnlYazarKasa.Size = new System.Drawing.Size(501, 112);
            this.PnlYazarKasa.TabIndex = 49;
            this.PnlYazarKasa.Visible = false;
            // 
            // btnYazarkasaKaldir
            // 
            this.btnYazarkasaKaldir.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYazarkasaKaldir.Location = new System.Drawing.Point(9, 54);
            this.btnYazarkasaKaldir.Name = "btnYazarkasaKaldir";
            this.btnYazarkasaKaldir.Size = new System.Drawing.Size(483, 50);
            this.btnYazarkasaKaldir.TabIndex = 51;
            this.btnYazarkasaKaldir.Text = "Yazarkasadan Kaldır";
            this.btnYazarkasaKaldir.UseVisualStyleBackColor = true;
            this.btnYazarkasaKaldir.Visible = false;
            this.btnYazarkasaKaldir.Click += new System.EventHandler(this.btnYazarkasaKaldir_Click);
            // 
            // CboYazarKasa
            // 
            this.CboYazarKasa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboYazarKasa.Font = new System.Drawing.Font("Verdana", 22F, System.Drawing.FontStyle.Bold);
            this.CboYazarKasa.FormattingEnabled = true;
            this.CboYazarKasa.Location = new System.Drawing.Point(196, 7);
            this.CboYazarKasa.Name = "CboYazarKasa";
            this.CboYazarKasa.Size = new System.Drawing.Size(302, 46);
            this.CboYazarKasa.TabIndex = 48;
            this.CboYazarKasa.SelectedIndexChanged += new System.EventHandler(this.CboYazarKasa_SelectedIndexChanged);
            // 
            // radioCek
            // 
            this.radioCek.AccessibleName = "";
            this.radioCek.Appearance = System.Windows.Forms.Appearance.Button;
            this.radioCek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radioCek.Font = new System.Drawing.Font("Verdana", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.radioCek.Location = new System.Drawing.Point(9, 17);
            this.radioCek.Name = "radioCek";
            this.radioCek.Size = new System.Drawing.Size(181, 30);
            this.radioCek.TabIndex = 47;
            this.radioCek.Text = "YAZAR KASA ";
            this.radioCek.CheckedChanged += new System.EventHandler(this.radioCek_CheckedChanged);
            this.radioCek.Click += new System.EventHandler(this.radioCek_Click);
            // 
            // btn_uyeadisyon
            // 
            this.btn_uyeadisyon.AccessibleName = "";
            this.btn_uyeadisyon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_uyeadisyon.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_uyeadisyon.ForeColor = System.Drawing.Color.LightGray;
            this.btn_uyeadisyon.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btn_uyeadisyon.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_uyeadisyon.Location = new System.Drawing.Point(282, 339);
            this.btn_uyeadisyon.Name = "btn_uyeadisyon";
            this.btn_uyeadisyon.Size = new System.Drawing.Size(239, 105);
            this.btn_uyeadisyon.TabIndex = 13;
            this.btn_uyeadisyon.Text = "ÜYE ADİSYON";
            this.btn_uyeadisyon.UseVisualStyleBackColor = false;
            this.btn_uyeadisyon.Click += new System.EventHandler(this.btn_uyeadisyon_Click);
            // 
            // btnResmi
            // 
            this.btnResmi.AccessibleName = "RESMI_ADISYON";
            this.btnResmi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnResmi.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnResmi.ForeColor = System.Drawing.Color.LightGray;
            this.btnResmi.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnResmi.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnResmi.Location = new System.Drawing.Point(18, 339);
            this.btnResmi.Name = "btnResmi";
            this.btnResmi.Size = new System.Drawing.Size(239, 105);
            this.btnResmi.TabIndex = 12;
            this.btnResmi.Text = "RESMİ ADİSYON";
            this.btnResmi.UseVisualStyleBackColor = false;
            this.btnResmi.Click += new System.EventHandler(this.btnResmi_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.AccessibleName = "CIKIS";
            this.btnCikis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCikis.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikis.ForeColor = System.Drawing.Color.LightGray;
            this.btnCikis.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnCikis.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnCikis.Location = new System.Drawing.Point(18, 462);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(501, 105);
            this.btnCikis.TabIndex = 10;
            this.btnCikis.Text = "ÇIKIŞ";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click_3);
            // 
            // btnMusteri
            // 
            this.btnMusteri.AccessibleName = "MUSTERI_SEC";
            this.btnMusteri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnMusteri.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMusteri.ForeColor = System.Drawing.Color.LightGray;
            this.btnMusteri.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnMusteri.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnMusteri.Location = new System.Drawing.Point(281, 40);
            this.btnMusteri.Name = "btnMusteri";
            this.btnMusteri.Size = new System.Drawing.Size(238, 127);
            this.btnMusteri.TabIndex = 8;
            this.btnMusteri.Text = "MÜŞTERİ SEÇ";
            this.btnMusteri.UseVisualStyleBackColor = false;
            this.btnMusteri.Click += new System.EventHandler(this.btnMusteri_Click);
            // 
            // btnOdemeBilgileri
            // 
            this.btnOdemeBilgileri.AccessibleName = "";
            this.btnOdemeBilgileri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnOdemeBilgileri.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOdemeBilgileri.ForeColor = System.Drawing.Color.White;
            this.btnOdemeBilgileri.Location = new System.Drawing.Point(18, 692);
            this.btnOdemeBilgileri.Name = "btnOdemeBilgileri";
            this.btnOdemeBilgileri.Size = new System.Drawing.Size(501, 50);
            this.btnOdemeBilgileri.TabIndex = 50;
            this.btnOdemeBilgileri.Text = "YAZARKASA ÖDEME BİLGİSİ";
            this.btnOdemeBilgileri.UseVisualStyleBackColor = false;
            this.btnOdemeBilgileri.Click += new System.EventHandler(this.btnOdemeBilgileri_Click);
            // 
            // lblEuro
            // 
            this.lblEuro.AutoSize = true;
            this.lblEuro.Location = new System.Drawing.Point(397, 323);
            this.lblEuro.Name = "lblEuro";
            this.lblEuro.Size = new System.Drawing.Size(10, 13);
            this.lblEuro.TabIndex = 7;
            this.lblEuro.Text = " ";
            this.lblEuro.Visible = false;
            // 
            // lblDolar
            // 
            this.lblDolar.AutoSize = true;
            this.lblDolar.Location = new System.Drawing.Point(278, 323);
            this.lblDolar.Name = "lblDolar";
            this.lblDolar.Size = new System.Drawing.Size(0, 13);
            this.lblDolar.TabIndex = 6;
            this.lblDolar.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(256, 175);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "label1";
            this.label1.Visible = false;
            // 
            // lblTnmId
            // 
            this.lblTnmId.AutoSize = true;
            this.lblTnmId.Location = new System.Drawing.Point(265, 154);
            this.lblTnmId.Name = "lblTnmId";
            this.lblTnmId.Size = new System.Drawing.Size(0, 13);
            this.lblTnmId.TabIndex = 3;
            this.lblTnmId.Visible = false;
            // 
            // btnindirimsiz
            // 
            this.btnindirimsiz.AccessibleName = "";
            this.btnindirimsiz.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnindirimsiz.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnindirimsiz.ForeColor = System.Drawing.Color.LightGray;
            this.btnindirimsiz.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnindirimsiz.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnindirimsiz.Location = new System.Drawing.Point(20, 45);
            this.btnindirimsiz.Name = "btnindirimsiz";
            this.btnindirimsiz.Size = new System.Drawing.Size(239, 127);
            this.btnindirimsiz.TabIndex = 2;
            this.btnindirimsiz.Text = "ADİSYON 1";
            this.btnindirimsiz.UseVisualStyleBackColor = false;
            this.btnindirimsiz.Click += new System.EventHandler(this.btnindirimsiz_Click);
            // 
            // btnIndirim2
            // 
            this.btnIndirim2.AccessibleName = "";
            this.btnIndirim2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnIndirim2.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnIndirim2.ForeColor = System.Drawing.Color.LightGray;
            this.btnIndirim2.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnIndirim2.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnIndirim2.Location = new System.Drawing.Point(281, 193);
            this.btnIndirim2.Name = "btnIndirim2";
            this.btnIndirim2.Size = new System.Drawing.Size(238, 127);
            this.btnIndirim2.TabIndex = 1;
            this.btnIndirim2.Text = "ADİSYON 3";
            this.btnIndirim2.UseVisualStyleBackColor = false;
            this.btnIndirim2.Click += new System.EventHandler(this.btnIndirim2_Click);
            // 
            // btnIndirim1
            // 
            this.btnIndirim1.AccessibleName = "";
            this.btnIndirim1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnIndirim1.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnIndirim1.ForeColor = System.Drawing.Color.LightGray;
            this.btnIndirim1.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnIndirim1.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnIndirim1.Location = new System.Drawing.Point(18, 193);
            this.btnIndirim1.Name = "btnIndirim1";
            this.btnIndirim1.Size = new System.Drawing.Size(239, 129);
            this.btnIndirim1.TabIndex = 0;
            this.btnIndirim1.Text = "ADİSYON 2";
            this.btnIndirim1.UseVisualStyleBackColor = false;
            this.btnIndirim1.Click += new System.EventHandler(this.btnIndirim1_Click);
            // 
            // ds1
            // 
            this.ds1.DataSetName = "NewDataSet";
            this.ds1.Tables.AddRange(new System.Data.DataTable[] {
            this.tbl_adisyon_dizayn});
            // 
            // tbl_adisyon_dizayn
            // 
            this.tbl_adisyon_dizayn.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn1,
            this.dataColumn2,
            this.dataColumn3});
            this.tbl_adisyon_dizayn.TableName = "tbl_adisyon_dizayn";
            // 
            // dataColumn1
            // 
            this.dataColumn1.ColumnName = "tbl_adisyon_dizayn_id";
            // 
            // dataColumn2
            // 
            this.dataColumn2.ColumnName = "tbl_adisyon_ad";
            // 
            // dataColumn3
            // 
            this.dataColumn3.ColumnName = "tbl_adisyon_varsayilan";
            // 
            // sqlCon
            // 
            this.sqlCon.FireInfoMessageEventOnUserErrors = false;
            // 
            // sqlAdp
            // 
            this.sqlAdp.DeleteCommand = this.sqlCom;
            this.sqlAdp.InsertCommand = this.sqlCom;
            this.sqlAdp.SelectCommand = this.sqlCom;
            this.sqlAdp.UpdateCommand = this.sqlUpdateCommand1;
            // 
            // sqlCom
            // 
            this.sqlCom.Connection = this.sqlCon;
            // 
            // printDocument2
            // 
            this.printDocument2.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument2_PrintPage);
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // printDocument5
            // 
            this.printDocument5.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument5_PrintPage);
            // 
            // printDocument3
            // 
            this.printDocument3.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument3_PrintPage);
            // 
            // frmAdisyonSec
            // 
            this.AccessibleName = "AD�SYON MASA";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(536, 731);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAdisyonSec";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ADİSYON SEÇİNİZ";
            this.Load += new System.EventHandler(this.frmAdisyonSec_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.PnlYazarKasa.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ds1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbl_adisyon_dizayn)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnindirimsiz;
        private System.Windows.Forms.Button btnIndirim2;
        private System.Windows.Forms.Button btnIndirim1;
        private System.Data.DataSet ds1;
        private System.Data.DataTable tbl_adisyon_dizayn;
        private System.Data.DataColumn dataColumn1;
        private System.Data.DataColumn dataColumn2;
        private System.Data.DataColumn dataColumn3;
        private System.Data.SqlClient.SqlConnection sqlCon;
        private System.Data.SqlClient.SqlDataAdapter sqlAdp;
        private System.Data.SqlClient.SqlCommand sqlCom;
        private System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        private System.Drawing.Printing.PrintDocument printDocument2;
        private System.Windows.Forms.Label lblTnmId;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblEuro;
        private System.Windows.Forms.Label lblDolar;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Drawing.Printing.PrintDocument printDocument5;
        private System.Drawing.Printing.PrintDocument printDocument3;
        private System.Windows.Forms.Button btnMusteri;
        private System.Windows.Forms.Button btnOdemeBilgileri;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnResmi;
        private System.Windows.Forms.Button btn_uyeadisyon;
        private System.Windows.Forms.ComboBox CboYazarKasa;
        private System.Windows.Forms.RadioButton radioCek;
        private System.Windows.Forms.Panel PnlYazarKasa;
        private System.Windows.Forms.Button btnYazarkasaKaldir;
    }
}
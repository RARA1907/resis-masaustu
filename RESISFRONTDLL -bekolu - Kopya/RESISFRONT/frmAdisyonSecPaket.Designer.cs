namespace RESISFRONT
{
    partial class frmAdisyonSecPaket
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAdisyonSecPaket));
            this.sqlCon = new System.Data.SqlClient.SqlConnection();
            this.panel1 = new System.Windows.Forms.Panel();
            this.PnlYazarKasa = new System.Windows.Forms.Panel();
            this.btnYazarkasaKaldir = new System.Windows.Forms.Button();
            this.btnYazarkasaGonder = new System.Windows.Forms.Button();
            this.CboYazarKasa = new System.Windows.Forms.ComboBox();
            this.btnResmi = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdoKart = new System.Windows.Forms.RadioButton();
            this.rdoCek = new System.Windows.Forms.RadioButton();
            this.rdoNakit = new System.Windows.Forms.RadioButton();
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnMusteri = new System.Windows.Forms.Button();
            this.lblEuro = new System.Windows.Forms.Label();
            this.lblDolar = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTnmId = new System.Windows.Forms.Label();
            this.btnIndirimsiz = new System.Windows.Forms.Button();
            this.btnIndirim2 = new System.Windows.Forms.Button();
            this.btnIndirim1 = new System.Windows.Forms.Button();
            this.dataColumn3 = new System.Data.DataColumn();
            this.sqlAdp = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlCom = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
            this.dataColumn2 = new System.Data.DataColumn();
            this.printDocument5 = new System.Drawing.Printing.PrintDocument();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.dataColumn1 = new System.Data.DataColumn();
            this.printDocument2 = new System.Drawing.Printing.PrintDocument();
            this.tbl_adisyon_dizayn = new System.Data.DataTable();
            this.ds1 = new System.Data.DataSet();
            this.printDocument3 = new System.Drawing.Printing.PrintDocument();
            this.sqlCmd = new System.Data.SqlClient.SqlCommand();
            this.panel1.SuspendLayout();
            this.PnlYazarKasa.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbl_adisyon_dizayn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ds1)).BeginInit();
            this.SuspendLayout();
            // 
            // sqlCon
            // 
            this.sqlCon.FireInfoMessageEventOnUserErrors = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.PnlYazarKasa);
            this.panel1.Controls.Add(this.btnResmi);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.btnCikis);
            this.panel1.Controls.Add(this.btnMusteri);
            this.panel1.Controls.Add(this.lblEuro);
            this.panel1.Controls.Add(this.lblDolar);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lblTnmId);
            this.panel1.Controls.Add(this.btnIndirimsiz);
            this.panel1.Controls.Add(this.btnIndirim2);
            this.panel1.Controls.Add(this.btnIndirim1);
            this.panel1.Location = new System.Drawing.Point(-5, -25);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(539, 800);
            this.panel1.TabIndex = 1;
            // 
            // PnlYazarKasa
            // 
            this.PnlYazarKasa.Controls.Add(this.btnYazarkasaKaldir);
            this.PnlYazarKasa.Controls.Add(this.btnYazarkasaGonder);
            this.PnlYazarKasa.Controls.Add(this.CboYazarKasa);
            this.PnlYazarKasa.Location = new System.Drawing.Point(17, 520);
            this.PnlYazarKasa.Name = "PnlYazarKasa";
            this.PnlYazarKasa.Size = new System.Drawing.Size(501, 120);
            this.PnlYazarKasa.TabIndex = 50;
            this.PnlYazarKasa.Visible = false;
            // 
            // btnYazarkasaKaldir
            // 
            this.btnYazarkasaKaldir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnYazarkasaKaldir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYazarkasaKaldir.Font = new System.Drawing.Font("Verdana", 11F, System.Drawing.FontStyle.Bold);
            this.btnYazarkasaKaldir.ForeColor = System.Drawing.Color.White;
            this.btnYazarkasaKaldir.Location = new System.Drawing.Point(253, 58);
            this.btnYazarkasaKaldir.Name = "btnYazarkasaKaldir";
            this.btnYazarkasaKaldir.Size = new System.Drawing.Size(239, 50);
            this.btnYazarkasaKaldir.TabIndex = 2;
            this.btnYazarkasaKaldir.Text = "Yazarkasadan Kaldýr";
            this.btnYazarkasaKaldir.UseVisualStyleBackColor = false;
            this.btnYazarkasaKaldir.Visible = false;
            this.btnYazarkasaKaldir.Click += new System.EventHandler(this.btnYazarkasaKaldir_Click);
            // 
            // btnYazarkasaGonder
            // 
            this.btnYazarkasaGonder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnYazarkasaGonder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYazarkasaGonder.Font = new System.Drawing.Font("Verdana", 11F, System.Drawing.FontStyle.Bold);
            this.btnYazarkasaGonder.ForeColor = System.Drawing.Color.White;
            this.btnYazarkasaGonder.Location = new System.Drawing.Point(9, 58);
            this.btnYazarkasaGonder.Name = "btnYazarkasaGonder";
            this.btnYazarkasaGonder.Size = new System.Drawing.Size(238, 50);
            this.btnYazarkasaGonder.TabIndex = 1;
            this.btnYazarkasaGonder.Text = "Yazarkasaya Gönder";
            this.btnYazarkasaGonder.UseVisualStyleBackColor = false;
            this.btnYazarkasaGonder.Visible = false;
            this.btnYazarkasaGonder.Click += new System.EventHandler(this.btnYazarkasaGonder_Click);
            // 
            // CboYazarKasa
            // 
            this.CboYazarKasa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboYazarKasa.Font = new System.Drawing.Font("Verdana", 22F, System.Drawing.FontStyle.Bold);
            this.CboYazarKasa.FormattingEnabled = true;
            this.CboYazarKasa.Location = new System.Drawing.Point(9, 7);
            this.CboYazarKasa.Name = "CboYazarKasa";
            this.CboYazarKasa.Size = new System.Drawing.Size(483, 46);
            this.CboYazarKasa.TabIndex = 0;
            this.CboYazarKasa.SelectedIndexChanged += new System.EventHandler(this.CboYazarKasa_SelectedIndexChanged);
            // 
            // btnResmi
            // 
            this.btnResmi.AccessibleName = "RESMI_ADISYON";
            this.btnResmi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnResmi.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnResmi.ForeColor = System.Drawing.Color.LightGray;
            this.btnResmi.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnResmi.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnResmi.Location = new System.Drawing.Point(17, 412);
            this.btnResmi.Name = "btnResmi";
            this.btnResmi.Size = new System.Drawing.Size(501, 105);
            this.btnResmi.TabIndex = 12;
            this.btnResmi.Text = "RESMÝ ADÝSYON";
            this.btnResmi.UseVisualStyleBackColor = false;
            this.btnResmi.Click += new System.EventHandler(this.btnResmi_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.AccessibleName = "ODEME_TURU_SECINIZ";
            this.groupBox1.Controls.Add(this.rdoKart);
            this.groupBox1.Controls.Add(this.rdoCek);
            this.groupBox1.Controls.Add(this.rdoNakit);
            this.groupBox1.Location = new System.Drawing.Point(19, 26);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(499, 71);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "?deme T?r? Se?iniz";
            // 
            // rdoKart
            // 
            this.rdoKart.AccessibleName = "KREDI_KARTI";
            this.rdoKart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.rdoKart.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.rdoKart.Location = new System.Drawing.Point(380, 19);
            this.rdoKart.Name = "rdoKart";
            this.rdoKart.Size = new System.Drawing.Size(104, 46);
            this.rdoKart.TabIndex = 2;
            this.rdoKart.Text = "                     KRED? KARTI";
            this.rdoKart.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.rdoKart.UseVisualStyleBackColor = false;
            // 
            // rdoCek
            // 
            this.rdoCek.AccessibleName = "CEKLE_ODEME";
            this.rdoCek.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.rdoCek.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.rdoCek.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.rdoCek.Location = new System.Drawing.Point(197, 19);
            this.rdoCek.Name = "rdoCek";
            this.rdoCek.Size = new System.Drawing.Size(104, 46);
            this.rdoCek.TabIndex = 1;
            this.rdoCek.Text = "                    ?EKLE ?DEME";
            this.rdoCek.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.rdoCek.UseVisualStyleBackColor = false;
            // 
            // rdoNakit
            // 
            this.rdoNakit.AccessibleName = "NAKIT_ODEME";
            this.rdoNakit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.rdoNakit.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.rdoNakit.Location = new System.Drawing.Point(15, 19);
            this.rdoNakit.Name = "rdoNakit";
            this.rdoNakit.Size = new System.Drawing.Size(104, 46);
            this.rdoNakit.TabIndex = 0;
            this.rdoNakit.Text = "                      NAK?T ?DEME";
            this.rdoNakit.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.rdoNakit.UseVisualStyleBackColor = false;
            // 
            // btnCikis
            // 
            this.btnCikis.AccessibleName = "";
            this.btnCikis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCikis.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikis.ForeColor = System.Drawing.Color.LightGray;
            this.btnCikis.Image = ((System.Drawing.Image)(resources.GetObject("btnCikis.Image")));
            this.btnCikis.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnCikis.Location = new System.Drawing.Point(17, 650);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(501, 114);
            this.btnCikis.TabIndex = 9;
            this.btnCikis.Text = "ÇIKIÞ";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // btnMusteri
            // 
            this.btnMusteri.AccessibleName = "";
            this.btnMusteri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnMusteri.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMusteri.ForeColor = System.Drawing.Color.LightGray;
            this.btnMusteri.Image = ((System.Drawing.Image)(resources.GetObject("btnMusteri.Image")));
            this.btnMusteri.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnMusteri.Location = new System.Drawing.Point(280, 113);
            this.btnMusteri.Name = "btnMusteri";
            this.btnMusteri.Size = new System.Drawing.Size(238, 127);
            this.btnMusteri.TabIndex = 8;
            this.btnMusteri.Text = "MÜÞTERÝ SEÇ";
            this.btnMusteri.UseVisualStyleBackColor = false;
            this.btnMusteri.Click += new System.EventHandler(this.btnMusteri_Click);
            // 
            // lblEuro
            // 
            this.lblEuro.AutoSize = true;
            this.lblEuro.Location = new System.Drawing.Point(396, 396);
            this.lblEuro.Name = "lblEuro";
            this.lblEuro.Size = new System.Drawing.Size(10, 13);
            this.lblEuro.TabIndex = 7;
            this.lblEuro.Text = " ";
            this.lblEuro.Visible = false;
            // 
            // lblDolar
            // 
            this.lblDolar.AutoSize = true;
            this.lblDolar.Location = new System.Drawing.Point(277, 396);
            this.lblDolar.Name = "lblDolar";
            this.lblDolar.Size = new System.Drawing.Size(10, 13);
            this.lblDolar.TabIndex = 6;
            this.lblDolar.Text = " ";
            this.lblDolar.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(255, 248);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "label1";
            this.label1.Visible = false;
            // 
            // lblTnmId
            // 
            this.lblTnmId.AutoSize = true;
            this.lblTnmId.Location = new System.Drawing.Point(264, 227);
            this.lblTnmId.Name = "lblTnmId";
            this.lblTnmId.Size = new System.Drawing.Size(0, 13);
            this.lblTnmId.TabIndex = 3;
            this.lblTnmId.Visible = false;
            // 
            // btnIndirimsiz
            // 
            this.btnIndirimsiz.AccessibleName = "ADÝSYON 1";
            this.btnIndirimsiz.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnIndirimsiz.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnIndirimsiz.ForeColor = System.Drawing.Color.LightGray;
            this.btnIndirimsiz.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnIndirimsiz.Location = new System.Drawing.Point(19, 113);
            this.btnIndirimsiz.Name = "btnIndirimsiz";
            this.btnIndirimsiz.Size = new System.Drawing.Size(239, 127);
            this.btnIndirimsiz.TabIndex = 2;
            this.btnIndirimsiz.Text = "ADÝSYON 1";
            this.btnIndirimsiz.UseVisualStyleBackColor = false;
            this.btnIndirimsiz.Click += new System.EventHandler(this.btnindirimsiz_Click);
            // 
            // btnIndirim2
            // 
            this.btnIndirim2.AccessibleName = "AD?SYON 3";
            this.btnIndirim2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnIndirim2.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnIndirim2.ForeColor = System.Drawing.Color.LightGray;
            this.btnIndirim2.Image = ((System.Drawing.Image)(resources.GetObject("btnIndirim2.Image")));
            this.btnIndirim2.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnIndirim2.Location = new System.Drawing.Point(280, 266);
            this.btnIndirim2.Name = "btnIndirim2";
            this.btnIndirim2.Size = new System.Drawing.Size(238, 127);
            this.btnIndirim2.TabIndex = 1;
            this.btnIndirim2.Text = "ADÝSYON 3";
            this.btnIndirim2.UseVisualStyleBackColor = false;
            this.btnIndirim2.Click += new System.EventHandler(this.btnIndirim2_Click);
            // 
            // btnIndirim1
            // 
            this.btnIndirim1.AccessibleName = "";
            this.btnIndirim1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnIndirim1.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnIndirim1.ForeColor = System.Drawing.Color.LightGray;
            this.btnIndirim1.Image = ((System.Drawing.Image)(resources.GetObject("btnIndirim1.Image")));
            this.btnIndirim1.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnIndirim1.Location = new System.Drawing.Point(17, 266);
            this.btnIndirim1.Name = "btnIndirim1";
            this.btnIndirim1.Size = new System.Drawing.Size(239, 129);
            this.btnIndirim1.TabIndex = 0;
            this.btnIndirim1.Text = "ADÝSYON 2";
            this.btnIndirim1.UseVisualStyleBackColor = false;
            this.btnIndirim1.Click += new System.EventHandler(this.btnIndirim1_Click);
            // 
            // dataColumn3
            // 
            this.dataColumn3.ColumnName = "tbl_adisyon_varsayilan";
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
            // dataColumn2
            // 
            this.dataColumn2.ColumnName = "tbl_adisyon_ad";
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // dataColumn1
            // 
            this.dataColumn1.ColumnName = "tbl_adisyon_dizayn_id";
            // 
            // printDocument2
            // 
            this.printDocument2.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument2_PrintPage);
            // 
            // tbl_adisyon_dizayn
            // 
            this.tbl_adisyon_dizayn.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn1,
            this.dataColumn2,
            this.dataColumn3});
            this.tbl_adisyon_dizayn.TableName = "tbl_adisyon_dizayn";
            // 
            // ds1
            // 
            this.ds1.DataSetName = "NewDataSet";
            this.ds1.Tables.AddRange(new System.Data.DataTable[] {
            this.tbl_adisyon_dizayn});
            // 
            // printDocument3
            // 
            this.printDocument3.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument3_PrintPage);
            // 
            // sqlCmd
            // 
            this.sqlCmd.Connection = this.sqlCon;
            // 
            // frmAdisyonSecPaket
            // 
            this.AccessibleName = "AD?SYON PAKET";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(530, 800);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAdisyonSecPaket";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AD?SYON SE? PAKET";
            this.Load += new System.EventHandler(this.frmAdisyonSecPaket_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.PnlYazarKasa.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.tbl_adisyon_dizayn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ds1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Data.SqlClient.SqlConnection sqlCon;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnMusteri;
        private System.Windows.Forms.Label lblEuro;
        private System.Windows.Forms.Label lblDolar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTnmId;
        private System.Windows.Forms.Button btnIndirimsiz;
        private System.Windows.Forms.Button btnIndirim2;
        private System.Windows.Forms.Button btnIndirim1;
        private System.Data.DataColumn dataColumn3;
        private System.Data.SqlClient.SqlDataAdapter sqlAdp;
        private System.Data.SqlClient.SqlCommand sqlCom;
        private System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        private System.Data.DataColumn dataColumn2;
        private System.Drawing.Printing.PrintDocument printDocument5;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Data.DataColumn dataColumn1;
        private System.Drawing.Printing.PrintDocument printDocument2;
        private System.Data.DataTable tbl_adisyon_dizayn;
        private System.Data.DataSet ds1;
        private System.Drawing.Printing.PrintDocument printDocument3;
        private System.Data.SqlClient.SqlCommand sqlCmd;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.GroupBox groupBox1;
        public System.Windows.Forms.RadioButton rdoNakit;
        public System.Windows.Forms.RadioButton rdoKart;
        public System.Windows.Forms.RadioButton rdoCek;
        private System.Windows.Forms.Button btnResmi;
        private System.Windows.Forms.Panel PnlYazarKasa;
        private System.Windows.Forms.ComboBox CboYazarKasa;
        private System.Windows.Forms.Button btnYazarkasaGonder;
        private System.Windows.Forms.Button btnYazarkasaKaldir;
    }
}
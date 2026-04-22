namespace RESISFRONT
{
    partial class frmIade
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmIade));
            this.pnBaslik = new System.Windows.Forms.Panel();
            this.lblAdisyonNo = new System.Windows.Forms.Label();
            this.lblKullaniciAd = new System.Windows.Forms.Label();
            this.lblMasaAd = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblYardim = new System.Windows.Forms.Label();
            this.listMasaUrun = new System.Windows.Forms.ListView();
            this.columnID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnAD = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnMIKTAR = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnTUTAR = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnTIP = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnDURUM = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnURUNID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnKATEGORI = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnYAZDIR = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.por = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listTabak = new System.Windows.Forms.ListView();
            this.column_ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_AD = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_MIKTAR = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_TUTAR = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnIade = new System.Windows.Forms.Button();
            this.sqlCon = new System.Data.SqlClient.SqlConnection();
            this.sqlCmd = new System.Data.SqlClient.SqlCommand();
            this.sqlInsertCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlDeleteCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlAdp = new System.Data.SqlClient.SqlDataAdapter();
            this.pDocIade = new System.Drawing.Printing.PrintDocument();
            this.onbasimiyap = new System.Drawing.Printing.PrintDocument();
            this.pnBaslik.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnBaslik
            // 
            this.pnBaslik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.pnBaslik.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnBaslik.Controls.Add(this.lblAdisyonNo);
            this.pnBaslik.Controls.Add(this.lblKullaniciAd);
            this.pnBaslik.Controls.Add(this.lblMasaAd);
            this.pnBaslik.Controls.Add(this.label3);
            this.pnBaslik.Controls.Add(this.label2);
            this.pnBaslik.Controls.Add(this.label1);
            this.pnBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnBaslik.Location = new System.Drawing.Point(0, 0);
            this.pnBaslik.Name = "pnBaslik";
            this.pnBaslik.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.pnBaslik.Size = new System.Drawing.Size(760, 82);
            this.pnBaslik.TabIndex = 41;
            // 
            // lblAdisyonNo
            // 
            this.lblAdisyonNo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAdisyonNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.lblAdisyonNo.Location = new System.Drawing.Point(188, 52);
            this.lblAdisyonNo.Name = "lblAdisyonNo";
            this.lblAdisyonNo.Size = new System.Drawing.Size(540, 22);
            this.lblAdisyonNo.TabIndex = 40;
            this.lblAdisyonNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKullaniciAd
            // 
            this.lblKullaniciAd.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKullaniciAd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.lblKullaniciAd.Location = new System.Drawing.Point(188, 30);
            this.lblKullaniciAd.Name = "lblKullaniciAd";
            this.lblKullaniciAd.Size = new System.Drawing.Size(540, 22);
            this.lblKullaniciAd.TabIndex = 39;
            this.lblKullaniciAd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMasaAd
            // 
            this.lblMasaAd.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMasaAd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.lblMasaAd.Location = new System.Drawing.Point(188, 8);
            this.lblMasaAd.Name = "lblMasaAd";
            this.lblMasaAd.Size = new System.Drawing.Size(540, 22);
            this.lblMasaAd.TabIndex = 38;
            this.lblMasaAd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.AccessibleName = "ADISYON_NO";
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(95)))));
            this.label3.Location = new System.Drawing.Point(14, 54);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(88, 17);
            this.label3.TabIndex = 34;
            this.label3.Text = "Adisyon no";
            // 
            // label2
            // 
            this.label2.AccessibleName = "KULLANICI_ADI";
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(95)))));
            this.label2.Location = new System.Drawing.Point(14, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 17);
            this.label2.TabIndex = 33;
            this.label2.Text = "Kullanıcı";
            // 
            // label1
            // 
            this.label1.AccessibleName = "MASA_ADI";
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(95)))));
            this.label1.Location = new System.Drawing.Point(14, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 17);
            this.label1.TabIndex = 32;
            this.label1.Text = "Masa";
            // 
            // lblYardim
            // 
            this.lblYardim.AutoSize = false;
            this.lblYardim.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblYardim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(99)))), ((int)(((byte)(177)))));
            this.lblYardim.Location = new System.Drawing.Point(16, 86);
            this.lblYardim.Name = "lblYardim";
            this.lblYardim.Size = new System.Drawing.Size(560, 22);
            this.lblYardim.TabIndex = 42;
            this.lblYardim.Text = "İade alınacak satırda çift tıklayarak seçin. Karışık üründe tabak satırlarında aynı şekilde.";
            this.lblYardim.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // listMasaUrun
            // 
            this.listMasaUrun.BackColor = System.Drawing.Color.White;
            this.listMasaUrun.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listMasaUrun.CheckBoxes = false;
            this.listMasaUrun.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnID,
            this.columnAD,
            this.columnMIKTAR,
            this.columnTUTAR,
            this.columnTIP,
            this.columnDURUM,
            this.columnURUNID,
            this.columnKATEGORI,
            this.columnYAZDIR,
            this.por});
            this.listMasaUrun.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listMasaUrun.FullRowSelect = true;
            this.listMasaUrun.GridLines = true;
            this.listMasaUrun.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listMasaUrun.HideSelection = false;
            this.listMasaUrun.Location = new System.Drawing.Point(16, 112);
            this.listMasaUrun.Name = "listMasaUrun";
            this.listMasaUrun.Scrollable = true;
            this.listMasaUrun.Size = new System.Drawing.Size(560, 351);
            this.listMasaUrun.TabIndex = 28;
            this.listMasaUrun.UseCompatibleStateImageBehavior = false;
            this.listMasaUrun.View = System.Windows.Forms.View.Details;
            this.listMasaUrun.Click += new System.EventHandler(this.listMasaUrun_Click);
            this.listMasaUrun.DoubleClick += new System.EventHandler(this.listMasaUrun_DoubleClick);
            // 
            // columnID
            // 
            this.columnID.Text = "id";
            this.columnID.Width = 0;
            // 
            // columnAD
            // 
            this.columnAD.Tag = "URUN_ADI";
            this.columnAD.Text = "Ürün";
            this.columnAD.Width = 298;
            // 
            // columnMIKTAR
            // 
            this.columnMIKTAR.Tag = "MIKTAR";
            this.columnMIKTAR.Text = "Miktar";
            this.columnMIKTAR.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnMIKTAR.Width = 92;
            // 
            // columnTUTAR
            // 
            this.columnTUTAR.Tag = "TUTAR";
            this.columnTUTAR.Text = "Tutar";
            this.columnTUTAR.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnTUTAR.Width = 88;
            // 
            // columnTIP
            // 
            this.columnTIP.Tag = "TIP";
            this.columnTIP.Text = "TİP";
            this.columnTIP.Width = 0;
            // 
            // columnDURUM
            // 
            this.columnDURUM.Text = "DURUM";
            this.columnDURUM.Width = 0;
            // 
            // columnURUNID
            // 
            this.columnURUNID.Text = "KOD";
            this.columnURUNID.Width = 0;
            // 
            // columnKATEGORI
            // 
            this.columnKATEGORI.Text = "KATEGORI";
            this.columnKATEGORI.Width = 0;
            // 
            // columnYAZDIR
            // 
            this.columnYAZDIR.Width = 0;
            // 
            // por
            // 
            this.por.Text = "Prs";
            this.por.Width = 50;
            // 
            // listTabak
            // 
            this.listTabak.BackColor = System.Drawing.Color.White;
            this.listTabak.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listTabak.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.column_ID,
            this.column_AD,
            this.column_MIKTAR,
            this.column_TUTAR});
            this.listTabak.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listTabak.FullRowSelect = true;
            this.listTabak.GridLines = true;
            this.listTabak.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listTabak.HideSelection = false;
            this.listTabak.Location = new System.Drawing.Point(16, 324);
            this.listTabak.Name = "listTabak";
            this.listTabak.Size = new System.Drawing.Size(560, 132);
            this.listTabak.TabIndex = 29;
            this.listTabak.UseCompatibleStateImageBehavior = false;
            this.listTabak.View = System.Windows.Forms.View.Details;
            this.listTabak.Visible = false;
            this.listTabak.Scrollable = true;
            this.listTabak.DoubleClick += new System.EventHandler(this.listTabak_DoubleClick);
            // 
            // column_ID
            // 
            this.column_ID.Text = "id";
            this.column_ID.Width = 0;
            // 
            // column_AD
            // 
            this.column_AD.Text = "Ürün";
            this.column_AD.Width = 298;
            // 
            // column_MIKTAR
            // 
            this.column_MIKTAR.Text = "Miktar";
            this.column_MIKTAR.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.column_MIKTAR.Width = 92;
            // 
            // column_TUTAR
            // 
            this.column_TUTAR.Text = "Tutar";
            this.column_TUTAR.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.column_TUTAR.Width = 88;
            // 
            // btnCikis
            // 
            this.btnCikis.AccessibleName = "CIKIS";
            this.btnCikis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCikis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCikis.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikis.ForeColor = System.Drawing.Color.LightGray;
            this.btnCikis.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnCikis.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnCikis.Location = new System.Drawing.Point(600, 388);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(144, 68);
            this.btnCikis.TabIndex = 31;
            this.btnCikis.Text = "ÇIKIŞ";
            this.btnCikis.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // btnIade
            // 
            this.btnIade.AccessibleName = "IADE";
            this.btnIade.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnIade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnIade.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnIade.ForeColor = System.Drawing.Color.LightGray;
            this.btnIade.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnIade.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnIade.Location = new System.Drawing.Point(600, 300);
            this.btnIade.Name = "btnIade";
            this.btnIade.Size = new System.Drawing.Size(144, 68);
            this.btnIade.TabIndex = 30;
            this.btnIade.Text = "İADE";
            this.btnIade.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnIade.UseVisualStyleBackColor = false;
            this.btnIade.Click += new System.EventHandler(this.btnIade_Click);
            // 
            // sqlCon
            // 
            this.sqlCon.FireInfoMessageEventOnUserErrors = false;
            // 
            // sqlCmd
            // 
            this.sqlCmd.Connection = this.sqlCon;
            // 
            // sqlAdp
            // 
            this.sqlAdp.DeleteCommand = this.sqlDeleteCommand1;
            this.sqlAdp.InsertCommand = this.sqlInsertCommand1;
            this.sqlAdp.SelectCommand = this.sqlCmd;
            this.sqlAdp.UpdateCommand = this.sqlUpdateCommand1;
            // 
            // pDocIade
            // 
            this.pDocIade.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.pDocIade_PrintPage);
            // 
            // onbasimiyap
            // 
            this.onbasimiyap.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.onbasimiyap_PrintPage);
            // 
            // frmIade
            // 
            this.AccessibleName = "IADE_ISLEMLERI";
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(760, 540);
            this.Controls.Add(this.pnBaslik);
            this.Controls.Add(this.lblYardim);
            this.Controls.Add(this.listMasaUrun);
            this.Controls.Add(this.listTabak);
            this.Controls.Add(this.btnIade);
            this.Controls.Add(this.btnCikis);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmIade";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "İade işlemleri";
            this.Load += new System.EventHandler(this.frmIade_Load);
            this.pnBaslik.ResumeLayout(false);
            this.pnBaslik.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnBaslik;
        private System.Windows.Forms.Label lblYardim;
        private System.Windows.Forms.ListView listMasaUrun;
        private System.Windows.Forms.ColumnHeader columnID;
        private System.Windows.Forms.ColumnHeader columnAD;
        private System.Windows.Forms.ColumnHeader columnMIKTAR;
        private System.Windows.Forms.ColumnHeader columnTUTAR;
        private System.Windows.Forms.ColumnHeader columnTIP;
        private System.Windows.Forms.ColumnHeader columnDURUM;
        private System.Windows.Forms.ColumnHeader columnURUNID;
        private System.Windows.Forms.ColumnHeader columnKATEGORI;
        private System.Windows.Forms.ListView listTabak;
        private System.Windows.Forms.ColumnHeader column_ID;
        private System.Windows.Forms.ColumnHeader column_AD;
        private System.Windows.Forms.ColumnHeader column_MIKTAR;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnIade;
        private System.Data.SqlClient.SqlConnection sqlCon;
        private System.Data.SqlClient.SqlCommand sqlCmd;
        private System.Data.SqlClient.SqlCommand sqlInsertCommand1;
        private System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        private System.Data.SqlClient.SqlCommand sqlDeleteCommand1;
        private System.Data.SqlClient.SqlDataAdapter sqlAdp;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblMasaAd;
        private System.Windows.Forms.Label lblKullaniciAd;
        private System.Windows.Forms.Label lblAdisyonNo;
        private System.Windows.Forms.ColumnHeader column_TUTAR;
        private System.Drawing.Printing.PrintDocument pDocIade;
        private System.Windows.Forms.ColumnHeader columnYAZDIR;
        private System.Drawing.Printing.PrintDocument onbasimiyap;
        private System.Windows.Forms.ColumnHeader por;
    }
}

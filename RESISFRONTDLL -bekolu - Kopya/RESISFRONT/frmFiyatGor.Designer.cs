namespace RESISFRONT
{
    partial class frmFiyatGor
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
            this.listMasaUrun = new System.Windows.Forms.ListView();
            this.columnID = new System.Windows.Forms.ColumnHeader();
            this.columnAD = new System.Windows.Forms.ColumnHeader();
            this.columnPORSIYON = new System.Windows.Forms.ColumnHeader();
            this.columnMIKTAR = new System.Windows.Forms.ColumnHeader();
            this.columnTUTAR = new System.Windows.Forms.ColumnHeader();
            this.columnTIP = new System.Windows.Forms.ColumnHeader();
            this.columnDURUM = new System.Windows.Forms.ColumnHeader();
            this.columnURUNID = new System.Windows.Forms.ColumnHeader();
            this.columnKATEGORI = new System.Windows.Forms.ColumnHeader();
            this.columnMENU = new System.Windows.Forms.ColumnHeader();
            this.columnFÝYAT1 = new System.Windows.Forms.ColumnHeader();
            this.columnFÝYAT2 = new System.Windows.Forms.ColumnHeader();
            this.columnFÝYAT3 = new System.Windows.Forms.ColumnHeader();
            this.sqlCon = new System.Data.SqlClient.SqlConnection();
            this.sqlCmd = new System.Data.SqlClient.SqlCommand();
            this.sqlAdp = new System.Data.SqlClient.SqlDataAdapter();
            this.btnGeri = new System.Windows.Forms.Button();
            this.listTabak = new System.Windows.Forms.ListView();
            this.column_ID = new System.Windows.Forms.ColumnHeader();
            this.column_AD = new System.Windows.Forms.ColumnHeader();
            this.column_MIKTAR = new System.Windows.Forms.ColumnHeader();
            this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
            this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
            this.columnFIYAT1 = new System.Windows.Forms.ColumnHeader();
            this.columnFIYAT2 = new System.Windows.Forms.ColumnHeader();
            this.columnFIYAT3 = new System.Windows.Forms.ColumnHeader();
            this.SuspendLayout();
            // 
            // listMasaUrun
            // 
            this.listMasaUrun.BackColor = System.Drawing.Color.WhiteSmoke;
            this.listMasaUrun.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listMasaUrun.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnID,
            this.columnAD,
            this.columnPORSIYON,
            this.columnMIKTAR,
            this.columnTUTAR,
            this.columnTIP,
            this.columnDURUM,
            this.columnURUNID,
            this.columnKATEGORI,
            this.columnMENU,
            this.columnFÝYAT1,
            this.columnFÝYAT2,
            this.columnFÝYAT3});
            this.listMasaUrun.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listMasaUrun.FullRowSelect = true;
            this.listMasaUrun.GridLines = true;
            this.listMasaUrun.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listMasaUrun.Location = new System.Drawing.Point(1, 1);
            this.listMasaUrun.Name = "listMasaUrun";
            this.listMasaUrun.Size = new System.Drawing.Size(645, 247);
            this.listMasaUrun.TabIndex = 28;
            this.listMasaUrun.UseCompatibleStateImageBehavior = false;
            this.listMasaUrun.View = System.Windows.Forms.View.Details;
            this.listMasaUrun.Click += new System.EventHandler(this.listMasaUrun_Click);
            // 
            // columnID
            // 
            this.columnID.Text = "id";
            this.columnID.Width = 0;
            // 
            // columnAD
            // 
            this.columnAD.Tag = "URUN_ADI";
            this.columnAD.Text = "ÜRÜN ADI";
            this.columnAD.Width = 231;
            // 
            // columnPORSIYON
            // 
            this.columnPORSIYON.Tag = "PORSIYON";
            this.columnPORSIYON.Text = "PRS.";
            this.columnPORSIYON.Width = 0;
            // 
            // columnMIKTAR
            // 
            this.columnMIKTAR.Tag = "MIKTAR";
            this.columnMIKTAR.Text = "MÝKTAR";
            this.columnMIKTAR.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnMIKTAR.Width = 83;
            // 
            // columnTUTAR
            // 
            this.columnTUTAR.Tag = "TUTAR";
            this.columnTUTAR.Text = "TUTAR";
            this.columnTUTAR.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnTUTAR.Width = 76;
            // 
            // columnTIP
            // 
            this.columnTIP.Text = "TÝP";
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
            // columnMENU
            // 
            this.columnMENU.Width = 0;
            // 
            // columnFÝYAT1
            // 
            this.columnFÝYAT1.Tag = "FIYAT_1";
            this.columnFÝYAT1.Text = "FÝYAT1";
            this.columnFÝYAT1.Width = 85;
            // 
            // columnFÝYAT2
            // 
            this.columnFÝYAT2.Tag = "FIYAT_2";
            this.columnFÝYAT2.Text = "FÝYAT2";
            this.columnFÝYAT2.Width = 85;
            // 
            // columnFÝYAT3
            // 
            this.columnFÝYAT3.Tag = "FIYAT_3";
            this.columnFÝYAT3.Text = "FÝYAT3";
            this.columnFÝYAT3.Width = 85;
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
            this.sqlAdp.DeleteCommand = this.sqlCmd;
            this.sqlAdp.InsertCommand = this.sqlCmd;
            this.sqlAdp.UpdateCommand = this.sqlCmd;
            // 
            // btnGeri
            // 
            this.btnGeri.AccessibleName = "CIKIS";
            this.btnGeri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnGeri.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGeri.ForeColor = System.Drawing.Color.LightGray;
            this.btnGeri.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnGeri.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnGeri.Location = new System.Drawing.Point(253, 250);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(127, 66);
            this.btnGeri.TabIndex = 29;
            this.btnGeri.Text = "ÇIKIÞ";
            this.btnGeri.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnGeri.UseVisualStyleBackColor = false;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // listTabak
            // 
            this.listTabak.BackColor = System.Drawing.Color.WhiteSmoke;
            this.listTabak.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listTabak.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.column_ID,
            this.column_AD,
            this.column_MIKTAR,
            this.columnHeader1,
            this.columnHeader2,
            this.columnFIYAT1,
            this.columnFIYAT2,
            this.columnFIYAT3});
            this.listTabak.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listTabak.FullRowSelect = true;
            this.listTabak.GridLines = true;
            this.listTabak.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listTabak.Location = new System.Drawing.Point(1, 150);
            this.listTabak.Name = "listTabak";
            this.listTabak.Size = new System.Drawing.Size(645, 98);
            this.listTabak.TabIndex = 30;
            this.listTabak.UseCompatibleStateImageBehavior = false;
            this.listTabak.View = System.Windows.Forms.View.Details;
            // 
            // column_ID
            // 
            this.column_ID.Text = "id";
            this.column_ID.Width = 0;
            // 
            // column_AD
            // 
            this.column_AD.Tag = "URUN_ADI";
            this.column_AD.Text = "ÜRÜN ADI";
            this.column_AD.Width = 200;
            // 
            // column_MIKTAR
            // 
            this.column_MIKTAR.Tag = "MIKTAR";
            this.column_MIKTAR.Text = "MÝKTAR";
            this.column_MIKTAR.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.column_MIKTAR.Width = 90;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Width = 0;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Width = 0;
            // 
            // columnFIYAT1
            // 
            this.columnFIYAT1.Tag = "FIYAT_1";
            this.columnFIYAT1.Text = "FÝYAT1";
            this.columnFIYAT1.Width = 85;
            // 
            // columnFIYAT2
            // 
            this.columnFIYAT2.Tag = "FIYAT_2";
            this.columnFIYAT2.Text = "FÝYAT2";
            this.columnFIYAT2.Width = 85;
            // 
            // columnFIYAT3
            // 
            this.columnFIYAT3.Tag = "FIYAT_3";
            this.columnFIYAT3.Text = "FÝYAT3";
            this.columnFIYAT3.Width = 85;
            // 
            // frmFiyatGor
            // 
            this.AccessibleName = "FIYAT_GOSTERIM_EKRANI";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(647, 328);
            this.ControlBox = false;
            this.Controls.Add(this.listTabak);
            this.Controls.Add(this.btnGeri);
            this.Controls.Add(this.listMasaUrun);
            this.Name = "frmFiyatGor";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FÝYAT GÖSTERÝM EKRANI";
            this.Load += new System.EventHandler(this.frmFiyatGor_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView listMasaUrun;
        private System.Windows.Forms.ColumnHeader columnID;
        private System.Windows.Forms.ColumnHeader columnAD;
        private System.Windows.Forms.ColumnHeader columnPORSIYON;
        private System.Windows.Forms.ColumnHeader columnMIKTAR;
        private System.Windows.Forms.ColumnHeader columnTUTAR;
        private System.Windows.Forms.ColumnHeader columnTIP;
        private System.Windows.Forms.ColumnHeader columnDURUM;
        private System.Windows.Forms.ColumnHeader columnURUNID;
        private System.Windows.Forms.ColumnHeader columnKATEGORI;
        private System.Windows.Forms.ColumnHeader columnMENU;
        private System.Data.SqlClient.SqlConnection sqlCon;
        private System.Data.SqlClient.SqlCommand sqlCmd;
        private System.Data.SqlClient.SqlDataAdapter sqlAdp;
        private System.Windows.Forms.ColumnHeader columnFÝYAT1;
        private System.Windows.Forms.ColumnHeader columnFÝYAT2;
        private System.Windows.Forms.ColumnHeader columnFÝYAT3;
        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.ListView listTabak;
        private System.Windows.Forms.ColumnHeader column_ID;
        private System.Windows.Forms.ColumnHeader column_AD;
        private System.Windows.Forms.ColumnHeader column_MIKTAR;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnFIYAT1;
        private System.Windows.Forms.ColumnHeader columnFIYAT2;
        private System.Windows.Forms.ColumnHeader columnFIYAT3;

    }
}
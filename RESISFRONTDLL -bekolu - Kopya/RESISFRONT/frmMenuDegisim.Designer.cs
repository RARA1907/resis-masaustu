namespace RESISFRONT
{
    partial class frmMenuDegisim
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMenuDegisim));
            this.listIcerik = new System.Windows.Forms.ListView();
            this.columnID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnIcerikId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnAd = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnMiktar = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.listMuadil = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnUrunId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            this.sqlCon = new System.Data.SqlClient.SqlConnection();
            this.sqlCmd = new System.Data.SqlClient.SqlCommand();
            this.sqlAdp = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlDeleteCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlInsertCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
            this.lblUrunAd = new System.Windows.Forms.Label();
            this.groupOzellik = new System.Windows.Forms.GroupBox();
            this.btnCikar = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupOzellik.SuspendLayout();
            this.SuspendLayout();
            // 
            // listIcerik
            // 
            this.listIcerik.BackColor = System.Drawing.Color.WhiteSmoke;
            this.listIcerik.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listIcerik.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnID,
            this.columnIcerikId,
            this.columnAd,
            this.columnMiktar});
            this.listIcerik.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listIcerik.FullRowSelect = true;
            this.listIcerik.GridLines = true;
            this.listIcerik.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listIcerik.Location = new System.Drawing.Point(7, 17);
            this.listIcerik.Name = "listIcerik";
            this.listIcerik.Size = new System.Drawing.Size(318, 160);
            this.listIcerik.TabIndex = 75;
            this.listIcerik.UseCompatibleStateImageBehavior = false;
            this.listIcerik.View = System.Windows.Forms.View.Details;
            this.listIcerik.Click += new System.EventHandler(this.listIcerik_Click);
            // 
            // columnID
            // 
            this.columnID.Text = "id";
            this.columnID.Width = 0;
            // 
            // columnIcerikId
            // 
            this.columnIcerikId.DisplayIndex = 2;
            this.columnIcerikId.Width = 0;
            // 
            // columnAd
            // 
            this.columnAd.DisplayIndex = 1;
            this.columnAd.Tag = "URUN";
            this.columnAd.Text = "ÜRÜN";
            this.columnAd.Width = 200;
            // 
            // columnMiktar
            // 
            this.columnMiktar.Tag = "MIKTAR";
            this.columnMiktar.Text = "MİKTAR";
            this.columnMiktar.Width = 90;
            // 
            // groupBox1
            // 
            this.groupBox1.AccessibleName = "MENUYE_AIT_URUNLER";
            this.groupBox1.Controls.Add(this.listIcerik);
            this.groupBox1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox1.Location = new System.Drawing.Point(6, 21);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(333, 188);
            this.groupBox1.TabIndex = 76;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "MENÜYE AİT ÜRÜNLER";
            // 
            // groupBox2
            // 
            this.groupBox2.AccessibleName = "MUADIL_URUNLER";
            this.groupBox2.Controls.Add(this.listMuadil);
            this.groupBox2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox2.Location = new System.Drawing.Point(471, 23);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(329, 188);
            this.groupBox2.TabIndex = 77;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "MUADİL ÜRÜNLER";
            // 
            // listMuadil
            // 
            this.listMuadil.BackColor = System.Drawing.Color.WhiteSmoke;
            this.listMuadil.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listMuadil.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnUrunId,
            this.columnHeader2});
            this.listMuadil.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listMuadil.FullRowSelect = true;
            this.listMuadil.GridLines = true;
            this.listMuadil.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listMuadil.Location = new System.Drawing.Point(5, 17);
            this.listMuadil.Name = "listMuadil";
            this.listMuadil.Size = new System.Drawing.Size(317, 160);
            this.listMuadil.TabIndex = 75;
            this.listMuadil.UseCompatibleStateImageBehavior = false;
            this.listMuadil.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "id";
            this.columnHeader1.Width = 0;
            // 
            // columnUrunId
            // 
            this.columnUrunId.DisplayIndex = 2;
            this.columnUrunId.Width = 0;
            // 
            // columnHeader2
            // 
            this.columnHeader2.DisplayIndex = 1;
            this.columnHeader2.Tag = "MUADIL_URUN";
            this.columnHeader2.Text = "MUADİL ÜRÜN";
            this.columnHeader2.Width = 290;
            // 
            // btnEkle
            // 
            this.btnEkle.AccessibleName = "DEGISTIR";
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnEkle.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEkle.ForeColor = System.Drawing.Color.LightGray;
            this.btnEkle.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnEkle.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnEkle.Location = new System.Drawing.Point(345, 51);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(120, 61);
            this.btnEkle.TabIndex = 78;
            this.btnEkle.Text = "DEĞİŞTİR";
            this.btnEkle.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnKapat
            // 
            this.btnKapat.AccessibleName = "CIKIS";
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnKapat.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKapat.ForeColor = System.Drawing.Color.LightGray;
            this.btnKapat.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnKapat.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnKapat.Location = new System.Drawing.Point(676, 281);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(141, 71);
            this.btnKapat.TabIndex = 80;
            this.btnKapat.Text = "ÇIKIŞ";
            this.btnKapat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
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
            // lblUrunAd
            // 
            this.lblUrunAd.Font = new System.Drawing.Font("Verdana", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblUrunAd.Location = new System.Drawing.Point(12, 5);
            this.lblUrunAd.Name = "lblUrunAd";
            this.lblUrunAd.Size = new System.Drawing.Size(850, 26);
            this.lblUrunAd.TabIndex = 81;
            // 
            // groupOzellik
            // 
            this.groupOzellik.AccessibleName = "MENU_ICERIK_DEGISTIRME";
            this.groupOzellik.Controls.Add(this.btnCikar);
            this.groupOzellik.Controls.Add(this.groupBox1);
            this.groupOzellik.Controls.Add(this.btnEkle);
            this.groupOzellik.Controls.Add(this.groupBox2);
            this.groupOzellik.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupOzellik.Location = new System.Drawing.Point(9, 35);
            this.groupOzellik.Name = "groupOzellik";
            this.groupOzellik.Size = new System.Drawing.Size(808, 225);
            this.groupOzellik.TabIndex = 82;
            this.groupOzellik.TabStop = false;
            this.groupOzellik.Text = "MENÜ İÇERİK DEĞİŞTİRME";
            // 
            // btnCikar
            // 
            this.btnCikar.AccessibleName = "CIKAR";
            this.btnCikar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCikar.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikar.ForeColor = System.Drawing.Color.LightGray;
            this.btnCikar.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnCikar.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnCikar.Location = new System.Drawing.Point(345, 137);
            this.btnCikar.Name = "btnCikar";
            this.btnCikar.Size = new System.Drawing.Size(120, 61);
            this.btnCikar.TabIndex = 79;
            this.btnCikar.Text = "ÇIKAR";
            this.btnCikar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCikar.UseVisualStyleBackColor = false;
            this.btnCikar.Click += new System.EventHandler(this.btnCikar_Click);
            // 
            // frmMenuDegisim
            // 
            this.AccessibleName = "MENU_ICERIK";
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(826, 364);
            this.Controls.Add(this.groupOzellik);
            this.Controls.Add(this.lblUrunAd);
            this.Controls.Add(this.btnKapat);
            this.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMenuDegisim";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MENÜ İÇERİK";
            this.Load += new System.EventHandler(this.frmMenuDegisim_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupOzellik.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView listIcerik;
        private System.Windows.Forms.ColumnHeader columnID;
        private System.Windows.Forms.ColumnHeader columnAd;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ListView listMuadil;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnKapat;
        private System.Data.SqlClient.SqlConnection sqlCon;
        private System.Data.SqlClient.SqlCommand sqlCmd;
        private System.Data.SqlClient.SqlDataAdapter sqlAdp;
        private System.Data.SqlClient.SqlCommand sqlDeleteCommand1;
        private System.Data.SqlClient.SqlCommand sqlInsertCommand1;
        private System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        private System.Windows.Forms.ColumnHeader columnIcerikId;
        public System.Windows.Forms.Label lblUrunAd;
        private System.Windows.Forms.ColumnHeader columnUrunId;
        private System.Windows.Forms.GroupBox groupOzellik;
        private System.Windows.Forms.ColumnHeader columnMiktar;
        private System.Windows.Forms.Button btnCikar;
    }
}
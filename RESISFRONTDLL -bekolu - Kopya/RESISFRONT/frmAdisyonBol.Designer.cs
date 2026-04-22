namespace RESISFRONT
{
    partial class frmAdisyonBol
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAdisyonBol));
            this.lstmasa = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader12 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader13 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader14 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listAdisyon = new System.Windows.Forms.ListView();
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader10 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader11 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cmbAdisyon = new System.Windows.Forms.ComboBox();
            this.sqlCon = new System.Data.SqlClient.SqlConnection();
            this.sqlAdp = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlCom = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
            this.listTabak = new System.Windows.Forms.ListView();
            this.column_ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_AD = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_MIKTAR = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_TUTAR = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listKarAd = new System.Windows.Forms.ListView();
            this.columnHeader15 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader16 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader17 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader18 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblAdisyonNo = new System.Windows.Forms.Label();
            this.lblTnmId = new System.Windows.Forms.Label();
            this.lblstkId = new System.Windows.Forms.Label();
            this.listAdisyonKarisik = new System.Windows.Forms.ListView();
            this.columnHeader19 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader20 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader21 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader22 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.printDocument3 = new System.Drawing.Printing.PrintDocument();
            this.label1 = new System.Windows.Forms.Label();
            this.lblDolar = new System.Windows.Forms.Label();
            this.lblEuro = new System.Windows.Forms.Label();
            this.lblbolunen = new System.Windows.Forms.Label();
            this.lblAnaTab = new System.Windows.Forms.Label();
            this.btnKapat2 = new System.Windows.Forms.Button();
            this.btnAdisyon = new System.Windows.Forms.Button();
            this.btnGeriAl2 = new System.Windows.Forms.Button();
            this.btnAktar2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lstmasa
            // 
            this.lstmasa.BackColor = System.Drawing.Color.White;
            this.lstmasa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstmasa.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader12,
            this.columnHeader13,
            this.columnHeader14});
            this.lstmasa.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lstmasa.ForeColor = System.Drawing.SystemColors.WindowText;
            this.lstmasa.FullRowSelect = true;
            this.lstmasa.GridLines = true;
            this.lstmasa.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lstmasa.Location = new System.Drawing.Point(12, 13);
            this.lstmasa.Name = "lstmasa";
            this.lstmasa.Size = new System.Drawing.Size(269, 189);
            this.lstmasa.TabIndex = 26;
            this.lstmasa.UseCompatibleStateImageBehavior = false;
            this.lstmasa.View = System.Windows.Forms.View.Details;
            this.lstmasa.DoubleClick += new System.EventHandler(this.lstmasa_DoubleClick);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "urunid";
            this.columnHeader1.Width = 0;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Tag = "URUN_ADI";
            this.columnHeader2.Text = "ÜRÜN ADI";
            this.columnHeader2.Width = 131;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Tag = "ADET";
            this.columnHeader3.Text = "AD";
            this.columnHeader3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeader3.Width = 50;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Tag = "TUTAR";
            this.columnHeader4.Text = "TUTAR";
            this.columnHeader4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeader4.Width = 89;
            // 
            // columnHeader12
            // 
            this.columnHeader12.Tag = "TIP";
            this.columnHeader12.Text = "TÝP";
            this.columnHeader12.Width = 0;
            // 
            // columnHeader13
            // 
            this.columnHeader13.Text = "durum";
            this.columnHeader13.Width = 0;
            // 
            // columnHeader14
            // 
            this.columnHeader14.Text = "urunno";
            this.columnHeader14.Width = 0;
            // 
            // listAdisyon
            // 
            this.listAdisyon.BackColor = System.Drawing.Color.White;
            this.listAdisyon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listAdisyon.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader5,
            this.columnHeader6,
            this.columnHeader7,
            this.columnHeader8,
            this.columnHeader9,
            this.columnHeader10,
            this.columnHeader11});
            this.listAdisyon.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listAdisyon.ForeColor = System.Drawing.SystemColors.WindowText;
            this.listAdisyon.FullRowSelect = true;
            this.listAdisyon.GridLines = true;
            this.listAdisyon.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listAdisyon.Location = new System.Drawing.Point(310, 52);
            this.listAdisyon.Name = "listAdisyon";
            this.listAdisyon.Size = new System.Drawing.Size(269, 228);
            this.listAdisyon.TabIndex = 27;
            this.listAdisyon.UseCompatibleStateImageBehavior = false;
            this.listAdisyon.View = System.Windows.Forms.View.Details;
            this.listAdisyon.DoubleClick += new System.EventHandler(this.listAdisyon_DoubleClick);
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "urunid";
            this.columnHeader5.Width = 0;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Tag = "URUN_ADI";
            this.columnHeader6.Text = "ÜRÜN ADI";
            this.columnHeader6.Width = 133;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Tag = "ADET";
            this.columnHeader7.Text = "AD";
            this.columnHeader7.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeader7.Width = 48;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Tag = "TUTAR";
            this.columnHeader8.Text = "TUTAR";
            this.columnHeader8.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeader8.Width = 89;
            // 
            // columnHeader9
            // 
            this.columnHeader9.Tag = "TIP";
            this.columnHeader9.Text = "TÝP";
            this.columnHeader9.Width = 0;
            // 
            // columnHeader10
            // 
            this.columnHeader10.Text = "durum";
            this.columnHeader10.Width = 0;
            // 
            // columnHeader11
            // 
            this.columnHeader11.Text = "urunno";
            this.columnHeader11.Width = 0;
            // 
            // cmbAdisyon
            // 
            this.cmbAdisyon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAdisyon.Font = new System.Drawing.Font("Verdana", 15F);
            this.cmbAdisyon.FormattingEnabled = true;
            this.cmbAdisyon.Location = new System.Drawing.Point(310, 13);
            this.cmbAdisyon.Name = "cmbAdisyon";
            this.cmbAdisyon.Size = new System.Drawing.Size(269, 33);
            this.cmbAdisyon.TabIndex = 28;
            this.cmbAdisyon.SelectedIndexChanged += new System.EventHandler(this.cmbAdisyon_SelectedIndexChanged);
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
            // listTabak
            // 
            this.listTabak.BackColor = System.Drawing.Color.White;
            this.listTabak.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listTabak.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.column_ID,
            this.column_AD,
            this.column_MIKTAR,
            this.column_TUTAR});
            this.listTabak.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listTabak.FullRowSelect = true;
            this.listTabak.GridLines = true;
            this.listTabak.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listTabak.Location = new System.Drawing.Point(290, 359);
            this.listTabak.Name = "listTabak";
            this.listTabak.Size = new System.Drawing.Size(10, 10);
            this.listTabak.TabIndex = 32;
            this.listTabak.UseCompatibleStateImageBehavior = false;
            this.listTabak.View = System.Windows.Forms.View.Details;
            this.listTabak.Visible = false;
            // 
            // column_ID
            // 
            this.column_ID.Text = "id";
            this.column_ID.Width = 0;
            // 
            // column_AD
            // 
            this.column_AD.Text = "ÜRÜN ADI";
            this.column_AD.Width = 121;
            // 
            // column_MIKTAR
            // 
            this.column_MIKTAR.Text = "MÝKTAR";
            this.column_MIKTAR.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.column_MIKTAR.Width = 54;
            // 
            // column_TUTAR
            // 
            this.column_TUTAR.Text = "TUTAR";
            this.column_TUTAR.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.column_TUTAR.Width = 80;
            // 
            // listKarAd
            // 
            this.listKarAd.BackColor = System.Drawing.Color.White;
            this.listKarAd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listKarAd.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader15,
            this.columnHeader16,
            this.columnHeader17,
            this.columnHeader18});
            this.listKarAd.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listKarAd.FullRowSelect = true;
            this.listKarAd.GridLines = true;
            this.listKarAd.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listKarAd.Location = new System.Drawing.Point(12, 208);
            this.listKarAd.Name = "listKarAd";
            this.listKarAd.Size = new System.Drawing.Size(269, 88);
            this.listKarAd.TabIndex = 33;
            this.listKarAd.UseCompatibleStateImageBehavior = false;
            this.listKarAd.View = System.Windows.Forms.View.Details;
            this.listKarAd.DoubleClick += new System.EventHandler(this.listKarAd_DoubleClick);
            // 
            // columnHeader15
            // 
            this.columnHeader15.Text = "id";
            this.columnHeader15.Width = 0;
            // 
            // columnHeader16
            // 
            this.columnHeader16.Tag = "URUN_ADI";
            this.columnHeader16.Text = "ÜRÜN ADI";
            this.columnHeader16.Width = 127;
            // 
            // columnHeader17
            // 
            this.columnHeader17.Tag = "ADET";
            this.columnHeader17.Text = "ADET";
            this.columnHeader17.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeader17.Width = 59;
            // 
            // columnHeader18
            // 
            this.columnHeader18.Tag = "TUTAR";
            this.columnHeader18.Text = "TUTAR";
            this.columnHeader18.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeader18.Width = 83;
            // 
            // lblAdisyonNo
            // 
            this.lblAdisyonNo.AutoSize = true;
            this.lblAdisyonNo.Location = new System.Drawing.Point(287, 359);
            this.lblAdisyonNo.Name = "lblAdisyonNo";
            this.lblAdisyonNo.Size = new System.Drawing.Size(0, 13);
            this.lblAdisyonNo.TabIndex = 34;
            this.lblAdisyonNo.Visible = false;
            // 
            // lblTnmId
            // 
            this.lblTnmId.AutoSize = true;
            this.lblTnmId.Location = new System.Drawing.Point(287, 9);
            this.lblTnmId.Name = "lblTnmId";
            this.lblTnmId.Size = new System.Drawing.Size(0, 13);
            this.lblTnmId.TabIndex = 35;
            // 
            // lblstkId
            // 
            this.lblstkId.AutoSize = true;
            this.lblstkId.Location = new System.Drawing.Point(288, 97);
            this.lblstkId.Name = "lblstkId";
            this.lblstkId.Size = new System.Drawing.Size(0, 13);
            this.lblstkId.TabIndex = 36;
            this.lblstkId.Visible = false;
            // 
            // listAdisyonKarisik
            // 
            this.listAdisyonKarisik.BackColor = System.Drawing.Color.White;
            this.listAdisyonKarisik.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listAdisyonKarisik.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader19,
            this.columnHeader20,
            this.columnHeader21,
            this.columnHeader22});
            this.listAdisyonKarisik.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listAdisyonKarisik.FullRowSelect = true;
            this.listAdisyonKarisik.GridLines = true;
            this.listAdisyonKarisik.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listAdisyonKarisik.Location = new System.Drawing.Point(310, 286);
            this.listAdisyonKarisik.Name = "listAdisyonKarisik";
            this.listAdisyonKarisik.Size = new System.Drawing.Size(269, 27);
            this.listAdisyonKarisik.TabIndex = 37;
            this.listAdisyonKarisik.UseCompatibleStateImageBehavior = false;
            this.listAdisyonKarisik.View = System.Windows.Forms.View.Details;
            this.listAdisyonKarisik.Visible = false;
            this.listAdisyonKarisik.DoubleClick += new System.EventHandler(this.listAdisyonKarisik_DoubleClick);
            // 
            // columnHeader19
            // 
            this.columnHeader19.Text = "id";
            this.columnHeader19.Width = 0;
            // 
            // columnHeader20
            // 
            this.columnHeader20.Tag = "URUN_ADI";
            this.columnHeader20.Text = "ÜRÜN ADI";
            this.columnHeader20.Width = 127;
            // 
            // columnHeader21
            // 
            this.columnHeader21.Tag = "ADET";
            this.columnHeader21.Text = "ADET";
            this.columnHeader21.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeader21.Width = 59;
            // 
            // columnHeader22
            // 
            this.columnHeader22.Tag = "TUTAR";
            this.columnHeader22.Text = "TUTAR";
            this.columnHeader22.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeader22.Width = 83;
            // 
            // printDocument3
            // 
            this.printDocument3.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument3_PrintPage);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(389, 477);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 13);
            this.label1.TabIndex = 110;
            this.label1.Visible = false;
            // 
            // lblDolar
            // 
            this.lblDolar.AutoSize = true;
            this.lblDolar.Location = new System.Drawing.Point(307, 477);
            this.lblDolar.Name = "lblDolar";
            this.lblDolar.Size = new System.Drawing.Size(0, 13);
            this.lblDolar.TabIndex = 111;
            this.lblDolar.Visible = false;
            // 
            // lblEuro
            // 
            this.lblEuro.AutoSize = true;
            this.lblEuro.Location = new System.Drawing.Point(240, 477);
            this.lblEuro.Name = "lblEuro";
            this.lblEuro.Size = new System.Drawing.Size(0, 13);
            this.lblEuro.TabIndex = 112;
            this.lblEuro.Visible = false;
            // 
            // lblbolunen
            // 
            this.lblbolunen.AutoSize = true;
            this.lblbolunen.Location = new System.Drawing.Point(566, 393);
            this.lblbolunen.Name = "lblbolunen";
            this.lblbolunen.Size = new System.Drawing.Size(0, 13);
            this.lblbolunen.TabIndex = 113;
            this.lblbolunen.Visible = false;
            // 
            // lblAnaTab
            // 
            this.lblAnaTab.AutoSize = true;
            this.lblAnaTab.Location = new System.Drawing.Point(281, 382);
            this.lblAnaTab.Name = "lblAnaTab";
            this.lblAnaTab.Size = new System.Drawing.Size(0, 13);
            this.lblAnaTab.TabIndex = 114;
            this.lblAnaTab.Visible = false;
            // 
            // btnKapat2
            // 
            this.btnKapat2.AccessibleName = "KAPAT";
            this.btnKapat2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnKapat2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKapat2.ForeColor = System.Drawing.Color.LightGray;
            this.btnKapat2.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnKapat2.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnKapat2.Location = new System.Drawing.Point(310, 404);
            this.btnKapat2.Name = "btnKapat2";
            this.btnKapat2.Size = new System.Drawing.Size(244, 64);
            this.btnKapat2.TabIndex = 109;
            this.btnKapat2.Text = "KAPAT";
            this.btnKapat2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnKapat2.UseVisualStyleBackColor = false;
            this.btnKapat2.Click += new System.EventHandler(this.btnKapat2_Click);
            // 
            // btnAdisyon
            // 
            this.btnAdisyon.AccessibleName = "ADISYON";
            this.btnAdisyon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAdisyon.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAdisyon.ForeColor = System.Drawing.Color.LightGray;
            this.btnAdisyon.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnAdisyon.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnAdisyon.Location = new System.Drawing.Point(38, 404);
            this.btnAdisyon.Name = "btnAdisyon";
            this.btnAdisyon.Size = new System.Drawing.Size(222, 64);
            this.btnAdisyon.TabIndex = 108;
            this.btnAdisyon.Text = "ADÝSYON";
            this.btnAdisyon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAdisyon.UseVisualStyleBackColor = false;
            this.btnAdisyon.Click += new System.EventHandler(this.btnAdisyon_Click);
            // 
            // btnGeriAl2
            // 
            this.btnGeriAl2.AccessibleName = "<-GERI_AL";
            this.btnGeriAl2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnGeriAl2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGeriAl2.ForeColor = System.Drawing.Color.LightGray;
            this.btnGeriAl2.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnGeriAl2.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnGeriAl2.Location = new System.Drawing.Point(310, 319);
            this.btnGeriAl2.Name = "btnGeriAl2";
            this.btnGeriAl2.Size = new System.Drawing.Size(244, 64);
            this.btnGeriAl2.TabIndex = 107;
            this.btnGeriAl2.Text = "<-- GERÝ AL";
            this.btnGeriAl2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnGeriAl2.UseVisualStyleBackColor = false;
            this.btnGeriAl2.Click += new System.EventHandler(this.btnGeriAl2_Click);
            // 
            // btnAktar2
            // 
            this.btnAktar2.AccessibleName = "AKTAR->";
            this.btnAktar2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAktar2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAktar2.ForeColor = System.Drawing.Color.LightGray;
            this.btnAktar2.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnAktar2.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnAktar2.Location = new System.Drawing.Point(38, 319);
            this.btnAktar2.Name = "btnAktar2";
            this.btnAktar2.Size = new System.Drawing.Size(222, 64);
            this.btnAktar2.TabIndex = 106;
            this.btnAktar2.Text = "AKTAR -->";
            this.btnAktar2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAktar2.UseVisualStyleBackColor = false;
            this.btnAktar2.Click += new System.EventHandler(this.button38_Click);
            // 
            // frmAdisyonBol
            // 
            this.AccessibleName = "ADISYON_BOL";
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(590, 490);
            this.Controls.Add(this.lblAnaTab);
            this.Controls.Add(this.lblbolunen);
            this.Controls.Add(this.lblEuro);
            this.Controls.Add(this.lblDolar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnKapat2);
            this.Controls.Add(this.btnAdisyon);
            this.Controls.Add(this.btnGeriAl2);
            this.Controls.Add(this.btnAktar2);
            this.Controls.Add(this.listAdisyonKarisik);
            this.Controls.Add(this.lblstkId);
            this.Controls.Add(this.lblTnmId);
            this.Controls.Add(this.lblAdisyonNo);
            this.Controls.Add(this.listKarAd);
            this.Controls.Add(this.listTabak);
            this.Controls.Add(this.cmbAdisyon);
            this.Controls.Add(this.listAdisyon);
            this.Controls.Add(this.lstmasa);
            this.Font = new System.Drawing.Font("Verdana", 8.25F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAdisyonBol";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ADÝSYON BÖL";
            this.Load += new System.EventHandler(this.frmAdisyonBol_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lstmasa;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader12;
        private System.Windows.Forms.ColumnHeader columnHeader13;
        private System.Windows.Forms.ColumnHeader columnHeader14;
        private System.Windows.Forms.ListView listAdisyon;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.ColumnHeader columnHeader9;
        private System.Windows.Forms.ColumnHeader columnHeader10;
        private System.Windows.Forms.ColumnHeader columnHeader11;
        private System.Windows.Forms.ComboBox cmbAdisyon;
        private System.Data.SqlClient.SqlConnection sqlCon;
        private System.Data.SqlClient.SqlDataAdapter sqlAdp;
        private System.Data.SqlClient.SqlCommand sqlCom;
        private System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        private System.Windows.Forms.ListView listTabak;
        private System.Windows.Forms.ColumnHeader column_ID;
        private System.Windows.Forms.ColumnHeader column_AD;
        private System.Windows.Forms.ColumnHeader column_MIKTAR;
        private System.Windows.Forms.ColumnHeader column_TUTAR;
        private System.Windows.Forms.ListView listKarAd;
        private System.Windows.Forms.ColumnHeader columnHeader15;
        private System.Windows.Forms.ColumnHeader columnHeader16;
        private System.Windows.Forms.ColumnHeader columnHeader17;
        private System.Windows.Forms.ColumnHeader columnHeader18;
        private System.Windows.Forms.Label lblAdisyonNo;
        private System.Windows.Forms.Label lblTnmId;
        private System.Windows.Forms.Label lblstkId;
        private System.Windows.Forms.ListView listAdisyonKarisik;
        private System.Windows.Forms.ColumnHeader columnHeader19;
        private System.Windows.Forms.ColumnHeader columnHeader20;
        private System.Windows.Forms.ColumnHeader columnHeader21;
        private System.Windows.Forms.ColumnHeader columnHeader22;
        private System.Windows.Forms.Button btnAktar2;
        private System.Windows.Forms.Button btnGeriAl2;
        private System.Windows.Forms.Button btnAdisyon;
        private System.Windows.Forms.Button btnKapat2;
        private System.Drawing.Printing.PrintDocument printDocument3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDolar;
        private System.Windows.Forms.Label lblEuro;
        public System.Windows.Forms.Label lblbolunen;
        public System.Windows.Forms.Label lblAnaTab;
    }
}
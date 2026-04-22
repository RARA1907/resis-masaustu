namespace RESISFRONT
{
    partial class frmEkOzellik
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEkOzellik));
            this.listOzellik = new System.Windows.Forms.ListView();
            this.columnID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnOzellikId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnAD = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.listEklenen = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnOzId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnKapat = new System.Windows.Forms.Button();
            this.sqlCon = new System.Data.SqlClient.SqlConnection();
            this.sqlCmd = new System.Data.SqlClient.SqlCommand();
            this.sqlAdp = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlDeleteCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlInsertCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
            this.lblUrunAd = new System.Windows.Forms.Label();
            this.groupOzellik = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.listMalzeme = new System.Windows.Forms.ListView();
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader12 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader15 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnMalzemeEkle = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.listMalzemeEklenen = new System.Windows.Forms.ListView();
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader10 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader11 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader13 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader14 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader16 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader17 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnMalzemeCikar = new System.Windows.Forms.Button();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.btnAciklamaEkle = new System.Windows.Forms.Button();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.btnKlavye = new System.Windows.Forms.Button();
            this.lblTasarimBilgi = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupOzellik.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.SuspendLayout();
            // 
            // listOzellik
            // 
            this.listOzellik.BackColor = System.Drawing.Color.WhiteSmoke;
            this.listOzellik.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listOzellik.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnID,
            this.columnOzellikId,
            this.columnAD});
            this.listOzellik.Font = new System.Drawing.Font("Verdana", 13.75F);
            this.listOzellik.FullRowSelect = true;
            this.listOzellik.GridLines = true;
            this.listOzellik.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listOzellik.HideSelection = false;
            this.listOzellik.Location = new System.Drawing.Point(7, 17);
            this.listOzellik.Name = "listOzellik";
            this.listOzellik.Size = new System.Drawing.Size(428, 253);
            this.listOzellik.TabIndex = 75;
            this.listOzellik.UseCompatibleStateImageBehavior = false;
            this.listOzellik.View = System.Windows.Forms.View.Details;
            this.listOzellik.Click += new System.EventHandler(this.listOzellik_Click);
            // 
            // columnID
            // 
            this.columnID.Text = "id";
            this.columnID.Width = 0;
            // 
            // columnOzellikId
            // 
            this.columnOzellikId.DisplayIndex = 2;
            this.columnOzellikId.Width = 0;
            // 
            // columnAD
            // 
            this.columnAD.DisplayIndex = 1;
            this.columnAD.Tag = "OZELLIK";
            this.columnAD.Text = "ÖZELLİK";
            this.columnAD.Width = 368;
            // 
            // groupBox1
            // 
            this.groupBox1.AccessibleName = "EKSTRA_OZELLIKLER";
            this.groupBox1.Controls.Add(this.listOzellik);
            this.groupBox1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox1.Location = new System.Drawing.Point(6, 21);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(441, 282);
            this.groupBox1.TabIndex = 76;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "EKSTRA ÖZELLİKLER";
            // 
            // groupBox2
            // 
            this.groupBox2.AccessibleName = "URUNE_EKLENEN_OZELLIKLER";
            this.groupBox2.Controls.Add(this.listEklenen);
            this.groupBox2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox2.Location = new System.Drawing.Point(556, 21);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(435, 282);
            this.groupBox2.TabIndex = 77;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "ÜRÜNE EKLENEN ÖZELLİKLER";
            // 
            // listEklenen
            // 
            this.listEklenen.BackColor = System.Drawing.Color.WhiteSmoke;
            this.listEklenen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listEklenen.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnOzId,
            this.columnHeader2});
            this.listEklenen.Font = new System.Drawing.Font("Verdana", 13.75F);
            this.listEklenen.FullRowSelect = true;
            this.listEklenen.GridLines = true;
            this.listEklenen.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listEklenen.HideSelection = false;
            this.listEklenen.Location = new System.Drawing.Point(5, 17);
            this.listEklenen.Name = "listEklenen";
            this.listEklenen.Size = new System.Drawing.Size(424, 253);
            this.listEklenen.TabIndex = 75;
            this.listEklenen.UseCompatibleStateImageBehavior = false;
            this.listEklenen.View = System.Windows.Forms.View.Details;
            this.listEklenen.Click += new System.EventHandler(this.listEklenen_Click);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "id";
            this.columnHeader1.Width = 0;
            // 
            // columnOzId
            // 
            this.columnOzId.DisplayIndex = 2;
            this.columnOzId.Width = 0;
            // 
            // columnHeader2
            // 
            this.columnHeader2.DisplayIndex = 1;
            this.columnHeader2.Tag = "OZELLIK";
            this.columnHeader2.Text = "ÖZELLİK";
            this.columnHeader2.Width = 359;
            // 
            // btnKapat
            // 
            this.btnKapat.AccessibleName = "CIKIS";
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnKapat.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKapat.ForeColor = System.Drawing.Color.LightGray;
            this.btnKapat.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnKapat.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnKapat.Location = new System.Drawing.Point(865, 612);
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
            this.lblUrunAd.Location = new System.Drawing.Point(12, 2);
            this.lblUrunAd.Name = "lblUrunAd";
            this.lblUrunAd.Size = new System.Drawing.Size(850, 26);
            this.lblUrunAd.TabIndex = 81;
            // 
            // groupOzellik
            // 
            this.groupOzellik.AccessibleName = "EKSTRA_OZELLIK_EKLEME";
            this.groupOzellik.Controls.Add(this.groupBox1);
            this.groupOzellik.Controls.Add(this.groupBox2);
            this.groupOzellik.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupOzellik.Location = new System.Drawing.Point(9, 2);
            this.groupOzellik.Name = "groupOzellik";
            this.groupOzellik.Size = new System.Drawing.Size(997, 319);
            this.groupOzellik.TabIndex = 82;
            this.groupOzellik.TabStop = false;
            this.groupOzellik.Text = "EKSTRA ÖZELLİK EKLEME";
            // 
            // groupBox3
            // 
            this.groupBox3.AccessibleName = "EKSTRA_MALZEME_EKLEME";
            this.groupBox3.Controls.Add(this.groupBox4);
            this.groupBox3.Controls.Add(this.btnMalzemeEkle);
            this.groupBox3.Controls.Add(this.groupBox5);
            this.groupBox3.Controls.Add(this.btnMalzemeCikar);
            this.groupBox3.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox3.Location = new System.Drawing.Point(9, 309);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(997, 300);
            this.groupBox3.TabIndex = 83;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "EKSTRA MALZEME EKLEME";
            // 
            // groupBox4
            // 
            this.groupBox4.AccessibleName = "EKSTRA_MALZEMELER";
            this.groupBox4.Controls.Add(this.listMalzeme);
            this.groupBox4.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox4.Location = new System.Drawing.Point(6, 21);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(441, 272);
            this.groupBox4.TabIndex = 76;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "EKSTRA MALZEMELER";
            // 
            // listMalzeme
            // 
            this.listMalzeme.BackColor = System.Drawing.Color.WhiteSmoke;
            this.listMalzeme.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listMalzeme.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6,
            this.columnHeader7,
            this.columnHeader3,
            this.columnHeader12,
            this.columnHeader15});
            this.listMalzeme.Font = new System.Drawing.Font("Verdana", 13.75F);
            this.listMalzeme.FullRowSelect = true;
            this.listMalzeme.GridLines = true;
            this.listMalzeme.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listMalzeme.HideSelection = false;
            this.listMalzeme.Location = new System.Drawing.Point(7, 17);
            this.listMalzeme.Name = "listMalzeme";
            this.listMalzeme.Size = new System.Drawing.Size(428, 242);
            this.listMalzeme.TabIndex = 75;
            this.listMalzeme.UseCompatibleStateImageBehavior = false;
            this.listMalzeme.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "id";
            this.columnHeader4.Width = 0;
            // 
            // columnHeader5
            // 
            this.columnHeader5.DisplayIndex = 3;
            this.columnHeader5.Width = 0;
            // 
            // columnHeader6
            // 
            this.columnHeader6.DisplayIndex = 1;
            this.columnHeader6.Tag = "MALZEME";
            this.columnHeader6.Text = "MALZEME";
            this.columnHeader6.Width = 100;
            // 
            // columnHeader7
            // 
            this.columnHeader7.DisplayIndex = 2;
            this.columnHeader7.Tag = "MIKTAR";
            this.columnHeader7.Text = "MİKTAR";
            this.columnHeader7.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeader7.Width = 85;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Tag = "BIRIM_KISALTMA";
            this.columnHeader3.Text = "BRM";
            this.columnHeader3.Width = 69;
            // 
            // columnHeader12
            // 
            this.columnHeader12.Tag = "FIYAT";
            this.columnHeader12.Text = "FİYAT";
            this.columnHeader12.Width = 83;
            // 
            // columnHeader15
            // 
            this.columnHeader15.Tag = "KAMPANYA_KISALTMA";
            this.columnHeader15.Text = "KMP";
            this.columnHeader15.Width = 85;
            // 
            // btnMalzemeEkle
            // 
            this.btnMalzemeEkle.AccessibleName = "EKLE";
            this.btnMalzemeEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnMalzemeEkle.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMalzemeEkle.ForeColor = System.Drawing.Color.LightGray;
            this.btnMalzemeEkle.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnMalzemeEkle.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnMalzemeEkle.Location = new System.Drawing.Point(453, 96);
            this.btnMalzemeEkle.Name = "btnMalzemeEkle";
            this.btnMalzemeEkle.Size = new System.Drawing.Size(96, 61);
            this.btnMalzemeEkle.TabIndex = 78;
            this.btnMalzemeEkle.Text = "EKLE";
            this.btnMalzemeEkle.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMalzemeEkle.UseVisualStyleBackColor = false;
            this.btnMalzemeEkle.Click += new System.EventHandler(this.btnMalzemeEkle_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.AccessibleName = "URUNE_EKLENEN_MALZEMELER";
            this.groupBox5.Controls.Add(this.listMalzemeEklenen);
            this.groupBox5.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox5.Location = new System.Drawing.Point(556, 21);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(429, 272);
            this.groupBox5.TabIndex = 77;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "ÜRÜNE EKLENEN MALZEMELER";
            // 
            // listMalzemeEklenen
            // 
            this.listMalzemeEklenen.BackColor = System.Drawing.Color.WhiteSmoke;
            this.listMalzemeEklenen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listMalzemeEklenen.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader8,
            this.columnHeader9,
            this.columnHeader10,
            this.columnHeader11,
            this.columnHeader13,
            this.columnHeader14,
            this.columnHeader16,
            this.columnHeader17});
            this.listMalzemeEklenen.Font = new System.Drawing.Font("Verdana", 13.75F);
            this.listMalzemeEklenen.FullRowSelect = true;
            this.listMalzemeEklenen.GridLines = true;
            this.listMalzemeEklenen.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listMalzemeEklenen.HideSelection = false;
            this.listMalzemeEklenen.Location = new System.Drawing.Point(5, 17);
            this.listMalzemeEklenen.Name = "listMalzemeEklenen";
            this.listMalzemeEklenen.Size = new System.Drawing.Size(418, 242);
            this.listMalzemeEklenen.TabIndex = 75;
            this.listMalzemeEklenen.UseCompatibleStateImageBehavior = false;
            this.listMalzemeEklenen.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "id";
            this.columnHeader8.Width = 0;
            // 
            // columnHeader9
            // 
            this.columnHeader9.DisplayIndex = 3;
            this.columnHeader9.Width = 0;
            // 
            // columnHeader10
            // 
            this.columnHeader10.DisplayIndex = 1;
            this.columnHeader10.Tag = "MALZEME";
            this.columnHeader10.Text = "MALZEME";
            this.columnHeader10.Width = 100;
            // 
            // columnHeader11
            // 
            this.columnHeader11.DisplayIndex = 2;
            this.columnHeader11.Tag = "MIKTAR";
            this.columnHeader11.Text = "MİKTAR";
            this.columnHeader11.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeader11.Width = 84;
            // 
            // columnHeader13
            // 
            this.columnHeader13.Tag = "BIRIM_KISALTMA";
            this.columnHeader13.Text = "BRM";
            this.columnHeader13.Width = 80;
            // 
            // columnHeader14
            // 
            this.columnHeader14.Tag = "FIYAT";
            this.columnHeader14.Text = "FİYAT";
            this.columnHeader14.Width = 76;
            // 
            // columnHeader16
            // 
            this.columnHeader16.Tag = "KAMPANYA_KISALTMA";
            this.columnHeader16.Text = "KMP";
            this.columnHeader16.Width = 75;
            // 
            // columnHeader17
            // 
            this.columnHeader17.Text = "zorunlu";
            this.columnHeader17.Width = 0;
            // 
            // btnMalzemeCikar
            // 
            this.btnMalzemeCikar.AccessibleName = "CIKAR";
            this.btnMalzemeCikar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnMalzemeCikar.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMalzemeCikar.ForeColor = System.Drawing.Color.LightGray;
            this.btnMalzemeCikar.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnMalzemeCikar.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnMalzemeCikar.Location = new System.Drawing.Point(453, 174);
            this.btnMalzemeCikar.Name = "btnMalzemeCikar";
            this.btnMalzemeCikar.Size = new System.Drawing.Size(96, 61);
            this.btnMalzemeCikar.TabIndex = 79;
            this.btnMalzemeCikar.Text = "ÇIKAR";
            this.btnMalzemeCikar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMalzemeCikar.UseVisualStyleBackColor = false;
            this.btnMalzemeCikar.Click += new System.EventHandler(this.btnMalzemeCikar_Click);
            // 
            // groupBox6
            // 
            this.groupBox6.AccessibleName = "ACIKLAMA";
            this.groupBox6.Controls.Add(this.btnAciklamaEkle);
            this.groupBox6.Controls.Add(this.txtAciklama);
            this.groupBox6.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox6.Location = new System.Drawing.Point(12, 607);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(661, 76);
            this.groupBox6.TabIndex = 84;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "AÇIKLAMA";
            // 
            // btnAciklamaEkle
            // 
            this.btnAciklamaEkle.AccessibleName = "EKLE";
            this.btnAciklamaEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAciklamaEkle.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAciklamaEkle.ForeColor = System.Drawing.Color.LightGray;
            this.btnAciklamaEkle.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnAciklamaEkle.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnAciklamaEkle.Location = new System.Drawing.Point(558, 12);
            this.btnAciklamaEkle.Name = "btnAciklamaEkle";
            this.btnAciklamaEkle.Size = new System.Drawing.Size(96, 58);
            this.btnAciklamaEkle.TabIndex = 80;
            this.btnAciklamaEkle.Text = "EKLE";
            this.btnAciklamaEkle.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAciklamaEkle.UseVisualStyleBackColor = false;
            this.btnAciklamaEkle.Click += new System.EventHandler(this.btnAciklamaEkle_Click);
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(13, 31);
            this.txtAciklama.MaxLength = 30;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(533, 26);
            this.txtAciklama.TabIndex = 0;
            this.txtAciklama.TextChanged += new System.EventHandler(this.txtAciklama_TextChanged);
            // 
            // btnKlavye
            // 
            this.btnKlavye.AccessibleName = "KLAVYE";
            this.btnKlavye.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnKlavye.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKlavye.ForeColor = System.Drawing.Color.LightGray;
            this.btnKlavye.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnKlavye.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnKlavye.Location = new System.Drawing.Point(708, 612);
            this.btnKlavye.Name = "btnKlavye";
            this.btnKlavye.Size = new System.Drawing.Size(139, 71);
            this.btnKlavye.TabIndex = 106;
            this.btnKlavye.Text = "KLAVYE";
            this.btnKlavye.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnKlavye.UseVisualStyleBackColor = false;
            this.btnKlavye.Click += new System.EventHandler(this.btnKlavye_Click);
            // 
            // lblTasarimBilgi
            // 
            this.lblTasarimBilgi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(250)))), ((int)(((byte)(205)))));
            this.lblTasarimBilgi.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTasarimBilgi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTasarimBilgi.Location = new System.Drawing.Point(0, 0);
            this.lblTasarimBilgi.Name = "lblTasarimBilgi";
            this.lblTasarimBilgi.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.lblTasarimBilgi.Size = new System.Drawing.Size(1017, 40);
            this.lblTasarimBilgi.TabIndex = 200;
            this.lblTasarimBilgi.Text = "Tasarım görünümü: klasik yerleşim. Uygulamayı çalıştırdığınızda tam ekran, sol ür" +
    "ün özeti ve sağda dokunmatik butonlar yüklenir.";
            // 
            // frmEkOzellik
            // 
            this.AccessibleName = "OZELLIK";
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1017, 694);
            this.Controls.Add(this.lblTasarimBilgi);
            this.Controls.Add(this.btnKlavye);
            this.Controls.Add(this.groupBox6);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupOzellik);
            this.Controls.Add(this.lblUrunAd);
            this.Controls.Add(this.btnKapat);
            this.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmEkOzellik";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ÖZELLİK";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmEkOzellik_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupOzellik.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView listOzellik;
        private System.Windows.Forms.ColumnHeader columnID;
        private System.Windows.Forms.ColumnHeader columnAD;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ListView listEklenen;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.Button btnKapat;
        private System.Data.SqlClient.SqlConnection sqlCon;
        private System.Data.SqlClient.SqlCommand sqlCmd;
        private System.Data.SqlClient.SqlDataAdapter sqlAdp;
        private System.Data.SqlClient.SqlCommand sqlDeleteCommand1;
        private System.Data.SqlClient.SqlCommand sqlInsertCommand1;
        private System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        private System.Windows.Forms.ColumnHeader columnOzellikId;
        public System.Windows.Forms.Label lblUrunAd;
        private System.Windows.Forms.ColumnHeader columnOzId;
        private System.Windows.Forms.GroupBox groupOzellik;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.ListView listMalzeme;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.Button btnMalzemeEkle;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.ListView listMalzemeEklenen;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.ColumnHeader columnHeader9;
        private System.Windows.Forms.ColumnHeader columnHeader10;
        private System.Windows.Forms.ColumnHeader columnHeader11;
        private System.Windows.Forms.Button btnMalzemeCikar;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.Button btnAciklamaEkle;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader12;
        private System.Windows.Forms.ColumnHeader columnHeader13;
        private System.Windows.Forms.ColumnHeader columnHeader14;
        private System.Windows.Forms.ColumnHeader columnHeader15;
        private System.Windows.Forms.ColumnHeader columnHeader16;
        private System.Windows.Forms.ColumnHeader columnHeader17;
        private System.Windows.Forms.Button btnKlavye;
        internal System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.Label lblTasarimBilgi;
    }
}
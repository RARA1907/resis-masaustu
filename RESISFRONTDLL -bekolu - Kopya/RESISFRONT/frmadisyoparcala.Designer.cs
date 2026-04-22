namespace RESISFRONT
{
    partial class frmadisyoparcala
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
            this.listAdisyon = new System.Windows.Forms.ListView();
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader10 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader11 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lstmasa = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader12 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader13 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader14 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader15 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.sqlCom = new System.Data.SqlClient.SqlCommand();
            this.sqlCon = new System.Data.SqlClient.SqlConnection();
            this.sqlAdp = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
            this.btnKapat2 = new System.Windows.Forms.Button();
            this.txttutar = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.listMasaUrun = new System.Windows.Forms.ListView();
            this.columnHeader16 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader17 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader18 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader19 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader20 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader21 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader22 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btngerial = new System.Windows.Forms.Button();
            this.SuspendLayout();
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
            this.listAdisyon.Location = new System.Drawing.Point(444, 4);
            this.listAdisyon.Name = "listAdisyon";
            this.listAdisyon.Size = new System.Drawing.Size(408, 228);
            this.listAdisyon.TabIndex = 111;
            this.listAdisyon.UseCompatibleStateImageBehavior = false;
            this.listAdisyon.View = System.Windows.Forms.View.Details;
            this.listAdisyon.Click += new System.EventHandler(this.listAdisyon_Click);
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
            this.columnHeader6.Width = 245;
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
            this.columnHeader9.Text = "TİP";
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
            this.columnHeader14,
            this.columnHeader15});
            this.lstmasa.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lstmasa.ForeColor = System.Drawing.SystemColors.WindowText;
            this.lstmasa.FullRowSelect = true;
            this.lstmasa.GridLines = true;
            this.lstmasa.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lstmasa.Location = new System.Drawing.Point(3, 4);
            this.lstmasa.Name = "lstmasa";
            this.lstmasa.Size = new System.Drawing.Size(417, 228);
            this.lstmasa.TabIndex = 110;
            this.lstmasa.UseCompatibleStateImageBehavior = false;
            this.lstmasa.View = System.Windows.Forms.View.Details;
            this.lstmasa.SelectedIndexChanged += new System.EventHandler(this.lstmasa_SelectedIndexChanged);
            this.lstmasa.Click += new System.EventHandler(this.lstmasa_Click);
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
            this.columnHeader2.Width = 252;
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
            this.columnHeader12.Text = "TİP";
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
            // columnHeader15
            // 
            this.columnHeader15.Width = 0;
            // 
            // sqlCom
            // 
            this.sqlCom.Connection = this.sqlCon;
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
            // btnKapat2
            // 
            this.btnKapat2.AccessibleName = "KAPAT";
            this.btnKapat2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnKapat2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKapat2.ForeColor = System.Drawing.Color.LightGray;
            this.btnKapat2.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnKapat2.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnKapat2.Location = new System.Drawing.Point(187, 251);
            this.btnKapat2.Name = "btnKapat2";
            this.btnKapat2.Size = new System.Drawing.Size(163, 64);
            this.btnKapat2.TabIndex = 114;
            this.btnKapat2.Text = "KAPAT";
            this.btnKapat2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnKapat2.UseVisualStyleBackColor = false;
            this.btnKapat2.Click += new System.EventHandler(this.btnKapat2_Click);
            // 
            // txttutar
            // 
            this.txttutar.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txttutar.Location = new System.Drawing.Point(689, 263);
            this.txttutar.Name = "txttutar";
            this.txttutar.Size = new System.Drawing.Size(163, 35);
            this.txttutar.TabIndex = 115;
            this.txttutar.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // button1
            // 
            this.button1.AccessibleName = "KAYDET";
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.button1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.ForeColor = System.Drawing.Color.LightGray;
            this.button1.Image = global::RESISFRONT.Properties.Resources.isik;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.button1.Location = new System.Drawing.Point(3, 251);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(165, 64);
            this.button1.TabIndex = 116;
            this.button1.Text = "KAYDET";
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(456, 269);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(201, 29);
            this.label1.TabIndex = 117;
            this.label1.Text = "Ödenecek Tutar";
            // 
            // listMasaUrun
            // 
            this.listMasaUrun.BackColor = System.Drawing.Color.White;
            this.listMasaUrun.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listMasaUrun.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader16,
            this.columnHeader17,
            this.columnHeader18,
            this.columnHeader19,
            this.columnHeader20,
            this.columnHeader21,
            this.columnHeader22});
            this.listMasaUrun.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listMasaUrun.ForeColor = System.Drawing.SystemColors.WindowText;
            this.listMasaUrun.FullRowSelect = true;
            this.listMasaUrun.GridLines = true;
            this.listMasaUrun.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listMasaUrun.Location = new System.Drawing.Point(115, 321);
            this.listMasaUrun.Name = "listMasaUrun";
            this.listMasaUrun.Size = new System.Drawing.Size(598, 228);
            this.listMasaUrun.TabIndex = 118;
            this.listMasaUrun.UseCompatibleStateImageBehavior = false;
            this.listMasaUrun.View = System.Windows.Forms.View.Details;
            this.listMasaUrun.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            this.listMasaUrun.DoubleClick += new System.EventHandler(this.listView1_DoubleClick);
            // 
            // columnHeader16
            // 
            this.columnHeader16.Text = "urunid";
            this.columnHeader16.Width = 0;
            // 
            // columnHeader17
            // 
            this.columnHeader17.Tag = "URUN_ADI";
            this.columnHeader17.Text = "ÜRÜN ADI";
            this.columnHeader17.Width = 419;
            // 
            // columnHeader18
            // 
            this.columnHeader18.Tag = "ADET";
            this.columnHeader18.Text = "AD";
            this.columnHeader18.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeader18.Width = 48;
            // 
            // columnHeader19
            // 
            this.columnHeader19.Tag = "TUTAR";
            this.columnHeader19.Text = "TUTAR";
            this.columnHeader19.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeader19.Width = 89;
            // 
            // columnHeader20
            // 
            this.columnHeader20.Tag = "TIP";
            this.columnHeader20.Text = "TİP";
            this.columnHeader20.Width = 0;
            // 
            // columnHeader21
            // 
            this.columnHeader21.Text = "durum";
            this.columnHeader21.Width = 0;
            // 
            // columnHeader22
            // 
            this.columnHeader22.Text = "urunno";
            this.columnHeader22.Width = 0;
            // 
            // btngerial
            // 
            this.btngerial.AccessibleName = "";
            this.btngerial.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btngerial.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btngerial.ForeColor = System.Drawing.Color.LightGray;
            this.btngerial.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btngerial.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btngerial.Location = new System.Drawing.Point(396, 461);
            this.btngerial.Name = "btngerial";
            this.btngerial.Size = new System.Drawing.Size(165, 64);
            this.btngerial.TabIndex = 119;
            this.btngerial.Text = "GERİ AL";
            this.btngerial.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btngerial.UseVisualStyleBackColor = false;
            this.btngerial.Visible = false;
            this.btngerial.Click += new System.EventHandler(this.btngerial_Click);
            // 
            // frmadisyoparcala
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(864, 561);
            this.Controls.Add(this.listMasaUrun);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txttutar);
            this.Controls.Add(this.btnKapat2);
            this.Controls.Add(this.listAdisyon);
            this.Controls.Add(this.lstmasa);
            this.Controls.Add(this.btngerial);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmadisyoparcala";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmadisyoparcala_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnKapat2;
        private System.Windows.Forms.ListView listAdisyon;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.ColumnHeader columnHeader9;
        private System.Windows.Forms.ColumnHeader columnHeader10;
        private System.Windows.Forms.ColumnHeader columnHeader11;
        private System.Windows.Forms.ListView lstmasa;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader12;
        private System.Windows.Forms.ColumnHeader columnHeader13;
        private System.Windows.Forms.ColumnHeader columnHeader14;
        private System.Data.SqlClient.SqlCommand sqlCom;
        private System.Data.SqlClient.SqlConnection sqlCon;
        private System.Data.SqlClient.SqlDataAdapter sqlAdp;
        private System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        private System.Windows.Forms.TextBox txttutar;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ColumnHeader columnHeader15;
        private System.Windows.Forms.ListView listMasaUrun;
        private System.Windows.Forms.ColumnHeader columnHeader16;
        private System.Windows.Forms.ColumnHeader columnHeader17;
        private System.Windows.Forms.ColumnHeader columnHeader18;
        private System.Windows.Forms.ColumnHeader columnHeader19;
        private System.Windows.Forms.ColumnHeader columnHeader20;
        private System.Windows.Forms.ColumnHeader columnHeader21;
        private System.Windows.Forms.ColumnHeader columnHeader22;
        private System.Windows.Forms.Button btngerial;
    }
}
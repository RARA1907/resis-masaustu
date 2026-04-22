namespace RESISFRONT
{
    partial class frmKullaniciGiris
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmKullaniciGiris));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSil = new System.Windows.Forms.Button();
            this.btn0 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtKulKod = new System.Windows.Forms.TextBox();
            this.sqlAdp = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlCmd = new System.Data.SqlClient.SqlCommand();
            this.sqlCon = new System.Data.SqlClient.SqlConnection();
            this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
            this.dSet = new System.Data.DataSet();
            this.tbl_adisyon_dizayn = new System.Data.DataTable();
            this.dataColumn1 = new System.Data.DataColumn();
            this.dataColumn2 = new System.Data.DataColumn();
            this.dataColumn3 = new System.Data.DataColumn();
            this.btnDilSec = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnDilDosyaIslem = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnGiris = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbl_adisyon_dizayn)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.btnSil);
            this.panel1.Controls.Add(this.btn0);
            this.panel1.Controls.Add(this.btn9);
            this.panel1.Controls.Add(this.btn8);
            this.panel1.Controls.Add(this.btn7);
            this.panel1.Controls.Add(this.btn6);
            this.panel1.Controls.Add(this.btn5);
            this.panel1.Controls.Add(this.btn4);
            this.panel1.Controls.Add(this.btn3);
            this.panel1.Controls.Add(this.btn2);
            this.panel1.Controls.Add(this.btn1);
            this.panel1.Location = new System.Drawing.Point(400, 13);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(345, 292);
            this.panel1.TabIndex = 14;
            // 
            // btnSil
            // 
            this.btnSil.AccessibleName = "SIL";
            this.btnSil.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSil.BackgroundImage")));
            this.btnSil.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSil.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnSil.Location = new System.Drawing.Point(121, 224);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(214, 62);
            this.btnSil.TabIndex = 10;
            this.btnSil.Text = "SİL";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btn0
            // 
            this.btn0.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn0.BackgroundImage")));
            this.btn0.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn0.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn0.Image = global::RESISFRONT.Properties.Resources._0;
            this.btn0.Location = new System.Drawing.Point(10, 224);
            this.btn0.Name = "btn0";
            this.btn0.Size = new System.Drawing.Size(103, 62);
            this.btn0.TabIndex = 9;
            this.btn0.Click += new System.EventHandler(this.btn0_Click);
            // 
            // btn9
            // 
            this.btn9.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn9.BackgroundImage")));
            this.btn9.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn9.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn9.Image = global::RESISFRONT.Properties.Resources._9;
            this.btn9.Location = new System.Drawing.Point(232, 152);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(103, 64);
            this.btn9.TabIndex = 8;
            this.btn9.Click += new System.EventHandler(this.btn9_Click);
            // 
            // btn8
            // 
            this.btn8.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn8.BackgroundImage")));
            this.btn8.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn8.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn8.Image = global::RESISFRONT.Properties.Resources._8;
            this.btn8.Location = new System.Drawing.Point(121, 152);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(103, 64);
            this.btn8.TabIndex = 7;
            this.btn8.Click += new System.EventHandler(this.btn8_Click);
            // 
            // btn7
            // 
            this.btn7.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn7.BackgroundImage")));
            this.btn7.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn7.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn7.Image = global::RESISFRONT.Properties.Resources._7;
            this.btn7.Location = new System.Drawing.Point(10, 152);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(103, 64);
            this.btn7.TabIndex = 6;
            this.btn7.Click += new System.EventHandler(this.btn7_Click);
            // 
            // btn6
            // 
            this.btn6.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn6.BackgroundImage")));
            this.btn6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn6.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn6.Image = global::RESISFRONT.Properties.Resources._6;
            this.btn6.Location = new System.Drawing.Point(232, 80);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(103, 64);
            this.btn6.TabIndex = 5;
            this.btn6.Click += new System.EventHandler(this.btn6_Click);
            // 
            // btn5
            // 
            this.btn5.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn5.BackgroundImage")));
            this.btn5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn5.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn5.Image = global::RESISFRONT.Properties.Resources._5;
            this.btn5.Location = new System.Drawing.Point(121, 80);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(103, 64);
            this.btn5.TabIndex = 4;
            this.btn5.Click += new System.EventHandler(this.btn5_Click);
            // 
            // btn4
            // 
            this.btn4.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn4.BackgroundImage")));
            this.btn4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn4.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn4.Image = global::RESISFRONT.Properties.Resources._4;
            this.btn4.Location = new System.Drawing.Point(10, 80);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(103, 64);
            this.btn4.TabIndex = 3;
            this.btn4.Click += new System.EventHandler(this.btn4_Click);
            // 
            // btn3
            // 
            this.btn3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn3.BackgroundImage")));
            this.btn3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn3.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn3.Image = global::RESISFRONT.Properties.Resources._3;
            this.btn3.Location = new System.Drawing.Point(232, 8);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(103, 64);
            this.btn3.TabIndex = 2;
            this.btn3.Click += new System.EventHandler(this.btn3_Click);
            // 
            // btn2
            // 
            this.btn2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn2.BackgroundImage")));
            this.btn2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn2.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn2.Image = global::RESISFRONT.Properties.Resources._2;
            this.btn2.Location = new System.Drawing.Point(121, 8);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(103, 64);
            this.btn2.TabIndex = 1;
            this.btn2.Click += new System.EventHandler(this.btn2_Click);
            // 
            // btn1
            // 
            this.btn1.BackColor = System.Drawing.Color.Transparent;
            this.btn1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn1.BackgroundImage")));
            this.btn1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn1.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn1.Image = global::RESISFRONT.Properties.Resources._1;
            this.btn1.Location = new System.Drawing.Point(10, 8);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(103, 64);
            this.btn1.TabIndex = 0;
            this.btn1.UseVisualStyleBackColor = false;
            this.btn1.Click += new System.EventHandler(this.btn1_Click);
            // 
            // label2
            // 
            this.label2.AccessibleName = "KULLANICI_KODU";
            this.label2.Font = new System.Drawing.Font("Verdana", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(12, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(194, 44);
            this.label2.TabIndex = 16;
            this.label2.Text = "KULLANICI KODU";
            // 
            // txtKulKod
            // 
            this.txtKulKod.Font = new System.Drawing.Font("Verdana", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtKulKod.Location = new System.Drawing.Point(212, 72);
            this.txtKulKod.Name = "txtKulKod";
            this.txtKulKod.PasswordChar = '*';
            this.txtKulKod.Size = new System.Drawing.Size(175, 28);
            this.txtKulKod.TabIndex = 15;
            // 
            // sqlAdp
            // 
            this.sqlAdp.DeleteCommand = this.sqlCmd;
            this.sqlAdp.InsertCommand = this.sqlCmd;
            this.sqlAdp.SelectCommand = this.sqlCmd;
            this.sqlAdp.UpdateCommand = this.sqlUpdateCommand1;
            // 
            // sqlCmd
            // 
            this.sqlCmd.Connection = this.sqlCon;
            // 
            // sqlCon
            // 
            this.sqlCon.FireInfoMessageEventOnUserErrors = false;
            // 
            // dSet
            // 
            this.dSet.DataSetName = "NewDataSet";
            this.dSet.Tables.AddRange(new System.Data.DataTable[] {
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
            // btnDilSec
            // 
            this.btnDilSec.AccessibleName = "DIL_SECIMI";
            this.btnDilSec.Location = new System.Drawing.Point(14, 12);
            this.btnDilSec.Name = "btnDilSec";
            this.btnDilSec.Size = new System.Drawing.Size(75, 23);
            this.btnDilSec.TabIndex = 20;
            this.btnDilSec.Text = "Dil Se�imi";
            this.btnDilSec.UseVisualStyleBackColor = true;
            this.btnDilSec.Visible = false;
            this.btnDilSec.Click += new System.EventHandler(this.btnDilSec_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(95, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 13);
            this.label1.TabIndex = 21;
            this.label1.Text = "label1";
            this.label1.Visible = false;
            // 
            // btnDilDosyaIslem
            // 
            this.btnDilDosyaIslem.AccessibleName = "DIL_DOSYASI_ISLEMLERI";
            this.btnDilDosyaIslem.Location = new System.Drawing.Point(14, 41);
            this.btnDilDosyaIslem.Name = "btnDilDosyaIslem";
            this.btnDilDosyaIslem.Size = new System.Drawing.Size(142, 23);
            this.btnDilDosyaIslem.TabIndex = 22;
            this.btnDilDosyaIslem.Text = "Dil Dosyası İşlemleri";
            this.btnDilDosyaIslem.UseVisualStyleBackColor = true;
            this.btnDilDosyaIslem.Visible = false;
            this.btnDilDosyaIslem.Click += new System.EventHandler(this.btnDilDosyaIslem_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.AccessibleName = "";
            this.btnCikis.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnCikis.BackgroundImage")));
            this.btnCikis.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCikis.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikis.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCikis.Location = new System.Drawing.Point(212, 184);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(175, 116);
            this.btnCikis.TabIndex = 19;
            this.btnCikis.Text = "ÇIKIŞ";
            this.btnCikis.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnGiris
            // 
            this.btnGiris.AccessibleName = "";
            this.btnGiris.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnGiris.BackgroundImage")));
            this.btnGiris.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnGiris.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGiris.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGiris.Location = new System.Drawing.Point(14, 184);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(175, 116);
            this.btnGiris.TabIndex = 18;
            this.btnGiris.Text = "GİRİŞ";
            this.btnGiris.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmKullaniciGiris
            // 
            this.AccessibleName = "KULLANICI_GIRISI";
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(769, 333);
            this.Controls.Add(this.btnDilDosyaIslem);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnDilSec);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnGiris);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtKulKod);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Verdana", 8F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmKullaniciGiris";
            this.Opacity = 0.95D;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KULLANICI GİRİŞİ";
            this.Load += new System.EventHandler(this.frmKullaniciGiris_Load);
            this.Shown += new System.EventHandler(this.frmKullaniciGiris_Shown);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbl_adisyon_dizayn)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btn0;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.TextBox txtKulKod;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnGiris;
        private System.Data.SqlClient.SqlDataAdapter sqlAdp;
        private System.Data.SqlClient.SqlCommand sqlCmd;
        private System.Data.SqlClient.SqlConnection sqlCon;
        private System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        private System.Data.DataSet dSet;
        private System.Data.DataTable tbl_adisyon_dizayn;
        private System.Data.DataColumn dataColumn1;
        private System.Data.DataColumn dataColumn2;
        private System.Data.DataColumn dataColumn3;
        private System.Windows.Forms.Button btnDilSec;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnDilDosyaIslem;
    }
}
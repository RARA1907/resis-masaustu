namespace RESISFRONT
{
    partial class hizliiade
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(hizliiade));
            this.listUrun = new System.Windows.Forms.ListView();
            this.columnID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnAD = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnMIKTAR = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnTUTAR = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnKATEGORI = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.dtpson = new System.Windows.Forms.DateTimePicker();
            this.dtpilk = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnFatura = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnHesapKapat = new System.Windows.Forms.Button();
            this.sqlCon = new System.Data.SqlClient.SqlConnection();
            this.sqlCmd = new System.Data.SqlClient.SqlCommand();
            this.sqlAdp = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlDeleteCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlInsertCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
            this.txtiade = new KompLibGulsah.ParaText();
            this.txtbarkod = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // listUrun
            // 
            this.listUrun.BackColor = System.Drawing.Color.WhiteSmoke;
            this.listUrun.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listUrun.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnID,
            this.columnHeader2,
            this.columnAD,
            this.columnMIKTAR,
            this.columnTUTAR,
            this.columnKATEGORI,
            this.columnHeader1,
            this.columnHeader3});
            this.listUrun.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listUrun.FullRowSelect = true;
            this.listUrun.GridLines = true;
            this.listUrun.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listUrun.Location = new System.Drawing.Point(27, 166);
            this.listUrun.Margin = new System.Windows.Forms.Padding(4);
            this.listUrun.Name = "listUrun";
            this.listUrun.Size = new System.Drawing.Size(978, 477);
            this.listUrun.TabIndex = 29;
            this.listUrun.UseCompatibleStateImageBehavior = false;
            this.listUrun.View = System.Windows.Forms.View.Details;
            this.listUrun.SelectedIndexChanged += new System.EventHandler(this.listUrun_SelectedIndexChanged);
            this.listUrun.Click += new System.EventHandler(this.listUrun_Click);
            // 
            // columnID
            // 
            this.columnID.Text = "id";
            this.columnID.Width = 0;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "ÜRÜN KODU";
            this.columnHeader2.Width = 121;
            // 
            // columnAD
            // 
            this.columnAD.Tag = "URUN_ADI";
            this.columnAD.Text = "ÜRÜN ADI";
            this.columnAD.Width = 400;
            // 
            // columnMIKTAR
            // 
            this.columnMIKTAR.Tag = "MIKTAR";
            this.columnMIKTAR.Text = "MİKTAR";
            this.columnMIKTAR.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnMIKTAR.Width = 135;
            // 
            // columnTUTAR
            // 
            this.columnTUTAR.Tag = "TUTAR";
            this.columnTUTAR.Text = "TUTAR";
            this.columnTUTAR.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnTUTAR.Width = 104;
            // 
            // columnKATEGORI
            // 
            this.columnKATEGORI.Text = "SAAT";
            this.columnKATEGORI.Width = 125;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "TARİH";
            this.columnHeader1.Width = 117;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Width = 0;
            // 
            // dtpson
            // 
            this.dtpson.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpson.Location = new System.Drawing.Point(179, 43);
            this.dtpson.Margin = new System.Windows.Forms.Padding(4);
            this.dtpson.Name = "dtpson";
            this.dtpson.Size = new System.Drawing.Size(116, 22);
            this.dtpson.TabIndex = 30;
            // 
            // dtpilk
            // 
            this.dtpilk.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpilk.Location = new System.Drawing.Point(179, 13);
            this.dtpilk.Margin = new System.Windows.Forms.Padding(4);
            this.dtpilk.Name = "dtpilk";
            this.dtpilk.Size = new System.Drawing.Size(116, 22);
            this.dtpilk.TabIndex = 31;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(35, 19);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 16);
            this.label1.TabIndex = 32;
            this.label1.Text = "AÇILIŞ TARİHİ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(35, 49);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(126, 16);
            this.label2.TabIndex = 33;
            this.label2.Text = "KAPANIŞ TARİHİ";
            // 
            // btnFatura
            // 
            this.btnFatura.AccessibleName = "";
            this.btnFatura.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnFatura.BackgroundImage")));
            this.btnFatura.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFatura.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnFatura.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFatura.Location = new System.Drawing.Point(601, 108);
            this.btnFatura.Name = "btnFatura";
            this.btnFatura.Size = new System.Drawing.Size(252, 51);
            this.btnFatura.TabIndex = 65;
            this.btnFatura.Text = "İADE AL";
            this.btnFatura.Click += new System.EventHandler(this.btnFatura_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.AccessibleName = "CIKIS";
            this.btnCikis.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnCikis.BackgroundImage")));
            this.btnCikis.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCikis.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikis.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCikis.Location = new System.Drawing.Point(859, 108);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(146, 51);
            this.btnCikis.TabIndex = 64;
            this.btnCikis.Text = "ÇIKIŞ";
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // btnHesapKapat
            // 
            this.btnHesapKapat.AccessibleName = "";
            this.btnHesapKapat.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnHesapKapat.BackgroundImage")));
            this.btnHesapKapat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnHesapKapat.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHesapKapat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHesapKapat.Location = new System.Drawing.Point(38, 108);
            this.btnHesapKapat.Name = "btnHesapKapat";
            this.btnHesapKapat.Size = new System.Drawing.Size(302, 51);
            this.btnHesapKapat.TabIndex = 63;
            this.btnHesapKapat.Text = "BUL";
            this.btnHesapKapat.Click += new System.EventHandler(this.btnHesapKapat_Click);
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
            // txtiade
            // 
            this.txtiade.ArkaRenk = System.Drawing.Color.White;
            this.txtiade.Cercevesi = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtiade.DecimalSay = 2;
            this.txtiade.Deger = "0";
            this.txtiade.Fontu = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtiade.Location = new System.Drawing.Point(468, 123);
            this.txtiade.MaxLength = 32767;
            this.txtiade.Name = "txtiade";
            this.txtiade.ReadOnly = false;
            this.txtiade.Size = new System.Drawing.Size(107, 21);
            this.txtiade.TabIndex = 67;
            this.txtiade.YazıRenk = System.Drawing.SystemColors.WindowText;
            // 
            // txtbarkod
            // 
            this.txtbarkod.Location = new System.Drawing.Point(179, 71);
            this.txtbarkod.Name = "txtbarkod";
            this.txtbarkod.Size = new System.Drawing.Size(161, 22);
            this.txtbarkod.TabIndex = 68;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(35, 78);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 16);
            this.label3.TabIndex = 69;
            this.label3.Text = "ÜRÜN BARKOD";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(362, 128);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 16);
            this.label4.TabIndex = 70;
            this.label4.Text = "İade Tutarı";
            // 
            // hizliiade
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1018, 694);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtbarkod);
            this.Controls.Add(this.txtiade);
            this.Controls.Add(this.btnFatura);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnHesapKapat);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtpilk);
            this.Controls.Add(this.dtpson);
            this.Controls.Add(this.listUrun);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "hizliiade";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ürün İade İşlemi";
            this.Load += new System.EventHandler(this.hizliiade_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView listUrun;
        private System.Windows.Forms.ColumnHeader columnID;
        private System.Windows.Forms.ColumnHeader columnAD;
        private System.Windows.Forms.ColumnHeader columnMIKTAR;
        private System.Windows.Forms.ColumnHeader columnTUTAR;
        private System.Windows.Forms.ColumnHeader columnKATEGORI;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.DateTimePicker dtpson;
        private System.Windows.Forms.DateTimePicker dtpilk;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnFatura;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnHesapKapat;
        private System.Data.SqlClient.SqlConnection sqlCon;
        private System.Data.SqlClient.SqlCommand sqlCmd;
        private System.Data.SqlClient.SqlDataAdapter sqlAdp;
        private System.Data.SqlClient.SqlCommand sqlDeleteCommand1;
        private System.Data.SqlClient.SqlCommand sqlInsertCommand1;
        private System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private KompLibGulsah.ParaText txtiade;
        private System.Windows.Forms.TextBox txtbarkod;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}
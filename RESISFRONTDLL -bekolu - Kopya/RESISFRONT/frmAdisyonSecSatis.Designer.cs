namespace RESISFRONT
{
    partial class frmAdisyonSecSatis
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAdisyonSecSatis));
            this.sqlCon = new System.Data.SqlClient.SqlConnection();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnResmi = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnMusteri = new System.Windows.Forms.Button();
            this.lblEuro = new System.Windows.Forms.Label();
            this.lblDolar = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTnmId = new System.Windows.Forms.Label();
            this.btnindirimsiz = new System.Windows.Forms.Button();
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
            this.panel1.SuspendLayout();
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
            this.panel1.Controls.Add(this.btnResmi);
            this.panel1.Controls.Add(this.btnCikis);
            this.panel1.Controls.Add(this.btnMusteri);
            this.panel1.Controls.Add(this.lblEuro);
            this.panel1.Controls.Add(this.lblDolar);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lblTnmId);
            this.panel1.Controls.Add(this.btnindirimsiz);
            this.panel1.Controls.Add(this.btnIndirim2);
            this.panel1.Controls.Add(this.btnIndirim1);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(533, 625);
            this.panel1.TabIndex = 1;
            // 
            // btnResmi
            // 
            this.btnResmi.AccessibleName = "RESMI_ADISYON";
            this.btnResmi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnResmi.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnResmi.ForeColor = System.Drawing.Color.LightGray;
            this.btnResmi.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnResmi.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnResmi.Location = new System.Drawing.Point(12, 313);
            this.btnResmi.Name = "btnResmi";
            this.btnResmi.Size = new System.Drawing.Size(501, 105);
            this.btnResmi.TabIndex = 12;
            this.btnResmi.Text = "RESMÝ ADÝSYON";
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
            this.btnCikis.Location = new System.Drawing.Point(12, 439);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(501, 105);
            this.btnCikis.TabIndex = 10;
            this.btnCikis.Text = "ÇIKIÞ";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // btnMusteri
            // 
            this.btnMusteri.AccessibleName = "MUSTERI_SEC";
            this.btnMusteri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnMusteri.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMusteri.ForeColor = System.Drawing.Color.LightGray;
            this.btnMusteri.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnMusteri.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnMusteri.Location = new System.Drawing.Point(275, 14);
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
            this.lblDolar.Location = new System.Drawing.Point(272, 297);
            this.lblDolar.Name = "lblDolar";
            this.lblDolar.Size = new System.Drawing.Size(10, 13);
            this.lblDolar.TabIndex = 6;
            this.lblDolar.Text = " ";
            this.lblDolar.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(250, 149);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "label1";
            this.label1.Visible = false;
            // 
            // lblTnmId
            // 
            this.lblTnmId.AutoSize = true;
            this.lblTnmId.Location = new System.Drawing.Point(259, 128);
            this.lblTnmId.Name = "lblTnmId";
            this.lblTnmId.Size = new System.Drawing.Size(0, 13);
            this.lblTnmId.TabIndex = 3;
            this.lblTnmId.Visible = false;
            // 
            // btnindirimsiz
            // 
            this.btnindirimsiz.AccessibleName = "ADÝSYON 1";
            this.btnindirimsiz.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnindirimsiz.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnindirimsiz.ForeColor = System.Drawing.Color.LightGray;
            this.btnindirimsiz.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnindirimsiz.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnindirimsiz.Location = new System.Drawing.Point(12, 14);
            this.btnindirimsiz.Name = "btnindirimsiz";
            this.btnindirimsiz.Size = new System.Drawing.Size(239, 127);
            this.btnindirimsiz.TabIndex = 2;
            this.btnindirimsiz.Text = "ADÝSYON 1";
            this.btnindirimsiz.UseVisualStyleBackColor = false;
            this.btnindirimsiz.Click += new System.EventHandler(this.btnindirimsiz_Click);
            // 
            // btnIndirim2
            // 
            this.btnIndirim2.AccessibleName = "ADÝSYON 3";
            this.btnIndirim2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnIndirim2.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnIndirim2.ForeColor = System.Drawing.Color.LightGray;
            this.btnIndirim2.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnIndirim2.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnIndirim2.Location = new System.Drawing.Point(275, 167);
            this.btnIndirim2.Name = "btnIndirim2";
            this.btnIndirim2.Size = new System.Drawing.Size(238, 127);
            this.btnIndirim2.TabIndex = 1;
            this.btnIndirim2.Text = "ADÝSYON 3";
            this.btnIndirim2.UseVisualStyleBackColor = false;
            this.btnIndirim2.Click += new System.EventHandler(this.btnIndirim2_Click);
            // 
            // btnIndirim1
            // 
            this.btnIndirim1.AccessibleName = "ADÝSYON 2";
            this.btnIndirim1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnIndirim1.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnIndirim1.ForeColor = System.Drawing.Color.LightGray;
            this.btnIndirim1.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnIndirim1.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnIndirim1.Location = new System.Drawing.Point(12, 167);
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
            // frmAdisyonSecSatis
            // 
            this.AccessibleName = "ADÝSYON ÞATIÞ";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(525, 555);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAdisyonSecSatis";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HIZLI ÞATIÞ ADÝSYON SEÇÝM";
            this.Load += new System.EventHandler(this.frmAdisyonSecSatis_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbl_adisyon_dizayn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ds1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Data.SqlClient.SqlConnection sqlCon;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnMusteri;
        private System.Windows.Forms.Label lblEuro;
        private System.Windows.Forms.Label lblDolar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTnmId;
        private System.Windows.Forms.Button btnindirimsiz;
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
        private System.Windows.Forms.Button btnResmi;
    }
}
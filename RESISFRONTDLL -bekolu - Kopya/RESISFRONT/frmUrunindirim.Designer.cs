namespace RESISFRONT
{
    partial class frmUrunindirim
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUrunindirim));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnOndalık = new System.Windows.Forms.Button();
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
            this.txtAdisyonTutar = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtIndirimTutar = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.sqlCon = new System.Data.SqlClient.SqlConnection();
            this.sqlCmd = new System.Data.SqlClient.SqlCommand();
            this.sqlAdp = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlDeleteCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlInsertCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
            this.btniptal = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.btnOndalık);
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
            this.panel1.Location = new System.Drawing.Point(389, 29);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(345, 292);
            this.panel1.TabIndex = 16;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnOndalık
            // 
            this.btnOndalık.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnOndalık.BackgroundImage")));
            this.btnOndalık.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnOndalık.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOndalık.ForeColor = System.Drawing.Color.DarkRed;
            this.btnOndalık.Image = global::RESISFRONT.Properties.Resources.nokta;
            this.btnOndalık.Location = new System.Drawing.Point(121, 224);
            this.btnOndalık.Name = "btnOndalık";
            this.btnOndalık.Size = new System.Drawing.Size(103, 61);
            this.btnOndalık.TabIndex = 11;
            this.btnOndalık.Click += new System.EventHandler(this.btnOndalık_Click);
            // 
            // btnSil
            // 
            this.btnSil.AccessibleName = "SIL";
            this.btnSil.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSil.BackgroundImage")));
            this.btnSil.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSil.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnSil.Location = new System.Drawing.Point(232, 223);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(103, 62);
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
            // txtAdisyonTutar
            // 
            this.txtAdisyonTutar.BackColor = System.Drawing.Color.White;
            this.txtAdisyonTutar.Font = new System.Drawing.Font("Verdana", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAdisyonTutar.Location = new System.Drawing.Point(210, 73);
            this.txtAdisyonTutar.Name = "txtAdisyonTutar";
            this.txtAdisyonTutar.ReadOnly = true;
            this.txtAdisyonTutar.Size = new System.Drawing.Size(151, 28);
            this.txtAdisyonTutar.TabIndex = 18;
            this.txtAdisyonTutar.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label1
            // 
            this.label1.AccessibleName = "ADISYON_TUTAR";
            this.label1.Font = new System.Drawing.Font("Verdana", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(13, 73);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(203, 28);
            this.label1.TabIndex = 17;
            this.label1.Text = "ÜRÜN TUTAR";
            // 
            // txtIndirimTutar
            // 
            this.txtIndirimTutar.BackColor = System.Drawing.Color.White;
            this.txtIndirimTutar.Font = new System.Drawing.Font("Verdana", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtIndirimTutar.Location = new System.Drawing.Point(211, 108);
            this.txtIndirimTutar.Name = "txtIndirimTutar";
            this.txtIndirimTutar.ReadOnly = true;
            this.txtIndirimTutar.Size = new System.Drawing.Size(151, 28);
            this.txtIndirimTutar.TabIndex = 25;
            this.txtIndirimTutar.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label3
            // 
            this.label3.AccessibleName = "INDIRIM_TUTAR";
            this.label3.Font = new System.Drawing.Font("Verdana", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(13, 108);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(188, 28);
            this.label3.TabIndex = 24;
            this.label3.Text = "İNDİRİMLİ TUTAR";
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
            // btniptal
            // 
            this.btniptal.AccessibleName = "İPTAL";
            this.btniptal.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btniptal.BackgroundImage")));
            this.btniptal.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btniptal.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btniptal.Location = new System.Drawing.Point(139, 241);
            this.btniptal.Name = "btniptal";
            this.btniptal.Size = new System.Drawing.Size(110, 84);
            this.btniptal.TabIndex = 28;
            this.btniptal.Text = "İPTAL";
            this.btniptal.Click += new System.EventHandler(this.btniptal_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.AccessibleName = "KAYDET";
            this.btnKaydet.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnKaydet.BackgroundImage")));
            this.btnKaydet.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnKaydet.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.Location = new System.Drawing.Point(17, 241);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(117, 84);
            this.btnKaydet.TabIndex = 27;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.AccessibleName = "CIKIS";
            this.btnCikis.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnCikis.BackgroundImage")));
            this.btnCikis.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCikis.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikis.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCikis.Location = new System.Drawing.Point(253, 242);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(108, 83);
            this.btnCikis.TabIndex = 26;
            this.btnCikis.Text = "ÇIKIŞ";
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // frmUrunindirim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(756, 367);
            this.Controls.Add(this.btniptal);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.txtIndirimTutar);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtAdisyonTutar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Name = "frmUrunindirim";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ürün Bazlı İndirim";
            this.Load += new System.EventHandler(this.frmUrunindirim_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnOndalık;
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
        private System.Windows.Forms.TextBox txtAdisyonTutar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btniptal;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.TextBox txtIndirimTutar;
        private System.Windows.Forms.Label label3;
        private System.Data.SqlClient.SqlConnection sqlCon;
        private System.Data.SqlClient.SqlCommand sqlCmd;
        private System.Data.SqlClient.SqlDataAdapter sqlAdp;
        private System.Data.SqlClient.SqlCommand sqlDeleteCommand1;
        private System.Data.SqlClient.SqlCommand sqlInsertCommand1;
        private System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
    }
}
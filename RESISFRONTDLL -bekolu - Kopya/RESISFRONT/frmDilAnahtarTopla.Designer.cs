namespace RESISFRONT
{
    partial class frmDilAnahtarTopla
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDilAnahtarTopla));
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnBul = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtKalip = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // listBox1
            // 
            this.listBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBox1.FormattingEnabled = true;
            this.listBox1.HorizontalScrollbar = true;
            this.listBox1.Items.AddRange(new object[] {
            "frm.Yazarkasa.Designer.cs",
            "frmAdisyonBol.Designer.cs",
            "frmAdisyonSec.Designer.cs",
            "frmAdisyonSecPaket.Designer.cs",
            "frmAdisyonSecSatis.Designer.cs",
            "frmAdisyonÝzleme.Designer.cs",
            "frmAnaForm.Designer.cs",
            "frmCallerId.Designer.cs",
            "frmDilAnahtarTopla.Designer.cs",
            "frmDilIslem.designer.cs",
            "frmDilSec.designer.cs",
            "frmEkOzellik.Designer.cs",
            "frmFatura.Designer.cs",
            "frmFisBas.Designer.cs",
            "frmFiyatGor.Designer.cs",
            "frmGramajGiris.Designer.cs",
            "frmHataMesaji.Designer.cs",
            "frmHesapAktar.Designer.cs",
            "frmHesapKapat.Designer.cs",
            "frmHizliSatis.Designer.cs",
            "frmIade.Designer.cs",
            "frmIndirim.Designer.cs",
            "frmKullaniciGiris.Designer.cs",
            "frmKuverGiris.Designer.cs",
            "frmMenuDegisim.Designer.cs",
            "frmMusteriSec.Designer.cs",
            "frmPaket.Designer.cs",
            "frmSiparis.Designer.cs"});
            this.listBox1.Location = new System.Drawing.Point(3, 16);
            this.listBox1.Name = "listBox1";
            this.listBox1.ScrollAlwaysVisible = true;
            this.listBox1.Size = new System.Drawing.Size(236, 388);
            this.listBox1.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(170, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(46, 19);
            this.button1.TabIndex = 1;
            this.button1.Text = "Yenile";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox1
            // 
            this.textBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox1.Location = new System.Drawing.Point(3, 16);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBox1.Size = new System.Drawing.Size(223, 388);
            this.textBox1.TabIndex = 2;
            // 
            // btnBul
            // 
            this.btnBul.Location = new System.Drawing.Point(6, 3);
            this.btnBul.Name = "btnBul";
            this.btnBul.Size = new System.Drawing.Size(61, 54);
            this.btnBul.TabIndex = 3;
            this.btnBul.Text = "Kelimeleri Topla >";
            this.btnBul.UseVisualStyleBackColor = true;
            this.btnBul.Click += new System.EventHandler(this.btnBul_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.listBox1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(242, 407);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Form Listesi";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnBul);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(242, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(72, 407);
            this.panel1.TabIndex = 5;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.textBox1);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox2.Location = new System.Drawing.Point(314, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(229, 407);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Toplanan Anahtarlar";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtKalip);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Right;
            this.groupBox3.Location = new System.Drawing.Point(589, 0);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(240, 407);
            this.groupBox3.TabIndex = 7;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "groupBox3";
            // 
            // txtKalip
            // 
            this.txtKalip.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtKalip.Location = new System.Drawing.Point(3, 16);
            this.txtKalip.Multiline = true;
            this.txtKalip.Name = "txtKalip";
            this.txtKalip.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtKalip.Size = new System.Drawing.Size(234, 388);
            this.txtKalip.TabIndex = 3;
            // 
            // frmDilAnahtarTopla
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(829, 407);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmDilAnahtarTopla";
            this.Text = "frmDilAnahtarTopla";
            this.Load += new System.EventHandler(this.frmDilAnahtarTopla_Load);
            this.groupBox1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnBul;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtKalip;
    }
}
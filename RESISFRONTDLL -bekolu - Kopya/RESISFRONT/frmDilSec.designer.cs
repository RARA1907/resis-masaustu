namespace RESISFRONT
{
    partial class frmDilSec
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDilSec));
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btnKapat = new System.Windows.Forms.Button();
            this.btnSec = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lvDiller = new System.Windows.Forms.ListView();
            this.colDosyaAd = new System.Windows.Forms.ColumnHeader();
            this.colDilAd = new System.Windows.Forms.ColumnHeader();
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 215);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(234, 35);
            this.panel1.TabIndex = 0;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.btnKapat);
            this.panel4.Controls.Add(this.btnSec);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel4.Location = new System.Drawing.Point(67, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(167, 35);
            this.panel4.TabIndex = 2;
            // 
            // btnKapat
            // 
            this.btnKapat.AccessibleName = "KAPAT";
            this.btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnKapat.Location = new System.Drawing.Point(89, 6);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(75, 23);
            this.btnKapat.TabIndex = 1;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // btnSec
            // 
            this.btnSec.AccessibleName = "SEC";
            this.btnSec.Location = new System.Drawing.Point(8, 6);
            this.btnSec.Name = "btnSec";
            this.btnSec.Size = new System.Drawing.Size(75, 23);
            this.btnSec.TabIndex = 0;
            this.btnSec.Text = "Seç";
            this.btnSec.UseVisualStyleBackColor = true;
            this.btnSec.Click += new System.EventHandler(this.btnSec_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(234, 24);
            this.panel2.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AccessibleName = "KAYITLI_DIL_DOSYALARI";
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Kayýtlý Dil Dosyalarý";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.lvDiller);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 24);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(234, 191);
            this.panel3.TabIndex = 2;
            // 
            // lvDiller
            // 
            this.lvDiller.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colDosyaAd,
            this.colDilAd});
            this.lvDiller.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvDiller.FullRowSelect = true;
            this.lvDiller.GridLines = true;
            this.lvDiller.Location = new System.Drawing.Point(0, 0);
            this.lvDiller.Name = "lvDiller";
            this.lvDiller.Size = new System.Drawing.Size(234, 191);
            this.lvDiller.TabIndex = 0;
            this.lvDiller.UseCompatibleStateImageBehavior = false;
            this.lvDiller.View = System.Windows.Forms.View.Details;
            this.lvDiller.DoubleClick += new System.EventHandler(this.lvDiller_DoubleClick);
            // 
            // colDosyaAd
            // 
            this.colDosyaAd.Text = "Dil Dosyasý Adres";
            this.colDosyaAd.Width = 0;
            // 
            // colDilAd
            // 
            this.colDilAd.Tag = "DIL";
            this.colDilAd.Text = "Dil";
            this.colDilAd.Width = 208;
            // 
            // frmDilSec
            // 
            this.AcceptButton = this.btnSec;
            this.AccessibleName = "DIL_SECIMI";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnKapat;
            this.ClientSize = new System.Drawing.Size(234, 250);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDilSec";
            this.Text = "Dil Seçimi";
            this.Load += new System.EventHandler(this.frmDilSec_Load);
            this.panel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.Button btnSec;
        private System.Windows.Forms.ListView lvDiller;
        private System.Windows.Forms.ColumnHeader colDosyaAd;
        private System.Windows.Forms.ColumnHeader colDilAd;
        private System.Windows.Forms.Panel panel4;
    }
}
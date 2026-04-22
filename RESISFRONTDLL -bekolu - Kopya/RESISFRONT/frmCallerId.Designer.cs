namespace RESISFRONT
{
    partial class frmCallerId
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCallerId));
            this.groupForm = new System.Windows.Forms.GroupBox();
            this.button2 = new System.Windows.Forms.Button();
            this.listGelen = new System.Windows.Forms.ListView();
            this.columnHat = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnSaat = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnNumara = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.index = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label2 = new System.Windows.Forms.Label();
            this.btnPaket = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            this.UyariLB = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.groupForm.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupForm
            // 
            this.groupForm.AccessibleName = "GELEN_ARAMALAR";
            this.groupForm.Controls.Add(this.button2);
            this.groupForm.Controls.Add(this.listGelen);
            this.groupForm.Controls.Add(this.label2);
            this.groupForm.Controls.Add(this.btnPaket);
            this.groupForm.Controls.Add(this.btnKapat);
            this.groupForm.ForeColor = System.Drawing.Color.Black;
            this.groupForm.Location = new System.Drawing.Point(4, 39);
            this.groupForm.Name = "groupForm";
            this.groupForm.Size = new System.Drawing.Size(252, 208);
            this.groupForm.TabIndex = 0;
            this.groupForm.TabStop = false;
            this.groupForm.Text = "GELEN ARAMALAR";
            this.groupForm.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // button2
            // 
            this.button2.AccessibleName = "";
            this.button2.BackColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(6, 167);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 32);
            this.button2.TabIndex = 8;
            this.button2.Text = "HIZLI";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // listGelen
            // 
            this.listGelen.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHat,
            this.columnSaat,
            this.columnNumara,
            this.index,
            this.columnHeader1});
            this.listGelen.FullRowSelect = true;
            this.listGelen.GridLines = true;
            this.listGelen.Location = new System.Drawing.Point(6, 20);
            this.listGelen.Name = "listGelen";
            this.listGelen.Size = new System.Drawing.Size(239, 141);
            this.listGelen.TabIndex = 4;
            this.listGelen.UseCompatibleStateImageBehavior = false;
            this.listGelen.View = System.Windows.Forms.View.Details;
            // 
            // columnHat
            // 
            this.columnHat.Tag = "HAT_KISALTMA";
            this.columnHat.Text = "H";
            this.columnHat.Width = 25;
            // 
            // columnSaat
            // 
            this.columnSaat.Tag = "SAAT";
            this.columnSaat.Text = "SAAT";
            this.columnSaat.Width = 50;
            // 
            // columnNumara
            // 
            this.columnNumara.Tag = "TELEFON";
            this.columnNumara.Text = "TELEFON";
            this.columnNumara.Width = 85;
            // 
            // index
            // 
            this.index.Text = "index";
            this.index.Width = 0;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Tag = "MUSTERI";
            this.columnHeader1.Text = "MÜŞTERİ";
            this.columnHeader1.Width = 75;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(8, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(227, 30);
            this.label2.TabIndex = 7;
            this.label2.Text = "ARAMALARI SEÇMEK İÇİN BU MODÜLDEN ÇIKINIZ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPaket
            // 
            this.btnPaket.AccessibleName = "PAKET";
            this.btnPaket.BackColor = System.Drawing.Color.White;
            this.btnPaket.Location = new System.Drawing.Point(90, 167);
            this.btnPaket.Name = "btnPaket";
            this.btnPaket.Size = new System.Drawing.Size(75, 32);
            this.btnPaket.TabIndex = 1;
            this.btnPaket.Text = "PAKET";
            this.btnPaket.UseVisualStyleBackColor = false;
            this.btnPaket.Click += new System.EventHandler(this.btnPaket_Click);
            // 
            // btnKapat
            // 
            this.btnKapat.AccessibleName = "KAPAT";
            this.btnKapat.Location = new System.Drawing.Point(171, 167);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(75, 32);
            this.btnKapat.TabIndex = 2;
            this.btnKapat.Text = "KAPAT";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // UyariLB
            // 
            this.UyariLB.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.UyariLB.Location = new System.Drawing.Point(10, 36);
            this.UyariLB.Name = "UyariLB";
            this.UyariLB.Size = new System.Drawing.Size(238, 20);
            this.UyariLB.TabIndex = 7;
            this.UyariLB.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.UyariLB.Click += new System.EventHandler(this.label3_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Red;
            this.button1.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.Location = new System.Drawing.Point(-1, -1);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(262, 34);
            this.button1.TabIndex = 8;
            this.button1.Text = "PAKET SERVİS ARAMANIZ VARDIR";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmCallerId
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Red;
            this.ClientSize = new System.Drawing.Size(260, 250);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.UyariLB);
            this.Controls.Add(this.groupForm);
            this.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCallerId";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GELEN ARAMALAR";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.frmCallerId_Load);
            this.MouseEnter += new System.EventHandler(this.frmCallerId_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.frmCallerId_MouseLeave);
            this.MouseHover += new System.EventHandler(this.frmCallerId_MouseHover);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.frmCallerId_MouseMove);
            this.groupForm.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnPaket;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.ColumnHeader columnHat;
        private System.Windows.Forms.ColumnHeader columnSaat;
        private System.Windows.Forms.ColumnHeader columnNumara;
        public System.Windows.Forms.ListView listGelen;
        public System.Windows.Forms.GroupBox groupForm;
        public System.Windows.Forms.Label UyariLB;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ColumnHeader index;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.Button button2;
    }
}
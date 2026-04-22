namespace RESISFRONT
{
    partial class frmIadeAdet
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmIadeAdet));
            this.pnAdet = new System.Windows.Forms.Panel();
            this.lblOrjinalAdet = new KompLibGulsah.ParaText();
            this.label2 = new System.Windows.Forms.Label();
            this.lblSatirdakiBaslik = new System.Windows.Forms.Label();
            this.btnKapat = new System.Windows.Forms.Button();
            this.txtAdet = new KompLibGulsah.ParaText();
            this.label1 = new System.Windows.Forms.Label();
            this.pnKlavye = new System.Windows.Forms.Panel();
            this.btnDecimal = new System.Windows.Forms.Button();
            this.btnAdetSil = new System.Windows.Forms.Button();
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
            this.pnAdet.SuspendLayout();
            this.pnKlavye.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnAdet
            // 
            this.pnAdet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.pnAdet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnAdet.Controls.Add(this.lblOrjinalAdet);
            this.pnAdet.Controls.Add(this.lblSatirdakiBaslik);
            this.pnAdet.Controls.Add(this.label2);
            this.pnAdet.Controls.Add(this.btnKapat);
            this.pnAdet.Controls.Add(this.txtAdet);
            this.pnAdet.Controls.Add(this.label1);
            this.pnAdet.Controls.Add(this.pnKlavye);
            this.pnAdet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnAdet.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.pnAdet.Location = new System.Drawing.Point(0, 0);
            this.pnAdet.Name = "pnAdet";
            this.pnAdet.Size = new System.Drawing.Size(600, 430);
            this.pnAdet.TabIndex = 31;
            // 
            // lblOrjinalAdet
            // 
            this.lblOrjinalAdet.ArkaRenk = System.Drawing.Color.White;
            this.lblOrjinalAdet.Cercevesi = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblOrjinalAdet.DecimalSay = 2;
            this.lblOrjinalAdet.Deger = "0";
            this.lblOrjinalAdet.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOrjinalAdet.Fontu = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOrjinalAdet.Location = new System.Drawing.Point(20, 86);
            this.lblOrjinalAdet.MaxLength = 32767;
            this.lblOrjinalAdet.Name = "lblOrjinalAdet";
            this.lblOrjinalAdet.ReadOnly = true;
            this.lblOrjinalAdet.Size = new System.Drawing.Size(240, 38);
            this.lblOrjinalAdet.TabIndex = 16;
            // 
            // lblSatirdakiBaslik
            // 
            this.lblSatirdakiBaslik.AutoSize = false;
            this.lblSatirdakiBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSatirdakiBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblSatirdakiBaslik.Location = new System.Drawing.Point(20, 62);
            this.lblSatirdakiBaslik.Name = "lblSatirdakiBaslik";
            this.lblSatirdakiBaslik.Size = new System.Drawing.Size(240, 22);
            this.lblSatirdakiBaslik.TabIndex = 17;
            this.lblSatirdakiBaslik.Text = "Sat\u0131rdaki adet";
            this.lblSatirdakiBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.AccessibleName = "ADET";
            this.label2.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(99)))), ((int)(((byte)(177)))));
            this.label2.Location = new System.Drawing.Point(20, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(240, 46);
            this.label2.TabIndex = 15;
            this.label2.Text = "ADET";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnKapat
            // 
            this.btnKapat.AccessibleName = "KAPAT";
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(120)))), ((int)(((byte)(180)))));
            this.btnKapat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(100)))), ((int)(((byte)(155)))));
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKapat.ForeColor = System.Drawing.Color.White;
            this.btnKapat.Location = new System.Drawing.Point(20, 352);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(240, 68);
            this.btnKapat.TabIndex = 14;
            this.btnKapat.Text = "KAPAT";
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // txtAdet
            // 
            this.txtAdet.ArkaRenk = System.Drawing.Color.White;
            this.txtAdet.Cercevesi = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAdet.DecimalSay = 2;
            this.txtAdet.Deger = "0";
            this.txtAdet.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAdet.Fontu = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAdet.Location = new System.Drawing.Point(20, 156);
            this.txtAdet.MaxLength = 32767;
            this.txtAdet.Name = "txtAdet";
            this.txtAdet.ReadOnly = false;
            this.txtAdet.Size = new System.Drawing.Size(240, 40);
            this.txtAdet.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AccessibleName = "ADET";
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label1.Location = new System.Drawing.Point(20, 128);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(240, 22);
            this.label1.TabIndex = 1;
            this.label1.Text = "\u0130ade edilecek adet";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnKlavye: dokunmatik 88x68, 8px aralik (hizli satis / gramaj ile uyumlu)
            // 
            this.pnKlavye.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.pnKlavye.Controls.Add(this.btnDecimal);
            this.pnKlavye.Controls.Add(this.btnAdetSil);
            this.pnKlavye.Controls.Add(this.btn0);
            this.pnKlavye.Controls.Add(this.btn9);
            this.pnKlavye.Controls.Add(this.btn8);
            this.pnKlavye.Controls.Add(this.btn7);
            this.pnKlavye.Controls.Add(this.btn6);
            this.pnKlavye.Controls.Add(this.btn5);
            this.pnKlavye.Controls.Add(this.btn4);
            this.pnKlavye.Controls.Add(this.btn3);
            this.pnKlavye.Controls.Add(this.btn2);
            this.pnKlavye.Controls.Add(this.btn1);
            this.pnKlavye.Location = new System.Drawing.Point(272, 8);
            this.pnKlavye.Name = "pnKlavye";
            this.pnKlavye.Size = new System.Drawing.Size(304, 322);
            this.pnKlavye.TabIndex = 0;
            // 
            // btnDecimal
            // 
            this.btnDecimal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(250)))), ((int)(((byte)(235)))));
            this.btnDecimal.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(175)))), ((int)(((byte)(130)))));
            this.btnDecimal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDecimal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDecimal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(0)))));
            this.btnDecimal.Location = new System.Drawing.Point(104, 236);
            this.btnDecimal.Name = "btnDecimal";
            this.btnDecimal.Size = new System.Drawing.Size(88, 68);
            this.btnDecimal.TabIndex = 14;
            this.btnDecimal.Text = ".";
            this.btnDecimal.UseVisualStyleBackColor = false;
            this.btnDecimal.Click += new System.EventHandler(this.btnDecimal_Click);
            // 
            // btnAdetSil
            // 
            this.btnAdetSil.AccessibleName = "SIL";
            this.btnAdetSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(228)))), ((int)(((byte)(220)))));
            this.btnAdetSil.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(140)))), ((int)(((byte)(120)))));
            this.btnAdetSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdetSil.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAdetSil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(40)))), ((int)(((byte)(30)))));
            this.btnAdetSil.Location = new System.Drawing.Point(200, 236);
            this.btnAdetSil.Name = "btnAdetSil";
            this.btnAdetSil.Size = new System.Drawing.Size(88, 68);
            this.btnAdetSil.TabIndex = 13;
            this.btnAdetSil.Text = "S\u0130L";
            this.btnAdetSil.UseVisualStyleBackColor = false;
            this.btnAdetSil.Click += new System.EventHandler(this.btnAdetSil_Click);
            // 
            // btn0
            // 
            this.btn0.BackColor = System.Drawing.Color.White;
            this.btn0.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.btn0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn0.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btn0.Location = new System.Drawing.Point(8, 236);
            this.btn0.Name = "btn0";
            this.btn0.Size = new System.Drawing.Size(88, 68);
            this.btn0.TabIndex = 12;
            this.btn0.Text = "0";
            this.btn0.UseVisualStyleBackColor = false;
            this.btn0.Click += new System.EventHandler(this.btn0_Click);
            // 
            // btn9
            // 
            this.btn9.BackColor = System.Drawing.Color.White;
            this.btn9.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.btn9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn9.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btn9.Location = new System.Drawing.Point(200, 160);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(88, 68);
            this.btn9.TabIndex = 11;
            this.btn9.Text = "9";
            this.btn9.UseVisualStyleBackColor = false;
            this.btn9.Click += new System.EventHandler(this.btn9_Click);
            // 
            // btn8
            // 
            this.btn8.BackColor = System.Drawing.Color.White;
            this.btn8.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.btn8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn8.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btn8.Location = new System.Drawing.Point(104, 160);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(88, 68);
            this.btn8.TabIndex = 10;
            this.btn8.Text = "8";
            this.btn8.UseVisualStyleBackColor = false;
            this.btn8.Click += new System.EventHandler(this.btn8_Click);
            // 
            // btn7
            // 
            this.btn7.BackColor = System.Drawing.Color.White;
            this.btn7.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.btn7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn7.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btn7.Location = new System.Drawing.Point(8, 160);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(88, 68);
            this.btn7.TabIndex = 9;
            this.btn7.Text = "7";
            this.btn7.UseVisualStyleBackColor = false;
            this.btn7.Click += new System.EventHandler(this.btn7_Click);
            // 
            // btn6
            // 
            this.btn6.BackColor = System.Drawing.Color.White;
            this.btn6.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.btn6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn6.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btn6.Location = new System.Drawing.Point(200, 84);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(88, 68);
            this.btn6.TabIndex = 8;
            this.btn6.Text = "6";
            this.btn6.UseVisualStyleBackColor = false;
            this.btn6.Click += new System.EventHandler(this.btn6_Click);
            // 
            // btn5
            // 
            this.btn5.BackColor = System.Drawing.Color.White;
            this.btn5.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.btn5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn5.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btn5.Location = new System.Drawing.Point(104, 84);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(88, 68);
            this.btn5.TabIndex = 7;
            this.btn5.Text = "5";
            this.btn5.UseVisualStyleBackColor = false;
            this.btn5.Click += new System.EventHandler(this.btn5_Click);
            // 
            // btn4
            // 
            this.btn4.BackColor = System.Drawing.Color.White;
            this.btn4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.btn4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn4.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btn4.Location = new System.Drawing.Point(8, 84);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(88, 68);
            this.btn4.TabIndex = 6;
            this.btn4.Text = "4";
            this.btn4.UseVisualStyleBackColor = false;
            this.btn4.Click += new System.EventHandler(this.btn4_Click);
            // 
            // btn3
            // 
            this.btn3.BackColor = System.Drawing.Color.White;
            this.btn3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.btn3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn3.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btn3.Location = new System.Drawing.Point(200, 8);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(88, 68);
            this.btn3.TabIndex = 4;
            this.btn3.Text = "3";
            this.btn3.UseVisualStyleBackColor = false;
            this.btn3.Click += new System.EventHandler(this.btn3_Click);
            // 
            // btn2
            // 
            this.btn2.BackColor = System.Drawing.Color.White;
            this.btn2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.btn2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn2.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btn2.Location = new System.Drawing.Point(104, 8);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(88, 68);
            this.btn2.TabIndex = 3;
            this.btn2.Text = "2";
            this.btn2.UseVisualStyleBackColor = false;
            this.btn2.Click += new System.EventHandler(this.btn2_Click);
            // 
            // btn1
            // 
            this.btn1.BackColor = System.Drawing.Color.White;
            this.btn1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.btn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn1.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btn1.Location = new System.Drawing.Point(8, 8);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(88, 68);
            this.btn1.TabIndex = 1;
            this.btn1.Text = "1";
            this.btn1.UseVisualStyleBackColor = false;
            this.btn1.Click += new System.EventHandler(this.btn1_Click);
            // 
            // frmIadeAdet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(600, 430);
            this.MinimumSize = new System.Drawing.Size(600, 430);
            this.ControlBox = false;
            this.Controls.Add(this.pnAdet);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmIadeAdet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "\u0130ade / \u0130ptal \u2014 adet giri\u015Fi";
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmIadeAdet_FormClosing);
            this.Load += new System.EventHandler(this.frmIadeAdet_Load);
            this.pnAdet.ResumeLayout(false);
            this.pnAdet.PerformLayout();
            this.pnKlavye.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnAdet;
        private System.Windows.Forms.Button btnKapat;
        private KompLibGulsah.ParaText txtAdet;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnKlavye;
        private System.Windows.Forms.Button btnAdetSil;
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
        private KompLibGulsah.ParaText lblOrjinalAdet;
        private System.Windows.Forms.Button btnDecimal;
        private System.Windows.Forms.Label lblSatirdakiBaslik;
    }
}

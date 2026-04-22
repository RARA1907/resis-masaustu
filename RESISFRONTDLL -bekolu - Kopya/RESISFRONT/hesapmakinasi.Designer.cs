namespace RESISFRONT
{
    partial class hesapmakinasi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(hesapmakinasi));
            this.panel2 = new System.Windows.Forms.Panel();
            this.rdb5 = new System.Windows.Forms.RadioButton();
            this.rdb10 = new System.Windows.Forms.RadioButton();
            this.rdb20 = new System.Windows.Forms.RadioButton();
            this.rdb50 = new System.Windows.Forms.RadioButton();
            this.rdb100 = new System.Windows.Forms.RadioButton();
            this.RDB200 = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtparaustu = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txthesap = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txttutar = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnsil = new System.Windows.Forms.Button();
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
            this.btnvirgul = new System.Windows.Forms.Button();
            this.btnhesapla = new System.Windows.Forms.Button();
            this.btnclose = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.rdb5);
            this.panel2.Controls.Add(this.rdb10);
            this.panel2.Controls.Add(this.rdb20);
            this.panel2.Controls.Add(this.rdb50);
            this.panel2.Controls.Add(this.rdb100);
            this.panel2.Controls.Add(this.RDB200);
            this.panel2.Location = new System.Drawing.Point(12, 410);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(500, 59);
            this.panel2.TabIndex = 47;
            // 
            // rdb5
            // 
            this.rdb5.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rdb5.Location = new System.Drawing.Point(427, 1);
            this.rdb5.Name = "rdb5";
            this.rdb5.Size = new System.Drawing.Size(70, 55);
            this.rdb5.TabIndex = 57;
            this.rdb5.Text = "5";
            this.rdb5.CheckedChanged += new System.EventHandler(this.RDB200_CheckedChanged);
            // 
            // rdb10
            // 
            this.rdb10.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rdb10.Location = new System.Drawing.Point(332, 1);
            this.rdb10.Name = "rdb10";
            this.rdb10.Size = new System.Drawing.Size(70, 55);
            this.rdb10.TabIndex = 56;
            this.rdb10.Text = "10";
            this.rdb10.CheckedChanged += new System.EventHandler(this.RDB200_CheckedChanged);
            // 
            // rdb20
            // 
            this.rdb20.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rdb20.Location = new System.Drawing.Point(256, 2);
            this.rdb20.Name = "rdb20";
            this.rdb20.Size = new System.Drawing.Size(70, 54);
            this.rdb20.TabIndex = 55;
            this.rdb20.Text = "20";
            this.rdb20.CheckedChanged += new System.EventHandler(this.RDB200_CheckedChanged);
            // 
            // rdb50
            // 
            this.rdb50.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rdb50.Location = new System.Drawing.Point(180, 1);
            this.rdb50.Name = "rdb50";
            this.rdb50.Size = new System.Drawing.Size(70, 55);
            this.rdb50.TabIndex = 54;
            this.rdb50.Text = "50";
            this.rdb50.CheckedChanged += new System.EventHandler(this.RDB200_CheckedChanged);
            // 
            // rdb100
            // 
            this.rdb100.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rdb100.Location = new System.Drawing.Point(96, 1);
            this.rdb100.Name = "rdb100";
            this.rdb100.Size = new System.Drawing.Size(70, 55);
            this.rdb100.TabIndex = 53;
            this.rdb100.Text = "100";
            this.rdb100.CheckedChanged += new System.EventHandler(this.RDB200_CheckedChanged);
            // 
            // RDB200
            // 
            this.RDB200.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.RDB200.Location = new System.Drawing.Point(15, 1);
            this.RDB200.Name = "RDB200";
            this.RDB200.Size = new System.Drawing.Size(70, 55);
            this.RDB200.TabIndex = 52;
            this.RDB200.Text = "200";
            this.RDB200.CheckedChanged += new System.EventHandler(this.RDB200_CheckedChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnhesapla);
            this.panel1.Controls.Add(this.txtparaustu);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txthesap);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txttutar);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.btnsil);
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
            this.panel1.Controls.Add(this.btnvirgul);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(500, 392);
            this.panel1.TabIndex = 48;
            // 
            // txtparaustu
            // 
            this.txtparaustu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtparaustu.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtparaustu.Location = new System.Drawing.Point(230, 105);
            this.txtparaustu.Name = "txtparaustu";
            this.txtparaustu.Size = new System.Drawing.Size(240, 32);
            this.txtparaustu.TabIndex = 40;
            this.txtparaustu.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label3.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Image = ((System.Drawing.Image)(resources.GetObject("label3.Image")));
            this.label3.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label3.Location = new System.Drawing.Point(8, 111);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(196, 24);
            this.label3.TabIndex = 39;
            this.label3.Text = "PARA ÜSTÜ";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txthesap
            // 
            this.txthesap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txthesap.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txthesap.Location = new System.Drawing.Point(230, 29);
            this.txthesap.Name = "txthesap";
            this.txthesap.Size = new System.Drawing.Size(240, 32);
            this.txthesap.TabIndex = 38;
            this.txthesap.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label1.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Image = ((System.Drawing.Image)(resources.GetObject("label1.Image")));
            this.label1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label1.Location = new System.Drawing.Point(8, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(196, 24);
            this.label1.TabIndex = 37;
            this.label1.Text = "HESAP TUTARI";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txttutar
            // 
            this.txttutar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttutar.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txttutar.Location = new System.Drawing.Point(230, 67);
            this.txttutar.Name = "txttutar";
            this.txttutar.Size = new System.Drawing.Size(240, 32);
            this.txttutar.TabIndex = 36;
            this.txttutar.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label2.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Image = ((System.Drawing.Image)(resources.GetObject("label2.Image")));
            this.label2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label2.Location = new System.Drawing.Point(8, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(196, 24);
            this.label2.TabIndex = 13;
            this.label2.Tag = " ";
            this.label2.Text = "ALINAN  TUTAR";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnsil
            // 
            this.btnsil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnsil.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnsil.Location = new System.Drawing.Point(413, 306);
            this.btnsil.Name = "btnsil";
            this.btnsil.Size = new System.Drawing.Size(70, 72);
            this.btnsil.TabIndex = 10;
            this.btnsil.Text = "SİL";
            this.btnsil.Click += new System.EventHandler(this.btnsil_Click);
            // 
            // btn0
            // 
            this.btn0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn0.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn0.Location = new System.Drawing.Point(253, 306);
            this.btn0.Name = "btn0";
            this.btn0.Size = new System.Drawing.Size(70, 72);
            this.btn0.TabIndex = 9;
            this.btn0.Text = "0";
            this.btn0.Click += new System.EventHandler(this.btn1_Click);
            // 
            // btn9
            // 
            this.btn9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn9.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn9.Location = new System.Drawing.Point(173, 306);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(70, 72);
            this.btn9.TabIndex = 8;
            this.btn9.Text = "9";
            this.btn9.Click += new System.EventHandler(this.btn1_Click);
            // 
            // btn8
            // 
            this.btn8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn8.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn8.Location = new System.Drawing.Point(93, 306);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(70, 72);
            this.btn8.TabIndex = 7;
            this.btn8.Text = "8";
            this.btn8.Click += new System.EventHandler(this.btn1_Click);
            // 
            // btn7
            // 
            this.btn7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn7.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn7.Location = new System.Drawing.Point(13, 306);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(70, 72);
            this.btn7.TabIndex = 6;
            this.btn7.Text = "7";
            this.btn7.Click += new System.EventHandler(this.btn1_Click);
            // 
            // btn6
            // 
            this.btn6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn6.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn6.Location = new System.Drawing.Point(413, 218);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(70, 72);
            this.btn6.TabIndex = 5;
            this.btn6.Text = "6";
            this.btn6.Click += new System.EventHandler(this.btn1_Click);
            // 
            // btn5
            // 
            this.btn5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn5.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn5.Location = new System.Drawing.Point(333, 218);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(70, 72);
            this.btn5.TabIndex = 4;
            this.btn5.Text = "5";
            this.btn5.Click += new System.EventHandler(this.btn1_Click);
            // 
            // btn4
            // 
            this.btn4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn4.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn4.Location = new System.Drawing.Point(253, 218);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(70, 72);
            this.btn4.TabIndex = 3;
            this.btn4.Text = "4";
            this.btn4.Click += new System.EventHandler(this.btn1_Click);
            // 
            // btn3
            // 
            this.btn3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn3.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn3.Location = new System.Drawing.Point(173, 218);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(70, 72);
            this.btn3.TabIndex = 2;
            this.btn3.Text = "3";
            this.btn3.Click += new System.EventHandler(this.btn1_Click);
            // 
            // btn2
            // 
            this.btn2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn2.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn2.Location = new System.Drawing.Point(93, 218);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(70, 72);
            this.btn2.TabIndex = 1;
            this.btn2.Text = "2";
            this.btn2.Click += new System.EventHandler(this.btn1_Click);
            // 
            // btn1
            // 
            this.btn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn1.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn1.Location = new System.Drawing.Point(13, 218);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(70, 72);
            this.btn1.TabIndex = 0;
            this.btn1.Text = "1";
            this.btn1.Click += new System.EventHandler(this.btn1_Click);
            // 
            // btnvirgul
            // 
            this.btnvirgul.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnvirgul.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnvirgul.Location = new System.Drawing.Point(333, 306);
            this.btnvirgul.Name = "btnvirgul";
            this.btnvirgul.Size = new System.Drawing.Size(70, 72);
            this.btnvirgul.TabIndex = 11;
            this.btnvirgul.Text = ".";
            this.btnvirgul.Click += new System.EventHandler(this.btnvirgul_Click);
            // 
            // btnhesapla
            // 
            this.btnhesapla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnhesapla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnhesapla.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnhesapla.Image = ((System.Drawing.Image)(resources.GetObject("btnhesapla.Image")));
            this.btnhesapla.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnhesapla.Location = new System.Drawing.Point(15, 148);
            this.btnhesapla.Name = "btnhesapla";
            this.btnhesapla.Size = new System.Drawing.Size(455, 52);
            this.btnhesapla.TabIndex = 41;
            this.btnhesapla.Text = "HESAPLA";
            this.btnhesapla.UseVisualStyleBackColor = false;
            this.btnhesapla.Click += new System.EventHandler(this.btnhesapla_Click);
            // 
            // btnclose
            // 
            this.btnclose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnclose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclose.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnclose.Image = ((System.Drawing.Image)(resources.GetObject("btnclose.Image")));
            this.btnclose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnclose.Location = new System.Drawing.Point(12, 475);
            this.btnclose.Name = "btnclose";
            this.btnclose.Size = new System.Drawing.Size(500, 52);
            this.btnclose.TabIndex = 49;
            this.btnclose.Text = "Kapat";
            this.btnclose.UseVisualStyleBackColor = false;
            this.btnclose.Click += new System.EventHandler(this.btnclose_Click);
            // 
            // hesapmakinasi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(535, 539);
            this.Controls.Add(this.btnclose);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "hesapmakinasi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "hesapmakinasi";
            this.Load += new System.EventHandler(this.hesapmakinasi_Load);
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rdb5;
        private System.Windows.Forms.RadioButton rdb10;
        private System.Windows.Forms.RadioButton rdb20;
        private System.Windows.Forms.RadioButton rdb50;
        private System.Windows.Forms.RadioButton rdb100;
        private System.Windows.Forms.RadioButton RDB200;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnsil;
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
        private System.Windows.Forms.Button btnvirgul;
        private System.Windows.Forms.TextBox txtparaustu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txthesap;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txttutar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnhesapla;
        private System.Windows.Forms.Button btnclose;
    }
}
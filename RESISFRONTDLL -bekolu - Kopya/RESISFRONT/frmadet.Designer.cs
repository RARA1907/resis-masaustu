namespace RESISFRONT
{
    partial class frmadet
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
            this.txtgelen = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtgiden = new System.Windows.Forms.TextBox();
            this.btnFatura = new System.Windows.Forms.Button();
            this.btnHesapKapat = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtgelen
            // 
            this.txtgelen.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtgelen.Location = new System.Drawing.Point(198, 8);
            this.txtgelen.Name = "txtgelen";
            this.txtgelen.Size = new System.Drawing.Size(100, 38);
            this.txtgelen.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 31);
            this.label1.TabIndex = 1;
            this.label1.Text = "Ürün Adet";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(11, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 31);
            this.label2.TabIndex = 3;
            this.label2.Text = "Adet";
            // 
            // txtgiden
            // 
            this.txtgiden.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtgiden.Location = new System.Drawing.Point(197, 52);
            this.txtgiden.Name = "txtgiden";
            this.txtgiden.Size = new System.Drawing.Size(100, 38);
            this.txtgiden.TabIndex = 2;
            // 
            // btnFatura
            // 
            this.btnFatura.AccessibleName = "İPTAL";
            this.btnFatura.BackgroundImage = global::RESISFRONT.Properties.Resources.grann;
            this.btnFatura.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFatura.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnFatura.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFatura.Location = new System.Drawing.Point(168, 111);
            this.btnFatura.Name = "btnFatura";
            this.btnFatura.Size = new System.Drawing.Size(130, 51);
            this.btnFatura.TabIndex = 64;
            this.btnFatura.Text = "İPTAL";
            // 
            // btnHesapKapat
            // 
            this.btnHesapKapat.AccessibleName = "EKLE";
            this.btnHesapKapat.BackgroundImage = global::RESISFRONT.Properties.Resources.grann;
            this.btnHesapKapat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnHesapKapat.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHesapKapat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHesapKapat.Location = new System.Drawing.Point(15, 111);
            this.btnHesapKapat.Name = "btnHesapKapat";
            this.btnHesapKapat.Size = new System.Drawing.Size(139, 51);
            this.btnHesapKapat.TabIndex = 63;
            this.btnHesapKapat.Text = "EKLE";
            this.btnHesapKapat.Click += new System.EventHandler(this.btnHesapKapat_Click);
            // 
            // frmadet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(307, 174);
            this.Controls.Add(this.btnFatura);
            this.Controls.Add(this.btnHesapKapat);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtgiden);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtgelen);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmadet";
            this.Load += new System.EventHandler(this.frmadet_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtgelen;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtgiden;
        private System.Windows.Forms.Button btnFatura;
        private System.Windows.Forms.Button btnHesapKapat;
    }
}
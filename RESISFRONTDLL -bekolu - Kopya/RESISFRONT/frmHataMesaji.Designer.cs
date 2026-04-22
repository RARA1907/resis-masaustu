namespace RESISFRONT
{
    partial class frmHataMesaji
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
            this.btnNo = new System.Windows.Forms.Button();
            this.btnYes = new System.Windows.Forms.Button();
            this.lblsatir1 = new System.Windows.Forms.Label();
            this.lblsatir2 = new System.Windows.Forms.Label();
            this.lblsatir3 = new System.Windows.Forms.Label();
            this.btnKapat = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnNo
            // 
            this.btnNo.AccessibleName = "HAYIR";
            this.btnNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnNo.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnNo.ForeColor = System.Drawing.Color.LightGray;
            this.btnNo.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnNo.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnNo.Location = new System.Drawing.Point(329, 167);
            this.btnNo.Name = "btnNo";
            this.btnNo.Size = new System.Drawing.Size(154, 56);
            this.btnNo.TabIndex = 47;
            this.btnNo.Text = "HAYIR";
            this.btnNo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNo.UseVisualStyleBackColor = false;
            this.btnNo.Click += new System.EventHandler(this.btnNo_Click);
            // 
            // btnYes
            // 
            this.btnYes.AccessibleName = "EVET";
            this.btnYes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnYes.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYes.ForeColor = System.Drawing.Color.LightGray;
            this.btnYes.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnYes.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnYes.Location = new System.Drawing.Point(12, 167);
            this.btnYes.Name = "btnYes";
            this.btnYes.Size = new System.Drawing.Size(154, 56);
            this.btnYes.TabIndex = 48;
            this.btnYes.Text = "EVET";
            this.btnYes.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnYes.UseVisualStyleBackColor = false;
            this.btnYes.Click += new System.EventHandler(this.btnYes_Click);
            // 
            // lblsatir1
            // 
            this.lblsatir1.ForeColor = System.Drawing.Color.White;
            this.lblsatir1.Location = new System.Drawing.Point(32, 34);
            this.lblsatir1.Name = "lblsatir1";
            this.lblsatir1.Size = new System.Drawing.Size(424, 13);
            this.lblsatir1.TabIndex = 49;
            this.lblsatir1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblsatir2
            // 
            this.lblsatir2.ForeColor = System.Drawing.Color.White;
            this.lblsatir2.Location = new System.Drawing.Point(32, 76);
            this.lblsatir2.Name = "lblsatir2";
            this.lblsatir2.Size = new System.Drawing.Size(424, 13);
            this.lblsatir2.TabIndex = 50;
            this.lblsatir2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblsatir3
            // 
            this.lblsatir3.ForeColor = System.Drawing.Color.White;
            this.lblsatir3.Location = new System.Drawing.Point(32, 119);
            this.lblsatir3.Name = "lblsatir3";
            this.lblsatir3.Size = new System.Drawing.Size(424, 13);
            this.lblsatir3.TabIndex = 51;
            this.lblsatir3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnKapat
            // 
            this.btnKapat.AccessibleName = "KAPAT";
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnKapat.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKapat.ForeColor = System.Drawing.Color.LightGray;
            this.btnKapat.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnKapat.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnKapat.Location = new System.Drawing.Point(169, 167);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(154, 56);
            this.btnKapat.TabIndex = 52;
            this.btnKapat.Text = "KAPAT";
            this.btnKapat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Visible = false;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // frmHataMesaji
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(495, 235);
            this.ControlBox = false;
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.lblsatir3);
            this.Controls.Add(this.lblsatir2);
            this.Controls.Add(this.lblsatir1);
            this.Controls.Add(this.btnYes);
            this.Controls.Add(this.btnNo);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.Name = "frmHataMesaji";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmHataMesaji_Load);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Label lblsatir1;
        public System.Windows.Forms.Label lblsatir2;
        public System.Windows.Forms.Label lblsatir3;
        public System.Windows.Forms.Button btnKapat;
        public System.Windows.Forms.Button btnNo;
        public System.Windows.Forms.Button btnYes;
    }
}
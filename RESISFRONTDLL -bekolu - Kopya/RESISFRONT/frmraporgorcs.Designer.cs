namespace RESISFRONT
{
    partial class frmraporgorcs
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
            this.btngunluktahsilat = new System.Windows.Forms.Button();
            this.btnsatilan = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btngunluktahsilat
            // 
            this.btngunluktahsilat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btngunluktahsilat.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btngunluktahsilat.Location = new System.Drawing.Point(29, 12);
            this.btngunluktahsilat.Name = "btngunluktahsilat";
            this.btngunluktahsilat.Size = new System.Drawing.Size(313, 58);
            this.btngunluktahsilat.TabIndex = 0;
            this.btngunluktahsilat.Text = "Günlük Tahsilat";
            this.btngunluktahsilat.UseVisualStyleBackColor = true;
            this.btngunluktahsilat.Click += new System.EventHandler(this.btngunluktahsilat_Click);
            // 
            // btnsatilan
            // 
            this.btnsatilan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnsatilan.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnsatilan.Location = new System.Drawing.Point(29, 90);
            this.btnsatilan.Name = "btnsatilan";
            this.btnsatilan.Size = new System.Drawing.Size(313, 58);
            this.btnsatilan.TabIndex = 1;
            this.btnsatilan.Text = "Satılan Ürün Raporu";
            this.btnsatilan.UseVisualStyleBackColor = true;
            this.btnsatilan.Click += new System.EventHandler(this.btnsatilan_Click);
            // 
            // frmraporgorcs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(356, 174);
            this.Controls.Add(this.btnsatilan);
            this.Controls.Add(this.btngunluktahsilat);
            this.Name = "frmraporgorcs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rapor Göster";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btngunluktahsilat;
        private System.Windows.Forms.Button btnsatilan;
    }
}
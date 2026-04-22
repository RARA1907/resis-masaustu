namespace RESISFRONT
{
    partial class Form1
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
            this.button1 = new System.Windows.Forms.Button();
            this.txtSonuc = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnSendOrder = new System.Windows.Forms.Button();
            this.btnGetOrder = new System.Windows.Forms.Button();
            this.btnPutOrderAck = new System.Windows.Forms.Button();
            this.btnSendProducts = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(39, -10);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(236, 76);
            this.button1.TabIndex = 0;
            this.button1.Text = "sales";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // txtSonuc
            // 
            this.txtSonuc.Location = new System.Drawing.Point(26, 94);
            this.txtSonuc.Multiline = true;
            this.txtSonuc.Name = "txtSonuc";
            this.txtSonuc.Size = new System.Drawing.Size(665, 153);
            this.txtSonuc.TabIndex = 1;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(26, 264);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(665, 153);
            this.textBox1.TabIndex = 2;
            // 
            // btnSendOrder
            // 
            this.btnSendOrder.Location = new System.Drawing.Point(794, 48);
            this.btnSendOrder.Name = "btnSendOrder";
            this.btnSendOrder.Size = new System.Drawing.Size(186, 64);
            this.btnSendOrder.TabIndex = 3;
            this.btnSendOrder.Text = "Gönder";
            this.btnSendOrder.UseVisualStyleBackColor = true;
            this.btnSendOrder.Click += new System.EventHandler(this.btnSendOrder_Click);
            // 
            // btnGetOrder
            // 
            this.btnGetOrder.Location = new System.Drawing.Point(832, 167);
            this.btnGetOrder.Name = "btnGetOrder";
            this.btnGetOrder.Size = new System.Drawing.Size(186, 64);
            this.btnGetOrder.TabIndex = 3;
            this.btnGetOrder.Text = "GEt";
            this.btnGetOrder.UseVisualStyleBackColor = true;
            this.btnGetOrder.Click += new System.EventHandler(this.btnGetOrder_Click);
            // 
            // btnPutOrderAck
            // 
            this.btnPutOrderAck.Location = new System.Drawing.Point(805, 316);
            this.btnPutOrderAck.Name = "btnPutOrderAck";
            this.btnPutOrderAck.Size = new System.Drawing.Size(186, 64);
            this.btnPutOrderAck.TabIndex = 3;
            this.btnPutOrderAck.Text = "Geri bildirim gönder";
            this.btnPutOrderAck.UseVisualStyleBackColor = true;
            this.btnPutOrderAck.Click += new System.EventHandler(this.btnPutOrderAck_Click);
            // 
            // btnSendProducts
            // 
            this.btnSendProducts.Location = new System.Drawing.Point(1071, 325);
            this.btnSendProducts.Name = "btnSendProducts";
            this.btnSendProducts.Size = new System.Drawing.Size(186, 64);
            this.btnSendProducts.TabIndex = 3;
            this.btnSendProducts.Text = "Ürünleri gönder";
            this.btnSendProducts.UseVisualStyleBackColor = true;
            this.btnSendProducts.Click += new System.EventHandler(this.btnSendProducts_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(1039, 48);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(186, 64);
            this.button2.TabIndex = 3;
            this.button2.Text = "ikinciorder gonder";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(782, 553);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(186, 64);
            this.button3.TabIndex = 3;
            this.button3.Text = "Ödeme Şeklive detyları";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.btnSendProducts_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1581, 818);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btnSendProducts);
            this.Controls.Add(this.btnPutOrderAck);
            this.Controls.Add(this.btnGetOrder);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnSendOrder);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.txtSonuc);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtSonuc;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnSendOrder;
        private System.Windows.Forms.Button btnGetOrder;
        private System.Windows.Forms.Button btnPutOrderAck;
        private System.Windows.Forms.Button btnSendProducts;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
    }
}
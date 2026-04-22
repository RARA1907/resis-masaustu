using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RESISFRONT
{
    public partial class frmKuverGiris : Form
    {
        public bool SadeceKuberDegistir { get; set; }

        public frmKuverGiris()
        {
            InitializeComponent();
            SadeceKuberDegistir = false;
        }

        public string KuverAdet
        {
            get { return txtkuver.Text; }
            set { txtkuver.Text = value; }
        }

        private string deger;
        private void btn1_Click(object sender, EventArgs e)
        {
            deger = "1";
            txtkuver.Text = txtkuver.Text + deger;
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            deger = "2";
            txtkuver.Text = txtkuver.Text + deger;
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            deger = "3";
            txtkuver.Text = txtkuver.Text + deger;
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            deger = "4";
            txtkuver.Text = txtkuver.Text + deger;
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            deger = "5";
            txtkuver.Text = txtkuver.Text + deger;
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            deger = "6";
            txtkuver.Text = txtkuver.Text + deger;
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            deger = "7";
            txtkuver.Text = txtkuver.Text + deger;
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            deger = "8";
            txtkuver.Text = txtkuver.Text + deger;
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            deger = "9";
            txtkuver.Text = txtkuver.Text + deger;
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            if (txtkuver.Text.Length > 0)
            {
                deger = "0";
                txtkuver.Text = txtkuver.Text + deger;
            }
            else
                txtkuver.Text = "";
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            txtkuver.Text = "";
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (txtkuver.Text.Length > 0)
            {
                frmAnaForm.kuver = txtkuver.Text;
                //this.Hide();
                this.Close();
                
                // Sadece kuver değiştir modunda sipariş formunu açma
                if (SadeceKuberDegistir)
                {
                    return;
                }
                
                if (frmAnaForm.cafemi == "0")
                {
                    frmSiparis frm = new frmSiparis();
                    frm.ShowDialog();
                }
                else
                {
                    frmSiparis2 frm = new frmSiparis2();
                    frm.ShowDialog();

                }
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("KUVER_SAYISI_GIRMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void frmKuverGiris_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
            Kutuphane.TumKontrolleriCevir(Controls);
        }
    }
}
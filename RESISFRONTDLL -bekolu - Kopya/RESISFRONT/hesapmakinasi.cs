using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RESISFRONT
{
    public partial class hesapmakinasi : Form
    {
        public hesapmakinasi()
        {
            InitializeComponent();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            txttutar.Text = txttutar.Text + (sender as Button).Text;
        }

        private void btnvirgul_Click(object sender, EventArgs e)
        {
            if (txttutar.Text.Length > 0)
                txttutar.Text = txttutar.Text + ".";
            else
                txttutar.Text = "0.";
        }

        private void btnsil_Click(object sender, EventArgs e)
        {
            txttutar.Text = "";
        }

        private void btnhesapla_Click(object sender, EventArgs e)
        {
            if (txttutar.Text.Length > 0)
            {
                txtparaustu.Text = Convert.ToString(Convert.ToDouble(txttutar.Text) - Convert.ToDouble(txthesap.Text));
            }
            else
            {
                MessageBox.Show("Alınan tutar girişi yapmadınız.", "Dikkat");
            }
        }

        private void hesapmakinasi_Load(object sender, EventArgs e)
        {
            if (frmHizliSatis.hesapmakinasitutar.Length > 0)
            {
                txthesap.Text = frmHizliSatis.hesapmakinasitutar;
            }
        }

        private void RDB200_CheckedChanged(object sender, EventArgs e)
        {
            txttutar.Text = (sender as RadioButton).Text;
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            frmHizliSatis.hesapmakinasiaktar = txtparaustu.Text;
            Close();
        }

      
    }
}

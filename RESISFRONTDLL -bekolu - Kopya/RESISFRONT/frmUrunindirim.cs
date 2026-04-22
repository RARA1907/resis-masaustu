using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Drawing.Printing;
using System.Drawing.Drawing2D;
using System.Drawing.Design;
using System.Diagnostics;
using System.Threading;
using System.IO;

namespace RESISFRONT
{
    public partial class frmUrunindirim : Form
    {
        public frmUrunindirim()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.Text != "0")
            {
                txtIndirimTutar.Text = txtIndirimTutar.Text + "1";
            }
            else
            {
                txtIndirimTutar.Text = "1";
            }
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.Text != "0")
            {
                txtIndirimTutar.Text = txtIndirimTutar.Text + "2";
            }
            else
            {
                txtIndirimTutar.Text = "2";
            }
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.Text != "0")
            {
                txtIndirimTutar.Text = txtIndirimTutar.Text + "3";
            }
            else
            {
                txtIndirimTutar.Text = "3";
            }
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.Text != "0")
            {
                txtIndirimTutar.Text = txtIndirimTutar.Text + "4";
            }
            else
            {
                txtIndirimTutar.Text = "4";
            }
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.Text != "0")
            {
                txtIndirimTutar.Text = txtIndirimTutar.Text + "5";
            }
            else
            {
                txtIndirimTutar.Text = "5";
            }
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.Text != "0")
            {
                txtIndirimTutar.Text = txtIndirimTutar.Text + "6";
            }
            else
            {
                txtIndirimTutar.Text = "6";
            }
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.Text != "0")
            {
                txtIndirimTutar.Text = txtIndirimTutar.Text + "7";
            }
            else
            {
                txtIndirimTutar.Text = "7";
            }
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.Text != "0")
            {
                txtIndirimTutar.Text = txtIndirimTutar.Text + "8";
            }
            else
            {
                txtIndirimTutar.Text = "8";
            }
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.Text != "0")
            {
                txtIndirimTutar.Text = txtIndirimTutar.Text + "9";
            }
            else
            {
                txtIndirimTutar.Text = "9";
            }
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.Text.Length > 0)
            {
                txtIndirimTutar.Text = txtIndirimTutar.Text + "0";
              
            }
            else
            {
                txtIndirimTutar.Text = "";
            }
        }

        private void btnOndalık_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.Text.Length > 0)
            {
                txtIndirimTutar.Text = txtIndirimTutar.Text + ".";
            }
            else
            {
                txtIndirimTutar.Text = "0" + ".";
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            txtIndirimTutar.Text = "0";
            txtIndirimTutar.Text = "0";
        }

        private void frmUrunindirim_Load(object sender, EventArgs e)
        {
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCon.ConnectionString = baglanti.adres2();


            if (frmHizliSatis.indirim_ekle > 0)
            {
                txtAdisyonTutar.Text = Convert.ToString(frmHizliSatis.indirim_ekle);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if(frmHizliSatis.indirim_urun_id!="")
            {
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "UPDATE sip_temp_tbl SET sip_temp_tutar=@1 WHERE (sip_temp_id=@0)";
            sqlCmd.Parameters.Clear();
            sqlCmd.Parameters.Add("@0", SqlDbType.VarChar).Value = frmHizliSatis.indirim_urun_id;
            sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = txtIndirimTutar.Text;
            sqlCmd.ExecuteNonQuery();
            MessageBox.Show("İndirim işlemi tamalandı", "İşlem Tamam");
            Close();

            }
            else
            {
                MessageBox.Show("Ürün seçimi yapınız","Dikkat");
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btniptal_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

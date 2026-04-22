using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RESISFRONT
{
    public partial class frmIadeAdet : Form
    {
        public static string adetlisi = "";
        public static string adetlisitutar = "";
        public static string orjinaadetlisi = "";
        public static string gonderen = "";

        public frmIadeAdet()
        {
            InitializeComponent();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            
            if (Convert.ToDouble(lblOrjinalAdet.Deger) < Convert.ToDouble(txtAdet.Deger))
            {
                MessageBox.Show("Belirlenen adet, sat\u0131rdaki adetten fazla olamaz.", Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
             DialogResult sonuc = MessageBox.Show(
                 "\u0130ade / iptal adedi " + txtAdet.Deger + " olarak kaydedilecek. Devam edilsin mi?",
                 Dil.MetinCevir("ONAY"),
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Question);
             if (sonuc == DialogResult.Yes)
             {
                 CalissinMi = "1";
                 adetlisi = txtAdet.Deger;
                 this.Close();
             }
             else
             {

                 CalissinMi = "";
                 this.Close();
             }
        }
        public static string CalissinMi = "";
        public static string deger1 = "";
        private void btn1_Click(object sender, EventArgs e)
        {
            deger1 = "1";
            txtAdet.Deger = txtAdet.Deger + deger1;
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            deger1 = "2";
            txtAdet.Deger = txtAdet.Deger + deger1;
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            deger1 = "3";
            txtAdet.Deger = txtAdet.Deger + deger1;
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            deger1 = "4";
            txtAdet.Deger = txtAdet.Deger + deger1;
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            deger1 = "5";
            txtAdet.Deger = txtAdet.Deger + deger1;
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            deger1 = "6";
            txtAdet.Deger = txtAdet.Deger + deger1;
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            deger1 = "7";
            txtAdet.Deger = txtAdet.Deger + deger1;
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            deger1 = "8";
            txtAdet.Deger = txtAdet.Deger + deger1;
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            deger1 = "9";
            txtAdet.Deger = txtAdet.Deger + deger1;
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            deger1 = "0";
            txtAdet.Deger = txtAdet.Deger + deger1;
        }

        private void btnAdetSil_Click(object sender, EventArgs e)
        {
            txtAdet.Deger = "0";
        }
  
        private void frmIadeAdet_Load(object sender, EventArgs e)
        {
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            lblOrjinalAdet.Deger = orjinaadetlisi;
        }

        private void frmIadeAdet_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (CalissinMi=="1")
            {
                if (gonderen=="1")
                {
                    frmIade.IadeninMiktar = txtAdet.Deger;
                }
                if (gonderen == "2")
                {
                    frmHizliSatis.IadeninMiktar = txtAdet.Deger;
                }
                if (gonderen == "3")
                {
                    frmPaket.IadeninMiktar = txtAdet.Deger;
                }
                if (gonderen == "4")
                {
                    frmSiparis.IadeninMiktar = txtAdet.Deger;
                } 
            }
           
        }

        private void btnDecimal_Click(object sender, EventArgs e)
        {
            deger1 = ".";
            txtAdet.Deger = txtAdet.Deger + deger1;
        }
    }
}
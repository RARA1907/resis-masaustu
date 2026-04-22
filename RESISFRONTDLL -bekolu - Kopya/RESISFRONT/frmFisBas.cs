using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RESISFRONT
{
    public partial class frmFisBas : Form
    {
        public frmFisBas()
        {
            InitializeComponent();
        }

        private void sayiButonBas(object sender, EventArgs e)
        {
            txtAdisyonNo.Text = txtAdisyonNo.Text + ((Button)sender).Name.Substring(3, 1);
        }
        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            txtAdisyonNo.Text = "";
        }
        private void UrunDoldur(string adisyonNo)
        {
            #region SEÇİLİ ADİSYONA AİT ÜRÜNLERİ GETİR
            listUrun.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCmd.CommandText = "select sip_temp_id as ID,stk_krt_ad as AD,sip_temp_miktar as MIKTAR," +
                "sip_temp_tutar as TUTAR,sip_temp_tip as TIP,sip_temp_durum as DURUM," +
                "stk_krt_id as STK_ID,sip_temp_kat_id as KAT_ID from sip_temp_tbl " +
                "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id " +
                "where sip_temp_adisyon_no='" + adisyonNo + "' " +
                "and sip_temp_alt_tip='0' order by sip_temp_id desc";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                ListViewItem lvi = new ListViewItem(new string[]{

																		dr["ID"].ToString(),
																		dr["AD"].ToString(),
																		Convert.ToString(Convert.ToDouble(dr["MIKTAR"].ToString()).ToString("#,##0.##")),
																		Convert.ToString(Convert.ToDouble(dr["TUTAR"].ToString()).ToString("#,##0.00")),
																		dr["TIP"].ToString(),
																		dr["DURUM"].ToString(),
																		dr["STK_ID"].ToString(),
																		dr["KAT_ID"].ToString(),
						
					}, -1);
                listUrun.Items.Add(lvi);
                int renk = listUrun.Items.Count - 1;
                if (dr["DURUM"].ToString() == "1")
                {
                    listUrun.Items[renk].BackColor = System.Drawing.Color.Turquoise;

                }
                else
                    listUrun.Items[renk].BackColor = System.Drawing.Color.White;

            }
            sqlCon.Close();

            #endregion
        }

        private void frmFisBas_Load(object sender, EventArgs e)
        {
            Kutuphane.TumKontrolleriCevir(this.Controls);

            frmAnaForm.CallerIdEkranKucult();
            sqlCon.ConnectionString = baglanti.adres2();
            txtAdisyonNo.Focus();
        }

        private void btnBul_Click(object sender, EventArgs e)
        {
            if (txtAdisyonNo.Text.Length > 0)
            {
                UrunDoldur(txtAdisyonNo.Text);
            }
        }

        private void btnFis_Click(object sender, EventArgs e)
        {
            if (txtAdisyonNo.Text != "")
            {
                sqlCon.Close();
                sqlCon.Open();
                fis_kes.fiskes(txtAdisyonNo.Text);
                listUrun.Items.Clear();
                txtAdisyonNo.Text = "";
                txtAdisyonNo.Focus();
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("ADISYON_NUMARASI_BELIRTMELISINIZ"),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                txtAdisyonNo.Focus();             
            }
        }
    }
}
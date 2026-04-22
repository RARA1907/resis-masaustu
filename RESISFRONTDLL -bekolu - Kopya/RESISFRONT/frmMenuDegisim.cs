using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace RESISFRONT
{
    public partial class frmMenuDegisim : Form
    {
        public frmMenuDegisim()
        {
            InitializeComponent();
        }

        public static string stk_krt_id = "";
        public static string sip_temp_id = "";
        public static string kategori_id = "";
        public static string kullaniciId = "";
        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmMenuDegisim_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
            Kutuphane.TumKontrolleriCevir(Controls);
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCon.ConnectionString = baglanti.adres2();

            icerikListeDoldur();          
        }

        private void icerikListeDoldur()
        {            
            listIcerik.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select sip_temp_menu_id,sip_temp_menu_icerik_id," +
                "stk_krt_ad,sip_temp_menu_miktar " +
                "from sip_temp_menu_tbl,stk_krt_tbl where sip_temp_menu_urun_id='" + stk_krt_id + "' "+
                "and sip_temp_menu_icerik_id=stk_krt_id and sip_temp_menu_sip_temp_id='"+sip_temp_id+"'";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                ListViewItem lvi = new ListViewItem(new string[]{

																		dr["sip_temp_menu_id"].ToString(),
																		dr["sip_temp_menu_icerik_id"].ToString(),
                                                                        dr["stk_krt_ad"].ToString(),	
					                                                    Convert.ToDouble(dr["sip_temp_menu_miktar"]).ToString("#,##0.####"),													
						
					}, -1);
                listIcerik.Items.Add(lvi);
            }
            sqlCon.Close();
        }

        private void muadilListeDoldur(string urunId)
        {
            listMuadil.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select muadil_urun_tnm_id,muadil_urun_tnm_muadil_id,stk_krt_ad " +
                "from muadil_urun_tnm_tbl,stk_krt_tbl " +
                "where muadil_urun_tnm_muadil_id=stk_krt_id and muadil_urun_tnm_urun_id='" + urunId + "' ";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                ListViewItem lvi = new ListViewItem(new string[]{

																		dr["muadil_urun_tnm_id"].ToString(),
																		dr["muadil_urun_tnm_muadil_id"].ToString(),
                                                                        dr["stk_krt_ad"].ToString(),
						
					}, -1);
                listMuadil.Items.Add(lvi);
            }
            sqlCon.Close();
        }




        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (listIcerik.SelectedItems.Count == 0)
            {
                MessageBox.Show(Dil.MetinCevir("DEGISTIRMEK_ISTEDIGINIZ_ICERIGI_SECMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (listMuadil.SelectedItems.Count == 0)
            {
                MessageBox.Show(Dil.MetinCevir("MUADIL_URUN_SECMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            baglanti.SipTempMenuDegisimTblInsert(stk_krt_id, listIcerik.SelectedItems[0].SubItems[1].Text, listMuadil.SelectedItems[0].SubItems[1].Text, listIcerik.SelectedItems[0].SubItems[0].Text, sip_temp_id, frmAnaForm.adisyonNo, kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            icerikListeDoldur();
            listMuadil.Items.Clear();
        }

        private void sipTempTutarUpdate(string sip_temp_id, double ekTutar)
        {
            try
            {
                string oncekiTutar = baglanti.SqlSonucu("select sip_temp_tutar from sip_temp_tbl " +
                    "where sip_temp_id='" + sip_temp_id + "'");
                double yeniTutar = Convert.ToDouble(oncekiTutar) + ekTutar;

                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "update sip_temp_tbl set sip_temp_tutar='" + yeniTutar.ToString() + "' " +
                    "where sip_temp_id='" + sip_temp_id + "'";
                if (sqlCmd.ExecuteNonQuery() < 1)
                {
                    MessageBox.Show(Dil.MetinCevir("KAYIT_ISLEMI_GERCEKLESMEDI"), Dil.MetinCevir("HATA : update sip_temp_tbl"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                sqlCon.Close();
            }
            catch
            {
                sqlCon.Close();
            }
        }
        private void SipDetayUpdate()
        {
            try
            {
                double toplam = 0;
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "select sum(sip_temp_tutar) as toplam from sip_temp_tbl " +
                    "where sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "' and sip_temp_alt_id='0' " +
                    "group by sip_temp_adisyon_no";
                SqlDataReader dr = sqlCmd.ExecuteReader();
                if (dr.Read())
                {
                    toplam = Convert.ToDouble(dr["toplam"].ToString());
                }
                sqlCon.Close();

                sqlCon.Open();
                sqlCmd.CommandText = "UPDATE sip_detay_tbl SET sip_detay_tutar='" + toplam + "' " +
                    "WHERE sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";

                if (sqlCmd.ExecuteNonQuery() < 1)
                {
                    MessageBox.Show(Dil.MetinCevir("KAYIT_ISLEMI_GERCEKLESMEDI"), "UYARI : update sip_detay_tbl", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }

                sqlCon.Close();
            }
            catch
            {

            }
        }

        private void btnCikar_Click(object sender, EventArgs e)
        {
            if (listIcerik.SelectedItems.Count == 0)
            {
                MessageBox.Show(Dil.MetinCevir("CIKARMAK_ISTEDIGINIZ_ICERIGI_SECMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            baglanti.SipTempMenudenCikar(stk_krt_id, listIcerik.SelectedItems[0].SubItems[1].Text,listIcerik.SelectedItems[0].SubItems[0].Text, sip_temp_id, frmAnaForm.adisyonNo, kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            icerikListeDoldur();
            listMuadil.Items.Clear();
        }

        private void listIcerik_Click(object sender, EventArgs e)
        {
            if (listIcerik.SelectedItems.Count > 0)
            {
                muadilListeDoldur(listIcerik.SelectedItems[0].SubItems[1].Text);
            }
        }
        
    }
}
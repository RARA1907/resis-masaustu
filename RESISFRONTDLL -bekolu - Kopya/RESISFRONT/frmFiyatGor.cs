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
    public partial class frmFiyatGor : Form
    {
        public frmFiyatGor()
        {
            InitializeComponent();
        }
        public double tutar,tutar2;
        public static string tip;
        bool ustSecildi = false;
        bool altSecildi = false;
        string secilenUstKayitId = "";
        private string durum = "";
        private void frmFiyatGor_Load(object sender, EventArgs e)
        {
            Kutuphane.TumKontrolleriCevir(Controls);
            sqlCon.ConnectionString = baglanti.adres2();
            listMasaUrun.Size = new Size(645, 243);
            listTabak.Size = new Size(645, 0);
            if (tip=="1")
            {
                MasaÜrünDoldur();
            }
            if (tip=="2")
            {
                HizliSatisDoldur();
            }
            if (tip=="3")
            {
                PaketUrunDoldur();
            }
            
        }
        private void MasaÜrünDoldur()
        {
            #region SEÇÝLÝ MASAYA AÝT ÜRÜNLERÝ GETÝR
            listMasaUrun.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCmd.CommandText = "select sip_temp_id as ID,stk_krt_ad as AD,stk_krt_satis_fiyat_1 as FÝYAT1,"+
                "stk_krt_satis_fiyat_2 AS FÝYAT2,stk_krt_satis_fiyat_3 AS FÝYAT3,sip_temp_porsiyon_miktar as PORSIYON," +
                "sip_temp_miktar as MIKTAR," +
                "sip_temp_tutar as TUTAR,sip_temp_tip as TIP,sip_temp_durum as DURUM," +
                "stk_krt_id as STK_ID,sip_temp_kat_id as KAT_ID,stk_krt_menu as MENU from sip_temp_tbl " +
                "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id " +
                "where sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "' " +
                "and sip_temp_alt_tip='0' order by sip_temp_id desc";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                ListViewItem lvi = new ListViewItem(new string[]{

																		dr["ID"].ToString(),
																		dr["AD"].ToString(),
                                                                        Convert.ToString(Convert.ToDouble(dr["PORSIYON"].ToString()).ToString("#,##0.##")),
																		Convert.ToString(Convert.ToDouble(dr["MIKTAR"].ToString()).ToString("#,##0.##")),
																		Convert.ToString(Convert.ToDouble(dr["TUTAR"].ToString()).ToString("#,##0.00")),
																		dr["TIP"].ToString(),
																		dr["DURUM"].ToString(),
																		dr["STK_ID"].ToString(),
																		dr["KAT_ID"].ToString(),
                                                                        dr["MENU"].ToString(),
                                                                        Convert.ToString(Convert.ToDouble(dr["FÝYAT1"].ToString()).ToString("#,##0.00")),
                                                                        Convert.ToString(Convert.ToDouble(dr["FÝYAT2"].ToString()).ToString("#,##0.00")),
                                                                        Convert.ToString(Convert.ToDouble(dr["FÝYAT3"].ToString()).ToString("#,##0.00")),
						
					}, -1);
                listMasaUrun.Items.Add(lvi);
                int renk = listMasaUrun.Items.Count - 1;
                if (dr["DURUM"].ToString() == "1")
                {
                    listMasaUrun.Items[renk].BackColor = System.Drawing.Color.Turquoise;

                }
                else
                    listMasaUrun.Items[renk].BackColor = System.Drawing.Color.White;

            }
            sqlCon.Close();
            for (int s = 0; s <= Convert.ToInt32(listMasaUrun.Items.Count.ToString()) - 1; s++)
            {
                tutar = tutar + Convert.ToDouble(listMasaUrun.Items[s].SubItems[4].Text);
            }
            ////string tuT = Convert.ToString(tutar.ToString("#,##0.00"));
            //lblMasaBilgi.Text = "          " + frmAnaForm.aktifMasaAd + " = " + Convert.ToString(tutar.ToString("#,##0.00"));
            ////lblMasaBilgi.Text = frmAnaForm.aktifMasaAd + " MASA TUTARI = " + Convert.ToString(tutar.ToString("#,##0.00"));
            tutar2 = tutar;
            tutar = 0;
            #endregion
        }
        private void HizliSatisDoldur()
        {
            #region SATIÞA AÝT ÜRÜNLERÝ GETÝR
            listMasaUrun.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCmd.CommandText = "select sip_temp_id as ID,stk_krt_ad as AD,stk_krt_satis_fiyat_1 as FÝYAT1,"+
                "stk_krt_satis_fiyat_2 AS FÝYAT2,stk_krt_satis_fiyat_3 AS FÝYAT3,sip_temp_porsiyon_miktar as PORSIYON," +
                "sip_temp_miktar as MIKTAR," +
                "sip_temp_tutar as TUTAR,sip_temp_tip as TIP,sip_temp_durum as DURUM," +
                "stk_krt_id as STK_ID,sip_temp_kat_id as KAT_ID,stk_krt_menu as MENU,stk_krt_yazdirilsin as YAZDIR "+
                "from sip_temp_tbl " +
                "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id " +
                "where sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "' " +
                "and sip_temp_alt_tip='0' order by sip_temp_id desc";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                ListViewItem lvi = new ListViewItem(new string[]{

																		dr["ID"].ToString(),
																		dr["AD"].ToString(),
																		Convert.ToString(Convert.ToDouble(dr["PORSIYON"].ToString()).ToString("#,##0.##")),
																		Convert.ToString(Convert.ToDouble(dr["MIKTAR"].ToString()).ToString("#,##0.##")),
																		Convert.ToString(Convert.ToDouble(dr["TUTAR"].ToString()).ToString("#,##0.00")),
																		dr["TIP"].ToString(),
																		dr["DURUM"].ToString(),
																		dr["STK_ID"].ToString(),
																		dr["KAT_ID"].ToString(),
                                                                        dr["MENU"].ToString(),
                                                                        //dr["YAZDIR"].ToString(),
                                                                        Convert.ToString(Convert.ToDouble(dr["FÝYAT1"].ToString()).ToString("#,##0.00")),
                                                                        Convert.ToString(Convert.ToDouble(dr["FÝYAT2"].ToString()).ToString("#,##0.00")),
                                                                        Convert.ToString(Convert.ToDouble(dr["FÝYAT3"].ToString()).ToString("#,##0.00")),
						
					}, -1);
                listMasaUrun.Items.Add(lvi);
                int renk = listMasaUrun.Items.Count - 1;
                if (dr["DURUM"].ToString() == "1")
                {
                    listMasaUrun.Items[renk].BackColor = System.Drawing.Color.Turquoise;

                }
                else
                    listMasaUrun.Items[renk].BackColor = System.Drawing.Color.White;

            }
            sqlCon.Close();
            for (int s = 0; s <= Convert.ToInt32(listMasaUrun.Items.Count.ToString()) - 1; s++)
            {
                tutar = tutar + Convert.ToDouble(listMasaUrun.Items[s].SubItems[4].Text);
            }
            //lblTutar.Text = Convert.ToString(tutar.ToString("#,##0.00"));
            //lblAdsTutar.Text = Convert.ToString(tutar.ToString("#,##0.00"));
            //KalanHesapla();
            //lblDolarTutar.Text = "0.00";
            //lblEuroTutar.Text = "0.00";
            tutar2 = tutar;
            tutar = 0;
            #endregion
            //ustSecildi = false;
        }
        private void PaketUrunDoldur()
        {
            #region SATIÞA AÝT ÜRÜNLERÝ GETÝR
            listMasaUrun.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCmd.CommandText = "select sip_temp_id as ID,stk_krt_ad as AD,stk_krt_satis_fiyat_1 as FÝYAT1," +
                "stk_krt_satis_fiyat_2 AS FÝYAT2,stk_krt_satis_fiyat_3 AS FÝYAT3,sip_temp_porsiyon_miktar as PORSIYON," +
                "sip_temp_miktar as MIKTAR," +
                "sip_temp_tutar as TUTAR,sip_temp_tip as TIP,sip_temp_durum as DURUM," +
                "stk_krt_id as STK_ID,sip_temp_kat_id as KAT_ID,stk_krt_menu as MENU," +
                "stk_krt_yazdirilsin as YAZDIR " +
                "from sip_temp_tbl " +
                "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id " +
                "where sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "' " +
                "and sip_temp_alt_tip='0' order by sip_temp_id desc";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                ListViewItem lvi = new ListViewItem(new string[]{

																		dr["ID"].ToString(),
																		dr["AD"].ToString(),
																		 Convert.ToString(Convert.ToDouble(dr["PORSIYON"].ToString()).ToString("#,##0.##")),
																		Convert.ToString(Convert.ToDouble(dr["MIKTAR"].ToString()).ToString("#,##0.##")),
																		Convert.ToString(Convert.ToDouble(dr["TUTAR"].ToString()).ToString("#,##0.00")),
																		dr["TIP"].ToString(),
																		dr["DURUM"].ToString(),
																		dr["STK_ID"].ToString(),
																		dr["KAT_ID"].ToString(),
                                                                        dr["MENU"].ToString(),
                                                                        //dr["YAZDIR"].ToString(),
                                                                        Convert.ToString(Convert.ToDouble(dr["FÝYAT1"].ToString()).ToString("#,##0.00")),
                                                                        Convert.ToString(Convert.ToDouble(dr["FÝYAT2"].ToString()).ToString("#,##0.00")),
                                                                        Convert.ToString(Convert.ToDouble(dr["FÝYAT3"].ToString()).ToString("#,##0.00")),
						
					}, -1);
                listMasaUrun.Items.Add(lvi);
                int renk = listMasaUrun.Items.Count - 1;
                if (dr["DURUM"].ToString() == "1")
                {
                    listMasaUrun.Items[renk].BackColor = System.Drawing.Color.Turquoise;

                }
                else
                    listMasaUrun.Items[renk].BackColor = System.Drawing.Color.White;

            }
            sqlCon.Close();
            for (int s = 0; s <= Convert.ToInt32(listMasaUrun.Items.Count.ToString()) - 1; s++)
            {
                tutar = tutar + Convert.ToDouble(listMasaUrun.Items[s].SubItems[4].Text);
            }
            //lblTutar.Text = Convert.ToString(tutar.ToString("#,##0.00"));
            //lblAdsTutar.Text = Convert.ToString(tutar.ToString("#,##0.00"));
            //KalanHesapla();
            //lblDolarTutar.Text = "0.00";
            //lblEuroTutar.Text = "0.00";
            tutar2 = tutar;
            tutar = 0;
            #endregion
            ustSecildi = false;
        }
        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void TabakDoldur(string secilen_id)
        {
            #region KARIÞIK ÜRÜNE AÝT OLAN TABAK OLUÞTURULUYOR.
            if (secilen_id != "")//if (listMasaUrun.SelectedItems.Count > 0)
            {
                //string secilen_id=listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].SubItems[0].Text;
                listTabak.Items.Clear();
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "select stk_krt_id,sip_temp_alt_id as ID,sip_temp_alt_stk_krt_ad as AD,stk_krt_satis_fiyat_1 as FÝYAT1," +
                "stk_krt_satis_fiyat_2 AS FÝYAT2,stk_krt_satis_fiyat_3 AS FÝYAT3," +
                    "sip_temp_alt_miktar as MIKTAR,sip_temp_alt_tutar as TUTAR,sip_temp_alt_stk_krt_id as STK_ID " +
                    "from sip_temp_alt_tbl,stk_krt_tbl where sip_temp_alt_ust_id='" + secilen_id + "'"+
                    " and stk_krt_id=sip_temp_alt_stk_krt_id";
                SqlDataReader dr = sqlCmd.ExecuteReader();
                while (dr.Read())
                {
                    ListViewItem lvi = new ListViewItem(new string[]{

																			dr["ID"].ToString(),
																			dr["AD"].ToString(),
																			Convert.ToDouble(dr["MIKTAR"]).ToString("#,##0.##"),
                                                                            Convert.ToDouble(dr["TUTAR"]).ToString("#,##0.##"),
                                                                            dr["STK_ID"].ToString(),
                                                                            Convert.ToString(Convert.ToDouble(dr["FÝYAT1"].ToString()).ToString("#,##0.00")),
                                                                            Convert.ToString(Convert.ToDouble(dr["FÝYAT2"].ToString()).ToString("#,##0.00")),
                                                                            Convert.ToString(Convert.ToDouble(dr["FÝYAT3"].ToString()).ToString("#,##0.00")),
						}, -1);
                    listTabak.Items.Add(lvi);
                }
                sqlCon.Close();
            }
            #endregion
            altSecildi = false;
            //txtBarkod.Focus();
        }
        private void listMasaUrun_Click(object sender, EventArgs e)
        {
            if (listMasaUrun.SelectedItems.Count > 0)
            {
                string secilen_id = listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].SubItems[0].Text;
                string secilen_stk_id = listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].SubItems[7].Text;
                TabakDoldur(secilen_id);
                if (secilen_stk_id == "1")
                {
                    listMasaUrun.Size = new Size(645, 149);
                    listTabak.Size = new Size(645, 96);
                }
                else
                {
                    listMasaUrun.Size = new Size(645, 243);
                    listTabak.Size = new Size(645, 0);
                }
                ustSecildi = true;
                altSecildi = false;
                secilenUstKayitId = secilen_id;
            }
            else
            {
                listMasaUrun.Size = new Size(652, 243);
                listTabak.Size = new Size(645, 0);
            }
            try
            {
                durum = listMasaUrun.SelectedItems[0].SubItems[6].Text.ToString();
            }
            catch
            {
                //durum = listMasaUrun.SelectedItems[0].SubItems[6].Text.ToString();
            }
        }
    }
}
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
    public partial class frmAdisyonBol : Form
    {
        public frmAdisyonBol()
        {

            InitializeComponent();
        }
        public static string kontrolid="";
        public static string kayiturunid = "";
        public static string kullaniciId = "0";
        public static string kontrol = "";
        public static string bolunen = "";
        private string masaacik, aktifMasaId;
        public static string adisyondeger;
        private string AdisyonAcik;
        private string ptoplam, pindirim, pmasa, pgarson, pkuver, podenmis, yazili, ppkaryazili, porsiyon, karporsiyon, porsiyonmu, pors;
        private string x1, x2, y1, y2;
        public string adkul;
        private string suanki = "";
        public static string siparisno, gonderimtipi, yazdirmasekli, printeradi, adadi, musterikod;//ilkay
        double dolardeger, eurodeger;
        string eur, dol = "";
        public static string adisyontutari = "";
        private void btnAktar_Click(object sender, EventArgs e)
        {
           
        }
        private void cmbAdisyon_SelectedIndexChanged(object sender, EventArgs e)
        {
            digerAdisyonDoldur();
        }
        private void adisyonDoldur()
        {
            #region bul
            
            lstmasa.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            SqlCommand mycmd = new SqlCommand("select sip_temp_id,stk_krt_ad,sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_durum,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_alt_tip='0' and sip_temp_alt_adisyon='0' and sip_temp_bolunen_adisyon='0' order by sip_temp_id desc", sqlCon);
            mycmd.Parameters.Clear();
            mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
            DataSet ds = new DataSet();
            myadpt.Fill(ds);
            DataRowCollection drc = ds.Tables[0].Rows;
            int sayi = drc.Count;

            if (sayi > 0)
            {
                foreach (DataRow dr in drc)
                {
                    ListViewItem lvi = new ListViewItem(new string[]{

																		dr["sip_temp_id"].ToString(),
																		dr["stk_krt_ad"].ToString(),
																		Convert.ToDouble(dr["sip_temp_miktar"]).ToString("#,##0.##"),
																		Convert.ToString(Convert.ToDecimal(dr["sip_temp_tutar"].ToString()).ToString("#,##0.00")),
																		dr["sip_temp_tip"].ToString(),
																		dr["sip_temp_durum"].ToString(),
																		dr["sip_temp_stk_krt_id"].ToString(),
                                                                        dr["sip_temp_bolunen_adisyon"].ToString()
						
					}, -1);
                    lstmasa.Items.Add(lvi);



                }


            }
            sqlCon.Close();
            #endregion
        }
        private void KarisikParcala(string secilen_id)
        {
            #region KARIÞIK ÜRÜN ÝÇERÝÐÝ OLUÞTURULUYOR.
            if (lstmasa.SelectedItems.Count > 0)
            {
                listKarAd.Items.Clear();
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "select sip_temp_alt_id as ID,sip_temp_alt_stk_krt_ad as AD," +
                    "sip_temp_alt_miktar as MIKTAR,sip_temp_alt_tutar as TUTAR,sip_temp_alt_stk_krt_id as STK_ID, " +
                    "sip_temp_alt_durum as DURUM,sip_temp_alt_saat as SAAT,sip_temp_alt_ust_id as UST,"+
                    " sip_temp_alt_bolunen_adisyon as BOLUNEN from sip_temp_alt_tbl" +
                    " where sip_temp_alt_ust_id='" + secilen_id + "' and sip_temp_alt_bolunen_adisyon='0'";
                SqlDataReader dr = sqlCom.ExecuteReader();
                while (dr.Read())
                {
                    ListViewItem lvi = new ListViewItem(new string[]{
                                                                               
																			dr["UST"].ToString(),
																			dr["AD"].ToString(),
																			Convert.ToDouble(dr["MIKTAR"]).ToString("#,##0.##"),
                                                                            Convert.ToDouble(dr["TUTAR"]).ToString("#,##0.00"),
                                                                            dr["ID"].ToString(),
                                                                            dr["DURUM"].ToString(),
                                                                            dr["STK_ID"].ToString(),
                                                                            dr["BOLUNEN"].ToString()
						}, -1);
                    listKarAd.Items.Add(lvi);
                }
                sqlCon.Close();
            }
            #endregion
        }
        private void kariþik(string secilen_id)
        {
            #region KARIÞIK ÜRÜN ÝÇERÝÐÝ OLUÞTURULUYOR.
            if (listAdisyon.SelectedItems.Count > 0)
            {
                listAdisyonKarisik.Items.Clear();
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "select sip_temp_alt_id as ID,sip_temp_alt_stk_krt_ad as AD," +
                    "sip_temp_alt_miktar as MIKTAR,sip_temp_alt_tutar as TUTAR,sip_temp_alt_stk_krt_id as STK_ID, " +
                    "sip_temp_alt_durum as DURUM,sip_temp_alt_saat as SAAT,sip_temp_alt_ust_id as UST,"+
                    "sip_temp_alt_bolunen_adisyon as ADÝSYON from sip_temp_alt_tbl where sip_temp_alt_ust_id='" + secilen_id + "'";
                SqlDataReader dr = sqlCom.ExecuteReader();
                while (dr.Read())
                {
                    ListViewItem lvi = new ListViewItem(new string[]{
                                                                               
																			dr["ID"].ToString(),
																			dr["AD"].ToString(),
																			Convert.ToDouble(dr["MIKTAR"]).ToString("#,##0.##"),
                                                                            Convert.ToDouble(dr["TUTAR"]).ToString("#,##0.00"),
                                                                            dr["DURUM"].ToString(),
                                                                            dr["SAAT"].ToString(),
                                                                            dr["STK_ID"].ToString(),
                                                                            dr["UST"].ToString(),
                                                                            dr["ADÝSYON"].ToString()
						}, -1);
                    listAdisyonKarisik.Items.Add(lvi);
                }
                sqlCon.Close();
            }
            #endregion
        }

        private void DovizBul()
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select kur_deger from kur_tbl where kur_fyt_brm_id='3' and kur_tarih='" + DateTime.Now.ToString("yyyy-MM-dd 00:00:00") + "'";
            SqlDataReader dr = sqlCom.ExecuteReader();
            if (dr.Read())
            {
                dolardeger = Convert.ToDouble(dr["kur_deger"].ToString());
            }
            //else
            //{
            //    dolardeger = 1;
            //}
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select kur_deger from kur_tbl where kur_fyt_brm_id='4' and kur_tarih='" + DateTime.Now.ToString("yyyy-MM-dd 00:00:00") + "'";
            SqlDataReader dr2 = sqlCom.ExecuteReader();
            if (dr2.Read())
            {
                eurodeger = Convert.ToDouble(dr2["kur_deger"].ToString());
            }
            //else
            //{
            //    eurodeger = 1;
            //}
        }

        private void lstmasa_DoubleClick(object sender, EventArgs e)
        {
            if (cmbAdisyon.SelectedIndex > 0)
            {
                string secilen_id = lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[0].Text;
                string secilen_stk_id = lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[6].Text;
                //TabakDoldur(secilen_id);
                if (secilen_stk_id == "1")
                {
                    listKarAd.Size = new Size(269, 139);
                    lstmasa.Size = new Size(269, 145);
                    listKarAd.Location = new Point(12, 157);
                }
                else
                {
                    listKarAd.Size = new Size(269, 88);
                    lstmasa.Size = new Size(269, 189);
                }
                if (lstmasa.SelectedItems.Count > 0 && secilen_stk_id != "1")
                {
                    ListViewItem lvi = new ListViewItem(new string[]{

																	lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[0].Text,
																	lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[1].Text,
																	lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[2].Text,
																	lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[3].Text,
																	lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[4].Text,
																	lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[5].Text,
																	lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[6].Text,
                                                                      
						
				}, -1);
                    listAdisyon.Items.Add(lvi);
                    //lstmasa.Items[lstmasa.SelectedItems[0].Index].Remove();
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "update sip_temp_tbl set sip_temp_durum='1',sip_temp_bolunen_adisyon='0' where" +
                    " sip_temp_adisyon_no=@1 and sip_temp_id='" + secilen_id + "'";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    sqlCom.ExecuteNonQuery();
                }
                else
                {
                    KarisikParcala(secilen_id);
                }
            }
            else 
            {
                MessageBox.Show(Dil.MetinCevir("BOLUNECEK_ADISYON_SECIN"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
                             }
        private void listAdisyon_DoubleClick(object sender, EventArgs e)
        {
            if (listAdisyon.SelectedItems.Count > 0)
            {
                string secilen_stk_id = listAdisyon.Items[listAdisyon.SelectedItems[0].Index].SubItems[6].Text;
                string secilen_id = listAdisyon.Items[listAdisyon.SelectedItems[0].Index].SubItems[0].Text;
                //if (listAdisyon.SelectedItems.Count > 0 && secilen_stk_id == "1")
                //{
                ListViewItem lvi = new ListViewItem(new string[]{

																	listAdisyon.Items[listAdisyon.SelectedItems[0].Index].SubItems[0].Text,
																	listAdisyon.Items[listAdisyon.SelectedItems[0].Index].SubItems[1].Text,
																	listAdisyon.Items[listAdisyon.SelectedItems[0].Index].SubItems[2].Text,
																	listAdisyon.Items[listAdisyon.SelectedItems[0].Index].SubItems[3].Text,
																	listAdisyon.Items[listAdisyon.SelectedItems[0].Index].SubItems[4].Text,
																	listAdisyon.Items[listAdisyon.SelectedItems[0].Index].SubItems[5].Text,
																	listAdisyon.Items[listAdisyon.SelectedItems[0].Index].SubItems[6].Text,

						
				}, -1);
                lstmasa.Items.Add(lvi);
                //listAdisyon.Items[listAdisyon.SelectedItems[0].Index].Remove();
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "update sip_temp_tbl set sip_temp_durum='1' where" +
                " sip_temp_adisyon_no=@1 and sip_temp_id='" + secilen_id + "'";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                sqlCom.ExecuteNonQuery();
                //}
                //else
                //{
                //    kariþik(secilen_id);
                //}
            }
        }
        private void btnGeriAl_Click(object sender, EventArgs e)
        {
           
        }
        private void listKarAd_DoubleClick(object sender, EventArgs e)
        {
             if (listKarAd.SelectedItems.Count > 0)
             {

                 string secilen_id = listKarAd.Items[listKarAd.SelectedItems[0].Index].SubItems[0].Text;
                     ListViewItem lvi = new ListViewItem(new string[]{

                                                                    listKarAd.Items[listKarAd.SelectedItems[0].Index].SubItems[0].Text,
                                                                    listKarAd.Items[listKarAd.SelectedItems[0].Index].SubItems[1].Text,
                                                                    listKarAd.Items[listKarAd.SelectedItems[0].Index].SubItems[2].Text,
                                                                    listKarAd.Items[listKarAd.SelectedItems[0].Index].SubItems[3].Text,
                                                                    listKarAd.Items[listKarAd.SelectedItems[0].Index].SubItems[4].Text,
                                                                    listKarAd.Items[listKarAd.SelectedItems[0].Index].SubItems[5].Text,
                                                                    listKarAd.Items[listKarAd.SelectedItems[0].Index].SubItems[6].Text,
                                                                    listKarAd.Items[listKarAd.SelectedItems[0].Index].SubItems[7].Text,
                                                                    						
                }, -1);
                     listAdisyon.Items.Add(lvi);
                
                     //listKarAd.Items[listKarAd.SelectedItems[0].Index].Remove();   
                     sqlCon.Close();
                     sqlCon.Open();
                     sqlCom.CommandText = "update sip_temp_alt_tbl set sip_temp_alt_bolunen_adisyon='1' where" +
                     " sip_temp_alt_adisyon_no=@1 and sip_temp_alt_id='" + secilen_id +"'";
                     sqlCom.Parameters.Clear();
                     sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                     sqlCom.ExecuteNonQuery();
             }
        }
        private void digerAdisyonDoldur()
        {
            #region adisyon2
            if (cmbAdisyon.SelectedIndex == 1)
            {
                listAdisyon.Items.Clear();
                sqlCon.Close();
                sqlCon.Open();
                SqlCommand mycmd = new SqlCommand("SELECT sip_temp_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                    "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_durum,sip_temp_odeme_sekli,sip_temp_ozellik" +
                    ",sip_temp_sira,sip_temp_pda_gonder,sip_temp_pda_adet,sip_temp_ikram,sip_temp_alt_id,sip_temp_alt_tip" +
                    ",sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon FROM sip_temp_tbl inner join stk_krt_tbl "+
                    "on sip_temp_stk_krt_id=stk_krt_id where sip_temp_bolunen_adisyon='2'" +
                    "and sip_temp_adisyon_no=@1 order by sip_temp_id desc", sqlCon);
                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                DataSet ds = new DataSet();
                myadpt.Fill(ds);
                DataRowCollection drc = ds.Tables[0].Rows;
                int sayi = drc.Count;

                if (sayi > 0)
                {
                    foreach (DataRow dr in drc)
                    {
                        ListViewItem lvi = new ListViewItem(new string[]{

																		dr["sip_temp_id"].ToString(),
																		dr["stk_krt_ad"].ToString(),
																		Convert.ToDouble(dr["sip_temp_miktar"]).ToString("#,##0.##"),
																		Convert.ToString(Convert.ToDecimal(dr["sip_temp_tutar"].ToString()).ToString("#,##0.00")),
																		//dr["sip_temp_tip"].ToString(),
                                                                        //dr["sip_temp_alt_id"].ToString(),
                                                                        dr["sip_temp_alt_id"].ToString(),
                                                                        dr["sip_temp_alt_tip"].ToString(),
                                                                        dr["sip_temp_durum"].ToString(),
                                                                        dr["sip_temp_kat_id"].ToString(),
                                                                        
						
					}, -1);
                        listAdisyon.Items.Add(lvi);



                    }
                }
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "select sip_temp_alt_id as ID,sip_temp_alt_stk_krt_ad as AD," +
                    "sip_temp_alt_miktar as MIKTAR,sip_temp_alt_tutar as TUTAR,sip_temp_alt_stk_krt_id as STK_ID, " +
                    "sip_temp_alt_durum as DURUM,sip_temp_alt_saat as SAAT,sip_temp_alt_ust_id as UST,"+
                    " sip_temp_alt_bolunen_adisyon as BOLUNEN from sip_temp_alt_tbl" +
                    " where sip_temp_alt_bolunen_adisyon='2' and sip_temp_alt_adisyon_no=@2";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataReader dr2 = sqlCom.ExecuteReader();
                while (dr2.Read())
                {
                    ListViewItem lvi = new ListViewItem(new string[]{
                                                                            dr2["UST"].ToString(),
																		dr2["AD"].ToString(),
																		Convert.ToDouble(dr2["MIKTAR"]).ToString("#,##0.##"),
																		Convert.ToString(Convert.ToDecimal(dr2["TUTAR"].ToString()).ToString("#,##0.00")),
																		//dr["sip_temp_tip"].ToString(),
																		dr2["ID"].ToString(),
                                                                        dr2["DURUM"].ToString(),
                                                                        dr2["STK_ID"].ToString(),
                                                                        dr2["BOLUNEN"].ToString()
                                                                        
						}, -1);
                    listAdisyon.Items.Add(lvi);
                }
                sqlCon.Close();
            }
            
            #endregion
            #region adisyon3
            if (cmbAdisyon.SelectedIndex == 2)
            {
                listAdisyon.Items.Clear();
                sqlCon.Close();
                sqlCon.Open();
                SqlCommand mycmd = new SqlCommand("SELECT sip_temp_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                    "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_durum,sip_temp_odeme_sekli,sip_temp_ozellik" +
                    ",sip_temp_sira,sip_temp_pda_gonder,sip_temp_pda_adet,sip_temp_ikram,sip_temp_alt_id,sip_temp_alt_tip" +
                    ",sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon FROM sip_temp_tbl inner join stk_krt_tbl " +
                    "on sip_temp_stk_krt_id=stk_krt_id where sip_temp_bolunen_adisyon='3'" +
                    "and sip_temp_adisyon_no=@1 order by sip_temp_id desc", sqlCon);
                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                DataSet ds = new DataSet();
                myadpt.Fill(ds);
                DataRowCollection drc = ds.Tables[0].Rows;
                int sayi = drc.Count;

                if (sayi > 0)
                {
                    foreach (DataRow dr in drc)
                    {
                        ListViewItem lvi = new ListViewItem(new string[]{

																		dr["sip_temp_id"].ToString(),
																		dr["stk_krt_ad"].ToString(),
																		Convert.ToDouble(dr["sip_temp_miktar"]).ToString("#,##0.##"),
																		Convert.ToString(Convert.ToDecimal(dr["sip_temp_tutar"].ToString()).ToString("#,##0.00")),
																		//dr["sip_temp_tip"].ToString(),
                                                                        //dr["sip_temp_alt_id"].ToString(),
                                                                        dr["sip_temp_alt_id"].ToString(),
                                                                        dr["sip_temp_alt_tip"].ToString(),
                                                                        dr["sip_temp_durum"].ToString(),
                                                                        dr["sip_temp_kat_id"].ToString(),
                                                                        
						
					}, -1);
                        listAdisyon.Items.Add(lvi);



                    }
                }
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "select sip_temp_alt_id as ID,sip_temp_alt_stk_krt_ad as AD," +
                    "sip_temp_alt_miktar as MIKTAR,sip_temp_alt_tutar as TUTAR,sip_temp_alt_stk_krt_id as STK_ID, " +
                    "sip_temp_alt_durum as DURUM,sip_temp_alt_saat as SAAT,sip_temp_alt_ust_id as UST," +
                    " sip_temp_alt_bolunen_adisyon as BOLUNEN from sip_temp_alt_tbl" +
                    " where sip_temp_alt_bolunen_adisyon='3' and sip_temp_alt_adisyon_no=@2";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataReader dr2 = sqlCom.ExecuteReader();
                while (dr2.Read())
                {
                    ListViewItem lvi = new ListViewItem(new string[]{
                                                                            dr2["UST"].ToString(),
																		dr2["AD"].ToString(),
																		Convert.ToDouble(dr2["MIKTAR"]).ToString("#,##0.##"),
																		Convert.ToString(Convert.ToDecimal(dr2["TUTAR"].ToString()).ToString("#,##0.00")),
																		//dr["sip_temp_tip"].ToString(),
																		dr2["ID"].ToString(),
                                                                        dr2["DURUM"].ToString(),
                                                                        dr2["STK_ID"].ToString(),
                                                                        dr2["BOLUNEN"].ToString()
                                                                        
						}, -1);
                    listAdisyon.Items.Add(lvi);
                }
                sqlCon.Close();
            }

            #endregion
            #region adisyon4
            if (cmbAdisyon.SelectedIndex == 3)
            {
                listAdisyon.Items.Clear();
                sqlCon.Close();
                sqlCon.Open();
                SqlCommand mycmd = new SqlCommand("SELECT sip_temp_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                    "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_durum,sip_temp_odeme_sekli,sip_temp_ozellik" +
                    ",sip_temp_sira,sip_temp_pda_gonder,sip_temp_pda_adet,sip_temp_ikram,sip_temp_alt_id,sip_temp_alt_tip" +
                    ",sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon FROM sip_temp_tbl inner join stk_krt_tbl " +
                    "on sip_temp_stk_krt_id=stk_krt_id where sip_temp_bolunen_adisyon='4'" +
                    "and sip_temp_adisyon_no=@1 order by sip_temp_id desc", sqlCon);
                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                DataSet ds = new DataSet();
                myadpt.Fill(ds);
                DataRowCollection drc = ds.Tables[0].Rows;
                int sayi = drc.Count;

                if (sayi > 0)
                {
                    foreach (DataRow dr in drc)
                    {
                        ListViewItem lvi = new ListViewItem(new string[]{

																		dr["sip_temp_id"].ToString(),
																		dr["stk_krt_ad"].ToString(),
																		Convert.ToDouble(dr["sip_temp_miktar"]).ToString("#,##0.##"),
																		Convert.ToString(Convert.ToDecimal(dr["sip_temp_tutar"].ToString()).ToString("#,##0.00")),
																		//dr["sip_temp_tip"].ToString(),
                                                                        //dr["sip_temp_alt_id"].ToString(),
                                                                        dr["sip_temp_alt_id"].ToString(),
                                                                        dr["sip_temp_alt_tip"].ToString(),
                                                                        dr["sip_temp_durum"].ToString(),
                                                                        dr["sip_temp_kat_id"].ToString(),
                                                                        
						
					}, -1);
                        listAdisyon.Items.Add(lvi);



                    }
                }
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "select sip_temp_alt_id as ID,sip_temp_alt_stk_krt_ad as AD," +
                    "sip_temp_alt_miktar as MIKTAR,sip_temp_alt_tutar as TUTAR,sip_temp_alt_stk_krt_id as STK_ID, " +
                    "sip_temp_alt_durum as DURUM,sip_temp_alt_saat as SAAT,sip_temp_alt_ust_id as UST," +
                    " sip_temp_alt_bolunen_adisyon as BOLUNEN from sip_temp_alt_tbl" +
                    " where sip_temp_alt_bolunen_adisyon='4' and sip_temp_alt_adisyon_no=@2";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataReader dr2 = sqlCom.ExecuteReader();
                while (dr2.Read())
                {
                    ListViewItem lvi = new ListViewItem(new string[]{
                                                                            dr2["UST"].ToString(),
																		dr2["AD"].ToString(),
																		Convert.ToDouble(dr2["MIKTAR"]).ToString("#,##0.##"),
																		Convert.ToString(Convert.ToDecimal(dr2["TUTAR"].ToString()).ToString("#,##0.00")),
																		//dr["sip_temp_tip"].ToString(),
																		dr2["ID"].ToString(),
                                                                        dr2["DURUM"].ToString(),
                                                                        dr2["STK_ID"].ToString(),
                                                                        dr2["BOLUNEN"].ToString()
                                                                        
						}, -1);
                    listAdisyon.Items.Add(lvi);
                }
                sqlCon.Close();
            }

            #endregion
            #region adisyon5
            if (cmbAdisyon.SelectedIndex == 4)
            {
                listAdisyon.Items.Clear();
                sqlCon.Close();
                sqlCon.Open();
                SqlCommand mycmd = new SqlCommand("SELECT sip_temp_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                    "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_durum,sip_temp_odeme_sekli,sip_temp_ozellik" +
                    ",sip_temp_sira,sip_temp_pda_gonder,sip_temp_pda_adet,sip_temp_ikram,sip_temp_alt_id,sip_temp_alt_tip" +
                    ",sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon FROM sip_temp_tbl inner join stk_krt_tbl " +
                    "on sip_temp_stk_krt_id=stk_krt_id where sip_temp_bolunen_adisyon='5'" +
                    "and sip_temp_adisyon_no=@1 order by sip_temp_id desc", sqlCon);
                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                DataSet ds = new DataSet();
                myadpt.Fill(ds);
                DataRowCollection drc = ds.Tables[0].Rows;
                int sayi = drc.Count;

                if (sayi > 0)
                {
                    foreach (DataRow dr in drc)
                    {
                        ListViewItem lvi = new ListViewItem(new string[]{

																		dr["sip_temp_id"].ToString(),
																		dr["stk_krt_ad"].ToString(),
																		Convert.ToDouble(dr["sip_temp_miktar"]).ToString("#,##0.##"),
																		Convert.ToString(Convert.ToDecimal(dr["sip_temp_tutar"].ToString()).ToString("#,##0.00")),
																		//dr["sip_temp_tip"].ToString(),
                                                                        //dr["sip_temp_alt_id"].ToString(),
                                                                        dr["sip_temp_alt_id"].ToString(),
                                                                        dr["sip_temp_alt_tip"].ToString(),
                                                                        dr["sip_temp_durum"].ToString(),
                                                                        dr["sip_temp_kat_id"].ToString(),
                                                                        
						
					}, -1);
                        listAdisyon.Items.Add(lvi);



                    }
                }
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "select sip_temp_alt_id as ID,sip_temp_alt_stk_krt_ad as AD," +
                    "sip_temp_alt_miktar as MIKTAR,sip_temp_alt_tutar as TUTAR,sip_temp_alt_stk_krt_id as STK_ID, " +
                    "sip_temp_alt_durum as DURUM,sip_temp_alt_saat as SAAT,sip_temp_alt_ust_id as UST," +
                    " sip_temp_alt_bolunen_adisyon as BOLUNEN from sip_temp_alt_tbl" +
                    " where sip_temp_alt_bolunen_adisyon='5' and sip_temp_alt_adisyon_no=@2";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataReader dr2 = sqlCom.ExecuteReader();
                while (dr2.Read())
                {
                    ListViewItem lvi = new ListViewItem(new string[]{
                                                                            dr2["UST"].ToString(),
																		dr2["AD"].ToString(),
																		Convert.ToDouble(dr2["MIKTAR"]).ToString("#,##0.##"),
																		Convert.ToString(Convert.ToDecimal(dr2["TUTAR"].ToString()).ToString("#,##0.00")),
																		//dr["sip_temp_tip"].ToString(),
																		dr2["ID"].ToString(),
                                                                        dr2["DURUM"].ToString(),
                                                                        dr2["STK_ID"].ToString(),
                                                                        dr2["BOLUNEN"].ToString()
                                                                        
						}, -1);
                    listAdisyon.Items.Add(lvi);
                }
                sqlCon.Close();
            }

            #endregion
            #region adisyon6
            if (cmbAdisyon.SelectedIndex == 5)
            {
                listAdisyon.Items.Clear();
                sqlCon.Close();
                sqlCon.Open();
                SqlCommand mycmd = new SqlCommand("SELECT sip_temp_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                    "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_durum,sip_temp_odeme_sekli,sip_temp_ozellik" +
                    ",sip_temp_sira,sip_temp_pda_gonder,sip_temp_pda_adet,sip_temp_ikram,sip_temp_alt_id,sip_temp_alt_tip" +
                    ",sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon FROM sip_temp_tbl inner join stk_krt_tbl " +
                    "on sip_temp_stk_krt_id=stk_krt_id where sip_temp_bolunen_adisyon='6'" +
                    "and sip_temp_adisyon_no=@1 order by sip_temp_id desc", sqlCon);
                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                DataSet ds = new DataSet();
                myadpt.Fill(ds);
                DataRowCollection drc = ds.Tables[0].Rows;
                int sayi = drc.Count;

                if (sayi > 0)
                {
                    foreach (DataRow dr in drc)
                    {
                        ListViewItem lvi = new ListViewItem(new string[]{

																		dr["sip_temp_id"].ToString(),
																		dr["stk_krt_ad"].ToString(),
																		Convert.ToDouble(dr["sip_temp_miktar"]).ToString("#,##0.##"),
																		Convert.ToString(Convert.ToDecimal(dr["sip_temp_tutar"].ToString()).ToString("#,##0.00")),
																		//dr["sip_temp_tip"].ToString(),
                                                                        //dr["sip_temp_alt_id"].ToString(),
                                                                        dr["sip_temp_alt_id"].ToString(),
                                                                        dr["sip_temp_alt_tip"].ToString(),
                                                                        dr["sip_temp_durum"].ToString(),
                                                                        dr["sip_temp_kat_id"].ToString(),
                                                                        
						
					}, -1);
                        listAdisyon.Items.Add(lvi);



                    }
                }
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "select sip_temp_alt_id as ID,sip_temp_alt_stk_krt_ad as AD," +
                    "sip_temp_alt_miktar as MIKTAR,sip_temp_alt_tutar as TUTAR,sip_temp_alt_stk_krt_id as STK_ID, " +
                    "sip_temp_alt_durum as DURUM,sip_temp_alt_saat as SAAT,sip_temp_alt_ust_id as UST," +
                    " sip_temp_alt_bolunen_adisyon as BOLUNEN from sip_temp_alt_tbl" +
                    " where sip_temp_alt_bolunen_adisyon='6' and sip_temp_alt_adisyon_no=@2";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataReader dr2 = sqlCom.ExecuteReader();
                while (dr2.Read())
                {
                    ListViewItem lvi = new ListViewItem(new string[]{
                                                                            dr2["UST"].ToString(),
																		dr2["AD"].ToString(),
																		Convert.ToDouble(dr2["MIKTAR"]).ToString("#,##0.##"),
																		Convert.ToString(Convert.ToDecimal(dr2["TUTAR"].ToString()).ToString("#,##0.00")),
																		//dr["sip_temp_tip"].ToString(),
																		dr2["ID"].ToString(),
                                                                        dr2["DURUM"].ToString(),
                                                                        dr2["STK_ID"].ToString(),
                                                                        dr2["BOLUNEN"].ToString()
                                                                        
						}, -1);
                    listAdisyon.Items.Add(lvi);
                }
                sqlCon.Close();
            }

            #endregion
            #region adisyon7
            if (cmbAdisyon.SelectedIndex == 6)
            {
                listAdisyon.Items.Clear();
                sqlCon.Close();
                sqlCon.Open();
                SqlCommand mycmd = new SqlCommand("SELECT sip_temp_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                    "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_durum,sip_temp_odeme_sekli,sip_temp_ozellik" +
                    ",sip_temp_sira,sip_temp_pda_gonder,sip_temp_pda_adet,sip_temp_ikram,sip_temp_alt_id,sip_temp_alt_tip" +
                    ",sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon FROM sip_temp_tbl inner join stk_krt_tbl " +
                    "on sip_temp_stk_krt_id=stk_krt_id where sip_temp_bolunen_adisyon='7'" +
                    "and sip_temp_adisyon_no=@1 order by sip_temp_id desc", sqlCon);
                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                DataSet ds = new DataSet();
                myadpt.Fill(ds);
                DataRowCollection drc = ds.Tables[0].Rows;
                int sayi = drc.Count;

                if (sayi > 0)
                {
                    foreach (DataRow dr in drc)
                    {
                        ListViewItem lvi = new ListViewItem(new string[]{

																		dr["sip_temp_id"].ToString(),
																		dr["stk_krt_ad"].ToString(),
																		Convert.ToDouble(dr["sip_temp_miktar"]).ToString("#,##0.##"),
																		Convert.ToString(Convert.ToDecimal(dr["sip_temp_tutar"].ToString()).ToString("#,##0.00")),
																		//dr["sip_temp_tip"].ToString(),
                                                                        //dr["sip_temp_alt_id"].ToString(),
                                                                        dr["sip_temp_alt_id"].ToString(),
                                                                        dr["sip_temp_alt_tip"].ToString(),
                                                                        dr["sip_temp_durum"].ToString(),
                                                                        dr["sip_temp_kat_id"].ToString(),
                                                                        
						
					}, -1);
                        listAdisyon.Items.Add(lvi);



                    }
                }
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "select sip_temp_alt_id as ID,sip_temp_alt_stk_krt_ad as AD," +
                    "sip_temp_alt_miktar as MIKTAR,sip_temp_alt_tutar as TUTAR,sip_temp_alt_stk_krt_id as STK_ID, " +
                    "sip_temp_alt_durum as DURUM,sip_temp_alt_saat as SAAT,sip_temp_alt_ust_id as UST," +
                    " sip_temp_alt_bolunen_adisyon as BOLUNEN from sip_temp_alt_tbl" +
                    " where sip_temp_alt_bolunen_adisyon='7' and sip_temp_alt_adisyon_no=@2";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataReader dr2 = sqlCom.ExecuteReader();
                while (dr2.Read())
                {
                    ListViewItem lvi = new ListViewItem(new string[]{
                                                                            dr2["UST"].ToString(),
																		dr2["AD"].ToString(),
																		Convert.ToDouble(dr2["MIKTAR"]).ToString("#,##0.##"),
																		Convert.ToString(Convert.ToDecimal(dr2["TUTAR"].ToString()).ToString("#,##0.00")),
																		//dr["sip_temp_tip"].ToString(),
																		dr2["ID"].ToString(),
                                                                        dr2["DURUM"].ToString(),
                                                                        dr2["STK_ID"].ToString(),
                                                                        dr2["BOLUNEN"].ToString()
                                                                        
						}, -1);
                    listAdisyon.Items.Add(lvi);
                }
                sqlCon.Close();
            }

            #endregion
            #region adisyon8
            if (cmbAdisyon.SelectedIndex == 7)
            {
                listAdisyon.Items.Clear();
                sqlCon.Close();
                sqlCon.Open();
                SqlCommand mycmd = new SqlCommand("SELECT sip_temp_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                    "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_durum,sip_temp_odeme_sekli,sip_temp_ozellik" +
                    ",sip_temp_sira,sip_temp_pda_gonder,sip_temp_pda_adet,sip_temp_ikram,sip_temp_alt_id,sip_temp_alt_tip" +
                    ",sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon FROM sip_temp_tbl inner join stk_krt_tbl " +
                    "on sip_temp_stk_krt_id=stk_krt_id where sip_temp_bolunen_adisyon='8'" +
                    "and sip_temp_adisyon_no=@1 order by sip_temp_id desc", sqlCon);
                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                DataSet ds = new DataSet();
                myadpt.Fill(ds);
                DataRowCollection drc = ds.Tables[0].Rows;
                int sayi = drc.Count;

                if (sayi > 0)
                {
                    foreach (DataRow dr in drc)
                    {
                        ListViewItem lvi = new ListViewItem(new string[]{

																		dr["sip_temp_id"].ToString(),
																		dr["stk_krt_ad"].ToString(),
																		Convert.ToDouble(dr["sip_temp_miktar"]).ToString("#,##0.##"),
																		Convert.ToString(Convert.ToDecimal(dr["sip_temp_tutar"].ToString()).ToString("#,##0.00")),
																		//dr["sip_temp_tip"].ToString(),
                                                                        //dr["sip_temp_alt_id"].ToString(),
                                                                        dr["sip_temp_alt_id"].ToString(),
                                                                        dr["sip_temp_alt_tip"].ToString(),
                                                                        dr["sip_temp_durum"].ToString(),
                                                                        dr["sip_temp_kat_id"].ToString(),
                                                                        
						
					}, -1);
                        listAdisyon.Items.Add(lvi);



                    }
                }
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "select sip_temp_alt_id as ID,sip_temp_alt_stk_krt_ad as AD," +
                    "sip_temp_alt_miktar as MIKTAR,sip_temp_alt_tutar as TUTAR,sip_temp_alt_stk_krt_id as STK_ID, " +
                    "sip_temp_alt_durum as DURUM,sip_temp_alt_saat as SAAT,sip_temp_alt_ust_id as UST," +
                    " sip_temp_alt_bolunen_adisyon as BOLUNEN from sip_temp_alt_tbl" +
                    " where sip_temp_alt_bolunen_adisyon='8' and sip_temp_alt_adisyon_no=@2";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataReader dr2 = sqlCom.ExecuteReader();
                while (dr2.Read())
                {
                    ListViewItem lvi = new ListViewItem(new string[]{
                                                                            dr2["UST"].ToString(),
																		dr2["AD"].ToString(),
																		Convert.ToDouble(dr2["MIKTAR"]).ToString("#,##0.##"),
																		Convert.ToString(Convert.ToDecimal(dr2["TUTAR"].ToString()).ToString("#,##0.00")),
																		//dr["sip_temp_tip"].ToString(),
																		dr2["ID"].ToString(),
                                                                        dr2["DURUM"].ToString(),
                                                                        dr2["STK_ID"].ToString(),
                                                                        dr2["BOLUNEN"].ToString()
                                                                        
						}, -1);
                    listAdisyon.Items.Add(lvi);
                }
                sqlCon.Close();
            }

            #endregion
            #region adisyon9
            if (cmbAdisyon.SelectedIndex == 8)
            {
                listAdisyon.Items.Clear();
                sqlCon.Close();
                sqlCon.Open();
                SqlCommand mycmd = new SqlCommand("SELECT sip_temp_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                    "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_durum,sip_temp_odeme_sekli,sip_temp_ozellik" +
                    ",sip_temp_sira,sip_temp_pda_gonder,sip_temp_pda_adet,sip_temp_ikram,sip_temp_alt_id,sip_temp_alt_tip" +
                    ",sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon FROM sip_temp_tbl inner join stk_krt_tbl " +
                    "on sip_temp_stk_krt_id=stk_krt_id where sip_temp_bolunen_adisyon='9'" +
                    "and sip_temp_adisyon_no=@1 order by sip_temp_id desc", sqlCon);
                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                DataSet ds = new DataSet();
                myadpt.Fill(ds);
                DataRowCollection drc = ds.Tables[0].Rows;
                int sayi = drc.Count;

                if (sayi > 0)
                {
                    foreach (DataRow dr in drc)
                    {
                        ListViewItem lvi = new ListViewItem(new string[]{

																		dr["sip_temp_id"].ToString(),
																		dr["stk_krt_ad"].ToString(),
																		Convert.ToDouble(dr["sip_temp_miktar"]).ToString("#,##0.##"),
																		Convert.ToString(Convert.ToDecimal(dr["sip_temp_tutar"].ToString()).ToString("#,##0.00")),
																		//dr["sip_temp_tip"].ToString(),
                                                                        //dr["sip_temp_alt_id"].ToString(),
                                                                        dr["sip_temp_alt_id"].ToString(),
                                                                        dr["sip_temp_alt_tip"].ToString(),
                                                                        dr["sip_temp_durum"].ToString(),
                                                                        dr["sip_temp_kat_id"].ToString(),
                                                                        
						
					}, -1);
                        listAdisyon.Items.Add(lvi);



                    }
                }
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "select sip_temp_alt_id as ID,sip_temp_alt_stk_krt_ad as AD," +
                    "sip_temp_alt_miktar as MIKTAR,sip_temp_alt_tutar as TUTAR,sip_temp_alt_stk_krt_id as STK_ID, " +
                    "sip_temp_alt_durum as DURUM,sip_temp_alt_saat as SAAT,sip_temp_alt_ust_id as UST," +
                    " sip_temp_alt_bolunen_adisyon as BOLUNEN from sip_temp_alt_tbl" +
                    " where sip_temp_alt_bolunen_adisyon='9' and sip_temp_alt_adisyon_no=@2";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataReader dr2 = sqlCom.ExecuteReader();
                while (dr2.Read())
                {
                    ListViewItem lvi = new ListViewItem(new string[]{
                                                                            dr2["UST"].ToString(),
																		dr2["AD"].ToString(),
																		Convert.ToDouble(dr2["MIKTAR"]).ToString("#,##0.##"),
																		Convert.ToString(Convert.ToDecimal(dr2["TUTAR"].ToString()).ToString("#,##0.00")),
																		//dr["sip_temp_tip"].ToString(),
																		dr2["ID"].ToString(),
                                                                        dr2["DURUM"].ToString(),
                                                                        dr2["STK_ID"].ToString(),
                                                                        dr2["BOLUNEN"].ToString()
                                                                        
						}, -1);
                    listAdisyon.Items.Add(lvi);
                }
                sqlCon.Close();
            }

            #endregion
            #region adisyon10
            if (cmbAdisyon.SelectedIndex == 9)
            {
                listAdisyon.Items.Clear();
                sqlCon.Close();
                sqlCon.Open();
                SqlCommand mycmd = new SqlCommand("SELECT sip_temp_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                    "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_durum,sip_temp_odeme_sekli,sip_temp_ozellik" +
                    ",sip_temp_sira,sip_temp_pda_gonder,sip_temp_pda_adet,sip_temp_ikram,sip_temp_alt_id,sip_temp_alt_tip" +
                    ",sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon FROM sip_temp_tbl inner join stk_krt_tbl " +
                    "on sip_temp_stk_krt_id=stk_krt_id where sip_temp_bolunen_adisyon='10'" +
                    "and sip_temp_adisyon_no=@1 order by sip_temp_id desc", sqlCon);
                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                DataSet ds = new DataSet();
                myadpt.Fill(ds);
                DataRowCollection drc = ds.Tables[0].Rows;
                int sayi = drc.Count;

                if (sayi > 0)
                {
                    foreach (DataRow dr in drc)
                    {
                        ListViewItem lvi = new ListViewItem(new string[]{

																		dr["sip_temp_id"].ToString(),
																		dr["stk_krt_ad"].ToString(),
																		Convert.ToDouble(dr["sip_temp_miktar"]).ToString("#,##0.##"),
																		Convert.ToString(Convert.ToDecimal(dr["sip_temp_tutar"].ToString()).ToString("#,##0.00")),
																		//dr["sip_temp_tip"].ToString(),
                                                                        //dr["sip_temp_alt_id"].ToString(),
                                                                        dr["sip_temp_alt_id"].ToString(),
                                                                        dr["sip_temp_alt_tip"].ToString(),
                                                                        dr["sip_temp_durum"].ToString(),
                                                                        dr["sip_temp_kat_id"].ToString(),
                                                                        
						
					}, -1);
                        listAdisyon.Items.Add(lvi);



                    }
                }
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "select sip_temp_alt_id as ID,sip_temp_alt_stk_krt_ad as AD," +
                    "sip_temp_alt_miktar as MIKTAR,sip_temp_alt_tutar as TUTAR,sip_temp_alt_stk_krt_id as STK_ID, " +
                    "sip_temp_alt_durum as DURUM,sip_temp_alt_saat as SAAT,sip_temp_alt_ust_id as UST," +
                    " sip_temp_alt_bolunen_adisyon as BOLUNEN from sip_temp_alt_tbl" +
                    " where sip_temp_alt_bolunen_adisyon='10' and sip_temp_alt_adisyon_no=@2";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataReader dr2 = sqlCom.ExecuteReader();
                while (dr2.Read())
                {
                    ListViewItem lvi = new ListViewItem(new string[]{
                                                                            dr2["UST"].ToString(),
																		dr2["AD"].ToString(),
																		Convert.ToDouble(dr2["MIKTAR"]).ToString("#,##0.##"),
																		Convert.ToString(Convert.ToDecimal(dr2["TUTAR"].ToString()).ToString("#,##0.00")),
																		//dr["sip_temp_tip"].ToString(),
																		dr2["ID"].ToString(),
                                                                        dr2["DURUM"].ToString(),
                                                                        dr2["STK_ID"].ToString(),
                                                                        dr2["BOLUNEN"].ToString()
                                                                        
						}, -1);
                    listAdisyon.Items.Add(lvi);
                }
                sqlCon.Close();
            }

            #endregion
        }
        private void frmAdisyonBol_Load(object sender, EventArgs e)
        {
            
            Kutuphane.TumKontrolleriCevir(Controls);
            cmbAdisyon.Items.Add(" ");
            cmbAdisyon.Items.Add(Dil.MetinCevir("ADISYON")+" 2");
            cmbAdisyon.Items.Add(Dil.MetinCevir("ADISYON") + " 3");
            cmbAdisyon.Items.Add(Dil.MetinCevir("ADISYON") + " 4");
            cmbAdisyon.Items.Add(Dil.MetinCevir("ADISYON") + " 5");
            cmbAdisyon.Items.Add(Dil.MetinCevir("ADISYON") + " 6");
            cmbAdisyon.Items.Add(Dil.MetinCevir("ADISYON") + " 7");
            cmbAdisyon.Items.Add(Dil.MetinCevir("ADISYON") + " 8");
            cmbAdisyon.Items.Add(Dil.MetinCevir("ADISYON") + " 9");
          
            sqlCon.ConnectionString = baglanti.adres2();
            //////////////sqlCon.Close();
            //////////////sqlCon.Open();
            //////////////sqlCom.CommandText = "update sip_temp_tbl set sip_temp_bolunen_adisyon='0' where sip_temp_adisyon_no=@1";
            //////////////sqlCom.Parameters.Clear();
            //////////////sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////sqlCom.ExecuteNonQuery();
            adisyonDoldur();
        }
        private void btnKapat_Click(object sender, EventArgs e)
        {
            
        }

        private void listAdisyonKarisik_DoubleClick(object sender, EventArgs e)
        {
            if (listAdisyonKarisik.SelectedItems.Count > 0)
            {

                string secilen_id = listAdisyonKarisik.Items[listAdisyonKarisik.SelectedItems[0].Index].SubItems[0].Text;
                ListViewItem lvi = new ListViewItem(new string[]{

                                                                    listAdisyonKarisik.Items[listAdisyonKarisik.SelectedItems[0].Index].SubItems[0].Text,
                                                                    listAdisyonKarisik.Items[listAdisyonKarisik.SelectedItems[0].Index].SubItems[1].Text,
                                                                    listAdisyonKarisik.Items[listAdisyonKarisik.SelectedItems[0].Index].SubItems[2].Text,
                                                                    listAdisyonKarisik.Items[listAdisyonKarisik.SelectedItems[0].Index].SubItems[3].Text,
                                                                    listAdisyonKarisik.Items[listAdisyonKarisik.SelectedItems[0].Index].SubItems[4].Text,
                                                                    listAdisyonKarisik.Items[listAdisyonKarisik.SelectedItems[0].Index].SubItems[5].Text,
                                                                    listAdisyonKarisik.Items[listAdisyonKarisik.SelectedItems[0].Index].SubItems[6].Text,
                                                                    listAdisyonKarisik.Items[listAdisyonKarisik.SelectedItems[0].Index].SubItems[7].Text,
                                                                    						
                }, -1);
                lstmasa.Items.Add(lvi);

                //listKarAd.Items[listKarAd.SelectedItems[0].Index].Remove();   
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "update sip_temp_alt_tbl set sip_temp_alt_bolunen_adisyon='1' where" +
                " sip_temp_alt_adisyon_no=@1 and sip_temp_alt_id='" + secilen_id + "'";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                sqlCom.ExecuteNonQuery();
            }
        }

        private void btnAktar2_Click(object sender, EventArgs e)
        {
            if (cmbAdisyon.SelectedIndex == 0)
            {
                MessageBox.Show(Dil.MetinCevir("DIGER_ADISYON_SECIN"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            #region adisyon2 Kayýt
            if (cmbAdisyon.SelectedIndex == 1)
            {

                for (int i = 0; i <= listAdisyon.Items.Count - 1; i++)
                {
                    string durum = listAdisyon.Items[i].SubItems[0].Text;
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                        " and sip_temp_id='" + durum + "'";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataReader read = sqlCom.ExecuteReader();
                    if (read.Read())
                    {
                        kontrol = read["sip_temp_stk_krt_id"].ToString();
                    }
                    else
                    {

                    }
                    if (kontrol == "1")
                    {
                        #region karýþýk ürünler
                        string siparisid = listAdisyon.Items[i].SubItems[0].Text;
                        string karisikid = listAdisyon.Items[i].SubItems[4].Text;

                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                            "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                            " and sip_temp_alt_id='" + karisikid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "2";
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }

                    else
                    {
                        #region normal ürünler
                        kayiturunid = listAdisyon.Items[i].SubItems[0].Text;
                        //if (kontrolid != kayiturunid)
                        //{
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='2' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }
                }
            }
            #endregion
            #region adisyon3 Kayýt
            if (cmbAdisyon.SelectedIndex == 2)
            {

                for (int i = 0; i <= listAdisyon.Items.Count - 1; i++)
                {
                    string durum = listAdisyon.Items[i].SubItems[0].Text;
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                        " and sip_temp_id='" + durum + "'";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataReader read = sqlCom.ExecuteReader();
                    if (read.Read())
                    {
                        kontrol = read["sip_temp_stk_krt_id"].ToString();
                    }
                    else
                    {

                    }
                    if (kontrol == "1")
                    {
                        #region karýþýk ürünler
                        string siparisid = listAdisyon.Items[i].SubItems[0].Text;
                        string karisikid = listAdisyon.Items[i].SubItems[4].Text;

                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                            "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                            " and sip_temp_alt_id='" + karisikid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "3";
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }

                    else
                    {
                        #region normal ürünler
                        kayiturunid = listAdisyon.Items[i].SubItems[0].Text;
                        //if (kontrolid != kayiturunid)
                        //{
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='3' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }
                }
            }
            #endregion
            #region adisyon4 Kayýt
            if (cmbAdisyon.SelectedIndex == 3)
            {

                for (int i = 0; i <= listAdisyon.Items.Count - 1; i++)
                {
                    string durum = listAdisyon.Items[i].SubItems[0].Text;
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                        " and sip_temp_id='" + durum + "'";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataReader read = sqlCom.ExecuteReader();
                    if (read.Read())
                    {
                        kontrol = read["sip_temp_stk_krt_id"].ToString();
                    }
                    else
                    {

                    }
                    if (kontrol == "1")
                    {
                        #region karýþýk ürünler
                        string siparisid = listAdisyon.Items[i].SubItems[0].Text;
                        string karisikid = listAdisyon.Items[i].SubItems[4].Text;

                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                            "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                            " and sip_temp_alt_id='" + karisikid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "4";
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }

                    else
                    {
                        #region normal ürünler
                        kayiturunid = listAdisyon.Items[i].SubItems[0].Text;
                        //if (kontrolid != kayiturunid)
                        //{
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='4' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }
                }
            }
            #endregion
            #region adisyon5 Kayýt
            if (cmbAdisyon.SelectedIndex == 4)
            {

                for (int i = 0; i <= listAdisyon.Items.Count - 1; i++)
                {
                    string durum = listAdisyon.Items[i].SubItems[0].Text;
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                        " and sip_temp_id='" + durum + "'";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataReader read = sqlCom.ExecuteReader();
                    if (read.Read())
                    {
                        kontrol = read["sip_temp_stk_krt_id"].ToString();
                    }
                    else
                    {

                    }
                    if (kontrol == "1")
                    {
                        #region karýþýk ürünler
                        string siparisid = listAdisyon.Items[i].SubItems[0].Text;
                        string karisikid = listAdisyon.Items[i].SubItems[4].Text;

                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                            "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                            " and sip_temp_alt_id='" + karisikid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "5";
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }

                    else
                    {
                        #region normal ürünler
                        kayiturunid = listAdisyon.Items[i].SubItems[0].Text;
                        //if (kontrolid != kayiturunid)
                        //{
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='5' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }
                }
            }
            #endregion
            #region adisyon6 Kayýt
            if (cmbAdisyon.SelectedIndex == 5)
            {

                for (int i = 0; i <= listAdisyon.Items.Count - 1; i++)
                {
                    string durum = listAdisyon.Items[i].SubItems[0].Text;
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                        " and sip_temp_id='" + durum + "'";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataReader read = sqlCom.ExecuteReader();
                    if (read.Read())
                    {
                        kontrol = read["sip_temp_stk_krt_id"].ToString();
                    }
                    else
                    {

                    }
                    if (kontrol == "1")
                    {
                        #region karýþýk ürünler
                        string siparisid = listAdisyon.Items[i].SubItems[0].Text;
                        string karisikid = listAdisyon.Items[i].SubItems[4].Text;

                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                            "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                            " and sip_temp_alt_id='" + karisikid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "6";
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }

                    else
                    {
                        #region normal ürünler
                        kayiturunid = listAdisyon.Items[i].SubItems[0].Text;
                        //if (kontrolid != kayiturunid)
                        //{
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='6' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }
                }
            }
            #endregion
            #region adisyon7 Kayýt
            if (cmbAdisyon.SelectedIndex == 6)
            {

                for (int i = 0; i <= listAdisyon.Items.Count - 1; i++)
                {
                    string durum = listAdisyon.Items[i].SubItems[0].Text;
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                        " and sip_temp_id='" + durum + "'";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataReader read = sqlCom.ExecuteReader();
                    if (read.Read())
                    {
                        kontrol = read["sip_temp_stk_krt_id"].ToString();
                    }
                    else
                    {

                    }
                    if (kontrol == "1")
                    {
                        #region karýþýk ürünler
                        string siparisid = listAdisyon.Items[i].SubItems[0].Text;
                        string karisikid = listAdisyon.Items[i].SubItems[4].Text;

                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                            "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                            " and sip_temp_alt_id='" + karisikid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "7";
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }

                    else
                    {
                        #region normal ürünler
                        kayiturunid = listAdisyon.Items[i].SubItems[0].Text;
                        //if (kontrolid != kayiturunid)
                        //{
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='7' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }
                }
            }
            #endregion
            #region adisyon8 Kayýt
            if (cmbAdisyon.SelectedIndex == 7)
            {

                for (int i = 0; i <= listAdisyon.Items.Count - 1; i++)
                {
                    string durum = listAdisyon.Items[i].SubItems[0].Text;
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                        " and sip_temp_id='" + durum + "'";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataReader read = sqlCom.ExecuteReader();
                    if (read.Read())
                    {
                        kontrol = read["sip_temp_stk_krt_id"].ToString();
                    }
                    else
                    {

                    }
                    if (kontrol == "1")
                    {
                        #region karýþýk ürünler
                        string siparisid = listAdisyon.Items[i].SubItems[0].Text;
                        string karisikid = listAdisyon.Items[i].SubItems[4].Text;

                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                            "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                            " and sip_temp_alt_id='" + karisikid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "8";
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }

                    else
                    {
                        #region normal ürünler
                        kayiturunid = listAdisyon.Items[i].SubItems[0].Text;
                        //if (kontrolid != kayiturunid)
                        //{
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='8' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }
                }
            }
            #endregion
            #region adisyon9 Kayýt
            if (cmbAdisyon.SelectedIndex == 8)
            {

                for (int i = 0; i <= listAdisyon.Items.Count - 1; i++)
                {
                    string durum = listAdisyon.Items[i].SubItems[0].Text;
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                        " and sip_temp_id='" + durum + "'";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataReader read = sqlCom.ExecuteReader();
                    if (read.Read())
                    {
                        kontrol = read["sip_temp_stk_krt_id"].ToString();
                    }
                    else
                    {

                    }
                    if (kontrol == "1")
                    {
                        #region karýþýk ürünler
                        string siparisid = listAdisyon.Items[i].SubItems[0].Text;
                        string karisikid = listAdisyon.Items[i].SubItems[4].Text;

                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                            "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                            " and sip_temp_alt_id='" + karisikid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "9";
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }

                    else
                    {
                        #region normal ürünler
                        kayiturunid = listAdisyon.Items[i].SubItems[0].Text;
                        //if (kontrolid != kayiturunid)
                        //{
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='9' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }
                }
            }
            #endregion
            #region adisyon10 Kayýt
            if (cmbAdisyon.SelectedIndex == 9)
            {

                for (int i = 0; i <= listAdisyon.Items.Count - 1; i++)
                {
                    string durum = listAdisyon.Items[i].SubItems[0].Text;
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                        " and sip_temp_id='" + durum + "'";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataReader read = sqlCom.ExecuteReader();
                    if (read.Read())
                    {
                        kontrol = read["sip_temp_stk_krt_id"].ToString();
                    }
                    else
                    {

                    }
                    if (kontrol == "1")
                    {
                        #region karýþýk ürünler
                        string siparisid = listAdisyon.Items[i].SubItems[0].Text;
                        string karisikid = listAdisyon.Items[i].SubItems[4].Text;

                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                            "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                            " and sip_temp_alt_id='" + karisikid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "2";
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }

                    else
                    {
                        #region normal ürünler
                        kayiturunid = listAdisyon.Items[i].SubItems[0].Text;
                        //if (kontrolid != kayiturunid)
                        //{
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='10' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }
                }
            }
            #endregion
            adisyonDoldur();
            digerAdisyonDoldur();
        }

        private void button38_Click(object sender, EventArgs e)
        {
            if (cmbAdisyon.SelectedIndex == 0)
            {
                MessageBox.Show(Dil.MetinCevir("DIGER_ADISYON_SECIN"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            #region adisyon2 Kayýt
            if (cmbAdisyon.SelectedIndex == 1)
            {

                for (int i = 0; i <= listAdisyon.Items.Count - 1; i++)
                {
                    string durum = listAdisyon.Items[i].SubItems[0].Text;
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                        " and sip_temp_id='" + durum + "'";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataReader read = sqlCom.ExecuteReader();
                    if (read.Read())
                    {
                        kontrol = read["sip_temp_stk_krt_id"].ToString();
                    }
                    else
                    {

                    }
                    if (kontrol == "1")
                    {
                        #region karýþýk ürünler
                        string siparisid = listAdisyon.Items[i].SubItems[0].Text;
                        string karisikid = listAdisyon.Items[i].SubItems[4].Text;

                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                            "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                            " and sip_temp_alt_id='" + karisikid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "2";
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }

                    else
                    {
                        #region normal ürünler
                        kayiturunid = listAdisyon.Items[i].SubItems[0].Text;
                        //if (kontrolid != kayiturunid)
                        //{
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='2' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }
                }
            }
            #endregion
            #region adisyon3 Kayýt
            if (cmbAdisyon.SelectedIndex == 2)
            {

                for (int i = 0; i <= listAdisyon.Items.Count - 1; i++)
                {
                    string durum = listAdisyon.Items[i].SubItems[0].Text;
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                        " and sip_temp_id='" + durum + "'";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataReader read = sqlCom.ExecuteReader();
                    if (read.Read())
                    {
                        kontrol = read["sip_temp_stk_krt_id"].ToString();
                    }
                    else
                    {

                    }
                    if (kontrol == "1")
                    {
                        #region karýþýk ürünler
                        string siparisid = listAdisyon.Items[i].SubItems[0].Text;
                        string karisikid = listAdisyon.Items[i].SubItems[4].Text;

                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                            "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                            " and sip_temp_alt_id='" + karisikid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "3";
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }

                    else
                    {
                        #region normal ürünler
                        kayiturunid = listAdisyon.Items[i].SubItems[0].Text;
                        //if (kontrolid != kayiturunid)
                        //{
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='3' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }
                }
            }
            #endregion
            #region adisyon4 Kayýt
            if (cmbAdisyon.SelectedIndex == 3)
            {

                for (int i = 0; i <= listAdisyon.Items.Count - 1; i++)
                {
                    string durum = listAdisyon.Items[i].SubItems[0].Text;
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                        " and sip_temp_id='" + durum + "'";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataReader read = sqlCom.ExecuteReader();
                    if (read.Read())
                    {
                        kontrol = read["sip_temp_stk_krt_id"].ToString();
                    }
                    else
                    {

                    }
                    if (kontrol == "1")
                    {
                        #region karýþýk ürünler
                        string siparisid = listAdisyon.Items[i].SubItems[0].Text;
                        string karisikid = listAdisyon.Items[i].SubItems[4].Text;

                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                            "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                            " and sip_temp_alt_id='" + karisikid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "4";
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }

                    else
                    {
                        #region normal ürünler
                        kayiturunid = listAdisyon.Items[i].SubItems[0].Text;
                        //if (kontrolid != kayiturunid)
                        //{
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='4' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }
                }
            }
            #endregion
            #region adisyon5 Kayýt
            if (cmbAdisyon.SelectedIndex == 4)
            {

                for (int i = 0; i <= listAdisyon.Items.Count - 1; i++)
                {
                    string durum = listAdisyon.Items[i].SubItems[0].Text;
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                        " and sip_temp_id='" + durum + "'";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataReader read = sqlCom.ExecuteReader();
                    if (read.Read())
                    {
                        kontrol = read["sip_temp_stk_krt_id"].ToString();
                    }
                    else
                    {

                    }
                    if (kontrol == "1")
                    {
                        #region karýþýk ürünler
                        string siparisid = listAdisyon.Items[i].SubItems[0].Text;
                        string karisikid = listAdisyon.Items[i].SubItems[4].Text;

                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                            "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                            " and sip_temp_alt_id='" + karisikid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "5";
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }

                    else
                    {
                        #region normal ürünler
                        kayiturunid = listAdisyon.Items[i].SubItems[0].Text;
                        //if (kontrolid != kayiturunid)
                        //{
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='5' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }
                }
            }
            #endregion
            #region adisyon6 Kayýt
            if (cmbAdisyon.SelectedIndex == 5)
            {

                for (int i = 0; i <= listAdisyon.Items.Count - 1; i++)
                {
                    string durum = listAdisyon.Items[i].SubItems[0].Text;
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                        " and sip_temp_id='" + durum + "'";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataReader read = sqlCom.ExecuteReader();
                    if (read.Read())
                    {
                        kontrol = read["sip_temp_stk_krt_id"].ToString();
                    }
                    else
                    {

                    }
                    if (kontrol == "1")
                    {
                        #region karýþýk ürünler
                        string siparisid = listAdisyon.Items[i].SubItems[0].Text;
                        string karisikid = listAdisyon.Items[i].SubItems[4].Text;

                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                            "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                            " and sip_temp_alt_id='" + karisikid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "6";
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }

                    else
                    {
                        #region normal ürünler
                        kayiturunid = listAdisyon.Items[i].SubItems[0].Text;
                        //if (kontrolid != kayiturunid)
                        //{
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='6' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }
                }
            }
            #endregion
            #region adisyon7 Kayýt
            if (cmbAdisyon.SelectedIndex == 6)
            {

                for (int i = 0; i <= listAdisyon.Items.Count - 1; i++)
                {
                    string durum = listAdisyon.Items[i].SubItems[0].Text;
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                        " and sip_temp_id='" + durum + "'";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataReader read = sqlCom.ExecuteReader();
                    if (read.Read())
                    {
                        kontrol = read["sip_temp_stk_krt_id"].ToString();
                    }
                    else
                    {

                    }
                    if (kontrol == "1")
                    {
                        #region karýþýk ürünler
                        string siparisid = listAdisyon.Items[i].SubItems[0].Text;
                        string karisikid = listAdisyon.Items[i].SubItems[4].Text;

                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                            "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                            " and sip_temp_alt_id='" + karisikid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "7";
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }

                    else
                    {
                        #region normal ürünler
                        kayiturunid = listAdisyon.Items[i].SubItems[0].Text;
                        //if (kontrolid != kayiturunid)
                        //{
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='7' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }
                }
            }
            #endregion
            #region adisyon8 Kayýt
            if (cmbAdisyon.SelectedIndex == 7)
            {

                for (int i = 0; i <= listAdisyon.Items.Count - 1; i++)
                {
                    string durum = listAdisyon.Items[i].SubItems[0].Text;
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                        " and sip_temp_id='" + durum + "'";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataReader read = sqlCom.ExecuteReader();
                    if (read.Read())
                    {
                        kontrol = read["sip_temp_stk_krt_id"].ToString();
                    }
                    else
                    {

                    }
                    if (kontrol == "1")
                    {
                        #region karýþýk ürünler
                        string siparisid = listAdisyon.Items[i].SubItems[0].Text;
                        string karisikid = listAdisyon.Items[i].SubItems[4].Text;

                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                            "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                            " and sip_temp_alt_id='" + karisikid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "8";
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }

                    else
                    {
                        #region normal ürünler
                        kayiturunid = listAdisyon.Items[i].SubItems[0].Text;
                        //if (kontrolid != kayiturunid)
                        //{
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='8' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }
                }
            }
            #endregion
            #region adisyon9 Kayýt
            if (cmbAdisyon.SelectedIndex == 8)
            {

                for (int i = 0; i <= listAdisyon.Items.Count - 1; i++)
                {
                    string durum = listAdisyon.Items[i].SubItems[0].Text;
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                        " and sip_temp_id='" + durum + "'";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataReader read = sqlCom.ExecuteReader();
                    if (read.Read())
                    {
                        kontrol = read["sip_temp_stk_krt_id"].ToString();
                    }
                    else
                    {

                    }
                    if (kontrol == "1")
                    {
                        #region karýþýk ürünler
                        string siparisid = listAdisyon.Items[i].SubItems[0].Text;
                        string karisikid = listAdisyon.Items[i].SubItems[4].Text;

                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                            "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                            " and sip_temp_alt_id='" + karisikid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "9";
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }

                    else
                    {
                        #region normal ürünler
                        kayiturunid = listAdisyon.Items[i].SubItems[0].Text;
                        //if (kontrolid != kayiturunid)
                        //{
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='9' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }
                }
            }
            #endregion
            #region adisyon10 Kayýt
            if (cmbAdisyon.SelectedIndex == 9)
            {

                for (int i = 0; i <= listAdisyon.Items.Count - 1; i++)
                {
                    string durum = listAdisyon.Items[i].SubItems[0].Text;
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                        " and sip_temp_id='" + durum + "'";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataReader read = sqlCom.ExecuteReader();
                    if (read.Read())
                    {
                        kontrol = read["sip_temp_stk_krt_id"].ToString();
                    }
                    else
                    {

                    }
                    if (kontrol == "1")
                    {
                        #region karýþýk ürünler
                        string siparisid = listAdisyon.Items[i].SubItems[0].Text;
                        string karisikid = listAdisyon.Items[i].SubItems[4].Text;

                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                            "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                            " and sip_temp_alt_id='" + karisikid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "2";
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }

                    else
                    {
                        #region normal ürünler
                        kayiturunid = listAdisyon.Items[i].SubItems[0].Text;
                        //if (kontrolid != kayiturunid)
                        //{
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='10' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCom.ExecuteNonQuery();
                        sqlCon.Close();
                        #endregion
                    }
                }
            }
            #endregion
            adisyonDoldur();
            digerAdisyonDoldur();
        }

        private void btnGeriAl2_Click(object sender, EventArgs e)
        {
            for (int i = 0; i <= listAdisyon.Items.Count - 1; i++)
            {
                #region adisyon2'den geri al
                if (cmbAdisyon.SelectedIndex == 1)
                {
                    for (int s = 0; s <= lstmasa.Items.Count - 1; s++)
                    {
                        string durum = lstmasa.Items[s].SubItems[0].Text;
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                            " and sip_temp_id='" + durum + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataReader read = sqlCom.ExecuteReader();
                        if (read.Read())
                        {
                            kontrol = read["sip_temp_stk_krt_id"].ToString();
                        }
                        else
                        {

                        }
                        if (kontrol == "1")
                        {
                            #region karýþýk ürünler
                            string siparisid = lstmasa.Items[s].SubItems[0].Text;
                            string karisikid = lstmasa.Items[s].SubItems[4].Text;

                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                                "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                                " and sip_temp_alt_id='" + karisikid + "'";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
                            sqlCom.ExecuteNonQuery();
                            sqlCon.Close();
                            #endregion
                        }

                        else
                        {
                            #region normal ürünler
                            kayiturunid = lstmasa.Items[s].SubItems[0].Text;
                            //if (kontrolid != kayiturunid)
                            //{
                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='0' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCom.ExecuteNonQuery();
                            sqlCon.Close();
                            #endregion
                        }
                    }
                }
                #endregion
                #region adisyon3'den geri al
                if (cmbAdisyon.SelectedIndex == 2)
                {
                    for (int s = 0; s <= lstmasa.Items.Count - 1; s++)
                    {
                        string durum = lstmasa.Items[s].SubItems[0].Text;
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                            " and sip_temp_id='" + durum + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataReader read = sqlCom.ExecuteReader();
                        if (read.Read())
                        {
                            kontrol = read["sip_temp_stk_krt_id"].ToString();
                        }
                        else
                        {

                        }
                        if (kontrol == "1")
                        {
                            #region karýþýk ürünler
                            string siparisid = lstmasa.Items[s].SubItems[0].Text;
                            string karisikid = lstmasa.Items[s].SubItems[4].Text;

                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                                "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                                " and sip_temp_alt_id='" + karisikid + "'";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
                            sqlCom.ExecuteNonQuery();
                            sqlCon.Close();
                            #endregion
                        }

                        else
                        {
                            #region normal ürünler
                            kayiturunid = lstmasa.Items[s].SubItems[0].Text;
                            //if (kontrolid != kayiturunid)
                            //{
                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='0' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCom.ExecuteNonQuery();
                            sqlCon.Close();
                            #endregion
                        }
                    }
                }
                #endregion
                #region adisyon4'den geri al
                if (cmbAdisyon.SelectedIndex == 3)
                {
                    for (int s = 0; s <= lstmasa.Items.Count - 1; s++)
                    {
                        string durum = lstmasa.Items[s].SubItems[0].Text;
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                            " and sip_temp_id='" + durum + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataReader read = sqlCom.ExecuteReader();
                        if (read.Read())
                        {
                            kontrol = read["sip_temp_stk_krt_id"].ToString();
                        }
                        else
                        {

                        }
                        if (kontrol == "1")
                        {
                            #region karýþýk ürünler
                            string siparisid = lstmasa.Items[s].SubItems[0].Text;
                            string karisikid = lstmasa.Items[s].SubItems[4].Text;

                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                                "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                                " and sip_temp_alt_id='" + karisikid + "'";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
                            sqlCom.ExecuteNonQuery();
                            sqlCon.Close();
                            #endregion
                        }

                        else
                        {
                            #region normal ürünler
                            kayiturunid = lstmasa.Items[s].SubItems[0].Text;
                            //if (kontrolid != kayiturunid)
                            //{
                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='0' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCom.ExecuteNonQuery();
                            sqlCon.Close();
                            #endregion
                        }
                    }
                }
                #endregion
                #region adisyon5'den geri al
                if (cmbAdisyon.SelectedIndex == 4)
                {
                    for (int s = 0; s <= lstmasa.Items.Count - 1; s++)
                    {
                        string durum = lstmasa.Items[s].SubItems[0].Text;
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                            " and sip_temp_id='" + durum + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataReader read = sqlCom.ExecuteReader();
                        if (read.Read())
                        {
                            kontrol = read["sip_temp_stk_krt_id"].ToString();
                        }
                        else
                        {

                        }
                        if (kontrol == "1")
                        {
                            #region karýþýk ürünler
                            string siparisid = lstmasa.Items[s].SubItems[0].Text;
                            string karisikid = lstmasa.Items[s].SubItems[4].Text;

                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                                "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                                " and sip_temp_alt_id='" + karisikid + "'";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
                            sqlCom.ExecuteNonQuery();
                            sqlCon.Close();
                            #endregion
                        }

                        else
                        {
                            #region normal ürünler
                            kayiturunid = lstmasa.Items[s].SubItems[0].Text;
                            //if (kontrolid != kayiturunid)
                            //{
                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='0' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCom.ExecuteNonQuery();
                            sqlCon.Close();
                            #endregion
                        }
                    }
                }
                #endregion
                #region adisyon6'den geri al
                if (cmbAdisyon.SelectedIndex == 5)
                {
                    for (int s = 0; s <= lstmasa.Items.Count - 1; s++)
                    {
                        string durum = lstmasa.Items[s].SubItems[0].Text;
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                            " and sip_temp_id='" + durum + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataReader read = sqlCom.ExecuteReader();
                        if (read.Read())
                        {
                            kontrol = read["sip_temp_stk_krt_id"].ToString();
                        }
                        else
                        {

                        }
                        if (kontrol == "1")
                        {
                            #region karýþýk ürünler
                            string siparisid = lstmasa.Items[s].SubItems[0].Text;
                            string karisikid = lstmasa.Items[s].SubItems[4].Text;

                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                                "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                                " and sip_temp_alt_id='" + karisikid + "'";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
                            sqlCom.ExecuteNonQuery();
                            sqlCon.Close();
                            #endregion
                        }

                        else
                        {
                            #region normal ürünler
                            kayiturunid = lstmasa.Items[s].SubItems[0].Text;
                            //if (kontrolid != kayiturunid)
                            //{
                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='0' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCom.ExecuteNonQuery();
                            sqlCon.Close();
                            #endregion
                        }
                    }
                }
                #endregion
                #region adisyon7'den geri al
                if (cmbAdisyon.SelectedIndex == 6)
                {
                    for (int s = 0; s <= lstmasa.Items.Count - 1; s++)
                    {
                        string durum = lstmasa.Items[s].SubItems[0].Text;
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                            " and sip_temp_id='" + durum + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataReader read = sqlCom.ExecuteReader();
                        if (read.Read())
                        {
                            kontrol = read["sip_temp_stk_krt_id"].ToString();
                        }
                        else
                        {

                        }
                        if (kontrol == "1")
                        {
                            #region karýþýk ürünler
                            string siparisid = lstmasa.Items[s].SubItems[0].Text;
                            string karisikid = lstmasa.Items[s].SubItems[4].Text;

                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                                "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                                " and sip_temp_alt_id='" + karisikid + "'";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
                            sqlCom.ExecuteNonQuery();
                            sqlCon.Close();
                            #endregion
                        }

                        else
                        {
                            #region normal ürünler
                            kayiturunid = lstmasa.Items[s].SubItems[0].Text;
                            //if (kontrolid != kayiturunid)
                            //{
                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='0' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCom.ExecuteNonQuery();
                            sqlCon.Close();
                            #endregion
                        }
                    }
                }
                #endregion
                #region adisyon8'den geri al
                if (cmbAdisyon.SelectedIndex == 7)
                {
                    for (int s = 0; s <= lstmasa.Items.Count - 1; s++)
                    {
                        string durum = lstmasa.Items[s].SubItems[0].Text;
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                            " and sip_temp_id='" + durum + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataReader read = sqlCom.ExecuteReader();
                        if (read.Read())
                        {
                            kontrol = read["sip_temp_stk_krt_id"].ToString();
                        }
                        else
                        {

                        }
                        if (kontrol == "1")
                        {
                            #region karýþýk ürünler
                            string siparisid = lstmasa.Items[s].SubItems[0].Text;
                            string karisikid = lstmasa.Items[s].SubItems[4].Text;

                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                                "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                                " and sip_temp_alt_id='" + karisikid + "'";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
                            sqlCom.ExecuteNonQuery();
                            sqlCon.Close();
                            #endregion
                        }

                        else
                        {
                            #region normal ürünler
                            kayiturunid = lstmasa.Items[s].SubItems[0].Text;
                            //if (kontrolid != kayiturunid)
                            //{
                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='0' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCom.ExecuteNonQuery();
                            sqlCon.Close();
                            #endregion
                        }
                    }
                }
                #endregion
                #region adisyon9'den geri al
                if (cmbAdisyon.SelectedIndex == 8)
                {
                    for (int s = 0; s <= lstmasa.Items.Count - 1; s++)
                    {
                        string durum = lstmasa.Items[s].SubItems[0].Text;
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                            " and sip_temp_id='" + durum + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataReader read = sqlCom.ExecuteReader();
                        if (read.Read())
                        {
                            kontrol = read["sip_temp_stk_krt_id"].ToString();
                        }
                        else
                        {

                        }
                        if (kontrol == "1")
                        {
                            #region karýþýk ürünler
                            string siparisid = lstmasa.Items[s].SubItems[0].Text;
                            string karisikid = lstmasa.Items[s].SubItems[4].Text;

                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                                "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                                " and sip_temp_alt_id='" + karisikid + "'";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
                            sqlCom.ExecuteNonQuery();
                            sqlCon.Close();
                            #endregion
                        }

                        else
                        {
                            #region normal ürünler
                            kayiturunid = lstmasa.Items[s].SubItems[0].Text;
                            //if (kontrolid != kayiturunid)
                            //{
                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='0' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCom.ExecuteNonQuery();
                            sqlCon.Close();
                            #endregion
                        }
                    }
                }
                #endregion
                #region adisyon10'den geri al
                if (cmbAdisyon.SelectedIndex == 9)
                {
                    for (int s = 0; s <= lstmasa.Items.Count - 1; s++)
                    {
                        string durum = lstmasa.Items[s].SubItems[0].Text;
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon from sip_temp_tbl where sip_temp_adisyon_no=@2" +
                            " and sip_temp_id='" + durum + "'";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataReader read = sqlCom.ExecuteReader();
                        if (read.Read())
                        {
                            kontrol = read["sip_temp_stk_krt_id"].ToString();
                        }
                        else
                        {

                        }
                        if (kontrol == "1")
                        {
                            #region karýþýk ürünler
                            string siparisid = lstmasa.Items[s].SubItems[0].Text;
                            string karisikid = lstmasa.Items[s].SubItems[4].Text;

                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "UPDATE sip_temp_alt_tbl SET sip_temp_alt_bolunen_adisyon=@3," +
                                "sip_temp_alt_durum='1' WHERE sip_temp_alt_adisyon_no=@2" +
                                " and sip_temp_alt_id='" + karisikid + "'";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
                            sqlCom.ExecuteNonQuery();
                            sqlCon.Close();
                            #endregion
                        }

                        else
                        {
                            #region normal ürünler
                            kayiturunid = lstmasa.Items[s].SubItems[0].Text;
                            //if (kontrolid != kayiturunid)
                            //{
                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "UPDATE sip_temp_tbl set sip_temp_bolunen_adisyon='0' where sip_temp_adisyon_no=@2 and sip_temp_id='" + kayiturunid + "'";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCom.ExecuteNonQuery();
                            sqlCon.Close();
                            #endregion
                        }
                    }
                }
                #endregion
            }

            adisyonDoldur();
            digerAdisyonDoldur();
        }

        private void btnAdisyon_Click(object sender, EventArgs e)
        {
            if (cmbAdisyon.SelectedIndex==1)
            {
                lblbolunen.Text = "2";
            }
            if (cmbAdisyon.SelectedIndex == 2)
            {
               lblbolunen.Text= "3";
            }
            if (cmbAdisyon.SelectedIndex == 3)
            {
               lblbolunen.Text= "4";
            }
            if (cmbAdisyon.SelectedIndex == 4)
            {
               lblbolunen.Text= "5";
            }
            if (cmbAdisyon.SelectedIndex == 5)
            {
               lblbolunen.Text= "6";
            }
            if (cmbAdisyon.SelectedIndex == 6)
            {
               lblbolunen.Text= "7";
            }
            if (cmbAdisyon.SelectedIndex == 7)
            {
               lblbolunen.Text= "8";
            }
            if (cmbAdisyon.SelectedIndex == 8)
            {
               lblbolunen.Text= "9";
            }
            if (cmbAdisyon.SelectedIndex == 9)
            {
               lblbolunen.Text= "10";
            }
            if (cmbAdisyon.SelectedIndex == 0)
            {
                lblbolunen.Text = "0";
            }
           
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
                "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
                "sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon,sip_temp_porsiyon_miktar, sum(sip_temp_id)" +
                "from sip_temp_tbl where sip_temp_adisyon_no=@1 " +
                "group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
                "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
                "sip_temp_alt_ad,sip_temp_porsiyon_miktar,sip_temp_kat_id,sip_temp_alt_adisyon";
            sqlCom.Parameters.Clear();
            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            SqlDataAdapter myadpt = new SqlDataAdapter(sqlCom);
            DataSet ds = new DataSet();
            myadpt.Fill(ds);
            DataRowCollection drc = ds.Tables[0].Rows;
            int sayi = drc.Count;
            if (sayi > 0)
            {
                foreach (DataRow dr in drc)
                {

                    if (dr["sip_temp_stk_krt_id"].ToString() == "1")//
                    {
                        #region ürün karýsýk olduðunda buraya bakýlacak
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "SELECT [sip_temp_alt_id],[sip_temp_alt_ust_id]" +
                                    ",[sip_temp_alt_stk_krt_id],[sip_temp_alt_stk_krt_ad],[sip_temp_alt_miktar]" +
                                    ",[sip_temp_alt_tutar],[sip_temp_alt_durum],[sip_temp_alt_saat],[sip_temp_alt_adisyon_no]" +
                                    ",[sip_temp_alt_stk_krt_id] FROM [sip_temp_alt_tbl] where sip_temp_alt_ust_id=@1 and sip_temp_bolunen_adisyon=@2";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                        sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.bolunenadisyon;
                        SqlDataAdapter myadpt1 = new SqlDataAdapter(sqlCom);
                        DataSet ds1 = new DataSet();
                        myadpt1.Fill(ds1);
                        DataRowCollection drc1 = ds1.Tables[0].Rows;
                        int sayi1 = drc1.Count;
                        if (sayi1 > 0)
                        {
                            foreach (DataRow dr1 in drc1)
                            {
                                sqlCon.Close();
                                sqlCon.Open();
                                sqlCom.CommandText = "SELECT [stk_krt_id],[stk_krt_kod],[stk_krt_ad]" +
                                    ",[stk_krt_brm_id_1],[stk_krt_brm_id_2],[stk_krt_brm_id_3]" +
                                    ",[stk_krt_ozl_kd_id],[stk_krt_satis_fyt_brm_id],[stk_krt_satis_fiyat_1]" +
                                    ",[stk_krt_satis_fiyat_2],[stk_krt_satis_fiyat_3],[stk_krt_durum]" +
                                    ",[stk_krt_tip],[stk_krt_gonderildi],[stk_krt_subede_gorunsun]" +
                                    ",[stk_krt_yazici],[stk_krt_yazdirilsin],[stk_krt_plu_tanim]" +
                                    "FROM [stk_krt_tbl] where stk_krt_id=@1";
                                sqlCom.Parameters.Clear();
                                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr1["sip_temp_alt_stk_krt_id"].ToString();
                                SqlDataReader SqlRdr = sqlCom.ExecuteReader();
                                if (SqlRdr.Read())
                                {

                                    string tutar = SqlRdr["stk_krt_satis_fiyat_1"].ToString();
                                    sqlCon.Close();
                                    sqlCon.Open();
                                    sqlCom.CommandText = "update sip_temp_alt_tbl set sip_temp_alt_tutar=sip_temp_alt_miktar*@1 where sip_temp_alt_id=@2";
                                    sqlCom.Parameters.Clear();
                                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = tutar;
                                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr1["sip_temp_alt_id"].ToString();
                                    if (sqlCom.ExecuteNonQuery() < 1)
                                    {
                                        sqlCon.Close();
                                    }
                                    else
                                    {
                                        sqlCon.Close();
                                    }
                                }
                            }
                            // Karýþýk ürün toplam fiyatý yazýlýyor

                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "select sum(sip_temp_alt_tutar) as toplam from sip_temp_alt_tbl where sip_temp_alt_ust_id=@1";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                            SqlDataReader SqlRdr2 = sqlCom.ExecuteReader();
                            if (SqlRdr2.Read())
                            {
                                string yenitutar = SqlRdr2["toplam"].ToString();
                                sqlCon.Close();
                                sqlCon.Open();
                                sqlCom.CommandText = "update sip_temp_tbl set sip_temp_tutar=@1 where sip_temp_id=@2 ";
                                sqlCom.Parameters.Clear();
                                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = yenitutar;
                                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                if (sqlCom.ExecuteNonQuery() < 1)
                                {
                                    sqlCon.Close();
                                }
                                else
                                {
                                    sqlCon.Close();
                                }

                            }
                            else
                            {
                                sqlCon.Close();
                            }

                        }
                        #endregion
                    }
                    else
                    {
                        //Application.DoEvents();
                        //this.TopMost = false;

                        #region ürün karýþýk deðil se normal ie
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "SELECT [stk_krt_id],[stk_krt_kod],[stk_krt_ad]" +
                                    ",[stk_krt_brm_id_1],[stk_krt_brm_id_2],[stk_krt_brm_id_3]" +
                                    ",[stk_krt_ozl_kd_id],[stk_krt_satis_fyt_brm_id],[stk_krt_satis_fiyat_1]" +
                                    ",[stk_krt_satis_fiyat_2],[stk_krt_satis_fiyat_3],[stk_krt_durum]" +
                                    ",[stk_krt_tip],[stk_krt_gonderildi],[stk_krt_subede_gorunsun]" +
                                    ",[stk_krt_yazici],[stk_krt_yazdirilsin],[stk_krt_plu_tanim]" +
                                    "FROM [stk_krt_tbl] where stk_krt_id=@5";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@5", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                        string d = dr["sip_temp_id"].ToString();
                        string iddf = dr["sip_temp_stk_krt_id"].ToString();
                        SqlDataReader SqlRdr = sqlCom.ExecuteReader();
                        string tutar = "";
                        string ekstraTutar = "";
                        double eksstraTutar = 0;
                        string kampanyatutar = "";
                        if (SqlRdr.Read())
                        {
                            try
                            {
                                //serap deneme 
                                string tarih = DateTime.Now.ToString("MM.dd.yyyy HH:mm:ss");
                                string sql = "SELECT (tbl_happy_hour_alt_urun_tutar) from tbl_happy_hour_alt left join tbl_happy_hour_ust on tbl_happy_hour_ust_id=tbl_happy_hour_alt_ust_id" +
                                " where (tbl_happy_hour_alt_islem_tip='110' or tbl_happy_hour_alt_islem_tip='101' or tbl_happy_hour_alt_islem_tip='100') and tbl_happy_hour_alt_urun_id='" + iddf + "'"+
                                "and ( getdate() between tbl_happy_hour_bas and tbl_happy_hour_bit )"+
                                "and ("+
                                "convert(datetime,str(datepart(hour,getdate()),2) + ':' + str(datepart(minute,getdate()),2) + ':' + str(datepart(second,getdate()),2))"+
                                " between "+
                                "convert(datetime,str(datepart(hour,tbl_happy_hour_bas),2) + ':' + str(datepart(minute,tbl_happy_hour_bas),2) + ':' + str(datepart(second,tbl_happy_hour_bas),2))"+
                                " and "+
                                "convert(datetime,str(datepart(hour,tbl_happy_hour_bit),2) + ':' + str(datepart(minute,tbl_happy_hour_bit),2) + ':' + str(datepart(second,tbl_happy_hour_bit),2)))";
                                kampanyatutar = baglanti.SqlSonucu(sql);
                                if (kampanyatutar != "0" && kampanyatutar != "" && kampanyatutar != null)
                                {
                                    double sipmiktari = 0;
                                    sipmiktari = Convert.ToDouble(dr["sip_temp_miktar"]);
                                    double sipmiktariporsiyon = 0;
                                    sipmiktariporsiyon = Convert.ToDouble(dr["sip_temp_porsiyon_miktar"]);
                                    double kampanyafiyat = 0;
                                    kampanyafiyat = Convert.ToDouble(kampanyatutar);
                                    tutar = kampanyatutar;
                                }
                                else //if (kampanyatutar == "0"||kampanyatutar=="")
                                {
                                    ekstraTutar = baglanti.SqlSonucu("SELECT sum(ekstra_mlzm_ekle_ek_fiyat) " +
                                        "from ekstra_mlzm_ekle_tbl " +
                                        "where ekstra_mlzm_ekle_sip_temp_id='" + d + "'" +
                                        " and ekstra_mlzm_ekle_stk_krt_id='" + iddf + "'");
                                    if (ekstraTutar == "")
                                    {
                                        ekstraTutar = "0";
                                        eksstraTutar = Convert.ToDouble(ekstraTutar);

                                    }
                                    eksstraTutar = Convert.ToDouble(ekstraTutar);
                                    double ilktutar = 0;
                                    ilktutar = Convert.ToDouble(SqlRdr["stk_krt_satis_fiyat_1"]);
                                    double sipmiktar = 0;
                                    sipmiktar = Convert.ToDouble(dr["sip_temp_miktar"]);
                                    double porssmiktar = 0;
                                    porssmiktar = Convert.ToDouble(dr["sip_temp_porsiyon_miktar"]);
                                    tutar = Convert.ToString((sipmiktar * porssmiktar * ilktutar) + eksstraTutar);


                                }
                                sqlCon.Close();
                                sqlCon.Open();
                                sqlCom.CommandText = "update sip_temp_tbl set sip_temp_tutar='" + tutar + "' where sip_temp_id=@2";
                                //(sip_temp_miktar*sip_temp_porsiyon_miktar*@1)+" + ekstraTutar + " 
                                sqlCom.Parameters.Clear();
                                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = tutar;
                                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                if (sqlCom.ExecuteNonQuery() < 1)
                                {
                                    sqlCon.Close();
                                }
                                else
                                {
                                    sqlCon.Close();
                                }
                            }
                            catch (Exception f)
                            {
                                MessageBox.Show(Dil.MetinCevir("Bir Hata oluþtu") + ' ' + f);
                            }

                        }
                        #endregion
                    }

                }

            }
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select sum (sip_temp_tutar)as toplam from sip_temp_tbl where sip_temp_adisyon_no=@1 and sip_temp_bolunen_adisyon=@2 and sip_temp_alt_id='0'";
            sqlCom.Parameters.Clear();
            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = lblbolunen.Text.ToString(); ;
            SqlDataReader SqlRdr3 = sqlCom.ExecuteReader();
            if (SqlRdr3.Read())
            {
                string adisyontutar = SqlRdr3[0].ToString();

                sqlCon.Close();
                sqlCon.Open();
                string sontutar = adisyontutari;
                sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@1,sip_detay_tutar=@2 WHERE sip_detay_adisyon_no=@3";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = "1";
                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = adisyontutar;//adisyontutar;
                //sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonDeger;
                sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = lblbolunen.Text.ToString();
                if (sqlCom.ExecuteNonQuery() < 1)
                {
                    sqlCon.Close();
                }
                else
                {
                    sqlCon.Close();
                }

            }

            printDocument3.PrinterSettings.PrinterName = frmAnaForm.ads1;//"ADS1";
            frmAdisyonIzleme.bolunenadison = lblbolunen.Text.ToString();
            printDocument3.Print();
        }

        private void btnKapat2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void printDocument3_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            bolunen = frmAdisyonIzleme.bolunenadison;
            DovizBul();
            {
                sqlCon.Close();
                sqlCon.Open();
                #region tasarýmý çek
                sqlCom.CommandText = "select [tbl_adisyon_dizayn_id],[tbl_adisyon_dizayn_tip_id]," +
                   " [tbl_adisyon_dizayn_1],[tbl_adisyon_dizayn_2],[tbl_adisyon_dizayn_3],[tbl_adisyon_dizayn_4]" +
                   ",[tbl_adisyon_dizayn_5],[tbl_adisyon_dizayn_6],[tbl_adisyon_dizayn_7],[tbl_adisyon_dizayn_8]" +
                   ",[tbl_adisyon_dizayn_9],[tbl_adisyon_dizayn_10],[tbl_adisyon_dizayn_11],[tbl_adisyon_dizayn_12]" +
                   ",[tbl_adisyon_dizayn_13],[tbl_adisyon_dizayn_14],[tbl_adisyon_dizayn_15],[tbl_adisyon_dizayn_16]" +
                   ",[tbl_adisyon_dizayn_17],[tbl_adisyon_dizayn_18],[tbl_adisyon_dizayn_19],[tbl_adisyon_dizayn_20]" +
                   ",[tbl_adisyon_dizayn_21],[tbl_adisyon_dizayn_22],[tbl_adisyon_dizayn_23],[tbl_adisyon_dizayn_24]" +
                   ",[tbl_adisyon_dizayn_25],[tbl_adisyon_dizayn_26],[tbl_adisyon_dizayn_27],[tbl_adisyon_dizayn_28]" +
                   ",[tbl_adisyon_dizayn_29],[tbl_adisyon_dizayn_30],[tbl_adisyon_dizayn_31],[tbl_adisyon_dizayn_32]" +
                   ",[tbl_adisyon_dizayn_33],[tbl_adisyon_dizayn_34],[tbl_adisyon_dizayn_35],[tbl_adisyon_dizayn_36]" +
                   ",[tbl_adisyon_dizayn_37],[tbl_adisyon_dizayn_38],[tbl_adisyon_dizayn_39],[tbl_adisyon_dizayn_40]" +
                   ",[tbl_adisyon_dizayn_41],[tbl_adisyon_dizayn_42],[tbl_adisyon_dizayn_43],[tbl_adisyon_dizayn_44]" +
                   ",[tbl_adisyon_dizayn_45],[tbl_adisyon_dizayn_46],[tbl_adisyon_dizayn_47],[tbl_adisyon_dizayn_48]" +
                   ",[tbl_adisyon_dizayn_49],[tbl_adisyon_dizayn_50],[tbl_adisyon_dizayn_51],[tbl_adisyon_dizayn_52]" +
                   ",[tbl_adisyon_dizayn_53],[tbl_adisyon_dizayn_54],[tbl_adisyon_dizayn_55],[tbl_adisyon_dizayn_56]" +
                   ",[tbl_adisyon_dizayn_57],[tbl_adisyon_dizayn_58],[tbl_adisyon_dizayn_59],[tbl_adisyon_dizayn_60]" +
                   ",[tbl_adisyon_dizayn_61],[tbl_adisyon_dizayn_62],[tbl_adisyon_dizayn_63],[tbl_adisyon_dizayn_64]" +
                   ",[tbl_adisyon_dizayn_65],[tbl_adisyon_dizayn_66],[tbl_adisyon_dizayn_67],[tbl_adisyon_dizayn_68]" +
                   ",[tbl_adisyon_dizayn_69],[tbl_adisyon_dizayn_70],[tbl_adisyon_dizayn_71],[tbl_adisyon_dizayn_72]" +
                   ",[tbl_adisyon_dizayn_73],[tbl_adisyon_dizayn_74],[tbl_adisyon_dizayn_75],[tbl_adisyon_dizayn_76]" +
                   ",[tbl_adisyon_dizayn_77],[tbl_adisyon_dizayn_78],[tbl_adisyon_dizayn_79],[tbl_adisyon_dizayn_80]" +
                   ",[tbl_adisyon_dizayn_81],[tbl_adisyon_dizayn_82],[tbl_adisyon_dizayn_83],[tbl_adisyon_dizayn_84]" +
                   ",[tbl_adisyon_dizayn_90],[tbl_adisyon_dizayn_91],[tbl_adisyon_dizayn_92],[tbl_adisyon_dizayn_93]," +
                   "[tbl_adisyon_dizayn_94],[tbl_adisyon_dizayn_95],[tbl_adisyon_dizayn_96],[tbl_adisyon_dizayn_97]," +
                   "[tbl_adisyon_dizayn_98],[tbl_adisyon_dizayn_99],[tbl_adisyon_dizayn_100],[tbl_adisyon_dizayn_101]," +
                   "[tbl_adisyon_dizayn_102],[tbl_adisyon_dizayn_103],[tbl_adisyon_dizayn_104]," +
                   "[tbl_adisyon_dizayn_105],[tbl_adisyon_dizayn_106],[tbl_adisyon_dizayn_107],[tbl_adisyon_dizayn_108]," +
                   "[tbl_adisyon_dizayn_109],[tbl_adisyon_dizayn_110],[tbl_adisyon_dizayn_111],[tbl_adisyon_dizayn_112]," +
                   "[tbl_adisyon_dizayn_85],[tbl_adisyon_dizayn_86],[tbl_adisyon_dizayn_87] " +
                   "FROM [tbl_adisyon_dizayn] where tbl_adisyon_varsayilan='1' and " +
                   "tbl_adisyon_dizayn_tip_id='2' and tbl_adisyon_dizayn_durum='1'";
                #endregion
                SqlDataReader mysqlrdrprint = sqlCom.ExecuteReader();
                if (mysqlrdrprint.Read())
                {
                    #region
                    string dizayn1 = mysqlrdrprint["tbl_adisyon_dizayn_1"].ToString();
                    string dizayn2 = mysqlrdrprint["tbl_adisyon_dizayn_2"].ToString();
                    string dizayn3 = mysqlrdrprint["tbl_adisyon_dizayn_3"].ToString();
                    string dizayn4 = mysqlrdrprint["tbl_adisyon_dizayn_4"].ToString();
                    string dizayn5 = mysqlrdrprint["tbl_adisyon_dizayn_5"].ToString();
                    string dizayn6 = mysqlrdrprint["tbl_adisyon_dizayn_6"].ToString();
                    string dizayn7 = mysqlrdrprint["tbl_adisyon_dizayn_7"].ToString();
                    string dizayn8 = mysqlrdrprint["tbl_adisyon_dizayn_8"].ToString();
                    string dizayn9 = mysqlrdrprint["tbl_adisyon_dizayn_9"].ToString();
                    string dizayn10 = mysqlrdrprint["tbl_adisyon_dizayn_10"].ToString();
                    string dizayn11 = mysqlrdrprint["tbl_adisyon_dizayn_11"].ToString();
                    string dizayn12 = mysqlrdrprint["tbl_adisyon_dizayn_12"].ToString();
                    string dizayn13 = mysqlrdrprint["tbl_adisyon_dizayn_13"].ToString();
                    string dizayn14 = mysqlrdrprint["tbl_adisyon_dizayn_14"].ToString();
                    string dizayn15 = mysqlrdrprint["tbl_adisyon_dizayn_15"].ToString();
                    string dizayn16 = mysqlrdrprint["tbl_adisyon_dizayn_16"].ToString();
                    string dizayn17 = mysqlrdrprint["tbl_adisyon_dizayn_17"].ToString();
                    string dizayn18 = mysqlrdrprint["tbl_adisyon_dizayn_18"].ToString();
                    string dizayn19 = mysqlrdrprint["tbl_adisyon_dizayn_19"].ToString();
                    string dizayn20 = mysqlrdrprint["tbl_adisyon_dizayn_20"].ToString();
                    string dizayn21 = mysqlrdrprint["tbl_adisyon_dizayn_21"].ToString();
                    string dizayn22 = mysqlrdrprint["tbl_adisyon_dizayn_22"].ToString();
                    string dizayn23 = mysqlrdrprint["tbl_adisyon_dizayn_23"].ToString();
                    string dizayn24 = mysqlrdrprint["tbl_adisyon_dizayn_24"].ToString();
                    string dizayn25 = mysqlrdrprint["tbl_adisyon_dizayn_25"].ToString();
                    string dizayn26 = mysqlrdrprint["tbl_adisyon_dizayn_26"].ToString();
                    string dizayn27 = mysqlrdrprint["tbl_adisyon_dizayn_27"].ToString();
                    string dizayn28 = mysqlrdrprint["tbl_adisyon_dizayn_28"].ToString();
                    string dizayn29 = mysqlrdrprint["tbl_adisyon_dizayn_29"].ToString();
                    string dizayn30 = mysqlrdrprint["tbl_adisyon_dizayn_30"].ToString();
                    string dizayn31 = mysqlrdrprint["tbl_adisyon_dizayn_31"].ToString();
                    string dizayn32 = mysqlrdrprint["tbl_adisyon_dizayn_32"].ToString();
                    string dizayn33 = mysqlrdrprint["tbl_adisyon_dizayn_33"].ToString();
                    string dizayn34 = mysqlrdrprint["tbl_adisyon_dizayn_34"].ToString();
                    string dizayn35 = mysqlrdrprint["tbl_adisyon_dizayn_35"].ToString();
                    string dizayn36 = mysqlrdrprint["tbl_adisyon_dizayn_36"].ToString();
                    string dizayn37 = mysqlrdrprint["tbl_adisyon_dizayn_37"].ToString();
                    string dizayn38 = mysqlrdrprint["tbl_adisyon_dizayn_38"].ToString();
                    string dizayn39 = mysqlrdrprint["tbl_adisyon_dizayn_39"].ToString();
                    string dizayn40 = mysqlrdrprint["tbl_adisyon_dizayn_40"].ToString();
                    string dizayn41 = mysqlrdrprint["tbl_adisyon_dizayn_41"].ToString();
                    string dizayn42 = mysqlrdrprint["tbl_adisyon_dizayn_42"].ToString();
                    string dizayn43 = mysqlrdrprint["tbl_adisyon_dizayn_43"].ToString();
                    string dizayn44 = mysqlrdrprint["tbl_adisyon_dizayn_44"].ToString();
                    string dizayn45 = mysqlrdrprint["tbl_adisyon_dizayn_45"].ToString();
                    string dizayn46 = mysqlrdrprint["tbl_adisyon_dizayn_46"].ToString();
                    string dizayn47 = mysqlrdrprint["tbl_adisyon_dizayn_47"].ToString();
                    string dizayn48 = mysqlrdrprint["tbl_adisyon_dizayn_48"].ToString();
                    string dizayn49 = mysqlrdrprint["tbl_adisyon_dizayn_49"].ToString();
                    string dizayn50 = mysqlrdrprint["tbl_adisyon_dizayn_50"].ToString();
                    string dizayn51 = mysqlrdrprint["tbl_adisyon_dizayn_51"].ToString();
                    string dizayn52 = mysqlrdrprint["tbl_adisyon_dizayn_52"].ToString();
                    string dizayn53 = mysqlrdrprint["tbl_adisyon_dizayn_53"].ToString();
                    string dizayn54 = mysqlrdrprint["tbl_adisyon_dizayn_54"].ToString();
                    string dizayn55 = mysqlrdrprint["tbl_adisyon_dizayn_55"].ToString();
                    string dizayn56 = mysqlrdrprint["tbl_adisyon_dizayn_56"].ToString();
                    string dizayn57 = mysqlrdrprint["tbl_adisyon_dizayn_57"].ToString();
                    string dizayn58 = mysqlrdrprint["tbl_adisyon_dizayn_58"].ToString();
                    string dizayn59 = mysqlrdrprint["tbl_adisyon_dizayn_59"].ToString();
                    string dizayn60 = mysqlrdrprint["tbl_adisyon_dizayn_60"].ToString();
                    string dizayn61 = mysqlrdrprint["tbl_adisyon_dizayn_61"].ToString();
                    string dizayn62 = mysqlrdrprint["tbl_adisyon_dizayn_62"].ToString();
                    string dizayn63 = mysqlrdrprint["tbl_adisyon_dizayn_63"].ToString();
                    string dizayn64 = mysqlrdrprint["tbl_adisyon_dizayn_64"].ToString();
                    string dizayn65 = mysqlrdrprint["tbl_adisyon_dizayn_65"].ToString();
                    string dizayn66 = mysqlrdrprint["tbl_adisyon_dizayn_66"].ToString();
                    string dizayn67 = mysqlrdrprint["tbl_adisyon_dizayn_67"].ToString();
                    string dizayn68 = mysqlrdrprint["tbl_adisyon_dizayn_68"].ToString();
                    string dizayn69 = mysqlrdrprint["tbl_adisyon_dizayn_69"].ToString();
                    string dizayn70 = mysqlrdrprint["tbl_adisyon_dizayn_70"].ToString();
                    string dizayn71 = mysqlrdrprint["tbl_adisyon_dizayn_71"].ToString();
                    string dizayn72 = mysqlrdrprint["tbl_adisyon_dizayn_72"].ToString();
                    string dizayn73 = mysqlrdrprint["tbl_adisyon_dizayn_73"].ToString();
                    string dizayn74 = mysqlrdrprint["tbl_adisyon_dizayn_74"].ToString();
                    string dizayn75 = mysqlrdrprint["tbl_adisyon_dizayn_75"].ToString();
                    string dizayn76 = mysqlrdrprint["tbl_adisyon_dizayn_76"].ToString();
                    string dizayn77 = mysqlrdrprint["tbl_adisyon_dizayn_77"].ToString();
                    string dizayn78 = mysqlrdrprint["tbl_adisyon_dizayn_78"].ToString();
                    string dizayn79 = mysqlrdrprint["tbl_adisyon_dizayn_79"].ToString();
                    string dizayn80 = mysqlrdrprint["tbl_adisyon_dizayn_80"].ToString();
                    string dizayn81 = mysqlrdrprint["tbl_adisyon_dizayn_81"].ToString();
                    string dizayn82 = mysqlrdrprint["tbl_adisyon_dizayn_82"].ToString();
                    string dizayn83 = mysqlrdrprint["tbl_adisyon_dizayn_83"].ToString();
                    string dizayn84 = mysqlrdrprint["tbl_adisyon_dizayn_84"].ToString();
                    string dizayn90 = mysqlrdrprint["tbl_adisyon_dizayn_90"].ToString();
                    string dizayn91 = mysqlrdrprint["tbl_adisyon_dizayn_91"].ToString();
                    string dizayn92 = mysqlrdrprint["tbl_adisyon_dizayn_92"].ToString();
                    string dizayn93 = mysqlrdrprint["tbl_adisyon_dizayn_93"].ToString();
                    string dizayn94 = mysqlrdrprint["tbl_adisyon_dizayn_94"].ToString();
                    string dizayn95 = mysqlrdrprint["tbl_adisyon_dizayn_95"].ToString();
                    string dizayn96 = mysqlrdrprint["tbl_adisyon_dizayn_96"].ToString();
                    string dizayn97 = mysqlrdrprint["tbl_adisyon_dizayn_97"].ToString();
                    string dizayn98 = mysqlrdrprint["tbl_adisyon_dizayn_98"].ToString();
                    string dizayn99 = mysqlrdrprint["tbl_adisyon_dizayn_99"].ToString();
                    string dizayn100 = mysqlrdrprint["tbl_adisyon_dizayn_100"].ToString();
                    string dizayn101 = mysqlrdrprint["tbl_adisyon_dizayn_101"].ToString();
                    string dizayn102 = mysqlrdrprint["tbl_adisyon_dizayn_102"].ToString();
                    string dizayn103 = mysqlrdrprint["tbl_adisyon_dizayn_103"].ToString();
                    string dizayn104 = mysqlrdrprint["tbl_adisyon_dizayn_104"].ToString();
                    string dizayn105 = mysqlrdrprint["tbl_adisyon_dizayn_105"].ToString();
                    string dizayn106 = mysqlrdrprint["tbl_adisyon_dizayn_106"].ToString();
                    string dizayn107 = mysqlrdrprint["tbl_adisyon_dizayn_107"].ToString();
                    string dizayn108 = mysqlrdrprint["tbl_adisyon_dizayn_108"].ToString();
                    string dizayn109 = mysqlrdrprint["tbl_adisyon_dizayn_109"].ToString();
                    string dizayn110 = mysqlrdrprint["tbl_adisyon_dizayn_110"].ToString();
                    string dizayn111 = mysqlrdrprint["tbl_adisyon_dizayn_111"].ToString();
                    string dizayn112 = mysqlrdrprint["tbl_adisyon_dizayn_112"].ToString();
                    #endregion
                    StringFormat drawFormat = new StringFormat();
                    drawFormat.FormatFlags = StringFormatFlags.DisplayFormatControl;
                    #region adisyon bastýrýrlýyor
                    if (mysqlrdrprint["tbl_adisyon_dizayn_102"].ToString() == "")
                    {
                        dizayn102 = "1";
                    }
                    if (mysqlrdrprint["tbl_adisyon_dizayn_103"].ToString() == "")
                    {
                        dizayn103 = "1";
                    }
                    if (mysqlrdrprint["tbl_adisyon_dizayn_104"].ToString() == "")
                    {
                        dizayn104 = "1";
                    }
                    Font font = new Font("arial", Convert.ToInt32(dizayn102));//Times New Roman-Arial
                    Brush siyah;
                    siyah = Brushes.Black;
                    sqlCon.Close();
                    sqlCon.Open();
                    SqlCommand mycmd3 = new SqlCommand("SELECT sum(odeme_tutar)as tutar FROM odeme_tbl where odeme_adisyon_no=@1 group by odeme_adisyon_no", sqlCon);
                    mycmd3.Parameters.Clear();
                    mycmd3.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;

                    SqlDataReader mydr3 = mycmd3.ExecuteReader();
                    if (mydr3.Read())
                    {

                        podenmis = mydr3["tutar"].ToString();

                    }
                    else
                    {
                        podenmis = "0";
                    }

                    sqlCon.Close();
                    sqlCon.Open();
                    SqlCommand mycmd33 = new SqlCommand("select sum(sip_temp_tutar) as toptoplam from sip_temp_tbl " +
                "where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0' and sip_temp_bolunen_adisyon='"+bolunen+"'" +
                "group by sip_temp_adisyon_no", sqlCon);
                    mycmd33.Parameters.Clear();
                    mycmd33.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataAdapter myadpt33 = new SqlDataAdapter(mycmd33);
                    DataSet ds33 = new DataSet();
                    myadpt33.Fill(ds33);
                    DataRowCollection drc33 = ds33.Tables[0].Rows;
                    int sayi33 = drc33.Count;
                    if (sayi33 > 0)
                    {

                        foreach (DataRow dr33 in drc33)
                        {


                            ptoplam = Convert.ToDecimal(dr33["toptoplam"]).ToString("#,##0.00");
                            //pindirim = dr33["sip_detay_indirim_tutar"].ToString();
                            label1.Text = ptoplam;
                            //label1.Text = pindirim;
                        }
                    }
                    SqlCommand mycmd1 = new SqlCommand("select kullanici_ad,sip_detay_tutar,masa_ad,sip_detay_alt_adisyon," +
                "sip_detay_adisyon_no,sip_detay_indirim_tutar,sip_detay_kuver_adet,sip_detay_acilis_tarih " +
                "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
                "inner join masa_tbl on masa_id=sip_detay_masa_id inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no " +
                "where sip_detay_adisyon_no=@1", sqlCon);
                    mycmd1.Parameters.Clear();
                    mycmd1.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataAdapter myadpt1 = new SqlDataAdapter(mycmd1);
                    DataSet ds1 = new DataSet();
                    myadpt1.Fill(ds1);
                    DataRowCollection drc1 = ds1.Tables[0].Rows;
                    int sayi1 = drc1.Count;
                    if (sayi1 > 0)
                    {

                        foreach (DataRow dr1 in drc1)
                        {

                            adkul = dr1["kullanici_ad"].ToString().Replace("ü", "u");
                            adkul = dr1["kullanici_ad"].ToString().Replace("Ü", "U");
                            adkul = adkul.Replace("ö", "o");
                            adkul = adkul.Replace("Ö", "O");
                            adkul = adkul.Replace("Ý", "I");
                            adkul = adkul.Replace("ý", "i");
                            adkul = adkul.Replace("Ð", "G");
                            adkul = adkul.Replace("ð", "g");
                            adkul = adkul.Replace("Þ", "S");
                            adkul = adkul.Replace("þ", "s");
                            adkul = adkul.Replace("Ç", "C");
                            adkul = adkul.Replace("ç", "c");

                            pkuver = dr1["sip_detay_kuver_adet"].ToString();
                            pgarson = adkul;
                            pmasa = dr1["masa_ad"].ToString();
                            // ptoplam = dr1["sip_detay_tutar"].ToString();
                            pindirim = Convert.ToDecimal(dr1["sip_detay_indirim_tutar"]).ToString("#,##0.00");
                            //label1.Text = ptoplam;
                            //label1.Text = pindirim;
                        }
                    }

                    int y = 0;
                    x2 = "55";
                    y2 = "90";
                    y1 = "210";
                    e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                    if (dizayn90 == "0")
                    {
                        e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo+" - "+bolunen, font, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, fontBold, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
                    }
                    e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), font, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn23) - 5);
                    if (dizayn91 == "0")
                    {
                        e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn11 + " " + pgarson, fontBold, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
                    }
                    /////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
                    if (dizayn92 == "0")
                    {
                        e.Graphics.DrawString(dizayn6 + " " + pmasa, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn6 + " " + pmasa, fontBold, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
                    }
                    if (dizayn93 == "0")
                    {
                        e.Graphics.DrawString(dizayn16 + " " + pkuver, font, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn16 + " " + pkuver, fontBold, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
                    }
                    if (dizayn94 == "0")
                    {
                        e.Graphics.DrawString(dizayn21, font, siyah, Convert.ToInt32(dizayn22), Convert.ToInt32(dizayn23));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn21 + " ", fontBold, siyah, Convert.ToInt32(dizayn22), Convert.ToInt32(dizayn23));
                    }
                    if (dizayn95 == "0")
                    {
                        e.Graphics.DrawString(dizayn26, font, siyah, Convert.ToInt32(dizayn27), Convert.ToInt32(dizayn28));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn26 + " ", fontBold, siyah, Convert.ToInt32(dizayn27), Convert.ToInt32(dizayn28));
                    }
                    if (dizayn96 == "0")
                    {
                        e.Graphics.DrawString(dizayn31, font, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn31 + " ", fontBold, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
                    }
                    e.Graphics.DrawString("-----------------------------------------------------------------", font, siyah, 1, Convert.ToInt32(dizayn23) + 2, drawFormat);

                    Font font2 = new Font("arial", Convert.ToInt32(dizayn103));
                    #region karýsýk olmadan bas
                    sqlCon.Close();
                    sqlCon.Open();
                    //SqlCommand mycmd = new SqlCommand("select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
                    //    "sum(sip_temp_miktar)as toplam,sum(sip_temp_tutar)as tutartoplam from sip_temp_tbl " +
                    //    "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 " +
                    //    "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
                    //    "sip_temp_alt_id,sip_temp_miktar order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar", sqlCon);
                    SqlCommand mycmd = new SqlCommand("select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar, count(sip_temp_stk_krt_id)as toplam,sum(sip_temp_tutar) as tutartoplam,sip_temp_porsiyon_miktar as adet,MAX(sip_temp_id) as sip_temp_id,sip_temp_porsiyon from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' and sip_temp_bolunen_adisyon='" +bolunen+ "' group by sip_temp_id,sip_temp_stk_krt_id,sip_temp_alt_id,stk_krt_ad,sip_temp_miktar,sip_temp_porsiyon,sip_temp_porsiyon_miktar", sqlCon);
                    //select sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
                    //"count(sip_temp_stk_krt_id)as toplam,sum(sip_temp_tutar)as tutartoplam, "+
                    //"max (sip_temp_id) sip_temp_id" +
                    //" from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id "+
                    //"where sip_temp_adisyon_no=@1 and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' "+
                    //"group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar
                    mycmd.Parameters.Clear();
                    mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                    DataSet ds = new DataSet();
                    myadpt.Fill(ds);
                    DataRowCollection drc = ds.Tables[0].Rows;
                    int sayi = drc.Count;
                    if (sayi > 0)
                    {
                        y = Convert.ToInt32(dizayn63);
                        foreach (DataRow dr in drc)
                        {

                            #region tüm ürünler bastýrýlýyo
                            string ad = dr["stk_krt_ad"].ToString().Replace("ü", "u");
                            ad = dr["stk_krt_ad"].ToString().Replace("Ü", "U");
                            ad = ad.Replace("ö", "o");
                            ad = ad.Replace("Ö", "O");
                            ad = ad.Replace("Ý", "I");
                            ad = ad.Replace("ý", "i");
                            ad = ad.Replace("Ð", "G");
                            ad = ad.Replace("ð", "g");
                            ad = ad.Replace("Þ", "S");
                            ad = ad.Replace("þ", "s");
                            ad = ad.Replace("Ç", "C");
                            ad = ad.Replace("ç", "c");
                            string kontid = dr["sip_temp_stk_krt_id"].ToString();
                            if (kontid == "1")
                            {

                            }
                            else
                            {
                                if (ad.Length > 25)
                                {
                                    ad = ad.Substring(0, 25);
                                }
                                else
                                {
                                    ad = ad;
                                }


                                //tooo = Math.Round(Convert.ToDecimal(dr["Tutar"].ToString()), 2);
                                //MessageBox.Show(Convert.ToString(Convert.ToDecimal(dr["Tutar"].ToString()).ToString("#,##0.00")));


                                string tip = "";
                                //if (Convert.ToInt32(dr["toplam"]) <= 0)
                                //{
                                //    tip = ".";
                                //}
                                //else
                                //{
                                tip = dr["toplam"].ToString();
                                //}
                                //if(dr["sip_temp_miktar"].ToString()=="1.00000")
                                //tip="1";
                                //else if(dr["sip_temp_miktar"].ToString()=="0.50000")
                                //tip="0,5";
                                //else if(dr["sip_temp_miktar"].ToString()=="1.50000")
                                //tip="1,5";
                                //else if(dr["sip_temp_miktar"].ToString()=="200000")
                                //tip="2";	
                                //else
                                //tip=".";
                                porsiyonmu = dr["sip_temp_porsiyon"].ToString();
                                if (porsiyonmu == "1")
                                {
                                    pors = "prs";
                                }
                                else
                                {
                                    pors = "";
                                }
                                e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                                e.Graphics.DrawString(ad, font2, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
                                //////if (tip == ".")
                                //////{
                                //////    e.Graphics.DrawString(dr["toplam"].ToString(), font2, siyah, Convert.ToInt32(dizayn64), y, drawFormat);
                                //////}
                                //////else
                                //////{
                                string adet = dr["adet"].ToString();
                                adet = Convert.ToString(Convert.ToDecimal(adet).ToString("#,##0.##"));
                                string toplam = dr["tutartoplam"].ToString();
                                toplam = Convert.ToString(Convert.ToDecimal(toplam).ToString("#,##0.00#"));
                                string mikt = dr["sip_temp_miktar"].ToString();
                                string miktar = Convert.ToString(Convert.ToDecimal(mikt).ToString("#,##0.00#"));
                                //string miktar = dr["toplam"].ToString();

                                //if (miktar == "0.5")
                                //{
                                //    yazili = "-Yarým";
                                //}
                                //if (miktar == "1")
                                //{
                                //    yazili = "-Bir";
                                //}
                                //if (miktar == "1.5")
                                //{
                                //    yazili = "-Bir Buçuk";
                                //}
                                //if (miktar == "2")
                                //{
                                //    yazili = "-Duble";
                                //}
                                miktar = Convert.ToString(Convert.ToDecimal(miktar).ToString("#,##0.##"));
                                e.Graphics.DrawString(miktar + "      " + adet + pors, font2, siyah, Convert.ToInt32(dizayn64), y);
                                e.Graphics.DrawString(toplam, font2, siyah, Convert.ToInt32(dizayn66), y);
                                ////////}
                                #region ekstra ozellik ekleye bakýlýyor
                                sqlCon.Close();
                                sqlCon.Open();
                                SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                    "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", sqlCon);
                                mycmd7.Parameters.Clear();
                                mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                                mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
                                DataSet ds7 = new DataSet();
                                myadpt7.Fill(ds7);
                                DataRowCollection drc7 = ds7.Tables[0].Rows;
                                int sayi7 = drc7.Count;
                                if (sayi7 > 0)
                                {

                                    foreach (DataRow dr7 in drc7)
                                    {
                                        string ozelad1;
                                        if (dr7["ekstra_ad"].ToString().Length > 20)
                                            ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
                                        else
                                            ozelad1 = dr7["ekstra_ad"].ToString();
                                        e.Graphics.DrawString(ozelad1, font2, siyah, 20, y + 5);
                                        y = y + 5;

                                    }
                                }
                                y = y + Convert.ToInt32(dizayn68);
                                sqlCon.Close();
                                sqlCon.Open();
                                //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                SqlCommand mycmd22 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
                                    "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
                                    "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
                                    "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
                                    "and ekstra_mlzm_ekle_sip_temp_id=@2", sqlCon);
                                mycmd22.Parameters.Clear();
                                mycmd22.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                                mycmd22.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                mycmd22.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                SqlDataAdapter myadpt22 = new SqlDataAdapter(mycmd22);
                                DataSet ds22 = new DataSet();
                                myadpt22.Fill(ds22);
                                DataRowCollection drc22 = ds22.Tables[0].Rows;
                                int sayi22 = drc22.Count;
                                if (sayi22 > 0)
                                {
                                    #region urun ozellik kayýt ediliyo
                                    foreach (DataRow dr22 in drc22)
                                    {

                                        ad = dr22["malzemeAd"].ToString().Replace("ü", "u");
                                        ad = dr22["malzemeAd"].ToString().Replace("Ü", "U");
                                        ad = ad.Replace("ö", "o");
                                        ad = ad.Replace("Ö", "O");
                                        ad = ad.Replace("Ý", "I");
                                        ad = ad.Replace("ý", "i");
                                        ad = ad.Replace("Ð", "G");
                                        ad = ad.Replace("ð", "g");
                                        ad = ad.Replace("Þ", "S");
                                        ad = ad.Replace("þ", "s");
                                        ad = ad.Replace("Ç", "C");
                                        ad = ad.Replace("ç", "c");
                                        string miktar2 = Convert.ToString(Convert.ToDecimal(dr22["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
                                        string tutar = Convert.ToString(Convert.ToDecimal(dr22["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
                                        if (ad.Length > 25)
                                            ad = ad.Substring(0, 25);
                                        else
                                            ad = ad;
                                        e.Graphics.DrawString(ad + " " + miktar2 + "X" + tutar, font2, siyah, Convert.ToInt32(dizayn62) + 5, y);
                                        y = y + Convert.ToInt32(dizayn68);


                                    }
                                    #endregion
                                }
                                sqlCon.Close();
                                sqlCon.Open();
                                SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                mycmd2.Parameters.Clear();
                                mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();

                                SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
                                DataSet ds2 = new DataSet();
                                myadpt2.Fill(ds2);
                                DataRowCollection drc2 = ds2.Tables[0].Rows;
                                int sayi2 = drc2.Count;
                                if (sayi2 > 0)
                                {
                                    #region urun ozellik kayýt ediliyo
                                    foreach (DataRow dr2 in drc2)
                                    {

                                        ad = dr2["stk_krt_ad"].ToString().Replace("ü", "u");
                                        ad = dr2["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        ad = ad.Replace("ö", "o");
                                        ad = ad.Replace("Ö", "O");
                                        ad = ad.Replace("Ý", "I");
                                        ad = ad.Replace("ý", "i");
                                        ad = ad.Replace("Ð", "G");
                                        ad = ad.Replace("ð", "g");
                                        ad = ad.Replace("Þ", "S");
                                        ad = ad.Replace("þ", "s");
                                        ad = ad.Replace("Ç", "C");
                                        ad = ad.Replace("ç", "c");
                                        if (ad.Length > 25)
                                            ad = ad.Substring(0, 25);
                                        else
                                            ad = ad;
                                        e.Graphics.DrawString(ad, font2, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
                                        y = y + Convert.ToInt32(dizayn68);


                                    }
                                    #endregion
                                }

                                #endregion
                                #region ekstra ozellik ekleye bakýlýyor
                                //sqlCon.Close();
                                //sqlCon.Open();
                                //SqlCommand mycmd71 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                //    "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2", sqlCon);
                                //mycmd71.Parameters.Clear();
                                //mycmd71.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                                //mycmd71.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                //SqlDataAdapter myadpt71 = new SqlDataAdapter(mycmd7);
                                //DataSet ds71 = new DataSet();
                                //myadpt71.Fill(ds71);
                                //DataRowCollection drc71 = ds71.Tables[0].Rows;
                                //int sayi71 = drc71.Count;
                                //if (sayi71 > 0)
                                //{

                                //    foreach (DataRow dr71 in drc71)
                                //    {
                                //        string ozelad1;
                                //        if (dr71["ekstra_ad"].ToString().Length > 20)
                                //            ozelad1 = dr71["ekstra_ad"].ToString().Substring(0, 20);
                                //        else
                                //            ozelad1 = dr71["ekstra_ad"].ToString();
                                //        e.Graphics.DrawString(ozelad1, font2, siyah, 20, y + 5);
                                //        y = y + 5;

                                //    }
                                //}
                                #endregion
                                y = y + Convert.ToInt32(dizayn68);

                            #endregion

                            }
                        }
                    #endregion
                        #region karýsýk bas
                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
                        " where sip_temp_adisyon_no=@1  and sip_temp_stk_krt_id='1' and sip_temp_bolunen_adisyon='"+bolunen+"' group by sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar", sqlCon);
                        mycmd11.Parameters.Clear();
                        mycmd11.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataAdapter myadpt11 = new SqlDataAdapter(mycmd11);
                        DataSet ds11 = new DataSet();
                        myadpt11.Fill(ds11);
                        DataRowCollection drc11 = ds11.Tables[0].Rows;
                        int sayi11 = drc11.Count;
                        if (sayi11 > 0)
                        {
                            if (y <= Convert.ToInt32(dizayn63))
                                y = Convert.ToInt32(dizayn63);
                            foreach (DataRow dr11 in drc11)
                            {
                                #region tüm ürünler bastýrýlýyo
                                string ad11;
                                ad11 = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
                                ad11 = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
                                ad11 = ad11.Replace("ö", "o");
                                ad11 = ad11.Replace("Ö", "O");
                                ad11 = ad11.Replace("Ý", "I");
                                ad11 = ad11.Replace("ý", "i");
                                ad11 = ad11.Replace("Ð", "G");
                                ad11 = ad11.Replace("ð", "g");
                                ad11 = ad11.Replace("Þ", "S");
                                ad11 = ad11.Replace("þ", "s");
                                ad11 = ad11.Replace("Ç", "C");
                                ad11 = ad11.Replace("ç", "c");
                                if (ad11.Length > 15)
                                    ad11 = ad11.Substring(0, 15);
                                else
                                    ad11 = ad11;

                                e.Graphics.DrawString(ad11, font2, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
                                // buradan iti baren adisyonda krýþýðýn alt kýsmý basýlýyor
                                sqlCon.Close();
                                sqlCon.Open();
                                sqlCom.CommandText = "select * from stk_krt_tbl inner join sip_temp_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_alt_id=@1";
                                sqlCom.Parameters.Clear();
                                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["stk_krt_id"].ToString();
                                SqlDataAdapter myadptkar = new SqlDataAdapter(sqlCom);
                                DataSet dskar = new DataSet();
                                myadptkar.Fill(dskar);
                                DataRowCollection drckar = dskar.Tables[0].Rows;
                                int sayikar = drckar.Count;
                                if (sayikar > 0)
                                {

                                    foreach (DataRow drkar in drckar)
                                    {
                                        string adkar;
                                        adkar = drkar["stk_krt_ad"].ToString().Replace("ü", "u");
                                        adkar = drkar["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        adkar = adkar.Replace("ö", "o");
                                        adkar = adkar.Replace("Ö", "O");
                                        adkar = adkar.Replace("Ý", "I");
                                        adkar = adkar.Replace("ý", "i");
                                        adkar = adkar.Replace("Ð", "G");
                                        adkar = adkar.Replace("ð", "g");
                                        adkar = adkar.Replace("Þ", "S");
                                        adkar = adkar.Replace("þ", "s");
                                        adkar = adkar.Replace("Ç", "C");
                                        adkar = adkar.Replace("ç", "c");
                                        if (adkar.Length > 25)
                                            adkar = adkar.Substring(0, 25);
                                        else
                                            adkar = adkar;

                                        e.Graphics.DrawString(adkar, font2, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
                                        e.Graphics.DrawString(string.Format(" {0}    {1,5:#,###.00;-#,###.00}", "", Convert.ToDecimal(drkar["sip_temp_tutar"].ToString()).ToString("#,##0.00")), font2, siyah, Convert.ToInt32(dizayn66), y, drawFormat);
                                        y = y + Convert.ToInt32(dizayn68);
                                        #region ekstra ozellik ekleye bakýlýyor
                                        //////////////sqlCon.Close();
                                        //////////////sqlCon.Open();
                                        //////////////SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                        //////////////    "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", sqlCon);
                                        //////////////mycmd7.Parameters.Clear();
                                        //////////////mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        //////////////mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                        //////////////mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                                        //////////////SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
                                        //////////////DataSet ds7 = new DataSet();
                                        //////////////myadpt7.Fill(ds7);
                                        //////////////DataRowCollection drc7 = ds7.Tables[0].Rows;
                                        //////////////int sayi7 = drc7.Count;
                                        //////////////if (sayi7 > 0)
                                        //////////////{

                                        //////////////    foreach (DataRow dr7 in drc7)
                                        //////////////    {
                                        //////////////        string ozelad1;
                                        //////////////        if (dr7["ekstra_ad"].ToString().Length > 20)
                                        //////////////            ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
                                        //////////////        else
                                        //////////////            ozelad1 = dr7["ekstra_ad"].ToString();
                                        //////////////        e.Graphics.DrawString(ozelad1, font2, siyah, 20, y + 5);
                                        //////////////        y = y + 5;

                                        //////////////    }
                                        //////////////}
                                        //////////////y = y + Convert.ToInt32(dizayn68);

                                        //////////////sqlCon.Close();
                                        //////////////sqlCon.Open();
                                        //////////////SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        //////////////mycmd2.Parameters.Clear();
                                        //////////////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

                                        //////////////SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
                                        //////////////DataSet ds2 = new DataSet();
                                        //////////////myadpt2.Fill(ds2);
                                        //////////////DataRowCollection drc2 = ds2.Tables[0].Rows;
                                        //////////////int sayi2 = drc2.Count;
                                        //////////////if (sayi2 > 0)
                                        //////////////{
                                        //////////////    #region urun ozellik kayýt ediliyo
                                        //////////////    foreach (DataRow dr2 in drc2)
                                        //////////////    {
                                        //////////////        string ad = "";
                                        //////////////        ad = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
                                        //////////////        ad = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        //////////////        ad = ad.Replace("ö", "o");
                                        //////////////        ad = ad.Replace("Ö", "O");
                                        //////////////        ad = ad.Replace("Ý", "I");
                                        //////////////        ad = ad.Replace("ý", "i");
                                        //////////////        ad = ad.Replace("Ð", "G");
                                        //////////////        ad = ad.Replace("ð", "g");
                                        //////////////        ad = ad.Replace("Þ", "S");
                                        //////////////        ad = ad.Replace("þ", "s");
                                        //////////////        ad = ad.Replace("Ç", "C");
                                        //////////////        ad = ad.Replace("ç", "c");
                                        //////////////        if (ad.Length > 25)
                                        //////////////            ad = ad.Substring(0, 25);
                                        //////////////        else
                                        //////////////            ad = ad;
                                        //////////////        e.Graphics.DrawString(ad, font2, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
                                        //////////////        y = y + Convert.ToInt32(dizayn68);


                                        //////////////    }
                                        //////////////    #endregion
                                        //////////////}

                                        #endregion
                                    }
                                }




                                sqlCon.Close();
                                sqlCon.Open();
                                SqlCommand mycmd12 = new SqlCommand("select * from sip_temp_alt_tbl inner join stk_krt_tbl on sip_temp_alt_stk_krt_id=stk_krt_id  where sip_temp_alt_ust_id=@1", sqlCon);
                                mycmd12.Parameters.Clear();
                                mycmd12.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                                //string s = dr11["sip_temp_stk_krt_id"].ToString();
                                //s = s;
                                SqlDataAdapter myadpt12 = new SqlDataAdapter(mycmd12);
                                DataSet ds12 = new DataSet();
                                myadpt12.Fill(ds12);
                                DataRowCollection drc12 = ds12.Tables[0].Rows;
                                int sayi12 = drc12.Count;
                                if (sayi12 > 0)
                                {
                                    #region urun ozellik kayýt ediliyo
                                    foreach (DataRow dr12 in drc12)
                                    {

                                        ad11 = dr12["stk_krt_ad"].ToString().Replace("ü", "u");
                                        ad11 = dr12["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        ad11 = ad11.Replace("ö", "o");
                                        ad11 = ad11.Replace("Ö", "O");
                                        ad11 = ad11.Replace("Ý", "I");
                                        ad11 = ad11.Replace("ý", "i");
                                        ad11 = ad11.Replace("Ð", "G");
                                        ad11 = ad11.Replace("ð", "g");
                                        ad11 = ad11.Replace("Þ", "S");
                                        ad11 = ad11.Replace("þ", "s");
                                        ad11 = ad11.Replace("Ç", "C");
                                        ad11 = ad11.Replace("ç", "c");
                                        if (ad11.Length > 25)
                                            ad11 = ad11.Substring(0, 25);
                                        else
                                            ad11 = ad11;
                                        e.Graphics.DrawString(ad11, font2, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
                                        string karmiktar = dr12["sip_temp_alt_miktar"].ToString();
                                        karmiktar = Convert.ToString(Convert.ToDecimal(karmiktar).ToString("#,##0.##"));
                                        string kartutar = dr12["sip_temp_alt_tutar"].ToString();
                                        kartutar = Convert.ToString(Convert.ToDecimal(kartutar).ToString("#,##0.00#"));
                                        //if (karmiktar == "0.5")
                                        //{
                                        //    karyazili = "- Yarým";
                                        //}
                                        //if (karmiktar == "1")
                                        //{
                                        //    karyazili = "- Bir";
                                        //}
                                        //if (karmiktar == "1.5")
                                        //{
                                        //    karyazili = "- Bir Buçuk";
                                        //}
                                        //if (karmiktar == "2")
                                        //{
                                        //    karyazili = "- Duble";
                                        //}
                                        //else
                                        //{
                                        //    karyazili = "";
                                        //}
                                        e.Graphics.DrawString(karmiktar + "X1", font2, siyah, Convert.ToInt32(dizayn64) - 10, y + 5);
                                        e.Graphics.DrawString(kartutar, font2, siyah, Convert.ToInt32(dizayn66), y + 5);

                                        y = y + Convert.ToInt32(dizayn68);

                                    }
                                    #endregion
                                }

                                #endregion

                            }
                        }
                        #endregion
                        e.Graphics.PageUnit = GraphicsUnit.Millimeter;

                        font = new Font("Times New Roman", Convert.ToInt32(dizayn104));
                        e.Graphics.DrawString("--------------------------------------------------------------------------", font, siyah, Convert.ToInt32(dizayn43) - 6, y + 2, drawFormat);
                        int q = Convert.ToInt32(dizayn106);
                        //y = y + q;
                        y = y;
                        if (dizayn98 == "0")
                        {
                            e.Graphics.DrawString(dizayn42, font, siyah, Convert.ToInt32(dizayn43), y + Convert.ToInt32(dizayn44), drawFormat);
                            if (ptoplam != "")
                                ptoplam = Convert.ToString(Convert.ToDecimal(ptoplam).ToString("#,##0.00"));
                            e.Graphics.DrawString(ptoplam, font, siyah, Convert.ToInt32(dizayn45), y + Convert.ToInt32(dizayn46), drawFormat);
                        }
                        else
                        {
                            Font fontBold = new Font("arial", Convert.ToInt32(dizayn104), FontStyle.Bold);
                            e.Graphics.DrawString(dizayn42 + " ", fontBold, siyah, Convert.ToInt32(dizayn43), y + Convert.ToInt32(dizayn44), drawFormat);
                            e.Graphics.DrawString(ptoplam, fontBold, siyah, Convert.ToInt32(dizayn45), y + Convert.ToInt32(dizayn46), drawFormat);
                        }
                        if (pindirim != "0")
                        {
                            y = y; //+ Convert.ToInt32(dizayn68);
                            if (dizayn99 == "0")
                            {
                                e.Graphics.DrawString(dizayn47, font, siyah, Convert.ToInt32(dizayn48), y + Convert.ToInt32(dizayn49), drawFormat);
                                if (pindirim != "")
                                    pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
                                e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                            }
                            else
                            {
                                Font fontBold = new Font("arial", Convert.ToInt32(dizayn104), FontStyle.Bold);
                                e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y + Convert.ToInt32(dizayn49), drawFormat);
                                e.Graphics.DrawString(pindirim, fontBold, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                            }
                        }
                        if (podenmis != "0")
                        {
                            y = y + Convert.ToInt32(dizayn68);
                            if (dizayn100 == "0")
                            {
                                e.Graphics.DrawString(dizayn52, font, siyah, Convert.ToInt32(dizayn53), y + Convert.ToInt32(dizayn54) - 2, drawFormat);
                                if (podenmis != "")
                                {
                                    podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
                                    e.Graphics.DrawString(podenmis, font, siyah, Convert.ToInt32(dizayn55), y + Convert.ToInt32(dizayn56) - 2, drawFormat);
                                }
                            }
                            else
                            {
                                podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
                                Font fontBold = new Font("arial", Convert.ToInt32(dizayn104), FontStyle.Bold);
                                e.Graphics.DrawString(dizayn52 + " ", fontBold, siyah, Convert.ToInt32(dizayn53), y + Convert.ToInt32(dizayn54) - 2, drawFormat);
                                e.Graphics.DrawString(podenmis, fontBold, siyah, Convert.ToInt32(dizayn55), y + Convert.ToInt32(dizayn56) - 2, drawFormat);
                            }
                        }
                        string podenecek;
                        podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim)));
                        y = y;//+ Convert.ToInt32(dizayn68);
                        if (dizayn101 == "0")
                        {
                            e.Graphics.DrawString(dizayn57, font, siyah, Convert.ToInt32(dizayn58), y + Convert.ToInt32(dizayn59), drawFormat);
                            if (podenecek != "")
                                podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
                            e.Graphics.DrawString(podenecek, font, siyah, Convert.ToInt32(dizayn60), y + Convert.ToInt32(dizayn61), drawFormat);
                        }
                        else
                        {
                            podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
                            Font fontBold = new Font("arial", Convert.ToInt32(dizayn104), FontStyle.Bold);
                            e.Graphics.DrawString(dizayn57 + " ", fontBold, siyah, Convert.ToInt32(dizayn58), y + Convert.ToInt32(dizayn59), drawFormat);
                            e.Graphics.DrawString(podenecek, fontBold, siyah, Convert.ToInt32(dizayn60), y + Convert.ToInt32(dizayn61), drawFormat);
                        }
                        //if (podenecek != "")
                        //    podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
                        //e.Graphics.DrawString(podenecek, font, siyah, Convert.ToInt32(dizayn60), y, drawFormat);
                        e.Graphics.DrawString("ODENECEK_TUTAR($)", font, siyah, Convert.ToInt32(dizayn105), y + Convert.ToInt32(dizayn106), drawFormat);
                        e.Graphics.DrawString("ODENECEK_TUTAR(€)", font, siyah, Convert.ToInt32(dizayn109), y + Convert.ToInt32(dizayn110), drawFormat);
                        lblDolar.Text = Convert.ToString(Convert.ToDouble(podenecek) / dolardeger);
                        lblEuro.Text = Convert.ToString(Convert.ToDouble(podenecek) / eurodeger);
                        if (lblDolar.Text == "Infinity" || lblDolar.Text == "NaN"||lblDolar.Text == "-Infinity")
                        {
                            lblDolar.Text = "0";
                        }
                        if (lblDolar.Text != "0")
                        {
                            e.Graphics.DrawString(Convert.ToDecimal(lblDolar.Text).ToString("#,##0.00"), font, siyah, Convert.ToInt32(dizayn107), y + Convert.ToInt32(dizayn108), drawFormat);//Convert.ToInt32(dizayn60)
                        }
                        lblEuro.Text = Convert.ToString(Convert.ToDouble(podenecek) / eurodeger);
                        if (lblEuro.Text == "Infinity" || lblEuro.Text == "NaN" || lblEuro.Text == "-Infinity")
                        {
                            lblEuro.Text = "0";
                        }
                        if (lblEuro.Text != "0")
                        {
                            e.Graphics.DrawString(Convert.ToDecimal(lblEuro.Text).ToString("#,##0.00"), font, siyah, Convert.ToInt32(dizayn111), y + Convert.ToInt32(dizayn112), drawFormat); //Convert.ToInt32(dizayn60)
                        }


                        y = y + 10;

                        y = y + Convert.ToInt32(dizayn68);
                        if (dizayn96 == "0")
                        {
                            e.Graphics.DrawString(dizayn39, font, siyah, Convert.ToInt32(dizayn40), y + Convert.ToInt32(dizayn41), drawFormat);
                        }
                        else
                        {
                            Font fontBold = new Font("arial", Convert.ToInt32(dizayn104), FontStyle.Bold);
                            e.Graphics.DrawString(dizayn39 + " ", fontBold, siyah, Convert.ToInt32(dizayn40), y + Convert.ToInt32(dizayn41), drawFormat);
                        }
                        y = y + Convert.ToInt32(dizayn68);
                        if (dizayn97 == "0")
                        {
                            e.Graphics.DrawString(dizayn36, font, siyah, Convert.ToInt32(dizayn37), y + Convert.ToInt32(dizayn38), drawFormat);
                        }
                        else
                        {
                            Font fontBold = new Font("arial", Convert.ToInt32(dizayn104), FontStyle.Bold);
                            e.Graphics.DrawString(dizayn36 + " ", fontBold, siyah, Convert.ToInt32(dizayn37), y + Convert.ToInt32(dizayn38), drawFormat);
                        }
                    #endregion

                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmd27 = new SqlCommand();
                        mycmd27.Connection = sqlCon;
                        mycmd27.CommandText="update sip_detay_tbl set sip_detay_alt_adisyon='1' " +
                        "where sip_detay_adisyon_no=@1";
                        mycmd27.Parameters.Clear();
                        mycmd27.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        mycmd27.ExecuteNonQuery();
                        sqlCon.Close();
                        //frmAnaForm frm = new frmAnaForm();
                        //frmAnaForm.lblTab.Text = lblAnaTab.Text.ToString();
                        ////frmAnaForm.kontrollabel = lblAnaTab.Text.ToString();
                        ////frmAnaForm.refresher();
                        //frm.btnGuncelle_Click(sender, e);
                        this.Close();
                                   
                        //frmAnaForm.ActiveForm.Activate();
                        //frm.lblGuncelle.Text = "1";

                    }
                }
            }
            
        }
        
    }   
    
}
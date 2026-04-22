using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Drawing.Printing;
using System.Text.RegularExpressions;

namespace RESISFRONT
{
    public partial class frmFatura : Form
    {
        public frmFatura()
        {
            InitializeComponent();
        }

        private string evrakNo = "";
        private string seriHarf= "";
        private string seriNo = "";
        private string faturaId = "";
        private int ftr_syf_no = 0;
        private double araToplam = 0;
        private double kdvToplam = 0;
        private double kdvsizToplam = 0;
        private double genelToplam = 0;
        private static string kdvdahildir = "0";
        private static string kontrollu = "0";
        private double indirimtutari, indirimorani, indirimkalanoran,realindirimtutar = 0;

        static SqlDataReader MySqlRdr;
        string[,] liste_kategori;





        private void kategori_yukle()
        {
            int i = 0;
            cbofaturabaslik.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select stk_krt_id from stk_krt_tbl where stk_krt_fatura='1' ";
            sqlCmd.Parameters.Clear();
       
            MySqlRdr = sqlCmd.ExecuteReader();
            while (MySqlRdr.Read()) i++;
            MySqlRdr.Close();

            liste_kategori = new string[i, 2];
            sqlCmd.CommandText = "select stk_krt_id,stk_krt_ad from stk_krt_tbl where stk_krt_fatura='1' ";
            sqlCmd.Parameters.Clear();
         
            MySqlRdr = sqlCmd.ExecuteReader();
            i = 0;
            cbofaturabaslik.Items.Add("");
            while (MySqlRdr.Read())
            {
                liste_kategori[i, 0] = MySqlRdr["stk_krt_id"].ToString();
                liste_kategori[i, 1] = MySqlRdr["stk_krt_ad"].ToString();

                cbofaturabaslik.Items.Add(liste_kategori[i, 1]);
                i++;
            }
            
        }





        private void btnMusteriSec_Click(object sender, EventArgs e)
        {
            
            frmMusteriSec frm = new frmMusteriSec();
            frm.btnAdisyon.Visible = false;
            frm.ShowDialog();
            if (frm.DialogResult == DialogResult.OK)
            {
                lblMusteriId.Text = frmMusteriSec.secilenMusteriId;
                txtMusteriAd.Text = frmMusteriSec.secilenMusteriAd;
                DataTable cariTbl = baglanti.TabloyaCek("select cr_krt_faturaadres1 as adres1,"+
                    "cr_krt_faturaadres2 as adres2,cr_krt_faturaadres3 as adres3,arg1 as sehir, "+
                    "cr_krt_faturavergidaire as vDaire,cr_krt_faturavergino as vNo "+
                    "from cr_krt_tbl "+
                    "left join tbl_tanim_alt on cr_krt_fatura_shr_id=tnm_alt_id "+
                    "where cr_krt_id='"+lblMusteriId.Text+"'");
                if (cariTbl.Rows.Count > 0)
                {
                    txtAdres1.Text = cariTbl.Rows[0]["adres1"].ToString();
                    txtAdres2.Text = cariTbl.Rows[0]["adres2"].ToString();
                    txtAdres3.Text = cariTbl.Rows[0]["adres3"].ToString();
                    txtSehir.Text = cariTbl.Rows[0]["sehir"].ToString();
                    txtVDaire.Text = cariTbl.Rows[0]["vDaire"].ToString();
                    txtVNo.Text = cariTbl.Rows[0]["vNo"].ToString();
                }
                else
                {
                    txtAdres1.Text = "";
                    txtAdres2.Text = "";
                    txtAdres3.Text = "";
                    txtSehir.Text = "";
                    txtVDaire.Text = "";
                    txtVNo.Text = "";
                }
            }
        }

        private void MasaUrunDoldur()
        {
            #region SEÇİLİ MASAYA AİT ÜRÜNLERİ GETİR
            listMasaUrun.Items.Clear();
            indirimorani = 0;
            indirimtutari = 0;
            IndirimOranTutar();
            sqlCon.Close();
            sqlCon.Open();
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCmd.CommandText = "select sip_temp_id as ID,stk_krt_ad as AD,sip_temp_miktar as MIKTAR,"+
                "(sip_temp_tutar/sip_temp_miktar) as FIYAT,"+
                "sip_temp_tutar as TUTAR,sip_temp_tip as TIP,sip_temp_durum as DURUM,"+
                "stk_krt_id as STK_ID,sip_temp_kat_id as KAT_ID,stk_krt_satis_kdv as KDV,stk_krt_brm_id_1 as BIRIMID,"+
                "arg1 as BIRIM,'1' as FYTBIRIMID,'TL' as FYTBIRIM,stk_krt_kod as STKKOD,stk_krt_kdv_durum_no as KDVDURUM " +
                "from sip_temp_tbl "+
                "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id "+
                "inner join tbl_tanim_alt on stk_krt_brm_id_1=tnm_alt_id "+
                "where sip_temp_adisyon_no='"+frmAnaForm.adisyonNo+"' "+
                "and sip_temp_alt_tip='0' order by sip_temp_id desc";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
                {
                        string ID, STKKOD, AD, MIKTAR, BIRIM, FIYAT, TIP, TUTAR, DURUM, STK_ID, KAT_ID, KDV, BIRIMID, FYTBIRIMID, FYTBIRIM,KDVDURUM = "";
                        ID = dr["ID"].ToString();
                        STKKOD = dr["STKKOD"].ToString();
                        AD = dr["AD"].ToString();
                        MIKTAR = Convert.ToString(Convert.ToDouble(dr["MIKTAR"].ToString()).ToString("#,##0.##"));
                        BIRIM = dr["BIRIM"].ToString();
                        KDV = dr["KDV"].ToString();
                        KDVDURUM = dr["KDVDURUM"].ToString();
                        if (KDVDURUM=="0"||KDVDURUM=="2")
                        {
                            TUTAR = Convert.ToString(Convert.ToDouble(dr["FIYAT"].ToString()).ToString("#,##0.00"));
                        }
                        else
                        {
                            double brimfiyati = 0;
                            brimfiyati = Convert.ToDouble(dr["FIYAT"].ToString());
                           
                            if (KDV.Length>1)
                            {
                                TUTAR = (brimfiyati - (brimfiyati / (Convert.ToDouble("1.0" + KDV)))).ToString("#,##0.00");
                                TUTAR = Convert.ToString(Convert.ToDouble(brimfiyati) - Convert.ToDouble(TUTAR));
                            }
                            else
                            {
                                TUTAR = (brimfiyati - (brimfiyati / (Convert.ToDouble("1.0" + KDV)))).ToString("#,##0.00");
                                TUTAR =Convert.ToString(Convert.ToDouble(brimfiyati) - Convert.ToDouble(TUTAR));
                            }                      /// Convert.ToDouble("1.0" + KDV)).ToString("#,##0.00");
                            
                            
                        }
                        
                        //if (indirimorani < 1)
                        //{
                            FIYAT = Convert.ToString(Convert.ToDouble(dr["TUTAR"].ToString()).ToString("#,##0.00"));
                        //}
                        //else
                        //{
                        //    FIYAT = Convert.ToString(Convert.ToDouble(dr["TUTAR"].ToString()).ToString("#,##0.00"));
                        //    FIYAT = ((Convert.ToDouble(FIYAT)) - (Convert.ToDouble(FIYAT) / 100 * Convert.ToDouble(indirimorani))).ToString("#,##0.00");
                        //}
                        
                        TIP = dr["TIP"].ToString();
                        DURUM = dr["DURUM"].ToString();
                        STK_ID = dr["STK_ID"].ToString();
                        KAT_ID = dr["KAT_ID"].ToString();
                        BIRIMID = dr["BIRIMID"].ToString();
                        FYTBIRIMID = dr["FYTBIRIMID"].ToString();
                        FYTBIRIM = dr["FYTBIRIM"].ToString();
                        ListViewItem lvi = new ListViewItem(new string[]{ID,STKKOD,AD,MIKTAR,BIRIM,FIYAT,TUTAR,TIP,DURUM,STK_ID,KAT_ID,KDV,BIRIMID,FYTBIRIMID,FYTBIRIM,
                }, -1);
                        listMasaUrun.Items.Add(lvi);
                    
                }
 
            ////while (dr.Read())
            ////{
            ////    ListViewItem lvi = new ListViewItem(new string[]{
                
            ////        dr["ID"].ToString(),
            ////        dr["STKKOD"].ToString(),
            ////        dr["AD"].ToString(),
            ////        Convert.ToString(Convert.ToDouble(dr["MIKTAR"].ToString()).ToString("#,##0.##")),
            ////        dr["BIRIM"].ToString(),
            ////        Convert.ToString(Convert.ToDouble(dr["FIYAT"].ToString()).ToString("#,##0.00")),
            ////        Convert.ToString(Convert.ToDouble(dr["TUTAR"].ToString()).ToString("#,##0.00")),
            ////        dr["TIP"].ToString(),
            ////        dr["DURUM"].ToString(),
            ////        dr["STK_ID"].ToString(),
            ////        dr["KAT_ID"].ToString(),                    
            ////        dr["KDV"].ToString(),
            ////        dr["BIRIMID"].ToString(),                    
            ////        dr["FYTBIRIMID"].ToString(),
            ////        dr["FYTBIRIM"].ToString(),	
	                		
            ////        }, -1);
            ////    listMasaUrun.Items.Add(lvi);
            ////}
            sqlCon.Close();
            #endregion
        }
        bool kaydedildi = false;

        Label[] kdvArray = new Label[100];
        Label[] kdvYaziArray = new Label[100];
        Label[] kdvTLArray = new Label[100];
        KompLibGulsah.ParaText[] kdvArrayPara = new KompLibGulsah.ParaText[100];
        private void btnYazdir_Click(object sender, EventArgs e)
        {
            if (lblMusteriId.Text == "")
            {
                MessageBox.Show(Dil.MetinCevir("MUSTERI_SECMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtMusteriAd.Focus();
                return;
            }
            try
            {
                #region ÖNCEDEN BU ADİSYON İÇİN FATURA KESİLMİŞSE, O FATURAYI İPTAL EDİYOR
                string kayitId = baglanti.SqlSonucu("select ftr_st_id from ftr_st_tbl "+
                    "where ftr_st_adisyon_no='" + frmAnaForm.adisyonNo + "' and ftr_st_durum='1'");
                if (kayitId != "")
                {
                    baglanti.sqlCumlesiYolla("update ftr_st_tbl set ftr_st_durum='0' " +
                        "where ftr_st_id='" +kayitId + "'");
                    baglanti.sqlCumlesiYolla("delete from ftr_sahip_tbl " +
                        "where ftr_sahip_ftr_id='" + kayitId + "'");
                }
                #endregion 
                if (lstfatura.Items.Count > 0)
                {
                    kaydetbaslik();
                }
                else
                {
                    Kaydet();
                }
                kaydedildi = true;
            }
            catch
            {
                kaydedildi = false;
            }
            if (kaydedildi == true)
            {

                if (lstfatura.Items.Count > 0)
                {
                    Yazdirfatura();
                }
                else
                {
                    Yazdir();
                }
                
               
            }
            lstfatura.Items.Clear();

        }

        private void IndirimOranTutar()
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select sip_detay_indirim_tutar,sip_detay_tutar from sip_detay_tbl where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
            sqlCmd.Parameters.Clear();
            SqlDataReader indirimreader = sqlCmd.ExecuteReader();
            if (indirimreader.Read())
            {
                double adisyonTutari = Convert.ToDouble(indirimreader["sip_detay_tutar"].ToString());
                indirimtutari = Convert.ToDouble(indirimreader["sip_detay_indirim_tutar"].ToString());
                double indirilmisTutar = adisyonTutari - indirimtutari;
                indirimorani = (indirimtutari * 100) / adisyonTutari;
                indirimkalanoran = 100 - indirimorani;
            }

        }

        private void Realİndirim()
        {
            realindirimtutar = nettoplam / 100 * indirimorani;
        }
        double nettoplam = 0;
        private void Kaydet()
        {
            EvrakVeSeriNoBul();
            #region Fatura Üst Tablosuna Ekle
            IndirimOranTutar();
            araToplam = araToplamBul();
            nettoplam = netToplamBul();
            kdvToplam = kdvToplamBul();
            Realİndirim();
            if (realindirimtutar > 0)
            {
                genelToplam = nettoplam-realindirimtutar;
                kdvToplam = kdvToplam-(kdvToplam / 100 * indirimorani);
            }
            else
            {
                genelToplam = nettoplam;
            }
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "insert into ftr_st_tbl(ftr_st_cr_krt_id,ftr_st_tarih,ftr_st_saat," +
                "ftr_st_evrak_no,ftr_st_matbu_harfi,ftr_st_matbu_no,ftr_st_aciklama," +
                "ftr_st_genel_iskonto,ftr_st_irsaliyeli,ftr_st_rsl_evrak_no,ftr_st_tur," +
                "ftr_st_kllnc_tnm_id,ftr_st_vade,ftr_st_taksitli_id,ftr_st_ara_toplam," +
                "ftr_st_iskonto_toplam,ftr_st_kdv_toplam,ftr_st_genel_toplam,ftr_st_sube_id,ftr_st_pesin," +
                "ftr_st_ek_kayit_zaman,ftr_st_adisyon_no) " +
                "values(@ftr_st_cr_krt_id,@ftr_st_tarih,@ftr_st_saat,@ftr_st_evrak_no,@ftr_st_matbu_harfi," +
                "@ftr_st_matbu_no,@ftr_st_aciklama,@ftr_st_genel_iskonto,@ftr_st_irsaliyeli," +
                "@ftr_st_rsl_evrak_no,@ftr_st_tur,@ftr_st_kllnc_tnm_id,@ftr_st_vade,@ftr_st_taksitli_id," +
                "@ftr_st_ara_toplam,@ftr_st_iskonto_toplam,@ftr_st_kdv_toplam,@ftr_st_genel_toplam," +
                "@ftr_st_sube_id,@ftr_st_pesin,@ftr_st_ek_kayit_zaman,@ftr_st_adisyon_no)";
            sqlCmd.Parameters.Clear();
            sqlCmd.Parameters.Add("@ftr_st_pesin", SqlDbType.VarChar).Value = "0";
            sqlCmd.Parameters.Add("@ftr_st_taksitli_id", SqlDbType.VarChar).Value = "p";
            sqlCmd.Parameters.Add("@ftr_st_cr_krt_id", SqlDbType.VarChar).Value = lblMusteriId.Text;
            sqlCmd.Parameters.Add("@ftr_st_tarih", SqlDbType.VarChar).Value = dtpTarih.Value.ToString("yyyy-MM-dd");
            sqlCmd.Parameters.Add("@ftr_st_saat", SqlDbType.VarChar).Value = dtpSaat.Value.ToString("HH:mm:ss");
            sqlCmd.Parameters.Add("@ftr_st_evrak_no", SqlDbType.VarChar).Value = txtFaturaNo.Text;
            sqlCmd.Parameters.Add("@ftr_st_matbu_harfi", SqlDbType.VarChar).Value = "";
            sqlCmd.Parameters.Add("@ftr_st_matbu_no", SqlDbType.VarChar).Value = "";           
            sqlCmd.Parameters.Add("@ftr_st_aciklama", SqlDbType.VarChar).Value = txtAciklama.Text;
            if (indirimorani.ToString()=="0")
            {
                indirimorani = 0;
            }
            sqlCmd.Parameters.Add("@ftr_st_genel_iskonto", SqlDbType.VarChar).Value = indirimorani.ToString();//"0";            
            sqlCmd.Parameters.Add("@ftr_st_irsaliyeli", SqlDbType.VarChar).Value = "0";
            sqlCmd.Parameters.Add("@ftr_st_rsl_evrak_no", SqlDbType.VarChar).Value = "";            
            sqlCmd.Parameters.Add("@ftr_st_tur", SqlDbType.VarChar).Value = 'H';            
            sqlCmd.Parameters.Add("@ftr_st_kllnc_tnm_id", SqlDbType.VarChar).Value = frmAnaForm.kullaniciId;
            sqlCmd.Parameters.Add("@ftr_st_vade", SqlDbType.VarChar).Value = "0";
            sqlCmd.Parameters.Add("@ftr_st_ara_toplam", SqlDbType.VarChar).Value = araToplam.ToString();//paraTextAraToplam.Deger;
            sqlCmd.Parameters.Add("@ftr_st_iskonto_toplam", SqlDbType.VarChar).Value = "0";//paraTextIskonto.Deger;
            sqlCmd.Parameters.Add("@ftr_st_kdv_toplam", SqlDbType.VarChar).Value = kdvToplam;//kdvToplam.ToString();
            sqlCmd.Parameters.Add("@ftr_st_genel_toplam", SqlDbType.VarChar).Value = genelToplam;//paraTextGenelToplam.Deger;            
            sqlCmd.Parameters.Add("@ftr_st_sube_id", SqlDbType.VarChar).Value = "0";
            sqlCmd.Parameters.Add("@ftr_st_ek_kayit_zaman", SqlDbType.VarChar).Value = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            sqlCmd.Parameters.Add("@ftr_st_adisyon_no", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            
                sqlCmd.ExecuteNonQuery();
                sqlCon.Close();
           
            string sonId = baglanti.son_id("ftr_st_tbl", "ftr_st_id");
            faturaId = sonId;          

            #endregion
            #region Fatura Alt Tablosuna Ekle
            for (int s = 0; s < listMasaUrun.Items.Count; s++)
            {
                string fiyat = "";
                string iskonto1 = "0";                
                string iskonto2 = "0";              
                string iskonto3 = "0";
                string stkId = listMasaUrun.Items[s].SubItems[9].Text;
                string miktar = listMasaUrun.Items[s].SubItems[3].Text;
                string rere = listMasaUrun.Items[s].SubItems[6].ToString();
                //if (indirimtutari>0)
                //{
                //    double birimfiyati =Convert.ToDouble(listMasaUrun.Items[s].SubItems[5].Text);
                //    double indirimsizkismi = 100 - indirimorani;
                //    fiyat = Convert.ToString(birimfiyati * indirimsizkismi/100);
                //}
                //else
                //{
                    fiyat = listMasaUrun.Items[s].SubItems[5].Text;
                //}
                
                string kdv = listMasaUrun.Items[s].SubItems[11].Text;
                string tutar = listMasaUrun.Items[s].SubItems[6].Text;
                string depoId = baglanti.SqlSonucu("select stk_depo_depo_tnm_id from stk_depo_tbl "+
                    "where stk_depo_stk_krt_id='"+stkId+"'");
                if (depoId == "")
                {
                    depoId = "0";
                }
                string birimId = listMasaUrun.Items[s].SubItems[12].Text;
                string fytBirimId = listMasaUrun.Items[s].SubItems[13].Text;
                
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "insert into ftr_lt_tbl(ftr_lt_ftr_st_id,ftr_lt_stk_krt_id,ftr_lt_miktar,"+
                    "ftr_lt_brm_id,ftr_lt_birim_fiyat,ftr_lt_iskonto_1,ftr_lt_iskonto_2,ftr_lt_iskonto_3,"+
                    "ftr_lt_kdv,ftr_lt_kllnc_tnm_id,ftr_lt_fyt_brm_id,ftr_lt_tutar,ftr_lt_ger_mik,ftr_lt_depo_id) "+
                    "values(@ftr_lt_ftr_st_id,@ftr_lt_stk_krt_id,@ftr_lt_miktar,@ftr_lt_brm_id,@ftr_lt_birim_fiyat,"+
                    "@ftr_lt_iskonto_1,@ftr_lt_iskonto_2,@ftr_lt_iskonto_3,@ftr_lt_kdv,@ftr_lt_kllnc_tnm_id,"+
                    "@ftr_lt_fyt_brm_id,@ftr_lt_tutar,@ftr_lt_ger_mik,@ftr_lt_depo_id)";
               
                sqlCmd.Parameters.Clear();
                sqlCmd.Parameters.Add("@ftr_lt_ftr_st_id", SqlDbType.VarChar).Value = faturaId;
                sqlCmd.Parameters.Add("@ftr_lt_stk_krt_id", SqlDbType.VarChar).Value = stkId;
                sqlCmd.Parameters.Add("@ftr_lt_miktar", SqlDbType.VarChar).Value = miktar;
                sqlCmd.Parameters.Add("@ftr_lt_brm_id", SqlDbType.VarChar).Value = birimId;
                sqlCmd.Parameters.Add("@ftr_lt_birim_fiyat", SqlDbType.VarChar).Value = fiyat;
                sqlCmd.Parameters.Add("@ftr_lt_iskonto_1", SqlDbType.VarChar).Value = iskonto1;
                sqlCmd.Parameters.Add("@ftr_lt_iskonto_2", SqlDbType.VarChar).Value = iskonto2;
                sqlCmd.Parameters.Add("@ftr_lt_iskonto_3", SqlDbType.VarChar).Value = iskonto3;
                sqlCmd.Parameters.Add("@ftr_lt_kdv", SqlDbType.VarChar).Value = kdv;
                sqlCmd.Parameters.Add("@ftr_lt_kllnc_tnm_id", SqlDbType.VarChar).Value = frmAnaForm.kullaniciId;
                sqlCmd.Parameters.Add("@ftr_lt_fyt_brm_id", SqlDbType.VarChar).Value = fytBirimId;
                sqlCmd.Parameters.Add("@ftr_lt_tutar", SqlDbType.VarChar).Value = tutar;
                sqlCmd.Parameters.Add("@ftr_lt_ger_mik", SqlDbType.VarChar).Value = miktar;
                sqlCmd.Parameters.Add("@ftr_lt_depo_id", SqlDbType.VarChar).Value = depoId;
                sqlCmd.ExecuteNonQuery();
                sqlCon.Close();               
            }
            #endregion
        }



        private void kaydetbaslik()
        {
            EvrakVeSeriNoBul();
            #region Fatura Üst Tablosuna Ekle
            IndirimOranTutar();
            araToplam = araToplamfatura();
            nettoplam = netToplamBulfatura();
            kdvToplam = kdvToplamBulfatura();
            Realİndirim();
            //if (realindirimtutar > 0)
            //{
            //    genelToplam = nettoplam - realindirimtutar;
            //    kdvToplam = kdvToplam - (kdvToplam / 100 * indirimorani);
            //}
            //else
            //{
                genelToplam = nettoplam;
           // }
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "insert into ftr_st_tbl(ftr_st_cr_krt_id,ftr_st_tarih,ftr_st_saat," +
                "ftr_st_evrak_no,ftr_st_matbu_harfi,ftr_st_matbu_no,ftr_st_aciklama," +
                "ftr_st_genel_iskonto,ftr_st_irsaliyeli,ftr_st_rsl_evrak_no,ftr_st_tur," +
                "ftr_st_kllnc_tnm_id,ftr_st_vade,ftr_st_taksitli_id,ftr_st_ara_toplam," +
                "ftr_st_iskonto_toplam,ftr_st_kdv_toplam,ftr_st_genel_toplam,ftr_st_sube_id,ftr_st_pesin," +
                "ftr_st_ek_kayit_zaman,ftr_st_adisyon_no) " +
                "values(@ftr_st_cr_krt_id,@ftr_st_tarih,@ftr_st_saat,@ftr_st_evrak_no,@ftr_st_matbu_harfi," +
                "@ftr_st_matbu_no,@ftr_st_aciklama,@ftr_st_genel_iskonto,@ftr_st_irsaliyeli," +
                "@ftr_st_rsl_evrak_no,@ftr_st_tur,@ftr_st_kllnc_tnm_id,@ftr_st_vade,@ftr_st_taksitli_id," +
                "@ftr_st_ara_toplam,@ftr_st_iskonto_toplam,@ftr_st_kdv_toplam,@ftr_st_genel_toplam," +
                "@ftr_st_sube_id,@ftr_st_pesin,@ftr_st_ek_kayit_zaman,@ftr_st_adisyon_no)";
            sqlCmd.Parameters.Clear();
            sqlCmd.Parameters.Add("@ftr_st_pesin", SqlDbType.VarChar).Value = "0";
            sqlCmd.Parameters.Add("@ftr_st_taksitli_id", SqlDbType.VarChar).Value = "p";
            sqlCmd.Parameters.Add("@ftr_st_cr_krt_id", SqlDbType.VarChar).Value = lblMusteriId.Text;
            sqlCmd.Parameters.Add("@ftr_st_tarih", SqlDbType.VarChar).Value = dtpTarih.Value.ToString("yyyy-MM-dd");
            sqlCmd.Parameters.Add("@ftr_st_saat", SqlDbType.VarChar).Value = dtpSaat.Value.ToString("HH:mm:ss");
            sqlCmd.Parameters.Add("@ftr_st_evrak_no", SqlDbType.VarChar).Value = txtFaturaNo.Text;
            sqlCmd.Parameters.Add("@ftr_st_matbu_harfi", SqlDbType.VarChar).Value = "";
            sqlCmd.Parameters.Add("@ftr_st_matbu_no", SqlDbType.VarChar).Value = "";
            sqlCmd.Parameters.Add("@ftr_st_aciklama", SqlDbType.VarChar).Value = txtAciklama.Text;
            if (indirimorani.ToString() == "0")
            {
                indirimorani = 0;
            }
            sqlCmd.Parameters.Add("@ftr_st_genel_iskonto", SqlDbType.VarChar).Value = "0";//indirimorani.ToString();//"0";            
            sqlCmd.Parameters.Add("@ftr_st_irsaliyeli", SqlDbType.VarChar).Value = "0";
            sqlCmd.Parameters.Add("@ftr_st_rsl_evrak_no", SqlDbType.VarChar).Value = "";
            sqlCmd.Parameters.Add("@ftr_st_tur", SqlDbType.VarChar).Value = 'H';
            sqlCmd.Parameters.Add("@ftr_st_kllnc_tnm_id", SqlDbType.VarChar).Value = frmAnaForm.kullaniciId;
            sqlCmd.Parameters.Add("@ftr_st_vade", SqlDbType.VarChar).Value = "0";
            sqlCmd.Parameters.Add("@ftr_st_ara_toplam", SqlDbType.VarChar).Value = araToplam.ToString();//paraTextAraToplam.Deger;
            sqlCmd.Parameters.Add("@ftr_st_iskonto_toplam", SqlDbType.VarChar).Value = "0";//paraTextIskonto.Deger;
            sqlCmd.Parameters.Add("@ftr_st_kdv_toplam", SqlDbType.VarChar).Value = kdvToplam;//kdvToplam.ToString();
            sqlCmd.Parameters.Add("@ftr_st_genel_toplam", SqlDbType.VarChar).Value = genelToplam;//paraTextGenelToplam.Deger;            
            sqlCmd.Parameters.Add("@ftr_st_sube_id", SqlDbType.VarChar).Value = "0";
            sqlCmd.Parameters.Add("@ftr_st_ek_kayit_zaman", SqlDbType.VarChar).Value = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            sqlCmd.Parameters.Add("@ftr_st_adisyon_no", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;

            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();

            string sonId = baglanti.son_id("ftr_st_tbl", "ftr_st_id");
            faturaId = sonId;

            #endregion
            #region Fatura Alt Tablosuna Ekle
            for (int s = 0; s < lstfatura.Items.Count; s++)
            {
                string fiyat = "";
                string iskonto1 = "0";
                string iskonto2 = "0";
                string iskonto3 = "0";
                string stkId = lstfatura.Items[s].SubItems[3].Text;
                string miktar = "1";
                string rere = "0";// listMasaUrun.Items[s].SubItems[6].ToString();
                //if (indirimtutari>0)
                //{
                //    double birimfiyati =Convert.ToDouble(listMasaUrun.Items[s].SubItems[5].Text);
                //    double indirimsizkismi = 100 - indirimorani;
                //    fiyat = Convert.ToString(birimfiyati * indirimsizkismi/100);
                //}
                //else
                //{
                //fiyat = lstfatura.Items[s].SubItems[2].Text;
                fiyat =Convert.ToString (Convert.ToDouble(lstfatura.Items[s].SubItems[2].Text) / ((Convert.ToDouble(lstfatura.Items[s].SubItems[4].Text) / 100) + 1));
                //}

                string kdv = lstfatura.Items[s].SubItems[4].Text;
                string tutar = lstfatura.Items[s].SubItems[6].Text;
                string depoId = baglanti.SqlSonucu("select stk_depo_depo_tnm_id from stk_depo_tbl " +
                    "where stk_depo_stk_krt_id='" + stkId + "'");
                if (depoId == "")
                {
                    depoId = "0";
                }
                string birimId = lstfatura.Items[s].SubItems[5].Text;
                string fytBirimId = lstfatura.Items[s].SubItems[6].Text;

                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "insert into ftr_lt_tbl(ftr_lt_ftr_st_id,ftr_lt_stk_krt_id,ftr_lt_miktar," +
                    "ftr_lt_brm_id,ftr_lt_birim_fiyat,ftr_lt_iskonto_1,ftr_lt_iskonto_2,ftr_lt_iskonto_3," +
                    "ftr_lt_kdv,ftr_lt_kllnc_tnm_id,ftr_lt_fyt_brm_id,ftr_lt_tutar,ftr_lt_ger_mik,ftr_lt_depo_id) " +
                    "values(@ftr_lt_ftr_st_id,@ftr_lt_stk_krt_id,@ftr_lt_miktar,@ftr_lt_brm_id,@ftr_lt_birim_fiyat," +
                    "@ftr_lt_iskonto_1,@ftr_lt_iskonto_2,@ftr_lt_iskonto_3,@ftr_lt_kdv,@ftr_lt_kllnc_tnm_id," +
                    "@ftr_lt_fyt_brm_id,@ftr_lt_tutar,@ftr_lt_ger_mik,@ftr_lt_depo_id)";

                sqlCmd.Parameters.Clear();
                sqlCmd.Parameters.Add("@ftr_lt_ftr_st_id", SqlDbType.VarChar).Value = faturaId;
                sqlCmd.Parameters.Add("@ftr_lt_stk_krt_id", SqlDbType.VarChar).Value = stkId;
                sqlCmd.Parameters.Add("@ftr_lt_miktar", SqlDbType.VarChar).Value = miktar;
                sqlCmd.Parameters.Add("@ftr_lt_brm_id", SqlDbType.VarChar).Value = birimId;
                sqlCmd.Parameters.Add("@ftr_lt_birim_fiyat", SqlDbType.VarChar).Value = fiyat;
                sqlCmd.Parameters.Add("@ftr_lt_iskonto_1", SqlDbType.VarChar).Value = iskonto1;
                sqlCmd.Parameters.Add("@ftr_lt_iskonto_2", SqlDbType.VarChar).Value = iskonto2;
                sqlCmd.Parameters.Add("@ftr_lt_iskonto_3", SqlDbType.VarChar).Value = iskonto3;
                sqlCmd.Parameters.Add("@ftr_lt_kdv", SqlDbType.VarChar).Value = kdv;
                sqlCmd.Parameters.Add("@ftr_lt_kllnc_tnm_id", SqlDbType.VarChar).Value = frmAnaForm.kullaniciId;
                sqlCmd.Parameters.Add("@ftr_lt_fyt_brm_id", SqlDbType.VarChar).Value = fytBirimId;
                sqlCmd.Parameters.Add("@ftr_lt_tutar", SqlDbType.VarChar).Value = fiyat; //tutar;
                sqlCmd.Parameters.Add("@ftr_lt_ger_mik", SqlDbType.VarChar).Value = miktar;
                sqlCmd.Parameters.Add("@ftr_lt_depo_id", SqlDbType.VarChar).Value = depoId;
                sqlCmd.ExecuteNonQuery();
                sqlCon.Close();
            }
            #endregion
        }





        private void YazdirSonrasiIslem()
        {
            #region ftr_st_tbl ye matbu harf-no at ve çıktı=1 yap
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "update ftr_st_tbl set ftr_st_matbu_harfi='" + ftr_sahip_tbl.Rows[0][0].ToString() + "',ftr_st_matbu_no='" + ftr_sahip_tbl.Rows[0][1].ToString() + "',ftr_st_cikti='1' where ftr_st_id='" + faturaId + "'";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();
            #endregion
            #region ftr_sahip_tbl ye ilgili fatura id siyle matbu harf-no (ları) at
            //daha önce bu id ye bağlı varsa sil
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "delete from ftr_sahip_tbl where ftr_sahip_ftr_id='" + faturaId + "' " +
                "and ftr_sahip_durum='1'";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();

            for (int i = 0; i < ftr_sahip_tbl.Rows.Count; i++)
            {
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "insert into ftr_sahip_tbl (ftr_sahip_ftr_id,ftr_sahip_harf,ftr_sahip_no) values ('" + faturaId + "','" + ftr_sahip_tbl.Rows[i][0].ToString() + "','" + ftr_sahip_tbl.Rows[i][1].ToString() + "')";
                sqlCmd.ExecuteNonQuery();
                sqlCon.Close();
            }
            #endregion
            #region bu faturaya bağlı bir irsaliye varsa matbu harf-no at
            //string irsli = baglanti.SqlSonucu("select ftr_st_rsl_evrak_no from ftr_st_tbl where ftr_st_id='" + lblUstId.Text + "'");
            //if (irsli != "")
            //{
            //    sqlCon.Close();
            //    sqlCon.Open();
            //    sqlCmd.CommandText = "update rsly_st_tbl set rsly_st_matbu_harfi='" + ftr_sahip_tbl.Rows[0][0].ToString() + "',rsly_st_matbu_no='" + ftr_sahip_tbl.Rows[0][1].ToString() + "',rsly_st_cikti='1' where rsly_st_evrak_no='" + irsli + "' and rsly_st_durum='1'";
            //    sqlCmd.ExecuteNonQuery();
            //    sqlCon.Close();
            //}
            #endregion
            

        }
        private void Yazdir()
        {
            try
            {
                dataSet2.ReadXml("c:/ResisRaporlar/faturaTasarim.xml", XmlReadMode.ReadSchema);
                KdvTblOlustur();
                PaperSize p = null;

                foreach (PaperSize ps in pDoc.PrinterSettings.PaperSizes)
                {

                    if (ps.PaperName.Equals(fatura_ust.Rows[0][8].ToString()))
                        p = ps;
                }
                pDoc.DefaultPageSettings.PaperSize = p;
                pDoc.DefaultPageSettings.Margins.Bottom = 0;
                pDoc.DefaultPageSettings.Margins.Left = 0;
                pDoc.DefaultPageSettings.Margins.Right = 0;
                pDoc.DefaultPageSettings.Margins.Top = 0;

                for (int i = 0; i < fatura_sayisi; i++)
                {
                    if (pDialog.ShowDialog() == DialogResult.OK)
                    {
                        ftr_syf_no = i;
                        pDoc.Print();
                    }
                }
                YazdirSonrasiIslem();
                this.Close();
            }
            catch
            {
                MessageBox.Show(Dil.MetinCevir("Yazdırma hatası"));
            }
        }





        private void Yazdirfatura()
        {
            try
            {
                dataSet2.ReadXml("c:/ResisRaporlar/faturaTasarim.xml", XmlReadMode.ReadSchema);
                KdvTblOlusturfatura();
                PaperSize p = null;

                foreach (PaperSize ps in pDoc.PrinterSettings.PaperSizes)
                {

                    if (ps.PaperName.Equals(fatura_ust.Rows[0][8].ToString()))
                        p = ps;
                }
                pDoc.DefaultPageSettings.PaperSize = p;
                pDoc.DefaultPageSettings.Margins.Bottom = 0;
                pDoc.DefaultPageSettings.Margins.Left = 0;
                pDoc.DefaultPageSettings.Margins.Right = 0;
                pDoc.DefaultPageSettings.Margins.Top = 0;

                for (int i = 0; i < fatura_sayisi; i++)
                {
                    if (pDialog.ShowDialog() == DialogResult.OK)
                    {
                        ftr_syf_no = i;
                        pDoc.Print();
                    }
                }
                YazdirSonrasiIslem();
                this.Close();
            }
            catch
            {
                MessageBox.Show(Dil.MetinCevir("Yazdırma hatası"));
            }
        }

        int fatura_sayisi = 1;
        private void MatbuAta(int ftr_say)
        {
            int sn_mtb_no = 0;
            string matbu_harf = "A";
            string matbu_no = "1";
            if (seriHarf != "" && seriNo != "")
            {
                matbu_harf = seriHarf;
                matbu_no = seriNo;
            }
            else
            {
                if (frmAnaForm.konfeksiyon!="1")
                {
                    string son_fatura = baglanti.SqlSonucu("select max(ftr_sahip_ftr_id) from ftr_sahip_tbl");
                    if (son_fatura != "")
                    {
                        string son_matbu_harf = baglanti.SqlSonucu("select ftr_sahip_harf from ftr_sahip_tbl order by ftr_sahip_id desc");
                        string son_matbu_no = baglanti.SqlSonucu("select ftr_sahip_no from ftr_sahip_tbl order by ftr_sahip_id desc");
                        sn_mtb_no = Convert.ToInt32(son_matbu_no);
                        sn_mtb_no++;
                        matbu_harf = son_matbu_harf;
                        matbu_no = sn_mtb_no.ToString();
                    }
                }
                else
                {
                    string faturano = txtFaturaNo.Text;
                    string alphabet = String.Empty;
                    string digit = String.Empty;

                    Match regexMatch = Regex.Match(faturano, "\\d");
                    if (regexMatch.Success) //Found numeric part in the coverage string
                    {
                        int digitStartIndex = regexMatch.Index; //Get the index where the numeric digit found
                        alphabet = faturano.Substring(0, digitStartIndex);
                        digit = faturano.Substring(digitStartIndex);
                    }
                    int evraksayisi = Convert.ToInt32(digit) + 1;

                    matbu_harf = alphabet;
                    matbu_no = digit;
                }
               
            }

            ftr_sahip_tbl.Clear();
            for (int i = 0; i < ftr_say; i++)
            {
                DataRow satir = ftr_sahip_tbl.NewRow();
                satir[0] = matbu_harf;
                satir[1] = Convert.ToInt64(matbu_no) + i;
                ftr_sahip_tbl.Rows.Add(satir);
                //MessageBox.Show(satir[0].ToString()+satir[1].ToString());
            }

        }
        Single yerY;
        int uzunluk;
        string str = "";
        Single kdvYer;
        double syf_ara_toplam = 0;
        double nakleden = 0;
        Single nkl_x;
        Single nkl_yazi_x;


        private float satirsayisi()
        {
            dataSet2.Clear();
            try
            {
                //				dataSet2.ReadXml("c:/resim.xml",XmlReadMode.ReadSchema);
                //if (chkIrsaliyeli.Checked == true)
                //{
                //    //dataSet2.ReadXml("c:/resim3.xml",XmlReadMode.ReadSchema);
                //    dataSet2.ReadXml("c:/ResisRaporlar/irsaliyeliFaturaTasarim.xml", XmlReadMode.ReadSchema);
                //}
                //else
                //{
                    //dataSet2.ReadXml("c:/resim.xml",XmlReadMode.ReadSchema);
                    dataSet2.ReadXml("c:/ResisRaporlar/faturaTasarim.xml", XmlReadMode.ReadSchema);
                //}

                gerekli.RowFilter = "alan_adi='urunBitis'";
                //Single sayi=yKoor(Convert.ToSingle(gerekli[0][4]));
                Single sayi = yKoor(Convert.ToSingle(gerekli[0][4]));

                Single yukseklik = 0;
                int a;
                float b;

                gerekli.RowFilter = "alan_adi='urunadi'";
                yukseklik = Convert.ToSingle(gerekli[0][6]) * 2;
                b = yKoor(Convert.ToSingle(gerekli[0][4]));

                a = Convert.ToInt32(Math.Floor(Convert.ToDouble((sayi - b) / yukseklik)));
                if (listMasaUrun.Items.Count > a)
                {
                    dataSet2.Clear();
                    return a;
                }
                dataSet2.Clear();
                return 0.1F;
            }
            catch
            {
                return 0.1F;
            }

        }

        private float xKoor(float x)
        {


            return Convert.ToSingle(x * 2 + (Convert.ToSingle(fatura_ust.Rows[0][10]) * 100 / 2.54));
            //return (Convert.ToSingle(x));
        }
        private float yKoor(float y)
        {
            return Convert.ToSingle(y * 2 + (Convert.ToSingle(fatura_ust.Rows[0][9]) * 100 / 2.54));
        }
        private void pDoc_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            tblUst.Clear();
            DataRow satir;
            satir = tblUst.NewRow();
            satir["Unvan"] = txtMusteriAd.Text;
            satir["Ta1"] = txtAdres1.Text;
            satir["Ta2"] = txtAdres2.Text;
            satir["Ta3"] = txtAdres3.Text;
            satir["TSehir"] = txtSehir.Text;
            satir["Vd"] = txtVDaire.Text;
            satir["Vno"] = txtVNo.Text;
            satir["Dtarih"] = dtpTarih.Value.ToString("dd.MM.yyyy");
            satir["IrsMHNo"] = "";
            KompLibGulsah.ParaText para = new KompLibGulsah.ParaText();
            Label metni = new Label();
            para.label1 = metni;            
            satir["AraTop"] = " ";
            //satir["GenelIskYuzde"] = " ";
            //satir["GenelIskTut"] = " ";
            satir["GenelIskYuzde"] = indirimorani.ToString("#.#");
            satir["GenelIskTut"] = indirimtutari.ToString("#.##");
            double topKdv = 0;
            satir["KdvYuzde"] = " ";
            satir["KdvTut"] = " ";
            satir["GenelTop"] = " ";            
            try
            {
                bool buldum = false;
                string anaBirim = "TL";
                //for (int g = 0; g < tbl_tanim_alt.Rows.Count && buldum == false; g++)
                //{

                //    if (tbl_tanim_alt.Rows[g][3].ToString() == "1")
                //    {
                //        anaBirim = tbl_tanim_alt.Rows[g][2].ToString();
                //        buldum = true;
                //    }
                //}
                satir["Yaziyla"] = "Yalnız " + baglanti.yazıyla(genelToplam.ToString("0.00"), anaBirim, "KURUŞ", "2");
            }
            catch
            { }

            satir["MHarf"] = seriHarf;
            satir["MNo"] = seriNo;
            satir["EvrakNo"] = txtFaturaNo.Text;
            satir["aciklama"] = txtAciklama.Text;
            satir["vadeTarih"] = "";// dtpOdemeTarih.Value.ToString("dd.MM.yyyy");
            satir["faturaSaat"] = dtpSaat.Value.ToString("HH:mm:ss");
            satir["irsTarih"] = "";           
            tblUst.Rows.Add(satir);

            tblAlt.Clear();

            if (lstfatura.Items.Count > 0)
            {
                for (int i = 0; i < lstfatura.Items.Count; i++)
                {
                    satir = tblAlt.NewRow();
                    satir["Kod"] = "";
                    satir["Ad"] = lstfatura.Items[i].SubItems[1].Text;
                    satir["Miktar"] ="1";
                    satir["Birim"] = "ADET";
                    satir["Kdv"] = lstfatura.Items[i].SubItems[4].Text;
                    satir["I1"] = "0";
                    satir["I2"] = "0";
                    satir["I3"] = "0";
                    double kursatir = 1;
                    double BirimFiyat = 0;
                    BirimFiyat = (Convert.ToDouble(lstfatura.Items[i].SubItems[2].Text) / ((Convert.ToDouble(lstfatura.Items[i].SubItems[4].Text) / 100) + 1)); //kursatir * Convert.ToDouble(listMasaUrun.Items[i].SubItems[5].Text);
                    para.Deger = BirimFiyat.ToString("0.##");
                    satir["Fiyat"] = metni.Text;
                    para.Deger = BirimFiyat.ToString("0.##");// Convert.ToDouble(listMasaUrun.Items[i].SubItems[6].Text).ToString("0.##");
                    satir["Tutar"] = metni.Text;
                    tblAlt.Rows.Add(satir);
                }
            }
            else
            {
                for (int i = 0; i < listMasaUrun.Items.Count; i++)
                {
                    satir = tblAlt.NewRow();
                    satir["Kod"] = listMasaUrun.Items[i].SubItems[1].Text;
                    satir["Ad"] = listMasaUrun.Items[i].SubItems[2].Text;
                    satir["Miktar"] = listMasaUrun.Items[i].SubItems[3].Text;
                    satir["Birim"] = listMasaUrun.Items[i].SubItems[4].Text;
                    satir["Kdv"] = listMasaUrun.Items[i].SubItems[11].Text;
                    satir["I1"] = "0";
                    satir["I2"] = "0";
                    satir["I3"] = "0";
                    double kursatir = 1;
                    double BirimFiyat = 0;
                    BirimFiyat = kursatir * Convert.ToDouble(listMasaUrun.Items[i].SubItems[5].Text);
                    para.Deger = BirimFiyat.ToString("0.##");
                    satir["Fiyat"] = metni.Text;
                    para.Deger = Convert.ToDouble(listMasaUrun.Items[i].SubItems[6].Text).ToString("0.##");
                    satir["Tutar"] = metni.Text;
                    tblAlt.Rows.Add(satir);
                }
            }
            dsetCikti.WriteXml("c:/ResisRaporlar/FaturaUst.xml");
            
            //if (chkIrsaliyeli.Checked == true)
            //{
            //    //dataSet2.ReadXml("c:/resim3.xml",XmlReadMode.ReadSchema);
            //    dataSet2.ReadXml("c:/ResisRaporlar/irsaliyeliFaturaTasarim.xml", XmlReadMode.ReadSchema);
            //}
            //else
            //{
                //dataSet2.ReadXml("c:/resim.xml",XmlReadMode.ReadSchema);
                dataSet2.ReadXml("c:/ResisRaporlar/faturaTasarim.xml", XmlReadMode.ReadSchema);
            //}
            #region yazdır işlemi
            Font font = new Font(fatura_ust.Rows[0][6].ToString(), Convert.ToSingle(fatura_ust.Rows[0][7]));
            Brush siyah;
            Brush beyaz;
            siyah = Brushes.Black;
            beyaz = Brushes.White;

            gerekli.RowFilter = "alan_adi='unvan'";
            e.Graphics.DrawString(tblUst.Rows[0][0].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));

            gerekli.RowFilter = "alan_adi='adres1'";
            e.Graphics.DrawString(tblUst.Rows[0][1].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));

            gerekli.RowFilter = "alan_adi='adres2'";
            e.Graphics.DrawString(tblUst.Rows[0][2].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));

            gerekli.RowFilter = "alan_adi='adres3'";
            e.Graphics.DrawString(tblUst.Rows[0][3].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));

            gerekli.RowFilter = "alan_adi='vergidairesi'";
            e.Graphics.DrawString(tblUst.Rows[0][5].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));

            gerekli.RowFilter = "alan_adi='verginosu'";
            e.Graphics.DrawString(tblUst.Rows[0][6].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));

            gerekli.RowFilter = "alan_adi='sehir'";
            e.Graphics.DrawString(tblUst.Rows[0][4].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));

            MatbuAta(fatura_sayisi);            
            for (int i = 0; i < ftr_sahip_tbl.Rows.Count; i++)
            {
                if (i == ftr_syf_no)
                {
                    gerekli.RowFilter = "alan_adi='faturaharfi'";
                    e.Graphics.DrawString(ftr_sahip_tbl.Rows[i]["ftr_harf"].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));

                    gerekli.RowFilter = "alan_adi='faturanosu'";
                    e.Graphics.DrawString(ftr_sahip_tbl.Rows[i]["ftr_no"].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));
                }
            }
            gerekli.RowFilter = "alan_adi='tarih'";
            e.Graphics.DrawString(tblUst.Rows[0][7].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));

            //////if (chkIrsaliyeli.Checked == true)
            //////{
            //////    for (int i = 0; i < ftr_sahip_tbl.Rows.Count; i++)
            //////    {
            //////        if (i == ftr_syf_no)
            //////        {
            //////            gerekli.RowFilter = "alan_adi='irsaliyeno'";
            //////            e.Graphics.DrawString(ftr_sahip_tbl.Rows[i]["ftr_harf"].ToString() + ftr_sahip_tbl.Rows[i]["ftr_no"].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));
            //////        }
            //////    }
            //////    //				gerekli.RowFilter="alan_adi='irsaliyeno'";
            //////    //				e.Graphics.DrawString(tblUst.Rows[0][12].ToString(),font,siyah,xKoor(Convert.ToSingle(gerekli[0][3])),yKoor(Convert.ToSingle(gerekli[0][4]))); 

            //////    gerekli.RowFilter = "alan_adi='irsTarih'";
            //////    e.Graphics.DrawString(tblUst.Rows[0][21].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));
            //////}
            gerekli.RowFilter = "alan_adi='evraknosu'";
            e.Graphics.DrawString(tblUst.Rows[0][11].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));

            if (fatura_sayisi == (ftr_syf_no + 1))
            {
                string iskonYuzde = "";
                gerekli.RowFilter = "alan_adi='geneliskonto'";
                iskonYuzde = "%" + tblUst.Rows[0][14].ToString();
                e.Graphics.DrawString(iskonYuzde.PadLeft(Convert.ToInt32(3), '*'), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));
                uzunluk = iskonYuzde.Length;
                str = "";
                for (int s = 0; s < Convert.ToInt32(3) - uzunluk; s++)
                {
                    str = str + "*";
                }
                e.Graphics.DrawString(str, font, beyaz, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));

                gerekli.RowFilter = "alan_adi='yazıylatutar'";
                e.Graphics.DrawString(tblUst.Rows[0][19].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));
            }

            gerekli.RowFilter = "alan_adi='aciklama'";
            e.Graphics.DrawString(tblUst.Rows[0][23].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));

            gerekli.RowFilter = "alan_adi='vadetarih'";
            e.Graphics.DrawString(tblUst.Rows[0][24].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));

            gerekli.RowFilter = "alan_adi='faturaSaat'";
            e.Graphics.DrawString(tblUst.Rows[0][20].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));

            gerekli.RowFilter = "alan_adi='urunBitis'";
            e.Graphics.DrawString(tblUst.Rows[0][22].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));
            Single sayi = yKoor(Convert.ToSingle(gerekli[0][4]));

            if (fatura_sayisi == (ftr_syf_no + 1))
            {
                try
                {
                    gerekli.RowFilter = "alan_adi='araToplam'";
                    e.Graphics.DrawString(araToplam.ToString("00,000.00").PadLeft(Convert.ToInt32(fatura_ust.Rows[0][11]), '*'), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));
                    uzunluk = araToplam.ToString("#,##0.00").Length;
                    str = "";
                    for (int s = 0; s < Convert.ToInt32(fatura_ust.Rows[0][11]) - uzunluk; s++)
                    {
                        str = str + "*";
                    }
                    e.Graphics.DrawString(araToplam.ToString("00,000.00").PadLeft(Convert.ToInt32(fatura_ust.Rows[0][11]), '*').Substring(0, Convert.ToInt32(fatura_ust.Rows[0][11]) - uzunluk), font, beyaz, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));
                }
                catch
                { }

                try
                {
                    double iskontolu = Convert.ToDouble(tblUst.Rows[0][15]);
                    gerekli.RowFilter = "alan_adi='genellistesi'";
                    e.Graphics.DrawString(iskontolu.ToString("00,000.00").PadLeft(Convert.ToInt32(fatura_ust.Rows[0][11]), '*'), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));
                    uzunluk = iskontolu.ToString("#,##0.00").Length;
                    str = "";
                    for (int s = 0; s < Convert.ToInt32(fatura_ust.Rows[0][11]) - uzunluk; s++)
                    {
                        str = str + "*";
                    }
                    e.Graphics.DrawString(iskontolu.ToString("00,000.00").PadLeft(Convert.ToInt32(fatura_ust.Rows[0][11]), '*').Substring(0, Convert.ToInt32(fatura_ust.Rows[0][11]) - uzunluk), font, beyaz, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));
                }
                catch
                { }

                string yuzde = "";
                Single kdvYuk = 0;
                Single kdvYuzdeY = 0;

                for (int i = 0; i < kdv_tbl.Rows.Count; i++)
                {
                    try
                    {
                        gerekli.RowFilter = "";
                        gerekli.RowFilter = "alan_adi='kdvtutari'";
                        kdvYuk = Convert.ToSingle(gerekli[0][6]) * 2;
                        yerY = yKoor(Convert.ToSingle(gerekli[0][4])) + (kdvYuk * i);
                        e.Graphics.DrawString((Convert.ToDouble(kdv_tbl.Rows[i][2])).ToString("00,000.00").PadLeft(Convert.ToInt32(fatura_ust.Rows[0][11]), '*'), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yerY);
                        uzunluk = (Convert.ToDouble(kdv_tbl.Rows[i][2])).ToString("#,##0.00").Length;
                        str = "";
                        for (int s = 0; s < Convert.ToInt32(fatura_ust.Rows[0][11]) - uzunluk; s++)
                        {
                            str = str + "*";
                        }
                        e.Graphics.DrawString((Convert.ToDouble(kdv_tbl.Rows[i][2])).ToString("00,000.00").PadLeft(Convert.ToInt32(fatura_ust.Rows[0][11]), '*').Substring(0, Convert.ToInt32(fatura_ust.Rows[0][11]) - uzunluk), font, beyaz, xKoor(Convert.ToSingle(gerekli[0][3])), yerY);
                        kdvYer = yerY;
                        kdvYuzdeY = yerY;

                        gerekli.RowFilter = "alan_adi='kdvyuzdesi'";
                        yerY = Convert.ToSingle(yKoor(Convert.ToSingle(gerekli[0][4])) + ((Convert.ToSingle(gerekli[0][6]) * 2) * Convert.ToSingle(i)));
                        yuzde = "%" + kdv_tbl.Rows[i][0].ToString();
                        e.Graphics.DrawString(yuzde.PadLeft(Convert.ToInt32(3), '*'), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), kdvYuzdeY);
                        uzunluk = yuzde.Length;
                        str = "";
                        for (int s = 0; s < Convert.ToInt32(3) - uzunluk; s++)
                        {
                            str = str + "*";
                        }
                        e.Graphics.DrawString(str, font, beyaz, xKoor(Convert.ToSingle(gerekli[0][3])), kdvYuzdeY);

                    }
                    catch
                    { }
                }
                try
                {
                    gerekli.RowFilter = "alan_adi='geneltoplam'";
                    yerY = kdvYer + (kdvYuk);
                    if (yerY > 0)
                    {
                        e.Graphics.DrawString(genelToplam.ToString("00,000.00").PadLeft(Convert.ToInt32(fatura_ust.Rows[0][11]), '*'), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yerY);
                        uzunluk = genelToplam.ToString("#,##0.00").Length;
                        str = "";
                        for (int s = 0; s < Convert.ToInt32(fatura_ust.Rows[0][11]) - uzunluk; s++)
                        {
                            str = str + "*";
                        }
                        e.Graphics.DrawString(genelToplam.ToString("00,000.00").PadLeft(Convert.ToInt32(fatura_ust.Rows[0][11]), '*').Substring(0, Convert.ToInt32(fatura_ust.Rows[0][11]) - uzunluk), font, beyaz, xKoor(Convert.ToSingle(gerekli[0][3])), yerY);
                    }
                    else
                    {
                        e.Graphics.DrawString(genelToplam.ToString("00,000.00").PadLeft(Convert.ToInt32(fatura_ust.Rows[0][11]), '*'), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));
                        uzunluk = genelToplam.ToString("#,##0.00").Length;
                        str = "";
                        for (int s = 0; s < Convert.ToInt32(fatura_ust.Rows[0][11]) - uzunluk; s++)
                        {
                            str = str + "*";
                        }
                        e.Graphics.DrawString(genelToplam.ToString("00,000.00").PadLeft(Convert.ToInt32(fatura_ust.Rows[0][11]), '*').Substring(0, Convert.ToInt32(fatura_ust.Rows[0][11]) - uzunluk), font, beyaz, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));
                    }
                }
                catch
                { }
            }

            Single yukseklik = 0;
            int a;
            float b;
            float sayac = 0;
            float deg = 0;
            float nkl = 0;
            for (int ss = 0; ss < fatura_sayisi; ss++)
            {
                if (fatura_sayisi == 1 && satirsayisi() == 0.1F)
                {
                    sayac = listMasaUrun.Items.Count * ss;
                }
                else
                {
                    //sayac=satirsayisi()*ss;
                    if (ftr_syf_no < 2)
                    {
                        sayac = satirsayisi() * ss;
                    }
                    else
                    {
                        //sayac=satirsayisi()+(ss-1);
                        //	sayac=(satirsayisi()-1)*(ss);
                        sayac = (satirsayisi() * (ss)) - (ftr_syf_no - 1);
                    }
                }
                if (ftr_syf_no == ss)
                {
                    if (fatura_sayisi == 1 && satirsayisi() == 0.1F)
                    {
                        deg = listMasaUrun.Items.Count;
                    }
                    else
                    {
                        //	deg=satirsayisi()+sayac;
                        if (ftr_syf_no < 1)
                        {
                            deg = satirsayisi() + sayac;
                        }
                        else
                        {
                            deg = (satirsayisi() - 1) + sayac;
                        }
                    }
                    int urun_sayac = 0;
                    bool nkl_yazildi = false;
                    for (int i = Convert.ToInt32(sayac); i < deg; i++)  //				for (int i=0;i<tablo_urun.Rows.Count;i++)
                    {
                        try
                        {
                            #region alt işlem
                            //							dataSet2.ReadXml("c:/resim.xml",XmlReadMode.ReadSchema);
                            //if (chkIrsaliyeli.Checked == true)
                            //{
                            //    //dataSet2.ReadXml("c:/resim3.xml",XmlReadMode.ReadSchema);
                            //    dataSet2.ReadXml("c:/ResisRaporlar/irsaliyeliFaturaTasarim.xml", XmlReadMode.ReadSchema);
                            //}
                            //else
                            //{
                                //dataSet2.ReadXml("c:/resim.xml",XmlReadMode.ReadSchema);
                                dataSet2.ReadXml("c:/ResisRaporlar/faturaTasarim.xml", XmlReadMode.ReadSchema);
                            //}
                            gerekli.Table = dataSet2.Tables["fatura_alt"];
                            gerekli.RowFilter = "alan_adi='urunadi'";
                            yukseklik = Convert.ToSingle(gerekli[0][6]) * 2;
                            b = yKoor(Convert.ToSingle(gerekli[0][4]));
                            a = Convert.ToInt32((sayi - b) / yukseklik);

                            #region Nakil yekün
                            if (ftr_syf_no != 0)
                            {
                                if (nkl_yazildi == false)
                                {
                                    nkl_yazildi = true;
                                    nkl = yukseklik;
                                    gerekli.RowFilter = "alan_adi='tutar'";
                                    nkl_x = xKoor(Convert.ToSingle(gerekli[0][3]));
                                    gerekli.RowFilter = "alan_adi='urunadi'";
                                    yerY = Convert.ToSingle(yKoor(Convert.ToSingle(gerekli[0][4])) + ((Convert.ToSingle(gerekli[0][6]) * 2) * Convert.ToSingle(urun_sayac)));
                                    e.Graphics.DrawString("Nakil Yekün :", font, siyah, 50, yerY);
                                    e.Graphics.DrawString(nakleden.ToString("00,000.00"), font, siyah, nkl_x, yerY);
                                    uzunluk = nakleden.ToString("#,##0.00").Length;
                                    str = "";
                                    for (int s = 0; s < Convert.ToInt32(fatura_ust.Rows[0][11]) - uzunluk; s++)
                                    {
                                        str = str + "*";
                                    }
                                    e.Graphics.DrawString(nakleden.ToString("00,000.00").PadLeft(Convert.ToInt32(fatura_ust.Rows[0][11]), '*').Substring(0, Convert.ToInt32(fatura_ust.Rows[0][11]) - uzunluk), font, beyaz, nkl_x, yerY);
                                }
                            }
                            else
                            {
                                nkl = 0;
                            }
                            #endregion
                            gerekli.RowFilter = "alan_adi='urunadi'";
                            if (yKoor(Convert.ToSingle(gerekli[0][4])) > 0)
                            {
                                yerY = Convert.ToSingle(yKoor(Convert.ToSingle(gerekli[0][4])) + ((Convert.ToSingle(gerekli[0][6]) * 2) * Convert.ToSingle(urun_sayac))) + nkl;
                                e.Graphics.DrawString(tblAlt.Rows[i][1].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yerY);
                            }

                            gerekli.RowFilter = "alan_adi='urunkod'";
                            if (yKoor(Convert.ToSingle(gerekli[0][4])) > 0)
                            {
                                yerY = Convert.ToSingle(yKoor(Convert.ToSingle(gerekli[0][4])) + (yukseklik * Convert.ToSingle(urun_sayac))) + nkl;
                                e.Graphics.DrawString(tblAlt.Rows[i][0].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yerY);
                            }
                            gerekli.RowFilter = "alan_adi='miktar'";
                            if (yKoor(Convert.ToSingle(gerekli[0][4])) > 0)
                            {
                                yerY = Convert.ToSingle(yKoor(Convert.ToSingle(gerekli[0][4])) + (yukseklik * Convert.ToSingle(urun_sayac))) + nkl;
                                e.Graphics.DrawString(tblAlt.Rows[i][2].ToString().PadLeft(Convert.ToInt32(fatura_ust.Rows[0][12]), '*'), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yerY);
                                uzunluk = tblAlt.Rows[i][2].ToString().Length;
                                str = "";
                                for (int s = 0; s < Convert.ToInt32(fatura_ust.Rows[0][12]) - uzunluk; s++)
                                {
                                    str = str + "*";
                                }
                                e.Graphics.DrawString(str, font, beyaz, xKoor(Convert.ToSingle(gerekli[0][3])), yerY);
                            }
                            gerekli.RowFilter = "alan_adi='birim'";
                            if (yKoor(Convert.ToSingle(gerekli[0][4])) > 0)
                            {
                                yerY = Convert.ToSingle(yKoor(Convert.ToSingle(gerekli[0][4])) + (yukseklik * Convert.ToSingle(urun_sayac))) + nkl;
                                e.Graphics.DrawString(tblAlt.Rows[i][3].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yerY);
                            }
                            gerekli.RowFilter = "alan_adi='kdv'";
                            if (yKoor(Convert.ToSingle(gerekli[0][4])) > 0)
                            {
                                yerY = Convert.ToSingle(yKoor(Convert.ToSingle(gerekli[0][4])) + (yukseklik * Convert.ToSingle(urun_sayac))) + nkl;
                                e.Graphics.DrawString(tblAlt.Rows[i][4].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yerY);
                            }

                            gerekli.RowFilter = "alan_adi='isk1'";
                            if (yKoor(Convert.ToSingle(gerekli[0][4])) > 0)
                            {
                                yerY = Convert.ToSingle(yKoor(Convert.ToSingle(gerekli[0][4])) + (yukseklik * Convert.ToSingle(urun_sayac))) + nkl;
                                e.Graphics.DrawString(tblAlt.Rows[i][7].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yerY);
                            }
                            gerekli.RowFilter = "alan_adi='isk2'";
                            if (yKoor(Convert.ToSingle(gerekli[0][4])) > 0)
                            {
                                yerY = Convert.ToSingle(yKoor(Convert.ToSingle(gerekli[0][4])) + (yukseklik * Convert.ToSingle(urun_sayac))) + nkl;
                                e.Graphics.DrawString(tblAlt.Rows[i][8].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yerY);
                            }

                            gerekli.RowFilter = "alan_adi='isk3'";
                            if (yKoor(Convert.ToSingle(gerekli[0][4])) > 0)
                            {
                                yerY = Convert.ToSingle(yKoor(Convert.ToSingle(gerekli[0][4])) + (yukseklik * Convert.ToSingle(urun_sayac))) + nkl;
                                e.Graphics.DrawString(tblAlt.Rows[i][9].ToString(), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yerY);
                            }
                            gerekli.RowFilter = "alan_adi='birimfiyati'";
                            if (yKoor(Convert.ToSingle(gerekli[0][4])) > 0)
                            {
                                yerY = Convert.ToSingle(yKoor(Convert.ToSingle(gerekli[0][4])) + (yukseklik * Convert.ToSingle(urun_sayac))) + nkl;
                                e.Graphics.DrawString(Convert.ToDouble(tblAlt.Rows[i][5]).ToString("00,000.00").PadLeft(Convert.ToInt32(fatura_ust.Rows[0][11]), '*'), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yerY);
                                uzunluk = Convert.ToDouble(tblAlt.Rows[i][5]).ToString("#,##0.00").Length;
                                str = "";
                                for (int s = 0; s < Convert.ToInt32(fatura_ust.Rows[0][11]) - uzunluk; s++)
                                {
                                    str = str + "*";
                                }
                                e.Graphics.DrawString(Convert.ToDouble(tblAlt.Rows[i][5]).ToString("00,000.00").PadLeft(Convert.ToInt32(fatura_ust.Rows[0][11]), '*').Substring(0, Convert.ToInt32(fatura_ust.Rows[0][11]) - uzunluk), font, beyaz, xKoor(Convert.ToSingle(gerekli[0][3])), yerY);
                            }
                            gerekli.RowFilter = "alan_adi='tutar'";
                            if (yKoor(Convert.ToSingle(gerekli[0][4])) > 0)
                            {
                                yerY = Convert.ToSingle(yKoor(Convert.ToSingle(gerekli[0][4])) + (yukseklik * Convert.ToSingle(urun_sayac))) + nkl;
                                e.Graphics.DrawString(Convert.ToDouble(tblAlt.Rows[i][6]).ToString("00,000.00").PadLeft(Convert.ToInt32(fatura_ust.Rows[0][11]), '*'), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yerY);
                                uzunluk = Convert.ToDouble(tblAlt.Rows[i][6]).ToString("#,##0.00").Length;
                                str = "";
                                for (int s = 0; s < Convert.ToInt32(fatura_ust.Rows[0][11]) - uzunluk; s++)
                                {
                                    str = str + "*";
                                }
                                e.Graphics.DrawString(Convert.ToDouble(tblAlt.Rows[i][6]).ToString("00,000.00").PadLeft(Convert.ToInt32(fatura_ust.Rows[0][11]), '*').Substring(0, Convert.ToInt32(fatura_ust.Rows[0][11]) - uzunluk), font, beyaz, xKoor(Convert.ToSingle(gerekli[0][3])), yerY);
                                if (ftr_syf_no == 0)
                                {
                                    syf_ara_toplam = syf_ara_toplam + Convert.ToDouble(tblAlt.Rows[i][6]);// sayfa aratoplamı
                                }
                            }
                            #endregion
                        }
                        catch
                        { }
                        urun_sayac++;
                    }
                    #region Sayfa Ara Toplamı
                    if (fatura_sayisi != (ftr_syf_no + 1))
                    {
                        try
                        {
                            gerekli.RowFilter = "alan_adi='araToplam'";
                            e.Graphics.DrawString(syf_ara_toplam.ToString("00,000.00").PadLeft(Convert.ToInt32(fatura_ust.Rows[0][11]), '*'), font, siyah, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));
                            uzunluk = syf_ara_toplam.ToString("#,##0.00").Length;
                            str = "";
                            for (int s = 0; s < Convert.ToInt32(fatura_ust.Rows[0][11]) - uzunluk; s++)
                            {
                                str = str + "*";
                            }
                            e.Graphics.DrawString(syf_ara_toplam.ToString("00,000.00").PadLeft(Convert.ToInt32(fatura_ust.Rows[0][11]), '*').Substring(0, Convert.ToInt32(fatura_ust.Rows[0][11]) - uzunluk), font, beyaz, xKoor(Convert.ToSingle(gerekli[0][3])), yKoor(Convert.ToSingle(gerekli[0][4])));
                            nakleden = syf_ara_toplam;
                        }
                        catch
                        { }
                    }
                    if (fatura_sayisi == (ftr_syf_no + 1))
                    {
                        syf_ara_toplam = 0;
                    }
                    #endregion
                }
            }
            #endregion
        }

        private string HappyHour(string urunid)
        {
            string dogru="0";
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select tbl_happy_hour_alt_urun_tutar as fiyat from tbl_happy_hour_ust,tbl_happy_hour_alt " +
                "where tbl_happy_hour_ust_id=tbl_happy_hour_alt_ust_id " +
                "and ( getdate() between tbl_happy_hour_bas and tbl_happy_hour_bit )"+
                "and ("+
                "convert(datetime,str(datepart(hour,getdate()),2) + ':' + str(datepart(minute,getdate()),2) + ':' + str(datepart(second,getdate()),2))"+
                " between "+
                "convert(datetime,str(datepart(hour,tbl_happy_hour_bas),2) + ':' + str(datepart(minute,tbl_happy_hour_bas),2) + ':' + str(datepart(second,tbl_happy_hour_bas),2))"+
                " and "+
                "convert(datetime,str(datepart(hour,tbl_happy_hour_bit),2) + ':' + str(datepart(minute,tbl_happy_hour_bit),2) + ':' + str(datepart(second,tbl_happy_hour_bit),2)))"+
                                "and tbl_happy_hour_ust_durum='1' and substring(tbl_happy_hour_alt_islem_tip,2,1)='1' " +
                "and tbl_happy_hour_alt_urun_id='" + urunid + "'";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            if (dr.Read())
            {
                dogru="1";
            }
            return dogru;
        }



        private void KdvTblOlusturfatura()
        {
            kdv_tbl.Clear();
            for (int y = 1; y <= 100; y++)
            {
                DataRow satir = kdv_tbl.NewRow();
                satir[0] = y.ToString();
                satir[1] = "0";
                satir[2] = "0";
                kdv_tbl.Rows.Add(satir);
            }

            for (int s = 0; s < lstfatura.Items.Count; s++)
            {
                string kdvurunid = lstfatura.Items[s].SubItems[4].Text.ToString();
                //KDVDahil(kdvurunid);
                int index = 1000;
                ////if (kdvdahildir == "0")
                ////{

                for (int y = 0; y < kdv_tbl.Rows.Count; y++)
                {
                    if (lstfatura.Items[s].SubItems[4].Text == kdv_tbl.Rows[y][0].ToString())
                    {
                        index = y;
                        break;
                    }
                }
                if (index != 1000)
                {
                    //string kontrolHappy = HappyHour(listMasaUrun.Items[s].SubItems[0].Text.ToString());
                    double tutar = 0;
                    //if (kontrolHappy == "0")
                    //{
                    //    tutar = Convert.ToDouble(listMasaUrun.Items[s].SubItems[6].Text) * indirimkalanoran / 100;

                    //}
                    //else
                    //{
                    string indirimli = "0";// indirimvarmi(listMasaUrun.Items[s].SubItems[0].Text.ToString());
                    //////if (indirimli == "1")
                    //////{
                    //////    tutar = (Convert.ToDouble(listMasaUrun.Items[s].SubItems[5].Text) - (Convert.ToDouble(listMasaUrun.Items[s].SubItems[5].Text) / 100 * indirimorani));
                    //////}
                    //////else
                    //////{
                    tutar =(Convert.ToDouble(lstfatura.Items[s].SubItems[2].Text) / ((Convert.ToDouble(lstfatura.Items[s].SubItems[4].Text) / 100) + 1));//// Convert.ToDouble(lstfatura.Items[s].SubItems[2].Text);
                  //  }
                    //}
                    kdv_tbl.Rows[index][1] = Convert.ToDouble(kdv_tbl.Rows[index][1]) + tutar;
                    double kdvTutar = 0;
                    ////if (indirimli == "1")
                    ////{
                    ////    kdvTutar = tutar - (tutar / Convert.ToDouble("1.0" + listMasaUrun.Items[s].SubItems[11].Text));//Convert.ToDouble(listMasaUrun.Items[s].SubItems[6].Text) - tutar;
                    ////}
                    ////else
                    ////{
                    kdvTutar = (Convert.ToDouble(lstfatura.Items[s].SubItems[2].Text))-(Convert.ToDouble(lstfatura.Items[s].SubItems[2].Text) / ((Convert.ToDouble(lstfatura.Items[s].SubItems[4].Text) / 100) + 1));
                    ////}
                    string kontrolkdvv = kdvTutar.ToString("0.#0");
                    double isliKdvTutar = Convert.ToDouble(kontrolkdvv);
                    kdv_tbl.Rows[index][2] = Convert.ToDouble(kdv_tbl.Rows[index][2]) + isliKdvTutar;

                }

                ////}
                //////else
                //////{

                //////    for (int y = 0; y < kdv_tbl.Rows.Count; y++)
                //////    {
                //////        if (listMasaUrun.Items[s].SubItems[11].Text == kdv_tbl.Rows[y][0].ToString())
                //////        {
                //////            index = y;
                //////            break;
                //////        }
                //////    }
                //////    if (index != 1000)
                //////    {
                //////        double tutar = Convert.ToDouble(listMasaUrun.Items[s].SubItems[6].Text);
                //////        kdv_tbl.Rows[index][1] =0 + tutar;
                //////        double kdvTutar = tutar * 0 / 100;
                //////        kdv_tbl.Rows[index][2] = Convert.ToDouble(kdv_tbl.Rows[index][2]) + kdvTutar;
                //////    }
                //////}
            }

            for (int s = kdv_tbl.Rows.Count - 1; s >= 0; s--)
            {
                if (kdv_tbl.Rows[s]["kdv_tutar"].ToString() == "0")
                {
                    kdv_tbl.Rows.RemoveAt(s);
                }
            }
            kdv_tbl.AcceptChanges();
        }




        private void KdvTblOlustur()
        {
            kdv_tbl.Clear();
            for (int y = 1; y <= 100; y++)
            {
                DataRow satir = kdv_tbl.NewRow();
                satir[0] = y.ToString();
                satir[1] = "0";
                satir[2] = "0";
                kdv_tbl.Rows.Add(satir);
            }
            
            for (int s = 0; s < listMasaUrun.Items.Count; s++)
            {
                string kdvurunid = listMasaUrun.Items[s].SubItems[9].Text.ToString();
                KDVDahil(kdvurunid);
                int index = 1000;
                ////if (kdvdahildir == "0")
                ////{
                    
                    for (int y = 0; y < kdv_tbl.Rows.Count; y++)
                    {
                        if (listMasaUrun.Items[s].SubItems[11].Text == kdv_tbl.Rows[y][0].ToString())
                        {
                            index = y;
                            break;
                        }
                    }
                    if (index != 1000)
                    {
                        //string kontrolHappy = HappyHour(listMasaUrun.Items[s].SubItems[0].Text.ToString());
                        double tutar=0;
                        //if (kontrolHappy == "0")
                        //{
                        //    tutar = Convert.ToDouble(listMasaUrun.Items[s].SubItems[6].Text) * indirimkalanoran / 100;

                        //}
                        //else
                        //{
                        string indirimli = indirimvarmi(listMasaUrun.Items[s].SubItems[0].Text.ToString());
                        if (indirimli == "1")
                        {
                            tutar = (Convert.ToDouble(listMasaUrun.Items[s].SubItems[5].Text)-(Convert.ToDouble(listMasaUrun.Items[s].SubItems[5].Text)/100*indirimorani));
                        }
                        else
                        {
                        tutar = Convert.ToDouble(listMasaUrun.Items[s].SubItems[5].Text);
                        }
                        //}
                        kdv_tbl.Rows[index][1] = Convert.ToDouble(kdv_tbl.Rows[index][1]) + tutar;
                        double kdvTutar = 0;
                        if (indirimli == "1")
                        {
                            kdvTutar = tutar - (tutar / Convert.ToDouble("1.0" + listMasaUrun.Items[s].SubItems[11].Text));//Convert.ToDouble(listMasaUrun.Items[s].SubItems[6].Text) - tutar;
                        }
                        else
                        {
                            kdvTutar = tutar - (tutar / Convert.ToDouble("1.0" + listMasaUrun.Items[s].SubItems[11].Text));
                        }
                        string kontrolkdvv = kdvTutar.ToString("0.#0");
                        double isliKdvTutar = Convert.ToDouble(kontrolkdvv);
                        kdv_tbl.Rows[index][2] = Convert.ToDouble(kdv_tbl.Rows[index][2]) + isliKdvTutar;
                       
                    }
                    
                ////}
                //////else
                //////{

                //////    for (int y = 0; y < kdv_tbl.Rows.Count; y++)
                //////    {
                //////        if (listMasaUrun.Items[s].SubItems[11].Text == kdv_tbl.Rows[y][0].ToString())
                //////        {
                //////            index = y;
                //////            break;
                //////        }
                //////    }
                //////    if (index != 1000)
                //////    {
                //////        double tutar = Convert.ToDouble(listMasaUrun.Items[s].SubItems[6].Text);
                //////        kdv_tbl.Rows[index][1] =0 + tutar;
                //////        double kdvTutar = tutar * 0 / 100;
                //////        kdv_tbl.Rows[index][2] = Convert.ToDouble(kdv_tbl.Rows[index][2]) + kdvTutar;
                //////    }
                //////}
            }

            for (int s = kdv_tbl.Rows.Count-1; s >= 0; s--)
            {
                if (kdv_tbl.Rows[s]["kdv_tutar"].ToString() == "0")
                {
                    kdv_tbl.Rows.RemoveAt(s);
                }
            }
            kdv_tbl.AcceptChanges();
        }

        private string indirimvarmi(string UrunIdd)
        {
            string sonucIndirim= "0";
            try
            {
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "select sip_detay_indirim_tutar from sip_detay_tbl where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
                SqlDataReader drind = sqlCmd.ExecuteReader();
                if (drind.Read())
                {
                    string indirimi = drind["sip_detay_indirim_tutar"].ToString();
                    if (indirimi == "0.00000")
                    {

                    }
                    else
                    {
                        sonucIndirim = "1";
                    }
                }
                sqlCon.Close();
                return sonucIndirim;
            }
            catch 
            {
                return sonucIndirim;
            }
        }

        private void KDVDahil(string urunid)
        {
            string kontrolkdv = "";
            if (sqlCon.State==ConnectionState.Open)
            {
                sqlCon.Close();    
            }
            sqlCon.Open();
            sqlCmd.CommandText = "select stk_krt_kdv_durum_no from stk_krt_tbl where stk_krt_id='"+urunid+"'";
            SqlDataReader kdvReader = sqlCmd.ExecuteReader();
            if (kdvReader.Read())
            {
                kontrolkdv = kdvReader["stk_krt_kdv_durum_no"].ToString();
                if (kontrolkdv=="1"||kontrolkdv == "3")
                {
                    kdvdahildir = "1";
                }
              
                else
                {
                    kdvdahildir = "0";
                }
            }
            
           
            sqlCon.Close();
        }
        private void EvrakVeSeriNoBul()
        {
            if (kontrollu == "0")
            {
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "select ftr_st_id from ftr_st_tbl where ftr_st_tur='H' order by ftr_st_id asc";
                SqlDataReader myDrKayit = sqlCmd.ExecuteReader();
                if (myDrKayit.HasRows == false)
                {
                    evrakNo = "FH1";
                    seriHarf = "A";
                    seriNo = "1";
                }
                else
                {
                    #region En son girilen kayıdın id sini alıp bir artırma ve label a atma
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCmd.CommandText = "select max(ftr_st_id)as buyuk from ftr_st_tbl";
                    SqlDataReader myDrId = sqlCmd.ExecuteReader();
                    if (myDrId.Read())
                    {
                        int yeni_id;
                        yeni_id = Convert.ToInt32(myDrId["buyuk"]) + 1;

                        faturaId = yeni_id.ToString();
                    }
                    sqlCon.Close();
                    #endregion
                    #region seri harf ve no
                    try
                    {
                        if (frmAnaForm.konfeksiyon == "1")
                        {
                            try
                            {
                                string faturano = "";
                                sqlCon.Close();
                                sqlCon.Open();		// evrak no
                                sqlCmd.CommandText = "select ftr_st_evrak_no as evrakbilgi from ftr_st_tbl where ftr_st_tur='H' order by ftr_st_id desc";
                                SqlDataReader myDr2 = sqlCmd.ExecuteReader();
                                if (myDr2.Read())
                                {
                                    faturano = myDr2["evrakbilgi"].ToString();

                                    string alphabet = String.Empty;
                                    string digit = String.Empty;

                                    Match regexMatch = Regex.Match(faturano, "\\d");
                                    if (regexMatch.Success) //Found numeric part in the coverage string
                                    {
                                        int digitStartIndex = regexMatch.Index; //Get the index where the numeric digit found
                                        alphabet = faturano.Substring(0, digitStartIndex);
                                        digit = faturano.Substring(digitStartIndex);
                                    }
                                    int evraksayisi = Convert.ToInt32(digit) + 1;
                                    string evrakbilgisi = alphabet + evraksayisi.ToString("000");
                                    txtFaturaNo.Text = evrakbilgisi;
                                    evrakNo = evrakbilgisi;
                                    if (alphabet == "FH")
                                    {
                                        frmHataMesaji frm = new frmHataMesaji();
                                        frm.lblsatir1.Text = Convert.ToString(Dil.MetinCevir("Lütfen Fatura Numarasını Kontrol Ediniz."));
                                        frm.lblsatir2.Text = Convert.ToString(Dil.MetinCevir("Numara Doğru Degil ise Düzeltiniz."));
                                        frm.btnKapat.Visible = true;
                                        frm.btnNo.Visible = false;
                                        frm.btnYes.Visible = false;
                                        txtFaturaNo.Focus();
                                        frm.ShowDialog();
                                    }
                                }
                            }
                            catch
                            {
                                evrakNo = "A1";
                                frmHataMesaji frm = new frmHataMesaji();
                                frm.lblsatir1.Text = Convert.ToString(Dil.MetinCevir("Lütfen Fatura Numarasını Kontrol Ediniz."));
                                frm.lblsatir2.Text = Convert.ToString(Dil.MetinCevir("Fatura Numara Doğru Degil ise Düzeltiniz."));
                                frm.btnKapat.Visible = true;
                                frm.btnNo.Visible = false;
                                frm.btnYes.Visible = false;
                                txtFaturaNo.Focus();
                                frm.ShowDialog();
                            }
                            sqlCon.Close();
                        }
                        else
                        {
                            int evrak_sayisi = 0;
                            string evrak = "";
                            #region evrak no ve matbu noyu 1 artır ve matbu harfi getir
                            sqlCon.Close();
                            sqlCon.Open();		// evrak no
                            sqlCmd.CommandText = "select max(ftr_st_id)as sayi from ftr_st_tbl where ftr_st_tur='H'";
                            SqlDataReader myDr = sqlCmd.ExecuteReader();

                            if (myDr.Read())
                            {
                                int buyuk_evrak = Convert.ToInt32(myDr["sayi"].ToString());
                                sqlCon.Close();
                                sqlCon.Open();
                                sqlCmd.CommandText = "select ftr_st_evrak_no from ftr_st_tbl where ftr_st_id=" + buyuk_evrak;
                                SqlDataReader myDr2 = sqlCmd.ExecuteReader();
                                if (myDr2.Read())
                                {
                                    evrak = myDr2["ftr_st_evrak_no"].ToString();
                                }
                                evrak_sayisi = Convert.ToInt32(evrak.Remove(0, 2));
                                evrak_sayisi++;
                            }

                            sqlCon.Close();
                            bool ayni = false;

                            do
                            {
                                evrak = "FH" + evrak_sayisi;

                                sqlCon.Open();
                                sqlCmd.CommandText = "select ftr_st_evrak_no from ftr_st_tbl where ftr_st_evrak_no='" + evrak + "'";
                                SqlDataReader myDr3 = sqlCmd.ExecuteReader();
                                if (myDr3.Read())
                                {
                                    evrak_sayisi++;

                                    ayni = true;
                                }
                                else
                                {
                                    evrakNo = evrak;
                                    txtFaturaNo.Text = evrakNo;
                                    break;
                                }
                                sqlCon.Close();
                            }
                            while (ayni == true);
                            #endregion
                        }
                    }
                    catch
                    {
                    }
                    #endregion
                }
            }
        }

        private void frmFatura_Load(object sender, EventArgs e)
        {
            sqlCon.ConnectionString = baglanti.adres2();
            Kutuphane.TumKontrolleriCevir(this.Controls);
            MasaUrunDoldur();
            kontrollu = "0";
            EvrakVeSeriNoBul();
            txtFaturaNo.Text = evrakNo.ToString();
            kategori_yukle();
        }

        private double araToplamBul()
        {
            double araToplam = 0;
            
            if (indirimorani> 0)
            {
                for (int s = 0; s < listMasaUrun.Items.Count; s++)
                {
                    araToplam = araToplam + Convert.ToDouble(listMasaUrun.Items[s].SubItems[5].Text);
                }
            }
            else
            {
                for (int s = 0; s < listMasaUrun.Items.Count; s++)
                {
                    araToplam = araToplam + Convert.ToDouble(listMasaUrun.Items[s].SubItems[5].Text);
                }
            }
            //IndirimOranTutar();
            //kdvsizToplamBul();
            kdvToplamBul();
            araToplam = araToplam;// -kdvsizToplam;
            return araToplam;
        }


        private double araToplamfatura()
        {
            double araToplam = 0;

            if (indirimorani > 0)
            {
                for (int s = 0; s < lstfatura.Items.Count; s++)
                {
                    araToplam = araToplam + (Convert.ToDouble(lstfatura.Items[s].SubItems[2].Text) / ((Convert.ToDouble(lstfatura.Items[s].SubItems[4].Text)/100)+1));
                }
            }
            else
            {
                for (int s = 0; s < lstfatura.Items.Count; s++)
                {
                    //araToplam = araToplam + Convert.ToDouble(lstfatura.Items[s].SubItems[2].Text);

                    araToplam = araToplam +  (Convert.ToDouble(lstfatura.Items[s].SubItems[2].Text) / ((Convert.ToDouble(lstfatura.Items[s].SubItems[4].Text) / 100) + 1));
                }
            }
            //IndirimOranTutar();
            //kdvsizToplamBul();
            kdvToplamBulfatura();
            araToplam = araToplam;// -kdvsizToplam;
            return araToplam;
        }





        private double netToplamBul()
        {
            double netToplam = 0;
            for (int s = 0; s < listMasaUrun.Items.Count; s++)
            {
                netToplam = netToplam + Convert.ToDouble(listMasaUrun.Items[s].SubItems[5].Text);
            }
            //IndirimOranTutar();
            //kdvsizToplamBul();
            //kdvToplamBul();
            netToplam = netToplam;// -kdvsizToplam;
            return netToplam;
        }

        private double netToplamBulfatura()
        {
            double netToplam = 0;
            for (int s = 0; s < lstfatura.Items.Count; s++)
            {
                netToplam = netToplam + Convert.ToDouble(lstfatura.Items[s].SubItems[2].Text);
            }
            //IndirimOranTutar();
            //kdvsizToplamBul();
            //kdvToplamBul();
            netToplam = netToplam;// -kdvsizToplam;
            return netToplam;
        }

        private double kdvsizToplamBul()
        {
            double kdvToplam = 0;
            for (int s = 0; s < listMasaUrun.Items.Count; s++)
            {
                KDVDahil(listMasaUrun.Items[s].SubItems[9].Text);
                if (kdvdahildir == "1")
                {
                    double satirKdvTutar = (Convert.ToDouble(listMasaUrun.Items[s].SubItems[5].Text) / (Convert.ToDouble("1." + listMasaUrun.Items[s].SubItems[11].Text)) * Convert.ToDouble(listMasaUrun.Items[s].SubItems[11].Text)) / 100;//(tutar*kdv oran)/100 //* Convert.ToDouble(listMasaUrun.Items[s].SubItems[11].Text)) / 100;//(tutar*kdv oran)/100
                    kdvsizToplam = satirKdvTutar + kdvsizToplam;
                }
                else
                {
                    kdvsizToplam = kdvsizToplam;
                }

            }
            return kdvsizToplam;
        }
        private double kdvToplamBul()
        {
            IndirimOranTutar();
            double kdvToplam = 0;
            for (int s = 0; s < listMasaUrun.Items.Count; s++)
            {
                //KDVDahil(listMasaUrun.Items[s].SubItems[9].Text);
                //if (kdvdahildir == "0")
                //{
                    double satirKdvTutar = Convert.ToDouble(listMasaUrun.Items[s].SubItems[5].Text)-(Convert.ToDouble(listMasaUrun.Items[s].SubItems[5].Text)/ Convert.ToDouble("1.0"+listMasaUrun.Items[s].SubItems[11].Text));//(tutar*kdv oran)/100
                    //double satirKdvTutar = (Convert.ToDouble(listMasaUrun.Items[s].SubItems[5].Text) - Convert.ToDouble(listMasaUrun.Items[s].SubItems[6].Text));
                    string kdvs = satirKdvTutar.ToString("0.##");
                    kdvToplam = Convert.ToDouble(kdvs) + kdvToplam;
                //}
                //else
                //{
                //    kdvToplam = kdvToplam;
                //}
                
            }
            return kdvToplam;
        }

        private double kdvToplamBulfatura()
        {
            IndirimOranTutar();
            double kdvToplam = 0;
            for (int s = 0; s < lstfatura.Items.Count; s++)
            {
                //KDVDahil(listMasaUrun.Items[s].SubItems[9].Text);
                //if (kdvdahildir == "0")
                //{
                double satirKdvTutar = Convert.ToDouble(lstfatura.Items[s].SubItems[2].Text)- (Convert.ToDouble(lstfatura.Items[s].SubItems[2].Text) / ((Convert.ToDouble(lstfatura.Items[s].SubItems[4].Text) / 100) + 1));//Convert.ToDouble(lstfatura.Items[s].SubItems[2].Text) - (Convert.ToDouble(lstfatura.Items[s].SubItems[2].Text) / Convert.ToDouble("1.0" + lstfatura.Items[s].SubItems[4].Text));//(tutar*kdv oran)/100
                //double satirKdvTutar = (Convert.ToDouble(listMasaUrun.Items[s].SubItems[5].Text) - Convert.ToDouble(listMasaUrun.Items[s].SubItems[6].Text));
                string kdvs = satirKdvTutar.ToString("0.##");
                kdvToplam = Convert.ToDouble(kdvs) + kdvToplam;
                //}
                //else
                //{
                //    kdvToplam = kdvToplam;
                //}

            }
            return kdvToplam;
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbofaturabaslik_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtFaturaNo_TextChanged(object sender, EventArgs e)
        {
            kontrollu = "1";
        }

        private void btnekle_Click(object sender, EventArgs e)
        {
            if (cbofaturabaslik.Text.Length > 0)
            {
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "select * from stk_krt_tbl where stk_krt_id=@1";
                sqlCmd.Parameters.Clear();
                sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = liste_kategori[cbofaturabaslik.SelectedIndex - 1, 0];
                MySqlRdr = sqlCmd.ExecuteReader();
                if (MySqlRdr.Read())
                {



                    ListViewItem lvi = new ListViewItem(new string[]{
																	MySqlRdr["stk_krt_id"].ToString(),
                                                                    MySqlRdr["stk_krt_ad"].ToString(),
                                                                    txtfaturatutar.Deger,
                                                                    MySqlRdr["stk_krt_id"].ToString(),
                                                                    MySqlRdr["stk_krt_satis_kdv"].ToString(),
                                                                    MySqlRdr["stk_krt_brm_id_1"].ToString(),
                                                                    MySqlRdr["stk_krt_satis_fyt_brm_id"].ToString(),
                                                                    "",
																		
				}, -1);
                    lstfatura.Items.Add(lvi);



                }
            }
            else
            {
                MessageBox.Show("Ekleme yapmak için lütfen fatura başlığı seçiniz.", "Dikkat");
            }
            txtfaturatutar.Deger = "0";
        }

        private void btncikar_Click(object sender, EventArgs e)
        {
            if (lstfatura.SelectedItems.Count > 0)
            {
                lstfatura.Items.Remove(lstfatura.Items[lstfatura.SelectedItems[0].Index]);
            }
            else
            {
                MessageBox.Show("Çıkarma işlemi için lütfen kayıt seçiniz.","Dikkat");
            }
        }

    }
}
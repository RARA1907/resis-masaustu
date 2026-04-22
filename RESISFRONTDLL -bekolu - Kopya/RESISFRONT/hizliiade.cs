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
    public partial class hizliiade : Form
    {

         static SqlDataReader SqlRdr;
        public hizliiade()
        {
            InitializeComponent();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Close();
        }


        private void kasagider()
        {


            string kasa_id = baglanti.SqlSonucu("select kasa_tnm_id from kasa_tnm_tbl " +
                     "where kasa_tnm_satis_kasa='1' and kasa_tnm_durum='1'");

            sqlCon.Close();
            sqlCon.Open();

            sqlCmd.CommandText = "INSERT INTO kasa_hrkt_tbl(kasa_hrkt_kasa_tanim_id,kasa_hrkt_tarih,kasa_hrkt_saat,kasa_hrkt_tutar,kasa_hrkt_fyt_brm_id,kasa_hrkt_aciklama,kasa_hrkt_islem_turu,kasa_hrkt_islem_turu_id,kasa_hrkt_cari_id,kasa_hrkt_durum,kasa_hrkt_ayrinti_id) VALUES(@1,@2,@3,@4,@5,@6,@7,@8,@9,@10,@11)";
            sqlCmd.Parameters.Clear();
            sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = kasa_id;
            sqlCmd.Parameters.Add("@2", SqlDbType.DateTime).Value = DateTime.Now.ToString("yyyy-MM-dd");
            sqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = DateTime.Now.ToString("HH:mm:ss");
            sqlCmd.Parameters.Add("@4", SqlDbType.VarChar).Value = txtiade.Deger.Replace(",", "");
            sqlCmd.Parameters.Add("@5", SqlDbType.VarChar).Value = "1";
            sqlCmd.Parameters.Add("@6", SqlDbType.VarChar).Value ="Ürün İade Bedeli";
            sqlCmd.Parameters.Add("@7", SqlDbType.VarChar).Value = "Şirket Gideri";
            sqlCmd.Parameters.Add("@8", SqlDbType.VarChar).Value = "0";
            sqlCmd.Parameters.Add("@9", SqlDbType.VarChar).Value = "0";
            sqlCmd.Parameters.Add("@10", SqlDbType.VarChar).Value = "A";
            sqlCmd.Parameters.Add("@11", SqlDbType.VarChar).Value = "0";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();
            MessageBox.Show(Dil.MetinCevir("İade kayıdı yapıldı"), Dil.MetinCevir("BILGI"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void btnFatura_Click(object sender, EventArgs e)
        {
            if (listUrun.SelectedItems.Count > 0)
            {
                string birimid = "";


                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "select * from stk_krt_tbl where stk_krt_id=" + listUrun.SelectedItems[0].SubItems[7].Text;
                sqlCmd.Parameters.Clear();
                SqlRdr = sqlCmd.ExecuteReader();
                if (SqlRdr.Read())
                {
                    birimid = SqlRdr["stk_krt_brm_id_1"].ToString();
                }
                SqlRdr.Dispose();
                sqlCon.Close();

                string ust_id = "";
                baglanti.StokHareketUstKayitEkle(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0", "Satılan Mal İadesi", "1", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0", "0", "0");//stoğa ürün ekle
                ust_id = baglanti.son_id("stk_hrkt_ust_tbl", "stk_hrkt_ust_id");
                baglanti.StokHareketAltKayitEkle(ust_id, "0", listUrun.SelectedItems[0].SubItems[7].Text, listUrun.SelectedItems[0].SubItems[3].Text, birimid, listUrun.SelectedItems[0].SubItems[3].Text, "7", "0");//alt stok kaydı oluştur
              //  baglanti.sqlCumlesiYolla("delete from sip_temp_tbl where sip_temp_id='" + listUrun.SelectedItems[0].SubItems[0].Text + "'");//siptempden sil
               
                //if (chktutar.Checked)
                //{
                    kasagider();
               // }
                iadedoldur();

            }
            else
            {
                MessageBox.Show("İade Alınacak Ürünü Seçiniz", "Dikkat");
            }
        }
        private void hizliiade_Load(object sender, EventArgs e)
        {
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCon.ConnectionString = baglanti.adres2();
            

        }
        private void iadedoldur()
        {
            listUrun.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "SELECT stk_krt_ad, stk_krt_kod, sip_temp_miktar, sip_temp_tutar,sip_detay_acilis_tarih, sip_temp_ek_kayit_zaman, sip_temp_id,stk_krt_id " +
                               " FROM dbo.sip_temp_tbl INNER JOIN sip_detay_tbl ON sip_temp_adisyon_no = sip_detay_adisyon_no " +
                               " INNER JOIN stk_krt_tbl ON sip_temp_stk_krt_id =stk_krt_id where (sip_detay_acilis_tarih between @1 and @2) and stk_krt_barkod_1 like @3";
            sqlCmd.Parameters.Clear();
            sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = dtpilk.Value.ToString("yyyy-MM-dd");
            sqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = dtpson.Value.ToString("yyyy-MM-dd");
            sqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = txtbarkod.Text+"%";
            SqlDataAdapter myadpt = new SqlDataAdapter(sqlCmd);


            DataSet ds = new DataSet();
            myadpt.Fill(ds);
            DataRowCollection drc = ds.Tables[0].Rows;

            int sayi = drc.Count;
            int renk;
            int i = 0;
            if (sayi > 0)
            {
                foreach (DataRow dr in drc)
                {
                    string kap = "";
                    if (dr["sip_temp_ek_kayit_zaman"].ToString() == "0000-00-00 00:00:00" || dr["sip_temp_ek_kayit_zaman"].ToString() == "" || dr["sip_temp_ek_kayit_zaman"].ToString() == "00.00.0000 12:00:00 AM" || dr["sip_temp_ek_kayit_zaman"].ToString() == "1/1/0001 12:00:00 AM")
                        kap = "";
                    else
                        kap = DateTime.Parse(dr["sip_temp_ek_kayit_zaman"].ToString()).ToString("HH:mm:ss");
                    ListViewItem lvi = new ListViewItem(new string[]{

																		dr["sip_temp_id"].ToString(),
                                                                        dr["stk_krt_kod"].ToString(),
                                                                         dr["stk_krt_ad"].ToString(),
                                                                          dr["sip_temp_miktar"].ToString(),
                                                                          dr["sip_temp_tutar"].ToString(),
                                                                          DateTime.Parse(dr["sip_detay_acilis_tarih"].ToString()).ToString("HH:mm:ss"),
                                                                        DateTime.Parse(dr["sip_detay_acilis_tarih"].ToString()).ToString("dd.MM.yyyy"),
                                                                        dr["stk_krt_id"].ToString(),
                                                                     
					}, -1);
                    listUrun.Items.Add(lvi);

                    renk = listUrun.Items.Count - 1;
                    if (renk % 2 == 0)
                    {
                        listUrun.Items[renk].BackColor = System.Drawing.Color.Pink;
                    }
                    else
                    {
                        listUrun.Items[renk].BackColor = System.Drawing.Color.White;
                    }




                }

            }


        }

        private void btnHesapKapat_Click(object sender, EventArgs e)
        {
            iadedoldur();
        }

        private void listUrun_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listUrun_Click(object sender, EventArgs e)
        {
            if (listUrun.SelectedItems.Count > 0)
            {
                txtiade.Deger = listUrun.SelectedItems[0].SubItems[4].Text;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Collections;
using System.Runtime.InteropServices;
using System.Data.SqlClient;
using System.Windows.Forms;
using  MySql.Data.MySqlClient;


namespace RESISFRONT
{
    public class baglanti
    {
        public static string AnahtarDizin = "C:/ResisRaporlar/";
        public static string anah = "";
        public static string adres = "Data Source=192.168.1.6,1433;Network Library=DBMSSOCN;Initial Catalog=geriDonusum;User ID=sa;Password=123456;";
        public static string versiyon =  "1.9.9.145-YB";

        /// <summary>Adisyon yazdırmada ekstra_ad: ekstra_tablo kaydı yoksa tbl_ekstra_urun / id (frmEkOzellik ile uyumlu).</summary>
        public static string SqlEkstraEkleAdisyonFrom()
        {
            return "select e.*, COALESCE(et.ekstra_ad,tu.tbl_ekstra_urun_ozellik_ad,CAST(e.ekstra_ekle_ozellik_id AS nvarchar(32))) as ekstra_ad " +
                "from ekstra_ekle_tbl e " +
                "left join ekstra_tablo et on e.ekstra_ekle_ozellik_id=et.ekstra_id " +
                "outer apply (select top 1 tbl_ekstra_urun_ozellik_ad from tbl_ekstra_urun u " +
                "where u.tbl_ekstra_urun_ozellik_id=e.ekstra_ekle_ozellik_id) tu(tbl_ekstra_urun_ozellik_ad) ";
        }

        /// <summary>False iken adisyonda sip_detay genel özellik açıklaması yazdırılmaz (ekstra satırları etkilenmez).</summary>
        public static bool AdisyonYazdirmadaSipDetayOzellikAciklamasi = false;

        public static mycoon coon = new mycoon();
        public static string ConnStr = coon.connname;
        public static MySqlConnection MySqlConn = new MySqlConnection(ConnStr);
        public static MySqlCommand MySqlCmd = new MySqlCommand("", MySqlConn);
        public static string adres2()
        {
            DataSet dsetTablolar = new DataSet();
            //frmDepo ayar = new frmDepo();
            try
            {
                //BELİRTİLEN ADRESTEKİ DOSYAYI OKUYUP TABLOYA YAZMAYA ÇALIŞ
                dsetTablolar.ReadXml("C:/ResisRaporlar/ResisAg.xml");
            }
            catch
            {
                //OKUYAMADIYSA DOSYA YOK DEMEKTİR. İLK AYARLAR YAPILMAMIŞ. AĞ YAPILANDIRMA EKRANINI ÇAĞIR
                frmHataMesaji frm = new frmHataMesaji();
                frm.lblsatir1.Text = Dil.MetinCevir("İlk ayarlar yapılmamış.");
                frm.lblsatir2.Text = Dil.MetinCevir("Lütfen Arka Yüzden Bağlantı Bilgilerini Giriniz.");
                frm.lblsatir3.Text = "";
                frm.btnKapat.Visible = true;
                frm.btnNo.Visible = false;
                frm.btnYes.Visible = false;
                frm.ShowDialog();
                
                //MessageBox.Show("İlk ayarlar yapılmamış. Lütfen arka yüzden bağlantı bilgilerini yazıp kayıt edin.");
                ////frmAgAyar ayar2 = new frmAgAyar();
                ////a = ayar2.ShowDialog();
                ////if (a == DialogResult.OK)
                ////{
                ////    //BİLGİLER GİRİLİP KAYDETE BASILDIYSA
                ////    ayar.tblAg.Clear();
                ////    ayar.dsetTablolar.ReadXml("C:/ResisRaporlar/ResisAg.xml");
                ////   // adres = "server=" + ayar.tblAg.Rows[0][0].ToString() + ";user id=" + ayar.tblAg.Rows[0][1].ToString() + ";password=" + ayar.tblAg.Rows[0][2].ToString() + ";database=" + ayar.tblAg.Rows[0][3].ToString();
                ////    adres = "Data Source=" + ayar.tblAg.Rows[0][0].ToString() +
                ////      "," + ayar.tblAg.Rows[0][4].ToString() + ";" +
                ////        "Network Library=DBMSSOCN;" +
                ////        "Initial Catalog=" + ayar.tblAg.Rows[0][3].ToString() + ";" +
                ////        "User ID=" + ayar.tblAg.Rows[0][1].ToString() + ";" +
                ////        "Password=" + ayar.tblAg.Rows[0][2].ToString();
                ////    baglanti.adres = adres;
                ////    return adres;

                ////}
                ////if (a == DialogResult.No)
                ////{
                ////    Application.Exit();
                ////    return "";
                ////}
                ////if (a == DialogResult.Cancel)
                ////{
                ////    return baglanti.adres;
                ////}
                ////if (a == DialogResult.Ignore)
                ////{
                ////    baglanti.adres2();
                ////    return baglanti.adres;
                ////}

            }		
            SqlConnection baglantiMuhasebe = new SqlConnection();
            string adress = "";
            try
            {
                adress = "Data Source=" + dsetTablolar.Tables[0].Rows[0][0].ToString() +
                      "," + dsetTablolar.Tables[0].Rows[0][4].ToString() + ";" +
                        "Network Library=DBMSSOCN;" +
                        "Initial Catalog=" + dsetTablolar.Tables[0].Rows[0][3].ToString() + ";" +
                        "User ID=" + dsetTablolar.Tables[0].Rows[0][1].ToString() + ";" +
                        "Password=" + dsetTablolar.Tables[0].Rows[0][2].ToString();
                baglanti.adres = adress;
            }
            catch
            {
                frmHataMesaji frm = new frmHataMesaji();
                frm.lblsatir1.Text = Dil.MetinCevir("Server ile Bağlantı Kurulamıyor.");
                frm.lblsatir2.Text = Dil.MetinCevir("Lütfen Ayarlarınızı Kontrol Ettikten Sonra");
                frm.lblsatir3.Text = Dil.MetinCevir(" Tekrar Deneyiniz.");
                frm.btnKapat.Visible = true;
                frm.btnNo.Visible = false;
                frm.btnYes.Visible = false;
                frm.ShowDialog();
                //MessageBox.Show("Server ile baglantı kurulamıyor.Lütfen ayarları kontrol edip tekrar deneyin.");
                ////frmAgAyar ayar2 = new frmAgAyar();
                ////a = ayar2.ShowDialog();
                ////if (a == DialogResult.OK)
                ////{
                ////    ayar.tblAg.Clear();
                ////    ayar.dsetTablolar.ReadXml("C:/ResisRaporlar/ResisAg.xml");
                ////   // adres = "server=" + ayar.tblAg.Rows[0][0].ToString() + ";user id=" + ayar.tblAg.Rows[0][1].ToString() + ";password=" + ayar.tblAg.Rows[0][2].ToString() + ";database=" + ayar.tblAg.Rows[0][3].ToString();
                ////    adres = "Data Source=" + ayar.tblAg.Rows[0][0].ToString() +
                ////      "," + ayar.tblAg.Rows[0][4].ToString() + ";" +
                ////        "Network Library=DBMSSOCN;" +
                ////        "Initial Catalog=" + ayar.tblAg.Rows[0][3].ToString() + ";" +
                ////        "User ID=" + ayar.tblAg.Rows[0][1].ToString() + ";" +
                ////        "Password=" + ayar.tblAg.Rows[0][2].ToString();
                ////    baglanti.adres = adres;
                ////    return adres;

                ////}
                ////if (a == DialogResult.No)
                ////{
                ////    Application.Exit();
                ////    return "";
                ////}
                ////if (a == DialogResult.Cancel)
                ////{
                ////    return baglanti.adres;
                ////}
                ////if (a == DialogResult.Ignore)
                ////{
                ////    baglanti.adres2();
                ////    return baglanti.adres;
                ////}
            }
            baglantiMuhasebe.ConnectionString = adres;
            try
            {
                baglantiMuhasebe.Open();
            }
            catch
            {
                frmHataMesaji frm = new frmHataMesaji();
                frm.lblsatir1.Text = Dil.MetinCevir("Server ile Bağlantı Kurulamıyor.");
                frm.lblsatir2.Text = Dil.MetinCevir("Lütfen Ayarlarınızı Kontrol Ettikten Sonra");
                frm.lblsatir3.Text = Dil.MetinCevir(" Tekrar Deneyiniz.");
                frm.btnKapat.Visible = true;
                frm.btnNo.Visible = false;
                frm.btnYes.Visible = false;
                frm.ShowDialog();
                //MessageBox.Show("Server ile baglantı kurulamıyor.Lütfen ayarları kontrol edip tekrar deneyin.");
            ////    frmAgAyar ayar2 = new frmAgAyar();
            ////    a = ayar2.ShowDialog();
            ////    if (a == DialogResult.OK)
            ////    {
            ////        ayar.tblAg.Clear();
            ////        ayar.dsetTablolar.ReadXml("C:/ResisRaporlar/ResisAg.xml");
            ////       // adres = "server=" + ayar.tblAg.Rows[0][0].ToString() + ";user id=" + ayar.tblAg.Rows[0][1].ToString() + ";password=" + ayar.tblAg.Rows[0][2].ToString() + ";database=" + ayar.tblAg.Rows[0][3].ToString();
            ////        adres = "Data Source=" + ayar.tblAg.Rows[0][0].ToString() +
            ////          "," + ayar.tblAg.Rows[0][4].ToString() + ";" +
            ////            "Network Library=DBMSSOCN;" +
            ////            "Initial Catalog=" + ayar.tblAg.Rows[0][3].ToString() + ";" +
            ////            "User ID=" + ayar.tblAg.Rows[0][1].ToString() + ";" +
            ////            "Password=" + ayar.tblAg.Rows[0][2].ToString();
            ////        return adres;

            ////    }
            ////    if (a == DialogResult.No)
            ////    {
            ////        Application.Exit();
            ////        return "";
            ////    }
            ////    if (a == DialogResult.Cancel)
            ////    {

            ////        return baglanti.adres;
            ////    }
            ////    if (a == DialogResult.Ignore)
            ////    {
            ////        baglanti.adres2();
            ////        return baglanti.adres;
            ////}
            }
            baglantiMuhasebe.Close();
            return baglanti.adres;
        }      
        public static string son_id(string tablo_ad,string id_alan_ad)
        {
            SqlCommand komutIslem = new SqlCommand();
            SqlConnection baglantiMuhasebe = new SqlConnection();
            baglantiMuhasebe.ConnectionString = adres2();
            komutIslem.Connection = baglantiMuhasebe;
            komutIslem.Parameters.Clear();
            string idmiz = "";
            SqlDataReader drdr;
            //komutIslem.CommandText = "select last_insert_id() as a";
            komutIslem.CommandText = "select " + id_alan_ad + " as a from " + tablo_ad + " order by " + id_alan_ad + " desc";
            //komutIslem.CommandText = "SELECT @@IDENTITY as a";
            baglantiMuhasebe.Close();
            baglantiMuhasebe.Open();
            drdr = komutIslem.ExecuteReader();
            if (drdr.Read())
            {
                idmiz = drdr["a"].ToString();
            }
            baglantiMuhasebe.Close();
            return idmiz;
        }
        public static string SqlSonucu(string SQLCumlesi)
        {
            string sonuc = "";
            SqlCommand komutIslem = new SqlCommand();
            SqlConnection baglantiMuhasebe = new SqlConnection();
            baglantiMuhasebe.ConnectionString = adres2();//"server=localhost;user id=root;password=;database=eurodecor";
            //MySqlDataReader oku;
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = komutIslem;
            DataTable tbltmp = new DataTable("tbltmp");
            komutIslem.Connection = baglantiMuhasebe;
            komutIslem.CommandText = SQLCumlesi;
            try
            {
                baglantiMuhasebe.Close();
                adp.Fill(tbltmp);
                if (tbltmp.Rows.Count > 0)
                {
                    sonuc = tbltmp.Rows[0][0].ToString();
                }
                else
                {
                    sonuc = "";
                }

                baglantiMuhasebe.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Dil.MetinCevir("SQL SONUCU MODÜLÜ ") + ex.Message + Dil.MetinCevir(" sql cÜMLE: ") + SQLCumlesi);
                baglantiMuhasebe.Close();
            }
            baglantiMuhasebe.Close();     

            return sonuc;

        }


        public static string SqlSonucu1(string SQLCumlesi)
        {
            string ad2 = "";
            SqlCommand komutIslem = new SqlCommand();
            SqlConnection baglantiMuhasebe = new SqlConnection();
            baglantiMuhasebe.ConnectionString = adres2();//"server=localhost;user id=root;password=;database=eurodecor";
            //MySqlDataReader oku;
            SqlDataAdapter adp = new SqlDataAdapter();
            adp.SelectCommand = komutIslem;
            DataTable tbltmp = new DataTable("tbltmp");
            komutIslem.Connection = baglantiMuhasebe;
            komutIslem.CommandText = SQLCumlesi;
            try
            {
                baglantiMuhasebe.Close();
                adp.Fill(tbltmp);
                if (tbltmp.Rows.Count > 0)
                {
                   frmAnaForm.yenimasaad = tbltmp.Rows[0][0].ToString();
                }
                else
                {
                    frmAnaForm.yenimasaad = "";
                }

                baglantiMuhasebe.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Dil.MetinCevir("SQL SONUCU MODÜLÜ ") + ex.Message + Dil.MetinCevir(" sql cÜMLE: ") + SQLCumlesi);
                baglantiMuhasebe.Close();
            }
            baglantiMuhasebe.Close();

            return ad2;

        }


        
        public static void ViewYukle(ComboBox Kombo)
        {
            DataView liste = new DataView();
            try
            {
                object o = Kombo.DataSource;
                liste.Table = (DataTable)o;
                Kombo.DataSource = liste;
            }
            catch
            {
                object o = Kombo.DataSource;
                DataView list2 = new DataView();
                list2 = (DataView)o;
                liste.Table = list2.Table;
                Kombo.DataSource = liste;
            }
        }
        public static void Filitre(ComboBox Kombo, string FilitreCumlesi)
        {
            object o = Kombo.DataSource;
            DataView liste = new DataView();
            liste = (DataView)o;
            liste.RowFilter = FilitreCumlesi;
        }
        public static string evrakNoUret(string uretilecek_alan, string tablo_adi, string tablo_id)
        {
            SqlCommand komutIslem = new SqlCommand();
            SqlConnection baglantiMuhasebe = new SqlConnection();
            baglantiMuhasebe.ConnectionString = baglanti.adres2();
            komutIslem.Connection = baglantiMuhasebe;
            komutIslem.Parameters.Clear();
            komutIslem.CommandText = "Select " + uretilecek_alan + " from " + tablo_adi + " order by " + tablo_id + " desc";// limit 0,1
            SqlDataReader okuyucu;
            baglantiMuhasebe.Open();
            okuyucu = komutIslem.ExecuteReader();
            string metin = "";
            string sayi = "";
            string yeni_no = "";

            if (okuyucu.Read())
            {
                for (int i = 0; metin == "" && i <= okuyucu[uretilecek_alan].ToString().Length - 1; i++)
                {
                    if (Char.IsNumber(okuyucu[uretilecek_alan].ToString()[okuyucu[uretilecek_alan].ToString().Length - 1 - i]))
                    {
                        sayi = okuyucu[uretilecek_alan].ToString()[okuyucu[uretilecek_alan].ToString().Length - 1 - i] + sayi;
                    }
                    else
                    {
                        metin = okuyucu[uretilecek_alan].ToString().Substring(0, okuyucu[uretilecek_alan].ToString().Length - i);//[okuyucu["nkt_thslt_evrak_no"].ToString().Length-1-i]
                    }

                }
                if (sayi.Length > 0)
                {
                    if (sayi.Length != Convert.ToString(Convert.ToDouble(sayi) + 1).Length)
                    {
                        if (metin.Length + sayi.Length - Convert.ToString(Convert.ToDouble(sayi) + 1).Length > 0)
                        {
                            metin = metin.PadRight(metin.Length + sayi.Length - Convert.ToString(Convert.ToDouble(sayi) + 1).Length, '0');//Substring(0,metin.Length-2);
                        }

                    }
                    if (Convert.ToString(Convert.ToDouble(sayi)).Length != Convert.ToString(Convert.ToDouble(sayi) + 1).Length)
                    {
                        if (metin.Length > 0)
                        {
                            if (metin[metin.Length - 1].ToString() == "0")
                            {
                                metin = metin.Substring(0, metin.Length);
                            }
                        }
                    }
                    sayi = Convert.ToString(Convert.ToDouble(sayi) + 1);
                }
                else
                    sayi = "1";
                yeni_no = metin + sayi;
            }
            else
            {
                yeni_no = "1";
            }

            okuyucu.Close();
            baglantiMuhasebe.Close();
            return yeni_no;

        }
        public static string evrakNoUretWhere(string uretilecek_alan, string tablo_adi, string tablo_id,string kosul)
        {
            SqlCommand komutIslem = new SqlCommand();
            SqlConnection baglantiMuhasebe = new SqlConnection();
            baglantiMuhasebe.ConnectionString = baglanti.adres2();
            komutIslem.Connection = baglantiMuhasebe;
            komutIslem.Parameters.Clear();
            komutIslem.CommandText = "Select " + uretilecek_alan + " from " + tablo_adi + " where "+kosul+" order by " + tablo_id + " desc";// limit 0,1
            SqlDataReader okuyucu;
            baglantiMuhasebe.Open();
            okuyucu = komutIslem.ExecuteReader();
            string metin = "";
            string sayi = "";
            string yeni_no = "";

            if (okuyucu.Read())
            {
                for (int i = 0; metin == "" && i <= okuyucu[uretilecek_alan].ToString().Length - 1; i++)
                {
                    if (Char.IsNumber(okuyucu[uretilecek_alan].ToString()[okuyucu[uretilecek_alan].ToString().Length - 1 - i]))
                    {
                        sayi = okuyucu[uretilecek_alan].ToString()[okuyucu[uretilecek_alan].ToString().Length - 1 - i] + sayi;
                    }
                    else
                    {
                        metin = okuyucu[uretilecek_alan].ToString().Substring(0, okuyucu[uretilecek_alan].ToString().Length - i);//[okuyucu["nkt_thslt_evrak_no"].ToString().Length-1-i]
                    }

                }
                if (sayi.Length > 0)
                {
                    if (sayi.Length != Convert.ToString(Convert.ToDouble(sayi) + 1).Length)
                    {
                        if (metin.Length + sayi.Length - Convert.ToString(Convert.ToDouble(sayi) + 1).Length > 0)
                        {
                            metin = metin.PadRight(metin.Length + sayi.Length - Convert.ToString(Convert.ToDouble(sayi) + 1).Length, '0');//Substring(0,metin.Length-2);
                        }

                    }
                    if (Convert.ToString(Convert.ToDouble(sayi)).Length != Convert.ToString(Convert.ToDouble(sayi) + 1).Length)
                    {
                        if (metin.Length > 0)
                        {
                            if (metin[metin.Length - 1].ToString() == "0")
                            {
                                metin = metin.Substring(0, metin.Length);
                            }
                        }
                    }
                    sayi = Convert.ToString(Convert.ToDouble(sayi) + 1);
                }
                else
                    sayi = "1";
                yeni_no = metin + sayi;
            }
            else
            {
                yeni_no = "1";
            }

            okuyucu.Close();
            baglantiMuhasebe.Close();
            return yeni_no;

        }
        public static void sqlCumlesiYolla(string Cumle)
        {
            try
            {
                SqlCommand komutIslem = new SqlCommand();
                SqlConnection baglantiVt = new SqlConnection();
                baglantiVt.ConnectionString = adres2();
                komutIslem.Connection = baglantiVt;
                komutIslem.CommandText = Cumle;
                baglantiVt.Close();
                baglantiVt.Open();
                komutIslem.ExecuteNonQuery();
                baglantiVt.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Dil.MetinCevir("SQL CÜMLESİ YOLLA") + ex.Message + Dil.MetinCevir(" sql cÜMLE: ") + Cumle);
            }

        }
        public static DataTable TabloyaCek(string Cumle)
        {
            DataTable tablo = new DataTable("tablo");
            try
            {
                SqlCommand komutIslem = new SqlCommand();
                SqlConnection baglantiVt = new SqlConnection();
                baglantiVt.ConnectionString = baglanti.adres2();
                komutIslem.Connection = baglantiVt;
                SqlDataAdapter adapte = new SqlDataAdapter();
                komutIslem.CommandText = Cumle;
                baglantiVt.Close();
                adapte.SelectCommand = komutIslem;
                adapte.Fill(tablo);
                //komutIslem.ExecuteNonQuery();
                baglantiVt.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(Dil.MetinCevir("TABLOYA ÇEK") + ex.Message + Dil.MetinCevir(" sql cÜMLE: ") + Cumle);
            }
            return tablo;

        }
        public static string KullaniciIdNedir(string kullaniciKod)
        {
            string kullaniciId = "";
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;
            sqlCon.Open();
            sqlCmd.CommandText = "SELECT kullanici_id from kullanici " +
                "where kullanici_kod='" + kullaniciKod + "' and kullanici_durum='1'";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            if (dr.Read())
            {
                kullaniciId = dr["kullanici_id"].ToString();
            }
            sqlCon.Close();
            return kullaniciId;
        }
        public static bool YetkiVarMi(string kullaniciId,string yetkiId)
        {
            bool yetki = false;
            SqlConnection sqlCon= new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();           
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;
            sqlCon.Open();
            sqlCmd.CommandText = "SELECT kullanici_yetki_durum from kullanici_yetki_tbl "+
                "where kullanici_yetki_kullanici_id='"+kullaniciId+"' "+
                "and kullanici_yetki_yetki_id='"+yetkiId+"'";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            if (dr.Read())
            {
                if(dr["kullanici_yetki_durum"].ToString()=="1")
                {
                    yetki = true;
                }
            }
            sqlCon.Close();
            return yetki;
        }
        public static void SipTempTblInsert(string adisyonNo, string stkKrtId, string miktar, string fiyat, string tip, string durum, string kategoriId, string sipTempAltTip, string sipTempAltId, string kullaniciId, string kayitZaman, string kampanya, string kampanyasizTutar, string porsiyon, string porsmiktar, string sip_temp_sira)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;
            sqlCon.Open();
            sqlCmd.CommandText = "INSERT INTO sip_temp_tbl " +
                "(sip_temp_adisyon_no, sip_temp_stk_krt_id, sip_temp_miktar, sip_temp_tutar, " +
                "sip_temp_tip, sip_temp_durum,sip_temp_kat_id,sip_temp_alt_tip,sip_temp_alt_id,"+
                "sip_temp_ek_kllnc_tnm_id,sip_temp_ek_kayit_zaman,sip_temp_kampanya,sip_temp_kampanyasiz_tutar,"+
                "sip_temp_porsiyon,sip_temp_porsiyon_miktar,sip_temp_sira) " +
                "VALUES (@sip_temp_adisyon_no, @sip_temp_stk_krt_id, @sip_temp_miktar, @sip_temp_tutar, " +
                "@sip_temp_tip, @sip_temp_durum,@sip_temp_kat_id,@sip_temp_alt_tip,@sip_temp_alt_id,"+
                "@sip_temp_ek_kllnc_tnm_id,@sip_temp_ek_kayit_zaman,@sip_temp_kampanya,@sip_temp_kampanyasiz_tutar,"+
                "@sip_temp_porsiyon,@porsmiktar,@sip_temp_sira)";
            sqlCmd.Parameters.Add("@sip_temp_adisyon_no", SqlDbType.VarChar).Value = adisyonNo;
            sqlCmd.Parameters.Add("@sip_temp_stk_krt_id", SqlDbType.VarChar).Value = stkKrtId;
            sqlCmd.Parameters.Add("@sip_temp_miktar", SqlDbType.VarChar).Value = miktar.Replace(",", "");
            sqlCmd.Parameters.Add("@sip_temp_tutar", SqlDbType.VarChar).Value = fiyat.Replace(",", "");
            sqlCmd.Parameters.Add("@sip_temp_tip", SqlDbType.VarChar).Value = tip;
            sqlCmd.Parameters.Add("@sip_temp_durum", SqlDbType.VarChar).Value = durum;
            sqlCmd.Parameters.Add("@sip_temp_kat_id", SqlDbType.VarChar).Value = kategoriId;
            sqlCmd.Parameters.Add("@sip_temp_alt_tip", SqlDbType.VarChar).Value = sipTempAltTip;
            sqlCmd.Parameters.Add("@sip_temp_alt_id", SqlDbType.VarChar).Value = sipTempAltId;
            sqlCmd.Parameters.Add("@sip_temp_ek_kllnc_tnm_id", SqlDbType.VarChar).Value = kullaniciId;
            sqlCmd.Parameters.Add("@sip_temp_ek_kayit_zaman", SqlDbType.VarChar).Value = kayitZaman;
            sqlCmd.Parameters.Add("@sip_temp_kampanya", SqlDbType.VarChar).Value = kampanya;
            sqlCmd.Parameters.Add("@sip_temp_kampanyasiz_tutar", SqlDbType.VarChar).Value = kampanyasizTutar.Replace(",", "");
            sqlCmd.Parameters.Add("@sip_temp_porsiyon", SqlDbType.VarChar).Value = porsiyon;
            sqlCmd.Parameters.Add("@porsmiktar", SqlDbType.VarChar).Value = porsmiktar;
            sqlCmd.Parameters.Add("@sip_temp_sira", SqlDbType.VarChar).Value = sip_temp_sira;

            if (sqlCmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show(Dil.MetinCevir(Dil.MetinCevir("Kayıt işlemi gerçekleşmedi!")), Dil.MetinCevir("HATA:insert sip_temp_tbl"));
            }
            sqlCon.Close();
        }
        public static void AdisyonAc(string masaId,string kullaniciId,string acilisTarih,string kapanisTarih,string masaDurum,string tutar,string indTutar,string ads,string kapatmaTip,string kuverAdet,string altAdisyon,string giris,string hesapTip,string cariId)
        {
            #region adisyon açılıyor
            // Yarış durumunda (aynı anda iki satış açılışı) aynı adisyon numarası üretilebilir.
            // Duplicate key (2601/2627) alınırsa yeni adisyon no üretip tekrar dener.
            var maxRetry = 6;
            for (var i = 0; i < maxRetry; i++)
            {
                using (SqlConnection sqlCon = new SqlConnection(adres2()))
                using (SqlCommand sqlCmd = new SqlCommand())
                {
                    sqlCmd.Connection = sqlCon;
                    sqlCon.Open();
                    using (var tx = sqlCon.BeginTransaction(System.Data.IsolationLevel.Serializable))
                    {
                        sqlCmd.Transaction = tx;
                        try
                        {
                            using (var nextCmd = new SqlCommand(
                                "select isnull(max(cast(sip_detay_adisyon_no as bigint)),0)+1 " +
                                "from sip_detay_tbl with (updlock, holdlock) " +
                                "where sip_detay_adisyon_no not like '%[^0-9]%' and len(sip_detay_adisyon_no) between 1 and 18", sqlCon, tx))
                            {
                                var nextObj = nextCmd.ExecuteScalar();
                                var nextNo = Convert.ToString(nextObj);
                                frmAnaForm.adisyonNo = string.IsNullOrWhiteSpace(nextNo) ? "1" : nextNo;
                            }

                            sqlCmd.Parameters.Clear();
                            sqlCmd.CommandText = "INSERT INTO sip_detay_tbl (sip_detay_masa_id, sip_detay_garson_id, sip_detay_adisyon_no," +
                                " sip_detay_acilis_tarih, sip_detay_masa_durum, sip_detay_tutar, sip_detay_indirim_tutar," +
                                " sip_detay_ads, sip_detay_kapatma_tip, sip_detay_kuver_adet, sip_detay_alt_adisyon, sip_detay_giris," +
                                "sip_detay_hesap_tipi,sip_detay_cr_krt_id) VALUES " +
                                "(@sip_detay_masa_id, @sip_detay_garson_id, @sip_detay_adisyon_no," +
                                " @sip_detay_acilis_tarih, @sip_detay_masa_durum, @sip_detay_tutar, @sip_detay_indirim_tutar," +
                                " @sip_detay_ads, @sip_detay_kapatma_tip, @sip_detay_kuver_adet, @sip_detay_alt_adisyon, " +
                                "@sip_detay_giris,@sip_detay_hesap_tipi,@sip_detay_cr_krt_id)";
                            sqlCmd.Parameters.Add("@sip_detay_masa_id", SqlDbType.VarChar).Value = masaId;
                            sqlCmd.Parameters.Add("@sip_detay_garson_id", SqlDbType.VarChar).Value = kullaniciId;
                            sqlCmd.Parameters.Add("@sip_detay_adisyon_no", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCmd.Parameters.Add("@sip_detay_acilis_tarih", SqlDbType.VarChar).Value = acilisTarih;
                            sqlCmd.Parameters.Add("@sip_detay_masa_durum", SqlDbType.VarChar).Value = masaDurum;
                            sqlCmd.Parameters.Add("@sip_detay_tutar", SqlDbType.VarChar).Value = tutar;
                            sqlCmd.Parameters.Add("@sip_detay_indirim_tutar", SqlDbType.VarChar).Value = indTutar;
                            sqlCmd.Parameters.Add("@sip_detay_ads", SqlDbType.VarChar).Value = ads;
                            sqlCmd.Parameters.Add("@sip_detay_kapatma_tip", SqlDbType.VarChar).Value = kapatmaTip;
                            sqlCmd.Parameters.Add("@sip_detay_kuver_adet", SqlDbType.VarChar).Value = kuverAdet;
                            sqlCmd.Parameters.Add("@sip_detay_alt_adisyon", SqlDbType.VarChar).Value = altAdisyon;
                            sqlCmd.Parameters.Add("@sip_detay_giris", SqlDbType.VarChar).Value = giris;
                            sqlCmd.Parameters.Add("@sip_detay_hesap_tipi", SqlDbType.VarChar).Value = hesapTip;
                            sqlCmd.Parameters.Add("@sip_detay_cr_krt_id", SqlDbType.VarChar).Value = cariId;

                            if (sqlCmd.ExecuteNonQuery() >= 1)
                            {
                                tx.Commit();
                                return;
                            }

                            tx.Rollback();
                            MessageBox.Show(Dil.MetinCevir("Kayıt işlemi gerçekleşmedi!"), "HATA:insert sip_detay_tbl");
                            return;
                        }
                        catch (SqlException ex)
                        {
                            try { tx.Rollback(); } catch { }
                            if ((ex.Number == 2601 || ex.Number == 2627) && i < maxRetry - 1)
                            {
                                System.Threading.Thread.Sleep(20);
                                continue;
                            }

                            MessageBox.Show(ex.Message, "HATA:insert sip_detay_tbl");
                            return;
                        }
                    }
                }
            }
            #endregion
        }
        public static void AdisyonKapa(string adisyonu)
        {
            DataTable temp = new DataTable();
            Veritabani.ExecuteDataTable("select sip_temp_adisyon_no from sip_temp_tbl where sip_temp_adisyon_no='" + adisyonu + "'", temp);
            if (temp.Rows.Count > 0)
            {

            }
            else
            {
                #region adisyon kapatılıyor
                //adisyonbul();
                //frmAnaForm.adisyonNo = evrakNoUret("sip_detay_adisyon_no", "sip_detay_tbl", "sip_detay_id");

                SqlConnection sqlCon = new SqlConnection();
                SqlCommand sqlCmd = new SqlCommand();
                sqlCon.ConnectionString = adres2();
                sqlCmd.Connection = sqlCon;
                //try
                //{

                sqlCon.Close();
                sqlCon.Open();
                // sip_detay_kapanis_tarih,@sip_detay_kapanis_tarih, 
                sqlCmd.CommandText = "delete from sip_detay_tbl where sip_detay_adisyon_no='" + adisyonu + "'";
                //sip_detay_masa_id='" + masaId + "' and sip_detay_garson_id='" + kullaniciId + "' " +
                //    "and sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
                if (sqlCmd.ExecuteNonQuery() < 1)
                {
                    MessageBox.Show(Dil.MetinCevir("Adisyon Kapama İşleminde Hata Oluştu!"), Dil.MetinCevir("HATA:insert sip_detay_tbl"));
                    sqlCon.Close();
                }

                //}
                //catch 
                //{
                //    sqlCon.Close();
                //}
                #endregion
            }
        }
        public static void AltSipTempTblInsert(string ustId,string stkKrtId,string stkKrtAd,string miktar,string tutar,string durum,string adisyonNo)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;

            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "INSERT INTO sip_temp_alt_tbl "+
                "(sip_temp_alt_ust_id,sip_temp_alt_stk_krt_id,sip_temp_alt_stk_krt_ad,sip_temp_alt_miktar,"+
                "sip_temp_alt_tutar,sip_temp_alt_durum,sip_temp_alt_adisyon_no) VALUES(@sip_temp_alt_ust_id,"+
                "@sip_temp_alt_stk_krt_id,@sip_temp_alt_stk_krt_ad,@sip_temp_alt_miktar,"+
                "@sip_temp_alt_tutar,@sip_temp_alt_durum,@sip_temp_alt_adisyon_no)";
            sqlCmd.Parameters.Add("@sip_temp_alt_ust_id", SqlDbType.VarChar).Value = ustId;
            sqlCmd.Parameters.Add("@sip_temp_alt_stk_krt_id", SqlDbType.VarChar).Value = stkKrtId;
            sqlCmd.Parameters.Add("@sip_temp_alt_stk_krt_ad", SqlDbType.VarChar).Value = stkKrtAd;
            sqlCmd.Parameters.Add("@sip_temp_alt_miktar", SqlDbType.VarChar).Value = miktar;
            sqlCmd.Parameters.Add("@sip_temp_alt_tutar", SqlDbType.VarChar).Value = tutar;
            sqlCmd.Parameters.Add("@sip_temp_alt_durum", SqlDbType.VarChar).Value = durum;
            sqlCmd.Parameters.Add("@sip_temp_alt_adisyon_no", SqlDbType.VarChar).Value = adisyonNo;

            if (sqlCmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show(Dil.MetinCevir(Dil.MetinCevir("Kayıt işlemi gerçekleşmedi!")), Dil.MetinCevir("HATA:insert sip_temp_alt_tbl"));                
            }
            sqlCon.Close();
        }
        public static void OdemeTblInsert(string adisyonNo,string tutar,string odeme_tip,string kaynakId,string tarih)
        {
       


            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;

            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "INSERT INTO odeme_tbl "+
                "(odeme_adisyon_no, odeme_tutar, odeme_tip,odeme_kaynak_tnm_id,odeme_tarih,odeme_ek_kllnc_tnm_id,"+
                "odeme_ek_kayit_zaman) VALUES "+
                "(@odeme_adisyon_no, @odeme_tutar, @odeme_tip,@odeme_kaynak_tnm_id,@odeme_tarih,"+
                "@odeme_ek_kllnc_tnm_id,@odeme_ek_kayit_zaman)";
            sqlCmd.Parameters.Clear();
            sqlCmd.Parameters.Add("@odeme_adisyon_no", SqlDbType.VarChar).Value = adisyonNo;
            sqlCmd.Parameters.Add("@odeme_tutar", SqlDbType.VarChar).Value = tutar;
            sqlCmd.Parameters.Add("@odeme_tip", SqlDbType.VarChar).Value = odeme_tip;
            sqlCmd.Parameters.Add("@odeme_kaynak_tnm_id", SqlDbType.VarChar).Value = kaynakId;
            sqlCmd.Parameters.Add("@odeme_tarih", SqlDbType.VarChar).Value = tarih;
            sqlCmd.Parameters.Add("@odeme_ek_kllnc_tnm_id", SqlDbType.VarChar).Value = frmAnaForm.kullaniciId;
            sqlCmd.Parameters.Add("@odeme_ek_kayit_zaman", SqlDbType.VarChar).Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            if (sqlCmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show(Dil.MetinCevir(Dil.MetinCevir("KAYIT İŞLEMİ GERÇEKLEŞMEDİ!")), Dil.MetinCevir("HATA : insert odeme_tbl"));
            }
            else
            {
                if (odeme_tip == "4")//AÇIK HESAP İSE; BORÇ OLARAK SEÇİLEN MÜŞTERİNİN BAKİYESİNE YAZ
                {
                    //string odeme_id = SqlSonucu("select odeme_id from odeme_tbl order by odeme_id desc");
                    string odeme_id = SqlSonucu("select odeme_id from odeme_tbl " +
                        "where odeme_adisyon_no='" + adisyonNo + "' " +
                        "order by odeme_id desc");
                    CariBorclandir(tarih, tutar, kaynakId, DateTime.Now.ToString("HH:mm:ss"), "ADİSYON", odeme_id, adisyonNo);
                    if (frmAnaForm.oda_numarasi == "3")
                    {
                        MySqlConn.Close();
                        MySqlConn.Open();
                        MySqlCmd.CommandText = "INSERT INTO absosfrontcash.foliogirisi (odano, adisyonno, departmanno, tutar, aciklama , ekleyenkuladi ,SIRKETNO, CALISMAYILI, islemkodu,Tur, rezervasyonno, foliono,tarih,saati,eklemetarihi) " +
                                              " VALUES(@1,@2,@3,@4,@5,@6,@7,@8,@9,@10,@11,@12,@13,@14,@15)";
                        MySqlCmd.Parameters.Clear();
                        MySqlCmd.Parameters.Add("@1", MySqlDbType.VarChar).Value = frmAnaForm.odano;
                        MySqlCmd.Parameters.Add("@2", MySqlDbType.VarChar).Value = adisyonNo;
                        MySqlCmd.Parameters.Add("@3", MySqlDbType.VarChar).Value = frmAnaForm.sirket_departman;
                        MySqlCmd.Parameters.Add("@4", MySqlDbType.VarChar).Value = tutar;
                        MySqlCmd.Parameters.Add("@5", MySqlDbType.VarChar).Value = frmHesapKapat.urunadlari;
                        MySqlCmd.Parameters.Add("@6", MySqlDbType.VarChar).Value = frmAnaForm.kullaniciId;
                        MySqlCmd.Parameters.Add("@7", MySqlDbType.VarChar).Value = "1";
                        MySqlCmd.Parameters.Add("@8", MySqlDbType.VarChar).Value = "2010";
                        MySqlCmd.Parameters.Add("@9", MySqlDbType.VarChar).Value = "B";
                        MySqlCmd.Parameters.Add("@10", MySqlDbType.VarChar).Value = "Correction Yok";
                        MySqlCmd.Parameters.Add("@11", MySqlDbType.VarChar).Value = frmAnaForm.rezervasyonno;
                        MySqlCmd.Parameters.Add("@12", MySqlDbType.VarChar).Value = frmAnaForm.foliono;
                        MySqlCmd.Parameters.Add("@13", MySqlDbType.VarChar).Value = DateTime.Now.ToString("yyyy-MM-dd");
                        MySqlCmd.Parameters.Add("@14", MySqlDbType.VarChar).Value = DateTime.Now.ToString("HH:mm:ss");
                        MySqlCmd.Parameters.Add("@15", MySqlDbType.VarChar).Value = DateTime.Now.ToString("yyyy-MM-dd");
                        MySqlCmd.ExecuteNonQuery();

                        frmAnaForm.oda_numarasi = "";
                        frmAnaForm.rezervasyonno = "";
                        frmAnaForm.foliono = "";
                        frmAnaForm.oda_numarasi = "";
                     

                    }




                }
                else if (odeme_tip == "2")//KREDİ KARTI İSE; İLGİLİ HESABI BORÇ OLARAK HAREKETLENDİR
                {
                    //string odeme_id = SqlSonucu("select odeme_id from odeme_tbl order by odeme_id desc");
                    string odeme_id = SqlSonucu("select odeme_id from odeme_tbl " +
                        "where odeme_adisyon_no='" + adisyonNo + "' " +
                        "order by odeme_id desc");
                    string hsp_id = baglanti.SqlSonucu("select hsp_id from hsp_tbl " +
                        "where hsp_onyuz_kredi='" + kaynakId + "' and hsp_durum='1'");
                    HesapBorcHareketYap(tarih, tutar, hsp_id, DateTime.Now.ToString("HH:mm:ss"), "1", "ÖNYÜZ KREDİ KARTI TAHSİLATI", odeme_id, adisyonNo);
                }
                else if (odeme_tip == "1")//NAKİT İSE; İLGİLİ KASAYI BORÇ OLARAK HAREKETLENDİR
                {
                    //string odeme_id = SqlSonucu("select odeme_id from odeme_tbl order by odeme_id desc");
                    string odeme_id = SqlSonucu("select odeme_id from odeme_tbl " +
                        "where odeme_adisyon_no='" + adisyonNo + "' " +
                        "order by odeme_id desc");
                    string kasa_id = baglanti.SqlSonucu("select kasa_tnm_id from kasa_tnm_tbl " +
                        "where kasa_tnm_satis_kasa='1' and kasa_tnm_durum='1'");
                    KasaBorcHareketYap(tarih, tutar, kasa_id, DateTime.Now.ToString("HH:mm:ss"), "1", "ÖNYÜZ NAKİT TAHSİLAT", odeme_id, adisyonNo);
                }
                //////else if (odeme_tip == "3")//YEMEK ÇEKİ İSE; İLGİLİ HESABI ALACAK OLARAK HAREKETLENDİR
                //////{
                //////    string odeme_id = SqlSonucu("select odeme_id from odeme_tbl order by odeme_id desc");
                //////    string hsp_id = baglanti.SqlSonucu("select hsp_id from hsp_tbl " +
                //////        "where hsp_onyuz_cek='" + kaynakId + "' and hsp_durum='1'");
                //////    HesapAlacakHareketYap(tarih, tutar, hsp_id, DateTime.Now.ToString("HH:mm:ss"), "1", "ÖNYÜZ YEMEK ÇEKİ", odeme_id, adisyonNo);
                //////}
                #region SİP_DETAY_TBL TABLOSUNDA HESAP_KAPAT ALANINI GÜNCELLE (ÖDEME ŞEKLİ) 
                //PARÇALI TAHSİLAT MI? EVET İSE ; 100 YAZ
                string parcaliMi = baglanti.SqlSonucu("select count(odeme_id) from odeme_tbl "+
                    "where odeme_adisyon_no='"+adisyonNo+"'");
                if (Convert.ToInt16(parcaliMi) > 1)
                {
                    odeme_tip = "100";
                }
                baglanti.sqlCumlesiYolla("update sip_detay_tbl set sip_detay_hesap_kapat='"+odeme_tip+"' where sip_detay_adisyon_no='"+adisyonNo+"'");

                #endregion                
            }
            sqlCon.Close();
        }

        public static string ParaVer(string paral)
        {
            string islemsi = Convert.ToDouble(paral).ToString("#,##0.#0");
            return islemsi;
        }

        public static void CariBorclandir(string tarih,string tutar,string cr_krt_id,string saat,string islemTuru,string islemTuruId,string adisyonNo)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;

            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "INSERT INTO cr_bky_tbl(cr_bky_tarih,cr_bky_tutar,cr_bky_cr_krt_id,"+
                "cr_bky_saat,cr_bky_islem_turu,cr_bky_islem_turu_id,cr_bky_adisyon_no) "+
                "VALUES(@0,@1,@2,@3,@4,@5,@6)";
            sqlCmd.Parameters.Clear();
            sqlCmd.Parameters.Add("@0", SqlDbType.VarChar).Value = tarih;
            sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = tutar;
            sqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = cr_krt_id;
            sqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = saat;
            sqlCmd.Parameters.Add("@4", SqlDbType.VarChar).Value = islemTuru;
            sqlCmd.Parameters.Add("@5", SqlDbType.VarChar).Value = islemTuruId;
            sqlCmd.Parameters.Add("@6", SqlDbType.VarChar).Value = adisyonNo;
            if (sqlCmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show(Dil.MetinCevir(Dil.MetinCevir("KAYIT İŞLEMİ GERÇEKLEŞMEDİ!")), ("HATA : insert cr_bky_tbl"));
            }
            sqlCon.Close();
        }
        public static void HesapBorcHareketYap(string tarih, string tutar, string hsp_id, string saat,string fyt_brm_id, string islemTuru, string islemTuruId,string adisyonNo)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;

            sqlCon.Open();
            sqlCmd.Parameters.Clear();
            sqlCmd.CommandText = "INSERT INTO hsp_hrkt_tbl (hsp_hrkt_hsp_id,hsp_hrkt_tarih,hsp_hrkt_saat," +
                "hsp_hrkt_tutar,hsp_hrkt_fyt_brm_id,hsp_hrkt_islem_turu,hsp_hrkt_islem_turu_id,hsp_hrkt_durum,"+
                "hsp_hrkt_aciklama,hsp_hrkt_kllnc_id,hsp_hrkt_ek_kayit_zaman,hsp_hrkt_adisyon_no) " +
                "VALUES (@hsp_hrkt_hsp_id,@hsp_hrkt_tarih,@hsp_hrkt_saat,@hsp_hrkt_tutar,"+
                "@hsp_hrkt_fyt_brm_id,@hsp_hrkt_islem_turu,@hsp_hrkt_islem_turu_id,@hsp_hrkt_durum,"+
                "@hsp_hrkt_aciklama,@hsp_hrkt_kllnc_id,@hsp_hrkt_ek_kayit_zaman,@hsp_hrkt_adisyon_no)";
            sqlCmd.Parameters.Add("@hsp_hrkt_hsp_id", SqlDbType.VarChar).Value = hsp_id;
            sqlCmd.Parameters.Add("@hsp_hrkt_tarih", SqlDbType.VarChar).Value = tarih;
            sqlCmd.Parameters.Add("@hsp_hrkt_saat", SqlDbType.VarChar).Value = saat;
            sqlCmd.Parameters.Add("@hsp_hrkt_tutar", SqlDbType.VarChar).Value = tutar;
            sqlCmd.Parameters.Add("@hsp_hrkt_fyt_brm_id", SqlDbType.VarChar).Value = fyt_brm_id;
            sqlCmd.Parameters.Add("@hsp_hrkt_islem_turu", SqlDbType.VarChar).Value = islemTuru;//"ÖNYÜZ KREDİ KARTI TAHSİLATI";
            sqlCmd.Parameters.Add("@hsp_hrkt_islem_turu_id", SqlDbType.VarChar).Value = islemTuruId;//ADİSYON NUMARASINI YAZ
            sqlCmd.Parameters.Add("@hsp_hrkt_durum", SqlDbType.VarChar).Value = "B";
            sqlCmd.Parameters.Add("@hsp_hrkt_aciklama", SqlDbType.VarChar).Value = "";
            sqlCmd.Parameters.Add("@hsp_hrkt_kllnc_id", SqlDbType.VarChar).Value = frmAnaForm.kullaniciId;
            sqlCmd.Parameters.Add("@hsp_hrkt_ek_kayit_zaman", SqlDbType.VarChar).Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            sqlCmd.Parameters.Add("@hsp_hrkt_adisyon_no", SqlDbType.VarChar).Value = adisyonNo;
            if (sqlCmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show(Dil.MetinCevir(Dil.MetinCevir("KAYIT İŞLEMİ GERÇEKLEŞMEDİ!")), Dil.MetinCevir("HATA : insert hsp_hrkt_tbl"));
            }
            sqlCon.Close();
        }
        public static void HesapAlacakHareketYap(string tarih, string tutar, string hsp_id, string saat, string fyt_brm_id, string islemTuru, string islemTuruId, string adisyonNo)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;

            sqlCon.Open();
            sqlCmd.Parameters.Clear();
            sqlCmd.CommandText = "INSERT INTO hsp_hrkt_tbl (hsp_hrkt_hsp_id,hsp_hrkt_tarih,hsp_hrkt_saat," +
                "hsp_hrkt_tutar,hsp_hrkt_fyt_brm_id,hsp_hrkt_islem_turu,hsp_hrkt_islem_turu_id,hsp_hrkt_durum," +
                "hsp_hrkt_aciklama,hsp_hrkt_kllnc_id,hsp_hrkt_ek_kayit_zaman,hsp_hrkt_adisyon_no) " +
                "VALUES (@hsp_hrkt_hsp_id,@hsp_hrkt_tarih,@hsp_hrkt_saat,@hsp_hrkt_tutar," +
                "@hsp_hrkt_fyt_brm_id,@hsp_hrkt_islem_turu,@hsp_hrkt_islem_turu_id,@hsp_hrkt_durum," +
                "@hsp_hrkt_aciklama,@hsp_hrkt_kllnc_id,@hsp_hrkt_ek_kayit_zaman,@hsp_hrkt_adisyon_no)";
            sqlCmd.Parameters.Add("@hsp_hrkt_hsp_id", SqlDbType.VarChar).Value = hsp_id;
            sqlCmd.Parameters.Add("@hsp_hrkt_tarih", SqlDbType.VarChar).Value = tarih;
            sqlCmd.Parameters.Add("@hsp_hrkt_saat", SqlDbType.VarChar).Value = saat;
            sqlCmd.Parameters.Add("@hsp_hrkt_tutar", SqlDbType.VarChar).Value = tutar;
            sqlCmd.Parameters.Add("@hsp_hrkt_fyt_brm_id", SqlDbType.VarChar).Value = fyt_brm_id;
            sqlCmd.Parameters.Add("@hsp_hrkt_islem_turu", SqlDbType.VarChar).Value = islemTuru;
            sqlCmd.Parameters.Add("@hsp_hrkt_islem_turu_id", SqlDbType.VarChar).Value = islemTuruId;//ADİSYON NUMARASINI YAZ
            sqlCmd.Parameters.Add("@hsp_hrkt_durum", SqlDbType.VarChar).Value = "A";
            sqlCmd.Parameters.Add("@hsp_hrkt_aciklama", SqlDbType.VarChar).Value = "";
            sqlCmd.Parameters.Add("@hsp_hrkt_kllnc_id", SqlDbType.VarChar).Value = frmAnaForm.kullaniciId;
            sqlCmd.Parameters.Add("@hsp_hrkt_ek_kayit_zaman", SqlDbType.VarChar).Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            sqlCmd.Parameters.Add("@hsp_hrkt_adisyon_no", SqlDbType.VarChar).Value = adisyonNo;
            if (sqlCmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show(Dil.MetinCevir(Dil.MetinCevir("KAYIT İŞLEMİ GERÇEKLEŞMEDİ!")), Dil.MetinCevir("HATA : insert hsp_hrkt_tbl"));
            }
            sqlCon.Close();
        }

        public static void KasaBorcHareketYap(string tarih, string tutar, string kasa_id, string saat, string fyt_brm_id, string islemTuru, string islemTuruId, string adisyonNo)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;

            sqlCon.Open();
            sqlCmd.Parameters.Clear();
            sqlCmd.CommandText = "INSERT INTO kasa_hrkt_tbl (kasa_hrkt_fyt_brm_id,kasa_hrkt_kasa_tanim_id,"+
                "kasa_hrkt_tarih,kasa_hrkt_tutar,kasa_hrkt_islem_turu,kasa_hrkt_islem_turu_id,kasa_hrkt_durum,"+
                "kasa_hrkt_aciklama,kasa_hrkt_cari_id,kasa_hrkt_saat,kasa_hrkt_adisyon_no,kasa_hrk_kllnc_id,"+
                "kasa_hrk_ek_kayit_zaman) " +
                "VALUES (@kasa_hrkt_fyt_brm_id,@kasa_hrkt_kasa_tanim_id,@kasa_hrkt_tarih,@kasa_hrkt_tutar,"+
                "@kasa_hrkt_islem_turu,@kasa_hrkt_islem_turu_id,@kasa_hrkt_durum,@kasa_hrkt_aciklama,"+
                "@kasa_hrkt_cari_id,@kasa_hrkt_saat,@kasa_hrkt_adisyon_no,@kasa_hrk_kllnc_id,"+
                "@kasa_hrk_ek_kayit_zaman)";
            sqlCmd.Parameters.Add("@kasa_hrkt_fyt_brm_id", SqlDbType.VarChar).Value = fyt_brm_id;
            sqlCmd.Parameters.Add("@kasa_hrkt_kasa_tanim_id", SqlDbType.VarChar).Value = kasa_id;
            sqlCmd.Parameters.Add("@kasa_hrkt_tarih", SqlDbType.VarChar).Value = tarih;
            sqlCmd.Parameters.Add("@kasa_hrkt_tutar", SqlDbType.VarChar).Value = tutar;
            sqlCmd.Parameters.Add("@kasa_hrkt_islem_turu", SqlDbType.VarChar).Value = islemTuru;//"Önyüz Nakit Tahsilat";
            sqlCmd.Parameters.Add("@kasa_hrkt_islem_turu_id", SqlDbType.VarChar).Value = islemTuruId;
            sqlCmd.Parameters.Add("@kasa_hrkt_durum", SqlDbType.VarChar).Value = "B";
            sqlCmd.Parameters.Add("@kasa_hrkt_aciklama", SqlDbType.VarChar).Value = "";
            sqlCmd.Parameters.Add("@kasa_hrkt_cari_id", SqlDbType.VarChar).Value = "0";
            sqlCmd.Parameters.Add("@kasa_hrkt_saat", SqlDbType.VarChar).Value = saat;
            sqlCmd.Parameters.Add("@kasa_hrkt_adisyon_no", SqlDbType.VarChar).Value = adisyonNo;
            sqlCmd.Parameters.Add("@kasa_hrk_kllnc_id", SqlDbType.VarChar).Value = frmAnaForm.kullaniciId;
            sqlCmd.Parameters.Add("@kasa_hrk_ek_kayit_zaman", SqlDbType.VarChar).Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                  
            if (sqlCmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show(Dil.MetinCevir(Dil.MetinCevir("KAYIT İŞLEMİ GERÇEKLEŞMEDİ!")), Dil.MetinCevir("HATA : insert kasa_hrkt_tbl"));
            }
            sqlCon.Close();
        }

        
        public static string SayiCevir(string deger)
        {
            string donecek = "";
            donecek = deger.Replace(".", ",");
            return donecek;
        }

        public static void AktarRecetesiz(string adisyonNo)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            SqlDataAdapter sqlAdp = new SqlDataAdapter();
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;
            sqlAdp.SelectCommand = sqlCmd;

            sqlCon.Open();
            DataTable urunler = new DataTable();

            #region ADİSYON NUMARASINA GÖRE SATILAN ÜRÜNLERİ BUL (sip_temp_tbl)
            sqlCmd.CommandText = "select stk_krt_id as id,(sip_temp_miktar*sip_temp_porsiyon_miktar) as miktar,stk_krt_brm_id_1 as birim1,"+
                "stk_krt_brm_id_2 as birim2,stk_krt_brm_id_3 as birim3,stk_krt_brm_c_2 as cevrim2,"+
                "stk_krt_brm_c_3 as cevrim3 "+
                "from sip_temp_tbl,stk_krt_tbl where sip_temp_stk_krt_id=stk_krt_id "+
                "and sip_temp_adisyon_no='" + adisyonNo + "'";
            sqlAdp.Fill(urunler);
            sqlCon.Close();
            #endregion
            #region ADİSYON NUMARASINA GÖRE KARIŞIK İÇERİSİNDEKİ ÜRÜNLERİ BUL (sip_temp_alt_tbl) (GEREK YOK ÇÜNKÜ sip_temp_tbl TABLOSUNDA BU KAYITLAR VAR)
            //////sqlCon.Open();
            //////sqlCmd.CommandText = "select stk_krt_id as id,sip_temp_alt_miktar as miktar,stk_krt_brm_id_1 as birim1," +
            //////    "stk_krt_brm_id_2 as birim2,stk_krt_brm_id_3 as birim3,stk_krt_brm_c_2 as cevrim2," +
            //////    "stk_krt_brm_c_3 as cevrim3 " +
            //////    "from sip_temp_alt_tbl,stk_krt_tbl where sip_temp_alt_stk_krt_id=stk_krt_id " +
            //////    "and sip_temp_alt_adisyon_no='" + adisyonNo + "'";
            //////sqlAdp.Fill(urunler);
            //////sqlCon.Close();
            #endregion
            #region ADİSYON NUMARASINA GÖRE MENÜ İÇERİSİNDEKİ ÜRÜNLERİ BUL (sip_temp_menu_tbl)
            sqlCon.Open();
            sqlCmd.CommandText = "select stk_krt_id as id,(sip_temp_menu_miktar*sip_temp_miktar*sip_temp_porsiyon_miktar) as miktar,stk_krt_brm_id_1 as birim1," +
                "stk_krt_brm_id_2 as birim2,stk_krt_brm_id_3 as birim3,stk_krt_brm_c_2 as cevrim2," +
                "stk_krt_brm_c_3 as cevrim3 " +
                "from sip_temp_menu_tbl,sip_temp_tbl,stk_krt_tbl "+
                "where sip_temp_menu_icerik_id=stk_krt_id " +
                "and sip_temp_menu_sip_temp_id=sip_temp_id "+
                "and sip_temp_menu_adisyon_no='" + adisyonNo + "'";
            sqlAdp.Fill(urunler);
            sqlCon.Close();
            #endregion
            #region ADİSYON NUMARASINA GÖRE EKSTRA ÜRÜNLERİ BUL (ekstra_mlzm_ekle_tbl)
            sqlCon.Open();
            sqlCmd.CommandText = "select stk_krt_id as id,ekstra_mlzm_ekle_miktar as miktar,stk_krt_brm_id_1 as birim1," +
                "stk_krt_brm_id_2 as birim2,stk_krt_brm_id_3 as birim3,stk_krt_brm_c_2 as cevrim2," +
                "stk_krt_brm_c_3 as cevrim3 " +
                "from ekstra_mlzm_ekle_tbl,stk_krt_tbl where ekstra_mlzm_ekle_mlzm_id=stk_krt_id " +
                "and ekstra_mlzm_ekle_adsyon_no='" + adisyonNo + "'";
            sqlAdp.Fill(urunler);
            sqlCon.Close();
            #endregion

            if (urunler.Rows.Count > 0)
            {
                StokHareketUstKayitEkle(DateTime.Today.ToString("yyyy-MM-dd"), "1", "", frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0","2", adisyonNo);
                string stkHrktUstId = baglanti.son_id("stk_hrkt_ust_tbl", "stk_hrkt_ust_id");
                for (int s = 0; s < urunler.Rows.Count; s++)
                {
                    string depo_id=SqlSonucu("select stk_depo_depo_tnm_id from stk_depo_tbl "+
                        "where stk_depo_stk_krt_id='"+urunler.Rows[s]["id"].ToString()+"' "+
                        "and stk_depo_uretim_depo='1'");
                    StokHareketAltKayitEkle(stkHrktUstId, "1", urunler.Rows[s]["id"].ToString(), urunler.Rows[s]["miktar"].ToString(), urunler.Rows[s]["birim1"].ToString(), urunler.Rows[s]["miktar"].ToString(), depo_id, "0");
                }
            }
        }

        public static void AktarReceteli(string adisyonNo)
        {
        }

        public static void SipIadeTblInsert(string adisyonNo, string stkKrtId, string miktar, string fiyat, string sip_temp_id, string kullaniciId,string zaman,string islemTip)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;
            sqlCon.Open();
            sqlCmd.CommandText = "INSERT INTO sip_iade_tbl " +
                "(sip_iade_adisyon_no, sip_iade_stk_krt_id, sip_iade_miktar, sip_iade_tutar, " +
                "sip_iade_sip_temp_id, sip_iade_ek_kllnc_tnm_id,sip_iade_ek_kayit_zaman,sip_iade_islem_tip) " +
                "VALUES (@sip_iade_adisyon_no, @sip_iade_stk_krt_id, @sip_iade_miktar, @sip_iade_tutar, " +
                "@sip_iade_sip_temp_id, @sip_iade_ek_kllnc_tnm_id,@sip_iade_ek_kayit_zaman,@sip_iade_islem_tip)";
            sqlCmd.Parameters.Clear();
            sqlCmd.Parameters.Add("@sip_iade_adisyon_no", SqlDbType.VarChar).Value = adisyonNo;
            sqlCmd.Parameters.Add("@sip_iade_stk_krt_id", SqlDbType.VarChar).Value = stkKrtId;
            sqlCmd.Parameters.Add("@sip_iade_miktar", SqlDbType.VarChar).Value = miktar.Replace(",","");
            sqlCmd.Parameters.Add("@sip_iade_tutar", SqlDbType.VarChar).Value = fiyat.Replace(",","");
            sqlCmd.Parameters.Add("@sip_iade_sip_temp_id", SqlDbType.VarChar).Value = sip_temp_id;
            sqlCmd.Parameters.Add("@sip_iade_ek_kllnc_tnm_id", SqlDbType.VarChar).Value = kullaniciId;
            sqlCmd.Parameters.Add("@sip_iade_ek_kayit_zaman", SqlDbType.VarChar).Value = zaman;
            sqlCmd.Parameters.Add("@sip_iade_islem_tip", SqlDbType.VarChar).Value = islemTip;

            if (sqlCmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show(Dil.MetinCevir(Dil.MetinCevir("Kayıt işlemi gerçekleşmedi!")), Dil.MetinCevir(Dil.MetinCevir("HATA:insert sip_iade_tbl")));
            }
            else
            {
                //sip_temp_tbl tablosundan iade alınan ürünü sil
                sqlCumlesiYolla("delete from sip_temp_tbl where sip_temp_id='" + sip_temp_id + "'");
            }
            sqlCon.Close();

           
        }
        public static void SipIptalTblInsertAdetli(string adisyonNo, string stkKrtId, string miktar, string fiyat, string sip_temp_id, string kullaniciId, string zaman, string islemTip, string esasmiktar, string esastutar)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;
            sqlCon.Open();
            sqlCmd.Parameters.Clear();
            sqlCmd.CommandText = "INSERT INTO sip_iptal_tbl " +
                "(sip_iptal_adisyon_no, sip_iptal_stk_krt_id, sip_iptal_miktar, sip_iptal_tutar, " +
                "sip_iptal_sip_temp_id, sip_iptal_ek_kllnc_tnm_id,sip_iptal_ek_kayit_zaman,sip_iptal_islem_tip) " +
                "VALUES (@sip_iptal_adisyon_no, @sip_iptal_stk_krt_id, @sip_iptal_miktar, @sip_iptal_tutar, " +
                "@sip_iptal_sip_temp_id, @sip_iptal_ek_kllnc_tnm_id,@sip_iptal_ek_kayit_zaman,@sip_iptal_islem_tip)";
            sqlCmd.Parameters.Add("@sip_iptal_adisyon_no", SqlDbType.VarChar).Value = adisyonNo;
            sqlCmd.Parameters.Add("@sip_iptal_stk_krt_id", SqlDbType.VarChar).Value = stkKrtId;
            sqlCmd.Parameters.Add("@sip_iptal_miktar", SqlDbType.VarChar).Value = esasmiktar.Replace(",", "");
            sqlCmd.Parameters.Add("@sip_iptal_tutar", SqlDbType.VarChar).Value = esastutar.Replace(",", ""); ;
            sqlCmd.Parameters.Add("@sip_iptal_sip_temp_id", SqlDbType.VarChar).Value = sip_temp_id;
            sqlCmd.Parameters.Add("@sip_iptal_ek_kllnc_tnm_id", SqlDbType.VarChar).Value = kullaniciId;
            sqlCmd.Parameters.Add("@sip_iptal_ek_kayit_zaman", SqlDbType.VarChar).Value = zaman;
            sqlCmd.Parameters.Add("@sip_iptal_islem_tip", SqlDbType.VarChar).Value = islemTip;

            if (sqlCmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show(Dil.MetinCevir("Kayıt işlemi gerçekleşmedi!"), Dil.MetinCevir("HATA:insert sip_iade_tbl"));
            }
            sqlCon.Close();


        }
        public static void SipIadeTblInsertAdetli(string adisyonNo, string stkKrtId, string miktar, string fiyat, string sip_temp_id, string kullaniciId, string zaman, string islemTip,string esasmiktar,string esastutar)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;
            sqlCon.Open();
            sqlCmd.CommandText = "INSERT INTO sip_iade_tbl " +
                "(sip_iade_adisyon_no, sip_iade_stk_krt_id, sip_iade_miktar, sip_iade_tutar, " +
                "sip_iade_sip_temp_id, sip_iade_ek_kllnc_tnm_id,sip_iade_ek_kayit_zaman,sip_iade_islem_tip) " +
                "VALUES (@sip_iade_adisyon_no, @sip_iade_stk_krt_id, @sip_iade_miktar, @sip_iade_tutar, " +
                "@sip_iade_sip_temp_id, @sip_iade_ek_kllnc_tnm_id,@sip_iade_ek_kayit_zaman,@sip_iade_islem_tip)";
            sqlCmd.Parameters.Clear();
            sqlCmd.Parameters.Add("@sip_iade_adisyon_no", SqlDbType.VarChar).Value = adisyonNo;
            sqlCmd.Parameters.Add("@sip_iade_stk_krt_id", SqlDbType.VarChar).Value = stkKrtId;
            sqlCmd.Parameters.Add("@sip_iade_miktar", SqlDbType.VarChar).Value = esasmiktar.Replace(",", "");
            sqlCmd.Parameters.Add("@sip_iade_tutar", SqlDbType.VarChar).Value = esastutar.Replace(",", "");
            sqlCmd.Parameters.Add("@sip_iade_sip_temp_id", SqlDbType.VarChar).Value = sip_temp_id;
            sqlCmd.Parameters.Add("@sip_iade_ek_kllnc_tnm_id", SqlDbType.VarChar).Value = kullaniciId;
            sqlCmd.Parameters.Add("@sip_iade_ek_kayit_zaman", SqlDbType.VarChar).Value = zaman;
            sqlCmd.Parameters.Add("@sip_iade_islem_tip", SqlDbType.VarChar).Value = islemTip;

            if (sqlCmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show(Dil.MetinCevir(Dil.MetinCevir("Kayıt işlemi gerçekleşmedi!")), Dil.MetinCevir(Dil.MetinCevir("HATA:insert sip_iade_tbl")));
            }
            else
            {
                //sip_temp_tbl tablosundan iade alınan ürünü sil
                if(Convert.ToDouble(miktar)==Convert.ToDouble(esasmiktar))
                sqlCumlesiYolla("delete from sip_temp_tbl where sip_temp_id='" + sip_temp_id + "'");
                else
                sqlCumlesiYolla("update sip_temp_tbl set sip_temp_miktar=(" +  miktar.Replace(",", "")+ "-" + esasmiktar + "),sip_temp_tutar=(" + fiyat.Replace(",", "") + "-" + esastutar.Replace(",", "") + ") where sip_temp_id='" + sip_temp_id + "'");
            }
            sqlCon.Close();


        }

        public static void SipIadeAltTblInsert(string adisyonNo, string stkKrtId, string miktar, string fiyat, string sip_temp_alt_id,string sip_temp_id, string kullaniciId, string zaman,string islemTip)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;
            sqlCon.Open();
            sqlCmd.CommandText = "INSERT INTO sip_iade_alt_tbl " +
                "(sip_iade_alt_adisyon_no, sip_iade_alt_stk_krt_id, sip_iade_alt_miktar, sip_iade_alt_tutar, " +
                "sip_iade_alt_sip_temp_alt_id,sip_iade_alt_sip_temp_id, sip_iade_alt_ek_kllnc_tnm_id,"+
                "sip_iade_alt_ek_kayit_zaman,sip_iade_alt_islem_tip) " +
                "VALUES (@sip_iade_alt_adisyon_no, @sip_iade_alt_stk_krt_id, @sip_iade_alt_miktar, @sip_iade_alt_tutar, " +
                "@sip_iade_alt_sip_temp_alt_id, @sip_iade_alt_sip_temp_id,@sip_iade_alt_ek_kllnc_tnm_id,"+
                "@sip_iade_alt_ek_kayit_zaman,@sip_iade_alt_islem_tip)";
            sqlCmd.Parameters.Add("@sip_iade_alt_adisyon_no", SqlDbType.VarChar).Value = adisyonNo;
            sqlCmd.Parameters.Add("@sip_iade_alt_stk_krt_id", SqlDbType.VarChar).Value = stkKrtId;
            sqlCmd.Parameters.Add("@sip_iade_alt_miktar", SqlDbType.VarChar).Value = miktar.Replace(",","");
            sqlCmd.Parameters.Add("@sip_iade_alt_tutar", SqlDbType.VarChar).Value = fiyat.Replace(",","");
            sqlCmd.Parameters.Add("@sip_iade_alt_sip_temp_alt_id", SqlDbType.VarChar).Value = sip_temp_alt_id;
            sqlCmd.Parameters.Add("@sip_iade_alt_sip_temp_id", SqlDbType.VarChar).Value = sip_temp_id;
            sqlCmd.Parameters.Add("@sip_iade_alt_ek_kllnc_tnm_id", SqlDbType.VarChar).Value = kullaniciId;
            sqlCmd.Parameters.Add("@sip_iade_alt_ek_kayit_zaman", SqlDbType.VarChar).Value = zaman;
            sqlCmd.Parameters.Add("@sip_iade_alt_islem_tip", SqlDbType.VarChar).Value = islemTip;

            if (sqlCmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show(Dil.MetinCevir("Kayıt işlemi gerçekleşmedi!"), Dil.MetinCevir("HATA:insert sip_iade_tbl"));
            }
            else
            {
                //sip_temp_alt_tbl tablosundan iade alınan ürünü sil
                sqlCumlesiYolla("delete from sip_temp_alt_tbl where sip_temp_alt_id='" + sip_temp_alt_id + "'");
            }
            sqlCon.Close();


        }

        public static void SipIptalTblInsert(string adisyonNo, string stkKrtId, string miktar, string fiyat, string sip_temp_id, string kullaniciId, string zaman, string islemTip)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;
            sqlCon.Open();
            sqlCmd.Parameters.Clear();
            sqlCmd.CommandText = "INSERT INTO sip_iptal_tbl " +
                "(sip_iptal_adisyon_no, sip_iptal_stk_krt_id, sip_iptal_miktar, sip_iptal_tutar, " +
                "sip_iptal_sip_temp_id, sip_iptal_ek_kllnc_tnm_id,sip_iptal_ek_kayit_zaman,sip_iptal_islem_tip) " +
                "VALUES (@sip_iptal_adisyon_no, @sip_iptal_stk_krt_id, @sip_iptal_miktar, @sip_iptal_tutar, " +
                "@sip_iptal_sip_temp_id, @sip_iptal_ek_kllnc_tnm_id,@sip_iptal_ek_kayit_zaman,@sip_iptal_islem_tip)";
            sqlCmd.Parameters.Add("@sip_iptal_adisyon_no", SqlDbType.VarChar).Value = adisyonNo;
            sqlCmd.Parameters.Add("@sip_iptal_stk_krt_id", SqlDbType.VarChar).Value = stkKrtId;
            sqlCmd.Parameters.Add("@sip_iptal_miktar", SqlDbType.VarChar).Value = miktar.Replace(",","");
            sqlCmd.Parameters.Add("@sip_iptal_tutar", SqlDbType.VarChar).Value = fiyat.Replace(",",""); ;
            sqlCmd.Parameters.Add("@sip_iptal_sip_temp_id", SqlDbType.VarChar).Value = sip_temp_id;
            sqlCmd.Parameters.Add("@sip_iptal_ek_kllnc_tnm_id", SqlDbType.VarChar).Value = kullaniciId;
            sqlCmd.Parameters.Add("@sip_iptal_ek_kayit_zaman", SqlDbType.VarChar).Value = zaman;
            sqlCmd.Parameters.Add("@sip_iptal_islem_tip", SqlDbType.VarChar).Value = islemTip;

            if (sqlCmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show(Dil.MetinCevir("Kayıt işlemi gerçekleşmedi!"), Dil.MetinCevir("HATA:insert sip_iade_tbl"));
            }
            sqlCon.Close();


        }

        public static void SipIptalAltTblInsert(string adisyonNo, string stkKrtId, string miktar, string fiyat, string sip_temp_alt_id, string sip_temp_id, string kullaniciId, string zaman, string islemTip)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;
            sqlCon.Open();
            sqlCmd.CommandText = "INSERT INTO sip_iptal_alt_tbl " +
                "(sip_iptal_alt_adisyon_no, sip_iptal_alt_stk_krt_id, sip_iptal_alt_miktar, sip_iptal_alt_tutar, " +
                "sip_iptal_alt_sip_temp_alt_id,sip_iptal_alt_sip_temp_id, sip_iptal_alt_ek_kllnc_tnm_id," +
                "sip_iptal_alt_ek_kayit_zaman,sip_iptal_alt_islem_tip) " +
                "VALUES (@sip_iptal_alt_adisyon_no, @sip_iptal_alt_stk_krt_id, @sip_iptal_alt_miktar, @sip_iptal_alt_tutar, " +
                "@sip_iptal_alt_sip_temp_alt_id, @sip_iptal_alt_sip_temp_id,@sip_iptal_alt_ek_kllnc_tnm_id," +
                "@sip_iptal_alt_ek_kayit_zaman,@sip_iptal_alt_islem_tip)";
            sqlCmd.Parameters.Add("@sip_iptal_alt_adisyon_no", SqlDbType.VarChar).Value = adisyonNo;
            sqlCmd.Parameters.Add("@sip_iptal_alt_stk_krt_id", SqlDbType.VarChar).Value = stkKrtId;
            sqlCmd.Parameters.Add("@sip_iptal_alt_miktar", SqlDbType.VarChar).Value = miktar.Replace(",","");
            sqlCmd.Parameters.Add("@sip_iptal_alt_tutar", SqlDbType.VarChar).Value = fiyat.Replace(",","");
            sqlCmd.Parameters.Add("@sip_iptal_alt_sip_temp_alt_id", SqlDbType.VarChar).Value = sip_temp_alt_id;
            sqlCmd.Parameters.Add("@sip_iptal_alt_sip_temp_id", SqlDbType.VarChar).Value = sip_temp_id;
            sqlCmd.Parameters.Add("@sip_iptal_alt_ek_kllnc_tnm_id", SqlDbType.VarChar).Value = kullaniciId;
            sqlCmd.Parameters.Add("@sip_iptal_alt_ek_kayit_zaman", SqlDbType.VarChar).Value = zaman;
            sqlCmd.Parameters.Add("@sip_iptal_alt_islem_tip", SqlDbType.VarChar).Value = islemTip;

            if (sqlCmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show(Dil.MetinCevir("Kayıt işlemi gerçekleşmedi!"), Dil.MetinCevir("HATA:insert sip_iade_tbl"));
            }
            else
            {
                //sip_temp_alt_tbl tablosundan iptal edilen ürünü sil
                sqlCumlesiYolla("delete from sip_temp_alt_tbl where sip_temp_alt_id='" + sip_temp_alt_id + "' and sip_temp_alt_adisyon_no='"+adisyonNo+"'");
            }
            sqlCon.Close();


        }


        public static void kullaniciYetkiKontrolButon(string kullaniciId, string yetkiId, Button buton,string gonderen)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "SELECT kullanici_yetki_durum as durum " +
                "from kullanici_yetki_tbl where kullanici_yetki_id='" + kullaniciId + "' " +
                "and kullanici_yetki_id='" + yetkiId + "'";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                if (dr["durum"].ToString() == "1")
                {
                    buton.Enabled = true;
                    buton.Image = null; 
                }
                else
                {
                    buton.Enabled = false;
                    if (gonderen=="1")
                    {
                       // buton.Image = global::RESISFRONT.Properties.Resources.pasif3;
                    }
                    else
                    {

                    }
                    
                }
            }
        }
        public static void SipTempMenuTblInsert(string urunId, string sipTempId, string adisyonNo, string kullaniciId, string kayitZaman)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;

            DataTable icerikTbl = TabloyaCek("select menu_tnm_icerik_id as id,menu_tnm_miktar as miktar "+
                "from menu_tnm_tbl where menu_tnm_urun_id='"+urunId+"' and menu_tnm_durum='1'");
            for (int s = 0; s < icerikTbl.Rows.Count; s++)
            {
                sqlCmd.Parameters.Clear();
                sqlCon.Open();
                sqlCmd.CommandText = "INSERT INTO sip_temp_menu_tbl " +
                    "(sip_temp_menu_urun_id,sip_temp_menu_icerik_id,sip_temp_menu_miktar,sip_temp_menu_sip_temp_id," +
                    "sip_temp_menu_adisyon_no,sip_temp_menu_ek_kllnc_tnm_id,sip_temp_menu_ek_kayit_zaman) " +
                    "VALUES (@sip_temp_menu_urun_id,@sip_temp_menu_icerik_id,@sip_temp_menu_miktar,@sip_temp_menu_sip_temp_id," +
                    "@sip_temp_menu_adisyon_no,@sip_temp_menu_ek_kllnc_tnm_id,@sip_temp_menu_ek_kayit_zaman)";
                sqlCmd.Parameters.Add("@sip_temp_menu_urun_id", SqlDbType.VarChar).Value = urunId;
                sqlCmd.Parameters.Add("@sip_temp_menu_icerik_id", SqlDbType.VarChar).Value = icerikTbl.Rows[s]["id"].ToString();
                sqlCmd.Parameters.Add("@sip_temp_menu_miktar", SqlDbType.VarChar).Value = icerikTbl.Rows[s]["miktar"].ToString();
                sqlCmd.Parameters.Add("@sip_temp_menu_sip_temp_id", SqlDbType.VarChar).Value = sipTempId;
                sqlCmd.Parameters.Add("@sip_temp_menu_adisyon_no", SqlDbType.VarChar).Value = adisyonNo;
                sqlCmd.Parameters.Add("@sip_temp_menu_ek_kllnc_tnm_id", SqlDbType.VarChar).Value = kullaniciId;
                sqlCmd.Parameters.Add("@sip_temp_menu_ek_kayit_zaman", SqlDbType.VarChar).Value = kayitZaman;

                if (sqlCmd.ExecuteNonQuery() < 1)
                {
                    MessageBox.Show(Dil.MetinCevir("Kayıt işlemi gerçekleşmedi!"), Dil.MetinCevir("HATA:insert sip_iade_tbl"));
                }
                sqlCon.Close();
            }
        }

        public static void SipTempMenuDegisimTblInsert(string urunId, string eskiIcerikId, string yeniIcerikId,string sipTempMenuId ,string sipTempId, string adisyonNo, string kullaniciId, string kayitZaman)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;
            sqlCon.Open();
            sqlCmd.CommandText = "INSERT INTO sip_temp_menu_degisim_tbl " +
                "(sip_temp_menu_degisim_urun_id,sip_temp_menu_degisim_eski_icerik_id,"+
                "sip_temp_menu_degisim_yeni_icerik_id,sip_temp_menu_degisim_sip_temp_menu_id," +
                "sip_temp_menu_degisim_sip_temp_id,sip_temp_menu_degisim_adisyon_no,sip_temp_menu_degisim_ek_kllnc_tnm_id,"+
                "sip_temp_menu_degisim_ek_kayit_zaman) " +
                "VALUES (@sip_temp_menu_degisim_urun_id,@sip_temp_menu_degisim_eski_icerik_id," +
                "@sip_temp_menu_degisim_yeni_icerik_id,@sip_temp_menu_degisim_sip_temp_menu_id," +
                "@sip_temp_menu_degisim_sip_temp_id,@sip_temp_menu_degisim_adisyon_no,@sip_temp_menu_degisim_ek_kllnc_tnm_id," +
                "@sip_temp_menu_degisim_ek_kayit_zaman)";
            sqlCmd.Parameters.Add("@sip_temp_menu_degisim_urun_id", SqlDbType.VarChar).Value = urunId;
            sqlCmd.Parameters.Add("@sip_temp_menu_degisim_eski_icerik_id", SqlDbType.VarChar).Value = eskiIcerikId;
            sqlCmd.Parameters.Add("@sip_temp_menu_degisim_yeni_icerik_id", SqlDbType.VarChar).Value = yeniIcerikId;
            sqlCmd.Parameters.Add("@sip_temp_menu_degisim_sip_temp_menu_id", SqlDbType.VarChar).Value = sipTempMenuId;
            sqlCmd.Parameters.Add("@sip_temp_menu_degisim_sip_temp_id", SqlDbType.VarChar).Value = sipTempId;
            sqlCmd.Parameters.Add("@sip_temp_menu_degisim_adisyon_no", SqlDbType.VarChar).Value = adisyonNo;
            sqlCmd.Parameters.Add("@sip_temp_menu_degisim_ek_kllnc_tnm_id", SqlDbType.VarChar).Value = kullaniciId;
            sqlCmd.Parameters.Add("@sip_temp_menu_degisim_ek_kayit_zaman", SqlDbType.VarChar).Value = kayitZaman;

            if (sqlCmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show(Dil.MetinCevir("Kayıt işlemi gerçekleşmedi!"), Dil.MetinCevir("HATA:insert sip_temp_menu_degisim_tbl"));
            }
            else
            {
                sqlCumlesiYolla("update sip_temp_menu_tbl set sip_temp_menu_icerik_id='"+yeniIcerikId+"' "+
                    "where sip_temp_menu_id='"+sipTempMenuId+"'");
            }
            sqlCon.Close();
        }

        public static void SipTempMenudenCikar(string urunId, string eskiIcerikId, string sipTempMenuId, string sipTempId, string adisyonNo, string kullaniciId, string kayitZaman)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;
            sqlCon.Open();
            sqlCmd.CommandText = "INSERT INTO sip_temp_menu_degisim_tbl " +
                "(sip_temp_menu_degisim_urun_id,sip_temp_menu_degisim_eski_icerik_id," +
                "sip_temp_menu_degisim_yeni_icerik_id,sip_temp_menu_degisim_sip_temp_menu_id," +
                "sip_temp_menu_degisim_sip_temp_id,sip_temp_menu_degisim_adisyon_no,sip_temp_menu_degisim_ek_kllnc_tnm_id," +
                "sip_temp_menu_degisim_ek_kayit_zaman) " +
                "VALUES (@sip_temp_menu_degisim_urun_id,@sip_temp_menu_degisim_eski_icerik_id," +
                "@sip_temp_menu_degisim_yeni_icerik_id,@sip_temp_menu_degisim_sip_temp_menu_id," +
                "@sip_temp_menu_degisim_sip_temp_id,@sip_temp_menu_degisim_adisyon_no,@sip_temp_menu_degisim_ek_kllnc_tnm_id," +
                "@sip_temp_menu_degisim_ek_kayit_zaman)";
            sqlCmd.Parameters.Add("@sip_temp_menu_degisim_urun_id", SqlDbType.VarChar).Value = urunId;
            sqlCmd.Parameters.Add("@sip_temp_menu_degisim_eski_icerik_id", SqlDbType.VarChar).Value = eskiIcerikId;
            sqlCmd.Parameters.Add("@sip_temp_menu_degisim_yeni_icerik_id", SqlDbType.VarChar).Value = "0";
            sqlCmd.Parameters.Add("@sip_temp_menu_degisim_sip_temp_menu_id", SqlDbType.VarChar).Value = sipTempMenuId;
            sqlCmd.Parameters.Add("@sip_temp_menu_degisim_sip_temp_id", SqlDbType.VarChar).Value = sipTempId;
            sqlCmd.Parameters.Add("@sip_temp_menu_degisim_adisyon_no", SqlDbType.VarChar).Value = adisyonNo;
            sqlCmd.Parameters.Add("@sip_temp_menu_degisim_ek_kllnc_tnm_id", SqlDbType.VarChar).Value = kullaniciId;
            sqlCmd.Parameters.Add("@sip_temp_menu_degisim_ek_kayit_zaman", SqlDbType.VarChar).Value = kayitZaman;

            if (sqlCmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show(Dil.MetinCevir("Kayıt işlemi gerçekleşmedi!"), Dil.MetinCevir("HATA:insert sip_temp_menu_degisim_tbl"));
            }
            else
            {
                sqlCumlesiYolla("delete from sip_temp_menu_tbl where sip_temp_menu_id='" + sipTempMenuId + "'");
            }
            sqlCon.Close();
        }

        public static void SipTempKmpTblInsert(string sip_temp_id,string adisyonNo, string stkKrtId, string tur, string mlzmId, string mlzmMiktar, string mlzmTutar, string kullaniciId, string kayitZaman,string baglantiId)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = adres2();
            sqlCmd.Connection = sqlCon;
            sqlCon.Open();
            sqlCmd.CommandText = "INSERT INTO sip_temp_kmp_tbl " +
                "(sip_temp_kmp_sip_temp_id, sip_temp_kmp_adisyon_no, sip_temp_kmp_tur, sip_temp_kmp_stk_krt_id, " +
                "sip_temp_kmp_mlzm_id,sip_temp_kmp_mlzm_miktar,sip_temp_kmp_mlzm_tutar," +
                "sip_temp_kmp_ek_kllnc_tnm_id,sip_temp_kmp_ek_kayit_zaman,sip_temp_kmp_baglanti_id) " +
                "VALUES (@sip_temp_kmp_sip_temp_id, @sip_temp_kmp_adisyon_no, @sip_temp_kmp_tur, @sip_temp_kmp_stk_krt_id, " +
                "@sip_temp_kmp_mlzm_id,@sip_temp_kmp_mlzm_miktar,@sip_temp_kmp_mlzm_tutar," +
                "@sip_temp_kmp_ek_kllnc_tnm_id,@sip_temp_kmp_ek_kayit_zaman,@sip_temp_kmp_baglanti_id)";
            sqlCmd.Parameters.Add("@sip_temp_kmp_sip_temp_id", SqlDbType.VarChar).Value = sip_temp_id;
            sqlCmd.Parameters.Add("@sip_temp_kmp_adisyon_no", SqlDbType.VarChar).Value = adisyonNo;
            sqlCmd.Parameters.Add("@sip_temp_kmp_tur", SqlDbType.VarChar).Value = tur;
            sqlCmd.Parameters.Add("@sip_temp_kmp_stk_krt_id", SqlDbType.VarChar).Value = stkKrtId;            
            sqlCmd.Parameters.Add("@sip_temp_kmp_mlzm_id", SqlDbType.VarChar).Value = mlzmId;
            sqlCmd.Parameters.Add("@sip_temp_kmp_mlzm_miktar", SqlDbType.VarChar).Value = mlzmMiktar.Replace(",","");
            sqlCmd.Parameters.Add("@sip_temp_kmp_mlzm_tutar", SqlDbType.VarChar).Value = mlzmTutar.Replace(",", "");
            sqlCmd.Parameters.Add("@sip_temp_kmp_ek_kllnc_tnm_id", SqlDbType.VarChar).Value = kullaniciId;
            sqlCmd.Parameters.Add("@sip_temp_kmp_ek_kayit_zaman", SqlDbType.VarChar).Value = kayitZaman;
            sqlCmd.Parameters.Add("@sip_temp_kmp_baglanti_id", SqlDbType.VarChar).Value = baglantiId;           

            if (sqlCmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show(Dil.MetinCevir("Kayıt işlemi gerçekleşmedi!"), Dil.MetinCevir("HATA:insert sip_temp_kmp_tbl"));
            }
            sqlCon.Close();
        }


        public static void StokHareketUstKayitEkle(string tarih, string tur, string aciklama, string kullaniciId, string kayitZaman, string sistem, string baglantiTip, string baglantiId)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = baglanti.adres2();
            sqlCmd.Connection = sqlCon;

            sqlCon.Open();
            sqlCmd.CommandText = "insert into stk_hrkt_ust_tbl (stk_hrkt_ust_tarih,stk_hrkt_ust_tur," +
                "stk_hrkt_ust_aciklama,stk_hrkt_ust_ek_kllnc_tnm_id,stk_hrkt_ust_ek_kayit_zaman," +
                "stk_hrkt_ust_sistem,stk_hrkt_ust_baglanti_tip,stk_hrkt_ust_baglanti_id) " +
                "values ('" + tarih + "','" + tur + "','" + aciklama + "','" + kullaniciId + "'," +
                "'" + kayitZaman + "','" + sistem + "','" + baglantiTip + "','" + baglantiId + "')";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();
        }

        public static void StokHareketAltKayitEkle(string ustId, string hareketTip, string stokId, string miktar, string birimId, string netMiktar, string depoId1, string depoId2)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = baglanti.adres2();
            sqlCmd.Connection = sqlCon;

            sqlCon.Open();
            sqlCmd.CommandText = "insert into stk_hrkt_alt_tbl (stk_hrkt_alt_ust_id,stk_hrkt_alt_stk_krt_id," +
                "stk_hrkt_alt_miktar,stk_hrkt_alt_birim_id,stk_hrkt_alt_net_miktar,stk_hrkt_alt_depo_tnm_id_1," +
                "stk_hrkt_alt_depo_tnm_id_2) " +
                "values ('" + ustId + "','" + stokId + "','" + miktar.Replace(",", "") + "','" + birimId + "'," +
                "'" + netMiktar.Replace(",", "") + "','" + depoId1 + "','" + depoId2 + "')";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();

            #region depoların stok miktarlarının güncellenmesi

            if (hareketTip == "0" || hareketTip == "3")
            {
                #region giren miktarı güncelle (+)
                StokMiktarGuncelle(stokId, "stk_krt_giren_miktar", "0", netMiktar);
                #endregion
                #region deponun miktarını güncelle(giren)
                StokDepoMiktarGuncelle(stokId, depoId1, "0", netMiktar.ToString());
                #endregion

            }
            if (hareketTip == "1")
            {
                #region cikan miktarı güncelle (+)
                StokMiktarGuncelle(stokId, "stk_krt_cikan_miktar", "0", netMiktar);
                #endregion
                #region deponun miktarını güncelle(çıkan)
                StokDepoMiktarGuncelle(stokId, depoId1, netMiktar, "0");
                #endregion

            }
            if (hareketTip == "2")
            {
                #region deponun miktarını güncelle(çıkan)
                StokDepoMiktarGuncelle(stokId, depoId1, netMiktar, "0");
                #endregion
                #region deponun miktarını güncelle(giren)
                StokDepoMiktarGuncelle(stokId, depoId2, "0", netMiktar);
                #endregion
            }
            #endregion
        }

        public static void StokMiktarGuncelle(string stk_krt_id, string alanAd, string eskiMiktar, string yeniMiktar)
        {
            double stokEskiMiktar = 0;
            double stokYeniMiktar = 0;
            string miktar = SqlSonucu("select " + alanAd + " from stk_krt_tbl " +
                "where stk_krt_id='" + stk_krt_id + "'");
            if (miktar == "")
            {
                miktar = "0";
            }
            stokEskiMiktar = Convert.ToDouble(miktar);
            stokYeniMiktar = (stokEskiMiktar - Convert.ToDouble(eskiMiktar)) + Convert.ToDouble(yeniMiktar);
            sqlCumlesiYolla("update stk_krt_tbl set " + alanAd + "='" + stokYeniMiktar.ToString() + "' " +
                "where stk_krt_id='" + stk_krt_id + "'");
        }

        public static void StokDepoMiktarGuncelle(string stk_id, string depo_id, string cikanMiktar, string girenMiktar)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = baglanti.adres2();
            sqlCmd.Connection = sqlCon;

            double stokEskiMiktar = 0;
            double stokYeniMiktar = 0;
            string id = "";
            string mevcut = "0";

            sqlCon.Open();
            sqlCmd.CommandText = "select stk_depo_miktar_id,stk_depo_miktar_miktar from stk_depo_miktar_tbl " +
                "where stk_depo_miktar_stk_krt_id='" + stk_id + "' and stk_depo_miktar_depo_tnm_id='" + depo_id + "'";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            if (dr.Read())
            {
                id = dr["stk_depo_miktar_id"].ToString();
                mevcut = dr["stk_depo_miktar_miktar"].ToString();
            }
            sqlCon.Close();
            stokEskiMiktar = Convert.ToDouble(mevcut);
            stokYeniMiktar = (stokEskiMiktar - Convert.ToDouble(cikanMiktar)) + Convert.ToDouble(girenMiktar);
            if (id == "")
            {
                sqlCumlesiYolla("insert into stk_depo_miktar_tbl (stk_depo_miktar_stk_krt_id," +
                    "stk_depo_miktar_depo_tnm_id,stk_depo_miktar_miktar) values ('" + stk_id + "','" + depo_id + "'," +
                    "'" + stokYeniMiktar + "')");
            }
            else
            {
                sqlCumlesiYolla("update stk_depo_miktar_tbl set stk_depo_miktar_miktar='" + stokYeniMiktar.ToString() + "' " +
                    "where stk_depo_miktar_id='" + id + "'");
            }
        }

        public static void CariBakiyeSil(string adisyonNo)
        {
            try
            {
                if (Convert.ToInt32(adisyonNo) > 0)
                {
                    sqlCumlesiYolla("delete from cr_bky_tbl where cr_bky_adisyon_no='" + adisyonNo + "' and cr_bky_islem_turu='ADİSYON'");
                }
                  
            }
            catch(Exception ex)
            {
                MessageBox.Show(Dil.MetinCevir("Bir Hata Oluştu.")+ex);
            }
        }

        public static void HesapHareketSil(string adisyonNo)
        {
            sqlCumlesiYolla("delete from hsp_hrkt_tbl where hsp_hrkt_adisyon_no='" + adisyonNo + "'");
        }

        public static void OdemeTblSil(string adisyonNo)
        {
            sqlCumlesiYolla("delete from odeme_tbl where odeme_adisyon_no='" + adisyonNo + "'");
        }

        public static string yazıyla(string tex, string Brm1, string Brm2, string hane)
        {
            bool krs = false;
            if (Convert.ToInt32(hane) > 0 && Brm2.Length > 0)
            {
                krs = true;

            }
            string[] split = null;
            string b = tex;
            split = b.Split('.');
            string[] okunan = new string[9] { "", "", "", "", "", "", "", "", "" };
            string tamOkunan = "";
            int say = 0;
            foreach (string s in split)
            {
                //yazıyla="";
                string gercek = s;
                tex = s;
                if (say > 0 && krs == true)
                {
                    try
                    {
                        tex = tex.Substring(0, Convert.ToInt32(hane));
                    }
                    catch
                    {
                        //tex=tex;
                    }
                    gercek = tex;



                }
                string[] bir = new string[10] { "", "Bir", "İki", "Üç", "Dört", "Beş", "Altı", "Yedi", "Sekiz", "Dokuz" };
                string[] onluk = new string[10] { "", "On", "Yirmi", "Otuz", "Kırk", "Elli", "Atmış", "Yetmiş", "Seksen", "Doksan" };
                string[] yuzluk = new string[10] { "", "Yüz", "İkiYüz", "ÜçYüz", "DörtYüz", "BeşYüz", "AltıYüz", "YediYüz", "SekizYüz", "DokuzYüz" };
                string[] ucluk = new string[9] { "", "", "Bin", "Milyon", "Milyar", "Trilyon", "Katrilyon", "Kentrilyon", "Abartıyon" };
                if (tex.Length % 3 == 1)
                {
                    tex = "00" + tex;
                }
                if (tex.Length % 3 == 2)
                {
                    tex = "0" + tex;
                }
                int k = 0;
                string yazıyla = "";
                string x = "";
                string c = "";
                double top = Math.Round(Math.Round(tex.Length + 0.4, 0) / 3, 0);
                for (int i = Convert.ToInt32(top.ToString("0.")); i >= 1; i--)
                {
                    k = k + 1;
                    string a1 = tex.Substring((i * 3) - 3, 1);
                    string a2 = tex.Substring((i * 3) - 2, 1);
                    string a3 = tex.Substring((i * 3) - 1, 1);

                    x = yuzluk[Convert.ToInt32(a1)] + onluk[Convert.ToInt32(a2)] + bir[Convert.ToInt32(a3)];
                    x = x.Trim();
                    if (x == "")
                    {
                        c = ucluk[0];
                    }
                    else
                    {
                        c = ucluk[k];
                    }
                    a1 = tex.Substring((i * 3) - 3, 1);
                    a2 = tex.Substring((i * 3) - 2, 1);
                    a3 = tex.Substring((i * 3) - 1, 1);
                    if (i == 1 && a3 == "1" && gercek.Length == 4)
                    {
                        a3 = "0";
                    }
                    yazıyla = yuzluk[Convert.ToInt32(a1)] + onluk[Convert.ToInt32(a2)] + bir[Convert.ToInt32(a3)] + c + yazıyla;

                }
                okunan[say] = yazıyla;
                say++;

                if (krs == true)
                {
                    if (okunan[0] != "" && okunan[1] != "")
                    {
                        tamOkunan = okunan[0] + Brm1 + okunan[1] + Brm2;
                    }
                    else if (okunan[0] == "" && okunan[1] != "")
                    {
                        tamOkunan = okunan[1] + Brm2;
                    }
                    else if (okunan[0] != "" && okunan[1] == "")
                    {
                        tamOkunan = okunan[0] + Brm1;
                    }
                    else if (okunan[0] == "" && okunan[1] == "")
                    {
                        tamOkunan = "0" + Brm1;
                    }
                }
                else
                {
                    tamOkunan = okunan[0] + Brm1;

                }

            }
            return tamOkunan;//yazıyla;
        }

       
    }
   
}

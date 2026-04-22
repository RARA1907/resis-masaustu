using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Drawing.Printing;
using System.IO.Ports;
using System.Threading;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Net;
using System.Net.Sockets;
using RESISFRONT.yemweb;
using System.Xml;
using System.Xml.XPath;
using System.ServiceModel;
//using System.Xml.Linq;

namespace RESISFRONT
{
    public partial class frmyemeksepetisiparis : Form
    {
        public static string sip_temp_sira = "0"; 
        string adres1 = "";
        string adres2 = "";
        string adres3 = "";
        string yemmusad, yemmusadres,pors,atananyazici,porsiyonmu,adkul, yemmustel ,yemsepettutar,yemsepetindirim,yemsepetnot,yemsepetorderid= "";
        string yeniad = "";
        static string ConnStr = baglanti.adres;
        static SqlConnection MySqlConn = new SqlConnection(ConnStr);
        public static string selfmasanotip = "";
        static SqlConnection MySqlConnekle = new SqlConnection(ConnStr);
        static SqlConnection mycon = new SqlConnection(ConnStr);
        static SqlCommand MySqlCmd = new SqlCommand("", MySqlConn);
        static SqlCommand MySqlCmd1 = new SqlCommand("", MySqlConnekle);
        static SqlDataReader MySqlRdr;
        static SqlConnection MySqlConnprint = new SqlConnection(ConnStr);
        static SqlCommand MySqlCmdprint = new SqlCommand("", MySqlConnprint);
        string AdisyonAcik = "";
        public static string paket_adisyon_no = "0";
        public static string musteri_id = "0";
        public string btn_tip = "0";
        public string pnot,  ptoplam, pindirim, ppaket;




        string urun_id, varolan, ekstraeklefiyat, btn_isimm;
        private int y, x;
        string odeme_id;
        private string yazmasekli, printeradi, kategroi, arti_durum, ad, masaacik, iadeidsi, telebul,yemmesajid;
      
        public string deger, adadi, urunadi, satisfiyat, kacadet, siparis_id, urunid, urun_id2, kategoriid, satisfiyat1, garsonadi, masaadi, kuver;
        public string temp_urun_id, procedureici, ekleme, temp_id, urun_adi, urun_tutari, urun_satis_fiyat,  paket_ad_yaz, kampanya_kodu;
        public string musteri_adi, musteri_adresi, musteri_tel, musteri_yenimi;

        private string diptoplambasilmis, ustbasilmis, tutari, kultip, yetki;
        private int sira, ydeger, artir;
        private string  pmasa, pmasa1, pmasa2, pgarson, pkuver, podenmis, bina, cadde, not, tel2, email, podemetipi, padisyonno, pindirimsebebi;
        private string x1, x2, y1, y2;


        public frmyemeksepetisiparis()
        {
            InitializeComponent();
        }

        private void frmyemeksepetisiparis_Load(object sender, EventArgs e)
        {
            yemeksiparis();

            eskiliste();
            PaketSiparisDoldur();
        }

        private void PaketSiparisDoldur()
        {
            #region AÇIK OLAN PAKET SİPARİŞ İŞLEMLERİ LİSTELENİYOR.
            listPaketListe.Items.Clear();
            MySqlConn.Close();
            MySqlConn.Open();
            MySqlCmd.CommandText = "select sip_detay_id as id,sip_detay_adisyon_no as adisyonNo," +
                "sip_detay_alt_adisyon as altAdisyon,sip_detay_acilis_tarih as tarih," +
                "cr_krt_kod as kod,cr_krt_unvan as ad,cr_krt_faturaadres1 as adres1," +
                "cr_krt_faturaadres2 as adres2,cr_krt_faturaadres3 as adres3," +
                "cr_krt_telefonno1 as telefon,kullanici_ad as kurye,cr_krt_id " +
                "from sip_detay_tbl " +
                "inner join cr_krt_tbl on sip_detay_cr_krt_id=cr_krt_id " +
                "inner join kullanici on sip_detay_kurye_id=kullanici_id " +
                "WHERE sip_detay_masa_durum='0' and sip_detay_hesap_tipi='2' " +
                "order by sip_detay_adisyon_no desc";

            SqlDataReader dr = MySqlCmd.ExecuteReader();
            while (dr.Read())
            {
                string tarih = Convert.ToDateTime(dr["tarih"].ToString()).ToString("HH:mm:ss");
                ListViewItem lvi = new ListViewItem(new string[]{

																		dr["adisyonNo"].ToString(),
                                                                        dr["kod"].ToString(),
																		dr["ad"].ToString(),
																		dr["adres1"].ToString()+" "+dr["adres2"].ToString()+" "+dr["adres3"].ToString(),
																		dr["telefon"].ToString(),
																		tarih,
																		dr["altAdisyon"].ToString(),
                                                                        dr["kurye"].ToString(),
                                                                        dr["cr_krt_id"].ToString(),
					}, -1);

                listPaketListe.Items.Add(lvi);
                //////int renk = listPaketListe.Items.Count - 1;
                //////if (renk % 2 == 0)
                //////{
                //////    if (dr["altAdisyon"].ToString() == "1")
                //////        listPaketListe.Items[renk].BackColor = System.Drawing.Color.PowderBlue;
                //////    else
                //////        listPaketListe.Items[renk].BackColor = System.Drawing.Color.Pink;
                //////}
                //////else
                //////{
                //////    if (dr["altAdisyon"].ToString() == "1")
                //////        listPaketListe.Items[renk].BackColor = System.Drawing.Color.MediumSlateBlue;
                //////    else
                //////        listPaketListe.Items[renk].BackColor = System.Drawing.Color.White;
                //////}
            }
            MySqlConn.Close();
            #endregion
        }

        private void eskiliste()
        {
            string ilk=DateTime.Now.ToString("yyyy-MM-dd")+" 08:00:00";
            string son=DateTime.Now.ToString("yyyy-MM-dd")+" 23:59:59";

            lsteski.Items.Clear();
            MySqlConn.Close();
            MySqlConn.Open();
            MySqlCmd.CommandText = "select * from yem_sep_ust where yem_sep_tarih between @1 and @2 ORDER BY yem_sep_order_id DESC  ";
            MySqlCmd.Parameters.Clear();
            MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = ilk;
            MySqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = son;


               SqlDataAdapter myadpt = new SqlDataAdapter(MySqlCmd);
            DataSet ds = new DataSet();
            myadpt.Fill(ds);
            DataRowCollection drc = ds.Tables[0].Rows;

            int sayi = drc.Count;
            int i = 0;
            if (sayi > 0)
            {
                foreach (DataRow dr in drc)
                {

                    ListViewItem lvi = new ListViewItem(new string[]{

																		dr["yem_sep_order_id"].ToString(),
                                                                        dr["yem_sep_kisi_adi"].ToString(),
                                                                        dr["yem_sep_kisi_adres"].ToString(),
                                                                        dr["yem_sep_kisi_tel"].ToString(),
                                                                        dr["yem_sep_tarih"].ToString(),
                                                                        dr["yem_sep_tarih"].ToString(),
                                                                        dr["yem_sep_odeme_tip"].ToString(),

					}, -1);
                    lsteski.Items.Add(lvi);


                }
            }


        }


        private void yemeksiparis()
        {
            try
            {
                lstmasa.Items.Clear();
                DataSet ds = new DataSet();
                
                com.yemeksepeti.messaging.Integration iws = new com.yemeksepeti.messaging.Integration();
                iws.AuthHeaderValue = new com.yemeksepeti.messaging.AuthHeader();
                iws.AuthHeaderValue.UserName = frmAnaForm.yemeksepeti_kuladi;
                iws.AuthHeaderValue.Password = frmAnaForm.yemeksepeti_sifre;

                string mess = iws.GetMessage();


                // MessageBox.Show(mess);
                //   textBox1.Text = mess;
                MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(iws.GetAllMessages()));

                XmlDocument doc = new XmlDocument();

                doc.Load(ms);

                XmlNodeReader reader = new XmlNodeReader(doc);


                #region şimdilik boşver
                // Create a list of the child nodes of 
                // the first node under the root
                //    XmlNodeList xnList = node.ChildNodes;

                //    for (int i = 0; i < xnList.Count; i++)
                //    {
                //        // Look for a node named CastMembers
                //        if (xnList[i].Name == "product")
                //        {
                //          MessageBox.Show(  xnList[i].InnerText);


                //            // Once/if you find it,
                //            // 1. Access its first child
                //            // 2. Create a list of its child nodes
                //            //XmlNodeList xnproduct = xnList[i].ChildNodes;
                //            // Display the values of the nodes
                //            //for (int j = 0; j < xnproduct.Count; j++)
                //            //   MessageBox.Show(xnproduct[j].InnerText);
                //        }
                //    }
                //}

                #endregion

                XmlNodeList xnList = doc.SelectNodes("/messages/order");

                foreach (XmlNode xn in xnList)
                {
                    ListViewItem lvi = new ListViewItem(new string[]{

                                                                        xn.Attributes["Id"].Value,
                                                                        xn.Attributes["CustomerName"].Value,
                                                                        xn.Attributes["Address"].Value +" "+xn.Attributes["AddressDescription"].Value ,
                                                                        xn.Attributes["CustomerPhone"].Value,
                                                                        xn.Attributes["DeliveryTime"].Value,
                                                                        xn.Attributes["OrderTotal"].Value,
                                                                        xn.Attributes["MessageId"].Value,

                                                                        
                    }, -1);
                    lstmasa.Items.Add(lvi);
                    // burada siparis daha öncedfen kayıt altına alınmışmı kontrolü yapılıyor
                    MySqlConn.Close();
                    MySqlConn.Open();
                    MySqlCmd.CommandText = "select * from yem_sep_ust where yem_sep_order_id=@1";
                    MySqlCmd.Parameters.Clear();
                    MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = xn.Attributes["Id"].Value;
                    MySqlRdr = MySqlCmd.ExecuteReader();
                    if (MySqlRdr.Read())
                    {
                    }
                    else
                    {
                        // yeni sipariiş veri tabanına kayıt yapılıyor

                        MySqlConn.Close();
                        MySqlConn.Open();
                        MySqlCmd.CommandText = "INSERT INTO yem_sep_ust (yem_sep_order_id, yem_sep_kisi_id, yem_sep_kisi_adi, yem_sep_kisi_adres, " +
                                            "yem_sep_kisi_tel, yem_sep_tarih, yem_sep_tutar, yem_sep_odeme_tip, yem_sep_not,yem_sep_durum,yem_sep_indirim_not) VALUES (@1,@2,@3,@4,@5,@6,@7,@8,@9,@10,@11)";
                        MySqlCmd.Parameters.Clear();
                        MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = xn.Attributes["Id"].Value;
                        MySqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = xn.Attributes["CustomerId"].Value;
                        MySqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = xn.Attributes["CustomerName"].Value;
                        MySqlCmd.Parameters.Add("@4", SqlDbType.VarChar).Value = xn.Attributes["Address"].Value + " " + xn.Attributes["AddressDescription"].Value;
                        MySqlCmd.Parameters.Add("@5", SqlDbType.VarChar).Value = xn.Attributes["CustomerPhone"].Value;
                        MySqlCmd.Parameters.Add("@6", SqlDbType.VarChar).Value = xn.Attributes["DeliveryTime"].Value;
                        MySqlCmd.Parameters.Add("@7", SqlDbType.VarChar).Value = xn.Attributes["OrderTotal"].Value;
                        MySqlCmd.Parameters.Add("@8", SqlDbType.VarChar).Value = xn.Attributes["PaymentNote"].Value;
                        MySqlCmd.Parameters.Add("@9", SqlDbType.VarChar).Value = xn.Attributes["OrderNote"].Value;
                   
                        MySqlCmd.Parameters.Add("@10", SqlDbType.VarChar).Value = xn.Attributes["MessageId"].Value;
                        MySqlCmd.Parameters.Add("@11", SqlDbType.VarChar).Value = xn.Attributes["ChangeInTotal"].Value;
                        if (MySqlCmd.ExecuteNonQuery() < 1)
                        {
                        }
                        else
                        {
                            yemmesajid = xn.Attributes["MessageId"].Value;
                            yemsepettutar = xn.Attributes["OrderTotal"].Value;
                            yemsepetnot = xn.Attributes["PaymentNote"].Value;
                            yemsepetorderid = xn.Attributes["Id"].Value;
                            MySqlConn.Close();
                            MySqlConn.Open();
                            MySqlCmd.CommandText = "select * from cr_krt_tbl where cr_krt_telefonno1=@1";
                            MySqlCmd.Parameters.Clear();

                            string deger = "";
                            deger = xn.Attributes["CustomerPhone"].Value.Replace("(", "");
                            deger = deger.Replace(")", "");
                            deger = deger.Replace(" ", "");
                            deger = "0" + deger;

                            adres1 = "";
                            adres2 = "";
                            adres3 = "";
                            MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = deger;
                            MySqlRdr = MySqlCmd.ExecuteReader();
                            if (MySqlRdr.Read())
                            {
                                musteri_id = MySqlRdr["cr_krt_id"].ToString();
                            }
                            else
                            {

                                
                                string adresdeger=xn.Attributes["Address"].Value ;
                       
                                
                                if(adresdeger.Length>45)
                                {
                                    adres1=adresdeger.Substring(0,44);
                                    if(adresdeger.Length-44>45)
                                    {
                                        adres2=adresdeger.Substring(44,44);
                                            if(adresdeger.Length-44>88)
                                            {
                                                adres3=adresdeger.Substring(88,44);
                                            }
                                            else
                                                adres3=adresdeger.Substring(88, adresdeger.Length-88);
                                    }
                                    else
                                        adres2=adresdeger.Substring(44,adresdeger.Length-44);


                                }
                                else
                                    adres1=adresdeger;

                                yemmusad = xn.Attributes["CustomerName"].Value;
                                yemmustel = deger;
                                //yemmusadres
                                YeniMusteriKaydet();


                                    MySqlConn.Close();
                                    MySqlConn.Open();
                                    MySqlCmd.CommandText = "SELECT MAX(cr_krt_id) FROM cr_krt_tbl";
                                    MySqlRdr = MySqlCmd.ExecuteReader();
                                    if (MySqlRdr.Read())
                                    {
                                        musteri_id = MySqlRdr[0].ToString();
                                    }


                                //}



                            }
                            
                            XmlNodeList xnproduct = xn.SelectNodes("product");
                            foreach (XmlNode xnlproduct in xnproduct)
                            {
                                
                                if ((xnlproduct.Attributes["Price"].Value == "0.00")|| (xnlproduct.Attributes["Price"].Value == "0,00")||(xnlproduct.Attributes["Price"].Value == "0"))
                                {

                                    string son_id = "";
                                    MySqlConn.Close();
                                    MySqlConn.Open();
                                    MySqlCmd.CommandText = "SELECT MAX(yem_alt_id) FROM yem_sep_alt";
                                    MySqlRdr = MySqlCmd.ExecuteReader();
                                    if (MySqlRdr.Read())
                                    {
                                        son_id = MySqlRdr[0].ToString();
                                    }



                                    MySqlConn.Close();
                                    MySqlConn.Open();
                                    MySqlCmd.CommandText = "INSERT INTO yem_sep_ozellik (yem_alt_product_id,yem_alt_ozelik_id, yem_alt_ozellik_detay) " +
                                                            "  VALUES (@1,@2,@3)";
                                    MySqlCmd.Parameters.Clear();
                                    MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = son_id;
                                    MySqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = xnlproduct.Attributes["id"].Value;
                                    MySqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = xnlproduct.Attributes["Name"].Value;
                                    MySqlCmd.ExecuteNonQuery();


                              


                                }
                                else
                                {

                                    MySqlConn.Close();
                                    MySqlConn.Open();
                                    MySqlCmd.CommandText = "INSERT INTO yem_sep_alt (yem_alt_ust_id, yem_alt_urun_id, yem_alt_urun_adi, yem_alt_urun_adet,yem_alt_satis_faiyati, yem_alt_ozellik)" +
                                                            "  VALUES (@1,@2,@3,@4,@5,@6)";
                                    MySqlCmd.Parameters.Clear();
                                    MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = xn.Attributes["Id"].Value;
                                    MySqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = xnlproduct.Attributes["id"].Value;
                                    MySqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = xnlproduct.Attributes["Name"].Value;
                                    MySqlCmd.Parameters.Add("@4", SqlDbType.VarChar).Value = xnlproduct.Attributes["Quantity"].Value;
                                    MySqlCmd.Parameters.Add("@5", SqlDbType.VarChar).Value = xnlproduct.Attributes["Price"].Value; // Convert.ToString( Convert.ToDouble( xnlproduct.Attributes["Price"].Value)*Convert.ToDouble(xnlproduct.Attributes["Quantity"].Value));
                                    MySqlCmd.Parameters.Add("@6", SqlDbType.VarChar).Value = xnlproduct.Attributes["Options"].Value;

                                    MySqlCmd.ExecuteNonQuery();
                                    XmlNodeList xnozl = xnlproduct.SelectNodes("option");
                                    foreach (XmlNode xnloz in xnozl)
                                    {
                                        string son_id = "";
                                        MySqlConn.Close();
                                        MySqlConn.Open();
                                        MySqlCmd.CommandText = "SELECT MAX(yem_alt_id) FROM yem_sep_alt";
                                        MySqlRdr = MySqlCmd.ExecuteReader();
                                        if (MySqlRdr.Read())
                                        {
                                            son_id = MySqlRdr[0].ToString();
                                        }



                                        MySqlConn.Close();
                                        MySqlConn.Open();
                                        MySqlCmd.CommandText = "INSERT INTO yem_sep_ozellik (yem_alt_product_id,yem_alt_ozelik_id, yem_alt_ozellik_detay) " +
                                                                "  VALUES (@1,@2,@3)";
                                        MySqlCmd.Parameters.Clear();
                                        MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = son_id;
                                        MySqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = xnloz.Attributes["Id"].Value;
                                        MySqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = xnloz.Attributes["Name"].Value;
                                        MySqlCmd.ExecuteNonQuery();

                                    }
                                }

                            }

                            siparis_ac();

                        }


                    }


                  
                }










            }
            catch
            {
            }
            eskiliste();
        }



        private void YeniMusteriKaydet()
        {
            string cariKod = baglanti.evrakNoUretWhere("cr_krt_kod", "cr_krt_tbl", "cr_krt_id", "cr_krt_durum='1'");
          //  string sehirId = cmbSehir.SelectedValue.ToString();
            string ulkeId = "35";//TÜRKİYE
            MySqlConn.Close();
            MySqlConn.Open();
            MySqlCmd.CommandText = "insert into cr_krt_tbl(cr_krt_tur,cr_krt_kod,cr_krt_unvan,cr_krt_faturaadres1,"
                        + "cr_krt_faturaadres2,cr_krt_faturaadres3,cr_krt_fatura_shr_id,cr_krt_fatura_ulke_id,cr_krt_fatura_postakod,"
                        + "cr_krt_faturavergidaire,cr_krt_faturavergino,cr_krt_teslimatadres1,cr_krt_teslimatadres2,"
                        + "cr_krt_teslimatadres3,cr_krt_teslimat_shr_id,cr_krt_teslimat_ulke_id,cr_krt_teslimat_postakod,"
                        + "cr_krt_telefonno1,cr_krt_faks,cr_krt_eposta,cr_krt_yetkili,cr_krt_aciklama,cr_krt_web,"
                        + "cr_krt_iskonto,cr_krt_ozl_kd_id,cr_krt_odemesekli_id,cr_krt_fiyat_id,"
                        + "cr_krt_kargo_ust_id,cr_krt_vade,cr_krt_musteri_grup_id,cr_krt_satis_gorevli_id,"
                        + "cr_krt_kredi_limit,cr_krt_kredi_fyt_birim_id,cr_krt_ek_kllnc_tnm_id,cr_krt_ek_kayit_zaman,"
                        + " cr_krt_satis_bolge_id,cr_krt_kargo_odeme_id,cr_krt_telefonno2,cr_krt_fatura_doviz_tip,"
                        + " cr_krt_fatura_fyt_brm_id,cr_krt_mhsb_kod,cr_krt_gsm_no) "
                        + " values('0','" + cariKod + "','" + yemmusad + "','" + adres1 + "','" + adres2 + "','" + adres3 + "',"
                        + "'" + 26 + "','" + ulkeId + "','','','',"
                        + "'" + adres1 + "','" + adres2 + "','" + adres3 + "','" + 26 + "','" + ulkeId + "',"
                        + "'','" + yemmustel + "','0','','','','','0','_______________',"
                        + "'0','0','0','0','0',"
                        + "'0','0','0','" + frmAnaForm.kullaniciId + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," +
                        "'0','0','0','0','0'," +
                        "'','0')";
            MySqlCmd.ExecuteNonQuery();
            MySqlConn.Close();

        }




        private void button1_Click(object sender, EventArgs e)
        {
            yemeksiparis();
        }

        private void adisyonbul()
        {
            //MySqlConn.Close();
            //MySqlConn.Open();
            //SqlCommand mycmd = new SqlCommand("select sip_detay_adisyon_no from sip_detay_tbl order by sip_detay_adisyon_no desc", MySqlConn);
            //SqlDataReader mydr = mycmd.ExecuteReader();
            //if (mydr.Read())
            //{
            //    int de = Convert.ToInt32(mydr.GetString(0).ToString()) + 1;
            //    frmAnaForm.adisyon = Convert.ToString(de);
            //}
            //else
            //    frmAnaForm.adisyon = "1";







            //MySqlConn.Close();
            //MySqlConn.Open();
            //SqlCommand mycmd1 = new SqlCommand("select motor_adisyon_no from motor_adisyon", MySqlConn);
            //SqlDataReader mydr1 = mycmd1.ExecuteReader();
            //if (mydr1.Read())
            //{
            //    int de = Convert.ToInt32(mydr1.GetString(0).ToString()) + 1;
            //    paket_adisyon_no = Convert.ToString(de);
            //    MySqlConn.Close();
            //    MySqlConn.Open();
            //    MySqlCmd.CommandText = "UPDATE motor_adisyon SET motor_adisyon_no=@1";
            //    MySqlCmd.Parameters.Clear();
            //    MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = paket_adisyon_no;
            //    MySqlCmd.ExecuteNonQuery();

            //}
            //else

            //    paket_adisyon_no = "1";
        }


        private void adisyonac()
        {
            #region adisyon açılıyor
            adisyonbul();
            //try
            //{
            MySqlConn.Close();
            MySqlConn.Open();
            SqlCommand mycmd = new SqlCommand("INSERT INTO sip_detay ( Masa_No, Garson_No, Adisyon_No," +
                " Acilis_tar, Masa_durumu, Tutar, Indirim_Tutar," +
                " Adisyon, Kapatma_tipi, Kuver_adet, Alt_Adisyon, Giris,sip_detay_hesap_tipi,sip_detay_musteri_id,sip_detay_paket_adisyon_no,yemeksepeti) VALUES " +
                "(@1,@2,@3,@4,@6,@7,@8,@9,@10,@11,@12,@13,@14,@15,@16,@17)", MySqlConn);
            mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = "0";
            mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.giris_kasiyer;
            mycmd.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyon;
            mycmd.Parameters.Add("@4", SqlDbType.VarChar).Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");//Convert.ToDateTime(DateTime.Now);
            //mycmd.Parameters.Add("@5",SqlDbType.VarChar).Value = "";
            mycmd.Parameters.Add("@6", SqlDbType.VarChar).Value = "0";
            mycmd.Parameters.Add("@7", SqlDbType.VarChar).Value = lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[5].Text;// tutar
            mycmd.Parameters.Add("@8", SqlDbType.VarChar).Value = "0";//indirim tutar
            mycmd.Parameters.Add("@9", SqlDbType.VarChar).Value = "0";
            mycmd.Parameters.Add("@10", SqlDbType.VarChar).Value = "d";
            mycmd.Parameters.Add("@11", SqlDbType.VarChar).Value = "1";//frmAnaForm.kuver;
            mycmd.Parameters.Add("@12", SqlDbType.VarChar).Value = "0";
            mycmd.Parameters.Add("@13", SqlDbType.VarChar).Value = "0";
            mycmd.Parameters.Add("@14", SqlDbType.VarChar).Value = "2";
            mycmd.Parameters.Add("@15", SqlDbType.VarChar).Value = musteri_id;
            mycmd.Parameters.Add("@16", SqlDbType.VarChar).Value = paket_adisyon_no;
            mycmd.Parameters.Add("@17", SqlDbType.VarChar).Value = "1";
            if (mycmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show("Kayıt işlemi gerçekleşmedi!", "HATA");
                MySqlConn.Close();
            }
            else
            {



                //////MySqlConn.Close();
                //////MySqlConn.Open();
                //////SqlCommand mycmd = new SqlCommand("INSERT INTO ozellik_ekle (ozellik_ekle_urun_id,  ozellik_ekle_urun_birim,ozellik_ekle_urun_miktar, ozellik_ekle_urun_tutar, ozellik_ekle_adisyon, ozellik_ekle_urunsirano, ozellik_ekle_durum,ozellik_alt_urun_id,ozellik_fiyatekle) VALUES (@0,@1,@2,@3,@4,@5,@6,@7,@8)", MySqlConn);
                //////mycmd.Parameters.Clear();
                //////mycmd.Parameters.Add("@0", SqlDbType.VarChar).Value = ozellik_ekle_urun_id;
                //////mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = ozellik_ekle_urun_birim;
                //////mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = ozellik_ekle_urun_miktar;

                //////mycmd.Parameters.Add("@3", SqlDbType.VarChar).Value = ozellik_ekle_urun_tutar;
                //////mycmd.Parameters.Add("@4", SqlDbType.VarChar).Value = ozellik_ekle_adisyon;
                //////mycmd.Parameters.Add("@5", SqlDbType.VarChar).Value = ozellik_ekle_urunsirano;

                //////mycmd.Parameters.Add("@6", SqlDbType.VarChar).Value = "1";
                //////mycmd.Parameters.Add("@7", SqlDbType.VarChar).Value = ozellik_alt_urun_id;
                //////mycmd.Parameters.Add("@8", SqlDbType.VarChar).Value = ozellik_fiyatekle;
                //////if (mycmd.ExecuteNonQuery() < 1)
                //////{
                //////    MessageBox.Show("Kayıt işlemi gerçekleşmedi!", "HATA");
                //////    MySqlConn.Close();
                //////}
                //////else
                //////{
                //////    MySqlConn.Close();

                //////}



            }
            //}
            //catch (MySqlException)
            //{
            //    MySqlConn.Close();
            //}
            #endregion
        }


        private void gonderolayı()
        {

            // kullbull();




            #region yazıcılı gönder

            if (frmAnaForm.yazdirmasekli == "1")
            {
                #region kategori seçili ise gonder bolumu
                mycon.Close();
                mycon.Open();
                SqlCommand mycmd7 = new SqlCommand("select * from sip_temp_tablo inner join stk_krt_tbl on stk_krt_id=Urun_No" +
                    " inner join tbl_kategori_urun on stk_krt_id=tbl_kategori_urun_urun_id " +
                    " inner join kategori on Kategori_id=tbl_kategori_urun_kat_id " +
                    " where Adisyon_No=@1 and Durum=@2 " +
                    " and stk_krt_onerili_satis='1' " +//serap
                    "group by Kategori_printer_id", mycon);
                mycmd7.Parameters.Clear();
                mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyon;
                mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
                SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);

                DataSet ds7 = new DataSet();
                myadpt7.Fill(ds7);
                DataRowCollection drc7 = ds7.Tables[0].Rows;
                int sayi7 = drc7.Count;
                if (sayi7 > 0)
                {
                    foreach (DataRow dr7 in drc7)
                    {
                        kategroi = dr7["Kategori_Grub"].ToString();
                        printeradi = dr7["Kategori_printer_id"].ToString();
                        printDocument1.PrinterSettings.PrinterName = dr7["Kategori_printer_id"].ToString();
                        //e.PageSettings.PrinterSettings.PrinterName="star2";
                        //printPreviewDialog1.ShowDialog(this);
                        printDocument1.Print();
                    }
                }
                #endregion
            }
            else
            {
                #region kategori seçili değilse bölümü
                mycon.Close();
                mycon.Open();
               // SqlCommand mycmd7 = new SqlCommand("select stk_krt_tbl_printer_id from sip_temp_tablo inner join stk_krt_tbl on stk_krt_id=Urun_No where Adisyon_No=@1 and Durum=@2 and stk_krt_onerili_satis='1'  group by stk_krt_tbl_printer_id ", mycon);//serap

                SqlCommand mycmd7 = new SqlCommand("select stk_krt_yazici from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_durum=@2  group by stk_krt_yazici", mycon);
                
                mycmd7.Parameters.Clear();
                mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyon;
                mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
                SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);

                DataSet ds7 = new DataSet();
                myadpt7.Fill(ds7);
                DataRowCollection drc7 = ds7.Tables[0].Rows;
                int sayi7 = drc7.Count;
                if (sayi7 > 0)
                {

                    foreach (DataRow dr7 in drc7)
                    {
                        kategroi = "1";// dr7["Kategori_Grub"].ToString();
                        printeradi = dr7["stk_krt_yazici"].ToString();
                        printDocument1.PrinterSettings.PrinterName = "ADS1";//dr7["stk_krt_yazici"].ToString();
                        //e.PageSettings.PrinterSettings.PrinterName="star2";
                        //printPreviewDialog1.ShowDialog(this);
                        printDocument1.Print();
                    }
                }

                #endregion
            }






            mycon.Close();
            mycon.Open();
            SqlCommand mycmd = new SqlCommand("UPDATE sip_temp_tbl SET sip_temp_durum=@2 WHERE sip_temp_adisyon_no=@1 and sip_temp_durum=@3", mycon);
            mycmd.Parameters.Clear();
            mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyon;
            mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
            mycmd.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
            if (mycmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show("Kayıt işlemi gerçekleşmedi!", "HATA");
                mycon.Close();
            }
            else
            {

            }


            #endregion



        }


        private void yemeksepetialt()
        {

           


            MySqlConn.Close();
            MySqlConn.Open();
            MySqlCmd.CommandText = "SELECT * FROM yem_sep_alt inner join stk_krt_tbl on stk_krt_yemek_sepeti_id=yem_alt_urun_id WHERE yem_alt_ust_id = @1";
            MySqlCmd.Parameters.Clear();
            MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = yemsepetorderid;
            SqlDataAdapter myadpt = new SqlDataAdapter(MySqlCmd);
            DataSet ds2 = new DataSet();
            myadpt.Fill(ds2);
            DataRowCollection drc2 = ds2.Tables[0].Rows;

            int sayi2 = drc2.Count;

            if (sayi2 > 0)
            {
                foreach (DataRow dr2 in drc2)
                {
                    baglanti.SipTempTblInsert(frmAnaForm.adisyonNo, dr2["stk_krt_id"].ToString(), dr2["yem_alt_urun_adet"].ToString(), dr2["yem_alt_satis_faiyati"].ToString(), "0", "0", "1", "0", "0", frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0", dr2["yem_alt_satis_faiyati"].ToString(), "1", "1", sip_temp_sira);//"0"
                }
            }

        }




        private void siparis_ac()
        {
            #region sipariş açma işlemi yapılıyor.
            if (musteri_id != "")
            {
                // lstmasa.Items.Clear();

               // adisyonac();
               // uruneklemasa();
                frmAnaForm.adisyonNo = "0";
                frmAnaForm.satisBosalt = "0";
                baglanti.AdisyonAc("2", frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "", "0", yemsepettutar, "0", "0", "d", "1", "0", "0", "2", musteri_id);

                MySqlConn.Close();
                MySqlConn.Open();
                MySqlCmd.CommandText = "SELECT MAX(sip_detay_adisyon_no) FROM sip_detay_tbl where sip_detay_cr_krt_id='"+musteri_id+"'";
                MySqlRdr = MySqlCmd.ExecuteReader();
                if (MySqlRdr.Read())
                {
                    frmAnaForm.adisyon = MySqlRdr[0].ToString();
                    baglanti.sqlCumlesiYolla("update sip_detay_tbl set sip_detay_kurye_id='" + frmAnaForm.kullaniciId + "' " +
                 "where sip_detay_adisyon_no='" + frmAnaForm.adisyon + "'");



                }

                MySqlRdr.Close();
                yemeksepetialt();
                com.yemeksepeti.messaging.Integration iws = new com.yemeksepeti.messaging.Integration();
                iws.AuthHeaderValue = new com.yemeksepeti.messaging.AuthHeader();
                iws.AuthHeaderValue.UserName = frmAnaForm.yemeksepeti_kuladi;
                iws.AuthHeaderValue.Password = frmAnaForm.yemeksepeti_sifre;
             //   Convert.ToDecimal(lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[0].Text);
                string mess = iws.UpdateOrder(Convert.ToDecimal(yemsepetorderid), com.yemeksepeti.messaging.OrderStates.Accepted, "");
             //   MessageBox.Show(mess);
                iws.MessageSuccessful(Convert.ToInt32(yemmesajid));//Convert.ToInt32(lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[6].Text));
                                siparis_yazdir();

               
               // yemeksiparis();
                gonderolayı();

            }
            else
            {
                MessageBox.Show("Sipariş işlemi için önce müşteri seçiniz.", "Dikkat");
            }
            #endregion
        }
        private void siparis_yazdir()
        {
            printDocument5.PrinterSettings.PrinterName = "ADS1";
            printDocument5.Print();
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (lstmasa.SelectedItems.Count > 0)
            {
                MySqlConn.Close();
                MySqlConn.Open();
                MySqlCmd.CommandText = "select * from cr_krt_tbl where cr_krt_telefonno1=@1";
                MySqlCmd.Parameters.Clear();

                string deger = "";
                deger =  lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[3].Text.Replace("(", "");
                deger = deger.Replace(")", "");
                deger = deger.Replace(" ", "");
                deger = "0" + deger;


                MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value =deger;
                MySqlRdr = MySqlCmd.ExecuteReader();
                if (MySqlRdr.Read())
                {
                    musteri_id = MySqlRdr["cr_krt_id"].ToString();
                }
                else
                {

                    MySqlConn.Close();
                    MySqlConn.Open();
                    MySqlCmd.CommandText = "INSERT INTO cr_krt_tbl(cr_krt_tur,cr_krt_unvan,cr_krt_faturaadres1,cr_krt_telefonno1,cr_krt_mahalle,cr_krt_sokak,cr_krt_bina,cr_krt_cadde) VALUES(@0,@1,@2,@3,@4,@5,@6,@7)";

                    string aaaaaa = lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[2].Text;

                    int saytop = 0;
                    string deger4 = "";
                    string deger3 = "";
                    string deger5 = "";
                    string deger6 = "";
        


                    for (int ss = 0; ss <= aaaaaa.Length - 1; ss++)
                    {
                        if (ss <= 30)
                        {
                            deger3 = deger3 + aaaaaa.Substring(ss, 1);
                        }
                        else
                        {
                            if (ss > 30 && ss <= 60)
                            {
                                deger4 = deger4 + aaaaaa.Substring(ss, 1);
                            }
                            else
                            {
                                if (ss > 60 && ss <= 90)
                                {
                                    deger5 = deger5 + aaaaaa.Substring(ss, 1);
                                }
                                else
                                {
                                    if (ss > 90)
                                    {
                                        deger6 = deger6 + aaaaaa.Substring(ss, 1);
                                    }
                                }
                            }
                        }

                    }



                    MySqlCmd.Parameters.Clear();
                    MySqlCmd.Parameters.Add("@0", SqlDbType.VarChar).Value = "0";//;
                    MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[1].Text;
                    MySqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[2].Text;
                    MySqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[3].Text;
                    MySqlCmd.Parameters.Add("@4", SqlDbType.VarChar).Value = deger3;//lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[2].Text;
                    MySqlCmd.Parameters.Add("@5", SqlDbType.VarChar).Value = deger4;
                    MySqlCmd.Parameters.Add("@6", SqlDbType.VarChar).Value = deger5;
                    MySqlCmd.Parameters.Add("@7", SqlDbType.VarChar).Value = deger6;

                    if (MySqlCmd.ExecuteNonQuery() < 1)
                    {
                        MySqlConn.Close();
                    }
                    else
                    {
                        MySqlConn.Close();
                        MySqlConn.Open();
                        MySqlCmd.CommandText = "SELECT MAX(cr_krt_id) FROM cr_krt_tbl";
                        MySqlRdr = MySqlCmd.ExecuteReader();
                        if (MySqlRdr.Read())
                        {
                            musteri_id = MySqlRdr[0].ToString();
                        }


                    }



                }
                siparis_ac();

            }
            else
            {
                MessageBox.Show("Önce sipariş seçiniz.", "Dikkat");
            }

        }


        private void uruneklemasa()
        {



            MySqlConn.Close();
            MySqlConn.Open();
            MySqlCmd.CommandText = "select * from yem_sep_alt inner join stk_krt_tbl on stk_krt_yemek_sepeti_id=yem_alt_urun_id  where yem_alt_ust_id=@1 ";
            MySqlCmd.Parameters.Clear();
            MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = yemsepetorderid;// lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[0].Text;
            SqlDataAdapter myadpt = new SqlDataAdapter(MySqlCmd);
            DataSet ds = new DataSet();
            myadpt.Fill(ds);
            DataRowCollection drc = ds.Tables[0].Rows;
            int sayi = drc.Count;
            if (sayi > 0)
            {
                foreach (DataRow dr in drc)
                {


                    Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");


                    #region masa açık ise işlem yap

                    //try
                    //{
                        string katid = "";
                        MySqlConn.Close();
                        MySqlConn.Open();
                        MySqlCmd.CommandText = "select tbl_kategori_urun_kat_id from tbl_kategori_urun inner join stk_krt_tbl on tbl_kategori_urun_urun_id=stk_krt_id  inner join kategori on tbl_kategori_urun_kat_id=Kategori_id where  stk_krt_id=@1 and Kategori_aciklama='PAKET'";
                        MySqlCmd.Parameters.Clear();
                        MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["stk_krt_id"].ToString();
                        MySqlRdr = MySqlCmd.ExecuteReader();
                        if (MySqlRdr.Read())
                        {
                            katid = MySqlRdr[0].ToString();
                        }

                        MySqlConn.Close();
                        MySqlConn.Open();
                        SqlCommand mycmd = new SqlCommand("INSERT INTO sip_temp_tablo (Adisyon_No, Urun_No, Adet, Tutar, Tip, Durum,sip_temp_kat_id,sip_ekstra,sip_temp_saat,sip_temp_yemozellik) VALUES (@1, @2,@3,@4,@5,@6,@7,@8,@9,@10)", MySqlConn);
                        mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyon;
                        mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["stk_krt_id"].ToString();

                        mycmd.Parameters.Add("@3", SqlDbType.VarChar).Value = dr["yem_alt_urun_adet"].ToString();//kacadet;

                        mycmd.Parameters.Add("@4", SqlDbType.VarChar).Value = Convert.ToString(Convert.ToDecimal(dr["yem_alt_satis_faiyati"].ToString()) * Convert.ToDecimal(dr["yem_alt_urun_adet"].ToString()));
                        mycmd.Parameters.Add("@5", SqlDbType.VarChar).Value = "0";
                        mycmd.Parameters.Add("@6", SqlDbType.VarChar).Value = "0";
                        mycmd.Parameters.Add("@7", SqlDbType.VarChar).Value = katid;
                        mycmd.Parameters.Add("@8", SqlDbType.VarChar).Value = "0";
                        mycmd.Parameters.Add("@9", SqlDbType.VarChar).Value = DateTime.Now.ToString("HH:mm:ss");
                        mycmd.Parameters.Add("@10", SqlDbType.VarChar).Value = dr["yem_alt_ozellik"].ToString();
                        if (mycmd.ExecuteNonQuery() < 1)
                        {
                            MessageBox.Show("Kayıt işlemi gerçekleşmedi!", "HATA");
                            MySqlConn.Close();
                        }
                        else
                        {
                            string en_son_id = "";

                            MySqlConn.Close();
                            MySqlConn.Open();
                            MySqlCmd.CommandText = "SELECT MAX(id) FROM sip_temp_tablo where Adisyon_No=@1 ";
                            MySqlCmd.Parameters.Clear();
                            MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyon;
                            MySqlRdr = MySqlCmd.ExecuteReader();
                            if (MySqlRdr.Read())
                            {
                                en_son_id = MySqlRdr[0].ToString();
                            }




                            // şimfdi özellikler eklenecek
                            MySqlConn.Close();
                            MySqlConn.Open();
                            MySqlCmd.CommandText = "select * from yem_sep_ozellik inner join yem_sep_oz on yem_alt_ozelik_id=yem_sep_oz_urun_id "+
                                                    " inner join yem_sep_alt on  yem_alt_id =yem_alt_product_id "+
                                                
                                                    " where yem_alt_product_id=@1";
                            MySqlCmd.Parameters.Clear();
                            MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["yem_alt_id"].ToString();

                            SqlDataAdapter myadpt7 = new SqlDataAdapter(MySqlCmd);
                            DataSet ds7 = new DataSet();
                            myadpt7.Fill(ds7);
                            DataRowCollection drc7 = ds7.Tables[0].Rows;
                            int sayi7 = drc7.Count;
                            if (sayi7 > 0)
                            {
                                foreach (DataRow dr7 in drc7)
                                {

                                    string birim_id = "";
                                    string birim_miktar = "";
                                   
                                    MySqlConn.Close();
                                    MySqlConn.Open();
                                    MySqlCmd.CommandText = "select * from urun_ekle where urun_ekle_stk_id=@1";
                                    MySqlCmd.Parameters.Clear();
                                    MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = dr7["yem_sep_oz_biz_id"].ToString();
                                    MySqlRdr = MySqlCmd.ExecuteReader();
                                    if (MySqlRdr.Read())
                                    {
                                        birim_id = MySqlRdr["urun_ekle_stk_birim_id"].ToString();
                                        birim_miktar = MySqlRdr["urun_ekle_stk_miktar"].ToString();
                                    }
                                    else
                                    {
                                        birim_miktar = "1";
                                        birim_id = "134";
                                    }

                                    MySqlConn.Close();
                                    MySqlConn.Open();
                                    MySqlCmd.CommandText = "INSERT INTO ozellik_ekle (ozellik_ekle_urun_id,ozellik_ekle_urun_miktar,ozellik_ekle_urun_birim,ozellik_ekle_urun_tutar, ozellik_ekle_adisyon, ozellik_ekle_urunsirano, ozellik_ekle_durum, ozellik_fiyatekle) VALUES (@1,@2,@3,@4,@5,@6,@7,@8)";
                                    MySqlCmd.Parameters.Clear();
                                    MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = dr7["yem_sep_oz_biz_id"].ToString();
                                    MySqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = Convert.ToString(Convert.ToDouble(birim_miktar) * Convert.ToDouble(dr["yem_alt_urun_adet"].ToString()));
                                    MySqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = birim_id;
                                    MySqlCmd.Parameters.Add("@4", SqlDbType.VarChar).Value = dr7["yem_sep_oz_tip"].ToString();
                                    MySqlCmd.Parameters.Add("@5", SqlDbType.VarChar).Value = frmAnaForm.adisyon;
                                    MySqlCmd.Parameters.Add("@6", SqlDbType.VarChar).Value = en_son_id;
                                    MySqlCmd.Parameters.Add("@7", SqlDbType.VarChar).Value = dr7["yem_sep_oz_ekle_cikar"].ToString();
                                    MySqlCmd.Parameters.Add("@8", SqlDbType.VarChar).Value = "0";
                               //     MySqlCmd.ExecuteNonQuery();
                                    
                                    if (MySqlCmd.ExecuteNonQuery() < 1)
                                    {
                                        MessageBox.Show("Özellik eklerken beklenmedik bir hata oluştu.Lütfen adisyonu kontrol ediniz.");
                                        MySqlConn.Close();
                                    }
                                    else
                                    {

                                    }
                                }


                            }



                        }









                    //}
                    //catch (MySqlException)
                    //{
                    //    MySqlConn.Close();
                    //}

                    #endregion


                }
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            btn_tip = "0";
            yem_urun();
            urun_liste();

            yem_ozellik();
        }
        private void yem_urun()
        {
            DataSet ds = new DataSet();
            com.yemeksepeti.messaging.Integration iws = new com.yemeksepeti.messaging.Integration();
            iws.AuthHeaderValue = new com.yemeksepeti.messaging.AuthHeader();
            iws.AuthHeaderValue.UserName = frmAnaForm.yemeksepeti_kuladi;
            iws.AuthHeaderValue.Password = frmAnaForm.yemeksepeti_sifre;


            //MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(iws.GetAllMessages()));
            //XmlDocument doc = new XmlDocument();
            //doc.Load(ms);
            //XmlNodeReader reader = new XmlNodeReader(doc);
            //XmlNodeList xnList = doc.SelectNodes("/messages/order");

            ds = iws.GetMenu();
            dataGridView1.DataSource = ds.Tables[0];

        }

        private void yem_ozellik()
        {
            MySqlConn.Close();
            MySqlConn.Open();

            MySqlCmd.CommandText = "delete from yem_sep_oz_kaydet";
            MySqlCmd.ExecuteNonQuery();
            MySqlConn.Close();
            MySqlConn.Open();

            DataSet ds = new DataSet();
            com.yemeksepeti.messaging.Integration iws = new com.yemeksepeti.messaging.Integration();
            iws.AuthHeaderValue = new com.yemeksepeti.messaging.AuthHeader();
            iws.AuthHeaderValue.UserName = frmAnaForm.yemeksepeti_kuladi;
            iws.AuthHeaderValue.Password = frmAnaForm.yemeksepeti_sifre;




            ds = iws.GetMenu();
           // dataGridView1.DataSource = ds.Tables[1];
          

            DataSet ds1 = new DataSet();
           // ds.Tables[1].DefaultView.Sort = "Name DESC";
            DataRowCollection drc = ds.Tables[1].Rows;
            
            int sayi = drc.Count;
            int i = 0;
            if (sayi > 0)
            {
                foreach (DataRow dr in drc)
                {

                    MySqlCmd.CommandText = "INSERT INTO yem_sep_oz_kaydet (yem_sep_oz_kaydet_urun_id,yem_sep_oz_kaydet_ad,yem_sep_oz_kaydet_fiyat) VALUES (@1,@2,@3)";
                    MySqlCmd.Parameters.Clear();
                    MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["Id"].ToString();
                    MySqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["Name"].ToString();
                    MySqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = dr["Price"].ToString();
                    MySqlCmd.ExecuteNonQuery();
                    
                    
                    
                   
                                                                        
                    }
                   

                
            }


            lsturunliste.Items.Clear();

            MySqlConn.Close();
            MySqlConn.Open();
            MySqlCmd.CommandText = "select * from yem_sep_oz_kaydet order by yem_sep_oz_kaydet_ad ";
            MySqlCmd.Parameters.Clear();
           
            SqlDataAdapter myadpt = new SqlDataAdapter(MySqlCmd);


            DataSet ds2 = new DataSet();
            myadpt.Fill(ds2);
            DataRowCollection drc2 = ds2.Tables[0].Rows;

            int sayi2 = drc2.Count;
           
            if (sayi2 > 0)
            {
                foreach (DataRow dr2 in drc2)
                {
                   
         
                    ListViewItem lvi = new ListViewItem(new string[]{

                                                                        dr2["yem_sep_oz_kaydet_id"].ToString(),
                                                                        dr2["yem_sep_oz_kaydet_urun_id"].ToString(),
                                                                        dr2["yem_sep_oz_kaydet_ad"].ToString(),
                                                                        dr2["yem_sep_oz_kaydet_fiyat"].ToString(),


                    }, -1);
                    lsturunliste.Items.Add(lvi);

                }
            }



        }

     string  adcevir(string addd)
        {

            yeniad = addd.Replace("İ", "Ý");
            yeniad = addd.Replace("Ş", "Þ");
            yeniad = addd.Replace("Ğ", "Ð");

            return addd;

        }



        string cevir(string deger)
        {
            deger = deger.Replace("Þ", "Ş");
            deger = deger.Replace("Ý", "İ");
            deger = deger.Replace("Ð", "Ğ");
            return deger;
        }


        private void urun_liste()
        {


           
            lstoz.Items.Clear();
            MySqlConn.Close();
            MySqlConn.Open();
            MySqlCmd.CommandText = "select * from stk_krt_tbl where stk_krt_durum='1' and stk_krt_ad like @1 ";
            MySqlCmd.Parameters.Clear();
            MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value =txturunadi.Text + "%";
            SqlDataAdapter myadpt = new SqlDataAdapter(MySqlCmd);


            DataSet ds1 = new DataSet();
            myadpt.Fill(ds1);
            DataRowCollection drc = ds1.Tables[0].Rows;

            int sayi = drc.Count;
            int i = 0;
            if (sayi > 0)
            {
                foreach (DataRow dr in drc)
                {
                    string tip="ÜRÜN";
                    if (dr["stk_krt_tip"].ToString() == "u")
                        tip = "ÜRÜN";
                    else
                        tip = "STOK";
                    string urunad = "";

              

        

                    ListViewItem lvi = new ListViewItem(new string[]{

                                                                       dr["stk_krt_id"].ToString(),
                                                                       cevir( dr["stk_krt_ad"].ToString()),
                                                                         dr["stk_krt_yemek_sepeti_id"].ToString(),
                                                             
                                                                        tip,
                    }, -1);
                    lstoz.Items.Add(lvi);

                }
            }
        }
        private void btneslestir_Click(object sender, EventArgs e)
        {
            //if (btn_tip == "0")
            //{
                if (lstoz.SelectedItems.Count > 0)
                {
                    MySqlConn.Close();
                    MySqlConn.Open();
                    MySqlCmd.CommandText = "UPDATE stk_krt_tbl SET stk_krt_yemek_sepeti_id=@1 WHERE (stk_krt_id=@2)";
                    MySqlCmd.Parameters.Clear();
                    MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                    MySqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = lstoz.Items[lstoz.SelectedItems[0].Index].SubItems[0].Text;
                    MySqlCmd.ExecuteNonQuery();
                    urun_liste();
                }
                else
                {
                    MessageBox.Show("Eşleştirilecek Ürünleri Seçiniz.", "Dikkat");
                }
            //}
        }

        private void btnozellikgetir_Click(object sender, EventArgs e)
        {
            // yem_ozellik();
            pnl.Visible = true;
        }

        private void btnkapat_Click(object sender, EventArgs e)
        {
            pnl.Visible = false;
        }

        private void btnyolacikti_Click(object sender, EventArgs e)
        {
            if (lstmasa.SelectedItems.Count > 0)
            {
                com.yemeksepeti.messaging.Integration iws = new com.yemeksepeti.messaging.Integration();
                iws.AuthHeaderValue = new com.yemeksepeti.messaging.AuthHeader();
                iws.AuthHeaderValue.UserName = frmAnaForm.yemeksepeti_kuladi;
                iws.AuthHeaderValue.Password = frmAnaForm.yemeksepeti_sifre;

                string mess = iws.UpdateOrder(Convert.ToDecimal(lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[0].Text), com.yemeksepeti.messaging.OrderStates.OnDelivery, "");
                MessageBox.Show(mess);
            }
        }

        private void btnteslim_Click(object sender, EventArgs e)
        {
            //if (lstmasa.SelectedItems.Count > 0)
            //{
            //    com.yemeksepeti.messaging.Integration iws = new com.yemeksepeti.messaging.Integration();
            //    iws.AuthHeaderValue = new com.yemeksepeti.messaging.AuthHeader();
            //    iws.AuthHeaderValue.UserName = frmAnaForm.yemeksepeti_kuladi;
            //    iws.AuthHeaderValue.Password = frmAnaForm.yemeksepeti_sifre;

            //    string mess = iws.UpdateOrder(Convert.ToDecimal(lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[0].Text), com.yemeksepeti.messaging.OrderStates.Delivered, "");
            //    MessageBox.Show(mess);
            //}
            Close();
            //frmPaket frm = new frmPaket();
            //frm.ShowDialog();



            //printDocument2.PrinterSettings.PrinterName = "ADS1";
            //printDocument2.Print();
        }

        private void printDocument5_PrintPage(object sender, PrintPageEventArgs e)
        {
            MySqlConn.Close();
            MySqlConn.Open();
            MySqlCmd.CommandText = "select * from yem_sep_ust where yem_sep_order_id=@1 ";

            MySqlCmd.Parameters.Clear();
            MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = yemsepetorderid;// lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[0].Text;
            SqlDataAdapter myadpt1 = new SqlDataAdapter(MySqlCmd);
            DataSet ds1 = new DataSet();
            myadpt1.Fill(ds1);
            DataRowCollection drc1 = ds1.Tables[0].Rows;
            int sayi1 = drc1.Count;
            if (sayi1 > 0)
            {

                foreach (DataRow dr1 in drc1)
                {

                    StringFormat drawFormat = new StringFormat();
                    drawFormat.FormatFlags = StringFormatFlags.DisplayFormatControl;

                    Font font = new Font("Arial ", 10);
                    Font font1 = new Font("Arial Black", 10);//Times New Roman
                    Font font3 = new Font("Arial Black", 13);//Times New Roman
                    Font font2 = new Font("Arial Black", 20);
                    Pen p = new Pen(Color.Black, 0.5f);
                    Brush siyah;
                    siyah = Brushes.Black;
                    printDocument5.DefaultPageSettings.Margins.Bottom = 0;
                    printDocument5.DefaultPageSettings.Margins.Left = 0;
                    printDocument5.DefaultPageSettings.Margins.Right = 0;
                    printDocument5.DefaultPageSettings.Margins.Top = 0;



                    pnot = dr1["yem_sep_not"].ToString();
                    pgarson = dr1["yem_sep_kisi_adi"].ToString();
                    pmasa = dr1["yem_sep_kisi_adres"].ToString();
                    ptoplam = dr1["yem_sep_kisi_tel"].ToString();
                    pindirim = dr1["yem_sep_odeme_tip"].ToString();
                    ppaket = "YEMEK SEPETİ SERVİS";

                    string deger13="";
                    string deger14="";
                        string  deger15="";
                            string deger16="";
                            string deger17 = "";
                            string deger18 = "";


                            string deger25 = "";
                            string deger20 = "";
                            string deger21 = "";
                            string deger22 = "";
                            string deger23 = "";
                            string deger24 = "";


                            decimal yuvarla = 0;
                            //string kursat = "deliklitaş mah asarcıklı cd 18 / 6 odunpazarı eskişehir tepebaşı mah yan sokaktan dair yedide oturan kürşat beyin dediği gibi olacaksa olsun";
                            int ddd = pmasa.Length;
                            yuvarla = Math.Ceiling(Convert.ToDecimal(ddd) / 27);
                            string deger = "";
                            int s = 0;
                            for (int i = 0; i <= yuvarla - 1; i++)
                            {
                                if (s + 27 <= ddd)
                                {
                                    deger = deger + pmasa.Substring(s, 27) + Environment.NewLine;


                                    s = s + 27;
                                }
                                else
                                {
                                    int t = 0;
                                    //y = y - 28;
                                    t = ddd - s;
                                    deger = deger + pmasa.Substring(s, t) + Environment.NewLine;
                                }
                            }








                    for (int ss = 0; ss <= pmasa.Length - 1; ss++)
                    {
                        if (ss <= 28)
                        {
                            deger13 = deger13 + pmasa.Substring(ss, 1);
                        }
                        else
                        {
                            if (ss > 28 && ss <= 56)
                            {
                                deger14 = deger14 + pmasa.Substring(ss, 1);
                            }
                            else
                            {
                                if (ss > 56 && ss <= 84)
                                {
                                    deger15 = deger15 + pmasa.Substring(ss, 1);
                                }
                                else
                                {
                                    if (ss > 84 && ss <= 112)
                                    {
                                        deger16 = deger16 + pmasa.Substring(ss, 1);
                                    }
                                    else
                                    {
                                        if (ss > 112 && ss <= 140)
                                        {
                                            deger17 = deger17 + pmasa.Substring(ss, 1);
                                        }
                                        else
                                        {
                                            if (ss > 140 )
                                            {
                                                deger18 = deger18 + pmasa.Substring(ss, 1);
                                            }
                                        }
                                    }
                                }
                            }
                        }

                    }



                    for (int ss = 0; ss <= pnot.Length - 1; ss++)
                    {
                        if (ss <= 28)
                        {
                            deger20 = deger20 + pnot.Substring(ss, 1);
                        }
                        else
                        {
                            if (ss > 28 && ss <= 56)
                            {
                                deger21 = deger21 + pnot.Substring(ss, 1);
                            }
                            else
                            {
                                if (ss > 56 && ss <= 84)
                                {
                                    deger22 = deger22 + pnot.Substring(ss, 1);
                                }
                                else
                                {
                                    if (ss > 84 && ss <= 112)
                                    {
                                        deger23 = deger23 + pnot.Substring(ss, 1);
                                    }
                                    else
                                    {
                                        if (ss > 112 && ss <= 140)
                                        {
                                            deger24 = deger24 + pnot.Substring(ss, 1);
                                        }
                                        else
                                        {
                                            if (ss > 140)
                                            {
                                                deger25 = deger25 + pnot.Substring(ss, 1);
                                            }
                                        }
                                    }
                                }
                            }
                        }

                    }








                    int x = 0;
                    int y = 10;

                    e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                    //ust kısım yardırılıyor
                    e.Graphics.DrawString(ppaket, font, siyah, x, 5);

                    e.Graphics.DrawString("Adisyon No:" + frmAnaForm.adisyon, font, siyah, x, y);
                    e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), font1, siyah, x, y + 5);
                    e.Graphics.DrawString("Müşteri Adı:" + pgarson, font, siyah, x, y + 10);
                    y = y + 15;
                    e.Graphics.DrawString("Müşteri Adres: " + deger, font, siyah, x, y );

                    y = y + (Convert.ToInt32(yuvarla) * 5);

                    //if (deger14.Length > 0)
                    //{
                    //    y = y + 5;
                    //    e.Graphics.DrawString(deger14, font, siyah, x, y);
                    //}

                    //if (deger15.Length > 0)
                    //{
                    //    y = y + 5;
                    //    e.Graphics.DrawString(deger15, font, siyah, x, y );
                    //}
                    //if (deger16.Length > 0)
                    //{
                    //    y = y +5;
                    //    e.Graphics.DrawString(deger16, font, siyah, x, y );
                    //}

                    //if (deger17.Length > 0)
                    //{
                    //    y = y + 5;
                    //    e.Graphics.DrawString(deger17, font, siyah, x, y);
                    //}

                    //if (deger18.Length > 0)
                    //{
                    //    y = y + 5;
                    //    e.Graphics.DrawString(deger18, font, siyah, x, y);
                    //}

                    e.Graphics.DrawString("Müşteri Telefon: " + ptoplam, font, siyah, x, y+5);
                    e.Graphics.DrawString("Ödeme Tipi " + pindirim, font, siyah, x, y +10);
                    e.Graphics.DrawString("NOT: " + deger20, font, siyah, x, y + 15);



                  //  e.Graphics.DrawString("Müşteri Adres: " + deger13, font, siyah, x, y);
                
                    if (deger21.Length > 0)
                    {
                        y = y + 20;
                        e.Graphics.DrawString(deger21, font, siyah, x, y);
                    }

                    if (deger22.Length > 0)
                    {
                        y = y + 5;
                        e.Graphics.DrawString(deger22, font, siyah, x, y);
                    }
                    if (deger23.Length > 0)
                    {
                        y = y + 5;
                        e.Graphics.DrawString(deger23, font, siyah, x, y);
                    }

                    if (deger24.Length > 0)
                    {
                        y = y + 5;
                        e.Graphics.DrawString(deger24, font, siyah, x, y);
                    }

                    if (deger25.Length > 0)
                    {
                        y = y + 5;
                        e.Graphics.DrawString(deger25, font, siyah, x, y);
                    }




                    e.Graphics.DrawLine(p, 0, y+20, 90, y+20);

                    MySqlConn.Close();
                    MySqlConn.Open();
                    SqlCommand mycmd = new SqlCommand("select * from yem_sep_ust inner join yem_sep_alt on yem_sep_order_id=yem_alt_ust_id WHERE yem_sep_order_id=@1 ", MySqlConn);
                    mycmd.Parameters.Clear();
                    mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = yemsepetorderid;//lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[0].Text;

                    SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                    DataSet ds = new DataSet();
                    myadpt.Fill(ds);
                    DataRowCollection drc = ds.Tables[0].Rows;
                    int sayi = drc.Count;
                    if (sayi > 0)
                    {

                        
                        y=y+25;
                        x = 5;
                        foreach (DataRow dr in drc)
                        {

                            string ad = dr["yem_alt_urun_adi"].ToString();
                            ad = ad.Replace("ü", "u");
                            ad = ad.Replace("Ü", "U");
                            ad = ad.Replace("ö", "o");
                            ad = ad.Replace("Ö", "O");
                            ad = ad.Replace("İ", "I");
                            ad = ad.Replace("ı", "i");
                            ad = ad.Replace("Ğ", "G");
                            ad = ad.Replace("ğ", "g");
                            ad = ad.Replace("Ş", "S");
                            ad = ad.Replace("ş", "s");
                            ad = ad.Replace("Ç", "C");
                            ad = ad.Replace("ç", "c");
                            ad = ad.Replace("Þ", "Ş");
                            ad = ad.Replace("Ý", "İ");
                            ad = ad.Replace("Ð", "Ğ");

                            if (ad.Length > 22)
                                ad = ad.Substring(0, 22);
                            else
                                ad = ad;



                            string tip = "";


                            e.Graphics.PageUnit = GraphicsUnit.Millimeter;

                            e.Graphics.DrawString(ad, font, siyah, x, y, drawFormat);
                            e.Graphics.DrawString(dr["yem_alt_urun_adet"].ToString(), font1, siyah, 47, y, drawFormat);
                            e.Graphics.DrawString(string.Format(" {0}    {1,10:#,###.00;-#,###.00}", "", dr["yem_alt_satis_faiyati"].ToString()), font, siyah, 55, y, drawFormat);


                            MySqlConn.Close();
                            MySqlConn.Open();
                            MySqlCmd.CommandText = "select * from yem_sep_ozellik WHERE yem_alt_product_id=@1 ";
                            MySqlCmd.Parameters.Clear();
                            MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["yem_alt_id"].ToString();


                            SqlDataAdapter mysqladp1 = new SqlDataAdapter(MySqlCmd);
                            DataSet ds2 = new DataSet();
                            mysqladp1.Fill(ds2);
                            DataRowCollection drc2 = ds2.Tables[0].Rows;
                            int sayi2 = drc.Count;
                            if (sayi2 > 0)
                            {


                        
                                foreach (DataRow dr2 in drc2)
                                {

                                    y=y+5;
                                   
                                      
                                              e.Graphics.DrawString(dr2["yem_alt_ozellik_detay"].ToString(), font, siyah, 10, y , drawFormat);
                                       
                                }
                             
                            }
                            y = y + 5;
                            e.Graphics.DrawLine(p, 0, y, 90, y);
                            y = y + 5;






                        }
                    }


                    e.Graphics.DrawString("Toplam Tutar" + dr1["yem_sep_tutar"].ToString(), font1, siyah, x, y);


                    y = y+5;

                    MySqlConn.Close();
                    MySqlConn.Open();
                    MySqlCmd.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon='1' WHERE (sip_detay_adisyon_no='" + frmAnaForm.adisyon + "')";
                    MySqlCmd.ExecuteNonQuery();

                }
            }
        }

        private void txturunadi_TextChanged(object sender, EventArgs e)
        {
            urun_liste();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {

                int check = 0;

                for (int i = 0; i <= Convert.ToInt32(lsturunliste.Items.Count.ToString()) - 1; i++)
                {
                    if (lsturunliste.Items[i].Checked)
                    {
                        check = check + 1;
                    }
                }

                MySqlConn.Close();
                MySqlConn.Open();
                for (int i = 0; i <= Convert.ToInt32(lsturunliste.Items.Count.ToString()) - 1; i++)
                {
                    if (lsturunliste.Items[i].Checked)
                    {

                        string varyok = "0";

                        MySqlCmd.CommandText = "INSERT INTO yem_sep_oz (yem_sep_oz_oz_id, yem_sep_oz_urun_id, yem_sep_oz_urun_adi, yem_sep_oz_biz_id, yem_sep_oz_tip, yem_sep_oz_ekle_cikar) VALUES (@1,@2,@3,@4,@5,@6)";
                        MySqlCmd.Parameters.Clear();
                        MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = lsturunliste.Items[i].SubItems[1].Text;
                        MySqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = lsturunliste.Items[i].SubItems[1].Text;
                        MySqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = lsturunliste.Items[i].SubItems[2].Text;
                        MySqlCmd.Parameters.Add("@4", SqlDbType.VarChar).Value = lstoz.Items[lstoz.SelectedItems[0].Index].SubItems[0].Text;
                        MySqlCmd.Parameters.Add("@5", SqlDbType.VarChar).Value = lsturunliste.Items[i].SubItems[3].Text;
                        if (cbovaryok.Text == "VAR")
                            varyok = "1";
                        else
                            varyok = "0";
                        MySqlCmd.Parameters.Add("@6", SqlDbType.VarChar).Value = varyok;

                        MySqlCmd.ExecuteNonQuery();
                    }
                }


                for (int i = 0; i <= Convert.ToInt32(lsturunliste.Items.Count.ToString()) - 1; i++)
                {
                    if (lsturunliste.Items[i].Checked)
                    {
                        lsturunliste.Items[i].Checked = false;
                    }
                }
            }
            catch
            {
                MessageBox.Show("Hata Oluştu", "Dikkat");
            }

        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {

            #region kapalı

            //MySqlConn.Close();
            //MySqlConn.Open();
            //SqlCommand mycmdmus = new SqlCommand("select * from sip_detay inner join cr_krt_tbl on cr_krt_id=sip_detay_cr_krt_id where sip_detay_adisyon_no=@1", MySqlConn);
            //mycmdmus.Parameters.Clear();
            //mycmdmus.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyon;// lstsiparis.Items[lstsiparis.SelectedItems[0].Index].SubItems[0].Text;
            //MySqlRdr = mycmdmus.ExecuteReader();
            //if (MySqlRdr.Read())
            //{
            //    pkuver = MySqlRdr["cr_krt_telefonno1"].ToString();
            //    pgarson = cevir(MySqlRdr["cr_krt_unvan"].ToString());
            //    paket_ad_yaz = MySqlRdr["sip_detay_paket_adisyon_no"].ToString();
            //    pgarson = pgarson.Replace("Þ", "Ş");
            //    pgarson = pgarson.Replace("Ý", "İ");
            //    pgarson = pgarson.Replace("Ð", "Ğ");
            // }
            //string yaziseklideger = "";
            //string sql222;
            //MySqlConn.Close();
            //MySqlConn.Open();
            //sql222 = "select *,count(Urun_No)as toplam  from sip_temp_tablo inner join stk_krt_tbl on stk_krt_id=Urun_No inner join kategori on sip_temp_kat_id=Kategori_id where Adisyon_No=@1 and Durum=@2 and stk_krt_onerili_satis='1' and stk_krt_tbl_printer_id=@3 and Urun_No<>'0' and sip_temp_alt_id='0' group by Urun_No,Adet";//,sip_temp_tablo.id,Adet ";
            //MySqlCmd.CommandText = sql222;
            //MySqlCmd.Parameters.Clear();
            //MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyon;
            //MySqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
            //MySqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = printeradi;
            //MySqlRdr = MySqlCmd.ExecuteReader();
            //if (MySqlRdr.Read())
            //{
            //    yaziseklideger = MySqlRdr["Kategori_Grub"].ToString();
            //}

            //StringFormat drawFormat = new StringFormat();
            //drawFormat.FormatFlags = StringFormatFlags.DisplayFormatControl;
            //Brush siyah;
            //Font font = new Font("Printer 13cpi", 9);
            //siyah = Brushes.Black;
            //Pen p = new Pen(Color.Black, 0.5f);
            //Font font1 = new Font("Arial Black", 12);
            //Font font2 = new Font("Arial Black", 10);
            //Font font3 = new Font("Arial Black", 11);
            //Font font4 = new Font("Arial Black", 15);
            //#region once karışık olmayanlar gönder

            //MySqlConn.Close();
            //MySqlConn.Open();



            //string sql = "";
            //if (frmAnaForm.yazdirmasekli == "1")
            //    sql = "select *,count(Urun_No)as toplam  from sip_temp_tablo inner join stk_krt_tbl on stk_krt_id=Urun_No inner join kategori on sip_temp_kat_id=Kategori_id where Adisyon_No=@1 and Durum=@2 and stk_krt_onerili_satis='1' and Kategori_printer_id=@3 and Urun_No<>'0' and sip_temp_alt_id='0' group by Urun_No,sip_temp_alt_id,Adet ";
            //else
            ////sql="";
            ////    sql = "select * from tbl_paket_alt inner join stk_krt_tbl on stk_krt_id=tbl_paket_alt_urun_id inner join kategori on Kategori_id=stk_krt_ktgr_id where tbl_paket_alt_ust_id=@1 and tbl_paket_alt_durum=@2 and stk_krt_onerili_satis='1' and stk_krt_tbl_printer_id=@3 and Urun_No<>'0' and sip_temp_alt_id='0' ";
            //{
            //    // if (yaziseklideger == "1")
            //    sql = "select *,count(Urun_No)as toplam  from sip_temp_tablo inner join stk_krt_tbl on stk_krt_id=Urun_No inner join kategori on sip_temp_kat_id=Kategori_id where Adisyon_No=@1 and Durum=@2 and stk_krt_onerili_satis='1' and stk_krt_tbl_printer_id=@3 and Urun_No<>'0' and sip_temp_alt_id='0' group by Urun_No,Adet,sip_temp_tablo.id ";
            //    //else

            //    //    sql = "select *,count(Urun_No)as toplam  from sip_temp_tablo inner join stk_krt_tbl on stk_krt_id=Urun_No inner join kategori on sip_temp_kat_id=Kategori_id where Adisyon_No=@1 and Durum=@2 and stk_krt_onerili_satis='1' and stk_krt_tbl_printer_id=@3 and Urun_No<>'0' and sip_temp_alt_id='0' group by Urun_No,Adet";//,sip_temp_tablo.id,Adet ";
            //}



            //MySqlCmd.CommandText = sql;
            //MySqlCmd.Parameters.Clear();
            //MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyon;
            //MySqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
            //MySqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = printeradi;
            ////MySqlCmd.Parameters.Add("@4",SqlDbType.VarChar).Value=kategroi;//printDocument1.PrinterSettings.PrinterName;//dr7["Kategori_printer_id"].ToString();
            //SqlDataAdapter myadpt = new SqlDataAdapter(MySqlCmd);

            //DataSet ds = new DataSet();
            //myadpt.Fill(ds);
            //DataRowCollection drc = ds.Tables[0].Rows;
            //int sayi = drc.Count;
            //if (sayi > 0)
            //{



            //    e.Graphics.PageUnit = GraphicsUnit.Millimeter;

            //    e.Graphics.DrawString("PAKET ÜRÜN SİPARİŞ FORMU", font2, siyah, 0, 3);

            //    e.Graphics.DrawString("Müşteri:   " + pgarson, font2, siyah, 0, 10);
            //    e.Graphics.DrawString("Adisyon No   :" + paket_ad_yaz, font4, siyah, 0, 15);
            //    //e.Graphics.DrawString("ADRESİ       "+ musteri_adresi,font,siyah,0,15);
            //    e.Graphics.DrawString("Tarih " + DateTime.Now.ToString("dd-MM-yyyy "), font2, siyah, 0, 20);
            //    e.Graphics.DrawString(DateTime.Now.ToString("HH:mm:ss"), font3, siyah, 35, 20);
            //    e.Graphics.DrawString("URUN ADI", font, siyah, 0, 25);
            //    e.Graphics.DrawString("MIKTAR", font, siyah, 55, 25);
            //    //e.Graphics.DrawString("TİP",font,siyah,55,25);
            //    e.Graphics.DrawLine(p, 0, 30, 90, 30);

            //    y = 30;

            //    foreach (DataRow dr in drc)
            //    {
            //        y = y + 5;
            //        if (dr["stk_krt_ad"].ToString().Length > 25)
            //            ad = dr["stk_krt_ad"].ToString().Substring(0, 25);
            //        else
            //            ad = dr["stk_krt_ad"].ToString();
            //        e.Graphics.DrawString(cevir(ad), font, siyah, 0, y);

            //        if (yaziseklideger == "1")
            //        {
            //            e.Graphics.DrawString(Convert.ToString(Convert.ToDecimal(dr["Adet"].ToString()).ToString("#,##0")), font1, siyah, 65, y);
            //        }
            //        else
            //        {

            //            e.Graphics.DrawString(Convert.ToString(Convert.ToDecimal(dr["adet"].ToString()).ToString("#,##0")), font1, siyah, 65, y);
            //        }

            //        #region ekstra ozellik ekleye bakılıyor
            //        MySqlConn.Close();
            //        MySqlConn.Open();
            //        SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tablo inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id where ekstra_ekle_urun_id=@1 ", MySqlConn);
            //        mycmd7.Parameters.Clear();
            //        mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["id"].ToString();
            //        SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
            //        DataSet ds7 = new DataSet();
            //        myadpt7.Fill(ds7);
            //        DataRowCollection drc7 = ds7.Tables[0].Rows;
            //        int sayi7 = drc7.Count;
            //        if (sayi7 > 0)
            //        {

            //            foreach (DataRow dr7 in drc7)
            //            {
            //                y = y + 5;
            //                string ozelad1;
            //                if (dr7["ekstra_ad"].ToString().Length > 20)
            //                    ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
            //                else
            //                    ozelad1 = dr7["ekstra_ad"].ToString();

            //                ozelad1 = ozelad1.Replace("Þ", "Ş");
            //                ozelad1 = ozelad1.Replace("Ý", "İ");
            //                ozelad1 = ozelad1.Replace("Ð", "Ğ");


            //                e.Graphics.DrawString(ozelad1, font, siyah, 20, y);


            //            }
            //        }

            //        #endregion
            //        #region ozellik ekleye bakılıyor

            //        if (dr["stk_kart_menu"].ToString() == "1")// menu ürünü ise  bunu yappp
            //        {


            //            SqlCommand mycmd4 = new SqlCommand("select * from ozellik_ekle " +
            //                                       " inner join stk_krt_tbl  on ozellik_ekle_urun_id=stk_krt_id" +
            //                                       "  where ozellik_ekle_urunsirano=@1 and ozellik_ekle_adisyon=@2 and ozellik_alt_urun_id=@3", MySqlConn);
            //            mycmd4.Parameters.Clear();
            //            mycmd4.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["id"].ToString();
            //            mycmd4.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyon;
            //            mycmd4.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
            //            SqlDataAdapter myadpt4 = new SqlDataAdapter(mycmd4);
            //            DataSet ds4 = new DataSet();
            //            myadpt4.Fill(ds4);
            //            DataRowCollection drc4 = ds4.Tables[0].Rows;
            //            int sayi4 = drc4.Count;
            //            if (sayi4 > 0)
            //            {
            //                #region urun ozellik kayıt ediliyo
            //                foreach (DataRow dr4 in drc4)
            //                {
            //                    y = y + 5;


            //                    ad = dr4["stk_krt_ad"].ToString();

            //                    if (ad.Length > 25)
            //                        ad = ad.Substring(0, 25);
            //                    ad = ad.Replace("Þ", "Ş");
            //                    ad = ad.Replace("Ý", "İ");
            //                    ad = ad.Replace("Ð", "Ğ");

            //                    if (dr4["stk_krt_id"].ToString() == "316")
            //                    {
            //                    }
            //                    else
            //                    {
            //                        if (dr4["ozellik_ekle_durum"].ToString() == "0")
            //                            varolan = "-YOK";
            //                        else
            //                            varolan = "-VAR";
            //                        e.Graphics.DrawString(ad + varolan, font2, siyah, 5, y);
            //                    }



            //                }
            //                #endregion
            //            }





            //            SqlCommand mycmd2 = new SqlCommand("select * from rct_tbl inner join stk_krt_tbl on rct_kimim_id=stk_krt_id where rct_kimdenim_id=@1 and rct_eklecikar='1'", MySqlConn);

            //            mycmd2.Parameters.Clear();
            //            mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["stk_krt_id"].ToString();

            //            SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            //            DataSet ds2 = new DataSet();
            //            myadpt2.Fill(ds2);
            //            DataRowCollection drc2 = ds2.Tables[0].Rows;
            //            int sayi2 = drc2.Count;
            //            if (sayi2 > 0)
            //            {
            //                #region urun ozellik kayıt ediliyo
            //                foreach (DataRow dr2 in drc2)// burada reçetesine göre urunler geliyor.
            //                {

            //                    y = y + 5;
            //                    ad = dr2["stk_krt_ad"].ToString();
            //                    if (ad.Length > 25)
            //                        ad = ad.Substring(0, 25);
            //                    else
            //                        ad = ad;

            //                    e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            //                    e.Graphics.DrawString(cevir(ad), font, siyah, 5, y, drawFormat);



            //                    SqlCommand mycmd3 = new SqlCommand("select * from ozellik_ekle " +
            //                                              " inner join stk_krt_tbl  on ozellik_ekle_urun_id=stk_krt_id" +
            //                                             "  where ozellik_ekle_adisyon=@1 and ozellik_alt_urun_id=@2 and ozellik_ekle_urunsirano=@3", MySqlConn);
            //                    mycmd3.Parameters.Clear();
            //                    mycmd3.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyon;
            //                    mycmd3.Parameters.Add("@2", SqlDbType.VarChar).Value = dr2["stk_krt_id"].ToString();
            //                    mycmd3.Parameters.Add("@3", SqlDbType.VarChar).Value = dr["id"].ToString();
            //                    SqlDataAdapter myadpt3 = new SqlDataAdapter(mycmd3);
            //                    DataSet ds3 = new DataSet();
            //                    myadpt3.Fill(ds3);
            //                    DataRowCollection drc3 = ds3.Tables[0].Rows;
            //                    int sayi3 = drc3.Count;
            //                    if (sayi3 > 0)
            //                    {
            //                        #region urun ozellik kayıt ediliyo

            //                        foreach (DataRow dr3 in drc3)
            //                        {
            //                            y = y + 5;
            //                            ad = dr3["stk_krt_ad"].ToString();

            //                            if (ad.Length > 25)
            //                                ad = ad.Substring(0, 25);



            //                            if (dr3["ozellik_ekle_durum"].ToString() == "0")
            //                                varolan = "-YOK";
            //                            else
            //                                varolan = "-VAR";
            //                            e.Graphics.DrawString(cevir(ad) + varolan, font2, siyah, 5, y);



            //                        }
            //                        #endregion
            //                    }


            //                }
            //                #endregion
            //            }


            //        }
            //        else
            //        {



            //            MySqlConn.Close();
            //            MySqlConn.Open();
            //            SqlCommand mycmd1 = new SqlCommand("select * from ozellik_ekle inner join stk_krt_tbl on stk_krt_id=ozellik_ekle_urun_id where ozellik_ekle_urunsirano=@1 ", MySqlConn);
            //            mycmd1.Parameters.Clear();
            //            mycmd1.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["id"].ToString();
            //            SqlDataAdapter myadpt1 = new SqlDataAdapter(mycmd1);
            //            DataSet ds1 = new DataSet();
            //            myadpt1.Fill(ds1);
            //            DataRowCollection drc1 = ds1.Tables[0].Rows;
            //            int sayi1 = drc1.Count;
            //            if (sayi1 > 0)
            //            {

            //                foreach (DataRow dr1 in drc1)
            //                {
            //                    y = y + 5;
            //                    string ozelad;
            //                    string cik;
            //                    //if (dr1["stk_krt_ad"].ToString().Length > 20)
            //                    //    ozelad = dr1["stk_krt_ad"].ToString().Substring(0, 20);
            //                    //else
            //                    //    ozelad = dr1["stk_krt_ad"].ToString();


            //                    //if (dr1["ozellik_ekle_durum"].ToString() == "0")
            //                    //    cik = "-YOK";
            //                    //else
            //                    //    cik = "-VAR";
            //                    //e.Graphics.DrawString(cevir(ozelad)+cik, font2, siyah, 5, y);



            //                    ad = dr1["stk_krt_ad"].ToString();

            //                    if (ad.Length > 25)
            //                        ad = ad.Substring(0, 25);
            //                    ad = ad.Replace("Þ", "Ş");
            //                    ad = ad.Replace("Ý", "İ");
            //                    ad = ad.Replace("Ð", "Ğ");

            //                    if (dr1["stk_krt_id"].ToString() == "316")
            //                    {
            //                    }
            //                    else
            //                    {
            //                        if (dr1["ozellik_ekle_durum"].ToString() == "0")
            //                            varolan = "-YOK";
            //                        else
            //                            varolan = "-VAR";
            //                        e.Graphics.DrawString(ad + varolan, font2, siyah, 5, y);
            //                    }




            //                    //e.Graphics.DrawString(cik, font2, siyah, 45, y);


            //                }
            //            }
            //        }
            //        #endregion

            //        y = y + 5;
            //        e.Graphics.DrawLine(p, 0, y, 90, y);




            //    }
            //}
            //#endregion

            //#region şimdi karışıklar
            //MySqlConn.Close();
            //MySqlConn.Open();

            //string sql1 = "";
            //if (frmAnaForm.yazdirmasekli == "1")
            //    sql1 = "select * from sip_temp_tablo inner join stk_krt_tbl on stk_krt_id=Urun_No  inner join kategori on sip_temp_kat_id=Kategori_id where Adisyon_No=@1 and Durum=@2 and stk_krt_onerili_satis='1' and Kategori_printer_id=@3 and Urun_No='0'";
            //else

            //    sql1 = "select * from sip_temp_tablo inner join stk_krt_tbl on stk_krt_id=Urun_No  inner join kategori on sip_temp_kat_id=Kategori_id where Adisyon_No=@1 and Durum=@2 and stk_krt_onerili_satis='1' and stk_krt_tbl_printer_id=@3 and Urun_No='0'";
            ////sql="select * from tbl_paket_alt inner join stk_krt_tbl on stk_krt_id=tbl_paket_alt_urun_id inner join kategori on Kategori_id=stk_krt_ktgr_id where tbl_paket_alt_ust_id=@1 and tbl_paket_alt_durum=@2 and stk_krt_tbl_printer_id=@3 and Urun_No<>'0' and sip_temp_alt_id='0' ";


            //MySqlCmd.CommandText = sql1;
            //MySqlCmd.Parameters.Clear();
            //MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyon;
            //MySqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
            //MySqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = printeradi;
            ////MySqlCmd.Parameters.Add("@4",SqlDbType.VarChar).Value=kategroi;//printDocument1.PrinterSettings.PrinterName;//dr7["Kategori_printer_id"].ToString();
            //SqlDataAdapter myadpt88 = new SqlDataAdapter(MySqlCmd);

            //DataSet ds88 = new DataSet();
            //myadpt88.Fill(ds88);
            //DataRowCollection drc88 = ds88.Tables[0].Rows;
            //int sayi88 = drc88.Count;
            //if (sayi88 > 0)
            //{
            //    if (y <= 35)
            //    {
            //        e.Graphics.PageUnit = GraphicsUnit.Millimeter;

            //        e.Graphics.DrawString("ÜRÜN SİPARİŞ FORMU", font, siyah, 15, 5);
            //        e.Graphics.DrawString("Masa No" + masaadi, font, siyah, 0, 10);
            //        e.Graphics.DrawString("Garson " + garsonadi, font, siyah, 0, 15);
            //        //e.Graphics.DrawString("ADRESİ       "+ musteri_adresi,font,siyah,0,15);
            //        e.Graphics.DrawString("Tarih " + DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss"), font, siyah, 0, 20);
            //        e.Graphics.DrawString("URUN ADI", font, siyah, 0, 25);
            //        e.Graphics.DrawString("PORSIYON", font, siyah, 45, 25);
            //        //e.Graphics.DrawString("TİP",font,siyah,55,25);
            //        e.Graphics.DrawLine(p, 0, 30, 90, 30);

            //        y = 35;

            //    }

            //    y = y + 5;


            //    foreach (DataRow dr88 in drc88)
            //    {
            //        MySqlConn.Close();
            //        MySqlConn.Open();
            //        SqlCommand MySqlCmd2 = new SqlCommand("select * from sip_temp_tablo inner join stk_krt_tbl on stk_krt_id=Urun_No where sip_temp_alt_id=@1", MySqlConn);
            //        MySqlCmd2.Parameters.Clear();
            //        MySqlCmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr88["id"].ToString();
            //        SqlDataAdapter myadpt99 = new SqlDataAdapter(MySqlCmd2);
            //        DataSet ds99 = new DataSet();
            //        myadpt99.Fill(ds99);
            //        DataRowCollection drc99 = ds99.Tables[0].Rows;
            //        int sayi99 = drc99.Count;
            //        if (sayi99 > 0)
            //        {
            //            e.Graphics.DrawString("KARISIK", font, siyah, 0, y);
            //            y = y + 5;
            //            foreach (DataRow dr99 in drc99)
            //            {

            //                if (dr99["stk_krt_ad"].ToString().Length > 25)
            //                    ad = dr99["stk_krt_ad"].ToString().Substring(0, 25);
            //                else
            //                    ad = dr99["stk_krt_ad"].ToString();
            //                e.Graphics.DrawString(ad, font, siyah, 0, y);
            //                e.Graphics.DrawString(Convert.ToString(Convert.ToDecimal(dr99["Adet"].ToString()).ToString("#,##0.00")), font, siyah, 50, y);
            //                y = y + 5;
            //                #region ekstra ozellik ekleye bakılıyor
            //                MySqlConn.Close();
            //                MySqlConn.Open();
            //                SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tablo inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id where ekstra_ekle_urun_id=@1 ", MySqlConn);
            //                mycmd7.Parameters.Clear();
            //                mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr99["id"].ToString();
            //                SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
            //                DataSet ds7 = new DataSet();
            //                myadpt7.Fill(ds7);
            //                DataRowCollection drc7 = ds7.Tables[0].Rows;
            //                int sayi7 = drc7.Count;
            //                if (sayi7 > 0)
            //                {

            //                    foreach (DataRow dr7 in drc7)
            //                    {
            //                        string ozelad1;
            //                        if (dr7["ekstra_ad"].ToString().Length > 20)
            //                            ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
            //                        else
            //                            ozelad1 = dr7["ekstra_ad"].ToString();
            //                        e.Graphics.DrawString(ozelad1, font, siyah, 20, y);
            //                        y = y + 5;

            //                    }
            //                }

            //                #endregion
            //                #region ozellik ekleye bakılıyor
            //                MySqlConn.Close();
            //                MySqlConn.Open();
            //                SqlCommand mycmd1 = new SqlCommand("select * from ozellik_ekle inner join stk_krt_tbl on stk_krt_id=ozellik_ekle_urun_id where ozellik_ekle_urunsirano=@1 ", MySqlConn);
            //                mycmd1.Parameters.Clear();
            //                mycmd1.Parameters.Add("@1", SqlDbType.VarChar).Value = dr99["id"].ToString();
            //                SqlDataAdapter myadpt1 = new SqlDataAdapter(mycmd1);
            //                DataSet ds1 = new DataSet();
            //                myadpt1.Fill(ds1);
            //                DataRowCollection drc1 = ds1.Tables[0].Rows;
            //                int sayi1 = drc1.Count;
            //                if (sayi1 > 0)
            //                {

            //                    foreach (DataRow dr1 in drc1)
            //                    {

            //                        string ozelad;
            //                        if (dr1["stk_krt_ad"].ToString().Length > 20)
            //                            ozelad = dr1["stk_krt_ad"].ToString().Substring(0, 20);
            //                        else
            //                            ozelad = dr1["stk_krt_ad"].ToString();
            //                        e.Graphics.DrawString(ozelad, font, siyah, 10, y);
            //                        e.Graphics.DrawString("1", font, siyah, 50, y);
            //                        e.Graphics.DrawString(dr1["ozellik_ekle_durum"].ToString(), font, siyah, 55, y);
            //                        y = y + 5;

            //                    }
            //                }

            //                #endregion
            //            }
            //        }

            //    }

            //    e.Graphics.DrawLine(p, 0, y, 90, y);
            //}

            //#endregion
            #region old
            //////////{
            //////////    MySqlConn.Close();
            //////////    MySqlConn.Open();
            //////////    #region tasarımı çek
            //////////    MySqlCmd.CommandText = "select [tbl_adisyon_dizayn_id],[tbl_adisyon_dizayn_tip_id]," +
            //////////       " [tbl_adisyon_dizayn_1],[tbl_adisyon_dizayn_2],[tbl_adisyon_dizayn_3],[tbl_adisyon_dizayn_4]" +
            //////////       ",[tbl_adisyon_dizayn_5],[tbl_adisyon_dizayn_6],[tbl_adisyon_dizayn_7],[tbl_adisyon_dizayn_8]" +
            //////////       ",[tbl_adisyon_dizayn_9],[tbl_adisyon_dizayn_10],[tbl_adisyon_dizayn_11],[tbl_adisyon_dizayn_12]" +
            //////////       ",[tbl_adisyon_dizayn_13],[tbl_adisyon_dizayn_14],[tbl_adisyon_dizayn_15],[tbl_adisyon_dizayn_16]" +
            //////////       ",[tbl_adisyon_dizayn_17],[tbl_adisyon_dizayn_18],[tbl_adisyon_dizayn_19],[tbl_adisyon_dizayn_20]" +
            //////////       ",[tbl_adisyon_dizayn_21],[tbl_adisyon_dizayn_22],[tbl_adisyon_dizayn_23],[tbl_adisyon_dizayn_24]" +
            //////////       ",[tbl_adisyon_dizayn_25],[tbl_adisyon_dizayn_26],[tbl_adisyon_dizayn_27],[tbl_adisyon_dizayn_28]" +
            //////////       ",[tbl_adisyon_dizayn_29],[tbl_adisyon_dizayn_30],[tbl_adisyon_dizayn_31],[tbl_adisyon_dizayn_32]" +
            //////////       ",[tbl_adisyon_dizayn_33],[tbl_adisyon_dizayn_34],[tbl_adisyon_dizayn_35],[tbl_adisyon_dizayn_36]" +
            //////////       ",[tbl_adisyon_dizayn_37],[tbl_adisyon_dizayn_38],[tbl_adisyon_dizayn_39],[tbl_adisyon_dizayn_40]" +
            //////////       ",[tbl_adisyon_dizayn_41],[tbl_adisyon_dizayn_42],[tbl_adisyon_dizayn_43],[tbl_adisyon_dizayn_44]" +
            //////////       ",[tbl_adisyon_dizayn_45],[tbl_adisyon_dizayn_46],[tbl_adisyon_dizayn_47],[tbl_adisyon_dizayn_48]" +
            //////////       ",[tbl_adisyon_dizayn_49],[tbl_adisyon_dizayn_50],[tbl_adisyon_dizayn_51],[tbl_adisyon_dizayn_52]" +
            //////////       ",[tbl_adisyon_dizayn_53],[tbl_adisyon_dizayn_54],[tbl_adisyon_dizayn_55],[tbl_adisyon_dizayn_56]" +
            //////////       ",[tbl_adisyon_dizayn_57],[tbl_adisyon_dizayn_58],[tbl_adisyon_dizayn_59],[tbl_adisyon_dizayn_60]" +
            //////////       ",[tbl_adisyon_dizayn_61],[tbl_adisyon_dizayn_62],[tbl_adisyon_dizayn_63],[tbl_adisyon_dizayn_64]" +
            //////////       ",[tbl_adisyon_dizayn_65],[tbl_adisyon_dizayn_66],[tbl_adisyon_dizayn_67],[tbl_adisyon_dizayn_68]" +
            //////////       ",[tbl_adisyon_dizayn_69],[tbl_adisyon_dizayn_70],[tbl_adisyon_dizayn_71],[tbl_adisyon_dizayn_72]" +
            //////////       ",[tbl_adisyon_dizayn_73],[tbl_adisyon_dizayn_74],[tbl_adisyon_dizayn_75],[tbl_adisyon_dizayn_76]" +
            //////////       ",[tbl_adisyon_dizayn_77],[tbl_adisyon_dizayn_78],[tbl_adisyon_dizayn_79],[tbl_adisyon_dizayn_80]" +
            //////////       ",[tbl_adisyon_dizayn_81],[tbl_adisyon_dizayn_82],[tbl_adisyon_dizayn_83],[tbl_adisyon_dizayn_84]" +
            //////////       ",[tbl_adisyon_dizayn_85],[tbl_adisyon_dizayn_86],[tbl_adisyon_dizayn_87]" +
            //////////       ",[tbl_adisyon_dizayn_90],[tbl_adisyon_dizayn_91],[tbl_adisyon_dizayn_92],[tbl_adisyon_dizayn_93]," +
            //////////       "[tbl_adisyon_dizayn_94],[tbl_adisyon_dizayn_95],[tbl_adisyon_dizayn_96],[tbl_adisyon_dizayn_97]," +
            //////////       "[tbl_adisyon_dizayn_98],[tbl_adisyon_dizayn_99],[tbl_adisyon_dizayn_100],[tbl_adisyon_dizayn_101]" +
            //////////       "FROM [tbl_adisyon_dizayn] where tbl_adisyon_varsayilan='1' and " +
            //////////       "tbl_adisyon_dizayn_tip_id='5' and tbl_adisyon_dizayn_durum='1'";
            //////////    #endregion
            //////////    SqlDataReader mysqlrdrprint = MySqlCmd.ExecuteReader();
            //////////    if (mysqlrdrprint.Read())
            //////////    {
            //////////        #region
            //////////        string dizayn1 = mysqlrdrprint["tbl_adisyon_dizayn_1"].ToString();
            //////////        string dizayn2 = mysqlrdrprint["tbl_adisyon_dizayn_2"].ToString();
            //////////        string dizayn3 = mysqlrdrprint["tbl_adisyon_dizayn_3"].ToString();
            //////////        string dizayn4 = mysqlrdrprint["tbl_adisyon_dizayn_4"].ToString();
            //////////        string dizayn5 = mysqlrdrprint["tbl_adisyon_dizayn_5"].ToString();
            //////////        string dizayn6 = mysqlrdrprint["tbl_adisyon_dizayn_6"].ToString();
            //////////        string dizayn7 = mysqlrdrprint["tbl_adisyon_dizayn_7"].ToString();
            //////////        string dizayn8 = mysqlrdrprint["tbl_adisyon_dizayn_8"].ToString();
            //////////        string dizayn9 = mysqlrdrprint["tbl_adisyon_dizayn_9"].ToString();
            //////////        string dizayn10 = mysqlrdrprint["tbl_adisyon_dizayn_10"].ToString();
            //////////        string dizayn11 = mysqlrdrprint["tbl_adisyon_dizayn_11"].ToString();
            //////////        string dizayn12 = mysqlrdrprint["tbl_adisyon_dizayn_12"].ToString();
            //////////        string dizayn13 = mysqlrdrprint["tbl_adisyon_dizayn_13"].ToString();
            //////////        string dizayn14 = mysqlrdrprint["tbl_adisyon_dizayn_14"].ToString();
            //////////        string dizayn15 = mysqlrdrprint["tbl_adisyon_dizayn_15"].ToString();
            //////////        string dizayn16 = mysqlrdrprint["tbl_adisyon_dizayn_16"].ToString();
            //////////        string dizayn17 = mysqlrdrprint["tbl_adisyon_dizayn_17"].ToString();
            //////////        string dizayn18 = mysqlrdrprint["tbl_adisyon_dizayn_18"].ToString();
            //////////        string dizayn19 = mysqlrdrprint["tbl_adisyon_dizayn_19"].ToString();
            //////////        string dizayn20 = mysqlrdrprint["tbl_adisyon_dizayn_20"].ToString();
            //////////        string dizayn21 = mysqlrdrprint["tbl_adisyon_dizayn_21"].ToString();
            //////////        string dizayn22 = mysqlrdrprint["tbl_adisyon_dizayn_22"].ToString();
            //////////        string dizayn23 = mysqlrdrprint["tbl_adisyon_dizayn_23"].ToString();
            //////////        string dizayn24 = mysqlrdrprint["tbl_adisyon_dizayn_24"].ToString();
            //////////        string dizayn25 = mysqlrdrprint["tbl_adisyon_dizayn_25"].ToString();
            //////////        string dizayn26 = mysqlrdrprint["tbl_adisyon_dizayn_26"].ToString();
            //////////        string dizayn27 = mysqlrdrprint["tbl_adisyon_dizayn_27"].ToString();
            //////////        string dizayn28 = mysqlrdrprint["tbl_adisyon_dizayn_28"].ToString();
            //////////        string dizayn29 = mysqlrdrprint["tbl_adisyon_dizayn_29"].ToString();
            //////////        string dizayn30 = mysqlrdrprint["tbl_adisyon_dizayn_30"].ToString();
            //////////        string dizayn31 = mysqlrdrprint["tbl_adisyon_dizayn_31"].ToString();
            //////////        string dizayn32 = mysqlrdrprint["tbl_adisyon_dizayn_32"].ToString();
            //////////        string dizayn33 = mysqlrdrprint["tbl_adisyon_dizayn_33"].ToString();
            //////////        string dizayn34 = mysqlrdrprint["tbl_adisyon_dizayn_34"].ToString();
            //////////        string dizayn35 = mysqlrdrprint["tbl_adisyon_dizayn_35"].ToString();
            //////////        string dizayn36 = mysqlrdrprint["tbl_adisyon_dizayn_36"].ToString();
            //////////        string dizayn37 = mysqlrdrprint["tbl_adisyon_dizayn_37"].ToString();
            //////////        string dizayn38 = mysqlrdrprint["tbl_adisyon_dizayn_38"].ToString();
            //////////        string dizayn39 = mysqlrdrprint["tbl_adisyon_dizayn_39"].ToString();
            //////////        string dizayn40 = mysqlrdrprint["tbl_adisyon_dizayn_40"].ToString();
            //////////        string dizayn41 = mysqlrdrprint["tbl_adisyon_dizayn_41"].ToString();
            //////////        string dizayn42 = mysqlrdrprint["tbl_adisyon_dizayn_42"].ToString();
            //////////        string dizayn43 = mysqlrdrprint["tbl_adisyon_dizayn_43"].ToString();
            //////////        string dizayn44 = mysqlrdrprint["tbl_adisyon_dizayn_44"].ToString();
            //////////        string dizayn45 = mysqlrdrprint["tbl_adisyon_dizayn_45"].ToString();
            //////////        string dizayn46 = mysqlrdrprint["tbl_adisyon_dizayn_46"].ToString();
            //////////        string dizayn47 = mysqlrdrprint["tbl_adisyon_dizayn_47"].ToString();
            //////////        string dizayn48 = mysqlrdrprint["tbl_adisyon_dizayn_48"].ToString();
            //////////        string dizayn49 = mysqlrdrprint["tbl_adisyon_dizayn_49"].ToString();
            //////////        string dizayn50 = mysqlrdrprint["tbl_adisyon_dizayn_50"].ToString();
            //////////        string dizayn51 = mysqlrdrprint["tbl_adisyon_dizayn_51"].ToString();
            //////////        string dizayn52 = mysqlrdrprint["tbl_adisyon_dizayn_52"].ToString();
            //////////        string dizayn53 = mysqlrdrprint["tbl_adisyon_dizayn_53"].ToString();
            //////////        string dizayn54 = mysqlrdrprint["tbl_adisyon_dizayn_54"].ToString();
            //////////        string dizayn55 = mysqlrdrprint["tbl_adisyon_dizayn_55"].ToString();
            //////////        string dizayn56 = mysqlrdrprint["tbl_adisyon_dizayn_56"].ToString();
            //////////        string dizayn57 = mysqlrdrprint["tbl_adisyon_dizayn_57"].ToString();
            //////////        string dizayn58 = mysqlrdrprint["tbl_adisyon_dizayn_58"].ToString();
            //////////        string dizayn59 = mysqlrdrprint["tbl_adisyon_dizayn_59"].ToString();
            //////////        string dizayn60 = mysqlrdrprint["tbl_adisyon_dizayn_60"].ToString();
            //////////        string dizayn61 = mysqlrdrprint["tbl_adisyon_dizayn_61"].ToString();
            //////////        string dizayn62 = mysqlrdrprint["tbl_adisyon_dizayn_62"].ToString();
            //////////        string dizayn63 = mysqlrdrprint["tbl_adisyon_dizayn_63"].ToString();
            //////////        string dizayn64 = mysqlrdrprint["tbl_adisyon_dizayn_64"].ToString();
            //////////        string dizayn65 = mysqlrdrprint["tbl_adisyon_dizayn_65"].ToString();
            //////////        string dizayn66 = mysqlrdrprint["tbl_adisyon_dizayn_66"].ToString();
            //////////        string dizayn67 = mysqlrdrprint["tbl_adisyon_dizayn_67"].ToString();
            //////////        string dizayn68 = mysqlrdrprint["tbl_adisyon_dizayn_68"].ToString();
            //////////        string dizayn69 = mysqlrdrprint["tbl_adisyon_dizayn_69"].ToString();
            //////////        string dizayn70 = mysqlrdrprint["tbl_adisyon_dizayn_70"].ToString();
            //////////        string dizayn71 = mysqlrdrprint["tbl_adisyon_dizayn_71"].ToString();
            //////////        string dizayn72 = mysqlrdrprint["tbl_adisyon_dizayn_72"].ToString();
            //////////        string dizayn73 = mysqlrdrprint["tbl_adisyon_dizayn_73"].ToString();
            //////////        string dizayn74 = mysqlrdrprint["tbl_adisyon_dizayn_74"].ToString();
            //////////        string dizayn75 = mysqlrdrprint["tbl_adisyon_dizayn_75"].ToString();
            //////////        string dizayn76 = mysqlrdrprint["tbl_adisyon_dizayn_76"].ToString();
            //////////        string dizayn77 = mysqlrdrprint["tbl_adisyon_dizayn_77"].ToString();
            //////////        string dizayn78 = mysqlrdrprint["tbl_adisyon_dizayn_78"].ToString();
            //////////        string dizayn79 = mysqlrdrprint["tbl_adisyon_dizayn_79"].ToString();
            //////////        string dizayn80 = mysqlrdrprint["tbl_adisyon_dizayn_80"].ToString();
            //////////        string dizayn81 = mysqlrdrprint["tbl_adisyon_dizayn_81"].ToString();
            //////////        string dizayn82 = mysqlrdrprint["tbl_adisyon_dizayn_82"].ToString();
            //////////        string dizayn83 = mysqlrdrprint["tbl_adisyon_dizayn_83"].ToString();
            //////////        string dizayn84 = mysqlrdrprint["tbl_adisyon_dizayn_84"].ToString();
            //////////        string dizayn90 = mysqlrdrprint["tbl_adisyon_dizayn_90"].ToString();
            //////////        string dizayn91 = mysqlrdrprint["tbl_adisyon_dizayn_91"].ToString();
            //////////        string dizayn92 = mysqlrdrprint["tbl_adisyon_dizayn_92"].ToString();
            //////////        string dizayn93 = mysqlrdrprint["tbl_adisyon_dizayn_93"].ToString();
            //////////        string dizayn94 = mysqlrdrprint["tbl_adisyon_dizayn_94"].ToString();
            //////////        string dizayn95 = mysqlrdrprint["tbl_adisyon_dizayn_95"].ToString();
            //////////        string dizayn96 = mysqlrdrprint["tbl_adisyon_dizayn_96"].ToString();
            //////////        string dizayn97 = mysqlrdrprint["tbl_adisyon_dizayn_97"].ToString();
            //////////        string dizayn98 = mysqlrdrprint["tbl_adisyon_dizayn_98"].ToString();
            //////////        string dizayn99 = mysqlrdrprint["tbl_adisyon_dizayn_99"].ToString();
            //////////        string dizayn100 = mysqlrdrprint["tbl_adisyon_dizayn_100"].ToString();
            //////////        string dizayn101 = mysqlrdrprint["tbl_adisyon_dizayn_101"].ToString();
            //////////        #endregion
            //////////        StringFormat drawFormat = new StringFormat();
            //////////        drawFormat.FormatFlags = StringFormatFlags.DisplayFormatControl;
            //////////        #region adisyon bastırırlıyor
            //////////        Font font = new Font("arial", 9);//Times New Roman-Arial
            //////////        Brush siyah;
            //////////        siyah = Brushes.Black;
            //////////        //MySqlConn.Close();
            //////////        //MySqlConn.Open();
            //////////        //SqlCommand mycmd3 = new SqlCommand("SELECT sum(odeme_tutar)as tutar FROM odeme_tbl where odeme_adisyon_no=@1 group by odeme_adisyon_no", MySqlConn);
            //////////        //mycmd3.Parameters.Clear();
            //////////        //mycmd3.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;

            //////////        //SqlDataReader mydr3 = mycmd3.ExecuteReader();
            //////////        //if (mydr3.Read())
            //////////        //{

            //////////        //    podenmis = mydr3["tutar"].ToString();

            //////////        //}
            //////////        //else
            //////////        //{
            //////////        //    podenmis = "0";
            //////////        //}

            //////////        MySqlConn.Close();
            //////////        MySqlConn.Open();
            //////////        SqlCommand mycmd33 = new SqlCommand("select sum(sip_temp_tutar) as toptoplam from sip_temp_tbl " +
            //////////    "where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'" +
            //////////    "group by sip_temp_adisyon_no", MySqlConn);
            //////////        mycmd33.Parameters.Clear();
            //////////        mycmd33.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////        SqlDataAdapter myadpt33 = new SqlDataAdapter(mycmd33);
            //////////        DataSet ds33 = new DataSet();
            //////////        myadpt33.Fill(ds33);
            //////////        DataRowCollection drc33 = ds33.Tables[0].Rows;
            //////////        int sayi33 = drc33.Count;
            //////////        if (sayi33 > 0)
            //////////        {

            //////////            foreach (DataRow dr33 in drc33)
            //////////            {


            //////////                //ptoplam = dr33["toptoplam"].ToString();
            //////////                //pindirim = dr33["sip_detay_indirim_tutar"].ToString();
            //////////                //label1.Text = ptoplam;
            //////////                //label1.Text = pindirim;
            //////////            }
            //////////        }
            //////////        SqlCommand mycmd1 = new SqlCommand("select kullanici_ad,sip_detay_tutar,masa_ad,sip_detay_alt_adisyon," +
            //////////    "sip_detay_adisyon_no,sip_detay_indirim_tutar,sip_detay_kuver_adet,sip_detay_acilis_tarih " +
            //////////    "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
            //////////    "inner join masa_tbl on masa_id=sip_detay_masa_id inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no " +
            //////////    "where sip_detay_adisyon_no=@1 and sip_temp_durum='0'", MySqlConn);
            //////////        mycmd1.Parameters.Clear();
            //////////        mycmd1.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////        SqlDataAdapter myadpt1 = new SqlDataAdapter(mycmd1);
            //////////        DataSet ds1 = new DataSet();
            //////////        myadpt1.Fill(ds1);
            //////////        DataRowCollection drc1 = ds1.Tables[0].Rows;
            //////////        int sayi1 = drc1.Count;
            //////////        if (sayi1 > 0)
            //////////        {

            //////////            foreach (DataRow dr1 in drc1)
            //////////            {

            //////////                adkul = dr1["kullanici_ad"].ToString().Replace("ü", "u");
            //////////                adkul = dr1["kullanici_ad"].ToString().Replace("Ü", "U");
            //////////                adkul = adkul.Replace("ö", "o");
            //////////                adkul = adkul.Replace("Ö", "O");
            //////////                adkul = adkul.Replace("İ", "I");
            //////////                adkul = adkul.Replace("ı", "i");
            //////////                adkul = adkul.Replace("Ğ", "G");
            //////////                adkul = adkul.Replace("ğ", "g");
            //////////                adkul = adkul.Replace("Ş", "S");
            //////////                adkul = adkul.Replace("ş", "s");
            //////////                adkul = adkul.Replace("Ç", "C");
            //////////                adkul = adkul.Replace("ç", "c");

            //////////                pkuver = dr1["sip_detay_kuver_adet"].ToString();
            //////////                pgarson = adkul;
            //////////                pmasa = dr1["masa_ad"].ToString();
            //////////                // ptoplam = dr1["sip_detay_tutar"].ToString();
            //////////                pindirim = dr1["sip_detay_indirim_tutar"].ToString();
            //////////                //label1.Text = ptoplam;
            //////////                //label1.Text = pindirim;
            //////////            }
            //////////        }

            //////////        int y = 0;
            //////////        x2 = "55";
            //////////        y2 = "90";
            //////////        y1 = "210";
            //////////        e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            //////////        if (dizayn90 == "0")
            //////////        {
            //////////            e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, font, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
            //////////        }
            //////////        else
            //////////        {
            //////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, fontBold, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
            //////////        }
            //////////        e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), font, siyah, Convert.ToInt32(dizayn17)+5, Convert.ToInt32(dizayn18)+5);
            //////////        if (dizayn91 == "0")
            //////////        {
            //////////            ////////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn69), Convert.ToInt32(dizayn70));
            //////////        }
            //////////        else
            //////////        {
            //////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            ////////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, fontBold, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
            //////////        }
            //////////        ////////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            //////////        if (dizayn92 == "0")
            //////////        {
            //////////            ////////////////e.Graphics.DrawString(dizayn6 + " " + pmasa, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            //////////        }
            //////////        else
            //////////        {
            //////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            ////////////////e.Graphics.DrawString(dizayn6 + " " + pmasa, fontBold, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            //////////        }
            //////////        if (dizayn93 == "0")
            //////////        {
            //////////            ////////////////e.Graphics.DrawString(dizayn16 + " " + pkuver, font, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
            //////////        }
            //////////        else
            //////////        {
            //////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            ////////////////e.Graphics.DrawString(dizayn16 + " " + pkuver, fontBold, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
            //////////        }
            //////////        if (dizayn94 == "0")
            //////////        {
            //////////            e.Graphics.DrawString(dizayn21, font, siyah, Convert.ToInt32(dizayn22), Convert.ToInt32(dizayn23));
            //////////        }
            //////////        else
            //////////        {
            //////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            e.Graphics.DrawString(dizayn21 + " ", fontBold, siyah, Convert.ToInt32(dizayn22), Convert.ToInt32(dizayn23));
            //////////        }
            //////////        if (dizayn95 == "0")
            //////////        {
            //////////            e.Graphics.DrawString(dizayn26, font, siyah, Convert.ToInt32(dizayn27), Convert.ToInt32(dizayn28));
            //////////        }
            //////////        else
            //////////        {
            //////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            e.Graphics.DrawString(dizayn26 + " ", fontBold, siyah, Convert.ToInt32(dizayn27), Convert.ToInt32(dizayn28));
            //////////        }
            //////////        if (dizayn96 == "0")
            //////////        {
            //////////            e.Graphics.DrawString(dizayn31, font, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
            //////////        }
            //////////        else
            //////////        {
            //////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            //e.Graphics.DrawString(dizayn31 + " ", fontBold, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
            //////////        }
            //////////        //e.Graphics.DrawString("-------------------------------", font, siyah, Convert.ToInt32(dizayn21), Convert.ToInt32(dizayn70));

            //////////        #region karısık olmadan bas
            //////////        MySqlConn.Close();
            //////////        MySqlConn.Open();
            //////////        SqlCommand mycmd = new SqlCommand("select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
            //////////            "sum(sip_temp_miktar)as toplam,sum(sip_temp_tutar)as tutartoplam from sip_temp_tbl " +
            //////////            "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 " +
            //////////            "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' and sip_temp_durum='0' and sip_temp_durum='0' group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
            //////////            "sip_temp_alt_id,sip_temp_miktar order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar", MySqlConn);
            //////////        mycmd.Parameters.Clear();
            //////////        mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////        SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
            //////////        DataSet ds = new DataSet();
            //////////        myadpt.Fill(ds);
            //////////        DataRowCollection drc = ds.Tables[0].Rows;
            //////////        int sayi = drc.Count;
            //////////        if (sayi > 0)
            //////////        {
            //////////            y = Convert.ToInt32(dizayn63);
            //////////            foreach (DataRow dr in drc)
            //////////            {

            //////////                #region tüm ürünler bastırılıyo
            //////////                string ad = dr["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                ad = dr["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                ad = ad.Replace("ö", "o");
            //////////                ad = ad.Replace("Ö", "O");
            //////////                ad = ad.Replace("İ", "I");
            //////////                ad = ad.Replace("ı", "i");
            //////////                ad = ad.Replace("Ğ", "G");
            //////////                ad = ad.Replace("ğ", "g");
            //////////                ad = ad.Replace("Ş", "S");
            //////////                ad = ad.Replace("ş", "s");
            //////////                ad = ad.Replace("Ç", "C");
            //////////                ad = ad.Replace("ç", "c");
            //////////                if (ad == "KARISIK")
            //////////                {

            //////////                }
            //////////                else
            //////////                {
            //////////                    if (ad.Length > 15)
            //////////                    {
            //////////                        ad = ad.Substring(0, 15);
            //////////                    }
            //////////                    else
            //////////                    {
            //////////                        ad = ad;
            //////////                    }


            //////////                    //tooo = Math.Round(Convert.ToDecimal(dr["Tutar"].ToString()), 2);
            //////////                    //MessageBox.Show(Convert.ToString(Convert.ToDecimal(dr["Tutar"].ToString()).ToString("#,##0.00")));


            //////////                    string tip = "";
            //////////                    if (Convert.ToInt32(dr["toplam"]) <= 0)
            //////////                    {
            //////////                        tip = ".";
            //////////                    }
            //////////                    else
            //////////                    {
            //////////                        tip = dr["toplam"].ToString();
            //////////                    }
            //////////                    //if(dr["sip_temp_miktar"].ToString()=="1.00000")
            //////////                    //tip="1";
            //////////                    //else if(dr["sip_temp_miktar"].ToString()=="0.50000")
            //////////                    //tip="0,5";
            //////////                    //else if(dr["sip_temp_miktar"].ToString()=="1.50000")
            //////////                    //tip="1,5";
            //////////                    //else if(dr["sip_temp_miktar"].ToString()=="200000")
            //////////                    //tip="2";	
            //////////                    //else
            //////////                    //tip=".";

            //////////                    e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            //////////                    e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            //////////                    if (tip == ".")
            //////////                    {
            //////////                        e.Graphics.DrawString(dr["toplam"].ToString(), font, siyah, Convert.ToInt32(dizayn64), y, drawFormat);
            //////////                    }
            //////////                    else
            //////////                    {
            //////////                        string toplam = dr["tutartoplam"].ToString();
            //////////                        toplam = Convert.ToString(Convert.ToDecimal(toplam).ToString("#,##0.00#"));
            //////////                        string miktar = dr["toplam"].ToString();
            //////////                        miktar = Convert.ToString(Convert.ToDecimal(miktar).ToString("#,##0.##"));
            //////////                        e.Graphics.DrawString(miktar, font, siyah, Convert.ToInt32(dizayn64), y);
            //////////                        e.Graphics.DrawString(toplam, font, siyah, Convert.ToInt32(dizayn66), y);
            //////////                    }
            //////////                    #region ekstra ozellik ekleye bakılıyor
            //////////                    MySqlConn.Close();
            //////////                    MySqlConn.Open();
            //////////                    SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
            //////////                        "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", MySqlConn);
            //////////                    mycmd7.Parameters.Clear();
            //////////                    mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////                    mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////                    mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////                    SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
            //////////                    DataSet ds7 = new DataSet();
            //////////                    myadpt7.Fill(ds7);
            //////////                    DataRowCollection drc7 = ds7.Tables[0].Rows;
            //////////                    int sayi7 = drc7.Count;
            //////////                    if (sayi7 > 0)
            //////////                    {

            //////////                        foreach (DataRow dr7 in drc7)
            //////////                        {
            //////////                            string ozelad1;
            //////////                            if (dr7["ekstra_ad"].ToString().Length > 20)
            //////////                                ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
            //////////                            else
            //////////                                ozelad1 = dr7["ekstra_ad"].ToString();
            //////////                            e.Graphics.DrawString(ozelad1, font, siyah, 20, y + 5);
            //////////                            y = y + 5;

            //////////                        }
            //////////                    }
            //////////                    y = y + Convert.ToInt32(dizayn68);
            //////////                    MySqlConn.Close();
            //////////                    MySqlConn.Open();
            //////////                    //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", MySqlConn);
            //////////                    SqlCommand mycmd2 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
            //////////                        "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
            //////////                        "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
            //////////                        "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
            //////////                        "and ekstra_mlzm_ekle_sip_temp_id=@2", MySqlConn);
            //////////                    mycmd2.Parameters.Clear();
            //////////                    mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////                    mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////                    mycmd2.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////                    SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            //////////                    DataSet ds2 = new DataSet();
            //////////                    myadpt2.Fill(ds2);
            //////////                    DataRowCollection drc2 = ds2.Tables[0].Rows;
            //////////                    int sayi2 = drc2.Count;
            //////////                    if (sayi2 > 0)
            //////////                    {
            //////////                        #region urun ozellik kayıt ediliyo
            //////////                        foreach (DataRow dr2 in drc2)
            //////////                        {

            //////////                            ad = dr2["malzemeAd"].ToString().Replace("ü", "u");
            //////////                            ad = dr2["malzemeAd"].ToString().Replace("Ü", "U");
            //////////                            ad = ad.Replace("ö", "o");
            //////////                            ad = ad.Replace("Ö", "O");
            //////////                            ad = ad.Replace("İ", "I");
            //////////                            ad = ad.Replace("ı", "i");
            //////////                            ad = ad.Replace("Ğ", "G");
            //////////                            ad = ad.Replace("ğ", "g");
            //////////                            ad = ad.Replace("Ş", "S");
            //////////                            ad = ad.Replace("ş", "s");
            //////////                            ad = ad.Replace("Ç", "C");
            //////////                            ad = ad.Replace("ç", "c");
            //////////                            string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            //////////                            string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            //////////                            if (ad.Length > 25)
            //////////                                ad = ad.Substring(0, 25);
            //////////                            else
            //////////                                ad = ad;
            //////////                            e.Graphics.DrawString(ad + " " + miktar, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            //////////                            y = y + Convert.ToInt32(dizayn68);


            //////////                        }
            //////////                        #endregion
            //////////                    }
            //////////                    #endregion
            //////////                    MySqlConn.Close();
            //////////                    MySqlConn.Open();
            //////////                    //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", MySqlConn);
            //////////                    SqlCommand mycmd25 = new SqlCommand("select stk_krt_ad,sip_temp_menu_miktar from sip_temp_menu_tbl,stk_krt_tbl " +
            //////////                    "where sip_temp_menu_sip_temp_id=@1 and sip_temp_menu_icerik_id=stk_krt_id and sip_temp_menu_adisyon_no=@3", MySqlConn);
            //////////                    mycmd25.Parameters.Clear();
            //////////                    ////////mycmd25.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////                    mycmd25.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////                    mycmd25.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////                    SqlDataAdapter myadpt25 = new SqlDataAdapter(mycmd25);
            //////////                    DataSet ds25 = new DataSet();
            //////////                    myadpt25.Fill(ds25);
            //////////                    DataRowCollection drc25 = ds25.Tables[0].Rows;
            //////////                    int sayi25 = drc25.Count;
            //////////                    if (sayi25 > 0)
            //////////                    {
            //////////                        #region urun ozellik kayıt ediliyo
            //////////                        foreach (DataRow dr25 in drc25)
            //////////                        {
            //////////                            string admuad = "";
            //////////                            admuad = dr25["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                            admuad = dr25["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                            admuad = admuad.Replace("ö", "o");
            //////////                            admuad = admuad.Replace("Ö", "O");
            //////////                            admuad = admuad.Replace("İ", "I");
            //////////                            admuad = admuad.Replace("ı", "i");
            //////////                            admuad = admuad.Replace("Ğ", "G");
            //////////                            admuad = admuad.Replace("ğ", "g");
            //////////                            admuad = admuad.Replace("Ş", "S");
            //////////                            admuad = admuad.Replace("ş", "s");
            //////////                            admuad = admuad.Replace("Ç", "C");
            //////////                            admuad = admuad.Replace("ç", "c");
            //////////                            string miktarmuad = Convert.ToString(Convert.ToDecimal(dr25["sip_temp_menu_miktar"]).ToString("#,##0.##"));
            //////////                            if (admuad.Length > 25)
            //////////                                admuad = admuad.Substring(0, 25);
            //////////                            else
            //////////                                admuad = admuad;
            //////////                            e.Graphics.DrawString(admuad + " " + miktarmuad, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            //////////                            y = y + Convert.ToInt32(dizayn68);
            //////////                        }
            //////////                        #endregion
            //////////                    }
            //////////                    //#region ekstra ozellik ekleye bakılıyor
            //////////                    MySqlConn.Close();
            //////////                    MySqlConn.Open();
            //////////                    //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", MySqlConn);
            //////////                    SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2", MySqlConn);
            //////////                    mycmd23.Parameters.Clear();
            //////////                    //////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////                    //////mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            //////////                    mycmd23.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////                    SqlDataAdapter myadpt23 = new SqlDataAdapter(mycmd23);
            //////////                    DataSet ds23 = new DataSet();
            //////////                    myadpt23.Fill(ds23);
            //////////                    DataRowCollection drc23 = ds23.Tables[0].Rows;
            //////////                    int sayi23 = drc23.Count;
            //////////                    if (sayi23 > 0)
            //////////                    {
            //////////                        foreach (DataRow dr23 in drc23)
            //////////                        {
            //////////                            string adacik = "";
            //////////                            adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("ü", "u");
            //////////                            adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("Ü", "U");
            //////////                            adacik = adacik.Replace("ö", "o");
            //////////                            adacik = adacik.Replace("Ö", "O");
            //////////                            adacik = adacik.Replace("İ", "I");
            //////////                            adacik = adacik.Replace("ı", "i");
            //////////                            adacik = adacik.Replace("Ğ", "G");
            //////////                            adacik = adacik.Replace("ğ", "g");
            //////////                            adacik = adacik.Replace("Ş", "S");
            //////////                            adacik = adacik.Replace("ş", "s");
            //////////                            adacik = adacik.Replace("Ç", "C");
            //////////                            adacik = adacik.Replace("ç", "c");
            //////////                            //string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            //////////                            //string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            //////////                            if (adacik.Length > 25)
            //////////                                adacik = ad.Substring(0, 25);
            //////////                            else
            //////////                                adacik = adacik;
            //////////                            e.Graphics.DrawString(adacik, font, siyah, Convert.ToInt32(dizayn62) + 7, y + 2);
            //////////                        }
            //////////                    }
            //////////                    //#endregion
            //////////                    y = y + Convert.ToInt32(dizayn68);

            //////////                #endregion

            //////////                }
            //////////            }
            //////////        #endregion
            //////////            #region karısık bas
            //////////            MySqlConn.Close();
            //////////            MySqlConn.Open();
            //////////            SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
            //////////            " where sip_temp_adisyon_no=@1  and sip_temp_stk_krt_id='1'and sip_temp_durum='0' group by sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar", MySqlConn);
            //////////            mycmd11.Parameters.Clear();
            //////////            mycmd11.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////            SqlDataAdapter myadpt11 = new SqlDataAdapter(mycmd11);
            //////////            DataSet ds11 = new DataSet();
            //////////            myadpt11.Fill(ds11);
            //////////            DataRowCollection drc11 = ds11.Tables[0].Rows;
            //////////            int sayi11 = drc11.Count;
            //////////            if (sayi11 > 0)
            //////////            {
            //////////                if (y <= Convert.ToInt32(dizayn63))
            //////////                    y = Convert.ToInt32(dizayn63);
            //////////                foreach (DataRow dr11 in drc11)
            //////////                {
            //////////                    #region tüm ürünler bastırılıyo
            //////////                    string ad11;
            //////////                    ad11 = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                    ad11 = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                    ad11 = ad11.Replace("ö", "o");
            //////////                    ad11 = ad11.Replace("Ö", "O");
            //////////                    ad11 = ad11.Replace("İ", "I");
            //////////                    ad11 = ad11.Replace("ı", "i");
            //////////                    ad11 = ad11.Replace("Ğ", "G");
            //////////                    ad11 = ad11.Replace("ğ", "g");
            //////////                    ad11 = ad11.Replace("Ş", "S");
            //////////                    ad11 = ad11.Replace("ş", "s");
            //////////                    ad11 = ad11.Replace("Ç", "C");
            //////////                    ad11 = ad11.Replace("ç", "c");
            //////////                    if (ad11.Length > 15)
            //////////                        ad11 = ad11.Substring(0, 15);
            //////////                    else
            //////////                        ad11 = ad11;

            //////////                    e.Graphics.DrawString(ad11, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            //////////                    // buradan iti baren adisyonda krışığın alt kısmı basılıyor
            //////////                    MySqlConn.Close();
            //////////                    MySqlConn.Open();
            //////////                    MySqlCmd.CommandText = "select * from stk_krt_tbl inner join sip_temp_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_alt_id=@1";
            //////////                    MySqlCmd.Parameters.Clear();
            //////////                    MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["stk_krt_id"].ToString();
            //////////                    SqlDataAdapter myadptkar = new SqlDataAdapter(MySqlCmd);
            //////////                    DataSet dskar = new DataSet();
            //////////                    myadptkar.Fill(dskar);
            //////////                    DataRowCollection drckar = dskar.Tables[0].Rows;
            //////////                    int sayikar = drckar.Count;
            //////////                    if (sayikar > 0)
            //////////                    {

            //////////                        foreach (DataRow drkar in drckar)
            //////////                        {
            //////////                            string adkar;
            //////////                            adkar = drkar["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                            adkar = drkar["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                            adkar = adkar.Replace("ö", "o");
            //////////                            adkar = adkar.Replace("Ö", "O");
            //////////                            adkar = adkar.Replace("İ", "I");
            //////////                            adkar = adkar.Replace("ı", "i");
            //////////                            adkar = adkar.Replace("Ğ", "G");
            //////////                            adkar = adkar.Replace("ğ", "g");
            //////////                            adkar = adkar.Replace("Ş", "S");
            //////////                            adkar = adkar.Replace("ş", "s");
            //////////                            adkar = adkar.Replace("Ç", "C");
            //////////                            adkar = adkar.Replace("ç", "c");
            //////////                            if (adkar.Length > 25)
            //////////                                adkar = adkar.Substring(0, 25);
            //////////                            else
            //////////                                adkar = adkar;

            //////////                            e.Graphics.DrawString(adkar, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            //////////                            e.Graphics.DrawString(string.Format(" {0}    {1,5:#,###.00;-#,###.00}", "", Convert.ToDecimal(drkar["sip_temp_tutar"].ToString()).ToString("#,##0.00")), font, siyah, Convert.ToInt32(dizayn66), y, drawFormat);
            //////////                            y = y + Convert.ToInt32(dizayn68);
            //////////                            #region ekstra ozellik ekleye bakılıyor
            //////////                            MySqlConn.Close();
            //////////                            MySqlConn.Open();
            //////////                            SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
            //////////                                "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", MySqlConn);
            //////////                            mycmd7.Parameters.Clear();
            //////////                            mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////                            mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////                            mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            //////////                            SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
            //////////                            DataSet ds7 = new DataSet();
            //////////                            myadpt7.Fill(ds7);
            //////////                            DataRowCollection drc7 = ds7.Tables[0].Rows;
            //////////                            int sayi7 = drc7.Count;
            //////////                            if (sayi7 > 0)
            //////////                            {

            //////////                                foreach (DataRow dr7 in drc7)
            //////////                                {
            //////////                                    string ozelad1;
            //////////                                    if (dr7["ekstra_ad"].ToString().Length > 20)
            //////////                                        ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
            //////////                                    else
            //////////                                        ozelad1 = dr7["ekstra_ad"].ToString();
            //////////                                    e.Graphics.DrawString(ozelad1, font, siyah, 20, y + 5);
            //////////                                    y = y + 5;

            //////////                                }
            //////////                            }
            //////////                            y = y + Convert.ToInt32(dizayn68);

            //////////                            MySqlConn.Close();
            //////////                            MySqlConn.Open();
            //////////                            SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", MySqlConn);
            //////////                            mycmd2.Parameters.Clear();
            //////////                            mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

            //////////                            SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            //////////                            DataSet ds2 = new DataSet();
            //////////                            myadpt2.Fill(ds2);
            //////////                            DataRowCollection drc2 = ds2.Tables[0].Rows;
            //////////                            int sayi2 = drc2.Count;
            //////////                            if (sayi2 > 0)
            //////////                            {
            //////////                                #region urun ozellik kayıt ediliyo
            //////////                                foreach (DataRow dr2 in drc2)
            //////////                                {
            //////////                                    string ad = "";
            //////////                                    ad = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                                    ad = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                                    ad = ad.Replace("ö", "o");
            //////////                                    ad = ad.Replace("Ö", "O");
            //////////                                    ad = ad.Replace("İ", "I");
            //////////                                    ad = ad.Replace("ı", "i");
            //////////                                    ad = ad.Replace("Ğ", "G");
            //////////                                    ad = ad.Replace("ğ", "g");
            //////////                                    ad = ad.Replace("Ş", "S");
            //////////                                    ad = ad.Replace("ş", "s");
            //////////                                    ad = ad.Replace("Ç", "C");
            //////////                                    ad = ad.Replace("ç", "c");
            //////////                                    if (ad.Length > 25)
            //////////                                        ad = ad.Substring(0, 25);
            //////////                                    else
            //////////                                        ad = ad;
            //////////                                    e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
            //////////                                    y = y + Convert.ToInt32(dizayn68);


            //////////                                }
            //////////                                #endregion
            //////////                            }

            //////////                            #endregion
            //////////                        }
            //////////                    }




            //////////                    MySqlConn.Close();
            //////////                    MySqlConn.Open();
            //////////                    SqlCommand mycmd12 = new SqlCommand("select * from sip_temp_alt_tbl inner join stk_krt_tbl on sip_temp_alt_stk_krt_id=stk_krt_id  where sip_temp_alt_ust_id=@1", MySqlConn);
            //////////                    mycmd12.Parameters.Clear();
            //////////                    mycmd12.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            //////////                    //string s = dr11["sip_temp_stk_krt_id"].ToString();
            //////////                    //s = s;
            //////////                    SqlDataAdapter myadpt12 = new SqlDataAdapter(mycmd12);
            //////////                    DataSet ds12 = new DataSet();
            //////////                    myadpt12.Fill(ds12);
            //////////                    DataRowCollection drc12 = ds12.Tables[0].Rows;
            //////////                    int sayi12 = drc12.Count;
            //////////                    if (sayi12 > 0)
            //////////                    {
            //////////                        #region urun ozellik kayıt ediliyo
            //////////                        foreach (DataRow dr12 in drc12)
            //////////                        {

            //////////                            ad11 = dr12["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                            ad11 = dr12["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                            ad11 = ad11.Replace("ö", "o");
            //////////                            ad11 = ad11.Replace("Ö", "O");
            //////////                            ad11 = ad11.Replace("İ", "I");
            //////////                            ad11 = ad11.Replace("ı", "i");
            //////////                            ad11 = ad11.Replace("Ğ", "G");
            //////////                            ad11 = ad11.Replace("ğ", "g");
            //////////                            ad11 = ad11.Replace("Ş", "S");
            //////////                            ad11 = ad11.Replace("ş", "s");
            //////////                            ad11 = ad11.Replace("Ç", "C");
            //////////                            ad11 = ad11.Replace("ç", "c");
            //////////                            if (ad11.Length > 25)
            //////////                                ad11 = ad11.Substring(0, 25);
            //////////                            else
            //////////                                ad11 = ad11;
            //////////                            e.Graphics.DrawString(ad11, font, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
            //////////                            string karmiktar = dr12["sip_temp_alt_miktar"].ToString();
            //////////                            karmiktar = Convert.ToString(Convert.ToDecimal(karmiktar).ToString("#,##0.##"));
            //////////                            string kartutar = dr12["sip_temp_alt_tutar"].ToString();
            //////////                            kartutar = Convert.ToString(Convert.ToDecimal(kartutar).ToString("#,##0.00#"));
            //////////                            e.Graphics.DrawString(karmiktar, font, siyah, Convert.ToInt32(dizayn64), y + 5);
            //////////                            //e.Graphics.DrawString(kartutar, font, siyah, Convert.ToInt32(dizayn66), y + 5);
            //////////                            #region ekstra ozellik ekleye bakılıyor
            //////////                            MySqlConn.Close();
            //////////                            MySqlConn.Open();
            //////////                            SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_sip_temp_id=@3 and ekstra_ekle_adisyon_no=@2", MySqlConn);
            //////////                            mycmd7.Parameters.Clear();
            //////////                            mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////                            SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
            //////////                            mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            //////////                            mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////                            DataSet ds7 = new DataSet();
            //////////                            myadpt7.Fill(ds7);
            //////////                            DataRowCollection drc7 = ds7.Tables[0].Rows;
            //////////                            int sayi7 = drc7.Count;
            //////////                            if (sayi7 > 0)
            //////////                            {

            //////////                                foreach (DataRow dr7 in drc7)
            //////////                                {
            //////////                                    string ozelad1;
            //////////                                    if (dr7["ekstra_ad"].ToString().Length > 20)
            //////////                                        ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
            //////////                                    else
            //////////                                        ozelad1 = dr7["ekstra_ad"].ToString();
            //////////                                    e.Graphics.DrawString(ozelad1, font, siyah, 20, y);
            //////////                                    y = y + 5;

            //////////                                }
            //////////                            }
            //////////                            MySqlConn.Close();
            //////////                            MySqlConn.Open();
            //////////                            //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", MySqlConn);
            //////////                            SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2", MySqlConn);
            //////////                            mycmd23.Parameters.Clear();
            //////////                            //////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////                            //////mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            //////////                            mycmd23.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////                            SqlDataAdapter myadpt23 = new SqlDataAdapter(mycmd23);
            //////////                            DataSet ds23 = new DataSet();
            //////////                            myadpt23.Fill(ds23);
            //////////                            DataRowCollection drc23 = ds23.Tables[0].Rows;
            //////////                            int sayi23 = drc23.Count;
            //////////                            if (sayi23 > 0)
            //////////                            {
            //////////                                foreach (DataRow dr23 in drc23)
            //////////                                {
            //////////                                    string adacik = "";
            //////////                                    adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("ü", "u");
            //////////                                    adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("Ü", "U");
            //////////                                    adacik = adacik.Replace("ö", "o");
            //////////                                    adacik = adacik.Replace("Ö", "O");
            //////////                                    adacik = adacik.Replace("İ", "I");
            //////////                                    adacik = adacik.Replace("ı", "i");
            //////////                                    adacik = adacik.Replace("Ğ", "G");
            //////////                                    adacik = adacik.Replace("ğ", "g");
            //////////                                    adacik = adacik.Replace("Ş", "S");
            //////////                                    adacik = adacik.Replace("ş", "s");
            //////////                                    adacik = adacik.Replace("Ç", "C");
            //////////                                    adacik = adacik.Replace("ç", "c");
            //////////                                    //string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            //////////                                    //string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            //////////                                    if (adacik.Length > 25)
            //////////                                        adacik = ad.Substring(0, 25);
            //////////                                    else
            //////////                                        adacik = adacik;
            //////////                                    e.Graphics.DrawString(adacik, font, siyah, Convert.ToInt32(dizayn62) + 7, y + 2);
            //////////                                }
            //////////                            }
            //////////                            MySqlConn.Close();
            //////////                            MySqlConn.Open();
            //////////                            //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", MySqlConn);
            //////////                            SqlCommand mycmd2 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
            //////////                                "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
            //////////                                "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
            //////////                                "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
            //////////                                "and ekstra_mlzm_ekle_sip_temp_id=@2", MySqlConn);
            //////////                            mycmd2.Parameters.Clear();
            //////////                            mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////                            mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            //////////                            mycmd2.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////                            SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            //////////                            DataSet ds2 = new DataSet();
            //////////                            myadpt2.Fill(ds2);
            //////////                            DataRowCollection drc2 = ds2.Tables[0].Rows;
            //////////                            int sayi2 = drc2.Count;
            //////////                            if (sayi2 > 0)
            //////////                            {
            //////////                                #region urun ozellik kayıt ediliyo
            //////////                                foreach (DataRow dr2 in drc2)
            //////////                                {
            //////////                                    string ad = "";
            //////////                                    ad = dr2["malzemeAd"].ToString().Replace("ü", "u");
            //////////                                    ad = dr2["malzemeAd"].ToString().Replace("Ü", "U");
            //////////                                    ad = ad.Replace("ö", "o");
            //////////                                    ad = ad.Replace("Ö", "O");
            //////////                                    ad = ad.Replace("İ", "I");
            //////////                                    ad = ad.Replace("ı", "i");
            //////////                                    ad = ad.Replace("Ğ", "G");
            //////////                                    ad = ad.Replace("ğ", "g");
            //////////                                    ad = ad.Replace("Ş", "S");
            //////////                                    ad = ad.Replace("ş", "s");
            //////////                                    ad = ad.Replace("Ç", "C");
            //////////                                    ad = ad.Replace("ç", "c");
            //////////                                    string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            //////////                                    string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            //////////                                    if (ad.Length > 25)
            //////////                                        ad = ad.Substring(0, 25);
            //////////                                    else
            //////////                                        ad = ad;
            //////////                                    e.Graphics.DrawString(ad + " " + miktar, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            //////////                                    y = y + Convert.ToInt32(dizayn68);


            //////////                                }
            //////////                            }
            //////////                                #endregion
            //////////                            y = y + Convert.ToInt32(dizayn68);

            //////////                            MySqlConn.Close();
            //////////                            MySqlConn.Open();
            //////////                            SqlCommand mycmd22 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", MySqlConn);
            //////////                            mycmd22.Parameters.Clear();
            //////////                            mycmd22.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

            //////////                            SqlDataAdapter myadpt22 = new SqlDataAdapter(mycmd22);
            //////////                            DataSet ds22 = new DataSet();
            //////////                            myadpt2.Fill(ds22);
            //////////                            DataRowCollection drc22 = ds22.Tables[0].Rows;
            //////////                            int sayi22 = drc22.Count;
            //////////                            if (sayi22 > 0)
            //////////                            {
            //////////                                #region urun ozellik kayıt ediliyo
            //////////                                foreach (DataRow dr22 in drc22)
            //////////                                {
            //////////                                    string ad = "";
            //////////                                    ad = dr22["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                                    ad = dr22["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                                    ad = ad.Replace("ö", "o");
            //////////                                    ad = ad.Replace("Ö", "O");
            //////////                                    ad = ad.Replace("İ", "I");
            //////////                                    ad = ad.Replace("ı", "i");
            //////////                                    ad = ad.Replace("Ğ", "G");
            //////////                                    ad = ad.Replace("ğ", "g");
            //////////                                    ad = ad.Replace("Ş", "S");
            //////////                                    ad = ad.Replace("ş", "s");
            //////////                                    ad = ad.Replace("Ç", "C");
            //////////                                    ad = ad.Replace("ç", "c");
            //////////                                    if (ad.Length > 25)
            //////////                                        ad = ad.Substring(0, 25);
            //////////                                    else
            //////////                                        ad = ad;
            //////////                                    e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            //////////                                    y = y + Convert.ToInt32(dizayn68);


            //////////                                }
            //////////                                #endregion
            //////////                            }

            //////////                            #endregion
            //////////                            #region ozellik ekleye bakılıyor
            //////////                            MySqlConn.Close();
            //////////                            MySqlConn.Open();
            //////////                            SqlCommand mycmd13 = new SqlCommand("select * from tbl_ozellik_ekle inner join stk_krt_tbl on stk_krt_id=tbl_ozellik_ekle_urun_id where tbl_ozellik_ekle_urun_sira_no=@1", MySqlConn);
            //////////                            mycmd13.Parameters.Clear();
            //////////                            mycmd13.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////                            SqlDataAdapter myadpt13 = new SqlDataAdapter(mycmd13);
            //////////                            DataSet ds13 = new DataSet();
            //////////                            myadpt13.Fill(ds13);
            //////////                            DataRowCollection drc13 = ds13.Tables[0].Rows;
            //////////                            int sayi13 = drc13.Count;
            //////////                            if (sayi13 > 0)
            //////////                            {

            //////////                                foreach (DataRow dr13 in drc13)
            //////////                                {
            //////////                                    string ozelad;
            //////////                                    if (dr13["stk_krt_ad"].ToString().Length > 20)
            //////////                                        ozelad = dr13["stk_krt_ad"].ToString().Substring(0, 20);
            //////////                                    else
            //////////                                        ozelad = dr13["stk_krt_ad"].ToString();
            //////////                                    e.Graphics.DrawString(ozelad, font, siyah, 10, y);
            //////////                                    e.Graphics.DrawString("1", font, siyah, 50, y);
            //////////                                    e.Graphics.DrawString(dr13["tbl_ozellik_ekle_durum"].ToString(), font, siyah, 55, y);
            //////////                                    y = y + 5;

            //////////                                }
            //////////                            }

            //////////                            #endregion
            //////////                            y = y + Convert.ToInt32(dizayn68);

            //////////                        }
            //////////                        #endregion
            //////////                    }

            //////////                    #endregion

            //////////                }
            //////////            }
            //////////            #endregion
            //////////            e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            //////////            y = y + 10;
            //////////            MySqlConn.Close();
            //////////            MySqlConn.Open();
            //////////            SqlCommand mycmd29 = new SqlCommand("select kullanici_ad from sip_detay_tbl inner join kullanici on sip_detay_kurye_id=kullanici_id  " +
            //////////            "where kullanici_tur='3' and sip_detay_adisyon_no=@1", MySqlConn);
            //////////            mycmd29.Parameters.Clear();
            //////////            mycmd29.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////            SqlDataAdapter myadpt29 = new SqlDataAdapter(mycmd29);
            //////////            DataSet ds29 = new DataSet();
            //////////            myadpt29.Fill(ds29);
            //////////            SqlDataReader drr = mycmd29.ExecuteReader();
            //////////            if (drr.Read())
            //////////            {
            //////////                string kurye = drr["kullanici_ad"].ToString();
            //////////                e.Graphics.DrawString(Dil.MetinCevir("KURYE_ADI") + kurye, font, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
            //////////                y = y + 5;
            //////////            }
            //////////            //font = new Font("Times New Roman", 11);
            //////////            ////e.Graphics.DrawString("-----------------------------", font, siyah, Convert.ToInt32(dizayn64)+5, y);
            //////////            //y = y + Convert.ToInt32(dizayn68);
            //////////            //if (dizayn98 == "0")
            //////////            //{
            //////////            //    e.Graphics.DrawString(dizayn42, font, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
            //////////            //}
            //////////            //else
            //////////            //{
            //////////            //    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            //    e.Graphics.DrawString(dizayn42 + " ", fontBold, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
            //////////            //}
            //////////            //if (ptoplam != "")
            //////////            //    ptoplam = Convert.ToString(Convert.ToDecimal(ptoplam).ToString("#,##0.00"));
            //////////            //e.Graphics.DrawString(ptoplam, font, siyah, Convert.ToInt32(dizayn45), y, drawFormat);
            //////////            //if (pindirim != "0")
            //////////            //{
            //////////            //    y = y + Convert.ToInt32(dizayn68);
            //////////            //    if (dizayn99 == "0")
            //////////            //    {
            //////////            //        e.Graphics.DrawString(dizayn47, font, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
            //////////            //    }
            //////////            //    else
            //////////            //    {
            //////////            //        Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            //        e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
            //////////            //    }

            //////////            //    if (pindirim != "")
            //////////            //        pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
            //////////            //    e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn45), y, drawFormat);
            //////////            //}
            //////////            //if (podenmis != "0")
            //////////            //{
            //////////            //    y = y + Convert.ToInt32(dizayn68);
            //////////            //    if (dizayn100 == "0")
            //////////            //    {
            //////////            //        e.Graphics.DrawString(dizayn52, font, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
            //////////            //    }
            //////////            //    else
            //////////            //    {
            //////////            //        Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            //        e.Graphics.DrawString(dizayn52 + " ", fontBold, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
            //////////            //    }

            //////////            //    if (podenmis != "")
            //////////            //        podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
            //////////            //    e.Graphics.DrawString(podenmis, font, siyah, Convert.ToInt32(dizayn55), y, drawFormat);
            //////////            //}
            //////////            //string podenecek;
            //////////            //podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim)));
            //////////            //y = y + Convert.ToInt32(dizayn68);
            //////////            //if (dizayn101 == "0")
            //////////            //{
            //////////            //    e.Graphics.DrawString(dizayn57, font, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
            //////////            //}
            //////////            //else
            //////////            //{
            //////////            //    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            //    e.Graphics.DrawString(dizayn57 + " ", fontBold, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
            //////////            //}

            //////////            //if (podenecek != "")
            //////////            //    podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
            //////////            //e.Graphics.DrawString(podenecek, font, siyah, Convert.ToInt32(dizayn60), y, drawFormat);

            //////////            //e.Graphics.DrawString("Ödenecek Tutar($)", font, siyah, Convert.ToInt32(dizayn58), y + 5, drawFormat);
            //////////            //e.Graphics.DrawString("Ödenecek Tutar(€)", font, siyah, Convert.ToInt32(dizayn58), y + 10, drawFormat);
            //////////            //e.Graphics.DrawString(lblDolar.Text, font, siyah, Convert.ToInt32(dizayn60), y + 5, drawFormat);
            //////////            //e.Graphics.DrawString(lblEuro.Text, font, siyah, Convert.ToInt32(dizayn60), y + 10, drawFormat);
            //////////            //y = y + 10;
            //////////            //y = y + Convert.ToInt32(dizayn68);
            //////////            //if (dizayn96 == "0")
            //////////            //{
            //////////            //    e.Graphics.DrawString(dizayn39, font, siyah, Convert.ToInt32(dizayn40), y, drawFormat);
            //////////            //}
            //////////            //else
            //////////            //{
            //////////            //    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            //    e.Graphics.DrawString(dizayn39 + " ", fontBold, siyah, Convert.ToInt32(dizayn40), y, drawFormat);
            //////////            //}
            //////////            //y = y + Convert.ToInt32(dizayn68);
            //////////            //if (dizayn97 == "0")
            //////////            //{
            //////////            //    e.Graphics.DrawString(dizayn36, font, siyah, Convert.ToInt32(dizayn37), y, drawFormat);
            //////////            //}
            //////////            //else
            //////////            //{
            //////////            //    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            //    e.Graphics.DrawString(dizayn36 + " ", fontBold, siyah, Convert.ToInt32(dizayn37), y, drawFormat);
            //////////            //}
            //////////        #endregion

            //////////            MySqlConn.Close();
            //////////            MySqlConn.Open();
            //////////            SqlCommand mycmd27 = new SqlCommand("update sip_detay_tbl set sip_detay_alt_adisyon='1' " +
            //////////            "where sip_detay_adisyon_no=@1", MySqlConn);
            //////////            mycmd27.Parameters.Clear();
            //////////            mycmd27.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////            SqlDataAdapter myadpt27 = new SqlDataAdapter(mycmd27);
            //////////        }
            //////////    }
            //////////}
            #endregion
            {
                MySqlConn.Close();
                MySqlConn.Open();
                #region tasarımı çek
                MySqlCmd.CommandText = "select [tbl_adisyon_dizayn_id],[tbl_adisyon_dizayn_tip_id]," +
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
                   ",[tbl_adisyon_dizayn_85],[tbl_adisyon_dizayn_86],[tbl_adisyon_dizayn_87]" +
                   ",[tbl_adisyon_dizayn_90],[tbl_adisyon_dizayn_91],[tbl_adisyon_dizayn_92],[tbl_adisyon_dizayn_93]," +
                   "[tbl_adisyon_dizayn_94],[tbl_adisyon_dizayn_95],[tbl_adisyon_dizayn_96],[tbl_adisyon_dizayn_97]," +
                   "[tbl_adisyon_dizayn_98],[tbl_adisyon_dizayn_99],[tbl_adisyon_dizayn_100],[tbl_adisyon_dizayn_101]" +
                   ",[tbl_adisyon_dizayn_102],[tbl_adisyon_dizayn_103]" +
                   "FROM [tbl_adisyon_dizayn] where tbl_adisyon_varsayilan='1' and " +
                   "tbl_adisyon_dizayn_tip_id='5' and tbl_adisyon_dizayn_durum='1'";
                #endregion
                SqlDataReader mysqlrdrprint = MySqlCmd.ExecuteReader();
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
                    #endregion
                    StringFormat drawFormat = new StringFormat();
                    drawFormat.FormatFlags = StringFormatFlags.DisplayFormatControl;
                    #region adisyon bastırırlıyor
                    if (mysqlrdrprint["tbl_adisyon_dizayn_102"].ToString() == "")
                    {
                        dizayn102 = "1";
                    }
                    if (mysqlrdrprint["tbl_adisyon_dizayn_103"].ToString() == "")
                    {
                        dizayn103 = "1";
                    }
                    Font font = new Font("arial", Convert.ToInt32(dizayn102));//Times New Roman-Arial
                    Brush siyah;
                    siyah = Brushes.Black;
                    //MySqlConn.Close();
                    //MySqlConn.Open();
                    //SqlCommand mycmd3 = new SqlCommand("SELECT sum(odeme_tutar)as tutar FROM odeme_tbl where odeme_adisyon_no=@1 group by odeme_adisyon_no", MySqlConn);
                    //mycmd3.Parameters.Clear();
                    //mycmd3.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;

                    //SqlDataReader mydr3 = mycmd3.ExecuteReader();
                    //if (mydr3.Read())
                    //{

                    //    podenmis = mydr3["tutar"].ToString();

                    //}
                    //else
                    //{
                    //    podenmis = "0";
                    //}

                    MySqlConn.Close();
                    MySqlConn.Open();
                    SqlCommand mycmd33 = new SqlCommand("select sum(sip_temp_tutar) as toptoplam from sip_temp_tbl " +
                "where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'" +
                "group by sip_temp_adisyon_no", MySqlConn);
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


                            //ptoplam = dr33["toptoplam"].ToString();
                            //pindirim = dr33["sip_detay_indirim_tutar"].ToString();
                            //label1.Text = ptoplam;
                            //label1.Text = pindirim;
                        }
                    }
                    SqlCommand mycmd1 = new SqlCommand("select kullanici_ad,sip_detay_tutar,masa_ad,sip_detay_alt_adisyon," +
                "sip_detay_adisyon_no,sip_detay_indirim_tutar,sip_detay_kuver_adet,sip_detay_acilis_tarih " +
                "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
                "inner join masa_tbl on masa_id=sip_detay_masa_id inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no " +
                "where sip_detay_adisyon_no=@1 and sip_temp_durum='0'", MySqlConn);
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
                            adkul = adkul.Replace("İ", "I");
                            adkul = adkul.Replace("ı", "i");
                            adkul = adkul.Replace("Ğ", "G");
                            adkul = adkul.Replace("ğ", "g");
                            adkul = adkul.Replace("Ş", "S");
                            adkul = adkul.Replace("ş", "s");
                            adkul = adkul.Replace("Ç", "C");
                            adkul = adkul.Replace("ç", "c");

                            pkuver = dr1["sip_detay_kuver_adet"].ToString();
                            pgarson = adkul;
                            pmasa = dr1["masa_ad"].ToString();
                            // ptoplam = dr1["sip_detay_tutar"].ToString();
                            pindirim = dr1["sip_detay_indirim_tutar"].ToString();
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
                        e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, font, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, fontBold, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
                    }
                    e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), font, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn23) - 5);
                    if (dizayn91 == "0")
                    {
                        ////////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn69), Convert.ToInt32(dizayn70));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        ////////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, fontBold, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
                    }
                    ////////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
                    if (dizayn92 == "0")
                    {
                        ////////////////e.Graphics.DrawString(dizayn6 + " " + pmasa, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        ////////////////e.Graphics.DrawString(dizayn6 + " " + pmasa, fontBold, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
                    }
                    if (dizayn93 == "0")
                    {
                        ////////////////e.Graphics.DrawString(dizayn16 + " " + pkuver, font, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        ////////////////e.Graphics.DrawString(dizayn16 + " " + pkuver, fontBold, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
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
                        //e.Graphics.DrawString(dizayn31, font, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        //e.Graphics.DrawString(dizayn31 + " ", fontBold, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
                    }
                    e.Graphics.DrawString("-----------------------------------------------------------------", font, siyah, 1, Convert.ToInt32(dizayn23) + 2, drawFormat);
                    Font font2 = new Font("arial", Convert.ToInt32(dizayn103));
                    #region karısık olmadan bas
                    MySqlConn.Close();
                    MySqlConn.Open();
                    SqlCommand mycmd = new SqlCommand("select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
                        "sum(sip_temp_miktar)as toplam,sum(sip_temp_tutar)as tutartoplam,sip_temp_porsiyon_miktar as adet,sip_temp_porsiyon from sip_temp_tbl " +
                        "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id " +
                        " left join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id " +
                        " left join kategori on tbl_kategori_urun_kat_id=Kategori_id " +
                        " where stk_krt_yazdirilsin='1' and sip_temp_adisyon_no=@1 " +
                        "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' and sip_temp_durum='0' and sip_temp_durum='0' " +
                        "and (Kategori_Printer='" + atananyazici + "' or stk_krt_yazici='" + atananyazici + "') " +
                        " group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
                        "sip_temp_alt_id,sip_temp_miktar,sip_temp_porsiyon,sip_temp_porsiyon_miktar order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar", MySqlConn);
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

                            #region tüm ürünler bastırılıyo
                            string ad = dr["stk_krt_ad"].ToString().Replace("ü", "u");
                            ad = dr["stk_krt_ad"].ToString().Replace("Ü", "U");
                            ad = ad.Replace("ö", "o");
                            ad = ad.Replace("Ö", "O");
                            ad = ad.Replace("İ", "I");
                            ad = ad.Replace("ı", "i");
                            ad = ad.Replace("Ğ", "G");
                            ad = ad.Replace("ğ", "g");
                            ad = ad.Replace("Ş", "S");
                            ad = ad.Replace("ş", "s");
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
                             //   porsiyonmu = dr["sip_temp_porsiyon"].ToString();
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
                                if (tip == ".")
                                {
                                    e.Graphics.DrawString(dr["toplam"].ToString(), font2, siyah, Convert.ToInt32(dizayn64), y, drawFormat);
                                }
                                else
                                {
                                    string adet = dr["adet"].ToString();
                                    adet = Convert.ToString(Convert.ToDecimal(adet).ToString("#,##0.##"));
                                    string toplam = dr["tutartoplam"].ToString();
                                    toplam = Convert.ToString(Convert.ToDecimal(toplam).ToString("#,##0.00#"));
                                    string miktar = dr["sip_temp_miktar"].ToString();
                                    miktar = Convert.ToString(Convert.ToDecimal(miktar).ToString("#,##0.##"));
                                    e.Graphics.DrawString(miktar + "     " + adet + pors, font2, siyah, Convert.ToInt32(dizayn64), y);
                                    //e.Graphics.DrawString(toplam, font, siyah, Convert.ToInt32(dizayn66), y);
                                }
                                #region ekstra ozellik ekleye bakılıyor
                                MySqlConn.Close();
                                MySqlConn.Open();
                                SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                    "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", MySqlConn);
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
                                MySqlConn.Close();
                                MySqlConn.Open();
                                //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", MySqlConn);
                                SqlCommand mycmd2 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
                                    "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
                                    "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
                                    "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
                                    "and ekstra_mlzm_ekle_sip_temp_id=@2", MySqlConn);
                                mycmd2.Parameters.Clear();
                                mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                                mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                mycmd2.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
                                DataSet ds2 = new DataSet();
                                myadpt2.Fill(ds2);
                                DataRowCollection drc2 = ds2.Tables[0].Rows;
                                int sayi2 = drc2.Count;
                                if (sayi2 > 0)
                                {
                                    #region urun ozellik kayıt ediliyo
                                    foreach (DataRow dr2 in drc2)
                                    {

                                        ad = dr2["malzemeAd"].ToString().Replace("ü", "u");
                                        ad = dr2["malzemeAd"].ToString().Replace("Ü", "U");
                                        ad = ad.Replace("ö", "o");
                                        ad = ad.Replace("Ö", "O");
                                        ad = ad.Replace("İ", "I");
                                        ad = ad.Replace("ı", "i");
                                        ad = ad.Replace("Ğ", "G");
                                        ad = ad.Replace("ğ", "g");
                                        ad = ad.Replace("Ş", "S");
                                        ad = ad.Replace("ş", "s");
                                        ad = ad.Replace("Ç", "C");
                                        ad = ad.Replace("ç", "c");
                                        string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
                                        //string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
                                        if (ad.Length > 25)
                                            ad = ad.Substring(0, 25);
                                        else
                                            ad = ad;
                                        e.Graphics.DrawString(ad + " " + miktar, font2, siyah, Convert.ToInt32(dizayn62) + 5, y);
                                        y = y + Convert.ToInt32(dizayn68);


                                    }
                                    #endregion
                                }
                                #endregion
                                MySqlConn.Close();
                                MySqlConn.Open();
                                //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", MySqlConn);
                                SqlCommand mycmd25 = new SqlCommand("select stk_krt_ad,sip_temp_menu_miktar from sip_temp_menu_tbl,stk_krt_tbl " +
                                "where sip_temp_menu_sip_temp_id=@1 and sip_temp_menu_icerik_id=stk_krt_id and sip_temp_menu_adisyon_no=@3", MySqlConn);
                                mycmd25.Parameters.Clear();
                                ////////mycmd25.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                                mycmd25.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                mycmd25.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                SqlDataAdapter myadpt25 = new SqlDataAdapter(mycmd25);
                                DataSet ds25 = new DataSet();
                                myadpt25.Fill(ds25);
                                DataRowCollection drc25 = ds25.Tables[0].Rows;
                                int sayi25 = drc25.Count;
                                if (sayi25 > 0)
                                {
                                    #region urun ozellik kayıt ediliyo
                                    foreach (DataRow dr25 in drc25)
                                    {
                                        string admuad = "";
                                        admuad = dr25["stk_krt_ad"].ToString().Replace("ü", "u");
                                        admuad = dr25["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        admuad = admuad.Replace("ö", "o");
                                        admuad = admuad.Replace("Ö", "O");
                                        admuad = admuad.Replace("İ", "I");
                                        admuad = admuad.Replace("ı", "i");
                                        admuad = admuad.Replace("Ğ", "G");
                                        admuad = admuad.Replace("ğ", "g");
                                        admuad = admuad.Replace("Ş", "S");
                                        admuad = admuad.Replace("ş", "s");
                                        admuad = admuad.Replace("Ç", "C");
                                        admuad = admuad.Replace("ç", "c");
                                        string miktarmuad = Convert.ToString(Convert.ToDecimal(dr25["sip_temp_menu_miktar"]).ToString("#,##0.##"));
                                        if (admuad.Length > 25)
                                            admuad = admuad.Substring(0, 25);
                                        else
                                            admuad = admuad;
                                        e.Graphics.DrawString(admuad + " " + miktarmuad, font2, siyah, Convert.ToInt32(dizayn62) + 5, y);
                                        y = y + Convert.ToInt32(dizayn68);
                                    }
                                    #endregion
                                }
                                //#region ekstra ozellik ekleye bakılıyor
                                MySqlConn.Close();
                                MySqlConn.Open();
                                //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", MySqlConn);
                                SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2", MySqlConn);
                                mycmd23.Parameters.Clear();
                                //////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                //////mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                                mycmd23.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                SqlDataAdapter myadpt23 = new SqlDataAdapter(mycmd23);
                                DataSet ds23 = new DataSet();
                                myadpt23.Fill(ds23);
                                DataRowCollection drc23 = ds23.Tables[0].Rows;
                                int sayi23 = drc23.Count;
                                if (sayi23 > 0)
                                {
                                    foreach (DataRow dr23 in drc23)
                                    {
                                        string adacik = "";
                                        adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("ü", "u");
                                        adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("Ü", "U");
                                        adacik = adacik.Replace("ö", "o");
                                        adacik = adacik.Replace("Ö", "O");
                                        adacik = adacik.Replace("İ", "I");
                                        adacik = adacik.Replace("ı", "i");
                                        adacik = adacik.Replace("Ğ", "G");
                                        adacik = adacik.Replace("ğ", "g");
                                        adacik = adacik.Replace("Ş", "S");
                                        adacik = adacik.Replace("ş", "s");
                                        adacik = adacik.Replace("Ç", "C");
                                        adacik = adacik.Replace("ç", "c");
                                        //string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
                                        //string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
                                        if (adacik.Length > 25)
                                            adacik = ad.Substring(0, 25);
                                        else
                                            adacik = adacik;
                                        e.Graphics.DrawString(adacik, font2, siyah, Convert.ToInt32(dizayn62) + 7, y + 2);
                                    }
                                }
                                //#endregion
                                y = y + Convert.ToInt32(dizayn68);

                            #endregion

                            }
                        }
                    #endregion
                        #region karısık bas
                        MySqlConn.Close();
                        MySqlConn.Open();
                        //////////SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
                        //////////" where sip_temp_adisyon_no=@1 and sip_temp_durum='0' and sip_temp_stk_krt_id='1'and sip_temp_durum='0' group by sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar", MySqlConn);
                        //////////mycmd11.Parameters.Clear();
                        SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
                       " left join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id " +
                       " left join kategori on tbl_kategori_urun_kat_id=Kategori_id " +
                       " where sip_temp_adisyon_no=@1 and sip_temp_durum='0' and sip_temp_stk_krt_id='1' " +
                       "and (Kategori_Printer='" + atananyazici + "' or stk_krt_yazici='" + atananyazici + "') " +
                       "group by sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar", MySqlConn);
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
                                #region tüm ürünler bastırılıyo
                                string ad11;
                                ad11 = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
                                ad11 = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
                                ad11 = ad11.Replace("ö", "o");
                                ad11 = ad11.Replace("Ö", "O");
                                ad11 = ad11.Replace("İ", "I");
                                ad11 = ad11.Replace("ı", "i");
                                ad11 = ad11.Replace("Ğ", "G");
                                ad11 = ad11.Replace("ğ", "g");
                                ad11 = ad11.Replace("Ş", "S");
                                ad11 = ad11.Replace("ş", "s");
                                ad11 = ad11.Replace("Ç", "C");
                                ad11 = ad11.Replace("ç", "c");
                                if (ad11.Length > 15)
                                    ad11 = ad11.Substring(0, 15);
                                else
                                    ad11 = ad11;

                                e.Graphics.DrawString(ad11, font2, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
                                // buradan iti baren adisyonda krışığın alt kısmı basılıyor
                                MySqlConn.Close();
                                MySqlConn.Open();
                                MySqlCmd.CommandText = "select stk_krt_id,stk_krt_ad from stk_krt_tbl inner join sip_temp_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_alt_id=@1 and sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "'";
                                MySqlCmd.Parameters.Clear();
                                MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["stk_krt_id"].ToString();
                                SqlDataAdapter myadptkar = new SqlDataAdapter(MySqlCmd);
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
                                        adkar = adkar.Replace("İ", "I");
                                        adkar = adkar.Replace("ı", "i");
                                        adkar = adkar.Replace("Ğ", "G");
                                        adkar = adkar.Replace("ğ", "g");
                                        adkar = adkar.Replace("Ş", "S");
                                        adkar = adkar.Replace("ş", "s");
                                        adkar = adkar.Replace("Ç", "C");
                                        adkar = adkar.Replace("ç", "c");
                                        if (adkar.Length > 25)
                                            adkar = adkar.Substring(0, 25);
                                        else
                                            adkar = adkar;

                                        e.Graphics.DrawString(adkar, font2, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
                                        e.Graphics.DrawString(string.Format(" {0}    {1,5:#,##0.##;-#,##0.##}", "", Convert.ToDecimal(drkar["sip_temp_tutar"].ToString()).ToString("#,##0.00")), font2, siyah, Convert.ToInt32(dizayn66), y, drawFormat);
                                        y = y + Convert.ToInt32(dizayn68);
                                        #region ekstra ozellik ekleye bakılıyor
                                        MySqlConn.Close();
                                        MySqlConn.Open();
                                        SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                            "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", MySqlConn);
                                        mycmd7.Parameters.Clear();
                                        mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                        mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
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

                                        MySqlConn.Close();
                                        MySqlConn.Open();
                                        SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", MySqlConn);
                                        mycmd2.Parameters.Clear();
                                        mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

                                        SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
                                        DataSet ds2 = new DataSet();
                                        myadpt2.Fill(ds2);
                                        DataRowCollection drc2 = ds2.Tables[0].Rows;
                                        int sayi2 = drc2.Count;
                                        if (sayi2 > 0)
                                        {
                                            #region urun ozellik kayıt ediliyo
                                            foreach (DataRow dr2 in drc2)
                                            {
                                                string ad = "";
                                                ad = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
                                                ad = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
                                                ad = ad.Replace("ö", "o");
                                                ad = ad.Replace("Ö", "O");
                                                ad = ad.Replace("İ", "I");
                                                ad = ad.Replace("ı", "i");
                                                ad = ad.Replace("Ğ", "G");
                                                ad = ad.Replace("ğ", "g");
                                                ad = ad.Replace("Ş", "S");
                                                ad = ad.Replace("ş", "s");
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
                                    }
                                }




                                MySqlConn.Close();
                                MySqlConn.Open();
                                SqlCommand mycmd12 = new SqlCommand("select * from sip_temp_alt_tbl inner join stk_krt_tbl on sip_temp_alt_stk_krt_id=stk_krt_id  where sip_temp_alt_ust_id=@1", MySqlConn);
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
                                    #region urun ozellik kayıt ediliyo
                                    foreach (DataRow dr12 in drc12)
                                    {

                                        ad11 = dr12["stk_krt_ad"].ToString().Replace("ü", "u");
                                        ad11 = dr12["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        ad11 = ad11.Replace("ö", "o");
                                        ad11 = ad11.Replace("Ö", "O");
                                        ad11 = ad11.Replace("İ", "I");
                                        ad11 = ad11.Replace("ı", "i");
                                        ad11 = ad11.Replace("Ğ", "G");
                                        ad11 = ad11.Replace("ğ", "g");
                                        ad11 = ad11.Replace("Ş", "S");
                                        ad11 = ad11.Replace("ş", "s");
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
                                        e.Graphics.DrawString(karmiktar + "X1", font2, siyah, Convert.ToInt32(dizayn64), y + 5);
                                        //e.Graphics.DrawString(kartutar, font2, siyah, Convert.ToInt32(dizayn66), y + 5);
                                        #region ekstra ozellik ekleye bakılıyor
                                        MySqlConn.Close();
                                        MySqlConn.Open();
                                        SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_sip_temp_id=@3 and ekstra_ekle_adisyon_no=@2", MySqlConn);
                                        mycmd7.Parameters.Clear();
                                        mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
                                        mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                                        mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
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
                                                e.Graphics.DrawString(ozelad1, font2, siyah, 20, y);
                                                y = y + 5;

                                            }
                                        }
                                        MySqlConn.Close();
                                        MySqlConn.Open();
                                        //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", MySqlConn);
                                        SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2", MySqlConn);
                                        mycmd23.Parameters.Clear();
                                        //////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        //////mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                                        mycmd23.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                        SqlDataAdapter myadpt23 = new SqlDataAdapter(mycmd23);
                                        DataSet ds23 = new DataSet();
                                        myadpt23.Fill(ds23);
                                        DataRowCollection drc23 = ds23.Tables[0].Rows;
                                        int sayi23 = drc23.Count;
                                        if (sayi23 > 0)
                                        {
                                            foreach (DataRow dr23 in drc23)
                                            {
                                                string adacik = "";
                                                adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("ü", "u");
                                                adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("Ü", "U");
                                                adacik = adacik.Replace("ö", "o");
                                                adacik = adacik.Replace("Ö", "O");
                                                adacik = adacik.Replace("İ", "I");
                                                adacik = adacik.Replace("ı", "i");
                                                adacik = adacik.Replace("Ğ", "G");
                                                adacik = adacik.Replace("ğ", "g");
                                                adacik = adacik.Replace("Ş", "S");
                                                adacik = adacik.Replace("ş", "s");
                                                adacik = adacik.Replace("Ç", "C");
                                                adacik = adacik.Replace("ç", "c");
                                                //string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
                                                //string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
                                                if (adacik.Length > 25)
                                                    adacik = ad.Substring(0, 25);
                                                else
                                                    adacik = adacik;
                                                e.Graphics.DrawString(adacik, font2, siyah, Convert.ToInt32(dizayn62) + 7, y + 2);
                                            }
                                        }
                                        MySqlConn.Close();
                                        MySqlConn.Open();
                                        //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", MySqlConn);
                                        SqlCommand mycmd2 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
                                            "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
                                            "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
                                            "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
                                            "and ekstra_mlzm_ekle_sip_temp_id=@2", MySqlConn);
                                        mycmd2.Parameters.Clear();
                                        mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                                        mycmd2.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                        SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
                                        DataSet ds2 = new DataSet();
                                        myadpt2.Fill(ds2);
                                        DataRowCollection drc2 = ds2.Tables[0].Rows;
                                        int sayi2 = drc2.Count;
                                        if (sayi2 > 0)
                                        {
                                            #region urun ozellik kayıt ediliyo
                                            foreach (DataRow dr2 in drc2)
                                            {
                                                string ad = "";
                                                ad = dr2["malzemeAd"].ToString().Replace("ü", "u");
                                                ad = dr2["malzemeAd"].ToString().Replace("Ü", "U");
                                                ad = ad.Replace("ö", "o");
                                                ad = ad.Replace("Ö", "O");
                                                ad = ad.Replace("İ", "I");
                                                ad = ad.Replace("ı", "i");
                                                ad = ad.Replace("Ğ", "G");
                                                ad = ad.Replace("ğ", "g");
                                                ad = ad.Replace("Ş", "S");
                                                ad = ad.Replace("ş", "s");
                                                ad = ad.Replace("Ç", "C");
                                                ad = ad.Replace("ç", "c");
                                                string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
                                                string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
                                                if (ad.Length > 25)
                                                    ad = ad.Substring(0, 25);
                                                else
                                                    ad = ad;
                                                e.Graphics.DrawString(ad + " " + miktar, font2, siyah, Convert.ToInt32(dizayn62) + 5, y);
                                                y = y + Convert.ToInt32(dizayn68);


                                            }
                                        }
                                            #endregion
                                        y = y + Convert.ToInt32(dizayn68);

                                        MySqlConn.Close();
                                        MySqlConn.Open();
                                        SqlCommand mycmd22 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", MySqlConn);
                                        mycmd22.Parameters.Clear();
                                        mycmd22.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

                                        SqlDataAdapter myadpt22 = new SqlDataAdapter(mycmd22);
                                        DataSet ds22 = new DataSet();
                                        myadpt2.Fill(ds22);
                                        DataRowCollection drc22 = ds22.Tables[0].Rows;
                                        int sayi22 = drc22.Count;
                                        if (sayi22 > 0)
                                        {
                                            #region urun ozellik kayıt ediliyo
                                            foreach (DataRow dr22 in drc22)
                                            {
                                                string ad = "";
                                                ad = dr22["stk_krt_ad"].ToString().Replace("ü", "u");
                                                ad = dr22["stk_krt_ad"].ToString().Replace("Ü", "U");
                                                ad = ad.Replace("ö", "o");
                                                ad = ad.Replace("Ö", "O");
                                                ad = ad.Replace("İ", "I");
                                                ad = ad.Replace("ı", "i");
                                                ad = ad.Replace("Ğ", "G");
                                                ad = ad.Replace("ğ", "g");
                                                ad = ad.Replace("Ş", "S");
                                                ad = ad.Replace("ş", "s");
                                                ad = ad.Replace("Ç", "C");
                                                ad = ad.Replace("ç", "c");
                                                if (ad.Length > 25)
                                                    ad = ad.Substring(0, 25);
                                                else
                                                    ad = ad;
                                                e.Graphics.DrawString(ad, font2, siyah, Convert.ToInt32(dizayn62) + 5, y);
                                                y = y + Convert.ToInt32(dizayn68);


                                            }
                                            #endregion
                                        }

                                        #endregion
                                        #region ozellik ekleye bakılıyor
                                        MySqlConn.Close();
                                        MySqlConn.Open();
                                        SqlCommand mycmd13 = new SqlCommand("select * from tbl_ozellik_ekle inner join stk_krt_tbl on stk_krt_id=tbl_ozellik_ekle_urun_id where tbl_ozellik_ekle_urun_sira_no=@1", MySqlConn);
                                        mycmd13.Parameters.Clear();
                                        mycmd13.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        SqlDataAdapter myadpt13 = new SqlDataAdapter(mycmd13);
                                        DataSet ds13 = new DataSet();
                                        myadpt13.Fill(ds13);
                                        DataRowCollection drc13 = ds13.Tables[0].Rows;
                                        int sayi13 = drc13.Count;
                                        if (sayi13 > 0)
                                        {

                                            foreach (DataRow dr13 in drc13)
                                            {
                                                string ozelad;
                                                if (dr13["stk_krt_ad"].ToString().Length > 20)
                                                    ozelad = dr13["stk_krt_ad"].ToString().Substring(0, 20);
                                                else
                                                    ozelad = dr13["stk_krt_ad"].ToString();
                                                e.Graphics.DrawString(ozelad, font2, siyah, 10, y);
                                                e.Graphics.DrawString("1", font2, siyah, 50, y);
                                                e.Graphics.DrawString(dr13["tbl_ozellik_ekle_durum"].ToString(), font2, siyah, 55, y);
                                                y = y + 5;

                                            }
                                        }

                                        #endregion
                                        y = y + Convert.ToInt32(dizayn68);

                                    }
                                    #endregion
                                }

                                #endregion

                            }
                        }
                        #endregion
                        e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                        y = y + 10;
                        MySqlConn.Close();
                        MySqlConn.Open();
                        SqlCommand mycmd29 = new SqlCommand("select kullanici_ad from sip_detay_tbl inner join kullanici on sip_detay_kurye_id=kullanici_id  " +
                        "where kullanici_tur='3' and sip_detay_adisyon_no=@1", MySqlConn);
                        mycmd29.Parameters.Clear();
                        mycmd29.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataAdapter myadpt29 = new SqlDataAdapter(mycmd29);
                        DataSet ds29 = new DataSet();
                        myadpt29.Fill(ds29);
                        SqlDataReader drr = mycmd29.ExecuteReader();
                        if (drr.Read())
                        {
                            string kurye = drr["kullanici_ad"].ToString();
                            e.Graphics.DrawString(Dil.MetinCevir("KURYE_ADI") + kurye, font2, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
                            y = y + 5;
                        }
                        //font2 = new font2("Times New Roman", 11);
                        ////e.Graphics.DrawString("-----------------------------", font2, siyah, Convert.ToInt32(dizayn64)+5, y);
                        //y = y + Convert.ToInt32(dizayn68);
                        //if (dizayn98 == "0")
                        //{
                        //    e.Graphics.DrawString(dizayn42, font2, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
                        //}
                        //else
                        //{
                        //    font2 font2Bold = new font2("arial", 9, font2Style.Bold);
                        //    e.Graphics.DrawString(dizayn42 + " ", font2Bold, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
                        //}
                        //if (ptoplam != "")
                        //    ptoplam = Convert.ToString(Convert.ToDecimal(ptoplam).ToString("#,##0.00"));
                        //e.Graphics.DrawString(ptoplam, font2, siyah, Convert.ToInt32(dizayn45), y, drawFormat);
                        //if (pindirim != "0")
                        //{
                        //    y = y + Convert.ToInt32(dizayn68);
                        //    if (dizayn99 == "0")
                        //    {
                        //        e.Graphics.DrawString(dizayn47, font2, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
                        //    }
                        //    else
                        //    {
                        //        font2 font2Bold = new font2("arial", 9, font2Style.Bold);
                        //        e.Graphics.DrawString(dizayn47 + " ", font2Bold, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
                        //    }

                        //    if (pindirim != "")
                        //        pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
                        //    e.Graphics.DrawString(pindirim, font2, Brushes.Black, Convert.ToInt32(dizayn45), y, drawFormat);
                        //}
                        //if (podenmis != "0")
                        //{
                        //    y = y + Convert.ToInt32(dizayn68);
                        //    if (dizayn100 == "0")
                        //    {
                        //        e.Graphics.DrawString(dizayn52, font2, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
                        //    }
                        //    else
                        //    {
                        //        font2 font2Bold = new font2("arial", 9, font2Style.Bold);
                        //        e.Graphics.DrawString(dizayn52 + " ", font2Bold, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
                        //    }

                        //    if (podenmis != "")
                        //        podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
                        //    e.Graphics.DrawString(podenmis, font2, siyah, Convert.ToInt32(dizayn55), y, drawFormat);
                        //}
                        //string podenecek;
                        //podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim)));
                        //y = y + Convert.ToInt32(dizayn68);
                        //if (dizayn101 == "0")
                        //{
                        //    e.Graphics.DrawString(dizayn57, font2, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
                        //}
                        //else
                        //{
                        //    font2 font2Bold = new font2("arial", 9, font2Style.Bold);
                        //    e.Graphics.DrawString(dizayn57 + " ", font2Bold, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
                        //}

                        //if (podenecek != "")
                        //    podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
                        //e.Graphics.DrawString(podenecek, font2, siyah, Convert.ToInt32(dizayn60), y, drawFormat);

                        //e.Graphics.DrawString("Ödenecek Tutar($)", font2, siyah, Convert.ToInt32(dizayn58), y + 5, drawFormat);
                        //e.Graphics.DrawString("Ödenecek Tutar(€)", font, siyah, Convert.ToInt32(dizayn58), y + 10, drawFormat);
                        //e.Graphics.DrawString(lblDolar.Text, font, siyah, Convert.ToInt32(dizayn60), y + 5, drawFormat);
                        //e.Graphics.DrawString(lblEuro.Text, font, siyah, Convert.ToInt32(dizayn60), y + 10, drawFormat);
                        //y = y + 10;
                        //y = y + Convert.ToInt32(dizayn68);
                        //if (dizayn96 == "0")
                        //{
                        //    e.Graphics.DrawString(dizayn39, font, siyah, Convert.ToInt32(dizayn40), y, drawFormat);
                        //}
                        //else
                        //{
                        //    Font fontBold = new Font("arial", 9, FontStyle.Bold);
                        //    e.Graphics.DrawString(dizayn39 + " ", fontBold, siyah, Convert.ToInt32(dizayn40), y, drawFormat);
                        //}
                        //y = y + Convert.ToInt32(dizayn68);
                        //if (dizayn97 == "0")
                        //{
                        //    e.Graphics.DrawString(dizayn36, font, siyah, Convert.ToInt32(dizayn37), y, drawFormat);
                        //}
                        //else
                        //{
                        //    Font fontBold = new Font("arial", 9, FontStyle.Bold);
                        //    e.Graphics.DrawString(dizayn36 + " ", fontBold, siyah, Convert.ToInt32(dizayn37), y, drawFormat);
                        //}
                    #endregion

                        MySqlConn.Close();
                        MySqlConn.Open();
                        SqlCommand mycmd27 = new SqlCommand("update sip_detay_tbl set sip_detay_alt_adisyon='1' " +
                        "where sip_detay_adisyon_no=@1", MySqlConn);
                        mycmd27.Parameters.Clear();
                        //this.TopMost = false;
                        mycmd27.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataAdapter myadpt27 = new SqlDataAdapter(mycmd27);
                    }
                }
            }

            #endregion

        }

        private void printDocument2_PrintPage(object sender, PrintPageEventArgs e)
        {

            Graphics g = e.Graphics;
            Brush siyah;
            Font font = new Font("Printer 13cpi", 9);
            siyah = Brushes.Black;


         string d = "kursat denen ahmak adam ne yapıyorsun burada diyorlar ama demesinler Text Text Text Text Text Text Text Text Text Text kursat denen ahmak adam ne yapıyorsun burada diyorlar ama demesinler Te ";

         //   string d = "kursat denen ahmak adam ne yapıyorsun burada ";
 //            g.DrawString((" " +d, new Font("Arial", 16, FontStyle.Regular), Brushes.Black, new Point(72, 144), new RectangleF(0f,0f,50f,50f));

           


            g.FillRectangle(Brushes.White, ClientRectangle);


            // Draw multiline text
            Font trFont = new Font("Times New Roman", 12);
            //Rectangle rect = new Rectangle(50, 100, 500, trFont.Height * 3);
            //g.DrawRectangle(Pens.White, rect);
            //String longString = "Text Text Text Text Text Text Text Text Text Text  ";
            //longString += "Text Text Text Text Text Text Text Text Text Text  ";
            //longString += "Text Text Text Text Text Text Text Text Text Text  ";
            //longString += "Text Text Text Text Text Text Text Text Text .";
            //g.DrawString(d, trFont, Brushes.Black, rect);
            //int deger = rect.Bottom;
            
            //g.DrawString("sonraki yazı", font, siyah, 65,  deger);





            SizeF layoutSize1 = new SizeF(Convert.ToSingle(500), 0F);

            SizeF stringSize1 = new SizeF();

            int satir = 0;

          

                stringSize1 = g.MeasureString(d.Trim(), trFont, layoutSize1);

                satir = Convert.ToInt32(stringSize1.Height) + 20;

                System.Drawing.Brush br2 = new SolidBrush(Color.PapayaWhip);

                g.FillRectangle(br2, 21, 115, 170, satir);

                g.DrawString(d.Trim(), trFont, new SolidBrush(Color.Black), new RectangleF(new PointF(21, 115), layoutSize1));


                g.DrawString("sonraki yazı", font, siyah, 65, satir);





        }

        private void lsteski_DoubleClick(object sender, EventArgs e)
        {

            txtgosad.Text = "";
            txtgosadres.Text = "";
            txtgostel.Text = "";
            txtgosnot.Text = "";
            txtgostar.Text = "";
            pnlgos.Visible = true;
            MySqlConn.Close();
            MySqlConn.Open();
            MySqlCmd.CommandText = "select * from yem_sep_ust where yem_sep_order_id=@1";
            MySqlCmd.Parameters.Clear();
            MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = lsteski.Items[lsteski.SelectedItems[0].Index].SubItems[0].Text;
            MySqlRdr = MySqlCmd.ExecuteReader();
            if (MySqlRdr.Read())
            {

                lsteskidetay.Items.Clear();
                txtgosad.Text = MySqlRdr["yem_sep_kisi_adi"].ToString();
                txtgosadres.Text = MySqlRdr["yem_sep_kisi_adres"].ToString();
                txtgostel.Text = MySqlRdr["yem_sep_kisi_tel"].ToString();
                txtgosnot.Text = MySqlRdr["yem_sep_not"].ToString();
                txtgostar.Text = MySqlRdr["yem_sep_tarih"].ToString();
                txtodemesekli.Text = MySqlRdr["yem_sep_odeme_tip"].ToString();
                MySqlConn.Close();
                MySqlConn.Open();
                MySqlCmd.CommandText = "select * from yem_sep_alt where yem_alt_ust_id=@1";
                MySqlCmd.Parameters.Clear();
                MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = lsteski.Items[lsteski.SelectedItems[0].Index].SubItems[0].Text;
                SqlDataAdapter myadpt = new SqlDataAdapter(MySqlCmd);
                DataSet ds = new DataSet();
                myadpt.Fill(ds);
                DataRowCollection drc = ds.Tables[0].Rows;

                int sayi = drc.Count;
                int i = 0;
                if (sayi > 0)
                {
                    foreach (DataRow dr in drc)
                    {

                        ListViewItem lvi = new ListViewItem(new string[]{

																		dr["yem_alt_id"].ToString(),
                                                                        dr["yem_alt_urun_adi"].ToString(),
                                                                         dr["yem_alt_urun_adet"].ToString(),
                                                                          dr["yem_alt_ozellik"].ToString(),
                                                                       


					}, -1);
                        lsteskidetay.Items.Add(lvi);


                    }
                }

            }
            else
            {
                MessageBox.Show("Bilgiye ulaşılamadı.", "Dikkat");
                pnlgos.Visible = false;
            }
          
        }

        private void lsteski_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btngizlee_Click(object sender, EventArgs e)
        {
            pnlgos.Visible = false;
        }

        private void lstoz_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            
            if (txtiptal.Text.Length > 0)
            {

                DataSet ds = new DataSet();
                com.yemeksepeti.messaging.Integration iws = new com.yemeksepeti.messaging.Integration();
                iws.AuthHeaderValue = new com.yemeksepeti.messaging.AuthHeader();
                iws.AuthHeaderValue.UserName = frmAnaForm.yemeksepeti_kuladi;
                iws.AuthHeaderValue.Password = frmAnaForm.yemeksepeti_sifre;

                string mess = iws.UpdateOrder(Convert.ToDecimal(lsteski.Items[lsteski.SelectedItems[0].Index].SubItems[0].Text),com.yemeksepeti.messaging.OrderStates.Cancelled , txtiptal.Text);


                MessageBox.Show(mess, "Gelen mesaj");
                MySqlConn.Close();
                MySqlConn.Open();
                MySqlCmd.CommandText = "delete from yem_sep_ust where yem_sep_order_id=@1";
                MySqlCmd.Parameters.Clear();
                MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = lsteski.Items[lsteski.SelectedItems[0].Index].SubItems[0].Text;
                MySqlCmd.ExecuteNonQuery();

                MySqlConn.Close();
                MySqlConn.Open();
                MySqlCmd.CommandText = "delete from yem_sep_alt where yem_alt_ust_id=@1";
                MySqlCmd.Parameters.Clear();
                MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = lsteski.Items[lsteski.SelectedItems[0].Index].SubItems[0].Text;
                MySqlCmd.ExecuteNonQuery();

                eskiliste();


              //  yemeksiparis();
                pnlgos.Visible = false;
            }
            else
            {
                MessageBox.Show("İptal nedeni giriniz.", "İptal nedeni");
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string deger="";
            if (frmAnaForm.sirket_yemek_sepeti_var == "1")

            {

                deger="0";
            }
            else
            {
               deger="1";
            }
                MySqlConn.Close();
                MySqlConn.Open();
                MySqlCmd.CommandText = "UPDATE sirket SET sirket_yemek_sepeti_var=@1 ";
                MySqlCmd.Parameters.Clear();
                MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = deger;
                MySqlCmd.ExecuteNonQuery();
                MessageBox.Show("Yemek sepeti şiparişleri sistemden durdurulmuştur.Portakal üzerinden de durdurma yapınız.Programı kapatıp tekrar açınız");

                // tmryemeksepetikontrol.Enabled = true;
             
        }

        private void button7_Click(object sender, EventArgs e)
        {
            try
            {
                frmAnaForm.adisyonNo = listPaketListe.SelectedItems[0].SubItems[0].Text;
            }
            catch
            {

            }
          
                AdisyonKapatilmisMi();
                if (AdisyonAcik == "HAYIR")
                {
                    MessageBox.Show(Dil.MetinCevir("ADISYON_BASILMAMIS_LUTFEN_ADISYON_BASINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                frmHesapKapat.islemTip = "2";
                frmHesapKapat.musteriId = listPaketListe.SelectedItems[0].SubItems[8].Text;
                frmHesapKapat.musteriAd = listPaketListe.SelectedItems[0].SubItems[1].Text;
                frmHesapKapat frm = new frmHesapKapat();
                frm.ShowDialog();
                if (frmHesapKapat.hesapKapatildi == true)
                {
                    PaketSiparisDoldur();
             
                    frmHesapKapat.hesapKapatildi = false;
                    frmHesapKapat.musteriId = "0";
                }
     
        }
        private void AdisyonKapatilmisMi()
        {
            if (frmAnaForm.adisyonNo != "0")
            {
                MySqlConn.Close();
                MySqlConn.Open();
                MySqlCmd.CommandText = "select sip_detay_id from sip_detay_tbl " +
                    "where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "' " +
                    "and sip_detay_alt_adisyon='0'";      //ALT_ADİSYON 0 İSE ADİSYON BASILMAMIŞ, 1 İSE ADİSYON BASILMIŞ DEMEKTİR.     
                SqlDataReader myDr = MySqlCmd.ExecuteReader();
                if (myDr.Read())
                {
                    AdisyonAcik = "HAYIR";
                }
                else
                    AdisyonAcik = "EVET";
                MySqlConn.Close();
            }

        }
        private void listPaketListe_Click(object sender, EventArgs e)
        {
            frmAnaForm.adisyonNo = listPaketListe.SelectedItems[0].SubItems[0].Text;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            yemeksiparis();
        }

        private void btntekrar_Click(object sender, EventArgs e)
        {
            siparis_yazdir();
        }

    }
}

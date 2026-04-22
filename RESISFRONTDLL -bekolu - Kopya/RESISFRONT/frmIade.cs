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
    public partial class frmIade : Form
    {
        /// <summary>Ürün listesi genişliği — Designer ile aynı kalmalı.</summary>
        private const int IadeListeGenislik = 560;
        private const int IadeListeTamYukseklik = 351;
        private const int IadeListeKarisikUstYukseklik = 206;

        public frmIade()
        {
            InitializeComponent();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public static string kullaniciId = "0";
        bool ustSecildi = false;
        bool altSecildi = false;
        private string garsonAd = "";
        private string masaAd = "";
        private string kuverAdet = "";
        private string printerAd,kategori,printeradi,suankiprinter,atananyazici = "";
        private string onbasimkontrol="0";
        private string urunkontrol, suankisatir, devamkontrol = "";
        private static decimal indirimtutarivar = 0;
        private ImageList _iadeSatirYukseklikListesi;

        /// <summary>Masa sipariş ekranındaki gibi dokunmatik satır yüksekliği (SmallImageList).</summary>
        private void IadeListSatirYuksekligiAyarla()
        {
            if (listMasaUrun == null || listMasaUrun.ClientSize.Height < 40)
                return;
            int h = Math.Max(44, Math.Min(68, listMasaUrun.ClientSize.Height / 9 + 34));
            if (_iadeSatirYukseklikListesi == null || _iadeSatirYukseklikListesi.ImageSize.Height != h)
            {
                listMasaUrun.SmallImageList = null;
                if (listTabak != null)
                    listTabak.SmallImageList = null;
                if (_iadeSatirYukseklikListesi != null)
                    _iadeSatirYukseklikListesi.Dispose();
                _iadeSatirYukseklikListesi = new ImageList { ImageSize = new Size(1, h), ColorDepth = ColorDepth.Depth32Bit };
                _iadeSatirYukseklikListesi.Images.Add(new Bitmap(1, h));
            }
            listMasaUrun.SmallImageList = _iadeSatirYukseklikListesi;
            foreach (ListViewItem it in listMasaUrun.Items)
                it.ImageIndex = 0;
            if (listTabak != null)
            {
                listTabak.SmallImageList = _iadeSatirYukseklikListesi;
                foreach (ListViewItem it in listTabak.Items)
                    it.ImageIndex = 0;
            }
        }

        private void frmIade_Load(object sender, EventArgs e)
        {
            Kutuphane.TumKontrolleriCevir(Controls);
            frmAnaForm.CallerIdEkranKucult();

            Color iadeOnay = Color.FromArgb(0xE8, 0xA8, 0xA8);
            PastelTouchKlavye.ButonPastel(btnIade, btnIade.Text, iadeOnay, 14f);
            PastelTouchKlavye.ButonPastel(btnCikis, btnCikis.Text, PastelTouchKlavye.CikisPastel, 14f);

            this.WindowState = FormWindowState.Normal;
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCon.ConnectionString = baglanti.adres2();
            lblMasaAd.Text = frmAnaForm.aktifMasaAd;
            lblAdisyonNo.Text = frmAnaForm.adisyonNo;
            lblKullaniciAd.Text = baglanti.SqlSonucu("select kullanici_ad from kullanici where kullanici_id='"+kullaniciId+"'");

            MasaUrunDoldur();
            if (frmAnaForm.acilisKontrol == true)
            {
                kullaniciId = frmAnaForm.kullaniciId;
            }
        }

        private void MasaUrunDoldur()
        {
            #region SEÇİLİ MASAYA AİT ÜRÜNLERİ GETİR 
            listMasaUrun.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCmd.CommandText = "select sip_temp_id as ID,stk_krt_ad as AD,sip_temp_miktar as MIKTAR," +
                "sip_temp_tutar as TUTAR,sip_temp_tip as TIP,sip_temp_durum as DURUM," +
                "stk_krt_id as STK_ID,sip_temp_kat_id as KAT_ID,stk_krt_yazdirilsin as YAZDIR,sip_temp_porsiyon_miktar as PORSIYON from sip_temp_tbl " +
                "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id " +
                "where sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "' " +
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
                                                                        dr["YAZDIR"].ToString(),
                                                                        Convert.ToString(Convert.ToDouble(dr["PORSIYON"].ToString()).ToString("#,##0.##"))
						
					}, -1);
                listMasaUrun.Items.Add(lvi);
                //int renk = listMasaUrun.Items.Count - 1;
                //if (dr["DURUM"].ToString() == "1")
                //{
                //    listMasaUrun.Items[renk].BackColor = System.Drawing.Color.Turquoise;

                //}
                //else
                //    listMasaUrun.Items[renk].BackColor = System.Drawing.Color.White;

            }
            sqlCon.Close();
            listMasaUrun.Size = new Size(IadeListeGenislik, IadeListeTamYukseklik);
            if (listTabak != null)
            {
                listTabak.Items.Clear();
                listTabak.Visible = false;
            }
            IadeListSatirYuksekligiAyarla();
            #endregion
        }

        private void TabakDoldur(string secilen_id)
        {
            #region KARIŞIK ÜRÜNE AİT OLAN TABAK OLUŞTURULUYOR.
            if (listMasaUrun.SelectedItems.Count > 0)
            {
                listTabak.Items.Clear();
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "select sip_temp_alt_id as ID,sip_temp_alt_stk_krt_ad as AD," +
                    "sip_temp_alt_miktar as MIKTAR,sip_temp_alt_tutar as TUTAR,sip_temp_alt_stk_krt_id as STK_ID " +
                    "from sip_temp_alt_tbl where sip_temp_alt_ust_id='" + secilen_id + "'";
                SqlDataReader dr = sqlCmd.ExecuteReader();
                while (dr.Read())
                {
                    ListViewItem lvi = new ListViewItem(new string[]{

																			dr["ID"].ToString(),
																			dr["AD"].ToString(),
																			Convert.ToDouble(dr["MIKTAR"]).ToString("#,##0.##"),
                                                                            Convert.ToDouble(dr["TUTAR"]).ToString("#,##0.00"),
                                                                            dr["STK_ID"].ToString()
						}, -1);
                    listTabak.Items.Add(lvi);
                }
                sqlCon.Close();
            }
            #endregion
        }

        private void listMasaUrun_Click(object sender, EventArgs e)
        {
            if (listMasaUrun.SelectedItems.Count > 0)
            {
                string secilen_id = listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].SubItems[0].Text;
                string secilen_stk_id = listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].SubItems[6].Text;
                TabakDoldur(secilen_id);
                if (secilen_stk_id == "1")
                {
                    listMasaUrun.Size = new Size(IadeListeGenislik, IadeListeKarisikUstYukseklik);
                    if (listTabak != null)
                    {
                        listTabak.Visible = true;
                        listTabak.BringToFront();
                    }
                }
                else
                {
                    listMasaUrun.Size = new Size(IadeListeGenislik, IadeListeTamYukseklik);
                    if (listTabak != null)
                    {
                        listTabak.Items.Clear();
                        listTabak.Visible = false;
                    }
                    listMasaUrun.BringToFront();
                }
                IadeListSatirYuksekligiAyarla();
            }
        }

        private void listMasaUrun_DoubleClick(object sender, EventArgs e)
        {
            #region KARIŞIK İÇERİĞİNİN BULUNDUĞU LİSTENİN BACK COLOR ÖZELLİĞİNİ WHITE YAP (alt ve üst aynı anda iade yapılamaz)
            for (int s = 0; s < listTabak.Items.Count; s++)
            {
                listTabak.Items[s].BackColor = System.Drawing.Color.White;

            }
            altSecildi = false;
            #endregion
            #region ÜRÜN LİSTESİNDEN SEÇİLEN ÜRÜNÜN BACK COLOR ÖZELLİĞİ RED İSE WHITE, WHITE İSE RED YAP (SEÇİLİ İSE SEÇME, SEÇİLİ DEĞİLSE SEÇ)
            if (listMasaUrun.SelectedItems[0].BackColor == Color.White)
            {
                listMasaUrun.SelectedItems[0].BackColor = System.Drawing.Color.Red;
            }
            else if (listMasaUrun.SelectedItems[0].BackColor == Color.Red)
            {
                listMasaUrun.SelectedItems[0].BackColor = System.Drawing.Color.White;
            }
            ustSecildi=false;
            for (int s = 0; s < listMasaUrun.Items.Count; s++)
            {
                if(listMasaUrun.Items[s].BackColor==System.Drawing.Color.Red)
                {
                    ustSecildi = true;
                }
            }
            #endregion
            btnIade.Focus();
        }

        private void listTabak_DoubleClick(object sender, EventArgs e)
        {
            #region ÜRÜN LİSTESİNİN BACK COLOR ÖZELLİĞİNİ WHITE YAP (alt ve üst aynı anda iade yapılamaz)
            for (int s = 0; s < listMasaUrun.Items.Count; s++)
            {
                listMasaUrun.Items[s].BackColor = System.Drawing.Color.White;
            }
            ustSecildi = false;
            #endregion
            #region KARIŞIK İÇERİĞİNİN LİSTESİNDEN SEÇİLEN ÜRÜNÜN BACK COLOR ÖZELLİĞİ RED İSE WHITE, WHITE İSE RED YAP (SEÇİLİ İSE SEÇME, SEÇİLİ DEĞİLSE SEÇ)
            if (listTabak.SelectedItems[0].BackColor == Color.White)
            {
                listTabak.SelectedItems[0].BackColor = System.Drawing.Color.Red;
            }
            else if (listTabak.SelectedItems[0].BackColor == Color.Red)
            {
                listTabak.SelectedItems[0].BackColor = System.Drawing.Color.White;
            }
            altSecildi = false;
            for (int s = 0; s < listTabak.Items.Count; s++)
            {
                if (listTabak.Items[s].BackColor == System.Drawing.Color.Red)
                {
                    altSecildi = true;
                }
            }
            #endregion
        }
      //  public static string IadeninMiktar, IadeninTutari = "";

        public static string IadeninMiktar, IadeninTutari, soniade, sontutar = "";
        private void btnIade_Click(object sender, EventArgs e)
        {
            IadeninMiktar = "";
            IadeninTutari = "";
              indirimvarmi();
            if (indirimtutarivar > 0)
            {
                indirimiptal();
            }
            else
            {
                devamkontrol = "1";
            }
            if (devamkontrol == "1")
            {
                if (ustSecildi == false && altSecildi == false)
                {
                    MessageBox.Show(Dil.MetinCevir("IADE_ALINACAK_URUN_SECMELISINIZ"), Dil.MetinCevir("UYARI_SECMEK_ICIN_CIFT_TIKLAYIN"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                else
                {
                    if (ustSecildi == true)
                    {
                        //YAZICIYA GÖNDERİLECEK Mİ???
                        bool yaziciyaGonder = false;
                        if (frmAnaForm.iadeFormBas == true)
                        {
                            for (int s = 0; s < listMasaUrun.Items.Count; s++)
                            {
                                if (listMasaUrun.Items[s].BackColor == System.Drawing.Color.Red)
                                {
                                    if (listMasaUrun.Items[s].SubItems[8].Text == "1")
                                    {
                                        yaziciyaGonder = true;
                                        break;
                                    }
                                }
                            }
                        }
                        for (int s = 0; s < listMasaUrun.Items.Count; s++)
                        {
                            if (listMasaUrun.Items[s].BackColor == System.Drawing.Color.Red)
                            {
                                if (Convert.ToDouble(listMasaUrun.Items[s].SubItems[2].Text)>1)
                                {
                                    sontutar = listMasaUrun.Items[s].SubItems[3].Text;
                                    frmIadeAdet frm = new frmIadeAdet();
                                    frmIadeAdet.orjinaadetlisi =Convert.ToDouble(listMasaUrun.Items[s].SubItems[2].Text).ToString();
                                    frmIadeAdet.gonderen="1";
                                    frm.ShowDialog();

                                    soniade = Convert.ToString(Convert.ToDecimal(listMasaUrun.Items[s].SubItems[9].Text) * (Convert.ToDecimal(listMasaUrun.Items[s].SubItems[2].Text) - Convert.ToDecimal(IadeninMiktar)));

                                    //sontutar = baglanti.SqlSonucu("select  (cast(stk_krt_satis_fiyat_1 as float)*" + soniade + ") from stk_krt_tbl where stk_krt_id='" + listMasaUrun.Items[s].SubItems[6].Text + "'");
                                    //IadeninTutari = Convert.ToString(Convert.ToDecimal(listMasaUrun.Items[s].SubItems[3].Text) - Convert.ToDecimal(sontutar));

                                    //soniade = Convert.ToString(Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[2].Text) * (Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[3].Text) - Convert.ToDecimal(IadeninMiktar)));

                                    sontutar = Convert.ToString(Convert.ToDecimal(listMasaUrun.Items[s].SubItems[3].Text) / (Convert.ToDecimal(listMasaUrun.Items[s].SubItems[2].Text) * (Convert.ToDecimal(listMasaUrun.Items[s].SubItems[9].Text))));   /// baglanti.SqlSonucu("select  (cast(stk_krt_satis_fiyat_1 as float)*" + soniade + ") from stk_krt_tbl where stk_krt_id='" + listMasaUrun.SelectedItems[0].SubItems[7].Text + "'");

                                    sontutar = Convert.ToString(Convert.ToDecimal(sontutar) * Convert.ToDecimal(soniade));

                                    IadeninTutari = Convert.ToString(Convert.ToDecimal(listMasaUrun.Items[s].SubItems[3].Text) - Convert.ToDecimal(sontutar));



                                    baglanti.SipIadeTblInsertAdetli(lblAdisyonNo.Text, listMasaUrun.Items[s].SubItems[6].Text,Convert.ToDouble(listMasaUrun.Items[s].SubItems[2].Text).ToString(), listMasaUrun.Items[s].SubItems[3].Text, listMasaUrun.Items[s].SubItems[0].Text, kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0", IadeninMiktar, IadeninTutari);
                                   
                                }
                                else
                                {
                                    IadeninMiktar = "1";
                                 
                                    //baglanti.SipIadeTblInsert(lblAdisyonNo.Text, listMasaUrun.Items[s].SubItems[6].Text, listMasaUrun.Items[s].SubItems[2].Text, listMasaUrun.Items[s].SubItems[3].Text, listMasaUrun.Items[s].SubItems[0].Text, kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0");
                                    baglanti.SipIadeTblInsert(lblAdisyonNo.Text, listMasaUrun.Items[s].SubItems[6].Text, listMasaUrun.Items[s].SubItems[9].Text, listMasaUrun.Items[s].SubItems[3].Text, listMasaUrun.Items[s].SubItems[0].Text, kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0");
                               
                                
                                
                                }
                                if (listMasaUrun.Items[s].SubItems[6].Text == "1")//KARIŞIK İSE
                                {
                                    string sip_temp_id = listMasaUrun.Items[s].SubItems[0].Text;// KARIŞIK ÜRÜNÜN sip_temp_id değeri
                                    DataTable altTbl = baglanti.TabloyaCek("select sip_temp_alt_id," +
                                     "sip_temp_alt_stk_krt_id,sip_temp_alt_miktar,sip_temp_alt_tutar from sip_temp_alt_tbl " +
                                     "where sip_temp_alt_ust_id='" + sip_temp_id + "'");
                                    //for (int y = 0; y < listTabak.Items.Count; y++)
                                    for (int y = 0; y < altTbl.Rows.Count; y++)
                                    {
                                        baglanti.SipIadeAltTblInsert(lblAdisyonNo.Text, altTbl.Rows[y]["sip_temp_alt_stk_krt_id"].ToString(), altTbl.Rows[y]["sip_temp_alt_miktar"].ToString(), altTbl.Rows[y]["sip_temp_alt_tutar"].ToString(), altTbl.Rows[y]["sip_temp_alt_id"].ToString(), sip_temp_id, kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0");
                                    }
                                    baglanti.sqlCumlesiYolla("delete from sip_temp_tbl where sip_temp_alt_id='" + sip_temp_id + "'");
                                    TabakDoldur(sip_temp_id);
                                }
                            }
                        }
                        if (yaziciyaGonder == true)
                        {
                            IadeYaz();
                        }
            
                        double iadeTutar = ustIadeToplamBul();
                        
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCmd.CommandText = "select sum(sip_temp_tutar) as toplam from sip_temp_tbl " +
                            "where sip_temp_adisyon_no='" + lblAdisyonNo.Text + "' and sip_temp_alt_tip='0' " +
                            "group by sip_temp_adisyon_no";
                        SqlDataReader dr = sqlCmd.ExecuteReader();
                        if (dr.Read())
                        {
                            if (dr["toplam"].ToString().Length > 0)
                            {
                                iadeTutar = Convert.ToDouble(dr["toplam"]);
                            }
                        }
                        sqlCon.Close();



                        sipDetayUpdate(iadeTutar);
                        MasaUrunDoldur();
                        listMasaUrun_Click(sender, e);
                    }
                    if (altSecildi == true)
                    {
                        if (frmAnaForm.iadeFormBas == true)
                        {
                            IadeYaz();
                        }
                        string sip_temp_id = listMasaUrun.SelectedItems[0].SubItems[0].Text;// KARIŞIK ÜRÜNÜN sip_temp_id değeri
                        for (int s = 0; s < listTabak.Items.Count; s++)
                        {
                            if (listTabak.Items[s].BackColor == System.Drawing.Color.Red)
                            {
                                baglanti.SipIadeAltTblInsert(lblAdisyonNo.Text, listTabak.Items[s].SubItems[4].Text, listTabak.Items[s].SubItems[2].Text, listTabak.Items[s].SubItems[3].Text, listTabak.Items[s].SubItems[0].Text, sip_temp_id, kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0");
                            }
                        }
                        double iadeTutar = altIadeToplamBul();
                        sipTempTutarUpdate(sip_temp_id, iadeTutar);
                        sipDetayUpdate(iadeTutar);
                        TabakDoldur(sip_temp_id);
                        MasaUrunDoldur();
                    }
                    TumUrunlerIadeMi();
                }
            }
            else
            {

            }
            this.Close();
        }

        private void TumUrunlerIadeMi()
        {
            //EĞER MASADAKİ ÜRÜNLERİN TÜMÜ İADE EDİLMİŞSE, ADİSYONU İPTAL ET
            if (listMasaUrun.Items.Count == 0)
            {
                 DataTable temp = new DataTable();
            Veritabani.ExecuteDataTable("select sip_temp_adisyon_no from sip_temp_tbl where sip_temp_adisyon_no='" + lblAdisyonNo.Text + "'", temp);
            if (temp.Rows.Count > 0)
            {

            }
            else
            {
                baglanti.sqlCumlesiYolla("delete from sip_detay_tbl where sip_detay_adisyon_no='" + lblAdisyonNo.Text + "'");
                baglanti.CariBakiyeSil(lblAdisyonNo.Text);
                baglanti.HesapHareketSil(lblAdisyonNo.Text);
                baglanti.OdemeTblSil(lblAdisyonNo.Text);
            }
            }
        }

        private void indirimiptal()
        {
            ////frmHataMesaji frm = new frmHataMesaji();
            ////frm.lblsatir1.Text = Dil.MetinCevir("İade İşlemi İçin Yapılmış Olan İndirimin İptal Edilmesi Gerekmektedir.");
            ////frm.lblsatir2.Text = Dil.MetinCevir("Yapılan İndirim İptal Edilerek İade İşlemine Devam Edilsin Mi?");
            ////frm.lblsatir3.Text = "";
            ////frm.btnKapat.Visible = false;
            ////frm.btnNo.Visible = true;
            ////frm.btnYes.Visible = true;
            ////frm.Show();
            ////if (frmAnaForm.sonuc=="1")
            ////{
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "update sip_detay_tbl set sip_detay_indirim_tutar='0' where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
            sqlCmd.ExecuteNonQuery();
            devamkontrol = "1";
            ////}
            ////else
            ////{
            ////     devamkontrol = "0";
            ////}
            devamkontrol = "1";
        }

        private void indirimvarmi()
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select sip_detay_indirim_tutar from sip_detay_tbl where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
            SqlDataReader drind = sqlCmd.ExecuteReader();
            if (drind.Read())
            {
                indirimtutarivar = Convert.ToDecimal(drind["sip_detay_indirim_tutar"]);
            }
            sqlCon.Close();
        }

        private void IadeYaz()
        {
            #region KULLANICI,MASA VE KUVER BİLGİ GETİR
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select kullanici_ad,sip_detay_kuver_adet,masa_ad " +
                "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
                "inner join masa_tbl on sip_detay_masa_id=masa_id " +
                "where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            if (dr.Read())
            {
                garsonAd = dr["kullanici_ad"].ToString();
                masaAd = dr["masa_ad"].ToString();
                kuverAdet = dr["sip_detay_kuver_adet"].ToString();
            }
            sqlCon.Close();
            #endregion
            #region printerbul
            #region kategori seçili ise gonder bolumu
            sqlCon.Close();
            sqlCon.Open();

            //SqlCommand mycmd7 = new SqlCommand("SELECT sip_iade_id,sip_iade_adisyon_no,sip_iade_stk_krt_id,sip_iade_miktar,sip_iade_tutar,sip_iade_sip_temp_id,sip_iade_ek_kllnc_tnm_id,sip_iade_ek_kayit_zaman,sip_iade_islem_tip,Kategori_Printer,Kategori_Grub FROM sip_iade_tbl inner join stk_krt_tbl on stk_krt_id=sip_iade_stk_krt_id inner join tbl_kategori_urun on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on Kategori_id=tbl_kategori_urun_kat_id where sip_iade_adisyon_no='" + frmAnaForm.adisyonNo + "'", sqlCon);
            SqlCommand mycmd7 = new SqlCommand("SELECT Kategori_Printer FROM sip_iade_tbl inner join stk_krt_tbl on stk_krt_id=sip_iade_stk_krt_id inner join tbl_kategori_urun on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on Kategori_id=tbl_kategori_urun_kat_id where sip_iade_adisyon_no='" + frmAnaForm.adisyonNo + "' and Kategori_Printer!='' group by Kategori_Printer", sqlCon);
            mycmd7.Parameters.Clear();
            mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
            SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);

            DataSet ds7 = new DataSet();
            myadpt7.Fill(ds7);
            DataRowCollection drc7 = ds7.Tables[0].Rows;
            int sayi7 = drc7.Count;
            if (sayi7 > 0)
            {
                string sonyazici = "";
                int sayac = 0;
                foreach (DataRow dr7 in drc7)
                {
                   
                    printeradi = dr7["Kategori_Printer"].ToString();
                    if (sonyazici != "")
                    {
                        if (printeradi != sonyazici)
                        {
                            #region yazici adi bul
                            if (sonyazici == "SPR1")
                            {
                                atananyazici = frmAnaForm.spr1;
                            }
                            if (sonyazici == "SPR2")
                            {
                                atananyazici = frmAnaForm.spr2;
                            }
                            if (sonyazici == "SPR3")
                            {
                                atananyazici = frmAnaForm.spr3;
                            }
                            if (sonyazici == "SPR4")
                            {
                                atananyazici = frmAnaForm.spr4;
                            }
                            if (sonyazici == "SPR5")
                            {
                                atananyazici = frmAnaForm.spr5;
                            }
                            if (sonyazici == "SPR6")
                            {
                                atananyazici = frmAnaForm.spr6;
                            }
                            if (sonyazici == "SPR7")
                            {
                                atananyazici = frmAnaForm.spr7;
                            }
                            if (sonyazici == "SPR8")
                            {
                                atananyazici = frmAnaForm.spr8;
                            }
                            if (sonyazici == "SPR9")
                            {
                                atananyazici = frmAnaForm.spr9;
                            }
                            if (sonyazici == "SPR10")
                            {
                                atananyazici = frmAnaForm.spr10;
                            }
                            if (sonyazici == "ADS1")
                            {
                                atananyazici = frmAnaForm.ads1;
                            }
                            if (sonyazici == "ADS2")
                            {
                                atananyazici = frmAnaForm.ads2;
                            }
                            #endregion
                            pDocIade.PrinterSettings.PrinterName = atananyazici;// sonyazici;
                            suankiprinter = sonyazici;
                            atananyazici = sonyazici;
                            pDocIade.Print();
                            atananyazici="";
                            sonyazici = printeradi;
                        }
                    }
                    else
                    {
                        sonyazici = printeradi;
                        ////////printDocument1.PrinterSettings.PrinterName = sonyazici;
                    }
                    //////////sonyazici = printeradi;
                    //////////printDocument1.PrinterSettings.PrinterName = sonyazici;//dr7["Kategori_Printer"].ToString();
                    //e.PageSettings.PrinterSettings.PrinterName="star2";
                    //printPreviewDialog1.ShowDialog(this);
                    //printDocument1.PrinterSettings.PrinterName = "SPR1";

                    if (sayac == drc7.Count - 1)
                    {
                        #region yazici adi bul
                        if (printeradi == "SPR1")
                        {
                            atananyazici = frmAnaForm.spr1;
                        }
                        if (printeradi == "SPR2")
                        {
                            atananyazici = frmAnaForm.spr2;
                        }
                        if (printeradi == "SPR3")
                        {
                            atananyazici = frmAnaForm.spr3;
                        }
                        if (printeradi == "SPR4")
                        {
                            atananyazici = frmAnaForm.spr4;
                        }
                        if (printeradi == "SPR5")
                        {
                            atananyazici = frmAnaForm.spr5;
                        }
                        if (printeradi == "SPR6")
                        {
                            atananyazici = frmAnaForm.spr6;
                        }
                        if (printeradi == "SPR7")
                        {
                            atananyazici = frmAnaForm.spr7;
                        }
                        if (printeradi == "SPR8")
                        {
                            atananyazici = frmAnaForm.spr8;
                        }
                        if (printeradi == "SPR9")
                        {
                            atananyazici = frmAnaForm.spr9;
                        }
                        if (printeradi == "SPR10")
                        {
                            atananyazici = frmAnaForm.spr10;
                        }
                        if (printeradi == "ADS1")
                        {
                            atananyazici = frmAnaForm.ads1;
                        }
                        if (printeradi == "ADS2")
                        {
                            atananyazici = frmAnaForm.ads2;
                        }
                        #endregion
                        pDocIade.PrinterSettings.PrinterName = atananyazici;//printeradi;
                        suankiprinter = printeradi;
                        atananyazici = printeradi;
                        pDocIade.Print();
                        atananyazici="";
                        sonyazici = printeradi;
                    }
                    sayac++;
                }
            }
            #endregion
            else
            {
                #region kategori seçili değilse bölümü
                sqlCon.Close();
                sqlCon.Open();
                SqlCommand mycmd8 = new SqlCommand("select stk_krt_yazici from sip_iade_tbl inner join stk_krt_tbl on stk_krt_id=sip_iade_stk_krt_id where sip_iade_adisyon_no=@1 and stk_krt_yazdirilsin='1'  group by stk_krt_yazici ", sqlCon);
                mycmd8.Parameters.Clear();
                mycmd8.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                mycmd8.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
                SqlDataAdapter myadpt8 = new SqlDataAdapter(mycmd8);
                DataSet ds8 = new DataSet();
                myadpt8.Fill(ds8);
                DataRowCollection drc8 = ds8.Tables[0].Rows;
                int sayi8 = drc8.Count;
                if (sayi8 > 0)
                {
                    string sonyazici2 = "";
                    int sayac2 = 0;
                    foreach (DataRow dr8 in drc8)
                    {
                        ////////kategori = "1";//dr7["Kategori_Grub"].ToString();
                        ////////printeradi = dr8["stk_krt_yazici"].ToString();
                        //////////printDocument1.PrinterSettings.PrinterName = dr7["Kategori_Printer"].ToString();
                        //////////e.PageSettings.PrinterSettings.PrinterName="star2";
                        //////////printPreviewDialog1.ShowDialog(this);
                        ////////printDocument1.PrinterSettings.PrinterName = "SPR1";
                        //kategori = dr7["Kategori_Grub"].ToString();
                        printeradi = dr8["stk_krt_yazici"].ToString();
                        if (sonyazici2 != "")
                        {
                            if (printeradi != sonyazici2)
                            {
                                #region yazici adi bul
                                if (sonyazici2 == "SPR1")
                                {
                                    atananyazici = frmAnaForm.spr1;
                                }
                                if (sonyazici2 == "SPR2")
                                {
                                    atananyazici = frmAnaForm.spr2;
                                }
                                if (sonyazici2 == "SPR3")
                                {
                                    atananyazici = frmAnaForm.spr3;
                                }
                                if (sonyazici2 == "SPR4")
                                {
                                    atananyazici = frmAnaForm.spr4;
                                }
                                if (sonyazici2 == "SPR5")
                                {
                                    atananyazici = frmAnaForm.spr5;
                                }
                                if (sonyazici2 == "SPR6")
                                {
                                    atananyazici = frmAnaForm.spr6;
                                }
                                if (sonyazici2 == "SPR7")
                                {
                                    atananyazici = frmAnaForm.spr7;
                                }
                                if (sonyazici2 == "SPR8")
                                {
                                    atananyazici = frmAnaForm.spr8;
                                }
                                if (sonyazici2 == "SPR9")
                                {
                                    atananyazici = frmAnaForm.spr9;
                                }
                                if (sonyazici2 == "SPR10")
                                {
                                    atananyazici = frmAnaForm.spr10;
                                }
                                if (sonyazici2 == "ADS1")
                                {
                                    atananyazici = frmAnaForm.ads1;
                                }
                                if (sonyazici2 == "ADS2")
                                {
                                    atananyazici = frmAnaForm.ads2;
                                }
                                #endregion
                                pDocIade.PrinterSettings.PrinterName = atananyazici;// sonyazici2;
                                suankiprinter = sonyazici2;
                                atananyazici = sonyazici2;
                                pDocIade.Print();
                                atananyazici = "";
                                sonyazici2 = printeradi;
                            }
                        }
                        else
                        {
                            sonyazici2 = printeradi;
                            ////////printDocument1.PrinterSettings.PrinterName = sonyazici;
                        }
                        if (sayac2 == drc8.Count - 1)
                        {
                            #region yazici adi bul
                            if (printeradi == "SPR1")
                            {
                                atananyazici = frmAnaForm.spr1;
                            }
                            if (printeradi == "SPR2")
                            {
                                atananyazici = frmAnaForm.spr2;
                            }
                            if (printeradi == "SPR3")
                            {
                                atananyazici = frmAnaForm.spr3;
                            }
                            if (printeradi == "SPR4")
                            {
                                atananyazici = frmAnaForm.spr4;
                            }
                            if (printeradi == "SPR5")
                            {
                                atananyazici = frmAnaForm.spr5;
                            }
                            if (printeradi == "SPR6")
                            {
                                atananyazici = frmAnaForm.spr6;
                            }
                            if (printeradi == "SPR7")
                            {
                                atananyazici = frmAnaForm.spr7;
                            }
                            if (printeradi == "SPR8")
                            {
                                atananyazici = frmAnaForm.spr8;
                            }
                            if (printeradi == "SPR9")
                            {
                                atananyazici = frmAnaForm.spr9;
                            }
                            if (printeradi == "SPR10")
                            {
                                atananyazici = frmAnaForm.spr10;
                            }
                            if (printeradi == "ADS1")
                            {
                                atananyazici = frmAnaForm.ads1;
                            }
                            if (printeradi == "ADS2")
                            {
                                atananyazici = frmAnaForm.ads2;
                            }
                            #endregion
                            pDocIade.PrinterSettings.PrinterName = atananyazici;// printeradi;
                            suankiprinter = printeradi;
                            atananyazici = printeradi;
                            pDocIade.Print();
                            atananyazici = "";
                            sonyazici2 = printeradi;
                        }
                        sayac2++;

                    }
                    /////////printDocument1.Print();
                }
                #endregion
            }
            #endregion
            
        }
        private double altIadeToplamBul()
        {
            double toplam = 0;
            for (int s = 0; s < listTabak.Items.Count; s++)
            {
                //if (listTabak.Items[s].BackColor == System.Drawing.Color.Red)
                //{
                    toplam = toplam + Convert.ToDouble(listTabak.Items[s].SubItems[3].Text);
                //}
            }
            return toplam;            
        }

        private double ustIadeToplamBul()
        {
            double toplam = 0;
            for (int s = 0; s < listMasaUrun.Items.Count; s++)
            {
                //if (listMasaUrun.Items[s].BackColor == System.Drawing.Color.Red)
                //{
                    toplam = toplam + (Convert.ToDouble(listMasaUrun.Items[s].SubItems[3].Text));
                //}
            }
            return toplam;
        }

        private void sipTempTutarUpdate(string sip_temp_id,double iadeTutar)
        {
            try
            {
                string oncekiTutar = baglanti.SqlSonucu("select sip_temp_tutar from sip_temp_tbl " +
                    "where sip_temp_id='" + sip_temp_id + "'");
                double yeniTutar = Convert.ToDouble(oncekiTutar) - iadeTutar;

                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "update sip_temp_tbl set sip_temp_tutar='" + yeniTutar.ToString() + "' " +
                    "where sip_temp_id='" + sip_temp_id + "'";
                if (sqlCmd.ExecuteNonQuery() < 1)
                {
                    MessageBox.Show(Dil.MetinCevir("KAYIT İŞLEMİ GERÇEKLEŞMEDİ!"), Dil.MetinCevir("HATA : update sip_temp_tbl"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                sqlCon.Close();
            }
            catch
            {
                sqlCon.Close();
            }
        }
        private void sipDetayUpdate(double iadeTutar)
        {
            try
            {
                //string oncekiTutar = baglanti.SqlSonucu("select sip_detay_tutar from sip_detay_tbl "+
                //    "where sip_detay_adisyon_no='"+lblAdisyonNo.Text+"'");
                double yeniTutar = iadeTutar;// Convert.ToDouble(oncekiTutar) - iadeTutar;

                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "update sip_detay_tbl set sip_detay_tutar='" + yeniTutar.ToString() + "' " +
                    "where sip_detay_adisyon_no='" + lblAdisyonNo.Text + "'";              
                if (sqlCmd.ExecuteNonQuery() < 1)
                {
                    MessageBox.Show(Dil.MetinCevir("KAYIT İŞLEMİ GERÇEKLEŞMEDİ!"), "HATA : update sip_detay_tbl",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);                   
                }
                sqlCon.Close();
            }
            catch 
            {
                sqlCon.Close();
            }
        }

        private void onbasimyap(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
        }

        private void pDocIade_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
                //Pen p = new Pen(Color.Black, 0.5f);
                Brush siyah;
                Font font = new Font("Arial", 9);
                Font fontBold = new Font("Arial", 9, FontStyle.Bold);
                siyah = Brushes.Black;
                #region onbasim
                DataTable dizaynTbl = baglanti.TabloyaCek("select tbl_adisyon_dizayn_1,tbl_adisyon_dizayn_2," +
                           "tbl_adisyon_dizayn_3,tbl_adisyon_dizayn_4,tbl_adisyon_dizayn_5,tbl_adisyon_dizayn_6," +
                           "tbl_adisyon_dizayn_7,tbl_adisyon_dizayn_8,tbl_adisyon_dizayn_9,tbl_adisyon_dizayn_10," +
                           "tbl_adisyon_dizayn_11,tbl_adisyon_dizayn_12,tbl_adisyon_dizayn_13,tbl_adisyon_dizayn_14," +
                           "tbl_adisyon_dizayn_15,tbl_adisyon_dizayn_16,tbl_adisyon_dizayn_17,tbl_adisyon_dizayn_18," +
                           "tbl_adisyon_dizayn_19,tbl_adisyon_dizayn_20,tbl_adisyon_dizayn_21,tbl_adisyon_dizayn_22," +
                           "tbl_adisyon_dizayn_23,tbl_adisyon_dizayn_24,tbl_adisyon_dizayn_25,tbl_adisyon_dizayn_26," +
                           "tbl_adisyon_dizayn_27,tbl_adisyon_dizayn_28,tbl_adisyon_dizayn_29,tbl_adisyon_dizayn_30," +
                           "tbl_adisyon_dizayn_62,tbl_adisyon_dizayn_63,tbl_adisyon_dizayn_64,tbl_adisyon_dizayn_65," +
                           "tbl_adisyon_dizayn_68 from tbl_adisyon_dizayn where tbl_adisyon_dizayn_tip_id='7' " +
                           "and tbl_adisyon_varsayilan='1'");
                
                if (dizaynTbl.Rows.Count == 0)
                {
                    MessageBox.Show(Dil.MetinCevir("MASA_IADE_FORMU_TASARIM_YAPILMAMIS"), "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                int satirAdXX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_62"]);
                int satirAdYY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_63"]);
                int satirMiktarXX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_64"]);
                int satirMiktarYY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_65"]);
                int satirBosluk = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_68"]);
                #endregion

            if (ustSecildi == true)
            {
                #region ÜST LİSTEDEKİ ÜRÜNLERİ YAZDIR
                int index = 0;
                for (int s = 0; s < listMasaUrun.Items.Count; s++)
                {
                    
                    string urununprinteri="";
                    onbasimkontrol = "1";
                    sqlCon.Close();
                    sqlCon.Open();
                    ////sqlCmd.CommandText = "SELECT Kategori_Printer FROM sip_iade_tbl inner join stk_krt_tbl " +
                    ////    " on stk_krt_id=sip_iade_stk_krt_id inner join tbl_kategori_urun on stk_krt_id=tbl_kategori_urun_urun_id " +
                    ////    " inner join kategori on Kategori_id=tbl_kategori_urun_kat_id where "+
                    ////    " sip_iade_stk_krt_id='" + listMasaUrun.Items[s].SubItems[6].Text + "'";
                    sqlCmd.CommandText = "SELECT Kategori_Printer FROM kategori inner join tbl_kategori_urun"+
                        " on tbl_kategori_urun_kat_id=Kategori_id  where tbl_kategori_urun_urun_id='" + listMasaUrun.Items[s].SubItems[6].Text + "'";
                    SqlDataReader drprtr = sqlCmd.ExecuteReader();
                    if (drprtr.Read())
                    {
                        urununprinteri=drprtr["Kategori_Printer"].ToString();
                    }
                    if (urununprinteri == "")
                    {
                        SqlCommand sqlcomm = new SqlCommand();
                        SqlConnection sqlconn = new SqlConnection();
                        sqlconn.ConnectionString = baglanti.adres2();
                        sqlcomm.Connection = sqlconn;
                        sqlconn.Open();
                        sqlcomm.CommandText = "select stk_krt_yazici from stk_krt_tbl where stk_krt_id='" + listMasaUrun.Items[s].SubItems[6].Text + "'";
                        SqlDataReader drpr = sqlcomm.ExecuteReader();
                        if (drpr.Read())
                        {
                            urununprinteri = drpr["stk_krt_yazici"].ToString();
                        }
                        sqlconn.Close();
                    }
                    if (atananyazici==urununprinteri)
                    {
                        if (listMasaUrun.Items[s].BackColor == System.Drawing.Color.Red)
                        {
                            if (listMasaUrun.Items[s].SubItems[8].Text == "1")//STK_KRT_YAZDIRILSIN='1' İSE YAZICIYA GÖNDER ÜRÜNÜ
                            {
                                if (onbasimkontrol == "1")
                                {




                                    int XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_2"]);
                                    int YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_3"]);
                                    e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_1"].ToString(), fontBold, siyah, XX, YY);

                                    XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_7"]);
                                    YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_8"]);
                                    e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_6"].ToString() + masaAd, font, siyah, XX, YY);

                                    XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_12"]);
                                    YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_13"]);
                                    e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_11"].ToString() + garsonAd, font, siyah, XX, YY);

                                    XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_17"]);
                                    YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_18"]);
                                    e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_16"].ToString() + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"), font, siyah, XX, YY);

                                    XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_22"]);
                                    YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_23"]);
                                    e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_21"].ToString(), fontBold, siyah, XX, YY);

                                    XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_27"]);
                                    YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_28"]);
                                    e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_26"].ToString(), fontBold, siyah, XX, YY);

                                }

                                onbasimkontrol = "0";
                                if (index > 0)
                                {
                                    satirAdYY = satirAdYY + satirBosluk;
                                    satirMiktarYY = satirMiktarYY + satirBosluk;
                                }
                                e.Graphics.DrawString(listMasaUrun.Items[s].SubItems[1].Text, font, siyah, satirAdXX, satirAdYY);

                                sqlCon.Close();
                                sqlCon.Open();
                                sqlCmd.CommandText = "select * from sip_iade_tbl where sip_iade_sip_temp_id=@1";
                                sqlCmd.Parameters.Clear();
                                sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = listMasaUrun.Items[s].SubItems[0].Text;
                            SqlDataReader rrr=sqlCmd.ExecuteReader();
                                if(rrr.Read())
                                {
                                    IadeninMiktar=rrr["sip_iade_miktar"].ToString();
                                }
                                if (IadeninMiktar != "")
                                {
                                    e.Graphics.DrawString(IadeninMiktar, font, siyah, satirMiktarXX, satirMiktarYY);
                                }
                                else
                                {


                                    e.Graphics.DrawString(listMasaUrun.Items[s].SubItems[2].Text, font, siyah, satirMiktarXX, satirMiktarYY);
                                }
                                index++;
                                if (listMasaUrun.Items[s].SubItems[6].Text == "1")
                                {
                                    DataTable altTbl = baglanti.TabloyaCek("select sip_temp_alt_miktar,sip_temp_alt_stk_krt_ad from sip_temp_alt_tbl " +
                                        "where sip_temp_alt_ust_id='" + listMasaUrun.Items[s].SubItems[0].Text + "'");
                                    for (int y = 0; y < altTbl.Rows.Count; y++)
                                    {
                                        satirAdYY = satirAdYY + satirBosluk;
                                        satirMiktarYY = satirMiktarYY + satirBosluk;
                                        e.Graphics.DrawString("  " + altTbl.Rows[y]["sip_temp_alt_stk_krt_ad"].ToString(), font, siyah, satirAdXX, satirAdYY);
                                        e.Graphics.DrawString(Convert.ToDouble(altTbl.Rows[y]["sip_temp_alt_miktar"]).ToString("#,##0.##"), font, siyah, satirMiktarXX, satirMiktarYY);
                                        //////sqlCon.Close();
                                        //////sqlCon.Open();
                                        //////sqlCmd.CommandText = "update sip_iade_tbl set sip_iade_yazdirildi='1' where sip_iade_adisyon_no='" + frmAnaForm.adisyonNo + "' and sip_iade_stk_krt_id='" + listMasaUrun.Items[s].SubItems[6].Text + "'";
                                        //////sqlCmd.ExecuteNonQuery();
                                        //////sqlCon.Close();
                                    }
                                }
                                onbasimkontrol = "1";
                            }
                        }
                    }
                }
                #endregion
            }
            else if (altSecildi == true)
            {
                #region ALT LİSTEDEKİ ÜRÜNLERİ YAZDIR
                int index = 0;
                for (int s = 0; s < listTabak.Items.Count; s++)
                {
                    if (listTabak.Items[s].BackColor == System.Drawing.Color.Red)
                    {
                        if (index > 0)
                        {
                            satirAdYY = satirAdYY + satirBosluk;
                            satirMiktarYY = satirMiktarYY + satirBosluk;
                        }
                        string ad = listTabak.Items[s].SubItems[1].Text;
                        if (ad.Length > 10)
                        {
                            ad = ad.Substring(0, 10);
                        }
                        e.Graphics.DrawString(ad+"(KARIŞIK)", font, siyah, satirAdXX, satirAdYY);
                        e.Graphics.DrawString(listTabak.Items[s].SubItems[2].Text, font, siyah, satirMiktarXX, satirMiktarYY);
                        index++;
                    }
                }
                #endregion
                suankiprinter = "";
                onbasimkontrol = "1";
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            IadeYaz();
        }

        private void onbasimiyap_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
          
        }


    }
}
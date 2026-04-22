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
    public partial class frmSiparis2 : Form
    {
        public frmSiparis2()
        {
            InitializeComponent();
        }
        string adisim;
       

        public static string bekle = "0";
        private string porsiyondur = "0";
        public static string aktifKullaniciId = "0";
        public static string kategoriId,anakategori_id="0";
        public static string urunId = "0";
        public static string urunAd = "";
        public static string sip_temp_sira = "0";
        public string kacAdet = "0";
        private string happy = "0";
        private string urunFiyatBilgi,artiDurum,tempUrunId = "";
        private string satisFiyat = "0";
        public static string sip_temp_id,ekleme,deger1,procedureIci,ozelfiyatadet="";
        public double tutar, tutar2=0;
        public double ilkfiyat, ekfiyat=0;
        private string adkul, pkuver, pgarson, masaadi, garsonadi, pmasa, pindirim, x2, y1, y2,pors,porsiyonmu;//ilkay
        private static int y;
        public static string siparisno, gonderimtipi, yazdirmasekli, kategori, printeradi, adadi, ad, musterikod;//ilkay
        public static string yetki, kuver, garsonAd, kuverSayi, simdi, masaAcilisSaat, adisyonDeger,atananyazici = "";
        public static string aktifMasaId, aktifMasaAd, aktifMasaId2 = "";
        bool ustSecildi = false;
        string sqlcumle = "";
        bool altSecildi = false;
        string secilenUstKayitId = "";
        string sonyazici = "";
        private string kampanya = "0";
        private string kampanyasizTutar = "0";
        private string BarkodUrunKod, BarkodUrunKilo;
        private string deger = "";
        private string miktar = "";
        private string durum = "";
        private string devamkontrol = "";
        private static decimal indirimtutarivar = 0;


        private void frmSiparis_Load(object sender, EventArgs e)
        {
            
            
            tabForm.SelectedTab = tabTanim;
            Kutuphane.TumKontrolleriCevir(this.Controls);

            frmAnaForm.CallerIdEkranKucult();
            this.WindowState = FormWindowState.Normal;
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCon.ConnectionString = baglanti.adres2();
            txtAdet.Deger = "1";
            artiDurum = "0";
            Anapanel_doldur();
          //  KategoriDoldur();
            MasaUrunDoldur();
            txtBarkod.Focus();
            kisayolTusYetkileri();
            if (frmAnaForm.sirket_ozel_fiyat == "0")
            {
                pnlozelfiyat.Visible = true;
            }
            else
            {
                pnlozelfiyat.Visible = false;
            }

        }

        private void kisayolTusYetkileri()
        {
            if (frmAnaForm.onyuzkisayol == true)
            {
                btnYarimPor.Enabled = true;
                btnDublePor.Enabled = true;
                btnBirBucukPor.Enabled = true;
                btnArti.Enabled = true;
            }
            else
            {
                btnYarimPor.Enabled = false;
                btnDublePor.Enabled = false;
                btnBirBucukPor.Enabled = false;
                btnArti.Enabled = false;
            }
        }

        //private void btnCikis_MouseUp(object sender, MouseEventArgs e)
        //{
        //   btnCikis.BackgroundImage = RESISFRONT.Properties.Resources.cikis1;
        //}

        //private void btnCikis_MouseDown(object sender, MouseEventArgs e)
        //{
        //    btnCikis.BackgroundImage = RESISFRONT.Properties.Resources.cikis2;
        //}



        private void KategoriDoldur(string ktgrId)
        {
            
            #region SALONDA ÇIKMASI İSTENEN KATEGORİLERİ BUL VE HER BİR KATEGORİ İÇİN BUTON OLUŞTUR
            int LOC_X = 15;
            int LOC_Y = 10;
            int index = 0;

            int Y_artan = 82;
            int X_artan = 154;
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            pnKategori.Controls.Clear();
            //kategoriListe.Clear();
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select Kategori_id,Kategori_Ad,Kategori_renk from kategori " +
                "where Kategori_Grub='5' and Kategori_ust_id=@2 and Kategori_goster='1' order by Kategori_sira";
            sqlCmd.Parameters.Clear();
            sqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = ktgrId;
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                #region KOORDİNAT HESAPLA
                if (index % 3 == 0)
                {
                    LOC_X = 15;
                    if (index > 0)
                    {
                        LOC_Y = LOC_Y + Y_artan;
                    }
                }
                else
                {
                    LOC_X = LOC_X + X_artan;
                }
                #endregion
                #region BUTON OLUŞTUR
                Button btn = new Button();
                pnKategori.Controls.Add(btn);
                btn.Name = dr["Kategori_id"].ToString();
                btn.Tag = dr["Kategori_id"].ToString();
            //    btn.BackColor = System.Drawing.Color.Coral;//FromArgb(((int)(((byte)(125)))), ((int)(((byte)(172)))), ((int)(((byte)(255)))));//System.Drawing.Color.SkyBlue;

                if ((dr["Kategori_renk"].ToString() == null)||(dr["Kategori_renk"].ToString() == ""))
                    btn.BackColor = System.Drawing.Color.Coral;//FromArgb(((int)(((byte)(125)))), ((int)(((byte)(172)))), ((int)(((byte)(255)))));//System.Drawing.Color.SkyBlue;
                else
                {

                    //int ri = Int32.Parse(dr["Kategori_renk"].ToString(), System.Globalization.NumberStyles.HexNumber);

                    btn.BackColor = Color.FromName(dr["Kategori_renk"].ToString());// Color.FromArgb(ri);



                }
                
                btn.ForeColor = System.Drawing.Color.Black;
                btn.Size = new System.Drawing.Size(144, 72);
                btn.Location = new System.Drawing.Point(LOC_X,LOC_Y);
                btn.Font = new System.Drawing.Font("Arial", 10.5F, System.Drawing.FontStyle.Bold);
                btn.Text = dr["Kategori_Ad"].ToString();
                btn.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
                btn.FlatStyle = FlatStyle.Flat;
                btn.TabIndex = index;
                index++;
                btn.Click += new EventHandler(KategoriSec);
                #endregion
            }
            sqlCon.Close();
            #endregion
        }

        private void Anapanel_doldur()
        {

            #region SALONDA ÇIKMASI İSTENEN KATEGORİLERİ BUL VE HER BİR KATEGORİ İÇİN BUTON OLUŞTUR
            int LOC_X = 15;
            int LOC_Y = 10;
            int index = 0;

            int Y_artan = 48;
            int X_artan = 154;
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            pnlana.Controls.Clear();
            //kategoriListe.Clear();
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select * from Ana_kategori ";
               
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                #region KOORDİNAT HESAPLA
                if (index % 3 == 0)
                {
                    LOC_X = 15;
                    if (index > 0)
                    {
                        LOC_Y = LOC_Y + Y_artan;
                    }
                }
                else
                {
                    LOC_X = LOC_X + X_artan;
                }
                #endregion
                #region BUTON OLUŞTUR
                Button btn = new Button();
                pnlana.Controls.Add(btn);
                btn.Name = dr["Ana_kategori_id"].ToString();
                btn.Tag = dr["Ana_kategori_id"].ToString();
                btn.BackColor = System.Drawing.Color.Coral;//FromArgb(((int)(((byte)(125)))), ((int)(((byte)(172)))), ((int)(((byte)(255)))));//System.Drawing.Color.SkyBlue;
                btn.ForeColor = System.Drawing.Color.Black;
                btn.Size = new System.Drawing.Size(144, 45);
                btn.Location = new System.Drawing.Point(LOC_X, LOC_Y);
                btn.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
                btn.Text = dr["Ana_kategori_aciklama"].ToString();
                btn.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
                btn.FlatStyle = FlatStyle.Flat;
                btn.TabIndex = index;
                index++;
                btn.Click += new EventHandler(Kategorigetir);
                #endregion
            }
            sqlCon.Close();
            #endregion
        }

        private void Kategorigetir(object sender, System.EventArgs e)
        {
            anakategori_id = ((Control)sender).Name.ToString();
            KategoriDoldur(anakategori_id);
            //    tabForm.SelectedTab = tabTanim;
            txtBarkod.Focus();
        }

        private void KategoriSec(object sender, System.EventArgs e)
        {
            kategoriId = ((Control)sender).Name.ToString();
            UrunDoldur(kategoriId);
        //    tabForm.SelectedTab = tabTanim;
            txtBarkod.Focus();
        }

        private void UrunDoldur(string ktgrId)
        {
            #region SEÇİLEN KATEGORİYE AİT ÜRÜNLERİ BUL VE HER BİR ÜRÜN İÇİN BUTON OLUŞTUR
            int LOC_X = 15;
            int LOC_Y = 10;
            int index = 0;

            int Y_artan = 82;
            int X_artan = 154;
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            pnKategori.Controls.Clear();
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select stk_krt_id,stk_krt_ad,stk_krt_renk from stk_krt_tbl inner join tbl_kategori_urun " +
                "on tbl_kategori_urun_urun_id=stk_krt_id where tbl_kategori_urun_kat_id='"+ktgrId+"' "+
                "and stk_krt_durum='1' order by tbl_kategori_urun_sira_no asc";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                #region KOORDİNAT HESAPLA
                if (index % 3 == 0)
                {   
                    LOC_X = 15;
                    if (index > 0)
                    {  
                        LOC_Y = LOC_Y + Y_artan;
                    }
                }
                else
                {
                    LOC_X = LOC_X + X_artan;
                }
                #endregion
                #region BUTON OLUŞTUR
                Button btn = new Button();
                pnKategori.Controls.Add(btn);
                btn.Name = dr["stk_krt_id"].ToString();
                btn.Tag = dr["stk_krt_id"].ToString();
               // btn.BackColor = System.Drawing.Color.Turquoise;//FromArgb(((int)(((byte)(125)))), ((int)(((byte)(172)))), ((int)(((byte)(255)))));//System.Drawing.Color.SkyBlue;

                if ((dr["stk_krt_renk"].ToString() == null) || (dr["stk_krt_renk"].ToString() == ""))
                    btn.BackColor = System.Drawing.Color.Turquoise;//FromArgb(((int)(((byte)(125)))), ((int)(((byte)(172)))), ((int)(((byte)(255)))));//System.Drawing.Color.SkyBlue;
                else
                {
                    

                    //int ri = Int32.Parse(dr["Kategori_renk"].ToString(), System.Globalization.NumberStyles.HexNumber);

                    btn.BackColor = Color.FromName(dr["stk_krt_renk"].ToString());// Color.FromArgb(ri);



                }
                
                
                btn.ForeColor = System.Drawing.Color.Black;
                btn.Size = new System.Drawing.Size(144, 72);
                btn.Location = new System.Drawing.Point(LOC_X, LOC_Y);
                btn.Font = new System.Drawing.Font("Arial", 10.5F, System.Drawing.FontStyle.Bold);
                btn.Text = dr["stk_krt_ad"].ToString();
                btn.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
                btn.FlatStyle = FlatStyle.Flat;
                //btn.Click += new EventHandler(UrunIdAl);
                btn.Click += new EventHandler(UrunAl);
                btn.TabIndex = index;
                index++;
                #endregion
            }
            sqlCon.Close();
            #endregion
            txtBarkod.Focus();
        }

        private void UrunSec(object sender, System.EventArgs e)
        {
            urunId = ((Control)sender).Name.ToString();
            txtBarkod.Focus();
        }

        private void MasaUrunDoldur()
        {
            #region SEÇİLİ MASAYA AİT ÜRÜNLERİ GETİR
            tutar = 0;
            listMasaUrun.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCmd.CommandText = "select sip_temp_id as ID,stk_krt_ad as AD,sip_temp_porsiyon_miktar as PORSIYON,"+
                "sip_temp_miktar as MIKTAR," +
                "sip_temp_tutar as TUTAR,sip_temp_tip as TIP,sip_temp_durum as DURUM,"+
                "stk_krt_id as STK_ID,sip_temp_kat_id as KAT_ID,stk_krt_menu as MENU,stk_krt_mars,sip_temp_ek_kayit_zaman from sip_temp_tbl " +
                "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id " +
                "where sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "' "+
                "and sip_temp_alt_tip='0' order by sip_temp_id desc";
            //SqlDataReader dr = sqlCmd.ExecuteReader();



            SqlDataAdapter myadpt = new SqlDataAdapter(sqlCmd);
            DataSet ds = new DataSet();
            myadpt.Fill(ds);
            DataRowCollection drc = ds.Tables[0].Rows;
            int sayi = drc.Count;

            foreach (DataRow dr in drc)
            {


                //while (dr.Read())
               // {

                string saat = Convert.ToDateTime(dr["sip_temp_ek_kayit_zaman"].ToString()).ToString("HH:mm:ss");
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
                                                                             dr["stk_krt_mars"].ToString(),
                                                                             saat,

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
                if (listMasaUrun.Items[s].SubItems[10].Text == "1")
                {
                    listMasaUrun.Items[s].Checked = true;
                }
                tutar = tutar + Convert.ToDouble(listMasaUrun.Items[s].SubItems[4].Text);
            }
            ////string tuT = Convert.ToString(tutar.ToString("#,##0.00"));
            //lblMasaBilgi.Text = "          " + frmAnaForm.aktifMasaAd + " = " + Convert.ToString(tutar.ToString("#,##0.00"));
            lblMasaBilgi.Text =frmAnaForm.aktifMasaAd + Dil.MetinCevir("_MASA_TUTARI_=_") + Convert.ToString(tutar.ToString("#,##0.00"));
            tutar2 = tutar;
            tutar = 0;
            #endregion
            ustSecildi = false;
            txtAdet.Deger = "1";
            txtBarkod.Focus();
        }
        private void TabakDoldur(string secilen_id)
        {
            #region KARIŞIK ÜRÜNE AİT OLAN TABAK OLUŞTURULUYOR.
            if (secilen_id != "")//if (listMasaUrun.SelectedItems.Count > 0)
            {
                //string secilen_id=listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].SubItems[0].Text;
                listTabak.Items.Clear();
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "select sip_temp_alt_id as ID,sip_temp_alt_stk_krt_ad as AD,"+
                    "sip_temp_alt_miktar as MIKTAR,sip_temp_alt_tutar as TUTAR,sip_temp_alt_stk_krt_id as STK_ID " +
                    "from sip_temp_alt_tbl where sip_temp_alt_ust_id='" + secilen_id + "'";
                SqlDataReader dr = sqlCmd.ExecuteReader();
                while (dr.Read())
                {
                    ListViewItem lvi = new ListViewItem(new string[]{

																			dr["ID"].ToString(),
																			dr["AD"].ToString(),
																			Convert.ToDouble(dr["MIKTAR"]).ToString("#,##0.##"),
                                                                            Convert.ToDouble(dr["TUTAR"]).ToString("#,##0.##"),
                                                                            dr["STK_ID"].ToString(),
						}, -1);
                    listTabak.Items.Add(lvi);
                }
                sqlCon.Close();
            }
            #endregion
            altSecildi = false;
            txtBarkod.Focus();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void UrunBilgiGetir()
        {
            #region HAPPY HOUR İÇİNDE İSE, İNDİRİMLİ FİYATINI GETİR
            happy = "0";
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select tbl_happy_hour_alt_urun_tutar as fiyat from tbl_happy_hour_ust,tbl_happy_hour_alt " +
                "where tbl_happy_hour_ust_id=tbl_happy_hour_alt_ust_id " +
                //"and '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") +"'>=tbl_happy_hour_bas  " +
                //"and '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'<=tbl_happy_hour_bit " +
                "and ( getdate() between tbl_happy_hour_bas and tbl_happy_hour_bit )" +
                "and (" +
                "convert(datetime,str(datepart(hour,getdate()),2) + ':' + str(datepart(minute,getdate()),2) + ':' + str(datepart(second,getdate()),2))" +
                " between " +
                "convert(datetime,str(datepart(hour,tbl_happy_hour_bas),2) + ':' + str(datepart(minute,tbl_happy_hour_bas),2) + ':' + str(datepart(second,tbl_happy_hour_bas),2))" +
                " and " +
                "convert(datetime,str(datepart(hour,tbl_happy_hour_bit),2) + ':' + str(datepart(minute,tbl_happy_hour_bit),2) + ':' + str(datepart(second,tbl_happy_hour_bit),2)))" +
                "and tbl_happy_hour_ust_durum='1' and substring(tbl_happy_hour_alt_islem_tip,1,1)='1' " +
                "and tbl_happy_hour_alt_urun_id='" + urunId + "'";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            if (dr.Read())
            {
               
                if (procedureIci == "1")
                {
                    urunFiyatBilgi = Dil.MetinCevir("SATIŞ FİYATI : ") + Convert.ToString(Convert.ToDouble(dr["fiyat"]).ToString("#,##0.00")) + " TL";
                    satisFiyat = dr["fiyat"].ToString();
                    happy = "1";
                }
                if (procedureIci == "0.5")
                {
                    urunFiyatBilgi = Dil.MetinCevir("SATIŞ FİYATI : ") + Convert.ToString((Convert.ToDouble(dr["fiyat"]) / 2).ToString("#,##0.00")) + " TL";
                    satisFiyat = (Convert.ToDouble(dr["fiyat"]) / 2).ToString();
                    
                    happy = "1";
                }
                if (procedureIci == "1.5")
                {
                    urunFiyatBilgi = Dil.MetinCevir("SATIŞ FİYATI : ") + Convert.ToString((Convert.ToDouble(dr["fiyat"]) * 1.5).ToString("#,##0.00")) + " TL";
                    satisFiyat = (Convert.ToDouble(dr["fiyat"]) * 1.5).ToString();
                  
                    happy = "1";
                }
                if (procedureIci == "2")
                {
                    urunFiyatBilgi = Dil.MetinCevir("SATIŞ FİYATI : ") + Convert.ToString((Convert.ToDouble(dr["fiyat"]) * 2).ToString("#,##0.00")) + " TL";
                    satisFiyat = (Convert.ToDouble(dr["fiyat"]) * 2).ToString();
                    
                    happy = "1";
                }

            }
            else
            {
                happy = "0";
            }
            sqlCon.Close();
            #endregion
            #region SEÇİLEN ÜRÜNÜN ADINI VE EĞER HAPPY HOUR' A DAHİL DEĞİLSE ÜRÜN TANIMLAMADAKİ SATIŞ FİYATINI GETİR
            sqlCon.Open();
            sqlCmd.CommandText = "select stk_krt_ad as ad,stk_krt_satis_fiyat_1 as fiyat "+
                "from stk_krt_tbl where stk_krt_id='" + urunId + "'";
            dr = sqlCmd.ExecuteReader();
            if (dr.Read())
            {
                if (happy == "0")
                {
                    urunFiyatBilgi = Dil.MetinCevir("SATIS_FIYATI_:") + Convert.ToString(Convert.ToDouble(dr["fiyat"]).ToString("#,##0.00")) + " TL";
                    satisFiyat = dr["fiyat"].ToString();
                }
                if (artiDurum == "0")
                {
                    tempUrunId = urunId;
                }
                else
                {
                    tempUrunId = "1";//KARIŞIK ÜRÜNÜN İD DEĞERİ 1 OLACAK
                }
                urunAd = dr["ad"].ToString();

           //     txtSatisFiyat.Text = satisFiyat;
            }
            sqlCon.Close();
            #endregion
            txtBarkod.Focus();
        }

        private void GonderilmiseEkle()
        {
            //string gonderimdurum = baglanti.SqlSonucu("select sip_temp_durum from sip_temp_tbl where sip_temp_adisyon_no='"+frmAnaForm.adisyonNo+"'");
            //if (gonderimdurum=="1")
            //{
            //    baglanti.sqlCumlesiYolla("update sip_temp_tbl set sip_temp_durum='0' where ");
            //}
        }

        private void UrunEkle(string eklenen)
        {
            //GonderilmiseEkle();
            if (miktar == "")
            {
                miktar = "0";
            }
            else
            {
                miktar = miktar;
            }
            int adeti = Convert.ToInt32(miktar);//txtAdet.Text);
            if (adeti < 1)
            {
                MessageBox.Show(Dil.MetinCevir("LUTFEN_ADET_BILGISI_GIRINIZ"));
            }
            else
            {


                string sip_temp_id = "";
                if (frmAnaForm.anamiktar != "")
                {
                    miktar = frmAnaForm.anamiktar;
                }
                else
                {

                }
                Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
                double deger1;
                double deger2;
                double ekleme;
                deger = "1";
                if (procedureIci == "")
                {
                    deger1 = 1;
                    deger2 = Convert.ToDouble(eklenen);
                    ekleme = deger1;
                    //miktar = eklenen;
                    eklenen = ekleme.ToString();
                    deger = deger1.ToString();

                }
                if (procedureIci == "0.5")
                {
                    deger1 = 0.5;
                    deger2 = Convert.ToDouble(eklenen);
                    ekleme = deger1;
                    //miktar = eklenen;
                    eklenen = ekleme.ToString();
                    deger = deger1.ToString();

                }
                if (procedureIci == "1")
                {
                    deger1 = 1;
                    deger2 = Convert.ToDouble(eklenen);
                    ekleme = deger1;
                    //miktar = eklenen;
                    eklenen = ekleme.ToString();
                    deger = deger1.ToString();

                }
                if (procedureIci == "1.5")
                {
                    deger1 = 1.5;
                    deger2 = Convert.ToDouble(eklenen);
                    ekleme = deger1;
                    //miktar = eklenen;
                    eklenen = ekleme.ToString();
                    deger = deger1.ToString();

                }
                if (procedureIci == "2")
                {
                    deger1 = 2;
                    deger2 = Convert.ToDouble(eklenen);
                    ekleme = deger1;
                    //miktar = eklenen;
                    eklenen = ekleme.ToString();
                    deger = deger1.ToString();

                }
                //////////try
                //////////{
                //////////    if (Convert.ToInt16(procedureIci) > 2)
                //////////    {
                //////////        string dd = procedureIci;
                //////////        deger1 = Convert.ToDouble(dd);
                //////////        deger2 = Convert.ToDouble(eklenen);
                //////////        ekleme = deger1 * deger2;
                //////////        //miktar = eklenen;
                //////////        eklenen = ekleme.ToString();
                //////////        deger = deger1.ToString();

                //////////    }
                //////////}
                //////////catch
                //////////{

                //////////}
                if (eklenen.Length > 0)
                {
                    kacAdet = eklenen;
                }
                else
                    kacAdet = "1";

                if (frmAnaForm.adisyonNo != "0")
                {
                    #region MASA AÇIK İSE sip_temp_tbl' YE KAYIT EKLE
                    UrunBilgiGetir();
                    //double tutar = Convert.ToDouble(satisFiyat) * Convert.ToDouble(kacAdet);
                      
                    if (txtfiyatbelirt.Deger != "0")
                    {
                        tutar=Convert.ToDouble(txtfiyatbelirt.Deger);
                        sip_temp_sira = "1";
                    }
                    else
                    {
                       tutar = Convert.ToDouble(txtSatisFiyat.Text);
                       sip_temp_sira = "0";

                    }


                  //*Convert.ToDouble(miktar);
                    #region sip_temp_tbl TABLOSUNA KAYIT
                    baglanti.SipTempTblInsert(frmAnaForm.adisyonNo, tempUrunId, miktar, tutar.ToString(), "0", "0", kategoriId, "0", "0", aktifKullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), kampanya, kampanyasizTutar, porsiyondur, deger, sip_temp_sira);
                    #region GİRİLEN KAYIDIN sip_temp_id DEĞERİNİ BUL
                    //sip_temp_id =baglanti.son_id("sip_temp_tbl","sip_temp_id");
                    sip_temp_id = baglanti.son_id("sip_temp_tbl where sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "' and sip_temp_stk_krt_id='" + tempUrunId + "'", "sip_temp_id");
                    #endregion
                    #region sip_temp_menu_tbl TABLOSUNA KAYIT
                    if (lblMenu.Text == "1")
                    {
                        baglanti.SipTempMenuTblInsert(tempUrunId, sip_temp_id, frmAnaForm.adisyonNo, aktifKullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    }
                    #endregion
                    #region İNDİRİM KAMPANYASI VAR İSE SİP_TEMP_KMP_TBL TABLOSUNA YAZ
                    if (kampanya == "1")
                    {
                        baglanti.SipTempKmpTblInsert(sip_temp_id, frmAnaForm.adisyonNo, tempUrunId, "1", "0", "0", "0", aktifKullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0");
                    }
                    #endregion
                    #region SEÇİLEN ÜRÜN İÇİN TANIMLANMIŞ ZORUNLU EK MALZEME (KAMPANYA) VAR MI???
                    ZorunluEkMalzemeVarMi(tempUrunId, sip_temp_id);
                    #endregion
                    #endregion

                  
                    #region YENİ TUTAR İÇİN sip_detay_tbl GÜNCELLE
                    SipDetayUpdate(tutar2.ToString());

                    MasaUrunDoldur();
                    #endregion
                    #endregion
                }
                else
                {
                    //baglanti.AdisyonAc(frmAnaForm.aktifMasaId,frmAnaForm.kullaniciId,DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),"","0","0","0","0","d",frmAnaForm.kuver,"0","0","0","0");
                    baglanti.AdisyonAc(frmAnaForm.aktifMasaId, aktifKullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "", "0", "0", "0", "0", "d", frmAnaForm.kuver, "0", "0", "0", "0");
                    if (artiDurum == "0")
                        UrunEkle(kacAdet);
                    else
                        UrunEkle_Tabak(kacAdet);
                }
                procedureIci = "1";
                txtAdet.Deger = "1";
                porsiyondur = "0";
                deger = "1";
                UrunOzellikAcilacakMi(tempUrunId, sip_temp_id, kategoriId);
                frmAnaForm.anamiktar = "";
                frmAnaForm.barkodGram = "";
            }
            txtfiyatbelirt.Deger = "0";
        }

        private void UrunOzellikAcilacakMi(string ozellikurunid, string uruntempid, string kategorisiId)
        {
            try
            {
                string islemkontrolno, urunadi = "";
                int sirasi = 0;
                if (sqlCon.State == ConnectionState.Open)
                {
                    sqlCon.Close();
                }
                sqlCon.Open();
                sqlCom.CommandText = "select stk_krt_ad,stk_krt_ozellik_acilsin from stk_krt_tbl where stk_krt_id='" + ozellikurunid + "'";
                SqlDataReader drozellik = sqlCom.ExecuteReader();
                if (drozellik.Read())
                {
                    islemkontrolno = drozellik["stk_krt_ozellik_acilsin"].ToString();
                    urunadi = drozellik["stk_krt_ad"].ToString();
                    if (islemkontrolno == "1")
                    {
                        frmEkOzellik.stk_krt_id = ozellikurunid;
                        frmEkOzellik.sip_temp_id = uruntempid;
                        frmEkOzellik.kategori_id = kategorisiId;
                        frmEkOzellik.kullaniciId = frmAnaForm.kullaniciId;
                        frmEkOzellik.islemTip = "2";
                        frmEkOzellik frm = new frmEkOzellik();
                        frm.lblUrunAd.Text = "";//listUrun.SelectedItems[0].SubItems[1].Text;
                        frm.ShowDialog();
                        MasaUrunDoldur();
                    }
                }
            }
            catch { }
        }

        private void UrunAl(object sender, System.EventArgs e)
        {
            if (txtAdet.Deger == "" || txtAdet.Deger == "0")
                txtAdet.Deger = "1";
            


            miktar = txtAdet.Deger;
            if (miktar == "")
            {
                miktar = "1";
            }
            else
            {
                miktar = miktar;
            }
            urunId = ((Control)sender).Name.ToString();
            string urunFiyati = "0";
            lblMenu.Text = "0";
            #region My sql ile data bulma

            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select stk_krt_satis_fiyat_1,stk_krt_satis_tur,stk_krt_ad,stk_krt_menu from stk_krt_tbl " +
                "where stk_krt_id='" + urunId + "'";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            if (dr.Read())
            {
                urunFiyati = dr["stk_krt_satis_fiyat_1"].ToString();
                lblMenu.Text = dr["stk_krt_menu"].ToString();
                urunAd = dr["stk_krt_ad"].ToString();
                if (dr["stk_krt_satis_tur"].ToString() == "0")//STK_KRT_TBL TABLOSUNDA SATIŞ TÜR="0" İSE ADET, "1" İSE GRAMAJ
                {
                    if (ekleme == "1")
                    {
                        frmAnaForm.barkodGram = procedureIci;
                        miktar = procedureIci;
                    }
                    else
                    {
                        frmAnaForm.barkodGram = "1";
                    }
                    if (txtAdet.Deger!= "0")
                    {
                        if (miktar == "")
                        {
                            miktar = "1";
                        }
                        else
                        { 
                        }
                        if ((procedureIci == "") || (procedureIci==null))
                        {
                            procedureIci = "1";
                        }
                        else
                        {

                        }
                        double d1 = Convert.ToDouble(txtAdet.Deger);
                        miktar = procedureIci;
                        //int d2 = Convert.ToInt32(miktar);
                        double d2 = Convert.ToDouble(miktar);
                        double sonuc = d1 * d2;
                        frmAnaForm.barkodGram = d2.ToString(); //sonuc.ToString();//sonuc.ToString();
                    }
                    miktar = txtAdet.Deger;
                    txtAdet.Deger = "0";

                }

                else
                {
                    frmGramajGiris frm = new frmGramajGiris();
                    frm.ShowDialog();
                }
                if (frmAnaForm.barkodGram != "")
                {
                    happy = "0";
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCmd.CommandText = "select tbl_happy_hour_alt_urun_tutar as fiyat from tbl_happy_hour_ust,tbl_happy_hour_alt " +
                        "where tbl_happy_hour_ust_id=tbl_happy_hour_alt_ust_id " +
                        //"and '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'>=tbl_happy_hour_bas  " +
                        //"and '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'<=tbl_happy_hour_bit " +
                        "and ( getdate() between tbl_happy_hour_bas and tbl_happy_hour_bit )" +
                        "and (" +
                        "convert(datetime,str(datepart(hour,getdate()),2) + ':' + str(datepart(minute,getdate()),2) + ':' + str(datepart(second,getdate()),2))" +
                        " between " +
                        "convert(datetime,str(datepart(hour,tbl_happy_hour_bas),2) + ':' + str(datepart(minute,tbl_happy_hour_bas),2) + ':' + str(datepart(second,tbl_happy_hour_bas),2))" +
                        " and " +
                        "convert(datetime,str(datepart(hour,tbl_happy_hour_bit),2) + ':' + str(datepart(minute,tbl_happy_hour_bit),2) + ':' + str(datepart(second,tbl_happy_hour_bit),2)))" +
                        "and tbl_happy_hour_ust_durum='1' and substring(tbl_happy_hour_alt_islem_tip,1,1)='1' " +
                        "and tbl_happy_hour_alt_urun_id='" + urunId + "'";
                    dr = sqlCmd.ExecuteReader();
                    if (dr.Read())
                    {
                        satisFiyat = Convert.ToString(Convert.ToDouble(dr["fiyat"]) * Convert.ToDouble(frmAnaForm.barkodGram) * Convert.ToDouble(miktar));
                        happy = "1";
                        kampanya = "1";

                    }
                    else
                    {
                        happy = "0";
                        kampanya = "0";
                    }
                    sqlCon.Close();
                    if (happy == "0")
                    {
                        satisFiyat = Convert.ToString(Convert.ToDouble(urunFiyati) * Convert.ToDouble(frmAnaForm.barkodGram) * Convert.ToDouble(miktar));
                        kampanyasizTutar = satisFiyat;
                    }
                    else
                    {
                        kampanyasizTutar = Convert.ToString(Convert.ToDouble(urunFiyati) * Convert.ToDouble(frmAnaForm.barkodGram) * Convert.ToDouble(miktar));
                    }
                    //////satisfiyat1 = satisFiyat;
                    txtSatisFiyat.Text = satisFiyat;
                    
                    tempUrunId = urunId;
                    if (artiDurum == "0")
                    {
                        procedureIci = frmAnaForm.barkodGram;
                        UrunEkle(frmAnaForm.barkodGram);
                       
                    }
                    else
                    {
                        UrunEkle_Tabak(frmAnaForm.barkodGram);
                    }
                    ekleme = "0";
                    miktar = "1";
                }

            }
            #endregion
            txtBarkod.Focus();
            if (frmAnaForm.AcikMi == "1")
            {

                sqlCon.Close();
                sqlCon.Open();

                sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@1 WHERE sip_detay_adisyon_no=@3";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = "0";
                sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                if (sqlCom.ExecuteNonQuery() < 1)
                {
                    sqlCon.Close();
                }
                else
                {
                    sqlCon.Close();
                }
            }

            txtAdet.Deger = "";
        }


        private void UrunEkle_Tabak(string eklenen)
        {            
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            if (deger == "")
            {
                deger = "1";
            }
            
            if (eklenen.Length > 0)
            {
                kacAdet = eklenen;
            }
            else
            {
                kacAdet = "1";
            }
            if (frmAnaForm.adisyonNo != "0")
            {
                #region MASA AÇIK İSE sip_temp_tbl' YE KAYIT EKLE
                UrunBilgiGetir();
                
                //satisFiyat = Convert.ToString(Convert.ToDouble(satisfiyat) * Convert.ToDouble(kacadet));
                double tutar = Convert.ToDouble(satisFiyat) * Convert.ToDouble(kacAdet);
                try
                {
                    if (sip_temp_id == ""||sip_temp_id==null)
                    {
                        #region sip_temp_tbl TABLOSUNA KAYIT
                        baglanti.SipTempTblInsert(frmAnaForm.adisyonNo, tempUrunId, "1", "0", "0", "0", kategoriId, "0", "0", aktifKullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), kampanya, kampanyasizTutar, porsiyondur, deger, sip_temp_sira);
                        #endregion
                        #region GİRİLEN KAYIDIN sip_temp_id DEĞERİNİ BUL
                        //sip_temp_id = baglanti.son_id("sip_temp_tbl", "sip_temp_id");
                        sip_temp_id = baglanti.son_id("sip_temp_tbl where sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "' and sip_temp_stk_krt_id='" + tempUrunId + "'", "sip_temp_id");
                        #endregion
                    }
                    #region burada sip_temp_tabloya atma işlemi yapılıyor çünkü detaya bakılacak
                    #region sip_temp_tbl TABLOSUNA KAYIT
                    baglanti.SipTempTblInsert(frmAnaForm.adisyonNo, urunId, kacAdet, tutar.ToString(), "0", "0", "0", "1", sip_temp_id, aktifKullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), kampanya, kampanyasizTutar, porsiyondur, deger, sip_temp_sira);
                    #endregion
                    #endregion

                    #region sip_temp_alt_tbl TABLOSUNA DETAY EKLEMESİ YAPILIYOR. (TABAK OLUŞTURULUNCA)
                    baglanti.AltSipTempTblInsert(sip_temp_id, urunId, urunAd, kacAdet, tutar.ToString(), "0", frmAnaForm.adisyonNo);

                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCmd.CommandText = "UPDATE sip_temp_tbl " +
                        "SET sip_temp_tutar=sip_temp_tutar+" + tutar.ToString() + " where sip_temp_id='" + sip_temp_id + "'";
                    sqlCmd.ExecuteNonQuery();
                    sqlCon.Close();
                    MasaUrunDoldur();

                    #endregion

                }
                catch
                {
                    sqlCon.Close();
                }
                #region YENİ TUTAR İÇİN sip_detay_tbl GÜNCELLE
                SipDetayUpdate(tutar2.ToString());
                #endregion
                #endregion
            }
            else
            {
                //baglanti.AdisyonAc(frmAnaForm.aktifMasaId, frmAnaForm.kullaniciId,DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "", "0", "0", "0", "0", "d", frmAnaForm.kuver, "0", "0","0","0");
                baglanti.AdisyonAc(frmAnaForm.aktifMasaId,aktifKullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "", "0", "0", "0", "0", "d", frmAnaForm.kuver, "0", "0", "0", "0");
                if (artiDurum == "0")
                    UrunEkle(kacAdet);
                else
                    UrunEkle_Tabak(kacAdet);
            }
            procedureIci = "1";
            txtAdet.Deger = "1";
            porsiyondur = "0";
            deger = "1";
            txtBarkod.Focus();
            
        }
        private void UrunIdAl(object sender, System.EventArgs e)
        {
            urunId = ((Control)sender).Name.ToString();
            #region var olan
            if (ekleme == "1")
            {
                if (txtAdet.Deger!= "0")//if (txtAdet.Text.Length > 0)
                {
                    if (artiDurum == "0")
                    {
                        UrunEkle(txtAdet.Text);
                    }
                    else
                    {
                        UrunEkle_Tabak(txtAdet.Text);
                    }
                }
                else
                {
                    if (artiDurum == "0")
                    {
                        UrunEkle(procedureIci);
                    }
                    else
                    {
                        UrunEkle_Tabak(procedureIci);

                    }
                }
                lblAdet.Text = "";
                ekleme = "0";
            }
            else
            {
                if (txtAdet.Deger!= "0")//if (txtAdet.Text.Length > 0)
                {
                    if (artiDurum == "0")
                    {
                        procedureIci = "1";
                        UrunEkle(txtAdet.Text);
                    }
                    else
                    {
                        procedureIci = "1";
                        UrunEkle_Tabak(txtAdet.Text);
                    }
                }
                else
                {
                    if (artiDurum == "0")
                    {
                        procedureIci = "1";
                        UrunEkle(procedureIci);
                    }
                    else
                    {
                        procedureIci = "1";
                        UrunEkle_Tabak(procedureIci);
                    }
                }
                lblAdet.Text = "";
                ekleme = "0";

            }
            #endregion
            txtAdet.Deger = "0";
            txtBarkod.Focus();
        }

        private void SipDetayUpdate(string tutar)
        {
            //try
            //{
            string tutar_esle = "";
            sqlCon.Close();
            sqlCon.Open();
           
            sqlCmd.CommandText = " SELECT SUM(sip_temp_tutar) AS EXPR1 FROM dbo.sip_temp_tbl " +
                " WHERE sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "' GROUP BY sip_temp_adisyon_no";
            SqlDataReader ss = sqlCmd.ExecuteReader();
            if (ss.Read())
            {
                tutar_esle = ss[0].ToString();
            }
            else
            {
                tutar_esle = "0";
            }
            ss.Close();
            sqlCon.Close();



                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "UPDATE sip_detay_tbl SET sip_detay_tutar='"+tutar_esle+"' "+
                    "WHERE sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
                if (sqlCmd.ExecuteNonQuery() < 1)
                {
                    MessageBox.Show(Dil.MetinCevir("KAYIT İŞLEMİ GERÇEKLEŞMEDİ!"), "HATA : update sip_detay_tbl",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                }
                sqlCon.Close();
                txtBarkod.Focus();
            //}
            //catch 
            //{
            //    sqlCon.Close();
            //}
        }

        private void btnArti_Click(object sender, EventArgs e)
        {
            miktar = "1";
           // string sip_temp_id = "";
            //deger = "1";
            if (artiDurum == "0")
            {
                artiDurum = "1";
                btnArti.BackColor = System.Drawing.Color.FromArgb(64,64,64);
                sip_temp_id = "";
            }
            else
            {
                artiDurum = "0";
                btnArti.BackColor = System.Drawing.Color.FromArgb(192,0,0);
                sip_temp_id = "";
            }
           // procedureIci = "1";
           // deger = "1";
            txtBarkod.Focus();
            sip_temp_id = "";
        }

        private void btnYarimPor_Click(object sender, EventArgs e)
        {
            if (artiDurum == "0")
            {
                porsiyondur = "1";
                ekleme = "1";
                procedureIci = "0.5";

            }
            else
            {
                ekleme = "1";
                procedureIci = "0.5";
            }
            lblAdet.Text = "";
            txtBarkod.Focus();
        }

        private void pnAdet_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAdet_Click(object sender, EventArgs e)
        {
           // pnAdet.Location = new Point(542,51);
            pnAdet.Size = new Size(392,242);
            pnAdet.Visible = true;
            label2.Visible = false;
            txtBarkod.Visible = false;
            txtAdet.Deger = "";

        }

        private void pnKlavye_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            pnAdet.Visible = false;
            txtBarkod.Focus();
            txtAdet.Deger = "1";
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            deger1 = "1";
            txtAdet.Deger = txtAdet.Deger + deger1;
            
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            deger1 = "2";
            txtAdet.Deger = txtAdet.Deger + deger1;
            txtBarkod.Focus();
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

        private void btnBirPor_Click(object sender, EventArgs e)
        {
            if (artiDurum == "0")
            {
                ekleme = "1";
                procedureIci = "1";
            }
            else
            {
                ekleme = "1";
                procedureIci = "1";
            }
            lblAdet.Text = "";
            txtBarkod.Focus();
            
        }

        private void btnBirBucukPor_Click(object sender, EventArgs e)
        {
            if (artiDurum == "0")
            {
                porsiyondur = "1";
                ekleme = "1";
                procedureIci = "1.5";
            }
            else
            {
                ekleme = "1";
                procedureIci = "1.5";
            }
            lblAdet.Text = "";
            txtBarkod.Focus();
        }

        private void btnDublePor_Click(object sender, EventArgs e)
        {
            if (artiDurum == "0")
            {
                porsiyondur = "1";
                ekleme = "1";
                procedureIci = "2";
            }
            else
            {
                ekleme = "1";
                procedureIci = "2";
            }
            lblAdet.Text = "";
            txtBarkod.Focus();
        }

        private void btnOzellik_Click(object sender, EventArgs e)
        {
            if (listMasaUrun.SelectedItems.Count == 0)
            {
                MessageBox.Show(Dil.MetinCevir("URUN_SECMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            frmEkOzellik.stk_krt_id = listMasaUrun.SelectedItems[0].SubItems[7].Text;
            frmEkOzellik.sip_temp_id = listMasaUrun.SelectedItems[0].SubItems[0].Text;
            frmEkOzellik.kategori_id = listMasaUrun.SelectedItems[0].SubItems[8].Text;
            frmEkOzellik.kullaniciId = aktifKullaniciId;
            frmEkOzellik.islemTip = "1";
            frmEkOzellik frm = new frmEkOzellik();
            frm.lblUrunAd.Text = listMasaUrun.SelectedItems[0].SubItems[1].Text;
            frm.ShowDialog();
            MasaUrunDoldur();
            txtBarkod.Focus();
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
        public static string IadeninMiktar, IadeninTutari ,soniade,sontutar= "";
        private void btnSil_Click(object sender, EventArgs e)
        {
            //listMasaUrun.Refresh();
            indirimvarmi();
            if (indirimtutarivar > 0)
            {
                indirimiptal();
            }
            durum = durum;
            try
            {
                if (durum == "1")
                {
                    MessageBox.Show(Dil.MetinCevir("URUN_GONDERILDIGINDEN_SILINEMEZ"), "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }
            catch
            {
               // MessageBox.Show("Bilgi");
            }
            #region SEÇİLİ ÜRÜNÜN SİLİNMESİ İŞLEMİ
            if (ustSecildi == true) //(listUrun.SelectedItems.Count > 0)
            {
                //baglanti.SipIptalTblInsert(frmAnaForm.adisyonNo, listMasaUrun.SelectedItems[0].SubItems[6].Text, listMasaUrun.SelectedItems[0].SubItems[2].Text, listMasaUrun.SelectedItems[0].SubItems[3].Text, listMasaUrun.SelectedItems[0].SubItems[0].Text, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0");
                //baglanti.SipIptalTblInsertAdetli(frmAnaForm.adisyonNo, listMasaUrun.SelectedItems[0].SubItems[7].Text, (Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[3].Text)).ToString(), listMasaUrun.SelectedItems[0].SubItems[4].Text, listMasaUrun.SelectedItems[0].SubItems[0].Text, aktifKullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0");
             //   if (Convert.ToDouble((Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[3].Text)).ToString()) > 1)
                if ( Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[3].Text) > 1)
                {
                    int seciliOlan = listMasaUrun.SelectedItems[0].Index;
                    frmIadeAdet frm = new frmIadeAdet();
                    frmIadeAdet.orjinaadetlisi = (1 * Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[3].Text)).ToString();
                    frmIadeAdet.gonderen = "4";
                    frm.ShowDialog();
                    IadeninMiktar = frmIadeAdet.adetlisi;
                    //IadeninMiktar = "5";
                    //listUrun.SelectedItems[0] = seciliOlan;
                    listMasaUrun.Items[seciliOlan].Selected = true;
                    soniade =Convert.ToString (Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[2].Text) * (Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[3].Text)- Convert.ToDecimal(IadeninMiktar)));

                    sontutar = baglanti.SqlSonucu("select  (cast(stk_krt_satis_fiyat_1 as float)*" + soniade + ") from stk_krt_tbl where stk_krt_id='" + listMasaUrun.SelectedItems[0].SubItems[7].Text + "'");
                    IadeninTutari = Convert.ToString(Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[4].Text) - Convert.ToDecimal(sontutar));
                    //baglanti.SipIadeTblInsertAdetli(frmAnaForm.adisyonNo, listUrun.SelectedItems[0].SubItems[7].Text, listUrun.SelectedItems[0].SubItems[3].Text, listUrun.SelectedItems[0].SubItems[4].Text, listUrun.SelectedItems[0].SubItems[0].Text, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "1", IadeninMiktar, IadeninTutari);
                    baglanti.SipIptalTblInsertAdetli(frmAnaForm.adisyonNo, listMasaUrun.SelectedItems[0].SubItems[7].Text, (Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[3].Text)).ToString(), listMasaUrun.SelectedItems[0].SubItems[4].Text, listMasaUrun.SelectedItems[0].SubItems[0].Text, aktifKullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0",IadeninMiktar,IadeninTutari);
                }
                else if (Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[3].Text)<= 1)
                {
                    IadeninMiktar = "1";
                    baglanti.SipIptalTblInsert(frmAnaForm.adisyonNo, listMasaUrun.SelectedItems[0].SubItems[7].Text, (Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[3].Text)).ToString(), listMasaUrun.SelectedItems[0].SubItems[4].Text, listMasaUrun.SelectedItems[0].SubItems[0].Text, aktifKullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0");
                }
                if (listMasaUrun.SelectedItems[0].SubItems[8].Text == "1")//KARIŞIK İSE
                {
                    string sip_temp_id = listMasaUrun.SelectedItems[0].SubItems[0].Text;// KARIŞIK ÜRÜNÜN sip_temp_id değeri
                    for (int y = 0; y < listTabak.Items.Count; y++)
                    {
                        //baglanti.SipIptalAltTblInsert(frmAnaForm.adisyonNo, listTabak.Items[y].SubItems[4].Text, listTabak.Items[y].SubItems[2].Text, listTabak.Items[y].SubItems[3].Text, listTabak.Items[y].SubItems[0].Text, sip_temp_id, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0");
                        baglanti.SipIptalAltTblInsert(frmAnaForm.adisyonNo, listTabak.Items[y].SubItems[4].Text, listTabak.Items[y].SubItems[2].Text, listTabak.Items[y].SubItems[3].Text, listTabak.Items[y].SubItems[0].Text, sip_temp_id, aktifKullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0");
                    }
                    
                        baglanti.sqlCumlesiYolla("delete from sip_temp_tbl where sip_temp_alt_id='" + sip_temp_id + "'");
                    
                    TabakDoldur(sip_temp_id);
                    listMasaUrun_Click(sender, e);
                    listMasaUrun_SelectedIndexChanged(sender, e);
                }
              ///  if (Convert.ToDouble((Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[3].Text)).ToString()) > 1)

                if (Convert.ToDouble(IadeninMiktar) != Convert.ToDouble(listMasaUrun.SelectedItems[0].SubItems[3].Text))
                
                {

                   // baglanti.sqlCumlesiYolla("update sip_temp_tbl set sip_temp_miktar=(" + (Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[3].Text)).ToString() + "-" + IadeninMiktar + "),sip_temp_tutar=(" + listMasaUrun.SelectedItems[0].SubItems[4].Text.Replace(",", "") + "-" + IadeninTutari.Replace(",", "") + ") where sip_temp_id='" + listMasaUrun.SelectedItems[0].SubItems[0].Text + "'");
                    baglanti.sqlCumlesiYolla("update sip_temp_tbl set sip_temp_miktar=(" + Convert.ToString( Convert.ToDecimal(listMasaUrun.SelectedItems[0].SubItems[3].Text) - Convert.ToDecimal(IadeninMiktar)) + "),sip_temp_tutar=(" +  sontutar.Replace(",", "") + ") where sip_temp_id='" + listMasaUrun.SelectedItems[0].SubItems[0].Text + "'");

                }
                else
                {
                    baglanti.sqlCumlesiYolla("delete from sip_temp_tbl where sip_temp_id='" + listMasaUrun.SelectedItems[0].SubItems[0].Text + "'");
                }
                MasaUrunDoldur();
                SipDetayUpdate(tutar2.ToString());
                listMasaUrun_Click(sender, e);
                
            }
            else if (altSecildi == true) //(listTabak.SelectedItems.Count > 0)
            {
                frmHataMesaji frm = new frmHataMesaji();
                frm.lblsatir1.Text = Dil.MetinCevir("KARISIK_URUNUN_ALT_URUNLERINI_SILEMEZSINIZ");
                frm.lblsatir2.Text = Dil.MetinCevir("LUTFEN UST TARAFTAKI LISTEDEN");
                frm.lblsatir3.Text = Dil.MetinCevir("KARISIK_URUNUN_KENDISINI_SILINIZ");
                frm.btnKapat.Visible = true;
                frm.btnNo.Visible = false;
                frm.btnYes.Visible = false;
                frm.ShowDialog();
                ////string sip_temp_id = secilenUstKayitId;//listUrun.SelectedItems[0].SubItems[0].Text;// KARIŞIK ÜRÜNÜN sip_temp_id değeri
                //////baglanti.SipIptalAltTblInsert(frmAnaForm.adisyonNo, listTabak.SelectedItems[0].SubItems[4].Text, listTabak.SelectedItems[0].SubItems[2].Text, listTabak.SelectedItems[0].SubItems[3].Text, listTabak.SelectedItems[0].SubItems[0].Text, sip_temp_id, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0");
                ////baglanti.SipIptalAltTblInsert(frmAnaForm.adisyonNo, listTabak.SelectedItems[0].SubItems[4].Text, listTabak.SelectedItems[0].SubItems[2].Text, listTabak.SelectedItems[0].SubItems[3].Text, listTabak.SelectedItems[0].SubItems[0].Text, sip_temp_id, aktifKullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0");
                ////double iptalTutar = Convert.ToDouble(listTabak.SelectedItems[0].SubItems[3].Text);
                ////sipTempTutarUpdate(sip_temp_id, iptalTutar);                
                ////TabakDoldur(sip_temp_id);
                ////listMasaUrun_Click(sender, e);
            }
            
            SipDetayUpdate(tutar2.ToString());
            //if (listMasaUrun.SelectedItems.Count > 0)
            //{
            //    if (listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].SubItems[5].Text.Trim() == "0")
            //    {
            //        try
            //        {
            //            string secilen_id = listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].SubItems[0].Text;
            //            baglanti.SipIptalTblInsert(frmAnaForm.adisyonNo, listMasaUrun.SelectedItems[0].SubItems[6].Text, listMasaUrun.SelectedItems[0].SubItems[2].Text, listMasaUrun.SelectedItems[0].SubItems[3].Text, listMasaUrun.SelectedItems[0].SubItems[0].Text, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0");
            //            sqlCon.Close();
            //            sqlCon.Open();
            //            sqlCmd.CommandText = "delete from sip_temp_tbl where sip_temp_id='" + secilen_id + "'";
            //            if (sqlCmd.ExecuteNonQuery() < 1)
            //            {
            //                sqlCon.Close();
            //            }
            //            else
            //            {
            //                if (listMasaUrun.SelectedItems[0].SubItems[6].Text == "1")//KARIŞIK İSE
            //                {
            //                    string sip_temp_id = listMasaUrun.SelectedItems[0].SubItems[0].Text;// KARIŞIK ÜRÜNÜN sip_temp_id değeri
            //                    DataTable altTbl = baglanti.TabloyaCek("select sip_temp_alt_id," +
            //                     "sip_temp_alt_stk_krt_id,sip_temp_alt_miktar,sip_temp_alt_tutar from sip_temp_alt_tbl " +
            //                     "where sip_temp_alt_ust_id='" + sip_temp_id + "'");
            //                    for (int y = 0; y < altTbl.Rows.Count; y++)
            //                    {
            //                        baglanti.SipIptalAltTblInsert(frmAnaForm.adisyonNo, altTbl.Rows[y]["sip_temp_alt_stk_krt_id"].ToString(), altTbl.Rows[y]["sip_temp_alt_miktar"].ToString(), altTbl.Rows[y]["sip_temp_alt_tutar"].ToString(), altTbl.Rows[y]["sip_temp_alt_id"].ToString(), sip_temp_id, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0");
            //                    }

            //                }

            //                MasaUrunDoldur();
            //                SipDetayUpdate(tutar2.ToString());
            //                listTabak.Items.Clear();
            //            }
            //        }

            //        catch
            //        {
            //            sqlCon.Close();
            //        }

            //    }
            //    else
            //    {
            //        MessageBox.Show("SİLME İŞLEMİ GÖNDERİLMİŞ ÜRÜNLERDE YAPILAMAZ.", Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
            //    }
            //}
            //else
            //{
            //    MessageBox.Show("SİLME İŞLEMİ YAPABİLMEK İÇİN LİSTEDEN ÜRÜN SEÇİNİZ.", Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
            //}
            #endregion
            MasaUrunDoldur();
            txtAdet.Deger = "1";
           // listMasaUrun_Click(sender, e);
            txtBarkod.Focus();
        }

        private void sipTempTutarUpdate(string sip_temp_id, double iadeTutar)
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
            txtBarkod.Focus();
        }

        private void listMasaUrun_Click(object sender, EventArgs e)
        {

          

            if (listMasaUrun.SelectedItems.Count > 0)
            {
              
                  
                    if (listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].Checked)
                        listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].Checked = false;
                    else
                        listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].Checked = true;

                string secilen_id = listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].SubItems[0].Text;
                string secilen_stk_id = listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].SubItems[7].Text;
                TabakDoldur(secilen_id);
                //if (secilen_stk_id == "1")
                //{
                //    listMasaUrun.Size = new Size(393, 129);
                //}
                //else
                //{
                //    listMasaUrun.Size = new Size(393, 231);
                //}
                ustSecildi = true;
                altSecildi = false;
                secilenUstKayitId = secilen_id;
           

               
            }
            else
            {
                //listMasaUrun.Size = new Size(393, 231);
            }
            try
            {
                durum = listMasaUrun.SelectedItems[0].SubItems[6].Text.ToString();
            }
            catch
            {
                //durum = listMasaUrun.SelectedItems[0].SubItems[6].Text.ToString();
            }
            txtBarkod.Focus();
            
        }

        private void listMasaUrun_SelectedIndexChanged(object sender, EventArgs e)
        {
            //listMasaUrun_Click(sender, e);
            //txtBarkod.Focus();
        }

        private void pnUrunler_Paint(object sender, PaintEventArgs e)
        {

        }
        private void yaz()
        {
            KullaniciBul();
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            gonderimtipi = "1";
            yazdirmasekli = "1";
            if (frmAnaForm.gonderimtipi == "1")
            {
                #region yazıcılı gönder

                if (frmAnaForm.yazdirmasekli == "1")
                {
                    #region kategori seçili ise gonder bolumu
                    sqlCon.Close();
                    sqlCon.Open();
                    //SqlCommand mycmd7 = new SqlCommand("select Kategori_Grub,Kategori_Printer,"+
                    //" sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar from "+
                    //"sip_temp_tbl inner join " +
                    //"stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id inner join tbl_kategori_urun " +
                    //"on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on " +
                    //"Kategori_id=tbl_kategori_urun_kat_id where sip_temp_adisyon_no=@1 " +
                    //"and sip_temp_durum=@2 and stk_krt_yazdirilsin='1' group by Kategori_Grub,Kategori_Printer,"+
                    //" sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar", sqlCon);
                    SqlCommand mycmd7 = new SqlCommand("select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id,Kategori_Printer,Kategori_Grub from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id inner join tbl_kategori_urun on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on Kategori_id=tbl_kategori_urun_kat_id where sip_temp_adisyon_no=@1 and sip_temp_durum='0' and stk_krt_yazdirilsin='1' and Kategori_Printer!='' group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id,Kategori_Printer,Kategori_Grub ORDER BY Kategori_Printer", sqlCon);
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
                            kategori = dr7["Kategori_Grub"].ToString();
                            printeradi = dr7["Kategori_Printer"].ToString();
                            if (sonyazici!="")
                            {
                                if (printeradi!=sonyazici)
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
                                    //sonyazici = atananyazici;// printeradi;
                                    printDocument1.PrinterSettings.PrinterName =  atananyazici;
                                    atananyazici = printeradi;
                                    printDocument1.Print();
                                    atananyazici = "";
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
                            sayac++;
                            if (sayac==drc7.Count-1)
                            {
                                sonyazici = printeradi;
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
                                
                                printDocument1.PrinterSettings.PrinterName = atananyazici;// sonyazici;
                                atananyazici = printeradi;
                                printDocument1.Print();
                                atananyazici = "";
                            }
                        }
                        //////printDocument1.Print();

                    }
                    #endregion
                    else
                    {
                        #region kategori seçili değilse bölümü
                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmd8 = new SqlCommand("select stk_krt_yazici from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_durum=@2 and stk_krt_yazdirilsin='1'  group by stk_krt_yazici ", sqlCon);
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

                            foreach (DataRow dr8 in drc8)
                            {
                                kategori = "1";//dr7["Kategori_Grub"].ToString();
                                printeradi = dr8["stk_krt_yazici"].ToString();
                                //printDocument1.PrinterSettings.PrinterName = dr7["Kategori_Printer"].ToString();
                                //e.PageSettings.PrinterSettings.PrinterName="star2";
                                //printPreviewDialog1.ShowDialog(this);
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
                                printDocument1.PrinterSettings.PrinterName = atananyazici;// printeradi;//"SPR1";
                                atananyazici = printeradi;
                                printDocument1.Print();
                            }
                            
                        }
                        #endregion
                    }
                }
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "UPDATE sip_temp_tbl SET sip_temp_durum=@2 WHERE sip_temp_adisyon_no=@1 and sip_temp_durum=@3";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
                sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
                if (sqlCom.ExecuteNonQuery() < 1)
                {
                    MessageBox.Show(Dil.MetinCevir(Dil.MetinCevir("KAYIT İŞLEMİ GERÇEKLEŞMEDİ!-UPDATE sip_temp_tbl")), Dil.MetinCevir("HATA"));
                    sqlCon.Close();
                }
                else
                {

                }
                #endregion
            }
            else if (frmAnaForm.gonderimtipi == "2")
            {
                #region direkt gönder hiç bir işleme bakma bile

                gondergoruntu();
                #endregion
            }
            else if (frmAnaForm.gonderimtipi == "0")
            {
                #region ekrana gonder seceneği
                ekrangonder();
                #endregion
            }
        }
        private void gondergoruntu()
        {
            #region sadece ürünü gönderme  yapıyor gonder seceneği
            sqlCon.Close();
            sqlCon.Open();
            SqlCommand mycmd = new SqlCommand("UPDATE sip_temp_tbl SET sip_temp_durum=@2 WHERE sip_temp_adisyon_no=@1 and sip_temp_durum=@3", sqlCon);
            mycmd.Parameters.Clear();
            mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
            mycmd.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
            if (mycmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show(Dil.MetinCevir("GÖNDERİLECEK ÜRÜN YOK-UPDATE sip_temp_tbl"),Dil.MetinCevir("HATA"));
                sqlCon.Close();
            }
            else
            {
                sqlCon.Close();
                sqlCon.Open();
                mycmd.CommandText = "update sip_temp_alt_tblsip_temp_alt set sip_temp_alt_durum=@1,sip_temp_alt_saat=@3 where sip_temp_alt_adisyon_no=@2 and sip_temp_alt_durum='0'";
                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = "1";//ürün gönderildi demek oluyor
                mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                mycmd.Parameters.Add("@3", SqlDbType.VarChar).Value = DateTime.Now.ToString("HH:ss:mm");
                if (mycmd.ExecuteNonQuery() < 1)
                {
                    sqlCon.Close();
                }
                else
                {
                    sqlCon.Close();

                }

            }

            #endregion
        }
        private void ekrangonder()
        {
            #region ekranagönderme işlemleri yapılıyor
            #region ekranda çıkmayacak olan ürünleri gönderilmiş duruma getiriyor
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "update sip_temp_tbl set sip_temp_durum=@1 from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id where (sip_temp_adisyon_no=@2) and (sip_temp_durum=@3) and (stk_krt_yazdirilsin='1') ";
            sqlCom.Parameters.Clear();
            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = '1';
            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = '0';
            if (sqlCom.ExecuteNonQuery() < 1)
            {
                sqlCon.Close();
            }
            else
            {
                sqlCon.Close();
            }
            #endregion

            sqlCon.Close();
            sqlCon.Open();
            SqlCommand mycmd = new SqlCommand("UPDATE sip_temp_tbl SET sip_temp_durum=@2 WHERE sip_temp_adisyon_no=@1 and sip_temp_durum=@3", sqlCon);
            mycmd.Parameters.Clear();
            mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "2";
            mycmd.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
            if (mycmd.ExecuteNonQuery() < 1)
            {
                sqlCon.Close();
            }
            else
            {
                sqlCon.Close();
                sqlCon.Open();
                mycmd.CommandText = "update sip_temp_alt_tbl set sip_temp_alt_durum=@1,sip_temp_alt_saat=@3 where sip_temp_alt_adisyon_no=@2 and sip_temp_alt_durum='0'";
                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = "1";//ürün gönderildi demek oluyor
                mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                mycmd.Parameters.Add("@3", SqlDbType.VarChar).Value = DateTime.Now.ToString("HH:ss:mm");
                if (mycmd.ExecuteNonQuery() < 1)
                {
                    sqlCon.Close();
                }
                else
                {
                    sqlCon.Close();
                }
            }

            #endregion
        }
        private void KullaniciBul()
        {
            sqlCon.Close();
            sqlCon.Open();
            SqlCommand mycmd = new SqlCommand("select kullanici_ad,masa_ad,sip_detay_kuver_adet from sip_detay_tbl inner join masa_tbl on masa_id=sip_detay_masa_id inner join kullanici on sip_detay_garson_id=kullanici_id where sip_detay_adisyon_no=@1", sqlCon);
            mycmd.Parameters.Clear();
            mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            SqlDataReader mydr = mycmd.ExecuteReader();
            if (mydr.Read())
            {

                garsonAd = mydr.GetString(0).ToString();
                aktifMasaAd = mydr.GetString(1).ToString();
                kuver = mydr.GetString(2).ToString();
                sqlCon.Close();
            }
            else
            {
                //sira=1;
                sqlCon.Close();
            }
        }
        
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            #region old
            //////////////{
            //////////////    sqlCon.Close();
            //////////////    sqlCon.Open();
            //////////////    #region tasarımı çek
            //////////////    sqlCom.CommandText = "select [tbl_adisyon_dizayn_id],[tbl_adisyon_dizayn_tip_id]," +
            //////////////       " [tbl_adisyon_dizayn_1],[tbl_adisyon_dizayn_2],[tbl_adisyon_dizayn_3],[tbl_adisyon_dizayn_4]" +
            //////////////       ",[tbl_adisyon_dizayn_5],[tbl_adisyon_dizayn_6],[tbl_adisyon_dizayn_7],[tbl_adisyon_dizayn_8]" +
            //////////////       ",[tbl_adisyon_dizayn_9],[tbl_adisyon_dizayn_10],[tbl_adisyon_dizayn_11],[tbl_adisyon_dizayn_12]" +
            //////////////       ",[tbl_adisyon_dizayn_13],[tbl_adisyon_dizayn_14],[tbl_adisyon_dizayn_15],[tbl_adisyon_dizayn_16]" +
            //////////////       ",[tbl_adisyon_dizayn_17],[tbl_adisyon_dizayn_18],[tbl_adisyon_dizayn_19],[tbl_adisyon_dizayn_20]" +
            //////////////       ",[tbl_adisyon_dizayn_21],[tbl_adisyon_dizayn_22],[tbl_adisyon_dizayn_23],[tbl_adisyon_dizayn_24]" +
            //////////////       ",[tbl_adisyon_dizayn_25],[tbl_adisyon_dizayn_26],[tbl_adisyon_dizayn_27],[tbl_adisyon_dizayn_28]" +
            //////////////       ",[tbl_adisyon_dizayn_29],[tbl_adisyon_dizayn_30],[tbl_adisyon_dizayn_31],[tbl_adisyon_dizayn_32]" +
            //////////////       ",[tbl_adisyon_dizayn_33],[tbl_adisyon_dizayn_34],[tbl_adisyon_dizayn_35],[tbl_adisyon_dizayn_36]" +
            //////////////       ",[tbl_adisyon_dizayn_37],[tbl_adisyon_dizayn_38],[tbl_adisyon_dizayn_39],[tbl_adisyon_dizayn_40]" +
            //////////////       ",[tbl_adisyon_dizayn_41],[tbl_adisyon_dizayn_42],[tbl_adisyon_dizayn_43],[tbl_adisyon_dizayn_44]" +
            //////////////       ",[tbl_adisyon_dizayn_45],[tbl_adisyon_dizayn_46],[tbl_adisyon_dizayn_47],[tbl_adisyon_dizayn_48]" +
            //////////////       ",[tbl_adisyon_dizayn_49],[tbl_adisyon_dizayn_50],[tbl_adisyon_dizayn_51],[tbl_adisyon_dizayn_52]" +
            //////////////       ",[tbl_adisyon_dizayn_53],[tbl_adisyon_dizayn_54],[tbl_adisyon_dizayn_55],[tbl_adisyon_dizayn_56]" +
            //////////////       ",[tbl_adisyon_dizayn_57],[tbl_adisyon_dizayn_58],[tbl_adisyon_dizayn_59],[tbl_adisyon_dizayn_60]" +
            //////////////       ",[tbl_adisyon_dizayn_61],[tbl_adisyon_dizayn_62],[tbl_adisyon_dizayn_63],[tbl_adisyon_dizayn_64]" +
            //////////////       ",[tbl_adisyon_dizayn_65],[tbl_adisyon_dizayn_66],[tbl_adisyon_dizayn_67],[tbl_adisyon_dizayn_68]" +
            //////////////       ",[tbl_adisyon_dizayn_69],[tbl_adisyon_dizayn_70],[tbl_adisyon_dizayn_71],[tbl_adisyon_dizayn_72]" +
            //////////////       ",[tbl_adisyon_dizayn_73],[tbl_adisyon_dizayn_74],[tbl_adisyon_dizayn_75],[tbl_adisyon_dizayn_76]" +
            //////////////       ",[tbl_adisyon_dizayn_77],[tbl_adisyon_dizayn_78],[tbl_adisyon_dizayn_79],[tbl_adisyon_dizayn_80]" +
            //////////////       ",[tbl_adisyon_dizayn_81],[tbl_adisyon_dizayn_82],[tbl_adisyon_dizayn_83],[tbl_adisyon_dizayn_84]" +
            //////////////       ",[tbl_adisyon_dizayn_85],[tbl_adisyon_dizayn_86],[tbl_adisyon_dizayn_87]" +
            //////////////       ",[tbl_adisyon_dizayn_90],[tbl_adisyon_dizayn_91],[tbl_adisyon_dizayn_92],[tbl_adisyon_dizayn_93]," +
            //////////////       "[tbl_adisyon_dizayn_94],[tbl_adisyon_dizayn_95],[tbl_adisyon_dizayn_96],[tbl_adisyon_dizayn_97]," +
            //////////////       "[tbl_adisyon_dizayn_98],[tbl_adisyon_dizayn_99],[tbl_adisyon_dizayn_100],[tbl_adisyon_dizayn_101]" +
            //////////////       "FROM [tbl_adisyon_dizayn] where tbl_adisyon_varsayilan='1' and " +
            //////////////       "tbl_adisyon_dizayn_tip_id='4' and tbl_adisyon_dizayn_durum='1'";
            //////////////    #endregion
            //////////////    SqlDataReader mysqlrdrprint = sqlCom.ExecuteReader();
            //////////////    if (mysqlrdrprint.Read())
            //////////////    {
            //////////////        #region
            //////////////        string dizayn1 = mysqlrdrprint["tbl_adisyon_dizayn_1"].ToString();
            //////////////        string dizayn2 = mysqlrdrprint["tbl_adisyon_dizayn_2"].ToString();
            //////////////        string dizayn3 = mysqlrdrprint["tbl_adisyon_dizayn_3"].ToString();
            //////////////        string dizayn4 = mysqlrdrprint["tbl_adisyon_dizayn_4"].ToString();
            //////////////        string dizayn5 = mysqlrdrprint["tbl_adisyon_dizayn_5"].ToString();
            //////////////        string dizayn6 = mysqlrdrprint["tbl_adisyon_dizayn_6"].ToString();
            //////////////        string dizayn7 = mysqlrdrprint["tbl_adisyon_dizayn_7"].ToString();
            //////////////        string dizayn8 = mysqlrdrprint["tbl_adisyon_dizayn_8"].ToString();
            //////////////        string dizayn9 = mysqlrdrprint["tbl_adisyon_dizayn_9"].ToString();
            //////////////        string dizayn10 = mysqlrdrprint["tbl_adisyon_dizayn_10"].ToString();
            //////////////        string dizayn11 = mysqlrdrprint["tbl_adisyon_dizayn_11"].ToString();
            //////////////        string dizayn12 = mysqlrdrprint["tbl_adisyon_dizayn_12"].ToString();
            //////////////        string dizayn13 = mysqlrdrprint["tbl_adisyon_dizayn_13"].ToString();
            //////////////        string dizayn14 = mysqlrdrprint["tbl_adisyon_dizayn_14"].ToString();
            //////////////        string dizayn15 = mysqlrdrprint["tbl_adisyon_dizayn_15"].ToString();
            //////////////        string dizayn16 = mysqlrdrprint["tbl_adisyon_dizayn_16"].ToString();
            //////////////        string dizayn17 = mysqlrdrprint["tbl_adisyon_dizayn_17"].ToString();
            //////////////        string dizayn18 = mysqlrdrprint["tbl_adisyon_dizayn_18"].ToString();
            //////////////        string dizayn19 = mysqlrdrprint["tbl_adisyon_dizayn_19"].ToString();
            //////////////        string dizayn20 = mysqlrdrprint["tbl_adisyon_dizayn_20"].ToString();
            //////////////        string dizayn21 = mysqlrdrprint["tbl_adisyon_dizayn_21"].ToString();
            //////////////        string dizayn22 = mysqlrdrprint["tbl_adisyon_dizayn_22"].ToString();
            //////////////        string dizayn23 = mysqlrdrprint["tbl_adisyon_dizayn_23"].ToString();
            //////////////        string dizayn24 = mysqlrdrprint["tbl_adisyon_dizayn_24"].ToString();
            //////////////        string dizayn25 = mysqlrdrprint["tbl_adisyon_dizayn_25"].ToString();
            //////////////        string dizayn26 = mysqlrdrprint["tbl_adisyon_dizayn_26"].ToString();
            //////////////        string dizayn27 = mysqlrdrprint["tbl_adisyon_dizayn_27"].ToString();
            //////////////        string dizayn28 = mysqlrdrprint["tbl_adisyon_dizayn_28"].ToString();
            //////////////        string dizayn29 = mysqlrdrprint["tbl_adisyon_dizayn_29"].ToString();
            //////////////        string dizayn30 = mysqlrdrprint["tbl_adisyon_dizayn_30"].ToString();
            //////////////        string dizayn31 = mysqlrdrprint["tbl_adisyon_dizayn_31"].ToString();
            //////////////        string dizayn32 = mysqlrdrprint["tbl_adisyon_dizayn_32"].ToString();
            //////////////        string dizayn33 = mysqlrdrprint["tbl_adisyon_dizayn_33"].ToString();
            //////////////        string dizayn34 = mysqlrdrprint["tbl_adisyon_dizayn_34"].ToString();
            //////////////        string dizayn35 = mysqlrdrprint["tbl_adisyon_dizayn_35"].ToString();
            //////////////        string dizayn36 = mysqlrdrprint["tbl_adisyon_dizayn_36"].ToString();
            //////////////        string dizayn37 = mysqlrdrprint["tbl_adisyon_dizayn_37"].ToString();
            //////////////        string dizayn38 = mysqlrdrprint["tbl_adisyon_dizayn_38"].ToString();
            //////////////        string dizayn39 = mysqlrdrprint["tbl_adisyon_dizayn_39"].ToString();
            //////////////        string dizayn40 = mysqlrdrprint["tbl_adisyon_dizayn_40"].ToString();
            //////////////        string dizayn41 = mysqlrdrprint["tbl_adisyon_dizayn_41"].ToString();
            //////////////        string dizayn42 = mysqlrdrprint["tbl_adisyon_dizayn_42"].ToString();
            //////////////        string dizayn43 = mysqlrdrprint["tbl_adisyon_dizayn_43"].ToString();
            //////////////        string dizayn44 = mysqlrdrprint["tbl_adisyon_dizayn_44"].ToString();
            //////////////        string dizayn45 = mysqlrdrprint["tbl_adisyon_dizayn_45"].ToString();
            //////////////        string dizayn46 = mysqlrdrprint["tbl_adisyon_dizayn_46"].ToString();
            //////////////        string dizayn47 = mysqlrdrprint["tbl_adisyon_dizayn_47"].ToString();
            //////////////        string dizayn48 = mysqlrdrprint["tbl_adisyon_dizayn_48"].ToString();
            //////////////        string dizayn49 = mysqlrdrprint["tbl_adisyon_dizayn_49"].ToString();
            //////////////        string dizayn50 = mysqlrdrprint["tbl_adisyon_dizayn_50"].ToString();
            //////////////        string dizayn51 = mysqlrdrprint["tbl_adisyon_dizayn_51"].ToString();
            //////////////        string dizayn52 = mysqlrdrprint["tbl_adisyon_dizayn_52"].ToString();
            //////////////        string dizayn53 = mysqlrdrprint["tbl_adisyon_dizayn_53"].ToString();
            //////////////        string dizayn54 = mysqlrdrprint["tbl_adisyon_dizayn_54"].ToString();
            //////////////        string dizayn55 = mysqlrdrprint["tbl_adisyon_dizayn_55"].ToString();
            //////////////        string dizayn56 = mysqlrdrprint["tbl_adisyon_dizayn_56"].ToString();
            //////////////        string dizayn57 = mysqlrdrprint["tbl_adisyon_dizayn_57"].ToString();
            //////////////        string dizayn58 = mysqlrdrprint["tbl_adisyon_dizayn_58"].ToString();
            //////////////        string dizayn59 = mysqlrdrprint["tbl_adisyon_dizayn_59"].ToString();
            //////////////        string dizayn60 = mysqlrdrprint["tbl_adisyon_dizayn_60"].ToString();
            //////////////        string dizayn61 = mysqlrdrprint["tbl_adisyon_dizayn_61"].ToString();
            //////////////        string dizayn62 = mysqlrdrprint["tbl_adisyon_dizayn_62"].ToString();
            //////////////        string dizayn63 = mysqlrdrprint["tbl_adisyon_dizayn_63"].ToString();
            //////////////        string dizayn64 = mysqlrdrprint["tbl_adisyon_dizayn_64"].ToString();
            //////////////        string dizayn65 = mysqlrdrprint["tbl_adisyon_dizayn_65"].ToString();
            //////////////        string dizayn66 = mysqlrdrprint["tbl_adisyon_dizayn_66"].ToString();
            //////////////        string dizayn67 = mysqlrdrprint["tbl_adisyon_dizayn_67"].ToString();
            //////////////        string dizayn68 = mysqlrdrprint["tbl_adisyon_dizayn_68"].ToString();
            //////////////        string dizayn69 = mysqlrdrprint["tbl_adisyon_dizayn_69"].ToString();
            //////////////        string dizayn70 = mysqlrdrprint["tbl_adisyon_dizayn_70"].ToString();
            //////////////        string dizayn71 = mysqlrdrprint["tbl_adisyon_dizayn_71"].ToString();
            //////////////        string dizayn72 = mysqlrdrprint["tbl_adisyon_dizayn_72"].ToString();
            //////////////        string dizayn73 = mysqlrdrprint["tbl_adisyon_dizayn_73"].ToString();
            //////////////        string dizayn74 = mysqlrdrprint["tbl_adisyon_dizayn_74"].ToString();
            //////////////        string dizayn75 = mysqlrdrprint["tbl_adisyon_dizayn_75"].ToString();
            //////////////        string dizayn76 = mysqlrdrprint["tbl_adisyon_dizayn_76"].ToString();
            //////////////        string dizayn77 = mysqlrdrprint["tbl_adisyon_dizayn_77"].ToString();
            //////////////        string dizayn78 = mysqlrdrprint["tbl_adisyon_dizayn_78"].ToString();
            //////////////        string dizayn79 = mysqlrdrprint["tbl_adisyon_dizayn_79"].ToString();
            //////////////        string dizayn80 = mysqlrdrprint["tbl_adisyon_dizayn_80"].ToString();
            //////////////        string dizayn81 = mysqlrdrprint["tbl_adisyon_dizayn_81"].ToString();
            //////////////        string dizayn82 = mysqlrdrprint["tbl_adisyon_dizayn_82"].ToString();
            //////////////        string dizayn83 = mysqlrdrprint["tbl_adisyon_dizayn_83"].ToString();
            //////////////        string dizayn84 = mysqlrdrprint["tbl_adisyon_dizayn_84"].ToString();
            //////////////        string dizayn90 = mysqlrdrprint["tbl_adisyon_dizayn_90"].ToString();
            //////////////        string dizayn91 = mysqlrdrprint["tbl_adisyon_dizayn_91"].ToString();
            //////////////        string dizayn92 = mysqlrdrprint["tbl_adisyon_dizayn_92"].ToString();
            //////////////        string dizayn93 = mysqlrdrprint["tbl_adisyon_dizayn_93"].ToString();
            //////////////        string dizayn94 = mysqlrdrprint["tbl_adisyon_dizayn_94"].ToString();
            //////////////        string dizayn95 = mysqlrdrprint["tbl_adisyon_dizayn_95"].ToString();
            //////////////        string dizayn96 = mysqlrdrprint["tbl_adisyon_dizayn_96"].ToString();
            //////////////        string dizayn97 = mysqlrdrprint["tbl_adisyon_dizayn_97"].ToString();
            //////////////        string dizayn98 = mysqlrdrprint["tbl_adisyon_dizayn_98"].ToString();
            //////////////        string dizayn99 = mysqlrdrprint["tbl_adisyon_dizayn_99"].ToString();
            //////////////        string dizayn100 = mysqlrdrprint["tbl_adisyon_dizayn_100"].ToString();
            //////////////        string dizayn101 = mysqlrdrprint["tbl_adisyon_dizayn_101"].ToString();
            //////////////        #endregion
            //////////////        StringFormat drawFormat = new StringFormat();
            //////////////        drawFormat.FormatFlags = StringFormatFlags.DisplayFormatControl;
            //////////////        #region adisyon bastırırlıyor
            //////////////        Font font = new Font("arial", 9);//Times New Roman-Arial
            //////////////        Brush siyah;
            //////////////        siyah = Brushes.Black;
            //////////////        //sqlCon.Close();
            //////////////        //sqlCon.Open();
            //////////////        //SqlCommand mycmd3 = new SqlCommand("SELECT sum(odeme_tutar)as tutar FROM odeme_tbl where odeme_adisyon_no=@1 group by odeme_adisyon_no", sqlCon);
            //////////////        //mycmd3.Parameters.Clear();
            //////////////        //mycmd3.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;

            //////////////        //SqlDataReader mydr3 = mycmd3.ExecuteReader();
            //////////////        //if (mydr3.Read())
            //////////////        //{

            //////////////        //    podenmis = mydr3["tutar"].ToString();

            //////////////        //}
            //////////////        //else
            //////////////        //{
            //////////////        //    podenmis = "0";
            //////////////        //}

            //////////////        sqlCon.Close();
            //////////////        sqlCon.Open();
            //////////////        SqlCommand mycmd33 = new SqlCommand("select sum(sip_temp_tutar) as toptoplam from sip_temp_tbl " +
            //////////////    "where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'" +
            //////////////    "group by sip_temp_adisyon_no", sqlCon);
            //////////////        mycmd33.Parameters.Clear();
            //////////////        mycmd33.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////        SqlDataAdapter myadpt33 = new SqlDataAdapter(mycmd33);
            //////////////        DataSet ds33 = new DataSet();
            //////////////        myadpt33.Fill(ds33);
            //////////////        DataRowCollection drc33 = ds33.Tables[0].Rows;
            //////////////        int sayi33 = drc33.Count;
            //////////////        if (sayi33 > 0)
            //////////////        {

            //////////////            foreach (DataRow dr33 in drc33)
            //////////////            {


            //////////////                //ptoplam = dr33["toptoplam"].ToString();
            //////////////                //pindirim = dr33["sip_detay_indirim_tutar"].ToString();
            //////////////                //label1.Text = ptoplam;
            //////////////                //label1.Text = pindirim;
            //////////////            }
            //////////////        }
            //////////////        SqlCommand mycmd1 = new SqlCommand("select kullanici_ad,sip_detay_tutar,masa_ad,sip_detay_alt_adisyon," +
            //////////////    "sip_detay_adisyon_no,sip_detay_indirim_tutar,sip_detay_kuver_adet,sip_detay_acilis_tarih " +
            //////////////    "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
            //////////////    "inner join masa_tbl on masa_id=sip_detay_masa_id inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no " +
            //////////////    "where sip_detay_adisyon_no=@1 and sip_temp_durum='0'", sqlCon);
            //////////////        mycmd1.Parameters.Clear();
            //////////////        mycmd1.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////        SqlDataAdapter myadpt1 = new SqlDataAdapter(mycmd1);
            //////////////        DataSet ds1 = new DataSet();
            //////////////        myadpt1.Fill(ds1);
            //////////////        DataRowCollection drc1 = ds1.Tables[0].Rows;
            //////////////        int sayi1 = drc1.Count;
            //////////////        if (sayi1 > 0)
            //////////////        {

            //////////////            foreach (DataRow dr1 in drc1)
            //////////////            {

            //////////////                adkul = dr1["kullanici_ad"].ToString().Replace("ü", "u");
            //////////////                adkul = dr1["kullanici_ad"].ToString().Replace("Ü", "U");
            //////////////                adkul = adkul.Replace("ö", "o");
            //////////////                adkul = adkul.Replace("Ö", "O");
            //////////////                adkul = adkul.Replace("İ", "I");
            //////////////                adkul = adkul.Replace("ı", "i");
            //////////////                adkul = adkul.Replace("Ğ", "G");
            //////////////                adkul = adkul.Replace("ğ", "g");
            //////////////                adkul = adkul.Replace("Ş", "S");
            //////////////                adkul = adkul.Replace("ş", "s");
            //////////////                adkul = adkul.Replace("Ç", "C");
            //////////////                adkul = adkul.Replace("ç", "c");

            //////////////                pkuver = dr1["sip_detay_kuver_adet"].ToString();
            //////////////                pgarson = adkul;
            //////////////                pmasa = dr1["masa_ad"].ToString();
            //////////////                // ptoplam = dr1["sip_detay_tutar"].ToString();
            //////////////                pindirim = dr1["sip_detay_indirim_tutar"].ToString();
            //////////////                //label1.Text = ptoplam;
            //////////////                //label1.Text = pindirim;
            //////////////            }
            //////////////        }

            //////////////        int y = 0;
            //////////////        x2 = "55";
            //////////////        y2 = "90";
            //////////////        y1 = "210";
            //////////////        e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            //////////////        if (dizayn90 == "0")
            //////////////        {
            //////////////            e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, font, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
            //////////////        }
            //////////////        else
            //////////////        {
            //////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////            e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, fontBold, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
            //////////////        }
            //////////////        e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), font, siyah, Convert.ToInt32(dizayn2)+5, Convert.ToInt32(dizayn3)+5);
            //////////////        if (dizayn91 == "0")
            //////////////        {
            //////////////            e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
            //////////////        }
            //////////////        else
            //////////////        {
            //////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////            e.Graphics.DrawString(dizayn11 + " " + pgarson, fontBold, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
            //////////////        }
            //////////////        //////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            //////////////        if (dizayn92 == "0")
            //////////////        {
            //////////////            e.Graphics.DrawString(dizayn6 + " " + pmasa, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            //////////////        }
            //////////////        else
            //////////////        {
            //////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////            e.Graphics.DrawString(dizayn6 + " " + pmasa, fontBold, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            //////////////        }
            //////////////        if (dizayn93 == "0")
            //////////////        {
            //////////////            e.Graphics.DrawString(dizayn16 + " " + pkuver, font, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
            //////////////        }
            //////////////        else
            //////////////        {
            //////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////            e.Graphics.DrawString(dizayn16 + " " + pkuver, fontBold, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
            //////////////        }
            //////////////        if (dizayn94 == "0")
            //////////////        {
            //////////////            e.Graphics.DrawString(dizayn21, font, siyah, Convert.ToInt32(dizayn22), Convert.ToInt32(dizayn23));
            //////////////        }
            //////////////        else
            //////////////        {
            //////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////            e.Graphics.DrawString(dizayn21 + " ", fontBold, siyah, Convert.ToInt32(dizayn22), Convert.ToInt32(dizayn23));
            //////////////        }
            //////////////        if (dizayn95 == "0")
            //////////////        {
            //////////////            e.Graphics.DrawString(dizayn26, font, siyah, Convert.ToInt32(dizayn27), Convert.ToInt32(dizayn28));
            //////////////        }
            //////////////        else
            //////////////        {
            //////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////            e.Graphics.DrawString(dizayn26 + " ", fontBold, siyah, Convert.ToInt32(dizayn27), Convert.ToInt32(dizayn28));
            //////////////        }
            //////////////        if (dizayn96 == "0")
            //////////////        {
            //////////////            e.Graphics.DrawString(dizayn31, font, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
            //////////////        }
            //////////////        else
            //////////////        {
            //////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////            //e.Graphics.DrawString(dizayn31 + " ", fontBold, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
            //////////////        }
            //////////////        //e.Graphics.DrawString("-------------------------------", font, siyah, Convert.ToInt32(dizayn21), Convert.ToInt32(dizayn70));

            //////////////        #region karısık olmadan bas
            //////////////        sqlCon.Close();
            //////////////        sqlCon.Open();
            //////////////        SqlCommand mycmd = new SqlCommand("select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
            //////////////            "sum(sip_temp_miktar)as toplam,sum(sip_temp_tutar)as tutartoplam from sip_temp_tbl " +
            //////////////            "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 " +
            //////////////            "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' and sip_temp_durum='0' group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
            //////////////            "sip_temp_alt_id,sip_temp_miktar order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar", sqlCon);
            //////////////        mycmd.Parameters.Clear();
            //////////////        mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////        SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
            //////////////        DataSet ds = new DataSet();
            //////////////        myadpt.Fill(ds);
            //////////////        DataRowCollection drc = ds.Tables[0].Rows;
            //////////////        int sayi = drc.Count;
            //////////////        if (sayi > 0)
            //////////////        {
            //////////////            y = Convert.ToInt32(dizayn63);
            //////////////            foreach (DataRow dr in drc)
            //////////////            {

            //////////////                #region tüm ürünler bastırılıyo
            //////////////                string ad = dr["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////////                ad = dr["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////////                ad = ad.Replace("ö", "o");
            //////////////                ad = ad.Replace("Ö", "O");
            //////////////                ad = ad.Replace("İ", "I");
            //////////////                ad = ad.Replace("ı", "i");
            //////////////                ad = ad.Replace("Ğ", "G");
            //////////////                ad = ad.Replace("ğ", "g");
            //////////////                ad = ad.Replace("Ş", "S");
            //////////////                ad = ad.Replace("ş", "s");
            //////////////                ad = ad.Replace("Ç", "C");
            //////////////                ad = ad.Replace("ç", "c");
            //////////////                if (ad == "KARISIK")
            //////////////                {

            //////////////                }
            //////////////                else
            //////////////                {
            //////////////                    if (ad.Length > 15)
            //////////////                    {
            //////////////                        ad = ad.Substring(0, 15);
            //////////////                    }
            //////////////                    else
            //////////////                    {
            //////////////                        ad = ad;
            //////////////                    }


            //////////////                    //tooo = Math.Round(Convert.ToDecimal(dr["Tutar"].ToString()), 2);
            //////////////                    //MessageBox.Show(Convert.ToString(Convert.ToDecimal(dr["Tutar"].ToString()).ToString("#,##0.00")));


            //////////////                    string tip = "";
            //////////////                    if (Convert.ToInt32(dr["toplam"]) <= 0)
            //////////////                    {
            //////////////                        tip = ".";
            //////////////                    }
            //////////////                    else
            //////////////                    {
            //////////////                        tip = dr["toplam"].ToString();
            //////////////                    }
            //////////////                    //if(dr["sip_temp_miktar"].ToString()=="1.00000")
            //////////////                    //tip="1";
            //////////////                    //else if(dr["sip_temp_miktar"].ToString()=="0.50000")
            //////////////                    //tip="0,5";
            //////////////                    //else if(dr["sip_temp_miktar"].ToString()=="1.50000")
            //////////////                    //tip="1,5";
            //////////////                    //else if(dr["sip_temp_miktar"].ToString()=="200000")
            //////////////                    //tip="2";	
            //////////////                    //else
            //////////////                    //tip=".";

            //////////////                    e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            //////////////                    e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            //////////////                    if (tip == ".")
            //////////////                    {
            //////////////                        e.Graphics.DrawString(dr["toplam"].ToString(), font, siyah, Convert.ToInt32(dizayn64), y, drawFormat);
            //////////////                    }
            //////////////                    else
            //////////////                    {
            //////////////                        string toplam = dr["tutartoplam"].ToString();
            //////////////                        toplam = Convert.ToString(Convert.ToDecimal(toplam).ToString("#,##0.00#"));
            //////////////                        string miktar = dr["toplam"].ToString();
            //////////////                        miktar = Convert.ToString(Convert.ToDecimal(miktar).ToString("#,##0.##"));
            //////////////                        e.Graphics.DrawString(miktar, font, siyah, Convert.ToInt32(dizayn64), y);
            //////////////                        e.Graphics.DrawString(toplam, font, siyah, Convert.ToInt32(dizayn66), y);
            //////////////                    }
            //////////////                    #region ekstra ozellik ekleye bakılıyor
            //////////////                    sqlCon.Close();
            //////////////                    sqlCon.Open();
            //////////////                    SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
            //////////////                        "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", sqlCon);
            //////////////                    mycmd7.Parameters.Clear();
            //////////////                    mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////////                    mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////                    mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////////                    SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
            //////////////                    DataSet ds7 = new DataSet();
            //////////////                    myadpt7.Fill(ds7);
            //////////////                    DataRowCollection drc7 = ds7.Tables[0].Rows;
            //////////////                    int sayi7 = drc7.Count;
            //////////////                    if (sayi7 > 0)
            //////////////                    {

            //////////////                        foreach (DataRow dr7 in drc7)
            //////////////                        {
            //////////////                            string ozelad1;
            //////////////                            if (dr7["ekstra_ad"].ToString().Length > 20)
            //////////////                                ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
            //////////////                            else
            //////////////                                ozelad1 = dr7["ekstra_ad"].ToString();
            //////////////                            e.Graphics.DrawString(ozelad1, font, siyah, 20, y + 5);
            //////////////                            y = y + 5;

            //////////////                        }
            //////////////                    }
            //////////////                    y = y + Convert.ToInt32(dizayn68);
            //////////////                    sqlCon.Close();
            //////////////                    sqlCon.Open();
            //////////////                    //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////////                    SqlCommand mycmd2 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
            //////////////                        "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
            //////////////                        "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
            //////////////                        "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
            //////////////                        "and ekstra_mlzm_ekle_sip_temp_id=@2", sqlCon);
            //////////////                    mycmd2.Parameters.Clear();
            //////////////                    mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////////                    mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////////                    mycmd2.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////                    SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            //////////////                    DataSet ds2 = new DataSet();
            //////////////                    myadpt2.Fill(ds2);
            //////////////                    DataRowCollection drc2 = ds2.Tables[0].Rows;
            //////////////                    int sayi2 = drc2.Count;
            //////////////                    if (sayi2 > 0)
            //////////////                    {
            //////////////                        #region urun ozellik kayıt ediliyo
            //////////////                        foreach (DataRow dr2 in drc2)
            //////////////                        {

            //////////////                            ad = dr2["malzemeAd"].ToString().Replace("ü", "u");
            //////////////                            ad = dr2["malzemeAd"].ToString().Replace("Ü", "U");
            //////////////                            ad = ad.Replace("ö", "o");
            //////////////                            ad = ad.Replace("Ö", "O");
            //////////////                            ad = ad.Replace("İ", "I");
            //////////////                            ad = ad.Replace("ı", "i");
            //////////////                            ad = ad.Replace("Ğ", "G");
            //////////////                            ad = ad.Replace("ğ", "g");
            //////////////                            ad = ad.Replace("Ş", "S");
            //////////////                            ad = ad.Replace("ş", "s");
            //////////////                            ad = ad.Replace("Ç", "C");
            //////////////                            ad = ad.Replace("ç", "c");
            //////////////                            string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            //////////////                            string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            //////////////                            if (ad.Length > 25)
            //////////////                                ad = ad.Substring(0, 25);
            //////////////                            else
            //////////////                                ad = ad;
            //////////////                            e.Graphics.DrawString(ad + " " + miktar, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            //////////////                            y = y + Convert.ToInt32(dizayn68);


            //////////////                        }
            //////////////                        #endregion
            //////////////                    }
            //////////////                    #endregion
            //////////////                    sqlCon.Close();
            //////////////                    sqlCon.Open();
            //////////////                    //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////////                    SqlCommand mycmd25 = new SqlCommand("select stk_krt_ad,sip_temp_menu_miktar from sip_temp_menu_tbl,stk_krt_tbl " +
            //////////////                    "where sip_temp_menu_sip_temp_id=@1 and sip_temp_menu_icerik_id=stk_krt_id and sip_temp_menu_adisyon_no=@3", sqlCon);
            //////////////                    mycmd25.Parameters.Clear();
            //////////////                    ////////mycmd25.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////////                    mycmd25.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////////                    mycmd25.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////                    SqlDataAdapter myadpt25 = new SqlDataAdapter(mycmd25);
            //////////////                    DataSet ds25 = new DataSet();
            //////////////                    myadpt25.Fill(ds25);
            //////////////                    DataRowCollection drc25 = ds25.Tables[0].Rows;
            //////////////                    int sayi25 = drc25.Count;
            //////////////                    if (sayi25 > 0)
            //////////////                    {
            //////////////                        #region urun ozellik kayıt ediliyo
            //////////////                        foreach (DataRow dr25 in drc25)
            //////////////                        {
            //////////////                            string admuad = "";
            //////////////                            admuad = dr25["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////////                            admuad = dr25["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////////                            admuad = admuad.Replace("ö", "o");
            //////////////                            admuad = admuad.Replace("Ö", "O");
            //////////////                            admuad = admuad.Replace("İ", "I");
            //////////////                            admuad = admuad.Replace("ı", "i");
            //////////////                            admuad = admuad.Replace("Ğ", "G");
            //////////////                            admuad = admuad.Replace("ğ", "g");
            //////////////                            admuad = admuad.Replace("Ş", "S");
            //////////////                            admuad = admuad.Replace("ş", "s");
            //////////////                            admuad = admuad.Replace("Ç", "C");
            //////////////                            admuad = admuad.Replace("ç", "c");
            //////////////                            string miktarmuad = Convert.ToString(Convert.ToDecimal(dr25["sip_temp_menu_miktar"]).ToString("#,##0.##"));
            //////////////                            if (admuad.Length > 25)
            //////////////                                admuad = admuad.Substring(0, 25);
            //////////////                            else
            //////////////                                admuad = admuad;
            //////////////                            e.Graphics.DrawString(admuad + " " + miktarmuad, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            //////////////                            y = y + Convert.ToInt32(dizayn68);
            //////////////                        }
            //////////////                        #endregion
            //////////////                    }
            //////////////                    sqlCon.Close();
            //////////////                    sqlCon.Open();
            //////////////                    //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////////                    SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2", sqlCon);
            //////////////                    mycmd23.Parameters.Clear();
            //////////////                    //////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////////                    //////mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            //////////////                    mycmd23.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////                    SqlDataAdapter myadpt23 = new SqlDataAdapter(mycmd23);
            //////////////                    DataSet ds23 = new DataSet();
            //////////////                    myadpt23.Fill(ds23);
            //////////////                    DataRowCollection drc23 = ds23.Tables[0].Rows;
            //////////////                    int sayi23 = drc23.Count;
            //////////////                    if (sayi23 > 0)
            //////////////                    {
            //////////////                        foreach (DataRow dr23 in drc23)
            //////////////                        {
            //////////////                            string adacik = "";
            //////////////                            adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("ü", "u");
            //////////////                            adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("Ü", "U");
            //////////////                            adacik = adacik.Replace("ö", "o");
            //////////////                            adacik = adacik.Replace("Ö", "O");
            //////////////                            adacik = adacik.Replace("İ", "I");
            //////////////                            adacik = adacik.Replace("ı", "i");
            //////////////                            adacik = adacik.Replace("Ğ", "G");
            //////////////                            adacik = adacik.Replace("ğ", "g");
            //////////////                            adacik = adacik.Replace("Ş", "S");
            //////////////                            adacik = adacik.Replace("ş", "s");
            //////////////                            adacik = adacik.Replace("Ç", "C");
            //////////////                            adacik = adacik.Replace("ç", "c");
            //////////////                            //string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            //////////////                            //string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            //////////////                            if (adacik.Length > 25)
            //////////////                                adacik = ad.Substring(0, 25);
            //////////////                            else
            //////////////                                adacik = adacik;
            //////////////                            e.Graphics.DrawString(adacik, font, siyah, Convert.ToInt32(dizayn62) + 7, y + 2);
            //////////////                        }
            //////////////                    }
            //////////////                    y = y + Convert.ToInt32(dizayn68);

            //////////////                #endregion

            //////////////                }
            //////////////            }
            //////////////        #endregion
            //////////////            #region karısık bas
            //////////////            sqlCon.Close();
            //////////////            sqlCon.Open();
            //////////////            SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
            //////////////            " where sip_temp_adisyon_no=@1  and sip_temp_stk_krt_id='1' group by sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar", sqlCon);
            //////////////            mycmd11.Parameters.Clear();
            //////////////            mycmd11.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////            SqlDataAdapter myadpt11 = new SqlDataAdapter(mycmd11);
            //////////////            DataSet ds11 = new DataSet();
            //////////////            myadpt11.Fill(ds11);
            //////////////            DataRowCollection drc11 = ds11.Tables[0].Rows;
            //////////////            int sayi11 = drc11.Count;
            //////////////            if (sayi11 > 0)
            //////////////            {
            //////////////                if (y <= Convert.ToInt32(dizayn63))
            //////////////                    y = Convert.ToInt32(dizayn63);
            //////////////                foreach (DataRow dr11 in drc11)
            //////////////                {
            //////////////                    #region tüm ürünler bastırılıyo
            //////////////                    string ad11;
            //////////////                    ad11 = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////////                    ad11 = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////////                    ad11 = ad11.Replace("ö", "o");
            //////////////                    ad11 = ad11.Replace("Ö", "O");
            //////////////                    ad11 = ad11.Replace("İ", "I");
            //////////////                    ad11 = ad11.Replace("ı", "i");
            //////////////                    ad11 = ad11.Replace("Ğ", "G");
            //////////////                    ad11 = ad11.Replace("ğ", "g");
            //////////////                    ad11 = ad11.Replace("Ş", "S");
            //////////////                    ad11 = ad11.Replace("ş", "s");
            //////////////                    ad11 = ad11.Replace("Ç", "C");
            //////////////                    ad11 = ad11.Replace("ç", "c");
            //////////////                    if (ad11.Length > 15)
            //////////////                        ad11 = ad11.Substring(0, 15);
            //////////////                    else
            //////////////                        ad11 = ad11;

            //////////////                    e.Graphics.DrawString(ad11, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            //////////////                    // buradan iti baren adisyonda krışığın alt kısmı basılıyor
            //////////////                    sqlCon.Close();
            //////////////                    sqlCon.Open();
            //////////////                    sqlCom.CommandText = "select * from stk_krt_tbl inner join sip_temp_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_alt_id=@1";
            //////////////                    sqlCom.Parameters.Clear();
            //////////////                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["stk_krt_id"].ToString();
            //////////////                    SqlDataAdapter myadptkar = new SqlDataAdapter(sqlCom);
            //////////////                    DataSet dskar = new DataSet();
            //////////////                    myadptkar.Fill(dskar);
            //////////////                    DataRowCollection drckar = dskar.Tables[0].Rows;
            //////////////                    int sayikar = drckar.Count;
            //////////////                    if (sayikar > 0)
            //////////////                    {

            //////////////                        foreach (DataRow drkar in drckar)
            //////////////                        {
            //////////////                            string adkar;
            //////////////                            adkar = drkar["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////////                            adkar = drkar["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////////                            adkar = adkar.Replace("ö", "o");
            //////////////                            adkar = adkar.Replace("Ö", "O");
            //////////////                            adkar = adkar.Replace("İ", "I");
            //////////////                            adkar = adkar.Replace("ı", "i");
            //////////////                            adkar = adkar.Replace("Ğ", "G");
            //////////////                            adkar = adkar.Replace("ğ", "g");
            //////////////                            adkar = adkar.Replace("Ş", "S");
            //////////////                            adkar = adkar.Replace("ş", "s");
            //////////////                            adkar = adkar.Replace("Ç", "C");
            //////////////                            adkar = adkar.Replace("ç", "c");
            //////////////                            if (adkar.Length > 25)
            //////////////                                adkar = adkar.Substring(0, 25);
            //////////////                            else
            //////////////                                adkar = adkar;

            //////////////                            e.Graphics.DrawString(adkar, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            //////////////                            e.Graphics.DrawString(string.Format(" {0}    {1,5:#,###.00;-#,###.00}", "", Convert.ToDecimal(drkar["sip_temp_tutar"].ToString()).ToString("#,##0.00")), font, siyah, Convert.ToInt32(dizayn66), y, drawFormat);
            //////////////                            y = y + Convert.ToInt32(dizayn68);
            //////////////                            #region ekstra ozellik ekleye bakılıyor
            //////////////                            sqlCon.Close();
            //////////////                            sqlCon.Open();
            //////////////                            SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
            //////////////                                "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", sqlCon);
            //////////////                            mycmd7.Parameters.Clear();
            //////////////                            mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////////                            mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////                            mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            //////////////                            SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
            //////////////                            DataSet ds7 = new DataSet();
            //////////////                            myadpt7.Fill(ds7);
            //////////////                            DataRowCollection drc7 = ds7.Tables[0].Rows;
            //////////////                            int sayi7 = drc7.Count;
            //////////////                            if (sayi7 > 0)
            //////////////                            {

            //////////////                                foreach (DataRow dr7 in drc7)
            //////////////                                {
            //////////////                                    string ozelad1;
            //////////////                                    if (dr7["ekstra_ad"].ToString().Length > 20)
            //////////////                                        ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
            //////////////                                    else
            //////////////                                        ozelad1 = dr7["ekstra_ad"].ToString();
            //////////////                                    e.Graphics.DrawString(ozelad1, font, siyah, 20, y + 5);
            //////////////                                    y = y + 5;

            //////////////                                }
            //////////////                            }
            //////////////                            y = y + Convert.ToInt32(dizayn68);

            //////////////                            sqlCon.Close();
            //////////////                            sqlCon.Open();
            //////////////                            SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////////                            mycmd2.Parameters.Clear();
            //////////////                            mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

            //////////////                            SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            //////////////                            DataSet ds2 = new DataSet();
            //////////////                            myadpt2.Fill(ds2);
            //////////////                            DataRowCollection drc2 = ds2.Tables[0].Rows;
            //////////////                            int sayi2 = drc2.Count;
            //////////////                            if (sayi2 > 0)
            //////////////                            {
            //////////////                                #region urun ozellik kayıt ediliyo
            //////////////                                foreach (DataRow dr2 in drc2)
            //////////////                                {
            //////////////                                    string ad = "";
            //////////////                                    ad = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////////                                    ad = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////////                                    ad = ad.Replace("ö", "o");
            //////////////                                    ad = ad.Replace("Ö", "O");
            //////////////                                    ad = ad.Replace("İ", "I");
            //////////////                                    ad = ad.Replace("ı", "i");
            //////////////                                    ad = ad.Replace("Ğ", "G");
            //////////////                                    ad = ad.Replace("ğ", "g");
            //////////////                                    ad = ad.Replace("Ş", "S");
            //////////////                                    ad = ad.Replace("ş", "s");
            //////////////                                    ad = ad.Replace("Ç", "C");
            //////////////                                    ad = ad.Replace("ç", "c");
            //////////////                                    if (ad.Length > 25)
            //////////////                                        ad = ad.Substring(0, 25);
            //////////////                                    else
            //////////////                                        ad = ad;
            //////////////                                    e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
            //////////////                                    y = y + Convert.ToInt32(dizayn68);


            //////////////                                }
            //////////////                                #endregion
            //////////////                            }

            //////////////                            #endregion
            //////////////                        }
            //////////////                    }




            //////////////                    sqlCon.Close();
            //////////////                    sqlCon.Open();
            //////////////                    SqlCommand mycmd12 = new SqlCommand("select * from sip_temp_alt_tbl inner join stk_krt_tbl on sip_temp_alt_stk_krt_id=stk_krt_id  where sip_temp_alt_ust_id=@1", sqlCon);
            //////////////                    mycmd12.Parameters.Clear();
            //////////////                    mycmd12.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            //////////////                    //string s = dr11["sip_temp_stk_krt_id"].ToString();
            //////////////                    //s = s;
            //////////////                    SqlDataAdapter myadpt12 = new SqlDataAdapter(mycmd12);
            //////////////                    DataSet ds12 = new DataSet();
            //////////////                    myadpt12.Fill(ds12);
            //////////////                    DataRowCollection drc12 = ds12.Tables[0].Rows;
            //////////////                    int sayi12 = drc12.Count;
            //////////////                    if (sayi12 > 0)
            //////////////                    {
            //////////////                        #region urun ozellik kayıt ediliyo
            //////////////                        foreach (DataRow dr12 in drc12)
            //////////////                        {

            //////////////                            ad11 = dr12["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////////                            ad11 = dr12["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////////                            ad11 = ad11.Replace("ö", "o");
            //////////////                            ad11 = ad11.Replace("Ö", "O");
            //////////////                            ad11 = ad11.Replace("İ", "I");
            //////////////                            ad11 = ad11.Replace("ı", "i");
            //////////////                            ad11 = ad11.Replace("Ğ", "G");
            //////////////                            ad11 = ad11.Replace("ğ", "g");
            //////////////                            ad11 = ad11.Replace("Ş", "S");
            //////////////                            ad11 = ad11.Replace("ş", "s");
            //////////////                            ad11 = ad11.Replace("Ç", "C");
            //////////////                            ad11 = ad11.Replace("ç", "c");
            //////////////                            if (ad11.Length > 25)
            //////////////                                ad11 = ad11.Substring(0, 25);
            //////////////                            else
            //////////////                                ad11 = ad11;
            //////////////                            e.Graphics.DrawString(ad11, font, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
            //////////////                            string karmiktar = dr12["sip_temp_alt_miktar"].ToString();
            //////////////                            karmiktar = Convert.ToString(Convert.ToDecimal(karmiktar).ToString("#,##0.##"));
            //////////////                            string kartutar = dr12["sip_temp_alt_tutar"].ToString();
            //////////////                            kartutar = Convert.ToString(Convert.ToDecimal(kartutar).ToString("#,##0.00#"));
            //////////////                            e.Graphics.DrawString(karmiktar, font, siyah, Convert.ToInt32(dizayn64), y + 5);
            //////////////                            //e.Graphics.DrawString(kartutar, font, siyah, Convert.ToInt32(dizayn66), y + 5);
            //////////////                            #region ekstra ozellik ekleye bakılıyor
            //////////////                            sqlCon.Close();
            //////////////                            sqlCon.Open();
            //////////////                            SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no@2 and ekstra_ekle_sip_temp_id", sqlCon);
            //////////////                            mycmd7.Parameters.Clear();
            //////////////                            mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////////                            mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////                            mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            //////////////                            SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
            //////////////                            DataSet ds7 = new DataSet();
            //////////////                            myadpt7.Fill(ds7);
            //////////////                            DataRowCollection drc7 = ds7.Tables[0].Rows;
            //////////////                            int sayi7 = drc7.Count;
            //////////////                            if (sayi7 > 0)
            //////////////                            {

            //////////////                                foreach (DataRow dr7 in drc7)
            //////////////                                {
            //////////////                                    string ozelad1;
            //////////////                                    if (dr7["ekstra_ad"].ToString().Length > 20)
            //////////////                                        ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
            //////////////                                    else
            //////////////                                        ozelad1 = dr7["ekstra_ad"].ToString();
            //////////////                                    e.Graphics.DrawString(ozelad1, font, siyah, 20, y);
            //////////////                                    y = y + 5;

            //////////////                                }
            //////////////                            }
            //////////////                            sqlCon.Close();
            //////////////                            sqlCon.Open();
            //////////////                            //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////////                            SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2", sqlCon);
            //////////////                            mycmd23.Parameters.Clear();
            //////////////                            //////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////////                            //////mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            //////////////                            mycmd23.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////                            SqlDataAdapter myadpt23 = new SqlDataAdapter(mycmd23);
            //////////////                            DataSet ds23 = new DataSet();
            //////////////                            myadpt23.Fill(ds23);
            //////////////                            DataRowCollection drc23 = ds23.Tables[0].Rows;
            //////////////                            int sayi23 = drc23.Count;
            //////////////                            if (sayi23 > 0)
            //////////////                            {
            //////////////                                foreach (DataRow dr23 in drc23)
            //////////////                                {
            //////////////                                    string adacik = "";
            //////////////                                    adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("ü", "u");
            //////////////                                    adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("Ü", "U");
            //////////////                                    adacik = adacik.Replace("ö", "o");
            //////////////                                    adacik = adacik.Replace("Ö", "O");
            //////////////                                    adacik = adacik.Replace("İ", "I");
            //////////////                                    adacik = adacik.Replace("ı", "i");
            //////////////                                    adacik = adacik.Replace("Ğ", "G");
            //////////////                                    adacik = adacik.Replace("ğ", "g");
            //////////////                                    adacik = adacik.Replace("Ş", "S");
            //////////////                                    adacik = adacik.Replace("ş", "s");
            //////////////                                    adacik = adacik.Replace("Ç", "C");
            //////////////                                    adacik = adacik.Replace("ç", "c");
            //////////////                                    //string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            //////////////                                    //string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            //////////////                                    if (adacik.Length > 25)
            //////////////                                        adacik = ad.Substring(0, 25);
            //////////////                                    else
            //////////////                                        adacik = adacik;
            //////////////                                    e.Graphics.DrawString(adacik, font, siyah, Convert.ToInt32(dizayn62) + 7, y + 2);
            //////////////                                }
            //////////////                            }
            //////////////                            sqlCon.Close();
            //////////////                            sqlCon.Open();
            //////////////                            //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////////                            SqlCommand mycmd2 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
            //////////////                                "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
            //////////////                                "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
            //////////////                                "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
            //////////////                                "and ekstra_mlzm_ekle_sip_temp_id=@2", sqlCon);
            //////////////                            mycmd2.Parameters.Clear();
            //////////////                            mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////////                            mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            //////////////                            mycmd2.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////                            SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            //////////////                            DataSet ds2 = new DataSet();
            //////////////                            myadpt2.Fill(ds2);
            //////////////                            DataRowCollection drc2 = ds2.Tables[0].Rows;
            //////////////                            int sayi2 = drc2.Count;
            //////////////                            if (sayi2 > 0)
            //////////////                            {
            //////////////                                #region urun ozellik kayıt ediliyo
            //////////////                                foreach (DataRow dr2 in drc2)
            //////////////                                {
            //////////////                                    string ad = "";
            //////////////                                    ad = dr2["malzemeAd"].ToString().Replace("ü", "u");
            //////////////                                    ad = dr2["malzemeAd"].ToString().Replace("Ü", "U");
            //////////////                                    ad = ad.Replace("ö", "o");
            //////////////                                    ad = ad.Replace("Ö", "O");
            //////////////                                    ad = ad.Replace("İ", "I");
            //////////////                                    ad = ad.Replace("ı", "i");
            //////////////                                    ad = ad.Replace("Ğ", "G");
            //////////////                                    ad = ad.Replace("ğ", "g");
            //////////////                                    ad = ad.Replace("Ş", "S");
            //////////////                                    ad = ad.Replace("ş", "s");
            //////////////                                    ad = ad.Replace("Ç", "C");
            //////////////                                    ad = ad.Replace("ç", "c");
            //////////////                                    string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            //////////////                                    string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            //////////////                                    if (ad.Length > 25)
            //////////////                                        ad = ad.Substring(0, 25);
            //////////////                                    else
            //////////////                                        ad = ad;
            //////////////                                    e.Graphics.DrawString(ad + " " + miktar, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            //////////////                                    y = y + Convert.ToInt32(dizayn68);


            //////////////                                }
            //////////////                            }
            //////////////                                #endregion
            //////////////                            y = y + Convert.ToInt32(dizayn68);

            //////////////                            sqlCon.Close();
            //////////////                            sqlCon.Open();
            //////////////                            SqlCommand mycmd22 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////////                            mycmd22.Parameters.Clear();
            //////////////                            mycmd22.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

            //////////////                            SqlDataAdapter myadpt22 = new SqlDataAdapter(mycmd22);
            //////////////                            DataSet ds22 = new DataSet();
            //////////////                            myadpt2.Fill(ds22);
            //////////////                            DataRowCollection drc22 = ds22.Tables[0].Rows;
            //////////////                            int sayi22 = drc22.Count;
            //////////////                            if (sayi22 > 0)
            //////////////                            {
            //////////////                                #region urun ozellik kayıt ediliyo
            //////////////                                foreach (DataRow dr22 in drc22)
            //////////////                                {
            //////////////                                    string ad = "";
            //////////////                                    ad = dr22["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////////                                    ad = dr22["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////////                                    ad = ad.Replace("ö", "o");
            //////////////                                    ad = ad.Replace("Ö", "O");
            //////////////                                    ad = ad.Replace("İ", "I");
            //////////////                                    ad = ad.Replace("ı", "i");
            //////////////                                    ad = ad.Replace("Ğ", "G");
            //////////////                                    ad = ad.Replace("ğ", "g");
            //////////////                                    ad = ad.Replace("Ş", "S");
            //////////////                                    ad = ad.Replace("ş", "s");
            //////////////                                    ad = ad.Replace("Ç", "C");
            //////////////                                    ad = ad.Replace("ç", "c");
            //////////////                                    if (ad.Length > 25)
            //////////////                                        ad = ad.Substring(0, 25);
            //////////////                                    else
            //////////////                                        ad = ad;
            //////////////                                    e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            //////////////                                    y = y + Convert.ToInt32(dizayn68);


            //////////////                                }
            //////////////                                #endregion
            //////////////                            }

            //////////////                            #endregion
            //////////////                            #region ozellik ekleye bakılıyor
            //////////////                            sqlCon.Close();
            //////////////                            sqlCon.Open();
            //////////////                            SqlCommand mycmd13 = new SqlCommand("select * from tbl_ozellik_ekle inner join stk_krt_tbl on stk_krt_id=tbl_ozellik_ekle_urun_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////////                            mycmd13.Parameters.Clear();
            //////////////                            mycmd13.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////////                            SqlDataAdapter myadpt13 = new SqlDataAdapter(mycmd13);
            //////////////                            DataSet ds13 = new DataSet();
            //////////////                            myadpt13.Fill(ds13);
            //////////////                            DataRowCollection drc13 = ds13.Tables[0].Rows;
            //////////////                            int sayi13 = drc13.Count;
            //////////////                            if (sayi13 > 0)
            //////////////                            {

            //////////////                                foreach (DataRow dr13 in drc13)
            //////////////                                {
            //////////////                                    string ozelad;
            //////////////                                    if (dr13["stk_krt_ad"].ToString().Length > 20)
            //////////////                                        ozelad = dr13["stk_krt_ad"].ToString().Substring(0, 20);
            //////////////                                    else
            //////////////                                        ozelad = dr13["stk_krt_ad"].ToString();
            //////////////                                    e.Graphics.DrawString(ozelad, font, siyah, 10, y);
            //////////////                                    e.Graphics.DrawString("1", font, siyah, 50, y);
            //////////////                                    e.Graphics.DrawString(dr13["tbl_ozellik_ekle_durum"].ToString(), font, siyah, 55, y);
            //////////////                                    y = y + 5;

            //////////////                                }
            //////////////                            }

            //////////////                            #endregion
            //////////////                            y = y + Convert.ToInt32(dizayn68);

            //////////////                        }
            //////////////                        #endregion
            //////////////                    }

            //////////////                    #endregion

            //////////////                }
            //////////////            }
            //////////////            #endregion
            //////////////            e.Graphics.PageUnit = GraphicsUnit.Millimeter;

            //////////////            //font = new Font("Times New Roman", 11);
            //////////////            ////e.Graphics.DrawString("-----------------------------", font, siyah, Convert.ToInt32(dizayn64)+5, y);
            //////////////            //y = y + Convert.ToInt32(dizayn68);
            //////////////            //if (dizayn98 == "0")
            //////////////            //{
            //////////////            //    e.Graphics.DrawString(dizayn42, font, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
            //////////////            //}
            //////////////            //else
            //////////////            //{
            //////////////            //    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////            //    e.Graphics.DrawString(dizayn42 + " ", fontBold, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
            //////////////            //}
            //////////////            //if (ptoplam != "")
            //////////////            //    ptoplam = Convert.ToString(Convert.ToDecimal(ptoplam).ToString("#,##0.00"));
            //////////////            //e.Graphics.DrawString(ptoplam, font, siyah, Convert.ToInt32(dizayn45), y, drawFormat);
            //////////////            //if (pindirim != "0")
            //////////////            //{
            //////////////            //    y = y + Convert.ToInt32(dizayn68);
            //////////////            //    if (dizayn99 == "0")
            //////////////            //    {
            //////////////            //        e.Graphics.DrawString(dizayn47, font, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
            //////////////            //    }
            //////////////            //    else
            //////////////            //    {
            //////////////            //        Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////            //        e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
            //////////////            //    }

            //////////////            //    if (pindirim != "")
            //////////////            //        pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
            //////////////            //    e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn45), y, drawFormat);
            //////////////            //}
            //////////////            //if (podenmis != "0")
            //////////////            //{
            //////////////            //    y = y + Convert.ToInt32(dizayn68);
            //////////////            //    if (dizayn100 == "0")
            //////////////            //    {
            //////////////            //        e.Graphics.DrawString(dizayn52, font, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
            //////////////            //    }
            //////////////            //    else
            //////////////            //    {
            //////////////            //        Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////            //        e.Graphics.DrawString(dizayn52 + " ", fontBold, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
            //////////////            //    }

            //////////////            //    if (podenmis != "")
            //////////////            //        podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
            //////////////            //    e.Graphics.DrawString(podenmis, font, siyah, Convert.ToInt32(dizayn55), y, drawFormat);
            //////////////            //}
            //////////////            //string podenecek;
            //////////////            //podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim)));
            //////////////            //y = y + Convert.ToInt32(dizayn68);
            //////////////            //if (dizayn101 == "0")
            //////////////            //{
            //////////////            //    e.Graphics.DrawString(dizayn57, font, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
            //////////////            //}
            //////////////            //else
            //////////////            //{
            //////////////            //    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////            //    e.Graphics.DrawString(dizayn57 + " ", fontBold, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
            //////////////            //}

            //////////////            //if (podenecek != "")
            //////////////            //    podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
            //////////////            //e.Graphics.DrawString(podenecek, font, siyah, Convert.ToInt32(dizayn60), y, drawFormat);

            //////////////            //e.Graphics.DrawString("Ödenecek Tutar($)", font, siyah, Convert.ToInt32(dizayn58), y + 5, drawFormat);
            //////////////            //e.Graphics.DrawString("Ödenecek Tutar(€)", font, siyah, Convert.ToInt32(dizayn58), y + 10, drawFormat);
            //////////////            //e.Graphics.DrawString(lblDolar.Text, font, siyah, Convert.ToInt32(dizayn60), y + 5, drawFormat);
            //////////////            //e.Graphics.DrawString(lblEuro.Text, font, siyah, Convert.ToInt32(dizayn60), y + 10, drawFormat);
            //////////////            y = y + 10;
            //////////////            //y = y + Convert.ToInt32(dizayn68);
            //////////////            //if (dizayn96 == "0")
            //////////////            //{
            //////////////            //    e.Graphics.DrawString(dizayn39, font, siyah, Convert.ToInt32(dizayn40), y, drawFormat);
            //////////////            //}
            //////////////            //else
            //////////////            //{
            //////////////            //    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////            //    e.Graphics.DrawString(dizayn39 + " ", fontBold, siyah, Convert.ToInt32(dizayn40), y, drawFormat);
            //////////////            //}
            //////////////            //y = y + Convert.ToInt32(dizayn68);
            //////////////            //if (dizayn97 == "0")
            //////////////            //{
            //////////////            //    e.Graphics.DrawString(dizayn36, font, siyah, Convert.ToInt32(dizayn37), y, drawFormat);
            //////////////            //}
            //////////////            //else
            //////////////            //{
            //////////////            //    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////            //    e.Graphics.DrawString(dizayn36 + " ", fontBold, siyah, Convert.ToInt32(dizayn37), y, drawFormat);
            //////////////            //}
            //////////////        #endregion

            //////////////            sqlCon.Close();
            //////////////            sqlCon.Open();
            //////////////            SqlCommand mycmd27 = new SqlCommand("update sip_detay_tbl set sip_detay_alt_adisyon='1' " +
            //////////////            "where sip_detay_adisyon_no=@1", sqlCon);
            //////////////            mycmd27.Parameters.Clear();
            //////////////            mycmd27.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////            SqlDataAdapter myadpt27 = new SqlDataAdapter(mycmd27);


            //////////////        }
            //////////////    }
            //////////////}
            #endregion
            {
                sqlCon.Close();
                sqlCon.Open();
                #region tasarımı çek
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
                   ",[tbl_adisyon_dizayn_85],[tbl_adisyon_dizayn_86],[tbl_adisyon_dizayn_87]" +
                   ",[tbl_adisyon_dizayn_90],[tbl_adisyon_dizayn_91],[tbl_adisyon_dizayn_92],[tbl_adisyon_dizayn_93]," +
                   "[tbl_adisyon_dizayn_94],[tbl_adisyon_dizayn_95],[tbl_adisyon_dizayn_96],[tbl_adisyon_dizayn_97]," +
                   "[tbl_adisyon_dizayn_98],[tbl_adisyon_dizayn_99],[tbl_adisyon_dizayn_100],[tbl_adisyon_dizayn_101]" +
                   ",[tbl_adisyon_dizayn_102],[tbl_adisyon_dizayn_103]" +
                   "FROM [tbl_adisyon_dizayn] where tbl_adisyon_varsayilan='1' and " +
                   "tbl_adisyon_dizayn_tip_id='4' and tbl_adisyon_dizayn_durum='1'";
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
                    //sqlCon.Close();
                    //sqlCon.Open();
                    //SqlCommand mycmd3 = new SqlCommand("SELECT sum(odeme_tutar)as tutar FROM odeme_tbl where odeme_adisyon_no=@1 group by odeme_adisyon_no", sqlCon);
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

                    sqlCon.Close();
                    sqlCon.Open();
                    SqlCommand mycmd33 = new SqlCommand("select sum(sip_temp_tutar) as toptoplam from sip_temp_tbl " +
                "where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0' " +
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
                "where sip_detay_adisyon_no=@1 and sip_temp_durum='0' and "+sqlcumle , sqlCon);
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
                        e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn11 + " " + pgarson, fontBold, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
                    }
                    //////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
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
                    sqlCon.Close();
                    sqlCon.Open();
                    SqlCommand mycmd = new SqlCommand("select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
                        "sum(sip_temp_miktar)as toplam,sip_temp_porsiyon_miktar as adet,sum(sip_temp_tutar)as tutartoplam,sip_temp_porsiyon,sip_temp_alt_ad from sip_temp_tbl " +
                        "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id "+
                        "left join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id "+
                        "left join kategori on tbl_kategori_urun_kat_id=Kategori_id "+
                        "where stk_krt_yazdirilsin='1' and sip_temp_adisyon_no=@1 " +
                        "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' and sip_temp_durum='0' and  "+ sqlcumle+
                        "and (Kategori_Printer='" + atananyazici + "' or stk_krt_yazici='" + atananyazici + "') " +
                        " group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
                        "sip_temp_alt_id,sip_temp_miktar,sip_temp_porsiyon,sip_temp_porsiyon_miktar,sip_temp_alt_ad order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar", sqlCon);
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
                                if (tip == ".")
                                {
                                    e.Graphics.DrawString(dr["toplam"].ToString(), font2, siyah, Convert.ToInt32(dizayn64), y, drawFormat);
                                }
                                else
                                {//" "+pors+
                                    string adet = dr["adet"].ToString();
                                    adet = Convert.ToString(Convert.ToDecimal(adet).ToString("#,##0.##"));
                                    string toplam = dr["tutartoplam"].ToString();
                                    toplam = Convert.ToString(Convert.ToDecimal(toplam).ToString("#,##0.00#"));
                                    string miktar = dr["sip_temp_miktar"].ToString();
                                    miktar = Convert.ToString(Convert.ToDecimal(miktar).ToString("#,##0.##"));
                                    e.Graphics.DrawString(miktar + "      " +adet + pors , font2, siyah, Convert.ToInt32(dizayn64), y);
                                    //e.Graphics.DrawString(toplam, font2, siyah, Convert.ToInt32(dizayn66), y);
                                }

                                if (dr["sip_temp_alt_ad"].ToString().Length > 0)
                                {
                                    y = y + 5;
                                    e.Graphics.DrawString(dr["sip_temp_alt_ad"].ToString(), font2, siyah, 20, y);
                                }




                                #region ekstra ozellik ekleye bakılıyor
                                sqlCon.Close();
                                sqlCon.Open();
                                SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                    "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", sqlCon);
                                mycmd7.Parameters.Clear();
                                mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                                mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                string dsfdsf = dr["sip_temp_id"].ToString();
                                string etwt = dr["sip_temp_stk_krt_id"].ToString();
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
                                SqlCommand mycmd2 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
                                    "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
                                    "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
                                    "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
                                    "and ekstra_mlzm_ekle_sip_temp_id=@2", sqlCon);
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
                                        string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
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






                                sqlCon.Close();
                                sqlCon.Open();
                                //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                SqlCommand mycmd25 = new SqlCommand("select stk_krt_ad,sip_temp_menu_miktar from sip_temp_menu_tbl,stk_krt_tbl " +
                                "where sip_temp_menu_sip_temp_id=@1 and sip_temp_menu_icerik_id=stk_krt_id and sip_temp_menu_adisyon_no=@3", sqlCon);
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
                                sqlCon.Close();
                                sqlCon.Open();
                                //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2", sqlCon);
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
                                y = y + Convert.ToInt32(dizayn68);

                            #endregion

                            }
                        }
                    #endregion
                        #region karısık bas
                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
                        " left join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id "+
                        " left join kategori on tbl_kategori_urun_kat_id=Kategori_id "+
                        " where sip_temp_adisyon_no=@1 and sip_temp_durum='0' and sip_temp_stk_krt_id='1' "+
                        "and (Kategori_Printer='" + sonyazici + "' or stk_krt_yazici='" + sonyazici + "') " +
                        "group by sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar", sqlCon);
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
                                sqlCon.Close();
                                sqlCon.Open();
                                sqlCom.CommandText = "select stk_krt_id,stk_krt_ad from stk_krt_tbl inner join sip_temp_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_alt_id=@1 and sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "'";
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
                                        e.Graphics.DrawString(string.Format(" {0}    {1,5:#,###.00;-#,###.00}", "", Convert.ToDecimal(drkar["sip_temp_tutar"].ToString()).ToString("#,##0.00")), font2, siyah, Convert.ToInt32(dizayn66), y, drawFormat);
                                        y = y + Convert.ToInt32(dizayn68);
                                        #region ekstra ozellik ekleye bakılıyor
                                        sqlCon.Close();
                                        sqlCon.Open();
                                        SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                            "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_id=@3", sqlCon);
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

                                        sqlCon.Close();
                                        sqlCon.Open();
                                        SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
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
                                        e.Graphics.DrawString(karmiktar+"X1", font2, siyah, Convert.ToInt32(dizayn64), y + 5);
                                        //e.Graphics.DrawString(kartutar, font2, siyah, Convert.ToInt32(dizayn66), y + 5);
                                        #region ekstra ozellik ekleye bakılıyor
                                        sqlCon.Close();
                                        sqlCon.Open();
                                        SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id where ekstra_ekle_stk_krt_id=@4 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", sqlCon);
                                        mycmd7.Parameters.Clear();
                                        mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        mycmd7.Parameters.Add("@4", SqlDbType.VarChar).Value = dr12["sip_temp_alt_stk_krt_id"].ToString();
                                        mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                        mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                                        string asfadfg=dr11["sip_temp_stk_krt_id"].ToString();
                                        string asfdasfdf = dr11["sip_temp_id"].ToString();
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
                                                e.Graphics.DrawString(ozelad1, font2, siyah, 20, y);
                                                y = y + 5;

                                            }
                                        }
                                        sqlCon.Close();
                                        sqlCon.Open();
                                        //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2", sqlCon);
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
                                        sqlCon.Close();
                                        sqlCon.Open();
                                        //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        SqlCommand mycmd2 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
                                            "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
                                            "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
                                            "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
                                            "and ekstra_mlzm_ekle_sip_temp_id=@2", sqlCon);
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

                                        sqlCon.Close();
                                        sqlCon.Open();
                                        SqlCommand mycmd22 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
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
                                        sqlCon.Close();
                                        sqlCon.Open();
                                        SqlCommand mycmd13 = new SqlCommand("select * from tbl_ozellik_ekle inner join stk_krt_tbl on stk_krt_id=tbl_ozellik_ekle_urun_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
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

                        //font2 = new Font("Times New Roman", 11);
                        ////e.Graphics.DrawString("-----------------------------", font, siyah, Convert.ToInt32(dizayn64)+5, y);
                        //y = y + Convert.ToInt32(dizayn68);
                        //if (dizayn98 == "0")
                        //{
                        //    e.Graphics.DrawString(dizayn42, font, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
                        //}
                        //else
                        //{
                        //    Font fontBold = new Font("arial", 9, FontStyle.Bold);
                        //    e.Graphics.DrawString(dizayn42 + " ", fontBold, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
                        //}
                        //if (ptoplam != "")
                        //    ptoplam = Convert.ToString(Convert.ToDecimal(ptoplam).ToString("#,##0.00"));
                        //e.Graphics.DrawString(ptoplam, font, siyah, Convert.ToInt32(dizayn45), y, drawFormat);
                        //if (pindirim != "0")
                        //{
                        //    y = y + Convert.ToInt32(dizayn68);
                        //    if (dizayn99 == "0")
                        //    {
                        //        e.Graphics.DrawString(dizayn47, font, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
                        //    }
                        //    else
                        //    {
                        //        Font fontBold = new Font("arial", 9, FontStyle.Bold);
                        //        e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
                        //    }

                        //    if (pindirim != "")
                        //        pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
                        //    e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn45), y, drawFormat);
                        //}
                        //if (podenmis != "0")
                        //{
                        //    y = y + Convert.ToInt32(dizayn68);
                        //    if (dizayn100 == "0")
                        //    {
                        //        e.Graphics.DrawString(dizayn52, font, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
                        //    }
                        //    else
                        //    {
                        //        Font fontBold = new Font("arial", 9, FontStyle.Bold);
                        //        e.Graphics.DrawString(dizayn52 + " ", fontBold, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
                        //    }

                        //    if (podenmis != "")
                        //        podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
                        //    e.Graphics.DrawString(podenmis, font, siyah, Convert.ToInt32(dizayn55), y, drawFormat);
                        //}
                        //string podenecek;
                        //podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim)));
                        //y = y + Convert.ToInt32(dizayn68);
                        //if (dizayn101 == "0")
                        //{
                        //    e.Graphics.DrawString(dizayn57, font, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
                        //}
                        //else
                        //{
                        //    Font fontBold = new Font("arial", 9, FontStyle.Bold);
                        //    e.Graphics.DrawString(dizayn57 + " ", fontBold, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
                        //}

                        //if (podenecek != "")
                        //    podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
                        //e.Graphics.DrawString(podenecek, font, siyah, Convert.ToInt32(dizayn60), y, drawFormat);

                        //e.Graphics.DrawString("Ödenecek Tutar($)", font, siyah, Convert.ToInt32(dizayn58), y + 5, drawFormat);
                        //e.Graphics.DrawString("Ödenecek Tutar(€)", font, siyah, Convert.ToInt32(dizayn58), y + 10, drawFormat);
                        //e.Graphics.DrawString(lblDolar.Text, font, siyah, Convert.ToInt32(dizayn60), y + 5, drawFormat);
                        //e.Graphics.DrawString(lblEuro.Text, font, siyah, Convert.ToInt32(dizayn60), y + 10, drawFormat);
                        y = y + 10;

                        
                        y = y + Convert.ToInt32(dizayn68);
                        //if (dizayn96 == "0")
                        //{

                        for (int i = 0; i < (1); i++)
                        {
                            y = y + 10;
                            e.Graphics.DrawString(".", font, siyah, 0, y, drawFormat);
                        }
                           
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

                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmd27 = new SqlCommand("update sip_detay_tbl set sip_detay_alt_adisyon='1' " +
                        "where sip_detay_adisyon_no=@1", sqlCon);
                        mycmd27.Parameters.Clear();
                        mycmd27.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataAdapter myadpt27 = new SqlDataAdapter(mycmd27);


                    }
                }
            }
        }
        private void btnGonder_Click(object sender, EventArgs e)
        {
             
            KullaniciBul();
            frmAnaForm.gonderimtipi = "1";
            frmAnaForm.yazdirmasekli = "1";
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            gonderimtipi = "1";
            yazdirmasekli = "1";
            sqlcumle = "";
            int check = 0;
            for (int i = 0; i <= Convert.ToInt32(listMasaUrun.Items.Count.ToString()) - 1; i++)
            {

                if (listMasaUrun.Items[i].Checked==false)
                {
                    check = check + 1;
                }
            }
            int artir = 0;
             if (check > 0)
                {
                    sqlcumle = "(";
                    for (int i = 0; i <= Convert.ToInt32(listMasaUrun.Items.Count.ToString()) - 1; i++)
                    {
                                           
                        if (listMasaUrun.Items[i].Checked==false)
                        {
                            artir = artir + 1;
                            if (artir == check)
                            {
                                sqlcumle = sqlcumle + "  sip_temp_id=" + listMasaUrun.Items[i].SubItems[0].Text + ") ";
                            }
                            else
                            {
                                sqlcumle = sqlcumle + "  sip_temp_id=" + listMasaUrun.Items[i].SubItems[0].Text + " or ";
                            }
                        }

                    }
                }
              else
             {
                 sqlcumle = " 1=1 ";
             }
     


            if (frmAnaForm.gonderimtipi == "1")
            {
                #region yazıcılı gönder

                if (frmAnaForm.yazdirmasekli == "1")
                {
                    #region kategori seçili ise gonder bolumu
                    sqlCon.Close();
                    sqlCon.Open();
                    //SqlCommand mycmd7 = new SqlCommand("select Kategori_Grub,Kategori_Printer,"+
                    //" sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar from "+
                    //"sip_temp_tbl inner join " +
                    //"stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id inner join tbl_kategori_urun " +
                    //"on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on " +
                    //"Kategori_id=tbl_kategori_urun_kat_id where sip_temp_adisyon_no=@1 " +
                    //"and sip_temp_durum=@2 and stk_krt_yazdirilsin='1' group by Kategori_Grub,Kategori_Printer,"+
                    //" sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar", sqlCon);


                   


                    SqlCommand mycmd7 = new SqlCommand("select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id,Kategori_Printer,Kategori_Grub from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id inner join tbl_kategori_urun on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on Kategori_id=tbl_kategori_urun_kat_id where sip_temp_adisyon_no=@1 and sip_temp_durum='0' and stk_krt_yazdirilsin='1' and Kategori_Printer!='' and "+sqlcumle+" group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id,Kategori_Printer,Kategori_Grub", sqlCon);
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
                        sonyazici = "";
                        int sayac = 0;
                        foreach (DataRow dr7 in drc7)
                        {
                            ////////////    kategori = dr7["Kategori_Grub"].ToString();
                            ////////////    printeradi = dr7["Kategori_Printer"].ToString();
                            ////////////    printDocument1.PrinterSettings.PrinterName = dr7["Kategori_Printer"].ToString();
                            ////////////    //e.PageSettings.PrinterSettings.PrinterName="star2";
                            ////////////    //printPreviewDialog1.ShowDialog(this);
                            ////////////    //printDocument1.PrinterSettings.PrinterName = "SPR1";
                            ////////////    printDocument1.Print();
                            ////////////}
                            kategori = dr7["Kategori_Grub"].ToString();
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
                                    printDocument1.PrinterSettings.PrinterName = atananyazici;// sonyazici;
                                    atananyazici = sonyazici;
                                    printDocument1.Print();
                                    atananyazici = "";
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
                                printDocument1.PrinterSettings.PrinterName = atananyazici;// printeradi;
                                atananyazici = printeradi;
                                try
                                {
                                    printDocument1.Print();
                                }
                                catch
                                {
                                    return;
                                }
                                atananyazici = "";
                                sonyazici = printeradi;
                            }
                            sayac++;
                        }
                    }
                    #endregion
                    else
                    {

                        #region menu yazdırma bölümü
                        sqlCon.Close();
                        sqlCon.Open();

                        SqlCommand mycmdmenu = new SqlCommand("select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id from sip_temp_tbl " +
    "inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id " +
    " where sip_temp_adisyon_no=@1 and sip_temp_durum='0'  and stk_krt_menu='1' and stk_krt_yazdirilsin='0' group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id", sqlCon);
                        mycmdmenu.Parameters.Clear();
                        mycmdmenu.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        mycmdmenu.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
                        SqlDataAdapter myadptmenu = new SqlDataAdapter(mycmdmenu);

                        DataSet dsmenu = new DataSet();
                        myadptmenu.Fill(dsmenu);
                        DataRowCollection drcmenu = dsmenu.Tables[0].Rows;
                        int sayimenu = drcmenu.Count;

                        if (sayimenu > 0)
                        {

                            sqlCon.Close();
                            sqlCon.Open();
                            SqlCommand mycmdmenu1 = new SqlCommand("select stk_krt_yazici from sip_temp_tbl " +

                                " inner join menu_tnm_tbl on menu_tnm_urun_id=sip_temp_stk_krt_id " +
                                 " inner join stk_krt_tbl on stk_krt_id=menu_tnm_icerik_id" +
                                " where sip_temp_adisyon_no=@1 and sip_temp_durum=@2 and stk_krt_yazdirilsin='1'  group by stk_krt_yazici ", sqlCon);
                            mycmdmenu1.Parameters.Clear();
                            mycmdmenu1.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            mycmdmenu1.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
                            SqlDataAdapter myadptmenu1 = new SqlDataAdapter(mycmdmenu1);
                            DataSet dsmenu1 = new DataSet();
                            myadptmenu1.Fill(dsmenu1);
                            DataRowCollection drcmenu1 = dsmenu1.Tables[0].Rows;
                            int sayimenu1 = drcmenu1.Count;
                            if (sayimenu1 > 0)
                            {
                                string sonyazici2 = "";
                                int sayac2 = 0;
                                foreach (DataRow drmenu1 in drcmenu1)
                                {

                                    printeradi = drmenu1["stk_krt_yazici"].ToString();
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
                                            printDocument2.PrinterSettings.PrinterName = atananyazici;//sonyazici2;
                                            bekle = "1";
                                            atananyazici = sonyazici2;
                                            printDocument2.Print();
                                            atananyazici = "";
                                            sonyazici2 = printeradi;
                                        }
                                    }
                                    else
                                    {
                                        sonyazici2 = printeradi;
                                        ////////printDocument1.PrinterSettings.PrinterName = sonyazici;
                                    }
                                    if (sayac2 == drcmenu1.Count - 1)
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
                                        printDocument2.PrinterSettings.PrinterName = atananyazici;// printeradi;
                                        bekle = "1";
                                        atananyazici = printeradi;
                                        printDocument2.Print();
                                        atananyazici = "";
                                        sonyazici2 = printeradi;
                                    }
                                    sayac2++;

                                }
                                /////////printDocument1.Print();
                            }
                            #region menu içeriğine bak ve ona göre yazıcıya gönder

                            #endregion

                        }

                        #endregion



                        #region kategori seçili değilse bölümü
                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmd8 = new SqlCommand("select stk_krt_yazici from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_durum=@2 and stk_krt_yazdirilsin='1'  group by stk_krt_yazici ", sqlCon);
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
                                        printDocument1.PrinterSettings.PrinterName = atananyazici;// sonyazici2;
                                        atananyazici = sonyazici2;
                                        printDocument1.Print();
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
                                    printDocument1.PrinterSettings.PrinterName = atananyazici;// printeradi;
                                    sonyazici = printeradi;
                                    atananyazici = printeradi;
                                    printDocument1.Print();
                                    atananyazici = "";
                                    sonyazici2 = printeradi;
                                }
                                sayac2++;

                            }
                            /////////printDocument1.Print();
                        }
                        #endregion
                    }
                }
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "UPDATE sip_temp_tbl SET sip_temp_durum=@2 WHERE sip_temp_adisyon_no=@1 and sip_temp_durum=@3 and "+sqlcumle;
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
                sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
                if (sqlCom.ExecuteNonQuery() < 1)
                {
                    MessageBox.Show(Dil.MetinCevir("URUNLER_GONDERILMIS_DURUMDADIR"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    sqlCon.Close();
                }
                else
                {

                }
                #endregion
            }
            else if (frmAnaForm.gonderimtipi == "2")
            {
                #region direkt gönder hiç bir işleme bakma bile

                gondergoruntu();
                #endregion
            }
            else if (frmAnaForm.gonderimtipi == "0")
            {
                #region ekrana gonder seceneği
                ekrangonder();
                #endregion
            }
            //frmAnaForm.adisyonNo =
            MasaUrunDoldur();
            txtBarkod.Focus();
        }

        private void pnUrunler_Click(object sender, EventArgs e)
        {

        }

        private void listTabak_Click(object sender, EventArgs e)
        {
            if (listTabak.SelectedItems.Count > 0)
            {
                altSecildi = true;
                ustSecildi = false;
            }
        }

        private void listMasaUrun_DoubleClick(object sender, EventArgs e)
        {
            if (listMasaUrun.SelectedItems.Count > 0)
            {
                if (listMasaUrun.SelectedItems[0].SubItems[9].Text == "1")
                {
                    frmMenuDegisim.stk_krt_id = listMasaUrun.SelectedItems[0].SubItems[7].Text;
                    frmMenuDegisim.sip_temp_id = listMasaUrun.SelectedItems[0].SubItems[0].Text;
                    frmMenuDegisim.kategori_id = listMasaUrun.SelectedItems[0].SubItems[8].Text;
                    frmMenuDegisim.kullaniciId = aktifKullaniciId;
                    frmMenuDegisim frm = new frmMenuDegisim();
                    frm.lblUrunAd.Text = listMasaUrun.SelectedItems[0].SubItems[1].Text;
                    frm.ShowDialog();
                }
            }
        }

        private void ZorunluEkMalzemeVarMi(string stk_krt_id,string sip_temp_id)
        {
            //,double urunMiktar
            //SEÇİLEN ÜRÜN İÇİN+ZORUNLU OLAN+BU İŞLEMDE GEÇERLİ OLAN+SÜREKLİ OLAN 
            //VEYA TARİH ARALIĞINA DAHİL OLAN EKSTRA MALZEMELER NELER??? (KAMPANYA OLAN VEYA OLMAYANLARIN TÜMÜ)
            DataTable tablo = baglanti.TabloyaCek("select ekstra_urun_mlzm_id,ekstra_urun_mlzm_mlzm_id," +
                "ekstra_urun_mlzm_miktar,ekstra_urun_mlzm_birim_ad,ekstra_urun_mlzm_ek_fiyat," +
                "ekstra_urun_mlzm_kampanya AS kampanya " +
                "from ekstra_urun_mlzm_tbl where ekstra_urun_mlzm_stk_krt_id='" + stk_krt_id + "' "+
                "and substring(ekstra_urun_mlzm_islem_tip,1,1)='1' " +
                "and ekstra_urun_mlzm_zorunlu='1' and (ekstra_urun_mlzm_sure_tip='0' " +
                "or '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "' between ekstra_urun_mlzm_tarih1 " +
                "and ekstra_urun_mlzm_tarih2)");
            for (int s = 0; s < tablo.Rows.Count; s++)
            {
                //double mlzmMiktar = urunMiktar * Convert.ToDouble(tablo.Rows[s]["ekstra_urun_mlzm_miktar"].ToString());
                //double mlzmTutar = urunMiktar * Convert.ToDouble(tablo.Rows[s]["ekstra_mlzm_ekle_ek_fiyat"].ToString());
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "insert into ekstra_mlzm_ekle_tbl (ekstra_mlzm_ekle_stk_krt_id," +
                    "ekstra_mlzm_ekle_mlzm_id,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
                    "ekstra_mlzm_ekle_ek_fiyat,ekstra_mlzm_ekle_sip_temp_id,ekstra_mlzm_ekle_adsyon_no," +
                    "ekstra_mlzm_ekle_ek_kllnc_tnm_id,ekstra_mlzm_ekle_ek_kayit_zaman,ekstra_mlzm_ekle_kampanya,"+
                    "ekstra_mlzm_ekle_zorunlu) " +
                    "values ('" + stk_krt_id + "'," +
                    "'" + tablo.Rows[s]["ekstra_urun_mlzm_mlzm_id"].ToString() + "',"+
                    "'" + tablo.Rows[s]["ekstra_urun_mlzm_miktar"].ToString() + "'," +
                    "'" + tablo.Rows[s]["ekstra_urun_mlzm_birim_ad"].ToString() + "'," +
                    "'" + tablo.Rows[s]["ekstra_urun_mlzm_ek_fiyat"].ToString() + "',"+
                    "'" + sip_temp_id + "','" + frmAnaForm.adisyonNo + "'," +
                    "'" + aktifKullaniciId + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "',"+
                    "'" + tablo.Rows[s]["kampanya"].ToString() + "','1')";
                sqlCmd.ExecuteNonQuery();
                sqlCon.Close();
                ekfiyat = Convert.ToDouble(tablo.Rows[s]["ekstra_urun_mlzm_ek_fiyat"]);
                string sonId = baglanti.son_id("ekstra_mlzm_ekle_tbl", "ekstra_mlzm_ekle_id");
                baglanti.SipTempKmpTblInsert(sip_temp_id, frmAnaForm.adisyonNo, stk_krt_id,"3",tablo.Rows[s]["ekstra_urun_mlzm_mlzm_id"].ToString() ,tablo.Rows[s]["ekstra_urun_mlzm_miktar"].ToString() , tablo.Rows[s]["ekstra_urun_mlzm_ek_fiyat"].ToString(), aktifKullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), sonId);
            }
            if (tablo.Rows.Count > 0)
            {
                //baglanti.sqlCumlesiYolla("update sip_temp_tbl set sip_temp_kampanya='3' where sip_temp_id='"+sip_temp_id+"' and sip_temp_kampanya='0'");
                 sqlCon.Open();
                sqlCom.CommandText = "select sip_temp_tutar from sip_temp_tbl where sip_temp_id='" + sip_temp_id + "' and sip_temp_kampanya='0'";
                SqlDataReader dr = sqlCom.ExecuteReader();
                if (dr.Read())
                {
                    ilkfiyat = Convert.ToDouble(dr["sip_temp_tutar"]);
                }
                string lasttoplam="";
                lasttoplam = Convert.ToString(ilkfiyat + ekfiyat);
                sqlCon.Close();
                baglanti.sqlCumlesiYolla("update sip_temp_tbl set sip_temp_kampanya='3',sip_temp_tutar='"+lasttoplam+"' where sip_temp_id='" + sip_temp_id + "' and sip_temp_kampanya='0'");
            }
        }

        private void frmSiparis_FormClosing(object sender, FormClosingEventArgs e)
        {
            TumUrunlerSilindMi();
            
        }

        private void TumUrunlerSilindMi()
        {
            
            //EĞER MASADAKİ ÜRÜNLERİN TÜMÜ SİLİNMİŞSE, ADİSYONU İPTAL ET
             DataTable temp = new DataTable();
             Veritabani.ExecuteDataTable("select sip_temp_adisyon_no from sip_temp_tbl where sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "'", temp);
            if (temp.Rows.Count > 0)
            {

            }
            else
            {
                if (listMasaUrun.Items.Count == 0)
                {
                    baglanti.sqlCumlesiYolla("delete from sip_detay_tbl where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'");
                    baglanti.CariBakiyeSil(frmAnaForm.adisyonNo);
                    baglanti.HesapHareketSil(frmAnaForm.adisyonNo);
                    baglanti.OdemeTblSil(frmAnaForm.adisyonNo);
                }
            }
        }
        private void txtBarkod_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtBarkod.Text.Length > 0)
                {
                    miktar = "1";
                    BarkodUrunKod = txtBarkod.Text;
                    UrunBulBarkod(BarkodUrunKod, "0");
                }
            }
            miktar = "1";
        }
        private void UrunBulBarkod(string barkod, string barkodgram)
        {
            #region ÜRÜNÜN FİYATINI BUL
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select stk_krt_id,stk_krt_ad,stk_krt_satis_tur,stk_krt_satis_fiyat_1 from stk_krt_tbl " +
                "where stk_krt_barkod_1='" + barkod + "' and stk_krt_durum='1'";
            SqlDataReader mydr = sqlCmd.ExecuteReader();
            if (mydr.Read())
            {
                if (mydr["stk_krt_satis_tur"].ToString() == "0")//STK_KRT_TBL TABLOSUNDA SATIŞ TÜR="0" İSE ADET, "1" İSE GRAMAJ
                {
                    barkodgram = "1";
                }
                satisFiyat = Convert.ToString(Convert.ToDouble(mydr["stk_krt_satis_fiyat_1"].ToString()) * Convert.ToDouble(barkodgram));
                //satisfiyat1 = satisfiyat;
                txtSatisFiyat.Text = satisFiyat;
                urunAd = mydr["stk_krt_ad"].ToString();
                urunId = mydr["stk_krt_id"].ToString();
                //////urun_id = mydr.GetString(0).ToString();
                tempUrunId = mydr["stk_krt_id"].ToString();
                UrunEkle(barkodgram);//////uruneklemasa(barkodgram);
                txtBarkod.Text = "";

            }
            else
            {
                if (txtBarkod.Text.Length == 13)
                {
                    BarkodUrunKod = txtBarkod.Text.Substring(0, 7);
                    BarkodUrunKilo = Convert.ToString(Convert.ToInt32(txtBarkod.Text.Substring(7, 5)));
                }

                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "select stk_krt_id,stk_krt_ad,stk_krt_satis_tur,stk_krt_satis_fiyat_1 " +
                    "from stk_krt_tbl  " +
                    "where stk_krt_barkod_1='" + BarkodUrunKod + "' and stk_krt_durum='1'";
                SqlDataReader mydr1 = sqlCmd.ExecuteReader();
                if (mydr1.Read())
                {
                    if (mydr1["stk_krt_satis_tur"].ToString() == "0")//STK_KRT_TBL TABLOSUNDA SATIŞ TÜR="0" İSE ADET, "1" İSE GRAMAJ
                    {
                        barkodgram = "1";
                    }
                    else
                    {
                        barkodgram = BarkodUrunKilo;
                    }

                    satisFiyat = Convert.ToString(Convert.ToDouble(mydr1["stk_krt_satis_fiyat_1"].ToString()) * Convert.ToDouble(barkodgram));
                    //satisfiyat1 = satisfiyat;
                    txtSatisFiyat.Text = satisFiyat;
                    urunAd = mydr1["stk_krt_ad"].ToString();
                    urunId = mydr1["stk_krt_id"].ToString();
                    tempUrunId = mydr1["stk_krt_id"].ToString();
                    UrunEkle(barkodgram);//////uruneklemasa(barkodgram);
                    txtBarkod.Text = "";
                }
            }
            txtBarkod.Text = "";
            #endregion
        }
        private void tabTanim_Click(object sender, EventArgs e)
        {

        }

        private void txtBarkod_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtBarkod.Text.Length > 0)
                {
                    miktar = "1";
                    BarkodUrunKod = txtBarkod.Text;
                    UrunBulBarkod(BarkodUrunKod, "0");
                }
            }
            miktar = "1";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmFiyatGor.tip = "1";
            frmFiyatGor frm = new frmFiyatGor();
            frm.ShowDialog();
            
        }

        private void printDocument2_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            sqlCon.Close();
            sqlCon.Open();
            #region tasarımı çek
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
               ",[tbl_adisyon_dizayn_85],[tbl_adisyon_dizayn_86],[tbl_adisyon_dizayn_87]" +
               ",[tbl_adisyon_dizayn_90],[tbl_adisyon_dizayn_91],[tbl_adisyon_dizayn_92],[tbl_adisyon_dizayn_93]," +
               "[tbl_adisyon_dizayn_94],[tbl_adisyon_dizayn_95],[tbl_adisyon_dizayn_96],[tbl_adisyon_dizayn_97]," +
               "[tbl_adisyon_dizayn_98],[tbl_adisyon_dizayn_99],[tbl_adisyon_dizayn_100],[tbl_adisyon_dizayn_101]" +
               ",[tbl_adisyon_dizayn_102],[tbl_adisyon_dizayn_103]" +
               "FROM [tbl_adisyon_dizayn] where tbl_adisyon_varsayilan='1' and " +
               "tbl_adisyon_dizayn_tip_id='4' and tbl_adisyon_dizayn_durum='1'";
            #endregion
            SqlDataReader mysqlrdrprint = sqlCom.ExecuteReader();
            // SqlDataReader mysqlrdr = sqlCom.ExecuteReader();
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


                sqlCon.Close();
                sqlCon.Open();
                SqlCommand mycmd33 = new SqlCommand("select sum(sip_temp_tutar) as toptoplam from sip_temp_tbl " +
            "where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'" +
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

                    }
                }
                SqlCommand mycmd1 = new SqlCommand("select kullanici_ad,sip_detay_tutar,masa_ad,sip_detay_alt_adisyon," +
            "sip_detay_adisyon_no,sip_detay_indirim_tutar,sip_detay_kuver_adet,sip_detay_acilis_tarih " +
            "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
            "inner join masa_tbl on masa_id=sip_detay_masa_id inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no " +
            "where sip_detay_adisyon_no=@1 and sip_temp_durum='0'", sqlCon);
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
                    e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
                }
                else
                {
                    Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                    e.Graphics.DrawString(dizayn11 + " " + pgarson, fontBold, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
                }
                //////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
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
                sqlCon.Close();
                sqlCon.Open();
                SqlCommand mycmd = new SqlCommand();
                mycmd.Connection = sqlCon;
                mycmd.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
                    "sum(sip_temp_miktar)as toplam,sip_temp_porsiyon_miktar as adet,sum(sip_temp_tutar)as tutartoplam,sip_temp_porsiyon,menu_tnm_icerik_id,menu_tnm_urun_id from sip_temp_tbl " +
                    " inner join menu_tnm_tbl ON menu_tnm_urun_id = sip_temp_stk_krt_id " +
                    " INNER JOIN stk_krt_tbl ON menu_tnm_icerik_id = stk_krt_id" +
                    " left join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id " +
                    " left join kategori on tbl_kategori_urun_kat_id=Kategori_id " +
                    "where stk_krt_yazdirilsin='1' and sip_temp_adisyon_no=@1 " +
                    "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' and sip_temp_durum='0' " +
                    "and (Kategori_Printer='" + atananyazici + "' or stk_krt_yazici='" + atananyazici + "') " +
                    "group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
                    "sip_temp_alt_id,sip_temp_miktar,sip_temp_porsiyon,sip_temp_porsiyon_miktar,menu_tnm_icerik_id,menu_tnm_urun_id order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar";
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

                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmdisim = new SqlCommand();
                        mycmdisim.Connection = sqlCon;
                        mycmdisim.CommandText = "select * from menu_tnm_tbl inner join stk_krt_tbl on menu_tnm_urun_id = stk_krt_id" +
                                                " where menu_tnm_urun_id=@1";



                        mycmdisim.Parameters.Clear();
                        mycmdisim.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["menu_tnm_urun_id"].ToString();

                        mysqlrdrprint = mycmdisim.ExecuteReader();
                        if (mysqlrdrprint.Read())
                        {
                            adisim = mysqlrdrprint["stk_krt_ad"].ToString().Replace("ü", "u");
                            adisim = mysqlrdrprint["stk_krt_ad"].ToString().Replace("Ü", "U");
                            adisim = adisim.Replace("ö", "o");
                            adisim = adisim.Replace("Ö", "O");
                            adisim = adisim.Replace("İ", "I");
                            adisim = adisim.Replace("ı", "i");
                            adisim = adisim.Replace("Ğ", "G");
                            adisim = adisim.Replace("ğ", "g");
                            adisim = adisim.Replace("Ş", "S");
                            adisim = adisim.Replace("ş", "s");
                            adisim = adisim.Replace("Ç", "C");

                        }
                        else
                        {
                            adisim = "";
                        }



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


                            string tip = "";

                            tip = dr["toplam"].ToString();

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
                        
                            e.Graphics.DrawString(adisim, font2, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
                            y = y + 5;
                            e.Graphics.DrawString(ad, font2, siyah, Convert.ToInt32(dizayn62) + 5, y, drawFormat);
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
                                e.Graphics.DrawString(miktar + "      " + adet + pors, font2, siyah, Convert.ToInt32(dizayn64), y);
                                //e.Graphics.DrawString(toplam, font2, siyah, Convert.ToInt32(dizayn66), y);
                            }


                            #region ekstra ozellik ekleye bakılıyor
                            sqlCon.Close();
                            sqlCon.Open();
                            SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", sqlCon);
                            mycmd7.Parameters.Clear();
                            mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                            mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                            string dsfdsf = dr["sip_temp_id"].ToString();
                            string etwt = dr["sip_temp_stk_krt_id"].ToString();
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
                            SqlCommand mycmd2 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
                                "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
                                "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
                                "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
                                "and ekstra_mlzm_ekle_sip_temp_id=@2", sqlCon);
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
                                    string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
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








                            sqlCon.Close();
                            sqlCon.Open();
                            //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                            SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2", sqlCon);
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
                            y = y + Convert.ToInt32(dizayn68) + 3;

                        #endregion

                        }
                    }
                #endregion

                    e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                    y = y + 10;

                #endregion

                    sqlCon.Close();
                    sqlCon.Open();
                    SqlCommand mycmd27 = new SqlCommand("update sip_detay_tbl set sip_detay_alt_adisyon='1' " +
                    "where sip_detay_adisyon_no=@1", sqlCon);
                    mycmd27.Parameters.Clear();
                    mycmd27.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataAdapter myadpt27 = new SqlDataAdapter(mycmd27);


                }
            }

     
            bekle = "0";
        }

        private void pnKategori_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {
            ozelfiyatadet = "1";
            txtfiyatbelirt.Deger = txtfiyatbelirt.Deger + ozelfiyatadet;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            ozelfiyatadet = "2";
            txtfiyatbelirt.Deger = txtfiyatbelirt.Deger + ozelfiyatadet;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            ozelfiyatadet = "3";
            txtfiyatbelirt.Deger = txtfiyatbelirt.Deger + ozelfiyatadet;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            ozelfiyatadet = "4";
            txtfiyatbelirt.Deger = txtfiyatbelirt.Deger + ozelfiyatadet;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            ozelfiyatadet = "5";
            txtfiyatbelirt.Deger = txtfiyatbelirt.Deger + ozelfiyatadet;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            ozelfiyatadet = "6";
            txtfiyatbelirt.Deger = txtfiyatbelirt.Deger + ozelfiyatadet;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ozelfiyatadet = "7";
            txtfiyatbelirt.Deger = txtfiyatbelirt.Deger + ozelfiyatadet;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ozelfiyatadet = "8";
            txtfiyatbelirt.Deger = txtfiyatbelirt.Deger + ozelfiyatadet;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ozelfiyatadet = "9";
            txtfiyatbelirt.Deger = txtfiyatbelirt.Deger + ozelfiyatadet;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ozelfiyatadet = "0";
            txtfiyatbelirt.Deger = txtfiyatbelirt.Deger + ozelfiyatadet;
        }

        private void button2_Click(object sender, EventArgs e)
        {

            txtfiyatbelirt.Deger = "0";
        }

        private void btnindirim_Click(object sender, EventArgs e)
        {
            if (listMasaUrun.SelectedItems.Count > 0)
            {

                frmAnaForm.urunbazliindirim = listMasaUrun.SelectedItems[0].SubItems[0].Text;
                frmAnaForm.kullaniciIslem = "81";//indirim
                frmKullaniciGiris frm = new frmKullaniciGiris();
                frm.ShowDialog();


                frmAnaForm.kullaniciIslem = "";


                MasaUrunDoldur();
                SipDetayUpdate("0");
            }
            else
            {
                MessageBox.Show("İndirim yapılacak ürünü seçiniz.", "Dikkat");
            }
        }

       

    }
}
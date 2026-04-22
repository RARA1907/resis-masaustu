using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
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
using System.Linq;


namespace RESISFRONT
{
    public partial class frmHizliSatis : Form
    {
        public frmHizliSatis()
        {
            InitializeComponent();
            this.Shown += FrmHizliSatis_Shown;
            this.Resize += FrmHizliSatis_Resize;
        }

        /// <summary>Kategori / ürün butonlarını panel genişliğine göre sütunlar halinde yeniden yerleştirir. maxColumns: 0 = sınır yok.</summary>
        private static void RelayoutFlowButtons(Panel panel, int minBtnWidth, int minBtnHeight, int padding, int gap, int maxColumns = 0)
        {
            var buttons = panel.Controls.OfType<Button>().OrderBy(b => b.TabIndex).ToList();
            if (buttons.Count == 0)
                return;
            int innerW = Math.Max(minBtnWidth, panel.ClientSize.Width - 2 * padding);
            int cols = Math.Max(1, (innerW + gap) / (minBtnWidth + gap));
            if (maxColumns > 0)
                cols = Math.Min(cols, maxColumns);
            int btnW = (innerW - gap * (cols - 1)) / cols;
            while (btnW < 52 && cols > 1)
            {
                cols--;
                btnW = (innerW - gap * (cols - 1)) / cols;
            }
            int btnH = minBtnHeight;
            int rows = (buttons.Count + cols - 1) / cols;
            int contentH = padding * 2 + rows * btnH + Math.Max(0, rows - 1) * gap;
            panel.AutoScrollMinSize = new Size(0, contentH);

            int wCell = Math.Max(52, btnW);
            for (int i = 0; i < buttons.Count; i++)
            {
                int col = i % cols;
                int row = i / cols;
                var btn = buttons[i];
                btn.Size = new Size(wCell, btnH);
                btn.Location = new Point(padding + col * (wCell + gap), padding + row * (btnH + gap));
            }
        }

        private void FrmHizliSatis_Shown(object sender, EventArgs e)
        {
            RelayoutFlowButtons(pnListe, 130, 72, 10, 10, 5);
            RelayoutFlowButtons(pnlurun, 130, 96, 10, 10, 5);
        }

        private void FrmHizliSatis_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized)
                return;
            RelayoutFlowButtons(pnListe, 130, 72, 10, 10, 5);
            RelayoutFlowButtons(pnlurun, 130, 96, 10, 10, 5);
        }

        string adisim;
        public static double indirim_ekle = 0;
        public static string sip_temp_sira = "0";
        public static string indirim_urun_id = "";
        public static string bekle = "0";
        public static string hesapmakinasitutar = "";
        public static string hesapmakinasiaktar = "";
        private string porsiyondur = "0";
        private string urunFiyatBilgi, artiDurum, tempUrunId = "";
        public static string kategoriId = "0";
        public static string urunId = "0";
        public static string urunAd = "";
        public static string sip_temp_id, ekleme, deger1, procedureIci,atananyazici = "";
        public double tutar, tutar2;
        public double ilkfiyat, ekfiyat=0;
        private string happy, satisFiyat = "0";
        public string kacAdet = "0";
        private string BarkodUrunKod, BarkodUrunKilo;
        bool ustSecildi = false;
        bool altSecildi = false;
        string secilenUstKayitId = "";
        private string SecilenOdemeTip = "1";
        private string SecilenKaynakId = "0";
        private DataTable krediTbl = new DataTable();

        private int _hizliUrunSonTiklananKolon = -1;
        private bool _klavyeAcildi = false;

        private sealed class HizliUrunAnaTag
        {
            public string SipTempId;
            public string StkId;
            public double SipSatirToplami;
            public SipTempFiyatOzetiSonuc OzetCache;
            public bool OzetAcik;
        }

        private sealed class HizliUrunDetayTag
        {
            public string AnaSipTempId;
        }
        private DataTable cekTbl = new DataTable();
        private DataTable musteriTbl = new DataTable();
        private string AdisyonAcik = "HAYIR";
        private string adkul, pkuver, pgarson, masaadi, garsonadi, pmasa, pindirim, x2, y1, y2,pors,porsiyonmu;//ilkay
        private static int y;
        public static int sayac_no;
        public static string siparisno, gonderimtipi, yazdirmasekli, kategori, printeradi, adadi, ad, musterikod;//ilkay
        public static string yetki, kuver, garsonAd, kuverSayi, simdi, masaAcilisSaat, adisyonDeger = "";
        public static string aktifMasaId, aktifMasaAd, aktifMasaId2 = "";
        private string MasaAcik = "HAYIR";
        private string printerAd,suankiprinter = "";
        private string kampanya = "0";
        private string kampanyasizTutar = "0";
        private string deger = "";
        private string miktar = "";
        private string durum = "";
        string sonyazici = "";
        private string onbasimkontrol = "0";
        private string urunkontrol,suankisatir,devamkontrol= "";
        private static decimal indirimtutarivar = 0;

        

        private void btnCikis_Click(object sender, EventArgs e)
        {
            CustomerScreenManager.Instance.BeklemeModu();
            MusteriEkraniBildirTemizleBekle();
            if (frmAnaForm.islemAcilis == "1")
            {
                Application.Exit();
            }
            else
            {
                this.Close();
            }
        }

        private void ButonDurumGuncelle()
        {
            btnMusteriEkrani.Visible = (frmAnaForm.sirket_customer_durum == "1");

            if (CustomerScreenManager.Instance.EkranAcikMi())
            {
                btnMusteriEkrani.Text = "✅ Müşteri Ekranı Açık";
                btnMusteriEkrani.BackColor = Color.FromArgb(152, 210, 180);
            }
            else
            {
                btnMusteriEkrani.Text = "🖥️ Müşteri Ekranı Aç";
                btnMusteriEkrani.BackColor = Color.FromArgb(168, 205, 240);
            }
        }

        private void btnMusteriEkrani_Click(object sender, EventArgs e)
        {
            if (!CustomerScreenManager.Instance.EkranAcikMi())
            {
                if (string.IsNullOrWhiteSpace(frmAnaForm.kullaniciId) ||
                    !int.TryParse(frmAnaForm.kullaniciId.Trim(), out var kid))
                {
                    MessageBox.Show(
                        "Müşteri ekranı için geçerli kullanıcı (kasiyer) seçili değil.",
                        "Müşteri ekranı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                var url = CustomerDisplayService.BuildMusteriEkraniWebViewUrl(kid);
                CustomerScreenManager.Instance.AcMusteriEkrani(url);
            }
            else
            {
                CustomerScreenManager.Instance.BeklemeModu();
            }
            ButonDurumGuncelle();
        }

        public bool FindAndKillProcess(string name)
        {
            //here we're going to get a list of all running processes on
            //the computer
            foreach (Process clsProcess in Process.GetProcesses())
            {
                //now we're going to see if any of the running processes
                //match the currently running processes by using the StartsWith Method,
                //this prevents us from incluing the .EXE for the process we're looking for.
                //. Be sure to not
                //add the .exe to the name you provide, i.e: NOTEPAD,
                //not NOTEPAD.EXE or false is always returned even if
                //notepad is running
                if (clsProcess.ProcessName.StartsWith(name))
                {
                    //since we found the proccess we now need to use the
                    //Kill Method to kill the process. Remember, if you have
                    //the process running more than once, say IE open 4
                    //times the loop thr way it is now will close all 4,
                    //if you want it to just close the first one it finds
                    //then add a return; after the Kill
                    clsProcess.Kill();
                    //process killed, return true
                    return true;
                }
            }
            //process not found, return false
            return false;
        }

        private static string servisbedeli = "0";
        private void frmHizliSatis_Load(object sender, EventArgs e)
        {

            frmAnaForm.formacikmi = "1";
            Kutuphane.TumKontrolleriCevir(this.Controls);

            //frmAnaForm.adisyonNo = "0";
            if (frmAnaForm.konfeksiyon == "0")
            {
                frmAnaForm.CallerIdEkranKucult();
            }
            //string this.StartPosition;
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCon.ConnectionString = baglanti.adres2();
            txtBarkod.Focus();
            if (frmAnaForm.krediAyrintili == true)
            {
                #region KREDİ KARTI TABLOSU
                DataColumn clmnKredi1 = new DataColumn();
                clmnKredi1.ColumnName = "id";
                DataColumn clmnKredi2 = new DataColumn();
                clmnKredi2.ColumnName = "ad";
                krediTbl.Columns.Add(clmnKredi1);
                krediTbl.Columns.Add(clmnKredi2);
                cmbBanka.DataSource = krediTbl;
                cmbBanka.DisplayMember = "ad";
                cmbBanka.ValueMember = "id";
                #endregion
            }
            if (frmAnaForm.cekAyrintili == true)
            {
                #region ÇEK TABLOSU
                DataColumn clmnCek1 = new DataColumn();
                clmnCek1.ColumnName = "id";
                DataColumn clmnCek2 = new DataColumn();
                clmnCek2.ColumnName = "ad";
                cekTbl.Columns.Add(clmnCek1);
                cekTbl.Columns.Add(clmnCek2);
                cmbCek.DataSource = cekTbl;
                cmbCek.DisplayMember = "ad";
                cmbCek.ValueMember = "id";
                #endregion
            }
            #region MÜŞTERİ TABLOSU
            DataColumn clmnMusteri1 = new DataColumn();
            clmnMusteri1.ColumnName = "id";
            DataColumn clmnMusteri2 = new DataColumn();
            clmnMusteri2.ColumnName = "ad";
            musteriTbl.Columns.Add(clmnMusteri1);
            musteriTbl.Columns.Add(clmnMusteri2);
            cmbMusteri.DataSource = musteriTbl;
            cmbMusteri.DisplayMember = "ad";
            cmbMusteri.ValueMember = "id";
            #endregion

            KategoriDoldur();
            YeniSatis();
            MusteriEkraniBildirHizliSatisAcildi();
            txtAdet.Text = "1";
            //MessageBox.Show("Adisyon no=" + frmAnaForm.adisyonNo);
            //frmAnaForm.adisyonNo = lblAdisyonNo.Text;
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select tbl_sayac_no from tbl_sayac";
            SqlDataReader SqlRdr = sqlCom.ExecuteReader();
            if (SqlRdr.Read())
            {
                sayac_no = Convert.ToInt32(SqlRdr["tbl_sayac_no"].ToString()) + 1;
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "update tbl_sayac set tbl_sayac_no='" + sayac_no + "'";
                sqlCom.ExecuteNonQuery();
            }
            else
            {
                sayac_no = 1;
            }
            if (frmAnaForm.konfeksiyon == "0")
            {
                label27.Text = sayac_no.ToString();
            }
            //sqlCon.Close();
            //sqlCon.Open();
            //sqlCom.Comm
            YetkiKontrol();
            if (frmAnaForm.konfeksiyon=="0")
            {
               kisayolTusYetkileri();
               pctLogoResis.Visible = false;
               pctLogo.Visible = false;
            }
            else
            {
                btnYarimPor.Visible = false;
                btnBirPor.Visible = false;
                btnBirBucukPor.Visible = false;
                btnDublePor.Visible = false;
                label4.Text = "GÖREVLİ";
                label3.Text = "İŞ. TUTAR";
                label22.Text = "EL İŞ. NO";
                label23.Text = "İŞLEM NO";
                //listUrun.Columns[1].Width = 277;
                //listUrun.Columns[2].Width = 0;
                label27.Visible = false;
                label28.Visible = false;
                btnGonder.Visible = false;
                btnArti.Visible = false;
                btngider.Visible = true;
                btnAdisyon.Location = new Point(604, 462);
                btnAdisyon.Text = Dil.MetinCevir("FİYAT SEÇİM");
                button1.Size=new Size(133,67);
                btnAdisyon.Enabled = true;
                button1.Location = new Point(465,462);
                txtElAdisyonNo.Visible = false;
                label22.Visible = false;
                btnIade.Visible = false;
                btnIade.Enabled = false;
                btnOzellik.Location = new Point(602, 590);
                btnIndirim.Location = new Point(604, 525);
                pctLogo.Visible = true;
               // pctLogoResis.Visible=true;
                logoGetir();
                label29.Visible = true;
                btnKategori.Visible = true;
                label29.Text = "TEKSİS " + baglanti.versiyon;
            }
            if (frmAnaForm.islemAcilis == "1")
            {
                button3.Visible = true;
            }
            ApplyHizliSatisTheme();
            ButonDurumGuncelle();
            InitializeKurTanimPanel();
            InitializeHizliFullscreenLayout();
        }

        private void txtAd_Click(object sender, EventArgs e)
        {
            AcKlawye((TextBox)sender);
        }

        private void AcKlawye(TextBox hedef)
        {
            if (_klavyeAcildi)
                return;
            _klavyeAcildi = true;
            try
            {
                frmAnaForm.ozellikekle = hedef.Text;
                frmKlawye frm = new frmKlawye();
                frm.ShowDialog();
                if (frm.DialogResult == DialogResult.OK)
                {
                    hedef.Text = frmAnaForm.ozellikekle;
                    frmAnaForm.ozellikekle = "";
                }
            }
            finally
            {
                _klavyeAcildi = false;
            }
        }

        private void logoGetir()
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select sirket_logo_adres,sirket_paket_islem,sirket_hizli_satis_islem," +
                "sirket_kredi_ayrinti,sirket_cek_ayrinti,sirket_caller_id,sirket_onyuz_kullanici_kontrol," +
                "sirket_alan_kod,sirket_adisyon_kes,sirket_iade_form_bas,sirket_on_yuz_kisayol,sirket_customer_durum " +
                "from sirket_tbl order by sirket_id asc";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            if (dr.Read())
            {
                CustomerDisplayService.RefreshFromSirketReader(dr);
                try
                {
                    if (dr["sirket_logo_adres"].ToString() != "")
                    {
                        pctLogo.Image = Image.FromFile(dr["sirket_logo_adres"].ToString());
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCmd.CommandText = "select sirket_logo_adres,sirket_paket_islem,sirket_hizli_satis_islem," +
                "sirket_kredi_ayrinti,sirket_cek_ayrinti,sirket_caller_id,sirket_onyuz_kullanici_kontrol," +
                "sirket_alan_kod,sirket_adisyon_kes,sirket_iade_form_bas,sirket_on_yuz_kisayol,sirket_customer_durum " +
                "from sirket_tbl order by sirket_id asc";
                        SqlDataReader drLogo = sqlCmd.ExecuteReader();
                        if (drLogo.Read())
                        {
                            try
                            {
                                if (drLogo["sirket_logo_adres"].ToString() != "")
                                {
                                    pctLogo.Image = Image.FromFile(drLogo["sirket_logo_adres"].ToString());
                                   // pctLogoResis.Visible = true;
                                }
                                else
                                {
                                    pctLogo.Image = RESISFRONT.Properties.Resources.resis8;
                                    pctLogoResis.Visible = false;
                                }
                            }
                            catch
                            {
                                pctLogo.Image = RESISFRONT.Properties.Resources.resis8;
                                pctLogoResis.Visible = false;
                            }
                        }
                        else
                        {
                            pctLogo.Image = RESISFRONT.Properties.Resources.resis8;
                            pctLogoResis.Visible = false;
                        }
                    }
                }
                catch
                {
                    pctLogo.Image = RESISFRONT.Properties.Resources.resis8;
                    pctLogoResis.Visible = false;
                }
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

        private static string kullaniciId;
        private void YetkiKontrol()
        {
            kullaniciId = frmAnaForm.kullaniciId;
            baglanti.kullaniciYetkiKontrolButon(kullaniciId, "1", btnAdisyon, "3");
            baglanti.kullaniciYetkiKontrolButon(kullaniciId, "8", btnGonder, "3");
            baglanti.kullaniciYetkiKontrolButon(kullaniciId, "11", btnIndirim, "3");
            baglanti.kullaniciYetkiKontrolButon(kullaniciId, "6", btnHesapKapat, "3");
            baglanti.kullaniciYetkiKontrolButon(kullaniciId, "14", btnIade, "3");
        }

        private void KategoriDoldur()
        {
            #region HIZLI SATIŞTA ÇIKMASI İSTENEN KATEGORİLERİ BUL VE HER BİR KATEGORİ İÇİN BUTON OLUŞTUR
            int index = 0;

            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            pnListe.Controls.Clear();
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select Kategori_id,Kategori_Ad,Kategori_renk from kategori " +
                "where Kategori_Grub='6' and Kategori_goster='1' order by Kategori_sira";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                #region BUTON OLUŞTUR
                Button btn = new Button();
                pnListe.Controls.Add(btn);
                btn.Name = dr["Kategori_id"].ToString();
                btn.Tag = dr["Kategori_id"].ToString();
                //if (dr["Kategori_renk"].ToString()==null)
                //btn.BackColor = System.Drawing.Color.Coral;//FromArgb(((int)(((byte)(125)))), ((int)(((byte)(172)))), ((int)(((byte)(255)))));//System.Drawing.Color.SkyBlue;
                //else
                //{
                    
                //    //  int ri = Int32.Parse(dr["Kategori_renk"].ToString(), System.Globalization.NumberStyles.HexNumber);

                //                btn.BackColor = Color.FromArgb(ri);
                    
                    

                //}

                if ((dr["Kategori_renk"].ToString() == null) || (dr["Kategori_renk"].ToString() == ""))
                    btn.BackColor = System.Drawing.Color.Coral;//FromArgb(((int)(((byte)(125)))), ((int)(((byte)(172)))), ((int)(((byte)(255)))));//System.Drawing.Color.SkyBlue;
                else
                {

                    //int ri = Int32.Parse(dr["Kategori_renk"].ToString(), System.Globalization.NumberStyles.HexNumber);

                    btn.BackColor = Color.FromName(dr["Kategori_renk"].ToString());// Color.FromArgb(ri);



                }
                btn.ForeColor = System.Drawing.Color.Black;
                btn.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold);
                btn.Text = dr["Kategori_Ad"].ToString();
                btn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                btn.FlatStyle = FlatStyle.Flat;
                btn.TabIndex = index;
                index++;
                btn.Click += new EventHandler(KategoriSec);
                #endregion
            }
            sqlCon.Close();
            #endregion
        }

        private void KategoriSec(object sender, System.EventArgs e)
        {
            kategoriId = ((Control)sender).Name.ToString();
            UrunDoldur(kategoriId);
        }
        private void UrunDoldur(string ktgrId)
        {
            #region SEÇİLEN KATEGORİYE AİT ÜRÜNLERİ BUL VE HER BİR ÜRÜN İÇİN BUTON OLUŞTUR
            int index = 0;

            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            HizliUnregisterPanelChildren(pnlurun);
            pnlurun.Controls.Clear();
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select stk_krt_id,stk_krt_ad,stk_krt_renk,stk_krt_satis_fiyat_1 from stk_krt_tbl inner join tbl_kategori_urun " +
                "on tbl_kategori_urun_urun_id=stk_krt_id where tbl_kategori_urun_kat_id='" + ktgrId + "' " +
                "and stk_krt_durum='1' order by tbl_kategori_urun_sira_no asc";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                #region BUTON OLUŞTUR
                Button btn = new Button();
                pnlurun.Controls.Add(btn);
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
                btn.Font = new System.Drawing.Font("Arial", 10.5F, System.Drawing.FontStyle.Bold);
                string ad = dr["stk_krt_ad"].ToString();
                string fiyatStr = SiparisUrunFiyatYazisi(dr["stk_krt_satis_fiyat_1"]);
                btn.Text = ad + Environment.NewLine + fiyatStr;
                btn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                btn.FlatStyle = FlatStyle.Flat;
                //btn.Click += new EventHandler(UrunIdAl);
                btn.Click += new EventHandler(UrunAl);
                btn.TabIndex = index;
                index++;
                HizliRegisterDynamicControl(btn);
                #endregion
            }
            sqlCon.Close();
            HizliApplyLayoutIfReady();
            #endregion
        }

        private static string SiparisUrunFiyatYazisi(object dbVal)
        {
            if (dbVal == null || dbVal == DBNull.Value)
                return "0,00 ₺";
            double v = 0;
            string s = dbVal.ToString().Trim();
            if (!double.TryParse(s, NumberStyles.Any, CultureInfo.GetCultureInfo("tr-TR"), out v))
                double.TryParse(s.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out v);
            return v.ToString("N2", CultureInfo.GetCultureInfo("tr-TR")) + " ₺";
        }

        private void UrunAl(object sender, System.EventArgs e)
        {
            miktar = txtAdet.Text;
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
                urunAd = dr["stk_krt_ad"].ToString();
                lblMenu.Text = dr["stk_krt_menu"].ToString();
                if (procedureIci=="0"||procedureIci==null)
                {
                    procedureIci = "1";
                }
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
                    if (txtAdet.Text.Length > 0)
                    {
                        if (miktar == "")
                        {
                            miktar = "1";
                        }
                        else
                        {
                        }
                        if (procedureIci == "")
                        {
                            procedureIci = "1";
                        }
                        else
                        {

                        }
                        double d1 = Convert.ToDouble(txtAdet.Text);
                        miktar = procedureIci;
                        //int d2 = Convert.ToInt32(miktar);
                        double d2 = Convert.ToDouble(miktar);
                        double sonuc = d1 * d2;
                        frmAnaForm.barkodGram = sonuc.ToString();
                    }
                    miktar = txtAdet.Text;
                    txtAdet.Text = "";
                    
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
                        "and tbl_happy_hour_ust_durum='1' and substring(tbl_happy_hour_alt_islem_tip,2,1)='1' " +
                        "and tbl_happy_hour_alt_urun_id='" + urunId + "'";
                    dr = sqlCmd.ExecuteReader();
                    if (dr.Read())
                    {
                        satisFiyat = Convert.ToString(Convert.ToDouble(dr["fiyat"]) * Convert.ToDouble(frmAnaForm.barkodGram));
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
                        satisFiyat = Convert.ToString(Convert.ToDouble(urunFiyati) * Convert.ToDouble(frmAnaForm.barkodGram));
                        kampanyasizTutar = satisFiyat;
                    }
                    else
                    {
                        kampanyasizTutar = Convert.ToString(Convert.ToDouble(urunFiyati) * Convert.ToDouble(frmAnaForm.barkodGram));
                    }
                    //////satisfiyat1 = satisFiyat;
                    txtSatisFiyat.Text = satisFiyat;
                    tempUrunId = urunId;
                    if (artiDurum == "0")
                    {
                        UrunEkle(frmAnaForm.barkodGram);
                    }
                    else
                    {
                        UrunEkle_Tabak(frmAnaForm.barkodGram);
                    }
                    ekleme = "0";
                }

            }
            #endregion
            //string STX;
            //string ETX;
            //STX = Convert.ToString((char)2);
            //ETX = Convert.ToString((char)4);
         
            //MessageBox.Show("yazı");
            //frmAnaForm.sp.Write(lblTutar.Text);
        }

        private void UrunBilgiGetir()
        {
            #region HAPPY HOUR İÇİNDE İSE, İNDİRİMLİ FİYATINI GETİR
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select tbl_happy_hour_alt_urun_tutar as fiyat from tbl_happy_hour_ust,tbl_happy_hour_alt " +
                "where tbl_happy_hour_ust_id=tbl_happy_hour_alt_ust_id " +
                ////"and '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'>=tbl_happy_hour_bas  " +
                ////"and '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'<=tbl_happy_hour_bit " +
                "and ( getdate() between tbl_happy_hour_bas and tbl_happy_hour_bit )"+
                "and ("+
                "convert(datetime,str(datepart(hour,getdate()),2) + ':' + str(datepart(minute,getdate()),2) + ':' + str(datepart(second,getdate()),2))"+
                " between "+
                "convert(datetime,str(datepart(hour,tbl_happy_hour_bas),2) + ':' + str(datepart(minute,tbl_happy_hour_bas),2) + ':' + str(datepart(second,tbl_happy_hour_bas),2))"+
                " and "+
                "convert(datetime,str(datepart(hour,tbl_happy_hour_bit),2) + ':' + str(datepart(minute,tbl_happy_hour_bit),2) + ':' + str(datepart(second,tbl_happy_hour_bit),2)))"+
                                "and tbl_happy_hour_ust_durum='1' and substring(tbl_happy_hour_alt_islem_tip,2,1)='1' " +
                "and tbl_happy_hour_alt_urun_id='" + urunId + "'";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            if (dr.Read())
            {
                if (procedureIci=="1")
                {
                    urunFiyatBilgi = Dil.MetinCevir("SATIŞ FİYATI : ") + Convert.ToString(Convert.ToDouble(dr["fiyat"]).ToString("#,##0.00")) + " TL";
                    satisFiyat = dr["fiyat"].ToString();
                    txtSatisFiyat.Text = satisFiyat;
                    happy = "1";
                }
                if (procedureIci=="0.5")
                {
                    urunFiyatBilgi = Dil.MetinCevir("SATIŞ FİYATI : ") + Convert.ToString((Convert.ToDouble(dr["fiyat"])/2).ToString("#,##0.00")) + " TL";
                    satisFiyat = (Convert.ToDouble(dr["fiyat"])/2).ToString();
                    txtSatisFiyat.Text = satisFiyat;
                    happy = "1";
                }
                if (procedureIci=="1.5")
                {
                    urunFiyatBilgi = Dil.MetinCevir("SATIŞ FİYATI : ") + Convert.ToString((Convert.ToDouble(dr["fiyat"])*1.5).ToString("#,##0.00")) + " TL";
                    satisFiyat = (Convert.ToDouble(dr["fiyat"])*1.5).ToString();
                    txtSatisFiyat.Text = satisFiyat;
                    happy = "1";
                }
                if (procedureIci=="2")
                {
                    urunFiyatBilgi = Dil.MetinCevir("SATIŞ FİYATI : ") + Convert.ToString((Convert.ToDouble(dr["fiyat"])*2).ToString("#,##0.00")) + " TL";
                    satisFiyat = (Convert.ToDouble(dr["fiyat"])*2).ToString();
                    txtSatisFiyat.Text = satisFiyat;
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
            sqlCmd.CommandText = "select stk_krt_ad as ad,stk_krt_satis_fiyat_1 as fiyat " +
                "from stk_krt_tbl where stk_krt_id='" + urunId + "'";
            dr = sqlCmd.ExecuteReader();
            if (dr.Read())
            {
                if (happy == "0")
                {
                    urunFiyatBilgi = "SATIŞ FİYATI : " + Convert.ToString(Convert.ToDouble(dr["fiyat"]).ToString("#,##0.00")) + " TL";
                    satisFiyat = dr["fiyat"].ToString();
                    //txtSatisFiyat.Text = satisFiyat;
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
            }
            sqlCon.Close();
            #endregion
        }

        private void btnKategori_Click(object sender, EventArgs e)
        {
            using (hizliiade frm = new hizliiade())
            {
                frm.ShowDialog(this);
            }








            //KategoriDoldur();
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
        }

        private void btnArti_Click(object sender, EventArgs e)
        {
            if (artiDurum == "0")
            {
                artiDurum = "1";
                btnArti.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
                sip_temp_id = "";
            }
            else
            {
                artiDurum = "0";
                btnArti.BackColor = System.Drawing.Color.FromArgb(192, 0, 0);
                sip_temp_id = "";
            }
            txtAdet.Text = "1";
        }

        private void btnAdet_Click(object sender, EventArgs e)
        {
            txtAdet.Text = "";
            pnAdet.Visible = true;
            pnAdet.BringToFront();
            // Açılışta kaydedilen tam ekran ölçeğini bozma; sabit konum DPI/çözünürlükte kaymayı tetikliyordu.
            HizliApplyLayoutIfReady();
        }

        private void sayiButonBas(object sender, EventArgs e)
        {
            txtAdet.Text = txtAdet.Text + ((Button)sender).Name.Substring(3, 1);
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

        private void btnAdetSil_Click(object sender, EventArgs e)
        {
            txtAdet.Text = "";
        }

        private void btnDecimal_Click(object sender, EventArgs e)
        {
            if (txtAdet.Text.IndexOf(".") == -1)
            {
                if (txtAdet.Text.Length > 0)
                    txtAdet.Text = txtAdet.Text + ".";
                else
                    txtAdet.Text = "0.";
            }
        }
        public static string BarkodIcinAdet = "1";
        private void btnKapat_Click(object sender, EventArgs e)
        {
            pnAdet.Visible = false;
            BarkodIcinAdet = txtAdet.Text;
            txtAdet.Text = "1";
            txtBarkod.Focus();
        }

        private void SipDetayUpdate()
        {
            try
            {
                tutar2 = 0;
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "select sum(sip_temp_tutar) as toplam from sip_temp_tbl " +
                    "where sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "' and sip_temp_alt_id='0' " +
                    "group by sip_temp_adisyon_no";
                SqlDataReader dr = sqlCmd.ExecuteReader();
                if (dr.Read())
                {
                    tutar2 = Convert.ToDouble(dr["toplam"].ToString());
                }
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "UPDATE sip_detay_tbl SET sip_detay_tutar='" + tutar2 + "' " +
                    "WHERE sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";

                if (sqlCmd.ExecuteNonQuery() < 1)
                {
                    MessageBox.Show(Dil.MetinCevir(Dil.MetinCevir("KAYIT İŞLEMİ GERÇEKLEŞMEDİ!")), Dil.MetinCevir("UYARI : update sip_detay_tbl"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                else
                {
                    tutar2 = 0;
                }
                sqlCon.Close();
            }
            catch
            {

            }
        }
        private void UrunEkle(string eklenen)
        {
            if (miktar == "")
            {
                miktar = "0";
            }
            if (miktar=="0.0")
            {
                miktar = eklenen;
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
                if (frmAnaForm.anamiktar != "")
                {
                    miktar = frmAnaForm.anamiktar;
                }
                else
                {

                }
                string sip_temp_id = "";
                double deger1;
                double deger2;
                double ekleme;
                deger = "1";
                Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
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
                //if (Convert.ToInt16(procedureIci) > 2)
                //{
                //    string dd = procedureIci;
                //    deger1 = Convert.ToDouble(dd);
                //    deger2 = Convert.ToDouble(eklenen);
                //    ekleme = deger1 * deger2;
                //    //miktar = eklenen;
                //    eklenen = ekleme.ToString();
                //    deger = deger1.ToString();

                //}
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
                    double tutar = Convert.ToDouble(txtSatisFiyat.Text);//Convert.ToDouble(satisFiyat) * Convert.ToDouble(kacAdet);
                    #region sip_temp_tbl TABLOSUNA KAYIT
                    baglanti.SipTempTblInsert(frmAnaForm.adisyonNo, tempUrunId, miktar, tutar.ToString(), "0", "0", kategoriId, "0", "0", frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), kampanya, kampanyasizTutar, porsiyondur, deger, sip_temp_sira);
                    #region GİRİLEN KAYIDIN sip_temp_id DEĞERİNİ BUL
                    //sip_temp_id = baglanti.son_id("sip_temp_tbl", "sip_temp_id");
                    sip_temp_id = baglanti.son_id("sip_temp_tbl where sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "' and sip_temp_stk_krt_id='" + tempUrunId + "'", "sip_temp_id");
                    #endregion
                    #region sip_temp_menu_tbl TABLOSUNA KAYIT
                    if (lblMenu.Text == "1")
                    {
                        baglanti.SipTempMenuTblInsert(tempUrunId, sip_temp_id, frmAnaForm.adisyonNo, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    }
                    #endregion
                    #region İNDİRİM KAMPANYASI VAR İSE SİP_TEMP_KMP_TBL TABLOSUNA YAZ
                    if (kampanya == "1")
                    {
                        baglanti.SipTempKmpTblInsert(sip_temp_id, frmAnaForm.adisyonNo, tempUrunId, "1", "0", "0", "0", frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0");
                    }
                    #endregion
                    #region SEÇİLEN ÜRÜN İÇİN TANIMLANMIŞ ZORUNLU EK MALZEME (KAMPANYA) VAR MI???
                    ZorunluEkMalzemeVarMi(tempUrunId, sip_temp_id);
                    #endregion
                    #endregion

                    SatisUrunDoldur();
                    #region YENİ TUTAR İÇİN sip_detay_tbl GÜNCELLE
                    SipDetayUpdate();
                    
                    #endregion
                    #endregion
                }
                else
                {
                    baglanti.AdisyonAc("1", frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "", "0", "0", "0", "0", "d", "1", "0", "0", "1", "0");
                   
                }


                procedureIci = "1";
                txtAdet.Text = "1";
                porsiyondur = "0";
                deger = "1";
                txtBarkod.Focus();
                frmAnaForm.anamiktar = "";
                frmAnaForm.barkodGram = "";
                UrunOzellikAcilacakMi(tempUrunId,sip_temp_id,kategoriId);
                MusteriEkraniBildirGuncelle();
            }
        }

        private void UrunOzellikAcilacakMi(string ozellikurunid,string uruntempid,string kategorisiId)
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
                        SatisUrunDoldur();
                    }
                }
            }
            catch { }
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
                double tutar = Convert.ToDouble(txtSatisFiyat.Text); //Convert.ToDouble(satisFiyat) * Convert.ToDouble(kacAdet);
                try
                {
                    if (sip_temp_id == "" || sip_temp_id == null)
                    {
                        #region sip_temp_tbl TABLOSUNA KAYIT
                        baglanti.SipTempTblInsert(frmAnaForm.adisyonNo, tempUrunId, "1", "0", "0", "0", kategoriId, "0", "0", frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), kampanya, kampanyasizTutar, porsiyondur, deger, sip_temp_sira);
                        #endregion
                        #region GİRİLEN KAYIDIN sip_temp_id DEĞERİNİ BUL
                        //sip_temp_id = baglanti.son_id("sip_temp_tbl", "sip_temp_id");
                        sip_temp_id = baglanti.son_id("sip_temp_tbl where sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "' and sip_temp_stk_krt_id='" + tempUrunId + "'", "sip_temp_id");
                        #endregion
                    }
                    #region burada sip_temp_tabloya atma işlemi yapılıyor çünkü detaya bakılacak
                    #region sip_temp_tbl TABLOSUNA KAYIT
                    baglanti.SipTempTblInsert(frmAnaForm.adisyonNo, urunId, kacAdet, tutar.ToString(), "0", "0", "0", "1", sip_temp_id, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), kampanya, kampanyasizTutar, porsiyondur, deger, sip_temp_sira);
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
                    SatisUrunDoldur();

                    #endregion

                }
                catch
                {
                    sqlCon.Close();
                }
                #region YENİ TUTAR İÇİN sip_detay_tbl GÜNCELLE
                SipDetayUpdate();
                #endregion
                #endregion
            }
            else
            {
                baglanti.AdisyonAc("1", frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "", "0", "0", "0", "0", "d", "1", "0", "0", "1", "0");
                MusteriEkraniBildirGuncelle();
            }
            procedureIci = "1";
            txtAdet.Text = "1";
            porsiyondur = "0";
            deger = "1";
            txtBarkod.Focus();
        }
        
        

        private ListViewItem HizliUrunAnaSatiraIndir(ListViewItem it)
        {
            if (it == null)
                return null;
            if (it.Tag is HizliUrunAnaTag)
                return it;
            if (it.Tag is HizliUrunDetayTag)
            {
                var dt = (HizliUrunDetayTag)it.Tag;
                foreach (ListViewItem x in listUrun.Items)
                {
                    if (x.Tag is HizliUrunAnaTag)
                    {
                        var a = (HizliUrunAnaTag)x.Tag;
                        if (a.SipTempId == dt.AnaSipTempId)
                            return x;
                    }
                }
            }
            return it;
        }

        private static double HizliUrunTamSatirTutari(ListViewItem it)
        {
            if (it != null && it.Tag is HizliUrunAnaTag)
                return ((HizliUrunAnaTag)it.Tag).SipSatirToplami;
            if (it != null && it.SubItems.Count > 3)
                return Convert.ToDouble(it.SubItems[3].Text, CultureInfo.GetCultureInfo("en-US"));
            return 0;
        }

        private int HizliUrunKolonIndeksiYaklasim(int clientX)
        {
            const int cb = 0;
            int x = cb;
            for (int i = 0; i < listUrun.Columns.Count; i++)
            {
                int w = listUrun.Columns[i].Width;
                if (clientX < x + w)
                    return i;
                x += w;
            }
            return -1;
        }

        /// <summary>Son sütun her zaman +/−; SAAT vb. eklendiğinde indeks 11 sabit kalmaz.</summary>
        private int HizliUrunGenisletmeSutunIndeksi(ListViewItem ana)
        {
            if (ana == null || ana.SubItems.Count < 1)
                return -1;
            return ana.SubItems.Count - 1;
        }

        private void HizliUrunOzetSatirAcKapa(ListViewItem ana)
        {
            if (ana == null || !(ana.Tag is HizliUrunAnaTag tag))
                return;
            CultureInfo en = CultureInfo.GetCultureInfo("en-US");
            int ixGen = HizliUrunGenisletmeSutunIndeksi(ana);
            if (ixGen < 0)
                return;
            if (tag.OzetAcik)
            {
                int idx = ana.Index + 1;
                while (idx < listUrun.Items.Count)
                {
                    if (listUrun.Items[idx].Tag is HizliUrunDetayTag)
                    {
                        var d = (HizliUrunDetayTag)listUrun.Items[idx].Tag;
                        if (d.AnaSipTempId == tag.SipTempId)
                            listUrun.Items.RemoveAt(idx);
                        else
                            break;
                    }
                    else
                        break;
                }
                tag.OzetAcik = false;
                ana.SubItems[ixGen].Text = "+";
            }
            else
            {
                SipTempFiyatOzetiSonuc oz = tag.OzetCache;
                if (oz == null)
                {
                    try
                    {
                        oz = SipTempFiyatOzeti.Hesapla(sqlCon, sqlCmd, tag.SipTempId, tag.StkId);
                        tag.OzetCache = oz;
                    }
                    catch
                    {
                        return;
                    }
                }
                int insertAt = ana.Index + 1;
                foreach (SipTempOzetSatir x in oz.Ozellikler)
                {
                    string tStr = x.Tutar > 0.0001 ? x.Tutar.ToString("#,##0.00", en) : "";
                    ListViewItem det = HizliUrunDetaySatiriYap(ana, "Özellik: " + x.Ad, tStr);
                    det.Tag = new HizliUrunDetayTag { AnaSipTempId = tag.SipTempId };
                    det.ForeColor = Color.DimGray;
                    listUrun.Items.Insert(insertAt++, det);
                }
                foreach (SipTempOzetSatir x in oz.Malzemeler)
                {
                    string tStr = x.Tutar > 0.0001 ? x.Tutar.ToString("#,##0.00", en) : "";
                    ListViewItem det = HizliUrunDetaySatiriYap(ana, "Ek: " + x.Ad, tStr);
                    det.Tag = new HizliUrunDetayTag { AnaSipTempId = tag.SipTempId };
                    det.ForeColor = Color.DimGray;
                    listUrun.Items.Insert(insertAt++, det);
                }
                tag.OzetAcik = true;
                ixGen = HizliUrunGenisletmeSutunIndeksi(ana);
                if (ixGen >= 0)
                    ana.SubItems[ixGen].Text = "−";
            }
        }

        private ListViewItem HizliUrunDetaySatiriYap(ListViewItem ana, string adSutun, string tutarMetin)
        {
            int n = ana.SubItems.Count;
            if (n < 5)
                n = 12;
            var cells = new string[n];
            cells[0] = "";
            cells[1] = "    " + adSutun;
            cells[2] = "—";
            cells[3] = "—";
            cells[4] = tutarMetin;
            for (int c = 5; c < n - 1; c++)
                cells[c] = "—";
            cells[n - 1] = "";
            return new ListViewItem(cells);
        }

        private void SatisUrunDoldur()
        {
            
            #region SATIŞA AİT ÜRÜNLERİ GETİR
            listUrun.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCmd.CommandText = "select sip_temp_id as ID,stk_krt_ad as AD,sip_temp_porsiyon_miktar as PORSIYON," +
                "sip_temp_miktar as MIKTAR," +
                "sip_temp_tutar as TUTAR,sip_temp_tip as TIP,sip_temp_durum as DURUM," +
                "stk_krt_id as STK_ID,sip_temp_kat_id as KAT_ID,stk_krt_menu as MENU,stk_krt_yazdirilsin as YAZDIR "+
                "from sip_temp_tbl " +
                "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id " +
                "where sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "' " +
                "and sip_temp_alt_tip='0' order by sip_temp_id desc";
            SqlDataAdapter myadpt = new SqlDataAdapter(sqlCmd);
            DataSet ds = new DataSet();
            myadpt.Fill(ds);
            DataRowCollection drc = ds.Tables[0].Rows;
            CultureInfo en = CultureInfo.GetCultureInfo("en-US");
            sqlCon.Close();

            foreach (DataRow dr in drc)
            {
                string sipId = dr["ID"].ToString();
                string stkId = dr["STK_ID"].ToString();
                double sipFull = Convert.ToDouble(dr["TUTAR"]);
                SipTempFiyatOzetiSonuc oz = null;
                try
                {
                    sqlCon.Open();
                    oz = SipTempFiyatOzeti.Hesapla(sqlCon, sqlCmd, sipId, stkId);
                    sqlCon.Close();
                }
                catch
                {
                    sqlCon.Close();
                }
                double tabanGoster = oz != null ? oz.TabanSatis : sipFull;
                string tutarHucre = tabanGoster.ToString("#,##0.00", en);

                ListViewItem lvi = new ListViewItem(new string[]{

																		dr["ID"].ToString(),
																		dr["AD"].ToString(),
																		Convert.ToString(Convert.ToDouble(dr["PORSIYON"].ToString()).ToString("#,##0.##")),
																		Convert.ToString(Convert.ToDouble(dr["MIKTAR"].ToString()).ToString("#,##0.##")),
																		tutarHucre,
																		dr["TIP"].ToString(),
																		dr["DURUM"].ToString(),
																		dr["STK_ID"].ToString(),
																		dr["KAT_ID"].ToString(),
                                                                        dr["MENU"].ToString(),
                                                                        dr["YAZDIR"].ToString(),
                                                                        "+",

					}, -1);
                lvi.Tag = new HizliUrunAnaTag
                {
                    SipTempId = sipId,
                    StkId = stkId,
                    SipSatirToplami = sipFull,
                    OzetCache = oz,
                    OzetAcik = false
                };
                listUrun.Items.Add(lvi);
                int renk = listUrun.Items.Count - 1;
                if (dr["DURUM"].ToString() == "1")
                {
                    listUrun.Items[renk].BackColor = System.Drawing.Color.Turquoise;

                }
                else
                    listUrun.Items[renk].BackColor = System.Drawing.Color.White;

            }
            for (int s = 0; s <= Convert.ToInt32(listUrun.Items.Count.ToString()) - 1; s++)
            {
                if (listUrun.Items[s].Tag is HizliUrunDetayTag)
                    continue;
                tutar = tutar + HizliUrunTamSatirTutari(listUrun.Items[s]);
            }
            //lblTutar.Text = Convert.ToString(tutar.ToString("#,##0.00"));
            lblAdsTutar.Text = Convert.ToString(tutar.ToString("#,##0.00"));
            KalanHesapla();
            //lblDolarTutar.Text = "0.00";
            //lblEuroTutar.Text = "0.00";
            tutar2 = tutar;
            tutar = 0;
            #endregion
            ustSecildi = false;
            MusteriEkraniBildirGuncelle();
        }

        private void TabakDoldur(string secilen_id)
        {
            #region KARIŞIK ÜRÜNE AİT OLAN TABAK OLUŞTURULUYOR.
            if (secilen_id != "")//(listUrun.SelectedItems.Count > 0)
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
                                                                            Convert.ToDouble(dr["TUTAR"]).ToString("#,##0.##"),
                                                                            dr["STK_ID"].ToString(),
						}, -1);
                    listTabak.Items.Add(lvi);
                }
                sqlCon.Close();
            }
            #endregion
            altSecildi = false;
        }

        private void listUrun_MouseDown(object sender, MouseEventArgs e)
        {
            _hizliUrunSonTiklananKolon = -1;
            if (e.Button != MouseButtons.Left)
                return;
            ListViewHitTestInfo hi = listUrun.HitTest(e.Location);
            if (hi.Item == null || !(hi.Item.Tag is HizliUrunAnaTag))
                return;
            ListViewItem it = hi.Item;
            int lastCol = listUrun.Columns.Count - 1;
            bool sonSutun = false;
            if (it.SubItems.Count > 0)
            {
                ListViewItem.ListViewSubItem lastSub = it.SubItems[it.SubItems.Count - 1];
                if (hi.SubItem != null && ReferenceEquals(hi.SubItem, lastSub))
                    sonSutun = true;
            }
            if (!sonSutun)
            {
                int col = HizliUrunKolonIndeksiYaklasim(e.X);
                if (col != lastCol)
                    return;
            }
            _hizliUrunSonTiklananKolon = lastCol;
            HizliUrunOzetSatirAcKapa(it);
        }

        private void listUrun_Click(object sender, EventArgs e)
        {
            if (listUrun.SelectedItems.Count > 0)
            {
                ListViewItem satirAna = HizliUrunAnaSatiraIndir(listUrun.SelectedItems[0]);
                if (satirAna == null)
                    return;
                if (_hizliUrunSonTiklananKolon == listUrun.Columns.Count - 1)
                {
                    txtBarkod.Focus();
                    return;
                }
                string secilen_id = satirAna.Text;
                string secilen_stk_id = satirAna.SubItems[7].Text;
                TabakDoldur(secilen_id);
                if (secilen_stk_id == "1")
                {
                   // listUrun.Size = new Size(456, 203);
                }
                else
                {
                   // listUrun.Size = new Size(456, 337);
                }
                ustSecildi = true;
                altSecildi = false;
                secilenUstKayitId = secilen_id;
                suankisatir = listUrun.SelectedItems[0].Index.ToString();
                urunkontrol = "1";
            }
            else
            {
               // listUrun.Size = new Size(456, 337); 
            }
            try
            {
                durum = listUrun.SelectedItems[0].SubItems[6].Text.ToString();
            }
            catch
            {
                //durum = listMasaUrun.SelectedItems[0].SubItems[6].Text.ToString();
            }
        }

        private void IadeYaz(string urun_id)
        {
            #region KULLANICI,MÜŞTERİ VE KUVER BİLGİ GETİR
            //////sqlCon.Close();
            //////sqlCon.Open();
            //////sqlCmd.CommandText = "select kullanici_ad,sip_detay_kuver_adet,masa_ad " +
            //////    "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
            //////    "inner join cr_krt_tbl on sip_detay_masa_id=masa_id " +
            //////    "where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
            //////SqlDataReader dr = sqlCmd.ExecuteReader();
            //////if (dr.Read())
            //////{
            //////    garsonAd = dr["kullanici_ad"].ToString();
            //////    masaAd = dr["masa_ad"].ToString();
            //////    kuverAdet = dr["sip_detay_kuver_adet"].ToString();
            //////}
            //////sqlCon.Close();
            #endregion
            #region printerbul
            #region kategori seçili ise gonder bolumu
            sqlCon.Close();
            sqlCon.Open();
            string kosul = "";
            if (urun_id != "1")
            {
                kosul = " and sip_iade_stk_krt_id='" + urun_id + "'";
            }
            //SqlCommand mycmd7 = new SqlCommand("select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id,Kategori_Printer,Kategori_Grub from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id inner join tbl_kategori_urun on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on Kategori_id=tbl_kategori_urun_kat_id where sip_temp_adisyon_no=@1 and sip_temp_durum='0' and stk_krt_yazdirilsin='1' group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id,Kategori_Printer,Kategori_Grub", sqlCon);
            //SqlCommand mycmd7 = new SqlCommand("SELECT sip_iade_id,sip_iade_adisyon_no,sip_iade_stk_krt_id,sip_iade_miktar,sip_iade_tutar,sip_iade_sip_temp_id,sip_iade_ek_kllnc_tnm_id,sip_iade_ek_kayit_zaman,sip_iade_islem_tip,Kategori_Printer,Kategori_Grub FROM sip_iade_tbl inner join stk_krt_tbl on stk_krt_id=sip_iade_stk_krt_id inner join tbl_kategori_urun on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on Kategori_id=tbl_kategori_urun_kat_id where sip_iade_adisyon_no='" + frmAnaForm.adisyonNo + "'", sqlCon);
            SqlCommand mycmd7=new SqlCommand("SELECT Kategori_Printer FROM sip_iade_tbl inner join stk_krt_tbl "+
            "on stk_krt_id=sip_iade_stk_krt_id inner join tbl_kategori_urun on stk_krt_id=tbl_kategori_urun_urun_id "+
            "inner join kategori on Kategori_id=tbl_kategori_urun_kat_id where "+
            "sip_iade_adisyon_no='" + frmAnaForm.adisyonNo + "' "+kosul+" and Kategori_Printer!='' group by Kategori_Printer", sqlCon);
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
                    ////////////    kategori = dr7["Kategori_Grub"].ToString();
                    ////////////    printeradi = dr7["Kategori_Printer"].ToString();
                    ////////////    printDocument1.PrinterSettings.PrinterName = dr7["Kategori_Printer"].ToString();
                    ////////////    //e.PageSettings.PrinterSettings.PrinterName="star2";
                    ////////////    //printPreviewDialog1.ShowDialog(this);
                    ////////////    //printDocument1.PrinterSettings.PrinterName = "SPR1";
                    ////////////    printDocument1.Print();
                    ////////////}
                    //kategori = dr7["Kategori_Grub"].ToString();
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
                            pDocIade.PrinterSettings.PrinterName = atananyazici;//sonyazici;
                            suankiprinter = sonyazici;
                            atananyazici = sonyazici;
                            pDocIade.Print();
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
                        pDocIade.PrinterSettings.PrinterName = atananyazici;//printeradi;
                        suankiprinter = printeradi;
                        atananyazici = printeradi;
                        pDocIade.Print();
                        atananyazici = "";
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
                SqlCommand mycmd8 = new SqlCommand("select stk_krt_yazici from sip_iade_tbl inner join stk_krt_tbl on stk_krt_id=sip_iade_stk_krt_id where sip_iade_adisyon_no=@1 "+kosul+" and stk_krt_yazdirilsin='1'  group by stk_krt_yazici ", sqlCon);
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
                                atananyazici="";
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
        public static string IadeninMiktar, IadeninTutari = "";
        private void btnIade_Click(object sender, EventArgs e)
        {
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
                    if (listUrun.SelectedItems.Count == 0)
                    {
                        MessageBox.Show(Dil.MetinCevir("IADE_EDILECEK_URUN_SECMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }
                    if (listUrun.SelectedItems[0].SubItems[6].Text == "0")
                    {
                        MessageBox.Show(Dil.MetinCevir("URUN_GONDERILMEDIGINDEN_IADE_EDILEMEZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }
                    String AdisyonBasilmis = baglanti.SqlSonucu("select sip_detay_id from sip_detay_tbl " +
                   
                        "where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "' and sip_detay_alt_adisyon='1'");

                        if (frmAnaForm.sirket_adisyon_iade == "0")
                        {
                            if (AdisyonBasilmis != "")
                            {
                                MessageBox.Show(Dil.MetinCevir("ADISYON_BASILDIGINDAN_IADE_ISLEMI_YAPILAMAZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                return;
                            }
                        }
                    if (ustSecildi == true) //(listUrun.SelectedItems.Count > 0)
                    {
                        //baglanti.SipIadeTblInsert(frmAnaForm.adisyonNo, listUrun.SelectedItems[0].SubItems[7].Text, listUrun.SelectedItems[0].SubItems[2].Text, listUrun.SelectedItems[0].SubItems[4].Text, listUrun.SelectedItems[0].SubItems[0].Text, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "1");
                        if (Convert.ToDouble(listUrun.SelectedItems[0].SubItems[3].Text) > 1)
                        {
                            int seciliOlan =listUrun.SelectedItems[0].Index;
                            frmIadeAdet frm = new frmIadeAdet();
                            frmIadeAdet.orjinaadetlisi = listUrun.SelectedItems[0].SubItems[3].Text;
                            frmIadeAdet.gonderen = "2";
                            frm.ShowDialog(this);
                            //IadeninMiktar = frmIadeAdet.adetlisi;
                            //IadeninMiktar = "5";
                            //listUrun.SelectedItems[0] = seciliOlan;
                            listUrun.Items[seciliOlan].Selected = true;
                            IadeninTutari = baglanti.SqlSonucu("select (cast(stk_krt_satis_fiyat_1 as float)*" + IadeninMiktar + ") from stk_krt_tbl where stk_krt_id='" + listUrun.SelectedItems[0].SubItems[7].Text + "'");
                            //IadeninTutari = "10";
                            baglanti.SipIadeTblInsertAdetli(frmAnaForm.adisyonNo, listUrun.SelectedItems[0].SubItems[7].Text, listUrun.SelectedItems[0].SubItems[3].Text, listUrun.SelectedItems[0].SubItems[4].Text, listUrun.SelectedItems[0].SubItems[0].Text, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "1", IadeninMiktar, IadeninTutari);
                            //baglanti.SipIadeTblInsertAdetli(lblAdisyonNo.Text, listMasaUrun.Items[s].SubItems[6].Text, Convert.ToDouble(listMasaUrun.Items[s].SubItems[2].Text).ToString(), listMasaUrun.Items[s].SubItems[3].Text, listMasaUrun.Items[s].SubItems[0].Text, kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0", IadeninMiktar, IadeninTutari);
                        
                        
                        
                        }
                        else
                        {

                            baglanti.SipIadeTblInsert(frmAnaForm.adisyonNo, listUrun.SelectedItems[0].SubItems[7].Text, (Convert.ToDouble(listUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDouble(listUrun.SelectedItems[0].SubItems[3].Text)).ToString(), listUrun.SelectedItems[0].SubItems[4].Text, listUrun.SelectedItems[0].SubItems[0].Text, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "1");
                            
                        
                        }
                        if (frmAnaForm.iadeFormBas == true)
                        {
                            if (listUrun.SelectedItems[0].SubItems[9].Text == "1")//YAZDIRILSIN SEÇİLMİŞSE YAZICIYA GÖNDER
                            {
                                string iadeurun_id = listUrun.SelectedItems[0].SubItems[7].Text.ToString();
                                IadeYaz(iadeurun_id);
                            }
                        }
                        try
                        {
                            if (listUrun.SelectedItems[0].SubItems[7].Text == "1")//KARIŞIK İSE
                            {
                                string sip_temp_id = listUrun.SelectedItems[0].SubItems[0].Text;// KARIŞIK ÜRÜNÜN sip_temp_id değeri
                                for (int y = 0; y < listTabak.Items.Count; y++)
                                {
                                    baglanti.SipIadeAltTblInsert(frmAnaForm.adisyonNo, listTabak.Items[y].SubItems[4].Text, listTabak.Items[y].SubItems[2].Text, listTabak.Items[y].SubItems[3].Text, listTabak.Items[y].SubItems[0].Text, sip_temp_id, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "1");
                                }
                                baglanti.sqlCumlesiYolla("delete from sip_temp_tbl where sip_temp_alt_id='" + sip_temp_id + "'");
                                TabakDoldur(sip_temp_id);
                            }
                        }
                        catch { }
                        SipDetayUpdate();
                        SatisUrunDoldur();
                    }
                    else if (altSecildi == true) //(listTabak.SelectedItems.Count > 0)
                    {
                        if (frmAnaForm.iadeFormBas == true)
                        {
                            string iadeurun_id = listUrun.SelectedItems[0].SubItems[0].Text.ToString();
                            IadeYaz(iadeurun_id);
                        }
                        string sip_temp_id = secilenUstKayitId;//listUrun.SelectedItems[0].SubItems[0].Text;// KARIŞIK ÜRÜNÜN sip_temp_id değeri
                        baglanti.SipIadeAltTblInsert(frmAnaForm.adisyonNo, listTabak.SelectedItems[0].SubItems[4].Text, listTabak.SelectedItems[0].SubItems[2].Text, listTabak.SelectedItems[0].SubItems[3].Text, listTabak.SelectedItems[0].SubItems[0].Text, sip_temp_id, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "1");
                        double iadeTutar = Convert.ToDouble(listTabak.SelectedItems[0].SubItems[3].Text);
                        sipTempTutarUpdate(sip_temp_id, iadeTutar);
                        SipDetayUpdate();
                        TabakDoldur(sip_temp_id);
                    }
                    SatisUrunDoldur();
                
            }
            else
            {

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
            sqlCmd.CommandText="select sip_detay_indirim_tutar from sip_detay_tbl where sip_detay_adisyon_no='"+frmAnaForm.adisyonNo+"'";
            SqlDataReader drind = sqlCmd.ExecuteReader();
            if (drind.Read())
            {
                indirimtutarivar = Convert.ToDecimal(drind["sip_detay_indirim_tutar"]);
            }
            sqlCon.Close();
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
        }

        private void listTabak_Click(object sender, EventArgs e)
        {
            if (listTabak.SelectedItems.Count > 0)
            {
                altSecildi = true;
                ustSecildi = false;
            }
        }

        private void btnIndirim_Click(object sender, EventArgs e)
        {
            frmIndirim frm = new frmIndirim();
            frm.ShowDialog();
            AdisyonVeIndirimTutarGetir();
            KalanHesapla();
            SatisUrunDoldur();
        }

        private void AdisyonVeIndirimTutarGetir()
        {
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select sip_detay_tutar,sip_detay_indirim_tutar " +
                "from sip_detay_tbl where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
            SqlDataReader myDr = sqlCmd.ExecuteReader();
            if (myDr.Read())
            {
                lblAdsTutar.Text = Convert.ToDouble(myDr["sip_detay_tutar"]).ToString("#,##0.00");
                lblIndTutar.Text = Convert.ToDouble(myDr["sip_detay_indirim_tutar"]).ToString("#,##0.00");
                
            } 
            sqlCon.Close();
        }

        private void KalanHesapla()
        {
            if (indirimtutarivar >0)
            {
                AdisyonVeIndirimTutarGetir();
            }
           
            if (lblIndTutar.Text=="")
            {
                lblIndTutar.Text = "0";
            }
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            double hesaplanan = Convert.ToDouble(lblAdsTutar.Text) - Convert.ToDouble(lblIndTutar.Text);
            lblTutar.Text = hesaplanan.ToString("#,##0.00");
            #region dolar tutar yaz
            double dolarTutar = hesaplanan;//Convert.ToDouble(suanki);
            string dolarKurDeger = "1";
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            try
            {
                dolarKurDeger = baglanti.SqlSonucu("select kur_deger from kur_tbl where kur_fyt_brm_id='3' and kur_tarih='" + DateTime.Now.ToString("yyyy-MM-dd 00:00:00") + "'");
                if (dolarKurDeger == "")
                {
                    dolarKurDeger = "1";
                }
                dolarTutar = Convert.ToDouble(dolarTutar) / Convert.ToDouble(dolarKurDeger);
            }
            catch { }
            lblDolarTutar.Text = Convert.ToString(dolarTutar.ToString("#,##0.00"));
            #endregion
            #region euro tutar yaz
            double euroTutar = hesaplanan;//Convert.ToDouble(suanki);
            string euroKurDeger = "1";
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            try
            {
                euroKurDeger = baglanti.SqlSonucu("select kur_deger from kur_tbl where kur_fyt_brm_id='4' and kur_tarih='" + DateTime.Now.ToString("yyyy-MM-dd 00:00:00") + "'");
                if (euroKurDeger == "")
                {
                    euroKurDeger = "1";
                }
                euroTutar = Convert.ToDouble(euroTutar) / Convert.ToDouble(euroKurDeger);
            }
            catch { }
            lblEuroTutar.Text = Convert.ToString(euroTutar.ToString("#,##0.00"));
            #endregion
            
        }

        private void HesapKapat(string eklenecekTutar)
        {
            
            if (frmAnaForm.adisyonKes == true)
            {
                AdisyonKapatilmisMi();
                if (AdisyonAcik == "HAYIR")
                {
                    MessageBox.Show(Dil.MetinCevir("ADISYON_BASILMAMIS_LUTFEN_ADISYON_BASINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            eklenecekTutar = eklenecekTutar.Replace(",", "");
            #region SEÇİLEN ÖDEME TİPİ İÇİN BELİRTİLEN TUTARDA ODEME_TBL TABLOSUNA KAYIT YAP (AÇIK HESAP İSE CR_BKY_TBL TABLOSUNA DA KAYIT YAP)
            //////try
            //////{
            if (Convert.ToDouble(eklenecekTutar) > 0)
            {
                baglanti.OdemeTblInsert(frmAnaForm.adisyonNo, eklenecekTutar, SecilenOdemeTip, SecilenKaynakId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                SatisKapat();
                //////AdisyonVeIndirimTutarGetir();
                //////KalanHesapla();
            }
            //////}
            //////catch
            //////{
            //////    sqlCon.Close();
            //////}
            #endregion
        }

        private void btnNakit_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(lblTutar.Text) > 0)
            {
                SecilenOdemeTip = "1";
                SecilenKaynakId = "0";
                HesapKapat(lblTutar.Text);
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("TUTAR_0_OLAMAZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void tmSure_Tick(object sender, EventArgs e)
        {
            lblSaat.Text = DateTime.Now.ToString("HH:mm:ss");
            //if (lblAcilis.Text.Length > 0)
            //{
            //    lblSure.Text = Convert.ToString(Convert.ToDateTime(lblSaat.Text) - Convert.ToDateTime(lblAcilis.Text));
            //}
        }

        private void SatisKapat()
        {
            #region SATIŞ KAPATMA (MASA KAPAT GİBİ)
            //////if (frmAnaForm.adisyonNo != "0")
            //////{
            //////string adisyonKesilmisMi = baglanti.SqlSonucu("select sip_detay_id from sip_detay_tbl " +
            //////    "where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "' and sip_detay_alt_adisyon='1'");
            //////if (adisyonKesilmisMi != "")
            //////{
            if (lblTutar.Text != "0.00")
            {
                fis_kes.fiskes(frmAnaForm.adisyonNo);
                if (frmAnaForm.receteli == false)
                {
                    baglanti.AktarRecetesiz(frmAnaForm.adisyonNo);
                }
                else if (frmAnaForm.receteli == true)
                {
                    baglanti.AktarReceteli(frmAnaForm.adisyonNo);
                }
                #region sip_detay_tbl TABLOSUNDA UPDATE (masa durum,kapanış tarih)
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "UPDATE sip_detay_tbl SET sip_detay_kapanis_tarih=@1, " +
                    "sip_detay_masa_durum= @2,sip_detay_ekstra_adisyon=@3 " +
                    "WHERE sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
                sqlCmd.Parameters.Clear();
                sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                sqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
                sqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = txtElAdisyonNo.Text.Replace(",", "");
                if (sqlCmd.ExecuteNonQuery() < 1)
                {
                    sqlCon.Close();
                }
                else
                {
                    sqlCon.Close();
                }
                #endregion

                MusteriEkraniBildirTemizle();
                YeniSatis();
            }
            //////}
            //////else
            //////{
            //////    MessageBox.Show("ADİSYON KESİLMEDİĞİNDEN MASA KAPAT İŞLEMİ YAPAMAZSINIZ.", Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //////}
            //////}
            //////else
            //////{
            //////    MessageBox.Show("LÜTFEN MASA SEÇİNİZ.", Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //////}
            #endregion
        }

        private void YeniSatis()
        {
            artiDurum = "0";
            btnArti.BackColor = System.Drawing.Color.FromArgb(192, 0, 0);
            //frmAnaForm.adisyonNo = "0";
            frmAnaForm.satisBosalt = "0";
            baglanti.AdisyonAc("1", frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "", "0", "0", "0", "0", "d", "1", "0", "0", "1", "0");

            lblAdisyonNo.Text = frmAnaForm.adisyonNo;
            lblGarsonAd.Text = baglanti.SqlSonucu("select kullanici_ad from kullanici where kullanici_id='" + frmAnaForm.kullaniciId + "'");
            lblAdsTutar.Text = "0.00";
            lblIndTutar.Text = "0.00";
            lblTutar.Text = "0.00";
            lblDolarTutar.Text = "0.00";
            lblEuroTutar.Text = "0.00";
            lblTarih.Text = DateTime.Today.ToString("dd.MM.yyyy");
            listUrun.Items.Clear();
            listTabak.Items.Clear();
          //  listUrun.Size = new Size(456, 337);
            txtElAdisyonNoGir.Text = "";
            txtElAdisyonNo.Text="";
            //SatisUrunDoldur();
        }

        private void btnKredi_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(lblTutar.Text) > 0)
            {
                SecilenOdemeTip = "2";
                if (frmAnaForm.krediAyrintili == false)
                {
                    SecilenKaynakId = "0";
                    HesapKapat(lblTutar.Text);
                }
                else
                {
                    pnOdemeKaynak.Location = new Point(462, 395);
                    pnOdemeKaynak.Size = new Size(557, 337);
                    cmbBanka.Visible = true;
                    cmbCek.Visible = false;
                    cmbMusteri.Visible = false;
                    lblOdemeBaslik.Text = Dil.MetinCevir("KREDI_KARTI_SECINIZ");
                    cmbBanka.Location = new Point(24, 152);
                    BankaDoldur();
                    try
                    {
                        cmbBanka.SelectedIndex = 0;
                        SecilenKaynakId = krediTbl.Rows[0][0].ToString();
                    }
                    catch { }
                    pnOdemeKaynak.Visible = true;
                }
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("TUTAR_0_OLAMAZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnCek_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(lblTutar.Text) > 0)
            {
                SecilenOdemeTip = "3";
                if (frmAnaForm.cekAyrintili == false)
                {
                    SecilenKaynakId = "0";
                    HesapKapat(lblTutar.Text);
                }
                else
                {
                    pnOdemeKaynak.Location = new Point(462, 395);
                    pnOdemeKaynak.Size = new Size(557, 337);
                    cmbBanka.Visible = false;
                    cmbCek.Visible = true;
                    cmbMusteri.Visible = false;
                    lblOdemeBaslik.Text = Dil.MetinCevir("YEMEK_CEKI_SECINIZ");
                    cmbCek.Location = new Point(24, 152);
                    CekDoldur();
                    try
                    {
                        cmbCek.SelectedIndex = 0;
                        SecilenKaynakId = cekTbl.Rows[0][0].ToString();
                    }
                    catch { }
                    pnOdemeKaynak.Visible = true;
                }
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("TUTAR_0_OLAMAZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnAcikHesap_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(lblTutar.Text) > 0)
            {
                SecilenOdemeTip = "4";
                pnOdemeKaynak.Location = new Point(462, 395);
                pnOdemeKaynak.Size = new Size(557, 337);
                cmbBanka.Visible = false;
                cmbCek.Visible = false;
                cmbMusteri.Visible = true;
                lblOdemeBaslik.Text = Dil.MetinCevir("MUSTERI_SECINIZ");
                cmbMusteri.Location = new Point(24, 152);
                MusteriDoldur();
                try
                {
                    cmbMusteri.SelectedIndex = 0;
                    SecilenKaynakId = musteriTbl.Rows[0][0].ToString();
                }
                catch { }
                pnOdemeKaynak.Visible = true;
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("TUTAR_0_OLAMAZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnOdenmez_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(lblTutar.Text) > 0)
            {
                SecilenOdemeTip = "0";
                SecilenKaynakId = "0";
                HesapKapat(lblTutar.Text);
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("TUTAR_0_OLAMAZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnOdemeIptal_Click(object sender, EventArgs e)
        {
            pnOdemeKaynak.Visible = false;
        }
        private void BankaDoldur()
        {
            krediTbl.Clear();
            sqlCmd.CommandText = "select tnm_alt_id as id,arg1 as ad from tbl_tanim_alt " +
                "where tnm_alt_tanim_id='29' and tnm_alt_durum='1' order by arg1 asc";
            sqlAdp.Fill(krediTbl);
        }

        private void CekDoldur()
        {
            cekTbl.Clear();
            sqlCmd.CommandText = "select tnm_alt_id as id,arg1 as ad from tbl_tanim_alt " +
                "where tnm_alt_tanim_id='30' and tnm_alt_durum='1' order by arg1 asc";
            sqlAdp.Fill(cekTbl);
        }

        private void MusteriDoldur()
        {
            musteriTbl.Clear();
            sqlCmd.CommandText = "select cr_krt_id as id,cr_krt_unvan as ad from cr_krt_tbl " +
                "where (cr_krt_tur='0' or cr_krt_tur='2') and cr_krt_durum='1' order by cr_krt_unvan asc";
            sqlAdp.Fill(musteriTbl);
        }

        private void btnOdemeTamam_Click(object sender, EventArgs e)
        {
            if (SecilenOdemeTip == "2" && SecilenKaynakId == "0")
            {
                MessageBox.Show(Dil.MetinCevir("KREDI_KARTI_ICIN_KAYNAK_SECMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                cmbBanka.Focus();
                return;
            }
            if (SecilenOdemeTip == "3" && SecilenKaynakId == "0")
            {
                MessageBox.Show(Dil.MetinCevir("YEMEK_CEKI_ICIN_KAYNAK_SECMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                cmbCek.Focus();
                return;
            }
            if (SecilenOdemeTip == "4" && SecilenKaynakId == "0")
            {
                MessageBox.Show(Dil.MetinCevir("ACIK_HESAP_ICIN_MUSTERI_SECMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                cmbMusteri.Focus();
                return;
            }
            HesapKapat(lblTutar.Text);
            pnOdemeKaynak.Visible = false;
        }

        private void cmbBanka_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbBanka.Text != "")
            {
                SecilenKaynakId = cmbBanka.SelectedValue.ToString();
            }
        }

        private void cmbCek_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbCek.Text != "")
            {
                SecilenKaynakId = cmbCek.SelectedValue.ToString();
            }
        }

        private void cmbMusteri_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbMusteri.Text != "")
            {
                SecilenKaynakId = cmbMusteri.SelectedValue.ToString();
            }
        }

        private void txtBarkod_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (txtBarkod.Text.Length > 0)
                    {
                        miktar = "0.0";
                        BarkodUrunKod = txtBarkod.Text;
                        UrunBulBarkod(BarkodUrunKod, "0");

                    }
                }
            }
            catch { }
           miktar = "1";
           SatisUrunDoldur();
           
        }

        private void UrunBulBarkod(string barkod, string barkodgram)
        {
            double urununFiyati = 0;
            #region ÜRÜNÜN FİYATINI BUL
            sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "select stk_krt_id,stk_krt_ad,stk_krt_satis_tur,stk_krt_satis_fiyat_1 from stk_krt_tbl " +
                    "where stk_krt_barkod_1='" + barkod + "' and stk_krt_durum='1'";
                SqlDataReader mydr = sqlCmd.ExecuteReader();
                if (mydr.Read())
                {
                    #region HAPPY HOUR İÇİNDE İSE, İNDİRİMLİ FİYATINI GETİR
                    SqlConnection sqlhappy = new SqlConnection();
                    sqlhappy.ConnectionString = baglanti.adres2();
                    SqlCommand comhappy = new SqlCommand();
                    comhappy.Connection = sqlhappy;
                    sqlhappy.Close();
                    sqlhappy.Open();
                    comhappy.CommandText = "select tbl_happy_hour_alt_urun_tutar as fiyat from tbl_happy_hour_ust,tbl_happy_hour_alt " +
                        "where tbl_happy_hour_ust_id=tbl_happy_hour_alt_ust_id " +
                        "and ( getdate() between tbl_happy_hour_bas and tbl_happy_hour_bit )" +
                        "and (" +
                        "convert(datetime,str(datepart(hour,getdate()),2) + ':' + str(datepart(minute,getdate()),2) + ':' + str(datepart(second,getdate()),2))" +
                        " between " +
                        "convert(datetime,str(datepart(hour,tbl_happy_hour_bas),2) + ':' + str(datepart(minute,tbl_happy_hour_bas),2) + ':' + str(datepart(second,tbl_happy_hour_bas),2))" +
                        " and " +
                        "convert(datetime,str(datepart(hour,tbl_happy_hour_bit),2) + ':' + str(datepart(minute,tbl_happy_hour_bit),2) + ':' + str(datepart(second,tbl_happy_hour_bit),2)))" +
                                        "and tbl_happy_hour_ust_durum='1' and substring(tbl_happy_hour_alt_islem_tip,2,1)='1' " +
                        "and tbl_happy_hour_alt_urun_id='" + mydr["stk_krt_id"].ToString() + "'";
                    SqlDataReader drhappy = comhappy.ExecuteReader();
                    
                    if (drhappy.Read())
                    {
                        try
                        {
                            urununFiyati = Convert.ToDouble(drhappy["fiyat"].ToString());
                        }
                        catch
                        {
                            urununFiyati = 0;
                        }
                    }
                    sqlhappy.Close();
                    #endregion

                    if (mydr["stk_krt_satis_tur"].ToString() == "0")//STK_KRT_TBL TABLOSUNDA SATIŞ TÜR="0" İSE ADET, "1" İSE GRAMAJ
                    {
                        //barkodgram = "1";
                        if (BarkodIcinAdet != "1")
                        {
                            barkodgram = BarkodIcinAdet;
                        }
                        else
                        {
                            barkodgram = "1";
                        }
                    }
                    if (urununFiyati > 0)
                    {
                        satisFiyat = Convert.ToString(urununFiyati * Convert.ToDouble(barkodgram));
                    }
                    else
                    {
                        satisFiyat = Convert.ToString(Convert.ToDouble(mydr["stk_krt_satis_fiyat_1"].ToString()) * Convert.ToDouble(barkodgram));
                    }
                    //satisfiyat1 = satisfiyat;
                    txtSatisFiyat.Text = satisFiyat;
                    urunAd = mydr["stk_krt_ad"].ToString();
                    urunId = mydr["stk_krt_id"].ToString();
                    //////urun_id = mydr.GetString(0).ToString();
                    tempUrunId = mydr["stk_krt_id"].ToString();
                    UrunEkle(barkodgram);//////uruneklemasa(barkodgram);
                    txtBarkod.Text = "";
                    BarkodIcinAdet = "1";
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
                        #region HAPPY HOUR İÇİNDE İSE, İNDİRİMLİ FİYATINI GETİR
                        SqlConnection sqlhappy2 = new SqlConnection();
                        sqlhappy2.ConnectionString = baglanti.adres2();
                        SqlCommand comhappy2 = new SqlCommand();
                        comhappy2.Connection = sqlhappy2;
                        sqlhappy2.Close();
                        sqlhappy2.Open();
                        comhappy2.CommandText = "select tbl_happy_hour_alt_urun_tutar as fiyat from tbl_happy_hour_ust,tbl_happy_hour_alt " +
                            "where tbl_happy_hour_ust_id=tbl_happy_hour_alt_ust_id " +
                            "and ( getdate() between tbl_happy_hour_bas and tbl_happy_hour_bit )" +
                            "and (" +
                            "convert(datetime,str(datepart(hour,getdate()),2) + ':' + str(datepart(minute,getdate()),2) + ':' + str(datepart(second,getdate()),2))" +
                            " between " +
                            "convert(datetime,str(datepart(hour,tbl_happy_hour_bas),2) + ':' + str(datepart(minute,tbl_happy_hour_bas),2) + ':' + str(datepart(second,tbl_happy_hour_bas),2))" +
                            " and " +
                            "convert(datetime,str(datepart(hour,tbl_happy_hour_bit),2) + ':' + str(datepart(minute,tbl_happy_hour_bit),2) + ':' + str(datepart(second,tbl_happy_hour_bit),2)))" +
                                            "and tbl_happy_hour_ust_durum='1' and substring(tbl_happy_hour_alt_islem_tip,2,1)='1' " +
                            "and tbl_happy_hour_alt_urun_id='" + mydr1["stk_krt_id"].ToString() + "'";
                        SqlDataReader drhappy2 = comhappy2.ExecuteReader();

                        if (drhappy2.Read())
                        {
                            try
                            {
                                urununFiyati = Convert.ToDouble(drhappy2["fiyat"].ToString());
                            }
                            catch
                            {
                                urununFiyati = 0;
                            }
                        }
                        sqlhappy2.Close();
                        #endregion

                        if (mydr1["stk_krt_satis_tur"].ToString() == "0")//STK_KRT_TBL TABLOSUNDA SATIŞ TÜR="0" İSE ADET, "1" İSE GRAMAJ
                        {
                            if (BarkodUrunKilo == "0")
                            {
                                if (BarkodIcinAdet != "1")
                                {
                                    barkodgram = BarkodIcinAdet;
                                }
                                else
                                {
                                    barkodgram = "1";
                                }
                                    //barkodgram = "1";
                               
                            }
                            else
                            {
                                barkodgram = BarkodUrunKilo;
                            }

                        }
                        else
                        {
                            barkodgram = BarkodUrunKilo;
                        }
                        if (urununFiyati > 0)
                        {
                            satisFiyat = Convert.ToString(urununFiyati * Convert.ToDouble(barkodgram));
                        }
                        else
                        {
                            satisFiyat = Convert.ToString(Convert.ToDouble(mydr1["stk_krt_satis_fiyat_1"].ToString()) * Convert.ToDouble(barkodgram));
                        }
                        
                        //satisfiyat1 = satisfiyat;
                        txtSatisFiyat.Text = satisFiyat;
                        urunAd = mydr1["stk_krt_ad"].ToString();
                        urunId = mydr1["stk_krt_id"].ToString();
                        tempUrunId = mydr1["stk_krt_id"].ToString();
                        UrunEkle(barkodgram);//////uruneklemasa(barkodgram);
                        txtBarkod.Text = "";
                        BarkodIcinAdet = "1";
                    }
                }
          
            txtBarkod.Text = "";
            BarkodIcinAdet = "1";
            #endregion
        }

        private bool cikisYapilabilirMi()
        {
            frmAnaForm.adisyonNo = lblAdisyonNo.Text;
            bool cikisYapabilir = false;
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select sip_detay_id from sip_detay_tbl " +
                "where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "' and sip_detay_masa_durum='0' " +
                "and sip_detay_masa_id='1' and sip_detay_tutar<>'0' ";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            if (dr.Read())
            {
                cikisYapabilir = false;
                MessageBox.Show(Dil.MetinCevir("HESAP_KAPATILMADIGINDAN_SATIS_EKRANINI_KAPATAMAZSINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                cikisYapabilir = true;
                 DataTable temp = new DataTable();
            Veritabani.ExecuteDataTable("select sip_temp_adisyon_no from sip_temp_tbl where sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "'", temp);
            if (temp.Rows.Count > 0)
            {

            }
            else
            {
                baglanti.sqlCumlesiYolla("delete from sip_detay_tbl " +
                    "where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "' and sip_detay_masa_durum='0' " +
                    "and sip_detay_masa_id='1' and sip_detay_tutar='0'");
                baglanti.CariBakiyeSil(frmAnaForm.adisyonNo);
                baglanti.HesapHareketSil(frmAnaForm.adisyonNo);
                baglanti.OdemeTblSil(frmAnaForm.adisyonNo);
            }
                // Burada sayacı geri almak adisyon numarasının tekrar kullanılmasına neden olabiliyor.
                // İstenen davranış: boş satışta bile bir sonraki açılışta YENİ adisyon üretilsin.
            }
            sqlCon.Close();
            return cikisYapabilir;
        }

        private void frmHizliSatis_FormClosing(object sender, FormClosingEventArgs e)
        {
            CustomerScreenManager.Instance.BeklemeModu();
            frmAnaForm.formacikmi = "0";
            
            if (frmAnaForm.konfeksiyon == "0")
            {
                if (cikisYapilabilirMi() == true)
                {
                    MusteriEkraniBildirTemizleBekle();
                    frmAnaForm.aktifMasaId = "";
                    frmAnaForm.adisyonNo = "0";
                    e.Cancel = false;
                }
                else
                {
                    e.Cancel = true;
                }
                frmAnaForm.anamiktar = "";
                frmAnaForm.barkodGram = "";
            }
            else
            {
                if (cikisYapilabilirMi() == true)
                {
                    MusteriEkraniBildirTemizleBekle();
                    frmAnaForm.aktifMasaId = "";
                    frmAnaForm.adisyonNo = "0";
                    FindAndKillProcess("RESISFRONTDLL");
                }
                else
                {
                    e.Cancel = true;
                }
                frmAnaForm.anamiktar = "";
                frmAnaForm.barkodGram = "";
            }
 
        }

        private void txtBarkod_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmHizliSatis_MouseMove(object sender, MouseEventArgs e)
        {

        }
        private void AdisyonKapatilmisMi()
        {
            if (frmAnaForm.adisyonNo != "0")
            {
                sqlCon.Close();
                sqlCon.Open();
                SqlCommand sqlCom=new SqlCommand("select sip_detay_id from sip_detay_tbl " +
                    "where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "' " +
                    "and sip_detay_alt_adisyon='0'",sqlCon);      //ALT_ADİSYON 0 İSE ADİSYON BASILMAMIŞ, 1 İSE ADİSYON BASILMIŞ DEMEKTİR.     
                SqlDataReader myDr = sqlCom.ExecuteReader();
                if (myDr.Read())
                {
                    AdisyonAcik = "HAYIR";
                }
                else
                    AdisyonAcik = "EVET";
                sqlCon.Close();
            }

        }
        private void btnAdisyon_Click(object sender, EventArgs e)
        {
            string kontrolsayac=Convert.ToString(sayac_no);

            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "UPDATE sip_temp_tbl SET sip_temp_durum=@2 WHERE sip_temp_adisyon_no=@1 and sip_temp_durum=@3";
            sqlCom.Parameters.Clear();
            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
            sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
            if (sqlCom.ExecuteNonQuery() < 1)
            {
            }



                frmAdisyonSecSatis frm = new frmAdisyonSecSatis();
            frmAdisyonSecSatis.adisyontutari = lblTutar.Text;
            frm.ShowDialog();
           
                double servis = Convert.ToDouble(servisbedeli);
                double islembedel = Convert.ToDouble(lblAdsTutar.Text);
                string sonbedel = (islembedel + (islembedel / 100 * servis)).ToString();
              
                if (indirimtutarivar > 0)
                {
                    AdisyonVeIndirimTutarGetir();
                }

                if (lblIndTutar.Text == "")
                {
                    lblIndTutar.Text = "0";
                }
                Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
                lblTutar.Text = sonbedel;
                #region dolar tutar yaz
                double dolarTutar = Convert.ToDouble(sonbedel);
                string dolarKurDeger = "1";
                Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
                try
                {
                    dolarKurDeger = baglanti.SqlSonucu("select kur_deger from kur_tbl where kur_fyt_brm_id='3' and kur_tarih='" + DateTime.Now.ToString("yyyy-MM-dd 00:00:00") + "'");
                    if (dolarKurDeger == "")
                    {
                        dolarKurDeger = "1";
                    }
                    dolarTutar = Convert.ToDouble(dolarTutar) / Convert.ToDouble(dolarKurDeger);
                }
                catch { }
                lblDolarTutar.Text = Convert.ToString(dolarTutar.ToString("#,##0.00"));
                #endregion
                #region euro tutar yaz
                double euroTutar = Convert.ToDouble(sonbedel);
                string euroKurDeger = "1";
                Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
                try
                {
                    euroKurDeger = baglanti.SqlSonucu("select kur_deger from kur_tbl where kur_fyt_brm_id='4' and kur_tarih='" + DateTime.Now.ToString("yyyy-MM-dd 00:00:00") + "'");
                    if (euroKurDeger == "")
                    {
                        euroKurDeger = "1";
                    }
                    euroTutar = Convert.ToDouble(euroTutar) / Convert.ToDouble(euroKurDeger);
                }
                catch { }
                lblEuroTutar.Text = Convert.ToString(euroTutar.ToString("#,##0.00"));
                #endregion
                lblTutar.Text = sonbedel;
                lblAdsTutar.Text = sonbedel;
          
        }

        private void btnOzellik_Click(object sender, EventArgs e)
        {
            if (listUrun.SelectedItems.Count == 0)
            {
                MessageBox.Show(Dil.MetinCevir("URUN_SECMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            frmEkOzellik.stk_krt_id = listUrun.SelectedItems[0].SubItems[7].Text;
            frmEkOzellik.sip_temp_id = listUrun.SelectedItems[0].SubItems[0].Text;
            frmEkOzellik.kategori_id = listUrun.SelectedItems[0].SubItems[8].Text;
            frmEkOzellik.kullaniciId =frmAnaForm.kullaniciId;
            frmEkOzellik.islemTip = "2";
            frmEkOzellik frm = new frmEkOzellik();
            frm.lblUrunAd.Text = listUrun.SelectedItems[0].SubItems[1].Text;
            frm.ShowDialog();
            SatisUrunDoldur();
        }

        private void btnKalemSil_Click(object sender, EventArgs e)
        {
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
            if (ustSecildi == true) //(listUrun.SelectedItems.Count > 0)
            {
               
                if ( Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[3].Text) > 1)
                {
                    int seciliOlan = listUrun.SelectedItems[0].Index;
                    frmIadeAdet frm = new frmIadeAdet();
                    frmIadeAdet.orjinaadetlisi = (Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[3].Text)).ToString();
                    frmIadeAdet.gonderen = "2";
                    frm.ShowDialog(this);
             
                    listUrun.Items[seciliOlan].Selected = true;
                    IadeninTutari = baglanti.SqlSonucu("select (cast(stk_krt_satis_fiyat_1 as float)*" + IadeninMiktar + ") from stk_krt_tbl where stk_krt_id='" + listUrun.SelectedItems[0].SubItems[7].Text + "'");
                 
                    baglanti.SipIptalTblInsertAdetli(frmAnaForm.adisyonNo, listUrun.SelectedItems[0].SubItems[7].Text, (Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[3].Text)).ToString(), listUrun.SelectedItems[0].SubItems[4].Text, listUrun.SelectedItems[0].SubItems[0].Text,frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "1", IadeninMiktar, IadeninTutari);
                }
                else
                {

                    baglanti.SipIptalTblInsert(frmAnaForm.adisyonNo, listUrun.SelectedItems[0].SubItems[7].Text, (Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[3].Text)).ToString(), listUrun.SelectedItems[0].SubItems[4].Text, listUrun.SelectedItems[0].SubItems[0].Text, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "1");
                }
                if (listUrun.SelectedItems[0].SubItems[7].Text == "1")//KARIŞIK İSE
                {
                    string sip_temp_id = listUrun.SelectedItems[0].SubItems[0].Text;// KARIŞIK ÜRÜNÜN sip_temp_id değeri
                    for (int y = 0; y < listTabak.Items.Count; y++)
                    {
                        baglanti.SipIptalAltTblInsert(frmAnaForm.adisyonNo, listTabak.Items[y].SubItems[4].Text, listTabak.Items[y].SubItems[2].Text, listTabak.Items[y].SubItems[3].Text, listTabak.Items[y].SubItems[0].Text, sip_temp_id, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "1");
                    }
                    baglanti.sqlCumlesiYolla("delete from sip_temp_tbl where sip_temp_alt_id='" + sip_temp_id + "'");
                    TabakDoldur(sip_temp_id);
                }
               
      
                if (Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[3].Text) > 1)
                {

                    baglanti.sqlCumlesiYolla("update sip_temp_tbl set sip_temp_miktar=(" + (Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[3].Text)).ToString() + "-" + IadeninMiktar + "),sip_temp_tutar=(" + listUrun.SelectedItems[0].SubItems[4].Text.Replace(",", "") + "-" + IadeninTutari.Replace(",", "") + ") where sip_temp_id='" + listUrun.SelectedItems[0].SubItems[0].Text + "'");
                    if (((Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[3].Text)) - Convert.ToDecimal(IadeninMiktar)) == 0)
                    {
                        baglanti.sqlCumlesiYolla("delete from sip_temp_tbl where sip_temp_id='" + listUrun.SelectedItems[0].SubItems[0].Text + "'");
                    }
                }
                else
                {
                    baglanti.sqlCumlesiYolla("delete from sip_temp_tbl where sip_temp_id='" + listUrun.SelectedItems[0].SubItems[0].Text + "'");
                }
                SipDetayUpdate();
                SatisUrunDoldur();
                listUrun_Click(sender, e);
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
        
            }
            SatisUrunDoldur();
            txtAdet.Text = "1";
          
        }

        private void txtElAdisyonNo_DoubleClick(object sender, EventArgs e)
        {            
            pnElAdisyon.Size = new Size(558,364);
            pnElAdisyon.Location = new Point(462,395);
            pnElAdisyon.Visible = true;
        }
        private void sayiButonBasAds(object sender, EventArgs e)
        {
            txtElAdisyonNoGir.Text = txtElAdisyonNoGir.Text + ((Button)sender).Name.Substring(4, 1);
        }

        private void btnA1_Click(object sender, EventArgs e)
        {
            sayiButonBasAds(sender, e);
        }

        private void btnA2_Click(object sender, EventArgs e)
        {
            sayiButonBasAds(sender, e);
        }

        private void btnA3_Click(object sender, EventArgs e)
        {
            sayiButonBasAds(sender, e);
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            frmhazir frm = new frmhazir();
          
            frm.ShowDialog();
        }

        private void btnA4_Click(object sender, EventArgs e)
        {
            sayiButonBasAds(sender, e);
        }

        private void btnA5_Click(object sender, EventArgs e)
        {
            sayiButonBasAds(sender, e);
        }

        private void btnA6_Click(object sender, EventArgs e)
        {
            sayiButonBasAds(sender, e);
        }

        private void btnA7_Click(object sender, EventArgs e)
        {
            sayiButonBasAds(sender, e);
        }

        private void btnA8_Click(object sender, EventArgs e)
        {
            sayiButonBasAds(sender, e);
        }

        private void btnA9_Click(object sender, EventArgs e)
        {
            sayiButonBasAds(sender, e);
        }

        private void btnA0_Click(object sender, EventArgs e)
        {
            sayiButonBasAds(sender, e);
        }

        private void btnASil_Click(object sender, EventArgs e)
        {
            txtElAdisyonNoGir.Text = "";
        }

        private void btnElAdsNoKapat_Click(object sender, EventArgs e)
        {
            pnElAdisyon.Visible = false;
        }

        private void btnElAdsNoKaydet_Click(object sender, EventArgs e)
        {
            baglanti.sqlCumlesiYolla("update sip_detay_tbl set sip_detay_el_adisyon_no='"+txtElAdisyonNoGir.Text+"' "+
                "where sip_detay_adisyon_no='"+frmAnaForm.adisyonNo+"'");
            txtElAdisyonNo.Text = txtElAdisyonNoGir.Text;
            pnElAdisyon.Visible = false;
        }

        private void btnGonder_Click(object sender, EventArgs e)
        {
            //////frmAnaForm.adisyonNo = lblAdisyonNo.Text;
            ////sqlCon.Close();
            ////sqlCon.Open();
            ////sqlCom.CommandText = "select tbl_sayac_no from tbl_sayac";
            ////SqlDataReader SqlRdr = sqlCom.ExecuteReader();
            ////if (SqlRdr.Read())
            ////{
            ////    sayac_no = Convert.ToInt32(SqlRdr["tbl_sayac_no"].ToString()) + 1;
            ////    sqlCon.Close();
            ////    sqlCon.Open();
            ////    sqlCom.CommandText = "update tbl_sayac set tbl_sayac_no='"+sayac_no+"'";
            ////    sqlCom.ExecuteNonQuery();
            ////}
            ////else
            ////{
            ////    sayac_no = 1;
            ////}
            //////sqlCon.Close();
            //////sqlCon.Open();
            //////sqlCom.CommandText = "update tbl_sayac set tbl_sayac_no=" + sayac_no;

            KullaniciBul();
            frmAnaForm.gonderimtipi = "1";
            frmAnaForm.yazdirmasekli = "1";
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            gonderimtipi = "1";
            yazdirmasekli = "1";
            if (frmAnaForm.gonderimtipi == "1")
            {
                #region yazıcılı gönder

                if (frmAnaForm.yazdirmasekli == "1")
                {
                    #region kategori seçili ise gonder bolumu
                    #region eski code
                    ////////////                    sqlCon.Close();
////////////                    sqlCon.Open();
////////////                    //SqlCommand mycmd7 = new SqlCommand("select Kategori_Grub,Kategori_Printer,"+
////////////                    //" sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar from "+
////////////                    //"sip_temp_tbl inner join " +
////////////                    //"stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id inner join tbl_kategori_urun " +
////////////                    //"on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on " +
////////////                    //"Kategori_id=tbl_kategori_urun_kat_id where sip_temp_adisyon_no=@1 " +
////////////                    //"and sip_temp_durum=@2 and stk_krt_yazdirilsin='1' group by Kategori_Grub,Kategori_Printer,"+
////////////                    //" sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar", sqlCon);
////////////                    SqlCommand mycmd7 = new SqlCommand("select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id,Kategori_Printer,Kategori_Grub from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id inner join tbl_kategori_urun on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on Kategori_id=tbl_kategori_urun_kat_id where sip_temp_adisyon_no=@1 and sip_temp_durum='0' and stk_krt_yazdirilsin='1' group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id,Kategori_Printer,Kategori_Grub", sqlCon);
////////////                    mycmd7.Parameters.Clear();
////////////                    mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
////////////                    mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
////////////                    SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);

////////////                    DataSet ds7 = new DataSet();
////////////                    myadpt7.Fill(ds7);
////////////                    DataRowCollection drc7 = ds7.Tables[0].Rows;
////////////                    int sayi7 = drc7.Count;
////////////                    #region eski code
////////////                    //////////////////////////if (sayi7 > 0)
////////////                    //////////////////////////{
////////////                    //////////////////////////    foreach (DataRow dr7 in drc7)
////////////                    //////////////////////////    {
////////////                    //////////////////////////        kategori = dr7["Kategori_Grub"].ToString();
////////////                    //////////////////////////        printeradi = dr7["Kategori_Printer"].ToString();
////////////                    //////////////////////////        printDocument1.PrinterSettings.PrinterName = dr7["Kategori_Printer"].ToString();
////////////                    //////////////////////////        //e.PageSettings.PrinterSettings.PrinterName="star2";
////////////                    //////////////////////////        //printPreviewDialog1.ShowDialog(this);
////////////                    //////////////////////////        //printDocument1.PrinterSettings.PrinterName = "SPR1";

////////////                    //////////////////////////    }
////////////                    //////////////////////////    printDocument1.Print();

////////////                    //////////////////////////}
////////////                    //////////////////////////#endregion
                    
////////////////////////////                    else
////////////////////////////                    {
////////////////////////////                        #region kategori seçili değilse bölümü
////////////////////////////                        sqlCon.Close();
////////////////////////////                        sqlCon.Open();
////////////////////////////                        SqlCommand mycmd8 = new SqlCommand("select stk_krt_yazici from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_durum=@2 and stk_krt_yazdirilsin='1'  group by stk_krt_yazici ", sqlCon);
////////////////////////////                        mycmd8.Parameters.Clear();
////////////////////////////                        mycmd8.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
////////////////////////////                        mycmd8.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
////////////////////////////                        SqlDataAdapter myadpt8 = new SqlDataAdapter(mycmd8);
////////////////////////////                        DataSet ds8 = new DataSet();
////////////////////////////                        myadpt8.Fill(ds8);
////////////////////////////                        DataRowCollection drc8 = ds8.Tables[0].Rows;
////////////////////////////                        int sayi8 = drc8.Count;
////////////////////////////                        if (sayi8 > 0)
////////////////////////////                        {

////////////////////////////                            foreach (DataRow dr8 in drc8)
////////////////////////////                            {
////////////////////////////                                kategori = "1";//dr7["Kategori_Grub"].ToString();
////////////////////////////                                printeradi = dr8["stk_krt_yazici"].ToString();
////////////////////////////                                //printDocument1.PrinterSettings.PrinterName = dr7["Kategori_Printer"].ToString();
////////////////////////////                                //e.PageSettings.PrinterSettings.PrinterName="star2";
////////////////////////////                                //printPreviewDialog1.ShowDialog(this);
////////////////////////////                                printDocument1.PrinterSettings.PrinterName = printeradi;// "SPR1";

////////////////////////////                            }
////////////////////////////                            printDocument1.Print();
////////////////////////////                        }
////////////////////////////#endregion
////////////                        #endregion
////////////                    if (sayi7 > 0)
////////////                    {
////////////                        string sonyazici = "";
////////////                        int sayac = 0;
////////////                        foreach (DataRow dr7 in drc7)
////////////                        {
////////////                            ////////////    kategori = dr7["Kategori_Grub"].ToString();
////////////                            ////////////    printeradi = dr7["Kategori_Printer"].ToString();
////////////                            ////////////    printDocument1.PrinterSettings.PrinterName = dr7["Kategori_Printer"].ToString();
////////////                            ////////////    //e.PageSettings.PrinterSettings.PrinterName="star2";
////////////                            ////////////    //printPreviewDialog1.ShowDialog(this);
////////////                            ////////////    //printDocument1.PrinterSettings.PrinterName = "SPR1";
////////////                            ////////////    printDocument1.Print();
////////////                            ////////////}
////////////                            kategori = dr7["Kategori_Grub"].ToString();
////////////                            printeradi = dr7["Kategori_Printer"].ToString();
////////////                            if (sonyazici != "")
////////////                            {
////////////                                if (printeradi != sonyazici)
////////////                                {

////////////                                    printDocument1.PrinterSettings.PrinterName = sonyazici;
////////////                                    printDocument1.Print();
////////////                                    sonyazici = printeradi;
////////////                                }
////////////                            }
////////////                            else
////////////                            {
////////////                                sonyazici = printeradi;
////////////                                ////////printDocument1.PrinterSettings.PrinterName = sonyazici;
////////////                            }
////////////                            //////////sonyazici = printeradi;
////////////                            //////////printDocument1.PrinterSettings.PrinterName = sonyazici;//dr7["Kategori_Printer"].ToString();
////////////                            //e.PageSettings.PrinterSettings.PrinterName="star2";
////////////                            //printPreviewDialog1.ShowDialog(this);
////////////                            //printDocument1.PrinterSettings.PrinterName = "SPR1";

////////////                            if (sayac == drc7.Count - 1)
////////////                            {
////////////                                printDocument1.PrinterSettings.PrinterName = printeradi;
////////////                                printDocument1.Print();
////////////                                sonyazici = printeradi;
////////////                            }
////////////                            sayac++;
////////////                        }
////////////                    }
////////////                    #endregion
////////////                    else
////////////                    {
////////////                        #region kategori seçili değilse bölümü
////////////                        sqlCon.Close();
////////////                        sqlCon.Open();
////////////                        SqlCommand mycmd8 = new SqlCommand("select stk_krt_yazici from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_durum=@2 and stk_krt_yazdirilsin='1'  group by stk_krt_yazici ", sqlCon);
////////////                        mycmd8.Parameters.Clear();
////////////                        mycmd8.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
////////////                        mycmd8.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
////////////                        SqlDataAdapter myadpt8 = new SqlDataAdapter(mycmd8);
////////////                        DataSet ds8 = new DataSet();
////////////                        myadpt8.Fill(ds8);
////////////                        DataRowCollection drc8 = ds8.Tables[0].Rows;
////////////                        int sayi8 = drc8.Count;
////////////                        if (sayi8 > 0)
////////////                        {
////////////                            string sonyazici2 = "";
////////////                            int sayac2 = 0;
////////////                            foreach (DataRow dr8 in drc8)
////////////                            {
////////////                                ////////kategori = "1";//dr7["Kategori_Grub"].ToString();
////////////                                ////////printeradi = dr8["stk_krt_yazici"].ToString();
////////////                                //////////printDocument1.PrinterSettings.PrinterName = dr7["Kategori_Printer"].ToString();
////////////                                //////////e.PageSettings.PrinterSettings.PrinterName="star2";
////////////                                //////////printPreviewDialog1.ShowDialog(this);
////////////                                ////////printDocument1.PrinterSettings.PrinterName = "SPR1";
////////////                                //kategori = dr7["Kategori_Grub"].ToString();
////////////                                printeradi = dr8["stk_krt_yazici"].ToString();
////////////                                if (sonyazici2 != "")
////////////                                {
////////////                                    if (printeradi != sonyazici2)
////////////                                    {

////////////                                        printDocument1.PrinterSettings.PrinterName = sonyazici2;
////////////                                        printDocument1.Print();
////////////                                        sonyazici2 = printeradi;
////////////                                    }
////////////                                }
////////////                                else
////////////                                {
////////////                                    sonyazici2 = printeradi;
////////////                                    ////////printDocument1.PrinterSettings.PrinterName = sonyazici;
////////////                                }
////////////                                if (sayac2 == drc8.Count - 1)
////////////                                {
////////////                                    printDocument1.PrinterSettings.PrinterName = printeradi;
////////////                                    printDocument1.Print();
////////////                                    sonyazici2 = printeradi;
////////////                                }
////////////                                sayac2++;

////////////                            }
////////////                            /////////printDocument1.Print();
////////////                        }
////////////                        #endregion
                    ////////////                    }
                    #endregion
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
                    SqlCommand mycmd7 = new SqlCommand("select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id,Kategori_Printer,Kategori_Grub from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id inner join tbl_kategori_urun on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on Kategori_id=tbl_kategori_urun_kat_id where sip_temp_adisyon_no=@1 and sip_temp_durum='0' and stk_krt_yazdirilsin='1' and Kategori_Printer!='' group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id,Kategori_Printer,Kategori_Grub", sqlCon);
                    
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
                                    printDocument1.PrinterSettings.PrinterName = atananyazici;//sonyazici;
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
                                printDocument1.Print();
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
                                        printername = sonyazici2;
                                        printDocument1.Print();
                                        atananyazici="";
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
                                    atananyazici = printeradi;
                                    printername = printeradi;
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
                sqlCom.CommandText = "UPDATE sip_temp_tbl SET sip_temp_durum=@2 WHERE sip_temp_adisyon_no=@1 and sip_temp_durum=@3";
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
            SatisUrunDoldur();
            
        }

        public static string printername = "";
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
                MessageBox.Show(Dil.MetinCevir("GÖNDERİLECEK ÜRÜN YOK-UPDATE sip_temp_tbl"), Dil.MetinCevir("HATA"));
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
            ////////////{
            ////////////    sqlCon.Close();
            ////////////    sqlCon.Open();
            ////////////    #region tasarımı çek
            ////////////    sqlCom.CommandText = "select [tbl_adisyon_dizayn_id],[tbl_adisyon_dizayn_tip_id]," +
            ////////////       " [tbl_adisyon_dizayn_1],[tbl_adisyon_dizayn_2],[tbl_adisyon_dizayn_3],[tbl_adisyon_dizayn_4]" +
            ////////////       ",[tbl_adisyon_dizayn_5],[tbl_adisyon_dizayn_6],[tbl_adisyon_dizayn_7],[tbl_adisyon_dizayn_8]" +
            ////////////       ",[tbl_adisyon_dizayn_9],[tbl_adisyon_dizayn_10],[tbl_adisyon_dizayn_11],[tbl_adisyon_dizayn_12]" +
            ////////////       ",[tbl_adisyon_dizayn_13],[tbl_adisyon_dizayn_14],[tbl_adisyon_dizayn_15],[tbl_adisyon_dizayn_16]" +
            ////////////       ",[tbl_adisyon_dizayn_17],[tbl_adisyon_dizayn_18],[tbl_adisyon_dizayn_19],[tbl_adisyon_dizayn_20]" +
            ////////////       ",[tbl_adisyon_dizayn_21],[tbl_adisyon_dizayn_22],[tbl_adisyon_dizayn_23],[tbl_adisyon_dizayn_24]" +
            ////////////       ",[tbl_adisyon_dizayn_25],[tbl_adisyon_dizayn_26],[tbl_adisyon_dizayn_27],[tbl_adisyon_dizayn_28]" +
            ////////////       ",[tbl_adisyon_dizayn_29],[tbl_adisyon_dizayn_30],[tbl_adisyon_dizayn_31],[tbl_adisyon_dizayn_32]" +
            ////////////       ",[tbl_adisyon_dizayn_33],[tbl_adisyon_dizayn_34],[tbl_adisyon_dizayn_35],[tbl_adisyon_dizayn_36]" +
            ////////////       ",[tbl_adisyon_dizayn_37],[tbl_adisyon_dizayn_38],[tbl_adisyon_dizayn_39],[tbl_adisyon_dizayn_40]" +
            ////////////       ",[tbl_adisyon_dizayn_41],[tbl_adisyon_dizayn_42],[tbl_adisyon_dizayn_43],[tbl_adisyon_dizayn_44]" +
            ////////////       ",[tbl_adisyon_dizayn_45],[tbl_adisyon_dizayn_46],[tbl_adisyon_dizayn_47],[tbl_adisyon_dizayn_48]" +
            ////////////       ",[tbl_adisyon_dizayn_49],[tbl_adisyon_dizayn_50],[tbl_adisyon_dizayn_51],[tbl_adisyon_dizayn_52]" +
            ////////////       ",[tbl_adisyon_dizayn_53],[tbl_adisyon_dizayn_54],[tbl_adisyon_dizayn_55],[tbl_adisyon_dizayn_56]" +
            ////////////       ",[tbl_adisyon_dizayn_57],[tbl_adisyon_dizayn_58],[tbl_adisyon_dizayn_59],[tbl_adisyon_dizayn_60]" +
            ////////////       ",[tbl_adisyon_dizayn_61],[tbl_adisyon_dizayn_62],[tbl_adisyon_dizayn_63],[tbl_adisyon_dizayn_64]" +
            ////////////       ",[tbl_adisyon_dizayn_65],[tbl_adisyon_dizayn_66],[tbl_adisyon_dizayn_67],[tbl_adisyon_dizayn_68]" +
            ////////////       ",[tbl_adisyon_dizayn_69],[tbl_adisyon_dizayn_70],[tbl_adisyon_dizayn_71],[tbl_adisyon_dizayn_72]" +
            ////////////       ",[tbl_adisyon_dizayn_73],[tbl_adisyon_dizayn_74],[tbl_adisyon_dizayn_75],[tbl_adisyon_dizayn_76]" +
            ////////////       ",[tbl_adisyon_dizayn_77],[tbl_adisyon_dizayn_78],[tbl_adisyon_dizayn_79],[tbl_adisyon_dizayn_80]" +
            ////////////       ",[tbl_adisyon_dizayn_81],[tbl_adisyon_dizayn_82],[tbl_adisyon_dizayn_83],[tbl_adisyon_dizayn_84]" +
            ////////////       ",[tbl_adisyon_dizayn_85],[tbl_adisyon_dizayn_86],[tbl_adisyon_dizayn_87]" +
            ////////////       ",[tbl_adisyon_dizayn_90],[tbl_adisyon_dizayn_91],[tbl_adisyon_dizayn_92],[tbl_adisyon_dizayn_93]," +
            ////////////       "[tbl_adisyon_dizayn_94],[tbl_adisyon_dizayn_95],[tbl_adisyon_dizayn_96],[tbl_adisyon_dizayn_97]," +
            ////////////       "[tbl_adisyon_dizayn_98],[tbl_adisyon_dizayn_99],[tbl_adisyon_dizayn_100],[tbl_adisyon_dizayn_101]" +
            ////////////       "FROM [tbl_adisyon_dizayn] where tbl_adisyon_varsayilan='1' and " +
            ////////////       "tbl_adisyon_dizayn_tip_id='6' and tbl_adisyon_dizayn_durum='1'";
            ////////////    #endregion
            ////////////    SqlDataReader mysqlrdrprint = sqlCom.ExecuteReader();
            ////////////    if (mysqlrdrprint.Read())
            ////////////    {
            ////////////        #region
            ////////////        string dizayn1 = mysqlrdrprint["tbl_adisyon_dizayn_1"].ToString();
            ////////////        string dizayn2 = mysqlrdrprint["tbl_adisyon_dizayn_2"].ToString();
            ////////////        string dizayn3 = mysqlrdrprint["tbl_adisyon_dizayn_3"].ToString();
            ////////////        string dizayn4 = mysqlrdrprint["tbl_adisyon_dizayn_4"].ToString();
            ////////////        string dizayn5 = mysqlrdrprint["tbl_adisyon_dizayn_5"].ToString();
            ////////////        string dizayn6 = mysqlrdrprint["tbl_adisyon_dizayn_6"].ToString();
            ////////////        string dizayn7 = mysqlrdrprint["tbl_adisyon_dizayn_7"].ToString();
            ////////////        string dizayn8 = mysqlrdrprint["tbl_adisyon_dizayn_8"].ToString();
            ////////////        string dizayn9 = mysqlrdrprint["tbl_adisyon_dizayn_9"].ToString();
            ////////////        string dizayn10 = mysqlrdrprint["tbl_adisyon_dizayn_10"].ToString();
            ////////////        string dizayn11 = mysqlrdrprint["tbl_adisyon_dizayn_11"].ToString();
            ////////////        string dizayn12 = mysqlrdrprint["tbl_adisyon_dizayn_12"].ToString();
            ////////////        string dizayn13 = mysqlrdrprint["tbl_adisyon_dizayn_13"].ToString();
            ////////////        string dizayn14 = mysqlrdrprint["tbl_adisyon_dizayn_14"].ToString();
            ////////////        string dizayn15 = mysqlrdrprint["tbl_adisyon_dizayn_15"].ToString();
            ////////////        string dizayn16 = mysqlrdrprint["tbl_adisyon_dizayn_16"].ToString();
            ////////////        string dizayn17 = mysqlrdrprint["tbl_adisyon_dizayn_17"].ToString();
            ////////////        string dizayn18 = mysqlrdrprint["tbl_adisyon_dizayn_18"].ToString();
            ////////////        string dizayn19 = mysqlrdrprint["tbl_adisyon_dizayn_19"].ToString();
            ////////////        string dizayn20 = mysqlrdrprint["tbl_adisyon_dizayn_20"].ToString();
            ////////////        string dizayn21 = mysqlrdrprint["tbl_adisyon_dizayn_21"].ToString();
            ////////////        string dizayn22 = mysqlrdrprint["tbl_adisyon_dizayn_22"].ToString();
            ////////////        string dizayn23 = mysqlrdrprint["tbl_adisyon_dizayn_23"].ToString();
            ////////////        string dizayn24 = mysqlrdrprint["tbl_adisyon_dizayn_24"].ToString();
            ////////////        string dizayn25 = mysqlrdrprint["tbl_adisyon_dizayn_25"].ToString();
            ////////////        string dizayn26 = mysqlrdrprint["tbl_adisyon_dizayn_26"].ToString();
            ////////////        string dizayn27 = mysqlrdrprint["tbl_adisyon_dizayn_27"].ToString();
            ////////////        string dizayn28 = mysqlrdrprint["tbl_adisyon_dizayn_28"].ToString();
            ////////////        string dizayn29 = mysqlrdrprint["tbl_adisyon_dizayn_29"].ToString();
            ////////////        string dizayn30 = mysqlrdrprint["tbl_adisyon_dizayn_30"].ToString();
            ////////////        string dizayn31 = mysqlrdrprint["tbl_adisyon_dizayn_31"].ToString();
            ////////////        string dizayn32 = mysqlrdrprint["tbl_adisyon_dizayn_32"].ToString();
            ////////////        string dizayn33 = mysqlrdrprint["tbl_adisyon_dizayn_33"].ToString();
            ////////////        string dizayn34 = mysqlrdrprint["tbl_adisyon_dizayn_34"].ToString();
            ////////////        string dizayn35 = mysqlrdrprint["tbl_adisyon_dizayn_35"].ToString();
            ////////////        string dizayn36 = mysqlrdrprint["tbl_adisyon_dizayn_36"].ToString();
            ////////////        string dizayn37 = mysqlrdrprint["tbl_adisyon_dizayn_37"].ToString();
            ////////////        string dizayn38 = mysqlrdrprint["tbl_adisyon_dizayn_38"].ToString();
            ////////////        string dizayn39 = mysqlrdrprint["tbl_adisyon_dizayn_39"].ToString();
            ////////////        string dizayn40 = mysqlrdrprint["tbl_adisyon_dizayn_40"].ToString();
            ////////////        string dizayn41 = mysqlrdrprint["tbl_adisyon_dizayn_41"].ToString();
            ////////////        string dizayn42 = mysqlrdrprint["tbl_adisyon_dizayn_42"].ToString();
            ////////////        string dizayn43 = mysqlrdrprint["tbl_adisyon_dizayn_43"].ToString();
            ////////////        string dizayn44 = mysqlrdrprint["tbl_adisyon_dizayn_44"].ToString();
            ////////////        string dizayn45 = mysqlrdrprint["tbl_adisyon_dizayn_45"].ToString();
            ////////////        string dizayn46 = mysqlrdrprint["tbl_adisyon_dizayn_46"].ToString();
            ////////////        string dizayn47 = mysqlrdrprint["tbl_adisyon_dizayn_47"].ToString();
            ////////////        string dizayn48 = mysqlrdrprint["tbl_adisyon_dizayn_48"].ToString();
            ////////////        string dizayn49 = mysqlrdrprint["tbl_adisyon_dizayn_49"].ToString();
            ////////////        string dizayn50 = mysqlrdrprint["tbl_adisyon_dizayn_50"].ToString();
            ////////////        string dizayn51 = mysqlrdrprint["tbl_adisyon_dizayn_51"].ToString();
            ////////////        string dizayn52 = mysqlrdrprint["tbl_adisyon_dizayn_52"].ToString();
            ////////////        string dizayn53 = mysqlrdrprint["tbl_adisyon_dizayn_53"].ToString();
            ////////////        string dizayn54 = mysqlrdrprint["tbl_adisyon_dizayn_54"].ToString();
            ////////////        string dizayn55 = mysqlrdrprint["tbl_adisyon_dizayn_55"].ToString();
            ////////////        string dizayn56 = mysqlrdrprint["tbl_adisyon_dizayn_56"].ToString();
            ////////////        string dizayn57 = mysqlrdrprint["tbl_adisyon_dizayn_57"].ToString();
            ////////////        string dizayn58 = mysqlrdrprint["tbl_adisyon_dizayn_58"].ToString();
            ////////////        string dizayn59 = mysqlrdrprint["tbl_adisyon_dizayn_59"].ToString();
            ////////////        string dizayn60 = mysqlrdrprint["tbl_adisyon_dizayn_60"].ToString();
            ////////////        string dizayn61 = mysqlrdrprint["tbl_adisyon_dizayn_61"].ToString();
            ////////////        string dizayn62 = mysqlrdrprint["tbl_adisyon_dizayn_62"].ToString();
            ////////////        string dizayn63 = mysqlrdrprint["tbl_adisyon_dizayn_63"].ToString();
            ////////////        string dizayn64 = mysqlrdrprint["tbl_adisyon_dizayn_64"].ToString();
            ////////////        string dizayn65 = mysqlrdrprint["tbl_adisyon_dizayn_65"].ToString();
            ////////////        string dizayn66 = mysqlrdrprint["tbl_adisyon_dizayn_66"].ToString();
            ////////////        string dizayn67 = mysqlrdrprint["tbl_adisyon_dizayn_67"].ToString();
            ////////////        string dizayn68 = mysqlrdrprint["tbl_adisyon_dizayn_68"].ToString();
            ////////////        string dizayn69 = mysqlrdrprint["tbl_adisyon_dizayn_69"].ToString();
            ////////////        string dizayn70 = mysqlrdrprint["tbl_adisyon_dizayn_70"].ToString();
            ////////////        string dizayn71 = mysqlrdrprint["tbl_adisyon_dizayn_71"].ToString();
            ////////////        string dizayn72 = mysqlrdrprint["tbl_adisyon_dizayn_72"].ToString();
            ////////////        string dizayn73 = mysqlrdrprint["tbl_adisyon_dizayn_73"].ToString();
            ////////////        string dizayn74 = mysqlrdrprint["tbl_adisyon_dizayn_74"].ToString();
            ////////////        string dizayn75 = mysqlrdrprint["tbl_adisyon_dizayn_75"].ToString();
            ////////////        string dizayn76 = mysqlrdrprint["tbl_adisyon_dizayn_76"].ToString();
            ////////////        string dizayn77 = mysqlrdrprint["tbl_adisyon_dizayn_77"].ToString();
            ////////////        string dizayn78 = mysqlrdrprint["tbl_adisyon_dizayn_78"].ToString();
            ////////////        string dizayn79 = mysqlrdrprint["tbl_adisyon_dizayn_79"].ToString();
            ////////////        string dizayn80 = mysqlrdrprint["tbl_adisyon_dizayn_80"].ToString();
            ////////////        string dizayn81 = mysqlrdrprint["tbl_adisyon_dizayn_81"].ToString();
            ////////////        string dizayn82 = mysqlrdrprint["tbl_adisyon_dizayn_82"].ToString();
            ////////////        string dizayn83 = mysqlrdrprint["tbl_adisyon_dizayn_83"].ToString();
            ////////////        string dizayn84 = mysqlrdrprint["tbl_adisyon_dizayn_84"].ToString();
            ////////////        string dizayn90 = mysqlrdrprint["tbl_adisyon_dizayn_90"].ToString();
            ////////////        string dizayn91 = mysqlrdrprint["tbl_adisyon_dizayn_91"].ToString();
            ////////////        string dizayn92 = mysqlrdrprint["tbl_adisyon_dizayn_92"].ToString();
            ////////////        string dizayn93 = mysqlrdrprint["tbl_adisyon_dizayn_93"].ToString();
            ////////////        string dizayn94 = mysqlrdrprint["tbl_adisyon_dizayn_94"].ToString();
            ////////////        string dizayn95 = mysqlrdrprint["tbl_adisyon_dizayn_95"].ToString();
            ////////////        string dizayn96 = mysqlrdrprint["tbl_adisyon_dizayn_96"].ToString();
            ////////////        string dizayn97 = mysqlrdrprint["tbl_adisyon_dizayn_97"].ToString();
            ////////////        string dizayn98 = mysqlrdrprint["tbl_adisyon_dizayn_98"].ToString();
            ////////////        string dizayn99 = mysqlrdrprint["tbl_adisyon_dizayn_99"].ToString();
            ////////////        string dizayn100 = mysqlrdrprint["tbl_adisyon_dizayn_100"].ToString();
            ////////////        string dizayn101 = mysqlrdrprint["tbl_adisyon_dizayn_101"].ToString();
            ////////////        #endregion
            ////////////        StringFormat drawFormat = new StringFormat();
            ////////////        drawFormat.FormatFlags = StringFormatFlags.DisplayFormatControl;
            ////////////        #region adisyon bastırırlıyor
            ////////////        Font font = new Font("arial", 9);//Times New Roman-Arial
            ////////////        Brush siyah;
            ////////////        siyah = Brushes.Black;
            ////////////        //sqlCon.Close();
            ////////////        //sqlCon.Open();
            ////////////        //SqlCommand mycmd3 = new SqlCommand("SELECT sum(odeme_tutar)as tutar FROM odeme_tbl where odeme_adisyon_no=@1 group by odeme_adisyon_no", sqlCon);
            ////////////        //mycmd3.Parameters.Clear();
            ////////////        //mycmd3.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;

            ////////////        //SqlDataReader mydr3 = mycmd3.ExecuteReader();
            ////////////        //if (mydr3.Read())
            ////////////        //{

            ////////////        //    podenmis = mydr3["tutar"].ToString();

            ////////////        //}
            ////////////        //else
            ////////////        //{
            ////////////        //    podenmis = "0";
            ////////////        //}

            ////////////        sqlCon.Close();
            ////////////        sqlCon.Open();
            ////////////        SqlCommand mycmd33 = new SqlCommand("select sum(sip_temp_tutar) as toptoplam from sip_temp_tbl " +
            ////////////    "where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'" +
            ////////////    "group by sip_temp_adisyon_no", sqlCon);
            ////////////        mycmd33.Parameters.Clear();
            ////////////        mycmd33.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////        SqlDataAdapter myadpt33 = new SqlDataAdapter(mycmd33);
            ////////////        DataSet ds33 = new DataSet();
            ////////////        myadpt33.Fill(ds33);
            ////////////        DataRowCollection drc33 = ds33.Tables[0].Rows;
            ////////////        int sayi33 = drc33.Count;
            ////////////        if (sayi33 > 0)
            ////////////        {

            ////////////            foreach (DataRow dr33 in drc33)
            ////////////            {


            ////////////                //ptoplam = dr33["toptoplam"].ToString();
            ////////////                //pindirim = dr33["sip_detay_indirim_tutar"].ToString();
            ////////////                //label1.Text = ptoplam;
            ////////////                //label1.Text = pindirim;
            ////////////            }
            ////////////        }
            ////////////        SqlCommand mycmd1 = new SqlCommand("select kullanici_ad,sip_detay_tutar,masa_ad,sip_detay_alt_adisyon," +
            ////////////    "sip_detay_adisyon_no,sip_detay_indirim_tutar,sip_detay_kuver_adet,sip_detay_acilis_tarih " +
            ////////////    "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
            ////////////    "inner join masa_tbl on masa_id=sip_detay_masa_id inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no " +
            ////////////    "where sip_detay_adisyon_no=@1 and sip_temp_durum='0'", sqlCon);
            ////////////        mycmd1.Parameters.Clear();
            ////////////        mycmd1.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////        SqlDataAdapter myadpt1 = new SqlDataAdapter(mycmd1);
            ////////////        DataSet ds1 = new DataSet();
            ////////////        myadpt1.Fill(ds1);
            ////////////        DataRowCollection drc1 = ds1.Tables[0].Rows;
            ////////////        int sayi1 = drc1.Count;
            ////////////        if (sayi1 > 0)
            ////////////        {

            ////////////            foreach (DataRow dr1 in drc1)
            ////////////            {

            ////////////                adkul = dr1["kullanici_ad"].ToString().Replace("ü", "u");
            ////////////                adkul = dr1["kullanici_ad"].ToString().Replace("Ü", "U");
            ////////////                adkul = adkul.Replace("ö", "o");
            ////////////                adkul = adkul.Replace("Ö", "O");
            ////////////                adkul = adkul.Replace("İ", "I");
            ////////////                adkul = adkul.Replace("ı", "i");
            ////////////                adkul = adkul.Replace("Ğ", "G");
            ////////////                adkul = adkul.Replace("ğ", "g");
            ////////////                adkul = adkul.Replace("Ş", "S");
            ////////////                adkul = adkul.Replace("ş", "s");
            ////////////                adkul = adkul.Replace("Ç", "C");
            ////////////                adkul = adkul.Replace("ç", "c");

            ////////////                pkuver = dr1["sip_detay_kuver_adet"].ToString();
            ////////////                pgarson = adkul;
            ////////////                pmasa = dr1["masa_ad"].ToString();
            ////////////                // ptoplam = dr1["sip_detay_tutar"].ToString();
            ////////////                pindirim = dr1["sip_detay_indirim_tutar"].ToString();
            ////////////                //label1.Text = ptoplam;
            ////////////                //label1.Text = pindirim;
            ////////////            }
            ////////////        }

            ////////////        int y = 0;
            ////////////        x2 = "55";
            ////////////        y2 = "90";
            ////////////        y1 = "210";
            ////////////        e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            ////////////        if (dizayn90 == "0")
            ////////////        {
            ////////////            e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, font, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
            ////////////        }
            ////////////        else
            ////////////        {
            ////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////            e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, fontBold, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
            ////////////        }
            ////////////        e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), font, siyah, Convert.ToInt32(dizayn2)+5, Convert.ToInt32(dizayn3)+5);
            ////////////        if (dizayn91 == "0")
            ////////////        {
            ////////////            e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
            ////////////        }
            ////////////        else
            ////////////        {
            ////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////            e.Graphics.DrawString(dizayn11 + " " + pgarson, fontBold, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
            ////////////        }
            ////////////        //////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            ////////////        if (dizayn92 == "0")
            ////////////        {
            ////////////            e.Graphics.DrawString(dizayn6 + " " + pmasa, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            ////////////        }
            ////////////        else
            ////////////        {
            ////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////            e.Graphics.DrawString(dizayn6 + " " + pmasa, fontBold, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            ////////////        }
            ////////////        if (dizayn93 == "0")
            ////////////        {
            ////////////            e.Graphics.DrawString(dizayn16 + " " + pkuver, font, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
            ////////////        }
            ////////////        else
            ////////////        {
            ////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////            e.Graphics.DrawString(dizayn16 + " " + pkuver, fontBold, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
            ////////////        }
            ////////////        if (dizayn94 == "0")
            ////////////        {
            ////////////            e.Graphics.DrawString(dizayn21, font, siyah, Convert.ToInt32(dizayn22), Convert.ToInt32(dizayn23));
            ////////////        }
            ////////////        else
            ////////////        {
            ////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////            e.Graphics.DrawString(dizayn21 + " ", fontBold, siyah, Convert.ToInt32(dizayn22), Convert.ToInt32(dizayn23));
            ////////////        }
            ////////////        if (dizayn95 == "0")
            ////////////        {
            ////////////            e.Graphics.DrawString(dizayn26, font, siyah, Convert.ToInt32(dizayn27), Convert.ToInt32(dizayn28));
            ////////////        }
            ////////////        else
            ////////////        {
            ////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////            e.Graphics.DrawString(dizayn26 + " ", fontBold, siyah, Convert.ToInt32(dizayn27), Convert.ToInt32(dizayn28));
            ////////////        }
            ////////////        if (dizayn96 == "0")
            ////////////        {
            ////////////            e.Graphics.DrawString(dizayn31, font, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
            ////////////        }
            ////////////        else
            ////////////        {
            ////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////            //e.Graphics.DrawString(dizayn31 + " ", fontBold, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
            ////////////        }
            ////////////        //e.Graphics.DrawString("-------------------------------", font, siyah, Convert.ToInt32(dizayn21), Convert.ToInt32(dizayn70));

            ////////////        #region karısık olmadan bas
            ////////////        sqlCon.Close();
            ////////////        sqlCon.Open();
            ////////////        SqlCommand mycmd = new SqlCommand("select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
            ////////////            "sum(sip_temp_miktar)as toplam,sum(sip_temp_tutar)as tutartoplam from sip_temp_tbl " +
            ////////////            "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 " +
            ////////////            "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' and sip_temp_durum='0' group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
            ////////////            "sip_temp_alt_id,sip_temp_miktar order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar", sqlCon);
            ////////////        mycmd.Parameters.Clear();
            ////////////        mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////        SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
            ////////////        DataSet ds = new DataSet();
            ////////////        myadpt.Fill(ds);
            ////////////        DataRowCollection drc = ds.Tables[0].Rows;
            ////////////        int sayi = drc.Count;
            ////////////        if (sayi > 0)
            ////////////        {
            ////////////            y = Convert.ToInt32(dizayn63);
            ////////////            foreach (DataRow dr in drc)
            ////////////            {

            ////////////                #region tüm ürünler bastırılıyo
            ////////////                string ad = dr["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////                ad = dr["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////                ad = ad.Replace("ö", "o");
            ////////////                ad = ad.Replace("Ö", "O");
            ////////////                ad = ad.Replace("İ", "I");
            ////////////                ad = ad.Replace("ı", "i");
            ////////////                ad = ad.Replace("Ğ", "G");
            ////////////                ad = ad.Replace("ğ", "g");
            ////////////                ad = ad.Replace("Ş", "S");
            ////////////                ad = ad.Replace("ş", "s");
            ////////////                ad = ad.Replace("Ç", "C");
            ////////////                ad = ad.Replace("ç", "c");
            ////////////                if (ad == "KARISIK")
            ////////////                {

            ////////////                }
            ////////////                else
            ////////////                {
            ////////////                    if (ad.Length > 15)
            ////////////                    {
            ////////////                        ad = ad.Substring(0, 15);
            ////////////                    }
            ////////////                    else
            ////////////                    {
            ////////////                        ad = ad;
            ////////////                    }


            ////////////                    //tooo = Math.Round(Convert.ToDecimal(dr["Tutar"].ToString()), 2);
            ////////////                    //MessageBox.Show(Convert.ToString(Convert.ToDecimal(dr["Tutar"].ToString()).ToString("#,##0.00")));


            ////////////                    string tip = "";
            ////////////                    if (Convert.ToInt32(dr["toplam"]) <= 0)
            ////////////                    {
            ////////////                        tip = ".";
            ////////////                    }
            ////////////                    else
            ////////////                    {
            ////////////                        tip = dr["toplam"].ToString();
            ////////////                    }
            ////////////                    //if(dr["sip_temp_miktar"].ToString()=="1.00000")
            ////////////                    //tip="1";
            ////////////                    //else if(dr["sip_temp_miktar"].ToString()=="0.50000")
            ////////////                    //tip="0,5";
            ////////////                    //else if(dr["sip_temp_miktar"].ToString()=="1.50000")
            ////////////                    //tip="1,5";
            ////////////                    //else if(dr["sip_temp_miktar"].ToString()=="200000")
            ////////////                    //tip="2";	
            ////////////                    //else
            ////////////                    //tip=".";

            ////////////                    e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            ////////////                    e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            ////////////                    if (tip == ".")
            ////////////                    {
            ////////////                        e.Graphics.DrawString(dr["toplam"].ToString(), font, siyah, Convert.ToInt32(dizayn64), y, drawFormat);
            ////////////                    }
            ////////////                    else
            ////////////                    {
            ////////////                        string toplam = dr["tutartoplam"].ToString();
            ////////////                        toplam = Convert.ToString(Convert.ToDecimal(toplam).ToString("#,##0.00#"));
            ////////////                        //string miktar = tip;
            ////////////                        string miktar = dr["toplam"].ToString();
            ////////////                        miktar = Convert.ToString(Convert.ToDecimal(miktar).ToString("#,##0.##"));
            ////////////                        e.Graphics.DrawString(miktar, font, siyah, Convert.ToInt32(dizayn64), y);
            ////////////                        e.Graphics.DrawString(toplam, font, siyah, Convert.ToInt32(dizayn66), y);
            ////////////                    }
            ////////////                    #region ekstra ozellik ekleye bakılıyor
            ////////////                    sqlCon.Close();
            ////////////                    sqlCon.Open();
            ////////////                    SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
            ////////////                        "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", sqlCon);
            ////////////                    mycmd7.Parameters.Clear();
            ////////////                    mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            ////////////                    mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            ////////////                    mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////                    SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
            ////////////                    DataSet ds7 = new DataSet();
            ////////////                    myadpt7.Fill(ds7);
            ////////////                    DataRowCollection drc7 = ds7.Tables[0].Rows;
            ////////////                    int sayi7 = drc7.Count;
            ////////////                    if (sayi7 > 0)
            ////////////                    {

            ////////////                        foreach (DataRow dr7 in drc7)
            ////////////                        {
            ////////////                            string ozelad1;
            ////////////                            if (dr7["ekstra_ad"].ToString().Length > 20)
            ////////////                                ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
            ////////////                            else
            ////////////                                ozelad1 = dr7["ekstra_ad"].ToString();
            ////////////                            e.Graphics.DrawString(ozelad1, font, siyah, 20, y + 5);
            ////////////                            y = y + 5;

            ////////////                        }
            ////////////                    }
            ////////////                    y = y + Convert.ToInt32(dizayn68);
            ////////////                    sqlCon.Close();
            ////////////                    sqlCon.Open();
            ////////////                    //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            ////////////                    SqlCommand mycmd2 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
            ////////////                        "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
            ////////////                        "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
            ////////////                        "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
            ////////////                        "and ekstra_mlzm_ekle_sip_temp_id=@2", sqlCon);
            ////////////                    mycmd2.Parameters.Clear();
            ////////////                    mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            ////////////                    mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            ////////////                    mycmd2.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////                    SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            ////////////                    DataSet ds2 = new DataSet();
            ////////////                    myadpt2.Fill(ds2);
            ////////////                    DataRowCollection drc2 = ds2.Tables[0].Rows;
            ////////////                    int sayi2 = drc2.Count;
            ////////////                    if (sayi2 > 0)
            ////////////                    {
            ////////////                        #region urun ozellik kayıt ediliyo
            ////////////                        foreach (DataRow dr2 in drc2)
            ////////////                        {

            ////////////                            ad = dr2["malzemeAd"].ToString().Replace("ü", "u");
            ////////////                            ad = dr2["malzemeAd"].ToString().Replace("Ü", "U");
            ////////////                            ad = ad.Replace("ö", "o");
            ////////////                            ad = ad.Replace("Ö", "O");
            ////////////                            ad = ad.Replace("İ", "I");
            ////////////                            ad = ad.Replace("ı", "i");
            ////////////                            ad = ad.Replace("Ğ", "G");
            ////////////                            ad = ad.Replace("ğ", "g");
            ////////////                            ad = ad.Replace("Ş", "S");
            ////////////                            ad = ad.Replace("ş", "s");
            ////////////                            ad = ad.Replace("Ç", "C");
            ////////////                            ad = ad.Replace("ç", "c");
            ////////////                            string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            ////////////                            string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            ////////////                            if (ad.Length > 25)
            ////////////                                ad = ad.Substring(0, 25);
            ////////////                            else
            ////////////                                ad = ad;
            ////////////                            e.Graphics.DrawString(ad + " " + miktar, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            ////////////                            y = y + Convert.ToInt32(dizayn68);


            ////////////                        }
            ////////////                        #endregion
            ////////////                    }

            ////////////                    #endregion
            ////////////                    sqlCon.Close();
            ////////////                    sqlCon.Open();
            ////////////                    //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            ////////////                    SqlCommand mycmd25 = new SqlCommand("select stk_krt_ad,sip_temp_menu_miktar from sip_temp_menu_tbl,stk_krt_tbl " +
            ////////////                    "where sip_temp_menu_sip_temp_id=@1 and sip_temp_menu_icerik_id=stk_krt_id and sip_temp_menu_adisyon_no=@3", sqlCon);
            ////////////                    mycmd25.Parameters.Clear();
            ////////////                    ////////mycmd25.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            ////////////                    mycmd25.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            ////////////                    mycmd25.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////                    SqlDataAdapter myadpt25 = new SqlDataAdapter(mycmd25);
            ////////////                    DataSet ds25 = new DataSet();
            ////////////                    myadpt25.Fill(ds25);
            ////////////                    DataRowCollection drc25 = ds25.Tables[0].Rows;
            ////////////                    int sayi25 = drc25.Count;
            ////////////                    if (sayi25 > 0)
            ////////////                    {
            ////////////                        #region urun ozellik kayıt ediliyo
            ////////////                        foreach (DataRow dr25 in drc25)
            ////////////                        {
            ////////////                            string admuad = "";
            ////////////                            admuad = dr25["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////                            admuad = dr25["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////                            admuad = admuad.Replace("ö", "o");
            ////////////                            admuad = admuad.Replace("Ö", "O");
            ////////////                            admuad = admuad.Replace("İ", "I");
            ////////////                            admuad = admuad.Replace("ı", "i");
            ////////////                            admuad = admuad.Replace("Ğ", "G");
            ////////////                            admuad = admuad.Replace("ğ", "g");
            ////////////                            admuad = admuad.Replace("Ş", "S");
            ////////////                            admuad = admuad.Replace("ş", "s");
            ////////////                            admuad = admuad.Replace("Ç", "C");
            ////////////                            admuad = admuad.Replace("ç", "c");
            ////////////                            string miktarmuad = Convert.ToString(Convert.ToDecimal(dr25["sip_temp_menu_miktar"]).ToString("#,##0.##"));
            ////////////                            if (admuad.Length > 25)
            ////////////                                admuad = admuad.Substring(0, 25);
            ////////////                            else
            ////////////                                admuad = admuad;
            ////////////                            e.Graphics.DrawString(admuad + " " + miktarmuad, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            ////////////                            y = y + Convert.ToInt32(dizayn68);
            ////////////                        }
            ////////////                        #endregion
            ////////////                    }
            ////////////                    sqlCon.Close();
            ////////////                    sqlCon.Open();
            ////////////                    //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            ////////////                    SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2" + (!baglanti.AdisyonYazdirmadaSipDetayOzellikAciklamasi ? " and 1=0" : ""), sqlCon);
            ////////////                    mycmd23.Parameters.Clear();
            ////////////                    //////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            ////////////                    //////mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            ////////////                    mycmd23.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////                    SqlDataAdapter myadpt23 = new SqlDataAdapter(mycmd23);
            ////////////                    DataSet ds23 = new DataSet();
            ////////////                    myadpt23.Fill(ds23);
            ////////////                    DataRowCollection drc23 = ds23.Tables[0].Rows;
            ////////////                    int sayi23 = drc23.Count;
            ////////////                    if (sayi23 > 0)
            ////////////                    {
            ////////////                        foreach (DataRow dr23 in drc23)
            ////////////                        {
            ////////////                            string adacik = "";
            ////////////                            adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("ü", "u");
            ////////////                            adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("Ü", "U");
            ////////////                            adacik = adacik.Replace("ö", "o");
            ////////////                            adacik = adacik.Replace("Ö", "O");
            ////////////                            adacik = adacik.Replace("İ", "I");
            ////////////                            adacik = adacik.Replace("ı", "i");
            ////////////                            adacik = adacik.Replace("Ğ", "G");
            ////////////                            adacik = adacik.Replace("ğ", "g");
            ////////////                            adacik = adacik.Replace("Ş", "S");
            ////////////                            adacik = adacik.Replace("ş", "s");
            ////////////                            adacik = adacik.Replace("Ç", "C");
            ////////////                            adacik = adacik.Replace("ç", "c");
            ////////////                            //string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            ////////////                            //string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            ////////////                            if (adacik.Length > 25)
            ////////////                                adacik = ad.Substring(0, 25);
            ////////////                            else
            ////////////                                adacik = adacik;
            ////////////                            e.Graphics.DrawString(adacik, font, siyah, Convert.ToInt32(dizayn62) + 7, y + 2);
            ////////////                        }
            ////////////                    }
            ////////////                    y = y + Convert.ToInt32(dizayn68);

            ////////////                #endregion

            ////////////                }
            ////////////            }
            ////////////        #endregion
            ////////////            #region karısık bas
            ////////////            sqlCon.Close();
            ////////////            sqlCon.Open();
            ////////////            SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
            ////////////            " where sip_temp_adisyon_no=@1  and sip_temp_stk_krt_id='1' group by sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar", sqlCon);
            ////////////            mycmd11.Parameters.Clear();
            ////////////            mycmd11.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////            SqlDataAdapter myadpt11 = new SqlDataAdapter(mycmd11);
            ////////////            DataSet ds11 = new DataSet();
            ////////////            myadpt11.Fill(ds11);
            ////////////            DataRowCollection drc11 = ds11.Tables[0].Rows;
            ////////////            int sayi11 = drc11.Count;
            ////////////            if (sayi11 > 0)
            ////////////            {
            ////////////                if (y <= Convert.ToInt32(dizayn63))
            ////////////                    y = Convert.ToInt32(dizayn63);
            ////////////                foreach (DataRow dr11 in drc11)
            ////////////                {
            ////////////                    #region tüm ürünler bastırılıyo
            ////////////                    string ad11;
            ////////////                    ad11 = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////                    ad11 = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////                    ad11 = ad11.Replace("ö", "o");
            ////////////                    ad11 = ad11.Replace("Ö", "O");
            ////////////                    ad11 = ad11.Replace("İ", "I");
            ////////////                    ad11 = ad11.Replace("ı", "i");
            ////////////                    ad11 = ad11.Replace("Ğ", "G");
            ////////////                    ad11 = ad11.Replace("ğ", "g");
            ////////////                    ad11 = ad11.Replace("Ş", "S");
            ////////////                    ad11 = ad11.Replace("ş", "s");
            ////////////                    ad11 = ad11.Replace("Ç", "C");
            ////////////                    ad11 = ad11.Replace("ç", "c");
            ////////////                    if (ad11.Length > 15)
            ////////////                        ad11 = ad11.Substring(0, 15);
            ////////////                    else
            ////////////                        ad11 = ad11;

            ////////////                    e.Graphics.DrawString(ad11, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            ////////////                    // buradan iti baren adisyonda krışığın alt kısmı basılıyor
            ////////////                    sqlCon.Close();
            ////////////                    sqlCon.Open();
            ////////////                    sqlCom.CommandText = "select * from stk_krt_tbl inner join sip_temp_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_alt_id=@1";
            ////////////                    sqlCom.Parameters.Clear();
            ////////////                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["stk_krt_id"].ToString();
            ////////////                    SqlDataAdapter myadptkar = new SqlDataAdapter(sqlCom);
            ////////////                    DataSet dskar = new DataSet();
            ////////////                    myadptkar.Fill(dskar);
            ////////////                    DataRowCollection drckar = dskar.Tables[0].Rows;
            ////////////                    int sayikar = drckar.Count;
            ////////////                    if (sayikar > 0)
            ////////////                    {

            ////////////                        foreach (DataRow drkar in drckar)
            ////////////                        {
            ////////////                            string adkar;
            ////////////                            adkar = drkar["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////                            adkar = drkar["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////                            adkar = adkar.Replace("ö", "o");
            ////////////                            adkar = adkar.Replace("Ö", "O");
            ////////////                            adkar = adkar.Replace("İ", "I");
            ////////////                            adkar = adkar.Replace("ı", "i");
            ////////////                            adkar = adkar.Replace("Ğ", "G");
            ////////////                            adkar = adkar.Replace("ğ", "g");
            ////////////                            adkar = adkar.Replace("Ş", "S");
            ////////////                            adkar = adkar.Replace("ş", "s");
            ////////////                            adkar = adkar.Replace("Ç", "C");
            ////////////                            adkar = adkar.Replace("ç", "c");
            ////////////                            if (adkar.Length > 25)
            ////////////                                adkar = adkar.Substring(0, 25);
            ////////////                            else
            ////////////                                adkar = adkar;

            ////////////                            e.Graphics.DrawString(adkar, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            ////////////                            e.Graphics.DrawString(string.Format(" {0}    {1,5:#,###.00;-#,###.00}", "", Convert.ToDecimal(drkar["sip_temp_tutar"].ToString()).ToString("#,##0.00")), font, siyah, Convert.ToInt32(dizayn66), y, drawFormat);
            ////////////                            y = y + Convert.ToInt32(dizayn68);
            ////////////                            #region ekstra ozellik ekleye bakılıyor
            ////////////                            sqlCon.Close();
            ////////////                            sqlCon.Open();
            ////////////                            //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            ////////////                            SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2" + (!baglanti.AdisyonYazdirmadaSipDetayOzellikAciklamasi ? " and 1=0" : ""), sqlCon);
            ////////////                            mycmd23.Parameters.Clear();
            ////////////                            //////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            ////////////                            //////mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            ////////////                            mycmd23.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////                            SqlDataAdapter myadpt23 = new SqlDataAdapter(mycmd23);
            ////////////                            DataSet ds23 = new DataSet();
            ////////////                            myadpt23.Fill(ds23);
            ////////////                            DataRowCollection drc23 = ds23.Tables[0].Rows;
            ////////////                            int sayi23 = drc23.Count;
            ////////////                            if (sayi23 > 0)
            ////////////                            {
            ////////////                                foreach (DataRow dr23 in drc23)
            ////////////                                {
            ////////////                                    string adacik = "";
            ////////////                                    adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("ü", "u");
            ////////////                                    adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("Ü", "U");
            ////////////                                    adacik = adacik.Replace("ö", "o");
            ////////////                                    adacik = adacik.Replace("Ö", "O");
            ////////////                                    adacik = adacik.Replace("İ", "I");
            ////////////                                    adacik = adacik.Replace("ı", "i");
            ////////////                                    adacik = adacik.Replace("Ğ", "G");
            ////////////                                    adacik = adacik.Replace("ğ", "g");
            ////////////                                    adacik = adacik.Replace("Ş", "S");
            ////////////                                    adacik = adacik.Replace("ş", "s");
            ////////////                                    adacik = adacik.Replace("Ç", "C");
            ////////////                                    adacik = adacik.Replace("ç", "c");
            ////////////                                    //string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            ////////////                                    //string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            ////////////                                    if (adacik.Length > 25)
            ////////////                                        adacik = ad.Substring(0, 25);
            ////////////                                    else
            ////////////                                        adacik = adacik;
            ////////////                                    e.Graphics.DrawString(adacik, font, siyah, Convert.ToInt32(dizayn62) + 7, y + 2);
            ////////////                                }
            ////////////                            }
            ////////////                            sqlCon.Close();
            ////////////                            sqlCon.Open();
            ////////////                            SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
            ////////////                                "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", sqlCon);
            ////////////                            mycmd7.Parameters.Clear();
            ////////////                            mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            ////////////                            mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////                            mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            ////////////                            SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
            ////////////                            DataSet ds7 = new DataSet();
            ////////////                            myadpt7.Fill(ds7);
            ////////////                            DataRowCollection drc7 = ds7.Tables[0].Rows;
            ////////////                            int sayi7 = drc7.Count;
            ////////////                            if (sayi7 > 0)
            ////////////                            {

            ////////////                                foreach (DataRow dr7 in drc7)
            ////////////                                {
            ////////////                                    string ozelad1;
            ////////////                                    if (dr7["ekstra_ad"].ToString().Length > 20)
            ////////////                                        ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
            ////////////                                    else
            ////////////                                        ozelad1 = dr7["ekstra_ad"].ToString();
            ////////////                                    e.Graphics.DrawString(ozelad1, font, siyah, 20, y + 5);
            ////////////                                    y = y + 5;

            ////////////                                }
            ////////////                            }
            ////////////                            y = y + Convert.ToInt32(dizayn68);

            ////////////                            sqlCon.Close();
            ////////////                            sqlCon.Open();
            ////////////                            SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            ////////////                            mycmd2.Parameters.Clear();
            ////////////                            mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

            ////////////                            SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            ////////////                            DataSet ds2 = new DataSet();
            ////////////                            myadpt2.Fill(ds2);
            ////////////                            DataRowCollection drc2 = ds2.Tables[0].Rows;
            ////////////                            int sayi2 = drc2.Count;
            ////////////                            if (sayi2 > 0)
            ////////////                            {
            ////////////                                #region urun ozellik kayıt ediliyo
            ////////////                                foreach (DataRow dr2 in drc2)
            ////////////                                {
            ////////////                                    string ad = "";
            ////////////                                    ad = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////                                    ad = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////                                    ad = ad.Replace("ö", "o");
            ////////////                                    ad = ad.Replace("Ö", "O");
            ////////////                                    ad = ad.Replace("İ", "I");
            ////////////                                    ad = ad.Replace("ı", "i");
            ////////////                                    ad = ad.Replace("Ğ", "G");
            ////////////                                    ad = ad.Replace("ğ", "g");
            ////////////                                    ad = ad.Replace("Ş", "S");
            ////////////                                    ad = ad.Replace("ş", "s");
            ////////////                                    ad = ad.Replace("Ç", "C");
            ////////////                                    ad = ad.Replace("ç", "c");
            ////////////                                    if (ad.Length > 25)
            ////////////                                        ad = ad.Substring(0, 25);
            ////////////                                    else
            ////////////                                        ad = ad;
            ////////////                                    e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
            ////////////                                    y = y + Convert.ToInt32(dizayn68);


            ////////////                                }
            ////////////                                #endregion
            ////////////                            }

            ////////////                            #endregion
            ////////////                        }
            ////////////                    }




            ////////////                    sqlCon.Close();
            ////////////                    sqlCon.Open();
            ////////////                    SqlCommand mycmd12 = new SqlCommand("select * from sip_temp_alt_tbl inner join stk_krt_tbl on sip_temp_alt_stk_krt_id=stk_krt_id  where sip_temp_alt_ust_id=@1", sqlCon);
            ////////////                    mycmd12.Parameters.Clear();
            ////////////                    mycmd12.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            ////////////                    //string s = dr11["sip_temp_stk_krt_id"].ToString();
            ////////////                    //s = s;
            ////////////                    SqlDataAdapter myadpt12 = new SqlDataAdapter(mycmd12);
            ////////////                    DataSet ds12 = new DataSet();
            ////////////                    myadpt12.Fill(ds12);
            ////////////                    DataRowCollection drc12 = ds12.Tables[0].Rows;
            ////////////                    int sayi12 = drc12.Count;
            ////////////                    if (sayi12 > 0)
            ////////////                    {
            ////////////                        #region urun ozellik kayıt ediliyo
            ////////////                        foreach (DataRow dr12 in drc12)
            ////////////                        {

            ////////////                            ad11 = dr12["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////                            ad11 = dr12["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////                            ad11 = ad11.Replace("ö", "o");
            ////////////                            ad11 = ad11.Replace("Ö", "O");
            ////////////                            ad11 = ad11.Replace("İ", "I");
            ////////////                            ad11 = ad11.Replace("ı", "i");
            ////////////                            ad11 = ad11.Replace("Ğ", "G");
            ////////////                            ad11 = ad11.Replace("ğ", "g");
            ////////////                            ad11 = ad11.Replace("Ş", "S");
            ////////////                            ad11 = ad11.Replace("ş", "s");
            ////////////                            ad11 = ad11.Replace("Ç", "C");
            ////////////                            ad11 = ad11.Replace("ç", "c");
            ////////////                            if (ad11.Length > 25)
            ////////////                                ad11 = ad11.Substring(0, 25);
            ////////////                            else
            ////////////                                ad11 = ad11;
            ////////////                            e.Graphics.DrawString(ad11, font, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
            ////////////                            string karmiktar = dr12["sip_temp_alt_miktar"].ToString();
            ////////////                            karmiktar = Convert.ToString(Convert.ToDecimal(karmiktar).ToString("#,##0.##"));
            ////////////                            string kartutar = dr12["sip_temp_alt_tutar"].ToString();
            ////////////                            kartutar = Convert.ToString(Convert.ToDecimal(kartutar).ToString("#,##0.00#"));
            ////////////                            e.Graphics.DrawString(karmiktar, font, siyah, Convert.ToInt32(dizayn64), y + 5);
            ////////////                            //e.Graphics.DrawString(kartutar, font, siyah, Convert.ToInt32(dizayn66), y + 5);
            ////////////                            #region ekstra ozellik ekleye bakılıyor
            ////////////                            sqlCon.Close();
            ////////////                            sqlCon.Open();
            ////////////                            SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id where ekstra_ekle_stk_krt_id=@1 and ekstr_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", sqlCon);
            ////////////                            mycmd7.Parameters.Clear();
            ////////////                            mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            ////////////                            mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            ////////////                            mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////                            SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
            ////////////                            DataSet ds7 = new DataSet();
            ////////////                            myadpt7.Fill(ds7);
            ////////////                            DataRowCollection drc7 = ds7.Tables[0].Rows;
            ////////////                            int sayi7 = drc7.Count;
            ////////////                            if (sayi7 > 0)
            ////////////                            {

            ////////////                                foreach (DataRow dr7 in drc7)
            ////////////                                {
            ////////////                                    string ozelad1;
            ////////////                                    if (dr7["ekstra_ad"].ToString().Length > 20)
            ////////////                                        ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
            ////////////                                    else
            ////////////                                        ozelad1 = dr7["ekstra_ad"].ToString();
            ////////////                                    e.Graphics.DrawString(ozelad1, font, siyah, 20, y);
            ////////////                                    y = y + 5;

            ////////////                                }
            ////////////                            }
            ////////////                            sqlCon.Close();
            ////////////                            sqlCon.Open();
            ////////////                            //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            ////////////                            SqlCommand mycmd2 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
            ////////////                                "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
            ////////////                                "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
            ////////////                                "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
            ////////////                                "and ekstra_mlzm_ekle_sip_temp_id=@2", sqlCon);
            ////////////                            mycmd2.Parameters.Clear();
            ////////////                            mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            ////////////                            mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            ////////////                            mycmd2.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////                            SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            ////////////                            DataSet ds2 = new DataSet();
            ////////////                            myadpt2.Fill(ds2);
            ////////////                            DataRowCollection drc2 = ds2.Tables[0].Rows;
            ////////////                            int sayi2 = drc2.Count;
            ////////////                            if (sayi2 > 0)
            ////////////                            {
            ////////////                                #region urun ozellik kayıt ediliyo
            ////////////                                foreach (DataRow dr2 in drc2)
            ////////////                                {
            ////////////                                    string ad = "";
            ////////////                                    ad = dr2["malzemeAd"].ToString().Replace("ü", "u");
            ////////////                                    ad = dr2["malzemeAd"].ToString().Replace("Ü", "U");
            ////////////                                    ad = ad.Replace("ö", "o");
            ////////////                                    ad = ad.Replace("Ö", "O");
            ////////////                                    ad = ad.Replace("İ", "I");
            ////////////                                    ad = ad.Replace("ı", "i");
            ////////////                                    ad = ad.Replace("Ğ", "G");
            ////////////                                    ad = ad.Replace("ğ", "g");
            ////////////                                    ad = ad.Replace("Ş", "S");
            ////////////                                    ad = ad.Replace("ş", "s");
            ////////////                                    ad = ad.Replace("Ç", "C");
            ////////////                                    ad = ad.Replace("ç", "c");
            ////////////                                    string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            ////////////                                    string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            ////////////                                    if (ad.Length > 25)
            ////////////                                        ad = ad.Substring(0, 25);
            ////////////                                    else
            ////////////                                        ad = ad;
            ////////////                                    e.Graphics.DrawString(ad + " " + miktar, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            ////////////                                    y = y + Convert.ToInt32(dizayn68);


            ////////////                                }
            ////////////                            }
            ////////////                                #endregion
            ////////////                            sqlCon.Close();
            ////////////                            sqlCon.Open();
            ////////////                            //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            ////////////                            SqlCommand mycmd25 = new SqlCommand("select stk_krt_ad,sip_temp_menu_miktar from sip_temp_menu_tbl,stk_krt_tbl " +
            ////////////                            "where sip_temp_menu_sip_temp_id=@1 and sip_temp_menu_icerik_id=stk_krt_id and sip_temp_menu_adisyon_no=@3", sqlCon);
            ////////////                            mycmd25.Parameters.Clear();
            ////////////                            ////////mycmd25.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            ////////////                            mycmd25.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            ////////////                            mycmd25.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////                            SqlDataAdapter myadpt25 = new SqlDataAdapter(mycmd25);
            ////////////                            DataSet ds25 = new DataSet();
            ////////////                            myadpt25.Fill(ds25);
            ////////////                            DataRowCollection drc25 = ds25.Tables[0].Rows;
            ////////////                            int sayi25 = drc25.Count;
            ////////////                            if (sayi25 > 0)
            ////////////                            {
            ////////////                                #region urun ozellik kayıt ediliyo
            ////////////                                foreach (DataRow dr25 in drc25)
            ////////////                                {
            ////////////                                    string admuad = "";
            ////////////                                    admuad = dr25["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////                                    admuad = dr25["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////                                    admuad = admuad.Replace("ö", "o");
            ////////////                                    admuad = admuad.Replace("Ö", "O");
            ////////////                                    admuad = admuad.Replace("İ", "I");
            ////////////                                    admuad = admuad.Replace("ı", "i");
            ////////////                                    admuad = admuad.Replace("Ğ", "G");
            ////////////                                    admuad = admuad.Replace("ğ", "g");
            ////////////                                    admuad = admuad.Replace("Ş", "S");
            ////////////                                    admuad = admuad.Replace("ş", "s");
            ////////////                                    admuad = admuad.Replace("Ç", "C");
            ////////////                                    admuad = admuad.Replace("ç", "c");
            ////////////                                    string miktarmuad = Convert.ToString(Convert.ToDecimal(dr25["sip_temp_menu_miktar"]).ToString("#,##0.##"));
            ////////////                                    if (admuad.Length > 25)
            ////////////                                        admuad = admuad.Substring(0, 25);
            ////////////                                    else
            ////////////                                        admuad = admuad;
            ////////////                                    e.Graphics.DrawString(admuad + " " + miktarmuad, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            ////////////                                    y = y + Convert.ToInt32(dizayn68);
            ////////////                                }
            ////////////                                #endregion
            ////////////                            }
            ////////////                            sqlCon.Close();
            ////////////                            sqlCon.Open();
            ////////////                            //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            ////////////                            SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from"+ 
            ////////////                            "sip_detay_tbl where sip_detay_adisyon_no=@2", sqlCon);
            ////////////                            mycmd23.Parameters.Clear();
            ////////////                            //////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            ////////////                            //////mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            ////////////                            mycmd23.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////                            SqlDataAdapter myadpt23 = new SqlDataAdapter(mycmd23);
            ////////////                            DataSet ds23 = new DataSet();
            ////////////                            myadpt2.Fill(ds23);
            ////////////                            DataRowCollection drc23 = ds23.Tables[0].Rows;
            ////////////                            int sayi23 = drc23.Count;
            ////////////                            if (sayi23 > 0)
            ////////////                            {
            ////////////                                #region urun açıklama
            ////////////                                foreach (DataRow dr23 in drc23)
            ////////////                                {
            ////////////                                    string adacik = "";
            ////////////                                    adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("ü", "u");
            ////////////                                    adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("Ü", "U");
            ////////////                                    adacik = adacik.Replace("ö", "o");
            ////////////                                    adacik = adacik.Replace("Ö", "O");
            ////////////                                    adacik = adacik.Replace("İ", "I");
            ////////////                                    adacik = adacik.Replace("ı", "i");
            ////////////                                    adacik = adacik.Replace("Ğ", "G");
            ////////////                                    adacik = adacik.Replace("ğ", "g");
            ////////////                                    adacik = adacik.Replace("Ş", "S");
            ////////////                                    adacik = adacik.Replace("ş", "s");
            ////////////                                    adacik = adacik.Replace("Ç", "C");
            ////////////                                    adacik = adacik.Replace("ç", "c");
            ////////////                                    //string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            ////////////                                    //string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            ////////////                                    if (adacik.Length > 25)
            ////////////                                        adacik = ad.Substring(0, 25);
            ////////////                                    else
            ////////////                                        adacik = adacik;
            ////////////                                    e.Graphics.DrawString(adacik, font, siyah, Convert.ToInt32(dizayn62) + 7, y+2);
            ////////////                                #endregion
            ////////////                                    y = y + Convert.ToInt32(dizayn68);


            ////////////                                }
            ////////////                            }
            ////////////                            y = y + Convert.ToInt32(dizayn68);

            ////////////                            sqlCon.Close();
            ////////////                            sqlCon.Open();
            ////////////                            SqlCommand mycmd22 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            ////////////                            mycmd22.Parameters.Clear();
            ////////////                            mycmd22.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

            ////////////                            SqlDataAdapter myadpt22 = new SqlDataAdapter(mycmd22);
            ////////////                            DataSet ds22 = new DataSet();
            ////////////                            myadpt2.Fill(ds22);
            ////////////                            DataRowCollection drc22 = ds22.Tables[0].Rows;
            ////////////                            int sayi22 = drc22.Count;
            ////////////                            if (sayi22 > 0)
            ////////////                            {
            ////////////                                #region urun ozellik kayıt ediliyo
            ////////////                                foreach (DataRow dr22 in drc22)
            ////////////                                {
            ////////////                                    string ad = "";
            ////////////                                    ad = dr22["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////                                    ad = dr22["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////                                    ad = ad.Replace("ö", "o");
            ////////////                                    ad = ad.Replace("Ö", "O");
            ////////////                                    ad = ad.Replace("İ", "I");
            ////////////                                    ad = ad.Replace("ı", "i");
            ////////////                                    ad = ad.Replace("Ğ", "G");
            ////////////                                    ad = ad.Replace("ğ", "g");
            ////////////                                    ad = ad.Replace("Ş", "S");
            ////////////                                    ad = ad.Replace("ş", "s");
            ////////////                                    ad = ad.Replace("Ç", "C");
            ////////////                                    ad = ad.Replace("ç", "c");
            ////////////                                    if (ad.Length > 25)
            ////////////                                        ad = ad.Substring(0, 25);
            ////////////                                    else
            ////////////                                        ad = ad;
            ////////////                                    e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            ////////////                                    y = y + Convert.ToInt32(dizayn68);


            ////////////                                }
            ////////////                                #endregion
            ////////////                            }

            ////////////                            #endregion
            ////////////                            #region ozellik ekleye bakılıyor
            ////////////                            sqlCon.Close();
            ////////////                            sqlCon.Open();
            ////////////                            SqlCommand mycmd13 = new SqlCommand("select * from tbl_ozellik_ekle inner join stk_krt_tbl on stk_krt_id=tbl_ozellik_ekle_urun_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            ////////////                            mycmd13.Parameters.Clear();
            ////////////                            mycmd13.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            ////////////                            SqlDataAdapter myadpt13 = new SqlDataAdapter(mycmd13);
            ////////////                            DataSet ds13 = new DataSet();
            ////////////                            myadpt13.Fill(ds13);
            ////////////                            DataRowCollection drc13 = ds13.Tables[0].Rows;
            ////////////                            int sayi13 = drc13.Count;
            ////////////                            if (sayi13 > 0)
            ////////////                            {

            ////////////                                foreach (DataRow dr13 in drc13)
            ////////////                                {
            ////////////                                    string ozelad;
            ////////////                                    if (dr13["stk_krt_ad"].ToString().Length > 20)
            ////////////                                        ozelad = dr13["stk_krt_ad"].ToString().Substring(0, 20);
            ////////////                                    else
            ////////////                                        ozelad = dr13["stk_krt_ad"].ToString();
            ////////////                                    e.Graphics.DrawString(ozelad, font, siyah, 10, y);
            ////////////                                    e.Graphics.DrawString("1", font, siyah, 50, y);
            ////////////                                    e.Graphics.DrawString(dr13["tbl_ozellik_ekle_durum"].ToString(), font, siyah, 55, y);
            ////////////                                    y = y + 5;

            ////////////                                }
            ////////////                            }

            ////////////                            #endregion
            ////////////                            y = y + Convert.ToInt32(dizayn68);

            ////////////                        }
            ////////////                        #endregion
            ////////////                    }

            ////////////                    #endregion

            ////////////                }
            ////////////            }
            ////////////            #endregion
            ////////////            e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            ////////////            y = y;
            ////////////            //sqlCon.Close();
            ////////////            //sqlCon.Open();
            ////////////            //SqlCommand mycmd29 = new SqlCommand("select kullanici_ad from sip_detay_tbl inner join kullanici on sip_detay_kurye_id=kullanici_id  " +
            ////////////            //"where kullanici_tur='3' and sip_detay_adisyon_no=@1", sqlCon);
            ////////////            //mycmd29.Parameters.Clear();
            ////////////            //mycmd29.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////            //SqlDataAdapter myadpt29 = new SqlDataAdapter(mycmd29);
            ////////////            //DataSet ds29 = new DataSet();
            ////////////            //myadpt29.Fill(ds29);
            ////////////            //SqlDataReader drr = mycmd29.ExecuteReader();
            ////////////            //if (drr.Read())
            ////////////            //{
            ////////////            //    string kurye = drr["kullanici_ad"].ToString();
            ////////////            //    e.Graphics.DrawString("Kurye Adı: " + kurye, font, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
            ////////////            //    y = y + 5;
            ////////////            //}
            ////////////            e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            ////////////            y = y;
            ////////////            sqlCon.Close();
            ////////////            sqlCon.Open();
            ////////////            SqlCommand mycmd29 = new SqlCommand("SELECT sip_detay_el_adisyon_no from sip_detay_tbl where sip_detay_adisyon_no=@1", sqlCon);
            ////////////            mycmd29.Parameters.Clear();
            ////////////            mycmd29.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////            SqlDataAdapter myadpt29 = new SqlDataAdapter(mycmd29);
            ////////////            DataSet ds29 = new DataSet();
            ////////////            myadpt29.Fill(ds29);
            ////////////            SqlDataReader ssdrd = mycmd29.ExecuteReader();
            ////////////            if (ssdrd.Read())
            ////////////            {
            ////////////                string eladisyon = ssdrd["sip_detay_el_adisyon_no"].ToString();
            ////////////                e.Graphics.DrawString("El Adisyon no: " + eladisyon, font, siyah, 2, y + 3);
            ////////////            }
            ////////////            e.Graphics.DrawString(Dil.MetinCevir("SIRA_NUMARASI:") + sayac_no, font, siyah, Convert.ToInt32(dizayn43), y + 9, drawFormat);
                        
            ////////////        #endregion

            ////////////            sqlCon.Close();
            ////////////            sqlCon.Open();
            ////////////            SqlCommand mycmd27 = new SqlCommand("update sip_detay_tbl set sip_detay_alt_adisyon='1' " +
            ////////////            "where sip_detay_adisyon_no=@1", sqlCon);
            ////////////            mycmd27.Parameters.Clear();
            ////////////            mycmd27.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////            SqlDataAdapter myadpt27 = new SqlDataAdapter(mycmd27);
            ////////////        }
            ////////////    }
            ////////////}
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
                   "tbl_adisyon_dizayn_tip_id='6' and tbl_adisyon_dizayn_durum='1'";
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
                    e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), font, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn23) -3);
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
                        e.Graphics.DrawString(dizayn31, font, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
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
                        "sum(sip_temp_miktar)as toplam,sip_temp_porsiyon_miktar as adet,"+
                        "sum(sip_temp_tutar)as tutartoplam,sip_temp_porsiyon from sip_temp_tbl " +
                        "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id "+
                        " left join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id "+
                        " left join kategori on tbl_kategori_urun_kat_id=Kategori_id "+
                        " where stk_krt_yazdirilsin='1' and sip_temp_adisyon_no=@1 " +
                        "and (Kategori_Printer='" + atananyazici + "' or stk_krt_yazici='" + atananyazici + "') " +
                        "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' and sip_temp_durum='0' group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
                        "sip_temp_alt_id,sip_temp_miktar,sip_temp_porsiyon,sip_temp_porsiyon_miktar order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar", sqlCon);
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
                                {
                                    string adet = dr["adet"].ToString();
                                    adet = Convert.ToString(Convert.ToDecimal(adet).ToString("#,##0.##"));
                                    string toplam = dr["tutartoplam"].ToString();
                                    toplam = Convert.ToString(Convert.ToDecimal(toplam).ToString("#,##0.00#"));
                                    //string miktar = tip;
                                    string miktar = dr["sip_temp_miktar"].ToString();
                                    miktar = Convert.ToString(Convert.ToDecimal(miktar).ToString("#,##0.##"));
                                    e.Graphics.DrawString(miktar + "      " +adet + pors , font2, siyah, Convert.ToInt32(dizayn64), y);
                                    //e.Graphics.DrawString(toplam, font2, siyah, Convert.ToInt32(dizayn66), y);
                                }
                                #region ekstra ozellik ekleye bakılıyor
                                sqlCon.Close();
                                sqlCon.Open();
                                SqlCommand mycmd7 = new SqlCommand(baglanti.SqlEkstraEkleAdisyonFrom() +
                                    "where e.ekstra_ekle_stk_krt_id=@1 and e.ekstra_ekle_adisyon_no=@2 and e.ekstra_ekle_sip_temp_id=@3", sqlCon);
                                mycmd7.Parameters.Clear();
                                mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                                mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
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
                                SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2" + (!baglanti.AdisyonYazdirmadaSipDetayOzellikAciklamasi ? " and 1=0" : ""), sqlCon);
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
                        ////////////SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
                        ////////////" where sip_temp_adisyon_no=@1 and sip_temp_durum='0' and sip_temp_stk_krt_id='1' group by sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar", sqlCon);
                        ////////////mycmd11.Parameters.Clear();
                        SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
                       " left join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id " +
                       " left join kategori on tbl_kategori_urun_kat_id=Kategori_id " +
                       " where sip_temp_adisyon_no=@1 and sip_temp_durum='0' and sip_temp_stk_krt_id='1' " +
                       "and (Kategori_Printer='" + atananyazici + "' or stk_krt_yazici='" + atananyazici + "') " +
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
                                        e.Graphics.DrawString(string.Format(" {0}    {1,5:#,##0.##;-#,##0.##}", "", Convert.ToDecimal(drkar["sip_temp_tutar"].ToString()).ToString("#,##0.00")), font2, siyah, Convert.ToInt32(dizayn66), y, drawFormat);
                                        y = y + Convert.ToInt32(dizayn68);
                                        #region ekstra ozellik ekleye bakılıyor
                                        sqlCon.Close();
                                        sqlCon.Open();
                                        //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2" + (!baglanti.AdisyonYazdirmadaSipDetayOzellikAciklamasi ? " and 1=0" : ""), sqlCon);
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
                                        SqlCommand mycmd7 = new SqlCommand(baglanti.SqlEkstraEkleAdisyonFrom() +
                                            "where e.ekstra_ekle_stk_krt_id=@1 and e.ekstra_ekle_adisyon_no=@2 and e.ekstra_ekle_sip_temp_id=@3", sqlCon);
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
                                        e.Graphics.DrawString(karmiktar + "X1", font2, siyah, Convert.ToInt32(dizayn64), y + 5);
                                        //e.Graphics.DrawString(kartutar, font2, siyah, Convert.ToInt32(dizayn66), y + 5);
                                        #region ekstra ozellik ekleye bakılıyor
                                        sqlCon.Close();
                                        sqlCon.Open();
                                        SqlCommand mycmd7 = new SqlCommand(baglanti.SqlEkstraEkleAdisyonFrom() + "where e.ekstra_ekle_stk_krt_id=@1 and e.ekstra_ekle_adisyon_no=@2 and e.ekstra_ekle_sip_temp_id=@3", sqlCon);
                                        mycmd7.Parameters.Clear();
                                        mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                                        mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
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
                                        sqlCon.Close();
                                        sqlCon.Open();
                                        //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        SqlCommand mycmd25 = new SqlCommand("select stk_krt_ad,sip_temp_menu_miktar from sip_temp_menu_tbl,stk_krt_tbl " +
                                        "where sip_temp_menu_sip_temp_id=@1 and sip_temp_menu_icerik_id=stk_krt_id and sip_temp_menu_adisyon_no=@3", sqlCon);
                                        mycmd25.Parameters.Clear();
                                        ////////mycmd25.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                                        mycmd25.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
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
                                        SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2" + (!baglanti.AdisyonYazdirmadaSipDetayOzellikAciklamasi ? " and 1=0" : ""), sqlCon);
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
                                                if (adacik.Length > 25)
                                                    adacik = adacik.Substring(0, 25);
                                                else
                                                    adacik = adacik;
                                                e.Graphics.DrawString(adacik, font2, siyah, Convert.ToInt32(dizayn62) + 7, y + 2);
                                                y = y + Convert.ToInt32(dizayn68);
                                            }
                                        }
                                        y = y + Convert.ToInt32(dizayn68);

                                        sqlCon.Close();
                                        sqlCon.Open();
                                        SqlCommand mycmd22 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        mycmd22.Parameters.Clear();
                                        mycmd22.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

                                        SqlDataAdapter myadpt22 = new SqlDataAdapter(mycmd22);
                                        DataSet ds22 = new DataSet();
                                        myadpt22.Fill(ds22);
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
                        y = y;
                        //sqlCon.Close();
                        //sqlCon.Open();
                        //SqlCommand mycmd29 = new SqlCommand("select kullanici_ad from sip_detay_tbl inner join kullanici on sip_detay_kurye_id=kullanici_id  " +
                        //"where kullanici_tur='3' and sip_detay_adisyon_no=@1", sqlCon);
                        //mycmd29.Parameters.Clear();
                        //mycmd29.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        //SqlDataAdapter myadpt29 = new SqlDataAdapter(mycmd29);
                        //DataSet ds29 = new DataSet();
                        //myadpt29.Fill(ds29);
                        //SqlDataReader drr = mycmd29.ExecuteReader();
                        //if (drr.Read())
                        //{
                        //    string kurye = drr["kullanici_ad"].ToString();
                        //    e.Graphics.DrawString("Kurye Adı: " + kurye, font2, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
                        //    y = y + 5;
                        //}
                        e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                        y = y;
                        //sqlCon.Close();
                        //sqlCon.Open();
                        //SqlCommand mycmd29 = new SqlCommand("SELECT sip_detay_el_adisyon_no from sip_detay_tbl where sip_detay_adisyon_no=@1", sqlCon);
                        //mycmd29.Parameters.Clear();
                        //mycmd29.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        //SqlDataAdapter myadpt29 = new SqlDataAdapter(mycmd29);
                        //DataSet ds29 = new DataSet();
                        //myadpt29.Fill(ds29);
                        //SqlDataReader ssdrd = mycmd29.ExecuteReader();
                        //if (ssdrd.Read())
                        //{
                        //    string adino = "";
                        //    adino = frmAnaForm.adisyonNo.ToString();
                        //    string eladisyon = ssdrd["sip_detay_el_adisyon_no"].ToString();
                        //    string eladis = Dil.MetinCevir("El Adisyon no: ");
                        //    e.Graphics.DrawString(eladis +adino+"-"+ eladisyon, font2, siyah, 2, y + 3);
                        //}
                        e.Graphics.DrawString(Dil.MetinCevir("SIRA_NUMARASI:  ") + frmAnaForm.adisyonNo, font2, siyah, Convert.ToInt32(dizayn43), y + 9, drawFormat);//sayac_no, font2, siyah, Convert.ToInt32(dizayn43), y + 9, drawFormat);

                        #endregion

                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmd27 = new SqlCommand("update sip_detay_tbl set sip_detay_alt_adisyon='1' , sip_detay_hazir='0' " +
                        "where sip_detay_adisyon_no=@1", sqlCon);
                        mycmd27.Parameters.Clear();
                        mycmd27.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataAdapter myadpt27 = new SqlDataAdapter(mycmd27);
                    }
                }
            }
        }

        private void listUrun_DoubleClick(object sender, EventArgs e)
        {
            if (listUrun.SelectedItems.Count > 0)
            {
                if (listUrun.SelectedItems[0].SubItems[9].Text == "1")
                {
                    frmMenuDegisim.stk_krt_id = listUrun.SelectedItems[0].SubItems[7].Text;
                    frmMenuDegisim.sip_temp_id = listUrun.SelectedItems[0].SubItems[0].Text;
                    frmMenuDegisim.kategori_id = listUrun.SelectedItems[0].SubItems[8].Text;
                    frmMenuDegisim.kullaniciId = frmAnaForm.kullaniciId;
                    frmMenuDegisim frm = new frmMenuDegisim();
                    frm.lblUrunAd.Text = listUrun.SelectedItems[0].SubItems[1].Text;
                    frm.ShowDialog();
                }
             
            }
            txtBarkod.Focus();
        }
        
        private void pDocIade_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            if (urunkontrol=="1")
            {
                
            }
            else
            {

            }
            Brush siyah;
            Font font = new Font("Arial", 9);
            Font fontBold = new Font("Arial", 9, FontStyle.Bold);
            siyah = Brushes.Black;
            //Pen p = new Pen(Color.Black, 0.5f);
            DataTable dizaynTbl = baglanti.TabloyaCek("select tbl_adisyon_dizayn_1,tbl_adisyon_dizayn_2," +
                "tbl_adisyon_dizayn_3,tbl_adisyon_dizayn_4,tbl_adisyon_dizayn_5,tbl_adisyon_dizayn_6," +
                "tbl_adisyon_dizayn_7,tbl_adisyon_dizayn_8,tbl_adisyon_dizayn_9,tbl_adisyon_dizayn_10," +
                "tbl_adisyon_dizayn_11,tbl_adisyon_dizayn_12,tbl_adisyon_dizayn_13,tbl_adisyon_dizayn_14," +
                "tbl_adisyon_dizayn_15,tbl_adisyon_dizayn_16,tbl_adisyon_dizayn_17,tbl_adisyon_dizayn_18," +
                "tbl_adisyon_dizayn_19,tbl_adisyon_dizayn_20,tbl_adisyon_dizayn_21,tbl_adisyon_dizayn_22," +
                "tbl_adisyon_dizayn_23,tbl_adisyon_dizayn_24,tbl_adisyon_dizayn_25,tbl_adisyon_dizayn_26," +
                "tbl_adisyon_dizayn_27,tbl_adisyon_dizayn_28,tbl_adisyon_dizayn_29,tbl_adisyon_dizayn_30," +
                "tbl_adisyon_dizayn_62,tbl_adisyon_dizayn_63,tbl_adisyon_dizayn_64,tbl_adisyon_dizayn_65," +
                "tbl_adisyon_dizayn_68 from tbl_adisyon_dizayn where tbl_adisyon_dizayn_tip_id='9' " +
                "and tbl_adisyon_varsayilan='1'");
            if (dizaynTbl.Rows.Count == 0)
            {
                MessageBox.Show(Dil.MetinCevir("HIZLI_SATIS_IADE_FORMU_ICIN_TASARIM_YAPILMAMIS"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            int satirAdXX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_62"]);
            int satirAdYY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_63"]);
            int satirMiktarXX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_64"]);
            int satirMiktarYY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_65"]);
            int satirBosluk = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_68"]);
            //secilenUstKayitId = secilenUstKayitId;
            if (urunkontrol == "1")
            {
                #region ÜST LİSTEDEKİ ÜRÜNÜ YAZDIR
                int index = 0;
                onbasimkontrol = "1";
                //for (int s = 0; s < listUrun.SelectedItems.Count; s++)
                //{
                int s = Convert.ToInt32(suankisatir);
                    string urununprinteri="";
                    sqlCon.Close();
                    sqlCon.Open();
                    ////sqlCmd.CommandText = "SELECT Kategori_Printer FROM sip_iade_tbl inner join stk_krt_tbl " +
                    ////    " on stk_krt_id=sip_iade_stk_krt_id inner join tbl_kategori_urun on stk_krt_id=tbl_kategori_urun_urun_id " +
                    ////    " inner join kategori on Kategori_id=tbl_kategori_urun_kat_id where "+
                    ////    " sip_iade_stk_krt_id='" + listMasaUrun.Items[s].SubItems[6].Text + "'";
                    sqlCmd.CommandText = "SELECT Kategori_Printer FROM kategori inner join tbl_kategori_urun"+
                        " on tbl_kategori_urun_kat_id=Kategori_id  where tbl_kategori_urun_urun_id='" + listUrun.Items[s].SubItems[7].Text + "'";
                    SqlDataReader drprtr = sqlCmd.ExecuteReader();
               
                    if (drprtr.Read())
                    {
                        urununprinteri=drprtr["Kategori_Printer"].ToString();
                    }
                    if (urununprinteri=="")
                    {
                        SqlCommand sqlcomm = new SqlCommand();
                        SqlConnection sqlconn = new SqlConnection();
                        sqlconn.ConnectionString = baglanti.adres2();
                        sqlcomm.Connection = sqlconn;
                        sqlconn.Open();
                        sqlcomm.CommandText = "select stk_krt_yazici from stk_krt_tbl where stk_krt_id='" + listUrun.Items[s].SubItems[7].Text + "'";
                        SqlDataReader drpr = sqlcomm.ExecuteReader();
                        if (drpr.Read())
                        {
                            urununprinteri = drpr["stk_krt_yazici"].ToString();
                        }
                        sqlconn.Close();
                    }
                    if (atananyazici == urununprinteri)
                    {
                        if (onbasimkontrol == "1")
                        {

                            int XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_2"]);
                            int YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_3"]);
                            e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_1"].ToString(), fontBold, siyah, XX, YY);

                            ////XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_7"]);
                            ////YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_8"]);
                            ////e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_6"].ToString() + masaAd, font, siyah, XX, YY);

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
                            e.Graphics.DrawString(listUrun.Items[s].SubItems[1].Text, font, siyah, satirAdXX, satirAdYY);
                            //e.Graphics.DrawString(listUrun.Items[s].SubItems[2].Text, font, siyah, satirMiktarXX, satirMiktarYY);
                            if (IadeninMiktar != "")
                            {
                                e.Graphics.DrawString(IadeninMiktar, font, siyah, satirMiktarXX, satirMiktarYY);
                            }
                            else
                            {


                                e.Graphics.DrawString(listUrun.Items[s].SubItems[2].Text, font, siyah, satirMiktarXX, satirMiktarYY);
                            }
                            index++;
                            if (listUrun.Items[s].SubItems[7].Text == "1")
                            {
                                DataTable altTbl = baglanti.TabloyaCek("select sip_temp_alt_miktar,sip_temp_alt_stk_krt_ad from sip_temp_alt_tbl " +
                                    "where sip_temp_alt_ust_id='" + listUrun.Items[s].SubItems[0].Text + "'");
                                for (int y = 0; y < altTbl.Rows.Count; y++)
                                {
                                    satirAdYY = satirAdYY + satirBosluk;
                                    satirMiktarYY = satirMiktarYY + satirBosluk;
                                    e.Graphics.DrawString("  " + altTbl.Rows[y]["sip_temp_alt_stk_krt_ad"].ToString(), font, siyah, satirAdXX, satirAdYY);
                                    e.Graphics.DrawString(Convert.ToDouble(altTbl.Rows[y]["sip_temp_alt_miktar"]).ToString("#,##0.##"), font, siyah, satirMiktarXX, satirMiktarYY);
                                }
                            }
                        }
                        #endregion
                
                 }
            //}
            else if (altSecildi == true)
            {
                #region ALT LİSTEDEKİ ÜRÜNÜ YAZDIR
                int index = 0;
                for (int s = 0; s < listTabak.SelectedItems.Count; s++)
                {
                    //if (listTabak.Items[s].BackColor == System.Drawing.Color.Red)
                    //{
                    if (index > 0)
                    {
                        satirAdYY = satirAdYY + satirBosluk;
                        satirMiktarYY = satirMiktarYY + satirBosluk;
                    }
                    string ad = listTabak.SelectedItems[s].SubItems[1].Text;
                    if (ad.Length > 10)
                    {
                        ad = ad.Substring(0, 10);
                    }
                    e.Graphics.DrawString(ad + Dil.MetinCevir("(KARISIK)"), font, siyah, satirAdXX, satirAdYY);
                    e.Graphics.DrawString(listTabak.SelectedItems[s].SubItems[2].Text, font, siyah, satirMiktarXX, satirMiktarYY);
                    index++;
                    //}
                }
                #endregion
            }
            atananyazici = "";
            suankiprinter = "";
            onbasimkontrol = "1";
        }

        private void ZorunluEkMalzemeVarMi(string stk_krt_id, string sip_temp_id)
        {
            //SEÇİLEN ÜRÜN İÇİN+ZORUNLU OLAN+BU İŞLEMDE GEÇERLİ OLAN+SÜREKLİ OLAN 
            //VEYA TARİH ARALIĞINA DAHİL OLAN EKSTRA MALZEMELER NELER??? (KAMPANYA OLAN VEYA OLMAYANLARIN TÜMÜ)
            DataTable tablo = baglanti.TabloyaCek("select ekstra_urun_mlzm_id,ekstra_urun_mlzm_mlzm_id," +
                "ekstra_urun_mlzm_miktar,ekstra_urun_mlzm_birim_ad,ekstra_urun_mlzm_ek_fiyat," +
                "ekstra_urun_mlzm_kampanya AS kampanya " +
                "from ekstra_urun_mlzm_tbl where ekstra_urun_mlzm_stk_krt_id='" + stk_krt_id + "' " +
                "and substring(ekstra_urun_mlzm_islem_tip,2,1)='1' " +
                "and ekstra_urun_mlzm_zorunlu='1' and (ekstra_urun_mlzm_sure_tip='0' " +
                "or '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "' between ekstra_urun_mlzm_tarih1 " +
                "and ekstra_urun_mlzm_tarih2)");
            for (int s = 0; s < tablo.Rows.Count; s++)
            {
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "insert into ekstra_mlzm_ekle_tbl (ekstra_mlzm_ekle_stk_krt_id," +
                    "ekstra_mlzm_ekle_mlzm_id,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
                    "ekstra_mlzm_ekle_ek_fiyat,ekstra_mlzm_ekle_sip_temp_id,ekstra_mlzm_ekle_adsyon_no," +
                    "ekstra_mlzm_ekle_ek_kllnc_tnm_id,ekstra_mlzm_ekle_ek_kayit_zaman,ekstra_mlzm_ekle_kampanya," +
                    "ekstra_mlzm_ekle_zorunlu) " +
                    "values ('" + stk_krt_id + "'," +
                    "'" + tablo.Rows[s]["ekstra_urun_mlzm_mlzm_id"].ToString() + "'," +
                    "'" + tablo.Rows[s]["ekstra_urun_mlzm_miktar"].ToString() + "'," +
                    "'" + tablo.Rows[s]["ekstra_urun_mlzm_birim_ad"].ToString() + "'," +
                    "'" + tablo.Rows[s]["ekstra_urun_mlzm_ek_fiyat"].ToString() + "'," +
                    "'" + sip_temp_id + "','" + frmAnaForm.adisyonNo + "'," +
                    "'" + frmAnaForm.kullaniciId + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," +
                    "'" + tablo.Rows[s]["kampanya"].ToString() + "','1')";
                sqlCmd.ExecuteNonQuery();
                sqlCon.Close();
                ekfiyat = Convert.ToDouble(tablo.Rows[s]["ekstra_urun_mlzm_ek_fiyat"]);
                string sonId = baglanti.son_id("ekstra_mlzm_ekle_tbl", "ekstra_mlzm_ekle_id");
                baglanti.SipTempKmpTblInsert(sip_temp_id, frmAnaForm.adisyonNo, stk_krt_id, "3", tablo.Rows[s]["ekstra_urun_mlzm_mlzm_id"].ToString(), tablo.Rows[s]["ekstra_urun_mlzm_miktar"].ToString(), tablo.Rows[s]["ekstra_urun_mlzm_ek_fiyat"].ToString(), frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), sonId);
            }
            if (tablo.Rows.Count > 0)
            {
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

        private void pnListe_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnHesapKapat_Click(object sender, EventArgs e)
        {
           
            if (Convert.ToDouble(lblTutar.Text) >= 0)
            {
                if (frmAnaForm.adisyonKes == true)
                {
                    AdisyonKapatilmisMi();
                    if (AdisyonAcik == "HAYIR")
                    {
                        MessageBox.Show(Dil.MetinCevir("ADISYON_BASILMAMIS_LUTFEN_ADISYON_BASINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }
                }
                frmHesapKapat.islemTip = "1";
                frmHesapKapat frm = new frmHesapKapat();
                frm.ShowDialog();
                if (frmHesapKapat.hesapKapatildi == true)
                {
                    //frmAnaForm.adisyonNo = lblAdisyonNo.Text;
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "select tbl_sayac_no from tbl_sayac";
                    SqlDataReader SqlRdr = sqlCom.ExecuteReader();
                    if (SqlRdr.Read())
                    {
                        sayac_no = Convert.ToInt32(SqlRdr["tbl_sayac_no"].ToString()) + 1;
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "update tbl_sayac set tbl_sayac_no='" + sayac_no + "' ";
                        sqlCom.ExecuteNonQuery();
                    }
                    else
                    {
                        sayac_no = 1;
                    }
                    label27.Text = sayac_no.ToString();
                    YeniSatis();
                    frmHesapKapat.hesapKapatildi = false;
                }
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("TUTAR_0_OLAMAZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmFiyatGor.tip = "2";
            frmFiyatGor frm = new frmFiyatGor();
            frm.ShowDialog();
        }

        private void frmHizliSatis_SizeChanged(object sender, EventArgs e)
        {
            frmAnaForm frm= new frmAnaForm();
            frmHizliSatis frm2=new frmHizliSatis();
            if (frm.WindowState == FormWindowState.Normal && frm2.WindowState==FormWindowState.Normal)
            {
                //a = FormWindowState.Minimized;
                frm.WindowState = FormWindowState.Minimized;
                //frm2.WindowState = FormWindowState.Minimized;
            }
        }

      
        private void frmHizliSatis_Resize(object sender, EventArgs e)
        {
          //  return;
            //FormWindowState ws = ((this.WindowState == FormWindowState.Maximized || this.WindowState == FormWindowState.Normal) ? FormWindowState.Minimized : FormWindowState.Normal);
            //FormCollection fc = Application.OpenForms;
            //for (int i = 0; i < fc.Count; i++)
            //{
            //    string ad = fc[i].Text;
            //    if (ad == "HIZLI SATIŞ")
            //    {
            //        fc[i].WindowState = ws;//FormWindowState.Minimized;//((fc[i].WindowState == FormWindowState.Maximized || fc[i].WindowState == FormWindowState.Normal) ? FormWindowState.Minimized : FormWindowState.Normal);
            //    }
            //}
            
                
            
         }

        private void button2_Click(object sender, EventArgs e)
        {
            //FormCollection fc = Application.OpenForms;
            //for (int i = 0; i < fc.Count; i++)
            //{
            //    string ad = fc[i].Text;
            //    if (ad != "HIZLI SATIŞ")
            //    {
            //        fc[i].WindowState = FormWindowState.Minimized;//FormWindowState.Minimized;//((fc[i].WindowState == FormWindowState.Maximized || fc[i].WindowState == FormWindowState.Normal) ? FormWindowState.Minimized : FormWindowState.Normal);
            //    }
            //    else { this.Opacity = 0; }
            //}
            this.WindowState = FormWindowState.Minimized;
        }

        private void frmHizliSatis_LocationChanged(object sender, EventArgs e)
        {
              //          this.CenterToScreen(); //this.StartPosition;
        }

        private void frmHizliSatis_Move(object sender, EventArgs e)
        {
            this.Opacity = 0;
            this.CenterToScreen();
            this.Opacity = 1;
        }

        private void frmHizliSatis_Activated(object sender, EventArgs e)
        {
            
            //this.Refresh();
            sqlCon.Close();
            sqlCon.ConnectionString = baglanti.adres2();
            if (servisbedeli=="0")
            {
                SatisUrunDoldur();
                AdisyonVeIndirimTutarGetir(); 
            }
            
        }

        private void btnMusteri_Click(object sender, EventArgs e)
        {
           // frmMusteriSec frm = new frmMusteriSec();
        //    frm.btnAktar.Visible = false;
         //   frm.Show();

            
                //if (acilisKontrol == false)
                //{
                   frmAnaForm.kullaniciIslem = "22";//indirim
                    frmKullaniciGiris frm = new frmKullaniciGiris();
                    frm.ShowDialog();
             //   }
                //else
                //{
                //    frmraporgorcs frm = new frmraporgorcs();
                //    frm.Show();
                //}

          


            
        }

        private void frmHizliSatis_Deactivate(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmCard frm = new frmCard();
            frm.ShowDialog();
        }

        private void printDocument2_PrintPage(object sender, PrintPageEventArgs e)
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
                    "sum(sip_temp_miktar)as toplam,sip_temp_porsiyon_miktar as adet,sum(sip_temp_tutar)as tutartoplam,sip_temp_porsiyon,menu_tnm_icerik_id from sip_temp_tbl " +
                    " inner join menu_tnm_tbl ON menu_tnm_urun_id = sip_temp_stk_krt_id " +
                    " INNER JOIN stk_krt_tbl ON menu_tnm_icerik_id = stk_krt_id" +
                    " left join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id " +
                    " left join kategori on tbl_kategori_urun_kat_id=Kategori_id " +
                    "where stk_krt_yazdirilsin='1' and sip_temp_adisyon_no=@1 " +
                    "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' and sip_temp_durum='0' " +
                    "and (Kategori_Printer='" + atananyazici + "' or stk_krt_yazici='" + atananyazici + "') " +
                    "group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
                    "sip_temp_alt_id,sip_temp_miktar,sip_temp_porsiyon,sip_temp_porsiyon_miktar,menu_tnm_icerik_id order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar";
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
                                                " where menu_tnm_icerik_id=@1 ";



                        mycmdisim.Parameters.Clear();
                        mycmdisim.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["menu_tnm_icerik_id"].ToString();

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

                            sqlCon.Close();
                            sqlCon.Open();
                            //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                            SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2" + (!baglanti.AdisyonYazdirmadaSipDetayOzellikAciklamasi ? " and 1=0" : ""), sqlCon);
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
                    SqlCommand mycmd27 = new SqlCommand("update sip_detay_tbl set sip_detay_alt_adisyon='1' ,sip_detay_hazir='0' " +
                    "where sip_detay_adisyon_no=@1", sqlCon);
                    mycmd27.Parameters.Clear();
                    mycmd27.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataAdapter myadpt27 = new SqlDataAdapter(mycmd27);


                }
            }

            
            bekle = "0";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            frmSirketGider frm = new frmSirketGider();
            frm.ShowDialog();
        }

        private void listUrun_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listUrun_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void listUrun_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Delete)
            {
                btnKalemSil_Click(sender,e);
            }
            if (e.KeyData == Keys.Enter)
            {
                if (listUrun.SelectedItems.Count > 0)
                {
                    indirim_urun_id = listUrun.SelectedItems[0].SubItems[0].Text;
                    indirim_ekle = Convert.ToDouble(listUrun.SelectedItems[0].SubItems[4].Text);
                    frmUrunindirim frm = new frmUrunindirim();
                    frm.ShowDialog();
                    SatisUrunDoldur();
                }
            }
        }

        private void frmHizliSatis_FormClosed(object sender, FormClosedEventArgs e)
        {
            DisposeHizliFullscreenResources();
            frmAnaForm.formacikmi = "0";
        }

        private void lblTutar_TextChanged(object sender, EventArgs e)
        {
            //try
            //{
            //   frmAnaForm.sp.Write("        ");
            //    string il = lblTutar.Text.Replace(".", "");
            //    string bosluk = "";
            //    for (int i = 1; i <= 8 - il.Length; i++)
            //    {
            //        bosluk = bosluk + " ";

            //    }
            //    frmAnaForm.sp.Write(bosluk + lblTutar.Text);
            //}
            //catch
            //{

            //}
        }

        private void listUrun_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (listUrun.SelectedItems.Count > 0 && listUrun.SelectedItems[0].Tag is HizliUrunDetayTag)
            {
                var dt = (HizliUrunDetayTag)listUrun.SelectedItems[0].Tag;
                listUrun.SelectedIndexChanged -= listUrun_SelectedIndexChanged_1;
                foreach (ListViewItem x in listUrun.Items)
                {
                    if (x.Tag is HizliUrunAnaTag)
                    {
                        var a = (HizliUrunAnaTag)x.Tag;
                        if (a.SipTempId == dt.AnaSipTempId)
                        {
                            x.Selected = true;
                            x.Focused = true;
                            break;
                        }
                    }
                }
                listUrun.SelectedIndexChanged += listUrun_SelectedIndexChanged_1;
            }
        }

       

        
    }
}
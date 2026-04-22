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
    public partial class frmHesapAktar : Form
    {
        public frmHesapAktar()
        {
            InitializeComponent();
        }

        private string kaynakKatId = "";
        private string kaynakMasaId = "";
        private string HedefKatId = "";
        private string hedefMasaId = "";
        private string kaynakAdisyonNo = "";
        private bool masaAyni = false;

        private string _btnHedefSecDefaultText = "";
        private Point _masaDragStartPoint;
        private Button _masaDragSourceButton;
        private bool _masaDragThresholdPassed;
        private bool _suppressNextMasaClick;

        private void frmHesapAktar_Load(object sender, EventArgs e)
        {
            Kutuphane.TumKontrolleriCevir(Controls);
            frmAnaForm.CallerIdEkranKucult();

            sqlCon.ConnectionString = baglanti.adres2();
            lblBaslik.Text = Dil.MetinCevir("KAYNAK_MASANIN_BULUNDUGU_KAT_SECIN");
            _btnHedefSecDefaultText = btnHedefSec.Text;
            KatDoldur();
            pnListe.AllowDrop = true;
            pnListe.DragEnter += PnListe_DragEnter;
            pnListe.DragDrop += PnListe_DragDrop;
            WindowState = FormWindowState.Maximized;
        }

        private void KatDoldur()
        {            
            pnListe.Controls.Clear();
            int index = 0;
            int LOC_X = 25;
            int LOC_Y = 25;

            int Y_artan = 105;
            int X_artan = 172;

            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select tbl_kat_id as Kat_ID,tbl_kat_ad as Kat_Ad from tbl_kat_tanim " +
                "inner join kllnc_kat_atama_tbl on kllnc_kat_atama_kat_id=tbl_kat_id " +
                "where tbl_kat_durum='1' and kllnc_kat_atama_kllnc_id='" + frmAnaForm.kullaniciId + "' order by tbl_kat_id asc";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                #region KOORDİNAT HESAPLA
                if (index % 4 == 0)
                {
                    LOC_X = 25;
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
                index++;                
                #region HER BİR KAT İÇİN BUTTON OLUŞTUR
                Button btn = new Button();
                btn.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
                btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(41, 128, 185);
                btn.FlatAppearance.BorderSize = 2;
                btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                btn.ForeColor = System.Drawing.Color.White;
                btn.Size = new System.Drawing.Size(160, 80);
                btn.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));

                btn.Location = new System.Drawing.Point(LOC_X, LOC_Y);
                btn.Name = "btnKat" + dr["Kat_ID"].ToString();
                btn.Text = dr["Kat_Ad"].ToString();
                btn.Tag = dr["Kat_ID"].ToString();
                btn.UseVisualStyleBackColor = false;
                btn.TabIndex = index;
                this.pnListe.Controls.Add(btn);
                #endregion
                #region KAT BUTONUNA OLAY ATAMA
                btn.Click += new EventHandler(SeciliKatiAc);
               
                #endregion
            }
            sqlCon.Close();
        }

        private void SeciliKatiAc(object sender, EventArgs e)
        {
            if (kaynakKatId == "")
            {
                kaynakKatId = ((Button)sender).Tag.ToString();
                lblBaslik.Text = Dil.MetinCevir("KAYNAK_MASA_SECIN");
            }
            else
            {
                HedefKatId = ((Button)sender).Tag.ToString();
                lblBaslik.Text = Dil.MetinCevir("HEDEF_MASA_SECIN");
            }
            MasaDoldur(((Button)sender).Tag.ToString());
            btnKatListe.Visible = true;
        }
        private void MasaDoldur(string seciliKatId)
        {
            pnListe.Controls.Clear();

            #region MASALARI OLUŞTUR

            int index = 0;
            int LOC_X = 40;
            int LOC_Y = 25;

            int Y_artan = 130;//105;
            int X_artan = 132;//172;

            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select masa_id as Masa_ID,masa_ad as Masa_Ad,masa_sekil from masa_tbl " +
                "where masa_durum='1' and masa_kat_id='" + seciliKatId + "' order by masa_id asc";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                #region KOORDİNAT HESAPLA
                if (index % 5 == 0)
                {
                    LOC_X = 40;
                    if (index > 0)
                    {
                        LOC_Y = LOC_Y + Y_artan;
                    }
                }
                else
                {
                    LOC_X = LOC_X + X_artan;
                }
                index++;   
                #endregion
                #region BUTTON OLUŞTUR
                Button btn = new System.Windows.Forms.Button();
                string masa_sekil = dr["masa_sekil"].ToString();
                if (masa_sekil == "0")
                {
                    btn.BackgroundImage = global::RESISFRONT.Properties.Resources.kares;
                }
                if (masa_sekil == "1")
                {
                    btn.BackgroundImage = global::RESISFRONT.Properties.Resources.diktorgens;
                }
                if (masa_sekil == "2")
                {
                    btn.BackgroundImage = global::RESISFRONT.Properties.Resources.yuvarlaks;
                }
                btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseDownBackColor = Color.Transparent;//System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
                //btn.FlatAppearance.MouseOverBackColor = Color.Transparent;
                btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                btn.BackColor = Color.Transparent;
                btn.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
                int btnLocX = LOC_X;//Convert.ToInt16(dr["Masa_X"]);
                int btnLocY = LOC_Y;//Convert.ToInt16(dr["Masa_Y"]);
                btn.Location = new System.Drawing.Point(btnLocX, btnLocY);
                btn.Name = "btnMasa" + dr["Masa_ID"].ToString();
                btn.Size = new System.Drawing.Size(120, 120);
                string masaAdOnly = dr["Masa_Ad"].ToString();
                string masaIdStr = dr["Masa_ID"].ToString();
                btn.Text = masaAdOnly;
                btn.Tag = masaIdStr;
                HesapAktarMasaSatisRenklendir(btn, masaIdStr);
                frmAnaForm.AnaSayfaMasaButonuAdVeAcikTutar(btn, masaAdOnly, masaIdStr);
                pnListe.Controls.Add(btn);

                #endregion
                #region OLAY EKLE
                btn.AllowDrop = true;
                btn.Click += MasaButon_Click;
                btn.MouseDown += Masa_MouseDown;
                btn.MouseMove += Masa_MouseMove;
                btn.DragEnter += Masa_DragEnter;
                btn.DragDrop += Masa_DragDrop;
                //////btn.MouseEnter += new EventHandler(adisyonBilgileriniAktar);
                //////btn.MouseEnter += new EventHandler(AdisyonEkranGosterSeffaf);
                //////btn.MouseLeave += new EventHandler(AdisyonEkranGizle);

                //btn.MouseDown += new MouseEventHandler(DragObject_MouseDown);
                //btn.MouseUp += new MouseEventHandler(DragObject_MouseUp);
                //btn.MouseMove += new MouseEventHandler(DragObject_MouseMove);
                #endregion
            }
            sqlCon.Close();
            #endregion
        }

        /// <summary>Ana sayfa masa satış ile aynı renk sırası: gönderilmiş sipariş → açık adisyon → uyarı.</summary>
        private static void HesapAktarMasaSatisRenklendir(Button btn, string masaId)
        {
            if (btn == null || string.IsNullOrEmpty(masaId))
                return;
            string safe = masaId.Replace("'", "");
            Color renkGonder = Color.FromArgb(72, 205, 192);
            Color renkAdisyonAcik = Color.FromArgb(255, 200, 65);
            Color renkUyari = Color.FromArgb(255, 118, 108);

            string altAds = baglanti.SqlSonucu(
                "select sip_detay_alt_adisyon from sip_detay_tbl where sip_detay_masa_id='" + safe +
                "' and sip_detay_masa_durum='0'");
            string acikMi = string.IsNullOrWhiteSpace(altAds) ? "0" : "1";
            string adisyonAcik = (altAds == "0") ? "EVET" : "HAYIR";

            string gonderAny = baglanti.SqlSonucu(
                "select max(t.sip_temp_id) from sip_temp_tbl t inner join sip_detay_tbl d on " +
                "t.sip_temp_adisyon_no=d.sip_detay_adisyon_no where d.sip_detay_masa_id='" + safe +
                "' and t.sip_temp_durum='0' and d.sip_detay_masa_durum='0'");
            if (!string.IsNullOrWhiteSpace(gonderAny))
            {
                btn.BackColor = renkGonder;
                return;
            }
            if (acikMi == "1" && adisyonAcik == "EVET")
            {
                btn.BackColor = renkAdisyonAcik;
                return;
            }
            if (acikMi == "1")
            {
                btn.BackColor = renkUyari;
                return;
            }
            btn.BackColor = Color.Transparent;
        }

        private void MasaButon_Click(object sender, EventArgs e)
        {
            if (_suppressNextMasaClick)
            {
                _suppressNextMasaClick = false;
                return;
            }
            AktifMasaBul(sender, e);
            AktarimSecimEkran(sender, e);
        }

        private void Masa_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;
            _masaDragSourceButton = (Button)sender;
            _masaDragStartPoint = e.Location;
            _masaDragThresholdPassed = false;
        }

        private void Masa_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || _masaDragSourceButton != sender)
                return;
            if (_masaDragThresholdPassed)
                return;
            if (Math.Abs(e.X - _masaDragStartPoint.X) < 6 && Math.Abs(e.Y - _masaDragStartPoint.Y) < 6)
                return;
            _masaDragThresholdPassed = true;
            var btn = (Button)sender;
            btn.DoDragDrop(btn.Tag.ToString(), DragDropEffects.Move);
            _suppressNextMasaClick = true;
            _masaDragSourceButton = null;
        }

        private void Masa_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = (e.Data != null && e.Data.GetDataPresent(DataFormats.Text))
                ? DragDropEffects.Move
                : DragDropEffects.None;
        }

        private void PnListe_DragEnter(object sender, DragEventArgs e)
        {
            Masa_DragEnter(sender, e);
        }

        private void PnListe_DragDrop(object sender, DragEventArgs e)
        {
            Point pt = pnListe.PointToClient(new Point(e.X, e.Y));
            Control child = pnListe.GetChildAtPoint(pt);
            while (child != null && !(child is Button))
                child = child.Parent;
            if (child is Button hedefBtn)
                MasaSurukleBirlestir(e, hedefBtn);
        }

        private void Masa_DragDrop(object sender, DragEventArgs e)
        {
            MasaSurukleBirlestir(e, sender as Button);
        }

        private void MasaSurukleBirlestir(DragEventArgs e, Button hedefBtn)
        {
            if (hedefBtn == null || hedefBtn.Tag == null)
                return;
            string kaynakId = e.Data.GetData(DataFormats.Text) as string;
            if (string.IsNullOrEmpty(kaynakId))
                return;
            string hedefId = hedefBtn.Tag.ToString();
            if (kaynakId == hedefId)
            {
                MessageBox.Show(Dil.MetinCevir("KAYNAK_VE_HEDEF_MASA_AYNI_OLAMAZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            masaAyni = false;
            kaynakMasaId = kaynakId;
            kaynakAdisyonNo = baglanti.SqlSonucu("select sip_detay_adisyon_no from sip_detay_tbl " +
                "where sip_detay_masa_id='" + kaynakMasaId + "' and sip_detay_masa_durum='0'");
            hedefMasaId = hedefId;
            for (int s = 0; s < pnListe.Controls.Count; s++)
            {
                if (pnListe.Controls[s] is Button b)
                    b.FlatAppearance.BorderSize = 0;
            }
            foreach (Control c in pnListe.Controls)
            {
                if (c is Button b && (b.Tag.ToString() == kaynakId || b.Tag.ToString() == hedefId))
                    b.FlatAppearance.BorderSize = 1;
            }
            if (kaynakAdisyonNo == "")
            {
                MessageBox.Show(Dil.MetinCevir("SECILEN_KAYNAK_MASANIN_HESABI_KAPALI"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                kaynakMasaId = "";
                hedefMasaId = "";
                kaynakAdisyonNo = "";
                return;
            }
            HesapAktarTabIkiyeGec();
        }

        private void HesapAktarTabIkiyeGec()
        {
            if (kaynakAdisyonNo == "")
            {
                MessageBox.Show(Dil.MetinCevir("SECILEN_KAYNAK_MASANIN_HESABI_KAPALI"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                kaynakMasaId = "";
                return;
            }
            lblBaslik2.Text = Dil.MetinCevir("HESAP_AKTARIM_TURU_SECIN");
            listAktarUrun.Items.Clear();
            MasaUrunDoldur(kaynakAdisyonNo);
            radioTum.Checked = true;
            radioTum_CheckedChanged(radioTum, EventArgs.Empty);
            GuncelleHedefMasaButonuMetni();
            tabForm.SelectedTab = tabIki;
        }

        private void GuncelleHedefMasaButonuMetni()
        {
            if (!string.IsNullOrEmpty(hedefMasaId))
                btnHedefSec.Text = Dil.MetinCevir("AKTAR");
            else
                btnHedefSec.Text = _btnHedefSecDefaultText;
        }

        private void MasaUrunDoldur(string adisyonNo)
        {
            #region SEÇİLİ MASAYA AİT ÜRÜNLERİ GETİR
            listMasaUrun.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCmd.CommandText = "select sip_temp_id as ID,stk_krt_ad as AD,sip_temp_miktar as MIKTAR," +
                "sip_temp_tutar as TUTAR,sip_temp_tip as TIP,sip_temp_durum as DURUM," +
                "stk_krt_id as STK_ID,sip_temp_kat_id as KAT_ID from sip_temp_tbl " +
                "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id " +
                "where sip_temp_adisyon_no='" + adisyonNo + "' " +
                "and sip_temp_alt_tip='0' order by sip_temp_id desc";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                ListViewItem lvi = new ListViewItem(new string[]{

																		dr["ID"].ToString(),
																		dr["AD"].ToString(),
																		Convert.ToString(Convert.ToDouble(dr["MIKTAR"].ToString()).ToString("#,##0.##")),
                                                                        dr["TUTAR"].ToString(),
																		//Convert.ToString(Convert.ToDouble(dr["TUTAR"].ToString()).ToString("#,##0.00")),
																		dr["TIP"].ToString(),
																		dr["DURUM"].ToString(),
																		dr["STK_ID"].ToString(),
																		dr["KAT_ID"].ToString(),
						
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
            #endregion
        }
        private void AktifMasaBul(object sender, System.EventArgs e)
        {
            masaAyni = false;
            for (int s = 0; s < pnListe.Controls.Count; s++)
            {
                ((Button)pnListe.Controls[s]).FlatAppearance.BorderSize = 0;
            }

            if (kaynakMasaId == "")
            {
                kaynakMasaId = ((Button)sender).Tag.ToString();
                kaynakAdisyonNo = baglanti.SqlSonucu("select sip_detay_adisyon_no from sip_detay_tbl " +
                    "where sip_detay_masa_id='" + kaynakMasaId + "' and sip_detay_masa_durum='0'");
            }
            else
            {
                if (kaynakMasaId == ((Button)sender).Tag.ToString())
                {
                    MessageBox.Show(Dil.MetinCevir("KAYNAK_VE_HEDEF_MASA_AYNI_OLAMAZ"),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                    masaAyni = true;
                    return;
                }
                else
                {
                    hedefMasaId = ((Button)sender).Tag.ToString();
                    masaAyni = false;
                }
            }
            ((Button)sender).FlatAppearance.BorderSize = 1;
        }

        private void AktarimSecimEkran(object sender, System.EventArgs e)
        {
            if (masaAyni == false)
            {
                if (hedefMasaId == "")
                {
                    HesapAktarTabIkiyeGec();
                }
                else
                {
                    //MessageBox.Show("HESAP AKTARIM");
                    HesapAktar();
                    this.Close();
                }
            }
        }

        private void HesapAktarimTablosunaEkle(string tur,string tarih,string saat,string k_masa_id,string k_adisyon_no,string h_masa_id,string h_adisyon_no,string stk_krt_id,string miktar,string tutar)
        {
            sqlCon.Close();
            sqlCon.Open();
            //sqlCmd.CommandText = "insert into hsp_ktrm_tbl (hsp_ktrm_tur,hsp_ktrm_tarih,hsp_ktrm_saat,"+
            //    "hsp_ktrm_kaynak_masa_id,hsp_ktrm_kaynak_adisyon_no,hsp_ktrm_hedef_masa_id,"+
            //    "hsp_ktrm_hedef_adisyon_no,hsp_ktrm_stk_krt_id,hsp_ktrm_miktar,hsp_ktrm_tutar,"+
            //    "hsp_ktrm_ek_kllnc_tnm_id,hsp_ktrm_ek_kayit_zaman) values ('"+tur+"','"+tarih+"','"+saat+"',"+
            //    "'"+k_masa_id+"','"+k_adisyon_no+"','"+ k_adisyon_no + "','"+h_adisyon_no+"','"+stk_krt_id+"',"+
            //    "'"+miktar+"','"+tutar+"','"+frmAnaForm.kullaniciId+"',"+
            //    "'"+DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+"')";


            sqlCmd.CommandText = "insert into hsp_ktrm_tbl (hsp_ktrm_tur,hsp_ktrm_tarih,hsp_ktrm_saat," +
             "hsp_ktrm_kaynak_masa_id,hsp_ktrm_kaynak_adisyon_no,hsp_ktrm_hedef_masa_id," +
             "hsp_ktrm_hedef_adisyon_no,hsp_ktrm_stk_krt_id,hsp_ktrm_miktar,hsp_ktrm_tutar," +
             "hsp_ktrm_ek_kllnc_tnm_id,hsp_ktrm_ek_kayit_zaman) values (@1,@2,@3,@4,@5,@6,@7,@8,@9,@10,@11,@12)";


            sqlCmd.Parameters.Clear();
            sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = tur;
            sqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = tarih;
            sqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = saat;
            sqlCmd.Parameters.Add("@4", SqlDbType.VarChar).Value = k_masa_id;
            sqlCmd.Parameters.Add("@5", SqlDbType.VarChar).Value = k_adisyon_no;
            sqlCmd.Parameters.Add("@6", SqlDbType.VarChar).Value = k_adisyon_no;
            sqlCmd.Parameters.Add("@7", SqlDbType.VarChar).Value = h_adisyon_no;
            sqlCmd.Parameters.Add("@8", SqlDbType.VarChar).Value = stk_krt_id;
            sqlCmd.Parameters.Add("@9", SqlDbType.VarChar).Value = miktar;
            sqlCmd.Parameters.Add("@10", SqlDbType.VarChar).Value = tutar;

            sqlCmd.Parameters.Add("@11", SqlDbType.VarChar).Value = frmAnaForm.kullaniciId;

            sqlCmd.Parameters.Add("@12", SqlDbType.VarChar).Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");



            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();
        
        }

        private void SipDetayMasaGuncelle(string adisyonNo,string masaId)
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "update sip_detay_tbl set sip_detay_masa_id='"+masaId+"' "+
                "where sip_detay_adisyon_no='"+adisyonNo+"'";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();
        }

        private void SipTempAdsNoGuncelleID(string sip_temp_id,string adisyonNo)
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "update sip_temp_tbl set sip_temp_adisyon_no='" + adisyonNo + "' " +
                "where sip_temp_id='" + sip_temp_id + "'";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();
        }

        private void SipDetayTutarGuncelle(string adisyonNo, string tutar)
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "update sip_detay_tbl set sip_detay_tutar='" + tutar + "' " +
                "where sip_detay_adisyon_no='" + adisyonNo + "'";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();
        }

        private void SipDetaySil(string adisyonNo)
        {
             DataTable temp = new DataTable();
             Veritabani.ExecuteDataTable("select sip_temp_adisyon_no from sip_temp_tbl where sip_temp_adisyon_no='" + adisyonNo + "'", temp);
            if (temp.Rows.Count > 0)
            {

            }
            else
            {
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "delete from sip_detay_tbl where sip_detay_adisyon_no='" + adisyonNo + "'";
                sqlCmd.ExecuteNonQuery();
                sqlCon.Close();
                baglanti.CariBakiyeSil(adisyonNo);
                baglanti.HesapHareketSil(adisyonNo);
                baglanti.OdemeTblSil(adisyonNo);
            }
        }

        private void SipTempAdsNoGuncelleADS(string adisyonNoEski, string adisyonNoYeni)
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "update sip_temp_tbl set sip_temp_adisyon_no='" + adisyonNoYeni + "' " +
                "where sip_temp_adisyon_no='" + adisyonNoEski + "'";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();
        }

        private void OzellikAdsNoGuncelleADS(string adisyonNoEski, string adisyonNoYeni)
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "update ekstra_ekle_tbl set ekstra_ekle_adisyon_no='" + adisyonNoYeni + "' " +
                "where ekstra_ekle_adisyon_no='" + adisyonNoEski + "'";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();

            sqlCon.Open();
            sqlCmd.CommandText = "update ekstra_mlzm_ekle_tbl set ekstra_mlzm_ekle_adsyon_no='" + adisyonNoYeni + "' " +
                "where ekstra_mlzm_ekle_adsyon_no='" + adisyonNoEski + "'";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();

            sqlCon.Open();
            sqlCmd.CommandText = "update sip_temp_kmp_tbl set sip_temp_kmp_adisyon_no='" + adisyonNoYeni + "' " +
                "where sip_temp_kmp_adisyon_no='" + adisyonNoEski + "'";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();

            sqlCon.Open();
            sqlCmd.CommandText = "update sip_temp_menu_tbl set sip_temp_menu_adisyon_no='" + adisyonNoYeni + "' " +
                "where sip_temp_menu_adisyon_no='" + adisyonNoEski + "'";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();

            sqlCon.Open();
            sqlCmd.CommandText = "update sip_temp_menu_degisim_tbl set sip_temp_menu_degisim_adisyon_no='" + adisyonNoYeni + "' " +
                "where sip_temp_menu_degisim_adisyon_no='" + adisyonNoEski + "'";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();
        }

        private void OzellikAdsNoGuncelleID(string sip_temp_id, string adisyonNo)
        {            
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "update ekstra_ekle_tbl set ekstra_ekle_adisyon_no='" + adisyonNo + "' " +
                "where ekstra_ekle_sip_temp_id='" + sip_temp_id + "'";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();

            sqlCon.Open();
            sqlCmd.CommandText = "update ekstra_mlzm_ekle_tbl set ekstra_mlzm_ekle_adsyon_no='" + adisyonNo + "' " +
                "where ekstra_mlzm_ekle_sip_temp_id='" + sip_temp_id + "'";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();

            sqlCon.Open();
            sqlCmd.CommandText = "update sip_temp_kmp_tbl set sip_temp_kmp_adisyon_no='" + adisyonNo + "' " +
                "where sip_temp_kmp_sip_temp_id='" + sip_temp_id + "'";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();

            sqlCon.Open();
            sqlCmd.CommandText = "update sip_temp_menu_tbl set sip_temp_menu_adisyon_no='" + adisyonNo + "' " +
                "where sip_temp_menu_sip_temp_id='" + sip_temp_id + "'";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();

            sqlCon.Open();
            sqlCmd.CommandText = "update sip_temp_menu_degisim_tbl set sip_temp_menu_degisim_adisyon_no='" + adisyonNo + "' " +
                "where sip_temp_menu_degisim_sip_temp_id='" + sip_temp_id + "'";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();
        }

        

        private void OdemeAdsNoGuncelleADS(string adisyonNoEski, string adisyonNoYeni)
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "update odeme_tbl set odeme_adisyon_no='" + adisyonNoYeni + "' " +
                "where odeme_adisyon_no='" + adisyonNoEski + "'";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();
        }

        private void HesapAktar()
        {
            #region HEDEF MASANIN DURUMUNA GÖRE İŞLEM YAPILIYOR
            string masaAcik = baglanti.SqlSonucu("select sip_detay_adisyon_no from sip_detay_tbl "+
                "where sip_detay_masa_id='"+hedefMasaId+"' and sip_detay_masa_durum='0'");
            //AKTARIM TÜRÜ 0 İSE TÜM HESABI AKTAR, 1 İSE SEÇİLİ ÜR. HESABINI AKTAR
            string aktarimTur="0";
            if (radioTek.Checked == true)
            {
                //MASADA AKTARILMAYAN ÜRÜN KALMAMIŞ İSE, TÜM HESABI AKTAR YAPILACAK
                if (listMasaUrun.Items.Count > 0)
                {
                    aktarimTur = "1";
                }
                else
                {
                    aktarimTur = "0";
                }
            }
            if (masaAcik!="")
            {
                DialogResult sonuc = MessageBox.Show(Dil.MetinCevir("HEDEF_MASA_KULLANIMDA_DEVAM_ISTIYORMUSUNUZ"), "ONAY", MessageBoxButtons.YesNo,MessageBoxIcon.Question);
                if (sonuc == DialogResult.Yes)
                {
                    #region TÜM HESABI AKTAR İSE
                    if (aktarimTur == "0")
                    {
                        //HEDEF MASANIN ADİSYON NUMARASINI AL
                        string hedefAdisyonNo = baglanti.SqlSonucu("select sip_detay_adisyon_no from sip_detay_tbl " +
                            "where sip_detay_masa_id='" + hedefMasaId + "' and sip_detay_masa_durum='0'");
                        //HEDEF MASANIN ADİSYON TUTARINI AL
                        double hedefAdisyonTutar = Convert.ToDouble(baglanti.SqlSonucu("select sip_detay_tutar from sip_detay_tbl " +
                            "where sip_detay_adisyon_no='" + hedefAdisyonNo + "'"));
                        //double kaynakAdisyonTutar = Convert.ToDouble(baglanti.SqlSonucu("select sip_detay_tutar from sip_detay_tbl " +
                        //"where sip_detay_adisyon_no='" + kaynakAdisyonNo + "'"));
                        double aktarilanTutar = 0;
                        for (int s = 0; s < listAktarUrun.Items.Count; s++)
                        {
                            string sip_temp_id = listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[0].Text;
                            string stkId = listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[6].Text;
                            string miktar = listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[2].Text;
                            string tutar = listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[3].Text;
                            aktarilanTutar = aktarilanTutar + Convert.ToDouble(tutar);
                            //SEÇİLİ HER BİR KALEMİN ADİSYON NUMARASINI YENİ ADİSYON NUMARASIYLA DEĞİŞTİR
                            SipTempAdsNoGuncelleID(sip_temp_id, hedefAdisyonNo);
                            //SEÇİLİ HER BİR KALEMİN ADİSYON NUMARASINI YENİ ADİSYON NUMARASIYLA DEĞİŞTİR(özellik,kampanya,menü vs için)
                            OzellikAdsNoGuncelleID(sip_temp_id, hedefAdisyonNo);
                            //HESAP AKTARIM TABLOSUNA YAZ                        
                            HesapAktarimTablosunaEkle(aktarimTur, DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.ToString("HH:mm:ss"), kaynakMasaId, kaynakAdisyonNo, hedefMasaId, hedefAdisyonNo, stkId, miktar, tutar);
                        }
                        //HEDEF ADİSYONUN YENİ TUTARINI BUL
                        double yeniHedefAdisyonTutar = hedefAdisyonTutar + aktarilanTutar;
                        //HEDEF ADİSYONUN YENİ TUTARINI GÜNCELLE
                        SipDetayTutarGuncelle(hedefAdisyonNo, yeniHedefAdisyonTutar.ToString());
                        //KAYNAK ADİSYONU SİL
                        SipDetaySil(kaynakAdisyonNo);
                        //ÖZELLİK EKLE TABLOSUNDA ADİSYON NUMARASINI HEDEF ADİSYON YAP
                        OzellikAdsNoGuncelleADS(kaynakAdisyonNo, hedefAdisyonNo);
                        //ODEME_TBL TABLOSUNDA ADİSYON NUMARASINI HEDEF ADİSYON YAP
                        OdemeAdsNoGuncelleADS(kaynakAdisyonNo, hedefAdisyonNo);

                    }
                    #endregion
                    #region SEÇİLİ ÜR. HESABINI AKTAR İSE
                    if (aktarimTur == "1")
                    {                        
                        //HEDEF MASANIN ADİSYON NUMARASINI AL
                        string hedefAdisyonNo = baglanti.SqlSonucu("select sip_detay_adisyon_no from sip_detay_tbl " +
                            "where sip_detay_masa_id='" + hedefMasaId + "' and sip_detay_masa_durum='0'");
                        //HEDEF MASANIN ADİSYON TUTARINI AL
                        double hedefAdisyonTutar = Convert.ToDouble(baglanti.SqlSonucu("select sip_detay_tutar from sip_detay_tbl " +
                            "where sip_detay_adisyon_no='" + hedefAdisyonNo + "'"));
                        double kaynakAdisyonTutar = Convert.ToDouble(baglanti.SqlSonucu("select sip_detay_tutar from sip_detay_tbl " +
                        "where sip_detay_adisyon_no='" + kaynakAdisyonNo + "'"));
                        double aktarilanTutar = 0;
                        for (int s = 0; s < listAktarUrun.Items.Count; s++)
                        {
                            string sip_temp_id = listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[0].Text;
                            string stkId = listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[6].Text;
                            string miktar = listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[2].Text;
                            string tutar = listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[3].Text;
                            aktarilanTutar = aktarilanTutar + Convert.ToDouble(tutar);
                            //SEÇİLİ HER BİR KALEMİN ADİSYON NUMARASINI YENİ ADİSYON NUMARASIYLA DEĞİŞTİR
                            SipTempAdsNoGuncelleID(sip_temp_id, hedefAdisyonNo);
                            //SEÇİLİ HER BİR KALEMİN ADİSYON NUMARASINI YENİ ADİSYON NUMARASIYLA DEĞİŞTİR(özellik,kampanya,menü vs için)
                            OzellikAdsNoGuncelleID(sip_temp_id, hedefAdisyonNo);
                            //HESAP AKTARIM TABLOSUNA YAZ                        
                            HesapAktarimTablosunaEkle(aktarimTur, DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.ToString("HH:mm:ss"), kaynakMasaId, kaynakAdisyonNo, hedefMasaId, hedefAdisyonNo, stkId, miktar, tutar);
                        }
                        //HEDEF ADİSYONUN YENİ TUTARINI BUL
                        double yeniHedefAdisyonTutar = hedefAdisyonTutar + aktarilanTutar;
                        //HEDEF ADİSYONUN YENİ TUTARINI GÜNCELLE
                        SipDetayTutarGuncelle(hedefAdisyonNo, yeniHedefAdisyonTutar.ToString());
                        //KAYNAK ADİSYONUN YENİ TUTARINI BUL
                        double yeniKaynakAdisyonTutar = kaynakAdisyonTutar - aktarilanTutar;
                        //KAYNAK ADİSYONUN YENİ TUTARINI GÜNCELLE
                        SipDetayTutarGuncelle(kaynakAdisyonNo, yeniKaynakAdisyonTutar.ToString());                        
                    }
                    #endregion
                    //////durum = "AÇIK";
                    //////adisyonno1 = mydr.GetString(3).ToString();
                    //////yenikulid = mydr.GetString(2).ToString();
                    //////logekle();
                    //////sipdetayupdate();
                    //////urunupdate();
                    //////ozellikupdate();
                    //////odemeekle();

                    //////this.Dispose();
                }
            }
            else
            {
                #region TÜM HESABI AKTAR İSE
                if (aktarimTur == "0")
                {
                    //KAYNAK ADİSYONUN MASASINI GÜNCELLE
                    SipDetayMasaGuncelle(kaynakAdisyonNo, hedefMasaId);
                    //HESAP AKTARIM TABLOSUNA YAZ
                    for (int s = 0; s < listAktarUrun.Items.Count; s++)
                    {
                        string stkId = listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[6].Text;
                        string miktar = listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[2].Text;
                        string tutar = listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[3].Text;
                        HesapAktarimTablosunaEkle(aktarimTur, DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.ToString("HH:mm:ss"), kaynakMasaId, kaynakAdisyonNo, hedefMasaId, "0",stkId, miktar,tutar);
                    }
                }
                #endregion
                #region SEÇİLİ ÜR. HESABINI AKTAR İSE
                if (aktarimTur == "1")
                {                    
                    //YENİ ADİSYON AÇ
                    baglanti.AdisyonAc(hedefMasaId,frmAnaForm.kullaniciId,DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),"","0","0","0","0","d","1","0","0","0","0");
                    //BU ADİSYONUN NUMARASINI AL
                    string adisyonNoYeni = baglanti.SqlSonucu("select sip_detay_adisyon_no from sip_detay_tbl "+
                        "where sip_detay_masa_id='"+hedefMasaId+"' and sip_detay_masa_durum='0'");
                    //KAYNAK MASANIN ADİSYON TUTARINI AL
                    double kaynakAdisyonTutar=Convert.ToDouble(baglanti.SqlSonucu("select sip_detay_tutar from sip_detay_tbl "+
                        "where sip_detay_adisyon_no='"+kaynakAdisyonNo+"'"));
                    double aktarilanTutar = 0;
                    for (int s = 0; s < listAktarUrun.Items.Count; s++)
                    {
                        string sip_temp_id=listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[0].Text;
                        string stkId = listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[6].Text;
                        string miktar = listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[2].Text;
                        string tutar = listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[3].Text;
                        aktarilanTutar = aktarilanTutar + Convert.ToDouble(tutar);
                        //SEÇİLİ HER BİR KALEMİN ADİSYON NUMARASINI YENİ ADİSYON NUMARASIYLA DEĞİŞTİR
                        SipTempAdsNoGuncelleID(sip_temp_id, adisyonNoYeni);
                        //SEÇİLİ HER BİR KALEMİN ADİSYON NUMARASINI YENİ ADİSYON NUMARASIYLA DEĞİŞTİR (özellik,kampanya,menü vs için)
                        OzellikAdsNoGuncelleID(sip_temp_id, adisyonNoYeni);
                        //HESAP AKTARIM TABLOSUNA YAZ                        
                        HesapAktarimTablosunaEkle(aktarimTur, DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.ToString("HH:mm:ss"), kaynakMasaId, kaynakAdisyonNo, hedefMasaId, adisyonNoYeni, stkId, miktar, tutar);
                    }
                    //KAYNAK ADİSYONUN YENİ TUTARINI BUL
                    double yeniKaynakAdisyonTutar=kaynakAdisyonTutar-aktarilanTutar;
                    //KAYNAK ADİSYONUN YENİ TUTARINI GÜNCELLE
                    SipDetayTutarGuncelle(kaynakAdisyonNo, yeniKaynakAdisyonTutar.ToString());
                    //HEDEF ADİSYONUN YENİ TUTARINI GÜNCELLE(AKTARILAN KADAR)
                    SipDetayTutarGuncelle(adisyonNoYeni, aktarilanTutar.ToString());
                }
                #endregion
            }
            #endregion
        }
        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnKatListe_Click(object sender, EventArgs e)
        {
            KatDoldur();
            btnKatListe.Visible = false;
            if (HedefKatId == "")
            {
                lblBaslik.Text = Dil.MetinCevir("KAYNAK_MASANIN_BULUNDUGU_KAT_SECIN");
                kaynakKatId = "";
                kaynakMasaId = "";
            }
            else
            {
                lblBaslik.Text = Dil.MetinCevir("HEDEF_MASANIN_BULUNDUGU_KATI_SECIN");
                HedefKatId = "";
                hedefMasaId = "";
            }
        }

        private void btnHesapAktar_Click(object sender, EventArgs e)
        {

        }

        private void btnIptal2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void radioTek_CheckedChanged(object sender, EventArgs e)
        {
            if (radioTek.Checked == true)
            {
                listMasaUrun.Enabled = true;
                listAktarUrun.Enabled = true;
            }
            else
            {
                listMasaUrun.Enabled = false;
                listAktarUrun.Enabled = false;
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            kaynakMasaId = "";
            kaynakAdisyonNo = "";
            hedefMasaId = "";
            btnHedefSec.Text = _btnHedefSecDefaultText;
            tabForm.SelectedTab = tabBir;
        }

        private void listMasaUrun_DoubleClick(object sender, EventArgs e)
        {
            if (listMasaUrun.SelectedItems.Count > 0)
            {
                ListViewItem lvi = new ListViewItem(new string[]{

																	listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].SubItems[0].Text,
																	listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].SubItems[1].Text,
																	listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].SubItems[2].Text,
																	listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].SubItems[3].Text,
																	listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].SubItems[4].Text,
																	listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].SubItems[5].Text,
																	listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].SubItems[6].Text,
                                                                    listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].SubItems[7].Text,

						
				}, -1);
                listAktarUrun.Items.Add(lvi);
                listMasaUrun.Items[listMasaUrun.SelectedItems[0].Index].Remove();
            }
        }

        private void listAktarUrun_DoubleClick(object sender, EventArgs e)
        {
            if (listAktarUrun.SelectedItems.Count > 0)
            {
                ListViewItem lvi = new ListViewItem(new string[]{

																	listAktarUrun.Items[listAktarUrun.SelectedItems[0].Index].SubItems[0].Text,
																	listAktarUrun.Items[listAktarUrun.SelectedItems[0].Index].SubItems[1].Text,
																	listAktarUrun.Items[listAktarUrun.SelectedItems[0].Index].SubItems[2].Text,
																	listAktarUrun.Items[listAktarUrun.SelectedItems[0].Index].SubItems[3].Text,
																	listAktarUrun.Items[listAktarUrun.SelectedItems[0].Index].SubItems[4].Text,
																	listAktarUrun.Items[listAktarUrun.SelectedItems[0].Index].SubItems[5].Text,
																	listAktarUrun.Items[listAktarUrun.SelectedItems[0].Index].SubItems[6].Text,
                                                                    listAktarUrun.Items[listAktarUrun.SelectedItems[0].Index].SubItems[7].Text,

						
				}, -1);
                listMasaUrun.Items.Add(lvi);
                listAktarUrun.Items[listAktarUrun.SelectedItems[0].Index].Remove();
            }
        }

        private void btnHedefSec_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(hedefMasaId))
            {
                HesapAktar();
                this.Close();
                return;
            }
            KatDoldur();
            lblBaslik.Text = Dil.MetinCevir("HEDEF_MASANIN_BULUNDUGU_KATI_SECIN");
            btnKatListe.Visible = false;
            tabForm.SelectedTab = tabBir;
        }

        private void radioTum_CheckedChanged(object sender, EventArgs e)
        {
            if (radioTum.Checked == true)
            {
                for (int s = 0; s < listMasaUrun.Items.Count; s++)
                {
                    ListViewItem lvi = new ListViewItem(new string[]{

							listMasaUrun.Items[listMasaUrun.Items[s].Index].SubItems[0].Text,
							listMasaUrun.Items[listMasaUrun.Items[s].Index].SubItems[1].Text,
							listMasaUrun.Items[listMasaUrun.Items[s].Index].SubItems[2].Text,
							listMasaUrun.Items[listMasaUrun.Items[s].Index].SubItems[3].Text,
							listMasaUrun.Items[listMasaUrun.Items[s].Index].SubItems[4].Text,
							listMasaUrun.Items[listMasaUrun.Items[s].Index].SubItems[5].Text,
							listMasaUrun.Items[listMasaUrun.Items[s].Index].SubItems[6].Text,
                            listMasaUrun.Items[listMasaUrun.Items[s].Index].SubItems[7].Text,

						
				}, -1);
                    listAktarUrun.Items.Add(lvi);
                    //listMasaUrun.Items[listMasaUrun.Items[s].Index].Remove();
                }
                listMasaUrun.Items.Clear();
            }
            else
            {
                for (int s = 0; s < listAktarUrun.Items.Count; s++)
                {
                    ListViewItem lvi = new ListViewItem(new string[]{

							listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[0].Text,
							listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[1].Text,
							listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[2].Text,
							listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[3].Text,
							listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[4].Text,
							listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[5].Text,
							listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[6].Text,
                            listAktarUrun.Items[listAktarUrun.Items[s].Index].SubItems[7].Text,

						
				}, -1);
                    listMasaUrun.Items.Add(lvi);
                    //listAktarUrun.Items[listAktarUrun.Items[s].Index].Remove();
                }
                listAktarUrun.Items.Clear();
            }
        }
    }
}
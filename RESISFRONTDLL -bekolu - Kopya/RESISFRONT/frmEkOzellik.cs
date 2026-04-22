using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace RESISFRONT
{
    public partial class frmEkOzellik : Form
    {
        public frmEkOzellik()
        {
            InitializeComponent();
        }

        public static string stk_krt_id = "";
        public static string sip_temp_id = "";
        public static string kategori_id = "";
        public static string kullaniciId = "";
        public static string islemTip = "";
        //islemTip=1 İSE MASA SİPARİŞ, 2 İSE HIZLI SATIŞ, 3 İSE PAKET SERVİS!!!

        private FlowLayoutPanel flowOzellik;
        private FlowLayoutPanel flowMalzeme;
        private bool _touchLayoutBuilt;
        private TreeView _treeOzet;
        private Label _lblUrunTabanFiyat;
        private Label _lblGenelToplam;

        /// <summary>
        /// ListView metinlerinden tutar okur. Formda sayılar genelde en-US ile biçimlenir (#,##0.#####);
        /// önce tr-TR parse etmek "120,000" / "120.000" gibi değerleri yanlış yorumlatıyordu.
        /// </summary>
        private static double ListeTutarOku(string txt)
        {
            if (string.IsNullOrWhiteSpace(txt))
                return 0;
            string t = txt.Trim().Replace(" ", "").Replace("\u00A0", "");
            double v;
            if (double.TryParse(t, NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out v))
                return v;
            if (double.TryParse(t, NumberStyles.Any, CultureInfo.InvariantCulture, out v))
                return v;
            if (double.TryParse(t, NumberStyles.Any, CultureInfo.GetCultureInfo("tr-TR"), out v))
                return v;
            return 0;
        }

        private static double ListViewSatirTutari(ListViewItem r, int fiyatSubIndex)
        {
            if (r == null)
                return 0;
            if (r.Tag is double d)
                return d;
            if (r.Tag is decimal dec)
                return (double)dec;
            if (fiyatSubIndex < r.SubItems.Count)
                return ListeTutarOku(r.SubItems[fiyatSubIndex].Text);
            return 0;
        }

        /// <summary>Sol panel: taban ürün fiyatı, özellik/malzeme özeti, toplam (SipTempFiyatOzeti).</summary>
        private void SolOzetAgaciYenile()
        {
            if (_lblUrunTabanFiyat == null || _lblGenelToplam == null)
                return;
            CultureInfo tr = CultureInfo.GetCultureInfo("tr-TR");
            try
            {
                SipTempFiyatOzetiSonuc oz = SipTempFiyatOzeti.Hesapla(sqlCon, sqlCmd, sip_temp_id, stk_krt_id);
                _lblUrunTabanFiyat.Text = "Normal satış: " + oz.TabanSatis.ToString("N2", tr) + " ₺";
                _lblGenelToplam.Text = "Toplam: " + oz.GenelToplam.ToString("N2", tr) + " ₺";

                if (_treeOzet != null)
                {
                    var ozRoot = new TreeNode("Özellikler");
                    foreach (SipTempOzetSatir x in oz.Ozellikler)
                    {
                        string line = x.Tutar > 0.0001
                            ? x.Ad + "  (" + x.Tutar.ToString("N2", tr) + " ₺)"
                            : x.Ad;
                        ozRoot.Nodes.Add(new TreeNode(line));
                    }
                    if (ozRoot.Nodes.Count == 0)
                        ozRoot.Nodes.Add(new TreeNode("—"));

                    var mlRoot = new TreeNode("Ek malzemeler");
                    foreach (SipTempOzetSatir x in oz.Malzemeler)
                    {
                        string line = x.Tutar > 0.0001
                            ? x.Ad + "  (" + x.Tutar.ToString("N2", tr) + " ₺)"
                            : x.Ad;
                        mlRoot.Nodes.Add(new TreeNode(line));
                    }
                    if (mlRoot.Nodes.Count == 0)
                        mlRoot.Nodes.Add(new TreeNode("—"));

                    _treeOzet.BeginUpdate();
                    _treeOzet.Nodes.Clear();
                    _treeOzet.Nodes.Add(ozRoot);
                    _treeOzet.Nodes.Add(mlRoot);
                    _treeOzet.ExpandAll();
                    _treeOzet.EndUpdate();
                }
            }
            catch
            {
                _lblUrunTabanFiyat.Text = "Normal satış: —";
                _lblGenelToplam.Text = "Toplam: —";
                if (_treeOzet != null)
                {
                    _treeOzet.BeginUpdate();
                    _treeOzet.Nodes.Clear();
                    _treeOzet.EndUpdate();
                }
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmEkOzellik_Load(object sender, EventArgs e)
        {
            // Yerleşim handle oluştuktan sonra (Dock için Load içinde kurulur)
            BuildTouchLayout();

            // Tam ekran; kenardan boyutlandırma yok; küçült/büyüt düğmesi yok (yalnızca kapat)
            WindowState = FormWindowState.Maximized;

            Kutuphane.TumKontrolleriCevir(Controls);

            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCon.ConnectionString = baglanti.adres2();
            if (frmAnaForm.ekozelliktip == "0")
            {
                ozellikListeDoldur();
            }
            else
            {
                ozellikListeurunDoldur();
            }
            urunEklenenListeDoldur();

            malzemeListeDoldur();
            urunEklenenMalzemeListeDoldur();

            txtAciklama.Text = baglanti.SqlSonucu("select sip_detay_ozellik_aciklama from sip_detay_tbl "+
                "where sip_detay_adisyon_no='"+frmAnaForm.adisyonNo+"'");

            EkOzellikKapatVeKlavyePastel();
        }

        private void EkOzellikKapatVeKlavyePastel()
        {
            const float fp = 13f;
            if (btnKapat != null)
            {
                btnKapat.BackgroundImage = null;
                btnKapat.Image = null;
                PastelTouchKlavye.ButonPastel(btnKapat, btnKapat.Text, PastelTouchKlavye.CikisPastel, fp);
            }
            if (btnKlavye != null)
            {
                btnKlavye.BackgroundImage = null;
                btnKlavye.Image = null;
                PastelTouchKlavye.ButonPastel(btnKlavye, btnKlavye.Text, PastelTouchKlavye.GirisPastel, fp);
            }
        }

        private void ozellikListeurunDoldur()
        {

            listOzellik.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            //sqlCmd.CommandText = "select tbl_ekstra_urun_id,tbl_ekstra_urun_ozellik_id,"+
            //    "tbl_ekstra_urun_ozellik_ad "+
            //    " from tbl_ekstra_urun where tbl_ekstra_urun_urun_id='"+stk_krt_id+"'";
            sqlCmd.CommandText = "select tbl_ekstra_urun_id,tbl_ekstra_urun_ozellik_id," +
                "tbl_ekstra_urun_ozellik_ad " +
                " from tbl_ekstra_urun where tbl_ekstra_urun_urun_id='" + stk_krt_id + "'";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                ListViewItem lvi = new ListViewItem(new string[]{

																		dr["tbl_ekstra_urun_id"].ToString(),
																		dr["tbl_ekstra_urun_ozellik_id"].ToString(),
                                                                        dr["tbl_ekstra_urun_ozellik_ad"].ToString(),																		
						
					}, -1);
                listOzellik.Items.Add(lvi);
            }
            sqlCon.Close();
            OzellikButonlariYenile();
        }

        private void ozellikListeDoldur()
        {
            
            listOzellik.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            //sqlCmd.CommandText = "select tbl_ekstra_urun_id,tbl_ekstra_urun_ozellik_id,"+
            //    "tbl_ekstra_urun_ozellik_ad "+
            //    " from tbl_ekstra_urun where tbl_ekstra_urun_urun_id='"+stk_krt_id+"'";
            sqlCmd.CommandText = "select tbl_ekstra_urun_id,tbl_ekstra_urun_ozellik_id," +
                "tbl_ekstra_urun_ozellik_ad " +
                " from tbl_ekstra_urun where tbl_ekstra_urun_kategori_id='" + kategori_id + "'";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                ListViewItem lvi = new ListViewItem(new string[]{

																		dr["tbl_ekstra_urun_id"].ToString(),
																		dr["tbl_ekstra_urun_ozellik_id"].ToString(),
                                                                        dr["tbl_ekstra_urun_ozellik_ad"].ToString(),																		
						
					}, -1);
                listOzellik.Items.Add(lvi);
            }
            sqlCon.Close();
            OzellikButonlariYenile();
        }

        private void urunEklenenListeDoldur()
        {
            listEklenen.Items.Clear();
            bool fiyatKolon = SipTempFiyatOzeti.EkstraTablodaFiyatKolonuVar(sqlCon, sqlCmd);
            sqlCon.Close();
            sqlCon.Open();
            string fiyatSel = fiyatKolon
                ? ", CAST(ISNULL(et.ekstra_fiyat,0) AS float) AS ekstra_fiyat "
                : ", CAST(0 AS float) AS ekstra_fiyat ";
            // INNER JOIN ekstra_tablo: ürün-katalogda ekstra_id yoksa satır hiç gelmez; LEFT JOIN + tbl_ekstra_urun yedeği.
            sqlCmd.CommandText =
                "select e.ekstra_ekle_id,e.ekstra_ekle_ozellik_id," +
                "COALESCE(et.ekstra_ad,tu.tbl_ekstra_urun_ozellik_ad,CAST(e.ekstra_ekle_ozellik_id AS nvarchar(32))) as ekstra_ad" +
                fiyatSel +
                " from ekstra_ekle_tbl e " +
                "left join ekstra_tablo et on e.ekstra_ekle_ozellik_id=et.ekstra_id " +
                "outer apply (select top 1 tbl_ekstra_urun_ozellik_ad from tbl_ekstra_urun u " +
                "where u.tbl_ekstra_urun_ozellik_id=e.ekstra_ekle_ozellik_id) tu(tbl_ekstra_urun_ozellik_ad) " +
                "where e.ekstra_ekle_stk_krt_id='" + stk_krt_id + "' " +
                "and e.ekstra_ekle_sip_temp_id='" + sip_temp_id + "'";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                double ozFiyat = 0;
                if (dr["ekstra_fiyat"] != null && dr["ekstra_fiyat"] != DBNull.Value)
                    ozFiyat = Convert.ToDouble(dr["ekstra_fiyat"]);
                string fiyatStr = ozFiyat.ToString(CultureInfo.InvariantCulture);
                ListViewItem lvi = new ListViewItem(new string[]{

																		dr["ekstra_ekle_id"].ToString(),
																		dr["ekstra_ekle_ozellik_id"].ToString(),
                                                                        dr["ekstra_ad"].ToString(),
                                                                        fiyatStr,
						
					}, -1);
                lvi.Tag = ozFiyat;
                listEklenen.Items.Add(lvi);
            }
            sqlCon.Close();
            OzellikButonlariYenile();
            SolOzetAgaciYenile();
        }

        private void malzemeListeDoldur()
        {
            listMalzeme.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            //sqlCmd.CommandText = "select ekstra_urun_mlzm_id,ekstra_urun_mlzm_mlzm_id,ekstra_urun_mlzm_miktar,"+
            //    "ekstra_urun_mlzm_birim_ad,ekstra_urun_mlzm_ek_fiyat,stk_krt_ad as malzemeAd " +
            //    "from ekstra_urun_mlzm_tbl,stk_krt_tbl "+
            //    "where ekstra_urun_mlzm_mlzm_id=stk_krt_id and ekstra_urun_mlzm_stk_krt_id='" + stk_krt_id + "'";
            
            //SEÇİLEN ÜRÜN İÇİN+ZORUNLU OLMAYAN+BU İŞLEMDE GEÇERLİ OLAN+SÜREKLİ OLAN 
            //VEYA TARİH ARALIĞINA DAHİL OLAN EKSTRA MALZEMELER NELER??? (KAMPANYA OLAN VEYA OLMAYANLARIN TÜMÜ)
            sqlCmd.CommandText = "select ekstra_urun_mlzm_id,ekstra_urun_mlzm_mlzm_id,"+
                "ekstra_urun_mlzm_miktar,ekstra_urun_mlzm_birim_ad,ekstra_urun_mlzm_ek_fiyat,"+
                "stk_krt_ad as malzemeAd,ekstra_urun_mlzm_kampanya AS kampanya " +
                "from ekstra_urun_mlzm_tbl,stk_krt_tbl where ekstra_urun_mlzm_mlzm_id=stk_krt_id "+
                "and ekstra_urun_mlzm_stk_krt_id='"+stk_krt_id+"' and substring(ekstra_urun_mlzm_islem_tip,"+islemTip+",1)='1' "+
                "and ekstra_urun_mlzm_zorunlu='0' and (ekstra_urun_mlzm_sure_tip='0' "+
                "or '"+DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+"' between ekstra_urun_mlzm_tarih1 "+
                "and ekstra_urun_mlzm_tarih2) ORDER BY ekstra_urun_mlzm_kampanya desc";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                string kampanya = Dil.MetinCevir("HAYIR");
                if (dr["kampanya"].ToString() == "1")
                {
                    kampanya = Dil.MetinCevir("EVET");
                }
                double ekFiyatUrun = Convert.ToDouble(dr["ekstra_urun_mlzm_ek_fiyat"]);
                ListViewItem lvi = new ListViewItem(new string[]{

																		dr["ekstra_urun_mlzm_id"].ToString(),
																		dr["ekstra_urun_mlzm_mlzm_id"].ToString(),
                                                                        dr["malzemeAd"].ToString(),
                                                                        Convert.ToString(Convert.ToDouble(dr["ekstra_urun_mlzm_miktar"].ToString()).ToString("#,##0.#####")),
                                                                        dr["ekstra_urun_mlzm_birim_ad"].ToString(),                    
																		ekFiyatUrun.ToString("#,##0.#####"),																		
                                                                        kampanya,						
					}, -1);
                lvi.Tag = ekFiyatUrun;
                listMalzeme.Items.Add(lvi);
            }
            sqlCon.Close();
            MalzemeButonlariYenile();
        }

        private void urunEklenenMalzemeListeDoldur()
        {
            listMalzemeEklenen.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id,stk_krt_ad as malzemeAd," +
                "ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad,ekstra_mlzm_ekle_ek_fiyat,"+
                "ekstra_mlzm_ekle_kampanya as kampanya,ekstra_mlzm_ekle_zorunlu as zorunlu " +
                "from ekstra_mlzm_ekle_tbl,stk_krt_tbl " +
                "where ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id='" + stk_krt_id + "' " +
                "and ekstra_mlzm_ekle_sip_temp_id='" + sip_temp_id + "' order by ekstra_mlzm_ekle_kampanya desc";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                string kampanya = Dil.MetinCevir("HAYIR");
                if (dr["kampanya"].ToString() == "1")
                {
                    kampanya = Dil.MetinCevir("EVET");
                }
                double ekFiyatSatir = Convert.ToDouble(dr["ekstra_mlzm_ekle_ek_fiyat"]);
                ListViewItem lvi = new ListViewItem(new string[]{

																		dr["ekstra_mlzm_ekle_id"].ToString(),
																		dr["ekstra_mlzm_ekle_mlzm_id"].ToString(),
                                                                        dr["malzemeAd"].ToString(),
                                                                        Convert.ToString(Convert.ToDouble(dr["ekstra_mlzm_ekle_miktar"].ToString()).ToString("#,##0.#####")),
                                                                        dr["ekstra_mlzm_ekle_birim_ad"].ToString(),
																		ekFiyatSatir.ToString("#,##0.#####"),																		
                                                                        kampanya,
                                                                        dr["zorunlu"].ToString(),						
					}, -1);
                lvi.Tag = ekFiyatSatir;
                listMalzemeEklenen.Items.Add(lvi);
            }
            sqlCon.Close();
            MalzemeButonlariYenile();
            SolOzetAgaciYenile();
        }

        /// <summary>EKLE butonu ve dokunmatik akıştan ortak kullanım.</summary>
        private void MalzemeSecileniEkle(ListViewItem selectedItem)
        {
            if (selectedItem == null)
                return;
            string kampanya = "0";
            if (selectedItem.SubItems.Count > 6 && selectedItem.SubItems[6].Text == Dil.MetinCevir("EVET"))
                kampanya = "1";
            double eklenen = ListViewSatirTutari(selectedItem, 5);
            string fiyatSql = eklenen.ToString(CultureInfo.InvariantCulture);
            MalzemeTabloyaEkle(selectedItem.SubItems[1].Text, selectedItem.SubItems[3].Text, selectedItem.SubItems[4].Text, fiyatSql, kampanya);
            sipTempTutarUpdate(sip_temp_id, eklenen);
            SipDetayUpdate();
            if (kampanya == "1")
            {
                string sonId = baglanti.son_id("ekstra_mlzm_ekle_tbl", "ekstra_mlzm_ekle_id");
                baglanti.SipTempKmpTblInsert(sip_temp_id, frmAnaForm.adisyonNo, stk_krt_id, "2", selectedItem.SubItems[1].Text, selectedItem.SubItems[3].Text, fiyatSql, kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), sonId);
            }
            urunEklenenMalzemeListeDoldur();
            KampanyaDurumGuncelle();
        }

        /// <summary>listEklenen üzerinden ozellik_id ile eşleşen kayıt.</summary>
        private bool OzellikEkliMi(string ozellikId, out string ekstraEkleId)
        {
            ekstraEkleId = null;
            foreach (ListViewItem row in listEklenen.Items)
            {
                if (row.SubItems.Count > 1 && row.SubItems[1].Text == ozellikId)
                {
                    ekstraEkleId = row.SubItems[0].Text;
                    return true;
                }
            }
            return false;
        }

        /// <summary>listMalzemeEklenen üzerinden mlzm_id ile satır.</summary>
        private bool MalzemeEkliMi(string mlzmId, out ListViewItem eklenenSatir)
        {
            foreach (ListViewItem row in listMalzemeEklenen.Items)
            {
                if (row.SubItems.Count > 1 && row.SubItems[1].Text == mlzmId)
                {
                    eklenenSatir = row;
                    return true;
                }
            }
            eklenenSatir = null;
            return false;
        }

        private void MalzemeEklenenSatirdanCikar(ListViewItem ekRow)
        {
            if (ekRow == null)
                return;
            if (ekRow.SubItems.Count > 7 && ekRow.SubItems[7].Text == "1")
            {
                MessageBox.Show(Dil.MetinCevir("SECTIGINIZ_MALZEME_ZORUNLU_BIR_EKSTRA_MALZEMEDIR._SILEMEZSINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (!OzellikVeyaMalzemeCikarmaIzniVer())
                return;
            MalzemeTablodanCikar(ekRow.SubItems[0].Text);
            double cikan = (-1) * ListViewSatirTutari(ekRow, 5);
            sipTempTutarUpdate(sip_temp_id, cikan);
            SipDetayUpdate();
            baglanti.sqlCumlesiYolla("delete from sip_temp_kmp_tbl where sip_temp_kmp_baglanti_id='" + ekRow.SubItems[0].Text + "'");
            urunEklenenMalzemeListeDoldur();
            KampanyaDurumGuncelle();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            
    
        }

        /// <summary>Mutfağa gönderilmiş (sip_temp_durum=1) satırda ekstra özellik/malzeme çıkarılamaz.</summary>
        private bool OzellikVeyaMalzemeCikarmaIzniVer()
        {
            if (string.IsNullOrEmpty(sip_temp_id))
                return true;
            string d = baglanti.SqlSonucu("select sip_temp_durum from sip_temp_tbl where sip_temp_id='" + sip_temp_id + "'");
            if (d != "1")
                return true;
            MessageBox.Show(
                "Bu ürün mutfağa gönderilmiş; eklenen özellik ve ek malzemeler çıkarılamaz.",
                Dil.MetinCevir("UYARI"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }

        private void OzellikTabloyaEkle(string ozellikId)
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "insert into ekstra_ekle_tbl (ekstra_ekle_stk_krt_id," +
                "ekstra_ekle_ozellik_id,ekstra_ekle_sip_temp_id,ekstra_ekle_adisyon_no," +
                "ekstra_ekle_ek_kllnc_tnm_id,ekstra_ekle_ek_kayit_zaman) values ('"+stk_krt_id+"',"+
                "'"+ozellikId+"','"+sip_temp_id+"','"+frmAnaForm.adisyonNo+"',"+
                "'" + kullaniciId + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "')";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();
        }
        private void OzellikTablodanCikar(string id)
        {
            if (!OzellikVeyaMalzemeCikarmaIzniVer())
                return;
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "delete from ekstra_ekle_tbl where ekstra_ekle_id='" + id + "' ";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();
        }

        private void MalzemeTabloyaEkle(string malzemeId,string miktar,string birim, string fiyat,string kampanya)
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "insert into ekstra_mlzm_ekle_tbl (ekstra_mlzm_ekle_stk_krt_id," +
                "ekstra_mlzm_ekle_mlzm_id,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad,"+
                "ekstra_mlzm_ekle_ek_fiyat,ekstra_mlzm_ekle_sip_temp_id,ekstra_mlzm_ekle_adsyon_no," +
                "ekstra_mlzm_ekle_ek_kllnc_tnm_id,ekstra_mlzm_ekle_ek_kayit_zaman,ekstra_mlzm_ekle_kampanya) " +
                "values ('" + stk_krt_id + "'," +
                "'" + malzemeId + "','"+miktar+"','"+birim+"','" + fiyat + "','" + sip_temp_id + "','" + frmAnaForm.adisyonNo + "'," +
                "'" + kullaniciId + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','"+kampanya+"')";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();
        }

        private void MalzemeTablodanCikar(string id)
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "delete from ekstra_mlzm_ekle_tbl where ekstra_mlzm_ekle_id='" + id + "' ";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();
        }
        private void sipTempTutarUpdate(string sip_temp_id, double ekTutar)
        {
            try
            {
                string oncekiTutar = baglanti.SqlSonucu("select sip_temp_tutar from sip_temp_tbl " +
                    "where sip_temp_id='" + sip_temp_id + "'");
                double yeniTutar = Convert.ToDouble(oncekiTutar) + ekTutar;

                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "update sip_temp_tbl set sip_temp_tutar='" + yeniTutar.ToString() + "' " +
                    "where sip_temp_id='" + sip_temp_id + "'";
                if (sqlCmd.ExecuteNonQuery() < 1)
                {
                    MessageBox.Show(Dil.MetinCevir("KAYIT_ISLEMI_GERCEKLESMEDI"), Dil.MetinCevir("HATA : update sip_temp_tbl"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                sqlCon.Close();
            }
            catch
            {
                sqlCon.Close();
            }
        }
        private void SipDetayUpdate()
        {
            try
            {
                double toplam = 0;
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "select sum(sip_temp_tutar) as toplam from sip_temp_tbl " +
                    "where sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "' and sip_temp_alt_id='0' " +
                    "group by sip_temp_adisyon_no";
                SqlDataReader dr = sqlCmd.ExecuteReader();
                if (dr.Read())
                {
                    toplam = Convert.ToDouble(dr["toplam"].ToString());
                }
                sqlCon.Close();

                sqlCon.Open();
                sqlCmd.CommandText = "UPDATE sip_detay_tbl SET sip_detay_tutar='" + toplam + "' " +
                    "WHERE sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";

                if (sqlCmd.ExecuteNonQuery() < 1)
                {
                    MessageBox.Show(Dil.MetinCevir("KAYIT_ISLEMI_GERCEKLESMEDI"), "UYARI : update sip_detay_tbl", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }

                sqlCon.Close();
            }
            catch
            {

            }
        }

        private void btnCikar_Click(object sender, EventArgs e)
        {
    
        }

        private void btnMalzemeEkle_Click(object sender, EventArgs e)
        {
            if (listMalzeme.SelectedItems.Count > 0)
                MalzemeSecileniEkle(listMalzeme.SelectedItems[0]);
            else
                MessageBox.Show(Dil.MetinCevir("MALZEMELER_LISTESINDEN_EKLENECEK_MALZEMEYI_SECMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void KampanyaDurumGuncelle()
        {
            bool kampanyaVar = false;
            for (int s = 0; s < listMalzemeEklenen.Items.Count; s++)
            {
                if (listMalzemeEklenen.Items[s].SubItems[6].Text == Dil.MetinCevir("EVET"))
                {
                    kampanyaVar = true;
                    break;
                }
            }
            if (kampanyaVar == true)
            {
                baglanti.sqlCumlesiYolla("update sip_temp_tbl set sip_temp_kampanya='2' where sip_temp_id='" + sip_temp_id + "' and sip_temp_kampanya='0'");               
            }
            else
            {
                baglanti.sqlCumlesiYolla("update sip_temp_tbl set sip_temp_kampanya='0' where sip_temp_id='" + sip_temp_id + "' and sip_temp_kampanya='2'");  
            }
        }

        private void btnMalzemeCikar_Click(object sender, EventArgs e)
        {
            if (listMalzemeEklenen.SelectedItems.Count > 0)
                MalzemeEklenenSatirdanCikar(listMalzemeEklenen.SelectedItems[0]);
            else
                MessageBox.Show(Dil.MetinCevir("URUNE_EKLENEN_MALZEMELER_LISTESINDEN_CIKARILACAK_MALZEMEYI_SECMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void btnAciklamaEkle_Click(object sender, EventArgs e)
        {
            //baglanti.sqlCumlesiYolla("update sip_detay_tbl set sip_detay_ozellik_aciklama='" + txtAciklama.Text + "' " +
               // "where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'");
            baglanti.sqlCumlesiYolla("UPDATE sip_temp_tbl SET sip_temp_alt_ad='"+ txtAciklama.Text + "' WHERE sip_temp_id="+sip_temp_id);
            txtAciklama.Text = "";
        }

        private void btnKlavye_Click(object sender, EventArgs e)
        {
            frmAnaForm.ozellikekle = "";
            frmKlawye frm = new frmKlawye();
            frm.ShowDialog();


            if (frm.DialogResult == DialogResult.OK)
            {
                txtAciklama.Text = frmAnaForm.ozellikekle;
                frmAnaForm.ozellikekle = "";
            }

                //  Sabitler.StartOSK();
            }

        private void listOzellik_Click(object sender, EventArgs e)
        {

       
            if (listOzellik.SelectedItems.Count > 0)
            {
                OzellikTabloyaEkle(listOzellik.SelectedItems[0].SubItems[1].Text);
                //////double eklenen = Convert.ToDouble(listOzellik.SelectedItems[0].SubItems[3].Text);
                //////sipTempTutarUpdate(sip_temp_id, eklenen);
                //////SipDetayUpdate();
                urunEklenenListeDoldur();
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("EKSTRA_OZELLIKLER_LISTESINDEN_EKLENECEK_OZELLIGI_SECMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void listEklenen_Click(object sender, EventArgs e)
        {
            if (listEklenen.SelectedItems.Count > 0)
            {
                OzellikTablodanCikar(listEklenen.SelectedItems[0].SubItems[0].Text);
                //////double cikan = (-1) * (Convert.ToDouble(listEklenen.SelectedItems[0].SubItems[3].Text));
                //////sipTempTutarUpdate(sip_temp_id, cikan);
                //////SipDetayUpdate();
                urunEklenenListeDoldur();
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("URUNE_EKLENEN_OZELLIKLER_LISTESINDEN_CIKARILACAK_OZELLIGI_SECMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void txtAciklama_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAciklama_Leave(object sender, EventArgs e)
        {
            if (!_touchLayoutBuilt)
                return;
            try
            {
                string t = (txtAciklama.Text ?? "").Replace("'", "''");
                baglanti.sqlCumlesiYolla("UPDATE sip_temp_tbl SET sip_temp_alt_ad='" + t + "' WHERE sip_temp_id=" + sip_temp_id);
            }
            catch
            {
            }
        }

        #region Dokunmatik tam ekran yerleşim

        private void BuildTouchLayout()
        {
            if (_touchLayoutBuilt)
                return;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;
            _touchLayoutBuilt = true;

            SuspendLayout();

            if (lblTasarimBilgi != null)
                lblTasarimBilgi.Visible = false;

            MinimumSize = new Size(960, 640);
            MinimizeBox = false;
            MaximizeBox = false;
            FormBorderStyle = FormBorderStyle.FixedSingle;

            flowOzellik = new FlowLayoutPanel
            {
                AutoScroll = true,
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 8, 10, 10),
                WrapContents = true,
                BackColor = Color.White
            };
            flowMalzeme = new FlowLayoutPanel
            {
                AutoScroll = true,
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 8, 10, 10),
                WrapContents = true,
                BackColor = Color.White
            };

            groupBox1.SuspendLayout();
            groupBox1.Controls.Remove(listOzellik);
            groupBox1.Controls.Add(flowOzellik);
            groupBox1.ResumeLayout();

            groupBox4.SuspendLayout();
            groupBox4.Controls.Remove(listMalzeme);
            groupBox4.Controls.Add(flowMalzeme);
            groupBox4.ResumeLayout();

            listOzellik.Visible = false;
            listMalzeme.Visible = false;
            listOzellik.TabStop = false;
            listMalzeme.TabStop = false;

            var pnGizliEklenen = new Panel
            {
                Visible = false,
                Size = new Size(1, 1),
                Location = new Point(-5000, -5000),
                TabStop = false
            };
            groupBox2.Visible = false;
            groupBox5.Visible = false;
            pnGizliEklenen.Controls.Add(groupBox2);
            pnGizliEklenen.Controls.Add(groupBox5);

            groupOzellik.Controls.Remove(groupBox2);
            groupBox3.Controls.Remove(groupBox5);

            btnMalzemeEkle.Visible = false;
            btnMalzemeCikar.Visible = false;

            groupBox3.SuspendLayout();
            if (groupBox4.Parent != null)
                groupBox4.Parent.Controls.Remove(groupBox4);
            if (btnMalzemeEkle.Parent == groupBox3)
                groupBox3.Controls.Remove(btnMalzemeEkle);
            if (btnMalzemeCikar.Parent == groupBox3)
                groupBox3.Controls.Remove(btnMalzemeCikar);
            pnGizliEklenen.Controls.Add(btnMalzemeEkle);
            pnGizliEklenen.Controls.Add(btnMalzemeCikar);
            for (int i = groupBox3.Controls.Count - 1; i >= 0; i--)
            {
                Control c = groupBox3.Controls[i];
                groupBox3.Controls.RemoveAt(i);
                c.Dispose();
            }
            groupBox4.Dock = DockStyle.Fill;
            groupBox3.Controls.Add(groupBox4);
            groupBox3.ResumeLayout();

            groupOzellik.SuspendLayout();
            if (groupBox1.Parent != null)
                groupBox1.Parent.Controls.Remove(groupBox1);
            for (int i = groupOzellik.Controls.Count - 1; i >= 0; i--)
            {
                Control c = groupOzellik.Controls[i];
                groupOzellik.Controls.RemoveAt(i);
                c.Dispose();
            }
            groupBox1.Dock = DockStyle.Fill;
            groupOzellik.Controls.Add(groupBox1);
            groupOzellik.ResumeLayout();

            groupBox3.Text = "EKSTRA MALZEME EKLEME (ücretli)";
            groupOzellik.Text = "EKSTRA ÖZELLİK EKLEME (ücretsiz)";
            groupBox4.Text = "Seçilebilir malzemeler";

            lblUrunAd.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            lblUrunAd.TextAlign = ContentAlignment.MiddleCenter;
            lblUrunAd.BackColor = Color.FromArgb(226, 235, 248);
            lblUrunAd.BorderStyle = BorderStyle.FixedSingle;
            lblUrunAd.AutoSize = false;

            listEklenen.Font = new Font("Segoe UI", 11.25f, FontStyle.Regular);
            listMalzemeEklenen.Font = new Font("Segoe UI", 11.25f, FontStyle.Regular);
            listEklenen.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listMalzemeEklenen.HeaderStyle = ColumnHeaderStyle.Nonclickable;

            var tlpSol = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(4)
            };
            // Ürün adı + «Normal satış» satırı kesilmesin: üst blok yüksekliği yeterli olmalı
            tlpSol.RowStyles.Add(new RowStyle(SizeType.Absolute, 204f));
            tlpSol.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            tlpSol.RowStyles.Add(new RowStyle(SizeType.Absolute, 46f));

            var tlpUrunBas = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(0)
            };
            tlpUrunBas.RowStyles.Add(new RowStyle(SizeType.Percent, 52f));
            tlpUrunBas.RowStyles.Add(new RowStyle(SizeType.Percent, 48f));

            lblUrunAd.Dock = DockStyle.Fill;
            lblUrunAd.Padding = new Padding(10, 12, 10, 8);
            _lblUrunTabanFiyat = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 11.25f, FontStyle.Regular),
                BackColor = Color.FromArgb(226, 235, 248),
                ForeColor = Color.FromArgb(35, 70, 110),
                Padding = new Padding(8, 6, 8, 14),
                Text = "Normal satış: —"
            };
            tlpUrunBas.Controls.Add(lblUrunAd, 0, 0);
            tlpUrunBas.Controls.Add(_lblUrunTabanFiyat, 0, 1);

            _treeOzet = new TreeView
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5f),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ShowLines = true,
                ShowRootLines = true,
                HideSelection = false,
                FullRowSelect = true,
                Indent = 20
            };

            _lblGenelToplam = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                BackColor = Color.FromArgb(218, 228, 242),
                ForeColor = Color.FromArgb(18, 45, 85),
                Padding = new Padding(6),
                Text = "Toplam: —"
            };

            tlpSol.Controls.Add(tlpUrunBas, 0, 0);
            tlpSol.Controls.Add(_treeOzet, 0, 1);
            tlpSol.Controls.Add(_lblGenelToplam, 0, 2);

            groupBox6.Text = "Not / sipariş açıklaması";
            groupBox6.Dock = DockStyle.Fill;
            var pnNot = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 104,
                BackColor = Color.FromArgb(242, 244, 248),
                Padding = new Padding(8, 4, 8, 6)
            };
            pnNot.Controls.Add(groupBox6);

            var tlpSag = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                Padding = new Padding(4)
            };
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Percent, 60f));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Percent, 40f));

            groupBox3.Dock = DockStyle.Fill;
            groupOzellik.Dock = DockStyle.Fill;
            tlpSag.Controls.Add(groupBox3, 0, 0);
            tlpSag.Controls.Add(groupOzellik, 0, 1);

            // SplitContainer yerine TableLayoutPanel: liste güncellenince SplitterDistance hatası oluşmaz
            var tlpAna = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0),
                BackColor = Color.FromArgb(242, 244, 248)
            };
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38f));
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62f));
            tlpSol.Dock = DockStyle.Fill;
            tlpSag.Dock = DockStyle.Fill;
            tlpAna.Controls.Add(tlpSol, 0, 0);
            tlpAna.Controls.Add(tlpSag, 1, 0);

            Controls.Remove(btnKlavye);
            Controls.Remove(groupBox6);
            Controls.Remove(groupBox3);
            Controls.Remove(groupOzellik);
            Controls.Remove(lblUrunAd);
            Controls.Remove(btnKapat);

            var pnAlt = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 92,
                Padding = new Padding(8, 6, 8, 8),
                BackColor = Color.FromArgb(236, 239, 244)
            };
            var flpBtn = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false
            };
            btnKapat.Size = new Size(168, 68);
            btnKlavye.Size = new Size(168, 68);
            btnKapat.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            btnKlavye.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            btnKapat.Margin = new Padding(8, 4, 0, 4);
            btnKlavye.Margin = new Padding(8, 4, 0, 4);
            flpBtn.Controls.Add(btnKapat);
            flpBtn.Controls.Add(btnKlavye);
            pnAlt.Controls.Add(flpBtn);

            Controls.Add(listOzellik);
            Controls.Add(listMalzeme);
            Controls.Add(pnGizliEklenen);
            Controls.Add(tlpAna);
            Controls.Add(pnNot);
            Controls.Add(pnAlt);
            btnAciklamaEkle.Visible = false;
            txtAciklama.Dock = DockStyle.Fill;
            txtAciklama.BringToFront();
            txtAciklama.Leave += txtAciklama_Leave;
            listOzellik.SetBounds(0, 0, 1, 1);
            listMalzeme.SetBounds(0, 0, 1, 1);

            ResumeLayout(true);
            PerformLayout();
        }

        private static Button CreateFlowButton(string text, int minW, int minH, Color back, Color fore, Color border)
        {
            var b = new Button
            {
                Text = text,
                AutoSize = false,
                MinimumSize = new Size(minW, minH),
                MaximumSize = new Size(420, 120),
                Size = new Size(minW, minH),
                Margin = new Padding(6),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11.25f, FontStyle.Bold),
                BackColor = back,
                ForeColor = fore,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderColor = border;
            return b;
        }

        private static readonly Color FlowRenkNormalZemin = Color.FromArgb(236, 236, 240);
        private static readonly Color FlowRenkNormalYazi = Color.FromArgb(45, 45, 52);
        private static readonly Color FlowRenkNormalKenar = Color.FromArgb(190, 192, 200);
        private static readonly Color FlowRenkEkliZemin = Color.FromArgb(200, 55, 55);
        private static readonly Color FlowRenkEkliYazi = Color.White;
        private static readonly Color FlowRenkEkliKenar = Color.FromArgb(150, 35, 35);

        private void OzellikButonlariYenile()
        {
            if (flowOzellik == null)
                return;
            flowOzellik.SuspendLayout();
            flowOzellik.Controls.Clear();
            foreach (ListViewItem it in listOzellik.Items)
            {
                string ozId = it.SubItems.Count > 1 ? it.SubItems[1].Text : "";
                bool ekli = OzellikEkliMi(ozId, out _);
                string ad = it.SubItems.Count > 2 ? it.SubItems[2].Text : it.Text;
                Color z = ekli ? FlowRenkEkliZemin : FlowRenkNormalZemin;
                Color y = ekli ? FlowRenkEkliYazi : FlowRenkNormalYazi;
                Color k = ekli ? FlowRenkEkliKenar : FlowRenkNormalKenar;
                var btn = CreateFlowButton(ad, 220, 56, z, y, k);
                btn.Tag = it;
                btn.Click += OzellikFlowButton_Click;
                flowOzellik.Controls.Add(btn);
            }
            flowOzellik.ResumeLayout();
        }

        private void OzellikFlowButton_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            var it = btn != null ? btn.Tag as ListViewItem : null;
            if (it == null)
                return;
            string ozId = it.SubItems.Count > 1 ? it.SubItems[1].Text : "";
            if (OzellikEkliMi(ozId, out string eid))
                OzellikTablodanCikar(eid);
            else
                OzellikTabloyaEkle(ozId);
            urunEklenenListeDoldur();
        }

        private void MalzemeButonlariYenile()
        {
            if (flowMalzeme == null)
                return;
            flowMalzeme.SuspendLayout();
            flowMalzeme.Controls.Clear();
            foreach (ListViewItem it in listMalzeme.Items)
            {
                string mlzmId = it.SubItems.Count > 1 ? it.SubItems[1].Text : "";
                bool ekli = MalzemeEkliMi(mlzmId, out _);
                string ad = it.SubItems.Count > 2 ? it.SubItems[2].Text : "";
                string fiyat = it.SubItems.Count > 5 ? it.SubItems[5].Text : "";
                string txt = string.IsNullOrEmpty(fiyat) ? ad : ad + "\r\n" + fiyat;
                Color z = ekli ? FlowRenkEkliZemin : FlowRenkNormalZemin;
                Color y = ekli ? FlowRenkEkliYazi : FlowRenkNormalYazi;
                Color k = ekli ? FlowRenkEkliKenar : FlowRenkNormalKenar;
                var btn = CreateFlowButton(txt, 260, 72, z, y, k);
                btn.Tag = it;
                btn.Click += MalzemeFlowButton_Click;
                flowMalzeme.Controls.Add(btn);
            }
            flowMalzeme.ResumeLayout();
        }

        private void MalzemeFlowButton_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            var it = btn != null ? btn.Tag as ListViewItem : null;
            if (it == null)
                return;
            string mlzmId = it.SubItems.Count > 1 ? it.SubItems[1].Text : "";
            if (MalzemeEkliMi(mlzmId, out ListViewItem ekRow))
                MalzemeEklenenSatirdanCikar(ekRow);
            else
                MalzemeSecileniEkle(it);
        }

        #endregion
    }
}
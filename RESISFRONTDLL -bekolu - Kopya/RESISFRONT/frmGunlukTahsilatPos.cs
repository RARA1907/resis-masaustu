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
    public partial class frmGunlukTahsilatPos : Form
    {
        public frmGunlukTahsilatPos()
        {
            InitializeComponent();
        }

        private void frmGunlukTahsilat_Load(object sender, EventArgs e)
        {
            
            
                
            
            
            
            
            
            
          //  Kutuphane.TumKontrolleriOtomatikCevir(this.Controls);

            cmbOdemeSekli.Items.Clear();
            cmbOdemeSekli.Items.AddRange(new object[] {
            Dil.MetinCevir("TÜMÜ"),
            Dil.MetinCevir("ÖDENMEZ"),
            Dil.MetinCevir("NAKİT"),
            Dil.MetinCevir("KREDİ KARTI"),
            Dil.MetinCevir("YEMEK ÇEKİ"),
            Dil.MetinCevir("AÇIK HESAP")});

            cmbIslemTip.Items.Clear();
            cmbIslemTip.Items.AddRange(new object[] {
            Dil.MetinCevir("TÜMÜ"),
            Dil.MetinCevir("MASA SİPARİŞ"),
            Dil.MetinCevir("HIZLI SATIŞ"),
            Dil.MetinCevir("PAKET SERVİS")});

         //   label7.Text = Sabitler.FIRMA_KAT + " " + Dil.MetinCevir("ADI");
            this.WindowState = FormWindowState.Normal;

            sqlCon.ConnectionString = baglanti.adres2();

            cmbIslemTip.SelectedIndex=0;
            cmbOdemeSekli.SelectedIndex = 0;
            dtpSaat1.Text = "00:00:01";

            #region KASİYER
            DataTable kasiyerTbl = new DataTable();
            kasiyerTbl.Columns.Add("id");
            kasiyerTbl.Columns.Add("ad");

            sqlCmd.CommandText = "select kullanici_id as id,(kullanici_kod+' - '+kullanici_ad) as ad " +
                "from kullanici where kullanici_durum='1' and kullanici_tur='2'";
            DataRow satir = kasiyerTbl.NewRow();
            satir[0] = "0";
            satir[1] = Dil.MetinCevir("TUMU");
            kasiyerTbl.Rows.Add(satir);
            sqlAdp.Fill(kasiyerTbl);

            cmbKasiyer.DataSource = kasiyerTbl;
            cmbKasiyer.DisplayMember = "ad";
            cmbKasiyer.ValueMember = "id";
            cmbKasiyer.SelectedIndex = 0;
            #endregion

            #region KURYE
            DataTable kuryeTbl = new DataTable();
            kuryeTbl.Columns.Add("id");
            kuryeTbl.Columns.Add("ad");

            sqlCmd.CommandText = "select kullanici_id as id,(kullanici_kod+' - '+kullanici_ad) as ad " +
                "from kullanici where kullanici_durum='1' and kullanici_tur='3'";
            satir = kuryeTbl.NewRow();
            satir[0] = "0";
            satir[1] = Dil.MetinCevir("TUMU");
            kuryeTbl.Rows.Add(satir);
            sqlAdp.Fill(kuryeTbl);

            cmbKurye.DataSource = kuryeTbl;
            cmbKurye.DisplayMember = "ad";
            cmbKurye.ValueMember = "id";
            cmbKurye.SelectedIndex = 0;
            #endregion
            cmbTarihSec.Items.Add(Dil.MetinCevir("Açılış ve Kapanış Tarihine Göre"));
            cmbTarihSec.Items.Add(Dil.MetinCevir("Açılış Tarihine Göre Saatlik"));
            cmbTarihSec.Items.Add(Dil.MetinCevir("Kapanış Tarihine Göre Saatlik"));
            cmbTarihSec.Items.Add(Dil.MetinCevir("Açılış Tarihine Göre Günlük"));
            cmbTarihSec.Items.Add(Dil.MetinCevir("Kapanış Tarihine Göre Günlük"));
            cmbTarihSec.Items.Add(Dil.MetinCevir("Tarihleri Kapanış Tarihi Olarak Kullan"));
            cmbTarihSec.Text = Dil.MetinCevir("Tarihleri Kapanış Tarihi Olarak Kullan");
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRaporla_Click(object sender, EventArgs e)
        {
            string acilisTarih = dtpTarih1.Value.ToString("yyyy-MM-dd") + " " + dtpSaat1.Value.ToString("HH:mm:ss");
            string kapanisTarih = dtpTarih2.Value.ToString("yyyy-MM-dd") + " " + dtpSaat2.Value.ToString("HH:mm:ss");
            string detaytarih = "";
            string tar3 = "";
            string tar4 = "";
            string saatacilisson = dtpSaat1.Value.ToString("HH:59:59");
            string saatkapanisson = dtpSaat2.Value.ToString("HH:59:59");
            string saatacilissongun = dtpSaat1.Value.AddHours(-1).ToString("HH:mm:ss");
            string saatkapanissongun = dtpSaat2.Value.AddHours(-1).ToString("HH:mm:ss");
            string acilis = "";
            string kapanis = "";
            tar3 = dtpTarih1.Value.ToString("yyyy-MM-dd") + " " + saatacilisson;
            tar4 = dtpTarih2.Value.ToString("yyyy-MM-dd") + " " + saatkapanisson;
            
            if (cmbTarihSec.Text == Dil.MetinCevir("Açılış ve Kapanış Tarihine Göre"))
            {
                detaytarih = "and '" + acilisTarih + "'<=sip_detay_acilis_tarih and '" + kapanisTarih + "'>=sip_detay_kapanis_tarih";
                acilis = acilisTarih;
                kapanis = kapanisTarih;
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Açılış Tarihine Göre Saatlik"))
            {
                detaytarih = "and (sip_detay_acilis_tarih between '" + acilisTarih + "' and '" + tar3 + "')";
                acilis = acilisTarih;
                kapanis = tar3;
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Kapanış Tarihine Göre Saatlik"))
            {
                detaytarih = "and (sip_detay_kapanis_tarih between '" + kapanisTarih + "' and '" + tar4 + "')";
                acilis = acilisTarih;
                kapanis = tar4;
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Açılış Tarihine Göre Günlük"))
            {
                detaytarih = "and (sip_detay_acilis_tarih between '" + acilisTarih + "' and GETDATE())";
                acilis = acilisTarih;
                kapanis = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Kapanış Tarihine Göre Günlük"))
            {
                detaytarih = "and (sip_detay_kapanis_tarih between '" + kapanisTarih + "' and '"+tar4+"')";// GETDATE())";
                acilis = acilisTarih;
                kapanis = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Tarihleri Kapanış Tarihi Olarak Kullan"))
            {
                detaytarih = "and (sip_detay_kapanis_tarih between '" + acilisTarih + "' and '" + kapanisTarih + "')";
                acilis = acilisTarih;
                kapanis = kapanisTarih;
               
            }

            string prmTarih = string.Format(Dil.MetinCevir("{0} İLE {1} TARİHLERİ ARASI"), acilis, kapanis);

            string islemTip = "";
            string prmIslemTip = Dil.MetinCevir("İŞLEM TİPİ : TÜMÜ");
             if (cmbIslemTip.SelectedIndex > 0)
            {
                int secilen = cmbIslemTip.SelectedIndex - 1;
                islemTip = " and sip_detay_hesap_tipi='" + secilen.ToString() + "' ";
                prmIslemTip = Dil.MetinCevir("İŞLEM TİPİ : TÜMÜ") + " " + cmbIslemTip.Text;
            }

            string odemeTip = "";
            string prmOdemeTip = Dil.MetinCevir("ÖDEME ŞEKLİ : TÜMÜ");
            if (cmbOdemeSekli.SelectedIndex > 0)
            {
                int secilen = cmbOdemeSekli.SelectedIndex - 1;
                odemeTip = " and odeme_tip='" + secilen.ToString() + "' ";
                prmOdemeTip = Dil.MetinCevir("ÖDEME ŞEKLİ :") + " " + cmbOdemeSekli.Text;
            }

            string kasiyer = "";
            string prmKasiyer = Dil.MetinCevir("KASİYER : TÜMÜ");
            if (cmbKasiyer.SelectedIndex > 0)
            {
                kasiyer = " and odeme_ek_kllnc_tnm_id='" + cmbKasiyer.SelectedValue.ToString() + "' ";
                prmKasiyer = Dil.MetinCevir("KASİYER :") + " " + cmbKasiyer.Text;
            }
            string kat = "";
            if (txtkatAdi.Text.Length>0)
            {
                kat = " and UPPER(tbl_kat_ad) like '" + txtkatAdi.Text.ToUpper() + "%'";
            }
            else
            {
                kat = "";
            }
            string kurye = "";
            string prmKurye = "";
            if (cmbIslemTip.SelectedIndex == 3)
            {
                prmKurye = Dil.MetinCevir("KURYE : TÜMÜ");
                if (cmbKurye.SelectedIndex > 0)
                {
                    kurye = " and sip_detay_kurye_id='" + cmbKurye.SelectedValue.ToString() + "' ";
                    prmKurye = Dil.MetinCevir("KURYE :") + " "  + cmbKurye.Text;
                }
            }
            ////////string masa="";
            ////////if (chkHizli.Checked==true)
            ////////{
            ////////    masa = " and masa_ad not like 'HIZLI SATIŞ'";
            ////////}
            ////////string masa2 = "";
            ////////if (chkPaket.Checked==true)
            ////////{
            ////////    masa2 = " and masa_ad not like 'PAKET'";
            ////////}
            sqlCon.Close();
            sqlCon.Open();
            //sqlCmd.CommandText = "select sip_detay_id as id,sip_detay_adisyon_no as adisyonNo," +
            //    "sip_detay_acilis_tarih as acilisTarih,sip_detay_kapanis_tarih as kapanisTarih," +
            //    "sip_detay_tutar as sipTutar,sip_detay_indirim_tutar as indTutar,odeme_tutar as odemeTutar," +
            //    "odeme_tip as odemeTip,masa_ad as masa,kullanici_ad as garson," +
            //    "sip_detay_hesap_tipi as islemTip,sip_detay_kurye_id as kurye_id " +
            //    "from sip_detay_tbl,odeme_tbl,masa_tbl,kullanici " +
            //    "where sip_detay_masa_durum='1' and sip_detay_adisyon_no=odeme_adisyon_no " +
            //    "and sip_detay_masa_id=masa_id " +
            //    "and odeme_ek_kllnc_tnm_id=kullanici_id " +
            //    "and ('" + acilisTarih + "'<=sip_detay_acilis_tarih and '" + kapanisTarih + "'>=sip_detay_kapanis_tarih) " +
            //    islemTip + odemeTip + kasiyer + kurye;


            string gidertoplami;
            sqlCmd.CommandText = "SELECT SUM(kasa_hrkt_tutar*1) AS EXPR1 FROM kasa_hrkt_tbl WHERE (kasa_hrkt_durum = 'A')" +

                    "and kasa_hrkt_tarih between @tarih1 and @tarih2  GROUP BY kasa_hrkt_durum";

            sqlCmd.Parameters.Clear();
            //				komutIslem.Parameters.Add("@kasa_tnm_adi",SqlDbType.VarChar).Value=txtKasaAdi.Text+"%";
            sqlCmd.Parameters.Add("@tarih1", SqlDbType.VarChar).Value = dtpTarih1.Value.ToString("yyyy-MM-dd") + " " + dtpSaat1.Value.ToString("HH:mm:ss");
            sqlCmd.Parameters.Add("@tarih2", SqlDbType.VarChar).Value = dtpTarih2.Value.ToString("yyyy-MM-dd") + " " + dtpSaat2.Value.ToString("HH:mm:ss");

          //  + " " + saatacilisson;
           // tar4 = dtpTarih2.Value.ToString("yyyy-MM-dd") + " " + saatkapanisson;

            SqlDataReader sqlreader = sqlCmd.ExecuteReader();
            if (sqlreader.Read())
            {
                gidertoplami = sqlreader[0].ToString();

            }
            else
            {
                gidertoplami = "0";
            }

           // gidertoplami = gidertoplami.Replace(".", ",");
            sqlreader.Close();
            sqlreader.Dispose();

            string nakittahsilat = "0";

            sqlCon.Close();

            sqlCon.Open();
            sqlCmd.CommandText = "SELECT " +
                    " sum(nkt_thslt_tutar * 1) as nkt_thslt_tutar" +
                    " FROM  nkt_thslt_tbl "+
                    " where  nkt_thslt_tur  = '0' AND	nkt_thslt_thsl_tar  between @tarih1 and @tarih2   group by nkt_thslt_tur";

            sqlCmd.Parameters.Clear();
            //				komutIslem.Parameters.Add("@kasa_tnm_adi",SqlDbType.VarChar).Value=txtKasaAdi.Text+"%";
            sqlCmd.Parameters.Add("@tarih1", SqlDbType.VarChar).Value = dtpTarih1.Value.ToString("yyyy-MM-dd") + " " + dtpSaat1.Value.ToString("HH:mm:ss");
            sqlCmd.Parameters.Add("@tarih2", SqlDbType.VarChar).Value = dtpTarih2.Value.ToString("yyyy-MM-dd") + " " + dtpSaat2.Value.ToString("HH:mm:ss");
            //sqlCmd.Parameters.Add("@tarih3", SqlDbType.VarChar).Value =  dtpSaat1.Value.ToString("HH:mm:ss");
            //sqlCmd.Parameters.Add("@tarih4", SqlDbType.VarChar).Value = dtpSaat2.Value.ToString("HH:mm:ss");
            SqlDataReader sqlreadergelir = sqlCmd.ExecuteReader();
            if (sqlreadergelir.Read())
            {
                nakittahsilat = sqlreadergelir[0].ToString();

            }
            else
            {
                nakittahsilat = "0";
            }

            // gidertoplami = gidertoplami.Replace(".", ",");
            sqlreader.Close();
            sqlreader.Dispose();



            sqlCon.Close();
            sqlCon.Open();


            sqlCmd.CommandText = "select sip_detay_id as id,sip_detay_adisyon_no as adisyonNo," +
                "sip_detay_acilis_tarih as acilisTarih,sip_detay_kapanis_tarih as kapanisTarih," +
                "sip_detay_tutar as sipTutar,sip_detay_indirim_tutar as indTutar,odeme_tutar as odemeTutar," +
                "odeme_tip as odemeTip,masa_ad as masa,kullanici_ad as garson," +
                "sip_detay_hesap_tipi as islemTip,sip_detay_kurye_id as kurye_id,tbl_kat_ad,(odeme_tutar+sip_detay_indirim_tutar)as odemeham " +
                "from sip_detay_tbl,odeme_tbl " +
                "left join kullanici on odeme_ek_kllnc_tnm_id=kullanici_id " +
                ",masa_tbl " +
                " left join tbl_kat_tanim on tbl_kat_id=masa_kat_id " +
                "where sip_detay_masa_durum='1' and sip_detay_adisyon_no=odeme_adisyon_no " +
                "and sip_detay_masa_id=masa_id " +
                //"and odeme_ek_kllnc_tnm_id=kullanici_id " +
                ""+detaytarih+"" +
                islemTip + odemeTip + kasiyer + kurye + kat + " order by sip_detay_adisyon_no";// +masa + masa2;
            raporTbl.Clear();
            sqlAdp.Fill(raporTbl);
            sqlCon.Close();

            for (int s = 0; s < raporTbl.Rows.Count; s++)
            {
                if (raporTbl.Rows[s]["acilisTarih"].ToString() != "")
                {
                    raporTbl.Rows[s]["acilisTarih"] = Convert.ToDateTime(raporTbl.Rows[s]["acilisTarih"]).ToString("dd.MM.yyyy HH:mm:ss");
                }
                if (raporTbl.Rows[s]["kapanisTarih"].ToString() != "")
                {
                    raporTbl.Rows[s]["kapanisTarih"] = Convert.ToDateTime(raporTbl.Rows[s]["kapanisTarih"]).ToString("dd.MM.yyyy HH:mm:ss");
                }
                if (raporTbl.Rows[s]["islemTip"].ToString() == "2")//PAKET İSE KURYE YAZ
                {
                    raporTbl.Rows[s]["masa"] = Dil.MetinCevir("KURYE:") + baglanti.SqlSonucu("select kullanici_ad " +
                        "from kullanici where kullanici_id='" + raporTbl.Rows[s]["kurye_id"].ToString() + "' ");
                }
                else
                {
                    //raporTbl.Rows[s]["masa"] = Dil.MetinCevir("MASA:") + raporTbl.Rows[s]["masa"].ToString();
                    if (frmAnaForm.konfeksiyon == "1")
                    {
                        raporTbl.Rows[s]["masa"] = Dil.MetinCevir("İŞLEM:") + raporTbl.Rows[s]["masa"].ToString();
                    }
                    else
                    {
                        raporTbl.Rows[s]["masa"] = Dil.MetinCevir("MASA:") + raporTbl.Rows[s]["masa"].ToString();
                    }
                }

                if (raporTbl.Rows[s]["islemTip"].ToString() == "0")
                    raporTbl.Rows[s]["islemTip"] = Dil.MetinCevir("MASA SİPARİŞ");
                else if (raporTbl.Rows[s]["islemTip"].ToString() == "1")
                    raporTbl.Rows[s]["islemTip"] = Dil.MetinCevir("HIZLI SATIŞ");
                else if (raporTbl.Rows[s]["islemTip"].ToString() == "2")
                    raporTbl.Rows[s]["islemTip"] = Dil.MetinCevir("PAKET SERVİS");
            }
            if (raporTbl.Rows.Count > 0)
            {
                dsRapor.WriteXml("C:/ResisRaporlar/gunlukTahsilat.xml", XmlWriteMode.WriteSchema);

                rptGunlukTahsilatPos rpt = new rptGunlukTahsilatPos();

                frmRapgor frm = new frmRapgor();
                frm.crystalReportViewer1.ReportSource = rpt;
               // frm.raporGoruntu.Zoom(85);
                rpt.SetParameterValue("prmTarih", prmTarih);
                rpt.SetParameterValue("prmIslemTip", prmIslemTip);
                rpt.SetParameterValue("prmOdemeTip", prmOdemeTip);
                rpt.SetParameterValue("prmKasiyer", prmKasiyer);
                rpt.SetParameterValue("prmKurye", prmKurye);
                rpt.SetParameterValue("prmKurye", prmKurye);
                rpt.SetParameterValue("gidertop", gidertoplami);
                rpt.SetParameterValue("prm_nakittaksilat", nakittahsilat);
                frm.Show();
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("ARANILAN_KOSULLARDA_KAYIT_BULUNAMADI."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if ((keyData & Keys.KeyCode) == Keys.F1)
            {
                btnRaporla_Click(null, null);
                return true;
            }

            if ((keyData & Keys.KeyCode) == Keys.Escape)
            {
                btnKapat_Click(null, null);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void frmGunlukTahsilat_FormClosing(object sender, FormClosingEventArgs e)
        {
            //baglanti.FormKapat(e, this);
        }

        private void cmbIslemTip_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbIslemTip.SelectedIndex == 3)
            {
                pnKurye.Visible = true;
            }
            else
            {
                pnKurye.Visible = false;
            }
        }



        public void btnRaporla_Click()
        {
            if (chkIndirim.Checked == true)
            {
                sqlCon.Close();
                sqlCon.ConnectionString = baglanti.adres2();
                string acilisTarih = dtpTarih1.Value.ToString("yyyy-MM-dd") + " " + "00:00:01";
                string kapanisTarih = dtpTarih2.Value.ToString("yyyy-MM-dd") + " " + dtpSaat2.Value.ToString("HH:mm:ss");

                string prmTarih = string.Format(Dil.MetinCevir("{0} İLE {1} TARİHLERİ ARASI"), dtpTarih1.Value.ToString("dd-MM-yyyy") + " " + dtpSaat1.Value.ToString("HH:mm:ss"), dtpTarih2.Value.ToString("dd-MM-yyyy") + " " + dtpSaat2.Value.ToString("HH:mm:ss"));

                string islemTip = "";
                string prmIslemTip = Dil.MetinCevir("İŞLEM TİPİ : TÜMÜ");
                if (cmbIslemTip.SelectedIndex > 0)
                {
                    int secilen = cmbIslemTip.SelectedIndex - 1;
                    islemTip = " and sip_detay_hesap_tipi='" + secilen.ToString() + "' ";
                    prmIslemTip = Dil.MetinCevir("İŞLEM TİPİ :") + " " + cmbIslemTip.Text;
                }

                string odemeTip = "";
                string prmOdemeTip = "ÖDEME ŞEKLİ : TÜMÜ";
                if (cmbOdemeSekli.SelectedIndex > 0)
                {
                    int secilen = cmbOdemeSekli.SelectedIndex - 1;
                    odemeTip = " and odeme_tip='" + secilen.ToString() + "' ";
                    prmOdemeTip = Dil.MetinCevir("ÖDEME ŞEKLİ :") + " " + cmbOdemeSekli.Text;
                }

                string kasiyer = "";
                string prmKasiyer = Dil.MetinCevir("KASİYER : TÜMÜ");
                if (cmbKasiyer.SelectedIndex > 0)
                {
                    kasiyer = " and odeme_ek_kllnc_tnm_id='" + cmbKasiyer.SelectedValue.ToString() + "' ";
                    prmKasiyer = Dil.MetinCevir("KASİYER :") + " " + cmbKasiyer.Text;
                }

                string kurye = "";
                string prmKurye = "";
                if (cmbIslemTip.SelectedIndex == 3)
                {
                    prmKurye = Dil.MetinCevir("KURYE : TÜMÜ");
                    if (cmbKurye.SelectedIndex > 0)
                    {
                        kurye = " and sip_detay_kurye_id='" + cmbKurye.SelectedValue.ToString() + "' ";
                        prmKurye = Dil.MetinCevir("KURYE :") + " " + cmbKurye.Text;
                    }
                }

                sqlCon.Close();
                sqlCon.Open();
                //sqlCmd.CommandText = "select sip_detay_id as id,sip_detay_adisyon_no as adisyonNo," +
                //    "sip_detay_acilis_tarih as acilisTarih,sip_detay_kapanis_tarih as kapanisTarih," +
                //    "sip_detay_tutar as sipTutar,sip_detay_indirim_tutar as indTutar,odeme_tutar as odemeTutar," +
                //    "odeme_tip as odemeTip,masa_ad as masa,kullanici_ad as garson," +
                //    "sip_detay_hesap_tipi as islemTip,sip_detay_kurye_id as kurye_id " +
                //    "from sip_detay_tbl,odeme_tbl,masa_tbl,kullanici " +
                //    "where sip_detay_masa_durum='1' and sip_detay_adisyon_no=odeme_adisyon_no " +
                //    "and sip_detay_masa_id=masa_id " +
                //    "and odeme_ek_kllnc_tnm_id=kullanici_id " +
                //    "and ('" + acilisTarih + "'<=sip_detay_acilis_tarih and '" + kapanisTarih + "'>=sip_detay_kapanis_tarih) " +
                //    islemTip + odemeTip + kasiyer + kurye;
                sqlCmd.CommandText = "select sip_detay_id as id,sip_detay_adisyon_no as adisyonNo," +
                    "sip_detay_acilis_tarih as acilisTarih,sip_detay_kapanis_tarih as kapanisTarih," +
                    "sip_detay_tutar as sipTutar,sip_detay_indirim_tutar as indTutar,odeme_tutar as odemeTutar," +
                    "odeme_tip as odemeTip,masa_ad as masa,kullanici_ad as garson," +
                    "sip_detay_hesap_tipi as islemTip,sip_detay_kurye_id as kurye_id " +
                    "from sip_detay_tbl,odeme_tbl " +
                    "left join kullanici on odeme_ek_kllnc_tnm_id=kullanici_id " +
                    ",masa_tbl " +
                    "where sip_detay_masa_durum='1' and sip_detay_adisyon_no=odeme_adisyon_no " +
                    "and sip_detay_masa_id=masa_id " +
                    //"and odeme_ek_kllnc_tnm_id=kullanici_id " +
                    "and ('" + acilisTarih + "'<=sip_detay_acilis_tarih and '" + kapanisTarih + "'>=sip_detay_kapanis_tarih) " +
                    islemTip + odemeTip + kasiyer + kurye;
                raporTbl.Clear();
                sqlAdp.Fill(raporTbl);
                sqlCon.Close();

                for (int s = 0; s < raporTbl.Rows.Count; s++)
                {
                    if (raporTbl.Rows[s]["acilisTarih"].ToString() != "")
                    {
                        raporTbl.Rows[s]["acilisTarih"] = Convert.ToDateTime(raporTbl.Rows[s]["acilisTarih"]).ToString("dd.MM.yyyy HH:mm:ss");
                    }
                    if (raporTbl.Rows[s]["kapanisTarih"].ToString() != "")
                    {
                        raporTbl.Rows[s]["kapanisTarih"] = Convert.ToDateTime(raporTbl.Rows[s]["kapanisTarih"]).ToString("dd.MM.yyyy HH:mm:ss");
                    }
                    if (raporTbl.Rows[s]["islemTip"].ToString() == "2")//PAKET İSE KURYE YAZ
                    {
                        raporTbl.Rows[s]["masa"] = Dil.MetinCevir("KURYE:") + baglanti.SqlSonucu("select kullanici_ad " +
                            "from kullanici where kullanici_id='" + raporTbl.Rows[s]["kurye_id"].ToString() + "' ");
                    }
                    else
                    {
                        //raporTbl.Rows[s]["masa"] = Dil.MetinCevir("MASA:") + raporTbl.Rows[s]["masa"].ToString();
                        if (frmAnaForm.konfeksiyon == "1")
                        {
                            raporTbl.Rows[s]["masa"] = Dil.MetinCevir("İŞLEM:") + raporTbl.Rows[s]["masa"].ToString();
                        }
                        else
                        {
                            raporTbl.Rows[s]["masa"] = Dil.MetinCevir("MASA:") + raporTbl.Rows[s]["masa"].ToString();
                        }
                    }

                    if (raporTbl.Rows[s]["islemTip"].ToString() == "0")
                        raporTbl.Rows[s]["islemTip"] = Dil.MetinCevir("MASA SİPARİŞ");
                    else if (raporTbl.Rows[s]["islemTip"].ToString() == "1")
                        raporTbl.Rows[s]["islemTip"] = Dil.MetinCevir("HIZLI SATIŞ");
                    else if (raporTbl.Rows[s]["islemTip"].ToString() == "2")
                        raporTbl.Rows[s]["islemTip"] = Dil.MetinCevir("PAKET SERVİS");

                }
                if (raporTbl.Rows.Count > 0)
                {
                    dsRapor.WriteXml("C:/ResisRaporlar/gunlukTahsilat.xml", XmlWriteMode.WriteSchema);

                    rptGunlukTahsilatPos rpt = new rptGunlukTahsilatPos();
             //       Kutuphane.RaporKontrolleriCevir(rpt);
                    frmRapgor frm = new frmRapgor();
                    //frm.raporGoruntu.ReportSource = rpt;
                    //frm.raporGoruntu.Zoom(85);
                    rpt.SetParameterValue("prmTarih", prmTarih);
                    rpt.SetParameterValue("prmIslemTip", prmIslemTip);
                    rpt.SetParameterValue("prmOdemeTip", prmOdemeTip);
                    rpt.SetParameterValue("prmKasiyer", prmKasiyer);
                    rpt.SetParameterValue("prmKurye", prmKurye);
                    frm.Show();
                }
                else
                {
                    MessageBox.Show(Dil.MetinCevir("ARANILAN_KOSULLARDA_KAYIT_BULUNAMADI."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                sqlCon.Close();
                sqlCon.ConnectionString = baglanti.adres2();
                string acilisTarih = dtpTarih1.Value.ToString("yyyy-MM-dd") + " " + "00:00:01";
                string kapanisTarih = dtpTarih2.Value.ToString("yyyy-MM-dd") + " " + dtpSaat2.Value.ToString("HH:mm:ss");

                string prmTarih = string.Format(Dil.MetinCevir("{0} İLE {1} TARİHLERİ ARASI"), dtpTarih1.Value.ToString("dd-MM-yyyy") + " " + dtpSaat1.Value.ToString("HH:mm:ss"), dtpTarih2.Value.ToString("dd-MM-yyyy") + " " + dtpSaat2.Value.ToString("HH:mm:ss"));

                string islemTip = "";
                string prmIslemTip = Dil.MetinCevir("İŞLEM TİPİ : TÜMÜ");
                if (cmbIslemTip.SelectedIndex > 0)
                {
                    int secilen = cmbIslemTip.SelectedIndex - 1;
                    islemTip = " and sip_detay_hesap_tipi='" + secilen.ToString() + "' ";
                    prmIslemTip = Dil.MetinCevir("İŞLEM TİPİ :") + " " + cmbIslemTip.Text;
                }

                string odemeTip = "";
                string prmOdemeTip = Dil.MetinCevir("ÖDEME ŞEKLİ : TÜMÜ");
                if (cmbOdemeSekli.SelectedIndex > 0)
                {
                    int secilen = cmbOdemeSekli.SelectedIndex - 1;
                    odemeTip = " and odeme_tip='" + secilen.ToString() + "' ";
                    prmOdemeTip = Dil.MetinCevir("ÖDEME ŞEKLİ :") + " " + cmbOdemeSekli.Text;
                }

                string kasiyer = "";
                string prmKasiyer = Dil.MetinCevir("KASİYER : TÜMÜ");
                if (cmbKasiyer.SelectedIndex > 0)
                {
                    kasiyer = " and odeme_ek_kllnc_tnm_id='" + cmbKasiyer.SelectedValue.ToString() + "' ";
                    prmKasiyer = Dil.MetinCevir("KASİYER :") + cmbKasiyer.Text;
                }

                string kurye = "";
                string prmKurye = "";
                if (cmbIslemTip.SelectedIndex == 3)
                {
                    prmKurye = Dil.MetinCevir("KURYE : TÜMÜ");
                    if (cmbKurye.SelectedIndex > 0)
                    {
                        kurye = " and sip_detay_kurye_id='" + cmbKurye.SelectedValue.ToString() + "' ";
                        prmKurye = Dil.MetinCevir("KURYE :") + cmbKurye.Text;
                    }
                }

                sqlCon.Close();
                sqlCon.Open();
                //sqlCmd.CommandText = "select sip_detay_id as id,sip_detay_adisyon_no as adisyonNo," +
                //    "sip_detay_acilis_tarih as acilisTarih,sip_detay_kapanis_tarih as kapanisTarih," +
                //    "sip_detay_tutar as sipTutar,sip_detay_indirim_tutar as indTutar,odeme_tutar as odemeTutar," +
                //    "odeme_tip as odemeTip,masa_ad as masa,kullanici_ad as garson," +
                //    "sip_detay_hesap_tipi as islemTip,sip_detay_kurye_id as kurye_id " +
                //    "from sip_detay_tbl,odeme_tbl,masa_tbl,kullanici " +
                //    "where sip_detay_masa_durum='1' and sip_detay_adisyon_no=odeme_adisyon_no " +
                //    "and sip_detay_masa_id=masa_id " +
                //    "and odeme_ek_kllnc_tnm_id=kullanici_id " +
                //    "and ('" + acilisTarih + "'<=sip_detay_acilis_tarih and '" + kapanisTarih + "'>=sip_detay_kapanis_tarih) " +
                //    islemTip + odemeTip + kasiyer + kurye;
                sqlCmd.CommandText = "select sip_detay_id as id,sip_detay_adisyon_no as adisyonNo," +
                    "sip_detay_acilis_tarih as acilisTarih,sip_detay_kapanis_tarih as kapanisTarih," +
                    "sip_detay_tutar as sipTutar,sip_detay_indirim_tutar as indTutar,odeme_tutar as odemeTutar," +
                    "odeme_tip as odemeTip,masa_ad as masa,kullanici_ad as garson," +
                    "sip_detay_hesap_tipi as islemTip,sip_detay_kurye_id as kurye_id " +
                    "from sip_detay_tbl,odeme_tbl " +
                    "left join kullanici on odeme_ek_kllnc_tnm_id=kullanici_id " +
                    ",masa_tbl " +
                    "where sip_detay_masa_durum='1' and sip_detay_adisyon_no=odeme_adisyon_no " +
                    "and sip_detay_masa_id=masa_id " +
                    //"and odeme_ek_kllnc_tnm_id=kullanici_id " +
                    "and ('" + acilisTarih + "'<=sip_detay_acilis_tarih and '" + kapanisTarih + "'>=sip_detay_kapanis_tarih) " +
                    islemTip + odemeTip + kasiyer + kurye;
                raporTbl.Clear();
                sqlAdp.Fill(raporTbl);
                sqlCon.Close();

                for (int s = 0; s < raporTbl.Rows.Count; s++)
                {
                    if (raporTbl.Rows[s]["acilisTarih"].ToString() != "")
                    {
                        raporTbl.Rows[s]["acilisTarih"] = Convert.ToDateTime(raporTbl.Rows[s]["acilisTarih"]).ToString("dd.MM.yyyy HH:mm:ss");
                    }
                    if (raporTbl.Rows[s]["kapanisTarih"].ToString() != "")
                    {
                        raporTbl.Rows[s]["kapanisTarih"] = Convert.ToDateTime(raporTbl.Rows[s]["kapanisTarih"]).ToString("dd.MM.yyyy HH:mm:ss");
                    }
                    if (raporTbl.Rows[s]["islemTip"].ToString() == "2")//PAKET İSE KURYE YAZ
                    {
                        raporTbl.Rows[s]["masa"] = Dil.MetinCevir("KURYE:") + baglanti.SqlSonucu("select kullanici_ad " +
                            "from kullanici where kullanici_id='" + raporTbl.Rows[s]["kurye_id"].ToString() + "' ");
                    }
                    else
                    {
                        //raporTbl.Rows[s]["masa"] = Dil.MetinCevir("MASA:") + raporTbl.Rows[s]["masa"].ToString();
                        if (frmAnaForm.konfeksiyon == "1")
                        {
                            raporTbl.Rows[s]["masa"] = Dil.MetinCevir("İŞLEM:") + raporTbl.Rows[s]["masa"].ToString();
                        }
                        else
                        {
                            raporTbl.Rows[s]["masa"] = Dil.MetinCevir("MASA:") + raporTbl.Rows[s]["masa"].ToString();
                        }
                    }

                    if (raporTbl.Rows[s]["islemTip"].ToString() == "0")
                        raporTbl.Rows[s]["islemTip"] = Dil.MetinCevir("MASA SİPARİŞ");
                    else if (raporTbl.Rows[s]["islemTip"].ToString() == "1")
                        raporTbl.Rows[s]["islemTip"] = Dil.MetinCevir("HIZLI SATIŞ");
                    else if (raporTbl.Rows[s]["islemTip"].ToString() == "2")
                        raporTbl.Rows[s]["islemTip"] = Dil.MetinCevir("PAKET SERVİS");

                }
                if (raporTbl.Rows.Count > 0)
                {
                    dsRapor.WriteXml("C:/ResisRaporlar/gunlukTahsilat.xml", XmlWriteMode.WriteSchema);

                    rptGunlukTahsilatPos rpt = new rptGunlukTahsilatPos();
                    frmRapgor frm = new frmRapgor();
                    //frm.raporGoruntu.ReportSource = rpt;
                    //frm.raporGoruntu.Zoom(85);
                    rpt.SetParameterValue("prmTarih", prmTarih);
                    rpt.SetParameterValue("prmIslemTip", prmIslemTip);
                    rpt.SetParameterValue("prmOdemeTip", prmOdemeTip);
                    rpt.SetParameterValue("prmKasiyer", prmKasiyer);
                    rpt.SetParameterValue("prmKurye", prmKurye);
                    frm.Show();
                }
                else
                {
                    MessageBox.Show(Dil.MetinCevir("ARANILAN_KOSULLARDA_KAYIT_BULUNAMADI."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void cmbTarihSec_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTarihSec.Text == Dil.MetinCevir("Açılış ve Kapanış Tarihine Göre"))
            {
                if (dtpSaat1.Enabled == false)
                {
                    dtpSaat1.Enabled = true;
                }
                if (dtpSaat2.Enabled == false)
                {
                    dtpSaat2.Enabled = true;
                }
                if (dtpTarih1.Enabled == false)
                {
                    dtpTarih1.Enabled = true;
                }
                if (dtpTarih2.Enabled == false)
                {
                    dtpTarih2.Enabled = true;
                }
                label9.Text = "";
                label10.Text = "";
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Açılış Tarihine Göre Saatlik"))
            {
                if (dtpSaat1.Enabled == false)
                {
                    dtpSaat1.Enabled = true;
                }
                if (dtpSaat2.Enabled == true)
                {
                    dtpSaat2.Enabled = false;
                }
                if (dtpTarih1.Enabled == false)
                {
                    dtpTarih1.Enabled = true;
                }
                if (dtpTarih2.Enabled == true)
                {
                    dtpTarih2.Enabled = false;
                }
                label9.Text = Dil.MetinCevir("ile Aynı Saat Sonuna Kadar Açılan Tüm Hesaplar.");
                label10.Text = "";
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Kapanış Tarihine Göre Saatlik"))
            {
                if (dtpSaat1.Enabled == true)
                {
                    dtpSaat1.Enabled = false;
                }
                if (dtpSaat2.Enabled == false)
                {
                    dtpSaat2.Enabled = true;
                }
                if (dtpTarih1.Enabled == true)
                {
                    dtpTarih1.Enabled = false;
                }
                if (dtpTarih2.Enabled == false)
                {
                    dtpTarih2.Enabled = true;
                }
                label9.Text = "";
                label10.Text = Dil.MetinCevir("ile Aynı Saat Sonu Arası Kapatılan Tüm Hesaplar.");
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Açılış Tarihine Göre Günlük"))
            {
                if (dtpSaat1.Enabled == false)
                {
                    dtpSaat1.Enabled = true;
                }
                if (dtpSaat2.Enabled == true)
                {
                    dtpSaat2.Enabled = false;
                }
                if (dtpTarih1.Enabled == false)
                {
                    dtpTarih1.Enabled = true;
                }
                if (dtpTarih2.Enabled == true)
                {
                    dtpTarih2.Enabled = false;
                }
                label9.Text = Dil.MetinCevir("'den itibaren Açılan Tüm Hesaplar.");
                label10.Text = "";
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Kapanış Tarihine Göre Günlük"))
            {
                if (dtpSaat1.Enabled == true)
                {
                    dtpSaat1.Enabled = false;
                }
                if (dtpSaat2.Enabled == false)
                {
                    dtpSaat2.Enabled = true;
                }
                if (dtpTarih1.Enabled == true)
                {
                    dtpTarih1.Enabled = false;
                }
                if (dtpTarih2.Enabled == false)
                {
                    dtpTarih2.Enabled = true;
                }
                label9.Text = "";
                label10.Text = Dil.MetinCevir("'den itibaren Kapatılan Tüm Hesaplar.");
            }
        }
    }
}
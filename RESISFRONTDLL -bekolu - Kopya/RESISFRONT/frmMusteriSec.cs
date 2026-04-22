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
    public partial class frmMusteriSec : Form
    {
        string musteriyeni ="1";
        string arama;
        private string kartno;
        string bul = "";
        string unvan;
        public static string gonderici;
        private string standartiskonto;
        public frmMusteriSec()
        {
            InitializeComponent();
       }
        public static string secilenMusteriId = "0";
        public static string odemetipi;
        private string ptoplam, pindirim, pmasa, pgarson, pkuver, podenmis;
        public string adkul;
        private string x1, x2, y1, y2;
        public static string secilenMusteriAd = "";
        public static string degerEuro, degerDolar;
        private string piskonto,sehirid,kontrol,iskontoyuzde,adisyontutari,indirimardýtutar,porsiyonmu,pors,admus,mustkartin = "";
        private double eurodeger, dolardeger;
        public static string musterininid, musterininadi="";
        private static string atananyazici = "";
         
        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            cr_krt_tbl.Clear();
            arama = "and UPPER(cr_krt_unvan) like '"+txtAraAd.Text.ToUpper()+"%'";
            gridDoldur();
            bilgiDoldur();
        }
        private void btnVazgec_Click(object sender, EventArgs e)
        {
            temizle();
        }
        private void standartiskcek()
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.Parameters.Clear();
            sqlCom.CommandText = "SELECT tnm_alt_id,tnm_alt_tanim_id,arg1 FROM tbl_tanim_alt WHERE tnm_alt_tanim_id='31'";
            SqlDataReader dr = sqlCom.ExecuteReader();
            if (dr.Read())
            {
                standartiskonto = dr["arg1"].ToString();
                lblStIskonto.Text = standartiskonto;

            }
            
        }
        private void gridDoldur()
        {
            if (txtKartNo.Text == "")
            {
                cr_krt_tbl.Clear();
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "select cr_krt_id,cr_krt_unvan,cr_krt_faturaadres1,cr_krt_faturaadres2,cr_krt_faturaadres3,cr_krt_telefonno1,cr_krt_kart_no,cr_krt_adisyon_iskonto,cr_krt_faturavergidaire,cr_krt_faturavergino,cr_krt_fatura_shr_id ,cr_krt_tur from cr_krt_tbl where cr_krt_tur<'4' and cr_krt_durum='1' " + arama + bul + unvan;//and cr_krt_kart_no='0'
                sqlAdp.Fill(cr_krt_tbl);
                bilgiDoldur();
            }
            else
            {
                cr_krt_tbl.Clear();
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "select cr_krt_id,cr_krt_unvan,cr_krt_faturaadres1,cr_krt_faturaadres2,cr_krt_faturaadres3,cr_krt_telefonno1,cr_krt_kart_no,cr_krt_adisyon_iskonto,cr_krt_faturavergidaire,cr_krt_faturavergino,cr_krt_fatura_shr_id,cr_krt_tur from cr_krt_tbl where cr_krt_tur<'4' and cr_krt_durum='1'" + arama + kartno + bul + unvan;
                sqlAdp.Fill(cr_krt_tbl);
                bilgiDoldur();
            }
        }
        private void bilgiDoldur()
        {
            if (dgvMusteri.Rows.Count > 0)
            {
                try
                {
                    sehirid = "";
                    lblTnmId.Text = dgvMusteri.CurrentRow.Cells[0].Value.ToString();
                    txtAdi.Text = dgvMusteri.CurrentRow.Cells[1].Value.ToString();
                    txtAdres.Text = dgvMusteri.CurrentRow.Cells[3].Value.ToString();
                    txtTelefon.Text = dgvMusteri.CurrentRow.Cells[2].Value.ToString();
                    txtAdres2.Text = dgvMusteri.CurrentRow.Cells[4].Value.ToString();
                    txtAdres3.Text = dgvMusteri.CurrentRow.Cells[5].Value.ToString();
                    lblStIskonto.Text = dgvMusteri.CurrentRow.Cells[6].Value.ToString();
                    txtVergiAd.Text = dgvMusteri.CurrentRow.Cells[7].Value.ToString();
                    txtVergiNo.Text=dgvMusteri.CurrentRow.Cells[8].Value.ToString();
                    txtKartNoGir.Text = dgvMusteri.CurrentRow.Cells[9].Value.ToString();
                    sehirid = dgvMusteri.CurrentRow.Cells[10].Value.ToString();
                    if (dgvMusteri.CurrentRow.Cells[11].Value.ToString() == "0")
                        cbotur.Text = "MÜÞTERÝ";
                    if (dgvMusteri.CurrentRow.Cells[11].Value.ToString() == "3")
                        cbotur.Text = "ODA";
                    if (sehirid==null||sehirid=="0")
                    {
                        
                    }
                    else
                    {
                        kontrol = "1";
                        sehirYukle();
                        
                    }
                    musteriyeni = "0";
                    
                }
                catch
                {

                }
            }
            else
            {
                temizle();
            }
        }
        private void temizle()
        {
            //txtKartNo.Text = "";
            txtKartNoGir.Text = "";
            txtAdi.Text = "";
            txtAdres.Text = "";
            txtAdres2.Text = "";
            txtAdres3.Text = "";
            txtAdi.Text = "";
            txtTelefon.Text = "0";
            lblStIskonto.Text = standartiskonto;
            txtVergiAd.Text = "";
            txtVergiNo.Text = "";
            kontrol = "0";
            sehirYukle();
            musteriyeni = "1";
            //txtAdi.Focus();
        }
        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void frmMusteriSec_Load(object sender, EventArgs e)
        {
            Kutuphane.TumKontrolleriCevir(this.Controls);
            sqlCon.ConnectionString = baglanti.adres2();
            gridDoldur();
            if (dgvMusteri.RowCount > 0)
            {
                musteriyeni = "0";
            }
            else
            {
                musteriyeni = "1";
            }
            
            standartiskcek();
            sehirYukle();
            if (frmAnaForm.konfeksiyon=="1")
            {
                btnAdisyon.Visible = false;
            }
        }

        private void sehirYukle()
        {
            if (kontrol != "1")
            {
                 if (sehirid!="0")
                {
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.Parameters.Clear();
                    sqlCom.CommandText = "select tnm_alt_id,arg1 from tbl_tanim_alt where tnm_alt_tanim_id='3' and tnm_alt_durum='1' order by arg1 asc";
                    sehirTbl.Clear();
                    adapte.Fill(sehirTbl);
                }
                else
                {
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.Parameters.Clear();
                    sqlCom.CommandText = "select tnm_alt_id,arg1 from tbl_tanim_alt where tnm_alt_tanim_id='0'";
                    sehirTbl.Clear();
                    adapte.Fill(sehirTbl);
                    
                }
            }
            else
            {
                if (sehirid!="0")
                {
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.Parameters.Clear();
                    sqlCom.CommandText = "select tnm_alt_id,arg1 from tbl_tanim_alt where tnm_alt_tanim_id='3' and tnm_alt_durum='1' and tnm_alt_id='" + sehirid + "'";
                    sehirTbl.Clear();
                    adapte.Fill(sehirTbl);
                    kontrol = "";
                }
                else
                {
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.Parameters.Clear();
                    sqlCom.CommandText = "select tnm_alt_id,arg1 from tbl_tanim_alt where tnm_alt_tanim_id='0'";
                    sehirTbl.Clear();
                    adapte.Fill(sehirTbl);
                   
                }
                
            }
            
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (txtAdi.Text == "")
            {
                txtAdi.Focus();
            }
            else
            {
                string turu = "0";
                if (cbotur.Text == "ODA")
                    turu = "3";
                else
                    turu = "0";



                //lblTnmId.Text=dgvMusteri.CurrentRow.Cells[0].Value.ToString();
                if (musteriyeni == "1")
                {
                    string cariKod = baglanti.evrakNoUretWhere("cr_krt_kod", "cr_krt_tbl", "cr_krt_id", "cr_krt_durum='1'");
                    string sehirId = cmbSehir.SelectedValue.ToString();
                    string ulkeId = "35";//TÜRKÝYE
                    #region müþteri kayýt iþlemi yapýlýyor
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.CommandText = "insert into cr_krt_tbl(cr_krt_tur,cr_krt_kod,cr_krt_unvan,cr_krt_faturaadres1,"
                            + "cr_krt_faturaadres2,cr_krt_faturaadres3,cr_krt_fatura_shr_id,cr_krt_fatura_ulke_id," +
                            "cr_krt_fatura_postakod,cr_krt_faturavergidaire,cr_krt_faturavergino,cr_krt_teslimatadres1," +
                            "cr_krt_teslimatadres2,cr_krt_teslimatadres3,cr_krt_teslimat_shr_id,cr_krt_teslimat_ulke_id," +
                            "cr_krt_teslimat_postakod,"
                            + "cr_krt_telefonno1,cr_krt_faks,cr_krt_eposta,cr_krt_yetkili,cr_krt_aciklama,cr_krt_web,"
                            + "cr_krt_iskonto,cr_krt_ozl_kd_id,cr_krt_odemesekli_id,cr_krt_fiyat_id,"
                            + "cr_krt_kargo_ust_id,cr_krt_vade,cr_krt_musteri_grup_id,cr_krt_satis_gorevli_id,"
                            + "cr_krt_kredi_limit,cr_krt_kredi_fyt_birim_id,cr_krt_ek_kllnc_tnm_id,cr_krt_ek_kayit_zaman,"
                            + " cr_krt_satis_bolge_id,cr_krt_kargo_odeme_id,cr_krt_telefonno2,cr_krt_fatura_doviz_tip,"
                            + " cr_krt_fatura_fyt_brm_id,cr_krt_mhsb_kod,cr_krt_gsm_no,cr_krt_kart_no,cr_krt_adisyon_iskonto) "
                            + " values('"+turu+"','" + cariKod + "','" + txtAdi.Text + "','" + txtAdres.Text + "','" + txtAdres2.Text + "','" + txtAdres3.Text + "',"
                            + "'" + sehirId + "','" + ulkeId + "','','" + txtVergiAd.Text + "','" + txtVergiNo.Text + "',"
                            + "'" + txtAdres.Text + "','" + txtAdres2.Text + "','" + txtAdres3.Text + "'," +
                            "'" + sehirId + "','" + ulkeId + "',"
                            + "'','" + txtTelefon.Text + "','0','','','','','0','_______________',"
                            + "'0','0','0','0','0',"
                            + "'0','0','0','" + frmAnaForm.kullaniciId + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," +
                            "'0','0','0','0','0'," +
                            "'','0','" + txtKartNoGir.Text + "','" + lblStIskonto.Text + "')";
                    if (sqlCom.ExecuteNonQuery() < 1)
                    {
                        sqlCon.Close();
                    }
                    else
                    {

                        string sonCariId= "";

                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "select cr_krt_id from cr_krt_tbl  order by cr_krt_id desc";
                        SqlDataReader drdr;
                     
                        drdr = sqlCom.ExecuteReader();
                        if (drdr.Read())
                        {
                            sonCariId = drdr["cr_krt_id"].ToString();
                        }


                        sqlCon.Close();
                        sqlCon.Open();
                     
                        sqlCom.CommandText = "INSERT INTO cr_bky_tbl(cr_bky_fyt_brm_id,cr_bky_tarih," +
                      "cr_bky_tutar,cr_bky_durum," +
                      "cr_bky_aciklama,cr_bky_cr_krt_id,cr_bky_islem_turu,cr_bky_saat,cr_bky_islem_turu_id,cr_bky_adisyon_no)" +
                      "VALUES (@cr_bky_fyt_brm_id,@cr_bky_tarih,@cr_bky_tutar,@cr_bky_durum," +
                      "@cr_bky_aciklama,@cr_bky_cr_krt_id,@cr_bky_islem_turu,@cr_bky_saat,@cr_bky_islem_turu_id,@cr_bky_adisyon_no)";
                        this.sqlCom.Parameters.Add("@cr_bky_fyt_brm_id", SqlDbType.VarChar).Value = "1";//(cmbSatisFiyati.SelectedIndex).ToString();
                        this.sqlCom.Parameters.Add("@cr_bky_tarih", SqlDbType.VarChar).Value = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        this.sqlCom.Parameters.Add("@cr_bky_tutar", SqlDbType.VarChar).Value = "0";
                        this.sqlCom.Parameters.Add("@cr_bky_durum", SqlDbType.VarChar).Value = "";
                        this.sqlCom.Parameters.Add("@cr_bky_aciklama", SqlDbType.VarChar).Value = "";
                        this.sqlCom.Parameters.Add("@cr_bky_cr_krt_id", SqlDbType.VarChar).Value = sonCariId;
                        this.sqlCom.Parameters.Add("@cr_bky_islem_turu", SqlDbType.VarChar).Value = "Yeni Cari";
                        this.sqlCom.Parameters.Add("@cr_bky_islem_turu_id", SqlDbType.VarChar).Value = "99";
                        this.sqlCom.Parameters.Add("@cr_bky_saat", SqlDbType.VarChar).Value = System.DateTime.Now.ToString("HH:mm:ss");
                        this.sqlCom.Parameters.Add("@cr_bky_adisyon_no", SqlDbType.VarChar).Value = "";

                        if (sqlCom.ExecuteNonQuery() < 1)
                        {
                            sqlCon.Close();
                        }
                        else
                        {
                            sqlCon.Close();
                            gridDoldur();
                            musteriyeni = "1";
                            temizle();
                        }
                    }
                    #endregion
                }
                else
                {
                    DialogResult karar;
                    karar = MessageBox.Show(Dil.MetinCevir("SECILI_MUSTERI_BILGILERINI_DUZENLEMEK_ISTEDIGINIZE_EMIN_MISINIZ?"), "UYARI", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (karar == DialogResult.Yes)
                    {
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.Parameters.Clear();
                        sqlCom.CommandText = "UPDATE cr_krt_tbl SET cr_krt_tur='" + turu + "'," +
                        "cr_krt_unvan='" + txtAdi.Text.ToString() + "'," +
                        "cr_krt_faturaadres1='" + txtAdres.Text.ToString() + "'," +
                        "cr_krt_faturaadres2='" + txtAdres2.Text.ToString() + "'," +
                        "cr_krt_faturaadres3='" + txtAdres3.Text.ToString() + "'," +
                        "cr_krt_telefonno1='" + txtTelefon.Text.ToString() + "'," +
                        "cr_krt_kart_no='" + txtKartNoGir.Text + "',cr_krt_adisyon_iskonto='" + lblStIskonto.Text + "'," +
                        "cr_krt_faturavergidaire='" + txtVergiAd.Text + "'," +
                        "cr_krt_faturavergino='" + txtVergiNo.Text + "'" +
                        " WHERE cr_krt_id='" + lblTnmId.Text + "'";
                        musteriyeni = "1";
                    }
                    else
                    {
                        return;
                    }

                    if (sqlCom.ExecuteNonQuery() < 1)
                    {
                        sqlCon.Close();
                    }
                    else
                    {
                        sqlCon.Close();
                        gridDoldur();
                        musteriyeni = "1";
                        //temizle();
                    }
                }
            }
        }
        private void btnAktar_Click(object sender, EventArgs e)
        {
            if (dgvMusteri.SelectedRows.Count > 0)
            {
                //frmAnaForm.musterikod = dgvMusteri.SelectedCells[1].Value.ToString();
                //frmHesapKapat.cmbMusteri.Text = dgvMusteri.SelectedCells[1].Value.ToString();
                secilenMusteriId = dgvMusteri.SelectedCells[0].Value.ToString();
                secilenMusteriAd = dgvMusteri.SelectedCells[1].Value.ToString();
                frmAnaForm.oda_numarasi= dgvMusteri.SelectedCells[11].Value.ToString();
                this.DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("CARI_SECMENIZ_GEREKMEKTEDIR"), "UYARI");
                frmAnaForm.musterikod = "";
            }
        }
        private void txtAraTel_TextChanged(object sender, EventArgs e)
        {
            cr_krt_tbl.Clear();
            arama = "and [cr_krt_telefonno1] like '" + txtAraTel.Text + "%'";
            gridDoldur();
            bilgiDoldur();
        }
        private void dgvMusteri_Click(object sender, EventArgs e)
        {
            bul = "and cr_krt_id='" + dgvMusteri.CurrentRow.Cells[0].Value.ToString() + "'";
            //gridDoldur();
            bilgiDoldur();
            musteriyeni = "0";
            kontrol = "1";
            sehirYukle(); 
        }
        private void txtKartNo_TextChanged(object sender, EventArgs e)
        {
            cr_krt_tbl.Clear();
            kartno = "and cr_krt_kart_no='"+txtKartNo.Text+"'";
            gridDoldur();
            bilgiDoldur();
        }
        private void btnAdisyon_Click(object sender, EventArgs e)
        {
            #region old codes
            //////////////#region masa ise
            //////////////if (gonderici == "1")
            //////////////{
            //////////////    Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            //////////////    sqlCon.Close();
            //////////////    sqlCon.Open();
            //////////////    sqlCom.CommandText = "select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
            //////////////        "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
            //////////////        "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
            //////////////        "sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon, sum(sip_temp_id)" +
            //////////////        "from sip_temp_tbl where sip_temp_adisyon_no=@1 " +
            //////////////        "group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
            //////////////        "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
            //////////////        "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
            //////////////        "sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon";
            //////////////    sqlCom.Parameters.Clear();
            //////////////    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////    SqlDataAdapter myadpt = new SqlDataAdapter(sqlCom);
            //////////////    DataSet ds = new DataSet();
            //////////////    myadpt.Fill(ds);
            //////////////    DataRowCollection drc = ds.Tables[0].Rows;
            //////////////    int sayi = drc.Count;
            //////////////    if (sayi > 0)
            //////////////    {
            //////////////        foreach (DataRow dr in drc)
            //////////////        {

            //////////////            if (dr["sip_temp_stk_krt_id"].ToString() == "1")//
            //////////////            {
            //////////////                #region ürün karýsýk olduðunda buraya bakýlacak
            //////////////                sqlCon.Close();
            //////////////                sqlCon.Open();
            //////////////                sqlCom.CommandText = "SELECT [sip_temp_alt_id],[sip_temp_alt_ust_id]" +
            //////////////                            ",[sip_temp_alt_stk_krt_id],[sip_temp_alt_stk_krt_ad],[sip_temp_alt_miktar]" +
            //////////////                            ",[sip_temp_alt_tutar],[sip_temp_alt_durum],[sip_temp_alt_saat],[sip_temp_alt_adisyon_no]" +
            //////////////                            ",[sip_temp_alt_stk_krt_id] FROM [sip_temp_alt_tbl] where sip_temp_alt_ust_id=@1";
            //////////////                sqlCom.Parameters.Clear();
            //////////////                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////////                SqlDataAdapter myadpt1 = new SqlDataAdapter(sqlCom);
            //////////////                DataSet ds1 = new DataSet();
            //////////////                myadpt1.Fill(ds1);
            //////////////                DataRowCollection drc1 = ds1.Tables[0].Rows;
            //////////////                int sayi1 = drc1.Count;
            //////////////                if (sayi1 > 0)
            //////////////                {
            //////////////                    foreach (DataRow dr1 in drc1)
            //////////////                    {
            //////////////                        sqlCon.Close();
            //////////////                        sqlCon.Open();
            //////////////                        sqlCom.CommandText = "SELECT [stk_krt_id],[stk_krt_kod],[stk_krt_ad]" +
            //////////////                            ",[stk_krt_brm_id_1],[stk_krt_brm_id_2],[stk_krt_brm_id_3]" +
            //////////////                            ",[stk_krt_ozl_kd_id],[stk_krt_satis_fyt_brm_id],[stk_krt_satis_fiyat_1]" +
            //////////////                            ",[stk_krt_satis_fiyat_2],[stk_krt_satis_fiyat_3],[stk_krt_durum]" +
            //////////////                            ",[stk_krt_tip],[stk_krt_gonderildi],[stk_krt_subede_gorunsun]" +
            //////////////                            ",[stk_krt_yazici],[stk_krt_yazdirilsin],[stk_krt_plu_tanim]" +
            //////////////                            "FROM [stk_krt_tbl] where stk_krt_id=@1";
            //////////////                        sqlCom.Parameters.Clear();
            //////////////                        sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr1["sip_temp_alt_stk_krt_id"].ToString();
            //////////////                        SqlDataReader SqlRdr = sqlCom.ExecuteReader();
            //////////////                        if (SqlRdr.Read())
            //////////////                        {

            //////////////                            string tutar = SqlRdr["stk_krt_satis_fiyat_1"].ToString();
            //////////////                            sqlCon.Close();
            //////////////                            sqlCon.Open();
            //////////////                            sqlCom.CommandText = "update sip_temp_alt_tbl set sip_temp_alt_tutar=sip_temp_alt_miktar*@1 where sip_temp_alt_id=@2";
            //////////////                            sqlCom.Parameters.Clear();
            //////////////                            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = tutar;
            //////////////                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr1["sip_temp_alt_id"].ToString();
            //////////////                            if (sqlCom.ExecuteNonQuery() < 1)
            //////////////                            {
            //////////////                                sqlCon.Close();
            //////////////                            }
            //////////////                            else
            //////////////                            {
            //////////////                                sqlCon.Close();
            //////////////                            }
            //////////////                        }
            //////////////                    }
            //////////////                    // Karýþýk ürün toplam fiyatý yazýlýyor

            //////////////                    sqlCon.Close();
            //////////////                    sqlCon.Open();
            //////////////                    sqlCom.CommandText = "select sum(sip_temp_alt_tutar) as toplam from sip_temp_alt_tbl where sip_temp_alt_ust_id=@1";
            //////////////                    sqlCom.Parameters.Clear();
            //////////////                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////////                    SqlDataReader SqlRdr2 = sqlCom.ExecuteReader();
            //////////////                    if (SqlRdr2.Read())
            //////////////                    {
            //////////////                        string yenitutar = SqlRdr2["toplam"].ToString();

            //////////////                        sqlCon.Close();
            //////////////                        sqlCon.Open();
            //////////////                        sqlCom.CommandText = "update sip_temp_tbl set sip_temp_tutar=@1 where sip_temp_id=@2 ";
            //////////////                        sqlCom.Parameters.Clear();
            //////////////                        sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = yenitutar;
            //////////////                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////////                        if (sqlCom.ExecuteNonQuery() < 1)
            //////////////                        {
            //////////////                            sqlCon.Close();
            //////////////                        }
            //////////////                        else
            //////////////                        {
            //////////////                            sqlCon.Close();
            //////////////                        }

            //////////////                    }
            //////////////                    else
            //////////////                    {
            //////////////                        sqlCon.Close();
            //////////////                    }

            //////////////                }
            //////////////                #endregion
            //////////////            }
            //////////////            else
            //////////////            {
            //////////////                #region ürün karýþýk deðil se normal ie
            //////////////                sqlCon.Close();
            //////////////                sqlCon.Open();
            //////////////                sqlCom.CommandText = "SELECT [stk_krt_id],[stk_krt_kod],[stk_krt_ad]" +
            //////////////                            ",[stk_krt_brm_id_1],[stk_krt_brm_id_2],[stk_krt_brm_id_3]" +
            //////////////                            ",[stk_krt_ozl_kd_id],[stk_krt_satis_fyt_brm_id],[stk_krt_satis_fiyat_1]" +
            //////////////                            ",[stk_krt_satis_fiyat_2],[stk_krt_satis_fiyat_3],[stk_krt_durum]" +
            //////////////                            ",[stk_krt_tip],[stk_krt_gonderildi],[stk_krt_subede_gorunsun]" +
            //////////////                            ",[stk_krt_yazici],[stk_krt_yazdirilsin],[stk_krt_plu_tanim]" +
            //////////////                            "FROM [stk_krt_tbl] where stk_krt_id=@5";
            //////////////                sqlCom.Parameters.Clear();
            //////////////                sqlCom.Parameters.Add("@5", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////////                string d = dr["sip_temp_id"].ToString();
            //////////////                string iddf = dr["sip_temp_stk_krt_id"].ToString();
            //////////////                SqlDataReader SqlRdr = sqlCom.ExecuteReader();
            //////////////                if (SqlRdr.Read())
            //////////////                {

            //////////////                    //serap deneme 
            //////////////                    string ekstraTutar = baglanti.SqlSonucu("SELECT sum(ekstra_mlzm_ekle_ek_fiyat) " +
            //////////////                            "from ekstra_mlzm_ekle_tbl " +
            //////////////                            "where ekstra_mlzm_ekle_sip_temp_id='" + d + "'" +
            //////////////                            " and ekstra_mlzm_ekle_stk_krt_id='" + iddf + "'");
            //////////////                    if (ekstraTutar == "")
            //////////////                    {
            //////////////                        ekstraTutar = "0";
            //////////////                    }

            //////////////                    string tutar = SqlRdr["stk_krt_satis_fiyat_1"].ToString();
            //////////////                    sqlCon.Close();
            //////////////                    sqlCon.Open();
            //////////////                    sqlCom.CommandText = "update sip_temp_tbl set sip_temp_tutar=(sip_temp_miktar*@1)+" + ekstraTutar + " where sip_temp_id=@2";
            //////////////                    sqlCom.Parameters.Clear();
            //////////////                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = tutar;
            //////////////                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////////                    if (sqlCom.ExecuteNonQuery() < 1)
            //////////////                    {
            //////////////                        sqlCon.Close();
            //////////////                    }
            //////////////                    else
            //////////////                    {
            //////////////                        sqlCon.Close();
            //////////////                    }
            //////////////                }
            //////////////                #endregion
            //////////////            }

            //////////////        }

            //////////////    }
            //////////////    sqlCon.Close();
            //////////////    sqlCon.Open();
            //////////////    sqlCom.CommandText = "select sum (sip_temp_tutar)as toplam from sip_temp_tbl where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'";
            //////////////    sqlCom.Parameters.Clear();
            //////////////    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////    SqlDataReader SqlRdr3 = sqlCom.ExecuteReader();
            //////////////    if (SqlRdr3.Read())
            //////////////    {
            //////////////        string adisyontutar = SqlRdr3[0].ToString();

            //////////////        sqlCon.Close();
            //////////////        sqlCon.Open();
            //////////////        sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@1,sip_detay_tutar=@2 WHERE sip_detay_adisyon_no=@3";
            //////////////        sqlCom.Parameters.Clear();
            //////////////        sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = "1";
            //////////////        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = adisyontutar;
            //////////////        //sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonDeger;
            //////////////        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////        if (sqlCom.ExecuteNonQuery() < 1)
            //////////////        {
            //////////////            sqlCon.Close();
            //////////////        }
            //////////////        else
            //////////////        {
            //////////////            sqlCon.Close();
            //////////////        }

            //////////////    }
            //////////////    printDocument3.PrinterSettings.PrinterName = "ADS1";
            //////////////    printDocument3.Print();
            //////////////}
            //////////////#endregion
            //////////////#region paket ise
            //////////////if (gonderici == "2")
            //////////////{
            //////////////    Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            //////////////    sqlCon.Close();
            //////////////    sqlCon.Open();
            //////////////    sqlCom.CommandText = "select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
            //////////////        "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
            //////////////        "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
            //////////////        "sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon, sum(sip_temp_id)" +
            //////////////        "from sip_temp_tbl where sip_temp_adisyon_no=@1 " +
            //////////////        "group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
            //////////////        "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
            //////////////        "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
            //////////////        "sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon";
            //////////////    sqlCom.Parameters.Clear();
            //////////////    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////    SqlDataAdapter myadpt = new SqlDataAdapter(sqlCom);
            //////////////    DataSet ds = new DataSet();
            //////////////    myadpt.Fill(ds);
            //////////////    DataRowCollection drc = ds.Tables[0].Rows;
            //////////////    int sayi = drc.Count;
            //////////////    if (sayi > 0)
            //////////////    {
            //////////////        foreach (DataRow dr in drc)
            //////////////        {

            //////////////            if (dr["sip_temp_stk_krt_id"].ToString() == "1")//
            //////////////            {
            //////////////                #region ürün karýsýk olduðunda buraya bakýlacak
            //////////////                sqlCon.Close();
            //////////////                sqlCon.Open();
            //////////////                sqlCom.CommandText = "SELECT [sip_temp_alt_id],[sip_temp_alt_ust_id]" +
            //////////////                            ",[sip_temp_alt_stk_krt_id],[sip_temp_alt_stk_krt_ad],[sip_temp_alt_miktar]" +
            //////////////                            ",[sip_temp_alt_tutar],[sip_temp_alt_durum],[sip_temp_alt_saat],[sip_temp_alt_adisyon_no]" +
            //////////////                            ",[sip_temp_alt_stk_krt_id] FROM [sip_temp_alt_tbl] where sip_temp_alt_ust_id=@1";
            //////////////                sqlCom.Parameters.Clear();
            //////////////                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////////                SqlDataAdapter myadpt1 = new SqlDataAdapter(sqlCom);
            //////////////                DataSet ds1 = new DataSet();
            //////////////                myadpt1.Fill(ds1);
            //////////////                DataRowCollection drc1 = ds1.Tables[0].Rows;
            //////////////                int sayi1 = drc1.Count;
            //////////////                if (sayi1 > 0)
            //////////////                {
            //////////////                    foreach (DataRow dr1 in drc1)
            //////////////                    {
            //////////////                        sqlCon.Close();
            //////////////                        sqlCon.Open();
            //////////////                        sqlCom.CommandText = "SELECT [stk_krt_id],[stk_krt_kod],[stk_krt_ad]" +
            //////////////                            ",[stk_krt_brm_id_1],[stk_krt_brm_id_2],[stk_krt_brm_id_3]" +
            //////////////                            ",[stk_krt_ozl_kd_id],[stk_krt_satis_fyt_brm_id],[stk_krt_satis_fiyat_1]" +
            //////////////                            ",[stk_krt_satis_fiyat_2],[stk_krt_satis_fiyat_3],[stk_krt_durum]" +
            //////////////                            ",[stk_krt_tip],[stk_krt_gonderildi],[stk_krt_subede_gorunsun]" +
            //////////////                            ",[stk_krt_yazici],[stk_krt_yazdirilsin],[stk_krt_plu_tanim]" +
            //////////////                            "FROM [stk_krt_tbl] where stk_krt_id=@1";
            //////////////                        sqlCom.Parameters.Clear();
            //////////////                        sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr1["sip_temp_alt_stk_krt_id"].ToString();
            //////////////                        SqlDataReader SqlRdr = sqlCom.ExecuteReader();
            //////////////                        if (SqlRdr.Read())
            //////////////                        {

            //////////////                            string tutar = SqlRdr["stk_krt_satis_fiyat_1"].ToString();
            //////////////                            sqlCon.Close();
            //////////////                            sqlCon.Open();
            //////////////                            sqlCom.CommandText = "update sip_temp_alt_tbl set sip_temp_alt_tutar=sip_temp_alt_miktar*@1 where sip_temp_alt_id=@2";
            //////////////                            sqlCom.Parameters.Clear();
            //////////////                            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = tutar;
            //////////////                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr1["sip_temp_alt_id"].ToString();
            //////////////                            if (sqlCom.ExecuteNonQuery() < 1)
            //////////////                            {
            //////////////                                sqlCon.Close();
            //////////////                            }
            //////////////                            else
            //////////////                            {
            //////////////                                sqlCon.Close();
            //////////////                            }
            //////////////                        }
            //////////////                    }
            //////////////                    // Karýþýk ürün toplam fiyatý yazýlýyor

            //////////////                    sqlCon.Close();
            //////////////                    sqlCon.Open();
            //////////////                    sqlCom.CommandText = "select sum(sip_temp_alt_tutar) as toplam from sip_temp_alt_tbl where sip_temp_alt_ust_id=@1";
            //////////////                    sqlCom.Parameters.Clear();
            //////////////                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////////                    SqlDataReader SqlRdr2 = sqlCom.ExecuteReader();
            //////////////                    if (SqlRdr2.Read())
            //////////////                    {
            //////////////                        string yenitutar = SqlRdr2["toplam"].ToString();

            //////////////                        sqlCon.Close();
            //////////////                        sqlCon.Open();
            //////////////                        sqlCom.CommandText = "update sip_temp_tbl set sip_temp_tutar=@1 where sip_temp_id=@2 ";
            //////////////                        sqlCom.Parameters.Clear();
            //////////////                        sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = yenitutar;
            //////////////                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////////                        if (sqlCom.ExecuteNonQuery() < 1)
            //////////////                        {
            //////////////                            sqlCon.Close();
            //////////////                        }
            //////////////                        else
            //////////////                        {
            //////////////                            sqlCon.Close();
            //////////////                        }

            //////////////                    }
            //////////////                    else
            //////////////                    {
            //////////////                        sqlCon.Close();
            //////////////                    }

            //////////////                }
            //////////////                #endregion
            //////////////            }
            //////////////            else
            //////////////            {
            //////////////                #region ürün karýþýk deðil se normal ie
            //////////////                sqlCon.Close();
            //////////////                sqlCon.Open();
            //////////////                sqlCom.CommandText = "SELECT [stk_krt_id],[stk_krt_kod],[stk_krt_ad]" +
            //////////////                            ",[stk_krt_brm_id_1],[stk_krt_brm_id_2],[stk_krt_brm_id_3]" +
            //////////////                            ",[stk_krt_ozl_kd_id],[stk_krt_satis_fyt_brm_id],[stk_krt_satis_fiyat_1]" +
            //////////////                            ",[stk_krt_satis_fiyat_2],[stk_krt_satis_fiyat_3],[stk_krt_durum]" +
            //////////////                            ",[stk_krt_tip],[stk_krt_gonderildi],[stk_krt_subede_gorunsun]" +
            //////////////                            ",[stk_krt_yazici],[stk_krt_yazdirilsin],[stk_krt_plu_tanim]" +
            //////////////                            "FROM [stk_krt_tbl] where stk_krt_id=@5";
            //////////////                sqlCom.Parameters.Clear();
            //////////////                sqlCom.Parameters.Add("@5", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////////                string d = dr["sip_temp_id"].ToString();
            //////////////                string iddf = dr["sip_temp_stk_krt_id"].ToString();
            //////////////                SqlDataReader SqlRdr = sqlCom.ExecuteReader();
            //////////////                if (SqlRdr.Read())
            //////////////                {

            //////////////                    //serap deneme 
            //////////////                    string ekstraTutar = baglanti.SqlSonucu("SELECT sum(ekstra_mlzm_ekle_ek_fiyat) " +
            //////////////                            "from ekstra_mlzm_ekle_tbl " +
            //////////////                            "where ekstra_mlzm_ekle_sip_temp_id='" + d + "'" +
            //////////////                            " and ekstra_mlzm_ekle_stk_krt_id='" + iddf + "'");
            //////////////                    if (ekstraTutar == "")
            //////////////                    {
            //////////////                        ekstraTutar = "0";
            //////////////                    }

            //////////////                    string tutar = SqlRdr["stk_krt_satis_fiyat_1"].ToString();
            //////////////                    sqlCon.Close();
            //////////////                    sqlCon.Open();
            //////////////                    sqlCom.CommandText = "update sip_temp_tbl set sip_temp_tutar=(sip_temp_miktar*@1)+" + ekstraTutar + " where sip_temp_id=@2";
            //////////////                    sqlCom.Parameters.Clear();
            //////////////                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = tutar;
            //////////////                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////////                    if (sqlCom.ExecuteNonQuery() < 1)
            //////////////                    {
            //////////////                        sqlCon.Close();
            //////////////                    }
            //////////////                    else
            //////////////                    {
            //////////////                        sqlCon.Close();
            //////////////                    }
            //////////////                }
            //////////////                #endregion
            //////////////            }

            //////////////        }

            //////////////    }
            //////////////    sqlCon.Close();
            //////////////    sqlCon.Open();
            //////////////    sqlCom.CommandText = "select sum (sip_temp_tutar)as toplam from sip_temp_tbl where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'";
            //////////////    sqlCom.Parameters.Clear();
            //////////////    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////    SqlDataReader SqlRdr3 = sqlCom.ExecuteReader();
            //////////////    if (SqlRdr3.Read())
            //////////////    {
            //////////////        string adisyontutar = SqlRdr3[0].ToString();

            //////////////        sqlCon.Close();
            //////////////        sqlCon.Open();
            //////////////        sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@1,sip_detay_tutar=@2 WHERE sip_detay_adisyon_no=@3";
            //////////////        sqlCom.Parameters.Clear();
            //////////////        sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = "1";
            //////////////        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = adisyontutar;
            //////////////        //sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonDeger;
            //////////////        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////        if (sqlCom.ExecuteNonQuery() < 1)
            //////////////        {
            //////////////            sqlCon.Close();
            //////////////        }
            //////////////        else
            //////////////        {
            //////////////            sqlCon.Close();
            //////////////        }

            //////////////    }
            //////////////    printDocument2.PrinterSettings.PrinterName = "ADS1";
            //////////////    printDocument2.Print();
            //////////////}
            //////////////#endregion
            //////////////#region satýs ise
            //////////////if (gonderici == "3")
            //////////////{
            //////////////    Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            //////////////    sqlCon.Close();
            //////////////    sqlCon.Open();
            //////////////    sqlCom.CommandText = "select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
            //////////////        "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
            //////////////        "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
            //////////////        "sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon, sum(sip_temp_id)" +
            //////////////        "from sip_temp_tbl where sip_temp_adisyon_no=@1 " +
            //////////////        "group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
            //////////////        "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
            //////////////        "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
            //////////////        "sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon";
            //////////////    sqlCom.Parameters.Clear();
            //////////////    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////    SqlDataAdapter myadpt = new SqlDataAdapter(sqlCom);
            //////////////    DataSet ds = new DataSet();
            //////////////    myadpt.Fill(ds);
            //////////////    DataRowCollection drc = ds.Tables[0].Rows;
            //////////////    int sayi = drc.Count;
            //////////////    if (sayi > 0)
            //////////////    {
            //////////////        foreach (DataRow dr in drc)
            //////////////        {

            //////////////            if (dr["sip_temp_stk_krt_id"].ToString() == "1")//
            //////////////            {
            //////////////                #region ürün karýsýk olduðunda buraya bakýlacak
            //////////////                sqlCon.Close();
            //////////////                sqlCon.Open();
            //////////////                sqlCom.CommandText = "SELECT [sip_temp_alt_id],[sip_temp_alt_ust_id]" +
            //////////////                            ",[sip_temp_alt_stk_krt_id],[sip_temp_alt_stk_krt_ad],[sip_temp_alt_miktar]" +
            //////////////                            ",[sip_temp_alt_tutar],[sip_temp_alt_durum],[sip_temp_alt_saat],[sip_temp_alt_adisyon_no]" +
            //////////////                            ",[sip_temp_alt_stk_krt_id] FROM [sip_temp_alt_tbl] where sip_temp_alt_ust_id=@1";
            //////////////                sqlCom.Parameters.Clear();
            //////////////                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////////                SqlDataAdapter myadpt1 = new SqlDataAdapter(sqlCom);
            //////////////                DataSet ds1 = new DataSet();
            //////////////                myadpt1.Fill(ds1);
            //////////////                DataRowCollection drc1 = ds1.Tables[0].Rows;
            //////////////                int sayi1 = drc1.Count;
            //////////////                if (sayi1 > 0)
            //////////////                {
            //////////////                    foreach (DataRow dr1 in drc1)
            //////////////                    {
            //////////////                        sqlCon.Close();
            //////////////                        sqlCon.Open();
            //////////////                        sqlCom.CommandText = "SELECT [stk_krt_id],[stk_krt_kod],[stk_krt_ad]" +
            //////////////                            ",[stk_krt_brm_id_1],[stk_krt_brm_id_2],[stk_krt_brm_id_3]" +
            //////////////                            ",[stk_krt_ozl_kd_id],[stk_krt_satis_fyt_brm_id],[stk_krt_satis_fiyat_1]" +
            //////////////                            ",[stk_krt_satis_fiyat_2],[stk_krt_satis_fiyat_3],[stk_krt_durum]" +
            //////////////                            ",[stk_krt_tip],[stk_krt_gonderildi],[stk_krt_subede_gorunsun]" +
            //////////////                            ",[stk_krt_yazici],[stk_krt_yazdirilsin],[stk_krt_plu_tanim]" +
            //////////////                            "FROM [stk_krt_tbl] where stk_krt_id=@1";
            //////////////                        sqlCom.Parameters.Clear();
            //////////////                        sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr1["sip_temp_alt_stk_krt_id"].ToString();
            //////////////                        SqlDataReader SqlRdr = sqlCom.ExecuteReader();
            //////////////                        if (SqlRdr.Read())
            //////////////                        {

            //////////////                            string tutar = SqlRdr["stk_krt_satis_fiyat_1"].ToString();
            //////////////                            sqlCon.Close();
            //////////////                            sqlCon.Open();
            //////////////                            sqlCom.CommandText = "update sip_temp_alt_tbl set sip_temp_alt_tutar=sip_temp_alt_miktar*@1 where sip_temp_alt_id=@2";
            //////////////                            sqlCom.Parameters.Clear();
            //////////////                            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = tutar;
            //////////////                            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr1["sip_temp_alt_id"].ToString();
            //////////////                            if (sqlCom.ExecuteNonQuery() < 1)
            //////////////                            {
            //////////////                                sqlCon.Close();
            //////////////                            }
            //////////////                            else
            //////////////                            {
            //////////////                                sqlCon.Close();
            //////////////                            }
            //////////////                        }
            //////////////                    }
            //////////////                    // Karýþýk ürün toplam fiyatý yazýlýyor

            //////////////                    sqlCon.Close();
            //////////////                    sqlCon.Open();
            //////////////                    sqlCom.CommandText = "select sum(sip_temp_alt_tutar) as toplam from sip_temp_alt_tbl where sip_temp_alt_ust_id=@1";
            //////////////                    sqlCom.Parameters.Clear();
            //////////////                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////////                    SqlDataReader SqlRdr2 = sqlCom.ExecuteReader();
            //////////////                    if (SqlRdr2.Read())
            //////////////                    {
            //////////////                        string yenitutar = SqlRdr2["toplam"].ToString();

            //////////////                        sqlCon.Close();
            //////////////                        sqlCon.Open();
            //////////////                        sqlCom.CommandText = "update sip_temp_tbl set sip_temp_tutar=@1 where sip_temp_id=@2 ";
            //////////////                        sqlCom.Parameters.Clear();
            //////////////                        sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = yenitutar;
            //////////////                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////////                        if (sqlCom.ExecuteNonQuery() < 1)
            //////////////                        {
            //////////////                            sqlCon.Close();
            //////////////                        }
            //////////////                        else
            //////////////                        {
            //////////////                            sqlCon.Close();
            //////////////                        }

            //////////////                    }
            //////////////                    else
            //////////////                    {
            //////////////                        sqlCon.Close();
            //////////////                    }

            //////////////                }
            //////////////                #endregion
            //////////////            }
            //////////////            else
            //////////////            {
            //////////////                #region ürün karýþýk deðil se normal ie
            //////////////                sqlCon.Close();
            //////////////                sqlCon.Open();
            //////////////                sqlCom.CommandText = "SELECT [stk_krt_id],[stk_krt_kod],[stk_krt_ad]" +
            //////////////                            ",[stk_krt_brm_id_1],[stk_krt_brm_id_2],[stk_krt_brm_id_3]" +
            //////////////                            ",[stk_krt_ozl_kd_id],[stk_krt_satis_fyt_brm_id],[stk_krt_satis_fiyat_1]" +
            //////////////                            ",[stk_krt_satis_fiyat_2],[stk_krt_satis_fiyat_3],[stk_krt_durum]" +
            //////////////                            ",[stk_krt_tip],[stk_krt_gonderildi],[stk_krt_subede_gorunsun]" +
            //////////////                            ",[stk_krt_yazici],[stk_krt_yazdirilsin],[stk_krt_plu_tanim]" +
            //////////////                            "FROM [stk_krt_tbl] where stk_krt_id=@5";
            //////////////                sqlCom.Parameters.Clear();
            //////////////                sqlCom.Parameters.Add("@5", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////////                string d = dr["sip_temp_id"].ToString();
            //////////////                string iddf = dr["sip_temp_stk_krt_id"].ToString();
            //////////////                SqlDataReader SqlRdr = sqlCom.ExecuteReader();
            //////////////                if (SqlRdr.Read())
            //////////////                {

            //////////////                    //serap deneme 
            //////////////                    string ekstraTutar = baglanti.SqlSonucu("SELECT sum(ekstra_mlzm_ekle_ek_fiyat) " +
            //////////////                            "from ekstra_mlzm_ekle_tbl " +
            //////////////                            "where ekstra_mlzm_ekle_sip_temp_id='" + d + "'" +
            //////////////                            " and ekstra_mlzm_ekle_stk_krt_id='" + iddf + "'");
            //////////////                    if (ekstraTutar == "")
            //////////////                    {
            //////////////                        ekstraTutar = "0";
            //////////////                    }

            //////////////                    string tutar = SqlRdr["stk_krt_satis_fiyat_1"].ToString();
            //////////////                    sqlCon.Close();
            //////////////                    sqlCon.Open();
            //////////////                    sqlCom.CommandText = "update sip_temp_tbl set sip_temp_tutar=(sip_temp_miktar*@1)+" + ekstraTutar + " where sip_temp_id=@2";
            //////////////                    sqlCom.Parameters.Clear();
            //////////////                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = tutar;
            //////////////                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////////                    if (sqlCom.ExecuteNonQuery() < 1)
            //////////////                    {
            //////////////                        sqlCon.Close();
            //////////////                    }
            //////////////                    else
            //////////////                    {
            //////////////                        sqlCon.Close();
            //////////////                    }
            //////////////                }
            //////////////                #endregion
            //////////////            }

            //////////////        }

            //////////////    }
            //////////////    sqlCon.Close();
            //////////////    sqlCon.Open();
            //////////////    sqlCom.CommandText = "select sum (sip_temp_tutar)as toplam from sip_temp_tbl where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'";
            //////////////    sqlCom.Parameters.Clear();
            //////////////    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////    SqlDataReader SqlRdr3 = sqlCom.ExecuteReader();
            //////////////    if (SqlRdr3.Read())
            //////////////    {
            //////////////        string adisyontutar = SqlRdr3[0].ToString();

            //////////////        sqlCon.Close();
            //////////////        sqlCon.Open();
            //////////////        sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@1,sip_detay_tutar=@2 WHERE sip_detay_adisyon_no=@3";
            //////////////        sqlCom.Parameters.Clear();
            //////////////        sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = "1";
            //////////////        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = adisyontutar;
            //////////////        //sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonDeger;
            //////////////        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////        if (sqlCom.ExecuteNonQuery() < 1)
            //////////////        {
            //////////////            sqlCon.Close();
            //////////////        }
            //////////////        else
            //////////////        {
            //////////////            sqlCon.Close();
            //////////////        }

            //////////////    }
            //////////////    printDocument1.PrinterSettings.PrinterName = "ADS1";
            //////////////    printDocument1.Print();
            //////////////}
            //////////////#endregion
            #endregion
            #region masa ise
            if (gonderici=="1")
            {
                Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
                "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
                "sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon,sip_temp_porsiyon_miktar, sum(sip_temp_id)" +
                "from sip_temp_tbl where sip_temp_adisyon_no=@1 " +
                "group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
                "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
                "sip_temp_alt_ad,sip_temp_porsiyon_miktar,sip_temp_kat_id,sip_temp_alt_adisyon";
            sqlCom.Parameters.Clear();
            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            SqlDataAdapter myadpt = new SqlDataAdapter(sqlCom);
            DataSet ds = new DataSet();
            myadpt.Fill(ds);
            DataRowCollection drc = ds.Tables[0].Rows;
            int sayi = drc.Count;
            if (sayi > 0)
            {
                foreach (DataRow dr in drc)
                {

                    if (dr["sip_temp_stk_krt_id"].ToString() == "1")//
                    {
                        #region ürün karýsýk olduðunda buraya bakýlacak
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "SELECT [sip_temp_alt_id],[sip_temp_alt_ust_id]" +
                                    ",[sip_temp_alt_stk_krt_id],[sip_temp_alt_stk_krt_ad],[sip_temp_alt_miktar]" +
                                    ",[sip_temp_alt_tutar],[sip_temp_alt_durum],[sip_temp_alt_saat],[sip_temp_alt_adisyon_no]" +
                                    ",[sip_temp_alt_stk_krt_id] FROM [sip_temp_alt_tbl] where sip_temp_alt_ust_id=@1";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                        SqlDataAdapter myadpt1 = new SqlDataAdapter(sqlCom);
                        DataSet ds1 = new DataSet();
                        myadpt1.Fill(ds1);
                        DataRowCollection drc1 = ds1.Tables[0].Rows;
                        int sayi1 = drc1.Count;
                        if (sayi1 > 0)
                        {
                            foreach (DataRow dr1 in drc1)
                            {
                                sqlCon.Close();
                                sqlCon.Open();
                                sqlCom.CommandText = "SELECT [stk_krt_id],[stk_krt_kod],[stk_krt_ad]" +
                                    ",[stk_krt_brm_id_1],[stk_krt_brm_id_2],[stk_krt_brm_id_3]" +
                                    ",[stk_krt_ozl_kd_id],[stk_krt_satis_fyt_brm_id],[stk_krt_satis_fiyat_1]" +
                                    ",[stk_krt_satis_fiyat_2],[stk_krt_satis_fiyat_3],[stk_krt_durum]" +
                                    ",[stk_krt_tip],[stk_krt_gonderildi],[stk_krt_subede_gorunsun]" +
                                    ",[stk_krt_yazici],[stk_krt_yazdirilsin],[stk_krt_plu_tanim]" +
                                    "FROM [stk_krt_tbl] where stk_krt_id=@1";
                                sqlCom.Parameters.Clear();
                                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr1["sip_temp_alt_stk_krt_id"].ToString();
                                SqlDataReader SqlRdr = sqlCom.ExecuteReader();
                                if (SqlRdr.Read())
                                {

                                    string tutar = SqlRdr["stk_krt_satis_fiyat_1"].ToString();
                                    sqlCon.Close();
                                    sqlCon.Open();
                                    sqlCom.CommandText = "update sip_temp_alt_tbl set sip_temp_alt_tutar=sip_temp_alt_miktar*@1 where sip_temp_alt_id=@2";
                                    sqlCom.Parameters.Clear();
                                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = tutar;
                                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr1["sip_temp_alt_id"].ToString();
                                    if (sqlCom.ExecuteNonQuery() < 1)
                                    {
                                        sqlCon.Close();
                                    }
                                    else
                                    {
                                        sqlCon.Close();
                                    }
                                }
                            }
                            // Karýþýk ürün toplam fiyatý yazýlýyor

                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "select sum(sip_temp_alt_tutar) as toplam from sip_temp_alt_tbl where sip_temp_alt_ust_id=@1";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                            SqlDataReader SqlRdr2 = sqlCom.ExecuteReader();
                            if (SqlRdr2.Read())
                            {
                                string yenitutar = SqlRdr2["toplam"].ToString();
                                sqlCon.Close();
                                sqlCon.Open();
                                sqlCom.CommandText = "update sip_temp_tbl set sip_temp_tutar=@1 where sip_temp_id=@2 ";
                                sqlCom.Parameters.Clear();
                                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = yenitutar;
                                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                if (sqlCom.ExecuteNonQuery() < 1)
                                {
                                    sqlCon.Close();
                                }
                                else
                                {
                                    sqlCon.Close();
                                }

                            }
                            else
                            {
                                sqlCon.Close();
                            }

                        }
                        #endregion
                    }
                    else
                    {
                        //Application.DoEvents();
                        //this.TopMost = false;

                        #region ürün karýþýk deðil se normal ie
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "SELECT [stk_krt_id],[stk_krt_kod],[stk_krt_ad]" +
                                    ",[stk_krt_brm_id_1],[stk_krt_brm_id_2],[stk_krt_brm_id_3]" +
                                    ",[stk_krt_ozl_kd_id],[stk_krt_satis_fyt_brm_id],[stk_krt_satis_fiyat_1]" +
                                    ",[stk_krt_satis_fiyat_2],[stk_krt_satis_fiyat_3],[stk_krt_durum]" +
                                    ",[stk_krt_tip],[stk_krt_gonderildi],[stk_krt_subede_gorunsun]" +
                                    ",[stk_krt_yazici],[stk_krt_yazdirilsin],[stk_krt_plu_tanim]" +
                                    "FROM [stk_krt_tbl] where stk_krt_id=@5";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@5", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                        string d = dr["sip_temp_id"].ToString();
                        string iddf = dr["sip_temp_stk_krt_id"].ToString();
                        SqlDataReader SqlRdr = sqlCom.ExecuteReader();
                        string tutar = "";
                        string ekstraTutar = "";
                        double eksstraTutar = 0;
                        string kampanyatutar = "";
                        if (SqlRdr.Read())
                        {
                            try
                            {
                                //serap deneme 
                                string tarih = DateTime.Now.ToString("MM.dd.yyyy HH:mm:ss");
                                string sql = "SELECT (tbl_happy_hour_alt_urun_tutar) from tbl_happy_hour_alt left join tbl_happy_hour_ust on tbl_happy_hour_ust_id=tbl_happy_hour_alt_ust_id" +
                                " where (tbl_happy_hour_alt_islem_tip='110' or tbl_happy_hour_alt_islem_tip='101' or tbl_happy_hour_alt_islem_tip='100' or tbl_happy_hour_alt_islem_tip='111') and tbl_happy_hour_alt_urun_id='" + iddf + "'and ( getdate() between tbl_happy_hour_bas and tbl_happy_hour_bit )" +
                                "and (" +
                                "convert(datetime,str(datepart(hour,getdate()),2) + ':' + str(datepart(minute,getdate()),2) + ':' + str(datepart(second,getdate()),2))" +
                                " between " +
                                "convert(datetime,str(datepart(hour,tbl_happy_hour_bas),2) + ':' + str(datepart(minute,tbl_happy_hour_bas),2) + ':' + str(datepart(second,tbl_happy_hour_bas),2))" +
                                " and " +
                                "convert(datetime,str(datepart(hour,tbl_happy_hour_bit),2) + ':' + str(datepart(minute,tbl_happy_hour_bit),2) + ':' + str(datepart(second,tbl_happy_hour_bit),2)))";
                                kampanyatutar = baglanti.SqlSonucu(sql);
                                if (kampanyatutar != "0" && kampanyatutar != "" && kampanyatutar != null)
                                {
                                    double sipmiktari = 0;
                                    sipmiktari = Convert.ToDouble(dr["sip_temp_miktar"]);
                                    double sipmiktariporsiyon = 0;
                                    sipmiktariporsiyon = Convert.ToDouble(dr["sip_temp_porsiyon_miktar"]);
                                    double kampanyafiyat = 0;
                                    kampanyafiyat = Convert.ToDouble(kampanyatutar);
                                    tutar = kampanyatutar;
                                }
                                ////else //if (kampanyatutar == "0"||kampanyatutar=="")
                                ////{
                                ekstraTutar = baglanti.SqlSonucu("SELECT sum(ekstra_mlzm_ekle_ek_fiyat) " +
                                    "from ekstra_mlzm_ekle_tbl " +
                                    "where ekstra_mlzm_ekle_sip_temp_id='" + d + "'" +
                                    " and ekstra_mlzm_ekle_stk_krt_id='" + iddf + "'");
                                if (ekstraTutar == "")
                                {
                                    ekstraTutar = "0";
                                    eksstraTutar = Convert.ToDouble(ekstraTutar);

                                }

                                eksstraTutar = Convert.ToDouble(ekstraTutar);
                                double ilktutar = 0;
                                ilktutar = Convert.ToDouble(SqlRdr["stk_krt_satis_fiyat_1"]);
                                double sipmiktar = 0;
                                sipmiktar = Convert.ToDouble(dr["sip_temp_miktar"]);
                                double porssmiktar = 0;
                                porssmiktar = Convert.ToDouble(dr["sip_temp_porsiyon_miktar"]);
                                double indirimlitut;
                                if (kampanyatutar != "")
                                {
                                    indirimlitut = Convert.ToDouble(tutar);
                                }
                                else
                                {
                                    indirimlitut = ilktutar;
                                }
                                double ekstratut = Convert.ToDouble(eksstraTutar);
                                tutar = Convert.ToString(((ekstratut + (sipmiktar * porssmiktar * indirimlitut))));
                                #region zorunlu malzeme
                                string zorunlututari = "";
                                double zorunlututarii;
                                zorunlututari = baglanti.SqlSonucu("SELECT sum(ekstra_urun_mlzm_miktar*ekstra_urun_mlzm_ek_fiyat) " +
                                        "from ekstra_urun_mlzm_tbl " +
                                        "where ekstra_urun_mlzm_stk_krt_id='" + iddf + "' and ekstra_urun_mlzm_zorunlu='1'");
                                if (zorunlututari == "")
                                {
                                    zorunlututari = "0";
                                    zorunlututarii = Convert.ToDouble(zorunlututari);

                                }
                                zorunlututarii = Convert.ToDouble(zorunlututari);
                                double ilktutari = 0;
                                //ilktutar = Convert.ToDouble(SqlRdr["stk_krt_satis_fiyat_1"]);
                                double sipmiktarii = 0;
                                sipmiktar = Convert.ToDouble(dr["sip_temp_miktar"]);
                                double porssmiktari = 0;
                                porssmiktar = Convert.ToDouble(dr["sip_temp_porsiyon_miktar"]);
                                double zortut = Convert.ToDouble(tutar);
                                tutar = Convert.ToString((zortut + zorunlututarii));

                                #endregion
                                /////}
                                sqlCon.Close();
                                sqlCon.Open();
                                sqlCom.CommandText = "update sip_temp_tbl set sip_temp_tutar='" + tutar + "' where sip_temp_id=@2";
                                //(sip_temp_miktar*sip_temp_porsiyon_miktar*@1)+" + ekstraTutar + " 
                                sqlCom.Parameters.Clear();
                                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = tutar;
                                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                if (sqlCom.ExecuteNonQuery() < 1)
                                {
                                    sqlCon.Close();
                                }
                                else
                                {
                                    sqlCon.Close();
                                }
                            }
                            catch (Exception f)
                            {
                                MessageBox.Show(Dil.MetinCevir("Bir Hata oluþtu") + ' ' + f);
                            }

                        }
                        #endregion
                    }

                }

            }
            
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select cr_krt_adisyon_iskonto from cr_krt_tbl where cr_krt_id='" + lblTnmId.Text + "'";
            sqlCom.Parameters.Clear();
            SqlDataReader SqlRdr4 = sqlCom.ExecuteReader();
            if (SqlRdr4.Read())
            {
                iskontoyuzde = SqlRdr4["cr_krt_adisyon_iskonto"].ToString();

            }
            sqlCon.Close();
            sqlCon.Open();
            if (iskontoyuzde == "")
            {
                iskontoyuzde = "0";
            }
            sqlCom.CommandText = "select sum (sip_temp_tutar-(sip_temp_tutar/100*"+iskontoyuzde+"))as toplam,sum(sip_temp_tutar) as gercek from sip_temp_tbl where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'";
            sqlCom.Parameters.Clear();
            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            SqlDataReader SqlRdr3 = sqlCom.ExecuteReader();
            if (SqlRdr3.Read())
            {
                string adisyontutar = SqlRdr3[0].ToString();
                string sontutar = adisyontutari;
                adisyontutari = adisyontutar;
                double realtutar = Convert.ToDouble(SqlRdr3["gercek"]);
                sqlCon.Close();
                sqlCon.Open();
               
                double fark = realtutar - Convert.ToDouble(adisyontutari);
                string indfark = fark.ToString("#,##0.0#");
                
                sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@1,sip_detay_tutar=@2,sip_detay_indirim_tutar=@4 WHERE sip_detay_adisyon_no=@3";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = "1";
                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = realtutar;//adisyontutar;
                sqlCom.Parameters.Add("@4", SqlDbType.VarChar).Value = indfark;//adisyontutar;
                //sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonDeger;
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
            indirimardýtutar = adisyontutari;

            printDocument1.PrinterSettings.PrinterName = frmAnaForm.ads1;// "ADS1";
            printDocument1.Print();
            atananyazici = "";
            }
            #endregion
            #region paket ise
            if (gonderici == "2")
            {
                Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                    "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
                    "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
                    "sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon,sip_temp_porsiyon_miktar, sum(sip_temp_id)" +
                    "from sip_temp_tbl where sip_temp_adisyon_no=@1 " +
                    "group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                    "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
                    "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
                    "sip_temp_alt_ad,sip_temp_porsiyon_miktar,sip_temp_kat_id,sip_temp_alt_adisyon";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataAdapter myadpt = new SqlDataAdapter(sqlCom);
                DataSet ds = new DataSet();
                myadpt.Fill(ds);
                DataRowCollection drc = ds.Tables[0].Rows;
                int sayi = drc.Count;
                if (sayi > 0)
                {
                    foreach (DataRow dr in drc)
                    {

                        if (dr["sip_temp_stk_krt_id"].ToString() == "1")//
                        {
                            #region ürün karýsýk olduðunda buraya bakýlacak
                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "SELECT [sip_temp_alt_id],[sip_temp_alt_ust_id]" +
                                        ",[sip_temp_alt_stk_krt_id],[sip_temp_alt_stk_krt_ad],[sip_temp_alt_miktar]" +
                                        ",[sip_temp_alt_tutar],[sip_temp_alt_durum],[sip_temp_alt_saat],[sip_temp_alt_adisyon_no]" +
                                        ",[sip_temp_alt_stk_krt_id] FROM [sip_temp_alt_tbl] where sip_temp_alt_ust_id=@1";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                            SqlDataAdapter myadpt1 = new SqlDataAdapter(sqlCom);
                            DataSet ds1 = new DataSet();
                            myadpt1.Fill(ds1);
                            DataRowCollection drc1 = ds1.Tables[0].Rows;
                            int sayi1 = drc1.Count;
                            if (sayi1 > 0)
                            {
                                foreach (DataRow dr1 in drc1)
                                {
                                    sqlCon.Close();
                                    sqlCon.Open();
                                    sqlCom.CommandText = "SELECT [stk_krt_id],[stk_krt_kod],[stk_krt_ad]" +
                                        ",[stk_krt_brm_id_1],[stk_krt_brm_id_2],[stk_krt_brm_id_3]" +
                                        ",[stk_krt_ozl_kd_id],[stk_krt_satis_fyt_brm_id],[stk_krt_satis_fiyat_1]" +
                                        ",[stk_krt_satis_fiyat_2],[stk_krt_satis_fiyat_3],[stk_krt_durum]" +
                                        ",[stk_krt_tip],[stk_krt_gonderildi],[stk_krt_subede_gorunsun]" +
                                        ",[stk_krt_yazici],[stk_krt_yazdirilsin],[stk_krt_plu_tanim]" +
                                        "FROM [stk_krt_tbl] where stk_krt_id=@1";
                                    sqlCom.Parameters.Clear();
                                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr1["sip_temp_alt_stk_krt_id"].ToString();
                                    SqlDataReader SqlRdr = sqlCom.ExecuteReader();
                                    if (SqlRdr.Read())
                                    {

                                        string tutar = SqlRdr["stk_krt_satis_fiyat_1"].ToString();
                                        sqlCon.Close();
                                        sqlCon.Open();
                                        sqlCom.CommandText = "update sip_temp_alt_tbl set sip_temp_alt_tutar=sip_temp_alt_miktar*@1 where sip_temp_alt_id=@2";
                                        sqlCom.Parameters.Clear();
                                        sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = tutar;
                                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr1["sip_temp_alt_id"].ToString();
                                        if (sqlCom.ExecuteNonQuery() < 1)
                                        {
                                            sqlCon.Close();
                                        }
                                        else
                                        {
                                            sqlCon.Close();
                                        }
                                    }
                                }
                                // Karýþýk ürün toplam fiyatý yazýlýyor

                                sqlCon.Close();
                                sqlCon.Open();
                                sqlCom.CommandText = "select sum(sip_temp_alt_tutar) as toplam from sip_temp_alt_tbl where sip_temp_alt_ust_id=@1";
                                sqlCom.Parameters.Clear();
                                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                SqlDataReader SqlRdr2 = sqlCom.ExecuteReader();
                                if (SqlRdr2.Read())
                                {
                                    string yenitutar = SqlRdr2["toplam"].ToString();
                                    sqlCon.Close();
                                    sqlCon.Open();
                                    sqlCom.CommandText = "update sip_temp_tbl set sip_temp_tutar=@1 where sip_temp_id=@2 ";
                                    sqlCom.Parameters.Clear();
                                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = yenitutar;
                                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                    if (sqlCom.ExecuteNonQuery() < 1)
                                    {
                                        sqlCon.Close();
                                    }
                                    else
                                    {
                                        sqlCon.Close();
                                    }

                                }
                                else
                                {
                                    sqlCon.Close();
                                }

                            }
                            #endregion
                        }
                        else
                        {
                            //Application.DoEvents();
                            //this.TopMost = false;

                            #region ürün karýþýk deðil se normal ie
                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "SELECT [stk_krt_id],[stk_krt_kod],[stk_krt_ad]" +
                                        ",[stk_krt_brm_id_1],[stk_krt_brm_id_2],[stk_krt_brm_id_3]" +
                                        ",[stk_krt_ozl_kd_id],[stk_krt_satis_fyt_brm_id],[stk_krt_satis_fiyat_1]" +
                                        ",[stk_krt_satis_fiyat_2],[stk_krt_satis_fiyat_3],[stk_krt_durum]" +
                                        ",[stk_krt_tip],[stk_krt_gonderildi],[stk_krt_subede_gorunsun]" +
                                        ",[stk_krt_yazici],[stk_krt_yazdirilsin],[stk_krt_plu_tanim]" +
                                        "FROM [stk_krt_tbl] where stk_krt_id=@5";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@5", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                            string d = dr["sip_temp_id"].ToString();
                            string iddf = dr["sip_temp_stk_krt_id"].ToString();
                            SqlDataReader SqlRdr = sqlCom.ExecuteReader();
                            string tutar = "";
                            string ekstraTutar = "";
                            double eksstraTutar = 0;
                            string kampanyatutar = "";
                            if (SqlRdr.Read())
                            {
                                try
                                {
                                    //serap deneme 
                                    string tarih = DateTime.Now.ToString("MM.dd.yyyy HH:mm:ss");
                                    string sql = "SELECT (tbl_happy_hour_alt_urun_tutar) from tbl_happy_hour_alt left join tbl_happy_hour_ust on tbl_happy_hour_ust_id=tbl_happy_hour_alt_ust_id" +
                                    " where (tbl_happy_hour_alt_islem_tip='001' or tbl_happy_hour_alt_islem_tip='101' or tbl_happy_hour_alt_islem_tip='011' or tbl_happy_hour_alt_islem_tip='111') and ( getdate() between tbl_happy_hour_bas and tbl_happy_hour_bit )" +
                                    "and (" +
                                    "convert(datetime,str(datepart(hour,getdate()),2) + ':' + str(datepart(minute,getdate()),2) + ':' + str(datepart(second,getdate()),2))" +
                                    " between " +
                                    "convert(datetime,str(datepart(hour,tbl_happy_hour_bas),2) + ':' + str(datepart(minute,tbl_happy_hour_bas),2) + ':' + str(datepart(second,tbl_happy_hour_bas),2))" +
                                    " and " +
                                    "convert(datetime,str(datepart(hour,tbl_happy_hour_bit),2) + ':' + str(datepart(minute,tbl_happy_hour_bit),2) + ':' + str(datepart(second,tbl_happy_hour_bit),2)))";
                                    kampanyatutar = baglanti.SqlSonucu(sql);
                                    if (kampanyatutar != "0" && kampanyatutar != "" && kampanyatutar != null)
                                    {
                                        double sipmiktari = 0;
                                        sipmiktari = Convert.ToDouble(dr["sip_temp_miktar"]);
                                        double sipmiktariporsiyon = 0;
                                        sipmiktariporsiyon = Convert.ToDouble(dr["sip_temp_porsiyon_miktar"]);
                                        double kampanyafiyat = 0;
                                        kampanyafiyat = Convert.ToDouble(kampanyatutar);
                                        tutar = kampanyatutar;
                                    }
                                    ////else //if (kampanyatutar == "0"||kampanyatutar=="")
                                    ////{
                                    ekstraTutar = baglanti.SqlSonucu("SELECT sum(ekstra_mlzm_ekle_ek_fiyat) " +
                                        "from ekstra_mlzm_ekle_tbl " +
                                        "where ekstra_mlzm_ekle_sip_temp_id='" + d + "'" +
                                        " and ekstra_mlzm_ekle_stk_krt_id='" + iddf + "'");
                                    if (ekstraTutar == "")
                                    {
                                        ekstraTutar = "0";
                                        eksstraTutar = Convert.ToDouble(ekstraTutar);

                                    }

                                    eksstraTutar = Convert.ToDouble(ekstraTutar);
                                    double ilktutar = 0;
                                    ilktutar = Convert.ToDouble(SqlRdr["stk_krt_satis_fiyat_1"]);
                                    double sipmiktar = 0;
                                    sipmiktar = Convert.ToDouble(dr["sip_temp_miktar"]);
                                    double porssmiktar = 0;
                                    porssmiktar = Convert.ToDouble(dr["sip_temp_porsiyon_miktar"]);
                                    double indirimlitut;
                                    if (kampanyatutar != "")
                                    {
                                        indirimlitut = Convert.ToDouble(tutar);
                                    }
                                    else
                                    {
                                        indirimlitut = ilktutar;
                                    }
                                    double ekstratut = Convert.ToDouble(eksstraTutar);
                                    tutar = Convert.ToString(((ekstratut + (sipmiktar * porssmiktar * indirimlitut))));
                                    #region zorunlu malzeme
                                    string zorunlututari = "";
                                    double zorunlututarii;
                                    zorunlututari = baglanti.SqlSonucu("SELECT sum(ekstra_urun_mlzm_miktar*ekstra_urun_mlzm_ek_fiyat) " +
                                            "from ekstra_urun_mlzm_tbl " +
                                            "where ekstra_urun_mlzm_stk_krt_id='" + iddf + "' and ekstra_urun_mlzm_zorunlu='1'");
                                    if (zorunlututari == "")
                                    {
                                        zorunlututari = "0";
                                        zorunlututarii = Convert.ToDouble(zorunlututari);

                                    }
                                    zorunlututarii = Convert.ToDouble(zorunlututari);
                                    double ilktutari = 0;
                                    //ilktutar = Convert.ToDouble(SqlRdr["stk_krt_satis_fiyat_1"]);
                                    double sipmiktarii = 0;
                                    sipmiktar = Convert.ToDouble(dr["sip_temp_miktar"]);
                                    double porssmiktari = 0;
                                    porssmiktar = Convert.ToDouble(dr["sip_temp_porsiyon_miktar"]);
                                    double zortut = Convert.ToDouble(tutar);
                                    tutar = Convert.ToString((zortut + zorunlututarii));

                                    #endregion
                                    /////}
                                    sqlCon.Close();
                                    sqlCon.Open();
                                    sqlCom.CommandText = "update sip_temp_tbl set sip_temp_tutar='" + tutar + "' where sip_temp_id=@2";
                                    //(sip_temp_miktar*sip_temp_porsiyon_miktar*@1)+" + ekstraTutar + " 
                                    sqlCom.Parameters.Clear();
                                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = tutar;
                                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                    if (sqlCom.ExecuteNonQuery() < 1)
                                    {
                                        sqlCon.Close();
                                    }
                                    else
                                    {
                                        sqlCon.Close();
                                    }
                                }
                                catch (Exception f)
                                {
                                    MessageBox.Show(Dil.MetinCevir("Bir Hata oluþtu") + ' ' + f);
                                }

                            }
                            #endregion
                        }

                    }

                }
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "select cr_krt_adisyon_iskonto from cr_krt_tbl where cr_krt_id='" + lblTnmId.Text + "'";
                sqlCom.Parameters.Clear();
                SqlDataReader SqlRdr4 = sqlCom.ExecuteReader();
                if (SqlRdr4.Read())
                {
                    iskontoyuzde = SqlRdr4["cr_krt_adisyon_iskonto"].ToString();

                }
                sqlCon.Close();
                sqlCon.Open();
                if (iskontoyuzde == "")
                {
                    iskontoyuzde = "0";
                }
                sqlCom.CommandText = "select sum (sip_temp_tutar-(sip_temp_tutar/100*" + iskontoyuzde + "))as toplam,sum(sip_temp_tutar) as gercek from sip_temp_tbl where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataReader SqlRdr3 = sqlCom.ExecuteReader();
                if (SqlRdr3.Read())
                {
                    string adisyontutar = SqlRdr3[0].ToString();
                    string sontutar = adisyontutari;
                    adisyontutari = adisyontutar;
                    double realtutar = Convert.ToDouble(SqlRdr3["gercek"]);
                    sqlCon.Close();
                    sqlCon.Open();

                    double fark = realtutar - Convert.ToDouble(adisyontutari);
                    string indfark = fark.ToString("#,##0.0#");
                    
                    sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@1,sip_detay_tutar=@2,sip_detay_indirim_tutar=@4 WHERE sip_detay_adisyon_no=@3";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = "1";
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = realtutar;//adisyontutar;
                    sqlCom.Parameters.Add("@4", SqlDbType.VarChar).Value = indfark;//adisyontutar;
                    //sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonDeger;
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
                indirimardýtutar = adisyontutari;

                printDocument2.PrinterSettings.PrinterName = frmAnaForm.ads1;// "ADS1";
                atananyazici = "";
                printDocument2.Print();
            }
            #endregion
            #region hýzlý satýs ise
            if (gonderici=="3")
            {
                Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
                "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
                "sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon,sip_temp_porsiyon_miktar, sum(sip_temp_id)" +
                "from sip_temp_tbl where sip_temp_adisyon_no=@1 " +
                "group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
                "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
                "sip_temp_alt_ad,sip_temp_porsiyon_miktar,sip_temp_kat_id,sip_temp_alt_adisyon";
            sqlCom.Parameters.Clear();
            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            SqlDataAdapter myadpt = new SqlDataAdapter(sqlCom);
            DataSet ds = new DataSet();
            myadpt.Fill(ds);
            DataRowCollection drc = ds.Tables[0].Rows;
            int sayi = drc.Count;
            if (sayi > 0)
            {
                foreach (DataRow dr in drc)
                {

                    if (dr["sip_temp_stk_krt_id"].ToString() == "1")//
                    {
                        #region ürün karýsýk olduðunda buraya bakýlacak
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "SELECT [sip_temp_alt_id],[sip_temp_alt_ust_id]" +
                                    ",[sip_temp_alt_stk_krt_id],[sip_temp_alt_stk_krt_ad],[sip_temp_alt_miktar]" +
                                    ",[sip_temp_alt_tutar],[sip_temp_alt_durum],[sip_temp_alt_saat],[sip_temp_alt_adisyon_no]" +
                                    ",[sip_temp_alt_stk_krt_id] FROM [sip_temp_alt_tbl] where sip_temp_alt_ust_id=@1";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                        SqlDataAdapter myadpt1 = new SqlDataAdapter(sqlCom);
                        DataSet ds1 = new DataSet();
                        myadpt1.Fill(ds1);
                        DataRowCollection drc1 = ds1.Tables[0].Rows;
                        int sayi1 = drc1.Count;
                        if (sayi1 > 0)
                        {
                            foreach (DataRow dr1 in drc1)
                            {
                                sqlCon.Close();
                                sqlCon.Open();
                                sqlCom.CommandText = "SELECT [stk_krt_id],[stk_krt_kod],[stk_krt_ad]" +
                                    ",[stk_krt_brm_id_1],[stk_krt_brm_id_2],[stk_krt_brm_id_3]" +
                                    ",[stk_krt_ozl_kd_id],[stk_krt_satis_fyt_brm_id],[stk_krt_satis_fiyat_1]" +
                                    ",[stk_krt_satis_fiyat_2],[stk_krt_satis_fiyat_3],[stk_krt_durum]" +
                                    ",[stk_krt_tip],[stk_krt_gonderildi],[stk_krt_subede_gorunsun]" +
                                    ",[stk_krt_yazici],[stk_krt_yazdirilsin],[stk_krt_plu_tanim]" +
                                    "FROM [stk_krt_tbl] where stk_krt_id=@1";
                                sqlCom.Parameters.Clear();
                                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr1["sip_temp_alt_stk_krt_id"].ToString();
                                SqlDataReader SqlRdr = sqlCom.ExecuteReader();
                                if (SqlRdr.Read())
                                {

                                    string tutar = SqlRdr["stk_krt_satis_fiyat_1"].ToString();
                                    sqlCon.Close();
                                    sqlCon.Open();
                                    sqlCom.CommandText = "update sip_temp_alt_tbl set sip_temp_alt_tutar=sip_temp_alt_miktar*@1 where sip_temp_alt_id=@2";
                                    sqlCom.Parameters.Clear();
                                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = tutar;
                                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr1["sip_temp_alt_id"].ToString();
                                    if (sqlCom.ExecuteNonQuery() < 1)
                                    {
                                        sqlCon.Close();
                                    }
                                    else
                                    {
                                        sqlCon.Close();
                                    }
                                }
                            }
                            // Karýþýk ürün toplam fiyatý yazýlýyor

                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCom.CommandText = "select sum(sip_temp_alt_tutar) as toplam from sip_temp_alt_tbl where sip_temp_alt_ust_id=@1";
                            sqlCom.Parameters.Clear();
                            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                            SqlDataReader SqlRdr2 = sqlCom.ExecuteReader();
                            if (SqlRdr2.Read())
                            {
                                string yenitutar = SqlRdr2["toplam"].ToString();
                                sqlCon.Close();
                                sqlCon.Open();
                                sqlCom.CommandText = "update sip_temp_tbl set sip_temp_tutar=@1 where sip_temp_id=@2 ";
                                sqlCom.Parameters.Clear();
                                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = yenitutar;
                                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                if (sqlCom.ExecuteNonQuery() < 1)
                                {
                                    sqlCon.Close();
                                }
                                else
                                {
                                    sqlCon.Close();
                                }

                            }
                            else
                            {
                                sqlCon.Close();
                            }

                        }
                        #endregion
                    }
                    else
                    {
                        //Application.DoEvents();
                        //this.TopMost = false;

                        #region ürün karýþýk deðil se normal ie
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCom.CommandText = "SELECT [stk_krt_id],[stk_krt_kod],[stk_krt_ad]" +
                                    ",[stk_krt_brm_id_1],[stk_krt_brm_id_2],[stk_krt_brm_id_3]" +
                                    ",[stk_krt_ozl_kd_id],[stk_krt_satis_fyt_brm_id],[stk_krt_satis_fiyat_1]" +
                                    ",[stk_krt_satis_fiyat_2],[stk_krt_satis_fiyat_3],[stk_krt_durum]" +
                                    ",[stk_krt_tip],[stk_krt_gonderildi],[stk_krt_subede_gorunsun]" +
                                    ",[stk_krt_yazici],[stk_krt_yazdirilsin],[stk_krt_plu_tanim]" +
                                    "FROM [stk_krt_tbl] where stk_krt_id=@5";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@5", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                        string d = dr["sip_temp_id"].ToString();
                        string iddf = dr["sip_temp_stk_krt_id"].ToString();
                        SqlDataReader SqlRdr = sqlCom.ExecuteReader();
                        string tutar = "";
                        string ekstraTutar = "";
                        double eksstraTutar = 0;
                        string kampanyatutar = "";
                        if (SqlRdr.Read())
                        {
                            try
                            {
                                //serap deneme 
                                string tarih = DateTime.Now.ToString("MM.dd.yyyy HH:mm:ss");
                                string sql = "SELECT (tbl_happy_hour_alt_urun_tutar) from tbl_happy_hour_alt left join tbl_happy_hour_ust on tbl_happy_hour_ust_id=tbl_happy_hour_alt_ust_id" +
                                " where (tbl_happy_hour_alt_islem_tip='010' or tbl_happy_hour_alt_islem_tip='110' or tbl_happy_hour_alt_islem_tip='011' or tbl_happy_hour_alt_islem_tip='111') and ( getdate() between tbl_happy_hour_bas and tbl_happy_hour_bit )" +
                                "and (" +
                                "convert(datetime,str(datepart(hour,getdate()),2) + ':' + str(datepart(minute,getdate()),2) + ':' + str(datepart(second,getdate()),2))" +
                                " between " +
                                "convert(datetime,str(datepart(hour,tbl_happy_hour_bas),2) + ':' + str(datepart(minute,tbl_happy_hour_bas),2) + ':' + str(datepart(second,tbl_happy_hour_bas),2))" +
                                " and " +
                                "convert(datetime,str(datepart(hour,tbl_happy_hour_bit),2) + ':' + str(datepart(minute,tbl_happy_hour_bit),2) + ':' + str(datepart(second,tbl_happy_hour_bit),2)))";
                                kampanyatutar = baglanti.SqlSonucu(sql);
                                if (kampanyatutar != "0" && kampanyatutar != "" && kampanyatutar != null)
                                {
                                    double sipmiktari = 0;
                                    sipmiktari = Convert.ToDouble(dr["sip_temp_miktar"]);
                                    double sipmiktariporsiyon = 0;
                                    sipmiktariporsiyon = Convert.ToDouble(dr["sip_temp_porsiyon_miktar"]);
                                    double kampanyafiyat = 0;
                                    kampanyafiyat = Convert.ToDouble(kampanyatutar);
                                    tutar = kampanyatutar;
                                }
                                ////else //if (kampanyatutar == "0"||kampanyatutar=="")
                                ////{
                                ekstraTutar = baglanti.SqlSonucu("SELECT sum(ekstra_mlzm_ekle_ek_fiyat) " +
                                    "from ekstra_mlzm_ekle_tbl " +
                                    "where ekstra_mlzm_ekle_sip_temp_id='" + d + "'" +
                                    " and ekstra_mlzm_ekle_stk_krt_id='" + iddf + "'");
                                if (ekstraTutar == "")
                                {
                                    ekstraTutar = "0";
                                    eksstraTutar = Convert.ToDouble(ekstraTutar);

                                }

                                eksstraTutar = Convert.ToDouble(ekstraTutar);
                                double ilktutar = 0;
                                ilktutar = Convert.ToDouble(SqlRdr["stk_krt_satis_fiyat_1"]);
                                double sipmiktar = 0;
                                sipmiktar = Convert.ToDouble(dr["sip_temp_miktar"]);
                                double porssmiktar = 0;
                                porssmiktar = Convert.ToDouble(dr["sip_temp_porsiyon_miktar"]);
                                double indirimlitut;
                                if (kampanyatutar != "")
                                {
                                    indirimlitut = Convert.ToDouble(tutar);
                                }
                                else
                                {
                                    indirimlitut = ilktutar;
                                }
                                double ekstratut = Convert.ToDouble(eksstraTutar);
                                tutar = Convert.ToString(((ekstratut + (sipmiktar * porssmiktar * indirimlitut))));
                                #region zorunlu malzeme
                                string zorunlututari = "";
                                double zorunlututarii;
                                zorunlututari = baglanti.SqlSonucu("SELECT sum(ekstra_urun_mlzm_miktar*ekstra_urun_mlzm_ek_fiyat) " +
                                        "from ekstra_urun_mlzm_tbl " +
                                        "where ekstra_urun_mlzm_stk_krt_id='" + iddf + "' and ekstra_urun_mlzm_zorunlu='1'");
                                if (zorunlututari == "")
                                {
                                    zorunlututari = "0";
                                    zorunlututarii = Convert.ToDouble(zorunlututari);

                                }
                                zorunlututarii = Convert.ToDouble(zorunlututari);
                                double ilktutari = 0;
                                //ilktutar = Convert.ToDouble(SqlRdr["stk_krt_satis_fiyat_1"]);
                                double sipmiktarii = 0;
                                sipmiktar = Convert.ToDouble(dr["sip_temp_miktar"]);
                                double porssmiktari = 0;
                                porssmiktar = Convert.ToDouble(dr["sip_temp_porsiyon_miktar"]);
                                double zortut = Convert.ToDouble(tutar);
                                tutar = Convert.ToString((zortut + zorunlututarii));

                                #endregion
                                /////}
                                sqlCon.Close();
                                sqlCon.Open();
                                sqlCom.CommandText = "update sip_temp_tbl set sip_temp_tutar='" + tutar + "' where sip_temp_id=@2";
                                //(sip_temp_miktar*sip_temp_porsiyon_miktar*@1)+" + ekstraTutar + " 
                                sqlCom.Parameters.Clear();
                                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = tutar;
                                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                if (sqlCom.ExecuteNonQuery() < 1)
                                {
                                    sqlCon.Close();
                                }
                                else
                                {
                                    sqlCon.Close();
                                }
                            }
                            catch (Exception f)
                            {
                                MessageBox.Show(Dil.MetinCevir("Bir Hata oluþtu") + ' ' + f);
                            }

                        }
                        #endregion
                    }

                }

            }
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.Parameters.Clear();
            sqlCom.CommandText = "select cr_krt_adisyon_iskonto from cr_krt_tbl where cr_krt_id='" + lblTnmId.Text + "'";
            SqlDataReader SqlRdr4 = sqlCom.ExecuteReader();
            if (SqlRdr4.Read())
            {
                iskontoyuzde = SqlRdr4["cr_krt_adisyon_iskonto"].ToString();

            }
            sqlCon.Close();
            sqlCon.Open();
            if (iskontoyuzde == "")
            {
                iskontoyuzde = "0";
            }
            sqlCom.CommandText = "select sum (sip_temp_tutar-(sip_temp_tutar/100*" + iskontoyuzde + "))as toplam,sum(sip_temp_tutar) as gercek from sip_temp_tbl where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'";
            sqlCom.Parameters.Clear();
            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            SqlDataReader SqlRdr3 = sqlCom.ExecuteReader();
            if (SqlRdr3.Read())
            {
                string adisyontutar = SqlRdr3[0].ToString();
                string sontutar = adisyontutari;
                adisyontutari = adisyontutar;
                double realtutar = Convert.ToDouble(SqlRdr3["gercek"]);
                sqlCon.Close();
                sqlCon.Open();

                double fark = realtutar - Convert.ToDouble(adisyontutari);
                string indfark = fark.ToString("#,##0.0#");
               
                sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@1,sip_detay_tutar=@2,sip_detay_indirim_tutar=@4 WHERE sip_detay_adisyon_no=@3";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = "1";
                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = realtutar;//adisyontutar;
                sqlCom.Parameters.Add("@4", SqlDbType.VarChar).Value = indfark;//adisyontutar;
                //sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonDeger;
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
            indirimardýtutar = adisyontutari;
            printDocument3.PrinterSettings.PrinterName = frmAnaForm.ads1;// "ADS1";
            atananyazici = "";
            printDocument3.Print();
            }
            #endregion
            #region sip_detay_crk_krt_id düzenle
            if (sqlCon.State==ConnectionState.Open)
            {
                sqlCon.Close();
            }
            sqlCon.Open();
            sqlCom.Parameters.Clear();
            sqlCom.CommandText = "update sip_detay_tbl set sip_detay_cr_krt_id='"+lblTnmId.Text+"' where sip_detay_adisyon_no='"+frmAnaForm.adisyonNo+"'";
            sqlCom.ExecuteNonQuery();
            sqlCon.Close();
            #endregion
        }
        private void printDocument3_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            #region old code
            ////////////////{
            ////////////////    sqlCon.Close();
            ////////////////    sqlCon.Open();
            ////////////////    #region tasarýmý çek
            ////////////////    sqlCom.CommandText = "select [tbl_adisyon_dizayn_id],[tbl_adisyon_dizayn_tip_id]," +
            ////////////////       " [tbl_adisyon_dizayn_1],[tbl_adisyon_dizayn_2],[tbl_adisyon_dizayn_3],[tbl_adisyon_dizayn_4]" +
            ////////////////       ",[tbl_adisyon_dizayn_5],[tbl_adisyon_dizayn_6],[tbl_adisyon_dizayn_7],[tbl_adisyon_dizayn_8]" +
            ////////////////       ",[tbl_adisyon_dizayn_9],[tbl_adisyon_dizayn_10],[tbl_adisyon_dizayn_11],[tbl_adisyon_dizayn_12]" +
            ////////////////       ",[tbl_adisyon_dizayn_13],[tbl_adisyon_dizayn_14],[tbl_adisyon_dizayn_15],[tbl_adisyon_dizayn_16]" +
            ////////////////       ",[tbl_adisyon_dizayn_17],[tbl_adisyon_dizayn_18],[tbl_adisyon_dizayn_19],[tbl_adisyon_dizayn_20]" +
            ////////////////       ",[tbl_adisyon_dizayn_21],[tbl_adisyon_dizayn_22],[tbl_adisyon_dizayn_23],[tbl_adisyon_dizayn_24]" +
            ////////////////       ",[tbl_adisyon_dizayn_25],[tbl_adisyon_dizayn_26],[tbl_adisyon_dizayn_27],[tbl_adisyon_dizayn_28]" +
            ////////////////       ",[tbl_adisyon_dizayn_29],[tbl_adisyon_dizayn_30],[tbl_adisyon_dizayn_31],[tbl_adisyon_dizayn_32]" +
            ////////////////       ",[tbl_adisyon_dizayn_33],[tbl_adisyon_dizayn_34],[tbl_adisyon_dizayn_35],[tbl_adisyon_dizayn_36]" +
            ////////////////       ",[tbl_adisyon_dizayn_37],[tbl_adisyon_dizayn_38],[tbl_adisyon_dizayn_39],[tbl_adisyon_dizayn_40]" +
            ////////////////       ",[tbl_adisyon_dizayn_41],[tbl_adisyon_dizayn_42],[tbl_adisyon_dizayn_43],[tbl_adisyon_dizayn_44]" +
            ////////////////       ",[tbl_adisyon_dizayn_45],[tbl_adisyon_dizayn_46],[tbl_adisyon_dizayn_47],[tbl_adisyon_dizayn_48]" +
            ////////////////       ",[tbl_adisyon_dizayn_49],[tbl_adisyon_dizayn_50],[tbl_adisyon_dizayn_51],[tbl_adisyon_dizayn_52]" +
            ////////////////       ",[tbl_adisyon_dizayn_53],[tbl_adisyon_dizayn_54],[tbl_adisyon_dizayn_55],[tbl_adisyon_dizayn_56]" +
            ////////////////       ",[tbl_adisyon_dizayn_57],[tbl_adisyon_dizayn_58],[tbl_adisyon_dizayn_59],[tbl_adisyon_dizayn_60]" +
            ////////////////       ",[tbl_adisyon_dizayn_61],[tbl_adisyon_dizayn_62],[tbl_adisyon_dizayn_63],[tbl_adisyon_dizayn_64]" +
            ////////////////       ",[tbl_adisyon_dizayn_65],[tbl_adisyon_dizayn_66],[tbl_adisyon_dizayn_67],[tbl_adisyon_dizayn_68]" +
            ////////////////       ",[tbl_adisyon_dizayn_69],[tbl_adisyon_dizayn_70],[tbl_adisyon_dizayn_71],[tbl_adisyon_dizayn_72]" +
            ////////////////       ",[tbl_adisyon_dizayn_73],[tbl_adisyon_dizayn_74],[tbl_adisyon_dizayn_75],[tbl_adisyon_dizayn_76]" +
            ////////////////       ",[tbl_adisyon_dizayn_77],[tbl_adisyon_dizayn_78],[tbl_adisyon_dizayn_79],[tbl_adisyon_dizayn_80]" +
            ////////////////       ",[tbl_adisyon_dizayn_81],[tbl_adisyon_dizayn_82],[tbl_adisyon_dizayn_83],[tbl_adisyon_dizayn_84]" +
            ////////////////       ",[tbl_adisyon_dizayn_90],[tbl_adisyon_dizayn_91],[tbl_adisyon_dizayn_92],[tbl_adisyon_dizayn_93]," +
            ////////////////       "[tbl_adisyon_dizayn_94],[tbl_adisyon_dizayn_95],[tbl_adisyon_dizayn_96],[tbl_adisyon_dizayn_97]," +
            ////////////////       "[tbl_adisyon_dizayn_98],[tbl_adisyon_dizayn_99],[tbl_adisyon_dizayn_100],[tbl_adisyon_dizayn_101]" +
            ////////////////       ",[tbl_adisyon_dizayn_85],[tbl_adisyon_dizayn_86],[tbl_adisyon_dizayn_87] " +
            ////////////////       "FROM [tbl_adisyon_dizayn] where tbl_adisyon_varsayilan='1' and " +
            ////////////////       "tbl_adisyon_dizayn_tip_id='2' and tbl_adisyon_dizayn_durum='1'";
            ////////////////    #endregion
            ////////////////    SqlDataReader mysqlrdrprint = sqlCom.ExecuteReader();
            ////////////////    if (mysqlrdrprint.Read())
            ////////////////    {
            ////////////////        #region
            ////////////////        string dizayn1 = mysqlrdrprint["tbl_adisyon_dizayn_1"].ToString();
            ////////////////        string dizayn2 = mysqlrdrprint["tbl_adisyon_dizayn_2"].ToString();
            ////////////////        string dizayn3 = mysqlrdrprint["tbl_adisyon_dizayn_3"].ToString();
            ////////////////        string dizayn4 = mysqlrdrprint["tbl_adisyon_dizayn_4"].ToString();
            ////////////////        string dizayn5 = mysqlrdrprint["tbl_adisyon_dizayn_5"].ToString();
            ////////////////        string dizayn6 = mysqlrdrprint["tbl_adisyon_dizayn_6"].ToString();
            ////////////////        string dizayn7 = mysqlrdrprint["tbl_adisyon_dizayn_7"].ToString();
            ////////////////        string dizayn8 = mysqlrdrprint["tbl_adisyon_dizayn_8"].ToString();
            ////////////////        string dizayn9 = mysqlrdrprint["tbl_adisyon_dizayn_9"].ToString();
            ////////////////        string dizayn10 = mysqlrdrprint["tbl_adisyon_dizayn_10"].ToString();
            ////////////////        string dizayn11 = mysqlrdrprint["tbl_adisyon_dizayn_11"].ToString();
            ////////////////        string dizayn12 = mysqlrdrprint["tbl_adisyon_dizayn_12"].ToString();
            ////////////////        string dizayn13 = mysqlrdrprint["tbl_adisyon_dizayn_13"].ToString();
            ////////////////        string dizayn14 = mysqlrdrprint["tbl_adisyon_dizayn_14"].ToString();
            ////////////////        string dizayn15 = mysqlrdrprint["tbl_adisyon_dizayn_15"].ToString();
            ////////////////        string dizayn16 = mysqlrdrprint["tbl_adisyon_dizayn_16"].ToString();
            ////////////////        string dizayn17 = mysqlrdrprint["tbl_adisyon_dizayn_17"].ToString();
            ////////////////        string dizayn18 = mysqlrdrprint["tbl_adisyon_dizayn_18"].ToString();
            ////////////////        string dizayn19 = mysqlrdrprint["tbl_adisyon_dizayn_19"].ToString();
            ////////////////        string dizayn20 = mysqlrdrprint["tbl_adisyon_dizayn_20"].ToString();
            ////////////////        string dizayn21 = mysqlrdrprint["tbl_adisyon_dizayn_21"].ToString();
            ////////////////        string dizayn22 = mysqlrdrprint["tbl_adisyon_dizayn_22"].ToString();
            ////////////////        string dizayn23 = mysqlrdrprint["tbl_adisyon_dizayn_23"].ToString();
            ////////////////        string dizayn24 = mysqlrdrprint["tbl_adisyon_dizayn_24"].ToString();
            ////////////////        string dizayn25 = mysqlrdrprint["tbl_adisyon_dizayn_25"].ToString();
            ////////////////        string dizayn26 = mysqlrdrprint["tbl_adisyon_dizayn_26"].ToString();
            ////////////////        string dizayn27 = mysqlrdrprint["tbl_adisyon_dizayn_27"].ToString();
            ////////////////        string dizayn28 = mysqlrdrprint["tbl_adisyon_dizayn_28"].ToString();
            ////////////////        string dizayn29 = mysqlrdrprint["tbl_adisyon_dizayn_29"].ToString();
            ////////////////        string dizayn30 = mysqlrdrprint["tbl_adisyon_dizayn_30"].ToString();
            ////////////////        string dizayn31 = mysqlrdrprint["tbl_adisyon_dizayn_31"].ToString();
            ////////////////        string dizayn32 = mysqlrdrprint["tbl_adisyon_dizayn_32"].ToString();
            ////////////////        string dizayn33 = mysqlrdrprint["tbl_adisyon_dizayn_33"].ToString();
            ////////////////        string dizayn34 = mysqlrdrprint["tbl_adisyon_dizayn_34"].ToString();
            ////////////////        string dizayn35 = mysqlrdrprint["tbl_adisyon_dizayn_35"].ToString();
            ////////////////        string dizayn36 = mysqlrdrprint["tbl_adisyon_dizayn_36"].ToString();
            ////////////////        string dizayn37 = mysqlrdrprint["tbl_adisyon_dizayn_37"].ToString();
            ////////////////        string dizayn38 = mysqlrdrprint["tbl_adisyon_dizayn_38"].ToString();
            ////////////////        string dizayn39 = mysqlrdrprint["tbl_adisyon_dizayn_39"].ToString();
            ////////////////        string dizayn40 = mysqlrdrprint["tbl_adisyon_dizayn_40"].ToString();
            ////////////////        string dizayn41 = mysqlrdrprint["tbl_adisyon_dizayn_41"].ToString();
            ////////////////        string dizayn42 = mysqlrdrprint["tbl_adisyon_dizayn_42"].ToString();
            ////////////////        string dizayn43 = mysqlrdrprint["tbl_adisyon_dizayn_43"].ToString();
            ////////////////        string dizayn44 = mysqlrdrprint["tbl_adisyon_dizayn_44"].ToString();
            ////////////////        string dizayn45 = mysqlrdrprint["tbl_adisyon_dizayn_45"].ToString();
            ////////////////        string dizayn46 = mysqlrdrprint["tbl_adisyon_dizayn_46"].ToString();
            ////////////////        string dizayn47 = mysqlrdrprint["tbl_adisyon_dizayn_47"].ToString();
            ////////////////        string dizayn48 = mysqlrdrprint["tbl_adisyon_dizayn_48"].ToString();
            ////////////////        string dizayn49 = mysqlrdrprint["tbl_adisyon_dizayn_49"].ToString();
            ////////////////        string dizayn50 = mysqlrdrprint["tbl_adisyon_dizayn_50"].ToString();
            ////////////////        string dizayn51 = mysqlrdrprint["tbl_adisyon_dizayn_51"].ToString();
            ////////////////        string dizayn52 = mysqlrdrprint["tbl_adisyon_dizayn_52"].ToString();
            ////////////////        string dizayn53 = mysqlrdrprint["tbl_adisyon_dizayn_53"].ToString();
            ////////////////        string dizayn54 = mysqlrdrprint["tbl_adisyon_dizayn_54"].ToString();
            ////////////////        string dizayn55 = mysqlrdrprint["tbl_adisyon_dizayn_55"].ToString();
            ////////////////        string dizayn56 = mysqlrdrprint["tbl_adisyon_dizayn_56"].ToString();
            ////////////////        string dizayn57 = mysqlrdrprint["tbl_adisyon_dizayn_57"].ToString();
            ////////////////        string dizayn58 = mysqlrdrprint["tbl_adisyon_dizayn_58"].ToString();
            ////////////////        string dizayn59 = mysqlrdrprint["tbl_adisyon_dizayn_59"].ToString();
            ////////////////        string dizayn60 = mysqlrdrprint["tbl_adisyon_dizayn_60"].ToString();
            ////////////////        string dizayn61 = mysqlrdrprint["tbl_adisyon_dizayn_61"].ToString();
            ////////////////        string dizayn62 = mysqlrdrprint["tbl_adisyon_dizayn_62"].ToString();
            ////////////////        string dizayn63 = mysqlrdrprint["tbl_adisyon_dizayn_63"].ToString();
            ////////////////        string dizayn64 = mysqlrdrprint["tbl_adisyon_dizayn_64"].ToString();
            ////////////////        string dizayn65 = mysqlrdrprint["tbl_adisyon_dizayn_65"].ToString();
            ////////////////        string dizayn66 = mysqlrdrprint["tbl_adisyon_dizayn_66"].ToString();
            ////////////////        string dizayn67 = mysqlrdrprint["tbl_adisyon_dizayn_67"].ToString();
            ////////////////        string dizayn68 = mysqlrdrprint["tbl_adisyon_dizayn_68"].ToString();
            ////////////////        string dizayn69 = mysqlrdrprint["tbl_adisyon_dizayn_69"].ToString();
            ////////////////        string dizayn70 = mysqlrdrprint["tbl_adisyon_dizayn_70"].ToString();
            ////////////////        string dizayn71 = mysqlrdrprint["tbl_adisyon_dizayn_71"].ToString();
            ////////////////        string dizayn72 = mysqlrdrprint["tbl_adisyon_dizayn_72"].ToString();
            ////////////////        string dizayn73 = mysqlrdrprint["tbl_adisyon_dizayn_73"].ToString();
            ////////////////        string dizayn74 = mysqlrdrprint["tbl_adisyon_dizayn_74"].ToString();
            ////////////////        string dizayn75 = mysqlrdrprint["tbl_adisyon_dizayn_75"].ToString();
            ////////////////        string dizayn76 = mysqlrdrprint["tbl_adisyon_dizayn_76"].ToString();
            ////////////////        string dizayn77 = mysqlrdrprint["tbl_adisyon_dizayn_77"].ToString();
            ////////////////        string dizayn78 = mysqlrdrprint["tbl_adisyon_dizayn_78"].ToString();
            ////////////////        string dizayn79 = mysqlrdrprint["tbl_adisyon_dizayn_79"].ToString();
            ////////////////        string dizayn80 = mysqlrdrprint["tbl_adisyon_dizayn_80"].ToString();
            ////////////////        string dizayn81 = mysqlrdrprint["tbl_adisyon_dizayn_81"].ToString();
            ////////////////        string dizayn82 = mysqlrdrprint["tbl_adisyon_dizayn_82"].ToString();
            ////////////////        string dizayn83 = mysqlrdrprint["tbl_adisyon_dizayn_83"].ToString();
            ////////////////        string dizayn84 = mysqlrdrprint["tbl_adisyon_dizayn_84"].ToString();
            ////////////////        string dizayn90 = mysqlrdrprint["tbl_adisyon_dizayn_90"].ToString();
            ////////////////        string dizayn91 = mysqlrdrprint["tbl_adisyon_dizayn_91"].ToString();
            ////////////////        string dizayn92 = mysqlrdrprint["tbl_adisyon_dizayn_92"].ToString();
            ////////////////        string dizayn93 = mysqlrdrprint["tbl_adisyon_dizayn_93"].ToString();
            ////////////////        string dizayn94 = mysqlrdrprint["tbl_adisyon_dizayn_94"].ToString();
            ////////////////        string dizayn95 = mysqlrdrprint["tbl_adisyon_dizayn_95"].ToString();
            ////////////////        string dizayn96 = mysqlrdrprint["tbl_adisyon_dizayn_96"].ToString();
            ////////////////        string dizayn97 = mysqlrdrprint["tbl_adisyon_dizayn_97"].ToString();
            ////////////////        string dizayn98 = mysqlrdrprint["tbl_adisyon_dizayn_98"].ToString();
            ////////////////        string dizayn99 = mysqlrdrprint["tbl_adisyon_dizayn_99"].ToString();
            ////////////////        string dizayn100 = mysqlrdrprint["tbl_adisyon_dizayn_100"].ToString();
            ////////////////        string dizayn101 = mysqlrdrprint["tbl_adisyon_dizayn_101"].ToString();
            ////////////////        #endregion
            ////////////////        StringFormat drawFormat = new StringFormat();
            ////////////////        drawFormat.FormatFlags = StringFormatFlags.DisplayFormatControl;
            ////////////////        #region adisyon bastýrýrlýyor
            ////////////////        Font font = new Font("arial", 9);//Times New Roman-Arial
            ////////////////        Brush siyah;
            ////////////////        siyah = Brushes.Black;
            ////////////////        sqlCon.Close();
            ////////////////        sqlCon.Open();
            ////////////////        SqlCommand mycmd3 = new SqlCommand("SELECT sum(odeme_tutar)as tutar FROM odeme_tbl where odeme_adisyon_no=@1 group by odeme_adisyon_no", sqlCon);
            ////////////////        mycmd3.Parameters.Clear();
            ////////////////        mycmd3.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;

            ////////////////        SqlDataReader mydr3 = mycmd3.ExecuteReader();
            ////////////////        if (mydr3.Read())
            ////////////////        {

            ////////////////            podenmis = mydr3["tutar"].ToString();

            ////////////////        }
            ////////////////        else
            ////////////////        {
            ////////////////            podenmis = "0";
            ////////////////        }

            ////////////////        sqlCon.Close();
            ////////////////        sqlCon.Open();
            ////////////////        SqlCommand mycmd33 = new SqlCommand("select sum(sip_temp_tutar) as toptoplam from sip_temp_tbl " +
            ////////////////    "where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'" +
            ////////////////    "group by sip_temp_adisyon_no", sqlCon);
            ////////////////        mycmd33.Parameters.Clear();
            ////////////////        mycmd33.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////////        SqlDataAdapter myadpt33 = new SqlDataAdapter(mycmd33);
            ////////////////        DataSet ds33 = new DataSet();
            ////////////////        myadpt33.Fill(ds33);
            ////////////////        DataRowCollection drc33 = ds33.Tables[0].Rows;
            ////////////////        int sayi33 = drc33.Count;
            ////////////////        if (sayi33 > 0)
            ////////////////        {

            ////////////////            foreach (DataRow dr33 in drc33)
            ////////////////            {

            ////////////////                //string toplu = dr33["toptoplam"].ToString();
            ////////////////                ptoplam = dr33["toptoplam"].ToString();
            ////////////////                //pindirim = dr33["sip_detay_indirim_tutar"].ToString();
            ////////////////                label1.Text = ptoplam;
            ////////////////                //label1.Text = pindirim;
            ////////////////            }
            ////////////////        }
            ////////////////        SqlCommand mycmd1 = new SqlCommand("select kullanici_ad,sip_detay_tutar,masa_ad,sip_detay_alt_adisyon," +
            ////////////////    "sip_detay_adisyon_no,sip_detay_indirim_tutar,sip_detay_kuver_adet,sip_detay_acilis_tarih " +
            ////////////////    "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
            ////////////////    "inner join masa_tbl on masa_id=sip_detay_masa_id inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no " +
            ////////////////    "where sip_detay_adisyon_no=@1", sqlCon);
            ////////////////        mycmd1.Parameters.Clear();
            ////////////////        mycmd1.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////////        SqlDataAdapter myadpt1 = new SqlDataAdapter(mycmd1);
            ////////////////        DataSet ds1 = new DataSet();
            ////////////////        myadpt1.Fill(ds1);
            ////////////////        DataRowCollection drc1 = ds1.Tables[0].Rows;
            ////////////////        int sayi1 = drc1.Count;
            ////////////////        if (sayi1 > 0)
            ////////////////        {

            ////////////////            foreach (DataRow dr1 in drc1)
            ////////////////            {

            ////////////////                adkul = dr1["kullanici_ad"].ToString().Replace("ü", "u");
            ////////////////                adkul = dr1["kullanici_ad"].ToString().Replace("Ü", "U");
            ////////////////                adkul = adkul.Replace("ö", "o");
            ////////////////                adkul = adkul.Replace("Ö", "O");
            ////////////////                adkul = adkul.Replace("Ý", "I");
            ////////////////                adkul = adkul.Replace("ý", "i");
            ////////////////                adkul = adkul.Replace("Ð", "G");
            ////////////////                adkul = adkul.Replace("ð", "g");
            ////////////////                adkul = adkul.Replace("Þ", "S");
            ////////////////                adkul = adkul.Replace("þ", "s");
            ////////////////                adkul = adkul.Replace("Ç", "C");
            ////////////////                adkul = adkul.Replace("ç", "c");

            ////////////////                pkuver = dr1["sip_detay_kuver_adet"].ToString();
            ////////////////                pgarson = adkul;
            ////////////////                pmasa = dr1["masa_ad"].ToString();
            ////////////////                // ptoplam = dr1["sip_detay_tutar"].ToString();
            ////////////////                pindirim = dr1["sip_detay_indirim_tutar"].ToString();
                          
            ////////////////                //label1.Text = ptoplam;
            ////////////////                //label1.Text = pindirim;
            ////////////////            }
            ////////////////        }

            ////////////////        int y = 0;
            ////////////////        x2 = "55";
            ////////////////        y2 = "90";
            ////////////////        y1 = "210";
            ////////////////        e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            ////////////////        if (dizayn90 == "0")
            ////////////////        {
            ////////////////            e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, font, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
            ////////////////        }
            ////////////////        else
            ////////////////        {
            ////////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////////            e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, fontBold, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
            ////////////////        }
            ////////////////        e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), font, siyah, Convert.ToInt32(dizayn2) , Convert.ToInt32(dizayn23) - 5);
            ////////////////        if (dizayn91 == "0")
            ////////////////        {
            ////////////////            e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
            ////////////////        }
            ////////////////        else
            ////////////////        {
            ////////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////////            e.Graphics.DrawString(dizayn11 + " " + pgarson, fontBold, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
            ////////////////        }
            ////////////////        /////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            ////////////////        if (dizayn92 == "0")
            ////////////////        {
            ////////////////            e.Graphics.DrawString(dizayn6 + " " + pmasa, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            ////////////////        }
            ////////////////        else
            ////////////////        {
            ////////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////////            e.Graphics.DrawString(dizayn6 + " " + pmasa, fontBold, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            ////////////////        }
            ////////////////        if (dizayn93 == "0")
            ////////////////        {
            ////////////////            e.Graphics.DrawString(dizayn16 + " " + pkuver, font, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
            ////////////////        }
            ////////////////        else
            ////////////////        {
            ////////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////////            e.Graphics.DrawString(dizayn16 + " " + pkuver, fontBold, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
            ////////////////        }
            ////////////////        if (dizayn94 == "0")
            ////////////////        {
            ////////////////            e.Graphics.DrawString(dizayn21, font, siyah, Convert.ToInt32(dizayn22), Convert.ToInt32(dizayn23));
            ////////////////        }
            ////////////////        else
            ////////////////        {
            ////////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////////            e.Graphics.DrawString(dizayn21 + " ", fontBold, siyah, Convert.ToInt32(dizayn22), Convert.ToInt32(dizayn23));
            ////////////////        }
            ////////////////        if (dizayn95 == "0")
            ////////////////        {
            ////////////////            e.Graphics.DrawString(dizayn26, font, siyah, Convert.ToInt32(dizayn27), Convert.ToInt32(dizayn28));
            ////////////////        }
            ////////////////        else
            ////////////////        {
            ////////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////////            e.Graphics.DrawString(dizayn26 + " ", fontBold, siyah, Convert.ToInt32(dizayn27), Convert.ToInt32(dizayn28));
            ////////////////        }
            ////////////////        if (dizayn96 == "0")
            ////////////////        {
            ////////////////            e.Graphics.DrawString(dizayn31, font, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
            ////////////////        }
            ////////////////        else
            ////////////////        {
            ////////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////////            e.Graphics.DrawString(dizayn31 + " ", fontBold, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
            ////////////////        }
            ////////////////        e.Graphics.DrawString("-----------------------------------------------------------------", font, siyah, 1, Convert.ToInt32(dizayn18) + 5, drawFormat);

            ////////////////        #region karýsýk olmadan bas
            ////////////////        sqlCon.Close();
            ////////////////        sqlCon.Open();
            ////////////////        //SqlCommand mycmd = new SqlCommand("select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
            ////////////////        //    "sum(sip_temp_miktar)as toplam,sum(sip_temp_tutar)as tutartoplam from sip_temp_tbl " +
            ////////////////        //    "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 " +
            ////////////////        //    "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
            ////////////////        //    "sip_temp_alt_id,sip_temp_miktar order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar", sqlCon);
            ////////////////        SqlCommand mycmd = new SqlCommand("select sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar, count(sip_temp_stk_krt_id)as toplam,sum(sip_temp_tutar) as tutartoplam, MAX(sip_temp_id) as sip_temp_id from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0'group by sip_temp_stk_krt_id,sip_temp_alt_id,stk_krt_ad,sip_temp_miktar ", sqlCon);
            ////////////////        //select sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
            ////////////////        //"count(sip_temp_stk_krt_id)as toplam,sum(sip_temp_tutar)as tutartoplam, "+
            ////////////////        //"max (sip_temp_id) sip_temp_id" +
            ////////////////        //" from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id "+
            ////////////////        //"where sip_temp_adisyon_no=@1 and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' "+
            ////////////////        //"group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar
            ////////////////        mycmd.Parameters.Clear();
            ////////////////        mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////////        SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
            ////////////////        DataSet ds = new DataSet();
            ////////////////        myadpt.Fill(ds);
            ////////////////        DataRowCollection drc = ds.Tables[0].Rows;
            ////////////////        int sayi = drc.Count;
            ////////////////        if (sayi > 0)
            ////////////////        {
            ////////////////            y = Convert.ToInt32(dizayn63);
            ////////////////            foreach (DataRow dr in drc)
            ////////////////            {

            ////////////////                #region tüm ürünler bastýrýlýyo
            ////////////////                string ad = dr["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////////                ad = dr["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////////                ad = ad.Replace("ö", "o");
            ////////////////                ad = ad.Replace("Ö", "O");
            ////////////////                ad = ad.Replace("Ý", "I");
            ////////////////                ad = ad.Replace("ý", "i");
            ////////////////                ad = ad.Replace("Ð", "G");
            ////////////////                ad = ad.Replace("ð", "g");
            ////////////////                ad = ad.Replace("Þ", "S");
            ////////////////                ad = ad.Replace("þ", "s");
            ////////////////                ad = ad.Replace("Ç", "C");
            ////////////////                ad = ad.Replace("ç", "c");
            ////////////////                string kontid = dr["sip_temp_stk_krt_id"].ToString();
            ////////////////                if (kontid == "1")
            ////////////////                {

            ////////////////                }
            ////////////////                else
            ////////////////                {
            ////////////////                    if (ad.Length > 15)
            ////////////////                    {
            ////////////////                        ad = ad.Substring(0, 15);
            ////////////////                    }
            ////////////////                    else
            ////////////////                    {
            ////////////////                        ad = ad;
            ////////////////                    }


            ////////////////                    //tooo = Math.Round(Convert.ToDecimal(dr["Tutar"].ToString()), 2);
            ////////////////                    //MessageBox.Show(Convert.ToString(Convert.ToDecimal(dr["Tutar"].ToString()).ToString("#,##0.00")));


            ////////////////                    string tip = "";
            ////////////////                    if (Convert.ToInt32(dr["toplam"]) <= 0)
            ////////////////                    {
            ////////////////                        tip = ".";
            ////////////////                    }
            ////////////////                    else
            ////////////////                    {
            ////////////////                        tip = dr["toplam"].ToString();
            ////////////////                    }
            ////////////////                    //if(dr["sip_temp_miktar"].ToString()=="1.00000")
            ////////////////                    //tip="1";
            ////////////////                    //else if(dr["sip_temp_miktar"].ToString()=="0.50000")
            ////////////////                    //tip="0,5";
            ////////////////                    //else if(dr["sip_temp_miktar"].ToString()=="1.50000")
            ////////////////                    //tip="1,5";
            ////////////////                    //else if(dr["sip_temp_miktar"].ToString()=="200000")
            ////////////////                    //tip="2";	
            ////////////////                    //else
            ////////////////                    //tip=".";

            ////////////////                    e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            ////////////////                    e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            ////////////////                    if (tip == ".")
            ////////////////                    {
            ////////////////                        e.Graphics.DrawString(dr["toplam"].ToString(), font, siyah, Convert.ToInt32(dizayn64), y, drawFormat);
            ////////////////                    }
            ////////////////                    else
            ////////////////                    {
            ////////////////                        string toplam = dr["tutartoplam"].ToString();
            ////////////////                        toplam = Convert.ToString(Convert.ToDecimal(toplam).ToString("#,##0.00#"));
            ////////////////                        string miktar = dr["toplam"].ToString();
            ////////////////                        miktar = Convert.ToString(Convert.ToDecimal(miktar).ToString("#,##0.##"));
            ////////////////                        e.Graphics.DrawString(miktar + " X ", font, siyah, Convert.ToInt32(dizayn64), y);
            ////////////////                        e.Graphics.DrawString(toplam, font, siyah, Convert.ToInt32(dizayn66), y);
            ////////////////                    }
            ////////////////                    #region ekstra ozellik ekleye bakýlýyor
            ////////////////                    sqlCon.Close();
            ////////////////                    sqlCon.Open();
            ////////////////                    SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
            ////////////////                        "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2", sqlCon);
            ////////////////                    mycmd7.Parameters.Clear();
            ////////////////                    mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            ////////////////                    mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////////                    SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
            ////////////////                    DataSet ds7 = new DataSet();
            ////////////////                    myadpt7.Fill(ds7);
            ////////////////                    DataRowCollection drc7 = ds7.Tables[0].Rows;
            ////////////////                    int sayi7 = drc7.Count;
            ////////////////                    if (sayi7 > 0)
            ////////////////                    {

            ////////////////                        foreach (DataRow dr7 in drc7)
            ////////////////                        {
            ////////////////                            string ozelad1;
            ////////////////                            if (dr7["ekstra_ad"].ToString().Length > 20)
            ////////////////                                ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
            ////////////////                            else
            ////////////////                                ozelad1 = dr7["ekstra_ad"].ToString();
            ////////////////                            e.Graphics.DrawString(ozelad1, font, siyah, 20, y + 5);
            ////////////////                            y = y + 5;

            ////////////////                        }
            ////////////////                    }
            ////////////////                    y = y + Convert.ToInt32(dizayn68);
            ////////////////                    sqlCon.Close();
            ////////////////                    sqlCon.Open();
            ////////////////                    //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            ////////////////                    SqlCommand mycmd22 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
            ////////////////                        "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
            ////////////////                        "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
            ////////////////                        "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
            ////////////////                        "and ekstra_mlzm_ekle_sip_temp_id=@2", sqlCon);
            ////////////////                    mycmd22.Parameters.Clear();
            ////////////////                    mycmd22.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            ////////////////                    mycmd22.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            ////////////////                    mycmd22.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////////                    SqlDataAdapter myadpt22 = new SqlDataAdapter(mycmd22);
            ////////////////                    DataSet ds22 = new DataSet();
            ////////////////                    myadpt22.Fill(ds22);
            ////////////////                    DataRowCollection drc22 = ds22.Tables[0].Rows;
            ////////////////                    int sayi22 = drc22.Count;
            ////////////////                    if (sayi22 > 0)
            ////////////////                    {
            ////////////////                        #region urun ozellik kayýt ediliyo
            ////////////////                        foreach (DataRow dr22 in drc22)
            ////////////////                        {

            ////////////////                            ad = dr22["malzemeAd"].ToString().Replace("ü", "u");
            ////////////////                            ad = dr22["malzemeAd"].ToString().Replace("Ü", "U");
            ////////////////                            ad = ad.Replace("ö", "o");
            ////////////////                            ad = ad.Replace("Ö", "O");
            ////////////////                            ad = ad.Replace("Ý", "I");
            ////////////////                            ad = ad.Replace("ý", "i");
            ////////////////                            ad = ad.Replace("Ð", "G");
            ////////////////                            ad = ad.Replace("ð", "g");
            ////////////////                            ad = ad.Replace("Þ", "S");
            ////////////////                            ad = ad.Replace("þ", "s");
            ////////////////                            ad = ad.Replace("Ç", "C");
            ////////////////                            ad = ad.Replace("ç", "c");
            ////////////////                            string miktar = Convert.ToString(Convert.ToDecimal(dr22["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            ////////////////                            string tutar = Convert.ToString(Convert.ToDecimal(dr22["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            ////////////////                            if (ad.Length > 25)
            ////////////////                                ad = ad.Substring(0, 25);
            ////////////////                            else
            ////////////////                                ad = ad;
            ////////////////                            e.Graphics.DrawString(ad + " " + miktar + "X" + tutar, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            ////////////////                            y = y + Convert.ToInt32(dizayn68);


            ////////////////                        }
            ////////////////                        #endregion
            ////////////////                    }
            ////////////////                    sqlCon.Close();
            ////////////////                    sqlCon.Open();
            ////////////////                    SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            ////////////////                    mycmd2.Parameters.Clear();
            ////////////////                    mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();

            ////////////////                    SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            ////////////////                    DataSet ds2 = new DataSet();
            ////////////////                    myadpt2.Fill(ds2);
            ////////////////                    DataRowCollection drc2 = ds2.Tables[0].Rows;
            ////////////////                    int sayi2 = drc2.Count;
            ////////////////                    if (sayi2 > 0)
            ////////////////                    {
            ////////////////                        #region urun ozellik kayýt ediliyo
            ////////////////                        foreach (DataRow dr2 in drc2)
            ////////////////                        {

            ////////////////                            ad = dr2["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////////                            ad = dr2["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////////                            ad = ad.Replace("ö", "o");
            ////////////////                            ad = ad.Replace("Ö", "O");
            ////////////////                            ad = ad.Replace("Ý", "I");
            ////////////////                            ad = ad.Replace("ý", "i");
            ////////////////                            ad = ad.Replace("Ð", "G");
            ////////////////                            ad = ad.Replace("ð", "g");
            ////////////////                            ad = ad.Replace("Þ", "S");
            ////////////////                            ad = ad.Replace("þ", "s");
            ////////////////                            ad = ad.Replace("Ç", "C");
            ////////////////                            ad = ad.Replace("ç", "c");
            ////////////////                            if (ad.Length > 25)
            ////////////////                                ad = ad.Substring(0, 25);
            ////////////////                            else
            ////////////////                                ad = ad;
            ////////////////                            e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
            ////////////////                            y = y + Convert.ToInt32(dizayn68);


            ////////////////                        }
            ////////////////                        #endregion
            ////////////////                    }

            ////////////////                    #endregion
            ////////////////                    #region ekstra ozellik ekleye bakýlýyor
            ////////////////                    sqlCon.Close();
            ////////////////                    sqlCon.Open();
            ////////////////                    SqlCommand mycmd71 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
            ////////////////                        "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2", sqlCon);
            ////////////////                    mycmd71.Parameters.Clear();
            ////////////////                    mycmd71.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            ////////////////                    mycmd71.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////////                    SqlDataAdapter myadpt71 = new SqlDataAdapter(mycmd7);
            ////////////////                    DataSet ds71 = new DataSet();
            ////////////////                    myadpt71.Fill(ds71);
            ////////////////                    DataRowCollection drc71 = ds71.Tables[0].Rows;
            ////////////////                    int sayi71 = drc71.Count;
            ////////////////                    if (sayi71 > 0)
            ////////////////                    {

            ////////////////                        foreach (DataRow dr71 in drc71)
            ////////////////                        {
            ////////////////                            string ozelad1;
            ////////////////                            if (dr71["ekstra_ad"].ToString().Length > 20)
            ////////////////                                ozelad1 = dr71["ekstra_ad"].ToString().Substring(0, 20);
            ////////////////                            else
            ////////////////                                ozelad1 = dr71["ekstra_ad"].ToString();
            ////////////////                            e.Graphics.DrawString(ozelad1, font, siyah, 20, y + 5);
            ////////////////                            y = y + 5;

            ////////////////                        }
            ////////////////                    }
            ////////////////                    #endregion
            ////////////////                    y = y + Convert.ToInt32(dizayn68);

            ////////////////                #endregion

            ////////////////                }
            ////////////////            }
            ////////////////        #endregion
            ////////////////            #region karýsýk bas
            ////////////////            sqlCon.Close();
            ////////////////            sqlCon.Open();
            ////////////////            SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
            ////////////////            " where sip_temp_adisyon_no=@1  and sip_temp_stk_krt_id='1' group by sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar", sqlCon);
            ////////////////            mycmd11.Parameters.Clear();
            ////////////////            mycmd11.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////////            SqlDataAdapter myadpt11 = new SqlDataAdapter(mycmd11);
            ////////////////            DataSet ds11 = new DataSet();
            ////////////////            myadpt11.Fill(ds11);
            ////////////////            DataRowCollection drc11 = ds11.Tables[0].Rows;
            ////////////////            int sayi11 = drc11.Count;
            ////////////////            if (sayi11 > 0)
            ////////////////            {
            ////////////////                if (y <= Convert.ToInt32(dizayn63))
            ////////////////                    y = Convert.ToInt32(dizayn63);
            ////////////////                foreach (DataRow dr11 in drc11)
            ////////////////                {
            ////////////////                    #region tüm ürünler bastýrýlýyo
            ////////////////                    string ad11;
            ////////////////                    ad11 = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////////                    ad11 = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////////                    ad11 = ad11.Replace("ö", "o");
            ////////////////                    ad11 = ad11.Replace("Ö", "O");
            ////////////////                    ad11 = ad11.Replace("Ý", "I");
            ////////////////                    ad11 = ad11.Replace("ý", "i");
            ////////////////                    ad11 = ad11.Replace("Ð", "G");
            ////////////////                    ad11 = ad11.Replace("ð", "g");
            ////////////////                    ad11 = ad11.Replace("Þ", "S");
            ////////////////                    ad11 = ad11.Replace("þ", "s");
            ////////////////                    ad11 = ad11.Replace("Ç", "C");
            ////////////////                    ad11 = ad11.Replace("ç", "c");
            ////////////////                    if (ad11.Length > 15)
            ////////////////                        ad11 = ad11.Substring(0, 15);
            ////////////////                    else
            ////////////////                        ad11 = ad11;

            ////////////////                    e.Graphics.DrawString(ad11, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            ////////////////                    // buradan iti baren adisyonda krýþýðýn alt kýsmý basýlýyor
            ////////////////                    sqlCon.Close();
            ////////////////                    sqlCon.Open();
            ////////////////                    sqlCom.CommandText = "select * from stk_krt_tbl inner join sip_temp_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_alt_id=@1";
            ////////////////                    sqlCom.Parameters.Clear();
            ////////////////                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["stk_krt_id"].ToString();
            ////////////////                    SqlDataAdapter myadptkar = new SqlDataAdapter(sqlCom);
            ////////////////                    DataSet dskar = new DataSet();
            ////////////////                    myadptkar.Fill(dskar);
            ////////////////                    DataRowCollection drckar = dskar.Tables[0].Rows;
            ////////////////                    int sayikar = drckar.Count;
            ////////////////                    if (sayikar > 0)
            ////////////////                    {

            ////////////////                        foreach (DataRow drkar in drckar)
            ////////////////                        {
            ////////////////                            string adkar;
            ////////////////                            adkar = drkar["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////////                            adkar = drkar["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////////                            adkar = adkar.Replace("ö", "o");
            ////////////////                            adkar = adkar.Replace("Ö", "O");
            ////////////////                            adkar = adkar.Replace("Ý", "I");
            ////////////////                            adkar = adkar.Replace("ý", "i");
            ////////////////                            adkar = adkar.Replace("Ð", "G");
            ////////////////                            adkar = adkar.Replace("ð", "g");
            ////////////////                            adkar = adkar.Replace("Þ", "S");
            ////////////////                            adkar = adkar.Replace("þ", "s");
            ////////////////                            adkar = adkar.Replace("Ç", "C");
            ////////////////                            adkar = adkar.Replace("ç", "c");
            ////////////////                            if (adkar.Length > 25)
            ////////////////                                adkar = adkar.Substring(0, 25);
            ////////////////                            else
            ////////////////                                adkar = adkar;

            ////////////////                            e.Graphics.DrawString(adkar, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            ////////////////                            e.Graphics.DrawString(string.Format(" {0}    {1,5:#,###.00;-#,###.00}", "", Convert.ToDecimal(drkar["sip_temp_tutar"].ToString()).ToString("#,##0.00")), font, siyah, Convert.ToInt32(dizayn66), y, drawFormat);
            ////////////////                            y = y + Convert.ToInt32(dizayn68);
            ////////////////                            #region ekstra ozellik ekleye bakýlýyor
            ////////////////                            sqlCon.Close();
            ////////////////                            sqlCon.Open();
            ////////////////                            SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
            ////////////////                                "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2", sqlCon);
            ////////////////                            mycmd7.Parameters.Clear();
            ////////////////                            mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            ////////////////                            mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////////                            SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
            ////////////////                            DataSet ds7 = new DataSet();
            ////////////////                            myadpt7.Fill(ds7);
            ////////////////                            DataRowCollection drc7 = ds7.Tables[0].Rows;
            ////////////////                            int sayi7 = drc7.Count;
            ////////////////                            if (sayi7 > 0)
            ////////////////                            {

            ////////////////                                foreach (DataRow dr7 in drc7)
            ////////////////                                {
            ////////////////                                    string ozelad1;
            ////////////////                                    if (dr7["ekstra_ad"].ToString().Length > 20)
            ////////////////                                        ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
            ////////////////                                    else
            ////////////////                                        ozelad1 = dr7["ekstra_ad"].ToString();
            ////////////////                                    e.Graphics.DrawString(ozelad1, font, siyah, 20, y + 5);
            ////////////////                                    y = y + 5;

            ////////////////                                }
            ////////////////                            }
            ////////////////                            y = y + Convert.ToInt32(dizayn68);

            ////////////////                            sqlCon.Close();
            ////////////////                            sqlCon.Open();
            ////////////////                            SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            ////////////////                            mycmd2.Parameters.Clear();
            ////////////////                            mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

            ////////////////                            SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            ////////////////                            DataSet ds2 = new DataSet();
            ////////////////                            myadpt2.Fill(ds2);
            ////////////////                            DataRowCollection drc2 = ds2.Tables[0].Rows;
            ////////////////                            int sayi2 = drc2.Count;
            ////////////////                            if (sayi2 > 0)
            ////////////////                            {
            ////////////////                                #region urun ozellik kayýt ediliyo
            ////////////////                                foreach (DataRow dr2 in drc2)
            ////////////////                                {
            ////////////////                                    string ad = "";
            ////////////////                                    ad = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////////                                    ad = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////////                                    ad = ad.Replace("ö", "o");
            ////////////////                                    ad = ad.Replace("Ö", "O");
            ////////////////                                    ad = ad.Replace("Ý", "I");
            ////////////////                                    ad = ad.Replace("ý", "i");
            ////////////////                                    ad = ad.Replace("Ð", "G");
            ////////////////                                    ad = ad.Replace("ð", "g");
            ////////////////                                    ad = ad.Replace("Þ", "S");
            ////////////////                                    ad = ad.Replace("þ", "s");
            ////////////////                                    ad = ad.Replace("Ç", "C");
            ////////////////                                    ad = ad.Replace("ç", "c");
            ////////////////                                    if (ad.Length > 25)
            ////////////////                                        ad = ad.Substring(0, 25);
            ////////////////                                    else
            ////////////////                                        ad = ad;
            ////////////////                                    e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
            ////////////////                                    y = y + Convert.ToInt32(dizayn68);


            ////////////////                                }
            ////////////////                                #endregion
            ////////////////                            }

            ////////////////                            #endregion
            ////////////////                        }
            ////////////////                    }




            ////////////////                    sqlCon.Close();
            ////////////////                    sqlCon.Open();
            ////////////////                    SqlCommand mycmd12 = new SqlCommand("select * from sip_temp_alt_tbl inner join stk_krt_tbl on sip_temp_alt_stk_krt_id=stk_krt_id  where sip_temp_alt_ust_id=@1", sqlCon);
            ////////////////                    mycmd12.Parameters.Clear();
            ////////////////                    mycmd12.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            ////////////////                    //string s = dr11["sip_temp_stk_krt_id"].ToString();
            ////////////////                    //s = s;
            ////////////////                    SqlDataAdapter myadpt12 = new SqlDataAdapter(mycmd12);
            ////////////////                    DataSet ds12 = new DataSet();
            ////////////////                    myadpt12.Fill(ds12);
            ////////////////                    DataRowCollection drc12 = ds12.Tables[0].Rows;
            ////////////////                    int sayi12 = drc12.Count;
            ////////////////                    if (sayi12 > 0)
            ////////////////                    {
            ////////////////                        #region urun ozellik kayýt ediliyo
            ////////////////                        foreach (DataRow dr12 in drc12)
            ////////////////                        {

            ////////////////                            ad11 = dr12["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////////                            ad11 = dr12["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////////                            ad11 = ad11.Replace("ö", "o");
            ////////////////                            ad11 = ad11.Replace("Ö", "O");
            ////////////////                            ad11 = ad11.Replace("Ý", "I");
            ////////////////                            ad11 = ad11.Replace("ý", "i");
            ////////////////                            ad11 = ad11.Replace("Ð", "G");
            ////////////////                            ad11 = ad11.Replace("ð", "g");
            ////////////////                            ad11 = ad11.Replace("Þ", "S");
            ////////////////                            ad11 = ad11.Replace("þ", "s");
            ////////////////                            ad11 = ad11.Replace("Ç", "C");
            ////////////////                            ad11 = ad11.Replace("ç", "c");
            ////////////////                            if (ad11.Length > 25)
            ////////////////                                ad11 = ad11.Substring(0, 25);
            ////////////////                            else
            ////////////////                                ad11 = ad11;
            ////////////////                            e.Graphics.DrawString(ad11, font, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
            ////////////////                            string karmiktar = dr12["sip_temp_alt_miktar"].ToString();
            ////////////////                            karmiktar = Convert.ToString(Convert.ToDecimal(karmiktar).ToString("#,##0.##"));
            ////////////////                            string kartutar = dr12["sip_temp_alt_tutar"].ToString();
            ////////////////                            kartutar = Convert.ToString(Convert.ToDecimal(kartutar).ToString("#,##0.00#"));
            ////////////////                            e.Graphics.DrawString(karmiktar + "X1", font, siyah, Convert.ToInt32(dizayn64), y + 5);
            ////////////////                            e.Graphics.DrawString(kartutar, font, siyah, Convert.ToInt32(dizayn66), y + 5);
            ////////////////                            #region ekstra ozellik ekleye bakýlýyor
            ////////////////                            sqlCon.Close();
            ////////////////                            sqlCon.Open();
            ////////////////                            SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id where ekstra_ekle_stk_krt_id=@1", sqlCon);
            ////////////////                            mycmd7.Parameters.Clear();
            ////////////////                            mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            ////////////////                            SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
            ////////////////                            DataSet ds7 = new DataSet();
            ////////////////                            myadpt7.Fill(ds7);
            ////////////////                            DataRowCollection drc7 = ds7.Tables[0].Rows;
            ////////////////                            int sayi7 = drc7.Count;
            ////////////////                            if (sayi7 > 0)
            ////////////////                            {

            ////////////////                                foreach (DataRow dr7 in drc7)
            ////////////////                                {
            ////////////////                                    string ozelad1;
            ////////////////                                    if (dr7["ekstra_ad"].ToString().Length > 20)
            ////////////////                                        ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
            ////////////////                                    else
            ////////////////                                        ozelad1 = dr7["ekstra_ad"].ToString();
            ////////////////                                    e.Graphics.DrawString(ozelad1, font, siyah, 20, y);
            ////////////////                                    y = y + 5;

            ////////////////                                }
            ////////////////                            }
            ////////////////                            y = y + Convert.ToInt32(dizayn68);

            ////////////////                            sqlCon.Close();
            ////////////////                            sqlCon.Open();
            ////////////////                            SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            ////////////////                            mycmd2.Parameters.Clear();
            ////////////////                            mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

            ////////////////                            SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            ////////////////                            DataSet ds2 = new DataSet();
            ////////////////                            myadpt2.Fill(ds2);
            ////////////////                            DataRowCollection drc2 = ds2.Tables[0].Rows;
            ////////////////                            int sayi2 = drc2.Count;
            ////////////////                            if (sayi2 > 0)
            ////////////////                            {
            ////////////////                                #region urun ozellik kayýt ediliyo
            ////////////////                                foreach (DataRow dr2 in drc2)
            ////////////////                                {
            ////////////////                                    string ad = "";
            ////////////////                                    ad = dr2["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////////                                    ad = dr2["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////////                                    ad = ad.Replace("ö", "o");
            ////////////////                                    ad = ad.Replace("Ö", "O");
            ////////////////                                    ad = ad.Replace("Ý", "I");
            ////////////////                                    ad = ad.Replace("ý", "i");
            ////////////////                                    ad = ad.Replace("Ð", "G");
            ////////////////                                    ad = ad.Replace("ð", "g");
            ////////////////                                    ad = ad.Replace("Þ", "S");
            ////////////////                                    ad = ad.Replace("þ", "s");
            ////////////////                                    ad = ad.Replace("Ç", "C");
            ////////////////                                    ad = ad.Replace("ç", "c");
            ////////////////                                    if (ad.Length > 25)
            ////////////////                                        ad = ad.Substring(0, 25);
            ////////////////                                    else
            ////////////////                                        ad = ad;
            ////////////////                                    e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            ////////////////                                    y = y + Convert.ToInt32(dizayn68);


            ////////////////                                }
            ////////////////                                #endregion
            ////////////////                            }

            ////////////////                            #endregion
            ////////////////                            #region ozellik ekleye bakýlýyor
            ////////////////                            sqlCon.Close();
            ////////////////                            sqlCon.Open();
            ////////////////                            SqlCommand mycmd13 = new SqlCommand("select * from tbl_ozellik_ekle inner join stk_krt_tbl on stk_krt_id=tbl_ozellik_ekle_urun_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            ////////////////                            mycmd13.Parameters.Clear();
            ////////////////                            mycmd13.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            ////////////////                            SqlDataAdapter myadpt13 = new SqlDataAdapter(mycmd13);
            ////////////////                            DataSet ds13 = new DataSet();
            ////////////////                            myadpt13.Fill(ds13);
            ////////////////                            DataRowCollection drc13 = ds13.Tables[0].Rows;
            ////////////////                            int sayi13 = drc13.Count;
            ////////////////                            if (sayi13 > 0)
            ////////////////                            {

            ////////////////                                foreach (DataRow dr13 in drc13)
            ////////////////                                {
            ////////////////                                    string ozelad;
            ////////////////                                    if (dr13["stk_krt_ad"].ToString().Length > 20)
            ////////////////                                        ozelad = dr13["stk_krt_ad"].ToString().Substring(0, 20);
            ////////////////                                    else
            ////////////////                                        ozelad = dr13["stk_krt_ad"].ToString();
            ////////////////                                    e.Graphics.DrawString(ozelad, font, siyah, 10, y);
            ////////////////                                    e.Graphics.DrawString("1", font, siyah, 50, y);
            ////////////////                                    e.Graphics.DrawString(dr13["tbl_ozellik_ekle_durum"].ToString(), font, siyah, 55, y);
            ////////////////                                    y = y + 5;

            ////////////////                                }
            ////////////////                            }

            ////////////////                            #endregion
            ////////////////                            y = y + Convert.ToInt32(dizayn68);

            ////////////////                        }
            ////////////////                        #endregion
            ////////////////                    }

            ////////////////                    #endregion

            ////////////////                }
            ////////////////            }
            ////////////////            #endregion
            ////////////////            e.Graphics.PageUnit = GraphicsUnit.Millimeter;

            ////////////////            font = new Font("Times New Roman", 11);
            ////////////////            e.Graphics.DrawString("--------------------------------------------------------------------------", font, siyah, Convert.ToInt32(dizayn43) - 6, y, drawFormat);
            ////////////////            y = y + Convert.ToInt32(dizayn68);
            ////////////////            if (dizayn98 == "0")
            ////////////////            {
            ////////////////                e.Graphics.DrawString(dizayn42, font, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
            ////////////////            }
            ////////////////            else
            ////////////////            {
            ////////////////                Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////////                e.Graphics.DrawString(dizayn42 + " ", fontBold, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
            ////////////////            }
            ////////////////            if (ptoplam != "")
            ////////////////                ptoplam = Convert.ToString(Convert.ToDecimal(ptoplam).ToString("#,##0.00"));
            ////////////////            e.Graphics.DrawString(ptoplam, font, siyah, Convert.ToInt32(dizayn45), y, drawFormat);
            ////////////////            if (pindirim != "0")
            ////////////////            {
            ////////////////                y = y + Convert.ToInt32(dizayn68);
            ////////////////                if (dizayn99 == "0")
            ////////////////                {
            ////////////////                    e.Graphics.DrawString(dizayn47, font, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
            ////////////////                }
            ////////////////                else
            ////////////////                {
            ////////////////                    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////////                    e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
            ////////////////                }

            ////////////////                if (pindirim != "")
            ////////////////                    pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
            //////////////////                e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn45), y, drawFormat);
                            
            ////////////////            }
            ////////////////            if (podenmis != "0")
            ////////////////            {
            ////////////////                y = y + Convert.ToInt32(dizayn68);
            ////////////////                if (dizayn100 == "0")
            ////////////////                {
            ////////////////                    e.Graphics.DrawString(dizayn52, font, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
            ////////////////                }
            ////////////////                else
            ////////////////                {
            ////////////////                    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////////                    e.Graphics.DrawString(dizayn52 + " ", fontBold, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
            ////////////////                }

            ////////////////                if (podenmis != "")
            ////////////////                    podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
            ////////////////                e.Graphics.DrawString(podenmis, font, siyah, Convert.ToInt32(dizayn55), y, drawFormat);
            ////////////////            }
            ////////////////            string ptutar = lblStIskonto.Text;//"5";
            ////////////////            double rakam =Convert.ToDouble(ptoplam);
            ////////////////            string rakam2 = Convert.ToString(ptutar);
            ////////////////            //int rakam3 = Convert.ToInt32(rakam);
            ////////////////            double rakam4 = Convert.ToDouble(rakam2);
            ////////////////            double piskonto = (rakam * rakam4) / 100;//rakam % rakam4;
            ////////////////            //int piskonto = 25 % 10;
            ////////////////            string podenecek;
            ////////////////            ////podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim)));
            ////////////////            podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim)+Convert.ToDecimal(piskonto)));
            ////////////////            y = y + Convert.ToInt32(dizayn68);
            ////////////////            if (dizayn101 == "0")
            ////////////////            {
            ////////////////                e.Graphics.DrawString(dizayn57, font, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
            ////////////////            }
            ////////////////            else
            ////////////////            {
            ////////////////                Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////////                e.Graphics.DrawString(dizayn57 + " ", fontBold, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
            ////////////////            }
            ////////////////            if (podenecek != "")
            ////////////////                podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
            ////////////////            e.Graphics.DrawString(podenecek, font, siyah, Convert.ToInt32(dizayn60), y, drawFormat);
            ////////////////            e.Graphics.DrawString("Müþteri Ýndirim Tutarý" + piskonto, font, Brushes.Black, 2, y+3, drawFormat);
            ////////////////            //e.Graphics.DrawString(Dil.MetinCevir("ODENECEK_TUTAR($)"), font, siyah, Convert.ToInt32(dizayn58), y + 5, drawFormat);
            ////////////////            //e.Graphics.DrawString(Dil.MetinCevir("ODENECEK_TUTAR(E)"), font, siyah, Convert.ToInt32(dizayn58), y + 10, drawFormat);
            ////////////////            //e.Graphics.DrawString(lblDolar.Text, font, siyah, Convert.ToInt32(dizayn60), y + 5, drawFormat);
            ////////////////            //e.Graphics.DrawString(lblEuro.Text, font, siyah, Convert.ToInt32(dizayn60), y + 10, drawFormat);
            ////////////////            //y = y + 10;

            ////////////////            y = y + Convert.ToInt32(dizayn68);
            ////////////////            if (dizayn96 == "0")
            ////////////////            {
            ////////////////                e.Graphics.DrawString(dizayn39, font, siyah, Convert.ToInt32(dizayn40), y+6, drawFormat);
            ////////////////            }
            ////////////////            else
            ////////////////            {
            ////////////////                Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////////                e.Graphics.DrawString(dizayn39 + " ", fontBold, siyah, Convert.ToInt32(dizayn40), y+ 6, drawFormat);
            ////////////////            }
            ////////////////            y = y + Convert.ToInt32(dizayn68);
            ////////////////            if (dizayn97 == "0")
            ////////////////            {
            ////////////////                e.Graphics.DrawString(dizayn36, font, siyah, Convert.ToInt32(dizayn37), y + 6, drawFormat);
            ////////////////            }
            ////////////////            else
            ////////////////            {
            ////////////////                Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////////                e.Graphics.DrawString(dizayn36 + " ", fontBold, siyah, Convert.ToInt32(dizayn37), y + 6, drawFormat);
            ////////////////            }
            ////////////////        #endregion

            ////////////////            sqlCon.Close();
            ////////////////            sqlCon.Open();
            ////////////////            SqlCommand mycmd27 = new SqlCommand("update sip_detay_tbl set sip_detay_alt_adisyon='1' " +
            ////////////////            "where sip_detay_adisyon_no=@1", sqlCon);
            ////////////////            mycmd27.Parameters.Clear();
            ////////////////            mycmd27.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////////            SqlDataAdapter myadpt27 = new SqlDataAdapter(mycmd27);
            ////////////////            this.DialogResult = DialogResult.OK;
            ////////////////         //   this.Close();

            ////////////////        }
            ////////////////    }
            ////////////////}
            #endregion
            #region new code
            DovizBul();
            {
                sqlCon.Close();
                sqlCon.Open();
                #region tasarýmý çek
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
                   ",[tbl_adisyon_dizayn_85],[tbl_adisyon_dizayn_86],[tbl_adisyon_dizayn_87] " +
                   ",[tbl_adisyon_dizayn_90],[tbl_adisyon_dizayn_91],[tbl_adisyon_dizayn_92],[tbl_adisyon_dizayn_93]," +
                   "[tbl_adisyon_dizayn_94],[tbl_adisyon_dizayn_95],[tbl_adisyon_dizayn_96],[tbl_adisyon_dizayn_97]," +
                   "[tbl_adisyon_dizayn_98],[tbl_adisyon_dizayn_99],[tbl_adisyon_dizayn_100],[tbl_adisyon_dizayn_101]," +
                   "[tbl_adisyon_dizayn_102],[tbl_adisyon_dizayn_103],[tbl_adisyon_dizayn_104]," +
                   "[tbl_adisyon_dizayn_105],[tbl_adisyon_dizayn_106],[tbl_adisyon_dizayn_107]," +
                   "[tbl_adisyon_dizayn_108],[tbl_adisyon_dizayn_109],[tbl_adisyon_dizayn_110]," +
                   "[tbl_adisyon_dizayn_111],[tbl_adisyon_dizayn_112]" +
                   "FROM [tbl_adisyon_dizayn] where tbl_adisyon_varsayilan='1' and " +
                   "tbl_adisyon_dizayn_tip_id='3' and tbl_adisyon_dizayn_durum='1'";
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
                    string dizayn104 = mysqlrdrprint["tbl_adisyon_dizayn_104"].ToString();
                    string dizayn105 = mysqlrdrprint["tbl_adisyon_dizayn_105"].ToString();
                    string dizayn106 = mysqlrdrprint["tbl_adisyon_dizayn_106"].ToString();
                    string dizayn107 = mysqlrdrprint["tbl_adisyon_dizayn_107"].ToString();
                    string dizayn108 = mysqlrdrprint["tbl_adisyon_dizayn_108"].ToString();
                    string dizayn109 = mysqlrdrprint["tbl_adisyon_dizayn_109"].ToString();
                    string dizayn110 = mysqlrdrprint["tbl_adisyon_dizayn_110"].ToString();
                    string dizayn111 = mysqlrdrprint["tbl_adisyon_dizayn_111"].ToString();
                    string dizayn112 = mysqlrdrprint["tbl_adisyon_dizayn_112"].ToString();
                    #endregion
                    StringFormat drawFormat = new StringFormat();
                    drawFormat.FormatFlags = StringFormatFlags.DisplayFormatControl;
                    #region adisyon bastýrýrlýyor
                    if (mysqlrdrprint["tbl_adisyon_dizayn_102"].ToString() == "")
                    {
                        dizayn102 = "1";
                    }
                    if (mysqlrdrprint["tbl_adisyon_dizayn_103"].ToString() == "")
                    {
                        dizayn103 = "1";
                    }
                    if (mysqlrdrprint["tbl_adisyon_dizayn_104"].ToString() == "")
                    {
                        dizayn104 = "1";
                    }
                    Font font = new Font("arial", Convert.ToInt32(dizayn102));//Times New Roman-Arial
                    Brush siyah;
                    siyah = Brushes.Black;
                    sqlCon.Close();
                    sqlCon.Open();
                    SqlCommand mycmd3 = new SqlCommand("SELECT sum(odeme_tutar)as tutar FROM odeme_tbl where odeme_adisyon_no=@1 group by odeme_adisyon_no", sqlCon);
                    mycmd3.Parameters.Clear();
                    mycmd3.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;

                    SqlDataReader mydr3 = mycmd3.ExecuteReader();
                    if (mydr3.Read())
                    {

                        podenmis = mydr3["tutar"].ToString();

                    }
                    else
                    {
                        podenmis = "0";
                    }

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


                            ptoplam = Convert.ToDecimal(dr33["toptoplam"]).ToString("#,##0.00");
                            //pindirim = dr33["sip_detay_indirim_tutar"].ToString();
                            label1.Text = ptoplam;
                            //label1.Text = pindirim;
                        }
                    }
                    SqlCommand mycmd1 = new SqlCommand("select kullanici_ad,sip_detay_tutar,masa_ad,sip_detay_alt_adisyon," +
                "sip_detay_adisyon_no,sip_detay_indirim_tutar,sip_detay_kuver_adet,sip_detay_acilis_tarih " +
                "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
                "inner join masa_tbl on masa_id=sip_detay_masa_id inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no " +
                "where sip_detay_adisyon_no=@1", sqlCon);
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
                            adkul = adkul.Replace("Ý", "I");
                            adkul = adkul.Replace("ý", "i");
                            adkul = adkul.Replace("Ð", "G");
                            adkul = adkul.Replace("ð", "g");
                            adkul = adkul.Replace("Þ", "S");
                            adkul = adkul.Replace("þ", "s");
                            adkul = adkul.Replace("Ç", "C");
                            adkul = adkul.Replace("ç", "c");

                            pkuver = dr1["sip_detay_kuver_adet"].ToString();
                            pgarson = adkul;
                            pmasa = dr1["masa_ad"].ToString();
                            // ptoplam = dr1["sip_detay_tutar"].ToString();
                            pindirim = Convert.ToDecimal(dr1["sip_detay_indirim_tutar"]).ToString("#,##0.00");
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
                        e.Graphics.DrawString("Hýzlý Þatýþ", fontBold, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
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
                    ////////////////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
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
                        e.Graphics.DrawString(dizayn31 + " ", fontBold, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
                    }
                    e.Graphics.DrawString("-----------------------------------------------------------------", font, siyah, 1, Convert.ToInt32(dizayn23) + 2, drawFormat);
                    Font font2 = new Font("arial", Convert.ToInt32(dizayn103));
                    #region karýsýk olmadan bas
                    sqlCon.Close();
                    sqlCon.Open();
                    //SqlCommand mycmd = new SqlCommand("select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
                    //    "sum(sip_temp_miktar)as toplam,sip_temp_porsiyon_miktar as adet,sum(sip_temp_tutar)as tutartoplam,sip_temp_porsiyon from sip_temp_tbl " +
                    //    "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 " +
                    //    "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
                    //    "sip_temp_alt_id,sip_temp_miktar,sip_temp_porsiyon,sip_temp_porsiyon_miktar order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar", sqlCon);
                    SqlCommand mycmd = new SqlCommand("select sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sum(sip_temp_miktar) as sip_temp_miktar, count(sip_temp_stk_krt_id)as toplam,sum(sip_temp_tutar) as tutartoplam,sum(sip_temp_porsiyon_miktar) as adet,MAX(sip_temp_id) as sip_temp_id,sip_temp_porsiyon from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' group by sip_temp_stk_krt_id,sip_temp_alt_id,stk_krt_ad,sip_temp_miktar,sip_temp_porsiyon,sip_temp_porsiyon_miktar", sqlCon);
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

                            #region tüm ürünler bastýrýlýyo
                            string ad = dr["stk_krt_ad"].ToString().Replace("ü", "u");
                            ad = dr["stk_krt_ad"].ToString().Replace("Ü", "U");
                            ad = ad.Replace("ö", "o");
                            ad = ad.Replace("Ö", "O");
                            ad = ad.Replace("Ý", "I");
                            ad = ad.Replace("ý", "i");
                            ad = ad.Replace("Ð", "G");
                            ad = ad.Replace("ð", "g");
                            ad = ad.Replace("Þ", "S");
                            ad = ad.Replace("þ", "s");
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
                                //////if (tip == ".")
                                //////{
                                //////    e.Graphics.DrawString(dr["toplam"].ToString(), font2, siyah, Convert.ToInt32(dizayn64), y, drawFormat);
                                //////}
                                //////else
                                //////{
                                string adet = dr["adet"].ToString();
                                adet = Convert.ToString(Convert.ToDecimal(adet).ToString("#,##0.##"));
                                string toplam = dr["tutartoplam"].ToString();
                                toplam = Convert.ToString(Convert.ToDecimal(toplam).ToString("#,##0.00#"));
                                //string miktar = tip;
                                //miktar = Convert.ToString(Convert.ToDecimal(miktar).ToString("#,##0.##"));
                                string mikt = dr["sip_temp_miktar"].ToString();
                                string miktar = Convert.ToString(Convert.ToDecimal(mikt).ToString("#,##0.##"));
                                //if (miktar == "0.5")
                                //{
                                //    yazili = "-Yarým";
                                //}
                                //if (miktar == "1")
                                //{
                                //    yazili = "-Bir";
                                //}
                                //if (miktar == "1.5")
                                //{
                                //    yazili = "-Bir Buçuk";
                                //}
                                //if (miktar == "2")
                                //{
                                //    yazili = "-Duble";
                                //}
                                e.Graphics.DrawString(miktar + "      " + adet + pors, font2, siyah, Convert.ToInt32(dizayn64), y);
                                e.Graphics.DrawString(toplam, font2, siyah, Convert.ToInt32(dizayn66), y);
                                //////}
                                #region ekstra ozellik ekleye bakýlýyor
                                sqlCon.Close();
                                sqlCon.Open();
                                //SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                //    "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", sqlCon);
                                SqlCommand mycmd7 = new SqlCommand("select ekstra_ad from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                    "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2", sqlCon);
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
                                sqlCon.Close();
                                sqlCon.Open();
                                //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                SqlCommand mycmd22 = new SqlCommand("select ekstra_mlzm_ekle_mlzm_id," +
                                   "stk_krt_ad as malzemeAd,sum(ekstra_mlzm_ekle_miktar) as ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
                                   "sum(ekstra_mlzm_ekle_ek_fiyat) as ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
                                   "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_adsyon_no='" + frmAnaForm.adisyonNo + "'" +
                                   " and ekstra_mlzm_ekle_stk_krt_id=@1 group by ekstra_mlzm_ekle_mlzm_id,stk_krt_ad,ekstra_mlzm_ekle_birim_ad", sqlCon);
                                mycmd22.Parameters.Clear();
                                mycmd22.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                                mycmd22.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                mycmd22.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                SqlDataAdapter myadpt22 = new SqlDataAdapter(mycmd22);
                                DataSet ds22 = new DataSet();
                                myadpt22.Fill(ds22);
                                DataRowCollection drc22 = ds22.Tables[0].Rows;
                                int sayi22 = drc22.Count;
                                if (sayi22 > 0)
                                {
                                    #region urun ozellik kayýt ediliyo
                                    foreach (DataRow dr22 in drc22)
                                    {

                                        ad = dr22["malzemeAd"].ToString().Replace("ü", "u");
                                        ad = dr22["malzemeAd"].ToString().Replace("Ü", "U");
                                        ad = ad.Replace("ö", "o");
                                        ad = ad.Replace("Ö", "O");
                                        ad = ad.Replace("Ý", "I");
                                        ad = ad.Replace("ý", "i");
                                        ad = ad.Replace("Ð", "G");
                                        ad = ad.Replace("ð", "g");
                                        ad = ad.Replace("Þ", "S");
                                        ad = ad.Replace("þ", "s");
                                        ad = ad.Replace("Ç", "C");
                                        ad = ad.Replace("ç", "c");
                                        string miktar2 = Convert.ToString(Convert.ToDecimal(dr22["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
                                        string tutar = Convert.ToString(Convert.ToDecimal(dr22["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
                                        if (ad.Length > 25)
                                            ad = ad.Substring(0, 25);
                                        else
                                            ad = ad;
                                        e.Graphics.DrawString(ad + " " + miktar2 + "X" + tutar, font2, siyah, Convert.ToInt32(dizayn62) + 5, y);
                                        y = y + Convert.ToInt32(dizayn68);


                                    }
                                    #endregion
                                }
                                sqlCon.Close();
                                sqlCon.Open();
                                SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                mycmd2.Parameters.Clear();
                                mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();

                                SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
                                DataSet ds2 = new DataSet();
                                myadpt2.Fill(ds2);
                                DataRowCollection drc2 = ds2.Tables[0].Rows;
                                int sayi2 = drc2.Count;
                                if (sayi2 > 0)
                                {
                                    #region urun ozellik kayýt ediliyo
                                    foreach (DataRow dr2 in drc2)
                                    {

                                        ad = dr2["stk_krt_ad"].ToString().Replace("ü", "u");
                                        ad = dr2["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        ad = ad.Replace("ö", "o");
                                        ad = ad.Replace("Ö", "O");
                                        ad = ad.Replace("Ý", "I");
                                        ad = ad.Replace("ý", "i");
                                        ad = ad.Replace("Ð", "G");
                                        ad = ad.Replace("ð", "g");
                                        ad = ad.Replace("Þ", "S");
                                        ad = ad.Replace("þ", "s");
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
                                #region ekstra ozellik ekleye bakýlýyor
                                //sqlCon.Close();
                                //sqlCon.Open();
                                //SqlCommand mycmd71 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                //    "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2", sqlCon);
                                //mycmd71.Parameters.Clear();
                                //mycmd71.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                                //mycmd71.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                //SqlDataAdapter myadpt71 = new SqlDataAdapter(mycmd7);
                                //DataSet ds71 = new DataSet();
                                //myadpt71.Fill(ds71);
                                //DataRowCollection drc71 = ds71.Tables[0].Rows;
                                //int sayi71 = drc71.Count;
                                //if (sayi71 > 0)
                                //{

                                //    foreach (DataRow dr71 in drc71)
                                //    {
                                //        string ozelad1;
                                //        if (dr71["ekstra_ad"].ToString().Length > 20)
                                //            ozelad1 = dr71["ekstra_ad"].ToString().Substring(0, 20);
                                //        else
                                //            ozelad1 = dr71["ekstra_ad"].ToString();
                                //        e.Graphics.DrawString(ozelad1, font2, siyah, 20, y + 5);
                                //        y = y + 5;

                                //    }
                                //}
                                #endregion
                                y = y + Convert.ToInt32(dizayn68);

                            #endregion

                            }
                        }
                    #endregion
                        #region karýsýk bas
                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
                        " where sip_temp_adisyon_no=@1  and sip_temp_stk_krt_id='1' group by sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar", sqlCon);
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
                                #region tüm ürünler bastýrýlýyo
                                string ad11;
                                ad11 = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
                                ad11 = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
                                ad11 = ad11.Replace("ö", "o");
                                ad11 = ad11.Replace("Ö", "O");
                                ad11 = ad11.Replace("Ý", "I");
                                ad11 = ad11.Replace("ý", "i");
                                ad11 = ad11.Replace("Ð", "G");
                                ad11 = ad11.Replace("ð", "g");
                                ad11 = ad11.Replace("Þ", "S");
                                ad11 = ad11.Replace("þ", "s");
                                ad11 = ad11.Replace("Ç", "C");
                                ad11 = ad11.Replace("ç", "c");
                                if (ad11.Length > 15)
                                    ad11 = ad11.Substring(0, 15);
                                else
                                    ad11 = ad11;

                                e.Graphics.DrawString(ad11, font2, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
                                // buradan iti baren adisyonda krýþýðýn alt kýsmý basýlýyor
                                sqlCon.Close();
                                sqlCon.Open();
                                sqlCom.CommandText = "select * from stk_krt_tbl inner join sip_temp_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_alt_id=@1";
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
                                        adkar = adkar.Replace("Ý", "I");
                                        adkar = adkar.Replace("ý", "i");
                                        adkar = adkar.Replace("Ð", "G");
                                        adkar = adkar.Replace("ð", "g");
                                        adkar = adkar.Replace("Þ", "S");
                                        adkar = adkar.Replace("þ", "s");
                                        adkar = adkar.Replace("Ç", "C");
                                        adkar = adkar.Replace("ç", "c");
                                        if (adkar.Length > 25)
                                            adkar = adkar.Substring(0, 25);
                                        else
                                            adkar = adkar;

                                        e.Graphics.DrawString(adkar, font2, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
                                        e.Graphics.DrawString(string.Format(" {0}    {1,5:#,###.00;-#,###.00}", "", Convert.ToDecimal(drkar["sip_temp_tutar"].ToString()).ToString("#,##0.00")), font2, siyah, Convert.ToInt32(dizayn66), y, drawFormat);
                                        y = y + Convert.ToInt32(dizayn68);
                                        #region ekstra ozellik ekleye bakýlýyor
                                        //////sqlCon.Close();
                                        //////sqlCon.Open();
                                        //////SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                        //////    "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", sqlCon);
                                        //////mycmd7.Parameters.Clear();
                                        //////mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        //////mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                        //////mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                                        //////SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
                                        //////DataSet ds7 = new DataSet();
                                        //////myadpt7.Fill(ds7);
                                        //////DataRowCollection drc7 = ds7.Tables[0].Rows;
                                        //////int sayi7 = drc7.Count;
                                        //////if (sayi7 > 0)
                                        //////{

                                        //////    foreach (DataRow dr7 in drc7)
                                        //////    {
                                        //////        string ozelad1;
                                        //////        if (dr7["ekstra_ad"].ToString().Length > 20)
                                        //////            ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
                                        //////        else
                                        //////            ozelad1 = dr7["ekstra_ad"].ToString();
                                        //////        e.Graphics.DrawString(ozelad1, font2, siyah, 20, y + 5);
                                        //////        y = y + 5;

                                        //////    }
                                        //////}
                                        //////y = y + Convert.ToInt32(dizayn68);

                                        //////sqlCon.Close();
                                        //////sqlCon.Open();
                                        //////SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        //////mycmd2.Parameters.Clear();
                                        //////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

                                        //////SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
                                        //////DataSet ds2 = new DataSet();
                                        //////myadpt2.Fill(ds2);
                                        //////DataRowCollection drc2 = ds2.Tables[0].Rows;
                                        //////int sayi2 = drc2.Count;
                                        //////if (sayi2 > 0)
                                        //////{
                                        //////    #region urun ozellik kayýt ediliyo
                                        //////    foreach (DataRow dr2 in drc2)
                                        //////    {
                                        //////        string ad = "";
                                        //////        ad = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
                                        //////        ad = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        //////        ad = ad.Replace("ö", "o");
                                        //////        ad = ad.Replace("Ö", "O");
                                        //////        ad = ad.Replace("Ý", "I");
                                        //////        ad = ad.Replace("ý", "i");
                                        //////        ad = ad.Replace("Ð", "G");
                                        //////        ad = ad.Replace("ð", "g");
                                        //////        ad = ad.Replace("Þ", "S");
                                        //////        ad = ad.Replace("þ", "s");
                                        //////        ad = ad.Replace("Ç", "C");
                                        //////        ad = ad.Replace("ç", "c");
                                        //////        if (ad.Length > 25)
                                        //////            ad = ad.Substring(0, 25);
                                        //////        else
                                        //////            ad = ad;
                                        //////        e.Graphics.DrawString(ad, font2, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
                                        //////        y = y + Convert.ToInt32(dizayn68);


                                        //////    }
                                        //////    #endregion
                                        //////}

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
                                    #region urun ozellik kayýt ediliyo
                                    foreach (DataRow dr12 in drc12)
                                    {

                                        ad11 = dr12["stk_krt_ad"].ToString().Replace("ü", "u");
                                        ad11 = dr12["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        ad11 = ad11.Replace("ö", "o");
                                        ad11 = ad11.Replace("Ö", "O");
                                        ad11 = ad11.Replace("Ý", "I");
                                        ad11 = ad11.Replace("ý", "i");
                                        ad11 = ad11.Replace("Ð", "G");
                                        ad11 = ad11.Replace("ð", "g");
                                        ad11 = ad11.Replace("Þ", "S");
                                        ad11 = ad11.Replace("þ", "s");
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
                                        //if (karmiktar == "0.5")
                                        //{
                                        //    karyazili = "- Yarým";
                                        //}
                                        //if (karmiktar == "1")
                                        //{
                                        //    karyazili = "- Bir";
                                        //}
                                        //if (karmiktar == "1.5")
                                        //{
                                        //    karyazili = "- Bir Buçuk";
                                        //}
                                        //if (karmiktar == "2")
                                        //{
                                        //    karyazili = "- Duble";
                                        //}
                                        //else
                                        //{
                                        //    karyazili = "";
                                        //}
                                        e.Graphics.DrawString(karmiktar + "X1", font2, siyah, Convert.ToInt32(dizayn64), y + 5);
                                        e.Graphics.DrawString(kartutar, font2, siyah, Convert.ToInt32(dizayn66), y + 5);
                                        //////#region ekstra ozellik ekleye bakýlýyor
                                        //////sqlCon.Close();
                                        //////sqlCon.Open();
                                        //////SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id where ekstra_ekle_stk_krt_id=@1", sqlCon);
                                        //////mycmd7.Parameters.Clear();
                                        //////mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        //////SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
                                        //////DataSet ds7 = new DataSet();
                                        //////myadpt7.Fill(ds7);
                                        //////DataRowCollection drc7 = ds7.Tables[0].Rows;
                                        //////int sayi7 = drc7.Count;
                                        //////if (sayi7 > 0)
                                        //////{

                                        //////    foreach (DataRow dr7 in drc7)
                                        //////    {
                                        //////        string ozelad1;
                                        //////        if (dr7["ekstra_ad"].ToString().Length > 20)
                                        //////            ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
                                        //////        else
                                        //////            ozelad1 = dr7["ekstra_ad"].ToString();
                                        //////        e.Graphics.DrawString(ozelad1, font2, siyah, 20, y);
                                        //////        y = y + 5;

                                        //////    }
                                        //////}
                                        //////y = y + Convert.ToInt32(dizayn68);
                                        //////sqlCon.Close();
                                        //////sqlCon.Open();
                                        ////////SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        //////SqlCommand mycmd23 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
                                        //////    "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
                                        //////    "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
                                        //////    "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
                                        //////    "and ekstra_mlzm_ekle_sip_temp_id=@2", sqlCon);
                                        //////mycmd23.Parameters.Clear();
                                        //////mycmd23.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        //////mycmd23.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                                        //////mycmd23.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                        //////SqlDataAdapter myadpt23 = new SqlDataAdapter(mycmd23);
                                        //////DataSet ds23 = new DataSet();
                                        //////myadpt23.Fill(ds23);
                                        //////DataRowCollection drc23 = ds23.Tables[0].Rows;
                                        //////int sayi23 = drc23.Count;
                                        //////if (sayi23 > 0)
                                        //////{
                                        //////    #region urun ozellik kayýt ediliyo
                                        //////    foreach (DataRow dr23 in drc23)
                                        //////    {
                                        //////        string ad = "";
                                        //////        ad = dr23["malzemeAd"].ToString().Replace("ü", "u");
                                        //////        ad = dr23["malzemeAd"].ToString().Replace("Ü", "U");
                                        //////        ad = ad.Replace("ö", "o");
                                        //////        ad = ad.Replace("Ö", "O");
                                        //////        ad = ad.Replace("Ý", "I");
                                        //////        ad = ad.Replace("ý", "i");
                                        //////        ad = ad.Replace("Ð", "G");
                                        //////        ad = ad.Replace("ð", "g");
                                        //////        ad = ad.Replace("Þ", "S");
                                        //////        ad = ad.Replace("þ", "s");
                                        //////        ad = ad.Replace("Ç", "C");
                                        //////        ad = ad.Replace("ç", "c");
                                        //////        string miktar = Convert.ToString(Convert.ToDecimal(dr11["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
                                        //////        string tutar = Convert.ToString(Convert.ToDecimal(dr11["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
                                        //////        if (ad.Length > 25)
                                        //////            ad = ad.Substring(0, 25);
                                        //////        else
                                        //////            ad = ad;
                                        //////        e.Graphics.DrawString(ad + " " + miktar + "X" + tutar, font2, siyah, Convert.ToInt32(dizayn62) + 5, y);
                                        //////        y = y + Convert.ToInt32(dizayn68);


                                        //////    }
                                        //////}
                                        //////    #endregion
                                        //////sqlCon.Close();
                                        //////sqlCon.Open();
                                        //////SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        //////mycmd2.Parameters.Clear();
                                        //////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

                                        //////SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
                                        //////DataSet ds2 = new DataSet();
                                        //////myadpt2.Fill(ds2);
                                        //////DataRowCollection drc2 = ds2.Tables[0].Rows;
                                        //////int sayi2 = drc2.Count;
                                        //////if (sayi2 > 0)
                                        //////{
                                        //////    #region urun ozellik kayýt ediliyo
                                        //////    foreach (DataRow dr2 in drc2)
                                        //////    {
                                        //////        string ad = "";
                                        //////        ad = dr2["stk_krt_ad"].ToString().Replace("ü", "u");
                                        //////        ad = dr2["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        //////        ad = ad.Replace("ö", "o");
                                        //////        ad = ad.Replace("Ö", "O");
                                        //////        ad = ad.Replace("Ý", "I");
                                        //////        ad = ad.Replace("ý", "i");
                                        //////        ad = ad.Replace("Ð", "G");
                                        //////        ad = ad.Replace("ð", "g");
                                        //////        ad = ad.Replace("Þ", "S");
                                        //////        ad = ad.Replace("þ", "s");
                                        //////        ad = ad.Replace("Ç", "C");
                                        //////        ad = ad.Replace("ç", "c");
                                        //////        if (ad.Length > 25)
                                        //////            ad = ad.Substring(0, 25);
                                        //////        else
                                        //////            ad = ad;
                                        //////        e.Graphics.DrawString(ad, font2, siyah, Convert.ToInt32(dizayn62) + 5, y);
                                        //////        y = y + Convert.ToInt32(dizayn68);


                                        //////    }
                                        //////    #endregion
                                        //////}

                                        //////#endregion
                                        //////#region ozellik ekleye bakýlýyor
                                        //////sqlCon.Close();
                                        //////sqlCon.Open();
                                        //////SqlCommand mycmd13 = new SqlCommand("select * from tbl_ozellik_ekle inner join stk_krt_tbl on stk_krt_id=tbl_ozellik_ekle_urun_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        //////mycmd13.Parameters.Clear();
                                        //////mycmd13.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        //////SqlDataAdapter myadpt13 = new SqlDataAdapter(mycmd13);
                                        //////DataSet ds13 = new DataSet();
                                        //////myadpt13.Fill(ds13);
                                        //////DataRowCollection drc13 = ds13.Tables[0].Rows;
                                        //////int sayi13 = drc13.Count;
                                        //////if (sayi13 > 0)
                                        //////{

                                        //////    foreach (DataRow dr13 in drc13)
                                        //////    {
                                        //////        string ozelad;
                                        //////        if (dr13["stk_krt_ad"].ToString().Length > 20)
                                        //////            ozelad = dr13["stk_krt_ad"].ToString().Substring(0, 20);
                                        //////        else
                                        //////            ozelad = dr13["stk_krt_ad"].ToString();
                                        //////        e.Graphics.DrawString(ozelad, font2, siyah, 10, y);
                                        //////        e.Graphics.DrawString("1", font2, siyah, 50, y);
                                        //////        e.Graphics.DrawString(dr13["tbl_ozellik_ekle_durum"].ToString(), font2, siyah, 55, y);
                                        //////        y = y + 5;

                                        //////    }
                                        //////}

                                        //////#endregion
                                        y = y + Convert.ToInt32(dizayn68);

                                    }
                                    #endregion
                                }

                                #endregion

                            }
                        }
                        #endregion
                        e.Graphics.PageUnit = GraphicsUnit.Millimeter;

                        font = new Font("Times New Roman", Convert.ToUInt32(dizayn104));
                        e.Graphics.DrawString("--------------------------------------------------------------------------", font, siyah, Convert.ToInt32(dizayn43) - 6, y + 2, drawFormat);
                        int font3 = Convert.ToInt32(dizayn104);
                        y = y + Convert.ToInt32(dizayn68) + 2;
                        if (dizayn98 == "0")
                        {
                            e.Graphics.DrawString(dizayn42, font, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
                        }
                        else
                        {
                            Font fontBold = new Font("arial", font3, FontStyle.Bold);
                            e.Graphics.DrawString(dizayn42 + " ", fontBold, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
                        }
                        if (ptoplam != "")
                            ptoplam = Convert.ToString(Convert.ToDecimal(ptoplam).ToString("#,##0.00"));
                        e.Graphics.DrawString(ptoplam, font, siyah, Convert.ToInt32(dizayn45), y, drawFormat);
                        if (ptoplam!=indirimardýtutar)
                        {
                            if (pindirim != "0")
                            {
                                decimal pfark =Convert.ToDecimal(ptoplam) - Convert.ToDecimal(indirimardýtutar);
                                string muskartind=Convert.ToString(Convert.ToDecimal(pfark).ToString("#,##0.00"));
                                mustkartin = muskartind;
                                y = y; //+ Convert.ToInt32(dizayn68);
                                if (dizayn99 == "0")
                                {
                                    e.Graphics.DrawString(dizayn47, font, siyah, Convert.ToInt32(dizayn48), y + Convert.ToInt32(dizayn49), drawFormat);
                                    if (pindirim != "")
                                        pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
                                    e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                                }
                                else
                                {
                                    Font fontBold = new Font("arial", Convert.ToInt32(dizayn104), FontStyle.Bold);
                                    e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y + Convert.ToInt32(dizayn49), drawFormat);
                                    e.Graphics.DrawString(pindirim, fontBold, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                                }
                            }
                            else
	                        {
                                decimal pfark =Convert.ToDecimal(ptoplam) - Convert.ToDecimal(indirimardýtutar);
                                string muskartind = "0";//Convert.ToString(Convert.ToDecimal(pfark).ToString("#,##0.00"));
                                mustkartin = muskartind;
                                y = y; //+ Convert.ToInt32(dizayn68);
                                if (dizayn99 == "0")
                                {
                                    e.Graphics.DrawString(dizayn47, font, siyah, Convert.ToInt32(dizayn48), y + Convert.ToInt32(dizayn49), drawFormat);
                                    if (pindirim != "")
                                        pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
                                    e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                                }
                                else
                                {
                                    Font fontBold = new Font("arial", Convert.ToInt32(dizayn104), FontStyle.Bold);
                                    e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y + Convert.ToInt32(dizayn49), drawFormat);
                                    //e.Graphics.DrawString(pindirim, fontBold, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                                     e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                                }
	                        }
                        }
                        ////////if (pindirim != "0")
                        ////////{
                        ////////    y = y + Convert.ToInt32(dizayn68);
                        ////////    if (dizayn99 == "0")
                        ////////    {
                        ////////        e.Graphics.DrawString(dizayn47, font, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
                        ////////    }
                        ////////    else
                        ////////    {
                        ////////        Font fontBold = new Font("arial", font3, FontStyle.Bold);
                        ////////        e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
                        ////////    }

                        ////////    if (pindirim != "")
                        ////////        pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
                        ////////    e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn45), y, drawFormat);
                        ////////}
                        if (podenmis != "0")
                        {
                            y = y + Convert.ToInt32(dizayn68);
                            if (dizayn100 == "0")
                            {
                                e.Graphics.DrawString(dizayn52, font, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
                            }
                            else
                            {
                                Font fontBold = new Font("arial", font3, FontStyle.Bold);
                                e.Graphics.DrawString(dizayn52 + " ", fontBold, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
                            }

                            if (podenmis != "")
                                podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
                            e.Graphics.DrawString(podenmis, font, siyah, Convert.ToInt32(dizayn55), y, drawFormat);
                        }
                        string podenecek;
                        podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim)));
                        y = y + Convert.ToInt32(dizayn68);
                        if (dizayn101 == "0")
                        {
                            e.Graphics.DrawString(dizayn57, font, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
                        }
                        else
                        {
                            Font fontBold = new Font("arial", font3, FontStyle.Bold);
                            e.Graphics.DrawString(dizayn57 + " ", fontBold, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
                        }

                        if (podenecek != "")
                            podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
                        e.Graphics.DrawString(podenecek, font, siyah, Convert.ToInt32(dizayn60), y, drawFormat);
                        //e.Graphics.DrawString(Dil.MetinCevir("ODENECEK_TUTAR($)"), font, siyah, Convert.ToInt32(dizayn105), y + Convert.ToInt32(dizayn106), drawFormat);
                        //e.Graphics.DrawString(Dil.MetinCevir("ODENECEK_TUTAR(E)"), font, siyah, Convert.ToInt32(dizayn109), y + Convert.ToInt32(dizayn110), drawFormat);
                        lblDolar.Text = Convert.ToString(Convert.ToDouble(podenecek) / Convert.ToDouble(dolardeger));
                        if (lblDolar.Text == "Infinity" || lblDolar.Text == "NaN")
                        {
                            lblDolar.Text = "0";
                        }
                        if (lblDolar.Text != "0")
                        {
                           // e.Graphics.DrawString(Convert.ToDecimal(lblDolar.Text).ToString("#,##0.00"), font, siyah, Convert.ToInt32(dizayn107), y + Convert.ToInt32(dizayn108), drawFormat);//Convert.ToInt32(dizayn60)
                        }
                        lblEuro.Text = Convert.ToString(Convert.ToDouble(podenecek) / Convert.ToDouble(eurodeger));
                        if (lblEuro.Text == "Infinity" || lblEuro.Text == "NaN")
                        {
                            lblEuro.Text = "0";
                        }
                        if (lblEuro.Text != "0")
                        {
                          //  e.Graphics.DrawString(Convert.ToDecimal(lblEuro.Text).ToString("#,##0.00"), font, siyah, Convert.ToInt32(dizayn111), y + Convert.ToInt32(dizayn112), drawFormat); //Convert.ToInt32(dizayn60)
                        }


                        y = y + 10;

                        y = y + Convert.ToInt32(dizayn68);
                        if (dizayn96 == "0")
                        {
                            e.Graphics.DrawString(dizayn39, font, siyah, Convert.ToInt32(dizayn40), y + 10, drawFormat);
                        }
                        else
                        {
                            Font fontBold = new Font("arial", font3, FontStyle.Bold);
                            e.Graphics.DrawString(dizayn39 + " ", fontBold, siyah, Convert.ToInt32(dizayn40), y + 10, drawFormat);
                        }
                        y = y + Convert.ToInt32(dizayn68);
                        if (dizayn97 == "0")
                        {
                            e.Graphics.DrawString(dizayn36, font, siyah, Convert.ToInt32(dizayn37), y, drawFormat);
                        }
                        else
                        {
                            Font fontBold = new Font("arial", font3, FontStyle.Bold);
                            e.Graphics.DrawString(dizayn36 + " ", fontBold, siyah, Convert.ToInt32(dizayn37), y, drawFormat);
                        }
                        ////sqlCon.Close();
                        ////sqlCon.Open();
                        ////SqlCommand mycmd21 = new SqlCommand("SELECT sip_detay_id,sip_detay_el_adisyon_no from sip_detay_tbl where sip_detay_adisyon_no=@1", sqlCon);
                        ////mycmd21.Parameters.Clear();
                        ////mycmd21.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        ////SqlDataAdapter myadpt21 = new SqlDataAdapter(mycmd21);
                        ////DataSet ds21 = new DataSet();
                        ////myadpt21.Fill(ds21);
                        ////SqlDataReader dataread = mycmd21.ExecuteReader();
                        ////if (dataread.Read())
                        ////{
                        ////    string eladisyon = "";
                        ////    eladisyon = dataread["sip_detay_el_adisyon_no"].ToString();
                        ////    e.Graphics.DrawString("El Adisyon no: " + eladisyon, font, siyah, 2, y + 10);
                        ////}
                        e.Graphics.DrawString(Dil.MetinCevir("SIRA_NUMARASI:_") + frmAnaForm.adisyonNo, font, siyah, Convert.ToInt32(dizayn43), y + 15, drawFormat);
                    #endregion

                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmd27 = new SqlCommand("update sip_detay_tbl set sip_detay_alt_adisyon='1' " +
                        "where sip_detay_adisyon_no=@1", sqlCon);
                        mycmd27.Parameters.Clear();
                        mycmd27.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataAdapter myadpt27 = new SqlDataAdapter(mycmd27);
                        this.Close();

                    }
                }
            }
            #endregion
        }
        private void txtKartNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cr_krt_tbl.Clear();
                kartno = "and cr_krt_kart_no='" + txtKartNo.Text + "'";
                gridDoldur();
                bilgiDoldur();
            }
        }
        private void dgvMusteri_SelectionChanged(object sender, EventArgs e)
        {
            //bul = "and cr_krt_id='" + dgvMusteri.CurrentRow.Cells[0].Value.ToString() + "'";
            //gridDoldur();
            //bilgiDoldur();
            //musteriyeni = "0";
        }
        private void txtAdi_TextChanged(object sender, EventArgs e)
        {            
            //unvan = "and cr_krt_unvan like '" + txtAdi.Text + "%'";
            //gridDoldur();
            //bilgiDoldur();
        }
        private void dgvMusteri_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //bul = "and cr_krt_id='" + dgvMusteri.CurrentRow.Cells[0].Value.ToString() + "'";
            ////gridDoldur();
            //bilgiDoldur();
            //musteriyeni = "0";
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            #region old code
            //////////{
            //////////    sqlCon.Close();
            //////////    sqlCon.Open();
            //////////    #region tasarýmý çek
            //////////    sqlCom.CommandText = "select [tbl_adisyon_dizayn_id],[tbl_adisyon_dizayn_tip_id]," +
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
            //////////       ",[tbl_adisyon_dizayn_90],[tbl_adisyon_dizayn_91],[tbl_adisyon_dizayn_92],[tbl_adisyon_dizayn_93]," +
            //////////       "[tbl_adisyon_dizayn_94],[tbl_adisyon_dizayn_95],[tbl_adisyon_dizayn_96],[tbl_adisyon_dizayn_97]," +
            //////////       "[tbl_adisyon_dizayn_98],[tbl_adisyon_dizayn_99],[tbl_adisyon_dizayn_100],[tbl_adisyon_dizayn_101]" +
            //////////       ",[tbl_adisyon_dizayn_85],[tbl_adisyon_dizayn_86],[tbl_adisyon_dizayn_87] " +
            //////////       "FROM [tbl_adisyon_dizayn] where tbl_adisyon_varsayilan='1' and " +
            //////////       "tbl_adisyon_dizayn_tip_id='2' and tbl_adisyon_dizayn_durum='1'";
            //////////    #endregion
            //////////    SqlDataReader mysqlrdrprint = sqlCom.ExecuteReader();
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
            //////////        #region adisyon bastýrýrlýyor
            //////////        Font font = new Font("arial", 9);//Times New Roman-Arial
            //////////        Brush siyah;
            //////////        siyah = Brushes.Black;
            //////////        sqlCon.Close();
            //////////        sqlCon.Open();
            //////////        SqlCommand mycmd3 = new SqlCommand("SELECT sum(odeme_tutar)as tutar FROM odeme_tbl where odeme_adisyon_no=@1 group by odeme_adisyon_no", sqlCon);
            //////////        mycmd3.Parameters.Clear();
            //////////        mycmd3.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;

            //////////        SqlDataReader mydr3 = mycmd3.ExecuteReader();
            //////////        if (mydr3.Read())
            //////////        {

            //////////            podenmis = mydr3["tutar"].ToString();

            //////////        }
            //////////        else
            //////////        {
            //////////            podenmis = "0";
            //////////        }

            //////////        sqlCon.Close();
            //////////        sqlCon.Open();
            //////////        SqlCommand mycmd33 = new SqlCommand("select sum(sip_temp_tutar) as toptoplam from sip_temp_tbl " +
            //////////    "where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'" +
            //////////    "group by sip_temp_adisyon_no", sqlCon);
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

            //////////                //string toplu = dr33["toptoplam"].ToString();
            //////////                ptoplam = dr33["toptoplam"].ToString();
            //////////                //pindirim = dr33["sip_detay_indirim_tutar"].ToString();
            //////////                label1.Text = ptoplam;
            //////////                //label1.Text = pindirim;
            //////////            }
            //////////        }
            //////////        SqlCommand mycmd1 = new SqlCommand("select kullanici_ad,sip_detay_tutar,masa_ad,sip_detay_alt_adisyon," +
            //////////    "sip_detay_adisyon_no,sip_detay_indirim_tutar,sip_detay_kuver_adet,sip_detay_acilis_tarih " +
            //////////    "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
            //////////    "inner join masa_tbl on masa_id=sip_detay_masa_id inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no " +
            //////////    "where sip_detay_adisyon_no=@1", sqlCon);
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
            //////////                adkul = adkul.Replace("Ý", "I");
            //////////                adkul = adkul.Replace("ý", "i");
            //////////                adkul = adkul.Replace("Ð", "G");
            //////////                adkul = adkul.Replace("ð", "g");
            //////////                adkul = adkul.Replace("Þ", "S");
            //////////                adkul = adkul.Replace("þ", "s");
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
            //////////        e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), font, siyah, Convert.ToInt32(dizayn2) , Convert.ToInt32(dizayn23) - 5);
            //////////        if (dizayn91 == "0")
            //////////        {
            //////////            e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
            //////////        }
            //////////        else
            //////////        {
            //////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            e.Graphics.DrawString(dizayn11 + " " + pgarson, fontBold, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
            //////////        }
            //////////        /////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            //////////        if (dizayn92 == "0")
            //////////        {
            //////////            e.Graphics.DrawString(dizayn6 + " " + pmasa, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            //////////        }
            //////////        else
            //////////        {
            //////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            e.Graphics.DrawString(dizayn6 + " " + pmasa, fontBold, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            //////////        }
            //////////        if (dizayn93 == "0")
            //////////        {
            //////////            e.Graphics.DrawString(dizayn16 + " " + pkuver, font, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
            //////////        }
            //////////        else
            //////////        {
            //////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            e.Graphics.DrawString(dizayn16 + " " + pkuver, fontBold, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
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
            //////////            e.Graphics.DrawString(dizayn31 + " ", fontBold, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
            //////////        }
            //////////        e.Graphics.DrawString("-----------------------------------------------------------------", font, siyah, 1, Convert.ToInt32(dizayn18) + 5, drawFormat);

            //////////        #region karýsýk olmadan bas
            //////////        sqlCon.Close();
            //////////        sqlCon.Open();
            //////////        //SqlCommand mycmd = new SqlCommand("select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
            //////////        //    "sum(sip_temp_miktar)as toplam,sum(sip_temp_tutar)as tutartoplam from sip_temp_tbl " +
            //////////        //    "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 " +
            //////////        //    "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
            //////////        //    "sip_temp_alt_id,sip_temp_miktar order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar", sqlCon);
            //////////        SqlCommand mycmd = new SqlCommand("select sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar, count(sip_temp_stk_krt_id)as toplam,sum(sip_temp_tutar) as tutartoplam, MAX(sip_temp_id) as sip_temp_id from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0'group by sip_temp_stk_krt_id,sip_temp_alt_id,stk_krt_ad,sip_temp_miktar ", sqlCon);
            //////////        //select sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
            //////////        //"count(sip_temp_stk_krt_id)as toplam,sum(sip_temp_tutar)as tutartoplam, "+
            //////////        //"max (sip_temp_id) sip_temp_id" +
            //////////        //" from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id "+
            //////////        //"where sip_temp_adisyon_no=@1 and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' "+
            //////////        //"group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar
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

            //////////                #region tüm ürünler bastýrýlýyo
            //////////                string ad = dr["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                ad = dr["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                ad = ad.Replace("ö", "o");
            //////////                ad = ad.Replace("Ö", "O");
            //////////                ad = ad.Replace("Ý", "I");
            //////////                ad = ad.Replace("ý", "i");
            //////////                ad = ad.Replace("Ð", "G");
            //////////                ad = ad.Replace("ð", "g");
            //////////                ad = ad.Replace("Þ", "S");
            //////////                ad = ad.Replace("þ", "s");
            //////////                ad = ad.Replace("Ç", "C");
            //////////                ad = ad.Replace("ç", "c");
            //////////                string kontid = dr["sip_temp_stk_krt_id"].ToString();
            //////////                if (kontid == "1")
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
            //////////                        e.Graphics.DrawString(miktar + " X ", font, siyah, Convert.ToInt32(dizayn64), y);
            //////////                        e.Graphics.DrawString(toplam, font, siyah, Convert.ToInt32(dizayn66), y);
            //////////                    }
            //////////                    #region ekstra ozellik ekleye bakýlýyor
            //////////                    sqlCon.Close();
            //////////                    sqlCon.Open();
            //////////                    SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
            //////////                        "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2", sqlCon);
            //////////                    mycmd7.Parameters.Clear();
            //////////                    mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////                    mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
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
            //////////                    sqlCon.Close();
            //////////                    sqlCon.Open();
            //////////                    //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////                    SqlCommand mycmd22 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
            //////////                        "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
            //////////                        "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
            //////////                        "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
            //////////                        "and ekstra_mlzm_ekle_sip_temp_id=@2", sqlCon);
            //////////                    mycmd22.Parameters.Clear();
            //////////                    mycmd22.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////                    mycmd22.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////                    mycmd22.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////                    SqlDataAdapter myadpt22 = new SqlDataAdapter(mycmd22);
            //////////                    DataSet ds22 = new DataSet();
            //////////                    myadpt22.Fill(ds22);
            //////////                    DataRowCollection drc22 = ds22.Tables[0].Rows;
            //////////                    int sayi22 = drc22.Count;
            //////////                    if (sayi22 > 0)
            //////////                    {
            //////////                        #region urun ozellik kayýt ediliyo
            //////////                        foreach (DataRow dr22 in drc22)
            //////////                        {

            //////////                            ad = dr22["malzemeAd"].ToString().Replace("ü", "u");
            //////////                            ad = dr22["malzemeAd"].ToString().Replace("Ü", "U");
            //////////                            ad = ad.Replace("ö", "o");
            //////////                            ad = ad.Replace("Ö", "O");
            //////////                            ad = ad.Replace("Ý", "I");
            //////////                            ad = ad.Replace("ý", "i");
            //////////                            ad = ad.Replace("Ð", "G");
            //////////                            ad = ad.Replace("ð", "g");
            //////////                            ad = ad.Replace("Þ", "S");
            //////////                            ad = ad.Replace("þ", "s");
            //////////                            ad = ad.Replace("Ç", "C");
            //////////                            ad = ad.Replace("ç", "c");
            //////////                            string miktar = Convert.ToString(Convert.ToDecimal(dr22["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            //////////                            string tutar = Convert.ToString(Convert.ToDecimal(dr22["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            //////////                            if (ad.Length > 25)
            //////////                                ad = ad.Substring(0, 25);
            //////////                            else
            //////////                                ad = ad;
            //////////                            e.Graphics.DrawString(ad + " " + miktar + "X" + tutar, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            //////////                            y = y + Convert.ToInt32(dizayn68);


            //////////                        }
            //////////                        #endregion
            //////////                    }
            //////////                    sqlCon.Close();
            //////////                    sqlCon.Open();
            //////////                    SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////                    mycmd2.Parameters.Clear();
            //////////                    mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();

            //////////                    SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            //////////                    DataSet ds2 = new DataSet();
            //////////                    myadpt2.Fill(ds2);
            //////////                    DataRowCollection drc2 = ds2.Tables[0].Rows;
            //////////                    int sayi2 = drc2.Count;
            //////////                    if (sayi2 > 0)
            //////////                    {
            //////////                        #region urun ozellik kayýt ediliyo
            //////////                        foreach (DataRow dr2 in drc2)
            //////////                        {

            //////////                            ad = dr2["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                            ad = dr2["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                            ad = ad.Replace("ö", "o");
            //////////                            ad = ad.Replace("Ö", "O");
            //////////                            ad = ad.Replace("Ý", "I");
            //////////                            ad = ad.Replace("ý", "i");
            //////////                            ad = ad.Replace("Ð", "G");
            //////////                            ad = ad.Replace("ð", "g");
            //////////                            ad = ad.Replace("Þ", "S");
            //////////                            ad = ad.Replace("þ", "s");
            //////////                            ad = ad.Replace("Ç", "C");
            //////////                            ad = ad.Replace("ç", "c");
            //////////                            if (ad.Length > 25)
            //////////                                ad = ad.Substring(0, 25);
            //////////                            else
            //////////                                ad = ad;
            //////////                            e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
            //////////                            y = y + Convert.ToInt32(dizayn68);


            //////////                        }
            //////////                        #endregion
            //////////                    }

            //////////                    #endregion
            //////////                    #region ekstra ozellik ekleye bakýlýyor
            //////////                    sqlCon.Close();
            //////////                    sqlCon.Open();
            //////////                    SqlCommand mycmd71 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
            //////////                        "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2", sqlCon);
            //////////                    mycmd71.Parameters.Clear();
            //////////                    mycmd71.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////                    mycmd71.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////                    SqlDataAdapter myadpt71 = new SqlDataAdapter(mycmd7);
            //////////                    DataSet ds71 = new DataSet();
            //////////                    myadpt71.Fill(ds71);
            //////////                    DataRowCollection drc71 = ds71.Tables[0].Rows;
            //////////                    int sayi71 = drc71.Count;
            //////////                    if (sayi71 > 0)
            //////////                    {

            //////////                        foreach (DataRow dr71 in drc71)
            //////////                        {
            //////////                            string ozelad1;
            //////////                            if (dr71["ekstra_ad"].ToString().Length > 20)
            //////////                                ozelad1 = dr71["ekstra_ad"].ToString().Substring(0, 20);
            //////////                            else
            //////////                                ozelad1 = dr71["ekstra_ad"].ToString();
            //////////                            e.Graphics.DrawString(ozelad1, font, siyah, 20, y + 5);
            //////////                            y = y + 5;

            //////////                        }
            //////////                    }
            //////////                    #endregion
            //////////                    y = y + Convert.ToInt32(dizayn68);

            //////////                #endregion

            //////////                }
            //////////            }
            //////////        #endregion
            //////////            #region karýsýk bas
            //////////            sqlCon.Close();
            //////////            sqlCon.Open();
            //////////            SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
            //////////            " where sip_temp_adisyon_no=@1  and sip_temp_stk_krt_id='1' group by sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar", sqlCon);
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
            //////////                    #region tüm ürünler bastýrýlýyo
            //////////                    string ad11;
            //////////                    ad11 = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                    ad11 = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                    ad11 = ad11.Replace("ö", "o");
            //////////                    ad11 = ad11.Replace("Ö", "O");
            //////////                    ad11 = ad11.Replace("Ý", "I");
            //////////                    ad11 = ad11.Replace("ý", "i");
            //////////                    ad11 = ad11.Replace("Ð", "G");
            //////////                    ad11 = ad11.Replace("ð", "g");
            //////////                    ad11 = ad11.Replace("Þ", "S");
            //////////                    ad11 = ad11.Replace("þ", "s");
            //////////                    ad11 = ad11.Replace("Ç", "C");
            //////////                    ad11 = ad11.Replace("ç", "c");
            //////////                    if (ad11.Length > 15)
            //////////                        ad11 = ad11.Substring(0, 15);
            //////////                    else
            //////////                        ad11 = ad11;

            //////////                    e.Graphics.DrawString(ad11, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            //////////                    // buradan iti baren adisyonda krýþýðýn alt kýsmý basýlýyor
            //////////                    sqlCon.Close();
            //////////                    sqlCon.Open();
            //////////                    sqlCom.CommandText = "select * from stk_krt_tbl inner join sip_temp_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_alt_id=@1";
            //////////                    sqlCom.Parameters.Clear();
            //////////                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["stk_krt_id"].ToString();
            //////////                    SqlDataAdapter myadptkar = new SqlDataAdapter(sqlCom);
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
            //////////                            adkar = adkar.Replace("Ý", "I");
            //////////                            adkar = adkar.Replace("ý", "i");
            //////////                            adkar = adkar.Replace("Ð", "G");
            //////////                            adkar = adkar.Replace("ð", "g");
            //////////                            adkar = adkar.Replace("Þ", "S");
            //////////                            adkar = adkar.Replace("þ", "s");
            //////////                            adkar = adkar.Replace("Ç", "C");
            //////////                            adkar = adkar.Replace("ç", "c");
            //////////                            if (adkar.Length > 25)
            //////////                                adkar = adkar.Substring(0, 25);
            //////////                            else
            //////////                                adkar = adkar;

            //////////                            e.Graphics.DrawString(adkar, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            //////////                            e.Graphics.DrawString(string.Format(" {0}    {1,5:#,###.00;-#,###.00}", "", Convert.ToDecimal(drkar["sip_temp_tutar"].ToString()).ToString("#,##0.00")), font, siyah, Convert.ToInt32(dizayn66), y, drawFormat);
            //////////                            y = y + Convert.ToInt32(dizayn68);
            //////////                            #region ekstra ozellik ekleye bakýlýyor
            //////////                            sqlCon.Close();
            //////////                            sqlCon.Open();
            //////////                            SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
            //////////                                "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2", sqlCon);
            //////////                            mycmd7.Parameters.Clear();
            //////////                            mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////                            mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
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

            //////////                            sqlCon.Close();
            //////////                            sqlCon.Open();
            //////////                            SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////                            mycmd2.Parameters.Clear();
            //////////                            mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

            //////////                            SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            //////////                            DataSet ds2 = new DataSet();
            //////////                            myadpt2.Fill(ds2);
            //////////                            DataRowCollection drc2 = ds2.Tables[0].Rows;
            //////////                            int sayi2 = drc2.Count;
            //////////                            if (sayi2 > 0)
            //////////                            {
            //////////                                #region urun ozellik kayýt ediliyo
            //////////                                foreach (DataRow dr2 in drc2)
            //////////                                {
            //////////                                    string ad = "";
            //////////                                    ad = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                                    ad = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                                    ad = ad.Replace("ö", "o");
            //////////                                    ad = ad.Replace("Ö", "O");
            //////////                                    ad = ad.Replace("Ý", "I");
            //////////                                    ad = ad.Replace("ý", "i");
            //////////                                    ad = ad.Replace("Ð", "G");
            //////////                                    ad = ad.Replace("ð", "g");
            //////////                                    ad = ad.Replace("Þ", "S");
            //////////                                    ad = ad.Replace("þ", "s");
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




            //////////                    sqlCon.Close();
            //////////                    sqlCon.Open();
            //////////                    SqlCommand mycmd12 = new SqlCommand("select * from sip_temp_alt_tbl inner join stk_krt_tbl on sip_temp_alt_stk_krt_id=stk_krt_id  where sip_temp_alt_ust_id=@1", sqlCon);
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
            //////////                        #region urun ozellik kayýt ediliyo
            //////////                        foreach (DataRow dr12 in drc12)
            //////////                        {

            //////////                            ad11 = dr12["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                            ad11 = dr12["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                            ad11 = ad11.Replace("ö", "o");
            //////////                            ad11 = ad11.Replace("Ö", "O");
            //////////                            ad11 = ad11.Replace("Ý", "I");
            //////////                            ad11 = ad11.Replace("ý", "i");
            //////////                            ad11 = ad11.Replace("Ð", "G");
            //////////                            ad11 = ad11.Replace("ð", "g");
            //////////                            ad11 = ad11.Replace("Þ", "S");
            //////////                            ad11 = ad11.Replace("þ", "s");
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
            //////////                            e.Graphics.DrawString(karmiktar + "X1", font, siyah, Convert.ToInt32(dizayn64), y + 5);
            //////////                            e.Graphics.DrawString(kartutar, font, siyah, Convert.ToInt32(dizayn66), y + 5);
            //////////                            #region ekstra ozellik ekleye bakýlýyor
            //////////                            sqlCon.Close();
            //////////                            sqlCon.Open();
            //////////                            SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id where ekstra_ekle_stk_krt_id=@1", sqlCon);
            //////////                            mycmd7.Parameters.Clear();
            //////////                            mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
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
            //////////                                    e.Graphics.DrawString(ozelad1, font, siyah, 20, y);
            //////////                                    y = y + 5;

            //////////                                }
            //////////                            }
            //////////                            y = y + Convert.ToInt32(dizayn68);

            //////////                            sqlCon.Close();
            //////////                            sqlCon.Open();
            //////////                            SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////                            mycmd2.Parameters.Clear();
            //////////                            mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

            //////////                            SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            //////////                            DataSet ds2 = new DataSet();
            //////////                            myadpt2.Fill(ds2);
            //////////                            DataRowCollection drc2 = ds2.Tables[0].Rows;
            //////////                            int sayi2 = drc2.Count;
            //////////                            if (sayi2 > 0)
            //////////                            {
            //////////                                #region urun ozellik kayýt ediliyo
            //////////                                foreach (DataRow dr2 in drc2)
            //////////                                {
            //////////                                    string ad = "";
            //////////                                    ad = dr2["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                                    ad = dr2["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                                    ad = ad.Replace("ö", "o");
            //////////                                    ad = ad.Replace("Ö", "O");
            //////////                                    ad = ad.Replace("Ý", "I");
            //////////                                    ad = ad.Replace("ý", "i");
            //////////                                    ad = ad.Replace("Ð", "G");
            //////////                                    ad = ad.Replace("ð", "g");
            //////////                                    ad = ad.Replace("Þ", "S");
            //////////                                    ad = ad.Replace("þ", "s");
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
            //////////                            #region ozellik ekleye bakýlýyor
            //////////                            sqlCon.Close();
            //////////                            sqlCon.Open();
            //////////                            SqlCommand mycmd13 = new SqlCommand("select * from tbl_ozellik_ekle inner join stk_krt_tbl on stk_krt_id=tbl_ozellik_ekle_urun_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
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

            //////////            font = new Font("Times New Roman", 11);
            //////////            e.Graphics.DrawString("--------------------------------------------------------------------------", font, siyah, Convert.ToInt32(dizayn43) - 6, y, drawFormat);
            //////////            y = y + Convert.ToInt32(dizayn68);
            //////////            if (dizayn98 == "0")
            //////////            {
            //////////                e.Graphics.DrawString(dizayn42, font, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
            //////////            }
            //////////            else
            //////////            {
            //////////                Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////                e.Graphics.DrawString(dizayn42 + " ", fontBold, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
            //////////            }
            //////////            if (ptoplam != "")
            //////////                ptoplam = Convert.ToString(Convert.ToDecimal(ptoplam).ToString("#,##0.00"));
            //////////            e.Graphics.DrawString(ptoplam, font, siyah, Convert.ToInt32(dizayn45), y, drawFormat);
            //////////            if (pindirim != "0")
            //////////            {
            //////////                y = y + Convert.ToInt32(dizayn68);
            //////////                if (dizayn99 == "0")
            //////////                {
            //////////                    e.Graphics.DrawString(dizayn47, font, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
            //////////                }
            //////////                else
            //////////                {
            //////////                    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////                    e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
            //////////                }

            //////////                if (pindirim != "")
            //////////                    pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
            //////////                e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn45), y, drawFormat);

            //////////            }
            //////////            if (podenmis != "0")
            //////////            {
            //////////                y = y + Convert.ToInt32(dizayn68);
            //////////                if (dizayn100 == "0")
            //////////                {
            //////////                    e.Graphics.DrawString(dizayn52, font, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
            //////////                }
            //////////                else
            //////////                {
            //////////                    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////                    e.Graphics.DrawString(dizayn52 + " ", fontBold, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
            //////////                }

            //////////                if (podenmis != "")
            //////////                    podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
            //////////                e.Graphics.DrawString(podenmis, font, siyah, Convert.ToInt32(dizayn55), y, drawFormat);
            //////////            }
            //////////            string ptutar = lblStIskonto.Text;//"5";
            //////////            double rakam = Convert.ToDouble(ptoplam);
            //////////            string rakam2 = Convert.ToString(ptutar);
            //////////            //int rakam3 = Convert.ToInt32(rakam);
            //////////            double rakam4 = Convert.ToDouble(rakam2);
            //////////            double piskonto = (rakam * rakam4) / 100;//rakam % rakam4;
            //////////            //int piskonto = 25 % 10;
            //////////            string podenecek;
            //////////            ////podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim)));
            //////////            podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim) + Convert.ToDecimal(piskonto)));
            //////////            y = y + Convert.ToInt32(dizayn68);
            //////////            if (dizayn101 == "0")
            //////////            {
            //////////                e.Graphics.DrawString(dizayn57, font, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
            //////////            }
            //////////            else
            //////////            {
            //////////                Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////                e.Graphics.DrawString(dizayn57 + " ", fontBold, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
            //////////            }
            //////////            if (podenecek != "")
            //////////                podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
            //////////            e.Graphics.DrawString(podenecek, font, siyah, Convert.ToInt32(dizayn60), y, drawFormat);
            //////////            e.Graphics.DrawString("Müþteri Ýndirim Tutarý" + piskonto, font, Brushes.Black, 2, y + 3, drawFormat);
            //////////            e.Graphics.DrawString(Dil.MetinCevir("ODENECEK_TUTAR($)"), font, siyah, Convert.ToInt32(dizayn58), y + 5, drawFormat);
            //////////            e.Graphics.DrawString(Dil.MetinCevir("ODENECEK_TUTAR(E)"), font, siyah, Convert.ToInt32(dizayn58), y + 10, drawFormat);
            //////////            e.Graphics.DrawString(degerDolar, font, siyah, Convert.ToInt32(dizayn60), y + 5, drawFormat);
            //////////            e.Graphics.DrawString(degerEuro, font, siyah, Convert.ToInt32(dizayn60), y + 10, drawFormat);
            //////////            y = y + 10;

            //////////            y = y + Convert.ToInt32(dizayn68);
            //////////            if (dizayn96 == "0")
            //////////            {
            //////////                e.Graphics.DrawString(dizayn39, font, siyah, Convert.ToInt32(dizayn40), y + 6, drawFormat);
            //////////            }
            //////////            else
            //////////            {
            //////////                Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////                e.Graphics.DrawString(dizayn39 + " ", fontBold, siyah, Convert.ToInt32(dizayn40), y + 6, drawFormat);
            //////////            }
            //////////            y = y + Convert.ToInt32(dizayn68);
            //////////            if (dizayn97 == "0")
            //////////            {
            //////////                e.Graphics.DrawString(dizayn36, font, siyah, Convert.ToInt32(dizayn37), y + 6, drawFormat);
            //////////            }
            //////////            else
            //////////            {
            //////////                Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////                e.Graphics.DrawString(dizayn36 + " ", fontBold, siyah, Convert.ToInt32(dizayn37), y + 6, drawFormat);
            //////////            }
            //////////            SqlCommand mycmd21 = new SqlCommand("SELECT sip_detay_el_adisyon_no from sip_detay_tbl where sip_detay_adisyon_no=@1", sqlCon);
            //////////            mycmd21.Parameters.Clear();
            //////////            mycmd21.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////            SqlDataAdapter myadpt21 = new SqlDataAdapter(mycmd21);
            //////////            DataSet ds21 = new DataSet();
            //////////            myadpt21.Fill(ds21);
            //////////            SqlDataReader ssdr = mycmd21.ExecuteReader();
            //////////            if (ssdr.Read())
            //////////            {
            //////////                string eladisyon = ssdr["sip_detay_el_adisyon_no"].ToString();
            //////////                e.Graphics.DrawString("El Adisyon no: " + eladisyon, font, siyah, 2, y + 5);
            //////////            }
            //////////            e.Graphics.DrawString(Dil.MetinCevir("SIRA_NUMARASI:_") + frmHizliSatis.sayac_no, font, siyah, Convert.ToInt32(dizayn43), y + 9, drawFormat);
            //////////        #endregion

            //////////            sqlCon.Close();
            //////////            sqlCon.Open();
            //////////            SqlCommand mycmd27 = new SqlCommand("update sip_detay_tbl set sip_detay_alt_adisyon='1' " +
            //////////            "where sip_detay_adisyon_no=@1", sqlCon);
            //////////            mycmd27.Parameters.Clear();
            //////////            mycmd27.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////            SqlDataAdapter myadpt27 = new SqlDataAdapter(mycmd27);
            //////////            this.DialogResult = DialogResult.OK;
            //////////            //   this.Close();

            //////////        }
            //////////    }
            //////////}
            #endregion
            #region new code
            DovizBul();
            {
                sqlCon.Close();
                sqlCon.Open();
                #region tasarýmý çek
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
                   ",[tbl_adisyon_dizayn_90],[tbl_adisyon_dizayn_91],[tbl_adisyon_dizayn_92],[tbl_adisyon_dizayn_93]," +
                   "[tbl_adisyon_dizayn_94],[tbl_adisyon_dizayn_95],[tbl_adisyon_dizayn_96],[tbl_adisyon_dizayn_97]," +
                   "[tbl_adisyon_dizayn_98],[tbl_adisyon_dizayn_99],[tbl_adisyon_dizayn_100],[tbl_adisyon_dizayn_101]," +
                   "[tbl_adisyon_dizayn_102],[tbl_adisyon_dizayn_103],[tbl_adisyon_dizayn_104]," +
                   "[tbl_adisyon_dizayn_105],[tbl_adisyon_dizayn_106],[tbl_adisyon_dizayn_107],[tbl_adisyon_dizayn_108]," +
                   "[tbl_adisyon_dizayn_109],[tbl_adisyon_dizayn_110],[tbl_adisyon_dizayn_111],[tbl_adisyon_dizayn_112]," +
                   "[tbl_adisyon_dizayn_85],[tbl_adisyon_dizayn_86],[tbl_adisyon_dizayn_87] " +
                   "FROM [tbl_adisyon_dizayn] where tbl_adisyon_varsayilan='1' and " +
                   "tbl_adisyon_dizayn_tip_id='2' and tbl_adisyon_dizayn_durum='1'";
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
                    string dizayn104 = mysqlrdrprint["tbl_adisyon_dizayn_104"].ToString();
                    string dizayn105 = mysqlrdrprint["tbl_adisyon_dizayn_105"].ToString();
                    string dizayn106 = mysqlrdrprint["tbl_adisyon_dizayn_106"].ToString();
                    string dizayn107 = mysqlrdrprint["tbl_adisyon_dizayn_107"].ToString();
                    string dizayn108 = mysqlrdrprint["tbl_adisyon_dizayn_108"].ToString();
                    string dizayn109 = mysqlrdrprint["tbl_adisyon_dizayn_109"].ToString();
                    string dizayn110 = mysqlrdrprint["tbl_adisyon_dizayn_110"].ToString();
                    string dizayn111 = mysqlrdrprint["tbl_adisyon_dizayn_111"].ToString();
                    string dizayn112 = mysqlrdrprint["tbl_adisyon_dizayn_112"].ToString();
                    #endregion
                    StringFormat drawFormat = new StringFormat();
                    drawFormat.FormatFlags = StringFormatFlags.DisplayFormatControl;
                    #region adisyon bastýrýrlýyor
                    if (mysqlrdrprint["tbl_adisyon_dizayn_102"].ToString() == "")
                    {
                        dizayn102 = "1";
                    }
                    if (mysqlrdrprint["tbl_adisyon_dizayn_103"].ToString() == "")
                    {
                        dizayn103 = "1";
                    }
                    if (mysqlrdrprint["tbl_adisyon_dizayn_104"].ToString() == "")
                    {
                        dizayn104 = "1";
                    }
                    Font font = new Font("arial", Convert.ToInt32(dizayn102));//Times New Roman-Arial
                    Brush siyah;
                    siyah = Brushes.Black;
                    sqlCon.Close();
                    sqlCon.Open();
                    SqlCommand mycmd3 = new SqlCommand("SELECT sum(odeme_tutar)as tutar FROM odeme_tbl where odeme_adisyon_no=@1 group by odeme_adisyon_no", sqlCon);
                    mycmd3.Parameters.Clear();
                    mycmd3.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;

                    SqlDataReader mydr3 = mycmd3.ExecuteReader();
                    if (mydr3.Read())
                    {

                        podenmis = mydr3["tutar"].ToString();

                    }
                    else
                    {
                        podenmis = "0";
                    }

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


                            ptoplam = Convert.ToDecimal(dr33["toptoplam"]).ToString("#,##0.00");
                            //pindirim = dr33["sip_detay_indirim_tutar"].ToString();
                            label1.Text = ptoplam;
                            //label1.Text = pindirim;
                        }
                    }
                    SqlCommand mycmd1 = new SqlCommand("select kullanici_ad,sip_detay_tutar,masa_ad,sip_detay_alt_adisyon," +
                "sip_detay_adisyon_no,sip_detay_indirim_tutar,sip_detay_kuver_adet,sip_detay_acilis_tarih " +
                "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
                "inner join masa_tbl on masa_id=sip_detay_masa_id inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no " +
                "where sip_detay_adisyon_no=@1", sqlCon);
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
                            adkul = adkul.Replace("Ý", "I");
                            adkul = adkul.Replace("ý", "i");
                            adkul = adkul.Replace("Ð", "G");
                            adkul = adkul.Replace("ð", "g");
                            adkul = adkul.Replace("Þ", "S");
                            adkul = adkul.Replace("þ", "s");
                            adkul = adkul.Replace("Ç", "C");
                            adkul = adkul.Replace("ç", "c");

                            pkuver = dr1["sip_detay_kuver_adet"].ToString();
                            pgarson = adkul;
                            pmasa = dr1["masa_ad"].ToString();
                            // ptoplam = dr1["sip_detay_tutar"].ToString();
                            pindirim = Convert.ToDecimal(dr1["sip_detay_indirim_tutar"]).ToString("#,##0.00");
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
                    /////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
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
                        e.Graphics.DrawString(dizayn31 + " ", fontBold, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
                    }
                    e.Graphics.DrawString("-----------------------------------------------------------------", font, siyah, 1, Convert.ToInt32(dizayn23) + 2, drawFormat);

                    Font font2 = new Font("arial", Convert.ToInt32(dizayn103));
                    #region karýsýk olmadan bas
                    sqlCon.Close();
                    sqlCon.Open();
                    //SqlCommand mycmd = new SqlCommand("select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
                    //    "sum(sip_temp_miktar)as toplam,sum(sip_temp_tutar)as tutartoplam from sip_temp_tbl " +
                    //    "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 " +
                    //    "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
                    //    "sip_temp_alt_id,sip_temp_miktar order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar", sqlCon);
                    SqlCommand mycmd = new SqlCommand("select sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sum(sip_temp_miktar) as sip_temp_miktar, count(sip_temp_stk_krt_id)as toplam,sum(sip_temp_tutar) as tutartoplam,sum(sip_temp_porsiyon_miktar) as adet,MAX(sip_temp_id) as sip_temp_id,sip_temp_porsiyon from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' group by sip_temp_stk_krt_id,sip_temp_alt_id,stk_krt_ad,sip_temp_miktar,sip_temp_porsiyon,sip_temp_porsiyon_miktar", sqlCon);
                    //select sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
                    //"count(sip_temp_stk_krt_id)as toplam,sum(sip_temp_tutar)as tutartoplam, "+
                    //"max (sip_temp_id) sip_temp_id" +
                    //" from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id "+
                    //"where sip_temp_adisyon_no=@1 and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' "+
                    //"group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar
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

                            #region tüm ürünler bastýrýlýyo
                            string ad = dr["stk_krt_ad"].ToString().Replace("ü", "u");
                            ad = dr["stk_krt_ad"].ToString().Replace("Ü", "U");
                            ad = ad.Replace("ö", "o");
                            ad = ad.Replace("Ö", "O");
                            ad = ad.Replace("Ý", "I");
                            ad = ad.Replace("ý", "i");
                            ad = ad.Replace("Ð", "G");
                            ad = ad.Replace("ð", "g");
                            ad = ad.Replace("Þ", "S");
                            ad = ad.Replace("þ", "s");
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
                                    ad = ad.Substring(0, 15);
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
                                //////if (tip == ".")
                                //////{
                                //////    e.Graphics.DrawString(dr["toplam"].ToString(), font2, siyah, Convert.ToInt32(dizayn64), y, drawFormat);
                                //////}
                                //////else
                                //////{
                                string adet = dr["adet"].ToString();
                                adet = Convert.ToString(Convert.ToDecimal(adet).ToString("#,##0.##"));
                                string toplam = dr["tutartoplam"].ToString();
                                toplam = Convert.ToString(Convert.ToDecimal(toplam).ToString("#,##0.00#"));
                                string mikt = dr["sip_temp_miktar"].ToString();
                                string miktar = Convert.ToString(Convert.ToDecimal(mikt).ToString("#,##0.00#"));
                                //string miktar = dr["toplam"].ToString();

                                //if (miktar == "0.5")
                                //{
                                //    yazili = "-Yarým";
                                //}
                                //if (miktar == "1")
                                //{
                                //    yazili = "-Bir";
                                //}
                                //if (miktar == "1.5")
                                //{
                                //    yazili = "-Bir Buçuk";
                                //}
                                //if (miktar == "2")
                                //{
                                //    yazili = "-Duble";
                                //}
                                miktar = Convert.ToString(Convert.ToDecimal(miktar).ToString("#,##0.##"));
                                e.Graphics.DrawString(miktar + "      " + adet + pors, font2, siyah, Convert.ToInt32(dizayn64), y);
                                e.Graphics.DrawString(toplam, font2, siyah, Convert.ToInt32(dizayn66), y);
                                ////////}
                                #region ekstra ozellik ekleye bakýlýyor
                                sqlCon.Close();
                                sqlCon.Open();
                                //SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                //    "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", sqlCon);
                                SqlCommand mycmd7 = new SqlCommand("select ekstra_ad from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                    "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2", sqlCon);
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
                                sqlCon.Close();
                                sqlCon.Open();
                                //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                SqlCommand mycmd22 = new SqlCommand("select ekstra_mlzm_ekle_mlzm_id," +
                                  "stk_krt_ad as malzemeAd,sum(ekstra_mlzm_ekle_miktar) as ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
                                  "sum(ekstra_mlzm_ekle_ek_fiyat) as ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
                                  "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_adsyon_no='" + frmAnaForm.adisyonNo + "'" +
                                  " and ekstra_mlzm_ekle_stk_krt_id=@1 group by ekstra_mlzm_ekle_mlzm_id,stk_krt_ad,ekstra_mlzm_ekle_birim_ad", sqlCon);
                                mycmd22.Parameters.Clear();
                                mycmd22.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                                mycmd22.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                mycmd22.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                SqlDataAdapter myadpt22 = new SqlDataAdapter(mycmd22);
                                DataSet ds22 = new DataSet();
                                myadpt22.Fill(ds22);
                                DataRowCollection drc22 = ds22.Tables[0].Rows;
                                int sayi22 = drc22.Count;
                                if (sayi22 > 0)
                                {
                                    #region urun ozellik kayýt ediliyo
                                    foreach (DataRow dr22 in drc22)
                                    {

                                        ad = dr22["malzemeAd"].ToString().Replace("ü", "u");
                                        ad = dr22["malzemeAd"].ToString().Replace("Ü", "U");
                                        ad = ad.Replace("ö", "o");
                                        ad = ad.Replace("Ö", "O");
                                        ad = ad.Replace("Ý", "I");
                                        ad = ad.Replace("ý", "i");
                                        ad = ad.Replace("Ð", "G");
                                        ad = ad.Replace("ð", "g");
                                        ad = ad.Replace("Þ", "S");
                                        ad = ad.Replace("þ", "s");
                                        ad = ad.Replace("Ç", "C");
                                        ad = ad.Replace("ç", "c");
                                        string miktar2 = Convert.ToString(Convert.ToDecimal(dr22["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
                                        string tutar = Convert.ToString(Convert.ToDecimal(dr22["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
                                        if (ad.Length > 25)
                                            ad = ad.Substring(0, 25);
                                        else
                                            ad = ad;
                                        e.Graphics.DrawString(ad + " " + miktar2 + "X" + tutar, font2, siyah, Convert.ToInt32(dizayn62) + 5, y);
                                        y = y + Convert.ToInt32(dizayn68);


                                    }
                                    #endregion
                                }
                                sqlCon.Close();
                                sqlCon.Open();
                                SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                mycmd2.Parameters.Clear();
                                mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();

                                SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
                                DataSet ds2 = new DataSet();
                                myadpt2.Fill(ds2);
                                DataRowCollection drc2 = ds2.Tables[0].Rows;
                                int sayi2 = drc2.Count;
                                if (sayi2 > 0)
                                {
                                    #region urun ozellik kayýt ediliyo
                                    foreach (DataRow dr2 in drc2)
                                    {

                                        ad = dr2["stk_krt_ad"].ToString().Replace("ü", "u");
                                        ad = dr2["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        ad = ad.Replace("ö", "o");
                                        ad = ad.Replace("Ö", "O");
                                        ad = ad.Replace("Ý", "I");
                                        ad = ad.Replace("ý", "i");
                                        ad = ad.Replace("Ð", "G");
                                        ad = ad.Replace("ð", "g");
                                        ad = ad.Replace("Þ", "S");
                                        ad = ad.Replace("þ", "s");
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
                                #region ekstra ozellik ekleye bakýlýyor
                                //sqlCon.Close();
                                //sqlCon.Open();
                                //SqlCommand mycmd71 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                //    "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2", sqlCon);
                                //mycmd71.Parameters.Clear();
                                //mycmd71.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                                //mycmd71.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                //SqlDataAdapter myadpt71 = new SqlDataAdapter(mycmd7);
                                //DataSet ds71 = new DataSet();
                                //myadpt71.Fill(ds71);
                                //DataRowCollection drc71 = ds71.Tables[0].Rows;
                                //int sayi71 = drc71.Count;
                                //if (sayi71 > 0)
                                //{

                                //    foreach (DataRow dr71 in drc71)
                                //    {
                                //        string ozelad1;
                                //        if (dr71["ekstra_ad"].ToString().Length > 20)
                                //            ozelad1 = dr71["ekstra_ad"].ToString().Substring(0, 20);
                                //        else
                                //            ozelad1 = dr71["ekstra_ad"].ToString();
                                //        e.Graphics.DrawString(ozelad1, font2, siyah, 20, y + 5);
                                //        y = y + 5;

                                //    }
                                //}
                                #endregion
                                y = y + Convert.ToInt32(dizayn68);

                            #endregion

                            }
                        }
                    #endregion
                        #region karýsýk bas
                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
                        " where sip_temp_adisyon_no=@1  and sip_temp_stk_krt_id='1' group by sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar", sqlCon);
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
                                #region tüm ürünler bastýrýlýyo
                                string ad11;
                                ad11 = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
                                ad11 = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
                                ad11 = ad11.Replace("ö", "o");
                                ad11 = ad11.Replace("Ö", "O");
                                ad11 = ad11.Replace("Ý", "I");
                                ad11 = ad11.Replace("ý", "i");
                                ad11 = ad11.Replace("Ð", "G");
                                ad11 = ad11.Replace("ð", "g");
                                ad11 = ad11.Replace("Þ", "S");
                                ad11 = ad11.Replace("þ", "s");
                                ad11 = ad11.Replace("Ç", "C");
                                ad11 = ad11.Replace("ç", "c");
                                if (ad11.Length > 15)
                                    ad11 = ad11.Substring(0, 15);
                                else
                                    ad11 = ad11;

                                e.Graphics.DrawString(ad11, font2, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
                                // buradan iti baren adisyonda krýþýðýn alt kýsmý basýlýyor
                                sqlCon.Close();
                                sqlCon.Open();
                                sqlCom.CommandText = "select * from stk_krt_tbl inner join sip_temp_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_alt_id=@1";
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
                                        adkar = adkar.Replace("Ý", "I");
                                        adkar = adkar.Replace("ý", "i");
                                        adkar = adkar.Replace("Ð", "G");
                                        adkar = adkar.Replace("ð", "g");
                                        adkar = adkar.Replace("Þ", "S");
                                        adkar = adkar.Replace("þ", "s");
                                        adkar = adkar.Replace("Ç", "C");
                                        adkar = adkar.Replace("ç", "c");
                                        if (adkar.Length > 25)
                                            adkar = adkar.Substring(0, 25);
                                        else
                                            adkar = adkar;

                                        e.Graphics.DrawString(adkar, font2, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
                                        e.Graphics.DrawString(string.Format(" {0}    {1,5:#,###.00;-#,###.00}", "", Convert.ToDecimal(drkar["sip_temp_tutar"].ToString()).ToString("#,##0.00")), font2, siyah, Convert.ToInt32(dizayn66), y, drawFormat);
                                        y = y + Convert.ToInt32(dizayn68);
                                        #region ekstra ozellik ekleye bakýlýyor
                                        //////////////sqlCon.Close();
                                        //////////////sqlCon.Open();
                                        //////////////SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                        //////////////    "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", sqlCon);
                                        //////////////mycmd7.Parameters.Clear();
                                        //////////////mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        //////////////mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                        //////////////mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                                        //////////////SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
                                        //////////////DataSet ds7 = new DataSet();
                                        //////////////myadpt7.Fill(ds7);
                                        //////////////DataRowCollection drc7 = ds7.Tables[0].Rows;
                                        //////////////int sayi7 = drc7.Count;
                                        //////////////if (sayi7 > 0)
                                        //////////////{

                                        //////////////    foreach (DataRow dr7 in drc7)
                                        //////////////    {
                                        //////////////        string ozelad1;
                                        //////////////        if (dr7["ekstra_ad"].ToString().Length > 20)
                                        //////////////            ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
                                        //////////////        else
                                        //////////////            ozelad1 = dr7["ekstra_ad"].ToString();
                                        //////////////        e.Graphics.DrawString(ozelad1, font2, siyah, 20, y + 5);
                                        //////////////        y = y + 5;

                                        //////////////    }
                                        //////////////}
                                        //////////////y = y + Convert.ToInt32(dizayn68);

                                        //////////////sqlCon.Close();
                                        //////////////sqlCon.Open();
                                        //////////////SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        //////////////mycmd2.Parameters.Clear();
                                        //////////////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

                                        //////////////SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
                                        //////////////DataSet ds2 = new DataSet();
                                        //////////////myadpt2.Fill(ds2);
                                        //////////////DataRowCollection drc2 = ds2.Tables[0].Rows;
                                        //////////////int sayi2 = drc2.Count;
                                        //////////////if (sayi2 > 0)
                                        //////////////{
                                        //////////////    #region urun ozellik kayýt ediliyo
                                        //////////////    foreach (DataRow dr2 in drc2)
                                        //////////////    {
                                        //////////////        string ad = "";
                                        //////////////        ad = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
                                        //////////////        ad = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        //////////////        ad = ad.Replace("ö", "o");
                                        //////////////        ad = ad.Replace("Ö", "O");
                                        //////////////        ad = ad.Replace("Ý", "I");
                                        //////////////        ad = ad.Replace("ý", "i");
                                        //////////////        ad = ad.Replace("Ð", "G");
                                        //////////////        ad = ad.Replace("ð", "g");
                                        //////////////        ad = ad.Replace("Þ", "S");
                                        //////////////        ad = ad.Replace("þ", "s");
                                        //////////////        ad = ad.Replace("Ç", "C");
                                        //////////////        ad = ad.Replace("ç", "c");
                                        //////////////        if (ad.Length > 25)
                                        //////////////            ad = ad.Substring(0, 25);
                                        //////////////        else
                                        //////////////            ad = ad;
                                        //////////////        e.Graphics.DrawString(ad, font2, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
                                        //////////////        y = y + Convert.ToInt32(dizayn68);


                                        //////////////    }
                                        //////////////    #endregion
                                        //////////////}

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
                                    #region urun ozellik kayýt ediliyo
                                    foreach (DataRow dr12 in drc12)
                                    {

                                        ad11 = dr12["stk_krt_ad"].ToString().Replace("ü", "u");
                                        ad11 = dr12["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        ad11 = ad11.Replace("ö", "o");
                                        ad11 = ad11.Replace("Ö", "O");
                                        ad11 = ad11.Replace("Ý", "I");
                                        ad11 = ad11.Replace("ý", "i");
                                        ad11 = ad11.Replace("Ð", "G");
                                        ad11 = ad11.Replace("ð", "g");
                                        ad11 = ad11.Replace("Þ", "S");
                                        ad11 = ad11.Replace("þ", "s");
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
                                        //if (karmiktar == "0.5")
                                        //{
                                        //    karyazili = "- Yarým";
                                        //}
                                        //if (karmiktar == "1")
                                        //{
                                        //    karyazili = "- Bir";
                                        //}
                                        //if (karmiktar == "1.5")
                                        //{
                                        //    karyazili = "- Bir Buçuk";
                                        //}
                                        //if (karmiktar == "2")
                                        //{
                                        //    karyazili = "- Duble";
                                        //}
                                        //else
                                        //{
                                        //    karyazili = "";
                                        //}
                                        e.Graphics.DrawString(karmiktar + "X1", font2, siyah, Convert.ToInt32(dizayn64) - 10, y + 5);
                                        e.Graphics.DrawString(kartutar, font2, siyah, Convert.ToInt32(dizayn66), y + 5);

                                        y = y + Convert.ToInt32(dizayn68);

                                    }
                                    #endregion
                                }

                                #endregion

                            }
                        }
                        #endregion
                        e.Graphics.PageUnit = GraphicsUnit.Millimeter;

                        font = new Font("Times New Roman", Convert.ToInt32(dizayn104));
                        e.Graphics.DrawString("--------------------------------------------------------------------------", font, siyah, Convert.ToInt32(dizayn43) - 6, y + 2, drawFormat);
                        int q = Convert.ToInt32(dizayn106);
                        //y = y + q;
                        y = y;
                        if (dizayn98 == "0")
                        {
                            e.Graphics.DrawString(dizayn42, font, siyah, Convert.ToInt32(dizayn43), y + Convert.ToInt32(dizayn44), drawFormat);
                            if (ptoplam != "")
                                ptoplam = Convert.ToString(Convert.ToDecimal(ptoplam).ToString("#,##0.00"));
                            e.Graphics.DrawString(ptoplam, font, siyah, Convert.ToInt32(dizayn45), y + Convert.ToInt32(dizayn46), drawFormat);
                        }
                        else
                        {
                            Font fontBold = new Font("arial", Convert.ToInt32(dizayn104), FontStyle.Bold);
                            e.Graphics.DrawString(dizayn42 + " ", fontBold, siyah, Convert.ToInt32(dizayn43), y + Convert.ToInt32(dizayn44), drawFormat);
                            e.Graphics.DrawString(ptoplam, fontBold, siyah, Convert.ToInt32(dizayn45), y + Convert.ToInt32(dizayn46), drawFormat);
                        }
                        if (ptoplam!=indirimardýtutar)
                        {
                            if (pindirim != "0")
                            {
                                decimal pfark =Convert.ToDecimal(ptoplam) - Convert.ToDecimal(indirimardýtutar);
                                string muskartind = "0";//Convert.ToString(Convert.ToDecimal(pfark).ToString("#,##0.00"));
                                mustkartin = muskartind;
                                y = y; //+ Convert.ToInt32(dizayn68);
                                if (dizayn99 == "0")
                                {
                                    e.Graphics.DrawString(dizayn47, font, siyah, Convert.ToInt32(dizayn48), y + Convert.ToInt32(dizayn49), drawFormat);
                                    if (pindirim != "")
                                        pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
                                    e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                                }
                                else
                                {
                                    Font fontBold = new Font("arial", Convert.ToInt32(dizayn104), FontStyle.Bold);
                                    e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y + Convert.ToInt32(dizayn49), drawFormat);
                                    e.Graphics.DrawString(pindirim, fontBold, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                                }
                            }
                            else
	                        {
                                decimal pfark =Convert.ToDecimal(ptoplam) - Convert.ToDecimal(indirimardýtutar);
                                string muskartind = "0";//Convert.ToString(Convert.ToDecimal(pfark).ToString("#,##0.00"));
                                mustkartin = muskartind;
                                y = y; //+ Convert.ToInt32(dizayn68);
                                if (dizayn99 == "0")
                                {
                                    e.Graphics.DrawString(dizayn47, font, siyah, Convert.ToInt32(dizayn48), y + Convert.ToInt32(dizayn49), drawFormat);
                                    if (pindirim != "")
                                        pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
                                    e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                                }
                                else
                                {
                                    Font fontBold = new Font("arial", Convert.ToInt32(dizayn104), FontStyle.Bold);
                                    e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y + Convert.ToInt32(dizayn49), drawFormat);
                                    //e.Graphics.DrawString(pindirim, fontBold, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                                     e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                                }
	                        }
                        }
                        ////////////if (pindirim != "0")
                        ////////////{
                        ////////////    y = y; //+ Convert.ToInt32(dizayn68);
                        ////////////    if (dizayn99 == "0")
                        ////////////    {
                        ////////////        e.Graphics.DrawString(dizayn47, font, siyah, Convert.ToInt32(dizayn48), y + Convert.ToInt32(dizayn49), drawFormat);
                        ////////////        if (pindirim != "")
                        ////////////            pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
                        ////////////        e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                        ////////////    }
                        ////////////    else
                        ////////////    {
                        ////////////        Font fontBold = new Font("arial", Convert.ToInt32(dizayn104), FontStyle.Bold);
                        ////////////        e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y + Convert.ToInt32(dizayn49), drawFormat);
                        ////////////        e.Graphics.DrawString(pindirim, fontBold, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                        ////////////    }
                        ////////////}
                        if (podenmis != "0")
                        {
                            y = y + Convert.ToInt32(dizayn68);
                            if (dizayn100 == "0")
                            {
                                e.Graphics.DrawString(dizayn52, font, siyah, Convert.ToInt32(dizayn53), y + Convert.ToInt32(dizayn54) - 2, drawFormat);
                                if (podenmis != "")
                                {
                                    podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
                                    e.Graphics.DrawString(podenmis, font, siyah, Convert.ToInt32(dizayn55), y + Convert.ToInt32(dizayn56) - 2, drawFormat);
                                }
                            }
                            else
                            {
                                podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
                                Font fontBold = new Font("arial", Convert.ToInt32(dizayn104), FontStyle.Bold);
                                e.Graphics.DrawString(dizayn52 + " ", fontBold, siyah, Convert.ToInt32(dizayn53), y + Convert.ToInt32(dizayn54) - 2, drawFormat);
                                e.Graphics.DrawString(podenmis, fontBold, siyah, Convert.ToInt32(dizayn55), y + Convert.ToInt32(dizayn56) - 2, drawFormat);
                            }
                        }
                        string podenecek;
                        podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim)));
                        y = y;//+ Convert.ToInt32(dizayn68);
                        if (dizayn101 == "0")
                        {
                            e.Graphics.DrawString(dizayn57, font, siyah, Convert.ToInt32(dizayn58), y + Convert.ToInt32(dizayn59), drawFormat);
                            if (podenecek != "")
                                podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
                            e.Graphics.DrawString(podenecek, font, siyah, Convert.ToInt32(dizayn60), y + Convert.ToInt32(dizayn61), drawFormat);
                        }
                        else
                        {
                            podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
                            Font fontBold = new Font("arial", Convert.ToInt32(dizayn104), FontStyle.Bold);
                            e.Graphics.DrawString(dizayn57 + " ", fontBold, siyah, Convert.ToInt32(dizayn58), y + Convert.ToInt32(dizayn59), drawFormat);
                            e.Graphics.DrawString(podenecek, fontBold, siyah, Convert.ToInt32(dizayn60), y + Convert.ToInt32(dizayn61), drawFormat);
                        }
                        //if (podenecek != "")
                        //    podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
                        //e.Graphics.DrawString(podenecek, font, siyah, Convert.ToInt32(dizayn60), y, drawFormat);
                        e.Graphics.DrawString(Dil.MetinCevir("ODENECEK_TUTAR($)"), font, siyah, Convert.ToInt32(dizayn105), y + Convert.ToInt32(dizayn106), drawFormat);
                        e.Graphics.DrawString(Dil.MetinCevir("ODENECEK_TUTAR(E)"), font, siyah, Convert.ToInt32(dizayn109), y + Convert.ToInt32(dizayn110), drawFormat);
                        lblDolar.Text = Convert.ToString(Convert.ToDouble(podenecek) / Convert.ToDouble(dolardeger));
                        if (lblDolar.Text == "Infinity" || lblDolar.Text == "NaN")
                        {
                            lblDolar.Text = "0";
                        }
                        if (lblDolar.Text != "0")
                        {
                            e.Graphics.DrawString(Convert.ToDecimal(lblDolar.Text).ToString("#,##0.00"), font, siyah, Convert.ToInt32(dizayn107), y + Convert.ToInt32(dizayn108), drawFormat);//Convert.ToInt32(dizayn60)
                        }
                        lblEuro.Text = Convert.ToString(Convert.ToDouble(podenecek) / Convert.ToDouble(eurodeger));
                        if (lblEuro.Text == "Infinity" || lblEuro.Text == "NaN")
                        {
                            lblEuro.Text = "0";
                        }
                        if (lblEuro.Text != "0")
                        {
                            e.Graphics.DrawString(Convert.ToDecimal(lblEuro.Text).ToString("#,##0.00"), font, siyah, Convert.ToInt32(dizayn111), y + Convert.ToInt32(dizayn112), drawFormat); //Convert.ToInt32(dizayn60)
                        }


                        y = y + 10;

                        y = y + Convert.ToInt32(dizayn68);
                        if (dizayn96 == "0")
                        {
                            e.Graphics.DrawString(dizayn39, font, siyah, Convert.ToInt32(dizayn40), y + Convert.ToInt32(dizayn41), drawFormat);
                        }
                        else
                        {
                            Font fontBold = new Font("arial", Convert.ToInt32(dizayn104), FontStyle.Bold);
                            e.Graphics.DrawString(dizayn39 + " ", fontBold, siyah, Convert.ToInt32(dizayn40), y + Convert.ToInt32(dizayn41), drawFormat);
                        }
                        y = y + Convert.ToInt32(dizayn68);
                        if (dizayn97 == "0")
                        {
                            e.Graphics.DrawString(dizayn36, font, siyah, Convert.ToInt32(dizayn37), y + Convert.ToInt32(dizayn38), drawFormat);
                        }
                        else
                        {
                            Font fontBold = new Font("arial", Convert.ToInt32(dizayn104), FontStyle.Bold);
                            e.Graphics.DrawString(dizayn36 + " ", fontBold, siyah, Convert.ToInt32(dizayn37), y + Convert.ToInt32(dizayn38), drawFormat);
                        }
                    #endregion

                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmd27 = new SqlCommand("update sip_detay_tbl set sip_detay_alt_adisyon='1' " +
                        "where sip_detay_adisyon_no=@1", sqlCon);
                        mycmd27.Parameters.Clear();
                        mycmd27.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataAdapter myadpt27 = new SqlDataAdapter(mycmd27);
                        this.Close();

                    }
                }
            }
            #endregion
        }

        private void DovizBul()
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select kur_deger from kur_tbl where kur_fyt_brm_id='3' and kur_tarih='" + DateTime.Now.ToString("yyyy-MM-dd 00:00:00") + "'";
            SqlDataReader dr = sqlCom.ExecuteReader();
            if (dr.Read())
            {
                dolardeger = Convert.ToDouble(dr["kur_deger"].ToString());
            }
            //else
            //{
            //    dolardeger = 1;
            //}
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select kur_deger from kur_tbl where kur_fyt_brm_id='4' and kur_tarih='" + DateTime.Now.ToString("yyyy-MM-dd 00:00:00") + "'";
            SqlDataReader dr2 = sqlCom.ExecuteReader();
            if (dr2.Read())
            {
                eurodeger = Convert.ToDouble(dr2["kur_deger"].ToString());
            }
            //else
            //{
            //    eurodeger = 1;
            //}
        }

        private void printDocument2_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            #region old code
            //////////{
            //////////    sqlCon.Close();
            //////////    sqlCon.Open();
            //////////    #region tasarýmý çek
            //////////    sqlCom.CommandText = "select [tbl_adisyon_dizayn_id],[tbl_adisyon_dizayn_tip_id]," +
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
            //////////       ",[tbl_adisyon_dizayn_90],[tbl_adisyon_dizayn_91],[tbl_adisyon_dizayn_92],[tbl_adisyon_dizayn_93]," +
            //////////       "[tbl_adisyon_dizayn_94],[tbl_adisyon_dizayn_95],[tbl_adisyon_dizayn_96],[tbl_adisyon_dizayn_97]," +
            //////////       "[tbl_adisyon_dizayn_98],[tbl_adisyon_dizayn_99],[tbl_adisyon_dizayn_100],[tbl_adisyon_dizayn_101]" +
            //////////       ",[tbl_adisyon_dizayn_85],[tbl_adisyon_dizayn_86],[tbl_adisyon_dizayn_87] " +
            //////////       "FROM [tbl_adisyon_dizayn] where tbl_adisyon_varsayilan='1' and " +
            //////////       "tbl_adisyon_dizayn_tip_id='1' and tbl_adisyon_dizayn_durum='1'";
            //////////    #endregion
            //////////    SqlDataReader mysqlrdrprint = sqlCom.ExecuteReader();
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
            //////////        #region adisyon bastýrýrlýyor
            //////////        Font font = new Font("arial", 9);//Times New Roman-Arial
            //////////        Brush siyah;
            //////////        siyah = Brushes.Black;
            //////////        sqlCon.Close();
            //////////        sqlCon.Open();
            //////////        SqlCommand mycmd3 = new SqlCommand("SELECT sum(odeme_tutar)as tutar FROM odeme_tbl where odeme_adisyon_no=@1 group by odeme_adisyon_no", sqlCon);
            //////////        mycmd3.Parameters.Clear();
            //////////        mycmd3.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;

            //////////        SqlDataReader mydr3 = mycmd3.ExecuteReader();
            //////////        if (mydr3.Read())
            //////////        {

            //////////            podenmis = mydr3["tutar"].ToString();

            //////////        }
            //////////        else
            //////////        {
            //////////            podenmis = "0";
            //////////        }

            //////////        sqlCon.Close();
            //////////        sqlCon.Open();
            //////////        SqlCommand mycmd33 = new SqlCommand("select sum(sip_temp_tutar) as toptoplam from sip_temp_tbl " +
            //////////    "where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'" +
            //////////    "group by sip_temp_adisyon_no", sqlCon);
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

            //////////                //string toplu = dr33["toptoplam"].ToString();
            //////////                ptoplam = dr33["toptoplam"].ToString();
            //////////                //pindirim = dr33["sip_detay_indirim_tutar"].ToString();
            //////////                label1.Text = ptoplam;
            //////////                //label1.Text = pindirim;
            //////////            }
            //////////        }
            //////////        SqlCommand mycmd1 = new SqlCommand("select kullanici_ad,sip_detay_tutar,masa_ad,sip_detay_alt_adisyon," +
            //////////    "sip_detay_adisyon_no,sip_detay_indirim_tutar,sip_detay_kuver_adet,sip_detay_acilis_tarih " +
            //////////    "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
            //////////    "inner join masa_tbl on masa_id=sip_detay_masa_id inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no " +
            //////////    "where sip_detay_adisyon_no=@1", sqlCon);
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
            //////////                adkul = adkul.Replace("Ý", "I");
            //////////                adkul = adkul.Replace("ý", "i");
            //////////                adkul = adkul.Replace("Ð", "G");
            //////////                adkul = adkul.Replace("ð", "g");
            //////////                adkul = adkul.Replace("Þ", "S");
            //////////                adkul = adkul.Replace("þ", "s");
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
            //////////        e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), font, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn23) - 5);
            //////////        if (dizayn91 == "0")
            //////////        {
            //////////            e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
            //////////        }
            //////////        else
            //////////        {
            //////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            e.Graphics.DrawString(dizayn11 + " " + pgarson, fontBold, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
            //////////        }
            //////////        /////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            //////////        if (dizayn92 == "0")
            //////////        {
            //////////            e.Graphics.DrawString(dizayn6 + " " + pmasa, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            //////////        }
            //////////        else
            //////////        {
            //////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            e.Graphics.DrawString(dizayn6 + " " + pmasa, fontBold, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            //////////        }
            //////////        if (dizayn93 == "0")
            //////////        {
            //////////            e.Graphics.DrawString(dizayn16 + " " + pkuver, font, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
            //////////        }
            //////////        else
            //////////        {
            //////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            e.Graphics.DrawString(dizayn16 + " " + pkuver, fontBold, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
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
            //////////            e.Graphics.DrawString(dizayn31 + " ", fontBold, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
            //////////        }
            //////////        e.Graphics.DrawString("-----------------------------------------------------------------", font, siyah, 1, Convert.ToInt32(dizayn18) + 5, drawFormat);

            //////////        #region karýsýk olmadan bas
            //////////        sqlCon.Close();
            //////////        sqlCon.Open();
            //////////        //SqlCommand mycmd = new SqlCommand("select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
            //////////        //    "sum(sip_temp_miktar)as toplam,sum(sip_temp_tutar)as tutartoplam from sip_temp_tbl " +
            //////////        //    "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 " +
            //////////        //    "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
            //////////        //    "sip_temp_alt_id,sip_temp_miktar order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar", sqlCon);
            //////////        SqlCommand mycmd = new SqlCommand("select sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar, count(sip_temp_stk_krt_id)as toplam,sum(sip_temp_tutar) as tutartoplam, MAX(sip_temp_id) as sip_temp_id from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0'group by sip_temp_stk_krt_id,sip_temp_alt_id,stk_krt_ad,sip_temp_miktar ", sqlCon);
            //////////        //select sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
            //////////        //"count(sip_temp_stk_krt_id)as toplam,sum(sip_temp_tutar)as tutartoplam, "+
            //////////        //"max (sip_temp_id) sip_temp_id" +
            //////////        //" from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id "+
            //////////        //"where sip_temp_adisyon_no=@1 and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' "+
            //////////        //"group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar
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

            //////////                #region tüm ürünler bastýrýlýyo
            //////////                string ad = dr["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                ad = dr["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                ad = ad.Replace("ö", "o");
            //////////                ad = ad.Replace("Ö", "O");
            //////////                ad = ad.Replace("Ý", "I");
            //////////                ad = ad.Replace("ý", "i");
            //////////                ad = ad.Replace("Ð", "G");
            //////////                ad = ad.Replace("ð", "g");
            //////////                ad = ad.Replace("Þ", "S");
            //////////                ad = ad.Replace("þ", "s");
            //////////                ad = ad.Replace("Ç", "C");
            //////////                ad = ad.Replace("ç", "c");
            //////////                string kontid = dr["sip_temp_stk_krt_id"].ToString();
            //////////                if (kontid == "1")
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
            //////////                        e.Graphics.DrawString(miktar + " X ", font, siyah, Convert.ToInt32(dizayn64), y);
            //////////                        e.Graphics.DrawString(toplam, font, siyah, Convert.ToInt32(dizayn66), y);
            //////////                    }
            //////////                    #region ekstra ozellik ekleye bakýlýyor
            //////////                    sqlCon.Close();
            //////////                    sqlCon.Open();
            //////////                    SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
            //////////                        "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2", sqlCon);
            //////////                    mycmd7.Parameters.Clear();
            //////////                    mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////                    mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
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
            //////////                    sqlCon.Close();
            //////////                    sqlCon.Open();
            //////////                    //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////                    SqlCommand mycmd22 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
            //////////                        "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
            //////////                        "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
            //////////                        "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
            //////////                        "and ekstra_mlzm_ekle_sip_temp_id=@2", sqlCon);
            //////////                    mycmd22.Parameters.Clear();
            //////////                    mycmd22.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////                    mycmd22.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////                    mycmd22.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////                    SqlDataAdapter myadpt22 = new SqlDataAdapter(mycmd22);
            //////////                    DataSet ds22 = new DataSet();
            //////////                    myadpt22.Fill(ds22);
            //////////                    DataRowCollection drc22 = ds22.Tables[0].Rows;
            //////////                    int sayi22 = drc22.Count;
            //////////                    if (sayi22 > 0)
            //////////                    {
            //////////                        #region urun ozellik kayýt ediliyo
            //////////                        foreach (DataRow dr22 in drc22)
            //////////                        {

            //////////                            ad = dr22["malzemeAd"].ToString().Replace("ü", "u");
            //////////                            ad = dr22["malzemeAd"].ToString().Replace("Ü", "U");
            //////////                            ad = ad.Replace("ö", "o");
            //////////                            ad = ad.Replace("Ö", "O");
            //////////                            ad = ad.Replace("Ý", "I");
            //////////                            ad = ad.Replace("ý", "i");
            //////////                            ad = ad.Replace("Ð", "G");
            //////////                            ad = ad.Replace("ð", "g");
            //////////                            ad = ad.Replace("Þ", "S");
            //////////                            ad = ad.Replace("þ", "s");
            //////////                            ad = ad.Replace("Ç", "C");
            //////////                            ad = ad.Replace("ç", "c");
            //////////                            string miktar = Convert.ToString(Convert.ToDecimal(dr22["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            //////////                            string tutar = Convert.ToString(Convert.ToDecimal(dr22["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            //////////                            if (ad.Length > 25)
            //////////                                ad = ad.Substring(0, 25);
            //////////                            else
            //////////                                ad = ad;
            //////////                            e.Graphics.DrawString(ad + " " + miktar + "X" + tutar, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            //////////                            y = y + Convert.ToInt32(dizayn68);


            //////////                        }
            //////////                        #endregion
            //////////                    }
            //////////                    sqlCon.Close();
            //////////                    sqlCon.Open();
            //////////                    SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////                    mycmd2.Parameters.Clear();
            //////////                    mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();

            //////////                    SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            //////////                    DataSet ds2 = new DataSet();
            //////////                    myadpt2.Fill(ds2);
            //////////                    DataRowCollection drc2 = ds2.Tables[0].Rows;
            //////////                    int sayi2 = drc2.Count;
            //////////                    if (sayi2 > 0)
            //////////                    {
            //////////                        #region urun ozellik kayýt ediliyo
            //////////                        foreach (DataRow dr2 in drc2)
            //////////                        {

            //////////                            ad = dr2["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                            ad = dr2["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                            ad = ad.Replace("ö", "o");
            //////////                            ad = ad.Replace("Ö", "O");
            //////////                            ad = ad.Replace("Ý", "I");
            //////////                            ad = ad.Replace("ý", "i");
            //////////                            ad = ad.Replace("Ð", "G");
            //////////                            ad = ad.Replace("ð", "g");
            //////////                            ad = ad.Replace("Þ", "S");
            //////////                            ad = ad.Replace("þ", "s");
            //////////                            ad = ad.Replace("Ç", "C");
            //////////                            ad = ad.Replace("ç", "c");
            //////////                            if (ad.Length > 25)
            //////////                                ad = ad.Substring(0, 25);
            //////////                            else
            //////////                                ad = ad;
            //////////                            e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
            //////////                            y = y + Convert.ToInt32(dizayn68);


            //////////                        }
            //////////                        #endregion
            //////////                    }

            //////////                    #endregion
            //////////                    #region ekstra ozellik ekleye bakýlýyor
            //////////                    sqlCon.Close();
            //////////                    sqlCon.Open();
            //////////                    SqlCommand mycmd71 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
            //////////                        "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2", sqlCon);
            //////////                    mycmd71.Parameters.Clear();
            //////////                    mycmd71.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////                    mycmd71.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////                    SqlDataAdapter myadpt71 = new SqlDataAdapter(mycmd7);
            //////////                    DataSet ds71 = new DataSet();
            //////////                    myadpt71.Fill(ds71);
            //////////                    DataRowCollection drc71 = ds71.Tables[0].Rows;
            //////////                    int sayi71 = drc71.Count;
            //////////                    if (sayi71 > 0)
            //////////                    {

            //////////                        foreach (DataRow dr71 in drc71)
            //////////                        {
            //////////                            string ozelad1;
            //////////                            if (dr71["ekstra_ad"].ToString().Length > 20)
            //////////                                ozelad1 = dr71["ekstra_ad"].ToString().Substring(0, 20);
            //////////                            else
            //////////                                ozelad1 = dr71["ekstra_ad"].ToString();
            //////////                            e.Graphics.DrawString(ozelad1, font, siyah, 20, y + 5);
            //////////                            y = y + 5;

            //////////                        }
            //////////                    }
            //////////                    #endregion
            //////////                    y = y + Convert.ToInt32(dizayn68);

            //////////                #endregion

            //////////                }
            //////////            }
            //////////        #endregion
            //////////            #region karýsýk bas
            //////////            sqlCon.Close();
            //////////            sqlCon.Open();
            //////////            SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
            //////////            " where sip_temp_adisyon_no=@1  and sip_temp_stk_krt_id='1' group by sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar", sqlCon);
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
            //////////                    #region tüm ürünler bastýrýlýyo
            //////////                    string ad11;
            //////////                    ad11 = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                    ad11 = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                    ad11 = ad11.Replace("ö", "o");
            //////////                    ad11 = ad11.Replace("Ö", "O");
            //////////                    ad11 = ad11.Replace("Ý", "I");
            //////////                    ad11 = ad11.Replace("ý", "i");
            //////////                    ad11 = ad11.Replace("Ð", "G");
            //////////                    ad11 = ad11.Replace("ð", "g");
            //////////                    ad11 = ad11.Replace("Þ", "S");
            //////////                    ad11 = ad11.Replace("þ", "s");
            //////////                    ad11 = ad11.Replace("Ç", "C");
            //////////                    ad11 = ad11.Replace("ç", "c");
            //////////                    if (ad11.Length > 15)
            //////////                        ad11 = ad11.Substring(0, 15);
            //////////                    else
            //////////                        ad11 = ad11;

            //////////                    e.Graphics.DrawString(ad11, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            //////////                    // buradan iti baren adisyonda krýþýðýn alt kýsmý basýlýyor
            //////////                    sqlCon.Close();
            //////////                    sqlCon.Open();
            //////////                    sqlCom.CommandText = "select * from stk_krt_tbl inner join sip_temp_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_alt_id=@1";
            //////////                    sqlCom.Parameters.Clear();
            //////////                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["stk_krt_id"].ToString();
            //////////                    SqlDataAdapter myadptkar = new SqlDataAdapter(sqlCom);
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
            //////////                            adkar = adkar.Replace("Ý", "I");
            //////////                            adkar = adkar.Replace("ý", "i");
            //////////                            adkar = adkar.Replace("Ð", "G");
            //////////                            adkar = adkar.Replace("ð", "g");
            //////////                            adkar = adkar.Replace("Þ", "S");
            //////////                            adkar = adkar.Replace("þ", "s");
            //////////                            adkar = adkar.Replace("Ç", "C");
            //////////                            adkar = adkar.Replace("ç", "c");
            //////////                            if (adkar.Length > 25)
            //////////                                adkar = adkar.Substring(0, 25);
            //////////                            else
            //////////                                adkar = adkar;

            //////////                            e.Graphics.DrawString(adkar, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            //////////                            e.Graphics.DrawString(string.Format(" {0}    {1,5:#,###.00;-#,###.00}", "", Convert.ToDecimal(drkar["sip_temp_tutar"].ToString()).ToString("#,##0.00")), font, siyah, Convert.ToInt32(dizayn66), y, drawFormat);
            //////////                            y = y + Convert.ToInt32(dizayn68);
            //////////                            #region ekstra ozellik ekleye bakýlýyor
            //////////                            sqlCon.Close();
            //////////                            sqlCon.Open();
            //////////                            SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
            //////////                                "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2", sqlCon);
            //////////                            mycmd7.Parameters.Clear();
            //////////                            mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////                            mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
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

            //////////                            sqlCon.Close();
            //////////                            sqlCon.Open();
            //////////                            SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////                            mycmd2.Parameters.Clear();
            //////////                            mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

            //////////                            SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            //////////                            DataSet ds2 = new DataSet();
            //////////                            myadpt2.Fill(ds2);
            //////////                            DataRowCollection drc2 = ds2.Tables[0].Rows;
            //////////                            int sayi2 = drc2.Count;
            //////////                            if (sayi2 > 0)
            //////////                            {
            //////////                                #region urun ozellik kayýt ediliyo
            //////////                                foreach (DataRow dr2 in drc2)
            //////////                                {
            //////////                                    string ad = "";
            //////////                                    ad = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                                    ad = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                                    ad = ad.Replace("ö", "o");
            //////////                                    ad = ad.Replace("Ö", "O");
            //////////                                    ad = ad.Replace("Ý", "I");
            //////////                                    ad = ad.Replace("ý", "i");
            //////////                                    ad = ad.Replace("Ð", "G");
            //////////                                    ad = ad.Replace("ð", "g");
            //////////                                    ad = ad.Replace("Þ", "S");
            //////////                                    ad = ad.Replace("þ", "s");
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




            //////////                    sqlCon.Close();
            //////////                    sqlCon.Open();
            //////////                    SqlCommand mycmd12 = new SqlCommand("select * from sip_temp_alt_tbl inner join stk_krt_tbl on sip_temp_alt_stk_krt_id=stk_krt_id  where sip_temp_alt_ust_id=@1", sqlCon);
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
            //////////                        #region urun ozellik kayýt ediliyo
            //////////                        foreach (DataRow dr12 in drc12)
            //////////                        {

            //////////                            ad11 = dr12["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                            ad11 = dr12["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                            ad11 = ad11.Replace("ö", "o");
            //////////                            ad11 = ad11.Replace("Ö", "O");
            //////////                            ad11 = ad11.Replace("Ý", "I");
            //////////                            ad11 = ad11.Replace("ý", "i");
            //////////                            ad11 = ad11.Replace("Ð", "G");
            //////////                            ad11 = ad11.Replace("ð", "g");
            //////////                            ad11 = ad11.Replace("Þ", "S");
            //////////                            ad11 = ad11.Replace("þ", "s");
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
            //////////                            e.Graphics.DrawString(karmiktar + "X1", font, siyah, Convert.ToInt32(dizayn64), y + 5);
            //////////                            e.Graphics.DrawString(kartutar, font, siyah, Convert.ToInt32(dizayn66), y + 5);
            //////////                            #region ekstra ozellik ekleye bakýlýyor
            //////////                            sqlCon.Close();
            //////////                            sqlCon.Open();
            //////////                            SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id where ekstra_ekle_stk_krt_id=@1", sqlCon);
            //////////                            mycmd7.Parameters.Clear();
            //////////                            mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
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
            //////////                                    e.Graphics.DrawString(ozelad1, font, siyah, 20, y);
            //////////                                    y = y + 5;

            //////////                                }
            //////////                            }
            //////////                            y = y + Convert.ToInt32(dizayn68);

            //////////                            sqlCon.Close();
            //////////                            sqlCon.Open();
            //////////                            SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////                            mycmd2.Parameters.Clear();
            //////////                            mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

            //////////                            SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            //////////                            DataSet ds2 = new DataSet();
            //////////                            myadpt2.Fill(ds2);
            //////////                            DataRowCollection drc2 = ds2.Tables[0].Rows;
            //////////                            int sayi2 = drc2.Count;
            //////////                            if (sayi2 > 0)
            //////////                            {
            //////////                                #region urun ozellik kayýt ediliyo
            //////////                                foreach (DataRow dr2 in drc2)
            //////////                                {
            //////////                                    string ad = "";
            //////////                                    ad = dr2["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                                    ad = dr2["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                                    ad = ad.Replace("ö", "o");
            //////////                                    ad = ad.Replace("Ö", "O");
            //////////                                    ad = ad.Replace("Ý", "I");
            //////////                                    ad = ad.Replace("ý", "i");
            //////////                                    ad = ad.Replace("Ð", "G");
            //////////                                    ad = ad.Replace("ð", "g");
            //////////                                    ad = ad.Replace("Þ", "S");
            //////////                                    ad = ad.Replace("þ", "s");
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
            //////////                            #region ozellik ekleye bakýlýyor
            //////////                            sqlCon.Close();
            //////////                            sqlCon.Open();
            //////////                            SqlCommand mycmd13 = new SqlCommand("select * from tbl_ozellik_ekle inner join stk_krt_tbl on stk_krt_id=tbl_ozellik_ekle_urun_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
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

            //////////            font = new Font("Times New Roman", 11);
            //////////            e.Graphics.DrawString("--------------------------------------------------------------------------", font, siyah, Convert.ToInt32(dizayn43) - 6, y, drawFormat);
            //////////            y = y + Convert.ToInt32(dizayn68);
            //////////            if (dizayn98 == "0")
            //////////            {
            //////////                e.Graphics.DrawString(dizayn42, font, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
            //////////            }
            //////////            else
            //////////            {
            //////////                Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////                e.Graphics.DrawString(dizayn42 + " ", fontBold, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
            //////////            }
            //////////            if (ptoplam != "")
            //////////                ptoplam = Convert.ToString(Convert.ToDecimal(ptoplam).ToString("#,##0.00"));
            //////////            e.Graphics.DrawString(ptoplam, font, siyah, Convert.ToInt32(dizayn45), y, drawFormat);
            //////////            if (pindirim != "0")
            //////////            {
            //////////                y = y + Convert.ToInt32(dizayn68);
            //////////                if (dizayn99 == "0")
            //////////                {
            //////////                    e.Graphics.DrawString(dizayn47, font, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
            //////////                }
            //////////                else
            //////////                {
            //////////                    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////                    e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
            //////////                }

            //////////                if (pindirim != "")
            //////////                    pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
            //////////                e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn45), y, drawFormat);

            //////////            }
            //////////            if (podenmis != "0")
            //////////            {
            //////////                y = y + Convert.ToInt32(dizayn68);
            //////////                if (dizayn100 == "0")
            //////////                {
            //////////                    e.Graphics.DrawString(dizayn52, font, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
            //////////                }
            //////////                else
            //////////                {
            //////////                    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////                    e.Graphics.DrawString(dizayn52 + " ", fontBold, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
            //////////                }

            //////////                if (podenmis != "")
            //////////                    podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
            //////////                e.Graphics.DrawString(podenmis, font, siyah, Convert.ToInt32(dizayn55), y, drawFormat);
            //////////            }
            //////////            string ptutar = lblStIskonto.Text;//"5";
            //////////            double rakam = Convert.ToDouble(ptoplam);
            //////////            string rakam2 = Convert.ToString(ptutar);
            //////////            //int rakam3 = Convert.ToInt32(rakam);
            //////////            double rakam4 = Convert.ToDouble(rakam2);
            //////////            double piskonto = (rakam * rakam4) / 100;//rakam % rakam4;
            //////////            //int piskonto = 25 % 10;
            //////////            string podenecek;
            //////////            ////podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim)));
            //////////            podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim) + Convert.ToDecimal(piskonto)));
            //////////            y = y + Convert.ToInt32(dizayn68);
            //////////            if (dizayn101 == "0")
            //////////            {
            //////////                e.Graphics.DrawString(dizayn57, font, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
            //////////            }
            //////////            else
            //////////            {
            //////////                Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////                e.Graphics.DrawString(dizayn57 + " ", fontBold, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
            //////////            }
            //////////            if (podenecek != "")
            //////////                podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
            //////////            e.Graphics.DrawString(podenecek, font, siyah, Convert.ToInt32(dizayn60), y, drawFormat);
            //////////            e.Graphics.DrawString("Müþteri Ýndirim Tutarý" + piskonto, font, Brushes.Black, 2, y + 3, drawFormat);
            //////////            e.Graphics.DrawString(Dil.MetinCevir("ODENECEK_TUTAR($)"), font, siyah, Convert.ToInt32(dizayn58), y + 5, drawFormat);
            //////////            e.Graphics.DrawString(Dil.MetinCevir("ODENECEK_TUTAR(E)"), font, siyah, Convert.ToInt32(dizayn58), y + 10, drawFormat);
            //////////            e.Graphics.DrawString(degerDolar, font, siyah, Convert.ToInt32(dizayn60), y + 5, drawFormat);
            //////////            e.Graphics.DrawString(degerEuro, font, siyah, Convert.ToInt32(dizayn60), y + 10, drawFormat);
            //////////            y = y + 10;

            //////////            y = y + Convert.ToInt32(dizayn68);
            //////////            if (dizayn96 == "0")
            //////////            {
            //////////                e.Graphics.DrawString(dizayn39, font, siyah, Convert.ToInt32(dizayn40), y + 6, drawFormat);
            //////////            }
            //////////            else
            //////////            {
            //////////                Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////                e.Graphics.DrawString(dizayn39 + " ", fontBold, siyah, Convert.ToInt32(dizayn40), y + 6, drawFormat);
            //////////            }
            //////////            y = y + Convert.ToInt32(dizayn68);
            //////////            if (dizayn97 == "0")
            //////////            {
            //////////                e.Graphics.DrawString(dizayn36, font, siyah, Convert.ToInt32(dizayn37), y + 6, drawFormat);
            //////////            }
            //////////            else
            //////////            {
            //////////                Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////                e.Graphics.DrawString(dizayn36 + " ", fontBold, siyah, Convert.ToInt32(dizayn37), y + 6, drawFormat);
            //////////            }
            //////////            sqlCon.Close();
            //////////            sqlCon.Open();
            //////////            SqlCommand mycmd29 = new SqlCommand("select kullanici_ad from sip_detay_tbl inner join kullanici on sip_detay_kurye_id=kullanici_id  " +
            //////////            "where kullanici_tur='3' and sip_detay_adisyon_no=@1", sqlCon);
            //////////            mycmd29.Parameters.Clear();
            //////////            mycmd29.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////            SqlDataAdapter myadpt29 = new SqlDataAdapter(mycmd29);
            //////////            DataSet ds29 = new DataSet();
            //////////            myadpt29.Fill(ds29);
            //////////            SqlDataReader drr = mycmd29.ExecuteReader();
            //////////            if (drr.Read())
            //////////            {
            //////////                string kurye = drr["kullanici_ad"].ToString();
            //////////                e.Graphics.DrawString(Dil.MetinCevir("KURYE_ADI:_") + kurye, font, siyah, Convert.ToInt32(dizayn37), y + 5, drawFormat);
            //////////                y = y + 5;
            //////////            }

            //////////            if (odemetipi=="3")
            //////////            {
            //////////                e.Graphics.DrawString("Ödeme Þekli: " + "Nakit", font, siyah, Convert.ToInt32(dizayn37), y + 10, drawFormat);
            //////////            }
            //////////            if (odemetipi == "1")
            //////////            {
            //////////                e.Graphics.DrawString("Ödeme Þekli: " + "Çekle Ödeme", font, siyah, Convert.ToInt32(dizayn37), y + 10, drawFormat);
            //////////            }
            //////////            if (odemetipi == "2")
            //////////            {
            //////////                e.Graphics.DrawString("Ödeme Þekli: " + "Kredi Kartý", font, siyah, Convert.ToInt32(dizayn37), y + 10, drawFormat);
            //////////            }
            //////////            sqlCon.Close();
            //////////            sqlCon.Open();
            //////////            SqlCommand mycmd30 = new SqlCommand("SELECT cr_krt_unvan,cr_krt_faturaadres1,cr_krt_faturaadres2,cr_krt_faturaadres3,cr_krt_telefonno1,cr_krt_telefonno2 FROM cr_krt_tbl where cr_krt_id=@1", sqlCon);
            //////////            mycmd30.Parameters.Clear();
            //////////            mycmd30.Parameters.Add("@1", SqlDbType.VarChar).Value = frmPaket.musterikod;
            //////////            SqlDataAdapter myadpt30 = new SqlDataAdapter(mycmd30);
            //////////            DataSet ds30 = new DataSet();
            //////////            myadpt30.Fill(ds30);
            //////////            SqlDataReader drrr = mycmd30.ExecuteReader();
            //////////            if (drrr.Read())
            //////////            {
            //////////                string mustad = drrr["cr_krt_unvan"].ToString();
            //////////                string adres1 = drrr["cr_krt_faturaadres1"].ToString();
            //////////                string adres2 = drrr["cr_krt_faturaadres2"].ToString();
            //////////                string adres3 = drrr["cr_krt_faturaadres3"].ToString();
            //////////                string tel1 = drrr["cr_krt_telefonno1"].ToString();
            //////////                string tel2 = drrr["cr_krt_telefonno2"].ToString();
            //////////                e.Graphics.DrawString(dizayn69 + " " + mustad, font, siyah, Convert.ToInt32(dizayn70), Convert.ToInt32(dizayn71), drawFormat);
            //////////                e.Graphics.DrawString(dizayn74 + " " + adres1, font, siyah, Convert.ToInt32(dizayn75), Convert.ToInt32(dizayn76), drawFormat);
            //////////                e.Graphics.DrawString(dizayn74 + " " + adres2, font, siyah, Convert.ToInt32(dizayn75), Convert.ToInt32(dizayn76) + 5, drawFormat);
            //////////                e.Graphics.DrawString(dizayn74 + " " + adres3, font, siyah, Convert.ToInt32(dizayn75), Convert.ToInt32(dizayn76) + 10, drawFormat);
            //////////                e.Graphics.DrawString(dizayn79 + " " + tel1, font, siyah, Convert.ToInt32(dizayn80), Convert.ToInt32(dizayn81), drawFormat); ;
            //////////                //////////////e.Graphics.DrawString(dizayn79 + " " + tel2, font, siyah, Convert.ToInt32(dizayn80), Convert.ToInt32(dizayn81)+3, drawFormat); ;
            //////////                y = y + 5;
            //////////            }
            //////////        #endregion

            //////////            sqlCon.Close();
            //////////            sqlCon.Open();
            //////////            SqlCommand mycmd27 = new SqlCommand("update sip_detay_tbl set sip_detay_alt_adisyon='1' " +
            //////////            "where sip_detay_adisyon_no=@1", sqlCon);
            //////////            mycmd27.Parameters.Clear();
            //////////            mycmd27.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////            SqlDataAdapter myadpt27 = new SqlDataAdapter(mycmd27);
            //////////            this.DialogResult = DialogResult.OK;
            //////////            //   this.Close();

            //////////        }
            //////////    }
            //////////}
            #endregion
            #region new code
            DovizBul();
            {
                sqlCon.Close();
                sqlCon.Open();
                #region tasarýmý çek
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
                   ",[tbl_adisyon_dizayn_85],[tbl_adisyon_dizayn_86],[tbl_adisyon_dizayn_87] " +
                   ",[tbl_adisyon_dizayn_90],[tbl_adisyon_dizayn_91],[tbl_adisyon_dizayn_92],[tbl_adisyon_dizayn_93]," +
                   "[tbl_adisyon_dizayn_94],[tbl_adisyon_dizayn_95],[tbl_adisyon_dizayn_96],[tbl_adisyon_dizayn_97]," +
                   "[tbl_adisyon_dizayn_98],[tbl_adisyon_dizayn_99],[tbl_adisyon_dizayn_100],[tbl_adisyon_dizayn_101]," +
                   "[tbl_adisyon_dizayn_102],[tbl_adisyon_dizayn_103],[tbl_adisyon_dizayn_104]," +
                   "[tbl_adisyon_dizayn_105],[tbl_adisyon_dizayn_106],[tbl_adisyon_dizayn_107]," +
                   "[tbl_adisyon_dizayn_108],[tbl_adisyon_dizayn_109],[tbl_adisyon_dizayn_110]," +
                   "[tbl_adisyon_dizayn_111],[tbl_adisyon_dizayn_112]" +
                   "FROM [tbl_adisyon_dizayn] where tbl_adisyon_varsayilan='1' and " +
                   "tbl_adisyon_dizayn_tip_id='1' and tbl_adisyon_dizayn_durum='1'";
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
                    string dizayn104 = mysqlrdrprint["tbl_adisyon_dizayn_104"].ToString();
                    string dizayn105 = mysqlrdrprint["tbl_adisyon_dizayn_105"].ToString();
                    string dizayn106 = mysqlrdrprint["tbl_adisyon_dizayn_106"].ToString();
                    string dizayn107 = mysqlrdrprint["tbl_adisyon_dizayn_107"].ToString();
                    string dizayn108 = mysqlrdrprint["tbl_adisyon_dizayn_108"].ToString();
                    string dizayn109 = mysqlrdrprint["tbl_adisyon_dizayn_109"].ToString();
                    string dizayn110 = mysqlrdrprint["tbl_adisyon_dizayn_110"].ToString();
                    string dizayn111 = mysqlrdrprint["tbl_adisyon_dizayn_111"].ToString();
                    string dizayn112 = mysqlrdrprint["tbl_adisyon_dizayn_112"].ToString();
                    #endregion
                    if (mysqlrdrprint["tbl_adisyon_dizayn_102"].ToString() == "")
                    {
                        dizayn102 = "1";
                    }
                    if (mysqlrdrprint["tbl_adisyon_dizayn_103"].ToString() == "")
                    {
                        dizayn103 = "1";
                    }
                    if (mysqlrdrprint["tbl_adisyon_dizayn_104"].ToString() == "")
                    {
                        dizayn104 = "1";
                    }
                    StringFormat drawFormat = new StringFormat();
                    drawFormat.FormatFlags = StringFormatFlags.DisplayFormatControl;
                    #region adisyon bastýrýrlýyor
                    Font font = new Font("arial", Convert.ToInt32(dizayn102));//Times New Roman-Arial
                    Brush siyah;
                    siyah = Brushes.Black;
                    sqlCon.Close();
                    sqlCon.Open();
                    SqlCommand mycmd3 = new SqlCommand("SELECT sum(odeme_tutar)as tutar FROM odeme_tbl where odeme_adisyon_no=@1 group by odeme_adisyon_no", sqlCon);
                    mycmd3.Parameters.Clear();
                    mycmd3.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;

                    SqlDataReader mydr3 = mycmd3.ExecuteReader();
                    if (mydr3.Read())
                    {

                        podenmis = mydr3["tutar"].ToString();

                    }
                    else
                    {
                        podenmis = "0";
                    }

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


                            ptoplam = Convert.ToDecimal(dr33["toptoplam"]).ToString("#,##0.00");
                            //pindirim = dr33["sip_detay_indirim_tutar"].ToString();
                            label1.Text = ptoplam;
                            //label1.Text = pindirim;
                        }
                    }
                    SqlCommand mycmd1 = new SqlCommand("select sip_detay_cr_krt_id,kullanici_ad,sip_detay_tutar,masa_ad,sip_detay_alt_adisyon," +
                "sip_detay_adisyon_no,sip_detay_indirim_tutar,sip_detay_kuver_adet,sip_detay_acilis_tarih " +
                "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
                "inner join masa_tbl on masa_id=sip_detay_masa_id inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no " +
                "where sip_detay_adisyon_no=@1", sqlCon);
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
                            adkul = adkul.Replace("Ý", "I");
                            adkul = adkul.Replace("ý", "i");
                            adkul = adkul.Replace("Ð", "G");
                            adkul = adkul.Replace("ð", "g");
                            adkul = adkul.Replace("Þ", "S");
                            adkul = adkul.Replace("þ", "s");
                            adkul = adkul.Replace("Ç", "C");
                            adkul = adkul.Replace("ç", "c");

                            admus = dr1["sip_detay_cr_krt_id"].ToString();

                            pkuver = dr1["sip_detay_kuver_adet"].ToString();
                            pgarson = adkul;
                            pmasa = dr1["masa_ad"].ToString();
                            // ptoplam = dr1["sip_detay_tutar"].ToString();
                            pindirim = Convert.ToDecimal(dr1["sip_detay_indirim_tutar"]).ToString("#,##0.00");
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
                    int bosluk = Convert.ToInt32(dizayn68);
                    e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), font, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn23) - bosluk);
                    if (dizayn91 == "0")
                    {
                        ////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        ////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, fontBold, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
                    }
                    ////////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
                    if (dizayn92 == "0")
                    {
                        ////////////e.Graphics.DrawString(dizayn6 + " " + pmasa, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        ////////////e.Graphics.DrawString(dizayn6 + " " + pmasa, fontBold, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
                    }
                    if (dizayn93 == "0")
                    {
                        ////////////e.Graphics.DrawString(dizayn16 + " " + pkuver, font, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        ////////////e.Graphics.DrawString(dizayn16 + " " + pkuver, fontBold, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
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
                        e.Graphics.DrawString(dizayn31 + " ", fontBold, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
                    }
                    e.Graphics.DrawString("-----------------------------------------------------------------", font, siyah, 1, Convert.ToInt32(dizayn23) + 2, drawFormat);
                    Font font2 = new Font("arial", Convert.ToInt32(dizayn103));
                    #region karýsýk olmadan bas
                    sqlCon.Close();
                    sqlCon.Open();
                    //SqlCommand mycmd = new SqlCommand("select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
                    //    "sum(sip_temp_miktar)as toplam,sip_temp_porsiyon_miktar as adet,sum(sip_temp_tutar)as tutartoplam,sip_temp_porsiyon from sip_temp_tbl " +
                    //    "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 " +
                    //    "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
                    //    "sip_temp_alt_id,sip_temp_miktar,sip_temp_porsiyon,sip_temp_porsiyon_miktar,sip_temp_porsiyon_miktar order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar", sqlCon);
                    SqlCommand mycmd = new SqlCommand("select sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sum(sip_temp_miktar) as sip_temp_miktar, count(sip_temp_stk_krt_id)as toplam,sum(sip_temp_tutar) as tutartoplam,sum(sip_temp_porsiyon_miktar) as adet,MAX(sip_temp_id) as sip_temp_id,sip_temp_porsiyon from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' group by sip_temp_stk_krt_id,sip_temp_alt_id,stk_krt_ad,sip_temp_miktar,sip_temp_porsiyon,sip_temp_porsiyon_miktar", sqlCon);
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

                            #region tüm ürünler bastýrýlýyo
                            string ad = dr["stk_krt_ad"].ToString().Replace("ü", "u");
                            ad = dr["stk_krt_ad"].ToString().Replace("Ü", "U");
                            ad = ad.Replace("ö", "o");
                            ad = ad.Replace("Ö", "O");
                            ad = ad.Replace("Ý", "I");
                            ad = ad.Replace("ý", "i");
                            ad = ad.Replace("Ð", "G");
                            ad = ad.Replace("ð", "g");
                            ad = ad.Replace("Þ", "S");
                            ad = ad.Replace("þ", "s");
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
                                //////if (tip == ".")
                                //////{
                                //////    e.Graphics.DrawString(dr["toplam"].ToString(), font2, siyah, Convert.ToInt32(dizayn64), y, drawFormat);
                                //////}
                                //////else
                                //////{
                                string adet = dr["adet"].ToString();
                                adet = Convert.ToString(Convert.ToDecimal(adet).ToString("#,##0.##"));
                                string toplam = dr["tutartoplam"].ToString();
                                toplam = Convert.ToString(Convert.ToDecimal(toplam).ToString("#,##0.00#"));
                                string mikt = dr["sip_temp_miktar"].ToString();
                                string miktar = Convert.ToString(Convert.ToDecimal(mikt).ToString("#,##0.##"));
                                //string miktar = dr["toplam"].ToString();
                                //miktar = Convert.ToString(Convert.ToDecimal(miktar).ToString("#,##0.##"));
                                //if (miktar == "0.5")
                                //{
                                //    yazili = "-Yarým";
                                //}
                                //if (miktar == "1")
                                //{
                                //    yazili = "-Bir";
                                //}
                                //if (miktar == "1.5")
                                //{
                                //    yazili = "-Bir Buçuk";
                                //}
                                //if (miktar == "2")
                                //{
                                //    yazili = "-Duble";
                                //}
                                e.Graphics.DrawString(miktar + "      " + adet + pors, font2, siyah, Convert.ToInt32(dizayn64), y);
                                e.Graphics.DrawString(toplam, font2, siyah, Convert.ToInt32(dizayn66), y);
                                //////}
                                #region ekstra ozellik ekleye bakýlýyor
                                sqlCon.Close();
                                sqlCon.Open();
                                //SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                //    "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", sqlCon);
                                SqlCommand mycmd7 = new SqlCommand("select ekstra_ad from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                    "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2", sqlCon);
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
                                sqlCon.Close();
                                sqlCon.Open();
                                //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                SqlCommand mycmd22 = new SqlCommand("select ekstra_mlzm_ekle_mlzm_id," +
                                   "stk_krt_ad as malzemeAd,sum(ekstra_mlzm_ekle_miktar) as ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
                                   "sum(ekstra_mlzm_ekle_ek_fiyat) as ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
                                   "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_adsyon_no='" + frmAnaForm.adisyonNo + "'" +
                                   " and ekstra_mlzm_ekle_stk_krt_id=@1 group by ekstra_mlzm_ekle_mlzm_id,stk_krt_ad,ekstra_mlzm_ekle_birim_ad", sqlCon);
                                mycmd22.Parameters.Clear();
                                mycmd22.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                                mycmd22.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                mycmd22.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                SqlDataAdapter myadpt22 = new SqlDataAdapter(mycmd22);
                                DataSet ds22 = new DataSet();
                                myadpt22.Fill(ds22);
                                DataRowCollection drc22 = ds22.Tables[0].Rows;
                                int sayi22 = drc22.Count;
                                if (sayi22 > 0)
                                {
                                    #region urun ozellik kayýt ediliyo
                                    foreach (DataRow dr22 in drc22)
                                    {

                                        ad = dr22["malzemeAd"].ToString().Replace("ü", "u");
                                        ad = dr22["malzemeAd"].ToString().Replace("Ü", "U");
                                        ad = ad.Replace("ö", "o");
                                        ad = ad.Replace("Ö", "O");
                                        ad = ad.Replace("Ý", "I");
                                        ad = ad.Replace("ý", "i");
                                        ad = ad.Replace("Ð", "G");
                                        ad = ad.Replace("ð", "g");
                                        ad = ad.Replace("Þ", "S");
                                        ad = ad.Replace("þ", "s");
                                        ad = ad.Replace("Ç", "C");
                                        ad = ad.Replace("ç", "c");
                                        string miktar2 = Convert.ToString(Convert.ToDecimal(dr22["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
                                        string tutar = Convert.ToString(Convert.ToDecimal(dr22["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
                                        if (ad.Length > 25)
                                            ad = ad.Substring(0, 25);
                                        else
                                            ad = ad;
                                        e.Graphics.DrawString(ad + " " + miktar2 + "X" + tutar, font2, siyah, Convert.ToInt32(dizayn62) + 5, y);
                                        y = y + Convert.ToInt32(dizayn68);


                                    }
                                    #endregion
                                }
                                sqlCon.Close();
                                sqlCon.Open();
                                SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                mycmd2.Parameters.Clear();
                                mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();

                                SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
                                DataSet ds2 = new DataSet();
                                myadpt2.Fill(ds2);
                                DataRowCollection drc2 = ds2.Tables[0].Rows;
                                int sayi2 = drc2.Count;
                                if (sayi2 > 0)
                                {
                                    #region urun ozellik kayýt ediliyo
                                    foreach (DataRow dr2 in drc2)
                                    {

                                        ad = dr2["stk_krt_ad"].ToString().Replace("ü", "u");
                                        ad = dr2["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        ad = ad.Replace("ö", "o");
                                        ad = ad.Replace("Ö", "O");
                                        ad = ad.Replace("Ý", "I");
                                        ad = ad.Replace("ý", "i");
                                        ad = ad.Replace("Ð", "G");
                                        ad = ad.Replace("ð", "g");
                                        ad = ad.Replace("Þ", "S");
                                        ad = ad.Replace("þ", "s");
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
                                #region ekstra ozellik ekleye bakýlýyor
                                //sqlCon.Close();
                                //sqlCon.Open();
                                //SqlCommand mycmd71 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                //    "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2", sqlCon);
                                //mycmd71.Parameters.Clear();
                                //mycmd71.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                                //mycmd71.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                //SqlDataAdapter myadpt71 = new SqlDataAdapter(mycmd7);
                                //DataSet ds71 = new DataSet();
                                //myadpt71.Fill(ds71);
                                //DataRowCollection drc71 = ds71.Tables[0].Rows;
                                //int sayi71 = drc71.Count;
                                //if (sayi71 > 0)
                                //{

                                //    foreach (DataRow dr71 in drc71)
                                //    {
                                //        string ozelad1;
                                //        if (dr71["ekstra_ad"].ToString().Length > 20)
                                //            ozelad1 = dr71["ekstra_ad"].ToString().Substring(0, 20);
                                //        else
                                //            ozelad1 = dr71["ekstra_ad"].ToString();
                                //        e.Graphics.DrawString(ozelad1, font2, siyah, 20, y + 5);
                                //        y = y + 5;

                                //    }
                                //}
                                #endregion
                                y = y + Convert.ToInt32(dizayn68);

                            #endregion

                            }
                        }
                    #endregion
                        #region karýsýk bas
                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
                        " where sip_temp_adisyon_no=@1  and sip_temp_stk_krt_id='1' group by sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar", sqlCon);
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
                                #region tüm ürünler bastýrýlýyo
                                string ad11;
                                ad11 = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
                                ad11 = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
                                ad11 = ad11.Replace("ö", "o");
                                ad11 = ad11.Replace("Ö", "O");
                                ad11 = ad11.Replace("Ý", "I");
                                ad11 = ad11.Replace("ý", "i");
                                ad11 = ad11.Replace("Ð", "G");
                                ad11 = ad11.Replace("ð", "g");
                                ad11 = ad11.Replace("Þ", "S");
                                ad11 = ad11.Replace("þ", "s");
                                ad11 = ad11.Replace("Ç", "C");
                                ad11 = ad11.Replace("ç", "c");
                                if (ad11.Length > 15)
                                    ad11 = ad11.Substring(0, 15);
                                else
                                    ad11 = ad11;

                                e.Graphics.DrawString(ad11, font2, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
                                // buradan iti baren adisyonda krýþýðýn alt kýsmý basýlýyor
                                sqlCon.Close();
                                sqlCon.Open();
                                sqlCom.CommandText = "select * from stk_krt_tbl inner join sip_temp_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_alt_id=@1";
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
                                        adkar = adkar.Replace("Ý", "I");
                                        adkar = adkar.Replace("ý", "i");
                                        adkar = adkar.Replace("Ð", "G");
                                        adkar = adkar.Replace("ð", "g");
                                        adkar = adkar.Replace("Þ", "S");
                                        adkar = adkar.Replace("þ", "s");
                                        adkar = adkar.Replace("Ç", "C");
                                        adkar = adkar.Replace("ç", "c");
                                        if (adkar.Length > 25)
                                            adkar = adkar.Substring(0, 25);
                                        else
                                            adkar = adkar;

                                        e.Graphics.DrawString(adkar, font2, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
                                        e.Graphics.DrawString(string.Format(" {0}    {1,5:#,###.00;-#,###.00}", "", Convert.ToDecimal(drkar["sip_temp_tutar"].ToString()).ToString("#,##0.00")), font2, siyah, Convert.ToInt32(dizayn66), y, drawFormat);
                                        y = y + Convert.ToInt32(dizayn68);
                                        #region ekstra ozellik ekleye bakýlýyor
                                        ////sqlCon.Close();
                                        ////sqlCon.Open();
                                        ////SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                        ////    "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", sqlCon);
                                        ////mycmd7.Parameters.Clear();
                                        ////mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        ////mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                        ////mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                                        ////SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
                                        ////DataSet ds7 = new DataSet();
                                        ////myadpt7.Fill(ds7);
                                        ////DataRowCollection drc7 = ds7.Tables[0].Rows;
                                        ////int sayi7 = drc7.Count;
                                        ////if (sayi7 > 0)
                                        ////{

                                        ////    foreach (DataRow dr7 in drc7)
                                        ////    {
                                        ////        string ozelad1;
                                        ////        if (dr7["ekstra_ad"].ToString().Length > 20)
                                        ////            ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
                                        ////        else
                                        ////            ozelad1 = dr7["ekstra_ad"].ToString();
                                        ////        e.Graphics.DrawString(ozelad1, font2, siyah, 20, y + 5);
                                        ////        y = y + 5;

                                        ////    }
                                        ////}
                                        ////y = y + Convert.ToInt32(dizayn68);

                                        ////sqlCon.Close();
                                        ////sqlCon.Open();
                                        ////SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        ////mycmd2.Parameters.Clear();
                                        ////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

                                        ////SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
                                        ////DataSet ds2 = new DataSet();
                                        ////myadpt2.Fill(ds2);
                                        ////DataRowCollection drc2 = ds2.Tables[0].Rows;
                                        ////int sayi2 = drc2.Count;
                                        ////if (sayi2 > 0)
                                        ////{
                                        ////    #region urun ozellik kayýt ediliyo
                                        ////    foreach (DataRow dr2 in drc2)
                                        ////    {
                                        ////        string ad = "";
                                        ////        ad = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
                                        ////        ad = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        ////        ad = ad.Replace("ö", "o");
                                        ////        ad = ad.Replace("Ö", "O");
                                        ////        ad = ad.Replace("Ý", "I");
                                        ////        ad = ad.Replace("ý", "i");
                                        ////        ad = ad.Replace("Ð", "G");
                                        ////        ad = ad.Replace("ð", "g");
                                        ////        ad = ad.Replace("Þ", "S");
                                        ////        ad = ad.Replace("þ", "s");
                                        ////        ad = ad.Replace("Ç", "C");
                                        ////        ad = ad.Replace("ç", "c");
                                        ////        if (ad.Length > 25)
                                        ////            ad = ad.Substring(0, 25);
                                        ////        else
                                        ////            ad = ad;
                                        ////        e.Graphics.DrawString(ad, font2, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
                                        ////        y = y + Convert.ToInt32(dizayn68);


                                        ////    }
                                        ////    #endregion
                                        ////}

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
                                    #region urun ozellik kayýt ediliyo
                                    foreach (DataRow dr12 in drc12)
                                    {

                                        ad11 = dr12["stk_krt_ad"].ToString().Replace("ü", "u");
                                        ad11 = dr12["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        ad11 = ad11.Replace("ö", "o");
                                        ad11 = ad11.Replace("Ö", "O");
                                        ad11 = ad11.Replace("Ý", "I");
                                        ad11 = ad11.Replace("ý", "i");
                                        ad11 = ad11.Replace("Ð", "G");
                                        ad11 = ad11.Replace("ð", "g");
                                        ad11 = ad11.Replace("Þ", "S");
                                        ad11 = ad11.Replace("þ", "s");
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
                                        //if (karmiktar == "0.5")
                                        //{
                                        //    karyazili = "- Yarým";
                                        //}
                                        //if (karmiktar == "1")
                                        //{
                                        //    karyazili = "- Bir";
                                        //}
                                        //if (karmiktar == "1.5")
                                        //{
                                        //    karyazili = "- Bir Buçuk";
                                        //}
                                        //if (karmiktar == "2")
                                        //{
                                        //    karyazili = "- Duble";
                                        //}
                                        //else
                                        //{
                                        //    karyazili = "";
                                        //}
                                        e.Graphics.DrawString(karmiktar + "X1", font2, siyah, Convert.ToInt32(dizayn64), y + 5);
                                        e.Graphics.DrawString(kartutar, font2, siyah, Convert.ToInt32(dizayn66), y + 5);
                                        ////////#region ekstra ozellik ekleye bakýlýyor
                                        ////////sqlCon.Close();
                                        ////////sqlCon.Open();
                                        ////////SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id where ekstra_ekle_stk_krt_id=@1", sqlCon);
                                        ////////mycmd7.Parameters.Clear();
                                        ////////mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        ////////SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
                                        ////////DataSet ds7 = new DataSet();
                                        ////////myadpt7.Fill(ds7);
                                        ////////DataRowCollection drc7 = ds7.Tables[0].Rows;
                                        ////////int sayi7 = drc7.Count;
                                        ////////if (sayi7 > 0)
                                        ////////{

                                        ////////    foreach (DataRow dr7 in drc7)
                                        ////////    {
                                        ////////        string ozelad1;
                                        ////////        if (dr7["ekstra_ad"].ToString().Length > 20)
                                        ////////            ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
                                        ////////        else
                                        ////////            ozelad1 = dr7["ekstra_ad"].ToString();
                                        ////////        e.Graphics.DrawString(ozelad1, font2, siyah, 20, y);
                                        ////////        y = y + 5;

                                        ////////    }
                                        ////////}
                                        ////////y = y + Convert.ToInt32(dizayn68);
                                        ////////sqlCon.Close();
                                        ////////sqlCon.Open();
                                        //////////SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        ////////SqlCommand mycmd23 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
                                        ////////    "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
                                        ////////    "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
                                        ////////    "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
                                        ////////    "and ekstra_mlzm_ekle_sip_temp_id=@2", sqlCon);
                                        ////////mycmd23.Parameters.Clear();
                                        ////////mycmd23.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        ////////mycmd23.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                                        ////////mycmd23.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                        ////////SqlDataAdapter myadpt23 = new SqlDataAdapter(mycmd23);
                                        ////////DataSet ds23 = new DataSet();
                                        ////////myadpt23.Fill(ds23);
                                        ////////DataRowCollection drc23 = ds23.Tables[0].Rows;
                                        ////////int sayi23 = drc23.Count;
                                        ////////if (sayi23 > 0)
                                        ////////{
                                        ////////    #region urun ozellik kayýt ediliyo
                                        ////////    foreach (DataRow dr23 in drc23)
                                        ////////    {
                                        ////////        string ad = "";
                                        ////////        ad = dr23["malzemeAd"].ToString().Replace("ü", "u");
                                        ////////        ad = dr23["malzemeAd"].ToString().Replace("Ü", "U");
                                        ////////        ad = ad.Replace("ö", "o");
                                        ////////        ad = ad.Replace("Ö", "O");
                                        ////////        ad = ad.Replace("Ý", "I");
                                        ////////        ad = ad.Replace("ý", "i");
                                        ////////        ad = ad.Replace("Ð", "G");
                                        ////////        ad = ad.Replace("ð", "g");
                                        ////////        ad = ad.Replace("Þ", "S");
                                        ////////        ad = ad.Replace("þ", "s");
                                        ////////        ad = ad.Replace("Ç", "C");
                                        ////////        ad = ad.Replace("ç", "c");
                                        ////////        string miktar = Convert.ToString(Convert.ToDecimal(dr23["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
                                        ////////        string tutar = Convert.ToString(Convert.ToDecimal(dr23["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
                                        ////////        if (ad.Length > 25)
                                        ////////            ad = ad.Substring(0, 25);
                                        ////////        else
                                        ////////            ad = ad;
                                        ////////        e.Graphics.DrawString(ad + " " + miktar + "X" + tutar, font2, siyah, Convert.ToInt32(dizayn62) + 5, y);
                                        ////////        y = y + Convert.ToInt32(dizayn68);


                                        ////////    }
                                        ////////}
                                        ////////    #endregion
                                        ////////sqlCon.Close();
                                        ////////sqlCon.Open();
                                        ////////SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        ////////mycmd2.Parameters.Clear();
                                        ////////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

                                        ////////SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
                                        ////////DataSet ds2 = new DataSet();
                                        ////////myadpt2.Fill(ds2);
                                        ////////DataRowCollection drc2 = ds2.Tables[0].Rows;
                                        ////////int sayi2 = drc2.Count;
                                        ////////if (sayi2 > 0)
                                        ////////{
                                        ////////    #region urun ozellik kayýt ediliyo
                                        ////////    foreach (DataRow dr2 in drc2)
                                        ////////    {
                                        ////////        string ad = "";
                                        ////////        ad = dr2["stk_krt_ad"].ToString().Replace("ü", "u");
                                        ////////        ad = dr2["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        ////////        ad = ad.Replace("ö", "o");
                                        ////////        ad = ad.Replace("Ö", "O");
                                        ////////        ad = ad.Replace("Ý", "I");
                                        ////////        ad = ad.Replace("ý", "i");
                                        ////////        ad = ad.Replace("Ð", "G");
                                        ////////        ad = ad.Replace("ð", "g");
                                        ////////        ad = ad.Replace("Þ", "S");
                                        ////////        ad = ad.Replace("þ", "s");
                                        ////////        ad = ad.Replace("Ç", "C");
                                        ////////        ad = ad.Replace("ç", "c");
                                        ////////        if (ad.Length > 25)
                                        ////////            ad = ad.Substring(0, 25);
                                        ////////        else
                                        ////////            ad = ad;
                                        ////////        e.Graphics.DrawString(ad, font2, siyah, Convert.ToInt32(dizayn62) + 5, y);
                                        ////////        y = y + Convert.ToInt32(dizayn68);


                                        ////////    }
                                        ////////    #endregion
                                        ////////}

                                        ////////#endregion
                                        ////////#region ozellik ekleye bakýlýyor
                                        ////////sqlCon.Close();
                                        ////////sqlCon.Open();
                                        ////////SqlCommand mycmd13 = new SqlCommand("select * from tbl_ozellik_ekle inner join stk_krt_tbl on stk_krt_id=tbl_ozellik_ekle_urun_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        ////////mycmd13.Parameters.Clear();
                                        ////////mycmd13.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        ////////SqlDataAdapter myadpt13 = new SqlDataAdapter(mycmd13);
                                        ////////DataSet ds13 = new DataSet();
                                        ////////myadpt13.Fill(ds13);
                                        ////////DataRowCollection drc13 = ds13.Tables[0].Rows;
                                        ////////int sayi13 = drc13.Count;
                                        ////////if (sayi13 > 0)
                                        ////////{

                                        ////////    foreach (DataRow dr13 in drc13)
                                        ////////    {
                                        ////////        string ozelad;
                                        ////////        if (dr13["stk_krt_ad"].ToString().Length > 20)
                                        ////////            ozelad = dr13["stk_krt_ad"].ToString().Substring(0, 20);
                                        ////////        else
                                        ////////            ozelad = dr13["stk_krt_ad"].ToString();
                                        ////////        e.Graphics.DrawString(ozelad, font2, siyah, 10, y);
                                        ////////        e.Graphics.DrawString("1", font2, siyah, 50, y);
                                        ////////        e.Graphics.DrawString(dr13["tbl_ozellik_ekle_durum"].ToString(), font2, siyah, 55, y);
                                        ////////        y = y + 5;

                                        ////////    }
                                        ////////}

                                        ////////#endregion
                                        y = y + Convert.ToInt32(dizayn68);

                                    }
                                    #endregion
                                }

                                #endregion

                            }
                        }
                        #endregion
                        e.Graphics.PageUnit = GraphicsUnit.Millimeter;

                        font = new Font("Times New Roman", Convert.ToInt32(dizayn104));
                        e.Graphics.DrawString("--------------------------------------------------------------------------", font, siyah, Convert.ToInt32(dizayn43) - 6, y + 2, drawFormat);
                                                int font3 = Convert.ToInt32(dizayn104);
                        y = y + Convert.ToInt32(dizayn68) + 2;// +10;
                        if (dizayn98 == "0")
                        {
                            e.Graphics.DrawString(dizayn42, font, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
                        }
                        else
                        {
                            Font fontBold = new Font("arial", font3, FontStyle.Bold);
                            e.Graphics.DrawString(dizayn42 + " ", fontBold, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
                        }
                        if (ptoplam != "")
                            ptoplam = Convert.ToString(Convert.ToDecimal(ptoplam).ToString("#,##0.00"));
                        e.Graphics.DrawString(ptoplam, font, siyah, Convert.ToInt32(dizayn45), y, drawFormat);
                        if (ptoplam!=indirimardýtutar)
                        {
                            if (pindirim != "0")
                            {
                                decimal pfark =Convert.ToDecimal(ptoplam) - Convert.ToDecimal(indirimardýtutar);
                                string muskartind = "0";// Convert.ToString(Convert.ToDecimal(pfark).ToString("#,##0.00"));
                                mustkartin = muskartind;
                                y = y; //+ Convert.ToInt32(dizayn68);
                                if (dizayn99 == "0")
                                {
                                    e.Graphics.DrawString(dizayn47, font, siyah, Convert.ToInt32(dizayn48), y + Convert.ToInt32(dizayn49), drawFormat);
                                    if (pindirim != "")
                                        pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
                                    e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                                }
                                else
                                {
                                    Font fontBold = new Font("arial", Convert.ToInt32(dizayn104), FontStyle.Bold);
                                    e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y + Convert.ToInt32(dizayn49), drawFormat);
                                    e.Graphics.DrawString(pindirim, fontBold, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                                }
                            }
                            else
	                        {
                                int pfark = Convert.ToInt32(ptoplam) - Convert.ToInt32(indirimardýtutar);
                                string muskartind = "0";//Convert.ToString(Convert.ToDecimal(pfark).ToString("#,##0.00"));
                                mustkartin = muskartind;
                                y = y; //+ Convert.ToInt32(dizayn68);
                                if (dizayn99 == "0")
                                {
                                    e.Graphics.DrawString(dizayn47, font, siyah, Convert.ToInt32(dizayn48), y + Convert.ToInt32(dizayn49), drawFormat);
                                    if (pindirim != "")
                                        pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
                                    e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                                }
                                else
                                {
                                    Font fontBold = new Font("arial", Convert.ToInt32(dizayn104), FontStyle.Bold);
                                    e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y + Convert.ToInt32(dizayn49), drawFormat);
                                    //e.Graphics.DrawString(pindirim, fontBold, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                                     e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                                }
	                        }
                        }
                        //////////if (pindirim != "0")
                        //////////{
                        //////////    y = y + Convert.ToInt32(dizayn68);
                        //////////    if (dizayn99 == "0")
                        //////////    {
                        //////////        e.Graphics.DrawString(dizayn47, font, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
                        //////////    }
                        //////////    else
                        //////////    {
                        //////////        Font fontBold = new Font("arial", font3, FontStyle.Bold);
                        //////////        e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
                        //////////    }

                        //////////    if (pindirim != "")
                        //////////        pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
                        //////////    e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn45), y, drawFormat);
                        //////////}
                        if (podenmis != "0")
                        {
                            y = y + Convert.ToInt32(dizayn68);
                            if (dizayn100 == "0")
                            {
                                e.Graphics.DrawString(dizayn52, font, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
                            }
                            else
                            {
                                Font fontBold = new Font("arial", font3, FontStyle.Bold);
                                e.Graphics.DrawString(dizayn52 + " ", fontBold, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
                            }

                            if (podenmis != "")
                                podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
                            e.Graphics.DrawString(podenmis, font, siyah, Convert.ToInt32(dizayn55), y, drawFormat);
                        }
                        string podenecek;
                        podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim)));
                        y = y + Convert.ToInt32(dizayn68);
                        if (dizayn101 == "0")
                        {
                            e.Graphics.DrawString(dizayn57, font, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
                        }
                        else
                        {
                            Font fontBold = new Font("arial", font3, FontStyle.Bold);
                            e.Graphics.DrawString(dizayn57 + " ", fontBold, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
                        }

                        if (podenecek != "")
                            podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
                        e.Graphics.DrawString(podenecek, font, siyah, Convert.ToInt32(dizayn60), y, drawFormat);
                        e.Graphics.DrawString(Dil.MetinCevir("ODENECEK_TUTAR($)"), font, siyah, Convert.ToInt32(dizayn105), y + Convert.ToInt32(dizayn106), drawFormat);
                        e.Graphics.DrawString(Dil.MetinCevir("ODENECEK_TUTAR(E)"), font, siyah, Convert.ToInt32(dizayn109), y + Convert.ToInt32(dizayn110), drawFormat);
                        lblDolar.Text = Convert.ToString(Convert.ToDouble(podenecek) / Convert.ToDouble(dolardeger));
                        if (lblDolar.Text == "Infinity" || lblDolar.Text == "NaN")
                        {
                            lblDolar.Text = "0";
                        }
                        if (lblDolar.Text != "0")
                        {
                            e.Graphics.DrawString(Convert.ToDecimal(lblDolar.Text).ToString("#,##0.00"), font, siyah, Convert.ToInt32(dizayn107), y + Convert.ToInt32(dizayn108), drawFormat);//Convert.ToInt32(dizayn60)
                        }
                        lblEuro.Text = Convert.ToString(Convert.ToDouble(podenecek) / Convert.ToDouble(eurodeger));
                        if (lblEuro.Text == "Infinity" || lblEuro.Text == "NaN")
                        {
                            lblEuro.Text = "0";
                        }
                        if (lblEuro.Text != "0")
                        {
                            e.Graphics.DrawString(Convert.ToDecimal(lblEuro.Text).ToString("#,##0.00"), font, siyah, Convert.ToInt32(dizayn111), y + Convert.ToInt32(dizayn112), drawFormat); //Convert.ToInt32(dizayn60)
                        }


                        y = y + 10;

                        y = y + Convert.ToInt32(dizayn68);
                        if (dizayn96 == "0")
                        {
                            e.Graphics.DrawString(dizayn39, font, siyah, Convert.ToInt32(dizayn40), y + 10, drawFormat);
                        }
                        else
                        {
                            Font fontBold = new Font("arial", font3, FontStyle.Bold);
                            e.Graphics.DrawString(dizayn39 + " ", fontBold, siyah, Convert.ToInt32(dizayn40), y + 10, drawFormat);
                        }
                        y = y + Convert.ToInt32(dizayn68);
                        if (dizayn97 == "0")
                        {
                            e.Graphics.DrawString(dizayn36, font, siyah, Convert.ToInt32(dizayn37), y, drawFormat);
                        }
                        else
                        {
                            Font fontBold = new Font("arial", font3, FontStyle.Bold);
                            e.Graphics.DrawString(dizayn36 + " ", fontBold, siyah, Convert.ToInt32(dizayn37), y, drawFormat);
                        }

                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmd29 = new SqlCommand("select kullanici_ad from sip_detay_tbl inner join kullanici on sip_detay_kurye_id=kullanici_id  " +
                        "where kullanici_tur='3' and sip_detay_adisyon_no=@1", sqlCon);
                        mycmd29.Parameters.Clear();
                        mycmd29.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataAdapter myadpt29 = new SqlDataAdapter(mycmd29);
                        DataSet ds29 = new DataSet();
                        myadpt29.Fill(ds29);
                        SqlDataReader drr = mycmd29.ExecuteReader();
                        if (drr.Read())
                        {
                            string kurye = drr["kullanici_ad"].ToString();
                            e.Graphics.DrawString(Dil.MetinCevir("KURYE_ADI:_") + kurye, font, siyah, Convert.ToInt32(dizayn37), y + 10, drawFormat);
                            y = y + 5;
                        }
                        ////if (rdoNakit.Checked)
                        ////{
                        ////    e.Graphics.DrawString("Ödeme Þekli: " + "Nakit", font, siyah, Convert.ToInt32(dizayn37), y + 10, drawFormat);
                        ////}
                        ////if (rdoCek.Checked)
                        ////{
                        ////    e.Graphics.DrawString("Ödeme Þekli: " + "Çekle Ödeme", font, siyah, Convert.ToInt32(dizayn37), y + 10, drawFormat);
                        ////}
                        ////if (rdoKart.Checked)
                        ////{
                        ////    e.Graphics.DrawString("Ödeme Þekli: " + "Kredi Kartý", font, siyah, Convert.ToInt32(dizayn37), y + 10, drawFormat);
                        ////}
                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmd30 = new SqlCommand("SELECT cr_krt_unvan,cr_krt_faturaadres1,cr_krt_faturaadres2,cr_krt_faturaadres3,cr_krt_telefonno1,cr_krt_telefonno2 FROM cr_krt_tbl where cr_krt_id=@1", sqlCon);
                        mycmd30.Parameters.Clear();
                        mycmd30.Parameters.Add("@1", SqlDbType.VarChar).Value = admus;
                        SqlDataAdapter myadpt30 = new SqlDataAdapter(mycmd30);
                        DataSet ds30 = new DataSet();
                        myadpt30.Fill(ds30);
                        SqlDataReader drrr = mycmd30.ExecuteReader();
                        if (drrr.Read())
                        {
                            string mustad = drrr["cr_krt_unvan"].ToString();
                            string adres1 = drrr["cr_krt_faturaadres1"].ToString();
                            string adres2 = drrr["cr_krt_faturaadres2"].ToString();
                            string adres3 = drrr["cr_krt_faturaadres3"].ToString();
                            string tel1 = drrr["cr_krt_telefonno1"].ToString();
                            string tel2 = drrr["cr_krt_telefonno2"].ToString();
                            e.Graphics.DrawString(dizayn69 + " " + mustad, font, siyah, Convert.ToInt32(dizayn70), Convert.ToInt32(dizayn71), drawFormat);
                            //if (adres1.Length>29)
                            //{
                            //   int z1 = Convert.ToInt32(dizayn68);
                            //   int z2 = (Convert.ToInt32(dizayn68)) * 2;
                            //   int z3 = (Convert.ToInt32(dizayn68)) * 3;
                            //   int z4 = (Convert.ToInt32(dizayn68)) * 4;
                            //   string kisaltadres1=adres1.Substring(0,25);
                            //   string kisaltadres2 = adres1.Substring(26);
                            //   e.Graphics.DrawString(kisaltadres1, font, siyah, Convert.ToInt32(dizayn75), Convert.ToInt32(dizayn76) , drawFormat);
                            //   e.Graphics.DrawString(kisaltadres2, font, siyah, Convert.ToInt32(dizayn75), Convert.ToInt32(dizayn76) +z1, drawFormat);
                            //   e.Graphics.DrawString(adres2, font, siyah, Convert.ToInt32(dizayn75), Convert.ToInt32(dizayn76) + z2, drawFormat);
                            //   e.Graphics.DrawString(adres3, font, siyah, Convert.ToInt32(dizayn75), Convert.ToInt32(dizayn76) + z3, drawFormat);
                            //   e.Graphics.DrawString(dizayn79 + " " + tel1, font, siyah, Convert.ToInt32(dizayn80), Convert.ToInt32(dizayn81)+z1, drawFormat); ;
                            //}
                            //else
                            //{
                            int z1 = Convert.ToInt32(dizayn68);
                            int z2 = (Convert.ToInt32(dizayn68)) * 2;
                            Font adresharf = new Font("Times New Roman", 9);
                            //e.Graphics.DrawString(adres1, font, siyah, Convert.ToInt32(dizayn75), Convert.ToInt32(dizayn76), drawFormat);
                            e.Graphics.DrawString(adres1, adresharf, siyah, Convert.ToInt32(dizayn75), Convert.ToInt32(dizayn76), drawFormat);
                            e.Graphics.DrawString(adres2, adresharf, siyah, Convert.ToInt32(dizayn75), Convert.ToInt32(dizayn76) + z1, drawFormat);
                            e.Graphics.DrawString(adres3, adresharf, siyah, Convert.ToInt32(dizayn75), Convert.ToInt32(dizayn76) + z2, drawFormat);
                            e.Graphics.DrawString(dizayn79 + " " + tel1, font, siyah, Convert.ToInt32(dizayn80), Convert.ToInt32(dizayn81), drawFormat); ;
                            //}

                            //////////////e.Graphics.DrawString(dizayn79 + " " + tel2, font, siyah, Convert.ToInt32(dizayn80), Convert.ToInt32(dizayn81)+3, drawFormat); ;
                            y = y + 5;
                        }

                    #endregion

                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmd27 = new SqlCommand("update sip_detay_tbl set sip_detay_alt_adisyon='1' " +
                        "where sip_detay_adisyon_no=@1", sqlCon);
                        mycmd27.Parameters.Clear();
                        mycmd27.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataAdapter myadpt27 = new SqlDataAdapter(mycmd27);
                        this.Close();

                    }
                }
            }
            #endregion

        }

        private void btnKlavye_Click(object sender, EventArgs e)
        {
            //Sabitler.ProgramCalissinmi2("osk");
            //if (Sabitler.ProgramCalissinmi2("osk") == true)
            //{
        //        System.Diagnostics.Process.Start("C:\\WINDOWS\\system32\\osk.exe");
            //}
              Sabitler.StartOSK();
         //   System.Diagnostics.Process.Start(Application.StartupPath + "\\osk.exe");
            //System.Diagnostics.Process.Start("osk.exe");
        }

        private void btnSehirEkle_Click(object sender, EventArgs e)
        {
            frmDegerTanimlama.tbl = sehirTbl;//Convert.ToInt32(textBox2.Text);
            Ekle("3");
            //frmCariKartIslemleri_Load(sender,e);
            string eshr_id = "";
            try
            {
                eshr_id = cmbSehir.SelectedValue.ToString();
            }
            catch { }
            sehirYukle();
        }
        private void Ekle(string alan_no)
        {
            frmDegerTanimlama.arg1 = Convert.ToInt32(alan_no);
            frmDegerTanimlama.arg2 = 0;
            adapte.SelectCommand = sqlCom;
            frmDegerTanimlama.myadapte = adapte;
            frmDegerTanimlama.zorunlu = false;
            sqlCom.Parameters.Clear();
            sqlCom.CommandText = "select tnm_alt_id,tnm_alt_tanim_id,arg1,tnm_alt_durum from tbl_tanim_alt where tnm_alt_tanim_id='" + alan_no + "'";
            frmDegerTanimlama.komut = sqlCom;

            frmDegerTanimlama gr = new frmDegerTanimlama();
            gr.ShowDialog();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            cr_krt_tbl.Clear();
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select cr_krt_id,cr_krt_unvan,cr_krt_faturaadres1,cr_krt_faturaadres2,cr_krt_faturaadres3,cr_krt_telefonno1,cr_krt_kart_no,cr_krt_adisyon_iskonto,cr_krt_faturavergidaire,cr_krt_faturavergino,cr_krt_fatura_shr_id from cr_krt_tbl where cr_krt_tur<'4' and cr_krt_durum='1'";//and cr_krt_kart_no='0'
            sqlAdp.Fill(cr_krt_tbl);
            bilgiDoldur();
            temizle();
            
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Text;
using System.Runtime.InteropServices;
using System.Threading;
using System.Text.RegularExpressions;
using System.Data.SqlClient;

namespace RESISFRONT
{
    public partial class frmCard : Form
    {
        public frmCard()
        {
            InitializeComponent();
        }

        private void frmCard_Load(object sender, EventArgs e)
        {
            CihazBul();
        }
        private bool Opened = false;
        private void CihazKapat()
        {
            if (Opened == true) // Baðlý ise
            {
                MFProgClass.CloseDevice();
                Opened = false;
                //Show_Message("Cihaz kapatýldý.");
            }
        }
        public string index = "";
        private void CihazBul()
        {
            // Sisteme takýlý olan cihazlarý bulur.

            Devices Dvcs = MFProgClass.LoadDevices();

            //Close_Device_Click(null, null); // Cihaz açýk ise kapatýr.
            CihazKapat();
            if (Dvcs.Count() > 0)
            {
                for (int i = 0; i < Dvcs.Count(); i++)
                {
                    //Show_Message("Index          : " + Global.Dec16ToHex(Dvcs[i].Index));
                    //Show_Message("Vendor_ID      : " + Global.Dec16ToHex(Dvcs[i].Vendor_ID));
                    //Show_Message("Product_ID     : " + Global.Dec16ToHex(Dvcs[i].Product_ID));
                    //Show_Message("Version_Number : " + Global.Dec16ToHex(Dvcs[i].Version_Number));
                    //Show_Message("Vendor_Name    : " + Encoding.Default.GetString(Global.ToBytes(Dvcs[i].Vendor_Name)));
                    //Show_Message("Product_Name   : " + Dvcs[i].Product_Name);
                    //Show_Message("Serial_Number  : " + Dvcs[i].Serial_Number);
                    //Show_Message("--------------------------------------------------------------------");
                    index = Global.Dec16ToHex(Dvcs[i].Index);
                }
            }
            else
            {
                MessageBox.Show("Cihaz bulunamadý!");
            }
            CihazAc(index);
        }

        private void CihazAc(string Index)
        {
            try
            {
                // Cihaz ile çalýþabilmek için aç.
                uint sayi = Convert.ToUInt16(Index);
                if (Opened == false) // Baðlý deðil ise
                {
                    Opened = MFProgClass.OpenDevice(sayi); // Buradaki 0 rakamý sisteme takýlý ilk cihazý gösterir. Dolayýsý ile sen Load_Devices_Click() ile cihazlarý bulup bir listeye at ve oradan seçilen cihazýn sýrasýný buraya parametre olarak geç.
                    if (Opened == true)
                    {
                        //Show_Message("Cihaz ile baðlantý kuruldu.");
                    }
                    else
                    {
                        //Show_Message("Cihaz ile baðlantý kurulamadý!");
                    }
                }
            }
            catch { }
        }

        private void KartOku()
        {
            // Karttan bir blok veri okur.

            UInt64 Card_Id;
            
                CihazAc(index); // Cihaz kapalý ise açar.
          
            //CihazAc(index); // Cihaz kapalý ise açar.

            Card_Id = MFProgClass.Read_Card_Id();

            if (Card_Id > 0) // Kart Id okunmuþ ise
            {
                lblCardId.Text = Card_Id.ToString("X" + 16.ToString());

                int Size;
                IntPtr Block_Data = IntPtr.Zero;

                //CihazAc(index); // Cihaz kapalý ise açar.

                if (MFProgClass.ReadBlock(1, ref Block_Data, out Size) == true) // 1.ci bloðu oku.
                {
                    unsafe
                    {
                        //txtKartBakiye.Text =Global.ToHex(Global.ToBytes((byte*)Block_Data, Size)).ToString();
                        string bakiye = GetString(Global.ToBytes((byte*)Block_Data, Size));
                        txtKartBakiye.Text = Regex.Replace(bakiye, @"[^0-9,\.]+$", string.Empty);
                        //txtKartBakiye.Text = Regex.Replace(bakiye, @"^-*[0-9,\.]+$", string.Empty);
                        CariBilgileriAl();
                    }
                }
                else
                    MessageBox.Show("Blok yüklenemedi!");
            }
            else
            {
                MessageBox.Show("Kart okunamadý!");
                lblCardId.Text = "";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (lblCardId.Text=="")
            {
                KartOku(); 
            }
            else
            {
                if(odemetutar=="")
                {
                    odemetutar="0";
                }
                if (Convert.ToDouble(odemetutar)>0)
	            {
		               DialogResult sonuc = MessageBox.Show("Hali Hazýrda Okutulmuþ Bir Kart Bulunmaktadýr. Yeni Okutulan Kart ile Devam Ederseniz Hesap Ýþlemi Yeni Kart Carisine Aktarýlacaktýr. Devam Etmek Ýstiyor Musunuz?", Dil.MetinCevir("ONAY"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                       if (sonuc == DialogResult.Yes)
                       {
                            KartOku();
                       }
	            }
                else
	            {
                       KartOku();
	            }
              
            }
        }

        private void lblCardId_TextChanged(object sender, EventArgs e)
        {
            CariBilgileriAl();
        }

        private void CariBilgileriAl()
        {
            if (lblCardId.Text != "")
            {
                DataTable dtCari = new DataTable();
                Veritabani.ExecuteDataTable("select * from cr_krt_tbl where cr_krt_kart_no='" + lblCardId.Text + "'",dtCari);
                //Veritabani.ExecuteDataTable("select * from cr_krt_tbl where cr_krt_kod='1'",dtCari);
                if (dtCari.Rows.Count > 0)
                {
                    try
                    {
                        DataTable tutar = new DataTable();
                        Veritabani.ExecuteDataTable("select cr_krt_id,abs(sum(case cr_bky_durum when 'B' then cr_bky_tutar*kr_tmp_deger else 0 end)-sum(case cr_bky_durum when 'A' then cr_bky_tutar*kr_tmp_deger else 0 end)) as bakiye," +
                        " case when sum(case cr_bky_durum when 'B' then cr_bky_tutar*kr_tmp_deger else 0 end) >sum(case cr_bky_durum when 'A' then cr_bky_tutar*kr_tmp_deger else 0 end) then 'B'" +
                        " when sum(case cr_bky_durum when 'B' then cr_bky_tutar*kr_tmp_deger else 0 end) < sum(case cr_bky_durum when 'A' then cr_bky_tutar*kr_tmp_deger else 0 end) then 'A'" +
                        " else '' end as durum from cr_krt_tbl inner join cr_bky_tbl on cr_krt_id=cr_bky_cr_krt_id left join kr_tmp_tbl on kr_tmp_fyt_brm_id=cr_bky_fyt_brm_id" +
                        " and kr_tmp_kllnc_id='"+frmAnaForm.kullaniciId+"'"+
                        " where cr_krt_id='" + dtCari.Rows[0]["cr_krt_id"] + "'" +
                        //" where cr_krt_id='6128'" +
                        " group by cr_krt_id,cr_krt_kod,cr_krt_unvan,cr_krt_tur,cr_krt_iskonto, cr_krt_satis_gorevli_id,cr_krt_mhsb_kod", tutar);
                        if (tutar.Rows[0]["durum"] == "")
                        {
                            txtMusteriBakiye.Text = "0";
                        }
                        else
                        {
                            if (tutar.Rows[0]["durum"].ToString() == "A")
                            {
                                txtMusteriBakiye.Text = baglanti.ParaVer(tutar.Rows[0]["bakiye"].ToString());
                            }
                            else
                            {
                                txtMusteriBakiye.Text = "-" + baglanti.ParaVer(tutar.Rows[0]["bakiye"].ToString());
                            }
                        }
                    }
                    catch 
                    {
                        txtMusteriBakiye.Text = "0";
                    }
                    txtMusTeriBilgi.Text = dtCari.Rows[0]["cr_krt_unvan"].ToString();
                    lblMusteriID.Text = dtCari.Rows[0]["cr_krt_id"].ToString();
                }
                else
                {
                    txtMusTeriBilgi.Text ="";
                    lblMusteriID.Text = "";
                    txtKartBakiye.Text = "";
                    txtMusteriBakiye.Text = "";
                    btnCariAta.Visible = true;
                  
                }
            }
        }
        private void KartaBakiyeAktar(string crID,string miktar)
        {
            //string crBakiye= Veritabani.ExecuteScalar("select abs(sum(case cr_bky_durum when 'B' then cr_bky_tutar*kr_tmp_deger else 0 end)-sum(case cr_bky_durum when 'A' then cr_bky_tutar*kr_tmp_deger else 0 end)) as bakiye," +
            //        " case when sum(case cr_bky_durum when 'B' then cr_bky_tutar*kr_tmp_deger else 0 end) >sum(case cr_bky_durum when 'A' then cr_bky_tutar*kr_tmp_deger else 0 end) then 'B'" +
            //        " when sum(case cr_bky_durum when 'B' then cr_bky_tutar*kr_tmp_deger else 0 end) < sum(case cr_bky_durum when 'A' then cr_bky_tutar*kr_tmp_deger else 0 end) then 'A'" +
            //        " else '' end as durum from cr_krt_tbl inner join cr_bky_tbl on cr_krt_id=cr_bky_cr_krt_id left join kr_tmp_tbl on kr_tmp_fyt_brm_id=cr_bky_fyt_brm_id" +
            //        " where cr_krt_id='" + crID + "'" +
            //        " group by cr_krt_id,cr_krt_kod,cr_krt_unvan,cr_krt_tur,cr_krt_iskonto, cr_krt_satis_gorevli_id,cr_krt_mhsb_kod").ToString();
            byte[] Block_Data = new byte[16];
            Block_Data = GetBytes(miktar);
            CihazAc(index); // Cihaz kapalý ise açar.
            if (MFProgClass.WriteBlock(1, Block_Data) == true) // 1.ci bloða yaz. 

                KartOku(); // Yazýlan 1.ci bloðu oku.
            else
                MessageBox.Show("Blok yazýlamadý!");
            //byte[] Block_Data = new byte[16];

            //CihazAc(index); // Cihaz kapalý ise açar.

            ////for (byte i = 0; i < 16; i++) // 0x00~0x0F  arasýndaki verileri blok verisine yaz.
            ////    Block_Data[i] = i;
            //char[] a = crBakiye.ToCharArray();// (0, crBakiye.Length);
            //if (MFProgClass.WriteBlock(1,Block_Data) == true) // 1.ci bloða yaz. 

            //    KartOku(); // Yazýlan 1.ci bloðu oku.
            //else
            //    MessageBox.Show("Blok yazýlamadý!");

        }

        private void btnCariAta_Click(object sender, EventArgs e)
        {
            frmMusteriSec frm = new frmMusteriSec();
            frm.ShowDialog();
            if (frm.DialogResult == DialogResult.OK)
            {
                string crBakiye = "";
                //string crBakiye = Veritabani.ExecuteScalar("select cr_krt_id,abs(sum(case cr_bky_durum when 'B' then cr_bky_tutar*kr_tmp_deger else 0 end)-sum(case cr_bky_durum when 'A' then cr_bky_tutar*kr_tmp_deger else 0 end)) as bakiye," +
                //    " case when sum(case cr_bky_durum when 'B' then cr_bky_tutar*kr_tmp_deger else 0 end) >sum(case cr_bky_durum when 'A' then cr_bky_tutar*kr_tmp_deger else 0 end) then 'B'" +
                //    " when sum(case cr_bky_durum when 'B' then cr_bky_tutar*kr_tmp_deger else 0 end) < sum(case cr_bky_durum when 'A' then cr_bky_tutar*kr_tmp_deger else 0 end) then 'A'" +
                //    " else '' end as durum from cr_krt_tbl inner join cr_bky_tbl on cr_krt_id=cr_bky_cr_krt_id left join kr_tmp_tbl on kr_tmp_fyt_brm_id=cr_bky_fyt_brm_id" +
                //    " where cr_krt_id='" + frmMusteriSec.secilenMusteriId + "'" +
                //    " group by cr_krt_id,cr_krt_kod,cr_krt_unvan,cr_krt_tur,cr_krt_iskonto, cr_krt_satis_gorevli_id,cr_krt_mhsb_kod").ToString();
                DataTable tutar = new DataTable();
                Veritabani.ExecuteDataTable("select cr_krt_id,abs(sum(case cr_bky_durum when 'B' then cr_bky_tutar*kr_tmp_deger else 0 end)-sum(case cr_bky_durum when 'A' then cr_bky_tutar*kr_tmp_deger else 0 end)) as bakiye," +
                " case when sum(case cr_bky_durum when 'B' then cr_bky_tutar*kr_tmp_deger else 0 end) >sum(case cr_bky_durum when 'A' then cr_bky_tutar*kr_tmp_deger else 0 end) then 'B'" +
                " when sum(case cr_bky_durum when 'B' then cr_bky_tutar*kr_tmp_deger else 0 end) < sum(case cr_bky_durum when 'A' then cr_bky_tutar*kr_tmp_deger else 0 end) then 'A'" +
                " else '' end as durum from cr_krt_tbl inner join cr_bky_tbl on cr_krt_id=cr_bky_cr_krt_id left join kr_tmp_tbl on kr_tmp_fyt_brm_id=cr_bky_fyt_brm_id" +
                 " and kr_tmp_kllnc_id='" + frmAnaForm.kullaniciId + "'" +
                " where cr_krt_id='" + frmMusteriSec.secilenMusteriId + "'" +
                " group by cr_krt_id,cr_krt_kod,cr_krt_unvan,cr_krt_tur,cr_krt_iskonto, cr_krt_satis_gorevli_id,cr_krt_mhsb_kod", tutar);
                if (tutar.Rows[0]["durum"] == "")
                {
                    crBakiye = "0";
                }
                else
                {
                    if (tutar.Rows[0]["durum"].ToString() == "A")
                    {
                        crBakiye = baglanti.ParaVer(tutar.Rows[0]["bakiye"].ToString());
                    }
                    else
                    {
                        crBakiye = "-" + baglanti.ParaVer(tutar.Rows[0]["bakiye"].ToString());
                    }
                }
                if (Convert.ToDouble(crBakiye) < 0)
                {
                    MessageBox.Show("Cariye Ait Bakiye 0 Altýnda Olduðu için Yükleme Yapýlamaz. Lütfen Arka Yüzden Tahsilat Yapýnýz.");
                }
                else
                {
                    Veritabani.ExecuteNonQuery("update cr_krt_tbl set cr_krt_kart_no='" + lblCardId.Text + "' where cr_krt_id='" + frmMusteriSec.secilenMusteriId + "'");
                    KartaBakiyeAktar(frmMusteriSec.secilenMusteriId, crBakiye);
                }
            }
            btnCariAta.Visible = false;
        }

        static byte[] GetBytes(string str)
        {
            //if (str.Length < 16)
            //{
            //    //int sayi = 16 - str.Length;


            //    //string OnEk = "";
            //    //for (int i = 0; i < sayi; i++)
            //    //{
            //    //    OnEk = 0 + OnEk;
            //    //}
            //    //str = str + OnEk;
            //    str = str + " ";
            //}
            byte[] bytes = new byte[str.Length * sizeof(char)];
            System.Buffer.BlockCopy(str.ToCharArray(), 0, bytes, 0, bytes.Length);
            
            return bytes;
        }
        static string GetString(byte[] bytes)
        {
            char[] chars = new char[bytes.Length / sizeof(char)];
            System.Buffer.BlockCopy(bytes, 0, chars, 0, bytes.Length);
            return new string(chars);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(txtBakiye.Text) <= Convert.ToDouble(txtMusteriBakiye.Text))
            {
                MessageBox.Show("Yüklenecek Bakiye Sistem Bakiyesinden Yüksek Olmalýdýr.");
                return;
                txtBakiye.Focus();
            }
            else
            {
                lblFark.Text = Convert.ToString(Convert.ToDouble(txtBakiye.Text) - Convert.ToDouble(txtMusteriBakiye.Text));
                byte[] Block_Data = new byte[16];

                CihazAc(index); // Cihaz kapalý ise açar.
                //for (byte r = 0; r<txtBakiye.Text.Length; r++)
                //{
                //    Block_Data[r]=txtBakiye.Text
                //}
                //for (byte i = 0; i < 16; i++) // 0x00~0x0F  arasýndaki verileri blok verisine yaz.
                //    Block_Data[i] = i;
                Block_Data = GetBytes(txtBakiye.Text);
                if (MFProgClass.WriteBlock(1, Block_Data) == true) // 1.ci bloða yaz. 
                {
                    KartOku(); // Yazýlan 1.ci bloðu oku.
                    CariBakiyeGuncelle((Convert.ToDouble(txtBakiye.Text) - Convert.ToDouble(txtMusteriBakiye.Text)).ToString());
                    //CariKartYüklemesi((Convert.ToDouble(txtBakiye.Text) - Convert.ToDouble(txtMusteriBakiye.Text)).ToString());
                    CariBilgileriAl();
                    printDocument1.PrinterSettings.PrinterName = frmAnaForm.ads1;//"ADS1";
                    printDocument1.Print();

                    printDocument1.PrinterSettings.PrinterName = frmAnaForm.ads1;//"ADS1";
                    printDocument1.Print();
                }
                else
                    MessageBox.Show("Blok yazýlamadý!");
                txtBakiye.Text = "";
            }
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            txtBakiye.Text += "1";
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            txtBakiye.Text += "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            txtBakiye.Text += "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            txtBakiye.Text += "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            txtBakiye.Text += "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            txtBakiye.Text += "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            txtBakiye.Text += "7";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            txtBakiye.Text += "8";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            txtBakiye.Text += "9";
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            txtBakiye.Text += "0";
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            txtBakiye.Text = "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (txtBakiye.Text.Contains("."))
            {

            }
            else
            {
                txtBakiye.Text += ".";
            }
        }
        public static string odemetutar = "";
        
        private void button2_Click(object sender, EventArgs e)
        {
            if (odemetutar=="")
            {
                odemetutar = "0";
            }
            if (Convert.ToDouble(odemetutar)>0)
            {
                frmHesapKapat.Kartkapama = true;
                //odemetutar = "20";
                //txtKartBakiye.Text = "20";
                //txtMusteriBakiye.Text = "20";
                if (Convert.ToDouble(odemetutar) > Convert.ToDouble(txtKartBakiye.Text))
                {
                    MessageBox.Show("Kart Bakiyesi Yetersizdir.");
                    return;
                }
                if (Convert.ToDouble(txtKartBakiye.Text) != Convert.ToDouble(txtMusteriBakiye.Text))
                {
                    MessageBox.Show("Kart Bakiyesi ile Sistemde Görüntülenen Bakiye Tutmamaktadýr.");
                    return;
                }
                frmHesapKapat.secilenMusteriAd = txtMusTeriBilgi.Text;
                frmHesapKapat.secilenMusteriId = lblMusteriID.Text;

                double islembakiyesi = Convert.ToDouble(txtKartBakiye.Text) - Convert.ToDouble(odemetutar);
                KartaBakiyeAktar(lblMusteriID.Text, islembakiyesi.ToString());
                //CariBakiyeGuncelle(islembakiyesi.ToString());
                this.Close();
            }
            else
            {
                MessageBox.Show("Ödeme Alýnacak Ýþlem Bulunmamaktadýr.");
                return;
            }

            
        }

        private void CariKartYüklemesi(string Bakiyesi)
        {
            string kasaId = Veritabani.ExecuteScalar("select kasa_tnm_id from kasa_tnm_tbl where kasa_tnm_satis_kasa='1' and kasa_tnm_durum='1'").ToString();

            string nakit_id = "";
            SqlConnection mycon = new SqlConnection();
            mycon.ConnectionString = baglanti.adres2();
            SqlCommand mycmd = new SqlCommand();
            mycmd.Connection = mycon;
            //myDrEvrakAyni.Close();
            mycon.Close();
            mycon.Open();
            SqlTransaction tr = mycon.BeginTransaction();
            mycmd.Transaction = tr;
            try
            {
                #region nakit tahsilat tbl ye ekle
                //mycon.Close();
                //mycon.Open();
                mycmd.Parameters.Clear();
                mycmd.CommandText = "INSERT INTO nkt_thslt_tbl (nkt_thslt_tarih,nkt_thslt_saat,nkt_thslt_evrak_no,nkt_thslt_kasa_id,nkt_thslt_cari_id,nkt_thslt_fatura_id,nkt_thslt_tutar,nkt_thslt_fyt_brm_id,nkt_thslt_ozel_kod_id,nkt_thslt_aciklama,nkt_thslt_kllnc_id,nkt_thslt_tur,nkt_thslt_ayrinti_id) VALUES (@nkt_thslt_tarih,@nkt_thslt_saat,@nkt_thslt_evrak_no,@nkt_thslt_kasa_id,@nkt_thslt_cari_id,@nkt_thslt_fatura_id,@nkt_thslt_tutar,@nkt_thslt_fyt_brm_id,@nkt_thslt_ozel_kod_id,@nkt_thslt_aciklama,@nkt_thslt_kllnc_id,@nkt_thslt_tur,@nkt_thslt_ayrinti_id)";
                mycmd.Parameters.Add("@nkt_thslt_tarih", SqlDbType.DateTime).Value = DateTime.Now.ToString("yyyy-MM-dd");
                mycmd.Parameters.Add("@nkt_thslt_saat", SqlDbType.VarChar).Value = DateTime.Now.ToString("HH:mm:ss");
                mycmd.Parameters.Add("@nkt_thslt_evrak_no", SqlDbType.VarChar).Value = "";
                mycmd.Parameters.Add("@nkt_thslt_kasa_id", SqlDbType.VarChar).Value = kasaId;
                mycmd.Parameters.Add("@nkt_thslt_cari_id", SqlDbType.VarChar).Value = lblMusteriID.Text;
                mycmd.Parameters.Add("@nkt_thslt_fatura_id", SqlDbType.VarChar).Value = '0';/////cmbFaturaNo.SelectedValue;
                mycmd.Parameters.Add("@nkt_thslt_tutar", SqlDbType.VarChar).Value =Bakiyesi.Replace(",", "");
                mycmd.Parameters.Add("@nkt_thslt_fyt_brm_id", SqlDbType.VarChar).Value = "1";
                mycmd.Parameters.Add("@nkt_thslt_ozel_kod_id", SqlDbType.VarChar).Value = "0";

                mycmd.Parameters.Add("@nkt_thslt_aciklama", SqlDbType.VarChar).Value = "Smart Kart Yüklemesi";
                //this.komutIslem.Parameters.Add("@nkt_thslt_durum",SqlDbType.VarChar).Value=nkt_thslt_durum.Text;
                //	mycmd.Parameters.Add("@nkt_thslt_kllnc_id",SqlDbType.VarChar).Value=nkt_thslt_kllnc_id.Text;
                mycmd.Parameters.Add("@nkt_thslt_kllnc_id", SqlDbType.VarChar).Value = frmAnaForm.kullaniciId;
                mycmd.Parameters.Add("@nkt_thslt_tur", SqlDbType.VarChar).Value = '1';
                mycmd.Parameters.Add("@nkt_thslt_ayrinti_id", SqlDbType.VarChar).Value = "0";
               
                //mycmd.Parameters.Add("@nkt_thslt_ayrinti_id", SqlDbType.VarChar).Value = 0;
                mycmd.ExecuteNonQuery();
                //mycon.Close();


                mycmd.Parameters.Clear();
                #endregion

                #region Nakit ödemeye ait id yi getir
                //mycon.Open();
                mycmd.CommandText = "select max(nkt_thslt_id) as buyuk_id from nkt_thslt_tbl where nkt_thslt_tur='1'";
                SqlDataReader myDrId = mycmd.ExecuteReader();
                if (myDrId.Read())
                {
                    nakit_id = myDrId["buyuk_id"].ToString();
                }
                myDrId.Close();
                //mycon.Close();
                mycmd.Parameters.Clear();
                #endregion

                #region cari bakiye tbl ye ekle
                //mycon.Open();
                mycmd.Parameters.Clear();
                mycmd.CommandText = "INSERT INTO cr_bky_tbl (cr_bky_tarih,cr_bky_tutar,cr_bky_durum,cr_bky_aciklama,cr_bky_cr_krt_id,cr_bky_islem_turu,cr_bky_islem_turu_id,cr_bky_saat,cr_bky_adisyon_no) VALUES (@cr_bky_tarih,@cr_bky_tutar,@cr_bky_durum,@cr_bky_aciklama,@cr_bky_cr_krt_id,@cr_bky_islem_turu,@cr_bky_islem_turu_id,@cr_bky_saat,@cr_bky_adisyon_no)";
                //cmbFiyatBirim.SelectedIndex = 0;
                //mycmd.Parameters.Add("@cr_bky_fyt_brm_id",SqlDbType.VarChar).Value=cmbFiyatBirim.SelectedValue;//fiyatBirim.Rows[0][0].ToString();
                mycmd.Parameters.Add("@cr_bky_fyt_brm_id", SqlDbType.VarChar).Value = "1";
                mycmd.Parameters.Add("@cr_bky_tarih", SqlDbType.VarChar).Value = DateTime.Now.ToString("yyyy-MM-dd");
                mycmd.Parameters.Add("@cr_bky_tutar", SqlDbType.VarChar).Value = Bakiyesi.Replace(",", "");
                mycmd.Parameters.Add("@cr_bky_durum", SqlDbType.VarChar).Value = "B";
                mycmd.Parameters.Add("@cr_bky_aciklama", SqlDbType.VarChar).Value = "Smart Kart Yüklemesi";
                mycmd.Parameters.Add("@cr_bky_cr_krt_id", SqlDbType.VarChar).Value = lblMusteriID.Text;
                mycmd.Parameters.Add("@cr_bky_islem_turu", SqlDbType.VarChar).Value = "Nakit Ödeme";
                mycmd.Parameters.Add("@cr_bky_islem_turu_id", SqlDbType.VarChar).Value = "";
                mycmd.Parameters.Add("@cr_bky_saat", SqlDbType.VarChar).Value = DateTime.Now.ToString("HH:mm:ss");
                mycmd.Parameters.Add("@cr_bky_adisyon_no", SqlDbType.VarChar).Value = "";
                mycmd.ExecuteNonQuery();
                //mycon.Close();
                mycmd.Parameters.Clear();

                #endregion

                #region kasa hareket tbl ye ekle
                //mycon.Open();
                mycmd.CommandText = "INSERT INTO kasa_hrkt_tbl (kasa_hrkt_fyt_brm_id,kasa_hrkt_kasa_tanim_id,kasa_hrkt_tarih,kasa_hrkt_tutar,kasa_hrkt_islem_turu,kasa_hrkt_islem_turu_id,kasa_hrkt_durum,kasa_hrkt_aciklama,kasa_hrkt_cari_id,kasa_hrkt_saat) VALUES (@kasa_hrkt_fyt_brm_id,@kasa_hrkt_kasa_tanim_id,@kasa_hrkt_tarih,@kasa_hrkt_tutar,@kasa_hrkt_islem_turu,@kasa_hrkt_islem_turu_id,@kasa_hrkt_durum,@kasa_hrkt_aciklama,@kasa_hrkt_cari_id,@kasa_hrkt_saat)";
                //.SelectedIndex = 0;
                //stricmbFiyatBirimng deneme = fiyatBirim.Rows[0][0].ToString();
                mycmd.Parameters.Add("@kasa_hrkt_fyt_brm_id", SqlDbType.VarChar).Value = "1";
                //mycmd.Parameters.Add("@kasa_hrkt_fyt_brm_id",SqlDbType.VarChar).Value=cmbFiyatBirim.SelectedValue;
                mycmd.Parameters.Add("@kasa_hrkt_kasa_tanim_id", SqlDbType.VarChar).Value = kasaId;
                mycmd.Parameters.Add("@kasa_hrkt_tarih", SqlDbType.VarChar).Value = DateTime.Now.ToString("yyyy-MM-dd");
                mycmd.Parameters.Add("@kasa_hrkt_tutar", SqlDbType.VarChar).Value =Bakiyesi.ToString().Replace(",", "");
                mycmd.Parameters.Add("@kasa_hrkt_islem_turu", SqlDbType.VarChar).Value = "Nakit Ödeme";
                mycmd.Parameters.Add("@kasa_hrkt_islem_turu_id", SqlDbType.VarChar).Value = "0";
                mycmd.Parameters.Add("@kasa_hrkt_durum", SqlDbType.VarChar).Value = "A";
                mycmd.Parameters.Add("@kasa_hrkt_aciklama", SqlDbType.VarChar).Value = "Smart Kart Yüklemesi";
                mycmd.Parameters.Add("@kasa_hrkt_cari_id", SqlDbType.VarChar).Value = lblMusteriID.Text;
                mycmd.Parameters.Add("@kasa_hrkt_saat", SqlDbType.VarChar).Value = DateTime.Now.ToString("HH:mm:ss");

                mycmd.ExecuteNonQuery();
                //mycon.Close();
                mycmd.Parameters.Clear();
                tr.Commit();

                #endregion


            }
            catch (Exception ex)
            {
                Console.WriteLine("Commit Exception Type: {0}", ex.GetType());
                Console.WriteLine("  Message: {0}", ex.Message);

                // Attempt to roll back the transaction.
                try
                {
                    tr.Rollback();
                }
                catch (Exception ex2)
                {
                    // This catch block will handle any errors that may have occurred
                    // on the server that would cause the rollback to fail, such as
                    // a closed connection.
                    Console.WriteLine("Rollback Exception Type: {0}", ex2.GetType());
                    Console.WriteLine("  Message: {0}", ex2.Message);
                }

            }


            finally
            {
                if (mycon.State != ConnectionState.Closed)
                    mycon.Close();
            }
                        
        }

        private void CariBakiyeGuncelle(string Bakiyesi)
        {
            string kasaId = Veritabani.ExecuteScalar("select kasa_tnm_id from kasa_tnm_tbl where kasa_tnm_satis_kasa='1' and kasa_tnm_durum='1'").ToString();
            
            string ust_id = "";
            SqlConnection baglantiMuhasebe = new SqlConnection();
            baglantiMuhasebe.ConnectionString = baglanti.adres2();
            SqlCommand komutIslem = new SqlCommand();
            komutIslem.Connection = baglantiMuhasebe;
            //myDrEvrakAyni.Close();
            baglantiMuhasebe.Close();
            baglantiMuhasebe.Open();
            SqlTransaction tr = baglantiMuhasebe.BeginTransaction();
            komutIslem.Transaction = tr;
            try
            {
                #region Ýnsert cümlersi
                komutIslem.Parameters.Clear();
                komutIslem.CommandText = "INSERT INTO nkt_thslt_tbl (nkt_thslt_tarih,nkt_thslt_saat,nkt_thslt_evrak_no,nkt_thslt_kasa_id,nkt_thslt_cari_id,nkt_thslt_fatura_id,nkt_thslt_tutar,nkt_thslt_fyt_brm_id,nkt_thslt_ozel_kod_id,nkt_thslt_aciklama,nkt_thslt_kllnc_id) VALUES (@nkt_thslt_tarih,@nkt_thslt_saat,@nkt_thslt_evrak_no,@nkt_thslt_kasa_id,@nkt_thslt_cari_id,@nkt_thslt_fatura_id,@nkt_thslt_tutar,@nkt_thslt_fyt_brm_id,@nkt_thslt_ozel_kod_id,@nkt_thslt_aciklama,@nkt_thslt_kllnc_id)";
                komutIslem.Parameters.Add("@nkt_thslt_tarih", SqlDbType.DateTime).Value = DateTime.Now.ToString("yyyy-MM-dd");
                komutIslem.Parameters.Add("@nkt_thslt_saat", SqlDbType.VarChar).Value = DateTime.Now.ToString("hh:mm:ss");
                komutIslem.Parameters.Add("@nkt_thslt_evrak_no", SqlDbType.VarChar).Value = "";
                komutIslem.Parameters.Add("@nkt_thslt_kasa_id", SqlDbType.VarChar).Value = kasaId;//////nkt_thslt_kasa_id.SelectedValue;
                ////////////komutIslem.Parameters.Add("@nkt_thslt_cari_id",SqlDbType.VarChar).Value=nkt_thslt_cari_id.SelectedValue;
                komutIslem.Parameters.Add("@nkt_thslt_cari_id", SqlDbType.VarChar).Value = lblMusteriID.Text;
                komutIslem.Parameters.Add("@nkt_thslt_fatura_id", SqlDbType.VarChar).Value = '0';//////nkt_thslt_fatura_id.SelectedValue;
                komutIslem.Parameters.Add("@nkt_thslt_tutar", SqlDbType.VarChar).Value = Bakiyesi.Replace(",", "");
                komutIslem.Parameters.Add("@nkt_thslt_fyt_brm_id", SqlDbType.VarChar).Value = "1";
                string ozelKodId = "0";
               
                komutIslem.Parameters.Add("@nkt_thslt_ozel_kod_id", SqlDbType.VarChar).Value = ozelKodId;
                komutIslem.Parameters.Add("@nkt_thslt_aciklama", SqlDbType.VarChar).Value = "Smart Kart Bakiye Yüklemesi";
                //komutIslem.Parameters.Add("@nkt_thslt_durum",SqlDbType.VarChar).Value=nkt_thslt_durum.Text;
                komutIslem.Parameters.Add("@nkt_thslt_kllnc_id", SqlDbType.VarChar).Value = frmAnaForm.kullaniciId;
                //baglantiMuhasebe.Open();
                komutIslem.ExecuteNonQuery();
                //baglantiMuhasebe.Close();
                #endregion

                #region son ekleme idsini bul ust_id de sakla
                komutIslem.Parameters.Clear();
                SqlDataReader drdr;
                //komutIslem.CommandText = "select last_insert_id() as a";
                komutIslem.CommandText = "select nkt_thslt_id as a from nkt_thslt_tbl order by nkt_thslt_id desc";
                //komutIslem.CommandText = "SELECT @@IDENTITY as a";
                //baglantiMuhasebe.Close();
                //baglantiMuhasebe.Open();
                drdr = komutIslem.ExecuteReader();
                if (drdr.Read())
                {
                    ust_id = drdr["a"].ToString();
                }
                drdr.Close();
                
                #endregion
                //Cari Bakitye Tablosuna kayýt
                #region cari bakiyeye ekle
                CariBorclandir2(DateTime.Now.ToString("yyyy-MM-dd"), Bakiyesi.Replace(",", ""), lblMusteriID.Text, DateTime.Now.ToString("hh:mm:ss"), "Nakit Tahsilat", ust_id, "", "A", "Smart Kart Bakiye Yüklemesi");

                

                #endregion
                //Kasa Hareket Tablosuna Kayýt
                #region KASA HAREKETLERÝNE EKLE
                komutIslem.CommandText = "INSERT INTO kasa_hrkt_tbl (kasa_hrkt_fyt_brm_id,kasa_hrkt_kasa_tanim_id,kasa_hrkt_tarih,kasa_hrkt_tutar,kasa_hrkt_islem_turu,kasa_hrkt_islem_turu_id,kasa_hrkt_durum,kasa_hrkt_aciklama,kasa_hrkt_cari_id,kasa_hrkt_saat) VALUES (@kasa_hrkt_fyt_brm_id,@kasa_hrkt_kasa_tanim_id,@kasa_hrkt_tarih,@kasa_hrkt_tutar,@kasa_hrkt_islem_turu,@kasa_hrkt_islem_turu_id,@kasa_hrkt_durum,@kasa_hrkt_aciklama,@kasa_hrkt_cari_id,@kasa_hrkt_saat)";
                komutIslem.Parameters.Add("@kasa_hrkt_fyt_brm_id", SqlDbType.VarChar).Value = "1";
                komutIslem.Parameters.Add("@kasa_hrkt_kasa_tanim_id", SqlDbType.VarChar).Value = kasaId;//////nkt_thslt_kasa_id.SelectedValue;
                komutIslem.Parameters.Add("@kasa_hrkt_tarih", SqlDbType.VarChar).Value = DateTime.Now.ToString("yyyy-MM-dd");
                komutIslem.Parameters.Add("@kasa_hrkt_tutar", SqlDbType.VarChar).Value = Bakiyesi.Replace(",", "");
                komutIslem.Parameters.Add("@kasa_hrkt_islem_turu", SqlDbType.VarChar).Value = "Nakit Tahsilat";
                komutIslem.Parameters.Add("@kasa_hrkt_islem_turu_id", SqlDbType.VarChar).Value = ust_id;
                komutIslem.Parameters.Add("@kasa_hrkt_durum", SqlDbType.VarChar).Value = "B";
                komutIslem.Parameters.Add("@kasa_hrkt_aciklama", SqlDbType.VarChar).Value = "Smart Kart Bakiye Yüklemesi";
                
                komutIslem.Parameters.Add("@kasa_hrkt_cari_id", SqlDbType.VarChar).Value = lblMusteriID.Text;
                komutIslem.Parameters.Add("@kasa_hrkt_saat", SqlDbType.VarChar).Value = DateTime.Now.ToString("hh:mm:ss");
           
                komutIslem.ExecuteNonQuery();
                komutIslem.Parameters.Clear();
                
                tr.Commit();
                #endregion
            }
            catch (Exception ex)
            {
            //    Console.WriteLine("Commit Exception Type: {0}", ex.GetType());
            //    Console.WriteLine("  Message: {0}", ex.Message);

                // Attempt to roll back the transaction.
                try
                {
                    tr.Rollback();
                }
                catch (Exception ex2)
                {
                    // This catch block will handle any errors that may have occurred
                    // on the server that would cause the rollback to fail, such as
                    // a closed connection.
                    //Console.WriteLine("Rollback Exception Type: {0}", ex2.GetType());
                    //Console.WriteLine("  Message: {0}", ex2.Message);
                }

            }
            finally
            {
                if (baglantiMuhasebe.State != ConnectionState.Open)
                    baglantiMuhasebe.Close();
            }
        }
        private static void CariBorclandir2(string tarih, string tutar, string cr_krt_id, string saat, string islemTuru, string islemTuruId, string adisyonNo, string durumm, string acikm)
        {
            SqlConnection sqlCon = new SqlConnection();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCon.ConnectionString = baglanti.adres2();
            sqlCmd.Connection = sqlCon;

            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "INSERT INTO cr_bky_tbl(cr_bky_tarih,cr_bky_tutar,cr_bky_cr_krt_id," +
                "cr_bky_saat,cr_bky_islem_turu,cr_bky_islem_turu_id,cr_bky_adisyon_no,cr_bky_durum,cr_bky_aciklama) " +
                "VALUES(@0,@1,@2,@3,@4,@5,@6,@7,@8)";
            sqlCmd.Parameters.Clear();
            sqlCmd.Parameters.Add("@0", SqlDbType.VarChar).Value = tarih;
            sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = tutar;
            sqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = cr_krt_id;
            sqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = saat;
            sqlCmd.Parameters.Add("@4", SqlDbType.VarChar).Value = islemTuru;
            sqlCmd.Parameters.Add("@5", SqlDbType.VarChar).Value = islemTuruId;
            sqlCmd.Parameters.Add("@6", SqlDbType.VarChar).Value = adisyonNo;
            sqlCmd.Parameters.Add("@7", SqlDbType.VarChar).Value = durumm;
            sqlCmd.Parameters.Add("@8", SqlDbType.VarChar).Value = acikm;
            if (sqlCmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show(Dil.MetinCevir("KAYIT_ISLEMI_GERCEKLESMEDI"), Dil.MetinCevir("HATA"));
            }
            sqlCon.Close();
        }
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            StringFormat drawFormat = new StringFormat();
            drawFormat.FormatFlags = StringFormatFlags.DisplayFormatControl;
            Font font = new Font("arial", 9);//Times New Roman-Arial
            Brush siyah;
            siyah = Brushes.Black;
            e.Graphics.DrawString("Müþteri Adý: "+txtMusTeriBilgi.Text, font, siyah, 5, 5);
            e.Graphics.DrawString("Yüklenen Tutar: "+lblFark.Text, font, siyah, 5, 20);
            e.Graphics.DrawString("Toplam Bakiye: "+txtKartBakiye.Text, font, siyah, 5, 35);
            e.Graphics.DrawString("Tarih Saat"+ DateTime.Now.ToString("dd:MM:yyyy hh:mm:ss"), font, siyah, 5, 50);
            
        }

    }
   

    public class Device
    {
        public UInt16 Index;
        public UInt16 Vendor_ID;
        public UInt16 Product_ID;
        public UInt16 Version_Number;
        public string Vendor_Name;
        public string Product_Name;
        public string Serial_Number;
    }

    public class Devices
    {
        public Devices()
        {
            Device_List = new List<Device>();
        }

        public Device this[int Index]
        {
            get { return Device_List[Index]; }
        }

        public Device Add()
        {
            Device_List.Add(new Device());
            return Device_List[Device_List.Count - 1];
        }

        public int Count()
        {
            return Device_List.Count;
        }

        public void Clear()
        {
            Device_List.Clear();
        }

        private UInt16 Get_Word(ref byte[] B)
        {
            UInt16 Result;

            if (B.Length > 1)
            {
                Result = (UInt16)Global.Veri_Sayisal(B, 0, 2);
                Global.DeleteBytes(ref B, 0, 2);
            }
            else
            {
                Result = 0;
                B = new byte[0];
            }

            return Result;
        }

        private string Get_String(ref byte[] B)
        {
            UInt16 Uz;
            string Result;

            Uz = Get_Word(ref B);
            if (Uz > 0)
            {
                Result = Global.ToString(Global.From(B, Uz));
                Global.DeleteBytes(ref B, 0, Uz);
            }
            else
            {
                Result = "";
            }

            return Result;
        }

        public void LoadDevices(byte[] Device_Data)
        {
            Clear();

            while (Device_Data.Length > 0)
            {
                Device Dvc = Add();
                Dvc.Index = Get_Word(ref Device_Data);
                Dvc.Vendor_ID = Get_Word(ref Device_Data);
                Dvc.Product_ID = Get_Word(ref Device_Data);
                Dvc.Version_Number = Get_Word(ref Device_Data);
                Dvc.Vendor_Name = Get_String(ref Device_Data);
                Dvc.Product_Name = Get_String(ref Device_Data);
                Dvc.Serial_Number = Get_String(ref Device_Data);
            }
        }

        private List<Device> Device_List;
    }

    public class MFProgClass
    {
        public static string Version()
        {
            UInt32 Ver = _Version();
            return ((Ver >> 24) & 0xFF).ToString() + '.' + ((Ver >> 16) & 0xFF).ToString() + '.' + ((Ver >> 8) & 0xFF).ToString() + '.' + (Ver & 0xFF).ToString();
        }

        public static bool OpenDevice(UInt32 Device_Index)
        {
            return _OpenDevice(Device_Index);
        }

        public static void CloseDevice()
        {
            _CloseDevice();
        }

        public static bool LoadKey(byte[] Key)
        {
            return _LoadKey(Key);
        }

        public static bool ReadBlock(Int32 Block_Num, ref IntPtr Block_Data, out int Size)
        {
            return _ReadBlock(Block_Num, ref Block_Data, out Size);
        }

        public static bool WriteBlock(Int32 Block_Num, byte[] Block_Data)
        {
            return _WriteBlock(Block_Num, Block_Data);
        }

        public static UInt64 Read_Card_Id()
        {
            return _Read_Card_Id();
        }

        public static Devices LoadDevices()
        {
            int Size;
            IntPtr Device_Data = IntPtr.Zero;
            Devices Dvcs = new Devices();

            if (_LoadDevices(ref Device_Data, out Size) == true)
            {
                byte[] B;
                unsafe
                {
                    B = Global.ToBytes((byte*)Device_Data, Size);
                }

                Dvcs.LoadDevices(B);
            }

            return Dvcs;
        }

        [DllImport(DLL_NAME, EntryPoint = "Version", CharSet = CharSet.None, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern UInt32 _Version();

        [DllImport(DLL_NAME, EntryPoint = "OpenDevice", CharSet = CharSet.None, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern bool _OpenDevice(UInt32 Device_Index);

        [DllImport(DLL_NAME, EntryPoint = "CloseDevice", CharSet = CharSet.None, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern void _CloseDevice();

        [DllImport(DLL_NAME, EntryPoint = "LoadKey", CharSet = CharSet.None, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern bool _LoadKey(byte[] Key);

        [DllImport(DLL_NAME, EntryPoint = "ReadBlock", CharSet = CharSet.None, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern bool _ReadBlock(Int32 Block_Num, ref IntPtr Block_Data, out int Size);

        [DllImport(DLL_NAME, EntryPoint = "WriteBlock", CharSet = CharSet.None, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern bool _WriteBlock(Int32 Block_Num, byte[] Block_Data);

        [DllImport(DLL_NAME, EntryPoint = "LoadDevices", CharSet = CharSet.None, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern bool _LoadDevices(ref IntPtr Device_Data, out int Size);

        [DllImport(DLL_NAME, EntryPoint = "Read_Card_Id", CharSet = CharSet.None, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern UInt64 _Read_Card_Id();

        private const String DLL_NAME = @"MFProg_USB_Lib.dll";
    }

    class Global
    {
        public static string Chr(byte Ordinal)
        {
            // return ((char)Ordinal).ToString();
            return Convert.ToChar(Ordinal).ToString();
        }

        public static string Sola_Yasla(string Veri, int Miktar, char Dolgu)
        {
            string Result;

            Veri = Veri.Trim();
            if (Miktar < Veri.Length)
            {
                Result = Veri.Substring(0, Miktar);
            }
            else
            {
                Result = Veri + new string(Dolgu, Miktar - Veri.Length);
            }

            return Result;
        }

        public static string Saga_Yasla(string Veri, int Miktar, char Dolgu)
        {
            string Result;

            Veri = Veri.Trim();
            if (Miktar < Veri.Length)
            {
                Result = Veri.Substring(0, Miktar);
            }
            else
            {
                Result = new string(Dolgu, Miktar - Veri.Length) + Veri;
            }

            return Result;
        }

        public static byte Get_Small_Year(int Year)
        {
            return Convert.ToByte(Global.Saga_Yasla(Year.ToString(), 4, '0').Trim().Substring(2));
        }

        public static string ToHexItem(byte Sayi)
        {
            if (Sayi >= 0 && Sayi <= 9)
                return Sayi.ToString();
            else
                if (Sayi >= 0x0A && Sayi <= 0x0F)
                    return ((char)(Sayi + 55)).ToString();
                else return "x";
        }

        public static string DecToHex(byte Dec)
        {
            string Result;
            Result = ToHexItem(Convert.ToByte(Dec / 16)) + ToHexItem(Convert.ToByte(Dec % 16));
            return Result;
        }

        public static string Dec16ToHex(UInt16 Dec)
        {
            return DecToHex((byte)(Dec >> 8)) + DecToHex((byte)(Dec));
        }

        public static string Dec32ToHex(UInt32 Dec)
        {
            String Result;

            Result = DecToHex((byte)(Dec >> 24)) +
                     DecToHex((byte)(Dec >> 16)) +
                     DecToHex((byte)(Dec >> 8)) +
                     DecToHex((byte)(Dec));

            return Result;
        }

        public static string Dec64ToHex(UInt64 Number, int Digit)
        {
            return Number.ToString("X" + Digit.ToString());
        }

        public static string Dec32ToHex(UInt32 Number, int Digit)
        {
            return Number.ToString("X" + Digit.ToString());
        }

        public static UInt64 HexToDec64(string Hex_Number)
        {
            return UInt64.Parse(Hex_Number, System.Globalization.NumberStyles.HexNumber);
        }

        public static UInt32 HexToDec32(string Hex_Number)
        {
            return UInt32.Parse(Hex_Number, System.Globalization.NumberStyles.HexNumber);
        }

        public static byte HexToByte(string Hex_Number)
        {
            return byte.Parse(Hex_Number, System.Globalization.NumberStyles.HexNumber);
        }

        public static byte[] BinaryToBytes(byte[] Bin)
        {
            byte B = 0;
            int j = 0;
            int i = Bin.Length % 8;

            if (i > 0)
                SetLength(ref Bin, Bin.Length + (8 - i));

            byte[] Result = new byte[Bin.Length / 8];

            for (i = 0; i < Bin.Length; i++)
            {
                B <<= 1;
                if (Bin[i] == Convert.ToByte('1'))
                    B |= 0x01;

                if ((i + 1) % 8 == 0)
                {
                    Result[j++] = B;
                    B = 0;
                }
            }

            return Result;
        }

        public static string HexToString(string Hex_Str)
        {
            // Hex_Str ile gelen hexa kodlarý, karektere çevirir.

            int i, m;
            string Result = "";

            if (Hex_Str.Length % 2 > 0)
                Hex_Str = "0" + Hex_Str;

            for (i = 0; i < Hex_Str.Length; i += 2)
            {
                m = Hex_Str.Length - i;
                if (m >= 2)
                    m = 2;
                Result += Chr(HexToByte(Hex_Str.Substring(i, m)));
            }

            return Result;
        }

        public static byte[] HexToBytes(string Hex_Str)
        {
            // Hex_Str ile gelen hexa kodlarý, karektere çevirir.

            int i, m;
            int j = 0;

            if (Hex_Str.Length % 2 > 0)
                Hex_Str = "0" + Hex_Str;

            byte[] Result = new byte[Hex_Str.Length / 2];

            for (i = 0; i < Hex_Str.Length; i += 2)
            {
                m = Hex_Str.Length - i;
                if (m >= 2)
                    m = 2;
                Result[j++] = HexToByte(Hex_Str.Substring(i, m));
            }

            return Result;
        }

        public static string ToHex(String Str)
        {
            int i;
            String Result = "";

            for (i = 0; i < Str.Length; i++)
                Result += DecToHex((byte)Str[i]);

            return (Result);
        }

        public static string ToHex(byte[] Bytes)
        {
            int i;
            String Result = "";

            for (i = 0; i < Bytes.Length; i++)
                Result += DecToHex(Bytes[i]);

            return (Result);
        }

        public static bool Bit_Al1(UInt64 Veri, byte Bit_Poz)
        {
            return ((((UInt64)1 << Bit_Poz) & Veri) != 0);
        }

        public static byte Bit_Al8(byte Veri, byte Ilk_Bit, byte Son_Bit)
        {
            return (byte)((byte)(Veri << (7 - Son_Bit)) >> (Ilk_Bit + 7 - Son_Bit));
        }

        public static UInt64 Bit_Al64(UInt64 Veri, byte Ilk_Bit, byte Son_Bit)
        {
            return (UInt64)((UInt64)(Veri << (63 - Son_Bit)) >> (Ilk_Bit + 63 - Son_Bit));
        }

        public static char Get_CR()
        {
            return ((char)13);
        }

        public static char Get_CRLF()
        {
            return ((char)0x0D0A);
        }

        public static unsafe string ToString(byte* Bytes, int Count)
        {
            int i;
            String Result = "";

            for (i = 0; i < Count; i++)
            {
                Result += (char)((byte)Bytes[i]);
            }

            return Result;
        }

        public static string ToString(byte[] Bytes, int Count)
        {
            int i;
            String Result = "";

            for (i = 0; i < Count; i++)
            {
                Result += (char)Bytes[i];
            }

            return Result;
        }

        public static string ToString(byte[] Bytes)
        {
            return ToString(Bytes, Bytes.Length);
        }

        public static byte[] From(byte[] Bytes, int Count)
        {
            int i;
            byte[] Result = new byte[Count];

            for (i = 0; i < Count; i++)
            {
                Result[i] = Bytes[i];
            }

            return Result;
        }

        public static unsafe byte[] ToBytes(byte* Bytes, int Count)
        {
            int i;
            byte[] Result = new byte[Count];

            for (i = 0; i < Count; i++)
            {
                Result[i] = Bytes[i];
            }

            return Result;
        }

        public static byte[] ToBytes(UInt64 Value, int Count)
        {
            // Value deðerini bayt dizisine kopyalar.

            int TypeSize = sizeof(UInt64);

            if (Count > TypeSize || Count < 1)
                Count = TypeSize;

            unsafe
            {
                int i;
                byte* Ptr = (byte*)&Value;
                byte[] Result = new byte[Count];

                for (i = 0; i < Count; i++)
                {
                    Result[i] = Ptr[i];

                }

                return Result;
            }
        }

        public static byte[] ToBytes(string Str)
        {
            int i;
            byte[] Result = new byte[Str.Length];

            for (i = 0; i < Str.Length; i++)
            {
                Result[i] += (byte)Str[i];
            }

            return Result;
        }

        /*
        private static byte Get_Byte_Item(ref string Items, char Seperator)
        {
            int p;
            string S;

            p = Items.IndexOf(Seperator);

            if (p > -1)
                {
                    S = Items.Substring(0, p);
                    Items = Items.Substring(p + 1, Items.Length - (p + 1));
                }
                else
                {
                    S = Items;
                    Items = "";
                }

            return Convert.ToByte(S);
        }

        public static byte[] ToBytes(string Str, char Seperator)
        {
            int i = 0;
            byte[] Result = new byte[Str.Length];
            while (Str.Length > 0)
            {
                Result[i++] += Get_Byte_Item(ref Str, Seperator);
            }

            SetLength(ref Result, i);

            return Result;
        }
        */

        public static byte[] ToBytes(string Str, char Seperator)
        {
            string[] Str_Liste = Str.Split('.');
            byte[] Result = new byte[Str_Liste.Length];

            for (int i = 0; i < Str_Liste.Length; i++)
                Result[i] += Convert.ToByte(Str_Liste[i]);

            return Result;
        }

        public static void FillBytes(byte[] Bytes, byte B)
        {
            for (int i = 0; i < Bytes.Length; i++)
                Bytes[i] = B;
        }

        public static void CopyBytes(byte[] Dest, byte[] Source)
        {
            for (int i = 0; i < Source.Length; i++)
            {
                if (i < Dest.Length) // Taþma yok ise
                    Dest[i] = Source[i];
                else
                    return;
            }
        }

        public static void CopyBytes(byte[] Dest, byte[] Source, int Source_Poz, int Miktar)
        {
            for (int i = 0; Miktar > 0; Miktar--)
                if (i >= Dest.Length || Source_Poz >= Source.Length)
                    return;
                else
                    Dest[i++] = Source[Source_Poz++];
        }

        public static void CopyBytes(byte[] Dest, byte[] Source, int Dest_Poz, int Source_Poz, int Miktar)
        {
            for (; Miktar > 0; Miktar--)
                if (Dest_Poz >= Dest.Length || Source_Poz >= Source.Length)
                    return;
                else
                    Dest[Dest_Poz++] = Source[Source_Poz++];
        }

        public static unsafe void CopyBytes(byte[] Dest, byte* Source, int Source_Poz, int Miktar)
        {
            for (int i = 0; Miktar > 0; Miktar--)
                if (i >= Dest.Length)
                    return;
                else
                    Dest[i++] = Source[Source_Poz++];
        }

        public static unsafe void CopyBytes(byte[] Dest, byte* Source, int Dest_Poz, int Source_Poz, int Miktar)
        {
            for (; Miktar > 0; Miktar--)
                if (Dest_Poz >= Dest.Length)
                    return;
                else
                    Dest[Dest_Poz++] = Source[Source_Poz++];
        }

        public static byte[] NewBytes(int Count, char Dolgu)
        {
            return Global.ToBytes(new String(Dolgu, Count));
        }

        public static byte[] NewBytes(int Count, byte Dolgu)
        {
            return Global.ToBytes(new String((char)Dolgu, Count));
        }

        public static byte[] GetBytes(byte[] Source, int Poz, int Miktar)
        {
            // Source verilerini Poz`dan baþlayarak Miktar kadar TBytes tipinde döndürür.

            if (Source.Length > 0)
            {
                if (Poz < 0)
                    Poz = 0;

                if (Miktar < 1)
                    return new byte[0];

                if (Poz + Miktar > Source.Length)
                    Miktar = Source.Length - Poz;

                byte[] Result = new byte[Miktar];

                CopyBytes(Result, Source, Poz, Miktar);

                return Result;
            }
            else
                return new byte[0];
        }

        public static unsafe byte[] GetBytes(byte* Source, int Poz, int Miktar)
        {
            // Source verilerini Poz`dan baþlayarak Miktar kadar TBytes tipinde döndürür.

            if (Poz < 0)
                Poz = 0;

            if (Miktar < 1)
                return null;

            byte[] Result = new byte[Miktar];

            CopyBytes(Result, Source, Poz, Miktar);

            return Result;
        }

        public static int SetLength(ref byte[] Dynamic_Array, int New_Size)
        {
            byte[] Temp = GetBytes(Dynamic_Array, 0, Dynamic_Array.Length);
            Dynamic_Array = new byte[New_Size];
            CopyBytes(Dynamic_Array, Temp, 0, New_Size);
            return Dynamic_Array.Length;
        }

        public static int DeleteBytes(ref byte[] Dynamic_Array, int Poz, int Miktar)
        {
            if (Dynamic_Array.Length < 1 || Miktar < 1)
                return Dynamic_Array.Length;
            else
                if ((Poz + Miktar) <= Dynamic_Array.Length)
                {
                    byte[] Temp = new byte[Poz];

                    SetLength(ref Temp, Dynamic_Array.Length - Miktar);
                    CopyBytes(Temp, Dynamic_Array, 0, 0, Poz);
                    CopyBytes(Temp, Dynamic_Array, Poz, Poz + Miktar, Dynamic_Array.Length - (Poz + Miktar));
                    Dynamic_Array = new byte[Temp.Length];
                    CopyBytes(Dynamic_Array, Temp, 0, 0, Temp.Length);
                }
                else
                    SetLength(ref Dynamic_Array, Poz);

            return Dynamic_Array.Length;
        }

        public static int AddBytes(ref byte[] Bytes, byte[] Eklenen)
        {
            if (Eklenen.Length > 0)
            {
                int Len = Bytes.Length;
                SetLength(ref Bytes, Bytes.Length + Eklenen.Length);
                CopyBytes(Bytes, Eklenen, Len, 0, Eklenen.Length);
            }

            return Bytes.Length;
        }

        public static int AddByte(ref byte[] Bytes, byte Eklenen)
        {
            SetLength(ref Bytes, Bytes.Length + 1);
            Bytes[Bytes.Length - 1] = Eklenen;
            return Bytes.Length;
        }

        public static byte[] Sayisal_Veri(UInt64 Sayi, int Uzunluk)
        {
            byte[] Result = HexToBytes(Dec64ToHex(Sayi, Uzunluk * 2));
            if (Result.Length > Uzunluk) // Olasý taþmalara karþý gerçek veriyi en sondan alýr.
            {
                byte[] Result2 = new byte[Uzunluk];
                CopyBytes(Result2, Result, Result.Length - Uzunluk, Uzunluk);
                return Result2;
            }
            else
                return Result;
        }

        public static byte[] Sayisal_Veri(Int64 Sayi, int Uzunluk)
        {
            return Sayisal_Veri((UInt64)Sayi, Uzunluk);
        }

        public static byte[] Sayisal_Veri(UInt32 Sayi, int Uzunluk)
        {
            return Sayisal_Veri((UInt64)Sayi, Uzunluk);
        }

        public static byte[] Sayisal_Veri(Int32 Sayi, int Uzunluk)
        {
            return Sayisal_Veri((UInt64)Sayi, Uzunluk);
        }

        public static byte[] Sayisal_Veri(UInt16 Sayi, int Uzunluk)
        {
            return Sayisal_Veri((UInt64)Sayi, Uzunluk);
        }

        public static byte[] Sayisal_Veri(Int16 Sayi, int Uzunluk)
        {
            return Sayisal_Veri((UInt64)Sayi, Uzunluk);
        }

        public static byte[] Sayisal_Veri(byte Sayi)
        {
            return Sayisal_Veri((UInt64)Sayi, 1);
        }

        public static UInt64 Veri_Sayisal(byte[] Veri, int Poz, int Uzunluk)
        {
            // Veriyi sayýsala çevirir.

            UInt64 Result = 0;

            for (int i = 0; i < Uzunluk; i++)
                if (Poz + i < Veri.Length)
                    Result = (Result << 8) | Veri[Poz + i];

            return Result;
        }

        public static unsafe UInt64 Veri_Sayisal(byte* Veri, int Poz, int Uzunluk)
        {
            // Source verilerini Poz`dan baþlayarak Miktar kadar TBytes tipinde döndürür.

            byte[] B;
            int i;
            UInt64 Result = 0;

            if (Poz < 0)
                Poz = 0;

            if (Uzunluk > sizeof(UInt64))
                Uzunluk = sizeof(UInt64);
            else
                if (Uzunluk < 1)
                    Uzunluk = 1;

            B = GetBytes(Veri, Poz, Uzunluk);

            if (B.Length > 0)
            {
                for (i = 0; i < Uzunluk; i++)
                    Result = (Result << 8) | B[i];
            }

            return Result;
        }

        public static byte[] Mantiksal_Veri(bool Veri)
        {
            return (new byte[1] { Convert.ToByte(Veri) });
        }

        public static bool Veri_Mantiksal(byte[] Veri, int Poz)
        {
            if ((Poz > -1) && (Poz < Veri.Length))
                return Convert.ToBoolean(Veri[Poz]);
            else
                return false;
        }

        public static unsafe bool Veri_Mantiksal(byte* Veri, int Poz)
        {
            if (Poz > -1)
                return Convert.ToBoolean(Veri[Poz]);
            else
                return false;
        }

        public static int Veri_Int(byte[] Veri, int Poz)
        {
            return (int)Veri_Sayisal(Veri, Poz, sizeof(int));
        }

        public static unsafe int Veri_Int(byte* Veri, int Poz)
        {
            return (int)Veri_Sayisal(Veri, Poz, sizeof(int));
        }

        public static DateTime Veri_Tarihsel(byte[] Veri, int Poz)
        {
            return new DateTime((int)(2000 + Veri_Sayisal(Veri, Poz + 2, 1)), (int)(Veri[Poz + 1]), (int)(Veri[Poz]));
        }

        public static unsafe DateTime Veri_Tarihsel(byte* Veri, int Poz)
        {
            return new DateTime((int)(2000 + Veri_Sayisal(Veri, Poz + 2, 1)), (int)(Veri[Poz + 1]), (int)(Veri[Poz]));
        }

        public static byte[] Tarihsel_Veri(DateTime Tarih)
        {
            return new byte[4] { Convert.ToByte(Tarih.Day), Convert.ToByte(Tarih.Month), Global.Get_Small_Year(Tarih.Year), Convert.ToByte(Tarih.DayOfWeek) };
        }

        public static DateTime Veri_Saatsel(byte[] Veri, int Poz)
        {
            return new DateTime(2000, 1, 1, Convert.ToInt32(Veri[Poz]), Convert.ToInt32(Veri[Poz + 1]), Convert.ToInt32(Veri[Poz + 2]));
        }

        public static unsafe DateTime Veri_Saatsel(byte* Veri, int Poz)
        {
            return new DateTime(2000, 1, 1, Convert.ToInt32(Veri[Poz]), Convert.ToInt32(Veri[Poz + 1]), Convert.ToInt32(Veri[Poz + 2]));
        }

        public static byte[] Saatsel_Veri(DateTime Saat)
        {
            return new byte[3] { Convert.ToByte(Saat.Hour), Convert.ToByte(Saat.Minute), Convert.ToByte(Saat.Second) };
        }
    }
}
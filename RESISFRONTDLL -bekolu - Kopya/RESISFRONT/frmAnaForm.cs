using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Drawing.Printing;
using System.Drawing.Drawing2D;
using System.Drawing.Design;
using System.Diagnostics;
using System.Threading;
using System.IO;

using System.Media;
using System.IO.Ports;
using Hugin.POS.CompactPrinter.FP300;
using Hugin.Common;
using System.Web.Services.Description;
using System.Web.UI.WebControls.WebParts;
using System.Data.SqlTypes;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net;
using System.Threading.Tasks;
using static RESISFRONT.HuginOrderJsonHelper;
using System.Runtime.InteropServices;
using System.Reflection;
using System.Linq;


//using MySql.Data.MySqlClient;
namespace RESISFRONT
{
    public partial class frmAnaForm : Form,IBridge
    {



        private delegate void _CallerID([MarshalAs(UnmanagedType.BStr)]  string DeviceSerial, [MarshalAs(UnmanagedType.BStr)]  string Line, [MarshalAs(UnmanagedType.BStr)]  string PhoneNumber, [MarshalAs(UnmanagedType.BStr)]  string DateTime, [MarshalAs(UnmanagedType.BStr)]  string Other);
        private delegate void _Signal([MarshalAs(UnmanagedType.BStr)]    string DeviceModel, [MarshalAs(UnmanagedType.BStr)] string DeviceSerial, int Signal1, int Signal2, int Signal3, int Signal4);
        private delegate void _SetEvents(_CallerID CallerIDEvent, _Signal SignalEvent);


        // Platform AnyCPU  olmak üzere  64bit veya 32bit DLL otomatik seçiliyor.

        [DllImport("cidshow_x64/cid.dll", EntryPoint = "SetEvents", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        private static extern void SetEvents_x64(_CallerID CallerIDEvent, _Signal SignalEvent);

        [DllImport("cidshow_x86/cid.dll", EntryPoint = "SetEvents", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        private static extern void SetEvents_x86(_CallerID CallerIDEvent, _Signal SignalEvent);





        private static void SetEvents(_CallerID CallerIDEvent, _Signal SignalEvent)
        {

            if (IntPtr.Size == 8)
            {//  64-bit process
                SetEvents_x64(CallerIDEvent, SignalEvent);
            }
            else
            {
                SetEvents_x86(CallerIDEvent, SignalEvent);
            }

        }



        private _CallerID CallerIDEvent1;
        private _Signal SignalEvent1;



        public frmAnaForm()
        {
            InitializeComponent();

            try
            {
                Dil.KelimeleriHazirla(false); // Gereken kelimeleri dil class'sındaki tblDil'e doldurur
            }
            catch (Exception ex)
            {
                Kutuphane.hataVer(ex.Message);
            }
            Kutuphane.TumKontrolleriCevir(Controls);

            KatCubuguOkButonlariOlustur();

            this.ResizeEnd += FrmAnaForm_AnaSayfaYerles;
            this.Resize += FrmAnaForm_ResizeKatCubugu;
            this.Shown += FrmAnaForm_AnaSayfaIlkPastel;
            if (tabControl1 != null)
                tabControl1.SelectedIndexChanged += (s, ev) =>
                {
                    AnaSayfaTabPageButonlariYerles();
                    AnaSayfaTabPagePastelButonlariUygula();
                };
        }

        private void FrmAnaForm_AnaSayfaYerles(object sender, EventArgs e)
        {
            AnaSayfaTabPageButonlariYerles();
            AnaSayfaTabPagePastelButonlariUygula();
            KatlariYerlestir();
        }

        private void FrmAnaForm_ResizeKatCubugu(object sender, EventArgs e)
        {
            KatlariYerlestir();
        }

        private void FrmAnaForm_AnaSayfaIlkPastel(object sender, EventArgs e)
        {
            AnaSayfaPastelMasaTemasi();
            AnaSayfaTabPageButonlariYerles();
            AnaSayfaTabPagePastelButonlariUygula();
            AnaSayfaAktifKullaniciEtiketiStil();
            AnaSayfaPastelKatCubuguUygula();
            KatlariYerlestir();
        }

        public static string oda_numarasi="";
        //static mycoon coon = new mycoon();
        //static string ConnStr = coon.connname;
        //static MySqlConnection MySqlConn = new MySqlConnection(ConnStr);
        //static MySqlCommand MySqlCmd = new MySqlCommand("", MySqlConn);
        public static string rezervasyonno ="";

        public static string foliono = "";
        public static string odano = "";
        public static string aktifmasaiddurum="0";
        int btnBoyut = 0;
        string adisim;
        SerialPort serialPort1 = new SerialPort();
        public static string ozellikekle = "";
        public static string formacikmi = "0";
        public static string urunbazliindirim = "0";
        public static int acikk = 0;
        public static string ekozelliktip = "0";
        public static string yazar_kasa_varmi = "0";
        public static string Terazi_kasa_varmi = "0";
        public static int tun = 250;//230;
        private int katYukseklik = 100;
        private Button btnKatSol;
        private Button btnKatSag;
        private int _katOffset;
        private bool _anaSayfaYerlesTekrar;

        /// <summary>Ana form: üst masa alanı ve alt komut şeridi için yumuşak pastel tonlar.</summary>
        private static readonly Color AnaSayfaPastelPanel = Color.FromArgb(234, 240, 248);
        private static readonly Color AnaSayfaPastelMasaUstu = Color.FromArgb(222, 232, 244);
        private static readonly Color AnaSayfaPastelKatBandi = Color.FromArgb(45, 62, 80);
        private static Color AnaSayfaMasaRenkGonderilmisSiparis() => Color.FromArgb(72, 205, 192);
        private static Color AnaSayfaMasaRenkAdisyonAcik() => Color.FromArgb(255, 200, 65);
        private static Color AnaSayfaMasaRenkUyari() => Color.FromArgb(255, 118, 108);

        /// <summary>Açık adisyona ait sipariş satırlarından masa üzerinde gösterilecek toplam tutar (join tekrarı olmadan).</summary>
        private static string AnaSayfaMasaAcikTutarMetni(string masaId)
        {
            if (string.IsNullOrEmpty(masaId))
                return "";
            try
            {
                string safe = masaId.Replace("'", "");
                string sql =
                    "select cast(isnull(sum(t.sip_temp_tutar),0) as varchar(40)) from sip_temp_tbl t " +
                    "where t.sip_temp_durum='0' and t.sip_temp_alt_tip='0' " +
                    "and exists (select 1 from sip_detay_tbl d where d.sip_detay_adisyon_no=t.sip_temp_adisyon_no " +
                    "and d.sip_detay_masa_id='" + safe + "' and d.sip_detay_masa_durum='0')";
                return baglanti.SqlSonucu(sql) ?? "";
            }
            catch
            {
                return "";
            }
        }

        internal static void AnaSayfaMasaButonuAdVeAcikTutar(Button btn, string masaAdOnly, string masaId)
        {
            if (btn == null)
                return;
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.UseCompatibleTextRendering = true;
            string tutRaw = AnaSayfaMasaAcikTutarMetni(masaId);
            if (!string.IsNullOrWhiteSpace(tutRaw))
            {
                if (double.TryParse(tutRaw.Trim(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.GetCultureInfo("tr-TR"), out double tut) ||
                    double.TryParse(tutRaw.Trim().Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out tut))
                {
                    if (Math.Abs(tut) >= 0.005)
                    {
                        btn.Text = masaAdOnly + "\r\n" + tut.ToString("N2", new System.Globalization.CultureInfo("tr-TR"));
                        return;
                    }
                }
            }
            btn.Text = masaAdOnly;
        }

        public static string aktifMasaId, aktifMasaAd, aktifMasaId2 = "";
        public static string kullaniciId = "";
        public static string sirket_ozel_fiyat = "0";
        public static string yenimasaad = "";
        public static string turkuaz = "0";
        public static string kullaniciIslem = "0";//işlem türü
        public static string kullaniciTip = "";//personel_türü
        public static string aciliskullanici = "";
        public static string yetki, kuver, garsonAd, kuverSayi, simdi, masaAcilisSaat, adisyonDeger = "";
        public static string adsTutar, indirimTutar, odenmisTutar = "0", dolartut, eurotut;
        public static string adisyonNo = "0";//masaya ait adisyon numarası
        public static string spr1, spr2, spr3, spr4, spr5, spr6, spr7, spr8, spr9, spr10, ads1, ads2 = "";
        private static string atananyazici = "";
        private Button aktifMasaButton;
        private string adkul, pkuver, pgarson, masaadi, garsonadi, pmasa, pindirim, x2, y1, y2, pors;//ilkay
        private static int y;
        public static string siparisno, gonderimtipi, yazdirmasekli, kategori, printeradi, adadi, ad, musterikod;//ilkay
        private string porsiyonmu = "0";
        public Form adisyonIzlemeForm;
        public static Form callerIdForm;
        public static Form paketForm;
        private string MasaAcik, AdisyonAcik = "HAYIR";
        public static string AcikMi;
        public static string satisBosalt, barkodGram;
        private double tutar, tutar2, tutar3, foodCost = 0;
        public static string onlinehuginvarmi="0";
        private string apiUrl = "https://hugin.bukkasoft.com/hugintps/TPSService/sale";
        public static string port = "";
     



        public static bool receteli = false;
        public static bool krediAyrintili = false;
        public static bool cekAyrintili = false;
        public static bool callerIdTakip = false;
        public static bool acilisKontrol = false;
        public static bool adisyonKes = false;
        public static bool iadeFormBas = false;
        public static bool onyuzkisayol = false;
        public static string anamiktar = "";
        public static int callerIdFormX = 0;
        public static int callerIdFormY = 0;
        public static string sonyazici;
        public static string TelefonAlanKod = "";
        public static string sonuc = "0";
        public static string güncellemelimi = "0";
        public static string bekle = "0";
        public static string gonderildisayi, adisyonsayi,adisyon,giris_kasiyer, kontrolgonderildisayi, kontroladisyonsayi, tabid, basilanadisyon, kontrolbasilanadisyon, UrunSayi, kontrolUrunSayi = "0";
        public static string sontabid;
        public static string bolunenadisyon;
        public static string servisbedeli = "0";
        public static string konfeksiyon = "0";
        public static string cafemi = "0";
        public static int gelen, giden, kalan = 0;
        public static double hesapaktartutar = 0;
        public static string parcaliOdemeUrunIdleri = "";
        public static string parcaliOdemeUrunBilgileri = "";
        public static int parcaliOdemeId = 0;
        public static string  indirim_uye_kapat = "0";
        public static string com_durum, com_com, com_stop, com_data, com_verify, com_baud = "0";
        string acilanmasa = "";
        string OAnkiMasaId = "";// aktifMasaId;// ((Button)sender).Tag.ToString();
        string OAnkiMasaAd = "";//((Button)sender).Text;
        public static string yetkili = "0";
        public static string yemek_sepetiek = "0";
        public static double yemeksepeti_adet = 0;
        public static string yemeksepeti_kuladi = "0";
        public static string yemeksepeti_sifre = "0";
        public static string sirket_yemek_sepeti_var = "0";
        public static SerialPort sp;
        public static string adisyon2kere = "";
        public static string sirket_yazarkasa_limit = "12000";
        public static string sirket_departman = "";
        public static string sirket_customer_durum = "0";
        public static string fiscalId = "FT30030833"; //  burada  veritabanından cihaz id alınacak
        public static Encoding DefaultEncoding = Encoding.GetEncoding(1254);
        private static ICompactPrinter printer = null;
        SoundPlayer player = new SoundPlayer();
        static SerialPort _serialPort;
        public static IBridge bridge = null;
        string fixcalltext;
        public static string yazarkasavarmi = "0";
        public static string sirket_terazi_varmi = "0";
        public static string sirket_adisyon_iade = "0";
        public static string yazarkasaaktif = "0";
        public static string ipadresyazarkasa ="192.168.0.212";
        public static  string portyazarkasa = "4444";
        public static string terminalid = "FT30030833";
        public int aktifkatid_masa = 0;

        private List<string> cihazListesi = new List<string>();
        public ICompactPrinter Printer
        {
            get
            {
                return printer;
            }
        }


        public static string FiscalId
        {
            get { return fiscalId; }
        }


        public static void SetFiscalId(string strId)
        {
            int id = int.Parse(strId.Substring(2));

            if (id == 0 || id > 99999999)
            {
                throw new Exception("Geçersiz mali numara.");
            }
            fiscalId = strId;

            if (printer != null)
                printer.FiscalRegisterNo = fiscalId;
        }

        /// <summary>
        /// Yazarkasa fiş / e-fatura-e-arşiv eşiği (TL). <see cref="sirket_yazarkasa_limit"/> şirket kaydından yüklenir.
        /// </summary>
        public static decimal GetSirketYazarkasaLimitAsDecimal()
        {
            string raw = sirket_yazarkasa_limit;
            if (string.IsNullOrWhiteSpace(raw))
                return 12000m;
            raw = raw.Trim();
            if (decimal.TryParse(raw, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.GetCultureInfo("tr-TR"), out decimal tr) && tr > 0m)
                return tr;
            if (decimal.TryParse(raw, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal inv) && inv > 0m)
                return inv;
            return 12000m;
        }

        private string GetIPAddress()
        {
            System.Net.IPHostEntry host;
            string localIP = "?";
            host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
            foreach (System.Net.IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    localIP = ip.ToString();
                }
            }
            return localIP;
        }
        private delegate void LogDelegate(String log);
        public void Log(string log)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new LogDelegate(Log), log);
            }
            else
            {
                txtLog.AppendText("# " + log + "\r\n");
                txtLog.SelectionStart = txtLog.Text.Length;
                txtLog.ScrollToCaret();
            }
        }

        private delegate void LogDelegate2();

        public void Log()
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new LogDelegate2(Log));
            }
            else
            {
                // 1 Command
                // 2 Sequnce Number
                // 3 FPU State
                // 4 Error Code
                // 5 Error Message

                if (printer != null)
                {
                    string lastlog = printer.GetLastLog();

                    txtLog.SelectionColor = Color.CornflowerBlue;
                    txtLog.AppendText("***************************************************" + Environment.NewLine);

                    if (!String.IsNullOrEmpty(lastlog))
                    {
                        if (!lastlog.Contains("|"))
                        {
                            Log(lastlog);
                            return;
                        }

                        string[] parsedLog = lastlog.Split('|');

                        if (parsedLog.Length == 5)
                        {

                            string command = parsedLog[0];
                            string sequnce = parsedLog[1];
                            string state = parsedLog[2];
                            string errorCode = parsedLog[3];
                            string errorMsg = parsedLog[4];

                            if (command != "NULL")
                            {
                                txtLog.SelectionColor = Color.White;
                                if (sequnce.Length == 1)
                                    txtLog.AppendText(String.Format("{0} {1}:", sequnce, FormMessage.COMMAND.PadRight(12, ' ')));
                                else if (sequnce.Length == 2)
                                    txtLog.AppendText(String.Format("{0} {1}:", sequnce, FormMessage.COMMAND.PadRight(11, ' ')));
                                else
                                    txtLog.AppendText(String.Format("{0} {1}:", sequnce, FormMessage.COMMAND.PadRight(10, ' ')));


                                txtLog.SelectionColor = Color.Red;
                                txtLog.AppendText(command + "\t" + Environment.NewLine);

                                txtLog.SelectionColor = Color.White;
                                txtLog.AppendText("  " + FormMessage.FPU_STATE.PadRight(12, ' ') + ":");
                                txtLog.SelectionColor = Color.LightSkyBlue;
                                txtLog.AppendText(state + "\t" + Environment.NewLine);
                            }
                            txtLog.SelectionColor = Color.White;
                            txtLog.AppendText("  " + FormMessage.RESPONSE.PadRight(12, ' ') + ":");

                            Color responseColor = Color.LimeGreen;

                            if (errorCode != "0")
                            {
                                responseColor = Color.Red;
                                if (state == FormMessage.NEED_SERVICE && errorCode != "3")
                                {
                                    responseColor = Color.Yellow;
                                }
                            }

                            txtLog.SelectionColor = responseColor;
                            txtLog.AppendText(errorMsg + Environment.NewLine);

                            txtLog.SelectionStart = txtLog.Text.Length;
                            txtLog.ScrollToCaret();
                            txtLog.SelectionColor = Color.White;
                        }
                    }
                }
            }
        }




        public static string CreateMD5(string input)
        {
            // Use input string to calculate MD5 hash
            System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create();
            byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);
            byte[] hashBytes = md5.ComputeHash(inputBytes);

            // Convert the byte array to hexadecimal string
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < hashBytes.Length; i++)
            {
                sb.Append(hashBytes[i].ToString("X2"));
            }
            return sb.ToString();
        }

        private string GetMBId()
        {
            System.Management.ManagementObjectSearcher mos = new System.Management.ManagementObjectSearcher("SELECT * FROM Win32_BaseBoard");
            System.Management.ManagementObjectCollection moc = mos.Get();
            string motherBoard = "";
            foreach (System.Management.ManagementObject mo in moc)
            {
                motherBoard = (string)mo["SerialNumber"];
            }

            return motherBoard;
        }


        private static IConnection conn;
        public IConnection Connection
        {
            get
            {
                return conn;
            }
            set
            {
                conn = value;
            }
        }
        private static bool isMatchedBefore = false;
        private void MatchExDevice()
        {
            fixcalltext = terminalid;
            SetFiscalId(fixcalltext);

            // DeviceInfo sınıfı gerekli bilgiler ile doldurulur
            DeviceInfo serverInfo = new DeviceInfo();
            serverInfo.IP = System.Net.IPAddress.Parse(GetIPAddress());
            serverInfo.IPProtocol = IPProtocol.IPV4;

            serverInfo.Brand = "HUGIN";

            if (!String.IsNullOrEmpty(System.Configuration.ConfigurationManager.AppSettings["Brand"]))
            {
                serverInfo.Brand = System.Configuration.ConfigurationManager.AppSettings["Brand"];
            }



            serverInfo.Model = "HUGIN COMPACT";
            serverInfo.Port = Convert.ToInt32(portyazarkasa);
            serverInfo.TerminalNo = fixcalltext.PadLeft(8, '0');
            serverInfo.Version = new FileInfo(System.Reflection.Assembly.GetExecutingAssembly().Location).LastWriteTime.ToShortDateString();
            try
            {
                // Motherboard serisi alınır
                serverInfo.SerialNum = CreateMD5(GetMBId()).Substring(0, 8);

            }
            catch
            {
                // Seri alınırken sıkıntı yaşanırsa default bir değer verilebilir
                serverInfo.SerialNum = "ABCD1234";
            }

            if (conn.IsOpen)
            {
               
                if (isMatchedBefore)
                {
                    // Eğer önceden eşleme yapıldıysa sadece connection objesinin kütüphaneye set edlmesi yeterli olacaktır.
                    printer.SetCommObject(conn.ToObject());
                    return;
                }
                //try
                //{
                    printer = new CompactPrinter();

                    // Eşleme öncesi ÖKC sicil numarası kütüphane üzerinde ilgili alana set edilir.
                    printer.FiscalRegisterNo = fiscalId;

                //try
                //{
                //    // Loglama yapılacak dizin ve log seviyesi istenirse set edilir. Opsiyonel seçeneklerdir. 
                    //Set edilmemesi durumunda default değerler kullanılır.
                    if (!String.IsNullOrEmpty(System.Configuration.ConfigurationManager.AppSettings["LogDirectory"]))
                {
                    printer.LogDirectory = System.Configuration.ConfigurationManager.AppSettings["LogDirectory"];
                }

                        //printer.LogerLevel = int.Parse(System.Configuration.ConfigurationManager.AppSettings["LogLevel"]);
                    //}
                    //catch { }

                    // Eşleme başlatılır. Başarılı ise true, başarısız ise false döner.
                  
                if (!printer.Connect(conn.ToObject(), serverInfo))
                {
                    throw new OperationCanceledException("EŞLEME YAPILAMADI");
                }
                else
                {
                    MessageBox.Show("Eşleme Yapıldı");
                }
                    // ÖKC üzerinde desteklenen bağlantı kapasitesi kontrol edilir, oluşturulan connection ile farklı ise düzenleme yapılır.
                    // Check supported printer size and set if it is different
                    if (printer.PrinterBufferSize != conn.BufferSize)
                    {
                        conn.BufferSize = printer.PrinterBufferSize;
                    }
              
                printer.SetCommObject(conn.ToObject());
         
                isMatchedBefore = true;

                //}
                //catch (Exception ex)
                //{

                //    MessageBox.Show("muhashahahsa");
                //}


                bridge = this;
            }
        }


        private void CihazListesiniYukle()
        {
            cihazListesi.Clear();


            sqlCon.Close();
            sqlCon.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT YazarKasaCid FROM YazarKasaTanim", sqlCon))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cihazListesi.Add(reader["YazarKasaCid"].ToString());
                    }
                }
            
        }
        public void yazarkasabagla()
        {
            string errPrefix = "bağlantı kurulamadı";
            //try
            //{
                if (this.Connection == null)
                {
                  
                        // TCP/IP bağlantı oluşturulur
                        int port = Convert.ToInt32(portyazarkasa);
                        this.Connection = new TCPConnection(ipadresyazarkasa, port);
             

                  // this.Log(FormMessage.CONNECTING + "... (" + FormMessage.PLEASE_WAIT + ")");
                    this.Connection.Open();
   
                MatchExDevice();
                   SetFiscalId(fixcalltext);

                
            }
                else
                {
                    this.Connection.Close();
                    this.Connection = null;
                    
                }
            //}
            //catch (System.Exception ex)
            //{
            //    //  this.Log(FormMessage.OPERATION_FAILS + ": " + errPrefix + ex.Message);

            //    if (conn != null)
            //    {
            //        MessageBox.Show("Yazarkasa bağlantısı sağlanamadı", "Dikkat");
            //        //btnConnect.Text = FormMessage.DISCONNECT;
            //    }
            //}
        }


        private void frmAnaForm_Load(object sender, EventArgs e)
        {

         

            // label2.Text = frmAnaForm.adisyonNo;



            //label1.Text=Sabitler.PROGRAM_VERSIYON;
            sqlCon.ConnectionString = baglanti.adres2();


            gonderildisayisi();
            
            adisyonsayisi();

            basilanadisyonsayisi();
         
            Urunsayisi();
          
            LogoVeYetkiGetir();
    
            HizmetBedeliVarmi();
    
            Konfeksiyonmu();
            CihazListesiniYukle();
            if(yazarkasavarmi=="1")
                XmlOkuyazarkasa();
            if (yazarkasavarmi == "2")
                XmlOkuyazarkasa();

            if (frmAnaForm.sirket_yemek_sepeti_var == "1")
            {
                // tmryemeksepetikontrol.Enabled = true;
                timer1.Enabled = true;
                yemsep.Visible = true;
            }
            else
            {
                yemsep.Visible = false;
                timer1.Enabled = false;
            }


            if (acilisKontrol == true)
            {
                kullaniciIslem = "100";
                frmKullaniciGiris frmKull = new frmKullaniciGiris();
                frmKull.ShowDialog();// Dialog();
                if (frmKull.DialogResult == DialogResult.OK)
                {
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "1", btnAdisyon, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "4", btnPaket, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "5", btnHizliSatis, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "6", btnHesapKapat, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "7", btnUrunEkle, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "8", btnGonder, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "9", btnGuncelle, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "10", btnFisBas, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "11", btnIndirim, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "12", btnHesapAktar, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "13", btnAdisyonParcala, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "14", btnIade, "1");

                }

                else
                {
                    Application.Exit();
                }

                
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "select * from kullanici where kullanici_id=@1";
                sqlCmd.Parameters.Clear();
                sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.aciliskullanici;
                SqlDataReader SQLRDR = sqlCmd.ExecuteReader();
                if (SQLRDR.Read())
                {
                    lblkulad.Text = "Aktif kullanıcı: " + SQLRDR["kullanici_ad"].ToString();
                    if (SQLRDR["kullanici_tur"].ToString() == "1" || SQLRDR["kullanici_tur"].ToString() == "2")
                    {
                       
                    }
                    else
                    {
                        tabControl1.TabPages.Remove(tabPage2);
                    }
                }
                else
                {
                    lblkulad.Text = "";
                }
                sqlCon.Close();
                SQLRDR.Dispose();

            }


            // Müşteri ekranı login sormasın: RESISFRONT aktif kullanıcıyı API'ye bildir.
            if (CustomerDisplayService.IsEnabled && !string.IsNullOrWhiteSpace(kullaniciId) && int.TryParse(kullaniciId, out var aktifKid))
            {
                _ = Task.Run(async () =>
                {
                    try
                    {
                        var svc = new CustomerDisplayService();
                        await svc.AktifKullaniciBildirAsync(aktifKid).ConfigureAwait(false);
                    }
                    catch
                    {
                    }
                });
            }

            butonKonumlandir();
            if (konfeksiyon == "0")
            {
                //CALLER ID İÇİN YETKİ VARSA, CALLER ID NESNESİNİ BAŞLAT VE CALLER ID FORMUNU OLUŞTUR FAKAT TRANSPARAN OLSUN
                if (callerIdTakip == true)
                {

                    CallerIDEvent1 = new _CallerID(CallerID);
                    SignalEvent1 = new _Signal(Signal);

                    SetEvents(CallerIDEvent1, SignalEvent1);





                    //  callerId.Start();
                    frmCallerId frm = new frmCallerId();
                    frm.Opacity = 0;
                    frm.Show();
                    callerIdForm = frm;
                    callerIdFormX = this.Width / 2;
                    callerIdFormY = this.Height / 2;//- callerIdForm.Height+50;

                    //frm.StartPosition = FormStartPosition.CenterScreen;
                }
                KatDoldur();
                MasaDoldur();

                //ADİSYON İZLEME FORMUNU OLUŞTUR FAKAT TRANSPARAN OLSUN
                frmAdisyonIzleme frm2 = new frmAdisyonIzleme();

                frm2.Opacity = 0;

                frm2.Show();
                adisyonIzlemeForm = frm2;

                this.Activate();

                XmlOku();
            }
            else
            {
                frmHizliSatis frm = new frmHizliSatis();
                frm.ShowDialog();
            }
            try
            {
                islemAcilis = Veritabani.ExecuteScalar("select sirket_aciklama from sirket_tbl").ToString();
                if (islemAcilis == "1")
                {
                    frmHizliSatis frm = new frmHizliSatis();
                    frm.ShowDialog();
                }
            }
            catch { }
            //baglanti.versiyon = "1.9.9.97-A";
            UpdateVersionLabel();

            //pctLogoResis.Visible = false;

            CPResponse.Bridge = this;

        }

        private void Signal([MarshalAs(UnmanagedType.BStr)] string DeviceModel, [MarshalAs(UnmanagedType.BStr)] string DeviceSerial, int Signal1, int Signal2, int Signal3, int Signal4)
        {


            string temp = "";


            temp = DeviceModel + " - " + DeviceSerial;

            if (temp.Length < 5)
            {
                temp = "No connection";
            }

            lblcihazid.Text = temp;




        }

        private void UpdateVersionLabel()
        {
            label1.Text = baglanti.versiyon;
            label1.ForeColor = SystemColors.ControlText; // Varsayılan renk

            if (yazarkasavarmi != "3")
            {
                // Beko değilse bağlantı durumunu kontrol et
                string connectionStatus = GetBekoConnectionStatus();
                if (!string.IsNullOrEmpty(connectionStatus))
                {
                    label1.Text = baglanti.versiyon + " | " + connectionStatus;
                    // Bağlantı durumuna göre renk ayarla
                    if (connectionStatus.Contains("Bağlı") && !connectionStatus.Contains("Değil"))
                    {
                        label1.ForeColor = Color.Green;
                    }
                    else if (connectionStatus.Contains("Bağlı Değil"))
                    {
                        label1.ForeColor = Color.Red;
                    }
                }
                return;
            }

            string bekoVersion = GetBekoDllVersion();
            string connectionStatusBeko = GetBekoConnectionStatus();
            
            string versionText = baglanti.versiyon;
            if (!string.IsNullOrEmpty(bekoVersion))
            {
                versionText += " | Beko " + bekoVersion;
            }
            if (!string.IsNullOrEmpty(connectionStatusBeko))
            {
                versionText += " | " + connectionStatusBeko;
                // Bağlantı durumuna göre renk ayarla
                if (connectionStatusBeko.Contains("Bağlı") && !connectionStatusBeko.Contains("Değil"))
                {
                    label1.ForeColor = Color.Green;
                }
                else if (connectionStatusBeko.Contains("Bağlı Değil"))
                {
                    label1.ForeColor = Color.Red;
                }
            }
            
            label1.Text = versionText;
        }

        private string GetBekoConnectionStatus()
        {
            try
            {
                // IntegrationHub'dan bağlantı durumunu kontrol et
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string dllPath = Path.Combine(baseDir, "IntegrationHub.dll");
                
                if (File.Exists(dllPath))
                {
                    Assembly assembly = Assembly.LoadFrom(dllPath);
                    Type posCommType = assembly.GetType("IntegrationHub.POSCommunication", throwOnError: false);
                    
                    if (posCommType != null)
                    {
                        // POSCommunication instance'ını al
                        PropertyInfo instanceProp = posCommType.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
                        if (instanceProp != null)
                        {
                            object instance = instanceProp.GetValue(null);
                            if (instance != null)
                            {
                                MethodInfo getActiveDeviceMethod = instance.GetType().GetMethod("getActiveDeviceIndex", BindingFlags.Public | BindingFlags.Instance);
                                if (getActiveDeviceMethod != null)
                                {
                                    object result = getActiveDeviceMethod.Invoke(instance, null);
                                    int deviceIndex = result != null ? Convert.ToInt32(result) : -1;
                                    
                                    if (deviceIndex > 0)
                                    {
                                        return "● Bağlı";
                                    }
                                    else
                                    {
                                        return "● Bağlı Değil";
                                    }
                                }
                            }
                        }
                        else
                        {
                            // Alternatif: GetActiveDeviceIndex metodunu dene
                            MethodInfo getActiveDeviceMethod = posCommType.GetMethod("getActiveDeviceIndex", BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
                            if (getActiveDeviceMethod != null)
                            {
                                object instance = Activator.CreateInstance(posCommType);
                                object result = getActiveDeviceMethod.Invoke(instance, null);
                                int deviceIndex = result != null ? Convert.ToInt32(result) : -1;
                                
                                if (deviceIndex > 0)
                                {
                                    return "● Bağlı";
                                }
                                else
                                {
                                    return "● Bağlı Değil";
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Hata durumunda boş döndür
            }
            
            return string.Empty;
        }

        private string GetBekoDllVersion()
        {
            try
            {
                string dllPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Bukka.PosIntegration.dll");
                if (!File.Exists(dllPath))
                {
                    return string.Empty;
                }

                FileVersionInfo info = FileVersionInfo.GetVersionInfo(dllPath);
                return string.IsNullOrEmpty(info.FileVersion) ? info.ProductVersion : info.FileVersion;
            }
            catch
            {
                return string.Empty;
            }
        }






        public static string islemAcilis = "";
        private void Konfeksiyonmu()
        {
            //try
            //{
                if (sqlCon.State == ConnectionState.Open)
                {
                    sqlCon.Close();
                }
                sqlCon.Open();
                sqlCom.CommandText = "SELECT * FROM sirket_tbl";
                SqlDataReader sirket = sqlCom.ExecuteReader();
                if (sirket.Read())
                {
                    //try
                    //{
                        sirket_yemek_sepeti_var = sirket["sirket_yem_sep_durum"].ToString();
                        yemeksepeti_kuladi = sirket["sirket_yem_sep_user"].ToString();
                        yemeksepeti_sifre = sirket["sirket_yem_sep_pass"].ToString();
                        konfeksiyon = sirket["sirket_konfeksiyon"].ToString();
                        sirket_ozel_fiyat = sirket["sirket_ozel_fiyat"].ToString();
                        cafemi = sirket["sirket_tip"].ToString();
                        ekozelliktip = sirket["sirket_ozellik_tip"].ToString();
                        indirim_uye_kapat = sirket["sirket_kat_uye_indirim"].ToString();
                        com_durum = sirket["sirket_com1"].ToString();
                        yazar_kasa_varmi = "0"; 
                        Terazi_kasa_varmi= sirket["sirket_yazar_kasa"].ToString();
                        com_baud = sirket["sirket_com_baund"].ToString();
                        com_com = sirket["sirket_com_port"].ToString();
                        com_data = sirket["sirket_com_data"].ToString();
                        com_stop = sirket["sirket_com_stop"].ToString();
                        com_verify = sirket["sirket_com_verify"].ToString();
                        adisyon2kere = sirket["sirket_adisyon2"].ToString();
                        sirket_departman = sirket["sirket_departman"].ToString();
                        CustomerDisplayService.RefreshFromSirketReader(sirket);
                        sirket_customer_durum = sirket["sirket_customer_durum"].ToString();
                sirket_yazarkasa_limit = sirket["sirket_yazarkasa_limit"].ToString();
                        // ipadresyazarkasa = sirket["sirket_yazarkasa_ip"].ToString();
                        // portyazarkasa = sirket["sirket_yazarkasa_port"].ToString();
                        yazarkasavarmi = sirket["sirket_yazarkasa_varmi"].ToString();
                yazarkasaaktif= sirket["sirket_yazarkasa_aktif"].ToString();
                sirket_terazi_varmi= sirket["sirket_terazi_varmi"].ToString();
                // terminalid = sirket["sirket_yazarkasa_serialno"].ToString();
                sirket_adisyon_iade= sirket["sirket_adisyon_iade"].ToString();
                if (Terazi_kasa_varmi=="1")
                        {
                            terazi();
                        }
                    //}
                    //catch
                    //{
                    //    konfeksiyon = "0";
                    //    sirket_ozel_fiyat = "0";
                    //    cafemi = "0";
                    //    ekozelliktip = "0";
                    //    yazar_kasa_varmi = "0";
                    //    com_durum = "0";
                    //}
                }
                else
                {
                    CustomerDisplayService.RefreshFromSirket(null, null);
                    konfeksiyon = "0";
                    sirket_ozel_fiyat = "0";
                    cafemi = "0";
                    ekozelliktip = "0";
                }
            //}
            //catch
            //{
            //    konfeksiyon = "0";
            //    sirket_ozel_fiyat = "0";
            //    cafemi = "0";
            //    ekozelliktip = "0";
            //}
        }

        private void terazi()
        {
            sqlCon.Close();
            sqlCon.ConnectionString = baglanti.adres2();

            sqlCon.Close();
            sqlCon.Open();
            SqlCommand sqlCom = new SqlCommand();
            sqlCom.Connection = sqlCon;
            sqlCom.CommandText = "SELECT port_adi " +
                " FROM tbl_yazarkasa_settings";
            SqlDataReader dr2 = sqlCom.ExecuteReader();
            if (dr2.Read())
            {
                port = dr2["port_adi"].ToString();
             
                sqlCon.Close();
            }

        }



        private void HizmetBedeliVarmi()
        {
            try
            {
                if (sqlCon.State == ConnectionState.Open)
                {
                    sqlCon.Close();
                }
                sqlCon.Open();
                sqlCom.CommandText = "SELECT arg1 FROM tbl_tanim_alt where tnm_alt_tanim_id='36' and tnm_alt_durum='1'";
                SqlDataReader hizmet = sqlCom.ExecuteReader();
                if (hizmet.Read())
                {
                    try
                    {
                        servisbedeli = hizmet["arg1"].ToString();
                    }
                    catch
                    {
                        servisbedeli = "0";
                    }
                }
                else
                {
                    servisbedeli = "0";
                }
            }
            catch
            {
                servisbedeli = "0";
            }
        }

        private void ScreenSaver()
        {
            //frmWait FRM = new frmWait();
            //FRM.ShowDialog();
        }

        private void XmlOku()
        {
            try
            {
                DataSet dsxml = new DataSet();
                //dsxml.ReadXml("C:/ResisRaporlar/1.xml",System.Data.XmlReadMode.ReadSchema);

                //DataTable print2 = new DataTable();
                //dsxml.Tables.Add(print2);
                //print2.Columns.Add("ProPrinters");
                System.IO.FileStream myFileStream = new System.IO.FileStream("C:/Program Files/Fayda Resis/print.xml", System.IO.FileMode.Open);
                System.Xml.XmlTextReader myXmlReader = new System.Xml.XmlTextReader(myFileStream);
                dsxml.ReadXml(myXmlReader, XmlReadMode.ReadSchema);
                myXmlReader.Close();

                for (int f = 0; f < dsxml.Tables[0].Rows.Count; f++)
                {
                    #region printerları değişkene ata
                    if (f == 0)
                    {
                        spr1 = dsxml.Tables[0].Rows[f]["ProPrinters"].ToString();
                    }
                    if (f == 1)
                    {
                        spr2 = dsxml.Tables[0].Rows[f]["ProPrinters"].ToString();
                    }
                    if (f == 2)
                    {
                        spr3 = dsxml.Tables[0].Rows[f]["ProPrinters"].ToString();
                    }
                    if (f == 3)
                    {
                        spr4 = dsxml.Tables[0].Rows[f]["ProPrinters"].ToString();
                    }
                    if (f == 4)
                    {
                        spr5 = dsxml.Tables[0].Rows[f]["ProPrinters"].ToString();
                    }
                    if (f == 5)
                    {
                        spr6 = dsxml.Tables[0].Rows[f]["ProPrinters"].ToString();
                    }
                    if (f == 6)
                    {
                        spr7 = dsxml.Tables[0].Rows[f]["ProPrinters"].ToString();
                    }
                    if (f == 7)
                    {
                        spr8 = dsxml.Tables[0].Rows[f]["ProPrinters"].ToString();
                    }
                    if (f == 8)
                    {
                        spr9 = dsxml.Tables[0].Rows[f]["ProPrinters"].ToString();
                    }
                    if (f == 9)
                    {
                        spr10 = dsxml.Tables[0].Rows[f]["ProPrinters"].ToString();
                    }
                    if (f == 10)
                    {
                        ads1 = dsxml.Tables[0].Rows[f]["ProPrinters"].ToString();
                    }
                    if (f == 11)
                    {
                        ads2 = dsxml.Tables[0].Rows[f]["ProPrinters"].ToString();
                    }
                    else { }
                   
                    #endregion
                }

            }
            catch
            {
                MessageBox.Show("Lütfen Arka Yüzden Yazıcı Ayarlarını Yapınız.");
            }

        }

        public static void Yenile()
        {

        }

        private void gonderildisayisi()
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.Parameters.Clear();
            sqlCmd.CommandText = "select count(sip_temp_id) as gonderildisayi from sip_temp_tbl where sip_temp_durum='1' and sip_temp_pda_gonder>'0'";
            SqlDataReader drgond = sqlCmd.ExecuteReader();
            if (drgond.Read())
            {
                gonderildisayi = drgond["gonderildisayi"].ToString();
            }
            else
            {
                gonderildisayi = "0";
            }
        }

        private void adisyonsayisi()
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.Parameters.Clear();
            sqlCmd.CommandText = "select count(sip_detay_id) as adisyonsayi from sip_detay_tbl where sip_detay_hesap_tipi='0'";
            SqlDataReader drgond = sqlCmd.ExecuteReader();
            if (drgond.Read())
            {
                adisyonsayi = drgond["adisyonsayi"].ToString();
            }
            else
            {
                adisyonsayi = "0";
            }
        }

        private void basilanadisyonsayisi()
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.Parameters.Clear();
            sqlCmd.CommandText = "select count(sip_detay_id) as adisyonsayi from sip_detay_tbl where sip_detay_hesap_tipi='0' and sip_detay_alt_adisyon='1'";
            SqlDataReader drgond = sqlCmd.ExecuteReader();
            if (drgond.Read())
            {
                basilanadisyon = drgond["adisyonsayi"].ToString();
            }
            else
            {
                basilanadisyon = "0";
            }
        }
        ////private void Guncelle()
        ////{

        ////}
        private void LogoVeYetkiGetir()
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
                try
                {
                    if (dr["sirket_logo_adres"].ToString() != "")
                    {
                        pctLogo.Image = Image.FromFile(dr["sirket_logo_adres"].ToString());
                        pctLogoResis.Visible = true;
                    }
                    else
                    {
                        pctLogo.Image = RESISFRONT.Properties.Resources.resis41;
                        pctLogoResis.Visible = false;
                    }
                }
                catch
                {
                    pctLogo.Image = RESISFRONT.Properties.Resources.resis41;
                    pctLogoResis.Visible = false;
                }

                #region PAKET İŞLEMİNE YETKİSİ VAR MI?
                if (dr["sirket_paket_islem"].ToString() == "1")
                {
                    btnPaket.Visible = true;
                }
                else
                {
                    btnPaket.Visible = false;

                }
                #endregion
                #region HIZLI SATIŞ İŞLEMİNE YETKİSİ VAR MI?
                if (dr["sirket_hizli_satis_islem"].ToString() == "1")
                {
                    btnHizliSatis.Visible = true;
                }
                else
                {
                    btnHizliSatis.Visible = false;
                }
                #endregion
                #region KREDİ KARTI İÇİN AYRINTI SORULSUN MU?
                if (dr["sirket_kredi_ayrinti"].ToString() == "1")
                {
                    krediAyrintili = true;
                }
                #endregion
                #region YEMEK ÇEKİ İÇİN AYRINTI SORULSUN MU?
                if (dr["sirket_cek_ayrinti"].ToString() == "1")
                {
                    cekAyrintili = true;
                }
                #endregion
                #region CALLER ID İŞLEMİ YAPILACAK MI?
                if (dr["sirket_caller_id"].ToString() == "1")
                {
                    callerIdTakip = true;
                }
                #endregion
                #region KULLANICI SORMA İŞLEMİ NASIL OLSUN?
                if (dr["sirket_onyuz_kullanici_kontrol"].ToString() == "0" || dr["sirket_onyuz_kullanici_kontrol"].ToString() == "2")
                {
                    acilisKontrol = true;
                    if (dr["sirket_onyuz_kullanici_kontrol"].ToString() == "2")
                    {
                        KuverKullanici = false;
                    }
                }
                else
                {
                    acilisKontrol = false;
                }
                #endregion
                #region TELEFON ALAN KODU NE?
                TelefonAlanKod = dr["sirket_alan_kod"].ToString();
                CustomerDisplayService.RefreshFromSirketReader(dr);
                sirket_customer_durum = dr["sirket_customer_durum"].ToString();
                #endregion
                #region HIZLI SATIŞTA ADİSYON KESİLECEK Mİ?
                adisyonKes = false;
                if (dr["sirket_adisyon_kes"].ToString() == "1")
                {
                    adisyonKes = true;
                }
                #endregion
                #region İADE İŞLEMLERİNDE FORM BASILACAK MI?
                iadeFormBas = false;
                if (dr["sirket_iade_form_bas"].ToString() == "1")
                {
                    iadeFormBas = true;
                }
                #endregion
                #region PAKET İŞLEMİNE YETKİSİ VAR MI?
                onyuzkisayol = true;
                if (dr["sirket_on_yuz_kisayol"].ToString() == "1")
                {
                    onyuzkisayol = true;
                }
                else
                {
                    onyuzkisayol = false;

                }
                #endregion

            }
            sqlCon.Close();
            dr.Close();
        }
        public bool KuverKullanici = true;
        private void butonKonumlandir()
        {
            // Konumlar AnaSayfaTabPageButonlariYerles ile 5 sütunlu ızgara üzerinden verilir.
        }


        private void AdisyonEkranGoster(object sender, EventArgs e)
        {
            ////adisyonIzlemeForm.Opacity = 1;
            ////adisyonIzlemeForm.Activate();
        }

        private void AdisyonEkranGizle(object sender, EventArgs e)
        {
            ////if (adisyonIzlemeForm.Opacity != 1)
            ////{
            ////    adisyonIzlemeForm.Opacity = 0;
            ////    // adisyonIzlemeForm.Activate();
            ////}
        }

        private void AdisyonEkranGosterSeffaf(object sender, EventArgs e)
        {
            ////if (((Button)sender).BackColor != Color.Transparent)
            ////{
            ////    adisyonIzlemeForm.Opacity = 0.5;
            ////    int XX = 0;
            ////    int YY = 0;
            ////    if (MousePosition.X + adisyonIzlemeForm.Width > 1024)
            ////    {
            ////        XX = MousePosition.X-20 - adisyonIzlemeForm.Width;
            ////    }
            ////    else
            ////    {
            ////        XX = MousePosition.X + 10;
            ////    }
            ////    if (MousePosition.Y + adisyonIzlemeForm.Height > 768)
            ////    {
            ////        YY = 768 - adisyonIzlemeForm.Height;
            ////    }
            ////    else
            ////    {
            ////        YY = MousePosition.Y + 10;
            ////    }

            ////    adisyonIzlemeForm.Location = new Point(XX, YY);
            ////    //adisyonIzlemeForm.Location = new Point(650, 0);
            ////    adisyonIzlemeForm.Activate();
            ////}
            ////else
            ////{
            ////    adisyonIzlemeForm.Opacity = 0;
            ////}
        }

        private void birim_evrak_dok(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
         

        }
        private void button1_Click(object sender, EventArgs e)
        {


            // MessageBox.Show(deger);
            printDocument3.DefaultPageSettings.Landscape = false;

            //// // Measure string.

            ////// stringSize = e.Graphics.MeasureString(measureString, stringFont);


            baglanti.sqlCumlesiYolla("update masa_tbl set masa_ad=masa_eski_ad");
            Close();



        }
       
        private void button1_MouseUp(object sender, MouseEventArgs e)
        {
            btnCikis.BackgroundImage = RESISFRONT.Properties.Resources.cikis1;
        }

        private void button1_MouseDown(object sender, MouseEventArgs e)
        {
            btnCikis.BackgroundImage = RESISFRONT.Properties.Resources.cikis2;
        }

        private void pnKat_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (adisyonNo != "0")
            {
                if (acilisKontrol == false)
                {
                    kullaniciIslem = "1";//indirim
                    frmKullaniciGiris frm = new frmKullaniciGiris();
                    frm.ShowDialog();
                }
                else
                {
                    frmIndirim frm = new frmIndirim();
                    frm.ShowDialog();
                }

            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("ACIK_MASA_SECIN"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            Renklendir();
        }

        private void button13_MouseUp(object sender, MouseEventArgs e)
        {
            btnIndirim.BackgroundImage = RESISFRONT.Properties.Resources.indirim1;
        }

        private void button13_MouseDown(object sender, MouseEventArgs e)
        {
            btnIndirim.BackgroundImage = RESISFRONT.Properties.Resources.indirim2;
        }

        private void btnKatGoster_Click(object sender, EventArgs e)
        {
            //if (pnKat.Height == 23)
            //{
            //    ////int hizz = 1;
            //    ////do
            //    ////{
            //    ////    pnKat.Height = pnKat.Height + hizz;
            //    ////    hizz = hizz + 5;//1
            //    ////    pnKat.Refresh();
            //    ////} while (pnKat.Height <= katYukseklik);//100
            pnKat.Height = katYukseklik;//100;
            //}
            //else
            //{
            ////int hizz = 1;
            ////do
            ////{
            ////    pnKat.Height = pnKat.Height - hizz;
            ////    hizz = hizz + 5;
            ////    pnKat.Refresh();
            ////    //tbkat.Refresh();
            ////} while (pnKat.Height >= 27);
            // pnKat.Height = 23;
            //}
        }


        private void tbkat_TabIndexChanged(object sender, EventArgs e)
        {

        }

        private void pnKat_MouseLeave(object sender, EventArgs e)
        {
            //if (MousePosition.Y >= pnKat.Height)
            //{
            //    int hizz = 1;
            //    do
            //    {
            //        pnKat.Height = pnKat.Height - hizz;
            //        hizz = hizz + 5;
            //        pnKat.Refresh();
            //        //tbkat.Refresh();
            //    } while (pnKat.Height >= 27);
            //    pnKat.Height = 23;
            // }
        }

        private void button12_MouseUp(object sender, MouseEventArgs e)
        {
            //(sender as Button).BackgroundImage = RESISFRONT.Properties.Resources.duragan4;
        }

        private void button12_MouseDown(object sender, MouseEventArgs e)
        {
          //  (sender as Button).BackgroundImage = RESISFRONT.Properties.Resources.basili4;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Bilgi tablosu formu sol üstü[(mousepoint pixel -bilgi formu genişliği) sıfır ise sağ üstü] tuşun merkezine yerleşecek şekilde ve opacity 0.5 olacak şekilde gözücek 
            // Bilgi tablosuna tıklanınca opacity 1 olacak
            // Tabsayfaındada boşluğa tıklayınca bilgi formu kaybolacak
        }



        private void button8_MouseUp(object sender, MouseEventArgs e)
        {
            btnPaket.BackgroundImage = RESISFRONT.Properties.Resources.paket1;
        }

        private void button8_MouseDown(object sender, MouseEventArgs e)
        {
            btnPaket.BackgroundImage = RESISFRONT.Properties.Resources.paket2;
        }

        private void button7_MouseUp(object sender, MouseEventArgs e)
        {
            btnHizliSatis.BackgroundImage = RESISFRONT.Properties.Resources.hizli1;
        }

        private void button7_MouseDown(object sender, MouseEventArgs e)
        {
            btnHizliSatis.BackgroundImage = RESISFRONT.Properties.Resources.hizli2;
        }

        private void button4_MouseUp(object sender, MouseEventArgs e)
        {
            btnFisBas.BackgroundImage = RESISFRONT.Properties.Resources.fisb1;
        }

        private void button4_MouseDown(object sender, MouseEventArgs e)
        {
            btnFisBas.BackgroundImage = RESISFRONT.Properties.Resources.fisb2;
        }

        private void button11_MouseDown(object sender, MouseEventArgs e)
        {
            btnUrunEkle.BackgroundImage = RESISFRONT.Properties.Resources.urunn2;
        }

        private void button11_MouseUp(object sender, MouseEventArgs e)
        {
            btnUrunEkle.BackgroundImage = RESISFRONT.Properties.Resources.urunn1;
        }

        private void button3_MouseUp(object sender, MouseEventArgs e)
        {
            btnGonder.BackgroundImage = RESISFRONT.Properties.Resources.gonder1;
        }

        private void button3_MouseDown(object sender, MouseEventArgs e)
        {
            btnGonder.BackgroundImage = RESISFRONT.Properties.Resources.gonder2;
        }

        private void button5_MouseUp(object sender, MouseEventArgs e)
        {
            btnGuncelle.BackgroundImage = RESISFRONT.Properties.Resources.gunc1;
        }

        private void button5_MouseDown(object sender, MouseEventArgs e)
        {
            btnGuncelle.BackgroundImage = RESISFRONT.Properties.Resources.gunc2;
        }

        private void button10_MouseUp(object sender, MouseEventArgs e)
        {
            btnHesapKapat.BackgroundImage = RESISFRONT.Properties.Resources.hesapk1;
        }

        private void button10_MouseDown(object sender, MouseEventArgs e)
        {
            btnHesapKapat.BackgroundImage = RESISFRONT.Properties.Resources.hesapk2;
        }

        private void button14_MouseDown(object sender, MouseEventArgs e)
        {
            btnAdisyonParcala.BackgroundImage = RESISFRONT.Properties.Resources.adpar2;
        }

        private void button14_MouseUp(object sender, MouseEventArgs e)
        {
            btnAdisyonParcala.BackgroundImage = RESISFRONT.Properties.Resources.adpar1;
        }

        private void button9_MouseDown(object sender, MouseEventArgs e)
        {
            btnHesapAktar.BackgroundImage = RESISFRONT.Properties.Resources.hesapa2;
        }

        private void button9_MouseUp(object sender, MouseEventArgs e)
        {
            btnHesapAktar.BackgroundImage = RESISFRONT.Properties.Resources.hesapa1;
        }

        private void button2_MouseUp(object sender, MouseEventArgs e)
        {
            btnIade.BackgroundImage = RESISFRONT.Properties.Resources.iade1;
        }

        private void button2_MouseDown(object sender, MouseEventArgs e)
        {
            btnIade.BackgroundImage = RESISFRONT.Properties.Resources.iade2;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            //////MessageBox.Show(frmAnaForm.adisyonNo);
            //TÜM MASALARI DEAKTİF YAP
            for (int s = 0; s < tbkat.SelectedTab.Controls.Count; s++)
            {
                ((Button)tbkat.SelectedTab.Controls[s]).FlatAppearance.BorderSize = 0;
            }
            aktifMasaId = "";
            adisyonNo = "0";

            //AÇILIŞTA KONTROL YAPILMADIYSA, ŞİMDİ YAP
            if (acilisKontrol == false)
            {
                kullaniciIslem = "6";//paket
                frmKullaniciGiris frm = new frmKullaniciGiris();
                frm.Show();
            }
            else
            {
                frmPaket frm = new frmPaket();
                frmAnaForm.paketForm = frm;
                frm.ShowDialog();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            //TÜM MASALARI DEAKTİF YAP
            try
            {
                for (int s = 0; s < tbkat.SelectedTab.Controls.Count; s++)
                {
                    ((Button)tbkat.SelectedTab.Controls[s]).FlatAppearance.BorderSize = 0;
                }
                aktifMasaId = "";
                adisyonNo = "0";
            }
            catch { }
            if (acilisKontrol == false)
            {
                kullaniciIslem = "5";//paket
                frmKullaniciGiris frm = new frmKullaniciGiris();
                frm.ShowDialog();
            }
            else
            {
                frmHizliSatis frm = new frmHizliSatis();
                frm.ShowDialog();

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //if (acilisKontrol == false)
            //{
            //    kullaniciIslem = "7";//FİŞ BASIM
            //    frmKullaniciGiris frm = new frmKullaniciGiris();
            //    frm.ShowDialog();
            //}
            //else
            //{
            //frmFisBas frm = new frmFisBas();
            //frm.ShowDialog();


            if (aktifMasaId != "")
            {
                pnladdegis.Visible = true;
            }
            // }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            if (aktifMasaId != "")
            {
                yaz();
                // Renklendir();

                int aktifTabId;// = tbkat.SelectedTab.Tag; ;
                if (tabid == "1")
                {
                    aktifTabId = 1;
                }
                else
                {
                    try
                    {
                        aktifTabId = Convert.ToInt16(tbkat.SelectedTab.Tag);
                    }
                    catch
                    {
                        aktifTabId = Convert.ToInt32(lblTab.Text);
                    }

                }
                Renklendir();
                ////KatDoldur();
                ////TabAc(aktifTabId);
                //MasaDoldur();

            }
            Renklendir();
        }

        private void button16_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_MouseEnter(object sender, EventArgs e)
        {

        }

        private void tbkat_MouseEnter(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click_1(object sender, EventArgs e)
        {

        }

        private void tabPage1_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void panel2_MouseMove(object sender, MouseEventArgs e)
        {
        }

        private void tbkat_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void AnaSayfaPastelMasaTemasi()
        {
            try
            {
                if (panel2 != null)
                    panel2.BackColor = AnaSayfaPastelPanel;
                if (pnKat != null)
                {
                    pnKat.BackgroundImage = null;
                    pnKat.BackColor = AnaSayfaPastelKatBandi;
                    pnKat.ForeColor = Color.White;
                }
                if (tbkat != null)
                {
                    tbkat.BackColor = AnaSayfaPastelMasaUstu;
                    for (int i = 0; i < tbkat.TabPages.Count; i++)
                    {
                        TabPage tp = tbkat.TabPages[i];
                        tp.BackgroundImage = null;
                        tp.BackColor = AnaSayfaPastelMasaUstu;
                        tp.UseVisualStyleBackColor = false;
                    }
                }
                if (panel1 != null)
                    panel1.BackColor = Color.FromArgb(245, 248, 252);
                if (panel4 != null)
                    panel4.BackColor = Color.FromArgb(242, 246, 252);
                if (tabControl1 != null)
                    tabControl1.BackColor = Color.FromArgb(238, 244, 252);
                if (tabPage1 != null)
                {
                    tabPage1.BackColor = Color.FromArgb(236, 242, 250);
                    tabPage1.UseVisualStyleBackColor = false;
                }
                if (tabPage2 != null)
                {
                    tabPage2.BackColor = Color.FromArgb(236, 242, 250);
                    tabPage2.UseVisualStyleBackColor = false;
                }
                if (label1 != null)
                    label1.BackColor = Color.FromArgb(220, 232, 245);
            }
            catch
            {
            }
        }

        /// <summary>Alt menü: pastel zemin, tümünde koyu gri yazı.</summary>
        private bool AnaSayfaAltMenuButonRenkleri(Button b, out Color bg, out Color fg)
        {
            fg = Color.FromArgb(50, 50, 50);
            bg = Color.FromArgb(200, 205, 210);

            if (b == null)
                return false;

            if (b == btnAdisyon) { bg = Color.FromArgb(174, 198, 207); return true; }
            if (b == btnPaket) { bg = Color.FromArgb(175, 213, 169); return true; }
            if (b == btnHizliSatis) { bg = Color.FromArgb(255, 179, 128); return true; }
            if (b == btnIade) { bg = Color.FromArgb(197, 176, 213); return true; }
            if (b == btnHesapKapat) { bg = Color.FromArgb(255, 179, 179); return true; }
            if (b == btnUrunEkle) { bg = Color.FromArgb(162, 210, 198); return true; }
            if (b == btnGonder) { bg = Color.FromArgb(176, 190, 197); return true; }
            if (b == btnGuncelle) { bg = Color.FromArgb(255, 213, 153); return true; }
            if (b == btnIndirim) { bg = Color.FromArgb(255, 171, 145); return true; }
            if (b == btnAdisyonParcala) { bg = Color.FromArgb(179, 196, 207); return true; }
            if (b == btnHesapAktar) { bg = Color.FromArgb(163, 217, 207); return true; }
            if (b == btnFisBas) { bg = Color.FromArgb(210, 215, 211); return true; }
            if (b == btnnot) { bg = Color.FromArgb(255, 223, 153); return true; }
            if (b == btnCikis) { bg = Color.FromArgb(220, 198, 224); return true; }

            if (b == btnmasaac) { bg = Color.FromArgb(188, 208, 218); return true; }
            if (b == yemsep) { bg = Color.FromArgb(183, 222, 199); return true; }

            if (b == btngider) { bg = Color.FromArgb(214, 199, 189); return true; }
            if (b == button7) { bg = Color.FromArgb(208, 195, 225); return true; }
            if (b == button8) { bg = Color.FromArgb(189, 214, 204); return true; }
            if (b == btnzraporu) { bg = Color.FromArgb(176, 200, 228); return true; }
            if (b == btnKuberDegistir) { bg = Color.FromArgb(218, 208, 198); return true; }

            return false;
        }

        private void AnaSayfaPastelKomutButonuStil(Button b)
        {
            if (b == null)
                return;
            if (!AnaSayfaAltMenuButonRenkleri(b, out Color bg, out Color fg))
                return;

            b.BackgroundImage = null;
            b.Image = null;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.UseVisualStyleBackColor = false;
            b.BackColor = bg;
            b.ForeColor = fg;
            b.Font = new Font("Verdana", 9f, FontStyle.Bold, GraphicsUnit.Point);
            b.TextAlign = ContentAlignment.MiddleCenter;
            b.AutoSize = false;
            b.AutoEllipsis = false;
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Light(bg, 0.2f);
            b.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(bg, 0.06f);
        }

        private void KatCubuguOkButonlariOlustur()
        {
            if (pnKat == null || btnKatSol != null)
                return;
            Color okKoyu = Color.FromArgb(44, 62, 80);
            Color okSagRenk = Color.FromArgb(52, 73, 94);

            btnKatSol = new Button();
            btnKatSol.Name = "btnKatSol";
            btnKatSol.Text = "<";
            btnKatSol.Size = new Size(36, 36);
            btnKatSol.FlatStyle = FlatStyle.Flat;
            btnKatSol.FlatAppearance.BorderSize = 0;
            btnKatSol.BackColor = okKoyu;
            btnKatSol.ForeColor = Color.White;
            btnKatSol.Font = new Font("Verdana", 11f, FontStyle.Bold, GraphicsUnit.Point);
            btnKatSol.UseVisualStyleBackColor = false;
            btnKatSol.Visible = false;
            btnKatSol.Click += btnKatSol_Click;
            pnKat.Controls.Add(btnKatSol);

            btnKatSag = new Button();
            btnKatSag.Name = "btnKatSag";
            btnKatSag.Text = ">";
            btnKatSag.Size = new Size(36, 36);
            btnKatSag.FlatStyle = FlatStyle.Flat;
            btnKatSag.FlatAppearance.BorderSize = 0;
            btnKatSag.BackColor = okSagRenk;
            btnKatSag.ForeColor = Color.White;
            btnKatSag.Font = new Font("Verdana", 11f, FontStyle.Bold, GraphicsUnit.Point);
            btnKatSag.UseVisualStyleBackColor = false;
            btnKatSag.Visible = false;
            btnKatSag.Click += btnKatSag_Click;
            pnKat.Controls.Add(btnKatSag);
        }

        private void btnKatSol_Click(object sender, EventArgs e)
        {
            _katOffset -= 145;
            KatlariYerlestir();
        }

        private void btnKatSag_Click(object sender, EventArgs e)
        {
            _katOffset += 145;
            KatlariYerlestir();
        }

        private void KatlariYerlestir()
        {
            if (pnKat == null)
                return;
            var katBtns = new System.Collections.Generic.List<Button>();
            foreach (Control c in pnKat.Controls)
            {
                if (!(c is Button btn))
                    continue;
                if (btn == btnKatGoster || btn == button1 || btn == button3 || btn == btnKatSol || btn == btnKatSag)
                    continue;
                if (btn.Name != null && btn.Name.StartsWith("btnKat", StringComparison.Ordinal))
                    katBtns.Add(btn);
            }
            katBtns.Sort((a, b) => a.TabIndex.CompareTo(b.TabIndex));

            int katSayisi = katBtns.Count;
            int w = pnKat.ClientSize.Width;
            int toplamGenislik = katSayisi * 145;
            int kullanilabilir = w - 36 - 36 - 72;
            if (kullanilabilir < 0)
                kullanilabilir = 0;

            bool showArrows = katSayisi > 0 && toplamGenislik > kullanilabilir;
            if (!showArrows)
                _katOffset = 0;
            else
            {
                int maxOff = Math.Max(0, toplamGenislik - kullanilabilir);
                if (_katOffset > maxOff)
                    _katOffset = maxOff;
                if (_katOffset < 0)
                    _katOffset = 0;
            }

            for (int i = 0; i < katBtns.Count; i++)
                katBtns[i].Location = new Point(7 - _katOffset + i * 145, 0);

            if (btnKatSol != null)
                btnKatSol.Visible = showArrows;
            if (btnKatSag != null)
                btnKatSag.Visible = showArrows;

            AnaSayfaPastelKatCubuguSagDugmeleriYerlestir();
        }

        /// <summary>Üst şeritte sağdaki X ve − düğmelerini forma göre konumlandırır.</summary>
        private void AnaSayfaPastelKatCubuguSagDugmeleriYerlestir()
        {
            if (pnKat == null)
                return;
            int formW = pnKat.ClientSize.Width;
            if (btnKatSag != null)
            {
                btnKatSag.Size = new Size(36, 36);
                btnKatSag.Location = new Point(formW - 72 - 36, 0);
                btnKatSag.BringToFront();
            }
            if (btnKatSol != null)
            {
                btnKatSol.Size = new Size(36, 36);
                btnKatSol.Location = new Point(formW - 110 - 36, 0);
                btnKatSol.BringToFront();
            }
            if (button1 != null)
            {
                button1.Size = new Size(36, 36);
                button1.Location = new Point(formW - 72, 0);
                button1.BringToFront();
            }
            if (button3 != null)
            {
                button3.Size = new Size(36, 36);
                button3.Location = new Point(formW - 36, 0);
                button3.BringToFront();
            }
        }

        /// <summary>Üst kat şeridi: pnKat + kat adı + sağ küçük düğmeler — koyu lacivert şerit.</summary>
        private void AnaSayfaPastelKatCubuguUygula()
        {
            Color katSerit = AnaSayfaPastelKatBandi;
            Color xKapatZemin = Color.FromArgb(231, 76, 60);
            Color kucultZemin = Color.FromArgb(52, 73, 94);

            if (pnKat != null)
            {
                pnKat.BackgroundImage = null;
                pnKat.BackColor = katSerit;
                pnKat.ForeColor = Color.White;
                pnKat.Height = 36;
            }

            if (btnKatGoster != null)
            {
                btnKatGoster.BackgroundImage = null;
                btnKatGoster.Image = null;
                btnKatGoster.FlatStyle = FlatStyle.Flat;
                btnKatGoster.FlatAppearance.BorderSize = 0;
                btnKatGoster.BackColor = katSerit;
                btnKatGoster.ForeColor = Color.White;
                btnKatGoster.FlatAppearance.MouseOverBackColor = ControlPaint.Light(katSerit, 0.08f);
                btnKatGoster.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(katSerit, 0.04f);
                btnKatGoster.Font = new Font("Verdana", 9f, FontStyle.Bold, GraphicsUnit.Point);
                btnKatGoster.TextAlign = ContentAlignment.MiddleLeft;
                btnKatGoster.Padding = new Padding(8, 0, 0, 0);
                btnKatGoster.UseVisualStyleBackColor = false;
                btnKatGoster.Location = new Point(7, 0);
                btnKatGoster.Size = new Size(180, 36);
                btnKatGoster.Visible = false;
            }

            if (button1 != null)
            {
                button1.BackgroundImage = null;
                button1.Image = null;
                button1.FlatStyle = FlatStyle.Flat;
                button1.FlatAppearance.BorderSize = 0;
                button1.Text = "\u2500";
                button1.BackColor = kucultZemin;
                button1.ForeColor = Color.White;
                button1.FlatAppearance.MouseOverBackColor = ControlPaint.Light(kucultZemin, 0.1f);
                button1.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(kucultZemin, 0.04f);
                button1.Font = new Font("Verdana", 11f, FontStyle.Bold, GraphicsUnit.Point);
                button1.TextAlign = ContentAlignment.MiddleCenter;
                button1.UseVisualStyleBackColor = false;
                button1.Size = new Size(36, 36);
            }

            if (button3 != null)
            {
                button3.BackgroundImage = null;
                button3.Image = null;
                button3.FlatStyle = FlatStyle.Flat;
                button3.FlatAppearance.BorderSize = 0;
                button3.Text = "\u2715";
                button3.BackColor = xKapatZemin;
                button3.ForeColor = Color.White;
                button3.FlatAppearance.MouseOverBackColor = ControlPaint.Light(xKapatZemin, 0.12f);
                button3.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(xKapatZemin, 0.05f);
                button3.Font = new Font("Verdana", 11f, FontStyle.Bold, GraphicsUnit.Point);
                button3.TextAlign = ContentAlignment.MiddleCenter;
                button3.UseVisualStyleBackColor = false;
                button3.Size = new Size(36, 36);
            }

            AnaSayfaPastelKatCubuguSagDugmeleriYerlestir();
        }

        private void AnaSayfaTabPagePastelButonlariUygula()
        {
            Button[] t1 =
            {
                btnAdisyon, btnPaket, btnHizliSatis, btnIade,
                btnHesapKapat, btnUrunEkle, btnGonder, btnGuncelle,
                btnIndirim, btnAdisyonParcala, btnHesapAktar, btnFisBas,
                btnmasaac, btnnot, yemsep, btnCikis,
            };
            for (int i = 0; i < t1.Length; i++)
            {
                if (t1[i] != null)
                    AnaSayfaPastelKomutButonuStil(t1[i]);
            }

            Button[] t2 = { btngider, button7, button8, btnzraporu, btnKuberDegistir };
            for (int i = 0; i < t2.Length; i++)
            {
                if (t2[i] != null)
                    AnaSayfaPastelKomutButonuStil(t2[i]);
            }
        }

        /// <summary>gap / btnW / btnH ile hücre; x = gap + col*(btnW+gap), y = gap + row*(btnH+gap).</summary>
        private static void AnaSayfaAltMenuHucreYerlestir(Button b, int gap, int btnW, int btnH, int r, int c)
        {
            if (b == null)
                return;
            b.Size = new Size(btnW, btnH);
            int x = gap + c * (btnW + gap);
            int y = gap + r * (btnH + gap);
            b.Location = new Point(x, y);
            b.TextAlign = ContentAlignment.MiddleCenter;
            b.UseCompatibleTextRendering = true;
            AnaSayfaTabPageButonFontVeMetin(b, btnW, btnH);
        }

        /// <summary>İçerik yüksekliği tab sayfası alanından büyükse tabControl1 + panel4 + panel1 yüksekliğini artırır.</summary>
        private bool AnaSayfaAltMenuTabIcerikYuksekligiUygula(int neededTabClientHeight)
        {
            if (tabPage1 == null || tabControl1 == null)
                return false;
            if (neededTabClientHeight <= 0)
                return false;
            int cur = tabPage1.ClientSize.Height;
            if (neededTabClientHeight <= cur)
                return false;
            int delta = neededTabClientHeight - cur;
            tabControl1.Height += delta;
            if (panel4 != null)
                panel4.Height += delta;
            if (panel1 != null)
                panel1.Height += delta;
            return true;
        }

        private void AnaSayfaAktifKullaniciEtiketiStil()
        {
            if (lblkulad == null)
                return;
            lblkulad.BackColor = Color.FromArgb(230, 232, 235);
            lblkulad.ForeColor = Color.FromArgb(44, 62, 80);
            lblkulad.Font = new Font("Verdana", 9f, FontStyle.Bold, GraphicsUnit.Point);
            lblkulad.BorderStyle = BorderStyle.FixedSingle;
            lblkulad.AutoSize = true;
        }

        /// <summary>Belirli alt menü butonlarında kısa etiket; diğerlerinde orijinal metin (tek satıra indirgenmiş).</summary>
        private static string AnaSayfaAltMenuButonGosterimMetni(Button b)
        {
            if (b == null)
                return "";
            string n = b.Name ?? "";
            switch (n)
            {
                case "btnHesapKapat":
                    return "H.KAPAT";
                case "btnUrunEkle":
                    return "EKLE";
                case "btnAdisyonParcala":
                    return "DETAY";
                case "btnHesapAktar":
                    return "AKTAR";
                case "btnFisBas":
                    return "AD DEĞİŞ";
                case "btnHizliSatis":
                    return "H.SATIŞ";
                default:
                    return (b.Text ?? "").Replace("\r\n", " ").Replace('\n', ' ').Trim();
            }
        }

        /// <summary>Alt menü hücreleri: Verdana 9 Bold, tek satır, ellipsis kapalı.</summary>
        private static void AnaSayfaTabPageButonFontVeMetin(Button b, int cellW, int cellH)
        {
            if (b == null || cellW < 4 || cellH < 4)
                return;

            b.Text = AnaSayfaAltMenuButonGosterimMetni(b);
            b.Font = new Font("Verdana", 9f, FontStyle.Bold, GraphicsUnit.Point);
            b.TextAlign = ContentAlignment.MiddleCenter;
            b.AutoSize = false;
            b.AutoEllipsis = false;
        }

        private void AnaSayfaTabPageButonlariYerles()
        {
            if (tabPage1 == null || tabPage2 == null)
                return;

            const int gap = 5;
            const int cols = 5;
            const int btnH = 48;

            Button[] t1 =
            {
                btnAdisyon, btnPaket, btnHizliSatis, btnIade, btnHesapKapat,
                btnUrunEkle, btnGonder, btnGuncelle, btnIndirim, btnAdisyonParcala,
                btnHesapAktar, btnFisBas, btnnot, btnCikis, yemsep,
                btnmasaac,
            };
            Button[] t2 = { btngider, button7, button8, btnzraporu, btnKuberDegistir };

            int butonSayisi1 = t1.Length;
            int rows1 = (butonSayisi1 + cols - 1) / cols;
            int panelH1 = gap + rows1 * (btnH + gap) + gap;

            int butonSayisi2 = t2.Length;
            int rows2 = (butonSayisi2 + cols - 1) / cols;
            int panelH2 = gap + rows2 * (btnH + gap) + gap;

            int neededTabClientH = Math.Max(panelH1, panelH2);

            if (AnaSayfaAltMenuTabIcerikYuksekligiUygula(neededTabClientH) && !_anaSayfaYerlesTekrar)
            {
                _anaSayfaYerlesTekrar = true;
                try
                {
                    AnaSayfaTabPageButonlariYerles();
                }
                finally
                {
                    _anaSayfaYerlesTekrar = false;
                }
                return;
            }

            int panelGenislik = tabPage1.ClientSize.Width;
            int btnW = Math.Max(1, (panelGenislik - (cols + 1) * gap) / cols);

            for (int i = 0; i < t1.Length; i++)
            {
                Button b = t1[i];
                if (b == null)
                    continue;
                int r, c;
                if (i < 15)
                {
                    r = i / cols;
                    c = i % cols;
                }
                else
                {
                    int j = i - 15;
                    r = 3 + j / cols;
                    c = j % cols;
                }
                AnaSayfaAltMenuHucreYerlestir(b, gap, btnW, btnH, r, c);
            }

            panelGenislik = tabPage2.ClientSize.Width;
            btnW = Math.Max(1, (panelGenislik - (cols + 1) * gap) / cols);
            for (int i = 0; i < t2.Length; i++)
            {
                if (t2[i] == null)
                    continue;
                AnaSayfaAltMenuHucreYerlestir(t2[i], gap, btnW, btnH, 0, i);
            }
        }

        private void KatDoldur()
        {
            // Önce eski dinamik kat butonlarını temizle
            var kaldirilacaklar = new System.Collections.Generic.List<Control>();
            foreach (Control c in pnKat.Controls)
            {
                if (c is Button && c != btnKatGoster && c != button1 && c != button3)
                    kaldirilacaklar.Add(c);
            }
            foreach (Control c in kaldirilacaklar)
                pnKat.Controls.Remove(c);

            _katOffset = 0;
            btnKatGoster.Text = "";
            tbkat.TabPages.Clear();
            int index = 0;

            int LOC_X = 7;
            int LOC_Y = 0;
            const int X_artan = 145;
            if (sqlCon.ConnectionString == "")
            {
                sqlCon.ConnectionString = baglanti.adres2();
            }
            sqlCon.Close();
            sqlCon.Open();
            ////////sqlCmd.CommandText = "select tbl_kat_id as Kat_ID,tbl_kat_ad as Kat_Ad from tbl_kat_tanim " +
            ////////    "where tbl_kat_durum='1' order by tbl_kat_id asc";
            sqlCmd.CommandText = "select tbl_kat_id as Kat_ID,tbl_kat_ad as Kat_Ad from tbl_kat_tanim " +
            "inner join kllnc_kat_atama_tbl on kllnc_kat_atama_kat_id=tbl_kat_id " +
            "where tbl_kat_durum='1' and kllnc_kat_atama_kllnc_id='" + kullaniciId + "' order by tbl_kat_id asc";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                #region KOORDİNAT HESAPLA
                if (index == 0)
                    LOC_X = 7;
                else
                    LOC_X = LOC_X + X_artan;
                LOC_Y = 0;
                #endregion
                index++;
                #region HER BİR KAT İÇİN TABPAGE OLUŞTUR
                TabPage tab = new TabPage(dr["Kat_Ad"].ToString());
                tab.Name = "tab" + dr["Kat_ID"].ToString();
                tab.Tag = dr["Kat_ID"].ToString();
                tab.BackgroundImage = null;
                tab.BackColor = AnaSayfaPastelMasaUstu;
                tab.BackgroundImageLayout = ImageLayout.None;
                tab.Location = new System.Drawing.Point(4, 22);
                tab.Padding = new System.Windows.Forms.Padding(3);
                tab.Size = new System.Drawing.Size(1016, 509);
                tab.TabIndex = index;
                tab.Text = dr["Kat_Ad"].ToString();
                tab.UseVisualStyleBackColor = false;
                tbkat.TabPages.Add(tab);
                #endregion
                #region HER BİR KAT İÇİN BUTTON OLUŞTUR
                Button btn = new Button();
                btn.BackColor = Color.FromArgb(45, 62, 80);
                //   btn.BackgroundImage = global::RESISFRONT.Properties.Resources.grann;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                btn.ForeColor = Color.White;
                btn.Size = new System.Drawing.Size(140, 36);
                btn.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
                //int Loc_X = (index - 1) * (btn.Size.Width + 5);
                //if (Loc_X == 0)
                //{
                //    Loc_X = 5;
                //}
                //else
                //{
                //    Loc_X = Loc_X + 5;
                //}

                btn.Location = new System.Drawing.Point(LOC_X, LOC_Y);
                btn.Name = "btnKat" + dr["Kat_ID"].ToString();
                btn.Text = dr["Kat_Ad"].ToString();
                btn.Tag = dr["Kat_ID"].ToString();
                btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
                btn.UseVisualStyleBackColor = false;
                btn.TabIndex = index;
                this.pnKat.Controls.Add(btn);
                #endregion
                #region KAT BUTONUNA OLAY ATAMA
                btn.Click += new EventHandler(SeciliKatiAc);
                //btn.MouseEnter += new EventHandler(btnKatGoster_Click);
                //btn.MouseLeave += new EventHandler(btnKatGizle_Click);
                #endregion
            }

            if (index > 6)
            {
                katYukseklik = 175;
            }
            else
            {
                katYukseklik = 100;
            }

            AnaSayfaPastelMasaTemasi();
            AnaSayfaPastelKatCubuguUygula();
            KatlariYerlestir();
        }
        private void MasaBoyutGetir(string katId)
        {
            string boyut = baglanti.SqlSonucu("select tbl_masa_x from tbl_masa_ayar " +
                "where tbl_masa_kat_id='" + katId + "'");

            if (boyut == "")
            {
                boyut = "0";
            }
            btnBoyut = Convert.ToInt16(boyut);
        }

        public void MasaDoldur()
        {
            //#region MASA BUTON BOYUT
            //string boyut = baglanti.SqlSonucu("select tbl_masa_x from tbl_masa_ayar");

            //if (boyut == "")
            //{
            //    boyut = "0";
            //}
            //int btnBoyut = Convert.ToInt16(boyut);
            //#endregion
            #region MASALARI UYGUN KOORDİNATLARDA OLUŞTUR
            if (sqlCon.ConnectionString == "")
            {
                sqlCon.ConnectionString = baglanti.adres2();
            }
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.Parameters.Clear();
            sqlCmd.CommandText = "select masa_id as Masa_ID,masa_kat_id as Masa_Kat_Id,masa_ad as Masa_Ad," +
                "masa_x as Masa_X,masa_y as Masa_Y,masa_sekil from masa_tbl " +
                "where masa_durum='1' and masa_kat_id!='0' order by masa_id asc";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                if (dr["Masa_X"].ToString() != "" && dr["Masa_Y"].ToString() != "")
                {
                    string id = "";
                    id = dr["masa_Id"].ToString();
                    if (id == "51")
                    {

                    }
                    #region BUTTON OLUŞTUR
                    Button btn = new System.Windows.Forms.Button();
                    string masa_sekil = dr["masa_sekil"].ToString();
                    if (masa_sekil == "0")
                    {
                        btn.BackgroundImage = global::RESISFRONT.Properties.Resources.karekursat;
                    }
                    if (masa_sekil == "1")
                    {
                        btn.BackgroundImage = global::RESISFRONT.Properties.Resources.diktorgenkursat;
                    }
                    if (masa_sekil == "2")
                    {
                        btn.BackgroundImage = global::RESISFRONT.Properties.Resources.yuvarlakkursat;
                    }


                    btn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
                    //btn.BackgroundImage = global::RESISFRONT.Properties.Resources.son1;
                    btn.FlatAppearance.BorderSize = 0;

                    //   btn.FlatAppearance.MouseDownBackColor = Color.Transparent;//System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
                    //btn.FlatAppearance.MouseOverBackColor = Color.Transparent;
                    btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                    btn.BackColor = Color.White;
                    //btn.BackColor = Color.Transparent;
                    btn.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
                    int btnLocX = Convert.ToInt16(dr["Masa_X"].ToString());
                    int btnLocY = Convert.ToInt16(dr["Masa_Y"].ToString());
                    btn.Location = new System.Drawing.Point(btnLocX, btnLocY);
                    btn.Name = "btnMasa" + dr["Masa_ID"].ToString();
                    MasaBoyutGetir(dr["Masa_Kat_Id"].ToString());
                    btn.Size = new System.Drawing.Size(btnBoyut, btnBoyut);
                    string masaAdOnly = dr["Masa_Ad"].ToString();
                    btn.Text = masaAdOnly;
                    btn.Tag = dr["Masa_ID"].ToString();
                    string masaKatId = dr["Masa_Kat_Id"].ToString();
                    aktifMasaId = dr["Masa_ID"].ToString();
                    aktifMasaAd = dr["Masa_Ad"].ToString();
                    /////////////
                    //AcBak();
                    ilkAcilistaRenklendir(aktifMasaId);

                    //if (aktifmasa == masaid)
                    //{
                    //    aktifbuton = bt;
                    //    aktifbuton.Parent.Focus();
                    //    deaktifmasa = "1";
                    //    masaid = "";
                    //}




                    if (sqlconyesil.ConnectionString == "")
                    {
                        sqlconyesil.ConnectionString = baglanti.adres2();
                    }


                    sqlconyesil.Close();
                    sqlconyesil.Open();
                    SqlCommand sqlgond = new SqlCommand("select sip_temp_durum from sip_temp_tbl inner join sip_detay_tbl on " +
                                "sip_temp_adisyon_no=sip_detay_adisyon_no where sip_detay_masa_id=@1 and sip_temp_durum='0' and sip_detay_masa_durum='0'", sqlconyesil);
                    sqlgond.Parameters.Clear();
                    sqlgond.Parameters.Add("@1", SqlDbType.VarChar).Value = aktifMasaId;
                    SqlDataReader drgond = sqlgond.ExecuteReader();
                    if (drgond.Read())
                    {
                        btn.BackColor = AnaSayfaMasaRenkGonderilmisSiparis();
                    }
                    else
                    {


                        if (AdisyonAcik == "EVET")
                        {
                            btn.BackColor = AnaSayfaMasaRenkAdisyonAcik();
                            AdisyonAcik = "";
                        }
                        else
                        {
                            if (AcikMi == "1")
                            {
                                btn.BackColor = AnaSayfaMasaRenkUyari();
                                AdisyonAcik = "";
                            }
                            else
                            {
                                btn.BackColor = System.Drawing.Color.Transparent;
                                AdisyonAcik = "";
                            }
                        }

                    }

                    drgond.Dispose();

                    AnaSayfaMasaButonuAdVeAcikTutar(btn, masaAdOnly, id);

                    ////////////
                    try
                    {
                        for (int s = 0; s < tbkat.TabPages.Count; s++)
                        {

                            if (tbkat.TabPages[s].Tag.ToString() == masaKatId)
                            {
                                tbkat.TabPages[s].Controls.Add(btn);
                            }

                        }
                    }
                    catch { }
                    #endregion
                    #region OLAY EKLE
                    btn.Click += new EventHandler(AktifMasaBul);
                    //btn.Click += new EventHandler(AdisyonEkranGoster);
                    btn.Click += new EventHandler(MasaAc);
                    //btn.MouseEnter += new EventHandler(adisyonBilgileriniAktar);
                    //btn.MouseEnter += new EventHandler(AdisyonEkranGosterSeffaf);                    
                    //btn.MouseLeave += new EventHandler(AdisyonEkranGizle);

                    //btn.MouseDown += new MouseEventHandler(DragObject_MouseDown);
                    //btn.MouseUp += new MouseEventHandler(DragObject_MouseUp);
                    //btn.MouseMove += new MouseEventHandler(DragObject_MouseMove);
                    #endregion



                    aktifMasaId = "";
                }
            }

            sqlCon.Close();
            dr.Dispose();

            #endregion
            try
            {
                btnKatGoster.Text = tbkat.SelectedTab.Text;
            }
            catch
            {

            }

        }

        private void MasaDoldur(string seciliKatId)
        {
            #region MASA BUTON BOYUT
            string boyut = baglanti.SqlSonucu("select tbl_masa_x from tbl_masa_ayar");

            if (boyut == "")
            {
                boyut = "0";
            }
            int btnBoyut = Convert.ToInt16(boyut);
            #endregion
            #region MASALARI UYGUN KOORDİNATLARDA OLUŞTUR
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select masa_id as Masa_ID,masa_kat_id as Masa_Kat_Id,masa_ad as Masa_Ad," +
                "masa_x as Masa_X,masa_y as Masa_Y,masa_sekil from masa_tbl " +
                "where masa_durum='1' and masa_kat_id='" + seciliKatId + "' order by masa_id asc";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                if (dr["Masa_X"].ToString() != "" && dr["Masa_Y"].ToString() != "")
                {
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
                    btn.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
                    int btnLocX = Convert.ToInt16(dr["Masa_X"]);
                    int btnLocY = Convert.ToInt16(dr["Masa_Y"]);
                    btn.Location = new System.Drawing.Point(btnLocX, btnLocY);
                    btn.Name = "btnMasa" + dr["Masa_ID"].ToString();
                    btn.Size = new System.Drawing.Size(btnBoyut, btnBoyut);
                    string masaAdOnly = dr["Masa_Ad"].ToString();
                    btn.Tag = dr["Masa_ID"].ToString();
                    string masaKatId = dr["Masa_Kat_Id"].ToString();
                    aktifMasaId = dr["Masa_ID"].ToString();
                    aktifMasaAd = dr["Masa_Ad"].ToString();
                    /////////////
                    //AcBak();
                    ilkAcilistaRenklendir(aktifMasaId);

                    //if (aktifmasa == masaid)
                    //{
                    //    aktifbuton = bt;
                    //    aktifbuton.Parent.Focus();
                    //    deaktifmasa = "1";
                    //    masaid = "";
                    //}
                    if (AdisyonAcik == "EVET")
                    {
                        btn.BackColor = AnaSayfaMasaRenkAdisyonAcik();
                        AdisyonAcik = "";
                    }
                    else
                    {
                        if (AcikMi == "1")
                        {
                            btn.BackColor = AnaSayfaMasaRenkUyari();
                            AdisyonAcik = "";
                        }
                        else
                        {
                            btn.BackColor = System.Drawing.Color.Transparent;
                            AdisyonAcik = "";
                        }
                    }
                    ////////////
                    AnaSayfaMasaButonuAdVeAcikTutar(btn, masaAdOnly, dr["Masa_ID"].ToString());
                    for (int s = 0; s < tbkat.TabPages.Count; s++)
                    {
                        if (tbkat.TabPages[s].Tag.ToString() == masaKatId)
                        {
                            tbkat.TabPages[s].Controls.Add(btn);
                        }
                    }
                    #endregion
                    #region OLAY EKLE
                    btn.Click += new EventHandler(AktifMasaBul);
                    //btn.Click += new EventHandler(AdisyonEkranGoster);
                    btn.Click += new EventHandler(MasaAc);
                    //////////////btn.MouseEnter += new EventHandler(adisyonBilgileriniAktar);
                    //////////////btn.MouseEnter += new EventHandler(AdisyonEkranGosterSeffaf);
                    //////////////btn.MouseLeave += new EventHandler(AdisyonEkranGizle);

                    //btn.MouseDown += new MouseEventHandler(DragObject_MouseDown);
                    //btn.MouseUp += new MouseEventHandler(DragObject_MouseUp);
                    //btn.MouseMove += new MouseEventHandler(DragObject_MouseMove);

                    #endregion
                }
            }
            sqlCon.Close();
            #endregion
        }

        private void MasaAcikMi()
        {
            #region SEÇİLİ MASA AÇIK MI? MASA AÇIK İSE; SİPARİŞ MODÜLÜNÜ AÇ, DEĞİLSE KULLANICI SOR.
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select sip_detay_adisyon_no from sip_detay_tbl " +
                "where sip_detay_masa_id='" + aktifMasaId + "' and sip_detay_masa_durum='0'";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            if (dr.Read())
            {
                if (KuverKullanici == true)
                {
                    adisyonNo = dr["sip_detay_adisyon_no"].ToString();
                    //////frmSiparis frm = new frmSiparis();
                    //////frm.ShowDialog();
                    kullaniciIslem = "0";
                    frmKullaniciGiris.kuverSor = false;
                    frmKullaniciGiris frm = new frmKullaniciGiris();
                    frm.Tag = this;
                    frm.ShowDialog();

                }
                else
                {
                    adisyonNo = dr["sip_detay_adisyon_no"].ToString();
                    //////frmSiparis frm = new frmSiparis();
                    //////frm.ShowDialog();
                    kullaniciIslem = "0";
                    //frmKullaniciGiris.kuverSor = false;
                    //frmKullaniciGiris frm = new frmKullaniciGiris();
                    //frm.Tag = this;
                    //frm.ShowDialog();


                    if (frmAnaForm.cafemi == "0")
                    {
                        frmSiparis.aktifKullaniciId = frmAnaForm.kullaniciId;
                        frmAnaForm.kuver = "1";

                        frmSiparis frm = new frmSiparis();
                        frm.ShowDialog();
                    }
                    else
                    {

                        frmSiparis2.aktifKullaniciId = frmAnaForm.kullaniciId;
                        frmAnaForm.kuver = "1";

                        frmSiparis2 frm = new frmSiparis2();
                        frm.ShowDialog();
                    }
                }


            }
            else
            {
                if (KuverKullanici == true)
                {
                    adisyonNo = "0";
                    kullaniciIslem = "0";
                    frmKullaniciGiris.kuverSor = true;
                    frmKullaniciGiris frm = new frmKullaniciGiris();
                    frm.Tag = this;
                    frm.ShowDialog();
                }
                else
                {
                    adisyonNo = "0";
                    kullaniciIslem = "0";
                    frmKullaniciGiris.kuverSor = true;
                    //frmKullaniciGiris frm = new frmKullaniciGiris();
                    //frm.Tag = this;
                    //frm.ShowDialog();
                    if (frmAnaForm.cafemi == "0")
                    {
                        frmSiparis.aktifKullaniciId = frmAnaForm.kullaniciId;
                        frmAnaForm.kuver = "1";

                        frmSiparis frm = new frmSiparis();
                        frm.ShowDialog();
                    }
                    else
                    {
                        frmSiparis2.aktifKullaniciId = frmAnaForm.kullaniciId;
                        frmAnaForm.kuver = "1";

                        frmSiparis2 frm = new frmSiparis2();
                        frm.ShowDialog();
                    }
                }

            }

            sqlCon.Close();
            Renklendir();

            #endregion

        }



        private void SeciliKatiAc(object sender, EventArgs e)
        {
            foreach (Button b in pnKat.Controls.OfType<Button>())
            {
                if (b == btnKatGoster || b == button1 || b == button3 || b == btnKatSol || b == btnKatSag)
                    continue;
                b.BackColor = Color.FromArgb(45, 62, 80);
                b.FlatAppearance.BorderSize = 0;
            }
            Button sec = (Button)sender;
            sec.BackColor = Color.FromArgb(52, 85, 108);
            sec.FlatAppearance.BorderColor = Color.FromArgb(26, 188, 156);
            sec.FlatAppearance.BorderSize = 3;

            tbkat.SelectedIndex = sec.TabIndex - 1;
            btnKatGoster.Text = sec.Text;
            aktifkatid_masa = sec.TabIndex;
        }

        private void AktifMasaBul(object sender, System.EventArgs e)
        {
            for (int s = 0; s < tbkat.SelectedTab.Controls.Count; s++)
            {
                ((Button)tbkat.SelectedTab.Controls[s]).FlatAppearance.BorderSize = 0;
            }

            aktifMasaId = ((Button)sender).Tag.ToString();
            aktifMasaAd = ((Button)sender).Text;
            aktifMasaButton = ((Button)sender);
            OAnkiMasaId = ((Button)sender).Tag.ToString();
            OAnkiMasaAd = ((Button)sender).Text;

            ((Button)sender).FlatAppearance.BorderSize = 1;

            //  btnaddegis.Visible = true;






        }

        private void btnAdisyon_Click(object sender, EventArgs e)
        {
            if (aktifMasaId != "")
            {
                string kontrol = "";
                sqlCon.Close();
                sqlCon.Open();
                SqlCommand sqlgond = new SqlCommand("select sip_temp_durum from sip_temp_tbl where sip_temp_adisyon_no=@1 and sip_temp_durum='0'", sqlCon);
                sqlgond.Parameters.Clear();
                sqlgond.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataReader drgond = sqlgond.ExecuteReader();
                if (drgond.Read())
                {
                    kontrol = "0"; //drgond.GetString(0).ToString();
                }
                else
                {
                    kontrol = "1";
                }
                if (kontrol == "1")
                {
                    #region olay
                    //AdisyonKapatilmisMi();
                    //if (AdisyonAcik == "HAYIR")
                    //{
                    frmAdisyonSec frm = new frmAdisyonSec();
                    frm.ShowDialog();
                    //}
                    //else
                    //{
                    //    MessageBox.Show("ADİSYON ŞU ANDA AÇIK");
                    //}
                    #endregion
                }
                else
                {
                    MessageBox.Show(Dil.MetinCevir("GONDERILMEMIS_URUN_VAR_ADISYON_KESILEMEZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                frmAdisyonSec.adisyontutari = adisyonDeger;
                AcBak();
                Renklendir();


            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("HESAP_KAPATILACAK_MASA_SECIN"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }


         // Form1 frm = new Form1();
           // frm.ShowDialog();
        }

        private void buton16_Click(object sender, EventArgs e)
        {

        }


        private void frmAnaForm_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void frmAnaForm_MouseHover(object sender, EventArgs e)
        {
            //MessageBox.Show(e.Location.ToString());

        }

        private void tbkat_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnKatGoster_MouseLeave(object sender, EventArgs e)
        {

        }

        private void pnKat_MouseMove(object sender, MouseEventArgs e)
        {

        }




        private void MasaOlustur()
        {


            int masax,masay = 0;
            string masaadi = "Ek-";
            int aktifIndex = tbkat.SelectedIndex + 1;
            masax = 1200;
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select count(masa_ek_kllnc_tnm_id) from masa_tbl where masa_kat_id=@1 and masa_durum=@2 and masa_gn_kllnc_tnm_id='1' ";
            sqlCmd.Parameters.Clear();
            sqlCmd.Parameters.Add("@1",SqlDbType.Int).Value= aktifIndex;
             sqlCmd.Parameters.Add("@2", SqlDbType.Int).Value = 1;
            SqlDataReader drgond = sqlCmd.ExecuteReader();
            if (drgond.Read())
            {
                masay = 190 + (90 * Convert.ToInt32(drgond[0].ToString()));
                masaadi = masaadi + Convert.ToString((Convert.ToInt32(drgond[0].ToString()) + 1));

            }
            else
            {
                masay = 100;
                masaadi = masaadi + "1";

            }

           
            //  INSERT INTO masa_tbl(masa_kat_id, masa_ad, masa_x, masa_y, masa_tip, masa_sekil, masa_durum,  masa_gn_kllnc_tnm_id, masa_eski_ad) VALUES (@masa_kat_id,@masa_ad,@masa_x,@masa_y,@masa_tip,@masa_sekil,@masa_durum,@masa_gn_kllnc_tnm_id,@masa_eski_ad);
            #region yeni_masa_tbl' ye yaz
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "INSERT INTO masa_tbl(masa_kat_id, masa_ad, masa_x, masa_y, masa_tip, masa_sekil, masa_durum,  masa_gn_kllnc_tnm_id, masa_eski_ad) VALUES (@masa_kat_id,@masa_ad,@masa_x,@masa_y,@masa_tip,@masa_sekil,@masa_durum,@masa_gn_kllnc_tnm_id,@masa_eski_ad)";
            sqlCmd.Parameters.Clear();
            sqlCmd.Parameters.Add("@masa_kat_id", SqlDbType.Int).Value = aktifIndex;
            sqlCmd.Parameters.Add("@masa_ad", SqlDbType.VarChar).Value = masaadi;
            sqlCmd.Parameters.Add("@masa_x", SqlDbType.VarChar).Value = Convert.ToString(masax);
            sqlCmd.Parameters.Add("@masa_y", SqlDbType.VarChar).Value = Convert.ToString(masay);
            sqlCmd.Parameters.Add("@masa_tip", SqlDbType.Int).Value = 0;
            sqlCmd.Parameters.Add("@masa_sekil", SqlDbType.Int).Value = 0;
            sqlCmd.Parameters.Add("@masa_durum", SqlDbType.VarChar).Value = "1";
            sqlCmd.Parameters.Add("@masa_gn_kllnc_tnm_id", SqlDbType.Int).Value = 1;
            sqlCmd.Parameters.Add("@masa_eski_ad", SqlDbType.VarChar).Value = masaadi;
            sqlCmd.ExecuteNonQuery();
            guncelleme();
            #endregion
        }



        private void btnUrunEkle_Click(object sender, EventArgs e)
        {
            if (aktifMasaId != "")
            {
                MasaAcikMi();
                //KatDoldur();
            }
            Renklendir();
        }

        private void AcBak()
        {
            OdenmisBul();


            if (sqlconyesil.ConnectionString == "")
            {
                sqlconyesil.ConnectionString = baglanti.adres2();
            }


            sqlconyesil.Close();
            sqlconyesil.Open();
            SqlCommand sqlgond = new SqlCommand("select sip_temp_durum from sip_temp_tbl inner join sip_detay_tbl on " +
                        "sip_temp_adisyon_no=sip_detay_adisyon_no where sip_detay_masa_id=@1 and sip_temp_durum='0'", sqlconyesil);
            sqlgond.Parameters.Clear();
            sqlgond.Parameters.Add("@1", SqlDbType.VarChar).Value = aktifMasaId;
            SqlDataReader drgond = sqlgond.ExecuteReader();
            if (drgond.Read())
            {
                turkuaz = "1";
            }
            else
            {
                turkuaz = "0";
            }

            drgond.Dispose();


            #region RENKLENDİRME İÇİN ADİSYONUN AÇIK OLUP OLMADIĞINA BAKILIYOR
            SqlConnection sqlCon2 = new SqlConnection();
            SqlCommand sqlCmd2 = new SqlCommand();
            sqlCon2.ConnectionString = baglanti.adres2();
            sqlCmd2.Connection = sqlCon2;

            sqlCon2.Close();
            sqlCon2.Open();
            sqlCmd2.CommandText = "select kullanici_ad,sip_detay_tutar,sip_detay_alt_adisyon," +
                "sip_detay_adisyon_no,sip_detay_indirim_tutar,sip_detay_kuver_adet,sip_detay_acilis_tarih " +
                "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
                "where sip_detay_masa_id='" + aktifMasaId + "' and sip_detay_masa_durum='0'";
            SqlDataReader dr = sqlCmd2.ExecuteReader();
            if (dr.Read())
            {
                garsonAd = dr["kullanici_ad"].ToString();
                adsTutar = dr["sip_detay_tutar"].ToString();
                if (dr["sip_detay_alt_adisyon"].ToString() == "0")
                {
                    AdisyonAcik = "EVET";
                }
                else
                {
                    AdisyonAcik = "HAYIR";
                }
                indirimTutar = dr["sip_detay_indirim_tutar"].ToString();
                simdi = "d";
                kuverSayi = dr["sip_detay_kuver_adet"].ToString();
                masaAcilisSaat = Convert.ToDateTime(dr["sip_detay_acilis_tarih"]).ToString("HH:mm:ss");
                adisyonNo = dr["sip_detay_adisyon_no"].ToString();

                sqlCon2.Close();
                sqlCon2.Open();
                sqlCmd2.CommandText = "select sip_temp_id from sip_temp_tbl " +
                    "where sip_temp_adisyon_no='" + adisyonNo + "'";
                SqlDataReader dr2 = sqlCmd2.ExecuteReader();
                if (dr2.Read())
                {
                    AcikMi = "1";

                }
                else
                {
                    sqlCon2.Close();
                    sqlCon2.Open();
                    sqlCmd2.CommandText = "select sip_detay_id from sip_detay_tbl " +
                        "where sip_detay_giris='3' and sip_detay_adisyon_no='" + adisyonNo + "'";
                    SqlDataReader dr3 = sqlCmd2.ExecuteReader();
                    if (dr3.Read())
                    {
                        AcikMi = "1";
                    }
                    else
                    {
                        DataTable temp = new DataTable();
                        Veritabani.ExecuteDataTable("select sip_temp_adisyon_no from sip_temp_tbl where sip_temp_adisyon_no='" + adisyonNo + "'", temp);
                        if (temp.Rows.Count > 0)
                        {

                        }
                        else
                        {
                            sqlCon2.Close();
                            sqlCon2.Open();
                            sqlCmd.CommandText = "delete from sip_detay_tbl where sip_detay_adisyon_no='" + adisyonNo + "' ";
                            if (sqlCmd2.ExecuteNonQuery() < 1)
                            {
                                sqlCon2.Close();
                            }
                            else
                            {
                                sqlCon2.Close();
                                AcikMi = "0";
                                adisyonNo = "0";
                                AdisyonAcik = "HAYIR";
                                baglanti.CariBakiyeSil(adisyonNo);
                                baglanti.HesapHareketSil(adisyonNo);
                                baglanti.OdemeTblSil(adisyonNo);
                            }
                        }
                        dr3.Dispose();
                    }
                }
                dr2.Dispose();
            }
            else
            {
                AcikMi = "0";
                adisyonNo = "0";
                AdisyonAcik = "HAYIR";
            }
            dr.Dispose();
            #endregion
        }
        private void renkli()
        {



            if (sqlconyesil.ConnectionString == "")
            {
                sqlconyesil.ConnectionString = baglanti.adres2();
            }


            sqlconyesil.Close();
            sqlconyesil.Open();
            SqlCommand sqlgond = new SqlCommand("select sip_temp_durum from sip_temp_tbl inner join sip_detay_tbl on " +
                        "sip_temp_adisyon_no=sip_detay_adisyon_no where sip_detay_masa_id=@1 and sip_temp_durum='0'", sqlconyesil);
            sqlgond.Parameters.Clear();
            sqlgond.Parameters.Add("@1", SqlDbType.VarChar).Value = aktifMasaId;
            SqlDataReader drgond = sqlgond.ExecuteReader();
            if (drgond.Read())
            {
                turkuaz = "1";
            }
            else
            {
                turkuaz = "0";
            }




            if (turkuaz == "1")
            {
                aktifMasaButton.BackColor = AnaSayfaMasaRenkGonderilmisSiparis();
            }
            else
            {
                if (AdisyonAcik == "HAYIR")
                {
                    aktifMasaButton.BackColor = AnaSayfaMasaRenkUyari();
                }
                else
                {
                    if (AdisyonAcik == "EVET")
                    {
                        aktifMasaButton.BackColor = AnaSayfaMasaRenkAdisyonAcik();
                    }

                }
            }
            drgond.Dispose();
        }
        private void renksiz()
        {
            aktifMasaButton.BackColor = System.Drawing.Color.Transparent;
        }

        private void ilkAcilistaRenklendir(string masaId)
        {
            SqlConnection sqlCon2 = new SqlConnection();
            SqlCommand sqlCmd2 = new SqlCommand();
            sqlCon2.ConnectionString = baglanti.adres2();
            sqlCmd2.Connection = sqlCon2;

            sqlCon2.Close();
            sqlCon2.Open();
            sqlCmd2.Parameters.Clear();
            sqlCmd2.CommandText = "select sip_detay_alt_adisyon " +
                "from sip_detay_tbl " +
                "where sip_detay_masa_id='" + masaId + "' and sip_detay_masa_durum='0'";
            SqlDataReader dr = sqlCmd2.ExecuteReader();
            if (dr.Read())
            {
                AcikMi = "1";
                if (dr["sip_detay_alt_adisyon"].ToString() == "0")
                {
                    AdisyonAcik = "EVET";
                }
                else
                {
                    AdisyonAcik = "HAYIR";
                }
            }
            else
            {
                AcikMi = "0";
                adisyonNo = "0";
                AdisyonAcik = "HAYIR";
            }
            dr.Dispose();
            sqlCon2.Dispose();
            //sqlCmd2.Parameters.Clear();
        }
        private void MasaToplamBul(string seciliAdisyonNo)
        {
            tutar3 = 0;
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select sum(sip_temp_tutar) as toplam from sip_temp_tbl " +
                "where sip_temp_adisyon_no='" + seciliAdisyonNo + "' and sip_temp_alt_tip='0' " +
                "group by sip_temp_adisyon_no";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            if (dr.Read())
            {
                if (dr["toplam"].ToString().Length > 0)
                {
                    tutar3 = Convert.ToDouble(dr["toplam"]);
                }
            }
            sqlCon.Close();
        }

        private void OdenmisBul()
        {
            tutar = 0;
            #region ODEME_TBL' DE İLGİLİ ADİSYONUN ÖDEME TUTAR TOPLAMI (ÖDENMEZ DAHİL)
            string odenenTutar = baglanti.SqlSonucu("select sum(odeme_tutar) as tutar from odeme_tbl " +
                "where odeme_adisyon_no='" + adisyonNo + "' group by odeme_adisyon_no");
            if (odenenTutar == "")
            {
                odenenTutar = "0";
            }
            odenmisTutar = odenenTutar;
            #endregion
        }

        private void AnlikOdenmisBul(string anlikAdisyonNo)
        {
            tutar = 0;
            #region ODEME_TBL' DE İLGİLİ ADİSYONUN ÖDEME TUTAR TOPLAMI (ÖDENMEZ DAHİL)
            string odenenTutar = baglanti.SqlSonucu("select sum(odeme_tutar) as tutar " +
                "from odeme_tbl where odeme_adisyon_no='" + anlikAdisyonNo + "' " +
                "group by odeme_adisyon_no");
            if (odenenTutar == "")
            {
                odenenTutar = "0";
            }
            odenmisTutar = odenenTutar;
            #endregion
        }

        private void MasaAc(object sender, System.EventArgs e)
        {
            aktifMasaId = ((Control)sender).Tag.ToString();
            label3.Text = aktifMasaId;
            //label4.Text = MousePosition.X.ToString() + "-" + MousePosition.Y.ToString();
            adisyonDeger = "1";

            MasaToplamBul(adisyonNo);
            if (aktifMasaId2 == aktifMasaId)
            {
                //aktifMasaAd = "Masa Tutarı";
                MasaAcikMi();
                aktifMasaId2 = "";
                AcBak();
                OdenmisBul();
                MasaToplamBul(adisyonNo);
                if (AcikMi == "1")
                {
                    //////timer2.Enabled = true;
                    aktifMasaButton = ((Control)sender) as Button;
                    renkli();
                }
            }
            else
            {

                //////timer2.Enabled = true;
                aktifMasaId2 = aktifMasaId;
                AcBak();
                OdenmisBul();
                MasaToplamBul(adisyonNo);
                if (AcikMi == "1")
                {
                    //tbkat.Location = new Point(260, -23);
                    ////tbkat.Size = new Size(432, 420);
                    //tbkat.Size = new Size(656, 543);
                    //panel1.Size = new Size(260, 543);
                    //button2.Size = new Size(260, 20);

                    ////adisyonIzlemeForm.Opacity = 1;
                    ////adisyonIzlemeForm.Activate();
                    ////adisyonBilgileriniAktar(sender, e);

                    //string suanki = "";
                    //adisyonIzlemeForm.Controls["lblAdisyonTutar"].Text = Convert.ToString(Convert.ToDouble(tutar3).ToString("#,##0.00"));//adtutar;
                    //adisyonIzlemeForm.Controls["lblMasaAd"].Text = aktifMasaAd;
                    //adisyonIzlemeForm.Controls["lblGarson"].Text = garsonAd;
                    //suanki = Convert.ToString(tutar3 - Convert.ToDouble(indirimTutar) - Convert.ToDouble(odenmisTutar));
                    //adisyonIzlemeForm.Controls["lblTutarTL"].Text = Convert.ToString(Convert.ToDouble(suanki).ToString("#,##0.00"));//lblsimdiadi.Text = Convert.ToString(Convert.ToDecimal(suanki).ToString("#,##0.00"));//adtutar;
                    ////sqlCmd = new MySqlCommand();
                    ////mycmd.Connection = MySqlConn;
                    ////MySqlDataAdapter myadpt = new MySqlDataAdapter(mycmd);
                    //suanki = suanki.Replace(",", ".");
                    #region dolar tutar yaz
                    //////    double dolarTutar = Convert.ToDouble(suanki);
                    //////    string dolarKurDeger = "1";
                    //////    Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
                    //////    try
                    //////    {
                    //////        MySqlConn.Close();
                    //////        MySqlConn.Open();
                    //////        mycmd.CommandText = "select kr_deger from kr_tbl where kr_fyt_brm_id='200' and kr_tarih='" + DateTime.Now.ToString("yyyy-MM-dd") + "'";
                    //////        DataSet ds1 = new DataSet();
                    //////        myadpt.Fill(ds1);
                    //////        if (ds1.Tables[0].Rows.Count > 0)
                    //////        {
                    //////            dolarKurDeger = ds1.Tables[0].Rows[0][0].ToString();
                    //////            dolarTutar = Convert.ToDouble(dolarTutar) / Convert.ToDouble(dolarKurDeger);
                    //////        }
                    //////        else
                    //////        {
                    //////            dolarTutar = 0;
                    //////        }

                    //////        MySqlConn.Close();

                    //////    }
                    //////    catch { }
                    //////    lblDolar.Text = Convert.ToString(dolarTutar.ToString("#,##0.00"));
                    #endregion
                    #region euro tutar yaz

                    //////    double euroTutar = Convert.ToDouble(suanki);
                    //////    string euroKurDeger = "1";
                    //////    Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
                    //////    try
                    //////    {
                    //////        MySqlConn.Close();
                    //////        MySqlConn.Open();
                    //////        mycmd.CommandText = "select kr_deger from kr_tbl where kr_fyt_brm_id='201' and kr_tarih='" + DateTime.Now.ToString("yyyy-MM-dd") + "'";
                    //////        DataSet ds2 = new DataSet();
                    //////        myadpt.Fill(ds2);
                    //////        //if (ds2.Tables.Count > 0)
                    //////        //{
                    //////        if (ds2.Tables[0].Rows.Count > 0)
                    //////        {
                    //////            euroKurDeger = ds2.Tables[0].Rows[0][0].ToString();
                    //////            euroTutar = Convert.ToDouble(euroTutar) / Convert.ToDouble(euroKurDeger);
                    //////        }
                    //////        else
                    //////        {
                    //////            euroTutar = 0;
                    //////        }

                    //////        MySqlConn.Close();

                    //////    }
                    //////    catch { }
                    //////    lblEuro.Text = Convert.ToString(euroTutar.ToString("#,##0.00"));
                    #endregion
                    //adisyonIzlemeForm.Controls["lblIndirimTutar"].Text = Convert.ToString(Convert.ToDouble(indirimTutar).ToString("#,##0.00"));//lblindirim.Text = Convert.ToString(Convert.ToDecimal(indirimTutar).ToString("#,##0.00"));
                    //adisyonIzlemeForm.Controls["lblAcilis"].Text = masaAcilisSaat;//lblacilis.Text = masaAcilisSaat;
                    //adisyonIzlemeForm.Controls["lblOdenmisTutar"].Text = Convert.ToString(Convert.ToDouble(odenmisTutar).ToString("#,##0.00"));//lblodenmis.Text = Convert.ToString(Convert.ToDecimal(odenmis).ToString("#,##0.00"));
                    //adisyonIzlemeForm.Controls["lblKuverSayi"].Text = kuverSayi;// lblkuver.Text = kuverSayi;
                    foodCost = 0;
                    //MasaDoldur();
                    //OdenmisBul();
                    MasaToplamBul(adisyonNo);
                    aktifMasaButton = ((Control)sender) as Button;
                    renkli();

                }
                else
                {
                    //tbkat.Location = new Point(0, -23);
                    //tbkat.Size = new Size(914, 543);
                    //panel1.Size = new Size(0, 0);
                    //button2.Size = new Size(0, 0);
                    //if (adisyonIzlemeForm.Opacity != 1)
                    //{
                    adisyonIzlemeForm.Opacity = 0;
                    //}
                    adisyonNo = "0";
                    aktifMasaButton = ((Control)sender) as Button;
                    renksiz();

                }

            }

            //MasaDoldur();
        }
        private void adisyonBilgileriniAktar(object sender, System.EventArgs e)
        {
            string seciliAdisyonNo = "0";
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");

            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select kullanici_ad,sip_detay_tutar ,sip_detay_alt_adisyon," +
                "sip_detay_adisyon_no,sip_detay_indirim_tutar,sip_detay_kuver_adet,sip_detay_acilis_tarih " +
                "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
                "where sip_detay_masa_id='" + OAnkiMasaId + "' and sip_detay_masa_durum='0' ";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            if (dr.Read())
            {
                garsonAd = dr["kullanici_ad"].ToString();
                adsTutar = dr["sip_detay_tutar"].ToString();
                if (dr["sip_detay_alt_adisyon"].ToString() == "0")
                {
                    AdisyonAcik = "EVET";
                }
                else
                {
                    AdisyonAcik = "HAYIR";
                }
                indirimTutar = dr["sip_detay_indirim_tutar"].ToString();
                simdi = "d";
                kuverSayi = dr["sip_detay_kuver_adet"].ToString();
                masaAcilisSaat = Convert.ToDateTime(dr["sip_detay_acilis_tarih"]).ToString("HH:mm:ss");
                seciliAdisyonNo = dr["sip_detay_adisyon_no"].ToString();
            }
            sqlCon.Close();
            AnlikOdenmisBul(seciliAdisyonNo);
            MasaToplamBul(seciliAdisyonNo);
            string suanki = "";
            adisyonIzlemeForm.Controls["lblAdisyonNo"].Text = seciliAdisyonNo;
            adisyonIzlemeForm.Controls["lblAdisyonTutar"].Text = Convert.ToString(Convert.ToDouble(tutar3).ToString("#,##0.00"));//adtutar;
            adisyonIzlemeForm.Controls["lblMasaAd"].Text = OAnkiMasaAd;//aktifMasaAd;
            adisyonIzlemeForm.Controls["lblGarson"].Text = garsonAd;
            suanki = Convert.ToString(Convert.ToDouble(tutar3) - Convert.ToDouble(indirimTutar) - Convert.ToDouble(odenmisTutar));
            adisyonIzlemeForm.Controls["lblTutarTL"].Text = Convert.ToString(Convert.ToDouble(suanki).ToString("#,##0.00"));//lblsimdiadi.Text = Convert.ToString(Convert.ToDecimal(suanki).ToString("#,##0.00"));//adtutar;
            suanki = suanki.Replace(",", ".");
            #region dolar tutar yaz
            double dolarTutar = Convert.ToDouble(suanki);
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
                dolartut = dolarTutar.ToString("#,##0.00");
            }
            catch { }
            adisyonIzlemeForm.Controls["lblTutarDolar"].Text = Convert.ToString(dolarTutar.ToString("#,##0.00"));
            #endregion
            #region euro tutar yaz
            double euroTutar = Convert.ToDouble(suanki);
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
                eurotut = euroTutar.ToString("#,##0.00");
            }
            catch { }
            adisyonIzlemeForm.Controls["lblTutarEuro"].Text = Convert.ToString(euroTutar.ToString("#,##0.00"));
            #endregion
            adisyonIzlemeForm.Controls["lblIndirimTutar"].Text = Convert.ToString(Convert.ToDouble(indirimTutar).ToString("#,##0.00"));//lblindirim.Text = Convert.ToString(Convert.ToDecimal(indirimTutar).ToString("#,##0.00"));
            adisyonIzlemeForm.Controls["lblAcilis"].Text = masaAcilisSaat;//lblacilis.Text = masaAcilisSaat;

            adisyonIzlemeForm.Controls["lblOdenmisTutar"].Text = Convert.ToString(Convert.ToDouble(odenmisTutar).ToString("#,##0.00"));//lblodenmis.Text = Convert.ToString(Convert.ToDecimal(odenmis).ToString("#,##0.00"));
            adisyonIzlemeForm.Controls["lblKuverSayi"].Text = kuverSayi;// lblkuver.Text = kuverSayi;
            AdisyonUrunDoldur(seciliAdisyonNo);

            //adisyonIzlemeForm.Opacity = 1;
            //adisyonIzlemeForm.Activate();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            lblsaat.Text = DateTime.Now.ToLongTimeString();
        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            //try
            //{
            //    CPResponse response = new CPResponse(bridge.Printer.VoidReceipt());

            //    if (response.ErrorCode == 0)
            //    {
            //        bridge.Log(FormMessage.VOIDED_DOC_ID.PadRight(12, ' ') + ":" + response.GetNextParam());
            //    }
            //}
            //catch (System.Exception ex)
            //{
            //    bridge.Log(FormMessage.OPERATION_FAILS + ": " + ex.Message);
            //}
            //  if (yazarkasavarmi == "1")
      
                yazarkasabagla();




        }

        private void btnzraporu_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime bugun = DateTime.Today;
                string baslangicTarih = bugun.ToString("yyyy-MM-dd") + " 08:00:00";
                string bitisTarih = bugun.ToString("yyyy-MM-dd") + " 23:59:59";

                SqlConnection sqlCon = new SqlConnection();
                SqlCommand sqlCmd = new SqlCommand();
                sqlCon.ConnectionString = baglanti.adres2();
                sqlCmd.Connection = sqlCon;

                sqlCon.Close();
                sqlCon.Open();

                sqlCmd.CommandText = @"SELECT 
                    o.odeme_tip,
                    SUM(CAST(o.odeme_tutar AS DECIMAL(18,2))) AS toplam
                FROM odeme_tbl o
                WHERE o.odeme_tarih >= @baslangic
                    AND o.odeme_tarih <= @bitis
                    AND (o.odeme_fis_kesildi = '1' OR o.odeme_tip = '2')
                GROUP BY o.odeme_tip";

                sqlCmd.Parameters.Clear();
                sqlCmd.Parameters.Add("@baslangic", SqlDbType.VarChar).Value = baslangicTarih;
                sqlCmd.Parameters.Add("@bitis", SqlDbType.VarChar).Value = bitisTarih;

                decimal nakitToplam = 0;
                decimal krediKartiToplam = 0;

                using (SqlDataReader dr = sqlCmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string odemeTip = dr["odeme_tip"].ToString();
                        decimal tutar = Convert.ToDecimal(dr["toplam"]);

                        if (odemeTip == "1")
                        {
                            nakitToplam = tutar;
                        }
                        else if (odemeTip == "2")
                        {
                            krediKartiToplam = tutar;
                        }
                    }
                }

                sqlCon.Close();

                string rapor = "═══════════════════════════\r\n";
                rapor += "         Z RAPORU\r\n";
                rapor += "═══════════════════════════\r\n";
                rapor += "Tarih: " + bugun.ToString("dd.MM.yyyy") + "\r\n";
                rapor += "Saat Aralığı: 08:00 - 23:59:59\r\n";
                rapor += "───────────────────────────\r\n";
                rapor += "Nakit: " + nakitToplam.ToString("N2") + " TL\r\n";
                rapor += "Kredi Kartı: " + krediKartiToplam.ToString("N2") + " TL\r\n";
                rapor += "───────────────────────────\r\n";
                rapor += "TOPLAM: " + (nakitToplam + krediKartiToplam).ToString("N2") + " TL\r\n";
                rapor += "═══════════════════════════";

                MessageBox.Show(rapor, "Z Raporu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor oluşturulurken hata oluştu:\r\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKuberDegistir_Click(object sender, EventArgs e)
        {
            try
            {
                // Masa seçili ve açık kontrolü
                if (aktifMasaId == "" || aktifMasaId == "0")
                {
                    MessageBox.Show("Lütfen bir masa seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (adisyonNo == "0")
                {
                    MessageBox.Show("Seçili masa açık değil.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Masa durum kontrolü
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "SELECT sip_detay_masa_durum, sip_detay_kuver_adet FROM sip_detay_tbl " +
                    "WHERE sip_detay_adisyon_no = @adisyonNo";
                sqlCmd.Parameters.Clear();
                sqlCmd.Parameters.Add("@adisyonNo", SqlDbType.VarChar).Value = adisyonNo;
                SqlDataReader dr = sqlCmd.ExecuteReader();
                
                if (!dr.Read())
                {
                    sqlCon.Close();
                    MessageBox.Show("Adisyon bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string masaDurum = dr["sip_detay_masa_durum"].ToString();
                string mevcutKuber = kuver;
                sqlCon.Close();

                if (masaDurum != "0")
                {
                    MessageBox.Show("Masa kapalı. Sadece açık masaların kuver adeti değiştirilebilir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kuver adeti sor - frmKuverGiris formunu kullan
                frmKuverGiris frmKuber = new frmKuverGiris();
                //frmKuber.KuberAdet = mevcutKuber;
                //frmKuber.Text = "Kuver Değiştir";
                frmKuber.SadeceKuberDegistir = true; // Sipariş formunu açma
                
                frmKuber.ShowDialog();

                // Form kapatıldıktan sonra kuver değerini kontrol et
                string yeniKuberStr = kuver;

                if (string.IsNullOrEmpty(yeniKuberStr))
                {
                    return; // Boş değer veya iptal
                }

                int yeniKuber;
                if (!int.TryParse(yeniKuberStr, out yeniKuber) || yeniKuber < 0)
                {
                    MessageBox.Show("Geçerli bir kuver adeti giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Kuver adetini güncelle
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "UPDATE sip_detay_tbl SET sip_detay_kuver_adet = @kuverAdet " +
                    "WHERE sip_detay_adisyon_no = @adisyonNo";
                sqlCmd.Parameters.Clear();
                sqlCmd.Parameters.Add("@kuverAdet", SqlDbType.VarChar).Value = yeniKuber.ToString();
                sqlCmd.Parameters.Add("@adisyonNo", SqlDbType.VarChar).Value = adisyonNo;

                if (sqlCmd.ExecuteNonQuery() > 0)
                {
                    sqlCon.Close();
                    MessageBox.Show("Kuver adeti başarıyla güncellendi.\nEski: " + mevcutKuber + "\nYeni: " + yeniKuber, 
                        "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    sqlCon.Close();
                    MessageBox.Show("Kuver adeti güncellenemedi.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                sqlCon.Close();
                MessageBox.Show("Hata oluştu:\r\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (frmAnaForm.gonderimtipi == "1")
            {
                #region yazıcılı gönder

                if (frmAnaForm.yazdirmasekli == "1")
                {

                    #region kategori seçili ise gonder bolumu
                    #region eski code
                    ////////////sqlCon.Close();
                    ////////////sqlCon.Open();
                    //////////////SqlCommand mycmd7 = new SqlCommand("select Kategori_Grub,Kategori_Printer,"+
                    //////////////" sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar from "+
                    //////////////"sip_temp_tbl inner join " +
                    //////////////"stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id inner join tbl_kategori_urun " +
                    //////////////"on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on " +
                    //////////////"Kategori_id=tbl_kategori_urun_kat_id where sip_temp_adisyon_no=@1 " +
                    //////////////"and sip_temp_durum=@2 and stk_krt_yazdirilsin='1' group by Kategori_Grub,Kategori_Printer,"+
                    //////////////" sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar", sqlCon);
                    ////////////SqlCommand mycmd7 = new SqlCommand("select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id,Kategori_Printer,Kategori_Grub from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id inner join tbl_kategori_urun on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on Kategori_id=tbl_kategori_urun_kat_id where sip_temp_adisyon_no=@1 and sip_temp_durum='0' and stk_krt_yazdirilsin='1' group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id,Kategori_Printer,Kategori_Grub", sqlCon);
                    ////////////mycmd7.Parameters.Clear();
                    ////////////mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    ////////////mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
                    ////////////SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);

                    ////////////DataSet ds7 = new DataSet();
                    ////////////myadpt7.Fill(ds7);
                    ////////////DataRowCollection drc7 = ds7.Tables[0].Rows;
                    ////////////int sayi7 = drc7.Count;
                    ////////////if (sayi7 > 0)
                    ////////////{
                    ////////////    foreach (DataRow dr7 in drc7)
                    ////////////    {
                    ////////////        kategori = dr7["Kategori_Grub"].ToString();
                    ////////////        printeradi = dr7["Kategori_Printer"].ToString();
                    ////////////        printDocument1.PrinterSettings.PrinterName = dr7["Kategori_Printer"].ToString();
                    ////////////        //e.PageSettings.PrinterSettings.PrinterName="star2";
                    ////////////        //printPreviewDialog1.ShowDialog(this);
                    ////////////        //printDocument1.PrinterSettings.PrinterName = "SPR1";

                    ////////////    }
                    ////////////    printDocument1.Print();

                    ////////////}
                    ////////////#endregion
                    ////////////else
                    ////////////{
                    ////////////    #region kategori seçili değilse bölümü
                    ////////////    sqlCon.Close();
                    ////////////    sqlCon.Open();
                    ////////////    SqlCommand mycmd8 = new SqlCommand("select stk_krt_yazici from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_durum=@2 and stk_krt_yazdirilsin='1'  group by stk_krt_yazici ", sqlCon);
                    ////////////    mycmd8.Parameters.Clear();
                    ////////////    mycmd8.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    ////////////    mycmd8.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
                    ////////////    SqlDataAdapter myadpt8 = new SqlDataAdapter(mycmd8);
                    ////////////    DataSet ds8 = new DataSet();
                    ////////////    myadpt7.Fill(ds8);
                    ////////////    DataRowCollection drc8 = ds8.Tables[0].Rows;
                    ////////////    int sayi8 = drc8.Count;
                    ////////////    if (sayi8 > 0)
                    ////////////    {

                    ////////////        foreach (DataRow dr8 in drc8)
                    ////////////        {
                    ////////////            kategori = "1";//dr7["Kategori_Grub"].ToString();
                    ////////////            printeradi = dr8["Kategori_Printer"].ToString();
                    ////////////            //printDocument1.PrinterSettings.PrinterName = dr7["Kategori_Printer"].ToString();
                    ////////////            //e.PageSettings.PrinterSettings.PrinterName="star2";
                    ////////////            //printPreviewDialog1.ShowDialog(this);
                    ////////////            printDocument1.PrinterSettings.PrinterName = "SPR1";

                    ////////////        }
                    ////////////        printDocument1.Print();
                    ////////////    }
                    ////////////    #endregion
                    ////////////}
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
                                printDocument1.PrinterSettings.PrinterName = atananyazici;//printeradi;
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
                                        printDocument1.PrinterSettings.PrinterName = atananyazici;//sonyazici2;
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
                sqlCom.CommandText = "UPDATE sip_temp_tbl SET sip_temp_durum=@2 WHERE sip_temp_adisyon_no=@1 and sip_temp_durum=@3";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
                sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
                if (sqlCom.ExecuteNonQuery() < 1)
                {
                    MessageBox.Show(Dil.MetinCevir("URUNLER_GONDERILMIS"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        public void btnGuncelle_Click(object sender, EventArgs e)
        {
            int aktifTabId;// = tbkat.SelectedTab.Tag; ;
            if (tabid == "1")
            {
                aktifTabId = 1;
            }
            else
            {
                try
                {
                    aktifTabId = Convert.ToInt16(tbkat.SelectedTab.Tag);
                }
                catch
                {
                    aktifTabId = Convert.ToInt32(lblTab.Text);
                }

            }

            KatDoldur();
            TabAc(aktifTabId);
            MasaDoldur();

        }

        private void btnmasaac_Click(object sender, EventArgs e)
        {
            MasaOlustur();
        }

        public static void refresher()
        {

            //btnGuncelle_Click(sender, e);
        }

        private async void saleTimer_Tick(object sender, EventArgs e)
        {
            foreach (string cihazId in cihazListesi)
            {
                await CihazaSatisKontroluYap(cihazId);
            }
        }
        private async Task CihazaSatisKontroluYap(string cihazId)
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string url = $"{apiUrl}?okc_id={cihazId}&password=";
                    var response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        var saleInfo = JsonConvert.DeserializeObject<SalesInfo>(json);

                        if (saleInfo != null)
                        {
                            string total = Convert.ToString(saleInfo.SalesTotal);
                            string orderCode = saleInfo.Document?.OrderCode ?? "???";

                            lstLog.Items.Insert(0, $"[{DateTime.Now:T}] 🧾 {cihazId}: {orderCode} - {total}₺");
                        }
                    }
                    else if (response.StatusCode != HttpStatusCode.NoContent)
                    {
                        lstLog.Items.Insert(0, $"[{DateTime.Now:T}] ❌ {cihazId} → {response.StatusCode}");
                    }
                }
                catch (Exception ex)
                {
                    lstLog.Items.Insert(0, $"[{DateTime.Now:T}] 💥 {cihazId} → {ex.Message}");
                }
            }
        }

        private void btnklavye_Click(object sender, EventArgs e)
        {
            frmAnaForm.ozellikekle = "";
            frmKlawye frm = new frmKlawye();
            frm.ShowDialog();


            if (frm.DialogResult == DialogResult.OK)
            {
                txtyeniad.Text = frmAnaForm.ozellikekle;
                frmAnaForm.ozellikekle = "";
            }
        }

        private void AdisyonUrunDoldur(string seciliAdisyonNo)
        {
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            #region İLGİLİ ADİSYONA AİT ÜRÜNLERİ GETİR
            //tutar3 = 0;
            //double masaToplam = 0;
            ((ListView)adisyonIzlemeForm.Controls["listUrunler"]).Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            //sqlCmd.CommandText = "select *,sum(Adet)as toplamadet,sum(Tutar) as toplamtutar from sip_temp_tablo inner join stk_krt_tbl on Urun_No=stk_krt_id where Adisyon_No=@1 and sip_temp_alt_tip='0' group by Adet,stk_krt_id order by id desc";            
            ////sqlCmd.CommandText = "select stk_krt_id,sip_temp_id,sip_temp_tip,sip_temp_durum,stk_krt_ad," +
            ////    "sip_temp_miktar,sum(sip_temp_miktar)as toplamAdet,sum(sip_temp_tutar) as toplamTutar "+
            ////    "from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id "+
            ////    "where sip_temp_adisyon_no='"+adisyonNo+"' and sip_temp_alt_tip='0' "+
            ////    "group by stk_krt_id,sip_temp_id,sip_temp_tip,sip_temp_durum,stk_krt_ad,sip_temp_miktar "+
            ////    "order by sip_temp_id desc";            //sip_temp_miktar,
            sqlCmd.CommandText = "select stk_krt_id,stk_krt_ad," +
                "sip_temp_miktar,sum(sip_temp_miktar)as toplamAdet,sum(sip_temp_tutar) as toplamTutar,sip_temp_durum ,kullanici_ad " +
                "from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id " +
                "inner join kullanici on sip_temp_ek_kllnc_tnm_id=kullanici_id " +
                "where sip_temp_adisyon_no='" + seciliAdisyonNo + "' and sip_temp_alt_tip='0' " +
                "group by stk_krt_id,stk_krt_ad,sip_temp_durum,sip_temp_miktar,kullanici_ad " +//sip_temp_durum,
                "order by sip_temp_durum desc";            //sip_temp_miktar,
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                DataTable sip_temp = baglanti.TabloyaCek("select sip_temp_id,sip_temp_tip,sip_temp_durum " +
                    "from sip_temp_tbl where sip_temp_adisyon_no='" + seciliAdisyonNo + "' and sip_temp_alt_tip='0' " +
                    "and sip_temp_stk_krt_id='" + dr["stk_krt_id"].ToString() + "' " +
                    "and sip_temp_durum='" + dr["sip_temp_durum"].ToString() + "' " +
                    "and sip_temp_miktar='" + dr["sip_temp_miktar"].ToString() + "' " +
                    "order by sip_temp_id asc");

                ListViewItem lvi = new ListViewItem(new string[]{
                                                                //dr["sip_temp_id"].ToString(),
                                                                sip_temp.Rows[0]["sip_temp_id"].ToString(),
                                                                dr["stk_krt_ad"].ToString(),
                                                                Convert.ToString(Convert.ToDouble(dr["toplamAdet"].ToString()).ToString("#,##0.##")),
                                                                Convert.ToString(Convert.ToDouble(dr["toplamTutar"].ToString()).ToString("#,##0.00")),
                                                                //dr["sip_temp_tip"].ToString(),
                                                                sip_temp.Rows[0]["sip_temp_tip"].ToString(),
                                                                //dr["sip_temp_durum"].ToString(),
                                                                sip_temp.Rows[0]["sip_temp_durum"].ToString(),
                                                                dr["stk_krt_id"].ToString(),
                                                                Convert.ToString(Convert.ToDouble(dr["sip_temp_miktar"].ToString()).ToString("#,##0.##")),
                                                                dr["kullanici_ad"].ToString(),

                        }, -1);
                ((ListView)adisyonIzlemeForm.Controls["listUrunler"]).Items.Add(lvi);
                int renk = ((ListView)adisyonIzlemeForm.Controls["listUrunler"]).Items.Count - 1;
                #region food cost hesaplanacak bilgiler gelecek

                //        mycon.Close();
                //        mycon.Open();
                //        MySqlCommand mycmd1 = new MySqlCommand("select sum(rct_tutar) from rct_tbl where rct_kimdenim_id=@1 group by rct_kimdenim_id ", mycon);
                //        mycmd1.Parameters.Clear();
                //        mycmd1.Parameters.Add("@1", MySqlDbType.VarChar).Value = dr["stk_krt_id"].ToString();
                //        MySqlDataReader mydr1 = mycmd1.ExecuteReader();
                //        if (mydr1.Read())
                //        {
                //            foodcost = foodcost + (Convert.ToDecimal(mydr1.GetString(0).ToString()) * Convert.ToDecimal(dr["Adet"].ToString()));

                //        }
                #endregion

                //if (dr["sip_temp_durum"].ToString() == "1")
                if (sip_temp.Rows[0]["sip_temp_durum"].ToString() == "1")
                {
                    ((ListView)adisyonIzlemeForm.Controls["listUrunler"]).Items[renk].BackColor = System.Drawing.Color.Turquoise;
                }
                else
                {
                    ((ListView)adisyonIzlemeForm.Controls["listUrunler"]).Items[renk].BackColor = System.Drawing.Color.White;
                }
                //MasaToplamBul();

                //        //	tutar3=tutar3+Convert.ToDecimal(dr["Tutar"].ToString().Replace(".",","));

                //    }
                //////masaToplam = masaToplam + Convert.ToDouble(dr["toplamTutar"]);
            }
            ////tutar3 = masaToplam;
            //    food();

            //}

            //else
            //{
            //    MySqlConn.Close();
            //    MySqlConn.Open();
            //    MySqlCmd.CommandText = "delete from sip_detay where Adisyon_No=@1";
            //    MySqlCmd.Parameters.Clear();
            //    MySqlCmd.Parameters.Add("@1", MySqlDbType.VarChar).Value = adisyon;
            //    MySqlCmd.ExecuteNonQuery();
            //    for (int kk = 0; kk < tbkat.TabCount; kk++)
            //    {
            //        for (int jj = 0; jj < tbkat.TabPages[kk].Controls.Count; jj++)
            //        {
            //            if (tbkat.TabPages[kk].Controls[jj].Name == masaid)
            //            {
            //                tbkat.TabPages[kk].Controls[jj].BackColor = System.Drawing.Color.LightSteelBlue;
            //                break;
            //            }
            //        }

            //    }
            //}
            //mycon.Close();




            #endregion
        }
        private void AdisyonKapatilmisMi()
        {
            if (adisyonNo != "0")
            {
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "select sip_detay_id from sip_detay_tbl " +
                    "where sip_detay_adisyon_no='" + adisyonNo + "' " +
                    "and sip_detay_alt_adisyon='0'";      //ALT_ADİSYON 0 İSE ADİSYON BASILMAMIŞ, 1 İSE ADİSYON BASILMIŞ DEMEKTİR.     
                SqlDataReader myDr = sqlCmd.ExecuteReader();
                if (myDr.Read())
                {
                    AdisyonAcik = "HAYIR";
                }
                else
                    AdisyonAcik = "EVET";
            }

        }
        private void btnHesapKapat_Click(object sender, EventArgs e)
        {


            //


            if (aktifMasaId != "")
            {
                string renkmasasi = aktifMasaId;
                AdisyonKapatilmisMi();
                if (adisyonDeger == "1")
                {
                    if (frmAnaForm.adisyonKes == true)
                    {


                        if (AdisyonAcik == "EVET")
                        {
                            frmHesapKapat.islemTip = "0";
                            if (acilisKontrol == false)
                            {
                                kullaniciIslem = "2";//hesap kapat
                                frmKullaniciGiris frm = new frmKullaniciGiris();
                                frm.ShowDialog();
                            }
                            else
                            {
                                frmHesapKapat frm = new frmHesapKapat();
                                frm.ShowDialog();
                            }

                            //AcBak();
                            Renklendir();
                        }
                        else
                        {
                            MessageBox.Show(Dil.MetinCevir("ADISYON_BASILMAMIS"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                        }
                    }

                    else
                    {
                        frmHesapKapat.islemTip = "1";
                        if (acilisKontrol == false)
                        {
                            kullaniciIslem = "2";//hesap kapat
                            frmKullaniciGiris frm = new frmKullaniciGiris();
                            frm.ShowDialog();
                        }
                        else
                        {
                            frmHesapKapat frm = new frmHesapKapat();
                            frm.ShowDialog();
                        }

                        //AcBak();
                        Renklendir();
                    }
                }
                else
                {
                    MessageBox.Show(Dil.MetinCevir("HESAP_KAPATILACAK_MASA_SECIN"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("HESAP_KAPATILACAK_MASA_SECIN"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            //AcBak();
            Renklendir();
        }

        private void frmAnaForm_Activated(object sender, EventArgs e)
        {

            frmAnaForm.formacikmi = "0";
            TmRefresh.Start();
            if (lblGuncelle.Text == "1")
            {
                btnGuncelle_Click_1(this, e);
                lblGuncelle.Text = "";
            }

            lblTab.Text = kontrollabel;
            // btnGuncelle_Click_1(sender, e);
            //tmScreen.Start();
        }

        private void btnIade_Click(object sender, EventArgs e)
        {


            if (adisyonNo != "0")
            {
                String AdisyonBasilmis = baglanti.SqlSonucu("select sip_detay_id from sip_detay_tbl " +
                    "where sip_detay_adisyon_no='" + adisyonNo + "' and sip_detay_alt_adisyon='1'");
                if (AdisyonBasilmis != "")
                {
                    MessageBox.Show(Dil.MetinCevir("ADISYON_BASILMIS_IADE_YAPILAMAZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (acilisKontrol == false)
                {
                    kullaniciIslem = "4";
                    frmKullaniciGiris frm = new frmKullaniciGiris();
                    frm.ShowDialog();
                }
                else
                {
                    frmIade frm = new frmIade();
                    frm.ShowDialog();
                }
                Renklendir();
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("ACIK_MASA_SECIN"), "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void TabAc(int secilenTabId)
        {
            for (int s = 0; s < tbkat.TabPages.Count; s++)
            {
                if (secilenTabId == Convert.ToInt16(tbkat.TabPages[s].Tag))
                {
                    tbkat.SelectedTab = tbkat.TabPages[s];
                    btnKatGoster.Text = tbkat.TabPages[s].Text;
                }
            }
        }

        private void Renklendir()
        {

            //int aktifTabId;// = tbkat.SelectedTab.Tag; ;
            //if (tabid == "1")
            //{
            //    aktifTabId = 1;
            //}
            //else
            //{
            //    try
            //    {
            //        aktifTabId = Convert.ToInt16(tbkat.SelectedTab.Tag);
            //    }
            //    catch
            //    {
            //        aktifTabId = Convert.ToInt32(lblTab.Text);
            //    }

            //}

            //KatDoldur();
            //TabAc(aktifTabId);
            //  MasaDoldur();




            if (sqlconyesil.ConnectionString == "")
            {
                sqlconyesil.ConnectionString = baglanti.adres2();
            }


            sqlconyesil.Close();
            sqlconyesil.Open();
            SqlCommand sqlgond1 = new SqlCommand("select sip_detay_alt_adisyon " +
                "from sip_detay_tbl " +
                "where sip_detay_masa_id='" + aktifMasaId + "' and sip_detay_masa_durum='0'", sqlconyesil);
            sqlgond1.Parameters.Clear();


            SqlDataReader drgon = sqlgond1.ExecuteReader();
            if (drgon.Read())
            {
                AcikMi = "1";
                if (drgon["sip_detay_alt_adisyon"].ToString() == "0")
                {
                    AdisyonAcik = "EVET";
                }
                else
                {
                    AdisyonAcik = "HAYIR";
                }
            }
            else
            {
                AcikMi = "0";
                adisyonNo = "0";
                AdisyonAcik = "HAYIR";
            }
            drgon.Close();
            sqlgond1.Parameters.Clear();



            sqlconyesil.Close();
            sqlconyesil.Open();
            SqlCommand sqlgond = new SqlCommand("select sip_temp_durum from sip_temp_tbl inner join sip_detay_tbl on " +
                        "sip_temp_adisyon_no=sip_detay_adisyon_no where sip_detay_masa_id=@1 and sip_temp_durum='0'", sqlconyesil);
            sqlgond.Parameters.Clear();
            sqlgond.Parameters.Add("@1", SqlDbType.VarChar).Value = aktifMasaId;
            SqlDataReader drgond = sqlgond.ExecuteReader();
            if (drgond.Read())
            {
                aktifMasaButton.BackColor = AnaSayfaMasaRenkGonderilmisSiparis();
            }
            else
            {


                if (AdisyonAcik == "EVET")
                {
                    aktifMasaButton.BackColor = AnaSayfaMasaRenkAdisyonAcik();
                    AdisyonAcik = "";
                }
                else
                {
                    if (AcikMi == "1")
                    {
                        aktifMasaButton.BackColor = AnaSayfaMasaRenkUyari();
                        AdisyonAcik = "";
                    }
                    else
                    {
                        if (aktifMasaButton != null)
                        {
                            aktifMasaButton.BackColor = Color.Transparent;// System.Drawing.Color.Transparent;
                            AdisyonAcik = "";
                        }
                    }
                }

            }







            //   MasaDoldur();

            //if (aktifMasaButton != null)
            //{
            //    ilkAcilistaRenklendir(aktifMasaId);
            //    if (AdisyonAcik == "EVET")
            //    {
            //        aktifMasaButton.BackColor = System.Drawing.Color.Yellow;
            //        AdisyonAcik = "";
            //    }
            //    else
            //    {
            //        if (AcikMi == "1")
            //        {
            //            aktifMasaButton.BackColor = System.Drawing.Color.Red;
            //            AdisyonAcik = "";
            //        }
            //        else
            //        {
            //            aktifMasaButton.BackColor = System.Drawing.Color.Transparent;
            //            AdisyonAcik = "";
            //        }
            //    }
            //}
        }

        private void btnHesapAktar_Click(object sender, EventArgs e)
        {
            if (acilisKontrol == false)
            {
                kullaniciIslem = "8";
                frmKullaniciGiris frm = new frmKullaniciGiris();
                frm.ShowDialog();
            }
            else
            {
                frmHesapAktar frm = new frmHesapAktar();
                frm.ShowDialog();
            }
            int aktifTabId = Convert.ToInt16(tbkat.SelectedTab.Tag);
            KatDoldur();
            MasaDoldur();
            TabAc(aktifTabId);

        }

        private string TelefonNoTamamla(string numara)
        {
            string tamNumara = numara;
            if (numara.Length == 7)
            {
                tamNumara = TelefonAlanKod + numara;
            }
            return tamNumara;
        }

        // public void callerId_OnCallerID(object sender, Ax_CIDshowPlus.ICIDshowPlusEvents_OnCallerIDEvent e)

        private void CallerID([MarshalAs(UnmanagedType.BStr)] string DeviceSerial, [MarshalAs(UnmanagedType.BStr)] string Line, [MarshalAs(UnmanagedType.BStr)] string PhoneNumber, [MarshalAs(UnmanagedType.BStr)] string DateTime, [MarshalAs(UnmanagedType.BStr)] string Other)
        {
            
          //  frmCallerId  frm = new frmCallerId();


        //    frmCallerId frm = new frmCallerId();
         
          



            string gelenAramaNo = TelefonNoTamamla(PhoneNumber);
            #region SON GELEN ARAMAYI LABEL A YAZ
            string arayan = baglanti.SqlSonucu("select cr_krt_unvan from cr_krt_tbl " +
                "where cr_krt_telefonno1 like '%" + PhoneNumber + "%' and cr_krt_durum='1'");
            if (arayan == "")
            {
                arayan = "YENİ MÜŞTERİ";
            }
            callerIdForm.Controls["UyariLB"].Text = arayan + " : " + gelenAramaNo;
            #endregion
            #region CALLER ID FORMUNDAKİ GELEN ARAMALAR LİSTESİNE YAZ
            int index = ((ListView)callerIdForm.Controls["groupForm"].Controls["listGelen"]).Items.Count;
           // int index1 = ((ListView)frm.Controls["groupForm"].Controls["listGelen"]).Items.Count;
            ListViewItem lvi = new ListViewItem(new string[]{
                     "1",
                         DateTime.Substring(6,DateTime.Length-6),                       
                    gelenAramaNo,
				    index.ToString(),
		            arayan,
                    }, -1);
            ((ListView)callerIdForm.Controls["groupForm"].Controls["listGelen"]).Items.Add(lvi);

           // ((ListView)frm.Controls["groupForm"].Controls["listGelen"]).Items.Add(lvi);
            #endregion
            #region EĞER PAKET FORMU AÇIK İSE, PAKET FORMUNDAKİ GELEN ARAMALAR LİSTESİNE YAZ
            try
            {
                lvi = new ListViewItem(new string[]{
                   "1",
                   DateTime.Substring(6,DateTime.Length-6),                       
                    gelenAramaNo,
				    index.ToString(),
		            arayan,
                    }, -1);
                ((ListView)paketForm.Controls["pnForm"].Controls["tabForm"].Controls["tabBir"].Controls["pnGelenArama"].Controls["groupGelenArama"].Controls["listGelenArama"]).Items.Add(lvi);
            }
            catch { }
            #endregion

            if (frmAnaForm.formacikmi == "0")
            {
                callerIdForm.Opacity = 1;
                callerIdForm.Show();
                callerIdForm.TopMost = true;
                callerIdForm.Activate();

                if (ActiveForm == this)
                {
                    callerIdFormAcBuyuk();
                }
                else
                {
                    callerIdFormAcKucuk();
                }
            }
          //  callerIdForm.ShowDialog();
            //frm.Opacity = 1;
            //frm.ShowDialog();

        }

        public static void callerIdFormAcBuyuk()
        {
            if (Application.OpenForms.Count <= 3)
            {
                while (tun > 1)
                {
                    // callerIdForm.Location = new Point(callerIdFormX, callerIdFormY + tun);
                    //callerIdForm.Opacity = 0.8;
                    callerIdForm.Opacity = 1;
                    callerIdForm.Show();
                    callerIdForm.Activate();
                    tun -= 1;
                    acikk = 1;

                }
                tun = 150;//230;

            }
        }
        public static void callerIdFormAcKucuk()
        {
            //  callerIdForm.Location = new Point(callerIdFormX, callerIdFormY+150);
          //  callerIdForm.Opacity = 0.8;
            callerIdForm.Opacity = 1;
            callerIdForm.Show();
            callerIdForm.Activate();
            acikk = 0;
        }
        public static void callerIdFormKapa()
        {

            //while (tun < 230)
            while (tun < 150)
            {
                //  callerIdForm.Location = new Point(callerIdFormX, callerIdFormY + tun);
                callerIdForm.Opacity = 1;
                callerIdForm.Show();
                callerIdForm.Activate();
                tun += 1;
                acikk = 0;
            }
            tun = 150;

        }
        private void tmCallerId_Tick(object sender, EventArgs e)
        {

        }

        private void frmAnaForm_Deactivate(object sender, EventArgs e)
        {
            TmRefresh.Stop();
        }

        private void frmAnaForm_Leave(object sender, EventArgs e)
        {
            //callerIdForm.Opacity = 0;
            this.Enabled = false;
        }


        public static void CallerIdEkranKucult()
        {
            if (callerIdTakip == true)
            {
                // callerIdForm.Location = new Point(callerIdFormX, callerIdFormY + 200);
                acikk = 0;
            }
        }
        private void yaz()
        {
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




                    sqlCon.Close();
                    sqlCon.Open();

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
                        #region kategori seçili ise gonder bolumu
                        string sonyazici = "";
                        int sayac = 0;
                        foreach (DataRow dr7 in drc7)
                        {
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
                                    bekle = "1";
                                    //lblYazici.Text = sonyazici;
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
                                printDocument1.PrinterSettings.PrinterName = atananyazici;//printeradi;
                                bekle = "1";
                                // lblYazici.Text = sonyazici;
                                atananyazici = sonyazici;
                                try
                                {
                                    printDocument1.Print();
                                }
                                catch
                                {
                                    return;
                                }
                                //printDocument1.Print();
                                atananyazici = "";
                                sonyazici = printeradi;
                            }
                            sayac++;
                        }
                        #endregion
                    }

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
                                        printDocument1.PrinterSettings.PrinterName = atananyazici;//sonyazici2;
                                        bekle = "1";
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
                                    bekle = "1";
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

                #endregion
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "UPDATE sip_temp_tbl SET sip_temp_durum=@2 WHERE sip_temp_adisyon_no=@1 and sip_temp_durum=@3";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
                sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
                if (sqlCom.ExecuteNonQuery() < 1)
                {
                    MessageBox.Show(Dil.MetinCevir("URUNLER_GONDERILMIS"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    sqlCon.Close();
                }
                else
                {

                }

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
            Renklendir();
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
                MessageBox.Show(Dil.MetinCevir("GONDERILECEK_URUN_YOK"), Dil.MetinCevir("HATA"));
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
                MasaDoldur();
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
        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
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
            //////////////                    SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2" + (!baglanti.AdisyonYazdirmadaSipDetayOzellikAciklamasi ? " and 1=0" : ""), sqlCon);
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
            //////////////                            SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2" + (!baglanti.AdisyonYazdirmadaSipDetayOzellikAciklamasi ? " and 1=0" : ""), sqlCon);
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
                        "sum(sip_temp_miktar)as toplam,sip_temp_porsiyon_miktar as adet,sum(sip_temp_tutar)as tutartoplam,sip_temp_porsiyon,sip_temp_alt_ad from sip_temp_tbl " +
                        "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id " +
                        "left join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id " +
                        "left join kategori on tbl_kategori_urun_kat_id=Kategori_id " +
                        "where stk_krt_yazdirilsin='1' and sip_temp_adisyon_no=@1 " +
                        "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' and sip_temp_durum='0' " +
                        "and (Kategori_Printer='" + atananyazici + "' or stk_krt_yazici='" + atananyazici + "') " +
                        "group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
                        "sip_temp_alt_id,sip_temp_miktar,sip_temp_porsiyon,sip_temp_porsiyon_miktar,sip_temp_alt_ad order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar";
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
                                    string miktar = dr["sip_temp_miktar"].ToString();
                                    miktar = Convert.ToString(Convert.ToDecimal(miktar).ToString("#,##0.##"));
                                    e.Graphics.DrawString(miktar + "      " + adet + pors, font2, siyah, Convert.ToInt32(dizayn64), y);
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
                                SqlCommand mycmd7 = new SqlCommand(baglanti.SqlEkstraEkleAdisyonFrom() +
                                    "where e.ekstra_ekle_stk_krt_id=@1 and e.ekstra_ekle_adisyon_no=@2 and e.ekstra_ekle_sip_temp_id=@3", sqlCon);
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
                        //////////SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
                        //////////" where sip_temp_adisyon_no=@1 and sip_temp_durum='0' and sip_temp_stk_krt_id='1' group by sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar", sqlCon);
                        //////////mycmd11.Parameters.Clear();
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
                                        e.Graphics.DrawString(string.Format(" {0}    {1,5:#,###.00;-#,###.00}", "", Convert.ToDecimal(drkar["sip_temp_tutar"].ToString()).ToString("#,##0.00")), font2, siyah, Convert.ToInt32(dizayn66), y, drawFormat);
                                        y = y + Convert.ToInt32(dizayn68);
                                        #region ekstra ozellik ekleye bakılıyor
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
                                                e.Graphics.DrawString(ozelad1, font2, siyah, 20, y);
                                                y = y + 5;

                                            }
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
            lblYazici.Text = "";
            bekle = "0";
        }

        private void printDocument1_PrintPage2(object sender, PrintPageEventArgs e)
        {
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
                    e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), font, siyah, Convert.ToInt32(dizayn2) + 5, Convert.ToInt32(dizayn3) + 5);
                    if (dizayn91 == "0")
                    {
                        e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn11 + " " + pgarson, fontBold, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
                    }
                    //////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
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
                    SqlCommand mycmd = new SqlCommand("select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar,sip_temp_porsiyon," +
                        "sum(sip_temp_miktar)as toplam,sip_temp_porsiyon_miktar as adet,sum(sip_temp_tutar)as tutartoplam from sip_temp_tbl " +
                        "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 " +
                        "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' and sip_temp_durum='0' group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
                        "sip_temp_alt_id,sip_temp_miktar,sip_temp_porsiyon_miktar order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar", sqlCon);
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
                                    string miktar = dr["toplam"].ToString();
                                    miktar = Convert.ToString(Convert.ToDecimal(miktar).ToString("#,##0.##"));
                                    e.Graphics.DrawString(miktar + "      " + adet + pors, font2, siyah, Convert.ToInt32(dizayn64), y);
                                    //e.Graphics.DrawString(toplam, font2, siyah, Convert.ToInt32(dizayn66), y);
                                }
                                #region ekstra ozellik ekleye bakılıyor
                                sqlCon.Close();
                                sqlCon.Open();
                                SqlCommand mycmd7 = new SqlCommand(baglanti.SqlEkstraEkleAdisyonFrom() +
                                    "where e.ekstra_ekle_stk_krt_id=@1 and e.ekstra_ekle_adisyon_no=@2 and e.ekstra_ekle_sip_temp_id=@3", sqlCon);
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

                                #endregion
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
                                #endregion
                                y = y + Convert.ToInt32(dizayn68);

                            #endregion

                            }
                        }
                    #endregion
                        #region karısık bas
                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
                        " where sip_temp_adisyon_no=@1 and sip_temp_stk_krt_id='1' group by sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar", sqlCon);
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
                                        SqlCommand mycmd7 = new SqlCommand(baglanti.SqlEkstraEkleAdisyonFrom() +
                                            "where e.ekstra_ekle_stk_krt_id=@1 and e.ekstra_ekle_adisyon_no=@2 and e.ekstra_ekle_sip_temp_id=@3", sqlCon);
                                        mycmd7.Parameters.Clear();
                                        mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        //mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        //mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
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
                                        SqlCommand mycmd7 = new SqlCommand(baglanti.SqlEkstraEkleAdisyonFrom() + "where e.ekstra_ekle_stk_krt_id=@1", sqlCon);
                                        mycmd7.Parameters.Clear();
                                        mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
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

                        //font = new Font("Times New Roman", 11);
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

            bekle = "0";
        }

        private void btnAdisyonParcala_Click(object sender, EventArgs e)
        {
            ////frmAdisyonBol frm = new frmAdisyonBol();
            ////lblTab.Text = Convert.ToString(tbkat.SelectedTab.Tag);
            ////frm.lblAnaTab.Text = lblTab.Text.ToString();
            ////frm.ShowDialog();
            ////btnGuncelle_Click_1(null, null);
            //TmRefresh.Stop();
            //lblTab.Text = Convert.ToString(tbkat.SelectedTab.Tag);


            adisyonIzlemeForm.Opacity = 1;
            adisyonIzlemeForm.Activate();
            adisyonBilgileriniAktar(sender, e);



        }


        private void button1_Click_1(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
            try
            {
                //foreach (Form form in OwnedForms)
                foreach (Form f in Application.OpenForms)
                {
                    string name = f.Name.ToString();
                    if (f.Name == "frmAdisyonIzleme")
                    {
                        f.Opacity = 0;
                    }
                }
            }
            catch
            {

            }
        }

        private void frmAnaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Sabitler.kapatmakontrol();
            if (sonuc == "0")
            {
                e.Cancel = true;
            }
            else
            {
                // RESISFRONT kapanırken müşteri ekranındaki aktif kullanıcıyı sıfırla.
                if (CustomerDisplayService.IsEnabled && !string.IsNullOrWhiteSpace(kullaniciId) && int.TryParse(kullaniciId, out var aktifKid))
                {
                    try
                    {
                        var svc = new CustomerDisplayService();
                        svc.OturumSifirlaAsync(aktifKid).GetAwaiter().GetResult();
                    }
                    catch
                    {
                    }
                }
            }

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
        private void frmAnaForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            FindAndKillProcess("RESISFRONTDLL");


        }

        private void kontrolgonderildisayisi()
        {
            try
            {
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.Parameters.Clear();
                sqlCmd.CommandText = "select count(sip_temp_id) as gonderildisayi from sip_temp_tbl where sip_temp_durum='1' or sip_temp_pda_gonder>'0'";
                SqlDataReader drgond = sqlCmd.ExecuteReader();
                if (drgond.Read())
                {
                    kontrolgonderildisayi = drgond["gonderildisayi"].ToString();
                }
                else
                {
                    kontrolgonderildisayi = "0";
                }
                sqlCon.Close();
            }
            catch
            {
                sqlCon.Close();
            }
        }
        private void kontrolUrunsayisi()
        {
            try
            {
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.Parameters.Clear();
                sqlCmd.CommandText = "select count(sip_temp_id) as gonderildisayi from sip_temp_tbl";
                SqlDataReader drgond = sqlCmd.ExecuteReader();
                if (drgond.Read())
                {
                    kontrolUrunSayi = drgond["gonderildisayi"].ToString();
                }
                else
                {
                    kontrolUrunSayi = "0";
                }
                sqlCon.Close();
            }
            catch
            {
                sqlCon.Close();
            }
        }
        private void Urunsayisi()
        {
            try
            {
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.Parameters.Clear();
                sqlCmd.CommandText = "select count(sip_temp_id) as gonderildisayi from sip_temp_tbl where sip_temp_durum='1'";
                SqlDataReader drgond = sqlCmd.ExecuteReader();
                if (drgond.Read())
                {
                    UrunSayi = drgond["gonderildisayi"].ToString();
                }
                else
                {
                    UrunSayi = "0";
                }
                sqlCon.Close();
            }
            catch
            {
                sqlCon.Close();
            }
        }
        private void kontrolbasilanadisyonsayisi()
        {
            try
            {
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.Parameters.Clear();
                sqlCmd.CommandText = "select count(sip_detay_id) as adisyonsayi from sip_detay_tbl where sip_detay_hesap_tipi='0' and sip_detay_alt_adisyon='1'";
                SqlDataReader drgond = sqlCmd.ExecuteReader();
                if (drgond.Read())
                {
                    kontrolbasilanadisyon = drgond["adisyonsayi"].ToString();
                }
                else
                {
                    kontrolbasilanadisyon = "0";
                }
                sqlCon.Close();
            }
            catch
            {
                sqlCon.Close();
            }
        }

        private void kontroladisyonsayisi()
        {
            try
            {
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.Parameters.Clear();
                sqlCmd.CommandText = "select count(sip_detay_id) as adisyonsayi from sip_detay_tbl where sip_detay_hesap_tipi='0'";
                SqlDataReader drgond = sqlCmd.ExecuteReader();
                if (drgond.Read())
                {
                    kontroladisyonsayi = drgond["adisyonsayi"].ToString();
                }
                else
                {
                    kontroladisyonsayi = "0";
                }
                sqlCon.Close();
            }
            catch
            {
                sqlCon.Close();
            }
        }
        private void TmRefresh_Tick(object sender, EventArgs e)
        {
            Application.DoEvents();
            //kontrolgonderildisayisi();
            //kontroladisyonsayisi();
            //kontrolbasilanadisyonsayisi();
            //kontrolUrunsayisi();
            //if (kontroladisyonsayi!=adisyonsayi)
            //{

            //    btnGuncelle_Click_1(null, null);
            //    adisyonsayi = kontroladisyonsayi;

            //}
            //if (kontrolgonderildisayi!=gonderildisayi)
            //{
            //     btnGuncelle_Click_1(null, null);
            //     gonderildisayi = kontrolgonderildisayi;
            //}
            //if (basilanadisyon!=kontrolbasilanadisyon)
            //{
            //    btnGuncelle_Click_1(null, null);
            //    basilanadisyon = kontrolbasilanadisyon;
            //}
            //if (UrunSayi != kontrolUrunSayi)
            //{
            //    btnGuncelle_Click_1(null, null);
            //    UrunSayi = kontrolUrunSayi;
            //}
            btnGuncelle_Click_1(null, null);
            aktifMasaId = "";

        }
        public static string kontrollabel = "";

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                kullaniciIslem = "100";
                frmKullaniciGiris frmKull = new frmKullaniciGiris();
                frmKull.ShowDialog();// Dialog();
                if (frmKull.DialogResult == DialogResult.OK)
                {
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "1", btnAdisyon, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "4", btnPaket, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "5", btnHizliSatis, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "6", btnHesapKapat, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "7", btnUrunEkle, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "8", btnGonder, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "9", btnGuncelle, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "10", btnFisBas, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "11", btnIndirim, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "12", btnHesapAktar, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "13", btnAdisyonParcala, "1");
                    baglanti.kullaniciYetkiKontrolButon(kullaniciId, "14", btnIade, "1");

                }
            }
            catch { }
        }

        private void tmScreen_Tick(object sender, EventArgs e)
        {
            //ScreenSaver();
        }

        private void btnGuncelle_Click_1(object sender, EventArgs e)
        {
            guncelleme();


        }
         private void guncelleme()
        {

            int aktifTabId;// = tbkat.SelectedTab.Tag; ;
            if (tabid == "1")
            {
                aktifTabId = 1;
            }
            else
            {
                try
                {
                    aktifTabId = Convert.ToInt16(tbkat.SelectedTab.Tag);
                }
                catch
                {
                    aktifTabId = Convert.ToInt32(lblTab.Text);
                }

            }

            KatDoldur();
            TabAc(aktifTabId);
            MasaDoldur();
        }
        private void frmAnaForm_Shown(object sender, EventArgs e)
        {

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
                    "sum(sip_temp_miktar)as toplam,sip_temp_porsiyon_miktar as adet,sum(sip_temp_tutar)as tutartoplam,sip_temp_porsiyon,menu_tnm_icerik_id,menu_tnm_urun_id,menu_tnm_miktar from sip_temp_tbl " +
                    " inner join menu_tnm_tbl ON menu_tnm_urun_id = sip_temp_stk_krt_id " +
                    " INNER JOIN stk_krt_tbl ON menu_tnm_icerik_id = stk_krt_id" +
                    " left join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id " +
                    " left join kategori on tbl_kategori_urun_kat_id=Kategori_id " +
                    "where stk_krt_yazdirilsin='1' and sip_temp_adisyon_no=@1 " +
                    "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' and sip_temp_durum='0' " +
                    "and (Kategori_Printer='" + atananyazici + "' or stk_krt_yazici='" + atananyazici + "') " +
                    "group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
                    "sip_temp_alt_id,sip_temp_miktar,sip_temp_porsiyon,sip_temp_porsiyon_miktar,menu_tnm_icerik_id,menu_tnm_urun_id,menu_tnm_miktar order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar";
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
                                                " where menu_tnm_urun_id=@1 ";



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
                                string miktar = dr["menu_tnm_miktar"].ToString();//dr["sip_temp_miktar"].ToString();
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
                    y = y + Convert.ToInt32(dizayn68);
                    //if (dizayn96 == "0")
                    //{

                    for (int i = 0; i < (1); i++)
                    {
                        y = y + 10;
                        e.Graphics.DrawString(".", font, siyah, 0, y, drawFormat);
                    }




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

            lblYazici.Text = "";
            bekle = "0";
        }

        private void btnaddegis_Click(object sender, EventArgs e)
        {
            if (aktifMasaId != "")
            {


                //aktifMasaId
                pnladdegis.Visible = true;



            }

        }

        private void btniptal_Click(object sender, EventArgs e)
        {
            pnladdegis.Visible = false;
        }

        private void btnaddegis_MouseDown(object sender, MouseEventArgs e)
        {
            // btnaddegis.BackgroundImage = RESISFRONT.Properties.Resources.cikis2;
        }

        private void btnaddegis_MouseUp(object sender, MouseEventArgs e)
        {
            //            btnaddegis.BackgroundImage = RESISFRONT.Properties.Resources.cikis1;
        }

        private void btnadkaydet_Click(object sender, EventArgs e)
        {
            if (txtyeniad.Text != "")
            {
                baglanti.SqlSonucu1("select masa_ad from masa_tbl  where masa_id='" + aktifMasaId + "'");

                baglanti.sqlCumlesiYolla("update masa_tbl set masa_ad='" + txtyeniad.Text + "' where masa_id='" + aktifMasaId + "'");
                pnladdegis.Visible = false;
                txtyeniad.Text = "";

                int aktifTabId;// = tbkat.SelectedTab.Tag; ;
                if (tabid == "1")
                {
                    aktifTabId = 1;
                }
                else
                {
                    try
                    {
                        aktifTabId = Convert.ToInt16(tbkat.SelectedTab.Tag);
                    }
                    catch
                    {
                        aktifTabId = Convert.ToInt32(lblTab.Text);
                    }

                }

                KatDoldur();
                TabAc(aktifTabId);
                MasaDoldur();
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("MASA İSMİ BOŞ OLAMAZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

        }


        private void XmlOkuyazarkasa()
        {

            try
            {
                DataSet dsxml = new DataSet();

                System.IO.FileStream myFileStream = new System.IO.FileStream("C:/Program Files/Fayda Resis/yazarkasa.xml", System.IO.FileMode.Open);
                System.Xml.XmlTextReader myXmlReader = new System.Xml.XmlTextReader(myFileStream);
                dsxml.ReadXml(myXmlReader, XmlReadMode.ReadSchema);
                myXmlReader.Close();

                for (int f = 0; f < dsxml.Tables[0].Rows.Count; f++)
                {
                    #region yazarkasaalrı değişkene ata
                    if (f == 0)
                    {
                        ipadresyazarkasa = dsxml.Tables[0].Rows[f]["ipadresyazarkasa"].ToString();
                        portyazarkasa = dsxml.Tables[0].Rows[f]["portyazarkasa"].ToString();
                        terminalid = dsxml.Tables[0].Rows[f]["terminalid"].ToString();
                    }

                    #endregion
                }

            }
            catch
            {
                MessageBox.Show("Lütfen Arka Yüzden Yazar kasa Ayarlarını Yapınız.");
            }

        }


        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            pnKat.Height = 36;
        }

        private void btngider_Click(object sender, EventArgs e)
        {
            frmSirketGider frm = new frmSirketGider();
            frm.ShowDialog();
        }

        private void port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            // Show all the incoming data in the port's buffer
            Console.WriteLine(serialPort1.ReadExisting());
        }
        private void btnnot_Click(object sender, EventArgs e)
        {

            frmnot frm = new frmnot();
            frm.ShowDialog();

            //frmPosTest frm = new frmPosTest();
            //frm.ShowDialog();



        }

        private void tmryemeksepetikontrol_Tick(object sender, EventArgs e)
        {
            try
            {

                yemek_siparis_adet();
            }
            catch
            {
            }
        }


        private void yemek_siparis_adet()
        {
            DataSet ds = new DataSet();
            com.yemeksepeti.messaging.Integration iws = new com.yemeksepeti.messaging.Integration();
            iws.AuthHeaderValue = new com.yemeksepeti.messaging.AuthHeader();
            iws.AuthHeaderValue.UserName = frmAnaForm.yemeksepeti_kuladi;
            iws.AuthHeaderValue.Password = frmAnaForm.yemeksepeti_sifre;



            string result = iws.GetTopMessages(10);
            if (result.Length > 0)
            {
                MessageBox.Show(result);
            }
            //textBox1.Text = mess;
            // MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(iws.GetTopMessages(1)));

            //     XmlDocument doc = new XmlDocument();

            //     doc.Load(ms);

            //     XmlNodeReader reader = new XmlNodeReader(doc);


            //     XmlNodeList xnList = doc.SelectNodes("/messages/order");
            //     foreach (XmlNode xn in xnList)
            //     {
            //     }



        }

        private void yemsep_Click(object sender, EventArgs e)
        {



           // string adresdeger = "deliklitaş maha asarcıklı cd kadıoğlu apartmanı 18/6 eskişehir türkiye selmanı pak cd ali kemal cd no41";
           // string adres1="";
           //string adres21="";
           // string adres31="";

           // if (adresdeger.Length > 45)
           // {
           //     adres1 = adresdeger.Substring(0, 44);
           //     if (adresdeger.Length - 44 > 45)
           //     {
           //         adres21 = adresdeger.Substring(44, 44);
           //         if (adresdeger.Length - 44 > 88)
           //         {
           //             adres31 = adresdeger.Substring(88, 44);
           //         }
           //         else
           //             adres31 = adresdeger.Substring(88, adresdeger.Length - 88);
           //     }
           //     else
           //         adres21 = adresdeger.Substring(44, adresdeger.Length - 44);


           // }
           // else
           //     adres1 = adresdeger;


           // MessageBox.Show(adres1 );
           // MessageBox.Show(adres21 );
           // MessageBox.Show(adres31);


            //try
            //{

                player.Stop();
                frmyemeksepetisiparis frm = new frmyemeksepetisiparis();
                frm.Show();

            //}
            //catch
            //{
            //}
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            try
            {
                frmyemeksepetisiparis frm = new frmyemeksepetisiparis();
                frm.Show();
            }
            catch
            {
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            ////////try
            ////////{
            ////////    DataSet ds = new DataSet();
            ////////    com.yemeksepeti.messaging.Integration iws = new com.yemeksepeti.messaging.Integration();
            ////////    iws.AuthHeaderValue = new com.yemeksepeti.messaging.AuthHeader();
            ////////    iws.AuthHeaderValue.UserName = frmAnaForm.yemeksepeti_kuladi;
            ////////    iws.AuthHeaderValue.Password = frmAnaForm.yemeksepeti_sifre;


            ////////    if (iws.GetTopMessages(1) != null)
            ////////    {
            ////////        //button7.Text = "YEMEK SEPETİ SİPARİŞ VAR";
            ////////        //button7.BackColor = System.Drawing.Color.Red;

                  

            ////////        string path = "C:\\Program files\\resis\\cal.wav"; // Çalmasini istediginiz ses dosyasinin yolu

            ////////        player.SoundLocation = path;

            ////////        player.Play();



            ////////    }
            ////////    else
            ////////    {
            ////////        //button7.Text = "YEMEK SEPETİ";
            ////////        //button7.BackColor = System.Drawing.Color.White;
            ////////    }
            ////////}
            ////////catch
            ////////{
            ////////}


            try
            {
                DataSet ds = new DataSet();
                com.yemeksepeti.messaging.Integration iws = new com.yemeksepeti.messaging.Integration();
                iws.AuthHeaderValue = new com.yemeksepeti.messaging.AuthHeader();
                iws.AuthHeaderValue.UserName = frmAnaForm.yemeksepeti_kuladi;
                iws.AuthHeaderValue.Password = frmAnaForm.yemeksepeti_sifre;


                if (iws.GetTopMessages(1) != null)
                {
                    yemsep.Text = "YEMEK SEPETİ SİPARİŞ VAR";
                    yemsep.BackColor = Color.FromArgb(245, 170, 168);
                    yemsep.BackgroundImage = null;
                    SoundPlayer player = new SoundPlayer();

                    string path = "C:\\Program files\\resis\\cal.wav"; // Çalmasini istediginiz ses dosyasinin yolu

                    player.SoundLocation = path;

                    player.Play();



                }
                else
                {
                    yemsep.Text = "YEMEK SEPETİ";
                    AnaSayfaPastelKomutButonuStil(yemsep);
                }
            }
            catch
            {
            }


        }

        private void printDocument3_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font normalFont = new Font("Arial", 16);
            Graphics g = e.Graphics;



            string ant_amac = "kursat korkmaz deneme 12345567899 deneme deneme dedik ";
            SizeF layoutSize1 = new SizeF(Convert.ToSingle(200), 0F);
            SizeF stringSize1 = new SizeF();
            int satir = 0;
            if (ant_amac.Trim().Length != 0)
            {
                stringSize1 = g.MeasureString(ant_amac.Trim(), normalFont, layoutSize1);
                satir = Convert.ToInt32(stringSize1.Height) + 20;
                System.Drawing.Brush br2 = new SolidBrush(Color.PapayaWhip);
                g.FillRectangle(br2, 21, 115, 170, satir);
                g.DrawString(ant_amac.Trim(), normalFont, new SolidBrush(Color.Black), new RectangleF(new PointF(21, 115), layoutSize1));
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
           // sp.Write("15.00 tl");
        }

        private void button4_Click_2(object sender, EventArgs e)
        {
            MessageBox.Show("BAĞLANTI NOKTASI");
            sp = new SerialPort("COM2", 2400, Parity.None, 8, StopBits.One);
            //sp.PortName = "COM2";// Kullanacağımız seri port adını seçiyoruz (String)
            //sp.BaudRate = 2400; // Seri haberleşme hızını seçiyoruz (int32)
            //sp.DataBits = 8; // göndereceğimiz bilginin kaç bitten oluşacağını bildiriyoruz (int32).
            //sp.Parity = Parity.None; // Eşlik bitidir. Gönderilen verinin doğruluğunu kontrol etmek için kullanılır. 
            //sp.StopBits = StopBits.One; //
           
            MessageBox.Show("AÇMA NOKTASI");
            sp.Open();
            MessageBox.Show("DDDDD");
            

            //byte[] mBuffer = Encoding.ASCII.GetBytes("15.00 TL");
            //sp.Write(mBuffer, 0, mBuffer.Length);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            sp.Write("        ");
            sp.Write(textBox2.Text);
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            if (aktifMasaId != "")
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
                //    MessageBox.Show("Adisyon Aktifleştirildi", "Dikkat");
                    sqlCon.Close();

                    int aktifTabId;// = tbkat.SelectedTab.Tag; ;
                    if (tabid == "1")
                    {
                        aktifTabId = 1;
                    }
                    else
                    {
                        try
                        {
                            aktifTabId = Convert.ToInt16(tbkat.SelectedTab.Tag);
                        }
                        catch
                        {
                            aktifTabId = Convert.ToInt32(lblTab.Text);
                        }

                    }

                    KatDoldur();
                    TabAc(aktifTabId);
                    MasaDoldur();

                }
            }
            else
            {
                MessageBox.Show("Aktif masa seçiniz.", "Dikkat");
            }
        }
    }
}
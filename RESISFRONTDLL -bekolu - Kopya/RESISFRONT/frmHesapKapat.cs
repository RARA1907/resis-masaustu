using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.IO;
using System.Linq;

using System.Data.SqlClient;

using System.Configuration;
using System.Windows.Forms;


//using PCPOSOKC;
//using MySql.Data.MySqlClient;
using MySql.Data.MySqlClient;
using System.Net.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;


using System.Threading.Tasks;
using System.Diagnostics.Eventing.Reader;
using System.Collections;
using System.Reflection;

namespace RESISFRONT
{
    public partial class frmHesapKapat : Form
    {
        private bool ShouldSendBekoPlu()
        {
            return chkBekoPlu != null && chkBekoPlu.Checked;
        }

        /// <summary>Tasarım anındaki istemci alanı — orantılı yerleşim referansı.</summary>
        private Size _hesapKapatRefClient;
        private readonly Dictionary<Control, Rectangle> _hesapKapatBounds = new Dictionary<Control, Rectangle>();
        private readonly Dictionary<ColumnHeader, int> _hesapKapatColW = new Dictionary<ColumnHeader, int>();
        private bool _hesapKapatIlkKayit;
        private int _hesapPastelRenkSirasi;

        public frmHesapKapat()
        {
            InitializeComponent();
            // DPI farkındalığı için AutoScaleMode'u kapat
            this.AutoScaleMode = AutoScaleMode.None;
            ResizeEnd += FrmHesapKapat_ResizeEnd;
            Shown += frmHesapKapat_Shown;
        }

        private void FrmHesapKapat_ResizeEnd(object sender, EventArgs e)
        {
            if (_hesapKapatIlkKayit)
                HesapKapatOrantiliYerles();
        }

        private void HesapKapatSinirlariKaydet(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                _hesapKapatBounds[c] = c.Bounds;
                if (c.Controls.Count > 0)
                    HesapKapatSinirlariKaydet(c);
            }
            if (parent == this && btnCihazOdemeAl != null)
                _hesapKapatBounds[btnCihazOdemeAl] = btnCihazOdemeAl.Bounds;
        }

        private void HesapKapatListeSutunGenislikleriniKaydet()
        {
            foreach (ListView lv in new[] { listOdeme, lstmasa, lstfatura })
            {
                if (lv == null)
                    continue;
                foreach (ColumnHeader col in lv.Columns)
                {
                    if (!_hesapKapatColW.ContainsKey(col))
                        _hesapKapatColW[col] = col.Width;
                }
            }
        }

        private void HesapKapatOrantiliYerles()
        {
            if (!_hesapKapatIlkKayit || _hesapKapatRefClient.Width < 1 || _hesapKapatRefClient.Height < 1)
                return;
            float sx = (float)ClientSize.Width / _hesapKapatRefClient.Width;
            float sy = (float)ClientSize.Height / _hesapKapatRefClient.Height;
            float s = Math.Min(sx, sy);
            if (s < 0.3f) s = 0.3f;
            if (s > 3f) s = 3f;

            float icGen = _hesapKapatRefClient.Width * s;
            float icYuk = _hesapKapatRefClient.Height * s;
            int offX = Math.Max(0, (int)Math.Round((ClientSize.Width - icGen) / 2d));
            int offY = Math.Max(0, (int)Math.Round((ClientSize.Height - icYuk) / 2d));

            void Uygula(Control parent)
            {
                foreach (Control c in parent.Controls)
                {
                    if (_hesapKapatBounds.TryGetValue(c, out Rectangle r))
                    {
                        int w = Math.Max(4, (int)Math.Round(r.Width * s));
                        int h = Math.Max(4, (int)Math.Round(r.Height * s));
                        int x = (int)Math.Round(r.X * s);
                        int y = (int)Math.Round(r.Y * s);
                        if (parent == this)
                        {
                            x += offX;
                            y += offY;
                        }
                        c.Bounds = new Rectangle(x, y, w, h);
                    }
                    if (c.Controls.Count > 0)
                        Uygula(c);
                }
            }
            Uygula(this);

            foreach (var kv in _hesapKapatColW)
                kv.Key.Width = Math.Max(0, (int)Math.Round(kv.Value * s));

            float fontScale = Math.Max(0.5f, Math.Min(1.65f, s));
            HesapKapatPastelUygula(fontScale);
        }

        private void HesapKapatPastelUygula(float fontScale)
        {
            BackColor = Color.FromArgb(240, 244, 250);
            float fp = Math.Max(10f, 12.75f * fontScale);

            if (groupOdemeTip != null)
            {
                groupOdemeTip.BackColor = Color.FromArgb(248, 251, 255);
                groupOdemeTip.ForeColor = Color.FromArgb(40, 45, 55);
            }

            Color[] rPal =
            {
                Color.FromArgb(200, 228, 238), Color.FromArgb(210, 224, 245), Color.FromArgb(228, 218, 240),
                Color.FromArgb(255, 228, 210), Color.FromArgb(200, 236, 215), Color.FromArgb(245, 230, 235),
            };
            _hesapPastelRenkSirasi = 0;
            HesapKapatPastelAlt(this, fp, rPal);

            if (listOdeme != null)
            {
                listOdeme.BackColor = Color.White;
                listOdeme.BorderStyle = BorderStyle.FixedSingle;
                var il = new System.Windows.Forms.ImageList();
                il.ImageSize = new System.Drawing.Size(1, 32);
                il.Images.Add(new System.Drawing.Bitmap(1, 32));
                listOdeme.SmallImageList = il;
                foreach (System.Windows.Forms.ListViewItem item in listOdeme.Items)
                    item.ImageIndex = 0;
            }
            if (lstmasa != null)
            {
                lstmasa.BackColor = Color.White;
                lstmasa.BorderStyle = BorderStyle.FixedSingle;
                var il2 = new System.Windows.Forms.ImageList();
                il2.ImageSize = new System.Drawing.Size(1, 32);
                il2.Images.Add(new System.Drawing.Bitmap(1, 32));
                lstmasa.SmallImageList = il2;
                foreach (System.Windows.Forms.ListViewItem item in lstmasa.Items)
                    item.ImageIndex = 0;
            }
            if (lstfatura != null)
            {
                lstfatura.BackColor = Color.White;
                lstfatura.BorderStyle = BorderStyle.FixedSingle;
            }
            if (pnKlavye != null)
                pnKlavye.BackColor = Color.FromArgb(248, 250, 252);
            if (label2 != null)
                label2.BackColor = Color.FromArgb(248, 250, 252);

            foreach (Label lb in new[] { label1, label2, label3, label4, label5, label7, label10, label11, labelFisNot })
            {
                if (lb != null)
                    lb.Font = new Font("Segoe UI", Math.Max(8f, 10.5f * fontScale), FontStyle.Bold, GraphicsUnit.Point);
            }
        }

        private string HesapKapatPastelButonGosterimMetni(Button b)
        {
            if (b == null)
                return "";
            bool kisa = ClientSize.Height < 700;
            if (b == btnHesapKapat)
                return kisa ? "KAPAT" : "HESAP KAPAT";
            if (b == btnFatura)
                return kisa ? "FATURA" : "FATURA KES";
            if (b == button2)
                return kisa ? "PARÇALA" : "ADİSYON PARÇALA";
            if (b == btnMasaKapat)
                return kisa ? "H.MAK." : "HESAP MAKİNESİ";
            return b.Text ?? "";
        }

        private void HesapKapatPastelAlt(Control parent, float fp, Color[] rPal)
        {
            void StilBtn(Button b, Color? zorla = null)
            {
                if (b == null)
                    return;
                b.AutoEllipsis = false;
                b.AutoSize = false;
                Color arka = zorla ?? rPal[_hesapPastelRenkSirasi++ % rPal.Length];
                string metin = HesapKapatPastelButonGosterimMetni(b);
                PastelTouchKlavye.ButonPastel(b, metin, arka, fp);
            }

            foreach (Control c in parent.Controls)
            {
                if (c is Button b)
                {
                    if (b == btnCikis)
                        StilBtn(b, PastelTouchKlavye.CikisPastel);
                    else if (b == btnHesapKapat)
                        StilBtn(b, PastelTouchKlavye.GuncellePastel);
                    else if (b == btnEkle)
                        StilBtn(b, Color.FromArgb(180, 220, 200));
                    else if (b == btnCihazOdemeAl)
                        StilBtn(btnCihazOdemeAl);
                    else if (b == btnOdemeSil)
                        StilBtn(b, Color.FromArgb(255, 200, 190));
                    else if (b == btnOdenmez)
                        StilBtn(b, Color.FromArgb(230, 210, 235));
                    else if (b == btnMasaKapat || b == btnFatura || b == button2 || b == button1)
                        StilBtn(b);
                    else if (b == button4)
                        StilBtn(b);
                    else if (b == btncikar || b == button3)
                        StilBtn(b, Color.FromArgb(240, 170, 165));
                    else if (b == btnMusteriSec)
                        StilBtn(b, Color.FromArgb(200, 215, 235));
                    else if (pnKlavye != null && pnKlavye.Controls.Contains(b))
                    {
                        b.AutoEllipsis = false;
                        b.AutoSize = false;
                        float fpK = Math.Max(10f, fp * 1.05f);
                        if (b == btnSil)
                            PastelTouchKlavye.ButonPastel(b, string.IsNullOrEmpty(b.Text) ? "SİL" : b.Text, PastelTouchKlavye.SilPastel, fpK);
                        else if (b == btnOndalık)
                            PastelTouchKlavye.ButonPastel(b, ".", PastelTouchKlavye.RakamPastelSifir(), fpK);
                        else if (b.Name == "btn0")
                            PastelTouchKlavye.ButonPastel(b, "0", PastelTouchKlavye.RakamPastelSifir(), fpK);
                        else if (b.Name != null && b.Name.Length == 4 && b.Name.StartsWith("btn", StringComparison.Ordinal))
                        {
                            int idx = "123456789".IndexOf(b.Name[3]);
                            if (idx >= 0)
                                PastelTouchKlavye.ButonPastel(b, (idx + 1).ToString(), PastelTouchKlavye.RakamPastelGridIndex(idx), fpK);
                            else
                                StilBtn(b);
                        }
                        else
                            StilBtn(b);
                    }
                    else
                        StilBtn(b);
                }
                else if (c is RadioButton rb && rb.Appearance == Appearance.Button)
                {
                    rb.FlatStyle = FlatStyle.Flat;
                    rb.UseVisualStyleBackColor = false;
                    rb.BackColor = rPal[_hesapPastelRenkSirasi++ % rPal.Length];
                    rb.FlatAppearance.BorderColor = Color.FromArgb(190, 200, 215);
                    rb.FlatAppearance.BorderSize = 1;
                    rb.ForeColor = Color.FromArgb(35, 40, 50);
                    rb.Font = new Font("Segoe UI", fp * 0.95f, FontStyle.Bold, GraphicsUnit.Point);
                }
                if (c.Controls.Count > 0)
                    HesapKapatPastelAlt(c, fp, rPal);
            }
        }

         string[] ConfigCurrencies;
        string a = "0";
        public double tutar;
        private DataTable krediTbl=new DataTable();
        private DataTable cekTbl = new DataTable();
        private DataTable musteriTbl = new DataTable();
        private string SecilenOdemeTip = "0";
        private string SecilenKaynakId = "0";
        public static string islemTip="0";
        public static bool hesapKapatildi = false;
        public static string musteriId = "0";
        public static string musteriAd = "";
        public static string acikolacak = "0";
        public static string urunadlari = "";
        public static mycoon coon = new mycoon();
        public static string ConnStr = coon.connname;
        public static MySqlConnection MySqlConn = new MySqlConnection(ConnStr);
        public static MySqlCommand MySqlCmd = new MySqlCommand("", MySqlConn);

        private static IBridge bridge = null;

        static SqlDataReader MySqlRdr;
        string[,] liste_kategori;


        //public struct TranParams
        //{
        //    public Tags ReqTag;
        //    public Members reqMem;
        //    public Members rspMem;
        //    public RichTextBox rtbTranResult;
        //};

        //TranParams TranPrms = new TranParams();



        #region yazarkasa




        //public EcrInterface EI = null;
        #region Manager Enums
        public enum TransmissionType { Text, Hex };
        public enum MessageType
        {
            Incoming = 0,
            Outgoing = 1,
            Normal = 2,
            Warning = 3,
            Error = 4,
            Blue = 0,
            Green = 1,
            Black = 2,
            Orange = 3,
            Red = 4,
        };
        #endregion

        private Color[] MessageColor = { Color.Blue, Color.Green, Color.Black, Color.Orange, Color.Red };
        private TransmissionType _transType;

        #endregion

        private void btnCikis_Click(object sender, EventArgs e)
        {
           this.Close();

           // string apiKey = "cloudpos5";
           // string apiSecret = "oqfb61xsfcow92ugmvv2u5tsbsf9xp3zvvuontppb6";
           //string token = TokenManager.GetToken($"{apiKey}:{apiSecret}");
           // var client = new RestClient("https://webservice.hotelier101.com/rest/restaurantpos/retrievecheckedinasjsonorxml/5/{mnrt32wen}/{367}");
           // var request = new RestRequest();
           // request.Method = Method.Get;
           // request.AddHeader("Accept", "application/json;charset=utf-8");
           // request.AddHeader("Authorization", "Basic" + token);
           // //request.AddHeader("UserAgent", frmana.supplierId + " - SelfIntegration");
            //request.AddHeader("x-agentname", " - SelfIntegration");
            //request.AddHeader("x-executor-user", "vccosan@gmail.com");
          //  RestResponse response = client.ExecuteAsync(request).Result as RestResponse;
            //Order.Root results = JsonConvert.DeserializeObject<Order.Root>(response.Content);
        }

        private void LoadValues()
        {

            {
               // ConfigCurrencies = ConfigurationSettings.AppSettings["Currency"].Split(';');
                //string strIsEncrypted = ConfigurationSettings.AppSettings["isEncrypted"].ToString();
               // IpTxtBox.Text = ConfigurationSettings.AppSettings["EcrIp"].ToString();

              //  EI.SetEcryptedMsgStat(Convert.ToInt16(strIsEncrypted) == 1);
            }
        }

        //private void kategori_yukle()
        //{
        //    int i = 0;
        //    cbofaturabaslik.Items.Clear();
        //    sqlCon.Close();
        //    sqlCon.Open();
        //    sqlCmd.CommandText = "select stk_krt_id from stk_krt_tbl where stk_krt_fatura='1' ";
        //    sqlCmd.Parameters.Clear();

        //    MySqlRdr = sqlCmd.ExecuteReader();
        //    while (MySqlRdr.Read()) i++;
        //    MySqlRdr.Close();

        //    liste_kategori = new string[i, 2];
        //    sqlCmd.CommandText = "select stk_krt_id,stk_krt_ad from stk_krt_tbl where stk_krt_fatura='1' ";
        //    sqlCmd.Parameters.Clear();

        //    MySqlRdr = sqlCmd.ExecuteReader();
        //    i = 0;
        //    cbofaturabaslik.Items.Add("");
        //    while (MySqlRdr.Read())
        //    {
        //        liste_kategori[i, 0] = MySqlRdr["stk_krt_id"].ToString();
        //        liste_kategori[i, 1] = MySqlRdr["stk_krt_ad"].ToString();

        //        cbofaturabaslik.Items.Add(liste_kategori[i, 1]);
        //        i++;
        //    }

        //}




        private void frmHesapKapat_Load(object sender, EventArgs e)
        {
            urunadlari = "";

            if(frmAnaForm.yazarkasaaktif=="1")
                chkfiskes.Checked = true;
            else
                chkfiskes.Checked = false;
            if (frmAnaForm.yazarkasavarmi == "1")
            {
                bridge = frmAnaForm.bridge;
            }
            if (frmAnaForm.yazarkasavarmi == "2")
            {
               // chkfiskes.Checked = false;

                bridge = frmAnaForm.bridge;
            }
            if (frmAnaForm.yazarkasavarmi == "3")
            {

               
                EnsureBekoConnectionOnLoad();
            }
            btnCihazOdemeAl.Visible = (frmAnaForm.yazarkasavarmi == "4");

            //if (frmAnaForm.yazar_kasa_varmi == "1")
            //{
            //      EI = new EcrInterface();
            //EI.SetDeviceInfo("VERIFONE", "EXTDEVICEDLL", "000201");

            //EI.SetLogStat(true);
            //    connect();

            //}

            Kutuphane.TumKontrolleriCevir(Controls);
            if (frmAnaForm.konfeksiyon == "0")
            {
                frmAnaForm.CallerIdEkranKucult();
            }

            sqlCon.ConnectionString = baglanti.adres2();
            radioNakit.BackColor = Color.White;
            radioKredi.BackColor = Color.White;
            radioCek.BackColor = Color.White;
            radioAcik.BackColor = Color.White;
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
            //DataColumn clmnMusteri1 = new DataColumn();
            //clmnMusteri1.ColumnName = "id";
            //DataColumn clmnMusteri2 = new DataColumn();
            //clmnMusteri2.ColumnName = "ad";
            //musteriTbl.Columns.Add(clmnMusteri1);
            //musteriTbl.Columns.Add(clmnMusteri2);
            //cmbMusteri.DataSource = musteriTbl;
            //cmbMusteri.DisplayMember = "ad";
            //cmbMusteri.ValueMember = "id";
            #endregion

            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            frmAnaForm.sonuc = "0";
            tutar = 0;
            OdenmisGetir();
            AdisyonVeIndirimTutarGetir();
            KalanHesapla();
            if (acikolacak == "1")
            {
                radioAcik.Checked = true;
                txtMusteriAd.Text = frmMusteriSec.musterininadi;
                lblMusteriId.Text = frmMusteriSec.musterininid;
            }
            if (frmAnaForm.konfeksiyon != "0")
            {
              //  btnMasaKapat.Visible = false;
                radioCek.Visible = false;
                radioCek.Location = new Point(0, 0);
                cmbCek.Visible = false;
                cmbCek.Location = new Point(0, 0);
                radioAcik.Location = new Point(31, 97);
                txtMusteriAd.Location = new Point(218, 97);
                btnMusteriSec.Location = new Point(442, 97);
                label1.Text = "İŞLEM TUTAR";
                if (frmAnaForm.islemAcilis == "1")
                {
                    button1.Visible = true;
                }
            }
            anadoldur();

            if (!_hesapKapatIlkKayit)
            {
                this.WindowState = FormWindowState.Maximized;
                Application.DoEvents();
                var wa = Screen.FromControl(this).WorkingArea;
                _hesapKapatRefClient = new System.Drawing.Size(964, 819);
                HesapKapatSinirlariKaydet(this);
                HesapKapatListeSutunGenislikleriniKaydet();
                _hesapKapatIlkKayit = true;
            }

            HesapKapatTamEkranUygula();
            _hesapKapatIlkKayit = true;
            HesapKapatOrantiliYerles();
           // kategori_yukle();

            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            var waEkran = Screen.FromControl(this).WorkingArea;
            this.Location = waEkran.Location;
            this.Size = waEkran.Size;
            this.BringToFront();
            this.TopMost = true;
            this.TopMost = false;

            this.BringToFront();
            this.Focus();

            this.WindowState = FormWindowState.Maximized;
            this.BringToFront();
            this.Focus();
        }

        private async void btnCihazOdemeAl_Click(object sender, EventArgs e)
        {
            try
            {
                btnCihazOdemeAl.Enabled = false;
                btnCihazOdemeAl.Text = "Kontrol ediliyor...";

                string adisyonNo = frmAnaForm.adisyonNo;

                using (var client = new HttpClient())
                {
                    System.Net.ServicePointManager.SecurityProtocol =
                        System.Net.SecurityProtocolType.Tls12;

                    var basketResp = await client.GetAsync(
                        $"https://hugin.bukkasoft.com/test/bekobasket?adisyonNo={Uri.EscapeDataString(adisyonNo ?? "")}");
                    string basketJson = await basketResp.Content.ReadAsStringAsync();
                    JObject basketObj = JObject.Parse(basketJson);

                    JToken basketSt = basketObj["status"];
                    bool basketYok = (basketSt != null && basketSt.Type != JTokenType.Null && basketSt.Value<int>() == -1)
                        || basketObj["basketId"] == null || basketObj["basketId"].Type == JTokenType.Null;
                    if (basketYok)
                    {
                        MessageBox.Show("Bu adisyon için yazarkasaya gönderim yapılmamış.",
                            "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    string basketId = basketObj["basketId"].ToString();

                    var resultResp = await client.GetAsync(
                        $"https://hugin.bukkasoft.com/test/bekowebhook?basketId={Uri.EscapeDataString(basketId)}");
                    string resultJson = await resultResp.Content.ReadAsStringAsync();
                    JObject resultObj = JObject.Parse(resultJson);

                    if (resultObj["status"] != null && resultObj["status"].Type != JTokenType.Null
                        && resultObj["status"].Value<int>() == -1)
                    {
                        MessageBox.Show("Henüz cihazdan ödeme alınmamış.\nLütfen müşteri ödedikten sonra tekrar deneyin.",
                            "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    if (resultObj["Status"] == null || resultObj["Status"].Type == JTokenType.Null)
                    {
                        MessageBox.Show("Henüz cihazdan ödeme alınmamış.\nLütfen müşteri ödedikten sonra tekrar deneyin.",
                            "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    if (resultObj["Status"].Value<int>() != 0)
                    {
                        MessageBox.Show("Ödeme başarısız veya iptal edilmiş.",
                            "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    JArray paymentItems = resultObj["PaymentItems"] as JArray;
                    if (paymentItems == null)
                    {
                        MessageBox.Show("Ödeme bilgisi alınamadı.",
                            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Mevcut ödeme toplamını hesapla
                    double mevcutOdemeToplam = 0;
                    for (int i = 0; i < listOdeme.Items.Count; i++)
                    {
                        mevcutOdemeToplam += Convert.ToDouble(listOdeme.Items[i].SubItems[3].Text);
                    }

                    // Net tutar = Adisyon - İndirim
                    double adisyonTutar = Convert.ToDouble(txtAdisyonTutar.Text);
                    double indirimTutar = 0;
                    if (!string.IsNullOrEmpty(txtIndirimTutar.Text))
                        double.TryParse(txtIndirimTutar.Text, out indirimTutar);
                    double netTutar = adisyonTutar - indirimTutar;

                    // Zaten ödenmiş mi?
                    if (mevcutOdemeToplam >= netTutar)
                    {
                        MessageBox.Show("Bu adisyon için ödeme zaten listede mevcut.", 
                            "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    int eklenenSayisi = 0;
                    foreach (JToken payItem in paymentItems)
                    {
                        int tip = 0;
                        if (payItem["type"] != null && payItem["type"].Type != JTokenType.Null)
                            tip = payItem["type"].Value<int>();

                        decimal tutar = 0m;
                        if (payItem["amount"] != null && payItem["amount"].Type != JTokenType.Null)
                            tutar = payItem["amount"].Value<decimal>() / 100m;

                        string odemeTip = "1";
                        if (tip == 3) odemeTip = "2";

                        if (tutar > 0)
                        {
                            baglanti.OdemeTblInsert(adisyonNo,
                                tutar.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture),
                                odemeTip, "0",
                                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                            eklenenSayisi++;
                        }
                    }

                    if (eklenenSayisi > 0)
                    {
                        OdenmisGetir();
                        AdisyonVeIndirimTutarGetir();
                        KalanHesapla();

                        string receiptNo = resultObj["ReceiptNo"]?.ToString() ?? "";
                        MessageBox.Show($"✅ Cihazdan {eklenenSayisi} adet ödeme aktarıldı.\nFiş No: {receiptNo}",
                            "Ödeme Aktarıldı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCihazOdemeAl.Enabled = true;
                btnCihazOdemeAl.Text = "Cihazdan Ödeme Al";
            }
        }

        /// <summary>Çerçevesiz tam ekran (görev çubuğu korunur); min/max düğmesi yok.</summary>
        private void HesapKapatTamEkranUygula()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
        }

        private void frmHesapKapat_Shown(object sender, EventArgs e)
        {
            HesapKapatTamEkranUygula();
            HesapKapatOrantiliYerles();
        }

        private static bool _bekoInitAttempted;
        private static bool _bekoInitOk;

        private bool EnsureBekoConnectionOnLoad()
        {
          
            if (_bekoInitAttempted)
            {
                return _bekoInitOk;
            }

            _bekoInitAttempted = true;
            _bekoInitOk = TryLoadBekoIntegration();
            return _bekoInitOk;
        }

        //private bool TryLoadBekoIntegration()
        //{

        //    try
        //    {
        //        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        //        string dllPath = Path.Combine(baseDir, "Bukka.PosIntegration.dll");
        //        if (!File.Exists(dllPath))
        //        {
        //            MessageBox.Show("Bukka.PosIntegration.dll bulunamadı: " + dllPath, "HATA",
        //            MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return false;
        //        }
        //        Assembly assembly = Assembly.LoadFrom(dllPath);
        //        Type integrationType = assembly.GetType("Bukka.PosIntegration.BukkaPosIntegration", throwOnError: true);
        //        assembly.GetType("Bukka.PosIntegration.Models.SaleRequest", throwOnError: true);
        //        assembly.GetType("Bukka.PosIntegration.Models.SaleItem", throwOnError: true);
        //        assembly.GetType("Bukka.PosIntegration.Models.PaymentInfo", throwOnError: true);
        //        assembly.GetType("Bukka.PosIntegration.Models.PaymentType", throwOnError: true);

        //        PropertyInfo instanceProp = integrationType.GetProperty("Instance",
        //            BindingFlags.Public | BindingFlags.Static);

        //        if (instanceProp == null)
        //        {
        //            MessageBox.Show("BukkaPosIntegration.Instance bulunamadı.", "HATA",
        //                MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return false;
        //        }

        //        // Instance çağrısını ayrı try içine al — bağlantı hatası sistemi durdurmasın
        //        try
        //        {
        //            instanceProp.GetValue(null);
        //        }
        //        catch (Exception connEx)
        //        {
        //            // Bağlantı kuramadı ama DLL yüklendi — bunu hata sayma
        //            string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "beko_hata.log");
        //            File.AppendAllText(logPath, DateTime.Now + " | Beko bağlantı hatası: "
        //                + connEx.InnerException?.Message ?? connEx.Message + Environment.NewLine);

        //            // Uyarı ver ama sistemi kapatma
        //            MessageBox.Show("Beko cihazına bağlanılamadı, sistem devam ediyor.\n" +
        //                (connEx.InnerException?.Message ?? connEx.Message),
        //                "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        }

        //        return true; // DLL yüklendiyse true dön, bağlantı olmasa bile
        //    }
        //    catch (Exception ex)
        //    {
        //        string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "beko_hata.log");
        //        File.AppendAllText(logPath, DateTime.Now + " | DLL yükleme hatası: " + ex.Message + Environment.NewLine);

        //        MessageBox.Show("Beko entegrasyon dosyaları yüklenemedi: " + ex.Message, "HATA",
        //            MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return false;
        //    }



        //    //try
        //    //{
        //    //    string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        //    //    string dllPath = Path.Combine(baseDir, "Bukka.PosIntegration.dll");
        //    //    if (!File.Exists(dllPath))
        //    //    {
        //    //        MessageBox.Show("Bukka.PosIntegration.dll bulunamadı: " + dllPath, "HATA",
        //    //        MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    //        return false;
        //    //    }

        //    //    Assembly assembly = Assembly.LoadFrom(dllPath);
        //    //    Type integrationType = assembly.GetType("Bukka.PosIntegration.BukkaPosIntegration", throwOnError: true);
        //    //    assembly.GetType("Bukka.PosIntegration.Models.SaleRequest", throwOnError: true);
        //    //    assembly.GetType("Bukka.PosIntegration.Models.SaleItem", throwOnError: true);
        //    //    assembly.GetType("Bukka.PosIntegration.Models.PaymentInfo", throwOnError: true);
        //    //    assembly.GetType("Bukka.PosIntegration.Models.PaymentType", throwOnError: true);

        //    //    PropertyInfo instanceProp = integrationType.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
        //    //    if (instanceProp == null)
        //    //    {
        //    //        MessageBox.Show("BukkaPosIntegration.Instance bulunamadı.", "HATA",
        //    //            MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    //        return false;
        //    //    }




        //    //    try
        //    //    {
        //    //        instanceProp.GetValue(null);
        //    //    }
        //    //    catch (Exception connEx)
        //    //    {
        //    //        // Bağlantı kuramadı ama DLL yüklendi — bunu hata sayma
        //    //        string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "beko_hata.log");
        //    //        File.AppendAllText(logPath, DateTime.Now + " | Beko bağlantı hatası: "
        //    //            + connEx.InnerException?.Message ?? connEx.Message + Environment.NewLine);

        //    //        // Uyarı ver ama sistemi kapatma
        //    //        MessageBox.Show("Beko cihazına bağlanılamadı, sistem devam ediyor.\n" +
        //    //            (connEx.InnerException?.Message ?? connEx.Message),
        //    //            "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //    //    }




        //    //    // Trigger auto-connection on first load
        //    //    //instanceProp.GetValue(null);

        //    //    return true;

        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    MessageBox.Show("Beko entegrasyon dosyaları yüklenemedi: " + ex.Message, "HATA",
        //    //        MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    //    return false;
        //    // }
        //}

        //ikinci çalışan kod
        //private bool TryLoadBekoIntegration()
        //{
        //    string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "beko_hata.log");

        //    void Log(string msg)
        //    {
        //        File.AppendAllText(logPath, DateTime.Now + " | " + msg + Environment.NewLine);
        //    }

        //    try
        //    {
        //        Log("=== TryLoadBekoIntegration başladı ===");

        //        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        //        string dllPath = Path.Combine(baseDir, "Bukka.PosIntegration.dll");

        //        Log("DLL aranıyor: " + dllPath);

        //        if (!File.Exists(dllPath))
        //        {
        //            Log("HATA: DLL bulunamadı!");
        //            MessageBox.Show("Bukka.PosIntegration.dll bulunamadı: " + dllPath);
        //            return false;
        //        }

        //        Log("DLL bulundu, yükleniyor...");
        //        Assembly assembly = Assembly.LoadFrom(dllPath);
        //        Log("Assembly yüklendi: " + assembly.FullName);

        //        Log("BukkaPosIntegration tipi aranıyor...");
        //        Type integrationType = assembly.GetType("Bukka.PosIntegration.BukkaPosIntegration", throwOnError: true);
        //        Log("integrationType OK");

        //        assembly.GetType("Bukka.PosIntegration.Models.SaleRequest", throwOnError: true);
        //        Log("SaleRequest OK");

        //        assembly.GetType("Bukka.PosIntegration.Models.SaleItem", throwOnError: true);
        //        Log("SaleItem OK");

        //        assembly.GetType("Bukka.PosIntegration.Models.PaymentInfo", throwOnError: true);
        //        Log("PaymentInfo OK");

        //        assembly.GetType("Bukka.PosIntegration.Models.PaymentType", throwOnError: true);
        //        Log("PaymentType OK");

        //        PropertyInfo instanceProp = integrationType.GetProperty("Instance",
        //            BindingFlags.Public | BindingFlags.Static);

        //        if (instanceProp == null)
        //        {
        //            Log("HATA: Instance property bulunamadı!");
        //            MessageBox.Show("Instance bulunamadı.");
        //            return false;
        //        }

        //        Log("Instance property bulundu, GetValue çağrılıyor...");

        //        try
        //        {
        //            instanceProp.GetValue(null);
        //            Log("GetValue başarılı");
        //        }
        //        catch (Exception connEx)
        //        {
        //            Log("GetValue HATA: " + (connEx.InnerException?.Message ?? connEx.Message));
        //        }

        //        Log("=== return true ===");
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        File.AppendAllText(logPath, DateTime.Now + " | GENEL HATA: "
        //            + ex.Message + Environment.NewLine
        //            + ex.StackTrace + Environment.NewLine);

        //        MessageBox.Show("Hata: " + ex.Message);
        //        return false;
        //    }
        //}

        private bool TryLoadBekoIntegration()
        {
            string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "beko_hata.log");
            void Log(string msg)
            {
                File.AppendAllText(logPath, DateTime.Now + " | " + msg + Environment.NewLine);
            }
            try
            {
                Log("=== TryLoadBekoIntegration başladı ===");
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string dllPath = Path.Combine(baseDir, "Bukka.PosIntegration.dll");
                Log("DLL aranıyor: " + dllPath);
                if (!File.Exists(dllPath))
                {
                    Log("HATA: DLL bulunamadı!");
                    MessageBox.Show("Bukka.PosIntegration.dll bulunamadı: " + dllPath);
                    return false;
                }
                Log("DLL bulundu, yükleniyor...");
                Assembly assembly = Assembly.LoadFrom(dllPath);
                Log("Assembly yüklendi: " + assembly.FullName);
                Log("BukkaPosIntegration tipi aranıyor...");
                Type integrationType = assembly.GetType("Bukka.PosIntegration.BukkaPosIntegration", throwOnError: true);
                Log("integrationType OK");
                assembly.GetType("Bukka.PosIntegration.Models.SaleRequest", throwOnError: true);
                Log("SaleRequest OK");
                assembly.GetType("Bukka.PosIntegration.Models.SaleItem", throwOnError: true);
                Log("SaleItem OK");
                assembly.GetType("Bukka.PosIntegration.Models.PaymentInfo", throwOnError: true);
                Log("PaymentInfo OK");
                assembly.GetType("Bukka.PosIntegration.Models.PaymentType", throwOnError: true);
                Log("PaymentType OK");
                PropertyInfo instanceProp = integrationType.GetProperty("Instance",
                    BindingFlags.Public | BindingFlags.Static);
                if (instanceProp == null)
                {
                    Log("HATA: Instance property bulunamadı!");
                    MessageBox.Show("Instance bulunamadı.");
                    return false;
                }
                Log("Instance property bulundu, GetValue çağrılıyor...");
                try
                {
                    object instance = instanceProp.GetValue(null);
                    Log("GetValue başarılı");

                    // ↓↓↓ YENİ EKLENEN KISIM ↓↓↓

                    // SaleResult içini logla
                    Log("=== SaleResult PROPERTY'LERİ ===");
                    Type saleResultType = assembly.GetType("Bukka.PosIntegration.Models.SaleResult");
                    if (saleResultType != null)
                        foreach (var prop in saleResultType.GetProperties())
                            Log("PROP: " + prop.Name + " | TIP: " + prop.PropertyType.Name);
                    else
                        Log("SaleResult tipi bulunamadı!");

                    // PaymentInfo içini logla
                    Log("=== PaymentInfo PROPERTY'LERİ ===");
                    Type paymentInfoType = assembly.GetType("Bukka.PosIntegration.Models.PaymentInfo");
                    if (paymentInfoType != null)
                        foreach (var prop in paymentInfoType.GetProperties())
                            Log("PROP: " + prop.Name + " | TIP: " + prop.PropertyType.Name);
                    else
                        Log("PaymentInfo tipi bulunamadı!");

                    // PaymentType enum değerlerini logla
                    Log("=== PaymentType DEĞERLERİ ===");
                    Type paymentTypeType = assembly.GetType("Bukka.PosIntegration.Models.PaymentType");
                    if (paymentTypeType != null && paymentTypeType.IsEnum)
                        foreach (var val in Enum.GetNames(paymentTypeType))
                            Log("ENUM: " + val);
                    else
                        Log("PaymentType tipi bulunamadı veya enum değil!");

                    // SaleItem içini logla
                    Log("=== SaleItem PROPERTY'LERİ ===");
                    Type saleItemType = assembly.GetType("Bukka.PosIntegration.Models.SaleItem");
                    if (saleItemType != null)
                        foreach (var prop in saleItemType.GetProperties())
                            Log("PROP: " + prop.Name + " | TIP: " + prop.PropertyType.Name);
                    else
                        Log("SaleItem tipi bulunamadı!");

                    // ↑↑↑ YENİ EKLENEN KISIM ↑↑↑
                }
                catch (Exception connEx)
                {
                    Log("GetValue HATA: " + (connEx.InnerException?.Message ?? connEx.Message));
                }
                Log("=== return true ===");
                return true;
            }
            catch (Exception ex)
            {
                File.AppendAllText(logPath, DateTime.Now + " | GENEL HATA: "
                    + ex.Message + Environment.NewLine
                    + ex.StackTrace + Environment.NewLine);
                MessageBox.Show("Hata: " + ex.Message);
                return false;
            }
        }


        private void anadoldur()
        {
            if (sqlCon.ConnectionString == "")
            {
                sqlCon.ConnectionString = baglanti.adres2();
            }
            lstmasa.Items.Clear();
          
            sqlCon.Close();
            sqlCon.Open();
            SqlCommand mycmd = new SqlCommand("select sip_temp_id,stk_krt_ad,sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_durum,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon,sip_temp_bolunen,stk_krt_satis_tur  from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_alt_tip='0' and sip_temp_alt_adisyon='0' and sip_temp_bolunen_adisyon='0' order by sip_temp_id desc", sqlCon);
            mycmd.Parameters.Clear();
            mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
            DataSet ds = new DataSet();
            myadpt.Fill(ds);
            DataRowCollection drc = ds.Tables[0].Rows;
            int sayi = drc.Count;

            if (sayi > 0)
            {
                foreach (DataRow dr in drc)
                {
                    urunadlari = urunadlari +" "+ dr["stk_krt_ad"].ToString() + "-" + dr["sip_temp_miktar"].ToString();
                    if ((Convert.ToDouble(dr["sip_temp_miktar"].ToString()) - Convert.ToDouble(dr["sip_temp_bolunen"].ToString())) > 0)
                    {
                        double kalan = (Convert.ToDouble(dr["sip_temp_miktar"].ToString()) - Convert.ToDouble(dr["sip_temp_bolunen"].ToString()));

                        double tutargoster = (Convert.ToDouble(dr["sip_temp_tutar"].ToString()) / Convert.ToDouble(dr["sip_temp_miktar"].ToString())) * kalan;






                        ListViewItem lvi = new ListViewItem(new string[]{

																		dr["sip_temp_id"].ToString(),
																		dr["stk_krt_ad"].ToString(),
                                                                        kalan.ToString(),
																		//Convert.ToDouble(dr["sip_temp_miktar"]).ToString("#,##0.##"),
																		//Convert.ToString(Convert.ToDecimal(dr["sip_temp_tutar"].ToString()).ToString("#,##0.00")),
                                                                        Convert.ToString(tutargoster.ToString("#,##0.00")),
																		dr["sip_temp_tip"].ToString(),
																		dr["sip_temp_durum"].ToString(),
																		dr["sip_temp_stk_krt_id"].ToString(),
                                                                        dr["sip_temp_bolunen_adisyon"].ToString(),
                                                                         dr["stk_krt_satis_tur"].ToString(),
						
					}, -1);
                        lstmasa.Items.Add(lvi);



                 
                    }

                    else
                    {
                        
                    }

                }


            }
            sqlCon.Close();
        }
        
        private void AdisyonVeIndirimTutarGetir()
        {
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select sip_detay_tutar,sip_detay_indirim_tutar "+
                "from sip_detay_tbl where sip_detay_adisyon_no='"+frmAnaForm.adisyonNo+"'";           
            SqlDataReader myDr = sqlCmd.ExecuteReader();
            if (myDr.Read())
            {
                txtAdisyonTutar.Text = Convert.ToDouble(myDr["sip_detay_tutar"]).ToString("#,##0.##");
                txtIndirimTutar.Text = Convert.ToDouble(myDr["sip_detay_indirim_tutar"]).ToString("#,##0.##");
            }
            sqlCon.Close();
        }

        private void OdenmisGetir()
        {           
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            tutar = 0;
            #region İLGİLİ ADİSYONA AİT ÖDEME KAYITLARINI BUL(ODEME_TBL)
            listOdeme.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select odeme_id,odeme_tutar,odeme_tip from odeme_tbl " +
                "where odeme_adisyon_no='" + frmAnaForm.adisyonNo + "'";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                string satirTutar = Convert.ToDouble(dr["odeme_tutar"]).ToString("#,##0.00");
                string satirOdemeTipId = dr["odeme_tip"].ToString();
                string satirOdemeTipAd = "";
                if (satirOdemeTipId == "0")
                {
                    satirOdemeTipAd = "ÖDENMEZ";
                }
                else if (satirOdemeTipId == "1")
                {
                    satirOdemeTipAd = "NAKİT";
                }
                else if (satirOdemeTipId == "2")
                {
                    satirOdemeTipAd = "KREDİ KARTI";
                }
                else if (satirOdemeTipId == "3")
                {
                    satirOdemeTipAd = "YEMEK ÇEKİ";
                }
                else if (satirOdemeTipId == "4")
                {
                    satirOdemeTipAd = "AÇIK HESAP";
                }
                else if (satirOdemeTipId == "5")
                {
                    satirOdemeTipAd = "ONLİNE TAHSİLAT";
                }
                ListViewItem lvi = new ListViewItem(new string[]{

																		dr["odeme_id"].ToString(),
                                                                        satirOdemeTipId,
                                                                        satirOdemeTipAd,
																		satirTutar,
																	}, -1);
                listOdeme.Items.Add(lvi);
                tutar = tutar + Convert.ToDouble(satirTutar);
                int renk = listOdeme.Items.Count - 1;

                if (renk % 2 == 0)
                {
                    listOdeme.Items[renk].BackColor = System.Drawing.Color.LightGray;
                }
                else
                {
                    listOdeme.Items[renk].BackColor = System.Drawing.Color.White;
                }
            }
            txtOdenmisTutar.Text = tutar.ToString("#,##0.##");
            sqlCon.Close();

            #endregion
        }

        private void KalanHesapla()
        {
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            double hesaplanan = Convert.ToDouble(txtAdisyonTutar.Text) - (Convert.ToDouble(txtOdenmisTutar.Text) + Convert.ToDouble(txtIndirimTutar.Text));
            txtKalanTutar.Text = hesaplanan.ToString("#,##0.##");
        }


        private void BankaDoldur()
        {
            krediTbl.Clear();
            sqlCmd.CommandText = "select tnm_alt_id as id,arg1 as ad from tbl_tanim_alt "+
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
                "where (cr_krt_tur='0' or cr_krt_tur='2' or cr_krt_tur='3') and cr_krt_durum='1' order by cr_krt_unvan asc";
            sqlAdp.Fill(musteriTbl);
        }
        private void radioKredi_CheckedChanged(object sender, EventArgs e)
        {
            radioNakit.BackColor = Color.White;
            radioKredi.BackColor = Color.White;
            radioCek.BackColor = Color.White;
            radioAcik.BackColor = Color.White;

            if (radioKredi.Checked == true)
            {
                radioKredi.BackColor = Color.Blue;
                if (frmAnaForm.krediAyrintili == true)
                {
                    BankaDoldur();
                    try
                    {
                        cmbBanka.SelectedIndex = 0;
                        SecilenKaynakId = krediTbl.Rows[0][0].ToString();
                    }
                    catch { }
                    cmbBanka.Visible = true;
                }
                else
                {
                    SecilenKaynakId = "0";
                }
                SecilenOdemeTip = "2";
            }
            else
            {
                cmbBanka.Visible = false;
            }
        }

        private void radioCek_CheckedChanged(object sender, EventArgs e)
        {
            radioNakit.BackColor = Color.White;
            radioKredi.BackColor = Color.White;
            radioCek.BackColor = Color.White;
            radioAcik.BackColor = Color.White;
            if (radioCek.Checked == true)
            {
                radioCek.BackColor = Color.Blue;
                if (frmAnaForm.cekAyrintili == true)
                {
                    CekDoldur();
                    try
                    {
                        cmbCek.SelectedIndex = 0;
                        SecilenKaynakId = cekTbl.Rows[0][0].ToString();
                    }
                    catch { }
                    cmbCek.Visible = true;
                }
                else
                {
                    SecilenKaynakId = "0";
                }
                SecilenOdemeTip = "3";
            }
            else
            {
                cmbCek.Visible = false;
            }
        }

        private void radioAcik_CheckedChanged(object sender, EventArgs e)
        {
            radioNakit.BackColor = Color.White;
            radioKredi.BackColor = Color.White;
            radioCek.BackColor = Color.White;
            radioAcik.BackColor = Color.White;
            if (radioAcik.Checked == true)
            {
                radioAcik.BackColor = Color.Blue;
                //MusteriDoldur();
                try
                {
                    //cmbMusteri.SelectedIndex = 0;
                    //SecilenKaynakId = musteriTbl.Rows[0][0].ToString();
                    lblMusteriId.Text = "";
                    txtMusteriAd.Text = "";
                    SecilenKaynakId = "0";
                }
                catch { }
                if (islemTip == "2")
                {
                    //cmbMusteri.Enabled = false;
                    //cmbMusteri.SelectedValue =musteriId;
                    btnMusteriSec.Enabled = false;                    
                    lblMusteriId.Text = musteriId;
                    txtMusteriAd.Text = musteriAd;
                    SecilenKaynakId = musteriId;
                }
                //cmbMusteri.Visible = true;
                txtMusteriAd.Visible = true;
                btnMusteriSec.Visible = true;
                SecilenOdemeTip = "4";
            }
            else
            {
                //cmbMusteri.Visible = false;
                txtMusteriAd.Visible = false;
                btnMusteriSec.Visible = false;
            }
        }

        private void radioNakit_CheckedChanged(object sender, EventArgs e)
        {
            radioNakit.BackColor = Color.White;
            radioKredi.BackColor = Color.White;
            radioCek.BackColor = Color.White;
            radioAcik.BackColor = Color.White;
            if (radioNakit.Checked == true)
            {
                radioNakit.BackColor = Color.Blue;
                SecilenOdemeTip = "1";
                SecilenKaynakId = "0";
            }
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }


        private void sayiButonBas(object sender, EventArgs e)
        {
            txtTutar.Text = txtTutar.Text + ((Button)sender).Name.Substring(3, 1);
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

        private void btnOndalık_Click(object sender, EventArgs e)
        {
            if (txtTutar.Text.IndexOf(".") == -1)
            {
                if (txtTutar.Text.Length > 0)
                {
                    txtTutar.Text = txtTutar.Text + ".";
                }
                else
                {
                    txtTutar.Text = "0.";
                }
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            txtTutar.Text = "";
        }

        private void btnOdemeSil_Click(object sender, EventArgs e)
        {
            if (listOdeme.SelectedItems.Count > 0)
            {
                try
                {
                    string secilen_id = listOdeme.Items[listOdeme.SelectedItems[0].Index].SubItems[0].Text;
                    string secilen_odeme_tip = listOdeme.Items[listOdeme.SelectedItems[0].Index].SubItems[1].Text;

                    //ODEME_TBL TABLOSUNDAN İLGİLİ ODEME_ID YE SAHİP OLAN KAYDI SİL
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCmd.CommandText = "delete from odeme_tbl where odeme_id='" + secilen_id + "'";
                    if (sqlCmd.ExecuteNonQuery() < 1)
                    {
                        MessageBox.Show(Dil.MetinCevir("KAYIT_SILINEMEDI"), "HATA : delete odeme_tbl", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        sqlCon.Close();
                    }
                    else
                    {
                        sqlCon.Close();
                        if (secilen_odeme_tip == "4")//AÇIK HESAP İSE; CR_BKY_TBL TABLOSUNDAN İLGİLİ ODEME_ID İLE BAĞLI OLAN KAYDI SİL
                        {
                            baglanti.sqlCumlesiYolla("delete from cr_bky_tbl where cr_bky_islem_turu='ADİSYON' " +
                                "and cr_bky_islem_turu_id='" + secilen_id + "'");
                        }
                        if (secilen_odeme_tip == "2")//KREDİ KARTI İSE; HSP_HRKT_TBL TABLOSUNDAN İLGİLİ ODEME_ID İLE BAĞLI OLAN KAYDI SİL
                        {
                            baglanti.sqlCumlesiYolla("delete from hsp_hrkt_tbl where hsp_hrkt_islem_turu='ÖNYÜZ KREDİ KARTI TAHSİLATI' " +
                                "and hsp_hrkt_islem_turu_id='" + secilen_id + "'");
                        }
                        if (secilen_odeme_tip == "1")//NAKİT İSE; KASA_HRKT_TBL TABLOSUNDAN İLGİLİ ODEME_ID İLE BAĞLI OLAN KAYDI SİL
                        {
                            baglanti.sqlCumlesiYolla("delete from kasa_hrkt_tbl where kasa_hrkt_islem_turu='ÖNYÜZ NAKİT TAHSİLAT' " +
                                "and kasa_hrkt_islem_turu_id='" + secilen_id + "'");
                        }
                        OdenmisGetir();
                        AdisyonVeIndirimTutarGetir();
                        KalanHesapla();
                    }
                }
                catch
                {
                    sqlCon.Close();
                }
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("ODEME_LISTESINDEN_ODENECEK_KAYIT_SECIN"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnEkle_Click2(object sender, EventArgs e)
        {
            if (txtTutar.Text.Length > 0)
            {
                if (SecilenOdemeTip == "2" && SecilenKaynakId == "0" && frmAnaForm.krediAyrintili==true)
                {
                    MessageBox.Show(Dil.MetinCevir("KREDI_KARTI_ICIN_KAYNAK_SECIN"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    cmbBanka.Focus();
                    return;
                }
                if (SecilenOdemeTip == "3" && SecilenKaynakId == "0" && frmAnaForm.cekAyrintili==true)
                {
                    MessageBox.Show(Dil.MetinCevir("YEMEK_CEKI_ICIN_KAYNAK_SECIN"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    cmbCek.Focus();
                    return;
                }
                if (SecilenOdemeTip == "4" && SecilenKaynakId == "0")
                {
                    MessageBox.Show(Dil.MetinCevir("ACIK_HESAP_ICIN_MUSTERI_SECIN"),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                    //cmbMusteri.Focus();
                    btnMusteriSec.Focus();
                    return;
                }

                Double islemTutar;
                Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
                #region SEÇİLEN ÖDEME TİPİ İÇİN BELİRTİLEN TUTARDA ODEME_TBL TABLOSUNA KAYIT YAP (AÇIK HESAP İSE CR_BKY_TBL TABLOSUNA DA KAYIT YAP)
                try
                {
                    islemTutar = Convert.ToDouble(txtTutar.Text) - Convert.ToDouble(txtKalanTutar.Text);

                    if (islemTutar > 0)
                    {
                        MessageBox.Show(Dil.MetinCevir("KALAN_TUTARDAN_BUYUK_DEGER_GIREMEZSINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    else
                    {
                        if (Convert.ToDouble(txtKalanTutar.Text) > 0)
                        {
                            baglanti.OdemeTblInsert(frmAnaForm.adisyonNo, txtTutar.Text, SecilenOdemeTip, SecilenKaynakId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                            OdenmisGetir();
                            AdisyonVeIndirimTutarGetir();
                            KalanHesapla();
                        }
                        else
                        {
                            MessageBox.Show(Dil.MetinCevir("HESAP_KAPATILDI_EKLEME_YAPILAMAZ"), Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                        }
                    }
                }
                catch
                {
                    sqlCon.Close();
                }
                txtTutar.Text = "";
                #endregion
                    
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("TUTAR_GIRMELISINIZ"), Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
            }
            //////kapat();
        }

        private void Ekle(string eklenecekTutar)
        {
            if (SecilenOdemeTip == "2" && SecilenKaynakId == "0" && frmAnaForm.krediAyrintili==true)
            {
                MessageBox.Show(Dil.MetinCevir("KREDI_KARTI_ICIN_KAYNAK_SECIN"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                cmbBanka.Focus();
                return;
            }
            if (SecilenOdemeTip == "3" && SecilenKaynakId == "0" && frmAnaForm.cekAyrintili==true)
            {
                MessageBox.Show(Dil.MetinCevir("YEMEK_CEKI_ICIN_KAYNAK_SECIN"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                cmbCek.Focus();
                return;
            }
            if (SecilenOdemeTip == "4" && SecilenKaynakId == "0")
            {
                MessageBox.Show(Dil.MetinCevir("ACIK_HESAP_ICIN_MUSTERI_SECIN"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
           
                btnMusteriSec.Focus();
                return;
            }
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            #region SEÇİLEN ÖDEME TİPİ İÇİN BELİRTİLEN TUTARDA ODEME_TBL TABLOSUNA KAYIT YAP (AÇIK HESAP İSE CR_BKY_TBL TABLOSUNA DA KAYIT YAP)
        
                if (Convert.ToDouble(txtKalanTutar.Text) >= 0)
                {
                    eklenecekTutar = eklenecekTutar.Replace(",", "");
                    baglanti.OdemeTblInsert(frmAnaForm.adisyonNo, eklenecekTutar, SecilenOdemeTip, SecilenKaynakId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    OdenmisGetir();
                    AdisyonVeIndirimTutarGetir();
                    KalanHesapla();
                }
                else
                {
                    MessageBox.Show(Dil.MetinCevir("HESAP_KAPATILDI_EKLEME_YAPILAMAZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }

      
            txtTutar.Text = "";
            #endregion
        }

        private void cmbBanka_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void cmbCek_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void cmbMusteri_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }


        public void yazdiryazarkasa2()
        {
            try
            {
                int pluNo = 1;
            Decimal quantity = 1;
            Decimal price = Convert.ToDecimal("100");
            int weighable = 1;


             sqlCon.Close();
             sqlCon.Open();
                // Parçalı ödeme yapılmışsa, sadece kalan tutarın departmanlarını gönder
                // Parçalı ödeme yapılmış ürünlerin sip_temp_bolunen değeri güncellenmiş
                // Sadece sip_temp_bolunen < sip_temp_miktar olan ürünlerin departmanlarını gönder
                sqlcmd2.CommandText = "select sum((sip_temp_tutar / NULLIF(sip_temp_miktar, 0)) * (sip_temp_miktar - sip_temp_bolunen)) as kalan_tutar, " +
                         "stk_krt_fatura_tip, ISNULL(y.YazarkasaTipDepId, 1) as DepartmanId " +
                         "from sip_detay_tbl " +
                         "inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no " +
                         "inner join stk_krt_tbl on sip_temp_stk_krt_id = stk_krt_id " +
                         "left join YazarkasaTip y on stk_krt_fatura_tip = y.YazarkasaTipAciklama " +
                         "where sip_detay_adisyon_no = @1 " +
                         "and sip_temp_bolunen < sip_temp_miktar " +
                         "group by stk_krt_fatura_tip, y.YazarkasaTipDepId " +
                         "order by stk_krt_fatura_tip desc";

                sqlcmd2.Parameters.Clear();
                sqlcmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                
                MySqlRdr = sqlcmd2.ExecuteReader();
                int deptid = 0;

                decimal indirim = Convert.ToDecimal(txtIndirimTutar.Text);


                int paytipi = 0;
                decimal kusuru = 0;
                decimal kusurtutar = 0;
                int tipp = 0;
                for (int i = 0; i < listOdeme.Items.Count; i++)
                {
                                      

                    paytipi = Convert.ToInt32(listOdeme.Items[i].SubItems[1].Text);

                    if (paytipi == 0 )//ödenmez
                    {
                        tipp = 1;
                        kusuru=kusuru+ Convert.ToDecimal(listOdeme.Items[i].SubItems[3].Text);
                    }
                    if (paytipi == 3)//yemekçeki
                    {
                        tipp = 1;
                        kusuru = kusuru + Convert.ToDecimal(listOdeme.Items[i].SubItems[3].Text);
                    }
                    if (paytipi == 4)//açık hesap
                    {
                        tipp = 1;
                        kusuru = kusuru + Convert.ToDecimal(listOdeme.Items[i].SubItems[3].Text);
                    }
                    if (paytipi == 5)//online
                    {
                        tipp = 1;
                        kusuru = kusuru + Convert.ToDecimal(listOdeme.Items[i].SubItems[3].Text);
                    }

                    if (paytipi == 1)// nakit
                    {

                        kusurtutar = kusurtutar + Convert.ToDecimal(listOdeme.Items[i].SubItems[3].Text);
                    }
                    if (paytipi == 2)//kredi kartı ise
                    {

                        kusurtutar = kusurtutar + Convert.ToDecimal(listOdeme.Items[i].SubItems[3].Text);
                    }
                }

             //  kusurtutar = kusurtutar - kusuru;

                bool hasPosOdeme = kusurtutar > 0.01m;
                bool hasNonPosOdeme = kusuru > 0.01m;
                decimal toplamListeOdeme = kusuru + kusurtutar;
                decimal posFisOran = 1m;
                if (toplamListeOdeme > 0.01m && hasPosOdeme && hasNonPosOdeme)
                    posFisOran = kusurtutar / toplamListeOdeme;

                // Sadece yemek çeki / açık / ödenmez / online (nakit+kredi yok): tek satır
                if (!hasPosOdeme && hasNonPosOdeme)
                {
                   decimal yemekBedeliSatir = kusuru;
                   CPResponse response = new CPResponse(bridge.Printer.PrintDepartment(1,
                                                                                        1,
                                                                                      yemekBedeliSatir,
                                                                                        "YEMEK BEDELİ",
                                                                                        weighable));

                    if (response.ErrorCode == 0)
                    {
                        bridge.Log(String.Format(FormMessage.SUBTOTAL.PadRight(12, ' ') + ":{0}", response.GetNextParam()));
                    }
                }
                else if (hasPosOdeme)

                {
                    while (MySqlRdr.Read())
                    {
                        object kalanTutarObj = MySqlRdr[0];
                        if (kalanTutarObj == null || kalanTutarObj == DBNull.Value)
                            continue;
                            
                        decimal subtutar = Convert.ToDecimal(kalanTutarObj);
                        if (subtutar <= 0)
                            continue;
                            
                        if (indirim > 0)
                        {
                            if (subtutar > indirim)
                            {
                                subtutar = subtutar - indirim;
                                indirim = 0;
                            }

                            else
                            {

                                subtutar = 0;
                                indirim = indirim - subtutar;
                            }

                        }

                        // Karma ödeme: fiş yalnız nakit+kredi payı (Beko ile aynı oran)
                        subtutar = Math.Round(subtutar * posFisOran, 2, MidpointRounding.AwayFromZero);
                        if (subtutar <= 0)
                            continue;

                        deptid = Convert.ToInt32(MySqlRdr[2].ToString()); // DepartmanId kolonu

                        CPResponse response = new CPResponse(bridge.Printer.PrintDepartment(deptid,
                                                                                            1,
                                                                                          subtutar,
                                                                                            MySqlRdr[1].ToString(),
                                                                                            weighable));

                        if (response.ErrorCode == 0)
                        {
                            bridge.Log(String.Format(FormMessage.SUBTOTAL.PadRight(12, ' ') + ":{0}", response.GetNextParam()));
                        }


                    }
                }
            }
            catch
            {
                bridge.Log(FormMessage.OPERATION_FAILS);
            }
            

        }

        public void yazdiryazarkasa()
        {
            int pluNo = 1;
            Decimal quantity = 1;
            Decimal price = Convert.ToDecimal("100");
            int weighable = 1;



           


            try
            {
                if (lstfatura.Items.Count > 0)
                {

                    for (int i = 0; i < lstfatura.Items.Count; i++)
                    {


                        double BirimFiyat = 0;
                        BirimFiyat = Convert.ToDouble(lstfatura.Items[i].SubItems[2].Text);

                        CPResponse response = new CPResponse(bridge.Printer.PrintDepartment(Convert.ToInt32(lstfatura.Items[i].SubItems[0].Text),
                                                                                            1,
                                                                                           Convert.ToDecimal(BirimFiyat),
                                                                                             lstfatura.Items[i].SubItems[1].Text,
                                                                                            weighable));

                        if (response.ErrorCode == 0)
                        {
                            bridge.Log(String.Format(FormMessage.SUBTOTAL.PadRight(12, ' ') + ":{0}", response.GetNextParam()));
                        }

                    }


                }
            }
            catch
            {
                bridge.Log(FormMessage.OPERATION_FAILS);
            }


        }

        private bool TryProcessBekoSale(bool useManualItems)
        {
            try
            {
                var payments = BuildBekoPayments();
                if (payments.Count == 0)
                {
                    // Eğer seçilen ödeme tipi varsa ama kalan tutar 0 ise, fallback'i dene
                    if (!string.IsNullOrEmpty(SecilenOdemeTip) && SecilenOdemeTip != "0")
                    {
                        if (TryBuildFallbackBekoPayment(out BekoPaymentData fallbackPayment))
                        {
                            payments.Add(fallbackPayment);
                        }
                        else
                        {
                            // Kalan tutar kontrol edildi, eğer 0 veya negatif ise başarılı dön
                            decimal remainingAmount = GetBekoRemainingAmount();
                            if (remainingAmount <= 0)
                            {
                                return true; // Kalan tutar 0, ödeme yapılmış, Beko POS'a gönderilmesine gerek yok
                            }
                            
                            MessageBox.Show($"Beko POS için ödeme bulunamadı.\n\nSeçilen Ödeme Tipi: {SecilenOdemeTip}\nKalan Tutar: {remainingAmount:N2} TL\n\nLütfen kalan tutarı kontrol edin.", "UYARI",
                                MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            return false;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Beko POS için uygun ödeme bulunamadı (nakit veya kredi kartı).\n\nLütfen ödeme tipi seçiniz.", "UYARI",
                            MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return false;
                    }
                }

                var baseItems = BuildBekoSaleItems(useManualItems);
                if (baseItems.Count == 0)
                {
                    MessageBox.Show("POS'a gönderilecek ürün bulunamadı.", "UYARI",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return false;
                }

                // SQL sorgusu zaten kalan tutarı hesaplıyor (Hugin mantığı)
                // sip_temp_bolunen < sip_temp_miktar koşulu ile sadece kalan ürünler alınıyor
                decimal totalAmount = GetBekoItemsTotal(baseItems);

                // İndirim tutarını al ve parse et (Türkçe format desteği ile)
                decimal discountAmount = 0m;
                if (txtIndirimTutar != null && !string.IsNullOrEmpty(txtIndirimTutar.Text))
                {
                    string indirimStr = txtIndirimTutar.Text.Trim();
                    if (indirimStr.Length > 0)
                    {
                        // Türkçe formatından (1.234,56) İngilizce formatına (1234.56) çevir
                        indirimStr = indirimStr.Replace(".", ""); // Binlik ayracı kaldır
                        indirimStr = indirimStr.Replace(",", "."); // Ondalık ayracını noktaya çevir
                        
                        decimal.TryParse(indirimStr, System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, out discountAmount);
                    }
                }

                // Net tutar = ürün tutarları - indirim (örnek: 145 TL - 15 TL = 130 TL)
                // Hugin mantığı: SalesTotal = netToplam, PayItems.Amount = netToplam, DiscountInfo.DiscountTotal = indirimTutar
                decimal netAmount = totalAmount - discountAmount;

                // Ödeme tutarlarının toplamını hesapla (yalnız nakit + kredi)
                decimal paymentTotal = 0m;
                foreach (var payment in payments)
                {
                    paymentTotal += payment.Amount;
                }

                // Karma ödeme: adisyon 500, nakit+kredi 300 ise fiş 300 olmalı — sepeti küçült, ödemeyi şişirme
                ApplyBekoFiscalScaleToMatchPosPayments(baseItems, ref discountAmount, paymentTotal);

                totalAmount = GetBekoItemsTotal(baseItems);
                netAmount = totalAmount - discountAmount;

                // Ödeme toplamı ile net tutarı hizala (kuruş farkı)
                decimal paySum = 0m;
                foreach (var p in payments)
                    paySum += p.Amount;
                if (payments.Count > 0 && netAmount > 0 && Math.Abs(paySum - netAmount) >= 0.02m)
                {
                    decimal fix = netAmount - paySum;
                    payments[payments.Count - 1].Amount = Math.Round(payments[payments.Count - 1].Amount + fix, 2, MidpointRounding.AwayFromZero);
                }

                paySum = 0m;
                foreach (var p in payments)
                    paySum += p.Amount;
                NormalizeBekoNetToExactPaymentSum(baseItems, ref discountAmount, paySum);
                totalAmount = GetBekoItemsTotal(baseItems);
                netAmount = totalAmount - discountAmount;

                decimal yazarkasaLimit = frmAnaForm.GetSirketYazarkasaLimitAsDecimal();
                if (netAmount >= yazarkasaLimit)
                {
                    MessageBox.Show(
                        $"Yazarkasa fiş limiti ({yazarkasaLimit:N2} TL) aşıldı veya eşikte. Lütfen E-Fatura / E-Arşiv veya bilgi fişi ile işlem yapınız.",
                        "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return false;
                }

                if (baseItems.Count > 60)
                {
                    MessageBox.Show("Beko POS için en fazla 60 kalem gönderilebilir. " +
                        "Lütfen sepeti bölerek tekrar deneyin.", "UYARI",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return false;
                }

                // Token X / Beko POS mantığı: TotalAmount = sepet tutarı (indirim düşülmeden)
                // DiscountAmount ayrı gönderilir, POS cihazı otomatik olarak TotalAmount - DiscountAmount hesaplar
                // Ödeme tutarları netAmount'a (totalAmount - discountAmount) göre ayarlanmalı
                if (!SendBekoSale(baseItems, payments, totalAmount, discountAmount))
                {
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Beko POS işleminde hata oluştu: " + ex.Message, "HATA",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }


        private decimal GetBekoItemsTotal(List<BekoSaleItemData> items)
        {
            decimal total = 0m;
            if (items == null)
            {
                return total;
            }

            foreach (var item in items)
            {
                if (item == null)
                {
                    continue;
                }

                decimal quantity = item.Quantity <= 0 ? 1 : item.Quantity;
                total += item.Price * quantity;
            }

            return total;
        }

        /// <summary>
        /// Karma ödemede (nakit/kredi + yemek çeki / açık hesap vb.) fiş tutarı yalnız nakit+kredi toplamı olmalı.
        /// Sepet kalemleri ve indirim bu orana indirgenir; ödeme satırları şişirilmez.
        /// </summary>
        private void ApplyBekoFiscalScaleToMatchPosPayments(List<BekoSaleItemData> items, ref decimal discountAmount, decimal paymentTotal)
        {
            if (items == null || items.Count == 0 || paymentTotal <= 0)
                return;

            decimal gross = GetBekoItemsTotal(items);
            decimal netBefore = gross - discountAmount;
            if (netBefore <= 0.02m)
                return;

            // Tamamı nakit/kredi ile kapanıyorsa ölçek yok
            if (paymentTotal >= netBefore - 0.02m)
                return;

            decimal ratio = paymentTotal / netBefore;
            if (ratio <= 0 || ratio > 1.02m)
                return;

            foreach (var item in items)
            {
                if (item == null)
                    continue;
                decimal qty = item.Quantity <= 0 ? 1 : item.Quantity;
                decimal lineTotal = item.Price * qty;
                decimal newLineTotal = Math.Round(lineTotal * ratio, 2, MidpointRounding.AwayFromZero);
                item.Price = Math.Round(newLineTotal / qty, 4, MidpointRounding.AwayFromZero);
            }

            discountAmount = Math.Round(discountAmount * ratio, 2, MidpointRounding.AwayFromZero);

            decimal netAfter = GetBekoItemsTotal(items) - discountAmount;
            decimal drift = paymentTotal - netAfter;
            if (Math.Abs(drift) >= 0.02m && items.Count > 0)
            {
                var last = items[items.Count - 1];
                if (last != null)
                {
                    decimal q = last.Quantity <= 0 ? 1 : last.Quantity;
                    last.Price = Math.Round(last.Price + drift / q, 4, MidpointRounding.AwayFromZero);
                }
            }
        }

        /// <summary>
        /// POS cihazı sepet neti ile ödeme toplamının birebir eşit olmasını ister (kuruş sapması hata verir).
        /// </summary>
        private void NormalizeBekoNetToExactPaymentSum(List<BekoSaleItemData> items, ref decimal discountAmount, decimal paymentSum)
        {
            if (items == null || items.Count == 0 || paymentSum <= 0)
                return;

            decimal net = GetBekoItemsTotal(items) - discountAmount;
            decimal diff = paymentSum - net;
            if (Math.Abs(diff) < 0.005m)
                return;

            var last = items[items.Count - 1];
            if (last == null)
                return;
            decimal q = last.Quantity <= 0 ? 1m : last.Quantity;
            last.Price = Math.Round(last.Price + diff / q, 4, MidpointRounding.AwayFromZero);
        }

        private bool TryBuildFallbackBekoPayment(out BekoPaymentData payment)
        {
            payment = null;

            decimal remainingAmount = GetBekoRemainingAmount();
            if (remainingAmount <= 0)
            {
                return false;
            }

            if (SecilenOdemeTip == "1")
            {
                payment = new BekoPaymentData { PaymentType = "Cash", Amount = remainingAmount };
                return true;
            }

            if (SecilenOdemeTip == "2")
            {
                payment = new BekoPaymentData { PaymentType = "CreditCard", Amount = remainingAmount };
                return true;
            }

            return false;
        }

        private decimal GetBekoRemainingAmount()
        {
            if (txtKalanTutar == null)
            {
                return 0m;
            }

            string raw = (txtKalanTutar.Text ?? string.Empty).Trim();
            if (raw.Length == 0)
            {
                return 0m;
            }

            // Türkçe formatından (1.234,56) İngilizce formatına (1234.56) çevir
            // Önce binlik ayracı kaldır, sonra ondalık ayracını noktaya çevir
            raw = raw.Replace(".", ""); // Binlik ayracı kaldır
            raw = raw.Replace(",", "."); // Ondalık ayracını noktaya çevir
            
            if (decimal.TryParse(raw, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out decimal amount))
            {
                return amount;
            }

            return 0m;
        }

        private void SilSonEklenenOdeme(int odemeTip, decimal tutar)
        {
            try
            {
                sqlCon.Close();
                sqlCon.Open();
                
                // Son eklenen ödeme kaydını bul (kredi kartı reddi durumunda)
                sqlCmd.CommandText = "SELECT TOP 1 odeme_id FROM odeme_tbl " +
                    "WHERE odeme_adisyon_no = @adisyon AND odeme_tip = @tip AND odeme_tutar = @tutar " +
                    "ORDER BY odeme_id DESC";
                sqlCmd.Parameters.Clear();
                sqlCmd.Parameters.Add("@adisyon", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                sqlCmd.Parameters.Add("@tip", SqlDbType.VarChar).Value = odemeTip.ToString();
                sqlCmd.Parameters.Add("@tutar", SqlDbType.Decimal).Value = tutar;
                
                object odemeIdObj = sqlCmd.ExecuteScalar();
                sqlCon.Close();
                
                if (odemeIdObj != null && odemeIdObj != DBNull.Value)
                {
                    string odemeId = odemeIdObj.ToString();
                    
                    // Ödemeyi sil
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCmd.CommandText = "DELETE FROM odeme_tbl WHERE odeme_id = @odemeId";
                    sqlCmd.Parameters.Clear();
                    sqlCmd.Parameters.Add("@odemeId", SqlDbType.VarChar).Value = odemeId;
                    sqlCmd.ExecuteNonQuery();
                    
                    // İlgili tablolardan da sil
                    if (odemeTip == 2) // Kredi kartı
                    {
                        baglanti.sqlCumlesiYolla("DELETE FROM hsp_hrkt_tbl WHERE hsp_hrkt_islem_turu='ÖNYÜZ KREDİ KARTI TAHSİLATI' " +
                            "AND hsp_hrkt_islem_turu_id='" + odemeId + "'");
                    }
                    else if (odemeTip == 1) // Nakit
                    {
                        baglanti.sqlCumlesiYolla("DELETE FROM kasa_hrkt_tbl WHERE kasa_hrkt_islem_turu='ÖNYÜZ NAKİT TAHSİLAT' " +
                            "AND kasa_hrkt_islem_turu_id='" + odemeId + "'");
                    }
                    
                    sqlCon.Close();
                    
                    // Listeyi yenile
                    OdenmisGetir();
                    AdisyonVeIndirimTutarGetir();
                    KalanHesapla();
                }
            }
            catch (Exception ex)
            {
                sqlCon.Close();
                // Hata olsa bile devam et, kritik değil
            }
        }

        private void GeriAlParcaliOdemeBolunen()
        {
            try
            {
                // parcaliOdemeUrunBilgileri formatı: sip_temp_id|tutar|fatura_tip;sip_temp_id|tutar|fatura_tip;...
                if (string.IsNullOrEmpty(frmAnaForm.parcaliOdemeUrunBilgileri))
                {
                    return;
                }

                sqlCon.Close();
                sqlCon.Open();

                string[] urunBilgileri = frmAnaForm.parcaliOdemeUrunBilgileri.Split(';');
                foreach (string urunBilgi in urunBilgileri)
                {
                    if (string.IsNullOrEmpty(urunBilgi))
                        continue;

                    string[] parcalar = urunBilgi.Split('|');
                    if (parcalar.Length < 1)
                        continue;

                    string sipTempId = parcalar[0];
                    
                    // sip_temp_bolunen değerini geri al (miktarı almak için önce sorgu yap)
                    sqlCmd.CommandText = "SELECT sip_temp_miktar, sip_temp_bolunen, sip_temp_tutar FROM sip_temp_tbl WHERE sip_temp_id = @sipTempId";
                    sqlCmd.Parameters.Clear();
                    sqlCmd.Parameters.Add("@sipTempId", SqlDbType.VarChar).Value = sipTempId;
                    SqlDataReader dr = sqlCmd.ExecuteReader();
                    
                    if (dr.Read())
                    {
                        decimal miktar = Convert.ToDecimal(dr["sip_temp_miktar"]);
                        decimal bolunen = Convert.ToDecimal(dr["sip_temp_bolunen"]);
                        decimal toplamTutar = Convert.ToDecimal(dr["sip_temp_tutar"]);
                        dr.Close();
                        
                        // Parçalı ödeme miktarını hesapla (tutar ve miktar oranından)
                        if (parcalar.Length >= 2 && toplamTutar > 0 && miktar > 0)
                        {
                            decimal urunTutar = Convert.ToDecimal(parcalar[1].Replace(".", ","));
                            
                            // Parçalı ödeme miktarını hesapla
                            decimal parcaliMiktar = (urunTutar / toplamTutar) * miktar;
                            
                            // sip_temp_bolunen değerini geri al
                            decimal yeniBolunen = bolunen - parcaliMiktar;
                            if (yeniBolunen < 0)
                                yeniBolunen = 0;
                            
                            sqlCmd.CommandText = "UPDATE sip_temp_tbl SET sip_temp_bolunen = @yeniBolunen WHERE sip_temp_id = @sipTempId";
                            sqlCmd.Parameters.Clear();
                            sqlCmd.Parameters.Add("@yeniBolunen", SqlDbType.Decimal).Value = yeniBolunen;
                            sqlCmd.Parameters.Add("@sipTempId", SqlDbType.VarChar).Value = sipTempId;
                            sqlCmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        dr.Close();
                    }
                }

                sqlCon.Close();
            }
            catch (Exception ex)
            {
                sqlCon.Close();
                // Hata olsa bile devam et, kritik değil
            }
        }

        private bool SendBekoSale(List<BekoSaleItemData> items, List<BekoPaymentData> payments, decimal totalAmount, decimal discountAmount = 0m)
        {
            // Parent form'u disable et - yazarkasadan cevap gelene kadar hiçbir tuş kullanılamaz
            bool formWasEnabled = this.Enabled;
            this.Enabled = false;
            
            // Loading dialog göster (modal olarak)
            frmBekoLoading loadingForm = new frmBekoLoading();
            loadingForm.Owner = this;
            
            // Loading form'u thread-safe olarak göster
            bool loadingFormShown = false;
            this.Invoke((MethodInvoker)delegate
            {
                loadingForm.Show();
                loadingFormShown = true;
            });
            
            // Loading form'un gösterildiğinden emin ol
            while (!loadingFormShown)
            {
                Application.DoEvents();
                System.Threading.Thread.Sleep(10);
            }
            
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string dllPath = Path.Combine(baseDir, "Bukka.PosIntegration.dll");
                if (!File.Exists(dllPath))
                {
                    loadingForm.Close();
                    MessageBox.Show("Bukka.PosIntegration.dll bulunamadı: " + dllPath, "HATA",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                Assembly assembly = Assembly.LoadFrom(dllPath);
                Type integrationType = assembly.GetType("Bukka.PosIntegration.BukkaPosIntegration", throwOnError: true);
                Type saleRequestType = assembly.GetType("Bukka.PosIntegration.Models.SaleRequest", throwOnError: true);
                Type saleItemType = assembly.GetType("Bukka.PosIntegration.Models.SaleItem", throwOnError: true);
                Type paymentInfoType = assembly.GetType("Bukka.PosIntegration.Models.PaymentInfo", throwOnError: true);
                Type paymentTypeEnum = assembly.GetType("Bukka.PosIntegration.Models.PaymentType", throwOnError: true);

                PropertyInfo instanceProp = integrationType.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
                if (instanceProp == null)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        loadingForm.Close();
                        this.Enabled = formWasEnabled;
                    });
                    MessageBox.Show("BukkaPosIntegration.Instance bulunamadı.", "HATA",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                object instance = instanceProp.GetValue(null);
                if (instance == null)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        loadingForm.Close();
                        this.Enabled = formWasEnabled;
                    });
                    MessageBox.Show("BukkaPosIntegration.Instance null döndü.", "HATA",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                Type listType = typeof(List<>).MakeGenericType(saleItemType);
                IList saleItems = (IList)Activator.CreateInstance(listType);

                foreach (var item in items)
                {
                    object saleItem = Activator.CreateInstance(saleItemType);
                    saleItemType.GetProperty("Name")?.SetValue(saleItem, item.Name ?? string.Empty);
                    saleItemType.GetProperty("Price")?.SetValue(saleItem, item.Price);
                    saleItemType.GetProperty("VatRate")?.SetValue(saleItem, item.VatRate);
                    saleItemType.GetProperty("Quantity")?.SetValue(saleItem, item.Quantity);
                    saleItemType.GetProperty("PluNo")?.SetValue(saleItem, item.PluNo);
                    saleItemType.GetProperty("SectionNo")?.SetValue(saleItem, item.SectionNo);
                    saleItems.Add(saleItem);
                }

                // İndirim tutarını parametre olarak geldi, eğer 0 ise txtIndirimTutar'dan oku (geriye dönük uyumluluk için)
                decimal finalDiscountAmount = discountAmount;
                if (finalDiscountAmount == 0m && txtIndirimTutar != null && !string.IsNullOrEmpty(txtIndirimTutar.Text))
                {
                    string indirimStr = txtIndirimTutar.Text.Trim();
                    if (indirimStr.Length > 0)
                    {
                        // Türkçe formatından (1.234,56) İngilizce formatına (1234.56) çevir
                        indirimStr = indirimStr.Replace(".", ""); // Binlik ayracı kaldır
                        indirimStr = indirimStr.Replace(",", "."); // Ondalık ayracını noktaya çevir
                        
                        decimal.TryParse(indirimStr, System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, out finalDiscountAmount);
                    }
                }

                object request = Activator.CreateInstance(saleRequestType);
                
                // DEBUG: SaleRequest'in tüm property'lerini listele
                PropertyInfo[] allSaleRequestProps = saleRequestType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                System.Diagnostics.Debug.WriteLine("=== SaleRequest Property Listesi ===");
                foreach (PropertyInfo prop in allSaleRequestProps)
                {
                    System.Diagnostics.Debug.WriteLine($"  - {prop.Name} ({prop.PropertyType.Name})");
                }
                System.Diagnostics.Debug.WriteLine("====================================");
                
                saleRequestType.GetProperty("Items")?.SetValue(request, saleItems);
                string note = GetBekoReceiptNote();
                saleRequestType.GetProperty("Note")?.SetValue(request, note);
                if (payments != null && payments.Count > 0)
                {
                    Type paymentListType = typeof(List<>).MakeGenericType(paymentInfoType);
                    IList paymentList = (IList)Activator.CreateInstance(paymentListType);

                    foreach (var payment in payments)
                    {
                        object paymentInfo = Activator.CreateInstance(paymentInfoType);
                        object paymentEnum = Enum.Parse(paymentTypeEnum, payment.PaymentType, ignoreCase: true);
                        paymentInfoType.GetProperty("PaymentType")?.SetValue(paymentInfo, paymentEnum);
                        paymentInfoType.GetProperty("Amount")?.SetValue(paymentInfo, payment.Amount);
                        paymentList.Add(paymentInfo);
                    }

                    saleRequestType.GetProperty("Payments")?.SetValue(request, paymentList);

                    // Bukka ProcessSale request.Payment == null ise hiç çalışmıyor; çoklu ödemede de ilk kalemi ata.
                    // Cihaz sepet+ödemeleri Payments listesinden alır.
                    if (paymentList.Count > 0)
                    {
                        saleRequestType.GetProperty("Payment")?.SetValue(request, paymentList[0]);
                    }
                }
                saleRequestType.GetProperty("IsInvoice")?.SetValue(request, false);

                // TotalAmount ve indirim hesaplama
                PropertyInfo totalAmountProp = saleRequestType.GetProperty("TotalAmount");
                decimal sepetTutari = GetBekoItemsTotal(items);
                
                // finalDiscountAmount zaten yukarıda tanımlanmış (satır 1522)
                
                // TotalAmount = sepet tutarı (indirim düşülmeden)
                // Ödeme tutarları toplamı = sepetTutari - finalDiscountAmount olmalı
                if (totalAmountProp != null)
                {
                    totalAmountProp.SetValue(request, sepetTutari);
                    object totalAmountValue = totalAmountProp.GetValue(request);
                    System.Diagnostics.Debug.WriteLine($"✓ TotalAmount SET EDİLDİ: {totalAmountProp.Name} = {totalAmountValue} (Sepet tutarı, indirim düşülmeden)");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"✗ UYARI: TotalAmount property'si bulunamadı!");
                }
                
                // İndirim tutarını SaleRequest'in yeni property'leri ile gönder
                // DLL güncellendi ve artık SaleRequest'te indirim property'leri var:
                // - DiscountAmount (decimal)
                // - DiscountType (int) - 0 = Sabit tutar, 1 = Yüzde
                // - DiscountIsSurcharge (bool) - false = İndirim
                // - DiscountDescription (string)
                if (finalDiscountAmount > 0)
                {
                    try
                    {
                        // Yeni DLL'deki indirim property'lerini kullan
                        PropertyInfo discountAmountProp = saleRequestType.GetProperty("DiscountAmount", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                        PropertyInfo discountTypeProp = saleRequestType.GetProperty("DiscountType", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                        PropertyInfo discountIsSurchargeProp = saleRequestType.GetProperty("DiscountIsSurcharge", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                        PropertyInfo discountDescriptionProp = saleRequestType.GetProperty("DiscountDescription", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                        
                        if (discountAmountProp != null)
                        {
                            discountAmountProp.SetValue(request, finalDiscountAmount);
                            System.Diagnostics.Debug.WriteLine($"✓ DiscountAmount = {finalDiscountAmount} TL");
                        }
                        
                        if (discountTypeProp != null)
                        {
                            discountTypeProp.SetValue(request, 0); // 0 = Sabit tutar
                            System.Diagnostics.Debug.WriteLine($"✓ DiscountType = 0 (Sabit tutar)");
                        }
                        
                        if (discountIsSurchargeProp != null)
                        {
                            discountIsSurchargeProp.SetValue(request, false); // false = İndirim
                            System.Diagnostics.Debug.WriteLine($"✓ DiscountIsSurcharge = false (İndirim)");
                        }
                        
                        if (discountDescriptionProp != null)
                        {
                            string indirimAciklama = $"{finalDiscountAmount} TL indirim";
                            discountDescriptionProp.SetValue(request, indirimAciklama);
                            System.Diagnostics.Debug.WriteLine($"✓ DiscountDescription = {indirimAciklama}");
                        }
                        
                        if (discountAmountProp == null && discountTypeProp == null && discountIsSurchargeProp == null && discountDescriptionProp == null)
                        {
                            System.Diagnostics.Debug.WriteLine("✗ UYARI: Yeni indirim property'leri bulunamadı! SaleRequest property'lerini kontrol ediyoruz...");
                            
                            // Tüm property'leri listele
                            PropertyInfo[] allPropsCheck = saleRequestType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                            List<string> propNamesCheck = allPropsCheck.Select(p => p.Name).ToList();
                            string propListCheck = string.Join(", ", propNamesCheck);
                            System.Diagnostics.Debug.WriteLine($"Mevcut property'ler: {propListCheck}");
                            
                            // Eski yöntem: InternalAdjust tipini bul (geriye dönük uyumluluk için)
                            // InternalAdjust tipini bul (debug çıktısına göre bu tip var)
                            Type adjustType = assembly.GetType("Bukka.PosIntegration.Internal.InternalAdjust", throwOnError: false);
                            if (adjustType == null)
                            {
                                // Alternatif namespace'leri dene
                                adjustType = assembly.GetType("Bukka.PosIntegration.Models.Adjust", throwOnError: false);
                            }
                            if (adjustType == null)
                            {
                                adjustType = assembly.GetType("Bukka.PosIntegration.Adjust", throwOnError: false);
                            }
                            if (adjustType == null)
                            {
                                // Tüm tipleri tara
                                Type[] allTypes = assembly.GetTypes();
                                adjustType = allTypes.FirstOrDefault(t => t.Name == "Adjust" || t.Name == "InternalAdjust" || t.Name.EndsWith(".Adjust"));
                            }
                            
                            if (adjustType != null)
                            {
                                System.Diagnostics.Debug.WriteLine($"✓ Adjust tipi bulundu: {adjustType.FullName}");
                                // Adjust tipinin property'lerini listele (hem public hem private)
                                PropertyInfo[] adjustProps = adjustType.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                                System.Diagnostics.Debug.WriteLine("=== Adjust Property Listesi ===");
                                foreach (PropertyInfo prop in adjustProps)
                                {
                                    bool isPublic = prop.GetGetMethod()?.IsPublic ?? false;
                                    System.Diagnostics.Debug.WriteLine($"  - {prop.Name} ({prop.PropertyType.Name}) - Public: {isPublic}");
                                }
                                System.Diagnostics.Debug.WriteLine("==============================");
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine("✗ Adjust tipi bulunamadı!");
                            }
                            
                            if (adjustType != null)
                        {
                            // Adjust objesi oluştur (Token.NET'teki gibi)
                            object adjust = Activator.CreateInstance(adjustType);
                            
                            // description property'sini ayarla
                            PropertyInfo descriptionProp = adjustType.GetProperty("description", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                            if (descriptionProp == null)
                            {
                                descriptionProp = adjustType.GetProperty("Description", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                            }
                            if (descriptionProp != null)
                            {
                                string indirimAciklama = $"{finalDiscountAmount} TL indirim";
                                descriptionProp.SetValue(adjust, indirimAciklama);
                            }
                            
                            // discountOrSurcharge property'sini ayarla (0 = indirim, 1 = ek ücret)
                            PropertyInfo discountOrSurchargeProp = adjustType.GetProperty("discountOrSurcharge", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                            if (discountOrSurchargeProp == null)
                            {
                                discountOrSurchargeProp = adjustType.GetProperty("DiscountOrSurcharge", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                            }
                            if (discountOrSurchargeProp != null)
                            {
                                discountOrSurchargeProp.SetValue(adjust, 0); // 0 = indirim
                            }
                            
                            // type property'sini ayarla (0 = tutar bazlı indirim)
                            PropertyInfo typeProp = adjustType.GetProperty("type", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                            if (typeProp == null)
                            {
                                typeProp = adjustType.GetProperty("Type", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                            }
                            if (typeProp != null)
                            {
                                typeProp.SetValue(adjust, 0); // 0 = tutar bazlı indirim
                            }
                            
                            // value property'sini ayarla (kuruş cinsinden)
                            PropertyInfo valueProp = adjustType.GetProperty("value", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                            if (valueProp == null)
                            {
                                valueProp = adjustType.GetProperty("Value", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                            }
                            if (valueProp != null)
                            {
                                // Kuruş cinsinden gönder (15 TL = 1500 kuruş)
                                int valueInKurus = (int)Math.Round(finalDiscountAmount * 100, 0);
                                valueProp.SetValue(adjust, valueInKurus);
                            }
                            
                            // SaleRequest'e Adjust'ı ekle (Token.NET'te basket.adjust = adjust şeklinde)
                            // Tüm olası property isimlerini dene
                            PropertyInfo adjustProp = null;
                            string[] possibleAdjustNames = { "adjust", "Adjust", "Adjustment", "adjustment", "DiscountAdjust", "discountAdjust" };
                            foreach (string propName in possibleAdjustNames)
                            {
                                adjustProp = saleRequestType.GetProperty(propName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                                if (adjustProp != null)
                                {
                                    System.Diagnostics.Debug.WriteLine($"✓ Adjust property bulundu: {propName}");
                                    break;
                                }
                            }
                            if (adjustProp != null)
                            {
                                adjustProp.SetValue(request, adjust);
                                object adjustValue = adjustProp.GetValue(request);
                                System.Diagnostics.Debug.WriteLine($"✓ İndirim Adjust objesi SET EDİLDİ: {adjustProp.Name} = {adjustValue}");
                                System.Diagnostics.Debug.WriteLine($"  - İndirim Tutarı: {finalDiscountAmount} TL ({finalDiscountAmount * 100} kuruş) - Token.NET formatı");
                                
                                // Adjust objesinin içeriğini göster
                                try
                                {
                                    string adjustJson = JsonConvert.SerializeObject(adjust, Formatting.Indented);
                                    System.Diagnostics.Debug.WriteLine($"  - Adjust JSON: {adjustJson}");
                                }
                                catch (Exception adjEx)
                                {
                                    System.Diagnostics.Debug.WriteLine($"  - Adjust JSON serialize hatası: {adjEx.Message}");
                                }
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine($"✗ UYARI: SaleRequest'te 'adjust' property'si bulunamadı!");
                                
                                // Alternatif: Tüm property'leri listele
                                PropertyInfo[] allPropsInner = saleRequestType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                                List<string> propNamesInner = allPropsInner.Select(p => p.Name).ToList();
                                string propListInner = string.Join(", ", propNamesInner);
                                System.Diagnostics.Debug.WriteLine($"  Mevcut property'ler: {propListInner}");
                                
                                // Alternatif: Private field olarak eklemeyi dene
                                System.Diagnostics.Debug.WriteLine($"  ⚠️ UYARI: Adjust objesi oluşturuldu ama property bulunamadı! Private field deneniyor...");
                                FieldInfo[] allFields = saleRequestType.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                                System.Diagnostics.Debug.WriteLine("=== SaleRequest Field Listesi ===");
                                foreach (FieldInfo field in allFields)
                                {
                                    System.Diagnostics.Debug.WriteLine($"  - {field.Name} ({field.FieldType.Name}) - Public: {field.IsPublic}");
                                }
                                System.Diagnostics.Debug.WriteLine("================================");
                                
                                FieldInfo adjustField = null;
                                // Önce tüm field'ları kontrol et - adjustType ile uyumlu olanı bul
                                foreach (FieldInfo field in allFields)
                                {
                                    if (field.FieldType == adjustType || 
                                        field.FieldType.IsAssignableFrom(adjustType) ||
                                        adjustType.IsAssignableFrom(field.FieldType))
                                    {
                                        try
                                        {
                                            adjustField = field;
                                            adjustField.SetValue(request, adjust);
                                            System.Diagnostics.Debug.WriteLine($"✓ Adjust field bulundu ve set edildi: {field.Name} (Type: {field.FieldType.Name})");
                                            break;
                                        }
                                        catch (Exception ex)
                                        {
                                            System.Diagnostics.Debug.WriteLine($"✗ Adjust field set edilemedi ({field.Name}): {ex.Message}");
                                        }
                                    }
                                }
                                
                                // Eğer yukarıdaki yöntem çalışmadıysa, isim bazlı arama yap
                                if (adjustField == null)
                                {
                                    string[] possibleFieldNames = { "adjust", "_adjust", "Adjust", "_Adjust", "m_adjust", "adjustment", "_adjustment", "<adjust>k__BackingField", "<Adjust>k__BackingField" };
                                    foreach (string fieldName in possibleFieldNames)
                                    {
                                        adjustField = saleRequestType.GetField(fieldName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                                        if (adjustField != null)
                                        {
                                            try
                                            {
                                                adjustField.SetValue(request, adjust);
                                                System.Diagnostics.Debug.WriteLine($"✓ Adjust field bulundu ve set edildi (isim bazlı): {fieldName}");
                                                break;
                                            }
                                            catch (Exception ex)
                                            {
                                                System.Diagnostics.Debug.WriteLine($"✗ Adjust field set edilemedi ({fieldName}): {ex.Message}");
                                                adjustField = null;
                                            }
                                        }
                                    }
                                }
                                
                                // Eğer hala bulunamadıysa, backing field oluşturmayı dene
                                if (adjustField == null)
                                {
                                    System.Diagnostics.Debug.WriteLine("⚠️ Adjust field bulunamadı, backing field oluşturuluyor...");
                                    try
                                    {
                                        // Backing field ismi: <Adjust>k__BackingField
                                        string backingFieldName = "<Adjust>k__BackingField";
                                        adjustField = saleRequestType.GetField(backingFieldName, BindingFlags.NonPublic | BindingFlags.Instance);
                                        
                                        if (adjustField == null)
                                        {
                                            // Field yoksa, property setter'ı kullanmayı dene
                                            // Ama önce property'nin var olup olmadığını kontrol et
                                            PropertyInfo adjustPropCheck = saleRequestType.GetProperty("Adjust", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                                            if (adjustPropCheck != null && adjustPropCheck.CanWrite)
                                            {
                                                try
                                                {
                                                    adjustPropCheck.SetValue(request, adjust);
                                                    System.Diagnostics.Debug.WriteLine($"✓ Adjust property set edildi (büyük harf): Adjust");
                                                    // Property set edildi, adjustField null kalabilir (kontrol için kullanılıyor)
                                                }
                                                catch (Exception ex)
                                                {
                                                    System.Diagnostics.Debug.WriteLine($"✗ Adjust property set edilemedi: {ex.Message}");
                                                }
                                            }
                                        }
                                        else
                                        {
                                            adjustField.SetValue(request, adjust);
                                            System.Diagnostics.Debug.WriteLine($"✓ Adjust backing field bulundu ve set edildi: {backingFieldName}");
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        System.Diagnostics.Debug.WriteLine($"✗ Backing field oluşturulamadı: {ex.Message}");
                                    }
                                }
                                
                                if (adjustField == null)
                                {
                                    // Alternatif: DiscountAmount property'sini dene
                                    PropertyInfo discountAmountPropAlt = null;
                                    string[] possibleDiscountNames = { "DiscountAmount", "Discount", "DiscountValue", "DiscountTotal", "DiscountSum", "TotalDiscount" };
                                    
                                    foreach (string propName in possibleDiscountNames)
                                    {
                                        discountAmountPropAlt = saleRequestType.GetProperty(propName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                                        if (discountAmountPropAlt != null)
                                        {
                                            try
                                            {
                                                discountAmountPropAlt.SetValue(request, finalDiscountAmount);
                                                System.Diagnostics.Debug.WriteLine($"✓ DiscountAmount = {finalDiscountAmount} (Property olarak gönderildi - alternatif yöntem)");
                                            }
                                            catch (Exception ex)
                                            {
                                                System.Diagnostics.Debug.WriteLine($"✗ DiscountAmount property set edilemedi: {ex.Message}");
                                            }
                                            break;
                                        }
                                    }
                                    
                                    if (discountAmountPropAlt == null)
                                    {
                                        PropertyInfo[] allPropsFinal = saleRequestType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                                        List<string> propNamesFinal = allPropsFinal.Select(p => p.Name).ToList();
                                        string propListFinal = string.Join(", ", propNamesFinal);
                                        System.Diagnostics.Debug.WriteLine($"✗ KRİTİK: İndirim gönderilemedi! Mevcut property'ler: {propListFinal}");
                                    }
                                }
                            }
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"✗ UYARI: Eski Adjust yöntemi de çalışmadı!");
                        }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"İndirim gönderilirken hata: {ex.Message}");
                        System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                    }
                }

                // DEBUG: Request objesini JSON'a serialize edip adjust'in eklenip eklenmediğini kontrol et
                try
                {
                    string requestJson = JsonConvert.SerializeObject(request, Formatting.Indented);
                    System.Diagnostics.Debug.WriteLine("=== SaleRequest JSON (ProcessSale öncesi) ===");
                    System.Diagnostics.Debug.WriteLine(requestJson);
                    System.Diagnostics.Debug.WriteLine("===========================================");
                    
                    // Eğer adjust JSON'da yoksa, direkt Basket formatında JSON oluşturmayı dene
                    if (finalDiscountAmount > 0 && !requestJson.Contains("\"adjust\"") && !requestJson.Contains("\"Adjust\""))
                    {
                        System.Diagnostics.Debug.WriteLine("⚠️ UYARI: Adjust JSON'da yok! Basket formatında manuel ekleme deneniyor...");
                        
                        // SaleRequest'i Basket formatına dönüştür ve adjust ekle
                        try
                        {
                            // SaleRequest JSON'unu JObject'e parse et
                            JObject saleRequestObj = JObject.Parse(requestJson);
                            
                            // Basket formatına dönüştür (Token.NET formatı)
                            JObject basketObj = new JObject();
                            basketObj["basketID"] = Guid.NewGuid().ToString();
                            basketObj["documentType"] = 0;
                            basketObj["taxFreeAmount"] = 0;
                            basketObj["isVoid"] = false;
                            basketObj["createInvoice"] = false;
                            basketObj["isWayBill"] = false;
                            
                            // Items'ı dönüştür
                            JArray basketItems = new JArray();
                            if (saleRequestObj["Items"] != null)
                            {
                                foreach (JToken item in saleRequestObj["Items"])
                                {
                                    JObject basketItem = new JObject();
                                    basketItem["barcode"] = "";
                                    basketItem["name"] = item["Name"]?.ToString() ?? item["ProductName"]?.ToString() ?? "";
                                    basketItem["pluNo"] = item["PluNoValue"]?.ToObject<int>() ?? 0;
                                    basketItem["price"] = (int)Math.Round((item["Price"]?.ToObject<decimal>() ?? 0m) * 100);
                                    basketItem["sectionNo"] = item["SectionNo"]?.ToObject<int>() ?? 1;
                                    // TaxPercent zaten Beko formatında (2000 = %20), 10 ile çarpma
                                    basketItem["taxPercent"] = item["TaxPercent"]?.ToObject<int>() ?? 0;
                                    basketItem["type"] = 0;
                                    basketItem["unit"] = "Adet";
                                    basketItem["vatID"] = 0;
                                    basketItem["limit"] = 0;
                                    basketItem["quantity"] = 1000; // Beko formatında (1000 = 1 adet)
                                    basketItem["paymentType"] = 0;
                                    basketItems.Add(basketItem);
                                }
                            }
                            basketObj["items"] = basketItems;
                            
                            // PaymentItems'ı dönüştür
                            JArray paymentItems = new JArray();
                            if (saleRequestObj["Payments"] != null)
                            {
                                foreach (JToken payment in saleRequestObj["Payments"])
                                {
                                    JObject basketPayment = new JObject();
                                    int paymentType = payment["PaymentType"]?.ToObject<int>() ?? 0;
                                    // PaymentType mapping: 0 = Cash, 1 = CreditCard, vb.
                                    string paymentDesc = paymentType == 0 ? "Nakit" : paymentType == 1 ? "Kredi Kartı" : "Diğer";
                                    basketPayment["description"] = paymentDesc;
                                    basketPayment["amount"] = (int)Math.Round((payment["Amount"]?.ToObject<decimal>() ?? 0m) * 100);
                                    basketPayment["type"] = paymentType == 0 ? 1 : paymentType == 1 ? 3 : 1; // Beko formatında
                                    paymentItems.Add(basketPayment);
                                }
                            }
                            basketObj["paymentItems"] = paymentItems;
                            
                            // Adjust objesini ekle
                            JObject adjustObj = new JObject();
                            adjustObj["description"] = $"{finalDiscountAmount} TL indirim";
                            adjustObj["discountOrSurcharge"] = 0; // 0 = indirim
                            adjustObj["type"] = 0; // 0 = tutar bazlı indirim
                            adjustObj["value"] = (int)Math.Round(finalDiscountAmount * 100, 0); // Kuruş cinsinden
                            basketObj["adjust"] = adjustObj;
                            
                            // Note ekle
                            if (saleRequestObj["Note"] != null && !string.IsNullOrEmpty(saleRequestObj["Note"].ToString()))
                            {
                                basketObj["note"] = saleRequestObj["Note"].ToString();
                            }
                            
                            string basketJson = JsonConvert.SerializeObject(basketObj, Formatting.None);
                            System.Diagnostics.Debug.WriteLine("=== Basket JSON (adjust ile) ===");
                            System.Diagnostics.Debug.WriteLine(basketJson);
                            System.Diagnostics.Debug.WriteLine("================================");
                            
                            // ProcessSale yerine direkt sendBasket metodunu kullanmayı dene
                            // Önce tüm metodları listele
                            MethodInfo[] allMethods = integrationType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
                            System.Diagnostics.Debug.WriteLine("=== IntegrationType Method Listesi ===");
                            foreach (MethodInfo method in allMethods)
                            {
                                System.Diagnostics.Debug.WriteLine($"  - {method.Name} ({string.Join(", ", method.GetParameters().Select(p => p.ParameterType.Name))})");
                            }
                            System.Diagnostics.Debug.WriteLine("====================================");
                            
                            MethodInfo sendBasketMethod = integrationType.GetMethod("SendBasket", new[] { typeof(string) });
                            if (sendBasketMethod == null)
                            {
                                // Alternatif isimleri dene
                                sendBasketMethod = integrationType.GetMethod("sendBasket", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase, null, new[] { typeof(string) }, null);
                            }
                            if (sendBasketMethod == null)
                            {
                                // Instance property'sinden almayı dene
                                PropertyInfo instanceProp2 = integrationType.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
                                if (instanceProp2 != null)
                                {
                                    object instance2 = instanceProp2.GetValue(null);
                                    if (instance2 != null)
                                    {
                                        Type instanceType = instance2.GetType();
                                        sendBasketMethod = instanceType.GetMethod("SendBasket", new[] { typeof(string) });
                                        if (sendBasketMethod == null)
                                        {
                                            sendBasketMethod = instanceType.GetMethod("sendBasket", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase, null, new[] { typeof(string) }, null);
                                        }
                                    }
                                }
                            }
                            
                            if (sendBasketMethod != null)
                            {
                                System.Diagnostics.Debug.WriteLine($"✓ SendBasket metodu bulundu: {sendBasketMethod.Name}, direkt Basket JSON gönderiliyor...");
                                try
                                {
                                    object sendResult = sendBasketMethod.Invoke(instance, new object[] { basketJson });
                                    System.Diagnostics.Debug.WriteLine($"✓ SendBasket sonucu: {sendResult}");
                                    
                                    // Eğer başarılıysa, ProcessSale'ı atla
                                    if (sendResult != null && (sendResult.ToString() == "1" || sendResult.ToString().ToLower() == "true" || sendResult.ToString() == "True" || sendResult is bool && (bool)sendResult))
                                    {
                                        System.Diagnostics.Debug.WriteLine("✓ Basket direkt gönderildi, ProcessSale atlandı");
                                        this.Invoke((MethodInvoker)delegate
                                        {
                                            loadingForm.Close();
                                            this.Enabled = formWasEnabled;
                                        });
                                        return true;
                                    }
                                }
                                catch (Exception sendEx)
                                {
                                    System.Diagnostics.Debug.WriteLine($"✗ SendBasket hatası: {sendEx.Message}");
                                    System.Diagnostics.Debug.WriteLine($"Stack trace: {sendEx.StackTrace}");
                                    // Hata olursa normal ProcessSale'a devam et
                                }
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine("✗ SendBasket metodu bulunamadı, ProcessSale kullanılacak (adjust olmadan)");
                            }
                        }
                        catch (Exception jsonEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"✗ Basket JSON oluşturulamadı: {jsonEx.Message}");
                            System.Diagnostics.Debug.WriteLine($"Stack trace: {jsonEx.StackTrace}");
                        }
                    }
                }
                catch (Exception jsonEx)
                {
                    System.Diagnostics.Debug.WriteLine($"✗ Request JSON serialize edilemedi: {jsonEx.Message}");
                }

                MethodInfo processMethod = integrationType.GetMethod("ProcessSale", new[] { saleRequestType });
                if (processMethod == null)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        loadingForm.Close();
                        this.Enabled = formWasEnabled;
                    });
                    MessageBox.Show("ProcessSale metodu bulunamadı.", "HATA",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                Task<object> processTask = Task.Run(() => processMethod.Invoke(instance, new object[] { request }));
                DateTime startWait = DateTime.UtcNow;
                TimeSpan waitTimeout = TimeSpan.FromSeconds(60); // 1 dakika timeout

                while (!processTask.IsCompleted)
                {
                    Application.DoEvents();
                    
                    // İptal kontrolü
                    if (loadingForm.IsCancelled)
                    {
                        this.Invoke((MethodInvoker)delegate
                        {
                            loadingForm.Close();
                            this.Enabled = formWasEnabled;
                        });
                        return false;
                    }
                    
                    if ((DateTime.UtcNow - startWait) > waitTimeout)
                    {
                        this.Invoke((MethodInvoker)delegate
                        {
                            loadingForm.Close();
                        this.Enabled = formWasEnabled;
                        });
                        
                        // Timeout durumunda ikinci ekranı aç ve işlemi geri al
                        DialogResult timeoutResult = MessageBox.Show(
                            "Yazarkasadan cevap gelmedi (1 dakika timeout).\n\n" +
                            "İşlem geri alınacak ve tekrar deneyebilirsiniz.\n\n" +
                            "Devam etmek istiyor musunuz?",
                            "YAZARKASA TIMEOUT",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);
                        
                        if (timeoutResult == DialogResult.Yes)
                        {
                            // İşlemi geri al - eğer parçalı ödeme yapıldıysa sip_temp_bolunen'i geri al
                            if (!string.IsNullOrEmpty(frmAnaForm.parcaliOdemeUrunBilgileri))
                            {
                                GeriAlParcaliOdemeBolunen();
                                frmAnaForm.parcaliOdemeUrunIdleri = "";
                                frmAnaForm.parcaliOdemeUrunBilgileri = "";
                            }
                            
                            // Eğer ödeme eklenmişse, onu sil
                            if (payments != null && payments.Count > 0)
                            {
                                foreach (var payment in payments)
                                {
                                    int odemeTip = 0;
                                    if (payment.PaymentType == "Cash") odemeTip = 1;
                                    else if (payment.PaymentType == "CreditCard") odemeTip = 2;
                                    else if (payment.PaymentType == "FoodCard") odemeTip = 3;
                                    
                                    if (odemeTip > 0)
                                    {
                                        SilSonEklenenOdeme(odemeTip, payment.Amount);
                                    }
                                }
                            }
                            
                            // Listeyi yenile
                            OdenmisGetir();
                            AdisyonVeIndirimTutarGetir();
                            KalanHesapla();
                        }
                        
                        return false;
                    }
                    System.Threading.Thread.Sleep(100);
                }

                if (processTask.IsFaulted)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        loadingForm.Close();
                        this.Enabled = formWasEnabled;
                    });
                    MessageBox.Show("ProcessSale hata verdi: " + processTask.Exception?.GetBaseException().Message, "HATA",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                object result = processTask.Result;
                if (result == null)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        loadingForm.Close();
                        this.Enabled = formWasEnabled;
                    });
                    MessageBox.Show("ProcessSale null döndü.", "HATA",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                bool success = (bool)(result.GetType().GetProperty("Success")?.GetValue(result) ?? false);
                string message = result.GetType().GetProperty("Message")?.GetValue(result) as string;

                // Loading dialog'u kapat ve form'u tekrar enable et
                this.Invoke((MethodInvoker)delegate
                {
                    loadingForm.Close();
                this.Enabled = formWasEnabled;
                });

                // Kredi kartı ödemesi kontrolü
                bool isCreditCard = false;
                if (payments != null)
                {
                    foreach (var payment in payments)
                    {
                        if (payment.PaymentType == "CreditCard")
                        {
                            isCreditCard = true;
                            break;
                        }
                    }
                }

                if (!success)
                {
                    // Kredi kartı reddi durumunda özel mesaj göster
                    if (isCreditCard)
                    {
                        string errorMsg = message ?? "Kredi kartı işlemi reddedildi.";
                        MessageBox.Show("KREDİ KARTI İŞLEMİ REDDEDİLDİ\n\n" + errorMsg + 
                            "\n\nÖdeme sisteme kaydedilmeyecektir.", "KREDİ KARTI REDDİ",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show(message ?? "Beko POS işlemi başarısız.", "HATA",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    return false;
                }

                if (!string.IsNullOrEmpty(message))
                {
                    string lower = message.ToLowerInvariant();
                    if (lower.Contains("limit") || lower.Contains("hata") || lower.Contains("timeout") || 
                        lower.Contains("red") || lower.Contains("reject") || lower.Contains("decline") ||
                        lower.Contains("iptal") || lower.Contains("cancel"))
                    {
                        // Kredi kartı reddi kontrolü
                        if (isCreditCard && (lower.Contains("red") || lower.Contains("reject") || 
                            lower.Contains("decline") || lower.Contains("iptal") || lower.Contains("cancel")))
                        {
                            MessageBox.Show("KREDİ KARTI İŞLEMİ REDDEDİLDİ\n\n" + message + 
                                "\n\nÖdeme sisteme kaydedilmeyecektir.", "KREDİ KARTI REDDİ",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                        
                        MessageBox.Show(message, "HATA",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    MessageBox.Show(message, "Beko POS",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                return true;
            }
            catch (Exception ex)
            {
                // Hata durumunda loading dialog'u kapat ve form'u tekrar enable et
                try
                {
                    if (loadingForm != null && !loadingForm.IsDisposed)
                    {
                        this.Invoke((MethodInvoker)delegate
                        {
                            loadingForm.Close();
                this.Enabled = formWasEnabled;
                        });
                    }
                    else
                    {
                        this.Enabled = formWasEnabled;
                    }
                }
                catch 
                {
                    this.Enabled = formWasEnabled;
                }
                
                MessageBox.Show("Beko POS işleminde hata oluştu: " + ex.Message, "HATA",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void UpdateBekoOdemeFisKesildi()
        {
            try
            {
                sqlCon.Close();
                sqlCon.Open();
                
                // listOdeme'deki tüm ödemeleri al ve fiş kesildi olarak işaretle
                for (int i = 0; i < listOdeme.Items.Count; i++)
                {
                    int paymentType = Convert.ToInt32(listOdeme.Items[i].SubItems[1].Text);
                    decimal amount = Convert.ToDecimal(listOdeme.Items[i].SubItems[3].Text);
                    
                    // Sadece yazarkasa POS ile kesilen ödemeler (nakit, kredi)
                    if (paymentType == 1 || paymentType == 2)
                    {
                        if (amount > 0)
                        {
                            // Son eklenen ödeme kaydını bul ve odeme_fis_kesildi = 1 yap
                            sqlCmd.CommandText = "UPDATE odeme_tbl SET odeme_fis_kesildi = 1 " +
                                "WHERE odeme_id = (SELECT MAX(odeme_id) FROM odeme_tbl " +
                                "WHERE odeme_adisyon_no = @adisyon AND odeme_tutar = @tutar AND odeme_tip = @tip " +
                                "AND (odeme_fis_kesildi = 0 OR odeme_fis_kesildi IS NULL))";
                            sqlCmd.Parameters.Clear();
                            sqlCmd.Parameters.Add("@adisyon", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCmd.Parameters.Add("@tutar", SqlDbType.Decimal).Value = amount;
                            sqlCmd.Parameters.Add("@tip", SqlDbType.VarChar).Value = paymentType.ToString();
                            sqlCmd.ExecuteNonQuery();
                        }
                    }
                }
                
                sqlCon.Close();
            }
            catch (Exception ex)
            {
                sqlCon.Close();
                // Hata olsa bile devam et, kritik değil
            }
        }

        private List<BekoPaymentData> BuildBekoPayments()
        {
            var payments = new List<BekoPaymentData>();
            
            // Önce kalan tutarı kontrol et
            decimal kalanTutar = GetBekoRemainingAmount();
            
            // Eğer seçilen ödeme tipi varsa ve kalan tutar > 0 ise, listOdeme'ye bakmadan direkt seçilen ödeme tipini ve kalan tutarı gönder
            // (Parçalı ödeme yapıldığında listOdeme güncellenmiyor, bu yüzden listOdeme'ye bakmamalıyız)
            // Ama eğer kalan tutar 0 ise (hesap kapat butonuna basıldığında ödeme eklendi), listOdeme'ye bakmalıyız
            if (!string.IsNullOrEmpty(SecilenOdemeTip) && SecilenOdemeTip != "0" && kalanTutar > 0)
            {
                // Yalnız nakit/kredi POS'a gider; yemek çeki vb. için listOdeme satırlarına düşülür
                if (SecilenOdemeTip == "1") // Nakit
                {
                    payments.Add(new BekoPaymentData { PaymentType = "Cash", Amount = kalanTutar });
                    return payments;
                }
                if (SecilenOdemeTip == "2") // Kredi Kartı
                {
                    payments.Add(new BekoPaymentData { PaymentType = "CreditCard", Amount = kalanTutar });
                    return payments;
                }
            }
            
            // listOdeme listesindeki tüm fiş kesilmemiş ödemeleri satır bazında al
            var unpaidRows = new List<(int PaymentType, decimal Amount)>();

            for (int i = 0; i < listOdeme.Items.Count; i++)
            {
                // Sadece fiş kesilmemiş ödemeleri gönder (odeme_fis_kesildi = 0 veya NULL)
                string odemeId = listOdeme.Items[i].SubItems[0].Text;
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "SELECT odeme_fis_kesildi FROM odeme_tbl WHERE odeme_id = @odemeId";
                sqlCmd.Parameters.Clear();
                sqlCmd.Parameters.Add("@odemeId", SqlDbType.VarChar).Value = odemeId;
                object fisKesildiObj = sqlCmd.ExecuteScalar();
                sqlCon.Close();

                bool fisKesildi = false;
                if (fisKesildiObj != null && fisKesildiObj != DBNull.Value)
                {
                    fisKesildi = Convert.ToBoolean(fisKesildiObj);
                }

                // Eğer fiş kesilmişse bu ödemeyi atla
                if (fisKesildi)
                {
                    continue;
                }

                int paymentType = Convert.ToInt32(listOdeme.Items[i].SubItems[1].Text);
                decimal amount = Convert.ToDecimal(listOdeme.Items[i].SubItems[3].Text);

                if (amount <= 0)
                {
                    continue;
                }

                if (paymentType == 1 || paymentType == 2)
                {
                    unpaidRows.Add((paymentType, amount));
                }
            }

            // Hesap kapatma aşamasında fiş kesilmemiş tüm ödeme satırlarını gönder.
            // Böylece 255 + 255 gibi aynı tip birden fazla ödeme, tek 510'a toplanmaz.
            if (unpaidRows.Count > 0)
            {
                foreach (var row in unpaidRows)
                {
                    if (row.PaymentType == 1) // Nakit
                    {
                        payments.Add(new BekoPaymentData { PaymentType = "Cash", Amount = row.Amount });
                    }
                    else if (row.PaymentType == 2) // Kredi Kartı
                    {
                        payments.Add(new BekoPaymentData { PaymentType = "CreditCard", Amount = row.Amount });
                    }
                }
            }

            return payments;
        }

        /// <summary>
        /// Yazarkasa POS (Hugin/Beko) yalnız nakit ve kredi kartı ödemesini gönderir; yemek çeki, açık hesap vb. gönderilmez.
        /// </summary>
        private bool HasAnyBekoPosPayment()
        {
            decimal kalan = GetBekoRemainingAmount();
            if (!string.IsNullOrEmpty(SecilenOdemeTip) && SecilenOdemeTip != "0" && kalan > 0)
            {
                if (SecilenOdemeTip == "1" || SecilenOdemeTip == "2")
                    return true;
            }

            for (int i = 0; i < listOdeme.Items.Count; i++)
            {
                string odemeId = listOdeme.Items[i].SubItems[0].Text;
                try
                {
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCmd.CommandText = "SELECT odeme_fis_kesildi FROM odeme_tbl WHERE odeme_id = @odemeId";
                    sqlCmd.Parameters.Clear();
                    sqlCmd.Parameters.Add("@odemeId", SqlDbType.VarChar).Value = odemeId;
                    object fisKesildiObj = sqlCmd.ExecuteScalar();
                    sqlCon.Close();

                    bool fisKesildi = fisKesildiObj != null && fisKesildiObj != DBNull.Value && Convert.ToBoolean(fisKesildiObj);
                    if (fisKesildi)
                        continue;

                    int paymentType = Convert.ToInt32(listOdeme.Items[i].SubItems[1].Text);
                    decimal amount = Convert.ToDecimal(listOdeme.Items[i].SubItems[3].Text);
                    if (amount <= 0)
                        continue;

                    if (paymentType == 1 || paymentType == 2)
                        return true;
                }
                catch
                {
                    sqlCon.Close();
                }
            }

            return false;
        }

        private List<BekoSaleItemData> BuildBekoPartialItems(decimal amount)
        {
            return new List<BekoSaleItemData>
            {
                new BekoSaleItemData
                {
                    Name = "PARÇALI ÖDEME",
                    Price = amount,
                    VatRate = 10m,
                    Quantity = 1
                }
            };
        }

        private List<BekoSaleItemData> BuildBekoSaleItems(bool useManualItems)
        {
            List<BekoSaleItemData> items;
            if (useManualItems && lstfatura.Items.Count > 0)
            {
                items = BuildBekoSaleItemsFromManualList();
            }
            else
            {
                items = BuildBekoSaleItemsFromAdisyon();
            }

            items = GroupBekoItemsIfNeeded(items);
            return items;
        }

        private string GetBekoReceiptNote()
        {
            if (txtFisNot == null)
            {
                return string.Empty;
            }

            string note = (txtFisNot.Text ?? string.Empty).Trim();
            if (note.Length == 0)
            {
                return string.Empty;
            }

            note = NormalizeBekoNote(note);

            if (note.Length > 80)
            {
                note = note.Substring(0, 80);
            }

            return note;
        }

        private string NormalizeBekoNote(string note)
        {
            if (string.IsNullOrEmpty(note))
            {
                return string.Empty;
            }

            note = note.Replace('\r', ' ').Replace('\n', ' ');

            // Turkish chars -> ASCII to avoid device parsing issues
            note = note.Replace('Ç', 'C').Replace('ç', 'c')
                       .Replace('Ğ', 'G').Replace('ğ', 'g')
                       .Replace('İ', 'I').Replace('ı', 'i')
                       .Replace('Ö', 'O').Replace('ö', 'o')
                       .Replace('Ş', 'S').Replace('ş', 's')
                       .Replace('Ü', 'U').Replace('ü', 'u');

            var sb = new StringBuilder(note.Length);
            for (int i = 0; i < note.Length; i++)
            {
                char c = note[i];
                if (c >= 32 && c <= 126)
                {
                    sb.Append(c);
                }
                else
                {
                    sb.Append(' ');
                }
            }

            return sb.ToString().Trim();
        }

        private List<BekoSaleItemData> BuildBekoSaleItemsFromManualList()
        {
            var items = new List<BekoSaleItemData>();

            foreach (ListViewItem item in lstfatura.Items)
            {
                decimal price = Convert.ToDecimal(item.SubItems[2].Text);
                if (price <= 0)
                {
                    continue;
                }

                decimal vatRate = NormalizeVatRate(ParseVatFromManualItem(item));
                if (vatRate <= 0)
                {
                    vatRate = NormalizeVatRate(GetVatRateFromFaturaTip(item.SubItems[1].Text));
                }

                // Departman ID'sini listeden al (SubItems[0]), yoksa fallback kullan
                int departmentId = 1;
                if (item.SubItems.Count > 0 && !string.IsNullOrEmpty(item.SubItems[0].Text))
                {
                    if (int.TryParse(item.SubItems[0].Text, out int deptId))
                    {
                        departmentId = deptId;
                    }
                    else
                    {
                        departmentId = GetDepartmentIdFromFaturaTip(item.SubItems[1].Text);
                    }
                }
                else
                {
                    departmentId = GetDepartmentIdFromFaturaTip(item.SubItems[1].Text);
                }
                vatRate = FormatVatForBeko(vatRate);

                items.Add(new BekoSaleItemData
                {
                    Name = item.SubItems[1].Text,
                    Price = price,
                    VatRate = vatRate,
                    Quantity = 1,
                    PluNo = null,
                    SectionNo = departmentId
                });
            }

            return items;
        }

        private List<BekoSaleItemData> BuildBekoSaleItemsFromAdisyon()
        {
            var items = new List<BekoSaleItemData>();

            bool closeAfter = sqlCon.State == ConnectionState.Closed;
            if (closeAfter)
            {
                sqlCon.Open();
            }

            try
            {
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT
                        -- Parçalı ödeme yapılmışsa, sadece kalan tutarı hesapla (Hugin mantığı)
                        CASE 
                            WHEN sip_temp_tbl.sip_temp_bolunen < sip_temp_tbl.sip_temp_miktar 
                            THEN (sip_temp_tbl.sip_temp_tutar / NULLIF(sip_temp_tbl.sip_temp_miktar, 0)) * (sip_temp_tbl.sip_temp_miktar - sip_temp_tbl.sip_temp_bolunen)
                            ELSE sip_temp_tbl.sip_temp_tutar
                        END AS tutar,
                        sip_temp_tbl.sip_temp_miktar AS miktar,
                        stk_krt_tbl.stk_krt_ad AS urun_ad,
                        stk_krt_tbl.stk_krt_fatura_tip AS fatura_tip,
                        stk_krt_tbl.stk_krt_plu_tanim AS plu_tanim,
                        ISNULL(y.YazarkasaTipDepId, 1) AS DepartmanId,
                        ISNULL(y.YazarkasaTipkdv, 0) AS YazarkasaTipKdv
                    FROM sip_temp_tbl
                    INNER JOIN stk_krt_tbl ON sip_temp_tbl.sip_temp_stk_krt_id = stk_krt_tbl.stk_krt_id
                    LEFT JOIN YazarkasaTip y ON stk_krt_tbl.stk_krt_fatura_tip = y.YazarkasaTipAciklama
                    WHERE sip_temp_tbl.sip_temp_adisyon_no = @adisyon
                      AND sip_temp_tbl.sip_temp_alt_tip='0'
                      AND sip_temp_tbl.sip_temp_alt_adisyon='0'
                      AND sip_temp_tbl.sip_temp_bolunen_adisyon='0'
                      AND sip_temp_tbl.sip_temp_bolunen < sip_temp_tbl.sip_temp_miktar
                    ORDER BY sip_temp_tbl.sip_temp_id DESC", sqlCon))
                {
                    cmd.Parameters.AddWithValue("@adisyon", frmAnaForm.adisyonNo);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // SQL sorgusu zaten kalan tutarı hesaplıyor (Hugin mantığı)
                            // İndirimi ürün tutarlarından düşme, direkt indirim olarak gönderilecek
                            decimal tutar = Convert.ToDecimal(reader["tutar"]);

                            if (tutar <= 0)
                            {
                                continue;
                            }

                            string faturaTipi = reader["fatura_tip"].ToString();
                            string urunAd = reader["urun_ad"].ToString();
                            int? pluNo = ShouldSendBekoPlu() ? ParsePlu(reader["plu_tanim"]) : null;
                            
                            // Departman ID'sini veritabanından al, yoksa fallback kullan
                            int departmentId = 1;
                            if (reader["DepartmanId"] != null && reader["DepartmanId"] != DBNull.Value)
                            {
                                departmentId = Convert.ToInt32(reader["DepartmanId"]);
                            }
                            else
                            {
                                departmentId = GetDepartmentIdFromFaturaTip(faturaTipi);
                            }
                            
                            // KDV oranını YazarkasaTip tablosundan al
                            // YazarkasaTipkdv cihazın beklediği formatta olmalı (departman bazlı: binde, PLU bazlı: yüzde)
                            decimal vatRate = -1m; // -1 = henüz atanmadı, 0 = 0 KDV (geçerli değer)
                            if (reader["YazarkasaTipKdv"] != null && reader["YazarkasaTipKdv"] != DBNull.Value)
                            {
                                decimal yazarkasaKdv = Convert.ToDecimal(reader["YazarkasaTipKdv"]);
                                // 0 KDV geçerli bir değer, sadece null veya negatif değerler için fallback kullan
                                if (yazarkasaKdv >= 0)
                                {
                                    // Departman bazlı gönderimde cihaz binde format bekliyor (1000, 2000)
                                    // PLU bazlı gönderimde yüzde format bekliyor (10, 20)
                                    if (!ShouldSendBekoPlu())
                                    {
                                        // Departman bazlı: YazarkasaTipkdv binde formatında olmalı
                                        // Eğer yüzde formatındaysa (10, 20) binde'ye çevir (1000, 2000)
                                        // 0 KDV = 0 binde olarak kalır
                                        if (yazarkasaKdv > 0 && yazarkasaKdv < 100)
                                        {
                                            vatRate = yazarkasaKdv * 100m;
                                        }
                                        else
                                        {
                                            vatRate = yazarkasaKdv; // 0 veya binde formatında
                                        }
                                    }
                                    else
                                    {
                                        // PLU bazlı: YazarkasaTipkdv yüzde formatında olmalı
                                        // Eğer binde formatındaysa (1000, 2000) yüzde'ye çevir (10, 20)
                                        // 0 KDV = 0 yüzde olarak kalır
                                        if (yazarkasaKdv >= 100)
                                        {
                                            vatRate = yazarkasaKdv / 100m;
                                        }
                                        else
                                        {
                                            vatRate = NormalizeVatRate(yazarkasaKdv); // 0 veya yüzde formatında
                                        }
                                    }
                                }
                            }
                            
                            // YazarkasaTip'te KDV yoksa (null veya -1), fatura tipine göre fallback kullan
                            if (vatRate < 0)
                            {
                                decimal fallbackRate = NormalizeVatRate(GetVatRateFromFaturaTip(faturaTipi));
                                vatRate = FormatVatForBeko(fallbackRate);
                            }
                            else
                            {
                                // YazarkasaTipkdv'den alınan değer (0 dahil) direkt kullan, sadece formatla
                                if (!ShouldSendBekoPlu() && vatRate > 0 && vatRate < 100)
                                {
                                    // Departman bazlı ve yüzde formatında ise binde'ye çevir
                                    vatRate = vatRate * 100m;
                                }
                            }

                            string itemName = ShouldSendBekoPlu()
                                ? (string.IsNullOrWhiteSpace(urunAd) ? faturaTipi : urunAd)
                                : faturaTipi;

                            items.Add(new BekoSaleItemData
                            {
                                Name = itemName,
                                Price = tutar, // Kalan tutar (Hugin mantığı)
                                VatRate = vatRate,
                                Quantity = 1, // Miktar önemli değil, sadece tutar önemli
                                PluNo = pluNo,
                                SectionNo = departmentId
                            });
                        }
                    }
                }
            }
            finally
            {
                if (closeAfter && sqlCon.State == ConnectionState.Open)
                {
                    sqlCon.Close();
                }
            }

            return items;
        }

        private int? ParsePlu(object value)
        {
            if (value == null)
            {
                return null;
            }

            string text = value.ToString().Trim();
            if (string.IsNullOrEmpty(text))
            {
                return null;
            }

            int plu;
            if (int.TryParse(text, out plu))
            {
                return plu;
            }

            return null;
        }

        private decimal ParseVatFromReader(SqlDataReader reader)
        {
            try
            {
                if (reader == null || reader.IsDBNull(reader.GetOrdinal("kdv_oran")))
                {
                    return 0m;
                }

                return Convert.ToDecimal(reader["kdv_oran"]);
            }
            catch
            {
                return 0m;
            }
        }

        private decimal ParseVatFromManualItem(ListViewItem item)
        {
            try
            {
                if (item == null || item.SubItems.Count <= 4)
                {
                    return 0m;
                }

                return Convert.ToDecimal(item.SubItems[4].Text);
            }
            catch
            {
                return 0m;
            }
        }

        private decimal NormalizeVatRate(decimal rate)
        {
            if (rate <= 0)
            {
                return 0m;
            }

            decimal normalized = rate;
            if (rate > 0 && rate < 1m)
            {
                normalized = rate * 100m;
            }

            return Math.Round(normalized, 0, MidpointRounding.AwayFromZero);
        }

        private decimal FormatVatForBeko(decimal rate)
        {
            if (rate <= 0)
            {
                return 0m;
            }

            // PLU'suz (departman) gönderimde cihaz binde format bekliyor (10% -> 1000)
            if (!ShouldSendBekoPlu())
            {
                return rate * 100m;
            }

            return rate;
        }

        private List<BekoSaleItemData> GroupBekoItemsIfNeeded(List<BekoSaleItemData> items)
        {
            if (items == null || items.Count == 0 || ShouldSendBekoPlu())
            {
                return items;
            }

            var grouped = new Dictionary<string, BekoSaleItemData>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in items)
            {
                if (item == null)
                {
                    continue;
                }

                string key = (item.Name ?? string.Empty) + "|" + item.VatRate.ToString() + "|" + item.SectionNo.ToString();
                if (!grouped.TryGetValue(key, out BekoSaleItemData existing))
                {
                    grouped[key] = new BekoSaleItemData
                    {
                        Name = item.Name,
                        VatRate = item.VatRate,
                        Quantity = 1,
                        Price = item.Price,
                        PluNo = null,
                        SectionNo = item.SectionNo
                    };
                }
                else
                {
                    existing.Price += item.Price;
                }
            }

            return new List<BekoSaleItemData>(grouped.Values);
        }

        private int GetDepartmentIdFromFaturaTip(string faturaTipi)
        {
            if (string.IsNullOrEmpty(faturaTipi))
                return 1;

            string tip = faturaTipi.ToUpperInvariant();

            if (tip.Contains("YEMEK"))
                return 1;
            if (tip.Contains("ALKOLSUZ"))
                return 2;
            if (tip.Contains("ALKOLLÜ") || tip.Contains("ALKOLLU"))
                return 3;
            if (tip.Contains("NARGİLE") || tip.Contains("NARGILE"))
                return 4;

            return 1;
        }

        private decimal GetVatRateFromFaturaTip(string faturaTipi)
        {
            if (string.IsNullOrEmpty(faturaTipi))
                return 10m;

            string tip = faturaTipi.ToUpperInvariant();

            if (tip.Contains("ALKOLLÜ") || tip.Contains("ALKOLLU") || tip.Contains("NARGİLE") || tip.Contains("NARGILE"))
                return 20m;

            return 10m;
        }

        private decimal GetVatRateFromDepartment(int departmentId)
        {
            switch (departmentId)
            {
                case 3:
                case 4:
                    return 20m;
                default:
                    return 10m;
            }
        }

        public class BekoSaleItemData
        {
            public string Name { get; set; } = string.Empty;
            public int? PluNo { get; set; }
            public decimal Price { get; set; }
            public decimal VatRate { get; set; }
            public int Quantity { get; set; }
            public int SectionNo { get; set; } = 1;
        }

        public class BekoPaymentData
        {
            public string PaymentType { get; set; } = "Cash";
            public decimal Amount { get; set; }
        }


        private string FixTurkishUpperCase(string text)
        {
            // stack current culture
            System.Globalization.CultureInfo currentCulture = System.Threading.Thread.CurrentThread.CurrentCulture;

            // Set Turkey culture
            System.Globalization.CultureInfo turkey = new System.Globalization.CultureInfo("tr-TR");
            System.Threading.Thread.CurrentThread.CurrentCulture = turkey;

            string cultured = text.ToUpper();

            // Pop old culture
            System.Threading.Thread.CurrentThread.CurrentCulture = currentCulture;

            return cultured;
        }


       






        private void ParcaliOdemeYazarkasayaGonder(decimal tutar, int odemeTip)
        {
            try
            {
                // Beko için özel işlem - sadece POS'a gönder, adisyon çıkarma işlemi ayrı yapılacak
                if (frmAnaForm.yazarkasavarmi == "3")
                {
                    // Yazarkasa POS: yalnız nakit veya kredi (Hugin ile aynı)
                    if (odemeTip == 1 || odemeTip == 2)
                        ParcaliOdemeBekoyaGonder(tutar, odemeTip);
                    return;
                }

                // Yemek çeki yazarkasa POS'a gönderilmez
                if (odemeTip == 3)
                {
                    IBridge logBridge = bridge ?? frmAnaForm.bridge;
                    if (logBridge != null)
                        logBridge.Log("Parçalı ödeme: yemek çeki — yazarkasa POS ödemesi gönderilmez.");
                    return;
                }

                // Bridge kontrolü - önce static bridge, sonra frmAnaForm.bridge
                IBridge currentBridge = bridge;
                if (currentBridge == null)
                {
                    currentBridge = frmAnaForm.bridge;
                }

                if (frmAnaForm.yazarkasavarmi != "1" && frmAnaForm.yazarkasavarmi != "2" && frmAnaForm.yazarkasavarmi != "3")
                {
                    if (currentBridge != null)
                        currentBridge.Log("Parçalı ödeme: Yazarkasa yok (yazarkasavarmi=" + frmAnaForm.yazarkasavarmi + ")");
                    return;
                }

                if (currentBridge == null)
                {
                    MessageBox.Show("Yazarkasa bağlantısı bulunamadı!", "HATA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (currentBridge != null)
                    currentBridge.Log("Parçalı ödeme başlatılıyor - Tutar: " + tutar.ToString() + ", Tip: " + odemeTip.ToString());

                // Önce yazarkasa başlığını gönder
                CPResponse headerResponse = new CPResponse(currentBridge.Printer.PrintDocumentHeader());
                if (headerResponse.ErrorCode != 0)
                {
                    currentBridge.Log("Yazarkasa başlığı gönderilemedi: " + headerResponse.ErrorMessage);
                    return;
                }

                currentBridge.Log("Yazarkasa başlığı gönderildi");

                // Seçilen ürünlerin departman bilgilerini al ve departman bazında gönder
                if (!string.IsNullOrEmpty(frmAnaForm.parcaliOdemeUrunBilgileri))
                {
                    // parcaliOdemeUrunBilgileri formatı: sip_temp_id|tutar|fatura_tip;sip_temp_id|tutar|fatura_tip;...
                    currentBridge.Log("Parçalı ödeme ürün bilgileri: " + frmAnaForm.parcaliOdemeUrunBilgileri);
                    
                    // Ürün bilgilerini parse et ve departman bazında grupla
                    Dictionary<string, decimal> departmanTutarlari = new Dictionary<string, decimal>();
                    Dictionary<string, string> departmanTipleri = new Dictionary<string, string>();
                    
                    string[] urunBilgileri = frmAnaForm.parcaliOdemeUrunBilgileri.Split(';');
                    foreach (string urunBilgi in urunBilgileri)
                    {
                        if (string.IsNullOrEmpty(urunBilgi))
                            continue;
                            
                        string[] parcalar = urunBilgi.Split('|');
                        if (parcalar.Length < 3)
                            continue;
                            
                        string sipTempId = parcalar[0];
                        decimal urunTutar = Convert.ToDecimal(parcalar[1].Replace(".", ","));
                        string faturaTip = parcalar[2];
                        
                        // Departman ID'sini al
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCmd.CommandText = "SELECT ISNULL(y.YazarkasaTipDepId, 1) as DepartmanId " +
                            "FROM YazarkasaTip y " +
                            "WHERE y.YazarkasaTipAciklama = @faturaTip";
                        sqlCmd.Parameters.Clear();
                        sqlCmd.Parameters.Add("@faturaTip", SqlDbType.VarChar).Value = faturaTip;
                        object deptIdObj = sqlCmd.ExecuteScalar();
                        sqlCon.Close();
                        
                        int deptId = deptIdObj != null ? Convert.ToInt32(deptIdObj) : 1;
                        string deptKey = deptId.ToString() + "|" + faturaTip;
                        
                        if (departmanTutarlari.ContainsKey(deptKey))
                        {
                            departmanTutarlari[deptKey] += urunTutar;
                        }
                        else
                        {
                            departmanTutarlari[deptKey] = urunTutar;
                            departmanTipleri[deptKey] = faturaTip;
                        }
                    }
                    
                    // Departmanları gönder
                    int weighable = 1;
                    bool deptGonderildi = false;
                    foreach (var kvp in departmanTutarlari)
                    {
                        string[] deptParcalar = kvp.Key.Split('|');
                        int deptId = Convert.ToInt32(deptParcalar[0]);
                        string faturaTip = departmanTipleri[kvp.Key];
                        decimal deptTutar = kvp.Value;
                        
                        currentBridge.Log("Departman gönderiliyor - ID: " + deptId + ", Tutar: " + deptTutar + ", Tip: " + faturaTip);
                        CPResponse deptResponse = new CPResponse(currentBridge.Printer.PrintDepartment(deptId, 1, deptTutar, faturaTip, weighable));
                        if (deptResponse.ErrorCode == 0)
                        {
                            currentBridge.Log(String.Format(FormMessage.SUBTOTAL.PadRight(12, ' ') + ":{0}", deptResponse.GetNextParam()));
                            deptGonderildi = true;
                        }
                        else
                        {
                            currentBridge.Log("Departman gönderilemedi: " + deptResponse.ErrorMessage);
                            return; // Hata durumunda işlemi durdur
                        }
                    }
                    
                    if (!deptGonderildi)
                    {
                        currentBridge.Log("Hiçbir departman gönderilemedi!");
                        return;
                    }
                }
                else if (!string.IsNullOrEmpty(frmAnaForm.parcaliOdemeUrunIdleri))
                {
                    // Eski yöntem (geriye dönük uyumluluk)
                    currentBridge.Log("Parçalı ödeme ürün ID'leri: " + frmAnaForm.parcaliOdemeUrunIdleri);
                    // Genel departman gönder
                    int weighable = 1;
                    CPResponse deptResponse = new CPResponse(currentBridge.Printer.PrintDepartment(1, 1, tutar, "PARÇALI ÖDEME", weighable));
                    if (deptResponse.ErrorCode != 0)
                    {
                        currentBridge.Log("Parçalı ödeme departmanı gönderilemedi: " + deptResponse.ErrorMessage);
                        return;
                    }
                }
                else
                {
                    // Eğer ürün ID'leri yoksa, genel departman gönder
                    currentBridge.Log("Ürün ID'leri boş, genel departman gönderiliyor");
                    int weighable = 1;
                    CPResponse deptResponse = new CPResponse(currentBridge.Printer.PrintDepartment(1, 1, tutar, "PARÇALI ÖDEME", weighable));
                    if (deptResponse.ErrorCode != 0)
                    {
                        currentBridge.Log("Parçalı ödeme departmanı gönderilemedi: " + deptResponse.ErrorMessage);
                        return;
                    }
                }

                // Ödeme gönderimi
                currentBridge.Log("Ödeme tipi kontrol ediliyor: " + odemeTip.ToString());
                CPResponse response = null;

                if (odemeTip == 1) // nakit
                {
                    currentBridge.Log("Nakit ödeme gönderiliyor: " + tutar.ToString());
                    response = new CPResponse(currentBridge.Printer.PrintPayment(0, -1, tutar));
                    if (response.ErrorCode == 0)
                    {
                        currentBridge.Log(String.Format(FormMessage.SUBTOTAL.PadRight(12, ' ') + ":{0}", response.GetNextParam()));
                        currentBridge.Log(String.Format(FormMessage.PAID_TOTAL.PadRight(12, ' ') + ":{0}", response.GetNextParam()));

                        // Son eklenen ödeme kaydını bul ve odeme_fis_kesildi = 1 yap
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCmd.CommandText = "UPDATE odeme_tbl SET odeme_fis_kesildi = 1 " +
                            "WHERE odeme_id = (SELECT MAX(odeme_id) FROM odeme_tbl WHERE odeme_adisyon_no = @adisyon AND odeme_tutar = @tutar AND odeme_tip = @tip AND (odeme_fis_kesildi = 0 OR odeme_fis_kesildi IS NULL)) " +
                            "AND odeme_adisyon_no = @adisyon";
                        sqlCmd.Parameters.Clear();
                        sqlCmd.Parameters.Add("@adisyon", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCmd.Parameters.Add("@tutar", SqlDbType.VarChar).Value = tutar.ToString().Replace(",", ".");
                        sqlCmd.Parameters.Add("@tip", SqlDbType.VarChar).Value = odemeTip.ToString();
                        sqlCmd.ExecuteNonQuery();
                        sqlCon.Close();

                        // Yazarkasayı kapat
                        kasakapat();
                        currentBridge.Log("Parçalı ödeme (nakit) başarıyla tamamlandı");
                    }
                    else
                    {
                        currentBridge.Log("Parçalı ödeme (nakit) gönderilemedi: " + response.ErrorMessage);
                        MessageBox.Show("Nakit ödeme yazarkasaya gönderilemedi: " + response.ErrorMessage, "HATA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else if (odemeTip == 2) // kredi kartı
                {
                    currentBridge.Log("Kredi kartı ödeme gönderiliyor: " + tutar.ToString());
                    response = new CPResponse(currentBridge.Printer.GetEFTAuthorisation(tutar, 1, ""));
                    if (response.ErrorCode == 0)
                    {
                        string totalAmount = response.GetNextParam();
                        string provisionCode = response.GetNextParam();
                        string paidAmount = response.GetNextParam();
                        string installmentCount = response.GetNextParam();
                        string acquirerId = response.GetNextParam();
                        string bin = response.GetNextParam();
                        string issuerId = response.GetNextParam();
                        string subOprtType = response.GetNextParam();
                        string batch = response.GetNextParam();
                        string stan = response.GetNextParam();
                        string totalPaidAmount = response.GetNextParam();

                        currentBridge.Log(String.Format("Alt İşlem Tipi :{0}", subOprtType));

                        // Son eklenen ödeme kaydını bul ve odeme_fis_kesildi = 1 yap
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCmd.CommandText = "UPDATE odeme_tbl SET odeme_fis_kesildi = 1 " +
                            "WHERE odeme_id = (SELECT MAX(odeme_id) FROM odeme_tbl WHERE odeme_adisyon_no = @adisyon AND odeme_tutar = @tutar AND odeme_tip = @tip AND (odeme_fis_kesildi = 0 OR odeme_fis_kesildi IS NULL)) " +
                            "AND odeme_adisyon_no = @adisyon";
                        sqlCmd.Parameters.Clear();
                        sqlCmd.Parameters.Add("@adisyon", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCmd.Parameters.Add("@tutar", SqlDbType.VarChar).Value = tutar.ToString().Replace(",", ".");
                        sqlCmd.Parameters.Add("@tip", SqlDbType.VarChar).Value = odemeTip.ToString();
                        sqlCmd.ExecuteNonQuery();
                        sqlCon.Close();

                        // Yazarkasayı kapat
                        kasakapat();
                        currentBridge.Log("Parçalı ödeme (kredi kartı) başarıyla tamamlandı");
                    }
                    else
                    {
                        currentBridge.Log("Parçalı ödeme (kredi kartı) gönderilemedi: " + response.ErrorMessage);
                        MessageBox.Show("Kredi kartı ödemesi yazarkasaya gönderilemedi: " + response.ErrorMessage, "HATA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    currentBridge.Log("Bilinmeyen ödeme tipi: " + odemeTip.ToString() + " - Ödeme gönderilmedi!");
                    MessageBox.Show("Bilinmeyen ödeme tipi: " + odemeTip.ToString(), "HATA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (System.Exception ex)
            {
                IBridge currentBridge = bridge ?? frmAnaForm.bridge;
                if (currentBridge != null)
                {
                    currentBridge.Log("Parçalı ödeme yazarkasaya gönderilirken hata: " + ex.Message);
                }
                MessageBox.Show("Parçalı ödeme yazarkasaya gönderilirken hata: " + ex.Message, "HATA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ParcaliOdemeBekoyaGonder(decimal tutar, int odemeTip)
        {
            try
            {
                if (odemeTip != 1 && odemeTip != 2)
                    return true;

                var items = new List<BekoSaleItemData>();
                
                // Seçilen ürünlerin departman bilgilerini al ve departman bazında grupla
                if (!string.IsNullOrEmpty(frmAnaForm.parcaliOdemeUrunBilgileri))
                {
                    // parcaliOdemeUrunBilgileri formatı: sip_temp_id|tutar|fatura_tip;sip_temp_id|tutar|fatura_tip;...
                    Dictionary<string, decimal> departmanTutarlari = new Dictionary<string, decimal>();
                    Dictionary<string, int> departmanIdleri = new Dictionary<string, int>();
                    Dictionary<string, decimal> departmanKdvleri = new Dictionary<string, decimal>();
                    Dictionary<string, string> departmanTipleri = new Dictionary<string, string>();
                    
                    string[] urunBilgileri = frmAnaForm.parcaliOdemeUrunBilgileri.Split(';');
                    foreach (string urunBilgi in urunBilgileri)
                    {
                        if (string.IsNullOrEmpty(urunBilgi))
                            continue;
                            
                        string[] parcalar = urunBilgi.Split('|');
                        if (parcalar.Length < 3)
                            continue;
                            
                        string sipTempId = parcalar[0];
                        decimal urunTutar = Convert.ToDecimal(parcalar[1].Replace(".", ","));
                        string faturaTip = parcalar[2];
                        
                        // Departman ID ve KDV'sini al
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCmd.CommandText = "SELECT ISNULL(y.YazarkasaTipDepId, 1) as DepartmanId, " +
                            "ISNULL(y.YazarkasaTipkdv, 0) as YazarkasaTipKdv " +
                            "FROM YazarkasaTip y " +
                            "WHERE y.YazarkasaTipAciklama = @faturaTip";
                        sqlCmd.Parameters.Clear();
                        sqlCmd.Parameters.Add("@faturaTip", SqlDbType.VarChar).Value = faturaTip;
                        SqlDataReader dr = sqlCmd.ExecuteReader();
                        
                        int deptId = 1;
                        decimal kdvOran = 0m;
                        if (dr.Read())
                        {
                            if (dr["DepartmanId"] != null && dr["DepartmanId"] != DBNull.Value)
                            {
                                deptId = Convert.ToInt32(dr["DepartmanId"]);
                            }
                            if (dr["YazarkasaTipKdv"] != null && dr["YazarkasaTipKdv"] != DBNull.Value)
                            {
                                decimal yazarkasaKdv = Convert.ToDecimal(dr["YazarkasaTipKdv"]);
                                if (yazarkasaKdv >= 0)
                                {
                                    if (yazarkasaKdv >= 100)
                                    {
                                        kdvOran = yazarkasaKdv / 100m;
                                    }
                                    else
                                    {
                                        kdvOran = NormalizeVatRate(yazarkasaKdv);
                                    }
                                }
                            }
                        }
                        dr.Close();
                        sqlCon.Close();
                        
                        // KDV yoksa fallback (ama 0 KDV geçerli bir değer, sadece null/negatif için fallback)
                        if (kdvOran < 0)
                        {
                            kdvOran = NormalizeVatRate(GetVatRateFromFaturaTip(faturaTip));
                        }
                        
                        // Departman bazında grupla
                        string deptKey = deptId.ToString();
                        if (departmanTutarlari.ContainsKey(deptKey))
                        {
                            departmanTutarlari[deptKey] += urunTutar;
                        }
                        else
                        {
                            departmanTutarlari[deptKey] = urunTutar;
                            departmanIdleri[deptKey] = deptId;
                            departmanKdvleri[deptKey] = kdvOran;
                            departmanTipleri[deptKey] = faturaTip;
                        }
                    }
                    
                    // Departman bazında item'lar oluştur
                    foreach (var kvp in departmanTutarlari)
                    {
                        int deptId = departmanIdleri[kvp.Key];
                        decimal deptTutar = kvp.Value;
                        decimal deptKdv = departmanKdvleri[kvp.Key];
                        string faturaTip = departmanTipleri[kvp.Key];
                        
                        // FormatVatForBeko ile formatla (departman bazlı gönderimde binde format)
                        // 0 KDV geçerli bir değer, 0 olarak gönder (FormatVatForBeko 0'ı 0 olarak bırakır)
                        decimal formattedKdv = FormatVatForBeko(deptKdv);
                        
                        items.Add(new BekoSaleItemData
                        {
                            Name = faturaTip, // Fatura tipini ürün adı olarak kullan
                            Price = deptTutar,
                            VatRate = formattedKdv,
                            Quantity = 1,
                            PluNo = null,
                            SectionNo = deptId
                        });
                    }
                }
                else
                {
                    // Ürün bilgisi yoksa genel item
                    items.Add(new BekoSaleItemData
                    {
                        Name = "PARÇALI ÖDEME",
                        Price = tutar,
                        VatRate = FormatVatForBeko(10m), // Varsayılan %10
                        Quantity = 1,
                        PluNo = null,
                        SectionNo = 1
                    });
                }
                
                // Ödeme bilgilerini oluştur
                var payments = new List<BekoPaymentData>();
                if (odemeTip == 1) // Nakit
                {
                    payments.Add(new BekoPaymentData { PaymentType = "Cash", Amount = tutar });
                }
                else if (odemeTip == 2) // Kredi Kartı
                {
                    payments.Add(new BekoPaymentData { PaymentType = "CreditCard", Amount = tutar });
                }
                
                // Item'ların toplam tutarını hesapla (parçalı ödemede indirim yok)
                decimal itemsTotal = 0m;
                foreach (var item in items)
                {
                    itemsTotal += item.Price * (item.Quantity <= 0 ? 1 : item.Quantity);
                }
                
                // Beko POS'a gönder (parçalı ödemede indirim yok, bu yüzden 0 gönderiyoruz)
                bool success = SendBekoSale(items, payments, itemsTotal, 0m);
                if (success)
                {
                    // Başarılı ise fiş kesildi olarak işaretle
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCmd.CommandText = "UPDATE odeme_tbl SET odeme_fis_kesildi = 1 " +
                        "WHERE odeme_id = (SELECT MAX(odeme_id) FROM odeme_tbl " +
                        "WHERE odeme_adisyon_no = @adisyon AND odeme_tutar = @tutar AND odeme_tip = @tip " +
                        "AND (odeme_fis_kesildi = 0 OR odeme_fis_kesildi IS NULL))";
                    sqlCmd.Parameters.Clear();
                    sqlCmd.Parameters.Add("@adisyon", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    sqlCmd.Parameters.Add("@tutar", SqlDbType.Decimal).Value = tutar;
                    sqlCmd.Parameters.Add("@tip", SqlDbType.VarChar).Value = odemeTip.ToString();
                    sqlCmd.ExecuteNonQuery();
                    sqlCon.Close();
                }
                
                return success;
            }
            catch (Exception ex)
            {
                sqlCon.Close();
                MessageBox.Show("Parçalı ödeme Beko POS'a gönderilirken hata: " + ex.Message, "HATA", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public void bitiryazarkasa()
        {
            try
            {
                int index = -1;
                CPResponse response = null;

                //PAYMENT TYPE
                int paymentType = Convert.ToInt32(SecilenOdemeTip)-1;


                //PAYMENT AMOUNT
                decimal amount = Convert.ToDecimal(txtAdisyonTutar.Text);



                for (int i = 0; i < listOdeme.Items.Count; i++)
                {
                    // Sadece fiş kesilmemiş ödemeleri gönder (odeme_fis_kesildi = 0 veya NULL)
                    string odemeId = listOdeme.Items[i].SubItems[0].Text;
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCmd.CommandText = "SELECT odeme_fis_kesildi FROM odeme_tbl WHERE odeme_id = @odemeId";
                    sqlCmd.Parameters.Clear();
                    sqlCmd.Parameters.Add("@odemeId", SqlDbType.VarChar).Value = odemeId;
                    object fisKesildiObj = sqlCmd.ExecuteScalar();
                    sqlCon.Close();

                    bool fisKesildi = false;
                    if (fisKesildiObj != null && fisKesildiObj != DBNull.Value)
                    {
                        fisKesildi = Convert.ToBoolean(fisKesildiObj);
                    }

                    // Eğer fiş kesilmişse bu ödemeyi atla
                    if (fisKesildi)
                    {
                        continue;
                    }

                    amount= Convert.ToDecimal(listOdeme.Items[i].SubItems[3].Text);


                    paymentType = Convert.ToInt32(listOdeme.Items[i].SubItems[1].Text);

                    if (paymentType == 2)//kredi kartı ise
                    {
                      

                         response = new CPResponse(bridge.Printer.GetEFTAuthorisation(amount, 1, ""));

                        if (response.ErrorCode == 0)
                        {
                            string totalAmount = response.GetNextParam();
                            string provisionCode = response.GetNextParam();
                            string paidAmount = response.GetNextParam();
                            string installmentCount = response.GetNextParam();
                            string acquirerId = response.GetNextParam();
                            string bin = response.GetNextParam();
                            string issuerId = response.GetNextParam();
                            string subOprtType = response.GetNextParam();
                            string batch = response.GetNextParam();
                            string stan = response.GetNextParam();
                            string totalPaidAmount = response.GetNextParam();

                          
                            bridge.Log(String.Format("Alt İşlem Tipi :{0}", subOprtType));

                            // odeme_fis_kesildi = 1 yap
                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCmd.CommandText = "UPDATE odeme_tbl SET odeme_fis_kesildi = 1 WHERE odeme_id = @odemeId";
                            sqlCmd.Parameters.Clear();
                            sqlCmd.Parameters.Add("@odemeId", SqlDbType.VarChar).Value = odemeId;
                            sqlCmd.ExecuteNonQuery();
                            sqlCon.Close();
                          
                            #region sip_detay_tbl TABLOSUNDA UPDATE (masa durum,kapanış tarih,indirim tutar)
                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCmd.CommandText = "UPDATE sip_detay_tbl SET sip_detay_kapanis_tarih=@1, " +
                                "sip_detay_masa_durum= @2,sip_detay_indirim_tutar=@5 " +
                                "WHERE sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
                            sqlCmd.Parameters.Clear();
                            sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            sqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
                            sqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCmd.Parameters.Add("@5", SqlDbType.VarChar).Value = (txtIndirimTutar.Text).Replace(",", "");
                            if (sqlCmd.ExecuteNonQuery() < 1)
                            {
                                sqlCon.Close();
                            }
                            else
                            {
                                sqlCon.Close();
                            }
                            #endregion
                            hesapKapatildi = true;
                          


                        }
                        else
                        {
                            fisiptal();
                        }




                    }
                    if (paymentType == 1)// nakit ise 
                    {

                        

                        response = new CPResponse(bridge.Printer.PrintPayment(0, -1, amount));
                        if (response.ErrorCode == 0)
                        {
                            bridge.Log(String.Format(FormMessage.SUBTOTAL.PadRight(12, ' ') + ":{0}", response.GetNextParam()));

                            bridge.Log(String.Format(FormMessage.PAID_TOTAL.PadRight(12, ' ') + ":{0}", response.GetNextParam()));

                            // odeme_fis_kesildi = 1 yap
                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCmd.CommandText = "UPDATE odeme_tbl SET odeme_fis_kesildi = 1 WHERE odeme_id = @odemeId";
                            sqlCmd.Parameters.Clear();
                            sqlCmd.Parameters.Add("@odemeId", SqlDbType.VarChar).Value = odemeId;
                            sqlCmd.ExecuteNonQuery();
                            sqlCon.Close();
                        }


                        #region sip_detay_tbl TABLOSUNDA UPDATE (masa durum,kapanış tarih,indirim tutar)
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCmd.CommandText = "UPDATE sip_detay_tbl SET sip_detay_kapanis_tarih=@1, " +
                            "sip_detay_masa_durum= @2,sip_detay_indirim_tutar=@5 " +
                            "WHERE sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
                        sqlCmd.Parameters.Clear();
                        sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        sqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
                        sqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        sqlCmd.Parameters.Add("@5", SqlDbType.VarChar).Value = (txtIndirimTutar.Text).Replace(",", "");
                        if (sqlCmd.ExecuteNonQuery() < 1)
                        {
                            sqlCon.Close();
                        }
                        else
                        {
                            sqlCon.Close();
                        }
                        #endregion
                        hesapKapatildi = true;
                      

                    }
                   


                }


                this.Close();
                // SEND COMMAND

            }
            catch (System.Exception ex)
            {
                bridge.Log(FormMessage.OPERATION_FAILS + ": " + ex.Message);
            }

        }

        private void kasakapat()
        {
            try
            {
                IBridge currentBridge = bridge;
                if (currentBridge == null)
                {
                    currentBridge = frmAnaForm.bridge;
                }
                if (currentBridge == null)
                {
                    return;
                }
                CPResponse response = new CPResponse(currentBridge.Printer.CloseReceipt(false));

                if (response.ErrorCode == 0)
                {
                    bridge.Log(FormMessage.DOCUMENT_ID.PadRight(12, ' ') + ":" + response.GetNextParam());
                }
            }
            catch (Exception ex)
            {
                bridge.Log(FormMessage.OPERATION_FAILS + ": " + ex.Message);
            }
        }

        private bool UpdateSipDetayAfterPayment()
        {
            try
            {
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "UPDATE sip_detay_tbl SET sip_detay_kapanis_tarih=@1, " +
                    "sip_detay_masa_durum= @2,sip_detay_indirim_tutar=@5, sip_detay_yazar_kasa='1' " +
                    "WHERE sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
                sqlCmd.Parameters.Clear();
                sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                sqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
                sqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                sqlCmd.Parameters.Add("@5", SqlDbType.VarChar).Value = (txtIndirimTutar.Text).Replace(",", "");

                bool success = sqlCmd.ExecuteNonQuery() > 0;
                sqlCon.Close();
                return success;
            }
            catch
            {
                sqlCon.Close();
                return false;
            }
        }





        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (SecilenOdemeTip == "0")
            {
                MessageBox.Show("Ödeme tipi seçiniz", "Dikakt");
            }
            else
            {

                if (txtTutar.Text.Length > 0)
                {
                    double islemTutar = Convert.ToDouble(txtTutar.Text) - Convert.ToDouble(txtKalanTutar.Text);

                    if (islemTutar > 0)
                    {
                        MessageBox.Show(Dil.MetinCevir("KALAN_TUTARDAN_BUYUK_DEGER_GIREMEZSINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    else
                    {
                        Ekle(txtTutar.Text);
                        baglanti.SqlSonucu1("select masa_eski_ad from masa_tbl  where masa_id='" + frmAnaForm.aktifMasaId + "'");
                        baglanti.sqlCumlesiYolla("update masa_tbl set masa_ad='" + frmAnaForm.yenimasaad + "' where masa_id='" + frmAnaForm.aktifMasaId + "'");
                
                        MasaKapat(false);
                     
                    }






                }
                else
                {
                    MessageBox.Show(Dil.MetinCevir("TUTAR_GIRMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtTutar.Focus();
                }
            }
        }
        private void TxtTutarKontrol()
        {
            if (txtTutar.Text.Length > 0)
            {
                frmHataMesaji frm = new frmHataMesaji();
                frm.lblsatir1.Text = "Tutar Ekleme Kutucuğunda Girilmiş Durumda Bilgi Bulunmaktadır.";
                frm.lblsatir2.Text = "Devam Ederseniz Girilmiş Olan Bilgi, Seçili Durumdaki İşlem Tipine Eklenecektir.";
                frm.lblsatir3.Text = "Buna rağmen devam etmek İstiyormusunuz?";
                frm.ShowDialog();
            }
            else 
            {
                frmAnaForm.sonuc = "1";
            }
        }
        private void btnHesapKapat_Click(object sender, EventArgs e)
        {
           // this.TopMost = false;
            // Kalan tutar 0 ise ödeme tipi seçmeden kapat
            if (txtKalanTutar.Text == "0" || txtKalanTutar.Text == "0.0" || 
                txtKalanTutar.Text == "0.00" || Convert.ToDouble(txtKalanTutar.Text) <= 0)
            {
                MasaKapat(false);
                return;
            }

            // Mevcut kontrol devam eder
            if (SecilenOdemeTip == "0")
            {
                MessageBox.Show("Ödeme tipi seçiniz", "Dikkat");
                return;
            }

            TxtTutarKontrol();
            if (frmAnaForm.sonuc == "1")
            {
                if (txtKalanTutar.Text.Length > 0)
                {
                    Ekle(txtKalanTutar.Text);
                }
                frmAnaForm.sonuc = "0";
                baglanti.SqlSonucu1("select masa_eski_ad from masa_tbl  where masa_id='" + frmAnaForm.aktifMasaId + "'");
                baglanti.sqlCumlesiYolla("update masa_tbl set masa_ad='" + frmAnaForm.yenimasaad + "' where masa_id='" + frmAnaForm.aktifMasaId + "'");
                MasaKapat(false);

            }
            else
            {

            }





        }

        private void masapasifle()
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "UPDATE masa_tbl SET masa_durum='0' WHERE (masa_id=@1  and masa_gn_kllnc_tnm_id='1')";
            sqlCmd.Parameters.Clear();
            sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.aktifMasaId;
            if (sqlCmd.ExecuteNonQuery() < 1)
            {
                sqlCon.Close();
            }
            else
            {
                sqlCon.Close();
            }
        }
        private void MasaKapat(bool masaKapatButon)
        {
            //masaKapatButon değişkeni eğer true ise; masa kapat butonuna basılmış demektir. false ise basılmamış.
            #region MASA KAPATMA
            if (frmAnaForm.adisyonNo != "0")
            {
                string adisyonKesilmisMi = "0";
                if (islemTip != "1")
                {
                    adisyonKesilmisMi = baglanti.SqlSonucu("select sip_detay_id from sip_detay_tbl " +
                         "where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "' and sip_detay_alt_adisyon='1'");
                }
                if (adisyonKesilmisMi != "")
                {
                    if (txtKalanTutar.Text == "0" || txtKalanTutar.Text == "0.0" || txtKalanTutar.Text == "0.00")
                    {
                        if (frmAnaForm.receteli == false)
                        {
                            baglanti.AktarRecetesiz(frmAnaForm.adisyonNo);
                        }
                        else if (frmAnaForm.receteli == true)
                        {
                            baglanti.AktarReceteli(frmAnaForm.adisyonNo);
                        }


                        if (frmAnaForm.yazarkasavarmi == "1" || frmAnaForm.yazarkasavarmi == "2" || frmAnaForm.yazarkasavarmi == "3")
                        {
                            try
                            {
                                if (frmAnaForm.yazarkasavarmi == "3" && chkfiskes.Checked && HasAnyBekoPosPayment())
                                {
                                    if (!TryProcessBekoSale(checkBox1.Checked))
                                    {
                                        return;
                                    }

                                    // Beko POS başarılı oldu, fiş kesildi olarak işaretle
                                    UpdateBekoOdemeFisKesildi();

                                    if (!UpdateSipDetayAfterPayment())
                                    {
                                        MessageBox.Show("Hesap kapatma güncellemesi yapılamadı.", "HATA",
                                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return;
                                    }

                                    // Masa durumunu pasif yap
                                    masapasifle();

                                    hesapKapatildi = true;
                                    this.Close();
                                    return;
                                }
                            }
                            catch { MessageBox.Show("Beko Bağlantısı yok "); }

                            if (chkfiskes.Checked == false)//yazarklasadan fiş kesme yoksa buradan devam 
                            {
                                #region sip_detay_tbl TABLOSUNDA UPDATE (masa durum,kapanış tarih,indirim tutar)
                                sqlCon.Close();
                                sqlCon.Open();
                                sqlCmd.CommandText = "UPDATE sip_detay_tbl SET sip_detay_kapanis_tarih=@1, " +
                                    "sip_detay_masa_durum= @2,sip_detay_indirim_tutar=@5, sip_detay_yazar_kasa='0' " +
                                    "WHERE sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
                                sqlCmd.Parameters.Clear();
                                sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                sqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
                                sqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                sqlCmd.Parameters.Add("@5", SqlDbType.VarChar).Value = (txtIndirimTutar.Text).Replace(",", "");
                                if (sqlCmd.ExecuteNonQuery() < 1)
                                {
                                    sqlCon.Close();

                              
                                }
                                else
                                {
                                  
                                    sqlCon.Close();
                                    masapasifle();
                                }
                                #endregion
                                hesapKapatildi = true;
                                this.Close();

                            }// burada yazarkassız işlem bitiyor
                            else   ////   yazarkasadan fiş kesilecekse 
                            {
                                #region burada elle manuel fiş kesilecekse
                                // nakşt veya kredi kartı var ise tipitip 0 yap ki yazarkasa keseme işlemie gitsin
                                int tipitip = 1;
                                int paytipi2 = 0;
                                for (int i = 0; i < listOdeme.Items.Count; i++)
                                {


                                    paytipi2 = Convert.ToInt32(listOdeme.Items[i].SubItems[1].Text);


                                    if (paytipi2 == 1)//nakit
                                    {
                                        tipitip = 0;


                                    }
                                    if (paytipi2 == 2)//kredi kartı ise
                                    {
                                        tipitip = 0;


                                    }
                                }



                                if (tipitip == 0) // nakit veya kredi kartı — yazarkasa POS ödemesi / Beko (yemek çeki POS'a gitmez)
                                {
                                    if (frmAnaForm.yazarkasavarmi == "3" && HasAnyBekoPosPayment())
                                    {
                                        if (!TryProcessBekoSale(checkBox1.Checked))
                                        {
                                            return;
                                        }

                                        // Beko POS başarılı oldu, fiş kesildi olarak işaretle
                                        UpdateBekoOdemeFisKesildi();

                                        if (!UpdateSipDetayAfterPayment())
                                        {
                                            MessageBox.Show("Hesap kapatma güncellemesi yapılamadı.", "HATA",
                                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            return;
                                        }

                                        // Masa durumunu pasif yap
                                        masapasifle();

                                        hesapKapatildi = true;
                                        this.Close();
                                    }
                                    else
                                    {
                                        if (checkBox1.Checked) ///manulel giriklen verilerin kesildiği yer
                                        {

                                            if (lstfatura.Items.Count > 0)
                                            {
                                                CPResponse response = new CPResponse(bridge.Printer.PrintDocumentHeader());

                                                if (frmAnaForm.bridge != null)
                                                {

                                                    yazdiryazarkasa();

                                                    bitiryazarkasa();
                                                    kasakapat();


                                                }
                                            }

                                        }
                                        else  ////  buradan sonrası fiş kesme ve yazdırma işlemi buraya bak 
                                        {
                                            CPResponse response = new CPResponse(bridge.Printer.PrintDocumentHeader());

                                            if (frmAnaForm.bridge != null)
                                            {

                                                yazdiryazarkasa2();

                                                bitiryazarkasa();
                                                kasakapat();


                                            }

                                        }
                                    }
                                }

                                else
                                {
                                    #region sip_detay_tbl TABLOSUNDA UPDATE (masa durum,kapanış tarih,indirim tutar)
                                    sqlCon.Close();
                                    sqlCon.Open();
                                    sqlCmd.CommandText = "UPDATE sip_detay_tbl SET sip_detay_kapanis_tarih=@1, " +
                                        "sip_detay_masa_durum= @2,sip_detay_indirim_tutar=@5 , sip_detay_yazar_kasa='1'  " +
                                        "WHERE sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
                                    sqlCmd.Parameters.Clear();
                                    sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                    sqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
                                    sqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                    sqlCmd.Parameters.Add("@5", SqlDbType.VarChar).Value = (txtIndirimTutar.Text).Replace(",", "");
                                    if (sqlCmd.ExecuteNonQuery() < 1)
                                    {
                                        sqlCon.Close();
                                     
                                    }
                                    else
                                    {
                                        masapasifle();
                                        sqlCon.Close();
                                    }
                                    #endregion
                                    hesapKapatildi = true;
                                    this.Close();
                                }
                            }
                            #endregion
                        }

                        else
                        {
                           // fis_kes.fiskes(frmAnaForm.adisyonNo);
                            #region sip_detay_tbl TABLOSUNDA UPDATE (masa durum,kapanış tarih,indirim tutar)
                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCmd.CommandText = "UPDATE sip_detay_tbl SET sip_detay_kapanis_tarih=@1, " +
                                "sip_detay_masa_durum= @2,sip_detay_indirim_tutar=@5 , sip_detay_yazar_kasa='0' " +
                                "WHERE sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
                            sqlCmd.Parameters.Clear();
                            sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            sqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
                            sqlCmd.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            sqlCmd.Parameters.Add("@5", SqlDbType.VarChar).Value = (txtIndirimTutar.Text).Replace(",", "");
                            if (sqlCmd.ExecuteNonQuery() < 1)
                            {
                                sqlCon.Close();
                         

                              
                             }
                            else
                            {
                                masapasifle();
                                sqlCon.Close();
                            }
                            #endregion
                            hesapKapatildi = true;
                            this.Close();

                        }



                        HesapKapatVeJsonSil(frmAnaForm.adisyonNo);
                        


                    }
                    else
                    {
                        if (masaKapatButon == true)
                        {
                            MessageBox.Show(Dil.MetinCevir("HESAP_TAM_KAPATILMAMIS"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }
                    }
                }
                else
                {
                    MessageBox.Show(Dil.MetinCevir("ADISYON_KESILMEMIS_MASA_KAPATILAMAZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("MASA_SECINIZ"), Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
            }
            #endregion
            frmAnaForm.satisBosalt = "1";
        }


        private async void HesapKapatVeJsonSil(string adisyonNo)
        {
            if (sqlCon.State == ConnectionState.Closed)
                sqlCon.Open();

            SqlCommand cmd = new SqlCommand("SELECT YazarKasaCid FROM YazarKasaTanim", sqlCon);
            SqlDataReader dr = cmd.ExecuteReader();

            List<string> log = new List<string>();

            while (dr.Read())
            {
                string cid = dr["YazarKasaCid"].ToString();
                string fileName = cid + "_" + adisyonNo + ".json";

                string sonuc = await SilJsonDosyaAPIAsync(fileName);
                log.Add(fileName + " → " + sonuc);
                
                string saleResultSonuc = await HuginOrderJsonHelper.DeleteSaleResultAsync(cid, adisyonNo);
                log.Add("Sale Result: " + saleResultSonuc);
            }

            dr.Close();

           // MessageBox.Show("JSON Silme Sonuçları:\n\n" + string.Join("\n", log), "Silme Durumu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public async Task<string> SilJsonDosyaAPIAsync(string fileName)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = "https://hugin.bukkasoft.com/hugintps/TPSService/deletejson";
                    string json = JsonConvert.SerializeObject(fileName); // → "FT30030833_123456.json"

                    StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(url, content);
                    string result = await response.Content.ReadAsStringAsync();

                    // Hata çözümleme için detaylı mesaj
                    //MessageBox.Show(
                    //    "İSTEK:\n" + json +
                    //    "\n\nHTTP KODU: " + response.StatusCode +
                    //    "\n\nSUNUCU CEVABI:\n" + result,
                    //    "Silme Yanıtı",
                    //    MessageBoxButtons.OK,
                    //    MessageBoxIcon.Information
                   // );

                    return result;
                }
            }
            catch (Exception ex)
            {
               // MessageBox.Show("İSTİSNA:\n" + ex.Message, "Hata Oluştu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "HATA: " + ex.Message;
            }
        }

        private void btnMasaKapat_Click(object sender, EventArgs e)
        {
          
            frmHizliSatis.hesapmakinasitutar = txtKalanTutar.Text;
            hesapmakinasi frm = new hesapmakinasi();
            frm.ShowDialog();

            txtparaustu.Text = frmHizliSatis.hesapmakinasiaktar;

        }

        private void btnOdenmez_Click(object sender, EventArgs e)
        {
            TxtTutarKontrol();
            if (frmAnaForm.sonuc == "1")
            {
                frmAnaForm.sonuc = "0";
                frmAnaForm.kullaniciIslem = "3";//ÖDENMEZ
                frmKullaniciGiris frm = new frmKullaniciGiris();
                frm.ShowDialog();
                if (frm.DialogResult == DialogResult.OK)
                {
                    frm.TopMost = false;
                    double kalanTutar = Convert.ToDouble(txtKalanTutar.Text);
                    double adisyonTutar = Convert.ToDouble(txtAdisyonTutar.Text);
                    if (kalanTutar == adisyonTutar)
                    {
                        SecilenOdemeTip = "0";
                        SecilenKaynakId = "0";
                        Ekle(txtKalanTutar.Text);
                        MasaKapat(false);
                    }
                    else
                    {
                        MessageBox.Show(Dil.MetinCevir("ADISYON_TUTARI_KALAN_TUTARA_ESIT_OLMALI"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    frmAnaForm.kullaniciIslem = "";//TEKRAR KULLANICI GİRİŞE GİRMESİN!!!
                }
                else
                {

                }


            }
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

        private void btnMusteriSec_Click(object sender, EventArgs e)
        {

//            string con = "server=localhost;user=root;pwd=1234;";
//         //   Server = 176.235.187.2; password = anahtar123absos; user = absos; AllowZeroDateTime = true; port 3308;

//            using (MySqlConnection cn1 = new MySqlConnection(con))
//            {
//                MySqlCommand cmd = new MySqlCommand();
//                cmd.Connection = cn1;
//                cn1.Open();

//                cmd.CommandText = sql;
//                MySqlDataAdapter da = new MySqlDataAdapter();
//    ....
//}



            frmMusteriSec frm = new frmMusteriSec();
            frm.btnAdisyon.Visible = false;
            frm.ShowDialog();
            if (frm.DialogResult == DialogResult.OK)
            {
                if (frmAnaForm.oda_numarasi == "3")
                {

                    MySqlConn.Close();
                    MySqlConn.Open();
                    MySqlCmd.CommandText = "  SELECT checkin_anagiris.odano, checkin_detay.cikistarihi,checkin_anagiris.Id,  checkin_detay.foliono," +
                                              " absosgenel.genelmusteritablosu.adi,absosgenel.genelmusteritablosu.soyadi," +
                                             " checkin_detay.gelistarihi," +
                                             " checkin_anagiris.rezervasyonno,checkin_anagiris.rezervasyontipi  " +
                                            " FROM " +
                                            " absosrezervasyon.checkin_detay " +
                                            " RIGHT JOIN absosrezervasyon.checkin_anagiris ON(absosrezervasyon.checkin_detay.anagirisno = absosrezervasyon.checkin_anagiris.Id) " +
                                            " LEFT OUTER JOIN absosgenel.genelmusteritablosu ON(absosrezervasyon.checkin_detay.musno = absosgenel.genelmusteritablosu.Id) " +
                                            " WHERE checkin_anagiris.sirketno = 1 and checkin_anagiris.calismayili = 2010 and  " +
                                            " ISNULL(checkin_detay.durum) " +
                                            " and not isnull(odano) and foliono<>-1 and checkin_anagiris.odano= @1 and checkin_anagiris.rezervasyontipi <>'B'  GROUP BY foliono";

                    MySqlCmd.Parameters.Clear();
                    MySqlCmd.Parameters.Add("@1", MySqlDbType.VarChar).Value = frmMusteriSec.secilenMusteriAd;
                    MySqlDataReader myrdr = MySqlCmd.ExecuteReader();
                    if (myrdr.Read())
                    {

                        lblMusteriId.Text = frmMusteriSec.secilenMusteriId;
                        txtMusteriAd.Text = frmMusteriSec.secilenMusteriAd;
                        SecilenKaynakId = frmMusteriSec.secilenMusteriId;
                        frmAnaForm.rezervasyonno = myrdr[7].ToString();
                        frmAnaForm.foliono = myrdr[3].ToString();
                        frmAnaForm.odano = myrdr[0].ToString();




                    }
                    else
                    {
                        frmAnaForm.oda_numarasi = "";
                        frmAnaForm.rezervasyonno = "";
                        frmAnaForm.foliono = "";
                        frmAnaForm.oda_numarasi = "";
                        lblMusteriId.Text = "";
                        txtMusteriAd.Text = "";// frmMusteriSec.secilenMusteriAd;
                        SecilenKaynakId = "";// frmMusteriSec.secilenMusteriId;
                        MessageBox.Show("Seçilen odaya ait müşteri kaydına rastlanmadı", "Dikkat");
                    }

                }
                else
                {

                    frmAnaForm.rezervasyonno = "";
                    frmAnaForm.foliono = "";
                    frmAnaForm.oda_numarasi = "";
                    lblMusteriId.Text = frmMusteriSec.secilenMusteriId;
                    txtMusteriAd.Text = frmMusteriSec.secilenMusteriAd;
                    SecilenKaynakId = frmMusteriSec.secilenMusteriId;
                }
            }
        }

        private void btnFatura_Click(object sender, EventArgs e)
        {
                //this.TopMost = false;
                TxtTutarKontrol();
                if (frmAnaForm.sonuc == "1")
                {
                    frmAnaForm.sonuc = "0";
                    //btnHesapKapat_Click(sender, e);
                    frmFatura frm = new frmFatura();
                    frm.ShowDialog();
                }
                else
                {

                }
            
        }

        private string FaturaBasilmisMi()
        {
            string sonuc = "0";
            try
            {
                if (sqlCon.State == ConnectionState.Open)
                {
                    sqlCon.Close();
                }

                sqlCon.Open();
                sqlCmd.CommandText = "select ftr_st_id " +
                    "from ftr_st_tbl where ftr_st_adisyon_no='" + frmAnaForm.adisyonNo + "'";
                SqlDataReader myDr = sqlCmd.ExecuteReader();
                if (myDr.Read())
                {
                    sonuc = myDr["ftr_st_id"].ToString();
                }
                sqlCon.Close();
            }
            catch
            {
                sonuc = "0";
            }
            return sonuc;
        }

        private void frmHesapKapat_FormClosing(object sender, FormClosingEventArgs e)
        {
            string islemdurum = FaturaBasilmisMi();
            if (islemdurum != "0")
            {
                if (hesapKapatildi==false)
                {
                    frmHataMesaji frm = new frmHataMesaji();
                    frm.lblsatir1.Text = Dil.MetinCevir("Fatura Kesildiği İçin Hesap Kapatılması Zorunludur.");
                    frm.btnKapat.Visible = true;
                    frm.btnNo.Visible = false;
                    frm.btnYes.Visible = false;
                    frm.ShowDialog();
                    btnHesapKapat.Focus();
                    e.Cancel = true;
                }
                    
                
            }
        }
        public static string secilenMusteriId = "";
        public static string secilenMusteriAd = "";
        public static bool Kartkapama = false;
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                frmCard frm = new frmCard();
                frmCard.odemetutar = txtKalanTutar.Text;
                frm.ShowDialog();
                if (Kartkapama == true)
                {
                    lblMusteriId.Text = secilenMusteriId;
                    txtMusteriAd.Text = secilenMusteriAd;
                    SecilenKaynakId = secilenMusteriId;
                    TxtTutarKontrol();
                    SecilenOdemeTip = "4";
                    if (frmAnaForm.sonuc == "1")
                    {
                        if (txtKalanTutar.Text.Length > 0)
                        {
                            Ekle(txtKalanTutar.Text);
                        }
                        frmAnaForm.sonuc = "0";
                        MasaKapat(false);
                        Kartkapama = false;
                    }
                    else
                    {

                    }
                }
                else
                {
                    Kartkapama = false;
                    return;
                }
            }
            catch { }
          
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (SecilenOdemeTip == "0")
            {
                MessageBox.Show("Ödeme tipi seçiniz", "Dikakt");
            }
            else
            {
                frmadisyoparcala frm = new frmadisyoparcala();

                frm.ShowDialog();
                if (frmAnaForm.hesapaktartutar > 0)
                {
                    // Yazarkasa işlemleri
                    if (frmAnaForm.yazarkasavarmi == "1" || frmAnaForm.yazarkasavarmi == "2" || frmAnaForm.yazarkasavarmi == "3")
                    {
                        if (chkfiskes.Checked)
                        {
                            decimal parcaliTutar = Convert.ToDecimal(frmAnaForm.hesapaktartutar);
                            int odemeTip = Convert.ToInt32(SecilenOdemeTip);
                            
                            if (frmAnaForm.yazarkasavarmi == "3" && (odemeTip == 1 || odemeTip == 2))
                            {
                                // Beko yazarkasa POS: yalnız nakit veya kredi
                                if (SecilenOdemeTip == "2")
                                {
                                    // Kredi kartı için önce kontrol, başarısız olursa ödeme eklenmeyecek
                                    if (!ParcaliOdemeBekoyaGonder(parcaliTutar, odemeTip))
                                    {
                                        // Beko POS başarısız (kredi kartı reddi vb.), ödeme eklenmeyecek
                                        // sip_temp_bolunen değerlerini geri al
                                        GeriAlParcaliOdemeBolunen();
                                        // Ürün ID'lerini ve bilgilerini temizle
                                        frmAnaForm.parcaliOdemeUrunIdleri = "";
                                        frmAnaForm.parcaliOdemeUrunBilgileri = "";
                                        // Eğer ödeme eklenmişse, onu sil
                                        SilSonEklenenOdeme(odemeTip, parcaliTutar);
                                        return;
                                    }
                                }
                                else
                                {
                                    // Nakit — gönder (başarısız olsa bile ödeme eklenir)
                                    ParcaliOdemeBekoyaGonder(parcaliTutar, odemeTip);
                                }
                            }
                            else
                            {
                                // Hugin (yemek çeki ParcaliOdemeYazarkasayaGonder içinde POS'a gönderilmez)
                                ParcaliOdemeYazarkasayaGonder(parcaliTutar, odemeTip);
                            }
                            
                            // Ürün ID'lerini ve bilgilerini temizle
                            frmAnaForm.parcaliOdemeUrunIdleri = "";
                            frmAnaForm.parcaliOdemeUrunBilgileri = "";
                        }
                    }
                    
                    txtTutar.Text = Convert.ToString(frmAnaForm.hesapaktartutar);
                    Ekle(txtTutar.Text);
                    
                    OdenmisGetir();
                    AdisyonVeIndirimTutarGetir();
                    KalanHesapla();
                    
                    // Kalan tutar 0 veya negatif ise hesabı otomatik kapat
                    Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
                    string kalanTutarStr = txtKalanTutar.Text.Replace(".", "").Replace(",", ".");
                    double kalanTutar = 0;
                    try
                    {
                        kalanTutar = Convert.ToDouble(kalanTutarStr);
                    }
                    catch { }
                    
                    if (kalanTutar <= 0 || txtKalanTutar.Text == "0" || txtKalanTutar.Text == "0.0" || txtKalanTutar.Text == "0.00")
                    {
                        // Parçalı ödeme sonrası kalan tutar 0 ise direkt hesap kapatma işlemlerini yap
                        if (frmAnaForm.receteli == false)
                        {
                            baglanti.AktarRecetesiz(frmAnaForm.adisyonNo);
                        }
                        else if (frmAnaForm.receteli == true)
                        {
                            baglanti.AktarReceteli(frmAnaForm.adisyonNo);
                        }
                        
                        // sip_detay_tbl güncelle
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCmd.CommandText = "UPDATE sip_detay_tbl SET sip_detay_kapanis_tarih=@1, " +
                            "sip_detay_masa_durum= @2,sip_detay_indirim_tutar=@5 " +
                            "WHERE sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
                        sqlCmd.Parameters.Clear();
                        sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        sqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
                        sqlCmd.Parameters.Add("@5", SqlDbType.VarChar).Value = (txtIndirimTutar.Text).Replace(",", "");
                        if (sqlCmd.ExecuteNonQuery() > 0)
                        {
                            masapasifle();
                        }
                        sqlCon.Close();
                        
                        hesapKapatildi = true;
                        this.Close();
                    }
                }
            }
        }

        private void RunWorkAsync()
        {
            if (backgroundWorker1.IsBusy)
            {
                return;
            }

            backgroundWorker1.RunWorkerAsync();
        }


        private void button3_Click(object sender, EventArgs e)
        {
                          

        }

        private void button4_Click(object sender, EventArgs e)
        {
            
        }


           String DateTimePickerDateString(DateTimePicker dtp)
        {
            return dtp.Value.ToString().Substring(2, 2) +              // Yil
                   dtp.Value.ToString().Substring(5, 2) +              // Ay
                   dtp.Value.ToString().Substring(8, 2);               // Gün
        }
     
        String DateTimePickerTimeString(DateTimePicker dtp)
        {
            return dtp.Value.ToString().Substring(11, 2) +              // Saat
                   dtp.Value.ToString().Substring(14, 2) +              // Dakika
                   "00";                                                // Saniye             
        }

   



        private void button5_Click(object sender, EventArgs e)
        {

            
           

        }

       







        private void button6_Click(object sender, EventArgs e)
        {
          

        }




        private void button7_Click(object sender, EventArgs e)
        {

          
        }

        private void button8_Click(object sender, EventArgs e)
        {
         
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            radioNakit.BackColor = Color.White;
            radioKredi.BackColor = Color.White;
            radioCek.BackColor = Color.White;
            radioAcik.BackColor = Color.White;
            radioButton1.BackColor = Color.White;
            if (radioButton1.Checked == true)
            {
                radioButton1.BackColor = Color.Blue;
                SecilenOdemeTip = "5";
                SecilenKaynakId = "0";
            }
        }

        private void txtKalanTutar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (frmAnaForm.sp == null)
                {
                    return;
                }
                frmAnaForm.sp.Write("        ");
                string il = txtKalanTutar.Text.Replace(".", "");
                string bosluk = "";
                for (int i = 1; i <= 8 - il.Length; i++)
                {
                    bosluk = bosluk + " ";

                }
                frmAnaForm.sp.Write(bosluk + txtKalanTutar.Text);
            }
            catch
            {

            }
        }

      private void fisiptal()
        {
              try
            {
                CPResponse response = new CPResponse(bridge.Printer.VoidReceipt());

                if (response.ErrorCode == 0)
                {
                    bridge.Log(FormMessage.VOIDED_DOC_ID.PadRight(12, ' ') + ":" + response.GetNextParam());
                }
            }
            catch (System.Exception ex)
            {
                bridge.Log(FormMessage.OPERATION_FAILS + ": " + ex.Message);
            }
}

        private bool TryCancelBekoReceipt()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string dllPath = Path.Combine(baseDir, "Bukka.PosIntegration.dll");
                if (!File.Exists(dllPath))
                {
                    MessageBox.Show("Bukka.PosIntegration.dll bulunamadı: " + dllPath, "HATA",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                Assembly assembly = Assembly.LoadFrom(dllPath);
                Type integrationType = assembly.GetType("Bukka.PosIntegration.BukkaPosIntegration", throwOnError: true);

                PropertyInfo instanceProp = integrationType.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
                if (instanceProp == null)
                {
                    MessageBox.Show("BukkaPosIntegration.Instance bulunamadı.", "HATA",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                object instance = instanceProp.GetValue(null);
                if (instance == null)
                {
                    MessageBox.Show("BukkaPosIntegration.Instance null döndü.", "HATA",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                MethodInfo cancelMethod = integrationType.GetMethod("CancelReceipt", new Type[] { });
                if (cancelMethod == null)
                {
                    MessageBox.Show("CancelReceipt metodu bulunamadı.", "HATA",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                object result = cancelMethod.Invoke(instance, new object[] { });
                if (result == null)
                {
                    MessageBox.Show("CancelReceipt null döndü.", "HATA",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                bool success = (bool)(result.GetType().GetProperty("Success")?.GetValue(result) ?? false);
                string message = result.GetType().GetProperty("Message")?.GetValue(result) as string;

                MessageBox.Show(message ?? (success ? "Fiş iptal komutu gönderildi." : "Fiş iptal başarısız."),
                    success ? "Beko POS" : "HATA",
                    MessageBoxButtons.OK,
                    success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                return success;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fiş iptal hatası: " + ex.Message, "HATA",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (cbofaturabaslik.Text.Length > 0)
            {
                //sqlCon.Close();
                //sqlCon.Open();
                //sqlCmd.CommandText = "select * from stk_krt_tbl where stk_krt_id=@1";
                //sqlCmd.Parameters.Clear();
                //sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = liste_kategori[cbofaturabaslik.SelectedIndex , 0];
                //MySqlRdr = sqlCmd.ExecuteReader();
                //if (MySqlRdr.Read())
                //{
                string id = "0";
                    if (cbofaturabaslik.Text == "YEMEK BEDELİ")
                        id = "1";
               
                    if (cbofaturabaslik.Text == "ALKOLSÜZ İÇECEK")
                            id = "2";
                    
                    if (cbofaturabaslik.Text == "ALKOLlü İÇECEK")

                                id = "3";
                    if (cbofaturabaslik.Text == "NARGİLE")

                        id = "4";




                ListViewItem lvi = new ListViewItem(new string[]{
                                                                    id,
                                                                    cbofaturabaslik.Text,
                                                                    txtfaturatutar.Deger,
                                                                   "",
                                                                    "",
                                                                   "",
                                                                    "",
                                                                    "",

                }, -1);
                    lstfatura.Items.Add(lvi);



                //}
            }
            else
            {
                MessageBox.Show("Ekleme yapmak için lütfen fatura başlığı seçiniz.", "Dikkat");
            }
            txtfaturatutar.Deger = "0";
        }

        private void btncikar_Click(object sender, EventArgs e)
        {
            if (lstfatura.SelectedItems.Count > 0)
            {
                lstfatura.Items.Remove(lstfatura.Items[lstfatura.SelectedItems[0].Index]);
            }
            else
            {
                MessageBox.Show("Çıkarma işlemi için lütfen kayıt seçiniz.", "Dikkat");
            }
        }

        //  private void button4_Click_1(object sender, EventArgs e)








        private async void button4_Click_1(object sender, EventArgs e)

        //FT30030833
        {




        }





        //public async Task<string> GonderHuginAsync(HuginRequest request)
        //{
        //    var httpClient = new HttpClient();
        //    var url = "https://hugin.bukkasoft.com/hugintps";

        //    var json = JsonConvert.SerializeObject(request, Formatting.Indented,
        //        new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });

        //    var content = new StringContent(json, Encoding.UTF8, "application/json");
        //    var response = await httpClient.PostAsync(url, content);
        //    var responseContent = await response.Content.ReadAsStringAsync();

        //    return responseContent;
        //}

    }
    
}
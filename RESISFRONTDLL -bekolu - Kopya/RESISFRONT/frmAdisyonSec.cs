using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Drawing;
using System.Drawing.Printing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Web;
using System.Text;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;
using System.Net.Http;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Runtime.Versioning;
using Newtonsoft.Json;
using RESISFRONT.Pos;
using RESISFRONT.Pos.Providers;
using RESISFRONT.Models.Pos.Common;

namespace RESISFRONT
{
    public partial class frmAdisyonSec : Form
    {
        public frmAdisyonSec()
        {
            InitializeComponent();
        }
        private string masaacik, aktifMasaId;
        public static string adisyondeger;
        private string AdisyonAcik;
        private string ptoplam, pindirim, pmasa, pgarson, pkuver, podenmis,yazili,ppkaryazili,porsiyon,karporsiyon,porsiyonmu,pors;
        private string x1, x2, y1, y2;
        public string adkul;
        private static string AdisyonTrMoney(double v) =>
            v.ToString("N2", CultureInfo.GetCultureInfo("tr-TR"));

        private static readonly StringFormat _adisyonSfSol = new StringFormat
        {
            Alignment = StringAlignment.Near,
            LineAlignment = StringAlignment.Near
        };

        private static readonly StringFormat _adisyonSfTutarSag = new StringFormat
        {
            Alignment = StringAlignment.Far,
            LineAlignment = StringAlignment.Near
        };

        /// <summary>Tutar sütununu sağa yaslar; uzun rakamlar termal genişlikte kesilmesin diye dizayn66–sayfa sağı aralığında çizer.</summary>
        private static void AdisyonTutarCiz(Graphics g, float yMm, Font font2, Brush brush, string tutarMetni, string dizayn66Str)
        {
            float xSol = Convert.ToSingle(dizayn66Str);
            float xSag = g.VisibleClipBounds.Right - 1f;
            if (xSag < xSol + 6f)
                xSag = xSol + 28f;
            float w = Math.Max(6f, xSag - xSol);
            float h = g.MeasureString(tutarMetni, font2).Height;
            if (h < 0.5f)
                h = 4f;
            g.DrawString(tutarMetni, font2, brush, new RectangleF(xSol, yMm, w, h), _adisyonSfTutarSag);
        }

        /// <summary>sirket_tbl içinden görünen firma adı (kolon adları sırayla denenir).</summary>
        private string AdisyonFirmaAdiOku()
        {
            foreach (string col in new[] { "sirket_unvan", "sirket_adi", "sirket_firma_adi", "firma_adi", "sirket_departman" })
            {
                try
                {
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCom.Parameters.Clear();
                    sqlCom.CommandText = "SELECT TOP 1 CAST([" + col + "] AS nvarchar(500)) FROM sirket_tbl";
                    object o = sqlCom.ExecuteScalar();
                    if (o != null && o != DBNull.Value)
                    {
                        string s = o.ToString().Trim();
                        if (s.Length > 0)
                            return s;
                    }
                }
                catch
                {
                }
                finally
                {
                    sqlCon.Close();
                }
            }
            return "";
        }

        /// <summary>Adisyon ürün satırı: Ürün / Adet / Tutar; altında *özellik ve *ek malzeme (TOP toplamı sip_temp ile uyumlu).</summary>
        private void AdisyonUrunVeEkstralarYaz(
            PrintPageEventArgs e, ref int y, Font font2, Brush siyah,
            string dizayn62, string dizayn64, string dizayn66, int satirAdimMm,
            string sipTempId, string stkKrtId, string adGoster, string ortaSutunMetin)
        {
            SipTempFiyatOzetiSonuc oz = SipTempFiyatOzeti.Hesapla(sqlCon, sqlCom, sipTempId, stkKrtId);
            e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            e.Graphics.DrawString(adGoster, font2, siyah, Convert.ToInt32(dizayn62), y, _adisyonSfSol);
            e.Graphics.DrawString(ortaSutunMetin, font2, siyah, Convert.ToInt32(dizayn64), y);
            AdisyonTutarCiz(e.Graphics, y, font2, siyah, AdisyonTrMoney(oz.TabanSatis), dizayn66);
            y += satirAdimMm;
            foreach (SipTempOzetSatir x in oz.Ozellikler)
            {
                string xa = x.Ad ?? "";
                if (xa.Length > 26)
                    xa = xa.Substring(0, 26);
                int gx = Convert.ToInt32(dizayn62) + 3;
                e.Graphics.DrawString("* " + xa.ToUpper(CultureInfo.GetCultureInfo("tr-TR")), font2, siyah, gx, y);
                AdisyonTutarCiz(e.Graphics, y, font2, siyah, AdisyonTrMoney(x.Tutar), dizayn66);
                y += satirAdimMm;
            }
            foreach (SipTempOzetSatir x in oz.Malzemeler)
            {
                string xa = x.Ad ?? "";
                if (xa.Length > 26)
                    xa = xa.Substring(0, 26);
                int gx = Convert.ToInt32(dizayn62) + 3;
                e.Graphics.DrawString("* " + xa.ToUpper(CultureInfo.GetCultureInfo("tr-TR")), font2, siyah, gx, y);
                AdisyonTutarCiz(e.Graphics, y, font2, siyah, AdisyonTrMoney(x.Tutar), dizayn66);
                y += satirAdimMm;
            }
        }

        private string suanki = "";
        public static string siparisno, gonderimtipi, yazdirmasekli, printeradi, adadi, musterikod;//ilkay
        double dolardeger, eurodeger;
        string eur, dol = "";
        public static string adisyontutari = "";
        public static string kontrolislem = "";
         
        private void frmAdisyonSec_Load(object sender, EventArgs e)
        {
            if (frmAnaForm.indirim_uye_kapat == "1")
            {
                btn_uyeadisyon.Visible = true;

            }
            else
            {
                btn_uyeadisyon.Visible = false;
            }

         


            Kutuphane.TumKontrolleriCevir(Controls);
            frmAnaForm.CallerIdEkranKucult();
            lblDolar.Text = "";
            //lblDolar.Text = frmAnaForm.dolartut;
            lblEuro.Text="";
            //lblEuro.Text = frmAnaForm.eurotut;
            sqlCon.ConnectionString = baglanti.adres2();
            // YazarKasaTip: 1=Hugin Kablosuz, 2=Hugin, 3=Beko Kablolu, 4=Beko Kablosuz - panel YazarKasaTanim'daki tiplere göre
            if (frmAnaForm.yazarkasavarmi == "1" || frmAnaForm.yazarkasavarmi == "2" || frmAnaForm.yazarkasavarmi == "3" || frmAnaForm.yazarkasavarmi == "4")
            {
                {
                    PnlYazarKasa.Visible = true;
                    if (sqlCon.State == ConnectionState.Closed)
                        sqlCon.Open();

                    YazarKasaYukle();

                }

            }
            else

                PnlYazarKasa.Visible = false;




            lblTnmId.Text = frmAnaForm.aktifMasaId;
            label1.Text = frmAnaForm.adisyonNo;
            DovizBul();

            AdisyonSecPastelTema.Uygula(this, null);

            UpdateBtnYazarkasaKaldirVisibility();
        }
        /// <summary>Seçili yazarkasanın Client ID (YazarKasaCid).</summary>
        private string GetSelectedCid()
        {
            DataRowView row = CboYazarKasa.SelectedItem as DataRowView;
            if (row == null || !row.Row.Table.Columns.Contains("YazarKasaCid")) return "";
            var v = row["YazarKasaCid"];
            return v == null || v == DBNull.Value ? "" : v.ToString().Trim();
        }

        /// <summary>Seçili yazarkasanın Client Secret (YazarKasaPass).</summary>
        private string GetSelectedPassword()
        {
            DataRowView row = CboYazarKasa.SelectedItem as DataRowView;
            if (row == null || !row.Row.Table.Columns.Contains("YazarKasaPass")) return "";
            var v = row["YazarKasaPass"];
            return v == null || v == DBNull.Value ? "" : v.ToString().Trim();
        }

        private int GetSelectedYazarKasaTip()
        {
            DataRowView row = CboYazarKasa.SelectedItem as DataRowView;
            if (row != null && row.Row.Table.Columns.Contains("YazarKasaTip"))
            {
                object tipValue = row["YazarKasaTip"];
                if (tipValue != null && tipValue != DBNull.Value)
                {
                    return Convert.ToInt32(tipValue);
                }
            }
            return 2; // Varsayılan Hugin
        }

        /// <summary>Seçili yazarkasanın Terminal ID (YazarKasaTerminalId).</summary>
        private string GetSelectedTerminalId()
        {
            DataRowView row = CboYazarKasa.SelectedItem as DataRowView;
            if (row == null || !row.Row.Table.Columns.Contains("YazarKasaTerminalId")) return "";
            var v = row["YazarKasaTerminalId"];
            return v == null || v == DBNull.Value ? "" : v.ToString().Trim();
        }

        /// <summary>Seçili yazarkasanın Branch ID (YazarKasaBranchId) — Kablosuz API branch-id header.</summary>
        private string GetSelectedBranchId()
        {
            DataRowView row = CboYazarKasa.SelectedItem as DataRowView;
            if (row == null || !row.Row.Table.Columns.Contains("YazarKasaBranchId")) return "";
            var v = row["YazarKasaBranchId"];
            return v == null || v == DBNull.Value ? "" : v.ToString().Trim();
        }

        private void YazarKasaYukle()
        {
            // YazarKasaTip: 1=Hugin Kablosuz, 2=Hugin, 3=Beko Kablolu, 4=Beko Kablosuz. YazarKasaCid=Client ID, YazarKasaPass=Client Secret
            SqlCommand cmd = new SqlCommand("SELECT YazarKasaId, YazarKasaAdi, YazarKasaCid, YazarKasaPass, YazarKasaTerminalId, YazarKasaBranchId, ISNULL(YazarKasaTip, 2) AS YazarKasaTip FROM YazarKasaTanim WHERE ISNULL(YazarKasaTip, 2) IN (1, 2, 3, 4)", sqlCon);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            CboYazarKasa.DisplayMember = "YazarKasaAdi";
            CboYazarKasa.ValueMember = "YazarKasaId";
            CboYazarKasa.DataSource = dt;
            CboYazarKasa.Tag = dt;

            if (CboYazarKasa.Items.Count > 0)
                CboYazarKasa.SelectedIndex = 0;

            UpdateBtnYazarkasaKaldirVisibility();
        }

        private void UpdateBtnYazarkasaKaldirVisibility()
        {
            btnYazarkasaKaldir.Visible = PnlYazarKasa.Visible && GetSelectedYazarKasaTip() == 4;
        }

        private void CboYazarKasa_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateBtnYazarkasaKaldirVisibility();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        //private void masaac(object sender, System.EventArgs e)
        //{
        //    frmAnaForm.siparisno = ((Control)sender).Tag.ToString();
        //    Close();
        //}
        private void DovizBul()
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText="select kur_deger from kur_tbl where kur_fyt_brm_id='3' and kur_tarih='" + DateTime.Now.ToString("yyyy-MM-dd 00:00:00") + "'";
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

        private void radioCek_CheckedChanged(object sender, EventArgs e)
        {
            if (radioCek.Checked)
            {
                btnOdemeBilgileri.Visible = true;
            }
        }

        private void radioCek_Click(object sender, EventArgs e)
        {
            sqlCon.Close();
            sqlCon.Open();
            // Seçili yazarkasanın YazarKasaTip'ine göre yönlendir (YazarKasaTanim'dan)
            int tip = GetSelectedYazarKasaTip();
            if (tip == 1 || tip == 2) // 1=Hugin Kablosuz, 2=Hugin
                Huginonlinebas();
            else if (tip == 3) // Beko Kablolu
                BekoPosGonder();
            else if (tip == 4) // Beko Kablosuz (Client ID=YazarKasaCid, Client Secret=YazarKasaPass)
                Kablosuzonlinebas();
            else
                Huginonlinebas();
        }

        private async void btnYazarkasaKaldir_Click(object sender, EventArgs e)
        {
            try
            {
                string adisyonNo = frmAnaForm.adisyonNo;
                string adisyonEsc = Uri.EscapeDataString(adisyonNo ?? "");

                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                using (var client = new HttpClient())
                {
                    var checkResp = await client.GetAsync(
                        $"https://hugin.bukkasoft.com/test/bekobasket?adisyonNo={adisyonEsc}");
                    string checkResult = await checkResp.Content.ReadAsStringAsync();
                    dynamic checkData = JsonConvert.DeserializeObject(checkResult);

                    string basketId = checkData?.basketId?.ToString() ?? "";

                    bool bulunamadi = checkData != null && checkData.status != null && Convert.ToInt32(checkData.status) == -1;
                    if (string.IsNullOrWhiteSpace(basketId) || bulunamadi)
                    {
                        MessageBox.Show("Bu adisyon için yazarkasada açık sepet bulunamadı.",
                            "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    string clientId = GetSelectedCid();
                    string clientSecret = GetSelectedPassword();
                    if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
                    {
                        clientId = (System.Configuration.ConfigurationManager.AppSettings["KablosuzClientId"] ?? "").Trim();
                        clientSecret = (System.Configuration.ConfigurationManager.AppSettings["KablosuzClientSecret"] ?? "").Trim();
                    }
                    if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
                    {
                        MessageBox.Show("Kablosuz için Client ID ve Client Secret gerekli.", "Eksik bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string credentials = Convert.ToBase64String(
                        Encoding.ASCII.GetBytes(clientId + ":" + clientSecret));

                    var tokenReq = new HttpRequestMessage(
                        HttpMethod.Post,
                        "https://test-api.devtokeninc.com/app-store/external/v1/auth/token");
                    tokenReq.Headers.TryAddWithoutValidation("Authorization", "Basic " + credentials);
                    tokenReq.Content = new FormUrlEncodedContent(
                        new Dictionary<string, string> { { "grant_type", "client_credentials" } });

                    var tokenResp = await client.SendAsync(tokenReq);
                    string tokenResult = await tokenResp.Content.ReadAsStringAsync();
                    dynamic tokenData = JsonConvert.DeserializeObject(tokenResult);
                    dynamic tokenResultObj = tokenData?.result ?? tokenData;
                    string accessToken = (tokenResultObj?.accessToken ?? tokenResultObj?.access_token)?.ToString() ?? "";

                    if (string.IsNullOrWhiteSpace(accessToken))
                    {
                        MessageBox.Show("Token alınamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var deleteReq = new HttpRequestMessage(
                        HttpMethod.Delete,
                        $"https://test-api.devtokeninc.com/dtokc/integration/v1/basket/{basketId}");
                    deleteReq.Headers.TryAddWithoutValidation("Authorization", "Bearer " + accessToken);

                    var deleteResp = await client.SendAsync(deleteReq);
                    string deleteResult = await deleteResp.Content.ReadAsStringAsync();

                    await client.DeleteAsync(
                        $"https://hugin.bukkasoft.com/test/bekobasket?adisyonNo={adisyonEsc}");

                    if (deleteResp.IsSuccessStatusCode)
                        MessageBox.Show($"✅ Yazarkasadan kaldırıldı.\n\nBasket: {basketId}",
                            "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show($"❌ Kaldırılamadı.\n\n{deleteResult}",
                            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void yenihugin()
        {
        
        
        }

        private async void Kablosuzonlinebas()
        {
            string adisyonNo = frmAnaForm.adisyonNo;

            // Client ID = YazarKasaCid, Client Secret = YazarKasaPass (YazarKasaTanim'dan seçili satır)
            string clientId = GetSelectedCid();   // YazarKasaCid
            string clientSecret = GetSelectedPassword(); // YazarKasaPass
            if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
            {
                clientId = (System.Configuration.ConfigurationManager.AppSettings["KablosuzClientId"] ?? "").Trim();
                clientSecret = (System.Configuration.ConfigurationManager.AppSettings["KablosuzClientSecret"] ?? "").Trim();
            }
            if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
            {
                MessageBox.Show("Kablosuz (Beko) için Client ID ve Client Secret gerekli.\n\nYazarKasaTanim'da seçili yazarkasanın YazarKasaCid (Client ID) ve YazarKasaPass (Client Secret) alanlarını doldurun veya App.config'de KablosuzClientId / KablosuzClientSecret ekleyin.", "Kablosuz Ayar Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (sqlCon.State == ConnectionState.Closed)
                sqlCon.Open();

            try
            {
                // Kablosuz provider'ı oluştur ve konfigüre et
                var kablosuzProvider = new KablosuzPosProvider();
                var config = new PosConfiguration
                {
                    DeviceId = clientId, // Client ID
                    Password = clientSecret, // Client Secret
                    PosType = 4, // Kablosuz için tip
                    IsLocal = false,
                    TerminalId = GetSelectedTerminalId(), // YazarKasaTerminalId kolonundan
                    BranchId = GetSelectedBranchId() // YazarKasaBranchId kolonundan
                };
                kablosuzProvider.SetConfiguration(config);

                // Adisyon bilgilerini PosOrderRequest'e dönüştür (Beko ürün satırları)
                var orderRequest = await PosOrderHelper.BuildOrderRequestFromAdisyonAsync(sqlCon, adisyonNo);
                
                // Debug: OrderRequest içeriğini kontrol et
                if (orderRequest == null || orderRequest.Items == null || orderRequest.Items.Count == 0)
                {
                    MessageBox.Show($"❌ Adisyon verisi bulunamadı veya boş!\n\nAdisyon No: {adisyonNo}\nItems Count: {orderRequest?.Items?.Count ?? 0}", 
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                System.Diagnostics.Debug.WriteLine($"=== Kablosuz OrderRequest ===");
                System.Diagnostics.Debug.WriteLine($"OrderCode: {orderRequest.OrderCode}");
                System.Diagnostics.Debug.WriteLine($"TotalAmount: {orderRequest.TotalAmount}");
                System.Diagnostics.Debug.WriteLine($"Items Count: {orderRequest.Items.Count}");
                System.Diagnostics.Debug.WriteLine($"Payments Count: {orderRequest.Payments?.Count ?? 0}");
                System.Diagnostics.Debug.WriteLine($"========================");

                // Kablosuz'a gönder
                var response = await kablosuzProvider.SendOrderAsync(orderRequest);

                if (response.IsSuccess)
                {
                    MessageBox.Show("✅ Adisyon yazarkasaya iletildi. Ödeme cihazda görünecektir.",
                        "Yazarkasa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnOdemeBilgileri.Visible = true;

                    // Başarılı gönderim sonrası listede görünmesi için veritabanını güncelle
                    UpdateYazarkasaGonderimDurumu(adisyonNo, "Kablosuz", response.InvoiceNumber);
                }
                else if (response.ErrorCode == "ALREADY_PAID")
                {
                    MessageBox.Show("Bu adisyon daha önce yazarkasada ödendi.\nFiş No: " + response.InvoiceNumber,
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("========================================");
                    System.Diagnostics.Debug.WriteLine("=== KABLOSUZ BEKO HATA ===");
                    System.Diagnostics.Debug.WriteLine($"Adisyon No: {adisyonNo}");
                    System.Diagnostics.Debug.WriteLine($"Hata: {response.Message}");
                    if (!string.IsNullOrEmpty(response.ErrorCode))
                        System.Diagnostics.Debug.WriteLine($"Hata Kodu: {response.ErrorCode}");
                    if (!string.IsNullOrEmpty(response.RawResponse))
                        System.Diagnostics.Debug.WriteLine($"Raw Response: {response.RawResponse}");
                    System.Diagnostics.Debug.WriteLine("========================================");

                    MessageBox.Show("Adisyon yazarkasaya iletilemedi.\n\n" + response.Message,
                        "Yazarkasa Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                // Exception'ı Output penceresine yaz
                System.Diagnostics.Debug.WriteLine("========================================");
                System.Diagnostics.Debug.WriteLine("=== KABLOSUZ BEKO EXCEPTION ===");
                System.Diagnostics.Debug.WriteLine($"Adisyon No: {adisyonNo}");
                System.Diagnostics.Debug.WriteLine($"Hata: {ex.Message}");
                if (ex.InnerException != null)
                    System.Diagnostics.Debug.WriteLine($"İç Hata: {ex.InnerException.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace:\n{ex.StackTrace}");
                System.Diagnostics.Debug.WriteLine("========================================");
                
                MessageBox.Show($"❌ Kablosuz entegrasyon hatası.\n\nDetaylar için Visual Studio Output penceresine bakın.\n\nHata: {ex.Message}", 
                    "Kablosuz Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateYazarkasaGonderimDurumu(string adisyonNo, string yazarkasaTip, string invoiceNumber)
        {
            try
            {
                if (sqlCon.State == ConnectionState.Closed)
                    sqlCon.Open();

                // Yazarkasa gönderim durumunu güncelle
                SqlCommand cmd = new SqlCommand(
                    "UPDATE sip_detay_tbl SET sip_detay_yazar_kasa = @1, sip_detay_yazar_kasa_tip = @2, sip_detay_yazar_kasa_fis_no = @3 " +
                    "WHERE sip_detay_adisyon_no = @4", sqlCon);
                cmd.Parameters.AddWithValue("@1", "1"); // Gönderildi
                cmd.Parameters.AddWithValue("@2", yazarkasaTip);
                cmd.Parameters.AddWithValue("@3", invoiceNumber);
                cmd.Parameters.AddWithValue("@4", adisyonNo);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // Hata olsa bile devam et
                System.Diagnostics.Debug.WriteLine($"Yazarkasa durumu güncellenemedi: {ex.Message}");
            }
        }

        private async void BekoPosGonder()
        {
            string adisyonNo = frmAnaForm.adisyonNo; // seçilen adisyon
            string clientId = GetSelectedCid(); // ComboBox'tan alınır (OKC ID - opsiyonel)
            string clientSecret = GetSelectedPassword(); // API Key (zorunlu)

            // Beko'da API Key zorunlu, OKC ID opsiyonel
            if (string.IsNullOrEmpty(clientSecret))
            {
                MessageBox.Show("Lütfen geçerli bir yazar kasa seçin (API Key gerekli).");
                return;
            }

            if (sqlCon.State == ConnectionState.Closed)
                sqlCon.Open();

            try
            {
                // Beko provider'ı oluştur ve konfigüre et
                var bekoProvider = new BekoPosProvider();
                var config = new PosConfiguration
                {
                    DeviceId = clientId, // OKC ID (opsiyonel - boş olabilir)
                    Password = clientSecret, // API Key (zorunlu)
                    PosType = 3, // Beko için tip
                    IsLocal = false
                };
                bekoProvider.SetConfiguration(config);

                // Adisyon bilgilerini PosOrderRequest'e dönüştür
                var orderRequest = await PosOrderHelper.BuildOrderRequestFromAdisyonAsync(sqlCon, adisyonNo);
                
                // Debug: OrderRequest içeriğini kontrol et
                if (orderRequest == null || orderRequest.Items == null || orderRequest.Items.Count == 0)
                {
                    MessageBox.Show($"❌ Adisyon verisi bulunamadı veya boş!\n\nAdisyon No: {adisyonNo}\nItems Count: {orderRequest?.Items?.Count ?? 0}", 
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                System.Diagnostics.Debug.WriteLine($"=== Beko OrderRequest ===");
                System.Diagnostics.Debug.WriteLine($"OrderCode: {orderRequest.OrderCode}");
                System.Diagnostics.Debug.WriteLine($"TotalAmount: {orderRequest.TotalAmount}");
                System.Diagnostics.Debug.WriteLine($"Items Count: {orderRequest.Items.Count}");
                System.Diagnostics.Debug.WriteLine($"Payments Count: {orderRequest.Payments?.Count ?? 0}");
                System.Diagnostics.Debug.WriteLine($"========================");

                // Beko'ya gönder
                var response = await bekoProvider.SendOrderAsync(orderRequest);

                if (response.IsSuccess)
                {
                    MessageBox.Show("✅ " + response.Message, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnOdemeBilgileri.Visible = true;
                    
                    // Başarılı gönderim sonrası listede görünmesi için veritabanını güncelle
                    UpdateYazarkasaGonderimDurumu(adisyonNo, "Beko", response.InvoiceNumber);
                }
                else
                {
                    // Hata mesajını Output penceresine yaz
                    System.Diagnostics.Debug.WriteLine("========================================");
                    System.Diagnostics.Debug.WriteLine("=== BEKO (KABLOLU) HATA ===");
                    System.Diagnostics.Debug.WriteLine($"Adisyon No: {adisyonNo}");
                    System.Diagnostics.Debug.WriteLine($"Hata: {response.Message}");
                    if (!string.IsNullOrEmpty(response.ErrorCode))
                        System.Diagnostics.Debug.WriteLine($"Hata Kodu: {response.ErrorCode}");
                    if (!string.IsNullOrEmpty(response.RawResponse))
                        System.Diagnostics.Debug.WriteLine($"Raw Response: {response.RawResponse}");
                    System.Diagnostics.Debug.WriteLine("========================================");
                    
                    MessageBox.Show($"❌ Aktarılamadı.\n\nDetaylar için Visual Studio Output penceresine bakın.\n\nHata: {response.Message}", 
                        "Beko Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Exception'ı Output penceresine yaz
                System.Diagnostics.Debug.WriteLine("========================================");
                System.Diagnostics.Debug.WriteLine("=== BEKO (KABLOLU) EXCEPTION ===");
                System.Diagnostics.Debug.WriteLine($"Adisyon No: {adisyonNo}");
                System.Diagnostics.Debug.WriteLine($"Hata: {ex.Message}");
                if (ex.InnerException != null)
                    System.Diagnostics.Debug.WriteLine($"İç Hata: {ex.InnerException.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace:\n{ex.StackTrace}");
                System.Diagnostics.Debug.WriteLine("========================================");
                
                MessageBox.Show($"❌ Beko entegrasyon hatası.\n\nDetaylar için Visual Studio Output penceresine bakın.\n\nHata: {ex.Message}", 
                    "Beko Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void indirim1()
        {
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
                "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
                "sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon,sip_temp_porsiyon_miktar, sum(sip_temp_id)" +
                "from sip_temp_tbl where sip_temp_adisyon_no=@1 and sip_temp_tutar<>@2 and sip_temp_sira<>'1' " +
                "group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
                "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
                "sip_temp_alt_ad,sip_temp_porsiyon_miktar,sip_temp_kat_id,sip_temp_alt_adisyon";
            sqlCom.Parameters.Clear();
            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = ".00000";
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
                        #region ürün karısık olduğunda buraya bakılacak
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

                                    string tutar = SqlRdr["stk_krt_satis_fiyat_2"].ToString();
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
                            // Karışık ürün toplam fiyatı yazılıyor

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

                        #region ürün karışık değil se normal ie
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
                                " where (tbl_happy_hour_alt_islem_tip='100' or tbl_happy_hour_alt_islem_tip='101' or tbl_happy_hour_alt_islem_tip='110' or tbl_happy_hour_alt_islem_tip='111') and tbl_happy_hour_alt_urun_id='" + iddf + "'"+
                                "and ( getdate() between tbl_happy_hour_bas and tbl_happy_hour_bit )"+
                                "and ("+
                                "convert(datetime,str(datepart(hour,getdate()),2) + ':' + str(datepart(minute,getdate()),2) + ':' + str(datepart(second,getdate()),2))"+
                                " between "+
                                "convert(datetime,str(datepart(hour,tbl_happy_hour_bas),2) + ':' + str(datepart(minute,tbl_happy_hour_bas),2) + ':' + str(datepart(second,tbl_happy_hour_bas),2))"+
                                " and "+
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
                                ilktutar = Convert.ToDouble(SqlRdr["stk_krt_satis_fiyat_2"]);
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
                                MessageBox.Show(Dil.MetinCevir("Bir Hata oluştu") + ' ' + f);
                            }

                        }
                        #endregion
                    }

                }

            }
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select sip_detay_ind_kllnc_tnm_id from sip_detay_tbl where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
            SqlDataReader SqlRdr4 = sqlCom.ExecuteReader();
            if (SqlRdr4.Read())
            {
                string kontolrcu = SqlRdr4["sip_detay_ind_kllnc_tnm_id"].ToString();
                if (kontolrcu == "0")
                {
                    kontrolislem = "1";
                }
                else
                {
                    kontrolislem = "0";
                }
            }

            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select sum (sip_temp_tutar)as toplam from sip_temp_tbl where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'";
            sqlCom.Parameters.Clear();
            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            SqlDataReader SqlRdr3 = sqlCom.ExecuteReader();
            if (SqlRdr3.Read())
            {

                if (kontrolislem == "0")
                {

                    string adisyontutar = SqlRdr3[0].ToString();
                    sqlCon.Close();
                    sqlCon.Open();
                    string sontutar = adisyontutari;
                    sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@1,sip_detay_tutar=@2 WHERE sip_detay_adisyon_no=@3";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = "1";
                    if (frmAnaForm.servisbedeli != "0")
                    {
                        double servis = Convert.ToDouble(frmAnaForm.servisbedeli);
                        double islembedel = Convert.ToDouble(adisyontutar);
                        string sonbedel = (islembedel + (islembedel / 100 * servis)).ToString();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = sonbedel;//adisyontutar; 
                    }
                    else
                    {
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = adisyontutar;//adisyontutar;
                    }
                    //sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = adisyontutar;//adisyontutar;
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
                else
                {
                    string adisyontutar = SqlRdr3[0].ToString();
                    sqlCon.Close();
                    sqlCon.Open();
                    string sontutar = adisyontutari;
                    sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@1,sip_detay_tutar=@2,sip_detay_indirim_tutar='0' WHERE sip_detay_adisyon_no=@3";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = "1";
                    if (frmAnaForm.servisbedeli != "0")
                    {
                        double servis = Convert.ToDouble(frmAnaForm.servisbedeli);
                        double islembedel = Convert.ToDouble(adisyontutar);
                        string sonbedel = (islembedel + (islembedel / 100 * servis)).ToString();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = sonbedel;//adisyontutar; 
                    }
                    else
                    {
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = adisyontutar;//adisyontutar;
                    }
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
            }

            printDocument1.PrinterSettings.PrinterName = frmAnaForm.ads1;//"ADS1";
            printDocument1.Print();
        }

       
        private void gonderilmemis()
        {

            sqlCon.Close();
            sqlCon.Open();
            SqlCommand mycmd = new SqlCommand("select * from sip_temp_tbl where sip_temp_adisyon_no=@1 and (sip_temp_durum=@2 or sip_temp_durum=@3)", sqlCon);
            mycmd.Parameters.Clear();
            mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
            mycmd.Parameters.Add("@3", SqlDbType.VarChar).Value = "2";
            SqlDataReader mydr = mycmd.ExecuteReader();
            if (mydr.Read())
            {
                masaacik = "AÇIK";
            }
            else
            {
                masaacik = "KAPALI";
            }
            label1.Text = masaacik;
        }
        private void KatDoldur()
        {
            //tbkat.TabPages.Clear();
            int index = 0;
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select tbl_kat_id as Kat_ID,tbl_kat_ad as Kat_Ad from tbl_kat_tanim " +
                "where tbl_kat_durum='1' order by tbl_kat_id asc";
            SqlDataReader dr = sqlCom.ExecuteReader();
            //while (dr.Read())
            //{
            //    index++;
            //    #region HER BİR KAT İÇİN TABPAGE OLUŞTUR
            //    TabPage tab = new TabPage(dr["Kat_Ad"].ToString());
            //    tab.Name = "tab" + dr["Kat_ID"].ToString();
            //    tab.Tag = dr["Kat_ID"].ToString();
            //    tab.BackgroundImage = global::RESISFRONT.Properties.Resources.grann;
            //    tab.Location = new System.Drawing.Point(4, 22);
            //    tab.Padding = new System.Windows.Forms.Padding(3);
            //    tab.Size = new System.Drawing.Size(1016, 509);
            //    tab.TabIndex = index;
            //    tab.Text = dr["Kat_Ad"].ToString();
            //    tab.UseVisualStyleBackColor = true;
            //    tbkat.TabPages.Add(tab);
            //    #endregion
            //    #region HER BİR KAT İÇİN BUTTON OLUŞTUR
            //    Button btn = new Button();
            //    btn.BackColor = System.Drawing.Color.White;
            //    btn.BackgroundImage = global::RESISFRONT.Properties.Resources.grann;
            //    btn.FlatAppearance.BorderSize = 2;
            //    btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            //    btn.ForeColor = System.Drawing.Color.Black;
            //    btn.Size = new System.Drawing.Size(160, 50);
            //    btn.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            //    int Loc_X = (index - 1) * (btn.Size.Width + 5);
            //    if (Loc_X == 0)
            //    {
            //        Loc_X = 5;
            //    }
            //    else
            //    {
            //        Loc_X = Loc_X + 5;
            //    }
            //    int Loc_Y = 25;
            //    btn.Location = new System.Drawing.Point(Loc_X, Loc_Y);
            //    btn.Name = "btnKat" + dr["Kat_ID"].ToString();
            //    btn.Text = dr["Kat_Ad"].ToString();
            //    btn.Tag = dr["Kat_ID"].ToString();
            //    btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            //    btn.UseVisualStyleBackColor = false;
            //    btn.TabIndex = index;
            //    this.pnKat.Controls.Add(btn);
            //    #endregion
            //    #region KAT BUTONUNA OLAY ATAMA
            //    btn.Click += new EventHandler(SeciliKatiAc);
            //    //btn.MouseEnter += new EventHandler(btnKatGoster_Click);
            //    //btn.MouseLeave += new EventHandler(btnKatGizle_Click);
            //    #endregion
            //}
            //sqlCon.Close();
        }
        private void AktifMasaBul(object sender, System.EventArgs e)
        {
            //for (int s = 0; s < tbkat.SelectedTab.Controls.Count; s++)
            //{
            //    ((Button)tbkat.SelectedTab.Controls[s]).FlatAppearance.BorderSize = 0;
            //}
            //aktifMasaId = ((Button)sender).Name;
            aktifMasaId = ((Button)sender).Tag.ToString();

            ((Button)sender).FlatAppearance.BorderSize = 1;
            //panel2.Refresh();
        }
        private void btnIndirim1_Click(object sender, EventArgs e)
        {
            #region İNDİRİM-1 YANİ STK_KRT_TBL DEN SATIŞ FİYATI 2 Yİ BAZ ALIYOR
            indirim1();
            #endregion
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void indirimsiz()
        {
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
                "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
                "sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon,sip_temp_porsiyon_miktar, sum(sip_temp_id)" +
                "from sip_temp_tbl where sip_temp_adisyon_no=@1 and sip_temp_tutar<>@2  and sip_temp_sira<>'1' " +
                "group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
                "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
                "sip_temp_alt_ad,sip_temp_porsiyon_miktar,sip_temp_kat_id,sip_temp_alt_adisyon";
            sqlCom.Parameters.Clear();
            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = ".00000";
            
           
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
                        #region ürün karısık olduğunda buraya bakılacak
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
                            // Karışık ürün toplam fiyatı yazılıyor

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

                        #region ürün karışık değil se normal ie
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
                                " where (tbl_happy_hour_alt_islem_tip='110' or tbl_happy_hour_alt_islem_tip='101' or tbl_happy_hour_alt_islem_tip='100') and tbl_happy_hour_alt_urun_id='" + iddf + "'"+
                                "and ( getdate() between tbl_happy_hour_bas and tbl_happy_hour_bit )"+
                                "and ("+
                                "convert(datetime,str(datepart(hour,getdate()),2) + ':' + str(datepart(minute,getdate()),2) + ':' + str(datepart(second,getdate()),2))"+
                                " between "+
                                "convert(datetime,str(datepart(hour,tbl_happy_hour_bas),2) + ':' + str(datepart(minute,tbl_happy_hour_bas),2) + ':' + str(datepart(second,tbl_happy_hour_bas),2))"+
                                " and "+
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
                                else //if (kampanyatutar == "0"||kampanyatutar=="")
                                {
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
                                    tutar = Convert.ToString((sipmiktar * porssmiktar * ilktutar) + eksstraTutar);


                                }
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
                                MessageBox.Show(Dil.MetinCevir("Bir Hata oluştu") + ' ' + f);
                            }

                        }
                        #endregion
                    }

                }

            }
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select sip_detay_ind_kllnc_tnm_id from sip_detay_tbl where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
            SqlDataReader SqlRdr4 = sqlCom.ExecuteReader();
            if (SqlRdr4.Read())
            {
                string kontolrcu = SqlRdr4["sip_detay_ind_kllnc_tnm_id"].ToString();
                if (kontolrcu == "0")
                {
                    kontrolislem = "1";
                }
                else
                {
                    kontrolislem = "0";
                }
            }

            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select sum (sip_temp_tutar)as toplam from sip_temp_tbl where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'";
            sqlCom.Parameters.Clear();
            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            SqlDataReader SqlRdr3 = sqlCom.ExecuteReader();
            if (SqlRdr3.Read())
            {

                if (kontrolislem == "0")
                {

                    string adisyontutar = SqlRdr3[0].ToString();
                    sqlCon.Close();
                    sqlCon.Open();
                    string sontutar = adisyontutari;
                    sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@1,sip_detay_tutar=@2 WHERE sip_detay_adisyon_no=@3";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = "1";
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = adisyontutar;//adisyontutar;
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
                else
                {
                    string adisyontutar = SqlRdr3[0].ToString();
                    sqlCon.Close();
                    sqlCon.Open();
                    string sontutar = adisyontutari;
                    sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@1,sip_detay_tutar=@2,sip_detay_indirim_tutar='0' WHERE sip_detay_adisyon_no=@3";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = "1";
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = adisyontutar;//adisyontutar;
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
            }



            printDocument3.PrinterSettings.PrinterName = frmAnaForm.ads1;// "ADS1";
            printDocument3.Print();
        }
        private void indirim2()
        {
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
                "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
                "sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon,sip_temp_porsiyon_miktar, sum(sip_temp_id)" +
                "from sip_temp_tbl where sip_temp_adisyon_no=@1 and sip_temp_tutar<>@2  and sip_temp_sira<>'1' " +
                "group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
                "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
                "sip_temp_alt_ad,sip_temp_porsiyon_miktar,sip_temp_kat_id,sip_temp_alt_adisyon";
            sqlCom.Parameters.Clear();
            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = ".00000";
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
                        #region ürün karısık olduğunda buraya bakılacak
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

                                    string tutar = SqlRdr["stk_krt_satis_fiyat_3"].ToString();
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
                            // Karışık ürün toplam fiyatı yazılıyor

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

                        #region ürün karışık değil se normal ie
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
                                " where (tbl_happy_hour_alt_islem_tip='100' or tbl_happy_hour_alt_islem_tip='101' or tbl_happy_hour_alt_islem_tip='110' or tbl_happy_hour_alt_islem_tip='111') and tbl_happy_hour_alt_urun_id='" + iddf + "'"+
                                "and ( getdate() between tbl_happy_hour_bas and tbl_happy_hour_bit )"+
                                "and ("+
                                "convert(datetime,str(datepart(hour,getdate()),2) + ':' + str(datepart(minute,getdate()),2) + ':' + str(datepart(second,getdate()),2))"+
                                " between "+
                                "convert(datetime,str(datepart(hour,tbl_happy_hour_bas),2) + ':' + str(datepart(minute,tbl_happy_hour_bas),2) + ':' + str(datepart(second,tbl_happy_hour_bas),2))"+
                                " and "+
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
                                ilktutar = Convert.ToDouble(SqlRdr["stk_krt_satis_fiyat_3"]);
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
                                MessageBox.Show(Dil.MetinCevir("Bir Hata oluştu") + ' ' + f);
                            }

                        }
                        #endregion
                    }

                }

            }
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select sip_detay_ind_kllnc_tnm_id from sip_detay_tbl where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
            SqlDataReader SqlRdr4 = sqlCom.ExecuteReader();
            if (SqlRdr4.Read())
            {
                string kontolrcu = SqlRdr4["sip_detay_ind_kllnc_tnm_id"].ToString();
                if (kontolrcu == "0")
                {
                    kontrolislem = "1";
                }
                else
                {
                    kontrolislem = "0";
                }
            }

            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select sum (sip_temp_tutar)as toplam from sip_temp_tbl where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'";
            sqlCom.Parameters.Clear();
            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            SqlDataReader SqlRdr3 = sqlCom.ExecuteReader();
            if (SqlRdr3.Read())
            {

                if (kontrolislem == "0")
                {

                    string adisyontutar = SqlRdr3[0].ToString();
                    sqlCon.Close();
                    sqlCon.Open();
                    string sontutar = adisyontutari;
                    sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@1,sip_detay_tutar=@2 WHERE sip_detay_adisyon_no=@3";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = "1";
                    if (frmAnaForm.servisbedeli != "0")
                    {
                        double servis = Convert.ToDouble(frmAnaForm.servisbedeli);
                        double islembedel = Convert.ToDouble(adisyontutar);
                        string sonbedel = (islembedel + (islembedel / 100 * servis)).ToString();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = sonbedel;//adisyontutar; 
                    }
                    else
                    {
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = adisyontutar;//adisyontutar;
                    }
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
                else
                {
                    string adisyontutar = SqlRdr3[0].ToString();
                    sqlCon.Close();
                    sqlCon.Open();
                    string sontutar = adisyontutari;
                    sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@1,sip_detay_tutar=@2,sip_detay_indirim_tutar='0' WHERE sip_detay_adisyon_no=@3";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = "1";
                    if (frmAnaForm.servisbedeli != "0")
                    {
                        double servis = Convert.ToDouble(frmAnaForm.servisbedeli);
                        double islembedel = Convert.ToDouble(adisyontutar);
                        string sonbedel = (islembedel + (islembedel / 100 * servis)).ToString();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = sonbedel;//adisyontutar; 
                    }
                    else
                    {
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = adisyontutar;//adisyontutar;
                    }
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
            }

            printDocument2.PrinterSettings.PrinterName = frmAnaForm.ads1;// "ADS1";
            printDocument2.Print();
        }



        private async void btnOdemeBilgileri_Click(object sender, EventArgs e)
        {
            btnOdemeBilgileri.Enabled = false;
            btnOdemeBilgileri.Text = "OKUNUYOR...";
            
            try
            {
                string adisyonNo = frmAnaForm.adisyonNo;
                string selectedCid = GetSelectedCid();
                
                if (string.IsNullOrEmpty(selectedCid))
                {
                    MessageBox.Show(Dil.MetinCevir("Yazar kasa bilgisi bulunamadı."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnOdemeBilgileri.Enabled = true;
                    btnOdemeBilgileri.Text = "DETAY";
                    return;
                }
                
                HuginOrderJsonHelper.SalesInfo saleResult = await HuginOrderJsonHelper.GetSaleResultAsync(selectedCid, adisyonNo);
                
                btnOdemeBilgileri.Enabled = true;
                btnOdemeBilgileri.Text = "DETAY";
                
                if (saleResult != null)
                {
                    string debugInfo = $"SaleResult alındı.\n";
                    debugInfo += $"PayItems: {(saleResult.PayItems != null ? saleResult.PayItems.Count.ToString() : "NULL")}\n";
                    
                    // PayItems kontrolü
                    if (saleResult.PayItems == null)
                    {
                        debugInfo += "PayItems NULL!\n";
                    }
                    else if (saleResult.PayItems.Count == 0)
                    {
                        debugInfo += "PayItems BOŞ!\n";
                    }
                    else
                    {
                        debugInfo += $"PayItems sayısı: {saleResult.PayItems.Count}\n";
                        foreach (var payItem in saleResult.PayItems)
                        {
                            debugInfo += $"PaymentType: {payItem.PaymentType}, Amount: {payItem.Amount}, Definition: {payItem.Definition ?? "NULL"}\n";
                        }
                    }
                    
                    // Her durumda formu aç
                    frmOdemeBilgileri frmOdeme = new frmOdemeBilgileri(saleResult);
                    frmOdeme.ShowDialog();
                }
                else
                {
                    MessageBox.Show($"CID: {selectedCid}\nOrderCode: {adisyonNo}\n\n" + Dil.MetinCevir("Sale result alınamadı. Yazar kasa işlemi tamamlandıktan sonra API'ye POST /sale ile gönderilir. Lütfen birkaç saniye sonra tekrar deneyin."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Dil.MetinCevir("Ödeme bilgisi alınırken hata oluştu:") + "\n" + ex.Message + "\n\n" + ex.StackTrace, Dil.MetinCevir("HATA"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnOdemeBilgileri.Enabled = true;
                btnOdemeBilgileri.Text = "DETAY";
            }
        }

        private async void Huginonlinebas()
        {
            string adisyonNo = frmAnaForm.adisyonNo; // seçilen adisyon
            string cid = GetSelectedCid(); // ComboBox'tan alınır
            string password = GetSelectedPassword();

            if (string.IsNullOrEmpty(cid) )
            {
                MessageBox.Show("Lütfen geçerli bir yazar kasa seçin.");
                return;
            }

            if (sqlCon.State == ConnectionState.Closed)
                sqlCon.Open();

            string sonuc = await HuginOrderJsonHelper.SendHuginOrderAsync(sqlCon, adisyonNo, cid, password);

            ////try
            ////{
            ////    // JSON cevabı parse edelim
            ////    var responseObj = JsonConvert.DeserializeObject<dynamic>(sonuc);
            ////    int errorCode = (int)responseObj.ErrorCode;

            ////    //if (errorCode == 0)
            ////    //{
            ////    //    MessageBox.Show("✅ Adisyon yazarkasaya aktarıldı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ////    //}
            ////    //else
            ////    //{
            ////    //    string errMsg = responseObj.ErrorMessage != null ? responseObj.ErrorMessage.ToString() : "Bilinmeyen hata.";
            ////    //    MessageBox.Show("❌ Aktarılamadı.\nHata: " + errMsg, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            ////    //}
            ////}
            ////catch (Exception)
            ////{
            ////    // JSON parse edilemezse (sunucu düzgün cevap vermediyse)
            ////  MessageBox.Show("❌ Beklenmeyen cevap alındı:\n" + sonuc, "Sunucu Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ////}
            ///

            int jsonStart = sonuc.IndexOf('{');
            int jsonEnd = sonuc.LastIndexOf('}');

            if (jsonStart != -1 && jsonEnd != -1 && jsonEnd > jsonStart)
            {
                string jsonString = sonuc.Substring(jsonStart, jsonEnd - jsonStart + 1);

                try
                {
                    var responseObj = JsonConvert.DeserializeObject<dynamic>(jsonString);

                    string errorCodeStr = responseObj.error_code;
                    int errorCode = int.TryParse(errorCodeStr, out int parsedCode) ? parsedCode : -1;

                    string desc = responseObj.error_desc != null ? responseObj.error_desc.ToString() : "";

                    if (errorCode == 0)
                    {
                        MessageBox.Show("✅ " + desc, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnOdemeBilgileri.Visible = true;
                    }
                    else
                    {
                        MessageBox.Show("❌ Aktarılamadı.\nHata: " + desc, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ JSON çözümlenemedi:\n" + ex.Message + "\nCevap:\n" + jsonString,
                                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("❌ Beklenmeyen cevap:\n" + sonuc, "Geçersiz Veri", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }



        }



        private void indirimyok()
        {
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
                "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
                "sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon,sip_temp_porsiyon_miktar, sum(sip_temp_id)" +
                "from sip_temp_tbl where sip_temp_adisyon_no=@1 and sip_temp_sira <>'1' " +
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
                        #region ürün karısık olduğunda buraya bakılacak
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
                            // Karışık ürün toplam fiyatı yazılıyor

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

                        #region ürün karışık değil se normal ie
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
                                " where (tbl_happy_hour_alt_islem_tip='100' or tbl_happy_hour_alt_islem_tip='101' or tbl_happy_hour_alt_islem_tip='110' or tbl_happy_hour_alt_islem_tip='111') and tbl_happy_hour_alt_urun_id='" + iddf + "'"+
                                "and ( getdate() between tbl_happy_hour_bas and tbl_happy_hour_bit )"+
                                "and ("+
                                "convert(datetime,str(datepart(hour,getdate()),2) + ':' + str(datepart(minute,getdate()),2) + ':' + str(datepart(second,getdate()),2))"+
                                " between "+
                                "convert(datetime,str(datepart(hour,tbl_happy_hour_bas),2) + ':' + str(datepart(minute,tbl_happy_hour_bas),2) + ':' + str(datepart(second,tbl_happy_hour_bas),2))"+
                                " and "+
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

                                  
                                
                                double sipmiktar = 0;
                                    sipmiktar = Convert.ToDouble(dr["sip_temp_miktar"]);
                                    double porssmiktar = 0;
                                    porssmiktar = Convert.ToDouble(dr["sip_temp_porsiyon_miktar"]);
                                    double indirimlitut;
                                    if (kampanyatutar!="")
                                    {
                                        indirimlitut = Convert.ToDouble(tutar);  
                                    }
                                    else
                                    {


                                        if (Convert.ToDouble(SqlRdr["stk_krt_satis_fiyat_1"]) == Convert.ToDouble(dr["sip_temp_tutar"].ToString()))
                                        {
                                            ilktutar = Convert.ToDouble(SqlRdr["stk_krt_satis_fiyat_1"]);
                                        }




                                        indirimlitut=ilktutar;
                                    }
                                    double ekstratut = Convert.ToDouble(eksstraTutar);


                                    //if (Convert.ToDouble(SqlRdr["stk_krt_satis_fiyat_1"]) == Convert.ToDouble(dr["sip_temp_tutar"].ToString()))
                                    //{
                                        ilktutar = Convert.ToDouble(SqlRdr["stk_krt_satis_fiyat_1"]);
                                       // tutar = Convert.ToString(((ekstratut + (sipmiktar * porssmiktar * indirimlitut))));
                                        tutar = Convert.ToString(((ekstratut + (sipmiktar * porssmiktar * ilktutar))));
                                    //}
                                    //else
                                    //{
                                    //    tutar =Convert.ToString( Convert.ToDouble(dr["sip_temp_tutar"].ToString()));
                                    //}
                           



                                
                                    #region zorunlu malzeme
                                    string zorunlututari="";
                                    double zorunlututarii;
                                    zorunlututari= baglanti.SqlSonucu("SELECT sum(ekstra_urun_mlzm_miktar*ekstra_urun_mlzm_ek_fiyat) " +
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
                                MessageBox.Show(Dil.MetinCevir("Bir Hata oluştu") + ' ' + f);
                            }

                        }
                        #endregion
                    }

                }

            }
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select sip_detay_ind_kllnc_tnm_id from sip_detay_tbl where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
            SqlDataReader SqlRdr4 = sqlCom.ExecuteReader();
            if (SqlRdr4.Read())
            {
                string kontolrcu = SqlRdr4["sip_detay_ind_kllnc_tnm_id"].ToString();
                if (kontolrcu == "0")
                {
                    kontrolislem = "1";
                }
                else
                {
                    kontrolislem = "0";
                }
            }

            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select sum (sip_temp_tutar)as toplam from sip_temp_tbl where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'";
            sqlCom.Parameters.Clear();
            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            SqlDataReader SqlRdr3 = sqlCom.ExecuteReader();
            if (SqlRdr3.Read())
            {

                if (kontrolislem == "0")
                {

                    string adisyontutar = SqlRdr3[0].ToString();
                    sqlCon.Close();
                    sqlCon.Open();
                    string sontutar = adisyontutari;
                    sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@1,sip_detay_tutar=@2 WHERE sip_detay_adisyon_no=@3";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = "1";
                    if (frmAnaForm.servisbedeli != "0")
                    {
                        double servis = Convert.ToDouble(frmAnaForm.servisbedeli);
                        double islembedel = Convert.ToDouble(adisyontutar);
                        string sonbedel = (islembedel + (islembedel / 100 * servis)).ToString();
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = sonbedel;//adisyontutar; 
                    }
                    else
                    {
                        sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = adisyontutar;//adisyontutar;
                    }
                    //sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = adisyontutar;//adisyontutar;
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
                else
                {
                    string adisyontutar = SqlRdr3[0].ToString();
                    if (adisyontutar=="")
                    {
                        adisyontutar = "0";
                    }
                    sqlCon.Close();
                    sqlCon.Open();
                    string sontutar = adisyontutari;
                    sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@1,sip_detay_tutar=@2,sip_detay_indirim_tutar='0' WHERE sip_detay_adisyon_no=@3";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@1", "1");
                    if (frmAnaForm.servisbedeli != "0")
                    {
                        double servis = Convert.ToDouble(frmAnaForm.servisbedeli);
                        double islembedel = Convert.ToDouble(adisyontutar);
                        string sonbedel = (islembedel + (islembedel / 100 * servis)).ToString();//("#,##");
                        sqlCom.Parameters.Add("@2",sonbedel);//adisyontutar; 
                    }
                    else
                    {
                        sqlCom.Parameters.Add("@2",adisyontutar);//adisyontutar;
                    }
                    //sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonDeger;
                    sqlCom.Parameters.Add("@3", frmAnaForm.adisyonNo);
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

            printDocument3.PrinterSettings.PrinterName = frmAnaForm.ads1;// "ADS1";
            printDocument3.Print();
        }
        private void btnIndirim2_Click(object sender, EventArgs e)
        {
            #region İNDİRİM-2 YANİ STK_KRT_TBL DEN SATIŞ FİYATI 3 Ü BAZ ALIYOR
            indirim2();
            #endregion
        }

        private void btnindirimsiz_Click(object sender, EventArgs e)
        {
            #region İNDİRİMSİZ YANİ STK_KRT_TBL DEN SATIŞ FİYATI 1 İ BAZ ALIYOR
           // indirimsiz();
            indirimyok();
          
            #endregion
        }

       
      

        private void btnCikis_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            DovizBul();
            #region 18.04.09 code
            //////////////////{
            //////////////////    sqlCon.Close();
            //////////////////    sqlCon.Open();
            //////////////////    #region tasarımı çek
            //////////////////    sqlCom.CommandText = "select [tbl_adisyon_dizayn_id],[tbl_adisyon_dizayn_tip_id]," +
            //////////////////       " [tbl_adisyon_dizayn_1],[tbl_adisyon_dizayn_2],[tbl_adisyon_dizayn_3],[tbl_adisyon_dizayn_4]" +
            //////////////////       ",[tbl_adisyon_dizayn_5],[tbl_adisyon_dizayn_6],[tbl_adisyon_dizayn_7],[tbl_adisyon_dizayn_8]" +
            //////////////////       ",[tbl_adisyon_dizayn_9],[tbl_adisyon_dizayn_10],[tbl_adisyon_dizayn_11],[tbl_adisyon_dizayn_12]" +
            //////////////////       ",[tbl_adisyon_dizayn_13],[tbl_adisyon_dizayn_14],[tbl_adisyon_dizayn_15],[tbl_adisyon_dizayn_16]" +
            //////////////////       ",[tbl_adisyon_dizayn_17],[tbl_adisyon_dizayn_18],[tbl_adisyon_dizayn_19],[tbl_adisyon_dizayn_20]" +
            //////////////////       ",[tbl_adisyon_dizayn_21],[tbl_adisyon_dizayn_22],[tbl_adisyon_dizayn_23],[tbl_adisyon_dizayn_24]" +
            //////////////////       ",[tbl_adisyon_dizayn_25],[tbl_adisyon_dizayn_26],[tbl_adisyon_dizayn_27],[tbl_adisyon_dizayn_28]" +
            //////////////////       ",[tbl_adisyon_dizayn_29],[tbl_adisyon_dizayn_30],[tbl_adisyon_dizayn_31],[tbl_adisyon_dizayn_32]" +
            //////////////////       ",[tbl_adisyon_dizayn_33],[tbl_adisyon_dizayn_34],[tbl_adisyon_dizayn_35],[tbl_adisyon_dizayn_36]" +
            //////////////////       ",[tbl_adisyon_dizayn_37],[tbl_adisyon_dizayn_38],[tbl_adisyon_dizayn_39],[tbl_adisyon_dizayn_40]" +
            //////////////////       ",[tbl_adisyon_dizayn_41],[tbl_adisyon_dizayn_42],[tbl_adisyon_dizayn_43],[tbl_adisyon_dizayn_44]" +
            //////////////////       ",[tbl_adisyon_dizayn_45],[tbl_adisyon_dizayn_46],[tbl_adisyon_dizayn_47],[tbl_adisyon_dizayn_48]" +
            //////////////////       ",[tbl_adisyon_dizayn_49],[tbl_adisyon_dizayn_50],[tbl_adisyon_dizayn_51],[tbl_adisyon_dizayn_52]" +
            //////////////////       ",[tbl_adisyon_dizayn_53],[tbl_adisyon_dizayn_54],[tbl_adisyon_dizayn_55],[tbl_adisyon_dizayn_56]" +
            //////////////////       ",[tbl_adisyon_dizayn_57],[tbl_adisyon_dizayn_58],[tbl_adisyon_dizayn_59],[tbl_adisyon_dizayn_60]" +
            //////////////////       ",[tbl_adisyon_dizayn_61],[tbl_adisyon_dizayn_62],[tbl_adisyon_dizayn_63],[tbl_adisyon_dizayn_64]" +
            //////////////////       ",[tbl_adisyon_dizayn_65],[tbl_adisyon_dizayn_66],[tbl_adisyon_dizayn_67],[tbl_adisyon_dizayn_68]" +
            //////////////////       ",[tbl_adisyon_dizayn_69],[tbl_adisyon_dizayn_70],[tbl_adisyon_dizayn_71],[tbl_adisyon_dizayn_72]" +
            //////////////////       ",[tbl_adisyon_dizayn_73],[tbl_adisyon_dizayn_74],[tbl_adisyon_dizayn_75],[tbl_adisyon_dizayn_76]" +
            //////////////////       ",[tbl_adisyon_dizayn_77],[tbl_adisyon_dizayn_78],[tbl_adisyon_dizayn_79],[tbl_adisyon_dizayn_80]" +
            //////////////////       ",[tbl_adisyon_dizayn_81],[tbl_adisyon_dizayn_82],[tbl_adisyon_dizayn_83],[tbl_adisyon_dizayn_84]" +
            //////////////////       ",[tbl_adisyon_dizayn_85],[tbl_adisyon_dizayn_86],[tbl_adisyon_dizayn_87]"+
            //////////////////       ",[tbl_adisyon_dizayn_90],[tbl_adisyon_dizayn_91],[tbl_adisyon_dizayn_92],[tbl_adisyon_dizayn_93],"+
            //////////////////       "[tbl_adisyon_dizayn_94],[tbl_adisyon_dizayn_95],[tbl_adisyon_dizayn_96],[tbl_adisyon_dizayn_97],"+
            //////////////////       "[tbl_adisyon_dizayn_98],[tbl_adisyon_dizayn_99],[tbl_adisyon_dizayn_100],[tbl_adisyon_dizayn_101]"+
            //////////////////       "FROM [tbl_adisyon_dizayn] where tbl_adisyon_varsayilan='1' and " +
            //////////////////       "tbl_adisyon_dizayn_tip_id='2' and tbl_adisyon_dizayn_durum='1'";
            //////////////////    #endregion
            //////////////////    SqlDataReader mysqlrdrprint = sqlCom.ExecuteReader();
            //////////////////    if (mysqlrdrprint.Read())
            //////////////////    {
            //////////////////        #region
            //////////////////        string dizayn1 = mysqlrdrprint["tbl_adisyon_dizayn_1"].ToString();
            //////////////////        string dizayn2 = mysqlrdrprint["tbl_adisyon_dizayn_2"].ToString();
            //////////////////        string dizayn3 = mysqlrdrprint["tbl_adisyon_dizayn_3"].ToString();
            //////////////////        string dizayn4 = mysqlrdrprint["tbl_adisyon_dizayn_4"].ToString();
            //////////////////        string dizayn5 = mysqlrdrprint["tbl_adisyon_dizayn_5"].ToString();
            //////////////////        string dizayn6 = mysqlrdrprint["tbl_adisyon_dizayn_6"].ToString();
            //////////////////        string dizayn7 = mysqlrdrprint["tbl_adisyon_dizayn_7"].ToString();
            //////////////////        string dizayn8 = mysqlrdrprint["tbl_adisyon_dizayn_8"].ToString();
            //////////////////        string dizayn9 = mysqlrdrprint["tbl_adisyon_dizayn_9"].ToString();
            //////////////////        string dizayn10 = mysqlrdrprint["tbl_adisyon_dizayn_10"].ToString();
            //////////////////        string dizayn11 = mysqlrdrprint["tbl_adisyon_dizayn_11"].ToString();
            //////////////////        string dizayn12 = mysqlrdrprint["tbl_adisyon_dizayn_12"].ToString();
            //////////////////        string dizayn13 = mysqlrdrprint["tbl_adisyon_dizayn_13"].ToString();
            //////////////////        string dizayn14 = mysqlrdrprint["tbl_adisyon_dizayn_14"].ToString();
            //////////////////        string dizayn15 = mysqlrdrprint["tbl_adisyon_dizayn_15"].ToString();
            //////////////////        string dizayn16 = mysqlrdrprint["tbl_adisyon_dizayn_16"].ToString();
            //////////////////        string dizayn17 = mysqlrdrprint["tbl_adisyon_dizayn_17"].ToString();
            //////////////////        string dizayn18 = mysqlrdrprint["tbl_adisyon_dizayn_18"].ToString();
            //////////////////        string dizayn19 = mysqlrdrprint["tbl_adisyon_dizayn_19"].ToString();
            //////////////////        string dizayn20 = mysqlrdrprint["tbl_adisyon_dizayn_20"].ToString();
            //////////////////        string dizayn21 = mysqlrdrprint["tbl_adisyon_dizayn_21"].ToString();
            //////////////////        string dizayn22 = mysqlrdrprint["tbl_adisyon_dizayn_22"].ToString();
            //////////////////        string dizayn23 = mysqlrdrprint["tbl_adisyon_dizayn_23"].ToString();
            //////////////////        string dizayn24 = mysqlrdrprint["tbl_adisyon_dizayn_24"].ToString();
            //////////////////        string dizayn25 = mysqlrdrprint["tbl_adisyon_dizayn_25"].ToString();
            //////////////////        string dizayn26 = mysqlrdrprint["tbl_adisyon_dizayn_26"].ToString();
            //////////////////        string dizayn27 = mysqlrdrprint["tbl_adisyon_dizayn_27"].ToString();
            //////////////////        string dizayn28 = mysqlrdrprint["tbl_adisyon_dizayn_28"].ToString();
            //////////////////        string dizayn29 = mysqlrdrprint["tbl_adisyon_dizayn_29"].ToString();
            //////////////////        string dizayn30 = mysqlrdrprint["tbl_adisyon_dizayn_30"].ToString();
            //////////////////        string dizayn31 = mysqlrdrprint["tbl_adisyon_dizayn_31"].ToString();
            //////////////////        string dizayn32 = mysqlrdrprint["tbl_adisyon_dizayn_32"].ToString();
            //////////////////        string dizayn33 = mysqlrdrprint["tbl_adisyon_dizayn_33"].ToString();
            //////////////////        string dizayn34 = mysqlrdrprint["tbl_adisyon_dizayn_34"].ToString();
            //////////////////        string dizayn35 = mysqlrdrprint["tbl_adisyon_dizayn_35"].ToString();
            //////////////////        string dizayn36 = mysqlrdrprint["tbl_adisyon_dizayn_36"].ToString();
            //////////////////        string dizayn37 = mysqlrdrprint["tbl_adisyon_dizayn_37"].ToString();
            //////////////////        string dizayn38 = mysqlrdrprint["tbl_adisyon_dizayn_38"].ToString();
            //////////////////        string dizayn39 = mysqlrdrprint["tbl_adisyon_dizayn_39"].ToString();
            //////////////////        string dizayn40 = mysqlrdrprint["tbl_adisyon_dizayn_40"].ToString();
            //////////////////        string dizayn41 = mysqlrdrprint["tbl_adisyon_dizayn_41"].ToString();
            //////////////////        string dizayn42 = mysqlrdrprint["tbl_adisyon_dizayn_42"].ToString();
            //////////////////        string dizayn43 = mysqlrdrprint["tbl_adisyon_dizayn_43"].ToString();
            //////////////////        string dizayn44 = mysqlrdrprint["tbl_adisyon_dizayn_44"].ToString();
            //////////////////        string dizayn45 = mysqlrdrprint["tbl_adisyon_dizayn_45"].ToString();
            //////////////////        string dizayn46 = mysqlrdrprint["tbl_adisyon_dizayn_46"].ToString();
            //////////////////        string dizayn47 = mysqlrdrprint["tbl_adisyon_dizayn_47"].ToString();
            //////////////////        string dizayn48 = mysqlrdrprint["tbl_adisyon_dizayn_48"].ToString();
            //////////////////        string dizayn49 = mysqlrdrprint["tbl_adisyon_dizayn_49"].ToString();
            //////////////////        string dizayn50 = mysqlrdrprint["tbl_adisyon_dizayn_50"].ToString();
            //////////////////        string dizayn51 = mysqlrdrprint["tbl_adisyon_dizayn_51"].ToString();
            //////////////////        string dizayn52 = mysqlrdrprint["tbl_adisyon_dizayn_52"].ToString();
            //////////////////        string dizayn53 = mysqlrdrprint["tbl_adisyon_dizayn_53"].ToString();
            //////////////////        string dizayn54 = mysqlrdrprint["tbl_adisyon_dizayn_54"].ToString();
            //////////////////        string dizayn55 = mysqlrdrprint["tbl_adisyon_dizayn_55"].ToString();
            //////////////////        string dizayn56 = mysqlrdrprint["tbl_adisyon_dizayn_56"].ToString();
            //////////////////        string dizayn57 = mysqlrdrprint["tbl_adisyon_dizayn_57"].ToString();
            //////////////////        string dizayn58 = mysqlrdrprint["tbl_adisyon_dizayn_58"].ToString();
            //////////////////        string dizayn59 = mysqlrdrprint["tbl_adisyon_dizayn_59"].ToString();
            //////////////////        string dizayn60 = mysqlrdrprint["tbl_adisyon_dizayn_60"].ToString();
            //////////////////        string dizayn61 = mysqlrdrprint["tbl_adisyon_dizayn_61"].ToString();
            //////////////////        string dizayn62 = mysqlrdrprint["tbl_adisyon_dizayn_62"].ToString();
            //////////////////        string dizayn63 = mysqlrdrprint["tbl_adisyon_dizayn_63"].ToString();
            //////////////////        string dizayn64 = mysqlrdrprint["tbl_adisyon_dizayn_64"].ToString();
            //////////////////        string dizayn65 = mysqlrdrprint["tbl_adisyon_dizayn_65"].ToString();
            //////////////////        string dizayn66 = mysqlrdrprint["tbl_adisyon_dizayn_66"].ToString();
            //////////////////        string dizayn67 = mysqlrdrprint["tbl_adisyon_dizayn_67"].ToString();
            //////////////////        string dizayn68 = mysqlrdrprint["tbl_adisyon_dizayn_68"].ToString();
            //////////////////        string dizayn69 = mysqlrdrprint["tbl_adisyon_dizayn_69"].ToString();
            //////////////////        string dizayn70 = mysqlrdrprint["tbl_adisyon_dizayn_70"].ToString();
            //////////////////        string dizayn71 = mysqlrdrprint["tbl_adisyon_dizayn_71"].ToString();
            //////////////////        string dizayn72 = mysqlrdrprint["tbl_adisyon_dizayn_72"].ToString();
            //////////////////        string dizayn73 = mysqlrdrprint["tbl_adisyon_dizayn_73"].ToString();
            //////////////////        string dizayn74 = mysqlrdrprint["tbl_adisyon_dizayn_74"].ToString();
            //////////////////        string dizayn75 = mysqlrdrprint["tbl_adisyon_dizayn_75"].ToString();
            //////////////////        string dizayn76 = mysqlrdrprint["tbl_adisyon_dizayn_76"].ToString();
            //////////////////        string dizayn77 = mysqlrdrprint["tbl_adisyon_dizayn_77"].ToString();
            //////////////////        string dizayn78 = mysqlrdrprint["tbl_adisyon_dizayn_78"].ToString();
            //////////////////        string dizayn79 = mysqlrdrprint["tbl_adisyon_dizayn_79"].ToString();
            //////////////////        string dizayn80 = mysqlrdrprint["tbl_adisyon_dizayn_80"].ToString();
            //////////////////        string dizayn81 = mysqlrdrprint["tbl_adisyon_dizayn_81"].ToString();
            //////////////////        string dizayn82 = mysqlrdrprint["tbl_adisyon_dizayn_82"].ToString();
            //////////////////        string dizayn83 = mysqlrdrprint["tbl_adisyon_dizayn_83"].ToString();
            //////////////////        string dizayn84 = mysqlrdrprint["tbl_adisyon_dizayn_84"].ToString();
            //////////////////        string dizayn90 = mysqlrdrprint["tbl_adisyon_dizayn_90"].ToString();
            //////////////////        string dizayn91 = mysqlrdrprint["tbl_adisyon_dizayn_91"].ToString();
            //////////////////        string dizayn92 = mysqlrdrprint["tbl_adisyon_dizayn_92"].ToString();
            //////////////////        string dizayn93 = mysqlrdrprint["tbl_adisyon_dizayn_93"].ToString();
            //////////////////        string dizayn94 = mysqlrdrprint["tbl_adisyon_dizayn_94"].ToString();
            //////////////////        string dizayn95 = mysqlrdrprint["tbl_adisyon_dizayn_95"].ToString();
            //////////////////        string dizayn96 = mysqlrdrprint["tbl_adisyon_dizayn_96"].ToString();
            //////////////////        string dizayn97 = mysqlrdrprint["tbl_adisyon_dizayn_97"].ToString();
            //////////////////        string dizayn98 = mysqlrdrprint["tbl_adisyon_dizayn_98"].ToString();
            //////////////////        string dizayn99 = mysqlrdrprint["tbl_adisyon_dizayn_99"].ToString();
            //////////////////        string dizayn100 = mysqlrdrprint["tbl_adisyon_dizayn_100"].ToString();
            //////////////////        string dizayn101 = mysqlrdrprint["tbl_adisyon_dizayn_101"].ToString();
            //////////////////        #endregion
            //////////////////        StringFormat drawFormat = new StringFormat();
            //////////////////        drawFormat.FormatFlags = StringFormatFlags.DisplayFormatControl;
            //////////////////        #region adisyon bastırırlıyor
            //////////////////        Font font = new Font("arial", 9);//Times New Roman-Arial
            //////////////////        Brush siyah;
            //////////////////        siyah = Brushes.Black;
            //////////////////        sqlCon.Close();
            //////////////////        sqlCon.Open();
            //////////////////        SqlCommand mycmd3 = new SqlCommand("SELECT sum(odeme_tutar)as tutar FROM odeme_tbl where odeme_adisyon_no=@1 group by odeme_adisyon_no", sqlCon);
            //////////////////        mycmd3.Parameters.Clear();
            //////////////////        mycmd3.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;

            //////////////////        SqlDataReader mydr3 = mycmd3.ExecuteReader();
            //////////////////        if (mydr3.Read())
            //////////////////        {

            //////////////////            podenmis = mydr3["tutar"].ToString();

            //////////////////        }
            //////////////////        else
            //////////////////        {
            //////////////////            podenmis = "0";
            //////////////////        }

            //////////////////        sqlCon.Close();
            //////////////////        sqlCon.Open();
            //////////////////        SqlCommand mycmd33 = new SqlCommand("select sum(sip_temp_tutar) as toptoplam from sip_temp_tbl " +
            //////////////////    "where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'" +
            //////////////////    "group by sip_temp_adisyon_no", sqlCon);
            //////////////////        mycmd33.Parameters.Clear();
            //////////////////        mycmd33.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////////        SqlDataAdapter myadpt33 = new SqlDataAdapter(mycmd33);
            //////////////////        DataSet ds33 = new DataSet();
            //////////////////        myadpt33.Fill(ds33);
            //////////////////        DataRowCollection drc33 = ds33.Tables[0].Rows;
            //////////////////        int sayi33 = drc33.Count;
            //////////////////        if (sayi33 > 0)
            //////////////////        {

            //////////////////            foreach (DataRow dr33 in drc33)
            //////////////////            {


            //////////////////                ptoplam = dr33["toptoplam"].ToString();
            //////////////////                //pindirim = dr33["sip_detay_indirim_tutar"].ToString();
            //////////////////                label1.Text = ptoplam;
            //////////////////                //label1.Text = pindirim;
            //////////////////            }
            //////////////////        }
            //////////////////        SqlCommand mycmd1 = new SqlCommand("select kullanici_ad,sip_detay_tutar,masa_ad,sip_detay_alt_adisyon," +
            //////////////////    "sip_detay_adisyon_no,sip_detay_indirim_tutar,sip_detay_kuver_adet,sip_detay_acilis_tarih " +
            //////////////////    "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
            //////////////////    "inner join masa_tbl on masa_id=sip_detay_masa_id inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no " +
            //////////////////    "where sip_detay_adisyon_no=@1", sqlCon);
            //////////////////        mycmd1.Parameters.Clear();
            //////////////////        mycmd1.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////////        SqlDataAdapter myadpt1 = new SqlDataAdapter(mycmd1);
            //////////////////        DataSet ds1 = new DataSet();
            //////////////////        myadpt1.Fill(ds1);
            //////////////////        DataRowCollection drc1 = ds1.Tables[0].Rows;
            //////////////////        int sayi1 = drc1.Count;
            //////////////////        if (sayi1 > 0)
            //////////////////        {

            //////////////////            foreach (DataRow dr1 in drc1)
            //////////////////            {

            //////////////////                adkul = dr1["kullanici_ad"].ToString().Replace("ü", "u");
            //////////////////                adkul = dr1["kullanici_ad"].ToString().Replace("Ü", "U");
            //////////////////                adkul = adkul.Replace("ö", "o");
            //////////////////                adkul = adkul.Replace("Ö", "O");
            //////////////////                adkul = adkul.Replace("İ", "I");
            //////////////////                adkul = adkul.Replace("ı", "i");
            //////////////////                adkul = adkul.Replace("Ğ", "G");
            //////////////////                adkul = adkul.Replace("ğ", "g");
            //////////////////                adkul = adkul.Replace("Ş", "S");
            //////////////////                adkul = adkul.Replace("ş", "s");
            //////////////////                adkul = adkul.Replace("Ç", "C");
            //////////////////                adkul = adkul.Replace("ç", "c");

            //////////////////                pkuver = dr1["sip_detay_kuver_adet"].ToString();
            //////////////////                pgarson = adkul;
            //////////////////                pmasa = dr1["masa_ad"].ToString();
            //////////////////                // ptoplam = dr1["sip_detay_tutar"].ToString();
            //////////////////                pindirim = dr1["sip_detay_indirim_tutar"].ToString();
            //////////////////                //label1.Text = ptoplam;
            //////////////////                //label1.Text = pindirim;
            //////////////////            }
            //////////////////        }

            //////////////////        int y = 0;
            //////////////////        x2 = "55";
            //////////////////        y2 = "90";
            //////////////////        y1 = "210";
            //////////////////        e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            //////////////////        if (dizayn90 == "0")
            //////////////////        {
            //////////////////            e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, font, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
            //////////////////        }
            //////////////////        else
            //////////////////        {
            //////////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////////            e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, fontBold, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
            //////////////////        }
            //////////////////        e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), font, siyah, Convert.ToInt32(dizayn17) + 3, Convert.ToInt32(dizayn18) + 3);
            //////////////////        if (dizayn91 == "0")
            //////////////////        {
            //////////////////            e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
            //////////////////        }
            //////////////////        else
            //////////////////        {
            //////////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////////            e.Graphics.DrawString(dizayn11 + " " + pgarson, fontBold, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
            //////////////////        }
            //////////////////        ////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            //////////////////        if (dizayn92 == "0")
            //////////////////        {
            //////////////////            e.Graphics.DrawString(dizayn6 + " " + pmasa, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            //////////////////        }
            //////////////////        else
            //////////////////        {
            //////////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////////            e.Graphics.DrawString(dizayn6 + " " + pmasa, fontBold, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            //////////////////        }
            //////////////////        if (dizayn93 == "0")
            //////////////////        {
            //////////////////            e.Graphics.DrawString(dizayn16 + " " + pkuver, font, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
            //////////////////        }
            //////////////////        else
            //////////////////        {
            //////////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////////            e.Graphics.DrawString(dizayn16 + " " + pkuver, fontBold, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
            //////////////////        }
            //////////////////        if (dizayn94 == "0")
            //////////////////        {
            //////////////////            e.Graphics.DrawString(dizayn21, font, siyah, Convert.ToInt32(dizayn22), Convert.ToInt32(dizayn23));
            //////////////////        }
            //////////////////        else
            //////////////////        {
            //////////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////////            e.Graphics.DrawString(dizayn21 + " ", fontBold, siyah, Convert.ToInt32(dizayn22), Convert.ToInt32(dizayn23));
            //////////////////        }
            //////////////////        if (dizayn95 == "0")
            //////////////////        {
            //////////////////            e.Graphics.DrawString(dizayn26, font, siyah, Convert.ToInt32(dizayn27), Convert.ToInt32(dizayn28));
            //////////////////        }
            //////////////////        else
            //////////////////        {
            //////////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////////            e.Graphics.DrawString(dizayn26 + " ", fontBold, siyah, Convert.ToInt32(dizayn27), Convert.ToInt32(dizayn28));
            //////////////////        }
            //////////////////        if (dizayn96 == "0")
            //////////////////        {
            //////////////////            e.Graphics.DrawString(dizayn31, font, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
            //////////////////        }
            //////////////////        else
            //////////////////        {
            //////////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////////            e.Graphics.DrawString(dizayn31 + " ", fontBold, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
            //////////////////        }
            //////////////////        e.Graphics.DrawString("-----------------------------------------------------------------", font, siyah, 1, Convert.ToInt32(dizayn18) + 5, drawFormat);

            //////////////////        #region karısık olmadan bas
            //////////////////        sqlCon.Close();
            //////////////////        sqlCon.Open();
            //////////////////        SqlCommand mycmd = new SqlCommand("select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
            //////////////////            "sum(sip_temp_miktar)as toplam,sum(sip_temp_tutar)as tutartoplam,sip_temp_porsiyon from sip_temp_tbl " +
            //////////////////            "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 " +
            //////////////////            "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
            //////////////////            "sip_temp_alt_id,sip_temp_miktar,sip_temp_porsiyon order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar", sqlCon);
            //////////////////        mycmd.Parameters.Clear();
            //////////////////        mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////////        SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
            //////////////////        DataSet ds = new DataSet();
            //////////////////        myadpt.Fill(ds);
            //////////////////        DataRowCollection drc = ds.Tables[0].Rows;
            //////////////////        int sayi = drc.Count;
            //////////////////        if (sayi > 0)
            //////////////////        {
            //////////////////            y = Convert.ToInt32(dizayn63);
            //////////////////            foreach (DataRow dr in drc)
            //////////////////            {

            //////////////////                #region tüm ürünler bastırılıyo
            //////////////////                string ad = dr["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////////////                ad = dr["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////////////                ad = ad.Replace("ö", "o");
            //////////////////                ad = ad.Replace("Ö", "O");
            //////////////////                ad = ad.Replace("İ", "I");
            //////////////////                ad = ad.Replace("ı", "i");
            //////////////////                ad = ad.Replace("Ğ", "G");
            //////////////////                ad = ad.Replace("ğ", "g");
            //////////////////                ad = ad.Replace("Ş", "S");
            //////////////////                ad = ad.Replace("ş", "s");
            //////////////////                ad = ad.Replace("Ç", "C");
            //////////////////                ad = ad.Replace("ç", "c");
            //////////////////                string kontid = dr["sip_temp_stk_krt_id"].ToString();
            //////////////////                if (kontid == "1")
            //////////////////                {

            //////////////////                }
            //////////////////                else
            //////////////////                {
            //////////////////                    if (ad.Length > 15)
            //////////////////                    {
            //////////////////                        ad = ad.Substring(0, 15);
            //////////////////                    }
            //////////////////                    else
            //////////////////                    {
            //////////////////                        ad = ad;
            //////////////////                    }


            //////////////////                    //tooo = Math.Round(Convert.ToDecimal(dr["Tutar"].ToString()), 2);
            //////////////////                    //MessageBox.Show(Convert.ToString(Convert.ToDecimal(dr["Tutar"].ToString()).ToString("#,##0.00")));


            //////////////////                    string tip = "";
            //////////////////                    //if (Convert.ToInt32(dr["toplam"]) <= 0)
            //////////////////                    //{
            //////////////////                    //    tip = ".";
            //////////////////                    //}
            //////////////////                    //else
            //////////////////                    //{
            //////////////////                        tip = dr["toplam"].ToString();
            //////////////////                    //}
            //////////////////                    //if(dr["sip_temp_miktar"].ToString()=="1.00000")
            //////////////////                    //tip="1";
            //////////////////                    //else if(dr["sip_temp_miktar"].ToString()=="0.50000")
            //////////////////                    //tip="0,5";
            //////////////////                    //else if(dr["sip_temp_miktar"].ToString()=="1.50000")
            //////////////////                    //tip="1,5";
            //////////////////                    //else if(dr["sip_temp_miktar"].ToString()=="200000")
            //////////////////                    //tip="2";	
            //////////////////                    //else
            //////////////////                    //tip=".";
            //////////////////                        porsiyonmu = dr["sip_temp_porsiyon"].ToString();
            //////////////////                        if (porsiyonmu == "1")
            //////////////////                        {
            //////////////////                            pors = "prs";
            //////////////////                        }
            //////////////////                        else
            //////////////////                        {
            //////////////////                            pors = "";
            //////////////////                        }
            //////////////////                    e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            //////////////////                    e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            //////////////////                    if (tip == ".")
            //////////////////                    {
            //////////////////                        e.Graphics.DrawString(dr["toplam"].ToString(), font, siyah, Convert.ToInt32(dizayn64), y, drawFormat);
            //////////////////                    }
            //////////////////                    else
            //////////////////                    {
            //////////////////                        string toplam = dr["tutartoplam"].ToString();
            //////////////////                        toplam = Convert.ToString(Convert.ToDecimal(toplam).ToString("#,##0.00#"));
            //////////////////                        string miktar = dr["toplam"].ToString();
            //////////////////                        //if (miktar == "0.5")
            //////////////////                        //{
            //////////////////                        //    yazili = "-Yarım";
            //////////////////                        //}
            //////////////////                        //if (miktar == "1")
            //////////////////                        //{
            //////////////////                        //    yazili = "-Bir";
            //////////////////                        //}
            //////////////////                        //if (miktar == "1.5")
            //////////////////                        //{
            //////////////////                        //    yazili = "-Bir Buçuk";
            //////////////////                        //}
            //////////////////                        //if (miktar == "2")
            //////////////////                        //{
            //////////////////                        //    yazili = "-Duble";
            //////////////////                        //}
            //////////////////                        porsiyon = dr["sip_temp_miktar"].ToString();
            //////////////////                        porsiyon = Convert.ToString(Convert.ToDecimal(porsiyon).ToString("#,##0.##"));
            //////////////////                        miktar = Convert.ToString(Convert.ToDecimal(miktar).ToString("#,##0.##"));
            //////////////////                        e.Graphics.DrawString(miktar+" "+pors+" X ", font, siyah, Convert.ToInt32(dizayn64), y);
            //////////////////                        e.Graphics.DrawString(toplam, font, siyah, Convert.ToInt32(dizayn66), y);
            //////////////////                    }
            //////////////////                    #region ekstra ozellik ekleye bakılıyor
            //////////////////                    sqlCon.Close();
            //////////////////                    sqlCon.Open();
            //////////////////                    SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
            //////////////////                        "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2", sqlCon);
            //////////////////                    mycmd7.Parameters.Clear();
            //////////////////                    mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////////////                    mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////////                    SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
            //////////////////                    DataSet ds7 = new DataSet();
            //////////////////                    myadpt7.Fill(ds7);
            //////////////////                    DataRowCollection drc7 = ds7.Tables[0].Rows;
            //////////////////                    int sayi7 = drc7.Count;
            //////////////////                    if (sayi7 > 0)
            //////////////////                    {

            //////////////////                        foreach (DataRow dr7 in drc7)
            //////////////////                        {
            //////////////////                            string ozelad1;
            //////////////////                            if (dr7["ekstra_ad"].ToString().Length > 20)
            //////////////////                                ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
            //////////////////                            else
            //////////////////                                ozelad1 = dr7["ekstra_ad"].ToString();
            //////////////////                            e.Graphics.DrawString(ozelad1, font, siyah, 20, y + 5);
            //////////////////                            y = y + 5;

            //////////////////                        }
            //////////////////                    }
            //////////////////                    y = y + Convert.ToInt32(dizayn68);
            //////////////////                    sqlCon.Close();
            //////////////////                    sqlCon.Open();
            //////////////////                    //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////////////                    SqlCommand mycmd2 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id,"+
            //////////////////                        "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad,"+
            //////////////////                        "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where "+
            //////////////////                        "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 "+
            //////////////////                        "and ekstra_mlzm_ekle_sip_temp_id=@2", sqlCon);
            //////////////////                    mycmd2.Parameters.Clear();
            //////////////////                    mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////////////                    mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////////////                    mycmd2.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////////                    SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            //////////////////                    DataSet ds2 = new DataSet();
            //////////////////                    myadpt2.Fill(ds2);
            //////////////////                    DataRowCollection drc2 = ds2.Tables[0].Rows;
            //////////////////                    int sayi2 = drc2.Count;
            //////////////////                    if (sayi2 > 0)
            //////////////////                    {
            //////////////////                        #region urun ozellik kayıt ediliyo
            //////////////////                        foreach (DataRow dr2 in drc2)
            //////////////////                        {

            //////////////////                            ad = dr2["malzemeAd"].ToString().Replace("ü", "u");
            //////////////////                            ad = dr2["malzemeAd"].ToString().Replace("Ü", "U");
            //////////////////                            ad = ad.Replace("ö", "o");
            //////////////////                            ad = ad.Replace("Ö", "O");
            //////////////////                            ad = ad.Replace("İ", "I");
            //////////////////                            ad = ad.Replace("ı", "i");
            //////////////////                            ad = ad.Replace("Ğ", "G");
            //////////////////                            ad = ad.Replace("ğ", "g");
            //////////////////                            ad = ad.Replace("Ş", "S");
            //////////////////                            ad = ad.Replace("ş", "s");
            //////////////////                            ad = ad.Replace("Ç", "C");
            //////////////////                            ad = ad.Replace("ç", "c");
            //////////////////                            string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            //////////////////                            string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            //////////////////                            if (ad.Length > 25)
            //////////////////                                ad = ad.Substring(0, 25);
            //////////////////                            else
            //////////////////                                ad = ad;
            //////////////////                            e.Graphics.DrawString(ad+" "+miktar+"X"+tutar, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            //////////////////                            y = y + Convert.ToInt32(dizayn68);


            //////////////////                        }
            //////////////////                        #endregion
            //////////////////                    }

            //////////////////                    #endregion
            //////////////////                    //#region ekstra ozellik ekleye bakılıyor
            //////////////////                    //sqlCon.Close();
            //////////////////                    //sqlCon.Open();
            //////////////////                    //SqlCommand mycmd71 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
            //////////////////                    //    "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2", sqlCon);
            //////////////////                    //mycmd71.Parameters.Clear();
            //////////////////                    //mycmd71.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////////////                    //mycmd71.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////////                    //SqlDataAdapter myadpt71 = new SqlDataAdapter(mycmd7);
            //////////////////                    //DataSet ds71 = new DataSet();
            //////////////////                    //myadpt71.Fill(ds71);
            //////////////////                    //DataRowCollection drc71 = ds71.Tables[0].Rows;
            //////////////////                    //int sayi71 = drc71.Count;
            //////////////////                    //if (sayi71 > 0)
            //////////////////                    //{

            //////////////////                    //    foreach (DataRow dr71 in drc71)
            //////////////////                    //    {
            //////////////////                    //        string ozelad1;
            //////////////////                    //        if (dr71["ekstra_ad"].ToString().Length > 20)
            //////////////////                    //            ozelad1 = dr71["ekstra_ad"].ToString().Substring(0, 20);
            //////////////////                    //        else
            //////////////////                    //            ozelad1 = dr71["ekstra_ad"].ToString();
            //////////////////                    //        e.Graphics.DrawString(ozelad1, font, siyah, 20, y + 5);
            //////////////////                    //        y = y + 5;

            //////////////////                    //    }
            //////////////////                    //}
            //////////////////                    //#endregion
            //////////////////                    y = y + Convert.ToInt32(dizayn68);

            //////////////////                #endregion

            //////////////////                }
            //////////////////            }
            //////////////////        #endregion
            //////////////////            #region karısık bas
            //////////////////            sqlCon.Close();
            //////////////////            sqlCon.Open();
            //////////////////            SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
            //////////////////            " where sip_temp_adisyon_no=@1  and sip_temp_stk_krt_id='1' group by sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar", sqlCon);
            //////////////////            mycmd11.Parameters.Clear();
            //////////////////            mycmd11.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////////            SqlDataAdapter myadpt11 = new SqlDataAdapter(mycmd11);
            //////////////////            DataSet ds11 = new DataSet();
            //////////////////            myadpt11.Fill(ds11);
            //////////////////            DataRowCollection drc11 = ds11.Tables[0].Rows;
            //////////////////            int sayi11 = drc11.Count;
            //////////////////            if (sayi11 > 0)
            //////////////////            {
            //////////////////                if (y <= Convert.ToInt32(dizayn63))
            //////////////////                    y = Convert.ToInt32(dizayn63);
            //////////////////                foreach (DataRow dr11 in drc11)
            //////////////////                {
            //////////////////                    #region tüm ürünler bastırılıyo
            //////////////////                    string ad11;
            //////////////////                    ad11 = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////////////                    ad11 = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////////////                    ad11 = ad11.Replace("ö", "o");
            //////////////////                    ad11 = ad11.Replace("Ö", "O");
            //////////////////                    ad11 = ad11.Replace("İ", "I");
            //////////////////                    ad11 = ad11.Replace("ı", "i");
            //////////////////                    ad11 = ad11.Replace("Ğ", "G");
            //////////////////                    ad11 = ad11.Replace("ğ", "g");
            //////////////////                    ad11 = ad11.Replace("Ş", "S");
            //////////////////                    ad11 = ad11.Replace("ş", "s");
            //////////////////                    ad11 = ad11.Replace("Ç", "C");
            //////////////////                    ad11 = ad11.Replace("ç", "c");
            //////////////////                    if (ad11.Length > 15)
            //////////////////                        ad11 = ad11.Substring(0, 15);
            //////////////////                    else
            //////////////////                        ad11 = ad11;

            //////////////////                    e.Graphics.DrawString(ad11, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            //////////////////                    // buradan iti baren adisyonda krışığın alt kısmı basılıyor
            //////////////////                    sqlCon.Close();
            //////////////////                    sqlCon.Open();
            //////////////////                    sqlCom.CommandText = "select * from stk_krt_tbl inner join sip_temp_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_alt_id=@1";
            //////////////////                    sqlCom.Parameters.Clear();
            //////////////////                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["stk_krt_id"].ToString();
            //////////////////                    SqlDataAdapter myadptkar = new SqlDataAdapter(sqlCom);
            //////////////////                    DataSet dskar = new DataSet();
            //////////////////                    myadptkar.Fill(dskar);
            //////////////////                    DataRowCollection drckar = dskar.Tables[0].Rows;
            //////////////////                    int sayikar = drckar.Count;
            //////////////////                    if (sayikar > 0)
            //////////////////                    {

            //////////////////                        foreach (DataRow drkar in drckar)
            //////////////////                        {
            //////////////////                            string adkar;
            //////////////////                            adkar = drkar["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////////////                            adkar = drkar["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////////////                            adkar = adkar.Replace("ö", "o");
            //////////////////                            adkar = adkar.Replace("Ö", "O");
            //////////////////                            adkar = adkar.Replace("İ", "I");
            //////////////////                            adkar = adkar.Replace("ı", "i");
            //////////////////                            adkar = adkar.Replace("Ğ", "G");
            //////////////////                            adkar = adkar.Replace("ğ", "g");
            //////////////////                            adkar = adkar.Replace("Ş", "S");
            //////////////////                            adkar = adkar.Replace("ş", "s");
            //////////////////                            adkar = adkar.Replace("Ç", "C");
            //////////////////                            adkar = adkar.Replace("ç", "c");
            //////////////////                            if (adkar.Length > 25)
            //////////////////                                adkar = adkar.Substring(0, 25);
            //////////////////                            else
            //////////////////                                adkar = adkar;

            //////////////////                            e.Graphics.DrawString(adkar, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            //////////////////                            e.Graphics.DrawString(string.Format(" {0}    {1,5:#,###.##;-#,###.##}", "", Convert.ToDecimal(drkar["sip_temp_tutar"].ToString()).ToString("#,##0.00")), font, siyah, Convert.ToInt32(dizayn66), y, drawFormat);
            //////////////////                            y = y + Convert.ToInt32(dizayn68);
            //////////////////                            #region ekstra ozellik ekleye bakılıyor
            //////////////////                            sqlCon.Close();
            //////////////////                            sqlCon.Open();
            //////////////////                            SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
            //////////////////                                "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2", sqlCon);
            //////////////////                            mycmd7.Parameters.Clear();
            //////////////////                            mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////////////                            mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////////                            SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
            //////////////////                            DataSet ds7 = new DataSet();
            //////////////////                            myadpt7.Fill(ds7);
            //////////////////                            DataRowCollection drc7 = ds7.Tables[0].Rows;
            //////////////////                            int sayi7 = drc7.Count;
            //////////////////                            if (sayi7 > 0)
            //////////////////                            {

            //////////////////                                foreach (DataRow dr7 in drc7)
            //////////////////                                {
            //////////////////                                    string ozelad1;
            //////////////////                                    if (dr7["ekstra_ad"].ToString().Length > 20)
            //////////////////                                        ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
            //////////////////                                    else
            //////////////////                                        ozelad1 = dr7["ekstra_ad"].ToString();
            //////////////////                                    e.Graphics.DrawString(ozelad1, font, siyah, 20, y + 5);
            //////////////////                                    y = y + 5;

            //////////////////                                }
            //////////////////                            }
            //////////////////                            y = y + Convert.ToInt32(dizayn68);

            //////////////////                            sqlCon.Close();
            //////////////////                            sqlCon.Open();
            //////////////////                            SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////////////                            mycmd2.Parameters.Clear();
            //////////////////                            mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

            //////////////////                            SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            //////////////////                            DataSet ds2 = new DataSet();
            //////////////////                            myadpt2.Fill(ds2);
            //////////////////                            DataRowCollection drc2 = ds2.Tables[0].Rows;
            //////////////////                            int sayi2 = drc2.Count;
            //////////////////                            if (sayi2 > 0)
            //////////////////                            {
            //////////////////                                #region urun ozellik kayıt ediliyo
            //////////////////                                foreach (DataRow dr2 in drc2)
            //////////////////                                {
            //////////////////                                    string ad = "";
            //////////////////                                    ad = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////////////                                    ad = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////////////                                    ad = ad.Replace("ö", "o");
            //////////////////                                    ad = ad.Replace("Ö", "O");
            //////////////////                                    ad = ad.Replace("İ", "I");
            //////////////////                                    ad = ad.Replace("ı", "i");
            //////////////////                                    ad = ad.Replace("Ğ", "G");
            //////////////////                                    ad = ad.Replace("ğ", "g");
            //////////////////                                    ad = ad.Replace("Ş", "S");
            //////////////////                                    ad = ad.Replace("ş", "s");
            //////////////////                                    ad = ad.Replace("Ç", "C");
            //////////////////                                    ad = ad.Replace("ç", "c");
            //////////////////                                    if (ad.Length > 25)
            //////////////////                                        ad = ad.Substring(0, 25);
            //////////////////                                    else
            //////////////////                                        ad = ad;
            //////////////////                                    e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
            //////////////////                                    y = y + Convert.ToInt32(dizayn68);


            //////////////////                                }
            //////////////////                                #endregion
            //////////////////                            }

            //////////////////                            #endregion
            //////////////////                        }
            //////////////////                    }




            //////////////////                    sqlCon.Close();
            //////////////////                    sqlCon.Open();
            //////////////////                    SqlCommand mycmd12 = new SqlCommand("select * from sip_temp_alt_tbl inner join stk_krt_tbl on sip_temp_alt_stk_krt_id=stk_krt_id  where sip_temp_alt_ust_id=@1", sqlCon);
            //////////////////                    mycmd12.Parameters.Clear();
            //////////////////                    mycmd12.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            //////////////////                    //string s = dr11["sip_temp_stk_krt_id"].ToString();
            //////////////////                    //s = s;
            //////////////////                    SqlDataAdapter myadpt12 = new SqlDataAdapter(mycmd12);
            //////////////////                    DataSet ds12 = new DataSet();
            //////////////////                    myadpt12.Fill(ds12);
            //////////////////                    DataRowCollection drc12 = ds12.Tables[0].Rows;
            //////////////////                    int sayi12 = drc12.Count;
            //////////////////                    if (sayi12 > 0)
            //////////////////                    {
            //////////////////                        #region urun ozellik kayıt ediliyo
            //////////////////                        foreach (DataRow dr12 in drc12)
            //////////////////                        {

            //////////////////                            ad11 = dr12["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////////////                            ad11 = dr12["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////////////                            ad11 = ad11.Replace("ö", "o");
            //////////////////                            ad11 = ad11.Replace("Ö", "O");
            //////////////////                            ad11 = ad11.Replace("İ", "I");
            //////////////////                            ad11 = ad11.Replace("ı", "i");
            //////////////////                            ad11 = ad11.Replace("Ğ", "G");
            //////////////////                            ad11 = ad11.Replace("ğ", "g");
            //////////////////                            ad11 = ad11.Replace("Ş", "S");
            //////////////////                            ad11 = ad11.Replace("ş", "s");
            //////////////////                            ad11 = ad11.Replace("Ç", "C");
            //////////////////                            ad11 = ad11.Replace("ç", "c");
            //////////////////                            if (ad11.Length > 25)
            //////////////////                                ad11 = ad11.Substring(0, 25);
            //////////////////                            else
            //////////////////                                ad11 = ad11;
            //////////////////                            e.Graphics.DrawString(ad11, font, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
            //////////////////                            string karmiktar = dr12["sip_temp_alt_miktar"].ToString();
            //////////////////                            karmiktar = Convert.ToString(Convert.ToDecimal(karmiktar).ToString("#,##0.##"));
            //////////////////                            string kartutar = dr12["sip_temp_alt_tutar"].ToString();
            //////////////////                            //if (karmiktar == "0.5")
            //////////////////                            //{
            //////////////////                            //    karyazili = "- Yarım";
            //////////////////                            //}
            //////////////////                            //if (karmiktar == "1")
            //////////////////                            //{
            //////////////////                            //    karyazili = "- Bir";
            //////////////////                            //}
            //////////////////                            //if (karmiktar == "1.5")
            //////////////////                            //{
            //////////////////                            //    karyazili = "- Bir Buçuk";
            //////////////////                            //}
            //////////////////                            //if (karmiktar == "2")
            //////////////////                            //{
            //////////////////                            //    karyazili = "- Duble";
            //////////////////                            //}
            //////////////////                            //else
            //////////////////                            //{
            //////////////////                            //    karyazili = "";
            //////////////////                            //}
            //////////////////                            kartutar = Convert.ToString(Convert.ToDecimal(kartutar).ToString("#,##0.00#"));
            //////////////////                            e.Graphics.DrawString(karmiktar+ " X ", font, siyah, Convert.ToInt32(dizayn64), y + 5);
            //////////////////                            e.Graphics.DrawString(kartutar, font, siyah, Convert.ToInt32(dizayn66), y + 5);
            //////////////////                            #region ekstra ozellik ekleye bakılıyor
            //////////////////                            sqlCon.Close();
            //////////////////                            sqlCon.Open();
            //////////////////                            SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id where ekstra_ekle_stk_krt_id=@1", sqlCon);
            //////////////////                            mycmd7.Parameters.Clear();
            //////////////////                            mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////////////                            SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
            //////////////////                            DataSet ds7 = new DataSet();
            //////////////////                            myadpt7.Fill(ds7);
            //////////////////                            DataRowCollection drc7 = ds7.Tables[0].Rows;
            //////////////////                            int sayi7 = drc7.Count;
            //////////////////                            if (sayi7 > 0)
            //////////////////                            {

            //////////////////                                foreach (DataRow dr7 in drc7)
            //////////////////                                {
            //////////////////                                    string ozelad1;
            //////////////////                                    if (dr7["ekstra_ad"].ToString().Length > 20)
            //////////////////                                        ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
            //////////////////                                    else
            //////////////////                                        ozelad1 = dr7["ekstra_ad"].ToString();
            //////////////////                                    e.Graphics.DrawString(ozelad1, font, siyah, 20, y);
            //////////////////                                    y = y + 5;

            //////////////////                                }
            //////////////////                            }
            //////////////////                            sqlCon.Close();
            //////////////////                    sqlCon.Open();
            //////////////////                    //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////////////                    SqlCommand mycmd2 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id,"+
            //////////////////                        "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad,"+
            //////////////////                        "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where "+
            //////////////////                        "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 "+
            //////////////////                        "and ekstra_mlzm_ekle_sip_temp_id=@2", sqlCon);
            //////////////////                    mycmd2.Parameters.Clear();
            //////////////////                    mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////////////                    mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            //////////////////                    mycmd2.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////////                    SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            //////////////////                    DataSet ds2 = new DataSet();
            //////////////////                    myadpt2.Fill(ds2);
            //////////////////                    DataRowCollection drc2 = ds2.Tables[0].Rows;
            //////////////////                    int sayi2 = drc2.Count;
            //////////////////                    if (sayi2 > 0)
            //////////////////                    {
            //////////////////                        #region urun ozellik kayıt ediliyo
            //////////////////                        foreach (DataRow dr2 in drc2)
            //////////////////                        {
            //////////////////                            string ad = "";
            //////////////////                            ad = dr2["malzemeAd"].ToString().Replace("ü", "u");
            //////////////////                            ad = dr2["malzemeAd"].ToString().Replace("Ü", "U");
            //////////////////                            ad = ad.Replace("ö", "o");
            //////////////////                            ad = ad.Replace("Ö", "O");
            //////////////////                            ad = ad.Replace("İ", "I");
            //////////////////                            ad = ad.Replace("ı", "i");
            //////////////////                            ad = ad.Replace("Ğ", "G");
            //////////////////                            ad = ad.Replace("ğ", "g");
            //////////////////                            ad = ad.Replace("Ş", "S");
            //////////////////                            ad = ad.Replace("ş", "s");
            //////////////////                            ad = ad.Replace("Ç", "C");
            //////////////////                            ad = ad.Replace("ç", "c");
            //////////////////                            string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            //////////////////                            string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            //////////////////                            if (ad.Length > 25)
            //////////////////                                ad = ad.Substring(0, 25);
            //////////////////                            else
            //////////////////                                ad = ad;
            //////////////////                            e.Graphics.DrawString(ad + " " + miktar + "X" + tutar, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            //////////////////                            y = y + Convert.ToInt32(dizayn68);


            //////////////////                        }
            //////////////////                    }
            //////////////////                        #endregion
            //////////////////                            y = y + Convert.ToInt32(dizayn68);

            //////////////////                            sqlCon.Close();
            //////////////////                            sqlCon.Open();
            //////////////////                            SqlCommand mycmd22 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////////////                            mycmd22.Parameters.Clear();
            //////////////////                            mycmd22.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

            //////////////////                            SqlDataAdapter myadpt22 = new SqlDataAdapter(mycmd22);
            //////////////////                            DataSet ds22 = new DataSet();
            //////////////////                            myadpt2.Fill(ds22);
            //////////////////                            DataRowCollection drc22 = ds22.Tables[0].Rows;
            //////////////////                            int sayi22 = drc22.Count;
            //////////////////                            if (sayi22 > 0)
            //////////////////                            {
            //////////////////                                #region urun ozellik kayıt ediliyo
            //////////////////                                foreach (DataRow dr22 in drc22)
            //////////////////                                {
            //////////////////                                    string ad = "";
            //////////////////                                    ad = dr22["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////////////                                    ad = dr22["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////////////                                    ad = ad.Replace("ö", "o");
            //////////////////                                    ad = ad.Replace("Ö", "O");
            //////////////////                                    ad = ad.Replace("İ", "I");
            //////////////////                                    ad = ad.Replace("ı", "i");
            //////////////////                                    ad = ad.Replace("Ğ", "G");
            //////////////////                                    ad = ad.Replace("ğ", "g");
            //////////////////                                    ad = ad.Replace("Ş", "S");
            //////////////////                                    ad = ad.Replace("ş", "s");
            //////////////////                                    ad = ad.Replace("Ç", "C");
            //////////////////                                    ad = ad.Replace("ç", "c");
            //////////////////                                    if (ad.Length > 25)
            //////////////////                                        ad = ad.Substring(0, 25);
            //////////////////                                    else
            //////////////////                                        ad = ad;
            //////////////////                                    e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            //////////////////                                    y = y + Convert.ToInt32(dizayn68);


            //////////////////                                }
            //////////////////                                #endregion
            //////////////////                            }

            //////////////////                            #endregion
            //////////////////                            #region ozellik ekleye bakılıyor
            //////////////////                            sqlCon.Close();
            //////////////////                            sqlCon.Open();
            //////////////////                            SqlCommand mycmd13 = new SqlCommand("select * from tbl_ozellik_ekle inner join stk_krt_tbl on stk_krt_id=tbl_ozellik_ekle_urun_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////////////                            mycmd13.Parameters.Clear();
            //////////////////                            mycmd13.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////////////                            SqlDataAdapter myadpt13 = new SqlDataAdapter(mycmd13);
            //////////////////                            DataSet ds13 = new DataSet();
            //////////////////                            myadpt13.Fill(ds13);
            //////////////////                            DataRowCollection drc13 = ds13.Tables[0].Rows;
            //////////////////                            int sayi13 = drc13.Count;
            //////////////////                            if (sayi13 > 0)
            //////////////////                            {

            //////////////////                                foreach (DataRow dr13 in drc13)
            //////////////////                                {
            //////////////////                                    string ozelad;
            //////////////////                                    if (dr13["stk_krt_ad"].ToString().Length > 20)
            //////////////////                                        ozelad = dr13["stk_krt_ad"].ToString().Substring(0, 20);
            //////////////////                                    else
            //////////////////                                        ozelad = dr13["stk_krt_ad"].ToString();
            //////////////////                                    e.Graphics.DrawString(ozelad, font, siyah, 10, y);
            //////////////////                                    e.Graphics.DrawString("1", font, siyah, 50, y);
            //////////////////                                    e.Graphics.DrawString(dr13["tbl_ozellik_ekle_durum"].ToString(), font, siyah, 55, y);
            //////////////////                                    y = y + 5;

            //////////////////                                }
            //////////////////                            }

            //////////////////                            #endregion
            //////////////////                            y = y + Convert.ToInt32(dizayn68);

            //////////////////                        }
            //////////////////                        #endregion
            //////////////////                    }

            //////////////////                    #endregion

            //////////////////                }
            //////////////////            }
            //////////////////            #endregion
            //////////////////            e.Graphics.PageUnit = GraphicsUnit.Millimeter;

            //////////////////            font = new Font("Times New Roman", 9);
            //////////////////            e.Graphics.DrawString("--------------------------------------------------------------------------", font, siyah, Convert.ToInt32(dizayn43) - 6, y, drawFormat);
            //////////////////            y = y + Convert.ToInt32(dizayn68);
            //////////////////            if (dizayn98 == "0")
            //////////////////            {
            //////////////////                e.Graphics.DrawString(dizayn42, font, siyah, Convert.ToInt32(dizayn43), Convert.ToInt32(dizayn43), drawFormat);
            //////////////////            }
            //////////////////            else
            //////////////////            {
            //////////////////                Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////////                e.Graphics.DrawString(dizayn42 + " ", fontBold, siyah, Convert.ToInt32(dizayn43), Convert.ToInt32(dizayn43), drawFormat);
            //////////////////            }
            //////////////////            if (ptoplam != "")
            //////////////////                ptoplam = Convert.ToString(Convert.ToDecimal(ptoplam).ToString("#,##0.00"));
            //////////////////            e.Graphics.DrawString(ptoplam, font, siyah, Convert.ToInt32(dizayn45), y, drawFormat);
            //////////////////            if (pindirim != "0")
            //////////////////            {
            //////////////////                y = y + Convert.ToInt32(dizayn68);
            //////////////////                if (dizayn99 == "0")
            //////////////////                {
            //////////////////                    e.Graphics.DrawString(dizayn47, font, siyah, Convert.ToInt32(dizayn48), y+Convert.ToInt32(dizayn49), drawFormat);
            //////////////////                }
            //////////////////                else
            //////////////////                {
            //////////////////                    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////////                    e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
            //////////////////                }
                            
            //////////////////                if (pindirim != "")
            //////////////////                    pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
            //////////////////                e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn45), y, drawFormat);
            //////////////////            }
            //////////////////            if (podenmis != "0")
            //////////////////            {
            //////////////////                y = y + Convert.ToInt32(dizayn68);
            //////////////////                if (dizayn100 == "0")
            //////////////////                {
            //////////////////                    e.Graphics.DrawString(dizayn52, font, siyah, Convert.ToInt32(dizayn53)+4, y, drawFormat);
            //////////////////                }
            //////////////////                else
            //////////////////                {
            //////////////////                    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////////                    e.Graphics.DrawString(dizayn52 + " ", fontBold, siyah, Convert.ToInt32(dizayn53)+4, y, drawFormat);
            //////////////////                }
                            
            //////////////////                if (podenmis != "")
            //////////////////                    podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
            //////////////////                e.Graphics.DrawString(podenmis, font, siyah, Convert.ToInt32(dizayn55)+4, y, drawFormat);
            //////////////////            }
            //////////////////            string podenecek;
            //////////////////            podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim)));
            //////////////////            y = y + Convert.ToInt32(dizayn68);
            //////////////////            if (dizayn101 == "0")
            //////////////////            {
            //////////////////                e.Graphics.DrawString(dizayn57, font, siyah, Convert.ToInt32(dizayn58) , y , drawFormat);
            //////////////////            }
            //////////////////            else
            //////////////////            {
            //////////////////                Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////////                e.Graphics.DrawString(dizayn57 + " ", fontBold, siyah, Convert.ToInt32(dizayn58) , y , drawFormat);
            //////////////////            }

            //////////////////            if (podenecek != "")
            //////////////////                podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
            //////////////////            e.Graphics.DrawString(podenecek, font, siyah, Convert.ToInt32(dizayn60), y, drawFormat);

            //////////////////            e.Graphics.DrawString("Ödenecek Tutar($)", font, siyah, Convert.ToInt32(dizayn58), y + 5, drawFormat);
            //////////////////            e.Graphics.DrawString("Ödenecek Tutar(€)", font, siyah, Convert.ToInt32(dizayn58), y + 10, drawFormat);
            //////////////////            e.Graphics.DrawString(lblDolar.Text, font, siyah, Convert.ToInt32(dizayn60), y + 5, drawFormat);
            //////////////////            e.Graphics.DrawString(lblEuro.Text, font, siyah, Convert.ToInt32(dizayn60), y + 10, drawFormat);
            //////////////////            y = y + 10;
                       
            //////////////////            y = y + Convert.ToInt32(dizayn68);
            //////////////////            if (dizayn96 == "0")
            //////////////////            {
            //////////////////                e.Graphics.DrawString(dizayn39, font, siyah, Convert.ToInt32(dizayn40), y+10, drawFormat);
            //////////////////            }
            //////////////////            else
            //////////////////            {
            //////////////////                Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////////                e.Graphics.DrawString(dizayn39 + " ", fontBold, siyah, Convert.ToInt32(dizayn40), y+10, drawFormat);
            //////////////////            }
            //////////////////            y = y + Convert.ToInt32(dizayn68);
            //////////////////            if (dizayn97 == "0")
            //////////////////            {
            //////////////////                e.Graphics.DrawString(dizayn36, font, siyah, Convert.ToInt32(dizayn37), y, drawFormat);
            //////////////////            }
            //////////////////            else
            //////////////////            {
            //////////////////                Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////////////                e.Graphics.DrawString(dizayn36 + " ", fontBold, siyah, Convert.ToInt32(dizayn37), y, drawFormat);
            //////////////////            }
            //////////////////            #endregion

            //////////////////            sqlCon.Close();
            //////////////////            sqlCon.Open();
            //////////////////            SqlCommand mycmd27 = new SqlCommand("update sip_detay_tbl set sip_detay_alt_adisyon='1' " +
            //////////////////            "where sip_detay_adisyon_no=@1", sqlCon);
            //////////////////            mycmd27.Parameters.Clear();
            //////////////////            mycmd27.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////////////            SqlDataAdapter myadpt27 = new SqlDataAdapter(mycmd27);
            //////////////////            this.Close();

            //////////////////        }
            //////////////////    }
            //////////////////}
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
                    #region adisyon bastırırlıyor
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
                    Font font = new Font("Courier New", Convert.ToInt32(dizayn102));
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
                    StringFormat sfSolBaslik = new StringFormat();
                    sfSolBaslik.Alignment = StringAlignment.Near;
                    float hyBas = 2f;
                    const float hxBas = 1f;
                    float satirBas = Math.Max(3.5f, Convert.ToInt32(dizayn102) * 0.38f);
                    string firmaBas = AdisyonFirmaAdiOku();
                    if (!string.IsNullOrWhiteSpace(firmaBas))
                    {
                        Font fontFirma = new Font("Courier New", Convert.ToInt32(dizayn102) + 1, FontStyle.Bold);
                        e.Graphics.DrawString(firmaBas.Trim(), fontFirma, siyah, hxBas, hyBas, sfSolBaslik);
                        fontFirma.Dispose();
                        hyBas += satirBas + 0.5f;
                    }
                    if (dizayn90 == "0")
                        e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, font, siyah, hxBas, hyBas, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, fontBold, siyah, hxBas, hyBas, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    hyBas += satirBas;
                    if (dizayn92 == "0")
                        e.Graphics.DrawString(dizayn6 + " " + pmasa, font, siyah, hxBas, hyBas, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn6 + " " + pmasa, fontBold, siyah, hxBas, hyBas, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    hyBas += satirBas;
                    if (dizayn91 == "0")
                        e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, hxBas, hyBas, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn11 + " " + pgarson, fontBold, siyah, hxBas, hyBas, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    hyBas += satirBas;
                    if (dizayn93 == "0")
                        e.Graphics.DrawString(dizayn16 + " " + pkuver, font, siyah, hxBas, hyBas, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn16 + " " + pkuver, fontBold, siyah, hxBas, hyBas, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    hyBas += satirBas;
                    e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), font, siyah, hxBas, hyBas, sfSolBaslik);
                    hyBas += satirBas + 0.5f;
                    e.Graphics.DrawString("-----------------------------------------------------------------", font, siyah, hxBas, hyBas, sfSolBaslik);
                    hyBas += 2.5f;
                    float yHdr = hyBas;
                    if (dizayn94 == "0")
                        e.Graphics.DrawString(dizayn21, font, siyah, Convert.ToInt32(dizayn22), yHdr, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn21 + " ", fontBold, siyah, Convert.ToInt32(dizayn22), yHdr, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    if (dizayn95 == "0")
                        e.Graphics.DrawString(dizayn26, font, siyah, Convert.ToInt32(dizayn27), yHdr, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn26 + " ", fontBold, siyah, Convert.ToInt32(dizayn27), yHdr, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    if (dizayn96 == "0")
                        e.Graphics.DrawString(dizayn31, font, siyah, Convert.ToInt32(dizayn32), yHdr, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn31 + " ", fontBold, siyah, Convert.ToInt32(dizayn32), yHdr, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    hyBas = yHdr + satirBas + 1f;
                    e.Graphics.DrawString("-----------------------------------------------------------------", font, siyah, hxBas, hyBas, sfSolBaslik);
                    hyBas += 2.5f;
                    y = Math.Max((int)Math.Ceiling((double)hyBas), Convert.ToInt32(dizayn63));
                    Font font2 = new Font("Courier New", Convert.ToInt32(dizayn103));
                    #region karısık olmadan bas
                    sqlCon.Close();
                    sqlCon.Open();
                    //SqlCommand mycmd = new SqlCommand("select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
                    //    "sum(sip_temp_miktar)as toplam,sum(sip_temp_tutar)as tutartoplam from sip_temp_tbl " +
                    //    "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 " +
                    //    "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
                    //    "sip_temp_alt_id,sip_temp_miktar order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar", sqlCon);
                    SqlCommand mycmd = new SqlCommand(
                        "select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_miktar,sip_temp_porsiyon_miktar,sip_temp_porsiyon " +
                        "from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id " +
                        "where sip_temp_adisyon_no=@1 and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' and sip_temp_stk_krt_id<>'1' " +
                        "order by sip_temp_id", sqlCon);
                    mycmd.Parameters.Clear();
                    mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                    DataSet ds = new DataSet();
                    myadpt.Fill(ds);
                    DataRowCollection drc = ds.Tables[0].Rows;
                    int sayi = drc.Count;
                    if (sayi > 0)
                    {
                        y = Math.Max(y, Convert.ToInt32(dizayn63));
                        foreach (DataRow dr in drc)
                        {
                            #region tüm ürünler bastırılıyo
                            string ad = dr["stk_krt_ad"].ToString();
                            if (ad.Length > 28)
                                ad = ad.Substring(0, 28);
                            ad = ad.ToUpper(CultureInfo.GetCultureInfo("tr-TR"));
                            porsiyonmu = dr["sip_temp_porsiyon"].ToString();
                            if (porsiyonmu == "1")
                                pors = "prs";
                            else
                                pors = "";
                            string adet = Convert.ToString(Convert.ToDecimal(dr["sip_temp_porsiyon_miktar"]).ToString("#,##0.##"));
                            string orta = adet + (string.IsNullOrEmpty(pors) ? "" : " " + pors);
                            AdisyonUrunVeEkstralarYaz(e, ref y, font2, siyah,
                                dizayn62, dizayn64, dizayn66, Convert.ToInt32(dizayn68),
                                dr["sip_temp_id"].ToString(), dr["sip_temp_stk_krt_id"].ToString(), ad, orta);
                            #endregion
                        }
                    #endregion
                        #region karısık bas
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
                                        ////////sqlCon.Close();
                                        ////////sqlCon.Open();
                                        ////////SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                        ////////    "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", sqlCon);
                                        ////////mycmd7.Parameters.Clear();
                                        ////////mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        ////////mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                        ////////mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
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
                                        ////////        e.Graphics.DrawString(ozelad1, font2, siyah, 20, y + 5);
                                        ////////        y = y + 5;

                                        ////////    }
                                        ////////}
                                        ////////y = y + Convert.ToInt32(dizayn68);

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
                                        ////////    #region urun ozellik kayıt ediliyo
                                        ////////    foreach (DataRow dr2 in drc2)
                                        ////////    {
                                        ////////        string ad = "";
                                        ////////        ad = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
                                        ////////        ad = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        ////////        ad = ad.Replace("ö", "o");
                                        ////////        ad = ad.Replace("Ö", "O");
                                        ////////        ad = ad.Replace("İ", "I");
                                        ////////        ad = ad.Replace("ı", "i");
                                        ////////        ad = ad.Replace("Ğ", "G");
                                        ////////        ad = ad.Replace("ğ", "g");
                                        ////////        ad = ad.Replace("Ş", "S");
                                        ////////        ad = ad.Replace("ş", "s");
                                        ////////        ad = ad.Replace("Ç", "C");
                                        ////////        ad = ad.Replace("ç", "c");
                                        ////////        if (ad.Length > 25)
                                        ////////            ad = ad.Substring(0, 25);
                                        ////////        else
                                        ////////            ad = ad;
                                        ////////        e.Graphics.DrawString(ad, font2, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
                                        ////////        y = y + Convert.ToInt32(dizayn68);


                                        ////////    }
                                        ////////    #endregion
                                        ////////}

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
                                        //if (karmiktar == "0.5")
                                        //{
                                        //    karyazili = "- Yarım";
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
                                        //////////#region ekstra ozellik ekleye bakılıyor
                                        //////////sqlCon.Close();
                                        //////////sqlCon.Open();
                                        //////////SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id where ekstra_ekle_stk_krt_id=@1", sqlCon);
                                        //////////mycmd7.Parameters.Clear();
                                        //////////mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        //////////SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
                                        //////////DataSet ds7 = new DataSet();
                                        //////////myadpt7.Fill(ds7);
                                        //////////DataRowCollection drc7 = ds7.Tables[0].Rows;
                                        //////////int sayi7 = drc7.Count;
                                        //////////if (sayi7 > 0)
                                        //////////{

                                        //////////    foreach (DataRow dr7 in drc7)
                                        //////////    {
                                        //////////        string ozelad1;
                                        //////////        if (dr7["ekstra_ad"].ToString().Length > 20)
                                        //////////            ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
                                        //////////        else
                                        //////////            ozelad1 = dr7["ekstra_ad"].ToString();
                                        //////////        e.Graphics.DrawString(ozelad1, font2, siyah, 20, y);
                                        //////////        y = y + 5;

                                        //////////    }
                                        //////////}
                                        //////////y = y + Convert.ToInt32(dizayn68);

                                        //////////sqlCon.Close();
                                        //////////sqlCon.Open();
                                        //////////SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        //////////mycmd2.Parameters.Clear();
                                        //////////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

                                        //////////SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
                                        //////////DataSet ds2 = new DataSet();
                                        //////////myadpt2.Fill(ds2);
                                        //////////DataRowCollection drc2 = ds2.Tables[0].Rows;
                                        //////////int sayi2 = drc2.Count;
                                        //////////if (sayi2 > 0)
                                        //////////{
                                        //////////    #region urun ozellik kayıt ediliyo
                                        //////////    foreach (DataRow dr2 in drc2)
                                        //////////    {
                                        //////////        string ad = "";
                                        //////////        ad = dr2["stk_krt_ad"].ToString().Replace("ü", "u");
                                        //////////        ad = dr2["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        //////////        ad = ad.Replace("ö", "o");
                                        //////////        ad = ad.Replace("Ö", "O");
                                        //////////        ad = ad.Replace("İ", "I");
                                        //////////        ad = ad.Replace("ı", "i");
                                        //////////        ad = ad.Replace("Ğ", "G");
                                        //////////        ad = ad.Replace("ğ", "g");
                                        //////////        ad = ad.Replace("Ş", "S");
                                        //////////        ad = ad.Replace("ş", "s");
                                        //////////        ad = ad.Replace("Ç", "C");
                                        //////////        ad = ad.Replace("ç", "c");
                                        //////////        if (ad.Length > 25)
                                        //////////            ad = ad.Substring(0, 25);
                                        //////////        else
                                        //////////            ad = ad;
                                        //////////        e.Graphics.DrawString(ad, font2, siyah, Convert.ToInt32(dizayn62) + 5, y);
                                        //////////        y = y + Convert.ToInt32(dizayn68);


                                        //////////    }
                                        //////////    #endregion
                                        //////////}

                                        //////////#endregion
                                        //////////#region ozellik ekleye bakılıyor
                                        //////////sqlCon.Close();
                                        //////////sqlCon.Open();
                                        //////////SqlCommand mycmd13 = new SqlCommand("select * from tbl_ozellik_ekle inner join stk_krt_tbl on stk_krt_id=tbl_ozellik_ekle_urun_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        //////////mycmd13.Parameters.Clear();
                                        //////////mycmd13.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        //////////SqlDataAdapter myadpt13 = new SqlDataAdapter(mycmd13);
                                        //////////DataSet ds13 = new DataSet();
                                        //////////myadpt13.Fill(ds13);
                                        //////////DataRowCollection drc13 = ds13.Tables[0].Rows;
                                        //////////int sayi13 = drc13.Count;
                                        //////////if (sayi13 > 0)
                                        //////////{

                                        //////////    foreach (DataRow dr13 in drc13)
                                        //////////    {
                                        //////////        string ozelad;
                                        //////////        if (dr13["stk_krt_ad"].ToString().Length > 20)
                                        //////////            ozelad = dr13["stk_krt_ad"].ToString().Substring(0, 20);
                                        //////////        else
                                        //////////            ozelad = dr13["stk_krt_ad"].ToString();
                                        //////////        e.Graphics.DrawString(ozelad, font2, siyah, 10, y);
                                        //////////        e.Graphics.DrawString("1", font2, siyah, 50, y);
                                        //////////        e.Graphics.DrawString(dr13["tbl_ozellik_ekle_durum"].ToString(), font2, siyah, 55, y);
                                        //////////        y = y + 5;

                                        //////////    }
                                        //////////}

                                        //////////#endregion
                                        y = y + Convert.ToInt32(dizayn68);

                                    }
                                    #endregion
                                }

                                #endregion

                            }
                        }
                        #endregion
                        e.Graphics.PageUnit = GraphicsUnit.Millimeter;

                        font = new Font("Courier New", Convert.ToInt32(dizayn104));
                        e.Graphics.DrawString("--------------------------------------------------------------------------", font, siyah, Convert.ToInt32(dizayn43) - 6, y + 2, drawFormat);
                        //int q = Convert.ToInt32(dizayn113);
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
                            Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn104), FontStyle.Bold);
                            e.Graphics.DrawString(dizayn42 + " ", fontBold, siyah, Convert.ToInt32(dizayn43), y + Convert.ToInt32(dizayn44), drawFormat);
                            e.Graphics.DrawString(ptoplam, fontBold, siyah, Convert.ToInt32(dizayn45), y + Convert.ToInt32(dizayn46), drawFormat);
                        }
                        if (pindirim != "0")
                        {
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
                                Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn104), FontStyle.Bold);
                                e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y + Convert.ToInt32(dizayn49), drawFormat);
                                e.Graphics.DrawString(pindirim, fontBold, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                            }
                        }
                        #region old code odenmis
                        //////////if (podenmis != "0")
                        //////////{
                        //////////    y = y + Convert.ToInt32(dizayn68);
                        //////////    if (dizayn100 == "0")
                        //////////    {
                        //////////        e.Graphics.DrawString(dizayn52, font, siyah, Convert.ToInt32(dizayn53), y + Convert.ToInt32(dizayn54), drawFormat);
                        //////////        if (podenmis != "")
                        //////////        {
                        //////////            podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
                        //////////            e.Graphics.DrawString(podenmis, font, siyah, Convert.ToInt32(dizayn55), y + Convert.ToInt32(dizayn56), drawFormat);
                        //////////        }
                        //////////    }
                        //////////    else
                        //////////    {
                        //////////        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn104), FontStyle.Bold);
                        //////////        e.Graphics.DrawString(dizayn52 + " ", fontBold, siyah, Convert.ToInt32(dizayn53), y + Convert.ToInt32(dizayn54), drawFormat);
                        //////////        e.Graphics.DrawString(podenmis, fontBold, siyah, Convert.ToInt32(dizayn55), y + Convert.ToInt32(dizayn56), drawFormat);
                        //////////    }
                        //////////}
                        #endregion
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
                                Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn104), FontStyle.Bold);
                                e.Graphics.DrawString(dizayn52 + " ", fontBold, siyah, Convert.ToInt32(dizayn53), y + Convert.ToInt32(dizayn54) - 2, drawFormat);
                                e.Graphics.DrawString(podenmis, fontBold, siyah, Convert.ToInt32(dizayn55), y + Convert.ToInt32(dizayn56) - 2, drawFormat);
                            }
                        }
                        string podenecek;
                        podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim)));
                        y = y;//+ Convert.ToInt32(dizayn68);
                        if (frmAnaForm.servisbedeli != "0")
                        {
                            podenecek = Convert.ToString(Convert.ToDouble(podenecek) + Convert.ToDouble(podenecek) / 100 * Convert.ToDouble(frmAnaForm.servisbedeli));
                        }
                        if (dizayn101 == "0")
                        {
                            if (frmAnaForm.servisbedeli != "0")
                            {
                                e.Graphics.DrawString(dizayn57 + Dil.MetinCevir("+S.B %") + frmAnaForm.servisbedeli + " ", font, siyah, Convert.ToInt32(dizayn58), y + Convert.ToInt32(dizayn59), drawFormat);
                            }
                            else
                            {
                                e.Graphics.DrawString(dizayn57 + " ", font, siyah, Convert.ToInt32(dizayn58), y + Convert.ToInt32(dizayn59), drawFormat);
                            }
                            if (podenecek != "")
                                podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
                            e.Graphics.DrawString(podenecek, font, siyah, Convert.ToInt32(dizayn60), y + Convert.ToInt32(dizayn61), drawFormat);
                        }
                        else
                        {
                            Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn104), FontStyle.Bold);
                            if (frmAnaForm.servisbedeli != "0")
                            {
                                e.Graphics.DrawString(dizayn57 + Dil.MetinCevir("+S.B %") + frmAnaForm.servisbedeli + " ", fontBold, siyah, Convert.ToInt32(dizayn58), y + Convert.ToInt32(dizayn59), drawFormat);
                            }
                            else
                            {
                                e.Graphics.DrawString(dizayn57 + " ", fontBold, siyah, Convert.ToInt32(dizayn58), y + Convert.ToInt32(dizayn59), drawFormat);
                            }
                            e.Graphics.DrawString(podenecek, fontBold, siyah, Convert.ToInt32(dizayn60), y + Convert.ToInt32(dizayn61), drawFormat);
                        }
                        //if (podenecek != "")
                        //    podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
                        //e.Graphics.DrawString(podenecek, font, siyah, Convert.ToInt32(dizayn60), y, drawFormat);
                        e.Graphics.DrawString(Dil.MetinCevir("ODENECEK_TUTAR($)"), font, siyah, Convert.ToInt32(dizayn105), y + Convert.ToInt32(dizayn106), drawFormat);
                        e.Graphics.DrawString(Dil.MetinCevir("ODENECEK_TUTAR(€)"), font, siyah, Convert.ToInt32(dizayn109), y + Convert.ToInt32(dizayn110), drawFormat);
                        lblDolar.Text = Convert.ToString(Convert.ToDouble(podenecek) / dolardeger);
                        lblEuro.Text = Convert.ToString(Convert.ToDouble(podenecek) / eurodeger);
                        
                        if (lblDolar.Text == "Infinity" || lblDolar.Text == "NaN" || lblDolar.Text == "∞")
                        {
                            lblDolar.Text = "0";
                        }
                        if (lblDolar.Text != "0")
                        {
                            e.Graphics.DrawString(Convert.ToDecimal(lblDolar.Text).ToString("#,##0.00"), font, siyah, Convert.ToInt32(dizayn107), y + Convert.ToInt32(dizayn108), drawFormat);//Convert.ToInt32(dizayn60)
                        }
                        lblEuro.Text = Convert.ToString(Convert.ToDouble(podenecek) / eurodeger);
                     
                        if (lblEuro.Text == "Infinity" || lblEuro.Text == "NaN" || lblEuro.Text == "∞")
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
                            Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn104), FontStyle.Bold);
                            e.Graphics.DrawString(dizayn39 + " ", fontBold, siyah, Convert.ToInt32(dizayn40), y + Convert.ToInt32(dizayn41), drawFormat);
                        }
                        y = y + Convert.ToInt32(dizayn68);
                        if (dizayn97 == "0")
                        {
                            e.Graphics.DrawString(dizayn36, font, siyah, Convert.ToInt32(dizayn37), y + Convert.ToInt32(dizayn38), drawFormat);
                        }
                        else
                        {
                            Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn104), FontStyle.Bold);
                            e.Graphics.DrawString(dizayn36 + " ", fontBold, siyah, Convert.ToInt32(dizayn37), y + Convert.ToInt32(dizayn38), drawFormat);
                        }
#region adisyon tipine göre alt kısma yazma
                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand sqlcmd = new SqlCommand("SELECT sum(sip_temp_tutar) as toplam ,stk_krt_fatura_tip from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 group by stk_krt_fatura_tip", sqlCon);
                       sqlcmd.Parameters.Clear();
                        sqlcmd.Parameters.Add("@1",SqlDbType.VarChar).Value=frmAnaForm.adisyonNo;
                        
                         SqlDataAdapter myadpttip = new SqlDataAdapter(sqlcmd);
                    DataSet dstip = new DataSet();
                    myadpttip.Fill(dstip);
                    DataRowCollection drctip = dstip.Tables[0].Rows;
                    int sayitip = drc33.Count;
                    if (sayitip > 0)
                    {
                        y = y + 5;
                        foreach (DataRow drtip in drctip)
                        {

                              y=y+5;
                            e.Graphics.DrawString(drtip["stk_krt_fatura_tip"].ToString()+" :"+Convert.ToDecimal( drtip["toplam"]).ToString("#,##0.00"), font, siyah, Convert.ToInt32(dizayn37), y + Convert.ToInt32(dizayn38), drawFormat);
                            //     Convert.ToDecimal( drtip["toplam"]).ToString("#,##0.00");
                       
                            
                        }
                    }
                         
#endregion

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
        }
        
        private void btnMusteri_Click(object sender, EventArgs e)
        {
            frmMusteriSec.gonderici = "1";
            frmMusteriSec.degerDolar = lblDolar.Text;
            frmMusteriSec.degerEuro=lblEuro.Text;
            frmMusteriSec frm = new frmMusteriSec();
            frm.btnAktar.Visible = false;
            frm.ShowDialog();
            if (frm.DialogResult == DialogResult.OK)
            {
                this.Close();
                
            }
        }

        private void btnCikis_Click_2(object sender, EventArgs e)
        {
            this.Close();
        }
       
        private void printDocument3_PrintPage(object sender, PrintPageEventArgs e)
        {
            DovizBul();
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
                    #region adisyon bastırırlıyor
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
                    Font font = new Font("Courier New", Convert.ToInt32(dizayn102));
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


                            ptoplam = Convert.ToDecimal( dr33["toptoplam"]).ToString("#,##0.00");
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
                            pindirim = Convert.ToDecimal( dr1["sip_detay_indirim_tutar"]).ToString("#,##0.00");
                            //label1.Text = ptoplam;
                            //label1.Text = pindirim;
                        }
                    }
                   

                    int y = 0;
                    x2 = "55";
                    y2 = "90";
                    y1 = "210";
                    e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                    StringFormat sfSolBaslik = new StringFormat();
                    sfSolBaslik.Alignment = StringAlignment.Near;
                    float hyBas = 2f;
                    const float hxBas = 1f;
                    float satirBas = Math.Max(3.5f, Convert.ToInt32(dizayn102) * 0.38f);
                    string firmaBas = AdisyonFirmaAdiOku();
                    if (!string.IsNullOrWhiteSpace(firmaBas))
                    {
                        Font fontFirma = new Font("Courier New", Convert.ToInt32(dizayn102) + 1, FontStyle.Bold);
                        e.Graphics.DrawString(firmaBas.Trim(), fontFirma, siyah, hxBas, hyBas, sfSolBaslik);
                        fontFirma.Dispose();
                        hyBas += satirBas + 0.5f;
                    }
                    if (dizayn90 == "0")
                        e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, font, siyah, hxBas, hyBas, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, fontBold, siyah, hxBas, hyBas, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    hyBas += satirBas;
                    if (dizayn92 == "0")
                        e.Graphics.DrawString(dizayn6 + " " + pmasa, font, siyah, hxBas, hyBas, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn6 + " " + pmasa, fontBold, siyah, hxBas, hyBas, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    hyBas += satirBas;
                    if (dizayn91 == "0")
                        e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, hxBas, hyBas, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn11 + " " + pgarson, fontBold, siyah, hxBas, hyBas, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    hyBas += satirBas;
                    if (dizayn93 == "0")
                        e.Graphics.DrawString(dizayn16 + " " + pkuver, font, siyah, hxBas, hyBas, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn16 + " " + pkuver, fontBold, siyah, hxBas, hyBas, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    hyBas += satirBas;
                    e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), font, siyah, hxBas, hyBas, sfSolBaslik);
                    hyBas += satirBas + 0.5f;
                    e.Graphics.DrawString("-----------------------------------------------------------------", font, siyah, hxBas, hyBas, sfSolBaslik);
                    hyBas += 2.5f;
                    float yHdr = hyBas;
                    if (dizayn94 == "0")
                        e.Graphics.DrawString(dizayn21, font, siyah, Convert.ToInt32(dizayn22), yHdr, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn21 + " ", fontBold, siyah, Convert.ToInt32(dizayn22), yHdr, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    if (dizayn95 == "0")
                        e.Graphics.DrawString(dizayn26, font, siyah, Convert.ToInt32(dizayn27), yHdr, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn26 + " ", fontBold, siyah, Convert.ToInt32(dizayn27), yHdr, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    if (dizayn96 == "0")
                        e.Graphics.DrawString(dizayn31, font, siyah, Convert.ToInt32(dizayn32), yHdr, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn31 + " ", fontBold, siyah, Convert.ToInt32(dizayn32), yHdr, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    hyBas = yHdr + satirBas + 1f;
                    e.Graphics.DrawString("-----------------------------------------------------------------", font, siyah, hxBas, hyBas, sfSolBaslik);
                    hyBas += 2.5f;
                    y = Math.Max((int)Math.Ceiling((double)hyBas), Convert.ToInt32(dizayn63));
                    Font font2 = new Font("Courier New", Convert.ToInt32(dizayn103));
                    #region karısık olmadan bas
                    sqlCon.Close();
                    sqlCon.Open();
                    SqlCommand mycmd = new SqlCommand(
                        "select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_miktar,sip_temp_porsiyon_miktar,sip_temp_porsiyon " +
                        "from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id " +
                        "where sip_temp_adisyon_no=@1 and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' and sip_temp_stk_krt_id<>'1' " +
                        "order by sip_temp_id", sqlCon);
                    mycmd.Parameters.Clear();
                    mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                    DataSet ds = new DataSet();
                    myadpt.Fill(ds);
                    DataRowCollection drc = ds.Tables[0].Rows;
                    int sayi = drc.Count;
                    if (sayi > 0)
                    {
                        y = Math.Max(y, Convert.ToInt32(dizayn63));
                        foreach (DataRow dr in drc)
                        {
                            #region tüm ürünler bastırılıyo
                            string ad = dr["stk_krt_ad"].ToString();
                            if (ad.Length > 28)
                                ad = ad.Substring(0, 28);
                            ad = ad.ToUpper(CultureInfo.GetCultureInfo("tr-TR"));
                            porsiyonmu = dr["sip_temp_porsiyon"].ToString();
                            if (porsiyonmu == "1")
                                pors = "prs";
                            else
                                pors = "";
                            string adet = Convert.ToString(Convert.ToDecimal(dr["sip_temp_porsiyon_miktar"]).ToString("#,##0.##"));
                            string orta = adet + (string.IsNullOrEmpty(pors) ? "" : " " + pors);
                            AdisyonUrunVeEkstralarYaz(e, ref y, font2, siyah,
                                dizayn62, dizayn64, dizayn66, Convert.ToInt32(dizayn68),
                                dr["sip_temp_id"].ToString(), dr["sip_temp_stk_krt_id"].ToString(), ad, orta);
                            #endregion
                        }
                    #endregion
                        #region karısık bas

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
                                        //////////////    #region urun ozellik kayıt ediliyo
                                        //////////////    foreach (DataRow dr2 in drc2)
                                        //////////////    {
                                        //////////////        string ad = "";
                                        //////////////        ad = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
                                        //////////////        ad = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        //////////////        ad = ad.Replace("ö", "o");
                                        //////////////        ad = ad.Replace("Ö", "O");
                                        //////////////        ad = ad.Replace("İ", "I");
                                        //////////////        ad = ad.Replace("ı", "i");
                                        //////////////        ad = ad.Replace("Ğ", "G");
                                        //////////////        ad = ad.Replace("ğ", "g");
                                        //////////////        ad = ad.Replace("Ş", "S");
                                        //////////////        ad = ad.Replace("ş", "s");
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
                                        //if (karmiktar == "0.5")
                                        //{
                                        //    karyazili = "- Yarım";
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
                                        e.Graphics.DrawString(karmiktar +"X1", font2, siyah, Convert.ToInt32(dizayn64)-10, y + 5);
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

                        font = new Font("Courier New", Convert.ToInt32(dizayn104));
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
                            Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn104), FontStyle.Bold);
                            e.Graphics.DrawString(dizayn42 + " ", fontBold, siyah, Convert.ToInt32(dizayn43), y + Convert.ToInt32(dizayn44), drawFormat);
                            e.Graphics.DrawString(ptoplam, fontBold, siyah, Convert.ToInt32(dizayn45), y + Convert.ToInt32(dizayn46), drawFormat);
                        }
                        if (pindirim != "0")
                        {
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
                                Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn104), FontStyle.Bold);
                                e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y + Convert.ToInt32(dizayn49), drawFormat);
                                e.Graphics.DrawString(pindirim, fontBold, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                            }
                        }
                        if (podenmis != "0")
                        {
                            y = y + Convert.ToInt32(dizayn68);
                            if (dizayn100 == "0")
                            {
                                e.Graphics.DrawString(dizayn52, font, siyah, Convert.ToInt32(dizayn53), y + Convert.ToInt32(dizayn54)-2, drawFormat);
                                if (podenmis != "")
                                {
                                    podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
                                    e.Graphics.DrawString(podenmis, font, siyah, Convert.ToInt32(dizayn55), y + Convert.ToInt32(dizayn56)-2, drawFormat);
                                }
                            }
                            else
                            {
                                podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
                                Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn104), FontStyle.Bold);
                                e.Graphics.DrawString(dizayn52 + " ", fontBold, siyah, Convert.ToInt32(dizayn53), y + Convert.ToInt32(dizayn54)-2, drawFormat);
                                e.Graphics.DrawString(podenmis, fontBold, siyah, Convert.ToInt32(dizayn55), y + Convert.ToInt32(dizayn56)-2, drawFormat);
                            }
                        }
                      
                        string podenecek;
                        podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim)));
                        y = y;//+ Convert.ToInt32(dizayn68);
                        if (frmAnaForm.servisbedeli!="0")
                        {
                            podenecek = Convert.ToString(Convert.ToDouble(podenecek)+Convert.ToDouble(podenecek)/100*Convert.ToDouble(frmAnaForm.servisbedeli));
                        }
                        if (dizayn101 == "0")
                        {
                            if (frmAnaForm.servisbedeli != "0")
                            {
                                e.Graphics.DrawString(dizayn57 + Dil.MetinCevir("+S.B %") + frmAnaForm.servisbedeli + " ", font, siyah, Convert.ToInt32(dizayn58), y + Convert.ToInt32(dizayn59), drawFormat);
                            }
                            else
                            {
                                e.Graphics.DrawString(dizayn57 + " ", font, siyah, Convert.ToInt32(dizayn58), y + Convert.ToInt32(dizayn59), drawFormat);
                            }
                            if (podenecek != "")
                                podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
                            e.Graphics.DrawString(podenecek, font, siyah, Convert.ToInt32(dizayn60), y + Convert.ToInt32(dizayn61), drawFormat);
                        }
                        else
                        {
                            podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
                            Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn104), FontStyle.Bold);
                            if (frmAnaForm.servisbedeli != "0")
                            {
                                e.Graphics.DrawString(dizayn57 + Dil.MetinCevir("+S.B %") + frmAnaForm.servisbedeli + " ", fontBold, siyah, Convert.ToInt32(dizayn58), y + Convert.ToInt32(dizayn59), drawFormat);
                            }
                            else
                            {
                                e.Graphics.DrawString(dizayn57 + " ", fontBold, siyah, Convert.ToInt32(dizayn58), y + Convert.ToInt32(dizayn59), drawFormat);
                            }
                            e.Graphics.DrawString(podenecek, fontBold, siyah, Convert.ToInt32(dizayn60), y + Convert.ToInt32(dizayn61), drawFormat);
                        }
                        //if (podenecek != "")
                        //    podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
                        //e.Graphics.DrawString(podenecek, font, siyah, Convert.ToInt32(dizayn60), y, drawFormat);
                       
                        e.Graphics.DrawString(Dil.MetinCevir("ODENECEK_TUTAR($)"), font, siyah, Convert.ToInt32(dizayn105), y + Convert.ToInt32(dizayn106), drawFormat);
                        
                        e.Graphics.DrawString(Dil.MetinCevir("ODENECEK_TUTAR(€)"), font, siyah, Convert.ToInt32(dizayn109), y + Convert.ToInt32(dizayn110), drawFormat);
                        
                        lblDolar.Text = Convert.ToString(Convert.ToDouble(podenecek) / dolardeger);
                       
                        lblEuro.Text=Convert.ToString(Convert.ToDouble(podenecek)/eurodeger);
                       
                        if (lblDolar.Text == "Infinity" || lblDolar.Text == "NaN" || lblDolar.Text== "∞")
                        {
                           
                            lblDolar.Text = "0";
                        }
                        //lblDolar.Text = "0";
                        if (lblDolar.Text != "0")
                        {

                            e.Graphics.DrawString(Convert.ToDecimal(lblDolar.Text).ToString("#,##0.00"), font, siyah, Convert.ToInt32(dizayn107), y + Convert.ToInt32(dizayn108), drawFormat);//Convert.ToInt32(dizayn60)
                        }
                     
                        lblEuro.Text = Convert.ToString(Convert.ToDouble(podenecek) / eurodeger);
                        //lblEuro.Text = "0";
                        if (lblEuro.Text == "Infinity" || lblEuro.Text == "NaN" ||  lblEuro.Text == "∞")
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
                            Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn104), FontStyle.Bold);
                            e.Graphics.DrawString(dizayn39 + " ", fontBold, siyah, Convert.ToInt32(dizayn40), y + Convert.ToInt32(dizayn41), drawFormat);
                        }
                        y = y + Convert.ToInt32(dizayn68);
                        if (dizayn97 == "0")
                        {
                            e.Graphics.DrawString(dizayn36, font, siyah, Convert.ToInt32(dizayn37), y + Convert.ToInt32(dizayn38), drawFormat);
                        }
                        else
                        {
                            Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn104), FontStyle.Bold);
                            e.Graphics.DrawString(dizayn36 + " ", fontBold, siyah, Convert.ToInt32(dizayn37), y + Convert.ToInt32(dizayn38), drawFormat);
                        }


                        #region adisyon tipine göre alt kısma yazma
                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand sqlcmd = new SqlCommand("SELECT sum(sip_temp_tutar) as toplam ,stk_krt_fatura_tip from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 group by stk_krt_fatura_tip", sqlCon);
                        sqlcmd.Parameters.Clear();
                        sqlcmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;

                        SqlDataAdapter myadpttip = new SqlDataAdapter(sqlcmd);
                        DataSet dstip = new DataSet();
                        myadpttip.Fill(dstip);
                        DataRowCollection drctip = dstip.Tables[0].Rows;
                        int sayitip = drc33.Count;
                        if (sayitip > 0)
                        {
                            y = y + 5;
                            foreach (DataRow drtip in drctip)
                            {

                                y = y + 5;
                                e.Graphics.DrawString(drtip["stk_krt_fatura_tip"].ToString() + " :" + Convert.ToDecimal(drtip["toplam"]).ToString("#,##0.00"), font, siyah, Convert.ToInt32(dizayn37), y + Convert.ToInt32(dizayn38), drawFormat);
                                //     Convert.ToDecimal( drtip["toplam"]).ToString("#,##0.00");


                            }
                        }

                        #endregion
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
        }

        private void printDocument2_PrintPage(object sender, PrintPageEventArgs e)
        {
            DovizBul();
            #region 18.04.09 code
            ////////////////{
            ////////////////    sqlCon.Close();
            ////////////////    sqlCon.Open();
            ////////////////    #region tasarımı çek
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
            ////////////////       ",[tbl_adisyon_dizayn_85],[tbl_adisyon_dizayn_86],[tbl_adisyon_dizayn_87] " +
            ////////////////       ",[tbl_adisyon_dizayn_90],[tbl_adisyon_dizayn_91],[tbl_adisyon_dizayn_92],[tbl_adisyon_dizayn_93]," +
            ////////////////       "[tbl_adisyon_dizayn_94],[tbl_adisyon_dizayn_95],[tbl_adisyon_dizayn_96],[tbl_adisyon_dizayn_97]," +
            ////////////////       "[tbl_adisyon_dizayn_98],[tbl_adisyon_dizayn_99],[tbl_adisyon_dizayn_100],[tbl_adisyon_dizayn_101]" +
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
            ////////////////        #region adisyon bastırırlıyor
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
            ////////////////                adkul = adkul.Replace("İ", "I");
            ////////////////                adkul = adkul.Replace("ı", "i");
            ////////////////                adkul = adkul.Replace("Ğ", "G");
            ////////////////                adkul = adkul.Replace("ğ", "g");
            ////////////////                adkul = adkul.Replace("Ş", "S");
            ////////////////                adkul = adkul.Replace("ş", "s");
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
            ////////////////        e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), font, siyah, Convert.ToInt32(dizayn17) + 3, Convert.ToInt32(dizayn18) + 3);
            ////////////////        if (dizayn91 == "0")
            ////////////////        {
            ////////////////            e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
            ////////////////        }
            ////////////////        else
            ////////////////        {
            ////////////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////////            e.Graphics.DrawString(dizayn11 + " " + pgarson, fontBold, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
            ////////////////        }
            ////////////////        ////////////////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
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
            ////////////////        e.Graphics.DrawString("-----------------------------------------------------------------", font, siyah, 1, Convert.ToInt32(dizayn18) + 6, drawFormat);

            ////////////////        #region karısık olmadan bas
            ////////////////        sqlCon.Close();
            ////////////////        sqlCon.Open();
            ////////////////        SqlCommand mycmd = new SqlCommand("select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
            ////////////////            "sum(sip_temp_miktar)as toplam,sum(sip_temp_tutar)as tutartoplam,sip_temp_porsiyon from sip_temp_tbl " +
            ////////////////            "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 " +
            ////////////////            "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
            ////////////////            "sip_temp_alt_id,sip_temp_miktar,sip_temp_porsiyon order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar", sqlCon);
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

            ////////////////                #region tüm ürünler bastırılıyo
            ////////////////                string ad = dr["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////////                ad = dr["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////////                ad = ad.Replace("ö", "o");
            ////////////////                ad = ad.Replace("Ö", "O");
            ////////////////                ad = ad.Replace("İ", "I");
            ////////////////                ad = ad.Replace("ı", "i");
            ////////////////                ad = ad.Replace("Ğ", "G");
            ////////////////                ad = ad.Replace("ğ", "g");
            ////////////////                ad = ad.Replace("Ş", "S");
            ////////////////                ad = ad.Replace("ş", "s");
            ////////////////                ad = ad.Replace("Ç", "C");
            ////////////////                ad = ad.Replace("ç", "c");
            ////////////////                 string kontid = dr["sip_temp_stk_krt_id"].ToString();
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
            ////////////////                    //if (Convert.ToInt32(dr["toplam"]) <= 0)
            ////////////////                    //{
            ////////////////                    //    tip = ".";
            ////////////////                    //}
            ////////////////                    //else
            ////////////////                    //{
            ////////////////                        tip = dr["toplam"].ToString();
            ////////////////                    //}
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
            ////////////////                        porsiyonmu = dr["sip_temp_porsiyon"].ToString();
            ////////////////                        if (porsiyonmu == "1")
            ////////////////                        {
            ////////////////                            pors = "prs";
            ////////////////                        }
            ////////////////                        else
            ////////////////                        {
            ////////////////                            pors = "";
            ////////////////                        }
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
            ////////////////                        string miktar = tip;
            ////////////////                        miktar = Convert.ToString(Convert.ToDecimal(miktar).ToString("#,##0.##"));
            ////////////////                        if (miktar == "0.5")
            ////////////////                        {
            ////////////////                            yazili = "-Yarım";
            ////////////////                        }
            ////////////////                        if (miktar == "1")
            ////////////////                        {
            ////////////////                            yazili = "-Bir";
            ////////////////                        }
            ////////////////                        if (miktar == "1.5")
            ////////////////                        {
            ////////////////                            yazili = "-Bir Buçuk";
            ////////////////                        }
            ////////////////                        if (miktar == "2")
            ////////////////                        {
            ////////////////                            yazili = "-Duble";
            ////////////////                        }
            ////////////////                        e.Graphics.DrawString(miktar+" "+pors+" X ", font, siyah, Convert.ToInt32(dizayn64), y);
            ////////////////                        e.Graphics.DrawString(toplam, font, siyah, Convert.ToInt32(dizayn66), y);
            ////////////////                    }
            ////////////////                    #region ekstra ozellik ekleye bakılıyor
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
            ////////////////                        #region urun ozellik kayıt ediliyo
            ////////////////                        foreach (DataRow dr22 in drc22)
            ////////////////                        {

            ////////////////                            ad = dr22["malzemeAd"].ToString().Replace("ü", "u");
            ////////////////                            ad = dr22["malzemeAd"].ToString().Replace("Ü", "U");
            ////////////////                            ad = ad.Replace("ö", "o");
            ////////////////                            ad = ad.Replace("Ö", "O");
            ////////////////                            ad = ad.Replace("İ", "I");
            ////////////////                            ad = ad.Replace("ı", "i");
            ////////////////                            ad = ad.Replace("Ğ", "G");
            ////////////////                            ad = ad.Replace("ğ", "g");
            ////////////////                            ad = ad.Replace("Ş", "S");
            ////////////////                            ad = ad.Replace("ş", "s");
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
            ////////////////                        #region urun ozellik kayıt ediliyo
            ////////////////                        foreach (DataRow dr2 in drc2)
            ////////////////                        {

            ////////////////                            ad = dr2["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////////                            ad = dr2["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////////                            ad = ad.Replace("ö", "o");
            ////////////////                            ad = ad.Replace("Ö", "O");
            ////////////////                            ad = ad.Replace("İ", "I");
            ////////////////                            ad = ad.Replace("ı", "i");
            ////////////////                            ad = ad.Replace("Ğ", "G");
            ////////////////                            ad = ad.Replace("ğ", "g");
            ////////////////                            ad = ad.Replace("Ş", "S");
            ////////////////                            ad = ad.Replace("ş", "s");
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
            ////////////////                    #region ekstra ozellik ekleye bakılıyor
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
            ////////////////            #region karısık bas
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
            ////////////////                    #region tüm ürünler bastırılıyo
            ////////////////                    string ad11;
            ////////////////                    ad11 = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////////                    ad11 = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////////                    ad11 = ad11.Replace("ö", "o");
            ////////////////                    ad11 = ad11.Replace("Ö", "O");
            ////////////////                    ad11 = ad11.Replace("İ", "I");
            ////////////////                    ad11 = ad11.Replace("ı", "i");
            ////////////////                    ad11 = ad11.Replace("Ğ", "G");
            ////////////////                    ad11 = ad11.Replace("ğ", "g");
            ////////////////                    ad11 = ad11.Replace("Ş", "S");
            ////////////////                    ad11 = ad11.Replace("ş", "s");
            ////////////////                    ad11 = ad11.Replace("Ç", "C");
            ////////////////                    ad11 = ad11.Replace("ç", "c");
            ////////////////                    if (ad11.Length > 15)
            ////////////////                        ad11 = ad11.Substring(0, 15);
            ////////////////                    else
            ////////////////                        ad11 = ad11;

            ////////////////                    e.Graphics.DrawString(ad11, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            ////////////////                    // buradan iti baren adisyonda krışığın alt kısmı basılıyor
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
            ////////////////                            adkar = adkar.Replace("İ", "I");
            ////////////////                            adkar = adkar.Replace("ı", "i");
            ////////////////                            adkar = adkar.Replace("Ğ", "G");
            ////////////////                            adkar = adkar.Replace("ğ", "g");
            ////////////////                            adkar = adkar.Replace("Ş", "S");
            ////////////////                            adkar = adkar.Replace("ş", "s");
            ////////////////                            adkar = adkar.Replace("Ç", "C");
            ////////////////                            adkar = adkar.Replace("ç", "c");
            ////////////////                            if (adkar.Length > 25)
            ////////////////                                adkar = adkar.Substring(0, 25);
            ////////////////                            else
            ////////////////                                adkar = adkar;

            ////////////////                            e.Graphics.DrawString(adkar, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            ////////////////                            e.Graphics.DrawString(string.Format(" {0}    {1,5:#,###.00;-#,###.00}", "", Convert.ToDecimal(drkar["sip_temp_tutar"].ToString()).ToString("#,##0.00")), font, siyah, Convert.ToInt32(dizayn66), y, drawFormat);
            ////////////////                            y = y + Convert.ToInt32(dizayn68);
            ////////////////                            #region ekstra ozellik ekleye bakılıyor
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
            ////////////////                                #region urun ozellik kayıt ediliyo
            ////////////////                                foreach (DataRow dr2 in drc2)
            ////////////////                                {
            ////////////////                                    string ad = "";
            ////////////////                                    ad = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////////                                    ad = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////////                                    ad = ad.Replace("ö", "o");
            ////////////////                                    ad = ad.Replace("Ö", "O");
            ////////////////                                    ad = ad.Replace("İ", "I");
            ////////////////                                    ad = ad.Replace("ı", "i");
            ////////////////                                    ad = ad.Replace("Ğ", "G");
            ////////////////                                    ad = ad.Replace("ğ", "g");
            ////////////////                                    ad = ad.Replace("Ş", "S");
            ////////////////                                    ad = ad.Replace("ş", "s");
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
            ////////////////                        #region urun ozellik kayıt ediliyo
            ////////////////                        foreach (DataRow dr12 in drc12)
            ////////////////                        {

            ////////////////                            ad11 = dr12["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////////                            ad11 = dr12["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////////                            ad11 = ad11.Replace("ö", "o");
            ////////////////                            ad11 = ad11.Replace("Ö", "O");
            ////////////////                            ad11 = ad11.Replace("İ", "I");
            ////////////////                            ad11 = ad11.Replace("ı", "i");
            ////////////////                            ad11 = ad11.Replace("Ğ", "G");
            ////////////////                            ad11 = ad11.Replace("ğ", "g");
            ////////////////                            ad11 = ad11.Replace("Ş", "S");
            ////////////////                            ad11 = ad11.Replace("ş", "s");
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
            ////////////////                            if (karmiktar == "0.5")
            ////////////////                            {
            ////////////////                                karyazili = "-Yarım";
            ////////////////                            }
            ////////////////                            if (karmiktar == "1")
            ////////////////                            {
            ////////////////                                yazili = "-Bir";
            ////////////////                            }
            ////////////////                            if (karmiktar == "1.5")
            ////////////////                            {
            ////////////////                                karyazili = "-Bir Buçuk";
            ////////////////                            }
            ////////////////                            if (karmiktar == "2")
            ////////////////                            {
            ////////////////                                karyazili = "-Duble";
            ////////////////                            }
            ////////////////                            e.Graphics.DrawString(karmiktar +" X ", font, siyah, Convert.ToInt32(dizayn64), y + 5);
            ////////////////                            e.Graphics.DrawString(kartutar, font, siyah, Convert.ToInt32(dizayn66), y + 5);
            ////////////////                            #region ekstra ozellik ekleye bakılıyor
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
            ////////////////                            //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            ////////////////                            SqlCommand mycmd23 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
            ////////////////                                "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
            ////////////////                                "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
            ////////////////                                "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
            ////////////////                                "and ekstra_mlzm_ekle_sip_temp_id=@2", sqlCon);
            ////////////////                            mycmd23.Parameters.Clear();
            ////////////////                            mycmd23.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            ////////////////                            mycmd23.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            ////////////////                            mycmd23.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////////                            SqlDataAdapter myadpt23 = new SqlDataAdapter(mycmd23);
            ////////////////                            DataSet ds23 = new DataSet();
            ////////////////                            myadpt23.Fill(ds23);
            ////////////////                            DataRowCollection drc23 = ds23.Tables[0].Rows;
            ////////////////                            int sayi23 = drc23.Count;
            ////////////////                            if (sayi23 > 0)
            ////////////////                            {
            ////////////////                                #region urun ozellik kayıt ediliyo
            ////////////////                                foreach (DataRow dr23 in drc23)
            ////////////////                                {
            ////////////////                                    string ad = "";
            ////////////////                                    ad = dr23["malzemeAd"].ToString().Replace("ü", "u");
            ////////////////                                    ad = dr23["malzemeAd"].ToString().Replace("Ü", "U");
            ////////////////                                    ad = ad.Replace("ö", "o");
            ////////////////                                    ad = ad.Replace("Ö", "O");
            ////////////////                                    ad = ad.Replace("İ", "I");
            ////////////////                                    ad = ad.Replace("ı", "i");
            ////////////////                                    ad = ad.Replace("Ğ", "G");
            ////////////////                                    ad = ad.Replace("ğ", "g");
            ////////////////                                    ad = ad.Replace("Ş", "S");
            ////////////////                                    ad = ad.Replace("ş", "s");
            ////////////////                                    ad = ad.Replace("Ç", "C");
            ////////////////                                    ad = ad.Replace("ç", "c");
            ////////////////                                    string miktar = Convert.ToString(Convert.ToDecimal(dr23["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            ////////////////                                    string tutar = Convert.ToString(Convert.ToDecimal(dr23["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            ////////////////                                    if (ad.Length > 25)
            ////////////////                                        ad = ad.Substring(0, 25);
            ////////////////                                    else
            ////////////////                                        ad = ad;
            ////////////////                                    e.Graphics.DrawString(ad + " " + miktar + "X" + tutar, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            ////////////////                                    y = y + Convert.ToInt32(dizayn68);


            ////////////////                                }
            ////////////////                            }
            ////////////////                                #endregion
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
            ////////////////                                #region urun ozellik kayıt ediliyo
            ////////////////                                foreach (DataRow dr2 in drc2)
            ////////////////                                {
            ////////////////                                    string ad = "";
            ////////////////                                    ad = dr2["stk_krt_ad"].ToString().Replace("ü", "u");
            ////////////////                                    ad = dr2["stk_krt_ad"].ToString().Replace("Ü", "U");
            ////////////////                                    ad = ad.Replace("ö", "o");
            ////////////////                                    ad = ad.Replace("Ö", "O");
            ////////////////                                    ad = ad.Replace("İ", "I");
            ////////////////                                    ad = ad.Replace("ı", "i");
            ////////////////                                    ad = ad.Replace("Ğ", "G");
            ////////////////                                    ad = ad.Replace("ğ", "g");
            ////////////////                                    ad = ad.Replace("Ş", "S");
            ////////////////                                    ad = ad.Replace("ş", "s");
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
            ////////////////                            #region ozellik ekleye bakılıyor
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
            ////////////////                e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn45), y, drawFormat);
            ////////////////            }
            ////////////////            if (podenmis != "0")
            ////////////////            {
            ////////////////                y = y + Convert.ToInt32(dizayn68);
            ////////////////                if (dizayn100 == "0")
            ////////////////                {
            ////////////////                    e.Graphics.DrawString(dizayn52, font, siyah, Convert.ToInt32(dizayn53) + 4, y, drawFormat);
            ////////////////                }
            ////////////////                else
            ////////////////                {
            ////////////////                    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////////                    e.Graphics.DrawString(dizayn52 + " ", fontBold, siyah, Convert.ToInt32(dizayn53) + 4, y, drawFormat);
            ////////////////                }

            ////////////////                if (podenmis != "")
            ////////////////                    podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
            ////////////////                e.Graphics.DrawString(podenmis, font, siyah, Convert.ToInt32(dizayn55) + 4, y, drawFormat);
            ////////////////            }
            ////////////////            string podenecek;
            ////////////////            podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim)));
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

            ////////////////            e.Graphics.DrawString("Ödenecek Tutar($)", font, siyah, Convert.ToInt32(dizayn58), y + 5, drawFormat);
            ////////////////            e.Graphics.DrawString("Ödenecek Tutar(€)", font, siyah, Convert.ToInt32(dizayn58), y + 10, drawFormat);
            ////////////////            e.Graphics.DrawString(lblDolar.Text, font, siyah, Convert.ToInt32(dizayn60), y + 5, drawFormat);
            ////////////////            e.Graphics.DrawString(lblEuro.Text, font, siyah, Convert.ToInt32(dizayn60), y + 10, drawFormat);
            ////////////////            y = y + 10;

            ////////////////            y = y + Convert.ToInt32(dizayn68);
            ////////////////            if (dizayn96 == "0")
            ////////////////            {
            ////////////////                e.Graphics.DrawString(dizayn39, font, siyah, Convert.ToInt32(dizayn40), y + 10, drawFormat);
            ////////////////            }
            ////////////////            else
            ////////////////            {
            ////////////////                Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////////                e.Graphics.DrawString(dizayn39 + " ", fontBold, siyah, Convert.ToInt32(dizayn40), y + 10, drawFormat);
            ////////////////            }
            ////////////////            y = y + Convert.ToInt32(dizayn68);
            ////////////////            if (dizayn97 == "0")
            ////////////////            {
            ////////////////                e.Graphics.DrawString(dizayn36, font, siyah, Convert.ToInt32(dizayn37), y , drawFormat);
            ////////////////            }
            ////////////////            else
            ////////////////            {
            ////////////////                Font fontBold = new Font("arial", 9, FontStyle.Bold);
            ////////////////                e.Graphics.DrawString(dizayn36 + " ", fontBold, siyah, Convert.ToInt32(dizayn37), y , drawFormat);
            ////////////////            }
            ////////////////        #endregion

            ////////////////            sqlCon.Close();
            ////////////////            sqlCon.Open();
            ////////////////            SqlCommand mycmd27 = new SqlCommand("update sip_detay_tbl set sip_detay_alt_adisyon='1' " +
            ////////////////            "where sip_detay_adisyon_no=@1", sqlCon);
            ////////////////            mycmd27.Parameters.Clear();
            ////////////////            mycmd27.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            ////////////////            SqlDataAdapter myadpt27 = new SqlDataAdapter(mycmd27);
            ////////////////            this.Close();

            ////////////////        }
            ////////////////    }
            ////////////////}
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
                    #region adisyon bastırırlıyor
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
                    Font font = new Font("Courier New", Convert.ToInt32(dizayn102));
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
                            pindirim = Convert.ToDecimal( dr1["sip_detay_indirim_tutar"]).ToString("#,##0.00");
                            //label1.Text = ptoplam;
                            //label1.Text = pindirim;
                        }
                    }

                    int y = 0;
                    x2 = "55";
                    y2 = "90";
                    y1 = "210";
                    e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                    StringFormat sfSolBaslik = new StringFormat();
                    sfSolBaslik.Alignment = StringAlignment.Near;
                    float hyBas = 2f;
                    const float hxBas = 1f;
                    float satirBas = Math.Max(3.5f, Convert.ToInt32(dizayn102) * 0.38f);
                    string firmaBas = AdisyonFirmaAdiOku();
                    if (!string.IsNullOrWhiteSpace(firmaBas))
                    {
                        Font fontFirma = new Font("Courier New", Convert.ToInt32(dizayn102) + 1, FontStyle.Bold);
                        e.Graphics.DrawString(firmaBas.Trim(), fontFirma, siyah, hxBas, hyBas, sfSolBaslik);
                        fontFirma.Dispose();
                        hyBas += satirBas + 0.5f;
                    }
                    if (dizayn90 == "0")
                        e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, font, siyah, hxBas, hyBas, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, fontBold, siyah, hxBas, hyBas, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    hyBas += satirBas;
                    if (dizayn92 == "0")
                        e.Graphics.DrawString(dizayn6 + " " + pmasa, font, siyah, hxBas, hyBas, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn6 + " " + pmasa, fontBold, siyah, hxBas, hyBas, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    hyBas += satirBas;
                    if (dizayn91 == "0")
                        e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, hxBas, hyBas, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn11 + " " + pgarson, fontBold, siyah, hxBas, hyBas, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    hyBas += satirBas;
                    if (dizayn93 == "0")
                        e.Graphics.DrawString(dizayn16 + " " + pkuver, font, siyah, hxBas, hyBas, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn16 + " " + pkuver, fontBold, siyah, hxBas, hyBas, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    hyBas += satirBas;
                    e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), font, siyah, hxBas, hyBas, sfSolBaslik);
                    hyBas += satirBas + 0.5f;
                    e.Graphics.DrawString("-----------------------------------------------------------------", font, siyah, hxBas, hyBas, sfSolBaslik);
                    hyBas += 2.5f;
                    float yHdr = hyBas;
                    if (dizayn94 == "0")
                        e.Graphics.DrawString(dizayn21, font, siyah, Convert.ToInt32(dizayn22), yHdr, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn21 + " ", fontBold, siyah, Convert.ToInt32(dizayn22), yHdr, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    if (dizayn95 == "0")
                        e.Graphics.DrawString(dizayn26, font, siyah, Convert.ToInt32(dizayn27), yHdr, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn26 + " ", fontBold, siyah, Convert.ToInt32(dizayn27), yHdr, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    if (dizayn96 == "0")
                        e.Graphics.DrawString(dizayn31, font, siyah, Convert.ToInt32(dizayn32), yHdr, sfSolBaslik);
                    else
                    {
                        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn31 + " ", fontBold, siyah, Convert.ToInt32(dizayn32), yHdr, sfSolBaslik);
                        fontBold.Dispose();
                    }
                    hyBas = yHdr + satirBas + 1f;
                    e.Graphics.DrawString("-----------------------------------------------------------------", font, siyah, hxBas, hyBas, sfSolBaslik);
                    hyBas += 2.5f;
                    y = Math.Max((int)Math.Ceiling((double)hyBas), Convert.ToInt32(dizayn63));
                    Font font2 = new Font("Courier New", Convert.ToInt32(dizayn103));
                    #region karısık olmadan bas
                    sqlCon.Close();
                    sqlCon.Open();
                    //SqlCommand mycmd = new SqlCommand("select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
                    //    "sum(sip_temp_miktar)as toplam,sum(sip_temp_tutar)as tutartoplam from sip_temp_tbl " +
                    //    "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 " +
                    //    "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
                    //    "sip_temp_alt_id,sip_temp_miktar order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar", sqlCon);
                    SqlCommand mycmd = new SqlCommand(
                        "select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_miktar,sip_temp_porsiyon_miktar,sip_temp_porsiyon " +
                        "from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id " +
                        "where sip_temp_adisyon_no=@1 and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' and sip_temp_stk_krt_id<>'1' " +
                        "order by sip_temp_id", sqlCon);
                    mycmd.Parameters.Clear();
                    mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                    DataSet ds = new DataSet();
                    myadpt.Fill(ds);
                    DataRowCollection drc = ds.Tables[0].Rows;
                    int sayi = drc.Count;
                    if (sayi > 0)
                    {
                        y = Math.Max(y, Convert.ToInt32(dizayn63));
                        foreach (DataRow dr in drc)
                        {
                            #region tüm ürünler bastırılıyo
                            string ad = dr["stk_krt_ad"].ToString();
                            if (ad.Length > 28)
                                ad = ad.Substring(0, 28);
                            ad = ad.ToUpper(CultureInfo.GetCultureInfo("tr-TR"));
                            porsiyonmu = dr["sip_temp_porsiyon"].ToString();
                            if (porsiyonmu == "1")
                                pors = "prs";
                            else
                                pors = "";
                            string adet = Convert.ToString(Convert.ToDecimal(dr["sip_temp_porsiyon_miktar"]).ToString("#,##0.##"));
                            string orta = adet + (string.IsNullOrEmpty(pors) ? "" : " " + pors);
                            AdisyonUrunVeEkstralarYaz(e, ref y, font2, siyah,
                                dizayn62, dizayn64, dizayn66, Convert.ToInt32(dizayn68),
                                dr["sip_temp_id"].ToString(), dr["sip_temp_stk_krt_id"].ToString(), ad, orta);
                            #endregion
                        }
                    #endregion
                        #region karısık bas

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
                                        //////////sqlCon.Close();
                                        //////////sqlCon.Open();
                                        //////////SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
                                        //////////    "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", sqlCon);
                                        //////////mycmd7.Parameters.Clear();
                                        //////////mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        //////////mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                        //////////mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                                        //////////SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
                                        //////////DataSet ds7 = new DataSet();
                                        //////////myadpt7.Fill(ds7);
                                        //////////DataRowCollection drc7 = ds7.Tables[0].Rows;
                                        //////////int sayi7 = drc7.Count;
                                        //////////if (sayi7 > 0)
                                        //////////{

                                        //////////    foreach (DataRow dr7 in drc7)
                                        //////////    {
                                        //////////        string ozelad1;
                                        //////////        if (dr7["ekstra_ad"].ToString().Length > 20)
                                        //////////            ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
                                        //////////        else
                                        //////////            ozelad1 = dr7["ekstra_ad"].ToString();
                                        //////////        e.Graphics.DrawString(ozelad1, font2, siyah, 20, y + 5);
                                        //////////        y = y + 5;

                                        //////////    }
                                        //////////}
                                        //////////y = y + Convert.ToInt32(dizayn68);

                                        //////////sqlCon.Close();
                                        //////////sqlCon.Open();
                                        //////////SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        //////////mycmd2.Parameters.Clear();
                                        //////////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

                                        //////////SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
                                        //////////DataSet ds2 = new DataSet();
                                        //////////myadpt2.Fill(ds2);
                                        //////////DataRowCollection drc2 = ds2.Tables[0].Rows;
                                        //////////int sayi2 = drc2.Count;
                                        //////////if (sayi2 > 0)
                                        //////////{
                                        //////////    #region urun ozellik kayıt ediliyo
                                        //////////    foreach (DataRow dr2 in drc2)
                                        //////////    {
                                        //////////        string ad = "";
                                        //////////        ad = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
                                        //////////        ad = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        //////////        ad = ad.Replace("ö", "o");
                                        //////////        ad = ad.Replace("Ö", "O");
                                        //////////        ad = ad.Replace("İ", "I");
                                        //////////        ad = ad.Replace("ı", "i");
                                        //////////        ad = ad.Replace("Ğ", "G");
                                        //////////        ad = ad.Replace("ğ", "g");
                                        //////////        ad = ad.Replace("Ş", "S");
                                        //////////        ad = ad.Replace("ş", "s");
                                        //////////        ad = ad.Replace("Ç", "C");
                                        //////////        ad = ad.Replace("ç", "c");
                                        //////////        if (ad.Length > 25)
                                        //////////            ad = ad.Substring(0, 25);
                                        //////////        else
                                        //////////            ad = ad;
                                        //////////        e.Graphics.DrawString(ad, font2, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
                                        //////////        y = y + Convert.ToInt32(dizayn68);


                                        //////////    }
                                        //////////    #endregion
                                        //////////}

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
                                        //if (karmiktar == "0.5")
                                        //{
                                        //    karyazili = "- Yarım";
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
                                        //////////////////////#region ekstra ozellik ekleye bakılıyor
                                        //////////////////////sqlCon.Close();
                                        //////////////////////sqlCon.Open();
                                        //////////////////////SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id where ekstra_ekle_stk_krt_id=@1", sqlCon);
                                        //////////////////////mycmd7.Parameters.Clear();
                                        //////////////////////mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        //////////////////////SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
                                        //////////////////////DataSet ds7 = new DataSet();
                                        //////////////////////myadpt7.Fill(ds7);
                                        //////////////////////DataRowCollection drc7 = ds7.Tables[0].Rows;
                                        //////////////////////int sayi7 = drc7.Count;
                                        //////////////////////if (sayi7 > 0)
                                        //////////////////////{

                                        //////////////////////    foreach (DataRow dr7 in drc7)
                                        //////////////////////    {
                                        //////////////////////        string ozelad1;
                                        //////////////////////        if (dr7["ekstra_ad"].ToString().Length > 20)
                                        //////////////////////            ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
                                        //////////////////////        else
                                        //////////////////////            ozelad1 = dr7["ekstra_ad"].ToString();
                                        //////////////////////        e.Graphics.DrawString(ozelad1, font2, siyah, 20, y);
                                        //////////////////////        y = y + 5;

                                        //////////////////////    }
                                        //////////////////////}
                                        //////////////////////y = y + Convert.ToInt32(dizayn68);

                                        //////////////////////sqlCon.Close();
                                        //////////////////////sqlCon.Open();
                                        //////////////////////SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        //////////////////////mycmd2.Parameters.Clear();
                                        //////////////////////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

                                        //////////////////////SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
                                        //////////////////////DataSet ds2 = new DataSet();
                                        //////////////////////myadpt2.Fill(ds2);
                                        //////////////////////DataRowCollection drc2 = ds2.Tables[0].Rows;
                                        //////////////////////int sayi2 = drc2.Count;
                                        //////////////////////if (sayi2 > 0)
                                        //////////////////////{
                                        //////////////////////    #region urun ozellik kayıt ediliyo
                                        //////////////////////    foreach (DataRow dr2 in drc2)
                                        //////////////////////    {
                                        //////////////////////        string ad = "";
                                        //////////////////////        ad = dr2["stk_krt_ad"].ToString().Replace("ü", "u");
                                        //////////////////////        ad = dr2["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        //////////////////////        ad = ad.Replace("ö", "o");
                                        //////////////////////        ad = ad.Replace("Ö", "O");
                                        //////////////////////        ad = ad.Replace("İ", "I");
                                        //////////////////////        ad = ad.Replace("ı", "i");
                                        //////////////////////        ad = ad.Replace("Ğ", "G");
                                        //////////////////////        ad = ad.Replace("ğ", "g");
                                        //////////////////////        ad = ad.Replace("Ş", "S");
                                        //////////////////////        ad = ad.Replace("ş", "s");
                                        //////////////////////        ad = ad.Replace("Ç", "C");
                                        //////////////////////        ad = ad.Replace("ç", "c");
                                        //////////////////////        if (ad.Length > 25)
                                        //////////////////////            ad = ad.Substring(0, 25);
                                        //////////////////////        else
                                        //////////////////////            ad = ad;
                                        //////////////////////        e.Graphics.DrawString(ad, font2, siyah, Convert.ToInt32(dizayn62) + 5, y);
                                        //////////////////////        y = y + Convert.ToInt32(dizayn68);


                                        //////////////////////    }
                                        //////////////////////    #endregion
                                        //////////////////////}

                                        //////////////////////#endregion
                                        //////////////////////#region ozellik ekleye bakılıyor
                                        //////////////////////sqlCon.Close();
                                        //////////////////////sqlCon.Open();
                                        //////////////////////SqlCommand mycmd13 = new SqlCommand("select * from tbl_ozellik_ekle inner join stk_krt_tbl on stk_krt_id=tbl_ozellik_ekle_urun_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        //////////////////////mycmd13.Parameters.Clear();
                                        //////////////////////mycmd13.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        //////////////////////SqlDataAdapter myadpt13 = new SqlDataAdapter(mycmd13);
                                        //////////////////////DataSet ds13 = new DataSet();
                                        //////////////////////myadpt13.Fill(ds13);
                                        //////////////////////DataRowCollection drc13 = ds13.Tables[0].Rows;
                                        //////////////////////int sayi13 = drc13.Count;
                                        //////////////////////if (sayi13 > 0)
                                        //////////////////////{

                                        //////////////////////    foreach (DataRow dr13 in drc13)
                                        //////////////////////    {
                                        //////////////////////        string ozelad;
                                        //////////////////////        if (dr13["stk_krt_ad"].ToString().Length > 20)
                                        //////////////////////            ozelad = dr13["stk_krt_ad"].ToString().Substring(0, 20);
                                        //////////////////////        else
                                        //////////////////////            ozelad = dr13["stk_krt_ad"].ToString();
                                        //////////////////////        e.Graphics.DrawString(ozelad, font2, siyah, 10, y);
                                        //////////////////////        e.Graphics.DrawString("1", font2, siyah, 50, y);
                                        //////////////////////        e.Graphics.DrawString(dr13["tbl_ozellik_ekle_durum"].ToString(), font2, siyah, 55, y);
                                        //////////////////////        y = y + 5;

                                        //////////////////////    }
                                        //////////////////////}

                                        //////////////////////#endregion
                                        y = y + Convert.ToInt32(dizayn68);

                                    }
                                    #endregion
                                }

                                #endregion

                            }
                        }
                        #endregion
                        e.Graphics.PageUnit = GraphicsUnit.Millimeter;

                        font = new Font("Courier New", Convert.ToInt32(dizayn104));
                        e.Graphics.DrawString("--------------------------------------------------------------------------", font, siyah, Convert.ToInt32(dizayn43) - 6, y+2, drawFormat);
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
                            Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn104), FontStyle.Bold);
                            e.Graphics.DrawString(dizayn42 + " ", fontBold, siyah, Convert.ToInt32(dizayn43), y + Convert.ToInt32(dizayn44), drawFormat);
                            e.Graphics.DrawString(ptoplam, fontBold, siyah, Convert.ToInt32(dizayn45), y + Convert.ToInt32(dizayn46), drawFormat);
                        }
                        if (pindirim != "0")
                        {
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
                                Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn104), FontStyle.Bold);
                                e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y + Convert.ToInt32(dizayn49), drawFormat);
                                e.Graphics.DrawString(pindirim, fontBold, Brushes.Black, Convert.ToInt32(dizayn50), y + Convert.ToInt32(dizayn51), drawFormat);
                            }
                        }
                        #region old code odenmis
                        //////if (podenmis != "0")
                        //////{
                        //////    y = y + Convert.ToInt32(dizayn68);
                        //////    if (dizayn100 == "0")
                        //////    {
                        //////        e.Graphics.DrawString(dizayn52, font, siyah, Convert.ToInt32(dizayn53), y + Convert.ToInt32(dizayn54), drawFormat);
                        //////        if (podenmis != "")
                        //////        {
                        //////            podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
                        //////            e.Graphics.DrawString(podenmis, font, siyah, Convert.ToInt32(dizayn55), y + Convert.ToInt32(dizayn56), drawFormat);
                        //////        }
                        //////    }
                        //////    else
                        //////    {
                        //////        Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn104), FontStyle.Bold);
                        //////        e.Graphics.DrawString(dizayn52 + " ", fontBold, siyah, Convert.ToInt32(dizayn53), y + Convert.ToInt32(dizayn54), drawFormat);
                        //////        e.Graphics.DrawString(podenmis, fontBold, siyah, Convert.ToInt32(dizayn55), y + Convert.ToInt32(dizayn56), drawFormat);
                        //////    }
                        //////}
                        #endregion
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
                                Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn104), FontStyle.Bold);
                                e.Graphics.DrawString(dizayn52 + " ", fontBold, siyah, Convert.ToInt32(dizayn53), y + Convert.ToInt32(dizayn54) - 2, drawFormat);
                                e.Graphics.DrawString(podenmis, fontBold, siyah, Convert.ToInt32(dizayn55), y + Convert.ToInt32(dizayn56) - 2, drawFormat);
                            }
                        }
                        string podenecek;
                        podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim)));
                        y = y;//+ Convert.ToInt32(dizayn68);
                        if (frmAnaForm.servisbedeli != "0")
                        {
                            podenecek = Convert.ToString(Convert.ToDouble(podenecek) + Convert.ToDouble(podenecek) / 100 * Convert.ToDouble(frmAnaForm.servisbedeli));
                        }
                        if (dizayn101 == "0")
                        {
                            
                            if (frmAnaForm.servisbedeli != "0")
                            {
                                e.Graphics.DrawString(dizayn57 + Dil.MetinCevir("+S.B %") + frmAnaForm.servisbedeli + " ", font, siyah, Convert.ToInt32(dizayn58), y + Convert.ToInt32(dizayn59), drawFormat);
                            }
                            else
                            {
                                e.Graphics.DrawString(dizayn57 + " ", font, siyah, Convert.ToInt32(dizayn58), y + Convert.ToInt32(dizayn59), drawFormat);
                            }
                            if (podenecek != "")
                                podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
                            e.Graphics.DrawString(podenecek, font, siyah, Convert.ToInt32(dizayn60), y + Convert.ToInt32(dizayn61), drawFormat);
                        }
                        else
                        {
                            Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn104), FontStyle.Bold);
                            if (frmAnaForm.servisbedeli != "0")
                            {
                                e.Graphics.DrawString(dizayn57 + Dil.MetinCevir("+S.B %") + frmAnaForm.servisbedeli + " ", fontBold, siyah, Convert.ToInt32(dizayn58), y + Convert.ToInt32(dizayn59), drawFormat);
                            }
                            else
                            {
                                e.Graphics.DrawString(dizayn57 + " ", fontBold, siyah, Convert.ToInt32(dizayn58), y + Convert.ToInt32(dizayn59), drawFormat);
                            }
                            e.Graphics.DrawString(podenecek, fontBold, siyah, Convert.ToInt32(dizayn60), y + Convert.ToInt32(dizayn61), drawFormat);
                        }
                        //if (podenecek != "")
                        //    podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
                        //e.Graphics.DrawString(podenecek, font, siyah, Convert.ToInt32(dizayn60), y, drawFormat);
                        e.Graphics.DrawString(Dil.MetinCevir("ODENECEK_TUTAR($)"), font, siyah, Convert.ToInt32(dizayn105), y + Convert.ToInt32(dizayn106), drawFormat);
                        e.Graphics.DrawString(Dil.MetinCevir("ODENECEK_TUTAR(€)"), font, siyah, Convert.ToInt32(dizayn109), y + Convert.ToInt32(dizayn110), drawFormat);
                        lblDolar.Text = Convert.ToString(Convert.ToDouble(podenecek) / dolardeger);
                        lblEuro.Text = Convert.ToString(Convert.ToDouble(podenecek) / eurodeger);
                        if (lblDolar.Text == "Infinity" || lblDolar.Text == "NaN" || lblDolar.Text == "∞")
                        {
                            lblDolar.Text = "0";
                        }
                     
                        if (lblDolar.Text != "0")
                        {
                            e.Graphics.DrawString(Convert.ToDecimal(lblDolar.Text).ToString("#,##0.00"), font, siyah, Convert.ToInt32(dizayn107), y + Convert.ToInt32(dizayn108), drawFormat);//Convert.ToInt32(dizayn60)
                        }
                        lblEuro.Text = Convert.ToString(Convert.ToDouble(podenecek) / eurodeger);
                        if (lblEuro.Text == "Infinity" || lblEuro.Text == "NaN" || lblEuro.Text == "∞")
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
                            Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn104), FontStyle.Bold);
                            e.Graphics.DrawString(dizayn39 + " ", fontBold, siyah, Convert.ToInt32(dizayn40), y + Convert.ToInt32(dizayn41), drawFormat);
                        }
                        y = y + Convert.ToInt32(dizayn68);
                        if (dizayn97 == "0")
                        {
                            e.Graphics.DrawString(dizayn36, font, siyah, Convert.ToInt32(dizayn37), y + Convert.ToInt32(dizayn38), drawFormat);
                        }
                        else
                        {
                            Font fontBold = new Font("Courier New", Convert.ToInt32(dizayn104), FontStyle.Bold);
                            e.Graphics.DrawString(dizayn36 + " ", fontBold, siyah, Convert.ToInt32(dizayn37), y + Convert.ToInt32(dizayn38), drawFormat);
                        }


                        #region adisyon tipine göre alt kısma yazma
                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand sqlcmd = new SqlCommand("SELECT sum(sip_temp_tutar) as toplam ,stk_krt_fatura_tip from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 group by stk_krt_fatura_tip", sqlCon);
                        sqlcmd.Parameters.Clear();
                        sqlcmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;

                        SqlDataAdapter myadpttip = new SqlDataAdapter(sqlcmd);
                        DataSet dstip = new DataSet();
                        myadpttip.Fill(dstip);
                        DataRowCollection drctip = dstip.Tables[0].Rows;
                        int sayitip = drc33.Count;
                        if (sayitip > 0)
                        {
                            y = y + 5;
                            foreach (DataRow drtip in drctip)
                            {

                                y = y + 5;
                                e.Graphics.DrawString(drtip["stk_krt_fatura_tip"].ToString() + " :" + Convert.ToDecimal(drtip["toplam"]).ToString("#,##0.00"), font, siyah, Convert.ToInt32(dizayn37), y + Convert.ToInt32(dizayn38), drawFormat);
                                //     Convert.ToDecimal( drtip["toplam"]).ToString("#,##0.00");


                            }
                        }

                        #endregion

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
        }
        
        private void btnCikis_Click_3(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnResmi_Click(object sender, EventArgs e)
        {
            frmadisyonbas frm = new frmadisyonbas();
            frm.ShowDialog();
            this.Close();
        }

        private void btn_uyeadisyon_Click(object sender, EventArgs e)
        {

            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
                "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
                "sip_temp_alt_ad,sip_temp_kat_id,sip_temp_alt_adisyon,sip_temp_porsiyon_miktar, sum(sip_temp_id)" +
                "from sip_temp_tbl where sip_temp_adisyon_no=@1 and sip_temp_tutar<>@2 " +
                "group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id," +
                "sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_odeme_sekli," +
                "sip_temp_ozellik,sip_temp_sira,sip_temp_alt_id,sip_temp_alt_tip," +
                "sip_temp_alt_ad,sip_temp_porsiyon_miktar,sip_temp_kat_id,sip_temp_alt_adisyon";
            sqlCom.Parameters.Clear();
            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = ".00000";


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
                        #region ürün karısık olduğunda buraya bakılacak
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
                            // Karışık ürün toplam fiyatı yazılıyor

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

                        #region ürün karışık değil se normal ie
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
                                " where (tbl_happy_hour_alt_islem_tip='110' or tbl_happy_hour_alt_islem_tip='101' or tbl_happy_hour_alt_islem_tip='100') and tbl_happy_hour_alt_urun_id='" + iddf + "'" +
                                "and ( getdate() between tbl_happy_hour_bas and tbl_happy_hour_bit )" +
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
                                else //if (kampanyatutar == "0"||kampanyatutar=="")
                                {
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
                                    tutar = Convert.ToString((sipmiktar * porssmiktar * ilktutar) + eksstraTutar);


                                }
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
                                MessageBox.Show(Dil.MetinCevir("Bir Hata oluştu") + ' ' + f);
                            }

                        }
                        #endregion
                    }

                }

            }
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select sip_detay_ind_kllnc_tnm_id from sip_detay_tbl where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
            SqlDataReader SqlRdr4 = sqlCom.ExecuteReader();
            if (SqlRdr4.Read())
            {
                string kontolrcu = SqlRdr4["sip_detay_ind_kllnc_tnm_id"].ToString();
                if (kontolrcu == "0")
                {
                    kontrolislem = "1";
                }
                else
                {
                    kontrolislem = "0";
                }
            }

            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "select sum (sip_temp_tutar)as toplam from sip_temp_tbl where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'";
            sqlCom.Parameters.Clear();
            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            SqlDataReader SqlRdr3 = sqlCom.ExecuteReader();
            if (SqlRdr3.Read())
            {

                if (kontrolislem == "0")
                {

                    string adisyontutar = SqlRdr3[0].ToString();
                    sqlCon.Close();
                    sqlCon.Open();
                    string sontutar = adisyontutari;
                    sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@1,sip_detay_tutar=@2 WHERE sip_detay_adisyon_no=@3";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = "1";
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = adisyontutar;//adisyontutar;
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
                else
                {
                    string adisyontutar = SqlRdr3[0].ToString();
                    sqlCon.Close();
                    sqlCon.Open();
                    string sontutar = adisyontutari;
                    sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@1,sip_detay_tutar=@2,sip_detay_indirim_tutar='0' WHERE sip_detay_adisyon_no=@3";
                    sqlCom.Parameters.Clear();
                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = "1";
                    sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = adisyontutar;//adisyontutar;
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
            }







            sqlCon.Close();
            sqlCon.Open();
            //sqlCom.CommandText = "select sum((sip_temp_tutar*Kategori_indirim)/100) as indirim,sip_temp_adisyon_no  from sip_temp_tbl "+
            //                    " inner join tbl_kategori_urun on tbl_kategori_urun_urun_id=sip_temp_stk_krt_id "+
            //                    " inner join kategori on Kategori_id=tbl_kategori_urun_kat_id  where sip_temp_adisyon_no=@1 group by sip_temp_adisyon_no";

            sqlCom.CommandText = "select sum(((sip_temp_miktar*stk_krt_uye_fiyat))) as indirim,sip_temp_adisyon_no from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 group by sip_temp_adisyon_no";
            sqlCom.Parameters.Clear();
            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;

            SqlDataReader sqlrdr = sqlCom.ExecuteReader();
            if (sqlrdr.Read())
            {
                string adisyontutar = sqlrdr[0].ToString();
                sqlCon.Close();
                sqlCon.Open();
             
                sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_indirim_tutar=@1 WHERE sip_detay_adisyon_no=@3";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = adisyontutar;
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

            printDocument3.PrinterSettings.PrinterName = frmAnaForm.ads1;// "ADS1";
            printDocument3.Print();



        }

        private void printDocument5_PrintPage(object sender, PrintPageEventArgs e)
        {

        }
    }
}

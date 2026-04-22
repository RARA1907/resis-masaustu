using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using RESISFRONT.Models.Pos.Common;
using RESISFRONT.Pos;
using RESISFRONT.Pos.Interfaces;
using RESISFRONT.Pos.Providers;
using System.Globalization;

namespace RESISFRONT
{
    public partial class frmPosTest : Form
    {
        private SqlConnection sqlCon;
        private IPosProvider currentProvider;

        public frmPosTest()
        {
            InitializeComponent();
            sqlCon = new SqlConnection(baglanti.adres2());
        }

        private void frmPosTest_Load(object sender, EventArgs e)
        {
            // POS tipi seçimi
            cmbPosTip.Items.Add("Hugin (1)");
            cmbPosTip.Items.Add("Pavo (2)");
            cmbPosTip.Items.Add("Beko (3)");
            cmbPosTip.Items.Add("Kablosuz (4)");
            cmbPosTip.SelectedIndex = 0;

            // Ödeme tipi seçimi
            cmbOdemeTip.Items.Add("Nakit (1)");
            cmbOdemeTip.Items.Add("Kredi Kartı (2)");
            cmbOdemeTip.Items.Add("Yemek Çeki (3)");
            cmbOdemeTip.Items.Add("Açık Hesap (4)");
            cmbOdemeTip.SelectedIndex = 0;

          //  LoadAdisyonList();
        }

        private void LoadAdisyonList()
        {
            try
            {
                if (sqlCon.State == ConnectionState.Closed)
                    sqlCon.Open();

                SqlCommand cmd = new SqlCommand(@"
                    SELECT DISTINCT sip_detay_adisyon_no 
                    FROM sip_detay_tbl 
                    ORDER BY sip_detay_adisyon_no DESC", sqlCon);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbAdisyon.DataSource = dt;
                cmbAdisyon.DisplayMember = "sip_detay_adisyon_no";
                cmbAdisyon.ValueMember = "sip_detay_adisyon_no";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Adisyon listesi yüklenemedi: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnBaglan_Click(object sender, EventArgs e)
        {
            try
            {
                // POS konfigürasyonu
                var config = new PosConfiguration
                {
                    DeviceId = txtDeviceId.Text,
                    Password = txtPassword.Text,
                    ApiUrl = txtApiUrl.Text,
                    PosType = cmbPosTip.SelectedIndex + 1 // 1, 2, 3, 4
                };

                if (config.PosType == 4)
                {
                    // Kablosuz provider sabit endpoint kullandığı için ApiUrl alanı kullanılmaz.
                    config.ApiUrl = null;
                }

                // Provider oluştur
                currentProvider = PosProviderFactory.CreateProvider(
                    (PosProviderFactory.PosProviderType)config.PosType, 
                    config);

                if (config.PosType == 4)
                {
                    try
                    {
                        System.Net.ServicePointManager.SecurityProtocol =
                            System.Net.SecurityProtocolType.Tls12;

                        var client = new System.Net.Http.HttpClient();
                        client.Timeout = TimeSpan.FromSeconds(30);

                        string clientId = "1ffd5be8-8205-4ce7-8758-f54ca7e9de65";
                        string clientSecret = "f3e438dd0cd1006e3d26509d986d4de67f5bcc508348f07f7936e9df37f14008";
                        string branchId = "68dc6329-166c-4dda-aa3e-10f2a09c0d7d";

                        // Token al
                        string credentials = Convert.ToBase64String(
                            System.Text.Encoding.ASCII.GetBytes(clientId + ":" + clientSecret));

                        var req1 = new System.Net.Http.HttpRequestMessage(
                            System.Net.Http.HttpMethod.Post,
                            "https://test-api.devtokeninc.com/app-store/external/v1/auth/token");
                        req1.Headers.TryAddWithoutValidation("Authorization", "Basic " + credentials);
                        req1.Content = new System.Net.Http.FormUrlEncodedContent(new Dictionary<string, string>());
                        var resp1 = await client.SendAsync(req1);
                        string result1 = await resp1.Content.ReadAsStringAsync();
                        dynamic tokenResp = Newtonsoft.Json.JsonConvert.DeserializeObject(result1);
                        string accessToken = tokenResp.result.accessToken.ToString();

                        // Webhook URL kaydet
                        var webhookBody = new
                        {
                            callbackUrl = "https://hugin.bukkasoft.com/test/bekowh"
                        };

                        string webhookJson = Newtonsoft.Json.JsonConvert.SerializeObject(webhookBody);

                        var reqWebhook = new System.Net.Http.HttpRequestMessage(
                            System.Net.Http.HttpMethod.Post,
                            "https://test-api.devtokeninc.com/dtokc/integration/v1/client-settings");
                        reqWebhook.Headers.TryAddWithoutValidation("Authorization", "Bearer " + accessToken);
                        reqWebhook.Content = new System.Net.Http.StringContent(
                            webhookJson, System.Text.Encoding.UTF8, "application/json");

                        var respWebhook = await client.SendAsync(reqWebhook);
                        string resultWebhook = await respWebhook.Content.ReadAsStringAsync();

                        string sonuc = "✅ TOKEN ALINDI\r\n\r\n" +
                            "\r\n=== WEBHOOK KAYIT ===\r\n" +
                            "Status: " + respWebhook.StatusCode + "\r\n" +
                            resultWebhook + "\r\n\r\n";

                        // MASA 1 - 3 ürün
                        var basket1 = new
                        {
                            basketID = Guid.NewGuid().ToString(),
                            createInvoice = false,
                            documentType = 0,
                            isVoid = false,
                            checkNumber = 101,
                            title = "Masa 1",
                            items = new[] {
                                new { name = "Adana Kebap",    price = 35000, sectionNo = 2, taxPercent = 1000, quantity = 1000 },
                                new { name = "Ayran",          price = 5000,  sectionNo = 2, taxPercent = 1000, quantity = 2000 },
                                new { name = "Baklava",        price = 12000, sectionNo = 2, taxPercent = 1000, quantity = 1000 }
                            }
                        };

                        // MASA 2 - 5 ürün
                        var basket2 = new
                        {
                            basketID = Guid.NewGuid().ToString(),
                            createInvoice = false,
                            documentType = 0,
                            isVoid = false,
                            checkNumber = 102,
                            title = "Masa 2",
                            items = new[] {
                                new { name = "Izgara Köfte",   price = 28000, sectionNo = 2, taxPercent = 1000, quantity = 1000 },
                                new { name = "Pilav",          price = 8000,  sectionNo = 2, taxPercent = 1000, quantity = 1000 },
                                new { name = "Salata",         price = 7000,  sectionNo = 2, taxPercent = 1000, quantity = 1000 },
                                new { name = "Kola",           price = 6000,  sectionNo = 1, taxPercent = 2000, quantity = 2000 },
                                new { name = "Künefe",         price = 15000, sectionNo = 2, taxPercent = 1000, quantity = 1000 }
                            }
                        };

                        // MASA 3 - 2 ürün
                        var basket3 = new
                        {
                            basketID = Guid.NewGuid().ToString(),
                            createInvoice = false,
                            documentType = 0,
                            isVoid = false,
                            checkNumber = 103,
                            title = "Masa 3",
                            items = new[] {
                                new { name = "Lahmacun",       price = 18000, sectionNo = 2, taxPercent = 1000, quantity = 3000 },
                                new { name = "Şalgam",         price = 4000,  sectionNo = 2, taxPercent = 1000, quantity = 1000 }
                            }
                        };

                        // 3 sepeti sırayla gönder
                        foreach (var basket in new object[] { basket1, basket2, basket3 })
                        {
                            string json = Newtonsoft.Json.JsonConvert.SerializeObject(basket);
                            var req = new System.Net.Http.HttpRequestMessage(
                                System.Net.Http.HttpMethod.Post,
                                "https://test-api.devtokeninc.com/dtokc/integration/v1/basket");
                            req.Headers.TryAddWithoutValidation("Authorization", "Bearer " + accessToken);
                            req.Headers.TryAddWithoutValidation("branch-id", branchId);
                            req.Content = new System.Net.Http.StringContent(
                                json, System.Text.Encoding.UTF8, "application/json");

                            var resp = await client.SendAsync(req);
                            string res = await resp.Content.ReadAsStringAsync();

                            dynamic d = Newtonsoft.Json.JsonConvert.DeserializeObject(json);
                            sonuc += $"=== {d.title} (Çek:{d.checkNumber}) ===\r\n";
                            sonuc += $"Status: {resp.StatusCode}\r\n";
                            sonuc += res + "\r\n\r\n";
                        }

                        txtSonuc.Text = sonuc;
                        lblDurum.Text = "✅ 3 Masa Gönderildi";
                        lblDurum.ForeColor = Color.Green;
                    }
                    catch (Exception ex)
                    {
                        txtSonuc.Text = "HATA: " + ex.Message + "\r\n" + ex.InnerException?.Message;
                        lblDurum.Text = "❌ Exception";
                        lblDurum.ForeColor = Color.Red;
                    }
                }
                else
                {
                    // Bağlantı başarılı (gerçek test POS'a gönderim sırasında yapılacak)
                    lblDurum.Text = "✅ Provider hazır - Test için adisyon gönderebilirsiniz";
                    lblDurum.ForeColor = System.Drawing.Color.Green;
                }

                btnTestAdisyon.Enabled = true;
                btnTestOdeme.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bağlantı hatası: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblDurum.Text = "❌ Hata: " + ex.Message;
                lblDurum.ForeColor = Color.Red;
            }
        }

        private async void btnTestAdisyon_Click(object sender, EventArgs e)
        {
            if (currentProvider == null)
            {
                MessageBox.Show("Önce POS'a bağlanın!", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbAdisyon.SelectedItem == null)
            {
                MessageBox.Show("Adisyon seçin!", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string adisyonNo = cmbAdisyon.SelectedValue.ToString();
                
                btnTestAdisyon.Enabled = false;
                lblDurum.Text = "⏳ Gönderiliyor...";
                lblDurum.ForeColor = Color.Blue;

                // Tam adisyon gönder
                var response = await PosOrderHelper.SendOrderToPosAsync(
                    currentProvider, sqlCon, adisyonNo);

                if (response.IsSuccess)
                {
                    lblDurum.Text = $"✅ Başarılı: {response.Message}";
                    lblDurum.ForeColor = System.Drawing.Color.Green;
                    txtSonuc.Text = $"Fiş No: {response.InvoiceNumber}\r\n" +
                                   $"Mesaj: {response.Message}\r\n" +
                                   $"Tarih: {response.ResponseDate}\r\n" +
                                   $"Yanıt: {response.RawResponse}";
                }
                else
                {
                    lblDurum.Text = $"❌ Hata: {response.Message}";
                    lblDurum.ForeColor = System.Drawing.Color.Red;
                    txtSonuc.Text = $"Hata: {response.Message}\r\n" +
                                   $"Kod: {response.ErrorCode}\r\n" +
                                   $"Yanıt: {response.RawResponse}";
                }
            }
            catch (Exception ex)
            {
                lblDurum.Text = $"❌ Hata: {ex.Message}";
                lblDurum.ForeColor = System.Drawing.Color.Red;
                txtSonuc.Text = $"Hata: {ex.Message}\r\n{ex.StackTrace}";
            }
            finally
            {
                btnTestAdisyon.Enabled = true;
            }
        }

        private async void btnTestOdeme_Click(object sender, EventArgs e)
        {
            if (currentProvider == null)
            {
                MessageBox.Show("Önce POS'a bağlanın!", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbAdisyon.SelectedItem == null)
            {
                MessageBox.Show("Adisyon seçin!", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtOdemeTutar.Text))
            {
                MessageBox.Show("Ödeme tutarı girin!", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string adisyonNo = cmbAdisyon.SelectedValue.ToString();
                decimal odemeTutari = Convert.ToDecimal(txtOdemeTutar.Text);
                int odemeTip = cmbOdemeTip.SelectedIndex + 1; // 1, 2, 3, 4

                btnTestOdeme.Enabled = false;
                lblDurum.Text = "⏳ Gönderiliyor...";
                lblDurum.ForeColor = Color.Blue;

                // Önce ödeme kaydı yap (test için)
                if (sqlCon.State == ConnectionState.Closed)
                    sqlCon.Open();

                SqlCommand cmdInsert = new SqlCommand(@"
                    INSERT INTO odeme_tbl 
                    (odeme_adisyon_no, odeme_tutar, odeme_tip, odeme_kaynak_tnm_id, odeme_tarih, odeme_ek_kllnc_tnm_id, odeme_ek_kayit_zaman, odeme_fis_kesildi)
                    VALUES 
                    (@adisyon, @tutar, @tip, '0', @tarih, @kullanici, @zaman, 0)", sqlCon);
                cmdInsert.Parameters.AddWithValue("@adisyon", adisyonNo);
                cmdInsert.Parameters.AddWithValue("@tutar", odemeTutari);
                cmdInsert.Parameters.AddWithValue("@tip", odemeTip.ToString());
                cmdInsert.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                cmdInsert.Parameters.AddWithValue("@kullanici", frmAnaForm.kullaniciId ?? "1");
                cmdInsert.Parameters.AddWithValue("@zaman", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                
                cmdInsert.ExecuteNonQuery();

                // Son eklenen ödeme ID'sini al
                SqlCommand cmdGetId = new SqlCommand(@"
                    SELECT MAX(odeme_id) as son_id 
                    FROM odeme_tbl 
                    WHERE odeme_adisyon_no = @adisyon", sqlCon);
                cmdGetId.Parameters.AddWithValue("@adisyon", adisyonNo);
                
                int odemeId = Convert.ToInt32(cmdGetId.ExecuteScalar());

                // Parça parça ödeme gönder
                var response = await PosOrderHelper.SendPaymentToPosAsync(
                    currentProvider, sqlCon, adisyonNo, odemeTutari, odemeId);

                if (response.IsSuccess)
                {
                    // Fiş kesildi olarak işaretle
                    SqlCommand cmdUpdate = new SqlCommand(@"
                        UPDATE odeme_tbl 
                        SET odeme_fis_kesildi = 1 
                        WHERE odeme_id = @odemeId", sqlCon);
                    cmdUpdate.Parameters.AddWithValue("@odemeId", odemeId);
                    cmdUpdate.ExecuteNonQuery();

                    lblDurum.Text = $"✅ Başarılı: {response.Message}";
                    lblDurum.ForeColor = System.Drawing.Color.Green;
                    txtSonuc.Text = $"Ödeme ID: {odemeId}\r\n" +
                                   $"Fiş No: {response.InvoiceNumber}\r\n" +
                                   $"Mesaj: {response.Message}\r\n" +
                                   $"Tarih: {response.ResponseDate}";
                }
                else
                {
                    lblDurum.Text = $"❌ Hata: {response.Message}";
                    lblDurum.ForeColor = System.Drawing.Color.Red;
                    txtSonuc.Text = $"Hata: {response.Message}\r\n" +
                                   $"Kod: {response.ErrorCode}\r\n" +
                                   $"Yanıt: {response.RawResponse}";
                }
            }
            catch (Exception ex)
            {
                lblDurum.Text = $"❌ Hata: {ex.Message}";
                lblDurum.ForeColor = System.Drawing.Color.Red;
                txtSonuc.Text = $"Hata: {ex.Message}\r\n{ex.StackTrace}";
            }
            finally
            {
                btnTestOdeme.Enabled = true;
            }
        }

        private void btnFisKesilmeyenler_Click(object sender, EventArgs e)
        {
            try
            {
                if (sqlCon.State == ConnectionState.Closed)
                    sqlCon.Open();

                var list = PosFisKesmeHelper.FisKesilmeyenOdemeleriGetir(sqlCon);

                dgvSonuc.DataSource = null;
                dgvSonuc.DataSource = list.Select(d => new
                {
                    OdemeId = d["odeme_id"],
                    AdisyonNo = d["odeme_adisyon_no"],
                    Tutar = d["odeme_tutar"],
                    OdemeTip = d["odeme_tip"],
                    Tarih = d["odeme_tarih"],
                    FisKesildi = d["odeme_fis_kesildi"]
                }).ToList();

                lblDurum.Text = $"📊 {list.Count} adet fiş kesilmemiş ödeme bulundu";
                lblDurum.ForeColor = System.Drawing.Color.Blue;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXRaporuKarsilastir_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtPosFisSayisi.Text))
                {
                    MessageBox.Show("POS cihazındaki fiş sayısını girin!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int posFisSayisi = Convert.ToInt32(txtPosFisSayisi.Text);
                int posCihazId = 1; // Varsayılan, gerçekte combobox'tan seçilebilir

                var karsilastirma = PosFisKesmeHelper.XRaporuKarsilastir(
                    sqlCon,
                    dtpBaslangic.Value,
                    dtpBitis.Value,
                    posCihazId,
                    posFisSayisi);

                txtSonuc.Text = $"X Raporu Karşılaştırması\r\n" +
                               $"========================\r\n" +
                               $"Sistem Fiş Sayısı: {karsilastirma.SistemFisSayisi}\r\n" +
                               $"POS Cihaz Fiş Sayısı: {karsilastirma.PosCihazFisSayisi}\r\n" +
                               $"Fark: {karsilastirma.Fark}\r\n" +
                               $"Tarih Aralığı: {karsilastirma.BaslangicTarih:dd.MM.yyyy} - {karsilastirma.BitisTarih:dd.MM.yyyy}\r\n" +
                               $"\r\n{karsilastirma.Uyari}";

                if (karsilastirma.RiskVar)
                {
                    lblDurum.Text = $"⚠️ {karsilastirma.Uyari}";
                    lblDurum.ForeColor = System.Drawing.Color.Orange;
                    MessageBox.Show(karsilastirma.Uyari, "Vergi Riski!", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    lblDurum.Text = $"✅ {karsilastirma.Uyari}";
                    lblDurum.ForeColor = System.Drawing.Color.Green;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnTemizle_Click(object sender, EventArgs e)
        {
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                var client = new System.Net.Http.HttpClient();
                
                // Token al
                string clientId = "1ffd5be8-8205-4ce7-8758-f54ca7e9de65";
                string clientSecret = "f3e438dd0cd1006e3d26509d986d4de67f5bcc508348f07f7936e9df37f14008";
                string credentials = Convert.ToBase64String(
                    System.Text.Encoding.ASCII.GetBytes(clientId + ":" + clientSecret));
                
                var tokenReq = new System.Net.Http.HttpRequestMessage(
                    System.Net.Http.HttpMethod.Post,
                    "https://test-api.devtokeninc.com/app-store/external/v1/auth/token");
                tokenReq.Headers.TryAddWithoutValidation("Authorization", "Basic " + credentials);
                tokenReq.Content = new System.Net.Http.FormUrlEncodedContent(
                    new Dictionary<string, string> { { "grant_type", "client_credentials" } });
                var tokenResp = await client.SendAsync(tokenReq);
                string tokenResult = await tokenResp.Content.ReadAsStringAsync();
                dynamic tokenData = Newtonsoft.Json.JsonConvert.DeserializeObject(tokenResult);
                string accessToken = tokenData?.result?.accessToken?.ToString() ?? "";

                // Açık basketleri al
                var listReq = new System.Net.Http.HttpRequestMessage(
                    System.Net.Http.HttpMethod.Get,
                    "https://test-api.devtokeninc.com/dtokc/integration/v1/baskets/open");
                listReq.Headers.TryAddWithoutValidation("Authorization", "Bearer " + accessToken);
                listReq.Headers.TryAddWithoutValidation("terminal-id", "AV0000089500");
                var listResp = await client.SendAsync(listReq);
                string listResult = await listResp.Content.ReadAsStringAsync();

                txtSonuc.Text = "Açık Basketler:\r\n" + listResult;
            }
            catch(Exception ex)
            {
                txtSonuc.Text = "HATA: " + ex.Message;
            }
        }
    }
}


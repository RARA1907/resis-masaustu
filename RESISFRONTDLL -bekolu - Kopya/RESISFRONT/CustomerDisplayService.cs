using System;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace RESISFRONT
{
    /// <summary>
    /// Müşteri ekranı API. Adres: app.config içindeki MusteriEkraniApiUrl (yoksa http://localhost:5050).
    /// Sunucu başka PC ise örn. http://192.168.1.10:5050 yazın.
    /// Açık/kapalı: <see cref="RefreshFromSirket"/> — <c>sirket_tbl.sirket_alan_kod</c> = 0 iken HTTP açık, 1 iken kapalı;
    /// ayrıca <c>sirket_tbl.sirket_customer_durum</c> = 1 iken müşteri ekranı açık, 0 iken kapalı (her iki koşul gerekir).
    /// </summary>
    public sealed class CustomerDisplayService
    {
        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        private static readonly string ApiBaseUrl = ConfigurationManager.AppSettings["MusteriEkraniApiUrl"]?.Trim() ?? "http://localhost:5050";
        private static readonly string ApiKey = ConfigurationManager.AppSettings["MusteriEkraniApiKey"]?.Trim() ?? "RESIDE-DISPLAY-SECRET-KEY-2024";

        /// <summary>
        /// Blazor müşteri ekranı kök adresi (örn. http://localhost:5051). API adresi (<see cref="ApiBaseUrl"/>) ile aynı olmak zorunda değildir;
        /// ResiDE.CustomerDisplay.Blazor ayrı hostta çalışır, API 5050&apos;dedir.
        /// </summary>
        private static string WebViewBaseUrl =>
            ConfigurationManager.AppSettings["MusteriEkraniWebViewBaseUrl"]?.Trim() ?? "http://localhost:5051";

        /// <summary>
        /// WebView2 ile açılacak tam URL: <c>{WebViewBaseUrl}/display/{kullaniciId}</c>.
        /// </summary>
        public static string BuildMusteriEkraniWebViewUrl(int kullaniciId)
        {
            return WebViewBaseUrl.TrimEnd('/') + "/display/" + kullaniciId.ToString(CultureInfo.InvariantCulture);
        }

        private static bool _musteriEkranHttpAktif;

        /// <summary>
        /// <c>sirket_alan_kod</c>: <c>"0"</c> = HTTP ile müşteri ekranına bildirim açık, <c>"1"</c> = kapalı.
        /// <c>sirket_customer_durum</c>: <c>"1"</c> = müşteri ekranı kullanılsın, <c>"0"</c> = kullanılmasın.
        /// İkisi de uygun olmalı. <paramref name="customerDurum"/> null/boş ise eski kurulum uyumu için <c>"1"</c> kabul edilir.
        /// </summary>
        public static void RefreshFromSirket(string alanKod, string customerDurum)
        {
            var alan = (alanKod ?? "").Trim();
            var cust = string.IsNullOrWhiteSpace(customerDurum) ? "1" : customerDurum.Trim();
            _musteriEkranHttpAktif = alan == "0" && cust == "1";
        }

        /// <summary>
        /// <see cref="SqlDataReader"/> üzerinden <c>sirket_alan_kod</c> ve varsa <c>sirket_customer_durum</c> okur.
        /// </summary>
        public static void RefreshFromSirketReader(SqlDataReader dr)
        {
            var alan = dr["sirket_alan_kod"]?.ToString();
            string cust;
            try
            {
                cust = dr["sirket_customer_durum"]?.ToString() ?? "1";
            }
            catch
            {
                cust = "1";
            }

            RefreshFromSirket(alan, cust);
        }

        /// <summary>
        /// Eski çağrılar: yalnızca alan kodu. Müşteri ekranı açık varsayılır.
        /// </summary>
        public static void RefreshFromSirketAlanKod(string value)
        {
            RefreshFromSirket(value, "1");
        }

        /// <summary>
        /// Son <see cref="RefreshFromSirket"/> değerine göre; çağrı yoksa false.
        /// </summary>
        public static bool IsEnabled => _musteriEkranHttpAktif;

        public Task SiparisGuncelleAsync(int kullaniciId, string adisyonNo)
        {
            if (!IsEnabled)
                return Task.CompletedTask;
            return PostAsync("/api/adisyon/guncelle", kullaniciId, adisyonNo);
        }

        public Task EkraniTemizleAsync(int kullaniciId)
        {
            if (!IsEnabled)
                return Task.CompletedTask;
            return PostAsync("/api/adisyon/temizle", kullaniciId);
        }

        public Task HizliSatisAcildiAsync(int kullaniciId, string adisyonNo)
        {
            if (!IsEnabled)
                return Task.CompletedTask;
            return PostAsync("/api/adisyon/hizlisatis-acildi", kullaniciId, adisyonNo);
        }

        public Task AktifKullaniciBildirAsync(int kullaniciId)
        {
            if (!IsEnabled)
                return Task.CompletedTask;
            return PostAsync("/api/adisyon/aktif-kullanici", kullaniciId);
        }

        public Task OturumSifirlaAsync(int kullaniciId)
        {
            if (!IsEnabled)
                return Task.CompletedTask;
            return PostAsync("/api/adisyon/oturum-sifirla", kullaniciId);
        }

        /// <summary>
        /// Uygulama beklenmedik hata ile kapanırken müşteri ekranını zorla karşılama moduna döndürür.
        /// IsEnabled kontrolünü atlar.
        /// </summary>
        public Task OturumSifirlaZorlaAsync(int kullaniciId = 0)
        {
            return PostAsync("/api/adisyon/oturum-sifirla", kullaniciId);
        }

        private static async Task PostAsyncStatic(string path, int kullaniciId)
        {
            var json = JsonConvert.SerializeObject(new { KullaniciId = kullaniciId, ApiKey = ApiKey });
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var resp = await Http.PostAsync(ApiBaseUrl + path, content).ConfigureAwait(false);
            if (!resp.IsSuccessStatusCode)
                Trace.WriteLine($"[MüşteriEkranı] {path} HTTP {(int)resp.StatusCode} — URL={ApiBaseUrl}");
        }

        private static async Task PostAsync(string path, int kullaniciId)
        {
            try
            {
                await PostAsyncStatic(path, kullaniciId).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"[MüşteriEkranı] {path} hata: {ex.Message}");
            }
        }

        private static async Task PostAsync(string path, int kullaniciId, string adisyonNo)
        {
            try
            {
                var json = JsonConvert.SerializeObject(new { KullaniciId = kullaniciId, AdisyonNo = adisyonNo, ApiKey = ApiKey });
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var resp = await Http.PostAsync(ApiBaseUrl + path, content).ConfigureAwait(false);
                if (!resp.IsSuccessStatusCode)
                    Trace.WriteLine($"[MüşteriEkranı] {path} HTTP {(int)resp.StatusCode} — URL={ApiBaseUrl}");
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"[MüşteriEkranı] {path} hata: {ex.Message}");
            }
        }
    }
}

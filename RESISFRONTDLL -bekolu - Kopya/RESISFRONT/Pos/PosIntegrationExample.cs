using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using RESISFRONT.Models.Pos.Common;
using RESISFRONT.Pos.Interfaces;
using RESISFRONT.Pos.Providers;

namespace RESISFRONT.Pos
{
    /// <summary>
    /// POS entegrasyon kullanım örnekleri
    /// Bu dosya sadece örnek amaçlıdır, gerçek kullanım için frmAdisyonSec.cs'e entegre edilmelidir
    /// </summary>
    public class PosIntegrationExample
    {
        /// <summary>
        /// Örnek 1: Hugin ile sipariş gönderme (yeni yapı)
        /// </summary>
        public static async Task<string> Example1_SendOrderWithHugin(SqlConnection sqlCon, string adisyonNo, string cid, string password)
        {
            // 1. Konfigürasyon oluştur
            var config = new PosConfiguration
            {
                DeviceId = cid,
                Password = password,
                IsLocal = false,
                PosType = 1, // Hugin
                Name = "Hugin POS"
            };

            // 2. Provider oluştur
            IPosProvider provider = new HuginPosProvider();
            provider.SetConfiguration(config);

            // 3. Helper ile sipariş gönder
            var response = await PosOrderHelper.SendOrderToPosAsync(provider, sqlCon, adisyonNo);

            if (response.IsSuccess)
                return $"✅ Başarılı: {response.Message}";
            else
                return $"❌ Hata: {response.Message}";
        }

        /// <summary>
        /// Örnek 2: Factory ile provider oluşturma
        /// </summary>
        public static async Task<string> Example2_UseFactory(SqlConnection sqlCon, string adisyonNo, int posType, string deviceId, string password)
        {
            // 1. Konfigürasyon
            var config = new PosConfiguration
            {
                DeviceId = deviceId,
                Password = password,
                IsLocal = false,
                PosType = posType
            };

            // 2. Factory ile provider oluştur
            IPosProvider provider = PosProviderFactory.CreateProvider((PosProviderFactory.PosProviderType)posType, config);

            // 3. Sipariş gönder
            var response = await PosOrderHelper.SendOrderToPosAsync(provider, sqlCon, adisyonNo);

            return response.IsSuccess ? "✅ Başarılı" : $"❌ Hata: {response.Message}";
        }

        /// <summary>
        /// Örnek 3: Pavo ile sipariş gönderme
        /// </summary>
        public static async Task<string> Example3_SendOrderWithPavo(SqlConnection sqlCon, string adisyonNo, string apiUrl, string apiKey)
        {
            var config = new PosConfiguration
            {
                DeviceId = null,
                Password = apiKey,
                ApiUrl = apiUrl,
                IsLocal = false,
                PosType = 2 // Pavo
            };

            IPosProvider provider = new PavoPosProvider();
            provider.SetConfiguration(config);

            var response = await PosOrderHelper.SendOrderToPosAsync(provider, sqlCon, adisyonNo);

            return response.IsSuccess ? "✅ Başarılı" : $"❌ Hata: {response.Message}";
        }

        /// <summary>
        /// Örnek 4: Beko ile sipariş gönderme (döviz ile)
        /// </summary>
        public static async Task<string> Example4_SendOrderWithBekoCurrency(SqlConnection sqlCon, string adisyonNo, string deviceId, string password, int currencyId)
        {
            var config = new PosConfiguration
            {
                DeviceId = deviceId,
                Password = password,
                IsLocal = false,
                PosType = 3 // Beko
            };

            IPosProvider provider = new BekoPosProvider();
            provider.SetConfiguration(config);

            // Sipariş request'ini oluştur
            var request = await PosOrderHelper.BuildOrderRequestFromAdisyonAsync(sqlCon, adisyonNo);

            // Döviz ödemesi ekle
            request.Payments.Clear();
            request.Payments.Add(new PosPaymentItem
            {
                Amount = request.TotalAmount - request.DiscountAmount,
                PaymentType = PosPaymentType.CurrencyCreditCard, // Döviz kredi kartı
                CurrencyId = currencyId // 1: USD, 2: EUR, 3: GBP, 4: RUB, 5: JPY
            });

            var response = await provider.SendOrderAsync(request);

            return response.IsSuccess ? "✅ Başarılı" : $"❌ Hata: {response.Message}";
        }

        /// <summary>
        /// Örnek 5: Veritabanından POS tipini al ve kullan
        /// </summary>
        public static async Task<string> Example5_UsePosFromDatabase(SqlConnection sqlCon, string adisyonNo, int yazarKasaId)
        {
            // Veritabanından POS bilgilerini çek
            SqlCommand cmd = new SqlCommand(@"
                SELECT YazarKasaAdi, YazarKasaCid, YazarKasaPass, YazarKasaTip 
                FROM YazarKasaTanim 
                WHERE YazarKasaId = @id", sqlCon);
            cmd.Parameters.AddWithValue("@id", yazarKasaId);

            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                if (dr.Read())
                {
                    string cid = dr["YazarKasaCid"].ToString();
                    string pass = dr["YazarKasaPass"].ToString();
                    int posType = Convert.ToInt32(dr["YazarKasaTip"] ?? 1); // Varsayılan: Hugin

                    var config = new PosConfiguration
                    {
                        DeviceId = cid,
                        Password = pass,
                        PosType = posType,
                        IsLocal = false
                    };

                    IPosProvider provider = PosProviderFactory.CreateProvider((PosProviderFactory.PosProviderType)posType, config);
                    var response = await PosOrderHelper.SendOrderToPosAsync(provider, sqlCon, adisyonNo);

                    return response.IsSuccess ? "✅ Başarılı" : $"❌ Hata: {response.Message}";
                }
            }

            return "❌ POS cihazı bulunamadı";
        }
    }
}


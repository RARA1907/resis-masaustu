using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using RESISFRONT.Models.Pos.Common;
using RESISFRONT.Pos.Interfaces;
using RESISFRONT;

namespace RESISFRONT.Pos
{
    /// <summary>
    /// POS sipariş helper - Veritabanından sipariş verilerini çekip POS formatına dönüştürür
    /// </summary>
    public static class PosOrderHelper
    {
        /// <summary>
        /// Veritabanından adisyon bilgilerini çekip PosOrderRequest'e dönüştürür
        /// </summary>
        public static async Task<PosOrderRequest> BuildOrderRequestFromAdisyonAsync(
            SqlConnection sqlCon, 
            string adisyonNo)
        {
            int.TryParse(adisyonNo?.Trim(), out int parsedOrderId);
            var request = new PosOrderRequest
            {
                OrderCode = adisyonNo,
                OrderId = parsedOrderId,
                OrderDate = DateTime.Now
            };

            if (sqlCon.State == System.Data.ConnectionState.Closed)
                sqlCon.Open();

            try
            {
                // 1. Adisyon üst bilgileri (Hugin mantığı ile aynı)
                SqlCommand cmd1 = new SqlCommand(@"
                    SELECT masa_ad, sip_detay_tutar, sip_detay_indirim_tutar 
                    FROM sip_detay_tbl 
                    INNER JOIN masa_tbl ON masa_id = sip_detay_masa_id 
                    WHERE sip_detay_adisyon_no = @adisyon", sqlCon);
                cmd1.Parameters.AddWithValue("@adisyon", adisyonNo);

                using (SqlDataReader dr = cmd1.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        request.TableName = dr["masa_ad"].ToString();
                        request.TotalAmount = Convert.ToDecimal(dr["sip_detay_tutar"]);
                        request.DiscountAmount = Convert.ToDecimal(dr["sip_detay_indirim_tutar"]);
                    }
                }

                // 2. Diptutar hesapla (Hugin mantığı ile aynı)
                SqlCommand cmd4 = new SqlCommand(@"
                    SELECT 
                        SUM(sip_temp_tutar) AS tutar 
                    FROM sip_detay_tbl 
                    INNER JOIN sip_temp_tbl ON sip_temp_adisyon_no = sip_detay_adisyon_no 
                    INNER JOIN stk_krt_tbl ON sip_temp_stk_krt_id = stk_krt_id 
                    WHERE sip_detay_adisyon_no = @adisyon", sqlCon);
                cmd4.Parameters.AddWithValue("@adisyon", adisyonNo);
                
                decimal diptutar = 0;
                decimal ekletutar = 0;
                using (SqlDataReader dr4 = cmd4.ExecuteReader())
                {
                    if (dr4.Read())
                    {
                        diptutar = Convert.ToDecimal(dr4["tutar"] ?? 0);
                    }
                }
                
                if (request.TotalAmount > diptutar)
                    ekletutar = request.TotalAmount - diptutar;

                // 3. Ürünler - fatura tipine göre gruplu (Hugin mantığı ile aynı)
                SqlCommand cmd2 = new SqlCommand(@"
                    SELECT 
                        SUM(sip_temp_tutar) AS tutar, 
                        stk_krt_fatura_tip,
                        ISNULL(y.YazarkasaTipDepId, 1) as DepartmanId
                    FROM sip_detay_tbl 
                    INNER JOIN sip_temp_tbl ON sip_temp_adisyon_no = sip_detay_adisyon_no 
                    INNER JOIN stk_krt_tbl ON sip_temp_stk_krt_id = stk_krt_id 
                    LEFT JOIN YazarkasaTip y ON stk_krt_fatura_tip = y.YazarkasaTipAciklama
                    WHERE sip_detay_adisyon_no = @adisyon 
                    GROUP BY stk_krt_fatura_tip, y.YazarkasaTipDepId
                    ORDER BY stk_krt_fatura_tip DESC", sqlCon);
                cmd2.Parameters.AddWithValue("@adisyon", adisyonNo);

                List<PosOrderItem> items = new List<PosOrderItem>();

                using (SqlDataReader dr2 = cmd2.ExecuteReader())
                {
                    while (dr2.Read())
                    {
                        string faturaTipi = dr2["stk_krt_fatura_tip"].ToString();
                        decimal tutar = Convert.ToDecimal(dr2["tutar"]);

                        int department = 1;
                        int kdv = 10;
                        
                        // Departman ID'sini veritabanından al (eğer varsa)
                        if (dr2["DepartmanId"] != null && dr2["DepartmanId"] != DBNull.Value)
                        {
                            department = Convert.ToInt32(dr2["DepartmanId"]);
                        }

                        if (faturaTipi == "YEMEK BEDELİ")
                        {
                            if (ekletutar > 0)
                                tutar = ekletutar + tutar;

                            if (department == 1) // Eğer departman ID yoksa varsayılan
                                department = 1;
                            kdv = 10;
                        }
                        else if (faturaTipi == "ALKOLSUZ İÇECEK")
                        {
                            if (department == 1) // Eğer departman ID yoksa varsayılan
                                department = 2;
                            kdv = 10;
                        }
                        else if (faturaTipi == "ALKOLLÜ İÇECEK")
                        {
                            if (department == 1) // Eğer departman ID yoksa varsayılan
                                department = 3;
                            kdv = 20;
                        }
                        else if (faturaTipi == "NARGİLE")
                        {
                            if (department == 1) // Eğer departman ID yoksa varsayılan
                                department = 4;
                            kdv = 20;
                        }

                        items.Add(new PosOrderItem
                        {
                            Name = faturaTipi,
                            Quantity = 1,
                            Price = tutar,
                            Amount = tutar,
                            TaxPercent = kdv,
                            DepartmentId = department
                        });
                    }
                }

                request.Items = items;

                // 3. Toplam tutarı hesapla
                decimal netToplam = request.TotalAmount - request.DiscountAmount;
                decimal yazarkasaLimit = frmAnaForm.GetSirketYazarkasaLimitAsDecimal();
                request.IsEInvoice = netToplam >= yazarkasaLimit;

                // 4. Ödeme kalemi (varsayılan: nakit)
                request.Payments = new List<PosPaymentItem>
                {
                    new PosPaymentItem
                    {
                        Amount = netToplam,
                        PaymentType = PosPaymentType.Cash
                    }
                };

                // 5. E-fatura için müşteri bilgileri
                if (request.IsEInvoice)
                {
                    request.CustomerInfo = new PosCustomerInfo
                    {
                        Name = "Müşteri",
                        TaxNumber = "11111111111",
                        Email = "email@email.com",
                        TaxOffice = "Kadıköy"
                    };
                }

                // 6. Footer notları
                request.FooterNotes = new List<string> { adisyonNo };

                return request;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error building order request from adisyon: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Kablosuz (Beko) için adisyon kalemleri ürün bazlı — stk_krt / sip_temp satır detayı.
        /// </summary>
        public static async Task<PosOrderRequest> BuildOrderRequestFromAdisyonForBekoAsync(
            SqlConnection sqlCon,
            string adisyonNo)
        {
            int.TryParse(adisyonNo?.Trim(), out int parsedOrderId);
            var request = new PosOrderRequest
            {
                OrderCode = adisyonNo,
                OrderId = parsedOrderId,
                OrderDate = DateTime.Now
            };

            if (sqlCon.State == System.Data.ConnectionState.Closed)
                sqlCon.Open();

            try
            {
                SqlCommand cmd1 = new SqlCommand(@"
                    SELECT masa_ad, sip_detay_tutar, sip_detay_indirim_tutar 
                    FROM sip_detay_tbl 
                    INNER JOIN masa_tbl ON masa_id = sip_detay_masa_id 
                    WHERE sip_detay_adisyon_no = @adisyon", sqlCon);
                cmd1.Parameters.AddWithValue("@adisyon", adisyonNo);

                using (SqlDataReader dr = cmd1.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        request.TableName = dr["masa_ad"].ToString();
                        request.TotalAmount = Convert.ToDecimal(dr["sip_detay_tutar"]);
                        request.DiscountAmount = Convert.ToDecimal(dr["sip_detay_indirim_tutar"]);
                    }
                }

                SqlCommand cmd2 = new SqlCommand(@"
                    SELECT 
                        stk_krt_ad,
                        stk_krt_fatura_tip,
                        SUM(sip_temp_miktar) AS toplam_adet,
                        SUM(sip_temp_tutar) AS toplam_tutar,
                        CASE WHEN SUM(sip_temp_miktar) > 0 
                             THEN SUM(sip_temp_tutar) / SUM(sip_temp_miktar) 
                             ELSE 0 END AS birim_fiyat,
                        ISNULL(y.YazarkasaTipDepId, 1) as DepartmanId,
                        ISNULL(stk_krt_satis_kdv, 10) as KdvOrani
                    FROM sip_temp_tbl 
                    INNER JOIN stk_krt_tbl ON sip_temp_stk_krt_id = stk_krt_id 
                    LEFT JOIN YazarkasaTip y ON stk_krt_fatura_tip = y.YazarkasaTipAciklama
                    WHERE sip_temp_adisyon_no = @adisyon 
                    AND ISNULL(sip_temp_ikram, 0) = 0
                    GROUP BY stk_krt_ad, stk_krt_fatura_tip, y.YazarkasaTipDepId, stk_krt_satis_kdv
                    ORDER BY stk_krt_fatura_tip", sqlCon);
                cmd2.Parameters.AddWithValue("@adisyon", adisyonNo);

                List<PosOrderItem> items = new List<PosOrderItem>();
                using (SqlDataReader dr2 = cmd2.ExecuteReader())
                {
                    while (dr2.Read())
                    {
                        string urunAdi = dr2["stk_krt_ad"].ToString();
                        if (string.IsNullOrWhiteSpace(urunAdi)) continue;

                        decimal adet = Convert.ToDecimal(dr2["toplam_adet"]);
                        decimal tutar = Convert.ToDecimal(dr2["toplam_tutar"]);
                        decimal fiyat = Convert.ToDecimal(dr2["birim_fiyat"]);
                        int department = dr2["DepartmanId"] != DBNull.Value ? Convert.ToInt32(dr2["DepartmanId"]) : 1;
                        int kdv = dr2["KdvOrani"] != DBNull.Value ? Convert.ToInt32(dr2["KdvOrani"]) : 10;

                        items.Add(new PosOrderItem
                        {
                            Name = urunAdi,
                            Quantity = adet,
                            Price = fiyat,
                            Amount = tutar,
                            TaxPercent = kdv,
                            DepartmentId = department
                        });
                    }
                }
                request.Items = items;

                decimal netToplam = request.TotalAmount - request.DiscountAmount;
                decimal yazarkasaLimit = frmAnaForm.GetSirketYazarkasaLimitAsDecimal();
                request.IsEInvoice = netToplam >= yazarkasaLimit;

                request.Payments = new List<PosPaymentItem>
                {
                    new PosPaymentItem
                    {
                        Amount = netToplam,
                        PaymentType = PosPaymentType.Cash
                    }
                };

                if (request.IsEInvoice)
                {
                    request.CustomerInfo = new PosCustomerInfo
                    {
                        Name = "Müşteri",
                        TaxNumber = "11111111111",
                        Email = "email@email.com",
                        TaxOffice = "Kadıköy"
                    };
                }

                request.FooterNotes = new List<string> { adisyonNo };

                await Task.CompletedTask;
                return request;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error building Beko order request from adisyon: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Siparişi POS'a gönderir
        /// </summary>
        public static async Task<PosOrderResponse> SendOrderToPosAsync(
            IPosProvider provider,
            SqlConnection sqlCon,
            string adisyonNo)
        {
            var request = await BuildOrderRequestFromAdisyonAsync(sqlCon, adisyonNo);
            return await provider.SendOrderAsync(request);
        }

        /// <summary>
        /// Parça parça ödeme için POS request oluşturur
        /// NOT: Tutar bazlı ödeme - hangi ürünlerden olduğu önemli değil, sadece tutar gönderilir
        /// Örnek: 1300 TL hesap, birisi 300 TL ödüyor - sadece 300 TL gönderilir, ürün detayı yok
        /// </summary>
        public static async Task<PosOrderRequest> BuildOrderRequestFromPaymentAsync(
            SqlConnection sqlCon,
            string adisyonNo,
            decimal odemeTutari,
            int odemeId)
        {
            int.TryParse(adisyonNo?.Trim(), out int paymentOrderId);
            var request = new PosOrderRequest
            {
                OrderCode = $"{adisyonNo}-{odemeId}", // Benzersiz kod: ADISYON-ODEME_ID
                OrderId = paymentOrderId,
                OrderDate = DateTime.Now
            };

            if (sqlCon.State == System.Data.ConnectionState.Closed)
                sqlCon.Open();

            try
            {
                // 1. Masa bilgisi
                SqlCommand cmd1 = new SqlCommand(@"
                    SELECT masa_ad 
                    FROM sip_detay_tbl 
                    INNER JOIN masa_tbl ON masa_id = sip_detay_masa_id 
                    WHERE sip_detay_adisyon_no = @adisyon", sqlCon);
                cmd1.Parameters.AddWithValue("@adisyon", adisyonNo);

                using (SqlDataReader dr = cmd1.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        request.TableName = dr["masa_ad"].ToString();
                    }
                }

                // 2. Ödeme bilgisi (odeme_tbl'dan al)
                SqlCommand cmd3 = new SqlCommand(@"
                    SELECT odeme_tip, odeme_tutar 
                    FROM odeme_tbl 
                    WHERE odeme_id = @odemeId", sqlCon);
                cmd3.Parameters.AddWithValue("@odemeId", odemeId);

                string odemeTip = "1"; // Varsayılan nakit
                using (SqlDataReader dr3 = cmd3.ExecuteReader())
                {
                    if (dr3.Read())
                    {
                        odemeTip = dr3["odeme_tip"].ToString();
                    }
                }

                // 3. Tutar bazlı ödeme - ürün detayı yok, sadece genel bir kalem
                // Adisyonun genel fatura tiplerine göre tutarı dağıt (ama detay yok)
                // Veya sadece "PARÇALI ÖDEME" olarak tek kalem gönder
                
                // Seçenek 1: Adisyonun fatura tiplerine göre tutarı oransal dağıt (ama ürün detayı yok)
                // Seçenek 2: Sadece tek kalem "PARÇALI ÖDEME" olarak gönder
                
                // Şimdilik Seçenek 2 ile gidelim - sadece tutar, ürün detayı yok
                request.Items = new List<PosOrderItem>
                {
                    new PosOrderItem
                    {
                        Name = "PARÇALI ÖDEME", // Genel başlık
                        Quantity = 1,
                        Price = odemeTutari,
                        Amount = odemeTutari,
                        TaxPercent = 10, // Varsayılan KDV
                        DepartmentId = 1 // Varsayılan departman
                    }
                };

                request.TotalAmount = odemeTutari;
                request.DiscountAmount = 0;

                // 4. Ödeme bilgisi
                PosPaymentType paymentType = GetPaymentTypeFromOdemeTip(odemeTip);
                request.Payments = new List<PosPaymentItem>
                {
                    new PosPaymentItem
                    {
                        Amount = odemeTutari,
                        PaymentType = paymentType
                    }
                };

                // 5. E-fatura kontrolü (şirket yazarkasa limiti)
                request.IsEInvoice = odemeTutari >= frmAnaForm.GetSirketYazarkasaLimitAsDecimal();

                if (request.IsEInvoice)
                {
                    request.CustomerInfo = new PosCustomerInfo
                    {
                        Name = "Müşteri",
                        TaxNumber = "11111111111",
                        Email = "email@email.com",
                        TaxOffice = "Kadıköy"
                    };
                }

                request.FooterNotes = new List<string> { $"{adisyonNo} - Parçalı Ödeme #{odemeId}" };

                return request;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error building order request from payment: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Adisyon parçalama için seçilen ürünlerden POS request oluşturur
        /// </summary>
        public static async Task<PosOrderRequest> BuildOrderRequestFromSplitItemsAsync(
            SqlConnection sqlCon,
            string adisyonNo,
            List<int> selectedSipTempIds, // Seçilen sip_temp_id listesi
            decimal odemeTutari,
            string odemeTip)
        {
            int.TryParse(adisyonNo?.Trim(), out int splitOrderId);
            var request = new PosOrderRequest
            {
                OrderCode = $"{adisyonNo}-SPLIT-{DateTime.Now:yyyyMMddHHmmss}", // Benzersiz kod
                OrderId = splitOrderId,
                OrderDate = DateTime.Now
            };

            if (sqlCon.State == System.Data.ConnectionState.Closed)
                sqlCon.Open();

            try
            {
                // 1. Masa bilgisi
                SqlCommand cmd1 = new SqlCommand(@"
                    SELECT masa_ad 
                    FROM sip_detay_tbl 
                    INNER JOIN masa_tbl ON masa_id = sip_detay_masa_id 
                    WHERE sip_detay_adisyon_no = @adisyon", sqlCon);
                cmd1.Parameters.AddWithValue("@adisyon", adisyonNo);

                using (SqlDataReader dr = cmd1.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        request.TableName = dr["masa_ad"].ToString();
                    }
                }

                // 2. Seçilen ürünleri al
                if (selectedSipTempIds == null || selectedSipTempIds.Count == 0)
                    throw new Exception("Seçilen ürün bulunamadı");

                string sipTempIds = string.Join(",", selectedSipTempIds);
                
                SqlCommand cmd2 = new SqlCommand(@"
                    SELECT 
                        sip_temp_tutar,
                        stk_krt_fatura_tip,
                        sip_temp_miktar,
                        stk_krt_ad
                    FROM sip_temp_tbl 
                    INNER JOIN stk_krt_tbl ON sip_temp_stk_krt_id = stk_krt_id 
                    WHERE sip_temp_id IN (" + sipTempIds + @") 
                    AND sip_temp_adisyon_no = @adisyon", sqlCon);
                cmd2.Parameters.AddWithValue("@adisyon", adisyonNo);

                List<PosOrderItem> items = new List<PosOrderItem>();
                decimal toplamTutar = 0;

                using (SqlDataReader dr2 = cmd2.ExecuteReader())
                {
                    while (dr2.Read())
                    {
                        decimal tutar = Convert.ToDecimal(dr2["sip_temp_tutar"]);
                        string faturaTipi = dr2["stk_krt_fatura_tip"].ToString();
                        string urunAdi = dr2["stk_krt_ad"].ToString();
                        decimal miktar = Convert.ToDecimal(dr2["sip_temp_miktar"]);

                        int department = GetDepartmentFromFaturaTip(faturaTipi);
                        int kdv = GetKdvFromFaturaTip(faturaTipi);

                        items.Add(new PosOrderItem
                        {
                            Name = urunAdi, // Ürün adı
                            Quantity = miktar,
                            Price = tutar / miktar, // Birim fiyat
                            Amount = tutar,
                            TaxPercent = kdv,
                            DepartmentId = department
                        });

                        toplamTutar += tutar;
                    }
                }

                request.Items = items;
                request.TotalAmount = toplamTutar;

                // 3. Ödeme bilgisi
                PosPaymentType paymentType = GetPaymentTypeFromOdemeTip(odemeTip);
                request.Payments = new List<PosPaymentItem>
                {
                    new PosPaymentItem
                    {
                        Amount = odemeTutari,
                        PaymentType = paymentType
                    }
                };

                // 4. E-fatura kontrolü (şirket yazarkasa limiti)
                request.IsEInvoice = toplamTutar >= frmAnaForm.GetSirketYazarkasaLimitAsDecimal();

                if (request.IsEInvoice)
                {
                    request.CustomerInfo = new PosCustomerInfo
                    {
                        Name = "Müşteri",
                        TaxNumber = "11111111111",
                        Email = "email@email.com",
                        TaxOffice = "Kadıköy"
                    };
                }

                request.FooterNotes = new List<string> { $"{adisyonNo} - Parçalama" };

                return request;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error building order request from split items: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Fatura tipinden departman ID döndürür (veritabanından dinamik alınabilir)
        /// </summary>
        private static int GetDepartmentFromFaturaTip(string faturaTip)
        {
            // TODO: Veritabanından mapping tablosu oluşturulabilir
            if (faturaTip.Contains("YEMEK") || faturaTip.Contains("BEDELİ"))
                return 1;
            else if (faturaTip.Contains("ALKOLSUZ") || faturaTip.Contains("İÇECEK"))
                return 2;
            else if (faturaTip.Contains("ALKOLLÜ"))
                return 3;
            else if (faturaTip.Contains("NARGİLE"))
                return 4;
            else
                return 1; // Varsayılan
        }

        /// <summary>
        /// Fatura tipinden KDV yüzdesi döndürür (veritabanından dinamik alınabilir)
        /// </summary>
        private static int GetKdvFromFaturaTip(string faturaTip)
        {
            // TODO: Veritabanından mapping tablosu oluşturulabilir
            if (faturaTip.Contains("ALKOLLÜ") || faturaTip.Contains("NARGİLE"))
                return 20;
            else
                return 10; // Varsayılan
        }

        /// <summary>
        /// Ödeme tipinden PosPaymentType döndürür
        /// </summary>
        private static PosPaymentType GetPaymentTypeFromOdemeTip(string odemeTip)
        {
            switch (odemeTip)
            {
                case "1": return PosPaymentType.Cash; // Nakit
                case "2": return PosPaymentType.CreditCard; // Kredi kartı
                case "3": return PosPaymentType.FoodCard; // Yemek çeki
                case "4": return PosPaymentType.Cash; // Açık hesap (varsayılan nakit)
                default: return PosPaymentType.Cash;
            }
        }

        /// <summary>
        /// Parça parça ödeme için POS'a gönderir
        /// </summary>
        public static async Task<PosOrderResponse> SendPaymentToPosAsync(
            IPosProvider provider,
            SqlConnection sqlCon,
            string adisyonNo,
            decimal odemeTutari,
            int odemeId)
        {
            var request = await BuildOrderRequestFromPaymentAsync(sqlCon, adisyonNo, odemeTutari, odemeId);
            return await provider.SendOrderAsync(request);
        }

        /// <summary>
        /// Adisyon parçalama için POS'a gönderir
        /// </summary>
        public static async Task<PosOrderResponse> SendSplitItemsToPosAsync(
            IPosProvider provider,
            SqlConnection sqlCon,
            string adisyonNo,
            List<int> selectedSipTempIds,
            decimal odemeTutari,
            string odemeTip)
        {
            var request = await BuildOrderRequestFromSplitItemsAsync(sqlCon, adisyonNo, selectedSipTempIds, odemeTutari, odemeTip);
            return await provider.SendOrderAsync(request);
        }
    }
}


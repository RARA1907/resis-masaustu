using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using RESISFRONT.Models.Pos.Common;
using RESISFRONT.Pos.Interfaces;

namespace RESISFRONT.Pos
{
    /// <summary>
    /// POS fiş kesme helper - Manuel fiş kesme işlemleri için
    /// </summary>
    public static class PosFisKesmeHelper
    {
        /// <summary>
        /// Tek ödeme için fiş keser (manuel)
        /// </summary>
        public static async Task<PosOrderResponse> FisKesTekOdemeAsync(
            IPosProvider provider,
            SqlConnection sqlCon,
            int odemeId)
        {
            try
            {
                if (sqlCon.State == System.Data.ConnectionState.Closed)
                    sqlCon.Open();

                // Ödeme bilgilerini al
                SqlCommand cmd = new SqlCommand(@"
                    SELECT odeme_adisyon_no, odeme_tutar, odeme_tip 
                    FROM odeme_tbl 
                    WHERE odeme_id = @odemeId", sqlCon);
                cmd.Parameters.AddWithValue("@odemeId", odemeId);

                string adisyonNo = "";
                decimal odemeTutari = 0;
                string odemeTip = "";

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        adisyonNo = dr["odeme_adisyon_no"].ToString();
                        odemeTutari = Convert.ToDecimal(dr["odeme_tutar"]);
                        odemeTip = dr["odeme_tip"].ToString();
                    }
                    else
                    {
                        return new PosOrderResponse
                        {
                            IsSuccess = false,
                            Message = "Ödeme kaydı bulunamadı"
                        };
                    }
                }

                // Fiş kesilmiş mi kontrol et
                SqlCommand cmdCheck = new SqlCommand(@"
                    SELECT odeme_fis_kesildi 
                    FROM odeme_tbl 
                    WHERE odeme_id = @odemeId", sqlCon);
                cmdCheck.Parameters.AddWithValue("@odemeId", odemeId);

                bool fisKesildi = false;
                using (SqlDataReader dr = cmdCheck.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        fisKesildi = Convert.ToBoolean(dr["odeme_fis_kesildi"] ?? false);
                    }
                }

                if (fisKesildi)
                {
                    return new PosOrderResponse
                    {
                        IsSuccess = false,
                        Message = "Bu ödeme için zaten fiş kesilmiş"
                    };
                }

                // POS'a gönder
                var response = await PosOrderHelper.SendPaymentToPosAsync(
                    provider, sqlCon, adisyonNo, odemeTutari, odemeId);

                // Başarılı ise fiş kesildi olarak işaretle
                if (response.IsSuccess)
                {
                    SqlCommand cmdUpdate = new SqlCommand(@"
                        UPDATE odeme_tbl 
                        SET odeme_fis_kesildi = 1 
                        WHERE odeme_id = @odemeId", sqlCon);
                    cmdUpdate.Parameters.AddWithValue("@odemeId", odemeId);
                    cmdUpdate.ExecuteNonQuery();
                }

                return response;
            }
            catch (Exception ex)
            {
                return new PosOrderResponse
                {
                    IsSuccess = false,
                    Message = $"Fiş kesme hatası: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Birden fazla ödeme için fiş keser (manuel)
        /// Her ödeme ayrı fiş olarak kesilir
        /// </summary>
        public static async Task<List<PosOrderResponse>> FisKesCokluOdemeAsync(
            IPosProvider provider,
            SqlConnection sqlCon,
            List<int> odemeIds)
        {
            var responses = new List<PosOrderResponse>();

            foreach (int odemeId in odemeIds)
            {
                var response = await FisKesTekOdemeAsync(provider, sqlCon, odemeId);
                responses.Add(response);
            }

            return responses;
        }

        /// <summary>
        /// Fiş kesilmemiş ödemeleri listeler
        /// </summary>
        public static List<Dictionary<string, object>> FisKesilmeyenOdemeleriGetir(
            SqlConnection sqlCon,
            string adisyonNo = null)
        {
            var list = new List<Dictionary<string, object>>();

            try
            {
                if (sqlCon.State == System.Data.ConnectionState.Closed)
                    sqlCon.Open();

                string sql = @"
                    SELECT 
                        odeme_id,
                        odeme_adisyon_no,
                        odeme_tutar,
                        odeme_tip,
                        odeme_tarih,
                        odeme_fis_kesildi
                    FROM odeme_tbl 
                    WHERE odeme_fis_kesildi = 0";

                if (!string.IsNullOrEmpty(adisyonNo))
                {
                    sql += " AND odeme_adisyon_no = @adisyonNo";
                }

                sql += " ORDER BY odeme_tarih DESC";

                SqlCommand cmd = new SqlCommand(sql, sqlCon);
                if (!string.IsNullOrEmpty(adisyonNo))
                {
                    cmd.Parameters.AddWithValue("@adisyonNo", adisyonNo);
                }

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        var dict = new Dictionary<string, object>
                        {
                            ["odeme_id"] = dr["odeme_id"],
                            ["odeme_adisyon_no"] = dr["odeme_adisyon_no"],
                            ["odeme_tutar"] = dr["odeme_tutar"],
                            ["odeme_tip"] = dr["odeme_tip"],
                            ["odeme_tarih"] = dr["odeme_tarih"],
                            ["odeme_fis_kesildi"] = dr["odeme_fis_kesildi"]
                        };
                        list.Add(dict);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Fiş kesilmeyen ödemeler getirilemedi: {ex.Message}", ex);
            }

            return list;
        }

        /// <summary>
        /// X raporu ile karşılaştırma yapar
        /// </summary>
        public static XRaporuKarsilastirma XRaporuKarsilastir(
            SqlConnection sqlCon,
            DateTime baslangicTarih,
            DateTime bitisTarih,
            int posCihazId,
            int posCihazFisSayisi) // POS cihazından alınan fiş sayısı
        {
            try
            {
                if (sqlCon.State == System.Data.ConnectionState.Closed)
                    sqlCon.Open();

                // Sistemdeki fiş kesilmiş ödeme sayısı
                SqlCommand cmd = new SqlCommand(@"
                    SELECT COUNT(*) as fis_sayisi
                    FROM odeme_tbl 
                    INNER JOIN YazarKasaTanim ON YazarKasaId = @posCihazId
                    WHERE odeme_fis_kesildi = 1 
                    AND odeme_tarih >= @baslangic 
                    AND odeme_tarih <= @bitis", sqlCon);
                cmd.Parameters.AddWithValue("@posCihazId", posCihazId);
                cmd.Parameters.AddWithValue("@baslangic", baslangicTarih);
                cmd.Parameters.AddWithValue("@bitis", bitisTarih);

                int sistemFisSayisi = 0;
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        sistemFisSayisi = Convert.ToInt32(dr["fis_sayisi"]);
                    }
                }

                var karsilastirma = new XRaporuKarsilastirma
                {
                    SistemFisSayisi = sistemFisSayisi,
                    PosCihazFisSayisi = posCihazFisSayisi,
                    Fark = sistemFisSayisi - posCihazFisSayisi,
                    BaslangicTarih = baslangicTarih,
                    BitisTarih = bitisTarih,
                    PosCihazId = posCihazId
                };

                // Fazla fiş uyarısı
                if (karsilastirma.Fark > 0)
                {
                    karsilastirma.Uyari = $"UYARI: Sistemde {karsilastirma.Fark} adet fazla fiş var! Vergi riski!";
                    karsilastirma.RiskVar = true;
                }
                else if (karsilastirma.Fark < 0)
                {
                    karsilastirma.Uyari = $"Bilgi: POS cihazında {Math.Abs(karsilastirma.Fark)} adet fazla fiş var (normal).";
                    karsilastirma.RiskVar = false;
                }
                else
                {
                    karsilastirma.Uyari = "Fiş sayıları eşleşiyor.";
                    karsilastirma.RiskVar = false;
                }

                return karsilastirma;
            }
            catch (Exception ex)
            {
                throw new Exception($"X raporu karşılaştırması yapılamadı: {ex.Message}", ex);
            }
        }
    }

    /// <summary>
    /// X raporu karşılaştırma sonucu
    /// </summary>
    public class XRaporuKarsilastirma
    {
        public int SistemFisSayisi { get; set; }
        public int PosCihazFisSayisi { get; set; }
        public int Fark { get; set; } // Sistem - POS (pozitif = fazla, negatif = eksik)
        public DateTime BaslangicTarih { get; set; }
        public DateTime BitisTarih { get; set; }
        public int PosCihazId { get; set; }
        public string Uyari { get; set; }
        public bool RiskVar { get; set; } // Fazla fiş varsa true
    }
}


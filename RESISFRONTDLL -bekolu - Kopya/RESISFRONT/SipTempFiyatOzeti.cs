using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace RESISFRONT
{
    public sealed class SipTempOzetSatir
    {
        public string Ad { get; set; }
        public double Tutar { get; set; }
    }

    public sealed class SipTempFiyatOzetiSonuc
    {
        public double SipSatirTutari { get; set; }
        public double MalzemeToplami { get; set; }
        public double TabanSatis { get; set; }
        public double OzellikToplami { get; set; }
        public double GenelToplam { get; set; }
        public readonly List<SipTempOzetSatir> Ozellikler = new List<SipTempOzetSatir>();
        public readonly List<SipTempOzetSatir> Malzemeler = new List<SipTempOzetSatir>();
    }

    /// <summary>
    /// sip_temp satırı için: taban satış, özellik ve ek malzeme kırılımı (frmEkOzellik ile aynı mantık).
    /// </summary>
    public static class SipTempFiyatOzeti
    {
        private static bool? _ekstraFiyatKolonCache;

        public static bool EkstraTablodaFiyatKolonuVar(SqlConnection sqlCon, SqlCommand sqlCmd)
        {
            if (_ekstraFiyatKolonCache != null)
                return _ekstraFiyatKolonCache.Value;
            bool ok = false;
            try
            {
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.Parameters.Clear();
                sqlCmd.CommandText = "select count(*) from INFORMATION_SCHEMA.COLUMNS " +
                    "where TABLE_NAME='ekstra_tablo' and COLUMN_NAME='ekstra_fiyat'";
                object o = sqlCmd.ExecuteScalar();
                ok = o != null && Convert.ToInt32(o) > 0;
            }
            catch
            {
                ok = false;
            }
            finally
            {
                sqlCon.Close();
            }
            _ekstraFiyatKolonCache = ok;
            return ok;
        }

        public static SipTempFiyatOzetiSonuc Hesapla(SqlConnection sqlCon, SqlCommand sqlCmd, string sip_temp_id, string stk_krt_id)
        {
            var r = new SipTempFiyatOzetiSonuc();
            bool fiyatKol = EkstraTablodaFiyatKolonuVar(sqlCon, sqlCmd);
            try
            {
                sqlCon.Close();
                sqlCon.Open();

                sqlCmd.Parameters.Clear();
                sqlCmd.CommandText = "select sip_temp_tutar from sip_temp_tbl where sip_temp_id=@sid";
                sqlCmd.Parameters.Add("@sid", SqlDbType.VarChar).Value = sip_temp_id;
                object o = sqlCmd.ExecuteScalar();
                if (o != null && o != DBNull.Value)
                    r.SipSatirTutari = Convert.ToDouble(o);

                sqlCmd.Parameters.Clear();
                sqlCmd.CommandText =
                    "select stk_krt_ad, cast(ekstra_mlzm_ekle_ek_fiyat as float) as tutar " +
                    "from ekstra_mlzm_ekle_tbl inner join stk_krt_tbl on ekstra_mlzm_ekle_mlzm_id=stk_krt_id " +
                    "where ekstra_mlzm_ekle_stk_krt_id=@stk and ekstra_mlzm_ekle_sip_temp_id=@sid " +
                    "order by ekstra_mlzm_ekle_id";
                sqlCmd.Parameters.Add("@sid", SqlDbType.VarChar).Value = sip_temp_id;
                sqlCmd.Parameters.Add("@stk", SqlDbType.VarChar).Value = stk_krt_id;
                using (SqlDataReader dr = sqlCmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        double t = Convert.ToDouble(dr["tutar"]);
                        r.Malzemeler.Add(new SipTempOzetSatir
                        {
                            Ad = dr["stk_krt_ad"].ToString(),
                            Tutar = t
                        });
                        r.MalzemeToplami += t;
                    }
                }

                sqlCmd.Parameters.Clear();
                if (fiyatKol)
                {
                    sqlCmd.CommandText =
                        "select COALESCE(et.ekstra_ad,tu.tbl_ekstra_urun_ozellik_ad,CAST(e.ekstra_ekle_ozellik_id AS nvarchar(32))) as ekstra_ad, " +
                        "cast(isnull(et.ekstra_fiyat,0) as float) as tutar " +
                        "from ekstra_ekle_tbl e " +
                        "left join ekstra_tablo et on e.ekstra_ekle_ozellik_id=et.ekstra_id " +
                        "outer apply (select top 1 tbl_ekstra_urun_ozellik_ad from tbl_ekstra_urun u " +
                        "where u.tbl_ekstra_urun_ozellik_id=e.ekstra_ekle_ozellik_id) tu(tbl_ekstra_urun_ozellik_ad) " +
                        "where e.ekstra_ekle_stk_krt_id=@stk and e.ekstra_ekle_sip_temp_id=@sid";
                }
                else
                {
                    sqlCmd.CommandText =
                        "select COALESCE(et.ekstra_ad,tu.tbl_ekstra_urun_ozellik_ad,CAST(e.ekstra_ekle_ozellik_id AS nvarchar(32))) as ekstra_ad, " +
                        "cast(0 as float) as tutar " +
                        "from ekstra_ekle_tbl e " +
                        "left join ekstra_tablo et on e.ekstra_ekle_ozellik_id=et.ekstra_id " +
                        "outer apply (select top 1 tbl_ekstra_urun_ozellik_ad from tbl_ekstra_urun u " +
                        "where u.tbl_ekstra_urun_ozellik_id=e.ekstra_ekle_ozellik_id) tu(tbl_ekstra_urun_ozellik_ad) " +
                        "where e.ekstra_ekle_stk_krt_id=@stk and e.ekstra_ekle_sip_temp_id=@sid";
                }
                sqlCmd.Parameters.Add("@sid", SqlDbType.VarChar).Value = sip_temp_id;
                sqlCmd.Parameters.Add("@stk", SqlDbType.VarChar).Value = stk_krt_id;
                using (SqlDataReader dr = sqlCmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        double t = Convert.ToDouble(dr["tutar"]);
                        r.Ozellikler.Add(new SipTempOzetSatir
                        {
                            Ad = dr["ekstra_ad"].ToString(),
                            Tutar = t
                        });
                        r.OzellikToplami += t;
                    }
                }

                r.TabanSatis = r.SipSatirTutari - r.OzellikToplami - r.MalzemeToplami;
                if (r.TabanSatis < 0)
                    r.TabanSatis = 0;
                r.GenelToplam = r.SipSatirTutari;
            }
            finally
            {
                sqlCon.Close();
            }
            return r;
        }
    }
}

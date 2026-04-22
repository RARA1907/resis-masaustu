using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using RESISFRONT;


    class Veritabani
    {
        public static string connStr = baglanti.adres2();

        /// <summary>
        /// Sql'i çalıştırır, etkilenen kayıt sayısını döndürür.
        /// ÖRNEK KULLANIM
        /// 
        /// sql = "UPDATE tbl_paket_tur SET durum = '0' WHERE paket_tur_id = @paket_tur_id ";
        ///
        /// SqlParameter[] parametreler = new SqlParameter[1];
        /// parametreler[0] = new SqlParameter("@paket_tur_id", 3);
        ///
        /// sonuc = Veritabani.ExecuteNonQuery(sql, parametreler);
        /// 
        /// if (sonuc == 1)
        ///     Kutuphane.bilgiVer("Kayıt başarıyla silindi.");
        /// else
        ///     Kutuphane.uyariVer("Kayıt silme başarısız.");
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parametreler"></param>
        /// <returns></returns>
        public static int ExecuteNonQuery(string sql, SqlParameter[] parametreler)
        {
            SqlConnection baglanti = new SqlConnection(connStr);
            SqlCommand komut = new SqlCommand(sql, baglanti);

            for (int i = 0; i <= parametreler.Length - 1; i++)
            {
                komut.Parameters.Add(parametreler[i]);
            }
            baglanti.Open();
            int donus_degeri = komut.ExecuteNonQuery();
            baglanti.Close();
            return donus_degeri;
        }

        /// <summary>
        /// Sql'i çalıştırır, etkilenen kayıt sayısını döndürür.
        /// Örnek Kullanım:
        /// 
        /// sql = "UPDATE tbl_paket_tur SET durum = '0' WHERE paket_tur_id = 3 ";
        /// sonuc = Veritabani.ExecuteNonQuery(sql);
        /// 
        /// if (sonuc == 1)
        ///     Kutuphane.bilgiVer("Kayıt başarıyla silindi.");
        /// else
        ///     Kutuphane.uyariVer("Kayıt silme başarısız.");
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parametreler"></param>
        /// <returns></returns>
        public static int ExecuteNonQuery(string sql)
        {
            SqlConnection baglanti = new SqlConnection(connStr);
            SqlCommand komut = new SqlCommand(sql, baglanti);

            baglanti.Open();
            int donus_degeri = komut.ExecuteNonQuery();
            baglanti.Close();
            return donus_degeri;
        }

        public static DataSet ExecuteDataSet(string sql)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(sql, connStr);
            da.Fill(ds);
            return ds;
        }

        /// <summary>
        /// Sql'in sonucunu verilen DataTable nesnesine doldurur.
        /// 
        /// ÖRNEK KULLANIM:
        /// 
        /// sql = string.Format("SELECT paket_tur_id, kod as paket_tur_kod,urun_sayi,urun_tur_id " +
        /// "FROM tbl_paket_tur WHERE kod = '{0}'", paket_tur_kod);
        ///
        /// DataTable tblVeri = new Datatable()
        /// 
        /// Veritabani.ExecuteDataTable(sql, tblVeri);
        ///
        /// if (tblVeri.Rows.Count == 1)
        /// {
        ///     this.paket_tur_id = Kutuphane.NullIseSifirVer(tblVeri.Rows[0]["paket_tur_id"].ToString());
        /// }
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="tblTablo"></param>
        public static void ExecuteDataTable(string sql, DataTable tblTablo)
        {
            tblTablo.Rows.Clear();
            SqlDataAdapter da = new SqlDataAdapter(sql, connStr);
            da.Fill(tblTablo);
        }

        public static void ExecuteDataTable(string sql, DataTable tblTablo,string silmedendoldur)
        {
            SqlDataAdapter da = new SqlDataAdapter(sql, connStr);
            da.Fill(tblTablo);
        }

        public static DataTable ExecuteDataTable(string sql)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(sql, connStr);
            da.Fill(dt);
            return dt;
        }

        public static object ExecuteScalar(string sql, SqlParameter[] parametreler)
        {
            SqlConnection baglanti = new SqlConnection(connStr);
            SqlCommand komut = new SqlCommand(sql, baglanti);
            for (int i = 0; i <= parametreler.Length - 1; i++)
            {
                komut.Parameters.Add(parametreler[i]);
            }
            baglanti.Open();
            object donus_degeri = komut.ExecuteScalar();
            baglanti.Close();
            return donus_degeri;
        }

        public static object ExecuteScalar(string sql)
        {
            SqlConnection baglanti = new SqlConnection(connStr);
            SqlCommand komut = new SqlCommand(sql, baglanti);
            baglanti.Open();
            object donus_degeri = komut.ExecuteScalar();
            baglanti.Close();
            return donus_degeri;
        }

        public static DataSet ExecuteDataSet(string sql, SqlParameter[] parametreler)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(sql, connStr);
            for (int i = 0; i <= parametreler.Length - 1; i++)
            {
                da.SelectCommand.Parameters.Add(parametreler[i]);
            }
            da.Fill(ds);
            return ds;
        }

        public static DataTable ExecuteDataTable(string sql, SqlParameter[] parametreler)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(sql, connStr);
            for (int i = 0; i <= parametreler.Length - 1; i++)
            {
                da.SelectCommand.Parameters.Add(parametreler[i]);
            }
            da.Fill(dt);
            return dt;
        }
    }



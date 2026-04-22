using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

using System.IO;
using System.Windows.Forms;

namespace RESISFRONT
{
    public class Dil
    {
        private static DataSet dsetMetin = new DataSet("dsetCevir");
        private static DataTable tblMetin = new DataTable("tblCevir");
        
        /// <summary>
        /// Varsayýlan dilin kelimelerini datatable'a yükler.
        /// Program açýlýþýnda veya dil deðiþtirilde kullanýlýr.
        /// </summary>
        public static void KelimeleriHazirla(bool hataVer)
        {          
            try
            {
                tblMetin.Columns.Add("colAlan");
                tblMetin.Columns.Add("colDeger");
                dsetMetin.Tables.Add(tblMetin);

                dsetMetin.ReadXml(Kutuphane.AyarOku("varsayilanDilDosyaDizin"));

                //Cevir.KAYDET = MetinCevir("KAYDET");
                //Cevir.KAPAT = MetinCevir("KAPAT");
                //Cevir.SEC = MetinCevir("SEC"); 
                //Cevir.YENI = MetinCevir("YENI");
                //Cevir.DUZENLE = MetinCevir("DUZENLE");
                //Cevir.SIL = MetinCevir("SIL"); 
                //Cevir.IPTAL = MetinCevir("IPTAL");
                //Cevir.KADAR_KAYIT_SILINECEK = MetinCevir("KADAR_KAYIT_SILINECEK");

            }
            catch (Exception ee)
            {
                if (hataVer == true)
                {
                    Kutuphane.hataVer(ee.ToString());
                }
                throw;
            }
        }

        /// <summary>
        /// Kelimelerin sabit olarak kullanýlabilmesi için
        /// </summary>
        public static string[] cevirmeListesi = new string[] 
        {   
            "KAYDET",
            "KAPAT",
            "YENI",
            "DUZENLE",
            "SIL",
            "IPTAL",
            "SEC",
            "KADAR_KAYIT_SILINECEK"
        };

        /// <summary>
        /// Dil xml tablosunda metin alanýnýn karþýlýðýndaki kelimeyi döndürür
        /// </summary>
        public static string MetinCevir(string metin)
        {
            string sonuc = "#" + metin + "#";
            for (int i = 0; i < tblMetin.Rows.Count; i++)
            {
                string tbldenMetin = tblMetin.Rows[i][0].ToString();
                if (tbldenMetin == metin)
                {
                    sonuc = tblMetin.Rows[i][1].ToString();
                    break;
                }
            }

            return sonuc;
        }

        /// <summary>
        /// Dil xml tablosunda metin alanýnýn karþýlýðýndaki kelimeyi belirlenen nesneye yazar
        /// </summary>
        public static void MetinCevir(object nesne, string metin)
        {
            string sonuc = "#" + metin + "#";

            for (int i = 0; i < tblMetin.Rows.Count; i++)
            {
                string tbldenMetin = tblMetin.Rows[i][0].ToString();
                if (tbldenMetin == metin)
                {
                    sonuc = tblMetin.Rows[i][1].ToString();
                    break;
                }
            }

            if (nesne.GetType().Name == "Label")
            {
                (nesne as Label).Text = sonuc;
            }
            else if (nesne.GetType().Name == "Button")
            {
                (nesne as Button).Text = sonuc;
            }
            else if (nesne.GetType().BaseType.Name == "Form")
            {
                (nesne as Form).Text = sonuc;
            }
            else if (nesne.GetType().Name == "GroupBox")
            {
                (nesne as GroupBox).Text = sonuc;
            }
            else
            {
                sonuc = "!" + metin + "!";
            }
        }

        public struct Cevir
        {
            public static string KAYDET = "";
            public static string KAPAT = "";
            public static string SEC = "";
            public static string YENI = "";
            public static string DUZENLE = "";
            public static string SIL = "";
            public static string IPTAL = "";
            public static string KADAR_KAYIT_SILINECEK = "";
        }

    }
}

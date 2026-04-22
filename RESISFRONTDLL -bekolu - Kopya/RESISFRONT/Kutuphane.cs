using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace RESISFRONT
{
    public class Kutuphane
    {
        public static SqlConnection myCon = new SqlConnection(Sabitler.BAGLANTI_METIN);
        static SqlCommand myCmd = new SqlCommand("", myCon);
        static SqlDataAdapter myAdp = new SqlDataAdapter(myCmd);
        static DataTable tblTablo = new DataTable("tblTablo");

        /// <summary>
        /// Kullanýcýnýn oturum açtýðý dilin ID deðerini verir.
        /// </summary>
        /// <![CDATA[29.02.2008 Oðuz ÝÞÇEN]]>
        /// <returns></returns>
        public static string VarsayilanDilIdVer()
        {
            string dilAd = Kutuphane.AyarOku("varsayilanDil");
            string sonuc = "-1";

            try
            {
                if (myCon.State == ConnectionState.Closed)
                    myCon.Open();

                myCmd.CommandText = "SELECT tanim_dil_id FROM  tbl_tanim_dil WHERE durum='1' AND ad = '" +dilAd+ "' ";
                try
                {
                    sonuc = Convert.ToString( Convert.ToInt32(myCmd.ExecuteScalar()) );
                }
                catch (Exception)
                { }              
                
            }
            catch (Exception ee)
            {
                hataVer(ee.ToString());
            }
            finally
            {
                if (myCon.State == ConnectionState.Open)
                    myCon.Close();
            }

            return sonuc;
        }
       
        /// <summary>
        /// Form üzerindeki tüm nesnelerin dil dönüþümlerini yapar
        /// </summary>
        /// <param name="controls"></param>
        public static void TumKontrolleriCevir(System.Windows.Forms.Control.ControlCollection controls)
        {
            if (controls.Owner.GetType().BaseType.Name == "Form") // Nesne Formsa
                controls.Owner.Text = Dil.MetinCevir(controls.Owner.AccessibleName);

            foreach (Control control in controls)
            {
                if (control.Controls.Count > 0)
                    TumKontrolleriCevir(control.Controls);


                if (control.AccessibleName != "" && control.AccessibleName != null)
                {
                    if (control.GetType().Name != "ComboBox" && control.GetType().Name != "TextBox" && control.GetType().Name != "NumericUpDown" && control.GetType().Name != "DateTimePicker")
                    {
                        // ComboBox ise çevrim yapýlmamalý, aksi taktirde .text olarak döndürdüðü için combo item'ý seçtirmek ister.
                        control.Text = Dil.MetinCevir(control.AccessibleName);
                    }
                }
                else
                {

                    if (control.GetType().Name == "DataGridView")
                    {
                        for (int i = 0; i < (control as DataGridView).ColumnCount; i++)
                        {
                            if ((control as DataGridView).Columns[i].ToolTipText != null)
                            {
                                (control as DataGridView).Columns[i].HeaderText = Dil.MetinCevir((control as DataGridView).Columns[i].ToolTipText);

                            }
                        }
                    }
                    else if (control.GetType().Name == "StatusStrip")
                    {
                        for (int i = 0; i < (control as StatusStrip).Items.Count; i++)
                        {
                            if ((control as StatusStrip).Items[i].AccessibleName != null)
                            {
                                (control as StatusStrip).Items[i].Text = Dil.MetinCevir((control as StatusStrip).Items[i].AccessibleName);

                            }
                        }
                    }
                    else if (control.GetType().Name == "ListView")
                    {
                        for (int i = 0; i < (control as ListView).Columns.Count; i++)
                        {
                            if ((control as ListView).Columns[i].Tag != null)
                            {
                                (control as ListView).Columns[i].Text = Dil.MetinCevir((control as ListView).Columns[i].Tag.ToString());

                            }
                        }
                    }
                }
            }
        }

        public static void hataVer(string hata)
        {
            if (Sabitler.DEBUG_MOD == true)
                MessageBox.Show(hata, Dil.MetinCevir("HATA"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        public static void uyariVer(string uyari)
        {
            MessageBox.Show(uyari, Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        public static void bilgiVer(string bilgi)
        {
            MessageBox.Show(bilgi, Dil.MetinCevir("BILGI"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void AyarDosyaYoksaOlustur()
        {
            try
            {
                DataSet ds = new DataSet();
                DataTable tbl = new DataTable();
                tbl.Columns.Add("alan");
                tbl.Columns.Add("deger");
                ds.Tables.Add(tbl);

                ds.ReadXml(Sabitler.AYAR_DOSYA_ADRES, System.Data.XmlReadMode.ReadSchema);
            }
            catch (Exception)
            {
                DataSet ds = new DataSet();
                DataTable tbl = new DataTable();
                tbl.Columns.Add("alan");
                tbl.Columns.Add("deger");
                ds.Tables.Add(tbl);

                DataRow dr;
                dr = tbl.NewRow();
                dr["alan"] = "varsayilanDilDosyaDizin";
                dr["deger"] = Sabitler.DIL_DOSYA_DIZIN + "\\Turkce.xml";
                tbl.Rows.Add(dr);

                ds.WriteXml(Sabitler.AYAR_DOSYA_ADRES, System.Data.XmlWriteMode.WriteSchema);
            }


        }

        public static string AyarOku(string ayarAd)
        {
            ///Ayar xml dosyasýnda belirlenen kaydýn deðerini verir

            string sonuc = "";
            try
            {
                AyarDosyaYoksaOlustur();

                DataSet ds = new DataSet();
                DataTable tbl = new DataTable();
                tbl.Columns.Add("alan");
                tbl.Columns.Add("deger");
                ds.Tables.Add(tbl);

                ds.ReadXml(Sabitler.AYAR_DOSYA_ADRES, System.Data.XmlReadMode.ReadSchema);

                for (int i = 0; i < tbl.Rows.Count; i++)
                {
                    if (tbl.Rows[i]["alan"].ToString() == ayarAd)
                    {
                        sonuc = tbl.Rows[i]["deger"].ToString();
                        break;
                    }
                }
            }
            catch (Exception ee)
            {
                Kutuphane.hataVer(ee.ToString());
            }

            return sonuc;
        }

        public static string AyarYaz(string ayarAd, string deger)
        {
            #region Bilgi
            ///Ayar xml dosyasýnda belirlenen kaydý gönderilen deðeri verir
            ///eðer ayarAd xml de yoksa ekler
            #endregion

            string sonuc = "";
            try
            {
                AyarDosyaYoksaOlustur();

                DataSet ds = new DataSet();
                DataTable tbl = new DataTable();
                tbl.Columns.Add("alan");
                tbl.Columns.Add("deger");
                ds.Tables.Add(tbl);

                DataSet dsBos = new DataSet();
                DataTable tblBos = new DataTable();
                tblBos.Columns.Add("alan");
                tblBos.Columns.Add("deger");
                dsBos.Tables.Add(tblBos);

                ds.ReadXml(Sabitler.AYAR_DOSYA_ADRES, System.Data.XmlReadMode.ReadSchema);

                bool alanBulundu = false;
                for (int i = 0; i < tbl.Rows.Count; i++)
                {
                    if (tbl.Rows[i]["alan"].ToString() == ayarAd)
                    {
                        tbl.Rows[i]["deger"] = deger;
                        alanBulundu = true;
                        break;
                    }
                }

                if (alanBulundu == false)
                {
                    DataRow row;
                    row = tbl.NewRow();
                    row[0] = ayarAd;
                    row[1] = deger;
                    tbl.Rows.Add(row);
                }

                // xml i boþalt
                dsBos.Clear();
                dsBos.WriteXml(Sabitler.AYAR_DOSYA_ADRES, System.Data.XmlWriteMode.WriteSchema);

                // yeni kayýtlarla yeniden yaz
                ds.WriteXml(Sabitler.AYAR_DOSYA_ADRES, System.Data.XmlWriteMode.WriteSchema);

            }
            catch (Exception ee)
            {
                Kutuphane.hataVer(ee.ToString());
            }

            return sonuc;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Net;
using System.Diagnostics;
using System.Windows.Forms;

namespace RESISFRONT
{
    public class Sabitler
    {
        public static bool DEBUG_MOD = true;
        public static string BAGLANTI_METIN = baglanti.adres;
        public static string DIL_DOSYA_UZANTI = ".xml";
        //public static string DIL_DOSYA_DIZIN = Path.GetDirectoryName(Application.ExecutablePath) + "\\Dil\\";
        //public static string AYAR_DOSYA_ADRES = Path.GetDirectoryName(Application.ExecutablePath) + "\\Ayar.xml";
        //public static string DIL_DOSYA_DIZIN = Path.GetDirectoryName(Application.ExecutablePath) + "\\Dil\\".Replace("\\ON YUZ","");

        //public static string AYAR_DOSYA_ADRES = Path.GetDirectoryName(Application.ExecutablePath) + "\\Ayar.xml";
        public static string DIL_DOSYA_DIZIN = "C:\\ResisRaporlar\\Dil\\";
        //Path.GetDirectoryName(Application.ExecutablePath) + "\\Dil\\";
        //public static string DIL_DOSYA_DIZIN = Path.GetDirectoryName(Application.ExecutablePath) + "\\Dil\\";
        public static string AYAR_DOSYA_ADRES = "C:\\ResisRaporlar\\Dil\\Ayar.xml";

        #region Program Bilgileri

        public static string PROGRAM_AD = "Faydam Önyüz";
        public static string PROGRAM_VERSIYON = PublicationVersion;
        public static string PROGRAM_COPYRIGHT = "(c) 2009"; //AssemblyCopyrigth;
        public static string PROGRAM_YAPIMCI_SIRKET = "FAYDAM"; //AssemblyCompany;
        public static string PROGRAM_ACIKLAMA = "Faydam - Önyüz"; //AssemblyDescription;

        public static string PROGRAM_VERSIYON_MANUEL = "1.0";
        public static string PROGRAM_AD_VERSIYON = string.Format("{0} {1}",PROGRAM_AD,PROGRAM_VERSIYON_MANUEL);

        #endregion Program Bilgileri

        /// <summary>
        /// Program ClickOnce ile çalýþýrken versiyonunun verir.
        /// </summary>
        /// <![CDATA[25.06.2009 Ýlkay Çoban]]>
        public static string PublicationVersion
        {
            get
            {
                //return "-1";
                if (System.Deployment.Application.ApplicationDeployment.IsNetworkDeployed)
                {
                    return System.Deployment.Application.ApplicationDeployment.CurrentDeployment.CurrentVersion.ToString();
                }
                else
                {
                    return "{Geliþtirici Versiyonu}";
                    //return String.Empty;
                }
            }
        }
        #region is program running
        public static string EXE_ADRES = Path.GetDirectoryName(Application.ExecutablePath);//"\\MP3play.exe";

        
        public static int KacKereCalisiyor(string name)
        {
            int sayac = 0;

            foreach (Process clsProcess in Process.GetProcesses())
            {
                if (clsProcess.ProcessName == name)
                {
                    sayac++;
                }
            }

            return sayac;
        }

        public static bool ProgramCalissinmi(string name)//10-11-2009 Ýlkay program açýk ise ikinci kez açýlmasýný engelliyor.
        {
            //here we're going to get a list of all running processes on
            //the computer
            bool devam = false;
            int sayac = KacKereCalisiyor(name);

            if (sayac == 0|| sayac == 1)
            {
                devam = true;
            }
            else if (sayac > 1)
            {
                MessageBox.Show(Dil.MetinCevir("Resis Ön Yüz Programý Þuan Kullanýmdadýr. Kullanýmdaki Program Kapatýlmadan Yeni Program Açamazsýnýz."));
                return false;

            }



            return true;
    }
        #endregion
        
        internal static void kapatmakontrol()
        {
            int i = 0;
            SortedList<int, string> liste = new SortedList<int, string>();
            liste.Clear();
            FormCollection fc = Application.OpenForms;
            foreach (Form ds in fc)
            {
                i++;
                string ss = ds.ToString();
                string formname = ds.Text.ToString();
                liste.Add(i, formname);

            }
            if (liste.ContainsValue("HIZLI SATIÞ"))
            {
                frmHataMesaji frm = new frmHataMesaji();
                frm.lblsatir1.Text = Dil.MetinCevir("Lütfen Önce Hýzlý Satýþ Ekranýndaki Deðiþiklikleri Yaparak Hýzlý Þatýþ Ekranýný Kapatýnýz.");
                frm.lblsatir2.Text = Dil.MetinCevir("Aksi Halde Veri Kaybý Oluþabilir.");
                frm.lblsatir3.Text = Dil.MetinCevir("Buna raðmen devam etmek Ýstiyormusunuz?");
                frm.ShowDialog();

            }
            if (liste.ContainsValue("PAKET ÝÞLEMLERÝ"))
            {
                frmHataMesaji frm = new frmHataMesaji();
                frm.lblsatir1.Text = Dil.MetinCevir("Lütfen Önce Paket Ekranýndaki Deðiþiklikleri Yaparak Paket Ekranýný Kapatýnýz.");
                frm.lblsatir2.Text = Dil.MetinCevir("Aksi Halde Veri Kaybý Oluþabilir.");
                frm.lblsatir3.Text = Dil.MetinCevir("Buna raðmen devam etmek Ýstiyormusunuz?");
                frm.ShowDialog();

            }
            else
            {
                frmAnaForm.sonuc = "1";
            }
        }
        public static string EXE_ADRES2 = Path.GetDirectoryName(Application.ExecutablePath) + "C:\\WINDOWS\\system32\\osk.exe";

        public static int KacKereCalisiyor2(string name)//ilkay 10-11-09 ekran klavyesi için
        {
            int sayac = 0;

            foreach (Process clsProcess in Process.GetProcesses())
            {
                if (clsProcess.ProcessName == name)
                {
                    sayac++;
                }
            }

            return sayac;
        }

        public static void StartOSK()
        {
            try
            {
                //ProcessStartInfo p = new ProcessStartInfo(((Environment.GetFolderPath(Environment.SpecialFolder.System) + @"\osk.exe")));
                //Process aa = Process.Start(p);

                string windir = Environment.GetEnvironmentVariable("WINDIR");
                string osk = null;
            if (osk == null)
            {
                osk = Path.Combine(Path.Combine(windir, "system32"), "osk.exe");
                if (!File.Exists(osk))
                {
                    osk = null;
                }
            }
            if (osk == null)
            {
                osk = Path.Combine(Path.Combine(windir, "sysnative"), "osk.exe");
                if (!File.Exists(osk))
                {
                    osk = null;
                }
            }

            if (osk == null)
            {
                osk = "osk.exe";
            }
            Process.Start(osk);
            }
            catch
            {
            }
        }


        public static bool ProgramCalissinmi2(string name)//ilkay 10-11-09 ekran klavyesi için
        {
            //here we're going to get a list of all running processes on
            //the computer
            bool devam = false;
            int sayac = KacKereCalisiyor2(name);

            if (sayac == 0)// || sayac == 1)
            {
                devam = true;
            }
            else if (sayac > 0)
            {
                foreach (Process clsProcess in Process.GetProcesses())
                {
                    //now we're going to see if any of the running processes
                    //match the currently running processes by using the StartsWith Method,
                    //this prevents us from incluing the .EXE for the process we're looking for.
                    //. Be sure to not
                    //add the .exe to the name you provide, i.e: NOTEPAD,
                    //not NOTEPAD.EXE or false is always returned even if
                    //notepad is running
                    if (clsProcess.ProcessName == name)
                    {
                        //since we found the proccess we now need to use the
                        //Kill Method to kill the process. Remember, if you have
                        //the process running more than once, say IE open 4
                        //times the loop thr way it is now will close all 4,
                        //if you want it to just close the first one it finds
                        //then add a return; after the Kill


                        string programBaslangic = clsProcess.StartTime.ToString("dd.MM.yyyy hh:mm:ss");
                        string suAn = DateTime.Now.ToString("dd.MM.yyyy hh:mm:ss");
                        string suAnEksi1 = DateTime.Now.AddSeconds(-1).ToString("dd.MM.yyyy hh:mm:ss");

                        //if (programBaslangic != suAn && programBaslangic != suAnEksi1)
                        //{
                        //if (MessageBox.Show("Ip Radyo Programý þuan kullanýmda. Devam ederseniz diðer program kapatýlacak. Devam etmek istediðinize emin misiniz?\n\nDetaylar:\nProgramýn Çalýþma Zamaný: " + programBaslangic + "\nÞuan: " + suAn, "Uyarý", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                        //{
                            clsProcess.Kill();
                            //process killed, return true
                            return true;
                        //}
                        //else
                        //    return false;
                        //}

                    }
                }
            }



            return true;
        }

    }
}
    


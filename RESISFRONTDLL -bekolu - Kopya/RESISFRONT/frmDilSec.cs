using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace RESISFRONT
{
    public partial class frmDilSec : Form
    {
        public frmDilSec()
        {
            InitializeComponent();
        }

        private void frmDilSec_Load(object sender, EventArgs e)
        {
            Dil.MetinCevir(btnSec, "SEC");
            Dil.MetinCevir(btnKapat, "KAPAT");

            DosyalariYukle();
        }

        private void DosyalariYukle()
        {
            try
            {
                if (!Directory.Exists(Sabitler.DIL_DOSYA_DIZIN))
                {
                    Directory.CreateDirectory(Sabitler.DIL_DOSYA_DIZIN);
                }

                DirectoryInfo dir = new DirectoryInfo(Sabitler.DIL_DOSYA_DIZIN);

                foreach (FileInfo nextFile in dir.GetFiles("*" + Sabitler.DIL_DOSYA_UZANTI))
                {
                    ListViewItem lvi = new ListViewItem(new string[]{nextFile.FullName, nextFile.Name.Remove(nextFile.Name.LastIndexOf('.'))}, -1);
                    lvDiller.Items.Add(lvi);
                    //DataRow dr;
                    //dr = tblDiller.NewRow();
                    ////dr[0] = nextFile.Name.Remove(nextFile.Name.LastIndexOf('.'));
                    //dr[0] = nextFile.FullName;
                    //dr[1] = nextFile.Name.Remove(nextFile.Name.LastIndexOf('.'));
                    //tblDiller.Rows.Add(dr);
                }
            }
            catch (Exception ee)
            {
                Kutuphane.hataVer(ee.ToString());
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSec_Click(object sender, EventArgs e)
        {
            if (lvDiller.SelectedItems.Count < 1)
            {
                Kutuphane.uyariVer(Dil.MetinCevir("SECILI_DIL_YOK"));
            }
            else
            {
                Kutuphane.AyarYaz("varsayilanDil", lvDiller.SelectedItems[0].SubItems[1].Text);
                Kutuphane.AyarYaz("varsayilanDilDosyaDizin", lvDiller.SelectedItems[0].Text);
                //Kutuphane.bilgiVer("Programý kapatýp açtýðýnýzda deðiþiklikler aktif olacaktýr.");

                if (DialogResult.OK == MessageBox.Show(Dil.MetinCevir("DEGISIKLIK_ICIN_PRG_YENIDEN_BASLATILACAK"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation))
                {
                    Application.Restart();
                }
                this.Close();
                //setAyar.Default.varsayilanDilAd = lvDiller.SelectedItems[0].SubItems[1].Text;
                ////setAyar.Default.varsayilanDilDosyaDizin = lvDiller.SelectedItems[0].Text;
                //setAyar.Default.Save();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            //MessageBox.Show(setAyar.Default.varsayilanDilAd.ToString());
        }

        private void lvDiller_DoubleClick(object sender, EventArgs e)
        {
            if (lvDiller.SelectedItems.Count > 0)
            {
                btnSec_Click(sender, e);
            }
        }
    }
}
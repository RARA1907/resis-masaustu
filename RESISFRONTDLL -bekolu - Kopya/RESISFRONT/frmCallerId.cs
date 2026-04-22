using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RESISFRONT
{
    public partial class frmCallerId : Form
    {
        public frmCallerId()
        {
            InitializeComponent();
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            //Dispose();
            //Close();

            ////frmAnaForm.acikk = 0;
            this.Hide();
  this.TopMost = false;
           this.Opacity=0;
            
        }

        private void btnPaket_Click(object sender, EventArgs e)
        {
            if (listGelen.SelectedItems.Count == 0)
            {
                MessageBox.Show(Dil.MetinCevir("ARAMA_SECMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            //LİSTEDEN SEÇİLİ ARAMAYI PAKET E AKTAR VE ARAMA LİSTESİNDEN BU ARAMAYI KALDIR
            //YENİ MÜŞTERİ İSE, PKAET SERVİSTE YENİ MÜŞTERİ TELEFON HANESİNE YAZ NUMARAYI 
            frmPaket.gelenTelefonNo = "%" + listGelen.SelectedItems[0].SubItems[2].Text + "%";
            if (listGelen.SelectedItems[0].SubItems[4].Text == "YENİ MÜŞTERİ")
            {
                frmPaket.yeniTelefonNo = listGelen.SelectedItems[0].SubItems[2].Text;
            }
            else
            {
                frmPaket.yeniTelefonNo = "";
            }
            listGelen.SelectedItems[0].Remove();

            //EĞER LİSTEDE KAYIT KALMADIYSA FORMU GÖSTERME
            if (listGelen.Items.Count == 0)
            {
                
                this.Hide();
                this.TopMost = false;
                this.Opacity = 0;
            }
            //AÇILIŞTA KONTROL YAPILMADIYSA, ŞİMDİ YAP
            if (frmAnaForm.acilisKontrol == false)
            {
                frmAnaForm.kullaniciIslem = "6";//paket
                frmKullaniciGiris frm = new frmKullaniciGiris();
                frm.ShowDialog();
            }
            else
            {
                this.Hide();
                this.TopMost = false;
                this.Opacity = 0;
                frmPaket frm = new frmPaket();
             //   frmAnaForm.paketForm = frm;
                frm.ShowDialog();
            }
            //frmAnaForm.kullaniciIslem = "6";//paket
            //frmKullaniciGiris frm = new frmKullaniciGiris();
            //frm.ShowDialog();
            //if (listGelen.Items.Count == 0)
            //{

            //Kutuphane.TumKontrolleriCevir(Controls);
            //this.Activate();
            //this.TopMost = true;
           // }

        }

        private void frmCallerId_MouseHover(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void frmCallerId_MouseMove(object sender, MouseEventArgs e)
        {
            
            
                
            
        }

        private void frmCallerId_MouseEnter(object sender, EventArgs e)
        {
              
        }

        private void frmCallerId_MouseLeave(object sender, EventArgs e)
        {
            //if (MousePosition.Y <= 568 && MousePosition.X <= 900) { frmAnaForm.callerIdFormKapa(); }
        }

        private void frmCallerId_Load(object sender, EventArgs e)
        {
            Kutuphane.TumKontrolleriCevir(Controls);
            this.Activate();
            this.TopMost=true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (frmAnaForm.acikk == 0)
            {
                frmAnaForm.callerIdFormAcBuyuk();
            }
            else
            {
                frmAnaForm.callerIdFormAcKucuk();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.TopMost = false;
            this.Hide();
            this.Opacity = 0;
                frmHizliSatis frm = new frmHizliSatis();
                frm.ShowDialog();

            
        }
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RESISFRONT
{
    public partial class frmHataMesaji : Form
    {
        public frmHataMesaji()
        {
            InitializeComponent();
        }
       
        private void btnYes_Click(object sender, EventArgs e)
        {
            frmAnaForm.sonuc = "1";
            this.Close();
            
        }
        private void btnNo_Click(object sender, EventArgs e)
        {
            frmAnaForm.sonuc = "0";
            this.Close();      
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmHataMesaji_Load(object sender, EventArgs e)
        {
            Kutuphane.TumKontrolleriCevir(this.Controls);
        }

       
    }
}
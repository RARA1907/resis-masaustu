using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RESISFRONT
{
    public partial class frmraporgorcs : Form
    {
        public frmraporgorcs()
        {
            InitializeComponent();
        }

        private void btnsatilan_Click(object sender, EventArgs e)
        {
            frm_satilan_urun frm = new frm_satilan_urun();
            Close();
            frm.ShowDialog();
            
        }

        private void btngunluktahsilat_Click(object sender, EventArgs e)
        {
            frmGunlukTahsilatPos frm = new frmGunlukTahsilatPos();
            Close();
            frm.ShowDialog();
            
        }
    }
}

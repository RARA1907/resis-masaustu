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
    public partial class frmadet : Form
    {
        public frmadet()
        {
            InitializeComponent();
        }

        private void frmadet_Load(object sender, EventArgs e)
        {
            txtgelen.Text = Convert.ToString(frmAnaForm.gelen);
        }

        private void btnHesapKapat_Click(object sender, EventArgs e)
        {
            if (txtgiden.Text != "")
            {
                frmAnaForm.giden = Convert.ToInt32(txtgiden.Text);
                Close();
            }
        }
    }
}

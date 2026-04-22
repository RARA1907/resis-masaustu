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
    public partial class frmnot : Form
    {
        public frmnot()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            prntdoc.PrinterSettings.PrinterName = frmAnaForm.spr10;
            prntdoc.Print();
        }

        private void prntdoc_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
                    Font font = new Font("arial", 12);
                    Brush siyah;
                    siyah = Brushes.Black;
                    e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                    e.Graphics.DrawString(textBox1.Text, font, siyah, 5, 5);
                    textBox1.Text = "";
                    Close();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnKlavye_Click(object sender, EventArgs e)
        {
            Sabitler.StartOSK();
        }

        private void btnmutfak_Click(object sender, EventArgs e)
        {

            prntdoc.PrinterSettings.PrinterName = frmAnaForm.spr9;
            prntdoc.Print();
        }

        private void btnkasa_Click(object sender, EventArgs e)
        {

            prntdoc.PrinterSettings.PrinterName = frmAnaForm.spr8;
            prntdoc.Print();
        }
    }
}

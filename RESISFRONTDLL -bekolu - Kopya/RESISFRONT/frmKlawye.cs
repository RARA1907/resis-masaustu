using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RESISFRONT
{
    public partial class frmKlawye : Form
    {
        public frmKlawye()
        {
            InitializeComponent();
        }

        private void KlawyePastelleriUygula()
        {
            Color rakamBg = Color.FromArgb(220, 230, 242);
            Color nokBg = Color.FromArgb(235, 220, 240);
            Color harfBg = Color.FromArgb(240, 240, 240);
            Color fg = Color.FromArgb(40, 40, 40);
            Color border = Color.FromArgb(200, 200, 210);
            Font f = new Font("Verdana", 11f, FontStyle.Bold, GraphicsUnit.Point);

            void Stil(Button b, Color bg)
            {
                if (b == null)
                    return;
                b.FlatStyle = FlatStyle.Flat;
                b.UseVisualStyleBackColor = false;
                b.Font = f;
                b.ForeColor = fg;
                b.BackColor = bg;
                b.FlatAppearance.BorderSize = 1;
                b.FlatAppearance.BorderColor = border;
            }

            var rakamlar = new[] { button36, button37, button38, button39, button40, button41, button42, button43, button44, button45 };
            var noktalama = new[] { button46, button47, button48, button49, button50, button51, button52, button53, button54, button55 };

            foreach (Button b in rakamlar)
                Stil(b, rakamBg);
            foreach (Button b in noktalama)
                Stil(b, nokBg);

            void HarfVeOzel(Control parent)
            {
                foreach (Control c in parent.Controls)
                {
                    if (c is Button bb)
                    {
                        bool yeni = false;
                        foreach (Button x in rakamlar)
                        {
                            if (ReferenceEquals(bb, x)) { yeni = true; break; }
                        }
                        if (!yeni)
                        {
                            foreach (Button x in noktalama)
                            {
                                if (ReferenceEquals(bb, x)) { yeni = true; break; }
                            }
                        }
                        if (!yeni)
                            Stil(bb, harfBg);
                    }
                    if (c.Controls.Count > 0)
                        HarfVeOzel(c);
                }
            }
            HarfVeOzel(this);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string s = (sender as Button).Text;
            
            txtAciklama.Text = txtAciklama.Text + s;

            frmAnaForm.ozellikekle = txtAciklama.Text;

        }

        private void button4_Click(object sender, EventArgs e)
        {
           
        }

        private void frmKlawye_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.DialogResult = DialogResult.OK;
          
        }

        private void frmKlawye_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.DialogResult = DialogResult.OK;
           
        }

        private void button24_Click(object sender, EventArgs e)
        { 
            txtAciklama.Text = txtAciklama.Text + " ";
            frmAnaForm.ozellikekle = txtAciklama.Text;

        }

        private void frmKlawye_Load(object sender, EventArgs e)
        {
            txtAciklama.Text = frmAnaForm.ozellikekle ?? "";
            KlawyePastelleriUygula();
        }

        private void button25_Click(object sender, EventArgs e)
        {
            //txtAciklama.Text = txtAciklama.Text.Substring(0, 1);

            int count = txtAciklama.Text.Count();

            txtAciklama.Text = txtAciklama.Text.Substring(0,count - 1);



        }

        private void button35_Click(object sender, EventArgs e)
        {
            
            this.DialogResult = DialogResult.OK;
        }
    }
}

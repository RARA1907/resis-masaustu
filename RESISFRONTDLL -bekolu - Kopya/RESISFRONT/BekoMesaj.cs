using System.Drawing;
using System.Windows.Forms;

namespace RESISFRONT
{
    public static class BekoMesaj
    {
        public static void Bilgi(string mesaj, string baslik = "Bilgi")
        {
            Form frm = new Form();
            frm.Text = baslik;
            frm.Size = new Size(420, 220);
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.BackColor = Color.FromArgb(44, 62, 80);

            Label lblBaslik = new Label();
            lblBaslik.Text = baslik;
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Font = new Font("Verdana", 13, FontStyle.Bold);
            lblBaslik.Location = new Point(20, 20);
            lblBaslik.AutoSize = true;

            Label lblMesaj = new Label();
            lblMesaj.Text = mesaj;
            lblMesaj.ForeColor = Color.FromArgb(189, 195, 199);
            lblMesaj.Font = new Font("Verdana", 10);
            lblMesaj.Location = new Point(20, 70);
            lblMesaj.Size = new Size(380, 60);

            Button btnOk = new Button();
            btnOk.Text = "Tamam";
            btnOk.Font = new Font("Verdana", 10, FontStyle.Bold);
            btnOk.BackColor = Color.FromArgb(52, 152, 219);
            btnOk.ForeColor = Color.White;
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Size = new Size(120, 38);
            btnOk.Location = new Point(150, 145);
            btnOk.Click += (s, e) => frm.Close();

            frm.Controls.Add(lblBaslik);
            frm.Controls.Add(lblMesaj);
            frm.Controls.Add(btnOk);
            frm.ShowDialog();
        }

        public static void Basari(string mesaj, string baslik = "Başarılı")
        {
            Form frm = new Form();
            frm.Text = baslik;
            frm.Size = new Size(420, 220);
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.BackColor = Color.FromArgb(39, 174, 96);

            Label lblIkon = new Label();
            lblIkon.Text = "✓";
            lblIkon.ForeColor = Color.White;
            lblIkon.Font = new Font("Verdana", 28, FontStyle.Bold);
            lblIkon.Location = new Point(20, 15);
            lblIkon.AutoSize = true;

            Label lblBaslik = new Label();
            lblBaslik.Text = baslik;
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Font = new Font("Verdana", 13, FontStyle.Bold);
            lblBaslik.Location = new Point(70, 20);
            lblBaslik.AutoSize = true;

            Label lblMesaj = new Label();
            lblMesaj.Text = mesaj;
            lblMesaj.ForeColor = Color.FromArgb(230, 255, 230);
            lblMesaj.Font = new Font("Verdana", 10);
            lblMesaj.Location = new Point(20, 75);
            lblMesaj.Size = new Size(380, 60);

            Button btnOk = new Button();
            btnOk.Text = "Tamam";
            btnOk.Font = new Font("Verdana", 10, FontStyle.Bold);
            btnOk.BackColor = Color.FromArgb(34, 153, 84);
            btnOk.ForeColor = Color.White;
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Size = new Size(120, 38);
            btnOk.Location = new Point(150, 150);
            btnOk.Click += (s, e) => frm.Close();

            frm.Controls.Add(lblIkon);
            frm.Controls.Add(lblBaslik);
            frm.Controls.Add(lblMesaj);
            frm.Controls.Add(btnOk);
            frm.ShowDialog();
        }

        public static void Hata(string mesaj, string baslik = "Hata")
        {
            Form frm = new Form();
            frm.Text = baslik;
            frm.Size = new Size(420, 220);
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.BackColor = Color.FromArgb(192, 57, 43);

            Label lblIkon = new Label();
            lblIkon.Text = "✕";
            lblIkon.ForeColor = Color.White;
            lblIkon.Font = new Font("Verdana", 28, FontStyle.Bold);
            lblIkon.Location = new Point(20, 15);
            lblIkon.AutoSize = true;

            Label lblBaslik = new Label();
            lblBaslik.Text = baslik;
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Font = new Font("Verdana", 13, FontStyle.Bold);
            lblBaslik.Location = new Point(70, 20);
            lblBaslik.AutoSize = true;

            Label lblMesaj = new Label();
            lblMesaj.Text = mesaj;
            lblMesaj.ForeColor = Color.FromArgb(255, 220, 220);
            lblMesaj.Font = new Font("Verdana", 10);
            lblMesaj.Location = new Point(20, 75);
            lblMesaj.Size = new Size(380, 60);

            Button btnOk = new Button();
            btnOk.Text = "Tamam";
            btnOk.Font = new Font("Verdana", 10, FontStyle.Bold);
            btnOk.BackColor = Color.FromArgb(160, 45, 33);
            btnOk.ForeColor = Color.White;
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Size = new Size(120, 38);
            btnOk.Location = new Point(150, 150);
            btnOk.Click += (s, e) => frm.Close();

            frm.Controls.Add(lblIkon);
            frm.Controls.Add(lblBaslik);
            frm.Controls.Add(lblMesaj);
            frm.Controls.Add(btnOk);
            frm.ShowDialog();
        }
    }
}

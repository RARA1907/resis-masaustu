using System;
using System.Drawing;
using System.Windows.Forms;

namespace RESISFRONT
{
    /// <summary>Paket / masa adisyon seçim ekranlarında kırmızı butonları pastel temaya çevirir.</summary>
    internal static class AdisyonSecPastelTema
    {
        private static readonly Color MusteriNotr = Color.FromArgb(176, 189, 208);

        private static readonly Color PanelZemin = Color.FromArgb(236, 241, 247);
        private static readonly Color GrupZemin = Color.FromArgb(248, 251, 255);

        public static void Uygula(Form form, GroupBox odemeTuruGrubu)
        {
            if (form == null)
                return;

            const float fp = 11.75f;

            form.BackColor = PanelZemin;

            if (odemeTuruGrubu != null)
            {
                odemeTuruGrubu.BackColor = GrupZemin;
                odemeTuruGrubu.ForeColor = Color.FromArgb(40, 45, 55);
            }

            void Gez(Control parent)
            {
                foreach (Control c in parent.Controls)
                {
                    if (c is Panel p)
                        p.BackColor = PanelZemin;
                    else if (c is Button b)
                        StilButon(b, fp);
                    else if (c is RadioButton rb)
                    {
                        if (odemeTuruGrubu != null && ReferenceEquals(rb.Parent, odemeTuruGrubu))
                            StilRadio(rb);
                        else if (rb.Parent is Panel pn && pn.Name == "PnlYazarKasa")
                            StilRadioYazarKasa(rb);
                    }

                    if (c.Controls.Count > 0)
                        Gez(c);
                }
            }

            Gez(form);
        }

        private static void StilButon(Button b, float fp)
        {
            string n = b.Name ?? "";
            string an = b.AccessibleName ?? "";

            // frmAdisyonSecPaket: btnнndirimsiz | frmAdisyonSecSatis: btnÝndirimsiz | frmAdisyonSec: btnİndirimsiz
            bool indirimsiz = n.IndexOf("ndirimsiz", StringComparison.OrdinalIgnoreCase) >= 0
                || n.IndexOf("dirimsiz", StringComparison.OrdinalIgnoreCase) >= 0;

            Color arka;
            if (string.Equals(an, "CIKIS", StringComparison.OrdinalIgnoreCase) || n == "btnCikis")
                arka = PastelTouchKlavye.CikisPastel;
            else if (string.Equals(an, "MUSTERI_SEC", StringComparison.OrdinalIgnoreCase) || n == "btnMusteri")
                arka = MusteriNotr;
            else if (string.Equals(an, "RESMI_ADISYON", StringComparison.OrdinalIgnoreCase) || n == "btnResmi")
                arka = PastelTouchKlavye.GuncellePastel;
            else if (n == "btn_uyeadisyon")
                arka = PastelTouchKlavye.RakamPastelGridIndex(6);
            else if (n == "btnOdemeBilgileri")
                arka = PastelTouchKlavye.GuncellePastel;
            else if (n == "btnIndirim1")
                arka = PastelTouchKlavye.RakamPastelGridIndex(1);
            else if (n == "btnIndirim2")
                arka = PastelTouchKlavye.RakamPastelGridIndex(2);
            else if (indirimsiz)
                arka = PastelTouchKlavye.RakamPastelGridIndex(0);
            else
                arka = PastelTouchKlavye.RakamPastelGridIndex(4);

            b.BackgroundImageLayout = ImageLayout.None;
            PastelTouchKlavye.ButonPastel(b, b.Text, arka, fp);
        }

        private static void StilRadio(RadioButton rb)
        {
            string an = rb.AccessibleName ?? "";
            Color arka = PastelTouchKlavye.RakamPastelGridIndex(3);
            if (string.Equals(an, "NAKIT_ODEME", StringComparison.OrdinalIgnoreCase))
                arka = PastelTouchKlavye.RakamPastelGridIndex(3);
            else if (string.Equals(an, "CEKLE_ODEME", StringComparison.OrdinalIgnoreCase))
                arka = PastelTouchKlavye.RakamPastelGridIndex(4);
            else if (string.Equals(an, "KREDI_KARTI", StringComparison.OrdinalIgnoreCase))
                arka = PastelTouchKlavye.RakamPastelGridIndex(5);

            rb.UseVisualStyleBackColor = false;
            rb.FlatStyle = FlatStyle.Flat;
            rb.BackColor = arka;
            rb.ForeColor = Color.FromArgb(30, 30, 30);
            rb.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
            rb.TextAlign = ContentAlignment.MiddleCenter;
            rb.FlatAppearance.BorderSize = 0;
            rb.FlatAppearance.CheckedBackColor = ControlPaint.Light(arka, 0.08f);
        }

        private static void StilRadioYazarKasa(RadioButton rb)
        {
            Color arka = PastelTouchKlavye.RakamPastelGridIndex(4);
            rb.UseVisualStyleBackColor = false;
            rb.FlatStyle = FlatStyle.Flat;
            rb.BackColor = arka;
            rb.ForeColor = Color.FromArgb(30, 30, 30);
            rb.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
            rb.TextAlign = ContentAlignment.MiddleCenter;
            rb.FlatAppearance.BorderSize = 0;
            rb.FlatAppearance.CheckedBackColor = ControlPaint.Light(arka, 0.08f);
        }
    }
}

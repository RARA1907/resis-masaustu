using System.Drawing;
using System.Windows.Forms;

namespace RESISFRONT
{
    /// <summary>Kullanıcı girişi / ekstra fiyat — referans pastel palet (hex ile uyumlu).</summary>
    internal static class PastelTouchKlavye
    {
        // Referans: 1,7 #A8D8EA | 2,8 #C9B8E8 | 3,9 #B0C4DE | 4,0 #FFDAB9 | 5 #90EE90 | 6 #FFFACD | SİL #FFB6C1
        private static readonly Color C1 = Color.FromArgb(0xA8, 0xD8, 0xEA);
        private static readonly Color C2 = Color.FromArgb(0xC9, 0xB8, 0xE8);
        private static readonly Color C3 = Color.FromArgb(0xB0, 0xC4, 0xDE);
        private static readonly Color C4 = Color.FromArgb(0xFF, 0xDA, 0xB9);
        private static readonly Color C5 = Color.FromArgb(0x90, 0xEE, 0x90);
        private static readonly Color C6 = Color.FromArgb(0xFF, 0xFA, 0xCD);

        public static Color SilPastel => Color.FromArgb(0xFF, 0xB6, 0xC1);
        public static Color GirisPastel => Color.FromArgb(0x87, 0xCE, 0xEB);
        public static Color CikisPastel => Color.FromArgb(0xFF, 0xA0, 0x7A);
        public static Color GuncellePastel => Color.FromArgb(0x98, 0xFB, 0x98);

        public static Color RakamPastelGridIndex(int index0to8)
        {
            int r = index0to8 / 3;
            int c = index0to8 % 3;
            if (r == 0)
                return c == 0 ? C1 : c == 1 ? C2 : C3;
            if (r == 1)
                return c == 0 ? C4 : c == 1 ? C5 : C6;
            return c == 0 ? C1 : c == 1 ? C2 : C3;
        }

        public static Color RakamPastelSifir() => C4;

        public static void ButonPastel(Button b, string metin, Color arka, float fontPt)
        {
            b.Text = metin;
            b.Image = null;
            b.BackgroundImage = null;
            b.TextImageRelation = TextImageRelation.Overlay;
            b.TextAlign = ContentAlignment.MiddleCenter;
            b.FlatStyle = FlatStyle.Flat;
            b.UseVisualStyleBackColor = false;
            b.Font = new Font("Segoe UI", fontPt, FontStyle.Bold, GraphicsUnit.Point);
            b.ForeColor = Color.FromArgb(30, 30, 30);
            b.BackColor = arka;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.BorderColor = arka;
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Light(arka, 0.06f);
            b.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(arka, 0.04f);
        }

        public static void FontTekSatirSigdir(Control c, string metin, int maxGenislikIc)
        {
            if (c == null || maxGenislikIc < 28)
                return;
            string t = metin ?? "";
            for (float pt = 15f; pt >= 9f; pt -= 0.5f)
            {
                using (var f = new Font("Segoe UI", pt, FontStyle.Bold, GraphicsUnit.Point))
                {
                    int w = TextRenderer.MeasureText(t, f).Width;
                    if (w <= maxGenislikIc)
                    {
                        c.Font = new Font("Segoe UI", pt, FontStyle.Bold, GraphicsUnit.Point);
                        return;
                    }
                }
            }
            c.Font = new Font("Segoe UI", 9f, FontStyle.Bold, GraphicsUnit.Point);
        }
    }
}

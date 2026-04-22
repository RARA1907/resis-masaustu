using System.Drawing;
using System.Windows.Forms;

namespace RESISFRONT
{
    /// <summary>
    /// Hızlı satış görünümü: açık nötr zemin, üst şerit, ödeme / tehlike / ikincil ayrımı.
    /// Tüm düğümlerde dekoratif arka plan ve ikon görselleri kaldırılır; metin tabanlı düğmeler.
    /// Konum/boyutlar Designer’dadır; tam ekran ölçeklemesi frmHizliSatis.FullscreenLayout.cs içindedir.
    /// </summary>
    public partial class frmHizliSatis
    {
        private static readonly Color ThemeBgForm = Color.FromArgb(244, 246, 250);
        private static readonly Color ThemeBgPanel = Color.FromArgb(236, 241, 247);
        private static readonly Color ThemeBgHeader = Color.FromArgb(62, 72, 88);
        private static readonly Color ThemeBgInfo = Color.White;
        private static readonly Color ThemeList = Color.White;

        private static readonly Color ThemeBtnPay = PastelTouchKlavye.GuncellePastel;
        private static readonly Color ThemeBtnDanger = PastelTouchKlavye.CikisPastel;
        private static readonly Color ThemeBtnAccent = Color.FromArgb(252, 230, 198);
        private static readonly Color ThemeBtnBlue = Color.FromArgb(92, 152, 235);
        private static readonly Color ThemeTextOnDark = Color.FromArgb(250, 252, 255);
        private static readonly Color ThemeTextMuted = Color.FromArgb(52, 62, 78);

        private static readonly Color ThemeKeypadFace = Color.FromArgb(251, 252, 254);
        private static readonly Color ThemeKeypadBorder = Color.FromArgb(200, 210, 222);

        private void ApplyHizliSatisTheme()
        {
            StripDecorativeImagesFromButtons(this);
            EnsureKeypadAndAuxButtonText();

            BackColor = ThemeBgForm;
            ForeColor = ThemeTextMuted;

            if (panel1 != null)
            {
                panel1.BackColor = ThemeBgHeader;
                if (label24 != null)
                {
                    label24.ForeColor = ThemeTextOnDark;
                    label24.BackColor = Color.Transparent;
                }
                if (label29 != null)
                {
                    label29.ForeColor = Color.White;
                    label29.BackColor = Color.Transparent;
                }
            }

            if (pnListe != null) pnListe.BackColor = ThemeBgPanel;
            if (pnlurun != null) pnlurun.BackColor = ThemeBgPanel;
            if (pnBilgi != null) pnBilgi.BackColor = ThemeBgInfo;
            if (pnKlavye != null) pnKlavye.BackColor = ThemeBgForm;
            if (pnAdet != null) pnAdet.BackColor = ThemeBgForm;

            if (listUrun != null)
            {
                listUrun.BackColor = ThemeList;
                listUrun.BorderStyle = BorderStyle.FixedSingle;
            }
            if (listTabak != null)
            {
                listTabak.BackColor = ThemeList;
                listTabak.BorderStyle = BorderStyle.FixedSingle;
            }

            StyleFlatButton(button2, PastelTouchKlavye.SilPastel, ThemeTextMuted);

            var pay = new[]
            {
                btnNakit, btnKredi, btnCek, btnHesapKapat, btnOdemeTamam, btnElAdsNoKaydet
            };
            foreach (var b in pay)
            {
                if (b != null) StyleFlatButton(b, ThemeBtnPay, ThemeTextMuted);
            }

            var danger = new[]
            {
                btnCikis, btnOdemeIptal, btnKalemSil, btnElAdsNoKapat
            };
            foreach (var b in danger)
            {
                if (b != null) StyleFlatButton(b, ThemeBtnDanger, ThemeTextMuted);
            }

            if (button4 != null)
                StyleFlatButton(button4, ThemeBtnAccent, ThemeTextMuted);

            var neutral = new[]
            {
                btngider, button3, btnOdenmez, btnAcikHesap, btnOzellik, button1, btnGonder,
                btnIndirim, btnBirPor, btnMusteri, btnIade, btnKategori, btnAdet, btnAdisyon,
                btnDublePor, btnBirBucukPor, btnYarimPor, btnArti, btnYeni
            };
            for (int i = 0; i < neutral.Length; i++)
            {
                var b = neutral[i];
                if (b != null)
                    StyleFlatButton(b, PastelTouchKlavye.RakamPastelGridIndex(i % 9), ThemeTextMuted);
            }

            if (btnAdisyon != null)
                StyleFlatButton(btnAdisyon, PastelTouchKlavye.RakamPastelGridIndex(0), ThemeTextMuted);

            if (btnMusteriEkrani != null) StyleFlatButton(btnMusteriEkrani, ThemeBtnBlue, ThemeTextOnDark);

            var keypadNums = new[]
            {
                btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9
            };
            foreach (var b in keypadNums)
            {
                StyleKeypadButton(b);
            }

            if (btnDecimal != null)
            {
                btnDecimal.FlatStyle = FlatStyle.Flat;
                btnDecimal.FlatAppearance.BorderSize = 1;
                btnDecimal.FlatAppearance.BorderColor = Color.FromArgb(200, 175, 130);
                btnDecimal.BackColor = Color.FromArgb(255, 250, 235);
                btnDecimal.ForeColor = Color.FromArgb(180, 60, 0);
                btnDecimal.UseVisualStyleBackColor = false;
                btnDecimal.Cursor = Cursors.Hand;
            }

            if (btnAdetSil != null)
            {
                btnAdetSil.FlatStyle = FlatStyle.Flat;
                btnAdetSil.FlatAppearance.BorderSize = 1;
                btnAdetSil.FlatAppearance.BorderColor = Color.FromArgb(220, 140, 120);
                btnAdetSil.BackColor = Color.FromArgb(255, 228, 220);
                btnAdetSil.ForeColor = Color.FromArgb(160, 40, 30);
                btnAdetSil.UseVisualStyleBackColor = false;
                btnAdetSil.Cursor = Cursors.Hand;
            }

            if (btnKapat != null)
                StyleFlatButton(btnKapat, Color.FromArgb(52, 120, 180), ThemeTextOnDark);

            var keypadA = new[]
            {
                btnA0, btnA1, btnA2, btnA3, btnA4, btnA5, btnA6, btnA7, btnA8, btnA9, btnASil
            };
            foreach (var b in keypadA)
            {
                StyleKeypadButton(b);
            }

            if (label15 != null) label15.ForeColor = Color.FromArgb(70, 80, 95);
            if (lblOdemeBaslik != null) lblOdemeBaslik.ForeColor = Color.FromArgb(140, 90, 40);
        }

        /// <summary>
        /// Designer’daki BackgroundImage / Image (sayı PNG, isik, sil vb.) kaldırılır. PictureBox’lara dokunulmaz.
        /// </summary>
        private static void StripDecorativeImagesFromButtons(Control root)
        {
            foreach (Control c in root.Controls)
            {
                if (c is Button b)
                {
                    b.BackgroundImage = null;
                    b.BackgroundImageLayout = ImageLayout.None;
                    b.Image = null;
                    b.TextImageRelation = TextImageRelation.Overlay;
                    b.ImageAlign = ContentAlignment.MiddleCenter;
                }
                if (c.Controls.Count > 0)
                    StripDecorativeImagesFromButtons(c);
            }
        }

        private void EnsureKeypadAndAuxButtonText()
        {
            for (int i = 0; i <= 9; i++)
            {
                SetButtonTextIfEmpty("btn" + i, i.ToString());
                SetButtonTextIfEmpty("btnA" + i, i.ToString());
            }
            SetButtonTextIfEmpty("btnAdetSil", "SİL");
            SetButtonTextIfEmpty("btnASil", "SİL");

            var found = Controls.Find("button2", true);
            if (found.Length > 0 && found[0] is Button minBtn)
                minBtn.Text = "▼";
        }

        private void SetButtonTextIfEmpty(string name, string text)
        {
            var found = Controls.Find(name, true);
            if (found.Length > 0 && found[0] is Button b && string.IsNullOrWhiteSpace(b.Text))
                b.Text = text;
        }

        private static void StyleFlatButton(Button b, Color back, Color? fore = null)
        {
            var f = fore ?? ThemeTextOnDark;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = ControlPaint.Dark(back, 0.08f);
            b.BackColor = back;
            b.ForeColor = f;
            b.UseVisualStyleBackColor = false;
            b.Cursor = Cursors.Hand;
        }

        private static void StyleKeypadButton(Button b)
        {
            if (b == null) return;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = ThemeKeypadBorder;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 246, 250);
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(232, 238, 246);
            b.BackColor = ThemeKeypadFace;
            b.ForeColor = ThemeTextMuted;
            b.UseVisualStyleBackColor = false;
            b.Cursor = Cursors.Hand;
        }
    }
}

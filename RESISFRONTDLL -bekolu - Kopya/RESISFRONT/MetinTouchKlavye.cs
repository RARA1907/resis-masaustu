using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace RESISFRONT
{
    /// <summary>
    /// Gömülü TR dokunmatik klavye: varsayılan küçük harf; AA/aa ile büyük/küçük mod.
    /// </summary>
    public static class MetinTouchKlavye
    {
        public const string PanelAdi = "MetinTouchKlavyePanel";

        private sealed class Baglam
        {
            public Form Form;
            public Panel Panel;
            public TextBox Hedef;
            public bool BuyukHarfModu;
            public readonly List<Button> HarfTuslari = new List<Button>();
            public Button ToggleButon;
            public Func<TextBox, bool> TextBoxDahilMi;
        }

        private static readonly ConditionalWeakTable<Form, Baglam> Formlar = new ConditionalWeakTable<Form, Baglam>();

        public static bool KlavyeIcindeMi(Control c)
        {
            while (c != null)
            {
                if (c is Panel p && p.Name == PanelAdi)
                    return true;
                c = c.Parent;
            }
            return false;
        }

        public static void FormuBagla(Form form, Func<TextBox, bool> textBoxDahilMi = null)
        {
            if (form == null)
                return;
            Baglam tmp;
            if (Formlar.TryGetValue(form, out tmp))
                return;

            var bag = new Baglam
            {
                Form = form,
                TextBoxDahilMi = textBoxDahilMi ?? (tb => !tb.ReadOnly)
            };
            bag.Panel = OlusturPanel(bag);
            form.Controls.Add(bag.Panel);
            bag.Panel.BringToFront();
            form.Resize += (s, e) => Konumla(bag);
            Konumla(bag);
            MetinBaglaRecursive(form, bag, true);
            Formlar.Add(form, bag);
        }

        /// <summary>
        /// GotFocus/Enter ile klavye açılmaz; tıklanınca sadece hedef atanır.
        /// İsteğe bağlı ⌨ ile hedef seçilip klavye açılır; büyük KLAVYE butonu <see cref="KlavyeyiAc"/> ile açılır.
        /// </summary>
        public static void FormuBaglaManuel(Form form, Func<TextBox, bool> textBoxDahilMi = null, bool miniIkButonlariEkle = true)
        {
            if (form == null)
                return;
            Baglam tmp2;
            if (Formlar.TryGetValue(form, out tmp2))
                return;

            var bag = new Baglam
            {
                Form = form,
                TextBoxDahilMi = textBoxDahilMi ?? (tb => !tb.ReadOnly)
            };
            bag.Panel = OlusturPanel(bag);
            form.Controls.Add(bag.Panel);
            bag.Panel.BringToFront();
            form.Resize += (s, e) => Konumla(bag);
            Konumla(bag);
            MetinBaglaRecursive(form, bag, false);
            if (miniIkButonlariEkle)
                MiniKlavyeIkButonlariEkle(form, bag);
            Formlar.Add(form, bag);
        }

        public static TextBox AktifHedefAl(Form form)
        {
            Baglam b;
            if (!Formlar.TryGetValue(form, out b))
                return null;
            return b.Hedef;
        }

        public static bool KlavyeyiAc(Form form)
        {
            if (form == null)
                return false;
            Baglam bag;
            if (!Formlar.TryGetValue(form, out bag))
                return false;
            if (bag.Hedef == null || bag.Hedef.IsDisposed)
                return false;
            Goster(bag, bag.Hedef);
            return true;
        }

        public static void KlavyeyiKapat(Form form)
        {
            if (form == null)
                return;
            Baglam bag;
            if (!Formlar.TryGetValue(form, out bag) || bag.Panel == null)
                return;
            bag.Panel.Visible = false;
        }

        public static void Pastelle(Form form, float fontScale)
        {
            Baglam bag;
            if (form == null || !Formlar.TryGetValue(form, out bag))
                return;
            float fp = Math.Max(7.5f, 9.25f * fontScale);
            int n = 0;
            PastelleRecursive(bag.Panel, bag, fp, ref n);
            HarfYuzleriniGuncelle(bag);
        }

        private static void PastelleRecursive(Control p, Baglam bag, float fp, ref int n)
        {
            foreach (Control c in p.Controls)
            {
                if (c is Button)
                {
                    var bb = (Button)c;
                    string tag = bb.Tag as string ?? "";
                    Color arka;
                    if (tag == "CLOSE")
                        arka = PastelTouchKlavye.CikisPastel;
                    else if (tag == "BACK" || tag == "CLEAR" || tag == "TOGGLE_CASE")
                        arka = PastelTouchKlavye.SilPastel;
                    else if (tag == "SPACE")
                        arka = Color.FromArgb(210, 224, 245);
                    else if (tag.Length == 1 && char.IsDigit(tag[0]))
                    {
                        if (tag[0] == '0')
                            arka = PastelTouchKlavye.RakamPastelSifir();
                        else
                            arka = PastelTouchKlavye.RakamPastelGridIndex(tag[0] - '1');
                    }
                    else
                        arka = PastelTouchKlavye.RakamPastelGridIndex(n++ % 9);
                    PastelTouchKlavye.ButonPastel(bb, bb.Text, arka, fp);
                }
                if (c.Controls.Count > 0)
                    PastelleRecursive(c, bag, fp, ref n);
            }
        }

        private static Panel OlusturPanel(Baglam bag)
        {
            const int kh = 228;
            var root = new Panel
            {
                Name = PanelAdi,
                Height = kh,
                BackColor = Color.FromArgb(236, 241, 247),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };

            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 15,
                RowCount = 4,
                Padding = new Padding(4)
            };
            for (int i = 0; i < 15; i++)
                tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 15f));
            for (int i = 0; i < 4; i++)
                tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 25f));

            void TusEkle(int row, int col, int colspan, string yazi, string etiket)
            {
                var b = new Button
                {
                    Text = yazi,
                    Tag = etiket,
                    TabStop = false,
                    Margin = new Padding(2),
                    UseVisualStyleBackColor = false,
                    Dock = DockStyle.Fill
                };
                b.Font = new Font("Segoe UI", 9.25f, FontStyle.Bold, GraphicsUnit.Point);
                tbl.Controls.Add(b, col, row);
                if (colspan > 1)
                    tbl.SetColumnSpan(b, colspan);
                b.Click += (s, e) => TusClick(bag, b);
                if (etiket.Length == 1 && char.IsLetter(etiket[0]))
                    bag.HarfTuslari.Add(b);
                if (etiket == "TOGGLE_CASE")
                    bag.ToggleButon = b;
            }

            string[] s0 = { "q", "w", "e", "r", "t", "y", "u", "i", "o", "p", "ğ", "ü" };
            for (int i = 0; i < s0.Length; i++)
                TusEkle(0, i, 1, s0[i], s0[i]);
            TusEkle(0, 12, 1, "7", "7");
            TusEkle(0, 13, 1, "8", "8");
            TusEkle(0, 14, 1, "9", "9");

            string[] s1 = { "a", "s", "d", "f", "g", "h", "j", "k", "l", "ş", "ı" };
            for (int i = 0; i < s1.Length; i++)
                TusEkle(1, i, 1, s1[i], s1[i]);
            TusEkle(1, 12, 1, "4", "4");
            TusEkle(1, 13, 1, "5", "5");
            TusEkle(1, 14, 1, "6", "6");

            string[] s2 = { "z", "x", "c", "v", "b", "n", "m", "ö", "ç", ".", "," };
            for (int i = 0; i < s2.Length; i++)
                TusEkle(2, i, 1, s2[i], s2[i]);
            TusEkle(2, 12, 1, "1", "1");
            TusEkle(2, 13, 1, "2", "2");
            TusEkle(2, 14, 1, "3", "3");

            TusEkle(3, 0, 2, "aa", "TOGGLE_CASE");
            TusEkle(3, 2, 5, "BOŞLUK", "SPACE");
            TusEkle(3, 7, 2, "TEMİZ", "CLEAR");
            TusEkle(3, 9, 2, "←", "BACK");
            TusEkle(3, 11, 2, "KAPAT", "CLOSE");
            TusEkle(3, 13, 2, "0", "0");

            root.Controls.Add(tbl);
            HarfYuzleriniGuncelle(bag);
            return root;
        }

        private static void HarfYuzleriniGuncelle(Baglam bag)
        {
            if (bag == null)
                return;
            var tr = CultureInfo.GetCultureInfo("tr-TR").TextInfo;
            foreach (var hb in bag.HarfTuslari)
            {
                string low = hb.Tag as string;
                if (string.IsNullOrEmpty(low) || low.Length != 1)
                    continue;
                hb.Text = bag.BuyukHarfModu ? tr.ToUpper(low) : tr.ToLower(low);
            }
            if (bag.ToggleButon != null)
                bag.ToggleButon.Text = bag.BuyukHarfModu ? "AA" : "aa";
        }

        private static void TusClick(Baglam bag, Button bt)
        {
            string tag = bt.Tag as string ?? "";
            if (tag == "CLOSE")
            {
                bag.Panel.Visible = false;
                return;
            }
            if (tag == "TOGGLE_CASE")
            {
                bag.BuyukHarfModu = !bag.BuyukHarfModu;
                HarfYuzleriniGuncelle(bag);
                if (bag.Hedef != null && bag.Hedef.IsHandleCreated)
                    bag.Hedef.Focus();
                return;
            }

            var tb = bag.Hedef;
            if (tb == null || tb.IsDisposed || tb.ReadOnly)
                return;

            if (tag == "BACK")
                GeriSil(tb);
            else if (tag == "CLEAR")
                tb.Clear();
            else if (tag == "SPACE")
                YaziEkle(tb, " ");
            else if (tag.Length == 1 && char.IsLetter(tag[0]))
            {
                var tr = CultureInfo.GetCultureInfo("tr-TR").TextInfo;
                string c = bag.BuyukHarfModu ? tr.ToUpper(tag) : tr.ToLower(tag);
                YaziEkle(tb, c);
            }
            else if (!string.IsNullOrEmpty(tag))
                YaziEkle(tb, tag);

            tb.Focus();
            tb.SelectionLength = 0;
        }

        private static void YaziEkle(TextBox tb, string s)
        {
            if (tb == null || tb.ReadOnly)
                return;
            int pos = tb.SelectionStart;
            if (pos < 0)
                pos = tb.TextLength;
            tb.Text = tb.Text.Insert(Math.Min(pos, tb.TextLength), s);
            tb.SelectionStart = Math.Min(pos + s.Length, tb.TextLength);
        }

        private static void GeriSil(TextBox tb)
        {
            if (tb == null)
                return;
            if (tb.SelectionLength > 0)
                tb.SelectedText = "";
            else if (tb.SelectionStart > 0)
            {
                int i = tb.SelectionStart;
                tb.Text = tb.Text.Remove(i - 1, 1);
                tb.SelectionStart = i - 1;
            }
        }

        private static void Goster(Baglam bag, TextBox tb)
        {
            bag.Hedef = tb;
            bag.Panel.Visible = true;
            bag.Panel.BringToFront();
            Konumla(bag);
        }

        private static void Konumla(Baglam bag)
        {
            if (bag == null || bag.Panel == null || bag.Form == null || !bag.Form.IsHandleCreated)
                return;
            int h = bag.Panel.Height;
            bag.Panel.SetBounds(0, Math.Max(0, bag.Form.ClientSize.Height - h), Math.Max(100, bag.Form.ClientSize.Width), h);
        }

        private static void MetinBaglaRecursive(Control parent, Baglam baglam, bool otomatikAc)
        {
            foreach (Control c in parent.Controls)
            {
                if (c.Name == PanelAdi)
                    continue;
                if (c is TextBox)
                {
                    TextBox tb = (TextBox)c;
                    if (!baglam.TextBoxDahilMi(tb))
                        goto NextChild;
                    if (otomatikAc)
                    {
                        TextBox tShow = tb;
                        tb.Enter += delegate { Goster(baglam, tShow); };
                        tb.GotFocus += delegate { Goster(baglam, tShow); };
                        tb.MouseClick += delegate { Goster(baglam, tShow); };
                    }
                    else
                    {
                        TextBox tbx = tb;
                        EventHandler h = delegate { baglam.Hedef = tbx; };
                        MouseEventHandler mh = delegate { baglam.Hedef = tbx; };
                        tb.Click += h;
                        tb.MouseClick += mh;
                    }
                }
            NextChild:
                if (c.Controls.Count > 0)
                    MetinBaglaRecursive(c, baglam, otomatikAc);
            }
        }

        private static bool MiniButonZatenVar(TextBox tb)
        {
            if (tb == null || tb.Parent == null)
                return false;
            foreach (Control x in tb.Parent.Controls)
            {
                var bb = x as Button;
                if (bb != null
                    && bb.Name != null
                    && bb.Name.StartsWith("MetinTouchKlavyeMini_", StringComparison.Ordinal)
                    && ReferenceEquals(bb.Tag, tb))
                    return true;
            }
            return false;
        }

        private static void MiniKlavyeIkButonlariEkle(Control parent, Baglam bag)
        {
            foreach (Control c in parent.Controls)
            {
                if (c.Name == PanelAdi)
                    continue;
                if (c is TextBox)
                {
                    TextBox tb = (TextBox)c;
                    if (bag.TextBoxDahilMi(tb) && !MiniButonZatenVar(tb))
                    {
                        TextBox tbx = tb;
                        Baglam bagRef = bag;
                        var mini = new Button
                        {
                            Name = "MetinTouchKlavyeMini_" + tb.Name,
                            Tag = tb,
                            Text = "\u2328",
                            TabStop = false,
                            UseVisualStyleBackColor = true,
                            Font = new Font("Segoe UI", 11f, FontStyle.Bold, GraphicsUnit.Point),
                            Cursor = Cursors.Hand
                        };
                        int h = Math.Max(22, Math.Min(tb.Height, 40));
                        mini.Size = new Size(36, h);
                        mini.Click += delegate
                        {
                            bagRef.Hedef = tbx;
                            tbx.Focus();
                            Goster(bagRef, tbx);
                        };
                        tb.Parent.Controls.Add(mini);
                        KonumMiniKlavyeButonu(mini, tb);
                        mini.BringToFront();
                    }
                }
                if (c.Controls.Count > 0)
                    MiniKlavyeIkButonlariEkle(c, bag);
            }
        }

        private static void KonumMiniKlavyeButonu(Button mini, TextBox tb)
        {
            if (tb.Parent == null)
                return;
            int x = tb.Right + 3;
            int y = tb.Top + Math.Max(0, (tb.Height - mini.Height) / 2);
            if (x + mini.Width > tb.Parent.ClientSize.Width - 2 && tb.Left - mini.Width - 3 >= 0)
                x = tb.Left - mini.Width - 3;
            if (x < 0)
                x = Math.Max(0, tb.Left + tb.Width - mini.Width);
            mini.Location = new Point(x, y);
        }
    }
}

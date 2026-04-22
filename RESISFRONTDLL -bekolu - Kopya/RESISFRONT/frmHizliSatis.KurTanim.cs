using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Drawing;
using System.Windows.Forms;

namespace RESISFRONT
{
    public partial class frmHizliSatis
    {
        private Button _btnKurTanimAc;

        private void InitializeKurTanimPanel()
        {
            if (_btnKurTanimAc != null)
                return;

            _btnKurTanimAc = new Button
            {
                Name = "btnKurTanimAc",
                Text = Dil.MetinCevir("Döviz kuru"),
                AutoSize = true,
                Padding = new Padding(14, 8, 14, 8),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 120, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            _btnKurTanimAc.FlatAppearance.BorderSize = 0;
            _btnKurTanimAc.Click += (s, e) => KurGirisFormuGoster();

            Controls.Add(_btnKurTanimAc);
            _btnKurTanimAc.BringToFront();

            KonumlaKurButonu();
            Resize += (s, e) => KonumlaKurButonu();
        }

        private void KonumlaKurButonu()
        {
            if (_btnKurTanimAc == null)
                return;
            _btnKurTanimAc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnKurTanimAc.Left = Math.Max(8, ClientSize.Width - _btnKurTanimAc.Width - 12);
            _btnKurTanimAc.Top = 8;
        }

        private void KurGirisFormuGoster()
        {
            using (var dlg = new KurGirisForm(() =>
                   {
                       try
                       {
                           KalanHesapla();
                       }
                       catch
                       {
                       }
                   }))
            {
                dlg.ShowDialog(this);
            }
        }
    }

    /// <summary>
    /// Dokunmatik: 0–9, virgül, sil; USD/EUR kur_tbl kaydı.
    /// </summary>
    internal sealed class KurGirisForm : Form
    {
        private TextBox _txtUsd;
        private TextBox _txtEur;
        private Label _lblAktif;
        private TextBox _aktifTb;

        private readonly System.Action _onSaved;

        public KurGirisForm(System.Action onSaved)
        {
            _onSaved = onSaved;
            Text = Dil.MetinCevir("Döviz kuru - 1 USD / 1 EUR = TL");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Color.FromArgb(248, 252, 255);
            ClientSize = new Size(340, 492);
            Padding = new Padding(10);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 212f));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var top = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                AutoSize = true,
                WrapContents = false,
                Dock = DockStyle.Fill
            };

            _lblAktif = new Label
            {
                Text = Dil.MetinCevir("Aktif: USD"),
                AutoSize = true,
                Font = new Font("Verdana", 9f, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                Margin = new Padding(0, 0, 0, 4)
            };

            top.Controls.Add(new Label
            {
                Text = Dil.MetinCevir("USD karşılığı (TL)"),
                AutoSize = true
            });
            _txtUsd = new TextBox
            {
                Width = 300,
                ReadOnly = true,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold)
            };
            top.Controls.Add(_txtUsd);

            top.Controls.Add(new Label
            {
                Text = Dil.MetinCevir("EUR karşılığı (TL)"),
                AutoSize = true,
                Margin = new Padding(0, 10, 0, 0)
            });
            _txtEur = new TextBox
            {
                Width = 300,
                ReadOnly = true,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold)
            };
            top.Controls.Add(_txtEur);

            top.Controls.Add(_lblAktif);

            _txtUsd.Enter += (s, ev) => AktifSec(_txtUsd);
            _txtUsd.GotFocus += (s, ev) => AktifSec(_txtUsd);
            _txtEur.Enter += (s, ev) => AktifSec(_txtEur);
            _txtEur.GotFocus += (s, ev) => AktifSec(_txtEur);

            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 4,
                Padding = new Padding(0, 6, 0, 0)
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));
            for (var r = 0; r < 4; r++)
                tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 25f));

            string[,] keys =
            {
                { "1", "2", "3" },
                { "4", "5", "6" },
                { "7", "8", "9" },
                { ",", "0", "⌫" }
            };

            for (var r = 0; r < 4; r++)
            {
                for (var c = 0; c < 3; c++)
                {
                    var cap = keys[r, c];
                    var b = new Button
                    {
                        Text = cap,
                        Dock = DockStyle.Fill,
                        Margin = new Padding(4),
                        Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                        BackColor = Color.FromArgb(230, 240, 250),
                        FlatStyle = FlatStyle.Flat
                    };
                    b.FlatAppearance.BorderColor = Color.FromArgb(160, 180, 200);
                    var local = cap;
                    b.Click += (s, ev) => TusaBas(local);
                    tbl.Controls.Add(b, c, r);
                }
            }

            var bottom = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                Dock = DockStyle.Fill,
                WrapContents = false,
                Padding = new Padding(0, 8, 0, 0)
            };

            var btnKaydet = new Button
            {
                Text = Dil.MetinCevir("Kaydet"),
                Width = 150,
                Height = 44,
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold)
            };
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Click += BtnKaydet_Click;

            var btnKapat = new Button
            {
                Text = Dil.MetinCevir("Kapat"),
                Width = 150,
                Height = 44,
                DialogResult = DialogResult.Cancel,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold)
            };

            bottom.Controls.Add(btnKaydet);
            bottom.Controls.Add(btnKapat);

            root.Controls.Add(top, 0, 0);
            root.Controls.Add(tbl, 0, 1);
            root.Controls.Add(bottom, 0, 2);

            Controls.Add(root);
            CancelButton = btnKapat;

            YukleKurAlanlari();
            _aktifTb = _txtUsd;
        }

        private void AktifSec(TextBox tb)
        {
            _aktifTb = tb;
            _lblAktif.Text = tb == _txtUsd
                ? Dil.MetinCevir("Aktif: USD")
                : Dil.MetinCevir("Aktif: EUR");
        }

        private void TusaBas(string cap)
        {
            if (_aktifTb == null)
                return;

            if (cap == "⌫")
            {
                var t = _aktifTb.Text ?? "";
                if (t.Length > 0)
                    _aktifTb.Text = t.Substring(0, t.Length - 1);
                return;
            }

            if (cap == ",")
            {
                var t = _aktifTb.Text ?? "";
                if (t.IndexOf(',') >= 0)
                    return;
                if (t.Length == 0)
                    _aktifTb.Text = "0,";
                else
                    _aktifTb.Text = t + ",";
                return;
            }

            if (cap.Length == 1 && cap[0] >= '0' && cap[0] <= '9')
            {
                var t = _aktifTb.Text ?? "";
                if (t.Length >= 14)
                    return;
                var virgul = t.IndexOf(',');
                if (virgul >= 0 && t.Length - virgul - 1 >= 6)
                    return;
                _aktifTb.Text = t + cap[0];
            }
        }

        private void YukleKurAlanlari()
        {
            try
            {
                string t = DateTime.Now.ToString("yyyy-MM-dd 00:00:00");
                string u = baglanti.SqlSonucu(
                    "select kur_deger from kur_tbl where kur_fyt_brm_id='3' and kur_tarih='" + t + "'");
                string e = baglanti.SqlSonucu(
                    "select kur_deger from kur_tbl where kur_fyt_brm_id='4' and kur_tarih='" + t + "'");
                if (!string.IsNullOrEmpty(u))
                    _txtUsd.Text = u.Replace(".", ",");
                if (!string.IsNullOrEmpty(e))
                    _txtEur.Text = e.Replace(".", ",");
            }
            catch
            {
            }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            string us = _txtUsd.Text.Trim().Replace(",", ".");
            string es = _txtEur.Text.Trim().Replace(",", ".");
            decimal usd;
            decimal eur;
            if (!decimal.TryParse(us, NumberStyles.Any, CultureInfo.InvariantCulture, out usd) ||
                !decimal.TryParse(es, NumberStyles.Any, CultureInfo.InvariantCulture, out eur))
            {
                MessageBox.Show(
                    Dil.MetinCevir("Geçerli sayı girin."),
                    Text,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (usd <= 0 || eur <= 0)
            {
                MessageBox.Show(
                    Dil.MetinCevir("Kurlar 0'dan büyük olmalı."),
                    Text,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var cn = new SqlConnection(baglanti.adres2()))
                {
                    cn.Open();
                    using (var cmd = new SqlCommand(@"
UPDATE kur_tbl SET kur_deger = @usd WHERE kur_fyt_brm_id = 3 AND kur_tarih = @tarih;
IF @@ROWCOUNT = 0
    INSERT INTO kur_tbl (kur_fyt_brm_id, kur_tarih, kur_deger) VALUES (3, @tarih, @usd);
UPDATE kur_tbl SET kur_deger = @eur WHERE kur_fyt_brm_id = 4 AND kur_tarih = @tarih;
IF @@ROWCOUNT = 0
    INSERT INTO kur_tbl (kur_fyt_brm_id, kur_tarih, kur_deger) VALUES (4, @tarih, @eur);
", cn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@usd", SqlDbType.Decimal)
                        {
                            Precision = 18,
                            Scale = 6,
                            Value = usd
                        });
                        cmd.Parameters.Add(new SqlParameter("@eur", SqlDbType.Decimal)
                        {
                            Precision = 18,
                            Scale = 6,
                            Value = eur
                        });
                        cmd.Parameters.Add(new SqlParameter("@tarih", SqlDbType.DateTime) { Value = DateTime.Today });
                        cmd.CommandTimeout = 15;
                        cmd.ExecuteNonQuery();
                    }
                }

                if (_onSaved != null)
                    _onSaved();
                MessageBox.Show(
                    Dil.MetinCevir("Kurlar kaydedildi."),
                    Text,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Dil.MetinCevir("Kayıt hatası: ") + ex.Message,
                    Text,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}

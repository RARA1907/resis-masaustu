using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace RESISFRONT
{
    /// <summary>
    /// Hızlı satış: açılışta çalışma alanını doldurur; tasarım çözünürlüğü (1220×811) ile
    /// mevcut istemci boyutuna göre kontrolleri orantılı ölçekler.
    /// </summary>
    public partial class frmHizliSatis
    {
        private const int HizliDesignClientW = 1220;
        private const int HizliDesignClientH = 811;

        private Dictionary<Control, Rectangle> _hizliLayoutBounds;
        private Dictionary<ColumnHeader, int> _hizliListUrunColWidths;
        private Dictionary<ColumnHeader, int> _hizliListTabakColWidths;
        private Font _hizliListUrunFontBase;
        private Font _hizliListTabakFontBase;
        private Font _hizliListUrunFontScaled;
        private Font _hizliListTabakFontScaled;
        private bool _hizliFullscreenReady;

        private void InitializeHizliFullscreenLayout()
        {
            if (_hizliFullscreenReady)
                return;

            AutoSize = false;
            MinimumSize = new Size(900, 600);

            _hizliLayoutBounds = new Dictionary<Control, Rectangle>();
            CaptureControlBoundsRecursive(this, _hizliLayoutBounds);

            _hizliListUrunColWidths = new Dictionary<ColumnHeader, int>();
            if (listUrun != null)
            {
                _hizliListUrunFontBase = (Font)listUrun.Font.Clone();
                foreach (ColumnHeader ch in listUrun.Columns)
                    _hizliListUrunColWidths[ch] = ch.Width;
            }

            _hizliListTabakColWidths = new Dictionary<ColumnHeader, int>();
            if (listTabak != null)
            {
                _hizliListTabakFontBase = (Font)listTabak.Font.Clone();
                foreach (ColumnHeader ch in listTabak.Columns)
                    _hizliListTabakColWidths[ch] = ch.Width;
            }

            WindowState = FormWindowState.Maximized;
            ApplyHizliFullscreenLayout();

            Resize += HizliFullscreen_Resize;
            _hizliFullscreenReady = true;
        }

        private static void CaptureControlBoundsRecursive(Control parent, Dictionary<Control, Rectangle> map)
        {
            foreach (Control c in parent.Controls)
            {
                map[c] = new Rectangle(c.Left, c.Top, c.Width, c.Height);
                CaptureControlBoundsRecursive(c, map);
            }
        }

        private void HizliFullscreen_Resize(object sender, EventArgs e)
        {
            if (!_hizliFullscreenReady || WindowState == FormWindowState.Minimized)
                return;
            ApplyHizliFullscreenLayout();
        }

        private void ApplyHizliFullscreenLayout()
        {
            if (_hizliLayoutBounds == null || _hizliLayoutBounds.Count == 0)
                return;

            int cw = ClientSize.Width;
            int ch = ClientSize.Height;
            if (cw < 1 || ch < 1)
                return;

            float sx = cw / (float)HizliDesignClientW;
            float sy = ch / (float)HizliDesignClientH;
            sx = Math.Max(0.62f, Math.Min(sx, 2.6f));
            sy = Math.Max(0.62f, Math.Min(sy, 2.6f));

            float fontFactor = Math.Max(0.72f, Math.Min(Math.Min(sx, sy), 1.65f));

            SuspendLayout();
            try
            {
                foreach (var kv in _hizliLayoutBounds)
                {
                    var c = kv.Key;
                    if (c == null || c.IsDisposed)
                        continue;
                    var r = kv.Value;
                    int nw = Math.Max(1, (int)Math.Round(r.Width * sx));
                    int nh = Math.Max(1, (int)Math.Round(r.Height * sy));
                    int nx = (int)Math.Round(r.X * sx);
                    int ny = (int)Math.Round(r.Y * sy);
                    c.SetBounds(nx, ny, nw, nh, BoundsSpecified.All);
                }

                if (_hizliListUrunFontBase != null)
                {
                    _hizliListUrunFontScaled?.Dispose();
                    _hizliListUrunFontScaled = new Font(
                        _hizliListUrunFontBase.FontFamily,
                        _hizliListUrunFontBase.Size * fontFactor,
                        _hizliListUrunFontBase.Style);
                    if (listUrun != null)
                        listUrun.Font = _hizliListUrunFontScaled;
                }

                if (_hizliListTabakFontBase != null)
                {
                    _hizliListTabakFontScaled?.Dispose();
                    _hizliListTabakFontScaled = new Font(
                        _hizliListTabakFontBase.FontFamily,
                        _hizliListTabakFontBase.Size * fontFactor,
                        _hizliListTabakFontBase.Style);
                    if (listTabak != null)
                        listTabak.Font = _hizliListTabakFontScaled;
                }

                if (listUrun != null && _hizliListUrunColWidths != null)
                {
                    foreach (var kv in _hizliListUrunColWidths)
                    {
                        if (kv.Key == null)
                            continue;
                        kv.Key.Width = Math.Max(0, (int)Math.Round(kv.Value * sx));
                    }
                }

                if (listTabak != null && _hizliListTabakColWidths != null)
                {
                    foreach (var kv in _hizliListTabakColWidths)
                    {
                        if (kv.Key == null)
                            continue;
                        kv.Key.Width = Math.Max(0, (int)Math.Round(kv.Value * sx));
                    }
                }

                HizliApplyScaledFontToKategoriVeUrunButonlari();
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        /// <summary>
        /// Kategori / ürün ızgarası, alt şerit ve diğer tüm butonlarda yazı boyutunu buton yüksekliğiyle orantılar.
        /// </summary>
        private void HizliApplyScaledFontToKategoriVeUrunButonlari()
        {
            if (pnListe != null)
            {
                foreach (Control c in pnListe.Controls)
                {
                    if (!(c is Button btn) || btn.IsDisposed)
                        continue;
                    btn.Font = new Font("Arial", 11.25F, FontStyle.Bold);
                    btn.Size = new Size(130, 72);
                }
            }
            if (pnListe != null)
                RelayoutFlowButtons(pnListe, 130, 72, 10, 10, 5);

            if (pnlurun != null)
            {
                foreach (Control c in pnlurun.Controls)
                {
                    if (!(c is Button btn) || btn.IsDisposed)
                        continue;
                    btn.Font = new Font("Arial", 10.5F, FontStyle.Bold);
                    btn.Size = new Size(130, 96);
                }
                RelayoutFlowButtons(pnlurun, 130, 96, 10, 10, 5);
            }

            HizliApplyScaledFontToButtonsRecursiveSkip(this, pnListe, pnlurun, 9.5f, 28f, 0.11f);
        }

        private static void HizliApplyScaledFontToPanelButtons(Control panel, float minPt, float maxPt, float heightRatio)
        {
            if (panel == null)
                return;
            foreach (Control c in panel.Controls)
            {
                if (!(c is Button btn) || btn.IsDisposed)
                    continue;
                HizliTryApplyScaledButtonFont(btn, minPt, maxPt, heightRatio);
            }
        }

        /// <summary>
        /// Kategori/ürün panellerinin içi dışında kalan tüm butonlar (alt ödeme şeridi, yan menü, klavye vb.).
        /// </summary>
        private static void HizliApplyScaledFontToButtonsRecursiveSkip(
            Control parent,
            Control skipKategoriPanel,
            Control skipUrunPanel,
            float minPt,
            float maxPt,
            float heightRatio)
        {
            if (parent == null)
                return;
            foreach (Control c in parent.Controls)
            {
                if (c == skipKategoriPanel || c == skipUrunPanel)
                    continue;
                if (c is Button btn && !btn.IsDisposed)
                    HizliTryApplyScaledButtonFont(btn, minPt, maxPt, heightRatio);
                if (c.Controls.Count > 0)
                    HizliApplyScaledFontToButtonsRecursiveSkip(c, skipKategoriPanel, skipUrunPanel, minPt, maxPt, heightRatio);
            }
        }

        private static void HizliTryApplyScaledButtonFont(Button btn, float minPt, float maxPt, float heightRatio)
        {
            Font old = btn.Font;
            if (old == null)
                return;
            float h = Math.Max(18f, btn.Height);
            float pt = Math.Max(minPt, Math.Min(maxPt, h * heightRatio));
            if (Math.Abs(old.Size - pt) < 0.35f)
                return;
            try
            {
                var nf = new Font(old.FontFamily, pt, old.Style, GraphicsUnit.Point);
                btn.Font = nf;
                old.Dispose();
            }
            catch
            {
                // bozuk FontFamily vb.
            }
        }

        /// <summary>
        /// Dinamik oluşturulan ürün butonları açılışta <see cref="_hizliLayoutBounds"/> içine alınmadığından
        /// çözünürlük ölçeklemesi uygulanmıyordu. Panel temizlenmeden önce eski kayıtları silinir;
        /// yeni kontroller eklendikten sonra <see cref="HizliRegisterDynamicControl"/> + <see cref="HizliApplyLayoutIfReady"/> çağrılır.
        /// </summary>
        private void HizliUnregisterPanelChildren(Control panel)
        {
            if (panel == null || _hizliLayoutBounds == null || _hizliLayoutBounds.Count == 0)
                return;
            var snapshot = new List<Control>(panel.Controls.Count);
            foreach (Control c in panel.Controls)
                snapshot.Add(c);
            foreach (Control c in snapshot)
                _hizliLayoutBounds.Remove(c);
        }

        private void HizliRegisterDynamicControl(Control c)
        {
            if (c == null || _hizliLayoutBounds == null)
                return;
            _hizliLayoutBounds[c] = new Rectangle(c.Left, c.Top, c.Width, c.Height);
        }

        private void HizliApplyLayoutIfReady()
        {
            if (_hizliFullscreenReady)
                ApplyHizliFullscreenLayout();
        }

        private void DisposeHizliFullscreenResources()
        {
            Resize -= HizliFullscreen_Resize;
            _hizliListUrunFontScaled?.Dispose();
            _hizliListUrunFontScaled = null;
            _hizliListTabakFontScaled?.Dispose();
            _hizliListTabakFontScaled = null;
            _hizliListUrunFontBase?.Dispose();
            _hizliListUrunFontBase = null;
            _hizliListTabakFontBase?.Dispose();
            _hizliListTabakFontBase = null;
            _hizliLayoutBounds?.Clear();
            _hizliListUrunColWidths?.Clear();
            _hizliListTabakColWidths?.Clear();
        }
    }
}

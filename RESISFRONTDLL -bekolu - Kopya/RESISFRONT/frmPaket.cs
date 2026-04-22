

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Drawing.Printing;
using System.Drawing.Drawing2D;
using System.Drawing.Design;
using System.Diagnostics;
using System.Threading;
using System.IO;
using System.Linq;
using System.ComponentModel;
using System.Media;
using System.IO.Ports;
using System.Runtime.InteropServices;
namespace RESISFRONT
{
    public partial class frmPaket : Form
    {
        public frmPaket()
        {
            InitializeComponent();
            Shown += FrmPaket_Shown;
            Resize += FrmPaket_Resize;
            ResizeEnd += FrmPaket_ResizeEnd;
            PaketTabBasliklariGizle();
            if (tabForm != null)
                tabForm.SelectedIndexChanged += TabForm_SelectedIndexChanged;
        }

        private bool _klavyeAcildi = false;

        private void txtAd_Click(object sender, EventArgs e)
        {
            AcKlawye((TextBox)sender);
        }

        private void AcKlawye(TextBox hedef)
        {
            if (_klavyeAcildi)
                return;
            _klavyeAcildi = true;
            try
            {
                frmAnaForm.ozellikekle = hedef.Text;
                frmKlawye frm = new frmKlawye();
                frm.ShowDialog();
                if (frm.DialogResult == DialogResult.OK)
                {
                    hedef.Text = frmAnaForm.ozellikekle;
                    frmAnaForm.ozellikekle = "";
                }
            }
            finally
            {
                _klavyeAcildi = false;
            }
        }

        private void TabForm_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabForm.SelectedTab == tabIki)
            {
                if (pnListe != null)
                    RelayoutFlowButtons(pnListe, 130, 72, 10, 10, 5);
                if (pnlurun != null)
                    RelayoutFlowButtons(pnlurun, 130, 96, 10, 10, 5);
            }
            if (_paketIlkLayoutKaydi)
                PaketPastelUygula(_paketSonFontScale);
        }

      

        string adisim;
        public static string ozelfiyatadet = "";
        public static string sip_temp_sira = "0";
        public static string bekle = "0";
        private string porsiyondur = "0";
        public static string gelenTelefonNo = "";
        public static string yeniTelefonNo = "";
        private string urunFiyatBilgi, artiDurum, tempUrunId = "";
        public static string kategoriId = "0";
        public static string urunId = "0";
        public static string urunAd = "";
        public static string sip_temp_id, ekleme, deger1, procedureIci = "";
        public double tutar, tutar2;
        public double ilkfiyat, ekfiyat=0;
        private string happy, satisFiyat = "0";
        public string kacAdet = "0";
        bool ustSecildi = false;
        bool altSecildi = false;
        string secilenUstKayitId = "";
        private string SecilenOdemeTip = "1";
        private string SecilenKaynakId = "0";
        private DataTable krediTbl = new DataTable();
        private DataTable cekTbl = new DataTable();
        private DataTable musteriTbl = new DataTable();
        private DataTable kuryeTbl = new DataTable();
        private string musteriId = "0";
        private string adkul, pkuver, pgarson, masaadi, garsonadi, pmasa, pindirim, x2, y1, y2,pors,porsiyonmu;//ilkay
        private static int y;
        public static string siparisno, gonderimtipi, yazdirmasekli, kategori, printeradi, adadi, ad, musterikod;//ilkay
        public static string yetki, kuver, garsonAd, kuverSayi, simdi, masaAcilisSaat, adisyonDeger,atananyazici = "";
        public static string aktifMasaId, aktifMasaAd, aktifMasaId2 = "";
        private string MasaAcik, AdisyonAcik = "HAYIR";
        private string printerAd = "";
        private string kampanya = "0";
        private string kampanyasizTutar = "0";
        private string BarkodUrunKod, BarkodUrunKilo;
        private string deger = "";
        private string miktar = "";
        private string durum = "";
        string sonyazici = "";
        private string suankiprinter="";
        private string onbasimkontrol = "0";
        private string devamkontrol = "";
        private static decimal indirimtutarivar = 0;

        private Size _paketRefClient;
        private readonly Dictionary<Control, Rectangle> _paketBounds = new Dictionary<Control, Rectangle>();
        private readonly Dictionary<ColumnHeader, int> _paketColW = new Dictionary<ColumnHeader, int>();
        private bool _paketIlkLayoutKaydi;
        private ImageList _paketListeSatirImgList;
        private float _paketLayoutScale = 1f;
        private float _paketSonFontScale = 1f;
        private int _paketPastelRenkSirasi;

        private void FrmPaket_ResizeEnd(object sender, EventArgs e)
        {
            if (_paketIlkLayoutKaydi)
                PaketOrantiliYerles();
        }

        /// <summary>Kategori / ürün butonlarını panel genişliğine göre sütunlar halinde yeniden yerleştirir. maxColumns: 0 = sınır yok.</summary>
        private static void RelayoutFlowButtons(Panel panel, int minBtnWidth, int minBtnHeight, int padding, int gap, int maxColumns = 0)
        {
            var buttons = panel.Controls.OfType<Button>().OrderBy(b => b.TabIndex).ToList();
            if (buttons.Count == 0)
                return;
            int innerW = Math.Max(minBtnWidth, panel.ClientSize.Width - 2 * padding);
            int cols = Math.Max(1, (innerW + gap) / (minBtnWidth + gap));
            if (maxColumns > 0)
                cols = Math.Min(cols, maxColumns);
            int btnW = (innerW - gap * (cols - 1)) / cols;
            while (btnW < 52 && cols > 1)
            {
                cols--;
                btnW = (innerW - gap * (cols - 1)) / cols;
            }
            int btnH = minBtnHeight;
            int rows = (buttons.Count + cols - 1) / cols;
            int contentH = padding * 2 + rows * btnH + Math.Max(0, rows - 1) * gap;
            panel.AutoScrollMinSize = new Size(0, contentH);

            int wCell = Math.Max(52, btnW);
            for (int i = 0; i < buttons.Count; i++)
            {
                int col = i % cols;
                int row = i / cols;
                var btn = buttons[i];
                btn.Size = new Size(wCell, btnH);
                btn.Location = new Point(padding + col * (wCell + gap), padding + row * (btnH + gap));
            }
        }

        private void FrmPaket_Shown(object sender, EventArgs e)
        {
            RelayoutFlowButtons(pnListe, 130, 72, 10, 10, 5);
            RelayoutFlowButtons(pnlurun, 130, 96, 10, 10, 5);
        }

        private void FrmPaket_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized)
                return;
            RelayoutFlowButtons(pnListe, 130, 72, 10, 10, 5);
            RelayoutFlowButtons(pnlurun, 130, 96, 10, 10, 5);
        }

        private void PaketSinirlariKaydet(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                _paketBounds[c] = c.Bounds;
                if (c.Controls.Count > 0)
                    PaketSinirlariKaydet(c);
            }
        }

        private void PaketListeSutunGenislikleriniKaydet()
        {
            void Walk(Control p)
            {
                foreach (Control c in p.Controls)
                {
                    if (c is ListView lv)
                    {
                        foreach (ColumnHeader col in lv.Columns)
                        {
                            if (!_paketColW.ContainsKey(col))
                                _paketColW[col] = col.Width;
                        }
                    }
                    if (c.Controls.Count > 0)
                        Walk(c);
                }
            }
            Walk(this);
        }

        private void PaketOrantiliYerles()
        {
            if (!_paketIlkLayoutKaydi || _paketRefClient.Width < 1 || _paketRefClient.Height < 1)
                return;
            float sx = ClientSize.Width / (float)_paketRefClient.Width;
            float sy = ClientSize.Height / (float)_paketRefClient.Height;
            sx = Math.Max(0.45f, Math.Min(sx, 3f));
            sy = Math.Max(0.45f, Math.Min(sy, 3f));
            _paketLayoutScale = (sx + sy) / 2f;

            void Uygula(Control parent)
            {
                foreach (Control c in parent.Controls)
                {
                    if (_paketBounds.TryGetValue(c, out Rectangle r))
                    {
                        int w = Math.Max(4, (int)Math.Round(r.Width * sx));
                        int h = Math.Max(4, (int)Math.Round(r.Height * sy));
                        int x = (int)Math.Round(r.X * sx);
                        int y = (int)Math.Round(r.Y * sy);
                        c.Bounds = new Rectangle(x, y, w, h);
                    }
                    if (c.Controls.Count > 0)
                        Uygula(c);
                }
            }
            Uygula(this);

            // Başlık şeridi ve sekme alanı tam genişlik/yükseklik — ayrı sx/sy yuvarlaması altta boşluk bırakabiliyordu.
            if (panel9 != null)
                panel9.SetBounds(0, 0, ClientSize.Width, panel9.Height);
            if (panel9 != null && pnForm != null)
            {
                int ust = panel9.Bottom;
                pnForm.SetBounds(0, ust, ClientSize.Width, Math.Max(1, ClientSize.Height - ust));
            }
            if (pnForm != null && tabForm != null)
            {
                tabForm.SetBounds(0, 0, Math.Max(1, pnForm.ClientSize.Width), Math.Max(1, pnForm.ClientSize.Height));
            }

            foreach (var kv in _paketColW)
                kv.Key.Width = Math.Max(0, (int)Math.Round(kv.Value * sx));

            float fontScale = Math.Max(0.55f, Math.Min(1.65f, Math.Min(sx, sy)));
            _paketSonFontScale = fontScale;
            PaketPastelUygula(fontScale);
            PaketListeSatirYukseklikleriniUygula();
        }

        private void PaketTabBasliklariGizle()
        {
            if (tabForm == null || tabForm.TabCount == 0)
                return;
            tabForm.Appearance = TabAppearance.FlatButtons;
            tabForm.SizeMode = TabSizeMode.Fixed;
            tabForm.ItemSize = new Size(0, 1);
            tabForm.Multiline = false;
        }

        private void PaketPastelUygula(float fontScale)
        {
            BackColor = Color.FromArgb(240, 244, 250);
            float fp = Math.Max(8f, 10.5f * fontScale);

            if (panel9 != null)
            {
                panel9.BackColor = Color.FromArgb(54, 74, 96);
                if (label69 != null)
                    label69.ForeColor = Color.FromArgb(248, 250, 252);
            }
            if (tabForm != null)
            {
                tabForm.BackColor = Color.FromArgb(248, 251, 255);
            }
            if (pnKlavye != null)
                pnKlavye.BackColor = Color.FromArgb(248, 250, 252);

            Color[] rPal =
            {
                Color.FromArgb(200, 228, 238), Color.FromArgb(210, 224, 245), Color.FromArgb(228, 218, 240),
                Color.FromArgb(255, 228, 210), Color.FromArgb(200, 236, 215), Color.FromArgb(245, 230, 235),
            };
            _paketPastelRenkSirasi = 0;

            void GrupVePanel(Control c)
            {
                if (c is GroupBox gb)
                {
                    gb.BackColor = Color.FromArgb(248, 251, 255);
                    gb.ForeColor = Color.FromArgb(40, 45, 55);
                }
                else if (c is TabPage tp)
                {
                    tp.BackColor = Color.FromArgb(252, 253, 255);
                }
                else if (c is Panel p && p != panel9 && p != pnKlavye)
                {
                    if (ReferenceEquals(p, pnListe) || ReferenceEquals(p, pnlurun))
                    {
                        p.BackColor = Color.FromArgb(236, 241, 247);
                    }
                    else if (p.Parent == tabBir || p.Parent == tabIki || p.Parent == tabForm || p.Parent is GroupBox || p.Parent == pnUst)
                        p.BackColor = Color.FromArgb(252, 253, 255);
                }
            }

            void ListeStil(ListView lv)
            {
                if (lv == null)
                    return;
                lv.BackColor = Color.White;
                lv.BorderStyle = BorderStyle.FixedSingle;
                lv.Font = new Font("Segoe UI", Math.Max(9f, 11f * fontScale), FontStyle.Regular, GraphicsUnit.Point);
            }

            void ButonPastel(Button b)
            {
                if (b == null)
                    return;
                // Kategori / ürün ızgarası veritabanından; renkleri PaketDinamik* belirler, pastele karışma.
                if (b.Parent == pnListe || b.Parent == pnlurun)
                    return;
                // Görünmeyen sekmedeki butonlar da boyanmalı; aksi halde tasarımcı kırmızısı kalır.
                b.BackgroundImage = null;
                b.BackgroundImageLayout = ImageLayout.None;
                b.Image = null;
                b.TextImageRelation = TextImageRelation.Overlay;
                Color arka = rPal[_paketPastelRenkSirasi++ % rPal.Length];
                if (b == btnCikis || b == btnCikis2 || b == btnOdemeIptal || b == btnKalemSil || b == btnYeniSiparis || b == button37)
                    arka = PastelTouchKlavye.CikisPastel;
                else if (b == btnHesapKapat || b == btnNakit || b == btnKredi || b == btnCek || b == btnOdemeTamam)
                    arka = PastelTouchKlavye.GuncellePastel;
                PastelTouchKlavye.ButonPastel(b, b.Text, arka, fp);
            }

            void MetinVeAcilirKutu(Control c)
            {
                float fMetin = Math.Max(10.25f, 11f * fontScale);
                int minTb = Math.Max(28, (int)Math.Round(30 * fontScale));
                int minCb = Math.Max(26, (int)Math.Round(28 * fontScale));
                if (c is TextBox tb)
                {
                    if (!ReferenceEquals(tb, txtAdet))
                    {
                        if (txtfiyatbelirt == null || !ReferenceEquals(tb, txtfiyatbelirt))
                            tb.Font = new Font("Segoe UI", fMetin, FontStyle.Regular, GraphicsUnit.Point);
                        if (tb.Height < minTb)
                            tb.Height = minTb;
                    }
                }
                else if (c is ComboBox cb)
                {
                    cb.Font = new Font("Segoe UI", Math.Max(10f, 10.5f * fontScale), FontStyle.Regular, GraphicsUnit.Point);
                    if (cb.Height < minCb)
                        cb.Height = minCb;
                }
                else if (txtfiyatbelirt != null && ReferenceEquals(c, txtfiyatbelirt) && c.Height < minTb)
                {
                    c.Height = minTb;
                }
            }

            void Gez(Control parent)
            {
                foreach (Control c in parent.Controls)
                {
                    GrupVePanel(c);
                    if (c is ListView lv)
                        ListeStil(lv);
                    else if (c is Button bb)
                        ButonPastel(bb);
                    else
                        MetinVeAcilirKutu(c);
                    if (c.Controls.Count > 0)
                        Gez(c);
                }
            }
            Gez(this);

            ListeStil(listMusteri);
            ListeStil(listPaketListe);
            ListeStil(listUrun);
            ListeStil(listTabak);
            ListeStil(listGelenArama);
            ListeStil(listMusteriPaketListe);
            ListeStil(listMusteriPaketIcerik);
        }

        private void PaketListeSatirYukseklikleriniUygula()
        {
            int h = Math.Max(44, Math.Min(64, (int)Math.Round(36 * _paketLayoutScale + 18)));
            if (_paketListeSatirImgList == null || _paketListeSatirImgList.ImageSize.Height != h)
            {
                if (_paketListeSatirImgList != null)
                {
                    foreach (ListView lv in new[]
                    {
                        listMusteri, listPaketListe, listUrun, listTabak, listGelenArama,
                        listMusteriPaketListe, listMusteriPaketIcerik, listView1, listView2
                    })
                    {
                        if (lv != null)
                            lv.SmallImageList = null;
                    }
                    _paketListeSatirImgList.Dispose();
                }
                _paketListeSatirImgList = new ImageList { ImageSize = new Size(1, h), ColorDepth = ColorDepth.Depth32Bit };
                _paketListeSatirImgList.Images.Add(new Bitmap(1, h));
            }
            foreach (ListView lv in new[]
            {
                listMusteri, listPaketListe, listUrun, listTabak, listGelenArama,
                listMusteriPaketListe, listMusteriPaketIcerik, listView1, listView2
            })
            {
                if (lv == null)
                    continue;
                lv.SmallImageList = _paketListeSatirImgList;
                foreach (ListViewItem it in lv.Items)
                    it.ImageIndex = 0;
            }
        }

        private Size PaketListUrunBoyutu(int genislikRef, int yukseklikRef)
        {
            return new Size(
                Math.Max(120, (int)Math.Round(genislikRef * _paketLayoutScale)),
                Math.Max(80, (int)Math.Round(yukseklikRef * _paketLayoutScale)));
        }

        /// <summary>Kategori ızgarası — frmHizliSatis ile aynı Coral (sabit tema zorlaması yok).</summary>
        private static void PaketDinamikKategoriButonStil(Button btn)
        {
            btn.BackColor = Color.Coral;
            btn.ForeColor = Color.Black;
            btn.FlatStyle = FlatStyle.Flat;
            btn.UseVisualStyleBackColor = false;
        }

        /// <summary>Ürün ızgarası — frmHizliSatis ile aynı Turquoise.</summary>
        private static void PaketDinamikUrunButonStil(Button btn)
        {
            btn.BackColor = Color.Turquoise;
            btn.ForeColor = Color.Black;
            btn.FlatStyle = FlatStyle.Flat;
            btn.UseVisualStyleBackColor = false;
        }

        private void btnYeniSiparis_Click(object sender, EventArgs e)
        {   
            button1.Visible = false;
            button39.Visible = false;
         
            
            if (listMusteri.SelectedItems.Count == 0)
            {
                MessageBox.Show(Dil.MetinCevir("MUSTERI_SECMELISINIZ"),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                return;
            }

            musteriId = listMusteri.SelectedItems[0].SubItems[0].Text;
            lblSecilenMusteriAd.Text = listMusteri.SelectedItems[0].SubItems[2].Text;
            YeniSatis();
            tabForm.SelectedTab = tabIki;
            // Panel boyutlarını yenile
            if (pnListe != null)
                RelayoutFlowButtons(pnListe, 130, 72, 10, 10, 5);
            if (pnlurun != null)
                RelayoutFlowButtons(pnlurun, 130, 96, 10, 10, 5);
            label67.Visible = false;
            txtBarkod.Visible = false;
            
           // button1.Visible = false;
           // button40.Visible = false;
            
        }
        private void sehirYukle()
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.Parameters.Clear();
            sqlCmd.CommandText = "select tnm_alt_id,arg1 from tbl_tanim_alt where tnm_alt_tanim_id='3' and tnm_alt_durum='1' order by arg1 asc";
            sehirTbl.Clear();
          //  DataRow satirSehir = sehirTbl.NewRow(); // datatable boş satır ekleme
            //sehirTbl.Rows.Add(satirSehir);
            adapte.Fill(sehirTbl);
            

            //			komutIslem.CommandText="select tnm_alt_id,arg1 from tbl_tanim_alt where tnm_alt_tanim_id='3' and tnm_alt_durum='1' order by arg1";
            ////sehirTbl2.Clear();
            ////satirSehir = sehirTbl2.NewRow(); // datatable boş satır ekleme
            ////sehirTbl2.Rows.Add(satirSehir);
            ////adapte.Fill(sehirTbl2);

            ////sehirTbl3.Clear();
            ////satirSehir = sehirTbl3.NewRow(); // datatable boş satır ekleme
            ////sehirTbl3.Rows.Add(satirSehir);
            ////adapte.Fill(sehirTbl3);
        }
        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCikis2_Click(object sender, EventArgs e)
        {
            frmAnaForm.adisyonNo = lblAdisyonNo.Text;
            if (listUrun.Items.Count > 0)
            {
               // MessageBox.Show("Adisyonlu Kapatılıyor.");
                this.Close();
            }
            else
            {
                //MessageBox.Show("Adisyon Temizleniyor");
                baglanti.AdisyonKapa(frmAnaForm.adisyonNo);
                this.Close();

            }
        }

        private void btnListeAc_Click(object sender, EventArgs e)
        {
            PaketSiparisDoldur();
            tabForm.SelectedTab = tabBir;
            musteriId = "0";
            listMusteri.SelectedItems.Clear();
        }

        private void frmPaket_Load(object sender, EventArgs e)
        {
            frmAnaForm.formacikmi = "1";
            Kutuphane.TumKontrolleriCevir(this.Controls);
            sqlCon.ConnectionString = baglanti.adres2();
            //////label68.Text="Adisyon No: "+frmAnaForm.adisyonNo;
            frmAnaForm.CallerIdEkranKucult();
          //  callerId2.Start();
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            //txtBarkod.Focus();
            if (frmAnaForm.krediAyrintili == true)
            {
                #region KREDİ KARTI TABLOSU
                DataColumn clmnKredi1 = new DataColumn();
                clmnKredi1.ColumnName = "id";
                DataColumn clmnKredi2 = new DataColumn();
                clmnKredi2.ColumnName = "ad";
                krediTbl.Columns.Add(clmnKredi1);
                krediTbl.Columns.Add(clmnKredi2);
                cmbBanka.DataSource = krediTbl;
                cmbBanka.DisplayMember = "ad";
                cmbBanka.ValueMember = "id";
                #endregion
            }
            if (frmAnaForm.cekAyrintili == true)
            {
                #region ÇEK TABLOSU
                DataColumn clmnCek1 = new DataColumn();
                clmnCek1.ColumnName = "id";
                DataColumn clmnCek2 = new DataColumn();
                clmnCek2.ColumnName = "ad";
                cekTbl.Columns.Add(clmnCek1);
                cekTbl.Columns.Add(clmnCek2);
                cmbCek.DataSource = cekTbl;
                cmbCek.DisplayMember = "ad";
                cmbCek.ValueMember = "id";
                #endregion
            }
            #region MÜŞTERİ TABLOSU
            DataColumn clmnMusteri1 = new DataColumn();
            clmnMusteri1.ColumnName = "id";
            DataColumn clmnMusteri2 = new DataColumn();
            clmnMusteri2.ColumnName = "ad";
            musteriTbl.Columns.Add(clmnMusteri1);
            musteriTbl.Columns.Add(clmnMusteri2);
            cmbMusteri.DataSource = musteriTbl;
            cmbMusteri.DisplayMember = "ad";
            cmbMusteri.ValueMember = "id";
            #endregion

            #region KURYE TABLOSU
            DataColumn clmnKurye1 = new DataColumn();
            clmnKurye1.ColumnName = "id";
            DataColumn clmnKurye2 = new DataColumn();
            clmnKurye2.ColumnName = "ad";
            kuryeTbl.Columns.Add(clmnKurye1);
            kuryeTbl.Columns.Add(clmnKurye2);
            cmbKurye.DataSource = kuryeTbl;
            cmbKurye.DisplayMember = "ad";
            cmbKurye.ValueMember = "id";
            #endregion

            MusteriListeDoldur();
            PaketSiparisDoldur();
            if (gelenTelefonNo != "")
            {
                txtTelAra.Text = gelenTelefonNo;
                gelenTelefonNo = "";
            }
            if (yeniTelefonNo != "")
            {
                txtYeniMusTelefon.Text = yeniTelefonNo;
                txtYeniMusAd.Text = "";
                txtYeniMusAdres1.Text = "";
                txtYeniMusAdres2.Text = "";
                txtYeniMusAdres3.Text = "";
                
                yeniTelefonNo = "";
                txtYeniMusAd.Focus();
            }
            else if (yeniTelefonNo == "")
            {
                txtYeniMusAd.Text = "";
                txtYeniMusAdres1.Text = "";
                txtYeniMusAdres2.Text = "";
                txtYeniMusAdres3.Text = "";
                txtYeniMusTelefon.Text = "";
                txtTelAra.Focus();
            }
            if (frmAnaForm.callerIdTakip == true)
            {
                linkCallerId.Visible = true;
            }
            label67.Visible = false;
            txtBarkod.Visible = false;
            txtAdet.Text = "1";
            //////button39.Visible = true;
            //////button40.Visible = true;
            sehirYukle();
            YetkiKontrol();
            kisayolTusYetkileri();

            if (!_paketIlkLayoutKaydi)
            {
                _paketRefClient = ClientSize;
                PaketSinirlariKaydet(this);
                PaketListeSutunGenislikleriniKaydet();
                _paketIlkLayoutKaydi = true;
            }
            WindowState = FormWindowState.Maximized;
            PaketOrantiliYerles();
        }

        private void kisayolTusYetkileri()
        {
            if (frmAnaForm.onyuzkisayol == true)
            {
                btnYarimPor.Enabled = true;
                btnDublePor.Enabled = true;
                btnBirBucukPor.Enabled = true;
                btnArti.Enabled = true;
            }
            else
            {
                btnYarimPor.Enabled = false;
                btnDublePor.Enabled = false;
                btnBirBucukPor.Enabled = false;
                btnArti.Enabled = false;
            }
        }

        private static string kullaniciId;
        private void YetkiKontrol()
        {
            kullaniciId = frmAnaForm.kullaniciId;
            baglanti.kullaniciYetkiKontrolButon(kullaniciId, "6", btnHesapKapat, "2");
            baglanti.kullaniciYetkiKontrolButon(kullaniciId, "8", btnGonder, "2");
            baglanti.kullaniciYetkiKontrolButon(kullaniciId, "11", btnIndirim, "2");
            baglanti.kullaniciYetkiKontrolButon(kullaniciId, "14", btnIade, "2");
             
        }

        private void KategoriDoldur()
        {
            #region PAKET SERVİSTE ÇIKMASI İSTENEN KATEGORİLERİ BUL VE HER BİR KATEGORİ İÇİN BUTON OLUŞTUR
            float ps = _paketLayoutScale <= 0 ? 1f : _paketLayoutScale;
            int LOC_X = (int)Math.Round(5 * ps);
            int LOC_Y = (int)Math.Round(5 * ps);
            int index = 0;

            int Y_artan = (int)Math.Round(110 * ps);
            int X_artan = (int)Math.Round(125 * ps);
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            pnListe.Controls.Clear();
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select Kategori_id,Kategori_Ad from kategori " +
                "where Kategori_Grub='7' and Kategori_goster='1' order by Kategori_Ad";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                #region KOORDİNAT HESAPLA
                if (index % 3 == 0)
                {
                    LOC_X = (int)Math.Round(5 * ps);
                    if (index > 0)
                    {
                        LOC_Y = LOC_Y + Y_artan;
                    }
                }
                else
                {
                    LOC_X = LOC_X + X_artan;
                }
                #endregion
                #region BUTON OLUŞTUR
                Button btn = new Button();
                pnListe.Controls.Add(btn);
                btn.Name = dr["Kategori_id"].ToString();
                btn.Tag = dr["Kategori_id"].ToString();
                btn.Size = new System.Drawing.Size((int)Math.Round(120 * ps), (int)Math.Round(100 * ps));
                btn.Location = new System.Drawing.Point(LOC_X, LOC_Y);
                btn.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold);
                btn.Text = dr["Kategori_Ad"].ToString();
                btn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                btn.AutoEllipsis = true;
                btn.TabIndex = index;
                index++;
                btn.Click += new EventHandler(KategoriSec);
                PaketDinamikKategoriButonStil(btn);
                #endregion
            }
            sqlCon.Close();
            RelayoutFlowButtons(pnListe, 130, 72, 10, 10, 5);
            #endregion
            label67.Visible = true;
            txtBarkod.Visible = true;
            button1.Visible = true;
            txtAdet.Text = "1";
            txtBarkod.Focus();
            //////button39.Visible = true;
            //////button40.Visible = true;
        }

        private void KategoriSec(object sender, System.EventArgs e)
        {
            kategoriId = ((Control)sender).Name.ToString();
            UrunDoldur(kategoriId);
            label67.Visible = true;
            txtBarkod.Visible = true;
            button1.Visible = true;
            txtBarkod.Focus();

        }
        private void UrunDoldur(string ktgrId)
        {
            #region SEÇİLEN KATEGORİYE AİT ÜRÜNLERİ BUL VE HER BİR ÜRÜN İÇİN BUTON OLUŞTUR
            float ps = _paketLayoutScale <= 0 ? 1f : _paketLayoutScale;
            int LOC_X = (int)Math.Round(5 * ps);
            int LOC_Y = (int)Math.Round(5 * ps);
            int index = 0;

            int Y_artan = (int)Math.Round(87 * ps);
            int X_artan = (int)Math.Round(125 * ps);
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
           // pnListe.Controls.Clear();
            pnlurun.Controls.Clear();
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select stk_krt_id,stk_krt_ad from stk_krt_tbl inner join tbl_kategori_urun " +
                "on tbl_kategori_urun_urun_id=stk_krt_id where tbl_kategori_urun_kat_id='" + ktgrId + "' " +
                "and stk_krt_durum='1' order by tbl_kategori_urun_sira_no asc";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                #region KOORDİNAT HESAPLA
                if (index % 3 == 0)
                {
                    LOC_X = (int)Math.Round(5 * ps);
                    if (index > 0)
                    {
                        LOC_Y = LOC_Y + Y_artan;
                    }
                }
                else
                {
                    LOC_X = LOC_X + X_artan;
                }
                #endregion
                #region BUTON OLUŞTUR
                Button btn = new Button();
                pnlurun.Controls.Add(btn);
                btn.Name = dr["stk_krt_id"].ToString();
                btn.Tag = dr["stk_krt_id"].ToString();
                btn.Size = new System.Drawing.Size((int)Math.Round(120 * ps), (int)Math.Round(82 * ps));
                btn.Location = new System.Drawing.Point(LOC_X, LOC_Y);
                btn.Font = new System.Drawing.Font("Arial", 10.5F, System.Drawing.FontStyle.Bold);
                btn.Text = dr["stk_krt_ad"].ToString();
                btn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                btn.AutoEllipsis = true;
                btn.Click += new EventHandler(UrunAl);
                btn.TabIndex = index;
                index++;
                PaketDinamikUrunButonStil(btn);
                #endregion
            }
            sqlCon.Close();
            RelayoutFlowButtons(pnlurun, 130, 96, 10, 10, 5);
            #endregion
            label67.Visible = true;
            txtBarkod.Visible = true;
            button1.Visible = true;
            txtAdet.Text = "1";
            txtBarkod.Focus();
            button39.Visible = true;
          
        }

        private void UrunAl(object sender, System.EventArgs e)
        {
            miktar = txtAdet.Text;
            if (miktar == "")
            {
                miktar = "1";
            }
            else
            {
                miktar = miktar;
            }
            urunId = ((Control)sender).Name.ToString();
            string urunFiyati = "0";
            lblMenu.Text = "0";
            #region My sql ile data bulma

            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select stk_krt_satis_fiyat_1,stk_krt_satis_tur,stk_krt_ad,stk_krt_menu from stk_krt_tbl " +
                "where stk_krt_id='" + urunId + "'";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            if (dr.Read())
            {
                urunFiyati = dr["stk_krt_satis_fiyat_1"].ToString();
                urunAd = dr["stk_krt_ad"].ToString();
                lblMenu.Text = dr["stk_krt_menu"].ToString();
                if (dr["stk_krt_satis_tur"].ToString() == "0")//STK_KRT_TBL TABLOSUNDA SATIŞ TÜR="0" İSE ADET, "1" İSE GRAMAJ
                {
                    if (ekleme == "1")
                    {
                        frmAnaForm.barkodGram = procedureIci;
                        miktar = procedureIci;
                    }
                    else
                    {
                        frmAnaForm.barkodGram = "1";
                    }
                    if (txtAdet.Text.Length > 0)
                    {
                        if (miktar == "")
                        {
                            miktar = "1";
                        }
                        else
                        {
                        }
                        if (procedureIci == "")
                        {
                            procedureIci = "1";
                        }
                        else
                        {

                        }
                        double d1 = Convert.ToDouble(txtAdet.Text);
                        miktar = procedureIci;
                        //int d2 = Convert.ToInt32(miktar);
                        double d2 = Convert.ToDouble(miktar);
                        double sonuc = d1 * d2;
                        frmAnaForm.barkodGram = sonuc.ToString();
                    }
                    miktar = txtAdet.Text;
                    txtAdet.Text = "";
                }

                else
                {
                    frmGramajGiris frm = new frmGramajGiris();
                    frm.ShowDialog();
                }
                if (frmAnaForm.barkodGram != "")
                {
                    happy = "0";
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCmd.CommandText = "select tbl_happy_hour_alt_urun_tutar as fiyat from tbl_happy_hour_ust,tbl_happy_hour_alt " +
                        "where tbl_happy_hour_ust_id=tbl_happy_hour_alt_ust_id " +
                        //"and '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'>=tbl_happy_hour_bas  " +
                        //"and '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'<=tbl_happy_hour_bit " +
                        "and ( getdate() between tbl_happy_hour_bas and tbl_happy_hour_bit )" +
                        "and (" +
                        "convert(datetime,str(datepart(hour,getdate()),2) + ':' + str(datepart(minute,getdate()),2) + ':' + str(datepart(second,getdate()),2))" +
                        " between " +
                        "convert(datetime,str(datepart(hour,tbl_happy_hour_bas),2) + ':' + str(datepart(minute,tbl_happy_hour_bas),2) + ':' + str(datepart(second,tbl_happy_hour_bas),2))" +
                        " and " +
                        "convert(datetime,str(datepart(hour,tbl_happy_hour_bit),2) + ':' + str(datepart(minute,tbl_happy_hour_bit),2) + ':' + str(datepart(second,tbl_happy_hour_bit),2)))" +
                        "and tbl_happy_hour_ust_durum='1' and substring(tbl_happy_hour_alt_islem_tip,3,1)='1' " +
                        "and tbl_happy_hour_alt_urun_id='" + urunId + "'";
                    dr = sqlCmd.ExecuteReader();


                    if (txtfiyatbelirt.Deger != "0")
                    {
                        satisFiyat = Convert.ToString(Convert.ToDouble(txtfiyatbelirt.Deger) * Convert.ToDouble(frmAnaForm.barkodGram)); 
                    }
                    else
                    {
                        satisFiyat = Convert.ToString((Convert.ToDouble(urunFiyati)) * Convert.ToDouble(frmAnaForm.barkodGram));

                    }


                    if (dr.Read())
                    {
                        satisFiyat = Convert.ToString(Convert.ToDouble(dr["fiyat"]) * Convert.ToDouble(frmAnaForm.barkodGram));
                        happy = "1";
                        kampanya = "1";
                    }
                    else
                    {
                        happy = "0";
                        kampanya = "0";
                    }
                    sqlCon.Close();
                    if (happy == "0")
                    {
                     //   satisFiyat = Convert.ToString(Convert.ToDouble(urunFiyati) * Convert.ToDouble(frmAnaForm.barkodGram));
                        kampanyasizTutar = satisFiyat;
                    }
                    else
                    {
                        kampanyasizTutar = Convert.ToString(Convert.ToDouble(urunFiyati) * Convert.ToDouble(frmAnaForm.barkodGram));
                    }
                    //////satisfiyat1 = satisFiyat;

                    ////if (txtfiyatbelirt.Deger != "0")
                    ////      {
                    ////          tutar=Convert.ToDouble(txtfiyatbelirt.Deger);
                    ////      }
                    ////      else
                    ////      {
                    ////         tutar = Convert.ToDouble(txtSatisFiyat.Text);

                    ////      }



                    txtSatisFiyat.Text = satisFiyat;
                    tempUrunId = urunId;
                    if (artiDurum == "0")
                    {
                        UrunEkle(frmAnaForm.barkodGram);
                    }
                    else
                    {
                        UrunEkle_Tabak(frmAnaForm.barkodGram);
                    }
                    ekleme = "0";
                    txtfiyatbelirt.Deger = "0";
                    pnlozelfiyat.Visible = false;
                }

            }
            #endregion
        }
        private void UrunEkle(string eklenen)
        {
            if (miktar == "")
            {
                miktar = "0";
            }
            if (miktar == "0.0")
            {
                miktar = eklenen;
            }
            else
            {
                miktar = miktar;
            }
            int adeti = Convert.ToInt32(miktar);//txtAdet.Text);
            if (adeti < 1)
            {
                MessageBox.Show(Dil.MetinCevir("LUTFEN_ADET_BILGISI_GIRINIZ"));
            }
            else
            {
                if (frmAnaForm.anamiktar != "")
                {
                    miktar = frmAnaForm.anamiktar;
                }
                else
                {

                }
                string sip_temp_id = "";
                double deger1;
                double deger2;
                double ekleme;
                deger = "1";
                Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
                if (procedureIci == "")
                {
                    deger1 = 1;
                    deger2 = Convert.ToDouble(eklenen);
                    ekleme = deger1;
                    //miktar = eklenen;
                    eklenen = ekleme.ToString();
                    deger = deger1.ToString();

                }
                if (procedureIci == "0.5")
                {
                    deger1 = 0.5;
                    deger2 = Convert.ToDouble(eklenen);
                    ekleme = deger1;
                    //miktar = eklenen;
                    eklenen = ekleme.ToString();
                    deger = deger1.ToString();

                }
                if (procedureIci == "1")
                {
                    deger1 = 1;
                    deger2 = Convert.ToDouble(eklenen);
                    ekleme = deger1;
                    //miktar = eklenen;
                    eklenen = ekleme.ToString();
                    deger = deger1.ToString();

                }
                if (procedureIci == "1.5")
                {
                    deger1 = 1.5;
                    deger2 = Convert.ToDouble(eklenen);
                    ekleme = deger1;
                    //miktar = eklenen;
                    eklenen = ekleme.ToString();
                    deger = deger1.ToString();

                }
                if (procedureIci == "2")
                {
                    deger1 = 2;
                    deger2 = Convert.ToDouble(eklenen);
                    ekleme = deger1;
                    //miktar = eklenen;
                    eklenen = ekleme.ToString();
                    deger = deger1.ToString();

                }
                ////////if (Convert.ToInt16(procedureIci) > 2)
                ////////{
                ////////    string dd = procedureIci;
                ////////    deger1 = Convert.ToDouble(dd);
                ////////    deger2 = Convert.ToDouble(eklenen);
                ////////    ekleme = deger1 * deger2;
                ////////    //miktar = eklenen;
                ////////    eklenen = ekleme.ToString();
                ////////    deger = deger1.ToString();

                ////////}
                if (eklenen.Length > 0)
                {
                    kacAdet = eklenen;
                }
                else
                    kacAdet = "1";
                if (frmAnaForm.adisyonNo != "0")
                {
                    #region MASA AÇIK İSE sip_temp_tbl' YE KAYIT EKLE
                    UrunBilgiGetir();
                    double tutar = Convert.ToDouble(txtSatisFiyat.Text);//Convert.ToDouble(satisFiyat) * Convert.ToDouble(kacAdet);
                    #region sip_temp_tbl TABLOSUNA KAYIT
                    baglanti.SipTempTblInsert(frmAnaForm.adisyonNo, tempUrunId, miktar, tutar.ToString(), "0", "0", kategoriId, "0", "0", frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), kampanya, kampanyasizTutar, porsiyondur, deger, sip_temp_sira);//"0"
                    #region GİRİLEN KAYIDIN sip_temp_id DEĞERİNİ BUL
                    //sip_temp_id = baglanti.son_id("sip_temp_tbl", "sip_temp_id");
                    sip_temp_id = baglanti.son_id("sip_temp_tbl where sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "' and sip_temp_stk_krt_id='" + tempUrunId + "'", "sip_temp_id");
                    #endregion
                    #region sip_temp_menu_tbl TABLOSUNA KAYIT
                    if (lblMenu.Text == "1")
                    {
                        baglanti.SipTempMenuTblInsert(tempUrunId, sip_temp_id, frmAnaForm.adisyonNo, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    }
                    #endregion
                    #region İNDİRİM KAMPANYASI VAR İSE SİP_TEMP_KMP_TBL TABLOSUNA YAZ
                    if (kampanya == "1")
                    {
                        baglanti.SipTempKmpTblInsert(sip_temp_id, frmAnaForm.adisyonNo, tempUrunId, "1", "0", "0", "0", frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "0");
                    }
                    #endregion
                    #region SEÇİLEN ÜRÜN İÇİN TANIMLANMIŞ ZORUNLU EK MALZEME (KAMPANYA) VAR MI???
                    ZorunluEkMalzemeVarMi(tempUrunId, sip_temp_id);
                    #endregion
                    #endregion

                    SatisUrunDoldur();
                    #region YENİ TUTAR İÇİN sip_detay_tbl GÜNCELLE
                    SipDetayUpdate();
                    #endregion


                    if (frmAnaForm.AcikMi == "1")
                    {

                        sqlCon.Close();
                        sqlCon.Open();

                        sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@1 WHERE sip_detay_adisyon_no=@3";
                        sqlCom.Parameters.Clear();
                        sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = "0";
                        sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        if (sqlCom.ExecuteNonQuery() < 1)
                        {
                            sqlCon.Close();
                        }
                        else
                        {
                            sqlCon.Close();
                        }
                    }

                    #endregion
                }
                else
                {
                    baglanti.AdisyonAc("2", frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "", "0", "0", "0", "0", "d", "1", "0", "0", "2", musteriId);
                }
                procedureIci = "1";
                txtAdet.Text = "1";
                porsiyondur = "0";
                deger = "1";
                txtBarkod.Focus();
                UrunOzellikAcilacakMi(tempUrunId, sip_temp_id, kategoriId);
                frmAnaForm.anamiktar = "";
                frmAnaForm.barkodGram = "";
            }
        }

        private void UrunOzellikAcilacakMi(string ozellikurunid, string uruntempid, string kategorisiId)
        {
            try
            {
                string islemkontrolno, urunadi = "";
                int sirasi = 0;
                if (sqlCon.State == ConnectionState.Open)
                {
                    sqlCon.Close();
                }
                sqlCon.Open();
                sqlCom.CommandText = "select stk_krt_ad,stk_krt_ozellik_acilsin from stk_krt_tbl where stk_krt_id='" + ozellikurunid + "'";
                SqlDataReader drozellik = sqlCom.ExecuteReader();
                if (drozellik.Read())
                {
                    islemkontrolno = drozellik["stk_krt_ozellik_acilsin"].ToString();
                    urunadi = drozellik["stk_krt_ad"].ToString();
                    if (islemkontrolno == "1")
                    {
                        frmEkOzellik.stk_krt_id = ozellikurunid;
                        frmEkOzellik.sip_temp_id = uruntempid;
                        frmEkOzellik.kategori_id = kategorisiId;
                        frmEkOzellik.kullaniciId = frmAnaForm.kullaniciId;
                        frmEkOzellik.islemTip = "2";
                        frmEkOzellik frm = new frmEkOzellik();
                        frm.lblUrunAd.Text = "";//listUrun.SelectedItems[0].SubItems[1].Text;
                        frm.ShowDialog();
                        SatisUrunDoldur();
                    }
                }
            }
            catch { }
        }

        private void UrunEkle_Tabak(string eklenen)
        {
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            if (deger == "")
            {
                deger = "1";
            }
            if (eklenen.Length > 0)
            {
                kacAdet = eklenen;
            }
            else
            {
                kacAdet = "1";
            }
            if (frmAnaForm.adisyonNo != "0")
            {
                #region MASA AÇIK İSE sip_temp_tbl' YE KAYIT EKLE
                UrunBilgiGetir();

                //satisFiyat = Convert.ToString(Convert.ToDouble(satisfiyat) * Convert.ToDouble(kacadet));
                double tutar = Convert.ToDouble(txtSatisFiyat.Text); //Convert.ToDouble(satisFiyat) * Convert.ToDouble(kacAdet);
                try
                {
                    if (sip_temp_id == "" || sip_temp_id == null)
                    {
                        #region sip_temp_tbl TABLOSUNA KAYIT
                        baglanti.SipTempTblInsert(frmAnaForm.adisyonNo, tempUrunId, "1", "0", "0", "0", kategoriId, "0", "0", frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), kampanya, kampanyasizTutar, porsiyondur, deger, sip_temp_sira);
                        #endregion
                        #region GİRİLEN KAYIDIN sip_temp_id DEĞERİNİ BUL
                        //sip_temp_id = baglanti.son_id("sip_temp_tbl", "sip_temp_id");
                        sip_temp_id = baglanti.son_id("sip_temp_tbl where sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "' and sip_temp_stk_krt_id='" + tempUrunId + "'", "sip_temp_id");
                        #endregion
                    }
                    #region burada sip_temp_tabloya atma işlemi yapılıyor çünkü detaya bakılacak
                    #region sip_temp_tbl TABLOSUNA KAYIT
                    baglanti.SipTempTblInsert(frmAnaForm.adisyonNo, urunId, kacAdet, tutar.ToString(), "0", "0", "0", "1", sip_temp_id, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), kampanya, kampanyasizTutar, porsiyondur, deger, sip_temp_sira);
                    #endregion
                    #endregion

                    #region sip_temp_alt_tbl TABLOSUNA DETAY EKLEMESİ YAPILIYOR. (TABAK OLUŞTURULUNCA)
                    baglanti.AltSipTempTblInsert(sip_temp_id, urunId, urunAd, kacAdet, tutar.ToString(), "0", frmAnaForm.adisyonNo);
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCmd.CommandText = "UPDATE sip_temp_tbl " +
                        "SET sip_temp_tutar=sip_temp_tutar+" + tutar.ToString() + " where sip_temp_id='" + sip_temp_id + "'";
                    sqlCmd.ExecuteNonQuery();
                    sqlCon.Close();
                    SatisUrunDoldur();

                    #endregion

                }
                catch
                {
                    sqlCon.Close();
                }
                #region YENİ TUTAR İÇİN sip_detay_tbl GÜNCELLE
                SipDetayUpdate();
                #endregion
                #endregion
            }
            else
            {
                baglanti.AdisyonAc("2", frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "", "0", "0", "0", "0", "d", "1", "0", "0", "2",musteriId);
            }
            procedureIci = "1";
            txtAdet.Text = "1";
            porsiyondur = "0";
            deger = "1";
            txtBarkod.Focus();
        }

        private void SipDetayUpdate()
        {
            try
            {
                tutar2 = 0;
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "select sum(sip_temp_tutar) as toplam from sip_temp_tbl " +
                    "where sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "' and sip_temp_alt_id='0' " +
                    "group by sip_temp_adisyon_no";
                SqlDataReader dr = sqlCmd.ExecuteReader();
                if (dr.Read())
                {
                    tutar2 = Convert.ToDouble(dr["toplam"].ToString());
                }
                sqlCon.Close();

                sqlCon.Open();
                sqlCmd.CommandText = "UPDATE sip_detay_tbl SET sip_detay_tutar='" + tutar2 + "' " +
                    "WHERE sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";

                if (sqlCmd.ExecuteNonQuery() < 1)
                {
                    MessageBox.Show(Dil.MetinCevir("KAYIT_ISLEMI_GERCEKLESMEDI"), Dil.MetinCevir("UYARI_::UPDATE sip_detay_tbl"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                else
                {
                    tutar2 = 0;
                }
                sqlCon.Close();
            }
            catch
            {

            }
        }

        private void UrunBilgiGetir()
        {
            #region HAPPY HOUR İÇİNDE İSE, İNDİRİMLİ FİYATINI GETİR
            happy = "0";
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select tbl_happy_hour_alt_urun_tutar as fiyat from tbl_happy_hour_ust,tbl_happy_hour_alt " +
                "where tbl_happy_hour_ust_id=tbl_happy_hour_alt_ust_id " +
                //"and '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'>=tbl_happy_hour_bas  " +
                //"and '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'<=tbl_happy_hour_bit " +
                "and ( getdate() between tbl_happy_hour_bas and tbl_happy_hour_bit )" +
                "and (" +
                "convert(datetime,str(datepart(hour,getdate()),2) + ':' + str(datepart(minute,getdate()),2) + ':' + str(datepart(second,getdate()),2))" +
                " between " +
                "convert(datetime,str(datepart(hour,tbl_happy_hour_bas),2) + ':' + str(datepart(minute,tbl_happy_hour_bas),2) + ':' + str(datepart(second,tbl_happy_hour_bas),2))" +
                " and " +
                "convert(datetime,str(datepart(hour,tbl_happy_hour_bit),2) + ':' + str(datepart(minute,tbl_happy_hour_bit),2) + ':' + str(datepart(second,tbl_happy_hour_bit),2)))" +
                "and tbl_happy_hour_ust_durum='1' and substring(tbl_happy_hour_alt_islem_tip,3,1)='1' " +
                "and tbl_happy_hour_alt_urun_id='" + urunId + "'";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            if (dr.Read())
            {
               
                if (procedureIci == "1")
                {
                    urunFiyatBilgi = Dil.MetinCevir("SATIŞ FİYATI : ") + Convert.ToString(Convert.ToDouble(dr["fiyat"]).ToString("#,##0.00")) + " TL";
                    satisFiyat = dr["fiyat"].ToString();
                    
                    happy = "1";
                }
                if (procedureIci == "0.5")
                {
                    urunFiyatBilgi = Dil.MetinCevir("SATIŞ FİYATI : ") + Convert.ToString((Convert.ToDouble(dr["fiyat"]) / 2).ToString("#,##0.00")) + " TL";
                    satisFiyat = (Convert.ToDouble(dr["fiyat"]) / 2).ToString();
                  
                    happy = "1";
                }
                if (procedureIci == "1.5")
                {
                    urunFiyatBilgi = Dil.MetinCevir("SATIŞ FİYATI : ") + Convert.ToString((Convert.ToDouble(dr["fiyat"]) * 1.5).ToString("#,##0.00")) + " TL";
                    satisFiyat = (Convert.ToDouble(dr["fiyat"]) * 1.5).ToString();
                   
                    happy = "1";
                }
                if (procedureIci == "2")
                {
                    urunFiyatBilgi = Dil.MetinCevir("SATIŞ FİYATI : ") + Convert.ToString((Convert.ToDouble(dr["fiyat"]) * 2).ToString("#,##0.00")) + " TL";
                    satisFiyat = (Convert.ToDouble(dr["fiyat"]) * 2).ToString();
                   
                    happy = "1";
                }

            }
            else
            {
                happy = "0";
            }
            sqlCon.Close();
            #endregion
            #region SEÇİLEN ÜRÜNÜN ADINI VE EĞER HAPPY HOUR' A DAHİL DEĞİLSE ÜRÜN TANIMLAMADAKİ SATIŞ FİYATINI GETİR
            sqlCon.Open();
            sqlCmd.CommandText = "select stk_krt_ad as ad,stk_krt_satis_fiyat_1 as fiyat " +
                "from stk_krt_tbl where stk_krt_id='" + urunId + "'";
            dr = sqlCmd.ExecuteReader();
            if (dr.Read())
            {
                if (happy == "0")
                {
                    urunFiyatBilgi = "SATIŞ FİYATI : " + Convert.ToString(Convert.ToDouble(dr["fiyat"]).ToString("#,##0.00")) + " TL";
                    satisFiyat = dr["fiyat"].ToString();
                }
                if (artiDurum == "0")
                {
                    tempUrunId = urunId;
                }
                else
                {
                    tempUrunId = "1";//KARIŞIK ÜRÜNÜN İD DEĞERİ 1 OLACAK
                }
                urunAd = dr["ad"].ToString();
            }
            sqlCon.Close();
            #endregion
            txtAdet.Text = "1";
        }
        private void SatisUrunDoldur()
        {
            
            #region SATIŞA AİT ÜRÜNLERİ GETİR
            listUrun.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCmd.CommandText = "select sip_temp_id as ID,stk_krt_ad as AD,sip_temp_porsiyon_miktar as PORSIYON," +
                "sip_temp_miktar as MIKTAR," +
                "sip_temp_tutar as TUTAR,sip_temp_tip as TIP,sip_temp_durum as DURUM," +
                "stk_krt_id as STK_ID,sip_temp_kat_id as KAT_ID,stk_krt_menu as MENU,"+
                "stk_krt_yazdirilsin as YAZDIR "+
                "from sip_temp_tbl " +
                "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id " +
                "where sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "' " +
                "and sip_temp_alt_tip='0' order by sip_temp_id desc";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                ListViewItem lvi = new ListViewItem(new string[]{

																		dr["ID"].ToString(),
																		dr["AD"].ToString(),
																		 Convert.ToString(Convert.ToDouble(dr["PORSIYON"].ToString()).ToString("#,##0.##")),
																		Convert.ToString(Convert.ToDouble(dr["MIKTAR"].ToString()).ToString("#,##0.##")),
																		Convert.ToString(Convert.ToDouble(dr["TUTAR"].ToString()).ToString("#,##0.00")),
																		dr["TIP"].ToString(),
																		dr["DURUM"].ToString(),
																		dr["STK_ID"].ToString(),
																		dr["KAT_ID"].ToString(),
                                                                        dr["MENU"].ToString(),
                                                                        dr["YAZDIR"].ToString(),
						
					}, -1);
                listUrun.Items.Add(lvi);
                int renk = listUrun.Items.Count - 1;
                if (dr["DURUM"].ToString() == "1")
                {
                    listUrun.Items[renk].BackColor = Color.FromArgb(208, 236, 245);

                }
                else
                    listUrun.Items[renk].BackColor = System.Drawing.Color.White;

            }
            sqlCon.Close();
            for (int s = 0; s <= Convert.ToInt32(listUrun.Items.Count.ToString()) - 1; s++)
            {
                tutar = tutar + Convert.ToDouble(listUrun.Items[s].SubItems[4].Text);
            }
            //lblTutar.Text = Convert.ToString(tutar.ToString("#,##0.00"));
            lblAdsTutar.Text = Convert.ToString(tutar.ToString("#,##0.00"));
            KalanHesapla();
            //lblDolarTutar.Text = "0.00";
            //lblEuroTutar.Text = "0.00";
            tutar2 = tutar;
            tutar = 0;
            #endregion
            ustSecildi = false;
            PaketListeSatirYukseklikleriniUygula();
        }

        private void AdisyonVeIndirimTutarGetir()
        {
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select sip_detay_tutar,sip_detay_indirim_tutar " +
                "from sip_detay_tbl where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
            SqlDataReader myDr = sqlCmd.ExecuteReader();
            if (myDr.Read())
            {
                lblAdsTutar.Text = Convert.ToDouble(myDr["sip_detay_tutar"]).ToString("#,##0.00");
                lblIndTutar.Text = Convert.ToDouble(myDr["sip_detay_indirim_tutar"]).ToString("#,##0.00");
            }
            sqlCon.Close();
        }
        private void KalanHesapla()
        {
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            if (devamkontrol=="1")
            {
                lblIndTutar.Text = "0.00";
                
            }
            else
            {

            }
            if (lblIndTutar.Text == "")
            {
                lblIndTutar.Text = "0.00";
            }
            double hesaplanan = Convert.ToDouble(lblAdsTutar.Text) - Convert.ToDouble(lblIndTutar.Text);
            lblTutar.Text = hesaplanan.ToString("#,##0.00");
            #region dolar tutar yaz
            double dolarTutar = hesaplanan;//Convert.ToDouble(suanki);
            string dolarKurDeger = "1";
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            try
            {
                dolarKurDeger = baglanti.SqlSonucu("select kur_deger from kur_tbl where kur_fyt_brm_id='3' and kur_tarih='" + DateTime.Now.ToString("yyyy-MM-dd 00:00:00") + "'");
                if (dolarKurDeger == "")
                {
                    dolarKurDeger = "1";
                }
                dolarTutar = Convert.ToDouble(dolarTutar) / Convert.ToDouble(dolarKurDeger);
            }
            catch { }
            lblDolarTutar.Text = Convert.ToString(dolarTutar.ToString("#,##0.00"));
            #endregion
            #region euro tutar yaz
            double euroTutar = hesaplanan;//Convert.ToDouble(suanki);
            string euroKurDeger = "1";
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            try
            {
                euroKurDeger = baglanti.SqlSonucu("select kur_deger from kur_tbl where kur_fyt_brm_id='4' and kur_tarih='" + DateTime.Now.ToString("yyyy-MM-dd 00:00:00") + "'");
                if (euroKurDeger == "")
                {
                    euroKurDeger = "1";
                }
                euroTutar = Convert.ToDouble(euroTutar) / Convert.ToDouble(euroKurDeger);
            }
            catch { }
            lblEuroTutar.Text = Convert.ToString(euroTutar.ToString("#,##0.00"));
            #endregion
            devamkontrol = "0";
        }

        private void btnAdet_Click(object sender, EventArgs e)
        {
            pnAdet.Visible = true;
            pnAdet.Location = new System.Drawing.Point(465, 430);
            pnAdet.Size = new Size(549, 343);
            txtAdet.Text = "";
        }

        private void btnYarimPor_Click(object sender, EventArgs e)
        {
            if (artiDurum == "0")
            {
                porsiyondur = "1";
                ekleme = "1";
                procedureIci = "0.5";
            }
            else
            {
                ekleme = "1";
                procedureIci = "0.5";
            }
        }

        private void btnBirBucukPor_Click(object sender, EventArgs e)
        {
            if (artiDurum == "0")
            {
                porsiyondur = "1";
                ekleme = "1";
                procedureIci = "1.5";
            }
            else
            {
                ekleme = "1";
                procedureIci = "1.5";
            }
        }

        private void btnDublePor_Click(object sender, EventArgs e)
        {
            if (artiDurum == "0")
            {
                porsiyondur = "1";
                ekleme = "1";
                procedureIci = "2";
            }
            else
            {
                ekleme = "1";
                procedureIci = "2";
            }
        }

        private void btnArti_Click(object sender, EventArgs e)
        {
            if (artiDurum == "0")
            {
                artiDurum = "1";
                btnArti.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
                sip_temp_id = "";
            }
            else
            {
                artiDurum = "0";
                btnArti.BackColor = System.Drawing.Color.FromArgb(192, 0, 0);
                sip_temp_id = "";
            }
        }

        private void btnKategori_Click(object sender, EventArgs e)
        {
            //KategoriDoldur();
          
                sqlCon.Close();
                sqlCon.Open();

                sqlCom.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@1 WHERE sip_detay_adisyon_no=@3";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = "0";
                sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                if (sqlCom.ExecuteNonQuery() < 1)
                {
                    sqlCon.Close();
                }
                else
                {
                    sqlCon.Close();
                }
            

        }

        private void btnIndirim_Click(object sender, EventArgs e)
        {
            frmIndirim frm = new frmIndirim();
            frm.ShowDialog();
            AdisyonVeIndirimTutarGetir();
            KalanHesapla();    
        }
        private string urunkontrol, suankisatir = "";
        private void listUrun_Click(object sender, EventArgs e)
        {
            if (listUrun.SelectedItems.Count > 0)
            {
                string secilen_id = listUrun.Items[listUrun.SelectedItems[0].Index].SubItems[0].Text;
                string secilen_stk_id = listUrun.Items[listUrun.SelectedItems[0].Index].SubItems[7].Text;
                TabakDoldur(secilen_id);
                if (secilen_stk_id == "1")
                {
                    listUrun.Size = PaketListUrunBoyutu(583, 195);

                }
                else
                {
                    listUrun.Size = PaketListUrunBoyutu(583, 293);
                }
                ustSecildi = true;
                altSecildi = false;
                secilenUstKayitId = secilen_id;
                suankisatir = listUrun.SelectedItems[0].Index.ToString();
                urunkontrol = "1";
            }
            else
            {
                listUrun.Size = PaketListUrunBoyutu(583, 293);
            }
            try
            {
                durum = listUrun.SelectedItems[0].SubItems[6].Text.ToString();
            }
            catch
            {
                //durum = listMasaUrun.SelectedItems[0].SubItems[6].Text.ToString();
            }
        }

        private void TabakDoldur(string secilen_id)
        {
            #region KARIŞIK ÜRÜNE AİT OLAN TABAK OLUŞTURULUYOR.
            if (secilen_id != "")//(listUrun.SelectedItems.Count > 0)
            {
                listTabak.Items.Clear();
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "select sip_temp_alt_id as ID,sip_temp_alt_stk_krt_ad as AD," +
                    "sip_temp_alt_miktar as MIKTAR,sip_temp_alt_tutar as TUTAR,sip_temp_alt_stk_krt_id as STK_ID " +
                    "from sip_temp_alt_tbl where sip_temp_alt_ust_id='" + secilen_id + "'";
                SqlDataReader dr = sqlCmd.ExecuteReader();
                while (dr.Read())
                {
                    ListViewItem lvi = new ListViewItem(new string[]{

																			dr["ID"].ToString(),
																			dr["AD"].ToString(),
																			Convert.ToDouble(dr["MIKTAR"]).ToString("#,##0.##"),
                                                                            Convert.ToDouble(dr["TUTAR"]).ToString("#,##0.##"),
                                                                            dr["STK_ID"].ToString(),
						}, -1);
                    listTabak.Items.Add(lvi);
                }
                sqlCon.Close();
            }
            #endregion
            altSecildi = false;
            PaketListeSatirYukseklikleriniUygula();
        }

        private void listTabak_Click(object sender, EventArgs e)
        {
            if (listTabak.SelectedItems.Count > 0)
            {
                altSecildi = true;
                ustSecildi = false;
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            pnAdet.Visible = false;
            txtAdet.Text = "1";
        }

        private void sayiButonBas(object sender, EventArgs e)
        {
            txtAdet.Text = txtAdet.Text + ((Button)sender).Name.Substring(3, 1);
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);

        }

        private void btn2_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btnAdetSil_Click(object sender, EventArgs e)
        {
            txtAdet.Text = "";
        }

        private void btnKalemSil_Click(object sender, EventArgs e)
        {
            indirimvarmi();
            if (indirimtutarivar > 0)
            {
                indirimiptal();
            }
            durum = durum;

            if (durum == "1")
            {
                MessageBox.Show(Dil.MetinCevir("URUN_GONDERILDIGINDEN_SILINEMEZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (ustSecildi == true) //(listUrun.SelectedItems.Count > 0)
            {
                //baglanti.SipIptalTblInsert(frmAnaForm.adisyonNo, listUrun.SelectedItems[0].SubItems[7].Text, (Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[3].Text)).ToString(), listUrun.SelectedItems[0].SubItems[4].Text, listUrun.SelectedItems[0].SubItems[0].Text, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "2");
               // if (Convert.ToDouble((Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[3].Text)).ToString()) > 1)
                if ( Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[3].Text) > 1)
                {
                    int seciliOlan = listUrun.SelectedItems[0].Index;
                    frmIadeAdet frm = new frmIadeAdet();
                    frmIadeAdet.orjinaadetlisi = (Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[3].Text)).ToString();
                    frmIadeAdet.gonderen = "3";
                    frm.ShowDialog();
                    //IadeninMiktar = frmIadeAdet.adetlisi;
                    //IadeninMiktar = "5";
                    //listUrun.SelectedItems[0] = seciliOlan;
                    listUrun.Items[seciliOlan].Selected = true;
                    IadeninTutari = baglanti.SqlSonucu("select  (cast(stk_krt_satis_fiyat_1 as float)*" + IadeninMiktar + ") from stk_krt_tbl where stk_krt_id='" + listUrun.SelectedItems[0].SubItems[7].Text + "'");
                    //IadeninTutari = "10";
                    //baglanti.SipIadeTblInsertAdetli(frmAnaForm.adisyonNo, listUrun.SelectedItems[0].SubItems[7].Text, listUrun.SelectedItems[0].SubItems[3].Text, listUrun.SelectedItems[0].SubItems[4].Text, listUrun.SelectedItems[0].SubItems[0].Text, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "1", IadeninMiktar, IadeninTutari);
                    baglanti.SipIptalTblInsertAdetli(frmAnaForm.adisyonNo, listUrun.SelectedItems[0].SubItems[7].Text, (Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[3].Text)).ToString(), listUrun.SelectedItems[0].SubItems[4].Text, listUrun.SelectedItems[0].SubItems[0].Text, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "2", IadeninMiktar, IadeninTutari);
                }
                else
                {

                    baglanti.SipIptalTblInsert(frmAnaForm.adisyonNo, listUrun.SelectedItems[0].SubItems[7].Text, (Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[3].Text)).ToString(), listUrun.SelectedItems[0].SubItems[4].Text, listUrun.SelectedItems[0].SubItems[0].Text, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "2");
                }
                if (listUrun.SelectedItems[0].SubItems[7].Text == "1")//KARIŞIK İSE
                {
                    string sip_temp_id = listUrun.SelectedItems[0].SubItems[0].Text;// KARIŞIK ÜRÜNÜN sip_temp_id değeri
                    for (int y = 0; y < listTabak.Items.Count; y++)
                    {
                        baglanti.SipIptalAltTblInsert(frmAnaForm.adisyonNo, listTabak.Items[y].SubItems[4].Text, listTabak.Items[y].SubItems[2].Text, listTabak.Items[y].SubItems[3].Text, listTabak.Items[y].SubItems[0].Text, sip_temp_id, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "2");
                    }
                    baglanti.sqlCumlesiYolla("delete from sip_temp_tbl where sip_temp_alt_id='" + sip_temp_id + "'");
                    TabakDoldur(sip_temp_id);
                }

                //baglanti.sqlCumlesiYolla("delete from sip_temp_tbl where sip_temp_id='" + listUrun.SelectedItems[0].SubItems[0].Text + "'");
                if ( Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[3].Text) > 1)
                {

                    baglanti.sqlCumlesiYolla("update sip_temp_tbl set sip_temp_miktar=(" + (Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDecimal(listUrun.SelectedItems[0].SubItems[3].Text)).ToString() + "-" + IadeninMiktar + "),sip_temp_tutar=(" + listUrun.SelectedItems[0].SubItems[4].Text.Replace(",", "") + "-" + IadeninTutari.Replace(",", "") + ") where sip_temp_id='" + listUrun.SelectedItems[0].SubItems[0].Text + "'");
                }
                else
                {
                    baglanti.sqlCumlesiYolla("delete from sip_temp_tbl where sip_temp_id='" + listUrun.SelectedItems[0].SubItems[0].Text + "'");
                }
                SipDetayUpdate();
                SatisUrunDoldur();
                listUrun_Click(sender, e);
            }
            else if (altSecildi == true) //(listTabak.SelectedItems.Count > 0)
            {
                frmHataMesaji frm = new frmHataMesaji();
                frm.lblsatir1.Text = Dil.MetinCevir("KARISIK_URUNUN_ALT_URUNLERINI_SILEMEZSINIZ");
                frm.lblsatir2.Text = Dil.MetinCevir("LUTFEN UST TARAFTAKI LISTEDEN");
                frm.lblsatir3.Text = Dil.MetinCevir("KARISIK_URUNUN_KENDISINI_SILINIZ");
                frm.btnKapat.Visible = true;
                frm.btnNo.Visible = false;
                frm.btnYes.Visible = false;
                frm.ShowDialog();
                //////string sip_temp_id = secilenUstKayitId;//listUrun.SelectedItems[0].SubItems[0].Text;// KARIŞIK ÜRÜNÜN sip_temp_id değeri
                //////baglanti.SipIptalAltTblInsert(frmAnaForm.adisyonNo, listTabak.SelectedItems[0].SubItems[4].Text, listTabak.SelectedItems[0].SubItems[2].Text, listTabak.SelectedItems[0].SubItems[3].Text, listTabak.SelectedItems[0].SubItems[0].Text, sip_temp_id, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "2");
                //////double iptalTutar = Convert.ToDouble(listTabak.SelectedItems[0].SubItems[3].Text);
                //////sipTempTutarUpdate(sip_temp_id, iptalTutar);
                //////SipDetayUpdate();
                //////TabakDoldur(sip_temp_id);
            }
            SatisUrunDoldur();
            //if (listUrun.SelectedItems.Count > 0)
            //{
            //    string secilenId = listUrun.Items[listUrun.SelectedItems[0].Index].SubItems[0].Text;
            //    string durum = baglanti.SqlSonucu("select sip_temp_durum from sip_temp_tbl "+
            //        "where sip_temp_id='" + secilenId + "'");           
            //    if (durum == "0")
            //    {
            //        //sip_temp_tbl tablosunda seçili kaydı sil
            //        baglanti.sqlCumlesiYolla("DELETE from sip_temp_tbl where sip_temp_id='" + secilenId + "'");
            //        double cikarilacak = 0;
            //        cikarilacak = Convert.ToDouble(listUrun.Items[listUrun.SelectedItems[0].Index].SubItems[3].Text);

            //        //sip_detay_tbl tablosunda ilgili adisyonun tutarı güncelleniyor
            //        baglanti.sqlCumlesiYolla("update sip_detay_tbl set sip_detay_tutar=sip_detay_tutar-"+cikarilacak+" where sip_detay_adisyon_no='"+frmAnaForm.adisyonNo+"'");

            //        baglanti.SipIptalTblInsert(frmAnaForm.adisyonNo, listUrun.SelectedItems[0].SubItems[6].Text, listUrun.SelectedItems[0].SubItems[2].Text, listUrun.SelectedItems[0].SubItems[3].Text, listUrun.SelectedItems[0].SubItems[0].Text, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "2");

            //        if (listUrun.SelectedItems[0].SubItems[6].Text == "1")//KARIŞIK İSE
            //        {
            //            string sip_temp_id = listUrun.SelectedItems[0].SubItems[0].Text;// KARIŞIK ÜRÜNÜN sip_temp_id değeri
            //            DataTable altTbl = baglanti.TabloyaCek("select sip_temp_alt_id," +
            //             "sip_temp_alt_stk_krt_id,sip_temp_alt_miktar,sip_temp_alt_tutar from sip_temp_alt_tbl " +
            //             "where sip_temp_alt_ust_id='" + sip_temp_id + "'");
            //            for (int y = 0; y < altTbl.Rows.Count; y++)
            //            {
            //                baglanti.SipIptalAltTblInsert(frmAnaForm.adisyonNo, altTbl.Rows[y]["sip_temp_alt_stk_krt_id"].ToString(), altTbl.Rows[y]["sip_temp_alt_miktar"].ToString(), altTbl.Rows[y]["sip_temp_alt_tutar"].ToString(), altTbl.Rows[y]["sip_temp_alt_id"].ToString(), sip_temp_id, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "2");
            //            }
            //        }                    
                    
            //        SatisUrunDoldur();

            //    }
            //    else
            //    {
            //        MessageBox.Show("GÖNDERİLMİŞ ÜRÜNÜ SİLEMEZSİNİZ.", "UYARI",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
            //    }
            //}
            //else
            //{
            //    MessageBox.Show("SİLİNECEK KAYDI SEÇMELİSİNİZ.", "UYARI",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
            //}
        }

        private bool KuryeSecilmisMi()
        {
            bool secilmis = false;
            if (cmbKurye.Text == "")
            {
                MessageBox.Show(Dil.MetinCevir("KURYE_SECMELISINIZ."),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                btnKurye_Click(null, null);
                cmbKurye.Focus();
                secilmis = false;
            }
            else
            {
                secilmis = true;
                button39.Visible = true;
                
            }
            return secilmis;
        }

        private void YeniSatis()
        {
            artiDurum = "0";
            btnArti.BackColor = System.Drawing.Color.FromArgb(192, 0, 0);
            frmAnaForm.adisyonNo = "0";
            frmAnaForm.satisBosalt = "0";
            baglanti.AdisyonAc("2", frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "", "0", "0", "0", "0", "d", "1", "0", "0", "2", musteriId);


            lblAdisyonNo.Text = frmAnaForm.adisyonNo;

            baglanti.sqlCumlesiYolla("update sip_detay_tbl set sip_detay_kurye_id='" + frmAnaForm.kullaniciId + "' " +
    "where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'");

            lblGarsonAd.Text = baglanti.SqlSonucu("select kullanici_ad from kullanici where kullanici_id='" + frmAnaForm.kullaniciId + "'");
            lblAdsTutar.Text = "0.00";
            lblIndTutar.Text = "0.00";
            lblTutar.Text = "0.00";
            lblDolarTutar.Text = "0.00";
            lblEuroTutar.Text = "0.00";
            lblTarih.Text = DateTime.Today.ToString("dd.MM.yyyy");
            listUrun.Items.Clear();
            listTabak.Items.Clear();
            //listUrun.Size = new Size(583, 293);
            KuryeDoldur();
            try
            {
                cmbKurye.SelectedIndex = 0;
            }
            catch
            { 
            
            }
            btnKurye_Click(null, null);
            pnListe.Enabled = true;
            pnKurye.Enabled = false;
            btnKuryeIptal.Visible = true;//false;
            pnKurye.Visible = false;
            KategoriDoldur();
            //label67.Visible = true;
            //txtBarkod.Visible = true;
            //txtBarkod.Focus();
            //SatisUrunDoldur();
        }

        private void tmSure_Tick(object sender, EventArgs e)
        {
            lblSaat.Text = DateTime.Now.ToString("HH:mm:ss");
            //if (pnGelenArama.Visible == true)
            //{
            //    linkCallerId_LinkClicked(null, null);
            //}
        }
        private void SatisKapat()
        {
            #region SATIŞ KAPATMA (MASA KAPAT GİBİ)
            //////if (frmAnaForm.adisyonNo != "0")
            //////{
            //////string adisyonKesilmisMi = baglanti.SqlSonucu("select sip_detay_id from sip_detay_tbl " +
            //////    "where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "' and sip_detay_alt_adisyon='1'");
            //////if (adisyonKesilmisMi != "")
            //////{
            if (lblTutar.Text != "0.00")
            {
                fis_kes.fiskes(frmAnaForm.adisyonNo);
                if (frmAnaForm.receteli == false)
                {
                    baglanti.AktarRecetesiz(frmAnaForm.adisyonNo);
                }
                else if (frmAnaForm.receteli == true)
                {
                    baglanti.AktarReceteli(frmAnaForm.adisyonNo);
                }
                #region sip_detay_tbl TABLOSUNDA UPDATE (masa durum,kapanış tarih)
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "UPDATE sip_detay_tbl SET sip_detay_kapanis_tarih=@1, " +
                    "sip_detay_masa_durum= @2 " +
                    "WHERE sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
                sqlCmd.Parameters.Clear();
                sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                sqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
                if (sqlCmd.ExecuteNonQuery() < 1)
                {
                    sqlCon.Close();
                }
                else
                {
                    sqlCon.Close();
                }
                #endregion
                btnListeAc_Click(null, null);
            }
            //////}
            //////else
            //////{
            //////    MessageBox.Show("ADİSYON KESİLMEDİĞİNDEN MASA KAPAT İŞLEMİ YAPAMAZSINIZ.", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //////}
            //////}
            //////else
            //////{
            //////    MessageBox.Show("LÜTFEN MASA SEÇİNİZ.", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //////}
            #endregion
        }
        private void HesapKapat(string eklenecekTutar)
        {
            if (KuryeSecilmisMi() == true)
            {
                AdisyonKapatilmisMi();
                if (AdisyonAcik == "HAYIR")
                {                    
                    MessageBox.Show(Dil.MetinCevir("ADISYON_BASILMAMIS_LUTFEN_ADISYON_BASINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
                eklenecekTutar = eklenecekTutar.Replace(",","");
                #region SEÇİLEN ÖDEME TİPİ İÇİN BELİRTİLEN TUTARDA ODEME_TBL TABLOSUNA KAYIT YAP (AÇIK HESAP İSE CR_BKY_TBL TABLOSUNA DA KAYIT YAP)
                //////try
                //////{
                if (Convert.ToDouble(eklenecekTutar) > 0)
                {
                    baglanti.OdemeTblInsert(frmAnaForm.adisyonNo, eklenecekTutar, SecilenOdemeTip, SecilenKaynakId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    SatisKapat();
                    //////AdisyonVeIndirimTutarGetir();
                    //////KalanHesapla();
                }
                //////}
                //////catch
                //////{
                //////    sqlCon.Close();
                //////}
                #endregion
            }
        }

        private void btnNakit_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(lblTutar.Text) > 0)
            {
                SecilenOdemeTip = "1";
                SecilenKaynakId = "0";
                HesapKapat(lblTutar.Text);
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("TUTAR_0_OLAMAZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnKredi_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(lblTutar.Text) > 0)
            {
                SecilenOdemeTip = "2";
                if (frmAnaForm.krediAyrintili == false)
                {
                    SecilenKaynakId = "0";
                    HesapKapat(lblTutar.Text);
                }
                else
                {
                    pnOdemeKaynak.Location = new Point(465, 398);
                    pnOdemeKaynak.Size = new Size(548, 330);
                    cmbBanka.Visible = true;
                    cmbCek.Visible = false;
                    cmbMusteri.Visible = false;
                    lblOdemeBaslik.Text = Dil.MetinCevir("KREDI_KARTI_SECINIZ");
                    cmbBanka.Location = new Point(19, 152);
                    BankaDoldur();
                    try
                    {
                        cmbBanka.SelectedIndex = 0;
                        SecilenKaynakId = krediTbl.Rows[0][0].ToString();
                    }
                    catch { }
                    pnOdemeKaynak.Visible = true;
                }
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("TUTAR_0_OLAMAZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnCek_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(lblTutar.Text) > 0)
            {
                SecilenOdemeTip = "3";
                if (frmAnaForm.cekAyrintili == false)
                {
                    SecilenKaynakId = "0";
                    HesapKapat(lblTutar.Text);
                }
                else
                {
                    pnOdemeKaynak.Location = new Point(465, 398);
                    pnOdemeKaynak.Size = new Size(548, 330);
                    cmbBanka.Visible = false;
                    cmbCek.Visible = true;
                    cmbMusteri.Visible = false;
                    lblOdemeBaslik.Text = Dil.MetinCevir("YEMEK_CEKI_SECINIZ");
                    cmbCek.Location = new Point(19, 152);
                    CekDoldur();
                    try
                    {
                        cmbCek.SelectedIndex = 0;
                        SecilenKaynakId = cekTbl.Rows[0][0].ToString();
                    }
                    catch { }
                    pnOdemeKaynak.Visible = true;
                }
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("TUTAR_0_OLAMAZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnAcikHesap_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(lblTutar.Text) > 0)
            {
                SecilenOdemeTip = "4";
                SecilenKaynakId = musteriId;
                HesapKapat(lblTutar.Text);
                //pnOdemeKaynak.Location = new Point(465, 398);
                //pnOdemeKaynak.Size = new Size(548, 330);
                //cmbBanka.Visible = false;
                //cmbCek.Visible = false;
                //cmbMusteri.Visible = true;
                //lblOdemeBaslik.Text = "MÜŞTERİ SEÇİNİZ";
                //cmbMusteri.Location = new Point(19, 152);
                //MusteriDoldur();
                //try
                //{
                //    cmbMusteri.SelectedIndex = 0;
                //    SecilenKaynakId = musteriTbl.Rows[0][0].ToString();
                //}
                //catch { }
                //pnOdemeKaynak.Visible = true;
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("TUTAR_0_OLAMAZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnOdenmez_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(lblTutar.Text) > 0)
            {
                SecilenOdemeTip = "0";
                SecilenKaynakId = "0";
                HesapKapat(lblTutar.Text);
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("TUTAR_0_OLAMAZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
        private void BankaDoldur()
        {
            sqlCon.Close();
            sqlCon.Open();
            krediTbl.Clear();
            sqlCmd.CommandText = "select tnm_alt_id as id,arg1 as ad from tbl_tanim_alt " +
                "where tnm_alt_tanim_id='29' and tnm_alt_durum='1' order by arg1 asc";
            sqlAdp.Fill(krediTbl);
            sqlCon.Close();
        }

        private void CekDoldur()
        {
            cekTbl.Clear();
            sqlCmd.CommandText = "select tnm_alt_id as id,arg1 as ad from tbl_tanim_alt " +
                "where tnm_alt_tanim_id='30' and tnm_alt_durum='1' order by arg1 asc";
            sqlAdp.Fill(cekTbl);
        }

        private void MusteriDoldur()
        {
            musteriTbl.Clear();
            sqlCmd.CommandText = "select cr_krt_id as id,cr_krt_unvan as ad from cr_krt_tbl " +
                "where (cr_krt_tur='0' or cr_krt_tur='2') and cr_krt_durum='1' order by cr_krt_unvan asc";
            sqlAdp.Fill(musteriTbl);
        }

        private void KuryeDoldur()
        {
            sqlCon.Close();
            sqlCon.Open();
            kuryeTbl.Clear();
            sqlCmd.CommandText = "select kullanici_id as id,kullanici_ad as ad from kullanici "+
                "where kullanici_tur='3' and kullanici_durum='1' order by kullanici_ad asc";
            DataRow bos = kuryeTbl.NewRow();
            kuryeTbl.Rows.Add(bos);
            sqlAdp.Fill(kuryeTbl);
            sqlCon.Close();
        }

        private void btnKurye_Click(object sender, EventArgs e)
        {
            string seciliKurye = baglanti.SqlSonucu("select sip_detay_kurye_id from sip_detay_tbl where sip_detay_adisyon_no='"+frmAnaForm.adisyonNo+"'");
            if (seciliKurye == "0" || seciliKurye == "")
            {
                cmbKurye.SelectedIndex = 0;
            }
            else
            {
                cmbKurye.SelectedValue = seciliKurye;
            }
            pnKurye.Location = new Point(465, 435);//398);
            pnKurye.Size = new Size(547,330);
            pnOdemeKaynak.Visible = false;
            pnKurye.Visible = true;
            pnKurye.Enabled = true;
        }

        private void btnKuryeIptal_Click(object sender, EventArgs e)
        {
            frmAnaForm.adisyonNo = lblAdisyonNo.Text;
            //pnKurye.Visible = false;
            //this.Close();
            tabForm.SelectedTab = tabBir;
            baglanti.AdisyonKapa(frmAnaForm.adisyonNo);
            musteriId = "0";
            listMusteri.SelectedItems.Clear();
            pnKurye.Visible = false;
            pnKurye.Enabled = false;

        }

        private void btnOdemeTamam_Click(object sender, EventArgs e)
        {
            if (SecilenOdemeTip == "2" && SecilenKaynakId == "0")
            {
                MessageBox.Show(Dil.MetinCevir("KREDI_KARTI_ICIN_KAYNAK_SECMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                cmbBanka.Focus();
                return;
            }
            if (SecilenOdemeTip == "3" && SecilenKaynakId == "0")
            {
                MessageBox.Show(Dil.MetinCevir("YEMEK_CEKI_ICIN_KAYNAK_SECMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                cmbCek.Focus();
                return;
            }
            if (SecilenOdemeTip == "4" && SecilenKaynakId == "0")
            {
                MessageBox.Show(Dil.MetinCevir("ACIK_HESAP_ICIN_MUSTERI_SECMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                cmbMusteri.Focus();
                return;
            }
            HesapKapat(lblTutar.Text);
            pnOdemeKaynak.Visible = false;
        }

        private void btnOdemeIptal_Click(object sender, EventArgs e)
        {
            pnOdemeKaynak.Visible = false;
        }
        public static string IadeninMiktar, IadeninTutari = "";
        private void btnIade_Click(object sender, EventArgs e)
        {
            try
            {
                frmAnaForm.adisyonNo = lblAdisyonNo.Text;
            }
            catch
            {

            }
              indirimvarmi();
            if (indirimtutarivar > 0)
            {
                indirimiptal();
            }
            else
            {
                devamkontrol = "1";
            }
            if (devamkontrol == "1")
            {
                if (listUrun.SelectedItems.Count == 0)
                {
                    MessageBox.Show(Dil.MetinCevir("IADE_EDILECEK_URUN_SECMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (listUrun.SelectedItems[0].SubItems[6].Text == "0")
                {
                    MessageBox.Show(Dil.MetinCevir("URUN_GONDERILMEDIGINDEN_IADE_EDILEMEZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                String AdisyonBasilmis = baglanti.SqlSonucu("select sip_detay_id from sip_detay_tbl " +
                        "where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "' and sip_detay_alt_adisyon='1'");
                if (AdisyonBasilmis != "")
                {
                    MessageBox.Show(Dil.MetinCevir("ADISYON_BASILDIGINDAN_IADE_ISLEMI_YAPILAMAZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (ustSecildi == true) //(listUrun.SelectedItems.Count > 0)
                {
                    //baglanti.SipIadeTblInsert(frmAnaForm.adisyonNo, listUrun.SelectedItems[0].SubItems[7].Text, listUrun.SelectedItems[0].SubItems[2].Text, listUrun.SelectedItems[0].SubItems[4].Text, listUrun.SelectedItems[0].SubItems[0].Text, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "2");
                    //if (Convert.ToDouble(listUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDouble(listUrun.SelectedItems[0].SubItems[3].Text) > 1)
                    if (Convert.ToDouble(listUrun.SelectedItems[0].SubItems[3].Text) > 1)

                    {
                        int seciliOlan = listUrun.SelectedItems[0].Index;
                        frmIadeAdet frm = new frmIadeAdet();
                        frmIadeAdet.orjinaadetlisi = (Convert.ToDouble(listUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDouble(listUrun.SelectedItems[0].SubItems[3].Text)).ToString();
                        frmIadeAdet.gonderen = "3";
                        frm.ShowDialog();
                        //IadeninMiktar = frmIadeAdet.adetlisi;
                        //IadeninMiktar = "5";
                        listUrun.Items[seciliOlan].Selected = true;
                        IadeninTutari = baglanti.SqlSonucu("select  (cast(stk_krt_satis_fiyat_1 as float)*" + IadeninMiktar + ") from stk_krt_tbl where stk_krt_id='" + listUrun.SelectedItems[0].SubItems[6].Text + "'");
                        //IadeninTutari = "10";
                        baglanti.SipIadeTblInsertAdetli(frmAnaForm.adisyonNo, listUrun.SelectedItems[0].SubItems[7].Text, (Convert.ToDouble(listUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDouble(listUrun.SelectedItems[0].SubItems[3].Text)).ToString(), listUrun.SelectedItems[0].SubItems[4].Text, listUrun.SelectedItems[0].SubItems[0].Text, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "2", IadeninMiktar, IadeninTutari);
                    }
                    else
                    {

                        baglanti.SipIadeTblInsert(frmAnaForm.adisyonNo, listUrun.SelectedItems[0].SubItems[7].Text, (Convert.ToDouble(listUrun.SelectedItems[0].SubItems[2].Text) * Convert.ToDouble(listUrun.SelectedItems[0].SubItems[3].Text)).ToString(), listUrun.SelectedItems[0].SubItems[4].Text, listUrun.SelectedItems[0].SubItems[0].Text, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "2");
                    }

                    if (frmAnaForm.iadeFormBas == true)
                    {
                        if (listUrun.SelectedItems[0].SubItems[10].Text == "1")//YAZDIRILSIN SEÇİLMİŞSE YAZICIYA GÖNDER
                        {
                            string iadeurun_id = listUrun.SelectedItems[0].SubItems[0].Text.ToString();
                            IadeYaz(iadeurun_id);
                        }
                    }
                    try
                    {
                        if (listUrun.SelectedItems[0].SubItems[6].Text == "1")//KARIŞIK İSE
                        {
                            string sip_temp_id = listUrun.SelectedItems[0].SubItems[0].Text;// KARIŞIK ÜRÜNÜN sip_temp_id değeri
                            for (int y = 0; y < listTabak.Items.Count; y++)
                            {
                                baglanti.SipIadeAltTblInsert(frmAnaForm.adisyonNo, listTabak.Items[y].SubItems[5].Text, listTabak.Items[y].SubItems[2].Text, listTabak.Items[y].SubItems[4].Text, listTabak.Items[y].SubItems[0].Text, sip_temp_id, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "2");
                            }
                            baglanti.sqlCumlesiYolla("delete from sip_temp_tbl where sip_temp_alt_id='" + sip_temp_id + "'");
                            TabakDoldur(sip_temp_id);
                        }
                    }
                    catch { }
                    SipDetayUpdate();
                    SatisUrunDoldur();
                }
                else if (altSecildi == true) //(listTabak.SelectedItems.Count > 0)
                {
                    if (frmAnaForm.iadeFormBas == true)
                    {
                        string iadeurun_id = listUrun.SelectedItems[0].SubItems[0].Text.ToString();
                        IadeYaz(iadeurun_id);
                    }
                    string sip_temp_id = secilenUstKayitId;//listUrun.SelectedItems[0].SubItems[0].Text;// KARIŞIK ÜRÜNÜN sip_temp_id değeri
                    baglanti.SipIadeAltTblInsert(frmAnaForm.adisyonNo, listTabak.SelectedItems[0].SubItems[5].Text, listTabak.SelectedItems[0].SubItems[2].Text, listTabak.SelectedItems[0].SubItems[3].Text, listTabak.SelectedItems[0].SubItems[0].Text, sip_temp_id, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "2");
                    double iadeTutar = Convert.ToDouble(listTabak.SelectedItems[0].SubItems[4].Text);
                    sipTempTutarUpdate(sip_temp_id, iadeTutar);
                    SipDetayUpdate();
                    TabakDoldur(sip_temp_id);
                }
                SatisUrunDoldur();
            }
            else
            {

            }
        }

        private void indirimiptal()
        {
            ////frmHataMesaji frm = new frmHataMesaji();
            ////frm.lblsatir1.Text = Dil.MetinCevir("İade İşlemi İçin Yapılmış Olan İndirimin İptal Edilmesi Gerekmektedir.");
            ////frm.lblsatir2.Text = Dil.MetinCevir("Yapılan İndirim İptal Edilerek İade İşlemine Devam Edilsin Mi?");
            ////frm.lblsatir3.Text = "";
            ////frm.btnKapat.Visible = false;
            ////frm.btnNo.Visible = true;
            ////frm.btnYes.Visible = true;
            ////frm.Show();
            ////if (frmAnaForm.sonuc=="1")
            ////{
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "update sip_detay_tbl set sip_detay_indirim_tutar='0' where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
            sqlCmd.ExecuteNonQuery();
            devamkontrol = "1";
            ////}
            ////else
            ////{
            ////     devamkontrol = "0";
            ////}
            devamkontrol = "1";
        }

        private void indirimvarmi()
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select sip_detay_indirim_tutar from sip_detay_tbl where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
            SqlDataReader drind = sqlCmd.ExecuteReader();
            if (drind.Read())
            {
                indirimtutarivar = Convert.ToDecimal(drind["sip_detay_indirim_tutar"]);
            }
            sqlCon.Close();
        }

        private void IadeYaz(string urun_id)
        {
            #region KULLANICI,MÜŞTERİ VE KUVER BİLGİ GETİR
            //////sqlCon.Close();
            //////sqlCon.Open();
            //////sqlCmd.CommandText = "select kullanici_ad,sip_detay_kuver_adet,masa_ad " +
            //////    "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
            //////    "inner join cr_krt_tbl on sip_detay_masa_id=masa_id " +
            //////    "where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
            //////SqlDataReader dr = sqlCmd.ExecuteReader();
            //////if (dr.Read())
            //////{
            //////    garsonAd = dr["kullanici_ad"].ToString();
            //////    masaAd = dr["masa_ad"].ToString();
            //////    kuverAdet = dr["sip_detay_kuver_adet"].ToString();
            //////}
            //////sqlCon.Close();
            #endregion
            #region printerbul
            #region kategori seçili ise gonder bolumu
            sqlCon.Close();
            sqlCon.Open();
            string kosul = "";
            if (urun_id != "1")
            {
               //kosul=" and sip_iade_stk_krt_id='" + urun_id + "'";
            }
            //SqlCommand mycmd7 = new SqlCommand("SELECT sip_iade_id,sip_iade_adisyon_no,sip_iade_stk_krt_id,sip_iade_miktar,sip_iade_tutar,sip_iade_sip_temp_id,sip_iade_ek_kllnc_tnm_id,sip_iade_ek_kayit_zaman,sip_iade_islem_tip,Kategori_Printer,Kategori_Grub FROM sip_iade_tbl inner join stk_krt_tbl on stk_krt_id=sip_iade_stk_krt_id inner join tbl_kategori_urun on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on Kategori_id=tbl_kategori_urun_kat_id where sip_iade_adisyon_no='" + frmAnaForm.adisyonNo + "'", sqlCon);
            SqlCommand mycmd7=new SqlCommand("SELECT Kategori_Printer FROM sip_iade_tbl inner join stk_krt_tbl on stk_krt_id=sip_iade_stk_krt_id inner join tbl_kategori_urun on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on Kategori_id=tbl_kategori_urun_kat_id where sip_iade_adisyon_no='" + frmAnaForm.adisyonNo + "' "+kosul+" and Kategori_Printer!='' group by Kategori_Printer", sqlCon);

            mycmd7.Parameters.Clear();

            mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
            SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);

            DataSet ds7 = new DataSet();
            myadpt7.Fill(ds7);
            DataRowCollection drc7 = ds7.Tables[0].Rows;
            int sayi7 = drc7.Count;
            if (sayi7 > 0)
            {
                string sonyazici = "";
                int sayac = 0;
                foreach (DataRow dr7 in drc7)
                {
                    ////////////    kategori = dr7["Kategori_Grub"].ToString();
                    ////////////    printeradi = dr7["Kategori_Printer"].ToString();
                    ////////////    printDocument1.PrinterSettings.PrinterName = dr7["Kategori_Printer"].ToString();
                    ////////////    //e.PageSettings.PrinterSettings.PrinterName="star2";
                    ////////////    //printPreviewDialog1.ShowDialog(this);
                    ////////////    //printDocument1.PrinterSettings.PrinterName = "SPR1";
                    ////////////    printDocument1.Print();
                    ////////////}
                    //kategori = dr7["Kategori_Grub"].ToString();
                    printeradi = dr7["Kategori_Printer"].ToString();
                    if (sonyazici != "")
                    {
                        if (printeradi != sonyazici)
                        {
                            #region yazici adi bul
                            if (sonyazici == "SPR1")
                            {
                                atananyazici = frmAnaForm.spr1;
                            }
                            if (sonyazici == "SPR2")
                            {
                                atananyazici = frmAnaForm.spr2;
                            }
                            if (sonyazici == "SPR3")
                            {
                                atananyazici = frmAnaForm.spr3;
                            }
                            if (sonyazici == "SPR4")
                            {
                                atananyazici = frmAnaForm.spr4;
                            }
                            if (sonyazici == "SPR5")
                            {
                                atananyazici = frmAnaForm.spr5;
                            }
                            if (sonyazici == "SPR6")
                            {
                                atananyazici = frmAnaForm.spr6;
                            }
                            if (sonyazici == "SPR7")
                            {
                                atananyazici = frmAnaForm.spr7;
                            }
                            if (sonyazici == "SPR8")
                            {
                                atananyazici = frmAnaForm.spr8;
                            }
                            if (sonyazici == "SPR9")
                            {
                                atananyazici = frmAnaForm.spr9;
                            }
                            if (sonyazici == "SPR10")
                            {
                                atananyazici = frmAnaForm.spr10;
                            }
                            if (sonyazici == "ADS1")
                            {
                                atananyazici = frmAnaForm.ads1;
                            }
                            if (sonyazici == "ADS2")
                            {
                                atananyazici = frmAnaForm.ads2;
                            }
                            #endregion
                            pDocIade.PrinterSettings.PrinterName = atananyazici;// sonyazici;
                            suankiprinter = sonyazici;
                            atananyazici = sonyazici;
                            pDocIade.Print();
                            atananyazici = "";
                            sonyazici = printeradi;
                         
                        }
                    }
                    else
                    {
                        sonyazici = printeradi;
                        ////////printDocument1.PrinterSettings.PrinterName = sonyazici;
                    }
                    //////////sonyazici = printeradi;
                    //////////printDocument1.PrinterSettings.PrinterName = sonyazici;//dr7["Kategori_Printer"].ToString();
                    //e.PageSettings.PrinterSettings.PrinterName="star2";
                    //printPreviewDialog1.ShowDialog(this);
                    //printDocument1.PrinterSettings.PrinterName = "SPR1";

                    if (sayac == drc7.Count - 1)
                    {
                        #region yazici adi bul
                        if (printeradi == "SPR1")
                        {
                            atananyazici = frmAnaForm.spr1;
                        }
                        if (printeradi == "SPR2")
                        {
                            atananyazici = frmAnaForm.spr2;
                        }
                        if (printeradi == "SPR3")
                        {
                            atananyazici = frmAnaForm.spr3;
                        }
                        if (printeradi == "SPR4")
                        {
                            atananyazici = frmAnaForm.spr4;
                        }
                        if (printeradi == "SPR5")
                        {
                            atananyazici = frmAnaForm.spr5;
                        }
                        if (printeradi == "SPR6")
                        {
                            atananyazici = frmAnaForm.spr6;
                        }
                        if (printeradi == "SPR7")
                        {
                            atananyazici = frmAnaForm.spr7;
                        }
                        if (printeradi == "SPR8")
                        {
                            atananyazici = frmAnaForm.spr8;
                        }
                        if (printeradi == "SPR9")
                        {
                            atananyazici = frmAnaForm.spr9;
                        }
                        if (printeradi == "SPR10")
                        {
                            atananyazici = frmAnaForm.spr10;
                        }
                        if (printeradi == "ADS1")
                        {
                            atananyazici = frmAnaForm.ads1;
                        }
                        if (printeradi == "ADS2")
                        {
                            atananyazici = frmAnaForm.ads2;
                        }
                        #endregion
                        pDocIade.PrinterSettings.PrinterName = atananyazici;// printeradi;
                        suankiprinter = printeradi;
                        atananyazici = printeradi;
                        pDocIade.Print();
                        atananyazici = "";
                        sonyazici = printeradi;
                        
                    }
                    sayac++;
                }
            }
            #endregion
            else
            {
                #region kategori seçili değilse bölümü
                sqlCon.Close();
                sqlCon.Open();
                //SqlCommand mycmd8 = new SqlCommand("select stk_krt_yazici from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_durum=@2 and stk_krt_yazdirilsin='1'  group by stk_krt_yazici ", sqlCon);
                SqlCommand mycmd8 = new SqlCommand("select stk_krt_yazici from sip_iade_tbl inner join stk_krt_tbl on stk_krt_id=sip_iade_stk_krt_id where sip_iade_adisyon_no=@1 "+kosul+" and stk_krt_yazdirilsin='1'  group by stk_krt_yazici ", sqlCon);
                
                mycmd8.Parameters.Clear();
                mycmd8.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                mycmd8.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
                SqlDataAdapter myadpt8 = new SqlDataAdapter(mycmd8);
                DataSet ds8 = new DataSet();
                myadpt8.Fill(ds8);
                DataRowCollection drc8 = ds8.Tables[0].Rows;
                int sayi8 = drc8.Count;
                if (sayi8 > 0)
                {
                    string sonyazici2 = "";
                    int sayac2 = 0;
                    foreach (DataRow dr8 in drc8)
                    {
                        ////////kategori = "1";//dr7["Kategori_Grub"].ToString();
                        ////////printeradi = dr8["stk_krt_yazici"].ToString();
                        //////////printDocument1.PrinterSettings.PrinterName = dr7["Kategori_Printer"].ToString();
                        //////////e.PageSettings.PrinterSettings.PrinterName="star2";
                        //////////printPreviewDialog1.ShowDialog(this);
                        ////////printDocument1.PrinterSettings.PrinterName = "SPR1";
                        //kategori = dr7["Kategori_Grub"].ToString();
                        printeradi = dr8["stk_krt_yazici"].ToString();
                        if (sonyazici2 != "")
                        {
                            if (printeradi != sonyazici2)
                            {
                                #region yazici adi bul
                                if (sonyazici2 == "SPR1")
                                {
                                    atananyazici = frmAnaForm.spr1;
                                }
                                if (sonyazici2 == "SPR2")
                                {
                                    atananyazici = frmAnaForm.spr2;
                                }
                                if (sonyazici2 == "SPR3")
                                {
                                    atananyazici = frmAnaForm.spr3;
                                }
                                if (sonyazici2 == "SPR4")
                                {
                                    atananyazici = frmAnaForm.spr4;
                                }
                                if (sonyazici2 == "SPR5")
                                {
                                    atananyazici = frmAnaForm.spr5;
                                }
                                if (sonyazici2 == "SPR6")
                                {
                                    atananyazici = frmAnaForm.spr6;
                                }
                                if (sonyazici2 == "SPR7")
                                {
                                    atananyazici = frmAnaForm.spr7;
                                }
                                if (sonyazici2 == "SPR8")
                                {
                                    atananyazici = frmAnaForm.spr8;
                                }
                                if (sonyazici2 == "SPR9")
                                {
                                    atananyazici = frmAnaForm.spr9;
                                }
                                if (sonyazici2 == "SPR10")
                                {
                                    atananyazici = frmAnaForm.spr10;
                                }
                                if (sonyazici2 == "ADS1")
                                {
                                    atananyazici = frmAnaForm.ads1;
                                }
                                if (sonyazici2 == "ADS2")
                                {
                                    atananyazici = frmAnaForm.ads2;
                                }
                                #endregion
                                printDocument1.PrinterSettings.PrinterName = atananyazici;// sonyazici2;
                                suankiprinter = sonyazici2;
                                atananyazici = sonyazici2;
                                printDocument1.Print();
                                atananyazici = "";
                                sonyazici2 = printeradi;
                               
                            }
                        }
                        else
                        {
                            sonyazici2 = printeradi;
                            ////////printDocument1.PrinterSettings.PrinterName = sonyazici;
                        }
                        if (sayac2 == drc8.Count - 1)
                        {
                            #region yazici adi bul
                            if (printeradi == "SPR1")
                            {
                                atananyazici = frmAnaForm.spr1;
                            }
                            if (printeradi == "SPR2")
                            {
                                atananyazici = frmAnaForm.spr2;
                            }
                            if (printeradi == "SPR3")
                            {
                                atananyazici = frmAnaForm.spr3;
                            }
                            if (printeradi == "SPR4")
                            {
                                atananyazici = frmAnaForm.spr4;
                            }
                            if (printeradi == "SPR5")
                            {
                                atananyazici = frmAnaForm.spr5;
                            }
                            if (printeradi == "SPR6")
                            {
                                atananyazici = frmAnaForm.spr6;
                            }
                            if (printeradi == "SPR7")
                            {
                                atananyazici = frmAnaForm.spr7;
                            }
                            if (printeradi == "SPR8")
                            {
                                atananyazici = frmAnaForm.spr8;
                            }
                            if (printeradi == "SPR9")
                            {
                                atananyazici = frmAnaForm.spr9;
                            }
                            if (printeradi == "SPR10")
                            {
                                atananyazici = frmAnaForm.spr10;
                            }
                            if (printeradi == "ADS1")
                            {
                                atananyazici = frmAnaForm.ads1;
                            }
                            if (printeradi == "ADS2")
                            {
                                atananyazici = frmAnaForm.ads2;
                            }
                            #endregion
                            pDocIade.PrinterSettings.PrinterName = atananyazici;// printeradi;
                            suankiprinter = printeradi;
                            atananyazici = printeradi;
                            pDocIade.Print();
                            atananyazici = "";
                            sonyazici2 = printeradi;
                           
                        }
                        sayac2++;

                    }
                    /////////printDocument1.Print();
                }
                #endregion
            }
            #endregion
           
        }
        private void sipTempTutarUpdate(string sip_temp_id, double iadeTutar)
        {
            try
            {
                string oncekiTutar = baglanti.SqlSonucu("select sip_temp_tutar from sip_temp_tbl " +
                    "where sip_temp_id='" + sip_temp_id + "'");
                double yeniTutar = Convert.ToDouble(oncekiTutar) - iadeTutar;

                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "update sip_temp_tbl set sip_temp_tutar='" + yeniTutar.ToString() + "' " +
                    "where sip_temp_id='" + sip_temp_id + "'";
                if (sqlCmd.ExecuteNonQuery() < 1)
                {
                    MessageBox.Show(Dil.MetinCevir("KAYIT_ISLEMI_GERCEKLESMEDI"), Dil.MetinCevir("HATA_:_UPDATE sip_temp_tbl"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                sqlCon.Close();
            }
            catch
            {
                sqlCon.Close();
            }
        }

        private void btnKuryeSec_Click(object sender, EventArgs e)
        {
            if (KuryeSecilmisMi() == true)
            {
                baglanti.sqlCumlesiYolla("update sip_detay_tbl set sip_detay_kurye_id='"+cmbKurye.SelectedValue.ToString()+"' "+
                    "where sip_detay_adisyon_no='"+frmAnaForm.adisyonNo+"'");
                pnKurye.Visible = false;
                pnListe.Enabled = true;
                btnKuryeIptal.Visible = true;
                label67.Visible = true;
                txtBarkod.Visible = true;
                txtBarkod.Focus();
            }
        }

        private void btnYeniMusKaydet_Click(object sender, EventArgs e)
        {
            if (txtYeniMusAd.Text == "")
            {
                MessageBox.Show(Dil.MetinCevir("MUSTERI_ADI_BELIRTMELISINIZ."),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                txtYeniMusAd.Focus();
                return;
            }
            if (txtYeniMusAdres1.Text == "" && txtYeniMusAdres2.Text == "" && txtYeniMusAdres3.Text == "")
            {
                MessageBox.Show(Dil.MetinCevir("MUSTERI_ADRESI_BELIRTMELISINIZ."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtYeniMusAdres1.Focus();
                return;
            }
            if (txtYeniMusTelefon.Text.Length < 11)
            {
                MessageBox.Show(Dil.MetinCevir("MUSTERI_TELEFONU_BELIRTMELISINIZ."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtYeniMusTelefon.Focus();
                return;
            }
            YeniMusteriKaydet();

        }

        private void musteriYeniEkranTemizle()
        {
            txtYeniMusAd.Text = "";
            txtYeniMusAdres1.Text = "";
            txtYeniMusAdres2.Text = "";
            txtYeniMusAdres3.Text = "";
            txtYeniMusTelefon.Text = "";
            txtYeniMusAd.Focus();
        }

        private void YeniMusteriKaydet()
        {
            string cariKod = baglanti.evrakNoUretWhere("cr_krt_kod", "cr_krt_tbl", "cr_krt_id", "cr_krt_durum='1'");
            string sehirId = cmbSehir.SelectedValue.ToString();
            string ulkeId = "35";//TÜRKİYE
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "insert into cr_krt_tbl(cr_krt_tur,cr_krt_kod,cr_krt_unvan,cr_krt_faturaadres1,"
                        + "cr_krt_faturaadres2,cr_krt_faturaadres3,cr_krt_fatura_shr_id,cr_krt_fatura_ulke_id,cr_krt_fatura_postakod,"
                        + "cr_krt_faturavergidaire,cr_krt_faturavergino,cr_krt_teslimatadres1,cr_krt_teslimatadres2,"
                        + "cr_krt_teslimatadres3,cr_krt_teslimat_shr_id,cr_krt_teslimat_ulke_id,cr_krt_teslimat_postakod,"
                        + "cr_krt_telefonno1,cr_krt_faks,cr_krt_eposta,cr_krt_yetkili,cr_krt_aciklama,cr_krt_web,"
                        + "cr_krt_iskonto,cr_krt_ozl_kd_id,cr_krt_odemesekli_id,cr_krt_fiyat_id,"
                        + "cr_krt_kargo_ust_id,cr_krt_vade,cr_krt_musteri_grup_id,cr_krt_satis_gorevli_id,"
                        + "cr_krt_kredi_limit,cr_krt_kredi_fyt_birim_id,cr_krt_ek_kllnc_tnm_id,cr_krt_ek_kayit_zaman,"
                        + " cr_krt_satis_bolge_id,cr_krt_kargo_odeme_id,cr_krt_telefonno2,cr_krt_fatura_doviz_tip,"
                        + " cr_krt_fatura_fyt_brm_id,cr_krt_mhsb_kod,cr_krt_gsm_no) "
                        + " values('0','" + cariKod + "','" + txtYeniMusAd.Text + "','" + txtYeniMusAdres1.Text + "','" + txtYeniMusAdres2.Text + "','" + txtYeniMusAdres3.Text + "',"
                        + "'"+sehirId+"','"+ulkeId+"','','','',"
                        + "'" + txtYeniMusAdres1.Text + "','" + txtYeniMusAdres2.Text + "','" + txtYeniMusAdres3.Text + "','"+sehirId+"','"+ulkeId+"',"
                        + "'','" + txtYeniMusTelefon.Text + "','0','','','','','0','_______________',"
                        + "'0','0','0','0','0',"
                        + "'0','0','0','" + frmAnaForm.kullaniciId + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," +
                        "'0','0','0','0','0'," +
                        "'','0')";
            sqlCmd.ExecuteNonQuery();
            sqlCon.Close();
            MusteriListeDoldur();
            musteriYeniEkranTemizle();
        }

        private void MusteriListeDoldur()
        {
            listMusteri.Items.Clear();

            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select cr_krt_id as id,cr_krt_kod as kod,cr_krt_unvan as ad," +
                    "cr_krt_faturaadres1 as adres1,cr_krt_faturaadres2 as adres2,cr_krt_faturaadres3 as adres3," +
                    "cr_krt_telefonno1 as telefon " +
                    "from cr_krt_tbl where cr_krt_durum='1' and (cr_krt_tur!='1' and cr_krt_tur!='3') " +
                    "and upper(cr_krt_kod) like '" + txtKodAra.Text.ToUpper() + "%' " +
                    "and upper(cr_krt_unvan) like '" + txtAdAra.Text.ToUpper() + "%' " +
                    "and upper(cr_krt_telefonno1) like '" + txtTelAra.Text.ToUpper() + "%' "+
                    "and upper(cr_krt_faturaadres1) like '"+textBox3.Text.ToUpper()+"%'";//MÜŞTERİ VEYA MÜŞTERİ-TEDARİKÇİ OLANLAR           
            SqlDataReader dr = sqlCmd.ExecuteReader();
            int artir = 0;
            while (dr.Read())
            {

                artir = artir + 1;
                if (artir <= 30)
                {
                    ListViewItem lvi = new ListViewItem(new string[]{

																		dr["id"].ToString(),
                                                                        dr["kod"].ToString(),
																		dr["ad"].ToString(),
																		dr["adres1"].ToString()+" "+ dr["adres2"].ToString()+" "+dr["adres3"].ToString(),
																		dr["telefon"].ToString(),
					}, -1);

                    listMusteri.Items.Add(lvi);
                    int renk = listMusteri.Items.Count - 1;
                    if (renk % 2 == 0)
                    {
                        listMusteri.Items[renk].BackColor = Color.FromArgb(236, 244, 252);
                    }
                    else
                    {
                        listMusteri.Items[renk].BackColor = Color.White;
                    }
                }
                else
                {
                    PaketListeSatirYukseklikleriniUygula();
                    return;
                }
            }

            PaketListeSatirYukseklikleriniUygula();
        }

        private void txtKodAra_TextChanged(object sender, EventArgs e)
        {
            MusteriListeDoldur();
        }

        private void txtAdAra_TextChanged(object sender, EventArgs e)
        {
            MusteriListeDoldur();
        }

        private void txtTelAra_TextChanged(object sender, EventArgs e)
        {
            MusteriListeDoldur();
        }

        private void PaketSiparisDoldur()
        {
            #region AÇIK OLAN PAKET SİPARİŞ İŞLEMLERİ LİSTELENİYOR.
            listPaketListe.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select sip_detay_id as id,sip_detay_adisyon_no as adisyonNo,"+
                "sip_detay_alt_adisyon as altAdisyon,sip_detay_acilis_tarih as tarih," +
                "cr_krt_kod as kod,cr_krt_unvan as ad,cr_krt_faturaadres1 as adres1,"+
                "cr_krt_faturaadres2 as adres2,cr_krt_faturaadres3 as adres3," +
                "cr_krt_telefonno1 as telefon,kullanici_ad as kurye,cr_krt_id,sip_detay_teslim_tar " +
                "from sip_detay_tbl " +
                "inner join cr_krt_tbl on sip_detay_cr_krt_id=cr_krt_id " +
                "inner join kullanici on sip_detay_kurye_id=kullanici_id "+
                "WHERE sip_detay_masa_durum='0' and sip_detay_hesap_tipi='2' " +
                "order by sip_detay_adisyon_no desc";

            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                string tarih = Convert.ToDateTime(dr["tarih"].ToString()).ToString("HH:mm:ss");
                ListViewItem lvi = new ListViewItem(new string[]{

																		dr["adisyonNo"].ToString(),
                                                                        dr["kod"].ToString(),
																		dr["ad"].ToString(),
																		dr["adres1"].ToString()+" "+dr["adres2"].ToString()+" "+dr["adres3"].ToString(),
																		dr["telefon"].ToString(),
																		tarih,
																		dr["altAdisyon"].ToString(),
                                                                        dr["kurye"].ToString(),
                                                                        dr["cr_krt_id"].ToString(),
                                                                         dr["sip_detay_teslim_tar"].ToString(),
					}, -1);

                listPaketListe.Items.Add(lvi);
                int renk = listPaketListe.Items.Count - 1;
                if (renk % 2 == 0)
                    listPaketListe.Items[renk].BackColor = Color.FromArgb(236, 244, 252);
                else
                    listPaketListe.Items[renk].BackColor = Color.White;
            }
            sqlCon.Close();
            #endregion
            PaketListeSatirYukseklikleriniUygula();
        }

        private void btnSiparisDuzelt_Click(object sender, EventArgs e)
        {
            if (listPaketListe.SelectedItems.Count == 0)
            {
                MessageBox.Show(Dil.MetinCevir("SIPARIS_SECMELISINIZ."),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                return;
            }
            artiDurum = "0";
            btnArti.BackColor = System.Drawing.Color.FromArgb(192, 0, 0);
            frmAnaForm.adisyonNo = listPaketListe.SelectedItems[0].SubItems[0].Text;
            musteriId = listPaketListe.SelectedItems[0].SubItems[8].Text;
            lblSecilenMusteriAd.Text = listPaketListe.SelectedItems[0].SubItems[2].Text;
            SatisUrunDoldur();
            AdisyonVeIndirimTutarGetir();
            KalanHesapla();
                                 
            lblAdisyonNo.Text = frmAnaForm.adisyonNo;
            lblGarsonAd.Text = baglanti.SqlSonucu("select kullanici_ad from kullanici where kullanici_id='" + frmAnaForm.kullaniciId + "'");
            KuryeDoldur();
            cmbKurye.SelectedValue = baglanti.SqlSonucu("select sip_detay_kurye_id from sip_detay_tbl where sip_detay_adisyon_no='"+frmAnaForm.adisyonNo+"'");
            lblTarih.Text = DateTime.Today.ToString("dd.MM.yyyy");
            listUrun.Size = PaketListUrunBoyutu(583, 293);
            KategoriDoldur();
            label2.Visible = true;
            txtBarkod.Visible = true;
            txtBarkod.Focus();
            tabForm.SelectedTab = tabIki;
        }

        private void btnSiparisIptal_Click(object sender, EventArgs e)
        {
            #region SEÇİLEN SİPARİŞ İPTAL EDİLİYOR
            if (listPaketListe.SelectedItems.Count > 0)
            {
                string secilenAdisyonNo=listPaketListe.Items[listPaketListe.SelectedItems[0].Index].SubItems[0].Text;
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "select sip_temp_id from sip_temp_tbl "+
                    "where sip_temp_adisyon_no='"+secilenAdisyonNo+"' and sip_temp_durum='1'";
                SqlDataReader dr = sqlCmd.ExecuteReader();
                if (dr.Read())
                {
                    sqlCon.Close();
                    MessageBox.Show(Dil.MetinCevir("SIPARISIN_URUNU_GONDERILMISTIR._IPTAL_EDILEMEZ."), Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                }
                else
                {
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCmd.CommandText = "delete from sip_detay_tbl where sip_detay_adisyon_no='"+secilenAdisyonNo+"'";
                    if (sqlCmd.ExecuteNonQuery() < 1)
                    {
                        sqlCon.Close();
                    }
                    else
                    {
                        DataTable tablo = baglanti.TabloyaCek("select sip_temp_id,sip_temp_stk_krt_id,"+
                            "sip_temp_miktar,sip_temp_tutar from sip_temp_tbl "+
                            "where sip_temp_adisyon_no='"+secilenAdisyonNo+"'");
                        for (int s = 0; s < tablo.Rows.Count; s++)
                        {
                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCmd.CommandText = "delete from sip_temp_tbl where sip_temp_id='" + tablo.Rows[s]["sip_temp_id"].ToString() + "'";
                            sqlCmd.ExecuteNonQuery();
                            sqlCon.Close();
                            baglanti.SipIptalTblInsert(secilenAdisyonNo, tablo.Rows[s]["sip_temp_stk_krt_id"].ToString(), tablo.Rows[s]["sip_temp_miktar"].ToString(), tablo.Rows[s]["sip_temp_tutar"].ToString(), tablo.Rows[s]["sip_temp_id"].ToString(), frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "2");
                            if (tablo.Rows[s]["sip_temp_stk_krt_id"].ToString() == "1")//KARIŞIK İSE
                            {
                                string sip_temp_id = tablo.Rows[s]["sip_temp_id"].ToString();// KARIŞIK ÜRÜNÜN sip_temp_id değeri
                                DataTable altTbl = baglanti.TabloyaCek("select sip_temp_alt_id," +
                                 "sip_temp_alt_stk_krt_id,sip_temp_alt_miktar,sip_temp_alt_tutar from sip_temp_alt_tbl " +
                                 "where sip_temp_alt_ust_id='" + sip_temp_id + "'");
                                for (int y = 0; y < altTbl.Rows.Count; y++)
                                {
                                    baglanti.SipIptalAltTblInsert(secilenAdisyonNo, altTbl.Rows[y]["sip_temp_alt_stk_krt_id"].ToString(), altTbl.Rows[y]["sip_temp_alt_miktar"].ToString(), altTbl.Rows[y]["sip_temp_alt_tutar"].ToString(), altTbl.Rows[y]["sip_temp_alt_id"].ToString(), sip_temp_id, frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "2");
                                }

                            }         
                        }
                        if (tablo.Rows.Count == 0)
                        {
                            baglanti.SipIptalTblInsert(secilenAdisyonNo,"0", "0", "0", "0", frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "2");
                        }
                        baglanti.CariBakiyeSil(secilenAdisyonNo);
                        baglanti.HesapHareketSil(secilenAdisyonNo);
                        baglanti.OdemeTblSil(secilenAdisyonNo);
                        PaketSiparisDoldur();
                    }
                }
            }
            else
            {
                MessageBox.Show("SİPARİŞ SEÇMELİSİNİZ.", Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
            }
            #endregion
        }

        private void btnOzellik_Click(object sender, EventArgs e)
        {
            if (listUrun.SelectedItems.Count == 0)
            {
                MessageBox.Show(Dil.MetinCevir("URUN_SECMELISINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            frmEkOzellik.stk_krt_id = listUrun.SelectedItems[0].SubItems[7].Text;
            frmEkOzellik.sip_temp_id = listUrun.SelectedItems[0].SubItems[0].Text;
            frmEkOzellik.kategori_id = listUrun.SelectedItems[0].SubItems[8].Text;
            frmEkOzellik.kullaniciId = frmAnaForm.kullaniciId;
            frmEkOzellik.islemTip = "3";
            frmEkOzellik frm = new frmEkOzellik();
            frm.lblUrunAd.Text = listUrun.SelectedItems[0].SubItems[1].Text;
            frm.ShowDialog();
            SatisUrunDoldur();
        }

        private void linkCallerId_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            #region GELEN ARAMALARIN BİLGİSİNİ CALLER ID FORMUNDAN AL VE LİSTEYE YAZ
            listGelenArama.Items.Clear();
            for (int s = 0; s < ((ListView)frmAnaForm.callerIdForm.Controls["groupForm"].Controls["listGelen"]).Items.Count; s++)
            {
                string hat = ((ListView)frmAnaForm.callerIdForm.Controls["groupForm"].Controls["listGelen"]).Items[s].SubItems[0].Text;
                string saat = ((ListView)frmAnaForm.callerIdForm.Controls["groupForm"].Controls["listGelen"]).Items[s].SubItems[1].Text;
                string numara = ((ListView)frmAnaForm.callerIdForm.Controls["groupForm"].Controls["listGelen"]).Items[s].SubItems[2].Text;
                string index = ((ListView)frmAnaForm.callerIdForm.Controls["groupForm"].Controls["listGelen"]).Items[s].SubItems[3].Text;
                string musteri = ((ListView)frmAnaForm.callerIdForm.Controls["groupForm"].Controls["listGelen"]).Items[s].SubItems[4].Text;
                ListViewItem lvi = new ListViewItem(new string[]{
                    hat,
                    saat,                       
                    numara,	
					index,
                    musteri,
                    }, -1);
                listGelenArama.Items.Add(lvi);
            }
            #endregion

            pnGelenArama.Visible = true;
            PaketListeSatirYukseklikleriniUygula();
        }
        private void yaz()
        {
            KullaniciBul();
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            gonderimtipi = "1";
            yazdirmasekli = "1";
            if (frmAnaForm.gonderimtipi == "1")
            {
                #region yazıcılı gönder

                if (frmAnaForm.yazdirmasekli == "1")
                {
                    #region kategori seçili ise gonder bolumu
                    sqlCon.Close();
                    sqlCon.Open();
                    //SqlCommand mycmd7 = new SqlCommand("select Kategori_Grub,Kategori_Printer,"+
                    //" sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar from "+
                    //"sip_temp_tbl inner join " +
                    //"stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id inner join tbl_kategori_urun " +
                    //"on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on " +
                    //"Kategori_id=tbl_kategori_urun_kat_id where sip_temp_adisyon_no=@1 " +
                    //"and sip_temp_durum=@2 and stk_krt_yazdirilsin='1' group by Kategori_Grub,Kategori_Printer,"+
                    //" sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar", sqlCon);
                    SqlCommand mycmd7 = new SqlCommand("select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id,Kategori_Printer,Kategori_Grub from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id inner join tbl_kategori_urun on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on Kategori_id=tbl_kategori_urun_kat_id where sip_temp_adisyon_no=@1 and sip_temp_durum='0' and Kategori_Printer!='' and stk_krt_yazdirilsin='1' group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id,Kategori_Printer,Kategori_Grub", sqlCon);
                    mycmd7.Parameters.Clear();
                    mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
                    SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);

                    DataSet ds7 = new DataSet();
                    myadpt7.Fill(ds7);
                    DataRowCollection drc7 = ds7.Tables[0].Rows;
                    int sayi7 = drc7.Count;
                    #region eski code
                    //////////////////if (sayi7 > 0)
                    //////////////////{
                    //////////////////    foreach (DataRow dr7 in drc7)
                    //////////////////    {
                    //////////////////        kategori = dr7["Kategori_Grub"].ToString();
                    //////////////////        printeradi = dr7["Kategori_Printer"].ToString();
                    //////////////////        printDocument1.PrinterSettings.PrinterName = dr7["Kategori_Printer"].ToString();
                    //////////////////        //e.PageSettings.PrinterSettings.PrinterName="star2";
                    //////////////////        //printPreviewDialog1.ShowDialog(this);
                    //////////////////        //printDocument1.PrinterSettings.PrinterName = "SPR1";

                    //////////////////    }
                    //////////////////    printDocument1.Print();

                    //////////////////}
                    //////////////////#endregion
                    //////////////////else
                    //////////////////{
                    //////////////////    #region kategori seçili değilse bölümü
                    //////////////////    sqlCon.Close();
                    //////////////////    sqlCon.Open();
                    //////////////////    SqlCommand mycmd8 = new SqlCommand("select stk_krt_yazici from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_durum=@2 and stk_krt_yazdirilsin='1'  group by stk_krt_yazici ", sqlCon);
                    //////////////////    mycmd8.Parameters.Clear();
                    //////////////////    mycmd8.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    //////////////////    mycmd8.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
                    //////////////////    SqlDataAdapter myadpt8 = new SqlDataAdapter(mycmd8);
                    //////////////////    DataSet ds8 = new DataSet();
                    //////////////////    myadpt8.Fill(ds8);
                    //////////////////    DataRowCollection drc8 = ds8.Tables[0].Rows;
                    //////////////////    int sayi8 = drc8.Count;
                    //////////////////    if (sayi8 > 0)
                    //////////////////    {

                    //////////////////        foreach (DataRow dr8 in drc8)
                    //////////////////        {
                    //////////////////            kategori = "1";//dr7["Kategori_Grub"].ToString();
                    //////////////////            printeradi = dr8["stk_krt_yazici"].ToString();
                    //////////////////            //printDocument1.PrinterSettings.PrinterName = dr7["Kategori_Printer"].ToString();
                    //////////////////            //e.PageSettings.PrinterSettings.PrinterName="star2";
                    //////////////////            //printPreviewDialog1.ShowDialog(this);
                    //////////////////            printDocument1.PrinterSettings.PrinterName = printeradi;//"SPR1";

                    //////////////////        }
                    //////////////////        printDocument1.Print();
                    //////////////////    }
                        #endregion
                    if (sayi7 > 0)
                    {
                        string sonyazici = "";
                        int sayac = 0;
                        foreach (DataRow dr7 in drc7)
                        {
                            ////////////    kategori = dr7["Kategori_Grub"].ToString();
                            ////////////    printeradi = dr7["Kategori_Printer"].ToString();
                            ////////////    printDocument1.PrinterSettings.PrinterName = dr7["Kategori_Printer"].ToString();
                            ////////////    //e.PageSettings.PrinterSettings.PrinterName="star2";
                            ////////////    //printPreviewDialog1.ShowDialog(this);
                            ////////////    //printDocument1.PrinterSettings.PrinterName = "SPR1";
                            ////////////    printDocument1.Print();
                            ////////////}
                            kategori = dr7["Kategori_Grub"].ToString();
                            printeradi = dr7["Kategori_Printer"].ToString();
                            if (sonyazici != "")
                            {
                                if (printeradi != sonyazici)
                                {
                                    #region yazici adi bul
                                    if (sonyazici == "SPR1")
                                    {
                                        atananyazici = frmAnaForm.spr1;
                                    }
                                    if (sonyazici == "SPR2")
                                    {
                                        atananyazici = frmAnaForm.spr2;
                                    }
                                    if (sonyazici == "SPR3")
                                    {
                                        atananyazici = frmAnaForm.spr3;
                                    }
                                    if (sonyazici == "SPR4")
                                    {
                                        atananyazici = frmAnaForm.spr4;
                                    }
                                    if (sonyazici == "SPR5")
                                    {
                                        atananyazici = frmAnaForm.spr5;
                                    }
                                    if (sonyazici == "SPR6")
                                    {
                                        atananyazici = frmAnaForm.spr6;
                                    }
                                    if (sonyazici == "SPR7")
                                    {
                                        atananyazici = frmAnaForm.spr7;
                                    }
                                    if (sonyazici == "SPR8")
                                    {
                                        atananyazici = frmAnaForm.spr8;
                                    }
                                    if (sonyazici == "SPR9")
                                    {
                                        atananyazici = frmAnaForm.spr9;
                                    }
                                    if (sonyazici == "SPR10")
                                    {
                                        atananyazici = frmAnaForm.spr10;
                                    }
                                    if (sonyazici == "ADS1")
                                    {
                                        atananyazici = frmAnaForm.ads1;
                                    }
                                    if (sonyazici == "ADS2")
                                    {
                                        atananyazici = frmAnaForm.ads2;
                                    }
                                    #endregion
                                    printDocument1.PrinterSettings.PrinterName = atananyazici;// sonyazici;
                                    atananyazici = sonyazici;
                                    printDocument1.Print();
                                    atananyazici = "";
                                    sonyazici = printeradi;
                                }
                            }
                            else
                            {
                                sonyazici = printeradi;
                                ////////printDocument1.PrinterSettings.PrinterName = sonyazici;
                            }
                            //////////sonyazici = printeradi;
                            //////////printDocument1.PrinterSettings.PrinterName = sonyazici;//dr7["Kategori_Printer"].ToString();
                            //e.PageSettings.PrinterSettings.PrinterName="star2";
                            //printPreviewDialog1.ShowDialog(this);
                            //printDocument1.PrinterSettings.PrinterName = "SPR1";
                           
                            if (sayac == drc7.Count - 1)
                            {
                                #region yazici adi bul
                                if (printeradi == "SPR1")
                                {
                                    atananyazici = frmAnaForm.spr1;
                                }
                                if (printeradi == "SPR2")
                                {
                                    atananyazici = frmAnaForm.spr2;
                                }
                                if (printeradi == "SPR3")
                                {
                                    atananyazici = frmAnaForm.spr3;
                                }
                                if (printeradi == "SPR4")
                                {
                                    atananyazici = frmAnaForm.spr4;
                                }
                                if (printeradi == "SPR5")
                                {
                                    atananyazici = frmAnaForm.spr5;
                                }
                                if (printeradi == "SPR6")
                                {
                                    atananyazici = frmAnaForm.spr6;
                                }
                                if (printeradi == "SPR7")
                                {
                                    atananyazici = frmAnaForm.spr7;
                                }
                                if (printeradi == "SPR8")
                                {
                                    atananyazici = frmAnaForm.spr8;
                                }
                                if (printeradi == "SPR9")
                                {
                                    atananyazici = frmAnaForm.spr9;
                                }
                                if (printeradi == "SPR10")
                                {
                                    atananyazici = frmAnaForm.spr10;
                                }
                                if (printeradi == "ADS1")
                                {
                                    atananyazici = frmAnaForm.ads1;
                                }
                                if (printeradi == "ADS2")
                                {
                                    atananyazici = frmAnaForm.ads2;
                                }
                                #endregion
                                printDocument1.PrinterSettings.PrinterName = atananyazici;// printeradi;
                                atananyazici = printeradi;
                                printDocument1.Print();
                                atananyazici = "";
                                sonyazici = printeradi;
                            }
                            sayac++;
                        }
                    }
                    #endregion
                    else
                    {
                        #region kategori seçili değilse bölümü
                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmd8 = new SqlCommand("select stk_krt_yazici from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_durum=@2 and stk_krt_yazdirilsin='1'  group by stk_krt_yazici ", sqlCon);
                        mycmd8.Parameters.Clear();
                        mycmd8.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        mycmd8.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
                        SqlDataAdapter myadpt8 = new SqlDataAdapter(mycmd8);
                        DataSet ds8 = new DataSet();
                        myadpt8.Fill(ds8);
                        DataRowCollection drc8 = ds8.Tables[0].Rows;
                        int sayi8 = drc8.Count;
                        if (sayi8 > 0)
                        {
                            string sonyazici2 = "";
                            int sayac2 = 0;
                            foreach (DataRow dr8 in drc8)
                            {
                                ////////kategori = "1";//dr7["Kategori_Grub"].ToString();
                                ////////printeradi = dr8["stk_krt_yazici"].ToString();
                                //////////printDocument1.PrinterSettings.PrinterName = dr7["Kategori_Printer"].ToString();
                                //////////e.PageSettings.PrinterSettings.PrinterName="star2";
                                //////////printPreviewDialog1.ShowDialog(this);
                                ////////printDocument1.PrinterSettings.PrinterName = "SPR1";
                                //kategori = dr7["Kategori_Grub"].ToString();
                                printeradi = dr8["stk_krt_yazici"].ToString();
                                if (sonyazici2 != "")
                                {
                                    if (printeradi != sonyazici2)
                                    {
                                        #region yazici adi bul
                                        if (sonyazici2 == "SPR1")
                                        {
                                            atananyazici = frmAnaForm.spr1;
                                        }
                                        if (sonyazici2 == "SPR2")
                                        {
                                            atananyazici = frmAnaForm.spr2;
                                        }
                                        if (sonyazici2 == "SPR3")
                                        {
                                            atananyazici = frmAnaForm.spr3;
                                        }
                                        if (sonyazici2 == "SPR4")
                                        {
                                            atananyazici = frmAnaForm.spr4;
                                        }
                                        if (sonyazici2 == "SPR5")
                                        {
                                            atananyazici = frmAnaForm.spr5;
                                        }
                                        if (sonyazici2 == "SPR6")
                                        {
                                            atananyazici = frmAnaForm.spr6;
                                        }
                                        if (sonyazici2 == "SPR7")
                                        {
                                            atananyazici = frmAnaForm.spr7;
                                        }
                                        if (sonyazici2 == "SPR8")
                                        {
                                            atananyazici = frmAnaForm.spr8;
                                        }
                                        if (sonyazici2 == "SPR9")
                                        {
                                            atananyazici = frmAnaForm.spr9;
                                        }
                                        if (sonyazici2 == "SPR10")
                                        {
                                            atananyazici = frmAnaForm.spr10;
                                        }
                                        if (sonyazici2 == "ADS1")
                                        {
                                            atananyazici = frmAnaForm.ads1;
                                        }
                                        if (sonyazici2 == "ADS2")
                                        {
                                            atananyazici = frmAnaForm.ads2;
                                        }
                                        #endregion
                                        printDocument1.PrinterSettings.PrinterName = atananyazici;// sonyazici2;
                                        atananyazici = sonyazici2;
                                        printDocument1.Print();
                                        atananyazici = "";
                                        sonyazici2 = printeradi;
                                    }
                                }
                                else
                                {
                                    sonyazici2 = printeradi;
                                    ////////printDocument1.PrinterSettings.PrinterName = sonyazici;
                                }
                                if (sayac2 == drc8.Count - 1)
                                {
                                    #region yazici adi bul
                                    if (printeradi == "SPR1")
                                    {
                                        atananyazici = frmAnaForm.spr1;
                                    }
                                    if (printeradi == "SPR2")
                                    {
                                        atananyazici = frmAnaForm.spr2;
                                    }
                                    if (printeradi == "SPR3")
                                    {
                                        atananyazici = frmAnaForm.spr3;
                                    }
                                    if (printeradi == "SPR4")
                                    {
                                        atananyazici = frmAnaForm.spr4;
                                    }
                                    if (printeradi == "SPR5")
                                    {
                                        atananyazici = frmAnaForm.spr5;
                                    }
                                    if (printeradi == "SPR6")
                                    {
                                        atananyazici = frmAnaForm.spr6;
                                    }
                                    if (printeradi == "SPR7")
                                    {
                                        atananyazici = frmAnaForm.spr7;
                                    }
                                    if (printeradi == "SPR8")
                                    {
                                        atananyazici = frmAnaForm.spr8;
                                    }
                                    if (printeradi == "SPR9")
                                    {
                                        atananyazici = frmAnaForm.spr9;
                                    }
                                    if (printeradi == "SPR10")
                                    {
                                        atananyazici = frmAnaForm.spr10;
                                    }
                                    if (printeradi == "ADS1")
                                    {
                                        atananyazici = frmAnaForm.ads1;
                                    }
                                    if (printeradi == "ADS2")
                                    {
                                        atananyazici = frmAnaForm.ads2;
                                    }
                                    #endregion
                                    printDocument1.PrinterSettings.PrinterName = atananyazici;// printeradi;
                                    atananyazici = printeradi;
                                    printDocument1.Print();
                                    atananyazici = "";
                                    sonyazici2 = printeradi;
                                }
                                sayac2++;

                            }
                            /////////printDocument1.Print();
                        }
                        #endregion
                    
                    }
                }
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "UPDATE sip_temp_tbl SET sip_temp_durum=@2 WHERE sip_temp_adisyon_no=@1 and sip_temp_durum=@3";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
                sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
                if (sqlCom.ExecuteNonQuery() < 1)
                {
                    MessageBox.Show(Dil.MetinCevir("KAYIT_ISLEMI_GERCEKLESMEDI")+"-UPDATE sip_temp_tbl","HATA");
                    sqlCon.Close();
                }
                else
                {

                }
                #endregion
            }
            else if (frmAnaForm.gonderimtipi == "2")
            {
                #region direkt gönder hiç bir işleme bakma bile

                gondergoruntu();
                #endregion
            }
            else if (frmAnaForm.gonderimtipi == "0")
            {
                #region ekrana gonder seceneği
                ekrangonder();
                #endregion
            }
        }
        private void gondergoruntu()
        {
            #region sadece ürünü gönderme  yapıyor gonder seceneği
            sqlCon.Close();
            sqlCon.Open();
            SqlCommand mycmd = new SqlCommand("UPDATE sip_temp_tbl SET sip_temp_durum=@2 WHERE sip_temp_adisyon_no=@1 and sip_temp_durum=@3", sqlCon);
            mycmd.Parameters.Clear();
            mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
            mycmd.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
            if (mycmd.ExecuteNonQuery() < 1)
            {
                MessageBox.Show(Dil.MetinCevir("GONDERILECEK_URUN_YOK-UPDATE sip_temp_tbl"), "HATA");
                sqlCon.Close();
            }
            else
            {
                sqlCon.Close();
                sqlCon.Open();
                mycmd.CommandText = "update sip_temp_alt_tblsip_temp_alt set sip_temp_alt_durum=@1,sip_temp_alt_saat=@3 where sip_temp_alt_adisyon_no=@2 and sip_temp_alt_durum='0'";
                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = "1";//ürün gönderildi demek oluyor
                mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                mycmd.Parameters.Add("@3", SqlDbType.VarChar).Value = DateTime.Now.ToString("HH:ss:mm");
                if (mycmd.ExecuteNonQuery() < 1)
                {
                    sqlCon.Close();
                }
                else
                {
                    sqlCon.Close();

                }

            }

            #endregion
        }
        private void ekrangonder()
        {
            #region ekranagönderme işlemleri yapılıyor
            #region ekranda çıkmayacak olan ürünleri gönderilmiş duruma getiriyor
            sqlCon.Close();
            sqlCon.Open();
            sqlCom.CommandText = "update sip_temp_tbl set sip_temp_durum=@1 from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id where (sip_temp_adisyon_no=@2) and (sip_temp_durum=@3) and (stk_krt_yazdirilsin='1') ";
            sqlCom.Parameters.Clear();
            sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = '1';
            sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = '0';
            if (sqlCom.ExecuteNonQuery() < 1)
            {
                sqlCon.Close();
            }
            else
            {
                sqlCon.Close();
            }
            #endregion

            sqlCon.Close();
            sqlCon.Open();
            SqlCommand mycmd = new SqlCommand("UPDATE sip_temp_tbl SET sip_temp_durum=@2 WHERE sip_temp_adisyon_no=@1 and sip_temp_durum=@3", sqlCon);
            mycmd.Parameters.Clear();
            mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "2";
            mycmd.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
            if (mycmd.ExecuteNonQuery() < 1)
            {
                sqlCon.Close();
            }
            else
            {
                sqlCon.Close();
                sqlCon.Open();
                mycmd.CommandText = "update sip_temp_alt_tbl set sip_temp_alt_durum=@1,sip_temp_alt_saat=@3 where sip_temp_alt_adisyon_no=@2 and sip_temp_alt_durum='0'";
                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = "1";//ürün gönderildi demek oluyor
                mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                mycmd.Parameters.Add("@3", SqlDbType.VarChar).Value = DateTime.Now.ToString("HH:ss:mm");
                if (mycmd.ExecuteNonQuery() < 1)
                {
                    sqlCon.Close();
                }
                else
                {
                    sqlCon.Close();
                }
            }

            #endregion
        }
        private void KullaniciBul()
        {
            sqlCon.Close();
            sqlCon.Open();
            SqlCommand mycmd = new SqlCommand("select kullanici_ad,masa_ad,sip_detay_kuver_adet from sip_detay_tbl inner join masa_tbl on masa_id=sip_detay_masa_id inner join kullanici on sip_detay_garson_id=kullanici_id where sip_detay_adisyon_no=@1", sqlCon);
            mycmd.Parameters.Clear();
            mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            SqlDataReader mydr = mycmd.ExecuteReader();
            if (mydr.Read())
            {

                garsonAd = mydr.GetString(0).ToString();
                aktifMasaAd = mydr.GetString(1).ToString();
                kuver = mydr.GetString(2).ToString();
                sqlCon.Close();
            }
            else
            {
                //sira=1;
                sqlCon.Close();
            }
        }
        private void btnGonder_Click(object sender, EventArgs e)
        {            
            KullaniciBul();
            frmAnaForm.gonderimtipi = "1";
            frmAnaForm.yazdirmasekli = "1";
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            gonderimtipi = "1";
            yazdirmasekli = "1";
            if (frmAnaForm.gonderimtipi == "1")
            {
                #region yazıcılı gönder

                if (frmAnaForm.yazdirmasekli == "1")
                {
                    #region kategori seçili ise gonder bolumu
                    #region eski code
                    //////////sqlCon.Close();
                    //////////sqlCon.Open();
                    ////////////SqlCommand mycmd7 = new SqlCommand("select Kategori_Grub,Kategori_Printer,"+
                    ////////////" sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar from "+
                    ////////////"sip_temp_tbl inner join " +
                    ////////////"stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id inner join tbl_kategori_urun " +
                    ////////////"on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on " +
                    ////////////"Kategori_id=tbl_kategori_urun_kat_id where sip_temp_adisyon_no=@1 " +
                    ////////////"and sip_temp_durum=@2 and stk_krt_yazdirilsin='1' group by Kategori_Grub,Kategori_Printer,"+
                    ////////////" sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar", sqlCon);
                    //////////SqlCommand mycmd7 = new SqlCommand("select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id,Kategori_Printer,Kategori_Grub from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id inner join tbl_kategori_urun on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on Kategori_id=tbl_kategori_urun_kat_id where sip_temp_adisyon_no=@1 and sip_temp_durum='0' and stk_krt_yazdirilsin='1' group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id,Kategori_Printer,Kategori_Grub", sqlCon);
                    //////////mycmd7.Parameters.Clear();
                    //////////mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    //////////mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
                    //////////SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);

                    //////////DataSet ds7 = new DataSet();
                    //////////myadpt7.Fill(ds7);
                    //////////DataRowCollection drc7 = ds7.Tables[0].Rows;
                    //////////int sayi7 = drc7.Count;
                    //////////if (sayi7 > 0)
                    //////////{
                    //////////    foreach (DataRow dr7 in drc7)
                    //////////    {
                    //////////        kategori = dr7["Kategori_Grub"].ToString();
                    //////////        printeradi = dr7["Kategori_Printer"].ToString();
                    //////////        printDocument1.PrinterSettings.PrinterName = dr7["Kategori_Printer"].ToString();
                    //////////        //e.PageSettings.PrinterSettings.PrinterName="star2";
                    //////////        //printPreviewDialog1.ShowDialog(this);
                    //////////        //printDocument1.PrinterSettings.PrinterName = "SPR1";

                    //////////    }
                    //////////    printDocument1.Print();

                    //////////}
                    //////////#endregion
                    //////////else
                    //////////{
                    //////////    #region kategori seçili değilse bölümü
                    //////////    sqlCon.Close();
                    //////////    sqlCon.Open();
                    //////////    SqlCommand mycmd8 = new SqlCommand("select stk_krt_yazici from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_durum=@2 and stk_krt_yazdirilsin='1'  group by stk_krt_yazici ", sqlCon);
                    //////////    mycmd8.Parameters.Clear();
                    //////////    mycmd8.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    //////////    mycmd8.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
                    //////////    SqlDataAdapter myadpt8 = new SqlDataAdapter(mycmd8);
                    //////////    DataSet ds8 = new DataSet();
                    //////////    myadpt8.Fill(ds8);
                    //////////    DataRowCollection drc8 = ds8.Tables[0].Rows;
                    //////////    int sayi8 = drc8.Count;
                    //////////    if (sayi8 > 0)
                    //////////    {

                    //////////        foreach (DataRow dr8 in drc8)
                    //////////        {
                    //////////            kategori = "1";//dr7["Kategori_Grub"].ToString();
                    //////////            printeradi = dr8["stk_krt_yazici"].ToString();
                    //////////            //printDocument1.PrinterSettings.PrinterName = dr7["Kategori_Printer"].ToString();
                    //////////            //e.PageSettings.PrinterSettings.PrinterName="star2";
                    //////////            //printPreviewDialog1.ShowDialog(this);
                    //////////            printDocument1.PrinterSettings.PrinterName = "SPR1";

                    //////////        }
                    //////////        printDocument1.Print();
                    //////////    }
                    //////////    #endregion
                    //////////}
                    #endregion
                    sqlCon.Close();
                    sqlCon.Open();
                    //SqlCommand mycmd7 = new SqlCommand("select Kategori_Grub,Kategori_Printer,"+
                    //" sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar from "+
                    //"sip_temp_tbl inner join " +
                    //"stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id inner join tbl_kategori_urun " +
                    //"on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on " +
                    //"Kategori_id=tbl_kategori_urun_kat_id where sip_temp_adisyon_no=@1 " +
                    //"and sip_temp_durum=@2 and stk_krt_yazdirilsin='1' group by Kategori_Grub,Kategori_Printer,"+
                    //" sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar", sqlCon);
                    SqlCommand mycmd7 = new SqlCommand("select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id,Kategori_Printer,Kategori_Grub from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id inner join tbl_kategori_urun on stk_krt_id=tbl_kategori_urun_urun_id inner join kategori on Kategori_id=tbl_kategori_urun_kat_id where sip_temp_adisyon_no=@1 and sip_temp_durum='0' and stk_krt_yazdirilsin='1' and Kategori_Printer!='' group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id,Kategori_Printer,Kategori_Grub", sqlCon);
                    mycmd7.Parameters.Clear();
                    mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
                    SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);

                    DataSet ds7 = new DataSet();
                    myadpt7.Fill(ds7);
                    DataRowCollection drc7 = ds7.Tables[0].Rows;
                    int sayi7 = drc7.Count;
                    if (sayi7 > 0)
                    {
                        sonyazici = "";
                        int sayac = 0;
                        foreach (DataRow dr7 in drc7)
                        {
                            ////////////    kategori = dr7["Kategori_Grub"].ToString();
                            ////////////    printeradi = dr7["Kategori_Printer"].ToString();
                            ////////////    printDocument1.PrinterSettings.PrinterName = dr7["Kategori_Printer"].ToString();
                            ////////////    //e.PageSettings.PrinterSettings.PrinterName="star2";
                            ////////////    //printPreviewDialog1.ShowDialog(this);
                            ////////////    //printDocument1.PrinterSettings.PrinterName = "SPR1";
                            ////////////    printDocument1.Print();
                            ////////////}
                            kategori = dr7["Kategori_Grub"].ToString();
                            printeradi = dr7["Kategori_Printer"].ToString();
                            if (sonyazici != "")
                            {
                                if (printeradi != sonyazici)
                                {
                                    #region yazici adi bul
                                    if (sonyazici == "SPR1")
                                    {
                                        atananyazici = frmAnaForm.spr1;
                                    }
                                    if (sonyazici == "SPR2")
                                    {
                                        atananyazici = frmAnaForm.spr2;
                                    }
                                    if (sonyazici == "SPR3")
                                    {
                                        atananyazici = frmAnaForm.spr3;
                                    }
                                    if (sonyazici == "SPR4")
                                    {
                                        atananyazici = frmAnaForm.spr4;
                                    }
                                    if (sonyazici == "SPR5")
                                    {
                                        atananyazici = frmAnaForm.spr5;
                                    }
                                    if (sonyazici == "SPR6")
                                    {
                                        atananyazici = frmAnaForm.spr6;
                                    }
                                    if (sonyazici == "SPR7")
                                    {
                                        atananyazici = frmAnaForm.spr7;
                                    }
                                    if (sonyazici == "SPR8")
                                    {
                                        atananyazici = frmAnaForm.spr8;
                                    }
                                    if (sonyazici == "SPR9")
                                    {
                                        atananyazici = frmAnaForm.spr9;
                                    }
                                    if (sonyazici == "SPR10")
                                    {
                                        atananyazici = frmAnaForm.spr10;
                                    }
                                    if (sonyazici == "ADS1")
                                    {
                                        atananyazici = frmAnaForm.ads1;
                                    }
                                    if (sonyazici == "ADS2")
                                    {
                                        atananyazici = frmAnaForm.ads2;
                                    }
                                    #endregion
                                    printDocument1.PrinterSettings.PrinterName = atananyazici;// sonyazici;
                                    atananyazici = sonyazici;
                                    printDocument1.Print();
                                    atananyazici = "";
                                    sonyazici = printeradi;
                                }
                            }
                            else
                            {
                                sonyazici = printeradi;
                                ////////printDocument1.PrinterSettings.PrinterName = sonyazici;
                            }
                            //////////sonyazici = printeradi;
                            //////////printDocument1.PrinterSettings.PrinterName = sonyazici;//dr7["Kategori_Printer"].ToString();
                            //e.PageSettings.PrinterSettings.PrinterName="star2";
                            //printPreviewDialog1.ShowDialog(this);
                            //printDocument1.PrinterSettings.PrinterName = "SPR1";

                            if (sayac == drc7.Count - 1)
                            {

                                #region yazici adi bul
                                if (printeradi == "SPR1")
                                {
                                    atananyazici = frmAnaForm.spr1;
                                }
                                if (printeradi == "SPR2")
                                {
                                    atananyazici = frmAnaForm.spr2;
                                }
                                if (printeradi == "SPR3")
                                {
                                    atananyazici = frmAnaForm.spr3;
                                }
                                if (printeradi == "SPR4")
                                {
                                    atananyazici = frmAnaForm.spr4;
                                }
                                if (printeradi == "SPR5")
                                {
                                    atananyazici = frmAnaForm.spr5;
                                }
                                if (printeradi == "SPR6")
                                {
                                    atananyazici = frmAnaForm.spr6;
                                }
                                if (printeradi == "SPR7")
                                {
                                    atananyazici = frmAnaForm.spr7;
                                }
                                if (printeradi == "SPR8")
                                {
                                    atananyazici = frmAnaForm.spr8;
                                }
                                if (printeradi == "SPR9")
                                {
                                    atananyazici = frmAnaForm.spr9;
                                }
                                if (printeradi == "SPR10")
                                {
                                    atananyazici = frmAnaForm.spr10;
                                }
                                if (printeradi == "ADS1")
                                {
                                    atananyazici = frmAnaForm.ads1;
                                }
                                if (printeradi == "ADS2")
                                {
                                    atananyazici = frmAnaForm.ads2;
                                }
                                #endregion
                                printDocument1.PrinterSettings.PrinterName = atananyazici;// printeradi;
                                atananyazici = printeradi;
                                printDocument1.Print();
                                atananyazici = "";
                                sonyazici = printeradi;
                            }
                            sayac++;
                        }
                    }
                    #endregion
                    else
                    {


                        #region menu yazdırma bölümü
                        sqlCon.Close();
                        sqlCon.Open();

                        SqlCommand mycmdmenu = new SqlCommand("select sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id from sip_temp_tbl " +
    "inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id " +
    " where sip_temp_adisyon_no=@1 and sip_temp_durum='0'  and stk_krt_menu='1' and stk_krt_yazdirilsin='0' group by sip_temp_id,sip_temp_adisyon_no,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,sip_temp_alt_id", sqlCon);
                        mycmdmenu.Parameters.Clear();
                        mycmdmenu.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        mycmdmenu.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
                        SqlDataAdapter myadptmenu = new SqlDataAdapter(mycmdmenu);

                        DataSet dsmenu = new DataSet();
                        myadptmenu.Fill(dsmenu);
                        DataRowCollection drcmenu = dsmenu.Tables[0].Rows;
                        int sayimenu = drcmenu.Count;

                        if (sayimenu > 0)
                        {

                            sqlCon.Close();
                            sqlCon.Open();
                            SqlCommand mycmdmenu1 = new SqlCommand("select stk_krt_yazici from sip_temp_tbl " +

                                " inner join menu_tnm_tbl on menu_tnm_urun_id=sip_temp_stk_krt_id " +
                                 " inner join stk_krt_tbl on stk_krt_id=menu_tnm_icerik_id" +
                                " where sip_temp_adisyon_no=@1 and sip_temp_durum=@2 and stk_krt_yazdirilsin='1'  group by stk_krt_yazici ", sqlCon);
                            mycmdmenu1.Parameters.Clear();
                            mycmdmenu1.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            mycmdmenu1.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
                            SqlDataAdapter myadptmenu1 = new SqlDataAdapter(mycmdmenu1);
                            DataSet dsmenu1 = new DataSet();
                            myadptmenu1.Fill(dsmenu1);
                            DataRowCollection drcmenu1 = dsmenu1.Tables[0].Rows;
                            int sayimenu1 = drcmenu1.Count;
                            if (sayimenu1 > 0)
                            {
                                string sonyazici2 = "";
                                int sayac2 = 0;
                                foreach (DataRow drmenu1 in drcmenu1)
                                {

                                    printeradi = drmenu1["stk_krt_yazici"].ToString();
                                    if (sonyazici2 != "")
                                    {
                                        if (printeradi != sonyazici2)
                                        {
                                            #region yazici adi bul
                                            if (sonyazici2 == "SPR1")
                                            {
                                                atananyazici = frmAnaForm.spr1;
                                            }
                                            if (sonyazici2 == "SPR2")
                                            {
                                                atananyazici = frmAnaForm.spr2;
                                            }
                                            if (sonyazici2 == "SPR3")
                                            {
                                                atananyazici = frmAnaForm.spr3;
                                            }
                                            if (sonyazici2 == "SPR4")
                                            {
                                                atananyazici = frmAnaForm.spr4;
                                            }
                                            if (sonyazici2 == "SPR5")
                                            {
                                                atananyazici = frmAnaForm.spr5;
                                            }
                                            if (sonyazici2 == "SPR6")
                                            {
                                                atananyazici = frmAnaForm.spr6;
                                            }
                                            if (sonyazici2 == "SPR7")
                                            {
                                                atananyazici = frmAnaForm.spr7;
                                            }
                                            if (sonyazici2 == "SPR8")
                                            {
                                                atananyazici = frmAnaForm.spr8;
                                            }
                                            if (sonyazici2 == "SPR9")
                                            {
                                                atananyazici = frmAnaForm.spr9;
                                            }
                                            if (sonyazici2 == "SPR10")
                                            {
                                                atananyazici = frmAnaForm.spr10;
                                            }
                                            if (sonyazici2 == "ADS1")
                                            {
                                                atananyazici = frmAnaForm.ads1;
                                            }
                                            if (sonyazici2 == "ADS2")
                                            {
                                                atananyazici = frmAnaForm.ads2;
                                            }
                                            #endregion
                                            printDocument2.PrinterSettings.PrinterName = atananyazici;//sonyazici2;
                                            bekle = "1";
                                            atananyazici = sonyazici2;
                                            printDocument2.Print();
                                            atananyazici = "";
                                            sonyazici2 = printeradi;
                                        }
                                    }
                                    else
                                    {
                                        sonyazici2 = printeradi;
                                        ////////printDocument1.PrinterSettings.PrinterName = sonyazici;
                                    }
                                    if (sayac2 == drcmenu1.Count - 1)
                                    {
                                        #region yazici adi bul
                                        if (printeradi == "SPR1")
                                        {
                                            atananyazici = frmAnaForm.spr1;
                                        }
                                        if (printeradi == "SPR2")
                                        {
                                            atananyazici = frmAnaForm.spr2;
                                        }
                                        if (printeradi == "SPR3")
                                        {
                                            atananyazici = frmAnaForm.spr3;
                                        }
                                        if (printeradi == "SPR4")
                                        {
                                            atananyazici = frmAnaForm.spr4;
                                        }
                                        if (printeradi == "SPR5")
                                        {
                                            atananyazici = frmAnaForm.spr5;
                                        }
                                        if (printeradi == "SPR6")
                                        {
                                            atananyazici = frmAnaForm.spr6;
                                        }
                                        if (printeradi == "SPR7")
                                        {
                                            atananyazici = frmAnaForm.spr7;
                                        }
                                        if (printeradi == "SPR8")
                                        {
                                            atananyazici = frmAnaForm.spr8;
                                        }
                                        if (printeradi == "SPR9")
                                        {
                                            atananyazici = frmAnaForm.spr9;
                                        }
                                        if (printeradi == "SPR10")
                                        {
                                            atananyazici = frmAnaForm.spr10;
                                        }
                                        if (printeradi == "ADS1")
                                        {
                                            atananyazici = frmAnaForm.ads1;
                                        }
                                        if (printeradi == "ADS2")
                                        {
                                            atananyazici = frmAnaForm.ads2;
                                        }
                                        #endregion
                                        printDocument2.PrinterSettings.PrinterName = atananyazici;// printeradi;
                                        bekle = "1";
                                        atananyazici = printeradi;
                                        printDocument2.Print();
                                        atananyazici = "";
                                        sonyazici2 = printeradi;
                                    }
                                    sayac2++;

                                }
                                /////////printDocument1.Print();
                            }
                            #region menu içeriğine bak ve ona göre yazıcıya gönder

                            #endregion

                        }

                        #endregion
                        #region kategori seçili değilse bölümü
                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmd8 = new SqlCommand("select stk_krt_yazici from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_durum=@2 and stk_krt_yazdirilsin='1' group by stk_krt_yazici ", sqlCon);
                        mycmd8.Parameters.Clear();
                        mycmd8.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        mycmd8.Parameters.Add("@2", SqlDbType.VarChar).Value = "0";
                        SqlDataAdapter myadpt8 = new SqlDataAdapter(mycmd8);
                        DataSet ds8 = new DataSet();
                        myadpt8.Fill(ds8);
                        DataRowCollection drc8 = ds8.Tables[0].Rows;
                        int sayi8 = drc8.Count;
                        if (sayi8 > 0)
                        {
                            string sonyazici2 = "";
                            int sayac2 = 0;
                            foreach (DataRow dr8 in drc8)
                            {
                                ////////kategori = "1";//dr7["Kategori_Grub"].ToString();
                                ////////printeradi = dr8["stk_krt_yazici"].ToString();
                                //////////printDocument1.PrinterSettings.PrinterName = dr7["Kategori_Printer"].ToString();
                                //////////e.PageSettings.PrinterSettings.PrinterName="star2";
                                //////////printPreviewDialog1.ShowDialog(this);
                                ////////printDocument1.PrinterSettings.PrinterName = "SPR1";
                                //kategori = dr7["Kategori_Grub"].ToString();
                                printeradi = dr8["stk_krt_yazici"].ToString();
                                if (sonyazici2 != "")
                                {
                                    if (printeradi != sonyazici2)
                                    {
                                        #region yazici adi bul
                                        if (sonyazici2 == "SPR1")
                                        {
                                            atananyazici = frmAnaForm.spr1;
                                        }
                                        if (sonyazici2 == "SPR2")
                                        {
                                            atananyazici = frmAnaForm.spr2;
                                        }
                                        if (sonyazici2 == "SPR3")
                                        {
                                            atananyazici = frmAnaForm.spr3;
                                        }
                                        if (sonyazici2 == "SPR4")
                                        {
                                            atananyazici = frmAnaForm.spr4;
                                        }
                                        if (sonyazici2 == "SPR5")
                                        {
                                            atananyazici = frmAnaForm.spr5;
                                        }
                                        if (sonyazici2 == "SPR6")
                                        {
                                            atananyazici = frmAnaForm.spr6;
                                        }
                                        if (sonyazici2 == "SPR7")
                                        {
                                            atananyazici = frmAnaForm.spr7;
                                        }
                                        if (sonyazici2 == "SPR8")
                                        {
                                            atananyazici = frmAnaForm.spr8;
                                        }
                                        if (sonyazici2 == "SPR9")
                                        {
                                            atananyazici = frmAnaForm.spr9;
                                        }
                                        if (sonyazici2 == "SPR10")
                                        {
                                            atananyazici = frmAnaForm.spr10;
                                        }
                                        if (sonyazici2 == "ADS1")
                                        {
                                            atananyazici = frmAnaForm.ads1;
                                        }
                                        if (sonyazici2 == "ADS2")
                                        {
                                            atananyazici = frmAnaForm.ads2;
                                        }
                                        #endregion
                                        printDocument1.PrinterSettings.PrinterName = atananyazici;// sonyazici2;
                                        atananyazici = sonyazici2;
                                        printDocument1.Print();
                                        atananyazici = "";
                                        sonyazici2 = printeradi;
                                    }
                                }
                                else
                                {
                                    sonyazici2 = printeradi;
                                    ////////printDocument1.PrinterSettings.PrinterName = sonyazici;
                                }
                                if (sayac2 == drc8.Count - 1)
                                {
                                    #region yazici adi bul
                                    if (printeradi == "SPR1")
                                    {
                                        atananyazici = frmAnaForm.spr1;
                                    }
                                    if (printeradi == "SPR2")
                                    {
                                        atananyazici = frmAnaForm.spr2;
                                    }
                                    if (printeradi == "SPR3")
                                    {
                                        atananyazici = frmAnaForm.spr3;
                                    }
                                    if (printeradi == "SPR4")
                                    {
                                        atananyazici = frmAnaForm.spr4;
                                    }
                                    if (printeradi == "SPR5")
                                    {
                                        atananyazici = frmAnaForm.spr5;
                                    }
                                    if (printeradi == "SPR6")
                                    {
                                        atananyazici = frmAnaForm.spr6;
                                    }
                                    if (printeradi == "SPR7")
                                    {
                                        atananyazici = frmAnaForm.spr7;
                                    }
                                    if (printeradi == "SPR8")
                                    {
                                        atananyazici = frmAnaForm.spr8;
                                    }
                                    if (printeradi == "SPR9")
                                    {
                                        atananyazici = frmAnaForm.spr9;
                                    }
                                    if (printeradi == "SPR10")
                                    {
                                        atananyazici = frmAnaForm.spr10;
                                    }
                                    if (printeradi == "ADS1")
                                    {
                                        atananyazici = frmAnaForm.ads1;
                                    }
                                    if (printeradi == "ADS2")
                                    {
                                        atananyazici = frmAnaForm.ads2;
                                    }
                                    #endregion
                                    printDocument1.PrinterSettings.PrinterName = atananyazici;// printeradi;
                                    atananyazici = printeradi;
                                    printDocument1.Print();
                                    atananyazici = "";
                                    sonyazici2 = printeradi;
                                }
                                sayac2++;

                            }
                            /////////printDocument1.Print();
                        }
                        #endregion
                    }
                }
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "UPDATE sip_temp_tbl SET sip_temp_durum=@2 WHERE sip_temp_adisyon_no=@1 and sip_temp_durum=@3";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                sqlCom.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
                sqlCom.Parameters.Add("@3", SqlDbType.VarChar).Value = "0";
                if (sqlCom.ExecuteNonQuery() < 1)
                {
                    MessageBox.Show(Dil.MetinCevir("URUNLER_GONDERILMIS_DURUMDADIR"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    sqlCon.Close();
                }
                else
                {

                }
                #endregion
            }
            else if (frmAnaForm.gonderimtipi == "2")
            {
                #region direkt gönder hiç bir işleme bakma bile

                gondergoruntu();
                #endregion
            }
            else if (frmAnaForm.gonderimtipi == "0")
            {
                #region ekrana gonder seceneği
                ekrangonder();
                #endregion
            }
            
            //frmAnaForm.adisyonNo = lblAdisyonNo.Text;
            SatisUrunDoldur();
            //this.Refresh();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            #region old
            //////////{
            //////////    sqlCon.Close();
            //////////    sqlCon.Open();
            //////////    #region tasarımı çek
            //////////    sqlCom.CommandText = "select [tbl_adisyon_dizayn_id],[tbl_adisyon_dizayn_tip_id]," +
            //////////       " [tbl_adisyon_dizayn_1],[tbl_adisyon_dizayn_2],[tbl_adisyon_dizayn_3],[tbl_adisyon_dizayn_4]" +
            //////////       ",[tbl_adisyon_dizayn_5],[tbl_adisyon_dizayn_6],[tbl_adisyon_dizayn_7],[tbl_adisyon_dizayn_8]" +
            //////////       ",[tbl_adisyon_dizayn_9],[tbl_adisyon_dizayn_10],[tbl_adisyon_dizayn_11],[tbl_adisyon_dizayn_12]" +
            //////////       ",[tbl_adisyon_dizayn_13],[tbl_adisyon_dizayn_14],[tbl_adisyon_dizayn_15],[tbl_adisyon_dizayn_16]" +
            //////////       ",[tbl_adisyon_dizayn_17],[tbl_adisyon_dizayn_18],[tbl_adisyon_dizayn_19],[tbl_adisyon_dizayn_20]" +
            //////////       ",[tbl_adisyon_dizayn_21],[tbl_adisyon_dizayn_22],[tbl_adisyon_dizayn_23],[tbl_adisyon_dizayn_24]" +
            //////////       ",[tbl_adisyon_dizayn_25],[tbl_adisyon_dizayn_26],[tbl_adisyon_dizayn_27],[tbl_adisyon_dizayn_28]" +
            //////////       ",[tbl_adisyon_dizayn_29],[tbl_adisyon_dizayn_30],[tbl_adisyon_dizayn_31],[tbl_adisyon_dizayn_32]" +
            //////////       ",[tbl_adisyon_dizayn_33],[tbl_adisyon_dizayn_34],[tbl_adisyon_dizayn_35],[tbl_adisyon_dizayn_36]" +
            //////////       ",[tbl_adisyon_dizayn_37],[tbl_adisyon_dizayn_38],[tbl_adisyon_dizayn_39],[tbl_adisyon_dizayn_40]" +
            //////////       ",[tbl_adisyon_dizayn_41],[tbl_adisyon_dizayn_42],[tbl_adisyon_dizayn_43],[tbl_adisyon_dizayn_44]" +
            //////////       ",[tbl_adisyon_dizayn_45],[tbl_adisyon_dizayn_46],[tbl_adisyon_dizayn_47],[tbl_adisyon_dizayn_48]" +
            //////////       ",[tbl_adisyon_dizayn_49],[tbl_adisyon_dizayn_50],[tbl_adisyon_dizayn_51],[tbl_adisyon_dizayn_52]" +
            //////////       ",[tbl_adisyon_dizayn_53],[tbl_adisyon_dizayn_54],[tbl_adisyon_dizayn_55],[tbl_adisyon_dizayn_56]" +
            //////////       ",[tbl_adisyon_dizayn_57],[tbl_adisyon_dizayn_58],[tbl_adisyon_dizayn_59],[tbl_adisyon_dizayn_60]" +
            //////////       ",[tbl_adisyon_dizayn_61],[tbl_adisyon_dizayn_62],[tbl_adisyon_dizayn_63],[tbl_adisyon_dizayn_64]" +
            //////////       ",[tbl_adisyon_dizayn_65],[tbl_adisyon_dizayn_66],[tbl_adisyon_dizayn_67],[tbl_adisyon_dizayn_68]" +
            //////////       ",[tbl_adisyon_dizayn_69],[tbl_adisyon_dizayn_70],[tbl_adisyon_dizayn_71],[tbl_adisyon_dizayn_72]" +
            //////////       ",[tbl_adisyon_dizayn_73],[tbl_adisyon_dizayn_74],[tbl_adisyon_dizayn_75],[tbl_adisyon_dizayn_76]" +
            //////////       ",[tbl_adisyon_dizayn_77],[tbl_adisyon_dizayn_78],[tbl_adisyon_dizayn_79],[tbl_adisyon_dizayn_80]" +
            //////////       ",[tbl_adisyon_dizayn_81],[tbl_adisyon_dizayn_82],[tbl_adisyon_dizayn_83],[tbl_adisyon_dizayn_84]" +
            //////////       ",[tbl_adisyon_dizayn_85],[tbl_adisyon_dizayn_86],[tbl_adisyon_dizayn_87]" +
            //////////       ",[tbl_adisyon_dizayn_90],[tbl_adisyon_dizayn_91],[tbl_adisyon_dizayn_92],[tbl_adisyon_dizayn_93]," +
            //////////       "[tbl_adisyon_dizayn_94],[tbl_adisyon_dizayn_95],[tbl_adisyon_dizayn_96],[tbl_adisyon_dizayn_97]," +
            //////////       "[tbl_adisyon_dizayn_98],[tbl_adisyon_dizayn_99],[tbl_adisyon_dizayn_100],[tbl_adisyon_dizayn_101]" +
            //////////       "FROM [tbl_adisyon_dizayn] where tbl_adisyon_varsayilan='1' and " +
            //////////       "tbl_adisyon_dizayn_tip_id='5' and tbl_adisyon_dizayn_durum='1'";
            //////////    #endregion
            //////////    SqlDataReader mysqlrdrprint = sqlCom.ExecuteReader();
            //////////    if (mysqlrdrprint.Read())
            //////////    {
            //////////        #region
            //////////        string dizayn1 = mysqlrdrprint["tbl_adisyon_dizayn_1"].ToString();
            //////////        string dizayn2 = mysqlrdrprint["tbl_adisyon_dizayn_2"].ToString();
            //////////        string dizayn3 = mysqlrdrprint["tbl_adisyon_dizayn_3"].ToString();
            //////////        string dizayn4 = mysqlrdrprint["tbl_adisyon_dizayn_4"].ToString();
            //////////        string dizayn5 = mysqlrdrprint["tbl_adisyon_dizayn_5"].ToString();
            //////////        string dizayn6 = mysqlrdrprint["tbl_adisyon_dizayn_6"].ToString();
            //////////        string dizayn7 = mysqlrdrprint["tbl_adisyon_dizayn_7"].ToString();
            //////////        string dizayn8 = mysqlrdrprint["tbl_adisyon_dizayn_8"].ToString();
            //////////        string dizayn9 = mysqlrdrprint["tbl_adisyon_dizayn_9"].ToString();
            //////////        string dizayn10 = mysqlrdrprint["tbl_adisyon_dizayn_10"].ToString();
            //////////        string dizayn11 = mysqlrdrprint["tbl_adisyon_dizayn_11"].ToString();
            //////////        string dizayn12 = mysqlrdrprint["tbl_adisyon_dizayn_12"].ToString();
            //////////        string dizayn13 = mysqlrdrprint["tbl_adisyon_dizayn_13"].ToString();
            //////////        string dizayn14 = mysqlrdrprint["tbl_adisyon_dizayn_14"].ToString();
            //////////        string dizayn15 = mysqlrdrprint["tbl_adisyon_dizayn_15"].ToString();
            //////////        string dizayn16 = mysqlrdrprint["tbl_adisyon_dizayn_16"].ToString();
            //////////        string dizayn17 = mysqlrdrprint["tbl_adisyon_dizayn_17"].ToString();
            //////////        string dizayn18 = mysqlrdrprint["tbl_adisyon_dizayn_18"].ToString();
            //////////        string dizayn19 = mysqlrdrprint["tbl_adisyon_dizayn_19"].ToString();
            //////////        string dizayn20 = mysqlrdrprint["tbl_adisyon_dizayn_20"].ToString();
            //////////        string dizayn21 = mysqlrdrprint["tbl_adisyon_dizayn_21"].ToString();
            //////////        string dizayn22 = mysqlrdrprint["tbl_adisyon_dizayn_22"].ToString();
            //////////        string dizayn23 = mysqlrdrprint["tbl_adisyon_dizayn_23"].ToString();
            //////////        string dizayn24 = mysqlrdrprint["tbl_adisyon_dizayn_24"].ToString();
            //////////        string dizayn25 = mysqlrdrprint["tbl_adisyon_dizayn_25"].ToString();
            //////////        string dizayn26 = mysqlrdrprint["tbl_adisyon_dizayn_26"].ToString();
            //////////        string dizayn27 = mysqlrdrprint["tbl_adisyon_dizayn_27"].ToString();
            //////////        string dizayn28 = mysqlrdrprint["tbl_adisyon_dizayn_28"].ToString();
            //////////        string dizayn29 = mysqlrdrprint["tbl_adisyon_dizayn_29"].ToString();
            //////////        string dizayn30 = mysqlrdrprint["tbl_adisyon_dizayn_30"].ToString();
            //////////        string dizayn31 = mysqlrdrprint["tbl_adisyon_dizayn_31"].ToString();
            //////////        string dizayn32 = mysqlrdrprint["tbl_adisyon_dizayn_32"].ToString();
            //////////        string dizayn33 = mysqlrdrprint["tbl_adisyon_dizayn_33"].ToString();
            //////////        string dizayn34 = mysqlrdrprint["tbl_adisyon_dizayn_34"].ToString();
            //////////        string dizayn35 = mysqlrdrprint["tbl_adisyon_dizayn_35"].ToString();
            //////////        string dizayn36 = mysqlrdrprint["tbl_adisyon_dizayn_36"].ToString();
            //////////        string dizayn37 = mysqlrdrprint["tbl_adisyon_dizayn_37"].ToString();
            //////////        string dizayn38 = mysqlrdrprint["tbl_adisyon_dizayn_38"].ToString();
            //////////        string dizayn39 = mysqlrdrprint["tbl_adisyon_dizayn_39"].ToString();
            //////////        string dizayn40 = mysqlrdrprint["tbl_adisyon_dizayn_40"].ToString();
            //////////        string dizayn41 = mysqlrdrprint["tbl_adisyon_dizayn_41"].ToString();
            //////////        string dizayn42 = mysqlrdrprint["tbl_adisyon_dizayn_42"].ToString();
            //////////        string dizayn43 = mysqlrdrprint["tbl_adisyon_dizayn_43"].ToString();
            //////////        string dizayn44 = mysqlrdrprint["tbl_adisyon_dizayn_44"].ToString();
            //////////        string dizayn45 = mysqlrdrprint["tbl_adisyon_dizayn_45"].ToString();
            //////////        string dizayn46 = mysqlrdrprint["tbl_adisyon_dizayn_46"].ToString();
            //////////        string dizayn47 = mysqlrdrprint["tbl_adisyon_dizayn_47"].ToString();
            //////////        string dizayn48 = mysqlrdrprint["tbl_adisyon_dizayn_48"].ToString();
            //////////        string dizayn49 = mysqlrdrprint["tbl_adisyon_dizayn_49"].ToString();
            //////////        string dizayn50 = mysqlrdrprint["tbl_adisyon_dizayn_50"].ToString();
            //////////        string dizayn51 = mysqlrdrprint["tbl_adisyon_dizayn_51"].ToString();
            //////////        string dizayn52 = mysqlrdrprint["tbl_adisyon_dizayn_52"].ToString();
            //////////        string dizayn53 = mysqlrdrprint["tbl_adisyon_dizayn_53"].ToString();
            //////////        string dizayn54 = mysqlrdrprint["tbl_adisyon_dizayn_54"].ToString();
            //////////        string dizayn55 = mysqlrdrprint["tbl_adisyon_dizayn_55"].ToString();
            //////////        string dizayn56 = mysqlrdrprint["tbl_adisyon_dizayn_56"].ToString();
            //////////        string dizayn57 = mysqlrdrprint["tbl_adisyon_dizayn_57"].ToString();
            //////////        string dizayn58 = mysqlrdrprint["tbl_adisyon_dizayn_58"].ToString();
            //////////        string dizayn59 = mysqlrdrprint["tbl_adisyon_dizayn_59"].ToString();
            //////////        string dizayn60 = mysqlrdrprint["tbl_adisyon_dizayn_60"].ToString();
            //////////        string dizayn61 = mysqlrdrprint["tbl_adisyon_dizayn_61"].ToString();
            //////////        string dizayn62 = mysqlrdrprint["tbl_adisyon_dizayn_62"].ToString();
            //////////        string dizayn63 = mysqlrdrprint["tbl_adisyon_dizayn_63"].ToString();
            //////////        string dizayn64 = mysqlrdrprint["tbl_adisyon_dizayn_64"].ToString();
            //////////        string dizayn65 = mysqlrdrprint["tbl_adisyon_dizayn_65"].ToString();
            //////////        string dizayn66 = mysqlrdrprint["tbl_adisyon_dizayn_66"].ToString();
            //////////        string dizayn67 = mysqlrdrprint["tbl_adisyon_dizayn_67"].ToString();
            //////////        string dizayn68 = mysqlrdrprint["tbl_adisyon_dizayn_68"].ToString();
            //////////        string dizayn69 = mysqlrdrprint["tbl_adisyon_dizayn_69"].ToString();
            //////////        string dizayn70 = mysqlrdrprint["tbl_adisyon_dizayn_70"].ToString();
            //////////        string dizayn71 = mysqlrdrprint["tbl_adisyon_dizayn_71"].ToString();
            //////////        string dizayn72 = mysqlrdrprint["tbl_adisyon_dizayn_72"].ToString();
            //////////        string dizayn73 = mysqlrdrprint["tbl_adisyon_dizayn_73"].ToString();
            //////////        string dizayn74 = mysqlrdrprint["tbl_adisyon_dizayn_74"].ToString();
            //////////        string dizayn75 = mysqlrdrprint["tbl_adisyon_dizayn_75"].ToString();
            //////////        string dizayn76 = mysqlrdrprint["tbl_adisyon_dizayn_76"].ToString();
            //////////        string dizayn77 = mysqlrdrprint["tbl_adisyon_dizayn_77"].ToString();
            //////////        string dizayn78 = mysqlrdrprint["tbl_adisyon_dizayn_78"].ToString();
            //////////        string dizayn79 = mysqlrdrprint["tbl_adisyon_dizayn_79"].ToString();
            //////////        string dizayn80 = mysqlrdrprint["tbl_adisyon_dizayn_80"].ToString();
            //////////        string dizayn81 = mysqlrdrprint["tbl_adisyon_dizayn_81"].ToString();
            //////////        string dizayn82 = mysqlrdrprint["tbl_adisyon_dizayn_82"].ToString();
            //////////        string dizayn83 = mysqlrdrprint["tbl_adisyon_dizayn_83"].ToString();
            //////////        string dizayn84 = mysqlrdrprint["tbl_adisyon_dizayn_84"].ToString();
            //////////        string dizayn90 = mysqlrdrprint["tbl_adisyon_dizayn_90"].ToString();
            //////////        string dizayn91 = mysqlrdrprint["tbl_adisyon_dizayn_91"].ToString();
            //////////        string dizayn92 = mysqlrdrprint["tbl_adisyon_dizayn_92"].ToString();
            //////////        string dizayn93 = mysqlrdrprint["tbl_adisyon_dizayn_93"].ToString();
            //////////        string dizayn94 = mysqlrdrprint["tbl_adisyon_dizayn_94"].ToString();
            //////////        string dizayn95 = mysqlrdrprint["tbl_adisyon_dizayn_95"].ToString();
            //////////        string dizayn96 = mysqlrdrprint["tbl_adisyon_dizayn_96"].ToString();
            //////////        string dizayn97 = mysqlrdrprint["tbl_adisyon_dizayn_97"].ToString();
            //////////        string dizayn98 = mysqlrdrprint["tbl_adisyon_dizayn_98"].ToString();
            //////////        string dizayn99 = mysqlrdrprint["tbl_adisyon_dizayn_99"].ToString();
            //////////        string dizayn100 = mysqlrdrprint["tbl_adisyon_dizayn_100"].ToString();
            //////////        string dizayn101 = mysqlrdrprint["tbl_adisyon_dizayn_101"].ToString();
            //////////        #endregion
            //////////        StringFormat drawFormat = new StringFormat();
            //////////        drawFormat.FormatFlags = StringFormatFlags.DisplayFormatControl;
            //////////        #region adisyon bastırırlıyor
            //////////        Font font = new Font("arial", 9);//Times New Roman-Arial
            //////////        Brush siyah;
            //////////        siyah = Brushes.Black;
            //////////        //sqlCon.Close();
            //////////        //sqlCon.Open();
            //////////        //SqlCommand mycmd3 = new SqlCommand("SELECT sum(odeme_tutar)as tutar FROM odeme_tbl where odeme_adisyon_no=@1 group by odeme_adisyon_no", sqlCon);
            //////////        //mycmd3.Parameters.Clear();
            //////////        //mycmd3.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;

            //////////        //SqlDataReader mydr3 = mycmd3.ExecuteReader();
            //////////        //if (mydr3.Read())
            //////////        //{

            //////////        //    podenmis = mydr3["tutar"].ToString();

            //////////        //}
            //////////        //else
            //////////        //{
            //////////        //    podenmis = "0";
            //////////        //}

            //////////        sqlCon.Close();
            //////////        sqlCon.Open();
            //////////        SqlCommand mycmd33 = new SqlCommand("select sum(sip_temp_tutar) as toptoplam from sip_temp_tbl " +
            //////////    "where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'" +
            //////////    "group by sip_temp_adisyon_no", sqlCon);
            //////////        mycmd33.Parameters.Clear();
            //////////        mycmd33.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////        SqlDataAdapter myadpt33 = new SqlDataAdapter(mycmd33);
            //////////        DataSet ds33 = new DataSet();
            //////////        myadpt33.Fill(ds33);
            //////////        DataRowCollection drc33 = ds33.Tables[0].Rows;
            //////////        int sayi33 = drc33.Count;
            //////////        if (sayi33 > 0)
            //////////        {

            //////////            foreach (DataRow dr33 in drc33)
            //////////            {


            //////////                //ptoplam = dr33["toptoplam"].ToString();
            //////////                //pindirim = dr33["sip_detay_indirim_tutar"].ToString();
            //////////                //label1.Text = ptoplam;
            //////////                //label1.Text = pindirim;
            //////////            }
            //////////        }
            //////////        SqlCommand mycmd1 = new SqlCommand("select kullanici_ad,sip_detay_tutar,masa_ad,sip_detay_alt_adisyon," +
            //////////    "sip_detay_adisyon_no,sip_detay_indirim_tutar,sip_detay_kuver_adet,sip_detay_acilis_tarih " +
            //////////    "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
            //////////    "inner join masa_tbl on masa_id=sip_detay_masa_id inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no " +
            //////////    "where sip_detay_adisyon_no=@1 and sip_temp_durum='0'", sqlCon);
            //////////        mycmd1.Parameters.Clear();
            //////////        mycmd1.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////        SqlDataAdapter myadpt1 = new SqlDataAdapter(mycmd1);
            //////////        DataSet ds1 = new DataSet();
            //////////        myadpt1.Fill(ds1);
            //////////        DataRowCollection drc1 = ds1.Tables[0].Rows;
            //////////        int sayi1 = drc1.Count;
            //////////        if (sayi1 > 0)
            //////////        {

            //////////            foreach (DataRow dr1 in drc1)
            //////////            {

            //////////                adkul = dr1["kullanici_ad"].ToString().Replace("ü", "u");
            //////////                adkul = dr1["kullanici_ad"].ToString().Replace("Ü", "U");
            //////////                adkul = adkul.Replace("ö", "o");
            //////////                adkul = adkul.Replace("Ö", "O");
            //////////                adkul = adkul.Replace("İ", "I");
            //////////                adkul = adkul.Replace("ı", "i");
            //////////                adkul = adkul.Replace("Ğ", "G");
            //////////                adkul = adkul.Replace("ğ", "g");
            //////////                adkul = adkul.Replace("Ş", "S");
            //////////                adkul = adkul.Replace("ş", "s");
            //////////                adkul = adkul.Replace("Ç", "C");
            //////////                adkul = adkul.Replace("ç", "c");

            //////////                pkuver = dr1["sip_detay_kuver_adet"].ToString();
            //////////                pgarson = adkul;
            //////////                pmasa = dr1["masa_ad"].ToString();
            //////////                // ptoplam = dr1["sip_detay_tutar"].ToString();
            //////////                pindirim = dr1["sip_detay_indirim_tutar"].ToString();
            //////////                //label1.Text = ptoplam;
            //////////                //label1.Text = pindirim;
            //////////            }
            //////////        }

            //////////        int y = 0;
            //////////        x2 = "55";
            //////////        y2 = "90";
            //////////        y1 = "210";
            //////////        e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            //////////        if (dizayn90 == "0")
            //////////        {
            //////////            e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, font, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
            //////////        }
            //////////        else
            //////////        {
            //////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, fontBold, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
            //////////        }
            //////////        e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), font, siyah, Convert.ToInt32(dizayn17)+5, Convert.ToInt32(dizayn18)+5);
            //////////        if (dizayn91 == "0")
            //////////        {
            //////////            ////////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn69), Convert.ToInt32(dizayn70));
            //////////        }
            //////////        else
            //////////        {
            //////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            ////////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, fontBold, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
            //////////        }
            //////////        ////////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            //////////        if (dizayn92 == "0")
            //////////        {
            //////////            ////////////////e.Graphics.DrawString(dizayn6 + " " + pmasa, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            //////////        }
            //////////        else
            //////////        {
            //////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            ////////////////e.Graphics.DrawString(dizayn6 + " " + pmasa, fontBold, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
            //////////        }
            //////////        if (dizayn93 == "0")
            //////////        {
            //////////            ////////////////e.Graphics.DrawString(dizayn16 + " " + pkuver, font, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
            //////////        }
            //////////        else
            //////////        {
            //////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            ////////////////e.Graphics.DrawString(dizayn16 + " " + pkuver, fontBold, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
            //////////        }
            //////////        if (dizayn94 == "0")
            //////////        {
            //////////            e.Graphics.DrawString(dizayn21, font, siyah, Convert.ToInt32(dizayn22), Convert.ToInt32(dizayn23));
            //////////        }
            //////////        else
            //////////        {
            //////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            e.Graphics.DrawString(dizayn21 + " ", fontBold, siyah, Convert.ToInt32(dizayn22), Convert.ToInt32(dizayn23));
            //////////        }
            //////////        if (dizayn95 == "0")
            //////////        {
            //////////            e.Graphics.DrawString(dizayn26, font, siyah, Convert.ToInt32(dizayn27), Convert.ToInt32(dizayn28));
            //////////        }
            //////////        else
            //////////        {
            //////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            e.Graphics.DrawString(dizayn26 + " ", fontBold, siyah, Convert.ToInt32(dizayn27), Convert.ToInt32(dizayn28));
            //////////        }
            //////////        if (dizayn96 == "0")
            //////////        {
            //////////            e.Graphics.DrawString(dizayn31, font, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
            //////////        }
            //////////        else
            //////////        {
            //////////            Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            //e.Graphics.DrawString(dizayn31 + " ", fontBold, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
            //////////        }
            //////////        //e.Graphics.DrawString("-------------------------------", font, siyah, Convert.ToInt32(dizayn21), Convert.ToInt32(dizayn70));

            //////////        #region karısık olmadan bas
            //////////        sqlCon.Close();
            //////////        sqlCon.Open();
            //////////        SqlCommand mycmd = new SqlCommand("select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
            //////////            "sum(sip_temp_miktar)as toplam,sum(sip_temp_tutar)as tutartoplam from sip_temp_tbl " +
            //////////            "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 " +
            //////////            "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' and sip_temp_durum='0' and sip_temp_durum='0' group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
            //////////            "sip_temp_alt_id,sip_temp_miktar order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar", sqlCon);
            //////////        mycmd.Parameters.Clear();
            //////////        mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////        SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
            //////////        DataSet ds = new DataSet();
            //////////        myadpt.Fill(ds);
            //////////        DataRowCollection drc = ds.Tables[0].Rows;
            //////////        int sayi = drc.Count;
            //////////        if (sayi > 0)
            //////////        {
            //////////            y = Convert.ToInt32(dizayn63);
            //////////            foreach (DataRow dr in drc)
            //////////            {

            //////////                #region tüm ürünler bastırılıyo
            //////////                string ad = dr["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                ad = dr["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                ad = ad.Replace("ö", "o");
            //////////                ad = ad.Replace("Ö", "O");
            //////////                ad = ad.Replace("İ", "I");
            //////////                ad = ad.Replace("ı", "i");
            //////////                ad = ad.Replace("Ğ", "G");
            //////////                ad = ad.Replace("ğ", "g");
            //////////                ad = ad.Replace("Ş", "S");
            //////////                ad = ad.Replace("ş", "s");
            //////////                ad = ad.Replace("Ç", "C");
            //////////                ad = ad.Replace("ç", "c");
            //////////                if (ad == "KARISIK")
            //////////                {

            //////////                }
            //////////                else
            //////////                {
            //////////                    if (ad.Length > 15)
            //////////                    {
            //////////                        ad = ad.Substring(0, 15);
            //////////                    }
            //////////                    else
            //////////                    {
            //////////                        ad = ad;
            //////////                    }


            //////////                    //tooo = Math.Round(Convert.ToDecimal(dr["Tutar"].ToString()), 2);
            //////////                    //MessageBox.Show(Convert.ToString(Convert.ToDecimal(dr["Tutar"].ToString()).ToString("#,##0.00")));


            //////////                    string tip = "";
            //////////                    if (Convert.ToInt32(dr["toplam"]) <= 0)
            //////////                    {
            //////////                        tip = ".";
            //////////                    }
            //////////                    else
            //////////                    {
            //////////                        tip = dr["toplam"].ToString();
            //////////                    }
            //////////                    //if(dr["sip_temp_miktar"].ToString()=="1.00000")
            //////////                    //tip="1";
            //////////                    //else if(dr["sip_temp_miktar"].ToString()=="0.50000")
            //////////                    //tip="0,5";
            //////////                    //else if(dr["sip_temp_miktar"].ToString()=="1.50000")
            //////////                    //tip="1,5";
            //////////                    //else if(dr["sip_temp_miktar"].ToString()=="200000")
            //////////                    //tip="2";	
            //////////                    //else
            //////////                    //tip=".";

            //////////                    e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            //////////                    e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            //////////                    if (tip == ".")
            //////////                    {
            //////////                        e.Graphics.DrawString(dr["toplam"].ToString(), font, siyah, Convert.ToInt32(dizayn64), y, drawFormat);
            //////////                    }
            //////////                    else
            //////////                    {
            //////////                        string toplam = dr["tutartoplam"].ToString();
            //////////                        toplam = Convert.ToString(Convert.ToDecimal(toplam).ToString("#,##0.00#"));
            //////////                        string miktar = dr["toplam"].ToString();
            //////////                        miktar = Convert.ToString(Convert.ToDecimal(miktar).ToString("#,##0.##"));
            //////////                        e.Graphics.DrawString(miktar, font, siyah, Convert.ToInt32(dizayn64), y);
            //////////                        e.Graphics.DrawString(toplam, font, siyah, Convert.ToInt32(dizayn66), y);
            //////////                    }
            //////////                    #region ekstra ozellik ekleye bakılıyor
            //////////                    sqlCon.Close();
            //////////                    sqlCon.Open();
            //////////                    SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
            //////////                        "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", sqlCon);
            //////////                    mycmd7.Parameters.Clear();
            //////////                    mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////                    mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////                    mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////                    SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
            //////////                    DataSet ds7 = new DataSet();
            //////////                    myadpt7.Fill(ds7);
            //////////                    DataRowCollection drc7 = ds7.Tables[0].Rows;
            //////////                    int sayi7 = drc7.Count;
            //////////                    if (sayi7 > 0)
            //////////                    {

            //////////                        foreach (DataRow dr7 in drc7)
            //////////                        {
            //////////                            string ozelad1;
            //////////                            if (dr7["ekstra_ad"].ToString().Length > 20)
            //////////                                ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
            //////////                            else
            //////////                                ozelad1 = dr7["ekstra_ad"].ToString();
            //////////                            e.Graphics.DrawString(ozelad1, font, siyah, 20, y + 5);
            //////////                            y = y + 5;

            //////////                        }
            //////////                    }
            //////////                    y = y + Convert.ToInt32(dizayn68);
            //////////                    sqlCon.Close();
            //////////                    sqlCon.Open();
            //////////                    //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////                    SqlCommand mycmd2 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
            //////////                        "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
            //////////                        "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
            //////////                        "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
            //////////                        "and ekstra_mlzm_ekle_sip_temp_id=@2", sqlCon);
            //////////                    mycmd2.Parameters.Clear();
            //////////                    mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////                    mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////                    mycmd2.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////                    SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            //////////                    DataSet ds2 = new DataSet();
            //////////                    myadpt2.Fill(ds2);
            //////////                    DataRowCollection drc2 = ds2.Tables[0].Rows;
            //////////                    int sayi2 = drc2.Count;
            //////////                    if (sayi2 > 0)
            //////////                    {
            //////////                        #region urun ozellik kayıt ediliyo
            //////////                        foreach (DataRow dr2 in drc2)
            //////////                        {

            //////////                            ad = dr2["malzemeAd"].ToString().Replace("ü", "u");
            //////////                            ad = dr2["malzemeAd"].ToString().Replace("Ü", "U");
            //////////                            ad = ad.Replace("ö", "o");
            //////////                            ad = ad.Replace("Ö", "O");
            //////////                            ad = ad.Replace("İ", "I");
            //////////                            ad = ad.Replace("ı", "i");
            //////////                            ad = ad.Replace("Ğ", "G");
            //////////                            ad = ad.Replace("ğ", "g");
            //////////                            ad = ad.Replace("Ş", "S");
            //////////                            ad = ad.Replace("ş", "s");
            //////////                            ad = ad.Replace("Ç", "C");
            //////////                            ad = ad.Replace("ç", "c");
            //////////                            string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            //////////                            string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            //////////                            if (ad.Length > 25)
            //////////                                ad = ad.Substring(0, 25);
            //////////                            else
            //////////                                ad = ad;
            //////////                            e.Graphics.DrawString(ad + " " + miktar, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            //////////                            y = y + Convert.ToInt32(dizayn68);


            //////////                        }
            //////////                        #endregion
            //////////                    }
            //////////                    #endregion
            //////////                    sqlCon.Close();
            //////////                    sqlCon.Open();
            //////////                    //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////                    SqlCommand mycmd25 = new SqlCommand("select stk_krt_ad,sip_temp_menu_miktar from sip_temp_menu_tbl,stk_krt_tbl " +
            //////////                    "where sip_temp_menu_sip_temp_id=@1 and sip_temp_menu_icerik_id=stk_krt_id and sip_temp_menu_adisyon_no=@3", sqlCon);
            //////////                    mycmd25.Parameters.Clear();
            //////////                    ////////mycmd25.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
            //////////                    mycmd25.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
            //////////                    mycmd25.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////                    SqlDataAdapter myadpt25 = new SqlDataAdapter(mycmd25);
            //////////                    DataSet ds25 = new DataSet();
            //////////                    myadpt25.Fill(ds25);
            //////////                    DataRowCollection drc25 = ds25.Tables[0].Rows;
            //////////                    int sayi25 = drc25.Count;
            //////////                    if (sayi25 > 0)
            //////////                    {
            //////////                        #region urun ozellik kayıt ediliyo
            //////////                        foreach (DataRow dr25 in drc25)
            //////////                        {
            //////////                            string admuad = "";
            //////////                            admuad = dr25["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                            admuad = dr25["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                            admuad = admuad.Replace("ö", "o");
            //////////                            admuad = admuad.Replace("Ö", "O");
            //////////                            admuad = admuad.Replace("İ", "I");
            //////////                            admuad = admuad.Replace("ı", "i");
            //////////                            admuad = admuad.Replace("Ğ", "G");
            //////////                            admuad = admuad.Replace("ğ", "g");
            //////////                            admuad = admuad.Replace("Ş", "S");
            //////////                            admuad = admuad.Replace("ş", "s");
            //////////                            admuad = admuad.Replace("Ç", "C");
            //////////                            admuad = admuad.Replace("ç", "c");
            //////////                            string miktarmuad = Convert.ToString(Convert.ToDecimal(dr25["sip_temp_menu_miktar"]).ToString("#,##0.##"));
            //////////                            if (admuad.Length > 25)
            //////////                                admuad = admuad.Substring(0, 25);
            //////////                            else
            //////////                                admuad = admuad;
            //////////                            e.Graphics.DrawString(admuad + " " + miktarmuad, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            //////////                            y = y + Convert.ToInt32(dizayn68);
            //////////                        }
            //////////                        #endregion
            //////////                    }
            //////////                    //#region ekstra ozellik ekleye bakılıyor
            //////////                    sqlCon.Close();
            //////////                    sqlCon.Open();
            //////////                    //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////                    SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2" + (!baglanti.AdisyonYazdirmadaSipDetayOzellikAciklamasi ? " and 1=0" : ""), sqlCon);
            //////////                    mycmd23.Parameters.Clear();
            //////////                    //////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////                    //////mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            //////////                    mycmd23.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////                    SqlDataAdapter myadpt23 = new SqlDataAdapter(mycmd23);
            //////////                    DataSet ds23 = new DataSet();
            //////////                    myadpt23.Fill(ds23);
            //////////                    DataRowCollection drc23 = ds23.Tables[0].Rows;
            //////////                    int sayi23 = drc23.Count;
            //////////                    if (sayi23 > 0)
            //////////                    {
            //////////                        foreach (DataRow dr23 in drc23)
            //////////                        {
            //////////                            string adacik = "";
            //////////                            adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("ü", "u");
            //////////                            adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("Ü", "U");
            //////////                            adacik = adacik.Replace("ö", "o");
            //////////                            adacik = adacik.Replace("Ö", "O");
            //////////                            adacik = adacik.Replace("İ", "I");
            //////////                            adacik = adacik.Replace("ı", "i");
            //////////                            adacik = adacik.Replace("Ğ", "G");
            //////////                            adacik = adacik.Replace("ğ", "g");
            //////////                            adacik = adacik.Replace("Ş", "S");
            //////////                            adacik = adacik.Replace("ş", "s");
            //////////                            adacik = adacik.Replace("Ç", "C");
            //////////                            adacik = adacik.Replace("ç", "c");
            //////////                            //string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            //////////                            //string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            //////////                            if (adacik.Length > 25)
            //////////                                adacik = ad.Substring(0, 25);
            //////////                            else
            //////////                                adacik = adacik;
            //////////                            e.Graphics.DrawString(adacik, font, siyah, Convert.ToInt32(dizayn62) + 7, y + 2);
            //////////                        }
            //////////                    }
            //////////                    //#endregion
            //////////                    y = y + Convert.ToInt32(dizayn68);

            //////////                #endregion

            //////////                }
            //////////            }
            //////////        #endregion
            //////////            #region karısık bas
            //////////            sqlCon.Close();
            //////////            sqlCon.Open();
            //////////            SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
            //////////            " where sip_temp_adisyon_no=@1  and sip_temp_stk_krt_id='1'and sip_temp_durum='0' group by sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar", sqlCon);
            //////////            mycmd11.Parameters.Clear();
            //////////            mycmd11.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////            SqlDataAdapter myadpt11 = new SqlDataAdapter(mycmd11);
            //////////            DataSet ds11 = new DataSet();
            //////////            myadpt11.Fill(ds11);
            //////////            DataRowCollection drc11 = ds11.Tables[0].Rows;
            //////////            int sayi11 = drc11.Count;
            //////////            if (sayi11 > 0)
            //////////            {
            //////////                if (y <= Convert.ToInt32(dizayn63))
            //////////                    y = Convert.ToInt32(dizayn63);
            //////////                foreach (DataRow dr11 in drc11)
            //////////                {
            //////////                    #region tüm ürünler bastırılıyo
            //////////                    string ad11;
            //////////                    ad11 = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                    ad11 = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                    ad11 = ad11.Replace("ö", "o");
            //////////                    ad11 = ad11.Replace("Ö", "O");
            //////////                    ad11 = ad11.Replace("İ", "I");
            //////////                    ad11 = ad11.Replace("ı", "i");
            //////////                    ad11 = ad11.Replace("Ğ", "G");
            //////////                    ad11 = ad11.Replace("ğ", "g");
            //////////                    ad11 = ad11.Replace("Ş", "S");
            //////////                    ad11 = ad11.Replace("ş", "s");
            //////////                    ad11 = ad11.Replace("Ç", "C");
            //////////                    ad11 = ad11.Replace("ç", "c");
            //////////                    if (ad11.Length > 15)
            //////////                        ad11 = ad11.Substring(0, 15);
            //////////                    else
            //////////                        ad11 = ad11;

            //////////                    e.Graphics.DrawString(ad11, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            //////////                    // buradan iti baren adisyonda krışığın alt kısmı basılıyor
            //////////                    sqlCon.Close();
            //////////                    sqlCon.Open();
            //////////                    sqlCom.CommandText = "select * from stk_krt_tbl inner join sip_temp_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_alt_id=@1";
            //////////                    sqlCom.Parameters.Clear();
            //////////                    sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["stk_krt_id"].ToString();
            //////////                    SqlDataAdapter myadptkar = new SqlDataAdapter(sqlCom);
            //////////                    DataSet dskar = new DataSet();
            //////////                    myadptkar.Fill(dskar);
            //////////                    DataRowCollection drckar = dskar.Tables[0].Rows;
            //////////                    int sayikar = drckar.Count;
            //////////                    if (sayikar > 0)
            //////////                    {

            //////////                        foreach (DataRow drkar in drckar)
            //////////                        {
            //////////                            string adkar;
            //////////                            adkar = drkar["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                            adkar = drkar["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                            adkar = adkar.Replace("ö", "o");
            //////////                            adkar = adkar.Replace("Ö", "O");
            //////////                            adkar = adkar.Replace("İ", "I");
            //////////                            adkar = adkar.Replace("ı", "i");
            //////////                            adkar = adkar.Replace("Ğ", "G");
            //////////                            adkar = adkar.Replace("ğ", "g");
            //////////                            adkar = adkar.Replace("Ş", "S");
            //////////                            adkar = adkar.Replace("ş", "s");
            //////////                            adkar = adkar.Replace("Ç", "C");
            //////////                            adkar = adkar.Replace("ç", "c");
            //////////                            if (adkar.Length > 25)
            //////////                                adkar = adkar.Substring(0, 25);
            //////////                            else
            //////////                                adkar = adkar;

            //////////                            e.Graphics.DrawString(adkar, font, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
            //////////                            e.Graphics.DrawString(string.Format(" {0}    {1,5:#,###.00;-#,###.00}", "", Convert.ToDecimal(drkar["sip_temp_tutar"].ToString()).ToString("#,##0.00")), font, siyah, Convert.ToInt32(dizayn66), y, drawFormat);
            //////////                            y = y + Convert.ToInt32(dizayn68);
            //////////                            #region ekstra ozellik ekleye bakılıyor
            //////////                            sqlCon.Close();
            //////////                            sqlCon.Open();
            //////////                            SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id " +
            //////////                                "where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_adisyon_no=@2 and ekstra_ekle_sip_temp_id=@3", sqlCon);
            //////////                            mycmd7.Parameters.Clear();
            //////////                            mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////                            mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////                            mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            //////////                            SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
            //////////                            DataSet ds7 = new DataSet();
            //////////                            myadpt7.Fill(ds7);
            //////////                            DataRowCollection drc7 = ds7.Tables[0].Rows;
            //////////                            int sayi7 = drc7.Count;
            //////////                            if (sayi7 > 0)
            //////////                            {

            //////////                                foreach (DataRow dr7 in drc7)
            //////////                                {
            //////////                                    string ozelad1;
            //////////                                    if (dr7["ekstra_ad"].ToString().Length > 20)
            //////////                                        ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
            //////////                                    else
            //////////                                        ozelad1 = dr7["ekstra_ad"].ToString();
            //////////                                    e.Graphics.DrawString(ozelad1, font, siyah, 20, y + 5);
            //////////                                    y = y + 5;

            //////////                                }
            //////////                            }
            //////////                            y = y + Convert.ToInt32(dizayn68);

            //////////                            sqlCon.Close();
            //////////                            sqlCon.Open();
            //////////                            SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////                            mycmd2.Parameters.Clear();
            //////////                            mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

            //////////                            SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            //////////                            DataSet ds2 = new DataSet();
            //////////                            myadpt2.Fill(ds2);
            //////////                            DataRowCollection drc2 = ds2.Tables[0].Rows;
            //////////                            int sayi2 = drc2.Count;
            //////////                            if (sayi2 > 0)
            //////////                            {
            //////////                                #region urun ozellik kayıt ediliyo
            //////////                                foreach (DataRow dr2 in drc2)
            //////////                                {
            //////////                                    string ad = "";
            //////////                                    ad = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                                    ad = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                                    ad = ad.Replace("ö", "o");
            //////////                                    ad = ad.Replace("Ö", "O");
            //////////                                    ad = ad.Replace("İ", "I");
            //////////                                    ad = ad.Replace("ı", "i");
            //////////                                    ad = ad.Replace("Ğ", "G");
            //////////                                    ad = ad.Replace("ğ", "g");
            //////////                                    ad = ad.Replace("Ş", "S");
            //////////                                    ad = ad.Replace("ş", "s");
            //////////                                    ad = ad.Replace("Ç", "C");
            //////////                                    ad = ad.Replace("ç", "c");
            //////////                                    if (ad.Length > 25)
            //////////                                        ad = ad.Substring(0, 25);
            //////////                                    else
            //////////                                        ad = ad;
            //////////                                    e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
            //////////                                    y = y + Convert.ToInt32(dizayn68);


            //////////                                }
            //////////                                #endregion
            //////////                            }

            //////////                            #endregion
            //////////                        }
            //////////                    }




            //////////                    sqlCon.Close();
            //////////                    sqlCon.Open();
            //////////                    SqlCommand mycmd12 = new SqlCommand("select * from sip_temp_alt_tbl inner join stk_krt_tbl on sip_temp_alt_stk_krt_id=stk_krt_id  where sip_temp_alt_ust_id=@1", sqlCon);
            //////////                    mycmd12.Parameters.Clear();
            //////////                    mycmd12.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            //////////                    //string s = dr11["sip_temp_stk_krt_id"].ToString();
            //////////                    //s = s;
            //////////                    SqlDataAdapter myadpt12 = new SqlDataAdapter(mycmd12);
            //////////                    DataSet ds12 = new DataSet();
            //////////                    myadpt12.Fill(ds12);
            //////////                    DataRowCollection drc12 = ds12.Tables[0].Rows;
            //////////                    int sayi12 = drc12.Count;
            //////////                    if (sayi12 > 0)
            //////////                    {
            //////////                        #region urun ozellik kayıt ediliyo
            //////////                        foreach (DataRow dr12 in drc12)
            //////////                        {

            //////////                            ad11 = dr12["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                            ad11 = dr12["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                            ad11 = ad11.Replace("ö", "o");
            //////////                            ad11 = ad11.Replace("Ö", "O");
            //////////                            ad11 = ad11.Replace("İ", "I");
            //////////                            ad11 = ad11.Replace("ı", "i");
            //////////                            ad11 = ad11.Replace("Ğ", "G");
            //////////                            ad11 = ad11.Replace("ğ", "g");
            //////////                            ad11 = ad11.Replace("Ş", "S");
            //////////                            ad11 = ad11.Replace("ş", "s");
            //////////                            ad11 = ad11.Replace("Ç", "C");
            //////////                            ad11 = ad11.Replace("ç", "c");
            //////////                            if (ad11.Length > 25)
            //////////                                ad11 = ad11.Substring(0, 25);
            //////////                            else
            //////////                                ad11 = ad11;
            //////////                            e.Graphics.DrawString(ad11, font, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
            //////////                            string karmiktar = dr12["sip_temp_alt_miktar"].ToString();
            //////////                            karmiktar = Convert.ToString(Convert.ToDecimal(karmiktar).ToString("#,##0.##"));
            //////////                            string kartutar = dr12["sip_temp_alt_tutar"].ToString();
            //////////                            kartutar = Convert.ToString(Convert.ToDecimal(kartutar).ToString("#,##0.00#"));
            //////////                            e.Graphics.DrawString(karmiktar, font, siyah, Convert.ToInt32(dizayn64), y + 5);
            //////////                            //e.Graphics.DrawString(kartutar, font, siyah, Convert.ToInt32(dizayn66), y + 5);
            //////////                            #region ekstra ozellik ekleye bakılıyor
            //////////                            sqlCon.Close();
            //////////                            sqlCon.Open();
            //////////                            SqlCommand mycmd7 = new SqlCommand("select * from ekstra_ekle_tbl inner join ekstra_tablo on ekstra_ekle_ozellik_id=ekstra_id where ekstra_ekle_stk_krt_id=@1 and ekstra_ekle_sip_temp_id=@3 and ekstra_ekle_adisyon_no=@2", sqlCon);
            //////////                            mycmd7.Parameters.Clear();
            //////////                            mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////                            SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
            //////////                            mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            //////////                            mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////                            DataSet ds7 = new DataSet();
            //////////                            myadpt7.Fill(ds7);
            //////////                            DataRowCollection drc7 = ds7.Tables[0].Rows;
            //////////                            int sayi7 = drc7.Count;
            //////////                            if (sayi7 > 0)
            //////////                            {

            //////////                                foreach (DataRow dr7 in drc7)
            //////////                                {
            //////////                                    string ozelad1;
            //////////                                    if (dr7["ekstra_ad"].ToString().Length > 20)
            //////////                                        ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
            //////////                                    else
            //////////                                        ozelad1 = dr7["ekstra_ad"].ToString();
            //////////                                    e.Graphics.DrawString(ozelad1, font, siyah, 20, y);
            //////////                                    y = y + 5;

            //////////                                }
            //////////                            }
            //////////                            sqlCon.Close();
            //////////                            sqlCon.Open();
            //////////                            //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////                            SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2" + (!baglanti.AdisyonYazdirmadaSipDetayOzellikAciklamasi ? " and 1=0" : ""), sqlCon);
            //////////                            mycmd23.Parameters.Clear();
            //////////                            //////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////                            //////mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            //////////                            mycmd23.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////                            SqlDataAdapter myadpt23 = new SqlDataAdapter(mycmd23);
            //////////                            DataSet ds23 = new DataSet();
            //////////                            myadpt23.Fill(ds23);
            //////////                            DataRowCollection drc23 = ds23.Tables[0].Rows;
            //////////                            int sayi23 = drc23.Count;
            //////////                            if (sayi23 > 0)
            //////////                            {
            //////////                                foreach (DataRow dr23 in drc23)
            //////////                                {
            //////////                                    string adacik = "";
            //////////                                    adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("ü", "u");
            //////////                                    adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("Ü", "U");
            //////////                                    adacik = adacik.Replace("ö", "o");
            //////////                                    adacik = adacik.Replace("Ö", "O");
            //////////                                    adacik = adacik.Replace("İ", "I");
            //////////                                    adacik = adacik.Replace("ı", "i");
            //////////                                    adacik = adacik.Replace("Ğ", "G");
            //////////                                    adacik = adacik.Replace("ğ", "g");
            //////////                                    adacik = adacik.Replace("Ş", "S");
            //////////                                    adacik = adacik.Replace("ş", "s");
            //////////                                    adacik = adacik.Replace("Ç", "C");
            //////////                                    adacik = adacik.Replace("ç", "c");
            //////////                                    //string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            //////////                                    //string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            //////////                                    if (adacik.Length > 25)
            //////////                                        adacik = ad.Substring(0, 25);
            //////////                                    else
            //////////                                        adacik = adacik;
            //////////                                    e.Graphics.DrawString(adacik, font, siyah, Convert.ToInt32(dizayn62) + 7, y + 2);
            //////////                                }
            //////////                            }
            //////////                            sqlCon.Close();
            //////////                            sqlCon.Open();
            //////////                            //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////                            SqlCommand mycmd2 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
            //////////                                "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
            //////////                                "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
            //////////                                "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
            //////////                                "and ekstra_mlzm_ekle_sip_temp_id=@2", sqlCon);
            //////////                            mycmd2.Parameters.Clear();
            //////////                            mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////                            mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
            //////////                            mycmd2.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////                            SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
            //////////                            DataSet ds2 = new DataSet();
            //////////                            myadpt2.Fill(ds2);
            //////////                            DataRowCollection drc2 = ds2.Tables[0].Rows;
            //////////                            int sayi2 = drc2.Count;
            //////////                            if (sayi2 > 0)
            //////////                            {
            //////////                                #region urun ozellik kayıt ediliyo
            //////////                                foreach (DataRow dr2 in drc2)
            //////////                                {
            //////////                                    string ad = "";
            //////////                                    ad = dr2["malzemeAd"].ToString().Replace("ü", "u");
            //////////                                    ad = dr2["malzemeAd"].ToString().Replace("Ü", "U");
            //////////                                    ad = ad.Replace("ö", "o");
            //////////                                    ad = ad.Replace("Ö", "O");
            //////////                                    ad = ad.Replace("İ", "I");
            //////////                                    ad = ad.Replace("ı", "i");
            //////////                                    ad = ad.Replace("Ğ", "G");
            //////////                                    ad = ad.Replace("ğ", "g");
            //////////                                    ad = ad.Replace("Ş", "S");
            //////////                                    ad = ad.Replace("ş", "s");
            //////////                                    ad = ad.Replace("Ç", "C");
            //////////                                    ad = ad.Replace("ç", "c");
            //////////                                    string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
            //////////                                    string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
            //////////                                    if (ad.Length > 25)
            //////////                                        ad = ad.Substring(0, 25);
            //////////                                    else
            //////////                                        ad = ad;
            //////////                                    e.Graphics.DrawString(ad + " " + miktar, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            //////////                                    y = y + Convert.ToInt32(dizayn68);


            //////////                                }
            //////////                            }
            //////////                                #endregion
            //////////                            y = y + Convert.ToInt32(dizayn68);

            //////////                            sqlCon.Close();
            //////////                            sqlCon.Open();
            //////////                            SqlCommand mycmd22 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////                            mycmd22.Parameters.Clear();
            //////////                            mycmd22.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

            //////////                            SqlDataAdapter myadpt22 = new SqlDataAdapter(mycmd22);
            //////////                            DataSet ds22 = new DataSet();
            //////////                            myadpt2.Fill(ds22);
            //////////                            DataRowCollection drc22 = ds22.Tables[0].Rows;
            //////////                            int sayi22 = drc22.Count;
            //////////                            if (sayi22 > 0)
            //////////                            {
            //////////                                #region urun ozellik kayıt ediliyo
            //////////                                foreach (DataRow dr22 in drc22)
            //////////                                {
            //////////                                    string ad = "";
            //////////                                    ad = dr22["stk_krt_ad"].ToString().Replace("ü", "u");
            //////////                                    ad = dr22["stk_krt_ad"].ToString().Replace("Ü", "U");
            //////////                                    ad = ad.Replace("ö", "o");
            //////////                                    ad = ad.Replace("Ö", "O");
            //////////                                    ad = ad.Replace("İ", "I");
            //////////                                    ad = ad.Replace("ı", "i");
            //////////                                    ad = ad.Replace("Ğ", "G");
            //////////                                    ad = ad.Replace("ğ", "g");
            //////////                                    ad = ad.Replace("Ş", "S");
            //////////                                    ad = ad.Replace("ş", "s");
            //////////                                    ad = ad.Replace("Ç", "C");
            //////////                                    ad = ad.Replace("ç", "c");
            //////////                                    if (ad.Length > 25)
            //////////                                        ad = ad.Substring(0, 25);
            //////////                                    else
            //////////                                        ad = ad;
            //////////                                    e.Graphics.DrawString(ad, font, siyah, Convert.ToInt32(dizayn62) + 5, y);
            //////////                                    y = y + Convert.ToInt32(dizayn68);


            //////////                                }
            //////////                                #endregion
            //////////                            }

            //////////                            #endregion
            //////////                            #region ozellik ekleye bakılıyor
            //////////                            sqlCon.Close();
            //////////                            sqlCon.Open();
            //////////                            SqlCommand mycmd13 = new SqlCommand("select * from tbl_ozellik_ekle inner join stk_krt_tbl on stk_krt_id=tbl_ozellik_ekle_urun_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
            //////////                            mycmd13.Parameters.Clear();
            //////////                            mycmd13.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
            //////////                            SqlDataAdapter myadpt13 = new SqlDataAdapter(mycmd13);
            //////////                            DataSet ds13 = new DataSet();
            //////////                            myadpt13.Fill(ds13);
            //////////                            DataRowCollection drc13 = ds13.Tables[0].Rows;
            //////////                            int sayi13 = drc13.Count;
            //////////                            if (sayi13 > 0)
            //////////                            {

            //////////                                foreach (DataRow dr13 in drc13)
            //////////                                {
            //////////                                    string ozelad;
            //////////                                    if (dr13["stk_krt_ad"].ToString().Length > 20)
            //////////                                        ozelad = dr13["stk_krt_ad"].ToString().Substring(0, 20);
            //////////                                    else
            //////////                                        ozelad = dr13["stk_krt_ad"].ToString();
            //////////                                    e.Graphics.DrawString(ozelad, font, siyah, 10, y);
            //////////                                    e.Graphics.DrawString("1", font, siyah, 50, y);
            //////////                                    e.Graphics.DrawString(dr13["tbl_ozellik_ekle_durum"].ToString(), font, siyah, 55, y);
            //////////                                    y = y + 5;

            //////////                                }
            //////////                            }

            //////////                            #endregion
            //////////                            y = y + Convert.ToInt32(dizayn68);

            //////////                        }
            //////////                        #endregion
            //////////                    }

            //////////                    #endregion

            //////////                }
            //////////            }
            //////////            #endregion
            //////////            e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            //////////            y = y + 10;
            //////////            sqlCon.Close();
            //////////            sqlCon.Open();
            //////////            SqlCommand mycmd29 = new SqlCommand("select kullanici_ad from sip_detay_tbl inner join kullanici on sip_detay_kurye_id=kullanici_id  " +
            //////////            "where kullanici_tur='3' and sip_detay_adisyon_no=@1", sqlCon);
            //////////            mycmd29.Parameters.Clear();
            //////////            mycmd29.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////            SqlDataAdapter myadpt29 = new SqlDataAdapter(mycmd29);
            //////////            DataSet ds29 = new DataSet();
            //////////            myadpt29.Fill(ds29);
            //////////            SqlDataReader drr = mycmd29.ExecuteReader();
            //////////            if (drr.Read())
            //////////            {
            //////////                string kurye = drr["kullanici_ad"].ToString();
            //////////                e.Graphics.DrawString(Dil.MetinCevir("KURYE_ADI") + kurye, font, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
            //////////                y = y + 5;
            //////////            }
            //////////            //font = new Font("Times New Roman", 11);
            //////////            ////e.Graphics.DrawString("-----------------------------", font, siyah, Convert.ToInt32(dizayn64)+5, y);
            //////////            //y = y + Convert.ToInt32(dizayn68);
            //////////            //if (dizayn98 == "0")
            //////////            //{
            //////////            //    e.Graphics.DrawString(dizayn42, font, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
            //////////            //}
            //////////            //else
            //////////            //{
            //////////            //    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            //    e.Graphics.DrawString(dizayn42 + " ", fontBold, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
            //////////            //}
            //////////            //if (ptoplam != "")
            //////////            //    ptoplam = Convert.ToString(Convert.ToDecimal(ptoplam).ToString("#,##0.00"));
            //////////            //e.Graphics.DrawString(ptoplam, font, siyah, Convert.ToInt32(dizayn45), y, drawFormat);
            //////////            //if (pindirim != "0")
            //////////            //{
            //////////            //    y = y + Convert.ToInt32(dizayn68);
            //////////            //    if (dizayn99 == "0")
            //////////            //    {
            //////////            //        e.Graphics.DrawString(dizayn47, font, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
            //////////            //    }
            //////////            //    else
            //////////            //    {
            //////////            //        Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            //        e.Graphics.DrawString(dizayn47 + " ", fontBold, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
            //////////            //    }

            //////////            //    if (pindirim != "")
            //////////            //        pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
            //////////            //    e.Graphics.DrawString(pindirim, font, Brushes.Black, Convert.ToInt32(dizayn45), y, drawFormat);
            //////////            //}
            //////////            //if (podenmis != "0")
            //////////            //{
            //////////            //    y = y + Convert.ToInt32(dizayn68);
            //////////            //    if (dizayn100 == "0")
            //////////            //    {
            //////////            //        e.Graphics.DrawString(dizayn52, font, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
            //////////            //    }
            //////////            //    else
            //////////            //    {
            //////////            //        Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            //        e.Graphics.DrawString(dizayn52 + " ", fontBold, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
            //////////            //    }

            //////////            //    if (podenmis != "")
            //////////            //        podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
            //////////            //    e.Graphics.DrawString(podenmis, font, siyah, Convert.ToInt32(dizayn55), y, drawFormat);
            //////////            //}
            //////////            //string podenecek;
            //////////            //podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim)));
            //////////            //y = y + Convert.ToInt32(dizayn68);
            //////////            //if (dizayn101 == "0")
            //////////            //{
            //////////            //    e.Graphics.DrawString(dizayn57, font, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
            //////////            //}
            //////////            //else
            //////////            //{
            //////////            //    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            //    e.Graphics.DrawString(dizayn57 + " ", fontBold, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
            //////////            //}

            //////////            //if (podenecek != "")
            //////////            //    podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
            //////////            //e.Graphics.DrawString(podenecek, font, siyah, Convert.ToInt32(dizayn60), y, drawFormat);

            //////////            //e.Graphics.DrawString("Ödenecek Tutar($)", font, siyah, Convert.ToInt32(dizayn58), y + 5, drawFormat);
            //////////            //e.Graphics.DrawString("Ödenecek Tutar(€)", font, siyah, Convert.ToInt32(dizayn58), y + 10, drawFormat);
            //////////            //e.Graphics.DrawString(lblDolar.Text, font, siyah, Convert.ToInt32(dizayn60), y + 5, drawFormat);
            //////////            //e.Graphics.DrawString(lblEuro.Text, font, siyah, Convert.ToInt32(dizayn60), y + 10, drawFormat);
            //////////            //y = y + 10;
            //////////            //y = y + Convert.ToInt32(dizayn68);
            //////////            //if (dizayn96 == "0")
            //////////            //{
            //////////            //    e.Graphics.DrawString(dizayn39, font, siyah, Convert.ToInt32(dizayn40), y, drawFormat);
            //////////            //}
            //////////            //else
            //////////            //{
            //////////            //    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            //    e.Graphics.DrawString(dizayn39 + " ", fontBold, siyah, Convert.ToInt32(dizayn40), y, drawFormat);
            //////////            //}
            //////////            //y = y + Convert.ToInt32(dizayn68);
            //////////            //if (dizayn97 == "0")
            //////////            //{
            //////////            //    e.Graphics.DrawString(dizayn36, font, siyah, Convert.ToInt32(dizayn37), y, drawFormat);
            //////////            //}
            //////////            //else
            //////////            //{
            //////////            //    Font fontBold = new Font("arial", 9, FontStyle.Bold);
            //////////            //    e.Graphics.DrawString(dizayn36 + " ", fontBold, siyah, Convert.ToInt32(dizayn37), y, drawFormat);
            //////////            //}
            //////////        #endregion

            //////////            sqlCon.Close();
            //////////            sqlCon.Open();
            //////////            SqlCommand mycmd27 = new SqlCommand("update sip_detay_tbl set sip_detay_alt_adisyon='1' " +
            //////////            "where sip_detay_adisyon_no=@1", sqlCon);
            //////////            mycmd27.Parameters.Clear();
            //////////            mycmd27.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            //////////            SqlDataAdapter myadpt27 = new SqlDataAdapter(mycmd27);
            //////////        }
            //////////    }
            //////////}
            #endregion
            {
                sqlCon.Close();
                sqlCon.Open();
                #region tasarımı çek
                sqlCom.CommandText = "select [tbl_adisyon_dizayn_id],[tbl_adisyon_dizayn_tip_id]," +
                   " [tbl_adisyon_dizayn_1],[tbl_adisyon_dizayn_2],[tbl_adisyon_dizayn_3],[tbl_adisyon_dizayn_4]" +
                   ",[tbl_adisyon_dizayn_5],[tbl_adisyon_dizayn_6],[tbl_adisyon_dizayn_7],[tbl_adisyon_dizayn_8]" +
                   ",[tbl_adisyon_dizayn_9],[tbl_adisyon_dizayn_10],[tbl_adisyon_dizayn_11],[tbl_adisyon_dizayn_12]" +
                   ",[tbl_adisyon_dizayn_13],[tbl_adisyon_dizayn_14],[tbl_adisyon_dizayn_15],[tbl_adisyon_dizayn_16]" +
                   ",[tbl_adisyon_dizayn_17],[tbl_adisyon_dizayn_18],[tbl_adisyon_dizayn_19],[tbl_adisyon_dizayn_20]" +
                   ",[tbl_adisyon_dizayn_21],[tbl_adisyon_dizayn_22],[tbl_adisyon_dizayn_23],[tbl_adisyon_dizayn_24]" +
                   ",[tbl_adisyon_dizayn_25],[tbl_adisyon_dizayn_26],[tbl_adisyon_dizayn_27],[tbl_adisyon_dizayn_28]" +
                   ",[tbl_adisyon_dizayn_29],[tbl_adisyon_dizayn_30],[tbl_adisyon_dizayn_31],[tbl_adisyon_dizayn_32]" +
                   ",[tbl_adisyon_dizayn_33],[tbl_adisyon_dizayn_34],[tbl_adisyon_dizayn_35],[tbl_adisyon_dizayn_36]" +
                   ",[tbl_adisyon_dizayn_37],[tbl_adisyon_dizayn_38],[tbl_adisyon_dizayn_39],[tbl_adisyon_dizayn_40]" +
                   ",[tbl_adisyon_dizayn_41],[tbl_adisyon_dizayn_42],[tbl_adisyon_dizayn_43],[tbl_adisyon_dizayn_44]" +
                   ",[tbl_adisyon_dizayn_45],[tbl_adisyon_dizayn_46],[tbl_adisyon_dizayn_47],[tbl_adisyon_dizayn_48]" +
                   ",[tbl_adisyon_dizayn_49],[tbl_adisyon_dizayn_50],[tbl_adisyon_dizayn_51],[tbl_adisyon_dizayn_52]" +
                   ",[tbl_adisyon_dizayn_53],[tbl_adisyon_dizayn_54],[tbl_adisyon_dizayn_55],[tbl_adisyon_dizayn_56]" +
                   ",[tbl_adisyon_dizayn_57],[tbl_adisyon_dizayn_58],[tbl_adisyon_dizayn_59],[tbl_adisyon_dizayn_60]" +
                   ",[tbl_adisyon_dizayn_61],[tbl_adisyon_dizayn_62],[tbl_adisyon_dizayn_63],[tbl_adisyon_dizayn_64]" +
                   ",[tbl_adisyon_dizayn_65],[tbl_adisyon_dizayn_66],[tbl_adisyon_dizayn_67],[tbl_adisyon_dizayn_68]" +
                   ",[tbl_adisyon_dizayn_69],[tbl_adisyon_dizayn_70],[tbl_adisyon_dizayn_71],[tbl_adisyon_dizayn_72]" +
                   ",[tbl_adisyon_dizayn_73],[tbl_adisyon_dizayn_74],[tbl_adisyon_dizayn_75],[tbl_adisyon_dizayn_76]" +
                   ",[tbl_adisyon_dizayn_77],[tbl_adisyon_dizayn_78],[tbl_adisyon_dizayn_79],[tbl_adisyon_dizayn_80]" +
                   ",[tbl_adisyon_dizayn_81],[tbl_adisyon_dizayn_82],[tbl_adisyon_dizayn_83],[tbl_adisyon_dizayn_84]" +
                   ",[tbl_adisyon_dizayn_85],[tbl_adisyon_dizayn_86],[tbl_adisyon_dizayn_87]" +
                   ",[tbl_adisyon_dizayn_90],[tbl_adisyon_dizayn_91],[tbl_adisyon_dizayn_92],[tbl_adisyon_dizayn_93]," +
                   "[tbl_adisyon_dizayn_94],[tbl_adisyon_dizayn_95],[tbl_adisyon_dizayn_96],[tbl_adisyon_dizayn_97]," +
                   "[tbl_adisyon_dizayn_98],[tbl_adisyon_dizayn_99],[tbl_adisyon_dizayn_100],[tbl_adisyon_dizayn_101]" +
                   ",[tbl_adisyon_dizayn_102],[tbl_adisyon_dizayn_103]" +
                   "FROM [tbl_adisyon_dizayn] where tbl_adisyon_varsayilan='1' and " +
                   "tbl_adisyon_dizayn_tip_id='5' and tbl_adisyon_dizayn_durum='1'";
                #endregion
                SqlDataReader mysqlrdrprint = sqlCom.ExecuteReader();
                if (mysqlrdrprint.Read())
                {
                    #region
                    string dizayn1 = mysqlrdrprint["tbl_adisyon_dizayn_1"].ToString();
                    string dizayn2 = mysqlrdrprint["tbl_adisyon_dizayn_2"].ToString();
                    string dizayn3 = mysqlrdrprint["tbl_adisyon_dizayn_3"].ToString();
                    string dizayn4 = mysqlrdrprint["tbl_adisyon_dizayn_4"].ToString();
                    string dizayn5 = mysqlrdrprint["tbl_adisyon_dizayn_5"].ToString();
                    string dizayn6 = mysqlrdrprint["tbl_adisyon_dizayn_6"].ToString();
                    string dizayn7 = mysqlrdrprint["tbl_adisyon_dizayn_7"].ToString();
                    string dizayn8 = mysqlrdrprint["tbl_adisyon_dizayn_8"].ToString();
                    string dizayn9 = mysqlrdrprint["tbl_adisyon_dizayn_9"].ToString();
                    string dizayn10 = mysqlrdrprint["tbl_adisyon_dizayn_10"].ToString();
                    string dizayn11 = mysqlrdrprint["tbl_adisyon_dizayn_11"].ToString();
                    string dizayn12 = mysqlrdrprint["tbl_adisyon_dizayn_12"].ToString();
                    string dizayn13 = mysqlrdrprint["tbl_adisyon_dizayn_13"].ToString();
                    string dizayn14 = mysqlrdrprint["tbl_adisyon_dizayn_14"].ToString();
                    string dizayn15 = mysqlrdrprint["tbl_adisyon_dizayn_15"].ToString();
                    string dizayn16 = mysqlrdrprint["tbl_adisyon_dizayn_16"].ToString();
                    string dizayn17 = mysqlrdrprint["tbl_adisyon_dizayn_17"].ToString();
                    string dizayn18 = mysqlrdrprint["tbl_adisyon_dizayn_18"].ToString();
                    string dizayn19 = mysqlrdrprint["tbl_adisyon_dizayn_19"].ToString();
                    string dizayn20 = mysqlrdrprint["tbl_adisyon_dizayn_20"].ToString();
                    string dizayn21 = mysqlrdrprint["tbl_adisyon_dizayn_21"].ToString();
                    string dizayn22 = mysqlrdrprint["tbl_adisyon_dizayn_22"].ToString();
                    string dizayn23 = mysqlrdrprint["tbl_adisyon_dizayn_23"].ToString();
                    string dizayn24 = mysqlrdrprint["tbl_adisyon_dizayn_24"].ToString();
                    string dizayn25 = mysqlrdrprint["tbl_adisyon_dizayn_25"].ToString();
                    string dizayn26 = mysqlrdrprint["tbl_adisyon_dizayn_26"].ToString();
                    string dizayn27 = mysqlrdrprint["tbl_adisyon_dizayn_27"].ToString();
                    string dizayn28 = mysqlrdrprint["tbl_adisyon_dizayn_28"].ToString();
                    string dizayn29 = mysqlrdrprint["tbl_adisyon_dizayn_29"].ToString();
                    string dizayn30 = mysqlrdrprint["tbl_adisyon_dizayn_30"].ToString();
                    string dizayn31 = mysqlrdrprint["tbl_adisyon_dizayn_31"].ToString();
                    string dizayn32 = mysqlrdrprint["tbl_adisyon_dizayn_32"].ToString();
                    string dizayn33 = mysqlrdrprint["tbl_adisyon_dizayn_33"].ToString();
                    string dizayn34 = mysqlrdrprint["tbl_adisyon_dizayn_34"].ToString();
                    string dizayn35 = mysqlrdrprint["tbl_adisyon_dizayn_35"].ToString();
                    string dizayn36 = mysqlrdrprint["tbl_adisyon_dizayn_36"].ToString();
                    string dizayn37 = mysqlrdrprint["tbl_adisyon_dizayn_37"].ToString();
                    string dizayn38 = mysqlrdrprint["tbl_adisyon_dizayn_38"].ToString();
                    string dizayn39 = mysqlrdrprint["tbl_adisyon_dizayn_39"].ToString();
                    string dizayn40 = mysqlrdrprint["tbl_adisyon_dizayn_40"].ToString();
                    string dizayn41 = mysqlrdrprint["tbl_adisyon_dizayn_41"].ToString();
                    string dizayn42 = mysqlrdrprint["tbl_adisyon_dizayn_42"].ToString();
                    string dizayn43 = mysqlrdrprint["tbl_adisyon_dizayn_43"].ToString();
                    string dizayn44 = mysqlrdrprint["tbl_adisyon_dizayn_44"].ToString();
                    string dizayn45 = mysqlrdrprint["tbl_adisyon_dizayn_45"].ToString();
                    string dizayn46 = mysqlrdrprint["tbl_adisyon_dizayn_46"].ToString();
                    string dizayn47 = mysqlrdrprint["tbl_adisyon_dizayn_47"].ToString();
                    string dizayn48 = mysqlrdrprint["tbl_adisyon_dizayn_48"].ToString();
                    string dizayn49 = mysqlrdrprint["tbl_adisyon_dizayn_49"].ToString();
                    string dizayn50 = mysqlrdrprint["tbl_adisyon_dizayn_50"].ToString();
                    string dizayn51 = mysqlrdrprint["tbl_adisyon_dizayn_51"].ToString();
                    string dizayn52 = mysqlrdrprint["tbl_adisyon_dizayn_52"].ToString();
                    string dizayn53 = mysqlrdrprint["tbl_adisyon_dizayn_53"].ToString();
                    string dizayn54 = mysqlrdrprint["tbl_adisyon_dizayn_54"].ToString();
                    string dizayn55 = mysqlrdrprint["tbl_adisyon_dizayn_55"].ToString();
                    string dizayn56 = mysqlrdrprint["tbl_adisyon_dizayn_56"].ToString();
                    string dizayn57 = mysqlrdrprint["tbl_adisyon_dizayn_57"].ToString();
                    string dizayn58 = mysqlrdrprint["tbl_adisyon_dizayn_58"].ToString();
                    string dizayn59 = mysqlrdrprint["tbl_adisyon_dizayn_59"].ToString();
                    string dizayn60 = mysqlrdrprint["tbl_adisyon_dizayn_60"].ToString();
                    string dizayn61 = mysqlrdrprint["tbl_adisyon_dizayn_61"].ToString();
                    string dizayn62 = mysqlrdrprint["tbl_adisyon_dizayn_62"].ToString();
                    string dizayn63 = mysqlrdrprint["tbl_adisyon_dizayn_63"].ToString();
                    string dizayn64 = mysqlrdrprint["tbl_adisyon_dizayn_64"].ToString();
                    string dizayn65 = mysqlrdrprint["tbl_adisyon_dizayn_65"].ToString();
                    string dizayn66 = mysqlrdrprint["tbl_adisyon_dizayn_66"].ToString();
                    string dizayn67 = mysqlrdrprint["tbl_adisyon_dizayn_67"].ToString();
                    string dizayn68 = mysqlrdrprint["tbl_adisyon_dizayn_68"].ToString();
                    string dizayn69 = mysqlrdrprint["tbl_adisyon_dizayn_69"].ToString();
                    string dizayn70 = mysqlrdrprint["tbl_adisyon_dizayn_70"].ToString();
                    string dizayn71 = mysqlrdrprint["tbl_adisyon_dizayn_71"].ToString();
                    string dizayn72 = mysqlrdrprint["tbl_adisyon_dizayn_72"].ToString();
                    string dizayn73 = mysqlrdrprint["tbl_adisyon_dizayn_73"].ToString();
                    string dizayn74 = mysqlrdrprint["tbl_adisyon_dizayn_74"].ToString();
                    string dizayn75 = mysqlrdrprint["tbl_adisyon_dizayn_75"].ToString();
                    string dizayn76 = mysqlrdrprint["tbl_adisyon_dizayn_76"].ToString();
                    string dizayn77 = mysqlrdrprint["tbl_adisyon_dizayn_77"].ToString();
                    string dizayn78 = mysqlrdrprint["tbl_adisyon_dizayn_78"].ToString();
                    string dizayn79 = mysqlrdrprint["tbl_adisyon_dizayn_79"].ToString();
                    string dizayn80 = mysqlrdrprint["tbl_adisyon_dizayn_80"].ToString();
                    string dizayn81 = mysqlrdrprint["tbl_adisyon_dizayn_81"].ToString();
                    string dizayn82 = mysqlrdrprint["tbl_adisyon_dizayn_82"].ToString();
                    string dizayn83 = mysqlrdrprint["tbl_adisyon_dizayn_83"].ToString();
                    string dizayn84 = mysqlrdrprint["tbl_adisyon_dizayn_84"].ToString();
                    string dizayn90 = mysqlrdrprint["tbl_adisyon_dizayn_90"].ToString();
                    string dizayn91 = mysqlrdrprint["tbl_adisyon_dizayn_91"].ToString();
                    string dizayn92 = mysqlrdrprint["tbl_adisyon_dizayn_92"].ToString();
                    string dizayn93 = mysqlrdrprint["tbl_adisyon_dizayn_93"].ToString();
                    string dizayn94 = mysqlrdrprint["tbl_adisyon_dizayn_94"].ToString();
                    string dizayn95 = mysqlrdrprint["tbl_adisyon_dizayn_95"].ToString();
                    string dizayn96 = mysqlrdrprint["tbl_adisyon_dizayn_96"].ToString();
                    string dizayn97 = mysqlrdrprint["tbl_adisyon_dizayn_97"].ToString();
                    string dizayn98 = mysqlrdrprint["tbl_adisyon_dizayn_98"].ToString();
                    string dizayn99 = mysqlrdrprint["tbl_adisyon_dizayn_99"].ToString();
                    string dizayn100 = mysqlrdrprint["tbl_adisyon_dizayn_100"].ToString();
                    string dizayn101 = mysqlrdrprint["tbl_adisyon_dizayn_101"].ToString();
                    string dizayn102 = mysqlrdrprint["tbl_adisyon_dizayn_102"].ToString();
                    string dizayn103 = mysqlrdrprint["tbl_adisyon_dizayn_103"].ToString();
                    #endregion
                    StringFormat drawFormat = new StringFormat();
                    drawFormat.FormatFlags = StringFormatFlags.DisplayFormatControl;
                    #region adisyon bastırırlıyor
                    if (mysqlrdrprint["tbl_adisyon_dizayn_102"].ToString() == "")
                    {
                        dizayn102 = "1";
                    }
                    if (mysqlrdrprint["tbl_adisyon_dizayn_103"].ToString() == "")
                    {
                        dizayn103 = "1";
                    }
                    Font font = new Font("arial", Convert.ToInt32(dizayn102));//Times New Roman-Arial
                    Brush siyah;
                    siyah = Brushes.Black;
                    //sqlCon.Close();
                    //sqlCon.Open();
                    //SqlCommand mycmd3 = new SqlCommand("SELECT sum(odeme_tutar)as tutar FROM odeme_tbl where odeme_adisyon_no=@1 group by odeme_adisyon_no", sqlCon);
                    //mycmd3.Parameters.Clear();
                    //mycmd3.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;

                    //SqlDataReader mydr3 = mycmd3.ExecuteReader();
                    //if (mydr3.Read())
                    //{

                    //    podenmis = mydr3["tutar"].ToString();

                    //}
                    //else
                    //{
                    //    podenmis = "0";
                    //}

                    sqlCon.Close();
                    sqlCon.Open();
                    SqlCommand mycmd33 = new SqlCommand("select sum(sip_temp_tutar) as toptoplam from sip_temp_tbl " +
                "where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'" +
                "group by sip_temp_adisyon_no", sqlCon);
                    mycmd33.Parameters.Clear();
                    mycmd33.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataAdapter myadpt33 = new SqlDataAdapter(mycmd33);
                    DataSet ds33 = new DataSet();
                    myadpt33.Fill(ds33);
                    DataRowCollection drc33 = ds33.Tables[0].Rows;
                    int sayi33 = drc33.Count;
                    if (sayi33 > 0)
                    {

                        foreach (DataRow dr33 in drc33)
                        {


                            //ptoplam = dr33["toptoplam"].ToString();
                            //pindirim = dr33["sip_detay_indirim_tutar"].ToString();
                            //label1.Text = ptoplam;
                            //label1.Text = pindirim;
                        }
                    }
                    SqlCommand mycmd1 = new SqlCommand("select kullanici_ad,sip_detay_tutar,masa_ad,sip_detay_alt_adisyon," +
                "sip_detay_adisyon_no,sip_detay_indirim_tutar,sip_detay_kuver_adet,sip_detay_acilis_tarih " +
                "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
                "inner join masa_tbl on masa_id=sip_detay_masa_id inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no " +
                "where sip_detay_adisyon_no=@1 and sip_temp_durum='0'", sqlCon);
                    mycmd1.Parameters.Clear();
                    mycmd1.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataAdapter myadpt1 = new SqlDataAdapter(mycmd1);
                    DataSet ds1 = new DataSet();
                    myadpt1.Fill(ds1);
                    DataRowCollection drc1 = ds1.Tables[0].Rows;
                    int sayi1 = drc1.Count;
                    if (sayi1 > 0)
                    {

                        foreach (DataRow dr1 in drc1)
                        {

                            adkul = dr1["kullanici_ad"].ToString().Replace("ü", "u");
                            adkul = dr1["kullanici_ad"].ToString().Replace("Ü", "U");
                            adkul = adkul.Replace("ö", "o");
                            adkul = adkul.Replace("Ö", "O");
                            adkul = adkul.Replace("İ", "I");
                            adkul = adkul.Replace("ı", "i");
                            adkul = adkul.Replace("Ğ", "G");
                            adkul = adkul.Replace("ğ", "g");
                            adkul = adkul.Replace("Ş", "S");
                            adkul = adkul.Replace("ş", "s");
                            adkul = adkul.Replace("Ç", "C");
                            adkul = adkul.Replace("ç", "c");

                            pkuver = dr1["sip_detay_kuver_adet"].ToString();
                            pgarson = adkul;
                            pmasa = dr1["masa_ad"].ToString();
                            // ptoplam = dr1["sip_detay_tutar"].ToString();
                            pindirim = dr1["sip_detay_indirim_tutar"].ToString();
                            //label1.Text = ptoplam;
                            //label1.Text = pindirim;
                        }
                    }

                    int y = 0;
                    x2 = "55";
                    y2 = "90";
                    y1 = "210";
                    e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                    if (dizayn90 == "0")
                    {
                        e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, font, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, fontBold, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
                    }
                    e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), font, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn23) - 5);
                    if (dizayn91 == "0")
                    {
                        ////////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn69), Convert.ToInt32(dizayn70));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        ////////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, fontBold, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
                    }
                    ////////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
                    if (dizayn92 == "0")
                    {
                        ////////////////e.Graphics.DrawString(dizayn6 + " " + pmasa, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        ////////////////e.Graphics.DrawString(dizayn6 + " " + pmasa, fontBold, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
                    }
                    if (dizayn93 == "0")
                    {
                        ////////////////e.Graphics.DrawString(dizayn16 + " " + pkuver, font, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        ////////////////e.Graphics.DrawString(dizayn16 + " " + pkuver, fontBold, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
                    }
                    if (dizayn94 == "0")
                    {
                        e.Graphics.DrawString(dizayn21, font, siyah, Convert.ToInt32(dizayn22), Convert.ToInt32(dizayn23));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn21 + " ", fontBold, siyah, Convert.ToInt32(dizayn22), Convert.ToInt32(dizayn23));
                    }
                    if (dizayn95 == "0")
                    {
                        e.Graphics.DrawString(dizayn26, font, siyah, Convert.ToInt32(dizayn27), Convert.ToInt32(dizayn28));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        e.Graphics.DrawString(dizayn26 + " ", fontBold, siyah, Convert.ToInt32(dizayn27), Convert.ToInt32(dizayn28));
                    }
                    if (dizayn96 == "0")
                    {
                        //e.Graphics.DrawString(dizayn31, font, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
                    }
                    else
                    {
                        Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                        //e.Graphics.DrawString(dizayn31 + " ", fontBold, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
                    }
                    e.Graphics.DrawString("-----------------------------------------------------------------", font, siyah, 1, Convert.ToInt32(dizayn23) + 2, drawFormat);
                    Font font2 = new Font("arial", Convert.ToInt32(dizayn103));
                    #region karısık olmadan bas
                    sqlCon.Close();
                    sqlCon.Open();
                    SqlCommand mycmd = new SqlCommand("select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
                        "sum(sip_temp_miktar)as toplam,sum(sip_temp_tutar)as tutartoplam,sip_temp_porsiyon_miktar as adet,sip_temp_porsiyon from sip_temp_tbl " +
                        "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id "+
                        " left join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id "+
                        " left join kategori on tbl_kategori_urun_kat_id=Kategori_id "+
                        " where stk_krt_yazdirilsin='1' and sip_temp_adisyon_no=@1 " +
                        "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' and sip_temp_durum='0' and sip_temp_durum='0' "+
                        "and (Kategori_Printer='" + atananyazici + "' or stk_krt_yazici='" + atananyazici + "') " +
                        " group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
                        "sip_temp_alt_id,sip_temp_miktar,sip_temp_porsiyon,sip_temp_porsiyon_miktar order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar", sqlCon);
                    mycmd.Parameters.Clear();
                    mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                    DataSet ds = new DataSet();
                    myadpt.Fill(ds);
                    DataRowCollection drc = ds.Tables[0].Rows;
                    int sayi = drc.Count;
                    if (sayi > 0)
                    {
                        y = Convert.ToInt32(dizayn63);
                        foreach (DataRow dr in drc)
                        {

                            #region tüm ürünler bastırılıyo
                            string ad = dr["stk_krt_ad"].ToString().Replace("ü", "u");
                            ad = dr["stk_krt_ad"].ToString().Replace("Ü", "U");
                            ad = ad.Replace("ö", "o");
                            ad = ad.Replace("Ö", "O");
                            ad = ad.Replace("İ", "I");
                            ad = ad.Replace("ı", "i");
                            ad = ad.Replace("Ğ", "G");
                            ad = ad.Replace("ğ", "g");
                            ad = ad.Replace("Ş", "S");
                            ad = ad.Replace("ş", "s");
                            ad = ad.Replace("Ç", "C");
                            ad = ad.Replace("ç", "c");
                            string kontid = dr["sip_temp_stk_krt_id"].ToString();
                            if (kontid == "1")
                            {

                            }
                            else
                            {
                                if (ad.Length > 25)
                                {
                                    ad = ad.Substring(0, 25);
                                }
                                else
                                {
                                    ad = ad;
                                }


                                //tooo = Math.Round(Convert.ToDecimal(dr["Tutar"].ToString()), 2);
                                //MessageBox.Show(Convert.ToString(Convert.ToDecimal(dr["Tutar"].ToString()).ToString("#,##0.00")));


                                string tip = "";
                                //if (Convert.ToInt32(dr["toplam"]) <= 0)
                                //{
                                //    tip = ".";
                                //}
                                //else
                                //{
                                    tip = dr["toplam"].ToString();
                                //}
                                //if(dr["sip_temp_miktar"].ToString()=="1.00000")
                                //tip="1";
                                //else if(dr["sip_temp_miktar"].ToString()=="0.50000")
                                //tip="0,5";
                                //else if(dr["sip_temp_miktar"].ToString()=="1.50000")
                                //tip="1,5";
                                //else if(dr["sip_temp_miktar"].ToString()=="200000")
                                //tip="2";	
                                //else
                                //tip=".";
                                    porsiyonmu = dr["sip_temp_porsiyon"].ToString();
                                    if (porsiyonmu == "1")
                                    {
                                        pors = "prs";
                                    }
                                    else
                                    {
                                        pors = "";
                                    }
                                e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                                e.Graphics.DrawString(ad, font2, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
                                if (tip == ".")
                                {
                                    e.Graphics.DrawString(dr["toplam"].ToString(), font2, siyah, Convert.ToInt32(dizayn64), y, drawFormat);
                                }
                                else
                                {
                                    string adet = dr["adet"].ToString();
                                    adet = Convert.ToString(Convert.ToDecimal(adet).ToString("#,##0.##"));
                                    string toplam = dr["tutartoplam"].ToString();
                                    toplam = Convert.ToString(Convert.ToDecimal(toplam).ToString("#,##0.00#"));
                                    string miktar = dr["sip_temp_miktar"].ToString();
                                    miktar = Convert.ToString(Convert.ToDecimal(miktar).ToString("#,##0.##"));
                                    e.Graphics.DrawString(miktar + "     " +adet + pors , font2, siyah, Convert.ToInt32(dizayn64), y);
                                    //e.Graphics.DrawString(toplam, font, siyah, Convert.ToInt32(dizayn66), y);
                                }
                                #region ekstra ozellik ekleye bakılıyor
                                sqlCon.Close();
                                sqlCon.Open();
                                SqlCommand mycmd7 = new SqlCommand(baglanti.SqlEkstraEkleAdisyonFrom() +
                                    "where e.ekstra_ekle_stk_krt_id=@1 and e.ekstra_ekle_adisyon_no=@2 and e.ekstra_ekle_sip_temp_id=@3", sqlCon);
                                mycmd7.Parameters.Clear();
                                mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                                mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
                                DataSet ds7 = new DataSet();
                                myadpt7.Fill(ds7);
                                DataRowCollection drc7 = ds7.Tables[0].Rows;
                                int sayi7 = drc7.Count;
                                if (sayi7 > 0)
                                {

                                    foreach (DataRow dr7 in drc7)
                                    {
                                        string ozelad1;
                                        if (dr7["ekstra_ad"].ToString().Length > 20)
                                            ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
                                        else
                                            ozelad1 = dr7["ekstra_ad"].ToString();
                                        e.Graphics.DrawString(ozelad1, font2, siyah, 20, y + 5);
                                        y = y + 5;

                                    }
                                }
                                y = y + Convert.ToInt32(dizayn68);
                                sqlCon.Close();
                                sqlCon.Open();
                                //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                SqlCommand mycmd2 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
                                    "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
                                    "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
                                    "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
                                    "and ekstra_mlzm_ekle_sip_temp_id=@2", sqlCon);
                                mycmd2.Parameters.Clear();
                                mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                                mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                mycmd2.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
                                DataSet ds2 = new DataSet();
                                myadpt2.Fill(ds2);
                                DataRowCollection drc2 = ds2.Tables[0].Rows;
                                int sayi2 = drc2.Count;
                                if (sayi2 > 0)
                                {
                                    #region urun ozellik kayıt ediliyo
                                    foreach (DataRow dr2 in drc2)
                                    {

                                        ad = dr2["malzemeAd"].ToString().Replace("ü", "u");
                                        ad = dr2["malzemeAd"].ToString().Replace("Ü", "U");
                                        ad = ad.Replace("ö", "o");
                                        ad = ad.Replace("Ö", "O");
                                        ad = ad.Replace("İ", "I");
                                        ad = ad.Replace("ı", "i");
                                        ad = ad.Replace("Ğ", "G");
                                        ad = ad.Replace("ğ", "g");
                                        ad = ad.Replace("Ş", "S");
                                        ad = ad.Replace("ş", "s");
                                        ad = ad.Replace("Ç", "C");
                                        ad = ad.Replace("ç", "c");
                                        string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
                                        //string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
                                        if (ad.Length > 25)
                                            ad = ad.Substring(0, 25);
                                        else
                                            ad = ad;
                                        e.Graphics.DrawString(ad + " " + miktar, font2, siyah, Convert.ToInt32(dizayn62) + 5, y);
                                        y = y + Convert.ToInt32(dizayn68);


                                    }
                                    #endregion
                                }
                                #endregion
                                sqlCon.Close();
                                sqlCon.Open();
                                //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                SqlCommand mycmd25 = new SqlCommand("select stk_krt_ad,sip_temp_menu_miktar from sip_temp_menu_tbl,stk_krt_tbl " +
                                "where sip_temp_menu_sip_temp_id=@1 and sip_temp_menu_icerik_id=stk_krt_id and sip_temp_menu_adisyon_no=@3", sqlCon);
                                mycmd25.Parameters.Clear();
                                ////////mycmd25.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_stk_krt_id"].ToString();
                                mycmd25.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["sip_temp_id"].ToString();
                                mycmd25.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                SqlDataAdapter myadpt25 = new SqlDataAdapter(mycmd25);
                                DataSet ds25 = new DataSet();
                                myadpt25.Fill(ds25);
                                DataRowCollection drc25 = ds25.Tables[0].Rows;
                                int sayi25 = drc25.Count;
                                if (sayi25 > 0)
                                {
                                    #region urun ozellik kayıt ediliyo
                                    foreach (DataRow dr25 in drc25)
                                    {
                                        string admuad = "";
                                        admuad = dr25["stk_krt_ad"].ToString().Replace("ü", "u");
                                        admuad = dr25["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        admuad = admuad.Replace("ö", "o");
                                        admuad = admuad.Replace("Ö", "O");
                                        admuad = admuad.Replace("İ", "I");
                                        admuad = admuad.Replace("ı", "i");
                                        admuad = admuad.Replace("Ğ", "G");
                                        admuad = admuad.Replace("ğ", "g");
                                        admuad = admuad.Replace("Ş", "S");
                                        admuad = admuad.Replace("ş", "s");
                                        admuad = admuad.Replace("Ç", "C");
                                        admuad = admuad.Replace("ç", "c");
                                        string miktarmuad = Convert.ToString(Convert.ToDecimal(dr25["sip_temp_menu_miktar"]).ToString("#,##0.##"));
                                        if (admuad.Length > 25)
                                            admuad = admuad.Substring(0, 25);
                                        else
                                            admuad = admuad;
                                        e.Graphics.DrawString(admuad + " " + miktarmuad, font2, siyah, Convert.ToInt32(dizayn62) + 5, y);
                                        y = y + Convert.ToInt32(dizayn68);
                                    }
                                    #endregion
                                }
                                //#region ekstra ozellik ekleye bakılıyor
                                sqlCon.Close();
                                sqlCon.Open();
                                //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2" + (!baglanti.AdisyonYazdirmadaSipDetayOzellikAciklamasi ? " and 1=0" : ""), sqlCon);
                                mycmd23.Parameters.Clear();
                                //////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                //////mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                                mycmd23.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                SqlDataAdapter myadpt23 = new SqlDataAdapter(mycmd23);
                                DataSet ds23 = new DataSet();
                                myadpt23.Fill(ds23);
                                DataRowCollection drc23 = ds23.Tables[0].Rows;
                                int sayi23 = drc23.Count;
                                if (sayi23 > 0)
                                {
                                    foreach (DataRow dr23 in drc23)
                                    {
                                        string adacik = "";
                                        adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("ü", "u");
                                        adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("Ü", "U");
                                        adacik = adacik.Replace("ö", "o");
                                        adacik = adacik.Replace("Ö", "O");
                                        adacik = adacik.Replace("İ", "I");
                                        adacik = adacik.Replace("ı", "i");
                                        adacik = adacik.Replace("Ğ", "G");
                                        adacik = adacik.Replace("ğ", "g");
                                        adacik = adacik.Replace("Ş", "S");
                                        adacik = adacik.Replace("ş", "s");
                                        adacik = adacik.Replace("Ç", "C");
                                        adacik = adacik.Replace("ç", "c");
                                        //string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
                                        //string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
                                        if (adacik.Length > 25)
                                            adacik = ad.Substring(0, 25);
                                        else
                                            adacik = adacik;
                                        e.Graphics.DrawString(adacik, font2, siyah, Convert.ToInt32(dizayn62) + 7, y + 2);
                                    }
                                }
                                //#endregion
                                y = y + Convert.ToInt32(dizayn68);

                            #endregion

                            }
                        }
                    #endregion
                        #region karısık bas
                        sqlCon.Close();
                        sqlCon.Open();
                        //////////SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
                        //////////" where sip_temp_adisyon_no=@1 and sip_temp_durum='0' and sip_temp_stk_krt_id='1'and sip_temp_durum='0' group by sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar", sqlCon);
                        //////////mycmd11.Parameters.Clear();
                        SqlCommand mycmd11 = new SqlCommand("select sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar, sum(sip_temp_tutar)as tutar from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
                       " left join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id " +
                       " left join kategori on tbl_kategori_urun_kat_id=Kategori_id " +
                       " where sip_temp_adisyon_no=@1 and sip_temp_durum='0' and sip_temp_stk_krt_id='1' " +
                       "and (Kategori_Printer='" + atananyazici + "' or stk_krt_yazici='" + atananyazici + "') " +
                       "group by sip_temp_id,sip_temp_sira,sip_temp_stk_krt_id,stk_krt_id,stk_krt_ad,sip_temp_adisyon_no,sip_temp_miktar", sqlCon);
                        mycmd11.Parameters.Clear();
                        mycmd11.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataAdapter myadpt11 = new SqlDataAdapter(mycmd11);
                        DataSet ds11 = new DataSet();
                        myadpt11.Fill(ds11);
                        DataRowCollection drc11 = ds11.Tables[0].Rows;
                        int sayi11 = drc11.Count;
                        if (sayi11 > 0)
                        {
                            if (y <= Convert.ToInt32(dizayn63))
                                y = Convert.ToInt32(dizayn63);
                            foreach (DataRow dr11 in drc11)
                            {
                                #region tüm ürünler bastırılıyo
                                string ad11;
                                ad11 = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
                                ad11 = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
                                ad11 = ad11.Replace("ö", "o");
                                ad11 = ad11.Replace("Ö", "O");
                                ad11 = ad11.Replace("İ", "I");
                                ad11 = ad11.Replace("ı", "i");
                                ad11 = ad11.Replace("Ğ", "G");
                                ad11 = ad11.Replace("ğ", "g");
                                ad11 = ad11.Replace("Ş", "S");
                                ad11 = ad11.Replace("ş", "s");
                                ad11 = ad11.Replace("Ç", "C");
                                ad11 = ad11.Replace("ç", "c");
                                if (ad11.Length > 15)
                                    ad11 = ad11.Substring(0, 15);
                                else
                                    ad11 = ad11;

                                e.Graphics.DrawString(ad11, font2, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
                                // buradan iti baren adisyonda krışığın alt kısmı basılıyor
                                sqlCon.Close();
                                sqlCon.Open();
                                sqlCom.CommandText = "select stk_krt_id,stk_krt_ad from stk_krt_tbl inner join sip_temp_tbl on stk_krt_id=sip_temp_stk_krt_id where sip_temp_alt_id=@1 and sip_temp_adisyon_no='" + frmAnaForm.adisyonNo + "'";
                                sqlCom.Parameters.Clear();
                                sqlCom.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["stk_krt_id"].ToString();
                                SqlDataAdapter myadptkar = new SqlDataAdapter(sqlCom);
                                DataSet dskar = new DataSet();
                                myadptkar.Fill(dskar);
                                DataRowCollection drckar = dskar.Tables[0].Rows;
                                int sayikar = drckar.Count;
                                if (sayikar > 0)
                                {

                                    foreach (DataRow drkar in drckar)
                                    {
                                        string adkar;
                                        adkar = drkar["stk_krt_ad"].ToString().Replace("ü", "u");
                                        adkar = drkar["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        adkar = adkar.Replace("ö", "o");
                                        adkar = adkar.Replace("Ö", "O");
                                        adkar = adkar.Replace("İ", "I");
                                        adkar = adkar.Replace("ı", "i");
                                        adkar = adkar.Replace("Ğ", "G");
                                        adkar = adkar.Replace("ğ", "g");
                                        adkar = adkar.Replace("Ş", "S");
                                        adkar = adkar.Replace("ş", "s");
                                        adkar = adkar.Replace("Ç", "C");
                                        adkar = adkar.Replace("ç", "c");
                                        if (adkar.Length > 25)
                                            adkar = adkar.Substring(0, 25);
                                        else
                                            adkar = adkar;

                                        e.Graphics.DrawString(adkar, font2, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
                                        e.Graphics.DrawString(string.Format(" {0}    {1,5:#,##0.##;-#,##0.##}", "", Convert.ToDecimal(drkar["sip_temp_tutar"].ToString()).ToString("#,##0.00")), font2, siyah, Convert.ToInt32(dizayn66), y, drawFormat);
                                        y = y + Convert.ToInt32(dizayn68);
                                        #region ekstra ozellik ekleye bakılıyor
                                        sqlCon.Close();
                                        sqlCon.Open();
                                        SqlCommand mycmd7 = new SqlCommand(baglanti.SqlEkstraEkleAdisyonFrom() +
                                            "where e.ekstra_ekle_stk_krt_id=@1 and e.ekstra_ekle_adisyon_no=@2 and e.ekstra_ekle_sip_temp_id=@3", sqlCon);
                                        mycmd7.Parameters.Clear();
                                        mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                        mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                                        SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
                                        DataSet ds7 = new DataSet();
                                        myadpt7.Fill(ds7);
                                        DataRowCollection drc7 = ds7.Tables[0].Rows;
                                        int sayi7 = drc7.Count;
                                        if (sayi7 > 0)
                                        {

                                            foreach (DataRow dr7 in drc7)
                                            {
                                                string ozelad1;
                                                if (dr7["ekstra_ad"].ToString().Length > 20)
                                                    ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
                                                else
                                                    ozelad1 = dr7["ekstra_ad"].ToString();
                                                e.Graphics.DrawString(ozelad1, font2, siyah, 20, y + 5);
                                                y = y + 5;

                                            }
                                        }
                                        y = y + Convert.ToInt32(dizayn68);

                                        sqlCon.Close();
                                        sqlCon.Open();
                                        SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        mycmd2.Parameters.Clear();
                                        mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

                                        SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
                                        DataSet ds2 = new DataSet();
                                        myadpt2.Fill(ds2);
                                        DataRowCollection drc2 = ds2.Tables[0].Rows;
                                        int sayi2 = drc2.Count;
                                        if (sayi2 > 0)
                                        {
                                            #region urun ozellik kayıt ediliyo
                                            foreach (DataRow dr2 in drc2)
                                            {
                                                string ad = "";
                                                ad = dr11["stk_krt_ad"].ToString().Replace("ü", "u");
                                                ad = dr11["stk_krt_ad"].ToString().Replace("Ü", "U");
                                                ad = ad.Replace("ö", "o");
                                                ad = ad.Replace("Ö", "O");
                                                ad = ad.Replace("İ", "I");
                                                ad = ad.Replace("ı", "i");
                                                ad = ad.Replace("Ğ", "G");
                                                ad = ad.Replace("ğ", "g");
                                                ad = ad.Replace("Ş", "S");
                                                ad = ad.Replace("ş", "s");
                                                ad = ad.Replace("Ç", "C");
                                                ad = ad.Replace("ç", "c");
                                                if (ad.Length > 25)
                                                    ad = ad.Substring(0, 25);
                                                else
                                                    ad = ad;
                                                e.Graphics.DrawString(ad, font2, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
                                                y = y + Convert.ToInt32(dizayn68);


                                            }
                                            #endregion
                                        }

                                        #endregion
                                    }
                                }




                                sqlCon.Close();
                                sqlCon.Open();
                                SqlCommand mycmd12 = new SqlCommand("select * from sip_temp_alt_tbl inner join stk_krt_tbl on sip_temp_alt_stk_krt_id=stk_krt_id  where sip_temp_alt_ust_id=@1", sqlCon);
                                mycmd12.Parameters.Clear();
                                mycmd12.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                                //string s = dr11["sip_temp_stk_krt_id"].ToString();
                                //s = s;
                                SqlDataAdapter myadpt12 = new SqlDataAdapter(mycmd12);
                                DataSet ds12 = new DataSet();
                                myadpt12.Fill(ds12);
                                DataRowCollection drc12 = ds12.Tables[0].Rows;
                                int sayi12 = drc12.Count;
                                if (sayi12 > 0)
                                {
                                    #region urun ozellik kayıt ediliyo
                                    foreach (DataRow dr12 in drc12)
                                    {

                                        ad11 = dr12["stk_krt_ad"].ToString().Replace("ü", "u");
                                        ad11 = dr12["stk_krt_ad"].ToString().Replace("Ü", "U");
                                        ad11 = ad11.Replace("ö", "o");
                                        ad11 = ad11.Replace("Ö", "O");
                                        ad11 = ad11.Replace("İ", "I");
                                        ad11 = ad11.Replace("ı", "i");
                                        ad11 = ad11.Replace("Ğ", "G");
                                        ad11 = ad11.Replace("ğ", "g");
                                        ad11 = ad11.Replace("Ş", "S");
                                        ad11 = ad11.Replace("ş", "s");
                                        ad11 = ad11.Replace("Ç", "C");
                                        ad11 = ad11.Replace("ç", "c");
                                        if (ad11.Length > 25)
                                            ad11 = ad11.Substring(0, 25);
                                        else
                                            ad11 = ad11;
                                        e.Graphics.DrawString(ad11, font2, siyah, Convert.ToInt32(dizayn62) + 5, y + 5);
                                        string karmiktar = dr12["sip_temp_alt_miktar"].ToString();
                                        karmiktar = Convert.ToString(Convert.ToDecimal(karmiktar).ToString("#,##0.##"));
                                        string kartutar = dr12["sip_temp_alt_tutar"].ToString();
                                        kartutar = Convert.ToString(Convert.ToDecimal(kartutar).ToString("#,##0.00#"));
                                        e.Graphics.DrawString(karmiktar+"X1", font2, siyah, Convert.ToInt32(dizayn64), y + 5);
                                        //e.Graphics.DrawString(kartutar, font2, siyah, Convert.ToInt32(dizayn66), y + 5);
                                        #region ekstra ozellik ekleye bakılıyor
                                        sqlCon.Close();
                                        sqlCon.Open();
                                        SqlCommand mycmd7 = new SqlCommand(baglanti.SqlEkstraEkleAdisyonFrom() + "where e.ekstra_ekle_stk_krt_id=@1 and e.ekstra_ekle_sip_temp_id=@3 and e.ekstra_ekle_adisyon_no=@2", sqlCon);
                                        mycmd7.Parameters.Clear();
                                        mycmd7.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        SqlDataAdapter myadpt7 = new SqlDataAdapter(mycmd7);
                                        mycmd7.Parameters.Add("@3", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                                        mycmd7.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                        DataSet ds7 = new DataSet();
                                        myadpt7.Fill(ds7);
                                        DataRowCollection drc7 = ds7.Tables[0].Rows;
                                        int sayi7 = drc7.Count;
                                        if (sayi7 > 0)
                                        {

                                            foreach (DataRow dr7 in drc7)
                                            {
                                                string ozelad1;
                                                if (dr7["ekstra_ad"].ToString().Length > 20)
                                                    ozelad1 = dr7["ekstra_ad"].ToString().Substring(0, 20);
                                                else
                                                    ozelad1 = dr7["ekstra_ad"].ToString();
                                                e.Graphics.DrawString(ozelad1, font2, siyah, 20, y);
                                                y = y + 5;

                                            }
                                        }
                                        sqlCon.Close();
                                        sqlCon.Open();
                                        //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2" + (!baglanti.AdisyonYazdirmadaSipDetayOzellikAciklamasi ? " and 1=0" : ""), sqlCon);
                                        mycmd23.Parameters.Clear();
                                        //////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        //////mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                                        mycmd23.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                        SqlDataAdapter myadpt23 = new SqlDataAdapter(mycmd23);
                                        DataSet ds23 = new DataSet();
                                        myadpt23.Fill(ds23);
                                        DataRowCollection drc23 = ds23.Tables[0].Rows;
                                        int sayi23 = drc23.Count;
                                        if (sayi23 > 0)
                                        {
                                            foreach (DataRow dr23 in drc23)
                                            {
                                                string adacik = "";
                                                adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("ü", "u");
                                                adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("Ü", "U");
                                                adacik = adacik.Replace("ö", "o");
                                                adacik = adacik.Replace("Ö", "O");
                                                adacik = adacik.Replace("İ", "I");
                                                adacik = adacik.Replace("ı", "i");
                                                adacik = adacik.Replace("Ğ", "G");
                                                adacik = adacik.Replace("ğ", "g");
                                                adacik = adacik.Replace("Ş", "S");
                                                adacik = adacik.Replace("ş", "s");
                                                adacik = adacik.Replace("Ç", "C");
                                                adacik = adacik.Replace("ç", "c");
                                                //string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
                                                //string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
                                                if (adacik.Length > 25)
                                                    adacik = ad.Substring(0, 25);
                                                else
                                                    adacik = adacik;
                                                e.Graphics.DrawString(adacik, font2, siyah, Convert.ToInt32(dizayn62) + 7, y + 2);
                                            }
                                        }
                                        sqlCon.Close();
                                        sqlCon.Open();
                                        //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        SqlCommand mycmd2 = new SqlCommand("select ekstra_mlzm_ekle_id,ekstra_mlzm_ekle_mlzm_id," +
                                            "stk_krt_ad as malzemeAd,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
                                            "ekstra_mlzm_ekle_ek_fiyat from ekstra_mlzm_ekle_tbl,stk_krt_tbl where " +
                                            "ekstra_mlzm_ekle_mlzm_id=stk_krt_id and ekstra_mlzm_ekle_stk_krt_id=@1 " +
                                            "and ekstra_mlzm_ekle_sip_temp_id=@2", sqlCon);
                                        mycmd2.Parameters.Clear();
                                        mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                                        mycmd2.Parameters.Add("@3", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                                        SqlDataAdapter myadpt2 = new SqlDataAdapter(mycmd2);
                                        DataSet ds2 = new DataSet();
                                        myadpt2.Fill(ds2);
                                        DataRowCollection drc2 = ds2.Tables[0].Rows;
                                        int sayi2 = drc2.Count;
                                        if (sayi2 > 0)
                                        {
                                            #region urun ozellik kayıt ediliyo
                                            foreach (DataRow dr2 in drc2)
                                            {
                                                string ad = "";
                                                ad = dr2["malzemeAd"].ToString().Replace("ü", "u");
                                                ad = dr2["malzemeAd"].ToString().Replace("Ü", "U");
                                                ad = ad.Replace("ö", "o");
                                                ad = ad.Replace("Ö", "O");
                                                ad = ad.Replace("İ", "I");
                                                ad = ad.Replace("ı", "i");
                                                ad = ad.Replace("Ğ", "G");
                                                ad = ad.Replace("ğ", "g");
                                                ad = ad.Replace("Ş", "S");
                                                ad = ad.Replace("ş", "s");
                                                ad = ad.Replace("Ç", "C");
                                                ad = ad.Replace("ç", "c");
                                                string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
                                                string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
                                                if (ad.Length > 25)
                                                    ad = ad.Substring(0, 25);
                                                else
                                                    ad = ad;
                                                e.Graphics.DrawString(ad + " " + miktar, font2, siyah, Convert.ToInt32(dizayn62) + 5, y);
                                                y = y + Convert.ToInt32(dizayn68);


                                            }
                                        }
                                            #endregion
                                        y = y + Convert.ToInt32(dizayn68);

                                        sqlCon.Close();
                                        sqlCon.Open();
                                        SqlCommand mycmd22 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        mycmd22.Parameters.Clear();
                                        mycmd22.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();

                                        SqlDataAdapter myadpt22 = new SqlDataAdapter(mycmd22);
                                        DataSet ds22 = new DataSet();
                                        myadpt2.Fill(ds22);
                                        DataRowCollection drc22 = ds22.Tables[0].Rows;
                                        int sayi22 = drc22.Count;
                                        if (sayi22 > 0)
                                        {
                                            #region urun ozellik kayıt ediliyo
                                            foreach (DataRow dr22 in drc22)
                                            {
                                                string ad = "";
                                                ad = dr22["stk_krt_ad"].ToString().Replace("ü", "u");
                                                ad = dr22["stk_krt_ad"].ToString().Replace("Ü", "U");
                                                ad = ad.Replace("ö", "o");
                                                ad = ad.Replace("Ö", "O");
                                                ad = ad.Replace("İ", "I");
                                                ad = ad.Replace("ı", "i");
                                                ad = ad.Replace("Ğ", "G");
                                                ad = ad.Replace("ğ", "g");
                                                ad = ad.Replace("Ş", "S");
                                                ad = ad.Replace("ş", "s");
                                                ad = ad.Replace("Ç", "C");
                                                ad = ad.Replace("ç", "c");
                                                if (ad.Length > 25)
                                                    ad = ad.Substring(0, 25);
                                                else
                                                    ad = ad;
                                                e.Graphics.DrawString(ad, font2, siyah, Convert.ToInt32(dizayn62) + 5, y);
                                                y = y + Convert.ToInt32(dizayn68);


                                            }
                                            #endregion
                                        }

                                        #endregion
                                        #region ozellik ekleye bakılıyor
                                        sqlCon.Close();
                                        sqlCon.Open();
                                        SqlCommand mycmd13 = new SqlCommand("select * from tbl_ozellik_ekle inner join stk_krt_tbl on stk_krt_id=tbl_ozellik_ekle_urun_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                                        mycmd13.Parameters.Clear();
                                        mycmd13.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                                        SqlDataAdapter myadpt13 = new SqlDataAdapter(mycmd13);
                                        DataSet ds13 = new DataSet();
                                        myadpt13.Fill(ds13);
                                        DataRowCollection drc13 = ds13.Tables[0].Rows;
                                        int sayi13 = drc13.Count;
                                        if (sayi13 > 0)
                                        {

                                            foreach (DataRow dr13 in drc13)
                                            {
                                                string ozelad;
                                                if (dr13["stk_krt_ad"].ToString().Length > 20)
                                                    ozelad = dr13["stk_krt_ad"].ToString().Substring(0, 20);
                                                else
                                                    ozelad = dr13["stk_krt_ad"].ToString();
                                                e.Graphics.DrawString(ozelad, font2, siyah, 10, y);
                                                e.Graphics.DrawString("1", font2, siyah, 50, y);
                                                e.Graphics.DrawString(dr13["tbl_ozellik_ekle_durum"].ToString(), font2, siyah, 55, y);
                                                y = y + 5;

                                            }
                                        }

                                        #endregion
                                        y = y + Convert.ToInt32(dizayn68);

                                    }
                                    #endregion
                                }

                                #endregion

                            }
                        }
                        #endregion
                        e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                        y = y + 10;
                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmd29 = new SqlCommand("select kullanici_ad from sip_detay_tbl inner join kullanici on sip_detay_kurye_id=kullanici_id  " +
                        "where kullanici_tur='3' and sip_detay_adisyon_no=@1", sqlCon);
                        mycmd29.Parameters.Clear();
                        mycmd29.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataAdapter myadpt29 = new SqlDataAdapter(mycmd29);
                        DataSet ds29 = new DataSet();
                        myadpt29.Fill(ds29);
                        SqlDataReader drr = mycmd29.ExecuteReader();
                        if (drr.Read())
                        {
                            string kurye = drr["kullanici_ad"].ToString();
                            e.Graphics.DrawString(Dil.MetinCevir("KURYE_ADI") + kurye, font2, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
                            y = y + 5;
                        }
                        //font2 = new font2("Times New Roman", 11);
                        ////e.Graphics.DrawString("-----------------------------", font2, siyah, Convert.ToInt32(dizayn64)+5, y);
                        //y = y + Convert.ToInt32(dizayn68);
                        //if (dizayn98 == "0")
                        //{
                        //    e.Graphics.DrawString(dizayn42, font2, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
                        //}
                        //else
                        //{
                        //    font2 font2Bold = new font2("arial", 9, font2Style.Bold);
                        //    e.Graphics.DrawString(dizayn42 + " ", font2Bold, siyah, Convert.ToInt32(dizayn43), y, drawFormat);
                        //}
                        //if (ptoplam != "")
                        //    ptoplam = Convert.ToString(Convert.ToDecimal(ptoplam).ToString("#,##0.00"));
                        //e.Graphics.DrawString(ptoplam, font2, siyah, Convert.ToInt32(dizayn45), y, drawFormat);
                        //if (pindirim != "0")
                        //{
                        //    y = y + Convert.ToInt32(dizayn68);
                        //    if (dizayn99 == "0")
                        //    {
                        //        e.Graphics.DrawString(dizayn47, font2, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
                        //    }
                        //    else
                        //    {
                        //        font2 font2Bold = new font2("arial", 9, font2Style.Bold);
                        //        e.Graphics.DrawString(dizayn47 + " ", font2Bold, siyah, Convert.ToInt32(dizayn48), y, drawFormat);
                        //    }

                        //    if (pindirim != "")
                        //        pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
                        //    e.Graphics.DrawString(pindirim, font2, Brushes.Black, Convert.ToInt32(dizayn45), y, drawFormat);
                        //}
                        //if (podenmis != "0")
                        //{
                        //    y = y + Convert.ToInt32(dizayn68);
                        //    if (dizayn100 == "0")
                        //    {
                        //        e.Graphics.DrawString(dizayn52, font2, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
                        //    }
                        //    else
                        //    {
                        //        font2 font2Bold = new font2("arial", 9, font2Style.Bold);
                        //        e.Graphics.DrawString(dizayn52 + " ", font2Bold, siyah, Convert.ToInt32(dizayn53), y, drawFormat);
                        //    }

                        //    if (podenmis != "")
                        //        podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
                        //    e.Graphics.DrawString(podenmis, font2, siyah, Convert.ToInt32(dizayn55), y, drawFormat);
                        //}
                        //string podenecek;
                        //podenecek = Convert.ToString(Convert.ToDecimal(ptoplam) - (Convert.ToDecimal(podenmis) + Convert.ToDecimal(pindirim)));
                        //y = y + Convert.ToInt32(dizayn68);
                        //if (dizayn101 == "0")
                        //{
                        //    e.Graphics.DrawString(dizayn57, font2, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
                        //}
                        //else
                        //{
                        //    font2 font2Bold = new font2("arial", 9, font2Style.Bold);
                        //    e.Graphics.DrawString(dizayn57 + " ", font2Bold, siyah, Convert.ToInt32(dizayn58), y, drawFormat);
                        //}

                        //if (podenecek != "")
                        //    podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
                        //e.Graphics.DrawString(podenecek, font2, siyah, Convert.ToInt32(dizayn60), y, drawFormat);

                        //e.Graphics.DrawString("Ödenecek Tutar($)", font2, siyah, Convert.ToInt32(dizayn58), y + 5, drawFormat);
                        //e.Graphics.DrawString("Ödenecek Tutar(€)", font, siyah, Convert.ToInt32(dizayn58), y + 10, drawFormat);
                        //e.Graphics.DrawString(lblDolar.Text, font, siyah, Convert.ToInt32(dizayn60), y + 5, drawFormat);
                        //e.Graphics.DrawString(lblEuro.Text, font, siyah, Convert.ToInt32(dizayn60), y + 10, drawFormat);
                        //y = y + 10;
                        //y = y + Convert.ToInt32(dizayn68);
                        //if (dizayn96 == "0")
                        //{
                        //    e.Graphics.DrawString(dizayn39, font, siyah, Convert.ToInt32(dizayn40), y, drawFormat);
                        //}
                        //else
                        //{
                        //    Font fontBold = new Font("arial", 9, FontStyle.Bold);
                        //    e.Graphics.DrawString(dizayn39 + " ", fontBold, siyah, Convert.ToInt32(dizayn40), y, drawFormat);
                        //}
                        //y = y + Convert.ToInt32(dizayn68);
                        //if (dizayn97 == "0")
                        //{
                        //    e.Graphics.DrawString(dizayn36, font, siyah, Convert.ToInt32(dizayn37), y, drawFormat);
                        //}
                        //else
                        //{
                        //    Font fontBold = new Font("arial", 9, FontStyle.Bold);
                        //    e.Graphics.DrawString(dizayn36 + " ", fontBold, siyah, Convert.ToInt32(dizayn37), y, drawFormat);
                        //}
                    #endregion

                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmd27 = new SqlCommand("update sip_detay_tbl set sip_detay_alt_adisyon='1' " +
                        "where sip_detay_adisyon_no=@1", sqlCon);
                        mycmd27.Parameters.Clear();
                        //this.TopMost = false;
                        mycmd27.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                        SqlDataAdapter myadpt27 = new SqlDataAdapter(mycmd27);
                    }
                }
            }
        }
        private void AdisyonKapatilmisMi()
        {
            if (frmAnaForm.adisyonNo != "0")
            {
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "select sip_detay_id from sip_detay_tbl " +
                    "where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "' " +
                    "and sip_detay_alt_adisyon='0'";      //ALT_ADİSYON 0 İSE ADİSYON BASILMAMIŞ, 1 İSE ADİSYON BASILMIŞ DEMEKTİR.     
                SqlDataReader myDr = sqlCom.ExecuteReader();
                if (myDr.Read())
                {
                    AdisyonAcik = "HAYIR";
                }
                else
                    AdisyonAcik = "EVET";
                sqlCon.Close();
            }

        }
        private void btnAdisyon_Click(object sender, EventArgs e)
        {
            //frmAnaForm.adisyonNo = lblAdisyonNo.Text;
            try
            {
                frmAnaForm.adisyonNo = lblAdisyonNo.Text;
            }
            catch 
            {
                
            }
            musterikod = musteriId;
            string kontrol = "";
            sqlCon.Close();
            sqlCon.Open();
            SqlCommand sqlgond = new SqlCommand("select sip_temp_durum from sip_temp_tbl where sip_temp_adisyon_no=@1 and sip_temp_durum='0'", sqlCon);
            sqlgond.Parameters.Clear();
            sqlgond.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            SqlDataReader drgond = sqlgond.ExecuteReader();
            if (drgond.Read())
            {
                kontrol = "0"; //drgond.GetString(0).ToString();
            }
            else
            {
                kontrol = "1";
            }
            if (kontrol == "1")
            {
                #region olay
                //AdisyonKapatilmisMi();
                //if (AdisyonAcik == "HAYIR")
                //{
                    frmAdisyonSecPaket frm = new frmAdisyonSecPaket();
                    frm.ShowDialog();
                //}
                //else
                //{
                //    MessageBox.Show("ADİSYON ŞU ANDA AÇIK");
                //}
                #endregion
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("GONDERILMEMIS_URUN_VAR_ADISYON_KESILEMEZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            SatisUrunDoldur();
          
            frmAdisyonSecPaket.adisyontutari = adisyonDeger;
        }

        private void btnAramaKapat_Click(object sender, EventArgs e)
        {
            pnGelenArama.Visible = false;
        }

        private void btnAramaSil_Click(object sender, EventArgs e)
        {
            if (listGelenArama.SelectedItems.Count == 0)
            {
                MessageBox.Show(Dil.MetinCevir("SILMEK_ISTEDIGINIZ_ARAMAYI_SECMELISINIZ."),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                return;
            }
            //SEÇİLEN ARAMANIN INDEX NUMARASI ALINIYOR(CALLER ID FORM DAKİ LİSTEDEN DE SİLİNEBİLMESİ İÇİN)            
            string index = listGelenArama.SelectedItems[0].SubItems[3].Text;
            //GELEN ARAMA LİSTESİNDEN SEÇİLEN KAYIT SİLİNİYOR
            listGelenArama.SelectedItems[0].Remove();

            //CALLER ID FORMDAKİ LİSTEDE SEÇİLEN INDEX E SAHİP KAYIT BULUNUYOR VE LİSTEDEN SİLİNİYOR
            for (int s = 0; s < ((ListView)frmAnaForm.callerIdForm.Controls["groupForm"].Controls["listGelen"]).Items.Count; s++)
            {
                if (index == ((ListView)frmAnaForm.callerIdForm.Controls["groupForm"].Controls["listGelen"]).Items[s].SubItems[3].Text)
                {
                    ((ListView)frmAnaForm.callerIdForm.Controls["groupForm"].Controls["listGelen"]).Items[s].Remove();
                }
            }
            if (((ListView)frmAnaForm.callerIdForm.Controls["groupForm"].Controls["listGelen"]).Items.Count == 0)
            {
                frmAnaForm.callerIdForm.Opacity = 0;
            }
        }

        private void btnAramaAktar_Click(object sender, EventArgs e)
        {
            if (listGelenArama.SelectedItems.Count == 0)
            {
                MessageBox.Show(Dil.MetinCevir("ARAMA_SECMELISINIZ."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            txtTelAra.Text = "%" + listGelenArama.SelectedItems[0].SubItems[2].Text + "%";
            if (listGelenArama.SelectedItems[0].SubItems[4].Text == "YENİ MÜŞTERİ")
            {
                txtYeniMusAd.Text = "";
                txtYeniMusAdres1.Text = "";
                txtYeniMusAdres2.Text = "";
                txtYeniMusAdres3.Text = "";
                txtYeniMusTelefon.Text = listGelenArama.SelectedItems[0].SubItems[2].Text;
                txtYeniMusAd.Focus();
            }
            else
            {
                txtYeniMusAd.Text = "";
                txtYeniMusAdres1.Text = "";
                txtYeniMusAdres2.Text = "";
                txtYeniMusAdres3.Text = "";
                txtYeniMusTelefon.Text = "";
                txtTelAra.Focus();
            }
            btnAramaSil_Click(sender, e);
            pnGelenArama.Visible = false;
        }

        private void CallerID([MarshalAs(UnmanagedType.BStr)] string DeviceSerial, [MarshalAs(UnmanagedType.BStr)] string Line, [MarshalAs(UnmanagedType.BStr)] string PhoneNumber, [MarshalAs(UnmanagedType.BStr)] string DateTime, [MarshalAs(UnmanagedType.BStr)] string Other)
        {
            //if (pnGelenArama.Visible == true)
            //{
            int index = listGelenArama.Items.Count - 1;
                ListViewItem lvi = new ListViewItem(new string[]{
                    "1",//e.receivedFromLine"",
                   DateTime.Substring(6,DateTime.Length-6),                       
                    PhoneNumber,
				    index.ToString(),		
                    }, -1);
                listGelenArama.Items.Add(lvi);
            //}
        }

        private void btnMusteriPaketListeKapat_Click(object sender, EventArgs e)
        {
            pnMusteriPaketListe.Visible = false;

        }

        private void btnMusteriSiparisGoster_Click(object sender, EventArgs e)
        {
            if (listMusteri.SelectedItems.Count == 0)
            {
                MessageBox.Show(Dil.MetinCevir("MUSTERI_SECMELISINIZ"),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                return;
            }
            lblListeMusteriAd.Text = listMusteri.SelectedItems[0].SubItems[2].Text;
            MusteriPaketListeGetir(listMusteri.SelectedItems[0].SubItems[0].Text);
            listMusteriPaketIcerik.Items.Clear();
            pnMusteriPaketListe.Visible = true;
        }
        private void MusteriPaketListeGetir(string cr_krt_id)
        {
            listMusteriPaketListe.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select sip_detay_id as id,sip_detay_acilis_tarih as acilisTarih,"+
                "sip_detay_kapanis_tarih as kapanisTarih,sip_detay_tutar as tutar,kullanici_ad as kurye,"+
                "sip_detay_hesap_kapat as odemeTip,sip_detay_adisyon_no as adisyonNo "+
                "from sip_detay_tbl,kullanici where sip_detay_kurye_id=kullanici_id "+
                "and sip_detay_hesap_tipi='2' and sip_detay_cr_krt_id='"+cr_krt_id+"'";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                string satirOdemeTipId = dr["odemeTip"].ToString().Trim();
                string satirOdemeTipAd = "";
                if (satirOdemeTipId == "0")
                {
                    satirOdemeTipAd = "ÖDENMEZ";
                }
                else if (satirOdemeTipId == "1")
                {
                    satirOdemeTipAd = "NAKİT";
                }
                else if (satirOdemeTipId == "2")
                {
                    satirOdemeTipAd = "KREDİ KARTI";
                }
                else if (satirOdemeTipId == "3")
                {
                    satirOdemeTipAd = "YEMEK ÇEKİ";
                }
                else if (satirOdemeTipId == "4")
                {
                    satirOdemeTipAd = "AÇIK HESAP";
                }
                else if (satirOdemeTipId == "100")
                {
                    satirOdemeTipAd = "PARÇALI";
                }
                else if (satirOdemeTipId == "")
                {
                    satirOdemeTipAd = "";
                }
                string acilisTarih = Convert.ToDateTime(dr["acilisTarih"]).ToString("dd.MM.yyyy HH:mm:ss");
                string kapanisTarih = "";
                try
                {
                    kapanisTarih = Convert.ToDateTime(dr["kapanisTarih"]).ToString("dd.MM.yyyy HH:mm:ss");
                }
                catch
                { }
                ListViewItem lvi = new ListViewItem(new string[]{
                    dr["id"].ToString(),
                    acilisTarih,                       
                    kapanisTarih,
				    Convert.ToDouble(dr["tutar"]).ToString("#,##0.00###"),		                    	
                    satirOdemeTipAd,	
	                dr["kurye"].ToString(),	
                    dr["adisyonNo"].ToString(),	
                    }, -1);
                listMusteriPaketListe.Items.Add(lvi);
            }
            sqlCon.Close();
            PaketListeSatirYukseklikleriniUygula();
        }

        private void PaketIcerikGetir(string adisyonNo)
        {
            listMusteriPaketIcerik.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,sip_temp_miktar as miktar," +
                "sip_temp_tutar as tutar,stk_krt_ad as ad " +
                "from sip_temp_tbl,stk_krt_tbl where sip_temp_stk_krt_id=stk_krt_id " +
                "and sip_temp_adisyon_no='"+adisyonNo+"'";
            SqlDataReader dr = sqlCmd.ExecuteReader();
            while (dr.Read())
            {
                ListViewItem lvi = new ListViewItem(new string[]{
                    dr["sip_temp_id"].ToString(),
                    dr["ad"].ToString(),
				    Convert.ToDouble(dr["miktar"]).ToString("#,##0.#####"),		                    	
                    Convert.ToDouble(dr["tutar"]).ToString("#,##0.00###"),	
                    }, -1);
                listMusteriPaketIcerik.Items.Add(lvi);
            }
            sqlCon.Close();
            PaketListeSatirYukseklikleriniUygula();
        }

        private void listMusteriPaketListe_Click(object sender, EventArgs e)
        {
            if (listMusteriPaketListe.SelectedItems.Count > 0)
            {
                PaketIcerikGetir(listMusteriPaketListe.SelectedItems[0].SubItems[6].Text);
            }
            else
            {
                listMusteriPaketIcerik.Items.Clear();
            }
        }

        private void t(object sender, EventArgs e)
        {

        }

        private void listUrun_DoubleClick(object sender, EventArgs e)
        {
            if (listUrun.SelectedItems.Count > 0)
            {
                if (listUrun.SelectedItems[0].SubItems[9].Text == "1")
                {
                    frmMenuDegisim.stk_krt_id = listUrun.SelectedItems[0].SubItems[7].Text;
                    frmMenuDegisim.sip_temp_id = listUrun.SelectedItems[0].SubItems[0].Text;
                    frmMenuDegisim.kategori_id = listUrun.SelectedItems[0].SubItems[8].Text;
                    frmMenuDegisim.kullaniciId = frmAnaForm.kullaniciId;
                    frmMenuDegisim frm = new frmMenuDegisim();
                    frm.lblUrunAd.Text = listUrun.SelectedItems[0].SubItems[1].Text;
                    frm.ShowDialog();
                }
            }
        }

        private void pDocIade_PrintPage2(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Brush siyah;
            Font font = new Font("Arial", 9);
            Font fontBold = new Font("Arial", 9, FontStyle.Bold);
            siyah = Brushes.Black;
            //Pen p = new Pen(Color.Black, 0.5f);
            DataTable dizaynTbl = baglanti.TabloyaCek("select tbl_adisyon_dizayn_1,tbl_adisyon_dizayn_2," +
                "tbl_adisyon_dizayn_3,tbl_adisyon_dizayn_4,tbl_adisyon_dizayn_5,tbl_adisyon_dizayn_6," +
                "tbl_adisyon_dizayn_7,tbl_adisyon_dizayn_8,tbl_adisyon_dizayn_9,tbl_adisyon_dizayn_10," +
                "tbl_adisyon_dizayn_11,tbl_adisyon_dizayn_12,tbl_adisyon_dizayn_13,tbl_adisyon_dizayn_14," +
                "tbl_adisyon_dizayn_15,tbl_adisyon_dizayn_16,tbl_adisyon_dizayn_17,tbl_adisyon_dizayn_18," +
                "tbl_adisyon_dizayn_19,tbl_adisyon_dizayn_20,tbl_adisyon_dizayn_21,tbl_adisyon_dizayn_22," +
                "tbl_adisyon_dizayn_23,tbl_adisyon_dizayn_24,tbl_adisyon_dizayn_25,tbl_adisyon_dizayn_26," +
                "tbl_adisyon_dizayn_27,tbl_adisyon_dizayn_28,tbl_adisyon_dizayn_29,tbl_adisyon_dizayn_30," +
                "tbl_adisyon_dizayn_62,tbl_adisyon_dizayn_63,tbl_adisyon_dizayn_64,tbl_adisyon_dizayn_65," +
                "tbl_adisyon_dizayn_68 from tbl_adisyon_dizayn where tbl_adisyon_dizayn_tip_id='8' " +
                "and tbl_adisyon_varsayilan='1'");
            if (dizaynTbl.Rows.Count == 0)
            {
                MessageBox.Show(Dil.MetinCevir("PAKET_IADE_FORMU_ICIN_TASARIM_YAPILMAMIS."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            e.Graphics.PageUnit = GraphicsUnit.Millimeter;

            ////////int XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_2"]);
            ////////int YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_3"]);
            ////////e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_1"].ToString(), fontBold, siyah, XX, YY);

            ////////XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_7"]);
            ////////YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_8"]);
            ////////e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_6"].ToString() + lblSecilenMusteriAd.Text, font, siyah, XX, YY);

            ////////XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_12"]);
            ////////YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_13"]);
            ////////e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_11"].ToString() + lblGarsonAd.Text, font, siyah, XX, YY);

            ////////XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_17"]);
            ////////YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_18"]);
            ////////e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_16"].ToString() + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"), font, siyah, XX, YY);

            ////////XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_22"]);
            ////////YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_23"]);
            ////////e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_21"].ToString(), fontBold, siyah, XX, YY);

            ////////XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_27"]);
            ////////YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_28"]);
            ////////e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_26"].ToString(), fontBold, siyah, XX, YY);

            int satirAdXX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_62"]);
            int satirAdYY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_63"]);
            int satirMiktarXX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_64"]);
            int satirMiktarYY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_65"]);
            int satirBosluk = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_68"]);

            if (ustSecildi == true)
            {
                ///onbasimkontrol = "1";
                #region ÜST LİSTEDEKİ ÜRÜNÜ YAZDIR
                int index = 0;
                onbasimkontrol = "1";
                for (int s = 0; s < listUrun.SelectedItems.Count; s++)
                {
                    string urununprinteri="";
                    sqlCon.Close();
                    sqlCon.Open();
                    ////sqlCmd.CommandText = "SELECT Kategori_Printer FROM sip_iade_tbl inner join stk_krt_tbl " +
                    ////    " on stk_krt_id=sip_iade_stk_krt_id inner join tbl_kategori_urun on stk_krt_id=tbl_kategori_urun_urun_id " +
                    ////    " inner join kategori on Kategori_id=tbl_kategori_urun_kat_id where "+
                    ////    " sip_iade_stk_krt_id='" + listMasaUrun.Items[s].SubItems[6].Text + "'";
                    sqlCmd.CommandText = "SELECT Kategori_Printer FROM kategori inner join tbl_kategori_urun"+
                        " on tbl_kategori_urun_kat_id=Kategori_id  where tbl_kategori_urun_urun_id='" + listUrun.Items[s].SubItems[7].Text + "'";
                    SqlDataReader drprtr = sqlCmd.ExecuteReader();
                    if (drprtr.Read())
                    {
                        urununprinteri=drprtr["Kategori_Printer"].ToString();
                    }
                    if (atananyazici == urununprinteri)
                    {
                        if (onbasimkontrol == "1")
                        {

                            int XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_2"]);
                            int YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_3"]);
                            e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_1"].ToString(), fontBold, siyah, XX, YY);

                            XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_7"]);
                            YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_8"]);
                            e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_6"].ToString() + lblSecilenMusteriAd.Text, font, siyah, XX, YY);

                            XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_12"]);
                            YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_13"]);
                            e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_11"].ToString() + garsonAd, font, siyah, XX, YY);

                            XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_17"]);
                            YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_18"]);
                            e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_16"].ToString() + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"), font, siyah, XX, YY);

                            XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_22"]);
                            YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_23"]);
                            e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_21"].ToString(), fontBold, siyah, XX, YY);

                            XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_27"]);
                            YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_28"]);
                            e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_26"].ToString(), fontBold, siyah, XX, YY);

                        }

                        onbasimkontrol = "0";
                       
                            if (index > 0)
                            {
                                satirAdYY = satirAdYY + satirBosluk;
                                satirMiktarYY = satirMiktarYY + satirBosluk;
                            }
                            e.Graphics.DrawString(listUrun.SelectedItems[s].SubItems[1].Text, font, siyah, satirAdXX, satirAdYY);
                            //e.Graphics.DrawString(listUrun.SelectedItems[s].SubItems[2].Text, font, siyah, satirMiktarXX, satirMiktarYY);
                            if (IadeninMiktar != "")
                            {
                                e.Graphics.DrawString(IadeninMiktar, font, siyah, satirMiktarXX, satirMiktarYY);
                            }
                            else
                            {


                                e.Graphics.DrawString(listUrun.SelectedItems[s].SubItems[1].Text, font, siyah, satirMiktarXX, satirMiktarXX);
                            }
                            index++;
                            if (listUrun.SelectedItems[s].SubItems[7].Text == "1")
                            {
                                DataTable altTbl = baglanti.TabloyaCek("select sip_temp_alt_miktar,sip_temp_alt_stk_krt_ad from sip_temp_alt_tbl " +
                                    "where sip_temp_alt_ust_id='" + listUrun.SelectedItems[s].SubItems[0].Text + "'");
                                for (int y = 0; y < altTbl.Rows.Count; y++)
                                {
                                    satirAdYY = satirAdYY + satirBosluk;
                                    satirMiktarYY = satirMiktarYY + satirBosluk;
                                    e.Graphics.DrawString("  " + altTbl.Rows[y]["sip_temp_alt_stk_krt_ad"].ToString(), font, siyah, satirAdXX, satirAdYY);
                                    e.Graphics.DrawString(Convert.ToDouble(altTbl.Rows[y]["sip_temp_alt_miktar"]).ToString("#,##0.##"), font, siyah, satirMiktarXX, satirMiktarYY);
                                }
                            }
                        }
                        #endregion
                    }
            }
            else if (altSecildi == true)
            {
                #region ALT LİSTEDEKİ ÜRÜNÜ YAZDIR
                int index = 0;
                for (int s = 0; s < listTabak.SelectedItems.Count; s++)
                {
                    //if (listTabak.Items[s].BackColor == System.Drawing.Color.Red)
                    //{
                    if (index > 0)
                    {
                        satirAdYY = satirAdYY + satirBosluk;
                        satirMiktarYY = satirMiktarYY + satirBosluk;
                    }
                    string ad = listTabak.SelectedItems[s].SubItems[1].Text;
                    if (ad.Length > 10)
                    {
                        ad = ad.Substring(0, 10);
                    }
                    e.Graphics.DrawString(ad + Dil.MetinCevir("(KARISIK)"), font, siyah, satirAdXX, satirAdYY);
                    e.Graphics.DrawString(listTabak.SelectedItems[s].SubItems[2].Text, font, siyah, satirMiktarXX, satirMiktarYY);
                    index++;
                    //}
                }
                #endregion
            }
            atananyazici="";
            suankiprinter = "";
            onbasimkontrol = "1";
        }
        private void pDocIade_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            if (urunkontrol == "1")
            {

            }
            else
            {

            }
            Brush siyah;
            Font font = new Font("Arial", 9);
            Font fontBold = new Font("Arial", 9, FontStyle.Bold);
            siyah = Brushes.Black;
            //Pen p = new Pen(Color.Black, 0.5f);
            DataTable dizaynTbl = baglanti.TabloyaCek("select tbl_adisyon_dizayn_1,tbl_adisyon_dizayn_2," +
                "tbl_adisyon_dizayn_3,tbl_adisyon_dizayn_4,tbl_adisyon_dizayn_5,tbl_adisyon_dizayn_6," +
                "tbl_adisyon_dizayn_7,tbl_adisyon_dizayn_8,tbl_adisyon_dizayn_9,tbl_adisyon_dizayn_10," +
                "tbl_adisyon_dizayn_11,tbl_adisyon_dizayn_12,tbl_adisyon_dizayn_13,tbl_adisyon_dizayn_14," +
                "tbl_adisyon_dizayn_15,tbl_adisyon_dizayn_16,tbl_adisyon_dizayn_17,tbl_adisyon_dizayn_18," +
                "tbl_adisyon_dizayn_19,tbl_adisyon_dizayn_20,tbl_adisyon_dizayn_21,tbl_adisyon_dizayn_22," +
                "tbl_adisyon_dizayn_23,tbl_adisyon_dizayn_24,tbl_adisyon_dizayn_25,tbl_adisyon_dizayn_26," +
                "tbl_adisyon_dizayn_27,tbl_adisyon_dizayn_28,tbl_adisyon_dizayn_29,tbl_adisyon_dizayn_30," +
                "tbl_adisyon_dizayn_62,tbl_adisyon_dizayn_63,tbl_adisyon_dizayn_64,tbl_adisyon_dizayn_65," +
                "tbl_adisyon_dizayn_68 from tbl_adisyon_dizayn where tbl_adisyon_dizayn_tip_id='8' " +
                "and tbl_adisyon_varsayilan='1'");
            if (dizaynTbl.Rows.Count == 0)
            {
                MessageBox.Show(Dil.MetinCevir("HIZLI_SATIS_IADE_FORMU_ICIN_TASARIM_YAPILMAMIS"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            int satirAdXX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_62"]);
            int satirAdYY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_63"]);
            int satirMiktarXX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_64"]);
            int satirMiktarYY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_65"]);
            int satirBosluk = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_68"]);
            //secilenUstKayitId = secilenUstKayitId;
            if (urunkontrol == "1")
            {
                #region ÜST LİSTEDEKİ ÜRÜNÜ YAZDIR
                int index = 0;
                onbasimkontrol = "1";
                //for (int s = 0; s < listUrun.SelectedItems.Count; s++)
                //{
                int s = Convert.ToInt32(suankisatir);
                string urununprinteri = "";
                sqlCon.Close();
                sqlCon.Open();
                ////sqlCmd.CommandText = "SELECT Kategori_Printer FROM sip_iade_tbl inner join stk_krt_tbl " +
                ////    " on stk_krt_id=sip_iade_stk_krt_id inner join tbl_kategori_urun on stk_krt_id=tbl_kategori_urun_urun_id " +
                ////    " inner join kategori on Kategori_id=tbl_kategori_urun_kat_id where "+
                ////    " sip_iade_stk_krt_id='" + listMasaUrun.Items[s].SubItems[6].Text + "'";
                sqlCmd.CommandText = "SELECT Kategori_Printer FROM kategori inner join tbl_kategori_urun" +
                    " on tbl_kategori_urun_kat_id=Kategori_id  where tbl_kategori_urun_urun_id='" + listUrun.Items[s].SubItems[7].Text + "'";
                SqlDataReader drprtr = sqlCmd.ExecuteReader();

                if (drprtr.Read())
                {
                    urununprinteri = drprtr["Kategori_Printer"].ToString();
                }
                if (urununprinteri == "")
                {
                    SqlCommand sqlcomm = new SqlCommand();
                    SqlConnection sqlconn = new SqlConnection();
                    sqlconn.ConnectionString = baglanti.adres2();
                    sqlcomm.Connection = sqlconn;
                    sqlconn.Open();
                    sqlcomm.CommandText = "select stk_krt_yazici from stk_krt_tbl where stk_krt_id='" + listUrun.Items[s].SubItems[7].Text + "'";
                    SqlDataReader drpr = sqlcomm.ExecuteReader();
                    if (drpr.Read())
                    {
                        urununprinteri = drpr["stk_krt_yazici"].ToString();
                    }
                    sqlconn.Close();
                }
                if (atananyazici == urununprinteri)
                {
                    if (onbasimkontrol == "1")
                    {

                        int XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_2"]);
                        int YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_3"]);
                        e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_1"].ToString(), fontBold, siyah, XX, YY);

                        ////XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_7"]);
                        ////YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_8"]);
                        ////e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_6"].ToString() + masaAd, font, siyah, XX, YY);

                        XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_12"]);
                        YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_13"]);
                        e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_11"].ToString() + garsonAd, font, siyah, XX, YY);

                        XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_17"]);
                        YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_18"]);
                        e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_16"].ToString() + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"), font, siyah, XX, YY);

                        XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_22"]);
                        YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_23"]);
                        e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_21"].ToString(), fontBold, siyah, XX, YY);

                        XX = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_27"]);
                        YY = Convert.ToInt32(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_28"]);
                        e.Graphics.DrawString(dizaynTbl.Rows[0]["tbl_adisyon_dizayn_26"].ToString(), fontBold, siyah, XX, YY);

                    }

                    onbasimkontrol = "0";
                    if (index > 0)
                    {
                        satirAdYY = satirAdYY + satirBosluk;
                        satirMiktarYY = satirMiktarYY + satirBosluk;
                    }
                    e.Graphics.DrawString(listUrun.Items[s].SubItems[1].Text, font, siyah, satirAdXX, satirAdYY);
                    //e.Graphics.DrawString(listUrun.Items[s].SubItems[2].Text, font, siyah, satirMiktarXX, satirMiktarYY);
                    if (IadeninMiktar != "")
                    {
                        e.Graphics.DrawString(IadeninMiktar, font, siyah, satirMiktarXX, satirMiktarYY);
                    }
                    else
                    {


                        e.Graphics.DrawString(listUrun.Items[s].SubItems[2].Text, font, siyah, satirMiktarXX, satirMiktarYY);
                    }
                    index++;
                    if (listUrun.Items[s].SubItems[7].Text == "1")
                    {
                        DataTable altTbl = baglanti.TabloyaCek("select sip_temp_alt_miktar,sip_temp_alt_stk_krt_ad from sip_temp_alt_tbl " +
                            "where sip_temp_alt_ust_id='" + listUrun.Items[s].SubItems[0].Text + "'");
                        for (int y = 0; y < altTbl.Rows.Count; y++)
                        {
                            satirAdYY = satirAdYY + satirBosluk;
                            satirMiktarYY = satirMiktarYY + satirBosluk;
                            e.Graphics.DrawString("  " + altTbl.Rows[y]["sip_temp_alt_stk_krt_ad"].ToString(), font, siyah, satirAdXX, satirAdYY);
                            e.Graphics.DrawString(Convert.ToDouble(altTbl.Rows[y]["sip_temp_alt_miktar"]).ToString("#,##0.##"), font, siyah, satirMiktarXX, satirMiktarYY);
                        }
                    }
                }
                #endregion

            }
            //}
            else if (altSecildi == true)
            {
                #region ALT LİSTEDEKİ ÜRÜNÜ YAZDIR
                int index = 0;
                for (int s = 0; s < listTabak.SelectedItems.Count; s++)
                {
                    //if (listTabak.Items[s].BackColor == System.Drawing.Color.Red)
                    //{
                    if (index > 0)
                    {
                        satirAdYY = satirAdYY + satirBosluk;
                        satirMiktarYY = satirMiktarYY + satirBosluk;
                    }
                    string ad = listTabak.SelectedItems[s].SubItems[1].Text;
                    if (ad.Length > 10)
                    {
                        ad = ad.Substring(0, 10);
                    }
                    e.Graphics.DrawString(ad + Dil.MetinCevir("(KARISIK)"), font, siyah, satirAdXX, satirAdYY);
                    e.Graphics.DrawString(listTabak.SelectedItems[s].SubItems[2].Text, font, siyah, satirMiktarXX, satirMiktarYY);
                    index++;
                    //}
                }
                #endregion
            }
            atananyazici = "";
            suankiprinter = "";
            onbasimkontrol = "1";
        }
        private void ZorunluEkMalzemeVarMi(string stk_krt_id, string sip_temp_id)
        {
            //SEÇİLEN ÜRÜN İÇİN+ZORUNLU OLAN+BU İŞLEMDE GEÇERLİ OLAN+SÜREKLİ OLAN 
            //VEYA TARİH ARALIĞINA DAHİL OLAN EKSTRA MALZEMELER NELER??? (KAMPANYA OLAN VEYA OLMAYANLARIN TÜMÜ)
            DataTable tablo = baglanti.TabloyaCek("select ekstra_urun_mlzm_id,ekstra_urun_mlzm_mlzm_id," +
                "ekstra_urun_mlzm_miktar,ekstra_urun_mlzm_birim_ad,ekstra_urun_mlzm_ek_fiyat," +
                "ekstra_urun_mlzm_kampanya AS kampanya " +
                "from ekstra_urun_mlzm_tbl where ekstra_urun_mlzm_stk_krt_id='" + stk_krt_id + "' " +
                "and substring(ekstra_urun_mlzm_islem_tip,3,1)='1' " +
                "and ekstra_urun_mlzm_zorunlu='1' and (ekstra_urun_mlzm_sure_tip='0' " +
                "or '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "' between ekstra_urun_mlzm_tarih1 " +
                "and ekstra_urun_mlzm_tarih2)");
            for (int s = 0; s < tablo.Rows.Count; s++)
            {
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "insert into ekstra_mlzm_ekle_tbl (ekstra_mlzm_ekle_stk_krt_id," +
                    "ekstra_mlzm_ekle_mlzm_id,ekstra_mlzm_ekle_miktar,ekstra_mlzm_ekle_birim_ad," +
                    "ekstra_mlzm_ekle_ek_fiyat,ekstra_mlzm_ekle_sip_temp_id,ekstra_mlzm_ekle_adsyon_no," +
                    "ekstra_mlzm_ekle_ek_kllnc_tnm_id,ekstra_mlzm_ekle_ek_kayit_zaman,ekstra_mlzm_ekle_kampanya," +
                    "ekstra_mlzm_ekle_zorunlu) " +
                    "values ('" + stk_krt_id + "'," +
                    "'" + tablo.Rows[s]["ekstra_urun_mlzm_mlzm_id"].ToString() + "'," +
                    "'" + tablo.Rows[s]["ekstra_urun_mlzm_miktar"].ToString() + "'," +
                    "'" + tablo.Rows[s]["ekstra_urun_mlzm_birim_ad"].ToString() + "'," +
                    "'" + tablo.Rows[s]["ekstra_urun_mlzm_ek_fiyat"].ToString() + "'," +
                    "'" + sip_temp_id + "','" + frmAnaForm.adisyonNo + "'," +
                    "'" + frmAnaForm.kullaniciId + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," +
                    "'" + tablo.Rows[s]["kampanya"].ToString() + "','1')";
                sqlCmd.ExecuteNonQuery();
                sqlCon.Close();
                ekfiyat = Convert.ToDouble(tablo.Rows[s]["ekstra_urun_mlzm_ek_fiyat"]);
                string sonId = baglanti.son_id("ekstra_mlzm_ekle_tbl", "ekstra_mlzm_ekle_id");
                baglanti.SipTempKmpTblInsert(sip_temp_id, frmAnaForm.adisyonNo, stk_krt_id, "3", tablo.Rows[s]["ekstra_urun_mlzm_mlzm_id"].ToString(), tablo.Rows[s]["ekstra_urun_mlzm_miktar"].ToString(), tablo.Rows[s]["ekstra_urun_mlzm_ek_fiyat"].ToString(), frmAnaForm.kullaniciId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), sonId);
            }
            if (tablo.Rows.Count > 0)
            {
               // baglanti.sqlCumlesiYolla("update sip_temp_tbl set sip_temp_kampanya='3' where sip_temp_id='" + sip_temp_id + "' and sip_temp_kampanya='0'");
                sqlCon.Open();
                sqlCom.CommandText = "select sip_temp_tutar from sip_temp_tbl where sip_temp_id='" + sip_temp_id + "' and sip_temp_kampanya='0'";
                SqlDataReader dr = sqlCom.ExecuteReader();
                if (dr.Read())
                {
                    ilkfiyat = Convert.ToDouble(dr["sip_temp_tutar"]);
                }
                string lasttoplam = "";
                lasttoplam = Convert.ToString(ilkfiyat + ekfiyat);
                sqlCon.Close();
                baglanti.sqlCumlesiYolla("update sip_temp_tbl set sip_temp_kampanya='3',sip_temp_tutar='" + lasttoplam + "' where sip_temp_id='" + sip_temp_id + "' and sip_temp_kampanya='0'");
            }
        }

        private void frmPaket_FormClosing(object sender, FormClosingEventArgs e)
        {

            frmAnaForm.formacikmi = "0";
            frmAnaForm.aktifMasaId = "";
            //frmAnaForm.adisyonNo = "0";
            frmAnaForm.anamiktar = "";
            frmAnaForm.barkodGram = "";
            //MessageBox.Show(frmAnaForm.adisyonNo);
        }

        private void btnHesapKapat_Click(object sender, EventArgs e)
        {
            try
            {
                frmAnaForm.adisyonNo = lblAdisyonNo.Text;
            }
            catch
            {

            }
            if (Convert.ToDouble(lblTutar.Text) > 0)
            {
                AdisyonKapatilmisMi();
                if (AdisyonAcik == "HAYIR")
                {
                    MessageBox.Show(Dil.MetinCevir("ADISYON_BASILMAMIS_LUTFEN_ADISYON_BASINIZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                frmHesapKapat.islemTip = "2";
                frmHesapKapat.musteriId =musteriId;
                frmHesapKapat.musteriAd = lblSecilenMusteriAd.Text;
                frmHesapKapat frm = new frmHesapKapat();
                frm.ShowDialog();
                if (frmHesapKapat.hesapKapatildi == true)
                {
                    btnListeAc_Click(sender, e);
                    frmHesapKapat.hesapKapatildi = false;
                    frmHesapKapat.musteriId = "0";
                }
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("TUTAR_0_OLAMAZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
        private void UrunBulBarkod(string barkod, string barkodgram)
        {
            #region ÜRÜNÜN FİYATINI BUL
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select stk_krt_id,stk_krt_ad,stk_krt_satis_tur,stk_krt_satis_fiyat_1 from stk_krt_tbl " +
                "where stk_krt_barkod_1='" + barkod + "' and stk_krt_durum='1'";
            SqlDataReader mydr = sqlCmd.ExecuteReader();
            if (mydr.Read())
            {
                if (mydr["stk_krt_satis_tur"].ToString() == "0")//STK_KRT_TBL TABLOSUNDA SATIŞ TÜR="0" İSE ADET, "1" İSE GRAMAJ
                {
                    barkodgram = "1";
                }
                satisFiyat = Convert.ToString(Convert.ToDouble(mydr["stk_krt_satis_fiyat_1"].ToString()) * Convert.ToDouble(barkodgram));
                //satisfiyat1 = satisfiyat;
                txtSatisFiyat.Text = satisFiyat;
                urunAd = mydr["stk_krt_ad"].ToString();
                urunId = mydr["stk_krt_id"].ToString();
                //////urun_id = mydr.GetString(0).ToString();
                tempUrunId = mydr["stk_krt_id"].ToString();
                UrunEkle(barkodgram);//////uruneklemasa(barkodgram);
                txtBarkod.Text = "";

            }
            else
            {
                if (txtBarkod.Text.Length == 13)
                {
                    BarkodUrunKod = txtBarkod.Text.Substring(0, 7);
                    BarkodUrunKilo = Convert.ToString(Convert.ToInt32(txtBarkod.Text.Substring(7, 5)));
                }

                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "select stk_krt_id,stk_krt_ad,stk_krt_satis_tur,stk_krt_satis_fiyat_1 " +
                    "from stk_krt_tbl  " +
                    "where stk_krt_barkod_1='" + BarkodUrunKod + "' and stk_krt_durum='1'";
                SqlDataReader mydr1 = sqlCmd.ExecuteReader();
                if (mydr1.Read())
                {
                    if (mydr1["stk_krt_satis_tur"].ToString() == "0")//STK_KRT_TBL TABLOSUNDA SATIŞ TÜR="0" İSE ADET, "1" İSE GRAMAJ
                    {
                        barkodgram = "1";
                    }
                    else
                    {
                        barkodgram = BarkodUrunKilo;
                    }

                    satisFiyat = Convert.ToString(Convert.ToDouble(mydr1["stk_krt_satis_fiyat_1"].ToString()) * Convert.ToDouble(barkodgram));
                    //satisfiyat1 = satisfiyat;
                    txtSatisFiyat.Text = satisFiyat;
                    urunAd = mydr1["stk_krt_ad"].ToString();
                    urunId = mydr1["stk_krt_id"].ToString();
                    tempUrunId = mydr1["stk_krt_id"].ToString();
                    UrunEkle(barkodgram);//////uruneklemasa(barkodgram);
                    txtBarkod.Text = "";
                }
            }
            txtBarkod.Text = "";
            #endregion
        }
        private void txtBarkod_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtBarkod.Text.Length > 0)
                {
                    miktar = "0.0";
                    BarkodUrunKod = txtBarkod.Text;
                    UrunBulBarkod(BarkodUrunKod, "0");
                }
            }
            miktar = "1";
        }

        private void button39_Click(object sender, EventArgs e)
        {
           
            
        }

        private void button42_Click_1(object sender, EventArgs e)
        {
            FormCollection fc = Application.OpenForms;
            for (int i = 0; i < fc.Count; i++)
            {
                string ad = fc[i].Text;
                if (ad != "PAKET İŞLEMLERİ")
                {
                    fc[i].WindowState = FormWindowState.Minimized;//FormWindowState.Minimized;//((fc[i].WindowState == FormWindowState.Maximized || fc[i].WindowState == FormWindowState.Normal) ? FormWindowState.Minimized : FormWindowState.Normal);
                }
                else { this.Opacity = 0; }
            }
        }

        private void frmPaket_Activated(object sender, EventArgs e)
        {
            ////this.Refresh();
            //sqlCon.Close();
            //sqlCon.ConnectionString = baglanti.adres2();
            //SatisUrunDoldur();
            AdisyonVeIndirimTutarGetir();
            if (_paketIlkLayoutKaydi)
                PaketPastelUygula(_paketSonFontScale);
        }

        private void label67_Click(object sender, EventArgs e)
        {
           
        }

        private void button39_Click_1(object sender, EventArgs e)
        {
            frmFiyatGor.tip = "3";
            frmFiyatGor frm = new frmFiyatGor();
            frm.ShowDialog();
        }

        private void btnSehirEkle_Click(object sender, EventArgs e)
        {

        }

        private void btnSehirEkle_Click_1(object sender, EventArgs e)
        {
            frmDegerTanimlama.tbl = sehirTbl;//Convert.ToInt32(textBox2.Text);
            Ekle("3");
            //frmCariKartIslemleri_Load(sender,e);
            string eshr_id = "";
            try
            {
                eshr_id = cmbSehir.SelectedValue.ToString();
            }
            catch { }
            sehirYukle();
            
        }
        private void Ekle(string alan_no)
        {
            frmDegerTanimlama.arg1 = Convert.ToInt32(alan_no);
            frmDegerTanimlama.arg2 = 0;
            adapte.SelectCommand = sqlCom;
            frmDegerTanimlama.myadapte = adapte;
            frmDegerTanimlama.zorunlu = false;
            sqlCom.Parameters.Clear();
            sqlCom.CommandText = "select tnm_alt_id,tnm_alt_tanim_id,arg1,tnm_alt_durum from tbl_tanim_alt where tnm_alt_tanim_id='" + alan_no + "'";
            frmDegerTanimlama.komut = sqlCom;

            frmDegerTanimlama gr = new frmDegerTanimlama();
            gr.ShowDialog();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            MusteriListeDoldur();
        }

        private void printDocument2_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            sqlCon.Close();
            sqlCon.Open();
            #region tasarımı çek
            sqlCom.CommandText = "select [tbl_adisyon_dizayn_id],[tbl_adisyon_dizayn_tip_id]," +
               " [tbl_adisyon_dizayn_1],[tbl_adisyon_dizayn_2],[tbl_adisyon_dizayn_3],[tbl_adisyon_dizayn_4]" +
               ",[tbl_adisyon_dizayn_5],[tbl_adisyon_dizayn_6],[tbl_adisyon_dizayn_7],[tbl_adisyon_dizayn_8]" +
               ",[tbl_adisyon_dizayn_9],[tbl_adisyon_dizayn_10],[tbl_adisyon_dizayn_11],[tbl_adisyon_dizayn_12]" +
               ",[tbl_adisyon_dizayn_13],[tbl_adisyon_dizayn_14],[tbl_adisyon_dizayn_15],[tbl_adisyon_dizayn_16]" +
               ",[tbl_adisyon_dizayn_17],[tbl_adisyon_dizayn_18],[tbl_adisyon_dizayn_19],[tbl_adisyon_dizayn_20]" +
               ",[tbl_adisyon_dizayn_21],[tbl_adisyon_dizayn_22],[tbl_adisyon_dizayn_23],[tbl_adisyon_dizayn_24]" +
               ",[tbl_adisyon_dizayn_25],[tbl_adisyon_dizayn_26],[tbl_adisyon_dizayn_27],[tbl_adisyon_dizayn_28]" +
               ",[tbl_adisyon_dizayn_29],[tbl_adisyon_dizayn_30],[tbl_adisyon_dizayn_31],[tbl_adisyon_dizayn_32]" +
               ",[tbl_adisyon_dizayn_33],[tbl_adisyon_dizayn_34],[tbl_adisyon_dizayn_35],[tbl_adisyon_dizayn_36]" +
               ",[tbl_adisyon_dizayn_37],[tbl_adisyon_dizayn_38],[tbl_adisyon_dizayn_39],[tbl_adisyon_dizayn_40]" +
               ",[tbl_adisyon_dizayn_41],[tbl_adisyon_dizayn_42],[tbl_adisyon_dizayn_43],[tbl_adisyon_dizayn_44]" +
               ",[tbl_adisyon_dizayn_45],[tbl_adisyon_dizayn_46],[tbl_adisyon_dizayn_47],[tbl_adisyon_dizayn_48]" +
               ",[tbl_adisyon_dizayn_49],[tbl_adisyon_dizayn_50],[tbl_adisyon_dizayn_51],[tbl_adisyon_dizayn_52]" +
               ",[tbl_adisyon_dizayn_53],[tbl_adisyon_dizayn_54],[tbl_adisyon_dizayn_55],[tbl_adisyon_dizayn_56]" +
               ",[tbl_adisyon_dizayn_57],[tbl_adisyon_dizayn_58],[tbl_adisyon_dizayn_59],[tbl_adisyon_dizayn_60]" +
               ",[tbl_adisyon_dizayn_61],[tbl_adisyon_dizayn_62],[tbl_adisyon_dizayn_63],[tbl_adisyon_dizayn_64]" +
               ",[tbl_adisyon_dizayn_65],[tbl_adisyon_dizayn_66],[tbl_adisyon_dizayn_67],[tbl_adisyon_dizayn_68]" +
               ",[tbl_adisyon_dizayn_69],[tbl_adisyon_dizayn_70],[tbl_adisyon_dizayn_71],[tbl_adisyon_dizayn_72]" +
               ",[tbl_adisyon_dizayn_73],[tbl_adisyon_dizayn_74],[tbl_adisyon_dizayn_75],[tbl_adisyon_dizayn_76]" +
               ",[tbl_adisyon_dizayn_77],[tbl_adisyon_dizayn_78],[tbl_adisyon_dizayn_79],[tbl_adisyon_dizayn_80]" +
               ",[tbl_adisyon_dizayn_81],[tbl_adisyon_dizayn_82],[tbl_adisyon_dizayn_83],[tbl_adisyon_dizayn_84]" +
               ",[tbl_adisyon_dizayn_85],[tbl_adisyon_dizayn_86],[tbl_adisyon_dizayn_87]" +
               ",[tbl_adisyon_dizayn_90],[tbl_adisyon_dizayn_91],[tbl_adisyon_dizayn_92],[tbl_adisyon_dizayn_93]," +
               "[tbl_adisyon_dizayn_94],[tbl_adisyon_dizayn_95],[tbl_adisyon_dizayn_96],[tbl_adisyon_dizayn_97]," +
               "[tbl_adisyon_dizayn_98],[tbl_adisyon_dizayn_99],[tbl_adisyon_dizayn_100],[tbl_adisyon_dizayn_101]" +
               ",[tbl_adisyon_dizayn_102],[tbl_adisyon_dizayn_103]" +
               "FROM [tbl_adisyon_dizayn] where tbl_adisyon_varsayilan='1' and " +
               "tbl_adisyon_dizayn_tip_id='4' and tbl_adisyon_dizayn_durum='1'";
            #endregion
            SqlDataReader mysqlrdrprint = sqlCom.ExecuteReader();
            // SqlDataReader mysqlrdr = sqlCom.ExecuteReader();
            if (mysqlrdrprint.Read())
            {
                #region
                string dizayn1 = mysqlrdrprint["tbl_adisyon_dizayn_1"].ToString();
                string dizayn2 = mysqlrdrprint["tbl_adisyon_dizayn_2"].ToString();
                string dizayn3 = mysqlrdrprint["tbl_adisyon_dizayn_3"].ToString();
                string dizayn4 = mysqlrdrprint["tbl_adisyon_dizayn_4"].ToString();
                string dizayn5 = mysqlrdrprint["tbl_adisyon_dizayn_5"].ToString();
                string dizayn6 = mysqlrdrprint["tbl_adisyon_dizayn_6"].ToString();
                string dizayn7 = mysqlrdrprint["tbl_adisyon_dizayn_7"].ToString();
                string dizayn8 = mysqlrdrprint["tbl_adisyon_dizayn_8"].ToString();
                string dizayn9 = mysqlrdrprint["tbl_adisyon_dizayn_9"].ToString();
                string dizayn10 = mysqlrdrprint["tbl_adisyon_dizayn_10"].ToString();
                string dizayn11 = mysqlrdrprint["tbl_adisyon_dizayn_11"].ToString();
                string dizayn12 = mysqlrdrprint["tbl_adisyon_dizayn_12"].ToString();
                string dizayn13 = mysqlrdrprint["tbl_adisyon_dizayn_13"].ToString();
                string dizayn14 = mysqlrdrprint["tbl_adisyon_dizayn_14"].ToString();
                string dizayn15 = mysqlrdrprint["tbl_adisyon_dizayn_15"].ToString();
                string dizayn16 = mysqlrdrprint["tbl_adisyon_dizayn_16"].ToString();
                string dizayn17 = mysqlrdrprint["tbl_adisyon_dizayn_17"].ToString();
                string dizayn18 = mysqlrdrprint["tbl_adisyon_dizayn_18"].ToString();
                string dizayn19 = mysqlrdrprint["tbl_adisyon_dizayn_19"].ToString();
                string dizayn20 = mysqlrdrprint["tbl_adisyon_dizayn_20"].ToString();
                string dizayn21 = mysqlrdrprint["tbl_adisyon_dizayn_21"].ToString();
                string dizayn22 = mysqlrdrprint["tbl_adisyon_dizayn_22"].ToString();
                string dizayn23 = mysqlrdrprint["tbl_adisyon_dizayn_23"].ToString();
                string dizayn24 = mysqlrdrprint["tbl_adisyon_dizayn_24"].ToString();
                string dizayn25 = mysqlrdrprint["tbl_adisyon_dizayn_25"].ToString();
                string dizayn26 = mysqlrdrprint["tbl_adisyon_dizayn_26"].ToString();
                string dizayn27 = mysqlrdrprint["tbl_adisyon_dizayn_27"].ToString();
                string dizayn28 = mysqlrdrprint["tbl_adisyon_dizayn_28"].ToString();
                string dizayn29 = mysqlrdrprint["tbl_adisyon_dizayn_29"].ToString();
                string dizayn30 = mysqlrdrprint["tbl_adisyon_dizayn_30"].ToString();
                string dizayn31 = mysqlrdrprint["tbl_adisyon_dizayn_31"].ToString();
                string dizayn32 = mysqlrdrprint["tbl_adisyon_dizayn_32"].ToString();
                string dizayn33 = mysqlrdrprint["tbl_adisyon_dizayn_33"].ToString();
                string dizayn34 = mysqlrdrprint["tbl_adisyon_dizayn_34"].ToString();
                string dizayn35 = mysqlrdrprint["tbl_adisyon_dizayn_35"].ToString();
                string dizayn36 = mysqlrdrprint["tbl_adisyon_dizayn_36"].ToString();
                string dizayn37 = mysqlrdrprint["tbl_adisyon_dizayn_37"].ToString();
                string dizayn38 = mysqlrdrprint["tbl_adisyon_dizayn_38"].ToString();
                string dizayn39 = mysqlrdrprint["tbl_adisyon_dizayn_39"].ToString();
                string dizayn40 = mysqlrdrprint["tbl_adisyon_dizayn_40"].ToString();
                string dizayn41 = mysqlrdrprint["tbl_adisyon_dizayn_41"].ToString();
                string dizayn42 = mysqlrdrprint["tbl_adisyon_dizayn_42"].ToString();
                string dizayn43 = mysqlrdrprint["tbl_adisyon_dizayn_43"].ToString();
                string dizayn44 = mysqlrdrprint["tbl_adisyon_dizayn_44"].ToString();
                string dizayn45 = mysqlrdrprint["tbl_adisyon_dizayn_45"].ToString();
                string dizayn46 = mysqlrdrprint["tbl_adisyon_dizayn_46"].ToString();
                string dizayn47 = mysqlrdrprint["tbl_adisyon_dizayn_47"].ToString();
                string dizayn48 = mysqlrdrprint["tbl_adisyon_dizayn_48"].ToString();
                string dizayn49 = mysqlrdrprint["tbl_adisyon_dizayn_49"].ToString();
                string dizayn50 = mysqlrdrprint["tbl_adisyon_dizayn_50"].ToString();
                string dizayn51 = mysqlrdrprint["tbl_adisyon_dizayn_51"].ToString();
                string dizayn52 = mysqlrdrprint["tbl_adisyon_dizayn_52"].ToString();
                string dizayn53 = mysqlrdrprint["tbl_adisyon_dizayn_53"].ToString();
                string dizayn54 = mysqlrdrprint["tbl_adisyon_dizayn_54"].ToString();
                string dizayn55 = mysqlrdrprint["tbl_adisyon_dizayn_55"].ToString();
                string dizayn56 = mysqlrdrprint["tbl_adisyon_dizayn_56"].ToString();
                string dizayn57 = mysqlrdrprint["tbl_adisyon_dizayn_57"].ToString();
                string dizayn58 = mysqlrdrprint["tbl_adisyon_dizayn_58"].ToString();
                string dizayn59 = mysqlrdrprint["tbl_adisyon_dizayn_59"].ToString();
                string dizayn60 = mysqlrdrprint["tbl_adisyon_dizayn_60"].ToString();
                string dizayn61 = mysqlrdrprint["tbl_adisyon_dizayn_61"].ToString();
                string dizayn62 = mysqlrdrprint["tbl_adisyon_dizayn_62"].ToString();
                string dizayn63 = mysqlrdrprint["tbl_adisyon_dizayn_63"].ToString();
                string dizayn64 = mysqlrdrprint["tbl_adisyon_dizayn_64"].ToString();
                string dizayn65 = mysqlrdrprint["tbl_adisyon_dizayn_65"].ToString();
                string dizayn66 = mysqlrdrprint["tbl_adisyon_dizayn_66"].ToString();
                string dizayn67 = mysqlrdrprint["tbl_adisyon_dizayn_67"].ToString();
                string dizayn68 = mysqlrdrprint["tbl_adisyon_dizayn_68"].ToString();
                string dizayn69 = mysqlrdrprint["tbl_adisyon_dizayn_69"].ToString();
                string dizayn70 = mysqlrdrprint["tbl_adisyon_dizayn_70"].ToString();
                string dizayn71 = mysqlrdrprint["tbl_adisyon_dizayn_71"].ToString();
                string dizayn72 = mysqlrdrprint["tbl_adisyon_dizayn_72"].ToString();
                string dizayn73 = mysqlrdrprint["tbl_adisyon_dizayn_73"].ToString();
                string dizayn74 = mysqlrdrprint["tbl_adisyon_dizayn_74"].ToString();
                string dizayn75 = mysqlrdrprint["tbl_adisyon_dizayn_75"].ToString();
                string dizayn76 = mysqlrdrprint["tbl_adisyon_dizayn_76"].ToString();
                string dizayn77 = mysqlrdrprint["tbl_adisyon_dizayn_77"].ToString();
                string dizayn78 = mysqlrdrprint["tbl_adisyon_dizayn_78"].ToString();
                string dizayn79 = mysqlrdrprint["tbl_adisyon_dizayn_79"].ToString();
                string dizayn80 = mysqlrdrprint["tbl_adisyon_dizayn_80"].ToString();
                string dizayn81 = mysqlrdrprint["tbl_adisyon_dizayn_81"].ToString();
                string dizayn82 = mysqlrdrprint["tbl_adisyon_dizayn_82"].ToString();
                string dizayn83 = mysqlrdrprint["tbl_adisyon_dizayn_83"].ToString();
                string dizayn84 = mysqlrdrprint["tbl_adisyon_dizayn_84"].ToString();
                string dizayn90 = mysqlrdrprint["tbl_adisyon_dizayn_90"].ToString();
                string dizayn91 = mysqlrdrprint["tbl_adisyon_dizayn_91"].ToString();
                string dizayn92 = mysqlrdrprint["tbl_adisyon_dizayn_92"].ToString();
                string dizayn93 = mysqlrdrprint["tbl_adisyon_dizayn_93"].ToString();
                string dizayn94 = mysqlrdrprint["tbl_adisyon_dizayn_94"].ToString();
                string dizayn95 = mysqlrdrprint["tbl_adisyon_dizayn_95"].ToString();
                string dizayn96 = mysqlrdrprint["tbl_adisyon_dizayn_96"].ToString();
                string dizayn97 = mysqlrdrprint["tbl_adisyon_dizayn_97"].ToString();
                string dizayn98 = mysqlrdrprint["tbl_adisyon_dizayn_98"].ToString();
                string dizayn99 = mysqlrdrprint["tbl_adisyon_dizayn_99"].ToString();
                string dizayn100 = mysqlrdrprint["tbl_adisyon_dizayn_100"].ToString();
                string dizayn101 = mysqlrdrprint["tbl_adisyon_dizayn_101"].ToString();
                string dizayn102 = mysqlrdrprint["tbl_adisyon_dizayn_102"].ToString();
                string dizayn103 = mysqlrdrprint["tbl_adisyon_dizayn_103"].ToString();
                #endregion
                StringFormat drawFormat = new StringFormat();
                drawFormat.FormatFlags = StringFormatFlags.DisplayFormatControl;
                #region adisyon bastırırlıyor
                if (mysqlrdrprint["tbl_adisyon_dizayn_102"].ToString() == "")
                {
                    dizayn102 = "1";
                }
                if (mysqlrdrprint["tbl_adisyon_dizayn_103"].ToString() == "")
                {
                    dizayn103 = "1";
                }

                Font font = new Font("arial", Convert.ToInt32(dizayn102));//Times New Roman-Arial

                Brush siyah;
                siyah = Brushes.Black;


                sqlCon.Close();
                sqlCon.Open();
                SqlCommand mycmd33 = new SqlCommand("select sum(sip_temp_tutar) as toptoplam from sip_temp_tbl " +
            "where sip_temp_adisyon_no=@1 and sip_temp_alt_id='0'" +
            "group by sip_temp_adisyon_no", sqlCon);
                mycmd33.Parameters.Clear();
                mycmd33.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataAdapter myadpt33 = new SqlDataAdapter(mycmd33);
                DataSet ds33 = new DataSet();
                myadpt33.Fill(ds33);
                DataRowCollection drc33 = ds33.Tables[0].Rows;
                int sayi33 = drc33.Count;
                if (sayi33 > 0)
                {

                    foreach (DataRow dr33 in drc33)
                    {

                    }
                }
                SqlCommand mycmd1 = new SqlCommand("select kullanici_ad,sip_detay_tutar,masa_ad,sip_detay_alt_adisyon," +
            "sip_detay_adisyon_no,sip_detay_indirim_tutar,sip_detay_kuver_adet,sip_detay_acilis_tarih " +
            "from sip_detay_tbl inner join kullanici on sip_detay_garson_id=kullanici_id " +
            "inner join masa_tbl on masa_id=sip_detay_masa_id inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no " +
            "where sip_detay_adisyon_no=@1 and sip_temp_durum='0'", sqlCon);
                mycmd1.Parameters.Clear();
                mycmd1.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataAdapter myadpt1 = new SqlDataAdapter(mycmd1);
                DataSet ds1 = new DataSet();
                myadpt1.Fill(ds1);
                DataRowCollection drc1 = ds1.Tables[0].Rows;
                int sayi1 = drc1.Count;
                if (sayi1 > 0)
                {

                    foreach (DataRow dr1 in drc1)
                    {

                        adkul = dr1["kullanici_ad"].ToString().Replace("ü", "u");
                        adkul = dr1["kullanici_ad"].ToString().Replace("Ü", "U");
                        adkul = adkul.Replace("ö", "o");
                        adkul = adkul.Replace("Ö", "O");
                        adkul = adkul.Replace("İ", "I");
                        adkul = adkul.Replace("ı", "i");
                        adkul = adkul.Replace("Ğ", "G");
                        adkul = adkul.Replace("ğ", "g");
                        adkul = adkul.Replace("Ş", "S");
                        adkul = adkul.Replace("ş", "s");
                        adkul = adkul.Replace("Ç", "C");
                        adkul = adkul.Replace("ç", "c");

                        pkuver = dr1["sip_detay_kuver_adet"].ToString();
                        pgarson = adkul;
                        pmasa = dr1["masa_ad"].ToString();
                        // ptoplam = dr1["sip_detay_tutar"].ToString();
                        pindirim = dr1["sip_detay_indirim_tutar"].ToString();
                        //label1.Text = ptoplam;
                        //label1.Text = pindirim;
                    }
                }

                int y = 0;
                x2 = "55";
                y2 = "90";
                y1 = "210";
                e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                if (dizayn90 == "0")
                {
                    e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, font, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
                }
                else
                {
                    Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                    e.Graphics.DrawString(dizayn1 + " " + frmAnaForm.adisyonNo, fontBold, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn3));
                }
                e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"), font, siyah, Convert.ToInt32(dizayn2), Convert.ToInt32(dizayn23) - 5);
                if (dizayn91 == "0")
                {
                    e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
                }
                else
                {
                    Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                    e.Graphics.DrawString(dizayn11 + " " + pgarson, fontBold, siyah, Convert.ToInt32(dizayn12), Convert.ToInt32(dizayn13));
                }
                //////////////e.Graphics.DrawString(dizayn11 + " " + pgarson, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
                if (dizayn92 == "0")
                {
                    e.Graphics.DrawString(dizayn6 + " " + pmasa, font, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
                }
                else
                {
                    Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                    e.Graphics.DrawString(dizayn6 + " " + pmasa, fontBold, siyah, Convert.ToInt32(dizayn7), Convert.ToInt32(dizayn8));
                }
                if (dizayn93 == "0")
                {
                    e.Graphics.DrawString(dizayn16 + " " + pkuver, font, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
                }
                else
                {
                    Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                    e.Graphics.DrawString(dizayn16 + " " + pkuver, fontBold, siyah, Convert.ToInt32(dizayn17), Convert.ToInt32(dizayn18));
                }
                if (dizayn94 == "0")
                {
                    e.Graphics.DrawString(dizayn21, font, siyah, Convert.ToInt32(dizayn22), Convert.ToInt32(dizayn23));
                }
                else
                {
                    Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                    e.Graphics.DrawString(dizayn21 + " ", fontBold, siyah, Convert.ToInt32(dizayn22), Convert.ToInt32(dizayn23));
                }
                if (dizayn95 == "0")
                {
                    e.Graphics.DrawString(dizayn26, font, siyah, Convert.ToInt32(dizayn27), Convert.ToInt32(dizayn28));
                }
                else
                {
                    Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                    e.Graphics.DrawString(dizayn26 + " ", fontBold, siyah, Convert.ToInt32(dizayn27), Convert.ToInt32(dizayn28));
                }
                if (dizayn96 == "0")
                {
                    //e.Graphics.DrawString(dizayn31, font, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
                }
                else
                {
                    Font fontBold = new Font("arial", Convert.ToInt32(dizayn102), FontStyle.Bold);
                    //e.Graphics.DrawString(dizayn31 + " ", fontBold, siyah, Convert.ToInt32(dizayn32), Convert.ToInt32(dizayn33));
                }
                e.Graphics.DrawString("-----------------------------------------------------------------", font, siyah, 1, Convert.ToInt32(dizayn23) + 2, drawFormat);
                Font font2 = new Font("arial", Convert.ToInt32(dizayn103));
                #region karısık olmadan bas
                sqlCon.Close();
                sqlCon.Open();
                SqlCommand mycmd = new SqlCommand();
                mycmd.Connection = sqlCon;
                mycmd.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad,sip_temp_alt_id,sip_temp_miktar," +
                    "sum(sip_temp_miktar)as toplam,sip_temp_porsiyon_miktar as adet,sum(sip_temp_tutar)as tutartoplam,sip_temp_porsiyon,menu_tnm_icerik_id from sip_temp_tbl " +
                    " inner join menu_tnm_tbl ON menu_tnm_urun_id = sip_temp_stk_krt_id " +
                    " INNER JOIN stk_krt_tbl ON menu_tnm_icerik_id = stk_krt_id" +
                    " left join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id " +
                    " left join kategori on tbl_kategori_urun_kat_id=Kategori_id " +
                    "where stk_krt_yazdirilsin='1' and sip_temp_adisyon_no=@1 " +
                    "and sip_temp_alt_tip='0' and sip_temp_stk_krt_id<>'0' and sip_temp_durum='0' " +
                    "and (Kategori_Printer='" + atananyazici + "' or stk_krt_yazici='" + atananyazici + "') " +
                    "group by sip_temp_id,sip_temp_stk_krt_id,stk_krt_ad," +
                    "sip_temp_alt_id,sip_temp_miktar,sip_temp_porsiyon,sip_temp_porsiyon_miktar,menu_tnm_icerik_id order by sip_temp_stk_krt_id,sip_temp_alt_id,sip_temp_miktar";
                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                DataSet ds = new DataSet();
                myadpt.Fill(ds);
                DataRowCollection drc = ds.Tables[0].Rows;
                int sayi = drc.Count;
                if (sayi > 0)
                {
                    y = Convert.ToInt32(dizayn63);
                    foreach (DataRow dr in drc)
                    {

                        sqlCon.Close();
                        sqlCon.Open();
                        SqlCommand mycmdisim = new SqlCommand();
                        mycmdisim.Connection = sqlCon;
                        mycmdisim.CommandText = "select * from menu_tnm_tbl inner join stk_krt_tbl on menu_tnm_urun_id = stk_krt_id" +
                                                " where menu_tnm_icerik_id=@1 ";



                        mycmdisim.Parameters.Clear();
                        mycmdisim.Parameters.Add("@1", SqlDbType.VarChar).Value = dr["menu_tnm_icerik_id"].ToString();

                        mysqlrdrprint = mycmdisim.ExecuteReader();
                        if (mysqlrdrprint.Read())
                        {
                            adisim = mysqlrdrprint["stk_krt_ad"].ToString().Replace("ü", "u");
                            adisim = mysqlrdrprint["stk_krt_ad"].ToString().Replace("Ü", "U");
                            adisim = adisim.Replace("ö", "o");
                            adisim = adisim.Replace("Ö", "O");
                            adisim = adisim.Replace("İ", "I");
                            adisim = adisim.Replace("ı", "i");
                            adisim = adisim.Replace("Ğ", "G");
                            adisim = adisim.Replace("ğ", "g");
                            adisim = adisim.Replace("Ş", "S");
                            adisim = adisim.Replace("ş", "s");
                            adisim = adisim.Replace("Ç", "C");

                        }



                        #region tüm ürünler bastırılıyo
                        string ad = dr["stk_krt_ad"].ToString().Replace("ü", "u");
                        ad = dr["stk_krt_ad"].ToString().Replace("Ü", "U");
                        ad = ad.Replace("ö", "o");
                        ad = ad.Replace("Ö", "O");
                        ad = ad.Replace("İ", "I");
                        ad = ad.Replace("ı", "i");
                        ad = ad.Replace("Ğ", "G");
                        ad = ad.Replace("ğ", "g");
                        ad = ad.Replace("Ş", "S");
                        ad = ad.Replace("ş", "s");
                        ad = ad.Replace("Ç", "C");
                        ad = ad.Replace("ç", "c");
                        string kontid = dr["sip_temp_stk_krt_id"].ToString();
                        if (kontid == "1")
                        {

                        }
                        else
                        {
                            if (ad.Length > 25)
                            {
                                ad = ad.Substring(0, 25);
                            }
                            else
                            {
                                ad = ad;
                            }


                            string tip = "";

                            tip = dr["toplam"].ToString();

                            porsiyonmu = dr["sip_temp_porsiyon"].ToString();
                            if (porsiyonmu == "1")
                            {
                                pors = "prs";
                            }
                            else
                            {
                                pors = "";
                            }
                            e.Graphics.PageUnit = GraphicsUnit.Millimeter;

                            e.Graphics.DrawString(adisim, font2, siyah, Convert.ToInt32(dizayn62), y, drawFormat);
                            y = y + 5;
                            e.Graphics.DrawString(ad, font2, siyah, Convert.ToInt32(dizayn62) + 5, y, drawFormat);
                            if (tip == ".")
                            {
                                e.Graphics.DrawString(dr["toplam"].ToString(), font2, siyah, Convert.ToInt32(dizayn64), y, drawFormat);
                            }
                            else
                            {
                                string adet = dr["adet"].ToString();
                                adet = Convert.ToString(Convert.ToDecimal(adet).ToString("#,##0.##"));
                                string toplam = dr["tutartoplam"].ToString();
                                toplam = Convert.ToString(Convert.ToDecimal(toplam).ToString("#,##0.00#"));
                                string miktar = dr["sip_temp_miktar"].ToString();
                                miktar = Convert.ToString(Convert.ToDecimal(miktar).ToString("#,##0.##"));
                                e.Graphics.DrawString(miktar + "      " + adet + pors, font2, siyah, Convert.ToInt32(dizayn64), y);
                                //e.Graphics.DrawString(toplam, font2, siyah, Convert.ToInt32(dizayn66), y);
                            }

                            sqlCon.Close();
                            sqlCon.Open();
                            //SqlCommand mycmd2 = new SqlCommand("select tbl_ozellik_ekle_id from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1", sqlCon);
                            SqlCommand mycmd23 = new SqlCommand("select sip_detay_ozellik_aciklama from sip_detay_tbl where sip_detay_adisyon_no=@2" + (!baglanti.AdisyonYazdirmadaSipDetayOzellikAciklamasi ? " and 1=0" : ""), sqlCon);
                            mycmd23.Parameters.Clear();
                            //////mycmd2.Parameters.Add("@1", SqlDbType.VarChar).Value = dr11["sip_temp_stk_krt_id"].ToString();
                            //////mycmd2.Parameters.Add("@2", SqlDbType.VarChar).Value = dr11["sip_temp_id"].ToString();
                            mycmd23.Parameters.Add("@2", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                            SqlDataAdapter myadpt23 = new SqlDataAdapter(mycmd23);
                            DataSet ds23 = new DataSet();
                            myadpt23.Fill(ds23);
                            DataRowCollection drc23 = ds23.Tables[0].Rows;
                            int sayi23 = drc23.Count;
                            if (sayi23 > 0)
                            {
                                foreach (DataRow dr23 in drc23)
                                {
                                    string adacik = "";
                                    adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("ü", "u");
                                    adacik = dr23["sip_detay_ozellik_aciklama"].ToString().Replace("Ü", "U");
                                    adacik = adacik.Replace("ö", "o");
                                    adacik = adacik.Replace("Ö", "O");
                                    adacik = adacik.Replace("İ", "I");
                                    adacik = adacik.Replace("ı", "i");
                                    adacik = adacik.Replace("Ğ", "G");
                                    adacik = adacik.Replace("ğ", "g");
                                    adacik = adacik.Replace("Ş", "S");
                                    adacik = adacik.Replace("ş", "s");
                                    adacik = adacik.Replace("Ç", "C");
                                    adacik = adacik.Replace("ç", "c");
                                    //string miktar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_miktar"]).ToString("#,##0.##"));
                                    //string tutar = Convert.ToString(Convert.ToDecimal(dr2["ekstra_mlzm_ekle_ek_fiyat"]).ToString("#,##0.00#"));
                                    if (adacik.Length > 25)
                                        adacik = ad.Substring(0, 25);
                                    else
                                        adacik = adacik;
                                    e.Graphics.DrawString(adacik, font2, siyah, Convert.ToInt32(dizayn62) + 7, y + 2);
                                }
                            }
                            y = y + Convert.ToInt32(dizayn68) + 3;

                        #endregion

                        }
                    }
                #endregion

                    e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                    y = y + 10;

                #endregion

                    sqlCon.Close();
                    sqlCon.Open();
                    SqlCommand mycmd27 = new SqlCommand("update sip_detay_tbl set sip_detay_alt_adisyon='1' " +
                    "where sip_detay_adisyon_no=@1", sqlCon);
                    mycmd27.Parameters.Clear();
                    mycmd27.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                    SqlDataAdapter myadpt27 = new SqlDataAdapter(mycmd27);


                }
            }

           
            bekle = "0";
        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmPaket_FormClosed(object sender, FormClosedEventArgs e)
        {
            frmAnaForm.formacikmi = "0";
            if (_paketListeSatirImgList != null)
            {
                _paketListeSatirImgList.Dispose();
                _paketListeSatirImgList = null;
            }
        }

        private void button41_Click(object sender, EventArgs e)
        {
            if(listPaketListe.SelectedItems.Count>0)
            {
                panel8.Visible = true;
            }
            else
            {
                MessageBox.Show("Teslimat saati girebilmek için önce sipariş seciniz.", "Dikkat");
            }
        }

        private void button44_Click(object sender, EventArgs e)
        {
            panel8.Visible = false;
        }

        private void button43_Click(object sender, EventArgs e)
        {
            string secilenAdisyonNo = listPaketListe.Items[listPaketListe.SelectedItems[0].Index].SubItems[0].Text;
            sqlCon.Close();
            sqlCon.Open();

            //baglanti.sqlCumlesiYolla("update sip_temp_tbl set sip_temp_kampanya='3',sip_temp_tutar='" + lasttoplam + "' where sip_temp_id='" + sip_temp_id + "' and sip_temp_kampanya='0'");
            baglanti.sqlCumlesiYolla("UPDATE sip_detay_tbl SET sip_detay_teslim_tar='" + dtpteslim.Value.ToString("HH:mm") + "' WHERE (sip_detay_adisyon_no=" + secilenAdisyonNo + ")");
                sqlCmd.Parameters.Clear();
                //sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value =;
                //sqlCmd.Parameters.Add("@0", SqlDbType.VarChar).Value = ;
                //sqlCmd.ExecuteNonQuery();
                PaketSiparisDoldur();
                panel8.Visible = false;
                


        }

        private void button56_Click(object sender, EventArgs e)
        {
            pnlozelfiyat.Visible = false;
        }

        private void button57_Click(object sender, EventArgs e)
        {
            pnlozelfiyat.Visible = true;
        }

        private void button55_Click(object sender, EventArgs e)
        {
            ozelfiyatadet = "1";
            txtfiyatbelirt.Deger = txtfiyatbelirt.Deger + ozelfiyatadet;
        }

        private void button54_Click(object sender, EventArgs e)
        {
            ozelfiyatadet = "2";
            txtfiyatbelirt.Deger = txtfiyatbelirt.Deger + ozelfiyatadet;
        }

        private void button53_Click(object sender, EventArgs e)
        {
            ozelfiyatadet = "3";
            txtfiyatbelirt.Deger = txtfiyatbelirt.Deger + ozelfiyatadet;
        }

        private void button52_Click(object sender, EventArgs e)
        {
            ozelfiyatadet = "4";
            txtfiyatbelirt.Deger = txtfiyatbelirt.Deger + ozelfiyatadet;
        }

        private void button51_Click(object sender, EventArgs e)
        {
            ozelfiyatadet = "5";
            txtfiyatbelirt.Deger = txtfiyatbelirt.Deger + ozelfiyatadet;
        }

        private void button50_Click(object sender, EventArgs e)
        {
            ozelfiyatadet = "6";
            txtfiyatbelirt.Deger = txtfiyatbelirt.Deger + ozelfiyatadet;
        }

        private void button49_Click(object sender, EventArgs e)
        {
            ozelfiyatadet = "7";
            txtfiyatbelirt.Deger = txtfiyatbelirt.Deger + ozelfiyatadet;
        }

        private void button48_Click(object sender, EventArgs e)
        {
            ozelfiyatadet = "8";
            txtfiyatbelirt.Deger = txtfiyatbelirt.Deger + ozelfiyatadet;
        }

        private void button47_Click(object sender, EventArgs e)
        {
            ozelfiyatadet = "9";
            txtfiyatbelirt.Deger = txtfiyatbelirt.Deger + ozelfiyatadet;
        }

        private void button46_Click(object sender, EventArgs e)
        {
            ozelfiyatadet = "0";
            txtfiyatbelirt.Deger = txtfiyatbelirt.Deger + ozelfiyatadet;
        }

        private void button45_Click(object sender, EventArgs e)
        {

        }

        protected override void WndProc(ref Message m)
        {
            const int WM_NCLBUTTONDBLCLK = 0x00A3;
            const int HTCAPTION = 2;
            const int WM_SYSCOMMAND = 0x0112;
            const int SC_MAXIMIZE = 0xF030;

            if (m.Msg == WM_NCLBUTTONDBLCLK && m.WParam.ToInt32() == HTCAPTION)
                return;
            if (m.Msg == WM_SYSCOMMAND && (m.WParam.ToInt32() & 0xFFF0) == SC_MAXIMIZE)
                return;

            base.WndProc(ref m);
        }
    }
}
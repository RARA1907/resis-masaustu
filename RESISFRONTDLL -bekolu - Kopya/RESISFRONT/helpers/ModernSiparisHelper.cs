using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using RESISFRONT;

namespace RESISFRONT.Helpers
{
    /// <summary>
    /// Modern sipariş ekranı için helper metodlar
    /// Dinamik buton oluşturma ve responsive boyutlandırma
    /// </summary>
    public static class ModernSiparisHelper
    {
        /// <summary>
        /// FlowLayoutPanel içinde butonları responsive olarak boyutlandır
        /// </summary>
        /// <param name="flowPanel">Butonların bulunduğu FlowLayoutPanel</param>
        /// <param name="columns">Sütun sayısı (4-6 arası önerilir)</param>
        /// <param name="buttonHeight">Buton yüksekliği (0 ise otomatik hesaplanır)</param>
        public static void AdjustButtonSizes(FlowLayoutPanel flowPanel, int columns = 4, int buttonHeight = 0)
        {
            try
            {
                if (flowPanel == null || flowPanel.Controls.Count == 0) return;
                
                int containerWidth = flowPanel.ClientSize.Width;
                int padding = flowPanel.Padding.Left + flowPanel.Padding.Right;
                int margin = 5; // Butonlar arası boşluk
                
                // Buton genişliği hesapla
                int buttonWidth = (containerWidth - padding - (margin * (columns - 1))) / columns;
                
                // Minimum ve maksimum boyut sınırları
                if (buttonWidth < 80) buttonWidth = 80;
                if (buttonWidth > 200) buttonWidth = 200;
                
                // Buton yüksekliği (16:10 oranı veya belirtilen değer)
                if (buttonHeight == 0)
                {
                    buttonHeight = (int)(buttonWidth * 0.6); // 16:10 oranı
                }
                if (buttonHeight < 40) buttonHeight = 40;
                if (buttonHeight > 100) buttonHeight = 100;
                
                // Tüm butonları boyutlandır
                foreach (Control control in flowPanel.Controls)
                {
                    if (control is Button button)
                    {
                        button.Width = buttonWidth;
                        button.Height = buttonHeight;
                        button.Margin = new Padding(margin / 2);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Buton boyutlandırma hatası: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Kategori butonu oluştur
        /// </summary>
        /// <param name="kategoriId">Kategori ID</param>
        /// <param name="kategoriAd">Kategori adı</param>
        /// <param name="kategoriRenk">Kategori rengi (Color.Name formatında)</param>
        /// <param name="clickHandler">Click event handler</param>
        /// <returns>Oluşturulan buton</returns>
        public static Button CreateCategoryButton(string kategoriId, string kategoriAd, string kategoriRenk, EventHandler clickHandler)
        {
            Button btn = new Button();
            
            // Temel özellikler
            btn.Name = $"btnKategori_{kategoriId}";
            btn.Tag = kategoriId;
            btn.Text = kategoriAd;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            
            // Renk ayarı
            Color buttonColor;
            if (string.IsNullOrEmpty(kategoriRenk))
            {
                buttonColor = MaterialDesignHelper.Colors.Accent; // Varsayılan turuncu
            }
            else
            {
                try
                {
                    buttonColor = Color.FromName(kategoriRenk);
                    // Eğer renk bulunamazsa varsayılan kullan
                    if (buttonColor.IsKnownColor == false && buttonColor.ToArgb() == 0)
                    {
                        buttonColor = MaterialDesignHelper.Colors.Accent;
                    }
                }
                catch
                {
                    buttonColor = MaterialDesignHelper.Colors.Accent;
                }
            }
            
            btn.BackColor = buttonColor;
            btn.ForeColor = Color.White;
            
            // Font
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.TextAlign = ContentAlignment.MiddleCenter;
            
            // Hover efektleri
            Color originalColor = buttonColor;
            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = MaterialDesignHelper.DarkenColor(originalColor, 0.15f);
            };
            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = originalColor;
            };
            btn.MouseDown += (s, e) =>
            {
                btn.BackColor = MaterialDesignHelper.DarkenColor(originalColor, 0.3f);
            };
            btn.MouseUp += (s, e) =>
            {
                btn.BackColor = MaterialDesignHelper.DarkenColor(originalColor, 0.15f);
            };
            
            // Click event
            if (clickHandler != null)
            {
                btn.Click += clickHandler;
            }
            
            return btn;
        }
        
        /// <summary>
        /// Ürün butonu oluştur
        /// </summary>
        /// <param name="urunId">Ürün ID</param>
        /// <param name="urunAd">Ürün adı</param>
        /// <param name="urunRenk">Ürün rengi (Color.Name formatında)</param>
        /// <param name="clickHandler">Click event handler</param>
        /// <returns>Oluşturulan buton</returns>
        public static Button CreateProductButton(string urunId, string urunAd, string urunRenk, EventHandler clickHandler)
        {
            Button btn = new Button();
            
            // Temel özellikler
            btn.Name = $"btnUrun_{urunId}";
            btn.Tag = urunId;
            btn.Text = urunAd;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            
            // Renk ayarı
            Color buttonColor;
            if (string.IsNullOrEmpty(urunRenk))
            {
                buttonColor = Color.Turquoise; // Varsayılan turkuaz
            }
            else
            {
                try
                {
                    buttonColor = Color.FromName(urunRenk);
                    // Eğer renk bulunamazsa varsayılan kullan
                    if (buttonColor.IsKnownColor == false && buttonColor.ToArgb() == 0)
                    {
                        buttonColor = Color.Turquoise;
                    }
                }
                catch
                {
                    buttonColor = Color.Turquoise;
                }
            }
            
            btn.BackColor = buttonColor;
            btn.ForeColor = Color.Black;
            
            // Font
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btn.TextAlign = ContentAlignment.MiddleCenter;
            
            // Hover efektleri
            Color originalColor = buttonColor;
            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = MaterialDesignHelper.DarkenColor(originalColor, 0.15f);
                btn.ForeColor = Color.White;
            };
            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = originalColor;
                btn.ForeColor = Color.Black;
            };
            btn.MouseDown += (s, e) =>
            {
                btn.BackColor = MaterialDesignHelper.DarkenColor(originalColor, 0.3f);
                btn.ForeColor = Color.White;
            };
            btn.MouseUp += (s, e) =>
            {
                btn.BackColor = MaterialDesignHelper.DarkenColor(originalColor, 0.15f);
                btn.ForeColor = Color.White;
            };
            
            // Click event
            if (clickHandler != null)
            {
                btn.Click += clickHandler;
            }
            
            return btn;
        }
        
        /// <summary>
        /// Veritabanından kategori listesini yükle ve butonlar oluştur
        /// </summary>
        /// <param name="flowPanel">Butonların ekleneceği FlowLayoutPanel</param>
        /// <param name="clickHandler">Kategori seçildiğinde çağrılacak event handler</param>
        /// <param name="connectionString">Veritabanı bağlantı string'i</param>
        public static void LoadKategoriler(FlowLayoutPanel flowPanel, EventHandler clickHandler, string connectionString = null)
        {
            try
            {
                if (flowPanel == null) return;
                
                // Mevcut butonları temizle
                flowPanel.Controls.Clear();
                
                // Bağlantı string'i belirlenir
                string connStr = connectionString ?? baglanti.adres2();
                
                // SQL sorgusu
                string sql = "SELECT Kategori_id, Kategori_Ad, Kategori_renk " +
                            "FROM kategori " +
                            "WHERE Kategori_Grub = '5' AND Kategori_goster = '1' " +
                            "ORDER BY Kategori_sira ASC";
                
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                string kategoriId = dr["Kategori_id"].ToString();
                                string kategoriAd = dr["Kategori_Ad"].ToString();
                                string kategoriRenk = dr["Kategori_renk"]?.ToString() ?? "";
                                
                                // Buton oluştur
                                Button btn = CreateCategoryButton(kategoriId, kategoriAd, kategoriRenk, clickHandler);
                                
                                // FlowLayoutPanel'e ekle
                                flowPanel.Controls.Add(btn);
                            }
                        }
                    }
                }
                
                // Butonları responsive olarak boyutlandır
                AdjustButtonSizes(flowPanel, 4);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Kategori yükleme hatası: {ex.Message}");
                MessageBox.Show($"Kategoriler yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        /// <summary>
        /// Veritabanından kategoriye ait ürün listesini yükle ve butonlar oluştur
        /// </summary>
        /// <param name="flowPanel">Butonların ekleneceği FlowLayoutPanel</param>
        /// <param name="kategoriId">Kategori ID</param>
        /// <param name="clickHandler">Ürün seçildiğinde çağrılacak event handler</param>
        /// <param name="connectionString">Veritabanı bağlantı string'i</param>
        public static void LoadUrunler(FlowLayoutPanel flowPanel, string kategoriId, EventHandler clickHandler, string connectionString = null)
        {
            try
            {
                if (flowPanel == null || string.IsNullOrEmpty(kategoriId)) return;
                
                // Mevcut butonları temizle
                flowPanel.Controls.Clear();
                
                // Bağlantı string'i belirlenir
                string connStr = connectionString ?? baglanti.adres2();
                
                // SQL sorgusu
                string sql = "SELECT stk_krt_id, stk_krt_ad, stk_krt_renk " +
                            "FROM stk_krt_tbl " +
                            "INNER JOIN tbl_kategori_urun ON tbl_kategori_urun_urun_id = stk_krt_id " +
                            "WHERE tbl_kategori_urun_kat_id = @kategoriId " +
                            "AND stk_krt_durum = '1' " +
                            "ORDER BY tbl_kategori_urun_sira_no ASC";
                
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@kategoriId", kategoriId);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                string urunId = dr["stk_krt_id"].ToString();
                                string urunAd = dr["stk_krt_ad"].ToString();
                                string urunRenk = dr["stk_krt_renk"]?.ToString() ?? "";
                                
                                // Buton oluştur
                                Button btn = CreateProductButton(urunId, urunAd, urunRenk, clickHandler);
                                
                                // FlowLayoutPanel'e ekle
                                flowPanel.Controls.Add(btn);
                            }
                        }
                    }
                }
                
                // Butonları responsive olarak boyutlandır
                AdjustButtonSizes(flowPanel, 4);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ürün yükleme hatası: {ex.Message}");
                MessageBox.Show($"Ürünler yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

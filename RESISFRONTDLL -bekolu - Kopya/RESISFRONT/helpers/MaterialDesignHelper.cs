using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace RESISFRONT.Helpers
{
    /// <summary>
    /// Material Design renkleri ve stilleri için helper
    /// </summary>
    public static class MaterialDesignHelper
    {
        // Material Design Renk Paleti
        public static class Colors
        {
            // Primary Colors
            public static Color Primary = Color.FromArgb(33, 150, 243); // Mavi
            public static Color PrimaryDark = Color.FromArgb(25, 118, 210);
            public static Color PrimaryLight = Color.FromArgb(100, 181, 246);
            
            // Accent Colors
            public static Color Accent = Color.FromArgb(255, 152, 0); // Turuncu
            public static Color AccentDark = Color.FromArgb(245, 124, 0);
            
            // Background Colors
            public static Color BackgroundLight = Color.FromArgb(250, 250, 250);
            public static Color BackgroundDark = Color.FromArgb(33, 33, 33);
            public static Color SurfaceLight = Color.White;
            public static Color SurfaceDark = Color.FromArgb(48, 48, 48);
            
            // Text Colors
            public static Color TextPrimary = Color.FromArgb(33, 33, 33);
            public static Color TextSecondary = Color.FromArgb(117, 117, 117);
            public static Color TextPrimaryDark = Color.White;
            public static Color TextSecondaryDark = Color.FromArgb(189, 189, 189);
            
            // Status Colors
            public static Color Success = Color.FromArgb(76, 175, 80); // Yeşil
            public static Color Warning = Color.FromArgb(255, 193, 7); // Sarı
            public static Color Error = Color.FromArgb(244, 67, 54); // Kırmızı
            public static Color Info = Color.FromArgb(33, 150, 243); // Mavi
            
            // Masa Durum Renkleri
            public static Color MasaBos = Color.FromArgb(200, 230, 201); // Açık yeşil
            public static Color MasaDolu = Color.FromArgb(255, 183, 77); // Turuncu
            public static Color MasaRezerve = Color.FromArgb(144, 202, 249); // Açık mavi
            public static Color MasaKirli = Color.FromArgb(255, 224, 130); // Sarı
            public static Color MasaHazir = Color.FromArgb(129, 199, 132); // Yeşil
        }

        /// <summary>
        /// Material Design buton stili uygula
        /// </summary>
        public static void ApplyMaterialButtonStyle(Button button, Color? primaryColor = null, bool preserveImage = false)
        {
            Color btnColor = primaryColor ?? Colors.Primary;
            
            // BackgroundImage'ı kaldır
            button.BackgroundImage = null;
            button.BackgroundImageLayout = ImageLayout.None;
            
            // Image'ı koru (eğer preserveImage true ise)
            if (!preserveImage)
            {
                button.Image = null;
            }
            else if (button.Image != null)
            {
                // Image varsa, ImageAlign'i ayarla
                button.ImageAlign = ContentAlignment.MiddleCenter;
            }
            
            // UseVisualStyleBackColor'ı false yap - gölge efektini kaldırmak için
            button.UseVisualStyleBackColor = false;
            
            // Flat style
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button.Cursor = Cursors.Hand;
            
            // Font - Mevcut font'u koru, sadece boyut ayarla
            if (button.Font == null || button.Font.Size < 9)
            {
                button.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            }
            
            // Yazı rengi belirleme - Text varsa ve pastel renk ise koyu, yoksa beyaz
            Color originalForeColor;
            bool isLightColor = IsLightColor(btnColor); // Pastel/açık renk kontrolü
            
            if (button.Image != null && preserveImage)
            {
                originalForeColor = Color.FromArgb(50, 50, 50); // Koyu gri (Image ile birlikte)
            }
            else if (!string.IsNullOrEmpty(button.Text) && isLightColor)
            {
                originalForeColor = Color.FromArgb(30, 30, 30); // Koyu gri (pastel renkli butonlar için)
            }
            else
            {
                originalForeColor = Color.White; // Beyaz (koyu renkli butonlar için)
            }
            
            button.ForeColor = originalForeColor;
            
            // Normal durum
            button.BackColor = btnColor;
            
            // Hover efekti - hover durumunda yazı rengi siyah olacak (okunabilirlik için)
            Color hoverForeColor = Color.Black; // Hover'da siyah - her zaman okunaklı
            button.MouseEnter += (s, e) =>
            {
                button.BackColor = DarkenColor(btnColor, 0.15f);
                button.ForeColor = hoverForeColor; // Hover'da siyah
            };
            
            button.MouseLeave += (s, e) =>
            {
                button.BackColor = btnColor;
                button.ForeColor = originalForeColor; // Normal durumda orijinal renk
            };
            
            button.MouseDown += (s, e) =>
            {
                button.BackColor = DarkenColor(btnColor, 0.3f);
                button.ForeColor = hoverForeColor; // Click'te de siyah
            };
            
            button.MouseUp += (s, e) =>
            {
                button.BackColor = DarkenColor(btnColor, 0.15f);
                button.ForeColor = hoverForeColor; // MouseUp'da da siyah
            };
        }

        /// <summary>
        /// Rengi koyulaştır
        /// </summary>
        public static Color DarkenColor(Color color, float factor)
        {
            int r = (int)(color.R * (1 - factor));
            int g = (int)(color.G * (1 - factor));
            int b = (int)(color.B * (1 - factor));
            return Color.FromArgb(color.A, r, g, b);
        }
        
        /// <summary>
        /// Renk açık/pastel mi kontrol et (yazı rengi için)
        /// </summary>
        private static bool IsLightColor(Color color)
        {
            // RGB değerlerinin ortalaması 200'den büyükse açık renk sayılır
            int avg = (color.R + color.G + color.B) / 3;
            return avg > 200;
        }

        /// <summary>
        /// Rengi açıklaştır
        /// </summary>
        private static Color LightenColor(Color color, float factor)
        {
            int r = (int)(color.R + (255 - color.R) * factor);
            int g = (int)(color.G + (255 - color.G) * factor);
            int b = (int)(color.B + (255 - color.B) * factor);
            return Color.FromArgb(color.A, r, g, b);
        }

        /// <summary>
        /// Yuvarlak köşeli buton çiz
        /// </summary>
        public static void DrawRoundedButton(Graphics g, Button button, int cornerRadius = 4)
        {
            Rectangle rect = new Rectangle(0, 0, button.Width - 1, button.Height - 1);
            GraphicsPath path = CreateRoundedRectanglePath(rect, cornerRadius);

            using (SolidBrush brush = new SolidBrush(button.BackColor))
            {
                g.FillPath(brush, path);
            }
        }

        private static GraphicsPath CreateRoundedRectanglePath(Rectangle rect, int cornerRadius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, cornerRadius * 2, cornerRadius * 2, 180, 90);
            path.AddArc(rect.Right - cornerRadius * 2, rect.Y, cornerRadius * 2, cornerRadius * 2, 270, 90);
            path.AddArc(rect.Right - cornerRadius * 2, rect.Bottom - cornerRadius * 2, cornerRadius * 2, cornerRadius * 2, 0, 90);
            path.AddArc(rect.X, rect.Bottom - cornerRadius * 2, cornerRadius * 2, cornerRadius * 2, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}

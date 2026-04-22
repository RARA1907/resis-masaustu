using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RESISFRONT.Helpers
{
    /// <summary>
    /// Modern buton tasarımı için helper metodlar
    /// </summary>
    public static class ModernButtonHelper
    {
        /// <summary>
        /// Butonu modern tasarıma dönüştür
        /// </summary>
        public static void ApplyModernStyle(Button button)
        {
            // Temel özellikler
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Color.FromArgb(0, 123, 255); // Modern mavi
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.Padding = new Padding(5);

            // Hover ve click efektleri için event'ler
            button.MouseEnter += (s, e) =>
            {
                button.BackColor = Color.FromArgb(0, 105, 217); // Daha koyu mavi (hover)
            };

            button.MouseLeave += (s, e) =>
            {
                button.BackColor = Color.FromArgb(0, 123, 255); // Normal mavi
            };

            button.MouseDown += (s, e) =>
            {
                button.BackColor = Color.FromArgb(0, 86, 179); // Daha koyu (click)
            };

            button.MouseUp += (s, e) =>
            {
                button.BackColor = Color.FromArgb(0, 105, 217); // Hover rengi
            };
        }

        /// <summary>
        /// Belirli renkte modern buton oluştur
        /// </summary>
        public static void ApplyModernStyle(Button button, Color backColor, Color hoverColor, Color clickColor)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = backColor;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.Padding = new Padding(5);

            button.MouseEnter += (s, e) =>
            {
                button.BackColor = hoverColor;
            };

            button.MouseLeave += (s, e) =>
            {
                button.BackColor = backColor;
            };

            button.MouseDown += (s, e) =>
            {
                button.BackColor = clickColor;
            };

            button.MouseUp += (s, e) =>
            {
                button.BackColor = hoverColor;
            };
        }

        /// <summary>
        /// Buton için yuvarlak köşeli arka plan çiz
        /// </summary>
        public static void DrawRoundedButton(Graphics g, Button button, int cornerRadius = 8)
        {
            Rectangle rect = new Rectangle(0, 0, button.Width - 1, button.Height - 1);
            GraphicsPath path = CreateRoundedRectanglePath(rect, cornerRadius);

            using (SolidBrush brush = new SolidBrush(button.BackColor))
            {
                g.FillPath(brush, path);
            }

            using (Pen pen = new Pen(button.BackColor, 2))
            {
                g.DrawPath(pen, path);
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

using System;
using System.Drawing;
using System.Windows.Forms;

namespace RESISFRONT.Helpers
{
    /// <summary>
    /// Form ve içindeki tüm kontrolleri ekran boyutuna göre ölçeklendiren sınıf
    /// </summary>
    public static class FormScaler
    {
        /// <summary>
        /// Formu ve içindeki tüm kontrolleri ekran boyutuna göre ölçeklendir
        /// </summary>
        /// <param name="form">Ölçeklendirilecek form</param>
        /// <param name="designWidth">Tasarım zamanındaki form genişliği</param>
        /// <param name="designHeight">Tasarım zamanındaki form yüksekliği</param>
        public static void ScaleForm(Form form, int designWidth, int designHeight)
        {
            try
            {
                // Ekran çözünürlüğünü al
                Screen primaryScreen = Screen.PrimaryScreen;
                Rectangle workingArea = primaryScreen.WorkingArea;
                
                // Ölçeklendirme oranlarını hesapla
                float scaleX = (float)workingArea.Width / designWidth;
                float scaleY = (float)workingArea.Height / designHeight;
                
                // Minimum ölçeklendirme oranını kullan (bozulmayı önlemek için)
                float scale = Math.Min(scaleX, scaleY);
                
                // Formu tam ekran yap
                form.WindowState = FormWindowState.Normal;
                form.FormBorderStyle = FormBorderStyle.None;
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new Point(0, 0);
                form.Size = workingArea.Size;
                
                // Tüm kontrolleri ölçeklendir
                ScaleControlsRecursive(form.Controls, scale);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Form ölçeklendirme hatası: {ex.Message}");
                // Hata durumunda sadece maximize yap
                form.WindowState = FormWindowState.Maximized;
            }
        }
        
        /// <summary>
        /// Tüm kontrolleri recursive olarak ölçeklendir
        /// </summary>
        private static void ScaleControlsRecursive(Control.ControlCollection controls, float scale)
        {
            foreach (Control control in controls)
            {
                try
                {
                    // Dock kullanan kontrollerin pozisyonunu ve boyutunu ölçeklendirme
                    // (Dock otomatik ayarlar) ama içeriğini ölçeklendir
                    bool skipPositionScaling = false;
                    if (control.Dock != DockStyle.None)
                    {
                        skipPositionScaling = true;
                    }
                    // Anchor kullanıyorsa ve tüm yönlerde anchor varsa pozisyon ölçeklendirme
                    else if (control.Anchor == (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right))
                    {
                        skipPositionScaling = true;
                    }
                    
                    // Pozisyon ve boyut ölçeklendirme (Dock kullanmıyorsa)
                    if (!skipPositionScaling)
                    {
                        control.Left = (int)(control.Left * scale);
                        control.Top = (int)(control.Top * scale);
                        
                        // Butonlar için maksimum boyut sınırı (çok büyük olmasın)
                        if (control is Button button)
                        {
                            int newWidth = (int)(control.Width * scale);
                            int newHeight = (int)(control.Height * scale);
                            
                            // Butonlar için maksimum boyut: 250x100
                            if (newWidth > 250) newWidth = 250;
                            if (newHeight > 100) newHeight = 100;
                            
                            // Minimum boyut: orijinal boyutun %80'i
                            int minWidth = (int)(control.Width * 0.8f);
                            int minHeight = (int)(control.Height * 0.8f);
                            if (newWidth < minWidth) newWidth = minWidth;
                            if (newHeight < minHeight) newHeight = minHeight;
                            
                            control.Width = newWidth;
                            control.Height = newHeight;
                        }
                        else
                        {
                            // Diğer kontroller normal ölçeklendirme
                            control.Width = (int)(control.Width * scale);
                            control.Height = (int)(control.Height * scale);
                        }
                    }
                    
                    // Font, Margin ve Padding'i her zaman ölçeklendir
                    ScaleControlContent(control, scale);
                    
                    // Özel kontroller için ek işlemler
                    if (control is ListView listView)
                    {
                        // ListView kolon genişliklerini ölçeklendir
                        foreach (ColumnHeader column in listView.Columns)
                        {
                            column.Width = (int)(column.Width * scale);
                        }
                        // Alt kontrolleri ölçeklendir
                        ScaleControlsRecursive(control.Controls, scale);
                    }
                    else if (control is TabControl tabControl)
                    {
                        // TabControl'ün ItemSize'unu ölçeklendir
                        tabControl.ItemSize = new Size(
                            (int)(tabControl.ItemSize.Width * scale),
                            (int)(tabControl.ItemSize.Height * scale)
                        );
                        
                        // TabPage'leri ölçeklendir
                        foreach (TabPage tabPage in tabControl.TabPages)
                        {
                            ScaleControlsRecursive(tabPage.Controls, scale);
                        }
                    }
                    else if (control is DataGridView dataGridView)
                    {
                        // DataGridView kolon genişliklerini ölçeklendir
                        foreach (DataGridViewColumn column in dataGridView.Columns)
                        {
                            column.Width = (int)(column.Width * scale);
                        }
                        // Row height'ı ölçeklendir
                        dataGridView.RowTemplate.Height = (int)(dataGridView.RowTemplate.Height * scale);
                        // Alt kontrolleri ölçeklendir
                        ScaleControlsRecursive(control.Controls, scale);
                    }
                    else if (control is Panel || control is GroupBox || control is UserControl || control is ContainerControl)
                    {
                        // Container kontroller için alt kontrolleri ölçeklendir
                        ScaleControlsRecursive(control.Controls, scale);
                    }
                    else if (control.Controls.Count > 0)
                    {
                        // Diğer kontrollerin alt kontrolleri varsa ölçeklendir
                        ScaleControlsRecursive(control.Controls, scale);
                    }
                }
                catch (Exception ex)
                {
                    // Bir kontrol ölçeklendirilemezse devam et
                    System.Diagnostics.Debug.WriteLine($"Kontrol ölçeklendirme hatası ({control.Name}): {ex.Message}");
                }
            }
        }
        
        /// <summary>
        /// Kontrolün içeriğini ölçeklendir (font, margin, padding)
        /// </summary>
        private static void ScaleControlContent(Control control, float scale)
        {
            try
            {
                // Font boyutunu ölçeklendir (minimum 8pt)
                if (control.Font != null)
                {
                    float newSize = control.Font.Size * scale;
                    if (newSize >= 8)
                    {
                        control.Font = new Font(control.Font.FontFamily, newSize, control.Font.Style);
                    }
                }
                
                // Margin ve Padding'i ölçeklendir
                if (control.Margin != null)
                {
                    control.Margin = new Padding(
                        (int)(control.Margin.Left * scale),
                        (int)(control.Margin.Top * scale),
                        (int)(control.Margin.Right * scale),
                        (int)(control.Margin.Bottom * scale)
                    );
                }
                
                if (control.Padding != null)
                {
                    control.Padding = new Padding(
                        (int)(control.Padding.Left * scale),
                        (int)(control.Padding.Top * scale),
                        (int)(control.Padding.Right * scale),
                        (int)(control.Padding.Bottom * scale)
                    );
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Kontrol içeriği ölçeklendirme hatası ({control.Name}): {ex.Message}");
            }
        }
        
        /// <summary>
        /// Formu tam ekran yap (sadece boyutlandırma, ölçeklendirme yok)
        /// </summary>
        public static void MakeFullScreen(Form form)
        {
            try
            {
                Screen primaryScreen = Screen.PrimaryScreen;
                Rectangle workingArea = primaryScreen.WorkingArea;
                
                form.WindowState = FormWindowState.Normal;
                form.FormBorderStyle = FormBorderStyle.None;
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new Point(0, 0);
                form.Size = workingArea.Size;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Tam ekran ayarlama hatası: {ex.Message}");
                form.WindowState = FormWindowState.Maximized;
            }
        }
    }
}

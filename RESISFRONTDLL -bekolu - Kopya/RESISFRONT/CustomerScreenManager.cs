using System;
using System.Linq;
using System.Windows.Forms;

namespace RESISFRONT
{
    public class CustomerScreenManager
    {
        private static CustomerScreenManager _instance;
        public static CustomerScreenManager Instance => _instance ?? (_instance = new CustomerScreenManager());
        private CustomerScreenManager() { }

        private CustomerScreenForm _screenForm;

        public void AcMusteriEkrani(string url)
        {
            try
            {
                if (_screenForm != null && !_screenForm.IsDisposed)
                {
                    _screenForm.AktifMod();
                    _screenForm.BringToFront();
                    return;
                }

                Screen hedefEkran = Screen.AllScreens.FirstOrDefault(s => !s.Primary)
                                    ?? Screen.PrimaryScreen;

                if (Screen.AllScreens.Length == 1)
                {
                    MessageBox.Show(
                        "Sadece 1 monitör algılandı.\nMüşteri ekranı aynı monitörde açılacak.",
                        "Monitör Uyarısı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                _screenForm = new CustomerScreenForm(url);
                _screenForm.StartPosition = FormStartPosition.Manual;
                _screenForm.Bounds = hedefEkran.Bounds;
                _screenForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Müşteri ekranı açılamadı:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public void BeklemeModu()
        {
            try
            {
                if (_screenForm != null && !_screenForm.IsDisposed)
                    _screenForm.BeklemeModu();
            }
            catch { }
        }

        public void AktifMod()
        {
            try
            {
                if (_screenForm != null && !_screenForm.IsDisposed)
                    _screenForm.AktifMod();
            }
            catch { }
        }

        public void KapatMusteriEkrani()
        {
            try
            {
                if (_screenForm != null && !_screenForm.IsDisposed)
                {
                    _screenForm.Close();
                    _screenForm = null;
                }
            }
            catch { }
        }

        public bool EkranAcikMi()
        {
            return _screenForm != null && !_screenForm.IsDisposed;
        }
    }
}

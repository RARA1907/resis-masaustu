using System;
using System.Threading.Tasks;

namespace RESISFRONT
{
    /// <summary>
    /// Müşteri ekranı (Blazor) ile senkron: ürün listesi güncellenince ve ödeme sonunda.
    /// HTTP arka planda; debounce ile üst üste istek birikmez. <see cref="CustomerDisplayService.IsEnabled"/> kapalıysa hiç çağrı yapılmaz.
    /// </summary>
    public partial class frmHizliSatis
    {
        private readonly CustomerDisplayService _musteriEkrani = new CustomerDisplayService();

        private void MusteriEkraniBildirGuncelle()
        {
            if (!CustomerDisplayService.IsEnabled)
                return;
            if (string.IsNullOrEmpty(frmAnaForm.kullaniciId))
                return;
            if (!int.TryParse(frmAnaForm.kullaniciId, out var id))
                return;
            var adisyonNo = frmAnaForm.adisyonNo;
            if (string.IsNullOrWhiteSpace(adisyonNo))
                return;

            _ = Task.Run(async () =>
            {
                try
                {
                    await _musteriEkrani.SiparisGuncelleAsync(id, adisyonNo).ConfigureAwait(false);
                }
                catch (Exception)
                {
                    // İsteğe bağlı entegrasyon; satış akışını etkileme
                }
            });
        }

        private void MusteriEkraniBildirTemizle()
        {
            if (!CustomerDisplayService.IsEnabled)
                return;
            if (string.IsNullOrEmpty(frmAnaForm.kullaniciId))
                return;
            if (!int.TryParse(frmAnaForm.kullaniciId, out var id))
                return;

            _ = Task.Run(async () =>
            {
                try
                {
                    await _musteriEkrani.EkraniTemizleAsync(id).ConfigureAwait(false);
                }
                catch (Exception)
                {
                }
            });
        }

        /// <summary>
        /// Hızlı satış kapanırken müşteri ekranına hoş geldiniz (BeklemeEkrani) yansısın diye API çağrısını bekler.
        /// </summary>
        private void MusteriEkraniBildirTemizleBekle()
        {
            if (!CustomerDisplayService.IsEnabled)
                return;
            if (string.IsNullOrEmpty(frmAnaForm.kullaniciId))
                return;
            if (!int.TryParse(frmAnaForm.kullaniciId, out var id))
                return;

            try
            {
                _musteriEkrani.EkraniTemizleAsync(id).ConfigureAwait(false).GetAwaiter().GetResult();
            }
            catch
            {
            }
        }

        private void MusteriEkraniBildirHizliSatisAcildi()
        {
            if (!CustomerDisplayService.IsEnabled)
                return;
            if (string.IsNullOrEmpty(frmAnaForm.kullaniciId))
                return;
            if (!int.TryParse(frmAnaForm.kullaniciId, out var id))
                return;
            var adisyonNo = frmAnaForm.adisyonNo;
            if (string.IsNullOrWhiteSpace(adisyonNo))
                return;

            _ = Task.Run(async () =>
            {
                try
                {
                    await _musteriEkrani.HizliSatisAcildiAsync(id, adisyonNo).ConfigureAwait(false);
                }
                catch (Exception)
                {
                }
            });
        }
    }
}

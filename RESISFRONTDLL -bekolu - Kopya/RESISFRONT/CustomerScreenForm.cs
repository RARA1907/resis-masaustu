using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace RESISFRONT
{
    public partial class CustomerScreenForm : Form
    {
        /// <summary>HRESULT ERROR_BUSY — profil klasörü veya WebView2 kaynağı başka işlem tarafından kilitli.</summary>
        private const int HresultBusy = unchecked((int)0x800700AA);

        private WebView2 _webView;
        private readonly string _url;
        private bool _initStarted;

        public CustomerScreenForm(string url)
        {
            _url = url;
            InitializeComponent();

            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Normal;
            BackColor = System.Drawing.Color.Black;

            Shown += CustomerScreenForm_Shown;
        }

        private static string GetWebViewUserDataFolder()
        {
            var dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ResisDE",
                "MusteriEkraniWebView2");
            try
            {
                Directory.CreateDirectory(dir);
            }
            catch
            {
                // CreateAsync yine de dener
            }
            return dir;
        }

        private static void TrySetWebView2LoaderDirectory()
        {
            try
            {
                var baseDir = Application.StartupPath ?? "";
                var x86 = Path.Combine(baseDir, "runtimes", "win-x86", "native");
                if (File.Exists(Path.Combine(x86, "WebView2Loader.dll")))
                {
                    CoreWebView2Environment.SetLoaderDllFolderPath(x86);
                    return;
                }
                var x64 = Path.Combine(baseDir, "runtimes", "win-x64", "native");
                if (File.Exists(Path.Combine(x64, "WebView2Loader.dll")))
                {
                    CoreWebView2Environment.SetLoaderDllFolderPath(x64);
                }
            }
            catch (InvalidOperationException)
            {
                // Loader zaten yüklendi
            }
            catch
            {
                // yok say
            }
        }

        private async void CustomerScreenForm_Shown(object sender, EventArgs e)
        {
            Shown -= CustomerScreenForm_Shown;
            if (_initStarted) return;
            _initStarted = true;

            try
            {
                TrySetWebView2LoaderDirectory();

                string browserVer = null;
                try
                {
                    browserVer = CoreWebView2Environment.GetAvailableBrowserVersionString(null);
                }
                catch (Exception exVer)
                {
                    ShowWebView2Error(
                        "WebView2 çalışma zamanı bu işlem için bulunamadı veya yüklenemedi.\n\n" +
                        "Detay: " + exVer.Message);
                    return;
                }

                if (string.IsNullOrEmpty(browserVer))
                {
                    var proc = Environment.Is64BitProcess ? "64 bit" : "32 bit";
                    ShowWebView2Error(
                        "WebView2 Runtime bu süreç için görünmüyor.\n\n" +
                        "Uygulama süreci: " + proc + ".\n" +
                        "EXE klasörü: " + Application.StartupPath);
                    return;
                }

                var userData = GetWebViewUserDataFolder();
                var environment = await CoreWebView2Environment
                    .CreateAsync(null, userData)
                    .ConfigureAwait(true);

                _webView = new WebView2 { Dock = DockStyle.Fill };
                Controls.Add(_webView);

                // 0x800700AA (kaynak kullanımda): aynı profil / kilit — kısa aralıklarla yeniden dene
                Exception lastBusy = null;
                for (var attempt = 0; attempt < 5; attempt++)
                {
                    try
                    {
                        await _webView.EnsureCoreWebView2Async(environment).ConfigureAwait(true);
                        lastBusy = null;
                        break;
                    }
                    catch (Exception ex) when (ex.HResult == HresultBusy)
                    {
                        lastBusy = ex;
                        await Task.Delay(400 + attempt * 150).ConfigureAwait(true);
                    }
                }
                if (lastBusy != null)
                    throw lastBusy;

                _webView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
                _webView.CoreWebView2.Settings.AreDevToolsEnabled = false;

                _webView.Source = new Uri(_url);
            }
            catch (Exception ex)
            {
                var sb = new StringBuilder();
                sb.AppendLine("Müşteri ekranı (WebView2) başlatılamadı.");
                sb.AppendLine();
                sb.AppendLine("Hata: " + ex.Message);
                if (ex.HResult == HresultBusy)
                {
                    sb.AppendLine();
                    sb.AppendLine("0x800700AA: Profil klasörü kilitli veya WebView2 anlık meşgul.");
                    sb.AppendLine("• Birkaç saniye sonra tekrar deneyin; başka müşteri ekranı / Edge penceresi kapatın.");
                    sb.AppendLine("• Klasör: " + GetWebViewUserDataFolder());
                }
                if (ex.InnerException != null)
                {
                    sb.AppendLine();
                    sb.AppendLine("İç hata: " + ex.InnerException.Message);
                }
                sb.AppendLine();
                sb.AppendLine("WebView2: https://developer.microsoft.com/microsoft-edge/webview2/");
                sb.AppendLine("EXE klasörü: " + Application.StartupPath);
                ShowWebView2Error(sb.ToString());
            }
        }

        private static void ShowWebView2Error(string text)
        {
            MessageBox.Show(text, "Müşteri ekranı — WebView2", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public async void BeklemeModu()
        {
            try
            {
                if (_webView?.CoreWebView2 != null)
                    await _webView.CoreWebView2.ExecuteScriptAsync(
                        "window.dispatchEvent(new CustomEvent('bekleme-modu'))").ConfigureAwait(true);
            }
            catch { }
        }

        public async void AktifMod()
        {
            try
            {
                if (_webView?.CoreWebView2 != null)
                    await _webView.CoreWebView2.ExecuteScriptAsync(
                        "window.dispatchEvent(new CustomEvent('aktif-mod'))").ConfigureAwait(true);
            }
            catch { }
        }
    }
}

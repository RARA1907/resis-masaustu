using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Reflection;

namespace RESISFRONT
{
    public partial class frmBekoLoading : Form
    {
        private System.Windows.Forms.Timer animationTimer;
        private int dotCount = 0;
        private string baseMessage = "Yazarkasadan cevap bekleniyor";
        private bool isCancelled = false;

        public bool IsCancelled
        {
            get { return isCancelled; }
        }

        public frmBekoLoading()
        {
            InitializeComponent();
            this.TopMost = true;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void frmBekoLoading_Load(object sender, EventArgs e)
        {
            // Yazarkasa bağlantı durumunu kontrol et ve göster
            CheckConnectionStatus();
            
            // Animasyon timer'ını başlat
            animationTimer = new System.Windows.Forms.Timer();
            animationTimer.Interval = 500; // 500ms
            animationTimer.Tick += AnimationTimer_Tick;
            animationTimer.Start();

            // İlk mesajı göster
            UpdateMessage();
        }

        private void CheckConnectionStatus()
        {
            try
            {
                // IntegrationHub'dan bağlantı durumunu kontrol et
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string dllPath = Path.Combine(baseDir, "IntegrationHub.dll");
                
                if (File.Exists(dllPath))
                {
                    Assembly assembly = Assembly.LoadFrom(dllPath);
                    Type posCommType = assembly.GetType("IntegrationHub.POSCommunication", throwOnError: false);
                    
                    if (posCommType != null)
                    {
                        // POSCommunication instance'ını al
                        PropertyInfo instanceProp = posCommType.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
                        if (instanceProp == null)
                        {
                            // Alternatif: GetActiveDeviceIndex metodunu dene
                            MethodInfo getActiveDeviceMethod = posCommType.GetMethod("getActiveDeviceIndex", BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
                            if (getActiveDeviceMethod != null)
                            {
                                object instance = Activator.CreateInstance(posCommType);
                                object result = getActiveDeviceMethod.Invoke(instance, null);
                                int deviceIndex = result != null ? Convert.ToInt32(result) : -1;
                                
                                if (deviceIndex > 0)
                                {
                                    lblConnectionStatus.Text = "● Bağlı";
                                    lblConnectionStatus.ForeColor = Color.Green;
                                }
                                else
                                {
                                    lblConnectionStatus.Text = "● Bağlı Değil";
                                    lblConnectionStatus.ForeColor = Color.Red;
                                }
                                return;
                            }
                        }
                        else
                        {
                            object instance = instanceProp.GetValue(null);
                            if (instance != null)
                            {
                                MethodInfo getActiveDeviceMethod = instance.GetType().GetMethod("getActiveDeviceIndex", BindingFlags.Public | BindingFlags.Instance);
                                if (getActiveDeviceMethod != null)
                                {
                                    object result = getActiveDeviceMethod.Invoke(instance, null);
                                    int deviceIndex = result != null ? Convert.ToInt32(result) : -1;
                                    
                                    if (deviceIndex > 0)
                                    {
                                        lblConnectionStatus.Text = "● Bağlı";
                                        lblConnectionStatus.ForeColor = Color.Green;
                                    }
                                    else
                                    {
                                        lblConnectionStatus.Text = "● Bağlı Değil";
                                        lblConnectionStatus.ForeColor = Color.Red;
                                    }
                                    return;
                                }
                            }
                        }
                    }
                }
                
                // Bağlantı durumu kontrol edilemedi
                lblConnectionStatus.Text = "● Durum Bilinmiyor";
                lblConnectionStatus.ForeColor = Color.Orange;
            }
            catch (Exception ex)
            {
                // Hata durumunda
                lblConnectionStatus.Text = "● Durum Bilinmiyor";
                lblConnectionStatus.ForeColor = Color.Orange;
            }
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            dotCount = (dotCount + 1) % 4; // 0, 1, 2, 3, 0, 1, 2, 3...
            UpdateMessage();
        }

        private void UpdateMessage()
        {
            string dots = new string('.', dotCount);
            lblMessage.Text = baseMessage + dots;
            Application.DoEvents();
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            isCancelled = true;
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (animationTimer != null)
            {
                animationTimer.Stop();
                animationTimer.Dispose();
            }
            base.OnFormClosing(e);
        }
    }
}

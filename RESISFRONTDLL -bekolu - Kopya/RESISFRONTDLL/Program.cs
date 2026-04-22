using RESISFRONT;
using RESISFRONT.Models.Pos.Common;
using RESISFRONT.Pos.Providers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RESISFRONTDLL
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            RegisterGlobalExceptionHandlers();
            RunKablosuzTokenTest();

            bool folder = Directory.Exists("C://ResisRaporlar");
            if (!folder)
            {
                string adres = "C://ResisRaporlar";
                Directory.CreateDirectory(adres);
            }
            else
            {
                /////MessageBox.Show("Abartma Zaten Var!!!!!!");
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (RESISFRONT.Sabitler.ProgramCalissinmi("RESISFRONTDLL") == true)
                Application.Run(new RESISFRONT.frmAnaForm());
        }

        private static void RunKablosuzTokenTest()
        {
            try
            {
                var provider = new KablosuzPosProvider();
                provider.SetConfiguration(new PosConfiguration
                {
                    DeviceId = "1ffd5be8-8205-4ce7-8758-f54ca7e9de65",
                    Password = "f3e438dd0cd1006e3d26509d986d4de67f5bcc508348f07f7936e9df37f14008"
                });

                bool connected = provider.TestConnectionAsync().GetAwaiter().GetResult();
                Console.WriteLine("Token testi: " + connected);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Token testi hata: " + ex.Message);
            }
        }

        private static void RegisterGlobalExceptionHandlers()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            AppDomain.CurrentDomain.ProcessExit += (sender, args) =>
            {
                TryResetCustomerDisplay();
            };

            AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
            {
                var ex = args.ExceptionObject as Exception;
                string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "beko_hata.log");
                File.AppendAllText(logPath, DateTime.Now + " | UYGULAMA HATASI: "
                    + ex?.Message + Environment.NewLine
                    + ex?.StackTrace + Environment.NewLine);

                TryResetCustomerDisplay();
                MessageBox.Show("Kritik hata: " + ex?.Message, "HATA",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            Application.ThreadException += (sender, args) =>
            {
                string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "beko_hata.log");
                File.AppendAllText(logPath, DateTime.Now + " | THREAD HATASI: "
                    + args.Exception?.Message + Environment.NewLine
                    + args.Exception?.StackTrace + Environment.NewLine);

                TryResetCustomerDisplay();
                MessageBox.Show("Thread hatası: " + args.Exception?.Message, "UYARI",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };
        }

        private static void TryResetCustomerDisplay()
        {
            try
            {
                var svc = new RESISFRONT.CustomerDisplayService();
                svc.OturumSifirlaZorlaAsync(0).GetAwaiter().GetResult();
            }
            catch
            {
            }
        }
    }
}
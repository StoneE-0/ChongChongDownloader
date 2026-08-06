using System.Runtime.InteropServices;
using System.Text.Json;

using static CCDownloader.Win32API;

namespace CCDownloader{
    internal static class Program{
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(){
            using var mutex = new Mutex(true, @"Global\CCDownloader_SingleInstance", out bool isNew);

            if(!isNew){
                MessageBox.Show(
                    "程式已啟動",
                    "CCDownloader",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }
            if(Environment.OSVersion.Version.Major >= 6){
                SetProcessDPIAware();
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var error = false;
            AppConfig appConfig;
            using(var splash = new LaunchingForm()){
                error = splash.ShowDialog() != DialogResult.OK;
                appConfig = splash.appConfig;
            }
            if(error){
                return;
            }
            var mainWindow = new MainForm(appConfig);
            Application.Run(mainWindow);
        }
    }
}
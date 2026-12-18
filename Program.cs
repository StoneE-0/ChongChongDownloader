using static CCDownloader.Configuration.AppState;
using CCDownloader.Configuration;
using CCDownloader.Language;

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
                    "CCDownloader is already running",
                    "CCDownloader Already Running",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            Config = AppConfig.ReadFromFile(ConfigFile);
            LanguageManager.Initialize();

            Application.ApplicationExit += (s, e) => {
                Config.WriteToFile(ConfigFile);
            };

            MainForm mainForm;
            
            using(var splash = new LaunchingForm()) {
                if(splash.ShowDialog() != DialogResult.OK) {
                    return;
                }
            }
            mainForm = new MainForm();
            Application.Run(mainForm);
        }
    }
}
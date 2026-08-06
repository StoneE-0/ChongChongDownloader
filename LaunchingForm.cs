using System.Text;
using System.Text.Json;

using static CCDownloader.Options;
using static CCDownloader.Win32API;
using static CCDownloader.Helper.ChromeDriverUpdater;

namespace CCDownloader{
    public partial class LaunchingForm: Form{
        public LaunchingForm(){
            InitializeComponent();
        }

        internal AppConfig appConfig { get; private set; }

        async void Launching_Load(object sender, EventArgs e){
            this.MouseDown += new MouseEventHandler(
                (sender, e) => {
                    if(e.Button == MouseButtons.Left){
                        ReleaseCapture();
                        SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
                    }
                }
            );
            var process = new Progress<double>(
                value => {
                    LoadingProgressBar.Value = (int)value;
                }
            );
            var messages = new Progress<string>(
                value => {
                    Label_Progressing.Text = value;
                }
            );
            // Check Config File
            Label_Progressing.Text = "正在確認輸出路徑...";
            if(!File.Exists(ConfigFile)){
                appConfig = new AppConfig(){
                    OutputFolder = @".\output"
                };
                File.WriteAllText(
                    ConfigFile,
                    JsonSerializer.Serialize<AppConfig>(appConfig),
                    encoding
                );
            }else{
                appConfig = JsonSerializer.Deserialize<AppConfig>(
                    File.ReadAllText(ConfigFile, Encoding.UTF8)
                );
                if(!Directory.Exists(appConfig.OutputFolder)){
                    Directory.CreateDirectory(appConfig.OutputFolder);
                }
            }
            await Task.Delay(400);

            // Check ChromeDriver Update
            var updateDriverSuccess = await UpdateChromeDriver("./webdriver", process, messages);

            if(!updateDriverSuccess) {
                this.Close();
            }

            await Task.Delay(500);
            
            // Finishing Update
            Label_Progressing.Text = "正在啟動";
            await Task.Delay(500);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        void Label_Sign_Click(object sender, EventArgs e){
            MessageBox.Show(
                "Created by StoneE_0\n",
                "作者資訊"
            );
        }
    }
}

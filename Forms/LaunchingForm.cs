using System.Diagnostics;
using System.Text;
using System.Text.Json;

using static CCDownloader.Interop.NativeMethods;
using static CCDownloader.Configuration.AppState;
using static CCDownloader.Services.ChromeDriverUpdater;

using LM = CCDownloader.Language.LanguageManager;

namespace CCDownloader{
    public partial class LaunchingForm: Form{
        public LaunchingForm(){
            InitializeComponent();
            EnableDrag(this);
        }
        async void Launching_Load(object sender, EventArgs e){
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
            Label_Progressing.Text = LM.Get("LaunchingForm_CheckingOutputPath");
            if(!Directory.Exists(Config.OutputFolder)) {
                Directory.CreateDirectory(Config.OutputFolder);
            }
            await Task.Delay(400);

            // Check ChromeDriver Update
            var updateDriverSuccess = await UpdateChromeDriver("./webdriver", process, messages);

            if(!updateDriverSuccess) {
                await Task.Delay(1000);
                this.Close();
            }

            await Task.Delay(500);
            
            // Finishing Update
            Label_Progressing.Text = LM.Get("LaunchingForm_Starting");
            await Task.Delay(500);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        void Label_Sign_Click(object sender, EventArgs e){
            MessageBox.Show(
                "Created by StoneE_0\n",
                LM.Get("LaunchingForm_AuthorInformation")
            );
        }
    }
}
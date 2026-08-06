using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

using static CCDownloader.Win32API;

namespace CCDownloader{
    partial class SettingPage: Form {
        public SettingPage(AppConfig appConfig){
            InitializeComponent();
            this.originalConfig = appConfig;
            this.newConfig = appConfig.Clone();
        }
        readonly AppConfig originalConfig;
        AppConfig newConfig;

        void SettingPage_Load(object sender, EventArgs e){
            this.MouseDown += new MouseEventHandler(
                (sender, e) => {
                    if(e.Button == MouseButtons.Left){
                        ReleaseCapture();
                        SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
                    }
                }
            );
            OutputFolder.Text = newConfig.OutputFolder;
            MultiThreadOptions.SelectedIndex = newConfig.EnableMultiThread;

            MultiThreadOptions.Enabled = false;
        }

        void Cancel_Click(object sender, EventArgs e){
            DialogResult = DialogResult.Cancel;
            Close();
        }

        void OutputFolder_Click(object sender, EventArgs e){
            if(folderBrowserDialog.ShowDialog() == DialogResult.OK){
                newConfig.OutputFolder = folderBrowserDialog.SelectedPath;
                OutputFolder.Text = newConfig.OutputFolder;
            }
        }

        void MultiThreadOptions_SelectedIndexChanged(object sender, EventArgs e){
            newConfig.EnableMultiThread = MultiThreadOptions.SelectedIndex;
        }
        void SaveChange_Click(object sender, EventArgs e){
            originalConfig.CopyFrom(newConfig);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}

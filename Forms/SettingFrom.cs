using System;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

using CCDownloader.Forms;
using CCDownloader.Language;
using CCDownloader.Configuration;
using static CCDownloader.Interop.NativeMethods;
using static CCDownloader.Configuration.AppState;

using LM = CCDownloader.Language.LanguageManager;

namespace CCDownloader {
    partial class SettingFrom: BaseForm {
        public SettingFrom() {
            InitializeComponent();

            EnableDrag(this);

            Combobox_Language.DisplayMember = "DisplayName";
            Combobox_Language.ValueMember = "CultureName";

            Combobox_Language.DataSource = LM.SupportLang.Select(
                x => new {
                    DisplayName = x.Key,
                    CultureName = x.Value
                }
            ).ToList();
        }
        bool loaded = false;

        void OutputFolder_Click(object sender, EventArgs e) {
            if(folderBrowserDialog.ShowDialog() == DialogResult.OK) {
                Config.OutputFolder = folderBrowserDialog.SelectedPath;

                OutputFolder.Text = Config.OutputFolder;
            }
        }

        void Combobox_Language_SelectedIndexChanged(object sender, EventArgs e) {
            if(!loaded) {
                return;
            }
            if(Combobox_Language.SelectedValue is string language){
                Config.Language = language;
                LM.SetLanguage(language);
            } 
        }

        void Button_Close_Click(object sender, EventArgs e) {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        void SettingPage_Load(object sender, EventArgs e) {
            OutputFolder.Text = Config.OutputFolder;

            if(LM.SupportLang.ContainsValue(Config.Language)) {
                Combobox_Language.SelectedValue = Config.Language;
            } else {
                Combobox_Language.SelectedValue = LM.DefaultLanguage;
            }

            loaded = true;
        }
        public override void ApplyLanguage() {
            Label_OutputFolder.Text = LM.Get("SettingForm_OutputPath");
            Label_Language.Text = LM.Get("SettingForm_Language");
        }
    }
}
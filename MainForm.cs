using System.Diagnostics;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Text.Json;

using CCDownloader.Helpers;
using CCDownloader.Controls;
using static CCDownloader.Options;
using static CCDownloader.Win32API;

using static CCDownloader.Helper.ToolTipHelper;

namespace CCDownloader{
    partial class MainForm: Form {
        public MainForm(AppConfig appConfig) {
            InitializeComponent();
            this.appConfig = appConfig;
            this.OutputFolder = appConfig.OutputFolder;
            downloader = new Downloader(OutputFolder);

            downloader.StateChanged += (index, state) => {
                if(IsDisposed) {
                    return;
                }

                this.Invoke(
                    () => {
                        DataGridView_Scores.Rows[index].Cells["StateCol"].Value = state;
                    }
                );
            };


            downloader.ProgressChanged += value => {
                if(IsDisposed) {
                    return;
                }
                this.Invoke(
                    () => {
                        DLProgressBar.Value = value;
                    }
                );
            };
        }

        AppConfig appConfig;
        bool _isRunning = false;
        Downloader downloader;
        CancellationTokenSource cts;
        string OutputFolder;

        void Form1_Load(object sender, EventArgs e) {
            this.MouseDown += new MouseEventHandler(
                (sender, e) => {
                    if(e.Button == MouseButtons.Left) {
                        ReleaseCapture();
                        SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
                    }
                }
            );
            DataGridView_Scores.CellClick += new DataGridViewCellEventHandler(
                (s, e) => {
                    if(
                        e.RowIndex < 0 ||
                        e.RowIndex >= DataGridView_Scores.Rows.Count ||
                        DataGridView_Scores.Rows[e.RowIndex].IsNewRow
                    ) {
                        return;
                    }
                    if(DataGridView_Scores.Columns[e.ColumnIndex].Name == "DeleteCol") {
                        DataGridView_Scores.Rows.RemoveAt(e.RowIndex);
                    }
                }
            );

            AddToolTipEvent(Button_Minimize, TipBox, "程て", 40, 0);
            AddToolTipEvent(Button_Close, TipBox, "闽超", 40, 0);
            AddToolTipEvent(Button_Settings, TipBox, "砞﹚", 40, 0);
        }

        void ResetButton() {
            _isRunning = false;

            DataGridView_Scores.Enabled = true;
            Button_ClearList.Enabled = true;

            Button_Start.Text = "秨﹍更";
            Button_Start.ForeColor = Color.Black;
            Button_Start.Enabled = true;
        }
        async void Button_Start_Click(object sender, EventArgs e) {
            if(_isRunning) {
                cts?.Cancel();

                Button_Start.Enabled = false;
                return;
            }

            DLProgressBar.Value = 0;
            DataGridView_Scores.Enabled = false;
            Button_ClearList.Enabled = false;

            var scores = new List<(string, bool, bool)>();

            foreach(DataGridViewRow row in DataGridView_Scores.Rows) {
                if(row.IsNewRow) {
                    continue;
                }


                var scoreID = row.Cells[0].Value?.ToString();
                var staff = row.Cells[1].Value is bool b1 && b1;
                var numeric = row.Cells[2].Value is bool b2 && b2;

                if(string.IsNullOrWhiteSpace(scoreID)) {
                    continue;
                }

                row.Cells["StateCol"].Value = "单い";
                scores.Add((scoreID, staff, numeric));
            }


            if(scores.Count == 0) {
                ResetButton();
                return;
            }

            _isRunning = true;

            Button_Start.Text = "";
            Button_Start.ForeColor = Color.Red;

            try {
                Directory.CreateDirectory(OutputFolder);

                cts = new CancellationTokenSource();
                await downloader.StartAsync(scores, cts.Token);
            } catch(OperationCanceledException) {
                foreach(DataGridViewRow row in DataGridView_Scores.Rows) {
                    if(row.IsNewRow) {
                        continue;
                    }

                    var state = row.Cells["StateCol"].Value?.ToString();

                    if(state != "ЧΘ") {
                        row.Cells["StateCol"].Value = "";
                    }
                }
            } catch(Exception ex) {
                MessageBox.Show(ex.Message, "更岿粇");
            } finally {
                cts?.Dispose();
                cts = null;
                DLProgressBar.Value = 100;
                ResetButton();

                DataGridView_Scores.Enabled = true;
                Button_ClearList.Enabled = true;
            }
        }

        void Button_Close_Click(object sender, EventArgs e) {
            this.Close();
        }

        void Button_Minimize_Click(object sender, EventArgs e) {
            this.WindowState = FormWindowState.Minimized;
        }

        void Label_Sign_Click(object sender, EventArgs e) {
            MessageBox.Show(
                "Created by StoneE_0",
                "戈癟"
            );
        }

        void Button_Settings_Click(object sender, EventArgs e) {
            using var settingPage = new SettingPage(appConfig);
            settingPage.ShowDialog(this);
        }

        void Linklabel_Go_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            Process.Start(
                new ProcessStartInfo() {
                    FileName = "https://www.gangqinpu.com/",
                    UseShellExecute = true
                }
            );
        }
        void Button_OpenOutputDir_Click(object sender, EventArgs e) {
            Process.Start(
                new ProcessStartInfo() {
                    FileName = appConfig.OutputFolder,
                    UseShellExecute = true
                }
            );
        }
        void Button_ClearList_Click(object sender, EventArgs e) {
            DataGridView_Scores.Rows.Clear();
        }
        protected override void OnFormClosing(FormClosingEventArgs e) {
            cts?.Cancel();
            downloader?.Dispose();
            base.OnFormClosing(e);
        }
    }
}

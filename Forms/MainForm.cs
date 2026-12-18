using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

using CCDownloader.Core;
using CCDownloader.Forms;
using CCDownloader.Language;
using CCDownloader.Configuration;
using static CCDownloader.Configuration.AppState;
using static CCDownloader.Helper.ToolTipHelper;
using static CCDownloader.Interop.NativeMethods;

using LM = CCDownloader.Language.LanguageManager;

namespace CCDownloader{
    partial class MainForm: BaseForm {
        public MainForm() {
            InitializeComponent();
            EnableDrag(this);

            downloader = new Downloader(Config.OutputFolder);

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

            DataGridView_Scores.CellClick += (s, e) => {
                if(e.RowIndex < 0 || e.ColumnIndex < 0) {
                    return;
                }

                if(e.ColumnIndex == 0) {
                    DataGridView_Scores.BeginEdit(true);
                    return;
                }

                if(
                    e.RowIndex >= DataGridView_Scores.Rows.Count ||
                    DataGridView_Scores.Rows[e.RowIndex].IsNewRow
                ) {
                    return;
                }

                if(DataGridView_Scores.Columns[e.ColumnIndex].Name == "RemoveCol") {
                    DataGridView_Scores.Rows.RemoveAt(e.RowIndex);
                }
            };

            AddToolTipEvent(Button_Close, TipBox, () => LM.Get("MainForm_Close"), 40, 0);
            AddToolTipEvent(Button_Minimize, TipBox, () => LM.Get("MainForm_Minimize"), 40, 0);
            AddToolTipEvent(Button_Settings, TipBox, () => LM.Get("MainForm_Settings"), 40, 0);
        }

        readonly Downloader downloader;

        bool _isRunning = false;
        CancellationTokenSource cts;
        void Form1_Load(object sender, EventArgs e) {
            DataGridView_Scores.DefaultCellStyle.SelectionBackColor = DataGridView_Scores.DefaultCellStyle.BackColor;
            DataGridView_Scores.DefaultCellStyle.SelectionForeColor = DataGridView_Scores.DefaultCellStyle.ForeColor;
            
            DataGridView_Scores.CurrentCellDirtyStateChanged += (s, e) => {
                if(DataGridView_Scores.IsCurrentCellDirty) {
                    DataGridView_Scores.CommitEdit(
                        DataGridViewDataErrorContexts.Commit
                    );
                }
            };
            DataGridView_Scores.CellValueChanged += (s, e) => {
                if(e.RowIndex < 0 || e.ColumnIndex < 0){
                    return;
                }
                DataGridView_Scores.InvalidateCell(e.ColumnIndex, e.RowIndex);
            };
            var buttonCol = DataGridView_Scores.Columns["RemoveCol"] as DataGridViewButtonColumn;
            buttonCol.Text = LM.Get("MainForm_Remove");
            buttonCol.UseColumnTextForButtonValue = true;
            buttonCol.FlatStyle = FlatStyle.Flat;
            buttonCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            buttonCol.DefaultCellStyle.ForeColor = Color.FromArgb(220, 38, 38);
            buttonCol.DefaultCellStyle.BackColor = Color.White;
            buttonCol.DefaultCellStyle.SelectionForeColor = Color.FromArgb(220, 38, 38);
            buttonCol.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255);

            DataGridView_Scores.CellPainting += DataGridView_Scores_CellPainting;
        }
        void ResetButton() {
            _isRunning = false;

            DataGridView_Scores.Enabled = true;
            Button_ClearList.Enabled = true;

            Button_Start.Text = LM.Get("MainForm_StartDownload");
            Button_Start.ForeColor = Color.Black;
            Button_Start.Enabled = true;
        }
        void DataGridView_Scores_CellPainting(object sender, DataGridViewCellPaintingEventArgs e) {
            if(e.RowIndex < 0 || e.ColumnIndex < 0) {
                return;
            }

            switch(DataGridView_Scores.Columns[e.ColumnIndex].Name) {
                case "RemoveCol":
                    e.PaintBackground(e.CellBounds, true);

                    TextRenderer.DrawText(
                        e.Graphics,
                        LM.Get("MainForm_Remove"),
                        new Font("Microsoft JhengHei", 9),
                        e.CellBounds,
                        Color.FromArgb(220, 38, 38),
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                    );

                    e.Handled = true;
                    break;
                case "DLStaffCol":
                case "DLNumericCol":
                    e.PaintBackground(e.CellBounds, true);

                    var isChecked = e.Value is bool value && value;

                    var size = (int)Math.Max(1, Math.Min(e.CellBounds.Width, e.CellBounds.Height) * 0.55);

                    var rect = new Rectangle(
                        e.CellBounds.X + (e.CellBounds.Width - size) / 2,
                        e.CellBounds.Y + (e.CellBounds.Height - size) / 2,
                        size,
                        size
                    );

                    var color = isChecked ? Color.FromArgb(37, 99, 235) : Color.FromArgb(203, 213, 225);

                    using(var brush = new SolidBrush(isChecked ? color : Color.White)) {
                        e.Graphics.FillRectangle(brush, rect);
                    }

                    using(var pen = new Pen(color, 1.5f)) {
                        e.Graphics.DrawRectangle(pen, rect);
                    }

                    if(isChecked) {
                        using var pen = new Pen(Color.White, 2f);

                        e.Graphics.DrawLines(
                            pen, 
                            new Point[] {
                                new Point(rect.Left + 4, rect.Top + 8),
                                new Point(rect.Left + 7, rect.Top + 11),
                                new Point(rect.Left + 13, rect.Top + 5)
                            }
                        );
                    }

                    e.Handled = true;

                    break;
            }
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

                row.Cells["StateCol"].Value = LM.Get("MainForm_Waiting");
                scores.Add((scoreID, staff, numeric));
            }


            if(scores.Count == 0) {
                ResetButton();
                return;
            }

            _isRunning = true;

            Button_Start.Text = LM.Get("MainForm_Cancel");
            Button_Start.ForeColor = Color.Red;

            try {
                Directory.CreateDirectory(Config.OutputFolder);

                cts = new CancellationTokenSource();
                await downloader.StartAsync(scores, cts.Token);
            } catch(OperationCanceledException) {
                foreach(DataGridViewRow row in DataGridView_Scores.Rows) {
                    if(row.IsNewRow) {
                        continue;
                    }

                    var state = row.Cells["StateCol"].Value?.ToString();

                    if(state != LM.Get("MainForm_Completed")) {
                        row.Cells["StateCol"].Value = LM.Get("MainForm_Canceled");
                    }
                }
            } catch(Exception ex) {
                MessageBox.Show(ex.Message, LM.Get("MainForm_DownloadFailed"));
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

        void Button_Settings_Click(object sender, EventArgs e) {
            var settingPage = new SettingFrom();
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
                    FileName = Config.OutputFolder,
                    UseShellExecute = true
                }
            );
        }
        void Button_ClearList_Click(object sender, EventArgs e) {
            DataGridView_Scores.Rows.Clear();
        }
        public override void ApplyLanguage() {
            Button_ClearList.Text = LM.Get("MainForm_ClearList");
            Button_OpenOutputDir.Text = LM.Get("MainForm_OpenOutputDirectory");
            Button_Start.Text = LM.Get(_isRunning ? "MainForm_Cancel" : "MainForm_StartDownload");

            DataGridView_Scores.Columns["ScoreCol"].HeaderText = LM.Get("MainForm_ScoreID_URL");
            DataGridView_Scores.Columns["DLStaffCol"].HeaderText = LM.Get("MainForm_Staff");
            DataGridView_Scores.Columns["DLNumericCol"].HeaderText = LM.Get("MainForm_Numeric");
            DataGridView_Scores.Columns["RemoveCol"].HeaderText = LM.Get("MainForm_Operation");
            DataGridView_Scores.Columns["StateCol"].HeaderText = LM.Get("MainForm_State");

            DataGridView_Scores.Invalidate();
        }
        protected override void OnFormClosing(FormClosingEventArgs e) {
            cts?.Cancel();
            downloader?.Dispose();
            base.OnFormClosing(e);
        }
    }
}

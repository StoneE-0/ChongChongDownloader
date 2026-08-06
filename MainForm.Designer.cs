using CCDownloader.Controls;

namespace CCDownloader
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            DataGridView_Scores = new DataGridView();
            ScoreIDCol = new DataGridViewTextBoxColumn();
            DLStaffCol = new DataGridViewCheckBoxColumn();
            DLNumericCol = new DataGridViewCheckBoxColumn();
            DeleteCol = new DataGridViewButtonColumn();
            StateCol = new DataGridViewTextBoxColumn();
            Button_Start = new Button();
            DLProgressBar = new CustomProgressBar();
            Button_Close = new Button();
            Button_Minimize = new Button();
            TipBox = new ToolTip(components);
            Button_Settings = new Button();
            Label_WinNameDisplay = new Label();
            SelectFolderDialog = new FolderBrowserDialog();
            Linklabel_Go = new LinkLabel();
            Button_OpenOutputDir = new Button();
            Button_ClearList = new Button();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Scores).BeginInit();
            this.SuspendLayout();
            // 
            // DataGridView_Scores
            // 
            DataGridView_Scores.BackgroundColor = Color.White;
            DataGridView_Scores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridView_Scores.Columns.AddRange(new DataGridViewColumn[] { ScoreIDCol, DLStaffCol, DLNumericCol, DeleteCol, StateCol });
            DataGridView_Scores.EditMode = DataGridViewEditMode.EditOnKeystroke;
            DataGridView_Scores.Location = new Point(12, 57);
            DataGridView_Scores.MultiSelect = false;
            DataGridView_Scores.Name = "DataGridView_Scores";
            DataGridView_Scores.RowHeadersWidth = 30;
            DataGridView_Scores.Size = new Size(626, 450);
            DataGridView_Scores.TabIndex = 0;
            // 
            // ScoreIDCol
            // 
            ScoreIDCol.HeaderText = "樂譜ID";
            ScoreIDCol.MinimumWidth = 233;
            ScoreIDCol.Name = "ScoreIDCol";
            ScoreIDCol.SortMode = DataGridViewColumnSortMode.Programmatic;
            ScoreIDCol.ToolTipText = "樂譜ID";
            ScoreIDCol.Width = 233;
            // 
            // DLStaffCol
            // 
            DLStaffCol.HeaderText = "五線譜";
            DLStaffCol.MinimumWidth = 80;
            DLStaffCol.Name = "DLStaffCol";
            DLStaffCol.Resizable = DataGridViewTriState.False;
            DLStaffCol.ToolTipText = "下載五線譜";
            DLStaffCol.Width = 80;
            // 
            // DLNumericCol
            // 
            DLNumericCol.HeaderText = "簡譜";
            DLNumericCol.MinimumWidth = 70;
            DLNumericCol.Name = "DLNumericCol";
            DLNumericCol.Resizable = DataGridViewTriState.False;
            DLNumericCol.ToolTipText = "下載簡譜";
            DLNumericCol.Width = 70;
            // 
            // DeleteCol
            // 
            DeleteCol.HeaderText = "刪除";
            DeleteCol.MinimumWidth = 70;
            DeleteCol.Name = "DeleteCol";
            DeleteCol.ReadOnly = true;
            DeleteCol.Resizable = DataGridViewTriState.False;
            DeleteCol.Text = "刪除";
            DeleteCol.Width = 70;
            // 
            // StateCol
            // 
            StateCol.HeaderText = "狀態";
            StateCol.MinimumWidth = 6;
            StateCol.Name = "StateCol";
            StateCol.ReadOnly = true;
            StateCol.Width = 140;
            // 
            // Button_Start
            // 
            Button_Start.Font = new Font("Microsoft JhengHei UI", 10F);
            Button_Start.Location = new Point(648, 472);
            Button_Start.Name = "Button_Start";
            Button_Start.Size = new Size(122, 35);
            Button_Start.TabIndex = 1;
            Button_Start.Text = "開始下載";
            Button_Start.UseVisualStyleBackColor = true;
            Button_Start.Click += this.Button_Start_Click;
            // 
            // DLProgressBar
            // 
            DLProgressBar.EmptyColor = Color.LightGray;
            DLProgressBar.FontColor = Color.White;
            DLProgressBar.FontSize = 9F;
            DLProgressBar.FullColorLeft = Color.FromArgb(46, 199, 255);
            DLProgressBar.FullColorRight = Color.FromArgb(221, 185, 215);
            DLProgressBar.Location = new Point(12, 513);
            DLProgressBar.Name = "DLProgressBar";
            DLProgressBar.Size = new Size(626, 35);
            DLProgressBar.Style = ProgressBarStyle.Continuous;
            DLProgressBar.TabIndex = 2;
            DLProgressBar.UseGradient = true;
            // 
            // Button_Close
            // 
            Button_Close.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Button_Close.BackgroundImage = Properties.Resources.cross;
            Button_Close.BackgroundImageLayout = ImageLayout.Zoom;
            Button_Close.Location = new Point(828, 9);
            Button_Close.Name = "Button_Close";
            Button_Close.Size = new Size(35, 35);
            Button_Close.TabIndex = 4;
            Button_Close.UseVisualStyleBackColor = true;
            Button_Close.Click += this.Button_Close_Click;
            // 
            // Button_Minimize
            // 
            Button_Minimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Button_Minimize.BackgroundImage = Properties.Resources.dash;
            Button_Minimize.BackgroundImageLayout = ImageLayout.Zoom;
            Button_Minimize.Location = new Point(787, 9);
            Button_Minimize.Name = "Button_Minimize";
            Button_Minimize.Size = new Size(35, 35);
            Button_Minimize.TabIndex = 5;
            Button_Minimize.UseVisualStyleBackColor = true;
            Button_Minimize.Click += this.Button_Minimize_Click;
            // 
            // TipBox
            // 
            TipBox.ForeColor = Color.Black;
            // 
            // Button_Settings
            // 
            Button_Settings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Button_Settings.BackgroundImage = Properties.Resources.settings;
            Button_Settings.BackgroundImageLayout = ImageLayout.Zoom;
            Button_Settings.Location = new Point(746, 9);
            Button_Settings.Name = "Button_Settings";
            Button_Settings.Size = new Size(35, 35);
            Button_Settings.TabIndex = 7;
            Button_Settings.UseVisualStyleBackColor = true;
            Button_Settings.Click += this.Button_Settings_Click;
            // 
            // Label_WinNameDisplay
            // 
            Label_WinNameDisplay.AutoSize = true;
            Label_WinNameDisplay.Location = new Point(12, 9);
            Label_WinNameDisplay.Name = "Label_WinNameDisplay";
            Label_WinNameDisplay.Size = new Size(115, 19);
            Label_WinNameDisplay.TabIndex = 8;
            Label_WinNameDisplay.Text = "CCDownloader";
            // 
            // Linklabel_Go
            // 
            Linklabel_Go.AutoSize = true;
            Linklabel_Go.Location = new Point(648, 513);
            Linklabel_Go.Name = "Linklabel_Go";
            Linklabel_Go.Size = new Size(215, 19);
            Linklabel_Go.TabIndex = 12;
            Linklabel_Go.TabStop = true;
            Linklabel_Go.Text = "https://www.gangqinpu.com/";
            Linklabel_Go.LinkClicked += this.Linklabel_Go_LinkClicked;
            // 
            // Button_OpenOutputDir
            // 
            Button_OpenOutputDir.BackgroundImageLayout = ImageLayout.Zoom;
            Button_OpenOutputDir.Font = new Font("Microsoft JhengHei UI", 10F);
            Button_OpenOutputDir.Location = new Point(648, 431);
            Button_OpenOutputDir.Name = "Button_OpenOutputDir";
            Button_OpenOutputDir.Size = new Size(122, 35);
            Button_OpenOutputDir.TabIndex = 13;
            Button_OpenOutputDir.Text = "開啟輸出目錄";
            Button_OpenOutputDir.UseVisualStyleBackColor = true;
            Button_OpenOutputDir.Click += this.Button_OpenOutputDir_Click;
            // 
            // Button_ClearList
            // 
            Button_ClearList.Font = new Font("Microsoft JhengHei UI", 10F);
            Button_ClearList.Location = new Point(648, 390);
            Button_ClearList.Name = "Button_ClearList";
            Button_ClearList.Size = new Size(122, 35);
            Button_ClearList.TabIndex = 14;
            Button_ClearList.Text = "清除清單";
            Button_ClearList.UseVisualStyleBackColor = true;
            Button_ClearList.Click += this.Button_ClearList_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(875, 555);
            Controls.Add(Button_ClearList);
            Controls.Add(Button_OpenOutputDir);
            Controls.Add(Linklabel_Go);
            Controls.Add(Label_WinNameDisplay);
            Controls.Add(Button_Settings);
            Controls.Add(Button_Minimize);
            Controls.Add(Button_Close);
            Controls.Add(DLProgressBar);
            Controls.Add(Button_Start);
            Controls.Add(DataGridView_Scores);
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(875, 555);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CCDownloader";
            Load += this.Form1_Load;
            ((System.ComponentModel.ISupportInitialize)DataGridView_Scores).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DataGridView DataGridView_Scores;
        private Button Button_Start;
        private CustomProgressBar DLProgressBar;
        private Button Button_Close;
        private Button Button_Minimize;
        private ToolTip TipBox;
        private Button Button_Settings;
        private Label Label_WinNameDisplay;
        private FolderBrowserDialog SelectFolderDialog;
        private LinkLabel Linklabel_Go;
        private Button Button_OpenOutputDir;
        private DataGridViewTextBoxColumn ScoreIDCol;
        private DataGridViewCheckBoxColumn DLStaffCol;
        private DataGridViewCheckBoxColumn DLNumericCol;
        private DataGridViewButtonColumn DeleteCol;
        private DataGridViewTextBoxColumn StateCol;
        private Button Button_ClearList;
    }
}

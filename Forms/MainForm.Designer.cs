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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            DataGridView_Scores = new DataGridView();
            Button_Start = new RoundedButton();
            DLProgressBar = new CustomProgressBar();
            TipBox = new ToolTip(components);
            Label_WinNameDisplay = new Label();
            SelectFolderDialog = new FolderBrowserDialog();
            Linklabel_Go = new LinkLabel();
            Button_OpenOutputDir = new RoundedButton();
            Button_ClearList = new RoundedButton();
            panel1 = new Panel();
            Button_Close = new RoundedButton();
            Button_Settings = new RoundedButton();
            Button_Minimize = new RoundedButton();
            ScoreCol = new DataGridViewTextBoxColumn();
            DLStaffCol = new DataGridViewCheckBoxColumn();
            DLNumericCol = new DataGridViewCheckBoxColumn();
            RemoveCol = new DataGridViewButtonColumn();
            StateCol = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Scores).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // DataGridView_Scores
            // 
            DataGridView_Scores.AllowUserToResizeColumns = false;
            DataGridView_Scores.AllowUserToResizeRows = false;
            DataGridView_Scores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DataGridView_Scores.BackgroundColor = Color.White;
            DataGridView_Scores.BorderStyle = BorderStyle.None;
            DataGridView_Scores.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Microsoft JhengHei UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            DataGridView_Scores.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            DataGridView_Scores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridView_Scores.Columns.AddRange(new DataGridViewColumn[] { ScoreCol, DLStaffCol, DLNumericCol, RemoveCol, StateCol });
            DataGridView_Scores.EditMode = DataGridViewEditMode.EditOnKeystroke;
            DataGridView_Scores.Location = new Point(10, 46);
            DataGridView_Scores.Margin = new Padding(2);
            DataGridView_Scores.MultiSelect = false;
            DataGridView_Scores.Name = "DataGridView_Scores";
            DataGridView_Scores.RowHeadersVisible = false;
            DataGridView_Scores.RowHeadersWidth = 30;
            DataGridView_Scores.ScrollBars = ScrollBars.Vertical;
            DataGridView_Scores.SelectionMode = DataGridViewSelectionMode.CellSelect;
            DataGridView_Scores.ShowCellToolTips = false;
            DataGridView_Scores.Size = new Size(501, 360);
            DataGridView_Scores.TabIndex = 0;
            DataGridView_Scores.TabStop = false;
            // 
            // Button_Start
            // 
            Button_Start.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Button_Start.BackColor = Color.Transparent;
            Button_Start.FlatStyle = FlatStyle.Flat;
            Button_Start.Font = new Font("Microsoft JhengHei UI", 10F);
            Button_Start.HoverColor = Color.FromArgb(96, 160, 160, 160);
            Button_Start.Location = new Point(518, 378);
            Button_Start.Margin = new Padding(2);
            Button_Start.Name = "Button_Start";
            Button_Start.Radius = 12;
            Button_Start.Size = new Size(172, 28);
            Button_Start.TabIndex = 1;
            Button_Start.TabStop = false;
            Button_Start.Text = "Start Download";
            Button_Start.UseVisualStyleBackColor = true;
            Button_Start.Click += Button_Start_Click;
            // 
            // DLProgressBar
            // 
            DLProgressBar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            DLProgressBar.EmptyColor = Color.LightGray;
            DLProgressBar.FontColor = Color.White;
            DLProgressBar.FontSize = 9F;
            DLProgressBar.FullColorLeft = Color.FromArgb(46, 199, 255);
            DLProgressBar.FullColorRight = Color.FromArgb(221, 185, 215);
            DLProgressBar.Location = new Point(10, 410);
            DLProgressBar.Margin = new Padding(2);
            DLProgressBar.Name = "DLProgressBar";
            DLProgressBar.Size = new Size(501, 28);
            DLProgressBar.Style = ProgressBarStyle.Continuous;
            DLProgressBar.TabIndex = 2;
            DLProgressBar.UseGradient = true;
            // 
            // TipBox
            // 
            TipBox.ForeColor = Color.Black;
            // 
            // Label_WinNameDisplay
            // 
            Label_WinNameDisplay.AutoSize = true;
            Label_WinNameDisplay.Location = new Point(10, 7);
            Label_WinNameDisplay.Margin = new Padding(2, 0, 2, 0);
            Label_WinNameDisplay.Name = "Label_WinNameDisplay";
            Label_WinNameDisplay.Size = new Size(93, 15);
            Label_WinNameDisplay.TabIndex = 8;
            Label_WinNameDisplay.Text = "CCDownloader";
            // 
            // Linklabel_Go
            // 
            Linklabel_Go.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Linklabel_Go.AutoSize = true;
            Linklabel_Go.Location = new Point(518, 410);
            Linklabel_Go.Margin = new Padding(2, 0, 2, 0);
            Linklabel_Go.Name = "Linklabel_Go";
            Linklabel_Go.Size = new Size(174, 15);
            Linklabel_Go.TabIndex = 12;
            Linklabel_Go.TabStop = true;
            Linklabel_Go.Text = "https://www.gangqinpu.com/";
            Linklabel_Go.LinkClicked += Linklabel_Go_LinkClicked;
            // 
            // Button_OpenOutputDir
            // 
            Button_OpenOutputDir.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Button_OpenOutputDir.BackColor = Color.Transparent;
            Button_OpenOutputDir.BackgroundImageLayout = ImageLayout.Zoom;
            Button_OpenOutputDir.FlatStyle = FlatStyle.Flat;
            Button_OpenOutputDir.Font = new Font("Microsoft JhengHei UI", 10F);
            Button_OpenOutputDir.HoverColor = Color.FromArgb(96, 160, 160, 160);
            Button_OpenOutputDir.Location = new Point(518, 345);
            Button_OpenOutputDir.Margin = new Padding(2);
            Button_OpenOutputDir.Name = "Button_OpenOutputDir";
            Button_OpenOutputDir.Radius = 12;
            Button_OpenOutputDir.Size = new Size(172, 28);
            Button_OpenOutputDir.TabIndex = 13;
            Button_OpenOutputDir.TabStop = false;
            Button_OpenOutputDir.Text = "Open Output Directory";
            Button_OpenOutputDir.UseVisualStyleBackColor = true;
            Button_OpenOutputDir.Click += Button_OpenOutputDir_Click;
            // 
            // Button_ClearList
            // 
            Button_ClearList.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Button_ClearList.BackColor = Color.Transparent;
            Button_ClearList.FlatStyle = FlatStyle.Flat;
            Button_ClearList.Font = new Font("Microsoft JhengHei UI", 10F);
            Button_ClearList.HoverColor = Color.FromArgb(96, 160, 160, 160);
            Button_ClearList.Location = new Point(518, 312);
            Button_ClearList.Margin = new Padding(2);
            Button_ClearList.Name = "Button_ClearList";
            Button_ClearList.Radius = 12;
            Button_ClearList.Size = new Size(172, 28);
            Button_ClearList.TabIndex = 14;
            Button_ClearList.TabStop = false;
            Button_ClearList.Text = "Clear List";
            Button_ClearList.UseVisualStyleBackColor = true;
            Button_ClearList.Click += Button_ClearList_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(Button_Close);
            panel1.Controls.Add(Button_Settings);
            panel1.Controls.Add(Button_Minimize);
            panel1.Location = new Point(597, 10);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(94, 32);
            panel1.TabIndex = 18;
            // 
            // Button_Close
            // 
            Button_Close.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            Button_Close.BackColor = Color.Transparent;
            Button_Close.BackgroundImage = Properties.Resources.cross;
            Button_Close.BackgroundImageLayout = ImageLayout.Stretch;
            Button_Close.FlatAppearance.BorderSize = 0;
            Button_Close.FlatStyle = FlatStyle.Flat;
            Button_Close.HoverColor = Color.FromArgb(96, 160, 160, 160);
            Button_Close.Location = new Point(67, 4);
            Button_Close.Margin = new Padding(2);
            Button_Close.Name = "Button_Close";
            Button_Close.Padding = new Padding(4);
            Button_Close.Radius = 8;
            Button_Close.Size = new Size(24, 24);
            Button_Close.TabIndex = 15;
            Button_Close.TabStop = false;
            Button_Close.UseVisualStyleBackColor = false;
            Button_Close.Click += Button_Close_Click;
            // 
            // Button_Settings
            // 
            Button_Settings.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            Button_Settings.BackColor = Color.Transparent;
            Button_Settings.BackgroundImage = Properties.Resources.setting;
            Button_Settings.BackgroundImageLayout = ImageLayout.Stretch;
            Button_Settings.FlatAppearance.BorderSize = 0;
            Button_Settings.FlatStyle = FlatStyle.Flat;
            Button_Settings.HoverColor = Color.FromArgb(96, 160, 160, 160);
            Button_Settings.Location = new Point(3, 4);
            Button_Settings.Margin = new Padding(2);
            Button_Settings.Name = "Button_Settings";
            Button_Settings.Padding = new Padding(4);
            Button_Settings.Radius = 8;
            Button_Settings.Size = new Size(24, 24);
            Button_Settings.TabIndex = 17;
            Button_Settings.TabStop = false;
            Button_Settings.UseVisualStyleBackColor = false;
            Button_Settings.Click += Button_Settings_Click;
            // 
            // Button_Minimize
            // 
            Button_Minimize.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            Button_Minimize.BackColor = Color.Transparent;
            Button_Minimize.BackgroundImage = Properties.Resources.dash;
            Button_Minimize.BackgroundImageLayout = ImageLayout.Stretch;
            Button_Minimize.FlatAppearance.BorderSize = 0;
            Button_Minimize.FlatStyle = FlatStyle.Flat;
            Button_Minimize.HoverColor = Color.FromArgb(96, 160, 160, 160);
            Button_Minimize.Location = new Point(35, 4);
            Button_Minimize.Margin = new Padding(2);
            Button_Minimize.Name = "Button_Minimize";
            Button_Minimize.Padding = new Padding(4);
            Button_Minimize.Radius = 8;
            Button_Minimize.Size = new Size(24, 24);
            Button_Minimize.TabIndex = 16;
            Button_Minimize.TabStop = false;
            Button_Minimize.UseVisualStyleBackColor = false;
            Button_Minimize.Click += Button_Minimize_Click;
            // 
            // ScoreCol
            // 
            ScoreCol.FillWeight = 45F;
            ScoreCol.HeaderText = "Score ID / URL";
            ScoreCol.MinimumWidth = 20;
            ScoreCol.Name = "ScoreCol";
            ScoreCol.SortMode = DataGridViewColumnSortMode.NotSortable;
            ScoreCol.ToolTipText = "Score ID / URL";
            // 
            // DLStaffCol
            // 
            DLStaffCol.FillWeight = 12F;
            DLStaffCol.HeaderText = "Staff";
            DLStaffCol.MinimumWidth = 20;
            DLStaffCol.Name = "DLStaffCol";
            DLStaffCol.Resizable = DataGridViewTriState.False;
            DLStaffCol.ToolTipText = "Download Staff Score";
            // 
            // DLNumericCol
            // 
            DLNumericCol.FillWeight = 12F;
            DLNumericCol.HeaderText = "Numeric";
            DLNumericCol.MinimumWidth = 20;
            DLNumericCol.Name = "DLNumericCol";
            DLNumericCol.Resizable = DataGridViewTriState.False;
            DLNumericCol.ToolTipText = "Download Numeric Score";
            // 
            // RemoveCol
            // 
            RemoveCol.FillWeight = 15F;
            RemoveCol.HeaderText = "Operation";
            RemoveCol.MinimumWidth = 20;
            RemoveCol.Name = "RemoveCol";
            RemoveCol.ReadOnly = true;
            RemoveCol.Resizable = DataGridViewTriState.False;
            RemoveCol.Text = "";
            RemoveCol.ToolTipText = "Operation";
            // 
            // StateCol
            // 
            StateCol.FillWeight = 20F;
            StateCol.HeaderText = "State";
            StateCol.MinimumWidth = 20;
            StateCol.Name = "StateCol";
            StateCol.ReadOnly = true;
            StateCol.SortMode = DataGridViewColumnSortMode.NotSortable;
            StateCol.ToolTipText = "State";
            // 
            // MainForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            ClientSize = new Size(700, 444);
            Controls.Add(panel1);
            Controls.Add(Button_ClearList);
            Controls.Add(Button_OpenOutputDir);
            Controls.Add(Linklabel_Go);
            Controls.Add(Label_WinNameDisplay);
            Controls.Add(DLProgressBar);
            Controls.Add(Button_Start);
            Controls.Add(DataGridView_Scores);
            DoubleBuffered = true;
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2);
            MinimumSize = new Size(700, 444);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CCDownloader";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)DataGridView_Scores).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView DataGridView_Scores;
        private CustomProgressBar DLProgressBar;
        private ToolTip TipBox;
        private Label Label_WinNameDisplay;
        private FolderBrowserDialog SelectFolderDialog;
        private LinkLabel Linklabel_Go;
        private RoundedButton Button_Start;
        private RoundedButton Button_OpenOutputDir;
        private RoundedButton Button_ClearList;
        private Panel panel1;
        private RoundedButton Button_Close;
        private RoundedButton Button_Settings;
        private RoundedButton Button_Minimize;
        private DataGridViewTextBoxColumn ScoreCol;
        private DataGridViewCheckBoxColumn DLStaffCol;
        private DataGridViewCheckBoxColumn DLNumericCol;
        private DataGridViewButtonColumn RemoveCol;
        private DataGridViewTextBoxColumn StateCol;
    }
}

namespace CCDownloader {
    partial class SettingPage {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if(disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            OutputFolder = new TextBox();
            Label_OutputFolder = new Label();
            Label_EnableMultiThread = new Label();
            MultiThreadOptions = new ComboBox();
            Label_WinNameDisplay = new Label();
            Cancel = new Button();
            SaveChange = new Button();
            folderBrowserDialog = new FolderBrowserDialog();
            this.SuspendLayout();
            // 
            // OutputFolder
            // 
            OutputFolder.BackColor = Color.White;
            OutputFolder.ForeColor = Color.Black;
            OutputFolder.Location = new Point(131, 44);
            OutputFolder.Name = "OutputFolder";
            OutputFolder.ReadOnly = true;
            OutputFolder.Size = new Size(369, 27);
            OutputFolder.TabIndex = 0;
            OutputFolder.Click += this.OutputFolder_Click;
            // 
            // Label_OutputFolder
            // 
            Label_OutputFolder.AutoSize = true;
            Label_OutputFolder.Font = new Font("Microsoft JhengHei UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 136);
            Label_OutputFolder.Location = new Point(12, 45);
            Label_OutputFolder.Name = "Label_OutputFolder";
            Label_OutputFolder.Size = new Size(78, 22);
            Label_OutputFolder.TabIndex = 1;
            Label_OutputFolder.Text = "輸出路徑";
            // 
            // Label_EnableMultiThread
            // 
            Label_EnableMultiThread.AutoSize = true;
            Label_EnableMultiThread.Font = new Font("Microsoft JhengHei UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 136);
            Label_EnableMultiThread.Location = new Point(12, 91);
            Label_EnableMultiThread.Name = "Label_EnableMultiThread";
            Label_EnableMultiThread.Size = new Size(95, 22);
            Label_EnableMultiThread.TabIndex = 2;
            Label_EnableMultiThread.Text = "啟用多線程";
            // 
            // MultiThreadOptions
            // 
            MultiThreadOptions.FormattingEnabled = true;
            MultiThreadOptions.Items.AddRange(new object[] { "關", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" });
            MultiThreadOptions.Location = new Point(131, 86);
            MultiThreadOptions.Name = "MultiThreadOptions";
            MultiThreadOptions.Size = new Size(99, 27);
            MultiThreadOptions.TabIndex = 3;
            MultiThreadOptions.SelectedIndexChanged += this.MultiThreadOptions_SelectedIndexChanged;
            // 
            // Label_WinNameDisplay
            // 
            Label_WinNameDisplay.AutoSize = true;
            Label_WinNameDisplay.Location = new Point(12, 9);
            Label_WinNameDisplay.Name = "Label_WinNameDisplay";
            Label_WinNameDisplay.Size = new Size(178, 19);
            Label_WinNameDisplay.TabIndex = 9;
            Label_WinNameDisplay.Text = "CCDownloader-Settings";
            // 
            // Cancel
            // 
            Cancel.Font = new Font("Microsoft JhengHei UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 136);
            Cancel.Location = new Point(330, 405);
            Cancel.Name = "Cancel";
            Cancel.Size = new Size(82, 33);
            Cancel.TabIndex = 10;
            Cancel.Text = "取消";
            Cancel.UseVisualStyleBackColor = true;
            Cancel.Click += this.Cancel_Click;
            // 
            // SaveChange
            // 
            SaveChange.Font = new Font("Microsoft JhengHei UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 136);
            SaveChange.Location = new Point(418, 405);
            SaveChange.Name = "SaveChange";
            SaveChange.Size = new Size(82, 33);
            SaveChange.TabIndex = 11;
            SaveChange.Text = "儲存";
            SaveChange.UseVisualStyleBackColor = true;
            SaveChange.Click += this.SaveChange_Click;
            // 
            // SettingPage
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(512, 450);
            Controls.Add(SaveChange);
            Controls.Add(Cancel);
            Controls.Add(Label_WinNameDisplay);
            Controls.Add(MultiThreadOptions);
            Controls.Add(Label_EnableMultiThread);
            Controls.Add(Label_OutputFolder);
            Controls.Add(OutputFolder);
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.None;
            MaximumSize = new Size(512, 450);
            MinimumSize = new Size(512, 450);
            Name = "SettingPage";
            Text = "SettingPage";
            Load += this.SettingPage_Load;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private TextBox OutputFolder;
        private Label Label_OutputFolder;
        private Label Label_EnableMultiThread;
        private ComboBox MultiThreadOptions;
        private Label Label_WinNameDisplay;
        private Button Cancel;
        private Button SaveChange;
        private FolderBrowserDialog folderBrowserDialog;
    }
}
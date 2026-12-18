namespace CCDownloader {
    partial class SettingFrom {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingFrom));
            OutputFolder = new TextBox();
            Label_OutputFolder = new Label();
            Label_WinNameDisplay = new Label();
            folderBrowserDialog = new FolderBrowserDialog();
            Label_Language = new Label();
            Combobox_Language = new ComboBox();
            Button_Close = new Controls.RoundedButton();
            SuspendLayout();
            // 
            // OutputFolder
            // 
            OutputFolder.BackColor = Color.White;
            OutputFolder.ForeColor = Color.Black;
            OutputFolder.Location = new Point(105, 35);
            OutputFolder.Margin = new Padding(2, 2, 2, 2);
            OutputFolder.Name = "OutputFolder";
            OutputFolder.ReadOnly = true;
            OutputFolder.Size = new Size(296, 23);
            OutputFolder.TabIndex = 0;
            OutputFolder.Click += OutputFolder_Click;
            // 
            // Label_OutputFolder
            // 
            Label_OutputFolder.AutoSize = true;
            Label_OutputFolder.Font = new Font("Microsoft JhengHei UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 136);
            Label_OutputFolder.Location = new Point(10, 36);
            Label_OutputFolder.Margin = new Padding(2, 0, 2, 0);
            Label_OutputFolder.Name = "Label_OutputFolder";
            Label_OutputFolder.Size = new Size(90, 18);
            Label_OutputFolder.TabIndex = 1;
            Label_OutputFolder.Text = "Output Path";
            // 
            // Label_WinNameDisplay
            // 
            Label_WinNameDisplay.AutoSize = true;
            Label_WinNameDisplay.Location = new Point(10, 7);
            Label_WinNameDisplay.Margin = new Padding(2, 0, 2, 0);
            Label_WinNameDisplay.Name = "Label_WinNameDisplay";
            Label_WinNameDisplay.Size = new Size(143, 15);
            Label_WinNameDisplay.TabIndex = 9;
            Label_WinNameDisplay.Text = "CCDownloader-Settings";
            // 
            // Label_Language
            // 
            Label_Language.AutoSize = true;
            Label_Language.Font = new Font("Microsoft JhengHei UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 136);
            Label_Language.Location = new Point(10, 73);
            Label_Language.Margin = new Padding(2, 0, 2, 0);
            Label_Language.Name = "Label_Language";
            Label_Language.Size = new Size(75, 18);
            Label_Language.TabIndex = 12;
            Label_Language.Text = "Language";
            // 
            // Combobox_Language
            // 
            Combobox_Language.BackColor = Color.White;
            Combobox_Language.ForeColor = Color.Black;
            Combobox_Language.FormattingEnabled = true;
            Combobox_Language.Location = new Point(105, 73);
            Combobox_Language.Margin = new Padding(2, 2, 2, 2);
            Combobox_Language.Name = "Combobox_Language";
            Combobox_Language.Size = new Size(122, 23);
            Combobox_Language.TabIndex = 13;
            Combobox_Language.SelectedIndexChanged += Combobox_Language_SelectedIndexChanged;
            // 
            // Button_Close
            // 
            Button_Close.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Button_Close.BackColor = Color.Transparent;
            Button_Close.BackgroundImage = Properties.Resources.cross;
            Button_Close.BackgroundImageLayout = ImageLayout.Stretch;
            Button_Close.FlatAppearance.BorderSize = 0;
            Button_Close.FlatStyle = FlatStyle.Flat;
            Button_Close.HoverColor = Color.FromArgb(96, 160, 160, 160);
            Button_Close.Location = new Point(376, 6);
            Button_Close.Margin = new Padding(2, 2, 2, 2);
            Button_Close.Name = "Button_Close";
            Button_Close.Padding = new Padding(4, 4, 4, 4);
            Button_Close.Radius = 8;
            Button_Close.Size = new Size(24, 24);
            Button_Close.TabIndex = 16;
            Button_Close.TabStop = false;
            Button_Close.UseVisualStyleBackColor = false;
            Button_Close.Click += Button_Close_Click;
            // 
            // SettingFrom
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(410, 240);
            Controls.Add(Button_Close);
            Controls.Add(Combobox_Language);
            Controls.Add(Label_Language);
            Controls.Add(Label_WinNameDisplay);
            Controls.Add(Label_OutputFolder);
            Controls.Add(OutputFolder);
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2, 2, 2, 2);
            MaximizeBox = false;
            MaximumSize = new Size(410, 240);
            MinimumSize = new Size(410, 240);
            Name = "SettingFrom";
            StartPosition = FormStartPosition.CenterParent;
            Text = "SettingPage";
            Load += SettingPage_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox OutputFolder;
        private Label Label_OutputFolder;
        private Label Label_WinNameDisplay;
        private FolderBrowserDialog folderBrowserDialog;
        private Label Label_Language;
        private ComboBox Combobox_Language;
        private Controls.RoundedButton Button_Close;
    }
}
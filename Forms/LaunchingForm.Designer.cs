using CCDownloader.Controls;

namespace CCDownloader {
    partial class LaunchingForm {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LaunchingForm));
            Label_Progressing = new Label();
            LoadingProgressBar = new CustomProgressBar();
            Label_Sign = new Label();
            SuspendLayout();
            // 
            // Label_Progressing
            // 
            Label_Progressing.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Label_Progressing.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
            Label_Progressing.Location = new Point(160, 144);
            Label_Progressing.Margin = new Padding(2, 0, 2, 0);
            Label_Progressing.Name = "Label_Progressing";
            Label_Progressing.Size = new Size(320, 24);
            Label_Progressing.TabIndex = 0;
            Label_Progressing.Text = "Progress";
            Label_Progressing.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LoadingProgressBar
            // 
            LoadingProgressBar.EmptyColor = Color.LightGray;
            LoadingProgressBar.FontColor = Color.White;
            LoadingProgressBar.FontSize = 10F;
            LoadingProgressBar.FullColorLeft = Color.FromArgb(46, 199, 255);
            LoadingProgressBar.FullColorRight = Color.FromArgb(221, 185, 215);
            LoadingProgressBar.Location = new Point(160, 180);
            LoadingProgressBar.Margin = new Padding(2, 2, 2, 2);
            LoadingProgressBar.Name = "LoadingProgressBar";
            LoadingProgressBar.Size = new Size(320, 20);
            LoadingProgressBar.Style = ProgressBarStyle.Continuous;
            LoadingProgressBar.TabIndex = 1;
            LoadingProgressBar.UseGradient = true;
            // 
            // Label_Sign
            // 
            Label_Sign.AutoSize = true;
            Label_Sign.Font = new Font("Microsoft JhengHei UI", 7F);
            Label_Sign.ForeColor = Color.FromArgb(46, 199, 255);
            Label_Sign.Location = new Point(538, 346);
            Label_Sign.Margin = new Padding(2, 0, 2, 0);
            Label_Sign.Name = "Label_Sign";
            Label_Sign.Size = new Size(105, 13);
            Label_Sign.TabIndex = 2;
            Label_Sign.Text = "Created by StoneE_0";
            Label_Sign.Click += Label_Sign_Click;
            // 
            // LaunchingForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(640, 360);
            Controls.Add(Label_Sign);
            Controls.Add(LoadingProgressBar);
            Controls.Add(Label_Progressing);
            DoubleBuffered = true;
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2, 2, 2, 2);
            Name = "LaunchingForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Launching";
            Load += Launching_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Label_Progressing;
        private CustomProgressBar LoadingProgressBar;
        private Label Label_Sign;
    }
}
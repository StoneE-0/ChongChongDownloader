using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCDownloader.Controls {
    [ToolboxItem(true)]
    public class CustomProgressBar: ProgressBar {
        public float FontSize { get; set; } = 9f;
        private Color _fontColor = Color.White;
        public Color FontColor {
            get => _fontColor;
            set => _fontColor = value == Color.Transparent ? Color.White : value;
        }

        private Color _fullColorLeft = Color.LightBlue;
        public Color FullColorLeft {
            get => _fullColorLeft;
            set => _fullColorLeft = value == Color.Transparent ? Color.LightBlue : value;
        }

        private Color _fullColorRight = Color.White;
        public Color FullColorRight {
            get => _fullColorRight;
            set => _fullColorRight = value == Color.Transparent ? Color.White : value;
        }

        private Color _emptyColor = Color.LightGray;
        public Color EmptyColor {
            get => _emptyColor;
            set => _emptyColor = value == Color.Transparent ? Color.LightGray : value;
        }
        public bool UseGradient { get; set; } = false;
        public CustomProgressBar() {
            this.SetStyle(ControlStyles.UserPaint, true);
            this.Style = ProgressBarStyle.Continuous;
        }

        protected override void OnPaint(PaintEventArgs e) {
            double percent = this.Value / (double)this.Maximum;
            Rectangle rect = new Rectangle(0, 0, (int)(this.Width * percent), this.Height);
            using(var brush = new SolidBrush(this.EmptyColor)) {
                e.Graphics.FillRectangle(brush, 0, 0, this.Width, this.Height);
            }

            if(rect.Width > 0) {
                if(this.UseGradient) {
                    using(
                        var brush = new LinearGradientBrush(
                            rect,
                            this.FullColorLeft,
                            this.FullColorRight,
                            LinearGradientMode.Horizontal
                            )
                        ) {
                        e.Graphics.FillRectangle(brush, rect);
                    }
                } else {
                    using(var brush = new SolidBrush(this.FullColorLeft)) {
                        e.Graphics.FillRectangle(brush, rect);
                    }
                }
            }

            string text = $"{this.Value}%";
            using(Font font = new Font("Segoe UI", this.FontSize))
            using(var brush = new SolidBrush(this.FontColor)) {
                var sz = e.Graphics.MeasureString(text, font);
                e.Graphics.DrawString(
                    text, font, brush,
                    (this.Width - sz.Width) / 2,
                    (this.Height - sz.Height) / 2
                );
            }
        }
    }
}

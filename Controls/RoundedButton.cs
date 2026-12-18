using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCDownloader.Controls {
    [ToolboxItem(true)]
    public class RoundedButton: Button {
        bool isHover = false;
        int r = 12;
        public int Radius {
            get => r;
            set {
                if(value > 0) {
                    r = value;
                    this.Invalidate();
                }
            }
        }
        public Color HoverColor { get; set; } = Color.FromArgb(96, 160, 160, 160);
        protected override bool ShowFocusCues => false;

        public RoundedButton() {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.TabStop = false;
            this.BackColor = Color.Transparent;
            this.SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true
            );
        }

        protected override void OnMouseEnter(EventArgs e) {
            base.OnMouseEnter(e);
            isHover = true;
            this.Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e) {
            base.OnMouseLeave(e);
            isHover = false;
            this.Invalidate();
        }


        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaintBackground(e);

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            var rect = ClientRectangle;
            var pathRect = new Rectangle(0, 0, Width - 1, Height - 1);
            var radius = Math.Min(r, Math.Min(pathRect.Width, pathRect.Height) / 2);
            var d = radius * 2;

            using var path = new GraphicsPath();
            path.AddArc(pathRect.X, pathRect.Y, d, d, 180, 90);
            path.AddArc(pathRect.Right - d, pathRect.Y, d, d, 270, 90);
            path.AddArc(pathRect.Right - d, pathRect.Bottom - d, d, d, 0, 90);
            path.AddArc(pathRect.X, pathRect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            var state = g.Save();
            g.SetClip(path);

            if(BackgroundImage != null) {
                var bg = BackgroundImage;
                switch(BackgroundImageLayout) {
                    case ImageLayout.Center:
                        g.DrawImage(bg, (Width - bg.Width) / 2, (Height - bg.Height) / 2,bg.Width, bg.Height);
                        break;
                    case ImageLayout.Zoom:
                        var scale = Math.Min((float)Width / bg.Width, (float)Height / bg.Height);
                        var w = (int)(bg.Width * scale);
                        var h = (int)(bg.Height * scale);
                        g.DrawImage(bg, (Width - w) / 2, (Height - h) / 2, w, h);
                        break;
                    case ImageLayout.Tile:
                        using(var texture = new TextureBrush(bg)){
                            g.FillRectangle(texture, rect);
                        }
                        break;
                    default:
                        g.DrawImage(bg, rect);
                        break;
                }
            } else if(BackColor != Color.Transparent) {
                using var brush = new SolidBrush(BackColor);
                g.FillPath(brush, path);
            }

            if(isHover) {
                using var brush = new SolidBrush(HoverColor);
                g.FillPath(brush, path);
            }

            g.Restore(state);

            TextRenderer.DrawText(g, Text, Font, rect, ForeColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis
            );
        }
    }
}

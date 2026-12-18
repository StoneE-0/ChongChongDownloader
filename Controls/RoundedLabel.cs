using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCDownloader.Controls {
    public class RoundedLabel: Label {
        int cornerRadius = 12;
        int borderSize = 1;
        Color borderColor = Color.DimGray;

        public RoundedLabel() {
            this.AutoSize = false;
            this.TextAlign = ContentAlignment.MiddleCenter;
            this.BorderStyle = BorderStyle.None;
            this.Size = new Size(80, 32);

            this.SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor, 
                true
            );
            BackColor = Color.Transparent;
        }

        public int CornerRadius {
            get => cornerRadius;
            set { 
                if(value < 0) {
                    return;
                }
                cornerRadius = value;
                this.UpdateRegion(); 
                this.Invalidate(); 
            }
        }

        public int BorderSize {
            get => borderSize;
            set { 
                if(value < 0) {
                    return;
                }
                borderSize = value;
                this.Invalidate(); 
            }
        }

        public Color BorderColor {
            get => borderColor;
            set { 
                borderColor = value; 
                this.Invalidate(); 
            }
        }

        static GraphicsPath CreatePath(RectangleF rect, float radius) {
            var path = new GraphicsPath();
            var r = Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2f);
            var d = r * 2;

            if(r <= 0) {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
        void UpdateRegion() {
            if(Width <= 0 || Height <= 0){
                return;
            }

            using var path = CreatePath(new RectangleF(0, 0, Width, Height), cornerRadius);
            var old = Region;
            Region = new Region(path);
            old?.Dispose();
        }
        protected override void OnPaint(PaintEventArgs e) {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            if(Parent != null) {
                using var b = new SolidBrush(Parent.BackColor);
                g.FillRectangle(b, ClientRectangle);
            }

            var outer = new Rectangle(0, 0, Width, Height);

            var bs = Math.Min(borderSize, Math.Min(Width, Height) / 2);
            var inner = Rectangle.Inflate(outer, -bs, -bs);

            if(bs > 0) {
                using var outerPath = CreatePath(outer, cornerRadius);
                using var borderBrush = new SolidBrush(borderColor);
                g.FillPath(borderBrush, outerPath);
            }

            if(inner.Width > 0 && inner.Height > 0) {
                var innerRadius = Math.Max(0, cornerRadius - bs);
                using var innerPath = CreatePath(inner, innerRadius);
                using var fill = new SolidBrush(BackColor);
                g.FillPath(fill, innerPath);
            }

            TextRenderer.DrawText(
                g, Text, Font, inner, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding
            );
        }

        protected override void OnSizeChanged(EventArgs e) {
            base.OnSizeChanged(e);
            this.UpdateRegion();
        }

        protected override void OnHandleCreated(EventArgs e) {
            base.OnHandleCreated(e);
            this.UpdateRegion();
        }
    }
}

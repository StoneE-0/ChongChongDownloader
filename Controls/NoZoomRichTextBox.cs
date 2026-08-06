using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCDownloader.Controls {
    [ToolboxItem(true)]
    public class NoZoomRichTextBox: RichTextBox {
        protected override void WndProc(ref Message m) {
            const int WM_MOUSEWHEEL = 0x20A;

            if(m.Msg == WM_MOUSEWHEEL) {
                if((ModifierKeys & Keys.Control) == Keys.Control) {
                    return;
                }
            }

            base.WndProc(ref m);
        }
        protected override void OnKeyDown(KeyEventArgs e) {
            if(this.ReadOnly) {
                e.SuppressKeyPress = true;
            }

            base.OnKeyDown(e);
        }
    }
}

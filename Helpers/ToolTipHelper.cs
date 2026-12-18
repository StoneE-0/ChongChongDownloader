using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCDownloader.Helper {
    internal static class ToolTipHelper {
        public static Action AddToolTipEvent(Control control, ToolTip tt, string content, int x = 0, int y = 0) {
            void OnEnter(object sender, EventArgs e) {
                tt.Show(content, control, x, y);
            }

            void OnLeave(object sender, EventArgs e) {
                tt.Hide(control);
            }

            control.MouseEnter += OnEnter;
            control.MouseLeave += OnLeave;

            return () => {
                control.MouseEnter -= OnEnter;
                control.MouseLeave -= OnLeave;
            };
        }
        public static Action AddToolTipEvent(Control control, ToolTip tt, Func<string> getContent, int x = 0, int y = 0) {
            void OnEnter(object sender, EventArgs e) {
                tt.Show(getContent(), control, x, y);
            }

            void OnLeave(object sender, EventArgs e) {
                tt.Hide(control);
            }

            control.MouseEnter += OnEnter;
            control.MouseLeave += OnLeave;

            return () => {
                control.MouseEnter -= OnEnter;
                control.MouseLeave -= OnLeave;
            };
        }
    }
}
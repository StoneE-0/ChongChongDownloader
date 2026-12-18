using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace CCDownloader.Interop {
    internal static class NativeMethods {
        static readonly HashSet<Type> DefaultMask = new HashSet<Type>() {
            typeof(ButtonBase),
            typeof(TextBoxBase),
            typeof(ComboBox),
            typeof(ListControl),
            typeof(NumericUpDown),
            typeof(DateTimePicker),
            typeof(TrackBar),
            typeof(CheckedListBox),
            typeof(LinkLabel),
            typeof(DataGridView)
        };

        const int WM_NCLBUTTONDOWN = 0xA1;
        const int HTCAPTION = 0x2;

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public static MouseEventHandler MouseDragEvent(IWin32Window owner) {
            return new MouseEventHandler(
                (sender, e) => {
                    ReleaseCapture();
                    SendMessage(owner.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
                }
            );
        }

        public static readonly object DISABLE_DRAG = new object();

        static readonly ConditionalWeakTable<Control, MouseEventHandler> DragHandlers = new ConditionalWeakTable<Control, MouseEventHandler>();

        public static void EnableDrag(Control parent) {
            var form = parent.FindForm();

            if(form == null) {
                return;
            }

            if(DragHandlers.TryGetValue(parent, out _)) {
                return;
            }

            var handler = MouseDragEvent(form);

            DragHandlers.Add(parent, handler);
            parent.MouseDown += handler;
        }
    }
}

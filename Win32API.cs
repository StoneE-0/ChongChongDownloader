using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CCDownloader {
    internal static class Win32API {
        [DllImport("user32.dll")]
        internal static extern bool SetProcessDPIAware();
        // 拖動視窗
        [DllImport("user32.dll")]
        internal static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        internal static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        internal static readonly int WM_NCLBUTTONDOWN = 0xA1;
        internal static readonly int HTCAPTION = 0x2;
    }
}

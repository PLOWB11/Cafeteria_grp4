using System;
using System.Collections.Generic;
using System.Text;

using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Cafeteria_Dashboard
{
    public static class FormDragHelper
    {
        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(
            IntPtr hWnd,
            int Msg,
            int wParam,
            int lParam
        );

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;

        public static void EnableDrag(Form form, Control control)
        {
            control.MouseDown += (sender, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(
                        form.Handle,
                        WM_NCLBUTTONDOWN,
                        HT_CAPTION,
                        0
                    );
                }
            };
        }
    }
}


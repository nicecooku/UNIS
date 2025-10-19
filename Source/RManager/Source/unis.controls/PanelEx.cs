using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
//using System.Linq;
using System.Windows.Forms;

namespace unis.controls
{
    public class PanelEx : Panel
    {
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool ShowScrollBar(IntPtr hWnd, int wBar, bool bShow);

        bool isDoubleBuffer = true;
        bool isShowScrollbar = false;

        [Category("PanelEx")]
        [Description("Double Buffered")]
        public bool DoubleBuffered
        {
            get { return isDoubleBuffer; }
            set { isDoubleBuffer = value; }
        }

        [Category("PanelEx")]
        [Description("Show Scrollbar")]
        public bool ShowScrollbar
        {
            get { return isShowScrollbar; }
            set { isShowScrollbar = value; }
        }


        private enum ScrollBarDirection
        {
            SB_HORZ = 0,
            SB_VERT = 1,
            SB_CTL = 2,
            SB_BOTH = 3
        }

        public PanelEx()
        {
            if (isDoubleBuffer)
            {
                this.SetStyle(ControlStyles.AllPaintingInWmPaint
                  | ControlStyles.OptimizedDoubleBuffer, true);
                this.UpdateStyles();
            }
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (isShowScrollbar)
                ShowScrollBar(this.Handle, (int)ScrollBarDirection.SB_BOTH, false);

        }
    }
}

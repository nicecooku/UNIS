using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;
using System.Runtime.InteropServices;

namespace unis.presentation.view
{
    public partial class BasicStyle3Fm_Basic : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int AnimateWindow(IntPtr hwand, int dwTime, int dwFlags);
        private bool _UseSlideAnimation;


        /// <summary>
        /// 폼의 좌표를 저장할 변수
        /// </summary>
        private Point mouse_offset;
        private Point m_loc;
        private int m_theWidth;
        private int m_pright;
        private int m_pbottom;
        private ResizeLocation m_rLoc;

        internal const int WM_NCLBUTTONDOWN = 161;
        internal const int HTTOP = 12;
        internal const int HTRIGHT = 11;
        internal const int HTLEFT = 10;
        internal const int HTBOTTOM = 15;
        internal const int HTBOTTOMLEFT = 16;
        internal const int HTBOTTOMRIGHT = 17;

        private const Int32 AW_HOR_POSITIVE = 0X00000001;
        private const Int32 AW_HOR_NEGATIVE = 0X00000002;
        private const Int32 AW_VER_POSITIVE = 0X00000004;
        private const Int32 AW_VER_NEGATIVE = 0X00000008;
        private const Int32 AW_CENTER = 0X00000010;
        private const Int32 AW_HIDE = 0X00010000;
        private const Int32 AW_ACTIVATE = 0X00020000;
        private const Int32 AW_SLIDE = 0X00040000;
        private const Int32 AW_BLEND = 0X00080000;


        private enum ResizeLocation
        {
            //Determines the position of the cursor.
            top = 0,
            left = 1,
            right = 2,
            bottom = 3,
            bottomleft = 4,
            bottomright = 5,
            none = 6,
        }
        //

        //[Category("BasicStyle")]
        //[Description("타이틀 텍스트입니다.")]
        //public virtual string this.Text
        //{
        //    get { return lblTitle.Text; }
        //    set { lblTitle.Text = value; }
        //}

        /// <summary>
        /// Top Pannel에 출력될 메시지
        /// </summary>
        [Category("BasicStyle")]
        [Description("사용 목적을 설명하는 메시지입니다.")]
        public virtual string BasicStyleMessage
        {
            get { return lblTitleMsg.Text; }
            set { lblTitleMsg.Text = value; }
        }

        /// <summary>
        /// 메시지가 출력되는 Top Pannel 사이즈
        /// </summary>
        [Description("폼 사이즈를 설정합니다."), Category("BasicStyle")]
        public virtual Size BasicStyleTopSize
        {
            get { return pnlMsg.Size; }
            set { pnlMsg.Size = value; }
        }

        /// <summary>
        ///  아이콘 이미지 설정
        /// </summary>
        [Description("아이콘을 설정합니다."), Category("BasicStyle")]
        public Image BasicStyleIconImage
        {
            set { ptbImg.BackgroundImage = value; }
            get { return ptbImg.BackgroundImage; }
        }


        private bool isResize;
        [Description("폼 사이즈 조절 여부를 설정합니다."), Category("BasicStyle")]
        /// <summary>
        /// 폼 크기 조절 여부
        /// </summary>
        public bool IsResize
        {
            get { return isResize; }
            set
            {
                isResize = value;
                btnMax.Visible = value;
                if (value == true)
                {
                    this.pnlNwse.Cursor = System.Windows.Forms.Cursors.SizeNWSE;
                    this.pnlNesw.Cursor = System.Windows.Forms.Cursors.SizeNESW;
                    this.pnlRight.Cursor = System.Windows.Forms.Cursors.SizeWE;
                    this.pnlLeft.Cursor = System.Windows.Forms.Cursors.SizeWE;
                    this.pnlBottom.Cursor = System.Windows.Forms.Cursors.SizeNS;
                }
                else
                {
                    this.pnlNwse.Cursor = System.Windows.Forms.Cursors.Default;
                    this.pnlNesw.Cursor = System.Windows.Forms.Cursors.Default;
                    this.pnlRight.Cursor = System.Windows.Forms.Cursors.Default;
                    this.pnlLeft.Cursor = System.Windows.Forms.Cursors.Default;
                    this.pnlBottom.Cursor = System.Windows.Forms.Cursors.Default;
                }

            }
        }

        [Category("BasicStyle")]
        [Description("분리선을 지정합니다.")]
        public virtual Point BasicStyleSeparationLine
        {
            get;
            set;
        }

        [Category("BasicStyle")]
        [Description("Animation Window")]
        public virtual bool Animation { get; set; }


        public BasicStyle3Fm_Basic()
        {
            InitializeComponent();

            _UseSlideAnimation = false;
        }
        protected override void OnLoad(EventArgs e)
        {
            InitControlText();
            InitFont();

            base.OnLoad(e);
            if (Animation)
                AnimateWindow(this.Handle, 300, AW_ACTIVATE | (_UseSlideAnimation ? AW_HOR_POSITIVE | AW_SLIDE : AW_BLEND));


            //this.Invalidate();
            this.Refresh();

        }

        

        //protected override void OnShown(EventArgs e)
        //{
        //    base.OnShown(e);
        //try
        //{
        //    Region = System.Drawing.Region.FromHrgn(WinAPI.CreateRoundRectRgn(0, 0, Width, Height, 7, 7));
        //}
        //catch { }
        //    this.Refresh();
        //}

        //protected override void OnClosing(CancelEventArgs e)
        //{
        //base.OnClosing(e);
        //if (e.Cancel == false)
        //{
        //    if (!NotUseAnimation)
        //        AnimateWindow(this.Handle, 200, AW_HIDE | AW_HOR_POSITIVE | AW_SLIDE); // AW_HOR_NEGATIVE | 
        //}
        //}

        public override string Text
        {
            get
            {
                return base.Text;
            }
            set
            {
                base.Text = value;
                lblTitle.Text = value;
            }
        }



        #region IBasicStyle 멤버

        public virtual void InitControlText()
        {
            //throw new NotImplementedException();
        }

        public virtual void InitFont()
        {
            string strFontName = this.Font.Name;
            float fFontSize = this.Font.Size;
            FontStyle fontStyle = this.Font.Style;
            Color fontColor = this.ForeColor;
            if (SystemConfig.RemoteConfig != null && SystemConfig.RemoteConfig.General != null)
            {
                if (!string.IsNullOrEmpty(SystemConfig.RemoteConfig.General.FontName))
                    strFontName = SystemConfig.RemoteConfig.General.FontName;
                fFontSize = SystemConfig.RemoteConfig.General.FontSize < 8 ? 8 : SystemConfig.RemoteConfig.General.FontSize;
                fontStyle = SystemConfig.RemoteConfig.General.FontBold ? FontStyle.Bold : FontStyle.Regular;
                if (SystemConfig.RemoteConfig.General.FontColor != null)
                    fontColor = Color.FromName(SystemConfig.RemoteConfig.General.FontColor);
            }
            Font font = new Font(strFontName, fFontSize, fontStyle);

            this.Font = font;
            this.ForeColor = fontColor;
            lblTitleMsg.Font = font;
        }
        #endregion

        private void pnlTitle_MouseDown(object sender, MouseEventArgs e)
        {
            mouse_offset = new Point(-e.X, -e.Y);

        }

        private void pnlTitle_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Point mousePos = Control.MousePosition;
                mousePos.Offset(mouse_offset.X, mouse_offset.Y);
                Location = mousePos;
            }
        }

        private void pictureClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnMax_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
                this.WindowState = FormWindowState.Normal;
            else
                this.WindowState = FormWindowState.Maximized;
        }


        #region Form ReSize Event

        private void sidePanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (!IsResize) return;

            //a shared MouseDown function(titleCaption,title bar, sizing edges).
            //Retrieves the form's current location on the screen.
            m_loc = e.Location;
            m_theWidth = this.Width;
            m_pright = this.Right;
            m_pbottom = this.Bottom;
            Cursor.Clip = Screen.PrimaryScreen.WorkingArea;
            //For the resizing edges...
            try
            {
                Panel panel = (Panel)sender;
                switch (panel.Name)
                {
                    case "toppnl":
                        m_rLoc = ResizeLocation.top;
                        break;
                    case "pnlLeft":
                        m_rLoc = ResizeLocation.left;
                        break;
                    case "leftpnl2":
                        m_rLoc = ResizeLocation.left;
                        break;
                    case "pnlRight":
                        m_rLoc = ResizeLocation.right;
                        break;
                    case "rightpnl2":
                        m_rLoc = ResizeLocation.right;
                        break;
                    case "pnlBottom":
                        m_rLoc = ResizeLocation.bottom;
                        break;
                    case "bottompnl2":
                        m_rLoc = ResizeLocation.bottom;
                        break;
                    case "pnlNesw":
                        m_rLoc = ResizeLocation.bottomleft;
                        break;
                    case "pnlNwse":
                        m_rLoc = ResizeLocation.bottomright;
                        break;
                }
            }
            catch { }
        }

        private void pnlLeft_MouseMove(object sender, MouseEventArgs e)
        {
            if (!IsResize) return;
            //Resize function (left and bottom side)
            if (MouseButtons.ToString() == "Left")
            {
                if (this.WindowState != FormWindowState.Maximized)
                {
                    resize(m_rLoc);
                }
            }
        }

        private void pnlLeft_MouseUp(object sender, MouseEventArgs e)
        {
            if (!IsResize) return;
            Cursor.Clip = Screen.PrimaryScreen.Bounds;
        }

        private void pnlRight_MouseMove(object sender, MouseEventArgs e)
        {
            if (!IsResize) return;
            //Resize Function (right):
            if (MouseButtons.ToString() == "Left")
            {
                if (this.WindowState != FormWindowState.Maximized)
                {
                    resize(m_rLoc);
                }
            }
        }

        private void pnlRight_MouseUp(object sender, MouseEventArgs e)
        {
            if (!IsResize) return;
            Cursor.Clip = Screen.PrimaryScreen.Bounds;
        }

        private void pnlBottom_MouseMove(object sender, MouseEventArgs e)
        {
            if (!IsResize) return;
            if (MouseButtons.ToString() == "Left")
            {
                if (this.WindowState != FormWindowState.Maximized)
                {
                    resize(m_rLoc);
                }
            }
        }

        private void pnlBottom_MouseUp(object sender, MouseEventArgs e)
        {
            if (!IsResize) return;
            Cursor.Clip = Screen.PrimaryScreen.Bounds;
        }

        private void resize(ResizeLocation e)
        {
            if (!IsResize) return;
            //The resize function using the Windows API (SendMessage() and ReleaseCapture()).
            int dir = -1;
            switch (e)
            {
                case ResizeLocation.top:
                    dir = HTTOP;
                    break;
                case ResizeLocation.left:
                    dir = HTLEFT;
                    break;
                case ResizeLocation.right:
                    dir = HTRIGHT;
                    break;
                case ResizeLocation.bottom:
                    dir = HTBOTTOM;
                    break;
                case ResizeLocation.bottomleft:
                    dir = HTBOTTOMLEFT;
                    break;
                case ResizeLocation.bottomright:
                    dir = HTBOTTOMRIGHT;
                    break;
            }
            if (dir != -1)
            {
                WinAPI.ReleaseCapture();
                WinAPI.SendMessage(this.Handle, WM_NCLBUTTONDOWN, dir, 0);
            }
        }

        private void pnlNesw_MouseMove(object sender, MouseEventArgs e)
        {
            if (!IsResize) return;
            if (MouseButtons.ToString() == "Left")
            {
                if (this.WindowState != FormWindowState.Maximized)
                {
                    resize(m_rLoc);
                }
            }
        }

        private void pnlNesw_MouseUp(object sender, MouseEventArgs e)
        {
            if (!IsResize) return;
            Cursor.Clip = Screen.PrimaryScreen.Bounds;
        }

        private void pnlNwse_MouseMove(object sender, MouseEventArgs e)
        {
            if (!IsResize) return;
            if (MouseButtons.ToString() == "Left")
            {
                if (this.WindowState != FormWindowState.Maximized)
                {
                    resize(m_rLoc);
                }
            }
        }

        private void pnlNwse_MouseUp(object sender, MouseEventArgs e)
        {
            if (!IsResize) return;
            Cursor.Clip = Screen.PrimaryScreen.Bounds;
        }

        private void pnlTitle_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (!IsResize) return;

            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
            }
            else
                this.WindowState = FormWindowState.Maximized;
        }

        #endregion

        private void BasicStyle3Fm_Move(object sender, EventArgs e)
        {
            Global.ParentDlgPoint = PointToScreen(this.Location);
        }

        private void BasicStyleFm_Resize(object sender, EventArgs e)
        {
            Global.ParentDlgSize = this.Size;

            pnlNesw.Location = new Point(0, Height - 3);
            pnlNwse.Location = new Point(Width - 5, Height - 5);

            //pnlMsg.Size = new Size(this.Width - 80, 65);
            pnlMsg.Width = this.Width - 80;
            pnlMsg.Location = new Point(40, pnlTitle.Height + 25);

        }

        private void BasicStyleFm_Paint(object sender, PaintEventArgs e)
        {
            if (!BasicStyleSeparationLine.IsEmpty)
            {
                using (Pen p = new Pen(Color.FromArgb(158, 187, 221)))
                {
                    e.Graphics.DrawLine(p, BasicStyleSeparationLine.X, BasicStyleSeparationLine.Y, this.Size.Width - BasicStyleSeparationLine.X, BasicStyleSeparationLine.Y);
                }
                using (Pen p = new Pen(Color.FromArgb(220, 220, 220)))
                {
                    e.Graphics.DrawLine(p, BasicStyleSeparationLine.X + 1, BasicStyleSeparationLine.Y, this.Size.Width - BasicStyleSeparationLine.X + 1, BasicStyleSeparationLine.Y);
                }
            }


        }

        private void pnlTop_Resize(object sender, EventArgs e)
        {
            pnlMsg.Size = new Size(this.Width - 90, 65);
            pnlMsg.Location = new Point(45, pnlTitle.Height + 25);
        }

        private void pnlTitle_Paint(object sender, PaintEventArgs e)
        {
            Brush lineBrush = new SolidBrush(Color.FromArgb(55, 90, 185));
            e.Graphics.FillRectangle(lineBrush, new Rectangle(0, 0, pnlTitle.Width, 4));
            e.Graphics.FillRectangle(lineBrush, new Rectangle(0, 0, 4, pnlTitle.Height));
            e.Graphics.FillRectangle(lineBrush, new Rectangle(pnlTitle.Width - 4, 0, pnlTitle.Width, pnlTitle.Height));
        }

        private void pnlLeft_Paint(object sender, PaintEventArgs e)
        {
            Brush lineBrush = new SolidBrush(Color.FromArgb(55, 90, 185));
            e.Graphics.FillRectangle(lineBrush, new Rectangle(0, 0, 4, pnlLeft.Height));
            //e.Graphics.FillRectangle(lineBrush, new Rectangle(0, 0, pnlLeft.Width, 4));
            e.Graphics.FillRectangle(lineBrush, new Rectangle(0, pnlLeft.Height - 4, pnlLeft.Width, pnlLeft.Height));
        }

        private void pnlBottom_Paint(object sender, PaintEventArgs e)
        {
            Brush lineBrush = new SolidBrush(Color.FromArgb(55, 90, 185));
            e.Graphics.FillRectangle(lineBrush, new Rectangle(0, pnlBottom.Height - 4, pnlBottom.Width, pnlBottom.Height));
        }

        private void pnlRight_Paint(object sender, PaintEventArgs e)
        {
            Brush lineBrush = new SolidBrush(Color.FromArgb(55, 90, 185));
            e.Graphics.FillRectangle(lineBrush, new Rectangle(pnlRight.Width - 4, 0, pnlRight.Width, pnlRight.Height));
            //e.Graphics.FillRectangle(lineBrush, new Rectangle(0, 0, pnlRight.Width, 4));
            e.Graphics.FillRectangle(lineBrush, new Rectangle(0, pnlRight.Height - 4, pnlRight.Width, pnlRight.Height));
        }

       

       





    }
}

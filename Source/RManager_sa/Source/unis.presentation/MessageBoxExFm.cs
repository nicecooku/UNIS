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

namespace unis.presentation
{
    public partial class MessageBoxExFm : Form
    {
        //[DllImport("user32.dll", CharSet = CharSet.Auto)]
        //private static extern int AnimateWindow(IntPtr hwand, int dwTime, int dwFlags);
        //private bool _UseSlideAnimation;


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
        public virtual bool NotUseAnimation { get; set; }


        public string Message;
        public string Title;
        public MessageBoxButtons MsgButtons;
        public MessageBoxIcon MsgIcon;


        public MessageBoxExFm()
        {
            InitializeComponent();

            //_UseSlideAnimation = false;

        }

        protected override void OnLoad(EventArgs e)
        {
            if (!string.IsNullOrEmpty(Title))
                Text = Title;
            lblMsg.Text = Message;

            //int nX = 200;
            int nX = 0;
            int nY = 120;
            //int nY = 0;

            if (Message.Length < 50)
            {
                nX += 200 + (Message.Length * 5);
            }
            else
            {
                int nHeight = Message.Length / 50;
                nX += (50 * 14);
                nY += (nHeight * 5);

            }
            this.Size = new Size(nX, nY);
            BasicStyleSeparationLine = new Point(nX, nY - 40);


            switch (MsgButtons)
            {
                case MessageBoxButtons.AbortRetryIgnore:
                    break;
                case MessageBoxButtons.OK:
                    {
                        button1.Visible = false;
                        button2.Visible = true;
                        button2.DialogResult = DialogResult.OK;
                        button2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OK);
                    }
                    break;
                case MessageBoxButtons.OKCancel:
                    {
                        button1.Visible = true;
                        button1.DialogResult = DialogResult.OK;
                        button1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OK);
                        button2.Visible = true;
                        button2.DialogResult = DialogResult.Cancel;
                        button2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CANCEL);
                    }
                    break;
                case MessageBoxButtons.RetryCancel:
                    break;
                case MessageBoxButtons.YesNo:
                    {
                        button1.Visible = true;
                        button1.DialogResult = DialogResult.Yes;
                        button1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_YES);
                        button2.Visible = true;
                        button2.DialogResult = DialogResult.No;
                        button2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NO);
                    }
                    break;
                case MessageBoxButtons.YesNoCancel:
                    break;
                default:
                    {
                        button1.Visible = false;
                        button2.Visible = true;
                        button2.DialogResult = DialogResult.OK;
                        button2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OK);
                    }
                    break;
            }

            switch (MsgIcon)
            {
                case MessageBoxIcon.Error:
                    this.ptbImg.BackgroundImage = global::unis.presentation.Properties.Resources.icon_error;
                    break;
                case MessageBoxIcon.Information:
                    this.ptbImg.BackgroundImage = global::unis.presentation.Properties.Resources.icon_ok;
                    break;
                case MessageBoxIcon.None:
                    ptbImg.BackgroundImage = null;
                    break;
                case MessageBoxIcon.Question:
                    this.ptbImg.BackgroundImage = global::unis.presentation.Properties.Resources.icon_question;
                    break;
                case MessageBoxIcon.Warning:
                    this.ptbImg.BackgroundImage = global::unis.presentation.Properties.Resources.icon_warning;
                    break;
                default:
                    ptbImg.BackgroundImage = null;
                    break;
            }


            base.OnLoad(e);

            InitControlText();
            InitFont();


            //if (!NotUseAnimation)
            //    AnimateWindow(this.Handle, 300, AW_ACTIVATE | (_UseSlideAnimation ? AW_HOR_POSITIVE | AW_SLIDE : AW_BLEND));





            ///this.Refresh();

        }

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
            this.DialogResult = DialogResult.Cancel;
            Close();
        }

        private void pnlTitle_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Pen clear_flight_line_pen = new System.Drawing.Pen(System.Drawing.Color.White, (float)0.5);
            e.Graphics.DrawLine(clear_flight_line_pen, 0, 0, pnlTitle.Width, 0); //heading_last
            clear_flight_line_pen.Dispose();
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

        #endregion

        private void BasicStyleFm_Resize(object sender, EventArgs e)
        {
            pnlNesw.Location = new Point(0, Height - 3);
            pnlNwse.Location = new Point(Width - 3, Height - 3);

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
    }



    public class MessageBoxEx
    {
        public static DialogResult Show(string msg)
        {
            return Show(msg, "", MessageBoxButtons.OK, MessageBoxIcon.None);
        }

        public static DialogResult Show(string msg, string title)
        {
            return Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.None);
        }

        public static DialogResult Show(string msg, string title, MessageBoxButtons mbtn)
        {
            return Show(msg, title, mbtn, MessageBoxIcon.None);
        }

        public static DialogResult Show(string msg, string title, MessageBoxButtons mbtn, MessageBoxIcon micon)
        {
            MessageBoxExFm dlg = new MessageBoxExFm();
            dlg.Message = msg;
            dlg.Title = title;
            dlg.MsgButtons = mbtn;
            dlg.MsgIcon = micon;
            return dlg.ShowDialog();
        }

        public static DialogResult Show(IWin32Window owner, string msg, string title, MessageBoxButtons mbtn, MessageBoxIcon micon)
        {
            MessageBoxExFm dlg = new MessageBoxExFm();
            dlg.Message = msg;
            dlg.Title = title;
            dlg.MsgButtons = mbtn;
            dlg.MsgIcon = micon;
            return dlg.ShowDialog(owner);
        }

        internal static DialogResult Show(unis.presentation.view.employee.TerminalUsrMgrFm terminalUsrMgrFm, string p, string p_3, MessageBoxButtons messageBoxButtons)
        {
            MessageBoxExFm dlg = new MessageBoxExFm();
            dlg.Message = p;
            dlg.Title = p_3;
            dlg.MsgButtons = messageBoxButtons;
            dlg.MsgIcon = MessageBoxIcon.None;
            return dlg.ShowDialog();
        }
    }

}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Media;
using System.Drawing.Drawing2D;
using unis.datamodel;
using unis.common;

namespace unis.presentation.view.monitor
{
    public partial class ShowTerminalDetailFm : Form
    {
        //delegate void SetFreezerInfoDelegate();

        #region GDI
        /*
        #region GDI
        [DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        static extern bool ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll", SetLastError = true)]
        static extern IntPtr CreateCompatibleDC(IntPtr hdc);

        [DllImport("gdi32.dll")]
        static extern bool DeleteDC(IntPtr hdc);

        [DllImport("gdi32.dll", ExactSpelling = true, PreserveSig = true, SetLastError = true)]
        static extern IntPtr SelectObject(IntPtr hdc, IntPtr hgdiobj);

        [DllImport("gdi32.dll")]
        static extern bool DeleteObject(IntPtr hObject);
        #endregion
        #region UpdateLayeredWindow
        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst,
           ref Point pptDst, ref Size psize, IntPtr hdcSrc, ref Point pptSrc, uint crKey,
           [In] ref BLENDFUNCTION pblend, uint dwFlags);

        [StructLayout(LayoutKind.Sequential)]
        private struct BLENDFUNCTION
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;

            public BLENDFUNCTION(byte op, byte flags, byte alpha, byte format)
            {
                BlendOp = op;
                BlendFlags = flags;
                SourceConstantAlpha = alpha;
                AlphaFormat = format;
            }
        }
        private const int AC_SRC_OVER = 0;
        private const int AC_SRC_ALPHA = 1;
        private const int ULW_ALPHA = 2;
         #endregion
         */
        #endregion

        //public delegate void closeDeleate(string name);
        //public event closeDeleate onClose;

        private int m_nShowTime = 10; //show time in ms
        private int m_nHideTime = 100; //hide time in ms

        //private int m_delayTime = 1000; // 10 후 사라짐
        //private int m_delayInterval = 0;

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn
        (
        int nLeftRect, // x-coordinate of upper-left corner
        int nTopRect, // y-coordinate of upper-left corner
        int nRightRect, // x-coordinate of lower-right corner
        int nBottomRect, // y-coordinate of lower-right corner
        int nWidthEllipse, // height of ellipse
        int nHeightEllipse // width of ellipse
        );

        //public string Message { get; set; }
        //public Terminal TerminalInfo { get; set; }

        /// <summary>
        /// 폼의 좌표를 저장할 변수
        /// </summary>
        private Point mouse_offset;

        private int m_tid;

        /// <summary>
        /// Initializes a new instance of the <see cref="KNotifio"/> class.
        /// </summary>
        public ShowTerminalDetailFm(int tid)
        {
            InitializeComponent();
            tmrHide.Interval = m_nHideTime;
            tmrShow.Interval = m_nShowTime;

            m_tid = tid;
            try
            {
                Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 5, 5));
            }
            catch { }

            lbTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL_INFO);
            lblTID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            lblBranch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            lblLocation.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOCATION);
            lblIP.Text = MultiLanguage.GetText(MultiLanUnique.TDS_IPADDRESS);
            lblMacAddress.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MACADDR);
            lblVersion.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VERSION);
            lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STATUS);
            lblFunction.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FUNCTION);
            lblLocation.Text = MultiLanguage.GetText(MultiLanUnique.TDS_LOCATION);
            lblTimezone.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TIMEZONE);
            lblInstallType.Text = MultiLanguage.GetText(MultiLanUnique.TDC_INSTALL_TYPE);
            lblType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TYPE);

         
        }
        /*
        private void DrawBitmap(Bitmap bmp)
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                DrawShadow(g);
                DrawBackground(g);
                DrawContent(g);
            }
        }

        private void DrawShadow(Graphics g)
        {
            if (5 > 0)
            {
                Rectangle shadowRect = new Rectangle(
                    5,
                    5,
                    Width - 5,
                    Height - 5);

                if (shadowRect.Width > 0 && shadowRect.Height > 0)
                {
                    using (GraphicsPath shadowPath = CreateRoundRect(shadowRect, 4))
                    {
                        using (PathGradientBrush shadowBrush = new PathGradientBrush(shadowPath))
                        {
                            Color[] colors = new Color[4];
                            float[] positions = new float[4];
                            ColorBlend sBlend = new ColorBlend();
                            colors[0] = Color.FromArgb(0, 0, 0, 0);
                            colors[1] = Color.FromArgb(32, 0, 0, 0);
                            colors[2] = Color.FromArgb(64, 0, 0, 0);
                            colors[3] = Color.FromArgb(128, 0, 0, 0);
                            positions[0] = 0.0f;
                            positions[1] = 0.015f;
                            positions[2] = 0.030f;
                            positions[3] = 1.0f;
                            sBlend.Colors = colors;
                            sBlend.Positions = positions;

                            shadowBrush.InterpolationColors = sBlend;
                            shadowBrush.CenterPoint = new Point(
                                shadowRect.Left + (shadowRect.Width / 2),
                                shadowRect.Top + (shadowRect.Height / 2));

                            g.FillPath(shadowBrush, shadowPath);
                        }
                    }
                }
            }
        }

        private void DrawBackground(Graphics g)
        {
            Rectangle messageRect = new Rectangle(
                0,
                0,
                Width - 5 - 1,
                Height - 5 - 1);
            if (messageRect.Width > 0 && messageRect.Height > 0)
            {
                using (GraphicsPath messagePath = CreateRoundRect(messageRect, 4))
                {
                    using (Brush messageBackgroundBrush = new LinearGradientBrush(
                        messageRect, Color.FromArgb(255, 255, 255), Color.FromArgb(201, 217, 239), LinearGradientMode.Vertical))
                    {
                        g.FillPath(messageBackgroundBrush, messagePath);
                        using (Pen messageBoarderPen = new Pen(Color.FromArgb(118, 118, 118)))
                            g.DrawPath(messageBoarderPen, messagePath);
                    }
                }
            }
        }

        private GraphicsPath CreateRoundRect(Rectangle rect, int radius)
        {
            GraphicsPath gp = new GraphicsPath();

            int x = rect.X;
            int y = rect.Y;
            int width = rect.Width;
            int height = rect.Height;

            if (width > 0 && height > 0)
            {
                radius = Math.Min(radius, height / 2 - 1);
                radius = Math.Min(radius, width / 2 - 1);

                gp.AddLine(x + radius, y, x + width - (radius * 2), y);
                gp.AddArc(x + width - (radius * 2), y, radius * 2, radius * 2, 270, 90);
                gp.AddLine(x + width, y + radius, x + width, y + height - (radius * 2));
                gp.AddArc(x + width - (radius * 2), y + height - (radius * 2), radius * 2, radius * 2, 0, 90);
                gp.AddLine(x + width - (radius * 2), y + height, x + radius, y + height);
                gp.AddArc(x, y + height - (radius * 2), radius * 2, radius * 2, 90, 90);
                gp.AddLine(x, y + height - (radius * 2), x, y + radius);
                gp.AddArc(x, y, radius * 2, radius * 2, 180, 90);
                gp.CloseFigure();
            }
            return gp;
        }


        private void DrawContent(Graphics g)
        {
            Pen darkPen = null;
            Pen lightPen = null;
            darkPen = new Pen(Color.FromArgb(158, 187, 221));
            lightPen = new Pen(Color.FromArgb(255, 255, 255));

            g.DrawLine(darkPen, 7, 29, 200, 30);
            g.DrawLine(lightPen, 7, 29, 200, 30);

            if (darkPen != null)
                darkPen.Dispose();

            if (lightPen != null)
                lightPen.Dispose();
        }

        private void SelectBitmap(Bitmap bmp)
        {
            IntPtr hDC = GetDC(IntPtr.Zero);
            try
            {
                IntPtr hMemDC = CreateCompatibleDC(hDC);
                try
                {
                    IntPtr hBmp = bmp.GetHbitmap(Color.FromArgb(0));
                    try
                    {
                        IntPtr previousBmp = SelectObject(hMemDC, hBmp);
                        try
                        {
                            Point ptDst = new Point(Left, Top);
                            Size size = new Size(bmp.Width, bmp.Height);
                            Point ptSrc = new Point(0, 0);

                            BLENDFUNCTION blend = new BLENDFUNCTION();
                            blend.BlendOp = AC_SRC_OVER;
                            blend.BlendFlags = 0;
                            blend.SourceConstantAlpha = 255;
                            blend.AlphaFormat = AC_SRC_ALPHA;

                            UpdateLayeredWindow(
                                Handle,
                                hDC,
                                ref ptDst,
                                ref size,
                                hMemDC,
                                ref ptSrc,
                                0,
                                ref blend,
                                ULW_ALPHA);
                        }
                        finally
                        {
                            SelectObject(hDC, previousBmp);
                        }
                    }
                    finally
                    {
                        DeleteObject(hBmp);
                    }
                }
                finally
                {
                    DeleteDC(hMemDC);
                }
            }
            finally
            {
                ReleaseDC(IntPtr.Zero, hDC);
            }
        }
        */

        private void AlarmMessageFm_Load(object sender, EventArgs e)
        {


            tmrShow.Start(); // 화면 나타냄

            Terminal t = SystemConfig.TerminalInfo.GetTerminal(m_tid);
            if (t == null) return;

            txtTID.Text = m_tid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');
            txtName.Text = t.Name;
            txtIP.Text = t.IPAddr;
            txtMacAddr.Text = t.MacAddr;
            txtVersion.Text = t.Version;
            txtStatus.Text = t.Status > 0 ? "true" : "false";

            txtBranch.Text = t.Office;
            txtInstallType.Text = t.InstallType == 0 ? MultiLanguage.GetText(MultiLanUnique.TDC_FIXED) : MultiLanguage.GetText(MultiLanUnique.TDC_PORTABLE);
            txtFunction.Text = string.Format("{0}/{1}/{2}", t.FnWork == 1 ? MultiLanguage.GetText(MultiLanUnique.TDS_TIME_ATTENDANCE) : "", t.FnMeal == 1 ? MultiLanguage.GetText(MultiLanUnique.TDS_MEAL) : "", t.FnSchool == 1 ? MultiLanguage.GetText(MultiLanUnique.TDS_SCHOOL) : "");
            txtLocation.Text = t.Place;
            txtTimezone.Text = TimeZoneInfo.FindSystemTimeZoneById(t.tzKeyName).DisplayName;
            string strTemp = "";
            if (t.Type == (int)TerminalType.NORMAL) strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_NORMAL);
            else if (t.Type == (int)TerminalType.MCP040) strTemp = MultiLanguage.GetText(MultiLanUnique.TDS_CONTROLLER);
            else if (t.Type == (int)TerminalType.DUMMY) strTemp = MultiLanguage.GetText(MultiLanUnique.TDC_DUMMY_READER);
            txtType.Text = strTemp;

            m_stopWatching = new System.Diagnostics.Stopwatch();            
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            //loadingCircle1.Visible = true;
            //loadingCircle1.Active = true;
            //SetFreezerInfoDelegate runDelegate = new SetFreezerInfoDelegate(SendRequireTerminalStatus);
            //runDelegate.BeginInvoke(/*contents*/ null, null);

            m_stopWatching.Start();
        }


        /*

        private static ShowTerminalDetailFm g_Fio = null;
        private static string m_strPreviousMessage = "";
         
        /// <summary>
        /// Shows the specified STR message.
        /// </summary>
        /// <param name="strMessage">The STR message.</param>
        public static void Show(string strMessage)
        {
            try
            {
                //                 if (m_strPreviousMessage == strMessage)
                //                     return;
                //                 else
                //                     m_strPreviousMessage = strMessage;


                ShowTerminalDetailFm alarmFm = new ShowTerminalDetailFm();
                g_Fio = alarmFm;

                alarmFm.Show();
                //theNotifio.panel1.Focus();
            }
            catch (Exception exc)
            {
                ;
            }

        }

        /// <summary>
        /// Shows the specified STR message.
        /// </summary>
        /// <param name="strMessage">The STR message.</param>
        /// <param name="nShowTime">The n show time.</param>
        /// <param name="nHideTime">The n hide time.</param>
        public static void Show(string strMessage, int nShowTime, int nHideTime)
        {
            //m_nShowTime = nShowTime;
            //m_nHideTime = nHideTime;

            Show(strMessage);
        }
  




        /// <summary>
        /// Handles the Click event of the label2 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void label2_Click(object sender, EventArgs e)
        {
            CloseWnd();
        }

        private bool m_bFirst = false;

        /// <summary>
        /// Handles the MouseEnter event of the panel1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void panel1_MouseEnter(object sender, EventArgs e)
        {
            //if (!m_bFirst)
            {
                m_bFirst = true;
                this.Opacity = 0.99;
            }
        }

        /// <summary>
        /// Handles the MouseClick event of the panel1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.MouseEventArgs"/> instance containing the event data.</param>
        private void panel1_MouseClick(object sender, MouseEventArgs e)
        {
            CloseWnd();
        }

        /// <summary>
        /// Closes the WND.
        /// </summary>
        private void CloseWnd()
        {
            try
            {
                g_Fio.tmrHide.Stop();
                g_Fio.tmrShow.Stop();
                g_Fio.Close();
                m_strPreviousMessage = string.Empty;
                //g_Fio.Dispose();
                this.Close();
            }
            catch (Exception exec) { }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            CloseWnd();
        }

        private void delayTimer_Tick(object sender, EventArgs e)
        {
            m_delayInterval++;
            if (m_delayInterval > m_delayTime)
            {
                delayTimer.Stop();
                tmrHide.Start();
                m_delayInterval = 0;
            }
        }



        private void ShowTerminalDetailFm_MouseEnter(object sender, EventArgs e)
        {
            m_delayInterval = 0;
        }

        */



        /// <summary>
        /// Handles the Tick event of the tmrHide control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void tmrHide_Tick(object sender, EventArgs e)
        {
            if (this.Opacity > 0.00)
            {
                this.Opacity -= 0.05;
                // this.Location = new Point(this.Location.X - 1, this.Location.Y-1);
            }
            else
            {
                //onClose(Name);               

                this.Close();

                //tmrHide.Stop();
                //CloseWnd();

            }
        }

        System.Diagnostics.Stopwatch m_stopWatching;
        /// <summary>
        /// Handles the Tick event of the tmrShow control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void tmrShow_Tick(object sender, EventArgs e)
        {
            //Beep(512, 300); // 도 0.3초
            if (this.Opacity < 0.99)
            {
                this.Opacity += 0.02;
                //   this.Location = new Point(this.Location.X + 1, this.Location.Y+1);
            }

            if (this.Opacity == 1 && m_stopWatching.ElapsedMilliseconds > 5000)
            {
                tmrShow.Stop();
                //System.Threading.Thread.Sleep(m_delayTime);
                //delayTimer.Start();
                tmrHide.Start();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {

            using (Brush b = new LinearGradientBrush(ClientRectangle, Color.White, BackColor, LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(b, ClientRectangle);
            }
            //using (Pen p = new Pen(Color.FromArgb(118, 118, 118)))
            //{
            //    Rectangle rect = ClientRectangle;
            //    rect.Width--;
            //    rect.Height--;
            //    e.Graphics.DrawRectangle(p, rect);              
            //}

            using (Pen p = new Pen(Color.FromArgb(158, 187, 221)))
            {
                e.Graphics.DrawLine(p, 20, 196, this.Size.Width - 20, 196);
            }
            using (Pen p = new Pen(Color.FromArgb(255, 255, 255)))
            {
                e.Graphics.DrawLine(p, 20, 197, this.Size.Width - 20, 197);
            }

        }

        private void ShowTerminalDetailFm_MouseDown(object sender, MouseEventArgs e)
        {
            mouse_offset = new Point(-e.X, -e.Y);
        }

        private void ShowTerminalDetailFm_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Point mousePos = Control.MousePosition;
                mousePos.Offset(mouse_offset.X, mouse_offset.Y);
                Location = mousePos;
            }
        }

        private void SendRequireTerminalStatus()
        {

        }

        private void ptbClose_Click(object sender, EventArgs e)
        {
            //onClose(Name);          
            this.Close();

        }

        private void ShowTerminalDetailFm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                tmrShow.Dispose();
                tmrHide.Dispose();
                this.Close();
            }

        }

        private void ShowTerminalDetailFm_MouseEnter(object sender, EventArgs e)
        {
            this.Opacity = 1;
            tmrHide.Stop();
        }

        private void ShowTerminalDetailFm_MouseLeave(object sender, EventArgs e)
        {
            tmrHide.Start();
        }
    }
}

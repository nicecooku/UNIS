/*
 * [2015-06-01]
 * 동적인 움직임 Thread -> Timer 로 변경
 * 
 * */
using System;
using System.Drawing;
using System.Windows.Forms;
using unis.datamodel;
using unis.common;
using System.Threading;

namespace unis.controls
{
    public partial class ucMainBtn : UserControl
    {
        public delegate void ClickDelegate(MainClassType type);
        public event ClickDelegate onClick;

        public delegate void CtrEnterDelegate(string name);
        public event CtrEnterDelegate onEnter;


        public MainClassType Type;
        private string m_strFontName;

        bool isCtrlEnter = false;
        //Thread m_movingThread;
        private Point m_lblLocation;

        int m_nMoving = 0;
        int m_nHeight = 0;
        float m_fontSize = 9F;

        /// <summary>
        /// 기본 텍스트
        /// </summary>
        private string m_text;

        #region Initialize
        public ucMainBtn()
        {
            InitializeComponent();

            //this.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, true);

            m_strFontName = this.Font.Name;
        }
        private void ucMainBtn_Load(object sender, EventArgs e)
        {
            InitControlText();
            UpdateImage(0);

            //lblText.Location = new Point((this.Width / 2) - (lblText.Width / 2), lblText.Location.Y);
            m_lblLocation = this.lblText.Location;
        }


        public void InitControlText()
        {
            switch (Type)
            {
#if _UNIS_BASIC
                case MainClassType.Monitor:
                    m_text = lblText.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MONITOR);
                    break;
                case MainClassType.Terminal:
                    m_text = lblText.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL);
                    break;
                case MainClassType.Employee:
                    m_text = lblText.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_USER);
                    break;
                case MainClassType.Visitor:
                    m_text = lblText.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_VISITOR);
                    break;
                case MainClassType.Access:
                    m_text = lblText.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_ACCESS);
                    break;
                case MainClassType.TimeAndAttendance:
                    m_text = lblText.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TNA);
                    break;
                case MainClassType.Meal:
                    m_text = lblText.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MEAL);
                    break;
                default:
                    m_text = lblText.Text = "";
                    break;
#else
                case MainClassType.Monitor:
                    m_text = lblText.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MONITOR);
                    break;
                case MainClassType.Terminal:
                    m_text = lblText.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL);
                    break;
                case MainClassType.Employee:
                    m_text = lblText.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_USER);
                    break;
                case MainClassType.Visitor:
                    m_text = lblText.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_VISITOR);
                    break;
                case MainClassType.Blacklist:
                    m_text = lblText.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_BLACKLIST);
                    break;
                case MainClassType.Access:
                    m_text = lblText.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_ACCESS);
                    break;
                case MainClassType.Location:
                    m_text = lblText.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_LOCATION);
                    break;
                case MainClassType.TimeAndAttendance:
                    m_text = lblText.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TNA);
                    break;
                case MainClassType.Meal:
                    m_text = lblText.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MEAL);
                    break;
                default:
                    m_text = lblText.Text = "";
                    break;
#endif
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mv">0 : Leave, 1: Enter</param>
        private void UpdateImage(int mv)
        {
            if (mv == 0) // leave
            {
#if _UNIS_BASIC
                switch (Type)
                {
                    case MainClassType.Monitor:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_monitoring;
                        break;
                    case MainClassType.Terminal:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_terminal_basic;
                        break;
                    case MainClassType.Employee:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_user_basic;
                        break;
                    case MainClassType.Visitor:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_visitor_basic;
                        break;
                    case MainClassType.Access:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_accesscontrol;
                        break;
                    case MainClassType.TimeAndAttendance:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_tna;
                        break;
                    case MainClassType.Meal:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_meal_basic;
                        break;
                    default:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.sample;
                        break;
                }
#else
                switch (Type)
                {
                    case MainClassType.Monitor:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_monitoring;
                        break;
                    case MainClassType.Terminal:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_terminal;
                        break;
                    case MainClassType.Employee:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_user;
                        break;
                    case MainClassType.Visitor:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_visitor;
                        break;
                    case MainClassType.Blacklist:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blacklist;
                        break;
                    case MainClassType.Access:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_accesscontrol;
                        break;
                    case MainClassType.Location:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_locationmap;
                        break;
                    case MainClassType.TimeAndAttendance:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_tna;
                        break;
                    case MainClassType.Meal:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_meal;
                        break;
                    default:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.sample;
                        break;
                }
#endif
            }
            else if (mv == 1) // enter
            {
#if _UNIS_BASIC
                switch (Type)
                {
                    case MainClassType.Monitor:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_monitoring_enter;
                        break;
                    case MainClassType.Terminal:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_terminal_enter_basic;
                        break;
                    case MainClassType.Employee:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_user_enter_basic;
                        break;
                    case MainClassType.Visitor:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_visitor_enter_basic;
                        break;
                    case MainClassType.Access:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_accesscontrol_enter;
                        break;
                    case MainClassType.TimeAndAttendance:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_tna_enter;
                        break;
                    case MainClassType.Meal:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_meal_enter;
                        break;
                    default:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.sample;
                        break;
                }
#else
                switch (Type)
                {
                    case MainClassType.Monitor:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_monitoring_enter;
                        break;
                    case MainClassType.Terminal:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_terminal_enter;
                        break;
                    case MainClassType.Employee:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_user_enter;
                        break;
                    case MainClassType.Visitor:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_visitor_enter;
                        break;
                    case MainClassType.Blacklist:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blacklist_enter;
                        break;
                    case MainClassType.Access:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_accesscontrol_enter;
                        break;
                    case MainClassType.Location:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_locationmap_enter;
                        break;
                    case MainClassType.TimeAndAttendance:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_tna_enter;
                        break;
                    case MainClassType.Meal:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.bt_meal_enter;
                        break;
                    default:
                        this.BackgroundImage = global::unis.presentation.Properties.Resources.sample;
                        break;
                }
#endif
            }

        }

        public void InitFont(Font font)
        {
            m_strFontName = font.Name;
            //lblText.Font = new System.Drawing.Font(m_strFontName, 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            lblText.Font = font;
            //lblText.AutoSize = true;
            //lblText.Location = new Point(2, this.Size.Height - lblText.Size.Height - 2);
            //lblText.Size = new Size(this.Width, font.Height * 2.5);
        }

        public void SetText(string txt)
        {
            lblText.Text = txt;
        }

        public void InitControl()
        {
            isCtrlEnter = false;
            try
            {
                timer_slide.Stop();
                UpdateImage(0);
                //lblText.Location = new Point(2, this.Height - lblText.Height - 2);
                lblText.Location = m_lblLocation;
                lblText.Text = m_text;
                //lblText.Font = new System.Drawing.Font(m_strFontName, 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            }
            catch { }
        }

        #endregion

        private void ucMainBtn_MouseEnter(object sender, EventArgs e)
        {
            if (isCtrlEnter) return;
            if (onEnter != null) onEnter(this.Name);

            UpdateImage(1);

            try
            {
                //if (m_movingThread != null && m_movingThread.IsAlive)
                //{
                //    m_movingThread.Abort();
                //}
                this.lblText.Location = m_lblLocation;

                //m_movingThread = new Thread(new ThreadStart(Moving));
                //m_movingThread.Start();
                m_nMoving = 0;
                m_fontSize = 9F;
                m_nHeight = (this.lblText.Location.Y + this.lblText.Size.Height / 2) - (this.Size.Height / 2);
                timer_slide.Start();

                isCtrlEnter = true;
            }
            catch { }

        }

        //private void lblText_MouseEnter(object sender, EventArgs e)
        //{
        //    if (isCtrlEnter) return;
        //    if (onEnter != null) onEnter(this.Name);

        //    UpdateImage(1);
        //    try
        //    {
        //        //if (m_movingThread != null && m_movingThread.IsAlive)
        //        //    m_movingThread.Abort();
        //        this.lblText.Location = m_lblLocation;

        //        //m_movingThread = new Thread(new ThreadStart(Moving));
        //        //m_movingThread.Start();
        //        m_nMoving = 0;
        //        m_fontSize = 9F;
        //        m_nHeight = (this.lblText.Location.Y + this.lblText.Size.Height / 2) - (this.Size.Height / 2);
        //        timer_slide.Start();

        //        isCtrlEnter = true;
        //    }
        //    catch { }
        //}

        private void ucMainBtn_MouseLeave(object sender, EventArgs e)
        {
            if (MouseLocationIsInSide()) return;
            isCtrlEnter = false;
            isMouseDown = false;

            UpdateImage(0);
            try
            {
                //if (m_movingThread != null && m_movingThread.IsAlive)
                //    m_movingThread.Abort();
                timer_slide.Stop();
                lblText.Location = m_lblLocation; //new Point(0, this.Size.Height - lblText.Size.Height - 5);
                //lblText.Font = new System.Drawing.Font(m_strFontName, 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
                lblText.Text = m_text;
            }
            catch { }
        }

        //private void lblText_MouseLeave(object sender, EventArgs e)
        //{
        //    if (MouseLocationIsInSide()) return;
        //    isCtrlEnter = false;
        //    isMouseDown = false;

        //    UpdateImage(0);
        //    try
        //    {
        //        //if (m_movingThread != null && m_movingThread.IsAlive)
        //        //    m_movingThread.Abort();
        //        timer_slide.Stop();
        //        lblText.Location = m_lblLocation; //new Point(0, this.Size.Height - lblText.Size.Height - 5);
        //        //lblText.Font = new System.Drawing.Font(m_strFontName, 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
        //        lblText.Text = m_text;
        //    }
        //    catch { }
        //}

        private void ucMainBtn_MouseClick(object sender, MouseEventArgs e)
        {
            UpdateImage(0);
            try
            {
                //if (m_movingThread != null && m_movingThread.IsAlive)
                //    m_movingThread.Abort();
                lblText.Location = m_lblLocation; //new Point(0, this.Size.Height - lblText.Size.Height - 5);
                //lblText.Font = new System.Drawing.Font(m_strFontName, 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            }
            catch { }

            isCtrlEnter = false;
            isMouseDown = false;

            if (onClick != null)
                onClick(Type);
        }

        private void ucMainBtn_Resize(object sender, EventArgs e)
        {
            lblText.Size = new Size(this.Width - 4, lblText.Size.Height);
            lblText.Location = new Point(2, this.Size.Height - lblText.Size.Height - 2);

        }

        void Moving()
        {
            float fontSize = 9F;

            //while (iMoving > 0)
            //{
            //    Point p = lblText.Location;
            //    if (iMoving > 30)
            //        p.Y -= 1;
            //    else
            //        p.Y -= 2;
            //    this.SafeInvoke(l => lblText.Location = p);
            //    iMoving -= 2;
            //    if (fontSize < 11)
            //        fontSize += 0.1F;
            //    Font fnt = new System.Drawing.Font(m_strFontName, fontSize, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            //    lblText.Font = fnt;
            //    Thread.Sleep(iMoving > 30 ? iMoving / 15 : 1);
            //}

            int iMoving = 0;
            int nHeight = (this.lblText.Location.Y + this.lblText.Size.Height / 2) - (this.Size.Height / 2);
            while (iMoving < nHeight)
            {
                int nSpeed = iMoving / 3;
                if (nSpeed < 1) nSpeed = 1;
                else if (iMoving + nSpeed > nHeight)
                    nSpeed = nHeight - iMoving;

                Point p = lblText.Location;
                p.Y -= nSpeed;
                this.SafeInvoke(l => lblText.Location = p);

                if (fontSize < 11)
                    fontSize += 0.1F;
                //Font fnt = new System.Drawing.Font(m_strFontName, fontSize, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
                //lblText.Font = fnt;

                iMoving += nSpeed;
                Thread.Sleep(1);
            }


        }

        private bool MouseLocationIsInSide()
        {
            int mX = Control.MousePosition.X;
            int mY = Control.MousePosition.Y;

            int nX = this.Location.X;
            int nY = this.Location.Y;

            Point p = new Point();
            Point ctrPoint = PointToScreen(p);
            int nWidth = ctrPoint.X + this.Size.Width;
            int nHeight = ctrPoint.Y + this.Size.Height;

            if (mX > ctrPoint.X && mX < nWidth && mY > ctrPoint.Y && mY < nHeight)
                return true;

            return false;
        }



        private void timer_slide_Tick(object sender, EventArgs e)
        {
            int nSpeed = m_nMoving / 2;
            if (nSpeed < 1) nSpeed = 1;
            else if (m_nMoving + nSpeed > m_nHeight)
                nSpeed = m_nHeight - m_nMoving;

            Point p = lblText.Location;
            p.Y -= nSpeed;
            lblText.Location = p;

            if (m_fontSize < 11)
                m_fontSize += 0.1F;
            //Font fnt = new System.Drawing.Font(m_strFontName, m_fontSize, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            //lblText.Font = fnt;

            m_nMoving += nSpeed;

            if (m_nMoving >= m_nHeight)
            {
                timer_slide.Stop();

                switch (Type)
                {
                    case MainClassType.Terminal:
                        lblText.Text = m_text + Environment.NewLine + SystemConfig.TerminalInfo.Count.ToString();
                        break;
                    case MainClassType.Employee:
                        lblText.Text = m_text + Environment.NewLine + SystemConfig.UserInfo.GetUsers(0, 1).Count.ToString();
                        break;
                    case MainClassType.Visitor:
                        lblText.Text = m_text + Environment.NewLine + SystemConfig.VisitorInfo.Count.ToString();
                        break;
                    case MainClassType.Blacklist:
                        lblText.Text = m_text + Environment.NewLine + SystemConfig.UserInfo.GetUsers(1).Count.ToString();
                        break;
                    case MainClassType.Access:
                        {
                            int nCount = SystemConfig.AccessInfo.Count - 1;
                            if (nCount < 0) nCount = 0;
                            lblText.Text = m_text + Environment.NewLine + nCount.ToString();
                        }
                        break;
                    case MainClassType.Location:
                        {
                            int nCount = SystemConfig.MapImgs.Count - 1;
                            if (nCount < 0) nCount = 0;
                            lblText.Text = m_text + Environment.NewLine + nCount.ToString();
                        }
                        break;
                    case MainClassType.TimeAndAttendance:
                        {//lblText.Text = m_text + Environment.NewLine + SystemConfig.WorkTypeInfo.Count().ToString();
                            int nCount = SystemConfig.WorkTypeInfo.Count - 1;
                            if (nCount < 0) nCount = 0;
                            lblText.Text = m_text + Environment.NewLine + nCount.ToString();
                        }
                        break;
                    case MainClassType.Meal:
                        {//lblText.Text = m_text + Environment.NewLine + SystemConfig.MealTypeInfo.Count().ToString();
                            int nCount = SystemConfig.MealTypeInfo.Count - 1;
                            if (nCount < 0) nCount = 0;
                            lblText.Text = m_text + Environment.NewLine + nCount.ToString();
                        }
                        break;
                }


            }
        }

        bool isMouseDown = false;
        private void ucMainBtn_MouseDown(object sender, MouseEventArgs e)
        {
            isMouseDown = true;
        }

        private void ucMainBtn_MouseUp(object sender, MouseEventArgs e)
        {
            if (!MouseLocationIsInSide())
            {
                isMouseDown = false;
                return;
            }

            if (isMouseDown)
                ucMainBtn_MouseClick(sender, e);


        }




    }
}

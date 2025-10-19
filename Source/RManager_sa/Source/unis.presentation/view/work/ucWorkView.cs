using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.controls;
using unis.datamodel;
using unis.common;


using System.Runtime.InteropServices;
namespace unis.presentation.view.work
{
    public partial class ucWorkView : UserControl, IBasicStyle
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        //public delegate void UpdateDelegate(MainClassType type, JOB info, int id);
        //public event UpdateDelegate onUpdate;

        CalanderPanel m_calanderPnl;
        CalanderYoilPanel m_calanderYoilPanel;


        //[DllImport("RManagerDlg.dll", CallingConvention = CallingConvention.StdCall)]
        //public static extern uint RMGRAPI_SetSpecialShiftDlg();

        [DllImport("RNativeLib.dll", CallingConvention = CallingConvention.StdCall)]
        public static extern uint RNativeAPI_TransWorkResultDlg();

        //[DllImport("RManagerDlg.dll", CallingConvention = CallingConvention.StdCall)]
        //public static extern uint RMGRAPI_INIT(int nLan, byte[] ipArr, int port);

        //[DllImport("RManagerDlg.dll", CallingConvention = CallingConvention.StdCall)]
        //public static extern uint RMGRAPI_EXIT();


        //PoperContainer m_popSetWorkButton;//the container... which displays previous user control as a context poped up menu

        public ucWorkView()
        {
            InitializeComponent();

            #region Initailze Calander
            // 달력 컨트롤 초기화
            DateTime now = DateTime.Now;
            m_calanderPnl = new CalanderPanel(MainClassType.TimeAndAttendance);
            m_calanderPnl.Dock = DockStyle.Fill;
            m_calanderPnl.setRowColumns(6/*GetRowCount(now)*/, 7);  //컬럼이 7개 로우가 6개 설정
            m_calanderPnl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(59)))), ((int)(((byte)(70)))));
            pnlCalendar.Controls.Add(m_calanderPnl);
            m_calanderPnl.setMonth(now);
            
            m_calanderYoilPanel = new CalanderYoilPanel();
            m_calanderYoilPanel.Dock = DockStyle.Fill;
            m_calanderYoilPanel.setRowColumns(7);  //컬럼이 7개 로우가 6개 설정
            pnlDayOfWeek.Controls.Add(m_calanderYoilPanel);
            m_calanderYoilPanel.setText();

            this.lblYear.Text = string.Format("{0}, {1}", Common.GetMonthStr(now.Month), now.Year);
            #endregion

            //if (m_setWorkMenu == null)
            //{
            //    m_setWorkMenu = new SetWorkMenuFm();
            //    m_setWorkMenu.onUpdate += new SetWorkMenuFm.UpdateDelegate(setEmpWork_onUpdate);
            //}
            //if (m_procWorkMenu == null)
            //{
            //    m_procWorkMenu = new ProcWorkMenuFm();
            //}
            //if (m_procWorkSummaryMenu == null)
            //{
            //    m_procWorkSummaryMenu = new ProcWorkSummaryMenuFm();
            //}

            byte[] ipArr = new byte[4];
            string[] chArr = SystemConfig.RemoteConfig.Connection.UDBServerIP.Split('.');
            ipArr[0] = Convert.ToByte(chArr[0]);
            ipArr[1] = Convert.ToByte(chArr[1]);
            ipArr[2] = Convert.ToByte(chArr[2]);
            ipArr[3] = Convert.ToByte(chArr[3]);
            //RMGRAPI_INIT(SystemConfig.RemoteConfig.General.Language, ipArr, SystemConfig.RemoteConfig.Connection.UDBServerPort);
            

        }


        #region IBasicStyle 멤버

        public void InitControlText()
        {
            lblTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TNA);

            btnSetWork.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETTING_TA);
            btnSpecialShift.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_SPECIAL_SHIFT);
            btnProcWork.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MANAGEMENT_ATTEND);
            btnWorkState.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_WORK_STATE);
            btnExceptResult.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_EXCEPT_RECORD);
            btnWorkSummary.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TNA_SUMMARY_MNG);
            //btnSendResult.Visible = false;
            btnSendResult.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TRANS_WORK_RESULT);


            m_calanderYoilPanel.setText();
            btnDownYear.Text = "<<";
            btnDownMonth.Text = "<";
            btnUpYear.Text = ">>";
            btnUpMonth.Text = ">";

            SetWorkMenu.InitControlText();
            ProcWorkMenu.InitControlText();
            ProcWorkSummaryMenu.InitControlText();
        }

        public void InitFont(Font font)
        {
            this.Font = font;
            pnlTop.Font = font;
            pnlCalendar.Font = font;

            lblTitle.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                    lblTitle.Font.Size, font.Bold ? FontStyle.Bold : FontStyle.Regular);

            btnSetWork.Font = font;
            btnSpecialShift.Font = font;
            btnProcWork.Font = font;
            btnWorkState.Font = font;
            btnExceptResult.Font = font;
            btnWorkSummary.Font = font;
            btnSendResult.Font = font;

            lblYear.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                    lblYear.Font.Size, FontStyle.Regular);
            //lblYear.Font = font;

            SetWorkMenu.InitFont(this.Font);
            ProcWorkMenu.InitFont(this.Font);
            ProcWorkSummaryMenu.InitFont(this.Font);


            // 위치 지정
            btnSendResult.Location = new Point(pnlTop.Width - btnSendResult.Size.Width - 60, 20);
            //btnWorkSummary.Location = new Point(btnSendResult.Location.X - btnWorkSummary.Size.Width - 20, 20);
            btnWorkSummary.Location = new Point(btnSendResult.Location.X - btnWorkSummary.Size.Width - 20, 20);
            btnExceptResult.Location = new Point(btnWorkSummary.Location.X - btnExceptResult.Size.Width - 20, 20);
            btnWorkState.Location = new Point(btnExceptResult.Location.X - btnWorkState.Size.Width - 20, 20);
            btnProcWork.Location = new Point(btnWorkState.Location.X - btnProcWork.Size.Width - 20, 20);
            btnSpecialShift.Location = new Point(btnProcWork.Location.X - btnSpecialShift.Size.Width - 20, 20);
            btnSetWork.Location = new Point(btnSpecialShift.Location.X - btnSetWork.Size.Width - 20, 20);

            pnlTop.Invalidate();
        }

        public void InitData()
        {
            SetWorkMenu.InitData();
            ProcWorkMenu.InitData();
            ProcWorkSummaryMenu.InitData();

            if (SystemConfig.RemoteConfig.General.MenuCollapsed)
                btnShwoSlideMenu.Visible = true;
            else
                btnShwoSlideMenu.Visible = false;
        }

        public void Destroy()
        {
            //RMGRAPI_EXIT();

            SetWorkMenu.Destroy();
            ProcWorkMenu.Destroy();
            ProcWorkSummaryMenu.Destroy();
        }
        #endregion

        #region Calander event

        /// <summary>
        /// 달력 컨트롤 카운트 다시 계산
        /// </summary>
        public void RefreshCount()
        {
            m_calanderPnl.RefreshCount();
        }

        private int GetRowCount(DateTime DayNow)
        {
            DateTime Start = new DateTime(DayNow.Year, DayNow.Month, 1);  //그달이 시작하는 날을 지정해준다(항상 1일부터시작)
            int End = DateTime.DaysInMonth(DayNow.Year, DayNow.Month);    //그달의 맨 마지막 날을 알아온다
            int week = (int)Start.DayOfWeek;                        //그달의 시작하는 요일을알아온다(0:Sunday,1:Monday,2:Tuesday ~ 6:Saturday)
            int weekCnt = (int)Math.Floor((double)(End / 7));       //그달의 맨 마지막 요일에서 일주일로 나눈 몫을 가지고 온다
            int modNum = End % 7;                                   //그달의 맨 마지막 요일에서 일주일로 나눈 나머지 값을 가지고 온다.
            int RowNum = 0;


            // 첫주가 Sunday 부터 시작하지 않을경우
            if (week != 0)
            {
                if ((week + modNum) <= 7)
                    //시작하는 주의 요일 값과 나머지 값을 더해서 7 이하일 경우에는 기존 주 값에 1값을 더해준다
                    RowNum = weekCnt + 1;
                else
                    //시작하는 주의 요일 값과 나머지 값을 더해서 7 이상일때는 기존 주에 2를 더해준다.
                    RowNum = weekCnt + 2;
            }
            else
            {
                // 첫주가 Sunday 부터 시작할 경우
                if (modNum != 0)
                    //나머지 값이 0 이상일때는 1만더해준다
                    RowNum = weekCnt + 1;
                else
                    //나머지 값이 0 일때는 Sunday 부터 시작하는 2월달이다
                    RowNum = weekCnt;
            }
            return RowNum;
        }

        private void uMain_SizeChanged(object sender, EventArgs e)
        {
            if (m_calanderYoilPanel != null)
                m_calanderYoilPanel.setText();

            //             m_calanderYoilPanel.Refresh();
            //             m_calanderPnl.Refresh();

        }


        private void btnDownYear_Click(object sender, EventArgs e)
        {
            string[] strMY = lblYear.Text.Split(',');
            DateTime tmpDate = DateTime.Parse(string.Format("{0}-{1}", Common.GetMonthInt(strMY[0]), strMY[1]));
            DateTime DownDate = new DateTime(tmpDate.Year - 1, tmpDate.Month, tmpDate.Day);

            this.lblYear.Text = string.Format("{0}, {1}", Common.GetMonthStr(DownDate.Month), DownDate.Year);
            m_calanderPnl.setMonth(DownDate);
        }

        private void btnDownMonth_Click(object sender, EventArgs e)
        {
            string[] strMY = lblYear.Text.Split(',');
            DateTime tmpDate = DateTime.Parse(string.Format("{0}-{1}", Common.GetMonthInt(strMY[0]), strMY[1]));
            DateTime DownDate;
            if (tmpDate.Month > 1)
                DownDate = new DateTime(tmpDate.Year, tmpDate.Month - 1, 1);
            //DownDate = new DateTime(tmpDate.Year, tmpDate.Month - 1, tmpDate.Day);
            else
                DownDate = new DateTime(tmpDate.Year - 1, 12, 1);
            //DownDate = new DateTime(tmpDate.Year - 1, 12, tmpDate.Day);

            this.lblYear.Text = string.Format("{0}, {1}", Common.GetMonthStr(DownDate.Month), DownDate.Year);
            m_calanderPnl.setMonth(DownDate);

            monthCalendar1.Visible = false;
        }

        private void btnUpMonth_Click(object sender, EventArgs e)
        {
            string[] strMY = lblYear.Text.Split(',');
            DateTime tmpDate = DateTime.Parse(string.Format("{0}-{1}", Common.GetMonthInt(strMY[0]), strMY[1]));
            DateTime UpDate;
            if (tmpDate.Month < 12)
                UpDate = new DateTime(tmpDate.Year, tmpDate.Month + 1, tmpDate.Day);
            else
                UpDate = new DateTime(tmpDate.Year + 1, 1, tmpDate.Day);

            this.lblYear.Text = string.Format("{0}, {1}", Common.GetMonthStr(UpDate.Month), UpDate.Year);
            m_calanderPnl.setMonth(UpDate);

            monthCalendar1.Visible = false;
        }

        private void btnUpYear_Click(object sender, EventArgs e)
        {
            string[] strMY = lblYear.Text.Split(',');
            DateTime tmpDate = DateTime.Parse(string.Format("{0}-{1}", Common.GetMonthInt(strMY[0]), strMY[1]));
            DateTime UpDate = new DateTime(tmpDate.Year + 1, tmpDate.Month, tmpDate.Day);

            this.lblYear.Text = string.Format("{0}, {1}", Common.GetMonthStr(UpDate.Month), UpDate.Year);
            m_calanderPnl.setMonth(UpDate);
        }

        #endregion

        #region Button Event
        //public SetWorkMenuFm m_setWorkMenu;        
        private void btnSetWork_MouseEnter(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_set)
            {                
                return;
            }

            ProcWorkMenu.Hide();
            ProcWorkSummaryMenu.Hide();

            if (this.Width < btnSetWork.Location.X + SetWorkMenu.Width)
                SetWorkMenu.Location = new Point(this.Width - SetWorkMenu.Width - 30, btnSetWork.Location.Y + 30);
            else
                SetWorkMenu.Location = new Point(btnSetWork.Location.X - 30, btnSetWork.Location.Y + 30);
            SetWorkMenu.ShowMenu();
        }

        private void btnSetWork_MouseLeave(object sender, EventArgs e)
        {
            SetWorkMenu.HideMenu();
        }

        //public ProcWorkMenuFm m_procWorkMenu;
        private void btnProcWork_MouseEnter(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_work)
            {
                return;
            }

            SetWorkMenu.Hide();
            ProcWorkSummaryMenu.Hide();

            if (this.Width < btnProcWork.Location.X + ProcWorkMenu.Width)
                ProcWorkMenu.Location = new Point(this.Width - ProcWorkMenu.Width - 30, btnProcWork.Location.Y + 30);
            else
                ProcWorkMenu.Location = new Point(btnProcWork.Location.X - 30, btnProcWork.Location.Y + 30);
            ProcWorkMenu.ShowMenu();
        }

        private void btnProcWork_MouseLeave(object sender, EventArgs e)
        {
            ProcWorkMenu.HideMenu();
        }

        //public ProcWorkSummaryMenuFm m_procWorkSummaryMenu;
        private void btnWorkSummary_MouseEnter(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_summary)
            {
                return;
            }

            //m_setWorkMenu.Hide();
            //m_procWorkMenu.Hide();
            //m_procWorkSummaryMenu.Hide();

            //m_procWorkSummaryMenu.m_Position = btnWorkSummary.Location;
            //m_procWorkSummaryMenu.m_nBtnWidth = btnWorkSummary.Width;
            //m_procWorkSummaryMenu.Show();
            //m_procWorkSummaryMenu.ShowMenu();

            SetWorkMenu.Hide();
            ProcWorkMenu.Hide();

            if (this.Width < btnWorkSummary.Location.X + ProcWorkSummaryMenu.Width)
                ProcWorkSummaryMenu.Location = new Point(this.Width - ProcWorkSummaryMenu.Width - 30, btnWorkSummary.Location.Y + 30);
            else
                ProcWorkSummaryMenu.Location = new Point(btnWorkSummary.Location.X - 30, btnWorkSummary.Location.Y + 30);
            ProcWorkSummaryMenu.ShowMenu();
        }

        private void btnWorkSummary_MouseLeave(object sender, EventArgs e)
        {
            ProcWorkSummaryMenu.HideMenu();
        }

        // ----------------------------------- Menu ----------------------------------- //

        /*
        WorkView.onMessageHandler += new WorkView.onMessageHandler(WorkView_onMessageHandler);

        void WorkView_onMessageHandler(MainClassType type, SubClassType subMenu)
        {

        }
        */

        //void setEmpWork_onUpdate(JOB info, int id)
        //{
        //    if (onUpdate != null)
        //        onUpdate(MainClassType.Employee, info, id);
        //}



        void btnProcEmployeeWork_MouseClick(object sender, MouseEventArgs e)
        {
            ProcEmployeeWorkFm procEmployeeWork = new ProcEmployeeWorkFm();
            procEmployeeWork.ShowDialog(this);
        }

        #endregion


        private void btnHome_Click(object sender, EventArgs e)
        {
            MainControl.ChangeView(MainClassType.Main, 0);
        }

        private void btnSetWork_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_set)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SETTING_TA));
                return;
            }

            btnSetWork_MouseEnter(this, new EventArgs());
        }

        private void btnWorkState_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_outWorkState)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_WORK_STATE));
                return;
            }

            SearchWorkStateFm dlg = new SearchWorkStateFm();
            dlg.ShowDialog(this);
        }

        private void btnProcWork_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_work)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_MANAGEMENT_ATTEND));
                return;
            }

            btnProcWork_MouseEnter(this, new EventArgs());
        }

        private void btnExceptResult_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_outExceptRecord)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_EXCEPT_RECORD));
                return;
            }
            SearchExceptRecordFm dlg = new SearchExceptRecordFm();
            dlg.ShowDialog(this);
        }

        private void btnSpecialShift_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_special)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_SET_SPECIAL_SHIFT));
                return;
            }
            //RMGRAPI_SetSpecialShiftDlg();

            SetSpecialShiftFm dlg = new SetSpecialShiftFm();
            dlg.ShowDialog();
        }

        private void btnWorkSummary_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_summary)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_TNA_SUMMARY_MNG));
                return;
            }
            btnWorkSummary_MouseEnter(this, new EventArgs());
        }

        private void btnSendResult_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Tna_sendResult) // 권한 체크(근태 등록 권한)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_TRANS_WORK_RESULT));
                return;
            }

            //RNativeAPI_TransWorkResultDlg();

            TransWorkResultFm dlg = new TransWorkResultFm();
            dlg.ShowDialog();
        }



        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {
            Brush oSeparation1Brush = new SolidBrush(Color.FromArgb(87, 78, 71));
            Brush oSeparation2Brush = new SolidBrush(Color.FromArgb(160, 152, 141));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnSetWork.Location.X + btnSetWork.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnSetWork.Location.X + btnSetWork.Size.Width + 11, 22, 1, 12));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnSpecialShift.Location.X + btnSpecialShift.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnSpecialShift.Location.X + btnSpecialShift.Size.Width + 11, 22, 1, 12));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnProcWork.Location.X + btnProcWork.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnProcWork.Location.X + btnProcWork.Size.Width + 11, 22, 1, 12));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnWorkState.Location.X + btnWorkState.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnWorkState.Location.X + btnWorkState.Size.Width + 11, 22, 1, 12));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnExceptResult.Location.X + btnExceptResult.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnExceptResult.Location.X + btnExceptResult.Size.Width + 11, 22, 1, 12));

            e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnWorkSummary.Location.X + btnWorkSummary.Size.Width + 10, 22, 1, 12));
            e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnWorkSummary.Location.X + btnWorkSummary.Size.Width + 11, 22, 1, 12));

            //e.Graphics.FillRectangle(oSeparation1Brush, new Rectangle(btnSendResult.Location.X + btnSendResult.Size.Width + 10, 22, 1, 12));
            //e.Graphics.FillRectangle(oSeparation2Brush, new Rectangle(btnSendResult.Location.X + btnSendResult.Size.Width + 11, 22, 1, 12));


            Brush oTopTitleBrush = new SolidBrush(Color.FromArgb(50, 153, 153, 154));
            e.Graphics.FillRectangle(oTopTitleBrush, new Rectangle(0, 0, 200, this.pnlTop.Height));
            //e.Graphics.FillRectangle(oTopTitleBrush, new Rectangle(0, 0, btnHome.Width + lblTitle.Width + 10, this.pnlTop.Height));
        }

        private void btnShwoSlideMenu_Click(object sender, EventArgs e)
        {
            MainControl.ShowSlideMenu();
        }

        private void lblYear_Click(object sender, EventArgs e)
        {
            if (monthCalendar1.Visible)
                monthCalendar1.Visible = false;
            else
                monthCalendar1.Visible = true;
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            //this.lblYear.Text = string.Format("{0}, {1}", Common.GetMonthStr(e.Start.Month), e.Start.Year);

            //m_calanderPnl.setMonth(e.Start);

            //monthCalendar1.Visible = false;
        }

        private void monthCalendar1_DateSelected(object sender, DateRangeEventArgs e)
        {
            this.lblYear.Text = string.Format("{0}, {1}", Common.GetMonthStr(e.Start.Month), e.Start.Year);
            m_calanderPnl.setMonth(e.Start);

            monthCalendar1.Visible = false;
        }

        private void ucWorkView_Resize(object sender, EventArgs e)
        {
            tableMain.Location = new Point(0, pnlTop.Height);
            tableMain.Size = new Size(this.Width, this.Height - pnlTop.Height);

            pnlDayOfWeek.Location = new Point(2, 1);
            pnlDayOfWeek.Size = new Size(this.pnlMain.Width - 4, 40);
            pnlCalendar.Location = new Point(2, pnlDayOfWeek.Height - 2);
            pnlCalendar.Size = new Size(this.pnlMain.Width - 4, this.pnlMain.Height - pnlDayOfWeek.Height - 3);

            pnlYoil.Location = new Point((pnlSkipCalendar.Width / 2) - (pnlYoil.Width / 2), (pnlSkipCalendar.Height / 2) - (pnlYoil.Height / 2));
            
            SetWorkMenu.Hide();
            ProcWorkMenu.Hide();
            ProcWorkSummaryMenu.Hide();


            monthCalendar1.Location = new Point(pnlYoil.Location.X - 5, pnlYoil.Location.Y + pnlTop.Height + pnlYoil.Height);
        }

      

       

        


















    }
}

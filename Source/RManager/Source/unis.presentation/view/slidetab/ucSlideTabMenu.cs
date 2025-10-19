/*
 * Size 220, y
 * */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.datamodel;
using unis.common;
using unis.presentation.view.setting;
using unis.presentation.view.menu;
using unis.socket;
using unis.socket.client;
using System.Threading;

namespace unis.presentation.view
{
    public partial class ucSlideTabMenu : UserControl, IBasicStyle
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        public delegate void CloseFormHandler();
        public event CloseFormHandler onClose;

        //public delegate void ChangeMainClassHandler(MainClassType type, int subMenu);
        //public event ChangeMainClassHandler onChangeMainControl;

        //public delegate void ChangeEnvirenmentsHandler();
        //public event ChangeEnvirenmentsHandler onChangeEnvirenments;


        #region Context Menu
        /*
         * private System.Windows.Forms.ContextMenuStrip ctmMain;
        private System.Windows.Forms.ToolStripMenuItem mnuSystem;
        private System.Windows.Forms.ToolStripMenuItem mnuChangeMasterPwd;
        private System.Windows.Forms.ToolStripMenuItem mnuDBBackup;
        private System.Windows.Forms.ToolStripMenuItem mnuLog;
        private System.Windows.Forms.ToolStripMenuItem mnuLogMng;
        private System.Windows.Forms.ToolStripMenuItem mnuCreateLog;
        private System.Windows.Forms.ToolStripMenuItem mnuMergeLog;
        private System.Windows.Forms.ToolStripMenuItem mnuDataGetSet;
        private System.Windows.Forms.ToolStripMenuItem mnuSearchData;
        private System.Windows.Forms.ToolStripMenuItem mnuImportUser;
        private System.Windows.Forms.ToolStripMenuItem mnuImportLog;
        private System.Windows.Forms.ToolStripMenuItem mnuSendTerminal;
        private System.Windows.Forms.ToolStripMenuItem mnuResetEmgcyStatus;
        private System.Windows.Forms.ToolStripMenuItem mnuSetLockdown;
        private System.Windows.Forms.ToolStripMenuItem mnuReleaseLockdown;
        private System.Windows.Forms.ToolStripMenuItem mnuNotice;
        private System.Windows.Forms.ToolStripMenuItem mnuManagement;
        private System.Windows.Forms.ToolStripMenuItem mnuTNA;
        private System.Windows.Forms.ToolStripMenuItem mnuSetting;
        private System.Windows.Forms.ToolStripMenuItem mnuInfo;
        private System.Windows.Forms.ToolStripMenuItem mnuDataQuery;
        private System.Windows.Forms.ToolStripMenuItem mnuMngCompany;
        private System.Windows.Forms.ToolStripMenuItem mnuMngHoliday;
        private System.Windows.Forms.ToolStripMenuItem mnuMngAuthority;
        private System.Windows.Forms.ToolStripMenuItem mnuMngAntipassback;
        private System.Windows.Forms.ToolStripMenuItem mnuRegWorkTime;
        private System.Windows.Forms.ToolStripMenuItem mnuRegAttendance;
        private System.Windows.Forms.ToolStripMenuItem mnuSetAttendance;
        private System.Windows.Forms.ToolStripMenuItem mnuRegRateOfPay;
        private System.Windows.Forms.ToolStripMenuItem mnuSetEnvirenment;
        private System.Windows.Forms.ToolStripMenuItem mnuSetWiegandIn;
        private System.Windows.Forms.ToolStripMenuItem mnuSetWiegandOut;
        private System.Windows.Forms.ToolStripMenuItem mnuSetCardLayout;
        private System.Windows.Forms.ToolStripMenuItem mnuIssueCard;
        private System.Windows.Forms.ToolStripMenuItem mnuSetAccessGrpShift;
*/
        #endregion

        /// <summary>
        /// 최종 위치
        /// </summary>
        //public Point m_location;

        public Size MainFormSize;

        private bool m_close;
        private bool m_enter;
        private bool m_isMnuCtrlVisible = false;
        private const int BTN_HEIGHT = 70;

        public ucSlideTabMenu()
        {
            InitializeComponent();
            //this.Opacity = 0;

            #region Context Menu
            /*
            this.ctmMain = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuSystem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChangeMasterPwd = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDBBackup = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLog = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLogMng = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCreateLog = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMergeLog = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDataGetSet = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSearchData = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuImportUser = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuImportLog = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSendTerminal = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuResetEmgcyStatus = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSetLockdown = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReleaseLockdown = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNotice = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuManagement = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDataQuery = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMngCompany = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMngHoliday = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMngAuthority = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMngAntipassback = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTNA = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRegWorkTime = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRegAttendance = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSetAttendance = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRegRateOfPay = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSetting = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSetEnvirenment = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSetWiegandIn = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSetWiegandOut = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSetCardLayout = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuIssueCard = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSetAccessGrpShift = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmMain.SuspendLayout();

            // 
            // ctmMain
            // 
            this.ctmMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSystem,
            this.mnuLog,
            this.mnuDataGetSet,
            this.mnuSendTerminal,
            this.mnuManagement,
            this.mnuTNA,
            this.mnuSetting,
            this.mnuInfo});
            this.ctmMain.Name = "contextMenuStrip1";
            this.ctmMain.Size = new System.Drawing.Size(176, 202);
            // 
            // mnuSystem
            // 
            this.mnuSystem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuChangeMasterPwd,
            this.mnuDBBackup});
            this.mnuSystem.Name = "mnuSystem";
            this.mnuSystem.Size = new System.Drawing.Size(175, 22);
            this.mnuSystem.Text = "시스템";
            // 
            // mnuChangeMasterPwd
            // 
            this.mnuChangeMasterPwd.Name = "mnuChangeMasterPwd";
            this.mnuChangeMasterPwd.Size = new System.Drawing.Size(190, 22);
            this.mnuChangeMasterPwd.Text = "마스터 비밀번호 변경";
            this.mnuChangeMasterPwd.Click += new EventHandler(contextClick);
            // 
            // mnuDBBackup
            // 
            this.mnuDBBackup.Name = "mnuDBBackup";
            this.mnuDBBackup.Size = new System.Drawing.Size(190, 22);
            this.mnuDBBackup.Text = "데이터베이스 백업";
            // 
            // mnuLog
            // 
            this.mnuLog.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLogMng,
            this.mnuCreateLog,
            this.mnuMergeLog});
            this.mnuLog.Name = "mnuLog";
            this.mnuLog.Size = new System.Drawing.Size(175, 22);
            this.mnuLog.Text = "로그";
            // 
            // mnuLogMng
            // 
            this.mnuLogMng.Name = "mnuLogMng";
            this.mnuLogMng.Size = new System.Drawing.Size(152, 22);
            this.mnuLogMng.Text = "로그 관리";
            // 
            // mnuCreateLog
            // 
            this.mnuCreateLog.Name = "mnuCreateLog";
            this.mnuCreateLog.Size = new System.Drawing.Size(152, 22);
            this.mnuCreateLog.Text = "로그파일 생성";
            // 
            // mnuMergeLog
            // 
            this.mnuMergeLog.Name = "mnuMergeLog";
            this.mnuMergeLog.Size = new System.Drawing.Size(152, 22);
            this.mnuMergeLog.Text = "로그파일 병합";
            // 
            // mnuDataGetSet
            // 
            this.mnuDataGetSet.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSearchData,
            this.mnuImportUser,
            this.mnuImportLog});
            this.mnuDataGetSet.Name = "mnuDataGetSet";
            this.mnuDataGetSet.Size = new System.Drawing.Size(175, 22);
            this.mnuDataGetSet.Text = "가져오기/내보내기";
            // 
            // mnuSearchData
            // 
            this.mnuSearchData.Name = "mnuSearchData";
            this.mnuSearchData.Size = new System.Drawing.Size(174, 22);
            this.mnuSearchData.Text = "데이터 검색";
            // 
            // mnuImportUser
            // 
            this.mnuImportUser.Name = "mnuImportUser";
            this.mnuImportUser.Size = new System.Drawing.Size(174, 22);
            this.mnuImportUser.Text = "사용자 가져오기";
            // 
            // mnuImportLog
            // 
            this.mnuImportLog.Name = "mnuImportLog";
            this.mnuImportLog.Size = new System.Drawing.Size(174, 22);
            this.mnuImportLog.Text = "인증기록 가져오기";
            // 
            // mnuSendTerminal
            // 
            this.mnuSendTerminal.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuResetEmgcyStatus,
            this.mnuSetLockdown,
            this.mnuReleaseLockdown,
            this.mnuNotice});
            this.mnuSendTerminal.Name = "mnuSendTerminal";
            this.mnuSendTerminal.Size = new System.Drawing.Size(175, 22);
            this.mnuSendTerminal.Text = "단말기 전송";
            // 
            // mnuResetEmgcyStatus
            // 
            this.mnuResetEmgcyStatus.Name = "mnuResetEmgcyStatus";
            this.mnuResetEmgcyStatus.Size = new System.Drawing.Size(166, 22);
            this.mnuResetEmgcyStatus.Text = "단말기 상황 해제";
            // 
            // mnuSetLockdown
            // 
            this.mnuSetLockdown.Name = "mnuSetLockdown";
            this.mnuSetLockdown.Size = new System.Drawing.Size(166, 22);
            this.mnuSetLockdown.Text = "단말기 폐쇄 설정";
            // 
            // mnuReleaseLockdown
            // 
            this.mnuReleaseLockdown.Name = "mnuReleaseLockdown";
            this.mnuReleaseLockdown.Size = new System.Drawing.Size(166, 22);
            this.mnuReleaseLockdown.Text = "단말기 폐쇄 해지";
            // 
            // mnuNotice
            // 
            this.mnuNotice.Name = "mnuNotice";
            this.mnuNotice.Size = new System.Drawing.Size(166, 22);
            this.mnuNotice.Text = "공지사항 전송";
            // 
            // mnuManagement
            // 
            this.mnuManagement.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDataQuery,
            this.mnuMngCompany,
            this.mnuMngHoliday,
            this.mnuMngAuthority,
            this.mnuMngAntipassback});
            this.mnuManagement.Name = "mnuManagement";
            this.mnuManagement.Size = new System.Drawing.Size(175, 22);
            this.mnuManagement.Text = "관리";
            // 
            // mnuDataQuery
            // 
            this.mnuDataQuery.Name = "mnuDataQuery";
            this.mnuDataQuery.Size = new System.Drawing.Size(162, 22);
            this.mnuDataQuery.Text = "데이터 검색";
            // 
            // mnuMngCompany
            // 
            this.mnuMngCompany.Name = "mnuMngCompany";
            this.mnuMngCompany.Size = new System.Drawing.Size(162, 22);
            this.mnuMngCompany.Text = "회사 정보 관리";
            // 
            // mnuMngHoliday
            // 
            this.mnuMngHoliday.Name = "mnuMngHoliday";
            this.mnuMngHoliday.Size = new System.Drawing.Size(162, 22);
            this.mnuMngHoliday.Text = "공휴일 관리";
            // 
            // mnuMngAuthority
            // 
            this.mnuMngAuthority.Name = "mnuMngAuthority";
            this.mnuMngAuthority.Size = new System.Drawing.Size(162, 22);
            this.mnuMngAuthority.Text = "관리 권한 관리";
            // 
            // mnuMngAntipassback
            // 
            this.mnuMngAntipassback.Name = "mnuMngAntipassback";
            this.mnuMngAntipassback.Size = new System.Drawing.Size(162, 22);
            this.mnuMngAntipassback.Text = "안티패스백 관리";
            // 
            // mnuTNA
            // 
            this.mnuTNA.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuRegWorkTime,
            this.mnuRegAttendance,
            this.mnuSetAttendance,
            this.mnuRegRateOfPay});
            this.mnuTNA.Name = "mnuTNA";
            this.mnuTNA.Size = new System.Drawing.Size(175, 22);
            this.mnuTNA.Text = "근태 설정";
            // 
            // mnuRegWorkTime
            // 
            this.mnuRegWorkTime.Name = "mnuRegWorkTime";
            this.mnuRegWorkTime.Size = new System.Drawing.Size(166, 22);
            this.mnuRegWorkTime.Text = "근무 시간 등록";
            // 
            // mnuRegAttendance
            // 
            this.mnuRegAttendance.Name = "mnuRegAttendance";
            this.mnuRegAttendance.Size = new System.Drawing.Size(166, 22);
            this.mnuRegAttendance.Text = "근무 형태 등록";
            // 
            // mnuSetAttendance
            // 
            this.mnuSetAttendance.Name = "mnuSetAttendance";
            this.mnuSetAttendance.Size = new System.Drawing.Size(166, 22);
            this.mnuSetAttendance.Text = "사원 근태 지정";
            // 
            // mnuRegRateOfPay
            // 
            this.mnuRegRateOfPay.Name = "mnuRegRateOfPay";
            this.mnuRegRateOfPay.Size = new System.Drawing.Size(166, 22);
            this.mnuRegRateOfPay.Text = "근태 지급액 등록";
            // 
            // mnuSetting
            // 
            this.mnuSetting.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSetEnvirenment,
            this.mnuSetWiegandIn,
            this.mnuSetWiegandOut,
            this.mnuSetCardLayout,
            this.mnuIssueCard,
            this.mnuSetAccessGrpShift});
            this.mnuSetting.Name = "mnuSetting";
            this.mnuSetting.Size = new System.Drawing.Size(175, 22);
            this.mnuSetting.Text = "설정";
            // 
            // mnuSetEnvirenment
            // 
            this.mnuSetEnvirenment.Name = "mnuSetEnvirenment";
            this.mnuSetEnvirenment.Size = new System.Drawing.Size(190, 22);
            this.mnuSetEnvirenment.Text = "환경 설정";
            // 
            // mnuSetWiegandIn
            // 
            this.mnuSetWiegandIn.Name = "mnuSetWiegandIn";
            this.mnuSetWiegandIn.Size = new System.Drawing.Size(190, 22);
            this.mnuSetWiegandIn.Text = "위겐드 출력 설정";
            // 
            // mnuSetWiegandOut
            // 
            this.mnuSetWiegandOut.Name = "mnuSetWiegandOut";
            this.mnuSetWiegandOut.Size = new System.Drawing.Size(190, 22);
            this.mnuSetWiegandOut.Text = "위겐드 입력 설정";
            // 
            // mnuSetCardLayout
            // 
            this.mnuSetCardLayout.Name = "mnuSetCardLayout";
            this.mnuSetCardLayout.Size = new System.Drawing.Size(190, 22);
            this.mnuSetCardLayout.Text = "카드 레이아웃 설정";
            // 
            // mnuIssueCard
            // 
            this.mnuIssueCard.Name = "mnuIssueCard";
            this.mnuIssueCard.Size = new System.Drawing.Size(190, 22);
            this.mnuIssueCard.Text = "스마트카드 카드 발행";
            // 
            // mnuSetAccessGrpShift
            // 
            this.mnuSetAccessGrpShift.Name = "mnuSetAccessGrpShift";
            this.mnuSetAccessGrpShift.Size = new System.Drawing.Size(190, 22);
            this.mnuSetAccessGrpShift.Text = "출입그룹Shift 설정";
            // 
            // mnuInfo
            // 
            this.mnuInfo.Name = "mnuInfo";
            this.mnuInfo.Size = new System.Drawing.Size(175, 22);
            this.mnuInfo.Text = "정보";

            this.ctmMain.ResumeLayout(false);
             */
            #endregion

            mnuCtrl.Location = new Point(0, 145);
        }



        public void InitControlText()
        {

            btnSitemap.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_MENUTREE);
            btnMenu.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_MAINMENU);
            btnStart.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_START);
            btnSetting.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_EXCONTROL_SETENVIRENMENT);
            btnExit.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_PROGRAM_EXIT);

            mnuCtrl.InitControlText();
        }

        public void InitFont(Font font)
        {
            this.Font = font;

            btnSitemap.ButtonTextFont = font;
            btnMenu.ButtonTextFont = font;
            btnStart.ButtonTextFont = font;
            btnSetting.ButtonTextFont = font;
            btnExit.ButtonTextFont = font;

            mnuCtrl.InitFont(font);

        }

        public void InitData()
        {

        }

        public void Destroy()
        {
        }

        public void SlideShow()
        {
            this.Size = new Size(220, MainFormSize.Height - 28);

            m_close = false;
            m_enter = true;
            timer.Start();

            this.Visible = true;
        }

        public void SlideHide()
        {
            if (onClose != null)
                onClose();

            timer.Stop();
            m_close = false;
            m_enter = false;

            this.Visible = false;
            this.Location = new Point(MainFormSize.Width, 25);
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            if (!m_close)
            {
                if (this.Location.X >= MainFormSize.Width - 227)
                {
                    int nMi = (this.Location.X - 7) - (MainFormSize.Width - 227);
                    if (nMi > 0)
                        this.Location = new Point(this.Location.X - 7, this.Location.Y);
                    else
                        this.Location = new Point(this.Location.X - nMi, this.Location.Y);

                }
                else if (m_enter)
                {
                }
                else
                {
                    m_close = true;
                }
            }
            else
            {
                if (this.Location.X <= MainFormSize.Width)
                {
                    this.Location = new Point(this.Location.X + 10, this.Location.Y);
                    //this.Size = new Size(this.Width + 10, this.Height);

                }
                else
                {
                    if (onClose != null)
                        onClose();
                    timer.Stop();
                    this.Visible = false;
                    m_close = false;
                }
            }



            //if (!m_close)
            //{
            //    if (this.Opacity < 1 || this.Location.X > m_location.X)
            //    {
            //        //if (this.Height > 600)
            //        //    this.Opacity += 0.1;
            //        //else
            //        this.Opacity += 0.05;

            //        if (this.Location.X > m_location.X)
            //        {
            //            this.Location = new Point(this.Location.X - 10, this.Location.Y);
            //            this.Size = new Size(this.Width + 10, this.Height);
            //        }
            //        else
            //        {
            //            this.Location = new Point(m_location.X, m_location.Y);
            //            this.Size = new Size(220, this.Height);
            //        }
            //    }
            //    else if (m_enter)
            //    {
            //    }
            //    else
            //    {
            //        m_close = true;
            //    }
            //}
            //else
            //{
            //    if (this.Opacity > 0)
            //    {
            //        this.Opacity -= 0.05;

            //        this.Size = new Size(this.Width - 10, this.Height);
            //        if (this.Location.X + 10 > m_location.X + 220)
            //            Opacity = 0;
            //        else
            //            this.Location = new Point(this.Location.X + 10, this.Location.Y);

            //    }
            //    else
            //    {
            //        if (onClose != null)
            //            onClose();
            //        timer.Stop();
            //        m_close = false;
            //    }
            //}
        }


        private void btnSitemap_Click(object sender, EventArgs e)
        {
            MainControl.ChangeView(MainClassType.SiteMap, 0);
            if (m_isMnuCtrlVisible && m_menuThread == null)
            {
                btnMenu.KeepPress = false;
                m_isMnuCtrlVisible = false;
                try { if (m_menuThread.IsAlive)m_menuThread.Abort(); }
                catch { }
                m_menuThread = new Thread(new ThreadStart(Moving));
                m_menuThread.Start();
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            MainControl.ChangeView(MainClassType.Main, 0);
            if (m_isMnuCtrlVisible && m_menuThread == null)
            {
                btnMenu.KeepPress = false;
                m_isMnuCtrlVisible = false;
                try { if (m_menuThread.IsAlive)m_menuThread.Abort(); }
                catch { } m_menuThread = new Thread(new ThreadStart(Moving));
                m_menuThread.Start();
            }
        }

        Thread m_menuThread;
        private void btnMenu_Click(object sender, EventArgs e)
        {
            //ctmMain.Show(btnMenu, new Point(0, 0), ToolStripDropDownDirection.Left);
            if (!m_isMnuCtrlVisible && m_menuThread == null)
            {
                btnMenu.KeepPress = true;

                m_isMnuCtrlVisible = true;
                try { if (m_menuThread.IsAlive)m_menuThread.Abort(); }
                catch { } m_menuThread = new Thread(new ThreadStart(Moving));
                m_menuThread.Start();
            }
            else if (m_isMnuCtrlVisible && m_menuThread == null)
            {
                btnMenu.KeepPress = false;

                m_isMnuCtrlVisible = false;
                try { if (m_menuThread.IsAlive)m_menuThread.Abort(); }
                catch { } m_menuThread = new Thread(new ThreadStart(Moving));
                m_menuThread.Start();
            }
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            if (SystemConfig.RemoteConfig.General.MenuCollapsed)
                SlideHide();

            if (SystemConfig.LogonInfo.auth.SetMgr)
                MainControl.ChangeView(MainClassType.Envirenment, 0);
            else
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_ENVIRONMENT_SETTINGS));

            if (m_isMnuCtrlVisible && m_menuThread == null)
            {
                btnMenu.KeepPress = false;
                m_isMnuCtrlVisible = false;
                try
                {
                    if (m_menuThread.IsAlive) m_menuThread.Abort();
                }
                catch { } m_menuThread = new Thread(new ThreadStart(Moving));
                m_menuThread.Start();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            MainControl.ChangeView(MainClassType.Exit, 0);
            if (m_isMnuCtrlVisible && m_menuThread == null)
            {
                btnMenu.KeepPress = false;
                m_isMnuCtrlVisible = false;
                try { if (m_menuThread.IsAlive)m_menuThread.Abort(); }
                catch { } m_menuThread = new Thread(new ThreadStart(Moving));
                m_menuThread.Start();
            }
        }



        #region Mouse Event Handle (Slide Show&Hide)

        private void SlideTabMenuFm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (onClose != null)
                onClose();
        }

        private void button_MouseEnter(object sender, EventArgs e)
        {
            m_close = false;
            m_enter = true;
        }

        private void button_MouseLeave(object sender, EventArgs e)
        {
            m_close = true;
            m_enter = false;
        }

        #endregion



        private void SlideTabMenuFm_Resize(object sender, EventArgs e)
        {
            btnExit.Location = new Point(0, this.Height - btnExit.Size.Height);

            if (m_isMnuCtrlVisible)
            {
                int nMenuSize = this.Height - (5 * BTN_HEIGHT) - 5;
                mnuCtrl.Size = new Size(this.Width, nMenuSize);

                btnStart.Location = new Point(0, this.Height - (3 * BTN_HEIGHT));
                btnSetting.Location = new Point(0, this.Height - (2 * BTN_HEIGHT));
            }
        }

        void Moving()
        {
            try
            {
                int iMoving = 0;
                if (m_isMnuCtrlVisible)
                {
                    this.SafeInvoke(l => mnuCtrl.Visible = true);
                    int nHeight = this.Height - (5 * BTN_HEIGHT) - 5;

                    while (iMoving < nHeight)
                    {
                        int nSpeed = iMoving / 3;
                        if (nSpeed < 1) nSpeed = 1;
                        else if (iMoving + nSpeed > nHeight)
                            nSpeed = nHeight - iMoving;

                        this.SafeInvoke(l =>
                        {
                            //mnuCtrl.Size = new Size(mnuCtrl.Size.Width, iMoving);
                            mnuCtrl.Size = new Size(this.Width, iMoving);
                            btnStart.Location = new Point(0, btnStart.Location.Y + nSpeed);
                            btnSetting.Location = new Point(0, btnSetting.Location.Y + nSpeed);
                        });

                        iMoving += nSpeed;
                        Thread.Sleep(1);
                    }
                }
                else
                {
                    int nHeight = this.Height - (5 * BTN_HEIGHT) - 5;
                    while (iMoving < nHeight)
                    {
                        int nSpeed = iMoving / 3;
                        if (nSpeed < 1) nSpeed = 1;
                        else if (iMoving + nSpeed > nHeight)
                            nSpeed = nHeight - iMoving;
                        this.SafeInvoke(l =>
                        {
                            //mnuCtrl.Size = new Size(mnuCtrl.Size.Width, mnuCtrl.Size.Height - nSpeed);
                            mnuCtrl.Size = new Size(this.Width, mnuCtrl.Size.Height - nSpeed);
                            btnStart.Location = new Point(0, btnStart.Location.Y - nSpeed);
                            btnSetting.Location = new Point(0, btnSetting.Location.Y - nSpeed);
                        });

                        iMoving += nSpeed;
                        Thread.Sleep(1);
                    }

                    this.SafeInvoke(l => mnuCtrl.Visible = false);
                }
            }
            catch { }
            m_menuThread = null;
        }

        private void mnuCtrl_onSubMenuClick(string text)
        {
            if (SystemConfig.RemoteConfig.General.MenuCollapsed)
                SlideHide();

            if (text == MultiLanUnique.TDM_CHANGE_MASTERPWD.ToString()) // 마스터 비밀번호 변경
            {
                if (SystemConfig.LogonInfo.uid != 0) // 마스타 권한
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                    return;
                }

                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.ChangeMasterPwd);
            }
            else if (text == MultiLanUnique.TDM_DB_BACKUP.ToString()) // 데이터베이스 백업 (MDB 파일만 적용)
            {
                if (!SystemConfig.LogonInfo.auth.DataBackup)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_DATA_BACKUP));
                    return;
                }

                if (SocketManager.UDBClient.dbType != 1)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ONLYMDBBACKUP), MultiLanguage.GetText(MultiLanUnique.TDS_DATA_BACKUP));
                    return;
                }

                byte dwError = SocketManager.UDBClient.dbBackup("");
                if ((byte)UDBClient.DefRsp.RSP_OK == dwError)
                {
                    SocketManager.UDBClient.dbDisconnect();
                    SocketManager.UDBClient.dbConnect(SocketManager.ODBC_UNISNAME, SocketManager.ODBC_UNISUSER, SocketManager.ODBC_UNISPSWD);
                    MessageBoxEx.Show("Database backup is completed !!!");
                }
                else
                {
                    log.Error("[MDB_Backup] Database backup is failed !!!");
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                }
            }
#if !_UNIS_BASIC
            else if (text == MultiLanUnique.TDM_SERVICE_MANAGER.ToString())
            {
                if (SystemConfig.LogonInfo.uid != 0) // 마스타 권한
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                    return;
                }

                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.ServerControl);
            }
#endif
            else if (text == MultiLanUnique.TDM_LOG_MNG.ToString()) // 로그 조회
            {
                if (!SystemConfig.LogonInfo.auth.LogMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDM_LOG_MNG));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.SearchLogData);
            }
#if !_UNIS_BASIC
            else if (text == MultiLanUnique.TDM_CREATE_LOG.ToString()) // 인증 로그 생성
            {
                if (!SystemConfig.LogonInfo.auth.LogMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDM_LOG_MNG));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.ExportAthenLog);
            }
            else if (text == MultiLanUnique.TDM_MERGE_LOG.ToString()) // 인증 로그 병합
            {
                if (!SystemConfig.LogonInfo.auth.LogMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDM_LOG_MNG));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.ImportAthenLog);
            }
#endif
            else if (text == MultiLanUnique.TDM_SEARCH_DATA.ToString()) // 데이터 검색
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.SearchUserData);
            }
            else if (text == MultiLanUnique.TDM_IMPORT_USER.ToString()) // 사용자 가져오기
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.ImportUser);
            }
            else if (text == MultiLanUnique.TDM_IMPORT_LOG.ToString()) // 인증 기록 가져오기
            {
                if (!SystemConfig.LogonInfo.auth.LogMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDM_LOG_MNG));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.ImportLog);
            }
#if !_UNIS_BASIC
            else if (text == MultiLanUnique.TDM_INOUT_BOARD.ToString()) // In/Out Board
            {
                if (!SystemConfig.LogonInfo.auth.LogMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDM_INOUT_BOARD));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.InOutBoard);
            }
#endif
            else if (text == MultiLanUnique.TDM_SEARCH_TERMINAL_DATA.ToString())
            {
                if (!SystemConfig.LogonInfo.auth.TerminalMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDM_SEARCH_TERMINAL_DATA));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.SearchTerminalData);
            }
            else if (text == MultiLanUnique.TDM_RESET_EMGCY_STATUS.ToString()) // 단말기 상황 해제
            {
                if (SystemConfig.LogonInfo.auth.mgrScope != 2)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_MANAGEMENT_SCOPE));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.ResetEmergency);
            }
#if !_UNIS_BASIC
            else if (text == MultiLanUnique.TDM_SET_LOCKDOWN.ToString()) // 단말기 폐쇄 설정
            {
                if (!SystemConfig.LogonInfo.auth.TerminalMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.SetLockdown);
            }
            else if (text == MultiLanUnique.TDM_RELEASE_LOCKDOWN.ToString()) // 단말기 폐쇄 해제
            {
                if (!SystemConfig.LogonInfo.auth.TerminalMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.ReleaseLockdown);
            }
#endif
            else if (text == MultiLanUnique.TDM_DOOROPEN.ToString()) // 출입문 잠시 개방
            {
                if (!SystemConfig.LogonInfo.auth.TerminalMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.DoorOpen);
            }
            else if (text == MultiLanUnique.TDM_DOORUNLOCK.ToString()) // 출입문 개방
            {
                if (!SystemConfig.LogonInfo.auth.TerminalMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.DoorUnlock);
            }
            else if (text == MultiLanUnique.TDM_DOORLOCK.ToString()) // 출입문 잠금
            {
                if (!SystemConfig.LogonInfo.auth.TerminalMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.DoorLock);
            }
            else if (text == MultiLanUnique.TDM_SEND_NOTICE.ToString()) // 공지사항 전송
            {
                if (!SystemConfig.LogonInfo.auth.TerminalMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.SendToNotice);
            }
            else if (text == MultiLanUnique.TDM_MNG_COMPANY.ToString()) // 회사 정보 관리
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.CompanyInfo);
            }
#if !_UNIS_BASIC
            else if (text == MultiLanUnique.TDM_MNG_HOLIDAY.ToString()) // 공휴일 관리
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.HolidayInfo);
            }
#endif
            else if (text == MultiLanUnique.TDM_MNG_AUTHORITY.ToString()) // 관리 권한 관리
            {
                if (SystemConfig.LogonInfo.uid != 0) // 마스타 권한
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.RegAuthority);
            }
#if !_UNIS_BASIC
            else if (text == MultiLanUnique.TDM_MNG_ANTIPASSBACK.ToString()) // 안티패스백 관리
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.AntiPassbackInfo);
            }
#endif
            else if (text == MultiLanUnique.TDM_MNG_USERBATCH.ToString()) // 사용자 작업 코드 일괄 배치 작업
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.UserBatch);
            }
#if !_UNIS_BASIC
            else if (text == MultiLanUnique.TDM_SET_WIEGANDIN.ToString()) // 위겐드 설정
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.WiegandFormat);
            }
            else if (text == MultiLanUnique.TDM_SET_CARDLAYOUT.ToString()) // 카드 레이아웃 설정
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.CardLayout);
            }
            else if (text == MultiLanUnique.TDM_ISSUE_CARD.ToString())  //스마트 카드 발행
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.CardIssue);
            }
            else if (text == MultiLanUnique.TDM_SET_ACCESSGROUP_SHIFT.ToString()) // 출입그룹 shift 설정
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.AccessGroupSchedule);
            }
            else if (text == MultiLanUnique.TDM_SET_DVR.ToString())
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.DVRSetting);
            }
            else if (text == MultiLanUnique.TDM_SET_MOBILEKEY.ToString())
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.MobileKey);
            }
#endif
            else if (text == MultiLanUnique.TDM_PROGRAM_INFO.ToString()) // 정보
            {
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.Info);
            }
            //프로그램 도움말은 doc 파일로 제공 할것. 이재우
            else if (text == MultiLanUnique.TDM_PROGRAM_HELP.ToString()) // 도움말
            {
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.Help);
            }

        }
    }
}

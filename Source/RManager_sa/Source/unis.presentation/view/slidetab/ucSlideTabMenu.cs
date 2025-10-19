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
using unis.presentation.view.meal;
using unis.presentation.view.work;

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
        private bool m_isMnuLiveViewCtrlVisible = false;
        private bool m_isMnuUserCtrlVisible = false;
        private bool m_isMnuAdvancedCtrlVisible = false;
        private bool m_isMnuConfigCtrlVisible = false;
        private bool m_isMnuHelpCtrlVisible = false;
        private bool m_isMnuReportCtrlVisible = false;
        private bool m_isMnuOtherCtrlVisible = false;
        

        private const int BTN_HEIGHT = 43;//70;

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

            mnuLiveViewCtrl.Location = new Point(0, 130);
            mnuUserCtrl.Location = new Point(0, 173);
            mnuReportCtrl.Location = new Point(0, 217);
            mnuOtherCtrl.Location = new Point(0, 342);
            mnuAdvancedCtrl.Location = new Point(0, 385);
            mnuConfigCtrl.Location = new Point(0, 430);
            mnuHelpCtrl.Location = new Point(0, 475);
            
        }



        public void InitControlText()
        {
            btnHome.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_START);
            btnMainMenu.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_MAINMENU);
            btnLiveView.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_LIVEVIEW);
            btnUsers.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_USER);
            btnReports.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_REPORTS);
            btnTNA.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_TIME_ATTENDANCE);
            btnMeal.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL);
            btnOther.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_OTHERS);
            btnAdvanced.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_ADVANCED);
            btnSettings.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_SETTING);
            btnHelp.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_HELP);
            btnExit.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_EXIT);

            mnuLiveViewCtrl.InitControlText();
            mnuUserCtrl.InitControlText();
            mnuReportCtrl.InitControlText();
            mnuOtherCtrl.InitControlText();
            mnuAdvancedCtrl.InitControlText();
            mnuConfigCtrl.InitControlText();
            mnuHelpCtrl.InitControlText();
        }

        public void InitFont(Font font)
        {
            this.Font = font;

            btnHome.ButtonTextFont = font;
            btnMainMenu.ButtonTextFont = font;
            btnLiveView.ButtonTextFont = font;
            btnUsers.ButtonTextFont = font;
            btnReports.ButtonTextFont = font;
            btnTNA.ButtonTextFont = font;
            btnMeal.ButtonTextFont = font;
            btnOther.ButtonTextFont = font;
            btnAdvanced.ButtonTextFont = font;
            btnSettings.ButtonTextFont = font;
            btnHelp.ButtonTextFont = font;

            mnuLiveViewCtrl.InitFont(font);
            mnuUserCtrl.InitFont(font);
            mnuReportCtrl.InitFont(font);
            mnuOtherCtrl.InitFont(font);
            mnuAdvancedCtrl.InitFont(font);
            mnuConfigCtrl.InitFont(font);
            mnuHelpCtrl.InitFont(font);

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



        private void SlideTabMenuFm_Resize(object sender, EventArgs e)      // 전체창
        {
            btnExit.Location = new Point(0, this.Height - btnExit.Size.Height);

            if (m_isMnuLiveViewCtrlVisible)
            {
                int nMenuSize = this.Height - (12 * BTN_HEIGHT);// -5;
                mnuLiveViewCtrl.Size = new Size(this.Width, nMenuSize);
                
                btnUsers.Location = new Point(0, this.Height - (9 * BTN_HEIGHT));
                btnReports.Location = new Point(0, this.Height - (8 * BTN_HEIGHT));
                btnTNA.Location = new Point(0, this.Height - (7 * BTN_HEIGHT));
                btnMeal.Location = new Point(0, this.Height - (6 * BTN_HEIGHT));
                btnOther.Location = new Point(0, this.Height - (5 * BTN_HEIGHT));
                btnAdvanced.Location = new Point(0, this.Height - (4 * BTN_HEIGHT));
                btnSettings.Location = new Point(0, this.Height - (3 * BTN_HEIGHT));
                btnHelp.Location = new Point(0, this.Height - (2 * BTN_HEIGHT));
                
            }
            else if (m_isMnuUserCtrlVisible)
            {
                int nMenuSize = this.Height - (12 * BTN_HEIGHT);// -5;
                mnuUserCtrl.Size = new Size(this.Width, nMenuSize);
                btnReports.Location = new Point(0, this.Height - (8 * BTN_HEIGHT));
                btnTNA.Location = new Point(0, this.Height - (7 * BTN_HEIGHT));
                btnMeal.Location = new Point(0, this.Height - (6 * BTN_HEIGHT));
                btnOther.Location = new Point(0, this.Height - (5 * BTN_HEIGHT));
                btnAdvanced.Location = new Point(0, this.Height - (4 * BTN_HEIGHT));
                btnSettings.Location = new Point(0, this.Height - (3 * BTN_HEIGHT));
                btnHelp.Location = new Point(0, this.Height - (2 * BTN_HEIGHT));
                
            }
            else if (m_isMnuReportCtrlVisible)
            {
                int nMenuSize = this.Height - (12 * BTN_HEIGHT);// -5;
                mnuReportCtrl.Size = new Size(this.Width, nMenuSize);
                btnTNA.Location = new Point(0, this.Height - (7 * BTN_HEIGHT));
                btnMeal.Location = new Point(0, this.Height - (6 * BTN_HEIGHT));
                btnOther.Location = new Point(0, this.Height - (5 * BTN_HEIGHT));
                btnAdvanced.Location = new Point(0, this.Height - (4 * BTN_HEIGHT));
                btnSettings.Location = new Point(0, this.Height - (3 * BTN_HEIGHT));
                btnHelp.Location = new Point(0, this.Height - (2 * BTN_HEIGHT));

            }
            else if (m_isMnuOtherCtrlVisible)
            {
                int nMenuSize = this.Height - (12 * BTN_HEIGHT);// -5;
                mnuOtherCtrl.Size = new Size(this.Width, nMenuSize);
                btnAdvanced.Location = new Point(0, this.Height - (4 * BTN_HEIGHT));
                btnSettings.Location = new Point(0, this.Height - (3 * BTN_HEIGHT));
                btnHelp.Location = new Point(0, this.Height - (2 * BTN_HEIGHT));
            }
            else if (m_isMnuAdvancedCtrlVisible)
            {
                int nMenuSize = this.Height - (12 * BTN_HEIGHT);// -5;
                mnuAdvancedCtrl.Size = new Size(this.Width, nMenuSize);
                btnSettings.Location = new Point(0, this.Height - (3 * BTN_HEIGHT));
                btnHelp.Location = new Point(0, this.Height - (2 * BTN_HEIGHT));
            }
            else if (m_isMnuConfigCtrlVisible)
            {
                int nMenuSize = this.Height - (12 * BTN_HEIGHT);// -5;
                mnuConfigCtrl.Size = new Size(this.Width, nMenuSize);
                btnHelp.Location = new Point(0, this.Height - (2 * BTN_HEIGHT));
            }
            else if (m_isMnuHelpCtrlVisible)
            {
                int nMenuSize = this.Height - (12 * BTN_HEIGHT);// -5;
                mnuHelpCtrl.Size = new Size(this.Width, nMenuSize);
            }
        }

        void Moving()
        {
            try
            {
                int iMoving = 0;
                if (m_isMnuLiveViewCtrlVisible)
                {
                    this.SafeInvoke(l => mnuLiveViewCtrl.Visible = true);
                    int nHeight = this.Height - (12 * BTN_HEIGHT);// -5;

                    while (iMoving < nHeight)
                    {
                        int nSpeed = iMoving / 3;
                        if (nSpeed < 1) nSpeed = 1;
                        else if (iMoving + nSpeed > nHeight)
                            nSpeed = nHeight - iMoving;

                        this.SafeInvoke(l =>
                        {
                            mnuLiveViewCtrl.Size = new Size(this.Width, iMoving);
                            btnUsers.Location = new Point(0, btnUsers.Location.Y + nSpeed);
                            btnReports.Location = new Point(0, btnReports.Location.Y + nSpeed);
                            btnTNA.Location = new Point(0, btnTNA.Location.Y + nSpeed);
                            btnMeal.Location = new Point(0, btnMeal.Location.Y + nSpeed);
                            btnOther.Location = new Point(0, btnOther.Location.Y + nSpeed);
                            btnAdvanced.Location = new Point(0, btnAdvanced.Location.Y + nSpeed);
                            btnSettings.Location = new Point(0, btnSettings.Location.Y + nSpeed);
                            btnHelp.Location = new Point(0, btnHelp.Location.Y + nSpeed);
                        });

                        iMoving += nSpeed;
                        Thread.Sleep(1);
                    }
                }
                else
                {
                    int nHeight = this.Height - (12 * BTN_HEIGHT);// -5;

                    while (iMoving < nHeight)
                    {
                        int nSpeed = iMoving / 3;
                        if (nSpeed < 1) nSpeed = 1;
                        else if (iMoving + nSpeed > nHeight)
                            nSpeed = nHeight - iMoving;

                        this.SafeInvoke(l =>
                        {
                            mnuLiveViewCtrl.Size = new Size(this.Width, mnuLiveViewCtrl.Size.Height - nSpeed);
                            btnUsers.Location = new Point(0, btnUsers.Location.Y - nSpeed);
                            btnReports.Location = new Point(0, btnReports.Location.Y - nSpeed);
                            btnTNA.Location = new Point(0, btnTNA.Location.Y - nSpeed);
                            btnMeal.Location = new Point(0, btnMeal.Location.Y - nSpeed);
                            btnOther.Location = new Point(0, btnOther.Location.Y - nSpeed);
                            btnAdvanced.Location = new Point(0, btnAdvanced.Location.Y - nSpeed);
                            btnSettings.Location = new Point(0, btnSettings.Location.Y - nSpeed);
                            btnHelp.Location = new Point(0, btnHelp.Location.Y - nSpeed);
                        });

                        iMoving += nSpeed;
                        Thread.Sleep(1);
                    }
                }

            }
            catch { }
            m_menuThread = null;
        }

        void MovingUsers()
        {
            try
            {
                int iMoving = 0;
                if (m_isMnuUserCtrlVisible)
                {
                    this.SafeInvoke(l => mnuUserCtrl.Visible = true);
                    int nHeight = this.Height - (12 * BTN_HEIGHT);// -5;

                    while (iMoving < nHeight)
                    {
                        int nSpeed = iMoving / 3;
                        if (nSpeed < 1) nSpeed = 1;
                        else if (iMoving + nSpeed > nHeight)
                            nSpeed = nHeight - iMoving;

                        this.SafeInvoke(l =>
                        {
                            mnuUserCtrl.Size = new Size(this.Width, iMoving);
                            btnReports.Location = new Point(0, btnReports.Location.Y + nSpeed);
                            btnTNA.Location = new Point(0, btnTNA.Location.Y + nSpeed);
                            btnMeal.Location = new Point(0, btnMeal.Location.Y + nSpeed);
                            btnOther.Location = new Point(0, btnOther.Location.Y + nSpeed);
                            btnAdvanced.Location = new Point(0, btnAdvanced.Location.Y + nSpeed);
                            btnSettings.Location = new Point(0, btnSettings.Location.Y + nSpeed);
                            btnHelp.Location = new Point(0, btnHelp.Location.Y + nSpeed);
                        });

                        iMoving += nSpeed;
                        Thread.Sleep(1);
                    }
                }
                else
                {
                    int nHeight = this.Height - (12 * BTN_HEIGHT);// -5;

                    while (iMoving < nHeight)
                    {
                        int nSpeed = iMoving / 3;
                        if (nSpeed < 1) nSpeed = 1;
                        else if (iMoving + nSpeed > nHeight)
                            nSpeed = nHeight - iMoving;

                        this.SafeInvoke(l =>
                        {
                            mnuUserCtrl.Size = new Size(this.Width, mnuUserCtrl.Size.Height - nSpeed);
                            btnReports.Location = new Point(0, btnReports.Location.Y - nSpeed);
                            btnTNA.Location = new Point(0, btnTNA.Location.Y - nSpeed);
                            btnMeal.Location = new Point(0, btnMeal.Location.Y - nSpeed);
                            btnOther.Location = new Point(0, btnOther.Location.Y - nSpeed);
                            btnAdvanced.Location = new Point(0, btnAdvanced.Location.Y - nSpeed);
                            btnSettings.Location = new Point(0, btnSettings.Location.Y - nSpeed);
                            btnHelp.Location = new Point(0, btnHelp.Location.Y - nSpeed);
                        });

                        iMoving += nSpeed;
                        Thread.Sleep(1);
                    }
                }
            }
            catch { }
            m_menuThread = null;
        }

        void MovingReport()
        {
            try
            {
                int iMoving = 0;
                if (m_isMnuReportCtrlVisible)
                {
                    this.SafeInvoke(l => mnuReportCtrl.Visible = true);
                    int nHeight = this.Height - (12 * BTN_HEIGHT);// -5;

                    while (iMoving < nHeight)
                    {
                        int nSpeed = iMoving / 3;
                        if (nSpeed < 1) nSpeed = 1;
                        else if (iMoving + nSpeed > nHeight)
                            nSpeed = nHeight - iMoving;

                        this.SafeInvoke(l =>
                        {
                            mnuReportCtrl.Size = new Size(this.Width, iMoving);
                            btnTNA.Location = new Point(0, btnTNA.Location.Y + nSpeed);
                            btnMeal.Location = new Point(0, btnMeal.Location.Y + nSpeed);
                            btnOther.Location = new Point(0, btnOther.Location.Y + nSpeed);
                            btnAdvanced.Location = new Point(0, btnAdvanced.Location.Y + nSpeed);
                            btnSettings.Location = new Point(0, btnSettings.Location.Y + nSpeed);
                            btnHelp.Location = new Point(0, btnHelp.Location.Y + nSpeed);
                        });

                        iMoving += nSpeed;
                        Thread.Sleep(1);
                    }
                }
                else
                {
                    int nHeight = this.Height - (12 * BTN_HEIGHT);// -5;

                    while (iMoving < nHeight)
                    {
                        int nSpeed = iMoving / 3;
                        if (nSpeed < 1) nSpeed = 1;
                        else if (iMoving + nSpeed > nHeight)
                            nSpeed = nHeight - iMoving;

                        this.SafeInvoke(l =>
                        {
                            mnuReportCtrl.Size = new Size(this.Width, mnuReportCtrl.Size.Height - nSpeed);
                            btnTNA.Location = new Point(0, btnTNA.Location.Y - nSpeed);
                            btnMeal.Location = new Point(0, btnMeal.Location.Y - nSpeed);
                            btnOther.Location = new Point(0, btnOther.Location.Y - nSpeed);
                            btnAdvanced.Location = new Point(0, btnAdvanced.Location.Y - nSpeed);
                            btnSettings.Location = new Point(0, btnSettings.Location.Y - nSpeed);
                            btnHelp.Location = new Point(0, btnHelp.Location.Y - nSpeed);
                        });

                        iMoving += nSpeed;
                        Thread.Sleep(1);
                    }
                }
            }
            catch { }
            m_menuThread = null;
        }

        void MovingOther()
        {
            try
            {
                int iMoving = 0;
                if (m_isMnuOtherCtrlVisible)
                {
                    this.SafeInvoke(l => mnuOtherCtrl.Visible = true);
                    int nHeight = this.Height - (12 * BTN_HEIGHT);// -5;

                    while (iMoving < nHeight)
                    {
                        int nSpeed = iMoving / 3;
                        if (nSpeed < 1) nSpeed = 1;
                        else if (iMoving + nSpeed > nHeight)
                            nSpeed = nHeight - iMoving;

                        this.SafeInvoke(l =>
                        {
                            mnuOtherCtrl.Size = new Size(this.Width, iMoving);
                            btnAdvanced.Location = new Point(0, btnAdvanced.Location.Y + nSpeed);
                            btnSettings.Location = new Point(0, btnSettings.Location.Y + nSpeed);
                            btnHelp.Location = new Point(0, btnHelp.Location.Y + nSpeed);
                        });

                        iMoving += nSpeed;
                        Thread.Sleep(1);
                    }
                }
                else
                {
                    int nHeight = this.Height - (12 * BTN_HEIGHT);// -5;

                    while (iMoving < nHeight)
                    {
                        int nSpeed = iMoving / 3;
                        if (nSpeed < 1) nSpeed = 1;
                        else if (iMoving + nSpeed > nHeight)
                            nSpeed = nHeight - iMoving;

                        this.SafeInvoke(l =>
                        {
                            mnuOtherCtrl.Size = new Size(this.Width, mnuOtherCtrl.Size.Height - nSpeed);
                            btnAdvanced.Location = new Point(0, btnAdvanced.Location.Y - nSpeed);
                            btnSettings.Location = new Point(0, btnSettings.Location.Y - nSpeed);
                            btnHelp.Location = new Point(0, btnHelp.Location.Y - nSpeed);
                        });

                        iMoving += nSpeed;
                        Thread.Sleep(1);
                    }
                }
            }
            catch { }
            m_menuThread = null;
        }

        void MovingAdvanced()
        {
            try
            {
                int iMoving = 0;
                if (m_isMnuAdvancedCtrlVisible)
                {
                    this.SafeInvoke(l => mnuAdvancedCtrl.Visible = true);
                    int nHeight = this.Height - (12 * BTN_HEIGHT);// -5;

                    while (iMoving < nHeight)
                    {
                        int nSpeed = iMoving / 3;
                        if (nSpeed < 1) nSpeed = 1;
                        else if (iMoving + nSpeed > nHeight)
                            nSpeed = nHeight - iMoving;

                        this.SafeInvoke(l =>
                        {
                            mnuAdvancedCtrl.Size = new Size(this.Width, iMoving);
                            btnSettings.Location = new Point(0, btnSettings.Location.Y + nSpeed);
                            btnHelp.Location = new Point(0, btnHelp.Location.Y + nSpeed);
                        });

                        iMoving += nSpeed;
                        Thread.Sleep(1);
                    }
                }
                else
                {
                    int nHeight = this.Height - (12 * BTN_HEIGHT);// -5;

                    while (iMoving < nHeight)
                    {
                        int nSpeed = iMoving / 3;
                        if (nSpeed < 1) nSpeed = 1;
                        else if (iMoving + nSpeed > nHeight)
                            nSpeed = nHeight - iMoving;

                        this.SafeInvoke(l =>
                        {
                            mnuAdvancedCtrl.Size = new Size(this.Width, mnuAdvancedCtrl.Size.Height - nSpeed);
                            btnSettings.Location = new Point(0, btnSettings.Location.Y - nSpeed);
                            btnHelp.Location = new Point(0, btnHelp.Location.Y - nSpeed);
                        });

                        iMoving += nSpeed;
                        Thread.Sleep(1);
                    }
                }
            }
            catch { }
            m_menuThread = null;
        }

        void MovingConfig()
        {
            try
            {
                int iMoving = 0;
                if (m_isMnuConfigCtrlVisible)
                {
                    this.SafeInvoke(l => mnuConfigCtrl.Visible = true);
                    int nHeight = this.Height - (12 * BTN_HEIGHT);// -5;

                    while (iMoving < nHeight)
                    {
                        int nSpeed = iMoving / 3;
                        if (nSpeed < 1) nSpeed = 1;
                        else if (iMoving + nSpeed > nHeight)
                            nSpeed = nHeight - iMoving;

                        this.SafeInvoke(l =>
                        {
                            mnuConfigCtrl.Size = new Size(this.Width, iMoving);
                            btnHelp.Location = new Point(0, btnHelp.Location.Y + nSpeed);
                        });

                        iMoving += nSpeed;
                        Thread.Sleep(1);
                    }
                }
                else
                {
                    int nHeight = this.Height - (12 * BTN_HEIGHT);// -5;

                    while (iMoving < nHeight)
                    {
                        int nSpeed = iMoving / 3;
                        if (nSpeed < 1) nSpeed = 1;
                        else if (iMoving + nSpeed > nHeight)
                            nSpeed = nHeight - iMoving;

                        this.SafeInvoke(l =>
                        {
                            mnuConfigCtrl.Size = new Size(this.Width, mnuConfigCtrl.Size.Height - nSpeed);
                            btnHelp.Location = new Point(0, btnHelp.Location.Y - nSpeed);
                        });

                        iMoving += nSpeed;
                        Thread.Sleep(1);
                    }
                }
            }
            catch { }
            m_menuThread = null;
        }

        void MovingHelp()
        {
            try
            {
                int iMoving = 0;
                if (m_isMnuHelpCtrlVisible)
                {
                    this.SafeInvoke(l => mnuHelpCtrl.Visible = true);
                    int nHeight = this.Height - (12 * BTN_HEIGHT);// -5;

                    while (iMoving < nHeight)
                    {
                        int nSpeed = iMoving / 3;
                        if (nSpeed < 1) nSpeed = 1;
                        else if (iMoving + nSpeed > nHeight)
                            nSpeed = nHeight - iMoving;

                        this.SafeInvoke(l =>
                        {
                            mnuHelpCtrl.Size = new Size(this.Width, iMoving);
                            
                        });

                        iMoving += nSpeed;
                        Thread.Sleep(1);
                    }
                }
                else
                {
                    int nHeight = this.Height - (12 * BTN_HEIGHT);// -5;

                    while (iMoving < nHeight)
                    {
                        int nSpeed = iMoving / 3;
                        if (nSpeed < 1) nSpeed = 1;
                        else if (iMoving + nSpeed > nHeight)
                            nSpeed = nHeight - iMoving;

                        this.SafeInvoke(l =>
                        {
                            mnuHelpCtrl.Size = new Size(this.Width, mnuHelpCtrl.Size.Height - nSpeed);
                            
                        });

                        iMoving += nSpeed;
                        Thread.Sleep(1);
                    }
                }
            }
            catch { }
            m_menuThread = null;
        }


        #region 우측 슬라이드 탭 메뉴
        private void CloseMenu()
        {
            if (m_isMnuLiveViewCtrlVisible && m_menuThread == null)
            {
                btnLiveView.KeepPress = false;

                m_isMnuLiveViewCtrlVisible = false;
                Moving();
                
            }  
            else if (m_isMnuUserCtrlVisible && m_menuThread == null)
            {
                btnUsers.KeepPress = false;

                m_isMnuUserCtrlVisible = false;
                MovingUsers();
                
            }  
            else if (m_isMnuReportCtrlVisible && m_menuThread == null)
            {
                btnReports.KeepPress = false;

                m_isMnuReportCtrlVisible = false;
                MovingReport();
                
            }
            else if (m_isMnuOtherCtrlVisible && m_menuThread == null)
            {
                btnOther.KeepPress = false;

                m_isMnuOtherCtrlVisible = false;
                MovingOther();

            } 
            else if (m_isMnuAdvancedCtrlVisible && m_menuThread == null)
            {
                btnAdvanced.KeepPress = false;

                m_isMnuAdvancedCtrlVisible = false;
                MovingAdvanced();
                
            }  
            else if (m_isMnuConfigCtrlVisible && m_menuThread == null)
            {
                btnSettings.KeepPress = false;

                m_isMnuConfigCtrlVisible = false;
                MovingConfig();
                
            }  
            else if (m_isMnuHelpCtrlVisible && m_menuThread == null)
            {
                btnHelp.KeepPress = false;

                m_isMnuHelpCtrlVisible = false;
                MovingHelp();
                
            }  
        }
        //Home
        private void btnHome_Click(object sender, EventArgs e)
        {
            MainControl.ChangeView(MainClassType.Main, 0);
            CloseMenu();
        }

        //MainMenu
        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            MainControl.ChangeView(MainClassType.SiteMap, 0);
            CloseMenu();
        }

        //LiveView
        private void btnLiveView_Click(object sender, EventArgs e)
        {
            if (m_isMnuLiveViewCtrlVisible)
            {
                CloseMenu();
                return;
            }
            else
            {
                CloseMenu();
                if (!m_isMnuLiveViewCtrlVisible && m_menuThread == null)
                {
                    btnLiveView.KeepPress = true;

                    m_isMnuLiveViewCtrlVisible = true;
                    try { if (m_menuThread.IsAlive)m_menuThread.Abort(); }
                    catch { } m_menuThread = new Thread(new ThreadStart(Moving));
                    m_menuThread.Start();
                }
            }
             
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            if (m_isMnuUserCtrlVisible)
            {
                CloseMenu();
                return;
            }
            else
            {
                CloseMenu();
                if (!m_isMnuUserCtrlVisible && m_menuThread == null)
                {
                    btnUsers.KeepPress = true;

                    m_isMnuUserCtrlVisible = true;
                    try { if (m_menuThread.IsAlive)m_menuThread.Abort(); }
                    catch { } m_menuThread = new Thread(new ThreadStart(MovingUsers));
                    m_menuThread.Start();
                }
            }
              
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            if (m_isMnuReportCtrlVisible)
            {
                CloseMenu();
                return;
            }
            else
            {
                CloseMenu();
                if (!m_isMnuReportCtrlVisible && m_menuThread == null)
                {
                    btnReports.KeepPress = true;

                    m_isMnuReportCtrlVisible = true;
                    try { if (m_menuThread.IsAlive)m_menuThread.Abort(); }
                    catch { } m_menuThread = new Thread(new ThreadStart(MovingReport));
                    m_menuThread.Start();
                }
            }
              
        }

        private void btnTNA_Click(object sender, EventArgs e)
        {
            if(SystemConfig.bUnisWork)
            {
                MainControl.ChangeView(MainClassType.TimeAndAttendance, 0);
                CloseMenu();     
            }
        }

        private void btnMeal_Click(object sender, EventArgs e)
        {
            if (SystemConfig.bUnisMeal)
            {
                MainControl.ChangeView(MainClassType.Meal, 0);
                CloseMenu();
            }
        }

        private void btnOther_Click(object sender, EventArgs e)
        {
            if (m_isMnuOtherCtrlVisible)
            {
                CloseMenu();
                return;
            }
            else
            {
                CloseMenu();
                if (!m_isMnuOtherCtrlVisible && m_menuThread == null)
                {
                    btnOther.KeepPress = true;

                    m_isMnuOtherCtrlVisible = true;
                    try { if (m_menuThread.IsAlive)m_menuThread.Abort(); }
                    catch { } m_menuThread = new Thread(new ThreadStart(MovingOther));
                    m_menuThread.Start();
                }
            }
        }

        private void btnAdvanced_Click(object sender, EventArgs e)
        {
            if (m_isMnuAdvancedCtrlVisible)
            {
                CloseMenu();
                return;
            }
            else
            {
                CloseMenu();
                if (!m_isMnuAdvancedCtrlVisible && m_menuThread == null)
                {
                    btnAdvanced.KeepPress = true;

                    m_isMnuAdvancedCtrlVisible = true;
                    try { if (m_menuThread.IsAlive)m_menuThread.Abort(); }
                    catch { } m_menuThread = new Thread(new ThreadStart(MovingAdvanced));
                    m_menuThread.Start();
                }
            }
            
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            if (m_isMnuConfigCtrlVisible)
            {
                CloseMenu();
                return;
            }
            else
            {
                CloseMenu();
                if (!m_isMnuConfigCtrlVisible && m_menuThread == null)
                {
                    btnSettings.KeepPress = true;

                    m_isMnuConfigCtrlVisible = true;
                    try { if (m_menuThread.IsAlive)m_menuThread.Abort(); }
                    catch { } m_menuThread = new Thread(new ThreadStart(MovingConfig));
                    m_menuThread.Start();
                }
            }
            
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            if (m_isMnuHelpCtrlVisible)
            {
                CloseMenu();
                return;
            }
            else
            {
                CloseMenu();
                if (!m_isMnuHelpCtrlVisible && m_menuThread == null)
                {
                    btnHelp.KeepPress = true;

                    m_isMnuHelpCtrlVisible = true;
                    try { if (m_menuThread.IsAlive)m_menuThread.Abort(); }
                    catch { } m_menuThread = new Thread(new ThreadStart(MovingHelp));
                    m_menuThread.Start();
                }
            }
            
        }

        Thread m_menuThread;
        //private void btnMenu_Click(object sender, EventArgs e)
        //{
        //    //ctmMain.Show(btnMenu, new Point(0, 0), ToolStripDropDownDirection.Left);
        //    if (!m_isMnuLiveViewCtrlVisible && m_menuThread == null)
        //    {
        //        btnLiveView.KeepPress = true;

        //        m_isMnuLiveViewCtrlVisible = true;
        //        try { if (m_menuThread.IsAlive)m_menuThread.Abort(); }
        //        catch { } m_menuThread = new Thread(new ThreadStart(Moving));
        //        m_menuThread.Start();
        //    }
        //    else if (m_isMnuLiveViewCtrlVisible && m_menuThread == null)
        //    {
        //        btnLiveView.KeepPress = false;

        //        m_isMnuLiveViewCtrlVisible = false;
        //        try { if (m_menuThread.IsAlive)m_menuThread.Abort(); }
        //        catch { } m_menuThread = new Thread(new ThreadStart(Moving));
        //        m_menuThread.Start();
        //    }
        //}

        //private void btnSetting_Click(object sender, EventArgs e)
        //{
        //    if (SystemConfig.RemoteConfig.General.MenuCollapsed)
        //        SlideHide();

        //    if (SystemConfig.LogonInfo.auth.SetMgr)
        //        MainControl.ChangeView(MainClassType.Envirenment, 0);
        //    else
        //        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_ENVIRONMENT_SETTINGS));

            
        //}

        private void btnExit_Click(object sender, EventArgs e)
        {
            MainControl.ChangeView(MainClassType.Exit, 0);
            
        }

        #endregion


        private void mnuCtrl_onSubMenuClick(string text)
        {
            if (SystemConfig.RemoteConfig.General.MenuCollapsed)
                SlideHide();

            if (text == MultiLanUnique.TDC_MANAGEMENT_LOCATION.ToString()) // 위치형상화
            {
                MainControl.ChangeView(MainClassType.Location, SubClassType.None);
            }
            else if (text == MultiLanUnique.TDC_MANAGEMENT_MONITOR.ToString()) // 모니터링
            {
                MainControl.ChangeView(MainClassType.Monitor, SubClassType.None);
            }
            else if (text == MultiLanUnique.TDS_ADD_USER.ToString()) // 사용자추가
            {
                MainControl.ChangeView(unis.datamodel.MainClassType.Employee, SubClassType.Add);
            }
            else if (text == MultiLanUnique.TDS_DELETE_USER.ToString()) // 사용자삭제
            {
                MainControl.ChangeView(unis.datamodel.MainClassType.Employee, SubClassType.Delete);
            }
            else if (text == MultiLanUnique.TDS_TERMINAL_USER_MGR.ToString()) // 단말기 사용자
            {
                MainControl.ChangeView(unis.datamodel.MainClassType.Employee, SubClassType.TerminalUserMgr);
            }
            else if (text == MultiLanUnique.TDM_SEND_TO_TERMINAL.ToString()) // 단말기 사용자 전송
            {
                MainControl.ChangeView(unis.datamodel.MainClassType.Employee, SubClassType.SendUserToTerminal);
            }
            else if (text == MultiLanUnique.TDS_MKEY_MANAGEMENT.ToString()) // 
            {
                MainControl.ChangeView(unis.datamodel.MainClassType.Employee, SubClassType.MobileKeyIssueManagements);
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
            else if (text == MultiLanUnique.TDT_BLACKLIST_DOWNLOAD.ToString()) // 
            {
                MainControl.ChangeView(unis.datamodel.MainClassType.Blacklist, SubClassType.BlacklistDownload);
            }
            else if (text == MultiLanUnique.TDT_DELETE_BLACKLIST.ToString()) // 
            {
                MainControl.ChangeView(unis.datamodel.MainClassType.Blacklist, SubClassType.Delete);
            }
            else if (text == MultiLanUnique.TDS_ADD_VISITOR.ToString()) // 
            {
                MainControl.ChangeView(unis.datamodel.MainClassType.Visitor, SubClassType.Add);
            }
            else if (text == MultiLanUnique.TDS_DELETE_VISITOR.ToString()) // 
            {
                MainControl.ChangeView(unis.datamodel.MainClassType.Visitor, SubClassType.Delete);
            }
            else if (text == MultiLanUnique.TDM_VISITOR_SEARCH.ToString()) // 
            {
                MainControl.ChangeView(unis.datamodel.MainClassType.Visitor, SubClassType.SearchUserAuthType);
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
            else if (text == MultiLanUnique.TDM_LOG_MNG.ToString()) // 로그 조회
            {
                if (!SystemConfig.LogonInfo.auth.LogMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDM_LOG_MNG));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.SearchLogData);
            }
            else if (text == MultiLanUnique.TDS_SEARCH_AUDITSERVER.ToString()) // 
            {
                if (!SystemConfig.LogonInfo.auth.LogMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDM_LOG_MNG));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.SearchLogData1);
            }
            else if (text == MultiLanUnique.TDS_SEARCH_AUDITTERMINAL.ToString()) // 
            {
                if (!SystemConfig.LogonInfo.auth.LogMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDM_LOG_MNG));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.SearchLogData2);
            }
            else if (text == MultiLanUnique.TDS_OUTPUT_WORK_STATE.ToString()) // 
            {
                if (!SystemConfig.LogonInfo.auth.Tna_outWorkState)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_WORK_STATE));
                    return;
                }

                SearchWorkStateFm dlg = new SearchWorkStateFm();
                dlg.ShowDialog(this);
            }
            else if (text == MultiLanUnique.TDS_OUTPUT_MEAL_HISTORY.ToString()) // 
            {
                if (!SystemConfig.LogonInfo.auth.Meal_outRecord)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_HISTORY));
                    return;
                }

                SearchRecordFm dlg = new SearchRecordFm();
                dlg.ShowDialog(this);
            }
            else if (text == MultiLanUnique.TDM_MNG_USERBATCH.ToString()) // 사용자 작업 코드 일괄 배치 작업
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.UserBatch);
            }
            else if (text == MultiLanUnique.TDM_DATA_QEERY.ToString()) // 데이터 검색
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.SearchUserData);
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
            else if (text == MultiLanUnique.TDM_IMPORT_LOG.ToString()) // 인증 기록 가져오기
            {
                if (!SystemConfig.LogonInfo.auth.LogMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDM_LOG_MNG));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.ImportLog);
            }
            else if (text == MultiLanUnique.TDM_ENVIRONMENT_SETTINGS.ToString()) // 환경설정
            {
                if (SystemConfig.RemoteConfig.General.MenuCollapsed)
                    SlideHide();

                if (SystemConfig.LogonInfo.auth.SetMgr)
                    MainControl.ChangeView(MainClassType.Envirenment, 0);
                else
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_ENVIRONMENT_SETTINGS));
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
            else if (text == MultiLanUnique.TDS_SETUP_ADMIN.ToString()) // 
            {
                MainControl.ChangeView(MainClassType.Terminal, SubClassType.TerminalAdmin);
            }
            else if (text == MultiLanUnique.TDS_UPGRADE_FIRMWARE.ToString()) // 
            {
                MainControl.ChangeView(MainClassType.Terminal, SubClassType.SendFirmware);
            }
            else if (text == MultiLanUnique.TDT_USERFILE_DOWNLOAD.ToString()) // 
            {
                MainControl.ChangeView(MainClassType.Terminal, SubClassType.SendUserFile);
            }
            else if (text == MultiLanUnique.TDS_DELETE_TERMINAL.ToString()) // 
            {
                MainControl.ChangeView(MainClassType.Terminal, SubClassType.Delete);
            }
            else if (text == MultiLanUnique.TDS_ADD_TERMINAL.ToString()) // 
            {
                MainControl.ChangeView(MainClassType.Terminal, SubClassType.Add);
            }
            else if (text == MultiLanUnique.TDS_SETUP_TERMINAL.ToString()) // 
            {
                MainControl.ChangeView(MainClassType.Terminal, SubClassType.TerminalOption);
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
            else if (text == MultiLanUnique.TDS_TITLE_MAPSETDRAWING.ToString()) // 
            {
                MainControl.ChangeView(MainClassType.Location, SubClassType.MapLocation);
            }
            else if (text == MultiLanUnique.TDS_TITLE_MAPSETTERMINAL.ToString()) // 
            {
                MainControl.ChangeView(MainClassType.Location, SubClassType.TerminalLocation);
            }
            else if (text == MultiLanUnique.TDT_WIZARDMAP.ToString()) // 
            {
                MainControl.ChangeView(MainClassType.Location, SubClassType.WizardMap);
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
            else if (text == MultiLanUnique.TDS_TIMEZONE.ToString()) // 
            {
                MainControl.ChangeView(MainClassType.Access, SubClassType.TimeZone);
            }
            else if (text == MultiLanUnique.TDS_ACCESSTIME.ToString()) // 
            {
                MainControl.ChangeView(MainClassType.Access, SubClassType.AccessTime);
            }
            else if (text == MultiLanUnique.TDS_ACCESSAREA.ToString()) // 
            {
                MainControl.ChangeView(MainClassType.Access, SubClassType.AccessArea);
            }
            else if (text == MultiLanUnique.TDS_ACCESSGROUP.ToString()) // 
            {
                MainControl.ChangeView(MainClassType.Access, SubClassType.AccessGroup);
            }
            else if (text == MultiLanUnique.TDT_WIZARD_ACCESS.ToString()) // 
            {
                MainControl.ChangeView(MainClassType.Access, SubClassType.AccessWizard);
            }
            else if (text == MultiLanUnique.TDS_TITLE_ACCESSINFOSEND.ToString()) // 
            {
                MainControl.ChangeView(MainClassType.Access, SubClassType.SendAccessToTerminal);
            }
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
            else if (text == MultiLanUnique.TDM_GROUP_SHIFT_SETTINS.ToString()) // 출입그룹 shift 설정  TDM_SET_ACCESSGROUP_SHIFT
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.AccessGroupSchedule);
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




            else if (text == MultiLanUnique.TDM_CHANGE_MASTERPWD.ToString()) // 마스터 비밀번호 변경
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
            
            
            else if (text == MultiLanUnique.TDM_IMPORT_USER.ToString()) // 사용자 가져오기
            {
                if (!SystemConfig.LogonInfo.auth.RegInfo)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT));
                    return;
                }
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.ImportUser);
            }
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
            

        }
    }
     

}

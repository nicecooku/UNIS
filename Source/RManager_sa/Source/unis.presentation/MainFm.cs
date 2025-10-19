using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.presentation.splash;
using System.Threading;
using unis.presentation.view;
using unis.presentation.view.monitor;
using unis.presentation.view.terminal;
using unis.presentation.view.user;
using unis.datamodel;
using System.Collections;
using unis.socket.client;
using unis.presentation.view.visitor;
using unis.presentation.view.blacklist;
using unis.presentation.view.access;
using unis.presentation.view.work;
using unis.presentation.view.meal;
using unis.common;
using unis.socket;
using System.Runtime.InteropServices;
using unis.common.converter;
using unis.presentation.view.map;
using unis.presentation.view.setting;
using unis.presentation.popup;
using unis.presentation.view.menu;
using unis.presentation.view.menu.tool;
//using AnimatorNS;
using UNIONCOMM.SDK.UCBioBSP;
using System.Diagnostics;
using unis.presentation.view.work.wizard;
using unis.presentation.view.meal.wizard;
using unis.presentation.view.menu.wiegand;

namespace unis.presentation
{

    public partial class MainFm : Form
    {
        /// <summary>
        /// 로그 기록
        /// </summary>
        private LogManager log = new common.LogManager(LogType.Manager);
        private LogManager udb_log = new common.LogManager(LogType.Database);

        #region Delegate
        //public delegate void UpdateDelegate(JOB info, int id);
        //public event UpdateDelegate onUpdate;

        /// <summary>
        /// 비동기 리스트 갱신을 위한 델리게이트
        /// </summary>
        public delegate void SetListDelegate();
        #endregion

        #region Popup Notifier
        /// <summary>
        /// 사용자 추가, 수정 삭제 시 알람 팝업
        /// </summary>
        public PopupNotifierFm NotifierFm;
        #endregion

        #region Form Theme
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

        //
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
        #endregion

        #region Window Animation
        // 화면 전환 효과
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int AnimateWindow(IntPtr hwand, int dwTime, int dwFlags);
        private const Int32 AW_ACTIVATE = 0X00020000;
        private const Int32 AW_BLEND = 0X00080000;
        #endregion

        #region Main Control Initialize
        // main controls

        ucMonitorView m_monitor = null;
        ucTerminalView m_terminal = null;
        ucEmployee m_employee = null;
        ucVisitorView m_visitor = null;
        ucBlacklistView m_blacklist = null;
        ucAccess m_access = null;
        ucTerminalMapView m_location = null;
        ucWorkView m_tna = null;
        ucMealView m_meal = null;

#if _UNIS_BASIC
        ucMainView_Basic m_main = null;
        ucSiteMapView_Basic m_sitemap = null;
        ucLogonView_Basic m_logon = null;
#else
        ucMainView m_main = null;
        ucSiteMapView m_sitemap = null;
        ucLogonView m_logon = null;
#endif
        //ucExitView m_exit = null;

        /// <summary>
        /// 메인 컨트롤 리스트 
        /// </summary>
        Dictionary<MainClassType, Control> m_ctrlList = new Dictionary<MainClassType, Control>();
        // end main controls
        #endregion

        #region Slide Tab Menu
        /// <summary>
        /// Slide Tab
        /// </summary>
        private ucSlideTabMenu m_slideTab;

        /// <summary>
        /// Slide Show Menu
        /// </summary>
        private bool m_showSlideMenu;
        #endregion

        #region Thread instance
        /// <summary>
        /// 통신 연결 유무 체크
        /// </summary>
        private Thread m_socketCheckThread;
        /// <summary>
        /// 사원 정보
        /// </summary>
        private Thread m_userThread1;
        /// <summary>
        /// 방문객 정보
        /// </summary>
        private Thread m_userThread2;

        private UDBClient m_checkUDB;
        #endregion


        public MainFm()
        {
            InitializeComponent();

            log.Info("<---------- Start UNIS Remote Manager ---------->");

            #region Init Load
            // 오른쪽 하단 팝업 초기화 
            InitNotifierFm();

            // 스크린 사이즈의 80%로 사이즈 조정. 2015.11.13 이재우
            //Screen sc = Screen.PrimaryScreen;
            //if (sc.Bounds.Width >= 1280) this.Size = new System.Drawing.Size((int)(sc.Bounds.Width * 0.8), (int)(sc.Bounds.Height * 0.8));
            Rectangle rc = Screen.GetWorkingArea(this);
            if (rc.Size.Width >= 1280) this.Size = new System.Drawing.Size((int)(rc.Size.Width * 0.8), (int)(rc.Size.Height * 0.8));
            this.CenterToScreen();
            Global.MainFormSize = this.Size;

            Splasher.Status = "Start Main Form";

            lblTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDT_REMOTEMANAGER);

            //더블버퍼링을 써서 화면 깜박임 방지
            this.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, true);
            #endregion

            #region 서버 및 데이터베이스 서버 연결 확인
            if (!SystemConfig.isSvrConnected || !SystemConfig.isUDBSvrConnected)
            {
                Splasher.Close();
                ChangeSvrAddreFm changeSvrDlg = new ChangeSvrAddreFm();
                if (changeSvrDlg.ShowDialog(this) == DialogResult.OK)
                {
                    log.Info("UNIS Server Disconnected");
                    log.Info("<---------- Stop UNIS Remote Manager ---------->");
                    XmlManager.XMLSerialize(string.Format(@"{0}\config\RManager.xml", Global.StartupPath), SystemConfig.RemoteConfig, typeof(RManager));
                    Environment.Exit(Environment.ExitCode);
                }
                else
                {
                    if (!SystemConfig.isUDBSvrConnected)
                    {
                        log.Info("Database Server Disconnected");
                        log.Info("<---------- Stop UNIS Remote Manager ---------->");
                        Environment.Exit(Environment.ExitCode);
                    }
                }
            }
            #endregion

            #region 지문 정보 초기화
            Global.ucBioAPI = new UCBioAPI();
            UCBioAPI.Type.VERSION version = new UCBioAPI.Type.VERSION();
            Global.ucBioAPI.GetVersion(out version);
            Global.UCBioBSPVersion = string.Format("{0}.{1}.{2}.{3}", version.Major1, version.Major2, version.Minor1, version.Minor2);
            SetBioBSPInfo();
            Global.ucBioAPI.SetCaptureQuality(0, (uint)SystemConfig.RemoteConfig.General.CaptureQulity, 0, 0);
            SystemConfig.ServerConfig.FingerPrint.DeviceID = UCBioAPI.Type.DEVICE_ID.NONE;

            InitializeFastSearchEngine();
            #endregion

            #region 최초 마스터 비밀번호인지 확인
            if (string.IsNullOrEmpty(SystemConfig.ServerConfig.MasterPwd) || SystemConfig.ServerConfig.MasterPwd == "1")
            {
                Splasher.Hide();
                ChangeMasterPwdFm masterDlg = new ChangeMasterPwdFm();
                masterDlg.SetPwd(SystemConfig.ServerConfig.MasterPwd);
                if (masterDlg.ShowDialog() == DialogResult.Cancel)
                    Environment.Exit(Environment.ExitCode);

                Splasher.Show();
            }

            #endregion

            #region 로그인 화면 Instance 생성 및 전환
            Splasher.Status = "Initialize logon control";

            // logon view 로 시작
            SystemConfig.LogonInfo.bChangePasswd = false;

#if _UNIS_BASIC
            m_logon = new ucLogonView_Basic();
            m_logon.Dock = DockStyle.Fill;
            m_logon.onLogonStatus += new ucLogonView_Basic.LogonStatusDelegate(m_logon_onLogonStatus);
#else
            m_logon = new ucLogonView();
            m_logon.Dock = DockStyle.Fill;
            m_logon.onLogonStatus += new ucLogonView.LogonStatusDelegate(m_logon_onLogonStatus);
#endif
            this.pnlMain.Controls.Add(m_logon);
            WinAPI.SetForegroundWindow(this.Handle);


            #region 로그인 인증 처리 (팝업 로그인 화면)
            // 로그인 인증 처리      
            //Splasher.Hide();
            //LogonFm logon = new LogonFm(-1);
            //if (logon.ShowDialog(this) == DialogResult.Cancel)
            //{
            //    Splasher.Close();
            //    log.Info("<---------- Stop UNIS Remote Manager ---------->");
            //    Environment.Exit(Environment.ExitCode);
            //}
            //Splasher.Show();
            //Start();
            //btnClose.Visible = true;
            #endregion
            #endregion

            Splasher.Close();
        }

        #region 폼 로드
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // 애니메이션 효과 적용 (슬라이드 블랜드)
            AnimateWindow(this.Handle, 300, AW_ACTIVATE | AW_BLEND);

            //this.Size.Height = sc.Bounds.Height * 0.8;
            //this.Size.Width = sc.Bounds.Width * 0.8;
        }
        #endregion

        #region 지문 초기화
        private bool InitializeFastSearchEngine()
        {
            // 지문 체크 레벨 지정
            SystemConfig.ServerConfig.FingerPrint.levelSameFp = 5;

            // 유사지문 등록여부
            if (SystemConfig.ServerConfig.FingerPrint.regSameFp == 0 || SystemConfig.ServerConfig.Gerneral.blacklist == 1) // 허용안함 ==> Fast Search 사용 ==> 없으면 생성, 블랙리스트 사용시 동일지문 체크위해 사용함.
            {
                if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == false)
                {
                    Global.BioAPI_fastSearch = new UCBioAPI.FastSearch(Global.ucBioAPI);
                    uint err = Global.BioAPI_fastSearch.InitEngine();
                    if (err == UCBioAPI.Error.NONE)
                    {
                        SystemConfig.ServerConfig.FingerPrint.InitFastSearch = true;
                        UCBioAPI.FastSearch.INIT_INFO_0 InitInfo;

                        err = Global.BioAPI_fastSearch.GetInitInfo(out InitInfo);
                        if (err == UCBioAPI.Error.NONE)
                        {
                            InitInfo.SearchType = 2; /* 0 = Default / 1 = MaxScore Method / 2 = NSearch */
                            Global.BioAPI_fastSearch.SetInitInfo(InitInfo);
                        }

                    }
                    else
                    {
                        AlarmMsgPopup.Show(string.Format("Failed to initialize FastSearch Engine! (Error : 0x{0:D2}x)", err));
                        SystemConfig.ServerConfig.FingerPrint.InitFastSearch = false;
                    }
                }
            }
            else // 유사지문 허용 ==> Fast Search 필요없음 ==> 있으면 해지
            {
                if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == true)
                {
                    Global.BioAPI_fastSearch = new UCBioAPI.FastSearch(Global.ucBioAPI);
                    uint err = Global.BioAPI_fastSearch.TerminateEngine();
                    //UCBioAPI_TerminateFastSearchEngine(sc.hUCBioAPI);

                    SystemConfig.ServerConfig.FingerPrint.InitFastSearch = false;
                }
            }
            return true;
        }
        #endregion

        #region 로그인 결과
        void m_logon_onLogonStatus(DialogResult dResult)
        {
            this.TopMost = false;
            if (dResult == DialogResult.OK)
            {
                if (SystemConfig.LogonInfo.bChangePasswd)
                {
                    ChangeRemotePwdFm dlg = new ChangeRemotePwdFm();
                    if (dlg.ShowDialog() == DialogResult.Cancel)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MUST_CHANGE_PWD));
                        log.Info("<---------- Stop UNIS Remote Manager ---------->");
                        Environment.Exit(Environment.ExitCode);
                    }
                }

                this.Invoke(new MethodInvoker(delegate() { Start(); }));
            }
            else if (dResult == DialogResult.Cancel)
            {
                //Splasher.Close();
                log.Info("<---------- Stop UNIS Remote Manager ---------->");
                Environment.Exit(Environment.ExitCode);
            }
        }
        #endregion

        #region 시스템 시작
        /// <summary>
        /// 시스템 시작
        /// </summary>
        private void Start()
        {
            // 소켓 이벤트 달기
            SocketManager.Client.onSocketReceive += new EventHandler<unis.datamodel.SocketReceivedInfoEvent>(Server_onSocketReceive);

            // 실시간 인증 사진 팝업 초기화
            PicturePopup.RealTime = new RealTimePicture();
            // 리스트 클릭 시 인증 사진 팝업 초기화
            PicturePopup.ListClick = new ListClickPicture();

            // 데이터베이스에서 등록된 사용자 카운트 가져오기
            int nUserCount = 0;
            SocketManager.UDBClient.dbGetRecordCount("tUser", "", ref nUserCount);

            // 사용자가 10명 미만이고 국내가 아닐 경우 데모용으로 근태, 식수 사용 가능
            //Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.InstalledUICulture;            
            if (nUserCount < 10 && Thread.CurrentThread.CurrentCulture.Name != "ko-KR")
            {
                SystemConfig.bUnisWork = true;
                SystemConfig.bUnisMeal = true;
            }

            // 데이터베이스 정보 가져오기
            m_logon.lblStatus.Text = Splasher.Status = "Load database infomation";
            LoadGeneralDB();

            // 모든 화면 컨트롤 초기화
            m_logon.lblStatus.Text = Splasher.Status = "Initialize Control";
            try { InitControl(); }
            catch (Exception ex) { MessageBox.Show(Common.ExtractExceptionMsg(ex)); }

            // 모든 화면 멀티 언어 적용
            m_logon.lblStatus.Text = Splasher.Status = "Initialize Control Text";
            InitControlText();

            // 모든 화면 폰트 적용
            InitFont();

            // 모든 화면 기본 데이터값 설정
            m_logon.lblStatus.Text = Splasher.Status = "Initialize basic data";
            InitData();

            //m_main.Msg(MultiLanguage.GetText(MultiLanUnique.TDS_LOADUSERINFO));
            string strQ2 = "";
            if (SystemConfig.LogonInfo.auth.mgrScope == 2) // 전체
                strQ2 = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID", Global.USER_VISITOR);
            else if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
                strQ2 = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID and (b.C_Office = '{1}' or b.C_Office = '{2}') ", Global.USER_VISITOR, Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice);
            else // 부서
                strQ2 = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID and (b.C_Post = '{1}' or b.C_Post = '{2}') ", Global.USER_VISITOR, Global.NONE_DEFINED, SystemConfig.LogonInfo.cPost);

            string strQ2EM = "";
            if (SystemConfig.LogonInfo.auth.mgrScope == 2) // 전체
            {
                strQ2EM = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID ", Global.USER_EMPLOYE);
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
            {
                strQ2EM = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID  and (b.C_Office = '{1}' or b.C_Office = '{2}') ", Global.USER_EMPLOYE, Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice);
            }
            else // 부서
            {
                strQ2EM = string.Format(" where a.L_Type = {0} and a.L_ID = b.L_UID  and (b.C_Office = '{1}' or b.C_Office = '{2}') and (b.C_Post = '{3}' or b.C_Post = '{4}') ", Global.USER_EMPLOYE, Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice, Global.NONE_DEFINED, SystemConfig.LogonInfo.cPost);
            }
            
            int nTotlaEmpCount = 0;
            SocketManager.UDBClient.dbGetRecordCount("tUser a, tEmploye b", strQ2EM, ref nTotlaEmpCount);
            int nTotalVisitorCount = 0;
            SocketManager.UDBClient.dbGetRecordCount("tUser a, tVisitor b", strQ2, ref nTotalVisitorCount);

            SystemConfig.UserInfo = new Users(nUserCount);
            SystemConfig.EmployeeInfo = new Employees(nTotlaEmpCount);
            SystemConfig.VisitorInfo = new Visitors(nTotalVisitorCount);
            //SystemConfig.UserCardInfo = new UserCards();

            //if (nUserCount > 1000)
            {
                //m_userThread = new Thread(new ThreadStart(GetUserDB));
                //m_userThread.IsBackground = true;
                //m_userThread.Start();

                // 사용자 관련 데이터베이스 정보 및 초기화는 스레드로 처리 (다수의 사용자 존재 시 시작이 늦어짐)                
                m_userThread1 = new Thread(new ThreadStart(GetEmployeeDB));
                m_userThread1.IsBackground = true;
                m_userThread1.Start();

                m_userThread2 = new Thread(new ThreadStart(GetVisitorDB));
                m_userThread2.IsBackground = true;
                m_userThread2.Start();
            }
            //else
            //{
            //    // 1000명 미만일 경우는 스레드 처리하지 않고 바로 가져오기
            //    GetUserDB();
            //}

            //DVR 정보 가져오기
            GetDVRInfo();

            // 소켓 체크 스레드
            m_socketCheckThread = new Thread(new ThreadStart(CheckSocket));
            m_socketCheckThread.IsBackground = true;
            m_socketCheckThread.Start();

            // 메인 화면 변환 이벤트
            MainControl.onChangedMainControl += new MainControl.ChangeMainClassHandler(MainControl_onChangedMainControl);
            // 슬라이드 메뉴 클릭 이벤트
            MainControl.onShowSlideMenu += new MainControl.ShowSlideHandler(MainControl_onShowSlideMenu);

            // 메인 화면으로 전환
            SelectPanel(MainClassType.Main);

            // 클라이언트 로그인 정보 서버로 전송
            SocketFunction socFunction = new SocketFunction();
            socFunction.SendClientLogon();

            // 로그인 컨트롤 삭제
            m_logon.Visible = false;
            pnlMain.Controls.Remove(m_logon);
            m_logon.Dispose();
            m_logon = null;
        }


        #endregion

        #region 기본적인 정보 DB 로드
        //ManualResetEvent m_manualResetEvt = new ManualResetEvent(false);
        private void LoadGeneralDB()
        {
            DBFunction dbFunc = new DBFunction();

            //SystemConfig.UserInfo = new Users();
            //// 사원 정보
            //m_logon.lblStatus.Text = Splasher.Status = "Load employee database infomation";
            //SystemConfig.EmployeeInfo = new Employees();
            //m_dbFunc.GetEmployeeList();
            //// 방문객 정보
            //m_logon.lblStatus.Text = Splasher.Status = "Load visitor database infomation";
            //SystemConfig.VisitorInfo = new Visitors();
            //m_dbFunc.GetVisitorList();           

            // 내방자 정보
            //SystemConfig.VisitedInfo = new Visiteds();
            //m_logon.lblStatus.Text = Splasher.Status = "Load visitord database infomation";
            //m_dbFunc.GetVisitedList();

            // 단말기 정보
            Splasher.Status = "Load terminal database infomation";
            SystemConfig.TerminalInfo = new Terminals();
            SystemConfig.TerminalInfo = dbFunc.GetTerminals();

            try
            {
                // 사업장 코드 정보
                m_logon.lblStatus.Text = Splasher.Status = "Load cOffice database infomation";
                if (SystemConfig.LogonInfo.auth.mgrScope == 1) // 사업장 관리자
                {
                    SystemConfig.BranchInfo = new CodeNames();
                    SystemConfig.BranchInfo.Add(Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                    SystemConfig.BranchInfo.Add(dbFunc.GetCodeNameList(DBTable.cOffice, string.Format("Where C_Code = '{0}'", SystemConfig.LogonInfo.cOffice)).GetCodeName(SystemConfig.LogonInfo.cOffice));
                }
                else
                    SystemConfig.BranchInfo = dbFunc.GetCodeNameList(DBTable.cOffice);

                // 부서 코드 정보
                m_logon.lblStatus.Text = Splasher.Status = "Load cPost database infomation";
                if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서 관리자
                {
                    SystemConfig.DepartmentInfo = new CodeNames();
                    SystemConfig.DepartmentInfo.Add(Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                    SystemConfig.DepartmentInfo.Add(dbFunc.GetCodeNameList(DBTable.cPost, string.Format("Where C_Code = '{0}'", SystemConfig.LogonInfo.cPost)).GetCodeName(SystemConfig.LogonInfo.cPost));
                }
                else
                    SystemConfig.DepartmentInfo = dbFunc.GetCodeNameList(DBTable.cPost);

                // 직위 코드 정보
                m_logon.lblStatus.Text = Splasher.Status = "Load cStaff database infomation";
                SystemConfig.StaffInfo = dbFunc.GetCodeNameList(DBTable.cStaff);
                // 휴일 코드 정보
                m_logon.lblStatus.Text = Splasher.Status = "Load cHoliday database infomation";
                SystemConfig.HolidayInfo = dbFunc.GetCodeNameList(DBTable.cHoliday);

                // 권한 코드 정보
                m_logon.lblStatus.Text = Splasher.Status = "Load cAuthority database infomation";
                SystemConfig.AuthorityInfo = dbFunc.GetCodeNameList(DBTable.cAuthority);
                // 출입 그룹 코드 정보
                m_logon.lblStatus.Text = Splasher.Status = "Load cAccessGroup database infomation";
                SystemConfig.AccessInfo = dbFunc.CreateRestrictAccessGroupList();

                // 안티패스백 코드 정보
                m_logon.lblStatus.Text = Splasher.Status = "Load cPassback database infomation";
                SystemConfig.AntiPassbackInfo = dbFunc.GetAntiPassbackList();

                if (true)//SystemConfig.bUnisWork)
                {
                    // 근태 구성 정보
                    SystemConfig.ServerConfig.TNA = dbFunc.GetWorkConfig();

                    // 근태 정보
                    m_logon.lblStatus.Text = Splasher.Status = "Load work shift database infomation";
                    SystemConfig.WorkShiftInfo = dbFunc.GetWorkShiftList();
                    // 근무 형태 정보
                    m_logon.lblStatus.Text = Splasher.Status = "Load work type database infomation";
                    SystemConfig.WorkTypeInfo = dbFunc.GetWorkTypeList();
                    // 지급 금액 정보
                    m_logon.lblStatus.Text = Splasher.Status = "Load work money database infomation";
                    SystemConfig.WorkMoneyInfo = dbFunc.GetWorkMoneyList();
                }
                if (true)//SystemConfig.bUnisMeal)
                {
                    // 식수 코드 정보
                    Splasher.Status = "Load meal type database infomation";
                    SystemConfig.MealTypeInfo = dbFunc.GetMealTypeList();
                }
            }
            catch { }

            // 요일 멀티 언어 적용
            SystemConfig.yoil[0] = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK0);
            SystemConfig.yoil[1] = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK1);
            SystemConfig.yoil[2] = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK2);
            SystemConfig.yoil[3] = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK3);
            SystemConfig.yoil[4] = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK4);
            SystemConfig.yoil[5] = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK5);
            SystemConfig.yoil[6] = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK6);

        }

        private void GetUserDB()
        {
            //SystemConfig.CurrentStatus = CurrentProgressStatus.LoadUserInfo;

            UDBClient udbClient = new UDBClient("UserThreadSocket");
            try
            {
                string Version = "";
                byte retVal = udbClient.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    //udb_log.Info(string.Format("User Thread UDB Version : {0}", Version));

                    string dest = "";
                    if (udbClient.dbGetsource(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        Thread.Sleep(1000);
                        if (udbClient.dbGetsource(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            udb_log.Error("[C:UDB] Fail to get UNIS_Database Source.");
                            udbClient.svrDisconnect();
                            return;
                        }
                    }
                    if (udbClient.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        Thread.Sleep(1000);
                        if (udbClient.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd) != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            udb_log.Error("[C:UDB] Fail to connect UNIS_Database");
                            udbClient.svrDisconnect();
                            return;
                        }

                    }
                }
                else
                {
                    udb_log.Error("[C:UDB] Fail to connect UDB_Server!");
                    return;
                }

                DBFunction m_dbFunc = new DBFunction();
                m_dbFunc.onUpdateMsg += m_dbFunc_onUpdateMsg;

                //SystemConfig.UserInfo = new Users();
                //SystemConfig.EmployeeInfo = new Employees();
                //SystemConfig.VisitorInfo = new Visitors();
                //SystemConfig.UserCardInfo = new UserCards();

                m_dbFunc.GetEmployeeListEx(SystemConfig.UserInfo, SystemConfig.EmployeeInfo, udbClient); // 사원 정보
                m_dbFunc.GetVisitorListEx(SystemConfig.UserInfo, SystemConfig.VisitorInfo, udbClient);  // 방문자 정보
                //SystemConfig.UserCardInfo = m_dbFunc.GetUserCards(udbClient);   // 카드 정보

            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
            finally
            {
                udbClient.dbDisconnect();
                udbClient.svrDisconnect();
            }

            m_main.Msg("TDS_INIT_EMPLOYELIST", MultiLanguage.GetText(MultiLanUnique.TDS_INIT_EMPLOYELIST));
            //this.SafeInvoke(s => m_employee.InitData());
            SetListDelegate setEmpListDelegate = new SetListDelegate(m_employee.InitData);
            IAsyncResult aResult = setEmpListDelegate.BeginInvoke(null, null);
            m_main.Msg("TDS_INIT_EMPLOYELIST", null);

            m_main.Msg("TDS_INIT_VISITORLIST", MultiLanguage.GetText(MultiLanUnique.TDS_INIT_VISITORLIST));
            //this.SafeInvoke(s => m_visitor.InitData());
            SetListDelegate setVstListDelegate = new SetListDelegate(m_visitor.InitData);
            aResult = setVstListDelegate.BeginInvoke(null, null);
            m_main.Msg("TDS_INIT_VISITORLIST", null);

            this.SafeInvoke(s => m_blacklist.InitData());

            //m_main.Msg("");
            //SystemConfig.CurrentStatus = CurrentProgressStatus.Ready;
        }

        private void GetEmployeeDB()
        {
            m_main.Msg("TDS_LOADUSERINFO", MultiLanguage.GetText(MultiLanUnique.TDS_LOADUSERINFO));

            UDBClient udbClient = new UDBClient("GetEmployeeListExUDB");
            try
            {
                string Version = "";
                byte retVal = udbClient.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    //udb_log.Info(string.Format("User Thread UDB Version : {0}", Version));
                    string dest = "";
                    if (udbClient.dbGetsource(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        Thread.Sleep(1000);
                        if (udbClient.dbGetsource(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            udb_log.Error("[C:UDB] Fail to get UNIS_Database Source.");
                            udbClient.svrDisconnect();
                            return;
                        }
                    }
                    if (udbClient.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        Thread.Sleep(1000);
                        if (udbClient.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd) != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            udb_log.Error("[C:UDB] Fail to connect UNIS_Database");
                            udbClient.svrDisconnect();
                            return;
                        }

                    }
                }
                else
                {
                    udb_log.Error("[C:UDB] Fail to connect UDB_Server!");
                    return;
                }

                DBFunction m_dbFunc = new DBFunction();
                m_dbFunc.onUpdateMsg += m_dbFunc_onUpdateMsg;

                m_dbFunc.GetEmployeeListEx(SystemConfig.UserInfo, SystemConfig.EmployeeInfo, udbClient); // 사원 정보               
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
            finally
            {
                udbClient.dbDisconnect();
                udbClient.svrDisconnect();
            }

            //m_manualResetEvt.WaitOne();

            m_main.Msg("TDS_INIT_EMPLOYELIST", MultiLanguage.GetText(MultiLanUnique.TDS_INIT_EMPLOYELIST));
            //this.SafeInvoke(s => m_employee.InitData());
            SetListDelegate setEmpListDelegate = new SetListDelegate(m_employee.InitData);
            IAsyncResult aResult = setEmpListDelegate.BeginInvoke(null, null);
            m_main.Msg("TDS_INIT_EMPLOYELIST", null);


            this.SafeInvoke(s => m_blacklist.InitData());

            m_main.Msg("TDS_LOADUSERINFO", null);
        }

        private void GetVisitorDB()
        {
            UDBClient udbClient = new UDBClient("GetVisitorListExUDB");
            try
            {
                string Version = "";
                byte retVal = udbClient.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    string dest = "";
                    if (udbClient.dbGetsource(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        Thread.Sleep(1000);
                        if (udbClient.dbGetsource(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            udb_log.Error("[C:UDB] Fail to get UNIS_Database Source.");
                            udbClient.svrDisconnect();
                            return;
                        }
                    }
                    if (udbClient.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        Thread.Sleep(1000);
                        if (udbClient.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd) != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            udb_log.Error("[C:UDB] Fail to connect UNIS_Database");
                            udbClient.svrDisconnect();
                            return;
                        }

                    }
                }
                else
                {
                    udb_log.Error("[C:UDB] Fail to connect UDB_Server!");
                    return;
                }

                DBFunction m_dbFunc = new DBFunction();
                m_dbFunc.onUpdateMsg += m_dbFunc_onUpdateMsg;

                m_dbFunc.GetVisitorListEx(SystemConfig.UserInfo, SystemConfig.VisitorInfo, udbClient);  // 방문자 정보

            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
            finally
            {
                udbClient.dbDisconnect();
                udbClient.svrDisconnect();
            }

            //m_manualResetEvt.WaitOne();

            m_main.Msg("TDS_INIT_VISITORLIST", MultiLanguage.GetText(MultiLanUnique.TDS_INIT_VISITORLIST));
            //this.SafeInvoke(s => m_visitor.InitData());
            SetListDelegate setVstListDelegate = new SetListDelegate(m_visitor.InitData);
            IAsyncResult aResult = setVstListDelegate.BeginInvoke(null, null);
            m_main.Msg("TDS_INIT_VISITORLIST", null);
        }

        //private void GetUserCardDB()
        //{
        //    UDBClient udbClient = new UDBClient("UserThreadSocket");
        //    try
        //    {
        //        string Version = "";
        //        byte retVal = udbClient.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version);
        //        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
        //        {
        //            string dest = "";
        //            if (udbClient.dbGetsource(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
        //            {
        //                Thread.Sleep(1000);
        //                if (udbClient.dbGetsource(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
        //                {
        //                    udb_log.Error("[C:UDB] Fail to get UNIS_Database Source.");
        //                    udbClient.svrDisconnect();
        //                    return;
        //                }
        //            }
        //            if (udbClient.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd) != (byte)UDBClient.DefRsp.RSP_OK)
        //            {
        //                Thread.Sleep(1000);
        //                if (udbClient.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd) != (byte)UDBClient.DefRsp.RSP_OK)
        //                {
        //                    udb_log.Error("[C:UDB] Fail to connect UNIS_Database");
        //                    udbClient.svrDisconnect();
        //                    return;
        //                }

        //            }
        //        }
        //        else
        //        {
        //            udb_log.Error("[C:UDB] Fail to connect UDB_Server!");
        //            return;
        //        }

        //        DBFunction m_dbFunc = new DBFunction();
        //        m_dbFunc.onUpdateMsg += m_dbFunc_onUpdateMsg;

        //        //SystemConfig.UserCardInfo = m_dbFunc.GetUserCards(udbClient);   // 카드 정보

        //        m_manualResetEvt.Set();
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Error(ex);
        //    }
        //    finally
        //    {
        //        udbClient.dbDisconnect();
        //        udbClient.svrDisconnect();
        //    }

        //}

        void m_dbFunc_onUpdateMsg(string msg, int cCount, int tCount)
        {
            m_main.Msg(msg, string.Format("{0} ({1}/{2})", MultiLanguage.GetText(msg), cCount, tCount));
            if (cCount >= tCount) m_main.Msg(msg, "");
        }

        void setEmpWork_onUpdate(JOB info, int id)
        {
            //if (onUpdate != null)
            //    onUpdate(info, id);

            m_employee.ModifyViewItemWithID(id);
        }

        private void GetDVRInfo()
        {
            SystemConfig.m_mapDVRInfo = new Dictionary<int, DvrInfo>();

            byte[] d_dvrID = new byte[4]; byte[] l_dvrID = new byte[4];
            byte[] d_dvrIP = new byte[100 + 1]; byte[] l_dvrIP = new byte[4];
            byte[] d_dvrPort = new byte[4]; byte[] l_dvrPort = new byte[4];
            byte[] d_dvrLoginID = new byte[100 + 1]; byte[] l_dvrLoginID = new byte[4];
            byte[] d_dvrLoginPW = new byte[100 + 1]; byte[] l_dvrLoginPW = new byte[4];
            byte[] d_prevTime = new byte[4]; byte[] l_prevTime = new byte[4];

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("iDVRInfo", 6, "",
                    "L_DVRID", UDBClient.DefColType.COL_LONG, d_dvrID, d_dvrID.Length, l_dvrID,
                    "C_DVRIP", UDBClient.DefColType.COL_VCHAR, d_dvrIP, d_dvrIP.Length, l_dvrIP,
                    "L_DVRPort", UDBClient.DefColType.COL_LONG, d_dvrPort, d_dvrPort.Length, l_dvrPort,
                    "C_DVRLoginID", UDBClient.DefColType.COL_VCHAR, d_dvrLoginID, d_dvrLoginID.Length, l_dvrLoginID,
                    "C_DVRLoginPW", UDBClient.DefColType.COL_VCHAR, d_dvrLoginPW, d_dvrLoginPW.Length, l_dvrLoginPW,
                    "L_PrevTime", UDBClient.DefColType.COL_LONG, d_prevTime, d_prevTime.Length, l_prevTime);

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        int nDvrID = BitConverter.ToInt32(d_dvrID, 0);
                        string strDvrIP = Common.GetString(d_dvrIP, 0, BitConverter.ToInt32(l_dvrIP, 0));
                        int nDvrPort = BitConverter.ToInt32(d_dvrPort, 0);
                        string strDvrLoginID = Common.GetString(d_dvrLoginID, 0, BitConverter.ToInt32(l_dvrLoginID, 0));
                        string strDvrLoginPW = Common.GetString(d_dvrLoginPW, 0, BitConverter.ToInt32(l_dvrLoginPW, 0));
                        int nPrevTime = BitConverter.ToInt32(d_prevTime, 0);

                        DvrInfo pInfo = new DvrInfo();
                        pInfo.dvrID = nDvrID;
                        pInfo.dvrIP = strDvrIP;
                        pInfo.dvrPort = nDvrPort;
                        pInfo.dvrLoginID = strDvrLoginID;
                        pInfo.dvrLoginPW = strDvrLoginPW;
                        pInfo.prevTime = nPrevTime;
                        SystemConfig.m_mapDVRInfo.Add(nDvrID, pInfo);
                    }
                }
            }
            catch { }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }
        }
        #endregion

        #region 화면 초기화
        private void InitControl()
        {
            m_logon.lblStatus.Text = Splasher.Status = "Initialize main control";

#if _UNIS_BASIC
            m_main = new ucMainView_Basic();
#else
            m_main = new ucMainView();
#endif

            m_logon.lblStatus.Text = Splasher.Status = "Initialize monitoring control";
            m_monitor = new ucMonitorView();
            m_monitor.onUpdateMonitor += m_monitor_onUpdateMonitor;
            m_monitor.UpdateServerStatus(0, SystemConfig.isUDBSvrConnected);
            m_monitor.UpdateServerStatus(1, SystemConfig.isSvrConnected);

            m_logon.lblStatus.Text = Splasher.Status = "Initialize terminal control";
            m_terminal = new ucTerminalView();
            m_terminal.onUpdateTerminal += new ucTerminalView.UpdateTerminalHandler(m_terminal_onUpdateTerminal);
            m_logon.lblStatus.Text = Splasher.Status = "Initialize user control";

            m_employee = new ucEmployee();
            m_employee.onChangeBlacklist += new ucEmployee.ChangeBlacklistHandler(m_user_onChangeBlacklist);
            m_logon.lblStatus.Text = Splasher.Status = "Initialize visitor control";

            m_visitor = new ucVisitorView();
            m_visitor.onChangeBlacklist += new ucVisitorView.ChangeBlacklistHandler(m_user_onChangeBlacklist);
            m_logon.lblStatus.Text = Splasher.Status = "Initialize blacklist control";

            m_blacklist = new ucBlacklistView();
            m_blacklist.onChangeBlacklist += new ucBlacklistView.ChangeBlacklistHandler(m_blacklist_onChangeBlacklist);

            m_logon.lblStatus.Text = Splasher.Status = "Initialize access control";

            m_access = new ucAccess();
            m_access.onUpdate += m_access_onUpdate;
            m_logon.lblStatus.Text = Splasher.Status = "Initialize location control";
            m_location = new ucTerminalMapView();
            if (SystemConfig.bUnisWork)
            {
                m_logon.lblStatus.Text = Splasher.Status = "Initialize tna control";
                m_tna = new ucWorkView();
                //m_tna.onUpdate += new ucWorkView.UpdateDelegate(m_tna_onUpdate);
            }
            if (SystemConfig.bUnisMeal)
            {
                m_logon.lblStatus.Text = Splasher.Status = "Initialize meal control";
                m_meal = new ucMealView();
            }
            m_logon.lblStatus.Text = Splasher.Status = "Initialize sitemap control";

#if _UNIS_BASIC
            m_sitemap = new ucSiteMapView_Basic();
#else
            m_sitemap = new ucSiteMapView();
#endif

            //m_logon.lblStatus.Text = Splasher.Status = "Initialize exit control";
            //m_exit = new ucExitView();
            //m_exit.onExit += new ucExitView.ExitHandler(m_exit_onExit);

            Control[] controlPanels;
            if (SystemConfig.bUnisWork && SystemConfig.bUnisMeal)
                controlPanels = new Control[11];
            else if (SystemConfig.bUnisWork || SystemConfig.bUnisMeal)
                controlPanels = new Control[10];
            else
                controlPanels = new Control[9];

            controlPanels[0] = m_main;
            controlPanels[1] = m_monitor;
            controlPanels[2] = m_terminal;
            controlPanels[3] = m_employee;
            controlPanels[4] = m_visitor;
            controlPanels[5] = m_blacklist;
            controlPanels[6] = m_access;
            controlPanels[7] = m_location;
            if (SystemConfig.bUnisWork && SystemConfig.bUnisMeal)
            {
                controlPanels[8] = m_tna;
                controlPanels[9] = m_meal;
                controlPanels[10] = m_sitemap;
            }
            else if (SystemConfig.bUnisWork)
            {
                controlPanels[8] = m_tna;
                controlPanels[9] = m_sitemap;
            }
            else if (SystemConfig.bUnisMeal)
            {
                controlPanels[8] = m_meal;
                controlPanels[9] = m_sitemap;
            }
            else
            {
                controlPanels[8] = m_sitemap;
            }

            for (int i = 0; i < controlPanels.Length; i++)
            {
                controlPanels[i].Visible = false;
                controlPanels[i].Dock = DockStyle.Fill;

            }
            this.pnlMain.Controls.AddRange(controlPanels);

            m_ctrlList.Add(MainClassType.Main, m_main);
            m_ctrlList.Add(MainClassType.Monitor, m_monitor);
            m_ctrlList.Add(MainClassType.Terminal, m_terminal);
            m_ctrlList.Add(MainClassType.Employee, m_employee);
            m_ctrlList.Add(MainClassType.Visitor, m_visitor);
            m_ctrlList.Add(MainClassType.Blacklist, m_blacklist);
            m_ctrlList.Add(MainClassType.Access, m_access);
            m_ctrlList.Add(MainClassType.Location, m_location);
            if (SystemConfig.bUnisWork)
                m_ctrlList.Add(MainClassType.TimeAndAttendance, m_tna);
            if (SystemConfig.bUnisMeal)
                m_ctrlList.Add(MainClassType.Meal, m_meal);
            m_ctrlList.Add(MainClassType.SiteMap, m_sitemap);



            m_slideTab = new ucSlideTabMenu();
            m_slideTab.onClose += new ucSlideTabMenu.CloseFormHandler(sf_onClose);
            m_slideTab.BringToFront();
            m_slideTab.MainFormSize = this.Size;
            //m_slideTab.Visible = true;
            m_slideTab.Size = new Size(m_slideTab.Width, this.Size.Height - (pnlTop.Height + pnlBottom.Height));
            m_slideTab.Location = new Point(this.Width, 25);

            //if (SystemConfig.RemoteConfig.General.MenuCollapsed)
            //{
            //    m_slideTab.Visible = false;
            //    m_slideTab.onClose += new ucSlideTabMenu.CloseFormHandler(sf_onClose);
            //}
            //else
            //{
            //    m_slideTab.Visible = true;

            //    m_slideTab.BringToFront();
            //    m_slideTab.Location = new Point(this.Width - 220, 25);
            //    m_slideTab.MainFormSize = this.Size;
            //    m_slideTab.Visible = true;
            //    //m_slideTab.SlideShow();

            //    pnlMain.Size = new Size(this.Width - (pnlLeft.Width + pnlRight.Width) - 220, this.Size.Height - (pnlTop.Height + pnlBottom.Height));

            //    m_slideTab.Size = new Size(m_slideTab.Width, this.Size.Height - (pnlTop.Height + pnlBottom.Height));
            //    m_slideTab.Location = new Point(this.Width - 220, 25);
            //}
            this.Controls.Add(m_slideTab);

        }

        private void InitControlText()
        {
            if (SystemConfig.RemoteConfig.General.Language == 1)
            {
                // 한국어인경우 한국어 지문 등록 화면 사용
                string path = string.Format("{0}\\UCBioBSPSkin.dll", Global.StartupPath);
                Global.ucBioAPI.SetSkinResource(path);
            }

            if (SocketManager.Client.IsConnected)
                lblTitle.Text = string.Format("{0} [{1} {2} : {3}] (CONNECT:{4})", MultiLanguage.GetText(MultiLanUnique.TDT_REMOTEMANAGER), MultiLanguage.GetText(MultiLanUnique.TDS_ADMIN_LOGON), SystemConfig.LogonInfo.uid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), SystemConfig.LogonInfo.sName, SystemConfig.CID);
            else
                lblTitle.Text = string.Format("{0} [{1} {2} : {3}] (DISCONNECT)", MultiLanguage.GetText(MultiLanUnique.TDT_REMOTEMANAGER), MultiLanguage.GetText(MultiLanUnique.TDS_ADMIN_LOGON), SystemConfig.LogonInfo.uid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), SystemConfig.LogonInfo.sName);

            this.Text = lblTitle.Text;

            // 각 화면 멀티 언어 적용
            m_main.InitControlText();
            m_monitor.InitControlText();
            m_terminal.InitControlText();
            m_employee.InitControlText();
            m_visitor.InitControlText();
            m_blacklist.InitControlText();
            m_access.InitControlText();
            m_location.InitControlText();
            if (SystemConfig.bUnisWork)
                m_tna.InitControlText();
            if (SystemConfig.bUnisMeal)
                m_meal.InitControlText();
            m_sitemap.InitControlText();

            m_slideTab.InitControlText();
        }

        private void InitFont()
        {
            try
            {
                Font font = new Font(string.IsNullOrEmpty(SystemConfig.RemoteConfig.General.FontName) ? this.Font.Name : SystemConfig.RemoteConfig.General.FontName,
                    SystemConfig.RemoteConfig.General.FontSize < 8 ? 8 : SystemConfig.RemoteConfig.General.FontSize,
                    SystemConfig.RemoteConfig.General.FontBold ? FontStyle.Bold : FontStyle.Regular);

                this.Font = font;
                this.ForeColor = Color.FromName(SystemConfig.RemoteConfig.General.FontColor);

                m_main.InitFont(font);
                m_main.ForeColor = this.ForeColor;
                m_monitor.InitFont(font);
                m_monitor.ForeColor = this.ForeColor;
                m_terminal.InitFont(font);
                m_terminal.ForeColor = this.ForeColor;
                m_employee.InitFont(font);
                m_employee.ForeColor = this.ForeColor;
                m_visitor.InitFont(font);
                m_visitor.ForeColor = this.ForeColor;
                m_blacklist.InitFont(font);
                m_blacklist.ForeColor = this.ForeColor;
                m_access.InitFont(font);
                m_access.ForeColor = this.ForeColor;
                m_location.InitFont(font);
                m_location.ForeColor = this.ForeColor;
                if (SystemConfig.bUnisWork)
                {
                    m_tna.InitFont(font);
                    m_tna.ForeColor = this.ForeColor;
                }
                if (SystemConfig.bUnisMeal)
                {
                    m_meal.InitFont(font);
                    m_meal.ForeColor = this.ForeColor;
                }
                m_sitemap.InitFont(font);

                m_slideTab.InitFont(font);
                //m_slideTab.ForeColor = this.ForeColor;

                NotifierFm.InitFornt(font);
            }
            catch
            {
                SystemConfig.RemoteConfig.General.FontName = this.Font.Name;
                SystemConfig.RemoteConfig.General.FontSize = this.Font.Size;
                SystemConfig.RemoteConfig.General.FontBold = this.Font.Bold;
                SystemConfig.RemoteConfig.General.FontColor = Color.Black.Name;
            }
        }

        private void InitData()
        {
            m_main.InitData();
            m_monitor.InitData();
            m_terminal.InitData();

            //m_employee.InitData();  // Thread DB 작업 후 
            //m_visitor.InitData();  // Thread DB 작업 후 
            //m_blacklist.InitData();  // Thread DB 작업 후 
            m_access.InitData();
            m_location.InitData();
            if (SystemConfig.bUnisWork)
                m_tna.InitData();
            if (SystemConfig.bUnisMeal)
                m_meal.InitData();
            m_sitemap.InitData();
            //m_exit.InitData();
            m_slideTab.InitData();


            if (SystemConfig.RemoteConfig.General.MenuCollapsed)
            {
                // 슬라이드 메뉴 위치 재조정
                this.pnlSlideTabMenu.Location = new System.Drawing.Point(this.Width - this.pnlRight.Width - 5, this.pnlTop.Height + 60);
                // 슬라이드 메뉴 사이즈 재조정
                this.pnlSlideTabMenu.Size = new System.Drawing.Size(5, this.Height - this.pnlTop.Height - this.pnlBottom.Height - 60);

                pnlSlideTabMenu.Visible = true;

                pnlMain.Size = new Size(this.Width - (pnlLeft.Width + pnlRight.Width), this.Size.Height - (pnlTop.Height + pnlBottom.Height));
                m_slideTab.Location = new Point(this.Width, 25);

                m_slideTab.Visible = false;
                //m_slideTab.SlideShow();
            }
            else
            {
                m_slideTab.Visible = true;
                pnlSlideTabMenu.Visible = false;

                if (m_slideTab != null)
                {
                    pnlMain.Size = new Size(this.Width - (pnlLeft.Width + pnlRight.Width) - 220, this.Size.Height - (pnlTop.Height + pnlBottom.Height));

                    m_slideTab.Size = new Size(m_slideTab.Width, this.Size.Height - (pnlTop.Height + pnlBottom.Height));
                    m_slideTab.Location = new Point(this.Width - 220, 25);
                }
                else
                {
                    pnlMain.Size = new Size(this.Width - (pnlLeft.Width + pnlRight.Width), this.Size.Height - (pnlTop.Height + pnlBottom.Height));
                }
            }

        }
        #endregion

        #region Init notifier popup
        public void InitNotifierFm()
        {
            NotifierFm = new popup.PopupNotifierFm();

            NotifierFm.AnimationDuration = 250;
            NotifierFm.AnimationInterval = 1;
            NotifierFm.BodyColor = System.Drawing.SystemColors.GradientActiveCaption;
            NotifierFm.BorderColor = System.Drawing.Color.Aqua;
            NotifierFm.ButtonBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            NotifierFm.ContentFont = new System.Drawing.Font("Tahoma", 8F);
            NotifierFm.ContentPadding = new System.Windows.Forms.Padding(0, 17, 0, 0);
            NotifierFm.ContentText = null;
            NotifierFm.GradientPower = 300;
            NotifierFm.HeaderColor = System.Drawing.Color.SteelBlue;
            //NotifierFm.HeaderFont = new System.Drawing.Font("Bookman Old Style", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            NotifierFm.HeaderFont = new System.Drawing.Font("Tahoma", 9.75F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold)), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            NotifierFm.HeaderHeight = 20;
            NotifierFm.HeaderPadding = new System.Windows.Forms.Padding(0);
            NotifierFm.HeaderText = "UNIS " + MultiLanguage.GetText(MultiLanUnique.TDS_NOTIFICATION);
            //  NotifierFm.Image = global::try_pop_up.Properties.Resources.DispatcherIcon;
            NotifierFm.ImagePadding = new System.Windows.Forms.Padding(10, 13, 0, 0);
            NotifierFm.ImageSize = new System.Drawing.Size(30, 30);
            NotifierFm.OptionsMenu = null;
            NotifierFm.Scroll = false;
            NotifierFm.ShowCloseButton = false;
            NotifierFm.Size = new System.Drawing.Size(220, 75);
            NotifierFm.TitleColor = System.Drawing.Color.Black;
            NotifierFm.TitleFont = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            NotifierFm.TitlePadding = new System.Windows.Forms.Padding(0, 2, 0, 0);
            NotifierFm.TitleText = "Hello";


            NotifierFm.TitleText = "Hello";
            NotifierFm.ContentText = "content text";
            NotifierFm.ShowCloseButton = true;
            NotifierFm.ShowOptionsButton = false;
            NotifierFm.ShowGripText = true;
            NotifierFm.Delay = 5000;
            NotifierFm.AnimationInterval = 1;
            NotifierFm.AnimationDuration = 400;
            NotifierFm.Scroll = true;
            NotifierFm.ShowCloseButton = true;
            NotifierFm.Image = Properties.Resources.add;
        }
        #endregion

        #region Panel Change
        public void SelectPanel(MainClassType panelName)
        {
            //ICollection keys = m_ctrlList.Keys;
            //ArrayList panelNames = new ArrayList(keys);

            //foreach (MainClassType name in panelNames)
            //{
            //    //MainClassType name = (MainClassType)obj;
            //    Control panel = ctrlList[name] as Control;
            //    if (!(name.Equals(panelName)))
            //    {
            //        panel.Visible = false;
            //    }
            //    else
            //    {
            //        panel.Visible = true;
            //    }
            //}

            //foreach (MainClassType name in panelNames)
            //{
            //    Control ctr = m_ctrlList[name] as Control;
            //    if (!(name.Equals(panelName)))
            //    {
            //        ctr.Visible = false;
            //    }
            //    else
            //    {
            //        ctr.BringToFront();
            //        ctr.Visible = true;
            //        if (ctr is ucMainView)
            //            this.pnlSlideTabMenu.BackColor = System.Drawing.Color.Transparent;
            //        else
            //            this.pnlSlideTabMenu.BackColor = Color.FromArgb(43, 46, 55);
            //    }
            //}

            Control ctr = m_ctrlList[panelName];
            ctr.Visible = true;
            ctr.BringToFront();

#if _UNIS_BASIC
            if (ctr is ucMainView_Basic || ctr is ucExitView)
#else
            if (ctr is ucMainView || ctr is ucExitView)
#endif
            {
                //this.pnlSlideTabMenu.BackColor = System.Drawing.Color.Transparent;                                
                //pnlMain.Size = new Size(this.Width - (pnlLeft.Width + pnlRight.Width + pnlSlideTabMenu.Width), this.Size.Height - (pnlTop.Height + pnlBottom.Height));

                if (SystemConfig.RemoteConfig.General.MenuCollapsed)
                    this.pnlSlideTabMenu.Visible = true;
            }
            else
            {
                //this.pnlSlideTabMenu.BackColor = Color.FromArgb(43, 46, 55);                
                //pnlMain.Size = new Size(this.Width - (pnlLeft.Width + pnlRight.Width), this.Size.Height - (pnlTop.Height + pnlBottom.Height));// 3= 왼쪽, 오른쪽 패널, 25=상단 3=하단 패널
                this.pnlSlideTabMenu.Visible = false;

            }
            //IBasicStyle ictr = ctr as IBasicStyle;
            //ictr.InitData();

            foreach (KeyValuePair<MainClassType, Control> item in m_ctrlList)
            {
                if (item.Key != panelName)
                {
                    item.Value.Visible = false;
                }
            }


            //}
            //animator.WaitAllAnimations();

            //if (preCtrl != null)
            //{
            //    animator.Hide(preCtrl);                
            //}
            //animator.WaitAllAnimations();


            //if (curCtrl != null)
            //{               
            //    animator.Show(curCtrl);

            //}
            //animator.WaitAllAnimations();
        }
        #endregion

        #region Menu Buttone event handler
        void MainControl_onChangedMainControl(MainClassType type, SubClassType subMenu)
        {
            switch (type)
            {
                case MainClassType.SiteMap:
                    SelectPanel(type);
                    break;
                case MainClassType.Main:
                    SelectPanel(type);
                    break;
                case MainClassType.Monitor:
                    SelectPanel(type);
                    break;
                case MainClassType.Terminal:
                    SelectPanel(type);
                    if (subMenu == SubClassType.Add)
                        m_terminal.btnAdd.PerformClick();
                    else if (subMenu == SubClassType.Delete)
                        m_terminal.btnDelete.PerformClick();
                    else if (subMenu == SubClassType.SendFirmware)
                        m_terminal.btnFirmware.PerformClick();
                    else if (subMenu == SubClassType.TerminalOption)
                        m_terminal.btnSetOption.PerformClick();
                    else if (subMenu == SubClassType.TerminalAdmin)
                        m_terminal.btnSetAdmin.PerformClick();
                    else if (subMenu == SubClassType.SendUserFile)
                        m_terminal.btnSendUserFileToTerminal.PerformClick();
                    break;
                case MainClassType.Employee:
                    SelectPanel(type);
                    if (subMenu == SubClassType.Add)
                        m_employee.btnAdd.PerformClick();
                    else if (subMenu == SubClassType.Delete)
                        m_employee.btnDelete.PerformClick();
                    else if (subMenu == SubClassType.SendUserToTerminal)
                        m_employee.btnSendUserToTerminal.PerformClick();
                    else if (subMenu == SubClassType.TerminalUserMgr)
                        m_employee.btnTerminalUsrMgr.PerformClick();
                    else if (subMenu == SubClassType.MobileKeyIssueManagements)
                        m_employee.btnMobileKeyMgr.PerformClick();
                    else if (subMenu == SubClassType.SearchUserAuthType)
                        m_employee.btnSearchAuthMethod.PerformClick();
                    break;
                case MainClassType.Visitor:
                    SelectPanel(type);
                    if (subMenu == SubClassType.Add)
                        m_visitor.btnAdd.PerformClick();
                    else if (subMenu == SubClassType.Delete)
                        m_visitor.btnDelete.PerformClick();
                    else if (subMenu == SubClassType.SearchUserAuthType)
                        m_visitor.btnSearchAuthMethod.PerformClick();
                    break;
                case MainClassType.Blacklist:
                    SelectPanel(type);
                    if (subMenu == SubClassType.Delete)
                        m_blacklist.btnDelete.PerformClick();
                    else if (subMenu == SubClassType.BlacklistDownload)
                        m_blacklist.btnDownload.PerformClick();
                    break;
                case MainClassType.Access:
                    SelectPanel(type);
                    if (subMenu == SubClassType.TimeZone)
                        m_access.btnTimeZoneAdd.PerformClick();
                    else if (subMenu == SubClassType.AccessTime)
                        m_access.btnScheduleAdd.PerformClick();
                    else if (subMenu == SubClassType.AccessArea)
                        m_access.btnAreaAdd.PerformClick();
                    else if (subMenu == SubClassType.AccessGroup)
                        m_access.btnGroupAdd.PerformClick();
                    else if (subMenu == SubClassType.SendAccessToTerminal)
                        m_access.btnSendToTerminal.PerformClick();
                    else if (subMenu == SubClassType.AccessWizard)
                        m_access.btnWizard.PerformClick();
                    break;
                case MainClassType.Location:
                    SelectPanel(type);
                    if (subMenu == SubClassType.TerminalLocation)
                        m_location.btnRegTerminal.PerformClick();
                    else if (subMenu == SubClassType.MapLocation)
                        m_location.btnZoneDrawing.PerformClick();
                    else if (subMenu == SubClassType.WizardMap)
                        m_location.btnWizard.PerformClick();
                    break;
                case MainClassType.TimeAndAttendance:
                    SelectPanel(type);
                    if (subMenu == SubClassType.RegWorkShift)
                    {
                        RegWorkShiftFm dlg = new RegWorkShiftFm();
                        dlg.ShowDialog();
                    }
                    else if (subMenu == SubClassType.RegWorkType)
                    {
                        RegWorkTypeFm dlg = new RegWorkTypeFm();
                        dlg.onUpdate += dlg_onUpdate;
                        dlg.ShowDialog();
                    }
                    else if (subMenu == SubClassType.SetEmployeeWork)
                    {
                        SetEmployeeWorkFm dlg = new SetEmployeeWorkFm();
                        dlg.onUpdate += new SetEmployeeWorkFm.UpdateDelegate(setEmpWork_onUpdate);

                        dlg.ShowDialog();
                    }
                    else if (subMenu == SubClassType.RegPayMoney)
                    {
                        RegPayMoneyFm dlg = new RegPayMoneyFm();
                        dlg.ShowDialog();
                    }
                    else if (subMenu == SubClassType.WizardWork)
                    {
                        WizardWorkFm dlg = new WizardWorkFm();
                        dlg.ShowDialog();
                    }
                    else if (subMenu == SubClassType.ProcEmpWork)
                    {
                        ProcEmployeeWorkFm dlg = new ProcEmployeeWorkFm();
                        if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK) // 근태 처리를 했다면 달력 카운트 갱신
                            m_tna.RefreshCount();
                    }
                    else if (subMenu == SubClassType.ModWorkResult)
                    {
                        ModWorkResultFm dlg = new ModWorkResultFm();
                        dlg.ShowDialog();
                    }
                    else if (subMenu == SubClassType.SearchPeriodResult)
                    {
                        SearchPeriodResultFm dlg = new SearchPeriodResultFm();
                        dlg.ShowDialog();
                    }
                    else if (subMenu == SubClassType.SearchPersonResult)
                    {
                        SearchPersonResultFm dlg = new SearchPersonResultFm();
                        dlg.ShowDialog();
                    }
                    else if (subMenu == SubClassType.SearchWeekResult)
                    {
                        SearchWeekResultFm dlg = new SearchWeekResultFm();
                        dlg.ShowDialog();
                    }
                    else if (subMenu == SubClassType.WorkState)
                        m_tna.btnWorkState.PerformClick();
                    else if (subMenu == SubClassType.ExceptResult)
                        m_tna.btnExceptResult.PerformClick();
                    else if (subMenu == SubClassType.ProcWorkSummary)
                    {
                        ProcWorkSummaryFm dlg = new ProcWorkSummaryFm();
                        dlg.ShowDialog();
                    }
                    else if (subMenu == SubClassType.ModWorkSummary)
                    {
                        ModWorkSummaryFm dlg = new ModWorkSummaryFm();
                        dlg.ShowDialog();
                    }
                    else if (subMenu == SubClassType.SearchPeriodSummary)
                    {
                        SearchPeriodSummaryFm dlg = new SearchPeriodSummaryFm();
                        dlg.ShowDialog();
                    }
                    else if (subMenu == SubClassType.SearchPersonSummary)
                    {
                        SearchPersonSummaryFm dlg = new SearchPersonSummaryFm();
                        dlg.ShowDialog();
                    }
                    else if (subMenu == SubClassType.SendResult)
                        m_tna.btnSendResult.PerformClick();
                    break;
                case MainClassType.Meal:
                    SelectPanel(type);
                    if (subMenu == SubClassType.SearchMealHistory)
                        m_meal.btnSearchHistroy.PerformClick();
                    else if (subMenu == SubClassType.SearchDeptMeal)
                        m_meal.btnSearchDept.PerformClick();
                    else if (subMenu == SubClassType.SearchPersonMeal)
                        m_meal.btnSearchUser.PerformClick();
                    else if (subMenu == SubClassType.WizardMeal)
                    {
                        WizardMealFm dlg = new WizardMealFm();
                        dlg.ShowDialog();
                    }
                    else if (subMenu == SubClassType.SetMealCode)
                    {
                        RegMealCodeFm dlg = new RegMealCodeFm();
                        dlg.ShowDialog();
                    }
                    else if (subMenu == SubClassType.SetMealsCode)
                    {
                        RegMealsCodeFm dlg = new RegMealsCodeFm();
                        dlg.onUpdate += dlg_onUpdate;
                        dlg.ShowDialog();
                    }
                    else if (subMenu == SubClassType.SetMealPay)
                    {
                        RegMealPayFm dlg = new RegMealPayFm();
                        dlg.ShowDialog();
                    }
                    break;
                case MainClassType.SubMenu:
                    {
                        if (subMenu == SubClassType.ChangeMasterPwd)
                        {
                            ChangeMasterPwdFm dlg = new ChangeMasterPwdFm();
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.ServerControl)
                        {
                            UnisServiceControlFm dlg = new UnisServiceControlFm();
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.SearchLogData)
                        {
                            SearchLogDataFm dlg = new SearchLogDataFm();
                            dlg.SelectTabIndex(0);
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.SearchLogData1)
                        {
                            SearchLogDataFm dlg = new SearchLogDataFm();
                            dlg.SelectTabIndex(1);
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.SearchLogData2)
                        {
                            SearchLogDataFm dlg = new SearchLogDataFm();
                            dlg.SelectTabIndex(2);
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.ExportAthenLog)
                        {
                            ExportAthenLogFm dlg = new ExportAthenLogFm();
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.ImportAthenLog)
                        {
                            ImportAthenLogFm dlg = new ImportAthenLogFm();
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.SearchUserData)
                        {
                            SearchUserDataFm dlg = new SearchUserDataFm();
                            dlg.onUpdate += dlg_onUpdate;
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.CompanyInfo)
                        {
                            InfoCompanyFm dlg = new InfoCompanyFm();
                            dlg.onUpdate += new InfoCompanyFm.UpdateDelegate(infoCmpFm_onUpdate);
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.HolidayInfo)
                        {
                            RegHolidayFm dlg = new RegHolidayFm();
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.AntiPassbackInfo)
                        {
                            RegAntipassbackFm dlg = new RegAntipassbackFm();
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.ImportUser)
                        {
                            ImportUserFm dlg = new ImportUserFm();
                            dlg.onUpdate += new ImportUserFm.UpdateDelegate(dlg_onUpdate);
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.ImportLog)
                        {
                            ImportLogFm dlg = new ImportLogFm();
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.InOutBoard)
                        {
                            InOutBoardFm dlg = new InOutBoardFm();
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.ResetEmergency)
                        {
                            SyncTerminalFm dlg = new SyncTerminalFm();
                            dlg.m_SendType = unis.socket.SocketManager.CMD.SET_EMERGENCY;
                            dlg.m_ProcessCount = 0;
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.SetLockdown)
                        {
                            SyncTerminalFm dlg = new SyncTerminalFm();
                            dlg.m_SendType = unis.socket.SocketManager.CMD.TERMINAL_LOCK_CONTROL;
                            dlg.m_procType = 1;
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.ReleaseLockdown)
                        {
                            SyncTerminalFm dlg = new SyncTerminalFm();
                            dlg.m_SendType = unis.socket.SocketManager.CMD.TERMINAL_LOCK_CONTROL;
                            dlg.m_procType = 0;
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.DoorOpen)
                        {
                            SyncTerminalFm dlg = new SyncTerminalFm();
                            dlg.m_SendType = unis.socket.SocketManager.CMD.SEND_OPENDOOR;
                            dlg.m_procType = 0; // 0:open 1:unlock 2:lock
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.DoorUnlock)
                        {
                            SyncTerminalFm dlg = new SyncTerminalFm();
                            dlg.m_SendType = unis.socket.SocketManager.CMD.SEND_OPENDOOR;
                            dlg.m_procType = 1; // 0:open 1:unlock 2:lock
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.DoorLock)
                        {
                            SyncTerminalFm dlg = new SyncTerminalFm();
                            dlg.m_SendType = unis.socket.SocketManager.CMD.SEND_OPENDOOR;
                            dlg.m_procType = 2; // 0:open 1:unlock 2:lock
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.SendToNotice)
                        {
                            SetNoticeFm dlg = new SetNoticeFm();
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.AccessGroupSchedule)
                        {
                            AccessGroupShiftFm dlg = new AccessGroupShiftFm();
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.CardLayout)
                        {
                            SetCardLayoutFm dlg = new SetCardLayoutFm();
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.RegAuthority)
                        {
                            RegAuthorityFm dlg = new RegAuthorityFm();
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.CardIssue)
                        {
                            CreateFPCardFm dlg = new CreateFPCardFm();
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.WiegandFormat)
                        {
                            WiegandFormatFm dlg = new WiegandFormatFm();
                            dlg.ShowDialog(this);

                            //SetWiegandFormatFm dlg = new SetWiegandFormatFm();
                            //dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.DVRSetting)
                        {
                            SetDVRConfigFm dlg = new SetDVRConfigFm();
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.UserBatch)
                        {
                            SetUserBatchFm dlg = new SetUserBatchFm();
                            dlg.onUpdate += dlg_onUpdate;
                            dlg.ShowDialog(this);

                        }
                        else if (subMenu == SubClassType.MobileKey)
                        {
                            //   SetMobileKeyFm dlg = new SetMobileKeyFm();
                            //   dlg.ShowDialog(this);
                            SetMobileKeyLoginFm dlg = new SetMobileKeyLoginFm();
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.Info)
                        {
#if _UNIS_BASIC
                            AboutFm_Basic dlg = new AboutFm_Basic();
                            dlg.ShowDialog(this);
#else
                            AboutFm dlg = new AboutFm();
                            dlg.ShowDialog(this);
#endif
                            //dlg.ShowDialog();
                        }
                        // 프로그램 도움말은 doc 파일로 제공 할것. 이재우
                        else if (subMenu == SubClassType.Help)
                        {
                            Process proc = new Process();
                            if (SystemConfig.RemoteConfig.General.Language == 1)
                            {
                                //proc.StartInfo.FileName = string.Format("{0}\\Help\\UnisHelp.chm", Global.StartupPath);
                                proc.StartInfo.FileName = string.Format("{0}\\Help\\UNIS 4.5_Manual_KOR.pdf", Global.StartupPath);
                            }
                            else
                            {
                                proc.StartInfo.FileName = string.Format("{0}\\Help\\UNIS 4.5_Manual_ENG.pdf", Global.StartupPath);
                            }
                            proc.Start();
                        }
                        else if (subMenu == SubClassType.SetEnvirenment)
                        {
                            SetEnvirenmentFm dlg = new SetEnvirenmentFm();
                            dlg.ShowDialog(this);
                        }
                        else if (subMenu == SubClassType.SearchTerminalData)
                        {
                            SearchTerminalDataFm dlg = new SearchTerminalDataFm();
                            dlg.ShowDialog(this);
                        }
                    }
                    break;
                case MainClassType.Envirenment:
                    {
                        try
                        {
                            SetEnvirenmentFm setFm = new SetEnvirenmentFm();
                            setFm.onChangeEnvirenments += new SetEnvirenmentFm.ChangeEnvirenmentsHandler(setFm_onChangeEnvirenments);
                            setFm.ShowDialog(this);
                            setFm.onChangeEnvirenments -= new SetEnvirenmentFm.ChangeEnvirenmentsHandler(setFm_onChangeEnvirenments);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString());
                        }
                    }
                    break;
                case MainClassType.Exit:
                    if (MessageBoxEx.Show(this, MultiLanguage.GetText(MultiLanUnique.TDS_MSG_CONFIRM_EXIT), MultiLanguage.GetText(MultiLanUnique.TDS_PROGRAM_EXIT), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        bClose = true;
                        this.Close();
                    }
                    break;
                case MainClassType.Temp:
                    break;
                default:
                    break;
            }
        }

        void dlg_onUpdate(JOB info, int id)
        {
            if (info == JOB.PROC_MODIFY)
                m_employee.ModifyViewItemWithID(id);
        }

        void dlg_onUpdate(JOB target, JOB func, string code, string uid)
        {
            if (target == JOB.CLASS_EMPLOYE)
            {
                m_employee.ModifyViewItemWithID(Convert.ToInt32(uid));
            }
            else if (target == JOB.CLASS_VISITOR)
            {
                m_visitor.ModifyViewItemWithID(Convert.ToInt32(uid));
            }
        }

        void MainControl_onShowSlideMenu()
        {
            ShowSlideMenu();
        }

        void setFm_onChangeEnvirenments(bool cLan, bool cFont, bool cTidLen, bool cUidLen, bool cFP)
        {
            if (cLan)
            {// 언어 설정
                Global.strProcessing = MultiLanguage.GetText(MultiLanUnique.TDS_PROCESSING); // 자주쓰는 스트링 저장
                InitControlText();
                InitFont();

                // DB 고정 언어 변경
                // cAuthority 관리권한
                SocketManager.UDBClient.dbExecuteQuery(string.Format("UPDATE cAuthority SET C_Name = '{0}' Where C_Code = '****'", MultiLanguage.GetText(MultiLanUnique.TDS_ADMIN_LEVEL0)));
                SocketManager.UDBClient.dbExecuteQuery(string.Format("UPDATE cAuthority SET C_Name = '{0}' Where C_Code = '0001'", MultiLanguage.GetText(MultiLanUnique.TDS_ADMIN_LEVEL1)));
                SocketManager.UDBClient.dbExecuteQuery(string.Format("UPDATE cAuthority SET C_Name = '{0}' Where C_Code = '0002'", MultiLanguage.GetText(MultiLanUnique.TDS_ADMIN_LEVEL2)));
                SocketManager.UDBClient.dbExecuteQuery(string.Format("UPDATE cAuthority SET C_Name = '{0}' Where C_Code = '0003'", MultiLanguage.GetText(MultiLanUnique.TDS_ADMIN_LEVEL3)));
                SocketManager.UDBClient.dbExecuteQuery(string.Format("UPDATE cAuthority SET C_Name = '{0}' Where C_Code = '0004'", MultiLanguage.GetText(MultiLanUnique.TDS_ADMIN_LEVEL4)));
                DBFunction dbFunc = new DBFunction();
                SystemConfig.AuthorityInfo.Clear();
                SystemConfig.AuthorityInfo = dbFunc.GetCodeNameList(DBTable.cAuthority);


            }
            if (cFont)
            {// 폰트 설정
                InitFont();
            }
            //if (cTidLen) // 단말기 아이디 자릿수는 InitData 에서 다시 함
            //{
            //    m_terminal.UpdateIDLen();
            //}
            if (cUidLen)
            {
                m_employee.UpdateIDLen();
            }
            if (cFP)
            {
                SetBioBSPInfo();
            }

            // 데이터 초기화
            InitData();

        }

        void dlg_onUpdate(JOB clss, JOB type, int uid)
        {
            if (clss == JOB.CLASS_EMPLOYE)
            {
                if (type == JOB.PROC_INSERT)
                {
                    m_employee.InsertViewItemWithID(uid);
                }
                else if (type == JOB.PROC_DELETE)
                {
                    m_employee.DeleteViewItemWithID(uid);
                }
            }
            else if (clss == JOB.CLASS_VISITOR)
            {
                if (type == JOB.PROC_INSERT)
                {
                    m_visitor.InsertViewItemWithID(uid);
                }
                else if (type == JOB.PROC_DELETE)
                {
                    m_visitor.DeleteViewItemWithID(uid);
                }
            }
        }


        void infoCmpFm_onUpdate(JOB clss, JOB type, string code)
        {
            UpdateRegistCode(clss, type, code);
        }
        #endregion

        #region 각 화면 Event Handler
        //void m_main_onChangeMainControl(MainClassType type)
        //{
        //    SelectPanel(type);
        //}

        void m_monitor_onUpdateMonitor(JOB cls, JOB job, int id, string etc)
        {
            if (cls == JOB.CLASS_TERMINAL)
            {
                Terminal t = SystemConfig.TerminalInfo.GetTerminal(id);

                if (job == JOB.PROC_INSERT)
                    m_terminal.AddTerminalToList(t);
                else if (job == JOB.PROC_MODIFY)
                    m_terminal.ModifyTerminalToList(t);
                else if (job == JOB.PROC_DELETE)
                    m_terminal.DeleteTerminalToList(id);
            }
        }

        void m_terminal_onUpdateTerminal(JOB job, int tid, string name)
        {
            m_monitor.UpdateTerminalStatus(job, tid, name);
        }

        void m_user_onChangeBlacklist(JOB type, int uid)
        {
            if (type == JOB.PROC_INSERT)
                m_blacklist.InsertViewItemWithID(uid);
        }

        void m_blacklist_onChangeBlacklist(int type, int uid)
        {
            User usr = SystemConfig.UserInfo.GetUser(uid);

            if (type == Global.USER_EMPLOYE)
            {
                Employee emp = SystemConfig.EmployeeInfo.GetEmployee(uid);
                if (emp == null)
                {
                    DBFunction dbFunction = new DBFunction();
                    emp = dbFunction.GetEmployee(uid);
                    SystemConfig.EmployeeInfo.Add(emp);
                }
                m_employee.InsertViewItemWithID(usr.ID);
            }
            else if (type == Global.USER_VISITOR)
            {
                Visitor vist = SystemConfig.VisitorInfo.GetVisitor(uid);
                if (vist == null)
                {
                    DBFunction dbFunction = new DBFunction();
                    vist = dbFunction.GetVisitor(uid);
                    SystemConfig.VisitorInfo.Add(vist);
                }
                m_visitor.InsertViewItemWithID(usr.ID);
            }
        }

        void m_access_onUpdate(JOB info, int uid)
        {
            User usr = SystemConfig.UserInfo.GetUser(uid);
            if (usr.Type == Global.USER_EMPLOYE)
            {
                m_employee.ModifyViewItemWithID(uid, false);
            }
            else if (usr.Type == Global.USER_VISITOR)
            {
                m_visitor.ModifyViewItemWithID(uid, false);
            }
        }

        //void m_tna_onUpdate(MainClassType type, JOB info, int id) // 근태관리에서 넘어온 이벤트
        //{
        //    if (type == MainClassType.Employee)
        //    {
        //        if (info == JOB.PROC_MODIFY)
        //        {
        //            m_employee.ModifyViewItemWithID(id);
        //        }
        //    }
        //}

        //void m_exit_onExit()
        //{// 프로그램 종료
        //    bClose = true;
        //    this.Close();
        //}

        #endregion

        #region 슬라이드 메뉴 화면 전환 이벤트
        private void pnlSlideTabMenu_MouseEnter(object sender, EventArgs e)
        {
            ShowSlideMenu();
        }

        private void ShowSlideMenu()
        {
            if (SystemConfig.LogonInfo.auth == null) return;

            if (!m_showSlideMenu)
            {
                //Point p = new Point();
                //p = this.PointToScreen(p);
                //Rectangle r = new Rectangle();
                //r = this.RectangleToScreen(r);

                ////m_slideTab.Location = new System.Drawing.Point(p.X + pnlSlideTabMenu.Location.X + pnlSlideTabMenu.Size.Width - 100, p.Y + 25);
                //m_slideTab.Location = new Point(p.X + pnlSlideTabMenu.Location.X + pnlSlideTabMenu.Size.Width - 220 + 200, p.Y + 25);
                //m_slideTab.m_location = new Point(p.X + pnlSlideTabMenu.Location.X + pnlSlideTabMenu.Size.Width - 220, p.Y + 25);                
                //m_slideTab.SlideShow();
                ////m_slideTab.ClientSize = new Size(m_slideTab.Width, pnlSlideTabMenu.Height + 5);
                //m_slideTab.ClientSize = new Size(m_slideTab.Width, this.Height - pnlTop.Height - pnlBottom.Height);
                //this.Focus();

                m_slideTab.BringToFront();
                m_slideTab.Size = new Size(m_slideTab.Width, this.Size.Height - (pnlTop.Height + pnlBottom.Height));
                m_slideTab.Location = new Point(this.Width, 25);
                m_slideTab.MainFormSize = this.Size;
                m_slideTab.Visible = true;
                m_slideTab.SlideShow();


                m_showSlideMenu = true;
            }
        }

        void sf_onClose()
        {
            m_showSlideMenu = false;
        }
        #endregion

        #region Button Event
        private void btnMin_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnMax_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
                this.btnMax.BackgroundImage = global::unis.presentation.Properties.Resources.bt_maxwin;
                this.btnMax.ButtonUp = global::unis.presentation.Properties.Resources.bt_maxwin;

            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
                this.btnMax.BackgroundImage = global::unis.presentation.Properties.Resources.bt_maxwin_ex;
                this.btnMax.ButtonUp = unis.presentation.Properties.Resources.bt_maxwin_ex;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            //SelectPanel(MainClassType.Exit);
            //m_exit.SetMsg();

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_CONFIRM_EXIT), MultiLanguage.GetText(MultiLanUnique.TDS_PROGRAM_EXIT), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                bClose = true;
                this.Close();
            }
        }
        #endregion

        #region Form Move & Resize & Paint
        private void MainFm_Resize(object sender, EventArgs e)
        {
            //if (this.Size.Width < 800)
            //    this.Size = new Size(800, this.Size.Height);
            //else if (this.Size.Height < 600)
            //    this.Size = new Size(this.Size.Width, 600);

            if (pnlMain.Location.X != pnlLeft.Width || pnlMain.Location.Y != pnlTop.Height)
                pnlMain.Location = new Point(pnlLeft.Width, pnlTop.Height);

            int nX = this.Width - (pnlLeft.Width + pnlRight.Width);
            int nY = this.Size.Height - (pnlTop.Height + pnlBottom.Height);

            if (SystemConfig.RemoteConfig.General.MenuCollapsed)
            {
                //pnlMain.Size = new Size(this.Width - (pnlLeft.Width + pnlRight.Width), this.Size.Height - (pnlTop.Height + pnlBottom.Height));                
                if (pnlMain.Width != nX || pnlMain.Height != nY)
                    pnlMain.Size = new Size(nX, nY);
                if (m_slideTab != null)
                    m_slideTab.Location = new Point(this.Width, 25);

            }
            else
            {
                if (m_slideTab != null)
                {
                    if (pnlMain.Width != nX - 220 || pnlMain.Height != nY)
                        pnlMain.Size = new Size(nX - 220, nY);

                    m_slideTab.Size = new Size(m_slideTab.Width, this.Size.Height - (pnlTop.Height + pnlBottom.Height));
                    m_slideTab.Location = new Point(this.Width - 220, 25);
                }
                else
                {
                    if (pnlMain.Width != nX || pnlMain.Height != nY)
                        pnlMain.Size = new Size(nX, nY);

                    //m_slideTab.Location = new Point(this.Width, 25);
                }
            }

            pnlNesw.Location = new Point(0, this.Height - 3);
            pnlNwse.Location = new Point(this.Width - 3, this.Height - 3);

            if (m_showSlideMenu)
            {
                m_slideTab.SlideHide();
                m_showSlideMenu = false;
            }

            Global.MainFormSize = this.Size;
        }

        private void MainFm_Move(object sender, EventArgs e)
        {
            if (m_showSlideMenu)
            {
                m_slideTab.SlideHide();
                m_showSlideMenu = false;
            }
            Global.MainFormLocation = this.Location;
            Global.MainFormLocationEx = PointToScreen(this.Location);
        }

        private void pnlTop_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
            }
            else
                this.WindowState = FormWindowState.Maximized;
        }

        private void pnlTop_MouseDown(object sender, MouseEventArgs e)
        {
            mouse_offset = new Point(-e.X, -e.Y);

        }

        private void pnlTop_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Point mousePos = Control.MousePosition;
                mousePos.Offset(mouse_offset.X, mouse_offset.Y);
                Location = mousePos;
            }

        }

        private void pnlLeft_MouseMove(object sender, MouseEventArgs e)
        {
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
            //releases the cursors limit when dragging the form around, to allow cursor to go to the taskbar.
            Cursor.Clip = Screen.PrimaryScreen.Bounds;
        }

        private void sidePanel_MouseDown(object sender, MouseEventArgs e)
        {
            //a shared MouseDown function(titleCaption,title bar, sizing edges).
            //Retrieves the form's current location on the SystemConfigreen.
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

        private void resize(ResizeLocation e)
        {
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

        private void pnlRight_MouseMove(object sender, MouseEventArgs e)
        {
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
            //releases the cursors limit when dragging the form around, to allow cursor to go to the taskbar.
            Cursor.Clip = Screen.PrimaryScreen.Bounds;
        }

        private void pnlBottom_MouseMove(object sender, MouseEventArgs e)
        {
            //Resize function (left and bottom side)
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
            //releases the cursors limit when dragging the form around, to allow cursor to go to the taskbar.
            Cursor.Clip = Screen.PrimaryScreen.Bounds;
        }

        private void pnlNw_MouseMove(object sender, MouseEventArgs e)
        {
            //Resize function (left and bottom side)
            if (MouseButtons.ToString() == "Left")
            {
                if (this.WindowState != FormWindowState.Maximized)
                {
                    resize(m_rLoc);
                }
            }
        }

        private void pnlNw_MouseUp(object sender, MouseEventArgs e)
        {
            //releases the cursors limit when dragging the form around, to allow cursor to go to the taskbar.
            Cursor.Clip = Screen.PrimaryScreen.Bounds;
        }

        private void pnlSwresize_MouseMove(object sender, MouseEventArgs e)
        {
            //The bottom right corner resize function.
            if (MouseButtons.ToString() == "Left")
            {
                if (this.WindowState != FormWindowState.Maximized)
                {
                    resize(m_rLoc);
                }
            }
        }

        private void pnlSwresize_MouseUp(object sender, MouseEventArgs e)
        {
            //releases the cursors limit when dragging the form around, to allow cursor to go to the taskbar.
            Cursor.Clip = Screen.PrimaryScreen.Bounds;
        }

        private void MainFm_Paint(object sender, PaintEventArgs e)
        {
            if (!SystemConfig.RemoteConfig.General.MenuCollapsed)
            {
                Pen pen = new Pen(Color.FromArgb(43, 46, 55), 3);
                e.Graphics.DrawLine(pen, new Point(this.Width - 222, pnlTop.Height), new Point(this.Width - 222, this.Height));
            }
        }

        #endregion

        #region 소켓 Received Packet
        int m_nSynchCount = 0; // 다른 클라이언트에서 사용자 수정시 횟수 저장

        private delegate void MessageBoxDelegate(string msg);

        /// <summary>
        /// 서버에서 넘어온 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void Server_onSocketReceive(object sender, unis.datamodel.SocketReceivedInfoEvent e)
        {
            PACKET_HEADER ph = e.PacketHeader;

            switch ((SocketManager.CMD)e.PacketHeader.Command)
            {
                case SocketManager.CMD.REQUEST_CLIENTLOGON:
                    if (e.PacketHeader.ErrorCode[0] == '0')
                    {
                        if (e.PacketHeader.Param2 == 0)
                        {
                            AlarmMsgPopup.Show("UNIS_Temp is not working... Check please...");
                            Thread.Sleep(2000);
                        }
                        SystemConfig.CID = e.PacketHeader.ClientID;
                        if (e.PacketHeader.ExtraDataLen > 0)
                        {
                            Global.ServerVersion = Common.GetString(e.ExtraData, 0, SIZE.APP_VERSION);
                        }
                        // Require Terminal Info
                        SocketFunction sockFunc = new SocketFunction();
                        sockFunc.SendRequireTerminalInfo();
                    }
                    else
                    {
                        SystemConfig.CID = 0;
                        AlarmMsgPopup.Show("Server Logon Fail !!!");
                        SocketManager.Client.Close();
                    }
                    //ChangeClientTitle();
                    this.SafeInvoke(s =>
                    {
                        lblTitle.Text = string.Format("{0} [{1} {2} : {3}] (CONNECT:{4})", MultiLanguage.GetText(MultiLanUnique.TDT_REMOTEMANAGER), MultiLanguage.GetText(MultiLanUnique.TDS_ADMIN_LOGON), SystemConfig.LogonInfo.uid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), SystemConfig.LogonInfo.sName, SystemConfig.CID);
                        this.Text = lblTitle.Text;
                    });
                    break;
                case SocketManager.CMD.NOTIFY_LOGON:
                    {
                        string strErrorCode = Common.GetString(e.PacketHeader.ErrorCode);
                        if (strErrorCode == "0000")
                        {
                            string strTerminalVer;
                            string strTerminalIP = "";
                            string strMacAddr = "";

                            byte[] ipArr = new byte[4];
                            IntPtr tmp = (IntPtr)e.PacketHeader.Param1;
                            Marshal.WriteIntPtr(ipArr, 0, tmp);

                            strTerminalIP = string.Format("{0}.{1}.{2}.{3}", ipArr[3], ipArr[2], ipArr[1], ipArr[0]);
                            strTerminalVer = string.Format("(F){0}.{1}(P){2}.{3}(C){4}.{5}", e.PacketHeader.Param3[2], e.PacketHeader.Param3[3], e.PacketHeader.Param3[4], e.PacketHeader.Param3[5], e.PacketHeader.Param3[6], e.PacketHeader.Param3[7]);

                            if (e.PacketHeader.ExtraDataLen > 5)
                                strMacAddr = string.Format("{0:x2}{1:x2}{2:x2}{3:x2}{4:x2}{5:x2}", e.ExtraData[0], e.ExtraData[1], e.ExtraData[2], e.ExtraData[3], e.ExtraData[4], e.ExtraData[5]);

                            //Terminal_state ts = new Terminal_state();
                            //TERMINAL_TYPE tType = new TERMINAL_TYPE();
                            //byte[] tTypeArr = new byte[4];
                            //tmp = (IntPtr)e.PacketHeader.Param2;
                            //Marshal.WriteIntPtr(tTypeArr, 0, tmp);
                            //DataManager.ByteToStruct(tTypeArr, tType);

                            //if (tType.Type == (byte)TerminalType.MCP040)
                            //{
                            //    ts.conn = 1;
                            //    ts.door = 2; // 미 체크
                            //}
                            //else
                            //{
                            //    ts.conn = 1;
                            //    ts.tlock = e.PacketHeader.Param3[0]; // 단말 상태
                            //    ts.door = e.PacketHeader.Param3[1]; // 도어 상태
                            //}

                            this.SafeInvoke(l => m_terminal.ModifyTerminalToList(e.PacketHeader.TerminalID, null, strTerminalIP, null/*strTerminalVer*/, strMacAddr));
                        }
                        else if (strErrorCode == "3001") // 등록되지 않은 단말기 로그인 시도
                        {
                            //m_main.Msg("");
                            //m_main.Msg(string.Format("Invalid Terminal ID: {0}", ph.TerminalID.ToString()));
                        }
                    }
                    break;
                case SocketManager.CMD.REQUEST_FWVERSION:
                    {
                        if (e.ExtraData.Length > 0)
                        {
                            string strVer = Common.GetString(e.ExtraData, 0, e.PacketHeader.ExtraDataLen).Replace("\0", "");
                            Terminal t = SystemConfig.TerminalInfo.GetTerminal(e.PacketHeader.TerminalID);
                            t.Version = strVer;
                            SystemConfig.TerminalInfo.Update(t);
                            this.SafeInvoke(l => m_terminal.ModifyTerminalToList(e.PacketHeader.TerminalID, null, null, strVer, null));
                        }
                    }
                    break;
                case SocketManager.CMD.SEND_OPENDOOR:
                    {
                        string strClientID = string.Format("By {0}:{1}", MultiLanguage.GetText(MultiLanUnique.TDS_CLIENTID), ph.ClientID.ToString().PadLeft(4, '0'));
                        string strName;
                        Terminal t = SystemConfig.TerminalInfo.GetTerminal(e.PacketHeader.TerminalID);
                        if (t == null) return;
                        strName = t.Name;


                        if (SocketManager.CmdInfo[0] == 0)
                            break;

                        if (e.PacketHeader.ExtraDataLen > 0)
                        {// MCP040은 extra datamodel 확인
                            ACU_STATUS acuStatus = new ACU_STATUS();
                            //int nAcuSize = Marshal.SizeOf(acuStatus);
                            DataManager.ByteToStruct(e.ExtraData, acuStatus);

                            //for (int i = 0; i < acuStatus.aclock.Length; i++)
                            //{


                            byte i = (byte)(SocketManager.CmdInfo[7] - 1);
                            string strMsg = "";
                            switch (acuStatus.aclock[i])
                            {
                                case 0: // 닫힘
                                    if (SocketManager.CmdInfo[0] == 2 && SocketManager.CmdInfo[7] == i + 1)
                                        strMsg = string.Format("{0} ({1} {2} : {3} acLock:{4})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL22),
                                           MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName, i + 1);
                                    break;
                                case 1: // 열림
                                    strMsg = string.Format("{0} ({1} {2} : {3} acLock:{4})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL21),
                                        MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName, i + 1);
                                    break;
                                case 3: // 강제 문열림
                                    strMsg = string.Format("{0} ({1} {2} : {3} acLock:{4})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL25),
                                        MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName, i + 1);
                                    break;
                                case 4: // 문열림 방치
                                    strMsg = string.Format("{0} ({1} {2} : {3} acLock:{4})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL26),
                                        MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName, i + 1);
                                    break;
                            }
                            if (!string.IsNullOrEmpty(strMsg))
                            {
                                this.SafeInvoke(l => NotifierFm.Show(strClientID, strMsg, 10, 10, 10, 10, Properties.Resources.add));
                                //strMsg = "";
                            }
                            //}

                        }
                        else
                        {
                            string strMsg = "";
                            switch (e.PacketHeader.Param3[1])
                            {
                                case 0:
                                    if (SocketManager.CmdInfo[0] == 2)
                                        strMsg = string.Format("{0} ({1} {2} : {3})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL22),
                                           MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName);
                                    break;
                                case 1: // 열림
                                    strMsg = string.Format("{0} ({1} {2} : {3})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL21),
                                        MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName);
                                    break;
                                case 3: // 강제 문열림
                                    strMsg = string.Format("{0} ({1} {2} : {3})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL25),
                                        MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName);
                                    break;
                                case 4: // 문열림 방치
                                    strMsg = string.Format("{0} ({1} {2} : {3})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL26),
                                        MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName);
                                    break;
                            }
                            switch (e.PacketHeader.Param3[3]) // Lock Status(0:정상, 1:고장)
                            {
                                case 1: // 고장
                                    strMsg = string.Format("{0} ({1} {2} : {3})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL28),
                                        MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName);
                                    break;
                            }
                            if (!string.IsNullOrEmpty(strMsg))
                            {
                                //AlarmMsgPopup.Show(strMsg);
                                //this.SafeInvoke(l => popup.AlarmMsgPopupFm.Show(strMsg));
                                this.SafeInvoke(l => NotifierFm.Show(strClientID, strMsg, 10, 10, 10, 10, Properties.Resources.add));
                            }
                        }



                        break;
                    }
                #region Sync Data
                case SocketManager.CMD.BROADCAST_SYNCH_DATA:
                    {
                        string str = "";

                        if (ph.ClientID == SystemConfig.CID) return;	// 본인것 제외
                        string strClientID = string.Format("By {0}:{1}", MultiLanguage.GetText(MultiLanUnique.TDS_CLIENTID), ph.ClientID.ToString().PadLeft(4, '0'));

                        // View가 존재하는것들은 View에서 처리함.
                        switch ((JOB)ph.Param1)
                        {
                            #region Envirenments
                            case JOB.CLASS_CONFIG:
                                {
                                    ShowUserToChangeConfig(ph);
                                    //MessageBoxEx.Show(str);

                                    DBFunction dbFunc = new DBFunction();
                                    SystemConfig.ServerConfig = dbFunc.GetServerConfig();
                                    SystemConfig.ServerConfig.NecessityField = dbFunc.GetNecessityField();

                                    InitializeFastSearchEngine();
                                }
                                break;
                            case JOB.CLASS_CONFIG_PWD:
                                {
                                    ShowUserToChangeConfig(ph);
                                    DBFunction dbFunc = new DBFunction();
                                    SystemConfig.PwdConfig = dbFunc.GetPasswordConfig();
                                }
                                break;
                            case JOB.CLASS_MAIL:
                                {
                                    //string str = "", strChangeName;
                                    //long changeID;
                                    //byte[] changeName = new byte[SIZE.NAME + 1];
                                    //byte[] len = new byte[4];
                                    //changeID = BitConverter.ToInt32(ph.Param3, 0);
                                    //if (changeID <= 0)
                                    //    strChangeName = MultiLanguage.GetText(MultiLanUnique.TDS_MASTER_ADMIN);
                                    //else
                                    //{
                                    //    SocketManager.UDBClient.dbRecordRead("tUser", 1, str,
                                    //            "C_Name", UDBClient.DefColType.COL_VCHAR, changeName, changeName.Length, len);
                                    //    strChangeName = Common.GetString(changeName, 0, BitConverter.ToInt32(len, 0));
                                    //}
                                    //string strFormat = MultiLanguage.GetText(MultiLanUnique.TDF_CHANGE_SERVER_CONFIG);
                                    //if (strFormat.Length > 0)
                                    //{
                                    //    str = string.Format(strFormat, changeID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher), changeName);
                                    //}
                                    //else
                                    //{
                                    //    str = string.Format("[{0} : {1}] Changed Mail_Config.", changeID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), changeName);
                                    //}
                                    //MessageBoxDelegate s = new MessageBoxDelegate(ShwoMessageBox);
                                    //s.BeginInvoke(str, null, null);
                                }
                                break;
                            case JOB.CLASS_CONFIG_WORK:
                                {
                                    ShowUserToChangeConfig(ph);
                                    DBFunction dbFunc = new DBFunction();
                                    SystemConfig.ServerConfig.TNA = dbFunc.GetWorkConfig();

                                }
                                break;

                            case JOB.CLASS_CONFIG_ETC:
                                break;

                            #endregion

                            case JOB.CLASS_DBBACKUP:
                                SocketManager.UDBClient.dbDisconnect();
                                SocketManager.UDBClient.dbConnect(SocketManager.ODBC_UNISNAME, SocketManager.ODBC_UNISUSER, SocketManager.ODBC_UNISPSWD);
                                //this.SafeInvoke(l => popup.AlarmMsgPopupFm.Show("Database Backup!"));
                                this.SafeInvoke(l => NotifierFm.Show(strClientID, MultiLanguage.GetText(MultiLanUnique.TDS_DB_BACKED_UP), 10, 10, 10, 10, Properties.Resources.add));

                                break;
                            case JOB.CLASS_ACCESS:
                                {
                                    string strCode = Common.GetString(ph.Param3);

                                    DBFunction dbFunc = new DBFunction();
                                    SystemConfig.AccessInfo = dbFunc.CreateRestrictAccessGroupList();
                                    this.SafeInvoke(l => m_access.InitData());

                                    // 리스트 동기화
                                    this.SafeInvoke(l => m_employee.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_ACCESSGROUP, strCode, SystemConfig.AccessInfo.GetCodeName(strCode).Name));
                                    this.SafeInvoke(l => m_visitor.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_ACCESSGROUP, strCode, SystemConfig.AccessInfo.GetCodeName(strCode).Name));

                                    this.SafeInvoke(l => NotifierFm.Show(strClientID, MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP_CHANGED), 10, 10, 10, 10, Properties.Resources.add));
                                }
                                break;
                            case JOB.CLASS_OFFICE:
                                {
                                    string strCode = Common.GetString(e.ExtraData);
                                    if (string.IsNullOrEmpty(strCode))
                                        strCode = Common.GetString(ph.Param3);

                                    DBFunction dbFunc = new DBFunction();
                                    if ((JOB)ph.Param2 == JOB.PROC_INSERT)
                                    {
                                        SystemConfig.BranchInfo = dbFunc.GetCodeNameList(DBTable.cOffice);
                                        this.SafeInvoke(l => NotifierFm.Show(strClientID, MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH_CHANGED), 10, 10, 10, 10, Properties.Resources.add));
                                    }
                                    else if ((JOB)ph.Param2 == JOB.PROC_MODIFY)
                                    {
                                        SystemConfig.BranchInfo = dbFunc.GetCodeNameList(DBTable.cOffice);
                                        // 리스트 동기화
                                        this.SafeInvoke(l => m_terminal.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_BRANCH, strCode, SystemConfig.BranchInfo.GetCodeName(strCode).Name));
                                        this.SafeInvoke(l => m_employee.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_BRANCH, strCode, SystemConfig.BranchInfo.GetCodeName(strCode).Name));
                                        this.SafeInvoke(l => m_visitor.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_BRANCH, strCode, SystemConfig.BranchInfo.GetCodeName(strCode).Name));

                                        this.SafeInvoke(l => NotifierFm.Show(strClientID, MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH_CHANGED), 10, 10, 10, 10, Properties.Resources.accept));
                                    }
                                    else if ((JOB)ph.Param2 == JOB.PROC_DELETE)
                                    {
                                        SystemConfig.BranchInfo.Remove(strCode);

                                        // 리스트 동기화
                                        this.SafeInvoke(l => m_terminal.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_BRANCH, strCode, ""));
                                        this.SafeInvoke(l => m_employee.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_BRANCH, strCode, ""));
                                        this.SafeInvoke(l => m_visitor.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_BRANCH, strCode, ""));

                                        this.SafeInvoke(l => NotifierFm.Show(strClientID, MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH_CHANGED), 10, 10, 10, 10, Properties.Resources.accept));
                                    }

                                }
                                break;
                            case JOB.CLASS_POST:
                                {
                                    string strCode = Common.GetString(e.ExtraData);
                                    if (string.IsNullOrEmpty(strCode))
                                        strCode = Common.GetString(ph.Param3);

                                    DBFunction dbFunc = new DBFunction();
                                    if ((JOB)ph.Param2 == JOB.PROC_INSERT)
                                    {
                                        SystemConfig.DepartmentInfo = dbFunc.GetCodeNameList(DBTable.cPost);

                                        this.SafeInvoke(l => NotifierFm.Show(strClientID, MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT_CHANGED), 10, 10, 10, 10, Properties.Resources.add));
                                    }
                                    else if ((JOB)ph.Param2 == JOB.PROC_MODIFY)
                                    {
                                        SystemConfig.DepartmentInfo = dbFunc.GetCodeNameList(DBTable.cPost);

                                        // 리스트 동기화
                                        this.SafeInvoke(l => m_employee.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_DEPARTMENT, strCode, SystemConfig.DepartmentInfo.GetCodeName(strCode).Name));
                                        this.SafeInvoke(l => m_visitor.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_DEPARTMENT, strCode, SystemConfig.DepartmentInfo.GetCodeName(strCode).Name));

                                        this.SafeInvoke(l => NotifierFm.Show(strClientID, MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT_CHANGED), 10, 10, 10, 10, Properties.Resources.accept));
                                    }
                                    else if ((JOB)ph.Param2 == JOB.PROC_DELETE)
                                    {
                                        SystemConfig.DepartmentInfo.Remove(strCode);

                                        // 리스트 동기화
                                        this.SafeInvoke(l => m_employee.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_DEPARTMENT, strCode, ""));
                                        this.SafeInvoke(l => m_visitor.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_DEPARTMENT, strCode, ""));

                                        this.SafeInvoke(l => NotifierFm.Show(strClientID, MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT_CHANGED), 10, 10, 10, 10, Properties.Resources.accept));
                                    }

                                }
                                break;
                            case JOB.CLASS_STAFF:
                                {
                                    string strCode = Common.GetString(e.ExtraData);
                                    if (string.IsNullOrEmpty(strCode))
                                        strCode = Common.GetString(ph.Param3);

                                    DBFunction dbFunc = new DBFunction();
                                    if ((JOB)ph.Param2 == JOB.PROC_INSERT)
                                    {
                                        SystemConfig.StaffInfo = dbFunc.GetCodeNameList(DBTable.cStaff);

                                        this.SafeInvoke(l => NotifierFm.Show(strClientID, MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_CHANGED), 10, 10, 10, 10, Properties.Resources.add));
                                    }
                                    else if ((JOB)ph.Param2 == JOB.PROC_MODIFY)
                                    {
                                        SystemConfig.StaffInfo = dbFunc.GetCodeNameList(DBTable.cStaff);

                                        // 리스트 동기화                                        
                                        this.SafeInvoke(l => m_employee.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_TITLE, strCode, SystemConfig.StaffInfo.GetCodeName(strCode).Name));

                                        this.SafeInvoke(l => NotifierFm.Show(strClientID, MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_CHANGED), 10, 10, 10, 10, Properties.Resources.accept));
                                    }
                                    else if ((JOB)ph.Param2 == JOB.PROC_DELETE)
                                    {
                                        SystemConfig.StaffInfo.Remove(strCode);

                                        // 리스트 동기화                                        
                                        this.SafeInvoke(l => m_employee.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_TITLE, strCode, ""));
                                        this.SafeInvoke(l => NotifierFm.Show(strClientID, MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_CHANGED), 10, 10, 10, 10, Properties.Resources.accept));
                                    }

                                }
                                break;
                            case JOB.CLASS_HOLIDAY:
                                {
                                    DBFunction dbFunc = new DBFunction();
                                    SystemConfig.HolidayInfo = dbFunc.GetCodeNameList(DBTable.cHoliday);

                                    this.SafeInvoke(l => NotifierFm.Show(strClientID, MultiLanguage.GetText(MultiLanUnique.TDS_HOLIDAY_CHANGED), 10, 10, 10, 10, Properties.Resources.add));

                                }
                                break;
                            case JOB.CLASS_AUTHORITY:
                                {
                                    string strCode = Common.GetString(ph.Param3);
                                    DBFunction dbFunc = new DBFunction();
                                    SystemConfig.AuthorityInfo = dbFunc.GetCodeNameList(DBTable.cAuthority);
                                    //리스트 동기화
                                    this.SafeInvoke(l => m_employee.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_AUTHORITY, strCode, SystemConfig.AuthorityInfo.GetCodeName(strCode).Name));

                                    this.SafeInvoke(l => NotifierFm.Show(strClientID, MultiLanguage.GetText(MultiLanUnique.TDS_AUTHORITY_CHANGED), 10, 10, 10, 10, Properties.Resources.add));

                                }
                                break;
                            case JOB.CLASS_SHIFT: // 근무 시간 등록
                                {
                                    if (!SystemConfig.bUnisWork) break;

                                    string strCode = Common.GetString(ph.Param3, 0, 2);
                                    DBFunction dbFunc = new DBFunction();
                                    CodeName cn = dbFunc.GetWorkShift(strCode);
                                    if (ph.Param2 == (int)JOB.PROC_INSERT)
                                    {
                                        SystemConfig.WorkShiftInfo.Add(cn);
                                        str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_WORKSHIFT_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDM_ADD), strCode);
                                    }
                                    else if (ph.Param2 == (int)JOB.PROC_MODIFY)
                                    {
                                        SystemConfig.WorkShiftInfo.Update(cn);
                                        str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_WORKSHIFT_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY), strCode);
                                    }
                                    else if (ph.Param2 == (int)JOB.PROC_DELETE)
                                    {
                                        SystemConfig.WorkShiftInfo.Remove(strCode);
                                        str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_WORKSHIFT_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDS_DELETE), strCode);

                                    }

                                    //this.SafeInvoke(l => popup.AlarmMsgPopupFm.Show(str));
                                    this.SafeInvoke(l => NotifierFm.Show(strClientID, str, 10, 10, 10, 10, Properties.Resources.add));

                                }
                                break;
                            case JOB.CLASS_WORK: // 근무 형태 등록
                                {
                                    if (!SystemConfig.bUnisWork) break;

                                    string strCode = Common.GetString(ph.Param3, 0, 4);
                                    DBFunction dbFunc = new DBFunction();
                                    CodeName cn = dbFunc.GetWorkType(strCode);
                                    if (ph.Param2 == (int)JOB.PROC_INSERT)
                                    {
                                        SystemConfig.WorkTypeInfo.Add(cn);
                                        str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_WORKTYPE_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDM_ADD), strCode);
                                    }
                                    else if (ph.Param2 == (int)JOB.PROC_MODIFY)
                                    {
                                        SystemConfig.WorkTypeInfo.Update(cn);
                                        //리스트 동기화                                   
                                        this.SafeInvoke(l => m_employee.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_CODE_TA, strCode, SystemConfig.WorkTypeInfo.GetCodeName(strCode).Name));

                                        str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_WORKTYPE_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY), strCode);
                                    }
                                    else if (ph.Param2 == (int)JOB.PROC_DELETE)
                                    {
                                        SystemConfig.WorkTypeInfo.Remove(strCode);
                                        //리스트 동기화                                   
                                        this.SafeInvoke(l => m_employee.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_CODE_TA, strCode, string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE))));

                                        str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_WORKTYPE_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDS_DELETE), strCode);
                                    }

                                    //this.SafeInvoke(l => popup.AlarmMsgPopupFm.Show(str));
                                    this.SafeInvoke(l => NotifierFm.Show(strClientID, str, 10, 10, 10, 10, Properties.Resources.add));

                                }
                                break;
                            case JOB.CLASS_MONEY: // 근태 지급액 등록
                                {
                                    if (!SystemConfig.bUnisWork) break;

                                    string strCode = Common.GetString(ph.Param3, 0, 4);
                                    DBFunction dbFunc = new DBFunction();
                                    CodeName cn = dbFunc.GetWorkMoney(strCode);
                                    if (ph.Param2 == (int)JOB.PROC_INSERT)
                                    {
                                        SystemConfig.WorkMoneyInfo.Add(cn);
                                        str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_WORKMONEY_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDM_ADD), strCode);
                                    }
                                    else if (ph.Param2 == (int)JOB.PROC_MODIFY)
                                    {
                                        SystemConfig.WorkMoneyInfo.Update(cn);
                                        //리스트 동기화                                   
                                        this.SafeInvoke(l => m_employee.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_CODE_PAYROLL, strCode, SystemConfig.WorkMoneyInfo.GetCodeName(strCode).Name));

                                        str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_WORKMONEY_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY), strCode);
                                    }
                                    else if (ph.Param2 == (int)JOB.PROC_DELETE)
                                    {
                                        SystemConfig.WorkMoneyInfo.Remove(strCode);

                                        //리스트 동기화                                   
                                        this.SafeInvoke(l => m_employee.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_CODE_PAYROLL, strCode, string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE))));

                                        str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_WORKMONEY_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDS_DELETE), strCode);
                                    }

                                    //this.SafeInvoke(l => popup.AlarmMsgPopupFm.Show(str));
                                    this.SafeInvoke(l => NotifierFm.Show(strClientID, str, 10, 10, 10, 10, Properties.Resources.add));

                                }
                                break;
                            case JOB.CLASS_MEAL:
                                {
                                    if (!SystemConfig.bUnisWork) break;

                                    string strCode = Common.GetString(ph.Param3, 0, 4);
                                    DBFunction dbFunc = new DBFunction();
                                    //CodeName cn = dbFunc.GetMealType(strCode);
                                    MealType cn = dbFunc.GetMealType(strCode);
                                    if (ph.Param2 == (int)JOB.PROC_INSERT)
                                    {
                                        SystemConfig.MealTypeInfo.Add(cn);
                                        str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_WORKTYPE_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDM_ADD), strCode);
                                    }
                                    else if (ph.Param2 == (int)JOB.PROC_MODIFY)
                                    {
                                        SystemConfig.MealTypeInfo.Update(cn);

                                        //리스트 동기화                                   
                                        this.SafeInvoke(l => m_employee.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_CODE_MEAL, strCode, SystemConfig.MealTypeInfo.GetCodeName(strCode).Name));

                                        str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_WORKTYPE_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY), strCode);
                                    }
                                    else if (ph.Param2 == (int)JOB.PROC_DELETE)
                                    {
                                        SystemConfig.MealTypeInfo.Remove(strCode);

                                        //리스트 동기화                                   
                                        this.SafeInvoke(l => m_employee.ModifyViewItemWithCode((JOB)ph.Param2, MultiLanUnique.TDS_CODE_MEAL, strCode, string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE))));

                                        str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_WORKTYPE_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDS_DELETE), strCode);
                                    }

                                    //this.SafeInvoke(l => popup.AlarmMsgPopupFm.Show(str));
                                    this.SafeInvoke(l => NotifierFm.Show(strClientID, str, 10, 10, 10, 10, Properties.Resources.add));



                                }
                                break;
                            case JOB.CLASS_ANTIPASSBACK:
                                {
                                    DBFunction dbFunc = new DBFunction();
                                    SystemConfig.AntiPassbackInfo = dbFunc.GetCodeNameList(DBTable.cPassback);
                                    //CreateCodeNameList(SystemConfig.AntiPassbackInfo, "cPassback");
                                    //this.SafeInvoke(l => popup.AlarmMsgPopupFm.Show("change antipassback infomation"));
                                    this.SafeInvoke(l => NotifierFm.Show(strClientID, MultiLanguage.GetText(MultiLanUnique.TDS_ANTIPASSBACK_CHANGED), 10, 10, 10, 10, Properties.Resources.add));

                                }
                                break;
                            case JOB.CLASS_FINGERPRINT:
                                {
                                    //AfxBeginThread((AFX_THREADPROC)CreateFingerDataList, this, THREAD_PRIORITY_BELOW_NORMAL);
                                    DBFunction dbFunc = new DBFunction();
                                    List<UserFinger> usrFinger = dbFunc.GetUserFingerList();
                                    Thread fingerThread = new Thread(new ThreadStart(delegate()
                                    {
                                        Common.CreateFastSearchData(usrFinger.ToArray());
                                    }));
                                    fingerThread.Start();
                                    //this.SafeInvoke(l => popup.AlarmMsgPopupFm.Show("Change fingerprint infomation"));
                                    this.SafeInvoke(l => NotifierFm.Show(strClientID, MultiLanguage.GetText(MultiLanUnique.TDS_FINGERPRINT_CHANGED), 10, 10, 10, 10, Properties.Resources.add));

                                }
                                break;
                            case JOB.CLASS_TERMINAL:
                                {
                                    int tid = BitConverter.ToInt32(ph.Param3, 0);

                                    if (ph.Param2 == (int)JOB.PROC_DELETE) // 삭제
                                    {
                                        SystemConfig.TerminalInfo.Remove(tid);
                                        this.SafeInvoke(l => m_terminal.DeleteTerminalToList(tid));
                                        str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDS_DELETE), tid);
                                        this.SafeInvoke(l => m_monitor.UpdateTerminalStatus(JOB.PROC_DELETE, tid, ""));
                                    }
                                    else
                                    {
                                        DBFunction dbFunction = new DBFunction();
                                        Terminal t = dbFunction.GetTerminal(tid);
                                        if (t == null) return;
                                        if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
                                        {
                                            if (SystemConfig.LogonInfo.cOffice != t.Office) return;
                                        }
                                        else if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서
                                            return;

                                        if (ph.Param2 == (int)JOB.PROC_INSERT) // 추가
                                        {
                                            SystemConfig.TerminalInfo.Add(t);
                                            SystemConfig.TerminalInfo.Sort();

                                            //DVR
                                            Terminal_DvrInfo pInfo = new Terminal_DvrInfo();
                                            pInfo.dvrID = t.DVRID;
                                            pInfo.chnl[0] = t.DVRChannel1;
                                            pInfo.chnl[1] = t.DVRChannel2;
                                            SystemConfig.m_mapTerminalDVRInfo.Add(t.ID, pInfo);


                                            this.SafeInvoke(l => m_terminal.AddTerminalToList(t));
                                            //str = string.Format("Add terminal:{0}, Terminal has been added.", tid);
                                            str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDM_ADD), tid);
                                            this.SafeInvoke(l => m_monitor.UpdateTerminalStatus(JOB.PROC_INSERT, tid, t.Name));
                                        }
                                        else if (ph.Param2 == (int)JOB.PROC_MODIFY) // 수정
                                        {
                                            SystemConfig.TerminalInfo.Update(t);
                                            this.SafeInvoke(l => m_terminal.ModifyTerminalToList(t));
                                            //str = string.Format("Modify terminal:{0}, terminal has been fixed.", tid);
                                            str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY), tid);
                                            this.SafeInvoke(l => m_monitor.UpdateTerminalStatus(JOB.PROC_MODIFY, tid, t.Name));
                                        }
                                    }

                                    //this.SafeInvoke(l => popup.AlarmMsgPopupFm.Show(str));
                                    this.SafeInvoke(l => NotifierFm.Show(strClientID, str, 10, 10, 10, 10, Properties.Resources.add));

                                }
                                break;
                            case JOB.CLASS_EMPLOYE:
                                {
                                    int nUid = BitConverter.ToInt32(ph.Param3, 0);

                                    if (ph.Param2 == (int)JOB.PROC_UPDATED_PASSBACKSTATUS)  // 사용자의 위치변경. 2015.10.20 이재우
                                    {
                                        /* DB에서 읽어오기
                                        byte[] d_passbackstatus = new byte[SIZE.CODE4 + 1]; byte[] l_passbackstatus = new byte[4];
                                        string str = string.Format(" where L_ID = {0}", nUid);
                                        byte retVal = SocketManager.UDBClient.dbRecordRead("tUser", 1, str,
                                            "C_PassbackStatus", UDBClient.DefColType.COL_CHAR, d_passbackstatus, d_passbackstatus.Length, l_passbackstatus);
                                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                                        {
                                            User usr = SystemConfig.UserInfo.GetUser(nUid);
                                            usr.PassbackStatus = Common.GetString(d_passbackstatus, 0, BitConverter.ToInt32(l_passbackstatus, 0));
                                            SystemConfig.UserInfo.Update(usr);
                                        }
                                        */
                                        string strLocation = "";
                                        if (ph.ExtraDataLen > 0)
                                        {
                                            strLocation = Common.GetString(e.ExtraData, 0, ph.ExtraDataLen).Replace("\0", "");
                                            User tmp = SystemConfig.UserInfo.GetUser(nUid);
                                            tmp.PassbackStatus = strLocation;
                                            SystemConfig.UserInfo.Update(tmp);
                                            this.SafeInvoke(l => m_employee.ModifyViewItemWithID(nUid));
                                        }
                                        break;
                                    }

                                    if (ph.Param2 == (int)JOB.PROC_DELETE) // 사원 삭제
                                    {
                                        SystemConfig.UserInfo.Remove(nUid);
                                        SystemConfig.EmployeeInfo.Remove(nUid);

                                        //SystemConfig.UserCardInfo.Remove(nUid);
                                        //SystemConfig.UserFingerInfo.Remove(nUid);
                                        //SystemConfig.UserPictureInfo.Remove(nUid);
                                        //SystemConfig.UserFaceInfo.Remove(nUid);

                                        this.SafeInvoke(l => m_employee.DeleteViewItemWithID(nUid));
                                        m_nSynchCount++; // 성공시 카운트 증가시킴
                                        //str = string.Format("Delete user:{0}\rThe user has been deleted.", nUid);
                                        str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_EMPLOYEE_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDS_DELETE), nUid);
                                    }
                                    else
                                    {
                                        DBFunction dbFunction = new DBFunction();
                                        User usr = dbFunction.GetUser(nUid);
                                        Employee emp = dbFunction.GetEmployee(nUid);

                                        if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
                                        {
                                            if (emp.Office != Global.NONE_DEFINED && SystemConfig.LogonInfo.cOffice != emp.Office)
                                            {
                                                SystemConfig.UserInfo.Remove(nUid);
                                                SystemConfig.EmployeeInfo.Remove(nUid);
                                                //SystemConfig.UserCardInfo.Remove(nUid);
                                                this.SafeInvoke(l => m_employee.DeleteViewItemWithID(nUid));
                                                return;
                                            }
                                        }
                                        else if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서
                                        {
                                            bool isNoUser = false;
                                            if (emp.Office != Global.NONE_DEFINED && SystemConfig.LogonInfo.cOffice != emp.Office) isNoUser = true;
                                            if (emp.Post != Global.NONE_DEFINED && SystemConfig.LogonInfo.cPost != emp.Post) isNoUser = true;

                                            if (isNoUser)
                                            {
                                                SystemConfig.UserInfo.Remove(nUid);
                                                SystemConfig.EmployeeInfo.Remove(nUid);
                                                //SystemConfig.UserCardInfo.Remove(nUid);
                                                this.SafeInvoke(l => m_employee.DeleteViewItemWithID(nUid));
                                                return;
                                            }
                                        }

                                        if (ph.Param2 == (int)JOB.PROC_INSERT)  // 사원 추가
                                        {
                                            SystemConfig.UserInfo.Add(usr);
                                            //SystemConfig.UserInfo.Sort();
                                            SystemConfig.EmployeeInfo.Add(emp);

                                            //List<UserCard> ucards = dbFunction.GetUserCard(nUid);
                                            //if (ucards != null) SystemConfig.UserCardInfo.Add(ucards);
                                            //UserFinger ufg = dbFunction.GetUserFinger(nUid);
                                            //if (ufg != null) SystemConfig.UserFingerInfo.Add(ufg);
                                            //UserPicture upic = dbFunction.GetUserPictuer(nUid);
                                            //if (upic != null) SystemConfig.UserPictureInfo.Add(upic);
                                            //UserFace ufc = dbFunction.GetUserFace(nUid);
                                            //if (ufc != null) SystemConfig.UserFaceInfo.Add(ufc);

                                            this.SafeInvoke(l => m_employee.InsertViewItemWithID(nUid));
                                            m_nSynchCount++; // 성공시 카운트 증가시킴
                                            //str = string.Format("Add user:{0}\rThe user has been added.", nUid);
                                            str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_EMPLOYEE_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDM_ADD), nUid);
                                        }
                                        else if (ph.Param2 == (int)JOB.PROC_MODIFY) // 사원 수정
                                        {
                                            SystemConfig.UserInfo.Update(usr);
                                            SystemConfig.EmployeeInfo.Update(emp);

                                            //List<UserCard> ucards = dbFunction.GetUserCard(nUid);
                                            //if (ucards != null) SystemConfig.UserCardInfo.Updates(nUid, ucards);
                                            //UserFinger ufg = dbFunction.GetUserFinger(nUid);
                                            //if (ufg != null) SystemConfig.UserFingerInfo.Update(ufg);
                                            //UserPicture upic = dbFunction.GetUserPictuer(nUid);
                                            //if (upic != null) SystemConfig.UserPictureInfo.Update(upic);
                                            //UserFace ufc = dbFunction.GetUserFace(nUid);
                                            //if (ufc != null) SystemConfig.UserFaceInfo.Update(ufc);

                                            this.SafeInvoke(l => m_employee.ModifyViewItemWithID(nUid));
                                            m_nSynchCount++; // 성공시 카운트 증가시킴
                                            //str = string.Format("Modify user:{0}\rUser has been fixed.", nUid);
                                            str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_EMPLOYEE_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY), nUid);
                                        }
                                        else if (ph.Param2 == (int)JOB.PROC_BLACKLIST) // 블랙리스트 처리
                                        {
                                            usr.Blacklist = 1;
                                            SystemConfig.UserInfo.Update(usr);

                                            this.SafeInvoke(l => m_employee.ChangeBlacklistWithID(nUid));
                                            m_nSynchCount++; // 성공시 카운트 증가시킴
                                            //str = string.Format("Blacklist user:{0}", nUid);
                                            str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_EMPLOYEE_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST), nUid);
                                        }
                                        else if (ph.Param2 == (int)JOB.SYNCH_PREPARE)  // 서버에서 사용자 전송시작
                                        {
                                            m_nSynchCount = 0; // Count 초기화
                                        }
                                        else if (ph.Param2 == (int)JOB.SYNCH_FINISH)  // 서버에서 사용자 전송종료(uid = 전체 전송 Count)
                                        {
                                            if (m_nSynchCount == nUid) // 정상적으로 동기화 끝남
                                            {
                                                log.Info(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCEED_SYNCH_EMPLOYE));
                                                str = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCEED_SYNCH_EMPLOYE);
                                            }
                                            else // Count 갯수 틀림 ==> 프로그램 재시작 유도
                                            {
                                                log.Info(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_SYNCH_EMPLOYE));
                                                str = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_SYNCH_EMPLOYE);
                                            }
                                        }
                                        else if (ph.Param2 == (int)JOB.PROC_IMKEY_STATUS) // 모바일키 발급
                                        {
                                            dbFunction.InsertAutoDownList(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, nUid, usr.AccessGroup, emp.Office);

                                            //int nErr = Int32.Parse(Common.GetString(ph.ErrorCode));
                                            byte[] arr = new byte[4];
                                            Common.memcpy(arr, 0, ph.ErrorCode, 0, 4);
                                            int nErrcode = BitConverter.ToInt32(arr, 0);

                                            if (nErrcode == 0)
                                            {
                                                //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_SUCCESS_ISSUED));
                                                log.Info(MultiLanguage.GetText(string.Format("[UID:{0}] {1}", strClientID, MultiLanUnique.TDS_MOBILEKEY_SUCCESS_ISSUED)));
                                                str = MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_SUCCESS_ISSUED);
                                            }
                                            else
                                            {
                                                //MessageBoxEx.Show(Common.GetMkeyErrorCode(nErrcode));
                                                log.Info(MultiLanguage.GetText(string.Format("[UID:{0}] {1}", strClientID, Common.GetMkeyErrorCode(nErrcode))));
                                                str = Common.GetMkeyErrorCode(nErrcode);
                                            }
                                        }
                                    }

                                    //this.SafeInvoke(l => popup.AlarmMsgPopupFm.Show(string.Format("{0} SysncCount:{1}", str, m_nSynchCount)));
                                    this.SafeInvoke(l => NotifierFm.Show(strClientID, str, 10, 10, 10, 10, Properties.Resources.add));


                                }
                                break;
                            case JOB.CLASS_VISITOR:
                                {
                                    int nUid = BitConverter.ToInt32(ph.Param3, 0);
                                    if (ph.Param2 == (int)JOB.PROC_UPDATED_PASSBACKSTATUS)  // 사용자의 위치변경. 2015.10.20 이재우
                                    {
                                        /* DB에서 읽어오기
                                        byte[] d_passbackstatus = new byte[SIZE.CODE4 + 1]; byte[] l_passbackstatus = new byte[4];
                                        string str = string.Format(" where L_ID = {0}", nUid);
                                        byte retVal = SocketManager.UDBClient.dbRecordRead("tUser", 1, str,
                                            "C_PassbackStatus", UDBClient.DefColType.COL_CHAR, d_passbackstatus, d_passbackstatus.Length, l_passbackstatus);
                                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                                        {
                                            User usr = SystemConfig.VisitorInfo.GetUser(nUid);
                                            usr.PassbackStatus = Common.GetString(d_passbackstatus, 0, BitConverter.ToInt32(l_passbackstatus, 0));
                                            SystemConfig.VisitorInfo.Update(usr);
                                        }
                                        */
                                        string strLocation = "";
                                        if (ph.ExtraDataLen > 0)
                                        {
                                            strLocation = Common.GetString(e.ExtraData, 0, ph.ExtraDataLen).Replace("\0", "");
                                            User tmp = SystemConfig.UserInfo.GetUser(nUid);
                                            tmp.PassbackStatus = strLocation;
                                            SystemConfig.UserInfo.Update(tmp);
                                            this.SafeInvoke(l => m_visitor.ModifyViewItemWithID(nUid));
                                        }
                                        break;
                                    }
                                    DBFunction dbFunction = new DBFunction();
                                    User usr = dbFunction.GetUser(nUid);
                                    Visitor visitor = dbFunction.GetVisitor(nUid);

                                    if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
                                    {
                                        if (SystemConfig.LogonInfo.cOffice != visitor.Office) return;
                                    }
                                    else if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서
                                    {
                                        if (SystemConfig.LogonInfo.cPost != visitor.Post) return;
                                    }

                                    if (ph.Param2 == (int)JOB.PROC_INSERT)  // 추가
                                    {
                                        SystemConfig.UserInfo.Add(usr);
                                        SystemConfig.VisitorInfo.Add(visitor);

                                        //List<UserCard> ucards = dbFunction.GetUserCard(nUid);
                                        //if (ucards != null) SystemConfig.UserCardInfo.Add(ucards);
                                        //UserFinger ufg = dbFunction.GetUserFinger(nUid);
                                        //if (ufg != null) SystemConfig.UserFingerInfo.Add(ufg);
                                        //UserPicture upic = dbFunction.GetUserPictuer(nUid);
                                        //if (upic != null) SystemConfig.UserPictureInfo.Add(upic);
                                        //UserFace ufc = dbFunction.GetUserFace(nUid);
                                        //if (ufc != null) SystemConfig.UserFaceInfo.Add(ufc);

                                        this.SafeInvoke(l => m_visitor.InsertViewItemWithID(nUid));
                                        m_nSynchCount++; // 성공시 카운트 증가시킴
                                        //str = string.Format("Add visitor:{0}\rThe visitor has been added.", nUid);
                                        str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDM_ADD), nUid);
                                    }
                                    else if (ph.Param2 == (int)JOB.PROC_MODIFY) // 수정
                                    {
                                        SystemConfig.UserInfo.Update(usr);
                                        SystemConfig.VisitorInfo.Update(visitor);

                                        //List<UserCard> ucards = dbFunction.GetUserCard(nUid);
                                        //if (ucards != null) SystemConfig.UserCardInfo.Updates(nUid, ucards);
                                        //UserFinger ufg = dbFunction.GetUserFinger(nUid);
                                        //if (ufg != null) SystemConfig.UserFingerInfo.Update(ufg);
                                        //UserPicture upic = dbFunction.GetUserPictuer(nUid);
                                        //if (upic != null) SystemConfig.UserPictureInfo.Update(upic);
                                        //UserFace ufc = dbFunction.GetUserFace(nUid);
                                        //if (ufc != null) SystemConfig.UserFaceInfo.Update(ufc);

                                        this.SafeInvoke(l => m_visitor.ModifyViewItemWithID(nUid));
                                        m_nSynchCount++; // 성공시 카운트 증가시킴
                                        //str = string.Format("Modify visitor:{0}\rVisitor has been fixed.", nUid);
                                        str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY), nUid);
                                    }
                                    else if (ph.Param2 == (int)JOB.PROC_DELETE) // 삭제
                                    {
                                        SystemConfig.UserInfo.Remove(nUid);
                                        SystemConfig.VisitorInfo.Remove(nUid);

                                        //SystemConfig.UserFingerInfo.Remove(nUid);
                                        //SystemConfig.UserPictureInfo.Remove(nUid);
                                        //SystemConfig.UserFaceInfo.Remove(nUid);

                                        this.SafeInvoke(l => m_visitor.DeleteViewItemWithID(nUid));
                                        m_nSynchCount++; // 성공시 카운트 증가시킴
                                        //str = string.Format("Delete visitor:{0}\rThe visitor has been deleted.", nUid);
                                        str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDS_DELETE), nUid);
                                    }
                                    else if (ph.Param2 == (int)JOB.PROC_BLACKLIST) // 블랙리스트 처리
                                    {
                                        usr.Blacklist = 1;
                                        SystemConfig.UserInfo.Update(usr);

                                        this.SafeInvoke(l => m_visitor.ChangeBlacklistWithID(nUid));
                                        m_nSynchCount++; // 성공시 카운트 증가시킴
                                        str = string.Format("Blacklist visitor:{0}", nUid);
                                    }
                                    else if (ph.Param2 == (int)JOB.PROC_IMKEY_STATUS) // 모바일키 발급
                                    {
                                        dbFunction.InsertAutoDownList(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, nUid, usr.AccessGroup, visitor.Office);

                                        //int nErr = Int32.Parse(Common.GetString(ph.ErrorCode));
                                        byte[] arr = new byte[4];
                                        Common.memcpy(arr, 0, ph.ErrorCode, 0, 4);
                                        int nErrcode = BitConverter.ToInt32(arr, 0);

                                        if (nErrcode == 0)
                                        {
                                            //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_SUCCESS_ISSUED));
                                            log.Info(MultiLanguage.GetText(string.Format("[UID:{0}] {1}", strClientID, MultiLanUnique.TDS_MOBILEKEY_SUCCESS_ISSUED)));
                                            str = MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_SUCCESS_ISSUED);
                                        }
                                        else
                                        {
                                            //MessageBoxEx.Show(Common.GetMkeyErrorCode(nErrcode));
                                            log.Info(MultiLanguage.GetText(string.Format("[UID:{0}] {1}", strClientID, Common.GetMkeyErrorCode(nErrcode))));
                                            str = Common.GetMkeyErrorCode(nErrcode);
                                        }
                                    }

                                    //this.SafeInvoke(l => popup.AlarmMsgPopupFm.Show(string.Format("{0} SysncCount:{1}", str, m_nSynchCount)));
                                    this.SafeInvoke(l => NotifierFm.Show(strClientID, str, 10, 10, 10, 10, Properties.Resources.add));

                                }
                                break;

                            case JOB.CLASS_BLACKLIST:
                                {
                                    int nUID = BitConverter.ToInt32(ph.Param3, 0);
                                    if (ph.Param2 == (int)JOB.PROC_INSERT) // 블랙리스트 추가
                                    {
                                        this.SafeInvoke(l => m_blacklist.InsertViewItemWithID(nUID));
                                    }
                                    else if (ph.Param2 == (int)JOB.PROC_MODIFY) // 블랙리스트 수정
                                    {
                                        this.SafeInvoke(l => m_blacklist.ModifyViewItemWithID(nUID));
                                    }
                                    else if (ph.Param2 == (int)JOB.PROC_DELETE) // 블랙리스트 삭제
                                    {
                                        this.SafeInvoke(l => m_blacklist.DeleteViewItemWithID(nUID));
                                    }
                                    else if (ph.Param2 == (int)JOB.PROC_RELEASE) // 블랙리스트 해제
                                    {
                                        this.SafeInvoke(l => m_blacklist.ReleaseBlacklistWithID(nUID));
                                    }
                                    this.SafeInvoke(l => NotifierFm.Show(strClientID, MultiLanguage.GetText(MultiLanUnique.TDS_BLACKLIST_CHANGED), 10, 10, 10, 10, Properties.Resources.add));

                                }
                                break;
                            case JOB.CLASS_MAPIMAGE:
                                {
                                    this.SafeInvoke(l => m_location.InitData());
                                }
                                break;
                            default:
                                break;
                        }
                        //UpdateRegistCode((JOB)ph.Param1, (JOB)ph.Param2, ""); // 삽입외는 View  정보  다시 로딩하여 데이타 일치시킴                       
                    }
                    break;
                #endregion

                case SocketManager.CMD.DATABASE_CONFIG: // 서버 데이터베이스 변경 (다른 원격지에서 변경했을 경우)
                    {
                        if (e.PacketHeader.Param3[0] == 1) // 원격지에서 데이터베이스 설정
                        {
                            if (e.PacketHeader.Param3[1] == 0) // 모든 정보
                            {
                                int nSize = Marshal.SizeOf(new DATABASE_INFO());
                                int nCount = e.ExtraData.Length / nSize;
                                for (int i = 0; i < nCount; i++)
                                {
                                    DATABASE_INFO dbinfo = new DATABASE_INFO();
                                    byte[] btArr = new byte[nSize];
                                    Common.memcpy(btArr, 0, e.ExtraData, i * nSize, nSize);
                                    DataManager.ByteToStruct(btArr, dbinfo);

                                    string strName = Common.GetString(dbinfo.SiteName);
                                    strName = strName.Trim('\0');

                                    string strOdbcName = Common.GetString(dbinfo.OdbcName); strOdbcName = strOdbcName.Replace("\0", "");
                                    string strID = Common.GetString(dbinfo.LogonID); strID = strID.Replace("\0", "");
                                    string strPw = Common.GetString(dbinfo.LogonPW); strPw = strPw.Replace("\0", "");
                                    if (string.IsNullOrEmpty(strID) && string.IsNullOrEmpty(strPw))
                                        continue;

                                    if (strName == "Main Database Info")
                                    {
                                        dbinfo.IsUsed = true;

                                        if (dbinfo.IsEncrypt)
                                        {
                                            SystemConfig.RemoteConfig.Connection.UdbAccount.IsEncrypt = true;

                                            byte[] tmpArr = new byte[256];
                                            unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, strOdbcName);
                                            SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName = Common.GetString(tmpArr).Replace("\0", "");

                                            Array.Clear(tmpArr, 0, tmpArr.Length);
                                            unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, strID);
                                            SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId = Common.GetString(tmpArr).Replace("\0", "");

                                            Array.Clear(tmpArr, 0, tmpArr.Length);
                                            unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, strPw);
                                            SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd = Common.GetString(tmpArr).Replace("\0", "");

                                        }
                                        else
                                        {
                                            SystemConfig.RemoteConfig.Connection.UdbAccount.IsEncrypt = false;
                                            SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName = strOdbcName;
                                            SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId = strID;
                                            SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd = strPw;
                                        }

                                        Global.UNIS_Name = strOdbcName;
                                        Global.UNIS_User = strID;
                                        Global.UNIS_Pwd = strPw;

                                        //SocketManager.UDBClient.dbDisconnect();
                                        //SocketManager.UDBClient.svrDisconnect();
                                        //SocketManager.UDBClient.Close();
                                    }

                                }

                            }
                            else if (e.PacketHeader.Param3[1] == 1) // Main dB
                            {
                                DATABASE_INFO dbinfo = new DATABASE_INFO();
                                DataManager.ByteToStruct(e.ExtraData, dbinfo);
                                dbinfo.IsUsed = true;

                                string strOdbcName = Common.GetString(dbinfo.OdbcName);
                                string strID = Common.GetString(dbinfo.LogonID);
                                string strPw = Common.GetString(dbinfo.LogonPW);

                                if (dbinfo.IsEncrypt)
                                {
                                    SystemConfig.RemoteConfig.Connection.UdbAccount.IsEncrypt = true;

                                    byte[] tmpArr = new byte[256];
                                    unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, strOdbcName);
                                    SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName = Common.GetString(tmpArr);

                                    Array.Clear(tmpArr, 0, tmpArr.Length);
                                    unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, strID);
                                    SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId = Common.GetString(tmpArr);

                                    Array.Clear(tmpArr, 0, tmpArr.Length);
                                    unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, strPw);
                                    SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd = Common.GetString(tmpArr);

                                }
                                else
                                {
                                    SystemConfig.RemoteConfig.Connection.UdbAccount.IsEncrypt = false;
                                    SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName = strOdbcName;
                                    SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId = strID;
                                    SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd = strPw;
                                }

                            }
                            else if (e.PacketHeader.Param3[1] == 2) // Export DB
                            {
                                int nSize = Marshal.SizeOf(new DATABASE_INFO());
                                int nCount = e.ExtraData.Length / nSize;
                                for (int i = 0; i < nCount; i++)
                                {
                                    DATABASE_INFO dbinfo = new DATABASE_INFO();
                                    byte[] btArr = new byte[nSize];
                                    Common.memcpy(btArr, 0, e.ExtraData, i * nSize, nSize);
                                    DataManager.ByteToStruct(btArr, dbinfo);

                                    string strName = string.Format("Export Database {0}", i + 1);
                                    //this.SafeInvoke(s => cbbDatabase.Items.Add(strName));

                                    string strOdbcName = Common.GetString(dbinfo.OdbcName);
                                    string strID = Common.GetString(dbinfo.LogonID);
                                    string strPw = Common.GetString(dbinfo.LogonPW);

                                }
                            }
                            else if (e.PacketHeader.Param3[1] == 3) // Enter dB
                            {
                                DATABASE_INFO dbinfo = new DATABASE_INFO();
                                DataManager.ByteToStruct(e.ExtraData, dbinfo);

                                string strName = "UNIS_Enter";
                                string strOdbcName = Common.GetString(dbinfo.OdbcName);
                                string strID = Common.GetString(dbinfo.LogonID);
                                string strPw = Common.GetString(dbinfo.LogonPW);
                                if (!string.IsNullOrEmpty(strID) && !string.IsNullOrEmpty(strPw))
                                    dbinfo.IsUsed = true;


                            }
                            else if (e.PacketHeader.Param3[1] == 4) // Work dB
                            {
                                DATABASE_INFO dbinfo = new DATABASE_INFO();
                                DataManager.ByteToStruct(e.ExtraData, dbinfo);

                                string strName = "UNIS_Work";
                                string strOdbcName = Common.GetString(dbinfo.OdbcName);
                                string strID = Common.GetString(dbinfo.LogonID);
                                string strPw = Common.GetString(dbinfo.LogonPW);
                                if (!string.IsNullOrEmpty(strID) && !string.IsNullOrEmpty(strPw))
                                    dbinfo.IsUsed = true;


                            }
                            else if (e.PacketHeader.Param3[1] == 5) // Meal dB
                            {
                                DATABASE_INFO dbinfo = new DATABASE_INFO();
                                DataManager.ByteToStruct(e.ExtraData, dbinfo);

                                string strName = "UNIS_Meal";
                                string strOdbcName = Common.GetString(dbinfo.OdbcName);
                                string strID = Common.GetString(dbinfo.LogonID);
                                string strPw = Common.GetString(dbinfo.LogonPW);
                                if (!string.IsNullOrEmpty(strID) && !string.IsNullOrEmpty(strPw))
                                    dbinfo.IsUsed = true;


                            }
                            else if (e.PacketHeader.Param3[1] == 6) // Trans dB
                            {
                                DATABASE_INFO dbinfo = new DATABASE_INFO();
                                DataManager.ByteToStruct(e.ExtraData, dbinfo);

                                string strName = "UNIS_Trans";
                                string strOdbcName = Common.GetString(dbinfo.OdbcName);
                                string strID = Common.GetString(dbinfo.LogonID);
                                string strPw = Common.GetString(dbinfo.LogonPW);
                                if (!string.IsNullOrEmpty(strID) && !string.IsNullOrEmpty(strPw))
                                    dbinfo.IsUsed = true;

                            }

                            this.SafeInvoke(l => NotifierFm.Show("", "Changed database infomation", 10, 10, 10, 10, Properties.Resources.add));

                        }
                    }
                    break;
                default:
                    break;
            }

            // string strVersion = Common.GetString(e.ExtraData,0,15);
        }

        private void ShowUserToChangeConfig(PACKET_HEADER ph)
        {
            string str = "", strChangeName;
            int changeID;
            byte[] changeName = new byte[SIZE.USER_NAME + 1];
            byte[] len = new byte[4];
            changeID = BitConverter.ToInt32(ph.Param3, 0);
            if (changeID <= 0)
                strChangeName = MultiLanguage.GetText(MultiLanUnique.TDS_MASTER_ADMIN);
            else
            {
                byte retVal = SocketManager.UDBClient.dbRecordRead("tUser", 1, str,
                         "C_Name", UDBClient.DefColType.COL_VCHAR, changeName, changeName.Length, len);
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[R:tUser] Fail to get user name");
                }

                strChangeName = Common.GetString(changeName, 0, BitConverter.ToInt32(len, 0));
                if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                {
                    // 이름
                    byte[] tmpArr = new byte[65];
                    unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strChangeName);
                    strChangeName = Common.GetString(tmpArr);
                    strChangeName = strChangeName.Replace("\0", "");
                }
            }
            /*
            str = string.Format("[{0} : {1}] {2}", changeID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), strChangeName, MultiLanguage.GetText(MultiLanUnique.TDF_CHANGE_SERVER_CONFIG));
            MessageBoxDelegate s = new MessageBoxDelegate(ShwoMessageBox);
            s.BeginInvoke(str, null, null);
            */
            str = string.Format("{0}:{1}", changeID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), strChangeName);

            this.SafeInvoke(l => NotifierFm.Show(str, MultiLanguage.GetText(MultiLanUnique.TDF_CHANGE_SERVER_CONFIG), 10, 10, 10, 10, Properties.Resources.add));

        }
        #endregion

        #region 리스트 갱신
        private void UpdateRegistCode(JOB jobClass, JOB jobType, string jobCode)
        {
            switch (jobClass)
            {
                case JOB.CLASS_OFFICE:
                    if (jobType == JOB.PROC_MODIFY || jobType == JOB.PROC_DELETE) //관련 뷰 수정
                    {
                        SetListDelegate setListDelegate = new SetListDelegate(m_terminal.InitData);
                        IAsyncResult aResult = setListDelegate.BeginInvoke(null, null);
                        //setListDelegate.EndInvoke(aResult);

                        SetListDelegate setEmpListDelegate = new SetListDelegate(m_employee.InitData);
                        aResult = setEmpListDelegate.BeginInvoke(null, null);
                        //setListDelegate.EndInvoke(aResult);

                        SetListDelegate setVstListDelegate = new SetListDelegate(m_visitor.InitData);
                        aResult = setVstListDelegate.BeginInvoke(null, null);
                        //setListDelegate.EndInvoke(aResult);

                        //this.SafeInvoke(l =>
                        //{
                        //    m_terminal.InitData();
                        //    m_employee.InitData();
                        //    m_visitor.InitData();
                        //});
                    }
                    break;
                case JOB.CLASS_POST:
                    if (jobType == JOB.PROC_MODIFY || jobType == JOB.PROC_DELETE) //관련 뷰 수정
                    {
                        SetListDelegate setEmpListDelegate = new SetListDelegate(m_employee.InitData);
                        IAsyncResult aResult = setEmpListDelegate.BeginInvoke(null, null);
                        //setListDelegate.EndInvoke(aResult);

                        SetListDelegate setVstListDelegate = new SetListDelegate(m_visitor.InitData);
                        aResult = setVstListDelegate.BeginInvoke(null, null);
                        //setListDelegate.EndInvoke(aResult);

                        //this.SafeInvoke(l =>
                        //{
                        //    m_employee.InitData();
                        //    m_visitor.InitData();
                        //});
                    }
                    break;
                case JOB.CLASS_STAFF:
                    if (jobType == JOB.PROC_MODIFY || jobType == JOB.PROC_DELETE) //관련 뷰 수정
                    {
                        SetListDelegate setListDelegate = new SetListDelegate(m_employee.InitData);
                        IAsyncResult aResult = setListDelegate.BeginInvoke(null, null);
                        //this.SafeInvoke(l => m_employee.InitData());
                    }
                    break;
                case JOB.CLASS_AUTHORITY:
                    if (jobType == JOB.PROC_MODIFY || jobType == JOB.PROC_DELETE) //관련 뷰 수정
                    {
                        SetListDelegate setListDelegate = new SetListDelegate(m_employee.InitData);
                        IAsyncResult aResult = setListDelegate.BeginInvoke(null, null);
                        //this.SafeInvoke(l => m_employee.InitData());
                    }
                    break;
            }
        }
        #endregion

        #region Check Socket Connection
        private bool m_checkThread = true;
        void CheckSocket()
        {
            SocketFunction socFunction = new SocketFunction();

            m_checkUDB = new UDBClient("CheckUDB");
            string Version = "";
            byte retVal2 = m_checkUDB.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version);
            if (retVal2 == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal2 = m_checkUDB.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd);
                if (retVal2 == (byte)UDBClient.DefRsp.RSP_OK)
                {
                }
                else
                {
                    m_checkUDB.svrDisconnect();
                    log.Info("Database Socket Close! - CheckUDB");
                    SystemConfig.isUDBSvrConnected = false;
                }
            }
            else
            {
                SystemConfig.isUDBSvrConnected = false;
            }

            int nSleepCount = 10; // 10초 
            while (m_checkThread)
            {
                nSleepCount--;
                if (nSleepCount >= 0)
                {
                    Thread.Sleep(1000);
                    continue;
                }

                nSleepCount = 10;

                try
                {
                    if (!SocketManager.UDBClient.IsProcessing)
                    {
                        if (m_checkUDB.IsConnected && SystemConfig.isUDBSvrConnected && SocketManager.UDBClient.fConnSvr && SocketManager.UDBClient.fStateDB)
                        {//연결 되었다면 
                            byte retVal = m_checkUDB.dbTestFun();
                            //retVal = m_checkUDB.dbExecuteQuery("select * from tconfig");
                            SystemConfig.isUDBSvrConnected = retVal == (byte)unis.socket.client.UDBClient.DefRsp.RSP_OK ? true : false;
                        }
                        else
                        {//연결되지 않았다면   
                            udb_log.Info("Retry Connect UDBServer...");
                            SystemConfig.isUDBSvrConnected = ConnectUDB();
                            m_monitor.UpdateServerStatus(0, SystemConfig.isUDBSvrConnected);
                        }
                    }


                    // 인증 서버 확인
                    if (SocketManager.Client.IsConnected && SystemConfig.isSvrConnected)
                    {//연결 되었다면
                        socFunction.ClientTestCommand();
                    }
                    else
                    {//연결되지 않았다면                   
                        log.Info("Retry Connect UNIS_Server...");
                        SystemConfig.isSvrConnected = ConnectServer();
                        if (SystemConfig.isSvrConnected)
                        {
                            socFunction.SendClientLogon();
                        }
                        m_monitor.UpdateServerStatus(1, SystemConfig.isSvrConnected);
                    }


                }

                catch (Exception ex)
                {
                    log.Error(Common.ExtractExceptionMsg(ex));
                }
            }
            //m_checkUDB.dbDisconnect();
            //m_checkUDB.svrDisconnect();
        }

        #region Connect server
        private bool ConnectServer()
        {
            try
            {
                // 서버 연결
                if (SocketManager.Client != null)
                {
                    SocketManager.Client.Disconnect();
                    SocketManager.Client.onSocketReceive -= new EventHandler<unis.datamodel.SocketReceivedInfoEvent>(Server_onSocketReceive);
                }

                if (SocketManager.Client == null)
                {
                    SocketManager.Client = new ClientManager(SocketType.SyncSocket);
                }
                if (SocketManager.Client.Connect(SystemConfig.RemoteConfig.Connection.UNIS_ServerIP, SystemConfig.RemoteConfig.Connection.UNIS_ServerPort))
                {
                    //  성공 
                    SocketManager.Client.onSocketReceive += new EventHandler<unis.datamodel.SocketReceivedInfoEvent>(Server_onSocketReceive);
                    log.Info("UNIS_Server connection successful!");
                }
                else
                {
                    log.Error("UNIS_Server connection failed!");
                    return false;
                }
            }
            catch (Exception ex)
            {
                log.Error(Common.ExtractExceptionMsg(ex));
                return false;
            }
            return true;
        }

        #endregion

        #region Connect UDB Server
        private bool ConnectUDB()
        {
            try
            {
                string Version = "";

                if (SocketManager.UDBClient != null)
                    SocketManager.UDBClient.Close();

                SocketManager.UDBClient = new UDBClient("Main");

                byte retVal = SocketManager.UDBClient.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    string dest = "";
                    if (SocketManager.UDBClient.dbGetsource(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        udb_log.Error("[C:UDB] Fail to get UNIS_Database Source.");
                        SocketManager.UDBClient.svrDisconnect();
                        return false;
                    }
                    if (SocketManager.UDBClient.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        udb_log.Error("[C:UDB] Fail to connect UNIS_Database");
                        SocketManager.UDBClient.svrDisconnect();
                        return false;
                    }
                }
                else
                {
                    udb_log.Error("[C:UDB] Fail to connect UDB_Server!");
                    return false;
                }
                udb_log.Info("UDB_Server connection successful!");

                // check udb
                //m_checkUDB = new UDBClient("CheckUDB");                
                byte retVal2 = m_checkUDB.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version);
                if (retVal2 == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal2 = m_checkUDB.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd);
                    if (retVal2 == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                    }
                    else
                    {
                        m_checkUDB.svrDisconnect();
                        return false;
                    }
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                log.Error(Common.ExtractExceptionMsg(ex));
                return false;
            }

            return true;
        }
        #endregion
        #endregion

        #region Fingerprint info
        private bool SetBioBSPInfo()  // 일단 현재 BSP 정보 읽고 수정항목 수정한후 다시 설정함.
        {
            // UCBioAPI 기본값 셋팅
            Global.BioAPI_initInfo0 = new UCBioAPI.Type.INIT_INFO_0();

            uint err = Global.ucBioAPI.GetInitInfo(out Global.BioAPI_initInfo0);
            if (err != UCBioAPI.Error.NONE)
            {
                this.SafeInvoke(l => AlarmMsgPopup.Show(string.Format("Failed to get init information! (Error : 0x{0:D2}x)", err)));
                return false;
            }
 
            Global.BioAPI_initInfo0.StructureType = 0;
            Global.BioAPI_initInfo0.MaxFingersForEnroll = (uint)SystemConfig.ServerConfig.FingerPrint.regFpNum;	// 최대 지문 등록 갯수
            Global.BioAPI_initInfo0.NecessaryEnrollNum = 0;			// 최소 지문 등록 갯수
            Global.BioAPI_initInfo0.SamplesPerFinger = 2;			//한지문당 저장 템플릿 2개
            Global.BioAPI_initInfo0.DefaultTimeout = 10000;			// 10초내 입력
            Global.BioAPI_initInfo0.SecurityLevelForEnroll = 5;		// 등록 인증 레벨
            Global.BioAPI_initInfo0.SecurityLevelForVerify = 6;		// 1:1 인증 레벨
            Global.BioAPI_initInfo0.SecurityLevelForIdentify = 5;	// 1:N 인증 레벨
            Global.BioAPI_initInfo0.TemplateFormat = (uint)SystemConfig.ServerConfig.FingerPrint.TemplateFormat;

            Global.ucBioAPI.SetLiveDetectLevel((uint)SystemConfig.ServerConfig.FingerPrint.LiveDetectLevel);
            Global.ucBioAPI.SetTemplateFormat((uint)SystemConfig.ServerConfig.FingerPrint.TemplateFormat);


            err = Global.ucBioAPI.SetInitInfo(Global.BioAPI_initInfo0);
            if (err != UCBioAPI.Error.NONE)
            {
                AlarmMsgPopup.Show(string.Format("Failed to set init information! (Error : 0x{0:D2}x)", err));
                return false;
            }

            // 지문 등록시 콜백 등록
            //UCBioAPI.Type.INIT_INFO_0 initInfo1 = new UCBioAPI.Type.INIT_INFO_0();
            //initInfo1.StructureType = 1;  // must be set 1

            //Global.ucBioAPI.SetInitInfo(initInfo1);

            //INIT_INFO_1 initInfo1;
            //memset(&initInfo1, 0, sizeof(UCBioAPI_INIT_INFO_1));
            //initInfo1.StructureType = 1;  // must be set 1
            //initInfo1.CallbackType = 0;
            //initInfo1.CallbackFunction = MyEnrollCallbackFunction;
            //initInfo1.CallbackUserParam = NULL;

            //err = UCBioAPI_SetInitInfo(sc.hUCBioAPI, 1, &initInfo1);

            return true;
        }
        #endregion

        #region Close event
        bool bClose = false;
        private void MainFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            //if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_CONFIRM_EXIT), MultiLanguage.GetText(MultiLanUnique.TDS_PROGRAM_EXIT), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            //{
            //    ExitWindows();
            //    e.Cancel = false;
            //}
            //else
            //    e.Cancel = true;

            if (SystemConfig.LogonInfo == null)
            {
                e.Cancel = false;
                return;
            }

            if (bClose)
            {
                ExitWindows();
                e.Cancel = false;
            }
            else
            {
                e.Cancel = true;
                //SelectPanel(MainClassType.Exit);
                if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_CONFIRM_EXIT), MultiLanguage.GetText(MultiLanUnique.TDS_PROGRAM_EXIT), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    bClose = true;
                    this.Close();
                }
            }
        }

        private void ExitWindows()
        {
            try
            {
                XmlManager.XMLSerialize(string.Format(@"{0}\config\RManager.xml", Global.StartupPath), SystemConfig.RemoteConfig, typeof(RManager));

                m_checkThread = false;

                if (m_main != null)
                    m_main.Destroy();
                if (m_monitor != null)
                    m_monitor.Destroy();
                if (m_terminal != null)
                    m_terminal.Destroy();
                if (m_employee != null)
                    m_employee.Destroy();
                if (m_visitor != null)
                    m_visitor.Destroy();
                if (m_blacklist != null)
                    m_blacklist.Destroy();
                if (m_access != null)
                    m_access.Destroy();
                if (m_location != null)
                    m_location.Destroy();
                if (m_tna != null)
                    m_tna.Destroy();
                if (m_meal != null)
                    m_meal.Destroy();
                if (m_sitemap != null)
                    m_sitemap.Destroy();
                //m_exit.Destroy();

                //if (SystemConfig.ServerConfig.FingerPrint.DeviceID != UCBioAPI.Type.DEVICE_ID.NONE)
                //    Global.ucBioAPI.CloseDevice(UCBioAPI.Type.DEVICE_ID.AUTO);

                if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == true)
                {
                    Global.BioAPI_fastSearch = new UCBioAPI.FastSearch(Global.ucBioAPI);
                    uint err = Global.BioAPI_fastSearch.TerminateEngine();
                    SystemConfig.ServerConfig.FingerPrint.InitFastSearch = false;
                    Global.BioAPI_fastSearch = null;
                }


                ClientLogOff();

            }
            catch (Exception ex) { log.Error(ex.Message); }
        }

        private void ClientLogOff()
        {
            SocketFunction sockFunc = new SocketFunction();
            sockFunc.SendClientLogOff();

            DBFunction m_dbFunc = new DBFunction();
            m_dbFunc.DBSaveClientLog(SystemConfig.LogonInfo.uid, 2, 1, Global.LocalIpAddress); // 해지 로그 남김

            if (m_userThread1 != null)
                m_userThread1.Abort();
            if (m_userThread2 != null)
                m_userThread2.Abort();
            if (m_socketCheckThread != null)
                m_socketCheckThread.Abort();


            if (SystemConfig.isSvrConnected)
                SocketManager.Client.Close();
            if (SystemConfig.isUDBSvrConnected)
            {
                SocketManager.UDBClient.dbDisconnect();
                SocketManager.UDBClient.svrDisconnect();
                if (m_checkUDB != null)
                {
                    m_checkUDB.dbDisconnect();
                    m_checkUDB.svrDisconnect();
                }
            }
        }


        #endregion

    }

    public static class MainControl
    {
        #region 화면 전환
        public delegate void ChangeMainClassHandler(MainClassType type, SubClassType subMenu);
        public static event ChangeMainClassHandler onChangedMainControl;

        public static MainClassType PreView { get; set; }

        public static void ChangeView(MainClassType type, SubClassType subMenu)
        {
            if (onChangedMainControl != null)
            {
                onChangedMainControl(type, subMenu);

                if (type == MainClassType.Monitor || type == MainClassType.Terminal || type == MainClassType.Employee
                    || type == MainClassType.Visitor || type == MainClassType.Blacklist || type == MainClassType.Access
                    || type == MainClassType.Location || type == MainClassType.TimeAndAttendance || type == MainClassType.Meal)
                {
                    PreView = type;
                }
            }
        }
        #endregion

        #region 오른쪽 슬라이드 메뉴
        public delegate void ShowSlideHandler();
        public static event ShowSlideHandler onShowSlideMenu;
        public static void ShowSlideMenu()
        {
            onShowSlideMenu();
        }
        #endregion

    }
}

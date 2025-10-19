// define에 따라 Paxton & Avigilon 릴리즈 됨
//#define _PAXTON
// #define _AVIGILON


/*
1. Net2에서 지문토큰이 있고 사용자가 Access 권한 있는 사용자 등록 시 팝업
2. Net2에서 Access 권한이 있는 사용자에 추가로 지문토큰을 추가했을 경우 팝업
3. Net2에서 Access 권한이 있던 사용자를 Access 권한을 제거했을 경우 UNIS에서 해당 토큰 삭제됨
4. Net2에서 Access 권한이 있고 Token 이 있던 사용자 지문 Token 삭제 시 UNIS에서도 삭제됨 
 * 
 * 
 */

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using UNIONCOMM.SDK.UCBioBSP;
using unis.common;
using unis.common.converter;
using unis.datamodel;
using unis.presentation.view;
using unis.presentation.view.menu;
using unis.socket;
using unis.socket.client;

namespace QEManager
{
    public partial class MainFm : BasicStyleFm//Form
    {
        private LogManager log = new LogManager(LogType.QEManager, Application.StartupPath);

        IManager m_System;

        DBFunction m_dbFunc;

        Thread m_socketCheckThread;

        List<RegUserFm> m_formList = new List<RegUserFm>();


        public MainFm()
        {
            InitializeComponent();

            SetMsg("Info", 0, "Start!");
        }


        private void MainFm_Load(object sender, EventArgs e)
        {
            //QEManager.Properties.Settings.Default.Properties;

            // 시스템 파일 로드 -first perform
            SetMsg("Info", 0, "Load System Config..");
            GetProcessConfig();

            // 필요한 폴더 생성
            SetMsg("Info", 0, "Create directory");
            CreateDirectory();

            // 구성 정보 가져오기            
            SetMsg("Info", 0, "Load Local Config..");
            if(!GetLocalConfig())
            {
                EnvironmentFm dlg = new EnvironmentFm();
                dlg.ShowDialog();
            }

            // 멀티 언어 로드
            SetMsg("Info", 0, "Load MutiLanguage..");
            LoadMultiLanguage_ODBC();

            // UDB 연결       
            SetMsg("Info", 0, "Connect UDB Server..");
            SystemConfig.isUDBSvrConnected = ConnectUDB();
            if(SystemConfig.isUDBSvrConnected)
                SetMsg("Info", 0, "Connect UDB Server..OK");

            // 서버 연결            
            SetMsg("Info", 0, "Connect Auth Server..");
            SystemConfig.isSvrConnected = ConnectServer();
            if (SystemConfig.isSvrConnected)
                SetMsg("Info", 0, "Connect Auth Server..OK");

            // 시스템 데이터베이스 로드
            SetMsg("Info", 0, "Load System Database..");

            if (!SystemConfig.isUDBSvrConnected || !SystemConfig.isSvrConnected)
            {
                EnvironmentFm dlg = new EnvironmentFm();
                dlg.ShowDialog();

                this.Close();
                return;
            }
            else
            {
                m_dbFunc = new DBFunction();

                //if (!m_dbFunc.DBChangeDatabaseLayout())
                //{
                //    MessageBox.Show("Fail to Function DBChangeDatabaseLayout().!!!");
                //    Environment.Exit(Environment.ExitCode);
                //}
                //m_dbFunc.DBCheckConnectServer();

                GetServerConfig();
                SetMsg("Info", 0, "Load System Database..OK");
            }

            SetMsg("Info", 0, "Init FP Info..");
            #region 지문 정보 초기화
            try
            {
                Global.ucBioAPI = new UCBioAPI();
                UCBioAPI.Type.VERSION version = new UCBioAPI.Type.VERSION();
                Global.ucBioAPI.GetVersion(out version);
                Global.UCBioBSPVersion = string.Format("{0}.{1}.{2}.{3}", version.Major1, version.Major2, version.Minor1, version.Minor2);
                SetBioBSPInfo();
                Global.ucBioAPI.SetCaptureQuality(0, (uint)SystemConfig.RemoteConfig.General.CaptureQulity, 0, 0);
                SystemConfig.ServerConfig.FingerPrint.DeviceID = UCBioAPI.Type.DEVICE_ID.NONE;

                InitializeFastSearchEngine();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            #endregion

            if (SystemConfig.isUDBSvrConnected)
            {
                SetMsg("Info", 0, "Load General Database..");
                LoadGeneralDB();

                // 유사지문을 사용하기 위함
                m_dbFunc.GetEmployeeListEx(SystemConfig.UserInfo, SystemConfig.EmployeeInfo); // 사원 정보
            }

            SystemConfig.m_mapDVRInfo = new Dictionary<int, DvrInfo>();

            m_socketCheckThread = new Thread(new ThreadStart(CheckSocket));
            m_socketCheckThread.IsBackground = true;
            m_socketCheckThread.Start();



            m_System = new PaxtonManager();
            lblStatus.Text = string.Format("PAXTON v{0}", System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString());
            
            //m_System = new AvigilonManager();
            //lblStatus.Text = string.Format("AVIGILON v{0}", System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString());

            m_System.OnRegUser += m_System_OnRegUser;
            m_System.OnLogMessage += m_System_OnLogMessage;
            if(m_System.Start())
            {
                SetMsg("Info", 0, "Connect Paxton Net2..OK");                
            }
            else
            {
                MessageBox.Show("Can not connect to Paxton server.");

                EnvironmentFm dlg = new EnvironmentFm();
                dlg.ShowDialog();

                this.Close();
                return;
            }


            this.Hide();
        }

        #region Regist User
        void m_System_OnRegUser(object sender, EnrollEventArgs e)
        {
            if (e.UID.ToString().Length > 8)
            {
                MessageBox.Show("UID is greater than 8 digits.");
                return;
            }

            if (!ContainShowDlg(e.UID) && m_formList.Count < 5)
            {
                this.Invoke(new MethodInvoker(delegate()
                {
                    ShowRegUser(e.UID, e.Name, e.Unique);
                }));
            }
        }

        private void ShowRegUser(int uid, string name, string unique)
        {
            SetMsg("Info", uid, string.Format("RegUser Name:{0}, Unique:{1}", name, unique));

            User usr = m_dbFunc.GetUser(uid);

            RegUserFm dlg = new RegUserFm(usr == null ? 0 : 1);
            dlg.onClosed += dlg_onClosed;
            dlg.UserID = uid;
            dlg.UserUnique = string.IsNullOrEmpty(unique) ? uid.ToString() : unique;
            dlg.txtUserName.Text = name;
            //dlg.txtTokenNo.Text=cards[0].key
            dlg.Show();

            m_formList.Add(dlg);
        }


        void dlg_onClosed(RegUserFm obj)
        {
            m_formList.Remove(obj);
        }

        private bool ContainShowDlg(int id)
        {
            foreach (RegUserFm item in m_formList)
            {
                if (item.UserID == id)
                    return true;
            }
            return false;
        }
        #endregion

        void m_System_OnLogMessage(object sender, LogEventArgs e)
        {
            SetMsg(e.Type, 0, e.Message);
        }

        #region Socket Receive
        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            PACKET_HEADER ph = e.PacketHeader;

            switch ((SocketManager.CMD)e.PacketHeader.Command)
            {
                case SocketManager.CMD.BROADCAST_SYNCH_DATA:
                    {
                        if (ph.ClientID == SystemConfig.CID) return;	// 본인것 제외

                        string str = "";

                        switch ((JOB)ph.Param1)
                        {
                            case JOB.CLASS_TERMINAL:
                                {

                                    int tid = BitConverter.ToInt32(ph.Param3, 0);

                                    if (ph.Param2 == (int)JOB.PROC_DELETE) // 삭제
                                    {
                                        SystemConfig.TerminalInfo.Remove(tid);
                                        str = string.Format("Delete terminal:{0}, Terminal has been removed.", tid);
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
                                            str = string.Format("Add terminal:{0}, Terminal has been added.", tid);
                                        }
                                        else if (ph.Param2 == (int)JOB.PROC_MODIFY) // 수정
                                        {
                                            SystemConfig.TerminalInfo.Update(t);
                                            str = string.Format("Modify terminal:{0}, terminal has been fixed.", tid);
                                        }
                                    }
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
                                        }
                                        break;
                                    }

                                    DBFunction dbFunction = new DBFunction();
                                    User usr = dbFunction.GetUser(nUid);
                                    Employee emp = dbFunction.GetEmployee(nUid);

                                    if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
                                    {
                                        if (SystemConfig.LogonInfo.cOffice != emp.Office) return;
                                    }
                                    else if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서
                                    {
                                        if (SystemConfig.LogonInfo.cPost != emp.Post) return;
                                    }


                                    if (ph.Param2 == (int)JOB.PROC_INSERT)  // 사원 추가
                                    {
                                        SystemConfig.UserInfo.Add(usr);
                                        SystemConfig.EmployeeInfo.Add(emp);

                                        //List<UserCard> ucards = dbFunction.GetUserCard(nUid);
                                        //if (ucards != null) SystemConfig.UserCardInfo.Add(ucards);
                                        //UserFinger ufg = dbFunction.GetUserFinger(nUid);
                                        //if (ufg != null) SystemConfig.UserFingerInfo.Add(ufg);
                                        //UserPicture upic = dbFunction.GetUserPictuer(nUid);
                                        //if (upic != null) SystemConfig.UserPictureInfo.Add(upic);
                                        //UserFace ufc = dbFunction.GetUserFace(nUid);
                                        //if (ufc != null) SystemConfig.UserFaceInfo.Add(ufc);

                                        str = string.Format("Add user:{0}\rThe user has been added.", nUid);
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


                                        str = string.Format("Modify user:{0}\rUser has been fixed.", nUid);
                                    }
                                    else if (ph.Param2 == (int)JOB.PROC_DELETE) // 사원 삭제
                                    {
                                        SystemConfig.UserInfo.Remove(nUid);
                                        SystemConfig.EmployeeInfo.Remove(nUid);

                                        //SystemConfig.UserCardInfo.Remove(nUid);
                                        //SystemConfig.UserFingerInfo.Remove(nUid);
                                        //SystemConfig.UserPictureInfo.Remove(nUid);
                                        //SystemConfig.UserFaceInfo.Remove(nUid);


                                        str = string.Format("Delete user:{0}\rThe user has been deleted.", nUid);
                                    }
                                    else if (ph.Param2 == (int)JOB.PROC_BLACKLIST) // 블랙리스트 처리
                                    {
                                        usr.Blacklist = 1;
                                        SystemConfig.UserInfo.Update(usr);

                                    }
                                    else if (ph.Param2 == (int)JOB.SYNCH_PREPARE)  // 서버에서 사용자 전송시작
                                    {
                                        //m_nSynchCount = 0; // Count 초기화
                                    }
                                    else if (ph.Param2 == (int)JOB.SYNCH_FINISH)  // 서버에서 사용자 전송종료(uid = 전체 전송 Count)
                                    {

                                    }
                                }
                                break;
                        }

                        log.Info(str);
                    }
                    break;
            }

        }
        #endregion

        #region Get OS System Config
        /// <summary>
        /// 현재 운영체제 시스템 정보 가져오기
        /// </summary>
        private void GetProcessConfig()
        {
            Global.StartupPath = Application.StartupPath;
            Global.LocalIpAddress = Common.GetipAddress();

            Global.Version = string.Format("QEManager v{0}", System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString());         
            //Global.Version = string.Format("QEM_PAXTON v{0}", System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString());

            //Global.Version = string.Format("QEM_AVIGILON v{0}", System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString());


        }
        #endregion

        #region Create requred Directory
        private void CreateDirectory()
        {
            // 전체 경로로 수정할 것
            Directory.CreateDirectory(string.Format("{0}\\config", Global.StartupPath));
            if (!Directory.Exists(string.Format("{0}\\log", Global.StartupPath)))
            {
                Directory.CreateDirectory(string.Format("{0}\\log", Global.StartupPath));
            }
            //Directory.CreateDirectory(string.Format("{0}\\update log", Global.StartupPath));


            // 권한 설정
            //SetDirectorySecurity(string.Format("{0}\\config", Global.StartupPath));
            //SetDirectorySecurity(string.Format("{0}\\logs", Global.StartupPath));
            //SetDirectorySecurity(string.Format("{0}\\update log", Global.StartupPath));
        }
        #endregion

        #region Get Local Config
        /// <summary>
        /// 클라이언트 정보 가져오기
        /// </summary>
        private bool GetLocalConfig()
        {
            bool isExistConfigFile = false;
            try
            {
                if (File.Exists(string.Format(@"{0}\config\RManager.xml", Global.StartupPath)))
                {
                    SystemConfig.RemoteConfig = XmlManager.XMLDeserialize(string.Format(@"{0}\config\RManager.xml", Global.StartupPath), typeof(RManager)) as RManager;
                    isExistConfigFile = true;
                }
            }
            catch { }

            if (SystemConfig.RemoteConfig == null)
                SystemConfig.RemoteConfig = new RManager();

            // 기본 정보
            if (SystemConfig.RemoteConfig.General == null)
            {
                SystemConfig.RemoteConfig.General = new GeneralConfig();
                if (Thread.CurrentThread.CurrentCulture.Name == "en-US")
                    SystemConfig.RemoteConfig.General.Language = 0;
                else if (Thread.CurrentThread.CurrentCulture.Name == "ko-KR")
                    SystemConfig.RemoteConfig.General.Language = 1;
                else if (Thread.CurrentThread.CurrentCulture.Name == "ja-jp")
                    SystemConfig.RemoteConfig.General.Language = 2;
                else
                    SystemConfig.RemoteConfig.General.Language = 0;

                //SystemConfig.RemoteConfig.General.MonitorLstMaxCnt = 5000;
                //SystemConfig.RemoteConfig.General.SearchLstMaxCnt = 100000;
                //SystemConfig.RemoteConfig.General.TerminalMonitor = true;
                //SystemConfig.RemoteConfig.General.ClientMonitor = true;
                //SystemConfig.RemoteConfig.General.DoorRemoteCtrol = 0;
                SystemConfig.RemoteConfig.General.LogLevel = "Info";

                SystemConfig.RemoteConfig.General.AutoUpdate = 0;
                SystemConfig.RemoteConfig.General.FontName = "Tahoma";
                SystemConfig.RemoteConfig.General.FontSize = 9;
                SystemConfig.RemoteConfig.General.FontColor = "Black";
                SystemConfig.RemoteConfig.General.FontBold = false;
            }
            //if (SystemConfig.RemoteConfig.General.AuthFailListColor == null)
            //    SystemConfig.RemoteConfig.General.AuthFailListColor = "255,255,0";
            //if (SystemConfig.RemoteConfig.General.NoAuthUserListColor == null)
            //    SystemConfig.RemoteConfig.General.NoAuthUserListColor = "255,255,0";

            // 연결 정보
            if (SystemConfig.RemoteConfig.Connection == null)
            {
                SystemConfig.RemoteConfig.Connection = new ConnectionConfig();
                SystemConfig.RemoteConfig.Connection.UDBServerIP = "127.0.0.1";
                SystemConfig.RemoteConfig.Connection.UDBServerPort = 9872;
                SystemConfig.RemoteConfig.Connection.UNIS_ServerIP = "127.0.0.1";
                SystemConfig.RemoteConfig.Connection.UNIS_ServerPort = 9871;
                SystemConfig.RemoteConfig.Connection.ServiceManagerPort = 9874;
            }
            // 사진 팝업 정보
            //if (SystemConfig.RemoteConfig.PicturePopup == null)
            //{
            //    SystemConfig.RemoteConfig.PicturePopup = new PicturePopupConfig();
            //    SystemConfig.RemoteConfig.PicturePopup.MaxPopup = 6;
            //    SystemConfig.RemoteConfig.PicturePopup.CloseTime = 100;
            //    SystemConfig.RemoteConfig.PicturePopup.PopupSize = 1;
            //}
            // 알람 팝업 정보
            //if (SystemConfig.RemoteConfig.AlarmPopup == null)
            //{
            //    SystemConfig.RemoteConfig.AlarmPopup = new AlarmPopupConfig();
            //    SystemConfig.RemoteConfig.AlarmPopup.PopupMax = 3;
            //    SystemConfig.RemoteConfig.AlarmPopup.PopupSize = 0;
            //    SystemConfig.RemoteConfig.AlarmPopup.PopupTime = 60;
            //    SystemConfig.RemoteConfig.AlarmPopup.SoundFile = "";
            //    SystemConfig.RemoteConfig.AlarmPopup.Disconnect = false;
            //    SystemConfig.RemoteConfig.AlarmPopup.MatchingFail = false;
            //    SystemConfig.RemoteConfig.AlarmPopup.CoverOpen = false;
            //    SystemConfig.RemoteConfig.AlarmPopup.DoorPick = false;
            //    SystemConfig.RemoteConfig.AlarmPopup.LockError = false;
            //}
            // 카드 레이아웃 정보
            if (SystemConfig.RemoteConfig.CardSerialFormat == null)
            {
                SystemConfig.RemoteConfig.CardSerialFormat = new CardSerialFormatConfig();
                SystemConfig.RemoteConfig.CardSerialFormat.TotalSerialByteNum = 0;
                SystemConfig.RemoteConfig.CardSerialFormat.ByteIndex_0 = 0;
                SystemConfig.RemoteConfig.CardSerialFormat.ByteIndex_1 = 1;
                SystemConfig.RemoteConfig.CardSerialFormat.ByteIndex_2 = 2;
                SystemConfig.RemoteConfig.CardSerialFormat.ByteIndex_3 = 3;
                SystemConfig.RemoteConfig.CardSerialFormat.ByteIndex_4 = 4;
                SystemConfig.RemoteConfig.CardSerialFormat.ByteIndex_5 = 5;
                SystemConfig.RemoteConfig.CardSerialFormat.ByteIndex_6 = 6;
                SystemConfig.RemoteConfig.CardSerialFormat.ByteIndex_7 = 7;
            }
            // 근태 정보
            //if (SystemConfig.RemoteConfig.WorkLastProc == null)
            //    SystemConfig.RemoteConfig.WorkLastProc = new WorkLastProcConfig();

            // 업데이트 정보
            //if (SystemConfig.RemoteConfig.AutoUpdate == null)
            //{
            //    SystemConfig.RemoteConfig.AutoUpdate = new AutoUpdateConfig();
            //    SystemConfig.RemoteConfig.AutoUpdate.UpdateAddress = "http://127.0.0.1/";
            //    SystemConfig.RemoteConfig.AutoUpdate.UpdateList = "UnisUpdateList.txt";
            //    SystemConfig.RemoteConfig.AutoUpdate.AfterExeFile = "UNIS_RManager.exe";
            //}
            // 기타 정보
            if (SystemConfig.RemoteConfig.Other == null)
            {
                SystemConfig.RemoteConfig.Other = new OtherConfig();
            }
            if (SystemConfig.RemoteConfig.Other.Paxton == null)
            {
                SystemConfig.RemoteConfig.Other.Paxton = new PaxtonConfig();
                SystemConfig.RemoteConfig.Other.Paxton.Used = false;
                SystemConfig.RemoteConfig.Other.Paxton.IpAddress = "127.0.0.1";
                SystemConfig.RemoteConfig.Other.Paxton.Port = 8025;
                SystemConfig.RemoteConfig.Other.Paxton.UserID = "System engineer";
                SystemConfig.RemoteConfig.Other.Paxton.UserPw = "net2";
            }

#if _DEBUG
            SystemConfig.RemoteConfig.Connection.UDBServerIP = "192.168.0.2";
            SystemConfig.RemoteConfig.Connection.UNIS_ServerIP = "192.168.0.2";
            

            SystemConfig.RemoteConfig.Other.Paxton.IpAddress = "192.168.0.12";
            SystemConfig.RemoteConfig.Other.Paxton.UserID = "System engineer"; // "kyc 1234 mrk"; // "System engineer" "kang"
            SystemConfig.RemoteConfig.Other.Paxton.UserPw = "net2";
            //SystemConfig.RemoteConfig.Other.Paxton.IpAddress = "192.168.30.79";
            //SystemConfig.RemoteConfig.Other.Paxton.UserID = "mrk,kyc";
            //SystemConfig.RemoteConfig.Other.Paxton.UserPw = "1234";
#endif

            //if (SystemConfig.RemoteConfig.Other.Avigilon == null)
            //{
            //    SystemConfig.RemoteConfig.Other.Avigilon = new AvigilonConfig();
            //    SystemConfig.RemoteConfig.Other.Avigilon.Used = false;
            //    SystemConfig.RemoteConfig.Other.Avigilon.Address = "127.0.0.1";
            //    SystemConfig.RemoteConfig.Other.Avigilon.Port = 9875;
            //    SystemConfig.RemoteConfig.Other.Avigilon.UserID = "admin";
            //    SystemConfig.RemoteConfig.Other.Avigilon.UserPw = "";
            //    SystemConfig.RemoteConfig.Other.Avigilon.CertificateFile = @"cert\avobiometric.cer";
            //    SystemConfig.RemoteConfig.Other.Avigilon.CertificateFile_PFX = @"cert\avobiometric.loc.pfx";
            //    SystemConfig.RemoteConfig.Other.Avigilon.CertificateFilePwd = "4E5965D32D28662A96415AFB662804DE";
            //    SystemConfig.RemoteConfig.Other.Avigilon.UseSSL = true;
            //}

            try
            {
                //MessageBox.Show("loader 2");
                XmlManager.XMLSerialize(string.Format(@"{0}\config\RManager.xml", Global.StartupPath), SystemConfig.RemoteConfig, typeof(RManager));
            }
            catch { }

            SystemConfig.LogonInfo = new LogonInfo();
            SystemConfig.LogonInfo.auth = new AuthorityItem();
            SystemConfig.LogonInfo.auth.mgrScope = 2;

            return isExistConfigFile;
        }
        #endregion

        #region Load MultiLanguage
        private void LoadMultiLanguage_ODBC()
        { // http://stackoverflow.com/questions/15828/reading-excel-files-from-c-sharp

            try
            {
                string fileName = string.Format("{0}\\config\\Language.xls", Global.StartupPath);
                string connectionString = string.Format("Provider=Microsoft.Jet.OLEDB.4.0; data source={0}; Extended Properties=Excel 8.0;", fileName);

                OleDbDataAdapter adapter = new OleDbDataAdapter("SELECT * FROM [UCMultiLangDef$]", connectionString);
                System.Data.DataSet ds = new System.Data.DataSet();

                adapter.Fill(ds, "UCMultiLangDef");

                DataTable data = ds.Tables["UCMultiLangDef"];
                //English Language (Editable)

                MultiLanguage.SetColumnText(data.Columns[2].ToString(), data.Columns[3].ToString(), data.Columns[4].ToString(), data.Columns[5].ToString());


                // Set Data          
                for (int i = 1; i < data.Rows.Count; i++)
                {
                    //if (data.Rows[i]. > 4)
                    MultiLanguage.SetText(data.Rows[i][0].ToString(), data.Rows[i][1].ToString(), data.Rows[i][2].ToString(), data.Rows[i][3].ToString(), data.Rows[i][4].ToString(), data.Rows[i][5].ToString());
                }

                // 자주쓰는 스트링 저장
                Global.strProcessing = "Processing";
            }

            catch (Exception ex)
            {
                log.Error(ex);
            }
        }
        #endregion

        #region Connect UDB Server
        private bool ConnectUDB()
        {
            try
            {
                string Version = "";

                string strOdbcName = SystemConfig.RemoteConfig.Connection.UdbAccount == null ? Global.UNIS_Name : string.IsNullOrEmpty(SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName) ? Global.UNIS_Name : SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName;
                string strUserID = SystemConfig.RemoteConfig.Connection.UdbAccount == null ? Global.UNIS_User : string.IsNullOrEmpty(SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId) ? Global.UNIS_User : SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId;
                string strPwd = SystemConfig.RemoteConfig.Connection.UdbAccount == null ? Global.UNIS_Pwd : string.IsNullOrEmpty(SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd) ? Global.UNIS_Pwd : SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd;

                SocketManager.UDBClient = new UDBClient("Main");
                byte retVal = SocketManager.UDBClient.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    Global.UDBVersion = Version;
                    log.Info(string.Format("Main UDB Version : {0}", Version));

                    string dest = "";
                    if (SocketManager.UDBClient.dbGetsource(strOdbcName, strUserID, strPwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        log.Error("[C:UDB] Fail to get UNIS_Database Source.");
                        SocketManager.UDBClient.svrDisconnect();
                        return false;
                    }
                    if (SocketManager.UDBClient.dbConnect(strOdbcName, strUserID, strPwd) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        log.Error("[C:UDB] Fail to connect UNIS_Database");
                        SocketManager.UDBClient.svrDisconnect();
                        return false;
                    }
                }
                else
                {
                    log.Error("[C:UDB] Fail to connect UDB_Server!");
                    return false;
                }

                // check udb
                m_checkUDB = new UDBClient("CheckUDB");
                byte retVal2 = m_checkUDB.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version);
                if (retVal2 == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal2 = m_checkUDB.dbConnect(strOdbcName, strUserID, strPwd);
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

            log.Info("UDB_Server connection!");
            return true;
        }
        #endregion

        #region Connect server
        private bool ConnectServer()
        {
            try
            {
                if (SocketManager.Client != null)
                {
                    SocketManager.Client.Disconnect();
                    SocketManager.Client.onSocketReceive -= new EventHandler<unis.datamodel.SocketReceivedInfoEvent>(Client_onSocketReceive);
                }

                // 서버 연결
                SocketManager.Client = new ClientManager(SocketType.SyncSocket);
                if (SocketManager.Client.Connect(SystemConfig.RemoteConfig.Connection.UNIS_ServerIP, SystemConfig.RemoteConfig.Connection.UNIS_ServerPort))
                {
                    //  성공
                    SocketManager.Client.onSocketReceive += new EventHandler<unis.datamodel.SocketReceivedInfoEvent>(Client_onSocketReceive);

                    SocketFunction socFunction = new SocketFunction();
                    socFunction.SendClientLogon();
                }
                else
                {
                    log.Error("Server connection failed!");
                    return false;
                }

                // 서버 연결 체크
                //m_checkServerThread = new Thread(new ThreadStart(CheckServer));
                //m_checkServerThread.Start();
            }
            catch (Exception ex)
            {
                log.Error(Common.ExtractExceptionMsg(ex));
                return false;
            }

            log.Info("UNIS_Server connection!");
            return true;
        }

        #endregion

        #region Check Socket Connection
        private bool m_checkThread = true;
        private UDBClient m_checkUDB;
        void CheckSocket()
        {
            SocketFunction socFunction = new SocketFunction();

            while (m_checkThread)
            {
                if (!SocketManager.UDBClient.IsProcessing)
                {
                    if (m_checkUDB != null && m_checkUDB.IsConnected && SystemConfig.isUDBSvrConnected)
                    {//연결 되었다면 
                        byte retVal = m_checkUDB.dbTestFun();
                        SystemConfig.isUDBSvrConnected = retVal == (byte)unis.socket.client.UDBClient.DefRsp.RSP_OK ? true : false;
                    }
                    else
                    {//연결되지 않았다면   
                        log.Info("Retry Connect UDBServer...");
                        SystemConfig.isUDBSvrConnected = ConnectUDB();
                    }
                }



                // 인증 서버 확인
                if (SocketManager.Client.IsConnected && SystemConfig.isSvrConnected)
                {//연결 되었다면
                    socFunction.ClientTestCommand();
                }
                else
                {//연결되지 않았다면                   
                    log.Info("Retry Connect Server...");
                    SystemConfig.isSvrConnected = ConnectServer();
                    if (SystemConfig.isSvrConnected)
                    {
                        socFunction.SendClientLogon();
                    }
                }


                Thread.Sleep(5000);
            }

            //m_checkUDB.dbDisconnect();
            //m_checkUDB.svrDisconnect();
        }

        #endregion

        #region Get Configuration Values set in the Database
        private void GetServerConfig()
        {
            if (SystemConfig.LogonInfo == null)
                SystemConfig.LogonInfo = new LogonInfo();

            if (SystemConfig.ServerConfig == null)
                SystemConfig.ServerConfig = new ServerConfig();
            if (SystemConfig.ServerConfig.Gerneral == null)
                SystemConfig.ServerConfig.Gerneral = new ServerGeneralConfig();
            if (SystemConfig.ServerConfig.FingerPrint == null)
                SystemConfig.ServerConfig.FingerPrint = new FingerPrintConfig();
            if (SystemConfig.ServerConfig.Emergency == null)
                SystemConfig.ServerConfig.Emergency = new EmergencyConfig();
            if (SystemConfig.ServerConfig.TNA == null)
                SystemConfig.ServerConfig.TNA = new TimeAttendance();

            if (SystemConfig.PwdConfig == null)
                SystemConfig.PwdConfig = new PasswordConfig();

            SystemConfig.ServerConfig = m_dbFunc.GetServerConfig();
            SystemConfig.PwdConfig = m_dbFunc.GetPasswordConfig();
            SystemConfig.ServerConfig.NecessityField = m_dbFunc.GetNecessityField();

            if (SystemConfig.bUnisWork)
                SystemConfig.ServerConfig.TNA = m_dbFunc.GetWorkConfig();

            //SystemConfig.ServerConfig.Gerneral.autodown = 1; // 자동 동기화 고정 여부 결정

        }
        #endregion

        #region Fingerprint info
        private bool SetBioBSPInfo()  // 일단 현재 BSP 정보 읽고 수정항목 수정한후 다시 설정함.
        {
            // UCBioAPI 기본값 셋팅
            Global.BioAPI_initInfo0 = new UCBioAPI.Type.INIT_INFO_0();

            uint err = Global.ucBioAPI.GetInitInfo(out Global.BioAPI_initInfo0);
            if (err != UCBioAPI.Error.NONE)
            {
                log.Error(string.Format("Failed to get init information! (Error : 0x{0:D2}x)", err));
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
                log.Error(string.Format("Failed to set init information! (Error : 0x{0:D2}x)", err));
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
                    }
                    else
                    {
                        log.Error(string.Format("Failed to initialize FastSearch Engine! (Error : 0x{0:D2}x)", err));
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

        #region 기본적인 정보 DB 로드
        private void LoadGeneralDB()
        {
            try
            {

                if (m_dbFunc == null)
                    m_dbFunc = new DBFunction();

                SystemConfig.TerminalInfo = new Terminals();
                SystemConfig.TerminalInfo = m_dbFunc.GetTerminals();


                // 사업장 코드 정보                
                SystemConfig.BranchInfo = m_dbFunc.GetCodeNameList(DBTable.cOffice);

                // 부서 코드 정보                
                SystemConfig.DepartmentInfo = m_dbFunc.GetCodeNameList(DBTable.cPost);

                // 직위 코드 정보                
                SystemConfig.StaffInfo = m_dbFunc.GetCodeNameList(DBTable.cStaff);

                // 휴일 코드 정보                
                SystemConfig.HolidayInfo = m_dbFunc.GetCodeNameList(DBTable.cHoliday);

                // 권한 코드 정보                
                SystemConfig.AuthorityInfo = m_dbFunc.GetCodeNameList(DBTable.cAuthority);

                // 출입 그룹 코드 정보                
                SystemConfig.AccessInfo = m_dbFunc.CreateRestrictAccessGroupList();

                // 안티패스백 코드 정보
                SystemConfig.AntiPassbackInfo = m_dbFunc.GetAntiPassbackList();

                if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == true)
                { }

                SystemConfig.UserInfo = new Users();
                SystemConfig.EmployeeInfo = new Employees();
                //SystemConfig.UserCardInfo = new UserCards();

                m_dbFunc.GetEmployeeListEx(SystemConfig.UserInfo, SystemConfig.EmployeeInfo); // 사원 정보

                //SystemConfig.UserCardInfo = m_dbFunc.GetUserCards();   // 카드 정보
                SetMsg("Info", 0, "Load General Database..OK");
            }
            catch (Exception ex)
            {
                MessageBox.Show(Common.ExtractExceptionMsg(ex));
            }
        }
        #endregion

        private void btnClear_Click(object sender, EventArgs e)
        {
            lsvLog.Items.Clear();
        }

        #region Context Menu
        private void menUser_Click(object sender, EventArgs e)
        {
            m_System.ShowUser();
        }

        private void mnuTerminal_Click(object sender, EventArgs e)
        {
            TerminalViewFm dlg = new TerminalViewFm();
            dlg.ShowDialog();
        }

        //private void ctmFirmware_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        OpenFileDialog openFileDlg = new OpenFileDialog();
        //        openFileDlg.RestoreDirectory = true;
        //        //openFileDlg.InitialDirectory = @"C:\";
        //        openFileDlg.Filter = "bin file(*.bin)|*.bin|All File(*.*)|*.*";
        //        openFileDlg.FilterIndex = 1;
        //        openFileDlg.Multiselect = false;
        //        openFileDlg.RestoreDirectory = true;
        //        if (openFileDlg.ShowDialog(this) == DialogResult.OK)
        //        {
        //            FirmwareUpgradeFm fu = new FirmwareUpgradeFm(openFileDlg.FileName);
        //            fu.ShowDialog(this);

        //        }
        //    }
        //    catch (Exception ex)
        //    { MessageBox.Show(ex.Message); }
        //}

        private void mnuWiegand_Click(object sender, EventArgs e)
        {
            SetWiegandFormatFm dlg = new SetWiegandFormatFm();
            dlg.ShowDialog(this);
        }

        //private void ctmBackup_Click(object sender, EventArgs e)
        //{   
        //    if (SocketManager.UDBClient.dbType != 1)
        //    {
        //        MessageBox.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ONLYMDBBACKUP), MultiLanguage.GetText(MultiLanUnique.TDS_DATA_BACKUP));
        //        return;
        //    }

        //    byte dwError = SocketManager.UDBClient.dbBackup("");
        //    if ((byte)UDBClient.DefRsp.RSP_OK == dwError)
        //    {
        //        SocketManager.UDBClient.dbDisconnect();
        //        SocketManager.UDBClient.dbConnect(SocketManager.ODBC_UNISNAME, SocketManager.ODBC_UNISUSER, SocketManager.ODBC_UNISPSWD);
        //        MessageBox.Show("Database backup is completed !!!");
        //    }
        //    else
        //    {
        //        log.Error("[MDB_Backup] Database backup is failed !!!");
        //        MessageBox.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
        //    }
        //}

        private void mnuSetting_Click(object sender, EventArgs e)
        {
            EnvironmentFm dlg = new EnvironmentFm();
            dlg.ShowDialog();
        }

        private void mnuListClear_Click(object sender, EventArgs e)
        {
            lsvLog.Items.Clear();
        }

        private void mnuClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to close the program?", "Program exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                this.Close();
        }
        #endregion

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            this.Show();
        }

        private delegate void SetLogMsgHandle(string type, int uid, string msg);
        private void SetMsg(string type, int uid, string msg)
        {
            if (lsvLog.InvokeRequired)
            {
                lsvLog.Invoke(new SetLogMsgHandle(SetMsg), new object[] { type, uid, msg });
            }
            else
            {
                ListViewItem lvi = new ListViewItem(type);
                lvi.SubItems.Add(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                lvi.SubItems.Add(uid.ToString());
                lvi.SubItems.Add(msg);
                lsvLog.Items.Insert(0, lvi);

                if (type.ToLower() == "info")
                    log.Info(msg);
                else if (type.ToLower() == "error")
                    log.Error(msg);
            }
        }

        private void timer_hide_Tick(object sender, EventArgs e)
        {
            this.Hide();
            timer_hide.Stop();
        }

        #region Close Event
        private void MainFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.Visible)
            {
                e.Cancel = true;
                this.Hide();
            }
            else
            {
                ExitWindows();
            }
        }

        private void ExitWindows()
        {
            try
            {
                if (m_System != null)
                    m_System.Dispose();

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

                if (m_socketCheckThread != null)
                    m_socketCheckThread.Abort();


                if (SystemConfig.isSvrConnected)
                    SocketManager.Client.Close();
                if (SystemConfig.isUDBSvrConnected)
                {
                    SocketManager.UDBClient.dbDisconnect();
                    SocketManager.UDBClient.svrDisconnect();
                }
                if (m_checkUDB.IsConnected)
                {
                    m_checkUDB.dbDisconnect();
                    m_checkUDB.svrDisconnect();
                }


            }
            catch (Exception ex) { log.Error(ex.Message); }
        }

        private void ClientLogOff()
        {
            SocketFunction sockFunc = new SocketFunction();
            sockFunc.SendClientLogOff();


            m_dbFunc.DBSaveClientLog(SystemConfig.LogonInfo.uid, 2, 1, Global.LocalIpAddress); // 해지 로그 남김

        }
        #endregion













    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using unis.common;
using unis.common.converter;
using unis.datamodel;
using unis.socket;
using unis.socket.client;
using VideoOS.Platform;
using XProtect_AccesControl.Reference;

namespace XProtect_AccesControl.Plugin
{
    public class UnisClient : IDisposable
    {
        private string _address = "127.0.0.1";
        private int _port = 9871;
        private string _adminUser;
        private string _adminPassword;
        //private IWebService _client;
        //private ChannelFactory<IWebService> _factory;
        private volatile bool _isConnected = false;
        private volatile bool _isStopped = false;
        private Thread _eventPollingThread;
        private AccessControlSystem _system;
        private const int MESSAGE_BUFFER_SIZE = 500000000;

        private bool m_checkThread = true;
        private UDBClient m_checkUDB;

        public class DoorStatusChangedEventArgs : EventArgs
        {
            public DoorStatusEvent StatusEvent;
        }

        public class DoorControllerEventArgs : EventArgs
        {
            public DoorControllerEvent ControllerEvent;
        }

        public class UserChangedEventArgs : EventArgs
        {
            public UserChangedEvent UserEvent;
        }

        public event EventHandler<EventArgs> Disconnected;
        public event EventHandler<EventArgs> Reconnected;
        public event EventHandler<DoorControllerEventArgs> DoorControllerEvent;
        public event EventHandler<DoorStatusChangedEventArgs> DoorStatusChangedEvent;
        public event EventHandler<UserChangedEventArgs> UserChangedEvent;

        public UnisClient(AccessControlSystem system, string address, int port)
        {
            _system = system;
            _address = address;
            _port = port;
            //_factory = new ChannelFactory<IWebService>(CreateWSHttpBindingPlain(), new EndpointAddress(new Uri("http://" + _address + ":" + _port.ToString(CultureInfo.InvariantCulture) + "/DemoACServerApplication/WebService/")));

            // 시스템 파일 로드 -first perform
            GetProcessConfig();
            // 구성 정보 가져오기            
            GetLocalConfig();
            // 마스터 권한 부여
            SetMasterInfomation();

            //if (SystemConfig.ServerConfig == null)
            //    SystemConfig.ServerConfig = new ServerConfig();
            //SystemConfig.ServerConfig.tidCipher = 8;
            //if (SystemConfig.ServerConfig.Gerneral == null)
            //    SystemConfig.ServerConfig.Gerneral = new ServerGeneralConfig();
            //SystemConfig.ServerConfig.Gerneral.encryptedUserinfo = 0;

            //GetEventDescriptors();
        }

        #region Get OS System Config
        /// <summary>
        /// 현재 운영체제 시스템 정보 가져오기
        /// </summary>
        private void GetProcessConfig()
        {
            //Global.StartupPath = Application.StartupPath;
            Global.StartupPath = Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments);

            Global.LocalIpAddress = Common.GetipAddress();
            //Global.StartupTime = DateTime.Now;

            Global.Version = string.Format("Virdi-ACM v{0}", System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString());

        }
        #endregion

        #region Get Local Config
        /// <summary>
        /// 클라이언트 정보 가져오기
        /// </summary>
        private void GetLocalConfig()
        {
            SystemConfig.RemoteConfig = new RManager();

            // 기본 정보
            if (SystemConfig.RemoteConfig.General == null)
            {
                SystemConfig.RemoteConfig.General = new GeneralConfig();

                //if (Thread.CurrentThread.CurrentCulture.Name == "en-US")
                //    SystemConfig.RemoteConfig.General.Language = 0;
                //else if (Thread.CurrentThread.CurrentCulture.Name == "ko-KR")
                //    SystemConfig.RemoteConfig.General.Language = 1;
                //else if (Thread.CurrentThread.CurrentCulture.Name == "ja-jp")
                //    SystemConfig.RemoteConfig.General.Language = 2;
                //else
                SystemConfig.RemoteConfig.General.Language = 0;

                SystemConfig.RemoteConfig.General.MonitorLstMaxCnt = 5000;
                SystemConfig.RemoteConfig.General.SearchLstMaxCnt = 100000;
                SystemConfig.RemoteConfig.General.TerminalMonitor = true;
                SystemConfig.RemoteConfig.General.ClientMonitor = true;
                SystemConfig.RemoteConfig.General.DoorRemoteCtrol = 0;
                SystemConfig.RemoteConfig.General.LogLevel = null; // "Info";

                SystemConfig.RemoteConfig.General.AutoUpdate = 0;
                SystemConfig.RemoteConfig.General.FontName = "Tahoma";
                SystemConfig.RemoteConfig.General.FontSize = 9;
                SystemConfig.RemoteConfig.General.FontColor = "Black";
                SystemConfig.RemoteConfig.General.FontBold = false;
            }

            // 연결 정보
            if (SystemConfig.RemoteConfig.Connection == null)
            {
                SystemConfig.RemoteConfig.Connection = new ConnectionConfig();
                SystemConfig.RemoteConfig.Connection.UDBServerIP = _address; //"127.0.0.1";
                SystemConfig.RemoteConfig.Connection.UDBServerPort = 9872;
                SystemConfig.RemoteConfig.Connection.UNIS_ServerIP = _address; // "127.0.0.1";
                SystemConfig.RemoteConfig.Connection.UNIS_ServerPort = 9871;

                SystemConfig.RemoteConfig.Connection.UdbAccount = new UDBAccount();
                SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName = "UNIS";
                SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId = "unisuser";
                SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd = "unisamho";
            }
        }
        #endregion

        #region Get Configuration Values set in the Database
        private void GetServerConfig()
        {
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

            DBFunction dbFunction = new DBFunction();
            SystemConfig.ServerConfig = dbFunction.GetServerConfig();
            SystemConfig.PwdConfig = dbFunction.GetPasswordConfig();
            SystemConfig.ServerConfig.NecessityField = dbFunction.GetNecessityField();

            if (SystemConfig.bUnisWork)
                SystemConfig.ServerConfig.TNA = dbFunction.GetWorkConfig();

        }
        #endregion

        public bool Connect()
        {
            //if (EnvironmentManager.Instance != null)
            //    EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "Server Connect");

            if (/*SocketManager.Client != null && SocketManager.UDBClient != null &&*/ SystemConfig.isUDBSvrConnected && SystemConfig.isSvrConnected)
                return true;


            //IWebService client = _factory.CreateChannel();
            // UDB 연결            
            SystemConfig.isUDBSvrConnected = ConnectUDB();
            // 서버 연결            
            SystemConfig.isSvrConnected = ConnectServer();

            if (SystemConfig.isUDBSvrConnected && SystemConfig.isSvrConnected)
            {
                // 시스템 데이터베이스 로드
                GetServerConfig();

                //_client = client;
                // Start event polling
                if (_eventPollingThread != null) _eventPollingThread.Abort();

                _eventPollingThread = new Thread(this.EventPollingThreadFunction);
                _eventPollingThread.Name = "XProtectAccessControlPlugin.EventPollingThreadFunction";
                _eventPollingThread.IsBackground = true;
                _eventPollingThread.Start();
                _isConnected = true;


                DBFunction dbFunction = new DBFunction();
                SystemConfig.TerminalInfo = dbFunction.GetTerminals();
                SystemConfig.UserInfo = dbFunction.GetUsers();

                return true;
            }
            else
            {
                if (EnvironmentManager.Instance != null)
                    EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "UNIS_Server connection failed!");
                return false;
            }
        }

        #region Connect UDB Server
        private bool ConnectUDB()
        {
            try
            {
                string Version = "";

                string strOdbcName = SystemConfig.RemoteConfig.Connection.UdbAccount == null ? "UNIS" : SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName;
                string strUserID = SystemConfig.RemoteConfig.Connection.UdbAccount == null ? "unisuser" : SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId;
                string strPwd = SystemConfig.RemoteConfig.Connection.UdbAccount == null ? "unisamho" : SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd;

                if (SocketManager.UDBClient != null)
                {
                    SocketManager.UDBClient.dbDisconnect();
                    SocketManager.UDBClient.svrDisconnect();
                    SocketManager.UDBClient.Close();
                }
                SocketManager.UDBClient = new UDBClient("Main");
                byte retVal = SocketManager.UDBClient.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    Global.UDBVersion = Version;
                    //log.Info(string.Format("Main UDB Version : {0}", Version));

                    if (EnvironmentManager.Instance != null)
                        EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("Main UDB Version {0}", Version));


                    string dest = "";
                    if (SocketManager.UDBClient.dbGetsource(strOdbcName, strUserID, strPwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        //log.Error("[C:UDB] Fail to get UNIS_Database Source.");
                        if (EnvironmentManager.Instance != null)
                            EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "[C:UDB] Fail to get UNIS_Database Source.");
                        SocketManager.UDBClient.svrDisconnect();
                        return false;
                    }
                    if (SocketManager.UDBClient.dbConnect(strOdbcName, strUserID, strPwd) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        //log.Error("[C:UDB] Fail to connect UNIS_Database");
                        if (EnvironmentManager.Instance != null)
                            EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "[C:UDB] Fail to connect UNIS_Database");
                        SocketManager.UDBClient.svrDisconnect();
                        return false;
                    }
                }
                else
                {
                    //log.Error("[C:UDB] Fail to connect UDB_Server!");
                    if (EnvironmentManager.Instance != null)
                        EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "[C:UDB] Fail to connect UDB_Server!");
                    return false;
                }

                // check udb
                if (m_checkUDB != null)
                {
                    m_checkUDB.dbDisconnect();
                    m_checkUDB.svrDisconnect();
                    m_checkUDB.Close();
                }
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
                //log.Error(Common.ExtractExceptionMsg(ex));
                if (EnvironmentManager.Instance != null)
                    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, ex.ToString());
                return false;
            }

            //log.Info("UDB_Server connection!");
            if (EnvironmentManager.Instance != null)
                EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "UDB_Server connection!");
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
                    //MessageBox.Show("Server connection failed!", "Warning");
                    if (EnvironmentManager.Instance != null)
                        EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "Server connection failed!");
                    return false;
                }

                // 서버 연결 체크
                //m_checkServerThread = new Thread(new ThreadStart(CheckServer));
                //m_checkServerThread.Start();
            }
            catch (Exception ex)
            {
                //log.Error(Common.ExtractExceptionMsg(ex));
                if (EnvironmentManager.Instance != null)
                    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, ex.ToString());
                return false;
            }

            //log.Info("UNIS_Server connection!");
            if (EnvironmentManager.Instance != null)
                EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "UNIS_Server connection!");
            return true;
        }

        #endregion

        #region User Login
        public bool Logon(string adminUser, string adminPassword)
        {
            //if (EnvironmentManager.Instance != null)
            //    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("Try Logon. user:{0}, pwd:{1}", adminUser, adminPassword));

            _adminUser = adminUser;
            _adminPassword = adminPassword;

            DBFunction dbFunc = new DBFunction();

            if (adminUser.ToUpper() == "admin".ToUpper()) // 마스터 로그인
            {
                if (adminPassword.ToUpper() == unis.datamodel.SystemConfig.ServerConfig.MasterPwd.ToUpper())
                {
                    SystemConfig.LogonInfo.uid = 0; // 마스타로 로그온 한상태로 진행         
                    SystemConfig.LogonInfo.sName = "Milestone Master";

                    dbFunc.DBSaveClientLog(0, 1, 1, Global.LocalIpAddress);

                    return true;
                }
                else
                {
                    if (EnvironmentManager.Instance != null)
                        EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "The master password is incorrect.");
                    return false;
                }
            }
            else // 관리자 로그인
            {
                if (Common.IsNumeric(adminUser))
                {
                    if (EnvironmentManager.Instance != null)
                        EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("fail logon id. user:{0}", adminUser));
                    return false;
                }

                bool bIsValid = false;

                byte[] userName = new byte[SIZE.USER_NAME + 1]; byte[] l_userName = new byte[4];
                byte[] userPwd = new byte[65]; byte[] l_userPwd = new byte[4];
                byte[] m_szMustChangePwd = new byte[2];
                byte[] modifyPasswdDate = new byte[15]; byte[] l_modifyPasswdDate = new byte[4];
                byte[] authCode = new byte[SIZE.CODE4 + 1]; byte[] l_authCode = new byte[4];
                byte[] d_nLogonLocked = new byte[4];

                byte[] len = new byte[4];

                string strQuery = string.Format("Where a.L_Id = {0} and a.L_Type = 0 and a.L_id = b.L_UID and b.C_Authority = c.C_code", adminUser);

                byte retVal = SocketManager.UDBClient.dbRecordRead("tUser a, tEmploye b, cAuthority c", 6, strQuery,
                    "a.C_Name", UDBClient.DefColType.COL_VCHAR, userName, userName.Length, l_userName,
                    "a.C_RemotePW", UDBClient.DefColType.COL_VCHAR, userPwd, userPwd.Length, l_userPwd,
                    "a.L_LogonLocked", UDBClient.DefColType.COL_LONG, d_nLogonLocked, d_nLogonLocked.Length, len,
                    "a.C_MustChgPwd", UDBClient.DefColType.COL_CHAR, m_szMustChangePwd, m_szMustChangePwd.Length, len,
                    "a.C_UdatePassword", UDBClient.DefColType.COL_CHAR, modifyPasswdDate, modifyPasswdDate.Length, len,
                    "b.C_Authority", UDBClient.DefColType.COL_CHAR, authCode, authCode.Length, l_authCode
                    );

                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    string strName = Common.GetString(userName, 0, (int)BitConverter.ToInt32(l_userName, 0));
                    string strRemotePwd = Common.GetString(userPwd, 0, BitConverter.ToInt32(l_userPwd, 0));

                    if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                    {
                        // 이름
                        byte[] tmpArr = new byte[65];
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strName);
                        strName = Common.GetString(tmpArr);
                        strName = strName.Replace("\0", "");
                        // 원격 비밀번호
                        Array.Clear(tmpArr, 0, tmpArr.Length);
                        unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strRemotePwd);
                        strRemotePwd = Common.GetString(tmpArr);
                        strRemotePwd = strRemotePwd.Replace("\0", "");
                    }

                    SystemConfig.LogonInfo.sName = strName;

                    if (Common.GetString(authCode, 0, BitConverter.ToInt32(l_authCode, 0)).Equals(Global.NONE_DEFINED)) // 일반 사용자
                    {
                        if (EnvironmentManager.Instance != null)
                            EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("It is a regular user. user:{0}", adminUser));
                        return false;
                    }
                    else // 관리자 ==> 비밀번호 체크
                    {
                        if (Convert.ToBoolean(BitConverter.ToInt32(d_nLogonLocked, 0)))
                        {
                            if (EnvironmentManager.Instance != null)
                                EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("locked account. user:{0}", adminUser));
                            return false;
                        }

                        if (true)
                        {
                            if (SystemConfig.PwdConfig.szUpperLowerSame.Equals("Y"))
                            {
                                if (adminPassword.ToUpper() == strRemotePwd.ToUpper())
                                    bIsValid = true;
                                else
                                    bIsValid = false;
                            }
                            else
                            {
                                if (adminPassword == strRemotePwd)
                                    bIsValid = true;
                                else
                                    bIsValid = false;
                            }
                        }
                        else
                            bIsValid = true;

                        if (bIsValid)
                        {
                            string sPwd = Common.GetString(userPwd, 0, (int)BitConverter.ToInt32(l_userPwd, 0));
                            sPwd = sPwd.TrimEnd();
                            if (sPwd.Equals(""))
                            {
                                if (EnvironmentManager.Instance != null)
                                    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("empty password. user:{0}", adminUser));
                                return false;
                            }

                            if (SystemConfig.PwdConfig.nDayLimit > 0 && RestChangePasswdDay(Common.GetString(modifyPasswdDate, 0, (int)BitConverter.ToInt32(l_userPwd, 0))) < 0)
                            {
                                SystemConfig.LogonInfo.bChangePasswd = true;
                            }
                            else
                            {
                                SystemConfig.LogonInfo.bChangePasswd = (m_szMustChangePwd[0] == 'Y' ? true : false);
                            }

                            if (IsFirstLogon(adminUser) && SystemConfig.PwdConfig.szFirstChgPW == "Y")
                                SystemConfig.LogonInfo.bChangePasswd = true;


                            int nUID = Convert.ToInt32(adminUser);
                            dbFunc.DBSaveClientLog(nUID, 1, 1, Global.LocalIpAddress);
                            return true;
                        }
                        else
                        {
                            if (EnvironmentManager.Instance != null)
                                EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("fail logon pwd. user:{0}", adminUser));
                            return false;
                        }
                    }
                }
                else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
                {
                    if (EnvironmentManager.Instance != null)
                        EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("fail logon id. user:{0}", adminUser));
                    return false;
                }
                else
                {
                    if (EnvironmentManager.Instance != null)
                        EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "[R:tUser, cAuthority] Fail to get Authority");
                    return false;
                }
            }

            return true;
        }

        private int RestChangePasswdDay(string lastUDate)
        {
            if (lastUDate.Length != 14) return 0;

            DateTime dtLastUDate = Convert.ToDateTime(lastUDate);
            TimeSpan tsDiffDate = DateTime.Now - dtLastUDate;

            return SystemConfig.PwdConfig.nDayLimit - tsDiffDate.Hours;

        }

        private bool IsFirstLogon(string id)
        {
            byte[] uid = new byte[4];
            byte[] len = new byte[4];
            string strQuery = string.Format("WHERE L_UID ={0} and C_LogonSuccess='S'", id);

            byte retVal = SocketManager.UDBClient.dbRecordRead("tLogonHistory", 1, strQuery,
                      "L_UID", UDBClient.DefColType.COL_LONG, uid, uid.Length, len
                      );
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                return false;
            }
            return true;
        }

        private void SetMasterInfomation()
        {
            if (SystemConfig.LogonInfo == null)
                SystemConfig.LogonInfo = new LogonInfo();

            if (SystemConfig.LogonInfo.uid != 0) return;
            // 마스타에 관한 정보 셋팅
            if (SystemConfig.LogonInfo.masterType == 1)
                SystemConfig.LogonInfo.sName = "Global Master";
            else
                SystemConfig.LogonInfo.sName = MultiLanguage.GetText(MultiLanUnique.TDS_MASTER_ADMIN);
            SystemConfig.LogonInfo.cOffice = Global.NONE_DEFINED;
            SystemConfig.LogonInfo.cPost = Global.NONE_DEFINED;
            // 권한에 따른 셋팅 ==> 모두 셋팅, 범위는 전체
            SystemConfig.LogonInfo.auth = new AuthorityItem();
            SystemConfig.LogonInfo.auth.mgrScope = 2; // 0:부서, 1:사업장, 2:전체
            // 모니터링
            SystemConfig.LogonInfo.auth.MonitorMgr = true;
            SystemConfig.LogonInfo.auth.Monitor_client = true;
            SystemConfig.LogonInfo.auth.Monitor_terminal = true;
            SystemConfig.LogonInfo.auth.Monitor_authLog = true;
            SystemConfig.LogonInfo.auth.Monitor_event = true;
            // 단말기
            SystemConfig.LogonInfo.auth.TerminalMgr = true;
            SystemConfig.LogonInfo.auth.Terminal_add = true;
            SystemConfig.LogonInfo.auth.Terminal_mod = true;
            SystemConfig.LogonInfo.auth.Terminal_del = true;
            SystemConfig.LogonInfo.auth.Terminal_upgrade = true;
            SystemConfig.LogonInfo.auth.Terminal_option = true;
            SystemConfig.LogonInfo.auth.Terminal_admin = true;
            SystemConfig.LogonInfo.auth.Terminal_sendfile = true;
            // 사원
            SystemConfig.LogonInfo.auth.EmployeeMgr = true;
            SystemConfig.LogonInfo.auth.Emp_add = true;
            SystemConfig.LogonInfo.auth.Emp_mod = true;
            SystemConfig.LogonInfo.auth.Emp_del = true;
            SystemConfig.LogonInfo.auth.Emp_send = true;
            SystemConfig.LogonInfo.auth.Emp_terminalMgm = true;
            SystemConfig.LogonInfo.auth.Emp_regAdmin = true;
            // 방문객
            SystemConfig.LogonInfo.auth.VisitorMgr = true;
            SystemConfig.LogonInfo.auth.Visitor_add = true;
            SystemConfig.LogonInfo.auth.Visitor_mod = true;
            SystemConfig.LogonInfo.auth.Visitor_del = true;
            // 블랙리스트
            SystemConfig.LogonInfo.auth.BlacklistMgr = true;
            SystemConfig.LogonInfo.auth.Blacklist_change = true;
            SystemConfig.LogonInfo.auth.Blacklist_release = true;
            SystemConfig.LogonInfo.auth.Blacklist_del = true;
            SystemConfig.LogonInfo.auth.Blacklist_mod = true;
            // 출입통제 관리
            SystemConfig.LogonInfo.auth.AccessMgr = true;
            SystemConfig.LogonInfo.auth.Access_set = true;
            // 위치형상화
            SystemConfig.LogonInfo.auth.MapMgr = true;
            SystemConfig.LogonInfo.auth.Map_set = true;
            // 근태
            SystemConfig.LogonInfo.auth.TNAMgr = true;
            SystemConfig.LogonInfo.auth.Tna_set = true;
            SystemConfig.LogonInfo.auth.Tna_special = true;
            SystemConfig.LogonInfo.auth.Tna_work = true;
            SystemConfig.LogonInfo.auth.Tna_outWorkState = true;
            SystemConfig.LogonInfo.auth.Tna_outExceptRecord = true;
            SystemConfig.LogonInfo.auth.Tna_summary = true;
            SystemConfig.LogonInfo.auth.Tna_sendResult = true;
            SystemConfig.LogonInfo.auth.Tna_delData = true;
            // 식수 
            SystemConfig.LogonInfo.auth.MealMgr = true;
            SystemConfig.LogonInfo.auth.Meal_outRecord = true;
            SystemConfig.LogonInfo.auth.Meal_delData = true;
            SystemConfig.LogonInfo.auth.Meal_outDept = true;
            SystemConfig.LogonInfo.auth.Meal_outPerson = true;
            SystemConfig.LogonInfo.auth.Meal_set = true;
            // 로그
            SystemConfig.LogonInfo.auth.LogMgr = true;
            SystemConfig.LogonInfo.auth.Log_outRecord = true;
            SystemConfig.LogonInfo.auth.Log_delRecord = true;
            SystemConfig.LogonInfo.auth.DataBackup = true;
            // 설정
            SystemConfig.LogonInfo.auth.SetMgr = true;
            SystemConfig.LogonInfo.auth.Set_local = true;
            SystemConfig.LogonInfo.auth.Set_server = true;
            SystemConfig.LogonInfo.auth.Set_pwd = true;
            SystemConfig.LogonInfo.auth.Set_mail = true;
            SystemConfig.LogonInfo.auth.Set_work = true;
            SystemConfig.LogonInfo.auth.Set_etc = true;
            // 기타            
            SystemConfig.LogonInfo.auth.RegInfo = true;
        }

        #endregion

        private void EventPollingThreadFunction()
        {
            SocketFunction socFunction = new SocketFunction();

            while (m_checkThread)
            {
                // UDB 서버 확인               
                if (!SocketManager.UDBClient.IsProcessing)
                {
                    if (m_checkUDB.IsConnected && SystemConfig.isUDBSvrConnected)
                    {//연결 되었다면 
                        byte retVal = m_checkUDB.dbTestFun();
                        SystemConfig.isUDBSvrConnected = retVal == (byte)unis.socket.client.UDBClient.DefRsp.RSP_OK ? true : false;
                    }
                    else
                    {//연결되지 않았다면   
                        //log.Info("Retry Connect UDBServer...");
                        if (EnvironmentManager.Instance != null)
                            EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "Retry Connect UDBServer...");
                        SystemConfig.isUDBSvrConnected = ConnectUDB();
                    }
                }


                // 인증 서버 확인

                if ((SocketManager.Client != null && SocketManager.Client.IsConnected) && SystemConfig.isSvrConnected)
                {//연결 되었다면
                    socFunction.ClientTestCommand();
                }
                else
                {//연결되지 않았다면                   
                    FireDisconnectedEvent();

                    //log.Info("Retry Connect Server...");
                    if (EnvironmentManager.Instance != null)
                        EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "Retry Connect UNIS_Server...");

                    SystemConfig.isSvrConnected = ConnectServer();
                    if (SystemConfig.isSvrConnected)
                    {
                        FireReconnectedEvent();
                    }
                }

                //Thread.Sleep(10000);
                Thread.Sleep(_system.Managers.ConfigurationManager.EventPollingPeriodMs);
            }

        }

        private void FireDisconnectedEvent()
        {
            EventHandler<EventArgs> handler = Disconnected;
            if (handler != null)
                handler(this, new EventArgs());
        }

        private void FireReconnectedEvent()
        {
            EventHandler<EventArgs> handler = Reconnected;
            if (handler != null)
                handler(this, new EventArgs());
        }

        private void FireDoorStatusChangedEvent(DoorStatusEvent evt)
        {
            EventHandler<DoorStatusChangedEventArgs> handler = DoorStatusChangedEvent;
            if (handler != null)
                handler(this, new DoorStatusChangedEventArgs { StatusEvent = evt });
        }

        private void FireDoorControllerEvent(DoorControllerEvent evt)
        {
            EventHandler<DoorControllerEventArgs> handler = DoorControllerEvent;
            if (handler != null)
                handler(this, new DoorControllerEventArgs { ControllerEvent = evt });
        }

        private void FireUserChangedEvent(UserChangedEvent evt)
        {
            EventHandler<UserChangedEventArgs> handler = UserChangedEvent;
            if (handler != null)
                handler(this, new UserChangedEventArgs { UserEvent = evt });
        }

        public EventDescriptor[] GetEventDescriptors()
        {
            //if (EnvironmentManager.Instance != null)
            //    EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format(""));

            //return _client.GetEventDescriptors();

            List<EventDescriptor> list = new List<EventDescriptor>();

            EventDescriptor item = new EventDescriptor();
            item.EventId = "AuthenticationSuccess";
            item.EventName = "Authentication success";
            item.SourceType = "Door"; //"AccessPoint";// "Door";
            list.Add(item);

            item = new EventDescriptor();
            item.EventId = "AuthenticationFailure";
            item.EventName = "Authentication failure";
            item.SourceType = "Door";
            list.Add(item);

            item = new EventDescriptor();
            item.EventId = "NoPermission";
            item.EventName = "No Permission";
            item.SourceType = "Door";
            list.Add(item);

            item = new EventDescriptor();
            item.EventId = "InvalidUser";
            item.EventName = "Invalid User";
            item.SourceType = "Door";
            list.Add(item);




            //item = new EventDescriptor();
            //item.EventId = "TerminalDisconnected";
            //item.EventName = "Terminal Disconnected";
            //item.SourceType = "AccessPoint";//"Door";
            //list.Add(item);

            //item = new EventDescriptor();
            //item.EventId = "TerminalConnected";
            //item.EventName = "Terminal Connected";
            //item.SourceType = "AccessPoint";//"Door";
            //list.Add(item);

            // item = new EventDescriptor();
            //item.EventId = "TerminalLocked";
            //item.EventName = "Terminal Locked";
            //item.SourceType = "AccessPoint";//"Door";
            //list.Add(item);

            //  item = new EventDescriptor();
            //item.EventId = "TerminalUnlocked";
            //item.EventName = "Terminal Unlocked";
            //item.SourceType = "AccessPoint";//"Door";
            //list.Add(item);

            //              item = new EventDescriptor();
            //item.EventId = "TerminalTamper";
            //item.EventName = "Terminal Tamper";
            //item.SourceType = "AccessPoint";//"Door";
            //list.Add(item);

            //    item = new EventDescriptor();
            //item.EventId = "TerminalAttached";
            //item.EventName = "Terminal Attached";
            //item.SourceType = "AccessPoint";//"Door";
            //list.Add(item);

            //item = new EventDescriptor();
            //item.EventId = "TerminalLockdowned";
            //item.EventName = "Terminal Lockdowned";
            //item.SourceType = "AccessPoint";//"Door";
            //list.Add(item);

            //  item = new EventDescriptor();
            //item.EventId = "DoorOpen";
            //item.EventName = "Door Open";
            //item.SourceType = "AccessPoint";//"Door";
            //list.Add(item);

            // item = new EventDescriptor();
            //item.EventId = "DoorClose";
            //item.EventName = "Door Close";
            //item.SourceType = "AccessPoint";//"Door";
            //list.Add(item);

            // item = new EventDescriptor();
            //item.EventId = "DoorUnlock";
            //item.EventName = "Door Unlock";
            //item.SourceType = "AccessPoint";//"Door";
            //list.Add(item);

            //  item = new EventDescriptor();
            //item.EventId = "DoorLocked";
            //item.EventName = "Door Locked";
            //item.SourceType = "AccessPoint";//"Door";
            //list.Add(item);

            //item = new EventDescriptor();
            //item.EventId = "DoorForced";
            //item.EventName = "Door Forced";
            //item.SourceType = "AccessPoint";//"Door";
            //list.Add(item);

            //item = new EventDescriptor();
            //item.EventId = "Door Not Closed";
            //item.EventName = "Door Not Closed";
            //item.SourceType = "AccessPoint";//"Door";
            //list.Add(item);

            //item = new EventDescriptor();
            //item.EventId = "LockRestored";
            //item.EventName = "Lock Restored";
            //item.SourceType = "AccessPoint";//"Door";
            //list.Add(item);



            //Lock Error
            //Not Monitoring
            //Remote Door Open
            //Remote Door Unlock
            //Remote Door Lock
            //Fire Sensor Start
            //Fire Sensor End
            //Panic Sensor Start
            //Panic Sensor End
            //Crisis Sensor Start
            //Crisis Sensor End
            //External Sensor 1 Start
            //External Sensor 1 End
            //External Sensor 2 Start
            //External Sensor 2 End
            //External Sensor 3 Start
            //External Sensor 3 End
            //External Sensor 4 Start
            //External Sensor 4 End



            //string strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL11); 
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL12);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL13);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL14);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL15);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL16);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL17);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL21);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL22);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL23);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL24);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL25);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL26);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL27);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL28);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL29);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL31);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL32);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL33);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDS_ARM);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDS_DISARM); 
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_ATTEMPT); 
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL41);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL42); 
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL43); 
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL44); 
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL45);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL46);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDS_DURESS); 
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL49);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL51);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL52);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL53);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL54);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL55);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL56);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL57);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL58);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDS_COUNTER_ERROR);
            //strDetail = MultiLanguage.GetText(MultiLanUnique.TDS_COUNTER_RECOVERY);




            //byte[] d_date = new byte[SIZE.DATEONLY + 1]; byte[] l_date = new byte[4];
            //byte[] d_time = new byte[SIZE.TIMEONLY + 1]; byte[] l_time = new byte[4];
            //byte[] d_tid = new byte[4]; byte[] l_tid = new byte[4];
            //byte[] d_uid = new byte[4]; byte[] l_uid = new byte[4];
            //byte[] d_name = new byte[256 + 1]; byte[] l_name = new byte[4];
            //byte[] d_unique = new byte[256 + 1]; byte[] l_unique = new byte[4];
            //byte[] d_card = new byte[40]; byte[] l_card = new byte[4];
            //byte[] d_user = new byte[4]; byte[] l_user = new byte[4];
            //byte[] d_mode = new byte[4]; byte[] l_mode = new byte[4];
            //byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
            //byte[] d_result = new byte[4]; byte[] l_result = new byte[4];
            //byte[] d_ispicture = new byte[4]; byte[] l_ispicture = new byte[4];
            //byte[] d_Etc = new byte[4]; byte[] l_Etc = new byte[4];
            //byte[] d_web = new byte[5]; byte[] l_web = new byte[4];
            //byte[] d_remark = new byte[256]; byte[] l_remark = new byte[4];
            //byte[] d_property = new byte[SIZE.LOG_PROPERTY + 1]; byte[] l_property = new byte[4];
            //byte[] d_device = new byte[4]; byte[] l_device = new byte[4];
            //byte[] d_jobCode = new byte[4]; byte[] l_jobCode = new byte[4];
            //byte[] d_office = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_office = new byte[4];

            //string strQuery = " order by C_Date desc, C_Time desc";

            //byte retVal = SocketManager.UDBClient.dbFetchRead(DBTable.tEnter, 17, strQuery,
            //"distinct tEnter.C_Date", UDBClient.DefColType.COL_CHAR, d_date, d_date.Length, l_date,
            //"C_Time", UDBClient.DefColType.COL_CHAR, d_time, d_time.Length, l_time,
            //"L_TID", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid,
            //"L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid,
            //"C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
            //"C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
            //"C_Card", UDBClient.DefColType.COL_VCHAR, d_card, d_card.Length, l_card,
            //"L_UserType", UDBClient.DefColType.COL_LONG, d_user, d_user.Length, l_user,
            //"L_Mode", UDBClient.DefColType.COL_LONG, d_mode, d_mode.Length, l_mode,
            //"L_MatchingType", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
            //"L_Result", UDBClient.DefColType.COL_LONG, d_result, d_result.Length, l_result,
            //"C_Property", UDBClient.DefColType.COL_VCHAR, d_property, d_property.Length, l_property,
            //"L_JobCode", UDBClient.DefColType.COL_LONG, d_jobCode, d_jobCode.Length, l_jobCode,
            //"L_IsPicture", UDBClient.DefColType.COL_LONG, d_ispicture, d_ispicture.Length, l_ispicture,
            //"L_Etc", UDBClient.DefColType.COL_LONG, d_Etc, d_Etc.Length, l_Etc,
            //"L_Device", UDBClient.DefColType.COL_LONG, d_device, d_device.Length, l_device,
            //"C_Office", UDBClient.DefColType.COL_CHAR, d_office, d_office.Length, l_office
            //);
            //while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    retVal = SocketManager.UDBClient.dbFetchGet();
            //    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //    {
            //        string strDate = Common.GetString(d_date, 0, BitConverter.ToInt32(l_date, 0));
            //        string strTime = Common.GetString(d_time, 0, BitConverter.ToInt32(l_time, 0));
            //        int nTid = BitConverter.ToInt32(d_tid, 0);
            //        int nUid = BitConverter.ToInt32(d_uid, 0);
            //        string strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
            //        string strUnique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
            //        string strCard = Common.GetString(d_card, 0, BitConverter.ToInt32(l_card, 0));
            //        int nUserType = BitConverter.ToInt32(d_user, 0);
            //        int nMode = BitConverter.ToInt32(d_mode, 0);
            //        int nMatchingType = BitConverter.ToInt32(d_type, 0);
            //        int nResult = BitConverter.ToInt32(d_result, 0);
            //        string strProperty = Common.GetString(d_property, 0, BitConverter.ToInt32(l_property, 0));
            //        int nJobCode = BitConverter.ToInt32(d_jobCode, 0);
            //        int nIsPicture = BitConverter.ToInt32(d_ispicture, 0);
            //        int nEtc = BitConverter.ToInt32(d_Etc, 0);
            //        int nDevice = BitConverter.ToInt32(d_device, 0);
            //        string strOffice = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));

            //        EventDescriptor item = new EventDescriptor();
            //        //item.EventId = Guid.NewGuid();
            //        item.EventId = string.Format("{0} {1} TID:{2} UID:{3} Result:{4}", strDate.Insert(6, "-").Insert(4, "-"), strTime.Insert(4, ":").Insert(2, ":"), nTid, nUid, nResult);
            //        //item.EventName = string.Format("{0} {1} TID:{2} UID:{3} Result:{4}", strDate.Insert(6, "-").Insert(4, "-"), strTime.Insert(4, ":").Insert(2, ":"), nTid, nUid, nResult);
            //        if (nResult == 0)
            //            item.EventName = "Access granted";
            //        else
            //            item.EventName = "Access denied";

            //        item.SourceType = "Door";
            //        list.Add(item);
            //    }
            //}

            //SocketManager.UDBClient.dbFetchEnd();

            return list.ToArray();
        }

        public DoorDescriptor[] GetDoorDescriptors()
        {
            //if (EnvironmentManager.Instance != null)
            //    EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format(""));

            //return _client.GetDoorDescriptors();
            List<DoorDescriptor> list = new List<DoorDescriptor>();

            DBFunction dbFunc = new DBFunction();
            Terminals terminals = dbFunc.GetTerminals();
            foreach (Terminal terminal in terminals.GetTerminals())
            {
                DoorDescriptor item = new DoorDescriptor();
                //item.DoorId = Guid.NewGuid(); //Util.IntToGuid(terminal.ID);
                item.DoorId = terminal.ID;
                item.DoorName = terminal.Name;

                //int nState = terminal.Status;
                //Terminal_status_2 ts2 = new Terminal_status_2();
                //ts2.nTS = (uint)nState;
                //Terminal_state ts = ts2.GetTerminalStatus();

                list.Add(item);
            }
            return list.ToArray();
        }

        public DoorStatus GetDoorStatus(/*System.Guid*/int doorId)
        {
            //if (EnvironmentManager.Instance != null)
            //    EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("doorId: {0}", doorId));

            //return _client.GetDoorStatus(doorId);

            //DoorStatus status = new DoorStatus();
            //int nDoorID = Util.GuidToInt(doorId);
            int nDoorID = doorId;
            DBFunction dbFunc = new DBFunction();
            Terminal terminal = dbFunc.GetTerminal(nDoorID);
            if (terminal == null)
                return new DoorStatus();

            //EnvironmentManager.Instance.Log(true, "Virdi-ACM", string.Format("GetDoorStatus terminal id:{0}", terminal.ID));
            DoorStatus ds = new DoorStatus();
            //ds.DoorId = Guid.NewGuid(); //Util.IntToGuid(terminal.ID);
            ds.DoorId = terminal.ID;
            //ds.IsOpen = terminal.Status == 1 ? true : false;
            //ds.IsLocked = terminal.Status == 0 ? true : false;
            ds.ServerConnected = terminal.Status == 1 ? true : false;

            return ds;
        }

        public UserDescriptor GetUserDescriptor(/*System.Guid*/int userId)
        {
            //if (EnvironmentManager.Instance != null)
            //    EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("GetUserDescriptor {0}", userId));

            //return _client.GetUserDescriptor(userId);

            //int nUserID = Util.GuidToInt(userId);
            int nUserID = userId;

            UserDescriptor descriptor = new UserDescriptor();
            descriptor.UserId = userId;

            DBFunction dbFunc = new DBFunction();
            User usr = dbFunc.GetUser(nUserID);
            if (usr != null)
            {
                descriptor.UserName = usr.Name;
                //descriptor.Department = usr.

                UserPicture usrPic = dbFunc.GetUserPictuer(nUserID);
                List<UserCard> usrCards = dbFunc.GetUserCard(nUserID);

                if (usrCards != null)
                    descriptor.CardId = usrCards.Count > 0 ? usrCards[0].CardNum : "";
                if (usrPic != null)
                {// 사진 정보                    
                    if (usrPic != null && usrPic.Picture != null && usrPic.Picture.Length > 0)
                    {
                        byte[] bArrPicture = usrPic.Picture;
                        int i = 0;
                        byte[] bArrLen = new byte[4];
                        for (i = 0; i < 4; i++)
                        {
                            bArrLen[i] = bArrPicture[i + 4];
                        }
                        int nLen = BitConverter.ToInt32(bArrLen, 0);
                        //byte[] bimgArr = new byte[up.Picture.Length - 8];
                        byte[] bimgArr = new byte[nLen];

                        for (i = 0; i < bimgArr.Length; i++)
                        {
                            bimgArr[i] = bArrPicture[i + 8];
                        }
                        if (bimgArr.Length > 0)
                        {
                            //MemoryStream ms = new MemoryStream(bimgArr);
                            //Bitmap nimg = new Bitmap(ms);
                            //picUserPicture.Image = nimg;
                            descriptor.Picture = bimgArr;
                        }
                    }
                }
            }

            return descriptor;
        }

        public UserDescriptor[] SearchUserDescriptor(string searchString)
        {
            //if (EnvironmentManager.Instance != null)
            //    EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("SearchUserDescriptor {0}", searchString));

            //return _client.SearchUserDescriptor(searchString);

            List<UserDescriptor> list = new List<UserDescriptor>();

            DBFunction dbFunc = new DBFunction();
            Users usrs = dbFunc.GetUsers();

            if (usrs == null) return null;

            foreach (User usr in usrs.GetUsers())
            {
                UserDescriptor descriptor = new UserDescriptor();

                UserPicture usrPic = dbFunc.GetUserPictuer(usr.ID);
                List<UserCard> usrCards = dbFunc.GetUserCard(usr.ID);

                //descriptor.UserId = Guid.NewGuid(); // Util.IntToGuid(usr.ID);
                descriptor.UserId = usr.ID;
                descriptor.UserName = string.Format("{0} : {1}", usr.ID, usr.Name);
                if (usrCards != null)
                    descriptor.CardId = usrCards.Count > 0 ? usrCards[0].CardNum : "";
                if (usrPic != null)
                    descriptor.Picture = usrPic != null ? usrPic.Picture : null;

                Employee emp = dbFunc.GetEmployee(usr.ID);
                if (emp.Authority == "****")
                    descriptor.Roles = new string[1] { "General User" };
                else if (emp.Authority == "1000")
                    descriptor.Roles = new string[1] { "Department Admin" };
                else if (emp.Authority == "2000")
                    descriptor.Roles = new string[1] { "Terminal Admin" };
                else if (emp.Authority == "3000")
                    descriptor.Roles = new string[1] { "Branch Admin" };
                else if (emp.Authority == "4000")
                    descriptor.Roles = new string[1] { "All Admin" };

                list.Add(descriptor);
            }

            return list.ToArray();
        }

        public bool OpenDoor(int doorId)
        {
            try
            {
                SendDoorOpenCommand(doorId, SystemConfig.LogonInfo.uid, 0);

                //SocketFunction socFunction = new SocketFunction();
                //socFunction.SendDoorOpenCommand(doorId, SystemConfig.LogonInfo.uid, 0);               

                return true;
            }
            catch (Exception ex)
            {
                if (EnvironmentManager.Instance != null)
                    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("exception:{0}", ex.ToString()));

                return false;
            }
        }

        public bool UnlockDoor(int doorId)
        {
            try
            {
                SendDoorOpenCommand(doorId, SystemConfig.LogonInfo.uid, 1);

                //SocketFunction socFunction = new SocketFunction();                
                //socFunction.SendDoorOpenCommand(doorId, SystemConfig.LogonInfo.uid, 1);

                return true;
            }
            catch (Exception ex)
            {
                if (EnvironmentManager.Instance != null)
                    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("exception:{0}", ex.ToString()));

                return false;
            }
        }

        public bool LockDoor(int doorId)
        {
            try
            {
                SendDoorOpenCommand(doorId, SystemConfig.LogonInfo.uid, 2);

                //SocketFunction socFunction = new SocketFunction();                
                //socFunction.SendDoorOpenCommand(doorId, SystemConfig.LogonInfo.uid, 2);

                return true;
            }
            catch (Exception ex)
            {
                if (EnvironmentManager.Instance != null)
                    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("LockDoor ex:{0}", ex.ToString()));

                return false;
            }
        }

        public bool HoldOpenDoor(int doorId)
        {
            SocketFunction socFunction = new SocketFunction();
            socFunction.SendDoorOpenCommand(doorId, SystemConfig.LogonInfo.uid, 1);

            return true;
        }

        public bool CloseDoor(int doorId)
        {
            SocketFunction socFunction = new SocketFunction();
            socFunction.SendDoorOpenCommand(doorId, SystemConfig.LogonInfo.uid, 2);

            return true;
        }

        public void SendDoorOpenCommand(int tid, int uid, byte opt)
        {
            int door = 0;

            // 관리자 Audit Log 저장
            JOB nProc;
            if (opt == 0)
                nProc = JOB.DOOR_OPEN;
            else if (opt == 1)
                nProc = JOB.DOOR_UNLOCK;
            else if (opt == 2)
                nProc = JOB.DOOR_LOCK;
            else
                nProc = JOB.PROC_ELSE;

            //DBFunction dbFunction = new DBFunction();
            //dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, JOB.CLASS_CONTROL, nProc, tid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.SEND_OPENDOOR;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = tid;
            ph.Param1 = uid;
            ph.Param3[0] = opt;  // open option
            ph.Param3[7] = (byte)door; // door 1 ~ 4
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.CmdInfo[0] = opt;
            SocketManager.CmdInfo[7] = (byte)door;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);
        }


        /// <summary>
        /// 서버에서 넘어온 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>       
        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            PACKET_HEADER ph = e.PacketHeader;

            switch ((SocketManager.CMD)e.PacketHeader.Command)
            {
                case SocketManager.CMD.REQUEST_CLIENTLOGON:
                    if (e.PacketHeader.ErrorCode[0] == '0')
                    {
                        if (e.PacketHeader.Param2 == 0)
                        {
                            //AlarmMsgPopup.Show("UNIS_Temp is not working... Check please...");
                            if (EnvironmentManager.Instance != null)
                                EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "UNIS_Temp is not working... Check please...");
                            Thread.Sleep(2000);
                        }
                        SystemConfig.CID = (Byte)e.PacketHeader.ClientID;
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
                        //AlarmMsgPopup.Show("Server Logon Fail !!!");
                        if (EnvironmentManager.Instance != null)
                            EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "Server Logon Fail !!!");
                        SocketManager.Client.Close();
                    }
                    //ChangeClientTitle();
                    //this.SafeInvoke(s =>
                    //{
                    //    lblTitle.Text = string.Format("{0} [{1} {2} : {3}] (CONNECT:{4})", MultiLanguage.GetText(MultiLanUnique.TDT_REMOTEMANAGER), MultiLanguage.GetText(MultiLanUnique.TDS_ADMIN_LOGON), SystemConfig.LogonInfo.uid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), SystemConfig.LogonInfo.sName, SystemConfig.CID);
                    //    this.Text = lblTitle.Text;
                    //});
                    if (EnvironmentManager.Instance != null)
                        EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("Client Logon (CONNECT:{0})", SystemConfig.CID));
                    break;
                case SocketManager.CMD.NOTIFY_LOGON:
                    {
                        string strErrorCode = Common.GetString(e.PacketHeader.ErrorCode);
                        if (strErrorCode == "0000")
                        {
                            //string strTerminalVer;
                            //string strTerminalIP = "";
                            //string strMacAddr = "";

                            //byte[] ipArr = new byte[4];
                            //IntPtr tmp = (IntPtr)e.PacketHeader.Param1;
                            //Marshal.WriteIntPtr(ipArr, 0, tmp);

                            //strTerminalIP = string.Format("{0}.{1}.{2}.{3}", ipArr[3], ipArr[2], ipArr[1], ipArr[0]);
                            //strTerminalVer = string.Format("(F){0}.{1}(P){2}.{3}(C){4}.{5}", e.PacketHeader.Param3[2], e.PacketHeader.Param3[3], e.PacketHeader.Param3[4], e.PacketHeader.Param3[5], e.PacketHeader.Param3[6], e.PacketHeader.Param3[7]);

                            //if (e.PacketHeader.ExtraDataLen > 5)
                            //    strMacAddr = string.Format("{0:x2}{1:x2}{2:x2}{3:x2}{4:x2}{5:x2}", e.ExtraData[0], e.ExtraData[1], e.ExtraData[2], e.ExtraData[3], e.ExtraData[4], e.ExtraData[5]);

                            //this.SafeInvoke(l => m_terminal.ModifyTerminalToList(e.PacketHeader.TerminalID, null, strTerminalIP, null/*strTerminalVer*/, strMacAddr));


                            if (EnvironmentManager.Instance != null)
                                EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("NOTIFY_LOGON TID:{0}", e.PacketHeader.TerminalID));

                            DoorStatusEvent doorEvent = new DoorStatusEvent();
                            doorEvent.Status = new DoorStatus() { DoorId = e.PacketHeader.TerminalID, ServerConnected = true };
                            FireDoorStatusChangedEvent(doorEvent);

                        }
                        else if (strErrorCode == "3001") // 등록되지 않은 단말기 로그인 시도
                        {
                            //m_main.Msg("");
                            //m_main.Msg(string.Format("Invalid Terminal ID: {0}", ph.TerminalID.ToString()));
                        }
                    }
                    break;
                case SocketManager.CMD.NOTIFY_LOGOFF:
                    {
                        if (EnvironmentManager.Instance != null)
                            EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("NOTIFY_LOGOFF TID:{0}", e.PacketHeader.TerminalID));

                        DoorStatusEvent doorEvent = new DoorStatusEvent();
                        doorEvent.Status = new DoorStatus() { DoorId = e.PacketHeader.TerminalID, ServerDisconnected = true };
                        FireDoorStatusChangedEvent(doorEvent);
                    }
                    break;
                case SocketManager.CMD.NOTIFY_TERMINAL_STATE:
                    {
                        //if (EnvironmentManager.Instance != null)
                        //    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("NOTIFY_TERMINAL_STATE TID:{0}", e.PacketHeader.TerminalID));

                        int nTerminal = e.PacketHeader.TerminalID;

                        int log_class = Common.HIWORD(e.PacketHeader.Param2);
                        int log_detail = Common.LOWORD(e.PacketHeader.Param2);

                        if (log_class != 3)
                        {
                            if (log_class == 4 && log_detail == 48) { } // 협박 지문은 예외
                            else
                            {
                                Terminal_status_2 ts2 = new Terminal_status_2();
                                ts2.nTS = (uint)e.PacketHeader.Param1;
                                Terminal_state ts = ts2.GetTerminalStatus();
                                UpdateTerminalStatus(nTerminal, ts);
                            }
                        }
                    }
                    break;
                case SocketManager.CMD.REQUEST_TERMINALLIST_2:
                    {
                        int idx = 0;

                        while (idx < e.PacketHeader.ExtraDataLen)
                        {
                            Terminal_status_2 tst2 = new Terminal_status_2();
                            byte[] bArrTemp = new byte[Marshal.SizeOf(tst2)];
                            Buffer.BlockCopy(e.ExtraData, idx, bArrTemp, 0, Marshal.SizeOf(tst2));
                            DataManager.ByteToStruct(bArrTemp, tst2);


                            ////상태 display
                            SetTerminalStatus(JOB.PROC_TERMINALLIST, tst2.TerminalID, tst2.GetTerminalStatus());

                            idx += Marshal.SizeOf(tst2);
                        }
                        SocketFunction m_socketFun = new SocketFunction();
                        m_socketFun.SendRequireClientInfo();
                    }
                    break;
                /*
            case SocketManager.CMD.SEND_OPENDOOR:
                {
                    string strClientID = string.Format("By {0}:{1}", MultiLanguage.GetText(MultiLanUnique.TDS_CLIENTID), ph.ClientID.ToString().PadLeft(4, '0'));
                    string strName;
                    Terminal t = SystemConfig.TerminalInfo.GetTerminal(e.PacketHeader.TerminalID);
                    if (t == null) return;
                    strName = t.Name;
                        
                    if (SocketManager.CmdInfo[0] == 0)
                        break;
                        
                    DoorStatusEvent doorEvent = new DoorStatusEvent();
                    doorEvent.Status = new DoorStatus();
                    doorEvent.EventId = "";
                    doorEvent.Status.DoorId = e.PacketHeader.TerminalID;
                    doorEvent.Status.ServerConnected = false;
                        
                    if (e.PacketHeader.ExtraDataLen > 0)
                    {// MCP040은 extra datamodel 확인
                        ACU_STATUS acuStatus = new ACU_STATUS();
                        //int nAcuSize = Marshal.SizeOf(acuStatus);
                        DataManager.ByteToStruct(e.ExtraData, acuStatus);

                        byte i = (byte)(SocketManager.CmdInfo[7] - 1);
                        string strMsg = "";
                        switch (acuStatus.aclock[i])
                        {
                            case 0: // 닫힘
                                if (SocketManager.CmdInfo[0] == 2 && SocketManager.CmdInfo[7] == i + 1)
                                    strMsg = string.Format("{0} ({1} {2} : {3} acLock:{4})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL22),
                                       MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName, i + 1);
                                doorEvent.Status.IsClosed = true;
                                break;
                            case 1: // 열림
                                strMsg = string.Format("{0} ({1} {2} : {3} acLock:{4})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL21),
                                    MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName, i + 1);
                                doorEvent.Status.IsOpen = true;
                                break;
                            case 3: // 강제 문열림
                                strMsg = string.Format("{0} ({1} {2} : {3} acLock:{4})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL25),
                                    MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName, i + 1);
                                doorEvent.Status.IsOpen = true;
                                break;
                            case 4: // 문열림 방치
                                strMsg = string.Format("{0} ({1} {2} : {3} acLock:{4})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL26),
                                    MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName, i + 1);
                                doorEvent.Status.IsUnlock = true;
                                break;
                        }
                        if (!string.IsNullOrEmpty(strMsg))
                        {
                            //this.SafeInvoke(l => NotifierFm.Show(strClientID, strMsg, 10, 10, 10, 10, Properties.Resources.add));

                            //if (EnvironmentManager.Instance != null)
                            //    EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, strMsg);
                        }

                    }
                    else
                    {
                        string strMsg = "";
                        switch (e.PacketHeader.Param3[1])
                        {
                            case 0: // 닫힘
                                if (SocketManager.CmdInfo[0] == 2)
                                    //strMsg = string.Format("{0} ({1} {2} : {3})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL22),
                                    //   MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName);
                                    strMsg = "Close";
                                doorEvent.Status.IsClosed = true;
                                doorEvent.Status.IsLocked = true;
                                break;
                            case 1: // 열림
                                //strMsg = string.Format("{0} ({1} {2} : {3})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL21),
                                //    MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName);
                                strMsg = "Open";
                                doorEvent.Status.IsOpen = true;
                                break;
                            case 3: // 강제 문열림
                                //strMsg = string.Format("{0} ({1} {2} : {3})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL25),
                                //    MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName);
                                strMsg = "Force Open the door";
                                doorEvent.Status.IsOpen = true;
                                break;
                            case 4: // 문열림 방치
                                //strMsg = string.Format("{0} ({1} {2} : {3})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL26),
                                //    MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName);
                                strMsg = "Leave the door open";
                                doorEvent.Status.IsUnlock = true;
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
                            //this.SafeInvoke(l => NotifierFm.Show(strClientID, strMsg, 10, 10, 10, 10, Properties.Resources.add));
                            //if (EnvironmentManager.Instance != null)
                            //    EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, strMsg);
                        }
                    }

                    //FireDoorStatusChangedEvent(doorEvent);
                    break;
                }
                */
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

                        //log.Info(str);
                        //if (EnvironmentManager.Instance != null)
                        //    EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, str);

                    }
                    break;

                case SocketManager.CMD.NOTIFY_CERTIFIED_RESULT_2:
                    {
                        //if (EnvironmentManager.Instance != null)
                        //    EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "NOTIFY_CERTIFIED_RESULT_2");

                        Pk_log_data_30 logData = new Pk_log_data_30();
                        int logSize = Marshal.SizeOf(logData);
                        byte[] logArr = new byte[logSize];

                        Common.memcpy(logArr, 0, e.ExtraData, 0, logSize);
                        DataManager.ByteToStruct(logArr, logData);

                        byte[] pPictureData = null;
                        if (e.PacketHeader.Param3[3] == 0x01)
                        {
                            //pPictureData = new byte[e.ExtraData.Length - logSize];
                            //// 이미지 첨부
                            //for (int j = 0; j < e.ExtraData.Length - logSize; j++)
                            //{
                            //    pPictureData[j] = e.ExtraData[logSize + j];
                            //}
                            //int PictureDataLen = e.ExtraData.Length - logSize;
                            //if (Common.IsValidPicture(pPictureData, PictureDataLen) == false) pPictureData = null;
                        }

                        if (e.PacketHeader.Param3[5] == 0x01)
                        {
                            // 서버 인증에 대한 사진
                            //this.SafeInvoke(l => m_athenLog.UpdateCertifyResult(e.PacketHeader.TerminalID, logData, pPictureData));
                        }
                        else
                        {
                            // 현재 로딩된 View에서 해당 로그의 사용자/단말기 정보 얻음(없는 경우 권한 체크필요)
                            bool bShowUser = true;
                            string strUserName;
                            string strUnique, strLocation = Global.NONE_DEFINED, strAccess;
                            long nUserType = 1; // 기본 방문객

                            // 단말기 정보
                            Terminal terminal = SystemConfig.TerminalInfo.GetTerminal(e.PacketHeader.TerminalID);
                            //if (terminal != null)
                            //{
                            //    bShowTerminal = true;
                            //    strTerminalName = terminal.Name;
                            //}
                            //else // 권한 없는 단말기는 == > ID만 표시(단말기명:****)
                            //{
                            //    bShowTerminal = false;
                            //    strTerminalName = Global.NONE_DEFINED;
                            //}

                            // 사용자 정보(사원검색, 방문객검색, 블랙리스트 검색)
                            if (logData.UserID > 0)
                            {
                                User user = SystemConfig.UserInfo.GetUser(logData.UserID);
                                if (user != null)// 사용자 정보있음
                                {
                                    nUserType = user.Type;
                                    strUserName = user.Name;
                                    strUnique = user.Unique;
                                    //strLocation = Common.GetCodeNameString(SystemConfig.AntiPassbackInfo, user.PassbackStatus);
                                    //strAccess = Common.GetCodeNameString(SystemConfig.AccessInfo, user.AccessGroup);
                                }
                                else
                                {
                                    DBFunction dbFunc = new DBFunction();
                                    User usr = dbFunc.GetUser(logData.UserID);
                                    if (usr != null)
                                    { // 권한이 없는 사용자
                                        bShowUser = false;

                                        nUserType = usr.Type;
                                        strUserName = usr.Name;
                                        strUnique = usr.Unique;
                                        strLocation = Common.GetCodeNameString(SystemConfig.AntiPassbackInfo, usr.PassbackStatus);
                                        strAccess = Common.GetCodeNameString(SystemConfig.AccessInfo, usr.AccessGroup);
                                    }
                                    else
                                    { // 단말기에만 존재하는 사용자
                                        //bShowUser = true; 
                                        strUserName = Global.NONE_DEFINED;
                                        strUnique = "";
                                        strAccess = "";
                                    }
                                }
                            }
                            else // 인증실패(해당 소속 단말기만 보임)
                            {
                                //bShowUser = false;
                                nUserType = 1;
                                strUserName = "";
                                strUnique = "";
                                strAccess = "";
                            }

                            //if (EnvironmentManager.Instance != null)
                            //    EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "FireDoorControllerEvent before");

                            //string strEventTime;
                            //strEventTime = string.Format("{0:d4}-{1:d2}-{2:d2} {3:d2}:{4:d2}:{5:d2}",
                            //    logData.TimeInfo.year, logData.TimeInfo.mon, logData.TimeInfo.day, logData.TimeInfo.hour, logData.TimeInfo.min, logData.TimeInfo.sec);


                            if (terminal == null || bShowUser == false) break; // 정보표시 제한시킴

                            DoorControllerEvent doorEvent = new Reference.DoorControllerEvent();

                            if (logData.Result == 0x00 || logData.Result == 0x20) // TDS_SUCCESS || TDS_SOFT_PASSBACK_SUCCESS
                                doorEvent.EventId = "AuthenticationSuccess";
                            else if (logData.Result == 0x01)
                                doorEvent.EventId = "InvalidUser";
                            else if (logData.Result == 0x03)
                                doorEvent.EventId = "NoPermission";
                            else
                                doorEvent.EventId = "AuthenticationFailure";

                            doorEvent.DoorId = terminal.ID;
                            doorEvent.UserId = logData.UserID;
                            doorEvent.Timestamp = new DateTime(logData.TimeInfo.year, logData.TimeInfo.mon, logData.TimeInfo.day, logData.TimeInfo.hour, logData.TimeInfo.min, logData.TimeInfo.sec);

                            FireDoorControllerEvent(doorEvent);
                        }
                    }

                    break;
            }

        }

        public void SetTerminalStatus(JOB type, int tId, Terminal_state ts)
        {
            switch (type)
            {
                case JOB.PROC_TERMINALLIST:// 'L': // Terminal List                   
                    UpdateTerminalStatus(tId, ts);  // 시그날 변경
                    break;
                case JOB.PROC_LOGOFF:// 'T': //Terminal Log OFF
                    UpdateTerminalStatus(tId, ts); // 시그날 변경
                    break;
                case JOB.PROC_GATECUT:// 'C': // Client에 의한 Gete Cut ==> 시그날은 표시하되 이벤트는 남기지 않음
                    if (tId == 0) // All Gate
                    {
                        foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
                        {
                            UpdateTerminalStatus(t.ID, ts);
                        }
                    }
                    else // Select Gate
                    {
                        UpdateTerminalStatus(tId, ts);
                    }
                    break;
            }

        }

        public void UpdateTerminalStatus(int tid, Terminal_state ts)
        {
            //if (!SystemConfig.LogonInfo.auth.Monitor_terminal)
            //    return;

            //int imgIndex = 0;

            Terminal curTerminal = SystemConfig.TerminalInfo.GetTerminal(tid);
            if (curTerminal == null) return;


            DoorStatusEvent doorEvent = new DoorStatusEvent();
            doorEvent.EventId = "";
            doorEvent.Status = new DoorStatus();
            doorEvent.Status.DoorId = tid;

            if (ts.conn == 0) // 단절
            {
                doorEvent.Status.ServerDisconnected = true;

                //imgIndex = (int)TerminalStatusIcon.Disconnect;
                //log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_DISCONNECT), tid));

                curTerminal.Status = 0;
                SystemConfig.TerminalInfo.Update(curTerminal);
            }
            else // 연결된 상태
            {
                doorEvent.Status.ServerConnected = true;

                curTerminal.Status = 2;
                curTerminal.TerminalStatus = ts;

                if (ts.fire == 1) // 화재
                {
                    //imgIndex = (int)TerminalStatusIcon.Fire;
                    //log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_FIRE), tid));
                }
                else if (ts.panic == 1) // 패닉
                {
                    //imgIndex = (int)TerminalStatusIcon.Panic;
                    //log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_PANIC), tid));
                }
                else if (ts.crisis == 1) // 비상
                {
                    //imgIndex = (int)TerminalStatusIcon.Crisis;
                    //log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_CRISIS), tid));
                }
                else if (ts.door == 3) // 침입
                {
                    //if (SystemConfig.RemoteConfig.AlarmPopup.DoorPick) //알람처리
                    //{
                    //imgIndex = (int)TerminalStatusIcon.DoorPick;
                    //log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_DOOR_PICK), tid));
                    //}
                    //else // 알람 미처리 ==> 단순 문열림
                    //{
                    //imgIndex = (int)TerminalStatusIcon.Open;
                    //log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_DOORS_OPEN), tid));
                    //}

                    doorEvent.Status.DoorOpen = true;
                }
                //else if (ts.cover == 1) // 커버열림
                //{
                //imgIndex = (int)TerminalStatusIcon.Cover;
                //log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_COVER_OPEN), tid));
                //}
                else if (ts.door == 4) // 방치
                {
                    doorEvent.Status.DoorOpen = true;

                    //if (SystemConfig.RemoteConfig.AlarmPopup.NotClose) //알람처리
                    //{
                    //    imgIndex = (int)TerminalStatusIcon.NotClose;
                    //    log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_NOT_CLOSE), tid));
                    //}
                    //else // 알람 미처리 ==> 단순 문열림
                    //{
                    //    imgIndex = (int)TerminalStatusIcon.Open;
                    //    log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_DOORS_OPEN), tid));
                    //}
                }
                else if (ts.dlock == 1) // 락 고장
                {
                    //imgIndex = (int)TerminalStatusIcon.LockError;
                    //log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_LOCK_ERROR), tid));
                }
                else if (ts.tlock == 1) // 단말 잠김
                {
                    doorEvent.Status.DoorClosedLocked = true;
                    //imgIndex = (int)TerminalStatusIcon.TLock;
                    //log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_LOCKED), tid));
                }
                else if (ts.tlock == 2) // 단말 폐쇄
                {
                    //imgIndex = (int)TerminalStatusIcon.Shutdown;
                    //log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_SHUTDOWN), tid));
                }
                else if (ts.extnal1 == 1) // 외부 접점 1
                {
                    //imgIndex = (int)TerminalStatusIcon.Check;
                    //log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_EXTNAL_SIGN), tid));
                }
                else if (ts.extnal2 == 1) // 외부 접점 2
                {
                    //imgIndex = (int)TerminalStatusIcon.Check;
                    //log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_EXTNAL_SIGN), tid));
                }
                else if (ts.extnal3 == 1) // 외부 접점 3
                {
                    //imgIndex = (int)TerminalStatusIcon.Check;
                    //log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_EXTNAL_SIGN), tid));
                }
                else if (ts.extnal4 == 1) // 외부 접점 4
                {
                    //imgIndex = (int)TerminalStatusIcon.Check;
                    //log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_EXTNAL_SIGN), tid));
                }
                else if (ts.door == 1) // 열림
                {
                    doorEvent.Status.DoorOpen = true;
                    //imgIndex = (int)TerminalStatusIcon.Open;
                    //log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_OPEN), tid));
                }
                else if (ts.door == 0) // 닫힘 시정/해정 표시
                {
                    //log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_CLOSE), tid));
                    if (ts.dopt == 0)
                    {
                        //imgIndex = (int)TerminalStatusIcon.Close;
                        doorEvent.Status.DoorClosed = true;
                    }
                    else
                    {
                        //imgIndex = (int)TerminalStatusIcon.Unlock;
                        doorEvent.Status.DoorClosedUnlocked = true;
                    }
                }
                else if (ts.door == 2) // 미체크시 ==> 해정시 표시, 시정시는 연결
                {
                    //log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_CONNECT), tid));
                    if (ts.dopt == 0)
                    {
                        //imgIndex = (int)TerminalStatusIcon.Connect;
                        curTerminal.Status = 1;
                        doorEvent.Status.Door = true;
                    }
                    else
                    {
                        //imgIndex = (int)TerminalStatusIcon.Unlock;
                        doorEvent.Status.DoorOpenUnlocked = true;
                    }
                }
                else // 연결
                {
                    //imgIndex = (int)TerminalStatusIcon.Connect;
                    //log.Info(string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_CONNECT), tid));
                    curTerminal.Status = 1;
                    doorEvent.Status.Door = true;
                }

                SystemConfig.TerminalInfo.Update(curTerminal);
            }

            FireDoorStatusChangedEvent(doorEvent);

        }

        public void Dispose()
        {
            //if (EnvironmentManager.Instance != null)
            //    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "UnisClient Dispose()");

            try
            {

                if (_eventPollingThread != null)
                    _eventPollingThread.Abort();

                if (SystemConfig.isSvrConnected)
                {
                    ClientLogOff();
                    SocketManager.Client.Close();
                    SocketManager.Client = null;
                    SystemConfig.isSvrConnected = false;
                }
                if (SystemConfig.isUDBSvrConnected)
                {
                    SocketManager.UDBClient.dbDisconnect();
                    SocketManager.UDBClient.svrDisconnect();
                    SocketManager.UDBClient.Close();
                    SocketManager.UDBClient = null;
                    SystemConfig.isUDBSvrConnected = false;
                }
                if (m_checkUDB.IsConnected)
                {
                    m_checkUDB.dbDisconnect();
                    m_checkUDB.svrDisconnect();
                    m_checkUDB.Close();
                    m_checkUDB = null;
                }
            }
            catch (Exception ex)
            {
                if (EnvironmentManager.Instance != null)
                    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, ex.Message + " " + ex.StackTrace);
            }

        }

        private void ClientLogOff()
        {
            SocketFunction sockFunc = new SocketFunction();
            sockFunc.SendClientLogOff();
        }

    }
}

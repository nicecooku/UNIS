using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using VideoOS.Platform;
using VideoOS.Platform.Admin;
using VideoOS.Platform.UI;

/* in UNIS
//using libxl;
//using UNIONCOMM.SDK.UCBioBSP;
//using unis.common;
//using unis.common.converter;
//using unis.datamodel;
//using unis.presentation;
//using unis.presentation.view;
//using unis.presentation.view.employee;
//using unis.presentation.view.terminal;
//using unis.socket;
//using unis.socket.client;
*/

namespace XProtect_AdminPlugin.Admin
{
    /// <summary>
    /// This UserControl only contains a configuration of the Name for the Item.
    /// The methods and properties are used by the ItemManager, and can be changed as you see fit.
    /// </summary>
    public partial class XProtect_AdminPluginUserControl_InUnis : UserControl
    {
        internal event EventHandler ConfigurationChangedByUser;

        /* in UNIS
        DBFunction m_dbFunc;

        InfoEmployeeFm m_usrDlg;
        DeleteConfirmFm m_delfm;
        */

        public XProtect_AdminPluginUserControl_InUnis()
        {
            InitializeComponent();

            /* in UNIS
            // 시스템 파일 로드 -first perform
            GetProcessConfig();

            // 폴더 생성
            //CreateDirectory();

            // 구성 정보 가져오기            
            GetLocalConfig();

            // 멀티 언어 로드
            //LoadMultiLanguage_ODBC();
            LoadMultiLanguage_Libxl();

            // 로그 남기지 않음
            SystemConfig.RemoteConfig.General.LogLevel = null;            
*/
        }

        internal String DisplayName
        {
            //get { return textBoxName.Text; }
            //set { textBoxName.Text = value; }

            get { return ""; }
            set { this.Text = value; }


        }

        /// <summary>
        /// Ensure that all user entries will call this method to enable the Save button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        internal void OnUserChange(object sender, EventArgs e)
        {
            if (ConfigurationChangedByUser != null)
                ConfigurationChangedByUser(this, new EventArgs());
        }

        internal void FillContent(Item item)
        {
            //textBoxName.Text = item.Name;
        }

        internal void UpdateItem(Item item)
        {
            //item.Name = DisplayName;


            // Fill in any propertuies that should be saved:
            //item.Properties["AKey"] = "some value";
        }

        internal void ClearContent()
        {
            /* in UNIS

            try
            {

                if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == true)
                {
                    Global.BioAPI_fastSearch = new UCBioAPI.FastSearch(Global.ucBioAPI);
                    uint err = Global.BioAPI_fastSearch.TerminateEngine();
                    SystemConfig.ServerConfig.FingerPrint.InitFastSearch = false;
                    Global.BioAPI_fastSearch = null;
                }

                ClientLogOff();

                //if (m_socketCheckThread != null)
                //    m_socketCheckThread.Abort();


                if (SystemConfig.isSvrConnected)
                {
                    SocketManager.Client.Close();
                    SystemConfig.isSvrConnected = false;
                }
                if (SystemConfig.isUDBSvrConnected)
                {
                    SocketManager.UDBClient.dbDisconnect();
                    SocketManager.UDBClient.svrDisconnect();
                    SystemConfig.isUDBSvrConnected = false;
                }

                SetMsg(MsgType.Infomation, "ClearContent");
            }
            catch (System.Exception ex) { SetMsg(MsgType.Error, ex.Message); }
             * */
        }

        private void ClientLogOff()
        {
            /* in UNIS
            SocketFunction sockFunc = new SocketFunction();
            sockFunc.SendClientLogOff();


            m_dbFunc.DBSaveClientLog(SystemConfig.LogonInfo.uid, 2, 1, Global.LocalIpAddress); // 해지 로그 남김
            */
        }


        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /* in UNIS

        #region Get OS System Config
        /// <summary>
        /// 현재 운영체제 시스템 정보 가져오기
        /// </summary>
        private void GetProcessConfig()
        {
            string strPath = null;
            RegistryKey regKey = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\UNIS");
            if (regKey != null)
            {
                strPath = Convert.ToString(regKey.GetValue("PATH"));
                regKey.Close();
                Global.StartupPath = strPath;
            }

            if (string.IsNullOrEmpty(strPath))
            {
                Global.StartupPath = Application.StartupPath;

            }

            Global.LocalIpAddress = Common.GetipAddress();
            //Global.StartupTime = DateTime.Now;

            Global.Version = string.Format("MIP Plug-In v{0}", System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString());

        }
        #endregion

        #region Get Local Config
        /// <summary>
        /// 클라이언트 정보 가져오기
        /// </summary>
        private void GetLocalConfig()
        {

            if (File.Exists(string.Format(@"{0}\config\RManager.xml", Global.StartupPath)))
                SystemConfig.RemoteConfig = XmlManager.XMLDeserialize(string.Format(@"{0}\config\RManager.xml", Global.StartupPath), typeof(RManager)) as RManager;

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

                SystemConfig.RemoteConfig.General.MonitorLstMaxCnt = 5000;
                SystemConfig.RemoteConfig.General.SearchLstMaxCnt = 100000;
                SystemConfig.RemoteConfig.General.TerminalMonitor = true;
                SystemConfig.RemoteConfig.General.ClientMonitor = true;
                SystemConfig.RemoteConfig.General.DoorRemoteCtrol = 0;
                SystemConfig.RemoteConfig.General.LogLevel = null;

                SystemConfig.RemoteConfig.General.AutoUpdate = 0;
                SystemConfig.RemoteConfig.General.FontName = "Tahoma";
                SystemConfig.RemoteConfig.General.FontSize = 9;
                SystemConfig.RemoteConfig.General.FontColor = "Black";
                SystemConfig.RemoteConfig.General.FontBold = false;
            }
            //if (SystemConfig.RemoteConfig.General.AuthFailListColor == null)
            SystemConfig.RemoteConfig.General.AuthFailListColor = "Black";//"Yellow";
            //if (SystemConfig.RemoteConfig.General.NoAuthUserListColor == null)
            SystemConfig.RemoteConfig.General.NoAuthUserListColor = "Black";// "Yellow";

            // 연결 정보
            if (SystemConfig.RemoteConfig.Connection == null)
            {
                SystemConfig.RemoteConfig.Connection = new ConnectionConfig();
                SystemConfig.RemoteConfig.Connection.UDBServerIP = "127.0.0.1";
                SystemConfig.RemoteConfig.Connection.UDBServerPort = 9872;
                SystemConfig.RemoteConfig.Connection.UdbAccount = new UDBAccount();
                SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName = "UNIS";
                SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId = "unisuser";
                //SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd = "";
                SystemConfig.RemoteConfig.Connection.UNIS_ServerIP = "127.0.0.1";
                SystemConfig.RemoteConfig.Connection.UNIS_ServerPort = 9871;

            }
            if (!string.IsNullOrEmpty(SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName))
            {
                if (SystemConfig.RemoteConfig.Connection.UdbAccount.IsEncrypt)
                {
                    byte[] tmpArr = new byte[256];
                    unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName);
                    Global.UNIS_Name = Common.GetString(tmpArr).Replace("\0", "");
                }
                else
                    Global.UNIS_Name = SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName;
            }
            if (!string.IsNullOrEmpty(SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId))
            {
                if (SystemConfig.RemoteConfig.Connection.UdbAccount.IsEncrypt)
                {
                    byte[] tmpArr = new byte[256];
                    unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId);
                    Global.UNIS_User = Common.GetString(tmpArr).Replace("\0", "");
                }
                else
                    Global.UNIS_User = SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId;
            }
            if (!string.IsNullOrEmpty(SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd))
            {
                if (SystemConfig.RemoteConfig.Connection.UdbAccount.IsEncrypt)
                {
                    byte[] tmpArr = new byte[256];
                    unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd);
                    Global.UNIS_Pwd = Common.GetString(tmpArr).Replace("\0", "");
                }
                else
                    Global.UNIS_Pwd = SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd;
            }

            txtDBHost.Text = SystemConfig.RemoteConfig.Connection.UDBServerIP;
            txtDBPort.Text = SystemConfig.RemoteConfig.Connection.UDBServerPort.ToString();
            txtODBCName.Text = Global.UNIS_Name;
            txtDBLogonID.Text = Global.UNIS_User;
            txtDBLogonPwd.Text = Global.UNIS_Pwd;
            txtAuthHost.Text = SystemConfig.RemoteConfig.Connection.UNIS_ServerIP;
            txtAuthPort.Text = SystemConfig.RemoteConfig.Connection.UNIS_ServerPort.ToString();



            // 사진 팝업 정보
            if (SystemConfig.RemoteConfig.PicturePopup == null)
            {
                SystemConfig.RemoteConfig.PicturePopup = new PicturePopupConfig();
                SystemConfig.RemoteConfig.PicturePopup.MaxPopup = 6;
                SystemConfig.RemoteConfig.PicturePopup.CloseTime = 100;
                SystemConfig.RemoteConfig.PicturePopup.PopupSize = 1;
            }
            // 알람 팝업 정보
            if (SystemConfig.RemoteConfig.AlarmPopup == null)
            {
                SystemConfig.RemoteConfig.AlarmPopup = new AlarmPopupConfig();
                SystemConfig.RemoteConfig.AlarmPopup.PopupMax = 3;
                SystemConfig.RemoteConfig.AlarmPopup.PopupSize = 0;
                SystemConfig.RemoteConfig.AlarmPopup.PopupTime = 60;
                SystemConfig.RemoteConfig.AlarmPopup.SoundFile = "";
                SystemConfig.RemoteConfig.AlarmPopup.Disconnect = false;
                SystemConfig.RemoteConfig.AlarmPopup.MatchingFail = false;
                SystemConfig.RemoteConfig.AlarmPopup.CoverOpen = false;
                SystemConfig.RemoteConfig.AlarmPopup.DoorPick = false;
                SystemConfig.RemoteConfig.AlarmPopup.LockError = false;
            }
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
            if (SystemConfig.RemoteConfig.WorkLastProc == null)
                SystemConfig.RemoteConfig.WorkLastProc = new WorkLastProcConfig();

            // 업데이트 정보
            if (SystemConfig.RemoteConfig.AutoUpdate == null)
            {
                SystemConfig.RemoteConfig.AutoUpdate = new AutoUpdateConfig();
                SystemConfig.RemoteConfig.AutoUpdate.UpdateAddress = "http://127.0.0.1/";
                SystemConfig.RemoteConfig.AutoUpdate.UpdateList = "UnisUpdateList.txt";
                SystemConfig.RemoteConfig.AutoUpdate.AfterExeFile = "UNIS_RManager.exe";
            }

            // 기타 정보
            if (SystemConfig.RemoteConfig.Other == null)
                SystemConfig.RemoteConfig.Other = new OtherConfig();
            if (SystemConfig.RemoteConfig.Other.Paxton == null)
            {
                SystemConfig.RemoteConfig.Other.Paxton = new PaxtonConfig();
                SystemConfig.RemoteConfig.Other.Paxton.Used = false;
                SystemConfig.RemoteConfig.Other.Paxton.IpAddress = "127.0.0.1";
                SystemConfig.RemoteConfig.Other.Paxton.Port = 8025;
                SystemConfig.RemoteConfig.Other.Paxton.UserID = "System engineer";
                SystemConfig.RemoteConfig.Other.Paxton.UserPw = "net2";
            }
            //MessageBox.Show("loader 2");
            XmlManager.XMLSerialize(string.Format(@"{0}\config\RManager.xml", Global.StartupPath), SystemConfig.RemoteConfig, typeof(RManager));

            SystemConfig.LogonInfo = new LogonInfo();
            SystemConfig.LogonInfo.auth = new AuthorityItem();
            SystemConfig.LogonInfo.auth.mgrScope = 2;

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
                Global.strProcessing = MultiLanguage.GetText(MultiLanUnique.TDS_PROCESSING);
            }

            catch (System.Exception ex)
            {
                SetMsg(MsgType.Error, ex.ToString());
            }
        }

        /// <summary>
        /// libxl Library로 엑셀 파일 읽기
        /// </summary>
        private void LoadMultiLanguage_Libxl()
        {
            Book book = new BinBook();
            book.setKey("Byung KEun Oh", "windows-282c2d0104cfea0f69b56565a4jbc2p0");

            string fileName = string.Format(@"{0}\config\Language.xls", Global.StartupPath);
            book.load(fileName);
            Sheet sheet = book.getSheet(0);

            MultiLanguage.SetColumnText(sheet.readStr(0, 2), sheet.readStr(0, 3), sheet.readStr(0, 4), sheet.readStr(0, 5));

            // Set Data     
            int nMaxRow = sheet.lastRow();
            //Stopwatch sw = new Stopwatch();
            //sw.Start();
            for (int i = 1; i < nMaxRow; i++)
            {
                string sUnique = "", sBasic = "", sEng = "", sKor = "", sJap = "", sAdd = "";
                try { sUnique = sheet.readStr(i, 0); }
                catch { }
                try { sBasic = sheet.readStr(i, 1); }
                catch { }
                try { sEng = sheet.readStr(i, 2); }
                catch { }
                try { sKor = sheet.readStr(i, 3); }
                catch { }
                try { sJap = sheet.readStr(i, 4); }
                catch { }
                try { sAdd = sheet.readStr(i, 5); }
                catch { }

                MultiLanguage.SetText(sUnique, sBasic, sEng, sKor, sJap, sAdd);
            }
            //sw.Stop();
            //long loadLanTime = sw.ElapsedMilliseconds;
            // 자주쓰는 스트링 저장
            Global.strProcessing = MultiLanguage.GetText(MultiLanUnique.TDS_PROCESSING);

        }
        #endregion

        #region Connect UDB Server
        private bool ConnectUDB()
        {
            try
            {
                string Version = "";

                string strOdbcName = SystemConfig.RemoteConfig.Connection.UdbAccount == null ? Global.UNIS_Name : SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName;
                string strUserID = SystemConfig.RemoteConfig.Connection.UdbAccount == null ? Global.UNIS_User : SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId;
                string strPwd = SystemConfig.RemoteConfig.Connection.UdbAccount == null ? Global.UNIS_Pwd : SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd;

                if (SocketManager.UDBClient != null)
                {
                    SocketManager.UDBClient.Close();
                }

                SocketManager.UDBClient = new UDBClient("Main");
                byte retVal = SocketManager.UDBClient.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    Global.UDBVersion = Version;
                    SetMsg(MsgType.Infomation, string.Format("Main UDB Version : {0}", Version));


                    string dest = "";
                    if (SocketManager.UDBClient.dbGetsource(strOdbcName, strUserID, strPwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        SetMsg(MsgType.Error, "[C:UDB] Fail to get UNIS_Database Source.");
                        SocketManager.UDBClient.svrDisconnect();
                        return false;
                    }
                    if (SocketManager.UDBClient.dbConnect(strOdbcName, strUserID, strPwd) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        SetMsg(MsgType.Error, "[C:UDB] Fail to connect UNIS_Database");
                        SocketManager.UDBClient.svrDisconnect();
                        return false;
                    }
                }
                else
                {
                    SetMsg(MsgType.Error, "[C:UDB] Fail to connect UDB_Server!");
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
            catch (System.Exception ex)
            {
                SetMsg(MsgType.Error, Common.ExtractExceptionMsg(ex));
                return false;
            }

            SetMsg(MsgType.Infomation, "UDB_Server connection!");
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
                    MessageBox.Show("Server connection failed!", "Warning");
                    return false;
                }

                // 서버 연결 체크
                //m_checkServerThread = new Thread(new ThreadStart(CheckServer));
                //m_checkServerThread.Start();
            }
            catch (System.Exception ex)
            {
                SetMsg(MsgType.Error, Common.ExtractExceptionMsg(ex));
                return false;
            }

            SetMsg(MsgType.Infomation, "UNIS_Server connection!");
            return true;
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

            //SystemConfig.ServerConfig.Gerneral.autodown = 1;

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
                SetMsg(MsgType.Error, string.Format("Failed to get init information! (Error : 0x{0:D2}x)", err));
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
                SetMsg(MsgType.Error, string.Format("Failed to set init information! (Error : 0x{0:D2}x)", err));
                return false;
            }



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
                        SetMsg(MsgType.Error, string.Format("Failed to initialize FastSearch Engine! (Error : 0x{0:D2}x)", err));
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
                //SystemConfig.TerminalInfo = new Terminals();
                //m_dbFunc.GetTerminalList();
                SystemConfig.TerminalInfo = m_dbFunc.GetTerminals();

                try
                {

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


                }
                catch { }
                if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == true)
                { }

                SystemConfig.UserInfo = new Users();
                SystemConfig.EmployeeInfo = new Employees();
                //SystemConfig.UserCardInfo = new UserCards();

                m_dbFunc.GetEmployeeListEx(SystemConfig.UserInfo, SystemConfig.EmployeeInfo); // 사원 정보
                //m_dbFunc.GetUserCardList();   // 카드 정보
                //SystemConfig.UserCardInfo = m_dbFunc.GetUserCards();                               
            }
            catch (System.Exception ex)
            { MessageBox.Show(ex.ToString()); }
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
                    if (m_checkUDB.IsConnected && SystemConfig.isUDBSvrConnected)
                    {//연결 되었다면 
                        byte retVal = m_checkUDB.dbTestFun();
                        SystemConfig.isUDBSvrConnected = retVal == (byte)unis.socket.client.UDBClient.DefRsp.RSP_OK ? true : false;
                    }
                    else
                    {//연결되지 않았다면   
                        SetMsg(MsgType.Infomation, "Retry Connect UDBServer...");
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
                    SetMsg(MsgType.Infomation, "Retry Connect Server...");
                    SystemConfig.isSvrConnected = ConnectServer();
                    if (SystemConfig.isSvrConnected)
                    {
                        socFunction.SendClientLogon();
                    }
                }

                Thread.Sleep(20000);
            }

            //m_checkUDB.dbDisconnect();
            //m_checkUDB.svrDisconnect();
        }

        #endregion

        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            PACKET_HEADER ph = e.PacketHeader;

            switch ((SocketManager.CMD)e.PacketHeader.Command)
            {
                case SocketManager.CMD.NOTIFY_TERMINAL_STATE:
                    {
                        Time_info ti = new Time_info();
                        DataManager.ByteToStruct(e.PacketHeader.Param3, ti);
                        DateTime dt = new DateTime(ti.year, ti.mon, ti.day, ti.hour, ti.min, ti.sec);

                        int log_class = Common.HIWORD(e.PacketHeader.Param2);
                        int log_detail = Common.LOWORD(e.PacketHeader.Param2);
                        if (log_class != 3)
                        {
                            if (log_class == 4 && log_detail == 48) { } // 협박 지문은 예외
                            else
                                UpdateTerminalStatus(e.PacketHeader.TerminalID, (uint)e.PacketHeader.Param1, "", "", "");
                        }
                    }
                    break;
                case SocketManager.CMD.REQUEST_TERMINALLIST_2:
                    {
                        int idx = 0;

                        while (idx < e.PacketHeader.ExtraDataLen)
                        {
                            //Terminal terminal = new Terminal();

                            Terminal_status_2 tst2 = new Terminal_status_2();
                            //DataManager.ByteToStruct(e.ExtraData, tst2); // 2015.10.21 이재우. 계속 같은 값만 가져옴. 아래 코드로 수정함.
                            byte[] bArrTemp = new byte[Marshal.SizeOf(tst2)];
                            Buffer.BlockCopy(e.ExtraData, idx, bArrTemp, 0, Marshal.SizeOf(tst2));
                            DataManager.ByteToStruct(bArrTemp, tst2);


                            string strIP = string.Format("{0}.{1}.{2}.{3}", tst2.TerminalIP[3], tst2.TerminalIP[2], tst2.TerminalIP[1], tst2.TerminalIP[0]);
                            string strVersion = string.Format("(F){0}.{1}(P){2}.{3}(C){4}.{5}", tst2.Firmware.MajorVer, tst2.Firmware.MinorVer,
                                tst2.Protocol.MajorVer, tst2.Protocol.MinorVer,
                                tst2.CardReader.MajorVer, tst2.CardReader.MinorVer);

                            ////상태 display
                            SetTerminalStatus(JOB.PROC_TERMINALLIST, tst2.TerminalID, null, tst2.GetTerminalStatus(), strIP, strVersion, "");

                            idx += Marshal.SizeOf(tst2);
                        }
                        SocketFunction m_socketFun = new SocketFunction();
                        m_socketFun.SendRequireClientInfo();
                    }
                    break;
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
                                        this.SafeInvoke(l => SetTerminalStatus(JOB.PROC_DELETE, tid, "", new Terminal_state(), "", "", ""));
                                    }
                                    else
                                    {
                                        //DBFunction dbFunction = new DBFunction();
                                        Terminal t = m_dbFunc.GetTerminal(tid);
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
                                            this.SafeInvoke(l => SetTerminalStatus(JOB.PROC_INSERT, tid, t.Name, new Terminal_state(), "", "", ""));
                                        }
                                        else if (ph.Param2 == (int)JOB.PROC_MODIFY) // 수정
                                        {
                                            SystemConfig.TerminalInfo.Update(t);
                                            str = string.Format("Modify terminal:{0}, terminal has been fixed.", tid);
                                            this.SafeInvoke(l => SetTerminalStatus(JOB.PROC_MODIFY, tid, t.Name, new Terminal_state(), "", "", ""));
                                        }
                                    }
                                }
                                break;
                            case JOB.CLASS_EMPLOYE:
                                {
                                    int nUid = BitConverter.ToInt32(ph.Param3, 0);

                                    if (ph.Param2 == (int)JOB.PROC_UPDATED_PASSBACKSTATUS)  // 사용자의 위치변경. 2015.10.20 이재우
                                    {
                                        string strLocation = "";
                                        if (ph.ExtraDataLen > 0)
                                        {
                                            strLocation = Common.GetString(e.ExtraData, 0, ph.ExtraDataLen).Replace("\0", "");
                                            User tmp = SystemConfig.UserInfo.GetUser(nUid);
                                            tmp.PassbackStatus = strLocation;
                                            SystemConfig.UserInfo.Update(tmp);
                                            this.SafeInvoke(l => ModifyUserViewItemWithID(nUid));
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

                                        this.SafeInvoke(l => DeleteUserViewItemWithID(nUid));

                                        //str = string.Format("Delete user:{0}\rThe user has been deleted.", nUid);
                                        str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_EMPLOYEE_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDS_DELETE), nUid);
                                    }
                                    else
                                    {
                                        //DBFunction dbFunction = new DBFunction();
                                        User usr = m_dbFunc.GetUser(nUid);
                                        Employee emp = m_dbFunc.GetEmployee(nUid);

                                        if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
                                        {
                                            if (emp.Office != Global.NONE_DEFINED && SystemConfig.LogonInfo.cOffice != emp.Office)
                                            {
                                                SystemConfig.UserInfo.Remove(nUid);
                                                SystemConfig.EmployeeInfo.Remove(nUid);
                                                //SystemConfig.UserCardInfo.Remove(nUid);
                                                this.SafeInvoke(l => DeleteUserViewItemWithID(nUid));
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
                                                this.SafeInvoke(l => DeleteUserViewItemWithID(nUid));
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

                                            this.SafeInvoke(l => InsertUserViewItemWithID(nUid));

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

                                            this.SafeInvoke(l => ModifyUserViewItemWithID(nUid));

                                            //str = string.Format("Modify user:{0}\rUser has been fixed.", nUid);
                                            str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_EMPLOYEE_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY), nUid);
                                        }
                                        else if (ph.Param2 == (int)JOB.PROC_BLACKLIST) // 블랙리스트 처리
                                        {
                                            usr.Blacklist = 1;
                                            SystemConfig.UserInfo.Update(usr);

                                            this.SafeInvoke(l => DeleteUserViewItemWithID(nUid));

                                            //str = string.Format("Blacklist user:{0}", nUid);
                                            str = string.Format("[{1}:{2}] {0} ", MultiLanguage.GetText(MultiLanUnique.TDS_EMPLOYEE_CHANGED), MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST), nUid);
                                        }
                                        else if (ph.Param2 == (int)JOB.SYNCH_PREPARE)  // 서버에서 사용자 전송시작
                                        {

                                        }
                                        else if (ph.Param2 == (int)JOB.SYNCH_FINISH)  // 서버에서 사용자 전송종료(uid = 전체 전송 Count)
                                        {

                                        }
                                        else if (ph.Param2 == (int)JOB.PROC_IMKEY_STATUS) // 모바일키 발급
                                        {
                                            m_dbFunc.InsertAutoDownList(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, nUid, usr.AccessGroup, emp.Office);

                                            //int nErr = Int32.Parse(Common.GetString(ph.ErrorCode));
                                            byte[] arr = new byte[4];
                                            Common.memcpy(arr, 0, ph.ErrorCode, 0, 4);
                                            int nErrcode = BitConverter.ToInt32(arr, 0);

                                            if (nErrcode == 0)
                                            {
                                                str = MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_SUCCESS_ISSUED);
                                            }
                                            else
                                            {
                                                str = Common.GetMkeyErrorCode(nErrcode);
                                            }
                                        }
                                    }








                                }
                                break;
                        }

                        SetMsg(MsgType.Infomation, str);
                    }
                    break;
            }
        }

        private void SetMsg(MsgType type, string msg)
        {
            ListViewItem lvi = new ListViewItem(type.ToString());
            lvi.SubItems.Add(msg);
            lsvMsg.Items.Add(lvi);
        }

        enum MsgType
        {
            Infomation,
            Error
        }        

        #region //////////////////////////////////////////////////////////// Connection ////////////////////////////////////////////////////////////
        */

        private void btnConnect_Click(object sender, EventArgs e)
        {
            /* in UNIS
            if (btnConnect.Text == "Connect")
            {
                if (Connect())
                {
                    btnConnect.BackColor = System.Drawing.Color.Green;
                    grbAuth.Enabled = false;
                    grbDB.Enabled = false;

                    btnAddUser.Enabled = true;
                    btnDelUser.Enabled = true;
                    btnAddTerminal.Enabled = true;
                    btnDelTerminal.Enabled = true;

                    // 단말기 DVD 설정
                    SystemConfig.m_mapTerminalDVRInfo = new Dictionary<int, Terminal_DvrInfo>();
                    foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
                    {
                        if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
                        {
                            if (SystemConfig.LogonInfo.cOffice != t.Office && t.Office != Global.NONE_DEFINED) continue;
                        }
                        else if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서
                            continue;

                        //DVR
                        Terminal_DvrInfo pInfo = new Terminal_DvrInfo();
                        pInfo.dvrID = t.DVRID;
                        pInfo.chnl[0] = t.DVRChannel1;
                        pInfo.chnl[1] = t.DVRChannel2;
                        SystemConfig.m_mapTerminalDVRInfo.Add(t.ID, pInfo);
                    }

                    InitTreeview();
                }
            }
            else
            {
                ClientLogOff();

                if (SystemConfig.isSvrConnected)
                {
                    SocketManager.Client.Close();
                    SystemConfig.isSvrConnected = false;
                }
                if (SystemConfig.isUDBSvrConnected)
                {
                    SocketManager.UDBClient.dbDisconnect();
                    SocketManager.UDBClient.svrDisconnect();

                    SystemConfig.isUDBSvrConnected = false;
                }

                btnConnect.Text = "Connect";
                btnConnect.BackColor = System.Drawing.SystemColors.Control;
                lsvUsers.Items.Clear();
                grbAuth.Enabled = true;
                grbDB.Enabled = true;

                btnAddUser.Enabled = false;
                btnDelUser.Enabled = false;
                btnAddTerminal.Enabled = false;
                btnDelTerminal.Enabled = false;

                trvTerminal.Nodes.Clear();
            }
            */
        }

        /* in UNIS
        public bool Connect()
        {
            if (SystemConfig.RemoteConfig == null)
                SystemConfig.RemoteConfig = new RManager();
            SystemConfig.RemoteConfig.Connection = new ConnectionConfig();
            SystemConfig.RemoteConfig.Connection.UDBServerIP = txtDBHost.Text;
            SystemConfig.RemoteConfig.Connection.UDBServerPort = Convert.ToInt32(txtDBPort.Text);
            SystemConfig.RemoteConfig.Connection.UdbAccount = new UDBAccount();
            SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName = txtODBCName.Text;
            SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId = txtDBLogonID.Text;
            SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd = txtDBLogonPwd.Text;
            SystemConfig.RemoteConfig.Connection.UNIS_ServerIP = txtAuthHost.Text;
            SystemConfig.RemoteConfig.Connection.UNIS_ServerPort = Convert.ToInt32(txtAuthPort.Text);

            m_dbFunc = new DBFunction();

            // UDB 연결            
            SystemConfig.isUDBSvrConnected = ConnectUDB();

            // 서버 연결            
            SystemConfig.isSvrConnected = ConnectServer();

            // 시스템 데이터베이스 로드
            if (SystemConfig.isUDBSvrConnected)
            {

                //if (!m_dbFunc.DBChangeDatabaseLayout())
                //{
                //    MessageBox.Show("Fail to Function DBChangeDatabaseLayout().!!!");
                //    Environment.Exit(Environment.ExitCode);
                //}
                //m_dbFunc.DBCheckConnectServer();

                GetServerConfig();
            }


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


            LoadGeneralDB();

            SystemConfig.m_mapDVRInfo = new Dictionary<int, DvrInfo>();

            //m_socketCheckThread = new Thread(new ThreadStart(CheckSocket));
            //m_socketCheckThread.IsBackground = true;
            //m_socketCheckThread.Start();



            // 로그인 시도
            if (Login())
            {
                SetListData();

                btnConnect.Text = "Disconnect";

                return true;
            }
            else
            {
                btnConnect.Text = "Connect";

                return false;
            }
        }
        */

        private void chkMasterLogin_CheckedChanged(object sender, EventArgs e)
        {
            /* in UNIS
            if (chkMasterLogin.Checked)
            {
                txtUserID.Text = "0000";
                txtUserID.Enabled = false;
            }
            else
            {
                txtUserID.Text = "";
                txtUserID.Enabled = true;
            }
             * */
        }

        /* in UNIS
        private bool Login()
        {
            if (!CheckTextValidate())
                return false;

            int logonType = 1; // 신규 접속

            byte[] uid = new byte[4];
            byte[] len = new byte[4];
            byte[] lastLogonTime = new byte[15]; byte[] l_lastLogonTime = new byte[4];
            string strPWD = txtUserPwd.Text;

            //if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1) // SEED암호화 적용
            //{
            //    // 입력한 비밀번호 ==> 암호화 후 비교
            //    strPWD = CryptoService.CreateSaltedSHA256(txtPassword.Text);

            //    //byte[] byteBuff = new byte[65];
            //    //common.crypto.Seed256.RNativeAPI_EncrytoString(byteBuff, strPWD);
            //    //strPWD = Common.GetString(byteBuff);
            //    //strPWD = strPWD.Replace("\0", "");
            //}

            if (chkMasterLogin.Checked) // 마스터 로그인
            {
                byte[] masterpwd = new byte[64 + 1];
                byte[] l_masterpwd = new byte[4];
                byte retVal = SocketManager.UDBClient.dbRecordRead("tConfig", 1, "",
                    //"P_MasterPwd", UDBClient.DefColType.COL_VCHAR, masterpwd,  masterpwd.Length, len,
                    "C_MasterPwd", UDBClient.DefColType.COL_VCHAR, masterpwd, masterpwd.Length, l_masterpwd);
                if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    MessageBox.Show("Failed to load the system DB.");
                }

                SystemConfig.ServerConfig.MasterPwd = Common.GetString(masterpwd, 0, (int)BitConverter.ToInt32(l_masterpwd, 0));
                SystemConfig.ServerConfig.MasterPwd = SystemConfig.ServerConfig.MasterPwd.Replace("\0", "").Trim();

                if (string.IsNullOrEmpty(SystemConfig.ServerConfig.MasterPwd))
                {
                    MessageBox.Show("Failed to get password.");
                    return false;
                }

                if (strPWD.ToLower() == SystemConfig.ServerConfig.MasterPwd.ToLower())
                {
                    string strQuery = "Where L_UID = 0 and C_LogonSuccess = 'S' GROUP By L_UID";
                    retVal = SocketManager.UDBClient.dbRecordRead("tLogonHistory", 2, strQuery,
                        "L_UID", UDBClient.DefColType.COL_LONG, uid, uid.Length, len,
                        "MAX(C_DateTime)", UDBClient.DefColType.COL_CHAR, lastLogonTime, lastLogonTime.Length, l_lastLogonTime);

                    SystemConfig.LogonInfo.sLastLogonTime = Common.GetString(lastLogonTime, 0, BitConverter.ToInt32(l_lastLogonTime, 0));
                    SystemConfig.LogonInfo.uid = 0; // 마스타로 로그온 한상태로 진행
                    SetMasterInfomation();
                    m_dbFunc.DBSaveClientLog(0, logonType, 1, Global.LocalIpAddress);
                    //SaveLogonHistory(true);

                    return true;

                }
                else
                {
                    int UID = Convert.ToInt32(txtUserID.Text);
                    m_dbFunc.DBSaveClientLog(UID, logonType, 2, Global.LocalIpAddress);

                    MessageBox.Show("Log on failed. please check password");
                    //SaveLogonHistory(false);
                    txtUserPwd.Focus();

                    return false;
                }
            }
            else
            {
                return LoadLogonInfo();

            }
        }

        private bool LoadLogonInfo()
        {
            int logonType = 1; // 신규 접속

            bool bIsValid = false;

            byte[] userName = new byte[SIZE.USER_NAME + 1]; byte[] l_userName = new byte[4];
            byte[] oldPwd = new byte[65]; byte[] l_oldPwd = new byte[4];
            byte[] userPwd = new byte[65]; byte[] l_userPwd = new byte[4];
            byte[] m_szMustChangePwd = new byte[2];
            byte[] modifyPasswdDate = new byte[15]; byte[] l_modifyPasswdDate = new byte[4];
            byte[] officeCode = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_officeCode = new byte[4];
            byte[] postCode = new byte[SIZE.POST_CODE + 1]; byte[] l_postCode = new byte[4];
            byte[] authCode = new byte[SIZE.CODE4 + 1]; byte[] l_authCode = new byte[4];
            byte[] lastLogonTime = new byte[15]; byte[] l_lastLogonTime = new byte[4];

            byte[] d_nLogonLocked = new byte[4];
            byte[] d_nWrongCount = new byte[4];


            byte[] d_mgrScope = new byte[4];

            byte[] d_MntMgr = new byte[4];
            byte[] d_MntClient = new byte[4];
            byte[] d_MntTerminal = new byte[4];
            byte[] d_MntAuthLog = new byte[4];
            byte[] d_MntEvent = new byte[4];

            byte[] d_TmnMgr = new byte[4];
            byte[] d_TmnAdd = new byte[4];
            byte[] d_TmnMod = new byte[4];
            byte[] d_TmnDel = new byte[4];
            byte[] d_TmnUpgrade = new byte[4];
            byte[] d_TmnOption = new byte[4];
            byte[] d_TmnAdmin = new byte[4];
            byte[] d_TmnSendFile = new byte[4];

            byte[] d_EmpMgr = new byte[4];
            byte[] d_EmpAdd = new byte[4];
            byte[] d_EmpMod = new byte[4];
            byte[] d_EmpDel = new byte[4];
            byte[] d_EmpSendTerminal = new byte[4];
            byte[] d_EmpTerminalMng = new byte[4];
            byte[] d_EmpRegAdmin = new byte[4];

            byte[] d_VstMgr = new byte[4];
            byte[] d_VstAdd = new byte[4];
            byte[] d_VstMod = new byte[4];
            byte[] d_VstDel = new byte[4];

            byte[] d_BlckMgr = new byte[4];
            byte[] d_BlckChange = new byte[4];
            byte[] d_BlckRelease = new byte[4];
            byte[] d_BlckDel = new byte[4];
            byte[] d_BlckMod = new byte[4];

            byte[] d_AccMgr = new byte[4];
            byte[] d_AccSet = new byte[4];

            byte[] d_MapMgr = new byte[4];
            byte[] d_MapSet = new byte[4];

            byte[] d_TnaMgr = new byte[4];
            byte[] d_TnaSet = new byte[4];
            byte[] d_TnaSpecial = new byte[4];
            byte[] d_TnaWork = new byte[4];
            byte[] d_TnaOutState = new byte[4];
            byte[] d_TnaOutExcRecord = new byte[4];
            byte[] d_TnaSummary = new byte[4];
            byte[] d_TnaSendResult = new byte[4];
            byte[] d_TnaDelData = new byte[4];

            byte[] d_MealMgr = new byte[4];
            byte[] d_MealOutRecord = new byte[4];
            byte[] d_MealDelData = new byte[4];
            byte[] d_MealOutDept = new byte[4];
            byte[] d_MealOutPerson = new byte[4];
            byte[] d_MealSet = new byte[4];

            byte[] d_LogMgr = new byte[4];
            byte[] d_LogOutRecord = new byte[4];
            byte[] d_LogDelRecord = new byte[4];
            byte[] d_DataBackup = new byte[4];

            byte[] d_SetMgr = new byte[4];
            byte[] d_SetLocal = new byte[4];
            byte[] d_SetServer = new byte[4];
            byte[] d_SetPwd = new byte[4];
            byte[] d_SetMail = new byte[4];
            byte[] d_SetWork = new byte[4];
            byte[] d_SetEtc = new byte[4];

            byte[] d_SetRegInfo = new byte[4];

            byte[] len = new byte[4];
            int longSize = 4;

            int UID = Convert.ToInt32(txtUserID.Text);

            string strQuery = string.Format("Where a.L_Id = {0} and a.L_Type = 0 and a.L_id = b.L_UID and b.C_Authority = c.C_code", UID);

            byte retVal = SocketManager.UDBClient.dbRecordRead("tUser a, tEmploye b, cAuthority c", 72, strQuery,
                "a.C_Name", UDBClient.DefColType.COL_VCHAR, userName, userName.Length, l_userName,
                "a.C_Password", UDBClient.DefColType.COL_VCHAR, oldPwd, oldPwd.Length, l_oldPwd,
                "a.C_RemotePW", UDBClient.DefColType.COL_VCHAR, userPwd, userPwd.Length, l_userPwd,
                "a.L_LogonLocked", UDBClient.DefColType.COL_LONG, d_nLogonLocked, d_nLogonLocked.Length, len,
                "a.L_WrongCount", UDBClient.DefColType.COL_LONG, d_nWrongCount, d_nWrongCount.Length, len,
                "a.C_MustChgPwd", UDBClient.DefColType.COL_CHAR, m_szMustChangePwd, m_szMustChangePwd.Length, len,
                "a.C_UdatePassword", UDBClient.DefColType.COL_CHAR, modifyPasswdDate, modifyPasswdDate.Length, len,
                "a.C_LogonDateTime", UDBClient.DefColType.COL_CHAR, lastLogonTime, lastLogonTime.Length, len,
                "b.C_Office", UDBClient.DefColType.COL_VCHAR, officeCode, officeCode.Length, l_officeCode,
                "b.C_Post", UDBClient.DefColType.COL_VCHAR, postCode, postCode.Length, l_postCode,
                "b.C_Authority", UDBClient.DefColType.COL_CHAR, authCode, authCode.Length, l_authCode,
                "c.L_MgrScope", UDBClient.DefColType.COL_LONG, d_mgrScope, longSize, len,
                "c.L_MntMgr", UDBClient.DefColType.COL_LONG, d_MntMgr, longSize, len,
                "c.L_MntClient", UDBClient.DefColType.COL_LONG, d_MntClient, longSize, len,
                "c.L_MntTerminal", UDBClient.DefColType.COL_LONG, d_MntTerminal, longSize, len,
                "c.L_MntAuthLog", UDBClient.DefColType.COL_LONG, d_MntAuthLog, longSize, len,
                "c.L_MntEvent", UDBClient.DefColType.COL_LONG, d_MntEvent, longSize, len,
                "c.L_TmnMgr", UDBClient.DefColType.COL_LONG, d_TmnMgr, longSize, len,
                "c.L_TmnAdd", UDBClient.DefColType.COL_LONG, d_TmnAdd, longSize, len,
                "c.L_TmnMod", UDBClient.DefColType.COL_LONG, d_TmnMod, longSize, len,
                "c.L_TmnDel", UDBClient.DefColType.COL_LONG, d_TmnDel, longSize, len,
                "c.L_TmnUpgrade", UDBClient.DefColType.COL_LONG, d_TmnUpgrade, longSize, len,
                "c.L_TmnOption", UDBClient.DefColType.COL_LONG, d_TmnOption, longSize, len,
                "c.L_TmnAdmin", UDBClient.DefColType.COL_LONG, d_TmnAdmin, longSize, len,
                "c.L_TmnSendFile", UDBClient.DefColType.COL_LONG, d_TmnSendFile, longSize, len,
                "c.L_EmpMgr", UDBClient.DefColType.COL_LONG, d_EmpMgr, longSize, len,
                "c.L_EmpAdd", UDBClient.DefColType.COL_LONG, d_EmpAdd, longSize, len,
                "c.L_EmpMod", UDBClient.DefColType.COL_LONG, d_EmpMod, longSize, len,
                "c.L_EmpDel", UDBClient.DefColType.COL_LONG, d_EmpDel, longSize, len,
                "c.L_EmpSendTerminal", UDBClient.DefColType.COL_LONG, d_EmpSendTerminal, longSize, len,
                "c.L_EmpTerminalMng", UDBClient.DefColType.COL_LONG, d_EmpTerminalMng, longSize, len,
                "c.L_EmpRegAdmin", UDBClient.DefColType.COL_LONG, d_EmpRegAdmin, longSize, len,
                "c.L_VstMgr", UDBClient.DefColType.COL_LONG, d_VstMgr, longSize, len,
                "c.L_VstAdd", UDBClient.DefColType.COL_LONG, d_VstAdd, longSize, len,
                "c.L_VstMod", UDBClient.DefColType.COL_LONG, d_VstMod, longSize, len,
                "c.L_VstDel", UDBClient.DefColType.COL_LONG, d_VstDel, longSize, len,
                "c.L_BlckMgr", UDBClient.DefColType.COL_LONG, d_BlckMgr, longSize, len,
                "c.L_BlckChange", UDBClient.DefColType.COL_LONG, d_BlckChange, longSize, len,
                "c.L_BlckRelease", UDBClient.DefColType.COL_LONG, d_BlckRelease, longSize, len,
                "c.L_BlckDel", UDBClient.DefColType.COL_LONG, d_BlckDel, longSize, len,
                "c.L_BlckMod", UDBClient.DefColType.COL_LONG, d_BlckMod, longSize, len,
                "c.L_AccMgr", UDBClient.DefColType.COL_LONG, d_AccMgr, longSize, len,
                "c.L_AccSet", UDBClient.DefColType.COL_LONG, d_AccSet, longSize, len,
                "c.L_MapMgr", UDBClient.DefColType.COL_LONG, d_MapMgr, longSize, len,
                "c.L_MapSet", UDBClient.DefColType.COL_LONG, d_MapSet, longSize, len,
                "c.L_TnaMgr", UDBClient.DefColType.COL_LONG, d_TnaMgr, longSize, len,
                "c.L_TnaSet", UDBClient.DefColType.COL_LONG, d_TnaSet, longSize, len,
                "c.L_TnaSpecial", UDBClient.DefColType.COL_LONG, d_TnaSpecial, longSize, len,
                "c.L_TnaWork", UDBClient.DefColType.COL_LONG, d_TnaWork, longSize, len,
                "c.L_TnaOutState", UDBClient.DefColType.COL_LONG, d_TnaOutState, longSize, len,
                "c.L_TnaOutExcRecord", UDBClient.DefColType.COL_LONG, d_TnaOutExcRecord, longSize, len,
                "c.L_TnaSummary", UDBClient.DefColType.COL_LONG, d_TnaSummary, longSize, len,
                "c.L_TnaSendResult", UDBClient.DefColType.COL_LONG, d_TnaSendResult, longSize, len,
                "c.L_TnaDelData", UDBClient.DefColType.COL_LONG, d_TnaDelData, longSize, len,
                "c.L_MealMgr", UDBClient.DefColType.COL_LONG, d_MealMgr, longSize, len,
                "c.L_MealOutRecord", UDBClient.DefColType.COL_LONG, d_MealOutRecord, longSize, len,
                "c.L_MealDelData", UDBClient.DefColType.COL_LONG, d_MealDelData, longSize, len,
                "c.L_MealOutDept", UDBClient.DefColType.COL_LONG, d_MealOutDept, longSize, len,
                "c.L_MealOutPerson", UDBClient.DefColType.COL_LONG, d_MealOutPerson, longSize, len,
                "c.L_MealSet", UDBClient.DefColType.COL_LONG, d_MealSet, longSize, len,
                "c.L_LogMgr", UDBClient.DefColType.COL_LONG, d_LogMgr, longSize, len,
                "c.L_LogOutRecord", UDBClient.DefColType.COL_LONG, d_LogOutRecord, longSize, len,
                "c.L_LogDelRecord", UDBClient.DefColType.COL_LONG, d_LogDelRecord, longSize, len,
                "c.L_DataBackup", UDBClient.DefColType.COL_LONG, d_DataBackup, longSize, len,
                "c.L_SetMgr", UDBClient.DefColType.COL_LONG, d_SetMgr, longSize, len,
                "c.L_SetLocal", UDBClient.DefColType.COL_LONG, d_SetLocal, longSize, len,
                "c.L_SetServer", UDBClient.DefColType.COL_LONG, d_SetServer, longSize, len,
                "c.L_SetPwd", UDBClient.DefColType.COL_LONG, d_SetPwd, longSize, len,
                "c.L_SetMail", UDBClient.DefColType.COL_LONG, d_SetMail, longSize, len,
                "c.L_SetWork", UDBClient.DefColType.COL_LONG, d_SetWork, longSize, len,
                "c.L_SetEtc", UDBClient.DefColType.COL_LONG, d_SetEtc, longSize, len,
                "c.L_SetRegInfo", UDBClient.DefColType.COL_LONG, d_SetRegInfo, longSize, len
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

                if (Common.GetString(authCode, 0, BitConverter.ToInt32(l_authCode, 0)).Equals(Global.NONE_DEFINED)) // 일반 사용자
                {
                    m_dbFunc.DBSaveClientLog(UID, logonType, 2, Global.LocalIpAddress);
                    MessageBox.Show("Unauthorized log on. Please check admin's ID");

                    //SaveLogonHistory(false);
                    txtUserID.Focus();

                }
                else // 관리자 ==> 비밀번호 체크
                {
                    if (Convert.ToBoolean(BitConverter.ToInt32(d_nLogonLocked, 0)))
                    {
                        MessageBox.Show(MultiLanguage.GetText(MultiLanUnique.TDS_LOCKED_ACCOUNT));
                        //SaveLogonHistory(false);
                        return false;
                    }

                    bool isPw = true;
                    if (isPw)
                    {
                        if (SystemConfig.PwdConfig.szUpperLowerSame.Equals("Y"))
                        {
                            if (txtUserPwd.Text.ToUpper() == strRemotePwd.ToUpper())
                                bIsValid = true;
                            else
                                bIsValid = false;
                        }
                        else
                        {
                            if (txtUserPwd.Text == strRemotePwd)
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
                            m_dbFunc.DBSaveClientLog(UID, logonType, 2, Global.LocalIpAddress);
                            MessageBox.Show("The remote access password is not set.");
                            txtUserID.Focus();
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

                        if (IsFirstLogon() && SystemConfig.PwdConfig.szFirstChgPW == "Y")
                            SystemConfig.LogonInfo.bChangePasswd = true;

                        SystemConfig.LogonInfo.uid = UID;
                        SystemConfig.LogonInfo.sName = strName;
                        SystemConfig.LogonInfo.cOffice = Common.GetString(officeCode, 0, BitConverter.ToInt32(l_officeCode, 0));
                        SystemConfig.LogonInfo.cPost = Common.GetString(postCode, 0, BitConverter.ToInt32(l_postCode, 0));
                        SystemConfig.LogonInfo.sLastLogonTime = Common.GetString(lastLogonTime, 0, BitConverter.ToInt32(l_lastLogonTime, 0));

                        SystemConfig.LogonInfo.sLastLogonTime = Common.GetString(lastLogonTime);
                        SystemConfig.LogonInfo.auth = new AuthorityItem();

                        SystemConfig.LogonInfo.auth.mgrScope = BitConverter.ToInt32(d_mgrScope, 0);

                        SystemConfig.LogonInfo.auth.MonitorMgr = BitConverter.ToInt32(d_MntMgr, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Monitor_client = BitConverter.ToInt32(d_MntClient, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Monitor_terminal = BitConverter.ToInt32(d_MntTerminal, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Monitor_authLog = BitConverter.ToInt32(d_MntAuthLog, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Monitor_event = BitConverter.ToInt32(d_MntEvent, 0) > 0 ? true : false;

                        SystemConfig.LogonInfo.auth.TerminalMgr = BitConverter.ToInt32(d_TmnMgr, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Terminal_add = BitConverter.ToInt32(d_TmnAdd, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Terminal_mod = BitConverter.ToInt32(d_TmnMod, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Terminal_del = BitConverter.ToInt32(d_TmnDel, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Terminal_upgrade = BitConverter.ToInt32(d_TmnUpgrade, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Terminal_option = BitConverter.ToInt32(d_TmnOption, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Terminal_admin = BitConverter.ToInt32(d_TmnAdmin, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Terminal_sendfile = BitConverter.ToInt32(d_TmnSendFile, 0) > 0 ? true : false;

                        SystemConfig.LogonInfo.auth.EmployeeMgr = BitConverter.ToInt32(d_EmpMgr, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Emp_add = BitConverter.ToInt32(d_EmpAdd, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Emp_mod = BitConverter.ToInt32(d_EmpMod, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Emp_del = BitConverter.ToInt32(d_EmpDel, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Emp_send = BitConverter.ToInt32(d_EmpSendTerminal, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Emp_terminalMgm = BitConverter.ToInt32(d_EmpTerminalMng, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Emp_regAdmin = BitConverter.ToInt32(d_EmpRegAdmin, 0) > 0 ? true : false;

                        SystemConfig.LogonInfo.auth.VisitorMgr = BitConverter.ToInt32(d_VstMgr, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Visitor_add = BitConverter.ToInt32(d_VstAdd, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Visitor_mod = BitConverter.ToInt32(d_VstMod, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Visitor_del = BitConverter.ToInt32(d_VstDel, 0) > 0 ? true : false;

                        SystemConfig.LogonInfo.auth.BlacklistMgr = BitConverter.ToInt32(d_BlckMgr, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Blacklist_change = BitConverter.ToInt32(d_BlckChange, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Blacklist_release = BitConverter.ToInt32(d_BlckRelease, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Blacklist_del = BitConverter.ToInt32(d_BlckDel, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Blacklist_mod = BitConverter.ToInt32(d_BlckMod, 0) > 0 ? true : false;

                        SystemConfig.LogonInfo.auth.AccessMgr = BitConverter.ToInt32(d_AccMgr, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Access_set = BitConverter.ToInt32(d_AccSet, 0) > 0 ? true : false;

                        SystemConfig.LogonInfo.auth.MapMgr = BitConverter.ToInt32(d_MapMgr, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Map_set = BitConverter.ToInt32(d_MapSet, 0) > 0 ? true : false;

                        SystemConfig.LogonInfo.auth.TNAMgr = BitConverter.ToInt32(d_TnaMgr, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Tna_set = BitConverter.ToInt32(d_TnaSet, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Tna_special = BitConverter.ToInt32(d_TnaSpecial, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Tna_work = BitConverter.ToInt32(d_TnaWork, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Tna_outWorkState = BitConverter.ToInt32(d_TnaOutState, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Tna_outExceptRecord = BitConverter.ToInt32(d_TnaOutExcRecord, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Tna_summary = BitConverter.ToInt32(d_TnaSummary, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Tna_sendResult = BitConverter.ToInt32(d_TnaSendResult, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Tna_delData = BitConverter.ToInt32(d_TnaDelData, 0) > 0 ? true : false;

                        SystemConfig.LogonInfo.auth.MealMgr = BitConverter.ToInt32(d_MealMgr, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Meal_outRecord = BitConverter.ToInt32(d_MealOutRecord, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Meal_delData = BitConverter.ToInt32(d_MealDelData, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Meal_outDept = BitConverter.ToInt32(d_MealOutDept, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Meal_outPerson = BitConverter.ToInt32(d_MealOutPerson, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Meal_set = BitConverter.ToInt32(d_MealSet, 0) > 0 ? true : false;

                        SystemConfig.LogonInfo.auth.LogMgr = BitConverter.ToInt32(d_LogMgr, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Log_outRecord = BitConverter.ToInt32(d_LogOutRecord, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Log_delRecord = BitConverter.ToInt32(d_LogDelRecord, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.DataBackup = BitConverter.ToInt32(d_DataBackup, 0) > 0 ? true : false;

                        SystemConfig.LogonInfo.auth.SetMgr = BitConverter.ToInt32(d_SetMgr, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Set_local = BitConverter.ToInt32(d_SetLocal, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Set_server = BitConverter.ToInt32(d_SetServer, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Set_pwd = BitConverter.ToInt32(d_SetPwd, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Set_mail = BitConverter.ToInt32(d_SetMail, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Set_work = BitConverter.ToInt32(d_SetWork, 0) > 0 ? true : false;
                        SystemConfig.LogonInfo.auth.Set_etc = BitConverter.ToInt32(d_SetEtc, 0) > 0 ? true : false;

                        SystemConfig.LogonInfo.auth.RegInfo = BitConverter.ToInt32(d_SetRegInfo, 0) > 0 ? true : false;

                        //SaveLogonHistory(true);
                        m_dbFunc.DBSaveClientLog(UID, logonType, 1, Global.LocalIpAddress);
                        //this.DialogResult = DialogResult.OK;
                        return true;
                    }
                    else
                    {
                        m_dbFunc.DBSaveClientLog(UID, logonType, 2, Global.LocalIpAddress);
                        MessageBox.Show("Log on failed. please check password");

                        //SaveLogonHistory(false);
                        txtUserPwd.Focus();

                        return false;
                    }
                }
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
            {
                m_dbFunc.DBSaveClientLog(UID, logonType, 2, Global.LocalIpAddress);
                MessageBox.Show("Log on failed. please check admin's ID");

                //SaveLogonHistory(false);
                txtUserID.Focus();
            }
            else
            {
                SetMsg(MsgType.Error, "[R:tUser, cAuthority] Fail to get Authority");
                m_dbFunc.DBSaveClientLog(UID, logonType, 2, Global.LocalIpAddress);
                //this.DialogResult = DialogResult.Cancel;

            }

            return false;
        }

        private int RestChangePasswdDay(string lastUDate)
        {
            if (lastUDate.Length != 14) return 0;

            DateTime dtLastUDate = Convert.ToDateTime(lastUDate);
            TimeSpan tsDiffDate = DateTime.Now - dtLastUDate;

            return SystemConfig.PwdConfig.nDayLimit - tsDiffDate.Hours;

        }

        private bool IsFirstLogon()
        {
            int UID = Convert.ToInt32(txtUserID.Text);

            byte[] uid = new byte[4];
            byte[] len = new byte[4];
            string strQuery = string.Format("WHERE L_UID ={0} and C_LogonSuccess='S'", UID);

            byte retVal = SocketManager.UDBClient.dbRecordRead("tLogonHistory", 1, strQuery,
                      "L_UID", UDBClient.DefColType.COL_LONG, uid, uid.Length, len
                      );
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                return false;
            }
            return true;
        }

        private bool CheckTextValidate()
        {

            if (string.IsNullOrEmpty(txtUserID.Text))
            {
                txtUserID.Focus();
                MessageBox.Show("Please enter the user id.");
                return false;
            }

            if (string.IsNullOrEmpty(txtUserPwd.Text))
            {
                txtUserPwd.Focus();
                MessageBox.Show("Please enter the user password.");
                return false;
            }
            return true;
        }


        private void SetMasterInfomation()
        {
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
            //SystemConfig.LogonInfo.auth.setEtc = true;
        }

        #endregion //////////////////////////////////////////////////////////// End Connection ////////////////////////////////////////////////////////////

        #region //////////////////////////////////////////////////////////// User ////////////////////////////////////////////////////////////

        private void SetListData()
        {
            List<User> users = SystemConfig.UserInfo.GetUsers(Global.USER_EMPLOYE, 1);

            //this.SafeInvoke(l => lsvUsers.BeginUpdate());

            int nCount = users.Count;

            ListViewItem[] lviArr = new ListViewItem[nCount];
            for (int i = 0; i < nCount; i++)
            {
                int uid = users[i].ID;

                // 이미 존재하는 아이디가 있는지 검사
                //int idx = -1;
                //this.SafeInvoke(l => idx = GetListItemWithID(userList[i].ID));
                //if (idx >= 0) continue;

                User usr = SystemConfig.UserInfo.GetUser(uid);
                Employee emp = SystemConfig.EmployeeInfo.GetEmployee(uid);

                if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
                {
                    //if (SystemConfig.LogonInfo.cOffice != emp.Office && SystemConfig.LogonInfo.cOffice != Global.NONE_DEFINED) continue;
                    if (SystemConfig.LogonInfo.cOffice != emp.Office && emp.Office != Global.NONE_DEFINED) continue;
                }
                else if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서
                {
                    if (SystemConfig.LogonInfo.cOffice != emp.Office && emp.Office != Global.NONE_DEFINED) continue;
                    if (SystemConfig.LogonInfo.cPost != emp.Post && emp.Post != Global.NONE_DEFINED) continue;
                }


                ListViewItem lvi = new ListViewItem("", users[i].ID.ToString());
                lvi.Name = users[i].ID.ToString();
                lvi.SubItems.Add(users[i].ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                lvi.SubItems.Add(users[i].Name);
                lvi.SubItems.Add(users[i].Unique);
                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AntiPassbackInfo, users[i].PassbackStatus));
                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.BranchInfo, emp.Office));
                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo, emp.Post));
                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.StaffInfo, emp.Staff));
                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AuthorityInfo, emp.Authority));
                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AccessInfo, users[i].AccessGroup));

                int nFingerCount = 0, nCardCount = 0, nFaceCount = 0;
                //nCardCount = SystemConfig.UserCardInfo.GetUserCardList(users[i].ID).Count;
                //DBFunction dbFunc = new DBFunction();
                nCardCount = m_dbFunc.GetUserCard(users[i].ID).Count;

                // 지문 카운트               
                //if (usrfinger == null)
                //{
                //    nFingerCount = 0;
                //}
                //else
                //{
                //    UCBioAPI.Type.FIR_TEXTENCODE tFir = new UCBioAPI.Type.FIR_TEXTENCODE();
                //    tFir.IsWideChar = usrfinger.IsWideChar == 0 ? false : true;
                //    tFir.TextFIR = Common.GetString(usrfinger.TextFIR, 0, usrfinger.TextFirSize);
                //    UCBioAPI.Type.INPUT_FIR inFir = new UCBioAPI.Type.INPUT_FIR();
                //    inFir.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                //    inFir.InputFIR.TextFIR = tFir;
                //    UCBioAPI.Export.EXPORT_DATA pExportData = new UCBioAPI.Export.EXPORT_DATA();
                //    UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                //    export.FIRToTemplate(inFir, out pExportData, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE400);
                //    nFingerCount = pExportData.FingerNum;
                //}
               
                //지문 갯수
                lvi.SubItems.Add(usr.FingerCount.ToString());

                // 카드 개수

                lvi.SubItems.Add(nCardCount.ToString());

                // 얼굴 개수

                //lvi.SubItems.Add(nFaceCount.ToString());
                lvi.SubItems.Add(usr.FaceCount.ToString());


                //if (nFingerCount == 0 && nCardCount == 0 && nFaceCount == 0)
                if (usr.FingerCount == 0 && nCardCount == 0 && usr.FaceCount == 0)
                    lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.NoAuthUserListColor);  //Color.Red;

                // Row Color
                //if (m_isEventLine) //(this.lsvUsers.Items.Count % 2 == 0)//짝수인경우
                //{
                //    lvi.BackColor = SystemColors.GradientInactiveCaption;
                //    m_isEventLine = false;
                //}
                //else
                //{
                //    lvi.BackColor = Color.WhiteSmoke;
                //    m_isEventLine = true;
                //}
                 

                lviArr[i] = lvi;

                //this.SafeInvoke(l => lsvUsers.Items.Add(lvi));
                //this.SafeInvoke(l => lsvUsers.AddItem(lvi));

                //if (i % 1000 == 0)
                //{
                //    this.SafeInvoke(l => lsvUsers.EndUpdate());
                //    this.SafeInvoke(l => lsvUsers.Items[lsvUsers.Items.Count - 1].EnsureVisible());
                //    this.SafeInvoke(l => lsvUsers.Refresh());
                //    this.SafeInvoke(l => lsvUsers.BeginUpdate());
                //}
            }
            lsvUsers.Items.AddRange(lviArr);
            //lsvUsers.EndUpdate();

        }
        */

        private void btnAdd_Click(object sender, EventArgs e)
        {
            /* in UNIS
            if (!SystemConfig.LogonInfo.auth.Emp_add)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_ADD_USER));
                return;
            }

            SystemConfig.UserInfo.Sort();

            m_usrDlg = new InfoEmployeeFm(JOB.PROC_INSERT);
            m_usrDlg.onUpdate += new InfoEmployeeFm.UpdateDelegate(addDlg_onUpdate);
            m_usrDlg.ShowDialog();
            m_usrDlg.onUpdate -= new InfoEmployeeFm.UpdateDelegate(addDlg_onUpdate);

            SystemConfig.UserInfo.Sort();
             * */
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            /* in UNIS
            if (!SystemConfig.LogonInfo.auth.Emp_del)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_DELETE_USER));
                return;
            }


            CodeNames cns = new CodeNames();
            for (int i = 0; i < lsvUsers.Items.Count; i++)
            {
                if (lsvUsers.Items[i].Checked)
                    cns.Add(lsvUsers.Items[i].SubItems[1].Text, "");
            }

            m_delfm = new DeleteConfirmFm(MainClassType.Employee, cns);

            m_delfm.onDelete += new DeleteConfirmFm.DeleteDelegate(dletefm_onDelete);
            m_delfm.ShowDialog(this);
            m_delfm.onDelete -= new DeleteConfirmFm.DeleteDelegate(dletefm_onDelete);
             * 
             * */
        }

        private void lsvUsers_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            /* in UNIS
            if (!SystemConfig.LogonInfo.auth.Emp_mod)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_MOD_USER));
                return;
            }

            if (lsvUsers.SelectedItems.Count < 1) return;
            int uid = Convert.ToInt32(lsvUsers.SelectedItems[0].SubItems[1].Text);
            if (uid < 0) return;

            m_usrDlg = new InfoEmployeeFm(JOB.PROC_MODIFY);
            m_usrDlg.onUpdate += new InfoEmployeeFm.UpdateDelegate(upDlg_onUpdate);
            m_usrDlg.UserID = uid;
            m_usrDlg.ShowDialog(this);
             * */
        }

        /* in UNIS
        void addDlg_onUpdate(JOB info, int uid)
        {
            if (info != JOB.PROC_INSERT) return;

            InsertUserViewItemWithID(uid);
        }

        public void InsertUserViewItemWithID(int uid)
        {
            //DBFunction dbFunc = new DBFunction();
            User user = SystemConfig.UserInfo.GetUser(uid);
            if (user == null)
            {
                user = m_dbFunc.GetUser(uid);
                SystemConfig.UserInfo.Add(user);
            }
            Employee emp = SystemConfig.EmployeeInfo.GetEmployee(uid);
            if (emp == null)
            {
                emp = m_dbFunc.GetEmployee(uid);
                SystemConfig.EmployeeInfo.Add(emp);
            }

            //List<UserCard> usrCards = SystemConfig.UserCardInfo.GetUserCardList(uid);
            //if (usrCards == null || usrCards.Count == 0)
            //{
            //    usrCards = dbFunc.GetUserCard(uid);
            //    SystemConfig.UserCardInfo.Add(usrCards);
            //}

            ListViewItem lvi = new ListViewItem("", user.ID.ToString());
            lvi.Name = user.ID.ToString();
            lvi.SubItems.Add(user.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
            lvi.SubItems.Add(user.Name);
            lvi.SubItems.Add(user.Unique);
            lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AntiPassbackInfo, user.PassbackStatus));
            lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.BranchInfo, emp.Office));
            lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo, emp.Post));
            lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.StaffInfo, emp.Staff));
            lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AuthorityInfo, emp.Authority));
            lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.AccessInfo, user.AccessGroup));

            int nFingerCount = 0, nCardCount = 0, nFaceCount = 0;
            nCardCount = m_dbFunc.GetUserCard(user.ID).Count;  //nCardCount = SystemConfig.UserCardInfo.GetUserCardList(user.ID).Count;

            // 지문 카운트            
            UserFinger usrFinger = m_dbFunc.GetUserFinger(uid);

            //if (usrFinger == null || usrFinger.TextFIR == null)
            if (usrFinger != null && !string.IsNullOrEmpty(usrFinger.strTextFIR))
            {
                UCBioAPI.Type.FIR_TEXTENCODE tFir = new UCBioAPI.Type.FIR_TEXTENCODE();
                tFir.IsWideChar = usrFinger.IsWideChar == 0 ? false : true;
                tFir.TextFIR = usrFinger.strTextFIR;// Common.GetString(usrFinger.TextFIR, 0, usrFinger.TextFirSize);
                UCBioAPI.Type.INPUT_FIR inFir = new UCBioAPI.Type.INPUT_FIR();
                inFir.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                inFir.InputFIR.TextFIR = tFir;
                UCBioAPI.Export.EXPORT_DATA pExportData = new UCBioAPI.Export.EXPORT_DATA();
                UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                export.FIRToTemplate(inFir, out pExportData, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE400);
                user.FingerCount = nFingerCount = pExportData.FingerNum;

                //if (m_colLst.Contains("TDS_FINGERPRINT_COUNT"))
                //    lvi.SubItems.Add(nFingerCount.ToString());

                // 지문 정보 읽어서 리스트 추가하자(유사지문 체크위해 로그온 사용자 범위아니라도 모두 추가함)
                if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == true)
                {
                    UCBioAPI.FastSearch.FP_INFO[] sampleInfo;
                    Global.BioAPI_fastSearch.AddFIR(inFir, (uint)usrFinger.ID, out sampleInfo);
                }
            }

            // 얼굴 개수            
            UserFace usrFace = m_dbFunc.GetUserFace(uid);

            if (usrFace != null && usrFace.Face != null)
            {
                byte[] bArr = new byte[4];
                Common.memcpy(bArr, 0, usrFace.Face, 8, 4);
                nFaceCount = BitConverter.ToInt32(bArr, 0);
            }

            if (nFingerCount == 0 && nCardCount == 0 && nFaceCount == 0)
                lvi.ForeColor = Common.GetColor(SystemConfig.RemoteConfig.General.NoAuthUserListColor); // Color.Red;

            lsvUsers.Items.Insert(0, lvi);

        }

        void dletefm_onDelete(int uid, bool isSucces)
        {
            if (!isSucces) return;

            DeleteUserViewItemWithID(uid);
        }

        public void DeleteUserViewItemWithID(int uid)
        {
            int nindex = GetUserListItemWithID(uid);
            if (nindex >= 0)
            {
                lsvUsers.Items[nindex].Remove();
            }

            if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch == true)
            {
                Global.BioAPI_fastSearch.RemoveUser((uint)uid);
            }
        }

        void upDlg_onUpdate(JOB info, int uid)
        {
            if (info != JOB.PROC_MODIFY) return;

            ModifyUserViewItemWithID(uid);
        }

        public void ModifyUserViewItemWithID(int uid)
        {
            User user = SystemConfig.UserInfo.GetUser(uid);
            Employee emp = SystemConfig.EmployeeInfo.GetEmployee(uid);


            UserFinger usrFinger = null;
            UserFace usrFace = null;
            if (true)//isFPAndFAUp)
            {
                //DBFunction dbFunc = new DBFunction();
                usrFinger = m_dbFunc.GetUserFinger(uid);
                usrFace = m_dbFunc.GetUserFace(uid);
            }

            int colIndex = 1;
            int index = GetUserListItemWithID(uid);
            if (index > -1)
            {
                lsvUsers.Items[index].SubItems[colIndex++].Text = user.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                lsvUsers.Items[index].SubItems[colIndex++].Text = user.Name;
                lsvUsers.Items[index].SubItems[colIndex++].Text = user.Unique;
                lsvUsers.Items[index].SubItems[colIndex++].Text = Common.GetCodeNameString(SystemConfig.AntiPassbackInfo, user.PassbackStatus);
                lsvUsers.Items[index].SubItems[colIndex++].Text = Common.GetCodeNameString(SystemConfig.BranchInfo, emp.Office);
                lsvUsers.Items[index].SubItems[colIndex++].Text = Common.GetCodeNameString(SystemConfig.DepartmentInfo, emp.Post);
                lsvUsers.Items[index].SubItems[colIndex++].Text = Common.GetCodeNameString(SystemConfig.StaffInfo, emp.Staff);
                lsvUsers.Items[index].SubItems[colIndex++].Text = Common.GetCodeNameString(SystemConfig.AuthorityInfo, emp.Authority);
                lsvUsers.Items[index].SubItems[colIndex++].Text = Common.GetCodeNameString(SystemConfig.AccessInfo, user.AccessGroup);
            }
            else
            {
                addDlg_onUpdate(JOB.PROC_INSERT, uid);
                return;
            }
        }

        private int GetUserListItemWithID(int id)
        {
            int nCount = lsvUsers.Items.Count;
            for (int i = 0; i < nCount; i++)
            {
                if (Convert.ToInt32(lsvUsers.Items[i].SubItems[1].Text) == id)
                    return i;

            }
            return -1;
        }
        #endregion //////////////////////////////////////////////////////////// End User ////////////////////////////////////////////////////////////
      

        #region //////////////////////////////////////////////////////////// Terminal ////////////////////////////////////////////////////////////
        */
        private void btnAddTerminal_Click(object sender, EventArgs e)
        {
            /* in UNIS
            if (!SystemConfig.LogonInfo.auth.Terminal_add)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_ADD_TERMINAL));
                return;
            }

            InfoTerminalFm dlg = new InfoTerminalFm(JOB.PROC_INSERT);
            dlg.onUpdate += new InfoTerminalFm.UpdateDelegate(terminal_itf_onUpdate);
            dlg.ShowDialog(this);
             * */
        }

        private void btnDelTerminal_Click(object sender, EventArgs e)
        {
            /* in UNIS
            if (!SystemConfig.LogonInfo.auth.Terminal_del)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_DELETE_TERMINAL));
                return;
            }

            if (trvTerminal.SelectedNode.Level == 0) return;
            //if (trvTerminal.SelectedNode.Nodes.Count < 1) return;

            string strID = trvTerminal.SelectedNode.Text.Split(' ')[0];
            if (strID.Trim() == "****") return;
            CodeNames cns = new CodeNames();
            cns.Add(strID, "");

            //for (int i = 0; i < lsvTerminal.Items.Count; i++)
            //{
            //    if (lsvTerminal.Items[i].Checked)
            //        cns.Add(lsvTerminal.Items[i].SubItems[1].Text, "");
            //}

            DeleteConfirmFm dletefm = new DeleteConfirmFm(MainClassType.Terminal, cns);
            dletefm.onDelete += new DeleteConfirmFm.DeleteDelegate(terminal_dletefm_onDelete);
            dletefm.ShowDialog(this);
             * */
             
        }

        private void trvTerminal_MouseClick(object sender, MouseEventArgs e)
        {
            /* in UNIS
            Point Position = new Point(0, 0);
            Position.X = e.X;
            Position.Y = e.Y;
            TreeNode clickNode = this.trvTerminal.GetNodeAt(Position);
            trvTerminal.SelectedNode = clickNode;

            if (trvTerminal.SelectedNode.Level < 1) return;

            if (!SystemConfig.LogonInfo.auth.Terminal_mod) return;

            TreeNode node = trvTerminal.SelectedNode; //node.Index
            string tid = node.Text.Remove(SystemConfig.ServerConfig.tidCipher);

            Terminal t = SystemConfig.TerminalInfo.GetTerminal(Convert.ToInt32(tid));
            if (t == null) return;

            txtID.Text = t.ID.ToString();
            txtName.Text = t.Name;
            txtIP.Text = t.IPAddr;
            txtVersion.Text = t.Version;
            if (t.Type == (int)TerminalType.NORMAL) txtType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NORMAL);
            else if (t.Type == (int)TerminalType.MCP040) txtType.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONTROLLER);
            else if (t.Type == (int)TerminalType.DUMMY) txtType.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DUMMY_READER);
            */
        }

        private void trvTerminal_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            /* in UNIS
            if (trvTerminal.SelectedNode.Level < 1) return;
            if (e.Button == MouseButtons.Right) return;

            if (!SystemConfig.LogonInfo.auth.Terminal_mod) return;

            TreeNode node = trvTerminal.SelectedNode; //node.Index
            string tid = node.Text.Remove(SystemConfig.ServerConfig.tidCipher);

            InfoTerminalFm dlg = new InfoTerminalFm(JOB.PROC_MODIFY);
            dlg.onUpdate += new InfoTerminalFm.UpdateDelegate(itf_onUpdate);
            dlg.TID = Convert.ToInt32(tid);
            dlg.ShowDialog(this);

            
            //ShowTerminalDetailFm showDetailFm = new ShowTerminalDetailFm(Convert.ToInt32(tid));
            //showDetailFm.Show();
            */
        }

        /* in UNIS
        void terminal_itf_onUpdate(JOB type, int tid)
        {
            SetTerminalStatus(type, tid, "", new Terminal_state(), null, null, null);


            //if (onUpdateTerminalMonitor != null)
            //    onUpdateTerminalMonitor(type, tid, "");
        }

        void terminal_dletefm_onDelete(int tid, bool isSucces)
        {
            if (!isSucces) return;

            SetTerminalStatus(JOB.PROC_DELETE, tid, "", new Terminal_state(), "", "", "");

        }

        void itf_onUpdate(JOB type, int tid)
        {
            SetTerminalStatus(type, tid, "", new Terminal_state(), null, null, null);


            //if (onUpdateTerminalMonitor != null)
            //    onUpdateTerminalMonitor(type, tid, "");
        }

        private void InitTreeview()
        {
            //lblRefresh.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REFRESH);

            //this.SafeInvoke(l => trvTerminal.Nodes.Clear());
            trvTerminal.Nodes.Clear();

            foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
            {
                InsertTerminal(t);
            }

            trvTerminal.ExpandAll();
            trvTerminal.Sort();

            SocketFunction m_socketFun = new SocketFunction();
            m_socketFun.SendRequireTerminalInfo();

        }

        private void InsertTerminal(Terminal t)
        {
            string strOffice = Common.GetCodeNameString(SystemConfig.BranchInfo, t.Office);

            if (!trvTerminal.Nodes.ContainsKey(t.Office))
                trvTerminal.Nodes.Add(t.Office, strOffice);

            int index = trvTerminal.Nodes.IndexOfKey(t.Office);

            string terminal = string.Format("{0} {1}", t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), t.Name);
            trvTerminal.Nodes[index].Nodes.Add(t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), terminal);
            int nSubNodeIdx = trvTerminal.Nodes[index].Nodes.IndexOfKey(t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
            if (false)//t.Status > 0)
            {
                trvTerminal.Nodes[index].Nodes[nSubNodeIdx].ImageIndex = (int)TerminalStatusIcon.Connect;
                trvTerminal.Nodes[index].Nodes[nSubNodeIdx].SelectedImageIndex = (int)TerminalStatusIcon.Connect;
            }
            else
            {
                trvTerminal.Nodes[index].Nodes[nSubNodeIdx].ImageIndex = (int)TerminalStatusIcon.Disconnect;
                trvTerminal.Nodes[index].Nodes[nSubNodeIdx].SelectedImageIndex = (int)TerminalStatusIcon.Disconnect;
            }

            // 스크롤 Visible 여부 검토
            //trvTerminal.Height = (trvTerminal.GetNodeCount(true) + 1) * 20;
            //if (trvTerminal.Height + 33 < pnlTreeView.Height)
            //{
            //    trvTerminal.Height = pnlTreeView.Height - 33;
            //    trvTerminal.Width = pnlTreeView.Width;

            //    vScrollbar.Visible = false;
            //}
            //else
            //{
            //    vScrollbar.Minimum = 0;
            //    vScrollbar.Maximum = this.pnlTreeView.DisplayRectangle.Height;
            //    vScrollbar.LargeChange = vScrollbar.Maximum / vScrollbar.Height + this.pnlTreeView.Height;
            //    vScrollbar.SmallChange = 15;
            //    vScrollbar.Value = Math.Abs(this.pnlTreeView.AutoScrollPosition.Y);

            //    vScrollbar.Visible = true;
            //}
        }

        public void UpdateAllTerminalStatus(TerminalStatusIcon state)
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_terminal)
                return;

            for (int i = 0; i < trvTerminal.Nodes.Count; i++)
            {
                for (int j = 0; j < trvTerminal.Nodes[i].Nodes.Count; j++)
                {
                    trvTerminal.Nodes[i].Nodes[j].ImageIndex = (int)state;
                    trvTerminal.Nodes[i].Nodes[j].SelectedImageIndex = (int)state;
                }
            }
        }

        public void UpdateTerminalStatus(int tid, uint state, string strIP, string ver, string macAddr)
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_terminal)
                return;

            Terminal_status_2 ts2 = new Terminal_status_2();
            ts2.nTS = state;
            Terminal_state ts = ts2.GetTerminalStatus();
            UpdateTerminalStatus(tid, ts, strIP, ver, macAddr);
        }

        public void UpdateTerminalStatus(int tid, Terminal_state ts, string strIP, string ver, string macAddr)
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_terminal)
                return;

            int imgIndex = 0;

            Terminal curTerminal = SystemConfig.TerminalInfo.GetTerminal(tid);
            if (curTerminal == null) return;

            if (!string.IsNullOrEmpty(strIP))
                curTerminal.IPAddr = strIP;
            //if (!string.IsNullOrEmpty(ver))
            //    curTerminal.Version = ver;
            if (!string.IsNullOrEmpty(macAddr))
                curTerminal.MacAddr = macAddr;

            if (ts.conn == 0) // 단절
            {
                imgIndex = (int)TerminalStatusIcon.Disconnect;
                SetMsg(MsgType.Infomation, string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_DISCONNECT), tid));

                curTerminal.Status = 0;
                SystemConfig.TerminalInfo.Update(curTerminal);
            }
            else // 연결된 상태
            {
                curTerminal.Status = 2;
                curTerminal.TerminalStatus = ts;

                if (ts.fire == 1) // 화재
                {
                    imgIndex = (int)TerminalStatusIcon.Fire;
                    SetMsg(MsgType.Infomation, string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_FIRE), tid));
                }
                else if (ts.panic == 1) // 패닉
                {
                    imgIndex = (int)TerminalStatusIcon.Panic;
                    SetMsg(MsgType.Infomation, string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_PANIC), tid));
                }
                else if (ts.crisis == 1) // 비상
                {
                    imgIndex = (int)TerminalStatusIcon.Crisis;
                    SetMsg(MsgType.Infomation, string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_CRISIS), tid));
                }
                else if (ts.door == 3) // 침입
                {
                    if (SystemConfig.RemoteConfig.AlarmPopup.DoorPick) //알람처리
                    {
                        imgIndex = (int)TerminalStatusIcon.DoorPick;
                        SetMsg(MsgType.Infomation, string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_DOOR_PICK), tid));
                    }
                    else // 알람 미처리 ==> 단순 문열림
                    {
                        imgIndex = (int)TerminalStatusIcon.Open;
                        SetMsg(MsgType.Infomation, string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_DOORS_OPEN), tid));
                    }
                }
                else if (ts.cover == 1 && SystemConfig.RemoteConfig.AlarmPopup.CoverOpen) // 커버열림
                {
                    imgIndex = (int)TerminalStatusIcon.Cover;
                    SetMsg(MsgType.Infomation, string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_COVER_OPEN), tid));
                }
                else if (ts.door == 4) // 방치
                {
                    if (SystemConfig.RemoteConfig.AlarmPopup.NotClose) //알람처리
                    {
                        imgIndex = (int)TerminalStatusIcon.NotClose;
                        SetMsg(MsgType.Infomation, string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_NOT_CLOSE), tid));
                    }
                    else // 알람 미처리 ==> 단순 문열림
                    {
                        imgIndex = (int)TerminalStatusIcon.Open;
                        SetMsg(MsgType.Infomation, string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_DOORS_OPEN), tid));
                    }
                }
                else if (ts.dlock == 1 && SystemConfig.RemoteConfig.AlarmPopup.LockError) // 락 고장
                {
                    imgIndex = (int)TerminalStatusIcon.LockError;
                    SetMsg(MsgType.Infomation, string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_LOCK_ERROR), tid));
                }
                else if (ts.tlock == 1) // 단말 잠김
                {
                    imgIndex = (int)TerminalStatusIcon.TLock;
                    SetMsg(MsgType.Infomation, string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_LOCKED), tid));
                }
                else if (ts.tlock == 2) // 단말 폐쇄
                {
                    imgIndex = (int)TerminalStatusIcon.Shutdown;
                    SetMsg(MsgType.Infomation, string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_SHUTDOWN), tid));
                }
                else if (ts.extnal1 == 1) // 외부 접점 1
                {
                    imgIndex = (int)TerminalStatusIcon.Check;
                    SetMsg(MsgType.Infomation, string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_EXTNAL_SIGN), tid));
                }
                else if (ts.extnal2 == 1) // 외부 접점 2
                {
                    imgIndex = (int)TerminalStatusIcon.Check;
                    SetMsg(MsgType.Infomation, string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_EXTNAL_SIGN), tid));
                }
                else if (ts.extnal3 == 1) // 외부 접점 3
                {
                    imgIndex = (int)TerminalStatusIcon.Check;
                    SetMsg(MsgType.Infomation, string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_EXTNAL_SIGN), tid));
                }
                else if (ts.extnal4 == 1) // 외부 접점 4
                {
                    imgIndex = (int)TerminalStatusIcon.Check;
                    SetMsg(MsgType.Infomation, string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDC_EXTNAL_SIGN), tid));
                }
                else if (ts.door == 1) // 열림
                {
                    imgIndex = (int)TerminalStatusIcon.Open;
                    SetMsg(MsgType.Infomation, string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_OPEN), tid));
                }
                else if (ts.door == 0) // 닫힘 시정/해정 표시
                {
                    SetMsg(MsgType.Infomation, string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_CLOSE), tid));
                    if (ts.dopt == 0)
                    {
                        imgIndex = (int)TerminalStatusIcon.Close;
                    }
                    else
                    {
                        imgIndex = (int)TerminalStatusIcon.Unlock;
                    }
                }
                else if (ts.door == 2) // 미체크시 ==> 해정시 표시, 시정시는 연결
                {
                    SetMsg(MsgType.Infomation, string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_CONNECT), tid));
                    if (ts.dopt == 0)
                    {
                        imgIndex = (int)TerminalStatusIcon.Connect;
                        curTerminal.Status = 1;
                    }
                    else
                    {
                        imgIndex = (int)TerminalStatusIcon.Unlock;
                    }
                }
                else // 연결
                {
                    imgIndex = (int)TerminalStatusIcon.Connect;
                    SetMsg(MsgType.Infomation, string.Format("{0} (TID:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_CONNECT), tid));
                    curTerminal.Status = 1;
                }

                SystemConfig.TerminalInfo.Update(curTerminal);
            }

            for (int i = 0; i < trvTerminal.Nodes.Count; i++)
            {
                int index = trvTerminal.Nodes[i].Nodes.IndexOfKey(tid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                if (index >= 0)
                {
                    if (curTerminal.Type == (int)TerminalType.MCP040 && imgIndex != (int)TerminalStatusIcon.Disconnect && imgIndex != (int)TerminalStatusIcon.Cover)
                    {
                        imgIndex = (int)TerminalStatusIcon.Connect;
                    }

                    this.SafeInvoke(l =>
                    {
                        trvTerminal.Nodes[i].Nodes[index].ImageIndex = imgIndex;
                        trvTerminal.Nodes[i].Nodes[index].SelectedImageIndex = imgIndex;
                        trvTerminal.SelectedNode = trvTerminal.Nodes[i].Nodes[index];
                    });
                    break;
                }
            }

            // 위치 형상화
            //map.MapSignal.UpdateMapSignal(tid, ts);

        }

        public bool UpdateTerminalStatusForACU(int tid, uint state, int logClass, int logDetail) // 쓰지 않은 듯
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_terminal)
                return false;

            
                //bool fAlarm = true;
                //ACU_STATE	as; memset(&as, 0, sizeof(ACU_STATE));
                //as.state = state;

                //int		nItem;
                //char	strId[10];
                //CString	strTerminalName; strTerminalName = _T("");

                //strcpy(strId, Val2Str(tid, sc.tidCipher));
                //nItem = m_lcterminal.FindItemWithColumnID(TSL_TERMINAL, strId, LVFI_PARTIAL);
                //if(nItem < 0) return false; // 해당 단말기 없음

                //// 우선 순위별로 텍스트 및 아이콘 표시
                //long	nMode = LED_MODE_CONNECT;
                //CString	strState;


                //if(nItem < 0 || nMode < 0) return false;

                //// 단말기 리스트에는 연결 또는 단절만 표시한다.
                //m_lcterminal.SetItem(nItem, TSL_ICON, LVIF_IMAGE, NULL, nMode, INDEXTOSTATEIMAGEMASK(nMode), LVIS_STATEIMAGEMASK, 0);

                //return fAlarm;
            

            return false;
        }

        public bool IsGateNewVersion(string id)
        {
            //int nItem = m_lcterminal.FindItemWithColumnID(TSL_TERMINAL, id, LVFI_PARTIAL);
            //if(nItem < 0) return(false);

            //char ver[5]={0,};
            //m_lcterminal.GetItemText(nItem, TSL_VERSION, ver, sizeof(ver));

            //if(strcmp(ver, "2.10") > 0)
            //    return(true);
            //else
            //    return(false);
            return false;
        }


        public void SetTerminalStatus(JOB type, int tId, string tName, Terminal_state ts, string strIP, string ver, string macAddr)
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_terminal)
                return;

            string strTemp;
            string strId = string.Format("{0}", tId.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));

            TreeNode tNode = FindTerminalToTreeView(tId.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));

            switch (type)
            {
                case JOB.PROC_TERMINALLIST:// 'L': // Terminal List
                    if (tNode == null) return; // Gate Id 없음
                    //if (!string.IsNullOrEmpty(strIP)) 
                    //    m_lcterminal.SetItemText(nItem, TSL_IP, strIP);
                    //if (strMacAddr) 
                    //    m_lcterminal.SetItemText(nItem, TSL_MACADDR, strMacAddr);
                    //if (strVer)
                    //    m_lcterminal.SetItemText(nItem, TSL_VERSION, strVer);

                    //((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->GetListItemWithID(gateId, TNL_NAME, strTerminalName);
                    //ModifySignal(gateId, state); // 시그날 변경
                    UpdateTerminalStatus(tId, ts, strIP, ver, macAddr);

                    // Event에는 삽입 없음.
                    break;
                case JOB.PROC_LOGOFF:// 'T': //Terminal Log OFF
                    if (tNode == null) return; // Gate Id 없음
                    UpdateTerminalStatus(tId, ts, strIP, ver, macAddr); // 시그날 변경
                    break;
                case JOB.PROC_GATECUT:// 'C': // Client에 의한 Gete Cut ==> 시그날은 표시하되 이벤트는 남기지 않음

                    if (tId == 0) // All Gate
                    {
                        Terminal_state newts = new Terminal_state();

                        foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
                        {
                            UpdateTerminalStatus(t.ID, newts, strIP, ver, macAddr);
                        }
                    }
                    else // Select Gate
                    {
                        if (tNode == null) return;
                        //Terminal_state newts = new Terminal_state();
                        UpdateTerminalStatus(tId, ts, strIP, ver, macAddr);
                    }
                    break;
                case JOB.PROC_INSERT:// 'A': // Gate Info Add
                    if (tNode == null) // 기존 없음
                    {
                        //strTemp = string.Format("{0} {1}", strId, tName);

                        //int nItem = m_lcterminal.InsertItem(0, "", 0);
                        //m_lcterminal.SetItemText(nItem, TSL_TERMINAL, strTemp);
                        //if (strMacAddr) m_lcterminal.SetItemText(nItem, TSL_MACADDR, strMacAddr);
                        //m_lcterminal.SetItem(nItem, TSL_TRAFFIC, LVIF_IMAGE | LVIF_TEXT, "", 15, NULL, LVIS_STATEIMAGEMASK, 0);
                        //m_lcterminal.SortTextItems(TSL_TERMINAL, TRUE);

                        ////단말기 대수가 많을경우 프로그램 로딩 시간에 영향줌, 필요시 TerminalListSortTextItems() 호출사용. by cider 2012.05.16
                        ////m_lcterminal.SortTextItems(0, TRUE);
                        //TERMINAL_STATE ts;
                        //ts.state = 0;
                        //ts.each.conn = 0; // 단절
                        //ModifySignal(atol(strId), ts.state);
                        InsertTerminal(SystemConfig.TerminalInfo.GetTerminal(tId));
                    }
                    break;
                case JOB.PROC_MODIFY:// 'M': // Gate Info Modify
                    if (tNode == null) return; // Gate Id 없음
                    Terminal tinfo = SystemConfig.TerminalInfo.GetTerminal(tId);
                    string strBranch = Common.GetCode(tNode.Parent.Text);
                    if (strBranch == tinfo.Office)
                    {
                        strTemp = string.Format("{0} {1}", strId, string.IsNullOrEmpty(tName) ? tinfo.Name : tName);
                        tNode.Text = strTemp;
                    }
                    else
                    {
                        trvTerminal.Nodes.Remove(tNode);
                        InsertTerminal(tinfo);
                        trvTerminal.ExpandAll();
                        SocketFunction sockFunc = new SocketFunction();
                        sockFunc.SendRequireTerminalInfo();
                    }
                    break;
                case JOB.PROC_DELETE:// 'D': // Gate Info Delete
                    if (tNode == null) return; // Gate Id 없음
                    trvTerminal.Nodes.Remove(tNode);
                    break;
            }

        }

        private TreeNode FindTerminalToTreeView(string tid)
        { // 찾기, 다음 찾기 만들지 유무
            try
            {
                int startNode = 0;
                for (int i = startNode; i < trvTerminal.Nodes.Count; i++)
                {
                    for (int j = 0; j < trvTerminal.Nodes[i].Nodes.Count; j++)
                    {
                        if (trvTerminal.Nodes[i].Nodes[j].Text.Split(' ')[0] == tid)
                        {
                            this.SafeInvoke(l => trvTerminal.SelectedNode = trvTerminal.Nodes[i].Nodes[j]);
                            return trvTerminal.Nodes[i].Nodes[j];
                        }
                    }
                }
            }
            catch { }
            return null;
        }

        #endregion //////////////////////////////////////////////////////////// End Terminal ////////////////////////////////////////////////////////////
        

        public void Close()
        {
            SocketFunction sockFunc = new SocketFunction();
            sockFunc.SendClientLogOff();

            //DBFunction m_dbFunc = new DBFunction();
            m_dbFunc.DBSaveClientLog(SystemConfig.LogonInfo.uid, 2, 1, Global.LocalIpAddress); // 해지 로그 남김

            if (SystemConfig.isSvrConnected)
                SocketManager.Client.Close();
            if (SystemConfig.isUDBSvrConnected)
            {
                SocketManager.UDBClient.dbDisconnect();
                SocketManager.UDBClient.svrDisconnect();
                m_checkUDB.dbDisconnect();
                m_checkUDB.svrDisconnect();
            }

            m_usrDlg = null;
            m_delfm = null;
        }
        
        */










    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using unis.datamodel;
using System.Windows.Forms;
using unis.presentation.splash;
using System.Diagnostics;

using unis.common;
using System.Runtime.InteropServices;
using System.Threading;
using unis.socket;
using unis.socket.client;
using unis.common.converter;
using System.Reflection;
using System.Security.AccessControl;
using unis.common.file_IO;
using System.Data.OleDb;
using System.Data;
using System.Data.Odbc;
using libxl;

//using Excel = Microsoft.Office.Interop.Excel;
//using Excel;
//using System.Data;



namespace unis.loader
{
    public class UnisLoader : IUnisLoader
    {
        private LogManager log = new common.LogManager(LogType.Manager, Application.StartupPath);

        #region Load unis system config
        public void Load()
        {
            // 시스템 파일 로드 -first perform
            Splasher.Status = "Get system configuration";
            GetProcessConfig();

            // 필요한 폴더 생성
            Splasher.Status = "Create directory";
            CreateDirectory();

            // 구성 정보 가져오기
            Splasher.Status = "Get local configuration";
            GetLocalConfig();

            // 멀티 언어 로드
            Splasher.Status = "Load multilanguage";
            //LoadMultiLanguage_ODBC();
            LoadMultiLanguage_Libxl();

            // 업데이트 유무
            Splasher.Status = "Check Update List";
            if (SystemConfig.RemoteConfig.General != null && SystemConfig.RemoteConfig.General.AutoUpdate != 0)
                StartAutoUpdate();

            // USB Lock 로드
            Splasher.Status = "Load USB MegaLock";
            LoadUSBLock();

            // UDB 연결
            Splasher.Status = "Connect UDB server";
            SystemConfig.isUDBSvrConnected = ConnectUDB();

            // 서버 연결
            Splasher.Status = "Connect server";
            SystemConfig.isSvrConnected = ConnectServer();

            // 시스템 데이터베이스 로드
            Splasher.Status = "Load Sytem DB from UDBServer";
            if (SystemConfig.isUDBSvrConnected)
            {
                DBFunction dbFunc = new DBFunction();
                if (!dbFunc.DBChangeDatabaseLayout())
                {
                    Splasher.Hide();
                    MessageBox.Show("Fail to Function DBChangeDatabaseLayout().!!!");
                    Environment.Exit(Environment.ExitCode);
                }
                // 서버 연결 변경 사항 체크 
                dbFunc.DBCheckConnectServer();

                GetServerConfig();
            }

            // SEED암호화 및 기타 필요한 함수 라이브러리
            if (!File.Exists(string.Format("{0}\\RNativeLib.dll", Global.StartupPath)))
            {
                Splasher.Hide();
                MessageBox.Show("RNativeLib.dll file could not found!");
                Splasher.Show();
            }
        }
        #endregion

        #region Start external exe files
        public void Start()
        {
            // UNIS 클라이언트 구동시 필요한 외부 실행파일 실행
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
            //Global.StartupTime = DateTime.Now;

#if USC_Univ
            Global.Version = string.Format("C(USC_Univ) v{0}", System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString());
#elif _UNIS_BASIC
            Global.Version = string.Format("Basic v{0}", System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString());
#else
            Global.Version = string.Format("Standard v{0}", System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString());
#endif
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
                if (Thread.CurrentThread.CurrentCulture.Name.ToUpper() == "EN-US")
                    SystemConfig.RemoteConfig.General.Language = 0;
                else if (Thread.CurrentThread.CurrentCulture.Name.ToUpper() == "KO-KR")
                    SystemConfig.RemoteConfig.General.Language = 1;
                else if (Thread.CurrentThread.CurrentCulture.Name.ToUpper() == "JA-JP")
                    SystemConfig.RemoteConfig.General.Language = 2;
                else
                    SystemConfig.RemoteConfig.General.Language = 0;

                SystemConfig.RemoteConfig.General.MonitorLstMaxCnt = 5000;
                SystemConfig.RemoteConfig.General.SearchLstMaxCnt = 100000;
                SystemConfig.RemoteConfig.General.TerminalMonitor = true;
                SystemConfig.RemoteConfig.General.ClientMonitor = true;
                SystemConfig.RemoteConfig.General.SystemSyncMonitor = false;
                SystemConfig.RemoteConfig.General.DoorRemoteCtrol = 0;
                SystemConfig.RemoteConfig.General.LogLevel = "Info";

                SystemConfig.RemoteConfig.General.AutoUpdate = 0;
                SystemConfig.RemoteConfig.General.FontName = "Tahoma";
                SystemConfig.RemoteConfig.General.FontSize = 9;
                SystemConfig.RemoteConfig.General.FontColor = "Black";
                SystemConfig.RemoteConfig.General.FontBold = false;
                SystemConfig.RemoteConfig.General.MenuCollapsed = false;     // 사이드메뉴 표시 기본설정           
            }
            if (SystemConfig.RemoteConfig.General.AuthFailListColor == null)
                SystemConfig.RemoteConfig.General.AuthFailListColor = "255,255,0";
            if (SystemConfig.RemoteConfig.General.NoAuthUserListColor == null)
                SystemConfig.RemoteConfig.General.NoAuthUserListColor = "255,255,0";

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
            if (SystemConfig.RemoteConfig.Connection.UdbAccount == null)
                SystemConfig.RemoteConfig.Connection.UdbAccount = new UDBAccount();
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
            if (SystemConfig.RemoteConfig.Other.Avigilon == null)
            {
                SystemConfig.RemoteConfig.Other.Avigilon = new AvigilonConfig();
                SystemConfig.RemoteConfig.Other.Avigilon.Used = false;
                SystemConfig.RemoteConfig.Other.Avigilon.Address = "127.0.0.1";
                SystemConfig.RemoteConfig.Other.Avigilon.Port = 9875;
                SystemConfig.RemoteConfig.Other.Avigilon.UserID = "admin";
                SystemConfig.RemoteConfig.Other.Avigilon.UserPw = "";
            }

            //MessageBox.Show("loader 2");
            XmlManager.XMLSerialize(string.Format(@"{0}\config\RManager.xml", Global.StartupPath), SystemConfig.RemoteConfig, typeof(RManager));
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

        private void SetDirectorySecurity(string linePath)
        {//"Users"에게 linePath 폴더의 모든 권한을 할당
            DirectorySecurity dSecurity = Directory.GetAccessControl(linePath);
            dSecurity.AddAccessRule(new FileSystemAccessRule("Users",
                                                                        FileSystemRights.FullControl,
                                                                        InheritanceFlags.ObjectInherit | InheritanceFlags.ContainerInherit,
                                                                        PropagationFlags.None,
                                                                        AccessControlType.Allow));
            Directory.SetAccessControl(linePath, dSecurity);
        }
        #endregion

        #region Load multilanguage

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

        /// <summary>
        /// 다국어 가져오기
        /// </summary>
        private void LoadMultiLanguage()
        {
            /*
            // ref : http://csharp.net-informations.com/excel/csharp-open-excel.htm
            //       https://msdn.microsoft.com/en-us/library/microsoft.office.interop.excel.workbooks.open.aspx

            // Excel 개체 생성

            Excel.Application ExApp = new Excel.Application();
            Excel.Workbook excelBook = null;
            ExApp.Workbooks.Add(System.Reflection.Missing.Value);

            //Excel.Worksheet[] Sheet;   // Arrays

            Excel.Sheets excelSheets;
            Excel._Worksheet excelSheet;
            Excel.Range range;

            // Open a excel file through Com-interop C# API on microsoft HPC
            //string path = string.Format("{0}\\config\\Language.xls", Global.StartupPath);
            //System.IO.FileInfo info = new System.IO.FileInfo(path);

            //if (info.Exists)
            //{
            //    System.Security.Permissions.FileIOPermission permission =
            //         new System.Security.Permissions.FileIOPermission(
            //             System.Security.Permissions.FileIOPermissionAccess.AllAccess, path);

            //    //permission.Demand();
            //}
            //else
            //{
            //    throw new System.IO.FileNotFoundException(path);
            //}

            // Open Excel File
            //excelBook = ExApp.Workbooks.Open(string.Format("{0}\\config\\Language.xls", Global.StartupPath), Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing,
            //                                    Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

            excelBook = ExApp.Workbooks.Open(string.Format("{0}\\config\\Language.xls", Global.StartupPath), Type.Missing, true, Type.Missing, Type.Missing, Type.Missing, true, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);
            //excelBook = ExApp.Workbooks.Open(string.Format("{0}\\config\\Language.xls", Global.StartupPath), Missing.Value, true, Missing.Value, Missing.Value, Missing.Value, true, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);

            //Open("csharp.net-informations.xls", 0, true, 5, "", "", true, Microsoft.Office.Interop.Excel.XlPlatform.xlWindows, "\t", false, false, 0, true, 1, 0);
            //xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

            // Sheet Set
            excelSheets = excelBook.Worksheets;
            excelSheet = (Excel._Worksheet)excelBook.ActiveSheet;
            excelSheet = (Excel._Worksheet)excelSheets.get_Item(1);

            // 수정할 것
            int nLanSize = 2500; //System.Enum.GetValues(typeof(MultiLanUnique)).Length;

            // Get Range
            range = excelSheet.get_Range("A1", string.Format("H{0}", nLanSize));

            //Retrieve the data from the range.
            Object[,] saRet;
            saRet = (System.Object[,])range.get_Value(Type.Missing);

            //Determine the dimensions of the array.
            long iRows;
            long iCols;
            iRows = saRet.GetUpperBound(0);
            iCols = saRet.GetUpperBound(1);

            // Excel Close
            ExApp.Workbooks.Close();
            //Book.Close(false, Type.Missing, Type.Missing);            

            // Set Title
            //try
            //{
            //    for (int i = 1; i <= iCols; i++)
            //    {
            //        if (saRet[1, i].ToString() == null) continue;
            //        string title = saRet[1, i].ToString();
            //    }
            //}
            //catch (NullReferenceException) { }

            // Set Data
            try
            {
                for (int i = 1; i < iRows; i++)
                {
                    MultiLanguage.SetText(
                        saRet[i + 1, 1] != null ? saRet[i + 1, 1].ToString() : "",
                        saRet[i + 1, 2] != null ? saRet[i + 1, 2].ToString() : "",
                        saRet[i + 1, 3] != null ? saRet[i + 1, 3].ToString() : "",
                        saRet[i + 1, 4] != null ? saRet[i + 1, 4].ToString() : "",
                        saRet[i + 1, 5] != null ? saRet[i + 1, 5].ToString() : "");

                    //    MultiLanguage.SetText(
                    //        Convert.ToInt32(saRet[i + 1, 1] != null ? saRet[i + 1, 1] : "-1"),
                    //        saRet[i + 1, 2] != null ? saRet[i + 1, 2].ToString() : "",
                    //        saRet[i + 1, 3] != null ? saRet[i + 1, 3].ToString() : "",
                    //        saRet[i + 1, 4] != null ? saRet[i + 1, 4].ToString() : "",
                    //        saRet[i + 1, 5] != null ? saRet[i + 1, 5].ToString() : "",
                    //        saRet[i + 1, 6] != null ? saRet[i + 1, 6].ToString() : "");
                }
            }

            catch (NullReferenceException) { }
            finally
            {
                // Main프로세스가 죽기 전까지 Excel 프로세스가 죽지 않는 현상이 발생하여 아래 링크 참조함
                // http://stackoverflow.com/questions/158706/how-to-properly-clean-up-excel-interop-objects

                ExApp.Quit();
                range = null;

                Marshal.ReleaseComObject(excelSheets);
                Marshal.ReleaseComObject(excelSheet);
                Marshal.ReleaseComObject(excelBook);
                Marshal.ReleaseComObject(ExApp);

                excelSheets = null;
                excelSheet = null;
                excelBook = null;
                ExApp = null;

                GC.Collect();
                GC.WaitForPendingFinalizers();


            }
            */
        }

        /// <summary>
        /// ODBC 방식으로 Excel 파일 읽기
        /// </summary>
        private void LoadMultiLanguage_ODBC()
        {//https://social.msdn.microsoft.com/Forums/en-US/9f12e65f-59e8-4075-8db9-052a0fcf1b66/odbc-for-write-data-into-an-excel-file?forum=csharplanguage

            try
            {
                string fileName = string.Format(@"{0}\config\Language.xls", Global.StartupPath);
                // x64
                string conStr = string.Format("Driver={{Microsoft Excel Driver (*.xls, *.xlsx, *.xlsm, *.xlsb)}}; DBQ={0};", fileName);
                // x86 
                //string conStr = String.Format("Driver={{Microsoft Excel Driver (*.xls)}}; DBQ={0};", fileName);

                OdbcConnection con = new OdbcConnection(conStr);
                OdbcDataAdapter da = new OdbcDataAdapter("select * from [UCMultiLangDef$]", con);

                DataSet ds = new DataSet();

                da.Fill(ds, "UCMultiLangDef");

                DataTable data = ds.Tables["UCMultiLangDef"];

                MultiLanguage.SetColumnText(data.Columns[2].ToString(), data.Columns[3].ToString(), data.Columns[4].ToString(), data.Columns[5].ToString());


                // Set Data          
                for (int i = 1; i < data.Rows.Count; i++)
                {
                    //if (data.Rows[i]. > 4)
                    MultiLanguage.SetText(data.Rows[i][0].ToString(), data.Rows[i][1].ToString(), data.Rows[i][2].ToString(), data.Rows[i][3].ToString(), data.Rows[i][4].ToString(), data.Rows[i][5].ToString());
                }

                // 자주쓰는 스트링 저장
                Global.strProcessing = MultiLanguage.GetText(MultiLanUnique.TDS_PROCESSING);

                con.Close();
            }
            catch (System.Exception ex)
            {
                log.Error(ex);
            }
        }

        /// <summary>
        /// Microsoft.Jet.OLEDB 방식으로 Excel 파일 읽기
        /// </summary>
        private void LoadMultiLanguage_MSJet()
        { // http://stackoverflow.com/questions/15828/reading-excel-files-from-c-sharp

            try
            {

                string fileName = string.Format("{0}\\config\\Language.xls", Global.StartupPath);
                // x86
                string connectionString = string.Format("Provider=Microsoft.Jet.OLEDB.4.0; data source={0}; Extended Properties=Excel 8.0;", fileName);
                // x64
                //string connectionString = string.Format("Provider=Microsoft.ACE.OLEDB.12.0; data source={0}; Extended Properties=Excel 8.0;", fileName);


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
                log.Error(ex);
            }

            //            64비트는
            //.xls
            //->        "Provider=Microsoft.ACE.OLEDB.12.0;" +
            //            "Data Source=\"{0}\";" +
            //            "Mode=ReadWrite|Share Deny None;" +
            //            "Extended Properties='Excel 8.0; HDR={1}; IMEX={2}';" +
            //            "Persist Security Info=False";
            //.xlsx
            //->         "Provider=Microsoft.ACE.OLEDB.12.0;" +
            //            "Data Source=\"{0}\";" +
            //            "Mode=ReadWrite|Share Deny None;" +
            //            "Extended Properties='Excel 12.0; HDR={1}; IMEX={2}';" +
            //            "Persist Security Info=False";

            //위와 같이 하면 문제없이 모두 엑셀파일에 접근이 가능합니다.
            //단, 32비트는
            //.xls
            //->        "Provider=Microsoft.Jet.OLEDB.4.0;" +
            //            "Data Source=\"{0}\";" +
            //            "Mode=ReadWrite|Share Deny None;" +
            //            "Extended Properties='Excel 8.0; HDR={1}; IMEX={2}';" +
            //            "Persist Security Info=False"; 
            //.xlsx
            //->         "Provider=Microsoft.Jet.OLEDB.4.0;" +
            //            "Data Source=\"{0}\";" +
            //            "Mode=ReadWrite|Share Deny None;" +
            //            "Extended Properties='Excel 12.0; HDR={1}; IMEX={2}';" +
            //            "Persist Security Info=False";
            //  [2007 Office system 드라이버 : 데이터 연결 구성 요소 다운로드] 
            // http://www.microsoft.com/ko-kr/download/details.aspx?id=23734
        }

        /// <summary>
        /// 텍스트 파일 형식으로 읽기
        /// </summary>
        private void LoadMultiLanguage_CSV()
        {
            FileManager fileManager = new FileManager();
            string[] strArr = fileManager.ReadLIne(string.Format("{0}\\config\\Language.csv", Global.StartupPath));

            // Set Data
            try
            {
                for (int i = 1; i < strArr.Length; i++)
                {
                    string[] strRow = strArr[i].Split(',');

                    if (strRow.Length > 4)
                        MultiLanguage.SetText(strRow[0], strRow[1], strRow[2], strRow[3], strRow[4], strRow.Length > 6 ? strRow[5] : "");
                }
            }

            catch (System.Exception ex)
            {
                log.Error(ex);
            }
        }

        #endregion

        #region Start Auto Update
        /// <summary>
        /// 업데이트 유무를 확인
        /// </summary>
        //private static void StartAutoUpdate()
        private void StartAutoUpdate()
        {
            try
            {
                AutoUpdateManager upMng = new AutoUpdateManager();
                if (upMng.CheckUpdateList())
                {
                    Splasher.Hide();
                    DialogResult dlgResult = MessageBox.Show("There are updates. Do you want to update? \r\n\r\n Yes: Update \r\n No: Do not updated. Do not ask again. \r\n Cancel: Do not updated. Ask again later.", "Update?"
                        , MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                    // 업데이트
                    if (dlgResult == DialogResult.Yes)
                    {
                        // 업데이트 프로세스 시작 및 프로그램 종료  
                        string fileName = string.Format(@"{0}\SmartAutoUpdater.exe", Global.StartupPath);   //by cider
                        ProcessStartInfo pInfo = new ProcessStartInfo(fileName);
                        pInfo.Verb = "open";
                        Process.Start(pInfo);

                        Environment.Exit(Environment.ExitCode);
                    }
                    else if (dlgResult == DialogResult.No)
                    { // 업데이트는 하지 않는다 , 다시 물어 보지 않음
                        SystemConfig.RemoteConfig.General.AutoUpdate = 0;
                        Splasher.Show();
                    }
                    else if (dlgResult == DialogResult.Cancel)
                    {
                        // 업데이트는 하지 않는다, 다음에 다시 물어봄
                        SystemConfig.RemoteConfig.General.AutoUpdate = 2;
                        Splasher.Show();
                    }
                }
            }
            catch (System.Exception ex)
            {
                log.Error(ex.ToString());
            }
        }
        #endregion

        #region Connect server
        private bool ConnectServer()
        {
            try
            {
                // 서버 연결
                SocketManager.Client = new ClientManager(SocketType.SyncSocket);
                if (SocketManager.Client.Connect(SystemConfig.RemoteConfig.Connection.UNIS_ServerIP, SystemConfig.RemoteConfig.Connection.UNIS_ServerPort))
                {
                    //  성공                          
                }
                else
                {
                    Splasher.Hide();
                    MessageBox.Show("Server connection failed!", "Warning");
                    Splasher.Show();
                    return false;
                }

            }
            catch (System.Exception ex)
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

                SocketManager.UDBClient = new UDBClient("Main");
                byte retVal = SocketManager.UDBClient.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    Global.UDBVersion = Version;
                    log.Info(string.Format("Main UDB Version : {0}", Version));

                    string dest = "";
                    if (SocketManager.UDBClient.dbGetsource(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        string strMsg = string.Format("[C:UDB] Fail to get UNIS_Database Source. \r ODBC:{0}, User:{1}, Pwd:{2}", Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd);
                        log.Error(strMsg);
                        Splasher.Hide();
                        MessageBox.Show(strMsg);
                        Splasher.Show();
                        SocketManager.UDBClient.svrDisconnect();
                        return false;
                    }
                    if (SocketManager.UDBClient.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        //========================================
                        // 해외 요청사항 비밀번호는 보이지 않도록
                        // 180622 otk
                        //========================================
                        string strMsg = string.Format("[C:UDB] Fail to connect UNIS_Database. \r ODBC:{0}, User:{1}", Global.UNIS_Name, Global.UNIS_User);
                        //========================================
                        //========================================
                        log.Error(strMsg);
                        Splasher.Hide();
                        MessageBox.Show(strMsg);
                        Splasher.Show();
                        SocketManager.UDBClient.svrDisconnect();
                        return false;
                    }
                }
                else
                {
                    log.Error("[C:UDB] Fail to connect UDB_Server!");
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                log.Error(Common.ExtractExceptionMsg(ex));
                return false;
            }

            return true;
        }
        #endregion

        #region Get Configuration Values set in the Database
        private void GetServerConfig()
        {
            if (SystemConfig.LogonInfo == null)
                SystemConfig.LogonInfo = new LogonInfo();

            DBFunction dbFunction = new DBFunction();
            SystemConfig.ServerConfig = dbFunction.GetServerConfig();
            SystemConfig.PwdConfig = dbFunction.GetPasswordConfig();
            SystemConfig.ServerConfig.NecessityField = dbFunction.GetNecessityField();

            if (SystemConfig.bUnisWork)
                SystemConfig.ServerConfig.TNA = dbFunction.GetWorkConfig();

        }
        #endregion

        #region Load USB MegaLock
        private void LoadUSBLock()
        {
            SystemConfig.UnisMaxDVR = 1;

#if Debug
            SystemConfig.bUnisWork = true;
            SystemConfig.bUnisMeal = true;
            SystemConfig.UnisMaxDVR = 10;
#elif _Custom
#else
            try
            {
                // u_w = Unis Work
                // u_m = Unis Meal
                // u_n = Unis NVR
                uint mlock = WinAPI.Lock_Init_Ex(0x3ff);
                if (mlock == 0)
                {
                    log.Info("Mega-Lock not Found !");
                }
                else
                {
                    string str = null;
                    uint cr = WinAPI.Lock_Auto(0);
                    if (cr == 0)
                    {
                        for (int i = 0; i < 32; i++)
                        {
                            char s = WinAPI.Lock_Read((byte)i, (byte)0xff);
                            str += s;
                        }


                        if (str.IndexOf("u_w") > -1)
                            SystemConfig.bUnisWork = true;
                        if (str.IndexOf("u_m") > -1)
                            SystemConfig.bUnisMeal = true;
                        if (str.IndexOf("d") > -1)
                        {
                            int nDvrIdx = str.IndexOf("d");
                            string strDvrCount = str.Substring(nDvrIdx + 1, 3);
                            SystemConfig.UnisMaxDVR = Convert.ToInt32(strDvrCount);
                        }



                    }
                    else
                    {
                        log.Info("Mega-Lock not Found !");
                    }
                }
            }
            catch
            {
                SystemConfig.bUnisWork = false;
                SystemConfig.bUnisMeal = false;
            }
#endif
        }
        #endregion

    }
}

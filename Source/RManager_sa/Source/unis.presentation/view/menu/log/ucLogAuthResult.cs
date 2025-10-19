using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;
using unis.socket;
using unis.socket.client;
using unis.common.converter;
using System.Runtime.InteropServices;
using unis.presentation.popup;
using System.IO;
using unis.presentation.view.menu.log;
using System.Threading;
using unis.datamodel.enums;

namespace unis.presentation.view.menu
{
    public partial class ucLogAuthResult : UserControl, IBasicStyle
    {
        //[DllImport("user32.dll", CharSet = CharSet.Auto)]
        //public static extern IntPtr FindWindow(string strClassName, string strWindowName);
        //[DllImport("user32.dll", CharSet = CharSet.Auto)]
        //public static extern int SendMessage(IntPtr hWnd, UInt32 Msg, IntPtr wParam, IntPtr lParam);
        //public const int WM_COPYDATA = 0x004A;

        public delegate void TabLockDelegate(bool isLock);
        public event TabLockDelegate onTabLock;

        bool stopFlag = false;

        /// <summary>
        /// 비동기 조회 델리게이트
        /// </summary>
        /// <param name="table">테이블</param>
        /// <param name="query">쿼리</param>
        /// <param name="count">전체 카운드</param>
        public delegate void SearchLogDelegate(string table, string query, int count);

        private LogManager log = new common.LogManager(LogType.Manager);


        /// <summary>
        /// 삭제 시 조회 조건 변경 유무 확인
        /// </summary>
        bool isChangeSearchCondition;

        /// <summary>
        /// 1만건 이상일 경우 새로 연결해서 조회
        /// </summary>
        UDBClient m_udbClient = null;
        UDBClient m_udbClient2 = null;

        public ucLogAuthResult()
        {
            InitializeComponent();

            // 권한에 따른 조회 기능 제한
            if (!SystemConfig.LogonInfo.auth.Log_delRecord) // 삭제 권한 없음
            {
                btnDelete.Enabled = false;
            }


            DateTime sDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
            dtpStartDate.Value = sDate;
            DateTime eDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59);
            dtpEndDate.Value = eDate;

            lsvData.onUpdateMsg += onUpdateMsg;
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            lblPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESS_PERIOD);
            lblCondition.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONDITION_SETTING);
            lblDetail.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DETAIL_CONDITION);
            lblMode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MODE);
            lblResult.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT);
            lblFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);

            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SEARCH);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDM_FILESAVE);
            btnSaveEx.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SAVE_EX);
            //btnclose MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE));
            btnPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT);
            //GetDlgItem(IDC_BT_PAPER)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDM_PAPER));
            //GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDM_RESET_COLUMN));
            //GetDlgItem(IDC_BT_UPLOADLOG)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDM_RECEIVE_FROM_TERMIAL));
            btnUploadLogToTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDM_RECEIVE_FROM_TERMIAL);

            mnuPreview.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT_PREVIEW);
            mnuPageSetup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_PAPER);
            mnuPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT);

            cbbTarget.Items.Clear();
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
            if (SystemConfig.LogonInfo.auth.TerminalMgr)
                cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL));
            if (SystemConfig.LogonInfo.auth.EmployeeMgr)
                cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_USER));
            if (SystemConfig.LogonInfo.auth.VisitorMgr)
                cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR));
            if (SystemConfig.LogonInfo.auth.AccessMgr)
                cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP));
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH));
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT));

            cbbTarget.SelectedIndex = 0;

            cbbKey.Enabled = false;
            cbbResult.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
            cbbResult.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));
            cbbResult.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
            cbbResult.SelectedIndex = 0;

            cbbMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
            cbbMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_1));
            cbbMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_2));
            cbbMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_3));
            cbbMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_4));

            cbbMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_1));
            cbbMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_2));
            cbbMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_3));
            cbbMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_4));
            cbbMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_5));
            cbbMode.SelectedIndex = 0;

            //col_recFile.Text = "";
            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_date.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DATE);
            col_time.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TIME);
            col_terminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID);
            col_userID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USERID);
            col_userName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_uniqueID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            col_site.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            col_class.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CLASS);
            col_mode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MODE);
            col_type.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TYPE);
            col_cardNo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CARDSERIAL);
            col_result.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT);
            col_property.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PROPERTY);
            col_extDevice.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EXTERNAL_DEVICE);
            //col_overcount.Text = MultiLanguage.GetText(MultiLanUnique.TDC_OVERCOUNT);
            col_coordinate.Text = MultiLanguage.GetText(MultiLanUnique.TDS_COORDINATE);


            //if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서관리자
            //{
            //    cbbTarget.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
            //    cbbTarget.Enabled = false;
            //    // 소속 부서만 표시
            //    cbbKey.Text = Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(SystemConfig.LogonInfo.cPost));

            //    cbbKey.SelectedIndex = 0;
            //    cbbKey.Enabled = false;
            //}
            //else if (SystemConfig.LogonInfo.auth.mgrScope == 1) // 사업장 관리자
            //{
            //    cbbTarget.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            //    cbbTarget.Enabled = false;
            //    // 소속 사업장만 표시
            //    cbbTarget.Text = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice));

            //    cbbKey.SelectedIndex = 0;
            //    cbbKey.Enabled = false;
            //}
        }

        public void InitFont(Font font)
        {

        }

        public void InitData()
        { }

        public void Destroy()
        {
            stopFlag = true;
            if (m_udbClient != null)
            {
                m_udbClient.dbFetchEnd();

                //if (nCount > 10000)
                //{
                //    m_udbClient.dbDisconnect();
                //    m_udbClient.svrDisconnect();
                //}
            }
        }
        #endregion

        private void cbbTarget_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbbKey.Items.Clear();
            isChangeSearchCondition = true;
            cbbKey.Enabled = true;

            if (cbbTarget.SelectedIndex == 0)
            {
                cbbKey.Enabled = false;
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL))
            {
                SystemConfig.TerminalInfo.Sort();
                foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
                {
                    cbbKey.Items.Add(string.Format("{0} : {1}", t.ID, t.Name));
                }
                //cbbKey.Items.Insert(0, MultiLanguage.GetText(MultiLanUnique.TDS_ALL_TERMINAL)); // 전체선택 먼저입력
                cbbKey.Items.Insert(0, MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL)); // 전체선택 먼저입력                
                cbbKey.SelectedIndex = 0;
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_USER))
            {
                SystemConfig.UserInfo.Sort();
                foreach (User usr in SystemConfig.UserInfo.GetUsers(0, 1))
                {
                    cbbKey.Items.Add(string.Format("{0} : {1}", usr.ID, usr.Name));
                }
                //cbbKey.Items.Insert(0, MultiLanguage.GetText(MultiLanUnique.TDS_ALL_USER)); // 전체선택 먼저입력
                cbbKey.Items.Insert(0, MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL)); // 전체선택 먼저입력                
                cbbKey.SelectedIndex = 0;

                //GetDlgItem(IDC_ST_SCCDKEY)->ShowWindow(SW_SHOW);
                //GetDlgItem(IDC_ED_SCCDKEY)->ShowWindow(SW_SHOW);
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR))
            {
                SystemConfig.UserInfo.Sort();
                foreach (User usr in SystemConfig.UserInfo.GetUsers(1, 1))
                {
                    cbbKey.Items.Add(string.Format("{0} : {1}", usr.ID, usr.Name));
                }

                //cbbKey.Items.Insert(0, MultiLanguage.GetText(MultiLanUnique.TDS_ALL_VISITOR)); // 전체선택 먼저입력
                cbbKey.Items.Insert(0, MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL)); // 전체선택 먼저입력                
                cbbKey.SelectedIndex = 0;
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP))
            {
                SystemConfig.AccessInfo.Sort();
                foreach (CodeName cn in SystemConfig.AccessInfo.GetCodeNames())
                {
                    cbbKey.Items.Add(Common.GetCodeNameString(cn));
                }
                //SetCodeNameToCombo(GetDlgItem(IDC_CB_KEY), sc.listAccess);

                cbbKey.SelectedIndex = 0;
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH))
            {
                if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서 관리자 ==> 사업장 정보변경 안됨
                {
                    cbbKey.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice)));
                    cbbKey.SelectedIndex = 0;
                    cbbKey.Enabled = false;
                }
                else if (SystemConfig.LogonInfo.auth.mgrScope == 1) // 사업장 관리자
                {
                    // 자기사업장 & 미지정만 표시
                    cbbKey.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_BRANCH));  
                    cbbKey.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice)));
                    cbbKey.SelectedIndex = 1;
                }
                else // 전체 관리자
                {
                    SystemConfig.BranchInfo.Sort();
                    CodeName[] cnArr = SystemConfig.BranchInfo.GetCodeNames().ToArray();
                    for (int i = 0; i < cnArr.Length; i++)
                    {
                        cbbKey.Items.Add(Common.GetCodeNameString(cnArr[i]));
                    }
                    //cbbKey.SelectedText = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice));
                    cbbKey.SelectedIndex = 0;
                }
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT))
            {
                if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서 관리자 
                {
                    cbbKey.Items.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(Global.NONE_DEFINED)));
                    cbbKey.Items.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(SystemConfig.LogonInfo.cPost)));
                    cbbKey.SelectedIndex = 1;
                }
                else  // 사업장 관리자
                {
                    SystemConfig.DepartmentInfo.Sort();
                    foreach (CodeName cn in SystemConfig.DepartmentInfo.GetCodeNames())
                    {
                        cbbKey.Items.Add(Common.GetCodeNameString(cn));
                    }
                    cbbKey.SelectedIndex = 0;
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (dtpStartDate.Value > dtpEndDate.Value)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_RANGE));
                return;
            }

            lsvData.Items.Clear();

            int nCount = 0;
            string strQuery; strQuery = "";
            string strTable; strTable = " tEnter";
            string strExtTable; strExtTable = "";

            MakeSearchCondition(ref strQuery, ref strTable);

            //if (strExtTable.Length > 0)
            //{
            //    if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH))
            //        strTable = " tEnter " + strExtTable;
            //    else
            //        strTable = " tEnter, " + strExtTable;
            //}
            //else
            //    strTable = " tEnter";

            byte retVal = SocketManager.UDBClient.dbGetRecordCount(strTable, strQuery, ref nCount);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                if (nCount < 1)
                {
                    toolTip.SetToolTip(lsvData, string.Format("{0}: 0", MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SEARCH_RESULT)));
                    MessageBoxEx.Show(string.Format("{0}: 0", MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SEARCH_RESULT)));
                    return;
                }
                else if (nCount > SystemConfig.RemoteConfig.General.SearchLstMaxCnt)
                {
                    MessageBoxEx.Show(string.Format("{0}\r Max:{1} , {2}:{3}", MultiLanguage.GetText(MultiLanUnique.TDS_EXCEEDMAXCOUNT),
                        SystemConfig.RemoteConfig.General.SearchLstMaxCnt,
                        MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT),
                        nCount));
                    return;
                }
            }

            strQuery += " order by tEnter.C_Date desc, tEnter.C_Time desc";

            //if (strExtTable.Length > 0)
            //{
            //    if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH))
            //        strTable = " tEnter " + strExtTable;
            //    else
            //        strTable = " tEnter, " + strExtTable;
            //}
            //else
            //    strTable = " tEnter";

            SearchLogDelegate setEmpListDelegate = new SearchLogDelegate(SearchLog);
            IAsyncResult aResult = setEmpListDelegate.BeginInvoke(strTable, strQuery, nCount, null, null);


        }

        private void SearchLog(string strTable, string strQuery, int nCount)
        {
            if (onTabLock != null)
                onTabLock(true);

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            this.SafeInvoke(s =>
            {
                btnSearch.Enabled = false;
                btnSave.Enabled = false;
                btnSaveEx.Enabled = false;
                btnPrint.Enabled = false;
                btnDelete.Enabled = false;
                lsvData.Enabled = false;
            });

            byte retVal;

            //if (nCount > 10000)
            {
                m_udbClient = new UDBClient("SearchAuthLog");
                string Version = "";
                retVal = m_udbClient.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    //log.Info(string.Format("User Thread UDB Version : {0}", Version));

                    string dest = "";
                    if (m_udbClient.dbGetsource(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        Thread.Sleep(1000);
                        if (m_udbClient.dbGetsource(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            log.Error("[C:UDB] Fail to get UNIS_Database Source.");
                            m_udbClient.svrDisconnect();
                            return;
                        }
                    }
                    if (m_udbClient.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        Thread.Sleep(1000);
                        if (m_udbClient.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd) != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            log.Error("[C:UDB] Fail to connect UNIS_Database");
                            m_udbClient.svrDisconnect();
                            return;
                        }

                    }
                }
                else
                {
                    log.Error("[C:UDB] Fail to connect UDB_Server!");
                    return;
                }
            }
            //else
            //{
            //    m_udbClient = SocketManager.UDBClient;
            //}

            //byte[] d_date = new byte[SIZE.DATEONLY + 1]; byte[] l_date = new byte[4];
            //byte[] d_time = new byte[SIZE.TIMEONLY + 1]; byte[] l_time = new byte[4];

            byte[] d_date = new byte[SIZE.DATEONLY + 10]; byte[] l_date = new byte[4];
            byte[] d_time = new byte[SIZE.TIMEONLY + 10]; byte[] l_time = new byte[4];

            byte[] d_tid = new byte[4]; byte[] l_tid = new byte[4];
            byte[] d_uid = new byte[4]; byte[] l_uid = new byte[4];
            byte[] d_name = new byte[256 + 1]; byte[] l_name = new byte[4];
            byte[] d_unique = new byte[256 + 1]; byte[] l_unique = new byte[4];
            byte[] d_card = new byte[40]; byte[] l_card = new byte[4];
            byte[] d_user = new byte[4]; byte[] l_user = new byte[4];
            byte[] d_mode = new byte[4]; byte[] l_mode = new byte[4];
            byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
            byte[] d_result = new byte[4]; byte[] l_result = new byte[4];
            byte[] d_ispicture = new byte[4]; byte[] l_ispicture = new byte[4];
            byte[] d_Etc = new byte[4]; byte[] l_Etc = new byte[4];
            byte[] d_web = new byte[5]; byte[] l_web = new byte[4];
            byte[] d_remark = new byte[256]; byte[] l_remark = new byte[4];
            byte[] d_property = new byte[SIZE.LOG_PROPERTY + 1]; byte[] l_property = new byte[4];
            byte[] d_device = new byte[4]; byte[] l_device = new byte[4];
            byte[] d_jobCode = new byte[4]; byte[] l_jobCode = new byte[4];
            //byte[] d_OverCount = new byte[4]; byte[] l_OverCount = new byte[4];
            //byte[][] d_NvrChannel = new byte[SIZE.MAX_NVR_CHANNEL][]; byte[] l_NvrChannel = new byte[4];
            //d_NvrChannel[0] = new byte[4];
            //d_NvrChannel[1] = new byte[4];
            //d_NvrChannel[2] = new byte[4];
            //d_NvrChannel[3] = new byte[4];

            byte[] d_Latitude = new byte[8]; byte[] l_Latitude = new byte[4];
            byte[] d_Longitude = new byte[8]; byte[] l_Longitude = new byte[4];

            int idx = 0;

            //byte[] d_count = new byte[4]; byte[] l_count = new byte[4];
            //retVal = SocketManager.UDBClient.dbRecordRead(strTable, 1, strQuery,
            //              "Count(*)", UDBClient.DefColType.COL_LONG, d_count, d_count.Length, l_count);
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    nCount = BitConverter.ToInt32(d_count, 0);
            //    if (nCount < 1)
            //    {
            //        WaitDialog.Close();
            //        return;
            //    }
            //}

            this.SafeInvoke(s => lsvData.BeginUpdate());

            try
            {
                retVal = m_udbClient.dbFetchRead(strTable, 18, strQuery,
                            "distinct tEnter.C_Date", UDBClient.DefColType.COL_CHAR, d_date, d_date.Length, l_date,
                            "tEnter.C_Time", UDBClient.DefColType.COL_CHAR, d_time, d_time.Length, l_time,
                            "tEnter.L_TID", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid,
                            "tEnter.L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid,
                            "tEnter.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                            "tEnter.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
                            "tEnter.C_Card", UDBClient.DefColType.COL_VCHAR, d_card, d_card.Length, l_card,
                            "tEnter.L_UserType", UDBClient.DefColType.COL_LONG, d_user, d_user.Length, l_user,
                            "tEnter.L_Mode", UDBClient.DefColType.COL_LONG, d_mode, d_mode.Length, l_mode,
                            "tEnter.L_MatchingType", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
                            "tEnter.L_Result", UDBClient.DefColType.COL_LONG, d_result, d_result.Length, l_result,
                            "tEnter.C_Property", UDBClient.DefColType.COL_VCHAR, d_property, d_property.Length, l_property,
                            "tEnter.L_JobCode", UDBClient.DefColType.COL_LONG, d_jobCode, d_jobCode.Length, l_jobCode,
                            "tEnter.L_IsPicture", UDBClient.DefColType.COL_LONG, d_ispicture, d_ispicture.Length, l_ispicture,
                            "tEnter.L_Etc", UDBClient.DefColType.COL_LONG, d_Etc, d_Etc.Length, l_Etc,
                            "tEnter.L_Device", UDBClient.DefColType.COL_LONG, d_device, d_device.Length, l_device,
                            "tEnter.D_Latitude", UDBClient.DefColType.COL_DOUBLE, d_Latitude, d_Latitude.Length, l_Latitude,
                            "tEnter.D_Longitude", UDBClient.DefColType.COL_DOUBLE, d_Longitude, d_Longitude.Length, l_Longitude
                            );
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    if (stopFlag == true) break;

                    retVal = m_udbClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        string strDate = Common.GetString(d_date, 0, BitConverter.ToInt32(l_date, 0));
                        strDate = strDate.Replace("\0", ""); strDate = strDate.PadRight(8, '0');
                        string strTime = Common.GetString(d_time, 0, BitConverter.ToInt32(l_time, 0));
                        strTime = strTime.Replace("\0", ""); strTime = strTime.PadRight(6, '0');
                        int nTid = BitConverter.ToInt32(d_tid, 0);
                        int nUid = BitConverter.ToInt32(d_uid, 0);
                        string strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                        string strUnique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                        string strCard = Common.GetString(d_card, 0, BitConverter.ToInt32(l_card, 0));
                        int nUserType = BitConverter.ToInt32(d_user, 0);
                        int nMode = BitConverter.ToInt32(d_mode, 0);
                        int nMatchingType = BitConverter.ToInt32(d_type, 0);
                        int nResult = BitConverter.ToInt32(d_result, 0);
                        string strProperty = Common.GetString(d_property, 0, BitConverter.ToInt32(l_property, 0));
                        int nJobCode = BitConverter.ToInt32(d_jobCode, 0);
                        int nIsPicture = BitConverter.ToInt32(d_ispicture, 0);
                        int nEtc = BitConverter.ToInt32(d_Etc, 0);
                        int nDevice = BitConverter.ToInt32(d_device, 0);                       

                        if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                        {
                            // 이름
                            byte[] tmpArr = new byte[65];
                            unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strName);
                            strName = Common.GetString(tmpArr);
                            strName = strName.Replace("\0", "");
                            // 사원번호
                            Array.Clear(tmpArr, 0, tmpArr.Length);
                            unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strUnique);
                            strUnique = Common.GetString(tmpArr);
                            strUnique = strUnique.Replace("\0", "");
                        }


                        ListViewItem lvi = new ListViewItem();
                        // 인증 시각
                        string str = "";
                        str = strDate.Insert(6, "-").Insert(4, "-");
                        lvi.SubItems.Add(str);
                        str = strTime.Insert(4, ":").Insert(2, ":");
                        lvi.SubItems.Add(str);

                        // 단말기 정보 표시
                        Terminal t = SystemConfig.TerminalInfo.GetTerminal(nTid);
                        if (t != null)
                        {
                            str = string.Format("{0} : {1}", nTid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), t.Name);
                            lvi.SubItems.Add(str);
                        }
                        else  
                        {
                            DBFunction dbFunction = new DBFunction();
                            t = dbFunction.GetTerminalInfo(nTid);
                            if (t != null)
                            {
                                str = string.Format("{0} : {1}", nTid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), t.Name);
                                lvi.SubItems.Add(str);
                            }
                            else // 단말기정보가 NULL 일경우 예외처리
                            {
                                str = string.Format("{0} : ", nTid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                                lvi.SubItems.Add(str);
                            }
                            //lvi.SubItems.Add(nTid.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));  
                        }

                        //사용자 ID
                        if (nUid < 0)
                            str = Global.NONE_DEFINED;
                        else
                            str = nUid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                        lvi.SubItems.Add(str);

                        // 현재 tEnter에서도 이름/주민번호가 정보가 있는데 왜 tUser에서 읽어야 하는지를 모르겠음.
                        // 추정하건데 초창기버전에서는 tEnter에 해당 정보가 없어 별도로 DB에서 읽어서 넣으준 것으로 추정됨
                        // 인증성공 기록에 한해서 UserType에 따라 ViewEmploye, ViewVisitor에서 얻어서 넣어주게 수정했음 ==> by kks(2013.11.12)

                        //출입자 NAME
                        //if (strName.Length == 0 && nResult == 0)
                        //    lvi.SubItems.Add(SystemConfig.UserInfo.GetUser(nUid) != null ? SystemConfig.UserInfo.GetUser(nUid).Name : "");
                        //else
                        lvi.SubItems.Add(strName);

                        //출입자 주민번호
                        if (strUnique.Length == 0 && nResult == 0)
                            lvi.SubItems.Add(SystemConfig.UserInfo.GetUser(nUid) != null ? SystemConfig.UserInfo.GetUser(nUid).Unique : "");
                        else
                            lvi.SubItems.Add(strUnique);
                       
                        str = "";
                        //사업장
                        if (nUid > 0 && nUserType == 0)
                        {
                            if (SystemConfig.UserInfo.Contains(nUid))
                            {
                                string strOffice = SystemConfig.EmployeeInfo.GetEmployee(nUid).Office;
                                if (strOffice.Length > 0) str = string.Format("{0}", Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(strOffice)));
                            }
                            else
                            {
                                DBFunction dbFunction = new DBFunction();
                                str = dbFunction.GetEmployeeOffice(nUid);
                            }
                        }
                        
                        lvi.SubItems.Add(str);
                        // 단말기 기능정보 얻기                  
                        //Terminal t = SystemConfig.TerminalInfo.GetTerminal(nTid);

                        int d_FnWork = t == null ? 0 : t.FnWork;
                        int d_FnMeal = t == null ? 0 : t.FnMeal;
                        int d_FnSchool = t == null ? 0 : t.FnSchool;

                        if (d_FnMeal == 1)
                        {
                            //출입자 Class(User or Visitor)
                            if (nUserType == 0) str = MultiLanguage.GetText(MultiLanUnique.TDS_USER);
                            else if (nUserType == 1) str = MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR);
                            else str = Global.NONE_DEFINED;

                            // 식사구분(사용자 구분에 표시 ==> 방문객은 인증실패)
                            switch (nEtc)
                            {
                                case 0:
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_1);
                                    break;
                                case 1:
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_2);
                                    break;
                                case 2:
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_3);
                                    break;
                                case 3:
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_4);
                                    break;
                                case 4:
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_MEAL_5);
                                    break;
                                default:
                                    str = (Global.NONE_DEFINED);
                                    break;
                            }
                            lvi.SubItems.Add(str);

                            // 메뉴구분(펑션키 ==> Mode에 표시)
                            if (nMode == 1)
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_MENU1);
                            else if (nMode == 2)
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_MENU2);
                            else if (nMode == 4)
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_MENU3);
                            else if (nMode == 5)
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_MENU4);
                            else if (nMode == 3)
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_MENU5);
                            else
                                str = Global.NONE_DEFINED;
                            lvi.SubItems.Add(str);
                        }
                        else
                        {
                            //출입자 Class(User or Visitor)
                            if (nUserType == 0) str = MultiLanguage.GetText(MultiLanUnique.TDS_USER);
                            else if (nUserType == 1) str = MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR);
                            else str = Global.NONE_DEFINED;
                            lvi.SubItems.Add(str);

                            //출입 Mode
                            if (nMode == 1)
                            {
                                if (d_FnWork == 1)
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_1);
                                else
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_1);
                            }
                            else if (nMode == 2)
                            {
                                if (d_FnWork == 1)
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_2);
                                else
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_2);
                            }
                            else if (nMode == 3)
                            {
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_ACCESS);
                            }
                            else if (nMode == 4)
                            {
                                if (d_FnWork == 1)
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_3);
                                else
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_3);
                            }
                            else if (nMode == 5)
                            {
                                if (d_FnWork == 1)
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_TA_4);
                                else
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_4);
                            }
                            else if (nMode == 241) // 0xF1
                            {
                                // In data for people count
                                str = "In";
                            }
                            else if (nMode == 242) // 0xF2
                            {
                                // In data for people count
                                str = "Out";
                            }
                            else if (nMode == 48) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_0);
                            else if (nMode == 49) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_1);
                            else if (nMode == 50) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_2);
                            else if (nMode == 51) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_3);
                            else if (nMode == 52) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_4);
                            else if (nMode == 53) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_5);
                            else if (nMode == 54) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_6);
                            else if (nMode == 55) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_7);
                            else if (nMode == 56) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_8);
                            else if (nMode == 57) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F3_9);
                            else if (nMode == 64) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_0);
                            else if (nMode == 65) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_1);
                            else if (nMode == 66) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_2);
                            else if (nMode == 67) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_3);
                            else if (nMode == 68) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_4);
                            else if (nMode == 69) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_5);
                            else if (nMode == 70) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_6);
                            else if (nMode == 71) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_7);
                            else if (nMode == 72) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_8);
                            else if (nMode == 73) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_MODE_F4_9);
                            else if (nMode > 100 && nMode <= 160)
                            {
                                //str = string.Format("Ext:{0}", nMode - 100);
                                str = MultiLanguage.GetText(string.Format("TDS_AUTH_MODE_EX{0}", nMode - 100));
                            }
                            else str = Global.NONE_DEFINED;


                            lvi.SubItems.Add(str);
                        }

                        //출입 Type
                        if (nMatchingType == 0) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0);
                        else if (nMatchingType == 1) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE1);
                        else if (nMatchingType == 2) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE2);
                        else if (nMatchingType == 3) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE3);
                        else if (nMatchingType == 4) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE4);
                        else if (nMatchingType == 5) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE5); // 1:N Face
                        else if (nMatchingType == 6) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE6); // 1:1 Face
                        else if (nMatchingType == 7) str = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILEKEY); //MobileKey
                        else if (nMatchingType == 8) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE_8);
                        else if (nMatchingType == 9) str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE_9);
                        else if (nMatchingType == 0x10) str = "RFID";  // RFID for People Count
                        else if (nMatchingType == 0xF0) str = "Inside";  // Inside Open Switch
                        else str = Global.NONE_DEFINED;
                        lvi.SubItems.Add(str);
                        // 카드번호 
                        lvi.SubItems.Add(strCard);
                        //출입 Result
                        //itoa(d_result, (char*)str.GetBuffer(0), 10);
                        switch (nResult)
                        {
                            case 0x00: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS)); break;
                            case 0x01: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_INVALID_USER)); break;
                            case 0x02: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MATCHING_FAILED)); break;
                            case 0x03: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NO_PERMISSION)); break;
                            case 0x04: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CAPTURE_FAILED)); break;
                            case 0x05: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE)); break;
                            case 0x06: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BAD_PASSBACK)); break;
                            case 0x09: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FACE_DETECTION)); break;
                            case 0x0a: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_ATTEMPT)); break;
                            case 0x0b: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEALPAY)); break;
                            case 0x0c: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEALTIME)); break;
                            case 0x0d: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOT_EXISTS_MEALCODE)); break;
                            case 0x0e: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PERIOD)); break;
                            case 0x0f: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEAL_LIMIT)); break;
                            case 0x10: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_DAY_LIMIT)); break;
                            case 0x11: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MONTH_LIMIT)); break;
                            case 0x12: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NETWORK)); break;
                            case 0x20: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SOFT_PASSBACK_SUCCESS)); break;
                            case 0x21: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DURESS)); break;
                            case 0x22: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_LOW_ISSUECOUNT)); break;
                            case 0x23: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_MKEY_EXPIRED)); break;
                            case 0x24: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_PHONE_MISMATCH)); break;
                            case 0x25: lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_PERIOD_BEFORE)); break;
                            default:
                                lvi.SubItems.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
                                break;
                        }
                        if (nIsPicture > 0)
                        {
                            lvi.ImageIndex = 0;
                            //m_lclist.SetItem(idx, ACL_TIME, LVIF_IMAGE, NULL, 1, INDEXTOSTATEIMAGEMASK(1), LVIS_STATEIMAGEMASK, 0);
                        }
                        else
                        {
                            // m_lclist.SetItem(idx, ACL_TIME, LVIF_IMAGE, NULL, 0, INDEXTOSTATEIMAGEMASK(1), LVIS_STATEIMAGEMASK, 0);
                        }

                        // 로그 속성
                        lvi.SubItems.Add(strProperty);

                        if (nDevice == 0)
                            str = "";
                        else if (nDevice == 1)
                            str = MultiLanguage.GetText(MultiLanUnique.TDC_DUMMY_READER);
                        else if (nDevice - 2 >= 0 && nDevice - 2 < 8)
                        {
                            // MCP-040 Reader ID
                            long ReaderID = nDevice - 2;
                            string strReaderName = "";
                            if (ReaderID <= 7)
                            {
                                if (t != null && t.ReaderName.Length > ReaderID)
                                    strReaderName = t.ReaderName[ReaderID];
                            }

                            if (strReaderName.Length == 0)
                                str = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDS_READER), ReaderID);
                            else
                                str = string.Format("{0} : {1}", ReaderID, strReaderName);
                        }
                        else if (nDevice - 2 >= 8 && nDevice - 2 <= 11)
                        {
                            // Wiegand 1 ~ 4                           
                            int nWiegandID = nDevice - 2 - 7;
                            string strWiegandName = "";
                            if (t!=null && t.WiegandName != null && t.WiegandName.Length > nWiegandID - 1)
                                strWiegandName = t.WiegandName[nWiegandID - 1];
                            if (strWiegandName.Length == 0)
                                str = string.Format("Wiegand {0}", nWiegandID);
                            else
                                str = string.Format("{0} : {1}", nWiegandID, strWiegandName);
                        }

                        lvi.SubItems.Add(str);

                        //str = string.Format("{0}", d_OverCount);
                        //lvi.SubItems.Add(str);

                        //좌표
                        str = string.Format("{0} / {1}", BitConverter.ToDouble(d_Latitude, 0).ToString(), BitConverter.ToDouble(d_Longitude, 0).ToString());
                        lvi.SubItems.Add(str);

                        //this.SafeInvoke(s => lsvData.Items.Insert(0, lvi));
                        this.SafeInvoke(s => lsvData.Items.Add(lvi));

                        idx++;

                        //if (idx % 500 == 0)
                        {
                            //lsvData.EndUpdate();
                            //lsvData.Refresh();
                            //lsvData.BeginUpdate();
                            Application.DoEvents();
                        }

                        WaitDialog.Message(Global.strProcessing, idx, nCount);
                    }
                    else
                    {
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[FR:tEnter] Fail to get Result.!!!");
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(Common.ExtractExceptionMsg(e));
            }
            finally
            {
                m_udbClient.dbFetchEnd();

                isChangeSearchCondition = false;
                this.SafeInvoke(s =>
                {
                    lsvData.EndUpdate();

                    toolTip.SetToolTip(lsvData, string.Format("{0}: {1}", MultiLanguage.GetText(MultiLanUnique.TDS_TOTALCOUNT), idx));

                    btnSearch.Enabled = true;
                    btnSave.Enabled = true;
                    btnSaveEx.Enabled = true;
                    btnPrint.Enabled = true;
                    btnDelete.Enabled = true;
                    lsvData.Enabled = true;
                });
                //if (nCount > 10000)
                {
                    m_udbClient.dbDisconnect();
                    m_udbClient.svrDisconnect();
                }

                WaitDialog.Close();

                if (onTabLock != null)
                    onTabLock(false);

            }
            //this.SafeInvoke(l => this.toolTip1.SetToolTip(this.lsvEvent, string.Format("List count: {0}", lsvEvent.Items.Count)));
        }
        void onUpdateMsg(int tCount, int cCount, string msg)
        {
            //string str = string.Format("{0} ({1}/{2})", msg, cCount, tCount);
            WaitDialog.Message(msg, cCount, tCount);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.Log_delRecord)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDS_DEL_LOGRECORD));
                return;
            }
            if (lsvData.CheckedItems.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            string str = string.Format("[{0} {1}] {2}", lsvData.CheckedItems.Count, MultiLanguage.GetText(MultiLanUnique.TDS_TOTAL_COUNT), MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DEL_LOG));
            if (MessageBoxEx.Show(str, "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                WaitDialog.Show(true);
                WaitDialog.Message(Global.strProcessing);

                //lsvData.SaveTextFile(string.Format("{0}\\log\\UNIS_RManager_AccessLog_del_{1}.csv", Global.StartupPath, DateTime.Now.ToString("yyyyMMdd_HHmmss")), 1);

                string strSql; strSql = "";
                string strQuery; strQuery = "";

                if (lsvData.Items.Count == lsvData.CheckedItems.Count)
                {
                    if (isChangeSearchCondition)
                    {
                        WaitDialog.Close();
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CHANGE_SEARCHCONDITION));
                        return;
                    }
                    //전체 선택
                    //tEnter : a, 기타 테이블 : b                                  
                    string strExtTable; strExtTable = "";
                    MakeSearchCondition(ref strQuery, ref strExtTable);

                    if (strExtTable.Length > 0)
                        strSql = string.Format("delete from tEnter where exists (select tEnter.C_Date, tEnter.C_Time, tEnter.L_TID, tEnter.L_UID from {0} {1})", strExtTable, strQuery);
                    else
                        strSql = string.Format("delete from tEnter {0}", strQuery);

                    byte retVal = SocketManager.UDBClient.dbExecuteQuery(strSql);

                    WaitDialog.Close();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        lsvData.Items.Clear();
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE));

                        DBFunction dbFunc = new DBFunction();
                        dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_LOG, LOG.DETAIL_ACCESS_LOG, LOG.PROC_DELETE, "All");
                    }
                    else
                    {
                        MessageBoxEx.Show("[D:tEnter] Fail to Delete Log.!!!");
                    }
                }
                else
                {
                    bool isSuccess = true;

                    int nCount = lsvData.CheckedItems.Count;
                    int idx = 0;
                    for (int i = lsvData.CheckedItems.Count - 1; i >= 0; i--)
                    {
                        string strDate = lsvData.CheckedItems[i].SubItems[(int)LogAuthResultColumn.Date].Text;
                        strDate = strDate.Replace("-", "");
                        string strTime = lsvData.CheckedItems[i].SubItems[(int)LogAuthResultColumn.Time].Text;
                        strTime = strTime.Replace(":", "");
                        string strTid = lsvData.CheckedItems[i].SubItems[(int)LogAuthResultColumn.TerminalID].Text; strTid = Common.GetCode(strTid);
                        string strUid = lsvData.CheckedItems[i].SubItems[(int)LogAuthResultColumn.UserID].Text;

                        strSql = string.Format("delete from tEnter where C_Date='{0}' and C_Time='{1}' and l_tid={2} and l_uid={3}", strDate, strTime, strTid, strUid == Global.NONE_DEFINED ? "-1" : strUid);
                        byte retVal = SocketManager.UDBClient.dbExecuteQuery(strSql);
                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            lsvData.CheckedItems[i].Remove();
                            idx++;
                            WaitDialog.Message(MultiLanguage.GetText(MultiLanUnique.TDS_DEL_ACCESSLOG), idx, nCount);

                            DBFunction dbFunc = new DBFunction();
                            dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_LOG, LOG.DETAIL_ACCESS_LOG, LOG.PROC_DELETE, strDate + "," + strTime + "," + strTid + "," + strUid);
                        }
                        else
                        {
                            isSuccess = false;
                        }
                    }
                    WaitDialog.Close();

                    if (isSuccess)
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE));
                    else
                        MessageBoxEx.Show("[D:tEnter] Fail to Delete Log.!!!");
                }

            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (lsvData.CheckedItems.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.InitialDirectory = @"C:\";
            sfd.Filter = "CSV Files (*.csv) |*.csv";
            sfd.FileName = string.Format("AccessLog_{0}.csv", DateTime.Now.ToString("yyyyMMdd"));
            //sfd.Filter = "CSV File(*.csv)|*.csv|Text File(*.txt)|*.txt|All File(*.*)|*.*";
            sfd.FilterIndex = 1;
            sfd.RestoreDirectory = true;
            if (sfd.ShowDialog(this) == DialogResult.OK)
            {

                WaitDialog.Show(true);


                if (sfd.FileName.EndsWith("csv") == false)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_FORMAT));
                    return;
                }

                bool ret = lsvData.SaveTextFile(sfd.FileName, 1);

                WaitDialog.Close();

                if (ret) MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_FILESAVE), "", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (lsvData.CheckedItems.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            ctmPrint.Show(btnPrint, new Point());
        }

        private void mnuPreview_Click(object sender, EventArgs e)
        {
            lsvData.Preview(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ACCESSLOG));
        }

        private void mnuPageSetup_Click(object sender, EventArgs e)
        {
            lsvData.PageSetup();
        }

        private void mnuPrint_Click(object sender, EventArgs e)
        {
            lsvData.Print(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ACCESSLOG));
        }

        private void MakeSearchCondition(ref string strQuery, ref string strTable)
        {
            // tEnter 테이블은 무조건 a로 명명함, 추가 테이블(b)는 조건에 따라 변경됨
            //strExtTable = "";

            int id;
            string strFilter = "";

            strQuery += " where 1 = 1 ";

            if (dtpStartDate.Checked)
            {
                strFilter = string.Format(" and  (tEnter.C_Date > '{0}' or (tEnter.C_Date = '{0}' and tEnter.C_Time > '{1}00')) ",
                    dtpStartDate.Value.ToString("yyyyMMdd"),
                    dtpStartDate.Value.ToString("HHmm"));

                strQuery += strFilter;
            }
            if (dtpEndDate.Checked)
            {
                strFilter = string.Format(" and (tEnter.C_Date < '{0}' or (tEnter.C_Date = '{0}' and tEnter.C_Time <= '{1}59')) ",
                    dtpEndDate.Value.ToString("yyyyMMdd"),
                    dtpEndDate.Value.ToString("HHmm"));

                strQuery += strFilter;
            }

            if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL)) // 단말기 
            {
                if (cbbKey.Text != MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL)) // 선택지정
                {
                    id = Convert.ToInt32(cbbKey.Text.Remove(Common.GetCodeSize(cbbKey.Text)));
                    strFilter = string.Format(" and tEnter.L_TID = {0}", id);
                    strQuery += strFilter;  // 조건절 추가
                }
                else
                {
                    if (SystemConfig.LogonInfo.auth.mgrScope == 0 || SystemConfig.LogonInfo.auth.mgrScope == 1)
                    {
                        strFilter = string.Format(" and tEnter.L_TID in (");
                        strQuery += strFilter;
                        foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
                        {
                            strFilter = string.Format("{0},", t.ID);
                            strQuery += strFilter;
                        }
                        strQuery = strQuery.Remove(strQuery.Length - 1, 1).Insert(strQuery.Length - 1, ")");

                    }
                }
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_USER))
            {
                if (cbbKey.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL)) // 전체선택
                {
                    strFilter = string.Format(" and tEnter.L_UserType = 0");
                    strQuery += strFilter;  // 조건절 추가
                }
                else // 사원 선택
                {
                    id = Convert.ToInt32(cbbKey.Text.Remove(Common.GetCodeSize(cbbKey.Text)));
                    strFilter = string.Format(" and tEnter.L_UID = {0}", id);
                    strQuery += strFilter;  // 조건절 추가
                }
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR))
            {
                if (cbbKey.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL)) // 전체선택
                {
                    strFilter = string.Format(" and tEnter.L_UserType = 1");
                    strQuery += strFilter;  // 조건절 추가
                }
                else // 방문객 서택
                {
                    id = Convert.ToInt32(cbbKey.Text.Remove(Common.GetCodeSize(cbbKey.Text)));
                    strFilter = string.Format(" and tEnter.L_UID = {0}", id);
                    strQuery += strFilter;  // 조건절 추가
                }
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP))
            {
                if (SystemConfig.LogonInfo.auth.mgrScope == 2) //마스터
                {
                    if (cbbKey.Text != MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL)) // 전체선택
                    {
                        strFilter = string.Format(" and tEnter.L_UID = tUser.L_ID and tUser.C_AccessGroup = '{0}'", cbbKey.Text.Remove((int)SIZE.CODE4));
                        strQuery += strFilter;  // 조건절 추가
                    }
                    strTable = " tEnter, tUser ";
                }
                else 
                {
                    if (cbbKey.Text != Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(Global.NONE_DEFINED)))
                    {
                        strFilter = string.Format(" and  (tEmploye.C_Office = '{0}' or tTerminal.C_Office = '{0}' or tVisitor.C_Office = '{0}') and tUser.C_AccessGroup = '{1}'",
                            SystemConfig.LogonInfo.cOffice, cbbKey.Text.Remove((int)SIZE.CODE4));
                        strQuery += strFilter;
                        strTable = "((((tEnter left outer join temploye on tenter.l_uid = temploye.L_UID) left outer join tVisitor on tenter.l_uid = tVisitor.L_UID) left outer join tTerminal on tenter.l_tid = tTerminal.L_ID) left outer join tUser on tEnter.l_uid = tUser.l_id)";
                    }
                    else
                    {
                        strFilter = string.Format(" and  (tEmploye.C_Office = '{0}' or tTerminal.C_Office = '{0}' or tVisitor.C_Office = '{0}')",
                            SystemConfig.LogonInfo.cOffice);
                        strQuery += strFilter;
                        strTable = " (((tEnter left outer join temploye on tenter.l_uid = temploye.L_UID) left outer join tVisitor on tenter.l_uid = tVisitor.L_UID) left outer join tTerminal on tenter.l_tid = tTerminal.L_ID) ";
                    }
                    
                }

                
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH))
            {
                if (cbbKey.Text != MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_BRANCH))
                {
                    strFilter = string.Format(" and (tTerminal.C_Office = '{0}')",
                        cbbKey.Text.Remove(Common.GetCodeSize(cbbKey.Text)));
                    strQuery += strFilter;  // 조건절 추가

                    strTable = " (tEnter left outer join tTerminal on tenter.l_tid = tTerminal.L_ID) ";
                }
                else
                {
                    strFilter = string.Format(" and (tTerminal.C_Office <> '{0}' and tEmploye.C_Office = '{0}')",
                        cbbKey.Text.Remove(Common.GetCodeSize(cbbKey.Text)));
                    strQuery += strFilter;  // 조건절 추가

                    strTable = " ((tEnter left outer join tTerminal on tenter.l_tid = tTerminal.L_ID) left outer join tEmploye on tEnter.l_uid = tEmploye.l_uid) ";
                }
                
            }
            else if (cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT))
            {
                if (SystemConfig.LogonInfo.auth.mgrScope == 2) //마스터
                {
                    if (cbbKey.Text != MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL)) // 전체선택
                    {
                        strFilter = string.Format(" and tEnter.L_UID = tEmploye.L_UID and (tEmploye.C_Post = '{0}' or tEnter.C_Post = '{0}')",
                            cbbKey.Text.Remove(Common.GetCodeSize(cbbKey.Text)));
                        strQuery += strFilter;  // 조건절 추가
                    }
                    strTable = " tEnter, tEmploye ";
                }
                else
                {
                    if (cbbKey.Text != Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(Global.NONE_DEFINED)))
                    {
                        strFilter = string.Format(" and  (tEmploye.C_Office = '{0}' or tTerminal.C_Office = '{0}' or tVisitor.C_Office = '{0}') and tEmploye.C_Post = '{1}' ",
                            SystemConfig.LogonInfo.cOffice, cbbKey.Text.Remove(Common.GetCodeSize(cbbKey.Text)));
                        strQuery += strFilter;
                    }
                    else
                    {
                        strFilter = string.Format(" and  (tEmploye.C_Office = '{0}' or tTerminal.C_Office = '{0}' or tVisitor.C_Office = '{0}')",
                            SystemConfig.LogonInfo.cOffice);
                        strQuery += strFilter;
                    }
                    strTable = " (((tEnter left outer join temploye on tenter.l_uid = temploye.L_UID) left outer join tVisitor on tenter.l_uid = tVisitor.L_UID) left outer join tTerminal on tenter.l_tid = tTerminal.L_ID) ";
                }
                
            }
            else if(cbbTarget.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL))
            {
                if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
                {
                    strFilter = string.Format(" and  (tEmploye.C_Office = '{0}' or tTerminal.C_Office = '{0}' or tVisitor.C_Office = '{0}')",
                            SystemConfig.LogonInfo.cOffice);
                    strQuery += strFilter;
                    strTable = " (((tEnter left outer join temploye on tenter.l_uid = temploye.L_UID) left outer join tVisitor on tenter.l_uid = tVisitor.L_UID) left outer join tTerminal on tenter.l_tid = tTerminal.L_ID) ";
                }
                else if (SystemConfig.LogonInfo.auth.mgrScope == 0)// 부서
                {
                    strFilter = string.Format(" and tEnter.L_UID = tEmploye.L_UID and (tEnter.C_POST = '{0}' or tEmploye.C_POST = '{0}') ", SystemConfig.LogonInfo.cPost);
                    strQuery += strFilter;
                    strTable = " tEnter, tEmploye ";
                }
            }

            int nItem = cbbMode.SelectedIndex;
            if (nItem != 0)
            {
                // F1 ~ F4

                switch (nItem)
                {
                    case 1: // F1
                    case 2: // F2
                        strFilter = string.Format(" and tEnter.L_Mode = {0}", nItem);
                        break;
                    case 3: // F3
                    case 4: // F4
                        strFilter = string.Format(" and tEnter.L_Mode = {0}", nItem + 1);
                        break;
                    case 5: // 조식
                    case 6: // 중식
                    case 7: // 석식
                    case 8: // 야식
                    case 9: // 간식
                        strFilter = string.Format(" and tEnter.L_Etc = {0}", nItem - 5);
                        break;
                }

                strQuery += strFilter;
            }

            if (cbbResult.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS))
            {
                strFilter = string.Format(" and (tEnter.L_Result = 0 or tEnter.L_Result = 32 or tEnter.L_Result = 33)");
                strQuery += strFilter;  // 조건절 추가
            }
            else if (cbbResult.Text == MultiLanguage.GetText(MultiLanUnique.TDS_FAIL))
            {
                strFilter = string.Format(" and (tEnter.L_Result <> 0 and tEnter.L_Result <> 32 and tEnter.L_Result <> 33)");
                strQuery += strFilter;  // 조건절 추가
            }

            
        }

        private void lsvData_MouseClick(object sender, MouseEventArgs e)
        {
            if (lsvData.SelectedIndices.Count < 1) return;
            int index = lsvData.SelectedIndices[0];

            Point mousePos = lsvData.PointToClient(Control.MousePosition);
            ListViewHitTestInfo hitTest = lsvData.HitTest(mousePos);
            int columnIndex = hitTest.Item.SubItems.IndexOf(hitTest.SubItem);

            if (columnIndex == 13)
            {
                //  System.Diagnostics.ProcessStartInfo run = new System.Diagnostics.ProcessStartInfo();
                //  run.FileName = string.Format("{0}\\JSCall.exe", Global.StartupPath);
                //    System.Diagnostics.Process.Start(run);       
                string str = lsvData.Items[index].SubItems[columnIndex].Text;
                ExecuteJSCall(str);
            }
            else
            {
                //RequestPictureToServer(index, "Monitor Result");
            }
        }

        private void lsvData_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lsvData.SelectedIndices.Count < 1) return;

            int index = lsvData.SelectedIndices[0];

            string strEventDate = lsvData.SelectedItems[0].SubItems[(int)LogAuthResultColumn.Date].Text;
            string strEventTime = lsvData.SelectedItems[0].SubItems[(int)LogAuthResultColumn.Time].Text;
            string strTid = lsvData.SelectedItems[0].SubItems[(int)LogAuthResultColumn.TerminalID].Text;

            ExcuteDVRPlayer(Convert.ToInt32(strTid.Remove(Common.GetCodeSize(strTid)))
                , Convert.ToInt32(strEventDate.Substring(0, 4)), Convert.ToInt32(strEventDate.Substring(5, 2)), Convert.ToInt32(strEventDate.Substring(8, 2)),
                Convert.ToInt32(strEventTime.Substring(0, 2)), Convert.ToInt32(strEventTime.Substring(3, 2)), Convert.ToInt32(strEventTime.Substring(6, 2)));

        }

        private void lsvData_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvData.SelectedIndices.Count < 1) return;
            int index = lsvData.SelectedIndices[0];
            RequestPictureToServer(index, "Monitor Result");

            this.Focus();
        }

        private bool RequestPictureToServer(int nItem, string pszListName)
        {
            string strDate = "";
            string strTime = "";
            string strTerminalID = "";
            string strUserID = "";
            string strUserName = "";


            string strListName = pszListName;

            if (strListName == "Monitor Result")
            {

                strDate = lsvData.Items[nItem].SubItems[(int)LogAuthResultColumn.Date].Text;
                strTime = lsvData.Items[nItem].SubItems[(int)LogAuthResultColumn.Time].Text;
                strTerminalID = lsvData.Items[nItem].SubItems[(int)LogAuthResultColumn.TerminalID].Text;
                strUserID = lsvData.Items[nItem].SubItems[(int)LogAuthResultColumn.UserID].Text;
                strUserName = lsvData.Items[nItem].SubItems[(int)LogAuthResultColumn.UserName].Text;
            }
            else if (strListName == "Log Search")
            {
                //lv.iSubItem = 1;

                //ListCtrl.GetItemText(nItem, ACL_TIME, szDateTime, sizeof(szDateTime));
                //ListCtrl.GetItemText(nItem, ACL_TERMINAL, szTerminalID, (szTerminalID));
                //ListCtrl.GetItemText(nItem, ACL_USERID, szUserID, (szUserID));
                //ListCtrl.GetItemText(nItem, ACL_USERNAME, szUserName, (szUserName));


            }
            else
            {
                return false;
            }

            int tid = Convert.ToInt32(Common.GetCode(strTerminalID));
            int uid = strUserID == "****" ? 0 : Convert.ToInt32(strUserID); ;
            PicturePopup.ListClick.Update(tid, uid, strUserName, string.Format("{0} {1}", strDate, strTime), null);
            PicturePopup.LastPopup = 1;

            //if (PicturePopup.RealTime.Count >= SystemConfig.RemoteConfig.PicturePopup.MaxPopup)
            //{
            //    PicturePopup.RealTime.Close(SystemConfig.RemoteConfig.PicturePopup.MaxPopup - 1);
            //}
            //if (!PicturePopup.RealTime.Contains(strDateTime))
            //{
            //    PicturePopupFm picPopupDlg = new PicturePopupFm();
            //    picPopupDlg.onClose += new PicturePopupFm.CloseDelegate(picPopupDlg_onClose);
            //    picPopupDlg.TID = Convert.ToInt32(strTerminalID.Remove(SystemConfig.ServerConfig.tidCipher));
            //    picPopupDlg.UID = strUserID == "****" ? 0 : Convert.ToInt32(strUserID);
            //    picPopupDlg.EventTime = strDateTime;
            //    PicturePopup.RealTime.Insert(picPopupDlg);
            //    PicturePopup.LastPopup = 0;
            //}

            string strTimeInfo = string.Format("{0} {1}", strDate, strTime);
            strTimeInfo = strTimeInfo.Replace("-", "");
            strTimeInfo = strTimeInfo.Replace(" ", "");
            strTimeInfo = strTimeInfo.Replace(":", "");

            if (string.IsNullOrEmpty(strTimeInfo)) return false;

            PICTURE_INFO pi = new PICTURE_INFO();
            pi.TimeInfo_year = Convert.ToUInt16(strTimeInfo.Remove(4, strTimeInfo.Length - 4));
            pi.TimeInfo_mon = Convert.ToByte(strTimeInfo.Remove(6, strTimeInfo.Length - 6).Remove(0, 4));
            pi.TimeInfo_day = Convert.ToByte(strTimeInfo.Remove(8, strTimeInfo.Length - 8).Remove(0, 6));
            pi.TimeInfo_hour = Convert.ToByte(strTimeInfo.Remove(10, strTimeInfo.Length - 10).Remove(0, 8));
            pi.TimeInfo_min = Convert.ToByte(strTimeInfo.Remove(12, strTimeInfo.Length - 12).Remove(0, 10));
            pi.TimeInfo_sec = Convert.ToByte(strTimeInfo.Remove(0, 12));
            pi.TerminalID = Convert.ToInt32(strTerminalID.Split(':')[0]);
            pi.UserID = Convert.ToInt32(strUserID == "****" ? "-1" : strUserID);
            if (pi.UserID == 0) pi.UserID = -1;

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.REQUEST_PICTURE;
            ph.ClientID = SystemConfig.CID;
            ph.Param3[0] = 0x01; // Get Picture
            ph.ExtraDataLen = (ushort)Marshal.SizeOf(pi);
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = DataManager.GetExtraCheckSum(DataManager.StructToByte(pi), ph.ExtraDataLen);
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), DataManager.StructToByte(pi), false);

            return true;
        }

        void picPopupDlg_onClose(PicturePopupFm obj)
        {
            PicturePopup.RealTime.Remove(obj);
        }

        private void btnUploadLogToTerminal_Click(object sender, EventArgs e)
        {
            SyncTerminalFm dlg = new SyncTerminalFm();
            dlg.m_SendType = SocketManager.CMD.NOTIFY_ACCESSLOG2;
            dlg.m_LogType = 0;
            dlg.m_ProcessCount = 0;
            dlg.ShowDialog();
        }

        private void txtDetailFind_TextChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < cbbKey.Items.Count; i++)
            {
                if (cbbKey.Items[i].ToString().Contains(txtDetailFind.Text))
                {
                    cbbKey.SelectedIndex = i;
                    return;
                }
            }
        }


        private void ExecuteJSCall(string strCoordinate)
        {
            int hWnd = (int)WinAPI.FindWindow(null, string.Format("JSCall"));

            if (hWnd <= 0)
            {
                System.Diagnostics.ProcessStartInfo run = new System.Diagnostics.ProcessStartInfo();
                run.FileName = string.Format("{0}\\JSCall.exe", Global.StartupPath);
                System.Diagnostics.Process.Start(run);
            }

            int nRetryCount = 0;
            while (nRetryCount < 10)
            {
                hWnd = (int)WinAPI.FindWindow(null, string.Format("JSCall"));
                if (hWnd > 0)
                {
                    break;
                }
                else
                {
                    nRetryCount++;
                    System.Threading.Thread.Sleep(500);
                }
            }

            if (hWnd > 0)
            {
                //IntPtr buffer = IntPtrAlloc(strCoordinate);
                COPYDATASTRUCT copyData = new COPYDATASTRUCT();
                copyData.lpData = strCoordinate;
                copyData.cbData = strCoordinate.Length;
                IntPtr copyDataBuff = IntPtrAlloc(copyData);

                WinAPI.SendMessage((IntPtr)hWnd, WinAPI.WM_COPYDATA, IntPtr.Zero, copyDataBuff);
            }
            else
            {
                MessageBoxEx.Show("Not Found JSCall");
            }
        }

        private void ExcuteDVRPlayer(int tid, int year, int month, int day, int hour, int minute, int second)
        {
            Terminal_DvrInfo pTerminalDVRInfo = SystemConfig.m_mapTerminalDVRInfo[tid];
            if (pTerminalDVRInfo != null && SystemConfig.m_mapDVRInfo.ContainsKey(pTerminalDVRInfo.dvrID))
            {
                int hWnd = (int)WinAPI.FindWindow(null, string.Format("DVRPlayer"));

                if (hWnd <= 0)
                {
                    System.Diagnostics.ProcessStartInfo run = new System.Diagnostics.ProcessStartInfo();
                    run.FileName = string.Format("{0}\\DVRPlayer.exe", Global.StartupPath);
                    System.Diagnostics.Process.Start(run);
                }

                int nRetryCount = 0;
                while (nRetryCount < 10)
                {
                    hWnd = (int)WinAPI.FindWindow(null, string.Format("DVRPlayer"));
                    if (hWnd > 0)
                    {
                        break;
                    }
                    else
                    {
                        nRetryCount++;
                        System.Threading.Thread.Sleep(500);
                    }
                }

                if (hWnd > 0)
                {

                    DvrInfo pDVRInfo = SystemConfig.m_mapDVRInfo[pTerminalDVRInfo.dvrID];

                    DVRConfig dvrConfig = new DVRConfig();
                    Common.memcpy(dvrConfig.ip, 0, Common.GetBytes(pDVRInfo.dvrIP), 0, Common.GetLength(pDVRInfo.dvrIP));
                    Common.memcpy(dvrConfig.id, 0, Common.GetBytes(pDVRInfo.dvrLoginID), 0, Common.GetLength(pDVRInfo.dvrLoginID));
                    Common.memcpy(dvrConfig.pwd, 0, Common.GetBytes(pDVRInfo.dvrLoginPW), 0, Common.GetLength(pDVRInfo.dvrLoginPW));

                    DateTime eventTime = new DateTime(year, month, day, hour, minute, second);
                    eventTime.AddSeconds(-pDVRInfo.prevTime);
                    dvrConfig.port = pDVRInfo.dvrPort;
                    dvrConfig.ti.year = (ushort)eventTime.Year;
                    dvrConfig.ti.mon = (byte)eventTime.Month;
                    dvrConfig.ti.day = (byte)eventTime.Day;
                    dvrConfig.ti.hour = (byte)eventTime.Hour;
                    dvrConfig.ti.min = (byte)eventTime.Minute;
                    dvrConfig.ti.sec = (byte)eventTime.Second;

                    dvrConfig.channel[0] = pTerminalDVRInfo.chnl[0];
                    dvrConfig.channel[1] = pTerminalDVRInfo.chnl[1];

                    ////IntPtr buffer = IntPtrAlloc(strCoordinate);
                    //COPYDATASTRUCT_DVR copyData = new COPYDATASTRUCT_DVR();
                    //copyData.cbData = Marshal.SizeOf(dvrConfig);
                    //copyData.lpData = DataManager.StructToByte(dvrConfig);
                    //IntPtr copyDataBuff = IntPtrAlloc(copyData);


                    COPYDATASTRUCT_DVR copyData = new COPYDATASTRUCT_DVR();
                    copyData.dwData = (IntPtr)(0x0400 + 105);
                    copyData.cbData = Marshal.SizeOf(dvrConfig);
                    byte[] dvrConfigArr = DataManager.StructToByte(dvrConfig);
                    IntPtr unmanagedPointer = Marshal.AllocHGlobal(dvrConfigArr.Length);
                    Marshal.Copy(dvrConfigArr, 0, unmanagedPointer, dvrConfigArr.Length);
                    copyData.lpData = unmanagedPointer;
                    IntPtr copyDataBuff = IntPtrAlloc(copyData);
                    //IntPtr copyDataBuff = Marshal.AllocHGlobal(Marshal.SizeOf(copyData));
                    //Marshal.StructureToPtr(copyData, copyDataBuff, true);

                    WinAPI.SendMessage((IntPtr)hWnd, WinAPI.WM_COPYDATA, IntPtr.Zero, copyDataBuff);

                    Marshal.FreeCoTaskMem(copyData.lpData);
                    Marshal.FreeCoTaskMem(copyDataBuff);
                }
                else
                {
                    MessageBoxEx.Show("Not Found DVRPlayer");
                }
            }

        }

        public static IntPtr IntPtrAlloc<T>(T param)
        {
            IntPtr retval = Marshal.AllocHGlobal(Marshal.SizeOf(param));
            Marshal.StructureToPtr(param, retval, false);
            return (retval);
        }


        [StructLayout(LayoutKind.Sequential)]
        public struct COPYDATASTRUCT
        {
            public IntPtr dwData;
            public int cbData;
            public string lpData;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct COPYDATASTRUCT_DVR
        {
            public IntPtr dwData;
            public int cbData;
            public IntPtr lpData;
        }

        private void btnSaveEx_Click(object sender, EventArgs e)
        {
            SaveExLogAuthResult dlg = new SaveExLogAuthResult();
            dlg.m_lsvItem = lsvData.Items;
            dlg.ShowDialog();

        }

        private void cbbKey_SelectedIndexChanged(object sender, EventArgs e)
        {
            isChangeSearchCondition = true;
        }

        private void cbbResult_SelectedIndexChanged(object sender, EventArgs e)
        {
            isChangeSearchCondition = true;
        }

        private void cbbMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            isChangeSearchCondition = true;
        }



    }
}

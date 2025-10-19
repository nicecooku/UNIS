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

namespace unis.presentation.view.menu
{
    public partial class ucLogAuditServer : UserControl, IBasicStyle
    {
        public ucLogAuditServer()
        {
            InitializeComponent();

            if (SystemConfig.LogonInfo.uid != 0) // 마스타 권한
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
            lblSection.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SECTION);
            lblDetail.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DETAIL);
            lblContent.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONTENT);

            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SEARCH);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDM_FILESAVE);
            btnPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT);

            col_date.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DATE);
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_section.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SECTION);
            col_detail.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DETAIL);
            col_target.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TARGET);
            col_proc.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONTENT);
            col_remark.Text = MultiLanguage.GetText(MultiLanUnique.TDC_REMARK);

            // 분류
            cbbSection.Items.Clear();
            cbbSection.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
            cbbSection.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL));
            cbbSection.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_USER));
            cbbSection.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_VISITOR));
            cbbSection.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_BLACKLIST));
            cbbSection.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_ACCESS));
            cbbSection.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_LOCATION));
            cbbSection.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TNA));
            cbbSection.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MEAL));
            cbbSection.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SYSTEM));
            cbbSection.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_LOG));
            //cbbSection.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_DATA_QUERY));
            cbbSection.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_TERMINAL_CONTROL));
            cbbSection.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_MANAGEMENT));
            cbbSection.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SETTING));
            cbbSection.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_ENVIRONMENT_SETTINGS));
            cbbSection.SelectedIndex = 0;

            // 상세 분류
            cbbDetail.Items.Clear();
            cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
            cbbDetail.SelectedIndex = 0;

            // 작업
            cbbProcess.Items.Clear();
            cbbProcess.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
            cbbProcess.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH));
            cbbProcess.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_REGISTER));
            cbbProcess.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY));
            cbbProcess.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DELETE));
            cbbProcess.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEND));
            cbbProcess.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_APPLY));
            cbbProcess.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_CHANGE_BLACKLIST));
            cbbProcess.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_RELEASE));

            cbbProcess.SelectedIndex = 0;

        }

        public void InitFont(Font font)
        {
            this.Font = font;
        }

        public void InitData()
        { }

        public void Destroy()
        { }
        #endregion

        private void cbbSection_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbbDetail.Items.Clear();
            cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));

            if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL))
            {
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BASIC_INFO));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_FIRMWARE_UPGRADE));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_SETUP_TERMINAL));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_SETUP_MCP));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_SET_TERMINAL_ADMIN));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_USERFILE_DOWNLOAD));
            }
            else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_USER))
            {
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BASIC_INFO));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_USERDOWNLOAD));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_TERMINAL_USER_MGR));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_MKEY_MANAGEMENT));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_EXPORTUSERTOUSB));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_GETUSERFROMFILE));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CODE_TA));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CODE_MEAL));
                cbbProcess.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTO_SYNC));
                    
            }
            else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_VISITOR))
            {
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BASIC_INFO));
            }
            else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_BLACKLIST))
            {
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BASIC_INFO));
            }
            else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_ACCESS))
            {
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_ADD_AC_TIMEZONE));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_ADD_AC_ACCESSTIME));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_ADD_AC_ACCESSAREA));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_ADD_AC_ACCESSGROUP));
            }
            else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_LOCATION))
            {
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_MAPSETTERMINAL));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_MAPSETDRAWING));
            }
            else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TNA))
            {
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_REG_WORK_SHIFT));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_REG_WORK_TYPE));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_SET_EMPLOYE_WORK));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_REG_RATEOFPAY));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_SET_SPECIAL_SHIFT));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_PROC_EMPLOYEE_WORK));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_PROC_WORK_SUMMARY));
            }
            else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MEAL))
            {
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_REG_MEAL_CODE1));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_REG_MEAL_CODE2));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_SET_MEAL_COST));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_PROC_MEAL_MANUALLY));
            }
            else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDM_SYSTEM))
            {
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_CHANGE_MASTERPW));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDT_SERVICECONTROL));
            }
            else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDM_LOG))
            {
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ACCESSLOG));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_AUDITSERVER));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_AUDITTERMINAL));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_CLIENTLOG));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MAP_EVENT_LOG));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_LOG_TEMP_RECORD));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_LOG_TERMINAL_COMMAND));

                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_CREATE_LOG));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_MERGE_LOG));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_IMPORT_LOG));

            }
            else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDM_TERMINAL_CONTROL))
            {
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_RESET_EMGCY_STATUS));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_LOCKDOWN));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_RELEASE_LOCKDOWN));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_DOOROPEN));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_DOORUNLOCK));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_DOORLOCK));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SEND_NOTICE));
            }
            else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDM_MANAGEMENT))
            {
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TITLE));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_MNG_HOLIDAY));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_MNG_AUTHORITY));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_MNG_ANTIPASSBACK));
            }
            else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDM_SETTING))
            {
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_WIEGANDIN));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_CARDLAYOUT));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_ACCESSGROUP_SHIFT));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_MOBILEKEY));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDM_SET_DVR));
            }
            else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDM_ENVIRONMENT_SETTINGS))
            {
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_LOCAL_OPTION));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_SERVER_CONNECT));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_ALARM_POPUP));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_PICTURE_POPUP));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_SERVER_OPTION));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_FP_OPTION));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_EMERGENCY_OPTION));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_NECESSARY_CONTENTS));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_MAIL_OPTION));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_PWD_SECURITY));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_TNA_OPTION));
                cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_ELSE_OPTION));
            }
            else
            { }

            cbbDetail.SelectedIndex = 0;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            lsvData.Items.Clear();

            if (SystemConfig.LogonInfo.uid != 0) // 마스타 권한
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }

            if (dtpStartDate.Value > dtpEndDate.Value)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_RANGE));
                return;
            }

            string strSql = "";
            AddSearchCondition(ref strSql);

            int nCount = 0;
            byte retVal = SocketManager.UDBClient.dbGetRecordCount("tAuditServer", strSql, ref nCount);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                if (nCount < 1)
                {
                    toolTip.SetToolTip(lsvData, string.Format("Count: 0"));
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SEARCH_RESULT));
                    return;
                }
                else if (nCount > SystemConfig.RemoteConfig.General.SearchLstMaxCnt)
                {
                    MessageBoxEx.Show(string.Format("{0} Count: {1}", MultiLanguage.GetText(MultiLanUnique.TDS_EXCEEDMAXCOUNT), nCount));
                    return;
                }
            }

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            string str, strName;
            byte[] d_eventtime = new byte[15]; byte[] l_eventtime = new byte[4];
            byte[] d_logonid = new byte[4]; byte[] l_logonid = new byte[4];
            byte[] d_section = new byte[4]; byte[] l_section = new byte[4];
            byte[] d_detail = new byte[4]; byte[] l_detail = new byte[4];
            byte[] d_process = new byte[4]; byte[] l_process = new byte[4];
            byte[] d_target = new byte[31]; byte[] l_target = new byte[4];
            byte[] d_remark = new byte[128]; byte[] l_remark = new byte[4];

            int nIdx = 0;
            strSql += " Order by C_EventTime Desc";
            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead("tAuditServer", 7, strSql,
               "C_EventTime", UDBClient.DefColType.COL_CHAR, d_eventtime, d_eventtime.Length, l_eventtime,
               "L_LogonID", UDBClient.DefColType.COL_LONG, d_logonid, d_logonid.Length, l_logonid,
               "L_Section", UDBClient.DefColType.COL_LONG, d_section, d_section.Length, l_section,
               "L_Detail", UDBClient.DefColType.COL_LONG, d_detail, d_detail.Length, l_detail,
               "L_Process", UDBClient.DefColType.COL_LONG, d_process, d_process.Length, l_process,
               "C_Target", UDBClient.DefColType.COL_VCHAR, d_target, d_target.Length, l_target,
               "C_Remark", UDBClient.DefColType.COL_VCHAR, d_remark, d_remark.Length, l_remark);
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        string strEventTime = Common.GetString(d_eventtime, 0, BitConverter.ToInt32(l_eventtime, 0));
                        int nLogonID = BitConverter.ToInt32(d_logonid, 0);
                        int nSection = BitConverter.ToInt32(d_section, 0);
                        int nDetail = BitConverter.ToInt32(d_detail, 0);
                        int nProcess = BitConverter.ToInt32(d_process, 0);
                        string strTarget = Common.GetString(d_target, 0, BitConverter.ToInt32(l_target, 0));
                        string strRemark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));

                        // 작업 시간
                        str = strEventTime.Insert(12, ":").Insert(10, ":").Insert(8, " ").Insert(6, "-").Insert(4, "-");
                        ListViewItem lvi = new ListViewItem(str);
                        // Logon ID, 이름 얻기
                        if (nLogonID < 0)
                            strName = "Global Master";
                        else if (nLogonID == 0)
                            strName = MultiLanguage.GetText(MultiLanUnique.TDS_MASTER_ADMIN); // 마스타 로그온
                        else
                            strName = SystemConfig.UserInfo.GetUser(nLogonID).Name;
                        str = string.Format("{0} : {1}", nLogonID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), strName);
                        lvi.SubItems.Add(str);
                        // 작업 분류
                        if (nSection == (int)LOG.SECTION_MONITORING) str = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MONITOR);
                        else if (nSection == (int)LOG.SECTION_TERMINAL) str = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL);
                        else if (nSection == (int)LOG.SECTION_EMPLOYEE) str = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_USER);
                        else if (nSection == (int)LOG.SECTION_VISITOR) str = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_VISITOR);
                        else if (nSection == (int)LOG.SECTION_BLACKLIST) str = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_BLACKLIST);
                        else if (nSection == (int)LOG.SECTION_ACCESS) str = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_ACCESS);
                        else if (nSection == (int)LOG.SECTION_LOCATION) str = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_LOCATION);
                        else if (nSection == (int)LOG.SECTION_TNA) str = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TNA);
                        else if (nSection == (int)LOG.SECTION_MEAL) str = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MEAL);
                        else if (nSection == (int)LOG.SECTION_SYSTEM) str = MultiLanguage.GetText(MultiLanUnique.TDM_SYSTEM);
                        else if (nSection == (int)LOG.SECTION_LOG) str = MultiLanguage.GetText(MultiLanUnique.TDM_LOG);
                        //else if (nSection == (int)LOG.SECTION_DATA) str = MultiLanguage.GetText(MultiLanUnique.TDM_DATA_QUERY);
                        else if (nSection == (int)LOG.SECTION_TERMINAL_CONTROL) str = MultiLanguage.GetText(MultiLanUnique.TDM_TERMINAL_CONTROL);
                        else if (nSection == (int)LOG.SECTION_MANAGEMENT) str = MultiLanguage.GetText(MultiLanUnique.TDM_MANAGEMENT);
                        else if (nSection == (int)LOG.SECTION_SETTING) str = MultiLanguage.GetText(MultiLanUnique.TDM_SETTING);
                        else if (nSection == (int)LOG.SECTION_ENVIRONMENT) str = MultiLanguage.GetText(MultiLanUnique.TDM_ENVIRONMENT_SETTINGS);
                        else str = MultiLanguage.GetText(MultiLanUnique.TDS_OTHER);
                        lvi.SubItems.Add(str);

                        // 상세 분류
                        if (nDetail == (int)LOG.DETAIL_INFOMATION) str = MultiLanguage.GetText(MultiLanUnique.TDS_BASIC_INFO);
                        // 단말기
                        else if (nDetail == (int)LOG.DETAIL_INFOMATION) str = MultiLanguage.GetText(MultiLanUnique.TDS_BASIC_INFO);
                        else if (nDetail == (int)LOG.DETAIL_FIRMWARE) str = MultiLanguage.GetText(MultiLanUnique.TDT_FIRMWARE_UPGRADE);
                        else if (nDetail == (int)LOG.DETAIL_TERMINAL_OPTION) str = MultiLanguage.GetText(MultiLanUnique.TDT_SETUP_TERMINAL);
                        else if (nDetail == (int)LOG.DETAIL_MCP_OPTION) str = MultiLanguage.GetText(MultiLanUnique.TDT_SETUP_MCP);
                        else if (nDetail == (int)LOG.DETAIL_ASSIGN_ADMIN) str = MultiLanguage.GetText(MultiLanUnique.TDT_SET_TERMINAL_ADMIN);
                        else if (nDetail == (int)LOG.DETAIL_USERFILE) str = MultiLanguage.GetText(MultiLanUnique.TDT_USERFILE_DOWNLOAD);
                        // 사용자        
                        else if (nDetail == (int)LOG.DETAIL_SEND_TERMINAL) str = MultiLanguage.GetText(MultiLanUnique.TDT_USERDOWNLOAD);
                        else if (nDetail == (int)LOG.DETAIL_TERMINAL_USER) str = MultiLanguage.GetText(MultiLanUnique.TDT_TERMINAL_USER_MGR);

                        else if (nDetail == (int)LOG.DETAIL_MOBILECARD) str = MultiLanguage.GetText(MultiLanUnique.TDT_MKEY_MANAGEMENT);
                        else if (nDetail == (int)LOG.DETAIL_EXPORTUSER_USB) str = MultiLanguage.GetText(MultiLanUnique.TDT_EXPORTUSERTOUSB);
                        else if (nDetail == (int)LOG.DETAIL_IMPORTUSER_FILE) str = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_GETUSERFROMFILE);
                        else if (nDetail == (int)LOG.DETAIL_ACCESSGROUP_CHANGE) str = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP);
                        else if (nDetail == (int)LOG.DETAIL_SCHEDULE_CHANGE) str = MultiLanguage.GetText(MultiLanUnique.TDS_CODE_TA);
                        else if (nDetail == (int)LOG.DETAIL_MEALCODE_CHANGE) str = MultiLanguage.GetText(MultiLanUnique.TDS_CODE_MEAL);
                        // 출입통제
                        else if (nDetail == (int)LOG.DETAIL_TIMEZONE) str = MultiLanguage.GetText(MultiLanUnique.TDT_ADD_AC_TIMEZONE);
                        else if (nDetail == (int)LOG.DETAIL_ACCESSTIME) str = MultiLanguage.GetText(MultiLanUnique.TDT_ADD_AC_ACCESSTIME);
                        else if (nDetail == (int)LOG.DETAIL_ACCESSAREA) str = MultiLanguage.GetText(MultiLanUnique.TDT_ADD_AC_ACCESSAREA);
                        else if (nDetail == (int)LOG.DETAIL_ACCESSGROUP) str = MultiLanguage.GetText(MultiLanUnique.TDT_ADD_AC_ACCESSGROUP);
                        // 맵
                        else if (nDetail == (int)LOG.DETAIL_TERMINALPOSITION) str = MultiLanguage.GetText(MultiLanUnique.TDT_MAPSETTERMINAL);
                        else if (nDetail == (int)LOG.DETAIL_DRAWINGPOSITION) str = MultiLanguage.GetText(MultiLanUnique.TDT_MAPSETDRAWING);
                        // 근태
                        else if (nDetail == (int)LOG.DETAIL_SHIFTCONFIG) str = MultiLanguage.GetText(MultiLanUnique.TDT_REG_WORK_SHIFT);
                        else if (nDetail == (int)LOG.DETAIL_SET_SCHEDULE) str = MultiLanguage.GetText(MultiLanUnique.TDT_REG_WORK_TYPE);
                        else if (nDetail == (int)LOG.DETAIL_APPLY_SCHEDULE) str = MultiLanguage.GetText(MultiLanUnique.TDT_SET_EMPLOYE_WORK);
                        else if (nDetail == (int)LOG.DETAIL_RATEOFPAY) str = MultiLanguage.GetText(MultiLanUnique.TDT_REG_RATEOFPAY);
                        else if (nDetail == (int)LOG.DETAIL_SET_SPECIAL_SHIFT) str = MultiLanguage.GetText(MultiLanUnique.TDT_SET_SPECIAL_SHIFT);
                        else if (nDetail == (int)LOG.DETAIL_PROC_EMPLOYEE) str = MultiLanguage.GetText(MultiLanUnique.TDT_PROC_EMPLOYEE_WORK);
                        else if (nDetail == (int)LOG.DETAIL_PROC_SUMMARY) str = MultiLanguage.GetText(MultiLanUnique.TDT_PROC_WORK_SUMMARY);
                        // 식수                        
                        else if (nDetail == (int)LOG.DETAIL_MEAL_CODE1) str = MultiLanguage.GetText(MultiLanUnique.TDT_REG_MEAL_CODE1);
                        else if (nDetail == (int)LOG.DETAIL_MEAL_CODE2) str = MultiLanguage.GetText(MultiLanUnique.TDT_REG_MEAL_CODE2);
                        else if (nDetail == (int)LOG.DETAIL_SET_MEAL_COST) str = MultiLanguage.GetText(MultiLanUnique.TDT_SET_MEAL_COST);
                        else if (nDetail == (int)LOG.DETAIL_PROC_MEAL_MANUALLY) str = MultiLanguage.GetText(MultiLanUnique.TDT_PROC_MEAL_MANUALLY);
                        //시스템
                        else if (nDetail == (int)LOG.DETAIL_CHANGE_MASTER_PWD) str = MultiLanguage.GetText(MultiLanUnique.TDT_CHANGE_MASTERPW);
                        else if (nDetail == (int)LOG.DETAIL_SERVICE_MANAGER) str = MultiLanguage.GetText(MultiLanUnique.TDT_SERVICECONTROL);
                        // 로그
                        else if (nDetail == (int)LOG.DETAIL_ACCESS_LOG) str = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ACCESSLOG);
                        //else if (nDetail == (int)LOG.DETAIL_SERVERL_AUDIT_LOG) str=MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_AUDITSERVER);                        
                        else if (nDetail == (int)LOG.DETAIL_TERMINAL_AUDIT_LOG) str = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_AUDITTERMINAL);
                        else if (nDetail == (int)LOG.DETAIL_ADMINLOGON_AUDIT_LOG) str = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_CLIENTLOG);
                        else if (nDetail == (int)LOG.DETAIL_TERMINAL_EVENT_LOG) str = MultiLanguage.GetText(MultiLanUnique.TDC_MAP_EVENT_LOG);
                        else if (nDetail == (int)LOG.DETAIL_TEMP_RECORD) str = MultiLanguage.GetText(MultiLanUnique.TDS_LOG_TEMP_RECORD);
                        else if (nDetail == (int)LOG.DETAIL_TERMINAL_COMMAND) str = MultiLanguage.GetText(MultiLanUnique.TDS_LOG_TERMINAL_COMMAND);
                        else if (nDetail == (int)LOG.DETAIL_CREATE_LOGFILE) str = MultiLanguage.GetText(MultiLanUnique.TDM_CREATE_LOG);
                        else if (nDetail == (int)LOG.DETAIL_MERGE_LOGFILE) str = MultiLanguage.GetText(MultiLanUnique.TDM_MERGE_LOG);
                        else if (nDetail == (int)LOG.DETAIL_IMPORTLOG_FILE) str = MultiLanguage.GetText(MultiLanUnique.TDM_IMPORT_LOG);
                        // 단말기 제어
                        else if (nDetail == (int)LOG.DETAIL_RESET_EMERGENCY) str = MultiLanguage.GetText(MultiLanUnique.TDM_RESET_EMGCY_STATUS);
                        else if (nDetail == (int)LOG.DETAIL_LOCKDOWN) str = MultiLanguage.GetText(MultiLanUnique.TDM_SET_LOCKDOWN);
                        else if (nDetail == (int)LOG.DETAIL_REREASE_LOCKDOWN) str = MultiLanguage.GetText(MultiLanUnique.TDM_RELEASE_LOCKDOWN);
                        else if (nDetail == (int)LOG.DETAIL_OPEN) str = MultiLanguage.GetText(MultiLanUnique.TDM_DOOROPEN);
                        else if (nDetail == (int)LOG.DETAIL_UNLOCK) str = MultiLanguage.GetText(MultiLanUnique.TDM_DOORUNLOCK);
                        else if (nDetail == (int)LOG.DETAIL_LOCK) str = MultiLanguage.GetText(MultiLanUnique.TDM_DOORLOCK);
                        else if (nDetail == (int)LOG.DETAIL_SEND_NOTICE) str = MultiLanguage.GetText(MultiLanUnique.TDM_SEND_NOTICE);
                        // 관리
                        else if (nDetail == (int)LOG.DETAIL_COMPANY_BRANCH) str = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
                        else if (nDetail == (int)LOG.DETAIL_COMPANY_DEPARTMENT) str = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
                        else if (nDetail == (int)LOG.DETAIL_COMPANY_TITLE) str = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE);
                        else if (nDetail == (int)LOG.DETAIL_HOLIDAY) str = MultiLanguage.GetText(MultiLanUnique.TDM_MNG_HOLIDAY);
                        else if (nDetail == (int)LOG.DETAIL_AUTHORITY) str = MultiLanguage.GetText(MultiLanUnique.TDM_MNG_AUTHORITY);
                        else if (nDetail == (int)LOG.DETAIL_ANTIPASSBACK) str = MultiLanguage.GetText(MultiLanUnique.TDM_MNG_ANTIPASSBACK);
                        // 설정
                        else if (nDetail == (int)LOG.DETAIL_SET_WIEGAND_FORMAT) str = MultiLanguage.GetText(MultiLanUnique.TDM_SET_WIEGANDIN);
                        else if (nDetail == (int)LOG.DETAIL_SET_CARD_LAYOUT) str = MultiLanguage.GetText(MultiLanUnique.TDM_SET_CARDLAYOUT);
                        else if (nDetail == (int)LOG.DETAIL_SET_ACCESSGROUP_SHIFT) str = MultiLanguage.GetText(MultiLanUnique.TDM_SET_ACCESSGROUP_SHIFT);
                        else if (nDetail == (int)LOG.DETAIL_SET_MOBILECARD) str = MultiLanguage.GetText(MultiLanUnique.TDM_SET_MOBILEKEY);
                        else if (nDetail == (int)LOG.DETAIL_SET_DVR_CONFIG) str = MultiLanguage.GetText(MultiLanUnique.TDM_SET_DVR);
                        // 환경설정
                        else if (nDetail == (int)LOG.DETAIL_LOCAL_GENERAL) str = MultiLanguage.GetText(MultiLanUnique.TDC_SET_LOCAL_OPTION);
                        else if (nDetail == (int)LOG.DETAIL_LOCAL_CONNECT) str = MultiLanguage.GetText(MultiLanUnique.TDC_SET_SERVER_CONNECT);
                        else if (nDetail == (int)LOG.DETAIL_LOCAL_ALARM) str = MultiLanguage.GetText(MultiLanUnique.TDC_SET_ALARM_POPUP);
                        else if (nDetail == (int)LOG.DETAIL_LOCAL_PICTURE) str = MultiLanguage.GetText(MultiLanUnique.TDC_SET_PICTURE_POPUP);
                        else if (nDetail == (int)LOG.DETAIL_SERVER_GENERAL) str = MultiLanguage.GetText(MultiLanUnique.TDC_SET_SERVER_OPTION);
                        else if (nDetail == (int)LOG.DETAIL_SERVER_FINGERPRINT) str = MultiLanguage.GetText(MultiLanUnique.TDC_SET_FP_OPTION);
                        else if (nDetail == (int)LOG.DETAIL_SERVER_EMERGENCY) str = MultiLanguage.GetText(MultiLanUnique.TDC_SET_EMERGENCY_OPTION);
                        else if (nDetail == (int)LOG.DETAIL_SERVER_NECESSARYCONTENTS) str = MultiLanguage.GetText(MultiLanUnique.TDC_SET_NECESSARY_CONTENTS);
                        else if (nDetail == (int)LOG.DETAIL_SERVER_MAIL) str = MultiLanguage.GetText(MultiLanUnique.TDC_SET_MAIL_OPTION);
                        else if (nDetail == (int)LOG.DETAIL_SERVER_PWD_SECURITY) str = MultiLanguage.GetText(MultiLanUnique.TDC_SET_PWD_SECURITY);
                        else if (nDetail == (int)LOG.DETAIL_SERVER_TNA) str = MultiLanguage.GetText(MultiLanUnique.TDC_SET_TNA_OPTION);
                        else if (nDetail == (int)LOG.DETAIL_SERVER_OTHERMODULE) str = MultiLanguage.GetText(MultiLanUnique.TDC_SET_ELSE_OPTION);
                        else str = MultiLanguage.GetText(MultiLanUnique.TDS_OTHER);
                        lvi.SubItems.Add(str);

                        // 처리 내용
                        if (nProcess == (int)LOG.PROC_SEARCH) str = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH);
                        else if (nProcess == (int)LOG.PROC_INSERT) str = MultiLanguage.GetText(MultiLanUnique.TDS_REGISTER);
                        else if (nProcess == (int)LOG.PROC_MODIFY) str = MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY);
                        else if (nProcess == (int)LOG.PROC_DELETE) str = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE);
                        else if (nProcess == (int)LOG.PROC_SEND) str = MultiLanguage.GetText(MultiLanUnique.TDS_SEND);
                        else if (nProcess == (int)LOG.PROC_APPLY) str = MultiLanguage.GetText(MultiLanUnique.TDS_APPLY);
                        else if (nProcess == (int)LOG.PROC_BLACKLIST) str = MultiLanguage.GetText(MultiLanUnique.TDC_CHANGE_BLACKLIST);
                        else if (nProcess == (int)LOG.PROC_BLACKLIST_RELEASE) str = MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_RELEASE);
                        else if (nProcess == (int)LOG.PROC_AUTODOWNLOAD) str = MultiLanguage.GetText(MultiLanUnique.TDS_AUTO_SYNC);
                        else if (nProcess == (int)JOB.DOOR_OPEN) str = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL31);
                        else if (nProcess == (int)JOB.DOOR_UNLOCK) str = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL32);
                        else if (nProcess == (int)JOB.DOOR_LOCK) str = MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL33);
                        else str = MultiLanguage.GetText(MultiLanUnique.TDS_OTHER);
                        lvi.SubItems.Add(str);
                        // 작업 대상
                        lvi.SubItems.Add(strTarget);
                        // 기타 사항
                        lvi.SubItems.Add(strRemark);

                        lsvData.Items.Add(lvi);
                        nIdx++;
                        WaitDialog.Message( Global.strProcessing, nIdx, nCount);
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    MessageBoxEx.Show("[FR:tAuditServer] Fail to get AuditServer");
                }
            }
            finally
            {
                retVal = SocketManager.UDBClient.dbFetchEnd();
                WaitDialog.Close();
                toolTip.SetToolTip(lsvData, string.Format("Count: {0}", nIdx));
            }
        }
        void onUpdateMsg(int tCount, int cCount, string msg)
        {
            //string str = string.Format("{0} ({1}/{2})", msg, cCount, tCount);
            WaitDialog.Message(msg, cCount, tCount);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (lsvData.Items.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SEARCH_RESULT));
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.InitialDirectory = @"C:\";
            sfd.Filter = "CSV Files (*.csv) |*.csv";
            sfd.FileName = string.Format("AuditServerLog_{0}.csv", DateTime.Now.ToString("yyyyMMdd"));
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

                bool ret = lsvData.SaveTextFile(sfd.FileName, 0);

                WaitDialog.Close();

                if (ret) MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_FILESAVE), "", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (lsvData.Items.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SEARCH_RESULT));
                return;
            }

            ctmPrint.Show(btnPrint, new Point());
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (SystemConfig.LogonInfo.uid != 0) // 마스타 권한
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY));
                return;
            }
            if (lsvData.Items.Count < 1)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NOTEXIST_DELETELIST));
                return;
            }

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE), "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            WaitDialog.Show(true);

            string strSql = "";
            AddSearchCondition(ref strSql);

            byte retVal = SocketManager.UDBClient.dbRecordDelete("tAuditServer", strSql);
            WaitDialog.Close();

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                lsvData.Items.Clear();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE));
            }
            else
            {
                MessageBoxEx.Show("[D:tAuditServer] Fail to delete AuditServer");
            }
        }

        private void AddSearchCondition(ref string strSql)
        {
            string strFilter = "";

            if (dtpStartDate.Checked)
            {
                strFilter = string.Format(" C_EventTime >= '{0}00'", dtpStartDate.Value.ToString("yyyyMMddHHmm"));
                if (string.IsNullOrEmpty(strSql))
                    strSql += "where";
                strSql += strFilter;
            }

            if (dtpEndDate.Checked)
            {
                strFilter = string.Format(" C_EventTime <= '{0}59'", dtpEndDate.Value.ToString("yyyyMMddHHmm"));
                if (string.IsNullOrEmpty(strSql))
                    strSql += "where";
                else
                    strSql += " and ";
                strSql += strFilter;
            }


            if (cbbSection.SelectedIndex != 0)
            {
                int nSection = 0;
                if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL))
                    nSection = (int)LOG.SECTION_TERMINAL;
                else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_USER))
                    nSection = (int)LOG.SECTION_EMPLOYEE;
                else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_VISITOR))
                    nSection = (int)LOG.SECTION_VISITOR;
                else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_BLACKLIST))
                    nSection = (int)LOG.SECTION_BLACKLIST;
                else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_ACCESS))
                    nSection = (int)LOG.SECTION_ACCESS;
                else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_LOCATION))
                    nSection = (int)LOG.SECTION_LOCATION;
                else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TNA))
                    nSection = (int)LOG.SECTION_TNA;
                else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MEAL))
                    nSection = (int)LOG.SECTION_MEAL;
                else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDM_SYSTEM))
                    nSection = (int)LOG.SECTION_SYSTEM;
                else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDM_LOG))
                    nSection = (int)LOG.SECTION_LOG;
                //else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDM_DATA_QUERY))
                //    nSection = (int)LOG.SECTION_DATA;
                else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDM_TERMINAL_CONTROL))
                    nSection = (int)LOG.SECTION_TERMINAL_CONTROL;
                else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDM_MANAGEMENT))
                    nSection = (int)LOG.SECTION_MANAGEMENT;
                else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDM_SETTING))
                    nSection = (int)LOG.SECTION_SETTING;
                else if (cbbSection.Text == MultiLanguage.GetText(MultiLanUnique.TDM_ENVIRONMENT_SETTINGS))
                    nSection = (int)LOG.SECTION_ENVIRONMENT;

                if (string.IsNullOrEmpty(strSql))
                    strSql += "where";
                else
                    strSql += " and ";
                strSql += string.Format(" L_Section = {0}", nSection);
            }

            if (cbbDetail.SelectedIndex != 0)
            {
                int nDetail = 0;

                // 단말기
                if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_BASIC_INFO))
                    nDetail = (int)LOG.DETAIL_INFOMATION;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_FIRMWARE_UPGRADE))
                    nDetail = (int)LOG.DETAIL_FIRMWARE;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_SETUP_TERMINAL))
                    nDetail = (int)LOG.DETAIL_TERMINAL_OPTION;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_SETUP_MCP))
                    nDetail = (int)LOG.DETAIL_MCP_OPTION;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_SET_TERMINAL_ADMIN))
                    nDetail = (int)LOG.DETAIL_ASSIGN_ADMIN;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_USERFILE_DOWNLOAD))
                    nDetail = (int)LOG.DETAIL_USERFILE;
                // 사용자        
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_USERDOWNLOAD))
                    nDetail = (int)LOG.DETAIL_SEND_TERMINAL;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_TERMINAL_USER_MGR))
                    nDetail = (int)LOG.DETAIL_TERMINAL_USER;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_MKEY_MANAGEMENT))
                    nDetail = (int)LOG.DETAIL_MOBILECARD;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_EXPORTUSERTOUSB))
                    nDetail = (int)LOG.DETAIL_EXPORTUSER_USB;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_GETUSERFROMFILE))
                    nDetail = (int)LOG.DETAIL_IMPORTUSER_FILE;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP))
                    nDetail = (int)LOG.DETAIL_ACCESSGROUP_CHANGE;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_CODE_TA))
                    nDetail = (int)LOG.DETAIL_SCHEDULE_CHANGE;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_CODE_MEAL))
                    nDetail = (int)LOG.DETAIL_MEALCODE_CHANGE;
                // 출입통제
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_ADD_AC_TIMEZONE))
                    nDetail = (int)LOG.DETAIL_TIMEZONE;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_ADD_AC_ACCESSTIME))
                    nDetail = (int)LOG.DETAIL_ACCESSTIME;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_ADD_AC_ACCESSAREA))
                    nDetail = (int)LOG.DETAIL_ACCESSAREA;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_ADD_AC_ACCESSGROUP))
                    nDetail = (int)LOG.DETAIL_ACCESSGROUP;
                // 맵
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_MAPSETTERMINAL))
                    nDetail = (int)LOG.DETAIL_TERMINALPOSITION;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_MAPSETDRAWING))
                    nDetail = (int)LOG.DETAIL_DRAWINGPOSITION;
                // 근태
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_REG_WORK_SHIFT))
                    nDetail = (int)LOG.DETAIL_SHIFTCONFIG;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_REG_WORK_TYPE))
                    nDetail = (int)LOG.DETAIL_SET_SCHEDULE;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_SET_EMPLOYE_WORK))
                    nDetail = (int)LOG.DETAIL_APPLY_SCHEDULE;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_REG_RATEOFPAY))
                    nDetail = (int)LOG.DETAIL_RATEOFPAY;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_SET_SPECIAL_SHIFT))
                    nDetail = (int)LOG.DETAIL_SET_SPECIAL_SHIFT;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_PROC_EMPLOYEE_WORK))
                    nDetail = (int)LOG.DETAIL_PROC_EMPLOYEE;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_PROC_WORK_SUMMARY))
                    nDetail = (int)LOG.DETAIL_PROC_SUMMARY;
                // 식수
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_REG_MEAL_CODE1))
                    nDetail = (int)LOG.DETAIL_MEAL_CODE1;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_REG_MEAL_CODE2))
                    nDetail = (int)LOG.DETAIL_MEAL_CODE2;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_SET_MEAL_COST))
                    nDetail = (int)LOG.DETAIL_SET_MEAL_COST;
                //시스템
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_CHANGE_MASTERPW))
                    nDetail = (int)LOG.DETAIL_CHANGE_MASTER_PWD;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDT_SERVICECONTROL))
                    nDetail = (int)LOG.DETAIL_SERVICE_MANAGER;
                // 로그
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ACCESSLOG))
                    nDetail = (int)LOG.DETAIL_ACCESS_LOG;
                //else if (cbbDetail.Text ==MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_AUDITSERVER))
                //    nDetail = (int)LOG.DETAIL_SERVERL_AUDIT_LOG;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_AUDITTERMINAL))
                    nDetail = (int)LOG.DETAIL_TERMINAL_AUDIT_LOG;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_CLIENTLOG))
                    nDetail = (int)LOG.DETAIL_ADMINLOGON_AUDIT_LOG;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDC_MAP_EVENT_LOG))
                    nDetail = (int)LOG.DETAIL_TERMINAL_EVENT_LOG;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_LOG_TEMP_RECORD))
                    nDetail = (int)LOG.DETAIL_TEMP_RECORD;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_LOG_TERMINAL_COMMAND))
                    nDetail = (int)LOG.DETAIL_TERMINAL_COMMAND;

                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDM_CREATE_LOG))
                    nDetail = (int)LOG.DETAIL_CREATE_LOGFILE;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDM_MERGE_LOG))
                    nDetail = (int)LOG.DETAIL_MERGE_LOGFILE;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDM_IMPORT_LOG))
                    nDetail = (int)LOG.DETAIL_IMPORTLOG_FILE;
                // 단말기 제어
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDM_RESET_EMGCY_STATUS))
                    nDetail = (int)LOG.DETAIL_RESET_EMERGENCY;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDM_SET_LOCKDOWN))
                    nDetail = (int)LOG.DETAIL_LOCKDOWN;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDM_RELEASE_LOCKDOWN))
                    nDetail = (int)LOG.DETAIL_REREASE_LOCKDOWN;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDM_DOOROPEN))
                    nDetail = (int)LOG.DETAIL_OPEN;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDM_DOORUNLOCK))
                    nDetail = (int)LOG.DETAIL_UNLOCK;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDM_DOORLOCK))
                    nDetail = (int)LOG.DETAIL_LOCK;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDM_SEND_NOTICE))
                    nDetail = (int)LOG.DETAIL_SEND_NOTICE;
                // 관리
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH))
                    nDetail = (int)LOG.DETAIL_COMPANY_BRANCH;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT))
                    nDetail = (int)LOG.DETAIL_COMPANY_DEPARTMENT;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_TITLE))
                    nDetail = (int)LOG.DETAIL_COMPANY_TITLE;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDM_MNG_HOLIDAY))
                    nDetail = (int)LOG.DETAIL_HOLIDAY;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDM_MNG_AUTHORITY))
                    nDetail = (int)LOG.DETAIL_AUTHORITY;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDM_MNG_ANTIPASSBACK))
                    nDetail = (int)LOG.DETAIL_ANTIPASSBACK;
                // 설정
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDM_SET_WIEGANDIN))
                    nDetail = (int)LOG.DETAIL_SET_WIEGAND_FORMAT;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDM_SET_CARDLAYOUT))
                    nDetail = (int)LOG.DETAIL_SET_CARD_LAYOUT;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDM_SET_ACCESSGROUP_SHIFT))
                    nDetail = (int)LOG.DETAIL_SET_ACCESSGROUP_SHIFT;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDM_SET_MOBILEKEY))
                    nDetail = (int)LOG.DETAIL_SET_MOBILECARD;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDM_SET_DVR))
                    nDetail = (int)LOG.DETAIL_SET_DVR_CONFIG;
                // 환경설정
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDC_SET_LOCAL_OPTION))
                    nDetail = (int)LOG.DETAIL_LOCAL_GENERAL;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDC_SET_SERVER_CONNECT))
                    nDetail = (int)LOG.DETAIL_LOCAL_CONNECT;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDC_SET_ALARM_POPUP))
                    nDetail = (int)LOG.DETAIL_LOCAL_ALARM;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDC_SET_PICTURE_POPUP))
                    nDetail = (int)LOG.DETAIL_LOCAL_PICTURE;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDC_SET_SERVER_OPTION))
                    nDetail = (int)LOG.DETAIL_SERVER_GENERAL;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDC_SET_FP_OPTION))
                    nDetail = (int)LOG.DETAIL_SERVER_FINGERPRINT;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDC_SET_EMERGENCY_OPTION))
                    nDetail = (int)LOG.DETAIL_SERVER_EMERGENCY;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDC_SET_NECESSARY_CONTENTS))
                    nDetail = (int)LOG.DETAIL_SERVER_NECESSARYCONTENTS;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDC_SET_MAIL_OPTION))
                    nDetail = (int)LOG.DETAIL_SERVER_MAIL;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDC_SET_PWD_SECURITY))
                    nDetail = (int)LOG.DETAIL_SERVER_PWD_SECURITY;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDC_SET_TNA_OPTION))
                    nDetail = (int)LOG.DETAIL_SERVER_TNA;
                else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDC_SET_ELSE_OPTION))
                    nDetail = (int)LOG.DETAIL_SERVER_OTHERMODULE;

                if (string.IsNullOrEmpty(strSql))
                    strSql += "where";
                else
                    strSql += " and ";
                strSql += string.Format(" L_Detail = {0}", nDetail);
            }

            if (cbbProcess.SelectedIndex != 0)
            {
                int nProcess = 0;
                if (cbbProcess.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH))
                    nProcess = (int)LOG.PROC_SEARCH;
                else if (cbbProcess.Text == MultiLanguage.GetText(MultiLanUnique.TDS_REGISTER))
                    nProcess = (int)LOG.PROC_INSERT;
                else if (cbbProcess.Text == MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY))
                    nProcess = (int)LOG.PROC_MODIFY;
                else if (cbbProcess.Text == MultiLanguage.GetText(MultiLanUnique.TDS_DELETE))
                    nProcess = (int)LOG.PROC_DELETE;
                else if (cbbProcess.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SEND))
                    nProcess = (int)LOG.PROC_SEND;
                else if (cbbProcess.Text == MultiLanguage.GetText(MultiLanUnique.TDS_APPLY))
                    nProcess = (int)LOG.PROC_APPLY;
                else if (cbbProcess.Text == MultiLanguage.GetText(MultiLanUnique.TDC_CHANGE_BLACKLIST))
                    nProcess = (int)LOG.PROC_BLACKLIST;
                else if (cbbProcess.Text == MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_RELEASE))
                    nProcess = (int)LOG.PROC_BLACKLIST_RELEASE;
                else if (cbbProcess.Text == MultiLanguage.GetText(MultiLanUnique.TDS_AUTO_SYNC))
                    nProcess = (int)LOG.PROC_AUTODOWNLOAD;

                if (string.IsNullOrEmpty(strSql))
                    strSql += "where";
                else
                    strSql += " and ";
                strSql += string.Format(" L_Process = {0}", nProcess);
            }
        }



        private void mnuPreview_Click(object sender, EventArgs e)
        {
            lsvData.Preview("");
        }

        private void mnuPageSetup_Click(object sender, EventArgs e)
        {
            lsvData.PageSetup();
        }

        private void mnuPrint_Click(object sender, EventArgs e)
        {
            lsvData.Print(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ACCESSLOG));
        }




    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view.menu
{
    public partial class RegAuthorityFm : BasicStyle3Fm
    {
        ErrorProvider epTextCode;
        ErrorProvider epTextName;

        public RegAuthorityFm()
        {
            InitializeComponent();

            if (Global.MainFormSize.Width <= 1024)
                this.Width = 1024;
            if (Global.MainFormSize.Height <= 768)
                this.Height = 768;


            InitCheckBox();
            RefreshData();

            epTextCode = new ErrorProvider();
            epTextName = new ErrorProvider();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            // Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTHORITY_INFO);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_REGAUTHORITY);

            lblCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);

            col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);

            btnAdd.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnModify.Text = MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            // 관리 범위 지정
            grbMgrScope.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MANAGEMENT_SCOPE);
            rdbMgrScope0.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
            rdbMgrScope1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            rdbMgrScope2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ALL);
            // 모니터링
            grbMonitor.GroupTitle = "   " + MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MONITOR);
            chkMonitor_client.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_CLIENTSTATUS);
            chkMonitor_terminal.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TERMINALSTATUS);
            chkMonitor_authLog.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_ACCESSLOGSTATUS);
            chkMonitor_event.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_EVENTLIST);
            // 단말기 관리
            grbTerminal.GroupTitle = "   " + MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TERMINAL);
            chkTerminal_add.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADD_TERMINAL);
            chkTerminal_mod.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MOD_TERMINAL);
            chkTerminal_del.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE_TERMINAL);
            chkTerminal_upgrade.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UPGRADE_FIRMWARE);
            chkTerminal_option.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETUP_TERMINAL);
            chkTerminal_admin.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETUP_ADMIN);
            chkTerminal_sendfile.Text = MultiLanguage.GetText(MultiLanUnique.TDC_USERFILE_DOWNLOAD);
            // 사원 관리
            grbEmployee.GroupTitle = "   " + MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_USER);
            chkEmp_add.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADD_USER);
            chkEmp_mod.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MOD_USER);
            chkEmp_del.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE_USER);
            chkEmp_send.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEND_TO_TERMINAL);
            chkEmp_terminalMgm.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL_USER_MGR);
            chkEmp_regAdmin.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REG_ADMIN);
            // 방문객 관리
            grbVisitor.GroupTitle = "   " + MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_VISITOR);
            chkVisitor_add.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADD_VISITOR);
            chkVisitor_mod.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MOD_VISITOR);
            chkVisitor_del.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE_VISITOR);
            // 블랙리스트 관리
            grbBlacklist.GroupTitle = "   " + MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_BLACKLIST);
            chkBlacklist_change.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CHANGE_BLACKLIST);
            chkBlacklist_release.Text = MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_RELEASE);
            chkBlacklist_del.Text = MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_DELETE);
            chkBlacklist_mod.Text = MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_MODIFY);
            // 출입통제 관리            
            grbAccess.GroupTitle = "   " + MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_ACCESS);
            chkAcc_set.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_ACCESS);
            // 위치형상화
            grbMap.GroupTitle = "   " + MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_LOCATION);
            chkMap_set.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_MAP);
            // 근태 관리
            grbTNA.GroupTitle = "   " + MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_TNA);
            chkTna_set.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETTING_TA);
            chkTna_special.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_SPECIAL_SHIFT);
            chkTna_work.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MANAGEMENT_ATTEND);
            chkTna_outWorkState.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_WORK_STATE);
            chkTna_outExceptRecord.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_EXCEPT_RECORD);
            chkTna_summary.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TNA_SUMMARY_MNG);
            chkTna_sendResult.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TRANS_WORK_RESULT);
            chkTna_delData.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEL_TA_DATA);
            // 식수 관리
            grbMeal.GroupTitle = "   " + MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MEAL);
            chkMeal_outRecord.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_HISTORY);
            chkMeal_delData.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEL_MEAL_DATA);
            chkMeal_outDept.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_POST);
            chkMeal_outPerson.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_PERSON);
            chkMeal_set.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET);
            // 자료 관리
            grbLog.GroupTitle = "   " + MultiLanguage.GetText(MultiLanUnique.TDM_LOG_MNG);
            chkLog_outRecord.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUT_LOGRECORD);
            chkLog_delRecord.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEL_LOGRECORD);
            // 환경 설정 관리
            grbEnviernment.GroupTitle = "   " + MultiLanguage.GetText(MultiLanUnique.TDS_ENVIRONMENT_SETTINGS);
            chkSet_local.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_LOCAL);
            chkSet_server.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SETSETVER);
            chkSet_pwd.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SETPWD);
            chkSet_mail.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SETMAIL);
            chkSet_work.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SETWORKOPTION);
            chkSet_etc.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SETETCOPTION);

            chkRegInfo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INFO_MANAGEMENT);
            chkDataBackup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DATA_BACKUP);
            // 기타 관리
            grbEtc.GroupTitle = "   " + MultiLanguage.GetText(MultiLanUnique.TDS_ETC_MANAGEMENT);

            //===============================
            // 식수인증기록 조회 사용안함
            // 181011 otk
            //===============================
            chkMeal_delData.Hide();
            //===============================
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void RefreshData()
        {
            List<CodeName> codeNameList = SystemConfig.AuthorityInfo.GetCodeNames();
            foreach (CodeName cn in codeNameList)
            {
                ListViewItem lvi = new ListViewItem(cn.Code);
                lvi.SubItems.Add(cn.Name);
                lsvData.Items.Add(lvi);
            }

            rdbMgrScope0.Checked = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            epTextCode.Clear();
            epTextName.Clear();

            if (!CheckCodeAndName())
                return;

            if (GetItemIndex(txtCode.Text) >= 0)// Exist
            {
                txtCode.Focus();
                epTextCode.SetError(txtCode, MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CODE));
                return;
            }

            // 권한 정보 저장          
            bool bResult = true;

            AuthorityItem auth = new AuthorityItem();

            int longLen = 4;
            byte retVal = SocketManager.UDBClient.dbRecordWrite("cAuthority", 63,
                       "C_Code", UDBClient.DefColType.COL_VCHAR, txtCode.Text, Common.GetLength(txtCode.Text),
                       "C_Name", UDBClient.DefColType.COL_VCHAR, txtName.Text, Common.GetLength(txtName.Text),
                       "L_MgrScope", UDBClient.DefColType.COL_LONG, auth.mgrScope = (rdbMgrScope0.Checked ? 0 : rdbMgrScope1.Checked ? 1 : 2), longLen,
                       "L_MntMgr", UDBClient.DefColType.COL_LONG, (auth.MonitorMgr = chkMonitorMgr.Checked) ? 1 : 0, longLen,
                       "L_MntClient", UDBClient.DefColType.COL_LONG, (auth.Monitor_client = chkMonitor_client.Checked) ? 1 : 0, longLen,
                       "L_MntTerminal", UDBClient.DefColType.COL_LONG, (auth.Monitor_terminal = chkMonitor_terminal.Checked) ? 1 : 0, longLen,
                       "L_MntAuthLog", UDBClient.DefColType.COL_LONG, (auth.Monitor_authLog = chkMonitor_authLog.Checked) ? 1 : 0, longLen,
                       "L_MntEvent", UDBClient.DefColType.COL_LONG, (auth.Monitor_event = chkMonitor_event.Checked) ? 1 : 0, longLen,
                       "L_TmnMgr", UDBClient.DefColType.COL_LONG, (auth.TerminalMgr = chkTerminalMgr.Checked) ? 1 : 0, longLen,
                       "L_TmnAdd", UDBClient.DefColType.COL_LONG, (auth.Terminal_add = chkTerminal_add.Checked) ? 1 : 0, longLen,
                       "L_TmnMod", UDBClient.DefColType.COL_LONG, (auth.Terminal_mod = chkTerminal_mod.Checked) ? 1 : 0, longLen,
                       "L_TmnDel", UDBClient.DefColType.COL_LONG, (auth.Terminal_del = chkTerminal_del.Checked) ? 1 : 0, longLen,
                       "L_TmnUpgrade", UDBClient.DefColType.COL_LONG, (auth.Terminal_upgrade = chkTerminal_upgrade.Checked) ? 1 : 0, longLen,
                       "L_TmnOption", UDBClient.DefColType.COL_LONG, (auth.Terminal_option = chkTerminal_option.Checked) ? 1 : 0, longLen,
                       "L_TmnAdmin", UDBClient.DefColType.COL_LONG, (auth.Terminal_admin = chkTerminal_admin.Checked) ? 1 : 0, longLen,
                       "L_TmnSendFile", UDBClient.DefColType.COL_LONG, (auth.Terminal_sendfile = chkTerminal_sendfile.Checked) ? 1 : 0, longLen,
                       "L_EmpMgr", UDBClient.DefColType.COL_LONG, (auth.EmployeeMgr = chkEmployeeMgr.Checked) ? 1 : 0, longLen,
                       "L_EmpAdd", UDBClient.DefColType.COL_LONG, (auth.Emp_add = chkEmp_add.Checked) ? 1 : 0, longLen,
                       "L_EmpMod", UDBClient.DefColType.COL_LONG, (auth.Emp_mod = chkEmp_mod.Checked) ? 1 : 0, longLen,
                       "L_EmpDel", UDBClient.DefColType.COL_LONG, (auth.Emp_del = chkEmp_del.Checked) ? 1 : 0, longLen,
                       "L_EmpSendTerminal", UDBClient.DefColType.COL_LONG, (auth.Emp_send = chkEmp_send.Checked) ? 1 : 0, longLen,
                       "L_EmpTerminalMng", UDBClient.DefColType.COL_LONG, (auth.Emp_terminalMgm = chkEmp_terminalMgm.Checked) ? 1 : 0, longLen,
                       "L_EmpRegAdmin", UDBClient.DefColType.COL_LONG, (auth.Emp_regAdmin = chkEmp_regAdmin.Checked) ? 1 : 0, longLen,
                       "L_VstMgr", UDBClient.DefColType.COL_LONG, (auth.VisitorMgr = chkVisitorMgr.Checked) ? 1 : 0, longLen,
                       "L_VstAdd", UDBClient.DefColType.COL_LONG, (auth.Visitor_add = chkVisitor_add.Checked) ? 1 : 0, longLen,
                       "L_VstMod", UDBClient.DefColType.COL_LONG, (auth.Visitor_mod = chkVisitor_mod.Checked) ? 1 : 0, longLen,
                       "L_VstDel", UDBClient.DefColType.COL_LONG, (auth.Visitor_del = chkVisitor_del.Checked) ? 1 : 0, longLen,
                       "L_BlckMgr", UDBClient.DefColType.COL_LONG, (auth.BlacklistMgr = chkBlacklistMgr.Checked) ? 1 : 0, longLen,
                       "L_BlckChange", UDBClient.DefColType.COL_LONG, (auth.Blacklist_change = chkBlacklist_change.Checked) ? 1 : 0, longLen,
                       "L_BlckRelease", UDBClient.DefColType.COL_LONG, (auth.Blacklist_release = chkBlacklist_release.Checked) ? 1 : 0, longLen,
                       "L_BlckDel", UDBClient.DefColType.COL_LONG, (auth.Blacklist_del = chkBlacklist_del.Checked) ? 1 : 0, longLen,
                       "L_BlckMod", UDBClient.DefColType.COL_LONG, (auth.Blacklist_mod = chkBlacklist_mod.Checked) ? 1 : 0, longLen,
                       "L_AccMgr", UDBClient.DefColType.COL_LONG, (auth.AccessMgr = chkAccessMgr.Checked) ? 1 : 0, longLen,
                       "L_AccSet", UDBClient.DefColType.COL_LONG, (auth.Access_set = chkAcc_set.Checked) ? 1 : 0, longLen,
                       "L_MapMgr", UDBClient.DefColType.COL_LONG, (auth.MapMgr = chkMapMgr.Checked) ? 1 : 0, longLen,
                       "L_MapSet", UDBClient.DefColType.COL_LONG, (auth.Map_set = chkMap_set.Checked) ? 1 : 0, longLen,
                       "L_TnaMgr", UDBClient.DefColType.COL_LONG, (auth.TNAMgr = chkTNAMgr.Checked) ? 1 : 0, longLen,
                       "L_TnaSet", UDBClient.DefColType.COL_LONG, (auth.Tna_set = chkTna_set.Checked) ? 1 : 0, longLen,
                       "L_TnaSpecial", UDBClient.DefColType.COL_LONG, (auth.Tna_special = chkTna_special.Checked) ? 1 : 0, longLen,
                       "L_TnaWork", UDBClient.DefColType.COL_LONG, (auth.Tna_work = chkTna_work.Checked) ? 1 : 0, longLen,
                       "L_TnaOutState", UDBClient.DefColType.COL_LONG, (auth.Tna_outWorkState = chkTna_outWorkState.Checked) ? 1 : 0, longLen,
                       "L_TnaOutExcRecord", UDBClient.DefColType.COL_LONG, (auth.Tna_outExceptRecord = chkTna_outExceptRecord.Checked) ? 1 : 0, longLen,
                       "L_TnaSummary", UDBClient.DefColType.COL_LONG, (auth.Tna_summary = chkTna_summary.Checked) ? 1 : 0, longLen,
                       "L_TnaSendResult", UDBClient.DefColType.COL_LONG, (auth.Tna_sendResult = chkTna_sendResult.Checked) ? 1 : 0, longLen,
                       "L_TnaDelData", UDBClient.DefColType.COL_LONG, (auth.Tna_delData = chkTna_delData.Checked) ? 1 : 0, longLen,
                       "L_MealMgr", UDBClient.DefColType.COL_LONG, (auth.MealMgr = chkMealMgr.Checked) ? 1 : 0, longLen,
                       "L_MealOutRecord", UDBClient.DefColType.COL_LONG, (auth.Meal_outRecord = chkMeal_outRecord.Checked) ? 1 : 0, longLen,
                       "L_MealDelData", UDBClient.DefColType.COL_LONG, (auth.Meal_delData = chkMeal_delData.Checked) ? 1 : 0, longLen,
                       "L_MealOutDept", UDBClient.DefColType.COL_LONG, (auth.Meal_outDept = chkMeal_outDept.Checked) ? 1 : 0, longLen,
                       "L_MealOutPerson", UDBClient.DefColType.COL_LONG, (auth.Meal_outPerson = chkMeal_outPerson.Checked) ? 1 : 0, longLen,
                       "L_MealSet", UDBClient.DefColType.COL_LONG, (auth.Meal_set = chkMeal_set.Checked) ? 1 : 0, longLen,
                       "L_LogMgr", UDBClient.DefColType.COL_LONG, (auth.LogMgr = chkLogMgr.Checked) ? 1 : 0, longLen,
                       "L_LogOutRecord", UDBClient.DefColType.COL_LONG, (auth.Log_outRecord = chkLog_outRecord.Checked) ? 1 : 0, longLen,
                       "L_LogDelRecord", UDBClient.DefColType.COL_LONG, (auth.Log_delRecord = chkLog_delRecord.Checked) ? 1 : 0, longLen,
                       "L_DataBackup", UDBClient.DefColType.COL_LONG, (auth.DataBackup = chkDataBackup.Checked) ? 1 : 0, longLen,
                       "L_SetMgr", UDBClient.DefColType.COL_LONG, (auth.SetMgr = chkSetMgr.Checked) ? 1 : 0, longLen,
                       "L_SetLocal", UDBClient.DefColType.COL_LONG, (auth.Set_local = chkSet_local.Checked) ? 1 : 0, longLen,
                       "L_SetServer", UDBClient.DefColType.COL_LONG, (auth.Set_server = chkSet_server.Checked) ? 1 : 0, longLen,
                       "L_SetPwd", UDBClient.DefColType.COL_LONG, (auth.Set_pwd = chkSet_pwd.Checked) ? 1 : 0, longLen,
                       "L_SetMail", UDBClient.DefColType.COL_LONG, (auth.Set_mail = chkSet_mail.Checked) ? 1 : 0, longLen,
                       "L_SetWork", UDBClient.DefColType.COL_LONG, (auth.Set_work = chkSet_work.Checked) ? 1 : 0, longLen,
                       "L_SetEtc", UDBClient.DefColType.COL_LONG, (auth.Set_etc = chkSet_etc.Checked) ? 1 : 0, longLen,
                       "L_SetRegInfo", UDBClient.DefColType.COL_LONG, (auth.RegInfo = chkRegInfo.Checked) ? 1 : 0, longLen
                       );

            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show("[W:cAuthority] Fail to Regist Authority");
                bResult = false;
            }
            if (bResult)
            {
                if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS) System.Threading.Thread.Sleep(500); // 자료 Commit 시간 확보
                else System.Threading.Thread.Sleep(100);

                ListViewItem lvi = new ListViewItem(txtCode.Text);
                lvi.SubItems.Add(txtName.Text);
                lsvData.Items.Add(lvi);

                CodeName cn = new CodeName();
                cn.Code = txtCode.Text;
                cn.Name = txtName.Text;
                cn.ExInfo = auth;
                SystemConfig.AuthorityInfo.Add(cn);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MANAGEMENT, LOG.DETAIL_AUTHORITY, LOG.PROC_INSERT, txtCode.Text);


                SocketFunction sockFunc = new SocketFunction();
                sockFunc.BroadcastClientModify(JOB.CLASS_AUTHORITY, JOB.PROC_INSERT, txtCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                InitCheckBox();
            }           
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            epTextCode.Clear();
            epTextName.Clear();

            if (!CheckCodeAndName()) return;


            if (GetItemIndex(txtCode.Text) < 0)// None
            {
                txtCode.Focus();
                epTextCode.SetError(txtCode, MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CODE));
                return;
            }

            // 권한 정보 변경
           
            bool bResult = true;
            int longLen = 4;

            AuthorityItem auth = new AuthorityItem();

            string str = string.Format("where c_code = '{0}'", txtCode.Text);
            byte retVal = SocketManager.UDBClient.dbRecordUpdate("cAuthority", 63, str,
                        "C_Code", UDBClient.DefColType.COL_VCHAR, txtCode.Text, Common.GetLength(txtCode.Text),
                       "C_Name", UDBClient.DefColType.COL_VCHAR, txtName.Text, Common.GetLength(txtName.Text),
                       "L_MgrScope", UDBClient.DefColType.COL_LONG, (auth.mgrScope = rdbMgrScope0.Checked ? 0 : rdbMgrScope1.Checked ? 1 : 2), longLen,
                       "L_MntMgr", UDBClient.DefColType.COL_LONG, (auth.MonitorMgr = chkMonitorMgr.Checked) ? 1 : 0, longLen,
                       "L_MntClient", UDBClient.DefColType.COL_LONG, (auth.Monitor_client = chkMonitor_client.Checked) ? 1 : 0, longLen,
                       "L_MntTerminal", UDBClient.DefColType.COL_LONG, (auth.Monitor_terminal = chkMonitor_terminal.Checked) ? 1 : 0, longLen,
                       "L_MntAuthLog", UDBClient.DefColType.COL_LONG, (auth.Monitor_authLog = chkMonitor_authLog.Checked) ? 1 : 0, longLen,
                       "L_MntEvent", UDBClient.DefColType.COL_LONG, (auth.Monitor_event = chkMonitor_event.Checked) ? 1 : 0, longLen,
                       "L_TmnMgr", UDBClient.DefColType.COL_LONG, (auth.TerminalMgr = chkTerminalMgr.Checked) ? 1 : 0, longLen,
                       "L_TmnAdd", UDBClient.DefColType.COL_LONG, (auth.Terminal_add = chkTerminal_add.Checked) ? 1 : 0, longLen,
                       "L_TmnMod", UDBClient.DefColType.COL_LONG, (auth.Terminal_mod = chkTerminal_mod.Checked) ? 1 : 0, longLen,
                       "L_TmnDel", UDBClient.DefColType.COL_LONG, (auth.Terminal_del = chkTerminal_del.Checked) ? 1 : 0, longLen,
                       "L_TmnUpgrade", UDBClient.DefColType.COL_LONG, (auth.Terminal_upgrade = chkTerminal_upgrade.Checked) ? 1 : 0, longLen,
                       "L_TmnOption", UDBClient.DefColType.COL_LONG, (auth.Terminal_option = chkTerminal_option.Checked) ? 1 : 0, longLen,
                       "L_TmnAdmin", UDBClient.DefColType.COL_LONG, (auth.Terminal_admin = chkTerminal_admin.Checked) ? 1 : 0, longLen,
                       "L_TmnSendFile", UDBClient.DefColType.COL_LONG, (auth.Terminal_sendfile = chkTerminal_sendfile.Checked) ? 1 : 0, longLen,
                       "L_EmpMgr", UDBClient.DefColType.COL_LONG, (auth.EmployeeMgr = chkEmployeeMgr.Checked) ? 1 : 0, longLen,
                       "L_EmpAdd", UDBClient.DefColType.COL_LONG, (auth.Emp_add = chkEmp_add.Checked) ? 1 : 0, longLen,
                       "L_EmpMod", UDBClient.DefColType.COL_LONG, (auth.Emp_mod = chkEmp_mod.Checked) ? 1 : 0, longLen,
                       "L_EmpDel", UDBClient.DefColType.COL_LONG, (auth.Emp_del = chkEmp_del.Checked) ? 1 : 0, longLen,
                       "L_EmpSendTerminal", UDBClient.DefColType.COL_LONG, (auth.Emp_send = chkEmp_send.Checked) ? 1 : 0, longLen,
                       "L_EmpTerminalMng", UDBClient.DefColType.COL_LONG, (auth.Emp_terminalMgm = chkEmp_terminalMgm.Checked) ? 1 : 0, longLen,
                       "L_EmpRegAdmin", UDBClient.DefColType.COL_LONG, (auth.Emp_regAdmin = chkEmp_regAdmin.Checked) ? 1 : 0, longLen,
                       "L_VstMgr", UDBClient.DefColType.COL_LONG, (auth.VisitorMgr = chkVisitorMgr.Checked) ? 1 : 0, longLen,
                       "L_VstAdd", UDBClient.DefColType.COL_LONG, (auth.Visitor_add = chkVisitor_add.Checked) ? 1 : 0, longLen,
                       "L_VstMod", UDBClient.DefColType.COL_LONG, (auth.Visitor_mod = chkVisitor_mod.Checked) ? 1 : 0, longLen,
                       "L_VstDel", UDBClient.DefColType.COL_LONG, (auth.Visitor_del = chkVisitor_del.Checked) ? 1 : 0, longLen,
                       "L_BlckMgr", UDBClient.DefColType.COL_LONG, (auth.BlacklistMgr = chkBlacklistMgr.Checked) ? 1 : 0, longLen,
                       "L_BlckChange", UDBClient.DefColType.COL_LONG, (auth.Blacklist_change = chkBlacklist_change.Checked) ? 1 : 0, longLen,
                       "L_BlckRelease", UDBClient.DefColType.COL_LONG, (auth.Blacklist_release = chkBlacklist_release.Checked) ? 1 : 0, longLen,
                       "L_BlckDel", UDBClient.DefColType.COL_LONG, (auth.Blacklist_del = chkBlacklist_del.Checked) ? 1 : 0, longLen,
                       "L_BlckMod", UDBClient.DefColType.COL_LONG, (auth.Blacklist_mod = chkBlacklist_mod.Checked) ? 1 : 0, longLen,
                       "L_AccMgr", UDBClient.DefColType.COL_LONG, (auth.AccessMgr = chkAccessMgr.Checked) ? 1 : 0, longLen,
                       "L_AccSet", UDBClient.DefColType.COL_LONG, (auth.Access_set = chkAcc_set.Checked) ? 1 : 0, longLen,
                       "L_MapMgr", UDBClient.DefColType.COL_LONG, (auth.MapMgr = chkMapMgr.Checked) ? 1 : 0, longLen,
                       "L_MapSet", UDBClient.DefColType.COL_LONG, (auth.Map_set = chkMap_set.Checked) ? 1 : 0, longLen,
                       "L_TnaMgr", UDBClient.DefColType.COL_LONG, (auth.TNAMgr = chkTNAMgr.Checked) ? 1 : 0, longLen,
                       "L_TnaSet", UDBClient.DefColType.COL_LONG, (auth.Tna_set = chkTna_set.Checked) ? 1 : 0, longLen,
                       "L_TnaSpecial", UDBClient.DefColType.COL_LONG, (auth.Tna_special = chkTna_special.Checked) ? 1 : 0, longLen,
                       "L_TnaWork", UDBClient.DefColType.COL_LONG, (auth.Tna_work = chkTna_work.Checked) ? 1 : 0, longLen,
                       "L_TnaOutState", UDBClient.DefColType.COL_LONG, (auth.Tna_outWorkState = chkTna_outWorkState.Checked) ? 1 : 0, longLen,
                       "L_TnaOutExcRecord", UDBClient.DefColType.COL_LONG, (auth.Tna_outExceptRecord = chkTna_outExceptRecord.Checked) ? 1 : 0, longLen,
                       "L_TnaSummary", UDBClient.DefColType.COL_LONG, (auth.Tna_summary = chkTna_summary.Checked) ? 1 : 0, longLen,
                       "L_TnaSendResult", UDBClient.DefColType.COL_LONG, (auth.Tna_sendResult = chkTna_sendResult.Checked) ? 1 : 0, longLen,
                       "L_TnaDelData", UDBClient.DefColType.COL_LONG, (auth.Tna_delData = chkTna_delData.Checked) ? 1 : 0, longLen,
                       "L_MealMgr", UDBClient.DefColType.COL_LONG, (auth.MealMgr = chkMealMgr.Checked) ? 1 : 0, longLen,
                       "L_MealOutRecord", UDBClient.DefColType.COL_LONG, (auth.Meal_outRecord = chkMeal_outRecord.Checked) ? 1 : 0, longLen,
                       "L_MealDelData", UDBClient.DefColType.COL_LONG, (auth.Meal_delData = chkMeal_delData.Checked) ? 1 : 0, longLen,
                       "L_MealOutDept", UDBClient.DefColType.COL_LONG, (auth.Meal_outDept = chkMeal_outDept.Checked) ? 1 : 0, longLen,
                       "L_MealOutPerson", UDBClient.DefColType.COL_LONG, (auth.Meal_outPerson = chkMeal_outPerson.Checked) ? 1 : 0, longLen,
                       "L_MealSet", UDBClient.DefColType.COL_LONG, (auth.Meal_set = chkMeal_set.Checked) ? 1 : 0, longLen,
                       "L_LogMgr", UDBClient.DefColType.COL_LONG, (auth.LogMgr = chkLogMgr.Checked) ? 1 : 0, longLen,
                       "L_LogOutRecord", UDBClient.DefColType.COL_LONG, (auth.Log_outRecord = chkLog_outRecord.Checked) ? 1 : 0, longLen,
                       "L_LogDelRecord", UDBClient.DefColType.COL_LONG, (auth.Log_delRecord = chkLog_delRecord.Checked) ? 1 : 0, longLen,
                       "L_DataBackup", UDBClient.DefColType.COL_LONG, (auth.DataBackup = chkDataBackup.Checked) ? 1 : 0, longLen,
                       "L_SetMgr", UDBClient.DefColType.COL_LONG, (auth.SetMgr = chkSetMgr.Checked) ? 1 : 0, longLen,
                       "L_SetLocal", UDBClient.DefColType.COL_LONG, (auth.Set_local = chkSet_local.Checked) ? 1 : 0, longLen,
                       "L_SetServer", UDBClient.DefColType.COL_LONG, (auth.Set_server = chkSet_server.Checked) ? 1 : 0, longLen,
                       "L_SetPwd", UDBClient.DefColType.COL_LONG, (auth.Set_pwd = chkSet_pwd.Checked) ? 1 : 0, longLen,
                       "L_SetMail", UDBClient.DefColType.COL_LONG, (auth.Set_mail = chkSet_mail.Checked) ? 1 : 0, longLen,
                       "L_SetWork", UDBClient.DefColType.COL_LONG, (auth.Set_work = chkSet_work.Checked) ? 1 : 0, longLen,
                       "L_SetEtc", UDBClient.DefColType.COL_LONG, (auth.Set_etc = chkSet_etc.Checked) ? 1 : 0, longLen,
                       "L_SetRegInfo", UDBClient.DefColType.COL_LONG, (auth.RegInfo = chkRegInfo.Checked) ? 1 : 0, longLen
                       );
            //"L_Customized", UDBClient.DefColType.COL_LONG, &auth.customized, longLen);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show("[U:cAuthority] Fail to Modify Authority");
                bResult = false;
            }

            if (bResult)
            {                
                if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS) System.Threading.Thread.Sleep(500); // 자료 Commit 시간 확보
                else System.Threading.Thread.Sleep(100);

                int idx = GetItemIndex(txtCode.Text);
                lsvData.Items[idx].SubItems[0].Text = txtCode.Text;
                lsvData.Items[idx].SubItems[1].Text = txtName.Text;


                SystemConfig.AuthorityInfo.Update(new CodeName() { Code = txtCode.Text, Name = txtName.Text, ExInfo = auth });

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MANAGEMENT, LOG.DETAIL_AUTHORITY, LOG.PROC_MODIFY, txtCode.Text);

                SocketFunction sockFunc = new SocketFunction();
                sockFunc.BroadcastClientModify(JOB.CLASS_AUTHORITY, JOB.PROC_MODIFY, txtCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_MODIFY), "", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }           
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            epTextCode.Clear();

            if (string.IsNullOrEmpty(txtCode.Text) || !Common.IsRightCode(txtCode.Text, txtCode.Text.Length))
            {
                txtCode.Focus();
                epTextCode.SetError(txtCode, MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                return;
            }
            if (txtCode.Text == Global.NONE_DEFINED)
            {
                txtCode.Focus();
                epTextCode.SetError(txtCode, MultiLanguage.GetText(MultiLanUnique.TDS_MSG_DEFAULTCODE));
                return;
            }
            if (txtCode.Text == "****" || txtCode.Text == "1000" || txtCode.Text == "2000" || txtCode.Text == "3000" || txtCode.Text == "4000")
            {
                txtCode.Focus();
                epTextCode.SetError(txtCode, MultiLanguage.GetText(MultiLanUnique.TDS_DEFAULTCODE_NOTDELETE));
                return;
            }

            int idx = GetItemIndex(txtCode.Text);
            if (idx < 0) // None
            {
                return;
            }

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE), "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            string strRetMsg = "";
            SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);
            bool bResult = true;
            // 연관된 모든 테이블의 권한 코드 초기화
            // tEmploye 테이블 권한 코드 초기화(**** : 일반 사용자로 변경)
            byte[] defcode = new byte[5];
            int codeLen = 4;
            byte retVal;
            string str;
            str = string.Format("where C_Authority = '{0}'", txtCode.Text);
            // 사원정보의 직위코드 미지정으로 변경
            retVal = SocketManager.UDBClient.dbRecordUpdate("tEmploye", 1, str,
                            "C_Authority", UDBClient.DefColType.COL_CHAR, defcode, codeLen);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                strRetMsg="[U:tEmploye] Fail to Delete Authority";
                bResult = false;
            }

            // cAuthority 테이블 실제 코드 삭제
            str = string.Format("delete from cAuthority where c_code = '{0}'", txtCode.Text);
            retVal = SocketManager.UDBClient.dbExecuteQuery(str);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                strRetMsg ="[D:cAuthority] Fail to Delete Authority";
                bResult = false;
            }

            if (bResult)
            {
                SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_COMMIT);
                SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                SystemConfig.AuthorityInfo.Remove(txtCode.Text);
                lsvData.Items.RemoveAt(idx);
                
                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MANAGEMENT, LOG.DETAIL_AUTHORITY, LOG.PROC_DELETE, txtCode.Text);

                SocketFunction sockFunc = new SocketFunction();
                sockFunc.BroadcastClientModify(JOB.CLASS_AUTHORITY, JOB.PROC_DELETE, txtCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                txtCode.Text = "";
                txtName.Text = "";
                InitCheckBox();
            
            }
            else
            {
                SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_ROLLBACK);
                SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                MessageBoxEx.Show(strRetMsg);
            }
        }
              
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lsvData_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvData.SelectedItems.Count < 1) return;
            string code = lsvData.SelectedItems[0].SubItems[0].Text;
            string name = lsvData.SelectedItems[0].SubItems[1].Text;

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



            int longSize = 4;
            byte[] len = new byte[4];
            string str = string.Format("where c_code = '{0}'", code);
            byte retVal = SocketManager.UDBClient.dbRecordRead("cAuthority", 61, str,
                "L_MgrScope", UDBClient.DefColType.COL_LONG, d_mgrScope, longSize, len,
                "L_MntMgr", UDBClient.DefColType.COL_LONG, d_MntMgr, longSize, len,
                "L_MntClient", UDBClient.DefColType.COL_LONG, d_MntClient, longSize, len,
                "L_MntTerminal", UDBClient.DefColType.COL_LONG, d_MntTerminal, longSize, len,
                "L_MntAuthLog", UDBClient.DefColType.COL_LONG, d_MntAuthLog, longSize, len,
                "L_MntEvent", UDBClient.DefColType.COL_LONG, d_MntEvent, longSize, len,
                "L_TmnMgr", UDBClient.DefColType.COL_LONG, d_TmnMgr, longSize, len,
                "L_TmnAdd", UDBClient.DefColType.COL_LONG, d_TmnAdd, longSize, len,
                "L_TmnMod", UDBClient.DefColType.COL_LONG, d_TmnMod, longSize, len,
                "L_TmnDel", UDBClient.DefColType.COL_LONG, d_TmnDel, longSize, len,
                "L_TmnUpgrade", UDBClient.DefColType.COL_LONG, d_TmnUpgrade, longSize, len,
                "L_TmnOption", UDBClient.DefColType.COL_LONG, d_TmnOption, longSize, len,
                "L_TmnAdmin", UDBClient.DefColType.COL_LONG, d_TmnAdmin, longSize, len,
                "L_TmnSendFile", UDBClient.DefColType.COL_LONG, d_TmnSendFile, longSize, len,
                "L_EmpMgr", UDBClient.DefColType.COL_LONG, d_EmpMgr, longSize, len,
                "L_EmpAdd", UDBClient.DefColType.COL_LONG, d_EmpAdd, longSize, len,
                "L_EmpMod", UDBClient.DefColType.COL_LONG, d_EmpMod, longSize, len,
                "L_EmpDel", UDBClient.DefColType.COL_LONG, d_EmpDel, longSize, len,
                "L_EmpSendTerminal", UDBClient.DefColType.COL_LONG, d_EmpSendTerminal, longSize, len,
                "L_EmpTerminalMng", UDBClient.DefColType.COL_LONG, d_EmpTerminalMng, longSize, len,
                "L_EmpRegAdmin", UDBClient.DefColType.COL_LONG, d_EmpRegAdmin, longSize, len,
                "L_VstMgr", UDBClient.DefColType.COL_LONG, d_VstMgr, longSize, len,
                "L_VstAdd", UDBClient.DefColType.COL_LONG, d_VstAdd, longSize, len,
                "L_VstMod", UDBClient.DefColType.COL_LONG, d_VstMod, longSize, len,
                "L_VstDel", UDBClient.DefColType.COL_LONG, d_VstDel, longSize, len,
                "L_BlckMgr", UDBClient.DefColType.COL_LONG, d_BlckMgr, longSize, len,
                "L_BlckChange", UDBClient.DefColType.COL_LONG, d_BlckChange, longSize, len,
                "L_BlckRelease", UDBClient.DefColType.COL_LONG, d_BlckRelease, longSize, len,
                "L_BlckDel", UDBClient.DefColType.COL_LONG, d_BlckDel, longSize, len,
                "L_BlckMod", UDBClient.DefColType.COL_LONG, d_BlckMod, longSize, len,
                "L_AccMgr", UDBClient.DefColType.COL_LONG, d_AccMgr, longSize, len,
                "L_AccSet", UDBClient.DefColType.COL_LONG, d_AccSet, longSize, len,
                "L_MapMgr", UDBClient.DefColType.COL_LONG, d_MapMgr, longSize, len,
                "L_MapSet", UDBClient.DefColType.COL_LONG, d_MapSet, longSize, len,
                "L_TnaMgr", UDBClient.DefColType.COL_LONG, d_TnaMgr, longSize, len,
                "L_TnaSet", UDBClient.DefColType.COL_LONG, d_TnaSet, longSize, len,
                "L_TnaSpecial", UDBClient.DefColType.COL_LONG, d_TnaSpecial, longSize, len,
                "L_TnaWork", UDBClient.DefColType.COL_LONG, d_TnaWork, longSize, len,
                "L_TnaOutState", UDBClient.DefColType.COL_LONG, d_TnaOutState, longSize, len,
                "L_TnaOutExcRecord", UDBClient.DefColType.COL_LONG, d_TnaOutExcRecord, longSize, len,
                "L_TnaSummary", UDBClient.DefColType.COL_LONG, d_TnaSummary, longSize, len,
                "L_TnaSendResult", UDBClient.DefColType.COL_LONG, d_TnaSendResult, longSize, len,
                "L_TnaDelData", UDBClient.DefColType.COL_LONG, d_TnaDelData, longSize, len,
                "L_MealMgr", UDBClient.DefColType.COL_LONG, d_MealMgr, longSize, len,
                "L_MealOutRecord", UDBClient.DefColType.COL_LONG, d_MealOutRecord, longSize, len,
                "L_MealDelData", UDBClient.DefColType.COL_LONG, d_MealDelData, longSize, len,
                "L_MealOutDept", UDBClient.DefColType.COL_LONG, d_MealOutDept, longSize, len,
                "L_MealOutPerson", UDBClient.DefColType.COL_LONG, d_MealOutPerson, longSize, len,
                "L_MealSet", UDBClient.DefColType.COL_LONG, d_MealSet, longSize, len,
                "L_LogMgr", UDBClient.DefColType.COL_LONG, d_LogMgr, longSize, len,
                "L_LogOutRecord", UDBClient.DefColType.COL_LONG, d_LogOutRecord, longSize, len,
                "L_LogDelRecord", UDBClient.DefColType.COL_LONG, d_LogDelRecord, longSize, len,
                "L_DataBackup", UDBClient.DefColType.COL_LONG, d_DataBackup, longSize, len,
                "L_SetMgr", UDBClient.DefColType.COL_LONG, d_SetMgr, longSize, len,
                "L_SetLocal", UDBClient.DefColType.COL_LONG, d_SetLocal, longSize, len,
                "L_SetServer", UDBClient.DefColType.COL_LONG, d_SetServer, longSize, len,
                "L_SetPwd", UDBClient.DefColType.COL_LONG, d_SetPwd, longSize, len,
                "L_SetMail", UDBClient.DefColType.COL_LONG, d_SetMail, longSize, len,
                "L_SetWork", UDBClient.DefColType.COL_LONG, d_SetWork, longSize, len,
                "L_SetEtc", UDBClient.DefColType.COL_LONG, d_SetEtc, longSize, len,
                "L_SetRegInfo", UDBClient.DefColType.COL_LONG, d_SetRegInfo, longSize, len
                 );

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                txtCode.Text = code;
                txtName.Text = name;

                SetRbMgrScope(BitConverter.ToInt32(d_mgrScope, 0));

                chkMonitorMgr.Checked = BitConverter.ToInt32(d_MntMgr, 0) > 0 ? true : false;
                grbMonitor.Enabled = chkMonitorMgr.Checked;
                chkMonitor_client.Checked = BitConverter.ToInt32(d_MntClient, 0) > 0 ? true : false;
                chkMonitor_terminal.Checked = BitConverter.ToInt32(d_MntTerminal, 0) > 0 ? true : false;
                chkMonitor_authLog.Checked = BitConverter.ToInt32(d_MntAuthLog, 0) > 0 ? true : false;
                chkMonitor_event.Checked = BitConverter.ToInt32(d_MntEvent, 0) > 0 ? true : false;

                chkTerminalMgr.Checked = BitConverter.ToInt32(d_TmnMgr, 0) > 0 ? true : false;
                grbTerminal.Enabled = chkTerminalMgr.Checked;
                chkTerminal_add.Checked = BitConverter.ToInt32(d_TmnAdd, 0) > 0 ? true : false;
                chkTerminal_mod.Checked = BitConverter.ToInt32(d_TmnMod, 0) > 0 ? true : false;
                chkTerminal_del.Checked = BitConverter.ToInt32(d_TmnDel, 0) > 0 ? true : false;
                chkTerminal_upgrade.Checked = BitConverter.ToInt32(d_TmnUpgrade, 0) > 0 ? true : false;
                chkTerminal_option.Checked = BitConverter.ToInt32(d_TmnOption, 0) > 0 ? true : false;
                chkTerminal_admin.Checked = BitConverter.ToInt32(d_TmnAdmin, 0) > 0 ? true : false;
                chkTerminal_sendfile.Checked = BitConverter.ToInt32(d_TmnSendFile, 0) > 0 ? true : false;

                chkEmployeeMgr.Checked = BitConverter.ToInt32(d_EmpMgr, 0) > 0 ? true : false;
                grbEmployee.Enabled = chkEmployeeMgr.Checked;
                chkEmp_add.Checked = BitConverter.ToInt32(d_EmpAdd, 0) > 0 ? true : false;
                chkEmp_mod.Checked = BitConverter.ToInt32(d_EmpMod, 0) > 0 ? true : false;
                chkEmp_del.Checked = BitConverter.ToInt32(d_EmpDel, 0) > 0 ? true : false;
                chkEmp_send.Checked = BitConverter.ToInt32(d_EmpSendTerminal, 0) > 0 ? true : false;
                chkEmp_terminalMgm.Checked = BitConverter.ToInt32(d_EmpTerminalMng, 0) > 0 ? true : false;
                chkEmp_regAdmin.Checked = BitConverter.ToInt32(d_EmpRegAdmin, 0) > 0 ? true : false;

                chkVisitorMgr.Checked = BitConverter.ToInt32(d_VstMgr, 0) > 0 ? true : false;
                grbVisitor.Enabled = chkVisitorMgr.Checked;
                chkVisitor_add.Checked = BitConverter.ToInt32(d_VstAdd, 0) > 0 ? true : false;
                chkVisitor_mod.Checked = BitConverter.ToInt32(d_VstMod, 0) > 0 ? true : false;
                chkVisitor_del.Checked = BitConverter.ToInt32(d_VstDel, 0) > 0 ? true : false;

                chkBlacklistMgr.Checked = BitConverter.ToInt32(d_BlckMgr, 0) > 0 ? true : false;
                grbBlacklist.Enabled = chkBlacklistMgr.Checked;
                chkBlacklist_change.Checked = BitConverter.ToInt32(d_BlckChange, 0) > 0 ? true : false;
                chkBlacklist_release.Checked = BitConverter.ToInt32(d_BlckRelease, 0) > 0 ? true : false;
                chkBlacklist_del.Checked = BitConverter.ToInt32(d_BlckDel, 0) > 0 ? true : false;
                chkBlacklist_mod.Checked = BitConverter.ToInt32(d_BlckMod, 0) > 0 ? true : false;

                chkAccessMgr.Checked = BitConverter.ToInt32(d_AccMgr, 0) > 0 ? true : false;
                grbAccess.Enabled = chkAccessMgr.Checked;
                chkAcc_set.Checked = BitConverter.ToInt32(d_AccSet, 0) > 0 ? true : false;

                chkMapMgr.Checked = BitConverter.ToInt32(d_MapMgr, 0) > 0 ? true : false;
                grbMap.Enabled = chkMapMgr.Checked;
                chkMap_set.Checked = BitConverter.ToInt32(d_MapSet, 0) > 0 ? true : false;
                //
                chkTNAMgr.Checked = BitConverter.ToInt32(d_TnaMgr, 0) > 0 ? true : false;
                grbTNA.Enabled = chkTNAMgr.Checked;
                chkTna_set.Checked = BitConverter.ToInt32(d_TnaSet, 0) > 0 ? true : false;
                chkTna_special.Checked = BitConverter.ToInt32(d_TnaSpecial, 0) > 0 ? true : false;
                chkTna_work.Checked = BitConverter.ToInt32(d_TnaWork, 0) > 0 ? true : false;
                chkTna_outWorkState.Checked = BitConverter.ToInt32(d_TnaOutState, 0) > 0 ? true : false;
                chkTna_outExceptRecord.Checked = BitConverter.ToInt32(d_TnaOutExcRecord, 0) > 0 ? true : false;
                chkTna_summary.Checked = BitConverter.ToInt32(d_TnaSummary, 0) > 0 ? true : false;
                chkTna_sendResult.Checked = BitConverter.ToInt32(d_TnaSendResult, 0) > 0 ? true : false;
                chkTna_delData.Checked = BitConverter.ToInt32(d_TnaDelData, 0) > 0 ? true : false;

                chkMealMgr.Checked = BitConverter.ToInt32(d_MealMgr, 0) > 0 ? true : false;
                grbMeal.Enabled = chkMealMgr.Checked;
                chkMeal_outRecord.Checked = BitConverter.ToInt32(d_MealOutRecord, 0) > 0 ? true : false;
                chkMeal_delData.Checked = BitConverter.ToInt32(d_MealDelData, 0) > 0 ? true : false;
                chkMeal_outDept.Checked = BitConverter.ToInt32(d_MealOutDept, 0) > 0 ? true : false;
                chkMeal_outPerson.Checked = BitConverter.ToInt32(d_MealOutPerson, 0) > 0 ? true : false;
                chkMeal_set.Checked = BitConverter.ToInt32(d_MealSet, 0) > 0 ? true : false;

                chkLogMgr.Checked = BitConverter.ToInt32(d_LogMgr, 0) > 0 ? true : false;
                grbLog.Enabled = chkLogMgr.Checked;
                chkLog_outRecord.Checked = BitConverter.ToInt32(d_LogOutRecord, 0) > 0 ? true : false;
                chkLog_delRecord.Checked = BitConverter.ToInt32(d_LogDelRecord, 0) > 0 ? true : false;
                chkDataBackup.Checked = BitConverter.ToInt32(d_DataBackup, 0) > 0 ? true : false;

                chkSetMgr.Checked = BitConverter.ToInt32(d_SetMgr, 0) > 0 ? true : false;
                grbEnviernment.Enabled = chkSetMgr.Checked;
                chkSet_local.Checked = BitConverter.ToInt32(d_SetLocal, 0) > 0 ? true : false;
                chkSet_server.Checked = BitConverter.ToInt32(d_SetServer, 0) > 0 ? true : false;
                chkSet_pwd.Checked = BitConverter.ToInt32(d_SetPwd, 0) > 0 ? true : false;
                chkSet_mail.Checked = BitConverter.ToInt32(d_SetMail, 0) > 0 ? true : false;
                chkSet_work.Checked = BitConverter.ToInt32(d_SetWork, 0) > 0 ? true : false;
                chkSet_etc.Checked = BitConverter.ToInt32(d_SetEtc, 0) > 0 ? true : false;

                chkRegInfo.Checked = BitConverter.ToInt32(d_SetRegInfo, 0) > 0 ? true : false;
            }
            else
            {
                MessageBoxEx.Show("[R:cAuthority] Fail to Refresh Authority");
                return;
            }
        }

        private bool CheckCodeAndName()
        {
            if (txtCode.Text == Global.NONE_DEFINED)
            {
                txtCode.Focus();
                epTextCode.SetError(txtCode, MultiLanguage.GetText(MultiLanUnique.TDS_MSG_DEFAULTCODE));
                return false;
            }
            if (string.IsNullOrEmpty(txtCode.Text))
            {
                txtCode.Focus();
                epTextCode.SetError(txtCode, MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                return false;
            }
            if (txtCode.Text.Length < 2 || txtCode.Text.Length < 4)
            {
                txtCode.Focus();
                epTextCode.SetError(txtCode, MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                return false;
            }
            if (!Common.IsRightCode(txtCode.Text, txtCode.Text.Length))
            {
                txtCode.Focus();
                epTextCode.SetError(txtCode, MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                return false;
            }
            if (string.IsNullOrEmpty(txtName.Text))
            {
                txtName.Focus();
                epTextName.SetError(txtName, MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NAME));
                return false;
            }

            return true;
        }

        private int GetItemIndex(string code)
        {
            for (int i = 0; i < lsvData.Items.Count; i++)
            {
                if (code.Trim() == lsvData.Items[i].SubItems[0].Text.Trim())
                    return i;
            }
            return -1;
        }

        private void SetRbMgrScope(int mgrScope)
        {
            if (mgrScope == 0) //부서관리자
            {
                rdbMgrScope0.Checked = true;

                grbTerminal.Enabled = false;
                chkTerminalMgr.Enabled = false;
                chkTerminalMgr.Checked = false;
                //chkTerminal_add.Checked = false;
                //chkTerminal_mod.Checked = false;
                //chkTerminal_del.Checked = false;
                //chkTerminal_upgrade.Checked = false;
                //chkTerminal_option.Checked = false;
                //chkTerminal_admin.Checked = false;
                //chkTerminal_sendfile.Checked = false;

                grbEnviernment.Enabled = false;
                chkSetMgr.Enabled = false;
                chkSetMgr.Checked = false;
                //chkSet_local.Checked = false;
                //chkSet_server.Checked = false;
                //chkSet_pwd.Checked = false;
                //chkSet_mail.Checked = false;
                //chkSet_work.Checked = false;
                //chkSet_etc.Checked = false;
            }
            else // 사업장, 전체 과리자
            {
                if (mgrScope == 1) // 사업장 관리자
                {
                    rdbMgrScope1.Checked = true;
                    grbEnviernment.Enabled = false;
                    chkSetMgr.Enabled = false;
                    chkSetMgr.Checked = false;
                }
                else
                {
                    rdbMgrScope2.Checked = true;
                    grbEnviernment.Enabled = true;
                    chkSetMgr.Enabled = true;
                    chkSetMgr.Checked = true;
                }

                grbTerminal.Enabled = true;
                chkTerminalMgr.Enabled = true;
                chkTerminalMgr.Checked = true;
            }
        }

        private void rdbMgrScope0_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbMgrScope0.Checked)
                SetRbMgrScope(0);
        }

        private void rdbMgrScope1_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbMgrScope1.Checked)
                SetRbMgrScope(1);
        }

        private void rdbMgrScope2_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbMgrScope2.Checked)
                SetRbMgrScope(2);
        }

        private void chkMonitorMgr_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMonitorMgr.Checked)
                grbMonitor.Enabled = true;
            else
                grbMonitor.Enabled = false;
        }

        private void chkTerminalMgr_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTerminalMgr.Checked)
                grbTerminal.Enabled = true;
            else
                grbTerminal.Enabled = false;
        }

        private void chkEmployeeMgr_CheckedChanged(object sender, EventArgs e)
        {
            if (chkEmployeeMgr.Checked)
                grbEmployee.Enabled = true;
            else
                grbEmployee.Enabled = false;
        }

        private void chkVisitorMgr_CheckedChanged(object sender, EventArgs e)
        {
            if (chkVisitorMgr.Checked)
                grbVisitor.Enabled = true;
            else
                grbVisitor.Enabled = false;
        }

        private void chkBlacklistMgr_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBlacklistMgr.Checked)
                grbBlacklist.Enabled = true;
            else
                grbBlacklist.Enabled = false;
        }

        private void chkAccessMgr_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAccessMgr.Checked)
                grbAccess.Enabled = true;
            else
                grbAccess.Enabled = false;
        }

        private void chkMapMgr_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMapMgr.Checked)
                grbMap.Enabled = true;
            else
                grbMap.Enabled = false;
        }

        private void chkTNAMgr_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTNAMgr.Checked)
                grbTNA.Enabled = true;
            else
                grbTNA.Enabled = false;
        }

        private void chkLogMgr_CheckedChanged(object sender, EventArgs e)
        {
            if (chkLogMgr.Checked)
                grbLog.Enabled = true;
            else
                grbLog.Enabled = false;
        }

        private void chkMealMgr_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMealMgr.Checked)
                grbMeal.Enabled = true;
            else
                grbMeal.Enabled = false;
        }

        private void chkSetMgr_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSetMgr.Checked)
                grbEnviernment.Enabled = true;
            else
                grbEnviernment.Enabled = false;
        }

        private void InitCheckBox()
        {
            txtCode.Text = "";
            txtName.Text = "";

            SetRbMgrScope(0);

            grbMonitor.Enabled = false;
            chkMonitorMgr.Checked = false;
            chkMonitor_client.Checked = false;
            chkMonitor_terminal.Checked = false;
            chkMonitor_authLog.Checked = false;
            chkMonitor_event.Checked = false;

            grbTerminal.Enabled = false;
            chkTerminalMgr.Checked = false;
            chkTerminal_add.Checked = false;
            chkTerminal_mod.Checked = false;
            chkTerminal_del.Checked = false;
            chkTerminal_upgrade.Checked = false;
            chkTerminal_option.Checked = false;
            chkTerminal_admin.Checked = false;
            chkTerminal_sendfile.Checked = false;

            grbEmployee.Enabled = false;
            chkEmployeeMgr.Checked = false;
            chkEmp_add.Checked = false;
            chkEmp_mod.Checked = false;
            chkEmp_del.Checked = false;
            chkEmp_send.Checked = false;
            chkEmp_terminalMgm.Checked = false;
            chkEmp_regAdmin.Checked = false;

            grbVisitor.Enabled = false;
            chkVisitorMgr.Checked = false;
            chkVisitor_add.Checked = false;
            chkVisitor_mod.Checked = false;
            chkVisitor_del.Checked = false;

            grbBlacklist.Enabled = false;
            chkBlacklistMgr.Checked = false;
            chkBlacklist_change.Checked = false;
            chkBlacklist_release.Checked = false;
            chkBlacklist_del.Checked = false;
            chkBlacklist_mod.Checked = false;

            grbAccess.Enabled = false;
            chkAccessMgr.Checked = false;
            chkAcc_set.Checked = false;

            grbMap.Enabled = false;
            chkMapMgr.Checked = false;
            chkMap_set.Checked = false;
            //
            grbTNA.Enabled = false;
            chkTNAMgr.Checked = false;
            chkTna_set.Checked = false;
            chkTna_special.Checked = false;
            chkTna_work.Checked = false;
            chkTna_outWorkState.Checked = false;
            chkTna_outExceptRecord.Checked = false;
            chkTna_summary.Checked = false;
            chkTna_sendResult.Checked = false;
            chkTna_delData.Checked = false;

            grbMeal.Enabled = false;
            chkMealMgr.Checked = false;
            chkMeal_outRecord.Checked = false;
            chkMeal_delData.Checked = false;
            chkMeal_outDept.Checked = false;
            chkMeal_outPerson.Checked = false;
            chkMeal_set.Checked = false;

            grbLog.Enabled = false;
            chkLogMgr.Checked = false;
            chkLog_outRecord.Checked = false;
            chkLog_delRecord.Checked = false;
            chkDataBackup.Checked = false;

            grbEnviernment.Enabled = false;
            chkSetMgr.Checked = false;
            chkSet_local.Checked = false;
            chkSet_server.Checked = false;
            chkSet_pwd.Checked = false;
            chkSet_mail.Checked = false;
            chkSet_work.Checked = false;
            chkSet_etc.Checked = false;
                        
            chkRegInfo.Checked = false;
        }

        private void chkBlacklist_change_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBlacklist_change.Checked)
            {
                chkEmployeeMgr.Checked = true;
                chkEmp_add.Checked = true;
                chkEmp_mod.Checked = true;
            }
        }

        private void chkEmp_send_CheckedChanged(object sender, EventArgs e)
        {
            if(chkEmp_send.Checked)
            {
                chkTerminalMgr.Checked = true;
            }
        }

        private void chkEmp_terminalMgm_CheckedChanged(object sender, EventArgs e)
        {
            if(chkEmp_terminalMgm.Checked)
            { chkTerminalMgr.Checked = true;
            }
        }
    }
}

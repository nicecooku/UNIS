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
using System.Threading;

namespace unis.presentation.view.menu
{
    public partial class SetUserBatchFm : BasicStyle3Fm
    {
        public delegate void UpdateDelegate(JOB target, JOB func, string code, string uid);
        public event UpdateDelegate onUpdate;

        private LogManager log = new common.LogManager(LogType.Manager);

        public delegate void SetListDelegate(string value);

        //private readonly object _insertAutodownSyncLock = new object();
        //private readonly object _broadcastSyncLock = new object();
        //System.Collections.Queue m_broadcastQueue;
        //Thread m_broadcastThread;
        //System.Collections.Queue m_insertAutoDownQueue;
        //Thread m_insertAutoDownThread;

        UDBClient udbClient;


        public SetUserBatchFm()
        {
            InitializeComponent();
        }

        private void SetUserBatchFm_Load(object sender, EventArgs e)
        {
            // 구분
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_USER));
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR));
            // 사업장
            // 권한에 따른 소속정보 리스트 작업
            if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서 관리자 ==> 사업장 정보변경 안됨
            {
                cbbBranch.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice)));
                cbbBranch.SelectedIndex = 0;
                cbbBranch.Enabled = false;

                cbbDept.Items.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(Global.NONE_DEFINED)));
                cbbDept.Items.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(SystemConfig.LogonInfo.cPost)));
                cbbDept.SelectedIndex = 1;
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 1) // 사업장 관리자
            {
                // 자기사업장 & 미지정만 표시
                cbbBranch.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(Global.NONE_DEFINED)));
                cbbBranch.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice)));
                cbbBranch.SelectedIndex = 1;

                cbbDept.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                foreach (CodeName cn in SystemConfig.DepartmentInfo.GetCodeNames())
                {
                    cbbDept.Items.Add(Common.GetCodeNameString(cn));
                }
                cbbDept.SelectedText = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice));

            }
            else // 전체 관리자
            {
                cbbBranch.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                CodeName[] cnArr = SystemConfig.BranchInfo.GetCodeNames().ToArray();
                for (int i = 0; i < cnArr.Length; i++)
                {
                    cbbBranch.Items.Add(Common.GetCodeNameString(cnArr[i]));
                }
                cbbBranch.SelectedText = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice));

                cbbDept.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                cnArr = SystemConfig.DepartmentInfo.GetCodeNames().ToArray();
                for (int j = 0; j < cnArr.Length; j++)
                {
                    cbbDept.Items.Add(Common.GetCodeNameString(cnArr[j]));
                }
                cbbDept.SelectedText = Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(SystemConfig.LogonInfo.cPost));
            }

            cbbPosition.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));            
            foreach (CodeName cn in SystemConfig.StaffInfo.GetCodeNames())
            {
                cbbPosition.Items.Add(Common.GetCodeNameString(cn));
            }

            if (SystemConfig.LogonInfo.auth.AccessMgr)
                cbbFunction.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP));
            if (SystemConfig.LogonInfo.auth.TNAMgr)
                cbbFunction.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WORKCODE));
            if (SystemConfig.LogonInfo.auth.MealMgr)
                cbbFunction.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CODE_MEAL));

            // 사업장 일괄 변경 추가 건
            cbbFunction.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH));
            // 부서 일괄 변경 추가 건
            cbbFunction.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT));
            // 직급 일괄 변경 추가 건
            cbbFunction.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TITLE));
            


            cbbTarget.SelectedIndex = 0;
            cbbBranch.SelectedIndex = 0;
            cbbDept.SelectedIndex = 0;
            cbbPosition.SelectedIndex = 0;
            cbbFunction.SelectedIndex = 0;
            //cbbSetValue.SelectedIndex = 0;

        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_USERBATCH);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_USERBATCH);

            grbCondition.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONDITION_SETTING);
            lblTarget.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TARGET);
            lblBranch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            lblDept.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
            lblPosition.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE);
            lblFunction.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FUNCTION);
            lblSetValue.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONTENT);

            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH);
            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_unique.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            col_branch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            col_dept.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
            col_Title.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE);
            col_accGroup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP);
            col_work.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE_TA);
            col_meal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE_MEAL);
            col_result.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT);
        }

        public override void InitFont()
        {
            base.InitFont();

            btnSearch.Font = Font;
            btnApply.Font = Font;
            btnClose.Font = Font;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchUser();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (lsvData.CheckedItems.Count < 1)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SELECT_USER));
                return;
            }

            //if (cbbFunction.SelectedIndex == 0)
            //{
            if (udbClient != null)
            {
                udbClient.dbDisconnect();
                udbClient.svrDisconnect();
            }

            udbClient = new UDBClient("UserBatchWork");
            string Version = "";
            byte retVal = udbClient.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                //log.Info(string.Format("User Thread UDB Version : {0}", Version));

                string dest = "";
                if (udbClient.dbGetsource(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    Thread.Sleep(1000);
                    if (udbClient.dbGetsource(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        log.Error("[C:UDB] Fail to get UNIS_Database Source.");
                        udbClient.svrDisconnect();
                        return;
                    }
                }
                if (udbClient.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd) != (byte)UDBClient.DefRsp.RSP_OK)
                {
                    Thread.Sleep(1000);
                    if (udbClient.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        log.Error("[C:UDB] Fail to connect UNIS_Database");
                        udbClient.svrDisconnect();
                        return;
                    }

                }
            }
            else
            {
                log.Error("[C:UDB] Fail to connect UDB_Server!");
                return;
            }
            //}

            grbCondition.Enabled = false;
            cbbFunction.Enabled = false;
            cbbSetValue.Enabled = false;
            btnApply.Enabled = false;

            string strValue = Common.GetCode(cbbSetValue.Text);

            SetListDelegate setEmpListDelegate = new SetListDelegate(ProcBatchWork);
            IAsyncResult aResult = setEmpListDelegate.BeginInvoke(strValue, null, null);
            //ProcBatchWork();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SearchUser()
        {
            if (!SystemConfig.LogonInfo.auth.EmployeeMgr)
                return; // 출력 권한자만 볼수있음

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            string strQuery = string.Format("where a.L_Type = {0} and a.L_ID = b.L_UID", cbbTarget.SelectedIndex);

            if (SystemConfig.LogonInfo.auth.mgrScope == 2) // 전체
            {
                strQuery = string.Format("where a.L_Type = {0} and a.L_ID = b.L_UID", cbbTarget.SelectedIndex);
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
            {
                strQuery = string.Format("where a.L_Type = {0} and a.L_ID = b.L_UID and b.C_Office = '{1}'", Global.USER_EMPLOYE, SystemConfig.LogonInfo.cOffice);
            }
            else // 부서
            {
                strQuery = string.Format("where a.L_Type = {0} and a.L_ID = b.L_UID and b.C_Post = '{1}'", Global.USER_EMPLOYE, SystemConfig.LogonInfo.cPost);
            }


            lsvData.Items.Clear();

            switch (cbbTarget.SelectedIndex)
            {
                case 0: // User
                    MakeSearchCondition_User(ref strQuery);
                    break;
                case 1: // 방문객
                    MakeSearchCondition_Visitor(ref strQuery);
                    break;
                case 2:
                    break;
                case 3:
                    break;
                case 4:
                    break;
            }
            strQuery += " order by a.L_ID";

            //bool bResult = true;

            byte[] d_authPwd = new byte[SIZE.PASSWORD + 1]; byte[] l_authPwd = new byte[4];
            byte[] d_logonPwd = new byte[64 + 1]; byte[] l_logonPwd = new byte[4];

            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
            byte[] d_name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_unique = new byte[SIZE.USER_UNIQUEID + 1]; byte[] l_unique = new byte[4];
            byte[] d_optdatelimit = new byte[4]; byte[] l_optdatelimit = new byte[4];
            byte[] d_datelimit = new byte[SIZE.PERIOD + 1]; byte[] l_datelimit = new byte[4];
            byte[] d_access = new byte[SIZE.CODE4 + 1]; byte[] l_access = new byte[4];
            byte[] d_office = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_office = new byte[4];
            byte[] d_post = new byte[SIZE.POST_CODE + 1]; byte[] l_post = new byte[4];
            byte[] d_staff = new byte[SIZE.STAFF_CODE + 1]; byte[] l_staff = new byte[4];
            byte[] d_authority = new byte[SIZE.CODE4 + 1]; byte[] l_authority = new byte[4];
            byte[] d_work = new byte[SIZE.CODE4 + 1]; byte[] l_work = new byte[4];
            byte[] d_meal = new byte[SIZE.CODE4 + 1]; byte[] l_meal = new byte[4];
            byte[] d_money = new byte[SIZE.CODE4 + 1]; byte[] l_money = new byte[4];
            byte[] d_authtype = new byte[4]; ; byte[] l_authtype = new byte[4];
            byte[] d_identify = new byte[4]; ; byte[] l_identify = new byte[4];
            byte[] d_exceptpassback = new byte[4]; ; byte[] l_exceptpassback = new byte[4];

            // Visitor
            byte[] d_company = new byte[SIZE.COMPANY + 1]; byte[] l_company = new byte[4];
            byte[] d_info = new byte[SIZE.INFO + 1]; byte[] l_info = new byte[4];
            byte[] d_target = new byte[SIZE.TARGET + 1]; byte[] l_target = new byte[4];
            byte[] d_goal = new byte[SIZE.GOAL + 1]; byte[] l_goal = new byte[4];

            //string str;


            byte retVal;
            lsvData.BeginUpdate();
            try
            {
                if (cbbTarget.SelectedIndex == 0)
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("tUser a, tEmploye b", 8, strQuery,
                                "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                                "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name), l_name,
                                "a.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, Common.GetLength(d_unique), l_unique,
                        //"a.C_Password", UDBClient.DefColType.COL_VCHAR, d_authPwd, Common.GetLength(d_authPwd), l_authPwd,
                        //"a.C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_logonPwd, Common.GetLength(d_logonPwd), l_logonPwd,
                        //"a.L_AccessType", UDBClient.DefColType.COL_LONG, d_authtype, d_authtype.Length, l_authtype,
                        //"a.L_Identify", UDBClient.DefColType.COL_LONG, d_identify, Common.GetLength(d_identify), l_identify,
                                "a.C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_access, Common.GetLength(d_access), l_access,
                                "b.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, Common.GetLength(d_office), l_office,
                                "b.C_Post", UDBClient.DefColType.COL_VCHAR, d_post, Common.GetLength(d_post), l_post,
                                "b.C_Staff", UDBClient.DefColType.COL_VCHAR, d_staff, Common.GetLength(d_staff), l_staff,
                        //"b.C_Authority", UDBClient.DefColType.COL_CHAR, d_authority, Common.GetLength(d_authority), l_authority,
                        "b.C_Work", UDBClient.DefColType.COL_CHAR, d_work, Common.GetLength(d_work), l_work,
                        "b.C_Meal", UDBClient.DefColType.COL_CHAR, d_meal, Common.GetLength(d_meal), l_meal,
                        //"b.C_Money", UDBClient.DefColType.COL_CHAR, d_money, Common.GetLength(d_money), l_money,
                                "a.L_ExceptPassback", UDBClient.DefColType.COL_LONG, d_exceptpassback, d_exceptpassback.Length, l_exceptpassback);
                }
                else
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("tUser a, tVisitor b", 6, strQuery,
                                "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, Common.GetLength(d_id), l_id,
                                "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name), l_name,
                                "a.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, Common.GetLength(d_unique), l_unique,
                        //"a.C_Password", UDBClient.DefColType.COL_VCHAR, d_authPwd, Common.GetLength(d_authPwd), l_authPwd,
                        //"a.C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_logonPwd, Common.GetLength(d_logonPwd), l_logonPwd,
                        //"a.L_AccessType", UDBClient.DefColType.COL_LONG, d_authtype, Common.GetLength(d_authtype), l_authtype,
                        //"a.L_Identify", UDBClient.DefColType.COL_LONG, d_identify, Common.GetLength(d_identify), l_identify,
                                "a.C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_access, Common.GetLength(d_access), l_access,
                                "b.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, Common.GetLength(d_office), l_office,
                                "b.C_Post", UDBClient.DefColType.COL_VCHAR, d_post, Common.GetLength(d_post), l_post,
                        //"b.C_Target", UDBClient.DefColType.COL_VCHAR, d_target, Common.GetLength(d_target), l_target,
                        //"b.C_Goal", UDBClient.DefColType.COL_VCHAR, d_goal, Common.GetLength(d_goal), l_goal,
                        //"b.C_Company", UDBClient.DefColType.COL_VCHAR, d_company, Common.GetLength(d_company), l_company,
                                "b.C_Info", UDBClient.DefColType.COL_VCHAR, d_info, Common.GetLength(d_info), l_info);
                }
                int nItem = 0;
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        string strID = BitConverter.ToInt32(d_id, 0).ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                        string strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                        string strUnique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                        string strBranch = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0))));
                        string strDept = Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(Common.GetString(d_post, 0, BitConverter.ToInt32(l_post, 0))));
                        string strStaff = "";
                        if(cbbTarget.SelectedIndex == 0)
                            strStaff = Common.GetCodeNameString(SystemConfig.StaffInfo.GetCodeName(Common.GetString(d_staff, 0, BitConverter.ToInt32(l_staff, 0))));
                        else
                            strStaff = "****";
                        //string strAuthority = Common.GetCodeNameString(SystemConfig.AuthorityInfo.GetCodeName(Common.GetString(d_authority, 0, BitConverter.ToInt32(l_authority, 0))));
                        string strAccess = Common.GetCodeNameString(SystemConfig.AccessInfo.GetCodeName(Common.GetString(d_access, 0, BitConverter.ToInt32(l_access, 0))));
                        //string strExceptionPassback = BitConverter.ToInt32(d_exceptpassback, 0) == 0 ? "N" : "Y";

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

                        // 근태 코드                    
                        string strCode = Common.GetString(d_work, 0, BitConverter.ToInt32(l_work, 0));
                        CodeName cn = SystemConfig.WorkTypeInfo.GetCodeName(strCode);
                        string strWorkType = "****";
                        if (cn == null)
                            strWorkType = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                        else
                            strWorkType = Common.GetCodeNameString(cn);
                        // 식수 코드
                        strCode = Common.GetString(d_meal, 0, BitConverter.ToInt32(l_meal, 0));
                        MealType mt = SystemConfig.MealTypeInfo.GetMealType(strCode);
                        string strMeal = "";
                        if (mt == null)
                            strMeal = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                        else
                            strMeal = string.Format("{0} : {1}", mt.Code, mt.Name);
                        //// 시급 코드
                        //strCode = Common.GetString(d_money, 0, BitConverter.ToInt32(l_money, 0));
                        //cn = SystemConfig.WorkMoneyInfo.GetCodeName(strCode);
                        //string strMoney = "";
                        //if (string.IsNullOrEmpty(strMoney) || SystemConfig.WorkMoneyInfo == null)
                        //    strMoney = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                        //else
                        //    strMoney = Common.GetCodeNameString(cn);
                        ////                   
                        //string str1toN = "";
                        //if (BitConverter.ToInt32(d_identify, 0) == 0)
                        //    str1toN = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE1);
                        //else
                        //    str1toN = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0);
                        //// 
                        //string strAuthPwd = Common.GetString(d_authPwd, 0, BitConverter.ToInt32(l_authPwd, 0));
                        //// 
                        //string strLogonPwd = Common.GetString(d_logonPwd, 0, BitConverter.ToInt32(l_logonPwd, 0));
                        ////
                        //string strCompany = Common.GetString(d_company, 0, BitConverter.ToInt32(l_company, 0));
                        //string strInfo = Common.GetString(d_info, 0, BitConverter.ToInt32(l_info, 0));
                        //string strTarget = Common.GetString(d_target, 0, BitConverter.ToInt32(l_target, 0));
                        //string strGoal = Common.GetString(d_goal, 0, BitConverter.ToInt32(l_goal, 0));

                        ListViewItem lvi = new ListViewItem();
                        lvi.SubItems.Add(strID);
                        lvi.SubItems.Add(strName);
                        lvi.SubItems.Add(strUnique);
                        lvi.SubItems.Add(strBranch);
                        lvi.SubItems.Add(strDept);
                        lvi.SubItems.Add(strStaff);
                        lvi.SubItems.Add(strAccess);
                        lvi.SubItems.Add(strWorkType);
                        lvi.SubItems.Add(strMeal);
                        lvi.SubItems.Add("");
                        lsvData.Items.Add(lvi);

                        nItem++;
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[R:tUser,tEmploye] Fail to get Employe List.!!!");
                }
            }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();

                lsvData.EndUpdate();

                WaitDialog.Close();
                lblStatus.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDF_RESULT_SEARCH).Replace("%d", ""), lsvData.Items.Count);
            }
        }

        private void MakeSearchCondition_User(ref string strQuery)
        {

            string strFilter = "";
            string str = "";

            if (cbbBranch.SelectedIndex > 0 && SystemConfig.LogonInfo.auth.mgrScope == 2) // 사업장
            {
                if (strQuery == "")
                    strQuery += " where";
                else
                    strQuery += " and";
                str = cbbBranch.Text;
                strFilter = string.Format(" b.C_Office = '{0}'", str.Remove(Common.GetCodeSize(str), str.Length - Common.GetCodeSize(str)));
                strQuery += strFilter;
            }
            if (cbbDept.SelectedIndex > 0) // 부서
            {
                if (strQuery == "")
                    strQuery += " where";
                else
                    strQuery += " and";

                str = cbbDept.Text;
                strFilter = string.Format(" b.C_Post = '{0}'", str.Remove(Common.GetCodeSize(str), str.Length - Common.GetCodeSize(str)));
                strQuery += strFilter;
            }
            if (cbbPosition.SelectedIndex > 0) // 직위
            {
                if (strQuery == "")
                    strQuery += " where";
                else
                    strQuery += " and";

                str = cbbPosition.Text;
                strFilter = string.Format(" b.C_Staff = '{0}'", str.Remove(Common.GetCodeSize(str), str.Length - Common.GetCodeSize(str)));
                strQuery += strFilter;
            }
        }

        private void MakeSearchCondition_Visitor(ref string strQuery)
        {
            string strFilter = "";
            string str;

            if (cbbBranch.SelectedIndex > 0 && SystemConfig.LogonInfo.auth.mgrScope == 2) // 사업장
            {
                if (strQuery == "") strQuery += " where";
                else strQuery += " and";
                str = cbbBranch.Text;
                strFilter = string.Format(" b.C_Office = '{0}'", str.Remove(Common.GetCodeSize(str), str.Length - Common.GetCodeSize(str)));
                strQuery += strFilter;
            }
            if (cbbDept.SelectedIndex > 0) // 부서
            {

                if (strQuery == "") strQuery += " where";
                else strQuery += " and";
                str = cbbDept.Text;
                strFilter = string.Format(" b.C_Post = '{0}'", str.Remove(Common.GetCodeSize(str), str.Length - Common.GetCodeSize(str)));
                strQuery += strFilter;
            }
        }

        private void cbbTarget_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbbFunction.Items.Clear();
            if (cbbTarget.SelectedIndex == 1)
            {
                lblDept.Enabled = false;
                cbbDept.Enabled = false;
                lblPosition.Enabled = false;
                cbbPosition.Enabled = false;

                if (SystemConfig.LogonInfo.auth.AccessMgr)
                {
                    cbbFunction.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP));
                    cbbFunction.SelectedIndex = 0;
                }
            }
            else
            {
                lblDept.Enabled = true;
                cbbDept.Enabled = true;
                lblPosition.Enabled = true;
                cbbPosition.Enabled = true;

                if (SystemConfig.LogonInfo.auth.AccessMgr)
                    cbbFunction.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP));
                if (SystemConfig.LogonInfo.auth.TNAMgr)
                    cbbFunction.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WORKCODE));
                if (SystemConfig.LogonInfo.auth.MealMgr)
                    cbbFunction.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CODE_MEAL));

                // 사업장 일괄 변경 추가 건
                cbbFunction.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH));
                // 부서 일괄 변경 추가 건
                cbbFunction.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT));
                // 직급 일괄 변경 추가 건
                cbbFunction.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TITLE));


                cbbFunction.SelectedIndex = 0;
            }
        }

        private void cbbFunction_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbbSetValue.Items.Clear();
            if (cbbFunction.SelectedIndex == 1)
            {
                if (SystemConfig.WorkTypeInfo == null)
                {
                    cbbSetValue.Items.Add(string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE)));
                }
                else
                    foreach (CodeName wt in SystemConfig.WorkTypeInfo.GetCodeNames())
                    {
                        cbbSetValue.Items.Add(string.Format("{0} : {1}", wt.Code, wt.Name));
                    }

            }
            else if (cbbFunction.SelectedIndex == 2)
            {
                if (SystemConfig.MealTypeInfo == null)
                {
                    cbbSetValue.Items.Add(string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE)));
                }
                else
                    foreach (MealType mt in SystemConfig.MealTypeInfo.GetMealTypes())
                    {
                        cbbSetValue.Items.Add(string.Format("{0} : {1}", mt.Code, mt.Name));
                    }
            }
            else if(cbbFunction.SelectedIndex == 3)     // 사업장 모두 변경
            {
                CodeName[] cnArr = SystemConfig.BranchInfo.GetCodeNames().ToArray();
                for (int i = 0; i < cnArr.Length; i++)
                {
                    cbbSetValue.Items.Add(Common.GetCodeNameString(cnArr[i]));
                }

                cbbSetValue.SelectedIndex = 1;
            }
            else if (cbbFunction.SelectedIndex == 4)    // 부서 모두 변경
            {
                CodeName[] cnArr = SystemConfig.DepartmentInfo.GetCodeNames().ToArray();
                for (int i = 0; i < cnArr.Length; i++)
                {
                    cbbSetValue.Items.Add(Common.GetCodeNameString(cnArr[i]));
                }

                cbbSetValue.SelectedIndex = 1;
            }
            else if (cbbFunction.SelectedIndex == 5)    // 타이틀 모두 변경
            {
                foreach(CodeName cn in SystemConfig.StaffInfo.GetCodeNames())
                {
                    cbbSetValue.Items.Add(string.Format("{0} : {1}", cn.Code, cn.Name));
                }
            }
            else if (cbbFunction.SelectedIndex == 0)
            {
                foreach (CodeName cn in SystemConfig.AccessInfo.GetCodeNames())
                {
                    cbbSetValue.Items.Add(Common.GetCodeNameString(cn));
                }
            }

            cbbSetValue.SelectedIndex = 0;
        }

        private bool UpdateAccessGroup(string uid, string accCode)
        {
            string strQuery = string.Format(" Where L_ID = {0}", uid);

            byte retVal = SocketManager.UDBClient.dbRecordUpdate("tUser", 1, strQuery,
                              "C_AccessGroup", UDBClient.DefColType.COL_CHAR, accCode, Common.GetLength(accCode));
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                return false;

            DBFunction dbFunc = new DBFunction();
            dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_ACCESSGROUP_CHANGE, LOG.PROC_MODIFY, uid.PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), accCode);

            User usr = SystemConfig.UserInfo.GetUser(Convert.ToInt32(uid));
            usr.AccessGroup = accCode;
            SystemConfig.UserInfo.Update(usr);

            if (onUpdate != null)
                onUpdate(cbbTarget.SelectedIndex == 0 ? JOB.CLASS_EMPLOYE : JOB.CLASS_VISITOR, JOB.CLASS_ACCESS, accCode, uid);
            return true;
        }

        private bool UpdateWork(string uid, string sCode)
        {
            byte retVal;
            string strQuery = string.Format(" Where  L_UID = {0}", uid);
            if (cbbTarget.SelectedIndex == 0)
            {
                retVal = SocketManager.UDBClient.dbRecordUpdate("tEmploye", 1, strQuery,
                              "C_Work", UDBClient.DefColType.COL_CHAR, sCode, Common.GetLength(sCode));
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    return false;
            }

            DBFunction dbFunc = new DBFunction();
            dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_SCHEDULE_CHANGE, LOG.PROC_MODIFY, uid.PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), sCode);

            Employee emp = SystemConfig.EmployeeInfo.GetEmployee(Convert.ToInt32(uid));
            emp.Work = sCode;
            SystemConfig.EmployeeInfo.Update(emp);

            if (onUpdate != null)
                onUpdate(cbbTarget.SelectedIndex == 0 ? JOB.CLASS_EMPLOYE : JOB.CLASS_VISITOR, JOB.CLASS_WORK, sCode, uid);
            return true;
        }

        private bool UpdateMeal(string uid, string sCode)
        {
            byte retVal = 0;
            string strQuery = string.Format(" Where  L_UID = {0}", uid);
            if (cbbTarget.SelectedIndex == 0)
            {
                retVal = SocketManager.UDBClient.dbRecordUpdate("tEmploye", 1, strQuery,
                              "C_Meal", UDBClient.DefColType.COL_CHAR, sCode, Common.GetLength(sCode));
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    return false;
            }

            DBFunction dbFunc = new DBFunction();
            dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_MEALCODE_CHANGE, LOG.PROC_MODIFY, uid.PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), sCode);

            Employee emp = SystemConfig.EmployeeInfo.GetEmployee(Convert.ToInt32(uid));
            emp.Meal = sCode;
            SystemConfig.EmployeeInfo.Update(emp);

            if (onUpdate != null)
                onUpdate(cbbTarget.SelectedIndex == 0 ? JOB.CLASS_EMPLOYE : JOB.CLASS_VISITOR, JOB.CLASS_MEAL, sCode, uid);
            return true;
        }

        private bool UpdateBranch(string uid, string sCode)
        {
            byte retVal;
            string strQuery = string.Format(" Where  L_UID = {0}", uid);
            if (cbbTarget.SelectedIndex == 0)
            {
                retVal = SocketManager.UDBClient.dbRecordUpdate("tEmploye", 1, strQuery,
                              "C_Office", UDBClient.DefColType.COL_CHAR, sCode, Common.GetLength(sCode));
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    return false;
            }

            DBFunction dbFunc = new DBFunction();
            dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_SCHEDULE_CHANGE, LOG.PROC_MODIFY, uid.PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), sCode);

            Employee emp = SystemConfig.EmployeeInfo.GetEmployee(Convert.ToInt32(uid));
            emp.Office = sCode;
            SystemConfig.EmployeeInfo.Update(emp);

            if (onUpdate != null)
                onUpdate(cbbTarget.SelectedIndex == 0 ? JOB.CLASS_EMPLOYE : JOB.CLASS_VISITOR, JOB.CLASS_OFFICE, sCode, uid);
            return true;
        }

        private bool UpdateDept(string uid, string sCode)
        {
            byte retVal;
            string strQuery = string.Format(" Where  L_UID = {0}", uid);
            if (cbbTarget.SelectedIndex == 0)
            {
                retVal = SocketManager.UDBClient.dbRecordUpdate("tEmploye", 1, strQuery,
                              "C_Post", UDBClient.DefColType.COL_CHAR, sCode, Common.GetLength(sCode));
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    return false;
            }

            DBFunction dbFunc = new DBFunction();
            dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_SCHEDULE_CHANGE, LOG.PROC_MODIFY, uid.PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), sCode);

            Employee emp = SystemConfig.EmployeeInfo.GetEmployee(Convert.ToInt32(uid));
            emp.Post = sCode;
            SystemConfig.EmployeeInfo.Update(emp);

            if (onUpdate != null)
                onUpdate(cbbTarget.SelectedIndex == 0 ? JOB.CLASS_EMPLOYE : JOB.CLASS_VISITOR, JOB.CLASS_POST, sCode, uid);
            return true;
        }

        private bool UpdateTitle(string uid, string sCode)
        {
            byte retVal;
            string strQuery = string.Format(" Where  L_UID = {0}", uid);
            if (cbbTarget.SelectedIndex == 0)
            {
                retVal = SocketManager.UDBClient.dbRecordUpdate("tEmploye", 1, strQuery,
                              "C_Staff", UDBClient.DefColType.COL_CHAR, sCode, Common.GetLength(sCode));
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    return false;
            }

            DBFunction dbFunc = new DBFunction();
            dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_SCHEDULE_CHANGE, LOG.PROC_MODIFY, uid.PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), sCode);

            Employee emp = SystemConfig.EmployeeInfo.GetEmployee(Convert.ToInt32(uid));
            emp.Staff = sCode;
            SystemConfig.EmployeeInfo.Update(emp);

            if (onUpdate != null)
                onUpdate(cbbTarget.SelectedIndex == 0 ? JOB.CLASS_EMPLOYE : JOB.CLASS_VISITOR, JOB.CLASS_STAFF, sCode, uid);
            return true;
        }

        private void ProcBatchWork(string value)
        {
            try
            {
                DBFunction dbFunc = new DBFunction();

                this.SafeInvoke(s =>
                {
                    string strTargetValue = cbbSetValue.Text;
                    int nTotalCount = lsvData.Items.Count;
                    int nCheckedCount = 0;
                    nCheckedCount = lsvData.CheckedItems.Count;
                    int nCount = 0;
                    for (int i = 0; i < nTotalCount; i++)
                    {
                        if (!lsvData.Items[i].Checked) continue;

                        bool retVal = false;
                        string strID = lsvData.Items[i].SubItems[1].Text;
                        string strBranch = lsvData.Items[i].SubItems[4].Text;

                        if (cbbFunction.SelectedIndex == 0)
                            retVal = UpdateAccessGroup(strID, value);
                        else if (cbbFunction.SelectedIndex == 1)
                            retVal = UpdateWork(strID, value);
                        else if (cbbFunction.SelectedIndex == 2)
                            retVal = UpdateMeal(strID, value);
                        else if (cbbFunction.SelectedIndex == 3)
                            retVal = UpdateBranch(strID, value);
                        else if( cbbFunction.SelectedIndex == 4)
                            retVal = UpdateDept(strID, value);
                        else if (cbbFunction.SelectedIndex == 5)
                            retVal = UpdateTitle(strID, value);
                            

                        if (SocketManager.UDBClient.dbType == (int)unis.socket.client.UDBClient.DefDB.DB_ACCESS) Thread.Sleep(50); //Thread.Sleep(500); // 자료 Commit 시간 확보
                        else Thread.Sleep(10);

                        if (retVal)
                        {
                            JOB target;

                            if (cbbTarget.SelectedIndex == 0)
                            {
                                target = JOB.CLASS_EMPLOYE;
                            }
                            else
                            {
                                target = JOB.CLASS_VISITOR;
                            }

                            if (cbbFunction.SelectedIndex == 0) // 출입그룹
                            {
                                lsvData.Items[i].SubItems[7].Text = strTargetValue;
                                retVal = dbFunc.DBChangedInfo(udbClient, DateTime.Now.ToString("yyyyMMddHHmmss"), (int)target, (int)JOB.PROC_MODIFY, int.Parse(strID), Common.GetCode(value));
                            }
                            else if (cbbFunction.SelectedIndex == 1) // 근태 코드
                            {
                                lsvData.Items[i].SubItems[8].Text = strTargetValue;
                                retVal = dbFunc.DBChangedInfo(udbClient, DateTime.Now.ToString("yyyyMMddHHmmss"), (int)target, (int)JOB.PROC_MODIFY, int.Parse(strID), Global.NONE_DEFINED);
                            }
                            else if (cbbFunction.SelectedIndex == 2) // 식수 코드
                            {
                                lsvData.Items[i].SubItems[9].Text = strTargetValue;
                                retVal = dbFunc.DBChangedInfo(udbClient, DateTime.Now.ToString("yyyyMMddHHmmss"), (int)target, (int)JOB.PROC_MODIFY, int.Parse(strID), Global.NONE_DEFINED);
                            }
                            else if(cbbFunction.SelectedIndex == 3) // 사업장 코드
                            {
                                lsvData.Items[i].SubItems[4].Text = strTargetValue;
                                retVal = dbFunc.DBChangedInfo(udbClient, DateTime.Now.ToString("yyyyMMddHHmmss"), (int)target, (int)JOB.PROC_MODIFY, int.Parse(strID), Global.NONE_DEFINED);
                            }
                            else if(cbbFunction.SelectedIndex == 4) // 부서 코드
                            {
                                lsvData.Items[i].SubItems[5].Text = strTargetValue;
                                retVal = dbFunc.DBChangedInfo(udbClient, DateTime.Now.ToString("yyyyMMddHHmmss"), (int)target, (int)JOB.PROC_MODIFY, int.Parse(strID), Global.NONE_DEFINED);
                            }
                            else if(cbbFunction.SelectedIndex == 5) // 타이틀 코드
                            {
                                lsvData.Items[i].SubItems[6].Text = strTargetValue;
                            }

                            if (retVal)
                            {
                                lsvData.Items[i].Checked = false;
                                lsvData.Items[i].SubItems[10].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
                            }
                            else
                            {
                                lsvData.Items[i].SubItems[10].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                                return;
                            }

                        }
                        else
                        {
                            lsvData.Items[i].SubItems[10].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                            return;
                        }

                        //if (i % 50 == 0)
                            Application.DoEvents();

                        lsvData.Items[i].EnsureVisible();

                        nCount++;
                    }

                    grbCondition.Enabled = true;
                    cbbFunction.Enabled = true;
                    cbbSetValue.Enabled = true;
                    btnApply.Enabled = true;
                });

            }
            catch (Exception ex)
            {

            }
        }

        private void SetUserBatchFm_Move(object sender, EventArgs e)
        {
            Global.ParentDlgPoint = PointToScreen(this.Location);
        }

        private void SetUserBatchFm_Resize(object sender, EventArgs e)
        {
            Global.ParentDlgSize = this.Size;
        }

        private void SetUserBatchFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (udbClient != null)
            {
                udbClient.dbDisconnect();
                udbClient.svrDisconnect();
            }
        }

    }
}

/*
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
using System.Threading;

namespace unis.presentation.view.menu
{
    public partial class SetUserBatchFm : BasicStyle3Fm
    {
        public delegate void UpdateDelegate(JOB target, JOB func, string code, string uid);
        public event UpdateDelegate onUpdate;

        private LogManager log = new common.LogManager(LogType.Manager);

        public delegate void SetListDelegate(string value);

        private readonly object _insertAutodownSyncLock = new object();
        private readonly object _broadcastSyncLock = new object();
        System.Collections.Queue m_broadcastQueue;
        Thread m_broadcastThread;
        System.Collections.Queue m_insertAutoDownQueue;
        Thread m_insertAutoDownThread;

        UDBClient udbClient;


        public SetUserBatchFm()
        {
            InitializeComponent();
        }

        private void SetUserBatchFm_Load(object sender, EventArgs e)
        {
            // 구분
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_USER));
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR));
            // 사업장
            // 권한에 따른 소속정보 리스트 작업
            if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서 관리자 ==> 사업장 정보변경 안됨
            {
                cbbBranch.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice)));
                cbbBranch.SelectedIndex = 0;
                cbbBranch.Enabled = false;

                cbbDept.Items.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(Global.NONE_DEFINED)));
                cbbDept.Items.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(SystemConfig.LogonInfo.cPost)));
                cbbDept.SelectedIndex = 1;
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 1) // 사업장 관리자
            {
                // 자기사업장 & 미지정만 표시
                cbbBranch.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(Global.NONE_DEFINED)));
                cbbBranch.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice)));
                cbbBranch.SelectedIndex = 1;

                cbbDept.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                foreach (CodeName cn in SystemConfig.DepartmentInfo.GetCodeNames())
                {
                    cbbDept.Items.Add(Common.GetCodeNameString(cn));
                }
                cbbDept.SelectedText = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice));

            }
            else // 전체 관리자
            {
                cbbBranch.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                CodeName[] cnArr = SystemConfig.BranchInfo.GetCodeNames().ToArray();
                for (int i = 0; i < cnArr.Length; i++)
                {
                    cbbBranch.Items.Add(Common.GetCodeNameString(cnArr[i]));
                }
                cbbBranch.SelectedText = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice));

                cbbDept.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                cnArr = SystemConfig.DepartmentInfo.GetCodeNames().ToArray();
                for (int j = 0; j < cnArr.Length; j++)
                {
                    cbbDept.Items.Add(Common.GetCodeNameString(cnArr[j]));
                }
                cbbDept.SelectedText = Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(SystemConfig.LogonInfo.cOffice));
            }

            cbbPosition.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
            foreach (CodeName cn in SystemConfig.StaffInfo.GetCodeNames())
            {
                cbbPosition.Items.Add(Common.GetCodeNameString(cn));
            }

            cbbFunction.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP));
            cbbFunction.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WORKCODE));
            cbbFunction.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CODE_MEAL));

            cbbTarget.SelectedIndex = 0;
            cbbBranch.SelectedIndex = 0;
            cbbDept.SelectedIndex = 0;
            cbbPosition.SelectedIndex = 0;
            cbbFunction.SelectedIndex = 0;
            //cbbSetValue.SelectedIndex = 0;

        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_USERBATCH);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_USERBATCH);

            grbCondition.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONDITION_SETTING);
            lblTarget.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TARGET);
            lblBranch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            lblDept.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
            lblPosition.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE);
            lblFunction.Text = MultiLanguage.GetText(MultiLanUnique.TDS_FUNCTION);
            lblSetValue.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONTENT);

            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH);
            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_unique.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            col_branch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            col_accGroup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP);
            col_work.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE_TA);
            col_meal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE_MEAL);
            col_result.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT);
        }

        public override void InitFont()
        {
            base.InitFont();

            btnSearch.Font = Font;
            btnApply.Font = Font;
            btnClose.Font = Font;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchUser();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (lsvData.CheckedItems.Count < 1)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SELECT_USER));
                return;
            }

            if (cbbFunction.SelectedIndex == 0)
            {
                m_broadcastQueue = new System.Collections.Queue();
                if (m_broadcastThread != null) m_broadcastThread.Abort();
                m_broadcastThread = new Thread(new ThreadStart(BroadcastWorkProc));
                m_broadcastThread.Start();

                m_insertAutoDownQueue = new System.Collections.Queue();
                if (m_insertAutoDownThread != null) m_insertAutoDownThread.Abort();
                m_insertAutoDownThread = new Thread(new ThreadStart(InsertAutoDownWorkProc));
                m_insertAutoDownThread.Start();

                udbClient = new UDBClient("UserBatchWork");

                string Version = "";
                byte retVal = udbClient.svrConnect(SystemConfig.RemoteConfig.Connection.UDBServerIP, SystemConfig.RemoteConfig.Connection.UDBServerPort, ref Version);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    log.Info(string.Format("User Thread UDB Version : {0}", Version));

                    string dest = "";
                    if (udbClient.dbGetsource(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        Thread.Sleep(1000);
                        if (udbClient.dbGetsource(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd, ref dest) != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            log.Error("[C:UDB] Fail to get UNIS_Database Source.");
                            SocketManager.UDBClient.svrDisconnect();
                            return;
                        }
                    }
                    if (udbClient.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd) != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        Thread.Sleep(1000);
                        if (udbClient.dbConnect(Global.UNIS_Name, Global.UNIS_User, Global.UNIS_Pwd) != (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            log.Error("[C:UDB] Fail to connect UNIS_Database");
                            SocketManager.UDBClient.svrDisconnect();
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

            string strValue = Common.GetCode(cbbSetValue.Text);

            SetListDelegate setEmpListDelegate = new SetListDelegate(ProcBatchWork);
            IAsyncResult aResult = setEmpListDelegate.BeginInvoke(strValue, null, null);
            //ProcBatchWork();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SearchUser()
        {
            if (!SystemConfig.LogonInfo.auth.EmployeeMgr)
                return; // 출력 권한자만 볼수있음

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            string strQuery = string.Format("where a.L_Type = {0} and a.L_ID = b.L_UID", cbbTarget.SelectedIndex);

            if (SystemConfig.LogonInfo.auth.mgrScope == 2) // 전체
            {
                strQuery = string.Format("where a.L_Type = {0} and a.L_ID = b.L_UID", cbbTarget.SelectedIndex);
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
            {
                strQuery = string.Format("where a.L_Type = {0} and a.L_ID = b.L_UID and b.C_Office = '{1}'", Global.USER_EMPLOYE, SystemConfig.LogonInfo.cOffice);
            }
            else // 부서
            {
                strQuery = string.Format("where a.L_Type = {0} and a.L_ID = b.L_UID and b.C_Post = '{1}'", Global.USER_EMPLOYE, SystemConfig.LogonInfo.cPost);
            }


            lsvData.Items.Clear();

            switch (cbbTarget.SelectedIndex)
            {
                case 0: // User
                    MakeSearchCondition_User(ref strQuery);
                    break;
                case 1: // 방문객
                    MakeSearchCondition_Visitor(ref strQuery);
                    break;
                case 2:
                    break;
                case 3:
                    break;
                case 4:
                    break;
            }
            strQuery += " order by a.L_ID";

            //bool bResult = true;

            byte[] d_authPwd = new byte[SIZE.PASSWORD + 1]; byte[] l_authPwd = new byte[4];
            byte[] d_logonPwd = new byte[64 + 1]; byte[] l_logonPwd = new byte[4];

            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
            byte[] d_name = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_unique = new byte[SIZE.USER_UNIQUEID + 1]; byte[] l_unique = new byte[4];
            byte[] d_optdatelimit = new byte[4]; byte[] l_optdatelimit = new byte[4];
            byte[] d_datelimit = new byte[SIZE.PERIOD + 1]; byte[] l_datelimit = new byte[4];
            byte[] d_access = new byte[SIZE.CODE4 + 1]; byte[] l_access = new byte[4];
            byte[] d_office = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_office = new byte[4];
            byte[] d_post = new byte[SIZE.POST_CODE + 1]; byte[] l_post = new byte[4];
            byte[] d_staff = new byte[SIZE.STAFF_CODE + 1]; byte[] l_staff = new byte[4];
            byte[] d_authority = new byte[SIZE.CODE4 + 1]; byte[] l_authority = new byte[4];
            byte[] d_work = new byte[SIZE.CODE4 + 1]; byte[] l_work = new byte[4];
            byte[] d_meal = new byte[SIZE.CODE4 + 1]; byte[] l_meal = new byte[4];
            byte[] d_money = new byte[SIZE.CODE4 + 1]; byte[] l_money = new byte[4];
            byte[] d_authtype = new byte[4]; ; byte[] l_authtype = new byte[4];
            byte[] d_identify = new byte[4]; ; byte[] l_identify = new byte[4];
            byte[] d_exceptpassback = new byte[4]; ; byte[] l_exceptpassback = new byte[4];

            // Visitor
            byte[] d_company = new byte[SIZE.COMPANY + 1]; byte[] l_company = new byte[4];
            byte[] d_info = new byte[SIZE.INFO + 1]; byte[] l_info = new byte[4];
            byte[] d_target = new byte[SIZE.TARGET + 1]; byte[] l_target = new byte[4];
            byte[] d_goal = new byte[SIZE.GOAL + 1]; byte[] l_goal = new byte[4];

            //string str;


            byte retVal;
            lsvData.BeginUpdate();
            try
            {
                if (cbbTarget.SelectedIndex == 0)
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("tUser a, tEmploye b", 8, strQuery,
                                "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                                "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name), l_name,
                                "a.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, Common.GetLength(d_unique), l_unique,
                        //"a.C_Password", UDBClient.DefColType.COL_VCHAR, d_authPwd, Common.GetLength(d_authPwd), l_authPwd,
                        //"a.C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_logonPwd, Common.GetLength(d_logonPwd), l_logonPwd,
                        //"a.L_AccessType", UDBClient.DefColType.COL_LONG, d_authtype, d_authtype.Length, l_authtype,
                        //"a.L_Identify", UDBClient.DefColType.COL_LONG, d_identify, Common.GetLength(d_identify), l_identify,
                                "a.C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_access, Common.GetLength(d_access), l_access,
                                "b.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, Common.GetLength(d_office), l_office,
                        //"b.C_Post", UDBClient.DefColType.COL_VCHAR, d_post, Common.GetLength(d_post), l_post,
                        //"b.C_Staff", UDBClient.DefColType.COL_VCHAR, d_staff, Common.GetLength(d_staff), l_staff,
                        //"b.C_Authority", UDBClient.DefColType.COL_CHAR, d_authority, Common.GetLength(d_authority), l_authority,
                        "b.C_Work", UDBClient.DefColType.COL_CHAR, d_work, Common.GetLength(d_work), l_work,
                        "b.C_Meal", UDBClient.DefColType.COL_CHAR, d_meal, Common.GetLength(d_meal), l_meal,
                        //"b.C_Money", UDBClient.DefColType.COL_CHAR, d_money, Common.GetLength(d_money), l_money,
                                "a.L_ExceptPassback", UDBClient.DefColType.COL_LONG, d_exceptpassback, d_exceptpassback.Length, l_exceptpassback);
                }
                else
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("tUser a, tVisitor b", 6, strQuery,
                                "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, Common.GetLength(d_id), l_id,
                                "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name), l_name,
                                "a.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, Common.GetLength(d_unique), l_unique,
                        //"a.C_Password", UDBClient.DefColType.COL_VCHAR, d_authPwd, Common.GetLength(d_authPwd), l_authPwd,
                        //"a.C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_logonPwd, Common.GetLength(d_logonPwd), l_logonPwd,
                        //"a.L_AccessType", UDBClient.DefColType.COL_LONG, d_authtype, Common.GetLength(d_authtype), l_authtype,
                        //"a.L_Identify", UDBClient.DefColType.COL_LONG, d_identify, Common.GetLength(d_identify), l_identify,
                                "a.C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_access, Common.GetLength(d_access), l_access,
                                "b.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, Common.GetLength(d_office), l_office,
                        //"b.C_Post", UDBClient.DefColType.COL_VCHAR, d_post, Common.GetLength(d_post), l_post,
                        //"b.C_Target", UDBClient.DefColType.COL_VCHAR, d_target, Common.GetLength(d_target), l_target,
                        //"b.C_Goal", UDBClient.DefColType.COL_VCHAR, d_goal, Common.GetLength(d_goal), l_goal,
                        //"b.C_Company", UDBClient.DefColType.COL_VCHAR, d_company, Common.GetLength(d_company), l_company,
                                "b.C_Info", UDBClient.DefColType.COL_VCHAR, d_info, Common.GetLength(d_info), l_info);
                }
                int nItem = 0;
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        string strID = BitConverter.ToInt32(d_id, 0).ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                        string strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                        string strUnique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                        string strBranch = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0))));
                        //string strDept = Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(Common.GetString(d_post, 0, BitConverter.ToInt32(l_post, 0))));
                        //string strStaff = Common.GetCodeNameString(SystemConfig.StaffInfo.GetCodeName(Common.GetString(d_staff, 0, BitConverter.ToInt32(l_staff, 0))));
                        //string strAuthority = Common.GetCodeNameString(SystemConfig.AuthorityInfo.GetCodeName(Common.GetString(d_authority, 0, BitConverter.ToInt32(l_authority, 0))));
                        string strAccess = Common.GetCodeNameString(SystemConfig.AccessInfo.GetCodeName(Common.GetString(d_access, 0, BitConverter.ToInt32(l_access, 0))));
                        //string strExceptionPassback = BitConverter.ToInt32(d_exceptpassback, 0) == 0 ? "N" : "Y";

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

                        // 근태 코드                    
                        string strCode = Common.GetString(d_work, 0, BitConverter.ToInt32(l_work, 0));
                        CodeName cn = SystemConfig.WorkTypeInfo.GetCodeName(strCode);
                        string strWorkType = "****";
                        if (cn == null)
                            strWorkType = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                        else
                            strWorkType = Common.GetCodeNameString(cn);
                        // 식수 코드
                        strCode = Common.GetString(d_meal, 0, BitConverter.ToInt32(l_meal, 0));
                        MealType mt = SystemConfig.MealTypeInfo.GetMealType(strCode);
                        string strMeal = "";
                        if (mt == null)
                            strMeal = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                        else
                            strMeal = string.Format("{0} : {1}", mt.Code, mt.Name);
                        //// 시급 코드
                        //strCode = Common.GetString(d_money, 0, BitConverter.ToInt32(l_money, 0));
                        //cn = SystemConfig.WorkMoneyInfo.GetCodeName(strCode);
                        //string strMoney = "";
                        //if (string.IsNullOrEmpty(strMoney) || SystemConfig.WorkMoneyInfo == null)
                        //    strMoney = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                        //else
                        //    strMoney = Common.GetCodeNameString(cn);
                        ////                   
                        //string str1toN = "";
                        //if (BitConverter.ToInt32(d_identify, 0) == 0)
                        //    str1toN = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE1);
                        //else
                        //    str1toN = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0);
                        //// 
                        //string strAuthPwd = Common.GetString(d_authPwd, 0, BitConverter.ToInt32(l_authPwd, 0));
                        //// 
                        //string strLogonPwd = Common.GetString(d_logonPwd, 0, BitConverter.ToInt32(l_logonPwd, 0));
                        ////
                        //string strCompany = Common.GetString(d_company, 0, BitConverter.ToInt32(l_company, 0));
                        //string strInfo = Common.GetString(d_info, 0, BitConverter.ToInt32(l_info, 0));
                        //string strTarget = Common.GetString(d_target, 0, BitConverter.ToInt32(l_target, 0));
                        //string strGoal = Common.GetString(d_goal, 0, BitConverter.ToInt32(l_goal, 0));

                        if (cbbTarget.SelectedIndex == 0)
                        {
                            ListViewItem lvi = new ListViewItem();
                            lvi.SubItems.Add(strID);
                            lvi.SubItems.Add(strName);
                            lvi.SubItems.Add(strUnique);
                            lvi.SubItems.Add(strBranch);
                            //lvi.SubItems.Add(strDept);
                            //lvi.SubItems.Add(strStaff);
                            //lvi.SubItems.Add(strAuthority);
                            lvi.SubItems.Add(strAccess);
                            lvi.SubItems.Add(strWorkType);
                            lvi.SubItems.Add(strMeal);

                            lvi.SubItems.Add("");
                            lsvData.Items.Add(lvi);

                        }
                        else
                        {
                            ListViewItem lvi = new ListViewItem();
                            lvi.SubItems.Add(strID);
                            lvi.SubItems.Add(strName);
                            lvi.SubItems.Add(strUnique);
                            lvi.SubItems.Add(strBranch);
                            lvi.SubItems.Add(strAccess);
                            lvi.SubItems.Add(strWorkType);
                            lvi.SubItems.Add(strMeal);
                            lvi.SubItems.Add("");
                            lsvData.Items.Add(lvi);

                        }
                        nItem++;
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[R:tUser,tEmploye] Fail to get Employe List.!!!");
                }
            }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();

                lsvData.EndUpdate();

                WaitDialog.Close();
                lblStatus.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDF_RESULT_SEARCH).Replace("%d", ""), lsvData.Items.Count);
            }
        }

        private void MakeSearchCondition_User(ref string strQuery)
        {

            string strFilter = "";
            string str = "";

            if (cbbBranch.SelectedIndex > 0 && SystemConfig.LogonInfo.auth.mgrScope == 2) // 사업장
            {
                if (strQuery == "")
                    strQuery += " where";
                else
                    strQuery += " and";
                str = cbbBranch.Text;
                strFilter = string.Format(" b.C_Office = '{0}'", str.Remove(Common.GetCodeSize(str), str.Length - Common.GetCodeSize(str)));
                strQuery += strFilter;
            }
            if (cbbDept.SelectedIndex > 0) // 부서
            {
                if (strQuery == "")
                    strQuery += " where";
                else
                    strQuery += " and";

                str = cbbDept.Text;
                strFilter = string.Format(" b.C_Post = '{0}'", str.Remove(Common.GetCodeSize(str), str.Length - Common.GetCodeSize(str)));
                strQuery += strFilter;
            }
            if (cbbPosition.SelectedIndex > 0) // 직위
            {
                if (strQuery == "")
                    strQuery += " where";
                else
                    strQuery += " and";

                str = cbbPosition.Text;
                strFilter = string.Format(" b.C_Staff = '{0}'", str.Remove(Common.GetCodeSize(str), str.Length - Common.GetCodeSize(str)));
                strQuery += strFilter;
            }
        }

        private void MakeSearchCondition_Visitor(ref string strQuery)
        {
            string strFilter = "";
            string str;

            if (cbbBranch.SelectedIndex > 0 && SystemConfig.LogonInfo.auth.mgrScope == 2) // 사업장
            {
                if (strQuery == "") strQuery += " where";
                else strQuery += " and";
                str = cbbBranch.Text;
                strFilter = string.Format(" b.C_Office = '{0}'", str.Remove(Common.GetCodeSize(str), str.Length - Common.GetCodeSize(str)));
                strQuery += strFilter;
            }
            if (cbbDept.SelectedIndex > 0) // 부서
            {

                if (strQuery == "") strQuery += " where";
                else strQuery += " and";
                str = cbbDept.Text;
                strFilter = string.Format(" b.C_Post = '{0}'", str.Remove(Common.GetCodeSize(str), str.Length - Common.GetCodeSize(str)));
                strQuery += strFilter;
            }
        }

        private void cbbTarget_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbbFunction.Items.Clear();
            if (cbbTarget.SelectedIndex == 1)
            {
                lblDept.Enabled = false;
                cbbDept.Enabled = false;
                lblPosition.Enabled = false;
                cbbPosition.Enabled = false;

                cbbFunction.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP));
                cbbFunction.SelectedIndex = 0;
            }
            else
            {
                lblDept.Enabled = true;
                cbbDept.Enabled = true;
                lblPosition.Enabled = true;
                cbbPosition.Enabled = true;

                cbbFunction.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP));
                cbbFunction.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WORKCODE));
                cbbFunction.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CODE_MEAL));
                cbbFunction.SelectedIndex = 0;
            }
        }

        private void cbbFunction_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbbSetValue.Items.Clear();
            if (cbbFunction.SelectedIndex == 1)
            {
                if (SystemConfig.WorkTypeInfo == null)
                {
                    cbbSetValue.Items.Add(string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE)));
                }
                else
                    foreach (CodeName wt in SystemConfig.WorkTypeInfo.GetCodeNames())
                    {
                        cbbSetValue.Items.Add(string.Format("{0} : {1}", wt.Code, wt.Name));
                    }

            }
            else if (cbbFunction.SelectedIndex == 2)
            {
                if (SystemConfig.MealTypeInfo == null)
                {
                    cbbSetValue.Items.Add(string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE)));
                }
                else
                    foreach (MealType mt in SystemConfig.MealTypeInfo.GetMealTypes())
                    {
                        cbbSetValue.Items.Add(string.Format("{0} : {1}", mt.Code, mt.Name));
                    }
            }
            else
            {
                foreach (CodeName cn in SystemConfig.AccessInfo.GetCodeNames())
                {
                    cbbSetValue.Items.Add(Common.GetCodeNameString(cn));
                }
            }

            cbbSetValue.SelectedIndex = 0;
        }

        private bool UpdateAccessGroup(string uid, string accCode)
        {
            string strQuery = string.Format(" Where L_ID = {0}", uid);

            byte retVal = SocketManager.UDBClient.dbRecordUpdate("tUser", 1, strQuery,
                              "C_AccessGroup", UDBClient.DefColType.COL_CHAR, accCode, Common.GetLength(accCode));
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                return false;

            User usr = SystemConfig.UserInfo.GetUser(Convert.ToInt32(uid));
            usr.AccessGroup = accCode;
            SystemConfig.UserInfo.Update(usr);

            if (onUpdate != null)
                onUpdate(cbbTarget.SelectedIndex == 0 ? JOB.CLASS_EMPLOYE : JOB.CLASS_VISITOR, JOB.CLASS_ACCESS, accCode, uid);
            return true;
        }

        private bool UpdateWork(string uid, string sCode)
        {
            byte retVal;
            string strQuery = string.Format(" Where  L_UID = {0}", uid);
            if (cbbTarget.SelectedIndex == 0)
            {
                retVal = SocketManager.UDBClient.dbRecordUpdate("tEmploye", 1, strQuery,
                              "C_Work", UDBClient.DefColType.COL_CHAR, sCode, Common.GetLength(sCode));
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    return false;
            }


            Employee emp = SystemConfig.EmployeeInfo.GetEmployee(Convert.ToInt32(uid));
            emp.Work = sCode;
            SystemConfig.EmployeeInfo.Update(emp);

            if (onUpdate != null)
                onUpdate(cbbTarget.SelectedIndex == 0 ? JOB.CLASS_EMPLOYE : JOB.CLASS_VISITOR, JOB.CLASS_WORK, sCode, uid);
            return true;
        }

        private bool UpdateMeal(string uid, string sCode)
        {
            byte retVal = 0;
            string strQuery = string.Format(" Where  L_UID = {0}", uid);
            if (cbbTarget.SelectedIndex == 0)
            {
                retVal = SocketManager.UDBClient.dbRecordUpdate("tEmploye", 1, strQuery,
                              "C_Meal", UDBClient.DefColType.COL_CHAR, sCode, Common.GetLength(sCode));
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    return false;
            }

            Employee emp = SystemConfig.EmployeeInfo.GetEmployee(Convert.ToInt32(uid));
            emp.Meal = sCode;
            SystemConfig.EmployeeInfo.Update(emp);

            if (onUpdate != null)
                onUpdate(cbbTarget.SelectedIndex == 0 ? JOB.CLASS_EMPLOYE : JOB.CLASS_VISITOR, JOB.CLASS_MEAL, sCode, uid);
            return true;
        }

        private void ProcBatchWork(string value)
        {
            try
            {

                DBFunction dbFunc = new DBFunction();
                //SocketFunction sockFunc = new SocketFunction();

                //string strValue = Common.GetCode(cbbSetValue.Text);
                this.SafeInvoke(s =>
                {
                    int nTotalCount = lsvData.Items.Count;
                    int nCheckedCount = 0;
                    nCheckedCount = lsvData.CheckedItems.Count;
                    int nCount = 0;
                    for (int i = 0; i < nTotalCount; i++)
                    {
                        if (!lsvData.Items[i].Checked) continue;

                        bool retVal = false;
                        string strID = lsvData.Items[i].SubItems[1].Text;
                        string strBranch = lsvData.Items[i].SubItems[4].Text;

                        if (cbbFunction.SelectedIndex == 1)
                            retVal = UpdateWork(strID, value);
                        else if (cbbFunction.SelectedIndex == 2)
                            retVal = UpdateMeal(strID, value);
                        else
                            retVal = UpdateAccessGroup(strID, value);

                        //if (SocketManager.UDBClient.dbType == (int)unis.socket.client.UDBClient.DefDB.DB_ACCESS) Thread.Sleep(500); //Thread.Sleep(500); // 자료 Commit 시간 확보
                        //else Thread.Sleep(100);

                        if (retVal)
                        {
                            BroadcastObj item = new BroadcastObj();
                            item.Date = DateTime.Now;
                            item.type = JOB.PROC_MODIFY;
                            item.ID = int.Parse(strID);

                            if (cbbTarget.SelectedIndex == 0)
                            {
                                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, strID.PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                                //int nId = Convert.ToInt32(strID);
                                item.Class = JOB.CLASS_EMPLOYE;
                                //sockFunc.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, nId, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                            }
                            else
                            {
                                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, JOB.CLASS_VISITOR, JOB.PROC_MODIFY, strID.PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                                //int nId = Convert.ToInt32(strID);
                                item.Class = JOB.CLASS_VISITOR;
                                //sockFunc.BroadcastClientModify(JOB.CLASS_VISITOR, JOB.PROC_MODIFY, nId, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                            }

                            if (cbbFunction.SelectedIndex == 0) // 출입그룹
                            {
                                lsvData.Items[i].SubItems[5].Text = value;

                                if (cbbTarget.SelectedIndex == 0) // 사원일 경우만 단말기 자동 동기화
                                {
                                    //dbFunc.InsertAutoDownList(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, int.Parse(strID), Common.GetCode(value), Common.GetCode(strBranch));
                                    InsertAutoDownObj aditem = new InsertAutoDownObj();
                                    aditem.Class = JOB.CLASS_EMPLOYE;
                                    aditem.Proc = JOB.PROC_MODIFY;
                                    aditem.ID = int.Parse(strID);
                                    aditem.value = Common.GetCode(value);
                                    aditem.Branch = Common.GetCode(strBranch);
                                    item.AutodownObj = aditem;

                                }
                            }
                            else if (cbbFunction.SelectedIndex == 1) // 근태 코드
                                lsvData.Items[i].SubItems[6].Text = value;
                            else if (cbbFunction.SelectedIndex == 2) // 식수 코드
                                lsvData.Items[i].SubItems[7].Text = value;

                            m_broadcastQueue.Enqueue(item);

                            lsvData.Items[i].Checked = false;
                            lsvData.Items[i].SubItems[8].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);

                        }
                        else
                            lsvData.Items[i].SubItems[8].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);

                        if (i % 50 == 0)
                            Application.DoEvents();

                        lsvData.Items[i].EnsureVisible();

                        nCount++;
                    }
                });

            }
            catch (Exception ex)
            {

            }
        }

        private void BroadcastWorkProc()
        {
            DBFunction dbFunc = new DBFunction();
            SocketFunction sockFunc = new SocketFunction();

            while (true)
            {
                lock (_broadcastSyncLock)
                {
                    if (m_broadcastQueue.Count > 0)
                    {

                        BroadcastObj item = (BroadcastObj)m_broadcastQueue.Peek();
                        TimeSpan ts = DateTime.Now - item.Date;
                        if (ts.Seconds > 1)
                        {
                            m_broadcastQueue.Dequeue();
                            sockFunc.BroadcastClientModify(item.Class, item.type, item.ID, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                            if (item.AutodownObj != null)
                            {
                                InsertAutoDownObj aditem = (InsertAutoDownObj)item.AutodownObj;
                                aditem.Date = DateTime.Now;
                                m_insertAutoDownQueue.Enqueue(aditem);
                                Thread.Sleep(10);
                            }
                        }
                    }
                    else
                    {
                        Thread.Sleep(1000);
                    }
                }
            }

        }

        private void InsertAutoDownWorkProc()
        {

            DBFunction dbFunc = new DBFunction();

            while (true)
            {
                lock (_insertAutodownSyncLock)
                {
                    if (m_insertAutoDownQueue.Count > 0)
                    {
                        InsertAutoDownObj item = (InsertAutoDownObj)m_insertAutoDownQueue.Peek();
                        TimeSpan ts = DateTime.Now - item.Date;
                        if (ts.Seconds > 1)
                        {
                            m_insertAutoDownQueue.Dequeue();
                            dbFunc.InsertAutoDownList(udbClient, item.Class, item.Proc, item.ID, item.value, item.Branch);
                        }
                    }
                    else
                    {
                        Thread.Sleep(1000);
                    }
                }
            }

        }

        private void SetUserBatchFm_Move(object sender, EventArgs e)
        {
            Global.ParentDlgPoint = PointToScreen(this.Location);
        }

        private void SetUserBatchFm_Resize(object sender, EventArgs e)
        {
            Global.ParentDlgSize = this.Size;
        }

        private void SetUserBatchFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (m_broadcastQueue != null)
                m_broadcastQueue.Clear();
            if (m_broadcastThread != null)
                m_broadcastThread.Abort();

            if (m_insertAutoDownQueue != null)
                m_insertAutoDownQueue.Clear();
            if (m_insertAutoDownThread != null)
                m_insertAutoDownThread.Abort();

            if (udbClient != null)
            {
                udbClient.dbDisconnect();
                udbClient.svrDisconnect();
            }
        }



    }

    public class BroadcastObj
    {
        public DateTime Date;
        public JOB Class;
        public JOB type;
        public int ID;
        public InsertAutoDownObj AutodownObj;
    }

    public class InsertAutoDownObj
    {
        public DateTime Date;
        public JOB Class;
        public JOB Proc;
        public int ID;
        public string value;
        public string Branch;
    }
}
*/

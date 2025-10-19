/*
 * List<ListViewItem> array=new List<ListViewItem>;
...
  array.Add(item)
....
 listView1.Items.AddRange(array.toArray());
*/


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
using System.Collections;
using unis.socket;
using unis.socket.client;
using unis.common.file_IO;
using System.IO;

namespace unis.presentation.view.menu
{
    public partial class SearchUserDataFm : BasicStyle3Fm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        public delegate void UpdateDelegate(JOB clss, JOB type, int uid);
        public event UpdateDelegate onUpdate;


        ArrayList m_strColArray;
        //ArrayList m_strAuthArray;

        enum TNU : int
        {
            CHECK = 0,
            USERID,
            NAME,
            UNIQUEID,
            BRANCH,
            DEPARTMENT,
            TITLE,
            AUTHORITY,
            ACCESSGROUP,
            CODE_TA,
            CODE_MEAL,
            CODE_PAYROLL,
            AUTH_TYPE,
            EXCEPTPASSBACK,
            IDENTIFY,
            AUTH_PWD,
            AUTH_CARD,
            AUTH_FPDATA,
            LOGON_PWD,
            FACE_IDENTIFY,
            AUTH_FACE,
        }

        enum TNV : int
        {
            CHECK = 0,
            USERID,
            NAME,
            SOCIALID,
            ACCESSGROUP,
            VISITOR_COMPANY,
            VISITOR_INFO,
            VISIT_BRANCH,
            VISIT_DEPARTMENT,
            VISIT_PERSON,
            VISIT_PURPOSE,
            AUTH_TYPE,
            IDENTIFY,
            AUTH_PWD,
            AUTH_CARD,
            AUTH_FPDATA,
            LOGON_PWD,
            //BLACKLIST,
        }

        public SearchUserDataFm()
        {
            InitializeComponent();

            //InitControlText();
        }

        private void SearchDataFm_Load(object sender, EventArgs e)
        {
            if (!SystemConfig.LogonInfo.auth.outEmploye)
            {
                btnSearch.Enabled = false;
                btnSaveFile.Enabled = false;
                btnExportToUSB.Enabled = false;
                btnSendTerminal.Enabled = false;

            }
            if (!SystemConfig.LogonInfo.auth.modEmploye)
                btnDelete.Enabled = false;

            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_USER));
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR));

            // 사용자 정보 코드
            InitializeCbDetail();

            cbbTarget.SelectedIndex = 0;

            cbAndor.Items.Add("OR");
            cbAndor.Items.Add("AND");
            cbAndor.SelectedIndex = 0;

            chkAllSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL);
            chkFP.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINGERPRINT);
            chkFpCard.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE2);
            chkPW.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PASSWORD);
            chkCard.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE3);
            chkFace.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FACE);
            chkMobileKey.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILEKEY);

            chkAllSearch.Checked = true;

            lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_SEARCH_CONDITION);

        }

        public override void InitControlText()
        {
            base.InitControlText();
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DATA_QUERY);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_DATA_QUERY);

            lblTarget.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETTING_CONDITION);
            lblDetail.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DETAIL_CONDITION);
            lblCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);

            lblCombination.Text = MultiLanguage.GetText(MultiLanUnique.TDC_COMBINATION);

            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SEARCH);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnSaveFile.Text = MultiLanguage.GetText(MultiLanUnique.TDM_FILESAVE);
            btnSendTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SEND_TO_TERMINAL);
            btnExportToUSB.Text = MultiLanguage.GetText(MultiLanUnique.TDM_COPYTO_USB);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            //GetDlgItem(IDC_BT_PRINT)->MultiLanguage.GetText(MultiLanUnique.TDM_PRINT);
            //GetDlgItem(IDC_BT_PAPER)->MultiLanguage.GetText(MultiLanUnique.TDM_PAPER));
            //GetDlgItem(IDC_BT_RESET_COLUMN)->MultiLanguage.GetText(MultiLanUnique.TDM_RESET_COLUMN);
            //GetDlgItem(IDC_BT_SEND)->MultiLanguage.GetText(MultiLanUnique.TDM_SEND_TO_TERMINAL);
        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;

        }

        private void InitializeCbDetail()
        {
            cbbDetail.Items.Clear();
            switch (cbbTarget.SelectedIndex)
            {
                case 0: // 사용자
                    cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                    cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH));
                    cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT));

                    cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP));
                    cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTHORITY));
                    cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CODE_TA));
                    cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CODE_MEAL));
                    cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CODE_PAYROLL));
                    break;
                case 1: // 방문자
                    cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                    cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_BRANCH));
                    cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_DEPARTMENT));
                    cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP));
                    break;
            }
            if (cbbDetail.Items.Count > 0)
                cbbDetail.SelectedIndex = 0;
        }

        private void cbbTarget_SelectedIndexChanged(object sender, EventArgs e)
        {
            lsvData.Items.Clear();
            lsvData.Columns.Clear();

            if (m_strColArray == null)
                m_strColArray = new ArrayList();
            m_strColArray.Clear();
            m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ID));
            m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NAME));

            switch (cbbTarget.SelectedIndex)
            {
                case 0: // User	
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TITLE));

                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTHORITY));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CODE_TA));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CODE_MEAL));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CODE_PAYROLL));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_TYPE));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT_PASSBACK));
                    if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
                    {
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0)); // 1:N
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDC_AUTH_PWD));
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDC_CARD));
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDC_FP));
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDC_LOGON_PWD));
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE5));
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FACE_INFO));
                    }
                    break;
                case 1: // Visitor
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SOCIALID));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR_COMPANY));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR_INFO));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_BRANCH));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_DEPARTMENT));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_PERSON));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_PURPOSE));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_TYPE));
                    if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
                    {
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0)); // 1:N
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDC_AUTH_PWD));
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDC_CARD));
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDC_FP));
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDC_LOGON_PWD));
                    }
                    break;
            }

            lsvData.Columns.Insert(0, MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL), 33, HorizontalAlignment.Center); // Check Column
            for (int i = 0; i < m_strColArray.Count; i++)
            {
                lsvData.Columns.Insert(i + 1, (string)m_strColArray[i], 80, HorizontalAlignment.Center); // Check Column
            }

            if (cbbDetail.Items.Count > 0) cbbDetail.SelectedIndex = 0;
            if (cbbCode.Items.Count > 0) cbbCode.SelectedIndex = 0;

            switch (cbbTarget.SelectedIndex)
            {
                case 0: // 사용자 조회
                    InitializeCbDetail();
                    if (SystemConfig.LogonInfo.auth.outEmploye)
                    {
                        btnSendTerminal.Enabled = true;
                        btnExportToUSB.Enabled = true;
                    }
                    break;
                case 1: // 방문자 조회
                    InitializeCbDetail();
                    btnSendTerminal.Enabled = false;
                    btnExportToUSB.Enabled = false;
                    break;
                case 2: // 단말기별 출입 가능자 조회
                    cbbCode.Enabled = false;
                    btnExportToUSB.Enabled = false;
                    break;
            }
        }

        private void cbbDetail_SelectedIndexChanged(object sender, EventArgs e)
        {
            InitializeCbCode();
        }

        private void InitializeCbCode()
        {
            cbbCode.Enabled = true;

            string strBranch, strDepartment;
            if (SystemConfig.LogonInfo.auth.mgrScope == 2) // 전체
            {
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
            {
                strBranch = string.Format("where C_Code = '{0}'", SystemConfig.LogonInfo.cOffice);
            }
            else // 부서
            {
                strDepartment = string.Format("where C_Code = '{0}'", SystemConfig.LogonInfo.cPost);
            }

            cbbCode.Items.Clear();
            switch (cbbDetail.SelectedIndex)
            {
                case 0: // Search All             
                    cbbCode.Enabled = false;
                    break;
                case 1:
                    foreach (CodeName cn in SystemConfig.BranchInfo.GetCodeNames())
                    {
                        string str = string.Format("{0} : {1}", cn.Code, cn.Name);
                        cbbCode.Items.Add(str);
                    }
                    break;
                case 2:
                    foreach (CodeName cn in SystemConfig.DepartmentInfo.GetCodeNames())
                    {
                        string str = string.Format("{0} : {1}", cn.Code, cn.Name);
                        cbbCode.Items.Add(str);
                    }
                    break;
                case 3:
                    foreach (CodeName cn in SystemConfig.AccessInfo.GetCodeNames())
                    {
                        string str = string.Format("{0} : {1}", cn.Code, cn.Name);
                        cbbCode.Items.Add(str);
                    }
                    break;
                case 4:
                    foreach (CodeName cn in SystemConfig.AuthorityInfo.GetCodeNames())
                    {
                        string str = string.Format("{0} : {1}", cn.Code, cn.Name);
                        cbbCode.Items.Add(str);
                    }
                    break;
                case 5:
                    foreach (CodeName cn in SystemConfig.WorkTypeInfo.GetCodeNames())
                    {
                        string str = string.Format("{0} : {1}", cn.Code, cn.Name);
                        cbbCode.Items.Add(str);
                    }
                    break;
                case 6:
                    foreach (MealType cn in SystemConfig.MealTypeInfo.GetMealTypes())
                    {
                        string str = string.Format("{0} : {1}", cn.Code, cn.Name);
                        cbbCode.Items.Add(str);
                    }
                    break;
                case 7:
                    foreach (CodeName cn in SystemConfig.WorkMoneyInfo.GetCodeNames())
                    {
                        string str = string.Format("{0} : {1}", cn.Code, cn.Name);
                        cbbCode.Items.Add(str);
                    }
                    break;
            }

            if (cbbCode.Items.Count > 0)
                cbbCode.SelectedIndex = 0;
        }

        private void MakeSearchCondition_User(ref string strQuery)
        {

            string strFilter = "";
            string str = "";

            if (cbbDetail.SelectedIndex == 0) // Search All
            {
            }
            else if (cbbDetail.SelectedIndex == 1 && SystemConfig.LogonInfo.auth.mgrScope == 2) // 사업장
            {
                if (strQuery == "")
                    strQuery += " where";
                else
                    strQuery += " and";
                str = cbbCode.Text;
                strFilter = string.Format(" b.C_Office = '{0}'", str.Remove(Common.GetCodeSize(str), str.Length - Common.GetCodeSize(str)));
                strQuery += strFilter;
            }
            else if (cbbDetail.SelectedIndex == 2) // 부서
            {

                if (strQuery == "") strQuery += " where";
                else strQuery += " and";
                str = cbbCode.Text;
                strFilter = string.Format(" b.C_Post = '{0}'", str.Remove(Common.GetCodeSize(str), str.Length - Common.GetCodeSize(str)));
                strQuery += strFilter;
            }
            else if (cbbDetail.SelectedIndex == 3) // 출입그룹
            {
                if (strQuery == "") strQuery += " where";
                else strQuery += " and";
                str = cbbCode.Text;
                strFilter = string.Format(" a.C_AccessGroup = '{0}'", str.Remove(Common.GetCodeSize(str), str.Length - Common.GetCodeSize(str)));
                strQuery += strFilter;
            }
            else if (cbbDetail.SelectedIndex == 4) // 관리권한
            {
                if (strQuery == "") strQuery += " where";
                else strQuery += " and";
                str = cbbCode.Text;
                strFilter = string.Format(" b.C_Authority = '{0}'", str.Remove(Common.GetCodeSize(str), str.Length - Common.GetCodeSize(str)));
                strQuery += strFilter;
            }
            else if (cbbDetail.SelectedIndex == 5) // 근태코드
            {
                if (strQuery == "") strQuery += " where";
                else strQuery += " and";
                str = cbbCode.Text;
                strFilter = string.Format(" b.C_Work = '{0}'", str.Remove(Common.GetCodeSize(str), str.Length - Common.GetCodeSize(str)));
                strQuery += strFilter;
            }
            else if (cbbDetail.SelectedIndex == 6) // 식수코드
            {
                if (strQuery == "") strQuery += " where";
                else strQuery += " and";
                str = cbbCode.Text;
                strFilter = string.Format(" b.C_Meal = '{0}'", str.Remove(Common.GetCodeSize(str), str.Length - Common.GetCodeSize(str)));
                strQuery += strFilter;
            }
            else if (cbbDetail.SelectedIndex == 7) // 
            {
                if (strQuery == "") strQuery += " where";
                else strQuery += " and";
                str = cbbCode.Text;
                strFilter = string.Format(" b.C_Money = '{0}'", str.Remove(Common.GetCodeSize(str), str.Length - Common.GetCodeSize(str)));
                strQuery += strFilter;
            }


            if (chkAllSearch.Checked == false)
            {
                USER_PROPERTY up = new USER_PROPERTY();
                USER_PROPERTY_EX up_ex = new USER_PROPERTY_EX();

                up.finger = chkFP.Checked;
                up.fpcard = chkFpCard.Checked;
                up.password = chkPW.Checked;
                up.card = chkCard.Checked;
                if (cbAndor.SelectedIndex == 1)
                    up.operation = true;
                else if (cbAndor.SelectedIndex == 0)
                    up.operation = false;
                up_ex.face = chkFace.Checked;
                up_ex.mobilekey = chkMobileKey.Checked;

                int nAuthValue = GetAuthValue(up, up_ex);

                if (strQuery == "")
                    strQuery += " where";
                else
                    strQuery += " and";
                strFilter = string.Format(" (a.L_AuthValue = {0} or a.L_AuthValue = {1} or a.L_AuthValue = {2} or a.L_AuthValue = {3})", nAuthValue, nAuthValue + 128, nAuthValue + 64, nAuthValue + 128 + 64);
                strQuery += strFilter;
            }
        }

        private void MakeSearchCondition_Visitor(ref string strQuery)
        {
            string strFilter = "";
            string str;

            if (cbbDetail.SelectedIndex == 0) // Search All
            {
            }
            else if (cbbDetail.SelectedIndex == 1 && SystemConfig.LogonInfo.auth.mgrScope == 2) // 사업장
            {
                if (strQuery == "") strQuery += " where";
                else strQuery += " and";
                str = cbbCode.Text;
                strFilter = string.Format(" b.C_Office = '{0}'", str.Remove(Common.GetCodeSize(str), str.Length - Common.GetCodeSize(str)));
                strQuery += strFilter;
            }
            else if (cbbDetail.SelectedIndex == 2) // 부서
            {

                if (strQuery == "") strQuery += " where";
                else strQuery += " and";
                str = cbbCode.Text;
                strFilter = string.Format(" b.C_Post = '{0}'", str.Remove(Common.GetCodeSize(str), str.Length - Common.GetCodeSize(str)));
                strQuery += strFilter;
            }
            else if (cbbDetail.SelectedIndex == 3) // 출입그룹
            {
                if (strQuery == "") strQuery += " where";
                else strQuery += " and";
                str = cbbCode.Text;
                strFilter = string.Format(" a.C_AccessGroup = '{0}'", str.Remove(Common.GetCodeSize(str), str.Length - Common.GetCodeSize(str)));
                strQuery += strFilter;
            }


            if (chkAllSearch.Checked == false)
            {
                USER_PROPERTY up = new USER_PROPERTY();
                USER_PROPERTY_EX up_ex = new USER_PROPERTY_EX();

                up.finger = chkFP.Checked;
                up.fpcard = chkFpCard.Checked;
                up.password = chkPW.Checked;
                up.card = chkCard.Checked;
                if (cbAndor.SelectedIndex == 1)
                    up.operation = true;
                else if (cbAndor.SelectedIndex == 0)
                    up.operation = false;

                int nAuthValue = GetAuthValue(up, up_ex);

                if (strQuery == "")
                    strQuery += " where";
                else
                    strQuery += " and";
                strFilter = string.Format(" (a.L_AuthValue = {0} or a.L_AuthValue = {1} or a.L_AuthValue = {2} or a.L_AuthValue = {3})", nAuthValue, nAuthValue + 128, nAuthValue + 64, nAuthValue + 128 + 64);
                strQuery += strFilter;
            }


            //// 인증 Type
            //if (cbbAuthType.SelectedIndex > 0)
            //{
            //    if (strQuery == "") strQuery += " where";
            //    else strQuery += " and";
            //    str = cbbCode.Text;
            //    strFilter = string.Format(" a.L_AccessType = {0}", cbbAuthType.SelectedIndex - 1);
            //    strQuery += strFilter;
            //}

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // 기본 정보 DB에서 모조리 읽어서 올리자(지문, 사진은 AceAccess에서 별도처리)
            if (!SystemConfig.LogonInfo.auth.outEmploye)
                return; // 출력 권한자만 볼수있음

            if (SystemConfig.CurrentStatus == CurrentProgressStatus.LoadUserInfo)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_LOADUSERINFO), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            WaitDialog.Show();

            //System.Diagnostics.Stopwatch stopWatch = new System.Diagnostics.Stopwatch();
            //stopWatch.Start();

            try
            {
                //SearchFromMDB();
                //SearchFromUDB();
                SearchFromMemory();
                //SearchFromMemDB();
            }
            catch (Exception ex)
            {

            }
            //stopWatch.Stop();

            //MessageBox.Show(stopWatch.ElapsedMilliseconds.ToString());

            WaitDialog.Close();
            lblStatus.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDF_RESULT_SEARCH).Replace("%d", ""), lsvData.Items.Count);

        }

        private void SearchFromMDB()
        {

            string strQuery;
            //CString	strScope;
            strQuery = string.Format("where a.L_Type = {0} and a.L_ID = b.L_UID", cbbTarget.SelectedIndex);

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

            //if(m_hWait) return;
            //m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);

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

            int nItem = 0;

            List<User> usrList = SystemConfig.UserInfo.GetUsers(cbbTarget.SelectedIndex, 1);
            foreach (User item in usrList)
            {

                int nID = item.ID;
                string strID = nID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                User usr = SystemConfig.UserInfo.GetUser(nID);

                string strName = usr.Name;
                string strUnique = usr.Unique;
                string strBranch = "";
                string strDept = "";
                string strStaff = "";
                string strAuthority = "";
                string strAccess = "";
                string strExceptionPassback = "";
                //string strAuthValue = m_strAuthArray[BitConverter.ToInt32(d_authvalue, 0)].ToString();
                int nAuthValue = usr.AuthValue;
                string str1toN = "";
                if (usr.Identify == 0)
                    str1toN = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE1);
                else
                    str1toN = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0);
                // 
                string strAuthPwd = usr.Password;
                // 
                string strLogonPwd = "";
                if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                {
                    string strTemp;
                    byte[] logonPwdArr = Common.GetBytes(usr.RemotePW);
                    strTemp = usr.RemotePW;
                    common.crypto.Seed256.RMGRAPI_DecrytoString(logonPwdArr, strTemp);
                    strLogonPwd = Common.GetString(logonPwdArr);
                }
                else
                    strLogonPwd = usr.RemotePW;
                //
                string strCompany = "";
                string strInfo = "";
                string strTarget = "";
                string strGoal = "";
                string strWorkType = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE));
                string strMeal = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE));
                string strMoney = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE));

                Employee emp; Visitor vst;
                if (cbbTarget.SelectedIndex == 0)
                {
                    emp = SystemConfig.EmployeeInfo.GetEmployee(nID);
                    if (emp == null) break;

                    strBranch = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(emp.Office));
                    strDept = Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(emp.Post));
                    strStaff = Common.GetCodeNameString(SystemConfig.StaffInfo.GetCodeName(emp.Staff));
                    strAuthority = Common.GetCodeNameString(SystemConfig.AuthorityInfo.GetCodeName(emp.Authority));
                    strAccess = Common.GetCodeNameString(SystemConfig.AccessInfo.GetCodeName(usr.AccessGroup));
                    strExceptionPassback = usr.ExceptPassback == 0 ? "N" : "Y";

                    // 근태 코드                                                                    
                    strWorkType = Common.GetCodeNameString(SystemConfig.WorkTypeInfo.GetCodeName(emp.Work));
                    // 식수 코드                        
                    strMeal = Common.GetCodeNameString(SystemConfig.MealTypeInfo.GetMealType(emp.Meal));
                    // 시급 코드
                    strMoney = Common.GetCodeNameString(SystemConfig.WorkMoneyInfo.GetCodeName(emp.Money));
                    // 

                }
                else
                {
                    vst = SystemConfig.VisitorInfo.GetVisitor(nID);
                    if (vst == null) break;

                    strBranch = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(vst.Office));
                    strDept = Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(vst.Post));
                    strStaff = Common.GetCodeNameString(null);
                    strAuthority = Common.GetCodeNameString(null);
                    strAccess = Common.GetCodeNameString(SystemConfig.AccessInfo.GetCodeName(usr.AccessGroup));
                    strExceptionPassback = usr.ExceptPassback == 0 ? "N" : "Y";
                    strCompany = vst.Company;
                    strInfo = vst.Info;
                    strTarget = vst.Target;
                    strGoal = vst.Goal;
                }


                if (cbbTarget.SelectedIndex == 0)
                {
                    ListViewItem lvi = new ListViewItem();
                    lvi.SubItems.Add(strID);
                    lvi.SubItems.Add(strName);
                    lvi.SubItems.Add(strUnique);
                    lvi.SubItems.Add(strBranch);
                    lvi.SubItems.Add(strDept);
                    lvi.SubItems.Add(strStaff);
                    lvi.SubItems.Add(strAuthority);
                    lvi.SubItems.Add(strAccess);
                    lvi.SubItems.Add(strWorkType);
                    lvi.SubItems.Add(strMeal);
                    lvi.SubItems.Add(strMoney);
                    lvi.SubItems.Add(GetAuthTypeFromAuthValue(nAuthValue));
                    lvi.SubItems.Add(strExceptionPassback);
                    if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
                    {
                        lvi.SubItems.Add(str1toN);
                        lvi.SubItems.Add(strAuthPwd);
                        // 카드 정보
                        string strCards = "";
                        List<UserCard> usrCards = SystemConfig.UserCardInfo.GetUserCardList(nID);
                        foreach (UserCard usrCard in usrCards)
                        {
                            strCards += usrCard.CardNum;
                            strCards += ":";
                        }
                        lvi.SubItems.Add(strCards);
                        // 지문 정보
                        string strFP = "";
                        UserFinger usrFinger = SystemConfig.UserFingerInfo.GetUserFinger(nID);
                        if (usrFinger != null)
                            strFP = Common.GetString(usrFinger.TextFIR, 0, usrFinger.TextFirSize);
                        lvi.SubItems.Add(strFP);
                        lvi.SubItems.Add(strLogonPwd);
                        string str;
                        if (usr.FaceIdentify == 0)
                            str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE6);
                        else
                            str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE5);
                        lvi.SubItems.Add(str);
                        // 얼굴 정보
                        string strFace = "";
                        UserFace usrFace = SystemConfig.UserFaceInfo.GetUserFace(nID);
                        if (usrFace != null)
                            strFace = Convert.ToBase64String(usrFace.Face);
                        lvi.SubItems.Add(strFace);
                    }
                    lsvData.Items.Add(lvi);

                }
                else
                {
                    ListViewItem lvi = new ListViewItem();
                    lvi.SubItems.Add(strID);
                    lvi.SubItems.Add(strName);
                    lvi.SubItems.Add(strUnique);
                    lvi.SubItems.Add(strAccess);
                    lvi.SubItems.Add(strCompany);
                    lvi.SubItems.Add(strInfo);
                    lvi.SubItems.Add(strBranch);
                    lvi.SubItems.Add(strDept);
                    lvi.SubItems.Add(strTarget);
                    lvi.SubItems.Add(strGoal);
                    //lvi.SubItems.Add(strAuthValue);
                    lvi.SubItems.Add(GetAuthTypeFromAuthValue(nAuthValue));
                    if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
                    {
                        lvi.SubItems.Add(str1toN);
                        lvi.SubItems.Add(strAuthPwd);
                        string strCards = "";
                        List<UserCard> usrCards = SystemConfig.UserCardInfo.GetUserCardList(nID);
                        foreach (UserCard usrCard in usrCards)
                        {
                            strCards += usrCard.CardNum;
                            strCards += ":";
                        }
                        lvi.SubItems.Add(strCards);
                        // 지문 정보
                        string strFP = "";
                        UserFinger usrFinger = SystemConfig.UserFingerInfo.GetUserFinger(nID);
                        if (usrFinger != null)
                            strFP = Common.GetString(usrFinger.TextFIR, 0, usrFinger.TextFirSize);
                        lvi.SubItems.Add(strFP);
                        lvi.SubItems.Add(strLogonPwd);
                    }
                    lsvData.Items.Add(lvi);

                }
                nItem++;
                //lsvData.EnsureVisible(nItem);
                WaitDialog.Message = string.Format("{0} {1}/{2}", MultiLanguage.GetText(MultiLanUnique.TDS_PROCESSING), nItem, usrList.Count);

            }

            lsvData.EndUpdate();
        }

        private void SearchFromMemDB()
        {

            string strQuery;
            //CString	strScope;
            strQuery = string.Format("where a.L_Type = {0} and a.L_ID = b.L_UID", cbbTarget.SelectedIndex);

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

            //if(m_hWait) return;
            //m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);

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

            int nTotalCount = 0;
            if (cbbTarget.SelectedIndex == 0)
            {
                SocketManager.UDBClient.dbGetRecordCount("tUser a, tEmploye b", strQuery, ref nTotalCount);
            }
            else
            {
                SocketManager.UDBClient.dbGetRecordCount("tUser a, tVisitor b", strQuery, ref nTotalCount);
            }
            strQuery += " order by a.L_ID";
            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];

            byte retVal;
            lsvData.BeginUpdate();

            try
            {
                if (cbbTarget.SelectedIndex == 0)
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("tUser a, tEmploye b", 1, strQuery,
                                "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id);
                }
                else
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("tUser a, tVisitor b", 1, strQuery,
                                "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, Common.GetLength(d_id), l_id);
                }
                int nItem = 0;
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        int nID = BitConverter.ToInt32(d_id, 0);
                        string strID = nID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                        User usr = SystemConfig.UserInfo.GetUser(nID);

                        string strName = usr.Name;
                        string strUnique = usr.Unique;
                        string strBranch = "";
                        string strDept = "";
                        string strStaff = "";
                        string strAuthority = "";
                        string strAccess = "";
                        string strExceptionPassback = "";
                        //string strAuthValue = m_strAuthArray[BitConverter.ToInt32(d_authvalue, 0)].ToString();
                        int nAuthValue = usr.AuthValue;
                        string str1toN = "";
                        if (usr.Identify == 0)
                            str1toN = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE1);
                        else
                            str1toN = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0);
                        // 
                        string strAuthPwd = usr.Password;
                        // 
                        string strLogonPwd = "";
                        if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                        {
                            string strTemp;
                            byte[] logonPwdArr = Common.GetBytes(usr.RemotePW);
                            strTemp = usr.RemotePW;
                            common.crypto.Seed256.RMGRAPI_DecrytoString(logonPwdArr, strTemp);
                            strLogonPwd = Common.GetString(logonPwdArr);
                        }
                        else
                            strLogonPwd = usr.RemotePW;
                        //
                        string strCompany = "";
                        string strInfo = "";
                        string strTarget = "";
                        string strGoal = "";
                        string strWorkType = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE));
                        string strMeal = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE));
                        string strMoney = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE));

                        Employee emp; Visitor vst;
                        if (cbbTarget.SelectedIndex == 0)
                        {
                            emp = SystemConfig.EmployeeInfo.GetEmployee(nID);
                            if (emp == null) break;

                            strBranch = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(emp.Office));
                            strDept = Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(emp.Post));
                            strStaff = Common.GetCodeNameString(SystemConfig.StaffInfo.GetCodeName(emp.Staff));
                            strAuthority = Common.GetCodeNameString(SystemConfig.AuthorityInfo.GetCodeName(emp.Authority));
                            strAccess = Common.GetCodeNameString(SystemConfig.AccessInfo.GetCodeName(usr.AccessGroup));
                            strExceptionPassback = usr.ExceptPassback == 0 ? "N" : "Y";

                            // 근태 코드                                                                    
                            strWorkType = Common.GetCodeNameString(SystemConfig.WorkTypeInfo.GetCodeName(emp.Work));
                            // 식수 코드                        
                            strMeal = Common.GetCodeNameString(SystemConfig.MealTypeInfo.GetMealType(emp.Meal));
                            // 시급 코드
                            strMoney = Common.GetCodeNameString(SystemConfig.WorkMoneyInfo.GetCodeName(emp.Money));
                            // 

                        }
                        else
                        {
                            vst = SystemConfig.VisitorInfo.GetVisitor(nID);
                            if (vst == null) break;

                            strBranch = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(vst.Office));
                            strDept = Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(vst.Post));
                            strStaff = Common.GetCodeNameString(null);
                            strAuthority = Common.GetCodeNameString(null);
                            strAccess = Common.GetCodeNameString(SystemConfig.AccessInfo.GetCodeName(usr.AccessGroup));
                            strExceptionPassback = usr.ExceptPassback == 0 ? "N" : "Y";
                            strCompany = vst.Company;
                            strInfo = vst.Info;
                            strTarget = vst.Target;
                            strGoal = vst.Goal;
                        }


                        if (cbbTarget.SelectedIndex == 0)
                        {
                            ListViewItem lvi = new ListViewItem();
                            lvi.SubItems.Add(strID);
                            lvi.SubItems.Add(strName);
                            lvi.SubItems.Add(strUnique);
                            lvi.SubItems.Add(strBranch);
                            lvi.SubItems.Add(strDept);
                            lvi.SubItems.Add(strStaff);
                            lvi.SubItems.Add(strAuthority);
                            lvi.SubItems.Add(strAccess);
                            lvi.SubItems.Add(strWorkType);
                            lvi.SubItems.Add(strMeal);
                            lvi.SubItems.Add(strMoney);
                            lvi.SubItems.Add(GetAuthTypeFromAuthValue(nAuthValue));
                            lvi.SubItems.Add(strExceptionPassback);
                            if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
                            {
                                lvi.SubItems.Add(str1toN);
                                lvi.SubItems.Add(strAuthPwd);
                                // 카드 정보
                                string strCards = "";
                                List<UserCard> usrCards = SystemConfig.UserCardInfo.GetUserCardList(nID);
                                foreach (UserCard usrCard in usrCards)
                                {
                                    strCards += usrCard.CardNum;
                                    strCards += ":";
                                }
                                lvi.SubItems.Add(strCards);
                                // 지문 정보
                                string strFP = "";
                                UserFinger usrFinger = SystemConfig.UserFingerInfo.GetUserFinger(nID);
                                if (usrFinger != null)
                                    strFP = Common.GetString(usrFinger.TextFIR, 0, usrFinger.TextFirSize);
                                lvi.SubItems.Add(strFP);
                                lvi.SubItems.Add(strLogonPwd);
                                string str;
                                if (usr.FaceIdentify == 0)
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE6);
                                else
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE5);
                                lvi.SubItems.Add(str);
                                // 얼굴 정보
                                string strFace = "";
                                UserFace usrFace = SystemConfig.UserFaceInfo.GetUserFace(nID);
                                if (usrFace != null)
                                    strFace = Convert.ToBase64String(usrFace.Face);
                                lvi.SubItems.Add(strFace);
                            }
                            lsvData.Items.Add(lvi);

                        }
                        else
                        {
                            ListViewItem lvi = new ListViewItem();
                            lvi.SubItems.Add(strID);
                            lvi.SubItems.Add(strName);
                            lvi.SubItems.Add(strUnique);
                            lvi.SubItems.Add(strAccess);
                            lvi.SubItems.Add(strCompany);
                            lvi.SubItems.Add(strInfo);
                            lvi.SubItems.Add(strBranch);
                            lvi.SubItems.Add(strDept);
                            lvi.SubItems.Add(strTarget);
                            lvi.SubItems.Add(strGoal);
                            //lvi.SubItems.Add(strAuthValue);
                            lvi.SubItems.Add(GetAuthTypeFromAuthValue(nAuthValue));
                            if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
                            {
                                lvi.SubItems.Add(str1toN);
                                lvi.SubItems.Add(strAuthPwd);
                                string strCards = "";
                                List<UserCard> usrCards = SystemConfig.UserCardInfo.GetUserCardList(nID);
                                foreach (UserCard usrCard in usrCards)
                                {
                                    strCards += usrCard.CardNum;
                                    strCards += ":";
                                }
                                lvi.SubItems.Add(strCards);
                                // 지문 정보
                                string strFP = "";
                                UserFinger usrFinger = SystemConfig.UserFingerInfo.GetUserFinger(nID);
                                if (usrFinger != null)
                                    strFP = Common.GetString(usrFinger.TextFIR, 0, usrFinger.TextFirSize);
                                lvi.SubItems.Add(strFP);
                                lvi.SubItems.Add(strLogonPwd);
                            }
                            lsvData.Items.Add(lvi);

                        }
                        nItem++;
                        //lsvData.EnsureVisible(nItem);
                        WaitDialog.Message = string.Format("{0} {1}/{2}", MultiLanguage.GetText(MultiLanUnique.TDS_PROCESSING), nItem, nTotalCount);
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
            }
        }

        private void SearchFromUDB()
        {
            string strQuery;
            //CString	strScope;
            strQuery = string.Format("where a.L_Type = {0} and a.L_ID = b.L_UID", cbbTarget.SelectedIndex);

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

            //if(m_hWait) return;
            //m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);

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

            int nTotalCount = 0;
            if (cbbTarget.SelectedIndex == 0)
            {
                SocketManager.UDBClient.dbGetRecordCount("tUser a, tEmploye b", strQuery, ref nTotalCount);
            }
            else
            {
                SocketManager.UDBClient.dbGetRecordCount("tUser a, tVisitor b", strQuery, ref nTotalCount);
            }
            strQuery += " order by a.L_ID";


            //bool bResult = true;

            byte[] d_authPwd = new byte[SIZE.PASSWORD + 1]; byte[] l_authPwd = new byte[4];
            byte[] d_logonPwd = new byte[64 + 1]; byte[] l_logonPwd = new byte[4];

            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_unique = new byte[SIZE.UNIQUEID + 1]; byte[] l_unique = new byte[4];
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
            byte[] d_authvalue = new byte[4]; byte[] l_authvalue = new byte[4];
            byte[] d_faceidentify = new byte[4]; byte[] l_faceidentify = new byte[4];
            byte[] d_identify = new byte[4]; ; byte[] l_identify = new byte[4];
            byte[] d_exceptpassback = new byte[4]; ; byte[] l_exceptpassback = new byte[4];

            // Visitor
            byte[] d_company = new byte[SIZE.COMPANY + 1]; byte[] l_company = new byte[4];
            byte[] d_info = new byte[SIZE.INFO + 1]; byte[] l_info = new byte[4];
            byte[] d_target = new byte[SIZE.TARGET + 1]; byte[] l_target = new byte[4];
            byte[] d_goal = new byte[SIZE.GOAL + 1]; byte[] l_goal = new byte[4];

            //string str;
            int nItem = 0;

            byte retVal;
            lsvData.BeginUpdate();

            try
            {
                if (cbbTarget.SelectedIndex == 0)
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("tUser a, tEmploye b", 17, strQuery,
                                "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                                "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name), l_name,
                                "a.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, Common.GetLength(d_unique), l_unique,
                                "a.C_Password", UDBClient.DefColType.COL_VCHAR, d_authPwd, Common.GetLength(d_authPwd), l_authPwd,
                                "a.C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_logonPwd, Common.GetLength(d_logonPwd), l_logonPwd,
                                "a.L_AuthValue", UDBClient.DefColType.COL_LONG, d_authvalue, Common.GetLength(d_authvalue), l_authvalue,
                                "a.L_FaceIdentify", UDBClient.DefColType.COL_LONG, d_faceidentify, Common.GetLength(d_faceidentify), l_faceidentify,
                                "a.L_Identify", UDBClient.DefColType.COL_LONG, d_identify, Common.GetLength(d_identify), l_identify,
                                "a.C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_access, Common.GetLength(d_access), l_access,
                                "b.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, Common.GetLength(d_office), l_office,
                                "b.C_Post", UDBClient.DefColType.COL_VCHAR, d_post, Common.GetLength(d_post), l_post,
                                "b.C_Staff", UDBClient.DefColType.COL_VCHAR, d_staff, Common.GetLength(d_staff), l_staff,
                                "b.C_Authority", UDBClient.DefColType.COL_CHAR, d_authority, Common.GetLength(d_authority), l_authority,
                                "b.C_Work", UDBClient.DefColType.COL_CHAR, d_work, Common.GetLength(d_work), l_work,
                                "b.C_Meal", UDBClient.DefColType.COL_CHAR, d_meal, Common.GetLength(d_meal), l_meal,
                                "b.C_Money", UDBClient.DefColType.COL_CHAR, d_money, Common.GetLength(d_money), l_money,
                                "a.L_ExceptPassback", UDBClient.DefColType.COL_LONG, d_exceptpassback, d_exceptpassback.Length, l_exceptpassback);
                }
                else
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("tUser a, tVisitor b", 14, strQuery,
                                "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, Common.GetLength(d_id), l_id,
                                "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name), l_name,
                                "a.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, Common.GetLength(d_unique), l_unique,
                                "a.C_Password", UDBClient.DefColType.COL_VCHAR, d_authPwd, Common.GetLength(d_authPwd), l_authPwd,
                                "a.C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_logonPwd, Common.GetLength(d_logonPwd), l_logonPwd,
                                "a.L_AuthValue", UDBClient.DefColType.COL_VCHAR, d_authvalue, Common.GetLength(d_authvalue), l_authvalue,
                                "a.L_Identify", UDBClient.DefColType.COL_LONG, d_identify, Common.GetLength(d_identify), l_identify,
                                "a.C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_access, Common.GetLength(d_access), l_access,
                                "b.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, Common.GetLength(d_office), l_office,
                                "b.C_Post", UDBClient.DefColType.COL_VCHAR, d_post, Common.GetLength(d_post), l_post,
                                "b.C_Target", UDBClient.DefColType.COL_VCHAR, d_target, Common.GetLength(d_target), l_target,
                                "b.C_Goal", UDBClient.DefColType.COL_VCHAR, d_goal, Common.GetLength(d_goal), l_goal,
                                "b.C_Company", UDBClient.DefColType.COL_VCHAR, d_company, Common.GetLength(d_company), l_company,
                                "b.C_Info", UDBClient.DefColType.COL_VCHAR, d_info, Common.GetLength(d_info), l_info);
                }
                nItem = 0;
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
                        string strStaff = Common.GetCodeNameString(SystemConfig.StaffInfo.GetCodeName(Common.GetString(d_staff, 0, BitConverter.ToInt32(l_staff, 0))));
                        string strAuthority = Common.GetCodeNameString(SystemConfig.AuthorityInfo.GetCodeName(Common.GetString(d_authority, 0, BitConverter.ToInt32(l_authority, 0))));
                        string strAccess = Common.GetCodeNameString(SystemConfig.AccessInfo.GetCodeName(Common.GetString(d_access, 0, BitConverter.ToInt32(l_access, 0))));
                        string strExceptionPassback = BitConverter.ToInt32(d_exceptpassback, 0) == 0 ? "N" : "Y";
                        // 근태 코드                    
                        string strCode = Common.GetString(d_work, 0, BitConverter.ToInt32(l_work, 0));
                        CodeName cn = SystemConfig.WorkTypeInfo.GetCodeName(strCode);
                        string strWorkType = "****";
                        if (cn == null)
                            strWorkType = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE));
                        else
                            strWorkType = string.Format("{0} : {1}", cn.Code, cn.Name);
                        // 식수 코드
                        strCode = Common.GetString(d_meal, 0, BitConverter.ToInt32(l_meal, 0));
                        MealType mt = SystemConfig.MealTypeInfo.GetMealType(strCode);
                        string strMeal = "";
                        if (mt == null)
                            strMeal = string.Format("**** : {0}", MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE));
                        else
                            strMeal = string.Format("{0} : {1}", mt.Code, mt.Name);
                        // 시급 코드
                        strCode = Common.GetString(d_money, 0, BitConverter.ToInt32(l_money, 0));
                        cn = SystemConfig.WorkMoneyInfo.GetCodeName(strCode);
                        string strMoney = "";
                        if (string.IsNullOrEmpty(strMoney) || SystemConfig.WorkMoneyInfo == null)
                            strMoney = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE));
                        else
                            strMoney = string.Format("{0} : {1}", cn.Code, cn.Name);
                        // 

                        //string strAuthValue = m_strAuthArray[BitConverter.ToInt32(d_authvalue, 0)].ToString();
                        string strAuthValue = string.Format("{0}", BitConverter.ToInt32(d_authvalue, 0));
                        string str1toN = "";
                        if (BitConverter.ToInt32(d_identify, 0) == 0)
                            str1toN = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE1);
                        else
                            str1toN = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0);
                        // 
                        string strAuthPwd = Common.GetString(d_authPwd, 0, BitConverter.ToInt32(l_authPwd, 0));
                        // 
                        string strLogonPwd = "";
                        if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                        {
                            string strTemp;
                            strTemp = Common.GetString(d_logonPwd, 0, BitConverter.ToInt32(l_logonPwd, 0));
                            common.crypto.Seed256.RMGRAPI_DecrytoString(d_logonPwd, strTemp);
                            strLogonPwd = Common.GetString(d_logonPwd);
                        }
                        else
                            strLogonPwd = Common.GetString(d_logonPwd, 0, BitConverter.ToInt32(l_logonPwd, 0));
                        //
                        string strCompany = Common.GetString(d_company, 0, BitConverter.ToInt32(l_company, 0));
                        string strInfo = Common.GetString(d_info, 0, BitConverter.ToInt32(l_info, 0));
                        string strTarget = Common.GetString(d_target, 0, BitConverter.ToInt32(l_target, 0));
                        string strGoal = Common.GetString(d_goal, 0, BitConverter.ToInt32(l_goal, 0));

                        if (cbbTarget.SelectedIndex == 0)
                        {
                            ListViewItem lvi = new ListViewItem();
                            lvi.SubItems.Add(strID);
                            lvi.SubItems.Add(strName);
                            lvi.SubItems.Add(strUnique);
                            lvi.SubItems.Add(strBranch);
                            lvi.SubItems.Add(strDept);
                            lvi.SubItems.Add(strStaff);
                            lvi.SubItems.Add(strAuthority);
                            lvi.SubItems.Add(strAccess);
                            lvi.SubItems.Add(strWorkType);
                            lvi.SubItems.Add(strMeal);
                            lvi.SubItems.Add(strMoney);
                            lvi.SubItems.Add(GetAuthTypeFromAuthValue(BitConverter.ToInt32(d_authvalue, 0)));
                            lvi.SubItems.Add(strExceptionPassback);
                            if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
                            {
                                lvi.SubItems.Add(str1toN);
                                lvi.SubItems.Add(strAuthPwd);
                                lvi.SubItems.Add("");
                                lvi.SubItems.Add("");
                                lvi.SubItems.Add(strLogonPwd);
                                string str;
                                if (BitConverter.ToInt32(d_faceidentify, 0) == 0)
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE6);
                                else
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE5);
                                lvi.SubItems.Add(str);
                                lvi.SubItems.Add("");
                            }
                            lsvData.Items.Add(lvi);

                        }
                        else
                        {
                            ListViewItem lvi = new ListViewItem();
                            lvi.SubItems.Add(strID);
                            lvi.SubItems.Add(strName);
                            lvi.SubItems.Add(strUnique);
                            lvi.SubItems.Add(strAccess);
                            lvi.SubItems.Add(strCompany);
                            lvi.SubItems.Add(strInfo);
                            lvi.SubItems.Add(strBranch);
                            lvi.SubItems.Add(strDept);
                            lvi.SubItems.Add(strTarget);
                            lvi.SubItems.Add(strGoal);
                            //lvi.SubItems.Add(strAuthValue);
                            lvi.SubItems.Add(GetAuthTypeFromAuthValue(BitConverter.ToInt32(d_authvalue, 0)));
                            if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
                            {
                                lvi.SubItems.Add(str1toN);
                                lvi.SubItems.Add(strAuthPwd);
                                lvi.SubItems.Add("");
                                lvi.SubItems.Add("");
                                lvi.SubItems.Add(strLogonPwd);
                            }
                            lsvData.Items.Add(lvi);

                        }
                        nItem++;
                        //lsvData.EnsureVisible(nItem);
                        WaitDialog.Message = string.Format("{0} {1}/{2}", MultiLanguage.GetText(MultiLanUnique.TDS_PROCESSING), nItem, nTotalCount);
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[R:tUser,tEmploye] Fail to get Employe List.!!!");
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            if (SystemConfig.ServerConfig.Gerneral.authdata == 1) // 인증매체 삽입
            {
                int idxID, idxCard, idxFP;
                int idxFace = 0; //idxFaceIdentify = 0;

                if (cbbTarget.SelectedIndex == 0)
                {
                    idxID = (int)TNU.USERID;
                    idxCard = (int)TNU.AUTH_CARD;
                    idxFP = (int)TNU.AUTH_FPDATA;

                    //idxFaceIdentify = (int)TNU.FACE_IDENTIFY;
                    idxFace = (int)TNU.AUTH_FACE;
                }
                else
                {
                    idxID = (int)TNV.USERID;
                    idxCard = (int)TNV.AUTH_CARD;
                    idxFP = (int)TNV.AUTH_FPDATA;
                }

                string strCard;
                byte[] d_card = new byte[SIZE.CARDNUM + 1]; byte[] l_card = new byte[4];
                byte[] d_textfir = new byte[SIZE.FINGER + 1]; byte[] l_textfir = new byte[4];

                int nCount = lsvData.Items.Count;
                for (nItem = 0; nItem < nCount; nItem++)
                {
                    WaitDialog.Message = string.Format("{0} {1}/{2}  ID:{3}", MultiLanguage.GetText(MultiLanUnique.TDS_AUTHENTICATION_MODE), nItem, nCount, lsvData.Items[nItem].SubItems[idxID].Text);


                    System.Diagnostics.Trace.WriteLine("카드");

                    // 카드(구분은 ':')
                    strCard = "";
                    strQuery = string.Format("where L_UID = {0}", lsvData.Items[nItem].SubItems[idxID].Text);
                    try
                    {
                        retVal = SocketManager.UDBClient.dbFetchRead("iUserCard", 1, strQuery,
                            "C_CardNum", UDBClient.DefColType.COL_VCHAR, d_card, d_card.Length, l_card);
                        while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            //memset(d_card, 0x00, sizeof(d_card)); l_card = 0;
                            retVal = SocketManager.UDBClient.dbFetchGet();
                            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                strCard += Common.GetString(d_card, 0, BitConverter.ToInt32(l_card, 0));
                                strCard += ":";
                            }
                        }
                        if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                        {
                            log.Error("[FR:iUserCard] Fail to get Card Data.!!!");
                        }
                    }
                    finally
                    { SocketManager.UDBClient.dbFetchEnd(); }
                    lsvData.Items[nItem].SubItems[idxCard].Text = strCard;

                    System.Diagnostics.Trace.WriteLine("지문");
                    // 지문(Text 저장) 
                    string strFP = "";
                    strQuery = string.Format("where L_UID = {0}", lsvData.Items[nItem].SubItems[idxID].Text);
                    retVal = SocketManager.UDBClient.dbRecordRead("iUserFinger", 1, strQuery,
                            "B_TextFIR", UDBClient.DefColType.COL_LVBINARY, d_textfir, d_textfir.Length, l_textfir);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strFP = Common.GetString(d_textfir, 0, BitConverter.ToInt32(l_textfir, 0));
                    }
                    else if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        log.Error("[R:iUserFinger] Fail to get FP Data.!!!");
                    }
                    lsvData.Items[nItem].SubItems[idxFP].Text = strFP;

                    System.Diagnostics.Trace.WriteLine("얼굴");
                    //얼굴데이터 Base64인코딩
                    byte[] d_face = new byte[SIZE.FACE]; byte[] l_face = new byte[4];
                    string Encode_Face = "";
                    strQuery = string.Format("where L_UID = {0}", lsvData.Items[nItem].SubItems[idxID].Text);
                    retVal = SocketManager.UDBClient.dbRecordRead("iUserFace", 1, strQuery,
                        "B_Face", UDBClient.DefColType.COL_LVBINARY, d_face, d_face.Length, l_face);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        Encode_Face = Convert.ToBase64String(d_face);
                        //string strFace = Common.GetString(d_face, 0, (int)BitConverter.ToInt32(l_face, 0));
                        //byte[] encbuff = System.Text.Encoding.UTF8.GetBytes(strFace);
                        //Encode_Face = Convert.ToBase64String(encbuff);
                    }
                    lsvData.Items[nItem].SubItems[idxFace].Text = Encode_Face;
                }
            }

            lsvData.EndUpdate();

        }
        private void SearchFromMemory()
        {
            List<User> users = SystemConfig.UserInfo.GetUsers(type, 0);
            List<Employee> emps = SystemConfig.EmployeeInfo.GetEmployees();
            List<Visitor> visitors = SystemConfig.VisitorInfo.GetVisitors();

            List<User> targets = new List<User>();

            lsvData.Items.Clear();

            int type = cbbTarget.SelectedIndex;
            int detail = cbbDetail.SelectedIndex;
            int nTotalCount = 0;

            if (type == 0)
            {
                nTotalCount = emps.Count;
            }
            else
            {
                nTotalCount = visitors.Count;
            }
            
            string code = "";
            string val = "";
            string strLinq = "";


            

            if(detail == 0)
                targets = (from user in users orderby user.ID select user).ToList();
            else if (detail == 1)
            {
                code = cbbCode.Text;
                val = code.Remove(Common.GetCodeSize(code), code.Length - Common.GetCodeSize(code));
                //userlist = (from user in users from emp in emps where emp.Office == val orderby user.ID select user).ToList();
                targets = (from user in users from emp in emps where emp.Office == val && user.ID == emp.ID orderby user.ID select user).ToList();
            }

            int nItem = 0;
            lsvData.BeginUpdate();

            foreach (var user in targets)
            {
                Employee emp = SystemConfig.EmployeeInfo.GetEmployee(user.ID);
                Visitor vst = SystemConfig.VisitorInfo.GetVisitor(user.ID);
                string strID = user.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                string strName = user.Name;
                string strUnique = user.Unique;
                string strBranch = emp.Office;// Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0))));
                string strDept = emp.Post;// Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(Common.GetString(d_post, 0, BitConverter.ToInt32(l_post, 0))));
                string strStaff = emp.Staff;// Common.GetCodeNameString(SystemConfig.StaffInfo.GetCodeName(Common.GetString(d_staff, 0, BitConverter.ToInt32(l_staff, 0))));
                string strAuthority = emp.Authority;// Common.GetCodeNameString(SystemConfig.AuthorityInfo.GetCodeName(Common.GetString(d_authority, 0, BitConverter.ToInt32(l_authority, 0))));
                string strAccess = emp.Address;// Common.GetCodeNameString(SystemConfig.AccessInfo.GetCodeName(Common.GetString(d_access, 0, BitConverter.ToInt32(l_access, 0))));
                string strExceptionPassback = user.ExceptPassback == 0 ? "N" : "Y";// BitConverter.ToInt32(d_exceptpassback, 0) == 0 ? "N" : "Y";
                // 근태 코드                    
                string strCode = emp.Work;// Common.GetString(d_work, 0, BitConverter.ToInt32(l_work, 0));
                CodeName cn = SystemConfig.WorkTypeInfo.GetCodeName(strCode);
                string strWorkType = "****";
                if (cn == null)
                    strWorkType = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE));
                else
                    strWorkType = string.Format("{0} : {1}", cn.Code, cn.Name);
                // 식수 코드
                strCode = emp.Meal;// Common.GetString(d_meal, 0, BitConverter.ToInt32(l_meal, 0));
                MealType mt = SystemConfig.MealTypeInfo.GetMealType(strCode);
                string strMeal = "";
                if (mt == null)
                    strMeal = string.Format("**** : {0}", MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE));
                else
                    strMeal = string.Format("{0} : {1}", mt.Code, mt.Name);
                // 시급 코드
                strCode = emp.Money;// Common.GetString(d_money, 0, BitConverter.ToInt32(l_money, 0));
                cn = SystemConfig.WorkMoneyInfo.GetCodeName(strCode);
                string strMoney = "";
                if (string.IsNullOrEmpty(strMoney) || SystemConfig.WorkMoneyInfo == null)
                    strMoney = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE));
                else
                    strMoney = string.Format("{0} : {1}", cn.Code, cn.Name);
                // 

                //string strAuthValue = m_strAuthArray[BitConverter.ToInt32(d_authvalue, 0)].ToString();
                string strAuthValue = user.AuthValue.ToString();// string.Format("{0}", BitConverter.ToInt32(d_authvalue, 0));
                string str1toN = "";
                //if (BitConverter.ToInt32(d_identify, 0) == 0)
                if (user.Identify == 0)
                    str1toN = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE1);
                else
                    str1toN = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0);
                // 
                string strAuthPwd = user.Password;// Common.GetString(d_authPwd, 0, BitConverter.ToInt32(l_authPwd, 0));
                // 
                string strLogonPwd = "";
                if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                {
                    string strTemp;
                    strTemp = user.RemotePW;// Common.GetString(d_logonPwd, 0, BitConverter.ToInt32(l_logonPwd, 0));
                    //common.crypto.Seed256.RMGRAPI_DecrytoString(user.RemotePW.ToArrary, strTemp); //common.crypto.Seed256.RMGRAPI_DecrytoString(d_logonPwd, strTemp);//common.crypto.Seed256.RMGRAPI_DecrytoString(user.RemotePW, strTemp); //common.crypto.Seed256.RMGRAPI_DecrytoString(d_logonPwd, strTemp);
                    //strLogonPwd = Common.GetString(d_logonPwd);
                    strLogonPwd = user.RemotePW;// Common.GetString(user.RemotePW);
                }
                else
                    strLogonPwd = user.RemotePW;// Common.GetString(d_logonPwd, 0, BitConverter.ToInt32(l_logonPwd, 0));
                //
                string strCompany = vst.Company;// Common.GetString(d_company, 0, BitConverter.ToInt32(l_company, 0));
                string strInfo = vst.Info;// Common.GetString(d_info, 0, BitConverter.ToInt32(l_info, 0));
                string strTarget = vst.Target;// Common.GetString(d_target, 0, BitConverter.ToInt32(l_target, 0));
                string strGoal = vst.Goal;// Common.GetString(d_goal, 0, BitConverter.ToInt32(l_goal, 0));

                if (cbbTarget.SelectedIndex == 0)
                {
                    ListViewItem lvi = new ListViewItem();
                    lvi.SubItems.Add(strID);
                    lvi.SubItems.Add(strName);
                    lvi.SubItems.Add(strUnique);
                    lvi.SubItems.Add(strBranch);
                    lvi.SubItems.Add(strDept);
                    lvi.SubItems.Add(strStaff);
                    lvi.SubItems.Add(strAuthority);
                    lvi.SubItems.Add(strAccess);
                    lvi.SubItems.Add(strWorkType);
                    lvi.SubItems.Add(strMeal);
                    lvi.SubItems.Add(strMoney);
                    //lvi.SubItems.Add(GetAuthTypeFromAuthValue(BitConverter.ToInt32(d_authvalue, 0)));
                    lvi.SubItems.Add(GetAuthTypeFromAuthValue(user.AuthValue));
                    lvi.SubItems.Add(strExceptionPassback);
                    if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
                    {
                        lvi.SubItems.Add(str1toN);
                        lvi.SubItems.Add(strAuthPwd);
                        lvi.SubItems.Add("");
                        lvi.SubItems.Add("");
                        lvi.SubItems.Add(strLogonPwd);
                        string str;
                        //if (BitConverter.ToInt32(d_faceidentify, 0) == 0)
                        if (user.FaceIdentify == 0)
                            str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE6);
                        else
                            str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE5);
                        lvi.SubItems.Add(str);
                        lvi.SubItems.Add("");
                    }
                    lsvData.Items.Add(lvi);

                }
                else
                {
                    ListViewItem lvi = new ListViewItem();
                    lvi.SubItems.Add(strID);
                    lvi.SubItems.Add(strName);
                    lvi.SubItems.Add(strUnique);
                    lvi.SubItems.Add(strAccess);
                    lvi.SubItems.Add(strCompany);
                    lvi.SubItems.Add(strInfo);
                    lvi.SubItems.Add(strBranch);
                    lvi.SubItems.Add(strDept);
                    lvi.SubItems.Add(strTarget);
                    lvi.SubItems.Add(strGoal);
                    //lvi.SubItems.Add(strAuthValue);
                    //lvi.SubItems.Add(GetAuthTypeFromAuthValue(BitConverter.ToInt32(d_authvalue, 0)));
                    lvi.SubItems.Add(GetAuthTypeFromAuthValue(user.AuthValue));
                    if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
                    {
                        lvi.SubItems.Add(str1toN);
                        lvi.SubItems.Add(strAuthPwd);
                        lvi.SubItems.Add("");
                        lvi.SubItems.Add("");
                        lvi.SubItems.Add(strLogonPwd);
                    }
                    lsvData.Items.Add(lvi);

                }
                nItem++;
                //lsvData.EnsureVisible(nItem);
                WaitDialog.Message = string.Format("{0} {1}/{2}", MultiLanguage.GetText(MultiLanUnique.TDS_PROCESSING), nItem, nTotalCount);
            }

            lsvData.EndUpdate();
            return;

            //bool bResult = true;
            /*
            byte[] d_authPwd = new byte[SIZE.PASSWORD + 1]; byte[] l_authPwd = new byte[4];
            byte[] d_logonPwd = new byte[64 + 1]; byte[] l_logonPwd = new byte[4];

            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_unique = new byte[SIZE.UNIQUEID + 1]; byte[] l_unique = new byte[4];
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
            byte[] d_authvalue = new byte[4]; byte[] l_authvalue = new byte[4];
            byte[] d_faceidentify = new byte[4]; byte[] l_faceidentify = new byte[4];
            byte[] d_identify = new byte[4]; ; byte[] l_identify = new byte[4];
            byte[] d_exceptpassback = new byte[4]; ; byte[] l_exceptpassback = new byte[4];

            // Visitor
            byte[] d_company = new byte[SIZE.COMPANY + 1]; byte[] l_company = new byte[4];
            byte[] d_info = new byte[SIZE.INFO + 1]; byte[] l_info = new byte[4];
            byte[] d_target = new byte[SIZE.TARGET + 1]; byte[] l_target = new byte[4];
            byte[] d_goal = new byte[SIZE.GOAL + 1]; byte[] l_goal = new byte[4];

            //string str;
            int nItem = 0;

            byte retVal;
            lsvData.BeginUpdate();

            try
            {
                if (cbbTarget.SelectedIndex == 0)
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("tUser a, tEmploye b", 17, strQuery,
                                "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                                "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name), l_name,
                                "a.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, Common.GetLength(d_unique), l_unique,
                                "a.C_Password", UDBClient.DefColType.COL_VCHAR, d_authPwd, Common.GetLength(d_authPwd), l_authPwd,
                                "a.C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_logonPwd, Common.GetLength(d_logonPwd), l_logonPwd,
                                "a.L_AuthValue", UDBClient.DefColType.COL_LONG, d_authvalue, Common.GetLength(d_authvalue), l_authvalue,
                                "a.L_FaceIdentify", UDBClient.DefColType.COL_LONG, d_faceidentify, Common.GetLength(d_faceidentify), l_faceidentify,
                                "a.L_Identify", UDBClient.DefColType.COL_LONG, d_identify, Common.GetLength(d_identify), l_identify,
                                "a.C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_access, Common.GetLength(d_access), l_access,
                                "b.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, Common.GetLength(d_office), l_office,
                                "b.C_Post", UDBClient.DefColType.COL_VCHAR, d_post, Common.GetLength(d_post), l_post,
                                "b.C_Staff", UDBClient.DefColType.COL_VCHAR, d_staff, Common.GetLength(d_staff), l_staff,
                                "b.C_Authority", UDBClient.DefColType.COL_CHAR, d_authority, Common.GetLength(d_authority), l_authority,
                                "b.C_Work", UDBClient.DefColType.COL_CHAR, d_work, Common.GetLength(d_work), l_work,
                                "b.C_Meal", UDBClient.DefColType.COL_CHAR, d_meal, Common.GetLength(d_meal), l_meal,
                                "b.C_Money", UDBClient.DefColType.COL_CHAR, d_money, Common.GetLength(d_money), l_money,
                                "a.L_ExceptPassback", UDBClient.DefColType.COL_LONG, d_exceptpassback, d_exceptpassback.Length, l_exceptpassback);
                }
                else
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("tUser a, tVisitor b", 14, strQuery,
                                "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, Common.GetLength(d_id), l_id,
                                "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name), l_name,
                                "a.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, Common.GetLength(d_unique), l_unique,
                                "a.C_Password", UDBClient.DefColType.COL_VCHAR, d_authPwd, Common.GetLength(d_authPwd), l_authPwd,
                                "a.C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_logonPwd, Common.GetLength(d_logonPwd), l_logonPwd,
                                "a.L_AuthValue", UDBClient.DefColType.COL_VCHAR, d_authvalue, Common.GetLength(d_authvalue), l_authvalue,
                                "a.L_Identify", UDBClient.DefColType.COL_LONG, d_identify, Common.GetLength(d_identify), l_identify,
                                "a.C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_access, Common.GetLength(d_access), l_access,
                                "b.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, Common.GetLength(d_office), l_office,
                                "b.C_Post", UDBClient.DefColType.COL_VCHAR, d_post, Common.GetLength(d_post), l_post,
                                "b.C_Target", UDBClient.DefColType.COL_VCHAR, d_target, Common.GetLength(d_target), l_target,
                                "b.C_Goal", UDBClient.DefColType.COL_VCHAR, d_goal, Common.GetLength(d_goal), l_goal,
                                "b.C_Company", UDBClient.DefColType.COL_VCHAR, d_company, Common.GetLength(d_company), l_company,
                                "b.C_Info", UDBClient.DefColType.COL_VCHAR, d_info, Common.GetLength(d_info), l_info);
                }
                nItem = 0;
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
                        string strStaff = Common.GetCodeNameString(SystemConfig.StaffInfo.GetCodeName(Common.GetString(d_staff, 0, BitConverter.ToInt32(l_staff, 0))));
                        string strAuthority = Common.GetCodeNameString(SystemConfig.AuthorityInfo.GetCodeName(Common.GetString(d_authority, 0, BitConverter.ToInt32(l_authority, 0))));
                        string strAccess = Common.GetCodeNameString(SystemConfig.AccessInfo.GetCodeName(Common.GetString(d_access, 0, BitConverter.ToInt32(l_access, 0))));
                        string strExceptionPassback = BitConverter.ToInt32(d_exceptpassback, 0) == 0 ? "N" : "Y";
                        // 근태 코드                    
                        string strCode = Common.GetString(d_work, 0, BitConverter.ToInt32(l_work, 0));
                        CodeName cn = SystemConfig.WorkTypeInfo.GetCodeName(strCode);
                        string strWorkType = "****";
                        if (cn == null)
                            strWorkType = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE));
                        else
                            strWorkType = string.Format("{0} : {1}", cn.Code, cn.Name);
                        // 식수 코드
                        strCode = Common.GetString(d_meal, 0, BitConverter.ToInt32(l_meal, 0));
                        MealType mt = SystemConfig.MealTypeInfo.GetMealType(strCode);
                        string strMeal = "";
                        if (mt == null)
                            strMeal = string.Format("**** : {0}", MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE));
                        else
                            strMeal = string.Format("{0} : {1}", mt.Code, mt.Name);
                        // 시급 코드
                        strCode = Common.GetString(d_money, 0, BitConverter.ToInt32(l_money, 0));
                        cn = SystemConfig.WorkMoneyInfo.GetCodeName(strCode);
                        string strMoney = "";
                        if (string.IsNullOrEmpty(strMoney) || SystemConfig.WorkMoneyInfo == null)
                            strMoney = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE));
                        else
                            strMoney = string.Format("{0} : {1}", cn.Code, cn.Name);
                        // 

                        //string strAuthValue = m_strAuthArray[BitConverter.ToInt32(d_authvalue, 0)].ToString();
                        string strAuthValue = string.Format("{0}", BitConverter.ToInt32(d_authvalue, 0));
                        string str1toN = "";
                        if (BitConverter.ToInt32(d_identify, 0) == 0)
                            str1toN = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE1);
                        else
                            str1toN = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0);
                        // 
                        string strAuthPwd = Common.GetString(d_authPwd, 0, BitConverter.ToInt32(l_authPwd, 0));
                        // 
                        string strLogonPwd = "";
                        if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                        {
                            string strTemp;
                            strTemp = Common.GetString(d_logonPwd, 0, BitConverter.ToInt32(l_logonPwd, 0));
                            common.crypto.Seed256.RMGRAPI_DecrytoString(d_logonPwd, strTemp);
                            strLogonPwd = Common.GetString(d_logonPwd);
                        }
                        else
                            strLogonPwd = Common.GetString(d_logonPwd, 0, BitConverter.ToInt32(l_logonPwd, 0));
                        //
                        string strCompany = Common.GetString(d_company, 0, BitConverter.ToInt32(l_company, 0));
                        string strInfo = Common.GetString(d_info, 0, BitConverter.ToInt32(l_info, 0));
                        string strTarget = Common.GetString(d_target, 0, BitConverter.ToInt32(l_target, 0));
                        string strGoal = Common.GetString(d_goal, 0, BitConverter.ToInt32(l_goal, 0));

                        if (cbbTarget.SelectedIndex == 0)
                        {
                            ListViewItem lvi = new ListViewItem();
                            lvi.SubItems.Add(strID);
                            lvi.SubItems.Add(strName);
                            lvi.SubItems.Add(strUnique);
                            lvi.SubItems.Add(strBranch);
                            lvi.SubItems.Add(strDept);
                            lvi.SubItems.Add(strStaff);
                            lvi.SubItems.Add(strAuthority);
                            lvi.SubItems.Add(strAccess);
                            lvi.SubItems.Add(strWorkType);
                            lvi.SubItems.Add(strMeal);
                            lvi.SubItems.Add(strMoney);
                            lvi.SubItems.Add(GetAuthTypeFromAuthValue(BitConverter.ToInt32(d_authvalue, 0)));
                            lvi.SubItems.Add(strExceptionPassback);
                            if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
                            {
                                lvi.SubItems.Add(str1toN);
                                lvi.SubItems.Add(strAuthPwd);
                                lvi.SubItems.Add("");
                                lvi.SubItems.Add("");
                                lvi.SubItems.Add(strLogonPwd);
                                string str;
                                if (BitConverter.ToInt32(d_faceidentify, 0) == 0)
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE6);
                                else
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE5);
                                lvi.SubItems.Add(str);
                                lvi.SubItems.Add("");
                            }
                            lsvData.Items.Add(lvi);

                        }
                        else
                        {
                            ListViewItem lvi = new ListViewItem();
                            lvi.SubItems.Add(strID);
                            lvi.SubItems.Add(strName);
                            lvi.SubItems.Add(strUnique);
                            lvi.SubItems.Add(strAccess);
                            lvi.SubItems.Add(strCompany);
                            lvi.SubItems.Add(strInfo);
                            lvi.SubItems.Add(strBranch);
                            lvi.SubItems.Add(strDept);
                            lvi.SubItems.Add(strTarget);
                            lvi.SubItems.Add(strGoal);
                            //lvi.SubItems.Add(strAuthValue);
                            lvi.SubItems.Add(GetAuthTypeFromAuthValue(BitConverter.ToInt32(d_authvalue, 0)));
                            if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
                            {
                                lvi.SubItems.Add(str1toN);
                                lvi.SubItems.Add(strAuthPwd);
                                lvi.SubItems.Add("");
                                lvi.SubItems.Add("");
                                lvi.SubItems.Add(strLogonPwd);
                            }
                            lsvData.Items.Add(lvi);

                        }
                        nItem++;
                        //lsvData.EnsureVisible(nItem);
                        WaitDialog.Message = string.Format("{0} {1}/{2}", MultiLanguage.GetText(MultiLanUnique.TDS_PROCESSING), nItem, nTotalCount);
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[R:tUser,tEmploye] Fail to get Employe List.!!!");
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            if (SystemConfig.ServerConfig.Gerneral.authdata == 1) // 인증매체 삽입
            {
                int idxID, idxCard, idxFP;
                int idxFace = 0; //idxFaceIdentify = 0;

                if (cbbTarget.SelectedIndex == 0)
                {
                    idxID = (int)TNU.USERID;
                    idxCard = (int)TNU.AUTH_CARD;
                    idxFP = (int)TNU.AUTH_FPDATA;

                    //idxFaceIdentify = (int)TNU.FACE_IDENTIFY;
                    idxFace = (int)TNU.AUTH_FACE;
                }
                else
                {
                    idxID = (int)TNV.USERID;
                    idxCard = (int)TNV.AUTH_CARD;
                    idxFP = (int)TNV.AUTH_FPDATA;
                }

                string strCard;
                byte[] d_card = new byte[SIZE.CARDNUM + 1]; byte[] l_card = new byte[4];
                byte[] d_textfir = new byte[SIZE.FINGER + 1]; byte[] l_textfir = new byte[4];

                int nCount = lsvData.Items.Count;
                for (nItem = 0; nItem < nCount; nItem++)
                {
                    WaitDialog.Message = string.Format("{0} {1}/{2}  ID:{3}", MultiLanguage.GetText(MultiLanUnique.TDS_AUTHENTICATION_MODE), nItem, nCount, lsvData.Items[nItem].SubItems[idxID].Text);


                    System.Diagnostics.Trace.WriteLine("카드");

                    // 카드(구분은 ':')
                    strCard = "";
                    strQuery = string.Format("where L_UID = {0}", lsvData.Items[nItem].SubItems[idxID].Text);
                    try
                    {
                        retVal = SocketManager.UDBClient.dbFetchRead("iUserCard", 1, strQuery,
                            "C_CardNum", UDBClient.DefColType.COL_VCHAR, d_card, d_card.Length, l_card);
                        while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            //memset(d_card, 0x00, sizeof(d_card)); l_card = 0;
                            retVal = SocketManager.UDBClient.dbFetchGet();
                            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                strCard += Common.GetString(d_card, 0, BitConverter.ToInt32(l_card, 0));
                                strCard += ":";
                            }
                        }
                        if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                        {
                            log.Error("[FR:iUserCard] Fail to get Card Data.!!!");
                        }
                    }
                    finally
                    { SocketManager.UDBClient.dbFetchEnd(); }
                    lsvData.Items[nItem].SubItems[idxCard].Text = strCard;

                    System.Diagnostics.Trace.WriteLine("지문");
                    // 지문(Text 저장) 
                    string strFP = "";
                    strQuery = string.Format("where L_UID = {0}", lsvData.Items[nItem].SubItems[idxID].Text);
                    retVal = SocketManager.UDBClient.dbRecordRead("iUserFinger", 1, strQuery,
                            "B_TextFIR", UDBClient.DefColType.COL_LVBINARY, d_textfir, d_textfir.Length, l_textfir);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strFP = Common.GetString(d_textfir, 0, BitConverter.ToInt32(l_textfir, 0));
                    }
                    else if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        log.Error("[R:iUserFinger] Fail to get FP Data.!!!");
                    }
                    lsvData.Items[nItem].SubItems[idxFP].Text = strFP;

                    System.Diagnostics.Trace.WriteLine("얼굴");
                    //얼굴데이터 Base64인코딩
                    byte[] d_face = new byte[SIZE.FACE]; byte[] l_face = new byte[4];
                    string Encode_Face = "";
                    strQuery = string.Format("where L_UID = {0}", lsvData.Items[nItem].SubItems[idxID].Text);
                    retVal = SocketManager.UDBClient.dbRecordRead("iUserFace", 1, strQuery,
                        "B_Face", UDBClient.DefColType.COL_LVBINARY, d_face, d_face.Length, l_face);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        Encode_Face = Convert.ToBase64String(d_face);
                        //string strFace = Common.GetString(d_face, 0, (int)BitConverter.ToInt32(l_face, 0));
                        //byte[] encbuff = System.Text.Encoding.UTF8.GetBytes(strFace);
                        //Encode_Face = Convert.ToBase64String(encbuff);
                    }
                    lsvData.Items[nItem].SubItems[idxFace].Text = Encode_Face;
                }
            }
            */

            lsvData.EndUpdate();

        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lsvData.CheckedIndices.Count < 1)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            string str;
            if (cbbTarget.SelectedIndex == 0)
                str = string.Format("[Selected User: {0}] {1}", lsvData.CheckedIndices.Count, MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DEL_USER));
            else
                str = string.Format("[Selected Visitor: {0}] {1}", lsvData.CheckedIndices.Count, MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DEL_VISITOR));
            if (MessageBoxEx.Show(str, "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            bool bResult = true;
            int nItem = 0;
            int nID;

            DBFunction dbFunc = new DBFunction();
            while ((nItem = lsvData.CheckedIndices[0]) >= 0)
            {
                nID = Convert.ToInt32(lsvData.Items[nItem].SubItems[(int)TNU.USERID].Text);

                if (cbbTarget.SelectedIndex == 0)
                {
                    if (dbFunc.DBDeleteEmploye(nID)) // DB에서 사용자 삭제
                    {
                        if (onUpdate != null)
                            onUpdate(JOB.CLASS_EMPLOYE, JOB.PROC_DELETE, nID);

                        lsvData.Items.RemoveAt(nItem);
                    }
                    else
                    {
                        bResult = false;
                        break;
                    }
                }
                else
                {
                    if (dbFunc.DBDeleteVisitor(nID)) // DB에서 사용자 삭제
                    {
                        if (onUpdate != null)
                            onUpdate(JOB.CLASS_VISITOR, JOB.PROC_DELETE, nID);
                        lsvData.Items.RemoveAt(nItem);
                    }
                    else
                    {
                        bResult = false;
                        break;
                    }
                }
            }

            if (bResult)
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE), "", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            if (lsvData.CheckedItems.Count < 1)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SELECTRECORD));
                return;
            }
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text Files (*.csv) |*.csv";
            sfd.FileName = string.Format("{0}_user.csv", DateTime.Now.ToString("yyyyMMdd"));
            if (sfd.ShowDialog() == DialogResult.Cancel) return;

            WaitDialog.Show();
            string strData = "";
            for (int i = 0; i < lsvData.CheckedItems.Count; i++)
            {
                for (int j = 1; j < lsvData.Columns.Count; j++)
                {
                    if (lsvData.CheckedItems[i].SubItems[j] != null)
                        strData += lsvData.CheckedItems[i].SubItems[j].Text.Replace("\0", "") + ",";
                }
                strData += "\r\n";

                WaitDialog.Message = string.Format("{0} {0}/{1}", MultiLanUnique.TDS_PROCESSING, i, lsvData.CheckedItems.Count);
            }
            FileManager fileMgr = new FileManager();
            fileMgr.Write(sfd.FileName, strData, FileMode.Create);
            WaitDialog.Close();

        }

        private void btnExportToUSB_Click(object sender, EventArgs e)
        {
            if (lsvData.CheckedItems.Count < 1)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            ExportUserToUSBFm dlg = new ExportUserToUSBFm();
            dlg.m_list = lsvData.CheckedItems;
            dlg.ShowDialog();
        }

        private void btnSendTerminal_Click(object sender, EventArgs e)
        {
            int nUidIndex = 1;
            if (cbbTarget.SelectedIndex == 0)
                nUidIndex = (int)TNU.USERID;
            else
                nUidIndex = (int)TNV.USERID;


            List<string> lst = new List<string>();
            for (int i = 0; i < lsvData.CheckedItems.Count; i++)
            {
                //lst.Add(lsvEmployee.CheckedItems[i].SubItems[1].Text, lsvEmployee.CheckedItems[i].SubItems[2].Text);
                lst.Add(lsvData.CheckedItems[i].SubItems[nUidIndex].Text);
            }
            if (lst.Count < 1)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            //unis.presentation.view.employee.SendUserToTerminalFm dlg = new unis.presentation.view.employee.SendUserToTerminalFm();
            //dlg.m_UserListView = lst;
            //dlg.ShowDialog();
            SyncTerminalFm dlg = new SyncTerminalFm();
            dlg.m_ListView = lst;
            dlg.m_SendType = unis.socket.SocketManager.CMD.SEND_USER3;
            dlg.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkAllSearch_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAllSearch.Checked)
            {
                chkFP.Checked = false;
                chkFpCard.Checked = false;
                chkPW.Checked = false;
                chkCard.Checked = false;
                chkFace.Checked = false;
                chkMobileKey.Checked = false;

                chkFP.Enabled = false;
                chkFpCard.Enabled = false;
                chkPW.Enabled = false;
                chkCard.Enabled = false;
                chkFace.Enabled = false;
                chkMobileKey.Enabled = false;
                cbAndor.Enabled = false;
            }
            else
            {
                chkFP.Enabled = true;
                chkFpCard.Enabled = true;
                chkPW.Enabled = true;
                chkCard.Enabled = true;
                chkFace.Enabled = true;
                chkMobileKey.Enabled = true;
                cbAndor.Enabled = true;
            }
        }

        private int GetAuthValue(USER_PROPERTY up, USER_PROPERTY_EX up_ex)
        {
            byte[] vtype = new byte[4];
            vtype[0] |= (byte)((up.identify ? 1 : 0) << 6);
            vtype[0] |= (byte)((up.operation ? 1 : 0) << 5);
            vtype[0] |= (byte)((up.cardid ? 1 : 0) << 4);
            vtype[0] |= (byte)((up.card ? 1 : 0) << 3);
            vtype[0] |= (byte)((up.password ? 1 : 0) << 2);
            vtype[0] |= (byte)((up.fpcard ? 1 : 0) << 1);
            vtype[0] |= (byte)((up.finger ? 1 : 0) << 0);

            vtype[1] |= (byte)((up_ex.face ? 1 : 0) << 0);
            vtype[1] |= (byte)((up_ex.mobilekey ? 1 : 0) << 1);
            vtype[1] |= (byte)((up_ex.iris ? 1 : 0) >> 3);

            return BitConverter.ToInt32(vtype, 0);
        }

        private string GetAuthTypeFromAuthValue(int nAuthValue)
        {
            byte[] dataBuff = new byte[2];
            Common.memcpy(dataBuff, 0, nAuthValue);

            USER_PROPERTY up = new USER_PROPERTY();
            up.SetByte(dataBuff[0]);
            USER_PROPERTY_EX up_ex = new USER_PROPERTY_EX();
            up_ex.SetByte(dataBuff[1]);

            string strAuthType = "";
            string strAndor = "";

            if (up.operation)
            {
                strAndor = " and ";
            }
            else
                strAndor = " or ";

            if (up.finger)
            {
                strAuthType += MultiLanguage.GetText(MultiLanUnique.TDC_FINGERPRINT);
            }

            if (up.fpcard)
            {
                if (strAuthType.Length > 0)
                {
                    strAuthType += strAndor;
                }
                strAuthType += MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE2);
            }
            if (up.password)
            {
                if (strAuthType.Length > 0)
                {
                    strAuthType += strAndor;
                }
                strAuthType += MultiLanguage.GetText(MultiLanUnique.TDS_PASSWORD);
            }
            if (up.card)
            {
                if (strAuthType.Length > 0)
                {
                    strAuthType += strAndor;
                }
                strAuthType += MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE3);
            }
            if (up_ex.face)
            {
                if (strAuthType.Length > 0)
                {
                    strAuthType += strAndor;
                }
                strAuthType += MultiLanguage.GetText(MultiLanUnique.TDC_FACE);
            }
            if (up_ex.mobilekey)
            {
                if (strAuthType.Length > 0)
                {
                    strAuthType += strAndor;
                }
                strAuthType += MultiLanguage.GetText(MultiLanUnique.TDC_MOBILEKEY);
            }

            return strAuthType;
        }
    }
}

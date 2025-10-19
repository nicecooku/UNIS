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
using System.Diagnostics;
using unis.common.converter;
using System.Runtime.InteropServices;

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
            EXCEPTPASSBACK,
            LOGON_PWD,
            PICTURE,
            // 인증매체
            AUTH_TYPE,
            AUTH_FP,
            FP_IDENTIFY,
            AUTH_PWD,
            AUTH_CARD,
            AUTH_FACE,
            FACE_IDENTIFY,
            MOBILENUMBER,
            AUTH_IRIS,
            IRIS_IDENTIFY,
            STATUS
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
            PICTURE,
            // 인증매체
            AUTH_TYPE,
            AUTH_FP,
            FP_IDENTIFY,
            AUTH_PWD,
            AUTH_CARD,
            MOBILENUMBER,
        }

        byte[] len = new byte[4];
        byte[] d_picture = new byte[SIZE.PICTURE_BUFF]; byte[] l_picture = new byte[4];
        byte[] d_iswidechar = new byte[4]; byte[] l_iswidechar = new byte[4];
        byte[] d_textfir = new byte[SIZE.FINGER + 1]; byte[] l_textfir = new byte[4];
        byte[] d_faceA = new byte[SIZE.FACE]; byte[] l_faceA = new byte[4];
        byte[] d_iris = new byte[SIZE.IRIS]; byte[] l_iris = new byte[4];

        public SearchUserDataFm()
        {
            InitializeComponent();
            this.Size = new System.Drawing.Size((int)(Global.MainFormSize.Width * 0.9), (int)(Global.MainFormSize.Height * 0.9));
            //InitControlText();

            SocketManager.Client.onSocketReceive += new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);
        }

        private void SearchDataFm_Load(object sender, EventArgs e)
        {
            // 사용자 정보 코드
            InitializeCbDetail();

            cbbTarget.SelectedIndex = 0;

            cbAndor.Items.Add("OR");
            cbAndor.Items.Add("AND");
            cbAndor.SelectedIndex = 0;


            chkAllSearch.Checked = true;
            chkIncludeAuthData.Checked = SystemConfig.ServerConfig.Gerneral.authdata == 1 ? true : false;
        }

        public override void InitControlText()
        {
            base.InitControlText();
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DATA_QUERY);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_DATA_QUERY);

            lblTarget.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONDITION_SETTING);
            lblDetail.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DETAIL_CONDITION);
            lblCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);

            cbbTarget.Items.Clear();
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_USER));
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISITOR));

            lblCombination.Text = MultiLanguage.GetText(MultiLanUnique.TDC_COMBINATION);
            lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_SEARCH_CONDITION);

            chkAllSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL);
            chkFP.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINGERPRINT);
            chkFpCard.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE2);
            chkPW.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PASSWORD);
            chkCard.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE3);
            chkFace.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FACE);
            chkIris.Text = MultiLanguage.GetText(MultiLanUnique.TDS_IRIS);
            chkMobileKey.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MOBILEKEY);

            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SEARCH);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnSaveFile.Text = MultiLanguage.GetText(MultiLanUnique.TDM_FILESAVE);
            btnSendTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SEND_TO_TERMINAL);
            btnExportToUSB.Text = MultiLanguage.GetText(MultiLanUnique.TDM_COPYTO_USB);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            chkIncludeAuthData.Text = MultiLanguage.GetText(MultiLanUnique.TDC_INCLUDE_AUTH_DATA);
            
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
                    if (SystemConfig.LogonInfo.auth.AccessMgr)
                        cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP));
                    cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTHORITY));
                    if (SystemConfig.LogonInfo.auth.TNAMgr)
                        cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CODE_TA));
                    if (SystemConfig.LogonInfo.auth.MealMgr)
                        cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CODE_MEAL));
                    if (SystemConfig.LogonInfo.auth.TNAMgr)
                        cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_CODE_PAYROLL));
                    // 단말기 추가
                    if (SystemConfig.LogonInfo.auth.TerminalMgr)
                        cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL));
                    break;
                case 1: // 방문자
                    cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                    cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_BRANCH));
                    cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_VISIT_DEPARTMENT));
                    if (SystemConfig.LogonInfo.auth.AccessMgr)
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
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT_PASSBACK));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDC_LOGON_PWD));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_PICTURE));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_TYPE));
                    if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
                    {
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDC_FP));
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0)); // FP 1:N                        
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDC_AUTH_PWD));
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDC_CARD));
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FACE_INFO));
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE5));
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MOBILE_NUMBER));
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_IRIS_INFO));
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE_8));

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
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_PICTURE));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_TYPE));
                    if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
                    {
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDC_FP));
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0)); // 1:N
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDC_AUTH_PWD));
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDC_CARD));
                        m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDC_MOBILE_NUMBER));
                    }
                    break;
            }
            m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_STATUS));


            lsvData.Columns.Insert(0, MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL), 30, HorizontalAlignment.Center); // Check Column
            for (int i = 0; i < m_strColArray.Count; i++)
            {
                lsvData.Columns.Insert(i + 1, (string)m_strColArray[i], 100, HorizontalAlignment.Center); // Check Column
            }

            if (cbbDetail.Items.Count > 0) cbbDetail.SelectedIndex = 0;
            if (cbbCode.Items.Count > 0) cbbCode.SelectedIndex = 0;

            switch (cbbTarget.SelectedIndex)
            {
                case 0: // 사용자 조회
                    InitializeCbDetail();
                    if (SystemConfig.LogonInfo.auth.EmployeeMgr)
                    {
                        btnSendTerminal.Enabled = true;
                        btnExportToUSB.Enabled = true;
                    }

                    cbbName.Items.Clear();
                    cbbName.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                    foreach (User item in GetTargetUsers(cbbDetail.SelectedIndex))
                    {
                        cbbName.Items.Add(item.Name);
                    }
                    cbbName.SelectedIndex = 0;

                    break;
                case 1: // 방문자 조회
                    InitializeCbDetail();
                    btnSendTerminal.Enabled = false;
                    btnExportToUSB.Enabled = false;

                    cbbName.Items.Clear();
                    cbbName.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                    foreach (User item in GetTargetVisitors(cbbDetail.SelectedIndex))
                    {
                        cbbName.Items.Add(item.Name);
                    }
                    cbbName.SelectedIndex = 0;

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

            //string strBranch, strDepartment;
            //if (SystemConfig.LogonInfo.auth.mgrScope == 2) // 전체
            //{
            //}
            //else if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
            //{
            //    strBranch = string.Format("where C_Code = '{0}'", SystemConfig.LogonInfo.cOffice);
            //}
            //else // 부서
            //{
            //    strDepartment = string.Format("where C_Code = '{0}'", SystemConfig.LogonInfo.cPost);
            //}

            cbbCode.Items.Clear();
            if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL)) // Search All
            {
                cbbCode.Enabled = false;
            }
            else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH))
            {
                foreach (CodeName cn in SystemConfig.BranchInfo.GetCodeNames())
                {
                    string str = Common.GetCodeNameString(cn);
                    cbbCode.Items.Add(str);
                }
            }
            else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT))
            {
                foreach (CodeName cn in SystemConfig.DepartmentInfo.GetCodeNames())
                {
                    string str = Common.GetCodeNameString(cn);
                    cbbCode.Items.Add(str);
                }
            }
            else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSGROUP))
            {
                foreach (CodeName cn in SystemConfig.AccessInfo.GetCodeNames())
                {
                    string str = Common.GetCodeNameString(cn);
                    cbbCode.Items.Add(str);
                }
            }
            else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_AUTHORITY))
            {
                foreach (CodeName cn in SystemConfig.AuthorityInfo.GetCodeNames())
                {
                    string str = Common.GetCodeNameString(cn);
                    cbbCode.Items.Add(str);
                }
            }
            else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_CODE_TA))
            {
                foreach (CodeName cn in SystemConfig.WorkTypeInfo.GetCodeNames())
                {
                    string str = Common.GetCodeNameString(cn);
                    cbbCode.Items.Add(str);
                }
            }
            else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_CODE_MEAL))
            {
                foreach (MealType cn in SystemConfig.MealTypeInfo.GetMealTypes())
                {
                    string str = Common.GetCodeNameString(cn);
                    cbbCode.Items.Add(str);
                }
            }
            else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_CODE_PAYROLL))
            {
                foreach (CodeName cn in SystemConfig.WorkMoneyInfo.GetCodeNames())
                {
                    string str = Common.GetCodeNameString(cn);
                    cbbCode.Items.Add(str);
                }
            }
            else if (cbbDetail.Text == MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL))
            {
                //cbbCode.Items.Add(string.Format("**** : {0}", MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE)));
                foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
                {
                    cbbCode.Items.Add(string.Format("{0} : {1}", t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), t.Name));
                }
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
            else if (cbbDetail.SelectedIndex == 7) // 시급코드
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
                up_ex.iris = chkIris.Checked;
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
            if (cbbTarget.SelectedIndex == 0)
            {
                if (!SystemConfig.LogonInfo.auth.EmployeeMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_USER));
                    return;
                }
            }
            else
            {
                if (!SystemConfig.LogonInfo.auth.VisitorMgr)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_AUTHORITY), MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_VISITOR));
                    return;
                }
            }

            try
            {

                if (cbbDetail.SelectedIndex == 8) // 단말기 사용자
                    GetTerminalUser();
                else
                    SearchFromMemory();
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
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
            byte[] d_authvalue = new byte[4]; byte[] l_authvalue = new byte[4];
            byte[] d_faceidentify = new byte[4]; byte[] l_faceidentify = new byte[4];
            byte[] d_irisidentify = new byte[4]; byte[] l_irisidentify = new byte[4];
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
                    retVal = SocketManager.UDBClient.dbFetchRead("tUser a, tEmploye b", 18, strQuery,
                                "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                                "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, Common.GetLength(d_name), l_name,
                                "a.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, Common.GetLength(d_unique), l_unique,
                                "a.C_Password", UDBClient.DefColType.COL_VCHAR, d_authPwd, Common.GetLength(d_authPwd), l_authPwd,
                                "a.C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_logonPwd, Common.GetLength(d_logonPwd), l_logonPwd,
                                "a.L_AuthValue", UDBClient.DefColType.COL_LONG, d_authvalue, Common.GetLength(d_authvalue), l_authvalue,
                                "a.L_FaceIdentify", UDBClient.DefColType.COL_LONG, d_faceidentify, Common.GetLength(d_faceidentify), l_faceidentify,
                                "a.L_IrisIdentify", UDBClient.DefColType.COL_LONG, d_irisidentify, Common.GetLength(d_irisidentify), l_irisidentify,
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
                        string strTerminalPwd = Common.GetString(d_authPwd, 0, BitConverter.ToInt32(l_authPwd, 0));
                        string strLogonPwd = Common.GetString(d_logonPwd, 0, BitConverter.ToInt32(l_logonPwd, 0));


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
                            // 단말기 비밀번호
                            Array.Clear(tmpArr, 0, tmpArr.Length);
                            unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strTerminalPwd);
                            strTerminalPwd = Common.GetString(tmpArr);
                            strTerminalPwd = strTerminalPwd.Replace("\0", "");
                            // 원격 비밀번호
                            Array.Clear(tmpArr, 0, tmpArr.Length);
                            unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strLogonPwd);
                            strLogonPwd = Common.GetString(tmpArr);
                            strLogonPwd = strLogonPwd.Replace("\0", "");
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
                            strMeal = string.Format("**** : {0}", MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                        else
                            strMeal = string.Format("{0} : {1}", mt.Code, mt.Name);
                        // 시급 코드
                        strCode = Common.GetString(d_money, 0, BitConverter.ToInt32(l_money, 0));
                        cn = SystemConfig.WorkMoneyInfo.GetCodeName(strCode);
                        string strMoney = "";
                        if (string.IsNullOrEmpty(strMoney) || SystemConfig.WorkMoneyInfo == null)
                            strMoney = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                        else
                            strMoney = Common.GetCodeNameString(cn);
                        // 

                        //string strAuthValue = m_strAuthArray[BitConverter.ToInt32(d_authvalue, 0)].ToString();
                        string strAuthValue = string.Format("{0}", BitConverter.ToInt32(d_authvalue, 0));
                        string str1toN = "";
                        if (BitConverter.ToInt32(d_identify, 0) == 0)
                            str1toN = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE1);
                        else
                            str1toN = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE0);
                        // 
                        //string strAuthPwd = Common.GetString(d_authPwd, 0, BitConverter.ToInt32(l_authPwd, 0));
                        // 

                        //
                        string strCompany = Common.GetString(d_company, 0, BitConverter.ToInt32(l_company, 0));
                        string strInfo = Common.GetString(d_info, 0, BitConverter.ToInt32(l_info, 0));
                        string strTarget = Common.GetString(d_target, 0, BitConverter.ToInt32(l_target, 0));
                        string strGoal = Common.GetString(d_goal, 0, BitConverter.ToInt32(l_goal, 0));

                        if (cbbTarget.SelectedIndex == 0) // 사원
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
                            lvi.SubItems.Add(strExceptionPassback);
                            lvi.SubItems.Add(strLogonPwd);
                            lvi.SubItems.Add("");
                            lvi.SubItems.Add(DataManager.GetAuthTypeFromAuthValue(BitConverter.ToInt32(d_authvalue, 0)));
                            if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
                            {
                                lvi.SubItems.Add("");
                                lvi.SubItems.Add(str1toN);
                                lvi.SubItems.Add(strTerminalPwd);
                                lvi.SubItems.Add("");
                                lvi.SubItems.Add("");
                                string str;
                                if (BitConverter.ToInt32(d_faceidentify, 0) == 0)
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE6);
                                else
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE5);
                                lvi.SubItems.Add(str);
                                if (BitConverter.ToInt32(d_irisidentify, 0) == 0)
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE8);
                                else
                                    str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE7);
                                lvi.SubItems.Add(str);

                                lvi.SubItems.Add("");
                            }
                            lsvData.Items.Add(lvi);

                        }
                        else // 방문객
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
                            lvi.SubItems.Add("");
                            lvi.SubItems.Add(DataManager.GetAuthTypeFromAuthValue(BitConverter.ToInt32(d_authvalue, 0)));
                            if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
                            {
                                lvi.SubItems.Add("");
                                lvi.SubItems.Add(str1toN);
                                lvi.SubItems.Add(strTerminalPwd);
                                lvi.SubItems.Add("");
                                lvi.SubItems.Add("");
                            }
                            lsvData.Items.Add(lvi);
                        }
                        nItem++;
                        //lsvData.EnsureVisible(nItem);
                        WaitDialog.Message(Global.strProcessing, nItem, nTotalCount);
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
                int idxID, idxFP, idxCard, idxFace = 21, idxMobile, idxIris = 24;

                if (cbbTarget.SelectedIndex == 0)
                {
                    idxID = (int)TNU.USERID;
                    idxFP = (int)TNU.AUTH_FP;
                    idxCard = (int)TNU.AUTH_CARD;
                    idxFace = (int)TNU.AUTH_FACE;
                    idxIris = (int)TNU.AUTH_IRIS;
                    idxMobile = (int)TNU.MOBILENUMBER;
                }
                else
                {
                    idxID = (int)TNV.USERID;
                    idxFP = (int)TNV.AUTH_FP;
                    idxCard = (int)TNV.AUTH_CARD;
                    idxMobile = (int)TNV.MOBILENUMBER;

                }

                string strCard;
                byte[] d_card = new byte[SIZE.CARDNUM + 1]; byte[] l_card = new byte[4];
                byte[] d_textfir = new byte[SIZE.FINGER + 1]; byte[] l_textfir = new byte[4];

                int nCount = lsvData.Items.Count;
                for (nItem = 0; nItem < nCount; nItem++)
                {
                    //System.Diagnostics.Trace.WriteLine("지문");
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

                    //System.Diagnostics.Trace.WriteLine("카드");
                    // 카드(구분은 ':')
                    strCard = "";
                    strQuery = string.Format("where L_UID = {0}", lsvData.Items[nItem].SubItems[idxID].Text);
                    try
                    {
                        retVal = SocketManager.UDBClient.dbFetchRead("iUserCard", 1, strQuery,
                            "C_CardNum", UDBClient.DefColType.COL_VCHAR, d_card, d_card.Length, l_card);

                        string strPattern = @"^[a-zA-Z0-9]*$";
                        while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            //memset(d_card, 0x00, sizeof(d_card)); l_card = 0;
                            retVal = SocketManager.UDBClient.dbFetchGet();
                            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                string strCardNo = Common.GetString(d_card, 0, BitConverter.ToInt32(l_card, 0)).Replace("\0", "");
                                bool isMatch = System.Text.RegularExpressions.Regex.IsMatch(strCardNo, strPattern);
                                if (isMatch)
                                {
                                    strCard += strCardNo;
                                    strCard += ":";
                                }
                                else
                                    log.Info(string.Format("[SearchUserDataFm] Invalid card value : {0}, User ID :{1}", strCardNo, lsvData.Items[nItem].SubItems[idxID].Text));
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

                    //System.Diagnostics.Trace.WriteLine("얼굴");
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

                    //System.Diagnostics.Trace.WriteLine("모바일카드");
                    //
                    byte[] d_mobilePhone = new byte[SIZE.MOBILEPHONE]; byte[] l_mobilePhone = new byte[4];
                    byte[] d_countryCode = new byte[4]; byte[] l_countryCode = new byte[4];
                    strQuery = string.Format("where L_UID = {0}", lsvData.Items[nItem].SubItems[idxID].Text);
                    string strMobilePhone = "";
                    retVal = SocketManager.UDBClient.dbRecordRead("iUserMobileKey", 2, strQuery,
                        "C_CountryCode", UDBClient.DefColType.COL_CHAR, d_countryCode, d_countryCode.Length, l_countryCode,
                        "C_MobilePhone", UDBClient.DefColType.COL_CHAR, d_mobilePhone, d_mobilePhone.Length, l_mobilePhone);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strMobilePhone = Common.GetString(d_countryCode, 0, (int)BitConverter.ToInt32(l_countryCode, 0));
                        string strCountryCode = Common.GetString(d_mobilePhone, 0, (int)BitConverter.ToInt32(l_mobilePhone, 0));
                        //Encode_Face = Convert.ToBase64String(encbuff);
                    }
                    lsvData.Items[nItem].SubItems[idxMobile].Text = strMobilePhone;

                    //홍채데이터 Base64인코딩
                    byte[] d_iris = new byte[SIZE.IRIS]; byte[] l_iris = new byte[4];
                    string Encode_Iris = "";
                    strQuery = string.Format("where L_UID = {0}", lsvData.Items[nItem].SubItems[idxID].Text);
                    retVal = SocketManager.UDBClient.dbRecordRead("iUserIris", 1, strQuery,
                        "B_Iris", UDBClient.DefColType.COL_LVBINARY, d_iris, d_iris.Length, l_iris);
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        Encode_Iris = Convert.ToBase64String(d_iris);
                    }
                    lsvData.Items[nItem].SubItems[idxIris].Text = Encode_Iris;


                    WaitDialog.Message(MultiLanguage.GetText(MultiLanUnique.TDS_AUTHENTICATION_MODE), nItem, nCount);
                }
            }

            lsvData.EndUpdate();

        }

        private List<User> GetTargetUsers(int detail)
        {
            string code = "";
            string strVal = "";
            string strLinq = "";
            int nAuthValue = 0;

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
                up_ex.iris = chkIris.Checked;
                up_ex.mobilekey = chkMobileKey.Checked;

                nAuthValue = GetAuthValue(up, up_ex);
            }

            List<User> users = SystemConfig.UserInfo.GetUsers(0, 0, nAuthValue);
            Dictionary<int, Employee> emps = SystemConfig.EmployeeInfo.GetEmployees();
            List<Visitor> visitors = SystemConfig.VisitorInfo.GetVisitors();

            List<User> targets = new List<User>();

            if (detail == 0) // 전체
            {
                targets = (from user in users where user.Type == 0 orderby user.ID select user).ToList();
            }
            else if (detail == 1) // 사업장
            {
                code = cbbCode.Text;
                strVal = code.Remove(Common.GetCodeSize(code), code.Length - Common.GetCodeSize(code));
                //targets = (from user in users from emp in emps where emp.Office == strVal && user.ID == emp.ID orderby user.ID select user).ToList();
                targets = (from user in users from emp in emps where emp.Value.Office == strVal && user.ID == emp.Key orderby user.ID select user).ToList();
            }
            else if (detail == 2) // 부서
            {
                code = cbbCode.Text;
                strVal = code.Remove(Common.GetCodeSize(code), code.Length - Common.GetCodeSize(code));
                //targets = (from user in users from emp in emps where emp.Post == strVal && user.ID == emp.ID orderby user.ID select user).ToList();
                targets = (from user in users from emp in emps where emp.Value.Post == strVal && user.ID == emp.Key orderby user.ID select user).ToList();
            }
            else if (detail == 3) // 출입그룹
            {
                code = cbbCode.Text;
                strVal = code.Remove(Common.GetCodeSize(code), code.Length - Common.GetCodeSize(code));
                //targets = (from user in users from emp in emps where user.AccessGroup == strVal && user.ID == emp.ID orderby user.ID select user).ToList();
                targets = (from user in users from emp in emps where user.AccessGroup == strVal && user.ID == emp.Key orderby user.ID select user).ToList();
            }
            else if (detail == 4) // 권한
            {
                code = cbbCode.Text;
                strVal = code.Remove(Common.GetCodeSize(code), code.Length - Common.GetCodeSize(code));
                //targets = (from user in users from emp in emps where emp.Authority == strVal && user.ID == emp.ID orderby user.ID select user).ToList();
                targets = (from user in users from emp in emps where emp.Value.Authority == strVal && user.ID == emp.Key orderby user.ID select user).ToList();
            }
            else if (detail == 5) // 근태
            {
                code = cbbCode.Text;
                strVal = code.Remove(Common.GetCodeSize(code), code.Length - Common.GetCodeSize(code));
                //targets = (from user in users from emp in emps where emp.Work == strVal && user.ID == emp.ID orderby user.ID select user).ToList();
                targets = (from user in users from emp in emps where emp.Value.Work == strVal && user.ID == emp.Key orderby user.ID select user).ToList();
            }
            else if (detail == 6) // 식수
            {
                code = cbbCode.Text;
                strVal = code.Remove(Common.GetCodeSize(code), code.Length - Common.GetCodeSize(code));
                //targets = (from user in users from emp in emps where emp.Meal == strVal && user.ID == emp.ID orderby user.ID select user).ToList();
                targets = (from user in users from emp in emps where emp.Value.Meal == strVal && user.ID == emp.Key orderby user.ID select user).ToList();
            }
            else if (detail == 7) // 시급
            {
                code = cbbCode.Text;
                strVal = code.Remove(Common.GetCodeSize(code), code.Length - Common.GetCodeSize(code));
                //targets = (from user in users from emp in emps where emp.Money == strVal && user.ID == emp.ID orderby user.ID select user).ToList();
                targets = (from user in users from emp in emps where emp.Value.Money == strVal && user.ID == emp.Key orderby user.ID select user).ToList();
            }
            return targets;
        }

        private List<User> GetTargetVisitors(int detail)
        {
            string code = "";
            string strVal = "";
            string strLinq = "";

            int nAuthValue = 0;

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
                up_ex.iris = chkIris.Checked;
                up_ex.mobilekey = chkMobileKey.Checked;

                nAuthValue = GetAuthValue(up, up_ex);
            }

            List<User> users = SystemConfig.UserInfo.GetUsers(1, 0, nAuthValue);
            Dictionary<int, Employee> emps = SystemConfig.EmployeeInfo.GetEmployees();
            List<Visitor> visitors = SystemConfig.VisitorInfo.GetVisitors();

            List<User> targets = new List<User>();

            if (detail == 0) // 전체
                targets = (from user in users where user.Type == 1 orderby user.ID select user).ToList();
            else if (detail == 1) // 사업장
            {
                code = cbbCode.Text;
                strVal = code.Remove(Common.GetCodeSize(code), code.Length - Common.GetCodeSize(code));
                targets = (from user in users from vst in visitors where vst.Office == strVal && user.ID == vst.ID orderby user.ID select user).ToList();
            }
            else if (detail == 2) // 부서
            {
                code = cbbCode.Text;
                strVal = code.Remove(Common.GetCodeSize(code), code.Length - Common.GetCodeSize(code));
                targets = (from user in users from vst in visitors where vst.Post == strVal && user.ID == vst.ID orderby user.ID select user).ToList();
            }
            else if (detail == 3) // 출입그룹
            {
                code = cbbCode.Text;
                strVal = code.Remove(Common.GetCodeSize(code), code.Length - Common.GetCodeSize(code));
                //targets = (from user in users from emp in emps where user.AccessGroup == strVal && user.ID == emp.ID orderby user.ID select user).ToList();
                targets = (from user in users from emp in emps where user.AccessGroup == strVal && user.ID == emp.Key orderby user.ID select user).ToList();
            }

            return targets;
        }

        private void GetUserAuthData(int type)
        {
            /*
            for(int i = 0; i < 80000; i++)
            {
                UserPicture up = new UserPicture();
                SystemConfig.UserPictureInfo.Add(up);
            }
            */
            //SystemConfig.UserPictureInfo.Clear();
            /*
              if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
              {
                  // 인증 수단을 가져온다.
                  string strQuery;
                  strQuery = string.Format("where a.L_Type = {0} and a.L_ID = b.L_UID", cbbTarget.SelectedIndex);
                  if (SystemConfig.LogonInfo.auth.mgrScope == 2) // 전체
                      strQuery = string.Format("where a.L_Type = {0} and a.L_ID = b.L_UID", cbbTarget.SelectedIndex);
                  else if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
                      strQuery = string.Format("where a.L_Type = {0} and a.L_ID = b.L_UID and b.C_Office = '{1}'", Global.USER_EMPLOYE, SystemConfig.LogonInfo.cOffice);
                  else // 부서
                      strQuery = string.Format("where a.L_Type = {0} and a.L_ID = b.L_UID and b.C_Post = '{1}'", Global.USER_EMPLOYE, SystemConfig.LogonInfo.cPost);

                  switch (cbbTarget.SelectedIndex)
                  {
                      case 0: // User
                          MakeSearchCondition_User(ref strQuery);
                          break;
                      case 1: // 방문객
                          MakeSearchCondition_Visitor(ref strQuery);
                          break;
                  }
                  DBFunction dbFunc = new DBFunction();
                  dbFunc.GetUserFingerList(SocketManager.UDBClient, strQuery);
                  dbFunc.GetUserPictuerList(SocketManager.UDBClient, strQuery);
                  dbFunc.GetUserFaceList(SocketManager.UDBClient, strQuery);
              }
              */
            byte[] len = new byte[4];
            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
            byte[] d_picture = new byte[SIZE.PICTURE_BUFF]; byte[] l_picture = new byte[4];
            byte[] d_iswidechar = new byte[4]; byte[] l_iswidechar = new byte[4];
            byte[] d_textfir = new byte[SIZE.FINGER + 1]; byte[] l_textfir = new byte[4];
            byte[] d_Face1toN = new byte[4]; byte[] l_Face1toN = new byte[4];
            byte[] d_faceA = new byte[SIZE.FACE]; byte[] l_faceA = new byte[4];
            byte[] d_Iris1toN = new byte[4]; byte[] l_Iris1toN = new byte[4];
            byte[] d_iris = new byte[SIZE.IRIS]; byte[] l_iris = new byte[4];

            /*
            List<UserFinger> usrFinger = new List<UserFinger>();
            List<UserFace> usrFace = new List<UserFace>();
            List<UserPicture> usrPicture = new List<UserPicture>();
            */

            //SystemConfig.UserFingerInfo.Clear();
            //SystemConfig.UserFaceInfo.Clear();
            //SystemConfig.UserPictureInfo.Clear();

            if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
            {
                string strQuery = "";
                string strTable = "";
                if (type == 0)
                {
                    MakeSearchCondition_User(ref strQuery);
                    strTable = "((((tEmploye a left outer join tUser b on a.L_UID=b.L_ID) left outer join iUserFinger c on a.L_UID = c.L_UID) left outer join iUserFace d on a.L_UID=d.L_UID) left outer join iUserIris f on a.L_UID=f.L_UID) left outer join iUserPicture e on a.L_UID=e.L_UID";
                }
                else
                {
                    MakeSearchCondition_Visitor(ref strQuery);
                    strTable = "((((tVisitor a left outer join tUser b on a.L_UID=b.L_ID) left outer join iUserFinger c on a.L_UID = c.L_UID) left outer join iUserFace d on a.L_UID=d.L_UID) left outer join iUserIris d on a.L_UID=f.L_UID) left outer join iUserPicture e on a.L_UID=e.L_UID";
                }

                byte retVal = SocketManager.UDBClient.dbFetchRead(strTable, 6, strQuery,
                    "a.L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                    "c.L_isWideChar", UDBClient.DefColType.COL_LONG, d_iswidechar, d_iswidechar.Length, len,
                    "c.B_textFIR", UDBClient.DefColType.COL_LVBINARY, d_textfir, d_textfir.Length, l_textfir,
                    "d.B_Face", UDBClient.DefColType.COL_LVBINARY, d_faceA, d_faceA.Length, l_faceA,
                    "f.B_Iris", UDBClient.DefColType.COL_LVBINARY, d_iris, d_iris.Length, l_iris,
                    "e.B_Picture", UDBClient.DefColType.COL_LVBINARY, d_picture, d_picture.Length, l_picture
                    );

                int nCount = 0;
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {

                        // 지문정보
                        if (BitConverter.ToInt32(l_textfir, 0) > 0)
                        {
                            UserFinger ufp = new UserFinger();
                            ufp.ID = BitConverter.ToInt32(d_id, 0);
                            ufp.IsWideChar = BitConverter.ToInt32(d_iswidechar, 0);
                            ufp.strTextFIR = Common.GetString(d_textfir, 0, BitConverter.ToInt32(l_textfir, 0));
                            //SystemConfig.UserFingerInfo.Add(ufp);
                        }

                        // 얼굴정보
                        if (BitConverter.ToInt32(l_faceA, 0) > 0)
                        {
                            UserFace uf = new UserFace();
                            uf.ID = BitConverter.ToInt32(d_id, 0);
                            Common.memcpy(uf.Face, 0, d_faceA, 0, BitConverter.ToInt32(l_faceA, 0));
                            //SystemConfig.UserFaceInfo.Add(uf);
                        }
                        // 홍채정보
                        if (BitConverter.ToInt32(l_iris, 0) > 0)
                        {
                            UserIris uf = new UserIris();
                            uf.ID = BitConverter.ToInt32(d_id, 0);
                            Common.memcpy(uf.Iris, 0, d_iris, 0, BitConverter.ToInt32(l_iris, 0));
                            //SystemConfig.UserIrisInfo.Add(uf);
                        }
                        // 사진정보
                        if (BitConverter.ToInt32(l_picture, 0) > 0)
                        {
                            UserPicture up = new UserPicture();
                            up.ID = BitConverter.ToInt32(d_id, 0);
                            Common.memcpy(up.Picture, 0, d_picture, 0, BitConverter.ToInt32(l_picture, 0));
                            //SystemConfig.UserPictureInfo.Add(up);
                        }
                    }
                    Array.Clear(d_textfir, 0, d_textfir.Length); Array.Clear(l_textfir, 0, l_textfir.Length);
                    Array.Clear(d_faceA, 0, d_faceA.Length); Array.Clear(l_faceA, 0, l_faceA.Length);
                    Array.Clear(d_iris, 0, d_iris.Length); Array.Clear(l_iris, 0, l_iris.Length);
                    Array.Clear(d_picture, 0, d_picture.Length); Array.Clear(l_picture, 0, l_picture.Length);
                    nCount++;
                    System.Diagnostics.Trace.WriteLine(nCount);
                }
                SocketManager.UDBClient.dbFetchEnd();
            }
        }

        private void SearchFromMemory()
        {
            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            int type = cbbTarget.SelectedIndex;
            int detail = cbbDetail.SelectedIndex;
            int nTotalCount = 0;

            lsvData.Items.Clear();
            //GetUserAuthData(type);

            List<User> targets;
            if (type == 0)
                targets = GetTargetUsers(detail);
            else
                targets = GetTargetVisitors(detail);

            nTotalCount = targets.Count;

            int nItem = 0;
            lsvData.BeginUpdate();

            foreach (User user in targets)
            {
                AddUserList(user);

                nItem++;
                WaitDialog.Message(Global.strProcessing, nItem, nTotalCount);

                //if (nItem % 1000 == 0)
                    Application.DoEvents();
            }

            lsvData.EndUpdate();

            WaitDialog.Close();
            lblStatus.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDF_RESULT_SEARCH), lsvData.Items.Count);
        }

        private void AddUserList(User user, string status = "")
        {
            if (cbbName.SelectedIndex != 0 && !string.IsNullOrEmpty(cbbName.Text) && user.Name.ToUpper().IndexOf(cbbName.Text.ToUpper()) < 0 || (cbbName.Text == "" && !string.IsNullOrEmpty(user.Name))) return;

            string strID = user.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
            string strName = user.Name;
            string strUnique = user.Unique;
            string strAccess = Common.GetCodeNameString(SystemConfig.AccessInfo, user.AccessGroup);// Common.GetCodeNameString(SystemConfig.AccessInfo.GetCodeName(Common.GetString(d_access, 0, BitConverter.ToInt32(l_access, 0))));
            string strExceptionPassback = user.ExceptPassback == 0 ? "N" : "Y";// BitConverter.ToInt32(d_exceptpassback, 0) == 0 ? "N" : "Y";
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
            string strLogonPwd = user.RemotePW;// Common.GetString(d_logonPwd, 0, BitConverter.ToInt32(l_logonPwd, 0));

            string strPicture = "N";
            string strQuery = string.Format("where L_UID={0}", user.ID);
            int nCount = 0;
            byte retVal = SocketManager.UDBClient.dbGetRecordCount("iUserPicture", strQuery, ref nCount);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                if (nCount > 0) strPicture = "Y";
            }


            ListViewItem lvi = new ListViewItem();
            if (cbbTarget.SelectedIndex == 0)
            {
                string strBranch = "";
                string strDept = "";
                string strStaff = "";
                string strAuthority = "";
                string strWorkType = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                string strMeal = string.Format("**** : {0}", MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                string strMoney = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));

                Employee emp = SystemConfig.EmployeeInfo.GetEmployee(user.ID);
                if (emp != null)
                {
                    strBranch = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(emp.Office));
                    strDept = Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(emp.Post));
                    strStaff = Common.GetCodeNameString(SystemConfig.StaffInfo.GetCodeName(emp.Staff));
                    strAuthority = Common.GetCodeNameString(SystemConfig.AuthorityInfo.GetCodeName(emp.Authority));

                    // 근태 코드                    
                    string strCode = emp.Work;// Common.GetString(d_work, 0, BitConverter.ToInt32(l_work, 0));
                    CodeName cn = SystemConfig.WorkTypeInfo.GetCodeName(strCode);
                    if (cn == null)
                        strWorkType = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                    else
                        strWorkType = Common.GetCodeNameString(cn);
                    // 식수 코드
                    strCode = emp.Meal;// Common.GetString(d_meal, 0, BitConverter.ToInt32(l_meal, 0));
                    MealType mt = SystemConfig.MealTypeInfo.GetMealType(strCode);
                    if (mt == null)
                        strMeal = string.Format("**** : {0}", MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                    else
                        strMeal = string.Format("{0} : {1}", mt.Code, mt.Name);
                    // 시급 코드
                    strCode = emp.Money;// Common.GetString(d_money, 0, BitConverter.ToInt32(l_money, 0));
                    cn = SystemConfig.WorkMoneyInfo.GetCodeName(strCode);
                    if (string.IsNullOrEmpty(strMoney) || SystemConfig.WorkMoneyInfo == null)
                        strMoney = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE));
                    else
                        strMoney = Common.GetCodeNameString(cn);
                }

                lvi.SubItems.Add(strID);
                lvi.SubItems.Add(strName);
                lvi.SubItems.Add(strUnique);
                lvi.SubItems.Add(strBranch);
                lvi.SubItems.Add(strDept);
                lvi.SubItems.Add(strStaff);
                lvi.SubItems.Add(strAuthority);
                lvi.SubItems.Add(strAccess);
                lvi.SubItems.Add(strWorkType);
                lvi.SubItems.Add(strMeal);  //by cider 
                lvi.SubItems.Add(strMoney);
                lvi.SubItems.Add(strExceptionPassback);
                lvi.SubItems.Add(strLogonPwd);
                lvi.SubItems.Add(strPicture); // 사진
                lvi.SubItems.Add(DataManager.GetAuthTypeFromAuthValue(user.AuthValue));

                if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
                {
                    // 지문 데이터
                    lvi.SubItems.Add(user.FingerCount > 0 ? "Y" : "N"); // Fingerprint                    
                    // 지문 1:N?
                    lvi.SubItems.Add(str1toN);
                    // 단말기 인증 비번
                    lvi.SubItems.Add(strAuthPwd);
                    // 카드 데이터
                    DBFunction dbFunc = new DBFunction();
                    List<UserCard> cards = dbFunc.GetUserCard(user.ID); // SystemConfig.UserCardInfo.GetUserCardList(user.ID);
                    string strCard = "";
                    foreach (var r in cards) { strCard += r.CardNum; strCard += ":"; }
                    lvi.SubItems.Add(strCard);
                    // 얼굴 데이터                                        
                    lvi.SubItems.Add(user.FaceCount > 0 ? "Y" : "N"); // 얼굴
                    // 얼굴 1:N?
                    string str;
                    if (user.FaceIdentify == 0)
                        str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE6);
                    else
                        str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE5);
                    lvi.SubItems.Add(str);
                    // 모바일번호
                    UserMobileKey usrMobile = new DBFunction().GetUserMobileKey(user.ID);
                    if (usrMobile == null) lvi.SubItems.Add("");
                    else lvi.SubItems.Add(usrMobile.MobilePhone);
                    // 홍채 데이터                                        
                    lvi.SubItems.Add(user.IrisCount > 0 ? "Y" : "N"); // 홍채
                    // 홍채 1:N?
                    if (user.IrisIdentify == 0)
                        str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE8);
                    else
                        str = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE7);
                    lvi.SubItems.Add(str);

                }
                lvi.SubItems.Add(status);
                if (!string.IsNullOrEmpty(status))
                    lvi.ForeColor = Color.DarkRed;

            }
            else
            {
                string strCompany = "";
                string strBranch = "";
                string strDept = "";
                string strInfo = "";
                string strTarget = "";
                string strGoal = "";

                Visitor vst = SystemConfig.VisitorInfo.GetVisitor(user.ID);
                if (vst != null)
                {
                    strCompany = vst.Company;// Common.GetString(d_company, 0, BitConverter.ToInt32(l_company, 0));
                    strBranch = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(vst.Office));
                    strDept = Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(vst.Post));
                    strInfo = vst.Info;// Common.GetString(d_info, 0, BitConverter.ToInt32(l_info, 0));
                    strTarget = vst.Target;// Common.GetString(d_target, 0, BitConverter.ToInt32(l_target, 0));
                    strGoal = vst.Goal;// Common.GetString(d_goal, 0, BitConverter.ToInt32(l_goal, 0));
                }
                else
                    status = MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG101);
                //ListViewItem lvi = new ListViewItem();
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
                lvi.SubItems.Add(strPicture); // 사진
                lvi.SubItems.Add(DataManager.GetAuthTypeFromAuthValue(user.AuthValue));
                if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
                {
                    lvi.SubItems.Add(user.FingerCount > 0 ? "Y" : "N"); // Fingerprint        
                    lvi.SubItems.Add(str1toN);
                    lvi.SubItems.Add(strAuthPwd);

                    DBFunction dbFunc = new DBFunction();
                    List<UserCard> cards = dbFunc.GetUserCard(user.ID); // SystemConfig.UserCardInfo.GetUserCardList(user.ID);
                    string strCard = "";
                    foreach (var r in cards)
                    {
                        strCard += r.CardNum;
                        strCard += ":";
                    }
                    lvi.SubItems.Add(strCard); // Card
                    // 모바일번호
                    UserMobileKey usrMobile = new DBFunction().GetUserMobileKey(user.ID);
                    if (usrMobile == null) lvi.SubItems.Add("");
                    else lvi.SubItems.Add(usrMobile.MobilePhone);

                }
                lvi.SubItems.Add(status);
                if (!string.IsNullOrEmpty(status))
                    lvi.ForeColor = Color.DarkRed;
            }

            lsvData.Items.Add(lvi);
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

                        SystemConfig.UserInfo.Remove(nID);
                        SystemConfig.EmployeeInfo.Remove(nID);
                        //SystemConfig.UserCardInfo.Remove(nID);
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

                        SystemConfig.UserInfo.Remove(nID);
                        SystemConfig.VisitorInfo.Remove(nID);
                        //SystemConfig.UserCardInfo.Remove(nID);
                    }
                    else
                    {
                        bResult = false;
                        break;
                    }
                }
            }

            if (bResult)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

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
            sfd.FileName = string.Format("User_{0}.csv", DateTime.Now.ToString("yyyyMMdd"));
            if (sfd.ShowDialog(this) == DialogResult.Cancel) return;

            if (sfd.FileName.EndsWith("csv") == false)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_FORMAT));
                return;
            }

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            SaveTextFile(sfd.FileName, 1, true);

            WaitDialog.Close();

        }

        public void SaveTextFile(string path, int startColIdx, bool ignoreCheckBox)
        {
            System.IO.StreamWriter OutPut = null;
            try
            {
                Encoding encode = null;
                if (SystemConfig.RemoteConfig.General.Language == 1)
                    encode = System.Text.Encoding.GetEncoding("ks_c_5601-1987"); // code : 949
                else if (SystemConfig.RemoteConfig.General.Language == 2)
                    encode = System.Text.Encoding.GetEncoding("shift_jis"); // code : 932 System.Text.Encoding.UTF8;
                else
                    encode = Encoding.Default;

                OutPut = new System.IO.StreamWriter(new System.IO.FileStream(@path, System.IO.FileMode.Create), encode);

                string[] headers = lsvData.Columns.OfType<ColumnHeader>().Select(header => header.Text.Trim().ToLower()).ToArray();
                string[][] items;
                //if (!ignoreCheckBox && CheckBoxes)
                //{
                items = lsvData.CheckedItems.OfType<ListViewItem>().Select(lvi => lvi.SubItems.OfType<ListViewItem.ListViewSubItem>()
                                   .Select(si => si.Text).ToArray()).ToArray();
                //}
                //else
                //{
                //items = lsvData.Items.OfType<ListViewItem>().Select(lvi => lvi.SubItems.OfType<ListViewItem.ListViewSubItem>()
                //                   .Select(si => si.Text).ToArray()).ToArray();
                //}

                string strHeader = string.Join(",", headers, startColIdx, headers.Length - startColIdx);
                OutPut.WriteLine(strHeader);
                OutPut.Close();
                OutPut.Dispose();

                string strRow = "";
                OutPut = new System.IO.StreamWriter(new System.IO.FileStream(@path, System.IO.FileMode.Append), encode);
                int nCount = 0;
                foreach (string[] item in items)
                {
                    if (SystemConfig.ServerConfig.Gerneral.authdata == 1)
                    {
                        string strTextFIR = "";
                        string strFace = "";
                        string strIris = "";
                        string strPicture = "";


                        if (((cbbTarget.SelectedIndex == 0) && (item[(int)TNU.AUTH_FP] == "Y" || item[(int)TNU.AUTH_FACE] == "Y" || item[(int)TNU.AUTH_IRIS] == "Y" || item[(int)TNU.PICTURE] == "Y"))
                            || ((cbbTarget.SelectedIndex == 1 && (item[(int)TNV.AUTH_FP] == "Y" || item[(int)TNV.PICTURE] == "Y"))))
                        {// 지문, 얼굴, 홍채 사진 정보를 가져온다.
                            Array.Clear(len, 0, 4);
                            Array.Clear(d_picture, 0, SIZE.PICTURE_BUFF); Array.Clear(l_picture, 0, 4);
                            Array.Clear(d_iswidechar, 0, 4); Array.Clear(l_iswidechar, 0, 4);
                            Array.Clear(d_textfir, 0, SIZE.FINGER + 1); Array.Clear(l_textfir, 0, 4);
                            Array.Clear(d_faceA, 0, SIZE.FACE); Array.Clear(l_faceA, 0, 4);
                            Array.Clear(d_iris, 0, SIZE.IRIS); Array.Clear(l_iris, 0, 4);

                            string strQuery = string.Format("where a.L_ID={0}", item[1]);
                            byte retVal = SocketManager.UDBClient.dbRecordRead("((((tuser a left outer join tEmploye b on a.L_ID=b.L_UID) left outer join iUserFinger c on a.L_ID = c.L_UID) left outer join iUserFace d on a.L_ID=d.L_UID) left outer join iUserIris f on a.L_ID=f.L_UID) left outer join iUserPicture e on a.L_ID=e.L_UID", 5, strQuery,
                                "c.L_isWideChar", UDBClient.DefColType.COL_LONG, d_iswidechar, d_iswidechar.Length, len,
                                "c.B_textFIR", UDBClient.DefColType.COL_LVBINARY, d_textfir, d_textfir.Length, l_textfir,
                                "d.B_Face", UDBClient.DefColType.COL_LVBINARY, d_faceA, d_faceA.Length, l_faceA,
                                "f.B_Iris", UDBClient.DefColType.COL_LVBINARY, d_iris, d_iris.Length, l_iris,
                                "B_Picture", UDBClient.DefColType.COL_LVBINARY, d_picture, d_picture.Length, l_picture
                                );

                            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                //System.IO.me MemoryMappedFile

                                /*
                                UserFinger finger = SystemConfig.UserFingerInfo.GetUserFinger(user.ID);
                                if(finger != null) strTextFIR = finger.strTextFIR;//Common.GetString(d_textfir, 0, BitConverter.ToInt32(l_textfir, 0));
                                */
                                // 지문데이터
                                if (BitConverter.ToInt32(l_textfir, 0) > 0)
                                    strTextFIR = Common.GetString(d_textfir, 0, BitConverter.ToInt32(l_textfir, 0));
                                //얼굴데이터 Base64인코딩
                                if (BitConverter.ToInt32(l_faceA, 0) > 0)
                                    strFace = Convert.ToBase64String(d_faceA, 0, BitConverter.ToInt32(l_faceA, 0));
                                //홍채데이터 Base64인코딩
                                if (BitConverter.ToInt32(l_iris, 0) > 0)
                                    strIris = Convert.ToBase64String(d_iris, 0, BitConverter.ToInt32(l_iris, 0));
                                //사진데이터 Base64인코딩
                                if (BitConverter.ToInt32(l_picture, 0) > 0)
                                    strPicture = Convert.ToBase64String(d_picture, 0, BitConverter.ToInt32(l_picture, 0));
                            }
                        }
                        if (cbbTarget.SelectedIndex == 0)
                        {
                            item[(int)TNU.AUTH_FP] = strTextFIR;
                            item[(int)TNU.AUTH_FACE] = strFace;
                            item[(int)TNU.AUTH_IRIS] = strIris;
                            item[(int)TNU.PICTURE] = strPicture;
                        }
                        else if (cbbTarget.SelectedIndex == 1)
                        {
                            item[(int)TNV.AUTH_FP] = strTextFIR;
                            item[(int)TNV.PICTURE] = strPicture;
                        }
                    }

                    strRow += string.Join(",", item, startColIdx, headers.Length - startColIdx) + Environment.NewLine;
                    nCount++;
                    if (strRow.Length > 10000)
                    {
                        OutPut.Write(strRow);
                        strRow = "";
                    }
                    WaitDialog.Message(MultiLanguage.GetText(MultiLanUnique.TDS_COPYING_TOFILE), nCount, items.Length);
                    Array.Clear(item, 0, item.Length);
                }
                strRow = strRow.TrimEnd('\r', '\n');
                OutPut.Write(strRow);

                OutPut.Close();
                OutPut = null;
            }
            catch (Exception ex) { log.Error(ex); }
            finally
            {
                if (OutPut != null)
                    OutPut.Close();
            }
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
            if (lsvData.CheckedItems.Count < 1)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            SyncTerminalFm dlg = new SyncTerminalFm();
            dlg.m_SelectList = lsvData.CheckedItems.Cast<ListViewItem>().Select(item => item.SubItems[1].Text).ToList();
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
                chkIris.Checked = false;
                chkMobileKey.Checked = false;

                chkFP.Enabled = false;
                chkFpCard.Enabled = false;
                chkPW.Enabled = false;
                chkCard.Enabled = false;
                chkFace.Enabled = false;
                chkIris.Enabled = false;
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
                chkIris.Enabled = true;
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

        private void SearchUserDataFm_Move(object sender, EventArgs e)
        {
            Global.ParentDlgPoint = PointToScreen(this.Location);
        }

        private void SearchUserDataFm_Resize(object sender, EventArgs e)
        {
            Global.ParentDlgSize = this.Size;
        }

        #region 단말기 사용자 가져오기
        private readonly object _syncReceivedLock = new object();
        int m_upcount, m_upbase;
        int m_TerminalID;

        private void GetTerminalUser()
        {
            if (cbbCode.SelectedIndex < 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_PLEASEWAIT);

            lsvData.Items.Clear();

            m_upbase = 0;
            m_upcount = 0;

            m_TerminalID = Convert.ToInt32(Common.GetCode(cbbCode.Text));

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK; //0x21;
            ph.Command = (byte)SocketManager.CMD.SEND_USER3;
            ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
            ph.TerminalID = m_TerminalID;
            ph.Param3[0] = 0x03; // Get Count
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

            this.SafeInvoke(l => timer_event.Start());
        }


        private void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            lock (_syncReceivedLock)
            {
                PACKET_HEADER bh = e.PacketHeader;
                byte[] exBuff = e.ExtraData == null ? null : (byte[])e.ExtraData.Clone();

                if (bh.Command == (byte)SocketManager.CMD.SEND_USER3_FACE)
                {
                    //this.SafeInvoke(l => timer_event.Stop());
                    //this.SafeInvoke(l => GetUserFaceData(bh, e.ExtraData));
                }
                else if (bh.Command == (byte)SocketManager.CMD.SEND_USER3)
                {
                    this.SafeInvoke(l => timer_event.Stop());
                    switch (bh.Param3[0]) // Sub Parameter
                    {
                        case 0x01: // Add User
                            break;
                        case 0x02: // Delete User
                            //this.SafeInvoke(l => DeleteUser(bh));
                            break;
                        case 0x03: // Get User Count
                            this.SafeInvoke(l => GetUserCount(bh));
                            break;
                        case 0x04: // Get User Info
                            this.SafeInvoke(l => GetUserInfo(bh, e.ExtraData));
                            break;
                        //case 0x06: // Get User Data
                        //    this.SafeInvoke(l => GetUserData(bh, e.ExtraData));
                        //    break;
                    }
                }
            }
        }

        private void GetUserCount(PACKET_HEADER bh)
        {
            m_upcount = bh.Param2;
            if (bh.ErrorCode[0] == '0')
            {
                if (m_upcount > m_upbase)
                {
                    bh = new PACKET_HEADER();
                    bh.Start = SocketManager.START_MARK; //0x21;
                    bh.Command = (byte)SocketManager.CMD.SEND_USER3;
                    bh.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
                    bh.TerminalID = m_TerminalID;
                    bh.Param1 = m_upbase;
                    if ((m_upcount - m_upbase) > SIZE.MAX_USERUPCOUNT)
                        bh.Param2 = SIZE.MAX_USERUPCOUNT;
                    else
                        bh.Param2 = m_upcount - m_upbase;
                    bh.Param3[0] = 0x04; // Get User Info
                    bh.ExtraDataLen = 0;
                    bh.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(bh));
                    bh.ExtraCheckSum = 0;
                    SocketManager.Client.SendMessage(DataManager.StructToByte(bh), false);

                    timer_event.Start();
                }
                else
                {
                    lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NONE_TERMINAL_USER);
                }
            }
            else
            {
                WaitDialog.Close();
                lblStatus.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), Common.GetString(bh.ErrorCode));
            }
        }

        private void GetUserInfo(PACKET_HEADER bh, byte[] exData)
        {
            try
            {
                if (bh.ErrorCode[0] == '0')
                {
                    m_upbase = bh.Param1 + bh.Param2;
                    int index = 0;
                    byte[] tempArr = new byte[Marshal.SizeOf(new PK_USER_INFO())];
                    for (int i = 0; i < bh.Param2; i++)
                    {
                        PK_USER_INFO userInfo = new PK_USER_INFO();
                        Common.memcpy(tempArr, 0, exData, index, Marshal.SizeOf(new PK_USER_INFO()));
                        userInfo = (PK_USER_INFO)DataManager.ByteToStruct(tempArr, userInfo);
                        index += Marshal.SizeOf(new PK_USER_INFO());
                        string strName = Common.GetString(userInfo.UserName);
                        int AuthValue = userInfo.Property;
                        AuthValue += userInfo.Property_Ex << 8;

                        User usr = SystemConfig.UserInfo.GetUser(userInfo.UserID);
                        if (usr == null)
                        {
                            usr = new User();
                            usr.ID = userInfo.UserID;
                            usr.Name = strName;
                            usr.AuthValue = AuthValue;
                            AddUserList(usr, MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG101));
                        }
                        else
                        {
                            if (usr.Name != strName.Replace("\0", "") || usr.AuthValue != AuthValue)
                                AddUserList(usr, MultiLanguage.GetText(MultiLanUnique.TDS_DIFFERENT_SERVERANDTERMINAL));
                            else
                                AddUserList(usr);
                        }

                        WaitDialog.Message(Global.strProcessing, bh.Param1 + i, m_upcount);
                    }

                    if (m_upcount > m_upbase)
                    {
                        bh = new PACKET_HEADER();
                        bh.Start = SocketManager.START_MARK; //0x21;
                        bh.Command = (byte)SocketManager.CMD.SEND_USER3;
                        bh.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
                        bh.TerminalID = m_TerminalID;
                        bh.Param1 = m_upbase;
                        if ((m_upcount - m_upbase) > SIZE.MAX_USERUPCOUNT)
                            bh.Param2 = SIZE.MAX_USERUPCOUNT;
                        else
                            bh.Param2 = m_upcount - m_upbase;
                        bh.Param3[0] = 0x04; // Get User Info
                        bh.ExtraDataLen = 0;
                        bh.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(bh));
                        bh.ExtraCheckSum = 0;
                        SocketManager.Client.SendMessage(DataManager.StructToByte(bh), false);

                        this.SafeInvoke(l => timer_event.Start());
                    }
                    else
                    {
                        lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS);

                        WaitDialog.Close();
                        lblStatus.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDF_RESULT_SEARCH), lsvData.Items.Count);
                    }
                }
                else
                {
                    lblStatus.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), Common.GetString(bh.ErrorCode));

                    WaitDialog.Close();
                }

                //lsvUser.SortColumn(1);

            }
            catch (Exception e)
            {
                lblStatus.Text = e.Message;

                WaitDialog.Close();
            }
        }

        private void timer_event_Tick(object sender, EventArgs e)
        {
            timer_event.Stop();

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK; //0x21;
            ph.Command = (byte)SocketManager.CMD.SEND_USER3;
            ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
            ph.TerminalID = m_TerminalID;
            ph.Param3[0] = 0x03; //GetCount // m_CmdFlag;
            ph.ErrorCode = Common.GetBytes("1010");
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;

            SocketReceivedInfoEvent sre = new SocketReceivedInfoEvent();
            sre.PacketHeader = ph;
            Client_onSocketReceive(this, sre);
        }

        #endregion

        private void chkAuthType_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chkBox = (CheckBox)sender;

            int nCheckCount = 0;
            if (chkFP.Checked) nCheckCount++;
            if (chkPW.Checked) nCheckCount++;
            if (chkCard.Checked) nCheckCount++;
            if (chkFace.Checked) nCheckCount++;
            if (chkIris.Checked) nCheckCount++;
            if (chkMobileKey.Checked) nCheckCount++;

            if (nCheckCount >= 3 && chkPW.Checked && cbAndor.SelectedIndex == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_AUTHTYPE_OR_PASSWORD));
                chkBox.Checked = !chkBox.Checked;
                return;
            }
            else if (nCheckCount >= 4)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_AUTHTYPE_SELECT_THREE));
                chkBox.Checked = !chkBox.Checked;
                return;
            }

            if (chkBox.Text == MultiLanguage.GetText(MultiLanUnique.TDC_FINGERPRINT))
            {


            }
            else if (chkBox.Text == MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_TYPE2)) // FPCard
            {
                if (chkFpCard.Checked)
                {
                    chkFP.Checked = false;
                    chkPW.Checked = false;
                    chkCard.Checked = false;
                    chkFace.Checked = false;
                    chkIris.Checked = false;
                    chkMobileKey.Checked = false;
                    chkFP.Enabled = false;
                    chkPW.Enabled = false;
                    chkCard.Enabled = false;
                    chkFace.Enabled = false;
                    chkIris.Enabled = false;
                    chkMobileKey.Enabled = false;

                }
                else
                {
                    chkFP.Enabled = true;
                    chkPW.Enabled = true;
                    chkCard.Enabled = true;
                    chkFace.Enabled = true;
                    chkIris.Enabled = true;
                    chkMobileKey.Enabled = true;
                }
            }


        }

        private void chkIncludeAuthData_CheckedChanged(object sender, EventArgs e)
        {
            SystemConfig.ServerConfig.Gerneral.authdata = chkIncludeAuthData.Checked ? 1 : 0;
//            cbbTarget_SelectedIndexChanged(this, new EventArgs());
        }

        private void SearchUserDataFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SocketManager.Client.onSocketReceive -= new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);
        }









    }
}

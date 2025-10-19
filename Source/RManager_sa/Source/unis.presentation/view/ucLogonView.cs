using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.socket;
using unis.common;
using unis.datamodel;
using unis.socket.client;
using UNIONCOMM.SDK.UCBioBSP;

namespace unis.presentation.view
{
    public partial class ucLogonView : UserControl, IBasicStyle
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        public delegate void LogonStatusDelegate(DialogResult dResult);
        public event LogonStatusDelegate onLogonStatus;

        ErrorProvider epTextID;
        ErrorProvider epTextPwd;

        int logonType; // 신규접속

        byte[] m_nLogonLocked = new byte[4];
        byte[] m_nWrongCount = new byte[4];

        int m_UID = 0;

        DBFunction m_dbFunc = new DBFunction();

        public ucLogonView()
        {
            InitializeComponent();

            InitControlText();
            InitData();

            epTextID = new ErrorProvider();
            epTextPwd = new ErrorProvider();

            logonType = 1; // 신규접속


            Font font = new Font(string.IsNullOrEmpty(SystemConfig.RemoteConfig.General.FontName) ? this.Font.Name : SystemConfig.RemoteConfig.General.FontName,
                    SystemConfig.RemoteConfig.General.FontSize < 8 ? 8 : SystemConfig.RemoteConfig.General.FontSize,
                    SystemConfig.RemoteConfig.General.FontBold ? FontStyle.Bold : FontStyle.Regular);

            this.Font = font;
            //this.ForeColor = Color.FromName(SystemConfig.RemoteConfig.General.FontColor);             
            pnlLogon.Font = font;
            btnFP.Font = font;
            btnOk.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                    12, FontStyle.Regular);
            txtID.Font = font;
            txtPassword.Font = font;
            chkMasterLogin.Font = font;
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            chkMasterLogin.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MASTER_LOGON);
            //lblID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADMINID);
            //lblPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PASSWORD);

            txtID.WaterMarkContensText = MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ID);
            txtPassword.WaterMarkContensText = MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWD);
            btnOk.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDC_LOGIN);
            btnFP.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDC_FP);
        }

        public void InitFont(Font font)
        {
            this.Font = font;
            pnlLogon.Font = font;
        }

        public void InitData()
        {
            if (SystemConfig.ServerConfig.Gerneral.LoginAsUniqueID == 1)
                txtID.MaxLength = SystemConfig.ServerConfig.uniqueCipher;
            else
                txtID.MaxLength = SystemConfig.ServerConfig.uidCipher;

        }

        public void Destroy()
        {
        }
        #endregion

        private void Login()
        {
            if (!CheckTextValidate())
                return;
            if (string.IsNullOrEmpty(SystemConfig.ServerConfig.MasterPwd))
            {
                MessageBoxEx.Show("Failed to load the system DB.");
                return;
            }

            byte[] uid = new byte[4];
            byte[] len = new byte[4];
            byte[] lastLogonTime = new byte[15]; byte[] l_lastLogonTime = new byte[4];
            string strPWD = txtPassword.Text;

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
                m_UID = Convert.ToInt32(txtID.Text);

                if (strPWD.ToLower() == SystemConfig.ServerConfig.MasterPwd.ToLower())
                {
                    string strQuery = "Where L_UID = 0 and C_LogonSuccess = 'S' GROUP By L_UID";
                    byte retVal = SocketManager.UDBClient.dbRecordRead("tLogonHistory", 2, strQuery,
                        "L_UID", UDBClient.DefColType.COL_LONG, uid, uid.Length, len,
                        "MAX(C_DateTime)", UDBClient.DefColType.COL_CHAR, lastLogonTime, lastLogonTime.Length, l_lastLogonTime);

                    SystemConfig.LogonInfo.sLastLogonTime = Common.GetString(lastLogonTime, 0, BitConverter.ToInt32(l_lastLogonTime, 0));
                    SystemConfig.LogonInfo.uid = m_UID; // 마스타로 로그온 한상태로 진행
                    SetMasterInfomation();
                    m_dbFunc.DBSaveClientLog(m_UID, logonType, 1, Global.LocalIpAddress);
                    SaveLogonHistory(true);

                    //pnlLogon.Enabled = false;
                    if (onLogonStatus != null)
                    {
                        timer_msg.Start();
                        onLogonStatus(DialogResult.OK);
                    }

                }
                else
                {
                    m_dbFunc.DBSaveClientLog(m_UID, logonType, 2, Global.LocalIpAddress);
                    //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_LOGONPWD));
                    epTextPwd.SetError(txtPassword, MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_LOGONPWD));
                    SaveLogonHistory(false);
                    txtPassword.Focus();
                }
            }
            else
            {
                LoadLogonInfo(true);

            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (onLogonStatus != null)
                onLogonStatus(DialogResult.Cancel);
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

            //SystemConfig.LogonInfo.auth.dataBackup = true;
            //SystemConfig.LogonInfo.auth.setLocal = true;
            //SystemConfig.LogonInfo.auth.regInfo = true;
            //SystemConfig.LogonInfo.auth.mgrTerminal = true;
            //SystemConfig.LogonInfo.auth.regAdmin = true;
            //SystemConfig.LogonInfo.auth.modAdmin = true;
            //SystemConfig.LogonInfo.auth.regEmploye = true;
            //SystemConfig.LogonInfo.auth.modEmploye = true;
            //SystemConfig.LogonInfo.auth.outEmploye = true;
            //SystemConfig.LogonInfo.auth.regVisitor = true;
            //SystemConfig.LogonInfo.auth.outVisitor = true;
            //SystemConfig.LogonInfo.auth.chgBlacklist = true;
            //SystemConfig.LogonInfo.auth.relBlacklist = true;
            //SystemConfig.LogonInfo.auth.modBlacklist = true;
            //SystemConfig.LogonInfo.auth.delBlacklist = true;
            //SystemConfig.LogonInfo.auth.regControl = true;
            //SystemConfig.LogonInfo.auth.delControl = true;
            //SystemConfig.LogonInfo.auth.setShutdown = true;
            //SystemConfig.LogonInfo.auth.regMoney = true;
            //SystemConfig.LogonInfo.auth.regWork = true;
            //SystemConfig.LogonInfo.auth.setWork = true;
            //SystemConfig.LogonInfo.auth.modWork = true;
            //SystemConfig.LogonInfo.auth.regMeal = true;
            //SystemConfig.LogonInfo.auth.setMeal = true;
            //SystemConfig.LogonInfo.auth.modMeal = true;
            //SystemConfig.LogonInfo.auth.delResult = true;
            //SystemConfig.LogonInfo.auth.delWork = true;
            //SystemConfig.LogonInfo.auth.delMeal = true;

            //SystemConfig.LogonInfo.auth.customized = false; // 커스트마이징 없음
            //// 환경설정 권한
            //SystemConfig.LogonInfo.auth.setServer = true;
            //SystemConfig.LogonInfo.auth.setPwd = true;
            //SystemConfig.LogonInfo.auth.setMail = true;
            //SystemConfig.LogonInfo.auth.setWorkOption = true;
            //SystemConfig.LogonInfo.auth.setEtc = true;
        }

        private void LoadLogonInfo(bool isPw)
        {
            bool bIsValid = false;

            byte[] d_uid = new byte[4];
            byte[] userName = new byte[SIZE.USER_NAME + 1]; byte[] l_userName = new byte[4];
            byte[] oldPwd = new byte[65]; byte[] l_oldPwd = new byte[4];
            byte[] userPwd = new byte[65]; byte[] l_userPwd = new byte[4];
            byte[] m_szMustChangePwd = new byte[2];
            byte[] modifyPasswdDate = new byte[15]; byte[] l_modifyPasswdDate = new byte[4];
            byte[] officeCode = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_officeCode = new byte[4];
            byte[] postCode = new byte[SIZE.POST_CODE + 1]; byte[] l_postCode = new byte[4];
            byte[] authCode = new byte[SIZE.CODE4 + 1]; byte[] l_authCode = new byte[4];
            byte[] lastLogonTime = new byte[15]; byte[] l_lastLogonTime = new byte[4];

            //byte[] setLocal = new byte[4];
            //byte[] regInfo = new byte[4];
            //byte[] dataBackup = new byte[4];
            //byte[] mgrTerminal = new byte[4];
            //byte[] regControl = new byte[4];
            //byte[] delControl = new byte[4];
            //byte[] setShutdown = new byte[4];
            //byte[] regAdmin = new byte[4];
            //byte[] modAdmin = new byte[4];
            //byte[] regEmploye = new byte[4];
            //byte[] modEmploye = new byte[4];
            //byte[] outEmploye = new byte[4];
            //byte[] regVisitor = new byte[4];
            //byte[] outVisitor = new byte[4];
            //byte[] chgBlacklist = new byte[4];
            //byte[] relBlacklist = new byte[4];
            //byte[] modBlacklist = new byte[4];
            //byte[] delBlacklist = new byte[4];
            //byte[] regMoney = new byte[4];
            //byte[] regWork = new byte[4];
            //byte[] setWork = new byte[4];
            //byte[] modWork = new byte[4];
            //byte[] regMeal = new byte[4];
            //byte[] setMeal = new byte[4];
            //byte[] modMeal = new byte[4];
            //byte[] delResult = new byte[4];
            //byte[] delWork = new byte[4];
            //byte[] delMeal = new byte[4];
            //byte[] mgrScope = new byte[4];
            //byte[] xxxx = new byte[4];
            //byte[] customized = new byte[4];

            //// 환경 설정
            //byte[] d_setServer = new byte[4];
            //byte[] d_setPwd = new byte[4];
            //byte[] d_setMail = new byte[4];
            //byte[] d_setWorkOption = new byte[4];
            //byte[] d_setEtc = new byte[4];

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

            string strQuery = "";
            if (SystemConfig.ServerConfig.Gerneral.LoginAsUniqueID == 0)
            {
                m_UID = Convert.ToInt32(txtID.Text);
                strQuery = string.Format("Where a.L_Id = {0} and a.L_Type = 0 and a.L_id = b.L_UID and b.C_Authority = c.C_code", m_UID);
            }
            else if (SystemConfig.ServerConfig.Gerneral.LoginAsUniqueID == 1) // Unique로 로그인
                strQuery = string.Format("Where a.C_Unique = '{0}' and a.L_Type = 0 and a.L_id = b.L_UID and b.C_Authority = c.C_code", txtID.Text.Trim());

            byte retVal = SocketManager.UDBClient.dbRecordRead("tUser a, tEmploye b, cAuthority c", 73, strQuery,
                "a.L_ID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, len,
                "a.C_Name", UDBClient.DefColType.COL_VCHAR, userName, userName.Length, l_userName,
                "a.C_Password", UDBClient.DefColType.COL_VCHAR, oldPwd, oldPwd.Length, l_oldPwd,
                "a.C_RemotePW", UDBClient.DefColType.COL_VCHAR, userPwd, userPwd.Length, l_userPwd,
                "a.L_LogonLocked", UDBClient.DefColType.COL_LONG, m_nLogonLocked, m_nLogonLocked.Length, len,
                "a.L_WrongCount", UDBClient.DefColType.COL_LONG, m_nWrongCount, m_nWrongCount.Length, len,
                "a.C_MustChgPwd", UDBClient.DefColType.COL_CHAR, m_szMustChangePwd, m_szMustChangePwd.Length, len,
                "a.C_UdatePassword", UDBClient.DefColType.COL_CHAR, modifyPasswdDate, modifyPasswdDate.Length, l_modifyPasswdDate,
                "a.C_LogonDateTime", UDBClient.DefColType.COL_CHAR, lastLogonTime, lastLogonTime.Length, len,
                "b.C_Office", UDBClient.DefColType.COL_VCHAR, officeCode, officeCode.Length, l_officeCode,
                "b.C_Post", UDBClient.DefColType.COL_VCHAR, postCode, postCode.Length, l_postCode,
                "b.C_Authority", UDBClient.DefColType.COL_CHAR, authCode, authCode.Length, l_authCode,
                //"c.L_SetLocal", UDBClient.DefColType.COL_LONG, setLocal, longSize, len,
                //"c.L_RegInfo", UDBClient.DefColType.COL_LONG, regInfo, longSize, len,
                //"c.L_DataBackup", UDBClient.DefColType.COL_LONG, dataBackup, longSize, len,
                //"c.L_MgrTerminal", UDBClient.DefColType.COL_LONG, mgrTerminal, longSize, len,
                //"c.L_RegControl", UDBClient.DefColType.COL_LONG, regControl, longSize, len,
                //"c.L_SetControl", UDBClient.DefColType.COL_LONG, delControl, longSize, len,
                //"c.L_SetShutdown", UDBClient.DefColType.COL_LONG, setShutdown, longSize, len,
                //"c.L_RegAdmin", UDBClient.DefColType.COL_LONG, regAdmin, longSize, len,
                //"c.L_ModAdmin", UDBClient.DefColType.COL_LONG, modAdmin, longSize, len,
                //"c.L_RegEmploye", UDBClient.DefColType.COL_LONG, regEmploye, longSize, len,
                //"c.L_ModEmploye", UDBClient.DefColType.COL_LONG, modEmploye, longSize, len,
                //"c.L_OutEmploye", UDBClient.DefColType.COL_LONG, outEmploye, longSize, len,
                //"c.L_RegVisitor", UDBClient.DefColType.COL_LONG, regVisitor, longSize, len,
                //"c.L_OutVisitor", UDBClient.DefColType.COL_LONG, outVisitor, longSize, len,
                //"c.L_ChgBlacklist", UDBClient.DefColType.COL_LONG, chgBlacklist, longSize, len,
                //"c.L_RelBlacklist", UDBClient.DefColType.COL_LONG, relBlacklist, longSize, len,
                //"c.L_ModBlacklist", UDBClient.DefColType.COL_LONG, modBlacklist, longSize, len,
                //"c.L_DelBlacklist", UDBClient.DefColType.COL_LONG, delBlacklist, longSize, len,
                //"c.L_RegMoney", UDBClient.DefColType.COL_LONG, regMoney, longSize, len,
                //"c.L_RegWork", UDBClient.DefColType.COL_LONG, regWork, longSize, len,
                //"c.L_SetWork", UDBClient.DefColType.COL_LONG, setWork, longSize, len,
                //"c.L_ModWork", UDBClient.DefColType.COL_LONG, modWork, longSize, len,
                //"c.L_RegMeal", UDBClient.DefColType.COL_LONG, regMeal, longSize, len,
                //"c.L_SetMeal", UDBClient.DefColType.COL_LONG, setMeal, longSize, len,
                //"c.L_ModMeal", UDBClient.DefColType.COL_LONG, modMeal, longSize, len,
                //"c.L_DelResult", UDBClient.DefColType.COL_LONG, delResult, longSize, len,
                //"c.L_DelWork", UDBClient.DefColType.COL_LONG, delWork, longSize, len,
                //"c.L_DelMeal", UDBClient.DefColType.COL_LONG, delMeal, longSize, len,
                //"c.L_MgrScope", UDBClient.DefColType.COL_LONG, mgrScope, longSize, len,
                //"c.L_Customized", UDBClient.DefColType.COL_LONG, customized, longSize, len,
                //"c.L_SetServer", UDBClient.DefColType.COL_LONG, d_setServer, longSize, len,
                //"c.L_SetPwd", UDBClient.DefColType.COL_LONG, d_setPwd, longSize, len,
                //"c.L_SetMail", UDBClient.DefColType.COL_LONG, d_setMail, longSize, len,
                //"c.L_SetWorkOption", UDBClient.DefColType.COL_LONG, d_setWorkOption, longSize, len,
                //"c.L_SetEtc", UDBClient.DefColType.COL_LONG, d_setEtc, longSize, len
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
                m_UID = BitConverter.ToInt32(d_uid, 0);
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
                    m_dbFunc.DBSaveClientLog(m_UID, logonType, 2, Global.LocalIpAddress);
                    //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_LOGONAUTH));
                    epTextPwd.SetError(txtID, MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_LOGONAUTH));
                    SaveLogonHistory(false);
                    txtID.Focus();

                }
                else // 관리자 ==> 비밀번호 체크
                {
                    if (Convert.ToBoolean(BitConverter.ToInt32(m_nLogonLocked, 0)))
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_LOCKED_ACCOUNT));
                        SaveLogonHistory(false);
                        return;
                    }

                    if (isPw)
                    {
                        if (SystemConfig.PwdConfig.szUpperLowerSame.Equals("Y"))
                        {
                            if (txtPassword.Text.ToUpper() == strRemotePwd.ToUpper())
                                bIsValid = true;
                            else
                                bIsValid = false;
                        }
                        else
                        {
                            if (txtPassword.Text == strRemotePwd)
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
                            m_dbFunc.DBSaveClientLog(m_UID, logonType, 2, Global.LocalIpAddress);
                            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EMPTY_PASSWORD));
                            txtID.Focus();
                            return;
                        }

                        if (SystemConfig.PwdConfig.nDayLimit > 0 && RestChangePasswdDay(Common.GetString(modifyPasswdDate, 0, (int)BitConverter.ToInt32(l_modifyPasswdDate, 0))) < 0)  //modify 2019.06.20
                        {
                            SystemConfig.LogonInfo.bChangePasswd = true;
                        }
                        else
                        {
                            SystemConfig.LogonInfo.bChangePasswd = (m_szMustChangePwd[0] == 'Y' ? true : false);
                        }

                        if (IsFirstLogon() && SystemConfig.PwdConfig.szFirstChgPW == "Y")
                            SystemConfig.LogonInfo.bChangePasswd = true;

                        SystemConfig.LogonInfo.uid = m_UID;
                        SystemConfig.LogonInfo.sName = strName;
                        SystemConfig.LogonInfo.cOffice = Common.GetString(officeCode, 0, BitConverter.ToInt32(l_officeCode, 0));
                        SystemConfig.LogonInfo.cPost = Common.GetString(postCode, 0, BitConverter.ToInt32(l_postCode, 0));
                        SystemConfig.LogonInfo.sLastLogonTime = Common.GetString(lastLogonTime, 0, BitConverter.ToInt32(l_lastLogonTime, 0));

                        SystemConfig.LogonInfo.sLastLogonTime = Common.GetString(lastLogonTime);
                        SystemConfig.LogonInfo.auth = new AuthorityItem();

                        //SystemConfig.LogonInfo.auth.chgBlacklist = Convert.ToBoolean(BitConverter.ToInt32(chgBlacklist, 0));
                        //SystemConfig.LogonInfo.auth.customized = Convert.ToBoolean(BitConverter.ToInt32(customized, 0));
                        //SystemConfig.LogonInfo.auth.dataBackup = Convert.ToBoolean(BitConverter.ToInt32(dataBackup, 0));
                        //SystemConfig.LogonInfo.auth.delBlacklist = Convert.ToBoolean(BitConverter.ToInt32(delBlacklist, 0));
                        //SystemConfig.LogonInfo.auth.delControl = Convert.ToBoolean(BitConverter.ToInt32(delControl, 0));
                        //SystemConfig.LogonInfo.auth.delMeal = Convert.ToBoolean(BitConverter.ToInt32(delMeal, 0));
                        //SystemConfig.LogonInfo.auth.delResult = Convert.ToBoolean(BitConverter.ToInt32(delResult, 0));
                        //SystemConfig.LogonInfo.auth.delWork = Convert.ToBoolean(BitConverter.ToInt32(delWork, 0));
                        //SystemConfig.LogonInfo.auth.mgrScope = BitConverter.ToInt32(mgrScope, 0);
                        //SystemConfig.LogonInfo.auth.mgrTerminal = Convert.ToBoolean(BitConverter.ToInt32(mgrTerminal, 0));
                        //SystemConfig.LogonInfo.auth.modAdmin = Convert.ToBoolean(BitConverter.ToInt32(modAdmin, 0));
                        //SystemConfig.LogonInfo.auth.modBlacklist = Convert.ToBoolean(BitConverter.ToInt32(modBlacklist, 0));
                        //SystemConfig.LogonInfo.auth.modEmploye = Convert.ToBoolean(BitConverter.ToInt32(modEmploye, 0));
                        //SystemConfig.LogonInfo.auth.modMeal = Convert.ToBoolean(BitConverter.ToInt32(modMeal, 0));
                        //SystemConfig.LogonInfo.auth.modWork = Convert.ToBoolean(BitConverter.ToInt32(modWork, 0));
                        //SystemConfig.LogonInfo.auth.outEmploye = Convert.ToBoolean(BitConverter.ToInt32(outEmploye, 0));
                        //SystemConfig.LogonInfo.auth.outVisitor = Convert.ToBoolean(BitConverter.ToInt32(outVisitor, 0));
                        //SystemConfig.LogonInfo.auth.regAdmin = Convert.ToBoolean(BitConverter.ToInt32(regAdmin, 0));
                        //SystemConfig.LogonInfo.auth.regControl = Convert.ToBoolean(BitConverter.ToInt32(regControl, 0));
                        //SystemConfig.LogonInfo.auth.regEmploye = Convert.ToBoolean(BitConverter.ToInt32(regEmploye, 0));
                        //SystemConfig.LogonInfo.auth.regInfo = Convert.ToBoolean(BitConverter.ToInt32(regInfo, 0));
                        //SystemConfig.LogonInfo.auth.regMeal = Convert.ToBoolean(BitConverter.ToInt32(regMeal, 0));
                        //SystemConfig.LogonInfo.auth.regMoney = Convert.ToBoolean(BitConverter.ToInt32(regMoney, 0));
                        //SystemConfig.LogonInfo.auth.regVisitor = Convert.ToBoolean(BitConverter.ToInt32(regVisitor, 0));
                        //SystemConfig.LogonInfo.auth.regWork = Convert.ToBoolean(BitConverter.ToInt32(regWork, 0));
                        //SystemConfig.LogonInfo.auth.relBlacklist = Convert.ToBoolean(BitConverter.ToInt32(relBlacklist, 0));
                        //SystemConfig.LogonInfo.auth.setLocal = Convert.ToBoolean(BitConverter.ToInt32(setLocal, 0));
                        //SystemConfig.LogonInfo.auth.setMeal = Convert.ToBoolean(BitConverter.ToInt32(setMeal, 0));
                        //SystemConfig.LogonInfo.auth.setShutdown = Convert.ToBoolean(BitConverter.ToInt32(setShutdown, 0));
                        //SystemConfig.LogonInfo.auth.setWork = Convert.ToBoolean(BitConverter.ToInt32(setWork, 0));
                        //SystemConfig.LogonInfo.auth.setServer = Convert.ToBoolean(BitConverter.ToInt32(d_setServer, 0));
                        //SystemConfig.LogonInfo.auth.setPwd = Convert.ToBoolean(BitConverter.ToInt32(d_setPwd, 0));
                        //SystemConfig.LogonInfo.auth.setMail = Convert.ToBoolean(BitConverter.ToInt32(d_setMail, 0));
                        //SystemConfig.LogonInfo.auth.setWorkOption = Convert.ToBoolean(BitConverter.ToInt32(d_setWorkOption, 0));
                        //SystemConfig.LogonInfo.auth.setEtc = Convert.ToBoolean(BitConverter.ToInt32(d_setEtc, 0));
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

                        SaveLogonHistory(true);
                        m_dbFunc.DBSaveClientLog(m_UID, logonType, 1, Global.LocalIpAddress);
                        //this.DialogResult = DialogResult.OK;
                        if (onLogonStatus != null)
                        {
                            timer_msg.Start();
                            onLogonStatus(DialogResult.OK);
                        }
                    }
                    else
                    {
                        m_dbFunc.DBSaveClientLog(m_UID, logonType, 2, Global.LocalIpAddress);
                        //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_LOGONPWD));
                        epTextPwd.SetError(txtPassword, MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_LOGONPWD));
                        SaveLogonHistory(false);
                        txtPassword.Focus();
                    }
                }
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
            {
                //m_dbFunc.DBSaveClientLog(m_UID, logonType, 2);

                epTextPwd.SetError(txtID, MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_LOGONID));
                SaveLogonHistory(false);
                txtID.Focus();
            }
            else
            {
                log.Error("[R:tUser, cAuthority] Fail to get Authority");
                m_dbFunc.DBSaveClientLog(m_UID, logonType, 2, Global.LocalIpAddress);
                //this.DialogResult = DialogResult.Cancel;
                if (onLogonStatus != null)
                    onLogonStatus(DialogResult.No);
            }
        }

        private bool CheckTextValidate()
        {
            epTextID.Clear();
            epTextPwd.Clear();

            if (string.IsNullOrEmpty(txtID.Text) || txtID.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ID)))
            {
                txtID.Focus();
                epTextID.SetError(txtID, MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ID));
                return false;
            }

            if (string.IsNullOrEmpty(txtPassword.Text) || txtPassword.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWD)))
            {
                txtPassword.Focus();
                epTextPwd.SetError(txtPassword, MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWD));
                return false;
            }
            return true;
        }


        private void SaveLogonHistory(bool isPasswordOK)
        {
            string strQuery;
            string strToday = DateTime.Now.ToString("yyyyMMddHHmmss");

            byte btVal = 0;

            if (isPasswordOK)
            {
                // 로그온 성공
                strQuery = string.Format("INSERT INTO tLogonHistory (C_DateTime, C_AccessType, L_UID, C_IP, C_LogonSuccess) VALUES ('{0}', 'REM', {1}, '{2}', 'S')", strToday, m_UID, Global.LocalIpAddress);
                btVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
                
                strQuery = string.Format("UPDATE tUser SET L_WrongCount = 0, C_LogonDateTime = '{0}' WHERE L_ID ={1} ", strToday, m_UID);
                if (m_UID > 0)
                    btVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }
            else
            {
                // 로그온 실패
                strQuery = string.Format("INSERT INTO tLogonHistory (C_DateTime, C_AccessType, L_UID, C_IP, C_LogonSuccess) VALUES ('{0}', 'REM', {1}, '{2}', 'F')", strToday, m_UID, Global.LocalIpAddress);
                btVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);

                if (SystemConfig.PwdConfig.nWrongLimit > 0 && !Convert.ToBoolean(BitConverter.ToInt32(m_nLogonLocked, 0)) && !chkMasterLogin.Checked)
                {
                    int nWrongCount = BitConverter.ToInt32(m_nWrongCount, 0);
                    // 계정이 잠기지 않은 경우 
                    if (SystemConfig.PwdConfig.nWrongLimit > 0 && nWrongCount + 1 >= SystemConfig.PwdConfig.nWrongLimit)
                    {
                        strQuery = string.Format("UPDATE tUser SET L_WrongCount = {0}, L_LogonLocked = 1 WHERE L_ID = {1} ", nWrongCount + 1, m_UID);
                        if (m_UID > 0)
                            btVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);

                        MessageBoxEx.Show(string.Format(MultiLanguage.GetText(MultiLanUnique.TDS_WRONG_PWD_LOCKED), SystemConfig.PwdConfig.nWrongLimit));

                    }
                    else
                    {
                        strQuery = string.Format("UPDATE tUser SET L_WrongCount = {0} WHERE L_ID = {1} ", nWrongCount + 1, m_UID);
                        if (m_UID > 0)
                            btVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);

                        MessageBoxEx.Show(string.Format(MultiLanguage.GetText(MultiLanUnique.TDS_PASSWORD_RETRY), SystemConfig.PwdConfig.nWrongLimit - BitConverter.ToInt32(m_nWrongCount, 0) - 1));
                    }

                }
            }
        }

        private int RestChangePasswdDay(string lastUDate)
        {
            if (lastUDate.Length != 14) return 0;

            lastUDate = lastUDate.Insert(4, "-").Insert(7, "-").Insert(10, " ").Insert(13, ":").Insert(16, ":");
            DateTime dtLastUDate = Convert.ToDateTime(lastUDate);
            TimeSpan tsDiffDate = DateTime.Now - dtLastUDate;

            return SystemConfig.PwdConfig.nDayLimit - tsDiffDate.Hours;           
        }

        private bool IsFirstLogon()
        {
            byte[] uid = new byte[4];
            byte[] len = new byte[4];
            string strQuery = string.Format("WHERE L_UID ={0} and C_LogonSuccess='S'", m_UID);

            byte retVal = SocketManager.UDBClient.dbRecordRead("tLogonHistory", 1, strQuery,
                      "L_UID", UDBClient.DefColType.COL_LONG, uid, uid.Length, len
                      );
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                return false;
            }
            return true;
        }

        private void lblStatus_TextChanged(object sender, EventArgs e)
        {
            lblStatus.Refresh();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                Login();
        }

        private void timer_msg_Tick(object sender, EventArgs e)
        {
            lblStatus.Text = lblStatus.Text + ".";
        }

        private void btnInputFP_Click(object sender, EventArgs e)
        {
            short iDeviceID = UCBioAPI.Type.DEVICE_ID.AUTO;
            uint ret = Global.ucBioAPI.OpenDevice(iDeviceID);
            if (ret != UCBioAPI.Error.NONE)
            {
                MessageBoxEx.Show("Device open failed", "Fail", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            epTextID.Clear();
            if (string.IsNullOrEmpty(txtID.Text) || txtID.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ID)))
            {
                //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ID));
                txtID.Focus();
                epTextID.SetError(txtID, MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ID));
                return;
            }

            try
            {
                if (SystemConfig.ServerConfig.Gerneral.LoginAsUniqueID == 1) // Unique로 로그인
                {
                    byte[] d_uid = new byte[4];
                    byte[] len = new byte[4];
                    string strQuery = string.Format("Where C_Unique = '{0}'", txtID.Text.Trim());

                    byte retVal = SocketManager.UDBClient.dbRecordRead("tUser", 1, strQuery,
                        "L_ID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, len
                        );

                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        m_UID = BitConverter.ToInt32(d_uid, 0);
                    }
                }
                else
                    m_UID = Convert.ToInt32(txtID.Text);

                if (IsMatchingFP(m_UID))
                {
                    LoadLogonInfo(false);
                }
                else
                {
                    MessageBoxEx.Show("Failed to identify fingerprint data from DB!");
                }

            }
            catch (Exception ex)
            {
                MessageBoxEx.Show(ex.ToString(), "Fail", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                Global.ucBioAPI.CloseDevice(UCBioAPI.Type.DEVICE_ID.AUTO);
            }
        }

        private bool IsMatchingFP(int uid)
        {
            DBFunction dbFunc = new DBFunction();
            UserFinger usrFinger = dbFunc.GetUserFinger(uid);
            if (usrFinger == null) return false;

            UCBioAPI.Type.FIR_TEXTENCODE tFir = new UCBioAPI.Type.FIR_TEXTENCODE();
            tFir.IsWideChar = usrFinger.IsWideChar == 0 ? false : true;
            tFir.TextFIR = usrFinger.strTextFIR;// Common.GetString(usrFinger.TextFIR, 0, usrFinger.TextFirSize);
            bool result;
            UCBioAPI.Type.FIR_PAYLOAD myPayload = new UCBioAPI.Type.FIR_PAYLOAD();

            // Verify
            //if (radioBinary.Checked)
            //    ret = m_UCBioAPI.Verify(biFIR, out result, myPayload);			// Verify with binary FIR
            //else if (radioText.Checked)
            uint ret = Global.ucBioAPI.Verify(tFir, out result, myPayload, 10000, null, null);	// Verify with text encoded FIR
            //else
            //    ret = Global.ucBioAPI.Verify(m_hEnrolledFIR, out result, myPayload);

            if (ret != UCBioAPI.Error.NONE)
            {
                //DisplayErrorMsg("Verify Function Failed! - ", ret);
                return false;
            }

            // Check result of verify
            if (result)
            {
                // Check payload
                if (myPayload.Data != null)
                {
                    //MessageBox.Show("Verify Success! [Payload: " + myPayload.Data + "]", "BSP Demo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //textPayload.Text = myPayload.Data;
                }
                else
                {
                    //MessageBox.Show("Verify Success!", "BSP Demo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                //textStatus.Text = "Verify Success!";
                return true;
            }
            else
            {
                // Show fail message.
                //MessageBox.Show("Verify Failed!", "BSP Demo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //textStatus.Text = "Verify Failed!";
                return false;
            }
        }

        private bool IsMatchingFP_FastSearch(int uid)
        {
            try
            {
                //if (Global.BioAPI_fastSearch == null)
                //{
                //    Global.BioAPI_fastSearch = new UCBioAPI.FastSearch(Global.ucBioAPI);
                //    uint err = Global.BioAPI_fastSearch.InitEngine();
                //    if (err != UCBioAPI.Error.NONE)
                //    { return false; }
                //}

                DBFunction dbFunc = new DBFunction();
                UserFinger usrFinger = dbFunc.GetUserFinger(uid);
                if (usrFinger == null) return false;

                UCBioAPI.Type.FIR_TEXTENCODE tFir = new UCBioAPI.Type.FIR_TEXTENCODE();
                tFir.IsWideChar = usrFinger.IsWideChar == 0 ? false : true;
                tFir.TextFIR = usrFinger.strTextFIR;// Common.GetString(usrFinger.TextFIR, 0, usrFinger.TextFirSize);
                UCBioAPI.Type.INPUT_FIR inFir = new UCBioAPI.Type.INPUT_FIR();
                inFir.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                inFir.InputFIR.TextFIR = tFir;
                UCBioAPI.Export.EXPORT_DATA pExportData = new UCBioAPI.Export.EXPORT_DATA();
                UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                export.FIRToTemplate(inFir, out pExportData, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TEMPLATE_TYPE.SIZE400);
                // FastSearch 에 추가
                UCBioAPI.FastSearch.FP_INFO[] sampleInfo;
                Global.BioAPI_fastSearch.AddFIR(inFir, (uint)usrFinger.ID, out sampleInfo);

                UCBioAPI.Type.HFIR CapturedFIR = new UCBioAPI.Type.HFIR();
                uint ret = Global.ucBioAPI.Capture(UCBioAPI.Type.FIR_PURPOSE.DENTIFY, out CapturedFIR, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TIMEOUT.DEFAULT, null, null);
                if (ret == UCBioAPI.Error.NONE)
                {
                    UCBioAPI.Type.INPUT_FIR inputFIR = new UCBioAPI.Type.INPUT_FIR();
                    inputFIR.Form = UCBioAPI.Type.INPUT_FIR_FORM.HANDLE;
                    inputFIR.InputFIR.FIRinBSP = CapturedFIR;

                    UCBioAPI.FastSearch.FP_INFO fpInfo = new UCBioAPI.FastSearch.FP_INFO();
                    UCBioAPI.FastSearch.CALLBACK_INFO_0 callbackInfo0 = new UCBioAPI.FastSearch.CALLBACK_INFO_0();
                    ret = Global.BioAPI_fastSearch.Identify(inputFIR, 5, out fpInfo, callbackInfo0);
                    if (ret != UCBioAPI.Error.NONE)
                    {
                        if (ret != UCBioAPI.Error.FASTSEARCH_IDENTIFY_STOP)
                        {
                            //SetStatusText("Failed to identify fingerprint data from DB!");
                            //SetIndentifyStatus("Not found");
                            return false;
                        }
                    }
                    else
                    {
                        return true;
                    }
                }
            }
            finally
            {
                Global.BioAPI_fastSearch.ClearDB();

                //uint err = Global.BioAPI_fastSearch.TerminateEngine();
                //Global.BioAPI_fastSearch = null;
            }

            return false;

            #region 0
            /*
                UCBioAPI.Type.HFIR hCapturedFIR = new UCBioAPI.Type.HFIR();
                UCBioAPI.Type.HFIR hAuditFIR = new UCBioAPI.Type.HFIR();
                ret = Global.ucBioAPI.Capture(UCBioAPI.Type.FIR_PURPOSE.AUDIT, out hCapturedFIR, UNIONCOMM.SDK.UCBioBSP.UCBioAPI.Type.TIMEOUT.DEFAULT, hAuditFIR, null);
                if (ret == UCBioAPI.Error.NONE)
                {
                    UCBioAPI.Type.INPUT_FIR inputFIR = new UCBioAPI.Type.INPUT_FIR();
                    inputFIR.Form = UCBioAPI.Type.INPUT_FIR_FORM.HANDLE;
                    inputFIR.InputFIR.FIRinBSP = hAuditFIR;

                    UCBioAPI.Export.EXPORT_AUDIT_DATA ExportAuditData = new UCBioAPI.Export.EXPORT_AUDIT_DATA();
                    UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                    ret = export.AuditFIRToImage(inputFIR, out ExportAuditData);
                    if (ret == UCBioAPI.Error.NONE)
                    {
                        FolderBrowserDialog fd = new FolderBrowserDialog();

                        if (fd.ShowDialog() == DialogResult.OK)
                        {
                            for (int i = 0; i < ExportAuditData.FingerNum; i++)
                            {
                                for (int j = 0; j < ExportAuditData.SamplesPerFinger; j++)
                                {
                                    //string szPath = string.Format("{0}\\{1}-{2}.bmp", fd.SelectedPath, ExportAuditData.AuditData[i].FingerID, j);
                                    //SaveBMP(szPath, ExportAuditData.AuditData[i].Image[j].Data, ExportAuditData.ImageWidth, ExportAuditData.ImageHeight, ExportAuditData.ImageWidth * ExportAuditData.ImageHeight);
                                    //szPath = szPath.Replace("bmp", "raw");
                                    //FileStream rm = new FileStream(szPath, FileMode.Create);
                                    //rm.Write(ExportAuditData.AuditData[i].Image[j].Data, 0, (int)(ExportAuditData.ImageWidth * ExportAuditData.ImageHeight));
                                    //rm.Close();         
                                    string str = Common.GetString(ExportAuditData.AuditData[i].Image[i].Data);

                                }
                            }
                        }
                    }
                    inputFIR = null;
                }
                else
                    MessageBoxEx.Show("Matching failed", "Fail", MessageBoxButtons.OK, MessageBoxIcon.Information);

                hCapturedFIR = null;
                hAuditFIR = null;
            */
            #endregion
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Login();
        }

        private void chkMasterLogin_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMasterLogin.Checked)
            {
                //SystemConfig.ServerConfig.uidCipher = 8;
                txtID.Enabled = false;
                btnFP.Visible = false;
                string str = "0";
                txtID.Text = str.PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                txtPassword.Focus();
            }
            else
            {
                txtID.Enabled = true;
                txtID.Focus();
                txtID.Text = string.Empty;
                /*if (SystemConfig.ServerConfig.FingerPrint.InitFastSearch)*/
                btnFP.Visible = true;
            }

        }

        private void ucLogonView_Resize(object sender, EventArgs e)
        {
            int xPoint = this.Width / 2;
            int yPoint = this.Height / 2;
            pnlLogon.Location = new Point(xPoint - (pnlLogon.Width / 2), yPoint - (pnlLogon.Height / 2));
            picCopyRight.Location = new Point(xPoint - (picCopyRight.Width / 2), this.Height - 20);

            //picUnisLog.Location = new Point(xPoint - (picUnisLog.Size.Width / 2), pnlLogon.Location.Y - picUnisLog.Size.Height - 36);
            picUnisLog.Location = new Point(this.Width - (this.Width / 10) - picUnisLog.Width, 0);

        }

    }
}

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


namespace unis.presentation
{
    public partial class LogonFm : Form
    {
        private LogManager log = new common.LogManager(LogType.Manager);
    

        /// <summary>
        /// 폼의 좌표를 저장할 변수
        /// </summary>
        private Point mouse_offset;

        ErrorProvider epTextID;
        ErrorProvider epTextPwd;

        int logonType; // 신규접속

        byte[] m_nLogonLocked = new byte[4];
        byte[] m_nWrongCount = new byte[4];

        DBFunction m_dbFunc = new DBFunction();

        /// <summary>
        /// 로그온
        /// </summary>
        /// <param name="id">-1: 신규, 그 외: 재 로그온</param>
        public LogonFm(int id)
        {
            InitializeComponent();

            epTextID = new ErrorProvider();
            epTextPwd = new ErrorProvider();

            if (id == -1)
            {
                logonType = 1; // 신규접속
                chkMaster.Checked = false;
            }
            else
            {
                logonType = 4; // 활성화
                txtID.Enabled = false;
                if (id == 0)
                    chkMaster.Checked = true;
                else
                    chkMaster.Checked = false;
            }

            InitControlText();

            try
            {
                Region = System.Drawing.Region.FromHrgn(WinAPI.CreateRoundRectRgn(0, 0, Width, Height, 7, 7));
            }
            catch (Exception)
            { }
        }

        public void InitControlText()
        {
            chkMaster.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MASTER_LOGON);
            lblID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADMINID);
            lblPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PASSWORD);

            txtID.WaterMarkContensText = MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ID);
            txtPassword.WaterMarkContensText = MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWD);
            btnOk.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OK);
            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDS_Cancel);

        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (!CheckTextValidate())
                return;

            bool bIsValid = false;

            byte[] uid = new byte[4];
            byte[] len = new byte[4];
            byte[] lastLogonTime = new byte[15]; byte[] l_lastLogonTime = new byte[4];

            if (chkMaster.Checked) // 마스터 로그인
            {
                if (txtPassword.Text.Trim() == SystemConfig.MasterPwd.Replace("\0", "").Trim())
                {
                    string strQuery = "Where L_UID = 0 and C_LogonSuccess = 'S' GROUP By L_UID";
                    byte retVal = SocketManager.UDBClient.dbRecordRead("tLogonHistory", 2, strQuery,
                        "L_UID", UDBClient.DefColType.COL_LONG, uid, uid.Length, len,
                        "MAX(C_DateTime)", UDBClient.DefColType.COL_CHAR, lastLogonTime, lastLogonTime.Length, l_lastLogonTime);

                    SystemConfig.LogonInfo.sLastLogonTime = Common.GetString(lastLogonTime, 0, BitConverter.ToInt32(l_lastLogonTime, 0));
                    SystemConfig.LogonInfo.uid = Convert.ToInt32(txtID.Text); // 마스타로 로그온 한상태로 진행
                    SetMasterInfomation();
                    m_dbFunc.DBSaveClientLog(Convert.ToInt32(txtID.Text), logonType, 1);
                    SaveLogonHistory(true);
                    this.DialogResult = DialogResult.OK;
                    this.Close();

                }
                else
                {
                    m_dbFunc.DBSaveClientLog(Convert.ToInt32(txtID.Text), logonType, 2);
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_LOGONPWD));
                    SaveLogonHistory(false);
                    txtPassword.Focus();
                }
            }
            else
            {

                byte[] userName = new byte[SIZE.NAME + 1]; byte[] l_userName = new byte[4];
                byte[] oldPwd = new byte[65]; byte[] l_oldPwd = new byte[4];
                byte[] userPwd = new byte[65]; byte[] l_userPwd = new byte[4];
                byte[] m_szMustChangePwd = new byte[2];
                byte[] modifyPasswdDate = new byte[15]; byte[] l_modifyPasswdDate = new byte[4];
                byte[] officeCode = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_officeCode = new byte[4];
                byte[] postCode = new byte[SIZE.POST_CODE + 1]; byte[] l_postCode = new byte[4];
                byte[] authCode = new byte[SIZE.CODE4 + 1]; byte[] l_authCode = new byte[4];
                byte[] setLocal = new byte[4];
                byte[] regInfo = new byte[4];
                byte[] dataBackup = new byte[4];
                byte[] mgrTerminal = new byte[4];
                byte[] regControl = new byte[4];
                byte[] delControl = new byte[4];
                byte[] setShutdown = new byte[4];
                byte[] regAdmin = new byte[4];
                byte[] modAdmin = new byte[4];
                byte[] regEmploye = new byte[4];
                byte[] modEmploye = new byte[4];
                byte[] outEmploye = new byte[4];
                byte[] regVisitor = new byte[4];
                byte[] outVisitor = new byte[4];
                byte[] chgBlacklist = new byte[4];
                byte[] relBlacklist = new byte[4];
                byte[] modBlacklist = new byte[4];
                byte[] delBlacklist = new byte[4];
                byte[] regMoney = new byte[4];
                byte[] regWork = new byte[4];
                byte[] setWork = new byte[4];
                byte[] modWork = new byte[4];
                byte[] regMeal = new byte[4];
                byte[] setMeal = new byte[4];
                byte[] modMeal = new byte[4];
                byte[] delResult = new byte[4];
                byte[] delWork = new byte[4];
                byte[] delMeal = new byte[4];
                byte[] mgrScope = new byte[4];
                // byte[] xxxx = new byte[4];
                byte[] customized = new byte[4];
                // 환경 설정
                byte[] d_setServer = new byte[4];
                byte[] d_setPwd = new byte[4];
                byte[] d_setMail = new byte[4];
                byte[] d_setWorkOption = new byte[4];
                byte[] d_setEtc = new byte[4];

                int longSize = 4;


                string strQuery = string.Format("Where a.L_Id = {0} and a.L_Type = 0 and a.L_id = b.L_UID and b.C_Authority = c.C_code", txtID.Text);

                byte retVal = SocketManager.UDBClient.dbRecordRead("tUser a, tEmploye b, cAuthority c", 47, strQuery,
                    //byte retVal = SocketManager.UDBClient.dbRecordRead("tUser a, tEmploye b, cAuthority c", 2, strQuery,
                    "a.C_Name", UDBClient.DefColType.COL_VCHAR, userName, userName.Length, l_userName,
                    "a.C_Password", UDBClient.DefColType.COL_VCHAR, oldPwd, oldPwd.Length, l_oldPwd,
#if _CRYPTO
					"a.P_RemotePW", UDBClient.DefColType.COL_VCHAR, userPwd, userPwd.Length, l_userPwd,
#else
 "a.C_RemotePW", UDBClient.DefColType.COL_VCHAR, userPwd, userPwd.Length, l_userPwd,
#endif
 "a.L_LogonLocked", UDBClient.DefColType.COL_LONG, m_nLogonLocked, m_nLogonLocked.Length, len,
                    "a.L_WrongCount", UDBClient.DefColType.COL_LONG, m_nWrongCount, m_nWrongCount.Length, len,
                    "a.C_MustChgPwd", UDBClient.DefColType.COL_CHAR, m_szMustChangePwd, m_szMustChangePwd.Length, len,
                    "a.C_UdatePassword", UDBClient.DefColType.COL_CHAR, modifyPasswdDate, modifyPasswdDate.Length, l_modifyPasswdDate,
                    "a.C_LogonDateTime", UDBClient.DefColType.COL_CHAR, lastLogonTime, lastLogonTime.Length, len,
                    "b.C_Office", UDBClient.DefColType.COL_VCHAR, officeCode, officeCode.Length, l_officeCode,
                    "b.C_Post", UDBClient.DefColType.COL_VCHAR, postCode, postCode.Length, l_postCode,
                    "b.C_Authority", UDBClient.DefColType.COL_CHAR, authCode, authCode.Length, l_authCode,
                    "c.L_SetLocal", UDBClient.DefColType.COL_LONG, setLocal, longSize, len,
                    "c.L_RegInfo", UDBClient.DefColType.COL_LONG, regInfo, longSize, len,
                    "c.L_DataBackup", UDBClient.DefColType.COL_LONG, dataBackup, longSize, len,
                    "c.L_MgrTerminal", UDBClient.DefColType.COL_LONG, mgrTerminal, longSize, len,
                    "c.L_RegControl", UDBClient.DefColType.COL_LONG, regControl, longSize, len,
                    "c.L_SetControl", UDBClient.DefColType.COL_LONG, delControl, longSize, len,
                    "c.L_SetShutdown", UDBClient.DefColType.COL_LONG, setShutdown, longSize, len,
                    "c.L_RegAdmin", UDBClient.DefColType.COL_LONG, regAdmin, longSize, len,
                    "c.L_ModAdmin", UDBClient.DefColType.COL_LONG, modAdmin, longSize, len,
                    "c.L_RegEmploye", UDBClient.DefColType.COL_LONG, regEmploye, longSize, len,
                    "c.L_ModEmploye", UDBClient.DefColType.COL_LONG, modEmploye, longSize, len,
                    "c.L_OutEmploye", UDBClient.DefColType.COL_LONG, outEmploye, longSize, len,
                    "c.L_RegVisitor", UDBClient.DefColType.COL_LONG, regVisitor, longSize, len,
                    "c.L_OutVisitor", UDBClient.DefColType.COL_LONG, outVisitor, longSize, len,
                    "c.L_ChgBlacklist", UDBClient.DefColType.COL_LONG, chgBlacklist, longSize, len,
                    "c.L_RelBlacklist", UDBClient.DefColType.COL_LONG, relBlacklist, longSize, len,
                    "c.L_ModBlacklist", UDBClient.DefColType.COL_LONG, modBlacklist, longSize, len,
                    "c.L_DelBlacklist", UDBClient.DefColType.COL_LONG, delBlacklist, longSize, len,
                    "c.L_RegMoney", UDBClient.DefColType.COL_LONG, regMoney, longSize, len,
                    "c.L_RegWork", UDBClient.DefColType.COL_LONG, regWork, longSize, len,
                    "c.L_SetWork", UDBClient.DefColType.COL_LONG, setWork, longSize, len,
                    "c.L_ModWork", UDBClient.DefColType.COL_LONG, modWork, longSize, len,
                    "c.L_RegMeal", UDBClient.DefColType.COL_LONG, regMeal, longSize, len,
                    "c.L_SetMeal", UDBClient.DefColType.COL_LONG, setMeal, longSize, len,
                    "c.L_ModMeal", UDBClient.DefColType.COL_LONG, modMeal, longSize, len,
                    "c.L_DelResult", UDBClient.DefColType.COL_LONG, delResult, longSize, len,
                    "c.L_DelWork", UDBClient.DefColType.COL_LONG, delWork, longSize, len,
                    "c.L_DelMeal", UDBClient.DefColType.COL_LONG, delMeal, longSize, len,
                    "c.L_MgrScope", UDBClient.DefColType.COL_LONG, mgrScope, longSize, len,
                    "c.L_Customized", UDBClient.DefColType.COL_LONG, customized, longSize, len,
                    "c.L_SetServer", UDBClient.DefColType.COL_LONG, d_setServer, longSize, len,
                    "c.L_SetPwd", UDBClient.DefColType.COL_LONG, d_setPwd, longSize, len,
                    "c.L_SetMail", UDBClient.DefColType.COL_LONG, d_setMail, longSize, len,
                    "c.L_SetWorkOption", UDBClient.DefColType.COL_LONG, d_setWorkOption, longSize, len,
                    "c.L_SetEtc", UDBClient.DefColType.COL_LONG, d_setEtc, longSize, len);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    string name = Common.GetString(userName, 0, (int)BitConverter.ToInt32(l_userName, 0));

                    if (Common.GetString(authCode, 0, BitConverter.ToInt32(l_authCode, 0)).Equals(Global.NONE_DEFINED)) // 일반 사용자
                    {
                        m_dbFunc.DBSaveClientLog(Convert.ToInt32(txtID.Text), logonType, 2);
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_LOGONAUTH));
                        SaveLogonHistory(false);
                        txtID.Focus();

                    }
                    else // 관리자 ==> 비밀번호 체크
                    {
                        string strRemotePwd = Common.GetString(userPwd, 0, BitConverter.ToInt32(l_userPwd, 0));

                        // 패스워드 암호화 여부
                        if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                        {
                            byte[] usrPwdBuff = new byte[65];
                            unis.common.crypto.Seed256.RMGRAPI_DecrytoString(usrPwdBuff, strRemotePwd);
                            strRemotePwd = Common.GetString(usrPwdBuff);
                        }

                        if (Convert.ToBoolean(BitConverter.ToInt32(m_nLogonLocked, 0)))
                        {
                            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_LOCKED_ACCOUNT));
                            SaveLogonHistory(false);
                            return;
                        }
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

                        if (bIsValid)
                        {
                            string sPwd = strRemotePwd;
                            sPwd = sPwd.TrimEnd();
                            if (sPwd.Equals(""))
                            {
                                m_dbFunc.DBSaveClientLog(Convert.ToInt32(txtID.Text), logonType, 2);
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EMPTY_PASSWORD));
                                txtID.Focus();
                                return;
                            }
                            if (SystemConfig.PwdConfig.nDayLimit > 0 && RestChangePasswdDay(Common.GetString(modifyPasswdDate, 0, (int)BitConverter.ToInt32(l_modifyPasswdDate, 0))) < 0)
                            {
                                SystemConfig.LogonInfo.bChangePasswd = true;
                            }
                            else
                            {
                                SystemConfig.LogonInfo.bChangePasswd = (m_szMustChangePwd[0] == 'Y' ? true : false);
                            }
                            SystemConfig.LogonInfo.uid = Convert.ToInt32(txtID.Text);
                            SystemConfig.LogonInfo.sName = Common.GetString(userName, 0, BitConverter.ToInt32(l_userName, 0));
                            SystemConfig.LogonInfo.cOffice = Common.GetString(officeCode, 0, BitConverter.ToInt32(l_officeCode, 0));
                            SystemConfig.LogonInfo.cPost = Common.GetString(postCode, 0, BitConverter.ToInt32(l_postCode, 0));
                            SystemConfig.LogonInfo.sLastLogonTime = Common.GetString(lastLogonTime, 0, BitConverter.ToInt32(l_lastLogonTime, 0));

                            SystemConfig.LogonInfo.sLastLogonTime = Common.GetString(lastLogonTime);
                            SystemConfig.LogonInfo.auth = new AuthorityItem();
                            SystemConfig.LogonInfo.auth.chgBlacklist = Convert.ToBoolean(BitConverter.ToInt32(chgBlacklist, 0));
                            SystemConfig.LogonInfo.auth.customized = Convert.ToBoolean(BitConverter.ToInt32(customized, 0));
                            SystemConfig.LogonInfo.auth.dataBackup = Convert.ToBoolean(BitConverter.ToInt32(dataBackup, 0));
                            SystemConfig.LogonInfo.auth.delBlacklist = Convert.ToBoolean(BitConverter.ToInt32(delBlacklist, 0));
                            SystemConfig.LogonInfo.auth.delControl = Convert.ToBoolean(BitConverter.ToInt32(delControl, 0));
                            SystemConfig.LogonInfo.auth.delMeal = Convert.ToBoolean(BitConverter.ToInt32(delMeal, 0));
                            SystemConfig.LogonInfo.auth.delResult = Convert.ToBoolean(BitConverter.ToInt32(delResult, 0));
                            SystemConfig.LogonInfo.auth.delWork = Convert.ToBoolean(BitConverter.ToInt32(delWork, 0));
                            SystemConfig.LogonInfo.auth.mgrScope = BitConverter.ToInt32(mgrScope, 0);
                            SystemConfig.LogonInfo.auth.mgrTerminal = Convert.ToBoolean(BitConverter.ToInt32(mgrTerminal, 0));
                            SystemConfig.LogonInfo.auth.modAdmin = Convert.ToBoolean(BitConverter.ToInt32(modAdmin, 0));
                            SystemConfig.LogonInfo.auth.modBlacklist = Convert.ToBoolean(BitConverter.ToInt32(modBlacklist, 0));
                            SystemConfig.LogonInfo.auth.modEmploye = Convert.ToBoolean(BitConverter.ToInt32(modEmploye, 0));
                            SystemConfig.LogonInfo.auth.modMeal = Convert.ToBoolean(BitConverter.ToInt32(modMeal, 0));
                            SystemConfig.LogonInfo.auth.modWork = Convert.ToBoolean(BitConverter.ToInt32(modWork, 0));
                            SystemConfig.LogonInfo.auth.outEmploye = Convert.ToBoolean(BitConverter.ToInt32(outEmploye, 0));
                            SystemConfig.LogonInfo.auth.outVisitor = Convert.ToBoolean(BitConverter.ToInt32(outVisitor, 0));
                            SystemConfig.LogonInfo.auth.regAdmin = Convert.ToBoolean(BitConverter.ToInt32(regAdmin, 0));
                            SystemConfig.LogonInfo.auth.regControl = Convert.ToBoolean(BitConverter.ToInt32(regControl, 0));
                            SystemConfig.LogonInfo.auth.regEmploye = Convert.ToBoolean(BitConverter.ToInt32(regEmploye, 0));
                            SystemConfig.LogonInfo.auth.regInfo = Convert.ToBoolean(BitConverter.ToInt32(regInfo, 0));
                            SystemConfig.LogonInfo.auth.regMeal = Convert.ToBoolean(BitConverter.ToInt32(regMeal, 0));
                            SystemConfig.LogonInfo.auth.regMoney = Convert.ToBoolean(BitConverter.ToInt32(regMoney, 0));
                            SystemConfig.LogonInfo.auth.regVisitor = Convert.ToBoolean(BitConverter.ToInt32(regVisitor, 0));
                            SystemConfig.LogonInfo.auth.regWork = Convert.ToBoolean(BitConverter.ToInt32(regWork, 0));
                            SystemConfig.LogonInfo.auth.relBlacklist = Convert.ToBoolean(BitConverter.ToInt32(relBlacklist, 0));
                            SystemConfig.LogonInfo.auth.setLocal = Convert.ToBoolean(BitConverter.ToInt32(setLocal, 0));
                            SystemConfig.LogonInfo.auth.setMeal = Convert.ToBoolean(BitConverter.ToInt32(setMeal, 0));
                            SystemConfig.LogonInfo.auth.setShutdown = Convert.ToBoolean(BitConverter.ToInt32(setShutdown, 0));
                            SystemConfig.LogonInfo.auth.setWork = Convert.ToBoolean(BitConverter.ToInt32(setWork, 0));
                            SystemConfig.LogonInfo.auth.setServer = Convert.ToBoolean(BitConverter.ToInt32(d_setServer, 0));
                            SystemConfig.LogonInfo.auth.setPwd = Convert.ToBoolean(BitConverter.ToInt32(d_setPwd, 0));
                            SystemConfig.LogonInfo.auth.setMail = Convert.ToBoolean(BitConverter.ToInt32(d_setMail, 0));
                            SystemConfig.LogonInfo.auth.setWorkOption = Convert.ToBoolean(BitConverter.ToInt32(d_setWorkOption, 0));
                            SystemConfig.LogonInfo.auth.setEtc = Convert.ToBoolean(BitConverter.ToInt32(d_setEtc, 0));

                            SaveLogonHistory(true);
                            m_dbFunc.DBSaveClientLog(Convert.ToInt32(txtID.Text), logonType, 1);
                            this.DialogResult = DialogResult.OK;
                        }
                        else
                        {
                            m_dbFunc.DBSaveClientLog(Convert.ToInt32(txtID.Text), logonType, 2);
                            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_LOGONPWD));
                            SaveLogonHistory(false);
                            txtPassword.Focus();
                        }
                    }
                }
                else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
                {
                    m_dbFunc.DBSaveClientLog(Convert.ToInt32(txtID.Text), logonType, 2);
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_LOGONID));
                    SaveLogonHistory(false);
                    txtID.Focus();
                }
                else
                {
                    log.Error("[R:tUser, cAuthority] Fail to get Authority");
                    m_dbFunc.DBSaveClientLog(Convert.ToInt32(txtID.Text), logonType, 2);
                    this.DialogResult = DialogResult.Cancel;
                }
            }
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
            SystemConfig.LogonInfo.auth.dataBackup = true;
            SystemConfig.LogonInfo.auth.setLocal = true;
            SystemConfig.LogonInfo.auth.regInfo = true;
            SystemConfig.LogonInfo.auth.mgrTerminal = true;
            SystemConfig.LogonInfo.auth.regAdmin = true;
            SystemConfig.LogonInfo.auth.modAdmin = true;
            SystemConfig.LogonInfo.auth.regEmploye = true;
            SystemConfig.LogonInfo.auth.modEmploye = true;
            SystemConfig.LogonInfo.auth.outEmploye = true;
            SystemConfig.LogonInfo.auth.regVisitor = true;
            SystemConfig.LogonInfo.auth.outVisitor = true;
            SystemConfig.LogonInfo.auth.chgBlacklist = true;
            SystemConfig.LogonInfo.auth.relBlacklist = true;
            SystemConfig.LogonInfo.auth.modBlacklist = true;
            SystemConfig.LogonInfo.auth.delBlacklist = true;
            SystemConfig.LogonInfo.auth.regControl = true;
            SystemConfig.LogonInfo.auth.delControl = true;
            SystemConfig.LogonInfo.auth.setShutdown = true;
            SystemConfig.LogonInfo.auth.regMoney = true;
            SystemConfig.LogonInfo.auth.regWork = true;
            SystemConfig.LogonInfo.auth.setWork = true;
            SystemConfig.LogonInfo.auth.modWork = true;
            SystemConfig.LogonInfo.auth.regMeal = true;
            SystemConfig.LogonInfo.auth.setMeal = true;
            SystemConfig.LogonInfo.auth.modMeal = true;
            SystemConfig.LogonInfo.auth.delResult = true;
            SystemConfig.LogonInfo.auth.delWork = true;
            SystemConfig.LogonInfo.auth.delMeal = true;
            SystemConfig.LogonInfo.auth.mgrScope = 2; // 0:부서, 1:사업장, 2:전체
            SystemConfig.LogonInfo.auth.customized = false; // 커스트마이징 없음
            // 환경설정 권한
            SystemConfig.LogonInfo.auth.setServer = true;
            SystemConfig.LogonInfo.auth.setPwd = true;
            SystemConfig.LogonInfo.auth.setMail = true;
            SystemConfig.LogonInfo.auth.setWorkOption = true;
            SystemConfig.LogonInfo.auth.setEtc = true;
        }

        private void LogonFm_MouseDown(object sender, MouseEventArgs e)
        {
            mouse_offset = new Point(-e.X, -e.Y);
        }

        private void LogonFm_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Point mousePos = Control.MousePosition;
                mousePos.Offset(mouse_offset.X, mouse_offset.Y);
                Location = mousePos;
            }
        }

        private void chkMaster_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMaster.Checked)
            {
                SystemConfig.ServerConfig.uidCipher = 8;
                lblID.Enabled = false;
                txtID.Enabled = false;

                string str = "0";
                txtID.Text = str.PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                txtPassword.Focus();
            }
            else
            {
                lblID.Enabled = true;
                txtID.Enabled = true;

                txtID.Text = string.Empty;
            }
        }

        private bool CheckTextValidate()
        {
            epTextID.Clear();
            epTextPwd.Clear();

            if (string.IsNullOrEmpty(txtID.Text) || txtID.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ID)))
            {
                txtID.Focus();
                epTextID.SetError(txtID, "Please enter user id");
                return false;
            }

            if (string.IsNullOrEmpty(txtPassword.Text) || txtID.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWD)))
            {
                txtPassword.Focus();
                epTextPwd.SetError(txtPassword, "Please enter user password");
                return false;
            }
            return true;
        }


        private void SaveLogonHistory(bool isPasswordOK)
        {
            string strQuery;
            string strToday = DateTime.Now.ToString("yyyyMMddHHmmss");

            if (isPasswordOK)
            {
                // 로그온 성공
                strQuery = string.Format("INSERT tLogonHistory (C_DateTime, C_AccessType, L_UID, C_IP, C_LogonSuccess) VALUES ('{0}', 'REM', {1}, '', 'F')", strToday, txtID.Text);
                SocketManager.UDBClient.dbExecuteQuery(strQuery);

                strQuery = string.Format("UPDATE tUser SET L_WrongCount = 0, C_LogonDateTime = '{0}' WHERE L_ID ={1} ", strToday, txtID.Text);
                SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }
            else
            {
                // 로그온 실패
                strQuery = string.Format("INSERT tLogonHistory (C_DateTime, C_AccessType, L_UID, C_IP, C_LogonSuccess) VALUES ('{0}', 'REM', {1}, '', 'F')", strToday, txtID.Text);
                SocketManager.UDBClient.dbExecuteQuery(strQuery);

                if (SystemConfig.PwdConfig.nWrongLimit > 0 && !Convert.ToBoolean(m_nLogonLocked) && !chkMaster.Checked)
                {
                    // 계정이 잠기지 않은 경우 
                    if (SystemConfig.PwdConfig.nWrongLimit > 0 && BitConverter.ToInt32(m_nWrongCount, 0) + 1 >= SystemConfig.PwdConfig.nWrongLimit)
                    {
                        strQuery = string.Format("UPDATE tUser SET L_WrongCount = L_WrongCount + 1, L_LogonLocked = 1 WHERE L_ID = {0} ", txtID.Text);
                        SocketManager.UDBClient.dbExecuteQuery(strQuery);

                        MessageBoxEx.Show(string.Format(MultiLanguage.GetText(MultiLanUnique.TDS_WRONG_PWD_LOCKED), SystemConfig.PwdConfig.nWrongLimit));

                    }
                    else
                    {
                        strQuery = string.Format("UPDATE tUser SET L_WrongCount = L_WrongCount + 1 WHERE L_ID = %d ", txtID.Text);
                        SocketManager.UDBClient.dbExecuteQuery(strQuery);

                        MessageBoxEx.Show(string.Format(MultiLanguage.GetText(MultiLanUnique.TDS_PASSWORD_RETRY), SystemConfig.PwdConfig.nWrongLimit - BitConverter.ToInt32(m_nWrongCount, 0) - 1));
                    }

                }
            }
        }

        private int RestChangePasswdDay(string lastUDate)
        {
            if (lastUDate.Length != 14) return 0;

            DateTime dtLastUDate = Convert.ToDateTime(lastUDate);
            TimeSpan tsDiffDate = DateTime.Now - dtLastUDate;

            return SystemConfig.PwdConfig.nDayLimit - tsDiffDate.Hours;

        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnOk.PerformClick();
        }





    }
}

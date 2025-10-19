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

namespace unis.presentation.view
{
    public partial class ChangeRemotePwdFm : BasicStyleFm
    {
        public ChangeRemotePwdFm()
        {
            InitializeComponent();
        }

        private void ChangeRemotePwdFm_Load(object sender, EventArgs e)
        {

        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CHANGE_REMOTE_PWD);

            lblPw1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INPUTPWD);
            lblPw2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONFIRMPWD);
            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_OK);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CANCEL);
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (!CheckRemotePassword()) return;

            int d_uid = SystemConfig.LogonInfo.uid;
            int d_adminid = SystemConfig.LogonInfo.uid;
            string d_NewRemotePw = txtPw1.Text;
            int l_newRemotePw = Common.GetLength(d_NewRemotePw);

            byte[] d_OldRemotePw = new byte[65];
            string d_action = "U";
            string d_mustchgpwd = "N";
            byte[] len = new byte[4];
            string strPwdUpdateDate = DateTime.Now.ToString("yyyyMMddHHmmss");

            string strWhere = string.Format("where L_Id = {0}", d_uid);
            byte retVal = SocketManager.UDBClient.dbRecordRead("tUser", 1, strWhere,
                    "C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_OldRemotePw, d_OldRemotePw.Length, len);

            string strOldRemotePw = Common.GetString(d_OldRemotePw, 0, BitConverter.ToInt32(len, 0));
            

            if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1) // SEED암호화 적용
            {
                //d_NewRemotePw = CryptoService.CreateSaltedSHA256(d_NewRemotePw);

                byte[] byteBuff = new byte[65];
                common.crypto.Seed256.RNativeAPI_EncrytoString(byteBuff, d_NewRemotePw);
                d_NewRemotePw = Common.GetString(byteBuff);
                d_NewRemotePw = d_NewRemotePw.Replace("\0", "");
                l_newRemotePw = 64;
            }

            retVal = SocketManager.UDBClient.dbRecordUpdate("tUser", 3, strWhere,
                         "C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_NewRemotePw, l_newRemotePw,
                         "C_UdatePassword", UDBClient.DefColType.COL_CHAR, strPwdUpdateDate, Common.GetLength(strPwdUpdateDate),
                         "C_MustChgPwd", UDBClient.DefColType.COL_CHAR, d_mustchgpwd, Common.GetLength(d_mustchgpwd));

            retVal = SocketManager.UDBClient.dbRecordWrite("tPasswdHistory", 6,
                "L_UID", UDBClient.DefColType.COL_LONG, d_uid, len,
                "C_OldRemotePW", UDBClient.DefColType.COL_VCHAR, strOldRemotePw, Common.GetLength(strOldRemotePw),
                "C_NewRemotePW", UDBClient.DefColType.COL_VCHAR, d_NewRemotePw, l_newRemotePw,
                "C_Action", UDBClient.DefColType.COL_CHAR, d_action, Common.GetLength(d_action),
                "L_AdminID", UDBClient.DefColType.COL_LONG, d_adminid, len,
                "C_UDateTime", UDBClient.DefColType.COL_CHAR, strPwdUpdateDate, Common.GetLength(strPwdUpdateDate));

            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        /*
        private void btnApply_Click(object sender, EventArgs e)
        {
            if (!CheckRemotePassword()) return;

            int d_uid = SystemConfig.LogonInfo.uid;
            int d_adminid = SystemConfig.LogonInfo.uid;
            string d_NewRemotePw = txtPw1.Text;
            byte[] d_OldRemotePw = new byte[65];
            string d_action = "U";
            string d_mustchgpwd = "N";
            byte[] len = new byte[4];
            string strPwdUpdateDate = DateTime.Now.ToString("yyyyMMddHHmmss");

            string strWhere = string.Format("where L_Id = {0}", d_uid);
            byte retVal = SocketManager.UDBClient.dbRecordRead("tUser", 1, strWhere,
#if _CRYPTO
		"P_RemotePW",	UDBClient.DefColType.COL_VCHAR,	d_OldRemotePw, d_OldRemotePw.Length, len);
#else
 "C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_OldRemotePw, d_OldRemotePw.Length, len);
#endif
            string strOldRemotePw = Common.GetString(d_OldRemotePw, 0, BitConverter.ToInt32(len, 0));
            //len = 4;
#if _CRYPTO
	if(d_NewRemotePw.Length != 64) // 입력한 비밀번호 ==> 암호화
	{
		//toSHA256(d_NewRemotePw, d_NewRemotePw, sizeof(d_NewRemotePw));
        d_NewRemotePw = CryptoService.CreateSaltedSHA256(d_NewRemotePw);

//		BYTE	cryptopwd[32]={0,};
//		sha256_execute((BYTE*)d_NewRemotePw, strlen(d_NewRemotePw), cryptopwd);
//		memset(d_NewRemotePw, 0x00, sizeof(d_NewRemotePw));
//		HexToStr((BYTE*)d_NewRemotePw, cryptopwd, 32);
	}
#endif

            if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1) // SEED암호화 적용
            {
                byte[] byteBuff = new byte[65];
                common.crypto.Seed256.RNativeAPI_EncrytoString(byteBuff, d_NewRemotePw);
                d_NewRemotePw = Common.GetString(byteBuff);
                d_NewRemotePw = d_NewRemotePw.Replace("\0", "");
            }

            retVal = SocketManager.UDBClient.dbRecordUpdate("tUser", 3, strWhere,
#if _CRYPTO
				"P_RemotePW", UDBClient.DefColType.COL_VCHAR, d_NewRemotePw, Common.GetLength(d_NewRemotePw),
#else
 "C_RemotePW", UDBClient.DefColType.COL_VCHAR, d_NewRemotePw, Common.GetLength(d_NewRemotePw),
#endif
 "C_UdatePassword", UDBClient.DefColType.COL_CHAR, strPwdUpdateDate, Common.GetLength(strPwdUpdateDate),
                        "C_MustChgPwd", UDBClient.DefColType.COL_CHAR, d_mustchgpwd, Common.GetLength(d_mustchgpwd));

            retVal = SocketManager.UDBClient.dbRecordWrite("tPasswdHistory", 6,
                "L_UID", UDBClient.DefColType.COL_LONG, d_uid, len,
                "C_OldRemotePW", UDBClient.DefColType.COL_VCHAR, strOldRemotePw, Common.GetLength(strOldRemotePw),
                "C_NewRemotePW", UDBClient.DefColType.COL_VCHAR, d_NewRemotePw, Common.GetLength(d_NewRemotePw),
                "C_Action", UDBClient.DefColType.COL_CHAR, d_action, Common.GetLength(d_action),
                "L_AdminID", UDBClient.DefColType.COL_LONG, d_adminid, len,
                "C_UDateTime", UDBClient.DefColType.COL_CHAR, strPwdUpdateDate, Common.GetLength(strPwdUpdateDate));

            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }
        */

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        private bool CheckRemotePassword()
        {

            if (txtPw1.Text.Length == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PASSWORD));
                return false;
            }
            if (txtPw1.Text != txtPw2.Text)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PWDCONFIRM));
                return false;
            }

            if (txtPw1.Text.Length != 64)
            {
                if (SystemConfig.PwdConfig.nLengthMin > txtPw1.Text.Length || txtPw1.Text.Length > SystemConfig.PwdConfig.nLengthMax)
                {
                    string str = string.Format(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_LENGTH), SystemConfig.PwdConfig.nLengthMin, SystemConfig.PwdConfig.nLengthMax);
                    MessageBoxEx.Show(str);
                    return false;
                }
            }
            if (SystemConfig.PwdConfig.szNotAllowOldPW == "Y")
            {
                if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                {
                    byte[] byteBuff = new byte[65];
                    common.crypto.Seed256.RNativeAPI_EncrytoString(byteBuff, txtPw1.Text);
                    txtPw1.Text = Common.GetString(byteBuff);
                    txtPw1.Text = txtPw1.Text.Replace("\0", "");
                }

                // 과거 비밀번호 체크
                byte[] d_uid = new byte[4];
                byte[] len = new byte[4];
                string strQuery = string.Format("where L_UID = {0} and C_NewRemotePW = '{1}' and C_Action <> 'I' ",
                    SystemConfig.LogonInfo.uid, txtPw1.Text);
                byte retVal = SocketManager.UDBClient.dbRecordRead("tPasswdHistory", 1, strQuery,
                    "L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, len);
                if (retVal != (byte)UDBClient.DefRsp.RSP_NODATA)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PREV_PWD));
                    return false;
                }
            }

            if (SystemConfig.PwdConfig.szNotAllowDupChar == "Y")
            {
                string sOneChar = txtPw1.Text.Substring(0, 1); // m_sPwd0.Mid(0,1);

                for (int i = 1; i < txtPw1.Text.Length; i++)
                {
                    if (sOneChar == txtPw1.Text.Substring(i, 1)) //.Mid(i,1)))
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DUP_CHAR));
                        return false;
                    }
                    sOneChar = txtPw1.Text.Substring(i, 1);

                }
            }

            if (SystemConfig.PwdConfig.szNotAllowSameID == "Y")
            {
                if (SystemConfig.LogonInfo.uid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0') == txtPw1.Text)
                {
                    // ID와 동일한 비밀번호 사용 불가
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_SAME_ID));
                    return false;
                }
            }

            if (SystemConfig.PwdConfig.szCreateOpt == "Y")
            {
                if (SystemConfig.PwdConfig.szOptUpper == "Y")
                {
                    if (txtPw1.Text.IndexOfAny("ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray()) < 0)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_UPPERCASE));
                        return false;
                    }
                }
                if (SystemConfig.PwdConfig.szOptLower == "Y")
                {
                    if (txtPw1.Text.IndexOfAny("abcdefghijklmnopqrstuvwxyz".ToCharArray()) < 0)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_LOWERCASE));
                        return false;
                    }
                }
                if (SystemConfig.PwdConfig.szOptNumber == "Y")
                {
                    if (txtPw1.Text.IndexOfAny("0123456789".ToCharArray()) < 0)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NUMERIC));
                        return false;
                    }
                }
                if (SystemConfig.PwdConfig.szOptSymbol == "Y")
                {
                    if (txtPw1.Text.IndexOfAny("~!@#$%^&*()_?".ToCharArray()) < 0)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_SYMBOL));
                        return false;
                    }
                }
            }


            return true;
        }

    }
}

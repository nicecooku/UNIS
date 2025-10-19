using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using System.Runtime.InteropServices;
using unis.common;
using unis.common.converter;
using unis.datamodel;
using unis.socket;
using unis.socket.client;


using System.Net;
using System.IO;
//using SHDocVw;

namespace unis.presentation.view.menu
{
    public partial class SetMobileKeyLoginFm : BasicStyle3Fm
    {
        public delegate void ReLoginDelegate();
        public event ReLoginDelegate OnRelogin;

        public SetMobileKeyLoginFm()
        {
            InitializeComponent();
        }

        private void SetMobileKeyLoginFm_Load(object sender, EventArgs e)
        {
            SocketManager.Client.onSocketReceive += Client_onSocketReceive;

            RequestLoginInfo();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MOBILECARD_MANAGER_LOGIN);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_MOBILECARD_MANAGER_LOGIN);
            lblEmail.Text = MultiLanguage.GetText(MultiLanUnique.TDS_EMAIL);
            lblPwd.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PASSWORD);
            btnLogin.Text = MultiLanguage.GetText(MultiLanUnique.TDC_LOGIN);
            btnLogOut.Text = MultiLanguage.GetText(MultiLanUnique.TDC_LOGOUT);
            btnRegAdmin.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SIGNUP);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);
            linkPurchase.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_PURCHASE_LINK);

            btnLogOut.Enabled = false;
        }

        private void RequestLoginInfo()
        {
            //상태정보도 요청
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)unis.socket.SocketManager.CMD.MOBILEKEY_ADMIN_LOGIN_INFO;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = 0; //m_TerminalID;
            ph.Param1 = 0;
            ph.Param2 = 0;
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

            txtStatus.Text = "";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!CheckValidation())
            {
                return;
            }

            MobileKeySetupInfo mks = new MobileKeySetupInfo();
            byte[] tmpArr = Common.GetBytes(txtEmail.Text);
            Common.memcpy(mks.szUserEMail, 0, tmpArr, 0, mks.szUserEMail.Length >= tmpArr.Length ? tmpArr.Length : mks.szUserEMail.Length);

            tmpArr = Common.GetBytes(txtPassword.Text);
            Common.memcpy(mks.szUserPassword, 0, tmpArr, 0, mks.szUserPassword.Length >= tmpArr.Length ? tmpArr.Length : mks.szUserPassword.Length);

            //상태정보도 요청
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)unis.socket.SocketManager.CMD.SET_MOBILEKEY;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = 0; //m_TerminalID;
            ph.Param1 = 0;
            ph.Param2 = 0;
            ph.Param3[0] = 0x04;    //Login
            ph.ExtraDataLen = (ushort)Marshal.SizeOf(mks);
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = DataManager.GetExtraCheckSum(DataManager.StructToByte(mks), ph.ExtraDataLen);
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), DataManager.StructToByte(mks), false);

            txtStatus.Text = "";
        }
        
        private void btnLogOut_Click(object sender, EventArgs e)
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)unis.socket.SocketManager.CMD.SET_MOBILEKEY;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = 0; //m_TerminalID;
            ph.Param1 = 0;
            ph.Param2 = 0;
            ph.Param3[0] = 0x05;    //Logout
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);
        }

        private void btnRegAdmin_Click(object sender, EventArgs e)
        {           
            SetMobileKeyFm frm = new SetMobileKeyFm(btnLogin.Enabled == true ? 0 : 1);
            frm.OnRelogin += new SetMobileKeyFm.ReLoginDelegate(admin_relogin);
            frm.ShowDialog();
        }

        void admin_relogin()
        {
            byte[] d_email = new byte[100]; byte[] l_email = new byte[4];
            byte[] d_password = new byte[20]; byte[] l_password = new byte[4];

            byte retVal = SocketManager.UDBClient.dbRecordRead("iMobileKeyAdmin", 2, "",
                "C_EMail", UDBClient.DefColType.COL_VCHAR, d_email, d_email.Length, l_email,
                "C_Password", UDBClient.DefColType.COL_VCHAR, d_password, d_password.Length, l_password);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                string strEmail = Common.GetString(d_email);
                string strPassword = Common.GetString(d_password);

                txtEmail.Text = strEmail;
                txtPassword.Text = strPassword;

                btnLogOut.PerformClick();
                System.Threading.Thread.Sleep(500);
                btnLogin.PerformClick();                
            }

        }
               
        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            if (e.PacketHeader.Command == (byte)unis.socket.SocketManager.CMD.MOBILEKEY_ADMIN_LOGIN_INFO)
            {
                this.SafeInvoke(s => SetLoginInfo(e));
            }
            else if (e.PacketHeader.Command == (byte)unis.socket.SocketManager.CMD.SET_MOBILEKEY)
            {
                switch (e.PacketHeader.Param3[0])
                {
                    case 0x04:  //Login
                        {
                            if (Common.GetString(e.PacketHeader.ErrorCode) == "0000" || Common.GetString(e.PacketHeader.ErrorCode) == "")
                            {
                                this.SafeInvoke(I => btnLogin.Enabled = false);
                                this.SafeInvoke(I => btnLogOut.Enabled = true);
                                this.SafeInvoke(I => txtStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));
                                this.SafeInvoke(I => btnRegAdmin.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY_ADMIN));

                                DBFunction dbFunc = new DBFunction();
                                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SETTING, LOG.DETAIL_SET_MOBILECARD, LOG.PROC_APPLY, "Login");

                            }
                            else
                            {
                                //this.SafeInvoke(I => txtStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_FAIL_LOGIN));
                                this.SafeInvoke(I => txtStatus.Text = Common.GetMkeyErrorCode(int.Parse(Common.GetString(e.PacketHeader.ErrorCode))));
                            }
                        }
                        break;
                    case 0x05:    //Logout
                        {
                            if (Common.GetString(e.PacketHeader.ErrorCode) == "0000" || Common.GetString(e.PacketHeader.ErrorCode) == "")
                            {
                                this.SafeInvoke(I => btnLogin.Enabled = true);
                                this.SafeInvoke(I => btnLogOut.Enabled = false);
                                this.SafeInvoke(I => txtStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_SUCCESS_LOGOUT));
                                this.SafeInvoke(I => btnRegAdmin.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SIGNUP));

                                DBFunction dbFunc = new DBFunction();
                                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SETTING, LOG.DETAIL_SET_MOBILECARD, LOG.PROC_APPLY, "Logout");

                            }
                            else
                            {
                                this.SafeInvoke(I => txtStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_FAIL_LOGOUT));
                            }
                        }
                        break;
                }
            }
        }

        private bool CheckValidation()
        {
            bool bResult = true;

            if (txtEmail.Text.Length <= 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_EMAIL));
                return false;
            }

            if (txtPassword.Text.Length <= 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_PASSWORD));
                return false;
            }

            return bResult;
        }

        private void SetLoginInfo(SocketReceivedInfoEvent e)
        {
            MobileKeySetupInfo mks = new MobileKeySetupInfo();
            byte[] tmpArr = new byte[Marshal.SizeOf(new MobileKeySetupInfo())];
            Common.memcpy(tmpArr, 0, e.ExtraData, 0, Marshal.SizeOf(new MobileKeySetupInfo()));
            DataManager.ByteToStruct(tmpArr, mks);

            txtEmail.Text = Common.GetString(mks.szUserEMail).Replace("\0", "");
            txtPassword.Text = Common.GetString(mks.szUserPassword).Replace("\0", "");

            txtStatus.Text = GetStatus(e.PacketHeader.Param3[0]);
        }

        private string GetStatus(byte retVal)
        {
            switch (retVal)
            {
                case 0x00:
                    {
                        btnRegAdmin.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY_ADMIN);
                        btnLogin.Enabled = false;
                        btnLogOut.Enabled = true;
                        return MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
                    }
                case 0x01:
                case 0x03:
                    {
                        btnLogin.Enabled = true;
                        btnLogOut.Enabled = false;
                        return MultiLanguage.GetText(MultiLanUnique.TDS_LOGON_FAILED);
                    }
                case 0x02:
                    return MultiLanguage.GetText(MultiLanUnique.TDS_MKEY_GETSERVERKEY_FAILED);
                default:
                    return "";
            }
            return "";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SetMobileKeyLoginFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SocketManager.Client.onSocketReceive -= Client_onSocketReceive;
        }

        private void linkPurchase_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //return; //임시로 막음.

            if (btnLogin.Enabled == true)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MOBILEKEY_NOT_ADMIN_LOGON));
                return;
            }

#if true
            //InternetExplorer IEControl = new InternetExplorer();
            //IWebBrowserApp IE = (IWebBrowserApp)IEControl;
            //IE.Visible = true;

            //string strURL = "http://test.mobilekeyservice.com/web/enduser/login.do";
            //string strPostData = string.Format("j_username={0}&j_password={1}", txtEmail.Text, txtPassword.Text);
            //byte[] postData = Encoding.Default.GetBytes(strPostData);
            //IE.Navigate(strURL, null, null, postData, "Content-Type: application/x-www-form-urlencoded");
#else
            ImkeyPurchase purchase = new ImkeyPurchase(txtEmail.Text, txtPassword.Text);
            purchase.ShowDialog();                
#endif

        }


    }
}

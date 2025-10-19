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

namespace unis.presentation.view.setting
{
    public partial class ucOtherOption : UserControl, IBasicStyle
    {
        public delegate void UpdateDelegate(bool isNewValue);
        public event UpdateDelegate onUpdate;

        private OtherConfig m_otherConfig;
        public OtherConfig Config
        {
            set
            {
                m_otherConfig = value;

                chkUseNet2.Checked = m_otherConfig.Paxton.Used;
                txtNet2_Ip.Text = m_otherConfig.Paxton.IpAddress;
                txtNet2_Port.Text = m_otherConfig.Paxton.Port.ToString();
                txtNet2_ID.Text = m_otherConfig.Paxton.UserID;
                txtNet2_Pw.Text = m_otherConfig.Paxton.UserPw;
            }
            get { return m_otherConfig; }
        }


        bool bWebAccess;
        bool bWebDoor;
        bool bMobAccess;
        bool bMobDoor;
             

        public ucOtherOption()
        {
            InitializeComponent();

            GetRemoteAccessConfig();
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            lblNet2_Ip.Text = MultiLanguage.GetText(MultiLanUnique.TDS_IPADDRESS);
            lblNet2_Port.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TCPPORT);
            lblNet2_ID.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            lblNet2_Pw.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PASSWORD);


            grbSetWebAccess.Text = MultiLanguage.GetText(MultiLanUnique.TDS_WEB_CONTROL);
            chkWebAccess.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ALLOW_ACCESS);
            chkWebDoor.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DOOR_CONTROL);
            grbSetMobileAccess.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MOBILE_CONTROL);
            chkMobileAccess.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ALLOW_ACCESS);
            chkMobileDoor.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DOOR_CONTROL);


        }

        public void InitFont(Font font)
        {
            this.Font = font;
        }

        public void InitData()
        {
        }

        public void Destroy()
        { }
        #endregion

        private void chkUseNet2_CheckedChanged(object sender, EventArgs e)
        {
            m_otherConfig.Paxton.Used = chkUseNet2.Checked;

            UpdateConfigValue();
        }

        private void txtNet2_Ip_TextChanged(object sender, EventArgs e)
        {
            m_otherConfig.Paxton.IpAddress = txtNet2_Ip.Text;

            UpdateConfigValue();

        }

        private void txtNet2_Port_TextChanged(object sender, EventArgs e)
        {
            m_otherConfig.Paxton.Port = Convert.ToInt32(txtNet2_Port.Text);

            UpdateConfigValue();
        }

        private void txtNet2_ID_TextChanged(object sender, EventArgs e)
        {
            m_otherConfig.Paxton.UserID = txtNet2_ID.Text;

            UpdateConfigValue();
        }

        private void txtNet2_Pw_TextChanged(object sender, EventArgs e)
        {
            m_otherConfig.Paxton.UserPw = txtNet2_Pw.Text;

            UpdateConfigValue();
        }

        private void chkWebAccess_CheckedChanged(object sender, EventArgs e)
        {
            if (chkWebAccess.Checked)
                chkWebDoor.Enabled = true;
            else
                chkWebDoor.Enabled = false;
            UpdateConfigValue();
        }

        private void chkWebDoor_CheckedChanged(object sender, EventArgs e)
        {
            UpdateConfigValue();
        }

        private void chkMobileAccess_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMobileAccess.Checked)
                chkMobileDoor.Enabled = true;
            else
                chkMobileDoor.Enabled = false;
            UpdateConfigValue();
        }

        private void chkMobileDoor_CheckedChanged(object sender, EventArgs e)
        {
            UpdateConfigValue();
        }

        private void UpdateConfigValue()
        {
            if (SystemConfig.RemoteConfig.Other.Paxton.Used != m_otherConfig.Paxton.Used
                || SystemConfig.RemoteConfig.Other.Paxton.IpAddress != m_otherConfig.Paxton.IpAddress
                || SystemConfig.RemoteConfig.Other.Paxton.Port != m_otherConfig.Paxton.Port
                || SystemConfig.RemoteConfig.Other.Paxton.UserID != m_otherConfig.Paxton.UserID
                || SystemConfig.RemoteConfig.Other.Paxton.UserPw != m_otherConfig.Paxton.UserPw
                || bWebAccess != chkWebAccess.Checked || bWebDoor != chkWebDoor.Checked
                || bMobAccess != chkMobileAccess.Checked || bMobDoor != chkMobileDoor.Checked)
            {
                if (onUpdate != null) onUpdate(true); // 기존 설정값 변경됨
            }
            else
            {
                if (onUpdate != null) onUpdate(false); // 기존 설정값 변경 안됨
            }
        }

        private void GetRemoteAccessConfig()
        {
            byte[] szWebOpen = new byte[31]; byte[] l_szWebOpen = new byte[4];
            byte[] szMobileOpen = new byte[31]; byte[] l_szMobileOpen = new byte[4];

            byte retVal = SocketManager.UDBClient.dbRecordRead("tConfig", 2, "",
                    "C_WebOpen", UDBClient.DefColType.COL_VCHAR, szWebOpen, szWebOpen.Length, l_szWebOpen,
                    "C_MobileOpen", UDBClient.DefColType.COL_VCHAR, szMobileOpen, szMobileOpen.Length, l_szMobileOpen);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                if (szWebOpen[0] == '0')
                {
                    chkWebAccess.Checked = false;
                    chkWebDoor.Enabled = false;
                }
                else
                {
                    chkWebAccess.Checked = true;
                    chkWebDoor.Enabled = true;
                }

                if (szWebOpen[1] == '0')
                    chkWebDoor.Checked = false;
                else
                    chkWebDoor.Checked = true;

                if (szMobileOpen[0] == '0')
                {
                    chkMobileAccess.Checked = false;
                    chkMobileDoor.Enabled = false;
                }
                else
                {
                    chkMobileAccess.Checked = true;
                    chkMobileDoor.Enabled = true;
                }

                if (szMobileOpen[1] == '0')
                    chkMobileDoor.Checked = false;
                else
                    chkMobileDoor.Checked = true;
            }

            bWebAccess = chkWebAccess.Checked;
            bWebDoor = chkWebDoor.Checked;
            bMobAccess = chkMobileAccess.Checked;
            bMobDoor = chkMobileDoor.Checked;
        }

        public void SetRemoteAccessConfig()
        {
            string szWebOpen = chkWebAccess.Checked ? "1" : "0";
            szWebOpen += chkWebDoor.Checked ? "1" : "0";

            string szMobileOpen = chkMobileAccess.Checked ? "1" : "0";
            szMobileOpen += chkMobileDoor.Checked ? "1" : "0";

            SocketManager.UDBClient.dbRecordUpdate("tConfig", 2, "",
                "C_WebOpen", UDBClient.DefColType.COL_VCHAR, szWebOpen, Common.GetLength(szWebOpen),
                "C_MobileOpen", UDBClient.DefColType.COL_VCHAR, szMobileOpen, Common.GetLength(szMobileOpen));
        }

        private void chkWebAccess_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_WEB_ALLOWCONNECT);
        }

        private void chkWebDoor_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_WEB_DOORCONTROL);
        }

        private void chkMobileAccess_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_MOBILE_ALLOWCONNECT);
        }

        private void chkMobileDoor_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_MOBILE_DOORCONTROL);
        }

        private void ucOtherOption_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = "";
        }

        private void chkUseNet2_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NET2_USED);
        }

        private void txtNet2_Ip_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = "Net2 installed location";
        }

        private void txtNet2_Port_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = "basic port : 8025";
        }

        private void txtNet2_ID_MouseEnter(object sender, EventArgs e)
        {

        }

        private void txtNet2_Pw_MouseEnter(object sender, EventArgs e)
        {

        }

        private void grbGeneral_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = "";
        }

      



    }
}

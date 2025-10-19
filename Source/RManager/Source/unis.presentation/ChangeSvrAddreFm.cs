using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.presentation.view;
using unis.common;
using unis.datamodel;

namespace unis.presentation
{
    public partial class ChangeSvrAddreFm : BasicStyle2Fm
    {
        public ChangeSvrAddreFm()
        {
            InitializeComponent();

            //InitControlText();

            string[] strUdbIPArr = SystemConfig.RemoteConfig.Connection.UDBServerIP.Split('.');
            if (strUdbIPArr.Length == 4)
                txtUDBIp.Text = string.Format("{0}.{1}.{2}.{3}", strUdbIPArr[0].PadLeft(3, '0'), strUdbIPArr[1].PadLeft(3, '0'), strUdbIPArr[2].PadLeft(3, '0'), strUdbIPArr[3].PadLeft(3, '0'));
            else
                txtUDBIp.Text = "127.000.000.001";
            txtUDBPort.Text = SystemConfig.RemoteConfig.Connection.UDBServerPort.ToString();

            string[] strIPArr = SystemConfig.RemoteConfig.Connection.UNIS_ServerIP.Split('.');
            if (strIPArr.Length == 4)
                txtIp.Text = string.Format("{0:000}.{1:000}.{2:000}.{3:000}", strIPArr[0].PadLeft(3, '0'), strIPArr[1].PadLeft(3, '0'), strIPArr[2].PadLeft(3, '0'), strIPArr[3].PadLeft(3, '0'));
            else
                txtIp.Text = "127.000.000.001";
            txtPort.Text = SystemConfig.RemoteConfig.Connection.UNIS_ServerPort.ToString();

            txtODBCName.Text = SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName;
            txtLogonID.Text = SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId;
            txtDBLogonPw.Text = SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd;

            this.Size = new Size(382, 310);
            grbUDBServer.Size = new Size(360, 86);
            grbServer.Location = new Point(9, 171);

        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NETWORK);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_RESET_CONNECT);

            grbUDBServer.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DATABASE_SERVER);
            lblUDBIp.Text = MultiLanguage.GetText(MultiLanUnique.TDS_IPADDRESS);
            lblUDBPort.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TCPPORT);
            lblODBCName.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ODBC_NAME);
            lblDBLogonID.Text = MultiLanguage.GetText(MultiLanUnique.TDC_LOGON_ID);
            lblDBLogonPw.Text = MultiLanguage.GetText(MultiLanUnique.TDC_LOGON_PWD);

            grbServer.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_SERVER);
            lblIp.Text = MultiLanguage.GetText(MultiLanUnique.TDS_IPADDRESS);
            lblPort.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TCPPORT);

            btnApply.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnCancel.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDM_CANCEL);
        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;
            grbUDBServer.Font = base.Font;
            grbServer.Font = base.Font;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            SystemConfig.RemoteConfig.Connection.UDBServerIP = txtUDBIp.Text;
            SystemConfig.RemoteConfig.Connection.UDBServerPort = Convert.ToInt32(txtUDBPort.Text);

            SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName = txtODBCName.Text;
            SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId = txtLogonID.Text;
            SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd = txtDBLogonPw.Text;


            SystemConfig.RemoteConfig.Connection.UNIS_ServerIP = txtIp.Text;
            SystemConfig.RemoteConfig.Connection.UNIS_ServerPort = Convert.ToInt32(txtPort.Text);
            DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblUDBEx_Click(object sender, EventArgs e)
        {
            if (lblUDBEx.Text == ">")
            {
                this.Size = new System.Drawing.Size(382, 390);
                lblUDBEx.Text = "<";
                grbUDBServer.Size = new Size(360, 174);
                grbServer.Location = new Point(9, 256);
            }
            else
            {
                this.Size = new System.Drawing.Size(382, 310);
                lblUDBEx.Text = ">";
                grbUDBServer.Size = new Size(360, 86);
                grbServer.Location = new Point(9, 171);
            }
        }


    }
}

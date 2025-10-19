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

namespace unis.presentation.view.terminal
{
    public partial class ucTerminalOption_Network : UserControl, IBasicStyle
    {
        public ucTerminalOption_Network()
        {
            InitializeComponent();

            cbbAuthMode.Items.Add("NS");
            cbbAuthMode.Items.Add("SN");
            cbbAuthMode.Items.Add("NO");
            cbbAuthMode.Items.Add("SO");
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            rdbNetMode1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FR_NETWORKMODE1);
            rdbNetMode2.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FR_NETWORKMODE2);
            lblTerminalIp.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TERMINALIP);
            lblSubnetMask.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_SUBNETMASK);
            lblGateway.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_GATEWAY);

            lblAuthMode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_AUTHMODE);
            lblOperationMode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OPMODE);
            lblPrintText.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRTTEXT);

            lblServerIp.Text = MultiLanguage.GetText(MultiLanUnique.TDS_IPADDRESS);
            lblSocketPort.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TCPPORT);

            grbAuthServer.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_SERVER);
            grbSetFunc.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_FUNCTION);
        }

        public void InitFont(Font font)
        {
            cbbAuthMode.Font = font;
            cbbOperationMode.Font = font;
        }

        public void InitData()
        {
            cbbOperationMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_ACCESS_CONTROL));
            cbbOperationMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TIME_ATTENDANCE));
            cbbOperationMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MEAL));
            //cbbOperationMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SHIFT));
            cbbOperationMode.Items.Add("Shift");
            cbbOperationMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_PEOPLECOUNT));

            cbbAuthMode.SelectedIndex = 0;
            cbbOperationMode.SelectedIndex = 0;

            // 현재 서버 IP 표시	2007.10.08 
            txtServerIp.Text = "127.0.0.1";

        }

        public void Destroy()
        {
            throw new NotImplementedException();
        }

        #endregion

        public void ChangeControlStatus(bool status)
        {
            this.Enabled = status;
            grbFPLevel.Enabled = false;

        }
    }
}

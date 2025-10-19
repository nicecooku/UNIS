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
    public partial class ucTerminalMCPOption_Network : UserControl, IBasicStyle
    {
        public MCP_NetInfo m_netInfo;

        public ucTerminalMCPOption_Network()
        {
            InitializeComponent();


        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            //grbFPLevel.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDC_FR_FPLEVEL);
            rdbDHCP.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FR_NETWORKMODE1);
            rdbStatic.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FR_NETWORKMODE2);
            lblTerminalIP.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TERMINALIP);
            lblSubnet.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_SUBNETMASK);
            lblGateway.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_GATEWAY);
            lblSip.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SERVERIP);
            lblPort.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MCP040_NETSPORT);
        }

        public void InitFont(Font font)
        {

        }

        public void InitData()
        {
            ChangeNetworkMode();




        }

        public void Destroy()
        {

        }

        #endregion

        public void UpdateTab()
        {
            rdbStatic.Checked = m_netInfo.nettype == 0 ? true : false;
            txtPort.Text = m_netInfo.sport.ToString();
            txtTerminalIP.Text = string.Format("{0}.{1}.{2}.{3}", m_netInfo.addr_cip.uc[0], m_netInfo.addr_cip.uc[1], m_netInfo.addr_cip.uc[2], m_netInfo.addr_cip.uc[3]);
            txtSubnet.Text = string.Format("{0}.{1}.{2}.{3}", m_netInfo.addr_subnet.uc[0], m_netInfo.addr_subnet.uc[1], m_netInfo.addr_subnet.uc[2], m_netInfo.addr_subnet.uc[3]);
            txtGateway.Text = string.Format("{0}.{1}.{2}.{3}", m_netInfo.addr_gw.uc[0], m_netInfo.addr_gw.uc[1], m_netInfo.addr_gw.uc[2], m_netInfo.addr_gw.uc[3]);
            txtSip.Text = string.Format("{0}.{1}.{2}.{3}", m_netInfo.addr_sip.uc[0], m_netInfo.addr_sip.uc[1], m_netInfo.addr_sip.uc[2], m_netInfo.addr_sip.uc[3]);

            txtDHCPAddress.Text = string.Format("{0}.{1}.{2}.{3}", m_netInfo.dhcp_addr_cip.uc[0], m_netInfo.dhcp_addr_cip.uc[1], m_netInfo.dhcp_addr_cip.uc[2], m_netInfo.dhcp_addr_cip.uc[3]);
            txtDHCPSubnet.Text = string.Format("{0}.{1}.{2}.{3}", m_netInfo.dhcp_addr_subnet.uc[0], m_netInfo.dhcp_addr_subnet.uc[1], m_netInfo.dhcp_addr_subnet.uc[2], m_netInfo.dhcp_addr_subnet.uc[3]);
            txtDHCPGateway.Text = string.Format("{0}.{1}.{2}.{3}", m_netInfo.dhcp_addr_gw.uc[0], m_netInfo.dhcp_addr_gw.uc[1], m_netInfo.dhcp_addr_gw.uc[2], m_netInfo.dhcp_addr_gw.uc[3]);


        }

        public MCP_NetInfo GetValue()
        {
            MCP_NetInfo netinfo = new MCP_NetInfo();
            netinfo.nettype = rdbStatic.Checked ? 0 : 1;
            netinfo.sport = int.Parse(txtPort.Text);

            netinfo.addr_cip.uc[0] = Convert.ToByte(txtTerminalIP.GetFieldText(0));
            netinfo.addr_cip.uc[1] = Convert.ToByte(txtTerminalIP.GetFieldText(1));
            netinfo.addr_cip.uc[2] = Convert.ToByte(txtTerminalIP.GetFieldText(2));
            netinfo.addr_cip.uc[3] = Convert.ToByte(txtTerminalIP.GetFieldText(3));

            netinfo.addr_subnet.uc[0] = Convert.ToByte(txtSubnet.GetFieldText(0));
            netinfo.addr_subnet.uc[1] = Convert.ToByte(txtSubnet.GetFieldText(1));
            netinfo.addr_subnet.uc[2] = Convert.ToByte(txtSubnet.GetFieldText(2));
            netinfo.addr_subnet.uc[3] = Convert.ToByte(txtSubnet.GetFieldText(3));

            netinfo.addr_gw.uc[0] = Convert.ToByte(txtGateway.GetFieldText(0));
            netinfo.addr_gw.uc[1] = Convert.ToByte(txtGateway.GetFieldText(1));
            netinfo.addr_gw.uc[2] = Convert.ToByte(txtGateway.GetFieldText(2));
            netinfo.addr_gw.uc[3] = Convert.ToByte(txtGateway.GetFieldText(3));

            netinfo.addr_sip.uc[0] = Convert.ToByte(txtSip.GetFieldText(0));
            netinfo.addr_sip.uc[1] = Convert.ToByte(txtSip.GetFieldText(1));
            netinfo.addr_sip.uc[2] = Convert.ToByte(txtSip.GetFieldText(2));
            netinfo.addr_sip.uc[3] = Convert.ToByte(txtSip.GetFieldText(3));

            netinfo.dhcp_addr_cip.uc[0] = Convert.ToByte(txtDHCPAddress.GetFieldText(0));
            netinfo.dhcp_addr_cip.uc[1]= Convert.ToByte(txtDHCPAddress.GetFieldText(1));
            netinfo.dhcp_addr_cip.uc[2]= Convert.ToByte(txtDHCPAddress.GetFieldText(2));
            netinfo.dhcp_addr_cip.uc[3] = Convert.ToByte(txtDHCPAddress.GetFieldText(3));

            netinfo.dhcp_addr_subnet.uc[0] = Convert.ToByte(txtDHCPSubnet.GetFieldText(0));
            netinfo.dhcp_addr_subnet.uc[1]= Convert.ToByte(txtDHCPSubnet.GetFieldText(1));
            netinfo.dhcp_addr_subnet.uc[2]= Convert.ToByte(txtDHCPSubnet.GetFieldText(2));
            netinfo.dhcp_addr_subnet.uc[3] = Convert.ToByte(txtDHCPSubnet.GetFieldText(3));

            netinfo.dhcp_addr_gw.uc[0] = Convert.ToByte(txtDHCPGateway.GetFieldText(0));
            netinfo.dhcp_addr_gw.uc[1]= Convert.ToByte(txtDHCPGateway.GetFieldText(1));
            netinfo.dhcp_addr_gw.uc[2]= Convert.ToByte(txtDHCPGateway.GetFieldText(2));
            netinfo.dhcp_addr_gw.uc[3] = Convert.ToByte(txtDHCPGateway.GetFieldText(3));

            return netinfo;
        }

        private void ChangeNetworkMode()
        {
            if (rdbDHCP.Checked) // dhcp = Automatic IP.. = 1
            {
                // 자동ip일때
                txtTerminalIP.Enabled = false;
                txtSubnet.Enabled = false;
                txtGateway.Enabled = false;
                txtSip.Enabled = true;
                txtPort.Enabled = true;
            }
            else // static = Following IP address used = 0
            {
                // 수동ip일때
                txtTerminalIP.Enabled = true;
                txtSubnet.Enabled = true;
                txtGateway.Enabled = true;
                txtSip.Enabled = true;
                txtPort.Enabled = true;

            }
        }

        private void rdbDHCP_CheckedChanged(object sender, EventArgs e)
        {
            ChangeNetworkMode();
        }

        private void rdbStatic_CheckedChanged(object sender, EventArgs e)
        {
            ChangeNetworkMode();
        }
    }
}

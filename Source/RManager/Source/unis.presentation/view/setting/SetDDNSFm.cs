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
using unis.common.converter;
using System.Runtime.InteropServices;

namespace unis.presentation.view.setting
{
    public partial class SetDDNSFm : BasicStyleFm
    {
        public SetDDNSFm()
        {
            InitializeComponent();
        }

        private void SetDDNSFm_Load(object sender, EventArgs e)
        {
            byte[] d_IsUse = new byte[4];
            byte[] d_UpdateTerm = new byte[4];
            byte[] d_HostName = new byte[SIZE.HOSTNAME + 1]; byte[] l_HostName = new byte[4];
            byte[] d_ContractNo = new byte[SIZE.CONTRACTNO + 1]; byte[] l_ContractNo = new byte[4];
            byte[] dwLen = new byte[4];

            byte retVal = SocketManager.UDBClient.dbRecordRead("tConfig", 4, "",
                "L_DDNS", UDBClient.DefColType.COL_LONG, d_IsUse, 4, dwLen,
                "C_HostName", UDBClient.DefColType.COL_VCHAR, d_HostName, Common.GetLength(d_HostName), l_HostName,
                "C_ContractNo", UDBClient.DefColType.COL_VCHAR, d_ContractNo, Common.GetLength(d_ContractNo), l_ContractNo,
                "L_UpdateTerm", UDBClient.DefColType.COL_LONG, d_UpdateTerm, 4, dwLen);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                int nDDNS = BitConverter.ToInt32(d_IsUse, 0);
                chkUse.Checked = nDDNS == 0 ? false : true;
                string strHostName = Common.GetString(d_HostName, 0, BitConverter.ToInt32(l_HostName, 0));
                string strContractNo = Common.GetString(d_ContractNo, 0, BitConverter.ToInt32(l_ContractNo, 0));
                int nUpdateTerm = BitConverter.ToInt32(d_UpdateTerm, 0);

                strHostName = strHostName.Replace("unis", "");
                strHostName = strHostName.Replace(".unioncomm.co.kr", "\0");
                txtHostName.Text = strHostName;

                //int idx = txtHostName.Text.Find(".unioncomm.co.kr", 0);
                //if(idx > 0) txtHostName.Text.SetAt(idx, '\0');
                //m_iHostName = atoi(txtHostName.Text);

                if (string.IsNullOrEmpty(strContractNo))
                    txtContractNo.Text = "000000000000";
                else
                    txtContractNo.Text = strContractNo;


                if (nUpdateTerm == 0)
                    nUpdateTerm = 120;
                if (nUpdateTerm < 60)
                    cbbUpdateTerm.Text = string.Format("{0} min", nUpdateTerm);
                else
                    cbbUpdateTerm.Text = string.Format("{0} hour", nUpdateTerm / 60);
            }
            else
            {
                cbbUpdateTerm.SelectedIndex = 3;
                txtContractNo.Text = "";
            }

            SocketManager.Client.onSocketReceive += new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);
            chkUse_CheckedChanged(this, new EventArgs());
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DDNS_CONFIGRATION);

            chkUse.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ENABLE);
            lblHost.Text = string.Format("{0} (1 ... 999999999)", MultiLanguage.GetText(MultiLanUnique.TDS_HOST));
            lblContractNo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONTRACTNO);
            lblUpdate.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UPDATE_TERM);
            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnInit.Text = MultiLanguage.GetText(MultiLanUnique.TDM_INITIALIZATION);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
        }

        public override void InitFont()
        {
            base.InitFont();

            btnApply.Font = Font;
            btnInit.Font = Font;
            btnClose.Font = Font;
        }

        private void btnInit_Click(object sender, EventArgs e)
        {
            txtHostName.Text = "";
            cbbUpdateTerm.SelectedIndex = 3;
            txtContractNo.Text = "000000000000";
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            PK_DDNS_CONFIG ddns = new PK_DDNS_CONFIG();
            ddns.IsUse = chkUse.Checked ? (byte)1 : (byte)0;

            if (chkUse.Checked)
            {
                if (!Common.IsNumeric(txtHostName.Text) || Convert.ToInt32(txtHostName.Text) <= 0 || Convert.ToInt32(txtHostName.Text) > 999999999 || txtHostName.Text.Substring(0, 1) == "0")
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_WRONG_DOMAIN));
                    txtHostName.Focus();
                    return;
                }
            }
            else
            {

            }

            string strDomain = string.Format("unis{0}.unioncomm.co.kr", txtHostName.Text);
            Common.memcpy(ddns.HostName, 0, Common.GetBytes(strDomain), 0, Common.GetLength(strDomain));
            Common.memcpy(ddns.ContractNo, 0, Common.GetBytes(txtContractNo.Text), 0, Common.GetLength(txtContractNo.Text));


            int idx = cbbUpdateTerm.Text.IndexOf("hour");
            if (idx > 0)
            {
                string strUpdateTerm = cbbUpdateTerm.Text.Replace("hour", "");
                ddns.UpdateTerm = Convert.ToInt32(string.IsNullOrEmpty(strUpdateTerm) ? "0" : strUpdateTerm);
                ddns.UpdateTerm = ddns.UpdateTerm * 60;
            }
            else
            {
                string strUpdateTerm = cbbUpdateTerm.Text.Replace("hour", "");
                strUpdateTerm = cbbUpdateTerm.Text.Replace("min", "");
                ddns.UpdateTerm = Convert.ToInt32(string.IsNullOrEmpty(strUpdateTerm) ? "0" : strUpdateTerm);
            }

            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)unis.socket.SocketManager.CMD.DDNS_CONFIG;
            ph.Param3[0] = 0x01; // Set
            ph.ExtraDataLen = (ushort)Marshal.SizeOf(ddns);// (PK_DDNS_CONFIG);
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = DataManager.GetExtraCheckSum(DataManager.StructToByte(ddns));
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), DataManager.StructToByte(ddns), false);

            lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_PLEASEWAIT);

            timer1.Start();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            PACKET_HEADER ph = e.PacketHeader;

            if (e.PacketHeader.Command == (byte)unis.socket.SocketManager.CMD.DDNS_CONFIG)
            {
                this.SafeInvoke(l => SetDDNS(ph, e.ExtraData));
            }

        }

        private void SetDDNS(PACKET_HEADER ph, byte[] exData)
        {
            PK_DDNS_CONFIG ddns = new PK_DDNS_CONFIG();

            timer1.Stop();
            if (ph.ExtraDataLen == Marshal.SizeOf(new PK_DDNS_CONFIG()))
            {
                DataManager.ByteToStruct(exData, ddns);
            }

            if (ph.ErrorCode[0] == '0') // 작업 성공
            {
                lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS);
                string strTemp = Common.GetString(ddns.HostName, 0, SIZE.HOSTNAME);
                txtHostName.Text = strTemp;
                txtHostName.Text = txtHostName.Text.Replace("unis", "");
                int idx = txtHostName.Text.IndexOf(".unioncomm.co.kr", 0);
                if (idx > 0) txtHostName.Text = txtHostName.Text.Insert(idx, "\0");

                strTemp = Common.GetString(ddns.ContractNo, 0, SIZE.CONTRACTNO);
                txtContractNo.Text = strTemp;
                chkUse.Checked = ddns.IsUse == 0 ? false : true;

                if (ddns.UpdateTerm < 60)
                    cbbUpdateTerm.Text = string.Format("{0} min", ddns.UpdateTerm);
                else
                    cbbUpdateTerm.Text = string.Format("{0} hour", ddns.UpdateTerm / 60);
            }
            else
            {
                if (Common.GetString(ph.ErrorCode) == "1000")
                    lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNKNOWN_ERROR);
                else if (Common.GetString(ph.ErrorCode) == "1001")
                    lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_REGISTERED_DOMAIN);
                else if (Common.GetString(ph.ErrorCode) == "1002")
                    lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_WRONG_MACADDR);
                else if (Common.GetString(ph.ErrorCode) == "1003")
                    lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ERR_DBUPDATE);
                else if (Common.GetString(ph.ErrorCode) == "1004")
                    lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ERR_DBINSERT);
                else if (Common.GetString(ph.ErrorCode) == "1005")
                    lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ERR_DBREAD);
                else if (Common.GetString(ph.ErrorCode) == "1006")
                    lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_WRONG_IPADDR);
                else if (Common.GetString(ph.ErrorCode) == "1007")
                    lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NOREGISTERED_HOST);
                else if (Common.GetString(ph.ErrorCode) == "1008")
                    lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_WRONG_CONTRACTNO);
                else if (Common.GetString(ph.ErrorCode) == "1009")
                    lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_WRONG_DOMAIN);
                else if (Common.GetString(ph.ErrorCode) == "1010")
                {
                    lblStatus.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), "1010"); // 작업중 타임아웃(Code:1010)
                }
                else
                    lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNKNOWN_ERROR);

            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)unis.socket.SocketManager.CMD.DDNS_CONFIG;
            ph.ClientID = 0;
            ph.TerminalID = 0;
            ph.ErrorCode = Common.ConvertErrorCode((int)ERR.RESPONSE_TIMEOUT);
            ph.ExtraDataLen = 0;
            Client_onSocketReceive(this, new SocketReceivedInfoEvent() { PacketHeader = ph });
        }

        private void chkUse_CheckedChanged(object sender, EventArgs e)
        {
            txtContractNo.Enabled = false;

            if (chkUse.Checked)
            {
                txtHostName.Enabled = true;
                cbbUpdateTerm.Enabled = true;
            }
            else
            {
                txtHostName.Enabled = false;
                cbbUpdateTerm.Enabled = false;
            }
        }

        private void SetDDNSFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SocketManager.Client.onSocketReceive -= new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);

        }


    }
}

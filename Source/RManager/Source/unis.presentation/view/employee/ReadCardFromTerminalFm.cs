using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.common.converter;
using unis.datamodel;
using unis.socket;

namespace unis.presentation.view.employee
{
    public partial class ReadCardFromTerminalFm : BasicStyleFm
    {
        public List<string> CardList { get; set; }

        private int m_TerminalID;

        public ReadCardFromTerminalFm()
        {
            InitializeComponent();

            SocketManager.Client.onSocketReceive += new EventHandler<SocketReceivedInfoEvent>(Client_onClientInfo);
        }

        private void ReadCardFromTerminalFm_Load(object sender, EventArgs e)
        {
            foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
            {
                if (t.Type != 2)
                {
                    cbbTerminal.Items.Add(string.Format("{0} : {1}", t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), t.Name));

                    if (SystemConfig.RemoteConfig.General.FPRegTerminal == t.ID)
                        cbbTerminal.Text = string.Format("{0} : {1}", t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), t.Name);
                }
            }

            CardList = new List<string>();

            if (SystemConfig.RemoteConfig.General.FPRegTerminal == 0)
                cbbTerminal.SelectedIndex = 0;
        }

        public override void InitControlText()
        {
            base.InitControlText();

            lblTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL);
            //btnEnroll.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ENROLL);
            //btnRemove.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            //btnBack.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PREV);
            btnRead.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CARDREADING);
            btnFinish.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINISH);
            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CANCEL);

            //txtFind.WaterMarkContensText = MultiLanguage.GetText(MultiLanUnique.TDT_SEARCH_TERMINAL);
        }

        public override void InitFont()
        {
#if _UNIS_BASIC
            // [읽기]
            btnRead.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnRead.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnRead.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnRead.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);

            // [완료]
            btnFinish.BackColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnFinish.ButtonColor = System.Drawing.Color.FromArgb(55, 66, 185);
            btnFinish.ButtonDownColor = System.Drawing.Color.FromArgb(102, 158, 255);
            btnFinish.ButtonTextDownColor = System.Drawing.Color.FromArgb(0, 0, 0);
#endif
            base.InitFont();
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            lsbData.Items.Clear();
            if (CardList != null)
                CardList.Clear();

            if (cbbTerminal.SelectedIndex < 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SELECTTERMINAL)); // Please select terminal to register a fingerprint
                return;
            }

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.REQUEST_CARDNUMBER;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = m_TerminalID;
            ph.Param1 = 0x02;
            ph.Param2 = 10;
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph));

            btnRead.Enabled = false;
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        void Client_onClientInfo(object sender, SocketReceivedInfoEvent e)
        {
            if (e.PacketHeader.Command == (byte)SocketManager.CMD.REQUEST_CARDNUMBER)
            {
                string strCardNo = Common.GetString(e.ExtraData);

                this.SafeInvoke(s => lsbData.Items.Add(strCardNo));
                CardList.Add(strCardNo);

                this.SafeInvoke(s => btnRead.Enabled = true);
            }
        }

        private void cbbTerminal_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(cbbTerminal.Text))
            {
                m_TerminalID = Convert.ToInt32(Common.GetCode(cbbTerminal.Text));
            }
        }

        private void ReadCardFromTerminalFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SocketManager.Client.onSocketReceive -= new EventHandler<SocketReceivedInfoEvent>(Client_onClientInfo);
        }




    }
}

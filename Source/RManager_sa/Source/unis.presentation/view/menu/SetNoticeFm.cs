using System;
using System.Collections.Generic;
using System.Windows.Forms;

using unis.common;
using unis.datamodel;
using unis.socket;
using System.Runtime.InteropServices;
using unis.common.converter;

namespace unis.presentation.view.menu.tool
{
    public partial class SetNoticeFm : BasicStyle3Fm
    {
        int m_nTerminalID;

        int ntidx;
        public int m_TerminalCheckedIndex
        {
            get { return ntidx; }
            set { ntidx = value; }
        }

        PUBLIC_NOTICE_MESSAGE m_Notice = new PUBLIC_NOTICE_MESSAGE();
        byte m_Operation;

        public SetNoticeFm()
        {
            InitializeComponent();

            //단말기 목록 추가
            int nCount = SystemConfig.TerminalInfo.Count;
            //SystemConfig.TerminalInfo.Sort();
            Terminal[] terminalArr = SystemConfig.TerminalInfo.GetTerminals().ToArray();

            string strID = "";
            string strName = "";

            lsvTerminal.Items.Clear();
            for (int i = 0; i < nCount; i++)
            {
                strID = terminalArr[i].ID.ToString();
                strName = terminalArr[i].Name;

                ListViewItem lvi = new ListViewItem("");
                if (terminalArr[i].Status > 0)
                    lvi.Checked = true;
                lvi.SubItems.Add(strID);
                lvi.SubItems.Add(strName);
                lvi.SubItems.Add("");
                lsvTerminal.Items.Add(lvi);
            }

            m_TerminalCheckedIndex = -1;

            SocketManager.Client.onSocketReceive += new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);
        }

        public override void InitControlText()
        {
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MESSAGE_BROADCAST);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_SENDNOTICE);

            dtPeriodStart.CustomFormat = MultiLanguage.GetText(MultiLanUnique.TDF_SET_DTYYMMDD1);
            dtPeriodEnd.CustomFormat = MultiLanguage.GetText(MultiLanUnique.TDF_SET_DTYYMMDD1);

            lbNotice.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MESSAGE);
            lbPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PERIOD);
            lbTimeZone.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TIMEZONE);
            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SETTINGS);
            btnReset.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLEAR);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            gbNotice.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INPUTINFO);

            dtZoneStart.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
            dtZoneEnd.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 0);
            dtZoneStart.CustomFormat = "HH:mm";
            dtZoneEnd.CustomFormat = "HH:mm";

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_status.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STATUS);
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private int GetNextCheckedItem(int nindex)
        {
            if (lsvTerminal.Items.Count < nindex) return -1;

            for (int i = nindex; i < lsvTerminal.Items.Count; i++)
            {
                if (lsvTerminal.Items[i].Checked)
                    return i;
            }
            return -1;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            string strNotice = txtNotice.Text;
            byte[] tmpBuff = Common.GetBytes(strNotice);
            if (tmpBuff.Length > SIZE.MESSAGE)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATALENGTH));
                return;
            }

            m_Operation = 0x00;

            if (lsvTerminal.CheckedItems.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }
            if (dtPeriodStart.Value > dtPeriodEnd.Value)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATE));
                dtPeriodEnd.Focus();
                return;
            }
            if (dtZoneStart.Value > dtZoneEnd.Value)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_RANGE));
                dtZoneEnd.Focus();
                return;
            }

            m_Notice = new PUBLIC_NOTICE_MESSAGE();
            m_Notice.Length = (short)Marshal.SizeOf(new PUBLIC_NOTICE_MESSAGE());
            m_Notice.Year1 = (short)dtPeriodStart.Value.Year;
            m_Notice.Month1 = (byte)dtPeriodStart.Value.Month;
            m_Notice.Day1 = (byte)dtPeriodStart.Value.Day;

            m_Notice.Year2 = (short)dtPeriodEnd.Value.Year;
            m_Notice.Month2 = (byte)dtPeriodEnd.Value.Month;
            m_Notice.Day2 = (byte)dtPeriodEnd.Value.Day;

            m_Notice.Hour1 = (byte)dtZoneStart.Value.Hour;
            m_Notice.Minute1 = (byte)dtZoneStart.Value.Minute;

            m_Notice.Hour2 = (byte)dtZoneEnd.Value.Hour;
            m_Notice.Minute2 = (byte)dtZoneEnd.Value.Minute;

            Common.memcpy(m_Notice.message, 0, tmpBuff, 0, tmpBuff.Length);

            SendNoticeMsg();
        }

        private void SendNoticeMsg()
        {
            m_TerminalCheckedIndex = GetNextCheckedItem(m_TerminalCheckedIndex + 1);

            if (m_TerminalCheckedIndex == -1)
            {
                btnApply.Enabled = true;
                btnReset.Enabled = true;
                return;
            }

            m_nTerminalID = int.Parse(lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[1].Text);

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.SEND_ALL_NOTICE;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = m_nTerminalID;
            ph.Param3[0] = m_Operation;
            ph.ExtraDataLen = (byte)Marshal.SizeOf(new PUBLIC_NOTICE_MESSAGE());
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            ph.ExtraCheckSum += DataManager.GetExtraCheckSum(DataManager.StructToByte(m_Notice));

            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), DataManager.StructToByte(m_Notice), false);

            lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[3].Text = Global.strProcessing;
            lsvTerminal.Items[m_TerminalCheckedIndex].Selected = true;

            btnApply.Enabled = false;
            btnReset.Enabled = false;

            timer_sync.Start();
        }

        private void timer_sync_Tick(object sender, EventArgs e)
        {
            timer_sync.Stop();

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.SEND_ALL_NOTICE;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = m_nTerminalID;
            ph.ErrorCode = Common.ConvertErrorCode((int)ERR.RESPONSE_TIMEOUT); // Server Response TimeOut
            ph.ExtraDataLen = 0;
            Client_onSocketReceive(this, new SocketReceivedInfoEvent() { PacketHeader = ph });

        }

        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            PACKET_HEADER ph = e.PacketHeader;

            if (ph.Command == (byte)SocketManager.CMD.SEND_ALL_NOTICE)
            {
                this.SafeInvoke(l =>
                 {
                     timer_sync.Stop();

                     if (ph.ErrorCode[0] == '0')
                     {
                         lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[3].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);

                         DBFunction dbFunc = new DBFunction();
                         dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL_CONTROL, LOG.DETAIL_SEND_NOTICE, LOG.PROC_SEND, ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), Common.GetString(m_Notice.message));

                     }
                     else if (Common.GetString(ph.ErrorCode).Equals("1010") == true)
                     {
                         lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[3].Text = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                     }
                     else
                     {
                         lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[3].Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNSUPPORTED_FUNCTION);
                     }

                     SendNoticeMsg();
                 });
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            m_Operation = 0x01;

            if (lsvTerminal.CheckedItems.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            SendNoticeMsg();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SetNoticeFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SocketManager.Client.onSocketReceive -= new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);

        }
    }
}

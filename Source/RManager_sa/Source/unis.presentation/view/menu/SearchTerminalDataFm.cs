using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.common.converter;
using unis.datamodel;
using unis.socket;

namespace unis.presentation.view.menu
{
    public partial class SearchTerminalDataFm : BasicStyle3Fm
    {
        List<Terminal> m_terminal;
        int m_nSelectedTerminal;

        public SearchTerminalDataFm()
        {
            InitializeComponent();

            SocketManager.Client.onSocketReceive += Client_onSocketReceive;
        }

        private void SearchTerminalDataFm_Load(object sender, EventArgs e)
        {
            foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
            {
                string strID = t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');
                string strName = t.Name;

                ListViewItem lvi = new ListViewItem();
                if (t.Status > 0)
                    lvi.Checked = true;
                lvi.SubItems.Add(strID);
                lvi.SubItems.Add(strName);
                lvi.SubItems.Add("");
                lsvTerminal.Items.Add(lvi);
            }
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL_DATA_QUERY);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TERMINAL_DATA_QUERY);

            lblTarget.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CONDITION_SETTING);
            lblDetail.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DETAIL_CONDITION);
            //lblCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            lblFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);

            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDM_SEARCH);
            btnSaveFile.Text = MultiLanguage.GetText(MultiLanUnique.TDM_FILESAVE);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_status.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STATUS);

            cbbTarget.Items.Clear();            
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_USER));
            cbbTarget.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL));
            cbbTarget.SelectedIndex = 0;  //RQA Unis_0631 위치이동

            
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void cbbTarget_SelectedIndexChanged(object sender, EventArgs e)
        {

            lsvData.Items.Clear();
            lsvData.Columns.Clear();

            ArrayList m_strColArray = new ArrayList();
            m_strColArray.Clear();
            m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALID));
            m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_TERMINALNAME));

            switch (cbbTarget.SelectedIndex)
            {
                case 0: // User	
                  m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_USERID));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NAME));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT));
                  
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_STATUS));
                    break;
                case 1: // Terminal
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_USERID));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_NAME));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH));
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT));
                    
                    m_strColArray.Add(MultiLanguage.GetText(MultiLanUnique.TDS_STATUS));
                    break;
            }

            lsvData.Columns.Insert(0, MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL), 30, HorizontalAlignment.Center); // Check Column
            for (int i = 0; i < m_strColArray.Count; i++)
            {
                lsvData.Columns.Insert(i + 1, (string)m_strColArray[i], 100, HorizontalAlignment.Center); // Check Column
            }

            //if (cbbCode.Items.Count > 0) cbbCode.SelectedIndex = 0;
            txtFind.Text = "";
            txtFind.Focus();

            switch (cbbTarget.SelectedIndex)
            {
                case 0: // 사용자로 조회   
                    //lblCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL);

                    cbbDetail.Items.Clear();
                    //cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                    foreach (User item in SystemConfig.UserInfo.GetUsers())
                    {
                        cbbDetail.Items.Add(string.Format("{0} : {1}", item.ID, item.Name));
                    }
                    cbbDetail.SelectedIndex = 0;

                    //cbbCode.Items.Clear();
                    //cbbCode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                    //foreach (Terminal item in SystemConfig.TerminalInfo.GetTerminals())
                    //{
                    //    cbbCode.Items.Add(string.Format("{0} : {1}", item.ID, item.Name));
                    //}
                    //cbbCode.SelectedIndex = 0;

                    break;
                case 1: // 단말기로 조회                  
                    //lblCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USER);

                    cbbDetail.Items.Clear();
                    cbbDetail.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                    foreach (Terminal item in SystemConfig.TerminalInfo.GetTerminals())
                    {
                        cbbDetail.Items.Add(string.Format("{0} : {1}", item.ID, item.Name));
                    }
                    cbbDetail.SelectedIndex = 0;

                    //cbbCode.Items.Clear();
                    //cbbCode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL));
                    //foreach (User item in SystemConfig.UserInfo.GetUsers())
                    //{
                    //    cbbCode.Items.Add(string.Format("{0} : {1}", item.ID, item.Name));
                    //}
                    //cbbCode.SelectedIndex = 0;

                    break;

            }

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            m_terminal = new List<Terminal>();

            if ((cbbTarget.SelectedIndex == 0) || (cbbTarget.SelectedIndex == 1 && cbbDetail.SelectedIndex == 0)) // 모든 단말기
            {
                foreach (Terminal item in SystemConfig.TerminalInfo.GetTerminals())
                {
                    if (item.Status > 0)
                        m_terminal.Add(item);
                }
            }
            else
            {
                int nTid = 0;
                if (cbbTarget.SelectedIndex == 1)
                    nTid = Convert.ToInt32(Common.GetCode(cbbDetail.Text));

                Terminal t = SystemConfig.TerminalInfo.GetTerminal(nTid);
                m_terminal.Add(t);
            }

            if (m_terminal.Count == 0)
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NOSET_TERMINAL));

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            lsvData.Items.Clear();
            m_nSelectedTerminal = -1;

            GetTerminalUser();
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            if (lsvData.CheckedItems.Count < 1)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SELECTRECORD));
                return;
            }
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text Files (*.csv) |*.csv";
            sfd.FileName = string.Format("TerminalData_{0}.csv", DateTime.Now.ToString("yyyyMMdd"));
            if (sfd.ShowDialog(this) == DialogResult.Cancel) return;

            if (sfd.FileName.EndsWith("csv") == false)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_FORMAT));
                return;
            }

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            lsvData.SaveTextFile(sfd.FileName, 1);

            WaitDialog.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void picTerminal_Click(object sender, EventArgs e)
        {
            if (lsvTerminal.Visible)
                lsvTerminal.Visible = false;
            else
                lsvTerminal.Visible = true;
        }

        #region 단말기 사용자 가져오기
        private readonly object _syncReceivedLock = new object();
        int m_upcount, m_upbase;
        int m_TerminalID;

        private void GetTerminalUser()
        {
            lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MSG_PLEASEWAIT);

            m_upbase = 0;
            m_upcount = 0;

            m_nSelectedTerminal++;
            if (m_terminal.Count > m_nSelectedTerminal)
                m_TerminalID = m_terminal[m_nSelectedTerminal].ID;
            else
            {
                WaitDialog.Close();
                lblStatus.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDF_RESULT_SEARCH), lsvData.Items.Count);
                return;
            }

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK; //0x21;
            ph.Command = (byte)SocketManager.CMD.SEND_USER3;
            ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
            ph.TerminalID = m_TerminalID;
            ph.Param3[0] = 0x03; // Get Count
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

            this.SafeInvoke(l => timer_event.Start());
        }


        private void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            lock (_syncReceivedLock)
            {
                PACKET_HEADER bh = e.PacketHeader;
                byte[] exBuff = e.ExtraData == null ? null : (byte[])e.ExtraData.Clone();

                if (bh.Command == (byte)SocketManager.CMD.SEND_USER3_FACE)
                {
                    //this.SafeInvoke(l => timer_event.Stop());
                    //this.SafeInvoke(l => GetUserFaceData(bh, e.ExtraData));
                }
                else if (bh.Command == (byte)SocketManager.CMD.SEND_USER3)
                {
                    this.SafeInvoke(l => timer_event.Stop());
                    switch (bh.Param3[0]) // Sub Parameter
                    {
                        case 0x01: // Add User
                            break;
                        case 0x02: // Delete User
                            //this.SafeInvoke(l => DeleteUser(bh));
                            break;
                        case 0x03: // Get User Count
                            this.SafeInvoke(l => GetUserCount(bh));
                            break;
                        case 0x04: // Get User Info
                            this.SafeInvoke(l => GetUserInfo(bh, e.ExtraData));
                            break;
                        //case 0x06: // Get User Data
                        //    this.SafeInvoke(l => GetUserData(bh, e.ExtraData));
                        //    break;
                    }
                }
            }
        }

        private void GetUserCount(PACKET_HEADER bh)
        {
            m_upcount = bh.Param2;
            if (bh.ErrorCode[0] == '0')
            {
                if (m_upcount > m_upbase)
                {
                    bh = new PACKET_HEADER();
                    bh.Start = SocketManager.START_MARK; //0x21;
                    bh.Command = (byte)SocketManager.CMD.SEND_USER3;
                    bh.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
                    bh.TerminalID = m_TerminalID;
                    bh.Param1 = m_upbase;
                    if ((m_upcount - m_upbase) > SIZE.MAX_USERUPCOUNT)
                        bh.Param2 = SIZE.MAX_USERUPCOUNT;
                    else
                        bh.Param2 = m_upcount - m_upbase;
                    bh.Param3[0] = 0x04; // Get User Info
                    bh.ExtraDataLen = 0;
                    bh.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(bh));
                    bh.ExtraCheckSum = 0;
                    SocketManager.Client.SendMessage(DataManager.StructToByte(bh), false);

                    timer_event.Start();
                }
                else
                {
                    lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NONE_TERMINAL_USER);
                }
            }
            else
            {
                WaitDialog.Close();
                lblStatus.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), Common.GetString(bh.ErrorCode));
            }
        }

        private void GetUserInfo(PACKET_HEADER bh, byte[] exData)
        {
            try
            {
                if (bh.ErrorCode[0] == '0')
                {
                    m_upbase = bh.Param1 + bh.Param2;
                    int index = 0;
                    byte[] tempArr = new byte[Marshal.SizeOf(new PK_USER_INFO())];
                    for (int i = 0; i < bh.Param2; i++)
                    {
                        PK_USER_INFO userInfo = new PK_USER_INFO();
                        Common.memcpy(tempArr, 0, exData, index, Marshal.SizeOf(new PK_USER_INFO()));
                        userInfo = (PK_USER_INFO)DataManager.ByteToStruct(tempArr, userInfo);
                        index += Marshal.SizeOf(new PK_USER_INFO());
                        string strName = Common.GetString(userInfo.UserName);
                        int AuthValue = userInfo.Property;
                        AuthValue += userInfo.Property_Ex << 8;

                        
                        if (cbbTarget.SelectedIndex == 0)  // 사용자가 존재하는 단말기 찾기
                        {
                            string[] strArr = cbbDetail.Text.Split(':');
                            int nID = Convert.ToInt32(strArr[0]);
                            //string strName = strArr[1].Trim();
                            if (userInfo.UserID == nID) // 존재 한다면
                            {
                                User usr = SystemConfig.UserInfo.GetUser(userInfo.UserID);
                                if (usr == null)
                                {
                                    usr = new User();
                                    usr.ID = userInfo.UserID;
                                    usr.Name = strName;
                                    usr.AuthValue = AuthValue;
                                    AddUserList(usr, MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG101));
                                }
                                else
                                {
                                    if (usr.Name != strName.Replace("\0", "") || usr.AuthValue != AuthValue)
                                        AddUserList(usr, MultiLanguage.GetText(MultiLanUnique.TDS_DIFFERENT_SERVERANDTERMINAL));
                                    else
                                        AddUserList(usr);
                                }

                                this.SafeInvoke(s => GetTerminalUser());
                                return;
                            }
                        }
                        else if (cbbTarget.SelectedIndex == 1) // 단말기에 존재하는 사용자 조회
                        {
                            User usr = SystemConfig.UserInfo.GetUser(userInfo.UserID);
                            if (usr == null)
                            {
                                usr = new User();
                                usr.ID = userInfo.UserID;
                                usr.Name = strName;
                                usr.AuthValue = AuthValue;
                                AddUserList(usr, MultiLanguage.GetText(MultiLanUnique.TDS_IMKEY_MSG101));
                            }
                            else
                            {
                                if (usr.Name != strName.Replace("\0", "") || usr.AuthValue != AuthValue)
                                    AddUserList(usr, MultiLanguage.GetText(MultiLanUnique.TDS_DIFFERENT_SERVERANDTERMINAL));
                                else
                                    AddUserList(usr);
                            }
                        }                        

                        WaitDialog.Message( string.Format("{0} [{1}]", Global.strProcessing, string.Format("{0} : {1}", m_terminal[m_nSelectedTerminal].ID, m_terminal[m_nSelectedTerminal].Name)), bh.Param1 + i, m_upcount);
                    }

                    if (m_upcount > m_upbase)
                    {
                        bh = new PACKET_HEADER();
                        bh.Start = SocketManager.START_MARK; //0x21;
                        bh.Command = (byte)SocketManager.CMD.SEND_USER3;
                        bh.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
                        bh.TerminalID = m_TerminalID;
                        bh.Param1 = m_upbase;
                        if ((m_upcount - m_upbase) > SIZE.MAX_USERUPCOUNT)
                            bh.Param2 = SIZE.MAX_USERUPCOUNT;
                        else
                            bh.Param2 = m_upcount - m_upbase;
                        bh.Param3[0] = 0x04; // Get User Info
                        bh.ExtraDataLen = 0;
                        bh.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(bh));
                        bh.ExtraCheckSum = 0;
                        SocketManager.Client.SendMessage(DataManager.StructToByte(bh), false);

                        this.SafeInvoke(l => timer_event.Start());
                    }
                    else
                    {
                        this.SafeInvoke(s => GetTerminalUser());

                    }
                }
                else
                {
                    lblStatus.Text = string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_ERR_PROCESS), Common.GetString(bh.ErrorCode));

                    WaitDialog.Close();
                }

            }
            catch (Exception e)
            {
                lblStatus.Text = e.Message;

                WaitDialog.Close();
            }
        }

        private void timer_event_Tick(object sender, EventArgs e)
        {
            timer_event.Stop();

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK; //0x21;
            ph.Command = (byte)SocketManager.CMD.SEND_USER3;
            ph.ClientID = SystemConfig.CID; // 서버에서 받아온 클라이언트 ID
            ph.TerminalID = m_TerminalID;
            ph.Param3[0] = 0x03; //GetCount // m_CmdFlag;
            ph.ErrorCode = Common.GetBytes("1010");
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;

            SocketReceivedInfoEvent sre = new SocketReceivedInfoEvent();
            sre.PacketHeader = ph;
            Client_onSocketReceive(this, sre);
        }

        #endregion

        private void AddUserList(User usr, string status = "")
        {
            ListViewItem lvi = new ListViewItem();
            lvi.SubItems.Add(m_terminal[m_nSelectedTerminal].ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
            lvi.SubItems.Add(m_terminal[m_nSelectedTerminal].Name);
            lvi.SubItems.Add(usr.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
            lvi.SubItems.Add(usr.Name);
            lvi.SubItems.Add(usr.Unique);
            
            lsvData.Items.Add(lvi);
        }

        private void txtFind_TextChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < cbbDetail.Items.Count; i++)
            {
                if (cbbDetail.Items[i].ToString().Contains(txtFind.Text))
                {
                    cbbDetail.SelectedIndex = i;
                    return;
                }
            }
        }

        private void SearchTerminalDataFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SocketManager.Client.onSocketReceive -= Client_onSocketReceive;
        }

        private void lblFind_Click(object sender, EventArgs e)
        {

        }







    }
}

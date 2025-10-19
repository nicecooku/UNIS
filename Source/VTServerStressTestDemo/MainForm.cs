using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace VTServerStressTestDemo
{
    public partial class MainForm : Form
    {

        string m_ServerIP;
        int m_ServerPort;

        int m_TerminalStartID;
        int m_TerminalEndID;

        int m_PollingTime;
        int m_AuthTime;

        List<SocketClient> m_SocketList;

        SendPacketStructure m_SendPacket;

        Thread m_PollingThread;
        Thread m_AuthThread;

        Dictionary<int, DateTime> m_ResponseTime = new Dictionary<int, DateTime>();

        List<byte[]> m_FPBuff;
        int m_nFPIndex = 0;

        double m_nProcTotalTime;
        int m_nProcTotalCount;

        private static readonly object _syncLock = new object();
        private static readonly object _syncResponseLock = new object();

        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblStatus.Text = "";


            cbbKeybox_alarm.Items.Add("1 : Toxic키 실패 – 이중 인증");
            cbbKeybox_alarm.Items.Add("2 : 중요키 실패 – 한사람이 2개 이상의 중요키를 가져갈 수 없음");
            cbbKeybox_alarm.Items.Add("3 : 키그룹 실패 – 한그룹에 있는 키를 동시에 2개 이상 가져갈 수 없음");
            cbbKeybox_alarm.Items.Add("10 - 지정된 시간에 반환되지 않을 경우 알림");
            cbbKeybox_alarm.Items.Add("11 – 키가 지정된 시간 이후에 반환될 경우 알림");
            cbbKeybox_alarm.Items.Add("12 – 다른 사람에게 키가 반환될 경우 알림");
            cbbKeybox_alarm.Items.Add("13 – 권한이 없는 사용자가 키를 반납할 경우 알림");
            cbbKeybox_alarm.Items.Add("14 - 잘못된 Slot에 Key를 삽입하였을 경우 알림");
            cbbKeybox_alarm.Items.Add("15 - 특정 시간 동안 문이 닫히지 않을 경우 알림");
            cbbKeybox_alarm.Items.Add("16 – 키 박스 전원 상태 알림");
            cbbKeybox_alarm.Items.Add("17 – 키 박스 강제 열림 알림");

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "";

            m_ServerIP = txtServerIP.Text;
            m_ServerPort = Convert.ToInt32(txtServerPort.Text);

            m_TerminalStartID = Convert.ToInt32(txtStartTID.Text);
            m_TerminalEndID = Convert.ToInt32(txtEndTID.Text);
            if (m_TerminalStartID > m_TerminalEndID)
            {
                MessageBox.Show("Start is greater than end.");
                txtStartTID.Focus();
                return;
            }
            if ((m_TerminalEndID - m_TerminalStartID) > 100)
            {
                MessageBox.Show("Max Count 100.");
                txtEndTID.Focus();
                return;
            }



            m_SocketList = new List<SocketClient>();
            m_SendPacket = new SendPacketStructure();


            m_PollingTime = Convert.ToInt32(txtPollingTime.Text) * 1000;
            m_PollingThread = new Thread(new ThreadStart(PollingStatus));
            //m_PollingThread.Start();

            cbbTID.Items.Clear();
            for (int i = m_TerminalStartID; i <= m_TerminalEndID; i++)
            {
                ConnectServer(i);
                cbbTID.Items.Add(i.ToString());
            }


            grbTerminalInfo.Enabled = false;
            grbServerInfo.Enabled = false;
            grbAuthInfo.Enabled = true;

            btnStart.Enabled = false;
            btnStop.Enabled = true;

            lblFPCount.Text = "";

        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "";

            if (m_PollingThread != null || m_PollingThread.IsAlive)
                m_PollingThread.Abort();

            //timer_poll.Stop();
            timer_auth.Stop();

            lock (_syncLock)
            {
                foreach (SocketClient item in m_SocketList)
                {
                    m_SendPacket.TerminalLogOff(item);
                    item.Close();

                    ListViewItem lvi = new ListViewItem(item.TerminalID.ToString());
                    lvi.SubItems.Add("Close Success!");
                    lsvInfo.Items.Insert(0, lvi);
                }

                m_SocketList.Clear();
            }

            grbTerminalInfo.Enabled = true;
            grbServerInfo.Enabled = true;
            grbAuthInfo.Enabled = false;

            btnStart.Enabled = true;
            btnStop.Enabled = false;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (m_SocketList != null && m_SocketList.Count > 0)
                btnStop.PerformClick();

            this.Close();
        }

        private void btnAuthStart_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "";

            if (rdbFP.Checked && rdbN.Checked && (m_FPBuff == null || m_FPBuff.Count < 1))
            {
                lsbError.Items.Add("Select FP File");
                MessageBox.Show("Select FP File");

                btnFPFile.PerformClick();
                return;
            }

            m_AuthTime = Convert.ToInt32(txtAuthTime.Text) * 1000;

            btnAuthStart.Enabled = false;
            btnAuthStop.Enabled = true;

            timer_auth.Interval = m_AuthTime;
            timer_auth.Start();

            ListViewItem lvi = new ListViewItem();
            lvi.SubItems.Add("Start Authentication Test!");
            lsvInfo.Items.Insert(0, lvi);
        }

        private void btnAuthStop_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "";

            m_nProcTotalCount = 0;
            m_nProcTotalTime = 0;
            m_ResponseTime.Clear();

            btnAuthStart.Enabled = true;
            btnAuthStop.Enabled = false;
            timer_auth.Stop();

            ListViewItem lvi = new ListViewItem();
            lvi.SubItems.Add("Stop Authentication Test!");
            lsvInfo.Items.Insert(0, lvi);

            MessageBox.Show(string.Format("Ave.Time : {0}", lblAveTime.Text));
        }


        #region Connect server
        private bool ConnectServer(int tid)
        {
            try
            {
                // 서버 연결
                SocketClient Client = new SocketClient();
                Client.TerminalID = tid;
                Client.TerminalIP = GetipAddress();

                Client.onSocketReceive += Client_onSocketReceive;

                if (Client.Connect(m_ServerIP, m_ServerPort))
                {
                    //  성공                           
                    m_SendPacket.TerminalLogon(Client);

                    ListViewItem lvi = new ListViewItem(tid.ToString());
                    lvi.SubItems.Add("Connection Success!");
                    lsvInfo.Items.Insert(0, lvi);
                }
                else
                {
                    MessageBox.Show("Server connection failed!", "Warning");
                    lsbError.Items.Add("Server connection failed!");
                    return false;
                }

                lock (_syncLock)
                    m_SocketList.Add(Client);

            }
            catch (Exception ex)
            {
                lsbError.Items.Add(ex.ToString());
                return false;
            }
            return true;
        }

        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            PACKET_HEADER ph = e.PacketHeader;

            SocketClient client = (SocketClient)sender;

            switch ((VTServerStressTestDemo.SocketClient.CMD)e.PacketHeader.Command)
            {
                #region UNIS Standard
                case SocketClient.CMD.NOTIFY_LOGON:
                    ListViewItem lvi = new ListViewItem(client.TerminalID.ToString());
                    lvi.SubItems.Add("Logon Success!");
                    //lsvInfo.Items.Insert(0, lvi);
                    this.Invoke(new MethodInvoker(delegate { lsvInfo.Items.Insert(0, lvi); }));

                    m_SendPacket.SendFirmwareVersion(client);
                    break;
                case SocketClient.CMD.NOTIFY_LOGOFF:
                    break;
                case SocketClient.CMD.REQUEST_FWVERSION:
                    m_PollingThread.Start();
                    break;
                case SocketClient.CMD.NOTIFY_STATUS:
                    {
                        InsertMsg(true, ph.TerminalID, "<-- Response from server", "");

                    }
                    break;
                case SocketClient.CMD.REQUEST_AUTH_METHOD:
                    {//string strEx = Encoding.Default.GetString(e.ExtraData, 0, e.ExtraData.Length);
                        //m_SendPacket.SendCertifiedResult(client, (short)ph.Param1, 0, 3, 0);

                        double nTime = 0;
                        lock (_syncResponseLock)
                        {
                            if (m_ResponseTime.ContainsKey(ph.TerminalID))
                            {
                                DateTime retDT = m_ResponseTime[ph.TerminalID];
                                TimeSpan resTime = DateTime.Now - retDT;
                                nTime = resTime.TotalSeconds;

                                m_ResponseTime.Remove(ph.TerminalID);
                            }
                        }

                        if (ph.Param1 > 0)
                            InsertMsg(true, ph.TerminalID, string.Format("Authentication successful! UID:{0}", ph.Param1), nTime.ToString());
                        else
                            InsertMsg(true, ph.TerminalID, string.Format("Authentication failed!! UID:{0} -> ErrorCode:({1})", ph.Param1, Encoding.Default.GetString(ph.ErrorCode, 0, ph.ErrorCode.Length)), nTime.ToString());

                        SetResTime(nTime);

                        break;
                    }
                case SocketClient.CMD.REQUEST_SERVER_AUTH:
                    {//m_SendPacket.SendCertifiedResult(client, (short)ph.Param1, ph.Param3[0], ph.Param3[1], ph.Param3[2]);

                        double nTime = 0;
                        lock (_syncResponseLock)
                        {
                            if (m_ResponseTime.ContainsKey(ph.TerminalID))
                            {
                                DateTime retDT = m_ResponseTime[ph.TerminalID];
                                TimeSpan resTime = DateTime.Now - retDT;
                                nTime = resTime.TotalSeconds;

                                m_ResponseTime.Remove(ph.TerminalID);
                            }
                        }

                        if (ph.Param1 > 0 && ph.Param3[2] == 0)
                            InsertMsg(true, ph.TerminalID, string.Format("Authentication successful! UID:{0}", ph.Param1), nTime.ToString());
                        else
                            InsertMsg(true, ph.TerminalID, string.Format("Authentication failed!! UID:{0} -> Reuslt:{1} , ErrorCode:({2})", ph.Param1, ph.Param3[2], Encoding.Default.GetString(ph.ErrorCode, 0, ph.ErrorCode.Length)), nTime.ToString());

                        SetResTime(nTime);

                        break;
                    }
                case SocketClient.CMD.NOTIFY_CERTIFIED_RESULT_2:
                    {
                        double nTime = 0;
                        lock (_syncResponseLock)
                        {
                            if (m_ResponseTime.ContainsKey(ph.TerminalID))
                            {
                                DateTime retDT = m_ResponseTime[ph.TerminalID];
                                TimeSpan resTime = DateTime.Now - retDT;
                                nTime = resTime.TotalSeconds;

                                m_ResponseTime.Remove(ph.TerminalID);
                            }
                        }

                        InsertMsg(true, ph.TerminalID, string.Format("Authentication result! UID:{0}", ph.Param1), nTime.ToString());

                        SetResTime(nTime);

                    }
                    break;
                case SocketClient.CMD.SEND_USER3:
                    {
                        // PACKET_HEADER ph = new PACKET_HEADER();                      
                        ph.Command = (byte)SocketClient.CMD.SEND_USER3;
                        ph.TerminalID = e.PacketHeader.TerminalID;
                        ph.Param1 = e.PacketHeader.Param1;
                        ph.Param3[0] = 0x01;
                        ph.ExtraDataLen = 0;
                        ph.ExtraCheckSum = 0;
                        client.SendMessage(Util.StructToByte(ph));

                        Thread.Sleep(500);
                    }
                    break;
                case SocketClient.CMD.SEND_USER3_FACE:
                    {
                        ph.Command = (byte)SocketClient.CMD.SEND_USER3_FACE;
                        client.SendMessage(Util.StructToByte(ph));
                    }
                    break;

                #endregion

                #region Russia KeyBox
                case SocketClient.CMD.REQUEST_KEYBOX_STATUS:
                    byte[] buff = new byte[100000];
                    int keyCount = Convert.ToInt32(txtKeybox_keyCount.Text);
                    ph.Param3[0] = 1;
                    ph.Param3[1] = (byte)keyCount;
                    ph.HeaderCheckSum = Util.GetHeaderCheckSum(Util.StructToByte(ph));
                    int csSize = Marshal.SizeOf(new cpf_status());
                    ph.ExtraDataLen = (ushort)(csSize * keyCount);
                    for (byte i = 0; i < keyCount; i++)
                    {
                        cpf_status cs = new cpf_status();
                        cs.MCnum = 1;
                        cs.CPFnum = (byte)(i + 1);
                        cs.type = 2;
                        //cs.data[1] = chkKeybox_keyStatus.Checked ? (byte)1 : (byte)0;
                        cs.data = new byte[] { 0, chkKeybox_keyStatus.Checked ? (byte)1 : (byte)0, 2, 3, 4, 0, 0, 0 };
                        Buffer.BlockCopy(Util.StructToByte(cs), 0, buff, i * csSize, csSize);
                    }
                    client.SendMessage(Util.StructToByte(ph), buff, ph.ExtraDataLen, false);
                    break;
                case SocketClient.CMD.NOTIFY_KEYBOX_STATUS:
                    {
                        if (ph.ErrorCode[0] == 1)
                        {
                            InsertMsg(false, ph.TerminalID, "Toxic Key 실패, 이중 인증", "");
                        }
                        else if (ph.ErrorCode[0] == 2)
                        {
                            InsertMsg(false, ph.TerminalID, "중요키 실패, 한사람이 2개 이상의 중요키를 가져갈 수 없음", "");
                        }
                        else if (ph.ErrorCode[0] == 3)
                        {
                            InsertMsg(false, ph.TerminalID, "KeyGroup 시패, 한그룹에 있는 키를 동시에 2개 이상 가져갈 수 없음", "");
                        }
                        else if (ph.ErrorCode[0] == 10)
                        {
                            InsertMsg(false, ph.TerminalID, "지정된 반환 시간 이후에 키를 반납했을 경우", "");
                        }
                        else if (ph.ErrorCode[0] == 12)
                        {
                            InsertMsg(false, ph.TerminalID, "다른 사람이 키를 반납했을 경우", "");
                        }
                        else if (ph.ErrorCode[0] == 13)
                        {
                            InsertMsg(false, ph.TerminalID, "권한이 없는 사용자가 키를 반납했을 경우", "");
                        }
                        else if (ph.ErrorCode[0] == 14)
                        {
                            InsertMsg(false, ph.TerminalID, "잘못된 슬롯에 키를 반납했을 경우", "");
                        }
                        else if (ph.ErrorCode[1] == 1)
                            InsertMsg(false, ph.TerminalID, "DB에 해당 키와 RFID 값이 일치한 값이 없음", "");
                        else
                            InsertMsg(true, ph.TerminalID, "키 성공", "");
                    }
                    break;
                case SocketClient.CMD.SEND_KEY_INFO:
                    {
                        if (ph.Param1 == 0) // 단말기로 내보내기 (서버 요청)
                        {
                            KEY_INFO ki = new KEY_INFO();
                            Util.ByteToStruct(e.ExtraData, ki);

                            if (ph.Param3[0] == 0)
                                InsertMsg(true, ph.TerminalID, string.Format("Insert -> Key:{0}, RFID:{1}", ki.Key, ""), "");
                            else if (ph.Param3[0] == 1)
                                InsertMsg(true, ph.TerminalID, string.Format("Insert Overwrite -> Key:{0}, RFID:{1}", ki.Key, ""), "");
                            else if (ph.Param3[0] == 2)
                                InsertMsg(true, ph.TerminalID, string.Format("Delete -> Key:{0}, RFID:{1}", ph.Param2, ""), "");

                            ph.ExtraDataLen = 0;
                            client.SendMessage(Util.StructToByte(ph));
                        }
                        else if (e.PacketHeader.Param1 == 1) //단말기에서 가져오기 (서버 요청)
                        {
                            for (int i = 0; i < 10; i++)
                            {
                                KEY_INFO ki = new KEY_INFO();
                                ki.Key = i + 1;
                                //ki.RFID = new byte[] { (byte)(i + 49), (byte)(i + 49), (byte)(i + 49), (byte)(i + 49), (byte)(i + 49) };
                                ki.RFID = new byte[] { 0xa1, 0xb2, 0xc3, 0xd4, 0xe5, 0x00, 0x00, 0x00 };
                                ki.Name[1] = 48;
                                ki.ToxicKey = (byte)(i % 2);
                                ki.Time1 = new byte[8] { 49, 48, 49, 49, 49, 49, 49, 49 };
                                ph.Param2 = ki.Key;
                                ph.Param3[0] = 10;
                                ph.Param3[1] = (byte)(i + 1);
                                ph.ExtraDataLen = (ushort)Marshal.SizeOf(ki);
                                client.SendMessage(Util.StructToByte(ph), Util.StructToByte(ki));
                                InsertMsg(false, ph.TerminalID, string.Format("Insert -> Key:{0}, RFID:{1}", ki.Key, Encoding.Default.GetString(ki.RFID)), "");
                            }
                        }
                    }
                    break;
                case SocketClient.CMD.NOTIFY_KEYBOX_ALARM:
                    break;
                case SocketClient.CMD.REQUEST_KEY_INFO:
                    {
                        KEY_INFO ki = new KEY_INFO();
                        int nSize = Marshal.SizeOf(ki);
                        for (int i = 0; i < e.PacketHeader.ExtraDataLen / nSize; i++)
                        {
                            byte[] tmpArr = new byte[nSize];
                            Buffer.BlockCopy(e.ExtraData, nSize * i, tmpArr, 0, nSize);
                            Util.ByteToStruct(tmpArr, ki);

                            InsertMsg(true, ph.TerminalID, string.Format("AuthUser Key -> Key:{0}, RFID:{1}", ki.Key, Encoding.Default.GetString(ki.RFID)), "");
                        }
                    }
                    break;
                case SocketClient.CMD.CONFIRM_KEY_USE:
                    {
                        if(ph.ErrorCode[0] == '0')
                        {
                            // 
                        }
                        else
                        {
                            // 쓸 수 없는 키
                        }
                    }
                    break;
                #endregion

                default:
                    break;
            }
        }

        #endregion

        private SocketClient GetSocketClient(int tid)
        {
            foreach (SocketClient item in m_SocketList)
            {
                if (item.TerminalID == tid)
                    return item;
            }
            return null;
        }

        private void timer_poll_Tick(object sender, EventArgs e)
        {
            lock (_syncLock)
            {
                foreach (SocketClient item in m_SocketList)
                {
                    m_SendPacket.SendStatus(item);

                    ListViewItem lvi = new ListViewItem(item.TerminalID.ToString());
                    lvi.SubItems.Add("Send Poll Status!");
                    lsvInfo.Items.Insert(0, lvi);
                }
            }
        }

        private void timer_auth_Tick(object sender, EventArgs e)
        {
            lock (_syncLock)
            {
                foreach (SocketClient item in m_SocketList)
                {

                    if (m_ResponseTime.ContainsKey(item.TerminalID))
                        continue;

                    if (rdbN.Checked)
                    {
                        if (rdbFP.Checked)
                        {
                            m_SendPacket.RequestServerAuthentication(item, rdbFP.Checked ? (byte)0 : (byte)3, m_FPBuff[m_nFPIndex++]);
                            if (m_nFPIndex >= m_FPBuff.Count)
                                m_nFPIndex = 0;
                        }
                        else
                            m_SendPacket.RequestAuthMethod(item, 1);
                    }
                    else
                    {
                        m_SendPacket.SendCertifiedResult(item, rdbFP.Checked ? (byte)0 : (byte)3);
                    }

                    lock (_syncResponseLock)
                    {
                        m_ResponseTime.Add(item.TerminalID, DateTime.Now);
                    }

                    //ListViewItem lvi = new ListViewItem(item.TerminalID.ToString());
                    //lvi.SubItems.Add("Send authentication result!");
                    //lsvInfo.Items.Insert(0, lvi);
                }
            }
        }

        private void PollingStatus()
        {

            while (true)
            {
                lock (_syncLock)
                {
                    List<SocketClient> closeSocket = new List<SocketClient>();
                    foreach (SocketClient item in m_SocketList)
                    {
                        if (!item.IsConnected)
                            closeSocket.Add(item);

                        m_SendPacket.SendStatus(item, chkPollingStatus.Checked);

                        //InsertMsg(true, item.TerminalID, "Send Polling Status!", "");
                    }

                    foreach (SocketClient delSocket in closeSocket)
                    {
                        m_SocketList.Remove(delSocket);
                        InsertMsg(true, delSocket.TerminalID, "Socket close!!", "");

                    }
                }
                Thread.Sleep(m_PollingTime);
            }

        }

        private void SendAuthReuslt()
        {
            int nCount = 0;
            lock (_syncLock)
            {
                foreach (SocketClient item in m_SocketList)
                {
                    if (rdbN.Checked)
                    {
                        m_SendPacket.RequestServerAuthentication(item, rdbFP.Checked ? (byte)0 : (byte)3, m_FPBuff[m_nFPIndex++]);
                        if (m_nFPIndex >= m_FPBuff.Count)
                            m_nFPIndex = 0;
                    }
                    else
                        m_SendPacket.SendCertifiedResult(item, rdbFP.Checked ? (byte)0 : (byte)3);

                    ListViewItem lvi = new ListViewItem(item.TerminalID.ToString());
                    lvi.SubItems.Add("Send authentication result!");
                    lsvInfo.Items.Insert(0, lvi);
                }
            }
        }




        public static string GetipAddress()
        {
            System.Net.NetworkInformation.NetworkInterface[] nics = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces();
            foreach (System.Net.NetworkInformation.NetworkInterface adapter in nics)
            {
                foreach (var x in adapter.GetIPProperties().UnicastAddresses)
                {
                    if (x.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork && x.IsDnsEligible)
                    {
                        Console.WriteLine(" IPAddress ........ : {0:x}", x.Address.ToString());
                        return x.Address.ToString();
                    }
                }
            }

            //        System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces()
            //.SelectMany(adapter => adapter.GetIPProperties().UnicastAddresses)
            //.Where(adr => adr.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork && adr.IsDnsEligible)
            //.Select(adr => adr.Address.ToString());



            string strLocalIpAddr = null;


            System.Net.IPHostEntry host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
            for (int i = 0; i < host.AddressList.Length; i++)
            {
                if (host.AddressList[i].AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    return host.AddressList[i].ToString();
                }
            }
            return strLocalIpAddr;


        }

        private void btnFPFile_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "";

            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Multiselect = true;
            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                m_FPBuff = new List<byte[]>();
                for (int i = 0; i < dlg.FileNames.Length; i++)
                {
                    m_FPBuff.Add(Util.ReadByteArray(dlg.FileNames[i]));
                }

                lblFPCount.Text = string.Format("FP Count : {0}", dlg.FileNames.Length);
            }
        }

        delegate void ListInsertDelegate(bool isInfo, int tid, string msg, string time);
        private void InsertMsg(bool isInfo, int tid, string msg, string time)
        {
            if (isInfo)
            {
                if (lsvInfo.InvokeRequired)
                {
                    ListInsertDelegate insertList = new ListInsertDelegate(InsertMsg);
                    Invoke(insertList, isInfo, tid, msg, time);
                }
                else
                {
                    ListViewItem lvi = new ListViewItem(tid.ToString());
                    lvi.SubItems.Add(msg);
                    lvi.SubItems.Add(time);
                    lsvInfo.Items.Insert(0, lvi);
                }
            }
            else
            {
                if (lsbError.InvokeRequired)
                {
                    ListInsertDelegate insertList = new ListInsertDelegate(InsertMsg);
                    Invoke(insertList, isInfo, tid, msg, time);
                }
                else
                {
                    lsbError.Items.Add(string.Format("TID:{0}, Message:{1}", tid, msg));
                }
            }
        }

        delegate void ResTimeDelegate(double time);
        private void SetResTime(double time)
        {
            if (lblResTime.InvokeRequired)
            {
                ResTimeDelegate insertLabel = new ResTimeDelegate(SetResTime);
                Invoke(insertLabel, time);
            }
            else
            {
                m_nProcTotalTime += time;
                m_nProcTotalCount++;
                lblResTime.Text = time.ToString();
                lblAveTime.Text = (m_nProcTotalTime / m_nProcTotalCount).ToString();
                flowChart1.AddValue((decimal)time * 2);

                if (m_nProcTotalCount > 10000)
                {
                    m_nProcTotalTime = m_nProcTotalTime / m_nProcTotalCount;
                    m_nProcTotalCount = 1;
                }
            }

        }

        private void txtTerminalID_TextChanged(object sender, EventArgs e)
        {
            //int nCount = Convert.ToInt32(txtStartTID.Text);
            //if (nCount > 500)
            //    txtStartTID.Text = "500";
        }

        private void rdbFP_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbFP.Checked)
            {
                btnFPFile.Enabled = true;
                lblFPCount.Visible = true;
            }
            else
            {
                btnFPFile.Enabled = false;
                lblFPCount.Visible = false;
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            btnStop.PerformClick();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 0)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV Files (*.csv) |*.csv";
                sfd.FileName = string.Format("Test Result {0}.csv", DateTime.Now.ToString("yyyyMMdd"));
                if (sfd.ShowDialog(this) == DialogResult.Cancel) return;

                if (sfd.FileName.EndsWith("csv") == false)
                {
                    MessageBox.Show("MISMATCH_FILE_FORMAT");
                    return;
                }

                lsvInfo.SaveTextFile(sfd.FileName, 0, true);
            }
            if (tabControl1.SelectedIndex == 1)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "BMP Files (*.bmp) |*.bmp";
                sfd.FileName = string.Format("Test Result {0}.bmp", DateTime.Now.ToString("yyyyMMdd"));
                if (sfd.ShowDialog(this) == DialogResult.Cancel) return;

                int width = tab_speed.Width;
                int height = tab_speed.Height;

                Bitmap bm = new Bitmap(width, height);
                tab_speed.DrawToBitmap(bm, new Rectangle(0, 0, width, height));

                bm.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Bmp);
            }
        }

        private void btnListClear_Click(object sender, EventArgs e)
        {
            lsvInfo.Items.Clear();
            lsbError.Items.Clear();
        }

        #region Russia Keybox
        private void btnKeybox_sendKeyEvent_Click(object sender, EventArgs e)
        {
            byte mc = Convert.ToByte(txtKeybox_MC.Text);
            byte slot = Convert.ToByte(txtKeybox_CPF.Text);
            int key = Convert.ToInt32(txtKeybox_Key.Text);
            int tid = Convert.ToInt32(txtKeybox_TID.Text);

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Command = (byte)SocketClient.CMD.NOTIFY_KEYBOX_STATUS;
            ph.TerminalID = tid;
            ph.Param2 = key;
            //ph.Param3[0] = mc;
            //ph.Param3[1] = slot;
            //ph.Param3[2] = key;
            ph.HeaderCheckSum = Util.GetHeaderCheckSum(Util.StructToByte(ph));
            int csSize = Marshal.SizeOf(new cpf_status());
            ph.ExtraDataLen = (ushort)csSize;

            cpf_status cs = new cpf_status();
            cs.MCnum = mc;
            cs.CPFnum = slot;
            cs.type = 2;
            cs.data[1] = chkKeybox_eventKeyStatus.Checked ? (byte)1 : (byte)0;

            //byte[] rfidArr = Encoding.Default.GetBytes(txtKeybox_RFID.Text);
            byte[] rfidArr = Util.StringToByteArray(txtKeybox_RFID.Text);
            Buffer.BlockCopy(rfidArr, 0, cs.data, 2, rfidArr.Length);

            SocketClient client = GetSocketClient(tid);
            if (client != null)
                client.SendMessage(Util.StructToByte(ph), Util.StructToByte(cs), ph.ExtraDataLen, false);
        }

        private void btnSendKeyAlarm_Click(object sender, EventArgs e)
        {
            int tid = Convert.ToByte(txtKeybox_alarmTID.Text);

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Command = (byte)SocketClient.CMD.NOTIFY_KEYBOX_ALARM;
            ph.TerminalID = tid;
            ph.Param3[0] = (byte)(cbbKeybox_alarm.SelectedIndex + (cbbKeybox_alarm.SelectedIndex > 2 ? 7 : 1));
            ph.HeaderCheckSum = Util.GetHeaderCheckSum(Util.StructToByte(ph));

            SocketClient client = GetSocketClient(tid);
            if (client != null)
                client.SendMessage(Util.StructToByte(ph));
        }

        private void btnReqKeyInfo_Click(object sender, EventArgs e)
        {
            int tid = Convert.ToByte(txtKeybox_reqKeyTID.Text);
            int uid = Convert.ToByte(txtKeybox_reqKeyUID.Text);

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Command = (byte)SocketClient.CMD.REQUEST_KEY_INFO;
            ph.TerminalID = tid;
            ph.Param1 = uid;
            ph.HeaderCheckSum = Util.GetHeaderCheckSum(Util.StructToByte(ph));

            SocketClient client = GetSocketClient(tid);
            if (client != null)
                client.SendMessage(Util.StructToByte(ph));
        }

        private void btnKeybox_confirmKey_Click(object sender, EventArgs e)
        {
            int tid = Convert.ToByte(txtKeybox_confirmTID.Text);
            int uid = Convert.ToByte(txtKeybox_confirmUID.Text);
            int key = Convert.ToByte(txtKeybox_confirmKey.Text);
            byte[] rfidArr = Util.StringToByteArray(txtKeybox_confirmRFID.Text);
            
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Command = (byte)SocketClient.CMD.CONFIRM_KEY_USE;
            ph.TerminalID = tid;
            ph.Param1 = uid;
            ph.Param2 = key;
            Buffer.BlockCopy(rfidArr, 0, ph.Param3, 0, rfidArr.Length);
            ph.HeaderCheckSum = Util.GetHeaderCheckSum(Util.StructToByte(ph));

            SocketClient client = GetSocketClient(tid);
            if (client != null)
                client.SendMessage(Util.StructToByte(ph));
        }


        #endregion

        private void btnSendStatus_Click(object sender, EventArgs e)
        {
            lock (_syncLock)
            {
                List<SocketClient> closeSocket = new List<SocketClient>();
                foreach (SocketClient item in m_SocketList)
                {
                    if (!item.IsConnected)
                        closeSocket.Add(item);

                    m_SendPacket.SendStatus(item, chkPollingStatus.Checked);
                    
                }

                foreach (SocketClient delSocket in closeSocket)
                {
                    m_SocketList.Remove(delSocket);
                    InsertMsg(true, delSocket.TerminalID, "Socket close!!", "");

                }
            }
        }

        private void btn_ReqMealData_Click(object sender, EventArgs e)
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Command = (byte)SocketClient.CMD.REQUEST_MEAL_DATA;
            ph.HeaderCheckSum = Util.GetHeaderCheckSum(Util.StructToByte(ph));

            SocketClient client = GetSocketClient(Convert.ToInt32(cbbTID.Text));
            if (client != null)
                client.SendMessage(Util.StructToByte(ph));
        }

        private void btnTimeset_Click(object sender, EventArgs e)
        {
              PACKET_HEADER ph = new PACKET_HEADER();
              ph.Command = (byte)SocketClient.CMD.SEND_TIMEREQUIRE;
            ph.HeaderCheckSum = Util.GetHeaderCheckSum(Util.StructToByte(ph));

            SocketClient client = GetSocketClient(Convert.ToInt32(cbbTID.Text));
            if (client != null)
                client.SendMessage(Util.StructToByte(ph));
            
        }

      





    }
}

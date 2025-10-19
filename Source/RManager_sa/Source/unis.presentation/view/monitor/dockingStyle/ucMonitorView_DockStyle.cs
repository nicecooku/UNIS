using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.socket;
using unis.datamodel;
using unis.common.converter;
using System.Runtime.InteropServices;
using Crom.Controls.Docking;
using unis.presentation.view.docking;
using unis.common;
using System.Threading;
using unis.socket.client;
using unis.presentation.popup;


namespace unis.presentation.view.monitor
{
    public partial class ucMonitorView_DockStyle : UserControl, IBasicStyle
    {
        private LogManager log = new common.LogManager(LogType.Manager);


        ClientListFm_DockStyle m_client = null;
        TerminalStatusFm_DockStyle m_terminal = null;
        EventListFm_DockStyle m_event = null;
        AuthentiLogListFm_DockStyle m_athenLog = null;

        DockableFormInfo info;
        DockableFormInfo m_docForm1;
        DockableFormInfo m_docForm2;
        DockableFormInfo m_docForm3;


        public ucMonitorView_DockStyle()
        {
            InitializeComponent();

            InitData();
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            m_client.InitControlText();
            m_terminal.InitControlText();
            m_event.InitControlText();
            m_athenLog.InitControlText();
        }

        public void InitFont(Font font)
        {
            this.Font = font;
            pnlTop.Font = font;
        }

        public void InitData()
        {
            InitializeDockPannel();

            SocketManager.Client.onSocketReceive += new EventHandler<unis.datamodel.SocketReceivedInfoEvent>(Client_onClientInfo);
            SocketFunction m_socketFun = new SocketFunction();
            m_socketFun.SendRequireTerminalInfo();
        }

        public void Destroy()
        {
            SocketManager.Client.onSocketReceive -= new EventHandler<unis.datamodel.SocketReceivedInfoEvent>(Client_onClientInfo);
        }
        #endregion
      
        #region Create Docking Pannel
        public void InitializeDockPannel()
        {

            //_serializer = new DockStateSerializer(_docker);
            _docker.PreviewRenderer = new CustomPreviewRenderer();
            _docker.ShowContextMenu += OnDockerShowContextMenu;
            _docker.FormClosing += OnDockerFormClosing;
            _docker.FormClosed += OnDockerFormClosed;

            // Athentication Log List View
            m_athenLog = new AuthentiLogListFm_DockStyle();
            info = _docker.Add(m_athenLog, zAllowedDock.Fill, new Guid("3d8466c1-e406-4e47-b744-6915afe6e000"));
            _docker.DockForm(info, DockStyle.Fill, zDockMode.Outer);
            // Client
            ActivClientWindow();
            // Terminal
            ActiveTerminalStatusWindow();
            // Event
            ActiveEventWindow();

        }

        void OnDockerShowContextMenu(object sender, FormContextMenuEventArgs e)
        {
            contextMenuStrip1.Show(e.Form, e.MenuLocation);
        }

        private void ActivClientWindow()
        {
            if (m_client != null)
                return;

            m_client = new ClientListFm_DockStyle();
            m_docForm1 = _docker.Add(m_client, zAllowedDock.All, new Guid("3d8466c1-e406-4e47-b744-6915afe6e002"));
            _docker.DockForm(m_docForm1, DockStyle.Left, zDockMode.Outer);
            mnuClientView.Checked = true;
        }

        private void ActiveTerminalStatusWindow()
        {
            if (m_terminal != null)
                return;

            m_terminal = new TerminalStatusFm_DockStyle();
            m_docForm2 = _docker.Add(m_terminal, zAllowedDock.All, new Guid("3d8466c1-e406-4e47-b744-6915afe6e001"));
            _docker.DockForm(m_docForm2, m_docForm1, DockStyle.Bottom, zDockMode.Inner);
            mnuTerminalView.Checked = true;
        }

        private void ActiveEventWindow()
        {
            if (m_event != null)
                return;

            m_event = new EventListFm_DockStyle();
            m_docForm3 = _docker.Add(m_event, zAllowedDock.All, new Guid("3D868C1C-9FDC-410b-A061-6EA6D56910E4"));
            _docker.DockForm(m_docForm3, info, DockStyle.Bottom, zDockMode.Inner);
            mnuEventView.Checked = true;
        }

        void OnDockerFormClosing(object sender, DockableFormClosingEventArgs e)
        {
            DockableFormInfo info = _docker.GetFormInfo(e.Form);
            if (info.Id == new Guid("3d8466c1-e406-4e47-b744-6915afe6e000"))
            {
                e.Cancel = true;
            }
            if (info.Id == new Guid("3d8466c1-e406-4e47-b744-6915afe6e002"))
            {
                m_client = null;
                mnuClientView.Checked = false;

            }
            if (info.Id == new Guid("3d8466c1-e406-4e47-b744-6915afe6e001"))
            {
                m_terminal = null;
                mnuTerminalView.Checked = false;
            }
            if (info.Id == new Guid("3D868C1C-9FDC-410b-A061-6EA6D56910E4"))
            {
                m_event = null;
                mnuEventView.Checked = false;
            }
        }

        void OnDockerFormClosed(object sender, FormEventArgs e)
        {
            e.Form.Close();
        }

        private void mnuClientView_Click(object sender, EventArgs e)
        {
            ActivClientWindow();
        }

        private void mnuTerminalView_Click(object sender, EventArgs e)
        {
            ActiveTerminalStatusWindow();
        }

        private void mnuEventView_Click(object sender, EventArgs e)
        {
            ActiveEventWindow();
        }
        #endregion


        private void btnHome_Click(object sender, EventArgs e)
        {
            MainControl.ChangeView(MainClassType.Main, 0);
        }

        void Client_onClientInfo(object sender, unis.datamodel.SocketReceivedInfoEvent e)
        {
            switch ((SocketManager.CMD)e.PacketHeader.Command)
            {
                case SocketManager.CMD.NOTIFY_TERMINAL_STATE:
                    {
                        Time_info ti = new Time_info();
                        DataManager.ByteToStruct(e.PacketHeader.Param3, ti);
                        DateTime dt = new DateTime(ti.year, ti.mon, ti.day, ti.hour, ti.min, ti.sec);

                        int log_class = Common.HIWORD(e.PacketHeader.Param2);
                        int log_detail = Common.LOWORD(e.PacketHeader.Param2);
                        if (log_class != 3)
                        {
                            if (log_class == 4 && log_detail == 48) { } // 협박 지문은 예외
                            m_terminal.UpdateTerminalStatus(e.PacketHeader.TerminalID, (uint)e.PacketHeader.Param1);
                        }
                        m_event.InsertEventList(dt, e.PacketHeader.TerminalID, e.PacketHeader.Param1, log_class, log_detail);
                        // 위치형상화 전달
                    }
                    break;
                case SocketManager.CMD.NOTIFY_ACU_ALARM:
                    {
                        Time_info ti = new Time_info();
                        DataManager.ByteToStruct(e.PacketHeader.Param3, ti);
                        DateTime dt = new DateTime(ti.year, ti.mon, ti.day, ti.hour, ti.min, ti.sec);
                        Alarm_data alarmData = new Alarm_data();
                        DataManager.ByteToStruct(e.ExtraData, alarmData);

                        int log_class = Common.HIWORD(e.PacketHeader.Param2);
                        int log_detail = Common.LOWORD(e.PacketHeader.Param2);
                        m_event.InsertEventList(dt, e.PacketHeader.TerminalID, 0, log_class, log_detail);
                        // 위치형상화로 전달

                    }
                    break;
                case SocketManager.CMD.REQUEST_TERMINALLIST_2:
                    {
                        int idx = 0;

                        while (idx < e.PacketHeader.ExtraDataLen)
                        {
                            //Terminal terminal = new Terminal();

                            Terminal_status_2 tst2 = new Terminal_status_2();
                            DataManager.ByteToStruct(e.ExtraData, tst2);

                            //memcpy(&tst2, &recvData[idx], sizeof(TERMINAL_STATUS_2));

                            //char szTerminalVer[50];
                            //sprintf(szTerminalVer, "(F)%d.%d(P)%d.%d(C)%d.%d", 
                            //    tst2.Firmware.MajorVer, tst2.Firmware.MinorVer,
                            //    tst2.Protocol.MajorVer, tst2.Protocol.MinorVer,
                            //    tst2.CardReader.MajorVer, tst2.CardReader.MinorVer);
                            //char szTerminalIP[20];
                            //sprintf(szTerminalIP, "%d.%d.%d.%d", 
                            //    tst2.TerminalIP[3],
                            //    tst2.TerminalIP[2],
                            //    tst2.TerminalIP[1],
                            //    tst2.TerminalIP[0]);

                            string strIP = string.Format("{0}.{1}.{2}.{3}", tst2.TerminalIP[3], tst2.TerminalIP[2], tst2.TerminalIP[1], tst2.TerminalIP[0]);
                            string strVersion = string.Format("(F){0}.{1}(P){2}.{3}(C){4}.{5}", tst2.Firmware.MajorVer, tst2.Firmware.MinorVer,
                                tst2.Protocol.MajorVer, tst2.Protocol.MinorVer,
                                tst2.CardReader.MajorVer, tst2.CardReader.MinorVer);


                            ////상태 display
                            m_terminal.SetTerminalStatus('L', tst2.TerminalID, null, tst2.GetTerminalStatus(), strIP, strVersion, "");
                            //SetTerminalStatus('L', tst2.TerminalID, NULL, tst2.ts.state, szTerminalIP, szTerminalVer);
                            // SetTerminalStatus((byte)'L', tst2.TerminalID, null, tst2.ts.state, strIP, strVersion);


                            idx += Marshal.SizeOf(tst2);
                        }
                        SocketFunction m_socketFun = new SocketFunction();
                        m_socketFun.SendRequireClientInfo();
                    }
                    break;
                case SocketManager.CMD.REQUEST_CLIENTLIST:
                    {
                        int idx = 0;
                        int cid, lid;
                        string logonName = "";

                        while (idx < e.PacketHeader.ExtraDataLen)
                        {
                            byte[] bArrTemp = new byte[4];
                            Buffer.BlockCopy(e.ExtraData, idx, bArrTemp, 0, 4);
                            cid = BitConverter.ToInt32(bArrTemp, 0);
                            Buffer.BlockCopy(e.ExtraData, idx + 4, bArrTemp, 0, 4);
                            lid = BitConverter.ToInt32(bArrTemp, 0);

                            if (lid == 0)
                            {
                                logonName = MultiLanguage.GetText(MultiLanUnique.TDS_MASTER_ADMIN); // 마스타 로그온
                            }
                            else
                            {
                                User user = SystemConfig.UserInfo.GetUser(lid);
                                if (user == null) return; // 내가 볼수 없음
                                logonName = user.Name;

                            }
                            // Version
                            string strVersion = Common.GetString(e.ExtraData, idx + 12, SIZE.APP_VERSION);
                            string strIPAddress = string.Format("{0}.{1}.{2}.{3}", e.ExtraData[idx + 8], e.ExtraData[idx + 9], e.ExtraData[idx + 10], e.ExtraData[idx + 11]);

                            m_client.SetClientStatus(Global.CLIENT_STATUS, cid, lid, logonName, strIPAddress, strVersion);

                            idx += 14;

                            //SetClientStatus(CLIENT_STATUS, cid, lid, logonName, ip, ver);
                            //idx += 14;
                        }
                        break;
                    }
                case SocketManager.CMD.REQUEST_CLIENTLIST_2:  // 클라이언트 리스트  // Full version
                    {
                        if (e.PacketHeader.Param2 == 0)
                            m_client.ListClear();

                        int idx = 0;  // head 부분은 따로 뺏기 때문에 PacketHeadSize 부터 시작하지 않음
                        int cid, lid;
                        string logonName = null;

                        while (idx < e.PacketHeader.ExtraDataLen)
                        {
                            byte[] bArrTemp = new byte[4];
                            Buffer.BlockCopy(e.ExtraData, idx, bArrTemp, 0, 4);
                            cid = BitConverter.ToInt32(bArrTemp, 0);
                            Buffer.BlockCopy(e.ExtraData, idx + 4, bArrTemp, 0, 4);
                            lid = BitConverter.ToInt32(bArrTemp, 0);
                            //memcpy(&cid, &recvData[idx], 4);
                            //memcpy(&lid, &recvData[idx + 4], 4);

                            if (lid == 0)
                            {
                                logonName = MultiLanguage.GetText(MultiLanUnique.TDS_MASTER_ADMIN);
                            }
                            else
                            {
                                User user = SystemConfig.UserInfo.GetUser(lid);
                                if (user == null)
                                {
                                    idx += 76;
                                    continue; // 내가 볼수 없음 ==> 건너뜀
                                }
                            }

                            string strIPAddress = string.Format("{0}.{1}.{2}.{3}", e.ExtraData[idx + 8], e.ExtraData[idx + 9], e.ExtraData[idx + 10], e.ExtraData[idx + 11]);
                            string strVersion = Common.GetString(e.ExtraData, idx + 12, SIZE.APP_VERSION);

                            m_client.SetClientStatus(Global.CLIENT_STATUS, cid, lid, logonName, strIPAddress, strVersion);

                            idx += 76;
                        }
                    }
                    break;
                case SocketManager.CMD.BROADCAST_CLIENT_ONOFF:
                    if (e.PacketHeader.Param3[0] == 0) // 로그 off
                    {
                        m_client.SetClientStatus(Global.CLIENT_DELETE, e.PacketHeader.ClientID, 0, "", "", "");
                    }
                    else
                    {
                        int cid, lid;
                        string logonName = "";

                        cid = e.PacketHeader.ClientID;
                        lid = e.PacketHeader.Param1;
                        if (lid == 0)
                            logonName = MultiLanguage.GetText(MultiLanUnique.TDS_MASTER_ADMIN); // 마스타 로그온
                        else
                        {
                            User user = SystemConfig.UserInfo.GetUser(lid);
                            if (user == null)
                            {
                                return; // 내가 볼수 없음
                            }
                        }
                        byte[] ipArr = new byte[4];
                        IntPtr tmp = (IntPtr)e.PacketHeader.Param2;
                        Marshal.WriteIntPtr(ipArr, 0, tmp);
                        string strIPAddress = string.Format("{0}.{1}.{2}.{3}", ipArr[0], ipArr[1], ipArr[2], ipArr[3]);

                        string strVersion = "";
                        if (e.ExtraData.Length < SIZE.APP_VERSION)
                            strVersion = Common.GetString(e.ExtraData, 0, e.ExtraData.Length);
                        else
                            strVersion = Common.GetString(e.ExtraData, 0, SIZE.APP_VERSION);

                        m_client.SetClientStatus(Global.CLIENT_STATUS, cid, lid, logonName, strIPAddress, strVersion);

                    }
                    break;
                case SocketManager.CMD.REQUEST_CLIENTLOGON:
                    {
                        int cid, lid;
                        string logonName = "";
                        cid = e.PacketHeader.ClientID;
                        lid = e.PacketHeader.Param1;
                        if (lid == 0)
                        {
                            logonName = MultiLanguage.GetText(MultiLanUnique.TDS_MASTER_ADMIN);
                        }
                        else
                        {
                            User user = SystemConfig.UserInfo.GetUser(lid);
                            if (user == null)
                            {
                                return; // 내가 볼수 없음
                            }
                        }
                        byte[] ipArr = new byte[4];
                        IntPtr tmp = (IntPtr)e.PacketHeader.Param2;
                        Marshal.WriteIntPtr(ipArr, 0, tmp);
                        string strIPAddress = string.Format("{0}.{1}.{2}.{3}", ipArr[0], ipArr[1], ipArr[2], ipArr[3]);
                        string strVersion = "";
                        if (e.PacketHeader.ExtraDataLen > 0)
                            strVersion = Common.GetString(e.ExtraData, 0, SIZE.APP_VERSION);

                        m_client.SetClientStatus(Global.CLIENT_STATUS, cid, lid, logonName, strIPAddress, strVersion);
                    }
                    break;
                case SocketManager.CMD.NOTIFY_CLIENTLOGOFF:
                    m_client.SetClientStatus(Global.CLIENT_DELETE, e.PacketHeader.ClientID, 0, "", "", "");
                    //SystemConfig.CID = 0;
                    // 모든 단말기 단절 표시

                    // 서버 재 연결
                    //SocketFunction socFunction = new SocketFunction();
                    //if (SocketManager.Client.Connect(SystemConfig.RemoteConfig.Connection.UNIS_ServerIP, SystemConfig.RemoteConfig.Connection.UNIS_ServerPort))
                    //{
                    //    Thread.Sleep(300);
                    //    socFunction.SendClientLogon();
                    //}
                    //else
                    //{
                    //    log.Info("Server connection failed!");
                    //}
                    break;
                case SocketManager.CMD.NOTIFY_CERTIFIED_RESULT_2:
                    {
                        Pk_log_data_30 logData = new Pk_log_data_30();
                        int logSize = Marshal.SizeOf(logData);
                        byte[] logArr = new byte[logSize];
                        for (int i = 0; i < logSize; i++)
                        {
                            logArr[i] = e.ExtraData[i];
                        }
                        DataManager.ByteToStruct(logArr, logData);

                        byte[] pPictureData = null;
                        if (e.PacketHeader.Param3[3] == 0x01)
                        {
                            pPictureData = new byte[e.ExtraData.Length - logSize];
                            // 이미지 첨부
                            for (int j = 0; j < e.ExtraData.Length - logSize; j++)
                            {
                                pPictureData[j] = e.ExtraData[logSize + j];
                            }
                            int PictureDataLen = e.ExtraData.Length - logSize;
                            if (Common.IsValidPicture(pPictureData, PictureDataLen) == false) pPictureData = null;
                        }

                        if (e.PacketHeader.Param3[5] == 0x01)
                        {
                            // 서버 인증에 대한 사진
                            m_athenLog.UpdateCertifyResult(e.PacketHeader.TerminalID, logData, pPictureData);
                        }
                        else
                        {
                            // 현재 로딩된 View에서 해당 로그의 사용자/단말기 정보 얻음(없는 경우 권한 체크필요)
                            bool bShowUser = false, bShowTerminal = false;
                            string strTerminalName;
                            string  strUserName;
                            string strUnique, strAccess;
                            long nUserType = 1; // 기본 방문객
                            //string str;

                            // 단말기 정보
                            Terminal terminal = SystemConfig.TerminalInfo.GetTerminal(e.PacketHeader.TerminalID);
                            if (terminal != null)
                            {
                                bShowTerminal = true;
                                strTerminalName = terminal.Name;
                            }
                            else // 권한 없는 단말기는 == > ID만 표시(단말기명:****)
                            {
                                bShowTerminal = false;
                                strTerminalName = Global.NONE_DEFINED;
                            }

                            // 사용자 정보(사원검색, 방문객검색, 블랙리스트 검색)
                            if (logData.UserID > 0)
                            {
                                User user = SystemConfig.UserInfo.GetUser(logData.UserID);
                                if (user != null)// 사용자 정보있음
                                {
                                    nUserType = user.Type;
                                    strUserName = user.Name;
                                    strUnique = user.Unique;
                                    strAccess = string.Format("{0} - {1}", user.AccessGroup, SystemConfig.AccessInfo.GetCodeName(user.AccessGroup).Name);
                                }
                                else
                                {
                                    bShowUser = false;
                                    strUserName = Global.NONE_DEFINED;
                                    strUnique = "";
                                    strAccess = "";
                                }
                            }
                            else // 인증실패(해당 소속 단말기만 보임)
                            {
                                bShowUser = false;
                                nUserType = 1;
                                //strUserID = Global.NONE_DEFINED;
                                strUserName = "";
                                strUnique = "";
                                strAccess = "";
                            }

                            if (bShowTerminal == false && bShowUser == false) break; // 정보표시 제한시킴

                            m_athenLog.AddCertifyResult(e.PacketHeader.TerminalID, logData, pPictureData, strTerminalName, strUserName, strUnique, strAccess, nUserType);

                            //int k = 0;
                            //k = 1;
                            //k = 2;
                            if (SystemConfig.RemoteConfig.AlarmPopup.MatchingFail && logData.Result != 0) // 인증실패시 알람처리
                            {
                                string strEventTime;
                                strEventTime = string.Format("{0}-{1}-{2} {3}:{4}:{5}",
                                    logData.TimeInfo.year, logData.TimeInfo.mon, logData.TimeInfo.day, logData.TimeInfo.hour, logData.TimeInfo.min, logData.TimeInfo.sec);
                                string strID;
                                if (logData.UserID < 0)
                                {
                                    strID = string.Format("{0}: ********", MultiLanguage.GetText(MultiLanUnique.TDS_USERID));
                                }
                                else
                                {
                                    strID = string.Format("{0}: {1}", MultiLanguage.GetText(MultiLanUnique.TDS_USERID), logData.UserID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                                }
                                this.SafeInvoke(l =>
                               {
                                   //AlarmPopup.StartAlarmProcess(strID, strUserName, strEventTime, MultiLanguage.GetText(MultiLanUnique.TDC_MATCHING_FAIL), "");
                                   if (AlarmPopup.Count >= SystemConfig.RemoteConfig.AlarmPopup.PopupMax)
                                   {
                                       AlarmPopup.Close(SystemConfig.RemoteConfig.AlarmPopup.PopupMax - 1);                                       
                                   }
                                   AlarmPopupFm alarmPopupDlg = new AlarmPopupFm(e.PacketHeader.TerminalID, logData.UserID, strEventTime, MultiLanguage.GetText(MultiLanUnique.TDC_MATCHING_FAIL), "");
                                   alarmPopupDlg.onClose += new AlarmPopupFm.CloseDelegate(alarmPopupDlg_onClose);
                                   AlarmPopup.Insert( alarmPopupDlg);
                                   AlarmPopup.Show();
                               });
                            }
                        }
                    }

                    break;
                case SocketManager.CMD.NOTIFY_LOGON:
                    if (Common.GetString(e.PacketHeader.ErrorCode) == "0000")
                    {
                        string strTerminalVer;
                        string strTerminalIP = "";
                        string strMacAddr = "";

                        byte[] ipArr = new byte[4];
                        IntPtr tmp = (IntPtr)e.PacketHeader.Param2;
                        Marshal.WriteIntPtr(ipArr, 0, tmp);

                        string strIPAddress = string.Format("{0}.{1}.{2}.{3}", ipArr[0], ipArr[1], ipArr[2], ipArr[3]);
                        strTerminalVer = string.Format("(F){0}.{1}(P){2}.{3}(C){4}.{5}", e.PacketHeader.Param3[2], e.PacketHeader.Param3[3], e.PacketHeader.Param3[4], e.PacketHeader.Param3[5], e.PacketHeader.Param3[6], e.PacketHeader.Param3[7]);

                        if (e.PacketHeader.ExtraDataLen > 5)
                            strMacAddr = string.Format("{0,2:x}{1,2:x}{2,2:x}{3,2:x}{4,2:x}{5,2:x}", e.ExtraData[0], e.ExtraData[1], e.ExtraData[2], e.ExtraData[3], e.ExtraData[4], e.ExtraData[5]);

                        Terminal_state ts = new Terminal_state();
                        TERMINAL_TYPE tType = new TERMINAL_TYPE();
                        byte[] tTypeArr = new byte[4];
                        tmp = (IntPtr)e.PacketHeader.Param2;
                        Marshal.WriteIntPtr(tTypeArr, 0, tmp);
                        DataManager.ByteToStruct(tTypeArr, tType);

                        if (tType.Type == (byte)TerminalType.MCP040)
                        {
                            ts.conn = 1;
                            ts.door = 2; // 미 체크
                        }
                        else
                        {
                            ts.conn = 1;
                            ts.tlock = e.PacketHeader.Param3[0]; // 단말 상태
                            ts.door = e.PacketHeader.Param3[1]; // 도어 상태
                        }
                        m_terminal.SetTerminalStatus('L', e.PacketHeader.TerminalID, null, ts, strTerminalIP, strTerminalVer, strMacAddr);

                    }
                    break;
                case SocketManager.CMD.NOTIFY_LOGOFF:
                    {
                        Terminal_state ts = new Terminal_state();
                        m_terminal.SetTerminalStatus('T', e.PacketHeader.TerminalID, null, ts, null, null, null);
                    }
                    break;
                case SocketManager.CMD.SEND_OPENDOOR:
                    string strMsg = "", strName;
                    Terminal t = SystemConfig.TerminalInfo.GetTerminal(e.PacketHeader.TerminalID);
                    if (t == null) return;
                    strName = t.Name;
                    switch (e.PacketHeader.Param3[1])
                    {
                        case 1: // 열림
                            strMsg = string.Format("{0} ({1} {2} : {3})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL21),
                                MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName);
                            break;
                        case 3: // 강제 문열림
                            strMsg = string.Format("{0} ({1} {2} : {3})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL21),
                                MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName);
                            break;
                        case 4: // 문열림 방치
                            strMsg = string.Format("{0} ({1} {2} : {3})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL21),
                                MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName);
                            break;
                    }
                    switch (e.PacketHeader.Param3[3]) // Lock Status(0:정상, 1:고장)
                    {
                        case 1: // 고장
                            strMsg = string.Format("{0} ({1} {2} : {3})", MultiLanguage.GetText(MultiLanUnique.TDC_TLOG_DETAIL21),
                                MultiLanguage.GetText(MultiLanUnique.TDS_TERMINAL), e.PacketHeader.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), strName);
                            break;
                    }
                    if (!string.IsNullOrEmpty(strMsg))
                        AlarmMsgPopup.Show(strMsg);
                    break;
                case SocketManager.CMD.REQUEST_PICTURE:
                    {
                        //string strEventTime, strUserName;
                        if (e.PacketHeader.ExtraDataLen > 0)
                        {
                            if (Common.IsValidPicture(e.ExtraData, e.PacketHeader.ExtraDataLen))
                            {
                                // 이미지 팝업                                
                                //PicturePopupFm pp =  new PicturePopupFm(e.PacketHeader.TerminalID, e.PacketHeader.ClientID, "", e.ExtraData);
                                PicturePopupFm pp = PicturePopup.RealTime.Get(0);
                                //pp.TID = e.PacketHeader.TerminalID;
                                //pp.UID = e.PacketHeader.ClientID;
                                if (pp.DataBuff == null)
                                    pp.DataBuff = new byte[e.ExtraData.Length];
                                pp.DataBuff = e.ExtraData;
                                this.SafeInvoke(l => PicturePopup.RealTime.Show());
                            }
                        }
                    }
                    break;

            }
        }

        static void alarmPopupDlg_onClose(AlarmPopupFm obj)
        {
            AlarmPopup.Remove(obj);
        }

        /// <summary>
        /// 서버 연결 상태 표시
        /// </summary>
        /// <param name="type">0:UDB , 1:Server</param>
        /// <param name="isConnect"></param>
        public void UpdateServerStatus(int type, bool isConnect)
        {
            this.SafeInvoke(l =>
           {
               if (type == 0)
               {
                   if (isConnect)
                       lblUDB.Text = "UDB 서버 연결됨";
                   else
                       lblUDB.Text = "UDB 서버 연결 안됨";
               }
               else if (type == 1)
               {
                   if (isConnect)
                       lblServer.Text = "인증 서버 연결됨";
                   else
                   {
                       lblServer.Text = "인증 서버 연결 안됨";
                       m_client.lsvClient.Items.Clear();
                       m_terminal.UpdateAllTerminalStatus(TerminalStatusIcon.Disconnect);
                   }
               }
           });
        }

        public void UpdateTerminalStatus(JOB type, int tid, string name)
        {
            Terminal_state ts = new Terminal_state();

            if (type == JOB.PROC_DELETE) // 삭제
            {
                m_terminal.SetTerminalStatus('D', tid, "", ts, "", "", "");
            }
            else
            {
                //DBFunction dbFunction = new DBFunction();
                //Terminal t = dbFunction.GetTerminal(tid);
                //if (t == null) return;

                if (type == JOB.PROC_INSERT) // 추가
                {
                    m_terminal.SetTerminalStatus('A', tid, name, ts, "", "", "");
                }
                else if (type == JOB.PROC_MODIFY) // 수정
                {
                    m_terminal.SetTerminalStatus('M', tid, name, ts, "", "", "");
                }
            }


        }      


    }
}

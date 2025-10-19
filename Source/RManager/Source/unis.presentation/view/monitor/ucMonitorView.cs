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
//using Crom.Controls.Docking;
//using unis.presentation.view.docking;
using unis.common;
using System.Threading;
using unis.socket.client;
using unis.presentation.popup;


namespace unis.presentation.view.monitor
{
    public partial class ucMonitorView : UserControl, IBasicStyle
    {
        public delegate void UpdateTerminalHandler(JOB cls, JOB job, int id, string etc);
        public event UpdateTerminalHandler onUpdateMonitor;

        private LogManager log = new common.LogManager(LogType.Manager);

        ucClientList m_client = null;
        ucTerminalStatus m_terminal = null;
        ucEventList m_event = null;
        ucAuthentiLogList m_athenLog = null;

        bool m_isServerConnect = false;
        bool m_isUDBConnect = false;

        public ucMonitorView()
        {
            InitializeComponent();

            m_client = new ucClientList();
            m_client.Dock = DockStyle.Fill;
            m_terminal = new ucTerminalStatus();
            m_terminal.onUpdateTerminalMonitor += m_terminal_onUpdateTerminalMonitor;
            m_terminal.Dock = DockStyle.Fill;
            m_athenLog = new ucAuthentiLogList();
            m_athenLog.Dock = DockStyle.Fill;
            m_event = new ucEventList();
            m_event.Dock = DockStyle.Fill;

            splitContainer_object.Panel1.Controls.Add(m_client);
            splitContainer_object.Panel2.Controls.Add(m_terminal);

            splitContainer_event.Panel1.Controls.Add(m_athenLog);
            splitContainer_event.Panel2.Controls.Add(m_event);

            SocketManager.Client.onSocketReceive += new EventHandler<unis.datamodel.SocketReceivedInfoEvent>(Client_onClientInfo);
            //SocketFunction m_socketFun = new SocketFunction();
            //m_socketFun.SendRequireTerminalInfo();
        }

        private void ucMonitorView_Load(object sender, EventArgs e)
        {
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            lblTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MANAGEMENT_MONITOR);

            m_client.InitControlText();
            m_terminal.InitControlText();
            m_event.InitControlText();
            m_athenLog.InitControlText();

            if (m_isUDBConnect)
                lblUDB.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CONNECT_UDBSERVER);// "UDB 서버 연결됨";
            else
                lblUDB.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DISCONNECTED_UDBSERVER); //"UDB 서버 연결 안됨";
            if (m_isServerConnect)
                lblServer.Text = MultiLanguage.GetText(MultiLanUnique.TDC_AUTHENTICATION_SERVER); //"인증 서버 연결됨";
            else
                lblServer.Text = MultiLanguage.GetText(MultiLanUnique.TDC_AUTHENTICATION_SERVER); //"인증 서버 연결 안됨";
        }

        public void InitFont(Font font)
        {
            this.Font = font;
            pnlTop.Font = font;

            m_client.InitFont(font);
            m_terminal.InitFont(font);
            m_event.InitFont(font);
            m_athenLog.InitFont(font);

            lblServer.Font = font;
            lblUDB.Font = font;

            lblTitle.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                    lblTitle.Font.Size, font.Bold ? FontStyle.Bold : FontStyle.Regular);

            pnlTop.Invalidate();

        }

        public void InitData()
        {
            m_client.InitData();
            m_terminal.InitData();
            m_event.InitData();
            m_athenLog.InitData();

            if (!SystemConfig.RemoteConfig.General.ClientMonitor && !SystemConfig.RemoteConfig.General.TerminalMonitor)
            {
                splitContainer_main.SplitterDistance = 0;

                m_client.Visible = false;
                m_terminal.Visible = false;
            }
            else
            {
                splitContainer_main.SplitterDistance = 335;

                if (!SystemConfig.RemoteConfig.General.ClientMonitor)
                {
                    splitContainer_object.SplitterDistance = 0;
                    m_terminal.Visible = true;
                    m_client.Visible = false;
                }
                else if (!SystemConfig.RemoteConfig.General.TerminalMonitor)
                {
                    splitContainer_object.SplitterDistance = this.splitContainer_object.Height;
                    m_client.Visible = true;
                    m_terminal.Visible = false;
                }
                else
                {
                    splitContainer_object.SplitterDistance = 170;
                    m_client.Visible = true;
                    m_terminal.Visible = true;
                }
            }

            if (!SystemConfig.LogonInfo.auth.Monitor_terminal)
            {
                splitContainer_object.SplitterDistance = this.splitContainer_object.Height;
                m_terminal.Visible = false;
            }

            SocketFunction m_socketFun = new SocketFunction();
            m_socketFun.SendRequireTerminalInfo();

            if (SystemConfig.RemoteConfig.General.MenuCollapsed)
                btnShwoSlideMenu.Visible = true;
            else
                btnShwoSlideMenu.Visible = false;
        }

        public void Destroy()
        {
            SocketManager.Client.onSocketReceive -= new EventHandler<unis.datamodel.SocketReceivedInfoEvent>(Client_onClientInfo);
        }
        #endregion


        private void btnHome_Click(object sender, EventArgs e)
        {
            MainControl.ChangeView(MainClassType.Main, 0);
        }

        public delegate void AsyncUpdateTerminalMethodCaller(int tid, uint state, string strIP, string ver, string macAddr);
        public delegate void AsyncInsertEventMethodCaller(DateTime dt, int tid, int uid, int log_class, int log_detail);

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
                            else
                            {
                                AsyncUpdateTerminalMethodCaller upTerminalCaller = new AsyncUpdateTerminalMethodCaller(m_terminal.UpdateTerminalStatus);
                                upTerminalCaller.BeginInvoke(e.PacketHeader.TerminalID, (uint)e.PacketHeader.Param1, "", "", "", null, null);
                                //m_terminal.UpdateTerminalStatus(e.PacketHeader.TerminalID, (uint)e.PacketHeader.Param1, "", "", "");
                            }
                        }

                        AsyncInsertEventMethodCaller caller = new AsyncInsertEventMethodCaller(m_event.InsertEventList);
                        caller.BeginInvoke(dt, e.PacketHeader.TerminalID, e.PacketHeader.Param1, log_class, log_detail, null, null);
                        //m_event.InsertEventList(dt, e.PacketHeader.TerminalID, e.PacketHeader.Param1, log_class, log_detail);
                        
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
                        m_event.InsertEventList(dt, e.PacketHeader.TerminalID, 0, log_class, log_detail, alarmData.Source);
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
                            //DataManager.ByteToStruct(e.ExtraData, tst2); // 2015.10.21 이재우. 계속 같은 값만 가져옴. 아래 코드로 수정함.
                            byte[] bArrTemp = new byte[Marshal.SizeOf(tst2)];
                            Buffer.BlockCopy(e.ExtraData, idx, bArrTemp, 0, Marshal.SizeOf(tst2));
                            DataManager.ByteToStruct(bArrTemp, tst2);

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
                            m_terminal.SetTerminalStatus(JOB.PROC_TERMINALLIST, tst2.TerminalID, null, tst2.GetTerminalStatus(), strIP, strVersion, "");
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
                                else
                                {
                                    logonName = user.Name;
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
                            logonName = user.Name;  // by cider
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

                        Common.memcpy(logArr, 0, e.ExtraData, 0, logSize);
                        DataManager.ByteToStruct(logArr, logData);

                        byte bval = logData.TimeInfo.dummy;
                        byte bmode = logData.Mode;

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
                            this.SafeInvoke(l => m_athenLog.UpdateCertifyResult(e.PacketHeader.TerminalID, logData, pPictureData));
                        }
                        else
                        {
                            // 현재 로딩된 View에서 해당 로그의 사용자/단말기 정보 얻음(없는 경우 권한 체크필요)
                            bool bShowUser = true;
                            //bool bShowTerminal = false;
                            //string strTerminalName;
                            string strUserName;
                            string strUnique, strLocation = Global.NONE_DEFINED, strAccess;
                            long nUserType = 1; // 기본 방문객

                            // 단말기 정보
                            Terminal terminal = SystemConfig.TerminalInfo.GetTerminal(e.PacketHeader.TerminalID);
                            //if (terminal != null)
                            //{
                            //    bShowTerminal = true;
                            //    strTerminalName = terminal.Name;
                            //}
                            //else // 권한 없는 단말기는 == > ID만 표시(단말기명:****)
                            //{
                            //    bShowTerminal = false;
                            //    strTerminalName = Global.NONE_DEFINED;
                            //}

                            // 사용자 정보(사원검색, 방문객검색, 블랙리스트 검색)
                            if (logData.UserID > 0)
                            {
                                User user = SystemConfig.UserInfo.GetUser(logData.UserID);
                                if (user != null)// 사용자 정보있음
                                {
                                    nUserType = user.Type;
                                    strUserName = user.Name;
                                    strUnique = user.Unique;
                                    strLocation = Common.GetCodeNameString(SystemConfig.AntiPassbackInfo, user.PassbackStatus);
                                    strAccess = Common.GetCodeNameString(SystemConfig.AccessInfo, user.AccessGroup);
                                }
                                else
                                {
                                    DBFunction dbFunc = new DBFunction();
                                    User usr = dbFunc.GetUser(logData.UserID);
                                    if (usr != null)
                                    { // 권한이 없는 사용자
                                        bShowUser = false;

                                        nUserType = usr.Type;
                                        strUserName = usr.Name;
                                        strUnique = usr.Unique;
                                        strLocation = Common.GetCodeNameString(SystemConfig.AntiPassbackInfo, usr.PassbackStatus);
                                        strAccess = Common.GetCodeNameString(SystemConfig.AccessInfo, usr.AccessGroup);
                                    }
                                    else
                                    { // 단말기에만 존재하는 사용자
                                        //bShowUser = true; 
                                        strUserName = Global.NONE_DEFINED;
                                        strUnique = "";
                                        strAccess = "";
                                    }
                                }
                            }
                            else // 인증실패(해당 소속 단말기만 보임)
                            {
                                //bShowUser = false;
                                nUserType = 1;
                                strUserName = "";
                                strUnique = "";
                                strAccess = "";
                            }

                            if (terminal == null || bShowUser == false) break; // 정보표시 제한시킴

                            m_athenLog.AddCertifyResult(terminal, logData, pPictureData, strUserName, strUnique, strLocation, strAccess, nUserType);

                            if ((SystemConfig.RemoteConfig.AlarmPopup.MatchingFail && logData.Result != 0 && logData.Result != 0x20 && logData.Result != 0x21))
                            //|| (SystemConfig.RemoteConfig.AlarmPopup.Blacklist && logData.Result != 0 && logData.Result != 0x20 && logData.Result != 0x21))// 인증실패시 알람처리 (모니터링 이벤트리스트에서 처리)
                            {
                                string strEventTime;
                                strEventTime = string.Format("{0:d4}-{1:d2}-{2:d2} {3:d2}:{4:d2}:{5:d2}",
                                    logData.TimeInfo.year, logData.TimeInfo.mon, logData.TimeInfo.day, logData.TimeInfo.hour, logData.TimeInfo.min, logData.TimeInfo.sec);
                                //string strID;
                                //if (logData.UserID < 0)
                                //{
                                //    strID = string.Format("{0}: ********", MultiLanguage.GetText(MultiLanUnique.TDS_USERID));
                                //}
                                //else
                                //{
                                //    strID = string.Format("{0}: {1}", MultiLanguage.GetText(MultiLanUnique.TDS_USERID), logData.UserID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                                //}                                                               

                                this.SafeInvoke(l =>
                               {
                                   //AlarmPopup.StartAlarmProcess(strID, strUserName, strEventTime, MultiLanguage.GetText(MultiLanUnique.TDC_MATCHING_FAIL), "");
                                   if (AlarmPopup.Count >= SystemConfig.RemoteConfig.AlarmPopup.PopupMax)
                                   {
                                       AlarmPopup.Close(SystemConfig.RemoteConfig.AlarmPopup.PopupMax - 1);
                                   }

                                   string strResult = Common.GetAuthResultText((int)logData.Result);
                                   AlarmPopupFm alarmPopupDlg = new AlarmPopupFm(e.PacketHeader.TerminalID, logData.UserID, strEventTime, MultiLanguage.GetText(MultiLanUnique.TDC_MATCHING_FAIL), strResult);
                                   alarmPopupDlg.onClose += new AlarmPopupFm.CloseDelegate(alarmPopupDlg_onClose);
                                   AlarmPopup.Insert(alarmPopupDlg);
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
                        IntPtr tmp = (IntPtr)e.PacketHeader.Param1;
                        Marshal.WriteIntPtr(ipArr, 0, tmp);

                        strTerminalIP = string.Format("{0}.{1}.{2}.{3}", ipArr[3], ipArr[2], ipArr[1], ipArr[0]);
                        strTerminalVer = string.Format("(F){0}.{1}(P){2}.{3}(C){4}.{5}", e.PacketHeader.Param3[2], e.PacketHeader.Param3[3], e.PacketHeader.Param3[4], e.PacketHeader.Param3[5], e.PacketHeader.Param3[6], e.PacketHeader.Param3[7]);

                        if (e.PacketHeader.ExtraDataLen > 5)
                            strMacAddr = string.Format("{0:x2}{1:x2}{2:x2}{3:x2}{4:x2}{5:x2}", e.ExtraData[0], e.ExtraData[1], e.ExtraData[2], e.ExtraData[3], e.ExtraData[4], e.ExtraData[5]);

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
                        m_terminal.SetTerminalStatus(JOB.PROC_TERMINALLIST, e.PacketHeader.TerminalID, null, ts, strTerminalIP, strTerminalVer, strMacAddr);

                    }
                    break;
                case SocketManager.CMD.NOTIFY_LOGOFF:
                    {
                        Terminal_state ts = new Terminal_state();
                        m_terminal.SetTerminalStatus(JOB.PROC_LOGOFF, e.PacketHeader.TerminalID, null, ts, null, null, null);
                    }
                    break;
                /* MainFm으로 이동함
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
                    {
                        //AlarmMsgPopup.Show(strMsg);
                        //this.SafeInvoke(l => popup.AlarmMsgPopupFm.Show(strMsg));
                        //this.SafeInvoke(l => NotifierFm.Show("", strMsg, 10, 10, 10, 10, Properties.Resources.add));
                    }
                    break;
                */
                case SocketManager.CMD.REQUEST_PICTURE:
                    {
                        //string strEventTime, strUserName;
                        if (e.PacketHeader.ExtraDataLen > 0)
                        {
                            if (Common.IsValidPicture(e.ExtraData, e.PacketHeader.ExtraDataLen))
                            {
                                // 이미지 팝업                                
                                if (PicturePopup.LastPopup == 0)
                                {
                                    PicturePopupFm pp = PicturePopup.RealTime.Get(0);
                                    if (pp != null)
                                    {
                                        if (pp.DataBuff == null)
                                            pp.DataBuff = new byte[e.ExtraData.Length];
                                        pp.DataBuff = e.ExtraData;
                                        this.SafeInvoke(l => PicturePopup.RealTime.Show());
                                    }
                                }
                                else
                                {
                                    PicturePopup.ListClick.DataBuff = e.ExtraData;
                                    this.SafeInvoke(l =>
                                        {
                                            PicturePopup.ListClick.Show();
                                            this.Focus();
                                        });

                                }
                            }
                        }
                    }
                    break;

            }
        }

        static void alarmPopupDlg_onClose(AlarmPopupFm obj)
        {
            AlarmPopup.Remove(obj);
            AlarmPopup.SetAutoLocation();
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
                   m_isUDBConnect = isConnect;

                   if (isConnect)
                   {
                       lblUDB.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CONNECT_UDBSERVER);// "UDB 서버 연결됨";
                       this.picDB.BackgroundImage = global::unis.presentation.Properties.Resources.icon_green_light;
                   }
                   else
                   {
                       lblUDB.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DISCONNECTED_UDBSERVER); //"UDB 서버 연결 안됨";
                       this.picDB.BackgroundImage = global::unis.presentation.Properties.Resources.icon_red_light;
                   }
               }
               else if (type == 1)
               {
                   m_isServerConnect = isConnect;

                   if (isConnect)
                   {
                       lblServer.Text = MultiLanguage.GetText(MultiLanUnique.TDC_AUTHENTICATION_SERVER); //"인증 서버 연결됨";
                       this.picServer.BackgroundImage = global::unis.presentation.Properties.Resources.icon_green_light;
                   }
                   else
                   {
                       lblServer.Text = MultiLanguage.GetText(MultiLanUnique.TDC_AUTHENTICATION_SERVER); //"인증 서버 연결 안됨";
                       m_client.lsvClient.ClearItems();
                       m_terminal.UpdateAllTerminalStatus(TerminalStatusIcon.Disconnect);
                       this.picServer.BackgroundImage = global::unis.presentation.Properties.Resources.icon_red_light;
                   }
               }
           });
        }

        public void UpdateTerminalStatus(JOB type, int tid, string name)
        {
            //Terminal_state ts = new Terminal_state();

            m_terminal.SetTerminalStatus(type, tid, name, new Terminal_state(), "", "", "");

            //if (type == JOB.PROC_DELETE) // 삭제
            //{
            //    m_terminal.SetTerminalStatus(JOB.PROC_DELETE'D', tid, "", ts, "", "", "");
            //}
            //else
            //{
            //    //DBFunction dbFunction = new DBFunction();
            //    //Terminal t = dbFunction.GetTerminal(tid);
            //    //if (t == null) return;

            //    if (type == JOB.PROC_INSERT) // 추가
            //    {
            //        m_terminal.SetTerminalStatus('A', tid, name, ts, "", "", "");
            //    }
            //    else if (type == JOB.PROC_MODIFY) // 수정
            //    {
            //        m_terminal.SetTerminalStatus('M', tid, name, ts, "", "", "");
            //    }
            //}


        }

        void m_terminal_onUpdateTerminalMonitor(JOB job, int id, string etc)
        {
            if (onUpdateMonitor != null)
                onUpdateMonitor(JOB.CLASS_TERMINAL, job, id, etc);
        }

        private void btnShwoSlideMenu_Click(object sender, EventArgs e)
        {
            MainControl.ShowSlideMenu();
        }

        private void netStatus_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            NetworkStatusFm dlg = new NetworkStatusFm();
            dlg.ShowDialog();
        }

        private void ucMonitorView_Resize(object sender, EventArgs e)
        {
            splitContainer_main.Size = new Size(this.Width, this.Height - this.pnlTop.Height);
            //splitContainer_object.SplitterDistance = 170;
            //splitContainer1.SplitterDistance = 336;
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {
            Brush oTopTitleBrush = new SolidBrush(Color.FromArgb(50, 153, 153, 154));
            e.Graphics.FillRectangle(oTopTitleBrush, new Rectangle(0, 0, 200, this.pnlTop.Height));
            //e.Graphics.FillRectangle(oTopTitleBrush, new Rectangle(0, 0, btnHome.Width + lblTitle.Width + 15, this.pnlTop.Height));

        }





    }
}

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
using unis.common.converter;
using unis.socket.client;
using System.Runtime.InteropServices;
using UNIONCOMM.SDK.UCBioBSP;
using System.Threading;


/* 사용되는 곳
 * 1. 사용자 단말로 전송
 * 2. 시스템 메뉴에서 모든 단말기 제어 (개방, 해정, 시정)
 * 3. 단말기록 받기
 * 4. 카드 레이아웃 설정
 * 5. 위겐트포맷 내보내기
 * 6. 단말기 옵션 -> 다른장비로 내보내기
 * 7. 출입그룹정보 단말로 보내기
 */

namespace unis.presentation.view
{
#if _UNIS_BASIC
    public partial class SyncTerminalFm : BasicStyle3Fm_Basic
#else
    public partial class SyncTerminalFm : BasicStyle3Fm
#endif
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        /// <summary>
        /// 작업 종류(Command)
        /// </summary>
        public SocketManager.CMD m_SendType;
        /// <summary>
        /// 작업 추가 정보(동일 Command에서 구분자)
        /// </summary>
        public int m_procType;
        /// <summary>
        /// 전송할 리스트 정보
        /// </summary>
        public List<string> m_SelectList;
        public ListView.CheckedListViewItemCollection m_ListViewItem;
        /// <summary>
        /// TID, Index
        /// </summary>
        private Dictionary<int, int> m_SelectTerminalList;
        //class SendMultiUserTerminal
        //{
        //    public int Index { get; set; }
        //    public bool Complete { get; set; }
        //}

        public PACKET_HEADER m_pHeader;
        public byte[] m_pExtraData;

        #region GetLog
        int m_LogCount;
        int m_LogBase;
        /// <summary>
        /// 0: 미전송로그, 2: 전체로그, 3: 기간별로그
        /// </summary>
        public int m_LogType;

        Access_Date m_accDate; // 기간 지정(StartDay-EndDay) * 기간별로그인 경우 유효
        #endregion

        /// <summary>
        /// 펌웨어
        /// </summary>
        public string m_szFilePath { get; set; }

        byte[] ExtraData = new byte[SIZE.EXTRA_DATASIZE];
        byte[] FaceData = new byte[SIZE.EXTRA_DATASIZE * 2];
        int faceLen;


        //TERMINAL_AUTHPROPERTY m_AuthType; // 단말기가 지원하는 인증타입

        /// <summary>
        /// 사용자 정보를 보내기 위해 단말기 인증 수단 체크
        /// </summary>
        Dictionary<int, TERMINAL_AUTHPROPERTY> m_SendTerminalAuthType;


        private const int TIMER_SYNCH = 234;	// 수정하지 마세요.(by kks)
        private const int TIMER_ERRFPID = 235;	// Finger ID 에러시 메시지 출력하기 위해 사용
        private const int TIMER_LOG = 420;	// 10초 이내에 로그 수신없으면 재전송
        private const int SYNCH_TIMEOUT = 30000; // 30초 타임아웃
        private const int LOG_TIMEOUT = 10000; // 로그 10초 타임아웃

        #region DB Field
        byte[] d_Name = new byte[SIZE.USER_NAME + 1]; byte[] l_Name = new byte[4];
        byte[] d_Unique = new byte[SIZE.USER_UNIQUEID + 1]; byte[] l_Unique = new byte[4];
        //char	d_Office[SIZE_NAME+1];		long	l_Office;
        byte[] d_Post = new byte[SIZE.NAME + 1]; byte[] l_Post = new byte[4];
        byte[] d_OptDateLimit = new byte[4];
        byte[] d_DateLimit = new byte[17]; byte[] l_DateLimit = new byte[4];
        byte[] d_AuthValue = new byte[4];
        //byte[] d_AccessType = new byte[4];
        //byte[] d_Password = new byte[9]; byte[] l_Password = new byte[4];
        byte[] d_Password = new byte[SIZE.CRYPTO_64 + 1]; byte[] l_Password = new byte[4];
        byte[] d_Identify = new byte[4];
        byte[] d_VerifyLevel = new byte[4];
        byte[] d_AccessGroup = new byte[5];
        byte[] d_Notice = new byte[SIZE.NOTICE + 1];
        byte[] d_IsWideChar = new byte[4];
        byte[] d_Finger = new byte[SIZE.FINGER + 1]; // 2011-02-14일 Buffer Size 변경(10000->15000) : 10지문시 10000바이트 넘음. 이재우
        byte[] d_Face = new byte[SIZE.FACE]; byte[] l_Face = new byte[4];
        byte[] d_UserType = new byte[4]; byte[] l_UserType = new byte[4];
        byte[] d_Card = new byte[SIZE.CARDNUM + 1]; byte[] l_Card = new byte[4];
        byte[] d_Code = new byte[SIZE.CODE4 + 1];
        byte[] d_blacklist = new byte[4];
        byte[] d_exceptpassback = new byte[4];
        byte[] d_Partition = new byte[4];
        byte[] d_Face1toN = new byte[4]; byte[] l_Face1toN = new byte[4];
        byte[] d_Iris1toN = new byte[4]; byte[] l_Iris1toN = new byte[4];

        #endregion

        /// <summary>
        /// 전송 처리할 카운트
        /// </summary>
        public int m_ProcessCount = 0;

        int m_ProcessingCount = 0;
        int m_SkipCount = 0;
        int m_TerminalCheckedIndex = -1;

        /// <summary>
        /// Parameter IN
        /// </summary>
        int m_TerminalID;
        /// <summary>
        /// 처리중인 사용자 ID
        /// </summary>
        int m_UserID;

        /// <summary>
        /// Finger ID Error 발생유무
        /// </summary>
        bool fOccurErrorForFingerID;
        /// <summary>
        /// Finger ID Error 한번만 표시함
        /// </summary>
        bool fDisplayErrorForFingerID;
        /// <summary>
        /// 사용자 동기화
        /// </summary>
        int m_UserCheckedIndex = -1;

        private readonly object _syncLock = new object();



        byte[] d_DuressFinger = new byte[SIZE.MAX_FINGER]; byte[] l_DuressFinger = new byte[4];
        //long l_DuressFinger;

        #region Card Layout
        int m_CardType;
        int m_ReadType;
        int m_SerialType;
        int m_CardDataLen;
        byte[] m_pCardData;
        #endregion

        /// <summary>
        /// Shift Count
        /// </summary>
        public int m_nShiftCount = 0;
        public byte[] m_pSynchData = new byte[65000];
        public int m_nSynchLen = 0;


        /// <summary>
        /// F3
        /// </summary>
        public int m_nFindIdx = 0;

        byte[] m_pTimeZone = new byte[0];

        enum IDX : int
        {
            CHECK = 0,
            ID,
            //		PING,
            NAME,
            STATUS,
            VERSION
        };

        #region 사용자 멀티 전송
        
        const int SEND_USER_COUNT = 5; //20;

        /// <summary>
        /// 단말기ID, 단말기 상태
        /// </summary>
        public Dictionary<int, SENDUSERSTATUS> m_mapTerminalUserDownload = new Dictionary<int, SENDUSERSTATUS>();
        //public Dictionary<string, int> m_terminalIndex = new Dictionary<string, int>();
        //private int m_procUserDownloadIndex = 0;

        public class SENDUSERSTATUS
        {
            public int nUserCheckIndex;
            public int nProcessingCount;
            public int nSkipCount;
            public int nRetryCount;
        }

        public Dictionary<int, System.Windows.Forms.Timer> m_multiSendTimer = new Dictionary<int, System.Windows.Forms.Timer>();

        /// <summary>
        /// 비동기 리스트 갱신을 위한 델리게이트
        /// </summary>
        public delegate void UserMultiSendDelegate(int tid, int uid);
        //public delegate void UserDownloadDelegate(PACKET_HEADER ph);

        private readonly object _multiSendSyncLock = new object();

        #endregion

        public SyncTerminalFm()
        {
            InitializeComponent();

            this.Text = "";
            SocketManager.Client.onSocketReceive += new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);
        }

        private void SyncTerminalFm_Load(object sender, EventArgs e)
        {
            // 모니터링 단말기 정보 읽어서 표시함
            string strID, strName, strVersion;



            foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
            {
                // 상황해지시 MCP040 리스트에 보이지 않는 현상 수정 - 181109 otk
//              if (t.Type == 2 && (m_SendType == SocketManager.CMD.SEND_OPENDOOR || m_SendType == SocketManager.CMD.SET_EMERGENCY || m_SendType == SocketManager.CMD.TERMINAL_LOCK_CONTROL))
                if (t.Type == 2 && (m_SendType == SocketManager.CMD.SEND_OPENDOOR || m_SendType == SocketManager.CMD.TERMINAL_LOCK_CONTROL))
                    continue;
                if ((t.Type == 2 && m_SendType == SocketManager.CMD.SEND_MEALCONFIG) || (t.Type == 2 && m_SendType == SocketManager.CMD.SEND_CONFIG_EX))
                    continue;

                strID = t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');
                strName = t.Name;
                strVersion = t.Version;

                ListViewItem lvi = new ListViewItem();
                if (t.Status > 0)
                {
                    lvi.Checked = true;
                }
                lvi.SubItems.Add(strID);
                lvi.SubItems.Add(strName);
                lvi.SubItems.Add("");
                lvi.SubItems.Add(strVersion); //버전추가 (출입그룹 전송시 사용) 2019.08.12
                lsvTerminal.Items.Add(lvi);

                //다중전송
                SENDUSERSTATUS senduserstatus = new SENDUSERSTATUS();
                senduserstatus.nProcessingCount = 0;
                senduserstatus.nUserCheckIndex = 0;
                senduserstatus.nSkipCount = 0;
                senduserstatus.nRetryCount = 0;
                m_mapTerminalUserDownload.Add(t.ID, senduserstatus);
                //~다중전송
            }
            lsvTerminal.SortColumn(1);


            switch (m_SendType)
            {
                case SocketManager.CMD.SEND_USER3:
                    {
                        if (this.Text == "")
                        {
                            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_USERDOWNLOAD);
                            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_EMPLOYEE_SENDTERMINAL);
                        }
                        else
                        {
                            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_BLACKLIST_DOWNLOAD);
                        }

                        //m_ProcessCount = m_ListViewItem.Count;
                        m_ProcessCount = m_SelectList.Count;
                    }
                    break;
                case SocketManager.CMD.SEND_FW:
                    // 따로 분리 함
                    break;
                case SocketManager.CMD.USER_FILE_DOWNLOAD:
                    //if (m_fp)
                    //{
                    //    fseek(m_fp, 0, SEEK_END);
                    //    m_FileSize = ftell(m_fp);
                    //    m_ResizePacket = 1; // 한 Block = 1024;
                    //    if (m_FileSize % (PACKET_DATASIZE * m_ResizePacket) == 0)
                    //        m_ProcessCount = (m_FileSize / (PACKET_DATASIZE * m_ResizePacket));
                    //    else
                    //        m_ProcessCount = (m_FileSize / (PACKET_DATASIZE * m_ResizePacket)) + 1;
                    //}
                    break;
                case SocketManager.CMD.SEND_CARDLAYOUT:
                    this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_CARDLAYOUTSEND);
                    BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_CARDLAYOUT); // "마스터 권한이 필요한 메뉴로, 카드의 레이아웃을 설정합니다.";
                    break;
                case SocketManager.CMD.SEND_ACCESSINFO:
                    this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_ACCESSINFOSEND);
                    btnProcess.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEND);
                    BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_ACCESS_SENDTERMINAL);
                    break;
                case SocketManager.CMD.NOTIFY_ACCESSLOG2:
                    chkReAllReceive.Visible = true;
                    chkSetPeriod.Visible = true;
                    chkPicture.Visible = true;
                    dtpStart.Visible = true;
                    dtpEnd.Visible = true;
                    lblFromTo.Visible = true;

                    chkReAllReceive.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UPLOAD_ALLLOG);
                    this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_ACCESSLOGUPLOAD);
                    btnProcess.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RECEIVE);
                    BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_LOG_UPLOAD);
                    break;
                case SocketManager.CMD.NOTIFY_AUDITLOG:
                    chkReAllReceive.Visible = true;
                    chkReAllReceive.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UPLOAD_ALLLOG);
                    this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE_AUDITLOGUPLOAD);
                    btnProcess.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RECEIVE);
                    break;
                case SocketManager.CMD.SEND_CONFIG_EX:
                case SocketManager.CMD.SEND_SIREN:
                case SocketManager.CMD.SEND_MEALCONFIG:
                    this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETUP_TERMINAL);
                    break;
                case SocketManager.CMD.SEND_ACCESS_SCHEDULE:
                    this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_GROUP_SHIFT_SETTINGS);
                    break;
                case SocketManager.CMD.WORKING_TIME:
                    this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEND_WORKING_TIME);
                    break;
                case SocketManager.CMD.SET_EMERGENCY: // 단말기 상황 해제
                    this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_EMERGENCY_REALSE);
                    BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_SETEMERGENCY);
                    break;
                case SocketManager.CMD.TERMINAL_LOCK_CONTROL: // 단말기 폐쇄 설정 // 단말기 폐쇄 해제
                    this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_TERMINAL_SHUTDOWN);
                    if (m_procType == 1)
                        BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TERMINALLOCK);
                    else if (m_procType == 0)
                        BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TERMINALUNLOCK);

                    break;
                case SocketManager.CMD.WIEGAND_FORMAT:
                    this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_WIEGAND_OUT);
                    BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_WIEGAND);
                    break;
                case SocketManager.CMD.SEND_OPENDOOR:
                    this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_DOORCONTROL);
                    BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_DOORCONTROL);
                    break;
            }
        }

        public override void InitControlText()
        {
            base.InitControlText();

            lblFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);

            grbTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_TERMINAL);
            chkReAllReceive.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CHK_LOGTYPE);

            txtFind.WaterMarkContensText = MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ID_OR_NAME);

            btnProcess.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEND);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            btnFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);
            btnReTry.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RETRY);

            chkSetPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PERIOD);
            chkPicture.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ATTACH_PICTURE);

            column_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            column_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            column_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            column_result.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STATUS);

        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;
            grbTerminal.Font = base.Font;

            btnProcess.Font = Font;
            btnClose.Font = Font;
            btnReTry.Font = Font;
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            btnProcess.Enabled = false;
            btnReTry.Visible = false;

            m_TerminalCheckedIndex = -1;
            m_UserCheckedIndex = -1;
            m_ProcessingCount = 0;
            m_SkipCount = 0;

            if (lsvTerminal.CheckedItems.Count <= 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            switch (m_SendType)
            {
                case SocketManager.CMD.SEND_USER3:
                    {
                        if (SystemConfig.ServerConfig.FingerPrint.fingerOrder.Length < 10)
                            SystemConfig.ServerConfig.FingerPrint.fingerOrder = Global.DEF_FINGER_ORDER;

                        m_SendTerminalAuthType = new Dictionary<int, TERMINAL_AUTHPROPERTY>();

#if _USER_MULTI_SEND   //다중전송
                        m_SelectTerminalList = new Dictionary<int, int>();
                        for (int i = 0; i < lsvTerminal.Items.Count; i++)
                        {
                            if (lsvTerminal.Items[i].Checked)
                                m_SelectTerminalList.Add(Convert.ToInt32(lsvTerminal.Items[i].SubItems[(int)IDX.ID].Text), i);
                        }

                        ProcUserMultiSend();
#else
                        m_TerminalCheckedIndex = GetNextCheckedTerminalItem(m_TerminalCheckedIndex + 1); // From First
                        if (m_TerminalCheckedIndex == -1) return;

                        lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = Global.strProcessing;	//시작 단말기가 응답이 없을경우 때문 by cider

                        SendUserData();
#endif
                    }
                    break;

                //case SocketManager.CMD.SEND_FW:
                //    SendFirmwareData();
                //    break;
                //case SocketManager.CMD.USER_FILE_DOWNLOAD:
                //    SendUserFileData();
                //    break;
                case SocketManager.CMD.SEND_FW:
                    //SendFirmwareData();
                    break;
                case SocketManager.CMD.USER_FILE_DOWNLOAD:
                    //SendUserFileData();
                    break;
                case SocketManager.CMD.SEND_CARDLAYOUT:
                    m_CardDataLen = 0;
                    if ((byte)UDBClient.DefRsp.RSP_OK == MakeCardLayoutData())
                        SendCardLayoutData();
                    break;
                case SocketManager.CMD.NOTIFY_ACCESSLOG2:
                    if (!chkReAllReceive.Checked)
                    {
                        m_LogType = 0; // 미전송 로그 업로드
                        m_accDate = null;
                    }
                    else // 모든 기록 받기 ==> 전체 or 기간 지정으로 구분
                    {
                        if (!chkSetPeriod.Checked)
                        {
                            m_LogType = 2; // 전체기록받기
                            m_accDate = null;
                        }
                        else // 기간지정 ==> 기간 Check
                        {
                            if (dtpStart.Value > dtpEnd.Value)
                            {
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERR_PERIOD));
                                dtpStart.Focus();
                                return;
                            }
                            m_LogType = 3; // 기간별 로그
                            m_accDate = new Access_Date();
                            m_accDate.s_year = (ushort)dtpStart.Value.Year;
                            m_accDate.s_mon = (byte)dtpStart.Value.Month;
                            m_accDate.s_day = (byte)dtpStart.Value.Day;
                            m_accDate.e_year = (ushort)dtpEnd.Value.Year;
                            m_accDate.e_mon = (byte)dtpEnd.Value.Month;
                            m_accDate.e_day = (byte)dtpEnd.Value.Day;
                        }
                    }
                    GetTerminalAccessLogCount();
                    break;
                case SocketManager.CMD.NOTIFY_AUDITLOG:
                    m_LogType = chkReAllReceive.Checked ? 2 : 0;
                    GetTerminalAuditLogCount();
                    break;
                case SocketManager.CMD.SEND_CONFIG_EX:
                    SendOptionData();
                    break;
                case SocketManager.CMD.WORKING_TIME:
                    //    SendWorkingTime();
                    break;
                case SocketManager.CMD.WIEGAND_FORMAT:
                    SendWiegandFormat();
                    break;
                case SocketManager.CMD.SEND_ACCESS_SCHEDULE:
                    SendAccessShiftSchedule();
                    break;
                case SocketManager.CMD.SEND_SIREN:
                case SocketManager.CMD.SEND_MEALCONFIG:
                    SendSirenData();
                    break;
                case SocketManager.CMD.SET_EMERGENCY:
                    SendSetEmergency();
                    break;
                case SocketManager.CMD.TERMINAL_LOCK_CONTROL:
                    SendTerminalLockControl();
                    break;
                case SocketManager.CMD.VOIP_CONFIGURATION:
                    //    SendOrganizationData();
                    break;

                case SocketManager.CMD.SEND_ACCESSINFO:
                    m_ProcessCount = 4;
                    SendTimezoneData();
                    break;

                //case SocketManager.CMD.SET_EMERGENCY:
                //    SendSetEmergency();
                //    break;
                //case SocketManager.CMD.TERMINAL_LOCK_CONTROL:
                //    SendTerminalLockControl();
                //    break;
                //case SocketManager.CMD.VOIP_CONFIGURATION:
                //    SendOrganizationData();
                //    break;
                case SocketManager.CMD.SEND_OPENDOOR:
                    SendDoorOpen();
                    break;
            }
        }

        private void ProcUserMultiSend()
        {
            int nTotalCount = m_SelectTerminalList.Count;
            int nTerminalID = 0;
            int nUserID = 0;

            int nProcCount = 0;

            for (int i = 0; i < nTotalCount; i++)
            {
                nTerminalID = m_SelectTerminalList.Keys.ElementAt(i);
                SENDUSERSTATUS senduserstatus = m_mapTerminalUserDownload[nTerminalID];
                if (senduserstatus != null)
                {
                    senduserstatus.nProcessingCount = 0;
                    senduserstatus.nSkipCount = 0;
                    senduserstatus.nUserCheckIndex = 0;
                    senduserstatus.nRetryCount = 0;

                    nUserID = Convert.ToInt32(m_SelectList[senduserstatus.nUserCheckIndex]);

                    UpdateTerminalStatus(nTerminalID, Global.strProcessing);
                    UserMultiSendDelegate sendUserDelegate = new UserMultiSendDelegate(SendUserData);
                    IAsyncResult aResult = sendUserDelegate.BeginInvoke(nTerminalID, nUserID, null, null);
                }

                m_TerminalCheckedIndex = i;
                if (nProcCount++ == SEND_USER_COUNT)
                {
                    break;
                }

            }


            //int nTotalCount = lsvTerminal.Items.Count;
            //int nTerminalID = 0;
            //int nUserID = 0;

            //int nProcCount = 0;

            //for (int i = 0; i < nTotalCount; i++)
            //{
            //    if (lsvTerminal.Items[i].Checked)
            //    {
            //        nTerminalID = Convert.ToInt32(lsvTerminal.Items[i].SubItems[(int)IDX.ID].Text);
            //        SENDUSERSTATUS senduserstatus = m_mapTerminalUserDownload[nTerminalID];
            //        if (senduserstatus != null)
            //        {
            //            senduserstatus.nProcessingCount = 0;
            //            senduserstatus.nSkipCount = 0;
            //            senduserstatus.nUserCheckIndex = 0;                     

            //            nUserID = Convert.ToInt32(m_SelectList[senduserstatus.nUserCheckIndex]);

            //            lsvTerminal.Items[i].SubItems[(int)IDX.STATUS].Text = Global.strProcessing;
            //            lsvTerminal.Items[i].EnsureVisible();
            //            UserMultiSendDelegate sendUserDelegate = new UserMultiSendDelegate(SendUserData);
            //            IAsyncResult aResult = sendUserDelegate.BeginInvoke(nTerminalID, nUserID, null, null);                                           
            //        }

            //        m_TerminalCheckedIndex = i;
            //        if (nProcCount++ == 4)
            //        {
            //            break;
            //        }
            //    }
            //}
        }

        private void btnReTry_Click(object sender, EventArgs e)
        {
            btnReTry.Visible = false;

            if (m_LogCount > m_LogBase)
            {
                PACKET_HEADER ph = new PACKET_HEADER();
                ph.Start = SocketManager.START_MARK;
                ph.Command = (byte)SocketManager.CMD.NOTIFY_ACCESSLOG2;
                ph.ClientID = SystemConfig.CID;
                ph.TerminalID = m_TerminalID;
                ph.Param1 = m_LogBase;
                if ((m_LogCount - m_LogBase) > Global.MAX_GETLOGCOUNT)
                    ph.Param2 = Global.MAX_GETLOGCOUNT;
                else
                    ph.Param2 = m_LogCount - m_LogBase;
                ph.Param3[0] = 0x02;
                ph.Param3[1] = (byte)m_LogType;
                byte[] accDataArr = DataManager.StructToByte(m_accDate);
                if (m_LogType == 3)
                {
                    ph.ExtraDataLen = (ushort)Marshal.SizeOf(new Access_Date()); // 기간데이타 적용
                    ph.ExtraCheckSum = DataManager.GetExtraCheckSum(accDataArr);
                }
                else
                {
                    ph.ExtraDataLen = 0;
                    ph.ExtraCheckSum = 0;
                }
                ph.ErrorCode = new byte[4] { 0x30, 0x30, 0x30, 0x30 };
                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));

                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), accDataArr, false);

                timer_sync.Start();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            timer_sync.Stop();
            timer_sync.Dispose();
            timer_log.Stop();
            timer_log.Dispose();
            timer_errFpId.Stop();

            foreach (System.Windows.Forms.Timer t in m_multiSendTimer.Values)
            {
                t.Stop();
                t.Dispose();
            }
            m_multiSendTimer.Clear();
            
            this.Close();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            bool bFind = false;

            for (int idx = 0; idx < lsvTerminal.Items.Count; idx++) lsvTerminal.Items[idx].Selected = false;

            for (int idx = 0; idx < lsvTerminal.Items.Count; idx++)
            {
                if (lsvTerminal.Items[idx].SubItems[1].Text.Contains(txtFind.Text) || lsvTerminal.Items[idx].SubItems[2].Text.Contains(txtFind.Text))
                {
                    lsvTerminal.Items[idx].Selected = true;
                    lsvTerminal.Items[idx != 0 ? idx - 1 : 0].EnsureVisible();
                    lsvTerminal.Focus();
                    m_nFindIdx = idx + 1;
                    bFind = true;
                    //return;
                }
            }

            if(bFind == false)
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SEARCH_RESULT));
            m_nFindIdx = 0;
        }

        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {

            PACKET_HEADER ph = e.PacketHeader;
            string strStatus;

            if (ph.Command == (byte)SocketManager.CMD.SEND_USER3 ||
               ph.Command == (byte)SocketManager.CMD.SEND_USER3_FACE)
            {
                // 사용자 다운로드                

                lock (_syncLock)
                {
                    if (m_multiSendTimer.ContainsKey(ph.TerminalID))
                    {
                        this.SafeInvoke(s => m_multiSendTimer[ph.TerminalID].Stop());
                        //m_multiSendTimer.Remove(ph.TerminalID);
                    }

                    UserDownload(ph);
                }
            }
            else if (ph.Command == (byte)SocketManager.CMD.SEND_FW)
            {
                // 따로 분리함
            }
            else if (ph.Command == (byte)SocketManager.CMD.USER_FILE_DOWNLOAD) // 사용자 파일 다운로드
            {

            }
            else if (ph.Command == (byte)SocketManager.CMD.SEND_CARDLAYOUT)
            {
                this.SafeInvoke(l => timer_sync.Stop());
                if (ph.ErrorCode[0] == '0')
                {
                    // Success
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));

                    DBFunction dbFunc = new DBFunction();
                    if (ph.Param1 == 0)
                        dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SETTING, LOG.DETAIL_SET_CARD_LAYOUT, LOG.PROC_SEND, "AC" + ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), "Standard Card");
                    else if (ph.Param1 == 1)
                        dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SETTING, LOG.DETAIL_SET_CARD_LAYOUT, LOG.PROC_SEND, "AC" + ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), "FP Card");


                }
                else
                {
                    // Error
                    strStatus = string.Format("{0}(Error:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), Common.GetString(ph.ErrorCode));
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus);
                }
                this.SafeInvoke(l => SendCardLayoutData());

            }
            else if (ph.Command == (byte)SocketManager.CMD.SEND_ACCESSINFO)
            {
                this.SafeInvoke(l => timer_sync.Stop());

                if (ph.ErrorCode[0] == '0')
                {
                    string strState = "";
                    // Success
                    if (ph.Param3[0] == 0x00) // GET
                    {
                    }
                    else if (ph.Param3[0] == 0x01) // SET
                    {
                        DBFunction dbFunc = new DBFunction();
                        switch (ph.Param3[1])
                        {
                            case 0x00: // 시간구역
                                this.SafeInvoke(l =>
                                    {
                                        SendHolidaysData();
                                        m_ProcessingCount++;
                                        strState = string.Format("{0}/{1}", m_ProcessingCount, m_ProcessCount);
                                        lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strState;

                                        dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ACCESS, LOG.DETAIL_TIMEZONE, LOG.PROC_SEND, "AC" + ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                                    });
                                break;
                            case 0x01: // 휴일군
                                this.SafeInvoke(l =>
                                     {
                                         SendAccessTimeData();
                                         m_ProcessingCount++;
                                         strState = string.Format("{0}/{1}", m_ProcessingCount, m_ProcessCount);
                                         lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strState;

                                         dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ACCESS, LOG.DETAIL_ACCESSTIME, LOG.PROC_SEND, "AC" + ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                                     });
                                break;
                            case 0x02: // 출입시간
                                this.SafeInvoke(l =>
                                      {
                                          SendAccessGroupData();
                                          m_ProcessingCount++;
                                          strState = string.Format("{0}/{1}", m_ProcessingCount, m_ProcessCount);
                                          lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strState;

                                          dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ACCESS, LOG.DETAIL_ACCESSAREA, LOG.PROC_SEND, "AC" + ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                                      });
                                break;
                            case 0x03: // 출입그룹
                                this.SafeInvoke(l =>
                                 {
                                     lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS);
                                     SendTimezoneData();

                                     dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ACCESS, LOG.DETAIL_ACCESSGROUP, LOG.PROC_SEND, "AC" + ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                                 });
                                m_ProcessingCount = 0;
                                break;
                        }
                    }
                }
                else
                {
                    // Error
                    strStatus = string.Format("{0}(Error:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), Common.GetString(ph.ErrorCode));
                    this.SafeInvoke(l =>
                    {
                        lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus;
                        SendTimezoneData();
                    });
                }
            }
            else if (ph.Command == (byte)SocketManager.CMD.NOTIFY_ACCESSLOG2)
            {
                this.SafeInvoke(l => timer_log.Stop());
                this.SafeInvoke(l => timer_sync.Stop());

                if (ph.ErrorCode[0] == '0')
                {
                    switch (ph.Param3[0])
                    {
                        case 0x01: // Get Log Count
                            m_LogCount = ph.Param2;
                            //m_LogBase = m_LogCount - 10000;
                            if (m_LogCount > 0)
                            {
                                strStatus = string.Format("0/{0}", m_LogCount);
                                this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus);
                                this.SafeInvoke(l => GetTerminalAccessLogData());
                            }
                            else // None Log Data
                            {
                                strStatus = "0/0";
                                this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus);
                                m_LogCount = 0;
                                m_LogBase = 0;
                                this.SafeInvoke(l => GetTerminalAccessLogCount());
                            }
                            break;
                        case 0x02: // Get Log Data
                            if (m_LogBase < ph.Param1 + ph.Param2)
                                m_LogBase = ph.Param1 + ph.Param2;
                            else
                                break;
                            
                            strStatus = string.Format("{0}/{1}", m_LogBase, m_LogCount);
                            this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus);
                            //실제 저장은 서버에서 한다.
                            //pLogData = (BYTE*)rcvBuf;
                            //SaveTerminalLogData(rcvBuf, ph.Param2);

                            if (chkPicture.Checked)
                                ph.Param3[2] = 0x00; // 사진 첨부함
                            else
                                ph.Param3[2] = 0x01;

                            if (ph.Param2 == 0)
                            {
                                strStatus = string.Format("{0}/{1}(Error:{2})", m_LogBase, m_LogCount, "EmptyRecord");
                                this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus);
                                this.SafeInvoke(l => btnReTry.Visible = true);
                            }
                            else if (m_LogCount > m_LogBase)
                            {
                                //memset(&ph, 0x00, BLOCKHEADSIZE);
                                ph.Start = SocketManager.START_MARK;
                                ph.Command = (byte)SocketManager.CMD.NOTIFY_ACCESSLOG2;
                                ph.ClientID = SystemConfig.CID; ;
                                ph.TerminalID = m_TerminalID;
                                ph.Param1 = m_LogBase;
                                if ((m_LogCount - m_LogBase) > Global.MAX_GETLOGCOUNT)
                                    ph.Param2 = Global.MAX_GETLOGCOUNT;
                                else
                                    ph.Param2 = m_LogCount - m_LogBase;
                                ph.Param3[0] = 0x02; // User Insert
                                byte[] accDataArr;
                                if (m_accDate == null)
                                    accDataArr = new byte[0];
                                else
                                    accDataArr = DataManager.StructToByte(m_accDate);
                                if (m_LogType == 3)
                                {
                                    ph.ExtraDataLen = (ushort)Marshal.SizeOf(new Access_Date()); // 기간데이타 적용
                                    ph.ExtraCheckSum = DataManager.GetExtraCheckSum(accDataArr);
                                }
                                else
                                {
                                    ph.ExtraDataLen = 0;
                                    ph.ExtraCheckSum = 0;
                                }
                                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));

                                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), accDataArr, false);

                                this.SafeInvoke(l => timer_sync.Start());
                                this.SafeInvoke(l => timer_log.Start());
                            }
                            else
                            {
                                ph.Start = SocketManager.START_MARK;
                                ph.Command = (byte)SocketManager.CMD.NOTIFY_ACCESSLOG2;
                                ph.ClientID = SystemConfig.CID;
                                ph.TerminalID = m_TerminalID;
                                ph.Param3[0] = 0x03; // Del Log Count
                                ph.ExtraDataLen = 0;
                                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                                ph.ExtraCheckSum = 0;
                                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

                                this.SafeInvoke(l => timer_sync.Start());
                            }
                            break;
                        case 0x03: // Delete Log
                            m_LogCount = 0;
                            m_LogBase = 0;
                            this.SafeInvoke(l => GetTerminalAccessLogCount());
                            break;
                    }
                }
                else
                {
                    int CheckedIndex = m_TerminalCheckedIndex; // 마지막 Index 저장
                    strStatus = string.Format("{0}(Error:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), Common.GetString(ph.ErrorCode));
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus);
                    this.SafeInvoke(l =>
                    {
                        int ret = GetTerminalAccessLogCount(); // 다음 단말기로 넘어감
                        if (ret == 1)
                        {
                            // 다음 단말기 없음. 이어받기 버튼 active
                            btnReTry.Visible = true;
                            m_TerminalCheckedIndex = CheckedIndex;
                        }
                    });

                }
            }
            else if (ph.Command == (byte)SocketManager.CMD.NOTIFY_AUDITLOG)
            {
                this.SafeInvoke(l => timer_sync.Stop());
                if (ph.ErrorCode[0] == '0')
                {
                    switch (ph.Param3[0])
                    {
                        case 0x01: // Get Log Count
                            m_LogCount = ph.Param2;
                            if (m_LogCount > 0)
                            {
                                strStatus = string.Format("0/{0}", m_LogCount);
                                this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus);
                                this.SafeInvoke(l => GetTerminalAuditLogData());
                            }
                            else // None Log Data
                            {
                                strStatus = "0/0";
                                this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus);
                                m_LogCount = 0;
                                m_LogBase = 0;
                                this.SafeInvoke(l => GetTerminalAuditLogCount());
                            }
                            break;
                        case 0x02: // Get Log Data
                            m_LogBase = ph.Param1 + ph.Param2;

                            strStatus = string.Format("{0}/{1}", m_LogBase, m_LogCount);
                            this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus);
                            //실제 저장은 서버에서 한다.
                            //pLogData = (BYTE*)rcvBuf;
                            //SaveTerminalLogData(&pLogData[BLOCKHEADSIZE], ph.Param2);
                            if (m_LogCount > m_LogBase)
                            {
                                //memset(&ph, 0x00, BLOCKHEADSIZE);
                                ph.Start = SocketManager.START_MARK;
                                ph.Command = (byte)SocketManager.CMD.NOTIFY_AUDITLOG;
                                ph.ClientID = SystemConfig.CID;
                                ph.TerminalID = m_TerminalID;
                                ph.Param1 = m_LogBase;
                                if ((m_LogCount - m_LogBase) > Global.MAX_GETLOGCOUNT)
                                    ph.Param2 = Global.MAX_GETLOGCOUNT;
                                else
                                    ph.Param2 = m_LogCount - m_LogBase;
                                ph.Param3[0] = 0x02; // User Insert
                                ph.ExtraDataLen = 0;
                                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                                ph.ExtraCheckSum = 0;
                                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

                                this.SafeInvoke(l => timer_sync.Start());
                            }
                            else
                            {
                                //memset(&ph, 0x00, BLOCKHEADSIZE);
                                ph.Start = SocketManager.START_MARK;
                                ph.Command = (byte)SocketManager.CMD.NOTIFY_AUDITLOG;
                                ph.ClientID = SystemConfig.CID;
                                ph.TerminalID = m_TerminalID;
                                ph.Param3[0] = 0x03; // Del Log Count
                                ph.ExtraDataLen = 0;
                                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                                ph.ExtraCheckSum = 0;
                                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

                                this.SafeInvoke(l => timer_sync.Start());
                            }
                            break;
                        case 0x03: // Delete Log
                            m_LogCount = 0;
                            m_LogBase = 0;
                            this.SafeInvoke(l => GetTerminalAuditLogCount());
                            break;
                    }
                }
                else
                {
                    strStatus = string.Format("{0}(Error:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), Common.GetString(ph.ErrorCode));
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus);

                    GetTerminalAuditLogCount();
                }

            }
            else if (ph.Command == (byte)SocketManager.CMD.SEND_CONFIG_EX)
            {
                this.SafeInvoke(l => timer_sync.Stop());
                if (ph.ErrorCode[0] == '0')
                {
                    // Success
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));
                }
                else
                {
                    // Error
                    strStatus = string.Format("{0}(Error:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), Common.GetString(ph.ErrorCode));
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus);
                }
                this.SafeInvoke(l => SendOptionData());

            }
            else if (ph.Command == (byte)SocketManager.CMD.SEND_SIREN || ph.Command == (byte)SocketManager.CMD.SEND_MEALCONFIG)
            {
                this.SafeInvoke(l => timer_sync.Stop());
                if (ph.ErrorCode[0] == '0')
                {
                    // Success
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));
                }
                else
                {
                    // Error
                    strStatus = string.Format("{0}(Error:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), Common.GetString(ph.ErrorCode));
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus);

                }
                this.SafeInvoke(l => SendSirenData());

            }
            else if (ph.Command == (byte)SocketManager.CMD.WORKING_TIME)
            {
                /*
		        KillTimer(TIMER_SYNCH);
		        if(ph.ErrorCode[0] == '0')
		        {
			        // Success
			        lsvTerminal.SetItemText(m_TerminalCheckedIndex, (int)IDX.STATUS, MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));
		        }
		        else
		        {
			        // Error
			        strStatus = string.Format( "%s(Error:%s)", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), ph.ErrorCode);
			        this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text= strStatus);

		        }
		        SendWorkingTime();
                 * */
            }
            else if (ph.Command == (byte)SocketManager.CMD.WIEGAND_FORMAT)
            {
                this.SafeInvoke(l => timer_sync.Stop());
                if (ph.ErrorCode[0] == '0')
                {
                    // Success
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));

                    DBFunction dbFunc = new DBFunction();
                    if (ph.Param3[1] == 0x02)
                        dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SETTING, LOG.DETAIL_SET_WIEGAND_FORMAT, LOG.PROC_SEND, "AC" + ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), "In");
                    else if (ph.Param3[1] == 0x01)
                        dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SETTING, LOG.DETAIL_SET_WIEGAND_FORMAT, LOG.PROC_SEND, "AC" + ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'), "Out");

                }
                else
                {
                    // Error
                    strStatus = string.Format("{0}(Error:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), Common.GetString(ph.ErrorCode));
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus);
                }
                this.SafeInvoke(l => SendWiegandFormat());
            }
            else if (ph.Command == (byte)SocketManager.CMD.SEND_ACCESS_SCHEDULE)
            {
                this.SafeInvoke(l => timer_sync.Stop());
                if (ph.Param3[0] == 0x00)   //Get
                {
                }
                else if (ph.Param3[0] == 0x01)  //Set
                {
                    if (ph.ErrorCode[0] == '0') //Success
                    {
                        this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));

                        DBFunction dbFunc = new DBFunction();
                        dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_SETTING, LOG.DETAIL_SET_ACCESSGROUP_SHIFT, LOG.PROC_SEND, "AC" + ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));

                    }
                    else    //Error
                    {
                        strStatus = string.Format("{0}(Error:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), Common.GetString(ph.ErrorCode));
                        this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus);
                    }
                    this.SafeInvoke(l => SendAccessShiftSchedule());
                }
            }
            else if (ph.Command == (byte)SocketManager.CMD.SET_EMERGENCY)
            {
                this.SafeInvoke(l => timer_sync.Stop());
                if (ph.ErrorCode[0] == '0')
                { // Success
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));

                    DBFunction dbFunc = new DBFunction();
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL_CONTROL, LOG.DETAIL_RESET_EMERGENCY, LOG.PROC_SEND, "AC" + ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                }
                else
                { // Error
                    strStatus = string.Format("{0}(Error:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), Common.GetString(ph.ErrorCode));
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus);
                }
                this.SafeInvoke(l => SendSetEmergency());
            }
            else if (ph.Command == (byte)SocketManager.CMD.TERMINAL_LOCK_CONTROL)
            {
                this.SafeInvoke(l => timer_sync.Stop());
                if (ph.ErrorCode[0] == '0')
                {   // Success
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));

                    DBFunction dbFunc = new DBFunction();
                    if (ph.Param3[0] == 0) // 해제
                        dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL_CONTROL, LOG.DETAIL_REREASE_LOCKDOWN, LOG.PROC_SEND, "AC" + ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                    else if (ph.Param3[0] == 1) // 설정
                        dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL_CONTROL, LOG.DETAIL_LOCKDOWN, LOG.PROC_SEND, "AC" + ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                }
                else
                {  // Error
                    strStatus = string.Format("{0}(Error:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), Common.GetString(ph.ErrorCode));
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus);
                }
                this.SafeInvoke(l => SendTerminalLockControl());
            }
            else if (ph.Command == (byte)SocketManager.CMD.REQUEST_FWVERSION)
            {
                /*
		        char szVer[300] = {0,};
		        memcpy(szVer, &rcvBuf[sizeof(PACKET_HEADER)], ph.ExtraDataLen);
		        string strName;
		        int nItem = GetListItemWithID(ph.TerminalID, 1, strName);
		        if(nItem >= 0)
			        lsvTerminal.SetItemText(nItem, (int)IDX.VERSION, szVer);
                 * */
            }
            else if (ph.Command == (byte)SocketManager.CMD.VOIP_CONFIGURATION)
            {
                /*
		        KillTimer(TIMER_SYNCH);
		        if(ph.ErrorCode[0] == '0')
		        {
			        // Success
			        lsvTerminal.SetItemText(m_TerminalCheckedIndex, (int)IDX.STATUS, MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));
		        }
		        else
		        {
			        // Error
			        strStatus = string.Format( "%s(Error:%s)", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), ph.ErrorCode);
			        this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text= strStatus);

		        }
		        SendOrganizationData();
                 * */
            }
            else if (ph.Command == (byte)SocketManager.CMD.SEND_OPENDOOR)
            {
                this.SafeInvoke(l => timer_sync.Stop());
                if (Common.GetString(ph.ErrorCode) == "0000")
                {   // Success
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));

                    //ph.Param2 = opt;  //0:open 1:unlock 2:lock
                    //ph.Param3[0] = opt;  // open option
                    //ph.Param3[7] = door; // door 1 ~ 4

                    DBFunction dbFunc = new DBFunction();
                    if (ph.Param2 == 0)
                        dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL_CONTROL, LOG.DETAIL_OPEN, LOG.PROC_SEND, "AC" + ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                    else if (ph.Param2 == 1)
                        dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL_CONTROL, LOG.DETAIL_UNLOCK, LOG.PROC_SEND, "AC" + ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                    else if (ph.Param2 == 2)
                        dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TERMINAL_CONTROL, LOG.DETAIL_LOCK, LOG.PROC_SEND, "AC" + ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));
                }
                else
                {  // Error
                    strStatus = string.Format("{0}(Error:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), Common.GetString(ph.ErrorCode));
                    this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus);
                }
                this.SafeInvoke(l => SendDoorOpen());
            }

        }

        #region ----------------------------------------------------- 사용자 다운로드 -----------------------------------------------------
        private void AsyncUserDownload(object ph)
        {
            //this.SafeInvoke(l => UserDownload((PACKET_HEADER)ph));

            //UserDownload(ph);
            UserDownload((PACKET_HEADER)ph);
        }

        private void UserDownload(PACKET_HEADER ph)
        {
            string strStatus;

            try
            {
                if (ph.ErrorCode[0] == '0') // 작업 성공
                {
                    switch (ph.Param3[0])
                    {
                        case 0x01: // 추가
                            // Success
                            if (ph.Command == (byte)SocketManager.CMD.SEND_USER3 & ph.Param3[5] != 0) break; // (byte)SocketManager.CMD.SEND_USER3_FACE 데이터 계속 있음
                            if (ph.Command == (byte)SocketManager.CMD.SEND_USER3_FACE & ph.Param2 != 0) break; // (byte)SocketManager.CMD.SEND_USER3_FACE 데이터 계속 있음

#if _USER_MULTI_SEND   //다중전송
                            {
                                SENDUSERSTATUS senduserstatus = m_mapTerminalUserDownload[ph.TerminalID];
                                if (senduserstatus != null)
                                {
                                    senduserstatus.nProcessingCount++;
                                    strStatus = string.Format("{0}/{1} ({2}:{3})", senduserstatus.nProcessingCount, m_ProcessCount, MultiLanguage.GetText(MultiLanUnique.TDS_DELETE), senduserstatus.nSkipCount);

                                    if (senduserstatus.nProcessingCount > m_ProcessCount)
                                    {
                                        MultiSendUser();
                                        return;
                                    }

                                    int nRow = m_SelectTerminalList[ph.TerminalID];
                                    if (nRow >= 0)
                                    {
                                        DBFunction dbFunc = new DBFunction();
                                        dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_SEND_TERMINAL, LOG.PROC_INSERT, ph.Param1.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), "AC"+ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));

                                        if (lsvTerminal.InvokeRequired)
                                            lsvTerminal.BeginInvoke(new Action(() => lsvTerminal.Items[nRow].SubItems[(int)IDX.STATUS].Text = strStatus));
                                        else
                                            lsvTerminal.Items[nRow].SubItems[(int)IDX.STATUS].Text = strStatus;

                                        senduserstatus.nUserCheckIndex++;

                                        if (senduserstatus.nUserCheckIndex < m_SelectList.Count)
                                        {
                                            int nUserID = Convert.ToInt32(m_SelectList[senduserstatus.nUserCheckIndex]);
                                            SendUserData(ph.TerminalID, nUserID);
                                        }
                                        else
                                        {
                                            MultiSendUser();
                                        }

                                        if (senduserstatus.nProcessingCount % 50 == 0)
                                        {
                                            if (lsvTerminal.InvokeRequired)
                                                lsvTerminal.BeginInvoke(new Action(() => lsvTerminal.Refresh()));
                                            else
                                                lsvTerminal.Refresh();
                                            
                                        }
                                        Application.DoEvents();
                                    }
                                
                                }


                            }
#else
                                m_ProcessingCount++;
                                strStatus = string.Format("{0}/{1} ({2}:{3})", m_ProcessingCount, m_ProcessCount, MultiLanguage.GetText(MultiLanUnique.TDS_DELETE), m_SkipCount);

                                lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus;
                                SendUserData();
#endif

                            break;
                        case 0x02: // 삭제
#if _USER_MULTI_SEND    //다중전송
                            {
                                SENDUSERSTATUS senduserstatus = m_mapTerminalUserDownload[ph.TerminalID];
                                if (senduserstatus != null)
                                {
                                    senduserstatus.nProcessingCount++;
                                    senduserstatus.nSkipCount++;
                                    strStatus = string.Format("{0}/{1} ({2}:{3})", senduserstatus.nProcessingCount, m_ProcessCount, MultiLanguage.GetText(MultiLanUnique.TDS_DELETE), senduserstatus.nSkipCount);

                                    if (senduserstatus.nProcessingCount > m_ProcessCount)
                                    {
                                        MultiSendUser();
                                        return;
                                    }

                                    int nRow = m_SelectTerminalList[ph.TerminalID];
                                    if (nRow >= 0)
                                    {
                                        DBFunction dbFunc = new DBFunction();
                                        dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_EMPLOYEE, LOG.DETAIL_SEND_TERMINAL, LOG.PROC_DELETE, ph.Param1.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), "AC" + ph.TerminalID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0'));

                                        if (lsvTerminal.InvokeRequired)
                                            lsvTerminal.BeginInvoke(new Action(() => lsvTerminal.Items[nRow].SubItems[(int)IDX.STATUS].Text = strStatus));
                                        else
                                            lsvTerminal.Items[nRow].SubItems[(int)IDX.STATUS].Text = strStatus;
                                        this.SafeInvoke(s => AddErrorMsg(nRow, ph.Param1, MultiLanguage.GetText(MultiLanUnique.TDS_DELETE)));

                                        senduserstatus.nUserCheckIndex++;
                                        if (senduserstatus.nUserCheckIndex < m_SelectList.Count)
                                        {
                                            int nUserID = Convert.ToInt32(m_SelectList[senduserstatus.nUserCheckIndex]);
                                            SendUserData(ph.TerminalID, nUserID);
                                        }
                                        else
                                        {
                                            MultiSendUser();
                                        }

                                        if (senduserstatus.nProcessingCount % 50 == 0)
                                        {
                                            if (lsvTerminal.InvokeRequired)
                                                lsvTerminal.BeginInvoke(new Action(() => lsvTerminal.Refresh()));
                                            else
                                                lsvTerminal.Refresh();
                                            
                                        }
                                        Application.DoEvents();
                                    }
                                }
                            }

#else
                                m_ProcessingCount++;
                                m_SkipCount++;
                                strStatus = string.Format("{0}/{1} ({2}:{3})", m_ProcessingCount, m_ProcessCount, MultiLanguage.GetText(MultiLanUnique.TDS_DELETE), m_SkipCount);
                                AddErrorMsg(m_TerminalCheckedIndex, ph.Param1, MultiLanguage.GetText(MultiLanUnique.TDS_DELETE));

                                lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus;
                                SendUserData();
#endif
                            break;
                    }
                }
                else // 작업 실패
                {
#if _USER_MULTI_SEND    //다중전송
                    SENDUSERSTATUS senduserstatus = m_mapTerminalUserDownload[ph.TerminalID];
                    if (senduserstatus != null)
                    {
                        switch (ph.Param3[0])
                        {
                            case 0x01:  //사용자 추가
                                {
                                    //Error
                                    senduserstatus.nProcessingCount++;
                                    strStatus = string.Format("{0}/{1} ({2}:{3}, Error:{4})", senduserstatus.nProcessingCount, m_ProcessCount, MultiLanguage.GetText(MultiLanUnique.TDS_DELETE), senduserstatus.nSkipCount, Common.GetString(ph.ErrorCode));
                                    
                                    int nRow = m_SelectTerminalList[ph.TerminalID];
                                    if (nRow >= 0)
                                    {
                                        if (lsvTerminal.InvokeRequired)
                                            lsvTerminal.BeginInvoke(new Action(() => lsvTerminal.Items[nRow].SubItems[(int)IDX.STATUS].Text = strStatus));
                                        else
                                            lsvTerminal.Items[nRow].SubItems[(int)IDX.STATUS].Text = strStatus;
                                        this.SafeInvoke(s => AddErrorMsg(nRow, ph.Param1, string.Format("Error:{0}", Common.GetString(ph.ErrorCode))));
                                        // 501 일 경우 단말기 사용자 풀 에러 발생
                                    }
                                }
                                break;
                            case 0x02:  //사용자 삭제
                                {
                                    senduserstatus.nProcessingCount++;
                                    senduserstatus.nSkipCount++;
                                    strStatus = string.Format("{0}/{1} ({2}:{3}, Error:{4})", senduserstatus.nProcessingCount, m_ProcessCount, MultiLanguage.GetText(MultiLanUnique.TDS_DELETE), senduserstatus.nSkipCount, Common.GetString(ph.ErrorCode));
                                    
                                    int nRow = m_SelectTerminalList[ph.TerminalID];
                                    if (nRow >= 0)
                                    {
                                        if (lsvTerminal.InvokeRequired)
                                            lsvTerminal.BeginInvoke(new Action(() => lsvTerminal.Items[nRow].SubItems[(int)IDX.STATUS].Text = strStatus));
                                        else
                                            lsvTerminal.Items[nRow].SubItems[(int)IDX.STATUS].Text = strStatus;
                                        this.SafeInvoke(s => AddErrorMsg(nRow, ph.Param1, string.Format("Error:{0}", Common.GetString(ph.ErrorCode))));

                                        senduserstatus.nUserCheckIndex++;
                                        if (senduserstatus.nUserCheckIndex < m_SelectList.Count)
                                        {
                                            int nUserID = Convert.ToInt32(m_SelectList[senduserstatus.nUserCheckIndex]);
                                            SendUserData(ph.TerminalID, nUserID);
                                        }
                                    }
                                }
                                break;
                            default:
                                {
                                    if (senduserstatus.nRetryCount < 3)  //재시도
                                    {
                                        senduserstatus.nRetryCount++;
                                        int nUserID = Convert.ToInt32(m_SelectList[senduserstatus.nUserCheckIndex]);
                                        SendUserData(ph.TerminalID, nUserID);
                                    }
                                    else
                                    {
                                        int nUserID = Convert.ToInt32(m_SelectList[senduserstatus.nUserCheckIndex]);
                                        strStatus = string.Format("{0}(Error:{1},ID:{2})", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), Common.GetString(ph.ErrorCode), nUserID);

                                        int nRow = m_SelectTerminalList[ph.TerminalID];
                                        if (lsvTerminal.InvokeRequired)
                                            lsvTerminal.BeginInvoke(new Action(() => lsvTerminal.Items[nRow].SubItems[(int)IDX.STATUS].Text = strStatus));
                                        else
                                            lsvTerminal.Items[nRow].SubItems[(int)IDX.STATUS].Text = strStatus;
                                        this.SafeInvoke(s => AddErrorMsg(nRow, ph.Param1, string.Format("Error:{0}", Common.GetString(ph.ErrorCode))));

                                        // 다음 단말기 진행 by cider 
                                        senduserstatus.nUserCheckIndex++;

                                        if (m_TerminalCheckedIndex == -1)
                                        {
                                            EndProcessUserDownload();  // 비정상이면서 종료
                                            return;
                                        }

                                        MultiSendUser();
                                    }
                                   
                                }
                                break;
                        }
                    }
#else
                        switch (ph.Param3[0])
                        {
                            case 0x01: // 사용자 추가
                                // Error
                                m_ProcessingCount++;
                                strStatus = string.Format("{0}/{1} ({2}:{3}, Error:{4})", m_ProcessingCount, m_ProcessCount, MultiLanguage.GetText(MultiLanUnique.TDS_DELETE), m_SkipCount, Common.GetString(ph.ErrorCode));
                                lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus;
                                AddErrorMsg(m_TerminalCheckedIndex, ph.Param1, string.Format("Error:{0}", Common.GetString(ph.ErrorCode)));
                                break;
                            case 0x02: // 사용자 삭제
                                m_ProcessingCount++;
                                m_SkipCount++;
                                strStatus = string.Format("{0}/{1} ({2}:{3}, Error:{4})", m_ProcessingCount, m_ProcessCount, MultiLanguage.GetText(MultiLanUnique.TDS_DELETE), m_SkipCount, Common.GetString(ph.ErrorCode));
                                lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus;
                                AddErrorMsg(m_TerminalCheckedIndex, ph.Param1, string.Format("Error:{0}", Common.GetString(ph.ErrorCode)));
                                SendUserData();
                                break;
                            default:
                                strStatus = string.Format("{0}(Error:{1})", MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), Common.GetString(ph.ErrorCode));
                                lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = strStatus;
                                AddErrorMsg(m_TerminalCheckedIndex, ph.Param1, string.Format("Error:{0}", Common.GetString(ph.ErrorCode)));

                                // 다음 단말기 진행 by cider 
                                m_TerminalCheckedIndex = GetNextCheckedTerminalItem(m_TerminalCheckedIndex + 1); // From First
                                if (m_TerminalCheckedIndex == -1)
                                {
                                    EndProcessUserDownload();  // 비정상이면서 종료
                                    return;
                                }
                                m_UserCheckedIndex = -1;
                                m_ProcessingCount = 0;
                                m_SkipCount = 0;
                                lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = Global.strProcessing;
                                lsvTerminal.Items[m_TerminalCheckedIndex].Selected = true;
                                //lsvTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE);

                                SendUserData();
                                break;
                        }
#endif
                }

            }
            catch (Exception e)
            {
                log.Error(e);
            }
        }

#if     _USER_MULTI_SEND    //다중전송
        private void MultiSendUser()
        {
            if (m_TerminalCheckedIndex < 0)
                return;

            m_TerminalCheckedIndex = m_TerminalCheckedIndex + 1; // GetNextCheckedTerminalItem(m_TerminalCheckedIndex + 1);
            if (m_TerminalCheckedIndex > 0 && m_TerminalCheckedIndex < m_SelectTerminalList.Count)
            {
                int nTerminalID = m_SelectTerminalList.Keys.ElementAt(m_TerminalCheckedIndex); // m_SelectTerminalList[m_TerminalCheckedIndex]; //Convert.ToInt32(lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.ID].Text);
                SENDUSERSTATUS suStatus = m_mapTerminalUserDownload[nTerminalID];
                if (suStatus != null)
                {
                    suStatus.nProcessingCount = 0;
                    suStatus.nSkipCount = 0;
                    suStatus.nUserCheckIndex = 0;

                    int nUserID = Convert.ToInt32(m_SelectList[suStatus.nUserCheckIndex]);

                    this.SafeInvoke(s => UpdateTerminalStatus(nTerminalID, Global.strProcessing));
                    UserMultiSendDelegate sendUserDelegate = new UserMultiSendDelegate(SendUserData);
                    IAsyncResult aResult = sendUserDelegate.BeginInvoke(nTerminalID, nUserID, null, null);

                }
            }
            else
            {
                if (btnProcess.InvokeRequired)
                    btnProcess.BeginInvoke(new Action(() => btnProcess.Enabled = true));
                else
                    btnProcess.Enabled = true;
            }
        }

        private void SendUserData(int nTid, int nUid)
        {
            lock (_multiSendSyncLock)
            {
                PK_USER_INFO UserInfo = new PK_USER_INFO();

                int ExtraLen = 0, faceLen = 0;

                // 단말기에서 지원하는 인증 수단 체크
                byte[] dwLen = new byte[4];
                byte[] d_AuthType = new byte[4];

                TERMINAL_AUTHPROPERTY terminalAuthType = new TERMINAL_AUTHPROPERTY();
                if (!m_SendTerminalAuthType.ContainsKey(nTid))
                {
                    string strQuery = string.Format("where L_ID={0}", nTid);
                    byte dwError = SocketManager.UDBClient.dbRecordRead("tTerminal", 1, strQuery,
                                        "L_AuthType", UDBClient.DefColType.COL_LONG, d_AuthType, d_AuthType.Length, dwLen);
                    if ((byte)UDBClient.DefRsp.RSP_OK == dwError)
                    {
                        ushort authType = (ushort)BitConverter.ToUInt16(d_AuthType, 0);
                        terminalAuthType.SetShort(authType); // 단말기가 지원하는 인증 타입
                        m_SendTerminalAuthType.Add(nTid, terminalAuthType);
                    }
                }
                else
                {
                    terminalAuthType = m_SendTerminalAuthType[nTid];
                }


                UserInfo = new PK_USER_INFO();
                ExtraLen += MakeUserInfo(nUid, nTid, UserInfo);

                ExtraData = new byte[SIZE.EXTRA_DATASIZE];
                ExtraLen += MakeUserData(nUid, UserInfo, ExtraData);

                int nMultiPacket = 0;
#if _AC7000_MULTI
                // 얼굴 데이터는 최대 ExtraData 사이즈 보다 큰경우가 있어서 별도로 보낸다.

                if (!terminalAuthType.bFace)
                {
#if true        //20150727 : hwang
                    USER_PROPERTY up = new USER_PROPERTY();
                    USER_PROPERTY_EX up_ex = new USER_PROPERTY_EX();
                    up = UserInfo.User_Property();
                    up_ex = UserInfo.User_PropertyEx();

                    if ((up_ex.face == true) && (up.finger == false &&
                                                 up.card == false &&
                                                 up.password == false &&
                                                 up.fpcard == false &&
                                                 up.cardid == false))
                    {
                        UserInfo.AuthTypeEx = 0;
                    }

#else
                pUserInfo.AuthTypeEx = 0;
#endif
                    FaceData = new byte[0];
                    faceLen = 0; // 얼굴인식 지원하지 않는 단말기
                }
                else
                {
                    FaceData = new byte[SIZE.EXTRA_DATASIZE * 2];
                    faceLen = MakeFaceData(nUid, FaceData);
                }

                int nPacketSize = SIZE.EXTRA_DATASIZE / 2 + 10000;  //by cider;
                if (faceLen > 0)
                {
                    nMultiPacket = faceLen / nPacketSize;
                    if (faceLen % nPacketSize != 0) nMultiPacket++;
                }
#endif

                PACKET_HEADER ph = new PACKET_HEADER();

                // 단말기 타임아웃 타이머 설정
                if (m_multiSendTimer.ContainsKey(nTid))
                {
                    this.SafeInvoke(s => m_multiSendTimer[nTid].Start());
                }
                else
                {
                    System.Windows.Forms.Timer synctime = new System.Windows.Forms.Timer();
                    synctime.Interval = SYNCH_TIMEOUT;
                    synctime.Tick += timer_multiSend_Tick;
                    synctime.Tag = nTid;
                    this.SafeInvoke(s => synctime.Start());
                    AddMultUserTimer(nTid, synctime);
                }

                // 출입그룹 미지정자 출입제한 처리 ==> by kks
                if (SystemConfig.ServerConfig.Gerneral.defNotAccess == 1 && (Common.GetString(UserInfo.AccessGroup) == Global.NONE_DEFINED))
                {
                    ph.Start = SocketManager.START_MARK;
                    ph.Command = (byte)SocketManager.CMD.SEND_USER3;
                    ph.ClientID = SystemConfig.CID;
                    ph.TerminalID = nTid;
                    ph.Param1 = nUid;
                    ph.Param3[0] = 0x02; // User Delete
                    ph.ExtraDataLen = 0;
                    ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                    SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

                    return;
                }
                string strAccessGroup = Common.GetString(d_AccessGroup, 0, d_AccessGroup.Length);
                int nResult = CheckValidUser(nUid, strAccessGroup, nTid);
                if (nResult == 0
                    || (UserInfo.AuthTypeEx == 0 && UserInfo.UserID > 0  //DB에서 사용자정보를 정상적으로 가져온 경우 추가함
                    && (!UserInfo.User_Property().card
                    && !UserInfo.User_Property().finger
                    && !UserInfo.User_Property().password
                    && !UserInfo.User_Property().fpcard
                    && !UserInfo.User_PropertyEx().face
                    && !UserInfo.User_PropertyEx().iris
                    && !UserInfo.User_PropertyEx().mobilekey))) // 인증 수단이 없는 경우 
                {
                    //m_UserCheckedIndex++;
                    ph.Start = SocketManager.START_MARK;
                    ph.Command = (byte)SocketManager.CMD.SEND_USER3;
                    ph.ClientID = SystemConfig.CID;
                    ph.TerminalID = nTid;
                    ph.Param1 = nUid;
                    ph.Param3[0] = 0x02; // User Delete
                    ph.ExtraDataLen = 0;
                    ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                    SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

                    return;
                }

                if (nResult < 0 || UserInfo.UserID == 0) //2019.06.27 DB 에러시 처리
                {
                    log.Debug("DB error");
                    
                    ph.Start = SocketManager.START_MARK;
                    ph.Command = (byte)SocketManager.CMD.SEND_USER3;
                    ph.ClientID = SystemConfig.CID;
                    ph.TerminalID = nTid;
                    ph.ErrorCode = Common.ConvertErrorCode((int)ERR.DB_ACCESS); 
                    ph.ExtraDataLen = 0;
                    Client_onSocketReceive(this, new SocketReceivedInfoEvent() { PacketHeader = ph });
                    return;
                }
               
                ph.Start = SocketManager.START_MARK;
                ph.Command = (byte)SocketManager.CMD.SEND_USER3;
                ph.ClientID = SystemConfig.CID;
                ph.TerminalID = nTid;
                ph.Param1 = nUid;
                ph.Param3[0] = 0x01; // User Insert
                ph.Param3[1] = 0x01;
                ph.Param3[5] = (byte)nMultiPacket; // Face Data 패킷 개수            
                ph.ExtraDataLen = (ushort)ExtraLen;
                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                ph.ExtraCheckSum += DataManager.GetExtraCheckSum(DataManager.StructToByte(UserInfo), Marshal.SizeOf(UserInfo));
                ph.ExtraCheckSum += DataManager.GetExtraCheckSum(ExtraData, ExtraLen - Marshal.SizeOf(UserInfo));

                byte[] exData = new byte[SIZE.MAX_SOCKET_BUFFSIZE];
                int exLen = 0;
                Common.memcpy(exData, exLen, DataManager.StructToByte(UserInfo), 0, Marshal.SizeOf(UserInfo)); exLen += Marshal.SizeOf(UserInfo);
                Common.memcpy(exData, exLen, ExtraData, 0, ExtraLen - Marshal.SizeOf(UserInfo)); exLen += (ExtraLen - Marshal.SizeOf(UserInfo));

                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), exData, exLen, false);

#if _AC7000_MULTI
                int idx = 0;
                for (int i = nMultiPacket; i > 0; i--)
                {
                    ph.Command = (byte)SocketManager.CMD.SEND_USER3_FACE;
                    ph.Param2 = i - 1;

                    if (faceLen > nPacketSize)
                    {
                        ph.ExtraDataLen = (ushort)nPacketSize;
                        faceLen = faceLen - nPacketSize;
                    }
                    else
                    {
                        ph.ExtraDataLen = (ushort)faceLen;
                    }

                    byte[] tempArr = new byte[ph.ExtraDataLen];
                    Common.memcpy(tempArr, 0, FaceData, idx, ph.ExtraDataLen);
                    ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                    ph.ExtraCheckSum = DataManager.GetExtraCheckSum(tempArr, ph.ExtraDataLen);

                    SocketManager.Client.SendMessage(DataManager.StructToByte(ph), tempArr, false);

                    idx += ph.ExtraDataLen;
                    //Sleep(100);
                }
#endif // _AC7000

            }

        }
#else // 단일 전송
        private void SendUserData()
        {
            PK_USER_INFO UserInfo = new PK_USER_INFO();

            m_TerminalID = Convert.ToInt32(lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.ID].Text);
            //m_UserCheckedIndex = m_pListView.GetNextCheckedItem(m_UserCheckedIndex+1);
            m_UserCheckedIndex++;

            int ExtraLen = 0, faceLen = 0;
            if (m_UserCheckedIndex >= 0 && m_ListViewItem.Count > m_UserCheckedIndex)
            {
                int UserID = m_UserID = Convert.ToInt32(m_ListViewItem[m_UserCheckedIndex].SubItems[1].Text);


                // 단말기에서 지원하는 인증 수단 체크
                byte[] dwLen = new byte[4];
                byte[] d_AuthType = new byte[4];
                byte[] d_version = new byte[SIZE.VERSION + 1]; byte[] l_version = new byte[4];
                byte dwError = 0;
                m_AuthType = new TERMINAL_AUTHPROPERTY();
                string strQuery = string.Format("where L_ID={0}", m_TerminalID);

                dwError = SocketManager.UDBClient.dbRecordRead("tTerminal", 2, strQuery,
                                    "L_AuthType", UDBClient.DefColType.COL_LONG, d_AuthType, d_AuthType.Length, dwLen,
                                     "C_Version", UDBClient.DefColType.COL_VCHAR, d_version, d_version.Length, l_version);

                if ((byte)UDBClient.DefRsp.RSP_OK == dwError)
                {
                    ushort authType = (ushort)BitConverter.ToUInt16(d_AuthType, 0);
                    m_AuthType.SetShort(authType); // 단말기가 지원하는 인증 타입
                }


                UserInfo = new PK_USER_INFO();
                ExtraLen += MakeUserInfo(UserID, m_TerminalID, UserInfo);

                //ExtraData = new byte[SIZE.EXTRA_DATASIZE];
                ExtraData = new byte[SIZE.MAX_SOCKET_BUFFSIZE];

                ExtraLen += MakeUserData(UserID, UserInfo, ExtraData);

                int nMultiPacket = 0;
#if _AC7000_MULTI
                // 얼굴 데이터는 최대 ExtraData 사이즈 보다 큰경우가 있어서 별도로 보낸다.
                FaceData = new byte[SIZE.EXTRA_DATASIZE * 2];

                faceLen = MakeFaceData(UserID, UserInfo, FaceData);

                int nPacketSize = (SIZE.EXTRA_DATASIZE / 2) + 10000;
                if (faceLen > 0)
                {
                    nMultiPacket = faceLen / nPacketSize;
                    if (faceLen % nPacketSize != 0) nMultiPacket++;
                }
#endif

                PACKET_HEADER ph = new PACKET_HEADER();

                // 출입그룹 미지정자 출입제한 처리 ==> by kks
                if (SystemConfig.ServerConfig.Gerneral.defNotAccess == 1 && Common.GetCode(Common.GetString(UserInfo.AccessGroup)) == Global.NONE_DEFINED)
                {
                    ph.Start = SocketManager.START_MARK;
                    ph.Command = (byte)SocketManager.CMD.SEND_USER3;
                    ph.ClientID = SystemConfig.CID;
                    ph.TerminalID = m_TerminalID;
                    ph.Param1 = UserID;
                    ph.Param3[0] = 0x02; // User Delete
                    ph.ExtraDataLen = 0;
                    ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                    SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);
                    timer_sync.Interval = SYNCH_TIMEOUT;
                    timer_sync.Start();
                    return;
                }
                string strAccessGroup = Common.GetString(d_AccessGroup, 0, d_AccessGroup.Length);
                if (CheckValidUser(UserID, strAccessGroup, m_TerminalID) == false ||
                   (UserInfo.AuthTypeEx == 0 && (!UserInfo.User_Property().card && !UserInfo.User_Property().finger && !UserInfo.User_Property().password && !UserInfo.User_Property().fpcard && !UserInfo.User_PropertyEx().mobilekey))) // 인증 수단이 없는 경우 
                {
                    //m_UserCheckedIndex++;
                    ph.Start = SocketManager.START_MARK;
                    ph.Command = (byte)SocketManager.CMD.SEND_USER3;
                    ph.ClientID = SystemConfig.CID;
                    ph.TerminalID = m_TerminalID;
                    ph.Param1 = UserID;
                    ph.Param3[0] = 0x02; // User Delete
                    ph.ExtraDataLen = 0;
                    ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                    SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);
                    timer_sync.Interval = SYNCH_TIMEOUT;
                    timer_sync.Start();
                    return;
                }

                ph.Start = SocketManager.START_MARK;
                ph.Command = (byte)SocketManager.CMD.SEND_USER3;
                ph.ClientID = SystemConfig.CID;
                ph.TerminalID = m_TerminalID;
                ph.Param1 = UserID;
                ph.Param3[0] = 0x01; // User Insert
                ph.Param3[1] = 0x01;
                ph.Param3[5] = (byte)nMultiPacket; // Face Data 패킷 개수
                ph.ErrorCode = new byte[4] { 0x30, 0x30, 0x30, 0x30 };
                ph.ExtraDataLen = (ushort)ExtraLen;
                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                ph.ExtraCheckSum += DataManager.GetExtraCheckSum(DataManager.StructToByte(UserInfo), Marshal.SizeOf(UserInfo));
                ph.ExtraCheckSum += DataManager.GetExtraCheckSum(ExtraData, ExtraLen - Marshal.SizeOf(UserInfo));

                byte[] exData = new byte[SIZE.MAX_SOCKET_BUFFSIZE];
                int exLen = 0;
                Common.memcpy(exData, exLen, DataManager.StructToByte(UserInfo), 0, Marshal.SizeOf(UserInfo)); exLen += Marshal.SizeOf(UserInfo);
                Common.memcpy(exData, exLen, ExtraData, 0, ExtraLen - Marshal.SizeOf(UserInfo)); exLen += (ExtraLen - Marshal.SizeOf(UserInfo));

                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), exData, exLen, false);

#if _AC7000_MULTI
                int idx = 0;
                for (int i = nMultiPacket; i > 0; i--)
                {
                    ph.Command = (byte)SocketManager.CMD.SEND_USER3_FACE;
                    ph.Param2 = i - 1;

                    if (faceLen > nPacketSize)
                    {
                        ph.ExtraDataLen = (ushort)nPacketSize;
                        faceLen = faceLen - nPacketSize;
                    }
                    else
                    {
                        ph.ExtraDataLen = (ushort)faceLen;
                    }

                    byte[] tempArr = new byte[ph.ExtraDataLen];
                    Common.memcpy(tempArr, 0, FaceData, idx, ph.ExtraDataLen);
                    ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
                    ph.ExtraCheckSum = DataManager.GetExtraCheckSum(tempArr, ph.ExtraDataLen);

                    SocketManager.Client.SendMessage(DataManager.StructToByte(ph), tempArr, false);

                    idx += ph.ExtraDataLen;
                    //Sleep(100);
                }
#endif // _AC7000

                timer_sync.Interval = SYNCH_TIMEOUT;
                timer_sync.Start();
            }
            else
            {
                m_TerminalCheckedIndex = GetNextCheckedTerminalItem(m_TerminalCheckedIndex + 1); // From First
                if (m_TerminalCheckedIndex == -1)
                {
                    EndProcessUserDownload();  // 정상종료
                    return;
                }
                m_ProcessingCount = 0;
                m_SkipCount = 0;
                m_UserCheckedIndex = -1;
                lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = Global.strProcessing;
                lsvTerminal.Items[m_TerminalCheckedIndex].Selected = true;
                //m_lstTerminal.EnsureVisible(m_TerminalCheckedIndex, FALSE); // ?

                SendUserData();
            }
        }
#endif

        private void EndProcessUserDownload() // 사용자 다운로드 종료(정상이든 비정상이든 무조건 처리함)
        {
            // 한번만 관리자에게 통보해줌
            if (fOccurErrorForFingerID)
            {
                if (!fDisplayErrorForFingerID)
                {
                    log.Error("Finger ID Error.!!! Please check log file.!!!");
                    //SetTimer(TIMER_ERRFPID, 10, NULL); // 통신쪽 리턴해 주어야 함
                    fDisplayErrorForFingerID = true;
                }
            }
        }

        private int MakeUserInfo(int UserID, int TerminalID, PK_USER_INFO pUserInfo)
        {
            string strQuery;
            byte[] dwLen = new byte[4];
            Array.Clear(d_Name, 0, d_Name.Length);
            Array.Clear(d_Unique, 0, d_Unique.Length);
            Array.Clear(d_OptDateLimit, 0, d_OptDateLimit.Length);
            Array.Clear(d_DateLimit, 0, d_DateLimit.Length);
            Array.Clear(d_AuthValue, 0, d_AuthValue.Length);
            Array.Clear(d_Password, 0, d_Password.Length);
            Array.Clear(d_Identify, 0, d_Identify.Length);
            Array.Clear(d_VerifyLevel, 0, d_VerifyLevel.Length);
            Array.Clear(d_AccessGroup, 0, d_AccessGroup.Length);
            Array.Clear(d_blacklist, 0, d_blacklist.Length);
            Array.Clear(d_exceptpassback, 0, d_exceptpassback.Length);
            Array.Clear(d_Partition, 0, d_Partition.Length);
            Array.Clear(d_Face1toN, 0, d_Face1toN.Length);
            Array.Clear(d_Iris1toN, 0, d_Iris1toN.Length);
            Array.Clear(d_DuressFinger, 0, d_DuressFinger.Length);

            byte dwError = 0;
            strQuery = string.Format("where L_Id = {0}", UserID);

            dwError = SocketManager.UDBClient.dbRecordRead("tUser", 15, strQuery,
                "C_Name", UDBClient.DefColType.COL_VCHAR, d_Name, d_Name.Length, l_Name,
                "C_Unique", UDBClient.DefColType.COL_VCHAR, d_Unique, d_Unique.Length, l_Unique,
                "L_OptDateLimit", UDBClient.DefColType.COL_LONG, d_OptDateLimit, 4, dwLen,
                "C_DateLimit", UDBClient.DefColType.COL_CHAR, d_DateLimit, d_DateLimit.Length, l_DateLimit,
                "L_AuthValue", UDBClient.DefColType.COL_LONG, d_AuthValue, 4, dwLen,
                //"L_AccessType", UDBClient.DefColType.COL_LONG, d_AccessType, 4, dwLen,
                "C_Password", UDBClient.DefColType.COL_VCHAR, d_Password, d_Password.Length, l_Password,
                "L_Identify", UDBClient.DefColType.COL_LONG, d_Identify, 4, dwLen,
                "L_VerifyLevel", UDBClient.DefColType.COL_LONG, d_VerifyLevel, 4, dwLen,
                "C_AccessGroup", UDBClient.DefColType.COL_CHAR, d_AccessGroup, d_AccessGroup.Length, dwLen,
                "L_Blacklist", UDBClient.DefColType.COL_LONG, d_blacklist, 4, dwLen,
                "L_ExceptPassback", UDBClient.DefColType.COL_LONG, d_exceptpassback, 4, dwLen,
                "L_Partition", UDBClient.DefColType.COL_LONG, d_Partition, 4, dwLen,
                "L_FaceIdentify", UDBClient.DefColType.COL_LONG, d_Face1toN, 4, dwLen,
                "B_DuressFinger", UDBClient.DefColType.COL_LVBINARY, d_DuressFinger, d_DuressFinger.Length, l_DuressFinger,
                "L_IrisIdentify", UDBClient.DefColType.COL_LONG, d_Iris1toN, 4, dwLen);

            if ((byte)UDBClient.DefRsp.RSP_OK == dwError)
            {
                string strName = Common.GetString(d_Name, 0, BitConverter.ToInt32(l_Name, 0));
                string strUnique = Common.GetString(d_Unique, 0, BitConverter.ToInt32(l_Unique, 0));
                string strPwd = Common.GetString(d_Password, 0, BitConverter.ToInt32(l_Password, 0));

                byte[] tmpArr = new byte[65];
                if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                {
                    // 이름
                    Array.Clear(tmpArr, 0, tmpArr.Length);
                    unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strName);
                    strName = Common.GetString(tmpArr);
                    strName = strName.Replace("\0", "");
                    // 사원번호
                    Array.Clear(tmpArr, 0, tmpArr.Length);
                    unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strUnique);
                    strUnique = Common.GetString(tmpArr);
                    strUnique = strUnique.Replace("\0", "");
                    // 단말기 비밀번호
                    Array.Clear(tmpArr, 0, tmpArr.Length);
                    unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strPwd);
                    strPwd = Common.GetString(tmpArr);
                    strPwd = strPwd.Replace("\0", "");
                }

                pUserInfo.UserID = UserID;

                USER_PROPERTY usrProperty = new USER_PROPERTY();
                USER_PROPERTY_EX usrPropertyEx = new USER_PROPERTY_EX();


                byte[] auth_ex = new byte[4];
                Common.memcpy(auth_ex, 0, d_AuthValue, 0, 4);
                usrProperty.SetByte(auth_ex[0]);
                usrPropertyEx.SetByte(auth_ex[1]);
                usrProperty.admin = IsAdmin(TerminalID, UserID);

                byte[] bProperty = new byte[1];
                byte[] bPropertyEx = new byte[1];
                Common.memcpy(bProperty, 0, auth_ex[0], 0, 1);
                Common.memcpy(bPropertyEx, 0, auth_ex[1], 0, 1);

                pUserInfo.User_Property(usrProperty);
                pUserInfo.User_PropertyEx(usrPropertyEx);

                if (usrPropertyEx.GetByte() == 1)    // 얼굴인증 수단만 설정되어 있다면
                {
                    //admin, identify 정보를 임시로 없앰
                    //USER_PROPERTY tmpUsrProperty = new USER_PROPERTY();
                    //tmpUsrProperty.SetByte(bProperty[0]);
                    //tmpUsrProperty.admin = false;
                    //tmpUsrProperty.identify = false;

                    //bProperty[0] = tmpUsrProperty.GetByte();
                    bProperty[0] = (byte)(bProperty[0] << 2);
                    bProperty[0] = (byte)(bProperty[0] >> 2);

                    int nAuthValue;
                    nAuthValue = bProperty[0];
                    nAuthValue += bPropertyEx[0] << 8;
                    pUserInfo.AuthTypeEx = GetUserPropertyFromAuthTypeEx2(nAuthValue);
                    GetUserPropertyFromAuthTypeEx(pUserInfo);
                }
                else
                {
                    pUserInfo.AuthTypeEx = 0;
                }
                
                pUserInfo.SecuLevel.SetVerify(Convert.ToByte(BitConverter.ToInt32(d_VerifyLevel, 0)));
                pUserInfo.OptDateLimit = Convert.ToByte(BitConverter.ToInt32(d_OptDateLimit, 0));

                USER_PROPERTY up = pUserInfo.User_Property();
                up.identify = Convert.ToBoolean(BitConverter.ToInt32(d_Identify, 0));
                pUserInfo.User_Property(up);

                ACCESS_FLAG accessFlag = pUserInfo.Access_Flag();
                accessFlag.Face1toN = Convert.ToBoolean(BitConverter.ToInt32(d_Face1toN, 0)); // 2014.8.28 이재우 추가
                accessFlag.Iris1toN = Convert.ToBoolean(BitConverter.ToInt32(d_Iris1toN, 0)); // 2019.8.28 이재우 추가

                pUserInfo.StartDate = Common.ConvertDateLimit(d_DateLimit, 0);
                pUserInfo.EndDate = Common.ConvertDateLimit(d_DateLimit, 8);

                //pUserInfo.AccessGroup, d_AccessGroup, SIZE_CODE4);
                Buffer.BlockCopy(d_AccessGroup, 0, pUserInfo.AccessGroup, 0, d_AccessGroup.Length > SIZE.CODE4 ? SIZE.CODE4 : d_AccessGroup.Length);

                //memcpy(pUserInfo.UserName, d_Name, SIZE_TUSERNAME);
                tmpArr = Common.GetBytes(strName);
                Buffer.BlockCopy(tmpArr, 0, pUserInfo.UserName, 0, tmpArr.Length >= SIZE.TUSERNAME ? SIZE.TUSERNAME : tmpArr.Length);

                //memcpy(pUserInfo.Unique, d_Unique, SIZE_UNIQUEID);
                tmpArr = Common.GetBytes(strUnique);
                Buffer.BlockCopy(tmpArr, 0, pUserInfo.Unique, 0, tmpArr.Length >= SIZE.UNIQUEID ? SIZE.UNIQUEID : tmpArr.Length);

                //memcpy(pUserInfo.Password, d_Password, SIZE_PASSWORD);
                tmpArr = Common.GetBytes(strPwd);
                Buffer.BlockCopy(tmpArr, 0, pUserInfo.Password, 0, tmpArr.Length > SIZE.PASSWORD ? SIZE.PASSWORD : tmpArr.Length);

                if (SystemConfig.ServerConfig.Gerneral.blacklist == 1 && BitConverter.ToInt32(d_blacklist, 0) == 1)
                    accessFlag.blacklist = true; // blacklist
                else
                    accessFlag.blacklist = false; //  일반
                if (BitConverter.ToInt32(d_exceptpassback, 0) == 1)
                    accessFlag.exceptpassback = true; // Except Passback Flag
                else accessFlag.exceptpassback = false;

                pUserInfo.Access_Flag(accessFlag);
                pUserInfo.Partition = Convert.ToByte(BitConverter.ToInt32(d_Partition, 0));
            }
            else
            {
                //int a = 0;
            }
            return Marshal.SizeOf(pUserInfo);
        }

        private bool IsAdmin(int TerminalID, int UserID)
        {
            string strQuery;
            byte[] d_Id = new byte[4];
            byte[] dwLen = new byte[4];
            byte dwError = 0;
            strQuery = string.Format("where L_TID = {0} and L_UID = {1}", TerminalID, UserID);

            dwError = SocketManager.UDBClient.dbRecordRead("iTerminalAdmin", 1, strQuery,
                "L_UID", UDBClient.DefColType.COL_LONG, d_Id, 4, dwLen);

            if ((byte)UDBClient.DefRsp.RSP_OK == dwError)
            {
                return true;
            }
            return false;
        }

        int MakeUserData(int UserID, PK_USER_INFO pUserInfo, byte[] pExtraData)
        {
            string strQuery = "";
            int dwError = 0;
            int dwExtraLen = 0;
            int dwFingerLen = 0;//, dwFaceLen = 0;
            int dwIrisLen = 0;
            short sLen = 0;
            byte[] dwLen = new byte[4];
            UCBioAPI.Type.FIR_TEXTENCODE textFIR = new UCBioAPI.Type.FIR_TEXTENCODE();
            UCBioAPI.Type.INPUT_FIR inputFIR = new UCBioAPI.Type.INPUT_FIR();
            UCBioAPI.Export.EXPORT_DATA exportData = new UCBioAPI.Export.EXPORT_DATA();

            // 얼굴 데이터 가져오기
            /*
            #ifdef _AC7000
                #ifndef _AC7000_MULTI
                    sprintf(strQuery, "WHERE L_UID = %d", UserID);
                    dwError = SocketManager.UDBClient.dbRecordRead("iUserFace", 1, strQuery,
                        "B_Face", COL_LVBINARY, d_Face, sizeof d_Face, &dwFaceLen);
                    if(RSP_OK == dwError && dwFaceLen > 0 && pUserInfo->AuthTypeEx > 13)
                    {
                        int pos = 0;
                        int FaceNumber = 0;
                        int TotalLen = 0;
                        int FaceType = 0;

                        // FACE_DATA 구조체 참고 
                        memcpy(&TotalLen, &d_Face[pos], 4); pos += 4; // total data length
                        memcpy(&FaceType, &d_Face[pos], 4); pos += 4; // Face Type skip
                        memcpy(&FaceNumber, &d_Face[pos], 4); pos += 4;

                        for(int i = 0; i < FaceNumber; i ++)
                        {
                            pExtraData[dwExtraLen] = 0x08;							dwExtraLen += 1;	
                            long DataLen;
                            memcpy(&DataLen, &d_Face[pos], 4); pos += 4;
                            sLen = DataLen;
                            memcpy(&pExtraData[dwExtraLen], &sLen, 2); dwExtraLen += 2;
                            pos += 4; // skip reserved area
                            memcpy(&pExtraData[dwExtraLen], &d_Face[pos], DataLen); dwExtraLen += DataLen;
                            pos += DataLen;
                        }
                    }
                #endif
            #endif
            */

            if (pUserInfo.User_Property().finger == true)
            {
                byte[] d_IsWideChar = new byte[4];
                byte[] d_Finger = new byte[SIZE.FINGER + 1]; // 2011-02-14일 Buffer Size 변경(10000->15000) : 10지문시 10000바이트 넘음. 이재우
                byte[] l_Finger = new byte[4];

                strQuery = string.Format("WHERE L_UID = {0}", UserID);

                dwError = SocketManager.UDBClient.dbRecordRead("iUserFinger", 2, strQuery,
                    "L_IsWideChar", UDBClient.DefColType.COL_LONG, d_IsWideChar, 4, dwLen,
                    "B_TextFIR", UDBClient.DefColType.COL_LVBINARY, d_Finger, d_Finger.Length, l_Finger);

                dwFingerLen = BitConverter.ToInt32(l_Finger, 0);
                if ((byte)UDBClient.DefRsp.RSP_OK == dwError && dwFingerLen > 0)
                {
                    // 지문
                    textFIR.IsWideChar = BitConverter.ToInt32(d_IsWideChar, 0) == 0 ? false : true;
                    textFIR.TextFIR = Common.GetString(d_Finger, 0, BitConverter.ToInt32(l_Finger, 0));

                    inputFIR.Form = UCBioAPI.Type.INPUT_FIR_FORM.TEXTENCODE;
                    inputFIR.InputFIR.TextFIR = textFIR;

                    UCBioAPI.Type.TEMPLATE_TYPE templateType;
                    if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_UNION400)
                        templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400;
                    else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO500)
                        templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE500;
                    else if (SystemConfig.ServerConfig.FingerPrint.TemplateFormat == (int)UCBioAPI.Type.TEMPLATE_FORMAT.TEMPLATE_FORMAT_ISO600)
                        templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE600;
                    else
                        templateType = UCBioAPI.Type.TEMPLATE_TYPE.SIZE400; // 기본 UNION Type (400)

                    UCBioAPI.Export export = new UCBioAPI.Export(Global.ucBioAPI);
                    uint dwRet = export.FIRToTemplate(inputFIR, out exportData, templateType);


                    // 존재하는 손가락에 +1, 내려갈 손가락에 +1; 도합2가 되면 내려감, 1이면 존재하되 내려가지 않는 손가락
                    byte[] fpDown = new byte[10]; // 손가락별 값([0]:오른엄지, [1]:오른검지..[4]오른소지, [5]왼엄지, [6]:왼검지..[9]:왼소지)
                    int i;
                    for (i = 0; i < exportData.FingerNum; i++)
                    {
                        if (exportData.FingerInfo[i].FingerID > (byte)UCBioAPI.Type.FINGER_ID.UNKNOWN && exportData.FingerInfo[i].FingerID < 11)
                            fpDown[exportData.FingerInfo[i].FingerID - 1] = 1; //Finger ID ==> 1 ~ 10까지 가짐
                        else
                        {
                            fOccurErrorForFingerID = true;
                            log.Error(string.Format("Finger ID Error.!!!!(MakeUserData) {0}", UserID));
                        }
                    }

                    long fpCount = 0, fpIdx;
                    for (i = 0; i < 10; i++)
                    {
                        fpIdx = SystemConfig.ServerConfig.FingerPrint.fingerOrder[i] - '0';
                        if (fpIdx < 0 || fpIdx > 9) break;
                        if (fpDown[fpIdx] == 1)  // 손가락 존재함
                        {
                            fpDown[fpIdx]++;
                            fpCount++;
                            if (fpCount == SystemConfig.ServerConfig.FingerPrint.downFpNum) break;
                        }
                    }

                    for (i = 0; i < exportData.FingerNum; i++)
                    {
                        if (exportData.FingerInfo[i].FingerID - 1 < 0 || fpDown.Length < exportData.FingerInfo[i].FingerID - 1) continue; // 데이터 사이즈 예외처리
                        if (fpDown[exportData.FingerInfo[i].FingerID - 1] < 2) continue; // 다운로드 대상이 아님
                        if (exportData.FingerInfo[i].FingerID < (int)UCBioAPI.Type.FINGER_ID.RIGHT_THUMB || exportData.FingerInfo[i].FingerID > (int)UCBioAPI.Type.FINGER_ID.LEFT_LITTLE) continue; // 1~10 범위 밖의 값은 skip

                        pExtraData[dwExtraLen] = 1; dwExtraLen += 1;
                        sLen = (short)(exportData.FingerInfo[i].Template[0].Data.Length * exportData.SamplesPerFinger);
                        byte[] tempArr = new byte[2];
                        Common.memcpy(tempArr, 0, sLen);
                        Common.memcpy(pExtraData, dwExtraLen, tempArr, 0, 2); dwExtraLen += 2;
                        Common.memcpy(pExtraData, dwExtraLen, exportData.FingerInfo[i].Template[0].Data, 0, exportData.FingerInfo[i].Template[0].Data.Length); dwExtraLen += exportData.FingerInfo[i].Template[0].Data.Length;
                        Common.memcpy(pExtraData, dwExtraLen, exportData.FingerInfo[i].Template[1].Data, 0, exportData.FingerInfo[i].Template[1].Data.Length); dwExtraLen += exportData.FingerInfo[i].Template[1].Data.Length;

                        // 지문정보자료(6)추가하여 보냄(V-Terminal에서만 사용함)
                        pExtraData[dwExtraLen] = 6; dwExtraLen += 1;
                        sLen = (short)(exportData.FingerInfo[i].Template[0].Data.Length * exportData.SamplesPerFinger + 4);
                        tempArr = new byte[2];
                        Common.memcpy(tempArr, 0, sLen);
                        Common.memcpy(pExtraData, dwExtraLen, tempArr, 0, 2); dwExtraLen += 2;
                        pExtraData[dwExtraLen] = (byte)SystemConfig.ServerConfig.FingerPrint.TemplateFormat; dwExtraLen += 1; // 지문 타입
                        pExtraData[dwExtraLen] = exportData.FingerInfo[i].FingerID; dwExtraLen += 1; // 손가락 종류
                        pExtraData[dwExtraLen] = d_DuressFinger[exportData.FingerInfo[i].FingerID - 1]; dwExtraLen += 1; // 협박 지문
                        pExtraData[dwExtraLen] = 0; dwExtraLen += 1; //Dummy
                        Common.memcpy(pExtraData, dwExtraLen, exportData.FingerInfo[i].Template[0].Data, 0, exportData.FingerInfo[i].Template[0].Data.Length); dwExtraLen += exportData.FingerInfo[i].Template[0].Data.Length;
                        Common.memcpy(pExtraData, dwExtraLen, exportData.FingerInfo[i].Template[1].Data, 0, exportData.FingerInfo[i].Template[1].Data.Length); dwExtraLen += exportData.FingerInfo[i].Template[1].Data.Length;

#if _DEBUG
				FILE* fp;
				fp = fopen("d:\\Enroll_1.min", "wb");
				if(fp) 
				{
					fwrite(ExportData.FingerInfo[i].TemplateInfo[0].Data, 1, ExportData.FingerInfo[i].TemplateInfo[0].Length,fp); 
					fclose(fp);
				}
				fp = fopen("d:\\Enroll_2.min", "wb");
				if(fp)
				{
					fwrite(ExportData.FingerInfo[i].TemplateInfo[1].Data, 1, ExportData.FingerInfo[i].TemplateInfo[1].Length,fp);
					fclose(fp);
				}
#endif
                    }

                    //dwRet = UCBioAPI_FreeExportData(&exportData);
                    //free(TextFIR.TextFIR);
                }
            }

            if (pUserInfo.User_Property().card == true || pUserInfo.User_Property().cardid == true || pUserInfo.User_Property().fpcard)
            {
                byte[] d_Card = new byte[SIZE.CARDNUM + 1]; byte[] l_Card = new byte[4];
                //byte[] d_Card = new byte[64 + 1]; byte[] l_Card = new byte[4];

                strQuery = string.Format("WHERE L_UID = {0}", UserID);
                try
                {
                    dwError = SocketManager.UDBClient.dbFetchRead("iUserCard", 1, strQuery,
                    "C_CardNum", UDBClient.DefColType.COL_CHAR, d_Card, d_Card.Length, l_Card);

                    if ((byte)UDBClient.DefRsp.RSP_OK == dwError)
                    {
                        string strPattern = @"^[a-zA-Z0-9]*$";
                        while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            //string strCardNo = Common.GetString(d_Card, 0, BitConverter.ToInt32(l_Card, 0)).Replace("\0", "");
                            string strCardNo = Common.GetString(d_Card, 0, BitConverter.ToInt32(l_Card, 0));
                            //int nIdx = strCardNo.IndexOf("\0");
                            //if (nIdx > 0)
                            //    strCardNo = strCardNo.Remove(nIdx);

//                            bool isMatch = System.Text.RegularExpressions.Regex.IsMatch(strCardNo, strPattern);
//                          카드 데이타는 읽은값 그대로 전송하도록 수정함(by kks)
                            bool isMatch = true;
                            if (isMatch)
                            {
                                pExtraData[dwExtraLen] = 0x02; dwExtraLen += 1;
                                sLen = SIZE.CARDNUM; // Card 길이는 고정 24바이트 사용. 절대 수정 금지. AC6000 버그로 인해 수정됨. 이재우
                                byte[] tempArr = new byte[2];
                                Common.memcpy(tempArr, 0, sLen);
                                Common.memcpy(pExtraData, dwExtraLen, tempArr, 0, 2); dwExtraLen += 2;
                                byte[] tmpCard = Common.GetBytes(strCardNo);
                                Common.memcpy(pExtraData, dwExtraLen, tmpCard, 0, tmpCard.Length > sLen ? sLen : tmpCard.Length); dwExtraLen += sLen;
                            }
                            else
                            {
                                log.Info(string.Format("[SyncTerminalFm] Invalid card value : {0}, User ID :{1}", strCardNo, UserID));
                            }

                            Array.Clear(d_Card, 0, d_Card.Length);
                        }
                    }
                }
                finally
                {
                    SocketManager.UDBClient.dbFetchEnd();
                }
            }

            // 등록 사진 데이타 생성
            byte[] d_picture = new byte[SIZE.PICTURE_BUFF]; byte[] l_picture = new byte[4];

            strQuery = string.Format("WHERE L_UID = {0}", UserID);

            dwError = SocketManager.UDBClient.dbRecordRead("iUserPicture", 1, strQuery,
                "B_Picture", UDBClient.DefColType.COL_LVBINARY, d_picture, d_picture.Length, l_picture);

            if ((byte)UDBClient.DefRsp.RSP_OK == dwError)
            {
                sLen = (short)BitConverter.ToInt32(l_picture, 0);
                if (sLen > 0)
                {
                    pExtraData[dwExtraLen] = 0x03; dwExtraLen += 1;
                    byte[] tempArr = new byte[2];
                    Common.memcpy(tempArr, 0, sLen);
                    Common.memcpy(pExtraData, dwExtraLen, tempArr, 0, 2); dwExtraLen += 2;
                    Common.memcpy(pExtraData, dwExtraLen, d_picture, 0, sLen); dwExtraLen += sLen;
                }
            }

            byte[] d_usermsg = new byte[SIZE.MESSAGE + 1];
            byte[] l_usermsg = new byte[4];
            byte retVal = 0;
            // User Message 생성 ==> by kks
            strQuery = string.Format("WHERE L_ID = {0}", UserID);

            retVal = SocketManager.UDBClient.dbRecordRead("tUser", 1, strQuery,
                    "C_UserMessage", UDBClient.DefColType.COL_VCHAR, d_usermsg, d_usermsg.Length, l_usermsg);


            sLen = (short)BitConverter.ToInt32(l_usermsg, 0);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK && sLen > 0)
            {
                pExtraData[dwExtraLen] = 0x04; dwExtraLen += 1; // UserMessage
                sLen += 1; // Null 포함
                byte[] tempArr = new byte[2];
                Common.memcpy(tempArr, 0, sLen);
                Common.memcpy(pExtraData, dwExtraLen, tempArr, 0, 2); dwExtraLen += 2;
                Common.memcpy(pExtraData, dwExtraLen, d_usermsg, 0, sLen); dwExtraLen += sLen;

            }

            byte[] d_voipused = new byte[4]; byte[] l_voipused = new byte[4];
            byte[] d_dooropen = new byte[4]; byte[] l_dooropen = new byte[4];
            byte[] d_autoanswer = new byte[4]; byte[] l_autoanswer = new byte[4];

            byte[] d_enablemeta1 = new byte[4]; byte[] l_enablemeta1 = new byte[4];
            byte[] d_enablemeta2 = new byte[4]; byte[] l_enablemeta2 = new byte[4];
            byte[] d_ringcount1 = new byte[4]; byte[] l_ringcount1 = new byte[4];
            byte[] d_ringcount2 = new byte[4]; byte[] l_ringcount2 = new byte[4];


            byte[] d_loginid1 = new byte[20 + 1]; byte[] l_loginid1 = new byte[4];
            byte[] d_loginid2 = new byte[20 + 1]; byte[] l_loginid2 = new byte[4];
            byte[] d_sipaddr1 = new byte[36 + 1]; byte[] l_sipaddr1 = new byte[4];
            byte[] d_sipaddr2 = new byte[36 + 1]; byte[] l_sipaddr2 = new byte[4];
            byte[] d_postName = new byte[SIZE.NAME + 1]; byte[] l_post = new byte[4];
            byte[] d_postCode = new byte[SIZE.CODE4 + 1]; byte[] l_code = new byte[4];


            strQuery = string.Format("WHERE a.L_ID = {0} and a.L_ID = b.L_UID and b.C_Post = c.c_code", UserID);

            retVal = SocketManager.UDBClient.dbRecordRead("tUser a, tEmploye b, cPost c", 13, strQuery,
                    "a.L_VOIPUsed", UDBClient.DefColType.COL_LONG, d_voipused, d_voipused.Length, l_voipused,
                    "a.L_DoorOpen", UDBClient.DefColType.COL_LONG, d_dooropen, d_dooropen.Length, l_dooropen,
                    "a.L_AutoAnswer", UDBClient.DefColType.COL_LONG, d_autoanswer, d_autoanswer.Length, l_autoanswer,
                    "a.L_EnableMeta1", UDBClient.DefColType.COL_LONG, d_enablemeta1, d_enablemeta1.Length, l_enablemeta1,
                    "a.L_RingCount1", UDBClient.DefColType.COL_LONG, d_ringcount1, d_ringcount1.Length, l_ringcount1,
                    "a.C_LoginID1", UDBClient.DefColType.COL_VCHAR, d_loginid1, d_loginid1.Length, l_loginid1,
                    "a.C_SipAddr1", UDBClient.DefColType.COL_VCHAR, d_sipaddr1, d_sipaddr1.Length, l_sipaddr1,
                    "a.L_EnableMeta2", UDBClient.DefColType.COL_LONG, d_enablemeta2, d_enablemeta2.Length, l_enablemeta2,
                    "a.L_RingCount2", UDBClient.DefColType.COL_LONG, d_ringcount2, d_ringcount2.Length, l_ringcount2,
                    "a.C_LoginID2", UDBClient.DefColType.COL_VCHAR, d_loginid2, d_loginid2.Length, l_loginid2,
                    "a.C_SipAddr2", UDBClient.DefColType.COL_VCHAR, d_sipaddr2, d_sipaddr2.Length, l_sipaddr2,
                    "c.c_name", UDBClient.DefColType.COL_VCHAR, d_postName, d_postName.Length, l_post,
                    "c.c_code", UDBClient.DefColType.COL_VCHAR, d_postCode, d_postCode.Length, l_code);

            int nVoipUsed = 0;
            int nAutoanswer = 0;
            int nDooropen = 0;

            int nEnablemeta1 = 0;
            int nRingcount1 = 0;
            int nEnablemeta2 = 0;
            int nRingcount2 = 0;

            int nLoginid1 = 0;
            int nLoginid2 = 0;

            int nSipaddr1 = 0;
            int nSipaddr2 = 0;

            int nLen = 0;
            byte[] tmpArr = new byte[2];

            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                log.Error(string.Format("[R:tUser] Fail to get download VoipInfo.!!! UserID:{0}", UserID));
            }
            else
            {
                nVoipUsed = BitConverter.ToInt32(d_voipused, 0);
                nAutoanswer = BitConverter.ToInt32(d_autoanswer, 0);
                nDooropen = BitConverter.ToInt32(d_dooropen, 0);

                nEnablemeta1 = BitConverter.ToInt32(d_enablemeta1, 0);
                nRingcount1 = BitConverter.ToInt32(d_ringcount1, 0);
                nEnablemeta2 = BitConverter.ToInt32(d_enablemeta2, 0);
                nRingcount2 = BitConverter.ToInt32(d_ringcount2, 0);

                nLoginid1 = BitConverter.ToInt32(d_loginid1, 0);
                nLoginid2 = BitConverter.ToInt32(d_loginid2, 0);

                nSipaddr1 = BitConverter.ToInt32(d_sipaddr1, 0);
                nSipaddr2 = BitConverter.ToInt32(d_sipaddr2, 0);

#if true   //#Elevator
                if (nVoipUsed == 1 || Common.GetString(pUserInfo.AccessGroup).Equals(Global.NONE_DEFINED) == false) ////황덕하: 20160405  - 사용할때만 전송하도록 수정함.
#else
                if (nVoipUsed == 1) ////황덕하: 20160405  - 사용할때만 전송하도록 수정함.
#endif
                {
                    VOIPDATA_USER_DATA voipdata_user_data = new VOIPDATA_USER_DATA();
                    voipdata_user_data.header = new VOIPDATA_USER_HEADER_ST();
                    voipdata_user_data.header.version[0] = 0;
                    voipdata_user_data.header.version[1] = 1;

                    voipdata_user_data.user_info = new VOIPDATA_USER_INFO();
                    voipdata_user_data.header.size = (short)Marshal.SizeOf(voipdata_user_data.user_info);
                    voipdata_user_data.user_info.property_permission = 0; //null

                    nLen = Marshal.SizeOf(voipdata_user_data.header) + Marshal.SizeOf(voipdata_user_data.user_info);

                    //permission
                    if (nVoipUsed > 0)
                        voipdata_user_data.user_info.property_permission |= Global.VOIPDATA_PERMISSION_FLAG_ENABLE;
                    if (nAutoanswer > 0)
                        voipdata_user_data.user_info.property_permission |= Global.VOIPDATA_PERMISSION_FLAG_AUTOANSWER;
                    if (nDooropen > 0)
                        voipdata_user_data.user_info.property_permission |= Global.VOIPDATA_PERMISSION_FLAG_DOOROPEN;
                    //Reserved
                    //memset(voipdata_user_data.user_info.property_reserved, 0x00, sizeof(voipdata_user_data.user_info.Property.reserved));
                    Array.Clear(voipdata_user_data.user_info.property_reserved, 0, voipdata_user_data.user_info.property_reserved.Length);
                    //department name
                    //memset(voipdata_user_data.user_info.Property.department, 0x00, SIZE_DEPTNAME);    
                    Array.Clear(voipdata_user_data.user_info.property_department, 0, SIZE.DEPTNAME);
                    Common.memcpy(voipdata_user_data.user_info.property_department, 0, d_postName, 0, SIZE.NAME);

                    Common.memcpy(voipdata_user_data.user_info.property_department_code, 0, d_postCode, 0, SIZE.CODE4);

                    //for(int i = 0; i < 2; i++)
                    //{
                    //meta
                    //memset(voipdata_user_data.user_info.Addr[i].meta, 0, sizeof(voipdata_user_data.user_info.Addr[i].meta));
                    //if(d_enablemeta[i] > 0)
                    //    voipdata_user_data.user_info.Addr[i].meta[0] = 0;
                    //if(d_ringcount[i] > 0)
                    //    voipdata_user_data.user_info.Addr[i].meta[1] = d_ringcount[i];
                    ////login id 1
                    //memset(voipdata_user_data.user_info.Addr[i].logon_id, 0, sizeof(voipdata_user_data.user_info.Addr[i].logon_id));
                    //if(strlen(d_loginid[i]) > 0)
                    //    memcpy(&voipdata_user_data.user_info.Addr[i].logon_id, d_loginid[i], strlen(d_loginid[i]));

                    ////sip addr
                    //memset(voipdata_user_data.user_info.Addr[i].sip_addr, 0, sizeof(voipdata_user_data.user_info.Addr[i].sip_addr));
                    //if(strlen(d_sipaddr[i]) > 0)
                    //    memcpy(&voipdata_user_data.user_info.Addr[i].sip_addr, d_sipaddr[i], strlen(d_sipaddr[i]));
                    //}

                    // 1
                    if (nEnablemeta1 > 0)
                        voipdata_user_data.user_info.addr1_meta[0] = 0;
                    if (nRingcount1 > 0)
                        voipdata_user_data.user_info.addr1_meta[1] = (byte)nRingcount1;
                    //login id 1
                    //memset(voipdata_user_data.user_info.addr_logon_id1, 0, sizeof(voipdata_user_data.user_info.Addr[i].logon_id));
                    if (nLoginid1 > 0)
                        Common.memcpy(voipdata_user_data.user_info.addr1_logon_id, 0, d_loginid1, 0, d_loginid1.Length);

                    //sip addr
                    //memset(voipdata_user_data.user_info.addr_sip_addr1, 0, sizeof(voipdata_user_data.user_info.Addr[i].sip_addr));
                    if (nSipaddr1 > 0)
                        Common.memcpy(voipdata_user_data.user_info.addr1_sip_addr, 0, d_sipaddr1, 0, d_sipaddr1.Length);

                    // 2
                    if (nEnablemeta2 > 0)
                        voipdata_user_data.user_info.addr2_meta[0] = 0;
                    if (nRingcount2 > 0)
                        voipdata_user_data.user_info.addr2_meta[1] = (byte)nRingcount2;
                    //login id 1
                    //memset(voipdata_user_data.user_info.Addr[i].logon_id, 0, sizeof(voipdata_user_data.user_info.Addr[i].logon_id));
                    if (nLoginid2 > 0)
                        Common.memcpy(voipdata_user_data.user_info.addr2_logon_id, 0, d_loginid2, 0, d_loginid2.Length);

                    //sip addr
                    //memset(voipdata_user_data.user_info.Addr[i].sip_addr, 0, sizeof(voipdata_user_data.user_info.Addr[i].sip_addr));
                    if (nSipaddr2 > 0)
                        Common.memcpy(voipdata_user_data.user_info.addr2_sip_addr, 0, d_sipaddr2, 0, d_sipaddr2.Length);

#if true    //#Elevator
                    byte[] l_LiftFloor = new byte[4];
                    string strQ = string.Format("where C_Code = '{0}'", Common.GetString(pUserInfo.AccessGroup));
                    retVal = SocketManager.UDBClient.dbRecordRead("cAccessLiftOption", 1, strQ,
                        "B_LiftFloor", UDBClient.DefColType.COL_LVBINARY, voipdata_user_data.user_info.addr1_meta, voipdata_user_data.user_info.addr1_meta.Length, l_LiftFloor);
                    
#endif




                    pExtraData[dwExtraLen] = 0x07; dwExtraLen += 1;

                    tmpArr = new byte[2];
                    Common.memcpy(tmpArr, 0, nLen);
                    Common.memcpy(pExtraData, dwExtraLen, tmpArr, 0, 2); dwExtraLen += 2;

                    tmpArr = DataManager.StructToByte(voipdata_user_data.header);
                    Common.memcpy(pExtraData, dwExtraLen, tmpArr, 0, Marshal.SizeOf(voipdata_user_data.header)); dwExtraLen += Marshal.SizeOf(voipdata_user_data.header);

                    tmpArr = DataManager.StructToByte(voipdata_user_data.user_info);
                    Common.memcpy(pExtraData, dwExtraLen, tmpArr, 0, Marshal.SizeOf(voipdata_user_data.user_info)); dwExtraLen += Marshal.SizeOf(voipdata_user_data.user_info);
                }
            }

            //MobileKey
            if (pUserInfo.User_PropertyEx().mobilekey == true)
            {
                byte[] d_countrycode = new byte[SIZE.COUNTRYCODE + 1]; byte[] l_countrycode = new byte[4];
                byte[] d_mobilephone = new byte[SIZE.MOBILEPHONE + 1]; byte[] l_mobilephone = new byte[4];
                byte[] d_issuecount = new byte[4]; byte[] l_issuecount = new byte[4];
                byte[] d_uuid = new byte[SIZE.UUID + 1]; byte[] l_uuid = new byte[4];

                string strQ = "";
                strQ = string.Format("On (a.L_ID = b.L_UID) where a.L_ID = {0}", UserID);

                retVal = SocketManager.UDBClient.dbRecordRead("tUser a left outer join iUserMobileKey b", 4, strQ,
                    "b.C_CountryCode", UDBClient.DefColType.COL_VCHAR, d_countrycode, d_countrycode.Length, l_countrycode,
                    "b.L_IssueCount", UDBClient.DefColType.COL_LONG, d_issuecount, d_issuecount.Length, l_issuecount,
                    "b.C_MobilePhone", UDBClient.DefColType.COL_VCHAR, d_mobilephone, d_mobilephone.Length, l_mobilephone,
                    "b.B_UUID", UDBClient.DefColType.COL_LVBINARY, d_uuid, d_uuid.Length, l_uuid);

                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    if (string.IsNullOrEmpty(Common.GetString(d_uuid)) != true)
                    {
                        PK_MKEY_INFO pkMkeyInfo = new PK_MKEY_INFO();

                        Common.memcpy(pkMkeyInfo.phone_info.countrycode, 0, d_countrycode, 0, SIZE.COUNTRYCODE);
                        Common.memcpy(pkMkeyInfo.phone_info.phonenumber, 0, d_mobilephone, 0, SIZE.MOBILEPHONE);
                        pkMkeyInfo.issuecount = (byte)BitConverter.ToInt32(d_issuecount, 0);
                        Common.memcpy(pkMkeyInfo.uuid, 0, d_uuid, 0, SIZE.UUID);

                        pExtraData[dwExtraLen] = 0x0B; dwExtraLen += 1;
                        nLen = Marshal.SizeOf(new PK_MKEY_INFO());
                        Common.memcpy(tmpArr, 0, nLen);
                        Common.memcpy(pExtraData, dwExtraLen, tmpArr, 0, 2); dwExtraLen += 2;

                        //Common.memcpy(pExtraData, dwExtraLen, pkMkeyInfo, 0, SIZE.LEN_UUID); dwExtraLen += SIZE.LEN_UUID;
                        tmpArr = DataManager.StructToByte(pkMkeyInfo);
                        Common.memcpy(pExtraData, dwExtraLen, tmpArr, 0, tmpArr.Length); dwExtraLen += Marshal.SizeOf(pkMkeyInfo);

                    }
                }
                else
                {
                    log.Error("[R:tUser a left outer join iUserMobilekey b] Fail to get download MobileKeyInfo.!!!");
                }
            }

            // 홍채 정보
            if (pUserInfo.User_PropertyEx().iris == true)
            {
                byte[] d_iris = new byte[SIZE.IRIS];
                byte[] l_iris = new byte[4];
                strQuery = string.Format("WHERE L_UID = {0}", UserID);

                dwError = SocketManager.UDBClient.dbRecordRead("iUserIris", 1, strQuery,
                    "B_Iris", UDBClient.DefColType.COL_LVBINARY, d_iris, d_iris.Length, l_iris);

                dwIrisLen = BitConverter.ToInt32(l_iris, 0);
                if ((byte)UDBClient.DefRsp.RSP_OK == dwError && dwIrisLen > 0)// && pUserInfo->AuthTypeEx > 13)
                {
                    int pos = 0;
                    int IrisNumber = 0;
                    int TotalLen = 0;
                    int IrisType = 0;

                    // FACE_DATA 구조체 참고 
                    byte[] tempArr = new byte[4];
                    Common.memcpy(tempArr, 0, d_iris, pos, 4); pos += 4; // total data length
                    TotalLen = BitConverter.ToInt32(tempArr, 0);
                    Common.memcpy(tempArr, 0, d_iris, pos, 4); pos += 4; // Face Type skip
                    IrisType = BitConverter.ToInt32(tempArr, 0);
                    Common.memcpy(tempArr, 0, d_iris, pos, 4); pos += 4;
                    IrisNumber = BitConverter.ToInt32(tempArr, 0);

                    for (int i = 0; i < IrisNumber; i++)
                    {
                        pExtraData[dwExtraLen] = 0x0A;
                        dwExtraLen += 1;
                        int DataLen;

                        tempArr = new byte[4];
                        Common.memcpy(tempArr, 0, d_iris, pos, 4);
                        pos += 4; // total data length
                        DataLen = BitConverter.ToInt32(tempArr, 0);

                        sLen = (short)DataLen;

                        tempArr = new byte[2];
                        IntPtr tmp = (IntPtr)sLen;
                        Marshal.WriteIntPtr(tempArr, 0, tmp);

                        Common.memcpy(pExtraData, dwExtraLen, tempArr, 0, 2);
                        dwExtraLen += 2;
                        pos += 4; // skip reserved area
                        Common.memcpy(pExtraData, dwExtraLen, d_iris, pos, DataLen);
                        dwExtraLen += DataLen;
                        pos += DataLen;
                    }
                }
            }
            return dwExtraLen;
        }

        private int MakeFaceData(int UserID, byte[] pFaceData)
        {
            string strQuery;
            int dwError = 0;
            int dwExtraLen = 0;
            int dwFaceLen = 0;
            short sLen = 0;
            byte[] dwLen = new byte[4];

            byte[] d_Face = new byte[SIZE.FACE + 1]; byte[] l_Face = new byte[4];

            // 얼굴 데이터 가져오기
            strQuery = string.Format("WHERE L_UID = {0}", UserID);

            dwError = SocketManager.UDBClient.dbRecordRead("iUserFace", 1, strQuery,
                "B_Face", UDBClient.DefColType.COL_LVBINARY, d_Face, d_Face.Length, l_Face);


            dwFaceLen = BitConverter.ToInt32(l_Face, 0);
            if ((byte)UDBClient.DefRsp.RSP_OK == dwError && dwFaceLen > 0 /*&& pUserInfo.AuthTypeEx > 13*/)
            {
                int pos = 0;
                int FaceNumber = 0;
                int TotalLen = 0;
                int FaceType = 0;

                // FACE_DATA 구조체 참고 
                byte[] tempArr = new byte[4];
                Common.memcpy(tempArr, 0, d_Face, pos, 4); pos += 4; // total data length
                TotalLen = BitConverter.ToInt32(tempArr, 0);
                Common.memcpy(tempArr, 0, d_Face, pos, 4); pos += 4; // Face Type skip
                FaceType = BitConverter.ToInt32(tempArr, 0);
                Common.memcpy(tempArr, 0, d_Face, pos, 4); pos += 4;
                FaceNumber = BitConverter.ToInt32(tempArr, 0);

                for (int i = 0; i < FaceNumber; i++)
                {
                    pFaceData[dwExtraLen] = 0x08;
                    dwExtraLen += 1;
                    int DataLen;

                    tempArr = new byte[4];
                    Common.memcpy(tempArr, 0, d_Face, pos, 4);
                    pos += 4; // total data length
                    DataLen = BitConverter.ToInt32(tempArr, 0);

                    sLen = (short)DataLen;

                    tempArr = new byte[2];
                    IntPtr tmp = (IntPtr)sLen;
                    Marshal.WriteIntPtr(tempArr, 0, tmp);

                    Common.memcpy(pFaceData, dwExtraLen, tempArr, 0, 2);
                    dwExtraLen += 2;
                    pos += 4; // skip reserved area
                    Common.memcpy(pFaceData, dwExtraLen, d_Face, pos, DataLen);
                    dwExtraLen += DataLen;
                    pos += DataLen;
                }
            }

            return dwExtraLen;

        }

        private int CheckValidUser(int UserID, string pAccessGroup, int TerminalID)
        {
            if (Common.GetCode(pAccessGroup) == Global.NONE_DEFINED) return 1;

            int bResult = 0;
            byte retVal = 0;
            string strQuery;
            byte[] d_tid = new byte[4];
            byte[] l_tid = new byte[4];
            // 단말기 Admin 체크
            strQuery = string.Format("where L_UID = {0} and L_TID = {1}", UserID, TerminalID);

            retVal = SocketManager.UDBClient.dbRecordRead("iTerminalAdmin", 1, strQuery,
                "L_TID", UDBClient.DefColType.COL_LONG, d_tid, 4, l_tid);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                return 1;
            }
            
            //System.Threading.Thread.Sleep(10);
            // Access Group 단말기 체크
            strQuery = string.Format("where a.C_Code = '{0}' and a.L_Type = 1 and a.C_AccessCode = b.C_Code and b.L_TID = {1}", Common.GetCode(pAccessGroup), TerminalID);
            retVal = SocketManager.UDBClient.dbRecordRead("iAccessGroup a, iAccessArea b", 1, strQuery,
                "b.L_TID", UDBClient.DefColType.COL_LONG, d_tid, 4, l_tid);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                return 1;
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                bResult = -1;  //2019.06.17
            }

            //strQuery = string.Format("where a.C_Code = '{0}' and a.L_Type = 1 and a.C_AccessCode = b.C_Code", Common.GetCode(pAccessGroup));
            //try
            //{
            //    retVal = SocketManager.UDBClient.dbFetchRead("iAccessGroup a, iAccessArea b", 1, strQuery,
            //            "b.L_TID", UDBClient.DefColType.COL_LONG, d_tid, 4, l_tid);

            //    if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            //    {
            //        bResult = -1;  //2019.06.17
            //    }

            //    while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //    {
            //        retVal = SocketManager.UDBClient.dbFetchGet();
                    
            //        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //        {
            //            strTerminal = string.Format("{0},{1},{2}", TerminalID, BitConverter.ToInt32(d_tid, 0), Common.GetCode(pAccessGroup));
            //            log.Debug(strTerminal);
            //            if (TerminalID == BitConverter.ToInt32(d_tid, 0))
            //            {
            //                bResult = 1;
            //                break;
            //            }
            //        }
            //    }
            //}
            //finally
            //{ retVal = SocketManager.UDBClient.dbFetchEnd(); }

            return bResult;
        }

        #endregion


        /// <summary>
        /// 리스트에서 다음 체크된 단말기 인덱스
        /// </summary>
        /// <param name="nindex"></param>
        /// <returns></returns>
        private int GetNextCheckedTerminalItem(int nindex)
        {
            if (lsvTerminal.Items.Count < nindex) return -1;

            for (int i = nindex; i < lsvTerminal.Items.Count; i++)
            {
                if (lsvTerminal.Items[i].Checked)
                    return i;
            }
            return -1;
        }

        /// <summary>
        /// 리스트에서 다음 체크된 사용자 인덱스
        /// </summary>
        /// <param name="nindex"></param>
        /// <returns></returns>
        //private int GetNextCheckedUserItem(int nindex)
        //{
        //    if (m_ListViewItem.Count < nindex) return -1;

        //    for (int i = nindex; i < lsvTerminal.Items.Count; i++)
        //    {
        //        if (m_ListViewItem[i].Checked)
        //        {
        //            return Convert.ToInt32(m_ListViewItem[i].SubItems[1].Text);
        //            //return i;
        //        }
        //    }
        //    return -1;
        //}

        private void SendHolidaysData()
        {
            int nCount = 0;

            //string sCode = "";
            //byte[] d_code = new byte[SIZE.CODE4 + 1];
            //byte[] l_code = new byte[4];

            byte[] arrHoliday = new byte[0];
            //int idx = 0;

            //byte retVal = SocketManager.UDBClient.dbFetchRead("cHoliday", 1, "",
            //    "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code);
            //if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            //{
            //    while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
            //    {
            //        sCode = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
            //        if (sCode.Equals(Global.NONE_DEFINED))
            //            continue;

            //        if (arrHoliday.Length == 0)
            //        {
            //            int nSize = Marshal.SizeOf(new HOLIDAYS());
            //            arrHoliday = new by   te[nSize * (nCount + 1)];
            //        }
            //        else
            //        {
            //            Array.Resize<byte>(ref arrHoliday, Marshal.SizeOf(new HOLIDAYS()) * (nCount + 1));
            //        }

            //        Buffer.BlockCopy(arrHoliday, Marshal.SizeOf(new HOLIDAYS()) * nCount, d_code, 0, SIZE.CODE4);
            //        nCount++;
            //    }
            //}
            //SocketManager.UDBClient.dbFetchEnd();

            DBFunction dbFunc = new DBFunction();
            SystemConfig.HolidayInfo = dbFunc.GetCodeNameList(DBTable.cHoliday);

            foreach (CodeName cn in SystemConfig.HolidayInfo.GetCodeNames())
            {
                if (cn.Code.Equals(Global.NONE_DEFINED))
                    continue;

                if (arrHoliday.Length == 0)
                {
                    int nSize = Marshal.SizeOf(new HOLIDAYS());
                    arrHoliday = new byte[nSize * (nCount + 1)];
                }
                else
                {
                    Array.Resize<byte>(ref arrHoliday, Marshal.SizeOf(new HOLIDAYS()) * (nCount + 1));
                }
                byte[] tmpBuff = Common.GetBytes(cn.Code);
                //Buffer.BlockCopy(arrHoliday, Marshal.SizeOf(new HOLIDAYS()) * nCount, tmpBuff, 0, SIZE.CODE4);
                Common.memcpy(arrHoliday, Marshal.SizeOf(new HOLIDAYS()) * nCount, tmpBuff, 0, SIZE.CODE4);
                nCount++;
            }

            string strQ;
            byte[] d_holiday = new byte[SIZE.CODE4 + 1];
            byte[] l_holiday = new byte[4];
            byte[] d_code = new byte[SIZE.CODE4];
            string strCode;
            for (int i = 0; i < nCount; i++)
            {
                //Buffer.BlockCopy(d_code, 0, arrHoliday, Marshal.SizeOf(new HOLIDAYS()) * i, SIZE.CODE4);
                Common.memcpy(d_code, 0, arrHoliday, Marshal.SizeOf(new HOLIDAYS()) * i, SIZE.CODE4);
                strCode = Common.GetString(d_code, 0, SIZE.CODE4);
                strQ = string.Format("where C_Code = '{0}'", strCode);

                try
                {
                    byte retVal = SocketManager.UDBClient.dbFetchRead("iHoliday", 1, strQ,
                      "C_Holiday", UDBClient.DefColType.COL_CHAR, d_holiday, d_holiday.Length, l_holiday);

                    if (retVal == (int)UDBClient.DefRsp.RSP_OK)
                    {
                        int j = 0;
                        while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            ConvertHoliday(d_holiday, ref arrHoliday, (i * Marshal.SizeOf(new HOLIDAYS())) + (j * 2 + 4));
                            j++;
                        }
                    }
                }
                finally
                { SocketManager.UDBClient.dbFetchEnd(); }
            }

            //
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.SEND_ACCESSINFO;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = m_TerminalID;
            ph.Param2 = nCount;
            ph.Param3[0] = 0x01;    //set
            ph.Param3[1] = 0x01;    //Holiday
            ph.ExtraDataLen = (ushort)(Marshal.SizeOf(new HOLIDAYS()) * nCount);
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            ph.ExtraCheckSum += DataManager.GetExtraCheckSum(arrHoliday, ph.ExtraDataLen);
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), arrHoliday, ph.ExtraDataLen, false);

            this.SafeInvoke(l => lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = Global.strProcessing);
            lsvTerminal.EndUpdate();
            lsvTerminal.Items[m_TerminalCheckedIndex != 0 ? m_TerminalCheckedIndex - 1 : 0].EnsureVisible();

            timer_sync.Start();
        }

        private void ConvertHoliday(byte[] d_holiday, ref byte[] arrHoliday, int startIdx)
        {
            string strHoliday = Common.GetString(d_holiday, 0, SIZE.CODE4);
            short sHoliday = Convert.ToInt16(strHoliday);

            byte[] temp = new byte[SIZE.CODE4 + 1];
            Common.memcpy(temp, 0, sHoliday);
            Common.memcpy(arrHoliday, startIdx, temp, 0, SIZE.CODE2);

            //hol = Convert.ToInt32(BitConverter.ToInt32(temp, 0));
            //byte[] intBytes = BitConverter.GetBytes(hol);
            //Array.Reverse(intBytes);
            //Common.memcpy(intBytes, 0, arrHoliday, startIdx, 2);
        }

        private void GetUserPropertyFromAuthTypeEx(PK_USER_INFO pUserInfo)
        {
            /*
            // New 인증 타입 정의(AC7000)
            #define AUTHTYPE_14_FA					"FA"
            #define AUTHTYPE_15_FA_OR_PW			"FA or PW"
            #define AUTHTYPE_16_CD_OR_FA			"Card or FA"
            #define AUTHTYPE_17_FP_OR_FA			"FP or FA"
            #define AUTHTYPE_18_CD_OR_FP_OR_FA		"Card or FP or FA"
            #define AUTHTYPE_19_CD_AND_FA			"Card & FA"
            #define AUTHTYPE_20_ID_FA_OR_CD_FA		"(ID or Card) and FA"
            #define AUTHTYPE_21_FP_AND_FA			"FP & FA"
            #define AUTHTYPE_22_FA_AND_PW			"FA & PW"
            #define AUTHTYPE_23_CD_AND_FP_AND_FA	"Card & FP & FA"
            #define AUTHTYPE_24_CD_AND_FA_AND_PW	"Card & FA & PW"
            #define AUTHTYPE_25_FP_AND_FA_AND_PW	"FP & FA & PW"
            #define AUTHTYPE_26_CD_AND_FP_AND_FA_PW	"Card & FP & FA & PW"
            */
            if (pUserInfo.AuthTypeEx > 0)
            {
                USER_PROPERTY usrProperty = pUserInfo.User_Property();

                usrProperty.operation = false;
                usrProperty.card = false;
                usrProperty.finger = false;
                usrProperty.password = false;

                switch (pUserInfo.AuthTypeEx)
                {
                    case 15: // AUTHTYPE_15_FA_OR_PW
                        usrProperty.password = true;
                        break;
                    case 16: // AUTHTYPE_16_CD_OR_FA 
                        usrProperty.card = true;
                        break;
                    case 17: // AUTHTYPE_17_FP_OR_FA
                        usrProperty.finger = true;
                        break;
                    case 18: // AUTHTYPE_18_CD_OR_FP_OR_FA
                        usrProperty.card = true;
                        usrProperty.finger = true;
                        break;
                    case 19: // AUTHTYPE_19_CD_AND_FA
                        usrProperty.card = true;
                        usrProperty.operation = true;
                        break;
                    case 20: // AUTHTYPE_20_ID_FA_OR_CD_FA
                        usrProperty.card = true;
                        break;
                    case 21: // AUTHTYPE_21_FP_AND_FA
                        usrProperty.finger = true;
                        usrProperty.operation = true;
                        break;
                    case 22: // AUTHTYPE_22_FA_AND_PW
                        usrProperty.password = true;
                        usrProperty.operation = true;
                        break;
                    case 23: // AUTHTYPE_23_CD_AND_FP_AND_FA
                        usrProperty.operation = true;
                        usrProperty.card = true;
                        usrProperty.finger = true;
                        break;
                    case 24: // AUTHTYPE_24_CD_AND_FA_AND_PW
                        usrProperty.operation = true;
                        usrProperty.card = true;
                        usrProperty.password = true;
                        break;
                    case 25: // AUTHTYPE_25_FP_AND_FA_AND_PW
                        usrProperty.operation = true;
                        usrProperty.finger = true;
                        usrProperty.password = true;
                        break;
                    case 26: // AUTHTYPE_26_CD_AND_FP_AND_FA_PW
                        usrProperty.operation = true;
                        usrProperty.card = true;
                        usrProperty.finger = true;
                        usrProperty.password = true;
                        break;
                }
                //pUserInfo->AuthTypeEx = 0;

                pUserInfo.User_Property(usrProperty);
            }

        }

        private void SendTimezoneData()
        {
            //m_TerminalID = 0;
            //int nCheckCount = 0;

            //m_TerminalCheckedIndex = -1;
            //int nCount = lsvTerminal.Items.Count;
            //for (int i = 0; i < nCount; i++)
            //{
            //    if (lsvTerminal.Items[i].Checked)
            //    {
            //        if (m_TerminalCheckedIndex < 0)
            //        {
            //            m_TerminalCheckedIndex = i;
            //        }
            //        if (m_TerminalID == 0)
            //        {
            //            m_TerminalID = Convert.ToInt32(lsvTerminal.Items[i].SubItems[1].Text);
            //        }
            //        nCheckCount++;
            //    }
            //}

            //if (nCheckCount == 0)
            //{
            //    return;
            //}

            int nCount = 0;
            m_TerminalCheckedIndex = GetNextCheckedTerminalItem(m_TerminalCheckedIndex + 1); // From First
            if (m_TerminalCheckedIndex == -1)
            {
                btnProcess.Enabled = true;
                return;
            }
            m_TerminalID = Convert.ToInt32(lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[1].Text);

            byte[] d_code = new byte[SIZE.CODE4 + 1];
            byte[] l_code = new byte[4];

            byte[] d_authvalue = new byte[4];
            byte[] l_authvalue = new byte[4];

            byte[] d_remark = new byte[SIZE.REMARK + 1];
            byte[] l_remark = new byte[4];

            string sCode = "";
            byte retVal;
            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead("cTimezone", 3, "",
                "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                "L_AuthValue", UDBClient.DefColType.COL_LONG, d_authvalue, d_authvalue.Length, l_authvalue,
                "C_Remark", UDBClient.DefColType.COL_VCHAR, d_remark, d_remark.Length, l_remark);

                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        sCode = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                        if (sCode.Equals(Global.NONE_DEFINED))
                            continue;

                        TimeZoneST tzst = new TimeZoneST();
                        tzst.TimezoneCode = sCode.ToCharArray();

                        AUTH_PROPERTY auth_property = new AUTH_PROPERTY();
                        tzst.AuthValue = (byte)BitConverter.ToInt32(d_authvalue, 0);
                        auth_property.SetByte((byte)BitConverter.ToInt32(d_authvalue, 0));
                        if (auth_property.face == true && auth_property.mobilekey == false && auth_property.fpcard == false)
                        {
                            //기존 인증수단의 설정번호를 셋팅함.
                            int nAuthValue = Convert.ToInt32(BitConverter.ToInt32(d_authvalue, 0));
                            tzst.AuthTypeEx = ConvertAuthValueToAuthTypeEx(nAuthValue);
                        }


                        //USER_PROPERTY UserProperty = new USER_PROPERTY();
                        //int nAuthType = BitConverter.ToInt32(d_authtype, 0);
                        //ConvertAuthTypeValueToProperty(nAuthType - 1, ref UserProperty);
                        //tzst.AuthFlag = ConvertAuthTypePropertyToValue(UserProperty);
                        //if (nAuthType - 1 > 12)
                        //{
                        //    tzst.AuthTypeEx = (byte)nAuthType;
                        //}



                        string strCheckArray = "";
                        string strCheck = "";
                        ADAPT_FLAG af = new ADAPT_FLAG();
                        for (int i = 0; i < 12; i++)
                        {
                            strCheckArray = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));

                            if (strCheckArray.Length > 0)
                            {
                                //   strCheck = strCheckArray.Substring(i * 2, 2);
                                strCheck = strCheckArray.Substring(i * 3, 3);
                                if (Convert.ToInt32(strCheck) > 0)
                                {
                                    switch (i)
                                    {
                                        case 0: af.zone1 = 1; break;
                                        case 1: af.zone2 = 1; break;
                                        case 2: af.zone3 = 1; break;
                                        case 3: af.zone4 = 1; break;
                                        case 4: af.zone5 = 1; break;
                                        case 5: af.zone6 = 1; break;
                                        case 6: af.zone7 = 1; break;
                                        case 7: af.zone8 = 1; break;
                                        case 8: af.zone9 = 1; break;
                                        case 9: af.zone10 = 1; break;
                                        case 10: af.zone11 = 1; break;
                                        case 11: af.zone12 = 1; break;
                                    }
                                }
                            }
                        }
                        tzst.SetAdaptFlage(af);

                        if (m_pTimeZone.Length == 0)
                        {
                            int nSize = Marshal.SizeOf(new TimeZoneST());
                            m_pTimeZone = new byte[nSize * (nCount + 1)];
                        }
                        else
                        {
                            Array.Resize<byte>(ref m_pTimeZone, Marshal.SizeOf(new TimeZoneST()) * (nCount + 1));
                        }
                        byte[] dst = DataManager.StructToByte(tzst);
                        Common.memcpy(m_pTimeZone, Marshal.SizeOf(new TimeZoneST()) * nCount, dst, 0, Marshal.SizeOf(new TimeZoneST()));
                        nCount++;
                    }
                }
            }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }

            string strQ = "";
            byte[] byCode = new byte[5];
            byte[] d_Timezone = new byte[9];
            byte[] l_Timezone = new byte[4];
            int j = 0;
            for (int i = 0; i < nCount; i++)
            {
                Common.memcpy(byCode, 0, m_pTimeZone, Marshal.SizeOf(new TimeZoneST()) * i, SIZE.CODE4);
                strQ = string.Format("where C_Code = '{0}'", Common.GetString(byCode, 0, SIZE.CODE4));
                try
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("iTimezone", 1, strQ,
                    "C_Timezone", UDBClient.DefColType.COL_CHAR, d_Timezone, d_Timezone.Length, l_Timezone);

                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        j = 0;
                        while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            //string strTime = Common.GetString(d_Timezone, 0, BitConverter.ToInt32(l_Timezone, 0));
                            //int nTime = BitConverter.ToInt32(d_Timezone, 0);
                            ConvertTimeInfo(d_Timezone, ref m_pTimeZone, (i * Marshal.SizeOf(new TimeZoneST())) + (j * 4 + 4));
                            j++;
                        }
                        TimeZoneST tzst = new TimeZoneST();
                        byte[] tempArr = DataManager.StructToByte(tzst);
                        Common.memcpy(tempArr, 0, m_pTimeZone, i * Marshal.SizeOf(new TimeZoneST()), Marshal.SizeOf(new TimeZoneST()));
                    }
                }
                finally
                { SocketManager.UDBClient.dbFetchEnd(); }
            }

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.SEND_ACCESSINFO;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = m_TerminalID;
            ph.Param2 = nCount;
            ph.Param3[0] = 0x01;    //set
            ph.Param3[1] = 0x00;    //TimeZone
            ph.ExtraDataLen = (ushort)(Marshal.SizeOf(new TimeZoneST()) * nCount);
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = DataManager.GetExtraCheckSum(m_pTimeZone, ph.ExtraDataLen);
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), m_pTimeZone, false);

            lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = Global.strProcessing;
            lsvTerminal.EndUpdate();
            lsvTerminal.Items[m_TerminalCheckedIndex != 0 ? m_TerminalCheckedIndex - 1 : 0].EnsureVisible();

            timer_sync.Start();
        }

        private void ConvertAuthTypeValueToProperty(int AuthType, ref USER_PROPERTY Property)
        {
            switch (AuthType)
            {
                case 0:
                    Property.finger = true;
                    break;
                case 1:
                    Property.fpcard = true;
                    break;
                case 2:
                    Property.password = true;
                    break;
                case 3:
                    Property.card = true;
                    break;
                case 4:
                    Property.card = true;
                    Property.finger = true;
                    break;
                case 5:
                    Property.operation = true;
                    Property.card = true;
                    Property.finger = true;
                    break;
                case 6:
                    Property.card = true;
                    Property.password = true;
                    break;
                case 7:
                    Property.operation = true;
                    Property.card = true;
                    Property.password = true;
                    break;
                case 8:
                    Property.cardid = true;
                    Property.finger = true;
                    break;
                case 9:
                    Property.cardid = true;
                    Property.password = true;
                    break;
                case 10:
                    Property.operation = true;
                    Property.finger = true;
                    Property.password = true;
                    break;
                case 11:
                    Property.finger = true;
                    Property.password = true;
                    break;
                case 12:
                    Property.operation = true;
                    Property.card = true;
                    Property.finger = true;
                    Property.password = true;
                    break;
                /********************* New AuthType *************************/
                case 13:    //FA
                    break;
                case 14:
                    Property.password = true;
                    break;
                case 15:
                    Property.card = true;
                    break;
                case 16:
                    Property.finger = true;
                    break;
                case 17:
                    Property.card = true;
                    Property.finger = true;
                    break;
                case 18:    //Card and FA
                    Property.card = true;
                    break;
                case 19:    //(ID or Card) and FA
                    Property.card = true;
                    break;
                case 20:    //FP & FA
                    Property.finger = true;
                    break;
                case 21:    //FA & PW
                    Property.password = true;
                    break;
                case 22:    //Card & FP & FA
                    Property.operation = true;
                    Property.card = true;
                    Property.finger = true;
                    break;
                case 23:    //Card & FA & PW
                    Property.operation = true;
                    Property.card = true;
                    Property.password = true;
                    break;
                case 24:    //FP & FA & PW
                    Property.operation = true;
                    Property.finger = true;
                    Property.password = true;
                    break;
                case 25:    //Card & FP & FA & PW
                    Property.operation = true;
                    Property.card = true;
                    Property.finger = true;
                    Property.password = true;
                    break;
            }
        }

        private byte ConvertAuthTypePropertyToValue(USER_PROPERTY Property)
        {
            byte AuthType = 0;

            AuthType |= (byte)((Property.admin ? 1 : 0) << 7);
            AuthType |= (byte)((Property.identify ? 1 : 0) << 6);
            AuthType |= (byte)((Property.operation ? 1 : 0) << 5);
            AuthType |= (byte)((Property.cardid ? 1 : 0) << 4);
            AuthType |= (byte)((Property.card ? 1 : 0) << 3);
            AuthType |= (byte)((Property.password ? 1 : 0) << 2);
            AuthType |= (byte)((Property.fpcard ? 1 : 0) << 1);
            AuthType |= (byte)((Property.finger ? 1 : 0) << 0);

            return AuthType;
        }

        private byte ConvertAuthValueToAuthTypeEx(int nAuthValue)
        {
            byte nAuthType = 0;

            switch (nAuthValue)
            {
                case 1:		//FP
                    nAuthType = 1;
                    break;
                case 2:		//FP-Card
                    nAuthType = 2;
                    break;
                case 4:		//PW
                    nAuthType = 3;
                    break;
                case 8:		//Card
                    nAuthType = 4;
                    break;
                case 9:		//Card or FP
                    nAuthType = 5;
                    break;
                case 41:	//Card & FP , (ID or Card) & FP
                    nAuthType = 6;
                    break;
                case 12:	//Card or PW
                    nAuthType = 7;
                    break;
                case 44:	//Card & PW , (ID or Card) & PW
                    nAuthType = 8;
                    break;
                case 37:	//FP & PW
                    nAuthType = 11;
                    break;
                case 5:		//FP or PW
                    nAuthType = 12;
                    break;
                case 45:	//Card & PW & FP
                    nAuthType = 13;
                    break;
                case 64:	//FA
                    nAuthType = 14;
                    break;
                case 68:	//FA or PW
                    nAuthType = 15;
                    break;
                case 72:	//Card or FA
                    nAuthType = 16;
                    break;
                case 65:	//FP or FA
                    nAuthType = 17;
                    break;
                case 73:	//Card or FP or FA
                    nAuthType = 18;
                    break;
                case 104:	//Card & FA , (ID or Card) & FA
                    nAuthType = 19;
                    break;
                case 97:	//FP & FA
                    nAuthType = 21;
                    break;
                case 100:	//FA & PW
                    nAuthType = 22;
                    break;
                case 105:	//Card & FP & FA
                    nAuthType = 23;
                    break;
                case 108:	//Card & FA & PW
                    nAuthType = 24;
                    break;
                case 101:	//FP & FA & PW
                    nAuthType = 25;
                    break;
                case 109:	//Card & FP & FA & PW
                    nAuthType = 26;
                    break;
            }

            return nAuthType;
        }

        private void ConvertTimeInfo(byte[] time, ref byte[] target, int startIdx)
        {
            byte[] tmpArr = new byte[5];
            short sStart, sEnd;
            string strTemp;

            Common.memcpy(tmpArr, 0, time, 0, 4); tmpArr[4] = 0;
            strTemp = Common.GetString(tmpArr, 0, SIZE.CODE4);
            sStart = Convert.ToInt16(strTemp);
            Common.memcpy(tmpArr, 0, time, 4, 4); tmpArr[4] = 0;
            strTemp = Common.GetString(tmpArr, 0, SIZE.CODE4);
            sEnd = Convert.ToInt16(strTemp);

            Common.memcpy(tmpArr, 0, sStart);
            Common.memcpy(tmpArr, 2, sEnd);

            Common.memcpy(target, startIdx, tmpArr, 0, SIZE.CODE4);
        }

        private void SendAccessTimeData()
        {
            byte[] d_code = new byte[SIZE.CODE4 + 1];
            byte[] l_code = new byte[4];

            byte[] d_holidayGroup = new byte[SIZE.CODE4 + 1];
            byte[] l_holidayGroup = new byte[4];

            byte[] d_sunday = new byte[SIZE.CODE4 + 1];
            byte[] l_sunday = new byte[4];

            byte[] d_monday = new byte[SIZE.CODE4 + 1];
            byte[] l_monday = new byte[4];

            byte[] d_tuesday = new byte[SIZE.CODE4 + 1];
            byte[] l_tuesday = new byte[4];

            byte[] d_wedday = new byte[SIZE.CODE4 + 1];
            byte[] l_wedday = new byte[4];

            byte[] d_thursday = new byte[SIZE.CODE4 + 1];
            byte[] l_thursday = new byte[4];

            byte[] d_friday = new byte[SIZE.CODE4 + 1];
            byte[] l_friday = new byte[4];

            byte[] d_satday = new byte[SIZE.CODE4 + 1];
            byte[] l_satday = new byte[4];

            byte[] d_holiday = new byte[SIZE.CODE4 + 1];
            byte[] l_holiday = new byte[4];

            string strCode = "";
            int nCount = 0;

            byte[] pAccessTime = new byte[0];

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("cAccessTime", 10, "",
                "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                "C_Holiday", UDBClient.DefColType.COL_CHAR, d_holidayGroup, d_holidayGroup.Length, l_holidayGroup,
                "C_Sun", UDBClient.DefColType.COL_CHAR, d_sunday, d_sunday.Length, l_sunday,
                "C_Mon", UDBClient.DefColType.COL_CHAR, d_monday, d_monday.Length, l_monday,
                "C_The", UDBClient.DefColType.COL_CHAR, d_tuesday, d_tuesday.Length, l_tuesday,
                "C_Wed", UDBClient.DefColType.COL_CHAR, d_wedday, d_wedday.Length, l_wedday,
                "C_Thu", UDBClient.DefColType.COL_CHAR, d_thursday, d_thursday.Length, l_thursday,
                "C_Fri", UDBClient.DefColType.COL_CHAR, d_friday, d_friday.Length, l_friday,
                "C_Sat", UDBClient.DefColType.COL_CHAR, d_satday, d_satday.Length, l_satday,
                "C_Hol", UDBClient.DefColType.COL_CHAR, d_holiday, d_holiday.Length, l_holiday);

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strCode = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                        if (strCode.Equals(Global.NONE_DEFINED) == true)
                        {
                            continue;
                        }

                        if (pAccessTime.Length == 0)
                        {
                            int nSize = Marshal.SizeOf(new ACCESSCTRL_TIME()) * (nCount + 1);
                            pAccessTime = new byte[nSize];
                        }
                        else
                        {
                            Array.Resize<byte>(ref pAccessTime, Marshal.SizeOf(new ACCESSCTRL_TIME()) * (nCount + 1));
                        }

                        Common.memcpy(pAccessTime, Marshal.SizeOf(new ACCESSCTRL_TIME()) * nCount, d_code, 0, SIZE.CODE4);
                        Common.memcpy(pAccessTime, Marshal.SizeOf(new ACCESSCTRL_TIME()) * nCount + 4, d_sunday, 0, SIZE.CODE4);
                        Common.memcpy(pAccessTime, Marshal.SizeOf(new ACCESSCTRL_TIME()) * nCount + 8, d_monday, 0, SIZE.CODE4);
                        Common.memcpy(pAccessTime, Marshal.SizeOf(new ACCESSCTRL_TIME()) * nCount + 12, d_tuesday, 0, SIZE.CODE4);
                        Common.memcpy(pAccessTime, Marshal.SizeOf(new ACCESSCTRL_TIME()) * nCount + 16, d_wedday, 0, SIZE.CODE4);
                        Common.memcpy(pAccessTime, Marshal.SizeOf(new ACCESSCTRL_TIME()) * nCount + 20, d_thursday, 0, SIZE.CODE4);
                        Common.memcpy(pAccessTime, Marshal.SizeOf(new ACCESSCTRL_TIME()) * nCount + 24, d_friday, 0, SIZE.CODE4);
                        Common.memcpy(pAccessTime, Marshal.SizeOf(new ACCESSCTRL_TIME()) * nCount + 28, d_satday, 0, SIZE.CODE4);
                        Common.memcpy(pAccessTime, Marshal.SizeOf(new ACCESSCTRL_TIME()) * nCount + 32, d_holiday, 0, SIZE.CODE4);
                        Common.memcpy(pAccessTime, Marshal.SizeOf(new ACCESSCTRL_TIME()) * nCount + 36, d_holidayGroup, 0, SIZE.CODE4);

                        nCount++;
                    }
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.SEND_ACCESSINFO;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = m_TerminalID;
            ph.Param2 = nCount;
            ph.Param3[0] = 0x01;    //set
            ph.Param3[1] = 0x02;    //AccessTime
            ph.ExtraDataLen = (ushort)(Marshal.SizeOf(new ACCESSCTRL_TIME()) * nCount);
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            ph.ExtraCheckSum += DataManager.GetExtraCheckSum(pAccessTime, ph.ExtraDataLen);
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), pAccessTime, ph.ExtraDataLen, false);

            lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = Global.strProcessing;
            lsvTerminal.EndUpdate();
            lsvTerminal.Items[m_TerminalCheckedIndex != 0 ? m_TerminalCheckedIndex - 1 : 0].EnsureVisible();
            timer_sync.Start();
        }

        private void SendAccessGroupData()
        {
            int nCount = 0;

            byte[] d_code = new byte[SIZE.CODE4 + 1];
            byte[] l_code = new byte[4];

            byte[] pAccessGroup = new byte[0];

            string strCode = "";
            byte retVal;
            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead("cAccessGroup", 1, "",
                "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code);
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strCode = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                        if (strCode.Equals(Global.NONE_DEFINED) == true)
                        {
                            continue;
                        }

                        //if (pAccessGroup.Length == 0)
                        //{
                        //    int nSize = Marshal.SizeOf(new ACCESS_GROUP_C()) * (nCount + 1);
                        //    pAccessGroup = new byte[nSize];
                        //}
                        //else
                        //{
                        Array.Resize<byte>(ref pAccessGroup, Marshal.SizeOf(new ACCESS_GROUP_C()) * (nCount + 1));
                        //}                    

                        Common.memcpy(pAccessGroup, Marshal.SizeOf(new ACCESS_GROUP_C()) * nCount, d_code, 0, SIZE.CODE4);
                        nCount++;
                    }
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            //단말기 버전확인
            if(lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.VERSION].Text.Contains("AC7000") == false &&
                lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.VERSION].Text.Contains("AC6000") == false &&
                 lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.VERSION].Text.Contains("Ubio-X") == false)
            {
                if(nCount > 123) nCount = 123;
            }

            byte[] d_areacode = new byte[SIZE.CODE4 + 1];
            byte[] l_areacode = new byte[4];
            byte[] d_accesstime1 = new byte[SIZE.CODE4 + 1];
            byte[] l_accesstime1 = new byte[4];
            byte[] d_accesstime2 = new byte[SIZE.CODE4 + 1];
            byte[] l_accesstime2 = new byte[4];
            byte[] d_accesstime3 = new byte[SIZE.CODE4 + 1];
            byte[] l_accesstime3 = new byte[4];
            byte[] d_accesstime4 = new byte[SIZE.CODE4 + 1];
            byte[] l_accesstime4 = new byte[4];
            string strQ;


            for (int i = 0; i < nCount; i++)
            {
                Common.memcpy(d_code, 0, pAccessGroup, Marshal.SizeOf(new ACCESS_GROUP_C()) * i, SIZE.CODE4);
                strCode = Common.GetString(d_code, 0, SIZE.CODE4);
                strQ = string.Format("where a.C_Code = '{0}' and a.L_Type = 1 and a.C_AccessCode = b.C_Code and a.C_AccessCode = c.C_Code and b.L_Tid = {1}", strCode, m_TerminalID);

                try
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("iAccessGroup a, iAccessArea b, cAccessArea c", 5, strQ,
                    "c.C_Code", UDBClient.DefColType.COL_CHAR, d_areacode, d_areacode.Length, l_areacode,
                    "c.C_AccessTime", UDBClient.DefColType.COL_CHAR, d_accesstime1, d_accesstime1.Length, l_accesstime1,
                    "c.C_AccessTime2", UDBClient.DefColType.COL_CHAR, d_accesstime2, d_accesstime2.Length, l_accesstime2,
                    "c.C_AccessTime3", UDBClient.DefColType.COL_CHAR, d_accesstime3, d_accesstime3.Length, l_accesstime3,
                    "c.C_AccessTime4", UDBClient.DefColType.COL_CHAR, d_accesstime4, d_accesstime4.Length, l_accesstime4);

                    while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        int j = 0;
                        retVal = SocketManager.UDBClient.dbFetchGet();
                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            Common.memcpy(pAccessGroup, i * Marshal.SizeOf(new ACCESS_GROUP_C()) + (j * 4 + 4), d_accesstime1, 0, SIZE.CODE4);
                            Common.memcpy(pAccessGroup, i * Marshal.SizeOf(new ACCESS_GROUP_C()) + (j * 4 + 8), d_accesstime2, 0, SIZE.CODE4);
                            Common.memcpy(pAccessGroup, i * Marshal.SizeOf(new ACCESS_GROUP_C()) + (j * 4 + 12), d_accesstime3, 0, SIZE.CODE4);
                            Common.memcpy(pAccessGroup, i * Marshal.SizeOf(new ACCESS_GROUP_C()) + (j * 4 + 16), d_accesstime4, 0, SIZE.CODE4);
                            break;
                        }
                    }
                }
                finally
                { SocketManager.UDBClient.dbFetchEnd(); }
            }

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.SEND_ACCESSINFO;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = m_TerminalID;
            ph.Param2 = nCount;
            ph.Param3[0] = 0x01;    //set
            ph.Param3[1] = 0x03;    //AccessGroup
            ph.ExtraDataLen = (ushort)(Marshal.SizeOf(new ACCESS_GROUP_C()) * nCount);
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            ph.ExtraCheckSum += DataManager.GetExtraCheckSum(pAccessGroup, ph.ExtraDataLen);
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), pAccessGroup, ph.ExtraDataLen, false);

            lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = Global.strProcessing;
            lsvTerminal.EndUpdate();
            lsvTerminal.Items[m_TerminalCheckedIndex != 0 ? m_TerminalCheckedIndex - 1 : 0].EnsureVisible();

            timer_sync.Start();
        }

        private void SendAccessShiftSchedule()
        {
            m_TerminalCheckedIndex = GetNextCheckedTerminalItem(m_TerminalCheckedIndex + 1);
            if (m_TerminalCheckedIndex == -1)
            {
                btnProcess.Enabled = true;
                return;
            }

            m_TerminalID = int.Parse(lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.ID].Text);

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.SEND_ACCESS_SCHEDULE;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = m_TerminalID;
            ph.Param1 = m_nShiftCount;
            ph.Param3[0] = 0x01;    //Set
            ph.ExtraDataLen = (ushort)m_nSynchLen;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = DataManager.GetExtraCheckSum(m_pSynchData, m_nSynchLen);
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), m_pSynchData, ph.ExtraDataLen, false);

            lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = Global.strProcessing;

            this.timer_sync.Start();
        }

        #region ----------------------------------------------------- CardLayout -----------------------------------------------------
        private byte MakeCardLayoutData()
        {

            int nCount = 0;
            DataCardLayout dataCardLayout;
            byte[] d_CardType = new byte[4];
            byte[] d_ReadType = new byte[4];
            byte[] d_SerialType = new byte[4];
            byte[] dwLen = new byte[4];
            byte dwError = 0;

            dwError = SocketManager.UDBClient.dbRecordRead("iCardInfo", 3, "",
               "L_CardType", UDBClient.DefColType.COL_LONG, d_CardType, d_CardType.Length, dwLen,
               "L_ReadType", UDBClient.DefColType.COL_LONG, d_ReadType, d_ReadType.Length, dwLen,
               "L_TemplateSize", UDBClient.DefColType.COL_LONG, d_SerialType, d_SerialType.Length, dwLen);

            if ((byte)UDBClient.DefRsp.RSP_OK != dwError)
            {
                return dwError;
            }

            m_CardType = BitConverter.ToInt32(d_CardType, 0);
            m_ReadType = BitConverter.ToInt32(d_ReadType, 0);
            m_SerialType = BitConverter.ToInt32(d_SerialType, 0);

            byte[] d_Sector = new byte[4];
            byte[] d_Block = new byte[4];
            byte[] d_Start = new byte[4];
            byte[] d_Length = new byte[4];
            byte[] d_KeyType = new byte[4];
            byte[] d_KeyValue = new byte[13]; byte[] l_KeyValue = new byte[4];
            byte[] d_AIDCode = new byte[17]; byte[] l_AIDCode = new byte[4];

            try
            {
                dwError = SocketManager.UDBClient.dbFetchRead("iCardLayout", 7, "",
                "L_Sector", UDBClient.DefColType.COL_LONG, d_Sector, d_Sector.Length, dwLen,
                "L_Block", UDBClient.DefColType.COL_LONG, d_Block, d_Block.Length, dwLen,
                "L_Start", UDBClient.DefColType.COL_LONG, d_Start, d_Start.Length, dwLen,
                "L_Length", UDBClient.DefColType.COL_LONG, d_Length, d_Length.Length, dwLen,
                "L_KeyType", UDBClient.DefColType.COL_LONG, d_KeyType, d_KeyType.Length, dwLen,
                "C_KeyValue", UDBClient.DefColType.COL_CHAR, d_KeyValue, d_KeyValue.Length, l_KeyValue,
                "C_AIDCode", UDBClient.DefColType.COL_VCHAR, d_AIDCode, d_AIDCode.Length, l_AIDCode);

                if ((byte)UDBClient.DefRsp.RSP_OK == dwError)
                {
                    //if (m_pCardData != null)
                    //{
                    //    m_pCardData = null;
                    //}

                    while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        int nSector = BitConverter.ToInt32(d_Sector, 0);
                        int nBlock = BitConverter.ToInt32(d_Block, 0);
                        int nStart = BitConverter.ToInt32(d_Start, 0);
                        int nLength = BitConverter.ToInt32(d_Length, 0);
                        int nKeyType = BitConverter.ToInt32(d_KeyType, 0);

                        dataCardLayout = new DataCardLayout();
                        dataCardLayout.SectorNumber = (byte)nSector;
                        dataCardLayout.BlockNumber = (byte)nBlock;
                        dataCardLayout.Start = (byte)nStart;
                        dataCardLayout.Length = (byte)nLength;
                        dataCardLayout.KeyType = (byte)nKeyType;
                        Common.StrToHex(d_KeyValue, ref dataCardLayout.KeyData, 12);
                        Common.StrToHex(d_AIDCode, ref dataCardLayout.AIDCode, 4);

                        Array.Resize<byte>(ref m_pCardData, Marshal.SizeOf(new DataCardLayout()) * (nCount + 1));
                        byte[] tmpArr = DataManager.StructToByte(dataCardLayout);
                        Common.memcpy(m_pCardData, nCount * Marshal.SizeOf(new DataCardLayout()), tmpArr, 0, tmpArr.Length);

                        m_CardDataLen += Marshal.SizeOf(new DataCardLayout());
                        nCount++;
                    }
                }
            }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }

            return dwError;
        }

        private void SendCardLayoutData()
        {
            m_TerminalCheckedIndex = GetNextCheckedTerminalItem(m_TerminalCheckedIndex + 1); // From First
            if (m_TerminalCheckedIndex == -1)
            {
                btnProcess.Enabled = true;
                return;
            }
            m_TerminalID = Convert.ToInt32(lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.ID].Text);

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.SEND_CARDLAYOUT;
            ph.ClientID = SystemConfig.CID; ;
            ph.TerminalID = m_TerminalID;
            ph.Param1 = m_CardType;
            ph.Param2 = m_ReadType;
            ph.Param3[0] = 0x01; // Set
            ph.Param3[1] = (byte)m_SerialType;
            ph.ExtraDataLen = (ushort)m_CardDataLen;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = DataManager.GetExtraCheckSum(m_pCardData, ph.ExtraDataLen);

            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), m_pCardData, ph.ExtraDataLen, false);

            lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = Global.strProcessing;
            //lsvTerminal.Items[m_TerminalCheckedIndex].Selected = true;
            //lsvTerminal.Items[m_TerminalCheckedIndex].Checked = false;
            lsvTerminal.EndUpdate();
            lsvTerminal.Items[m_TerminalCheckedIndex != 0 ? m_TerminalCheckedIndex - 1 : 0].EnsureVisible();

            timer_sync.Start();

        }
        #endregion

        #region ----------------------------------------------------- 단말기 제어 (개방, 해정, 시정) -----------------------------------------------------
        public void SendDoorOpen()
        {
            m_TerminalCheckedIndex = GetNextCheckedTerminalItem(m_TerminalCheckedIndex + 1); // From First
            if (m_TerminalCheckedIndex == -1)
            {
                btnProcess.Enabled = true;
                return;
            }
            m_TerminalID = Convert.ToInt32(lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.ID].Text);



            // 관리자 Audit Log 저장
            byte opt = (byte)m_procType; // door open // 0:open 1:unlock 2:lock
            byte door = 1;
                     
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.SEND_OPENDOOR;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = m_TerminalID;
            //ph.Param1 = uid;
            ph.Param2 = opt;
            ph.Param3[0] = opt;  // open option
            ph.Param3[7] = door; // door 1 ~ 4
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

            lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = Global.strProcessing;
            lsvTerminal.EndUpdate();
            lsvTerminal.Items[m_TerminalCheckedIndex != 0 ? m_TerminalCheckedIndex - 1 : 0].EnsureVisible();

            this.SafeInvoke(l => timer_sync.Start());
        }

        private void SendSetEmergency()
        {
            m_TerminalCheckedIndex = GetNextCheckedTerminalItem(m_TerminalCheckedIndex + 1); // From First
            if (m_TerminalCheckedIndex == -1)
            {
                btnProcess.Enabled = true;
                return;
            }
            m_TerminalID = Convert.ToInt32(lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.ID].Text);

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.SET_EMERGENCY;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = m_TerminalID;
            ph.Param1 = 0;
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

            lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = Global.strProcessing;
            lsvTerminal.EndUpdate();
            lsvTerminal.Items[m_TerminalCheckedIndex != 0 ? m_TerminalCheckedIndex - 1 : 0].EnsureVisible();

            this.SafeInvoke(l => timer_sync.Start());
        }

        private void SendTerminalLockControl()
        {
            m_TerminalCheckedIndex = GetNextCheckedTerminalItem(m_TerminalCheckedIndex + 1); // From First
            if (m_TerminalCheckedIndex == -1)
            {
                btnProcess.Enabled = true;
                return;
            }
            m_TerminalID = Convert.ToInt32(lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.ID].Text);

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.TERMINAL_LOCK_CONTROL;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = m_TerminalID;
            if (m_procType == 1)
                ph.Param3[0] = 1; // 설정
            else
                ph.Param3[0] = 0; // 해제
            ph.Param3[1] = 1; // Global L
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

            lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = Global.strProcessing;
            lsvTerminal.EndUpdate();
            lsvTerminal.Items[m_TerminalCheckedIndex != 0 ? m_TerminalCheckedIndex - 1 : 0].EnsureVisible();

            this.SafeInvoke(l => timer_sync.Start());
        }
        #endregion

        #region ----------------------------------------------------- 단말기 로그 기록 받기 -----------------------------------------------------
        private void GetTerminalAccessLogData()
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)m_SendType;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = m_TerminalID;
            ph.Param1 = m_LogBase;
            if ((m_LogCount - m_LogBase) > Global.MAX_GETLOGCOUNT)
                ph.Param2 = Global.MAX_GETLOGCOUNT;
            else
                ph.Param2 = m_LogCount - m_LogBase;
            ph.Param3[0] = 0x02; // Get Log Data
            ph.Param3[1] = (byte)m_LogType;

            if (chkPicture.Checked)
                ph.Param3[2] = 0x00; // 사진 첨부함
            else
                ph.Param3[2] = 0x01;

            byte[] accDataArr;
            if (m_accDate == null)
                accDataArr = new byte[0];
            else
                accDataArr = DataManager.StructToByte(m_accDate);
            if (m_LogType == 3)
            {
                ph.ExtraDataLen = (ushort)Marshal.SizeOf(new Access_Date()); // 기간데이타 적용
                ph.ExtraCheckSum = DataManager.GetExtraCheckSum(accDataArr);
            }
            else
            {
                ph.ExtraDataLen = 0;
                ph.ExtraCheckSum = 0;
            }
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), accDataArr, false);

            this.SafeInvoke(l => timer_sync.Start());
        }

        private int GetTerminalAccessLogCount()
        {
            m_TerminalCheckedIndex = GetNextCheckedTerminalItem(m_TerminalCheckedIndex + 1); // From First
            if (m_TerminalCheckedIndex == -1)
            {
                btnProcess.Enabled = true;
                return 1;
            }
            m_TerminalID = Convert.ToInt32(lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.ID].Text);

            m_LogCount = 0;
            m_LogBase = 0;

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)m_SendType;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = m_TerminalID;
            ph.Param3[0] = 0x01; // Get Log Count
            ph.Param3[1] = (byte)m_LogType;
            if (chkPicture.Checked)
                ph.Param3[2] = 0x00; // 사진 이미지 첨부 함
            else
                ph.Param3[2] = 0x01;

            byte[] accDataArr;
            if (m_accDate == null)
                accDataArr = new byte[0];
            else
                accDataArr = DataManager.StructToByte(m_accDate);
            if (m_LogType == 3)
            {
                ph.ExtraDataLen = (ushort)Marshal.SizeOf(new Access_Date()); // 기간데이타 적용
                ph.ExtraCheckSum = DataManager.GetExtraCheckSum(accDataArr);
            }
            else
            {
                ph.ExtraDataLen = 0;
                ph.ExtraCheckSum = 0;
            }
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), accDataArr, false);

            lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = Global.strProcessing;
            lsvTerminal.EndUpdate();
            lsvTerminal.Items[m_TerminalCheckedIndex != 0 ? m_TerminalCheckedIndex - 1 : 0].EnsureVisible();

            this.SafeInvoke(l => timer_sync.Start());

            return 0;
        }

        private void chkReAllReceive_CheckedChanged(object sender, EventArgs e)
        {
            if (chkReAllReceive.Checked)
            {
                chkSetPeriod.Enabled = true;
            }
            else
            {
                chkSetPeriod.Checked = false;
                chkSetPeriod.Enabled = false;
                dtpStart.Enabled = false;
                dtpEnd.Enabled = false;
            }
        }

        private void chkSetPeriod_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSetPeriod.Checked)
            {
                dtpStart.Enabled = true;
                dtpEnd.Enabled = true;
            }
            else
            {
                dtpStart.Enabled = false;
                dtpEnd.Enabled = false;
            }
        }

        private int GetTerminalAuditLogCount()
        {
            m_TerminalCheckedIndex = GetNextCheckedTerminalItem(m_TerminalCheckedIndex + 1); // From First
            if (m_TerminalCheckedIndex == -1)
            {
                btnProcess.Enabled = true;
                return 1;
            }
            m_TerminalID = Convert.ToInt32(lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.ID].Text);

            m_LogCount = 0;
            m_LogBase = 0;

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)m_SendType;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = m_TerminalID;
            ph.Param3[0] = 0x01; // Get Log Count
            ph.Param3[1] = (byte)m_LogType;
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

            lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = Global.strProcessing;
            lsvTerminal.EndUpdate();
            lsvTerminal.Items[m_TerminalCheckedIndex != 0 ? m_TerminalCheckedIndex - 1 : 0].EnsureVisible();

            this.SafeInvoke(l => timer_sync.Start());
            return 0;
        }


        private int GetTerminalAuditLogData()
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)m_SendType;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = m_TerminalID;
            ph.Param1 = m_LogBase;
            if ((m_LogCount - m_LogBase) > Global.MAX_GETLOGCOUNT)
                ph.Param2 = Global.MAX_GETLOGCOUNT;
            else
                ph.Param2 = m_LogCount - m_LogBase;
            ph.Param3[0] = 0x02; // User Insert
            ph.Param3[1] = (byte)m_LogType;
            ph.ExtraDataLen = 0;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = 0;
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

            this.SafeInvoke(l => timer_sync.Start());

            return 0;
        }

        #endregion

        #region ----------------------------------------------------- Wiegand Format setting -----------------------------------------------------
        private void SendWiegandFormat()
        {
            m_TerminalCheckedIndex = GetNextCheckedTerminalItem(m_TerminalCheckedIndex + 1); // From First
            if (m_TerminalCheckedIndex == -1)
            {
                btnProcess.Enabled = true;
                return;
            }

            m_TerminalID = Convert.ToInt32(lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.ID].Text);
            PACKET_HEADER ph = m_pHeader;
            ph.TerminalID = m_TerminalID; // 단말기 ID만 설정
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph)); // ReCalculate Header CheckSum            
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), m_pExtraData, false);

            lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = Global.strProcessing;
            lsvTerminal.Items[m_TerminalCheckedIndex].Selected = true;
            lsvTerminal.Items[m_TerminalCheckedIndex].Checked = false;

            timer_sync.Start();
        }
        #endregion

        #region ----------------------------------------------------- Terminal Option -----------------------------------------------------
        private byte SendOptionData()
        {
            //DWORD dwError = 0, dwLen = 0;

            m_TerminalCheckedIndex = GetNextCheckedTerminalItem(m_TerminalCheckedIndex + 1); // From First
            if (m_TerminalCheckedIndex == -1)
            {
                btnProcess.Enabled = true;
                return 1;
            }

            m_TerminalID = Convert.ToInt32(lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.ID].Text);

            m_pHeader.TerminalID = m_TerminalID;
            m_pHeader.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(m_pHeader));
            m_pHeader.ExtraCheckSum = 0;
            m_pHeader.ExtraCheckSum += DataManager.GetExtraCheckSum(m_pExtraData);

            SocketManager.Client.SendMessage(DataManager.StructToByte(m_pHeader), m_pExtraData, false);

            lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = Global.strProcessing;
            lsvTerminal.Items[m_TerminalCheckedIndex].Selected = true;
            lsvTerminal.Items[m_TerminalCheckedIndex].Checked = false;

            timer_sync.Start();

            return 0;
        }

        private byte SendSirenData()
        {

            //DWORD dwError = 0, dwLen = 0;

            m_TerminalCheckedIndex = GetNextCheckedTerminalItem(m_TerminalCheckedIndex + 1); // From First
            if (m_TerminalCheckedIndex == -1)
            {
                btnProcess.Enabled = true;
                return 1;
            }

            m_TerminalID = Convert.ToInt32(lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.ID].Text);

            m_pHeader.TerminalID = m_TerminalID;
            m_pHeader.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(m_pHeader));
            m_pHeader.ExtraCheckSum = 0;
            m_pHeader.ExtraCheckSum += DataManager.GetExtraCheckSum(m_pExtraData);
            SocketManager.Client.SendMessage(DataManager.StructToByte(m_pHeader), m_pExtraData, false);

            lsvTerminal.Items[m_TerminalCheckedIndex].SubItems[(int)IDX.STATUS].Text = Global.strProcessing;
            lsvTerminal.Items[m_TerminalCheckedIndex].Selected = true;
            lsvTerminal.Items[m_TerminalCheckedIndex].Checked = false;

            timer_sync.Start();
            return 0;
        }

        #endregion



        #region Timer Event
        private void AddMultUserTimer(int tid, System.Windows.Forms.Timer t)
        {
            if (m_multiSendTimer.ContainsKey(tid))
            {
                this.SafeInvoke(l =>
                {
                    m_multiSendTimer[tid].Stop();
                    m_multiSendTimer[tid].Dispose();
                });
                m_multiSendTimer.Remove(tid);
            }

            this.SafeInvoke(l => m_multiSendTimer.Add(tid, t));
        }


        private void timer_sync_Tick(object sender, EventArgs e)
        {
            timer_sync.Stop();

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)m_SendType;
            ph.ClientID = SystemConfig.CID;
            ph.TerminalID = m_TerminalID;
            ph.ErrorCode = Common.ConvertErrorCode((int)ERR.RESPONSE_TIMEOUT); // Server Response TimeOut
            ph.ExtraDataLen = 0;
            Client_onSocketReceive(this, new SocketReceivedInfoEvent() { PacketHeader = ph });
        }

        /// <summary>
        /// 사용자 멀티 전송 타이머
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timer_multiSend_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer t = (System.Windows.Forms.Timer)sender;
            this.SafeInvoke(s =>
            {
                t.Stop();
                t.Dispose();
            });

            int tid = (int)t.Tag;
            if (m_multiSendTimer.ContainsKey(tid))
            {
                //m_multiSendTimer[tid].Stop();
                m_multiSendTimer.Remove(tid);

                PACKET_HEADER ph = new PACKET_HEADER();
                ph.Start = SocketManager.START_MARK;
                ph.Command = (byte)m_SendType;
                ph.ClientID = SystemConfig.CID;
                ph.TerminalID = tid;
                ph.ErrorCode = Common.ConvertErrorCode((int)ERR.RESPONSE_TIMEOUT); // Server Response TimeOut
                ph.ExtraDataLen = 0;
                Client_onSocketReceive(this, new SocketReceivedInfoEvent() { PacketHeader = ph });
            }

            //PACKET_HEADER ph = new PACKET_HEADER();
            //ph.Start = SocketManager.START_MARK;
            //ph.Command = (byte)m_SendType;
            //ph.ClientID = SystemConfig.CID;
            //ph.TerminalID = tid;
            //ph.ErrorCode = Common.ConvertErrorCode((int)ERR.RESPONSE_TIMEOUT); // Server Response TimeOut
            //ph.ExtraDataLen = 0;
            //Client_onSocketReceive(this, new SocketReceivedInfoEvent() { PacketHeader = ph });
        }

        private void timer_log_Tick(object sender, EventArgs e)
        {
            timer_log.Stop();

            PACKET_HEADER ph = new PACKET_HEADER();
            if (m_LogCount > m_LogBase)
            {
                ph.Start = SocketManager.START_MARK;
                ph.Command = (byte)SocketManager.CMD.NOTIFY_ACCESSLOG2;
                ph.ClientID = SystemConfig.CID;
                ph.TerminalID = m_TerminalID;
                ph.Param1 = m_LogBase;
                if ((m_LogCount - m_LogBase) > Global.MAX_GETLOGCOUNT)
                    ph.Param2 = Global.MAX_GETLOGCOUNT;
                else
                    ph.Param2 = m_LogCount - m_LogBase;
                ph.Param3[0] = 0x02;
                ph.Param3[1] = (byte)m_LogType;
                byte[] accDataArr = DataManager.StructToByte(m_accDate);
                if (m_LogType == 3)
                {
                    ph.ExtraDataLen = (ushort)Marshal.SizeOf(new Access_Date()); // 기간데이타 적용                    
                    ph.ExtraCheckSum = DataManager.GetExtraCheckSum(accDataArr);
                }
                else
                {
                    ph.ExtraDataLen = 0;
                    ph.ExtraCheckSum = 0;
                }
                ph.ErrorCode = new byte[4] { 0x30, 0x30, 0x30, 0x30 };
                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));

                SocketManager.Client.SendMessage(DataManager.StructToByte(ph), accDataArr, false);
            }
        }

        private void timer_errFpId_Tick(object sender, EventArgs e)
        {
            timer_errFpId.Stop();

            MessageBoxEx.Show("Finger ID Error.!!! Please check log file.!!!");
        }
        #endregion


        private int ListViewFind(int findTid, int nCol)
        {
            int nTotalCount = lsvTerminal.Items.Count;
            for (int i = 0; i < nTotalCount; i++)
            {
                if (findTid == Convert.ToInt32(lsvTerminal.Items[i].SubItems[nCol].Text))
                {
                    return i;
                }
            }

            return -1;
        }

        private void UpdateTerminalStatus(int tid, string msg)
        {
            int nTidIdx = ListViewFind(tid, (int)IDX.ID);
            lsvTerminal.Items[nTidIdx].SubItems[(int)IDX.STATUS].Text = msg;
            lsvTerminal.Items[nTidIdx].EnsureVisible();
        }

        /// <summary>
        /// 인증방식 확장 
        /// USER_FLAG의 값을 기존 인증방식 번호호 변환 ( admin, Identify 를 제외한 상태임 )
        /// </summary>
        /// <param name="nAuthValue"></param>
        /// <returns></returns>
        private byte GetUserPropertyFromAuthTypeEx2(int nAuthValue)
        {
            byte nConvertVal = 1;
            switch (nAuthValue)
            {
                case 256:		//FA
                    nConvertVal = 14;
                    break;
                case 260:		//FA or PW
                    nConvertVal = 15;
                    break;
                case 264:		//Card or FA
                    nConvertVal = 16;
                    break;
                case 257:		//FP or FA
                    nConvertVal = 17;
                    break;
                case 265:		//Card or FP or FA
                    nConvertVal = 18;
                    break;
                case 296:		//Card & FA
                    nConvertVal = 19;
                    break;
                case 304:		//(ID or Card) and FA
                    nConvertVal = 20;
                    break;
                case 289:		//FP & FA
                    nConvertVal = 21;
                    break;
                case 292:		//FA & PW
                    nConvertVal = 22;
                    break;
                case 297:		//Card & FP & FA
                    nConvertVal = 23;
                    break;
                case 300:		//Card & FA & PW
                    nConvertVal = 24;
                    break;
                case 293:		//FP & FA & PW
                    nConvertVal = 25;
                    break;
                case 301:		//Card & FP & FA & PW
                    nConvertVal = 26;
                    break;
            }
            return nConvertVal;
        }

        private void txtFind_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                m_nFindIdx = 0;
                btnFind.PerformClick();
            }
        }

        private void txtFind_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F3)   //F3
            {
                btnFind.PerformClick();
            }
        }

        private void lsvTerminal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F3)   //F3
            {
                btnFind.PerformClick();
            }
        }

        private void lsvTerminal_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvTerminal.SelectedItems.Count < 1) return;

            m_nFindIdx = ListViewFind(Convert.ToInt32(lsvTerminal.SelectedItems[0].SubItems[1].Text), 1) + 1;
        }

        private void lsvTerminal_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lsvTerminal.SelectedIndices.Count < 1) return;

            if (lsvTerminal.SelectedItems[0].Tag != null && lsvTerminal.SelectedItems[0].Tag is ErrorInfos)
            {
                if (m_SendType == SocketManager.CMD.SEND_USER3)
                {
                    InfoBoxFm info = new InfoBoxFm();
                    info.Add(string.Format("Terminal(ID:{0} Name:{1}) Transfer Infomation", lsvTerminal.SelectedItems[0].SubItems[1].Text, lsvTerminal.SelectedItems[0].SubItems[2].Text));
                    ErrorInfos ers = (ErrorInfos)lsvTerminal.SelectedItems[0].Tag;
                    foreach (ErrorInfo item in ers.Gets())
                    {
                        info.Add(string.Format("User ID : {0},  Msg : {1}", item.ID, item.Message));
                    }
                    info.Show();
                }
            }
        }

        private void AddErrorMsg(int tindex, int uid, string msg)
        {
            if (lsvTerminal.Items[tindex].Tag == null)
            {
                ErrorInfos ers = new ErrorInfos();
                ErrorInfo er = new ErrorInfo();
                //er.ID = (uid ^ m_UserID) == 0 ? uid : m_UserID;
                er.ID = uid == 0 ? m_UserID : uid;
                er.Message = msg;
                ers.Add(er);
                lsvTerminal.Items[tindex].Tag = ers;
            }
            else
            {
                ErrorInfos ers = (ErrorInfos)lsvTerminal.Items[tindex].Tag;
                ErrorInfo er = new ErrorInfo();
                //er.ID = (uid ^ m_UserID) == 0 ? uid : m_UserID;
                er.ID = uid == 0 ? m_UserID : uid;
                er.Message = msg;
                ers.Add(er);
                lsvTerminal.Items[tindex].Tag = ers;
            }
        }

        // 181210 otk 번역문제 수정예정
        private void errorCodeHelper_Click(object sender, EventArgs e)
        {
            InfoBoxFm ibDlg = new InfoBoxFm();
            ibDlg.Add("Error Code (Terminal <-> Server)");
            ibDlg.Add("");

            int nLanguage = 0;
            nLanguage = SystemConfig.RemoteConfig.General.Language;

            if(nLanguage == 1)      // 한글
            {
                                string strMsg =
                    " General" +
"\r\n0000	None" +
"\r\n1010	Response timeout" +
"\r\n1020	Length or format of extra data: Server <- terminal" +
"\r\n1022	Invalid parameter: Server <- terminal Protocol의 param3[0] value Error" +
"\r\n1030	CheckSum" +
"\r\n1040	File error" +
"\r\n2003	DB Access Error : Server -> terminal (미사용) 인증 결과 DB 저장 실패 시 발생." +
"\r\n2010	Process Timeout 단말기측 프로세서 타임아웃" +
"\r\n2090	User cancel 사용자에 의한 프로세서 취소" +
                    //"\r\n" +
"\r\n Terminal logon related" +
"\r\n3001	Invalid Terminal : Server -> terminal 서버에 등록되지 않은 단말기가 서버로 로그 온 시 단말기로 에러를 전송." +
"\r\n3002	Duplicated Terminal : Server -> terminal 이미 연결된 단말기 ID로 로그 온 요청 시 단말기로 에러 전송 (미사용)" +
                    //"\r\n" +
"\r\n Authentication related" +
"\r\n3004	Invalid User: Server -> terminal 미등록 사용자 인증 요청 시 단말기로 에러 전송." +
"\r\n3005	Matching Failed: Server to terminal 인증 실패 시 단말기로 에러 전송" +
"\r\n3006	No Permission: Server to terminal 인증 권한이 없는 사용자 인증 시 에러." +
"\r\n3007	Fake Finger (미사용)" +
"\r\n3008	Face detection error 얼굴 인식 실패" +
"\r\n3009	Server busy" +
"\r\n3010	Black list" +
"\r\n4000	Passback 오류: Server -> Terminal 패스백 에러" +
"\r\n4003	Soft passback" +
"\r\n5003	Duplicated authentication: Server <-> Terminal 중복인증 방지 기능 사용 시 발생." +
"\r\n5100	Invalid issue count 발급차수 낮음(모바일키)" +
"\r\n5101	Period expire 기간 만료(모바일키)" +
"\r\n5102	Discard phone number 전화번호 불일치(모바일키)" +
                    //"\r\n" +
"\r\n Meal management" +
"\r\n3011	Fail mealpay 식단가 미등록" +
"\r\n3012	Fail mealtime 식단 시간 불가" +
"\r\n3013	Fail not exists meal code 식수 코드 미등록" +
"\r\n3014	Fail period 식수 기간 제한" +
"\r\n3015	Fail meal limit 끼니 제한" +
"\r\n3016	Fail day limit 일제한" +
"\r\n3017	Fail month limit 월제한" +

    //"\r\n" +
"\r\n Terminal user management related" +
"\r\n5001	User add failed : Server <- Terminal 단말에 사용자 추가 시 에러" +
"\r\n5002	Not enough memory: Server <- Terminal 데이터 다운로드 시 단말의 메모리가 부족한 경우" +
"\r\n5006	Invalid user information requested: Server <- Terminal 미등록 사용자 정보 요청" +
"\r\n5007	Version error" +
"\r\n7006	Similar fingerprint: Server <- Terminal 지문 사용자 등록 시 유사지문 검출 시 발생." +
                    //"\r\n" +
"\r\n Supported function related" +
"\r\n5004	Not supported function: Server <- Terminal 지원하지 않는 protocol 사용 시 발생." +
                    //"\r\n" +
"\r\n Firmware upgrade" +
"\r\n5005	Flash writing: Server <- Terminal Flash에 이미 쓰기 중 일 때 또 다른 data download를 요청한 경우 발생" +
"\r\n5007	Firmware version: Server <- Terminal Firmware upgrade 시 version mismatched 발생." +
                    //"\r\n" +
"\r\n Unknown" +
"\r\n6000	기타 에러";
                ibDlg.Add(strMsg);
                ibDlg.Add("");
                ibDlg.Add("");
                ibDlg.Add("Error Code (Server <-> Client)");
                ibDlg.Add("");
                strMsg =
    "0000	정상" +
    "\r\n2003	DB Access Error" +
    "\r\n2004	DB Insert Error" +
    "\r\n3001	연결 시도한 단말의 ID가 등록되어있지 않음" +
    "\r\n3002	연결 시도한 단말의 ID가 이미 등록되어 있음" +
    "\r\n3004	미등록 사용자" +
    "\r\n3005	인증 실패" +
    "\r\n3006	출입권한 없음" +
    "\r\n3007	Verify fake" +
    "\r\n3020	이미 등록된 사용자 ID" +
    "\r\n3021	이미 등록된 RFID" +
    "\r\n5001	단말에 사용자 추가 실패" +
    "\r\n5002	데이타 다운로드시 단말의 메모리가 부족한 경우" +
    "\r\n5005	플래쉬에 이미 쓰기중일때 또다른 데이타 다운로드를 요청한 경우" +
    "\r\n5006	서버에서 요구한 사용자를 찾을 수 없는 경우" +
    "\r\n5007	펌웨어 업그레이드중 버전이 맞지않아 업그레이드 할 수 없는 경우" +
    "\r\n5010	단말기에서 주장치로 사용자 동기화 실패" +
    "\r\n6000	기타 에러" +
    "\r\n6001	카드 등록 시 카드번호 중복 발생";
                
                ibDlg.Add(strMsg);
                ibDlg.Show();
            }
            else                    // 한글 외 다른 언어일시 영어로
            {
                string strMsg =
" General" +
"\r\n0000	None" +
"\r\n1010	TimeOut (Network Error)" +
"\r\n1020	File Length or Format Error : Server <- terminal" +
"\r\n1022	Invalid Parameter: Server <- terminal Protocol의 param3[0] value Error" +
"\r\n1030	CheckSum" +
"\r\n1040	File error" +
"\r\n2003	DB Access Error : Server -> terminal : Authentication Result Saving Failed" +
"\r\n2010	Process Timeout : Terminal Timeout" +
"\r\n2090	User cancel : User Cancelled" +
                    //"\r\n" +
"\r\n Terminal logon related" +
"\r\n3001	Invalid Terminal : Server -> terminal Invalid Terminal ID" +
"\r\n3002	Duplicated Terminal : Server -> terminal Duplicated Terminal ID (Not use)" +
                    //"\r\n" +
"\r\n Authentication related" +
"\r\n3004	Invalid User: Server -> terminal Not Registered User" +
"\r\n3005	Matching Failed: Server to terminal Matching Failed" +
"\r\n3006	No Permission: Server to terminal No Permission to access" +
"\r\n3007	Fake Finger (Verified Fake Finger)" +
"\r\n3008	Face detection error : Face Detection Error" +
"\r\n3009	Server busy" +
"\r\n3010	Black list" +
"\r\n4000	Passback error: Server -> Terminal : Passback Error" +
"\r\n4003	Soft passback" +
"\r\n5003	Duplicated authentication: Server <-> Terminal Duplicated Authentication" +
"\r\n5100	Invalid issue count : No Mobile Card Left" +
"\r\n5101	Period expire : Mobile Card Expired" +
"\r\n5102	Discard phone number : Phone Number Error (Mobile Card)" +
                    //"\r\n" +
"\r\n Meal management" +
"\r\n3011	Fail mealpay : Not Registered Meal Pay" +
"\r\n3012	Fail mealtime : Not Meal Time" +
"\r\n3013	Fail not exists meal code : Not Exist Meal Code" +
"\r\n3014	Fail period : Meal Period Error" +
"\r\n3015	Fail meal limit : Meal Limited Exceeded" +
"\r\n3016	Fail day limit : Daily Meal Limited Exceeded" +
"\r\n3017	Fail month limit : Monthly Meal Limited Exceeded" +

    //"\r\n" +
"\r\n Terminal user management related" +
"\r\n5001	User add failed : Server <- Terminal Failed to Send Users" +
"\r\n5002	Not enough memory: Server <- Terminal User exceeds on terminal" +
"\r\n5006	Invalid user information requested: Server <- Terminal Terminal Requests Unregistered User to Server" +
"\r\n5007	Version error" +
"\r\n7006	Similar fingerprint: Server <- Terminal Similar Fingerprint When Registering User" +
                    //"\r\n" +
"\r\n Supported function related" +
"\r\n5004	Not supported function: Server <- Terminal Not Supported Function" +
                    //"\r\n" +
"\r\n Firmware upgrade" +
"\r\n5005	Flash writing: Server <- Terminal Flash writing error when it is already writing by other accessing" +
"\r\n5007	Firmware version: Server <- Terminal Firmware Version Error" +
                    //"\r\n" +
"\r\n Unknown" +
"\r\n6000	Unknown";
                ibDlg.Add(strMsg);
                ibDlg.Add("");
                ibDlg.Add("");
                ibDlg.Add("Error Code (Server <-> Client)");
                ibDlg.Add("");
                strMsg =
    "0000	None" +
    "\r\n2003	DB Access Error" +
    "\r\n2004	DB Insert Error" +
    "\r\n3001	Invalid Terminal ID which is trying to connect to the server" +
    "\r\n3002	Duplicated Terminal ID which is trying to connect to the server" +
    "\r\n3004	Not registered user who attempts to authenticate" +
    "\r\n3005	Matching fail" +
    "\r\n3006	No Permission to access for an user who attempts to authenticate" +
    "\r\n3007	Verified Fake Finger" +
    "\r\n3020	Duplicated User ID whose attempts to authenticate" +
    "\r\n3021	Duplicated RFID whose attempts to authenticate" +
    "\r\n5001	fail to add the user to terminal" +
    "\r\n5002	Insufficient memory on terminal when downloading the data from the server" +
    "\r\n5005	Flash writing error when it is already writing by other accessing" +
    "\r\n5006	Invalid User ID whose asks on the server" +
    "\r\n5007	Not suitable firmware version when upgrading terminal" +
    "\r\n5010	Synchronization Fail from terminal to ACU" +
    "\r\n6000	Other Errors" +
    "\r\n6001	Duplicated RFID when registering";
                ibDlg.Add(strMsg);
                ibDlg.Show();
            }
        }

        private void SyncTerminalFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            //if (m_SendUserThread != null && m_SendUserThread.IsAlive)
            //    m_SendUserThread.Abort();

            SocketManager.Client.onSocketReceive -= new EventHandler<SocketReceivedInfoEvent>(Client_onSocketReceive);
        }




    }
}

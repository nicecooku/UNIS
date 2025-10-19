using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace VTServerStressTestDemo
{
    public class SocketClient
    {
        private Socket m_clientSocket = null;

        private int m_port = 9871;
        //private ClientInfo m_receivedClientInfo = null;
        private byte[] m_receivedBuff = null;

        private Thread receiveThread = null;
        private AutoResetEvent waitHandle = new AutoResetEvent(false);

        private static readonly object syncLock = new object();

        public bool IsExistRetValue { get; set; }

        public const int SocketTimeout = 20000;

        public const int PacketHeadSize = 32;

        public event EventHandler<SocketReceivedInfoEvent> onSocketReceive;

        public int TerminalID { get; set; }
        public string TerminalIP { get; set; }
        


        public SocketClient()
        {
            m_clientSocket = new Socket(AddressFamily.InterNetwork, System.Net.Sockets.SocketType.Stream, ProtocolType.Tcp);
        }

        public bool Connect(string ip, int port)
        {

            IPAddress ipAddress = IPAddress.Parse(ip);
            IPEndPoint IEP = new IPEndPoint(ipAddress, port);

            //아이피/포트 설정

            try
            {
                if (m_clientSocket == null)
                    m_clientSocket = new Socket(AddressFamily.InterNetwork, System.Net.Sockets.SocketType.Stream, ProtocolType.Tcp);
                m_clientSocket.Connect(IEP);

                Start();

                return true;
            }
            catch (InvalidOperationException)
            {
                try
                {
                    m_clientSocket = new Socket(AddressFamily.InterNetwork, System.Net.Sockets.SocketType.Stream, ProtocolType.Tcp);
                    m_clientSocket.Connect(IEP);

                    Start();
                    return true;
                }
                catch { return false; }
            }
            catch (Exception ex)
            {
                //string.Format("서버연결에 실패하였습니다. \nError:" + err.Message)
                return false;
            }
        }

        private void Start()
        {
            receiveThread = new Thread(new ThreadStart(Receive));
            receiveThread.IsBackground = true;
            receiveThread.Start();
        }

        public void Disconnect()
        {
            try
            {
                if (m_clientSocket != null)
                    m_clientSocket.Disconnect(true);
                receiveThread.Abort();   // 쓰레드 중지
            }
            catch { }
            finally
            {
                m_clientSocket = null;
                receiveThread = null;
            }
        }

        public void Close()
        {
            try
            {
                if (m_clientSocket != null)
                    m_clientSocket.Close();
                receiveThread.Abort();   // 쓰레드 중지
            }
            catch { }
            finally
            {
                m_clientSocket = null;
                receiveThread = null;
            }
        }

        //public byte[] SendMessage(PACKET_HEADER info, bool isExistRetValue)
        //{
        //    return m_client.SendMessage(DataManager.StructToByte(info), isExistRetValue);
        //}

        public byte[] SendMessage(byte[] buff, byte[] exSendBuffer = null, bool isExistRetValue = false)
        {
            lock (syncLock)
            {
                IsExistRetValue = false;
                if (m_clientSocket != null && m_clientSocket.Connected)
                {
                    int total = 0;
                    int size = buff.Length;
                    int left_data = size;
                    int send_data = 0;

                    while (total < size)
                    {
                        send_data = m_clientSocket.Send(buff, total, left_data, SocketFlags.None);
                        total += send_data;
                        left_data -= send_data;
                    }

                    // extern message
                    if (exSendBuffer != null && exSendBuffer.Length > 0)
                    {
                        total = 0;
                        size = exSendBuffer.Length;
                        left_data = size;
                        send_data = 0;
                        while (total < size)
                        {
                            send_data = m_clientSocket.Send(exSendBuffer, total, left_data, SocketFlags.None);
                            total += send_data;
                            left_data -= send_data;
                        }
                    }

                    //Receive();

                    IsExistRetValue = isExistRetValue;
                    if (IsExistRetValue)
                        waitHandle.WaitOne(SocketTimeout);
                }
                return m_receivedBuff;
            }
        }

        public byte[] SendMessage(byte[] buff, byte[] exSendBuffer, int exLen, bool isExistRetValue)
        {
            lock (syncLock)
            {
                IsExistRetValue = false;
                if (m_clientSocket != null && m_clientSocket.Connected)
                {
                    int total = 0;
                    int size = buff.Length;
                    int left_data = size;
                    int send_data = 0;

                    while (total < size)
                    {
                        send_data = m_clientSocket.Send(buff, total, left_data, SocketFlags.None);
                        total += send_data;
                        left_data -= send_data;
                    }

                    // extern message
                    if (exSendBuffer != null && exSendBuffer.Length > 0)
                    {
                        total = 0;
                        size = exLen;
                        left_data = size;
                        send_data = 0;
                        while (total < size)
                        {
                            send_data = m_clientSocket.Send(exSendBuffer, total, left_data, SocketFlags.None);
                            total += send_data;
                            left_data -= send_data;
                        }
                    }

                    //Receive();

                    IsExistRetValue = isExistRetValue;
                    if (IsExistRetValue)
                        waitHandle.WaitOne(SocketTimeout);
                }
                return m_receivedBuff;
            }
        }

        public void Receive()
        {
            while (true)
            {
                try
                {
                    int total = 0;
                    int size = 0;
                    int left_data = 0;
                    int recv_data = 0;

                    byte[] packetHeader = new byte[PacketHeadSize];
                    recv_data = m_clientSocket.Receive(packetHeader, 0, PacketHeadSize, SocketFlags.None);

                    PACKET_HEADER ph = new PACKET_HEADER();
                    Util.ByteToStruct(packetHeader, ph);

                    size = ph.ExtraDataLen;
                    left_data = size;
                    byte[] extraData = new byte[ph.ExtraDataLen];
                    // 서버에서 전송한 실제 데이터 수신
                    while (total < size)
                    {
                        recv_data = m_clientSocket.Receive(extraData, total, left_data, SocketFlags.None);
                        if (recv_data == 0) break;
                        total += recv_data;
                        left_data -= recv_data;
                    }

                    if (IsExistRetValue) // 반환값이 있다면
                    {
                        IsExistRetValue = false;
                        m_receivedBuff = packetHeader;
                        waitHandle.Set();
                    }
                    else
                        OnClientInfo(ph, extraData);

                }
                catch (SocketException e)
                {
                    if (e.ErrorCode == 10035 // 서버 타임아웃 요청
                        || e.ErrorCode == 10060 // 서버 응답 없음
                        || e.ErrorCode == 10054) //현재 연결은 원격 호스트에 의해 강제로 끊겼습니다
                    {

                        //m_receivedClientInfo = new ClientInfo();
                        //m_receivedClientInfo.Command = CommandEnum.ERROR;
                        //if (m_receivedClientInfo.Status == null)
                        //    m_receivedClientInfo.Status = new MsgStatus();
                        //m_receivedClientInfo.Status.IsException = true;
                        //m_receivedClientInfo.Status.ErrorMessage = e.Message;

                        Close();
                    }
                    else
                    {
                        //RetrySendMessage(e.Message);
                    }
                    //log.Error(e.Message);
                }
                catch (ObjectDisposedException oex)
                {
                    // 삭제된 개체에 액세스할 수 없습니다. 개체 이름: 'System.Net.Sockets.Socket'                 
                    //log.Error(oex.Message);
                }
                catch (InvalidOperationException e)
                {
                    //log.Error(e.Message);
                }
                catch (System.Xml.XmlException xex)
                {
                    //log.Error(xex.Message);
                }
                catch (ThreadAbortException ex)
                {
                    // 스레드가 최적화 되었습니다.
                }
                catch (Exception ex)
                {
                    //log.Error(ex.Message);
                }
                finally
                {

                }
            }
        }

        private void OnClientInfo(PACKET_HEADER ph, byte[] extraData)
        {
            if (onSocketReceive == null)
                return;
            SocketReceivedInfoEvent eventinfo = new SocketReceivedInfoEvent();
            eventinfo.PacketHeader = ph;
            eventinfo.ExtraData = extraData;
            if (onSocketReceive != null)
                onSocketReceive(this, eventinfo);

        }


        public bool IsConnected
        {
            get
            {
                if (m_clientSocket == null)
                    return false;

                return m_clientSocket.Connected;
            }
        }

        /// <summary>
        /// 통신 명령어
        /// </summary>
        public enum CMD : byte
        {
            //Terminal Commands
            NOTIFY_LOGON = 0x01,
            NOTIFY_LOGOFF = 0x02,
            SEND_CONFIG = 0x03,	// N/A (Protocol v2.x)
            SEND_TERMINAL_CONFIG_CHANGE = 0x04,// N/A
            SEND_CONFIG_EX = 0x05,
            REGISTER_CARDNUMBER = 0x06,
            REQUEST_CARDNUMBER = 0x07,
            SEND_TIMESET = 0x08,
            SEND_TIMEREQUIRE = 0x09,
            NOTIFY_STATUS = 0x0A,
            TERMINAL_LOCK_CONTROL = 0x0B,
            /// <summary>
            /// 출입문 제어
            /// </summary>
            SEND_OPENDOOR = 0x0C,
            REQUEST_TERMINAL_INFO = 0x0D,	// Using UDP
            MOBILE_LOGON_TO_TERMINAL = 0x0E,
            REQUEST_CERTIFYTYPE = 0x10,
            NOTIFY_RESULT = 0x11,
            NOTIFY_CERTIFIED_RESULT_1 = 0x12,	// N/A (Protocol v2.x)
            NOTIFY_CERTIFIED_RESULT_2 = 0x13,
            NOTIFY_PEOPLE_COUNT = 0x14,
            NOTIFY_ACCESSLOG1 = 0x15,	// N/A (Protocol v2.x)
            NOTIFY_ACCESSLOG2 = 0x16,
            NOTIFY_AUDITLOG = 0x17,
            REQUEST_PASSBACK_STATUS = 0x1A,
            REQUEST_AUTH_METHOD = 0x1B,
            REQUEST_SERVER_AUTH = 0x1C,
            SEND_FW = 0x20,
            REQUEST_FWVERSION = 0x21,
            RECEIVE_FP_IMAGE1 = 0x22,
            RECEIVE_FP_IMAGE2 = 0x23,
            VOIP_CONFIGURATION = 0x24,
            SEND_USER = 0x25,
            /// <summary>
            /// 사용자 다운로드
            /// </summary>
            SEND_USER3 = 0x27,
            MOBILE_APP_USER = 0x28,
            USER_AUTO_UPLOAD = 0x2a,
            /// <summary>
            /// 제록스 커스터마이징
            /// </summary>
            USER_AUTO_UPLOAD2 = 0x2b,
            /// <summary>
            /// 사용자의 얼굴 데이터를 보낸다.
            /// </summary>
            SEND_USER3_FACE = 0x2c,
            /// <summary>
            /// 얼굴등록 단말기로 등록 과정 시작을 알린다.
            /// </summary>
            SEND_FACE_REG = 0x2d,

            REQUEST_USERDOWN = 0x31,
            SEND_MEALCONFIG = 0x33,
            REQUEST_MEAL_DATA = 0x34,
            /// <summary>
            /// 신세계 식수 전용
            /// </summary>
            REQUEST_MEAL_USER = 0x35,
            SEND_CARDLAYOUT = 0x40,
            WIEGAND_FORMAT = 0x41,
            SEND_ACCESSINFO = 0x42,
            SEND_ACCESS_SCHEDULE = 0x43,
            /// <summary>
            /// N/A (0x43으로 대체됨)
            /// </summary>
            SEND_GROUPSHIFT = 0x44,
            /// <summary>
            /// smart-i와 iUNIS간 특징점 획득 (UNIS에서는 사용안함)
            /// </summary>
            GET_TEMPLATE_FROM_TERMINAL = 0x45,
            /// <summary>
            /// Using APP
            /// </summary>
            SEND_WIFI_CONFIG = 0x46,
            DDNS_CONFIG = 0x47,
            SEND_PRIVATE_NOTICE = 0x53,
            SEND_ALL_NOTICE = 0x54,
            USER_FILE_DOWNLOAD = 0x55,
            NOTIFY_SENSING_DEVICE = 0x60,
            NOTIFY_EMERGENCY = 0x61,
            SET_EMERGENCY = 0x62,
            SEND_SIREN = 0x52,
            BYPASS_TO_IBOX = 0x69,
            SET_IBOX_INFO = 0x71,
            SET_MCP040 = 0x75,
            WORKING_TIME = 0xB0,
            WIFI = 0xB6,
            RECEIVE_DEBUG_LOG = 0xF5,

            // Client Command
            REQUEST_CLIENTLOGON = 0xC1,
            /// <summary>
            /// disconnected server
            /// </summary>
            NOTIFY_CLIENTLOGOFF = 0xC2,
            /// <summary>
            /// N/A (REQUEST_TERMINALLIST_2로 대체죔)
            /// </summary>
            REQUEST_TERMINALLIST = 0xC3,
            REQUEST_CLIENTLIST = 0XC4,
            BROADCAST_CLIENT_ONOFF = 0XC5,
            REQUEST_TERMINALLIST_2 = 0xC6,
            REQUEST_CLIENTLIST_2 = 0XC7,
            REQUEST_BLANKID = 0XC8,
            WORK_LOG_UPLOAD = 0xC9,
            NOTIFY_TERMINAL_STATE = 0xCA,
            NOTIFY_ACU_STATE = 0xCB,
            NOTIFY_ACU_ALARM = 0xCC,
            NOTIFY_TO_CLIENT = 0xCD,
            /// <summary>
            /// 데이터베이스 정보 변경
            /// </summary>
            DATABASE_CONFIG = 0xCE,
            /// <summary>
            /// 서버 서비스 제어
            /// </summary>
            SERVICE_CONTROL = 0xCF,

            BROADCAST_SYNCH_DATA = 0xD0,
            REQUEST_PICTURE = 0xD5,
            SEND_USBACCESSLOG = 0xD6,
            SEND_ACCESSLOG = 0xD7,
            REQUEST_DEVICE_DISCOVERY = 0xD8,
            CUSTOMIZE_1 = 0xE1,
            CUSTOMIZE_2 = 0xE2,
            CUSTOMIZE_3 = 0xE3,
            TEST_COMMAND = 0xFF,

            // Russia KeyBox
            REQUEST_KEYBOX_STATUS = 0xA1,
            NOTIFY_KEYBOX_STATUS = 0xA2,
            SEND_KEY_INFO = 0xA4,
            NOTIFY_KEYBOX_ALARM = 0xA5,
            REQUEST_KEY_INFO = 0xA6,
            CONFIRM_KEY_USE = 0xA7,

        }
    }
}

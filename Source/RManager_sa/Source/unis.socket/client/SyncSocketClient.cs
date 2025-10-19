using System;
using System.Text;
using System.Net.Sockets;
using System.Threading;
using unis.datamodel;
using System.Net;
using unis.common;
using unis.common.converter;
//using unis.common.converter;

namespace unis.socket.client
{
    /// <summary>
    /// 동기식 소켓 클라이언트 (TcpClient)
    /// </summary>
    public class SyncSocketClient : AbstractClient
    {
        //protected static readonly log4net.ILog log = log4net.LogManager.GetLogger("socket");
        private LogManager log = new common.LogManager(LogType.Socket);

        //public event EventHandler<SocketReceivedInfoEvent> onClientInfo;

        private static readonly object syncLock = new object();

        /// <summary>
        /// 데이터 받기중
        /// </summary>
        //private bool m_isWaiting = true;
        private Thread receiveThread = null;
        private AutoResetEvent waitHandle = new AutoResetEvent(false);

        public bool IsExistRetValue { get; set; }

        public SyncSocketClient()
        {
            m_clientSocket = new Socket(AddressFamily.InterNetwork, System.Net.Sockets.SocketType.Stream, ProtocolType.Tcp);
        }


        public override bool Connect(string ip, int port)
        {
            base.Connect(ip, port);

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

        public override void Disconnect()
        {
            try
            {
                if (m_clientSocket != null)
                {
                    if (m_clientSocket.Connected)
                    {
                        m_clientSocket.Disconnect(false);
                    }

                    m_clientSocket.Close();
                }
                    
                receiveThread.Abort();   // 쓰레드 중지
            }
            catch { }
            finally
            {
                m_clientSocket = null;
                receiveThread = null;
            }
        }

        public override void Close()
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

        public override void SendMessage(string message)
        {
            SendMessage(Encoding.Default.GetBytes(message), false);
        }

        public override void SendMessage(string message, byte[] exSendBuffer)
        {
            SendMessage(Encoding.Default.GetBytes(message), exSendBuffer, false);
        }

        public override byte[] SendMessage(byte[] buff, bool isExistRetValue)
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
                    IsExistRetValue = isExistRetValue;
                    if (IsExistRetValue)
                        waitHandle.WaitOne(SocketManager.SocketTimeout);
                }

                return m_receivedBuff;
            }
        }

        public override byte[] SendMessage(byte[] buff, byte[] exSendBuffer, bool isExistRetValue)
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
                    if (exSendBuffer.Length > 0)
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
                        waitHandle.WaitOne(SocketManager.SocketTimeout);
                }
                return m_receivedBuff;
            }
        }

        public override byte[] SendMessage(byte[] buff, byte[] exSendBuffer, int exLen, bool isExistRetValue)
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
                        waitHandle.WaitOne(SocketManager.SocketTimeout);
                }
                return m_receivedBuff;
            }
        }

        public override void Receive()
        {
            while (true)
            {
                try
                {
                    int total = 0;
                    int size = 0;
                    int left_data = 0;
                    int recv_data = 0;

                    byte[] packetHeader = new byte[SocketManager.PacketHeadSize];
                    recv_data = m_clientSocket.Receive(packetHeader, 0, SocketManager.PacketHeadSize, SocketFlags.None);

                    PACKET_HEADER ph = new PACKET_HEADER();
                    ByteToStruct(packetHeader, ph);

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
                    //log.Error(e.Message); 로그가 너무 많이 쌓여..;;
                }
                catch (ObjectDisposedException oex)
                {
                    // 삭제된 개체에 액세스할 수 없습니다. 개체 이름: 'System.Net.Sockets.Socket'                 
                    log.Error(oex.Message);
                }
                catch (InvalidOperationException e)
                {
                    log.Error(e.Message);
                }
                catch (System.Xml.XmlException xex)
                {
                    log.Error(xex.Message);
                }
                catch (ThreadAbortException)
                {
                    // 스레드가 최적화 되었습니다.
                }
                catch (Exception ex)
                {
                    log.Error(ex.Message);
                }
                finally
                {

                }
            }
        }




        public override bool IsConnected
        {
            get
            {
                if (m_clientSocket == null)
                    return false;

                return m_clientSocket.Connected;
            }
        }

        //private void RetrySendMessage(string errorMsg)
        //{
        //    if (m_retrySendCount < 6)
        //    {
        //        SendMessage(m_lastSendMessage);
        //        m_retrySendCount++;
        //    }
        //    else
        //    {
        //        //m_receivedClientInfo = new ClientInfo();
        //        //m_receivedClientInfo.Command = CommandEnum.ERROR;
        //        //m_receivedClientInfo.Status = new MsgStatus();
        //        //m_receivedClientInfo.Status.IsException = true;
        //        //m_receivedClientInfo.Status.ErrorMessage = errorMsg;
        //    }
        //}
    }
}

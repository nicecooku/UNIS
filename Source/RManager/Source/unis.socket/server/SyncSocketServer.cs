using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;
using System.Threading;
using System.Net;
using unis.datamodel;
using unis.common;
//using unis.common;

namespace unis.socket.server
{
    public class SyncSocketServer : ISocketServer
    {
        //protected static readonly log4net.ILog log = log4net.LogManager.GetLogger("socket");
        private LogManager log = new common.LogManager(LogType.Socket);

        public event EventHandler<SocketReceivedInfoEvent> onClientInfo;
        delegate void ReceivedEventDelegate(ClientInfo info);

        private readonly string m_startStr = "<?xml version=\"1.0\" encoding=\"utf-8\"?>";
        private readonly string m_endStr = "</ClientInfo>";

        public string ID { get; set; }
        public string IPAddress { get; set; }
        public Socket clientSocket { get; set; }
        public ClientInfo m_clientinfo { get; set; }
        public DateTime ConnectionTime { get; set; }
        public DateTime LastReceivedTime { get; set; } // 지정된time동안 한번도 받지 않으면 소켓 제거됨

        private readonly object _syncLock = new object();
        protected Thread serverThread = null;

        private static AutoResetEvent m_waitHandle = new AutoResetEvent(false);
        private static string m_srGuid = null;
        private ClientInfo m_receivedinfo = null;


        public SyncSocketServer(Socket soc, ClientInfo info/*, IServerManager server*/)
        {
            clientSocket = soc;
            //clientSocket.SendTimeout = 1000 * 10;  // 서버에서는 계속 기다려야 한다.
            //clientSocket.ReceiveTimeout = 1000 * 10;

            this.m_clientinfo = info;
            this.ConnectionTime = DateTime.Now;
            this.LastReceivedTime = DateTime.Now;

            Start();
        }


        public void Start()
        {
            serverThread = new Thread(new ThreadStart(Receive));
            serverThread.IsBackground = true;
            serverThread.Start();
        }

        public bool SendMessage(string msg)
        {
            try
            {
                lock (_syncLock)
                {
                    byte[] byteSendMsg = new byte[msg.Length];
                    byteSendMsg = Encoding.UTF8.GetBytes(msg);

                    if (clientSocket != null && clientSocket.Connected)
                    {
                        #region Create Packet header
                        // Create Packet Header 
                        byte[] sendBuffer = CreatePacket(byteSendMsg);
                        // End
                        #endregion

                        int total = 0;
                        int size = sendBuffer.Length;
                        int left_data = size;
                        int send_data = 0;

                        while (total < size)
                        {
                            send_data = clientSocket.Send(sendBuffer, total, left_data, SocketFlags.None);
                            total += send_data;
                            left_data -= send_data;
                        }
                        return true;
                    }
                }
            }
            catch { }
            return false;
        }

        public bool SendMessage(string message, byte[] exSendBuffer)
        {
            try
            {
                lock (_syncLock)
                {
                    byte[] byteSendMsg = new byte[message.Length];
                    byteSendMsg = Encoding.UTF8.GetBytes(message);

                    if (clientSocket != null && clientSocket.Connected)
                    {
                        #region Create Packet header
                        // Create Packet Header 

                        byte[] sendBuffer = CreatePacket(byteSendMsg);

                        //int index = 0;
                        //byte[] sendBuffer = new byte[4 + 4 + byteSendMsg.Length + 5]; // STX[4] + DATALEN[4] + DATA +ETX[5]
                        //sendBuffer[index++] = 121; // stx
                        //sendBuffer[index++] = 111;
                        //sendBuffer[index++] = 110;
                        //sendBuffer[index++] = 103;

                        //byte[] tempBuffer = BitConverter.GetBytes((int)byteSendMsg.Length); // data lenth

                        //sendBuffer[index++] = tempBuffer[0];
                        //sendBuffer[index++] = tempBuffer[1];
                        //sendBuffer[index++] = tempBuffer[2];
                        //sendBuffer[index++] = tempBuffer[3];

                        //for (int i = 0; i < byteSendMsg.Length; i++) // data
                        //{
                        //    sendBuffer[index++] = byteSendMsg[i];
                        //}

                        //sendBuffer[index++] = 99; // etx
                        //sendBuffer[index++] = 104;
                        //sendBuffer[index++] = 101;
                        //sendBuffer[index++] = 111;
                        //sendBuffer[index++] = 110;
                        // End
                        #endregion


                        int total = 0;
                        int size = sendBuffer.Length;
                        int left_data = size;
                        int send_data = 0;

                        while (total < size)
                        {
                            send_data = clientSocket.Send(sendBuffer, total, left_data, SocketFlags.None);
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
                                send_data = clientSocket.Send(exSendBuffer, total, left_data, SocketFlags.None);
                                total += send_data;
                                left_data -= send_data;
                            }
                        }
                    }
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public ClientInfo SendAndReceiveMessage(string msg, string guid)
        {
            ClientInfo returninfo = null;

            try
            {
                lock (_syncLock)
                {
                    m_srGuid = guid;

                    byte[] byteSendMsg = new byte[msg.Length];
                    byteSendMsg = Encoding.UTF8.GetBytes(msg);

                    if (clientSocket != null && clientSocket.Connected)
                    {
                        #region Create Packet header
                        // Create Packet Header 
                        byte[] sendBuffer = CreatePacket(byteSendMsg);
                        // End
                        #endregion


                        int total = 0;
                        int size = sendBuffer.Length;
                        int left_data = size;
                        int send_data = 0;

                        while (total < size)
                        {
                            send_data = clientSocket.Send(sendBuffer, total, left_data, SocketFlags.None);
                            total += send_data;
                            left_data -= send_data;
                        }

                        m_waitHandle.WaitOne(SocketManager.SocketTimeout);
                        returninfo = m_receivedinfo;
                        return returninfo;
                    }
                }
            }
            catch { }

            return returninfo;
        }

        private static byte[] CreatePacket(byte[] byteSendMsg)
        {
            int index = 0;
            byte[] sendBuffer = new byte[4 + 4 + byteSendMsg.Length + 5]; // STX[4] + DATALEN[4] + DATA +ETX[5]
            sendBuffer[index++] = 121; // stx
            sendBuffer[index++] = 111;
            sendBuffer[index++] = 110;
            sendBuffer[index++] = 103;

            byte[] tempBuffer = BitConverter.GetBytes((int)byteSendMsg.Length); // data lenth

            sendBuffer[index++] = tempBuffer[0];
            sendBuffer[index++] = tempBuffer[1];
            sendBuffer[index++] = tempBuffer[2];
            sendBuffer[index++] = tempBuffer[3];

            for (int i = 0; i < byteSendMsg.Length; i++) // data
            {
                sendBuffer[index++] = byteSendMsg[i];
            }

            sendBuffer[index++] = 99; // etx
            sendBuffer[index++] = 104;
            sendBuffer[index++] = 101;
            sendBuffer[index++] = 111;
            sendBuffer[index++] = 110;
            return sendBuffer;
        }

        private void Receive()
        {
            while (true)
            {
                try
                {
                    int total = 0;
                    int size = 0;
                    int left_data = 0;
                    int recv_data = 0;

                    // 수신할 데이터 크기 알아내기   
                    byte[] data_stx = new byte[4];
                    recv_data = clientSocket.Receive(data_stx, 0, 4, SocketFlags.None);
                    byte[] data_size = new byte[4];
                    recv_data = clientSocket.Receive(data_size, 0, 4, SocketFlags.None);

                    size = BitConverter.ToInt32(data_size, 0);
                    left_data = size;
                    byte[] data = new byte[size];
                    // 서버에서 전송한 실제 데이터 수신
                    while (total < size)
                    {
                        recv_data = clientSocket.Receive(data, total, left_data, SocketFlags.None);
                        if (recv_data == 0) break;
                        total += recv_data;
                        left_data -= recv_data;
                    }
                    byte[] data_etx = new byte[5];
                    recv_data = clientSocket.Receive(data_etx, 0, 5, SocketFlags.None);

                    if (Encoding.UTF8.GetString(data_stx, 0, 4) == "yong" && Encoding.UTF8.GetString(data_etx, 0, 5) == "cheon")
                    {
                        string strReceivedMsg = Encoding.UTF8.GetString(data, 0, size);
                        if (strReceivedMsg.Length >= m_startStr.Length && strReceivedMsg.Remove(m_startStr.Length) == m_startStr)
                        {
                            int nEndPoint = strReceivedMsg.IndexOf(m_endStr);
                            if (nEndPoint > 0)
                            {
                                //ClientInfo info = XmlManager.XmlDeserialize(strReceivedMsg, typeof(ClientInfo)) as ClientInfo;
                                //if (info.Command == CommandEnum.IMAGE && (info.Databaseinfo.queryType == QueryTypeEnum.DB_INSERTIMAGE || info.Databaseinfo.queryType == QueryTypeEnum.DB_UPDATEIMAGE))
                                //{
                                //    total = 0;
                                //    size = 0;
                                //    left_data = 0;
                                //    recv_data = 0;

                                //    size = info.Databaseinfo.TotalCount;
                                //    left_data = size;
                                //    byte[] exData = new byte[size];
                                //    // 서버에서 전송한 실제 데이터 수신
                                //    while (total < size)
                                //    {
                                //        recv_data = clientSocket.Receive(exData, total, left_data, SocketFlags.None);
                                //        if (recv_data == 0) break;
                                //        total += recv_data;
                                //        left_data -= recv_data;
                                //    }
                                //    info.Databaseinfo.dbRows[0].Add("B_FileData", exData, ColumnType.IMAGE);
                                //}

                                //if (info.Status != null && info.Status.Guid == m_srGuid)  // 요청된 이미지 가져옴
                                //{
                                //    m_receivedinfo = info;
                                //    m_waitHandle.Set();
                                //}
                                //else
                                //    ProcessClientinfo(info);

                            }
                        }
                    }
                }
                catch (NullReferenceException)
                {
                }
                catch (SocketException ex)
                {
                    if (ex.ErrorCode == 10053       // 현재 연결은 사용자의 호스트 시스템의 소프트웨어의 의해 중단되었습니다
                        || ex.ErrorCode == 10054    // 현재 연결은 원격 호스트에 의해 강제로 끊겼습니다
                        || ex.ErrorCode == 10057)   // 소켓이 연결되어 있지 않거나 Sendto 호출을 사용하여 데이터그램 소켓에 보내는 경우에 주소가 제공되지 않아서 데이터를 보내거나 받도록 요청할 수 없습니다
                    {
                        ProcessLogoff();
                        Close();
                    }
                    else
                        log.Error(ExtractExceptionMsg(ex));
                }
                catch (ThreadAbortException)
                {
                    // thread 강제 중지로 인한 오류
                }
                catch (Exception ex)
                {
                    log.Error(ExtractExceptionMsg(ex));
                }
            }
        }

        private void ProcessClientinfo(ClientInfo info)
        {
            LastReceivedTime = DateTime.Now;

            SocketReceivedInfoEvent e = new SocketReceivedInfoEvent();
            //e.Info = info;
            if (onClientInfo != null)
                onClientInfo(this, e);
        }

        private void ProcessLogoff()
        {
            //SocketReceivedInfoEvent e = new SocketReceivedInfoEvent();
            //e.Info = new ClientInfo();
            //e.Info = this.m_clientinfo;
            //e.Info.Command = CommandEnum.DISCONNECT;
            //if (null != onClientInfo)
            //    onClientInfo(this, e);
        }

        public bool Connected
        {
            get
            {
                return clientSocket.Connected;
            }
        }

        public void Close()
        {
            try
            {
                if (null != clientSocket)
                {
                    if (clientSocket.Connected)
                        clientSocket.Disconnect(true);  // Listener 중지
                    //clientSocket.Close();  // Listener 중지
                    clientSocket = null;

                    serverThread.Abort();   // 쓰레드 중지
                }
            }
            catch (ThreadAbortException) { }
            catch (Exception ex)
            {
                log.Error(ExtractExceptionMsg(ex));
            }
            finally
            {
                clientSocket = null;
                serverThread = null;

            }
        }

        private string ExtractExceptionMsg(Exception ex)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(ex.Message);
                sb.Append(Environment.NewLine);

                for (Exception exp = ex.InnerException; exp != null; exp = exp.InnerException == null ? null : exp.InnerException)
                {
                    sb.Append("-> InnerException : ");
                    sb.Append(exp.Message);
                    sb.Append(Environment.NewLine);
                }
                sb.Append("-> StackTrace : ");
                sb.Append(ex.StackTrace);

                return sb.ToString();
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}

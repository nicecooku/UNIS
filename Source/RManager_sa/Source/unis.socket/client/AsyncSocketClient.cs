using System;
using System.Text;
using System.Net.Sockets;
using System.Net;
using unis.datamodel;

namespace unis.socket.client
{
    /// <summary>
    /// 비동기식 소켓 클라이언트
    /// </summary>
    public class AsyncSocketClient : AbstractClient
    {
        delegate void ReceiveCallBackDelegate(ClientInfo clientInfo);

        private readonly object syncLock = new object();

        //private string m_receivedTempStr = "";


        public AsyncSocketClient()
        {
            m_clientSocket = null;
            m_lastReceivedTime = DateTime.Now;
        }

        #region IClient 멤버

        public override bool Connect(string ip, int port)
        {
            base.Connect(ip, port);

            m_ip = ip;
            m_port = port;

            IPAddress ipServer = IPAddress.Parse(m_ip);
            try
            {
                Socket client = new Socket(AddressFamily.InterNetwork, System.Net.Sockets.SocketType.Stream, ProtocolType.Tcp);
                IPEndPoint remoteEP = new IPEndPoint(ipServer, m_port);
                client.BeginConnect(remoteEP, new AsyncCallback(OnConnectCallback), client);
            }
            catch (InvalidOperationException)
            {
                try
                {

                    IPEndPoint remoteEP = new IPEndPoint(ipServer, m_port);
                    Socket client = new Socket(AddressFamily.InterNetwork, System.Net.Sockets.SocketType.Stream, ProtocolType.Tcp);

                    client.BeginConnect(remoteEP, new AsyncCallback(OnConnectCallback), client);

                }
                catch
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }

            return true;

        }

        /// <summary>
        /// 연결 요청 처리 콜백 함수
        /// </summary>
        /// <param name="ar"></param>
        private void OnConnectCallback(IAsyncResult ar)
        {
            try
            {
                Socket client = (Socket)ar.AsyncState;

                // 보류 중인 연결을 완성한다.
                client.EndConnect(ar);

                m_clientSocket = client;

                //m_clientSocket.SendTimeout = 1000 * 10; //  20초
                //m_clientSocket.ReceiveTimeout = 1000 * 10; //  20초


                // 연결에 성공하였다면, 데이터 수신을 대기한다.
                Receive();

                // 연결 성공 이벤트를 날린다.
            }
            catch { }
        }

        /// <summary>
        /// 데이터 수신을 비동기적으로 처리
        /// </summary>
        public override void Receive()
        {
            if (m_clientSocket != null && m_clientSocket.Connected)
            {
                try
                {
                    StateObject so = new StateObject(m_clientSocket);
                    so.Worker.BeginReceive(so.Buffer, 0, so.BufferSize, SocketFlags.None, new AsyncCallback(CallBack_ReceiveMsg), so);

                }
                catch { }
            }
        }

        /// <summary>
        /// 데이터 수신 처리 콜백 함수
        /// </summary>
        /// <param name="ar"></param>
        private void CallBack_ReceiveMsg(IAsyncResult ar)
        {
            ClientInfo clientInfo = null;

            try
            {
                StateObject so = (StateObject)ar.AsyncState;
                Socket client = so.Worker;

                //byte[] receivedBytes = (byte[])ar.AsyncState;

                if (m_clientSocket == null || !m_clientSocket.Connected) return;
                //int intSize = m_clientSocket.EndReceive(ar);
                int intSize = client.EndReceive(ar);
                if (intSize > 0)
                {

                }
                else
                {
                    Close();
                }
                Receive();

            }
            catch (SocketException e)
            {
                if (e.ErrorCode == 995)
                {

                }
                else if (e.ErrorCode == 10048)
                {
                }
                else if (e.ErrorCode == 10054)
                {
                    Disconnect();
                }
            }
            catch (ObjectDisposedException oex)
            {
                // 삭제된 개체에 액세스할 수 없습니다. 개체 이름: 'System.Net.Sockets.Socket'
                SendErrorMessage(oex.Message);
            }
            catch (InvalidOperationException iex)
            {
                //m_receivedTempStr = null;
                //RetrySendMessage(iex.Message);
            }
            catch (System.Xml.XmlException xex)
            {
                //m_receivedTempStr = null;
                //RetrySendMessage(xex.Message);
            }
            catch (Exception ex)
            {
                SendErrorMessage(ex.Message);
                // disconnection?
                //DisConnect();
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
        //        //ServerInfoEvent ce = new ServerInfoEvent();
        //        //ce.clientInfo = new ClientInfo();
        //        //ce.clientInfo.Command = CommandEnum.ERROR;
        //        //ce.clientInfo.Status = new MsgStatus();
        //        //ce.clientInfo.Status.ErrorMessage = errorMsg;
        //        //OnUserInfo(ce);
        //    }
        //}



        public override void Disconnect()
        {
            if (null != m_clientSocket)
            {
                if (m_clientSocket.Connected)
                {
                    m_clientSocket.Disconnect(false);
                    m_clientSocket = null;
                }
            }
        }

        public override void Close()
        {
            if (m_clientSocket != null)
            {
                Socket client = m_clientSocket;
                client.Shutdown(SocketShutdown.Both);
                client.BeginDisconnect(false, new AsyncCallback(OnCloseCallBack), client);
            }
        }

        /// <summary>
        /// 소켓 연결 종료를 처리하는 콜백 함수
        /// </summary>
        /// <param name="ar"></param>
        private void OnCloseCallBack(IAsyncResult ar)
        {
            try
            {
                Socket client = (Socket)ar.AsyncState;

                client.EndDisconnect(ar);
                client.Close();
            }
            catch { }
        }

        #endregion

        public override void SendMessage(string message)
        {
            lock (syncLock)
            {
                try
                {
                    //m_lastSendMessage = message;
                    //m_receivedTempStr = "";

                    byte[] byteSendMsg = new byte[message.Length];


                    byteSendMsg = Encoding.UTF8.GetBytes(message);

                    #region Create Packet header
                    // Create Packet Header 
                    //byte[] sendBuffer = new byte[4 + 1 + 2 + byteSendMsg.Length + 5]; // STX[4] + DATALEN[2] + DATA +ETX[5]
                    //sendBuffer[0] = 121; // stx
                    //sendBuffer[1] = 111;
                    //sendBuffer[2] = 110;
                    //sendBuffer[3] = 103;

                    //byte[] tempBuffer = BitConverter.GetBytes((short)byteSendMsg.Length); // data lenth
                    //sendBuffer[4] = tempBuffer[0];
                    //sendBuffer[5] = tempBuffer[1];

                    //for (int i = 0; i < byteSendMsg.Length; i++) // data
                    //{
                    //    sendBuffer[4 + 2 + i] = byteSendMsg[i];
                    //}

                    //sendBuffer[4 + 2 + byteSendMsg.Length + 0] = 99; // etx
                    //sendBuffer[4 + 2 + byteSendMsg.Length + 1] = 103;
                    //sendBuffer[4 + 2 + byteSendMsg.Length + 2] = 100;
                    //sendBuffer[4 + 2 + byteSendMsg.Length + 3] = 111;
                    //sendBuffer[4 + 2 + byteSendMsg.Length + 4] = 110;
                    // End
                    #endregion

                    if (!m_clientSocket.Connected)
                        Connect(m_ip, m_port);

                    Socket client = m_clientSocket;
                    client.BeginSend(byteSendMsg, 0, byteSendMsg.Length, SocketFlags.None, new AsyncCallback(CallBack_SendMsg), client);
                    //m_clientSocket.BeginSend(sendBuffer, 0, sendBuffer.Length, SocketFlags.None, new AsyncCallback(CallBack_SendMsg), sendBuffer);
                }

                catch (Exception)
                {
                    throw;
                }
            }
        }

        public override void SendMessage(string message, byte[] exinfo)
        {
            lock (syncLock)
            {
                try
                {
                    //m_lastSendMessage = message;
                    //m_receivedTempStr = "";

                    byte[] byteSendMsg = new byte[message.Length];


                    byteSendMsg = Encoding.UTF8.GetBytes(message);

                    #region Create Packet header
                    // Create Packet Header 
                    //byte[] sendBuffer = new byte[4 + 1 + 2 + byteSendMsg.Length + 5]; // STX[4] + DATALEN[2] + DATA +ETX[5]
                    //sendBuffer[0] = 121; // stx
                    //sendBuffer[1] = 111;
                    //sendBuffer[2] = 110;
                    //sendBuffer[3] = 103;

                    //byte[] tempBuffer = BitConverter.GetBytes((short)byteSendMsg.Length); // data lenth
                    //sendBuffer[4] = tempBuffer[0];
                    //sendBuffer[5] = tempBuffer[1];

                    //for (int i = 0; i < byteSendMsg.Length; i++) // data
                    //{
                    //    sendBuffer[4 + 2 + i] = byteSendMsg[i];
                    //}

                    //sendBuffer[4 + 2 + byteSendMsg.Length + 0] = 99; // etx
                    //sendBuffer[4 + 2 + byteSendMsg.Length + 1] = 103;
                    //sendBuffer[4 + 2 + byteSendMsg.Length + 2] = 100;
                    //sendBuffer[4 + 2 + byteSendMsg.Length + 3] = 111;
                    //sendBuffer[4 + 2 + byteSendMsg.Length + 4] = 110;
                    // End
                    #endregion

                    if (!m_clientSocket.Connected)
                        Connect(m_ip, m_port);

                    Socket client = m_clientSocket;
                    client.BeginSend(byteSendMsg, 0, byteSendMsg.Length, SocketFlags.None, new AsyncCallback(CallBack_SendMsg), client);
                    client.BeginSend(exinfo, 0, exinfo.Length, SocketFlags.None, new AsyncCallback(CallBack_SendMsg), client);
                    //m_clientSocket.BeginSend(sendBuffer, 0, sendBuffer.Length, SocketFlags.None, new AsyncCallback(CallBack_SendMsg), sendBuffer);
                }

                catch (Exception)
                {
                    throw;
                }
            }
        }

        public override byte[] SendMessage(byte[] info, bool isExistRetValue)
        {
            lock (syncLock)
            {
                if (!m_clientSocket.Connected)
                    Connect(m_ip, m_port);

                Socket client = m_clientSocket;
                client.BeginSend(info, 0, info.Length, SocketFlags.None, new AsyncCallback(CallBack_SendMsg), client);
                return m_receivedBuff;
            }
        }

        public override byte[] SendMessage(byte[] info, byte[] exinfo, bool isExistRetValue)
        {
            lock (syncLock)
            {
                if (!m_clientSocket.Connected)
                    Connect(m_ip, m_port);

                Socket client = m_clientSocket;
                client.BeginSend(info, 0, info.Length, SocketFlags.None, new AsyncCallback(CallBack_SendMsg), client);
                client.BeginSend(exinfo, 0, exinfo.Length, SocketFlags.None, new AsyncCallback(CallBack_SendMsg), client);
                return m_receivedBuff;
            }
        }

        public override byte[] SendMessage(byte[] info, byte[] exinfo, int exLen, bool isExistRetValue)
        {
            lock (syncLock)
            {
                if (!m_clientSocket.Connected)
                    Connect(m_ip, m_port);

                Socket client = m_clientSocket;
                client.BeginSend(info, 0, info.Length, SocketFlags.None, new AsyncCallback(CallBack_SendMsg), client);
                client.BeginSend(exinfo, 0, exLen, SocketFlags.None, new AsyncCallback(CallBack_SendMsg), client);
                return m_receivedBuff;
            }
        }

        private void CallBack_SendMsg(IAsyncResult ar)
        {
            try
            {
                Socket client = (Socket)ar.AsyncState;
                int bytesSent = client.EndSend(ar);
                if (bytesSent == 0)
                {
                    Close();
                }
                else
                {
                    //Receive();
                }
            }
            catch
            {
                Close();
            }
        }

        public override bool IsConnected
        {
            get
            {
                try
                {
                    if (m_clientSocket == null)
                        return false;
                    return m_clientSocket.Connected;
                }
                catch (Exception) { return false; }
            }
        }
    }
}

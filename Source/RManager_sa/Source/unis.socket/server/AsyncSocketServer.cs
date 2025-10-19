using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;

using unis.datamodel;
using unis.socket;
using System.Threading;
using unis.common;

namespace unis.socket.server
{
    // http://msdn.microsoft.com/ko-kr/library/fx6588te(v=vs.80).aspx
    // http://blog.naver.com/petjin1004?Redirect=Log&logNo=150028226116

    /// <summary>
    /// 서버에서 실행하는 비동기 방식 소켓 클라이언트
    /// </summary>
    public class AsyncSocketServer : ISocketServer
    {
        //protected static readonly log4net.ILog log = log4net.LogManager.GetLogger("socket");
        private LogManager log = new common.LogManager(LogType.Socket);

        public event EventHandler<SocketReceivedInfoEvent> onClientInfo;

        delegate void ReceivedEventDelegate(ClientInfo info);

        private string m_tempReceivedStr = "";
        private const string m_startStr = "<?xml version=\"1.0\" encoding=\"utf-8\"?>";
        private const string m_endStr = "</ClientInfo>";

        public string ID { get; set; }
        public string IPAddress { get; set; }
        public Socket clientSocket { get; set; }
        public ClientInfo m_clientinfo { get; set; }
        public DateTime ConnectionTime { get; set; }
        public DateTime LastReceivedTime { get; set; } // 지정된time동안 한번도 받지 않으면 소켓 제거됨


        private static readonly object syncLock = new object();

        public AsyncSocketServer(Socket soc, ClientInfo info/*, IServerManager server*/)
        {
            clientSocket = soc;
            //clientSocket.SendTimeout = 1000 * 10;
            //clientSocket.ReceiveTimeout = 1000 * 10;

            this.m_clientinfo = info;
            this.ConnectionTime = DateTime.Now;
            this.LastReceivedTime = DateTime.Now;

            Receive();
        }

        private void Receive()
        {
            if (clientSocket == null) return;

            if (clientSocket.Connected)
            {
                try
                {
                    StateObject so = new StateObject(clientSocket);
                    clientSocket.BeginReceive(so.Buffer, 0, so.BufferSize, 0, new AsyncCallback(ReceiveCallBack), so);

                    //byte[] buff = new byte[Global.BufferSize];
                    //clientSocket.BeginReceive(buff, 0, buff.Length, SocketFlags.None, new AsyncCallback(ReceiveCallBack), buff);
                }
                catch { }
                //ReceiveSession session = new ReceiveSession(SessionType.Size, Global.BufferSize);
                //clientSocket.BeginReceive(session.Buffer, session.ReceiveSize, session.Buffer.Length - session.ReceiveSize, System.Net.Sockets.SocketFlags.None, new System.AsyncCallback(this.ReceiveCallBack), session);

            }
        }


        private void ReceiveCallBack(IAsyncResult ar)
        {
            ClientInfo clientInfo = null;

            try
            {
                StateObject so = (StateObject)ar.AsyncState;
                Socket handler = so.Worker;


                int recv = handler.EndReceive(ar);

                //byte[] Ibuff = (byte[])ar.AsyncState;
                //int recv = 0;
                //if (clientSocket != null)
                //    recv = clientSocket.EndReceive(ar);  // 예외가 발생하거나

                if (recv > 0) 
                {
                    //string strReceivedMsg = Encoding.UTF8.GetString(Ibuff, 0, recv);
                    string strReceivedMsg = Encoding.UTF8.GetString(so.Buffer, 0, recv);


                    if (strReceivedMsg.Length >= 38 && strReceivedMsg.Remove(m_startStr.Length) == m_startStr)
                    {
                        int nEndPoint = strReceivedMsg.IndexOf(m_endStr);
                        if (nEndPoint > 0)
                        {
                            string CompletedMessage = null;
                            if (nEndPoint == strReceivedMsg.Length - m_endStr.Length)
                            {
                                CompletedMessage = strReceivedMsg;
                                if (CompletedMessage.IndexOf("POOLING") < 1) m_tempReceivedStr = "";
                            }
                            else
                            {
                                CompletedMessage = strReceivedMsg.Remove(nEndPoint + m_endStr.Length);
                                m_tempReceivedStr = strReceivedMsg.Remove(0, nEndPoint + m_endStr.Length);
                            }

                            //clientInfo = XmlManager.XmlDeserialize(CompletedMessage, typeof(ClientInfo)) as ClientInfo;
                            //ReceivedEventDelegate runDelegate = new ReceivedEventDelegate(ProcessClientinfo);
                            //runDelegate.BeginInvoke(clientInfo, null, null);
                        }
                        else
                        {
                            m_tempReceivedStr = strReceivedMsg;
                        }
                    }
                    else
                    {
                        //if (!string.IsNullOrEmpty(strReceivedMsg))
                        m_tempReceivedStr += strReceivedMsg;
                        int nEndPoint = m_tempReceivedStr.IndexOf(m_endStr);
                        if (nEndPoint > 0)
                        {
                            string CompletedMessage = null;
                            if (nEndPoint == m_tempReceivedStr.Length - m_endStr.Length)
                            {
                                CompletedMessage = m_tempReceivedStr;
                                if (CompletedMessage.IndexOf("POOLING") < 1) m_tempReceivedStr = "";
                            }
                            else
                            {                                
                                CompletedMessage = m_tempReceivedStr.Remove(nEndPoint + m_endStr.Length);
                                m_tempReceivedStr = m_tempReceivedStr.Remove(0, nEndPoint + m_endStr.Length); //수정할 것 두번 합침
                            }
                            //clientInfo = XmlManager.XmlDeserialize(CompletedMessage, typeof(ClientInfo)) as ClientInfo;
                            //ReceivedEventDelegate runDelegate = new ReceivedEventDelegate(ProcessClientinfo);
                            //runDelegate.BeginInvoke(clientInfo, null, null);
                        }
                    }
                }

                Receive();
            }
            catch (NullReferenceException ex)
            {
                log.Error(ExtractExceptionMsg(ex));
                //ProcessLogoff();
                //Disconnect();
            }
            catch (SocketException ex)
            {
                if (ex.ErrorCode == 10053       // 현재 연결은 사용자의 호스트 시스템의 소프트웨어의 의해 중단되었습니다
                        || ex.ErrorCode == 10054    // 현재 연결은 원격 호스트에 의해 강제로 끊겼습니다
                        || ex.ErrorCode == 10057)   // 소켓이 연결되어 있지 않거나 Sendto 호출을 사용하여 데이터그램 소켓에 보내는 경우에 주소가 제공되지 않아서 데이터를 보내거나 받도록 요청할 수 없습니다
                {
                    ProcessLogoff();
                    Close();
                    log.Error(ExtractExceptionMsg(ex));
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                //ProcessLogoff(); // 서버 중지하는게 맞아?
                //Disconnect();
                log.Error(ExtractExceptionMsg(ex));

            }
        }

        private void ProcessClientinfo(ClientInfo clientinfo)
        {
            // 마지막으로 받은 날짜 기억 (24시간동안 한번도 안받으면 쓰이지 않는 소켓으로 생각하고 자동 소켓 소멸)
            LastReceivedTime = DateTime.Now;

            if (null != onClientInfo)
            {
                SocketReceivedInfoEvent e = new SocketReceivedInfoEvent();
                //e.Info = clientinfo;

                onClientInfo(this, e);
            }
        }

        public bool SendMessage(string msg)
        {
            lock (syncLock)
            {
                try
                {
                    //byte[] Ibuff = Encoding.UTF8.GetBytes(msg);
                    byte[] sendBuff = Encoding.UTF8.GetBytes(msg);
                    if (null != clientSocket)
                    {
                        Socket client = clientSocket;
                        client.BeginSend(sendBuff, 0, sendBuff.Length, SocketFlags.None, new AsyncCallback(SendCallBack), client);
                        return true;
                    }
                }

                catch
                {
                    Close();
                    throw;
                }
            }
            return false;
        }

        public bool SendMessage(string message, byte[] exSendBuffer)
        {
            lock (syncLock)
            {
                try
                {
                    byte[] sendBuff = Encoding.UTF8.GetBytes(message);
                    if (null != clientSocket)
                    {
                        Socket client = clientSocket;
                        client.BeginSend(sendBuff, 0, sendBuff.Length, SocketFlags.None, new AsyncCallback(SendCallBack), sendBuff);
                        client.BeginSend(exSendBuffer, 0, exSendBuffer.Length, SocketFlags.None, new AsyncCallback(SendCallBack), exSendBuffer);
                        return true;
                    }
                }

                catch
                {
                    Close();
                    throw;
                }
            }
            return false;
        }

        public bool Connected
        {
            get
            {
                return clientSocket.Connected;
            }
        }

        private void SendCallBack(IAsyncResult ar)
        {
            try
            {
                Socket client = (Socket)ar.AsyncState;
                int send = client.EndSend(ar);
                if (send == 0)
                {
                    Close();
                    //throw new Exception("client socket is closed.");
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

        public void Close()
        {
            try
            {
                if (clientSocket != null)
                {
                    Socket client = clientSocket;

                    client.Shutdown(SocketShutdown.Both);
                    client.BeginDisconnect(false, new AsyncCallback(OnCloseCallBack), client);

                }
            }
            catch (SocketException ex)
            {
                log.Error(ExtractExceptionMsg(ex));
            }
            finally { clientSocket = null; }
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
            catch
            {
            }
        }

        private void Disconnect()
        {
            try
            {
                if (clientSocket != null)
                {
                    if (clientSocket.IsBound)
                        clientSocket.Disconnect(true);
                    //clientSocket.Shutdown(SocketShutdown.Both); 
                }
            }
            catch (SocketException ex)
            {
                log.Error(ExtractExceptionMsg(ex));
            }
        }

        #region PACKETHEADER
        //         private void ProcessPacketheader(byte[] buff)
        //         {
        //             byte[] retBuffer = null;
        // 
        //             byte[] tempBuffer = new byte[4];
        // 
        //             tempBuffer[0] = buff[0]; // stx
        //             tempBuffer[1] = buff[1];
        //             tempBuffer[2] = buff[2];
        //             tempBuffer[3] = buff[3];
        //             int nSTX = BitConverter.ToInt32(tempBuffer, 0);
        //             if (nSTX == 50790663)
        //             {
        //                 if (buff[4] == 1) ; // command
        // 
        //                 tempBuffer = new byte[2];
        //                 tempBuffer[0] = buff[5];
        //                 tempBuffer[1] = buff[6];
        //                 short dataLen = BitConverter.ToInt16(tempBuffer, 0);
        // 
        //                 retBuffer = new byte[dataLen];
        //                 for (int i = 0; i < dataLen; i++) // data
        //                 {
        //                     retBuffer[i] = buff[4 + 1 + 2 + i];
        //                 }
        // 
        //                 tempBuffer = new byte[4];
        //                 tempBuffer[0] = buff[4 + 1 + 2 + dataLen + 0]; // etx
        //                 tempBuffer[0] = buff[4 + 1 + 2 + dataLen + 1];
        //                 tempBuffer[0] = buff[4 + 1 + 2 + dataLen + 2];
        //                 tempBuffer[0] = buff[4 + 1 + 2 + dataLen + 3];
        //                 // End
        //             }
        //             else
        //             {
        // 
        //             }
        // 
        //             ClientInfo clientInfo = XmlManager.XmlDeserialize(strReceiveMsg, typeof(ClientInfo)) as ClientInfo;
        //             ReceiveCallBackDelegate runDelegate = new ReceiveCallBackDelegate(ProcessClientinfo);
        //             runDelegate.BeginInvoke(clientInfo, null, null);
        // 
        //         }
        #endregion


        private void ProcessLogoff()
        {
            //SocketReceivedInfoEvent e = new SocketReceivedInfoEvent();
            //e.Info = new ClientInfo();
            //e.Info = this.m_clientinfo;
            //e.Info.Command = CommandEnum.DISCONNECT;
            //if (null != onClientInfo)
            //    onClientInfo(this, e);
        }

        /// <summary>
        /// 로그오프
        /// </summary>
        /// <param name="clientinfo"></param>
        private void ProcessLogoff(ClientInfo clientinfo)
        {
            try
            {
                SocketReceivedInfoEvent e = new SocketReceivedInfoEvent();
                //e.Info.Command = CommandEnum.DISCONNECT;
                //e.Info.Userinfo.User = new User();
                //e.Info.Userinfo.User.ID = clientinfo.Userinfo.User.ID;
                //e.Info.Userinfo.User.IPAddress = clientinfo.Userinfo.User.IPAddress;
                //e.Info.Userinfo.OffUsers = new Users();
                //e.Info.Userinfo.OffUsers.Add(e.Info.Userinfo.User);

                if (null != onClientInfo)
                    onClientInfo(this, e);
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        /// 파일 전송
        /// </summary>
        /// <param name="clientinfo"></param>
        private void ProcessFileTransfer(ClientInfo info)
        {
            //             try
            //             {
            //                 ClientInfo clientInfo = new ClientInfo();
            //                 clientInfo.Userinfo.User.ID = info.Filetransfer.ID;
            //                 clientInfo.Userinfo.User.IPAddress = info.Filetransfer.IPAddress;
            //                 clientInfo.Command = CommandEnum.FILETRANSFER;
            //                 clientInfo.TaskID = info.Filetransfer.TaskID;
            //                 clientInfo.Filetransfer = new FileTransfer();
            //                 clientInfo.Filetransfer.FileName = info.Filetransfer.FileName;
            //                 clientInfo.Filetransfer.FileSize = info.Filetransfer.FileSize;
            //                 clientInfo.Filetransfer.ID = info.Filetransfer.ID;
            //                 clientInfo.Filetransfer.IPAddress = info.Filetransfer.IPAddress;
            //                 clientInfo.Filetransfer.Port = info.Filetransfer.Port;
            //                 clientInfo.Filetransfer.TaskID = info.Filetransfer.TaskID;
            //                 if (null != info.Filetransfer.Friends)
            //                 {
            //                     clientInfo.Filetransfer.Friends = info.Filetransfer.Friends;
            //                     foreach (User member in info.Filetransfer.Friends.GetUsers())
            //                     {
            //                         clientInfo.Filetransfer.Port = member.Port;
            //                         clientInfo.Filetransfer.Kind = TransFileKind.SERVER;
            //                         this.server.SendMessage(clientInfo);
            //                     }
            //                 }
            //                 clientInfo.Filetransfer.Kind = TransFileKind.CLIENT;
            //                 this.server.SendMessage(clientInfo);
            // 
            //             }
            //             catch (Exception ex)
            //             {
            //                 ClientInfo clientInfo = new ClientInfo();
            //                 clientInfo.Command = CommandEnum.FILETRANSFER;
            //                 clientInfo.Message = ex.ToString();
            //                 clientInfo.Userinfo.User.ID = info.Filetransfer.ID;
            //                 clientInfo.IsException = true;
            //                 this.server.SendMessage(clientInfo);
            //             }
        }

        public string ExtractExceptionMsg(Exception ex)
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

        #region ISocketServer 멤버


        public ClientInfo SendAndReceiveMessage(string msg, string guid)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}

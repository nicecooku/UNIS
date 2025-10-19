using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;
using System.Threading;
using System.Net;
using unis.datamodel;
using unis.common;

namespace unis.socket.server
{
    public class AsyncSocket : IServer
    {
        //protected static readonly log4net.ILog log = log4net.LogManager.GetLogger("socket");
        private LogManager log = new common.LogManager(LogType.Socket);

        public event EventHandler<SocketReceivedInfoEvent> onSocketReceivedInfoEventHandle;

        private Socket m_socketListener;

        //private string strHostName = "";
        //private string m_tempReceivedStr = "";
        private readonly string m_startStr = "<?xml version=\"1.0\" encoding=\"utf-8\"?>";
        private readonly string m_endStr = "</ClientInfo>";

        //private int m_port = 9900;
        protected Thread serverThread = null;
        private const int backLog = 100;

        public void Start(int port)
        {
            if (port < 0) port = 9900;

            try
            {
                m_socketListener = new Socket(AddressFamily.InterNetwork, System.Net.Sockets.SocketType.Stream, ProtocolType.Tcp);
                m_socketListener.Bind(new IPEndPoint(IPAddress.Any, port));
                m_socketListener.Listen(backLog);

                //SocketAsyncEventArgs args = new SocketAsyncEventArgs();
                //args.Completed += new EventHandler<SocketAsyncEventArgs>(Accept_Completed);
                //m_socketListener.AcceptAsync(args);

                StartAccept();
            }
            catch (Exception e)
            {
                log.Error(e.Message);
            }

        }

        public void Stop()
        {
            try
            {
                if (m_socketListener != null)
                {
                    if (m_socketListener.IsBound)
                        m_socketListener.Close(backLog); // EndAccept() 함수가 Exception 을 발생
                }
            }
            catch
            {
                //throw;
            }

        }


        /// <summary>
        /// Client의 접속을 비동기적으로 대기한다.
        /// </summary>
        /// <returns></returns>
        private void StartAccept()
        {
            try
            {
                m_socketListener.BeginAccept(new AsyncCallback(OnListenCallBack), m_socketListener);
            }
            catch { }
        }

        /// <summary>
        /// Client의 비동기 접속을 처리한다.
        /// </summary>
        /// <param name="ar"></param>
        private void OnListenCallBack(IAsyncResult ar)
        {
            try
            {
                Socket listener = (Socket)ar.AsyncState;
                Socket client = listener.EndAccept(ar);

                // Client를 Accept 했다고 Event를 발생시킨다.                

                byte[] buff = new Byte[SocketManager.BufferSize];
                client.Receive(buff, 0, buff.Length, SocketFlags.None);
                buff.Initialize();

                string strReceivedMsg = System.Text.Encoding.UTF8.GetString(buff).Replace("\0", "").Trim();

                if (strReceivedMsg.Length >= m_startStr.Length && strReceivedMsg.Remove(m_startStr.Length) == m_startStr)
                {
                    int nEndPoint = strReceivedMsg.IndexOf(m_endStr);
                    if (nEndPoint > 0)
                    {
                        //ClientInfo clientinfo = XmlManager.XmlDeserialize(strReceivedMsg, typeof(ClientInfo)) as ClientInfo;
                        //ProcessClientinfo(client, clientinfo);
                    }
                }
            }
            catch (ObjectDisposedException e)
            { //삭제된 개체에 액세스할 수 없습니다.
                log.Error(ExtractExceptionMsg(e));
            }
            catch (Exception e)
            {
                log.Error(ExtractExceptionMsg(e));
            }
            finally
            {
                // 다시 새로운 클라이언트의 접속을 기다린다.
                StartAccept();
            }
        }

        /*
        private void Accept()
        {
            ServerSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP);
            ServerSocket.Bind(new IPEndPoint(IPAddress.Any, m_port));
            ServerSocket.Listen(100);

            IPAddress ipAddr = Dns.GetHostEntry(strHostName).AddressList[0];
            IPHostEntry host = Dns.GetHostEntry("localhost");

            //strLog = string.Format("[서버] : Computer Name - {0} ", host.HostName);
            //Add_Log(strLog);
            //strLog = string.Format("[서버] : IP Addr - {0}, Port Num - {1}", ipAddr, intPortNum);
            //Add_Log(strLog);
            //strLog = string.Format("[서버] : 서버 시작되었습니다.");
            //Add_Log(strLog);

            while (true)
            {
                try
                {
                    Socket socClient = (Socket)ServerSocket.Accept();

                    string strReceivedStr = null;

                    //while (true)
                    //{
                    //    byte[] buff = new Byte[512];
                    byte[] buff = new Byte[Global.BufferSize];
                    //socClient.Receive(buff, 0, 512, SocketFlags.None);
                    socClient.Receive(buff, 0, buff.Length, SocketFlags.None);
                    buff.Initialize();
                    //string strReceiveLogin = System.Text.Encoding.UTF8.GetString(buff);
                    strReceivedStr = System.Text.Encoding.UTF8.GetString(buff);

                    if (string.IsNullOrEmpty(strReceivedStr) || strReceivedStr == "\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0")
                    {
                        break;
                    }
                    else
                    {
                        m_tempReceivedStr += strReceivedStr;
                    }
                    //}
                    //m_tempReceivedStr += strReceivedStr;

                    int nEndPoint = m_tempReceivedStr.IndexOf(m_endStr);
                    if (nEndPoint > 0)
                    {
                        string CompletedMessage = null;
                        if (nEndPoint == m_tempReceivedStr.Length - m_endStr.Length)
                        {
                            CompletedMessage = m_tempReceivedStr;
                            m_tempReceivedStr = "";
                        }
                        else
                        {
                            //CompletedMessage = m_tempReceivedStr + strReceivedMsg.Remove(nEndPoint + m_endStr.Length);  //  왜 이렇게 했지? 밑에껄로 수정
                            CompletedMessage = m_tempReceivedStr.Remove(nEndPoint + m_endStr.Length);
                            m_tempReceivedStr = m_tempReceivedStr.Remove(0, nEndPoint + m_endStr.Length);
                            int nStartPoint = m_tempReceivedStr.IndexOf("<?xml");
                            if (nStartPoint < 1)
                                m_tempReceivedStr = "";

                        }
                        ClientInfo clientInfo = XmlManager.XmlDeserialize(CompletedMessage, typeof(ClientInfo)) as ClientInfo;
                        ProcessClientinfo(socClient, clientInfo);
                    }

                    //ClientInfo clientinfo = XmlManager.XmlDeserialize(strReceivedStr, typeof(ClientInfo)) as ClientInfo;
                    //strReceivedStr = null;
                    //ProcessClientinfo(socClient, clientinfo);

                }
                catch (System.InvalidOperationException ex)
                {
                    log.Error(Common.ExtractExceptionMsg(ex));
                }
                catch (SocketException ex)
                {
                    if (ex.ErrorCode == 10054)
                    {
                        // 연결 끊김
                    }
                }
                catch (Exception ex)
                {
                    // throw;
                }
            }
        }
        */


        private void ProcessClientinfo(Socket socket, ClientInfo clientinfo)
        {
            SocketReceivedInfoEvent e = new SocketReceivedInfoEvent();
            //e.ClientSoket = socket;
            //e.Info = clientinfo;
            if (onSocketReceivedInfoEventHandle != null)
                onSocketReceivedInfoEventHandle(this, e);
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

    }
}

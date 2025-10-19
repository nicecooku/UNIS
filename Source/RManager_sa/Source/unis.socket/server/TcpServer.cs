using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;
using System.Threading;
using System.IO;
using System.Collections;
using unis.datamodel;
using System.Net;
using unis.common;
//using unis.common;


namespace unis.socket.server
{
    public class TcpServer : IServer
    {
        //protected static readonly log4net.ILog log = log4net.LogManager.GetLogger("socket");
        private LogManager log = new common.LogManager(LogType.Socket);

        TcpListener listener = null;
        private int m_port = 9900;
        protected Thread serverThread = null;
        private readonly string m_startStr = "<?xml version=\"1.0\" encoding=\"utf-8\"?>";
        private readonly string m_endStr = "</ClientInfo>";

        public event EventHandler<SocketReceivedInfoEvent> onSocketReceivedInfoEventHandle;


        public void Start(int port)
        {
            m_port = port;
            serverThread = new Thread(new ThreadStart(Accept));
            serverThread.IsBackground = true;
            serverThread.Start();

            log.Info("Start socket server!");
        }

        public void Stop()
        {
            if (null != listener || null != serverThread)
            {
                listener.Stop();  // Listener 중지
                serverThread.Abort();   // 쓰레드 중지
                log.Info("Stop socket server!");
            }
        }

        private void Accept()
        {
            IPAddress ipAddress = IPAddress.Parse("127.0.0.1");

            listener = new TcpListener(ipAddress, m_port);
            listener.Start();  // TCP 리스너 작동

            while (true)
            {
                try
                {
                    // 클라이언트  접속을 대기중
                    Socket socket = listener.AcceptSocket();

                    if (socket.Connected) // 클라이언트가 접속하면...
                    {
                        int total = 0;
                        int size = 0;
                        int left_data = 0;
                        int recv_data = 0;

                        // 수신할 데이터 크기 알아내기   
                        byte[] data_stx = new byte[4];
                        recv_data = socket.Receive(data_stx, 0, 4, SocketFlags.None);
                        byte[] data_size = new byte[4];
                        recv_data = socket.Receive(data_size, 0, 4, SocketFlags.None);

                        size = BitConverter.ToInt16(data_size, 0);
                        left_data = size;
                        byte[] data = new byte[size];
                        // 서버에서 전송한 실제 데이터 수신
                        while (total < size)
                        {
                            recv_data = socket.Receive(data, total, left_data, SocketFlags.None);
                            if (recv_data == 0) break;
                            total += recv_data;
                            left_data -= recv_data;
                        }
                        byte[] data_etx = new byte[5];
                        recv_data = socket.Receive(data_etx, 0, 5, SocketFlags.None);

                        if (Encoding.UTF8.GetString(data_stx, 0, 4) == "yong" && Encoding.UTF8.GetString(data_etx, 0, 5) == "cheon")
                        {
                            string strReceivedMsg = Encoding.UTF8.GetString(data, 0, size);
                            if (strReceivedMsg.Length >= m_startStr.Length && strReceivedMsg.Remove(m_startStr.Length) == m_startStr)
                            {
                                int nEndPoint = strReceivedMsg.IndexOf(m_endStr);
                                if (nEndPoint > 0)
                                {
                                    ClientInfo clientinfo = null;// XmlManager.XmlDeserialize(strReceivedMsg, typeof(ClientInfo)) as ClientInfo;
                                    ProcessClientinfo(socket, clientinfo);
                                }
                            }
                        }

















                        /*
                        byte[] buff = new Byte[Global.BufferSize];
                        socket.Receive(buff, 0, buff.Length, SocketFlags.None);

                        buff.Initialize();


                        string strReceivedMsg = System.Text.Encoding.UTF8.GetString(buff).Replace("\0", "").Trim();

                        if (string.IsNullOrEmpty(strReceivedMsg)) continue;

                        if (strReceivedMsg.Length >= m_startStr.Length && strReceivedMsg.Remove(m_startStr.Length) == m_startStr)
                        {
                            int nEndPoint = strReceivedMsg.IndexOf(m_endStr);
                            if (nEndPoint > 0)
                            {
                                ClientInfo clientinfo = XmlManager.XmlDeserialize(strReceivedMsg, typeof(ClientInfo)) as ClientInfo;
                                ProcessClientinfo(socket, clientinfo);
                            }
                        }
                        */
                    }
                }
                catch (System.InvalidOperationException ex)
                {
                    log.Error(ExtractExceptionMsg(ex));
                }
                catch (SocketException ex)
                {
                    if (ex.ErrorCode == 10054)
                    {
                        // 연결 끊김
                    }
                }
                catch
                {
                    // throw;
                }
            }

        }

        private void ProcessClientinfo(Socket socket, ClientInfo clientinfo)
        {
            SocketReceivedInfoEvent e = new SocketReceivedInfoEvent();
            //e.ClientSoket = socket;
            //e.Info = clientinfo;
            OnUserinfoEvent(e);
        }

        protected void OnUserinfoEvent(SocketReceivedInfoEvent info)
        {
            if (null != info)
                onSocketReceivedInfoEventHandle(this, info);
        }

        #region PACKETHEADER
        //         private byte[] ProcessPacketheader(byte[] buff)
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
        // 
        // 
        //             return retBuffer;
        // 
        //         }
        #endregion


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
            catch
            {
                return null;
            }
        }
    }
}

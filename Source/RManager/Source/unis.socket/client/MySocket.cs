using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;
using unis.common;

namespace unis.socket.client
{
    public class MySocket
    {
        private LogManager log = new common.LogManager(LogType.Database);

        protected Socket m_Socket = null;

        public delegate void UDBExceptionDelegate(Exception ex);
        public event UDBExceptionDelegate onUdbException;

        public bool Create()
        {
            try
            {
                m_Socket = new Socket(AddressFamily.InterNetwork, System.Net.Sockets.SocketType.Stream, ProtocolType.Tcp);
                m_Socket.Blocking = true;
                return true;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                return false;
            }
        }

        public bool Connect(string ip, int port)
        {
            //base.Connect(ip, port);

            IPAddress ipAddress = IPAddress.Parse(ip);
            IPEndPoint IEP = new IPEndPoint(ipAddress, port);

            //아이피/포트 설정

            try
            {
                if (m_Socket == null)
                    m_Socket = new Socket(AddressFamily.InterNetwork, System.Net.Sockets.SocketType.Stream, ProtocolType.Tcp);
                m_Socket.Connect(IEP);

                //m_Socket.ReceiveTimeout = 30;

                //Start();

                return true;
            }
            catch (InvalidOperationException)
            {
                try
                {
                    m_Socket = new Socket(AddressFamily.InterNetwork, System.Net.Sockets.SocketType.Stream, ProtocolType.Tcp);
                    m_Socket.Connect(IEP);

                    //Start();
                    return true;
                }
                catch { return false; }
            }
            catch (Exception ex)
            {
                log.Error(ex);
                //string.Format("서버연결에 실패하였습니다. \nError:" + err.Message)

                if (onUdbException != null)
                    onUdbException(ex);
                return false;
            }
        }


        public void Close()
        {
            if (m_Socket != null)
                m_Socket.Close();
        }

        public int Send(byte[] SendBuf, int Offset, int SendLen, SocketFlags flags)
        {
            int len = 0;
            try
            {
                len = m_Socket.Send(SendBuf, Offset, SendLen, flags);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                //log.Error(Common.ExtractExceptionMsg(ex));
            }
            return len;
        }

        public int Receive(ref byte[] RecvBuf, int Offset, int RecvLen, SocketFlags flags)
        {
            int len = 0;
            try
            {
                len = m_Socket.Receive(RecvBuf, Offset, RecvLen, flags);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                //log.Error(Common.ExtractExceptionMsg(ex));
            }
            return len;
        }

        public bool IsConnected
        {
            get
            {
                try
                {
                    if (m_Socket == null)
                        return false;
                    return m_Socket.Connected;
                }
                catch { return false; }
            }
        }

       

    }
}

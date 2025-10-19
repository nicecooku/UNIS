using System;
using System.Net;
using unis.datamodel;
using System.Net.Sockets;
using System.Runtime.InteropServices;

namespace unis.socket.client
{
    public abstract class AbstractClient : IClient
    {
        public event EventHandler<SocketReceivedInfoEvent> onSocketReceive;

        protected Socket m_clientSocket = null;

        protected string m_ip = "127.0.0.1";
        protected int m_port = 9871;
        protected ClientInfo m_receivedClientInfo = null;
        protected byte[] m_receivedBuff = null;

        protected DateTime m_lastReceivedTime;

        //protected string m_lastSendMessage = null;
        protected int m_retrySendCount = 0;

        public virtual bool Connect(string ip, int port)
        {
            IpAddress = ip;
            Port = port;

            return false;
        }

        public abstract void Disconnect();
        public abstract void Close();
        public abstract void Receive();
        public abstract void SendMessage(string message);
        public abstract void SendMessage(string message, byte[] exinfo);
        public abstract byte[] SendMessage(byte[] buff, bool isExistRetValue);
        public abstract byte[] SendMessage(byte[] buff, byte[] exbuff, bool isExistRetValue);
        public abstract byte[] SendMessage(byte[] buff, byte[] exbuff, int exLen, bool isExistRetValue);

        public abstract bool IsConnected { get; }

        /// <summary>
        /// Polling Time
        /// </summary>
        public DateTime LastReceivedTime { get { return m_lastReceivedTime; } }

        public string IpAddress { get; set; }
        public int Port { get; set; }

        protected string GetLocalHost()
        {
            IPHostEntry host = Dns.Resolve(Dns.GetHostName());
            //IPHostEntry host = Dns.Resolve(Dns.GetHostEntry());
            string myip = host.AddressList[0].ToString();
            return myip;
        }

        public ClientInfo SendMessage(ClientInfo info)
        {
            if (!IsConnected)
                return null;

            string xmlinfo = null;

            try
            {
                SendMessage(xmlinfo);

                return m_receivedClientInfo;
            }
            catch (Exception ex)
            {
                //log.Error(Common.ExtractExceptionMsg(ex));
                return m_receivedClientInfo;
            }
        }

        public ClientInfo SendMessage(ClientInfo info, byte[] exinfo)
        {
            if (!IsConnected)
                return null;


            string xmlinfo = null;

            try
            {
                SendMessage(xmlinfo, exinfo);
                return m_receivedClientInfo;
            }
            catch (Exception ex)
            {
                return m_receivedClientInfo;
            }
        }

        //public byte[] SendMessage(byte[] buff)
        //{
        //    SendMessage(buff);

        //    return m_receivedBuff;
        //}

        //public byte[] SendMessage(byte[] buff, byte[] exbuff)
        //{
        //    SendMessage(buff);

        //    return m_receivedBuff;
        //}



        public void SendErrorMessage(string msg)
        {

        }

        //protected void OnUserInfo(ServerInfoEvent info)
        //{
        //    if (info.clientInfo == null)
        //        return;

        //    //switch (info.clientInfo.Command)
        //    //{

        //    //    case CommandEnum.POLLING:
        //    //        m_lastReceivedTime = DateTime.Now;
        //    //        if (null != onPooling)
        //    //        {
        //    //            onPooling(this, info);
        //    //        }
        //    //        break;
        //}

        protected void OnClientInfo(PACKET_HEADER ph, byte[] extraData)
        {
            if (onSocketReceive == null)
                return;
            SocketReceivedInfoEvent eventinfo = new SocketReceivedInfoEvent();
            eventinfo.PacketHeader = ph;
            eventinfo.ExtraData = extraData;
            if (onSocketReceive != null)
                onSocketReceive(this, eventinfo);

        }

        public object ByteToStruct(byte[] by, object ob)
        {
            GCHandle handle = GCHandle.Alloc(by, GCHandleType.Pinned);
            IntPtr buffer = handle.AddrOfPinnedObject();
            Marshal.PtrToStructure(buffer, ob);
            handle.Free();
            return ob;
        }
    }
}

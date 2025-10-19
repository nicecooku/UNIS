using System;
using System.Collections.Generic;
using System.Text;
using unis.datamodel;
using unis.common.converter;
using unis.common;

namespace unis.socket.client
{
    public class ClientManager : IClientManager
    {
        //protected static readonly log4net.ILog log = log4net.LogManager.GetLogger("socket");
        private LogManager log = new common.LogManager(LogType.Socket);

        public event EventHandler<SocketReceivedInfoEvent> onSocketReceive;


        private static readonly object syncLock = new object();

        // 비동기식 & 동기식 소켓 구현
        private IClient m_client = null;

        /*
        private static IClientManager clientManager = null;
                
        /// <summary>
        /// 싱글톤 인스턴스 얻기
        /// </summary>
        /// <returns></returns>
        public static IClientManager getInstance()
        {
            if (clientManager == null)
            {
                lock (syncLock)
                {
                    if (clientManager == null)
                    {
                        clientManager = new ClientManager(0);
                        log.Info("Initialize Socket!");
                    }
                }
            }
            //             IClientManager newClient = new ClientManager();
            //             newClient = clientManager;
            //             return newClient;

            return clientManager;
        }
        */
        /// <summary>
        /// Create Instance
        /// </summary>
        /// <param name="nType">0:SyncSocket , 1:AsyncSocket</param>
        public ClientManager(SocketType type)
        {
            if (type == datamodel.SocketType.AsyncSocket)
            {
                m_client = new AsyncSocketClient();
                //SocketType = 0;
                log.Info("Initialize Asynchronous Socket!");
            }
            else if (type == datamodel.SocketType.SyncSocket)
            {
                m_client = new SyncSocketClient();
                //SocketType = 1;
                log.Info("Initialize Synchronous Socket!");
            }

            m_client.onSocketReceive += new EventHandler<SocketReceivedInfoEvent>(m_client_onClientInfo);
        }



        #region IClientManager 멤버

        public bool Connect(string ip, int port)
        {
            if (m_client.Connect(ip, port))
            {
                //m_client.onSendErrorMessage += new EventHandler<ServerInfoEvent>(client_onSendErrorMessage);  
                log.Info(string.Format("Socket Connection! IP:{0}, Port:{1}", ip, port));
                return true;
            }
            else
                return false;

        }

        public void Disconnect()
        {
            if (null != m_client)
            {
                m_client.Disconnect();
                log.Info(string.Format("Socket disconnect! IP:{0}, Port:{1}", m_client.IpAddress, m_client.Port));
            }
        }

        public void Close()
        {
            if (null != m_client)
            {
                m_client.Close();
                log.Info(string.Format("Socket Close! IP:{0}, Port:{1}", m_client.IpAddress, m_client.Port));
            }
        }

        public byte[] SendMessage(byte[] info, bool isExistRetValue)
        {
            return m_client.SendMessage(info, isExistRetValue);
        }

        public byte[] SendMessage(byte[] info, byte[] exinfo, bool isExistRetValue)
        {
            return m_client.SendMessage(info, exinfo, isExistRetValue);
        }

        public byte[] SendMessage(byte[] info, byte[] exinfo, int exLen, bool isExistRetValue)
        {
            PACKET_HEADER ph = new PACKET_HEADER();
            DataManager.ByteToStruct(info, ph);
            exinfo = ProcessPendingWrite(ph, exinfo, ref exLen);
            return m_client.SendMessage(info, exinfo, exLen, isExistRetValue);
        }

        public byte[] SendMessage(PACKET_HEADER info, bool isExistRetValue)
        {
            return m_client.SendMessage(DataManager.StructToByte(info), isExistRetValue);
        }
        public byte[] SendMessage(PACKET_HEADER ph, byte[] exinfo, bool isExistRetValue)
        {
            int exLen = exinfo.Length;
            exinfo = ProcessPendingWrite(ph, exinfo, ref exLen);
            return m_client.SendMessage(DataManager.StructToByte(ph), exinfo, isExistRetValue);
        }
        public byte[] SendMessage(PACKET_HEADER info, byte[] exinfo, int exLen, bool isExistRetValue)
        {
            exinfo = ProcessPendingWrite(info, exinfo, ref exLen);
            return m_client.SendMessage(DataManager.StructToByte(info), exinfo, exLen, isExistRetValue);
        }

        //public int SocketType { get; set; }

        public bool IsConnected { get { return m_client.IsConnected; } }
        public DateTime LastReceivedTime { get { return m_client.LastReceivedTime; } }


        void m_client_onClientInfo(object sender, SocketReceivedInfoEvent e)
        {
            if (onSocketReceive != null)
            {
                e.ExtraData = ProcessPendingRead(e.PacketHeader, e.ExtraData);
                onSocketReceive(sender, e);
            }
        }

        void client_onPooling(object sender, SocketReceivedInfoEvent e)
        {
            //             if (null != onPooling)
            //                 onPooling(sender, e);
        }

        private byte[] ProcessPendingWrite(PACKET_HEADER ph, byte[] exData, ref int exLen)
        {
            if (ph.Start == '!')
            {
                return exData;
            }
            else if (ph.Start == '#')
            {
                // 암호화 작업함

                int targetLen = 4 + ph.ExtraDataLen;
                int cryptoCount = targetLen / 16;
                if ((targetLen % 16) > 0) cryptoCount++;
                byte[] cryptoData = new byte[16 * cryptoCount];
                Common.memcpy(cryptoData, 0, ph.ExtraDataLen);
                Common.memcpy(cryptoData, 4, exData, 0, ph.ExtraDataLen);

                for (int i = 0; i < cryptoCount; i++)
                {                    
                    //SeedEncrypt(&cryptoData[i*16], pdwRoundKey);
                    byte[] tmpBuff = new byte[16];
                    Common.memcpy(tmpBuff, 0, cryptoData, i * 16, 16);
                    common.crypto.Seed256.RNativeAPI_SeedEncrypt(tmpBuff);
                    Common.memcpy(cryptoData, i * 16, tmpBuff, 0, 16);
                }
                ph.ExtraDataLen = (ushort)(cryptoCount * 16);
                ph.ExtraCheckSum = DataManager.GetExtraCheckSum(cryptoData, ph.ExtraDataLen);
                ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));

                exLen = exLen + 4;
                return cryptoData;
            }

            return exData;
        }


        private byte[] ProcessPendingRead(PACKET_HEADER ph, byte[] recvData)
        {
            if (ph.Start == '!')
            {

            }
            else if (ph.Start == '#')
            {
                DecrypAndSend(ph, recvData);
            }

            return recvData;
        }

        private void DecrypAndSend(PACKET_HEADER ph, byte[] pData)
        {
            byte[] sendData = new byte[40000];
            int sendLen = 0;
            if (ph.ExtraDataLen > 0) // 복호화 진행
            {
                if (ph.Start == '#') // SEED256
                {
                    int idx = 0;// SocketManager.PacketHeadSize;
                    int cryptoCount = ph.ExtraDataLen / 16;

                    for (int i = 0; i < cryptoCount; i++)
                    {
                        byte[] tmpBuff = new byte[16];
                        Common.memcpy(tmpBuff, 0, pData, idx, 16);
                        common.crypto.Seed256.RNativeAPI_SeedDecrypt(tmpBuff);
                        Common.memcpy(pData, idx, tmpBuff, 0, 16);
                        idx += 16;
                    }
                    ph.Start = (byte)'!'; // 일반 전문으로 전환
                    Common.memcpy(ref ph.ExtraDataLen, pData, 0);
                    //ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&pData[LEN_HEADER], ph.ExtraDataLen);
                    ph.ExtraCheckSum = DataManager.GetExtraCheckSum(pData, ph.ExtraDataLen);

                    //memcpy(&sendData[sendLen], &ph, LEN_HEADER); sendLen += LEN_HEADER;
                    //memcpy(&sendData[sendLen], &pData[LEN_HEADER+4], ph.ExtraDataLen); sendLen += ph.ExtraDataLen;
                    Common.memcpy(sendData, 0, pData, 4, ph.ExtraDataLen);
                    System.Array.Clear(pData, 0, pData.Length);  // pData 초기화 추가 190625 otk
                    Common.memcpy(pData, 0, sendData, 0, ph.ExtraDataLen);
                }
                else // 미규정 암호화==>그냥 전송
                {
                    //memcpy(&sendData[sendLen], &ph, LEN_HEADER); sendLen += LEN_HEADER;
                    //memcpy(&sendData[sendLen], &pData[LEN_HEADER], ph.ExtraDataLen); sendLen += ph.ExtraDataLen;
                }
            }
            else // 헤드부만 전송(일반 전문으로 전환)
            {
                ph.Start = (byte)'!';
                //memcpy(&sendData[sendLen], &ph, LEN_HEADER); sendLen += LEN_HEADER;
            }

            //std::list<HWND>::iterator iter = m_listWND.begin();
            //for (; iter != m_listWND.end(); *iter++)
            //{
            //    HWND hWnd = *iter;
            //    ::SendMessage(hWnd, UM_SOCKET_RECEIVE, (WPARAM)sendData, (LPARAM)sendLen);
            //}					
        }


        #endregion


    }
}

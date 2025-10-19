using System;
using unis.datamodel;

namespace unis.socket.client
{
    public interface IClientManager
    {
        event EventHandler<SocketReceivedInfoEvent> onSocketReceive;

       
        bool Connect(string ip, int port);
        /// <summary>
        /// 소켓 연결 유무
        /// </summary>
        bool IsConnected { get; }
        DateTime LastReceivedTime { get; }
        /// <summary>
        /// 소켓 연결을 닫고 소켓을 다시 사용할 수 있도록 합니다.
        /// </summary>
        void Disconnect();
        /// <summary>
        /// 연결을 닫고 연결된 모든 리소스를 해제합니다.
        /// </summary>
        void Close();
        /// <summary>
        /// 0:AsyncSocket 1:SyncSocket
        /// </summary>
        //int SocketType { get; set; }

        byte[] SendMessage(byte[] info, bool isExistRetValue = false);
        byte[] SendMessage(byte[] info, byte[] exinfo, bool isExistRetValue);
        byte[] SendMessage(byte[] info, byte[] exinfo, int exLen, bool isExistRetValue);

        byte[] SendMessage(PACKET_HEADER info, bool isExistRetValue);
        byte[] SendMessage(PACKET_HEADER info, byte[] exinfo, bool isExistRetValue);
        byte[] SendMessage(PACKET_HEADER info, byte[] exinfo, int exLen, bool isExistRetValue);
    }
}

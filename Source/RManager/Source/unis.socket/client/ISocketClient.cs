using System;
using unis.datamodel;

namespace unis.socket.client
{
    public interface IClient
    {
        event EventHandler<SocketReceivedInfoEvent> onSocketReceive;


        bool Connect(string ip, int port);
        void Disconnect();
        void Close();

        byte[] SendMessage(byte[] info, bool isExistRetValue);
        byte[] SendMessage(byte[] info, byte[] exinfo, bool isExistRetValue);
        byte[] SendMessage(byte[] info, byte[] exinfo, int exLen, bool isExistRetValue);      

        bool IsConnected { get; }
        DateTime LastReceivedTime { get; }
        string IpAddress { get; set; }
        int Port { get; set; }

    }
}

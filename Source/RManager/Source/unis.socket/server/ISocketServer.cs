using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;
using unis.datamodel;

namespace unis.socket.server
{
    public interface ISocketServer
    {
        event EventHandler<SocketReceivedInfoEvent> onClientInfo;

        string ID { get; set; }
        string IPAddress { get; set; }
        Socket clientSocket { get; set; }
        ClientInfo m_clientinfo { get; set; }
        DateTime ConnectionTime { get; set; }
        DateTime LastReceivedTime { get; set; }

        bool Connected { get; }
        bool SendMessage(string msg);
        bool SendMessage(string message, byte[] exSendBuffer);
        ClientInfo SendAndReceiveMessage(string msg, string guid);
        void Close();

    }
}

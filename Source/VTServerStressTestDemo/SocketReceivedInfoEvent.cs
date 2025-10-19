using System;
using System.Collections.Generic;
using System.Text;

namespace VTServerStressTestDemo
{
    public class SocketReceivedInfoEvent : EventArgs
    {
        public PACKET_HEADER PacketHeader { get; set; }
        public byte[] ExtraData { get; set; }
    }
}

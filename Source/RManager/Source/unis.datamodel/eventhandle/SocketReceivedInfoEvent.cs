using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace unis.datamodel
{
    public class SocketReceivedInfoEvent : EventArgs
    {
        public PACKET_HEADER PacketHeader { get; set; }
        public byte[] ExtraData { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using unis.datamodel;

namespace unis.socket.server
{
   public interface IServer
   {
       event EventHandler<SocketReceivedInfoEvent> onSocketReceivedInfoEventHandle;

       void Start(int port);
       void Stop();

    }
}

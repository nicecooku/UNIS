using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BEManager.Avigilon
{
    public interface IWebSocket
    {
        event EventHandler<EnrollEventArgs> OnRegUser;
        event EventHandler<LogEventArgs> OnLogMessage;

        void CreateSocket(string address, int port);
        void Close();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WebSockets.Common;
using System.Diagnostics;

namespace BEManager
{
    internal class WebSocketLogger : IWebSocketLogger
    {
        public delegate void LoggerDelegate(string type, string msg);
        public event LoggerDelegate onMessage;

        public delegate void RegUserDelegate(int id, string name);
        public event RegUserDelegate onRegUser;



        public void Information(Type type, string format, params object[] args)
        {
            if (onMessage != null)
                onMessage("Info", string.Format(format, args));
        }

        public void Warning(Type type, string format, params object[] args)
        {
            if (onMessage != null)
                onMessage("Warn", string.Format(format, args));
        }

        public void Error(Type type, string format, params object[] args)
        {
            if (onMessage != null)
                onMessage("Error", string.Format(format, args));
        }

        public void Error(Type type, Exception exception)
        {
            Error(type, "{0}", exception);
        }

        public void RegUser(int id, string name)
        {
            if (onRegUser != null)
                onRegUser(id, name);
        }
    }
}

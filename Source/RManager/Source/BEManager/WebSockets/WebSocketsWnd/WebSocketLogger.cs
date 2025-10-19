using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WebSockets.Common;
using System.Diagnostics;

namespace WebSocketsWnd
{
    internal class WebSocketLogger : IWebSocketLogger
    {
        public delegate void LoggerDelegate(string type, string msg);
        public event LoggerDelegate onMessage;

        public void Information(Type type, string format, params object[] args)
        {
            //Trace.TraceInformation(format, args);
            if (onMessage != null)
                onMessage("Information", string.Format(format, args));
        }

        public void Warning(Type type, string format, params object[] args)
        {
            //Trace.TraceWarning(format, args);
            if (onMessage != null)
                onMessage("Warning", string.Format(format, args));
        }

        public void Error(Type type, string format, params object[] args)
        {
            //Trace.TraceError(format, args);
            if (onMessage != null)
                onMessage("Error", string.Format(format, args));
        }

        public void Error(Type type, Exception exception)
        {
            Error(type, "{0}", exception);
        }

        public void RegUser(int id, string name)
        {
           
        }

    }
}

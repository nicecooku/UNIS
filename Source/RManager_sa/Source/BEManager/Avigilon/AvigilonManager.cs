using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using unis.common;
using unis.datamodel;

namespace BEManager.Avigilon
{
    public class AvigilonManager : IManager
    {
        public event EventHandler<EnrollEventArgs> OnRegUser;
        public event EventHandler<LogEventArgs> OnLogMessage;

        IWebSocket m_WebSocket = null;

        public bool Start()
        {
            string strAddre = SystemConfig.RemoteConfig.Other.Avigilon.Address;
            int nPort = SystemConfig.RemoteConfig.Other.Avigilon.Port;
            //m_WebSocket = new WebSocket_Async();
            //m_WebSocket = new WebSocket_Sync();
            m_WebSocket = new WebSocket_X509();
            m_WebSocket.OnRegUser += m_WebSocket_OnRegUser;
            m_WebSocket.OnLogMessage += m_WebSocket_OnLogMessage;

            m_WebSocket.CreateSocket(strAddre, nPort);

            return true;
        }

        public bool Dispose()
        {
            m_WebSocket.Close();

            return true;
        }

        public void ShowUser()
        {
            // AVIGILON 관리자 동기화 안됨
        }

        void m_WebSocket_OnRegUser(object sender, EnrollEventArgs e)
        {
            if (OnRegUser != null)
                OnRegUser(sender, e);
        }

        void m_WebSocket_OnLogMessage(object sender, LogEventArgs e)
        {
            if (OnLogMessage != null)
                OnLogMessage(sender, e);
        }
    }
}

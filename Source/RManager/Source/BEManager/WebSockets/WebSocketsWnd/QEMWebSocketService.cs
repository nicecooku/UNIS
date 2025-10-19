using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Net.Sockets;
using WebSockets.Server.WebSocket;
using WebSockets.Common;
using System.IO;
using System.Windows.Forms;

namespace WebSocketsWnd
{
    internal class QEMWebSocketService : WebSocketService
    {
        private readonly IWebSocketLogger _logger;

        public QEMWebSocketService(Stream stream, TcpClient tcpClient, string header, IWebSocketLogger logger)
            : base(stream, tcpClient, header, true, logger)
        {
            _logger = logger;
        }

        protected override void OnTextFrame(string text)
        {
            MessageBox.Show("Register User : " + text, "Success!");

            string response = "QEM: " + text;
            base.Send(response); // 결과 전송
            _logger.Information(this.GetType(), response);
                        
        }
    }
}

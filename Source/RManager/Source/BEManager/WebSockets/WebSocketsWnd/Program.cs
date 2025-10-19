// https://www.codeproject.com/Articles/1063910/WebSocket-Server-in-Csharp

using System;
using System.Windows.Forms;

namespace WebSocketsWnd
{
    public class Program
    {               
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainFm());
        }
    }
}

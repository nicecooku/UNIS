using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using unis.common;

namespace BEManager.Avigilon
{
    public class WebSocket_Sync : IWebSocket
    {
        public event EventHandler<EnrollEventArgs> OnRegUser;
        public event EventHandler<LogEventArgs> OnLogMessage;


        Socket m_server;
        Thread m_SocketThread;

        bool m_listening = true;

        public void CreateSocket(string address, int port)
        {
            m_SocketThread = new Thread(new ThreadStart(Listen));
            m_SocketThread.Start();
        }

        public void Close()
        {
            if (m_server != null)
                m_server.Close();

            if (m_SocketThread != null)
                m_SocketThread.Abort();
        }

        private void Listen()
        {
            IPEndPoint ipep = new IPEndPoint(IPAddress.Any, 9875);
            m_server = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            m_server.Bind(ipep);
            m_server.Listen(20);
            while (m_listening)
            {
                Socket client = null;
                try
                {
                    client = m_server.Accept();
                    //client = m_server.BeginAccept();

                    String file = Recieve(client);
                    //FileInfo FI = new FileInfo(file);
                    //client.Send(Header(client, FI));
                    client.Send(Common.GetBytes(file));
                }
                catch { }
                finally
                {
                    if (client != null)
                        client.Close();
                }
            }
        }

        public String Recieve(Socket client)
        {
            String _data_str = "";
            byte[] _data = new byte[4096];
            client.Receive(_data);
            Console.WriteLine(Encoding.Default.GetString(_data).Trim('\0'));
            String[] _buf = Encoding.Default.GetString(_data).Split("\r\n".ToCharArray());
            if (_buf[0].IndexOf("GET") != -1)
            {
                _data_str = _buf[0].Replace("GET ", "").Replace("HTTP/1.1", "").Trim();
            }
            else
            {
                _data_str = _buf[0].Replace("POST ", "").Replace("HTTP/1.1", "").Trim();
            }
            if (_data_str.Trim() == "/")
            {
                _data_str += "index.html";
            }
            int pos = _data_str.IndexOf("?");
            if (pos > 0)
            {
                _data_str = _data_str.Remove(pos);
            }

            return Extract(_data_str);
        }

        private string Extract(string data)
        {
            string[] strArr = data.Split(',');
            if (strArr.Length > 2)
            {
                int nClipper = strArr[0].IndexOf("uid:");
                if (nClipper < 0) return "Fail";
                string strUid = strArr[0].Remove(0, nClipper + 4);
                if (strUid.Length > 8) return "Fail UID is greater than 8 digits.";
                int nUid = Convert.ToInt32(strUid);

                nClipper = strArr[1].IndexOf("name:");
                if (nClipper < 0) return "Fail";
                string name = strArr[1].Remove(0, nClipper + 5);
                if (name.Length > 30) return "Fail Name is greater than 30 byte";

                nClipper = strArr[2].IndexOf("unique:");
                if (nClipper < 0) return "Fail";
                string unique = strArr[2].Remove(0, nClipper + 7);
                if (unique.Length > 30) return "Fail Unique is greater than 20 byte";

                if (OnRegUser != null)
                    OnRegUser(this, new EnrollEventArgs(nUid, name, unique));

                return "Success";
            }
            else
            {
                return "Fail";
            }
        }

        //public byte[] Header(Socket client, FileInfo FI)
        //{
        //    byte[] _data2 = new byte[FI.Length];
        //    try
        //    {
        //        FileStream FS = new FileStream(FI.FullName, FileMode.Open, FileAccess.Read);
        //        FS.Read(_data2, 0, _data2.Length);
        //        FS.Close();

        //        String _buf = "HTTP/1.0 200 ok\r\n";
        //        _buf += "Data: " + FI.CreationTime.ToString() + "\r\n";
        //        _buf += "server: Myung server\r\n";
        //        _buf += "Content-Length: " + _data2.Length.ToString() + "\r\n";
        //        _buf += "content-type:text/html\r\n";
        //        _buf += "\r\n";
        //        client.Send(Encoding.Default.GetBytes(_buf));
        //    }
        //    catch
        //    {
        //        String _buf = "HTTP/1.0 100 BedRequest ok\r\n";
        //        _buf += "server: Myung server\r\n";
        //        _buf += "content-type:text/html\r\n";
        //        _buf += "\r\n";
        //        client.Send(Encoding.Default.GetBytes(_buf));
        //        _data2 = Encoding.Default.GetBytes("Bed Request");
        //    }
        //    return _data2;
        //}






    }
}

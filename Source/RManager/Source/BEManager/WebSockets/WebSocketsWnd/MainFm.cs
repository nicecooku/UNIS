using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WebSockets.Common;
using WebSocketsWnd.Properties;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using WebSockets;
using WebSockets.Events;

namespace WebSocketsWnd
{
    public partial class MainFm : Form
    {
        private static WebSocketLogger _logger;
        WebServer m_server;

        public MainFm()
        {
            InitializeComponent();
        }

        private void btnServerStart_Click(object sender, EventArgs e)
        {
            StreamReader sr = new StreamReader(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "drivers/etc/hosts"));
            string data = sr.ReadToEnd();
            sr.Close();
            if (data.IndexOf("avobiometric.loc") == -1)
            {
                using (StreamWriter w = File.AppendText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "drivers/etc/hosts")))
                {
                    w.WriteLine("127.0.0.1 avobiometric.loc");
                }
            }







            _logger = new WebSocketLogger();
            _logger.onMessage += new WebSocketLogger.LoggerDelegate(_logger_onMessage);
            try
            {
                int port = Settings.Default.Port;
                string webRoot = Settings.Default.WebRoot;
                if (!Directory.Exists(webRoot))
                {
                    string baseFolder = AppDomain.CurrentDomain.BaseDirectory;
                    _logger.Warning(typeof(Program), "Webroot folder {0} not found. Using application base directory: {1}", webRoot, baseFolder);
                    webRoot = baseFolder;
                }

                // used to decide what to do with incoming connections
                ServiceFactory serviceFactory = new ServiceFactory(webRoot, _logger);

                m_server = new WebServer(serviceFactory, _logger);

                if (true) // Certifi Stream (port == 443)
                {
                    X509Certificate2 cert = GetCertificate();
                    m_server.Listen(port, cert);
                }
                else
                {
                    m_server.Listen(port);
                }
            }
            catch (Exception ex)
            {
                SetLogMsg("Error", ex.ToString());

            }
        }

        private void btnServerStop_Click(object sender, EventArgs e)
        {
            if (m_server != null)
                m_server.Dispose();
            m_server = null;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
        }

        void _logger_onMessage(string type, string msg)
        {
            SetLogMsg(type, msg);
        }

        private delegate void SetLogMsgHandle(string type, string msg);
        private void SetLogMsg(string type, string msg)
        {
            if (listView1.InvokeRequired)
            {
                listView1.Invoke(new SetLogMsgHandle(SetLogMsg), new object[] { type, msg });
            }
            else
            {
                ListViewItem lvi = new ListViewItem(type);
                lvi.SubItems.Add(msg);
                listView1.Items.Add(lvi);
            }
        }

        private static X509Certificate2 GetCertificate()
        {
            // it is clearly WRONG to store the certificate and password insecurely on disk like this but this is a demo
            // you would normally use the built in windows certificate store
            string certFile = Settings.Default.CertificateFile;

            //certFile = AppDomain.CurrentDomain.BaseDirectory + certFile;
            if (!File.Exists(certFile))
            {
                throw new FileNotFoundException("Certificate file not found: " + certFile);
            }

            string certPassword = Settings.Default.CertificatePassword;
            var cert = new X509Certificate2(certFile, certPassword);
            _logger.Information(typeof(Program), "Successfully loaded certificate");
            return cert;
        }


    }
}

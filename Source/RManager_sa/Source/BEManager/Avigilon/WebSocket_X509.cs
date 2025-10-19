using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using unis.common;
using unis.datamodel;
using WebSockets;

namespace BEManager.Avigilon
{
    public class WebSocket_X509 : IWebSocket
    {
        private LogManager log = new LogManager(LogType.BEManager);

        public event EventHandler<EnrollEventArgs> OnRegUser;
        public event EventHandler<LogEventArgs> OnLogMessage;

        private static WebSocketLogger _logger;
        WebServer m_server;

        public WebSocket_X509()
        {
            string strRegCertKey = "";
            RegistryKey regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\BEManager\Certificate");
            if (regKey != null)
            {
                strRegCertKey = Convert.ToString(regKey.GetValue("RegCertificate"));
                regKey.Close();
            }

            if (string.IsNullOrEmpty(strRegCertKey) || strRegCertKey.ToLower() == "false")
            {// 인증서 등록
                string certPath = SystemConfig.RemoteConfig.Other.Avigilon.CertificateFile;
                //string certPath = string.Format(@"{Current Path}\cert\avobiometric.cer");
                X509Certificate2 certificate = new X509Certificate2(certPath);
                X509Store trustedpublisherstore = new X509Store(StoreName.TrustedPublisher, StoreLocation.LocalMachine);
                X509Store trustedrootcertatho = new X509Store(StoreName.AuthRoot, StoreLocation.LocalMachine);

                try
                {
                    trustedpublisherstore.Open(OpenFlags.ReadWrite);
                    trustedpublisherstore.Add(certificate);
                    trustedrootcertatho.Open(OpenFlags.ReadWrite);
                    trustedrootcertatho.Add(certificate);

                    strRegCertKey = "true";
                }
                catch (Exception ex)
                {
                    //MessageBox.Show(ex.Message + "\n\n" + ex.StackTrace);

                    log.Error(ex);

                    if (OnLogMessage != null)
                    {
                        LogEventArgs logEvent = new LogEventArgs("Error", ex.Message + " Trace: " + ex.StackTrace);
                        OnLogMessage(this, logEvent);
                    }

                    strRegCertKey = "false";
                }
                finally
                {
                    trustedpublisherstore.Close();
                    trustedrootcertatho.Close();
                }
            }
            //

            regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\BEManager\Certificate");
            if (regKey != null)
            {
                regKey.SetValue("RegCertificate", strRegCertKey);
                regKey.Close();
            }

        }

        public void CreateSocket(string address, int port)
        {
            RegHosts();

            try
            {
                _logger = new WebSocketLogger();
                _logger.onMessage += new WebSocketLogger.LoggerDelegate(_logger_onMessage);
                _logger.onRegUser += _logger_onRegUser;
                //int port = Settings.Default.Port;
                string webRoot = address; // Settings.Default.WebRoot;
                if (!Directory.Exists(webRoot))
                {
                    string baseFolder = AppDomain.CurrentDomain.BaseDirectory;
                    log.Info(string.Format("Webroot folder {0} not found. Using application base directory: {1}", webRoot, baseFolder));
                    webRoot = baseFolder;
                }

                // used to decide what to do with incoming connections
                ServiceFactory serviceFactory = new ServiceFactory(webRoot, _logger, OnRegUser);

                m_server = new WebServer(serviceFactory, _logger);

                if (SystemConfig.RemoteConfig.Other.Avigilon.UseSSL) // Certifi Stream (port == 443)
                {
                    X509Certificate2 cert = GetCertificate();
                    m_server.Listen(port, cert);

                    log.Info("Use SSL");
                }
                else
                {
                    m_server.Listen(port);
                    
                    log.Info("Use NoSSL");
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);

                if (OnLogMessage != null)
                {
                    LogEventArgs logEvent = new LogEventArgs("Error", ex.ToString());
                    OnLogMessage(this, logEvent);
                }
            }

        }


        public void Close()
        {
            m_server.Dispose();
        }

        /// <summary>
        /// Hosts에 추가 등록
        /// </summary>
        private static void RegHosts()
        {

            StreamReader sr = new StreamReader(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "drivers/etc/hosts"));
            string data = sr.ReadToEnd();
            sr.Close();
            if (data.IndexOf("avobiometric.loc") == -1)
            {
                using (StreamWriter w = File.AppendText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "drivers/etc/hosts")))
                {
                    w.WriteLine(Environment.NewLine);
                    w.WriteLine("127.0.0.1 avobiometric.loc");
                }
            }
        }

        private static X509Certificate2 GetCertificate()
        {
            // it is clearly WRONG to store the certificate and password insecurely on disk like this but this is a demo
            // you would normally use the built in windows certificate store
            
            //string certFile = SystemConfig.RemoteConfig.Other.Avigilon.CertificateFile_PFX; // Settings.Default.CertificateFile;
            string certFile = string.Format(@"{0}\{1}", Global.StartupPath, SystemConfig.RemoteConfig.Other.Avigilon.CertificateFile_PFX);
            //string certFile = string.Format(@"{Current Path}\cert\avobiometric.loc.pfx");            
            //certFile = AppDomain.CurrentDomain.BaseDirectory + certFile;

            if (!File.Exists(certFile))
            {
                throw new FileNotFoundException("Certificate file not found: " + certFile);
            }

            byte[] tmpArr = new byte[65];
            unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, SystemConfig.RemoteConfig.Other.Avigilon.CertificateFilePwd);
            string decCertPwd = Common.GetString(tmpArr);            
            var cert = new X509Certificate2(certFile, decCertPwd);
            _logger.Information(typeof(Program), "Successfully loaded certificate");
            return cert;
        }

        void _logger_onMessage(string type, string msg)
        {
            if (OnLogMessage != null)
            {
                LogEventArgs logEvent = new LogEventArgs(type, msg);
                OnLogMessage(this, logEvent);
            }
        }

        void _logger_onRegUser(int id, string name)
        {
            if (OnRegUser != null)
            {
                OnRegUser(this, new EnrollEventArgs(id, name, null));
            }
        }



    }
}

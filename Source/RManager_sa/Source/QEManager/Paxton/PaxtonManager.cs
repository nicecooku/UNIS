using Paxton.Net2.OemClientLibrary;
using PaxtonInterlock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using unis.common;
using unis.datamodel;

namespace QEManager
{
    public class PaxtonManager : IManager
    {
        private LogManager log = new LogManager(LogType.QEManager);

        IOEMInterlock m_oemInterlock = new OEMInterlock();

        public event EventHandler<EnrollEventArgs> OnRegUser;
        public event EventHandler<LogEventArgs> OnLogMessage;

        private const int REMOTE_PORT = 8025;
        private const string REMOTE_HOST = "127.0.0.1";
        private string USERNAME = "System engineer";
        private string PASSWORD = "net2";

        //Thread m_socketCheckThread;
        Thread m_checkUser;
        Thread m_checkNoCard;

        //List<RegUserFm> m_formList = new List<RegUserFm>();

        public bool Start()
        {
            m_oemInterlock.IsConnected = ConnectPaxton();
            if (!m_oemInterlock.IsConnected)
            {
                return false;
            }

            CheckThread checkThread = new CheckThread();
            checkThread.onRegUser += checkThread_onRegUser;

            m_checkUser = new Thread(new ParameterizedThreadStart(checkThread.CheckUsers));
            m_checkUser.Start(m_oemInterlock);

            m_checkNoCard = new Thread(new ParameterizedThreadStart(checkThread.CheckNoCards));
            m_checkNoCard.Start(m_oemInterlock);

            return true;
        }

        public bool Dispose()
        {
            try
            {
                if (m_checkUser != null)
                    m_checkUser.Abort();

                if (m_checkNoCard != null)
                    m_checkNoCard.Abort();

                m_oemInterlock.Dispose();

            }
            catch (Exception ex) { log.Error(ex.Message); }

            return true;
        }

        public void ShowUser()
        {
            int count = 0;
            UserInfo[] users = m_oemInterlock.GetUsers(ref count);

            UserViewFm_Net2 dlg = new UserViewFm_Net2();
            dlg.Users = users;
            dlg.ShowDialog();
        }

        #region Connect Paxton Server
        private bool ConnectPaxton()
        {
            log.Info("Try paxton server connection!");

            bool isSuccess = true;
            //if (!m_oemInterlock.Initialize(REMOTE_HOST, REMOTE_PORT))
            if (!m_oemInterlock.Initialize(SystemConfig.RemoteConfig.Other.Paxton.IpAddress, SystemConfig.RemoteConfig.Other.Paxton.Port))
            {
                isSuccess = false;
                log.Error(string.Format("Initialize failed - msg:{0}", m_oemInterlock.LastErrorMessage));
            }

            if (!m_oemInterlock.AuthenticateUser(SystemConfig.RemoteConfig.Other.Paxton.UserID, SystemConfig.RemoteConfig.Other.Paxton.UserPw))
            {
                isSuccess = false;
                log.Error(string.Format("Unable to authenticate with the credentials supplied - msg:{0}", m_oemInterlock.LastErrorMessage));
            }

            if (isSuccess)
                log.Info("Paxton connection!");

            return isSuccess;
        }
        #endregion

        #region Check Socket Connection
        private bool m_checkThread = true;
        void CheckSocket()
        {
            SocketFunction socFunction = new SocketFunction();

            while (m_checkThread)
            {
                if (m_oemInterlock.IsConnected)
                {
                    int nCount = 0;
                    m_oemInterlock.GetUsers(ref nCount);
                    if (nCount < 1)
                        m_oemInterlock.IsConnected = false;
                }
                else
                {
                    m_oemInterlock.IsConnected = ConnectPaxton();
                }

                Thread.Sleep(20000);
            }

            //m_checkUDB.dbDisconnect();
            //m_checkUDB.svrDisconnect();
        }
        #endregion

        #region Regist User
        void checkThread_onRegUser(IUserView usr, int uid)
        {
            OnRegUser(this, new EnrollEventArgs(uid, string.Format("{0} {1}", usr.FirstName, usr.Surname), usr.UserId.ToString()));

            //if (!ContainShowDlg(uid) && m_formList.Count < 5)
            //{
                //this.Invoke(new MethodInvoker(delegate()
                //{
                //    ShowRegUser(usr, uid);
                //}));           
            //}
        }        
      
        #endregion






    }
}

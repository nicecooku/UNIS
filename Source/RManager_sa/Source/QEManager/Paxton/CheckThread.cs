using Paxton.Net2.OemClientLibrary;
using PaxtonInterlock;
using System;
using System.Collections.Generic;
using System.Threading;
using unis.common;
using unis.datamodel;
using unis.socket;
using unis.socket.client;

namespace QEManager
{
    public class CheckThread
    {
        public delegate void RegUserDelegate(IUserView usr, int uid);
        public event RegUserDelegate onRegUser;

        private LogManager log = new LogManager(LogType.QEManager);

        List<RegUserFm> m_formList = new List<RegUserFm>();

        DBFunction m_dbFunc = new DBFunction();

        List<int> m_delUser = new List<int>();
        private static object _syncDeleteLock = new object();

        #region Check User Thread
        public void CheckUsers(object obj)
        {
            IOEMInterlock m_oemInterlock = (OEMInterlock)obj;

            while (true)
            {            

                //int nUsrCount = 0;
                //UserInfo[] usrs = m_oemInterlock.GetUsers(ref nUsrCount);

                List<IUserView> usrs = m_oemInterlock.GetChangedUser();
                if (usrs == null)
                {
                    log.Debug("No ChangedUser");
                    Thread.Sleep(1000);
                    continue;
                }

                log.Debug(string.Format("ChangedUser Count:{0}", usrs.Count));

                for (int i = 0; i < usrs.Count; i++)
                {
                    if (usrs[i].AccessLevel != "No access" && Convert.ToDateTime(usrs[i].LastUpdated) > DateTime.Now.AddSeconds(-30))
                    {
                        log.Debug(string.Format("ChangedUser ID:{0}", usrs[i].UserId));

                        int nCardCount = 0;
                        ItemList[] cards = m_oemInterlock.GetCardsSet(usrs[i].UserId, ref nCardCount);
                        if (cards != null)
                        {
                            foreach (ItemList card in cards)
                            {
                                if (!SystemConfig.UserInfo.Contains(card.key))
                                {
                                    log.Debug(string.Format("ChangedUser Key:{0}", card.key));

                                    if (onRegUser != null)
                                        onRegUser(usrs[i], card.key);
                                }
                            }
                        }
                        else
                        {// 지문 토큰 없음 삭제

                        }
                    }

                    // 10초전에 권한 없음으로 변경된 사용자
                    if (usrs[i].AccessLevel == "No access" && Convert.ToDateTime(usrs[i].LastUpdated) > DateTime.Now.AddMinutes(-10))
                    {
                        int nCardCount = 0;
                        ItemList[] cards = m_oemInterlock.GetCardsSet(usrs[i].UserId, ref nCardCount);
                        if (cards != null)
                        {
                            foreach (ItemList card in cards)
                            {
                                if (SystemConfig.UserInfo.Contains(card.key))
                                {
                                    lock (_syncDeleteLock)
                                    {
                                        if (m_oemInterlock.IsConnected)
                                            m_delUser.Add(card.key);
                                    }
                                }
                            }
                        }
                        if (m_delUser.Count > 0)
                            DeleteUser(m_oemInterlock);
                    }

                }

                Thread.Sleep(1000);
            }
        }

        public void CheckNoCards(object obj) // Net2 에 지문 Tokens가 있는지 확인 없다면 사용자 삭제
        {
            IOEMInterlock m_oemInterlock = (OEMInterlock)obj;

            while (true)
            {
                List<User> usrList = SystemConfig.UserInfo.GetUsers();

                for (int i = 0; i < usrList.Count; i++)
                {
                    int nCardCount = -1;
                    try
                    {
                        if (string.IsNullOrEmpty(usrList[i].Unique) || m_oemInterlock.GetCardsSet(Convert.ToInt32(usrList[i].Unique), ref nCardCount) != null)
                        {
                            if (nCardCount < 1)
                            {
                                lock (_syncDeleteLock)
                                {
                                    if (m_oemInterlock.IsConnected)
                                        m_delUser.Add(usrList[i].ID);
                                }
                            }
                        }
                    }
                    catch { }

                }
                if (m_delUser.Count > 0)
                    DeleteUser(m_oemInterlock);

                Thread.Sleep(5000);
            }
        }

        #endregion


        void DeleteUser(IOEMInterlock m_oemInterlock)
        {
            try
            {
                int nUsrCount = 0;
                UserInfo[] usrs = m_oemInterlock.GetUsers(ref nUsrCount);
                if (!m_oemInterlock.IsConnected || usrs == null || usrs.Length < 1) // 접속이 안되어 있다면 // 사용자 한명도 안가져 왔다면 접속 안되어 있는걸로
                {
                    m_delUser.Clear();
                    return;
                }

                lock (_syncDeleteLock)
                {
                    foreach (int uid in m_delUser)
                    {
                        if (m_dbFunc.DBDeleteEmploye(uid))
                        {
                            User usr = SystemConfig.UserInfo.GetUser(uid);
                            SystemConfig.UserInfo.Remove(uid);
                            SystemConfig.EmployeeInfo.Remove(uid);
                            //SystemConfig.UserCardInfo.Remove(uid);

                            //dbFunc.DeleteFingerData(id);
                            Global.BioAPI_fastSearch.RemoveUser((uint)uid);

                            //DeleteViewItemWithID(id);

                            m_dbFunc.InsertAutoDownList(JOB.CLASS_EMPLOYE, JOB.PROC_DELETE, uid, usr == null ? Global.NONE_DEFINED : usr.AccessGroup, "");

                            log.Info(string.Format("Delete User not have card!... {0}", uid));
                        }
                    }
                    m_delUser.Clear();
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }

            if (SocketManager.UDBClient.dbType == (int)UDBClient.DefDB.DB_ACCESS)
                System.Threading.Thread.Sleep(500); // 자료 Commit 시간 확보
            else System.Threading.Thread.Sleep(100);
        }
    }
}

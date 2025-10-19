using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
//using Paxton.Net2.OemClientLibrary;
using System.Collections.ObjectModel;
using System.Windows.Forms;
using Paxton.Net2.OemClientLibrary;
using System.Data;
using unis.datamodel;
using unis.common;

namespace PaxtonInterlock
{
    public class OEMInterlock : IOEMInterlock
    {
        private LogManager log = new LogManager(LogType.QEManager);

        private IDepartments m_departmentsSet;
        private IAccessLevels m_accessLevelsSet;
        //        private IIndividualReaderAreas m_readerAreasSet;
        private OemClient m_oemClient;
        //        private IUserView m_thisUser;
        //private IUsers m_usersSet;
        private IDoors _doorsSet;


        private Dictionary<int, string> m_itemsList = new Dictionary<int, string>();
        private Dictionary<int, IUserView> m_usersList = new Dictionary<int, IUserView>();


        public OEMInterlock()
        {
            //_thisClient = new OemClient();

        }

        #region IOEMInterlock 멤버

        public int SampleTest(int first, int seconde)
        {
            return first + seconde;
        }

        public bool Initialize(string remotingHost, int remotingPort)
        {
            try
            {
                m_oemClient = new OemClient(remotingHost, remotingPort);

                m_oemClient.Net2ServerReconnected += m_oemClient_Net2ServerReconnected;
                m_oemClient.Net2ServerDisconnected += m_oemClient_Net2ServerDisconnected;

                if (m_oemClient.LastErrorMessage != null)
                {
                    //string sMessage = m_oemClient.LastErrorMessage;
                    MessageBox.Show(string.Format("[OemClient] LastErrorMessage : {0}", m_oemClient.LastErrorMessage));
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                throw;
            }
        }


        public bool AuthenticateUser(string userName, string password)
        {
            try
            {
                string[] strUserName = userName.Split(',');
                if (strUserName.Length > 1)
                    userName = string.Format("{0} {1}", strUserName[1], strUserName[0]);

                //IUsers m_usersSet = m_oemClient.ViewUserRecords();
                IOperators operators = m_oemClient.GetListOfOperators();
                if (operators == null)
                {
                    MessageBox.Show(string.Format("[GetListOfOperators] LastErrorMessage : {0}", m_oemClient.LastErrorMessage));
                    return false;
                }

                Dictionary<int, string> operatorsList = operators.UsersDictionary();

                foreach (int userID in operatorsList.Keys)
                {
                    try
                    {
                        //MessageBox.Show(string.Format("id:{0}, name:{1}", userID, operatorsList[userID]));

                        if (operatorsList[userID] == userName)
                        {
                            //MessageBox.Show(string.Format("{0} == {1}", operatorsList[userID] , userName));
                            //MessageBox.Show(string.Format("AuthenticateUser id:{0}, pwd:{1}", userID, password));

                            Dictionary<string, int> methodList = m_oemClient.AuthenticateUser(userID, password);

                            if (methodList == null)
                                MessageBox.Show(string.Format("[AuthenticateUser] LastErrorMessage : {0}", m_oemClient.LastErrorMessage));

                            //MessageBox.Show(methodList.Count.ToString());

                            return (methodList != null);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }

                MessageBox.Show("not exist user");
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                throw;
            }

        }

        void m_oemClient_Net2ServerReconnected(object sender, Net2OemReconnectedEventArgs e)
        {
            IsConnected = true;
        }

        void m_oemClient_Net2ServerDisconnected(object sender, Net2OemDisconnectedEventArgs e)
        {
            IsConnected = false;
        }

        public List<IUserView> GetChangedUser()
        {
            //string Surname;
            //if (SystemConfig.RemoteConfig.Other.Paxton.UserID.Contains(","))
            //{
            //    string[] strUserName = SystemConfig.RemoteConfig.Other.Paxton.UserID.Split(new char[] { ',' });
            //    if (strUserName.Length > 1)
            //        Surname = strUserName[1];
            //    else
            //        Surname = SystemConfig.RemoteConfig.Other.Paxton.UserID;
            //}
            //else
            //    Surname = SystemConfig.RemoteConfig.Other.Paxton.UserID;

            DateTime curDT1 = DateTime.Now.AddSeconds(-100);
            string strWhere = string.Format("EventType = 570 and EventDate = '{0:d2}/{1:d2}/{2:d2}' and EventTime > '{3}'",
                curDT1.Day, curDT1.Month, curDT1.Year, curDT1.ToString("HH:mm:ss")
                );
            DateTime curDT2 = DateTime.Now.AddSeconds(+100);
            
           

            List<IUserView> users = null;

            try
            {
                IEvents eventsSet = m_oemClient.ViewEvents(10, strWhere, "EventDate desc, EventTime desc");

                DataSet ds = (DataSet)eventsSet.EventsDataSource;
                DataTable eventsTable = ds.Tables["Event"];
                DataTableReader dr = ds.CreateDataReader(eventsTable);

                while (dr.Read())
                {
                    log.Debug("Read EventSet");

                    string strEventID = (dr["EventID"] == DBNull.Value) ? "" : dr["EventID"].ToString();
                    string strEventDateTime = string.Format("{0:dd-MM-yyyy HH:mm:ss}", dr["EventDateTime"]);
                    string strEventDate = string.Format("{0:dd/mm/yyyy}", dr["EventDate"]);
                    string strEventTime = string.Format("{0:hh:mm:ss}", dr["EventTime"]);
                    string strEventType = dr["EventType"].ToString();
                    string strEventDescription = dr["EventDescription"].ToString();
                    string strEventSubType = (dr["EventSubType"] == DBNull.Value) ? "" : dr["EventSubType"].ToString();
                    string strEventSubDescription = (dr["EventSubDescription"] == DBNull.Value) ? "" : dr["EventSubDescription"].ToString();

                    string strUserID = (dr["UserID"] == DBNull.Value) ? "" : dr["UserID"].ToString();
                    string strUserName1 = (dr["UserName"] == DBNull.Value) ? "" : dr["UserName"].ToString();
                    string strCardNo = (dr["CardNo"] == DBNull.Value) ? "" : dr["CardNo"].ToString();
                    string strDetailes = (dr["Details"] == DBNull.Value) ? "" : dr["Details"].ToString();

                    string strFirstName = (dr["FirstName"] == DBNull.Value) ? "" : dr["FirstName"].ToString();
                    string strMiddleName = (dr["MiddleName"] == DBNull.Value) ? "" : dr["MiddleName"].ToString();
                    string strSurname = (dr["Surname"] == DBNull.Value) ? "" : dr["Surname"].ToString();
                    string strEventDetails = (dr["EventDetails"] == DBNull.Value) ? "" : dr["EventDetails"].ToString();
                    string strDeviceName = (dr["DeviceName"] == DBNull.Value) ? "" : dr["DeviceName"].ToString();

                    //if (strSurname != "System engineer")
                    //    Surname = Surname.Replace(strSurname, "").TrimEnd();

                    if (SystemConfig.RemoteConfig.General.LogLevel.ToUpper() == "DEBUG")
                    {
                        log.Debug(string.Format("--> [strEventSubType == {0} && Admin ID == {1}]", strEventSubType, SystemConfig.RemoteConfig.Other.Paxton.UserID));
                        log.Debug(string.Format("FirstName : {0}", strFirstName));
                        log.Debug(string.Format("MiddleName : {0}", strMiddleName));
                        log.Debug(string.Format("Surname : {0}", strSurname));
                        log.Debug(string.Format("Details : {0}", strDetailes));
                    }

                    string SystemAdmin = string.Format("{0} {1}", strFirstName, strSurname).Trim();
                    if ((strEventSubType == "590" || strEventSubType == "591") && (SystemAdmin == SystemConfig.RemoteConfig.Other.Paxton.UserID))
                    {
                        if (SystemConfig.RemoteConfig.General.LogLevel.ToUpper() == "DEBUG")
                        {
                            log.Debug("Ok [(strEventSubType == 590 || strEventSubType == 591) && (SystemAdmin == SystemConfig.RemoteConfig.Other.Paxton.UserID)]");
                        }

                        string[] strTargetID = strDetailes.Split(',');
                        string sqlWhereClause = null;
                        //if (strTargetID.Length > 1)
                        //    sqlWhereClause = string.Format("FirstName = '{0}' and Surname = '{1}' and (LastUpdated > '{2}' ", strTargetID[1].Trim(), strTargetID[0].Trim(), curDT.ToString("yyyy-MM-dd HH:mm:ss"));
                        //else
                        //    sqlWhereClause = string.Format("(FirstName = '{0}' or Surname = '{0}') and (LastUpdated > '{1}'", strDetailes, curDT.ToString("yyyy-MM-dd HH:mm:ss"));

                        if (strTargetID.Length > 1)
                            sqlWhereClause = string.Format("FirstName = '{0}' and Surname = '{1}' and (LastUpdated > '{2}' and  LastUpdated < '{3}')", strTargetID[1].Trim(), strTargetID[0].Trim(), curDT1.ToString("yyyy-MM-dd HH:mm:ss"), curDT2.ToString("yyyy-MM-dd HH:mm:ss"));
                        else
                            sqlWhereClause = string.Format("(FirstName = '{0}' or Surname = '{0}') and (LastUpdated > '{1}' and LastUpdated < '{2}')", strDetailes, curDT1.ToString("yyyy-MM-dd HH:mm:ss"), curDT2.ToString("yyyy-MM-dd HH:mm:ss"));

                        //if (strTargetID.Length > 1)
                        //    sqlWhereClause = string.Format("FirstName = '{0}' and Surname = '{1}'", strTargetID[1].Trim(), strTargetID[0].Trim());
                        //else
                        //    sqlWhereClause = string.Format("(FirstName = '{0}' or Surname = '{0}'", strDetailes);


                        log.Debug(sqlWhereClause);

                        if (SystemConfig.RemoteConfig.General.LogLevel.ToUpper() == "DEBUG")
                        {
                            IUsers usrview_test = m_oemClient.ViewUserRecords();
                            log.Debug(string.Format("usrview_test count:{0}", usrview_test.UsersList().Count));
                        }
                        //log.Debug("-> m_oemClient.ViewUserRecords");
                        IUsers usrview = m_oemClient.ViewUserRecords(sqlWhereClause);
                        //log.Debug("m_oemClient.ViewUserRecords ->");
                        //log.Debug(string.Format("usrview count:{0}", usrview.UsersList().Count));

                        //if (usrview == null)
                        //{
                        //    log.Debug("ViewUserRecords is null");
                        //}
                        //else
                        //{
                        foreach (KeyValuePair<int, IUserView> idx in usrview.UsersList())
                        {
                            IUserView user = idx.Value;
                            if (users == null) users = new List<IUserView>();
                            users.Add(user);
                        }
                        //}

                        log.Debug(string.Format("User Count :{0}", users == null ? 0 : users.Count));
                        System.Diagnostics.Debug.WriteLine(users.Count);
                        
                    }
                    else
                    {
                        log.Debug("No condition [strEventSubType == 591 && (SystemAdmin == SystemConfig.RemoteConfig.Other.Paxton.UserID)");
                    }
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                log.Debug(ex.ToString());
            }

            return users;
        }

        public UserInfo[] GetUsers(ref int userCount)
        {
            UserInfo[] users = new UserInfo[0]; ;
            try
            {

                users = LoadUsers(null);
                //users = LoadUsers("");
                userCount = users.Length;

                //int nRetryCount = 0;
                //while(userCount <= 0)
                //{
                //    if (nRetryCount > 5) break;

                //    //System.Threading.Thread.Sleep(500);                    
                //    users = LoadUsers(null);                    
                //    userCount = users.Length;
                //    nRetryCount++;
                //}
                return users;
            }
            catch (Exception) { return users; }
            finally
            {
                users = null;
            }
        }

        public ItemList[] GetDepartments(ref int departCount)
        {
            ItemList[] items;
            try
            {
                m_departmentsSet = m_oemClient.ViewDepartments();
                if (m_departmentsSet != null)
                {
                    m_itemsList = m_departmentsSet.DepartmentsDictionary();
                    if (m_itemsList == null)
                        return new ItemList[0];
                    items = new ItemList[m_itemsList.Count];

                    int thisIndex = 0;
                    foreach (int itemId in m_itemsList.Keys)
                    {
                        if (itemId < 100000000)
                        {
                            items[thisIndex].key = itemId;
                            items[thisIndex].value = m_itemsList[itemId];

                            thisIndex++;
                        }
                    }
                    departCount = items.Length;
                }
                else
                {
                    string sMessage = m_oemClient.LastErrorMessage;
                    items = new ItemList[0];
                }
                return items;
            }
            catch (Exception) { return new ItemList[0]; }
        }

        public ItemList[] GetAccessLevels(ref int accessCount)
        {
            ItemList[] items;
            try
            {
                m_itemsList.Clear();
                m_accessLevelsSet = m_oemClient.ViewAccessLevels();
                if (m_accessLevelsSet != null)
                {
                    m_itemsList = m_accessLevelsSet.AccessLevelsDictionary();
                    if (m_itemsList == null)
                        return new ItemList[0];
                    items = new ItemList[m_itemsList.Count];
                    int thisIndex = 0;
                    foreach (int itemId in m_itemsList.Keys)
                    {
                        if (itemId < 100000000)
                        {
                            items[thisIndex].key = itemId;
                            items[thisIndex].value = m_itemsList[itemId];

                            thisIndex++;
                        }
                    }
                    accessCount = items.Length;
                }
                else
                {
                    string sMessage = m_oemClient.LastErrorMessage;
                    items = new ItemList[0];
                }
                return items;
            }
            catch (Exception) { return new ItemList[0]; }
        }

        public ItemList[] GetCards(int userID, ref int cardCount)
        {
            ItemList[] items = new ItemList[0]; ;
            try
            {
                List<int> cardsForUser = m_oemClient.ViewCards(userID);
                if (cardsForUser == null)
                    return new ItemList[0];
                items = new ItemList[cardsForUser.Count];
                int index = 0;
                foreach (int card in cardsForUser)
                {
                    items[index].key = card;
                    items[index].value = "";
                    index++;
                }
                cardCount = items.Length;
                return items;
            }
            catch (Exception) { return items; }
            finally
            {
                items = null;
            }
        }

        public ItemList[] GetCardsSet(int userID, ref int cardCount)
        {
            ItemList[] items = new ItemList[0]; ;
            try
            {
                ICards cards = m_oemClient.ViewCardsSet(userID);
                if (cards != null)
                {
                    ReadOnlyCollection<ICardView> onlys = cards.CardsList();
                    if (onlys != null)
                    {
                        List<int> cardList = new List<int>();
                        foreach (ICardView view in onlys)
                        {
                            if (view.CardType == 9)
                            {
                                cardList.Add(view.CardNo);
                            }
                        }
                        items = new ItemList[cardList.Count];
                        int index = 0;
                        foreach (int card in cardList)
                        {
                            items[index].key = card;
                            items[index].value = "9";
                            index++;
                        }
                        cardCount = items.Length;
                    }
                    return items;
                }
                else
                    return null;
            }
            catch (Exception) { return items; }
            finally
            {
                items = null;
            }
        }


        public Door[] LoadDoorsList()
        {
            try
            {
                _doorsSet = m_oemClient.ViewDoors();
                if (_doorsSet == null)
                    return new Door[0];

                int count = _doorsSet.DoorsDataSource.Tables[0].Rows.Count;
                Door[] doors = new Door[count];

                for (int i = 0; i < count; i++)
                {
                    Door door = new Door();
                    door.name = _doorsSet.DoorsDataSource.Tables[0].Rows[i]["Name"].ToString();
                    door.address = _doorsSet.DoorsDataSource.Tables[0].Rows[i]["Address"].ToString();
                    doors[i] = door;
                }

                if (_doorsSet != null)
                {
                    _doorsSet.DoorsDataSource.Dispose();
                    _doorsSet = null;
                }
                return doors;
            }
            catch (Exception) { return new Door[0]; }
        }

        public bool AddUserRecord(int accessId, int deptId, bool antiPassbackInd, bool alarmUserInd, string fName, string mName, string sName,
            string telNo, string telEx, string pinCode, string pictureFileName, string activateDate, int cardNumber, int cardTypeId,
            bool isActive, string faxNo, string expiryDate, string[] customFields)
        {
            DateTime activationDate, expirationDate;
            if (string.IsNullOrEmpty(activateDate))
                activationDate = new DateTime();
            else
                activationDate = Convert.ToDateTime(activateDate);
            if (string.IsNullOrEmpty(expiryDate))
                expirationDate = new DateTime();
            else
                expirationDate = Convert.ToDateTime(expiryDate);

            try
            {
                return m_oemClient.AddUserRecord(accessId, deptId, antiPassbackInd, alarmUserInd, fName, mName, sName,
                    telNo, telEx, pinCode, pictureFileName, activationDate, cardNumber, cardTypeId,
                    isActive, faxNo, expirationDate, customFields);
            }
            catch (Exception)
            { return false; }
        }

        public bool AddCard(int newCardNo, int cardtypeid, int uid)
        {
            try
            {
                return m_oemClient.AddCard(newCardNo, cardtypeid, uid);
            }
            catch (Exception)
            { return false; }
        }

        public bool AddDepartment(string deptName)
        {
            try
            {
                return m_oemClient.AddDepartment(deptName);
            }
            catch (Exception)
            { return false; }
        }

        public bool UpdateUserRecord(int uId, int accessId, int deptId, bool antiPassbackInd, bool alarmUserInd, string fName, string mName, string sName,
            string telNo, string telEx, string pinCode, string pictureFileName, string activateDate,
            bool activeInd, string faxNo, string expiryDate, string[] customFields)
        {
            DateTime activationDate, expirationDate;
            if (string.IsNullOrEmpty(activateDate))
                activationDate = new DateTime();
            else
                activationDate = Convert.ToDateTime(activateDate);
            if (string.IsNullOrEmpty(expiryDate))
                expirationDate = new DateTime();
            else
                expirationDate = Convert.ToDateTime(expiryDate);
            try
            {
                return m_oemClient.UpdateUserRecord(uId, accessId, deptId, antiPassbackInd, alarmUserInd, fName, mName, sName,
                    telNo, telEx, pinCode, pictureFileName, activationDate,
                    activeInd, faxNo, expirationDate, customFields);
            }
            catch (Exception)
            { return false; }
        }

        public bool UpdateDepartment(int deptId, string deptName)
        {
            try
            {
                return m_oemClient.UpdateDepartment(deptId, deptName);
            }
            catch (Exception)
            { return false; }
        }
        public bool UpdateCard(int modCardNo, int cardType, int uid)
        {
            CardsSet.CardRow cardToModify;// =  CardsSet.CardRow;
            Paxton.Net2.OemClientLibrary.CardsSet.CardDataTable cardDataTable = new Paxton.Net2.OemClientLibrary.CardsSet.CardDataTable();
            cardToModify = cardDataTable.NewCardRow();
            cardToModify.CardNo = modCardNo;
            cardToModify.CardType = cardType;
            cardToModify.UserID = uid;

            return m_oemClient.UpdateCard(cardToModify);
        }

        public bool DeleteCard(int cardNumber)
        {
            try { return m_oemClient.DeleteCard(cardNumber); }
            catch (Exception) { return false; }
        }

        public bool DeleteDepartment(int deptId)
        {
            try { return m_oemClient.DeleteDepartment(deptId); }
            catch (Exception) { return false; }
        }

        public bool DeleteAccessLevel(int accessLevelId)
        {
            try { return m_oemClient.DeleteAccessLevel(accessLevelId); }
            catch (Exception) { return false; }
        }

        public void GetCountInfo(ref int totalUserCount, ref int activeUserCount, ref int lastUserID, ref int departmentCount, ref int accessLevelCount)
        {
            totalUserCount = 0;
            activeUserCount = 0;
            departmentCount = 0;
            accessLevelCount = 0;
            lastUserID = 0;

            IUsers m_usersSet = null;
            try
            {
                // user
                if (m_usersSet != null)
                {
                    m_usersSet.UsersDataSource.Dispose();
                    m_usersSet = null;
                }
                m_usersSet = m_oemClient.ViewUserRecords();
                if (m_usersSet != null)
                {
                    m_usersList = m_usersSet.UsersList();
                    totalUserCount = m_usersList.Count;
                    foreach (KeyValuePair<int, IUserView> idx in m_usersList)
                    {
                        IUserView user = idx.Value;
                        if (user.Active)
                            activeUserCount++;
                        lastUserID = user.UserId;
                    }
                }

                // Department
                GetDepartments(ref departmentCount);
                // Access
                GetAccessLevels(ref accessLevelCount);
            }
            catch (Exception)
            {
                totalUserCount = 0;
                activeUserCount = 0;
                departmentCount = 0;
                accessLevelCount = 0;
                lastUserID = 0;
            }
        }

        //private string lastErrorMessage;
        //public string LastErrorMessage
        //{
        //    get
        //    {
        //        if (m_usersSet == null)
        //            return "Not Init";
        //        lastErrorMessage = m_oemClient.LastErrorMessage;
        //        return lastErrorMessage;
        //    }
        //}


        public bool Dispose()
        {
            if (m_usersList != null)
            {
                m_usersList.Clear();
                m_usersList = null;
            }
            if (m_oemClient != null)
            {
                m_oemClient.Dispose();
                m_oemClient = null;
            }
            return true;
        }


        #endregion

        //Paxton

        private UserInfo[] LoadUsers(string filter)
        {
            IUsers m_usersSet = null;

            if (m_usersSet != null)
            {
                m_usersSet.UsersDataSource.Dispose();
                m_usersSet = null;
            }

            if (m_usersSet == null)
            {

                if (filter == null)
                    m_usersSet = m_oemClient.ViewUserRecords();
                else
                    m_usersSet = m_oemClient.ViewUserRecords(filter);
            }

            if (m_usersSet != null)
            {
                m_usersList = m_usersSet.UsersList();

                if (m_usersList == null)
                    return new UserInfo[0];

                UserInfo[] users = new UserInfo[m_usersList.Count];
                int listCount = 0;

                foreach (KeyValuePair<int, IUserView> idx in m_usersList)
                {
                    IUserView user = idx.Value;
                    users[listCount] = new UserInfo();
                    users[listCount].AccessLevel = user.AccessLevel;
                    users[listCount].AccessLevelId = user.AccessLevelId;
                    users[listCount].Active = user.Active;
                    users[listCount].ActivationDate = user.ActivationDate == null ? "" : user.ActivationDate.ToString("yyyy-MM-dd HH:mm:ss");
                    users[listCount].AlarmUser = user.AlarmUser;
                    users[listCount].AntiPassbackUser = user.AntiPassbackUser;
                    users[listCount].Department = user.Department;
                    users[listCount].DepartmentId = user.DepartmentId;
                    users[listCount].DisplayName = user.DisplayName;
                    users[listCount].ExpiryDate = user.ExpiryDate == null ? "" : user.ExpiryDate.ToString("yyyy-MM-dd HH:mm:ss");
                    users[listCount].Extension = user.Extension;
                    users[listCount].Fax = user.Fax;
                    users[listCount].Field10_50 = user.Field10_50;
                    users[listCount].Field11_50 = user.Field11_50;
                    users[listCount].Field12_50 = user.Field12_50;
                    users[listCount].Field13_Memo = user.Field13_Memo;
                    users[listCount].Field14_50 = user.Field14_50;
                    users[listCount].Field1_100 = user.Field1_100;
                    users[listCount].Field2_100 = user.Field2_100;
                    users[listCount].Field3_50 = user.Field3_50;
                    users[listCount].Field4_50 = user.Field4_50;
                    users[listCount].Field5_50 = user.Field5_50;
                    users[listCount].Field6_50 = user.Field6_50;
                    users[listCount].Field7_50 = user.Field7_50;
                    users[listCount].Field8_50 = user.Field8_50;
                    users[listCount].Field9_50 = user.Field9_50;
                    users[listCount].FirstName = user.FirstName;
                    users[listCount].Global = user.Global;
                    users[listCount].LastArea = user.LastArea;
                    users[listCount].LastAccessTime = user.LastAccessTime == null ? "" : user.LastAccessTime.ToString("yyyy-MM-dd HH:mm:ss");
                    users[listCount].LastAreaId = user.LastAreaId;
                    users[listCount].LastUpdated = user.LastUpdated == null ? "" : user.LastUpdated.ToString("yyyy-MM-dd HH:mm:ss");
                    users[listCount].MiddleName = user.MiddleName;
                    users[listCount].Picture = user.Picture;
                    users[listCount].PIN = user.PIN;
                    users[listCount].Surname = user.Surname;
                    users[listCount].Telephone = user.Telephone;
                    users[listCount].UserId = user.UserId;

                    listCount++;
                }

                m_usersSet = null;
                m_usersList = null;

                return users;
            }
            else
            {
                Console.WriteLine(m_oemClient.LastErrorMessage);
                return new UserInfo[0];
            }
        }

        private void PopulateEventsList(IEvents eventsSet)
        {
            try
            {
                DataSet ds = (DataSet)eventsSet.EventsDataSource;

                DataTable eventsTable = ds.Tables["Event"];
                DataTableReader dr = ds.CreateDataReader(eventsTable);
                ListViewItem nextEvent;

                //this.EventsView.Items.Clear();
                while (dr.Read())
                {
                    nextEvent = new ListViewItem(string.Format("{0:dd/mm/yyyy}", dr["EventDate"]));

                    nextEvent.SubItems.Add(string.Format("{0:hh:mm:ss}", dr["EventTime"]));
                    nextEvent.SubItems.Add((dr["FirstName"] == DBNull.Value) ? "" : dr["FirstName"].ToString());
                    nextEvent.SubItems.Add((dr["MiddleName"] == DBNull.Value) ? "" : dr["MiddleName"].ToString());
                    nextEvent.SubItems.Add((dr["Surname"] == DBNull.Value) ? "" : dr["Surname"].ToString());
                    nextEvent.SubItems.Add((dr["DeviceName"] == DBNull.Value) ? "" : dr["DeviceName"].ToString());
                    nextEvent.SubItems.Add(dr["EventDescription"].ToString());
                    nextEvent.SubItems.Add((dr["EventSubDescription"] == DBNull.Value) ? "" : dr["EventSubDescription"].ToString());

                    //this.EventsView.Items.Add(nextEvent);

                    if (dr["EventType"].ToString() == "570" && dr["EventSubType"].ToString() == "591")
                    {

                    }
                    if (dr["FirstName"] == "kyc")
                    { }
                }
            }
            catch { }
        }

        public bool IsConnected { get; set; }

        public string LastErrorMessage
        {
            get
            {
                return m_oemClient.LastErrorMessage;
            }
        }

    }

    #region STRUCT(구조체)

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public class UserInfo
    {
        //[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]

        [MarshalAs(UnmanagedType.BStr)]
        public string AccessLevel;
        [MarshalAs(UnmanagedType.I4)]
        public int AccessLevelId;
        [MarshalAs(UnmanagedType.BStr)]
        public /*DateTime*/string ActivationDate;
        [MarshalAs(UnmanagedType.Bool)]
        public bool Active;
        [MarshalAs(UnmanagedType.Bool)]
        public bool AlarmUser;
        [MarshalAs(UnmanagedType.Bool)]
        public bool AntiPassbackUser;
        [MarshalAs(UnmanagedType.BStr)]
        public string Department;
        [MarshalAs(UnmanagedType.I4)]
        public int DepartmentId;
        [MarshalAs(UnmanagedType.BStr)]
        public string DisplayName;
        [MarshalAs(UnmanagedType.BStr)]
        public /*DateTime*/string ExpiryDate;
        [MarshalAs(UnmanagedType.BStr)]
        public string Extension;
        [MarshalAs(UnmanagedType.BStr)]
        public string Fax;
        [MarshalAs(UnmanagedType.BStr)]
        public string Field1_100;
        [MarshalAs(UnmanagedType.BStr)]
        public string Field10_50;
        [MarshalAs(UnmanagedType.BStr)]
        public string Field11_50;
        [MarshalAs(UnmanagedType.BStr)]
        public string Field12_50;
        [MarshalAs(UnmanagedType.BStr)]
        public string Field13_Memo;
        [MarshalAs(UnmanagedType.BStr)]
        public string Field14_50;
        [MarshalAs(UnmanagedType.BStr)]
        public string Field2_100;
        [MarshalAs(UnmanagedType.BStr)]
        public string Field3_50;
        [MarshalAs(UnmanagedType.BStr)]
        public string Field4_50;
        [MarshalAs(UnmanagedType.BStr)]
        public string Field5_50;
        [MarshalAs(UnmanagedType.BStr)]
        public string Field6_50;
        [MarshalAs(UnmanagedType.BStr)]
        public string Field7_50;
        [MarshalAs(UnmanagedType.BStr)]
        public string Field8_50;
        [MarshalAs(UnmanagedType.BStr)]
        public string Field9_50;
        [MarshalAs(UnmanagedType.BStr)]
        public string FirstName;
        [MarshalAs(UnmanagedType.Bool)]
        public bool Global;
        [MarshalAs(UnmanagedType.BStr)]
        public /*DateTime*/string LastAccessTime;
        [MarshalAs(UnmanagedType.BStr)]
        public string LastArea;
        [MarshalAs(UnmanagedType.I4)]
        public int LastAreaId;
        [MarshalAs(UnmanagedType.BStr)]
        public /*DateTime*/string LastUpdated;
        [MarshalAs(UnmanagedType.BStr)]
        public string MiddleName;
        [MarshalAs(UnmanagedType.BStr)]
        public string Picture;
        [MarshalAs(UnmanagedType.BStr)]
        public string PIN;
        [MarshalAs(UnmanagedType.BStr)]
        //[MarshalAs(UnmanagedType.LPStr)]
        public string Surname;
        [MarshalAs(UnmanagedType.BStr)]
        public string Telephone;
        //public Guid UserGuid;
        [MarshalAs(UnmanagedType.I4)]
        public int UserId;
        //public Image UserImage ;
        [MarshalAs(UnmanagedType.BStr)]
        public string CardNo;
        [MarshalAs(UnmanagedType.Bool)]
        public bool Batch;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct ItemList
    {
        [MarshalAs(UnmanagedType.I4)]
        public int key;
        [MarshalAs(UnmanagedType.BStr)]
        public string value;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Door
    {
        [MarshalAs(UnmanagedType.BStr)]
        public string name;
        [MarshalAs(UnmanagedType.BStr)]
        public string address;
    }

    #endregion
}

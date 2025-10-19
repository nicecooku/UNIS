using System;
using XProtect_AccesControl.Plugin;
using VideoOS.Platform.AccessControl.Plugin;
using System.Threading;
using VideoOS.Platform;
using XProtect_AccesControl.Reference;
using System.Reflection;

namespace XProtect_AccesControl.Managers
{
    /// <summary>
    /// This class is used when a configuration is received, checked and saved by the administrator.
    /// 
    /// It it NOT used when updating the configuration via the ConfigurationManager, as the 
    /// ACConfigurationManager is entirely used for trying to get new configurations.
    /// 
    /// Make sure to keep the accepted live systems apart from the temporary systems fetched via the ACConfigurationManager,
    /// as you may have live connections running to a system, while the administrator tries to update, but then discard the updated configuration set.
    /// </summary>
    public class ConnectionManager : ACConnectionManager
    {
        public enum ConnectionState
        {
            Disconnected,
            Disconnecting,
            Connecting,
            Connected,
            Reconnecting,
            Shutdown
        }

        private UnisClient _demoClient;
        private AccessControlSystem _system;
        private volatile ConnectionState _connectionState = ConnectionState.Disconnected;
        private object _stateLock = new object();
        private object _clientLock = new object();
        private Thread _connectionThread;

        //private ISystem _system;

        //internal XProtect_AccessControlConnectionManager(ISystem system)
        internal ConnectionManager(AccessControlSystem system)
        {
            _system = system;
        }

        /// <summary>
        /// When called the plugin should create the nessesary connection to the access control system in order to receive event, state changes, execute commands etc.
        /// </summary>
        public override void Connect()
        {
            //string strAdmin = _system.Managers.ConfigurationManager.AdminUser;
            //string strPwd = _system.Managers.ConfigurationManager.AdminPassword;



            if (_connectionThread != null)
                return; // TODO: Throw an exception?

            ChangeState(ConnectionState.Connecting);

            // If connection thread is not started then start it now
            // All other logic is in the connection thread
            _connectionThread = new Thread(ConnectionThreadFunction);
            _connectionThread.Name = "Virdi ConnectionManager";
            _connectionThread.IsBackground = true;
            _connectionThread.Start();
        }

        /// <summary>
        /// When called the plugin should close the connection to the access control system.
        /// </summary>
        public override void Disconnect()
        {

            ChangeState(ConnectionState.Shutdown);

            if (_connectionThread != null)
            {
                _connectionThread.Join(); // TODO: Timeout
                _connectionThread = null;
            }
        }

        internal void Close()
        {
            Disconnect();
        }

        private UnisClient GetClientInstance()
        {
            lock (_clientLock)
            {
                return _demoClient;
            }

        }


        public void OnConfigurationUpdate()
        {

            // TODO: Make more refined choice on whether or not it is necessary to reconnect
            // Reconnect to get e.g. new doors working
            try
            {
                Disconnect();
                Connect();
            }
            catch (Exception ex)
            {
                Thread.Sleep(500);
                EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, ex.Message + " " + ex.StackTrace);

            }
        }

        public bool IsConnected
        {
            get { return (_connectionState == ConnectionState.Connected); }
        }

        public ConnectionState CurrentConnectionState
        {
            get { return _connectionState; }
        }

        private void ChangeState(ConnectionState newState)
        {
            lock (_stateLock)
            {
                bool allowed = false;
                switch (newState)
                {
                    case ConnectionState.Shutdown:
                        {
                            allowed = true;
                        }
                        break;
                    case ConnectionState.Connecting:
                        {
                            if (_connectionState == ConnectionState.Disconnected || _connectionState == ConnectionState.Shutdown)
                                allowed = true;
                        }
                        break;
                    case ConnectionState.Connected:
                        {
                            if (_connectionState == ConnectionState.Connecting || _connectionState == ConnectionState.Reconnecting)
                                allowed = true;
                        }
                        break;
                    case ConnectionState.Reconnecting:
                        {
                            if (_connectionState == ConnectionState.Connected)
                                allowed = true;
                        }
                        break;
                    case ConnectionState.Disconnecting:
                        {
                            if (_connectionState == ConnectionState.Connected || _connectionState == ConnectionState.Reconnecting)
                                allowed = true;
                        }
                        break;
                    case ConnectionState.Disconnected:
                        {
                            if (_connectionState == ConnectionState.Disconnecting)
                                allowed = true;
                        }
                        break;
                }

                if (allowed)
                {
                    System.Diagnostics.Debug.WriteLine("Virdi-ACM state change " + _connectionState.ToString() + " -> " + newState.ToString());
                    _connectionState = newState;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Virdi-ACM invalid state change " + _connectionState.ToString() + " -> " + newState.ToString());
                    if (EnvironmentManager.Instance != null)
                        EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "Invalid state change from " + _connectionState.ToString() + " to " + newState.ToString());
                }
            }
        }

        private void ConnectionThreadFunction()
        {
            ConnectionState currentState = ConnectionState.Disconnected;

            while (true)
            {
                ConnectionState newState;
                lock (_stateLock)
                {
                    newState = _connectionState;
                }

                try
                {
                    if (newState != ConnectionState.Shutdown && newState != currentState) // This is to avoid null-reference in StateManager_StateChanged - should be checked in framework layer
                    {
                        _system.Managers.EventManager.OnServerConnectionStateChanged();
                        _system.Managers.StateManager.OnServerConnectionStateChanged();
                    }

                    switch (newState)
                    {
                        case ConnectionState.Connecting:
                            {
                                if (ConnectToServer())
                                {
                                    ChangeState(ConnectionState.Connected);
                                }
                            }
                            break;
                        case ConnectionState.Connected:
                            {
                            }
                            break;
                        case ConnectionState.Disconnected:
                            {
                            }
                            break;
                        case ConnectionState.Disconnecting:
                            {
                                InternalDisconnect();
                                ChangeState(ConnectionState.Disconnected);
                            }
                            break;
                        case ConnectionState.Reconnecting:
                            {
                            }
                            break;
                        case ConnectionState.Shutdown:
                            {
                                InternalDisconnect();
                            }
                            return; // Close thread;
                    }

                }
                catch (Exception e)
                {
                    System.Diagnostics.Debug.WriteLine("Virdi ConnectionThread exception, newState=" + newState.ToString() + " currentState=" + currentState.ToString() + " exception=" + e.Message);
                }

                currentState = newState;
                Thread.Sleep(1000); // TODO: This could be more elegant with an event signalling mechanism
            }
        }


        private void InternalDisconnect()
        {
            lock (_clientLock)
            {
                if (_demoClient != null)
                {
                    _demoClient.Disconnected -= new EventHandler<EventArgs>(_demoClient_Disconnected);
                    _demoClient.Reconnected -= new EventHandler<EventArgs>(_demoClient_Reconnected);
                    _demoClient.DoorControllerEvent -= new EventHandler<UnisClient.DoorControllerEventArgs>(_demoClient_DoorAccessEvent);
                    _demoClient.DoorStatusChangedEvent -= new EventHandler<UnisClient.DoorStatusChangedEventArgs>(_demoClient_DoorStatusChangedEvent);
                    _demoClient.UserChangedEvent -= new EventHandler<UnisClient.UserChangedEventArgs>(_demoClient_UserChangedEvent);
                    _demoClient.Dispose();
                    _demoClient = null;
                }
            }
        }

        private bool ConnectToServer()
        {
            try
            {
                if (_demoClient != null)
                    InternalDisconnect();

                UnisClient demoClient = CreateClient();

                if (demoClient.Connect())
                {
                    //demoClient.Logon()
                    _demoClient = demoClient;
                    return true;
                }
            }
            catch (Exception excp)
            {
                if (EnvironmentManager.Instance != null)
                    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, excp.Message);
            }

            return false;
        }

        private UnisClient CreateClient()
        {

            try
            {
                UnisClient demoClient = new UnisClient(_system, ((ConfigurationManager)_system.ConfigurationManager).Address, ((ConfigurationManager)_system.ConfigurationManager).Port);
                demoClient.Disconnected += new EventHandler<EventArgs>(_demoClient_Disconnected);
                demoClient.Reconnected += new EventHandler<EventArgs>(_demoClient_Reconnected);
                demoClient.DoorControllerEvent += new EventHandler<UnisClient.DoorControllerEventArgs>(_demoClient_DoorAccessEvent);
                demoClient.DoorStatusChangedEvent += new EventHandler<UnisClient.DoorStatusChangedEventArgs>(_demoClient_DoorStatusChangedEvent);
                demoClient.UserChangedEvent += new EventHandler<UnisClient.UserChangedEventArgs>(_demoClient_UserChangedEvent);
                return demoClient;
            }
            catch (Exception e)
            {
                if (EnvironmentManager.Instance != null)
                    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "DemoClient failure " + e.Message);
            }

            return null;
        }

        void _demoClient_DoorStatusChangedEvent(object sender, UnisClient.DoorStatusChangedEventArgs e)
        {
            _system.Managers.StateManager.OnDoorStatusChangedEvent(e.StatusEvent);
        }

        void _demoClient_DoorAccessEvent(object sender, UnisClient.DoorControllerEventArgs e)
        {
            _system.Managers.StateManager.OnAccessEvent(e.ControllerEvent);
        }

        void _demoClient_UserChangedEvent(object sender, UnisClient.UserChangedEventArgs e)
        {
            _system.Managers.CredentialHolderManager.OnUserChangedEvent(e.UserEvent);
        }

        private void _demoClient_Reconnected(object sender, EventArgs e)
        {
            ChangeState(ConnectionState.Connected);
            System.Diagnostics.Debug.WriteLine("_demoClient_Reconnected " + e.ToString());
        }

        private void _demoClient_Disconnected(object sender, EventArgs e)
        {
            ChangeState(ConnectionState.Reconnecting);
            System.Diagnostics.Debug.WriteLine("_demoClient_Disconnected " + e.ToString());
        }

        #region Methods to retrieve data from the connection

        internal EventDescriptor[] GetEventTypes()
        {

            UnisClient client = GetClientInstance();
            if (client == null)
                return null;

            try
            {
                return client.GetEventDescriptors();
            }
            catch (Exception e)
            {
                if (EnvironmentManager.Instance != null)
                    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "exception=" + e.Message + e.StackTrace);
            }

            return null;
        }

        internal DoorDescriptor[] GetDoors()
        {

            UnisClient client = GetClientInstance();
            if (client == null)
                return null;

            try
            {
                return client.GetDoorDescriptors();
            }
            catch (Exception e)
            {
                if (EnvironmentManager.Instance != null)
                    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "exception=" + e.Message + e.StackTrace);
            }

            return null;
        }

        internal DoorStatus GetDoorStatus(/*System.Guid*/int doorId)
        {

            UnisClient client = GetClientInstance();
            if (client == null)
                return null;

            try
            {
                return client.GetDoorStatus(doorId);
            }
            catch (Exception e)
            {
                if (EnvironmentManager.Instance != null)
                    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "exception=" + e.Message + e.StackTrace);
            }

            return null;
        }

        internal UserDescriptor GetUser(/*System.Guid*/int userId)
        {

            UnisClient client = GetClientInstance();
            if (client == null)
                return null;

            try
            {
                return client.GetUserDescriptor(userId);
            }
            catch (Exception e)
            {
                if (EnvironmentManager.Instance != null)
                    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "exception=" + e.Message + e.StackTrace);
            }

            return null;
        }

        internal UserDescriptor[] SearchUser(string searchString)
        {

            UnisClient client = GetClientInstance();
            if (client == null)
            {
                return null;
            }
            try
            {
                return client.SearchUserDescriptor(searchString);
            }
            catch (Exception e)
            {
                if (EnvironmentManager.Instance != null)
                    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "exception=" + e.Message + e.StackTrace);
            }
            return null;
        }

        internal ACCommandResult ExecuteDoorLockCommand(string doorId)
        {
            UnisClient client = GetClientInstance();
            if (client == null)
                return new ACCommandResult(false, "Client instance is null.");

            try
            {
                int doorAddress = Convert.ToInt32(doorId);

                bool result = client.LockDoor(doorAddress);
                if (result)
                {
                    return new ACCommandResult(true);
                }
                return new ACCommandResult(false, "Client.LockDoor() returned false.");
            }
            catch (Exception e)
            {
                if (EnvironmentManager.Instance != null)
                    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "Lock door exception=" + e.Message);
                return new ACCommandResult(false, "Client.LockDoor() raised an exception. Message: " + e.Message);
            }
        }

        internal ACCommandResult ExecuteDoorUnlockCommand(string doorId)
        {
            UnisClient client = GetClientInstance();
            if (client == null)
                return new ACCommandResult(false, "Client instance is null.");

            try
            {
                int doorAddress = Convert.ToInt32(doorId);
                bool result = client.UnlockDoor(doorAddress);
                if (result)
                {
                    return new ACCommandResult(true);
                }
                return new ACCommandResult(false, "Client.UnlockDoor() returned false.");
            }
            catch (Exception e)
            {
                if (EnvironmentManager.Instance != null)
                    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "Unlock door exception=" + e.Message);
                return new ACCommandResult(false, "Client.UnlockDoor() raised an exception. Message: " + e.Message);
            }
        }

        internal ACCommandResult ExecuteDoorOpenCommand(string doorId)
        {

            UnisClient clientInstance = this.GetClientInstance();
            if (clientInstance == null)
            {
                return new ACCommandResult(false, "Client instance is null.");
            }
            try
            {
                int doorAddress = Convert.ToInt32(doorId);
                if (clientInstance.OpenDoor(doorAddress))
                {
                    return new ACCommandResult(true);
                }
                return new ACCommandResult(false, "Client.OpenDoor() returned false.");
            }
            catch (Exception exception)
            {
                if (EnvironmentManager.Instance != null)
                    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "Open door exception=" + exception.Message + exception.StackTrace);
                return new ACCommandResult(false, "Client.OpenDoor() raised an exception. Message: " + exception.Message + exception.StackTrace);
            }
        }

        //internal ACCommandResult ExecuteDoorHoldOpenCommand(string doorId)
        //{
        //    UnisClient clientInstance = this.GetClientInstance();
        //    if (clientInstance == null)
        //    {
        //        return new ACCommandResult(false, "Client instance is null.");
        //    }
        //    try
        //    {
        //        int doorAddress = Convert.ToInt32(doorId);
        //        if (clientInstance.HoldOpenDoor(doorAddress))
        //        {
        //            return new ACCommandResult(true);
        //        }
        //        return new ACCommandResult(false, "Client.HoldDoorOpen() returned false.");
        //    }
        //    catch (Exception exception)
        //    {
        //        if (EnvironmentManager.Instance != null)
        //            EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "Close door exception=" + exception.Message + exception.StackTrace);
        //        return new ACCommandResult(false, "Client.HoldDoorOpen() raised an exception. Message: " + exception.Message + exception.StackTrace);
        //    }
        //}

        //internal ACCommandResult ExecuteDoorCloseCommand(string doorId)
        //{
        //    UnisClient clientInstance = this.GetClientInstance();
        //    if (clientInstance == null)
        //    {
        //        return new ACCommandResult(false, "Client instance is null.");
        //    }
        //    try
        //    {
        //        int doorAddress = Convert.ToInt32(doorId);
        //        if (clientInstance.CloseDoor(doorAddress))
        //        {
        //            return new ACCommandResult(true);
        //        }
        //        return new ACCommandResult(false, "Client.lockDoor() returned false.");
        //    }
        //    catch (Exception exception)
        //    {
        //        if (EnvironmentManager.Instance != null)
        //            EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "Close door exception=" + exception.Message + exception.StackTrace);
        //        return new ACCommandResult(false, "Client.LockDoor() raised an exception. Message: " + exception.Message + exception.StackTrace);
        //    }
        //}

        #endregion








    }
}

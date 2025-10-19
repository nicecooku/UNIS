using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using XProtect_AccesControl.Plugin;
using VideoOS.Platform.AccessControl;
using VideoOS.Platform.AccessControl.Elements;
using VideoOS.Platform.AccessControl.Plugin;
using VideoOS.Platform.AccessControl.TypeCategories;
using XProtect_AccesControl.Resources;
using XProtect_AccesControl.Reference;
using System.Reflection;
using VideoOS.Platform;

namespace XProtect_AccesControl.Managers
{
    /// <summary>
    /// The configuration manager is responsible for getting and applying access control configuration.
    /// 
    /// 2 sets of configuration can be managed at one time (per instance), the running configuration and
    /// a new configuration.
    /// The new coniguration need to be accepted by the administrator before applied, and should NOT be 
    /// applied automatically.
    /// </summary>
    public class ConfigurationManager : ACConfigurationManager
    {
        //private ISystem _system;
        internal static ACCategoryInfo CategoryDoorErrorEvent = new ACCategoryInfo("EventCategoryDoorError", "Door Error", ACCategoryInfo.ACTypes.EventType);

        //------------------------------------------------------------------------------------------
        
        internal static ACEventType EventServerDisconnected = new ACEventType("ESServerDisconnected", "Server disconnected", "", new List<ACProperty>(), new List<string> { ACBuiltInEventTypeCategories.Error });
        internal static ACEventType EventServerConnecting = new ACEventType("ESServerConnecting", "Server connecting", "", new List<ACProperty>(), new List<string> { });
        internal static ACEventType EventServerConnected = new ACEventType("ESServerConnected", "Server connected", "", new List<ACProperty>(), new List<string> { });
        // kyc 추가
        //internal static ACEventType EventCertificationResult = new ACEventType("ESCertificationResult", "Certification result", "", new List<ACProperty>(), new List<string> { });
        
        //------------------------------------------------------------------------------------------
        
        internal static ACStateType StateServerDisconnected = new ACStateType("SSServerDisconnected", "Server disconnected", ACBuiltInIconKeys.ServerDisconnected, new List<ACProperty>(), new List<string> { ACBuiltInStateTypeCategories.ServerStatusConnectionNotConnected, ACBuiltInStateTypeCategories.Warning });
        internal static ACStateType StateServerDisconnecting = new ACStateType("SSServerDisconnecting", "Server disconnecting", ACBuiltInIconKeys.ServerDisconnected, new List<ACProperty>(), new List<string> { ACBuiltInStateTypeCategories.ServerStatusConnectionNotConnected, ACBuiltInStateTypeCategories.Warning });
        internal static ACStateType StateServerConnecting = new ACStateType("SSServerConnecting", "Server connecting", ACBuiltInIconKeys.ServerDisconnected, new List<ACProperty>(), new List<string> { ACBuiltInStateTypeCategories.ServerStatusConnectionNotConnected, ACBuiltInStateTypeCategories.Warning });
        internal static ACStateType StateServerReconnecting = new ACStateType("SSServerReconnecting", "Server reconnecting", ACBuiltInIconKeys.ServerDisconnected, new List<ACProperty>(), new List<string> { ACBuiltInStateTypeCategories.ServerStatusConnectionNotConnected, ACBuiltInStateTypeCategories.Warning });
        internal static ACStateType StateServerConnected = new ACStateType("SSServerConnected", "Server connected", ACBuiltInIconKeys.ServerConnected, new List<ACProperty>(), new List<string> { ACBuiltInStateTypeCategories.ServerStatusConnectionConnected });

        //------------------------------------------------------------------------------------------
        
        internal static ACStateType StateDoorUnlocked = new ACStateType("SDDoorUnlocked", "Unlocked", ACBuiltInIconKeys.DoorClosedUnlocked, new List<ACProperty>(), new List<string> { ACBuiltInStateTypeCategories.DoorStateUnlocked });
        internal static ACStateType StateDoorLocked = new ACStateType("SDDoorLocked", "Locked", ACBuiltInIconKeys.DoorClosedLocked, new List<ACProperty>(), new List<string> { ACBuiltInStateTypeCategories.DoorStateLocked });
        internal static ACStateType StateDoorOpen = new ACStateType("SDDoorOpen", "Open", ACBuiltInIconKeys.DoorOpenUnlocked, new List<ACProperty>(), new List<string> { ACBuiltInStateTypeCategories.DoorStateOpen });
        internal static ACStateType StateDoorClosed = new ACStateType("SDDoorClosed", "Closed", ACBuiltInIconKeys.DoorOpenLocked, new List<ACProperty>(), new List<string> { ACBuiltInStateTypeCategories.DoorStateClosed });
        internal static ACStateType StateDoorClosedUnknown = new ACStateType("SDDoorClosedUnknown", "Door state unknown", ACBuiltInIconKeys.DoorUnknown, new List<ACProperty>(), new List<string> { });
        internal static ACStateType StateTerminalConnected = new ACStateType("SDTerminalConnected", "Terminal connected", ACBuiltInIconKeys.ServerConnected, new List<ACProperty>(), new List<string> { ACBuiltInStateTypeCategories.ServerStatusConnectionConnected});
        internal static ACStateType StateTerminalDisconnected = new ACStateType("SDTerminalDisconnected", "Terminal disconnected", ACBuiltInIconKeys.ServerDisconnected, new List<ACProperty>(), new List<string> { ACBuiltInStateTypeCategories.ServerStatusConnectionNotConnected });

        //------------------------------------------------------------------------------------------
        
        internal static ACCommandType CommandDoorLock = new ACCommandType("CDLockDoor", "Lock", "", new List<ACProperty>(), new List<string> { ACBuiltInCommandTypeCategories.AccessRequest }, 0);
        internal static ACCommandType CommandDoorUnlock = new ACCommandType("CDUnlockDoor", "Unlock", "", new List<ACProperty>(), new List<string> { ACBuiltInCommandTypeCategories.GrantAccess, ACBuiltInCommandTypeCategories.AccessRequest }, 0);
        // add kyc
        internal static ACCommandType CommandDoorOpen = new ACCommandType("CDOpenDoor", "Open", "", new List<ACProperty>(), new List<string> { ACBuiltInCommandTypeCategories.GrantAccess, ACBuiltInCommandTypeCategories.AccessRequest }, 0);
        //internal static ACCommandType CommandHoldOpen = new ACCommandType("CDHoldOpen", "Hold Open", "", new List<ACProperty>(), new List<string> { ACBuiltInCommandTypeCategories.GrantAccess, ACBuiltInCommandTypeCategories.AccessRequest }, 0);
        //internal static ACCommandType CommandDoorClose = new ACCommandType("CDCloseDoor", "Close", "", new List<ACProperty>(), new List<string> { ACBuiltInCommandTypeCategories.AccessRequest }, 0);

        //------------------------------------------------------------------------------------------
        
        // Ids for semi-static type definitions (i.e. depending on configuration from AC system)
        internal static readonly string UnitDoorId = "DoorUnit";
        internal static readonly string UnitAccessPointId = "AccessPointUnit";

        //------------------------------------------------------------------------------------------

        internal string Address = string.Empty;
        internal int Port;
        internal string AdminUser = string.Empty;
        internal string AdminPassword = string.Empty;
        internal int EventPollingPeriodMs;
        internal int EventPollingCount;

        private AccessControlSystem _system;
        private ACConfiguration _configuration = null;

        private Thread _updateConfigurationThread = null;
        private volatile bool _stopUpdateConfigurationThread = true;

        private object _updatingConfigurationLock = new object();
        private TimeSpan _updatingConfigurationConnectionInterval = new TimeSpan(0, 0, 0, 1);
        private int _updatingConfigurationConnectionMaxRetries = 60;

        #region property values

        // Suggestion: place your key properties here, like Address, username, password for your system

        #endregion

        //internal XProtect_AccessControlConfigurationManager(ISystem system, ACConfiguration configuration)
        internal ConfigurationManager(AccessControlSystem system, ACConfiguration configuration)
        {
            _system = system;

            // Store configurtion
            _configuration = configuration;
            if (_configuration == null)
                _configuration = BuildConfiguration(Guid.NewGuid().ToString(), new List<ACElement>());
        }

        public override void ApplyConfiguration(ACConfiguration acConfiguration)
        {
            lock (_updatingConfigurationLock)
            {
                _configuration = acConfiguration;
            }

            _system.Managers.ConnectionManager.OnConfigurationUpdate();
        }

        #region Fetch configuration

        /// <summary>
        /// When called the plugin should start a fetch configuration process. The call should be ignored if an existing 
        /// process is ongoing. 
        /// 
        /// The plugin should call the FireFetchConfigurationStatusChanged() method to signal changes to the fetch 
        /// configuration status (progress).
        /// 
        /// Note that call to this method is made independent of the Connect() and Disconnect() 
        /// calls to the connection manager, and should therefore be handle independently by the plugin.
        /// 
        /// When a new configuration has been fetched, the base method FireFetchConfigurationStatusChanged should be called 
        /// containing the new configuration. (Do NOT apply the configuration to your running instance).
        /// 
        /// If the administrator accepts the configuration, the ApplyConfiguration method is called, if he discards the configuration
        /// is just thrown away and current running instance is excepted to unchanged.
        /// 
        /// If the administrator decide to cancel the fetching, the CancelFetchConfiguration is called, and the background thread should 
        /// send one more FireFetchConfigurationStatusChanged() to indicate 
        /// </summary>
        public override void StartFetchConfiguration()
        {
            // Suggestion: start a new thread that connects to access control system and get configuration
          

            lock (_updatingConfigurationLock)
            {
                if (_updateConfigurationThread == null)
                {
                    _stopUpdateConfigurationThread = false;
                    _updateConfigurationThread = new Thread(UpdateConfigurationThread);
                    _updateConfigurationThread.Name = "Virdi AC system update configuration thread";
                    _updateConfigurationThread.IsBackground = true;
                    _updateConfigurationThread.Start();
                }
            }
        }

        public override void CancelFetchConfiguration()
        {
          
            // Suggestion: set a flag to let the background thread stop its operation
            Thread joinThread = null;
            lock (_updatingConfigurationLock)
            {
                if (_updateConfigurationThread != null)
                {
                    _stopUpdateConfigurationThread = true;
                    joinThread = _updateConfigurationThread;
                }
            }

            if (joinThread != null)
            {
                joinThread.Join();

                lock (_updateConfigurationThread)
                {
                    _updateConfigurationThread = null;
                }
            }
        }


        #endregion

        internal void Close()
        {
            CancelFetchConfiguration();
        }

        private void UpdateConfigurationThread(object state)
        {
          
            List<ACElement> remoteConfiguration = new List<ACElement>();

            UnisClient demoClient = null;

            try
            {
                FireFetchConfigurationStatusChanged(new ACFetchConfigurationStatusChangedEventArgs(0, "Waiting for connection to be established"));

                // TODO: For testing
                Thread.Sleep(2000);

                demoClient = new UnisClient(_system, ((ConfigurationManager)_system.ConfigurationManager).Address, ((ConfigurationManager)_system.ConfigurationManager).Port);

                // Wait for connection to be established
                bool isConnected = false;
                for (int i = 0; i < _updatingConfigurationConnectionMaxRetries; ++i)
                {
                  
                    if (_stopUpdateConfigurationThread)
                        break;

                    if (demoClient.Connect())
                    {
                        // 로그인
                        if (demoClient.Logon(_system.Managers.ConfigurationManager.AdminUser, _system.Managers.ConfigurationManager.AdminPassword))
                        {// 성공
                            isConnected = true;
                        }                       
                        break;
                    }

                    Thread.Sleep(_updatingConfigurationConnectionInterval);
                }

                if (!isConnected)
                {
                    FireFetchConfigurationStatusChanged(new ACFetchConfigurationStatusChangedEventArgs("Unable to establish connection"));
                    return;
                }

                // Retrieve door configuration
                FireFetchConfigurationStatusChanged(new ACFetchConfigurationStatusChangedEventArgs(0.2, "Retrieving door configuration"));

                // TODO: For testing
                Thread.Sleep(2000);

                if (!RetrieveDoorConfiguration(demoClient, remoteConfiguration))
                {
                    FireFetchConfigurationStatusChanged(new ACFetchConfigurationStatusChangedEventArgs("Retrieving door configuration failed"));
                    return;
                }

                // Retrieve event configuration
                FireFetchConfigurationStatusChanged(new ACFetchConfigurationStatusChangedEventArgs(0.6, "Retrieving event configuration"));

                // TODO: For testing
                Thread.Sleep(2000);


                if (!RetrieveEventConfiguration(demoClient, remoteConfiguration))
                {
                    FireFetchConfigurationStatusChanged(new ACFetchConfigurationStatusChangedEventArgs("Retrieving event configuration failed"));
                    return;
                }

                FireFetchConfigurationStatusChanged(new ACFetchConfigurationStatusChangedEventArgs(BuildConfiguration(_configuration.ACServer.Id, remoteConfiguration)));
                
            }
            catch (Exception ex)
            {
                FireFetchConfigurationStatusChanged(new ACFetchConfigurationStatusChangedEventArgs("Unexpected error, message=" + ex.ToString() + ex.StackTrace));
            }
            finally
            {
                if (demoClient != null)
                    demoClient.Dispose();

                _stopUpdateConfigurationThread = true;
                _updateConfigurationThread = null;
            }
        }


        public ACConfiguration CurrentConfiguration { get { return _configuration; } }

        private ACConfiguration BuildConfiguration(string serverId, IEnumerable<ACElement> remoteConfiguration)
        {
            
            List<ACElement> elements = new List<ACElement>(remoteConfiguration);
            FillTypes(elements);

            ACServerType serverType = new ACServerType("VirdiServer", "Virdi Server",
                ACBuiltInIconKeys.ServerConnected,
                new List<ACProperty>(),
                new List<string>(),
                new List<string> { StateServerConnected.Id, StateServerDisconnected.Id, StateServerDisconnecting.Id, StateServerReconnecting.Id, StateServerConnecting.Id },
                new List<string>(),
                new List<string> { EventServerDisconnected.Id, EventServerConnecting.Id, EventServerConnected.Id });
                //new List<string> { EventServerDisconnected.Id, EventServerConnecting.Id, EventServerConnected.Id, EventCertificationResult.Id });

            ACServer server = new ACServer(serverId, "Virdi System on " + Address, ACBuiltInIconKeys.ServerConnected, new List<ACProperty>(), "VirdiServer");

            elements.Add(serverType);
            elements.Add(server);

            return ACConfiguration.CreateACConfiguration(DateTime.UtcNow, elements);
        }

        private bool RetrieveDoorConfiguration(UnisClient demoClient, List<ACElement> elements)
        {
           
            DoorDescriptor[] doors = demoClient.GetDoorDescriptors();
            if (doors == null)
                return false;

            foreach (DoorDescriptor door in doors)
            {
                // Door
                //ACUnit doorUnit = new ACUnit("D" + door.DoorId.ToString(), door.DoorName, ACBuiltInIconKeys.Door, new List<ACProperty> { new ACProperty("doorId", door.DoorId.ToString()) }, UnitDoorId, null);
                ACUnit doorUnit = new ACUnit(door.DoorId.ToString(), door.DoorName, ACBuiltInIconKeys.Door, new List<ACProperty> { new ACProperty("doorId", door.DoorId.ToString()) }, UnitDoorId, null);
                elements.Add(doorUnit);
                // Access points
                elements.Add(new ACUnit("ACP1" + door.DoorId.ToString(), door.DoorName + " access point", ACBuiltInIconKeys.AccessPoint, new List<ACProperty> { }, UnitAccessPointId, doorUnit.Id));
            }

            return true;
        }

        private bool RetrieveEventConfiguration(UnisClient demoClient, List<ACElement> elements)
        {
            
            EventDescriptor[] eventDescriptors = demoClient.GetEventDescriptors();
            if (eventDescriptors == null)
                return false;

            foreach (EventDescriptor eventDescriptor in eventDescriptors)
            {
                //string eventTypeId = "E" + eventDescriptor.EventId.ToString();
                string eventTypeId = eventDescriptor.EventId;

                elements.Add(new ACEventType(eventTypeId, eventDescriptor.EventName, "", 
                    new List<ACProperty>() { new ACProperty("sourcetype", eventDescriptor.SourceType) },
                    //ConvertToCategories(eventDescriptor.EventId, eventDescriptor.EventName)));
                    ConvertToCategories(new Guid(), eventDescriptor.EventName)));
            }        

            return true;
        }

        private void FillTypes(IList<ACElement> elements)
        {
           
            List<string> doorEventTypeIds = new List<string>();
            List<string> accessPointEventTypeIds = new List<string>();
            foreach (ACElement element in elements)
            {
                ACEventType eventType = element as ACEventType;
                if (eventType != null)
                {
                    string sourceType = Util.GetPropertyValue(eventType.Properties, "sourcetype", null);
                    if (sourceType == "Door" || sourceType == "DoorController")
                    {
                        doorEventTypeIds.Add(eventType.Id);
                    }
                    else if (sourceType == "AccessPoint")
                    {
                        accessPointEventTypeIds.Add(eventType.Id);
                    }
                }
            }

            // Unit types
            elements.Add(new ACUnitType(UnitDoorId, "Door Unit", "", new List<ACProperty>(), new List<string> { ACBuiltInUnitTypeCategories.Door }, 
                new List<string> { StateDoorOpen.Id, StateDoorClosed.Id, StateDoorLocked.Id, StateDoorUnlocked.Id, StateDoorClosedUnknown.Id, StateTerminalConnected.Id, StateTerminalDisconnected.Id }, 
                //new List<string> { CommandDoorLock.Id, CommandDoorUnlock.Id, CommandDoorOpen.Id, CommandDoorClose.Id, CommandHoldOpen.Id }, doorEventTypeIds));
                new List<string> { CommandDoorLock.Id, CommandDoorUnlock.Id, CommandDoorOpen.Id }, doorEventTypeIds));
            elements.Add(new ACUnitType(UnitAccessPointId, "Access Point", "", new List<ACProperty>(), new List<string> { ACBuiltInUnitTypeCategories.AccessPoint }, new List<string> { }, new List<string> { }, accessPointEventTypeIds));

            // Event types
            elements.Add(EventServerConnected);
            elements.Add(EventServerConnecting);
            elements.Add(EventServerDisconnected);
            // kyc 추가
            //elements.Add(EventCertificationResult);

            // State types
            elements.Add(StateServerDisconnected);
            elements.Add(StateServerDisconnecting);
            elements.Add(StateServerConnecting);
            elements.Add(StateServerReconnecting);
            elements.Add(StateServerConnected);
            elements.Add(StateDoorOpen);
            elements.Add(StateDoorClosed);
            elements.Add(StateDoorClosedUnknown);
            elements.Add(StateDoorLocked);
            elements.Add(StateDoorUnlocked);
            elements.Add(StateTerminalConnected);
            elements.Add(StateTerminalDisconnected);
            
            // Command types
            elements.Add(CommandDoorLock);
            elements.Add(CommandDoorUnlock);
            elements.Add(CommandDoorOpen);
            //elements.Add(CommandHoldOpen);
            //elements.Add(CommandDoorClose);
        }

        private List<string> ConvertToCategories(Guid eventType, string eventName)
        {
            
            List<string> categories = new List<string>();

            if (eventName.ToLowerInvariant().StartsWith("access denied"))
            {
                categories.Add(ACBuiltInEventTypeCategories.CredentialHolderAccessDenied);
                categories.Add(ACBuiltInEventTypeCategories.AccessRequest);
            }
            else if (eventName.ToLowerInvariant().StartsWith("access granted"))
                categories.Add(ACBuiltInEventTypeCategories.CredentialHolderAccessGranted);
            else if (eventName.ToLowerInvariant().Contains("error"))
                categories.Add(ACBuiltInEventTypeCategories.Error);
            //// For sake of illustration - set certain events to a common custom category
            else if (eventName.ToLowerInvariant().Contains("tampering"))
                categories.Add(CategoryDoorErrorEvent.Id);
            else if (eventName.ToLowerInvariant().Contains("forced open"))
                categories.Add(CategoryDoorErrorEvent.Id);
            else if (eventName.ToLowerInvariant().Contains("power failure"))
                categories.Add(CategoryDoorErrorEvent.Id);

            return categories;
        }

    }

}

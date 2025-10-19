// DoorState, ServerState 이 StateManager 클래스 밑에 클래스로 존재했던걸 따로 분리 시킴

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using XProtect_AccesControl.Plugin;
using XProtect_AccesControl.Resources;
using VideoOS.Platform;
using VideoOS.Platform.AccessControl;
using VideoOS.Platform.AccessControl.Elements;
using VideoOS.Platform.AccessControl.Plugin;
using VideoOS.Platform.AccessControl.TypeCategories;
using System.Threading;
using XProtect_AccesControl.Reference;
using System.Reflection;

namespace XProtect_AccesControl.Managers
{
    /// <summary>
    /// All state management are handled in this class.  
    /// This includes providing current state, and change to current state.
    /// 
    /// The state changes are forwarded from this class to the MIP AC Framework.
    /// 
    /// Typical state handling could be a change in server up/down, 
    /// changes in door transition between open/closed/locked/unlocked
    /// 
    /// State changes are forwarded to the MIP AC Framework by calling the base method:
    /// <code>
    ///     ACState acState = new ACState("Door120", new List<string> { "DoorOpenId" }, ACBuiltInIconKeys.DoorOpen, null);
    ///     List<ACState> acStates = new List<ACState>() { acState };
    ///     FireStatesChanged(acStates);
    /// </code>
    /// </summary>
    public class StateManager : ACStateManager
    {
        //private ISystem _system;

        // Fields
        private Timer _checkMonitoringStateTimer;
        private volatile bool _demoSystemReady;
        private Dictionary<string, ACState> _instanceToCurrentStateDictionary = new Dictionary<string, ACState>();
        private Dictionary</*Guid*/int, DoorState> _monitoredAcus = new Dictionary</*Guid*/int, DoorState>();
        private ServerState _serverState;
        private object _startMonitoringLock = new object();
        private bool TimerActive;

        //private Dictionary<string, ACState> _instanceToCurrentStateDictionary = new Dictionary<string, ACState>();
        //private Dictionary<Guid, DoorState> _monitoredAcus = new Dictionary<Guid, DoorState>();
        //private ServerState _serverState;
        private AccessControlSystem _system;
        //private Timer _checkMonitoringStateTimer;
        //private volatile bool _demoSystemReady = false;
        //private object _startMonitoringLock = new object();

        //internal XProtect_AccessControlStateManager(ISystem system)
        internal StateManager(AccessControlSystem system)
        {
            _system = system;

            // Suggestion: consider to start a background thread updating states, or link with the EventManager
            //      to extract this information.
            //
        }

        public void Init()
        {
            _checkMonitoringStateTimer = new Timer(this.TimerCallback, null, new TimeSpan(-1), new TimeSpan(-1)); // Timer to set up monitoring of devices that failed initially
            _serverState = new ServerState(_system.Managers.ConfigurationManager.CurrentConfiguration.ACServer);
        }

        public void Close()
        {
            _checkMonitoringStateTimer.Dispose();
        }

        /// <summary>
        /// Called by system to get the initial state for a given set of units.
        /// </summary>
        /// <param name="operationableInstanceIds"></param>
        /// <returns></returns>
        public override IEnumerable<ACState> GetStates(IEnumerable<string> operationableInstances)
        {
            List<ACState> acStates = new List<ACState>();
            lock (_instanceToCurrentStateDictionary)
            {
                foreach (string operationableInstance in operationableInstances)
                {
                    ACState state = null;
                    if (_instanceToCurrentStateDictionary.TryGetValue(operationableInstance, out state))
                        acStates.Add(state);
                }
            }
            return acStates;
        }

        private void SignalStateChange(ACState acState)
        {
           
            lock (_instanceToCurrentStateDictionary)
            {
                _instanceToCurrentStateDictionary[acState.OperationableInstanceId] = acState;
            }
            FireStatesChanged(new ACState[] { acState });
        }

        public void OnServerConnectionStateChanged()
        {
           
            _serverState.UpdateConnectionState(_system.Managers.ConnectionManager.CurrentConnectionState);
            SignalStateChange(_serverState.State);
            CheckMonitoringStatus(_system.Managers.ConnectionManager.IsConnected);
        }

        public void OnDoorStatusChangedEvent(DoorStatusEvent doorStatusEvent)
        {
          
            lock (_monitoredAcus)
            {
                // Find the corresponding ACUnit
                DoorState doorState;
                if (_monitoredAcus.TryGetValue(doorStatusEvent.Status.DoorId, out doorState))
                {
                    if (EnvironmentManager.Instance != null)
                        EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "Received status event on monitored door " + doorStatusEvent.Status.DoorId.ToString());

                    doorState.UpdateState(doorStatusEvent.Status);
                    SignalStateChange(doorState.State);
                }
                else
                {
                    if (EnvironmentManager.Instance != null)
                        EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, "Received status event on non-monitored ACU " + doorStatusEvent.Status.DoorId.ToString());

                    this._checkMonitoringStateTimer.Change(0x1388, 0x5b8d80);
                }
            }
        }

        public void OnAccessEvent(DoorControllerEvent accessEvent)
        {
            //if (EnvironmentManager.Instance != null)
            //    EnvironmentManager.Instance.Log(true, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("accessEvent.DoorId:{0}", accessEvent.DoorId));

            lock (_monitoredAcus)
            {
                // Find the corresponding ACUnit
                DoorState doorState;
                if (_monitoredAcus.TryGetValue(accessEvent.DoorId, out doorState))
                {
                    //string eventTypeID = "E"+accessEvent.EventId;                 

                    // TODO: Consider using datetime from eventView
                    //_system.Managers.EventManager.FireDoorAccessEvent(eventTypeID, doorState.Door, DateTime.UtcNow, accessEvent.UserId);

                    _system.Managers.EventManager.FireDoorAccessEvent(accessEvent.EventId, doorState.Door, DateTime.UtcNow, accessEvent.UserId);

                }
            }
        }

        private void CheckMonitoringStatus(bool isConnected)
        {
            //if (EnvironmentManager.Instance != null)
            //    EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("isConnected:{0}", isConnected));

            lock (_startMonitoringLock)
            {
                if (isConnected)
                {
                    // Start monitoring status on all relevant units - could consider only getting new state if DemoClient was not down
                    _demoSystemReady = true;
                    StartAcuMonitoring();
                }
                else
                {
                    _demoSystemReady = false;
                    lock (_monitoredAcus)
                    {
                        // Put all monitored units in an "unknown" state
                        foreach (DoorState doorState in _monitoredAcus.Values)
                        {
                            doorState.IsMonitored = false;
                            doorState.SetStateUnknown();
                            // TODO: Would be nice to be able to do a bulk signalling outside the lock
                            SignalStateChange(doorState.State);
                        }
                    }
                }
            }
        }

        private void StartAcuMonitoring()
        {
            //if (EnvironmentManager.Instance != null)
            //    EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format(""));

            try
            {
                ACConfiguration configuration = _system.Managers.ConfigurationManager.CurrentConfiguration;
                if (configuration == null)
                    return;

                IEnumerable<ACUnit> units = configuration.ACElements.OfType<ACUnit>();

                int failedDevices = 0;
                foreach (ACUnit acUnit in units)
                {
                    string doorIdString = Util.GetPropertyValue(acUnit.Properties, "doorId", null);
                    //Guid doorId;
                    int doorid = Convert.ToInt32(doorIdString);

                    //if (Guid.TryParse(doorIdString, out doorId))
                    if (!string.IsNullOrEmpty(doorIdString))
                    {
                        DoorStatus door = null;
                        DoorState doorState;
                        bool isMonitored = false;
                        lock (_monitoredAcus)
                        {
                            //if (!_monitoredAcus.TryGetValue(doorId, out doorState))
                            if (!_monitoredAcus.TryGetValue(doorid, out doorState))
                                doorState = new DoorState(acUnit);

                            isMonitored = doorState.IsMonitored;
                        }

                        // If not already monitored (and thus with a known state) then start that
                        if (!isMonitored)
                        {
                            door = _system.Managers.ConnectionManager.GetDoorStatus(doorid);

                            if (door == null)
                                failedDevices++;
                        }

                        lock (_monitoredAcus)
                        {
                            if (door != null)
                            {
                                _monitoredAcus[doorid] = doorState;
                                doorState.IsMonitored = true;
                                doorState.UpdateState(door);
                                SignalStateChange(doorState.State);
                            }
                        }
                    }
                }

                if (failedDevices > 0)
                    _checkMonitoringStateTimer.Change(new TimeSpan(0, 0, 5), new TimeSpan(-1)); // Try again in 5 seconds

            }
            catch (Exception ex)
            {
                if (EnvironmentManager.Instance != null)
                    EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("exception:{0}", ex.ToString()));

                _checkMonitoringStateTimer.Change(new TimeSpan(0, 0, 5), new TimeSpan(-1)); // Try again in 5 seconds
            }
        }

        private void TimerCallback(Object state)
        {
            lock (_startMonitoringLock)
            {
                if (_demoSystemReady)
                    StartAcuMonitoring();
            }
        }




    }


}

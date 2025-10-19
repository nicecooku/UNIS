using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using XProtect_AccesControl.Plugin;
using XProtect_AccesControl.Resources;
using VideoOS.Platform;
using VideoOS.Platform.AccessControl.Elements;
using VideoOS.Platform.AccessControl.Plugin;
using VideoOS.Platform.AccessControl.TypeCategories;
using System.Reflection;

namespace XProtect_AccesControl.Managers
{
    public delegate void AccessControllerConnectedStateChange(Uri uri, bool connected);

    /// <summary>
    /// All events coming from the Access Control System should be converted to a ACEvent using the 
    /// available ACEventTypes.
    /// </summary>
    public class EventManager : ACEventManager
    {
        public enum UpdatingConfigurationEvents
        {
            InProgress,
            Succeeded,
            Failed
        }

        //private ISystem _system;
        private AccessControlSystem _system;

        //internal XProtect_AccessControlEventManager(ISystem system)
        internal EventManager(AccessControlSystem system)
        {
            _system = system;

            //Sugestion: start your background thread here to receive events from your 
            //      access control system (perhaps controlled by the connection manager?)

            // All new events should be converted into ACEvent, and forwarded into the MIP AC framework
            //      via a call to the base method:
            //         protected void FireEventsOccurred(IEnumerable<ACEvent> acEvents)

        }

        public void Close()
        {
        }

        private void SignalEvent(ACEvent acEvent)
        {
            FireEventsOccurred(new ACEvent[] { acEvent });
        }

        public static IEnumerable<ACUnit> GetChildren(ACConfiguration configuration, ACUnit parent)
        {
            List<ACUnit> childUnits = new List<ACUnit>();
            //verify the ParentUnit on the ACUnits
            foreach (ACUnit acUnit in configuration.ACElements.OfType<ACUnit>())
            {
                if (!string.IsNullOrEmpty(acUnit.ParentUnitId) && acUnit.ParentUnitId == parent.Id)
                {
                    childUnits.Add(acUnit);
                }
            }

            return childUnits;
        }

        public void FireDoorAccessEvent(string eventTypeId, ACUnit door, DateTime time, int userId)
        {
                     
            ACUnit sourceUnit = door;

            // Lookup event type
            ACEventType acEventType = null;
            IEnumerable<ACEventType> eventTypes = _system.Managers.ConfigurationManager.CurrentConfiguration.ACElements.OfType<ACEventType>();
            foreach (ACEventType eventType in eventTypes)
            {
                if (eventType.Id == eventTypeId)
                {
                    acEventType = eventType;
                    break;
                }
            }

            if (acEventType != null)
            {
                string sourceType = Util.GetPropertyValue(acEventType.Properties, "sourcetype", null);
                if (!string.IsNullOrEmpty(sourceType))
                {
                    if (sourceType == "AccessPoint")
                    {
                        // Find child unit of access point category
                        // TODO: For now just use first access point found
                        IEnumerable<ACUnit> childUnits = GetChildren(_system.Managers.ConfigurationManager.CurrentConfiguration, door);
                        foreach (ACUnit child in childUnits)
                        {
                            if (child.InstanceTypeId == ConfigurationManager.UnitAccessPointId)
                            {
                                sourceUnit = child;
                                break;
                            }
                        }
                    }
                }
            }

            List<ACProperty> properties = new List<ACProperty>();
            List<string> relatedElementIds = new List<string>();
            List<string> relatedCredentialHolderIds = new List<string>();
           
            if (userId > 0)
                relatedCredentialHolderIds.Add(userId.ToString());
            ACEvent acEvent = new ACEvent(Guid.NewGuid().ToString(), eventTypeId, sourceUnit.Id, time, string.Empty, string.Empty, relatedCredentialHolderIds, null, null);

            //if (EnvironmentManager.Instance != null)
            //    EnvironmentManager.Instance.Log(false, "Virdi-ACM: " + MethodBase.GetCurrentMethod().Name, string.Format("eventTypeId:{0}, sourceUnit.Id:{1}", eventTypeId, sourceUnit.Id));

            SignalEvent(acEvent);

            //acEvent = new ACEvent(Guid.NewGuid().ToString(), "ESCertificationResult", sourceUnit.Id, time, string.Empty, string.Empty, relatedCredentialHolderIds, null, null);
            //SignalEvent(acEvent);

            //acEvent = new ACEvent(Guid.NewGuid().ToString(), "ESCertificationResult1", sourceUnit.Id, time, string.Empty, string.Empty, relatedCredentialHolderIds, null, null);
            //SignalEvent(acEvent);


            //acEvent = new ACEvent(Guid.NewGuid().ToString(), "Certification result", sourceUnit.Id, time, string.Empty, string.Empty, relatedCredentialHolderIds, null, null);
            //SignalEvent(acEvent);

            //acEvent = new ACEvent(Guid.NewGuid().ToString(), ACBuiltInEventTypeCategories.AccessRequest, sourceUnit.Id, time, string.Empty, string.Empty, relatedCredentialHolderIds, relatedElementIds, properties);
            //SignalEvent(acEvent);

            //acEvent = new ACEvent(Guid.NewGuid().ToString(), ACBuiltInEventTypeCategories.CredentialHolderAccessGranted, sourceUnit.Id, time, string.Empty, string.Empty, relatedCredentialHolderIds, relatedElementIds, properties);
            //SignalEvent(acEvent);
            
        }

        public void FireUpdatingConfiguration(UpdatingConfigurationEvents evt)
        {
           
            switch (evt)
            {
                case UpdatingConfigurationEvents.InProgress:
                    break;
                case UpdatingConfigurationEvents.Failed:
                    break;
                case UpdatingConfigurationEvents.Succeeded:
                    break;
            }
        }

        public void OnServerConnectionStateChanged()
        {
           
            ACConfiguration configuration = _system.Managers.ConfigurationManager.CurrentConfiguration;
            ACEventType eventType = null;

            switch (_system.Managers.ConnectionManager.CurrentConnectionState)
            {
                case ConnectionManager.ConnectionState.Connecting:
                case ConnectionManager.ConnectionState.Reconnecting:
                    eventType = ConfigurationManager.EventServerConnecting;
                    break;
                case ConnectionManager.ConnectionState.Connected:
                    eventType = ConfigurationManager.EventServerConnected;
                    break;
                case ConnectionManager.ConnectionState.Disconnected:
                    eventType = ConfigurationManager.EventServerDisconnected;
                    break;
                case ConnectionManager.ConnectionState.Shutdown:
                case ConnectionManager.ConnectionState.Disconnecting:
                    break;
            }

            if (eventType != null)
            {
                SignalEvent(new ACEvent(Guid.NewGuid().ToString(), eventType.Id, configuration.ACServer.Id, DateTime.UtcNow, eventType.Name, string.Empty, null, null, null));
            }
        }





    }
}

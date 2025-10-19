using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VideoOS.Platform.AccessControl;
using VideoOS.Platform.AccessControl.Elements;
using VideoOS.Platform.AccessControl.Plugin;
using XProtect_AccesControl.Managers;

namespace XProtect_AccesControl.Reference
{
    public class DoorState
    {
        public bool IsMonitored = false;

        public DoorState(ACUnit door)
        {
            Door = door;
            SetStateUnknown();
        }

        public ACUnit Door { get; private set; }
        public ACState State { get; private set; }

        public void UpdateState(DoorStatus status)
        {
            if (status.ServerDisconnected)
            { 
                State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateTerminalDisconnected.Id }, ACBuiltInIconKeys.ServerDisconnected, null); 
            }
            else
            {
                if (status.AccessPoint)
                    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorClosedUnknown.Id }, ACBuiltInIconKeys.AccessPoint, null);
                else if (status.Command)
                    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorClosedUnknown.Id }, ACBuiltInIconKeys.Command, null);
                else if (status.Controller)
                    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorClosedUnknown.Id }, ACBuiltInIconKeys.Controller, null);
                else if (status.ControllerConnected)
                    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorClosedUnknown.Id }, ACBuiltInIconKeys.ControllerConnected, null);
                else if (status.ControllerDisconnected)
                    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorClosedUnknown.Id }, ACBuiltInIconKeys.ControllerDisconnected, null);
                else if (status.ControllerUnknown)
                    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorClosedUnknown.Id }, ACBuiltInIconKeys.ControllerUnknown, null);
                else if (status.Door)
                    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorLocked.Id }, ACBuiltInIconKeys.Door, null);
                else if (status.DoorClosed)
                    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorClosed.Id }, ACBuiltInIconKeys.DoorClosed, null);
                else if (status.DoorClosedLocked)
                    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorLocked.Id }, ACBuiltInIconKeys.DoorClosedLocked, null);
                else if (status.DoorClosedUnlocked)
                    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorUnlocked.Id }, ACBuiltInIconKeys.DoorClosedUnlocked, null);
                else if (status.DoorError)
                    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorClosedUnknown.Id }, ACBuiltInIconKeys.DoorError, null);
                else if (status.DoorOpen)
                    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorOpen.Id }, ACBuiltInIconKeys.DoorOpen, null);
                else if (status.DoorOpenLocked)
                    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorLocked.Id }, ACBuiltInIconKeys.DoorOpenLocked, null);
                else if (status.DoorOpenUnlocked)
                    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorUnlocked.Id }, ACBuiltInIconKeys.DoorOpenUnlocked, null);
                else if (status.DoorUnknown)
                    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorClosedUnknown.Id }, ACBuiltInIconKeys.DoorUnknown, null);
                else if (status.None)
                    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorClosedUnknown.Id }, ACBuiltInIconKeys.None, null);
                else if (status.Server)
                    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorClosedUnknown.Id }, ACBuiltInIconKeys.Server, null);                
                else if (status.ServerUnknown)
                    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorClosedUnknown.Id }, ACBuiltInIconKeys.ServerUnknown, null);
                else
                    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorClosedUnknown.Id }, ACBuiltInIconKeys.ServerUnknown, null);
            }



            //if (status.ServerConnected)
            //{
            //List<string> stateType = new List<string>();

            //string iconKey = ACBuiltInIconKeys.ServerConnected;
            //if (status.IsOpen)
            //{
            //    //stateType.Add(ConfigurationManager.StateDoorOpen.Id);
            //    //iconKey = ACBuiltInIconKeys.DoorOpen;
            //    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorOpen.Id, ConfigurationManager.StateDoorLocked.Id }, ACBuiltInIconKeys.DoorOpenLocked, null); return;
            //}
            //if (status.IsLocked)
            //{
            //    stateType.Add(ConfigurationManager.StateDoorLocked.Id);
            //    iconKey = ACBuiltInIconKeys.DoorOpenLocked;
            //    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorLocked.Id }, ACBuiltInIconKeys.DoorOpenLocked, null); return;
            //}
            //if (status.IsUnloack)
            //{
            //    stateType.Add(ConfigurationManager.StateDoorUnlocked.Id);
            //    iconKey = ACBuiltInIconKeys.DoorOpenUnlocked;
            //    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorUnlocked.Id }, ACBuiltInIconKeys.DoorOpenUnlocked, null); return;
            //}
            //if (status.IsClosed)
            //{
            //    stateType.Add(ConfigurationManager.StateDoorClosed.Id);
            //    iconKey = ACBuiltInIconKeys.DoorClosed;
            //    //State = new ACState(Door.Id, stateType, ACBuiltInIconKeys.DoorClosed, null);
            //}

            //stateType.Add(ConfigurationManager.StateServerConnected.Id);
            //State = new ACState(Door.Id, stateType, iconKey, null);

            // --------------------------------------------------------------------------------------------------------------------------

            //if (status.IsOpen)
            //    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorOpen.Id }, ACBuiltInIconKeys.DoorOpen, null);
            //else if (status.IsClosed)
            //    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorClosed.Id }, ACBuiltInIconKeys.DoorClosed, null);
            //else if (status.IsLocked)
            //    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorLocked.Id }, ACBuiltInIconKeys.DoorOpenLocked, null);
            //else if (status.IsUnlock)
            //    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorUnlocked.Id, }, ACBuiltInIconKeys.DoorOpenUnlocked, null);
            //else
            //    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorClosedUnknown.Id, ConfigurationManager.StateDoorLocked.Id }, ACBuiltInIconKeys.Door, null);

            //}
            //else
            //{
            //    State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorClosedUnknown.Id }, ACBuiltInIconKeys.ServerDisconnected, null);
            //}

            // --------------------------------------------------------------------------------------------------------------------------


            //if (status.IsOpen)
            //{
            //    if (status.IsLocked)
            //    {
            //        State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorOpen.Id, ConfigurationManager.StateDoorLocked.Id }, ACBuiltInIconKeys.DoorOpenLocked, null);
            //    }
            //    else
            //    {
            //        State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorOpen.Id, ConfigurationManager.StateDoorUnlocked.Id }, ACBuiltInIconKeys.DoorOpenUnlocked, null);
            //    }
            //}
            //else
            //{
            //    if (status.IsLocked)
            //    {
            //        State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorClosed.Id, ConfigurationManager.StateDoorLocked.Id, }, ACBuiltInIconKeys.DoorClosedLocked, null);
            //    }
            //    else
            //    {
            //        State = new ACState(Door.Id, new List<string> { ConfigurationManager.StateDoorClosed.Id, ConfigurationManager.StateDoorUnlocked.Id }, ACBuiltInIconKeys.DoorClosedUnlocked, null);
            //    }
            //}
        }

        public void SetStateUnknown()
        {
            State = new ACState(Door.Id, new List<string>() { ConfigurationManager.StateDoorClosedUnknown.Id }, ACBuiltInIconKeys.DoorUnknown, null);            
        }
    }
}

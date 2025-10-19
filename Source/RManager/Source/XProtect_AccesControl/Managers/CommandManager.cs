using System;
//using System.Collections.Generic;
//using System.Collections.ObjectModel;
using System.Linq;
using XProtect_AccesControl.Plugin;
using XProtect_AccesControl.Resources;
using VideoOS.Platform.AccessControl;
using VideoOS.Platform.AccessControl.Elements;
using VideoOS.Platform.AccessControl.Plugin;
using VideoOS.Platform.AccessControl.TypeCategories;

namespace XProtect_AccesControl.Managers
{
    /// <summary>
    /// Handle command to control the Access Control system
    /// 
    /// The key function for this class is to execute commands being fired.
    /// 
    /// This template also suggest to have the definition of what commands are
    /// available in this class, and provide to the ConfigurationManager when needed.
    /// </summary>
    public class CommandManager : ACCommandManager
    {
        //private ISystem _system;
        private AccessControlSystem _system;


        //internal XProtect_AccessControlCommandManager(ISystem system)
        internal CommandManager(AccessControlSystem system)
        {
            _system = system;
        }

        public void Close()
        {
        }

        public override ACCommandResult ExecuteCommand(string operationableInstanceId, string commandType)
        {
            //VideoOS.Platform.EnvironmentManager.Instance.Log(true, "Virdi-ACM", string.Format("ExecuteCommand1 operationableInstanceId:{0}, commandTypeId:{1}", operationableInstanceId, commandTypeId));

            //ACUnit acUnit = _system.Managers.ConfigurationManager.CurrentConfiguration.ACElements.FirstOrDefault(e => e is ACUnit && e.Id == operationableInstanceId) as ACUnit;
            //if (acUnit != null && acUnit.InstanceTypeId == ConfigurationManager.UnitDoorId)
            //{
            //    string doorIdString = Util.GetPropertyValue(acUnit.Properties, "doorId", null);
            //    Guid doorId;
            //    if (Guid.TryParse(doorIdString, out doorId))
            //    {
            //        if (commandType.Equals(ConfigurationManager.CommandDoorLock.Id))
            //        {
            //            return _system.Managers.ConnectionManager.ExecuteDoorLockCommand(doorIdString);
            //        }
            //        else if (commandType.Equals(ConfigurationManager.CommandDoorUnlock.Id))
            //        {
            //            return _system.Managers.ConnectionManager.ExecuteDoorUnlockCommand(doorIdString);
            //        }
            //        else if (commandType.Equals(ConfigurationManager.CommandDoorOpen.Id))
            //        {
            //            return this._system.Managers.ConnectionManager.ExecuteDoorOpenCommand(doorIdString);
            //        }
            //    }
            //}

            //return new ACCommandResult(false, "Invalid parameters passed to ExecuteCommand()");

            return ExecuteCommand(operationableInstanceId, commandType, "virdi user");

        }

        public override ACCommandResult ExecuteCommand(string operationableInstanceId, string commandTypeId, string vmsUsername)
        {
            try
            {
                string doorId = operationableInstanceId;

                if (commandTypeId == ConfigurationManager.CommandDoorLock.Id)
                {
                    return this._system.Managers.ConnectionManager.ExecuteDoorLockCommand(doorId);                  
                }
                else if (commandTypeId == ConfigurationManager.CommandDoorUnlock.Id)
                {
                    return this._system.Managers.ConnectionManager.ExecuteDoorUnlockCommand(doorId);                    
                }
                else if (commandTypeId == ConfigurationManager.CommandDoorOpen.Id)
                {
                    return this._system.Managers.ConnectionManager.ExecuteDoorOpenCommand(doorId);                    
                }
               
                //else if (commandTypeId == ConfigurationManager.CommandDoorClose.Id)
                //{
                //    //return this._system.Managers.ConnectionManager.ExecuteDoorCloseCommand(doorId);
                //    return new ACCommandResult(false, "Unsupported function");
                //}
                //else if (commandTypeId == ConfigurationManager.CommandHoldOpen.Id)
                //{
                //    //return this._system.Managers.ConnectionManager.ExecuteDoorHoldOpenCommand(doorId);
                //    return new ACCommandResult(false, "Unsupported function");
                //}

                return new ACCommandResult(false, "Unknown Command Type");
            }
            catch (Exception exception)
            {
                return new ACCommandResult(false, exception.Message);
            }

        }


    }
}

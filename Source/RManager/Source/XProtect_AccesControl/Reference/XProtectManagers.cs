using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using XProtect_AccesControl.Managers;
using XProtect_AccesControl.Plugin;

namespace XProtect_AccesControl.Reference
{
    public class XProtectManagers : ISystem
    {
        public ConnectionManager ConnectionManager { get; private set; }
        public ConfigurationManager ConfigurationManager { get; private set; }
        public CredentialHolderManager CredentialHolderManager { get; private set; }
        public CommandManager CommandManager { get; private set; }
        public StateManager StateManager { get; private set; }
        public EventManager EventManager { get; private set; }

        public XProtectManagers(ConnectionManager connectionManager, ConfigurationManager configurationManager, CredentialHolderManager credentialHolderManager, StateManager stateManager, CommandManager commandManager, EventManager eventManager)
        {
            ConnectionManager = connectionManager;
            ConfigurationManager = configurationManager;
            CredentialHolderManager = credentialHolderManager;
            StateManager = stateManager;
            CommandManager = commandManager;
            EventManager = eventManager;
        }

        public void Init()
        {
            StateManager.Init();
        }

        public void Close()
        {
            ConnectionManager.Close();
            ConfigurationManager.Close();
            CredentialHolderManager.Close();
            StateManager.Close();
            CommandManager.Close();
            EventManager.Close();
            ConnectionManager = null;
            EventManager = null;
            ConfigurationManager = null;
            CredentialHolderManager = null;
            StateManager = null;
            CommandManager = null;
        }
    }
}

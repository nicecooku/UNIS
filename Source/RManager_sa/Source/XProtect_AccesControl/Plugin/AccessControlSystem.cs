using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using XProtect_AccesControl.Managers;
using XProtect_AccesControl.Resources;
using VideoOS.Platform.AccessControl.Plugin;
using VideoOS.Platform;
using System.Reflection;
using XProtect_AccesControl.Reference;

namespace XProtect_AccesControl.Plugin
{
    /// <summary>
    /// A container class for all other key classes.
    /// </summary>
    public class AccessControlSystem : ACSystem
    {
        #region Fields
        //private XProtect_AccessControlConnectionManager ConnectionManager  { get; private set; }
        //private XProtect_AccessControlConfigurationManager ConfigurationManager { get; private set; }
        //private XProtect_AccessControlCredentialHolderManager CredentialHolderManager { get; private set; }
        //private XProtect_AccessControlCommandManager CommandManager { get; private set; }
        //private XProtect_AccessControlStateManager StateManager { get; private set; }
        //private XProtect_AccessControlEventManager EventManager { get; private set; }
        //private List<ACExternalCommand> _externalCommands = new List<ACExternalCommand>();
        #endregion

        #region ACSystem Properties
        //public override ACConnectionManager ConnectionManager
        //{
        //    get { return _connectionManager; }
        //}
        //public override ACConfigurationManager ConfigurationManager
        //{
        //    get { return _configurationManager; }
        //}
        //public override ACCredentialHolderManager CredentialHolderManager
        //{
        //    get { return _credentialHolderManager; }
        //}
        //public override ACCommandManager CommandManager
        //{
        //    get { return _commandManager; }
        //}
        //public override ACStateManager StateManager
        //{
        //    get { return _stateManager; }
        //}
        //public override ACEventManager EventManager
        //{
        //    get { return _eventManager; }
        //}
        //public override IEnumerable<ACExternalCommand> ExternalCommands
        //{
        //    get { return _externalCommands; }
        //}
        #endregion

        #region ISystem Members
        //// Explicit interface implementation (not returning the base class) avoids typecasts by consumer
        //XProtect_AccessControlConnectionManager ISystem.ConnectionManager
        //{
        //    get { return _connectionManager; }
        //}
        //XProtect_AccessControlConfigurationManager ISystem.ConfigurationManager
        //{
        //    get { return _configurationManager; }
        //}
        //XProtect_AccessControlCredentialHolderManager ISystem.CredentialHolderManager
        //{
        //    get { return _credentialHolderManager; }
        //}
        //XProtect_AccessControlCommandManager ISystem.CommandManager
        //{
        //    get { return _commandManager; }
        //}
        //XProtect_AccessControlStateManager ISystem.StateManager
        //{
        //    get { return _stateManager; }
        //}
        //XProtect_AccessControlEventManager ISystem.EventManager
        //{
        //    get { return _eventManager; }
        //}
        #endregion


        private Guid _pluginId;
        private XProtectManagers _managers;
        private IEnumerable<ACExternalCommand> _externalCommands;

        public AccessControlSystem(Guid pluginId)
        {
            _pluginId = pluginId;
        }

        public Guid PluginId { get { return _pluginId; } }
        public XProtectManagers Managers { get { return _managers; } }

        public override ACConnectionManager ConnectionManager
        {
            get { return _managers.ConnectionManager; }
        }

        public override ACConfigurationManager ConfigurationManager
        {
            get { return _managers.ConfigurationManager; }
        }

        public override ACCredentialHolderManager CredentialHolderManager
        {
            get { return _managers.CredentialHolderManager; }
        }

        public override ACCommandManager CommandManager
        {
            get { return _managers.CommandManager; }
        }

        public override ACStateManager StateManager
        {
            get { return _managers.StateManager; }
        }

        public override ACEventManager EventManager
        {
            get { return _managers.EventManager; }
        }

        public override IEnumerable<ACExternalCommand> ExternalCommands
        {
            get { return _externalCommands; }
        }

        /// <summary>
        /// Initialize the system, with an old configuration, saved from last execution, or an almost empty one when
        /// new system is created.
        /// </summary>
        /// <param name="configuration"></param>
        public override void Init(ACConfiguration acConfiguration)
        {
            ConnectionManager connectionManager = new ConnectionManager(this);
            ConfigurationManager configurationManager = new ConfigurationManager(this, acConfiguration);
            CredentialHolderManager credentialHolderManager = new CredentialHolderManager(this);
            StateManager stateManager = new StateManager(this);
            CommandManager commandManager = new CommandManager(this);
            EventManager eventManager = new EventManager(this);
            _managers = new XProtectManagers(connectionManager, configurationManager, credentialHolderManager, stateManager, commandManager, eventManager);
            _managers.Init();
            _externalCommands = new List<ACExternalCommand>()
                {
                    new ACExternalCommand("User administration", "http://www.milestonesys.com", ACExternalCommandTypes.OpenUrlInExternalBrowser, 1),
                    new ACExternalCommand("Reporting", "http://www.google.com", ACExternalCommandTypes.OpenUrlInExternalBrowser, 2),
                };
        }

        public override void Close()
        {
            try
            {
                _managers.Close();
                _managers = null;
            }
            catch (Exception)
            {
            }

        }

        /// <summary>
        /// This method sets the properties relevant for connecting to an Access Control system.
        /// If any properties are incorrect, Exception can be thrown.
        /// </summary>
        /// <param name="properties"></param>
        public override void SetProperties(IEnumerable<ACProperty> properties)
        {
            try
            {
                foreach (ACProperty property in properties)
                {
                    switch (property.Key)
                    {
                        case "ACAddress":
                            _managers.ConfigurationManager.Address = property.Value;
                            break;
                        case "ACPort":
                            int port = _managers.ConfigurationManager.Port;
                            int.TryParse(property.Value, out port); // TODO: Globalization
                            _managers.ConfigurationManager.Port = port;
                            break;
                        case "ACUser":
                            _managers.ConfigurationManager.AdminUser = property.Value;
                            break;
                        case "ACPassword":
                            _managers.ConfigurationManager.AdminPassword = property.Value;
                            break;
                        case "ACEventPollingPeriod":
                            int periodMs = _managers.ConfigurationManager.EventPollingPeriodMs;
                            int.TryParse(property.Value, out periodMs);
                            _managers.ConfigurationManager.EventPollingPeriodMs = periodMs;
                            break;
                        case "ACEventPollingCount":
                            int count = _managers.ConfigurationManager.EventPollingCount;
                            int.TryParse(property.Value, out count);
                            _managers.ConfigurationManager.EventPollingCount = count;
                            break;
                    }
                }
            }
            catch (Exception exception)
            {
                if (EnvironmentManager.Instance != null)
                EnvironmentManager.Instance.Log(true, "Virdi ACM System: " + MethodBase.GetCurrentMethod().Name, exception.Message + " " + exception.StackTrace);
            }

        }
    }
}

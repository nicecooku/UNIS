using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VideoOS.Platform.AccessControl.Elements;
using VideoOS.Platform.AccessControl.Plugin;
using VideoOS.Platform.AccessControl.TypeCategories;
using XProtect_AccesControl.Managers;

namespace XProtect_AccesControl.Reference
{
    public class ServerState
    {
        private static ACStateType ConvertState(ConnectionManager.ConnectionState state)
        {
            ACStateType stateType = null;

            switch (state)
            {
                case ConnectionManager.ConnectionState.Connected:
                    stateType = ConfigurationManager.StateServerConnected;
                    break;
                case ConnectionManager.ConnectionState.Connecting:
                    stateType = ConfigurationManager.StateServerConnecting;
                    break;
                case ConnectionManager.ConnectionState.Reconnecting:
                    stateType = ConfigurationManager.StateServerReconnecting;
                    break;
                case ConnectionManager.ConnectionState.Disconnected:
                    stateType = ConfigurationManager.StateServerDisconnected;
                    break;
                case ConnectionManager.ConnectionState.Disconnecting:
                    stateType = ConfigurationManager.StateServerDisconnecting;
                    break;
                default:
                    stateType = ConfigurationManager.StateServerDisconnected;
                    break;
            }

            return stateType;
        }

        public ServerState(ACServer server)
        {
            Server = server;
            UpdateState();
        }

        public ACServer Server { get; private set; }
        public ACStateType ConnectionState { get; private set; }
        public ACState State { get; private set; }

        public void UpdateConnectionState(ConnectionManager.ConnectionState connectionState)
        {
            ConnectionState = ConvertState(connectionState);
            UpdateState();
        }

        private void UpdateState()
        {
            List<string> stateTypes = new List<string>();
            List<ACProperty> properties = new List<ACProperty>();

            if (ConnectionState != null)
            {
                stateTypes.Add(ConnectionState.Id);
                properties.Add(new ACProperty(ACBuiltInStateProperties.ServerStatusConnectionMessage, ConnectionState.Name));
            }

            ACState state = new ACState(Server.Id, stateTypes, ConnectionState != null ? ConnectionState.IconKey : null, properties);
            State = state;
        }
    }

}

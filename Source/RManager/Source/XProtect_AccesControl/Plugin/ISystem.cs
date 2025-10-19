using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using XProtect_AccesControl.Managers;

namespace XProtect_AccesControl.Plugin
{
    /// <summary>
    /// By explicitly implementing this interface, implementation of the abstract ACSystem can expose the actual
    /// implementations of the abstract managers, avoid unneccesary type casts.
    /// </summary>
    internal interface ISystem
    {
        CommandManager CommandManager { get; }
        ConfigurationManager ConfigurationManager { get; }
        ConnectionManager ConnectionManager { get; }
        CredentialHolderManager CredentialHolderManager { get; }
        EventManager EventManager { get; }
        StateManager StateManager { get; }
    }
}

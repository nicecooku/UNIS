using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VideoOS.Platform.AccessControl.Elements;
using VideoOS.Platform.AccessControl.Plugin;
using XProtect_AccesControl;
using XProtect_AccesControl.Managers;
using XProtect_AccesControl.Plugin;

namespace XProtect_Demo
{
    public partial class AccessControlFm : Form
    {
        AccesControlACPluginDefinition acad;

        ACCommandManager acCommand;
        ACConfigurationManager acConfig;
        ACConnectionManager acConnect;
        ConnectionManager connect;
        ACCredentialHolderManager acCredentialHolder;

        public AccessControlFm()
        {
            InitializeComponent();

            acad = new AccesControlACPluginDefinition();
            acad.Init();

            List<ACPlugin> acPlug = acad.ACPlugins;

            foreach (ACPlugin item in acPlug)
            {
                item.Init();

                List<ACProperty> acEmt = new List<ACProperty>();
                foreach (ACPropertyDefinition acpd in item.GetPropertyDefinitions())
                {
                    if (acpd.Key == "ACAddress")
                        txtIPAddress.Text = acpd.DefaultValue;
                    if (acpd.Key == "ACPort")
                        txtPort.Text = acpd.DefaultValue;
                    if (acpd.Key == "ACUser")
                        txtUserName.Text = acpd.DefaultValue;
                    if (acpd.Key == "ACPassword")
                        txtPwd.Text = acpd.DefaultValue;
                    //"ACEventPollingPeriod"
                    //"ACEventPollingCount"         

                    acEmt.Add(new ACProperty(acpd.Key, acpd.DefaultValue));
                }

                ACSystem ac = item.GenerateAccessControlSystem();
                //ACConfiguration acConfig = ACConfiguration.CreateACConfiguration(DateTime.Now, null);                
                ac.Init(null);
                ac.SetProperties(acEmt);
                 acConfig = ac.ConfigurationManager;
                acConfig.StartFetchConfiguration();

                acConnect = ac.ConnectionManager;                

                acCommand = ac.CommandManager;
                acCredentialHolder = ac.CredentialHolderManager;
            }
        }

        private void btnTestConnect_Click(object sender, EventArgs e)
        {
            if (btnConnect.Text == "Connect")
            {
                acConnect.Connect();

                grbAC.Enabled = true;
                btnConnect.Text = "Disconnect";
            }
            else if (btnConnect.Text == "Disconnect")
            {
                acConnect.Disconnect();

                grbAC.Enabled = false;
                btnConnect.Text = "Connect";
            }

            //EventDescriptor[] GetEventTypes = acConnect.get
        }

        private void btnEventRefresh_Click(object sender, EventArgs e)
        {

        }

        private void btnDoorRefresh_Click(object sender, EventArgs e)
        {
            acConnect.Disconnect();
        }

        private void btnUserRefresh_Click(object sender, EventArgs e)
        {
            acCredentialHolder.SearchCredentialHolders("", 0);

            acCredentialHolder.GetCredentialHolder("2");
        }

        private void btnLock_Click(object sender, EventArgs e)
        {
            acCommand.ExecuteCommand(txtTID.Text, "CDLockDoor");
        }

        private void btnUnlock_Click(object sender, EventArgs e)
        {
            acCommand.ExecuteCommand(txtTID.Text, "CDUnlockDoor");
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            acCommand.ExecuteCommand(txtTID.Text, "CDOpenDoor");
        }
    }
}

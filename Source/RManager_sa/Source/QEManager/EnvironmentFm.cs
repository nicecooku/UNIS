using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using unis.common;
using unis.common.converter;
using unis.datamodel;
using unis.presentation.view;

namespace QEManager
{
    public partial class EnvironmentFm : BasicStyleFm
    {
        public EnvironmentFm()
        {
            InitializeComponent();
        }

        private void EnvironmentFm_Load(object sender, EventArgs e)
        {
            txtUDBIP.Text = SystemConfig.RemoteConfig.Connection.UDBServerIP;
            txtUDBPort.Text = SystemConfig.RemoteConfig.Connection.UDBServerPort.ToString();
            txtServerIP.Text = SystemConfig.RemoteConfig.Connection.UNIS_ServerIP;
            txtServerPort.Text = SystemConfig.RemoteConfig.Connection.UNIS_ServerPort.ToString();

            expando_paxton.Visible = true;
            txtNet2_IPAddre.Text = SystemConfig.RemoteConfig.Other.Paxton.IpAddress;
            txtNet2_Port.Text = SystemConfig.RemoteConfig.Other.Paxton.Port.ToString();
            txtNet2_ID.Text = SystemConfig.RemoteConfig.Other.Paxton.UserID;
            txtNet2_Pwd.Text = SystemConfig.RemoteConfig.Other.Paxton.UserPw;

            if (SystemConfig.RemoteConfig.Connection.UdbAccount == null)
            {
                txtUDB_ODBC.Text = "UNIS";
                txtUDB_Id.Text ="unisuser";
                txtUDB_Pwd.Text = "unisamho";
            }
            else
            {
                txtUDB_ODBC.Text = SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName;
                txtUDB_Id.Text = SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId;
                txtUDB_Pwd.Text = SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd;
            }
        }
               

        private void btnOk_Click(object sender, EventArgs e)
        {
            SystemConfig.RemoteConfig.Connection.UDBServerIP = txtUDBIP.Text;
            SystemConfig.RemoteConfig.Connection.UDBServerPort = Convert.ToInt32(txtUDBPort.Text);
            SystemConfig.RemoteConfig.Connection.UNIS_ServerIP = txtServerIP.Text;
            SystemConfig.RemoteConfig.Connection.UNIS_ServerPort = Convert.ToInt32(txtServerPort.Text);

            if (SystemConfig.RemoteConfig.Connection.UdbAccount == null) SystemConfig.RemoteConfig.Connection.UdbAccount = new UDBAccount();
            SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName = txtUDB_ODBC.Text;
            SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId = txtUDB_Id.Text;
            SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd = txtUDB_Pwd.Text;

            //SystemConfig.RemoteConfig.Other.Paxton = new PaxtonConfig();
            SystemConfig.RemoteConfig.Other.Paxton.IpAddress = txtNet2_IPAddre.Text;
            SystemConfig.RemoteConfig.Other.Paxton.Port = Convert.ToInt32(txtNet2_Port.Text);
            SystemConfig.RemoteConfig.Other.Paxton.UserID = txtNet2_ID.Text;
            SystemConfig.RemoteConfig.Other.Paxton.UserPw = txtNet2_Pwd.Text;
                      
            XmlManager.XMLSerialize(string.Format(@"{0}\config\RManager.xml", Global.StartupPath), SystemConfig.RemoteConfig, typeof(RManager));

            MessageBox.Show("Please restart the program.");
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       


    }
}

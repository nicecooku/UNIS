using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.presentation.view;
using unis.socket;
using unis.socket.client;

namespace BEManager
{
    public partial class ConfirmLoginFm : BasicStyleFm
    {
        public ConfirmLoginFm()
        {
            InitializeComponent();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {

            byte[] len = new byte[4];
            byte[] masterpwd = new byte[64 + 1];


            byte retVal = SocketManager.UDBClient.dbRecordRead("tConfig", 1, "",
                            "C_MasterPwd", UDBClient.DefColType.COL_VCHAR, masterpwd, Common.GetLength(masterpwd), len);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK) // None Record
            {
                string strMasterPwd = Common.GetString(masterpwd, 0, BitConverter.ToInt32(len, 0));

                if (strMasterPwd == txtPwd.Text)
                {
                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                    this.Close();
                }
                else
                {
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    MessageBox.Show("Please input the password correctly.");
                }                
            }
            else
            {
                this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                this.Close();
            }
        }

        private void txtPwd_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnConfirm.PerformClick();
        }
    }
}

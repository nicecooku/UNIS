using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.socket;
using unis.socket.client;
using unis.common;
using unis.datamodel;

namespace unis.presentation.view.setting
{
    public partial class SetDatabaseFm : BasicStyleFm
    {
        public SetDatabaseFm()
        {
            InitializeComponent();
        }

        private void btnDelTerminal_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you ok?", "Question", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.Cancel)
                return;

            //byte retVal = SocketManager.UDBClient.dbRecordDelete("tTerminal", "");
            string strQuery = "Delete * from tTerminal";
            byte retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQuery = "Delete * from iMapTerminal";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQuery = "Delete * from iACUInfo";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }          

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));
            }
            else
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
            }
        }

        private void btnDelUser_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you ok?", "Question", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.Cancel)
                return;

            SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);
            
            string strQuery = "Delete * from tUser";
            byte retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQuery = "Delete * from tEmploye";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQuery = "Delete * from tVisitor";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQuery = "Delete * from iUserFinger";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQuery = "Delete * from iUserCard";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQuery = "Delete * from iUserFace";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQuery = "Delete * from iUserIris";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQuery = "Delete * from iUserPicture";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }           

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_COMMIT);
                SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));
            }
            else
            {
                SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_ROLLBACK);
                SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
            }
        }

        private void btnDelFP_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you ok?", "Question", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.Cancel)
                return;

            string strQuery = "Delete * from iUserFinger";
            byte retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));
            }
            else
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
            }
        }

        private void btnDelCard_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you ok?", "Question", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.Cancel)
                return;

            string strQuery = "Delete * from iUserCard";
            byte retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));
            }
            else
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
            }
        }

        private void btnDelFace_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you ok?", "Question", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.Cancel)
                return;

            string strQuery = "Delete * from iUserFace";
            byte retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));
            }
            else
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
            }
        }

        private void btnDelPicture_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you ok?", "Question", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.Cancel)
                return;

            string strQuery = "Delete * from iUserPicture";
            byte retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));
            }
            else
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
            }
        }

        private void btnDelLog_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you ok?", "Question", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.Cancel)
                return;

            string strQuery = "Delete * from tEnter";
            byte retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));
            }
            else
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
            }
        }

        private void btnDelTotal_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you ok?", "Question", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.Cancel)
                return;

            SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);

            string strQuery = "Delete * from tTerminal";
            byte retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQuery = "Delete * from iMapTerminal";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQuery = "Delete * from iACUInfo";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }    

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQuery = "Delete * from tUser";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQuery = "Delete * from tEmploye";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQuery = "Delete * from tVisitor";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQuery = "Delete * from iUserFinger";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQuery = "Delete * from iUserCard";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQuery = "Delete * from iUserFace";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQuery = "Delete * from iUserIris";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQuery = "Delete * from iUserPicture";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                strQuery = "Delete * from tEnter";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
            }

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_COMMIT);
                SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));
            }
            else
            {
                SocketManager.UDBClient.dbExecuteTransact((int)UDBClient.TransacMode.SQL_ROLLBACK);
                SocketManager.UDBClient.dbSetTransactMode((int)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
            }


        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (txtPwd.Text == "unisamho")
                grbServerInfo.Enabled = true;
            else
                txtPwd.Text = "";
        }
    }
}

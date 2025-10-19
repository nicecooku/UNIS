using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.datamodel;
using unis.common;
using unis.socket;
using unis.common.converter;
using System.Runtime.InteropServices;

namespace unis.presentation.view.setting
{
    public partial class ucSetConnection : UserControl, IBasicStyle
    {
        public delegate void UpdateDelegate(bool isNewValue);
        public event UpdateDelegate onUpdate;

        List<DATABASE_INFO> m_dbinfoList;

        private ConnectionConfig m_config;
        public ConnectionConfig Config
        {
            set
            {
                m_config = value;

                //string[] strIPArr = m_config.UNIS_ServerIP.Split('.');
                txtUnisServerIp.Text = m_config.UNIS_ServerIP; //string.Format("{0}.{1}.{2}.{3}", strIPArr[0].PadLeft(3, '0'), strIPArr[1].PadLeft(3, '0'), strIPArr[2].PadLeft(3, '0'), strIPArr[3].PadLeft(3, '0'));
                txtUnisServerPort.Text = m_config.UNIS_ServerPort.ToString();

                txtServiceMgrIP.Text = m_config.UNIS_ServerIP;
                txtServiceMrgPort.Text = m_config.ServiceManagerPort < 1 ? "9874" : m_config.ServiceManagerPort.ToString();

                //string[] strUdbIPArr = m_config.UDBServerIP.Split('.');
                txtUdbServerIp.Text = m_config.UDBServerIP; //string.Format("{0}.{1}.{2}.{3}", strUdbIPArr[0].PadLeft(3, '0'), strUdbIPArr[1].PadLeft(3, '0'), strUdbIPArr[2].PadLeft(3, '0'), strUdbIPArr[3].PadLeft(3, '0'));
                txtUdbServerPort.Text = m_config.UDBServerPort.ToString();

            }
            get { return m_config; }
        }

        public ucSetConnection()
        {
            InitializeComponent();

            SocketManager.Client.onSocketReceive += Client_onSocketReceive;

            if (SystemConfig.LogonInfo.uid != 0) // 마스타 권한
            {
                grbDBConnInfo.Visible = false;
            }
            else
            {
                grbDBConnInfo.Visible = true;
                m_dbinfoList = new List<DATABASE_INFO>();
            }
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            grbServerInfo.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_AUTH_SERVER);
            grbDBInfo.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_DATABASE_SERVER);

            lblUnisServerIP.Text = MultiLanguage.GetText(MultiLanUnique.TDS_IPADDRESS);
            lblUnisServerPort.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TCPPORT);
            lblUDBServerIp.Text = MultiLanguage.GetText(MultiLanUnique.TDS_IPADDRESS);
            lblUDBServerPort.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TCPPORT);

            grbServiceMgr.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDT_SERVICECONTROL);
            lblServiceMgrIP.Text = MultiLanguage.GetText(MultiLanUnique.TDS_IPADDRESS);
            lblServiceMgrPort.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TCPPORT);

            grbDBConnInfo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DB_CONNECT_INFO);
            lblODBCName.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ODBC_NAME);
            lblDBLogonID.Text = MultiLanguage.GetText(MultiLanUnique.TDC_LOGON_ID);
            lblDBLogonPw.Text = MultiLanguage.GetText(MultiLanUnique.TDC_LOGON_PWD);
            chkEncrypt.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ENCRYPT_LOGON);
            btnDBApply.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);

            col_db.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ODBC_NAME);
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDC_LOGON_ID);
            col_pw.Text = MultiLanguage.GetText(MultiLanUnique.TDC_LOGON_PWD);
            col_encrypt.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ENCRYPT_LOGON);


        }

        public void InitFont(Font font)
        {
            this.Font = font;
            grbServerInfo.Font = font;
            grbDBInfo.Font = font;
        }

        public void InitData()
        {
            if (SystemConfig.LogonInfo.uid == 0) // 마스타 권한
            {
                m_dbinfoList.Clear();
            }
            cbbDatabase.Items.Clear();
            lsvDB.Items.Clear();

            // 데이터베이스 정보 요청
            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.DATABASE_CONFIG;
            ph.ClientID = SystemConfig.CID;
            ph.Param3[0] = 0x00;    //get                        
            ph.Param3[1] = 0x00;    //All DB    
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), false);

        }

        public void Destroy()
        {
            SocketManager.Client.onSocketReceive -= Client_onSocketReceive;
        }
        #endregion

        void Client_onSocketReceive(object sender, SocketReceivedInfoEvent e)
        {
            if (e.PacketHeader.Command == (byte)unis.socket.SocketManager.CMD.DATABASE_CONFIG)
            {
                if (e.PacketHeader.Param3[0] == 0) // 디비 정보 가져오기
                {
                    if (e.PacketHeader.Param3[1] == 0) // 모든 정보
                    {
                        int nSize = Marshal.SizeOf(new DATABASE_INFO());
                        int nCount = e.ExtraData.Length / nSize;
                        for (int i = 0; i < nCount; i++)
                        {
                            DATABASE_INFO dbinfo = new DATABASE_INFO();
                            byte[] btArr = new byte[nSize];
                            Common.memcpy(btArr, 0, e.ExtraData, i * nSize, nSize);
                            DataManager.ByteToStruct(btArr, dbinfo);

                            m_dbinfoList.Add(dbinfo);
                            string strName = Common.GetString(dbinfo.SiteName);
                            strName = strName.Trim('\0');

                            string strOdbcName = Common.GetString(dbinfo.OdbcName); strOdbcName = strOdbcName.Replace("\0", "");
                            string strID = Common.GetString(dbinfo.LogonID); strID = strID.Replace("\0", "");
                            string strPw = Common.GetString(dbinfo.LogonPW); strPw = strPw.Replace("\0", "");
                            if (string.IsNullOrEmpty(strID) && string.IsNullOrEmpty(strPw))
                                continue;

                            if (strName == "Main Database Info")
                            {
                                dbinfo.IsUsed = true;

                                if (dbinfo.IsEncrypt)
                                {
                                    byte[] tmpArr = new byte[256];
                                    unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, strOdbcName);
                                    strOdbcName = Common.GetString(tmpArr);

                                    Array.Clear(tmpArr, 0, tmpArr.Length);
                                    unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, strID);
                                    strID = Common.GetString(tmpArr);

                                    Array.Clear(tmpArr, 0, tmpArr.Length);
                                    unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, strPw);
                                    strPw = Common.GetString(tmpArr);


                                    if (SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName != strOdbcName ||
                                        SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId != strID ||
                                        SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd != strPw)
                                    {
                                        MessageBoxEx.Show("Server DB and local DB information is different. \r Click the OK button to start again.");
                                    }

                                    SystemConfig.RemoteConfig.Connection.UdbAccount.IsEncrypt = true;
                                    SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName = strOdbcName;
                                    SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId = strID;
                                    SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd = strPw;

                                }
                                else
                                {
                                    if (SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName != strOdbcName ||
                                        SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId != strID ||
                                        SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd != strPw)
                                    {
                                        MessageBoxEx.Show("Server DB and local DB information is different. \r Click the OK button to start again.");
                                    }

                                    SystemConfig.RemoteConfig.Connection.UdbAccount.IsEncrypt = false;
                                    SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName = strOdbcName;
                                    SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId = strID;
                                    SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd = strPw;
                                }
                            }

                            this.SafeInvoke(s =>
                               {
                                   AddDBConnInfo(dbinfo, strName, strOdbcName, strID, strPw);
                               });
                        }

                    }
                    else if (e.PacketHeader.Param3[1] == 1) // Main dB
                    {
                        DATABASE_INFO dbinfo = new DATABASE_INFO();
                        DataManager.ByteToStruct(e.ExtraData, dbinfo);
                        dbinfo.IsUsed = true;

                        m_dbinfoList.Add(dbinfo);
                        string strName = "Main Database Info";
                        string strOdbcName = Common.GetString(dbinfo.OdbcName);
                        string strID = Common.GetString(dbinfo.LogonID);
                        string strPw = Common.GetString(dbinfo.LogonPW);

                        if (dbinfo.IsEncrypt)
                        {
                            byte[] tmpArr = new byte[256];
                            unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, strOdbcName);
                            strOdbcName = Common.GetString(tmpArr);

                            Array.Clear(tmpArr, 0, tmpArr.Length);
                            unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, strID);
                            strID = Common.GetString(tmpArr);

                            Array.Clear(tmpArr, 0, tmpArr.Length);
                            unis.common.crypto.Seed256.RNativeAPI_EncrytoString(tmpArr, strPw);
                            strPw = Common.GetString(tmpArr);

                            if (SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName != strOdbcName ||
                                           SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId != strID ||
                                           SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd != strPw)
                            {
                                MessageBoxEx.Show("Server DB and local DB information is different. \r Click the OK button to start again.");
                            }

                            SystemConfig.RemoteConfig.Connection.UdbAccount.IsEncrypt = true;
                            SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName = strOdbcName;
                            SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId = strID;
                            SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd = strPw;
                        }
                        else
                        {
                            if (SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName != strOdbcName ||
                                           SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId != strID ||
                                           SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd != strPw)
                            {
                                MessageBoxEx.Show("Server DB and local DB information is different. \r Click the OK button to start again.");
                            }

                            SystemConfig.RemoteConfig.Connection.UdbAccount.IsEncrypt = false;
                            SystemConfig.RemoteConfig.Connection.UdbAccount.OdbcName = strOdbcName;
                            SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccId = strID;
                            SystemConfig.RemoteConfig.Connection.UdbAccount.UDBAccPwd = strPw;
                        }

                        this.SafeInvoke(s =>
                        {
                            AddDBConnInfo(dbinfo, strName, strOdbcName, strID, strPw);
                        });
                    }
                    else if (e.PacketHeader.Param3[1] == 2) // Export DB
                    {
                        int nSize = Marshal.SizeOf(new DATABASE_INFO());
                        int nCount = e.ExtraData.Length / nSize;
                        for (int i = 0; i < nCount; i++)
                        {
                            DATABASE_INFO dbinfo = new DATABASE_INFO();
                            byte[] btArr = new byte[nSize];
                            Common.memcpy(btArr, 0, e.ExtraData, i * nSize, nSize);
                            DataManager.ByteToStruct(btArr, dbinfo);

                            m_dbinfoList.Add(dbinfo);
                            string strName = string.Format("Export Database {0}", i + 1);
                            //this.SafeInvoke(s => cbbDatabase.Items.Add(strName));

                            string strOdbcName = Common.GetString(dbinfo.OdbcName);
                            string strID = Common.GetString(dbinfo.LogonID);
                            string strPw = Common.GetString(dbinfo.LogonPW);

                            this.SafeInvoke(s =>
                            {
                                AddDBConnInfo(dbinfo, strName, strOdbcName, strID, strPw);
                            });
                        }
                    }
                    else if (e.PacketHeader.Param3[1] == 3) // Enter dB
                    {
                        DATABASE_INFO dbinfo = new DATABASE_INFO();
                        DataManager.ByteToStruct(e.ExtraData, dbinfo);

                        m_dbinfoList.Add(dbinfo);
                        string strName = "UNIS_Enter";
                        string strOdbcName = Common.GetString(dbinfo.OdbcName);
                        string strID = Common.GetString(dbinfo.LogonID);
                        string strPw = Common.GetString(dbinfo.LogonPW);
                        if (!string.IsNullOrEmpty(strID) && !string.IsNullOrEmpty(strPw))
                            dbinfo.IsUsed = true;

                        this.SafeInvoke(s =>
                        {
                            AddDBConnInfo(dbinfo, strName, strOdbcName, strID, strPw);
                        });
                    }
                    else if (e.PacketHeader.Param3[1] == 4) // Work dB
                    {
                        DATABASE_INFO dbinfo = new DATABASE_INFO();
                        DataManager.ByteToStruct(e.ExtraData, dbinfo);

                        m_dbinfoList.Add(dbinfo);
                        string strName = "UNIS_Work";
                        string strOdbcName = Common.GetString(dbinfo.OdbcName);
                        string strID = Common.GetString(dbinfo.LogonID);
                        string strPw = Common.GetString(dbinfo.LogonPW);
                        if (!string.IsNullOrEmpty(strID) && !string.IsNullOrEmpty(strPw))
                            dbinfo.IsUsed = true;

                        this.SafeInvoke(s =>
                        {
                            AddDBConnInfo(dbinfo, strName, strOdbcName, strID, strPw);
                        });
                    }
                    else if (e.PacketHeader.Param3[1] == 5) // Meal dB
                    {
                        DATABASE_INFO dbinfo = new DATABASE_INFO();
                        DataManager.ByteToStruct(e.ExtraData, dbinfo);

                        m_dbinfoList.Add(dbinfo);
                        string strName = "UNIS_Meal";
                        string strOdbcName = Common.GetString(dbinfo.OdbcName);
                        string strID = Common.GetString(dbinfo.LogonID);
                        string strPw = Common.GetString(dbinfo.LogonPW);
                        if (!string.IsNullOrEmpty(strID) && !string.IsNullOrEmpty(strPw))
                            dbinfo.IsUsed = true;

                        this.SafeInvoke(s =>
                        {
                            AddDBConnInfo(dbinfo, strName, strOdbcName, strID, strPw);
                        });
                    }
                    else if (e.PacketHeader.Param3[1] == 6) // Trans dB
                    {
                        DATABASE_INFO dbinfo = new DATABASE_INFO();
                        DataManager.ByteToStruct(e.ExtraData, dbinfo);

                        m_dbinfoList.Add(dbinfo);
                        string strName = "UNIS_Trans";
                        string strOdbcName = Common.GetString(dbinfo.OdbcName);
                        string strID = Common.GetString(dbinfo.LogonID);
                        string strPw = Common.GetString(dbinfo.LogonPW);
                        if (!string.IsNullOrEmpty(strID) && !string.IsNullOrEmpty(strPw))
                            dbinfo.IsUsed = true;

                        this.SafeInvoke(s =>
                        {
                            AddDBConnInfo(dbinfo, strName, strOdbcName, strID, strPw);
                        });
                    }

                }
                else if (e.PacketHeader.Param3[0] == 1)
                {
                    this.SafeInvoke(s => lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESTART_SERVER));
                }

            }
            else if (e.PacketHeader.Command == (byte)unis.socket.SocketManager.CMD.REQUEST_CLIENTLOGON)
            {
                this.SafeInvoke(s => lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_START_SERVER));
            }

        }

        private void AddDBConnInfo(DATABASE_INFO dbinfo, string strName, string strOdbcName, string strID, string strPw)
        {
            int nIdx = lsvDB.Items.IndexOfKey(strName);
            if (nIdx >= 0)
            {
                lsvDB.Items[nIdx].Tag = dbinfo;
                lsvDB.Items[nIdx].SubItems[1].Text = dbinfo.IsUsed ? "True" : "False";
                lsvDB.Items[nIdx].SubItems[2].Text = strOdbcName;
                lsvDB.Items[nIdx].SubItems[3].Text = strID;
                lsvDB.Items[nIdx].SubItems[4].Text = strPw;
                lsvDB.Items[nIdx].SubItems[5].Text = dbinfo.IsEncrypt ? "True" : "False";

            }
            else
            {
                ListViewItem lvi = new ListViewItem(strName);
                lvi.Tag = dbinfo;
                lvi.SubItems.Add(dbinfo.IsUsed ? "True" : "False");
                lvi.SubItems.Add(strOdbcName);
                lvi.SubItems.Add(strID);
                lvi.SubItems.Add(strPw);
                lvi.SubItems.Add(dbinfo.IsEncrypt ? "True" : "False");
                lsvDB.Items.Add(lvi);
            }
        }

        private void txtUnisServerIp_TextChanged(object sender, EventArgs e)
        {
            m_config.UNIS_ServerIP = txtUnisServerIp.Text;
            //.Text = txtUnisServerIp.Text;
            UpdateConfigValue();
        }

        private void txtUnisServerPort_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtUnisServerPort.Text))
            {
                m_config.UNIS_ServerPort = Convert.ToInt32(txtUnisServerPort.Text);
                UpdateConfigValue();
            }
        }

        private void txtServiceMrgPort_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtServiceMrgPort.Text))
            {
                m_config.ServiceManagerPort = Convert.ToInt32(txtServiceMrgPort.Text);
                UpdateConfigValue();
            }
        }

        private void txtUdbServerIp_TextChanged(object sender, EventArgs e)
        {
            m_config.UDBServerIP = txtUdbServerIp.Text;
            UpdateConfigValue();
        }

        private void txtUdbServerPort_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtUdbServerPort.Text))
            {
                m_config.UDBServerPort = Convert.ToInt32(txtUdbServerPort.Text);
                UpdateConfigValue();
            }
        }

        private void UpdateConfigValue()
        {
            if (SystemConfig.RemoteConfig.Connection.UDBServerIP != m_config.UDBServerIP || SystemConfig.RemoteConfig.Connection.UDBServerPort != m_config.UDBServerPort
                || SystemConfig.RemoteConfig.Connection.UNIS_ServerIP != m_config.UNIS_ServerIP || SystemConfig.RemoteConfig.Connection.UNIS_ServerPort != m_config.UNIS_ServerPort
                || SystemConfig.RemoteConfig.Connection.ServiceManagerPort != m_config.ServiceManagerPort)
            {
                if (onUpdate != null) onUpdate(true); // 기존 설정값 변경됨
            }
            else
            {
                if (onUpdate != null) onUpdate(false); // 기존 설정값 변경 안됨
            }
        }

        private void txtUnisServerIp_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_AUTHCONNIP);
        }

        private void txtUnisServerPort_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_AUTHCONNPORT);
        }

        private void txtUdbServerIp_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_DBCONNIP);
        }

        private void txtUdbServerPort_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_DBCONNPORT);
        }

        private void ucSetConnection_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = "";
        }

        private void grbDBConnInfo_MouseHover(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_DBCONNINFO);
        }

        private void btnDBApply_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_CHANGE_DBCONNINFO);
        }

        private void btnDBApply_Click(object sender, EventArgs e)
        {
            if (lsvDB.SelectedItems.Count < 1) return;

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_MODIFY), "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;

            lsvDB.SelectedItems[0].SubItems[2].Text = txtODBCName.Text;
            lsvDB.SelectedItems[0].SubItems[3].Text = txtLogonID.Text;
            lsvDB.SelectedItems[0].SubItems[4].Text = txtDBLogonPw.Text;
            lsvDB.SelectedItems[0].SubItems[5].Text = chkEncrypt.Checked ? "True" : "False";

            int nSize = Marshal.SizeOf(new DATABASE_INFO());
            byte[] sendArr = new byte[nSize * lsvDB.Items.Count];
            for (int i = 0; i < lsvDB.Items.Count; i++)
            {
                DATABASE_INFO dbinfo = (DATABASE_INFO)lsvDB.Items[i].Tag;
                byte[] tmpArr;
                tmpArr = Common.GetBytes(lsvDB.Items[i].SubItems[0].Text); // Database Name
                Array.Clear(dbinfo.SiteName, 0, dbinfo.SiteName.Length);
                Common.memcpy(dbinfo.SiteName, 0, tmpArr, 0, tmpArr.Length);
                tmpArr = Common.GetBytes(lsvDB.Items[i].SubItems[2].Text);
                Array.Clear(dbinfo.OdbcName, 0, dbinfo.OdbcName.Length);
                Common.memcpy(dbinfo.OdbcName, 0, tmpArr, 0, tmpArr.Length);
                tmpArr = Common.GetBytes(lsvDB.Items[i].SubItems[3].Text);
                Array.Clear(dbinfo.LogonID, 0, dbinfo.LogonID.Length);
                Common.memcpy(dbinfo.LogonID, 0, tmpArr, 0, tmpArr.Length);
                tmpArr = Common.GetBytes(lsvDB.Items[i].SubItems[4].Text);
                Array.Clear(dbinfo.LogonPW, 0, dbinfo.LogonPW.Length);
                Common.memcpy(dbinfo.LogonPW, 0, tmpArr, 0, tmpArr.Length);
                dbinfo.IsEncrypt = lsvDB.Items[i].SubItems[5].Text == "True" ? true : false;
                //dbinfo.SiteCode = i;
                byte[] dbArr = DataManager.StructToByte(dbinfo);
                Common.memcpy(sendArr, nSize * i, dbArr, 0, dbArr.Length);
            }

            PACKET_HEADER ph = new PACKET_HEADER();
            ph.Start = SocketManager.START_MARK;
            ph.Command = (byte)SocketManager.CMD.DATABASE_CONFIG;
            ph.ClientID = SystemConfig.CID;
            ph.Param3[0] = 0x01;    //set            
            ph.ExtraDataLen = (ushort)sendArr.Length;
            ph.HeaderCheckSum = DataManager.GetHeaderCheckSum(DataManager.StructToByte(ph));
            ph.ExtraCheckSum = DataManager.GetExtraCheckSum(sendArr);
            SocketManager.Client.SendMessage(DataManager.StructToByte(ph), sendArr, false);

            lblStatus.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STOP_SERVER);
        }

        private void cbbDatabase_SelectedIndexChanged(object sender, EventArgs e)
        {
            int nIdx = cbbDatabase.SelectedIndex;
            if (nIdx < 0) return;

            txtODBCName.Text = Common.GetString(m_dbinfoList[nIdx].OdbcName);
            txtLogonID.Text = Common.GetString(m_dbinfoList[nIdx].LogonID);
            txtDBLogonPw.Text = Common.GetString(m_dbinfoList[nIdx].LogonPW);
            chkEncrypt.Checked = m_dbinfoList[nIdx].IsEncrypt;
            string strDBMS = Common.GetString(m_dbinfoList[nIdx].DBMS);
            string strQuery = Common.GetString(m_dbinfoList[nIdx].QueryForCheck);
        }

        private void lsvDB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvDB.SelectedIndices.Count < 1) return;

            //DATABASE_INFO dbinfo = (DATABASE_INFO)lsvDB.SelectedItems[0].Tag;
            txtODBCName.Text = lsvDB.SelectedItems[0].SubItems[2].Text;
            txtLogonID.Text = lsvDB.SelectedItems[0].SubItems[3].Text;
            txtDBLogonPw.Text = lsvDB.SelectedItems[0].SubItems[4].Text;
            chkEncrypt.Checked = lsvDB.SelectedItems[0].SubItems[5].Text == "True" ? true : false;
            //string strDBMS = Common.GetString(m_dbinfoList[nIdx].DBMS);
            //string strQuery = Common.GetString(m_dbinfoList[nIdx].QueryForCheck);
        }













    }
}

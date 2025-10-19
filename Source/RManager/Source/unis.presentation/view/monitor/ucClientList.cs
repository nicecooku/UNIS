using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;
using unis.socket;
using unis.common.converter;
using unis.controls;

namespace unis.presentation.view.monitor
{
    public partial class ucClientList : UserControl, IBasicStyle
    {
        string[] m_listColumn = { "TDS_CLIENTID", "TDS_ADMINID", "TDS_IPADDRESS", "TDS_VERSION" };
        int[] m_listColumnSize = { 65, 155, 100, 120 };

        public ucClientList()
        {
            InitializeComponent();

            //SocketFunction m_socketFun = new SocketFunction();
            //m_socketFun.SendRequireClientInfo();
        }
       
        #region IBasicStyle 멤버
        public void InitControlText()
        {
            lblTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_CLIENTSTATUS);

            if (!SystemConfig.LogonInfo.auth.Monitor_client)
                return;
            
            this.lsvClient.ClearColumns();
            int idx = 0;
            foreach (string item in m_listColumn)
            {
                ColumnHeaderEx column = new ColumnHeaderEx();
                column.ColumnText = MultiLanguage.GetText(item); // m_ResourceManager.GetString(item);
                column.Width = m_listColumnSize[idx++];
                this.lsvClient.AddColumn(column);

            }
            lsvClient.UpdateColumns();
        }

        public void InitFont(Font font)
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_client)
                return;

            this.Font = font;            
            this.lsvClient.Font = font;

            lblTitle.Font = new Font(SystemConfig.RemoteConfig.General.FontName,
                    lblTitle.Font.Size, font.Bold ? FontStyle.Bold : FontStyle.Regular);
        }

        public void InitData()
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_client)
                return;

            SocketFunction m_socketFun = new SocketFunction();
            m_socketFun.SendRequireClientInfo();
        }

        public void Destroy()
        {
        
        }

        #endregion

        public void ListClear()
        {
            this.SafeInvoke(l => lsvClient.Items.Clear());
        }

        public void SetClientStatus(int jobType, long clientID, long logonID, string logonName, string strIP, string strVer)
        {
            if (!SystemConfig.LogonInfo.auth.Monitor_client)
                return;
            
            string strID = clientID.ToString().PadLeft(4, '0');
            //if (clientID == 999)
            //    strVer = "CmdProcess";

            ListViewItem lvi = null;
            this.SafeInvoke(l => lvi = GetListViewItem(strID));

            switch (jobType)
            {
                case Global.CLIENT_STATUS:
                    if (lvi == null)
                    {
                        lvi = new ListViewItem(strID);
                        if (logonID >= 0)
                            lvi.SubItems.Add(string.Format("{0} : {1}", logonID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), logonName));
                        else
                            lvi.SubItems.Add("");
                        lvi.SubItems.Add(strIP != null ? strIP : "");
                        lvi.SubItems.Add(strVer != null ? strVer : "");
                        lvi.ImageIndex = 0;
                        this.SafeInvoke(l => lsvClient.AddItem(lvi));
                    }
                    else
                    {
                        this.SafeInvoke(l =>
                        {
                            string strTemp = string.Format("{0} : {1}", logonID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'), logonName);
                            if (logonID > 0) lvi.SubItems[1].Text = strTemp;
                            if (!string.IsNullOrEmpty(strIP)) lvi.SubItems[2].Text = strIP;
                            if (!string.IsNullOrEmpty(strVer)) lvi.SubItems[3].Text = strVer;
                            lvi.ImageIndex = 0;
                        });

                    }
                    break;
                case Global.CLIENT_DELETE:
                    this.SafeInvoke(l => lsvClient.Items.Remove(lvi));
                    break;

            }
        }

        private ListViewItem GetListViewItem(string loginid)
        {
            for (int i = 0; i < lsvClient.Items.Count; i++)
            {
                if (lsvClient.Items[i].SubItems[0].Text == loginid)
                    return lsvClient.Items[i];
            }
            return null;
        }



 
    }
}

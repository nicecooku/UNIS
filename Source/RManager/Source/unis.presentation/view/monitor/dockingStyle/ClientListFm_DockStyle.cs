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

namespace unis.presentation.view.monitor
{
    public partial class ClientListFm_DockStyle : Form
    {
        ColumnHeader columnHeader1 = new ColumnHeader();
        ColumnHeader columnHeader2 = new ColumnHeader();
        ColumnHeader columnHeader3 = new ColumnHeader();
        ColumnHeader columnHeader4 = new ColumnHeader();

        public ClientListFm_DockStyle()
        {
            InitializeComponent();

            columnHeader1.TextAlign = HorizontalAlignment.Center;
            columnHeader1.Width = 50;
            columnHeader2.TextAlign = HorizontalAlignment.Center;
            columnHeader2.Width = 100;
            columnHeader3.TextAlign = HorizontalAlignment.Center;
            columnHeader3.Width = 100;
            columnHeader4.TextAlign = HorizontalAlignment.Center;
            columnHeader4.Width = 100;

            this.lsvClient.Columns.AddRange(new ColumnHeader[] {
            columnHeader1,
            columnHeader2,
            columnHeader3,
            columnHeader4});

            InitControlText();

            SocketFunction m_socketFun = new SocketFunction();
            m_socketFun.SendRequireClientInfo();
        }

        public void InitControlText()
        {
            columnHeader1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CLIENTID);
            columnHeader2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ADMINID);
            columnHeader3.Text = MultiLanguage.GetText(MultiLanUnique.TDS_IPADDRESS);
            columnHeader4.Text = MultiLanguage.GetText(MultiLanUnique.TDS_VERSION);

        }

        public void ListClear()
        {
            this.SafeInvoke(l => lsvClient.Items.Clear());
        }

        public void SetClientStatus(int jobType, long clientID, long logonID, string logonName, string strIP, string strVer)
        {
            string strID = clientID.ToString().PadLeft(4, '0');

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
                        this.SafeInvoke(l => lsvClient.Items.Add(lvi));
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

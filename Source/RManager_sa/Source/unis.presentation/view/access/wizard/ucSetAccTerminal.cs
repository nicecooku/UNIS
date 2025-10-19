using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view.access.wizard
{
    public partial class ucSetAccTerminal : UserControl, IBasicStyle
    {
        public ucSetAccTerminal()
        {
            InitializeComponent();
        }

        public void InitControlText()
        {
            lblAccTerminal.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_TERMINAL);

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_access.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ACCESSAREA);
        }

        public void InitFont(Font font)
        {

        }

        public void InitData()
        {
            MakeTerminalList();
        }

        public void Destroy()
        {

        }

        private void MakeTerminalList()
        {
            lsvTerminal.Items.Clear();
            //SystemConfig.TerminalInfo.Sort();
            foreach (Terminal t in SystemConfig.TerminalInfo.GetTerminals())
            {
                string strAccArea = "";

                byte[] d_code = new byte[SIZE.CODE4 + 1]; byte[] l_code = new byte[4];
                byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];

                string strQ = string.Format(" Where a.L_TID={0}", t.ID);

                try
                {
                    // cAccessTime -> cAccessArea로 변경 - 180528 otk
                    byte retVal = SocketManager.UDBClient.dbFetchRead("iAccessArea a left outer join cAccessArea b on a.C_Code = b.C_Code", 2, strQ,
                                            "a.C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                                            "b.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name);

                    while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        retVal = SocketManager.UDBClient.dbFetchGet();
                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            string strCode = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                            string strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                            strAccArea += string.Format("{0}:{1}, ", strCode.Replace("\0", ""), strName);
                        }
                    }
                }
                finally
                {
                    SocketManager.UDBClient.dbFetchEnd();
                }

                string strTid = t.ID.ToString().PadLeft(SystemConfig.ServerConfig.tidCipher, '0');
                //if (lsvTerminal.Items.ContainsKey(strTid))
                //{
                //    int idx = lsvTerminal.Items.IndexOfKey(strTid);
                //    lsvTerminal.Items[idx].SubItems[3].Text = strAccArea;
                //}
                //else
                //{
                ListViewItem item = new ListViewItem();
                item.Name = strTid;
                item.SubItems.Add(strTid);
                item.SubItems.Add(t.Name);
                item.SubItems.Add(strAccArea);
                lsvTerminal.Items.Add(item);
                //}
            }
        }

        public Terminals GetCheckTerminals()
        {
            Terminals ts = new Terminals();
            for (int i = 0; i < lsvTerminal.CheckedItems.Count; i++)
            {
                Terminal t = new Terminal();
                t.ID = Convert.ToInt32(lsvTerminal.CheckedItems[i].SubItems[1].Text);
                t.Name = lsvTerminal.CheckedItems[i].SubItems[2].Text;
                ts.Add(t);
            }

            return ts;
        }
    }
}

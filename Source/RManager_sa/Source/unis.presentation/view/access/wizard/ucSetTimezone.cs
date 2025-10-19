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
    public partial class ucSetTimezone : UserControl, IBasicStyle
    {
        public ucSetTimezone()
        {
            InitializeComponent();



            string strMsg;
            ucTimeLine.SetValue(0, 0, 0, 23, 59, out strMsg);


        }

        private void rdbBasic_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdbAddition_CheckedChanged(object sender, EventArgs e)
        {

        }

        public void InitControlText()
        {
            lblSetTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETTIME);

            col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
        }

        public void InitFont(Font font)
        {

        }

        public void InitData()
        {
            GetTimeZoneCodeList();
        }

        public void Destroy()
        {

        }

        private void GetTimeZoneCodeList()
        {
            lsvTimezone.Items.Clear();

            byte[] d_code = new byte[SIZE.CODE4 + 1];
            byte[] l_code = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1];
            byte[] l_name = new byte[4];

            string sCode = "", sName = "";
            byte retVal;
            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead("cTimezone", 2, "",
                    "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                    "C_Name", UDBClient.DefColType.COL_CHAR, d_name, d_name.Length, l_name);

                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        sCode = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                        sName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                        if (!sCode.Equals(Global.NONE_DEFINED))
                        {
                            ListViewItem lvi = new ListViewItem(sCode);
                            lvi.Name = sCode;
                            lvi.SubItems.Add(sName);
                            lsvTimezone.Items.Add(lvi);

                        }
                    }
                }
            }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }

            if (!lsvTimezone.Items.ContainsKey("0000"))
            {
                string strQuery = "INSERT Into cTimezone (C_Code, C_Name, L_Flag, C_Remark) VALUES ('0000', 'Default', 1, '000000000000000000000000')";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR) return;
                strQuery = "INSERT Into iTimezone (C_Code, C_Timezone) VALUES ('0000', '00002400')";
                retVal = SocketManager.UDBClient.dbExecuteQuery(strQuery);
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR) return;

                ListViewItem lvi = new ListViewItem("0000");
                lvi.Name = "0000";
                lvi.SubItems.Add("Basic");
                lsvTimezone.Items.Insert(0, lvi);
            }
        }

        private void lsvTimezone_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvTimezone.SelectedIndices.Count < 1) return;

            string strQ = string.Format("where C_Code = '{0}'", lsvTimezone.SelectedItems[0].SubItems[0].Text);

            byte[] d_Timezone = new byte[SIZE.DATEONLY + 1];
            byte[] l_Timezone = new byte[4];

            byte[] temp = new byte[2];
            strQ += " Order by C_Timezone";
            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("iTimezone", 1, strQ,
                       "C_Timezone", UDBClient.DefColType.COL_CHAR, d_Timezone, d_Timezone.Length, l_Timezone);

                string strRange = "";
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {

                    int hour1, min1;
                    int hour2, min2;
                    string strMsg;
                    int nSliderCount = 0;
                    while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        string strTemp = Common.GetString(d_Timezone, 0, BitConverter.ToInt32(l_Timezone, 0));
                        if (!string.IsNullOrEmpty(strTemp))
                        {
                            strRange = string.Format("{0}:{1}~{2}:{3}", strTemp.Substring(0, 2), strTemp.Substring(2, 2), strTemp.Substring(4, 2), strTemp.Substring(6, 2));
                            hour1 = Convert.ToInt32(strTemp.Substring(0, 2));
                            min1 = Convert.ToInt32(strTemp.Substring(2, 2));
                            hour2 = Convert.ToInt32(strTemp.Substring(4, 2));
                            min2 = Convert.ToInt32(strTemp.Substring(6, 2));

                            ucTimeLine.SetValue(0, nSliderCount, hour1, min1, hour2, min2, out strMsg);
                            ucTimeLine.Refresh();
                            nSliderCount++;
                        }
                    }
                }
            }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }
        }
    }
}


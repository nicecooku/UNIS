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
    public partial class ucSetAccTime : UserControl, IBasicStyle
    {
        public ucSetAccTime()
        {
            InitializeComponent();
        }

        public void InitControlText()
        {
            gbWeekday.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETDAY);
            gbHoliday.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETHOLIDAY);

            lbSunday.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_SUN);
            lbMonday.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_MON);
            lbTuesday.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TUE);
            lbWednesday.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_WED);
            lbThursday.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_THU);
            lbFriday.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_FRI);
            lbSaturday.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_SAT);
            lbHolidayGroup.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_HOLIDAYS);
            lbHoliday.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ST_HOLIDAY);
        }

        public void InitFont(Font font)
        {

        }

        public void InitData()
        {
            RefreshControl();

            string str = "0000 : Default";
            cbSunday.Text = str;
            cbMonday.Text = str;
            cbTuesday.Text = str;
            cbWednesday.Text = str;
            cbThursday.Text = str;
            cbFriday.Text = str;
            cbSaturday.Text = str;
            cbHoliday.Text = str;
        }

        public void Destroy()
        {

        }

        private void RefreshControl()
        {
            cbSunday.Items.Clear();
            cbMonday.Items.Clear();
            cbTuesday.Items.Clear();
            cbWednesday.Items.Clear();
            cbThursday.Items.Clear();
            cbFriday.Items.Clear();
            cbSaturday.Items.Clear();
            cbHoliday.Items.Clear();
            cbHolidayGroup.Items.Clear();

            byte[] d_code = new byte[SIZE.CODE4 + 1];
            byte[] l_code = new byte[4];

            byte[] d_name = new byte[SIZE.NAME + 1];
            byte[] l_name = new byte[4];

            string sTimezoneCode;
            string sTimezoneName;
            string str;
            byte retVal;
            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead("cTimezone", 2, "",
                    "C_Code", UDBClient.DefColType.COL_VCHAR, d_code, d_code.Length, l_code,
                    "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name);

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();

                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        sTimezoneCode = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                        sTimezoneName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                        if (!sTimezoneCode.Equals(Global.NONE_DEFINED))
                        {
                            str = string.Format("{0} : {1}", sTimezoneCode, sTimezoneName);
                            cbSunday.Items.Add(str);
                            cbMonday.Items.Add(str);
                            cbTuesday.Items.Add(str);
                            cbWednesday.Items.Add(str);
                            cbThursday.Items.Add(str);
                            cbFriday.Items.Add(str);
                            cbSaturday.Items.Add(str);
                            cbHoliday.Items.Add(str);
                        }
                    }
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            cbSunday.SelectedIndex = 0;
            cbMonday.SelectedIndex = 0;
            cbTuesday.SelectedIndex = 0;
            cbWednesday.SelectedIndex = 0;
            cbThursday.SelectedIndex = 0;
            cbFriday.SelectedIndex = 0;
            cbSaturday.SelectedIndex = 0;
            cbHoliday.SelectedIndex = 0;
            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead("cHoliday", 2, "",
                    "C_Code", UDBClient.DefColType.COL_VCHAR, d_code, d_code.Length, l_code,
                    "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name);

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        str = string.Format("{0} : {1}", Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0)), Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0)));
                        cbHolidayGroup.Items.Add(str);
                    }
                }
            }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }
            cbHolidayGroup.SelectedIndex = 0;
        }


        private void cbb_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cbb = sender as ComboBox;

            if (cbb.Name == "cbSunday")
            {
                ucTimeLineSunday.Clear();
            }
            else if (cbb.Name == "cbMonday")
            {
                ucTimeLineMonday.Clear();
            }
            else if (cbb.Name == "cbTuesday")
            {
                ucTimeLineTuesday.Clear();
            }
            else if (cbb.Name == "cbWednesday")
            {
                ucTimeLineWednesday.Clear();
            }
            else if (cbb.Name == "cbThursday")
            {
                ucTimeLineThursday.Clear();
            }
            else if (cbb.Name == "cbFriday")
            {
                ucTimeLineFriday.Clear();
            }
            else if (cbb.Name == "cbSaturday")
            {
                ucTimeLineSaturday.Clear();
            }
            else if (cbb.Name == "cbHoliday")
            {
                ucTimeLineHoliday.Clear();
            }

            byte[] d_Timezone = new byte[SIZE.TIMEZONE + 1];
            byte[] l_Timezone = new byte[4];

            int hour1, hour2, min1, min2;
            string strMsg;

            string sCode;
            sCode = cbb.Text.Substring(0, 4);
            string strQ;
            strQ = string.Format("where C_Code = '{0}'", sCode);

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("iTimezone", 1, strQ,
                    "C_Timezone", UDBClient.DefColType.COL_CHAR, d_Timezone, d_Timezone.Length, l_Timezone);

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        string str = Common.GetString(d_Timezone, 0, BitConverter.ToInt32(l_Timezone, 0));
                        hour1 = Convert.ToInt32(str.Substring(0, 2));
                        min1 = Convert.ToInt32(str.Substring(2, 2));
                        hour2 = Convert.ToInt32(str.Substring(4, 2));
                        min2 = Convert.ToInt32(str.Substring(6, 2));

                        if (cbb.Name == "cbSunday")
                        {
                            ucTimeLineSunday.SetValue(0, hour1, min1, hour2, min2, out strMsg);
                            ucTimeLineSunday.Refresh();
                        }
                        else if (cbb.Name == "cbMonday")
                        {
                            ucTimeLineMonday.SetValue(0, hour1, min1, hour2, min2, out strMsg);
                            ucTimeLineMonday.Refresh();
                        }
                        else if (cbb.Name == "cbTuesday")
                        {
                            ucTimeLineTuesday.SetValue(0, hour1, min1, hour2, min2, out strMsg);
                            ucTimeLineTuesday.Refresh();
                        }
                        else if (cbb.Name == "cbWednesday")
                        {
                            ucTimeLineWednesday.SetValue(0, hour1, min1, hour2, min2, out strMsg);
                            ucTimeLineWednesday.Refresh();
                        }
                        else if (cbb.Name == "cbThursday")
                        {
                            ucTimeLineThursday.SetValue(0, hour1, min1, hour2, min2, out strMsg);
                            ucTimeLineThursday.Refresh();
                        }
                        else if (cbb.Name == "cbFriday")
                        {
                            ucTimeLineFriday.SetValue(0, hour1, min1, hour2, min2, out strMsg);
                            ucTimeLineFriday.Refresh();
                        }
                        else if (cbb.Name == "cbSaturday")
                        {
                            ucTimeLineSaturday.SetValue(0, hour1, min1, hour2, min2, out strMsg);
                            ucTimeLineSaturday.Refresh();
                        }
                        else if (cbb.Name == "cbHoliday")
                        {
                            ucTimeLineHoliday.SetValue(0, hour1, min1, hour2, min2, out strMsg);
                            ucTimeLineHoliday.Refresh();
                        }

                    }
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

        }

        public AccTime GetAccTime()
        {
            AccTime at = new AccTime();
            at.Sun = Common.GetCode(cbSunday.Text);
            at.Mon = Common.GetCode(cbMonday.Text);
            at.Tue = Common.GetCode(cbTuesday.Text);
            at.Wed = Common.GetCode(cbWednesday.Text);
            at.Thu = Common.GetCode(cbThursday.Text);
            at.Fri = Common.GetCode(cbFriday.Text);
            at.Sat = Common.GetCode(cbSaturday.Text);
            at.HolGroup = Common.GetCode(cbHolidayGroup.Text);
            at.Hol = Common.GetCode(cbHoliday.Text);
            return at;
        }
    }
}

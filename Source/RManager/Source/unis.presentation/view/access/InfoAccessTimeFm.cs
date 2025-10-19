using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;


using unis.datamodel;
using unis.common;
using unis.socket;
using unis.socket.client;
using System.Collections;

namespace unis.presentation.view.access
{
#if _UNIS_BASIC
    public partial class InfoAccessTimeFm : BasicStyle3Fm_Basic
#else
    public partial class InfoAccessTimeFm : BasicStyle3Fm
#endif
    {

        public delegate void UpdateDelegate(string code, string name);
        public event UpdateDelegate onUpdate;

        //public delegate void Update_GetDataFromDBDelegate(int nTab);
        //public event Update_GetDataFromDBDelegate upDlg_onUpdate_GetDataFromDB;

        public string m_strCode;

        SocketFunction m_socFunc = new SocketFunction();

        public InfoAccessTimeFm()
        {
            InitializeComponent();
        }

        private void InfoAccessTimeFm_Load(object sender, EventArgs e)
        {
            GetCodeList();
            RefreshControl();

            cbCode.Text = m_strCode;
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_ADD_AC_ACCESSTIME);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_ACCESS_ACCTIME_INFO);

            btnOK.Text = MultiLanguage.GetText(MultiLanUnique.TDM_APPLY);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            lbCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            lbName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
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

        public override void InitFont()
        {
            base.InitFont();

            btnOK.Font = Font;
            btnClose.Font = Font;
        }

        private void GetCodeList()
        {
            byte[] d_code = new byte[SIZE.CODE4 + 1];
            byte[] l_code = new byte[4];

            string strCode;

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("cAccessTime", 1, "",
                    "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code);

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strCode = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                        cbCode.Items.Add(strCode);
                    }
                }
            }
            catch { }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }
        }

        private void RefreshControl()
        {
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
            catch { }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }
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
            catch { }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }
            cbHolidayGroup.SelectedIndex = 0;
        }


        private bool ucTimeLine_onChangedValue(int index, int a, string value)
        {
            return true;
        }

        private void ucTimeLineHoliday_Load(object sender, EventArgs e)
        {

        }

        private void cbCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            string strQ;

            string strHoliday;
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_holiday = new byte[SIZE.CODE4 + 1]; byte[] l_holiday = new byte[4];
            byte[] d_timezone1 = new byte[SIZE.CODE4 + 1]; byte[] l_timezone1 = new byte[4];
            byte[] d_timezone2 = new byte[SIZE.CODE4 + 1]; byte[] l_timezone2 = new byte[4];
            byte[] d_timezone3 = new byte[SIZE.CODE4 + 1]; byte[] l_timezone3 = new byte[4];
            byte[] d_timezone4 = new byte[SIZE.CODE4 + 1]; byte[] l_timezone4 = new byte[4];
            byte[] d_timezone5 = new byte[SIZE.CODE4 + 1]; byte[] l_timezone5 = new byte[4];
            byte[] d_timezone6 = new byte[SIZE.CODE4 + 1]; byte[] l_timezone6 = new byte[4];
            byte[] d_timezone7 = new byte[SIZE.CODE4 + 1]; byte[] l_timezone7 = new byte[4];
            byte[] d_timezone8 = new byte[SIZE.CODE4 + 1]; byte[] l_timezone8 = new byte[4];
            byte[] d_remark = new byte[SIZE.REMARK + 1]; byte[] l_remark = new byte[4];

            strQ = string.Format("where C_Code = '{0}'", cbCode.Text);
            byte retVal = SocketManager.UDBClient.dbRecordRead("cAccessTime", 11, strQ,
                "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                "C_Holiday", UDBClient.DefColType.COL_CHAR, d_holiday, d_holiday.Length, l_holiday,
                "C_Sun", UDBClient.DefColType.COL_CHAR, d_timezone1, d_timezone1.Length, l_timezone1,
                "C_Mon", UDBClient.DefColType.COL_CHAR, d_timezone2, d_timezone2.Length, l_timezone2,
                "C_The", UDBClient.DefColType.COL_CHAR, d_timezone3, d_timezone3.Length, l_timezone3,
                "C_Wed", UDBClient.DefColType.COL_CHAR, d_timezone4, d_timezone4.Length, l_timezone4,
                "C_Thu", UDBClient.DefColType.COL_CHAR, d_timezone5, d_timezone5.Length, l_timezone5,
                "C_Fri", UDBClient.DefColType.COL_CHAR, d_timezone6, d_timezone6.Length, l_timezone6,
                "C_Sat", UDBClient.DefColType.COL_CHAR, d_timezone7, d_timezone7.Length, l_timezone7,
                "C_Hol", UDBClient.DefColType.COL_CHAR, d_timezone8, d_timezone8.Length, l_timezone8,
                "C_Remark", UDBClient.DefColType.COL_VCHAR, d_remark, d_remark.Length, l_remark);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                txtName.Text = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));

                int idx = cbSunday.FindString(Common.GetString(d_timezone1, 0, BitConverter.ToInt32(l_timezone1, 0)));
                cbSunday.SelectedIndex = idx < 0 ? 0 : idx;
                idx = cbMonday.FindString(Common.GetString(d_timezone2, 0, BitConverter.ToInt32(l_timezone2, 0)));
                cbMonday.SelectedIndex = idx < 0 ? 0 : idx;
                idx = cbTuesday.FindString(Common.GetString(d_timezone3, 0, BitConverter.ToInt32(l_timezone3, 0)));
                cbTuesday.SelectedIndex = idx < 0 ? 0 : idx;
                idx = cbWednesday.FindString(Common.GetString(d_timezone4, 0, BitConverter.ToInt32(l_timezone4, 0)));
                cbWednesday.SelectedIndex = idx < 0 ? 0 : idx;
                idx = cbThursday.FindString(Common.GetString(d_timezone5, 0, BitConverter.ToInt32(l_timezone5, 0)));
                cbThursday.SelectedIndex = idx < 0 ? 0 : idx;
                idx = cbFriday.FindString(Common.GetString(d_timezone6, 0, BitConverter.ToInt32(l_timezone6, 0)));
                cbFriday.SelectedIndex = idx < 0 ? 0 : idx;
                idx = cbSaturday.FindString(Common.GetString(d_timezone7, 0, BitConverter.ToInt32(l_timezone7, 0)));
                cbSaturday.SelectedIndex = idx < 0 ? 0 : idx;
                idx = cbHoliday.FindString(Common.GetString(d_timezone8, 0, BitConverter.ToInt32(l_timezone8, 0)));
                cbHoliday.SelectedIndex = idx < 0 ? 0 : idx;
            }

            strHoliday = Common.GetString(d_holiday, 0, BitConverter.ToInt32(l_holiday, 0));
            cbHolidayGroup.SelectedIndex = cbHolidayGroup.FindString(strHoliday);

        }

        private void cbSunday_SelectedIndexChanged(object sender, EventArgs e)
        {
            ucTimeLineSunday.Clear();
            byte[] d_Timezone = new byte[SIZE.TIMEZONE + 1];
            byte[] l_Timezone = new byte[4];

            int hour1, hour2, min1, min2;
            string strMsg;

            string sCode;
            sCode = cbSunday.Items[cbSunday.SelectedIndex < 0 ? 0 : cbSunday.SelectedIndex].ToString().Substring(0, 4);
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

                        ucTimeLineSunday.SetValue(0, hour1, min1, hour2, min2, out strMsg);
                        ucTimeLineSunday.Refresh();
                    }
                }
            }
            catch { }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }

        }

        private void cbMonday_SelectedIndexChanged(object sender, EventArgs e)
        {
            ucTimeLineMonday.Clear();
            byte[] d_Timezone = new byte[SIZE.TIMEZONE + 1];
            byte[] l_Timezone = new byte[4];

            int hour1, hour2, min1, min2;
            string strMsg;

            string sCode;
            sCode = cbMonday.Items[cbMonday.SelectedIndex < 0 ? 0 : cbMonday.SelectedIndex].ToString().Substring(0, 4);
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

                        ucTimeLineMonday.SetValue(0, hour1, min1, hour2, min2, out strMsg);
                        ucTimeLineMonday.Refresh();
                    }
                }
            }
            catch { }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }
        }

        private void cbTuesday_SelectedIndexChanged(object sender, EventArgs e)
        {
            ucTimeLineTuesday.Clear();
            byte[] d_Timezone = new byte[SIZE.TIMEZONE + 1];
            byte[] l_Timezone = new byte[4];

            int hour1, hour2, min1, min2;
            string strMsg;

            string sCode;
            sCode = cbTuesday.Items[cbTuesday.SelectedIndex < 0 ? 0 : cbTuesday.SelectedIndex].ToString().Substring(0, 4);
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

                        ucTimeLineTuesday.SetValue(0, hour1, min1, hour2, min2, out strMsg);
                        ucTimeLineTuesday.Refresh();
                    }
                }
            }
            catch { }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }
        }

        private void cbWednesday_SelectedIndexChanged(object sender, EventArgs e)
        {
            ucTimeLineWednesday.Clear();
            byte[] d_Timezone = new byte[SIZE.TIMEZONE + 1];
            byte[] l_Timezone = new byte[4];

            int hour1, hour2, min1, min2;
            string strMsg;

            string sCode;
            sCode = cbWednesday.Items[cbWednesday.SelectedIndex < 0 ? 0 : cbWednesday.SelectedIndex].ToString().Substring(0, 4);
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

                        ucTimeLineWednesday.SetValue(0, hour1, min1, hour2, min2, out strMsg);
                        ucTimeLineWednesday.Refresh();
                    }
                }
            }
            catch { }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }
        }

        private void cbThursday_SelectedIndexChanged(object sender, EventArgs e)
        {
            ucTimeLineThursday.Clear();
            byte[] d_Timezone = new byte[SIZE.TIMEZONE + 1];
            byte[] l_Timezone = new byte[4];

            int hour1, hour2, min1, min2;
            string strMsg;

            string sCode;
            sCode = cbThursday.Items[cbThursday.SelectedIndex < 0 ? 0 : cbThursday.SelectedIndex].ToString().Substring(0, 4);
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

                        ucTimeLineThursday.SetValue(0, hour1, min1, hour2, min2, out strMsg);
                        ucTimeLineThursday.Refresh();
                    }
                }
            }
            catch { }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }
        }

        private void cbFriday_SelectedIndexChanged(object sender, EventArgs e)
        {
            ucTimeLineFriday.Clear();
            byte[] d_Timezone = new byte[SIZE.TIMEZONE + 1];
            byte[] l_Timezone = new byte[4];

            int hour1, hour2, min1, min2;
            string strMsg;

            string sCode;
            sCode = cbFriday.Items[cbFriday.SelectedIndex < 0 ? 0 : cbFriday.SelectedIndex].ToString().Substring(0, 4);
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

                        ucTimeLineFriday.SetValue(0, hour1, min1, hour2, min2, out strMsg);
                        ucTimeLineFriday.Refresh();
                    }
                }
            }
            catch { }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }
        }

        private void cbSaturday_SelectedIndexChanged(object sender, EventArgs e)
        {
            ucTimeLineSaturday.Clear();
            byte[] d_Timezone = new byte[SIZE.TIMEZONE + 1];
            byte[] l_Timezone = new byte[4];

            int hour1, hour2, min1, min2;
            string strMsg;

            string sCode;
            sCode = cbSaturday.Items[cbSaturday.SelectedIndex < 0 ? 0 : cbSaturday.SelectedIndex].ToString().Substring(0, 4);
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

                        ucTimeLineSaturday.SetValue(0, hour1, min1, hour2, min2, out strMsg);
                        ucTimeLineSaturday.Refresh();
                    }
                }
            }
            catch { }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }
        }

        private void cbHoliday_SelectedIndexChanged(object sender, EventArgs e)
        {
            ucTimeLineHoliday.Clear();
            byte[] d_Timezone = new byte[SIZE.TIMEZONE + 1];
            byte[] l_Timezone = new byte[4];

            int hour1, hour2, min1, min2;
            string strMsg;

            string sCode;
            sCode = cbHoliday.Items[cbHoliday.SelectedIndex < 0 ? 0 : cbHoliday.SelectedIndex].ToString().Substring(0, 4);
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

                        ucTimeLineHoliday.SetValue(0, hour1, min1, hour2, min2, out strMsg);
                        ucTimeLineHoliday.Refresh();
                    }
                }
            }
            catch { }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            //if(cbCode.Text == "0000")
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_DEFAULTCODE), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}

            byte[] d_code = new byte[SIZE.CODE4 + 1];
            byte[] l_code = new byte[4];

            string strName = "";
            int d_flag = 1;
            string strCode = "";
            string strtimezonecode1 = "";
            string strtimezonecode2 = "";
            string strtimezonecode3 = "";
            string strtimezonecode4 = "";
            string strtimezonecode5 = "";
            string strtimezonecode6 = "";
            string strtimezonecode7 = "";
            string strtimezonecode8 = "";
            string strholidaygroup = "";
            string strRemark = "";
            string strTemp;

            strCode = cbCode.Text;

            if (!CheckCodeAndName(SIZE.CODE4, SIZE.NAME))
            {
                return;
            }

            strName = txtName.Text;
            strTemp = cbSunday.Text;
            strtimezonecode1 = strTemp.Substring(0, 4);
            strTemp = cbMonday.Text;
            strtimezonecode2 = strTemp.Substring(0, 4);
            strTemp = cbTuesday.Text;
            strtimezonecode3 = strTemp.Substring(0, 4);
            strTemp = cbWednesday.Text;
            strtimezonecode4 = strTemp.Substring(0, 4);
            strTemp = cbThursday.Text;
            strtimezonecode5 = strTemp.Substring(0, 4);
            strTemp = cbFriday.Text;
            strtimezonecode6 = strTemp.Substring(0, 4);
            strTemp = cbSaturday.Text;
            strtimezonecode7 = strTemp.Substring(0, 4);
            strTemp = cbHoliday.Text;
            strtimezonecode8 = strTemp.Substring(0, 4);
            strTemp = cbHolidayGroup.Text;
            strholidaygroup = strTemp.Substring(0, 4);

            string strQ;
            strQ = string.Format("where C_Code = '{0}'", strCode);
            byte retVal = SocketManager.UDBClient.dbRecordRead("cAccessTime", 1, strQ,
                "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code);

            bool isInsert = false;
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                //update
                retVal = SocketManager.UDBClient.dbRecordUpdate("cAccessTime", 12, strQ,
                    "C_Name", UDBClient.DefColType.COL_CHAR, strName, Common.GetLength(strName),
                    "L_Flag", UDBClient.DefColType.COL_LONG, d_flag, 4,
                    "C_Holiday", UDBClient.DefColType.COL_CHAR, strholidaygroup, Common.GetLength(strholidaygroup),
                    "C_Sun", UDBClient.DefColType.COL_CHAR, strtimezonecode1, Common.GetLength(strtimezonecode1),
                    "C_Mon", UDBClient.DefColType.COL_CHAR, strtimezonecode2, Common.GetLength(strtimezonecode2),
                    "C_The", UDBClient.DefColType.COL_CHAR, strtimezonecode3, Common.GetLength(strtimezonecode3),
                    "C_Wed", UDBClient.DefColType.COL_CHAR, strtimezonecode4, Common.GetLength(strtimezonecode4),
                    "C_Thu", UDBClient.DefColType.COL_CHAR, strtimezonecode5, Common.GetLength(strtimezonecode5),
                    "C_Fri", UDBClient.DefColType.COL_CHAR, strtimezonecode6, Common.GetLength(strtimezonecode6),
                    "C_Sat", UDBClient.DefColType.COL_CHAR, strtimezonecode7, Common.GetLength(strtimezonecode7),
                    "C_Hol", UDBClient.DefColType.COL_CHAR, strtimezonecode8, Common.GetLength(strtimezonecode8),
                    "C_Remark", UDBClient.DefColType.COL_CHAR, strRemark, Common.GetLength(strRemark));
            }
            else
            {
                isInsert = true;
                //Insert
                retVal = SocketManager.UDBClient.dbRecordWrite("cAccessTime", 13,
                    "C_Code", UDBClient.DefColType.COL_CHAR, strCode, Common.GetLength(strCode),
                    "C_Name", UDBClient.DefColType.COL_CHAR, strName, Common.GetLength(strName),
                    "L_Flag", UDBClient.DefColType.COL_LONG, d_flag, 4,
                    "C_Holiday", UDBClient.DefColType.COL_CHAR, strholidaygroup, Common.GetLength(strholidaygroup),
                    "C_Sun", UDBClient.DefColType.COL_CHAR, strtimezonecode1, Common.GetLength(strtimezonecode1),
                    "C_Mon", UDBClient.DefColType.COL_CHAR, strtimezonecode2, Common.GetLength(strtimezonecode2),
                    "C_The", UDBClient.DefColType.COL_CHAR, strtimezonecode3, Common.GetLength(strtimezonecode3),
                    "C_Wed", UDBClient.DefColType.COL_CHAR, strtimezonecode4, Common.GetLength(strtimezonecode4),
                    "C_Thu", UDBClient.DefColType.COL_CHAR, strtimezonecode5, Common.GetLength(strtimezonecode5),
                    "C_Fri", UDBClient.DefColType.COL_CHAR, strtimezonecode6, Common.GetLength(strtimezonecode6),
                    "C_Sat", UDBClient.DefColType.COL_CHAR, strtimezonecode7, Common.GetLength(strtimezonecode7),
                    "C_Hol", UDBClient.DefColType.COL_CHAR, strtimezonecode8, Common.GetLength(strtimezonecode8),
                    "C_Remark", UDBClient.DefColType.COL_CHAR, strRemark, Common.GetLength(strRemark));
            }

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                //upDlg_onUpdate_GetDataFromDB(1);
                if (onUpdate != null)
                    onUpdate(strCode, strName);
                
                DBFunction dbFunc = new DBFunction();
                if (isInsert)
                {
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ACCESS, LOG.DETAIL_ACCESSTIME, LOG.PROC_INSERT, strCode);
                    cbCode.Items.Add(strCode);
                }
                else
                {
                    dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_ACCESS, LOG.DETAIL_ACCESSTIME, LOG.PROC_MODIFY, strCode);
                }

                m_socFunc.BroadcastClientModify(JOB.CLASS_ACCESS, JOB.PROC_MODIFY, strCode, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //InitControl();
            }
        }

        private void InitControl()
        {
            cbCode.Text = "";
            txtName.Text = "";
            cbSunday.SelectedIndex = 0;
            cbMonday.SelectedIndex = 0;
            cbTuesday.SelectedIndex = 0;
            cbWednesday.SelectedIndex = 0;
            cbThursday.SelectedIndex = 0;
            cbFriday.SelectedIndex = 0;
            cbSaturday.SelectedIndex = 0;
            cbHolidayGroup.SelectedIndex = 0;
            cbHoliday.SelectedIndex = 0;
        }

        bool CheckCodeAndName(int nCodeLen, int nNameLen)
        {
            string strCode = "";
            string strName = "";

            strCode = cbCode.Text;
            strName = txtName.Text;

            if (strCode.Equals(Global.NONE_DEFINED))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_DEFAULTCODE), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbCode.Focus();
                return false;
            }

            if (nCodeLen == SIZE.CODE2 || nCodeLen == SIZE.CODE4)
            {
                if (!Common.IsRightCode(strCode, nCodeLen))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbCode.Focus();
                    return false;
                }
            }
            else
            {
                if (!Common.IsRightCode(strCode, 0))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbCode.Focus();
                    return false;
                }
            }

            if (strName.Length == 0 || Common.GetLength(strName) > SIZE.NAME)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NAME), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            if (!CheckCodeLength(nCodeLen))
            {
                return false;
            }

            if (!CheckNameLength(nNameLen))
            {
                return false;
            }

            return true;
        }

        bool CheckCodeLength(int nSize)
        {
            string strCode;
            strCode = cbCode.Text;

            if (strCode.Length > nSize)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATALENGTH), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbCode.Focus();
                return false;
            }
            return true;
        }

        bool CheckNameLength(int nSize)
        {
            string strName;
            strName = txtName.Text;

            if (strName.Length > nSize)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATALENGTH));
                cbCode.Focus();
                return false;
            }
            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

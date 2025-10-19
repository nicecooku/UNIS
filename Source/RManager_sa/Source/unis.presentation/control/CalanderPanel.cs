using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using unis.presentation.view.work;
using unis.datamodel;
using unis.presentation.view.meal;
using unis.socket;
using unis.socket.client;
using unis.common;

namespace unis.controls
{
    public class CalanderPanel : TableLayoutPanel
    {
        MainClassType m_type;

        int Month = DateTime.Now.Month;

        public List<ucCalendarWorkDay> m_workCtrList = new List<ucCalendarWorkDay>();
        public List<ucCalendarMealDay> m_mealCtrList = new List<ucCalendarMealDay>();
        DateTime Start;


        public CalanderPanel(MainClassType type)
        {
            //             //더블버퍼링을 써서 화면 깜박임 방지
            //             this.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, true);
            //             this.UpdateStyles();

            m_type = type;

            //Invalidate();
            this.BackColor = Color.WhiteSmoke;

            Start = DateTime.Now;
        }

        public void setRowColumns(int rows, int columns)
        {
            ColumnCount = columns;
            RowCount = rows;
            //             for (int i = 0; i < RowCount; i++) RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            //             for (int i = 0; i < ColumnCount; i++) ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            float RowHeight = 100 / RowCount;             //자동으로 행의 크기를 맞추어 주기 위해 100% 에서 행의 수만큼 나누어준다
            float ColWidth = 100 / ColumnCount;          //자동으로 열의 크기를 맞추어 주기 위해 100% 에서 열의 수만큼 나누어준다

            int cnt = 0;
            for (int i = 0; i < RowCount; i++)
            {               //행의 높이를 균등하게 설정해준다.
                RowStyles.Add(new RowStyle(SizeType.Percent, RowHeight));

                for (int j = 0; j < ColumnCount; j++)
                {                    //열의 넓이를 균등하게 설정해준다.
                    ColumnStyles.Add(new ColumnStyle(SizeType.Percent, ColWidth));
                    if (m_type == MainClassType.TimeAndAttendance)
                    {
                        ucCalendarWorkDay ctr = new ucCalendarWorkDay();

                        //ctr.Click += new EventHandler(tb_Click);
                        ctr.MouseDoubleClick += new MouseEventHandler(ctr_MouseDoubleClick);
                        ctr.Enabled = false;
                        ctr.Margin = new Padding(0, 0, 1, 1); // 간격
                        ctr.Dock = DockStyle.Fill;
                        if (j == 0)
                            ctr.SetColor(Color.FromArgb(255, 251, 206, 206), Color.FromArgb(255, 255, 240, 240));

                        m_workCtrList.Add(ctr);
                        Controls.Add(m_workCtrList[cnt++], j, i);
                    }
                    else if (m_type == MainClassType.Meal)
                    {
                        ucCalendarMealDay ctr = new ucCalendarMealDay();

                        //ctr.Click += new EventHandler(tb_Click);
                        ctr.MouseDoubleClick += new MouseEventHandler(ctr_MouseDoubleClick);
                        ctr.Enabled = false;
                        ctr.Margin = new Padding(0, 0, 1, 1); // 간격
                        ctr.Dock = DockStyle.Fill;
                        if (j == 0)
                            ctr.SetColor(Color.FromArgb(255, 251, 206, 206), Color.FromArgb(255, 255, 240, 240));

                        m_mealCtrList.Add(ctr);
                        Controls.Add(m_mealCtrList[cnt++], j, i);
                    }

                }
            }
        }

        void ctr_DoubleClick(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        //LoadingCycle m_loadingcycle;

        /// <summary>
        /// Detail View
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void tb_Click(object sender, EventArgs e)
        {
            //m_loadingcycle = new LoadingCycle();
            //m_loadingcycle.Show();
            //m_loadingcycle.Message("asdf");
            DateTime now = new DateTime();
            if (sender is ucCalendarWorkDay)
                now = new DateTime(Start.Year, Start.Month, Convert.ToInt32(((ucCalendarWorkDay)sender).lblDay.Text));
            else if (sender is ucCalendarMealDay)
                now = new DateTime(Start.Year, Start.Month, Convert.ToInt32(((ucCalendarMealDay)sender).lblDay.Text));
            string strDay = string.Format("C_Date='{0}'", now.ToString("yyyy-MM-dd"));
        }

        void ctr_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            DateTime now = new DateTime();
            if (sender is ucCalendarWorkDay)
            {
                now = new DateTime(Start.Year, Start.Month, Convert.ToInt32(((ucCalendarWorkDay)sender).lblDay.Text));
                SearchPeriodResultFm dlg = new SearchPeriodResultFm();
                dlg.m_setDateTime = now;
                dlg.ShowDialog(this);
            }
            else if (sender is ucCalendarMealDay)
            {
                now = new DateTime(Start.Year, Start.Month, Convert.ToInt32(((ucCalendarMealDay)sender).lblDay.Text));
                SearchRecordFm dlg = new SearchRecordFm();
                dlg.dtStart.Value = now;
                dlg.dtEnd.Value = now.AddHours(23.99);
                dlg.ShowDialog(this);
            }

        }

        public void setMonth(DateTime DT)
        {
            clearDay();

            Start = new DateTime(DT.Year, DT.Month, 1);
            int End = DateTime.DaysInMonth(DT.Year, DT.Month);
            int week = (int)Start.DayOfWeek;
            DateTime TFDate;

            for (int var = 1; var <= End; var++)
            {
                TFDate = DateTime.Parse(DT.Year + "-" + DT.Month + "-" + string.Format("{0:00}", var));

                if (m_type == MainClassType.TimeAndAttendance)
                {
                    m_workCtrList[var + week - 1].Enabled = true;
                    m_workCtrList[var + week - 1].lblDay.Visible = true;
                    m_workCtrList[var + week - 1].lblAttend.Visible = true;
                    m_workCtrList[var + week - 1].lblInResult.Visible = true;
                    m_workCtrList[var + week - 1].lblAbsent.Visible = true;
                    m_workCtrList[var + week - 1].lblOutResult.Visible = true;
                    m_workCtrList[var + week - 1].lblLate.Visible = true;
                    m_workCtrList[var + week - 1].lblRemaindResult.Visible = true;

                    m_workCtrList[var + week - 1].lblDay.Text = string.Format("{0:00}", var);

                    if ((int)TFDate.DayOfWeek == 0) // Sunday
                    {
                        m_workCtrList[var + week - 1].lblDay.ForeColor = Color.Red;
                        //ctrList[var + week - 1].SetColor(Color.FromArgb(255, 50, 50, 50), Color.FromArgb(255, 100, 100, 100));
                    }
                    else if ((int)TFDate.DayOfWeek == 6)//Saturday
                    {
                        m_workCtrList[var + week - 1].lblDay.ForeColor = Color.FromArgb(239, 163, 163);
                    }

                    // update count
                    DateTime now = new DateTime(DT.Year, DT.Month, var);
                    int nAttendanceCtn = 0;
                    int nAbsentCtn = 0;
                    int nLateCtn = 0;

                    GetWorkCount(now, ref nAttendanceCtn, ref nAbsentCtn, ref nLateCtn);
                    m_workCtrList[var + week - 1].SetCount(now, nAttendanceCtn, nAbsentCtn, nLateCtn, "");

                }
                else if (m_type == MainClassType.Meal)
                {
                    m_mealCtrList[var + week - 1].Enabled = true;
                    m_mealCtrList[var + week - 1].lblDay.Visible = true;
                    m_mealCtrList[var + week - 1].lblBreakfast.Visible = true;
                    m_mealCtrList[var + week - 1].lblInResult.Visible = true;
                    m_mealCtrList[var + week - 1].lblLunch.Visible = true;
                    m_mealCtrList[var + week - 1].lblOutResult.Visible = true;
                    m_mealCtrList[var + week - 1].lblDinner.Visible = true;
                    m_mealCtrList[var + week - 1].lblRemaindResult.Visible = true;

                    m_mealCtrList[var + week - 1].lblDay.Text = string.Format("{0:00}", var);

                    if ((int)TFDate.DayOfWeek == 0) // Sunday
                    {
                        m_mealCtrList[var + week - 1].lblDay.ForeColor = Color.Red;
                        //ctrList[var + week - 1].SetColor(Color.FromArgb(255, 50, 50, 50), Color.FromArgb(255, 100, 100, 100));
                    }
                    else if ((int)TFDate.DayOfWeek == 6)//Saturday
                    {
                        m_mealCtrList[var + week - 1].lblDay.ForeColor = Color.FromArgb(239, 163, 163);
                    }

                    // update count
                    DateTime now = new DateTime(DT.Year, DT.Month, var);

                    int nBreakfastCtn = 0;
                    int nLunchCtn = 0;
                    int nDinnerCtn = 0;
                    int nEctCnt = 0;

                    GetMealCount(now, ref nBreakfastCtn, ref nLunchCtn, ref nDinnerCtn, ref nEctCnt);
                    m_mealCtrList[var + week - 1].SetCount(now, nBreakfastCtn, nLunchCtn, nDinnerCtn, "");

                }
            }
        }

        public void clearDay()
        {
            if (m_type == MainClassType.TimeAndAttendance)
            {
                foreach (ucCalendarWorkDay var in m_workCtrList)
                {
                    var.Enabled = false;
                    var.lblDay.Visible = false;
                    var.lblDay.Text = string.Empty;
                    var.lblAttend.Visible = false;
                    var.lblInResult.Visible = false;
                    var.lblAbsent.Visible = false;
                    var.lblOutResult.Visible = false;
                    var.lblLate.Visible = false;
                    var.lblRemaindResult.Visible = false;
                }
            }
            else if (m_type == MainClassType.Meal)
            {
                foreach (ucCalendarMealDay var in m_mealCtrList)
                {
                    var.Enabled = false;
                    var.lblDay.Visible = false;
                    var.lblDay.Text = string.Empty;
                    var.lblBreakfast.Visible = false;
                    var.lblInResult.Visible = false;
                    var.lblLunch.Visible = false;
                    var.lblOutResult.Visible = false;
                    var.lblDinner.Visible = false;
                    var.lblRemaindResult.Visible = false;
                }
            }
        }

        /// <summary>
        /// 카운트 다시 계산
        /// </summary>
        public void RefreshCount()
        {
            if (m_type == MainClassType.TimeAndAttendance)
            {
                foreach (ucCalendarWorkDay item in m_workCtrList)
                {
                    item.GetWorkCount();
                }
            }
            else if (m_type == MainClassType.Meal)
            {
                foreach (ucCalendarMealDay item in m_mealCtrList)
                {
                    item.GetMealCount();
                }
            }

        }

        //------------------------------- 근태 관련 코드 -------------------------------//
        private bool GetWorkCount(DateTime dt, ref int nAttendanceCnt, ref int nAbsentCnt, ref int nLateCnt)
        {
            bool bResult = true;

            byte[] d_uid = new byte[4]; byte[] l_uid = new byte[4];
            byte[] d_workState = new byte[4]; byte[] l_workState = new byte[4];
            byte[] d_late = new byte[4]; byte[] l_late = new byte[4];

            //string wq = string.Format("where C_WorkDate = '{0}' and L_Complete=1 group by l_uid, l_mode", dt.ToString("yyyyMMdd"));
            string wq = string.Format("where C_WorkDate = '{0}' and L_Complete=1 and L_WorkState <> 0", dt.ToString("yyyyMMdd"));

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("wWorkResult", 3, wq,
                            "L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid,
                            "L_WorkState", UDBClient.DefColType.COL_LONG, d_workState, d_workState.Length, l_workState,
                            "L_LateTime", UDBClient.DefColType.COL_LONG, d_late, d_late.Length, l_late);
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        int nUid = BitConverter.ToInt32(d_uid, 0);
                        int nWorkState = BitConverter.ToInt32(d_workState, 0);
                        int nLateTime = BitConverter.ToInt32(d_late, 0);
                        if (nWorkState == 1)
                            nAttendanceCnt++;
                        else if (nWorkState == 2)
                            nAbsentCnt++;
                        if (nLateTime > 0)
                            nLateCnt++;
                    }
                    if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        bResult = false;
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    bResult = false;
                }
            }
            catch { }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            return bResult;
        }
        //------------------------------- 근태 관련 코드 끝 -------------------------------//

        //------------------------------- 식수 관련 코드 -------------------------------//
        private bool GetMealCount(DateTime dt, ref int nBreakfastCnt, ref int nLunchCnt, ref int nDinnerCnt, ref int nEtcCnt)
        {
            bool bResult = true;

            byte[] d_type = new byte[4];
            byte[] d_count = new byte[4];
            byte[] l_type = new byte[4];
            byte[] l_count = new byte[4];

            string wq = string.Format("where a.C_Date = '{0}'", dt.ToString("yyyyMMdd"));
            //관리자에 따라 조건 필터링
            if(SystemConfig.LogonInfo.auth.mgrScope == 1)   // 사업장
            {
                wq = wq + "and (a.C_Office = '" + SystemConfig.LogonInfo.cOffice + "' or a.C_Office = '****')";
            }
            else if(SystemConfig.LogonInfo.auth.mgrScope == 0)  //부서
            {
                wq = wq + "and (a.C_Post = '" + SystemConfig.LogonInfo.cPost + "' or a.C_Post = '****')";
            }
            wq = wq + " and a.C_Date = b.C_Date and a.C_Time = b.C_Time ";
            wq = wq + " and a.L_TID = b.L_TID and a.L_UID = b.L_UID ";
            wq = wq + " group by b.L_MealType";




            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("tEnter a, tMealEnter b", 2, wq,
                            "b.L_MealType", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
                            "sum(b.L_MealCount)", UDBClient.DefColType.COL_LONG, d_count, d_count.Length, l_count);
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        int type = BitConverter.ToInt32(d_type, 0);
                        int count = BitConverter.ToInt32(d_count, 0);

                        switch (type)
                        {
                            case 0:
                                nBreakfastCnt += count;
                                break;
                            case 1:
                                nLunchCnt += count;
                                break;
                            case 2:
                                nDinnerCnt += count;
                                break;
                            default:
                                nEtcCnt += count;
                                break;
                        }

                    }
                    if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        bResult = false;
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    bResult = false;
                }
            }
            catch { }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            return bResult;
        }
        //------------------------------- 식수 관련 코드 끝 -------------------------------//




    }

}

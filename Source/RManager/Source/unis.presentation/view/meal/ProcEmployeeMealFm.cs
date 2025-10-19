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
using unis.socket.client;

namespace unis.presentation.view.meal
{
    public partial class ProcEmployeeMealFm : BasicStyle3Fm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        public ProcEmployeeMealFm()
        {
            InitializeComponent();

            dtpStart.Value = DateTime.Today;
            dtpEnd.Value = DateTime.Today;

            RefreshData();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_PROC_MEAL_MANUALLY);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_MEAL_PROC_MEAL_MANUALLY);

            grbSetPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_PERIOD);
            btnProcess.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PROCESS);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);
            lblFromTo.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);
            //GetDlgItem(IDC_ST_SELECT)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDC_SELECT_EMPLOYE));
            //chkIgnoreModifiedRecord.Text = MultiLanguage.GetText(MultiLanUnique.TDC_IGNORE_MODIFY);
            //GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDC_RESET_COLUMN2));

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_empNumber.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SOCIALID);
            col_mealCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE_MEAL);
            col_result.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT);
            col_remark.Text = MultiLanguage.GetText(MultiLanUnique.TDC_REMARK);
        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;

            btnProcess.Font = Font;
            btnClose.Font = Font;
        }

        private void RefreshData()
        {
            lsvData.Items.Clear();

            foreach (User usr in SystemConfig.UserInfo.GetUsers(0, 1))
            {
                Employee emp = SystemConfig.EmployeeInfo.GetEmployee(usr.ID);
                ListViewItem lvi = new ListViewItem();
                lvi.Checked = true;
                lvi.SubItems.Add(usr.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                lvi.SubItems.Add(usr.Name);
                lvi.SubItems.Add(usr.Unique);
                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.MealTypeInfo.GetMealType(emp.Meal)));
                lvi.SubItems.Add("");
                lvi.SubItems.Add("");
                lsvData.Items.Add(lvi);


            }
            lsvData.SortColumn(1);

        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (lsvData.CheckedItems.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SELECT_USER));
                return;
            }
            if (dtpEnd.Value < dtpStart.Value)
            {
                dtpStart.Focus();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERR_PERIOD));
                return;
            }

            WaitDialog.Show(true);
            int nCount = lsvData.Items.Count;
            for (int i = 0; i < nCount; i++) // 체크한 사원별 처리
            {
                if (!lsvData.Items[i].Checked) continue;

                string strUID = lsvData.Items[i].SubItems[1].Text;
                List<AuthLog> authLogs = new List<AuthLog>();
                bool isSuccess = true;
                byte retVal;
                string strQuery;

                try
                {
                    byte[] d_date = new byte[SIZE.DATEONLY + 10]; byte[] l_date = new byte[4];
                    byte[] d_time = new byte[SIZE.TIMEONLY + 10]; byte[] l_time = new byte[4];

                    byte[] d_tid = new byte[4]; byte[] l_tid = new byte[4];
                    byte[] d_uid = new byte[4]; byte[] l_uid = new byte[4];
                    byte[] d_name = new byte[256 + 1]; byte[] l_name = new byte[4];
                    byte[] d_unique = new byte[256 + 1]; byte[] l_unique = new byte[4];
                    byte[] d_card = new byte[40]; byte[] l_card = new byte[4];
                    byte[] d_user = new byte[4]; byte[] l_user = new byte[4];
                    byte[] d_mode = new byte[4]; byte[] l_mode = new byte[4];
                    byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
                    byte[] d_result = new byte[4]; byte[] l_result = new byte[4];
                    byte[] d_ispicture = new byte[4]; byte[] l_ispicture = new byte[4];
                    byte[] d_Etc = new byte[4]; byte[] l_Etc = new byte[4];
                    byte[] d_web = new byte[5]; byte[] l_web = new byte[4];
                    byte[] d_remark = new byte[256]; byte[] l_remark = new byte[4];
                    byte[] d_property = new byte[SIZE.LOG_PROPERTY + 1]; byte[] l_property = new byte[4];
                    byte[] d_device = new byte[4]; byte[] l_device = new byte[4];
                    byte[] d_jobCode = new byte[4]; byte[] l_jobCode = new byte[4];

                    strQuery = string.Format("Where C_Date>='{0}' and C_Date<='{1}' and L_UID={2}", dtpStart.Value.ToString("yyyyMMdd"), dtpEnd.Value.ToString("yyyyMMdd"), strUID);
                    retVal = SocketManager.UDBClient.dbFetchRead("tEnter", 16, strQuery,
                            "distinct tEnter.C_Date", UDBClient.DefColType.COL_CHAR, d_date, d_date.Length, l_date,
                            "tEnter.C_Time", UDBClient.DefColType.COL_CHAR, d_time, d_time.Length, l_time,
                            "tEnter.L_TID", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid,
                            "tEnter.L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid,
                            "tEnter.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                            "tEnter.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
                            "tEnter.C_Card", UDBClient.DefColType.COL_VCHAR, d_card, d_card.Length, l_card,
                            "tEnter.L_UserType", UDBClient.DefColType.COL_LONG, d_user, d_user.Length, l_user,
                            "tEnter.L_Mode", UDBClient.DefColType.COL_LONG, d_mode, d_mode.Length, l_mode,
                            "tEnter.L_MatchingType", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
                            "tEnter.L_Result", UDBClient.DefColType.COL_LONG, d_result, d_result.Length, l_result,
                            "tEnter.C_Property", UDBClient.DefColType.COL_VCHAR, d_property, d_property.Length, l_property,
                            "tEnter.L_JobCode", UDBClient.DefColType.COL_LONG, d_jobCode, d_jobCode.Length, l_jobCode,
                            "tEnter.L_IsPicture", UDBClient.DefColType.COL_LONG, d_ispicture, d_ispicture.Length, l_ispicture,
                            "tEnter.L_Etc", UDBClient.DefColType.COL_LONG, d_Etc, d_Etc.Length, l_Etc,
                            "tEnter.L_Device", UDBClient.DefColType.COL_LONG, d_device, d_device.Length, l_device

                            );
                    while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        retVal = SocketManager.UDBClient.dbFetchGet();
                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            AuthLog authLog = new AuthLog();
                            string strDate = Common.GetString(d_date, 0, BitConverter.ToInt32(l_date, 0));
                            authLog.Date = strDate.Replace("\0", ""); strDate = strDate.PadRight(8, '0');
                            string strTime = Common.GetString(d_time, 0, BitConverter.ToInt32(l_time, 0));
                            authLog.Time = strTime.Replace("\0", ""); strTime = strTime.PadRight(6, '0');
                            authLog.TID = BitConverter.ToInt32(d_tid, 0);
                            Terminal tinfo = SystemConfig.TerminalInfo.GetTerminal(authLog.TID);
                            if (tinfo != null && tinfo.FnMeal != 1) continue;
                            authLog.UID = BitConverter.ToInt32(d_uid, 0);
                            authLog.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                            authLog.Unique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                            authLog.Card = Common.GetString(d_card, 0, BitConverter.ToInt32(l_card, 0));
                            authLog.UserType = BitConverter.ToInt32(d_user, 0);
                            authLog.Mode = BitConverter.ToInt32(d_mode, 0);
                            authLog.MatchingType = BitConverter.ToInt32(d_type, 0);
                            authLog.Result = BitConverter.ToInt32(d_result, 0);
                            authLog.Property = Common.GetString(d_property, 0, BitConverter.ToInt32(l_property, 0));
                            authLog.JobCode = BitConverter.ToInt32(d_jobCode, 0);
                            authLog.IsPicture = BitConverter.ToInt32(d_ispicture, 0);
                            authLog.Etc = BitConverter.ToInt32(d_Etc, 0);
                            authLog.Device = BitConverter.ToInt32(d_device, 0);
                            authLogs.Add(authLog);
                        }
                        else
                        {
                        }
                    }
                    if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                    {
                        log.Error("[FR:tEnter] Fail to get Result.!!!");
                        isSuccess = false;
                        break;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(Common.ExtractExceptionMsg(ex));
                    isSuccess = false;
                    break;
                }
                finally
                {
                    SocketManager.UDBClient.dbFetchEnd();
                }


                //----------------------------------- 해당 사원의 식수 기록(tMealEnter) 삭제 -----------------------------------//
                strQuery = string.Format("where C_Date >= '{0}' and C_Date <= '{1}' and L_UID = {2}", dtpStart.Value.ToString("yyyyMMdd"), dtpEnd.Value.ToString("yyyyMMdd"), strUID);
                retVal = SocketManager.UDBClient.dbRecordDelete("tMealEnter", strQuery);

                //----------------------------------- 식수 tMealEnter 넣기 -----------------------------------//
                foreach (AuthLog item in authLogs)
                {
                    //if(LogData30->TimeInfo.year == 65535) return false;
                    int nMealPay = 0;
                    string sReason;
                    int nMealCount = 1;
                    string strStatsDate = "";
                    string strUpmode;

                    if(item.UID == 169)
                    {
                        int a = 1;
                    }

                    // meal type 구하기
                    int nMealType = GetMealType(item.UID, item.Time);
                    if (nMealType < 0) continue;

                    if (item.Result == 0)
                        strStatsDate = GetStatsDateForMeal(item.UID, nMealType, item.Date, item.Time);

                    string sMenu = string.Format("{0:00}", item.Mode);
                    //sprintf(sUpmode, "%d", bLogType);
                    strUpmode = "6"; //upload

                    byte[] d_uid = new byte[4]; byte[] len = new byte[4];
                    strQuery = string.Format("where C_Date = '{0}' and C_Time = '{1}' and L_TID = {2} and L_UID = {3}", item.Date, item.Time, item.TID, item.UID);
                    retVal = SocketManager.UDBClient.dbRecordRead("tMealEnter", 1, strQuery,
                        "L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, len);

                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK) continue; // 이미 들어있음

                    switch (item.Result)
                    {
                        case 0:
                            sReason = "00";

                            byte[] d_nMenu1 = new byte[4];
                            byte[] d_nMenu2 = new byte[4];
                            byte[] d_nMenu3 = new byte[4];
                            byte[] d_nMenu4 = new byte[4];
                            //byte[] len = new byte[4];

                            strQuery = string.Format("where L_MealType = {0} order by L_MealType ", nMealType);
                            retVal = SocketManager.UDBClient.dbRecordRead("iMealPay", 4, strQuery,
                                "L_Menu1", UDBClient.DefColType.COL_LONG, d_nMenu1, d_nMenu1.Length, len,
                                "L_Menu2", UDBClient.DefColType.COL_LONG, d_nMenu2, d_nMenu2.Length, len,
                                "L_Menu3", UDBClient.DefColType.COL_LONG, d_nMenu3, d_nMenu3.Length, len,
                                "L_Menu4", UDBClient.DefColType.COL_LONG, d_nMenu4, d_nMenu4.Length, len
                                );

                            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                int nMenu1 = BitConverter.ToInt32(d_nMenu1, 0);
                                int nMenu2 = BitConverter.ToInt32(d_nMenu2, 0);
                                int nMenu3 = BitConverter.ToInt32(d_nMenu3, 0);
                                int nMenu4 = BitConverter.ToInt32(d_nMenu4, 0);

                                if (item.Mode == 1)
                                {
                                    nMealPay = nMenu1 * nMealCount;
                                }
                                else if (item.Mode == 2)
                                {
                                    nMealPay = nMenu2 * nMealCount;
                                }
                                else if (item.Mode == 4)
                                {
                                    nMealPay = nMenu3 * nMealCount;
                                }
                                else if (item.Mode == 5)
                                {
                                    nMealPay = nMenu4 * nMealCount;
                                }
                                else
                                {
                                    nMealPay = nMenu1 * nMealCount;
                                }
                            }
                            else
                            {
                                nMealPay = 0;
                            }

                            break;

                        default:
                            sReason = string.Format("{0:00}", item.Result);

                            nMealCount = 0;
                            nMealPay = 0;

                            break;
                    }

                    retVal = SocketManager.UDBClient.dbRecordWrite("tMealEnter", 11,
                        "C_StatsDate", UDBClient.DefColType.COL_CHAR, strStatsDate, Common.GetLength(strStatsDate),
                        "C_Date", UDBClient.DefColType.COL_CHAR, item.Date, Common.GetLength(item.Date),
                        "C_Time", UDBClient.DefColType.COL_CHAR, item.Time, Common.GetLength(item.Time),
                        "L_TID", UDBClient.DefColType.COL_LONG, item.TID, 4,
                        "L_UID", UDBClient.DefColType.COL_LONG, item.UID, 4,
                        "L_MealType", UDBClient.DefColType.COL_LONG, nMealType, 4,
                        "C_Menu", UDBClient.DefColType.COL_CHAR, sMenu, Common.GetLength(sMenu),
                        "L_MealPay", UDBClient.DefColType.COL_LONG, nMealPay, 4,
                        "C_Reason", UDBClient.DefColType.COL_CHAR, sReason, Common.GetLength(sReason),
                        "C_Upmode", UDBClient.DefColType.COL_CHAR, strUpmode, Common.GetLength(strUpmode),
                        "L_MealCount", UDBClient.DefColType.COL_LONG, nMealCount, 4
                        );

                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK) continue; // OK	
                    else
                    {
                        string strMsg;
                        strMsg = string.Format("Fail to save Meal LOG[{0},{1},{2},{3}].!!!", item.Date, item.Time, item.TID, item.UID);
                        MessageBoxEx.Show(strMsg);
                        isSuccess = false;
                        break;
                    }

                }

                if (isSuccess)
                {
                    lsvData.Items[i].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDC_PROC_OK);
                    lsvData.Items[i].Checked = false;
                }
                else
                {
                    lsvData.Items[i].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDC_PROC_NG);
                }

                Application.DoEvents();

                DBFunction dbFunction = new DBFunction();
                dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MEAL, LOG.DETAIL_PROC_MEAL_MANUALLY, LOG.PROC_APPLY, strUID, dtpStart.Value.ToString("yyyyMMdd") + dtpEnd.Value.ToString("yyyyMMdd"));

                WaitDialog.Message(Global.strProcessing, i, nCount);
            }


            WaitDialog.Close();












            /*
            DateTime procDT = dtpStart.Value;
            while (procDT <= dtpEnd.Value) // 날짜별 처리
            {
                for (int i = 0; i < lsvData.CheckedItems.Count; i++) // 체크한 사원별 처리
                {
                    List<AuthLog> authLogs = new List<AuthLog>();
                    string strUID = lsvData.CheckedItems[i].SubItems[1].Text;
                    try
                    {
                        byte[] d_date = new byte[SIZE.DATEONLY + 10]; byte[] l_date = new byte[4];
                        byte[] d_time = new byte[SIZE.TIMEONLY + 10]; byte[] l_time = new byte[4];

                        byte[] d_tid = new byte[4]; byte[] l_tid = new byte[4];
                        byte[] d_uid = new byte[4]; byte[] l_uid = new byte[4];
                        byte[] d_name = new byte[256 + 1]; byte[] l_name = new byte[4];
                        byte[] d_unique = new byte[256 + 1]; byte[] l_unique = new byte[4];
                        byte[] d_card = new byte[40]; byte[] l_card = new byte[4];
                        byte[] d_user = new byte[4]; byte[] l_user = new byte[4];
                        byte[] d_mode = new byte[4]; byte[] l_mode = new byte[4];
                        byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
                        byte[] d_result = new byte[4]; byte[] l_result = new byte[4];
                        byte[] d_ispicture = new byte[4]; byte[] l_ispicture = new byte[4];
                        byte[] d_Etc = new byte[4]; byte[] l_Etc = new byte[4];
                        byte[] d_web = new byte[5]; byte[] l_web = new byte[4];
                        byte[] d_remark = new byte[256]; byte[] l_remark = new byte[4];
                        byte[] d_property = new byte[SIZE.LOG_PROPERTY + 1]; byte[] l_property = new byte[4];
                        byte[] d_device = new byte[4]; byte[] l_device = new byte[4];
                        byte[] d_jobCode = new byte[4]; byte[] l_jobCode = new byte[4];

                        string strQuery = string.Format("Where C_Date='{0}' and L_UID={1}", procDT.ToString("yyyyMMdd"), strUID);
                        byte retVal = SocketManager.UDBClient.dbFetchRead("tEnter", 16, strQuery,
                                "distinct tEnter.C_Date", UDBClient.DefColType.COL_CHAR, d_date, d_date.Length, l_date,
                                "tEnter.C_Time", UDBClient.DefColType.COL_CHAR, d_time, d_time.Length, l_time,
                                "tEnter.L_TID", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid,
                                "tEnter.L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid,
                                "tEnter.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                                "tEnter.C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
                                "tEnter.C_Card", UDBClient.DefColType.COL_VCHAR, d_card, d_card.Length, l_card,
                                "tEnter.L_UserType", UDBClient.DefColType.COL_LONG, d_user, d_user.Length, l_user,
                                "tEnter.L_Mode", UDBClient.DefColType.COL_LONG, d_mode, d_mode.Length, l_mode,
                                "tEnter.L_MatchingType", UDBClient.DefColType.COL_LONG, d_type, d_type.Length, l_type,
                                "tEnter.L_Result", UDBClient.DefColType.COL_LONG, d_result, d_result.Length, l_result,
                                "tEnter.C_Property", UDBClient.DefColType.COL_VCHAR, d_property, d_property.Length, l_property,
                                "tEnter.L_JobCode", UDBClient.DefColType.COL_LONG, d_jobCode, d_jobCode.Length, l_jobCode,
                                "tEnter.L_IsPicture", UDBClient.DefColType.COL_LONG, d_ispicture, d_ispicture.Length, l_ispicture,
                                "tEnter.L_Etc", UDBClient.DefColType.COL_LONG, d_Etc, d_Etc.Length, l_Etc,
                                "tEnter.L_Device", UDBClient.DefColType.COL_LONG, d_device, d_device.Length, l_device

                                );
                        while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            retVal = SocketManager.UDBClient.dbFetchGet();
                            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                AuthLog authLog = new AuthLog();
                                string strDate = Common.GetString(d_date, 0, BitConverter.ToInt32(l_date, 0));
                                authLog.Date = strDate.Replace("\0", ""); strDate = strDate.PadRight(8, '0');
                                string strTime = Common.GetString(d_time, 0, BitConverter.ToInt32(l_time, 0));
                                authLog.Time = strTime.Replace("\0", ""); strTime = strTime.PadRight(6, '0');
                                authLog.TID = BitConverter.ToInt32(d_tid, 0);
                                authLog.UID = BitConverter.ToInt32(d_uid, 0);
                                authLog.Name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                                authLog.Unique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                                authLog.Card = Common.GetString(d_card, 0, BitConverter.ToInt32(l_card, 0));
                                authLog.UserType = BitConverter.ToInt32(d_user, 0);
                                authLog.Mode = BitConverter.ToInt32(d_mode, 0);
                                authLog.MatchingType = BitConverter.ToInt32(d_type, 0);
                                authLog.Result = BitConverter.ToInt32(d_result, 0);
                                authLog.Property = Common.GetString(d_property, 0, BitConverter.ToInt32(l_property, 0));
                                authLog.JobCode = BitConverter.ToInt32(d_jobCode, 0);
                                authLog.IsPicture = BitConverter.ToInt32(d_ispicture, 0);
                                authLog.Etc = BitConverter.ToInt32(d_Etc, 0);
                                authLog.Device = BitConverter.ToInt32(d_device, 0);
                                authLogs.Add(authLog);
                            }
                            else
                            {
                            }
                        }
                        if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                        {
                            log.Error("[FR:tEnter] Fail to get Result.!!!");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(Common.ExtractExceptionMsg(ex));
                    }
                    finally
                    {
                        SocketManager.UDBClient.dbFetchEnd();
                    }

                    // 식수 tMealEnter 넣기
                    foreach (AuthLog item in authLogs)
                    {
                        //if(LogData30->TimeInfo.year == 65535) return false;
                        int nMealPay = 0;
                        string sReason;
                        int nMealCount = 1;
                        string strStatsDate = "";
                        string strUpmode;

                        if (item.Result == 0)
                            strStatsDate = GetStatsDateForMeal(item.UID, item.Etc, item.Date, item.Time);

                        string sMenu = string.Format("{0:00}", item.Mode);
                        //sprintf(sUpmode, "%d", bLogType);
                        strUpmode = "6"; //upload

                        byte[] d_uid = new byte[4]; byte[] len = new byte[4];
                        string str = string.Format("where C_Date = '{0}' and C_Time = '{1}' and L_TID = {2} and L_UID = {3}", item.Date, item.Time, item.TID, item.UID);
                        byte retVal = SocketManager.UDBClient.dbRecordRead("tMealEnter", 1, str,
                            "L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, len);

                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK) continue; // 이미 들어있음

                        switch (item.Result)
                        {
                            case 0:
                                sReason = "00";

                                byte[] d_nMenu1 = new byte[4];
                                byte[] d_nMenu2 = new byte[4];
                                byte[] d_nMenu3 = new byte[4];
                                byte[] d_nMenu4 = new byte[4];
                                //byte[] len = new byte[4];

                                str = string.Format("where L_MealType = {0} order by L_MealType ", item.Etc);
                                retVal = SocketManager.UDBClient.dbRecordRead("iMealPay", 4, str,
                                    "L_Menu1", UDBClient.DefColType.COL_LONG, d_nMenu1, d_nMenu1.Length, len,
                                    "L_Menu2", UDBClient.DefColType.COL_LONG, d_nMenu2, d_nMenu2.Length, len,
                                    "L_Menu3", UDBClient.DefColType.COL_LONG, d_nMenu3, d_nMenu3.Length, len,
                                    "L_Menu4", UDBClient.DefColType.COL_LONG, d_nMenu4, d_nMenu4.Length, len
                                    );

                                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                                {
                                    int nMenu1 = BitConverter.ToInt32(d_nMenu1, 0);
                                    int nMenu2 = BitConverter.ToInt32(d_nMenu2, 0);
                                    int nMenu3 = BitConverter.ToInt32(d_nMenu3, 0);
                                    int nMenu4 = BitConverter.ToInt32(d_nMenu4, 0);

                                    if (item.Mode == 1)
                                    {
                                        nMealPay = nMenu1 * nMealCount;
                                    }
                                    else if (item.Mode == 2)
                                    {
                                        nMealPay = nMenu2 * nMealCount;
                                    }
                                    else if (item.Mode == 4)
                                    {
                                        nMealPay = nMenu3 * nMealCount;
                                    }
                                    else if (item.Mode == 5)
                                    {
                                        nMealPay = nMenu4 * nMealCount;
                                    }
                                    else
                                    {
                                        nMealPay = nMenu1 * nMealCount;
                                    }
                                }
                                else
                                {
                                    nMealPay = 0;
                                }

                                break;

                            default:
                                sReason = string.Format("{0:00}", item.Result);

                                nMealCount = 0;
                                nMealPay = 0;

                                break;
                        }

                        retVal = SocketManager.UDBClient.dbRecordWrite("tMealEnter", 11,
                            "C_StatsDate", UDBClient.DefColType.COL_CHAR, strStatsDate, Common.GetLength(strStatsDate),
                            "C_Date", UDBClient.DefColType.COL_CHAR, item.Date, Common.GetLength(item.Date),
                            "C_Time", UDBClient.DefColType.COL_CHAR, item.Time, Common.GetLength(item.Time),
                            "L_TID", UDBClient.DefColType.COL_LONG, item.TID, 4,
                            "L_UID", UDBClient.DefColType.COL_LONG, item.UID, 4,
                            "L_MealType", UDBClient.DefColType.COL_LONG, item.Etc, 4,
                            "C_Menu", UDBClient.DefColType.COL_CHAR, sMenu, Common.GetLength(sMenu),
                            "L_MealPay", UDBClient.DefColType.COL_LONG, nMealPay, 4,
                            "C_Reason", UDBClient.DefColType.COL_CHAR, sReason, Common.GetLength(sReason),
                            "C_Upmode", UDBClient.DefColType.COL_CHAR, strUpmode, Common.GetLength(strUpmode),
                            "L_MealCount", UDBClient.DefColType.COL_LONG, nMealCount, 4
                            );

                        if (retVal == (byte)UDBClient.DefRsp.RSP_OK) continue; // OK	
                        else
                        {
                            string strMsg;
                            strMsg = string.Format("Fail to save Meal LOG[{0},{1},{2},{3}].!!!", item.Date, item.Time, item.TID, item.UID);
                            MessageBoxEx.Show(strMsg);
                            continue;
                        }

                    }


                }
            */

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private int GetMealType(int uid, string time)
        {
            //byte[] d_code = new byte[4]; byte[] l_code = new byte[4];
            //byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_mealType = new byte[4]; byte[] l_mealType = new byte[4];
            byte[] d_mealTime1 = new byte[6]; byte[] l_mealTime1 = new byte[4];
            byte[] d_mealTime2 = new byte[6]; byte[] l_mealTime2 = new byte[4];

            try
            {
                string strQuery = string.Format("WHERE a.C_Code = b.C_Code2 AND b.C_Code1 = (SELECT C_Meal FROM tEmploye WHERE L_UID = {0})", uid);
                byte retVal = SocketManager.UDBClient.dbFetchRead("iMeal a, tMealInfo b", 3, strQuery,
                    //"a.C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                    //"a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                        "a.L_MealType", UDBClient.DefColType.COL_LONG, d_mealType, d_mealType.Length, l_mealType,
                        "a.C_MealTime1", UDBClient.DefColType.COL_CHAR, d_mealTime1, d_mealTime1.Length, l_mealTime1,
                        "a.C_MealTime2", UDBClient.DefColType.COL_CHAR, d_mealTime2, d_mealTime2.Length, l_mealTime2
                        );
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        //int code = BitConverter.ToInt32(d_code, 0);
                        //string name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                        int type = BitConverter.ToInt32(d_mealType, 0);
                        string time1 = Common.GetString(d_mealTime1, 0, BitConverter.ToInt32(l_mealTime1, 0));
                        string time2 = Common.GetString(d_mealTime2, 0, BitConverter.ToInt32(l_mealTime2, 0));

                        int nHour = Convert.ToInt32(time1.Substring(1, 2));
                        int nMinute = Convert.ToInt32(time1.Substring(3, 2));
                        DateTime dt1 = new DateTime(1000, 1, 1, nHour, nMinute, 0);

                        nHour = Convert.ToInt32(time2.Substring(1, 2));
                        nMinute = Convert.ToInt32(time2.Substring(3, 2));
                        DateTime dt2;
                        if (time2[0] == '-')
                        {
                            time2 = time2.Remove(0, 1);

                            dt2 = new DateTime(1000, 1, 1, nHour, nMinute, 0);
                            dt2 = dt2.AddDays(-1);
                        }
                        else if (time2[0] == '+')
                        {
                            dt2 = new DateTime(1000, 1, 1, nHour, nMinute, 0);
                            dt2 = dt2.AddDays(1);
                        }
                        else
                            dt2 = new DateTime(1000, 1, 1, nHour, nMinute, 0);

                        nHour = Convert.ToInt32(time.Substring(0, 2));
                        nMinute = Convert.ToInt32(time.Substring(2, 2));
                        DateTime dt = new DateTime(1000, 1, 1, nHour, nMinute, 0);

                        //==============================================
                        // UNIS 야식 처리 안되는 현상 기능 추가
                        // 181022 otk
                        //==============================================
                        if(time2[0] == '+')
                        {
                            time2 = time2.Remove(0, 1);
                            int nNextHour = Convert.ToInt32(time2.Substring(0, 2));
                            int nNextMinute = Convert.ToInt32(time2.Substring(2, 2));
                            int nEntermin = (nHour * 60) + nMinute;
                            int nYasikmin = (nNextHour * 60) + nNextMinute;
                            if (0 <= nEntermin && nYasikmin > nEntermin)
                            {
                                dt = dt.AddDays(1);
                            }
                        }
                        //==============================================
                        //===========================================================
                        // 설정시간과 동일한 시간이 인증 시 식수처리 안되는 현상 수정
                        // 181022 otk
                        //===========================================================
                        if (dt1 <= dt && dt < dt2)
                        {
                            return type;
                        }
                        //===========================================================
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
            }


            return -1;
        }

        private string GetStatsDateForMeal(int pUid, int pMealType, string pMealDate, string pMealTime)
        {
            string pStatsDate = "";
            byte retVal = 0;
            string str;

            string strMealTime;
            byte[] d_mealTime1 = new byte[6]; byte[] l_mealTime1 = new byte[4];
            byte[] d_mealTime2 = new byte[6]; byte[] l_mealTime2 = new byte[4];

            str = pMealTime;
            strMealTime = string.Format("{0:d4}", str.Remove(4));

            str = string.Format("WHERE a.C_Code = b.C_Code2 AND a.L_MealType = {0} AND b.C_Code1 = (SELECT C_Meal FROM tEmploye WHERE L_UID = {1})", pMealType, pUid);
            retVal = SocketManager.UDBClient.dbRecordRead("iMeal a, tMealInfo b", 2, str
                , "a.C_MealTime1", UDBClient.DefColType.COL_CHAR, d_mealTime1, d_mealTime1.Length, l_mealTime1
                , "a.C_MealTime2", UDBClient.DefColType.COL_CHAR, d_mealTime2, d_mealTime2.Length, l_mealTime2
                );
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                string strMealTime1 = Common.GetString(d_mealTime1, 0, BitConverter.ToInt32(l_mealTime1, 0));
                string strMealTime2 = Common.GetString(d_mealTime2, 0, BitConverter.ToInt32(l_mealTime2, 0));

                pStatsDate = pMealDate;

                if (strMealTime2.Substring(0, 1) == "+")
                {
                    str = string.Format("{0:d8}{1:d6}", pMealDate, pMealTime);
                    int nYear = Convert.ToInt32(str.Substring(0, 4));
                    int nMonth = Convert.ToInt32(str.Substring(4, 2));
                    int nDay = Convert.ToInt32(str.Substring(6, 2));
                    int nHour = Convert.ToInt32(str.Substring(8, 2));
                    int nMinute = Convert.ToInt32(str.Substring(10, 2));
                    int nSecond = Convert.ToInt32(str.Substring(12, 2));

                    DateTime dtMealTime = new DateTime(nYear, nMonth, nDay, nHour, nMinute, nSecond);
                    dtMealTime = dtMealTime.AddDays(-1);

                    if (strMealTime1[0] == '0')
                    {
                        //if (strcmp(strMealTime, "0000") >= 0 && strcmp(strMealTime, strMealTime2[1]) <= 0)
                        if (Convert.ToInt32(strMealTime) >= 0 && Convert.ToInt32(strMealTime) <= strMealTime2[1])
                        {
                            pStatsDate = string.Format("{0:d4}{1:d2}{2:d2}", dtMealTime.Year, dtMealTime.Month, dtMealTime.Day);
                        }
                    }
                    else if (strMealTime1[0] == '+')
                    {
                        //if (strcmp(strMealTime, strMealTime1[1]) >= 0 && strcmp(strMealTime, strMealTime2[1]) <= 0)
                        if (Convert.ToInt32(strMealTime) >= strMealTime1[1] && Convert.ToInt32(strMealTime) <= strMealTime2[1])
                        {
                            //sprintf(pStatsDate, "%04d%02d%02d", dtMealTime.GetYear(), dtMealTime.GetMonth(), dtMealTime.GetDay());
                            pStatsDate = string.Format("{0:d4}{1:d2}{2:d2}", dtMealTime.Year, dtMealTime.Month, dtMealTime.Day);
                        }
                    }
                }
            }
            else
            {
                log.Info(string.Format("Fail to Get StatsDate For Meal.!!! Uid:{0}, MealType:{1}, MealDate:{2}, MealTime:{3}", pUid, pMealType, pMealDate, pMealTime));
            }

            return pStatsDate;
        }







    }
}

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
using Microsoft.Win32;
using System.Collections;
using unis.common.file_IO;
using System.IO;
using System.Runtime.InteropServices;

namespace unis.presentation.view.meal
{
    public partial class SearchRecordFm : BasicStyle3Fm
    {

        string[] m_listColumnMeal = { "TDS_MEAL_DATE", "TDS_DATE", "TDS_TIME", "TDS_TERMINALID", "TDS_USERID", "TDS_NAME", "TDS_UNIQUEID", "TDS_BRANCH", "TDS_DEPARTMENT", "TDC_MEAL", "TDC_TIMES", "TDC_MONEY", "TDS_RESULT" };

        public SearchRecordFm()
        {
            InitializeComponent();
            //InitControlText();
        }

        public override void InitControlText()
        {
            base.InitControlText();
            this.Size = new System.Drawing.Size((int)(Global.MainFormSize.Width * 0.9), (int)(Global.MainFormSize.Height * 0.9));
            
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_HISTORY);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_MEAL_OUTRECORD);

            lbPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PERIOD);
            lbDetail1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BASIC_CONDITION);
            lbDetail2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DETAIL_CONDITION);
            lbMealType.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MEAL);
            lbResult.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT);

            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);
            btnSaveFile.Text = MultiLanguage.GetText(MultiLanUnique.TDM_FILESAVE);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);

            lbOffice.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            lbPost.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);

            dtStart.CustomFormat = "yyyy-MM-dd HH:mm";
            dtEnd.CustomFormat = "yyyy-MM-dd HH:mm";

            DateTime sDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
            dtStart.Value = sDate;
            DateTime eDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59);
            dtEnd.Value = eDate;


            //리스트 컬럼 추가
            lsvResult.Columns.Clear();
            foreach (string item in m_listColumnMeal)
            {
                ColumnHeader columnMeal = new ColumnHeader();
                columnMeal.Text = MultiLanguage.GetText(item); // m_ResourceManager.GetString(item);                    
                columnMeal.Width = 100;
                columnMeal.TextAlign = HorizontalAlignment.Center;
                lsvResult.Columns.Add(columnMeal);
            }

            //각 콤보박스 추가
            cbDetail1.Items.Clear();
            cbDetail1.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL2));
            cbDetail1.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_DEPARTMENT));
            cbDetail1.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_GATE));
            cbDetail1.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_USER));
            cbDetail1.SelectedIndex = 0;

            cbMealType.Items.Clear();
            cbMealType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL2));
            cbMealType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_BREAKFAST));
            cbMealType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LUNCH));
            cbMealType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_DINNER));
            cbMealType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LATESNACK));
            cbMealType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_SNACK));
            cbMealType.SelectedIndex = 0;

            cbResult.Items.Clear();
            cbResult.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL2));
            cbResult.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));
            cbResult.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL));
            cbResult.SelectedIndex = 0;

            lsvResult.Items.Clear();

            ShowOfficePost(false);
        }

        public override void InitFont()
        {
            base.InitFont();

            btnSearch.Font = Font;
            btnSaveFile.Font = Font;
            btnClose.Font = Font;
        }

        private void ShowOfficePost(bool bShow)
        {
            if (bShow)
            {
                lbPost.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
                //lbPost.Show();
                txtFind.Visible = false;

                lbOffice.Show();                
                cbOffice.Show();
                cbPost.Show();

                lbDetail2.Hide();
                cbDetail2.Hide();

            }
            else
            {
                lbPost.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);                
                //lbPost.Hide();
                txtFind.Visible = true;

                lbOffice.Hide();                
                cbOffice.Hide();
                cbPost.Hide();

                lbDetail2.Show();
                cbDetail2.Show();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (dtStart.Checked && dtEnd.Checked && dtStart.Value > dtEnd.Value)
            {
                dtStart.Focus();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERR_PERIOD));
                return;
            }

            lsvResult.Items.Clear();

            byte[] d_statsdate = new byte[SIZE.DATEONLY + 1]; byte[] l_statsdate = new byte[4];
            byte[] d_date = new byte[SIZE.DATEONLY + 1]; byte[] l_date = new byte[4];
            byte[] d_time = new byte[SIZE.TIMEONLY + 1]; byte[] l_time = new byte[4];
            byte[] d_uid = new byte[4]; byte[] l_uid = new byte[4];
            byte[] d_tid = new byte[4]; byte[] l_tid = new byte[4];
            //byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_userName = new byte[SIZE.USER_NAME + 1]; byte[] l_name = new byte[4];
            //byte[] d_unique = new byte[SIZE.UNIQUEID + 1]; byte[] l_unique = new byte[4];            
            byte[] d_userUnique = new byte[SIZE.USER_UNIQUEID + 1]; byte[] l_unique = new byte[4];

            byte[] d_office = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_office = new byte[4];
            byte[] d_post = new byte[SIZE.POST_CODE + 1]; byte[] l_post = new byte[4];
            byte[] d_reason = new byte[3]; byte[] l_reason = new byte[4];
            byte[] d_mealtype = new byte[4]; byte[] l_mealtype = new byte[4];
            byte[] d_mealcount = new byte[4]; byte[] l_mealcount = new byte[4];
            byte[] d_mealpay = new byte[4]; byte[] l_mealpay = new byte[4];
            byte[] d_result = new byte[4]; byte[] l_result = new byte[4];

            int nMealCount = 0;
            int nMealAmount = 0;
            int nSuccess = 0;
            int nFailed = 0;

            string strStatsdate = "";
            string strDate = "";
            string strTime = "";

            string strReason = "";
            string str = "";
            string strQ = "";
            strQ += " where a.C_Date = b.C_Date and a.C_Time = b.C_Time ";
            strQ += " and a.L_Tid = b.L_Tid and a.L_UID = b.L_UID";

            //관리자에 따라조건 필터링
            if (SystemConfig.LogonInfo.auth.mgrScope == 1)   // 사업장
            {
                strQ += " and (a.C_Office = '" + SystemConfig.LogonInfo.cOffice + "' or a.C_Office = '****')";
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 0)  //부서
            {
                strQ += " and (a.C_Post = '" + SystemConfig.LogonInfo.cPost + "' or a.C_Post = '****')";
            }

            MakeWhere(ref strQ);

            int idx = 0;

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("tEnter a, tMealEnter b", 14, strQ,
                "B.C_StatsDate", UDBClient.DefColType.COL_CHAR, d_statsdate, d_statsdate.Length, l_statsdate,
                "a.C_Date", UDBClient.DefColType.COL_CHAR, d_date, d_date.Length, l_date,
                "a.C_Time", UDBClient.DefColType.COL_CHAR, d_time, d_time.Length, l_time,
                "a.L_Tid", UDBClient.DefColType.COL_LONG, d_tid, d_tid.Length, l_tid,
                "a.L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid,
                "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_userName, d_userName.Length, l_name,
                "a.C_Unique", UDBClient.DefColType.COL_VCHAR, d_userUnique, d_userUnique.Length, l_unique,
                "a.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, d_office.Length, l_office,
                "a.C_Post", UDBClient.DefColType.COL_VCHAR, d_post, d_post.Length, l_post,
                "b.L_MealType", UDBClient.DefColType.COL_LONG, d_mealtype, d_mealtype.Length, l_mealtype,
                "b.L_MealCount", UDBClient.DefColType.COL_LONG, d_mealcount, d_mealcount.Length, l_mealcount,
                "b.L_MealPay", UDBClient.DefColType.COL_LONG, d_mealpay, d_mealpay.Length, l_mealpay,
                "a.L_Result", UDBClient.DefColType.COL_LONG, d_result, d_result.Length, l_result,
                "b.C_Reason", UDBClient.DefColType.COL_CHAR, d_reason, d_reason.Length, l_reason);

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();

                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        string strName = Common.GetString(d_userName, 0, BitConverter.ToInt32(l_name, 0));
                        string strUnique = Common.GetString(d_userUnique, 0, BitConverter.ToInt32(l_unique, 0));

                        if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                        {
                            // 이름
                            byte[] tmpArr = new byte[65];
                            unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strName);
                            strName = Common.GetString(tmpArr);
                            strName = strName.Replace("\0", "");
                            // 사원번호
                            Array.Clear(tmpArr, 0, tmpArr.Length);
                            unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strUnique);
                            strUnique = Common.GetString(tmpArr);
                            strUnique = strUnique.Replace("\0", "");
                        }

                        strStatsdate = Common.GetString(d_statsdate, 0, BitConverter.ToInt32(l_statsdate, 0));

                        //=========================================================================================
                        // Convert 후 C_StatsDate 값이 없는 이전 식수 데이터들은 식수 조회 시 프로그램 죽는 현상
                        // 인증한 날짜로 리스트에 출력 되도록 기능추가
                        // 181016 otk
                        //=========================================================================================
                        if (strStatsdate.CompareTo("") != 0)
                            str = string.Format("{0}-{1}-{2}", strStatsdate.Substring(0, 4), strStatsdate.Substring(4, 2), strStatsdate.Substring(6, 2));
                        else
                            str = Common.GetString(d_date, 0, BitConverter.ToInt32(l_statsdate, 0));
                        //=========================================================================================

                        ListViewItem lvi = new ListViewItem(str);

                        strDate = Common.GetString(d_date, 0, BitConverter.ToInt32(l_statsdate, 0));
                        strTime = Common.GetString(d_time, 0, BitConverter.ToInt32(l_time, 0));

                        str = string.Format("{0}-{1}-{2}",
                            strDate.Substring(0, 4), strDate.Substring(4, 2), strDate.Substring(6, 2));
                        lvi.SubItems.Add(str);

                        str = string.Format("{0}:{1}:{2}",                           
                           strTime.Substring(0, 2), strTime.Substring(2, 2), strTime.Substring(4, 2));
                        lvi.SubItems.Add(str);

                        str = Val2Str(Convert.ToInt32(BitConverter.ToInt32(d_tid, 0)), SystemConfig.ServerConfig.tidCipher);
                        lvi.SubItems.Add(str);

                        if (Convert.ToInt32(BitConverter.ToInt32(d_uid, 0)) > 0)
                        {
                            str = Val2Str(Convert.ToInt32(BitConverter.ToInt32(d_uid, 0)), SystemConfig.ServerConfig.uidCipher);
                        }
                        else
                        {
                            str = "";
                        }

                        lvi.SubItems.Add(str);
                        lvi.SubItems.Add(strName);
                        lvi.SubItems.Add(strUnique);
                        lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0)))));
                        lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(Common.GetString(d_post, 0, BitConverter.ToInt32(l_post, 0)))));

                        switch (Convert.ToInt32(BitConverter.ToInt32(d_mealtype, 0)))
                        {
                            case 0:
                                str = string.Format("{0}", MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_BREAKFAST));
                                break;
                            case 1:
                                str = string.Format("{0}", MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LUNCH));
                                break;
                            case 2:
                                str = string.Format("{0}", MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_DINNER));
                                break;
                            case 3:
                                str = string.Format("{0}", MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LATESNACK));
                                break;
                            case 4:
                                str = string.Format("{0}", MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_SNACK));
                                break;
                            default:
                                str = "";
                                break;
                        }

                        lvi.SubItems.Add(str);
                        str = string.Format("{0}", Convert.ToInt32(BitConverter.ToInt32(d_mealcount, 0)));
                        lvi.SubItems.Add(str);
                        str = string.Format("{0}", Convert.ToInt32(BitConverter.ToInt32(d_mealpay, 0)));
                        lvi.SubItems.Add(str);


                        if (Convert.ToInt32(BitConverter.ToInt32(d_result, 0)) == 0)
                        {
                            str = string.Format("{0}", MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS));
                            nMealCount += Convert.ToInt32(BitConverter.ToInt32(d_mealcount, 0));
                            nMealAmount += Convert.ToInt32(BitConverter.ToInt32(d_mealpay, 0));
                            nSuccess++;
                        }
                        else
                        {
                            strReason = Common.GetString(d_reason, 0, BitConverter.ToInt32(l_reason, 0));
                            if (strReason.Equals("01") == true)
                            {
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_INVALID_USER);
                            }
                            else if (strReason.Equals("02") == true)
                            {
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_MATCHING_FAILED);
                            }
                            else if (strReason.Equals("03") == true)
                            {
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_NO_PERMISSION);
                            }
                            else if (strReason.Equals("04") == true)
                            {
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_CAPTURE_FAILED);
                            }
                            else if (strReason.Equals("05") == true)
                            {
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_DUPLICATE);
                            }
                            else if (strReason.Equals("06") == true)
                            {
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_BAD_PASSBACK);
                            }
                            else if (strReason.Equals("09") == true)
                            {
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_FACE_DETECTION);
                            }
                            else if (strReason.Equals("10") == true)
                            {
                                str = MultiLanguage.GetText(MultiLanUnique.TDC_BLACKLIST_ATTEMPT);
                            }
                            else if (strReason.Equals("11") == true)
                            {
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEALPAY);
                            }
                            else if (strReason.Equals("12") == true)
                            {
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEALTIME);
                            }
                            else if (strReason.Equals("13") == true)
                            {
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOT_EXISTS_MEALCODE);
                            }
                            else if (strReason.Equals("14") == true)
                            {
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PERIOD);
                            }
                            else if (strReason.Equals("15") == true)
                            {
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_MEAL_LIMIT);
                            }
                            else if (strReason.Equals("16") == true)
                            {
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_DAY_LIMIT);
                            }
                            else if (strReason.Equals("17") == true)
                            {
                                str = MultiLanguage.GetText(MultiLanUnique.TDS_FAIL);
                            }

                            nFailed++;
                        }
                        lvi.SubItems.Add(str);

                        lsvResult.Items.Add(lvi);

                        idx++;
                    }
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            txtResult.Text = string.Format("{0}({1})    {2}({3})    {4}({5})    {6}({7})    {8}({9})",
                MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_FOUND_COUNT), idx,
                MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS), nSuccess,
                MultiLanguage.GetText(MultiLanUnique.TDS_FAIL), nFailed,
                MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_COUNT), nMealCount,
                MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_AMOUNT), nMealAmount);

        }

        private string Val2Str(int val, int cipher)
        {
            string str = string.Format("{0}", val);
            str = str.PadLeft(cipher, '0');
            return str;
        }

        private void MakeWhere(ref string strWhere)
        {
            if (dtStart.Checked)
            {
                strWhere += string.Format(" and (a.C_Date > '{0:0000}{1:00}{2:00}' or (a.C_Date = '{3:0000}{4:00}{5:00}' and a.C_Time >= '{6:00}{7:00}00') )",
                    dtStart.Value.Year, dtStart.Value.Month, dtStart.Value.Day,
                    dtStart.Value.Year, dtStart.Value.Month, dtStart.Value.Day,
                    dtStart.Value.Hour, dtStart.Value.Minute);
            }

            if (dtEnd.Checked)
            {
                strWhere += string.Format(" and (a.C_Date < '{0:0000}{1:00}{2:00}' or (a.C_Date = '{3:0000}{4:00}{5:00}' and a.C_Time <= '{6:00}{7:00}59') )",
                    dtEnd.Value.Year, dtEnd.Value.Month, dtEnd.Value.Day,
                    dtEnd.Value.Year, dtEnd.Value.Month, dtEnd.Value.Day,
                    dtEnd.Value.Hour, dtEnd.Value.Minute);
            }

            if (cbDetail1.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_DEPARTMENT)) == true)
            {
                if (!string.IsNullOrEmpty(cbOffice.Text))
                {
                    strWhere += string.Format(" and a.C_Office = '{0}'", cbOffice.Text.Substring(0, GetCodeSize(cbOffice.Text)));
                }

                if (!string.IsNullOrEmpty(cbPost.Text))
                {
                    strWhere += string.Format(" and a.C_Post = '{0}'", cbPost.Text.Substring(0, GetCodeSize(cbPost.Text)));
                }
            }
            else if (cbDetail1.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_GATE)) == true)
            {
                if (!string.IsNullOrEmpty(cbDetail2.Text))
                {
                    int nId = Convert.ToInt32(cbDetail2.Text.Substring(0, SystemConfig.ServerConfig.tidCipher));
                    strWhere += string.Format(" and a.L_Tid = {0}", nId);
                }
            }
            else if (cbDetail1.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_USER)) == true)
            {
                if (!string.IsNullOrEmpty(cbDetail2.Text))
                {
                    int nId = Convert.ToInt32(cbDetail2.Text.Substring(0, SystemConfig.ServerConfig.uidCipher));
                    strWhere += string.Format(" and a.L_UID = {0}", nId);
                }
            }

            if (!string.IsNullOrEmpty(cbMealType.Text))
            {
                if (cbMealType.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_BREAKFAST)) == true)
                {
                    strWhere += " and b.L_MealType = 0";
                }
                else if (cbMealType.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LUNCH)) == true)
                {
                    strWhere += " and b.L_MealType = 1";
                }
                else if (cbMealType.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_DINNER)) == true)
                {
                    strWhere += " and b.L_MealType = 2";
                }
                else if (cbMealType.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LATESNACK)) == true)
                {
                    strWhere += " and b.L_MealType = 3";
                }
                else if (cbMealType.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_SNACK)) == true)
                {
                    strWhere += " and b.L_MealType = 4";
                }
            }

            if (!string.IsNullOrEmpty(cbResult.Text))
            {
                if (cbResult.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_SUCCESS)) == true)
                {
                    strWhere += " and a.L_Result = 0";
                }
                else if (cbResult.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL)) == true)
                {
                    strWhere += " and a.L_Result <> 0";
                }
            }

            strWhere += " Order by a.C_Date, a.C_Time";
        }

        private int GetCodeSize(string strCodeName)
        {
            int nCodeLen = strCodeName.IndexOf(" : ");
            return nCodeLen;
        }

        private void cbDetail1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbDetail1.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_DEPARTMENT)) == true)
            {
                cbDetail2.Enabled = false;
                ShowOfficePost(true);                
            }
            else if (cbDetail1.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_GATE)) == true)
            {                             
                cbDetail2.Enabled = true;
                ShowOfficePost(false);                
            }
            else if (cbDetail1.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_USER)) == true)
            {
                cbDetail2.Enabled = true;
                ShowOfficePost(false);                
            }
            else
            {             
                cbDetail2.Enabled = false;
                ShowOfficePost(false);                
            }

            ChangeKeyItemByTarget();
        }

        private void ChangeKeyItemByTarget()
        {
            string str = "";
            int nCipher = 0;
            string strTable = "";

            cbDetail2.Items.Clear();
            cbOffice.Items.Clear();
            cbPost.Items.Clear();

            if (cbDetail1.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_DEPARTMENT)) == true)
            {
                // 사업장
                CodeName[] cnArr = SystemConfig.BranchInfo.GetCodeNames().ToArray();
                for (int i = 0; i < cnArr.Length; i++)
                {
                    if(SystemConfig.LogonInfo.auth.mgrScope == 1) 
                    {
                        if(SystemConfig.LogonInfo.cOffice.Equals(cnArr[i].Code) == false)
                        {
                            continue;
                        }
                    }
                    cbOffice.Items.Add(Common.GetCodeNameString(cnArr[i]));
                }
                cbOffice.SelectedIndex = 0;
                // 부서
                cnArr = SystemConfig.DepartmentInfo.GetCodeNames().ToArray();
                for (int i = 0; i < cnArr.Length; i++)
                {
                    if (SystemConfig.LogonInfo.auth.mgrScope == 0 )
                    {
                        if (SystemConfig.LogonInfo.cPost.Equals(cnArr[i].Code) == false)
                        {
                            continue;
                        }
                    }
                    cbPost.Items.Add(Common.GetCodeNameString(cnArr[i]));
                }
                cbPost.SelectedIndex = 0;
            }
            else if (cbDetail1.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL2)) == false)
            {
                if (cbDetail1.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_GATE)) == true)
                {
                    str = "where L_FnMeal = 1";
                    
                    if(SystemConfig.LogonInfo.auth.mgrScope <= 1) 
                    {
                        str += " and C_Office = '" + SystemConfig.LogonInfo.cOffice + "'"; 
                    }

                    str += "Order by L_ID";

                    nCipher = SystemConfig.ServerConfig.tidCipher;
                    strTable = "tTerminal";

                    string strItem = "";
                    byte[] d_id = new byte[4];
                    byte[] l_id = new byte[4];

                    byte[] d_name = new byte[SIZE.NAME + 1];                    
                    byte[] l_name = new byte[4];

                    try
                    {
                        byte retVal = SocketManager.UDBClient.dbFetchRead(strTable, 2, str,
                        "L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                        "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name);

                        while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            retVal = SocketManager.UDBClient.dbFetchGet();
                            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                strItem = string.Format("{0}", Convert.ToInt32(BitConverter.ToInt32(d_id, 0)));
                                strItem = strItem.PadLeft(nCipher, '0');
                                strItem += " ";
                                strItem += Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));

                                cbDetail2.Items.Add(strItem);
                            }
                        }
                        if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                        {
                            MessageBoxEx.Show("[FR:" + strTable + "] Fail to get " + strTable[1] + " List.!!!");
                        }

                        if(cbDetail2.Items.Count > 0)
                            cbDetail2.SelectedIndex = 0;
                    }
                    finally
                    { SocketManager.UDBClient.dbFetchEnd(); }
                }
                else if (cbDetail1.Text.Equals(MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_USER)) == true)
                {
                    str = "where 1=1 and a.L_ID = b.L_UID ";
                    if (SystemConfig.LogonInfo.auth.mgrScope <= 1)
                    {
                        str += " and b.C_Office = '" + SystemConfig.LogonInfo.cOffice + "'";
                    }
                    str += " Order by a.L_ID";

                    nCipher = SystemConfig.ServerConfig.uidCipher;
                    strTable = "tUser a, tEmploye b";

                    string strItem = "";
                    byte[] d_id = new byte[4];
                    byte[] l_id = new byte[4];

                    //byte[] d_name = new byte[SIZE.NAME + 1];
                    byte[] d_name = new byte[SIZE.CRYPTO_64 + 1];
                    byte[] l_name = new byte[4];

                    try
                    {
                        byte retVal = SocketManager.UDBClient.dbFetchRead(strTable, 2, str,
                        "a.L_ID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id,
                        "a.C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name);

                        while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            retVal = SocketManager.UDBClient.dbFetchGet();
                            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                            {
                                string strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                                if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                                {
                                    // 이름
                                    byte[] tmpArr = new byte[65];
                                    unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strName);
                                    strName = Common.GetString(tmpArr);                                   
                                }

                                strItem = string.Format("{0}", Convert.ToInt32(BitConverter.ToInt32(d_id, 0)));
                                strItem = strItem.PadLeft(nCipher, '0');
                                strItem += " ";
                                strItem += strName;

                                cbDetail2.Items.Add(strItem);
                            }
                        }
                        if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                        {
                            MessageBoxEx.Show("[FR:" + strTable + "] Fail to get " + strTable[1] + " List.!!!");
                        }

                        if(cbDetail2.Items.Count > 0)
                            cbDetail2.SelectedIndex = 0;
                    }
                    finally
                    { SocketManager.UDBClient.dbFetchEnd(); }
                    
                }

                
            }
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text Files (*.csv) |*.csv";
            sfd.FileName = string.Format("OUTPUT_MEAL_RESULT_{0}.csv", DateTime.Now.ToString("yyyyMMdd-HHmmss"));
            if (sfd.ShowDialog(this) == DialogResult.Cancel) return;

            if (sfd.FileName.EndsWith("csv") == false) MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_FORMAT));

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            //string strData = "";
            //for (int i = 0; i < lsvResult.Items.Count; i++)
            //{
            //    for (int j = 0; j < lsvResult.Columns.Count; j++)
            //    {
            //        strData += lsvResult.Items[i].SubItems[j].Text + ",";
            //    }
            //    strData += "\r";

            //    WaitDialog.Message( string.Format("{0}/{1}", i, lsvResult.Items.Count);
            //}
            //FileManager fileMgr = new FileManager();
            //fileMgr.Write(sfd.FileName, strData, FileMode.CreateNew);

            lsvResult.SaveTextFile(sfd.FileName);

            WaitDialog.Close();
        }

        private void txtFind_TextChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < cbDetail2.Items.Count; i++)
            {
                if (cbDetail2.Items[i].ToString().Contains(txtFind.Text))                
                {
                    cbDetail2.SelectedIndex = i;
                    return;
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SearchRecordFm_Move(object sender, EventArgs e)
        {
            Global.ParentDlgPoint = PointToScreen(this.Location);
        }

        private void SearchRecordFm_Resize(object sender, EventArgs e)
        {
            Global.ParentDlgSize = this.Size;
        }

       
    }
}

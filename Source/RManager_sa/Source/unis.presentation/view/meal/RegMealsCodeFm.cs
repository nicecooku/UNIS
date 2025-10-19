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
    public partial class RegMealsCodeFm : BasicStyle3Fm
    {
        public delegate void UpdateDelegate(JOB info, int id);
        public event UpdateDelegate onUpdate;

        public RegMealsCodeFm()
        {
            InitializeComponent();

            RefreshData();
        }

        public void ShowButton()
        {
            btnDelete.Visible = true;
            btnClose.Visible = true;
            btnApply.Visible = true;
        }

        public int GetItemsCount { get { return cbbCode.Items.Count; } }


        #region IBasicStyle 멤버

        public override void InitControlText()
        {
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_REG_MEAL_CODE2);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_MEAL_CODE2);

            //GetDlgItem(IDC_ST_LIMIT)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDS_SET_MEALLIMIT));
            lblCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            lblDayLimit.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_DAY_LIMIT);
            lblMonthLimit.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_MONTH_LIMIT);
            chkPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PERIOD);

            btnApply.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDC_SET);
            btnDelete.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDS_DELETE);
            btnClose.ButtonText = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);
            //btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_meal.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MEAL);
            col_mealLimit.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_MEAL_LIMIT);
            col_time.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_MEAL_TIME);
        }

        public override void InitFont()
        {
            base.InitFont();

            btnApply.Font = Font;
            btnDelete.Font = Font;
            btnClose.Font = Font;
        }

        #endregion


        public void RefreshData()
        {
            cbbCode.Items.Clear();
            byte[] d_code = new byte[5]; byte[] l_code = new byte[4];

            string sWhere;
            sWhere = " WHERE C_Code <> '****' ORDER BY C_Code";
            byte retVal;
            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead("tMealType", 1, sWhere,
                "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code
                );
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        cbbCode.Items.Add(Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0)));
                    }
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }


            d_code = new byte[5]; l_code = new byte[4];
            byte[] d_name = new byte[31]; byte[] l_name = new byte[4];
            byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
            byte[] d_limit = new byte[4]; byte[] l_limit = new byte[4];
            byte[] d_time1 = new byte[6]; byte[] l_time1 = new byte[4];
            byte[] d_time2 = new byte[6]; byte[] l_time2 = new byte[4];

            DateTime tm = DateTime.Now;


            lsvMeal.Items.Clear();

            sWhere = " ORDER BY C_Code ";

            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead("iMeal", 6, sWhere,
                                     "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                                     "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                                     "L_MealType", UDBClient.DefColType.COL_LONG, d_type, 4, l_type,
                                     "L_MealLimit", UDBClient.DefColType.COL_LONG, d_limit, 4, l_limit,
                                     "C_MealTime1", UDBClient.DefColType.COL_CHAR, d_time1, d_time1.Length, l_time1,
                                     "C_MealTime2", UDBClient.DefColType.COL_CHAR, d_time2, d_time2.Length, l_time2);

                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    lsvMeal.Items.Clear();
                    while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        string code = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                        string name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                        int type = BitConverter.ToInt32(d_type, 0);
                        int limit = BitConverter.ToInt32(d_limit, 0);

                        string strF1 = "", strF2 = "", time1 = "", time2 = "";
                        string strMealtime1 = Common.GetString(d_time1, 0, BitConverter.ToInt32(l_time1, 0));
                        string strMealtime2 = Common.GetString(d_time2, 0, BitConverter.ToInt32(l_time2, 0));

                        strF1 = strMealtime1.Substring(0, 1);
                        strF2 = strMealtime2.Substring(0, 1);
                        if (strF1.CompareTo("0") == 0)
                            time1 = strMealtime1.Substring(1);
                        else
                            time1 = Common.GetString(d_time1, 0, BitConverter.ToInt32(l_time1, 0));

                        if (strF2.CompareTo("0") == 0)
                            time2 = strMealtime2.Substring(1);
                        else
                            time2 = Common.GetString(d_time2, 0, BitConverter.ToInt32(l_time2, 0));

                        ListViewItem lvi = new ListViewItem();
                        lvi.SubItems.Add(code);
                        lvi.SubItems.Add(name);
                        switch (type)
                        {
                            case 0:
                                lvi.SubItems.Add(string.Format("{0}", MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_BREAKFAST)));
                                break;
                            case 1:
                                lvi.SubItems.Add(string.Format("{0}", MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LUNCH)));
                                break;
                            case 2:
                                lvi.SubItems.Add(string.Format("{0}", MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_DINNER)));
                                break;
                            case 3:
                                lvi.SubItems.Add(string.Format("{0}", MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LATESNACK)));
                                break;
                            case 4:
                                lvi.SubItems.Add(string.Format("{0}", MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_SNACK)));
                                break;
                        }

                        lvi.SubItems.Add(limit.ToString());
                        lvi.SubItems.Add(string.Format("{0}~{1}", time1, time2));
                        lsvMeal.Items.Add(lvi);



                        //sDiv1 = "", sDiv2 = "";
                        //if (szMealTime1[0] == '+') sDiv1 = "+";
                        //if (szMealTime2[0] == '+') sDiv2 = "+";
                        //str.Format("%s%c%c:%c%c ~ %s%c%c:%c%c", 
                        //    sDiv1,szMealTime1[1],szMealTime1[2],szMealTime1[3],szMealTime1[4],
                        //    sDiv2,szMealTime2[1],szMealTime2[2],szMealTime2[3],szMealTime2[4]);
                        //m_lstList.SetItemText(i, 5, str);


                    }
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            txtDayLimit.Text = "0";
            txtMonthLimit.Text = "0";
            txtName.Text = "";

            dtpStart.Value = tm;
            dtpEnd.Value = tm;

            dtpStart.Enabled = false;
            dtpEnd.Enabled = false;
            chkPeriod.Checked = false;
        }

        private void chkPeriod_CheckedChanged(object sender, EventArgs e)
        {
            dtpStart.Enabled = chkPeriod.Checked;
            dtpEnd.Enabled = chkPeriod.Checked;
        }

        private void cbbCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbCode.Text == "") return;

            string sWhere;
            //string str;
            //DateTime tm;
            byte[] szCode = new byte[SIZE.CODE4 + 1];
            byte[] szCode2 = new byte[SIZE.CODE4 + 1];
            byte[] szName = new byte[SIZE.NAME + 1];
            byte[] szPeriod = new byte[20];
            byte[] nDayLimit = new byte[4];
            byte[] nMonthLimit = new byte[4];
            byte[] l_szName = new byte[4];
            byte[] l_szCode = new byte[4];
            byte[] l_szPeriod = new byte[4];
            byte[] len = new byte[4];

            byte retVal = (byte)UDBClient.DefRsp.RSP_ERROR;
            int i = 0;
            //int nYear = 0, nMonth = 0, nDay = 0;

            for (i = 0; i < lsvMeal.Items.Count; i++)
            {
                lsvMeal.Items[i].Checked = false;
            }

            sWhere = string.Format(" WHERE C_Code = '{0}' ", cbbCode.Text);

            retVal = SocketManager.UDBClient.dbRecordRead("tMealType", 4, sWhere,
                "C_NAME", UDBClient.DefColType.COL_CHAR, szName, szName.Length, l_szName,
                "L_DayLimit", UDBClient.DefColType.COL_LONG, nDayLimit, 4, len,
                "L_MonthLimit", UDBClient.DefColType.COL_LONG, nMonthLimit, 4, len,
                "C_Period", UDBClient.DefColType.COL_CHAR, szPeriod, szPeriod.Length, l_szPeriod);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                txtName.Text = Common.GetString(szName, 0, BitConverter.ToInt32(l_szName, 0));
                //m_sCode = szCode;
                txtDayLimit.Text = BitConverter.ToInt32(nDayLimit, 0).ToString();
                txtMonthLimit.Text = BitConverter.ToInt32(nMonthLimit, 0).ToString();

                string strPeriod = Common.GetString(szPeriod, 0, BitConverter.ToInt32(l_szPeriod, 0));
                if (strPeriod.Length == 19)
                {
                    if (strPeriod[0] == 'Y')
                    {
                        chkPeriod.Checked = true;
                        dtpStart.Enabled = true;
                        dtpEnd.Enabled = true;
                    }
                    else
                    {
                        chkPeriod.Checked = false;
                        dtpStart.Enabled = false;
                        dtpEnd.Enabled = false;
                    }
                    string[] strDateArr = strPeriod.Split('/');
                    dtpStart.Value = new DateTime(Convert.ToInt32(strDateArr[1].Remove(4)), Convert.ToInt32(strDateArr[1].Remove(0, 4).Remove(2)), Convert.ToInt32(strDateArr[1].Remove(0, 6)));
                    dtpEnd.Value = new DateTime(Convert.ToInt32(strDateArr[2].Remove(4)), Convert.ToInt32(strDateArr[2].Remove(0, 4).Remove(2)), Convert.ToInt32(strDateArr[2].Remove(0, 6)));
                }

                sWhere = string.Format(" WHERE C_Code1 = '{0}' ORDER BY C_Code2 ", cbbCode.Text);
                try
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("tMealInfo", 1, sWhere,
                        "C_Code2", UDBClient.DefColType.COL_CHAR, szCode2, szCode2.Length, l_szCode);

                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            string strCode = Common.GetString(szCode2, 0, BitConverter.ToInt32(l_szCode, 0));
                            for (i = 0; i < lsvMeal.Items.Count; i++)
                            {
                                if (strCode.CompareTo(lsvMeal.Items[i].SubItems[1].Text) == 0)
                                {
                                    lsvMeal.Items[i].Checked = true;
                                    break;
                                }
                            }
                        }
                    }
                }
                finally
                { SocketManager.UDBClient.dbFetchEnd(); }

            }

        }

        public void Apply()
        {
            string sWhere;
            string sQry;
            byte[] szCode = new byte[SIZE.CODE4 + 1];
            byte[] szCode2 = new byte[SIZE.CODE4 + 1];
            string szPeriod;

            byte[] l_szCode = new byte[4];
            int i = 0;
            int nJob = 0;
            bool IsSuccess = false;

            byte retVal = (byte)UDBClient.DefRsp.RSP_ERROR;


            if (!CheckValidInput()) return;

            if (cbbCode.Text == "") return;

            szPeriod = string.Format("{0}/{1}/{2}", chkPeriod.Checked ? 'Y' : 'N', dtpStart.Value.ToString("yyyyMMdd"), dtpEnd.Value.ToString("yyyyMMdd"));


            sWhere = string.Format(" WHERE C_Code = '{0}' ", cbbCode.Text);

            retVal = SocketManager.UDBClient.dbRecordRead("tMealType", 1, sWhere,
                "C_Code", UDBClient.DefColType.COL_CHAR, szCode, szCode.Length, l_szCode);

            SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);

            string strCode = Common.GetString(szCode, 0, BitConverter.ToInt32(l_szCode, 0));
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                sQry = string.Format("UPDATE tMealType SET C_Name = '{0}', L_DayLimit = {1}, L_MonthLimit= {2}, C_Period = '{3}' WHERE C_Code = '{4}' ",
                    txtName.Text, txtDayLimit.Text, txtMonthLimit.Text, szPeriod, strCode);
                nJob = 2;
            }
            else
            {
                sQry = string.Format("INSERT INTO tMealType (C_Code, C_Name, L_DayLimit, l_MonthLimit, C_Period) VALUES ('{0}', '{1}', {2}, {3}, '{4}') ",
                    cbbCode.Text, txtName.Text, txtDayLimit.Text, txtMonthLimit.Text, szPeriod);
                nJob = 1;
            }

            retVal = SocketManager.UDBClient.dbExecuteQuery(sQry);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                sQry = string.Format("DELETE FROM tMealInfo WHERE C_Code1 = '{0}' ", strCode);
                retVal = SocketManager.UDBClient.dbExecuteQuery(sQry);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    IsSuccess = true;
                    for (i = 0; i < lsvMeal.Items.Count; i++)
                    {
                        if (lsvMeal.Items[i].Checked)
                        {
                            sQry = string.Format(" INSERT INTO tMealInfo (C_Code1, C_Code2) VALUES ('{0}', '{1}')",
                                cbbCode.Text, lsvMeal.Items[i].SubItems[1].Text);
                            retVal = SocketManager.UDBClient.dbExecuteQuery(sQry);
                            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                            {
                                IsSuccess = false;
                                break;
                            }
                        }
                    }
                }
                else
                {
                    IsSuccess = false;
                }
            }

            if (IsSuccess)
            {
                SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_COMMIT);
                SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                MealType mt = new MealType();
                mt.Code = cbbCode.Text;
                mt.Name = txtName.Text;
                mt.DayLimit = string.IsNullOrEmpty(txtDayLimit.Text) ? 0 : Convert.ToInt32(txtDayLimit.Text);
                mt.MonthLimit = string.IsNullOrEmpty(txtMonthLimit.Text) ? 0 : Convert.ToInt32(txtMonthLimit.Text);
                mt.Period = szPeriod;

                SocketFunction sockFunction = new SocketFunction();
                DBFunction dbFunction = new DBFunction();                
                switch (nJob)
                {
                    case 1:
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_REGIST), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        SystemConfig.MealTypeInfo.Add(mt);
                        sockFunction.BroadcastClientModify(JOB.CLASS_MEAL, JOB.PROC_INSERT, cbbCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                        dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MEAL, LOG.DETAIL_MEAL_CODE2, LOG.PROC_INSERT, cbbCode.Text);
                        break;
                    case 2:
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_MODIFY), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        SystemConfig.MealTypeInfo.Update(mt);
                        sockFunction.BroadcastClientModify(JOB.CLASS_MEAL, JOB.PROC_MODIFY, cbbCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                        dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MEAL, LOG.DETAIL_MEAL_CODE2, LOG.PROC_MODIFY, cbbCode.Text);
                        break;
                    default:
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_SETTING), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;
                }
            }
            else
            {
                SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_ROLLBACK);
                SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_SETTING));
            }
            
            RefreshData();
            //OnSelchangeCbCode();
            cbbCode_SelectedIndexChanged(this, new EventArgs());

            //((CViewMeal*)theApp.pChildView[VIEW_MEAL])->GetMealCode();

        }

        public void Delete()
        {
            string sQry;
            byte retVal = (byte)UDBClient.DefRsp.RSP_ERROR;
            bool IsSuccess = false;

            if (string.IsNullOrEmpty(cbbCode.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                return;
            }

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE), "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);

            sQry = string.Format(" DELETE FROM tMealType WHERE C_Code = '{0}'", cbbCode.Text);
            retVal = SocketManager.UDBClient.dbExecuteQuery(sQry);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                sQry = string.Format(" DELETE FROM tMealInfo WHERE C_Code1 = '{0}' ", cbbCode.Text);
                retVal = SocketManager.UDBClient.dbExecuteQuery(sQry);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    IsSuccess = true;
                }
            }


            List<int> usrList = new List<int>();
            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
            string wq = string.Format("where C_Meal = '{0}'", cbbCode.Text);

            retVal = SocketManager.UDBClient.dbFetchRead("tEmploye", 1, wq,
               "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id
               );
            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = SocketManager.UDBClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    int nUid = BitConverter.ToInt32(d_id, 0);
                    //
                    usrList.Add(nUid);

                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    IsSuccess = false;
                }
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                IsSuccess = false;
            }
            SocketManager.UDBClient.dbFetchEnd();

            // 사원정보에서 근태코드 변경
            //SocketManager.UDBClient.dbExecuteQuery(string.Format("Update tEmploye Set C_Work = '{0}'  Where C_Work = '{1}'", Global.NONE_DEFINED, txtCode.Text));
            string defcode;
            defcode = Global.NONE_DEFINED;
            int codeLen = defcode.Length;
            string strQ;
            strQ = string.Format("where C_Meal = '{0}'", cbbCode.Text);
            retVal = SocketManager.UDBClient.dbRecordUpdate("tEmploye", 1, strQ,
                            "C_Meal", UDBClient.DefColType.COL_CHAR, defcode, codeLen);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                //log.Error("[U:tEmploye] Fail to Delete Work Type Code");
                IsSuccess = false;
            }



            if (IsSuccess)
            {
                SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_COMMIT);
                SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE));

                SocketFunction sockFunction = new SocketFunction();
                // 사용자 동기화                                                
                foreach (int uid in usrList)
                {
                    SystemConfig.EmployeeInfo.Update(uid, 6, Global.NONE_DEFINED);
                    sockFunction.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, uid, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                    if (onUpdate != null)
                        onUpdate(JOB.PROC_MODIFY, uid);

                    System.Threading.Thread.Sleep(50); 
                }

                SystemConfig.MealTypeInfo.Remove(cbbCode.Text);
                sockFunction.BroadcastClientModify(JOB.CLASS_MEAL, JOB.PROC_DELETE, cbbCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                DBFunction dbFunction = new DBFunction();
                dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MEAL, LOG.DETAIL_MEAL_CODE2, LOG.PROC_DELETE, cbbCode.Text);
            }
            else
            {
                SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_ROLLBACK);
                SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_REMOVE));
            }
            
            RefreshData();
            //OnSelchangeCbCode();
            cbbCode_SelectedIndexChanged(this, new EventArgs());

            //((CViewMeal*)theApp.pChildView[VIEW_MEAL])->GetMealCode();

        }

        public void Init()
        {
            RefreshData();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            Apply();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Delete();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lsvMeal_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private bool CheckValidInput()
        {
            if (!Common.IsRightCode(cbbCode.Text, 4))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                return false;
            }
            if(string.IsNullOrEmpty(txtName.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NAME));
                txtName.Focus();
                return false;
            }
            if (dtpStart.Value > dtpEnd.Value)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERR_PERIOD));
                return false;
            }
            return true;
        }



    }
}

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

namespace unis.presentation.view.meal.wizard
{
    public partial class ucMealsCode : UserControl, IBasicStyle
    {
        public ListView.ListViewItemCollection m_listviewItem;
        public List<MealTypeInfo> m_mealTypeList;



        public ucMealsCode()
        {
            InitializeComponent();

            InitControlText();

            m_mealTypeList = new List<MealTypeInfo>();
        }

        public int GetItemsCount { get { return cbbCode.Items.Count; } }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            //GetDlgItem(IDC_ST_LIMIT)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDS_SET_MEALLIMIT));
            lblCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            lblDayLimit.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_DAY_LIMIT);
            lblMonthLimit.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_MONTH_LIMIT);
            chkPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PERIOD);

            btnAdd.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnModify.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            //btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_meal.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MEAL);
            col_mealLimit.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_MEAL_LIMIT);
            col_time.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_MEAL_TIME);
        }

        public void InitFont(Font font)
        {
            btnAdd.Font = font;
            btnModify.Font = font;
            btnDelete.Font = font;
        }

        public void InitData()
        {
            throw new NotImplementedException();
        }

        public void Destroy()
        {
            throw new NotImplementedException();
        }

        #endregion


        public void RefreshData(bool isInit)
        {
            cbbCode.Items.Clear();
            lsvMeal.Items.Clear();
            m_mealTypeList.Clear();

            txtDayLimit.Text = "0";
            txtMonthLimit.Text = "0";
            txtName.Text = "";

            dtpStart.Value = DateTime.Now;
            dtpEnd.Value = DateTime.Now;

            for (int i = 0; i < m_listviewItem.Count; i++)
            {
                ListViewItem lvi = new ListViewItem();
                lvi.SubItems.Add(m_listviewItem[i].SubItems[0].Text);
                lvi.SubItems.Add(m_listviewItem[i].SubItems[1].Text);
                lvi.SubItems.Add(m_listviewItem[i].SubItems[2].Text);
                lvi.SubItems.Add(m_listviewItem[i].SubItems[3].Text);
                lvi.SubItems.Add(m_listviewItem[i].SubItems[4].Text);
                lsvMeal.Items.Add(lvi);
            }

            if (isInit) return;

            byte[] d_code = new byte[5]; byte[] l_code = new byte[4];

            string sWhere;
            sWhere = " WHERE C_Code <> '****' ORDER BY C_Code";
            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("tMealType", 1, sWhere,
                "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code
                );
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        string strCode = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                        cbbCode.Items.Add(strCode);
                    }
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            for (int i = 0; i < cbbCode.Items.Count; i++)
            {
                SetCodeMealType(cbbCode.Items[i].ToString());
            }

            cbbCode.Text = "";
        }

        private void SetCodeMealType(string code)
        {
            MealTypeInfo mealTypeInfo = new MealTypeInfo();
            mealTypeInfo.MealType = new MealType();
            mealTypeInfo.CodeList = new List<string>();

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
            //int i = 0;
            //int nYear = 0, nMonth = 0, nDay = 0;

            sWhere = string.Format(" WHERE C_Code = '{0}' ", code);
            retVal = SocketManager.UDBClient.dbRecordRead("tMealType", 4, sWhere,
                "C_NAME", UDBClient.DefColType.COL_CHAR, szName, szName.Length, l_szName,
                "L_DayLimit", UDBClient.DefColType.COL_LONG, nDayLimit, 4, len,
                "L_MonthLimit", UDBClient.DefColType.COL_LONG, nMonthLimit, 4, len,
                "C_Period", UDBClient.DefColType.COL_CHAR, szPeriod, szPeriod.Length, l_szPeriod);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                mealTypeInfo.MealType.Code = code;
                mealTypeInfo.MealType.Name = Common.GetString(szName, 0, BitConverter.ToInt32(l_szName, 0));
                //m_sCode = szCode;
                mealTypeInfo.MealType.DayLimit = BitConverter.ToInt32(nDayLimit, 0);
                mealTypeInfo.MealType.MonthLimit = BitConverter.ToInt32(nMonthLimit, 0);

                mealTypeInfo.MealType.Period = Common.GetString(szPeriod, 0, BitConverter.ToInt32(l_szPeriod, 0));

                sWhere = string.Format(" WHERE C_Code1 = '{0}' ORDER BY C_Code2 ", code);
                try
                {
                    retVal = SocketManager.UDBClient.dbFetchRead("tMealInfo", 1, sWhere,
                    "C_Code2", UDBClient.DefColType.COL_CHAR, szCode2, szCode2.Length, l_szCode);

                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                        {
                            string strCode = Common.GetString(szCode2, 0, BitConverter.ToInt32(l_szCode, 0));
                            mealTypeInfo.CodeList.Add(strCode);
                        }
                    }
                }
                finally
                { SocketManager.UDBClient.dbFetchEnd(); }
            }
            m_mealTypeList.Add(mealTypeInfo);
        }

        private void chkPeriod_CheckedChanged(object sender, EventArgs e)
        {
            dtpStart.Enabled = chkPeriod.Checked;
            dtpEnd.Enabled = chkPeriod.Checked;
        }

        private void cbbCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbCode.Text == "") return;

            MealTypeInfo mealinfo = new MealTypeInfo();
            foreach (MealTypeInfo item in m_mealTypeList)
            {
                if (item.MealType.Code == cbbCode.Text)
                {
                    mealinfo = item;
                    break;
                }
            }

            txtName.Text = mealinfo.MealType.Name;
            txtDayLimit.Text = mealinfo.MealType.DayLimit.ToString();
            txtMonthLimit.Text = mealinfo.MealType.MonthLimit.ToString();

            string strPeriod = mealinfo.MealType.Period;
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

            for (int i = 0; i < lsvMeal.Items.Count; i++)
            {
                lsvMeal.Items[i].Checked = false;
            }
            foreach (string strCode in mealinfo.CodeList)
            {
                for (int lsvIdx = 0; lsvIdx < lsvMeal.Items.Count; lsvIdx++)
                {
                    if (strCode.CompareTo(lsvMeal.Items[lsvIdx].SubItems[1].Text) == 0)
                    {
                        lsvMeal.Items[lsvIdx].Checked = true;
                        break;
                    }
                }
            }
        }
        //private void cbbCode_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (cbbCode.Text == "") return;

        //    string sWhere;
        //    //string str;
        //    //DateTime tm;
        //    byte[] szCode = new byte[SIZE.CODE4 + 1];
        //    byte[] szCode2 = new byte[SIZE.CODE4 + 1];
        //    byte[] szName = new byte[SIZE.NAME + 1];
        //    byte[] szPeriod = new byte[20];
        //    byte[] nDayLimit = new byte[4];
        //    byte[] nMonthLimit = new byte[4];
        //    byte[] l_szName = new byte[4];
        //    byte[] l_szCode = new byte[4];
        //    byte[] l_szPeriod = new byte[4];
        //    byte[] len = new byte[4];

        //    byte retVal = (byte)UDBClient.DefRsp.RSP_ERROR;
        //    int i = 0;
        //    //int nYear = 0, nMonth = 0, nDay = 0;

        //    for (i = 0; i < lsvMeal.Items.Count; i++)
        //    {
        //        lsvMeal.Items[i].Checked = false;
        //    }

        //    sWhere = string.Format(" WHERE C_Code = '{0}' ", cbbCode.Text);

        //    retVal = SocketManager.UDBClient.dbRecordRead("tMealType", 4, sWhere,
        //        "C_NAME", UDBClient.DefColType.COL_CHAR, szName, szName.Length, l_szName,
        //        "L_DayLimit", UDBClient.DefColType.COL_LONG, nDayLimit, 4, len,
        //        "L_MonthLimit", UDBClient.DefColType.COL_LONG, nMonthLimit, 4, len,
        //        "C_Period", UDBClient.DefColType.COL_CHAR, szPeriod, szPeriod.Length, l_szPeriod);

        //    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
        //    {
        //        txtName.Text = Common.GetString(szName, 0, BitConverter.ToInt32(l_szName, 0));
        //        //m_sCode = szCode;
        //        txtDayLimit.Text = BitConverter.ToInt32(nDayLimit, 0).ToString();
        //        txtMonthLimit.Text = BitConverter.ToInt32(nMonthLimit, 0).ToString();

        //        string strPeriod = Common.GetString(szPeriod, 0, BitConverter.ToInt32(l_szPeriod, 0));
        //        if (strPeriod.Length == 19)
        //        {
        //            if (strPeriod[0] == 'Y')
        //            {
        //                chkPeriod.Checked = true;
        //                dtpStart.Enabled = true;
        //                dtpEnd.Enabled = true;
        //            }
        //            else
        //            {
        //                chkPeriod.Checked = false;
        //                dtpStart.Enabled = false;
        //                dtpEnd.Enabled = false;
        //            }
        //            string[] strDateArr = strPeriod.Split('/');
        //            dtpStart.Value = new DateTime(Convert.ToInt32(strDateArr[1].Remove(4)), Convert.ToInt32(strDateArr[1].Remove(0, 4).Remove(2)), Convert.ToInt32(strDateArr[1].Remove(0, 6)));
        //            dtpEnd.Value = new DateTime(Convert.ToInt32(strDateArr[2].Remove(4)), Convert.ToInt32(strDateArr[2].Remove(0, 4).Remove(2)), Convert.ToInt32(strDateArr[2].Remove(0, 6)));
        //        }

        //        sWhere = string.Format(" WHERE C_Code1 = '{0}' ORDER BY C_Code2 ", cbbCode.Text);

        //        retVal = SocketManager.UDBClient.dbFetchRead("tMealInfo", 1, sWhere,
        //            "C_Code2", UDBClient.DefColType.COL_CHAR, szCode2, szCode2.Length, l_szCode);

        //        if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
        //        {
        //            while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
        //            {
        //                string strCode = Common.GetString(szCode2, 0, BitConverter.ToInt32(l_szCode, 0));
        //                for (i = 0; i < lsvMeal.Items.Count; i++)
        //                {
        //                    if (strCode.CompareTo(lsvMeal.Items[i].SubItems[1].Text) == 0)
        //                    {
        //                        lsvMeal.Items[i].Checked = true;
        //                        break;
        //                    }
        //                }
        //            }
        //        }
        //        SocketManager.UDBClient.dbFetchEnd();

        //    }

        //}

        public void Modify()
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


            if (!Common.IsRightCode(cbbCode.Text, 4))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                return;
            }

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

                switch (nJob)
                {
                    case 1:
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_REGIST), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        SystemConfig.MealTypeInfo.Add(mt);
                        break;
                    case 2:
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_MODIFY), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        SystemConfig.MealTypeInfo.Update(mt);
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
            

            RefreshData(false);
            //OnSelchangeCbCode();
            cbbCode_SelectedIndexChanged(this, new EventArgs());

            //((CViewMeal*)theApp.pChildView[VIEW_MEAL])->GetMealCode();

        }

        public void Delete()
        {
            string sQry;
            byte retVal = (byte)UDBClient.DefRsp.RSP_ERROR;
            bool IsSuccess = false;

            if (cbbCode.Text == "") return;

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

            if (IsSuccess)
            {
                SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_COMMIT);
                SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                SystemConfig.MealTypeInfo.Remove(cbbCode.Text);
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE));
            }
            else
            {
                SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_ROLLBACK);
                SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_REMOVE));
            }
            
            RefreshData(false);
            //OnSelchangeCbCode();
            cbbCode_SelectedIndexChanged(this, new EventArgs());            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbCode.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                return;
            }
            if (cbbCode.Items.Contains(cbbCode.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CODE));
                return;
            }
            
            if (!CheckValidInput()) return;

            MealTypeInfo info = new MealTypeInfo();
            info.MealType = new MealType();
            info.CodeList = new List<string>();

            info.MealType.Code = cbbCode.Text;
            info.MealType.Name = txtName.Text;
            info.MealType.DayLimit = Convert.ToInt32(txtDayLimit.Text);
            info.MealType.MonthLimit = Convert.ToInt32(txtMonthLimit.Text);
            info.MealType.Period = string.Format("{0}/{1}/{2}", chkPeriod.Checked ? 'Y' : 'N', dtpStart.Value.ToString("yyyyMMdd"), dtpEnd.Value.ToString("yyyyMMdd"));

            for (int i = 0; i < lsvMeal.Items.Count; i++)
            {
                if (lsvMeal.Items[i].Checked)
                    info.CodeList.Add(lsvMeal.Items[i].SubItems[1].Text);
            }
            m_mealTypeList.Add(info);

            cbbCode.Items.Add(cbbCode.Text);

            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_REGIST));
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbCode.Text)) return;
            if (!cbbCode.Items.Contains(cbbCode.Text))
                return;

            if (!CheckValidInput()) return;

            foreach (MealTypeInfo item in m_mealTypeList)
            {
                if (cbbCode.Text == item.MealType.Code)
                {
                    item.MealType.Code = cbbCode.Text;
                    item.MealType.Name = txtName.Text;
                    item.MealType.DayLimit = Convert.ToInt32(txtDayLimit.Text);
                    item.MealType.MonthLimit = Convert.ToInt32(txtMonthLimit.Text);
                    item.MealType.Period = string.Format("{0}/{1}/{2}", chkPeriod.Checked ? 'Y' : 'N', dtpStart.Value.ToString("yyyyMMdd"), dtpEnd.Value.ToString("yyyyMMdd"));

                    item.CodeList.Clear();
                    for (int i = 0; i < lsvMeal.Items.Count; i++)
                    {
                        if (lsvMeal.Items[i].Checked)
                            item.CodeList.Add(lsvMeal.Items[i].SubItems[1].Text);
                    }
                    break;
                }
            }

            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_MODIFY));
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbCode.Text)) return;
            if (!cbbCode.Items.Contains(cbbCode.Text))
                return;

            for (int i = 0; i < m_mealTypeList.Count; i++)
            {
                if (m_mealTypeList[i].MealType.Code == cbbCode.Text)
                {
                    m_mealTypeList.RemoveAt(i);
                    cbbCode.Items.Remove(cbbCode.Text);
                    return;
                }
            }

        }

        private bool CheckValidInput()
        {
            if (!Common.IsRightCode(cbbCode.Text, 4))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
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

    public class MealTypeInfo
    {
        public MealType MealType;
        public List<string> CodeList;
    }
}

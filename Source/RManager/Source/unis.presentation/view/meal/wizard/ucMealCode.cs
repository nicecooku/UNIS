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
    public partial class ucMealCode : UserControl, IBasicStyle
    {
        public ucMealCode()
        {
            InitializeComponent();

            InitControlText();
        }

        public int GetItemsCount { get { return lsvMeal.Items.Count; } }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            lblCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);

            lblMealLimit.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_MEAL_LIMIT);
            lblTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_MEAL_TIME);
            lblMeal.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MEAL);

            btnAdd.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnModify.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            //btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);

            col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_meal.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MEAL);
            col_limit.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_MEAL_LIMIT);
            col_time.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_MEAL_TIME);

            cbbMeal.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_BREAKFAST));
            cbbMeal.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LUNCH));
            cbbMeal.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_DINNER));
            cbbMeal.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LATESNACK));
            cbbMeal.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_SNACK));

        }

        public void InitFont(Font font)
        {
            btnAdd.Font = font;
            btnDelete.Font = font;
            btnModify.Font = font;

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
            lsvMeal.Items.Clear();
            txtCode.Text = "";
            txtName.Text = "";
            cbbMeal.SelectedIndex = 0;
            txtStartTime.Text = "00:00";
            txtEndTime.Text = "00:00";
            txtMealLimit.Text = "0";

            if (isInit) return;

            string sWhere;
            byte[] d_code = new byte[5]; byte[] l_code = new byte[4];
            byte[] d_name = new byte[31]; byte[] l_name = new byte[4];
            byte[] d_type = new byte[4]; byte[] l_type = new byte[4];
            byte[] d_limit = new byte[4]; byte[] l_limit = new byte[4];
            byte[] d_time1 = new byte[6]; byte[] l_time1 = new byte[4];
            byte[] d_time2 = new byte[6]; byte[] l_time2 = new byte[4];

            sWhere = " ORDER BY C_Code ";
            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("iMeal", 6, sWhere,
                            "C_Code", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code,
                            "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                            "L_MealType", UDBClient.DefColType.COL_LONG, d_type, 4, l_type,
                            "L_MealLimit", UDBClient.DefColType.COL_LONG, d_limit, 4, l_limit,
                            "C_MealTime1", UDBClient.DefColType.COL_CHAR, d_time1, d_time1.Length, l_time1,
                            "C_MealTime2", UDBClient.DefColType.COL_CHAR, d_time2, d_time2.Length, l_time2);

                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    while (SocketManager.UDBClient.dbFetchGet() == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        string code = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                        string name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                        int type = BitConverter.ToInt32(d_type, 0);
                        int limit = BitConverter.ToInt32(d_limit, 0);
                        string time1 = Common.GetString(d_time1, 0, BitConverter.ToInt32(l_time1, 0));
                        string time2 = Common.GetString(d_time2, 0, BitConverter.ToInt32(l_time2, 0));

                        ListViewItem lvi = new ListViewItem(code);
                        lvi.Name = code;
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
                            default:
                                lvi.SubItems.Add("");
                                break;
                        }
                        //lvi.SubItems.Add(type.ToString());
                        lvi.SubItems.Add(limit.ToString());
                        lvi.SubItems.Add(string.Format("{0}~{1}", time1, time2));
                        lsvMeal.Items.Add(lvi);
                    }
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            txtCode.Focus();
        }

        private void lsvMeal_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvMeal.SelectedItems.Count < 1) return;

            txtCode.Text = lsvMeal.SelectedItems[0].SubItems[0].Text;
            txtName.Text = lsvMeal.SelectedItems[0].SubItems[1].Text;

            int nMealType = 0;
            if (lsvMeal.SelectedItems[0].SubItems[2].Text == MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_BREAKFAST))
                nMealType = 0;
            else if (lsvMeal.SelectedItems[0].SubItems[2].Text == MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LUNCH))
                nMealType = 1;
            else if (lsvMeal.SelectedItems[0].SubItems[2].Text == MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_DINNER))
                nMealType = 2;
            else if (lsvMeal.SelectedItems[0].SubItems[2].Text == MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LATESNACK))
                nMealType = 3;
            else if (lsvMeal.SelectedItems[0].SubItems[2].Text == MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_SNACK))
                nMealType = 4;

            cbbMeal.SelectedIndex = nMealType;
            txtMealLimit.Text = lsvMeal.SelectedItems[0].SubItems[3].Text;

            string strTime = lsvMeal.SelectedItems[0].SubItems[4].Text;
            string[] strArrTime = strTime.Split('~');
            txtStartTime.Text = strArrTime[0].Trim();
            if (txtStartTime.Text.Length > 4) txtStartTime.Text = txtStartTime.Text.Remove(0, txtStartTime.Text.Length - 4);
            txtStartTime.Text = txtStartTime.Text.Insert(txtStartTime.Text.Length - 2, ":");

            txtEndTime.Text = strArrTime[1].Trim();
            if (txtEndTime.Text.Length > 4 && !txtEndTime.Text.Contains('+')) txtEndTime.Text = txtEndTime.Text.Remove(0, txtEndTime.Text.Length - 4);
            txtEndTime.Text = txtEndTime.Text.Insert(txtEndTime.Text.Length - 2, ":");
        }

        private int GetItemIndex(string code)
        {
            for (int i = 0; i < lsvMeal.Items.Count; i++)
            {
                if (lsvMeal.Items[i].SubItems[0].Text == code)
                    return i;
            }
            return -1;
        }

        public void Add()
        {
            if (!Common.IsRightCode(txtCode.Text, 4))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                return;
            }
            if (GetItemIndex(txtCode.Text) >= 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CODE));
                return;
            }

            int nMealType = cbbMeal.SelectedIndex;
            string time1 = txtStartTime.Text.Trim().Replace(":", "");
            string time2 = txtEndTime.Text.Trim().Replace(":", "");

            if (time1.Remove(1) != "+") time1 = "0" + time1;
            if (time2.Remove(1) != "+") time2 = "0" + time2;

            string sQuery = string.Format("INSERT INTO iMeal (C_Code, C_Name, L_MealType, L_MealLimit, C_MealTime1, C_MealTime2) VALUES ('{0}', '{1}', {2}, {3}, '{4}', '{5}') ",
                   txtCode.Text, txtName.Text, nMealType, txtMealLimit.Text, time1, time2);

            byte retVal = SocketManager.UDBClient.dbExecuteQuery(sQuery);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_REGIST), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshData(false);
            }
            else
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_SETTING));
            }
        }

        public void Modify()
        {
            if (!Common.IsRightCode(txtCode.Text, 4))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                return;
            }
            if (GetItemIndex(txtCode.Text) < 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CODE));
                return;
            }

            int nMealType = cbbMeal.SelectedIndex;
            string time1 = txtStartTime.Text.Trim().Replace(":", "");
            string time2 = txtEndTime.Text.Trim().Replace(":", "");

            if (time1.Remove(1) != "+") time1 = "0" + time1;
            if (time2.Remove(1) != "+") time2 = "0" + time2;

            string sQuery = string.Format("UPDATE iMeal SET C_Name = '{0}', L_MealType = {1}, L_MealLimit = {2}, C_MealTime1 = '{3}', C_MealTime2 = '{4}' WHERE C_Code ='{5}' ",
                   txtName.Text, nMealType, txtMealLimit.Text, time1, time2, txtCode.Text);

            byte retVal = SocketManager.UDBClient.dbExecuteQuery(sQuery);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_MODIFY));
                RefreshData(false);
            }
            else
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_SETTING));
            }
        }

        public void Delete()
        {
            string sQry;

            bool IsSuccess = false;

            if (txtCode.Text == "") return;
            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE), "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);
            
            sQry = string.Format(" DELETE FROM iMeal WHERE C_Code = '{0}' ", txtCode.Text);
            byte retVal = SocketManager.UDBClient.dbExecuteQuery(sQry);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                sQry = string.Format("DELETE FROM tMealInfo WHERE C_Code2 = '{0}'", txtCode.Text);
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

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_DELETE), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_ROLLBACK);
                SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_REMOVE), "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            RefreshData(false);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!CheckValidInput(JOB.PROC_INSERT)) return;

            string MealName = cbbMeal.Items[cbbMeal.SelectedIndex].ToString();
            string time1 = txtStartTime.Text.Trim().Replace(":", "");
            string time2 = txtEndTime.Text.Trim().Replace(":", "");

            if (time1.Remove(1) != "+") time1 = "0" + time1;
            if (time2.Remove(1) != "+") time2 = "0" + time2;

            ListViewItem lvi = new ListViewItem(txtCode.Text);
            lvi.Name = txtCode.Text;
            lvi.SubItems.Add(txtName.Text);
            lvi.SubItems.Add(MealName);
            lvi.SubItems.Add(txtMealLimit.Text);
            lvi.SubItems.Add(string.Format("{0}~{1}", time1, time2));
            lsvMeal.Items.Add(lvi);
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCode.Text)) return;
            int idx = lsvMeal.Items.IndexOfKey(txtCode.Text);
            if (idx < 0) return;

            if (GetItemIndex(txtCode.Text) < 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CODE));
                return;
            }

            if (!CheckValidInput(JOB.PROC_MODIFY)) return;

            string strMealType = cbbMeal.Items[cbbMeal.SelectedIndex].ToString();  //cbbMeal.SelectedIndex;
            string time1 = txtStartTime.Text.Trim().Replace(":", "");
            string time2 = txtEndTime.Text.Trim().Replace(":", "");

            if (time1.Remove(1) != "+") time1 = "0" + time1;
            if (time2.Remove(1) != "+") time2 = "0" + time2;

            lsvMeal.Items[idx].SubItems[1].Text = txtName.Text;
            lsvMeal.Items[idx].SubItems[2].Text = strMealType;
            lsvMeal.Items[idx].SubItems[3].Text = txtMealLimit.Text;
            lsvMeal.Items[idx].SubItems[4].Text = string.Format("{0}~{1}", time1, time2);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCode.Text)) return;
            lsvMeal.Items.RemoveByKey(txtCode.Text);
        }

        private bool CheckValidInput(JOB proc)
        {
            if (string.IsNullOrEmpty(txtCode.Text) || !Common.IsRightCode(txtCode.Text, 4))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                return false;
            }

            if (proc == JOB.PROC_INSERT && lsvMeal.Items.ContainsKey(txtCode.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CODE));
                return false;
            }

            try
            {
                int nStart, nEnd;
                if (txtStartTime.Text.Remove(1) == "+")
                {
                    string str = txtStartTime.Text.Replace("+", "");
                    string[] strArr = str.Split(':');
                    if (txtStartTime.Text.Length != 6 || Convert.ToInt32(strArr[0]) > 23 || Convert.ToInt32(strArr[1]) > 59)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME));
                        txtStartTime.Focus();
                        return false;
                    }
                    str = str.Replace(":", "");
                    nStart = 2400 + Convert.ToInt32(str);
                }
                else
                {
                    string[] strArr = txtStartTime.Text.Split(':');
                    if (txtStartTime.Text.Length != 5 || Convert.ToInt32(strArr[0]) > 23 || Convert.ToInt32(strArr[1]) > 59)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME));
                        txtStartTime.Focus();
                        return false;
                    }

                    nStart = Convert.ToInt32(txtStartTime.Text.Replace(":", ""));
                }
                if (txtEndTime.Text.Remove(1) == "+")
                {
                    string str = txtEndTime.Text.Replace("+", "");
                    string[] strArr = str.Split(':');
                    if (txtEndTime.Text.Length != 6 || Convert.ToInt32(strArr[0]) > 23 || Convert.ToInt32(strArr[1]) > 59)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME));
                        txtEndTime.Focus();
                        return false;
                    }
                    str = txtEndTime.Text.Replace(":", "");
                    nEnd = 2400 + Convert.ToInt32(str);
                }
                else
                {
                    string[] strArr = txtEndTime.Text.Split(':');
                    if (txtEndTime.Text.Length != 5 || Convert.ToInt32(strArr[0]) > 23 || Convert.ToInt32(strArr[1]) > 59)
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME));
                        txtEndTime.Focus();
                        return false;
                    }
                    nEnd = Convert.ToInt32(txtEndTime.Text.Replace(":", ""));
                }
                if (nStart >= nEnd)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_RANGE));
                    txtStartTime.Focus();
                    return false;
                }
            }
            catch
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME));
                txtStartTime.Focus();
                return false;
            }


            return true;
        }


    }
}

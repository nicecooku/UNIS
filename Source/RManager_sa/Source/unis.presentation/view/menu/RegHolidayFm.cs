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
using unis.socket.client;
using unis.socket;

namespace unis.presentation.view.menu
{
    public partial class RegHolidayFm : BasicStyle3Fm
    {
        public RegHolidayFm()
        {
            InitializeComponent();

            //InitControlText();
            RefreshData();
        }

        public override void InitControlText()
        {
            // Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_HOLIDAY_INFO);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_REGHOLIDAY);

            // Text 변경
            lblCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            btnRegist.Text = MultiLanguage.GetText(MultiLanUnique.TDM_REGIST);
            btnModify.Text = MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            btnAddDate.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnModifyDate.Text = MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);
            btnDelDate.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            lblDate.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DATE);
            lblHolName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);

            // Frame 변경
            //GetDlgItem(IDC_FR_INPUTINFO)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDS_INPUTINFO));
            grbProfile.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PROFILE);
            grbHoliday.Text = MultiLanguage.GetText(MultiLanUnique.TDS_HOLIDAY);

            col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            col_codeName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);

            col_date.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DATE);
            col_dateName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void RefreshData()
        {
            foreach (CodeName cn in SystemConfig.HolidayInfo.GetCodeNames())
            {
                ListViewItem lvi = new ListViewItem(cn.Code);
                lvi.SubItems.Add(cn.Name);
                lvi.Name = cn.Code;
                lsvData.Items.Add(lvi);
            }
            lsvData.Items.RemoveByKey(Global.NONE_DEFINED);
        }

        private void btnAddDate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtDateName.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATENAME));
                txtDateName.Focus();
                return;
            }
            // 최대 32개 까지만 등록 받음
            if (lsvHoliday.Items.Count >= SIZE.MAX_HOLIDAYS)
            {
                MessageBoxEx.Show(string.Format(MultiLanguage.GetText(MultiLanUnique.TDF_OVERCOUNT_HOLIDAYS).Replace("%d", "{0}"), SIZE.MAX_HOLIDAYS));
                return;
            }

            string str = dtpDate.Value.ToString("MM-dd");
            str = str.Replace("-", "/");
            if (!lsvHoliday.Items.ContainsKey(str)) // None
            {
                ListViewItem lvi = new ListViewItem(str);
                lvi.SubItems.Add(txtDateName.Text);
                lvi.Name = str;
                lsvHoliday.Items.Add(lvi);
            }
            else
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_DATE));
                return;
            }

            txtDateName.Text = "";
        }

        private void btnModifyDate_Click(object sender, EventArgs e)
        {
            if (lsvHoliday.SelectedItems.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_ITEM));
                return;
            }

            if (string.IsNullOrEmpty(txtDateName.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_DATENAME));
                return;
            }

            string str = dtpDate.Value.ToString("MM-dd");
            str = str.Replace("-", "/");

            //int idx = lsvHoliday.Items.IndexOfKey(str);
            //if (idx >= 0) // None
            //{
            lsvHoliday.SelectedItems[0].SubItems[0].Text = str;
            lsvHoliday.SelectedItems[0].SubItems[1].Text = txtDateName.Text;
            //}
            //else
            //{
            //    //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_DATE));
            //    return;
            //}
        }

        private void btnDelDate_Click(object sender, EventArgs e)
        {
            //string str = dtpDate.Value.ToString("MM/dd");

            //int idx = lsvHoliday.Items.IndexOfKey(str);
            //if (idx < 0) // None
            //{
            //    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_DATE));
            //    return;
            //}
            if (lsvHoliday.SelectedItems.Count > 0)
                lsvHoliday.Items.Remove(lsvHoliday.SelectedItems[0]);
            else
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_DELETELIST));
            }

            txtDateName.Text = "";
        }

        private void btnRegist_Click(object sender, EventArgs e)
        {
            if (!CheckValidInput(JOB.PROC_INSERT)) return;

            if (SystemConfig.HolidayInfo.Count > 64)
            {
                MessageBox.Show("Holiday code is Max count 64");
                return;
            }

            byte retVal;

            // 공휴일 날짜 저장
            for (int i = 0; i < lsvHoliday.Items.Count; i++)
            {
                string strDate = lsvHoliday.Items[i].SubItems[0].Text.Replace("/", "");
                string strDateName = lsvHoliday.Items[i].SubItems[1].Text;

                retVal = SocketManager.UDBClient.dbRecordWrite("iHoliday", 3,
                           "C_Code", UDBClient.DefColType.COL_VCHAR, txtCode.Text, Common.GetLength(txtCode.Text),
                           "C_Holiday", UDBClient.DefColType.COL_VCHAR, strDate, Common.GetLength(strDate),
                           "C_DayName", UDBClient.DefColType.COL_VCHAR, strDateName, Common.GetLength(strDateName));
            }

            // 공휴일 코드 저장
            retVal = SocketManager.UDBClient.dbRecordWrite("cHoliday", 2,
                      "c_code", UDBClient.DefColType.COL_VCHAR, txtCode.Text, Common.GetLength(txtCode.Text),
                      "c_name", UDBClient.DefColType.COL_VCHAR, txtName.Text, Common.GetLength(txtName.Text));

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                CodeName cn = new CodeName();
                ListViewItem lvi = new ListViewItem(cn.Code = txtCode.Text);
                lvi.SubItems.Add(cn.Name = txtName.Text);
                lvi.Name = txtCode.Text;
                lsvData.Items.Add(lvi);

                SystemConfig.HolidayInfo.Add(cn);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MANAGEMENT, LOG.DETAIL_HOLIDAY, LOG.PROC_INSERT, txtCode.Text);

                //((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_HOLIDAY, JOB_PROC_INSERT, m_code);

                //SocketFunction socFunc = new SocketFunction();
                //socFunc.BroadcastClientModify(JOB.CLASS_HOLIDAY, JOB.PROC_INSERT, txtCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
            }
            else
            {
                MessageBoxEx.Show("[W:cHoliday] Fail to Regist Holiday");
                return;
            }

            SocketFunction socFunc = new SocketFunction();
            socFunc.BroadcastClientModify(JOB.CLASS_HOLIDAY, JOB.PROC_INSERT, txtCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

            txtCode.Text = "";
            txtCode.Focus();
            txtName.Text = "";
            lsvHoliday.Items.Clear();
            txtDateName.Text = "";
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            if (lsvData.SelectedItems.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_SELECT_ITEM));
                return;
            }

            int idx = lsvData.Items.IndexOfKey(txtCode.Text);
            if (idx < 0) // None
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CODE));
                return;
            }

            if (!CheckValidInput(JOB.PROC_MODIFY)) return;

            byte retVal;

            // 해당 공휴일 날짜 모두 삭제후 공휴일 날짜 저장
            string q = string.Format("delete from iHoliday where c_code = '{0}'", txtCode.Text);
            retVal = SocketManager.UDBClient.dbExecuteQuery(q);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show("[D:iHoliday] Fail to Modify Holiday");
                return;
            }

            for (int i = 0; i < lsvHoliday.Items.Count; i++)
            {
                string strDate = lsvHoliday.Items[i].SubItems[0].Text.Replace("/", "");
                string strDateName = lsvHoliday.Items[i].SubItems[1].Text;

                retVal = SocketManager.UDBClient.dbRecordWrite("iHoliday", 3,
                           "C_Code", UDBClient.DefColType.COL_VCHAR, txtCode.Text, Common.GetLength(txtCode.Text),
                           "C_Holiday", UDBClient.DefColType.COL_VCHAR, strDate, Common.GetLength(strDate),
                           "C_DayName", UDBClient.DefColType.COL_VCHAR, strDateName, Common.GetLength(strDateName));
            }

            // 공휴일 코드 저장
            q = string.Format("where c_code = '{0}'", txtCode.Text);
            retVal = SocketManager.UDBClient.dbRecordUpdate("cHoliday", 1, q,
                    "c_name", UDBClient.DefColType.COL_VCHAR, txtName.Text, Common.GetLength(txtName.Text));
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                lsvData.Items[idx].SubItems[1].Text = txtName.Text;

                CodeName cn = new CodeName();
                cn.Code = txtCode.Text;
                cn.Name = txtName.Text;
                SystemConfig.HolidayInfo.Update(cn);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MANAGEMENT, LOG.DETAIL_HOLIDAY, LOG.PROC_MODIFY, txtCode.Text);

                //((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_HOLIDAY, JOB_PROC_MODIFY, m_code);
                SocketFunction socFunc = new SocketFunction();
                socFunc.BroadcastClientModify(JOB.CLASS_HOLIDAY, JOB.PROC_MODIFY, txtCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_MODIFY));
            }
            else
            {
                MessageBoxEx.Show("[U:cHoliday] Fail to Modify Holiday");
                return;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int idx = lsvData.Items.IndexOfKey(txtCode.Text);
            if (idx < 0) // None
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CODE));
                return;
            }

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE), "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            byte retVal;
            // 연관된 모든 테이블의 공휴일 코드 초기화

            // iHoliday 테이블 해당 콩휴일 삭제
            string str = string.Format("where C_Code = '{0}'", txtCode.Text);
            retVal = SocketManager.UDBClient.dbRecordDelete("iHoliday", str);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show("[D:iHoliday] Fail to Delete Holiday");
                return;
            }

            // cHoliday 테이블 실제 코드 삭제
            //str.Format("C_Code = '%s'", m_code);
            retVal = SocketManager.UDBClient.dbRecordDelete("cHoliday", str);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                lsvData.Items.RemoveByKey(txtCode.Text);
                SystemConfig.HolidayInfo.Remove(txtCode.Text);

                DBFunction dbFunc = new DBFunction();
                dbFunc.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_MANAGEMENT, LOG.DETAIL_HOLIDAY, LOG.PROC_DELETE, txtCode.Text);

                //((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_HOLIDAY, JOB_PROC_DELETE, m_code);

                SocketFunction socFunc = new SocketFunction();
                socFunc.BroadcastClientModify(JOB.CLASS_HOLIDAY, JOB.PROC_DELETE, txtCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                //UI 초기화
                txtCode.Text = "";
                txtName.Text = "";
                txtDateName.Text = "";
                lsvHoliday.Items.Clear();
            }
            else
            {
                MessageBoxEx.Show("[D:cHoliday] Fail to Delete Holiday");
                return;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool CheckValidInput(JOB type)
        {
            if (!CheckCodeAndName()) return false;
            if (lsvHoliday.Items.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_REQ_HOLIDAYS));
                return false;
            }

            if (txtCode.Text.Length != SIZE.CODE4)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODE4));
                txtCode.Focus();
                return false;
            }

            switch (type)
            {
                case JOB.PROC_INSERT:
                    if (lsvData.Items.ContainsKey(txtCode.Text)) // Exist
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CODE));
                        return false;
                    }

                    break;
                case JOB.PROC_MODIFY:

                    break;
                default:
                    return false;
            }

            return true;
        }

        private bool CheckCodeAndName()
        {
            if (txtCode.Text == Global.NONE_DEFINED)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_DEFAULTCODE));
                txtCode.Focus();
                return false;
            }

            if (txtCode.Text.Length == SIZE.CODE2 || txtCode.Text.Length == SIZE.CODE4)
            {
                if (!Common.IsRightCode(txtCode.Text, txtCode.Text.Length))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                    txtCode.Focus();
                    return false;
                }
            }
            else
            {
                if (string.IsNullOrEmpty(txtCode.Text) || !Common.IsRightCode(txtCode.Text, txtCode.Text.Length))
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                    txtCode.Focus();
                    return false;
                }
            }

            if (txtName.Text.Length == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NAME));
                txtName.Focus();
                return false;
            }

            return true;
        }

        private void lsvData_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvData.SelectedItems.Count <= 0) return;
            txtCode.Text = lsvData.SelectedItems[0].SubItems[0].Text;
            txtName.Text = lsvData.SelectedItems[0].SubItems[1].Text;

            lsvHoliday.Items.Clear();

            byte[] holiday = new byte[10];
            byte[] dayname = new byte[31];
            byte[] l_holiday = new byte[4];
            byte[] l_dayname = new byte[4];
            string str = string.Format("where c_code = '{0}' order by c_holiday desc", txtCode.Text);
            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead("iHoliday", 2, str,
                "C_Holiday", UDBClient.DefColType.COL_VCHAR, holiday, holiday.Length, l_holiday,
                "C_DayName", UDBClient.DefColType.COL_VCHAR, dayname, dayname.Length, l_dayname);
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        string strHoliday = Common.GetString(holiday, 0, BitConverter.ToInt32(l_holiday, 0));
                        string strDayName = Common.GetString(dayname, 0, BitConverter.ToInt32(l_dayname, 0));

                        //str.Format(MultiLanguage.GetText(MultiLanUnique.TDF_FMT_DTMMDD1), &holiday[0], &holiday[2]);

                        ListViewItem lvi = new ListViewItem(strHoliday.Insert(2, "/"));
                        lvi.Name = strHoliday.Insert(2, "/");
                        lvi.SubItems.Add(strDayName);
                        lsvHoliday.Items.Add(lvi);
                    }
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }
        }

        private void lsvHoliday_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvHoliday.SelectedItems.Count <= 0) return;
            dtpDate.Text = lsvHoliday.SelectedItems[0].SubItems[0].Text;
            txtDateName.Text = lsvHoliday.SelectedItems[0].SubItems[1].Text;
        }

    }
}

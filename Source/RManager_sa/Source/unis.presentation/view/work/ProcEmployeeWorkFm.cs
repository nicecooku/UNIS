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

namespace unis.presentation.view.work
{
    public partial class ProcEmployeeWorkFm : BasicStyle3Fm
    {
        /// <summary>
        /// 근태 처리 유무
        /// </summary>
        bool m_isProc;

        public ProcEmployeeWorkFm()
        {
            InitializeComponent();

            dtpStart.Value = DateTime.Today;

            string strDate = SystemConfig.RemoteConfig.WorkLastProc.LastProcResultDate;
            if (SystemConfig.LogonInfo.auth.mgrScope == 2 || SystemConfig.LogonInfo.uid == 0) // 관리범위 전체이면 DB 정보 변경            
                strDate = SystemConfig.ServerConfig.TNA.wLastResultDate;

            if (strDate != null && strDate.Length >= 8)
                dtpStart.Value = new DateTime(Convert.ToInt32(strDate.Substring(0, 4)), Convert.ToInt32(strDate.Substring(4, 2)), Convert.ToInt32(strDate.Substring(6, 2)));
            dtpStart.Value = dtpStart.Value.AddDays(1);

            dtpEnd.Value = dtpStart.Value.AddDays(7);
            RefreshData();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_PROC_EMPLOYEE_WORK);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_PROCEMPLOYEEWORK);

            grbSetPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_PERIOD);
            btnProcess.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PROCESS);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);
            lblFromTo.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);
            //GetDlgItem(IDC_ST_SELECT)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDC_SELECT_EMPLOYE));
            chkIgnoreModifiedRecord.Text = MultiLanguage.GetText(MultiLanUnique.TDC_IGNORE_MODIFY);
            //GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDC_RESET_COLUMN2));

            col_check.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MARK_ALLCANCEL);
            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_empNumber.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            col_workCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE_TA);
            col_result.Text = MultiLanguage.GetText(MultiLanUnique.TDS_RESULT);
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
                if (string.IsNullOrEmpty(emp.Work) || emp.Work == Global.NONE_DEFINED)
                {
                    lvi.Checked = false;
                    lvi.ForeColor = Color.FromArgb(150, 150, 150);
                }
                else
                    lvi.Checked = true;
                lvi.SubItems.Add(usr.ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                lvi.SubItems.Add(usr.Name);
                lvi.SubItems.Add(usr.Unique);
                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.WorkTypeInfo, emp.Work));
                lvi.SubItems.Add("");
                lsvData.Items.Add(lvi);


            }
            lsvData.SortColumn(1);

        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (!DateValidCheck())
                return;

            btnProcess.Enabled = false;

            string sPeriod1, sPeriod2;
            sPeriod1 = dtpStart.Value.ToString("yyyyMMdd");
            sPeriod2 = dtpEnd.Value.ToString("yyyyMMdd");

            // 근태 처리 프로세서 클레스 생성(필요 정보 전달)
            UWorkProc uwp = new UWorkProc();
            if (!uwp.SetProcResultEnv(sPeriod1, sPeriod2))
            {
                MessageBoxEx.Show(uwp.LastErrorMessage);
                return;
            }

            bool bResult = true;

            int nCount = lsvData.Items.Count;
            for (int i = 0; i < nCount; i++)
            {
                if (lsvData.Items[i].Checked)
                {
                    // 근태 처리 위한 사원 정보 획득
                    int nUID = 0;
                    if (!string.IsNullOrEmpty(lsvData.Items[i].SubItems[1].Text))
                        nUID = Convert.ToInt32(lsvData.Items[i].SubItems[1].Text);
                    User usr = SystemConfig.UserInfo.GetUser(nUID);
                    if (usr == null)
                    {
                        lsvData.Items[i].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDC_PROC_NO);
                        lsvData.Items[i].Checked = false;
                        bResult = false;
                        continue;
                    }

                    if (chkIgnoreModifiedRecord.Checked)
                    {
                        if (!DeleteTempWorkResult(usr.ID, sPeriod1, sPeriod2))
                        {
                            lsvData.Items[i].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDC_PROC_NO);
                            lsvData.Items[i].Checked = false;
                            bResult = false;
                            continue;
                        }
                    }

                    if (uwp.ProcResultOneEmploye(usr, chkIgnoreModifiedRecord.Checked))
                    {
                        lsvData.Items[i].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDC_PROC_OK);
                        lsvData.Items[i].Checked = false;
                    }
                    else
                    {
                        MessageBoxEx.Show(uwp.LastErrorMessage);
                        lsvData.Items[i].SubItems[5].Text = MultiLanguage.GetText(MultiLanUnique.TDC_PROC_NG);
                        bResult = false;
                    }

                    lsvData.Items[i].EnsureVisible();
                    lsvData.Items[i].Focused = true;
                }
                else
                {
                    lsvData.Items[i].SubItems[5].Text = "";
                }

                //if (i % 100 == 0)
                    Application.DoEvents();
            }

            if (bResult) // 작업 성공시 로컬 날짜 변경(로그온 관리범위가 전체이면 DB값도 변경)
            {
                DBFunction dbFunction = new DBFunction();
                dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TNA, LOG.DETAIL_PROC_EMPLOYEE, LOG.PROC_APPLY, "", sPeriod1 + sPeriod2);

                if (SystemConfig.RemoteConfig.WorkLastProc == null)
                    SystemConfig.RemoteConfig.WorkLastProc = new WorkLastProcConfig();

                SystemConfig.RemoteConfig.WorkLastProc.LastProcResultDate = sPeriod2;
                if (SystemConfig.LogonInfo.auth.mgrScope == 2 || SystemConfig.LogonInfo.uid == 0) // 관리범위 전체이면 DB 정보 변경
                {
                    SystemConfig.ServerConfig.TNA.wLastResultDate = sPeriod2;
                    byte retVal = SocketManager.UDBClient.dbRecordUpdate("wWorkConfig", 1, "",
                        "C_LastResultDate", UDBClient.DefColType.COL_CHAR, SystemConfig.ServerConfig.TNA.wLastResultDate, Common.GetLength(SystemConfig.ServerConfig.TNA.wLastResultDate));
                }

                m_isProc = true;

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PROCESS));

            }

            btnProcess.Enabled = true;
        }

        private bool DeleteTempWorkResult(int uid, string period1, string period2)
        {
            bool bResult = true;

            string strQ = string.Format("Delete from wTempWorkResult where L_UID = {0} and C_WorkDate >= '{1}' and C_WorkDate <= '{2}'", uid, period1, period2);
            byte retVal = SocketManager.UDBClient.dbExecuteQuery(strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                MessageBoxEx.Show("[D:wTempWorkResult] Fail to Delete temp record.!!!");
                bResult = false;
            }
            return bResult;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();

            if (m_isProc) this.DialogResult = System.Windows.Forms.DialogResult.OK;
            else
                this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private bool DateValidCheck()
        {
            if (lsvData.CheckedItems.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SELECT_USER));
                return false;
            }
            if (dtpEnd.Value > DateTime.Today)
            {
                dtpEnd.Focus();
                MessageBoxEx.Show(string.Format("{0} End Date > Current Date", MultiLanguage.GetText(MultiLanUnique.TDS_ERR_PERIOD)));
                return false;
            }
            if (dtpEnd.Value < dtpStart.Value)
            {
                dtpStart.Focus();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERR_PERIOD));
                return false;
            }
            TimeSpan tp = dtpEnd.Value - dtpStart.Value;
            if (tp.TotalDays > 31) // 한번에 1달(최대 31일)까지만 허용
            {
                dtpEnd.Focus();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_BIG_PERIOD_31));
                return false;
            }

            return true;
        }


    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.common.work;
using unis.datamodel;
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view.work
{
    public partial class ProcWorkSummaryFm : BasicStyle3Fm
    {
        public ProcWorkSummaryFm()
        {
            InitializeComponent();

            cbbWeek.Items.Clear();
            cbbWeek.Items.Add("1");
            cbbWeek.Items.Add("2");
            cbbWeek.Items.Add("3");
            cbbWeek.Items.Add("4");
            cbbWeek.Items.Add("5");

            if (SystemConfig.ServerConfig.TNA.sumPeriodType == 0)
            {
                lblWeek.Enabled = false;
                cbbWeek.Enabled = false;
            }
            else if (SystemConfig.ServerConfig.TNA.sumPeriodType == 1 || SystemConfig.ServerConfig.TNA.sumPeriodType == 2)
            {
                lblWeek.Enabled = true;
                cbbWeek.Enabled = true;
            }

            //dtpSum.Value = DateTime.Now;           
            //cbbWeek.SelectedIndex = 0;

            // 기준 날짜만 잡자 ==> 나머지는 Refresh에서 처리
            // 시작날짜 Setting ==> 마지막 처리일(로컬 날짜와 DB날짜 중 늦은것으로) 다음날
            string strDate = SystemConfig.RemoteConfig.WorkLastProc.LastProcSummDate;            
            int nWeek = SystemConfig.RemoteConfig.WorkLastProc.LastProcSummWeek;
            if (SystemConfig.LogonInfo.auth.mgrScope == 2 || SystemConfig.LogonInfo.uid == 0) // 관리범위 전체이면 DB 정보 변경
            {
                strDate = SystemConfig.ServerConfig.TNA.wLastSumDate;
                nWeek = SystemConfig.ServerConfig.TNA.wLastSumWeek;
            }
            if (string.IsNullOrEmpty(strDate)) strDate = "20000101";

            if (Convert.ToInt32(strDate) < Convert.ToInt32(string.IsNullOrEmpty(SystemConfig.ServerConfig.TNA.wLastSumDate) ? "20000101" : SystemConfig.ServerConfig.TNA.wLastSumDate))
            {
                strDate = SystemConfig.ServerConfig.TNA.wLastSumDate;
                nWeek = SystemConfig.ServerConfig.TNA.wLastSumWeek;
            }

            int yyyy = Convert.ToInt32(strDate.Substring(0, 4));
            int mm = Convert.ToInt32(strDate.Substring(4, 2));
            int dd = Convert.ToInt32(strDate.Substring(6, 2));


            try
            {
                dtpSum.Value = new DateTime(yyyy, mm, dd);
                dtpSum.Value = dtpSum.Value.AddDays(1);
            }
            catch
            {
            }

            // 집계 날짜에 따라 기간 셋팅 ==> 집계 단위에 따라 다르게 적용
            if (SystemConfig.ServerConfig.TNA.sumPeriodType == 1) // 1주단위 집계
            {
                nWeek += 1;
                if (nWeek > 5 || mm != dtpSum.Value.Month)  // 5주차 이후거나 1주차후 월이 달라지면 ==> 다음달 1주차로 이동
                {
                    nWeek = 1;
                }
                cbbWeek.SelectedIndex = nWeek - 1;
            }
            else if (SystemConfig.ServerConfig.TNA.sumPeriodType == 2) // 2주단위 집계
            {
                nWeek += 2;
                if (nWeek > 5 || mm != dtpSum.Value.Month)  // 5주차 이후거나 1주차후 월이 달라지면 ==> 다음달 1주차로 이동
                {
                    nWeek = 1;
                }
                cbbWeek.SelectedIndex = nWeek - 1;
            }
            else // 월간단위 집계
            {
                mm = mm + 1; // 최종 처리 다음 달 시작을을 기준으로함.                
                if (mm > 12)
                {
                    yyyy += 1;
                    mm = 1;
                } // 12월은 다음해 1월로
                //int dd = SystemConfig.ServerConfig.TNA.sumStartDay;                    

                if (SystemConfig.ServerConfig.TNA.sumStartDay < 1)
                    SystemConfig.ServerConfig.TNA.sumStartDay = 1;
                dtpSum.Value = new DateTime(yyyy, mm, SystemConfig.ServerConfig.TNA.sumStartDay, 0, 0, 0);
            }

            RefreshData();
            RefreshSummaryPeriod(); // 기간 Refresh
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_PROC_WORK_SUMMARY);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_PROCWORKSUMMARY);

            grbSetPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_PERIOD);
            btnProcess.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PROCESS);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);
            lblFromTo.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);
            //GetDlgItem(IDC_ST_SELECT)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDC_SELECT_EMPLOYE));
            chkIgnoreModifiedRecord.Text = MultiLanguage.GetText(MultiLanUnique.TDC_IGNORE_MODIFY);
            //GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDC_RESET_COLUMN2));
            lblSumDate.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SUMMARY_DATE);
            lblWeek.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WEEK);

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
        }

        void RefreshSummaryPeriod()
        {
            // 기준 일자 변경시 마다 처리함.
            int yy = dtpSum.Value.Year;
            int mm = dtpSum.Value.Month;
            //int dd = dtpSum.Value.Day;

            WorkUtil wUtil = new WorkUtil();
            // 집계 날짜에 따라 기간 셋팅 ==> 집계 단위에 따라 다르게 적용
            if (SystemConfig.ServerConfig.TNA.sumPeriodType == 1) // 1주단위 집계
            {
                // 해당월 해당주차 요일의 날짜 찾기
                dtpStart.Value = wUtil.GetDateWithDayOfWeek(yy, mm, cbbWeek.SelectedIndex + 1, SystemConfig.ServerConfig.TNA.sumStartDay);
                dtpEnd.Value = dtpStart.Value.AddDays(6);
            }
            else if (SystemConfig.ServerConfig.TNA.sumPeriodType == 2) // 2주단위 집계
            {
                // 해당월 해당주차 요일의 날짜 찾기
                dtpStart.Value = wUtil.GetDateWithDayOfWeek(yy, mm, cbbWeek.SelectedIndex + 1, SystemConfig.ServerConfig.TNA.sumStartDay);
                dtpEnd.Value = dtpStart.Value.AddDays(13);
            }
            else // 월간단위 집계
            {
                dtpStart.Value = new DateTime(yy, mm, SystemConfig.ServerConfig.TNA.sumStartDay); // 시작일은 해당월 집계 시작일 부터
                mm = mm + 1;		// 종료일은 다음달 집계 시작일 하루전까지
                if (mm > 12) { yy += 1; mm = 1; }
                dtpEnd.Value = new DateTime(yy, mm, SystemConfig.ServerConfig.TNA.sumStartDay);
                dtpEnd.Value = dtpEnd.Value.AddDays(-1); // 다음달 시작일 하루 전으로 이동
            }
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (lsvData.CheckedItems.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SELECT_USER));
                return;
            }

            string sPeriod1, sPeriod2;
            sPeriod1 = dtpStart.Value.ToString("yyyyMMdd");
            sPeriod2 = dtpEnd.Value.ToString("yyyyMMdd");
            if (dtpEnd.Value < dtpStart.Value || dtpEnd.Value > DateTime.Today)
            {
                dtpStart.Focus();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERR_PERIOD));
                return;
            }

            string strDate;
            if (SystemConfig.ServerConfig.TNA.sumPeriodType == 0) // 월간 집계
                strDate = string.Format("{0}99", dtpSum.Value.ToString("yyyyMM"));
            else // 주단위 집계
                strDate = string.Format("{0}9{1}", dtpSum.Value.ToString("yyyyMM"), cbbWeek.SelectedIndex + 1);

            // 근태 처리 프로세서 클레스 생성(필요 정보 전달)
            UWorkProc uwp = new UWorkProc();
            if (!uwp.SetProcSummaryEnv(sPeriod1, sPeriod2))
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
                        //bResult = false;
                        continue;
                    }

                    if (uwp.ProcSummaryOneEmploye(usr, strDate, chkIgnoreModifiedRecord.Checked))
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
            }

            if (bResult) // 작업 성공시 로컬 날짜 변경(로그온 관리범위가 전체이면 DB값도 변경)
            {
                DBFunction dbFunction = new DBFunction();
                dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TNA, LOG.DETAIL_PROC_SUMMARY, LOG.PROC_APPLY, "", sPeriod1 + sPeriod2);

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS), "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (SystemConfig.RemoteConfig.WorkLastProc == null)
                    SystemConfig.RemoteConfig.WorkLastProc = new WorkLastProcConfig();

                SystemConfig.RemoteConfig.WorkLastProc.LastProcSummDate = sPeriod2;
                SystemConfig.RemoteConfig.WorkLastProc.LastProcSummWeek = cbbWeek.SelectedIndex + 1;
                if (SystemConfig.LogonInfo.auth.mgrScope == 2 || SystemConfig.LogonInfo.uid == 0) // 관리범위 전체이면 DB 정보 변경
                {
                    SystemConfig.ServerConfig.TNA.wLastSumDate = sPeriod2;
                    byte retVal = SocketManager.UDBClient.dbRecordUpdate("wWorkConfig", 2, "",
                        "C_LastSumDate", UDBClient.DefColType.COL_CHAR, SystemConfig.ServerConfig.TNA.wLastSumDate, Common.GetLength(SystemConfig.ServerConfig.TNA.wLastResultDate),
                        "L_LastSumWeek", UDBClient.DefColType.COL_LONG, SystemConfig.ServerConfig.TNA.wLastSumWeek, Common.GetLength(SystemConfig.ServerConfig.TNA.wLastSumWeek)
                        );
                }
            }
            else
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PROCESS));
            }
        }

        private void dtpSum_ValueChanged(object sender, EventArgs e)
        {
            RefreshSummaryPeriod();
        }

        private void cbbWeek_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshSummaryPeriod();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }







    }
}

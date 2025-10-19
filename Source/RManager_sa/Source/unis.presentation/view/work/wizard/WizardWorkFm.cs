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

namespace unis.presentation.view.work.wizard
{
    public partial class WizardWorkFm : BasicStyleFm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        ucSetBasicTime m_basicTime;
        ucSetExpansionTime m_exTime;
        ucSpecificTime m_specific;
        ucSetSchedule m_schedule;
        ucFinish m_finish;
        Control[] m_pages;

        SelectedPageIndex m_pageIndex;
        enum SelectedPageIndex : int
        {
            SetBasicTime = 0,
            SetExTime,
            SetSpecific,
            SetSchedule,
            Finish
        }

        WorkSetInfo m_workinfo;
        WorkSet m_workSet;

        WorkUtil wUtil = new WorkUtil();

        public WizardWorkFm()
        {
            InitializeComponent();

            m_basicTime = new ucSetBasicTime();
            m_exTime = new ucSetExpansionTime();
            m_specific = new ucSpecificTime();
            m_specific.onRegistry += m_specific_onRegistry;
            m_schedule = new ucSetSchedule();
            m_finish = new ucFinish();

            m_workinfo = new WorkSetInfo();
            m_workSet = new WorkSet();

            m_pages = new Control[5] { m_basicTime, m_exTime, m_specific, m_schedule, m_finish };
            for (int i = 0; i < m_pages.Length; i++)
            {
                m_pages[i].Hide();
                m_pages[i].Dock = DockStyle.Fill;
                pnlPage.Controls.Add(m_pages[i]);
            }
            m_pageIndex = 0;
            showPage(0);

            btnBefore.Enabled = false;

            m_basicTime.InitData();
            m_exTime.InitData();
            m_finish.InitData();
        }

        void m_specific_onRegistry(string code, string name, int authMode)
        {
            m_workSet.Code = code;
            m_workSet.Name = name;
            m_workSet.AuthMode = authMode;
            m_workinfo.Add(m_workSet);

            int nindex = (int)m_pageIndex;
            hidePage(nindex);
            showPage(0);
            m_pageIndex = 0;

            m_workSet = new WorkSet();
            m_basicTime.InitData();
            m_exTime.InitData();
            m_specific.InitData();
            m_schedule.InitData();
            m_finish.InitData();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_WIZARD_TNA);

            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CANCEL);
            btnBefore.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PREV);
            btnNext.Text = MultiLanguage.GetText(MultiLanUnique.TDC_NEXT);
            btnFinish.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINISH);

            lblTree1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_BASICTIME);
            lblTree2.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_WORKTIME);
            lblTree3.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INPUTINFO);
            lblTree4.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_SCHEDULE);
            lblTree5.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINISH);

            lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SELECT_ACCTERMINAL);
            lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_STEP1);

            m_basicTime.InitControlText();
            m_exTime.InitControlText();
            m_specific.InitControlText();
            m_schedule.InitControlText();
            m_finish.InitControlText();
        }

        public override void InitFont()
        {
            base.InitFont();

            btnBefore.Font = Font;
            btnNext.Font = Font;
            btnFinish.Font = Font;
            btnCancel.Font = Font;

            m_basicTime.InitFont(base.Font);
            m_exTime.InitFont(base.Font);
            m_specific.InitFont(base.Font);
            m_schedule.InitFont(base.Font);
            m_finish.InitFont(base.Font);

        }

        void showPage(int i)
        {
            if (i > m_pages.Length || i < 0)
                throw new ArgumentOutOfRangeException();

            m_pageIndex = (SelectedPageIndex)i;
            m_pages[i].Show();
        }

        void hidePage(int i)
        {
            if (i > m_pages.Length || i < 0)
                throw new ArgumentOutOfRangeException();

            m_pages[i].Hide();
        }

        private void btnBefore_Click(object sender, EventArgs e)
        {
            int nindex = (int)m_pageIndex;
            hidePage(nindex);
            nindex--;
            showPage(nindex);
            m_pageIndex = (SelectedPageIndex)nindex;
            UpdateMessage();
            switch (m_pageIndex)
            {
                case SelectedPageIndex.SetBasicTime:
                    {
                        btnBefore.Enabled = false;

                    }
                    break;
                case SelectedPageIndex.SetExTime:
                    {
                        m_workinfo.Remove(m_workSet.Code);  // RQA:Unis_0168  by cider 
                    }
                    break;
                case SelectedPageIndex.SetSpecific:
                    {
                        
                    }
                    break;
                case SelectedPageIndex.SetSchedule:
                    {
                        btnBefore.Enabled = false;
                        btnFinish.Visible = false;
                        btnNext.Enabled = true;
                    }
                    break;

            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            string str = "";

            switch (m_pageIndex)
            {
                case SelectedPageIndex.SetBasicTime:
                    {
                        int nStart = Convert.ToInt32(m_basicTime.tsStart.Time.Replace(":", "").Replace("-", "").Replace("+", ""));
                        int nEnd = Convert.ToInt32(m_basicTime.tsEnd.Time.Replace(":", "").Replace("-", "").Replace("+", ""));

                        if (nStart < 1 && nEnd < 1 && !m_basicTime.tsEnd.Time.Contains('+'))
                        {
                            //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALIDSETTIME), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            str = string.Format("[{0}] : {1} \n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_RANGE_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE1));
                            MessageBoxEx.Show(str);
                            return;
                        }
                        else if (nStart > nEnd && !m_basicTime.tsEnd.Time.Contains('+'))
                        {
                            //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALIDSETTIME), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            str = string.Format("[{0}] : {1}", MultiLanguage.GetText(MultiLanUnique.TDC_RANGE_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME));
                            MessageBoxEx.Show(str);
                            return;
                        }
                        else if (nStart > 2400 || nEnd > 2400)
                        {
                            str = string.Format("[{0}] : {1}", MultiLanguage.GetText(MultiLanUnique.TDC_RANGE_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME));
                            MessageBoxEx.Show(str);
                            return;
                        }

                    }
                    break;
                case SelectedPageIndex.SetExTime:
                    {
                        int nBasicStart = wUtil.ConvDHHMMtoMinute(m_basicTime.tsStart.Time);
                        int nBasicEnd = wUtil.ConvDHHMMtoMinute(m_basicTime.tsEnd.Time);


                        if (m_exTime.chkTimeBeforeShift.Checked)
                        {
                            m_workSet.IsWorkTime2 = true;

                            int nStart = wUtil.ConvDHHMMtoMinute(m_exTime.tsTimeBeforeShift1.Time);
                            int nEnd = wUtil.ConvDHHMMtoMinute(m_exTime.tsTimeBeforeShift2.Time);

                            if (nStart < 1 && nEnd < 1)
                            {
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALIDSETTIME), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            else if (nStart > nEnd)
                            {
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALIDSETTIME), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            if (nBasicStart < nEnd)
                            {
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALIDSETTIME), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                        if (m_exTime.chkOvertime.Checked)
                        {
                            m_workSet.IsWorkTime3 = true;

                            int nStart = wUtil.ConvDHHMMtoMinute(m_exTime.tsOvertime1.Time);
                            int nEnd = wUtil.ConvDHHMMtoMinute(m_exTime.tsOvertime2.Time);

                            if (nStart < 1 && nEnd < 1)
                            {
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALIDSETTIME), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            else if (nStart > nEnd)
                            {
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALIDSETTIME), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            if (nBasicEnd > nStart)
                            {
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALIDSETTIME), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                        if (m_exTime.chkNightShift.Checked)
                        {
                            m_workSet.IsWorkTime4 = true;

                            int nStart = wUtil.ConvDHHMMtoMinute(m_exTime.tsNightShift1.Time);
                            int nEnd = wUtil.ConvDHHMMtoMinute(m_exTime.tsNightShift2.Time);

                            if (nStart < 1 && nEnd < 1)
                            {
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALIDSETTIME), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            else if (nStart > nEnd)
                            {
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALIDSETTIME), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            if (m_exTime.chkOvertime.Checked)
                            {
                                int nOvertimeEnd = wUtil.ConvDHHMMtoMinute(m_exTime.tsOvertime2.Time);
                                if (nOvertimeEnd > nStart)
                                {
                                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALIDSETTIME), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }
                        }
                        if (m_exTime.chkOffDay.Checked)
                        {
                            m_workSet.IsWorkTime5 = true;

                            int nStart = wUtil.ConvDHHMMtoMinute(m_exTime.tsOvertime1.Time);
                            int nEnd = wUtil.ConvDHHMMtoMinute(m_exTime.tsOvertime2.Time);

                            if (nStart < 1 && nEnd < 1)
                            {
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALIDSETTIME), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            else if (nStart > nEnd)
                            {
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INVALIDSETTIME), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                    }
                    break;
                case SelectedPageIndex.SetSpecific:
                    {
                        if (string.IsNullOrEmpty(m_specific.txtCode.Text) || m_specific.txtCode.Text.Length < 2)
                        {
                            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            m_specific.txtCode.Focus();
                            return;
                        }
                        if (m_workinfo.Contains(m_specific.txtCode.Text) || SystemConfig.WorkShiftInfo.Contains(m_specific.txtCode.Text))
                        {
                            //MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CODE), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            //m_specific.txtCode.Focus();  RQA:Unis_0168  by cider 
                            //return;
                        }
                        if (string.IsNullOrEmpty(m_specific.txtName.Text))
                        {
                            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ENTER_WORKNAME), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            m_specific.txtName.Focus();
                            return;
                        }
                        if (m_specific.cbbInoutMode.SelectedIndex < 0)
                        {
                            return;
                        }
                    }
                    break;
                case SelectedPageIndex.SetSchedule:
                    {
                        int nItem;
                        int nCount = m_schedule.lsvSchedule.Items.Count;

                        // 직접 입력부 체크   
                        //string dayShiftCode;                     
                        //for (nItem = 0; nItem < nCount; nItem++)
                        //{
                        //    str = m_schedule.lsvSchedule.Items[nItem].SubItems[3].Text;
                        //    if (!string.IsNullOrEmpty(str)) // 직접 입력 있음
                        //    {
                        //        if (!Common.IsRightCode(str, 2)) // 근무코드 체크
                        //        {
                        //            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_SHIFT));
                        //            m_schedule.lsvSchedule.Focus();
                        //            m_schedule.lsvSchedule.Items[nItem].Selected = true;
                        //            return ;
                        //        }
                        //        // 직접입력 리스트에 적용
                        //        dayShiftCode = Common.GetCodeNameString(SystemConfig.WorkShiftInfo, str);
                        //        if (dayShiftCode == "")
                        //        {
                        //            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_SHIFT));
                        //            m_schedule.lsvSchedule.Focus();
                        //            m_schedule.lsvSchedule.Items[nItem].Selected = true;
                        //            return ;
                        //        }
                        //        m_schedule.lsvSchedule.Items[nItem].SubItems[2].Text = dayShiftCode;
                        //        m_schedule.lsvSchedule.Items[nItem].SubItems[3].Text = "";
                        //    }
                        //}

                        // 리스트의 근무 코드 생성
                        for (nItem = 0; nItem < nCount; nItem++)
                        {
                            str = m_schedule.lsvSchedule.Items[nItem].SubItems[2].Text;
                            if (str.Length < 2 || str.Remove(2) == "**")
                            {
                                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_SHIFT));
                                m_schedule.lsvSchedule.Focus();
                                m_schedule.lsvSchedule.Items[nItem].Selected = true;
                                return;
                            }
                            m_workinfo.WD.ShiftCode = m_workinfo.WD.ShiftCode + str.Remove(2);
                        }

                    }
                    break;
                case SelectedPageIndex.Finish:
                    {
                    }
                    break;
            }

            int nindex = (int)m_pageIndex;
            hidePage(nindex);
            nindex++;
            showPage(nindex);
            m_pageIndex = (SelectedPageIndex)nindex;
            UpdateMessage();
            switch (m_pageIndex)
            {
                case SelectedPageIndex.SetBasicTime:
                    {

                    }
                    break;
                case SelectedPageIndex.SetExTime:
                    {
                        // 기본 근무 
                        m_workSet.WorkTime1[0] = m_basicTime.tsStart.Time;
                        m_workSet.WorkTime1[1] = m_basicTime.tsEnd.Time;

                        btnBefore.Enabled = true;
                    }
                    break;
                case SelectedPageIndex.SetSpecific:
                    {
                        // 조기 근무
                        if (m_exTime.chkTimeBeforeShift.Checked)
                        {
                            m_workSet.WorkTime2[0] = m_exTime.tsTimeBeforeShift1.Time;
                            m_workSet.WorkTime2[1] = m_exTime.tsTimeBeforeShift2.Time;
                        }
                        // 연장 근무
                        if (m_exTime.chkOvertime.Checked)
                        {
                            m_workSet.WorkTime3[0] = m_exTime.tsOvertime1.Time;
                            m_workSet.WorkTime3[1] = m_exTime.tsOvertime2.Time;
                        }
                        // 야간 근무
                        if (m_exTime.chkNightShift.Checked)
                        {
                            m_workSet.WorkTime4[0] = m_exTime.tsNightShift1.Time;
                            m_workSet.WorkTime4[1] = m_exTime.tsNightShift2.Time;
                        }
                        // 휴일 근무
                        if (m_exTime.chkOffDay.Checked)
                        {
                            m_workSet.WorkTime5[0] = m_exTime.tsOffDay1.Time;
                            m_workSet.WorkTime5[1] = m_exTime.tsOffDay2.Time;
                        }

                        m_specific.SetWorkInfo(m_workinfo, m_workinfo.Count + 1);

                    }
                    break;
                case SelectedPageIndex.SetSchedule:
                    {
                        btnBefore.Enabled = true; // false;  RQA:Unis_0168  by cider

                        m_workSet.Code = m_specific.txtCode.Text;
                        m_workSet.Name = m_specific.txtName.Text;
                        m_workSet.AuthMode = m_specific.cbbInoutMode.SelectedIndex;
                        m_workinfo.Add(m_workSet);

                        m_schedule.SetData(m_workinfo);
                    }
                    break;
                case SelectedPageIndex.Finish:
                    {
                        btnBefore.Enabled = true;
                        btnNext.Enabled = false;
                        btnFinish.Visible = true;
                    }
                    break;
                default:
                    break;
            }
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(m_finish.txtCode.Text) || m_finish.txtCode.Text.Length < 4)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                m_finish.txtCode.Focus();
                return;
            }
            if (SystemConfig.WorkTypeInfo.Contains(m_finish.txtCode.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CODE), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                m_finish.txtCode.Focus();
                return;
            }
            if (string.IsNullOrEmpty(m_finish.txtName.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ENTER_WORKNAME), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                m_finish.txtName.Focus();
                return;
            }

            // 근무 시간 등록
            if (!RegWorkShift())
            {
                return;
            }
            // 근무 형태 등록
            if (!RegistWorkType())
            {
                return;
            }

            if (m_finish.chkSetEmp.Checked)
            {
                MainControl.ChangeView(MainClassType.SubMenu, SubClassType.UserBatch);

                //SetEmployeeWorkFm dlg = new SetEmployeeWorkFm();
                //dlg.ShowDialog(this);
            }
            if (m_finish.chkRegPay.Checked)
            {
                RegPayMoneyFm dlg = new RegPayMoneyFm();
                dlg.ShowDialog(this);
            }

            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_REGIST), "", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void UpdateMessage()
        {
            Font fnt = new Font(this.Font, FontStyle.Bold);
            lblTree1.Font = base.Font;
            lblTree2.Font = base.Font;
            lblTree3.Font = base.Font;
            lblTree4.Font = base.Font;

            if (m_pageIndex == 0)
            {
                this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step5_1;
                lblTree1.Font = fnt;
                lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_BASICTIME);
                lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_STEP1);
            }
            else if (m_pageIndex == SelectedPageIndex.SetExTime)
            {
                this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step5_2;
                lblTree2.Font = fnt;
                lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_WORKTIME);
                lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_STEP2);
            }
            else if (m_pageIndex == SelectedPageIndex.SetSpecific)
            {
                this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step5_3;
                lblTree3.Font = fnt;
                lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INPUTINFO);
                lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_STEP3);
            }
            else if (m_pageIndex == SelectedPageIndex.SetSchedule)
            {
                this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step5_4;
                lblTree4.Font = fnt;
                lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_SCHEDULE);
                lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_STEP4);
            }
            else if (m_pageIndex == SelectedPageIndex.Finish)
            {
                this.pnlStatus.BackgroundImage = global::unis.presentation.Properties.Resources.step5_5;
                lblTree4.Font = fnt;
                lblHeadTitle.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FINISH);
                lblMsg.Text = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_STEP5);
            }
        }

        private bool RegWorkShift()
        {
            foreach (WorkSet item in m_workinfo.Gets())
            {
                ShiftData sd = GetShiftData(item);

                int l_size = 4;
                byte retVal = SocketManager.UDBClient.dbRecordWrite("wWorkShift", 83,
                            "C_Code", UDBClient.DefColType.COL_VCHAR, item.Code, Common.GetLength(item.Code),
                            "C_Name", UDBClient.DefColType.COL_VCHAR, item.Name, Common.GetLength(item.Name),
                            "L_InOutMode", UDBClient.DefColType.COL_LONG, sd.InOutMode, l_size,
                            "L_RangeTime1", UDBClient.DefColType.COL_LONG, sd.RangeTime1, l_size,
                            "L_RangeTime2", UDBClient.DefColType.COL_LONG, sd.RangeTime2, l_size,
                            "L_IgnoreAbsent", UDBClient.DefColType.COL_LONG, sd.IgnoreAbsent, l_size,
                            "L_MultiRange", UDBClient.DefColType.COL_LONG, sd.MultiRange, l_size,
                            "L_LateTime", UDBClient.DefColType.COL_LONG, sd.LateTime, l_size,
                            "L_LackTime", UDBClient.DefColType.COL_LONG, sd.LackTime, l_size,
                            "L_AutoInTime", UDBClient.DefColType.COL_LONG, sd.AutoInTime, l_size,
                            "L_AutoOutTime", UDBClient.DefColType.COL_LONG, sd.AutoOutTime, l_size,
                            "L_Range1TM1", UDBClient.DefColType.COL_LONG, sd.Range1TM1, l_size,
                            "L_Range1TM2", UDBClient.DefColType.COL_LONG, sd.Range1TM2, l_size,
                            "L_Range2TM1", UDBClient.DefColType.COL_LONG, sd.Range2TM1, l_size,
                            "L_Range2TM2", UDBClient.DefColType.COL_LONG, sd.Range2TM2, l_size,
                            "L_Range3TM1", UDBClient.DefColType.COL_LONG, sd.Range3TM1, l_size,
                            "L_Range3TM2", UDBClient.DefColType.COL_LONG, sd.Range3TM2, l_size,
                            "L_Range4TM1", UDBClient.DefColType.COL_LONG, sd.Range4TM1, l_size,
                            "L_Range4TM2", UDBClient.DefColType.COL_LONG, sd.Range4TM2, l_size,
                            "L_ExceptExit", UDBClient.DefColType.COL_LONG, sd.ExceptExit, l_size,
                            "L_ExceptRtnMode", UDBClient.DefColType.COL_LONG, sd.ExceptRtnMode, l_size,
                            "L_ExceptOut", UDBClient.DefColType.COL_LONG, sd.ExceptOut, l_size,
                            "L_ExceptInMode", UDBClient.DefColType.COL_LONG, sd.ExceptInMode, l_size,
                            "L_Except1TM1", UDBClient.DefColType.COL_LONG, sd.Except1TM1, l_size,
                            "L_Except1TM2", UDBClient.DefColType.COL_LONG, sd.Except1TM2, l_size,
                            "L_Except2TM1", UDBClient.DefColType.COL_LONG, sd.Except2TM1, l_size,
                            "L_Except2TM2", UDBClient.DefColType.COL_LONG, sd.Except2TM2, l_size,
                            "L_Except3TM1", UDBClient.DefColType.COL_LONG, sd.Except3TM1, l_size,
                            "L_Except3TM2", UDBClient.DefColType.COL_LONG, sd.Except3TM2, l_size,
                            "L_Except4TM1", UDBClient.DefColType.COL_LONG, sd.Except4TM1, l_size,
                            "L_Except4TM2", UDBClient.DefColType.COL_LONG, sd.Except4TM2, l_size,
                            "L_Except5TM1", UDBClient.DefColType.COL_LONG, sd.Except5TM1, l_size,
                            "L_Except5TM2", UDBClient.DefColType.COL_LONG, sd.Except5TM2, l_size,
                            "L_SF1Work", UDBClient.DefColType.COL_LONG, sd.SF1.Work, l_size,
                            "L_SF1Type", UDBClient.DefColType.COL_LONG, sd.SF1.Type, l_size,
                            "L_SF1Time1", UDBClient.DefColType.COL_LONG, sd.SF1.Time1, l_size,
                            "L_SF1Time2", UDBClient.DefColType.COL_LONG, sd.SF1.Time2, l_size,
                            "L_SF1Range", UDBClient.DefColType.COL_LONG, sd.SF1.Range, l_size,
                            "L_SF1AutoOut", UDBClient.DefColType.COL_LONG, sd.SF1.AutoOut, l_size,
                            "L_SF1Unit", UDBClient.DefColType.COL_LONG, sd.SF1.Unit, l_size,
                            "L_SF1Min", UDBClient.DefColType.COL_LONG, sd.SF1.Min, l_size,
                            "L_SF1Max", UDBClient.DefColType.COL_LONG, sd.SF1.Max, l_size,
                            "L_SF1Rate", UDBClient.DefColType.COL_LONG, sd.SF1.Rate, l_size,
                            "L_SF2Work", UDBClient.DefColType.COL_LONG, sd.SF2.Work, l_size,
                            "L_SF2Type", UDBClient.DefColType.COL_LONG, sd.SF2.Type, l_size,
                            "L_SF2Time1", UDBClient.DefColType.COL_LONG, sd.SF2.Time1, l_size,
                            "L_SF2Time2", UDBClient.DefColType.COL_LONG, sd.SF2.Time2, l_size,
                            "L_SF2Range", UDBClient.DefColType.COL_LONG, sd.SF2.Range, l_size,
                            "L_SF2AutoOut", UDBClient.DefColType.COL_LONG, sd.SF2.AutoOut, l_size,
                            "L_SF2Unit", UDBClient.DefColType.COL_LONG, sd.SF2.Unit, l_size,
                            "L_SF2Min", UDBClient.DefColType.COL_LONG, sd.SF2.Min, l_size,
                            "L_SF2Max", UDBClient.DefColType.COL_LONG, sd.SF2.Max, l_size,
                            "L_SF2Rate", UDBClient.DefColType.COL_LONG, sd.SF2.Rate, l_size,
                            "L_SF3Work", UDBClient.DefColType.COL_LONG, sd.SF3.Work, l_size,
                            "L_SF3Type", UDBClient.DefColType.COL_LONG, sd.SF3.Type, l_size,
                            "L_SF3Time1", UDBClient.DefColType.COL_LONG, sd.SF3.Time1, l_size,
                            "L_SF3Time2", UDBClient.DefColType.COL_LONG, sd.SF3.Time2, l_size,
                            "L_SF3Range", UDBClient.DefColType.COL_LONG, sd.SF3.Range, l_size,
                            "L_SF3AutoOut", UDBClient.DefColType.COL_LONG, sd.SF3.AutoOut, l_size,
                            "L_SF3Unit", UDBClient.DefColType.COL_LONG, sd.SF3.Unit, l_size,
                            "L_SF3Min", UDBClient.DefColType.COL_LONG, sd.SF3.Min, l_size,
                            "L_SF3Max", UDBClient.DefColType.COL_LONG, sd.SF3.Max, l_size,
                            "L_SF3Rate", UDBClient.DefColType.COL_LONG, sd.SF3.Rate, l_size,
                            "L_SF4Work", UDBClient.DefColType.COL_LONG, sd.SF4.Work, l_size,
                            "L_SF4Type", UDBClient.DefColType.COL_LONG, sd.SF4.Type, l_size,
                            "L_SF4Time1", UDBClient.DefColType.COL_LONG, sd.SF4.Time1, l_size,
                            "L_SF4Time2", UDBClient.DefColType.COL_LONG, sd.SF4.Time2, l_size,
                            "L_SF4Range", UDBClient.DefColType.COL_LONG, sd.SF4.Range, l_size,
                            "L_SF4AutoOut", UDBClient.DefColType.COL_LONG, sd.SF4.AutoOut, l_size,
                            "L_SF4Unit", UDBClient.DefColType.COL_LONG, sd.SF4.Unit, l_size,
                            "L_SF4Min", UDBClient.DefColType.COL_LONG, sd.SF4.Min, l_size,
                            "L_SF4Max", UDBClient.DefColType.COL_LONG, sd.SF4.Max, l_size,
                            "L_SF4Rate", UDBClient.DefColType.COL_LONG, sd.SF4.Rate, l_size,
                            "L_SF5Work", UDBClient.DefColType.COL_LONG, sd.SF5.Work, l_size,
                            "L_SF5Type", UDBClient.DefColType.COL_LONG, sd.SF5.Type, l_size,
                            "L_SF5Time1", UDBClient.DefColType.COL_LONG, sd.SF5.Time1, l_size,
                            "L_SF5Time2", UDBClient.DefColType.COL_LONG, sd.SF5.Time2, l_size,
                            "L_SF5Range", UDBClient.DefColType.COL_LONG, sd.SF5.Range, l_size,
                            "L_SF5AutoOut", UDBClient.DefColType.COL_LONG, sd.SF5.AutoOut, l_size,
                            "L_SF5Unit", UDBClient.DefColType.COL_LONG, sd.SF5.Unit, l_size,
                            "L_SF5Min", UDBClient.DefColType.COL_LONG, sd.SF5.Min, l_size,
                            "L_SF5Max", UDBClient.DefColType.COL_LONG, sd.SF5.Max, l_size,
                            "L_SF5Rate", UDBClient.DefColType.COL_LONG, sd.SF5.Rate, l_size);

                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    DBFunction dbFunction = new DBFunction();
                    dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TNA, LOG.DETAIL_SHIFTCONFIG, LOG.PROC_INSERT, item.Code);

                    CodeName cn = new CodeName();
                    cn.Code = item.Code;
                    cn.Name = item.Name;
                    cn.ExInfo = sd;
                    SystemConfig.WorkShiftInfo.Add(cn);

                    SocketFunction sockFunction = new SocketFunction();
                    sockFunction.BroadcastClientModify(JOB.CLASS_SHIFT, JOB.PROC_INSERT, item.Code, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                }
                else
                {
                    log.Error("[W:wWorkShift] Fail to Regist Shift");
                    return false;
                }
            }

            return true;
        }

        private bool RegistWorkType()
        {
            if (!GetWorkTypeValue()) return false;

            int l_shift = Common.GetLength(m_workinfo.WD.ShiftCode);
            int l_holicode = 4; int l_holishift = 2;
            int l_date = 8; // YYYYMMDD
            int l_size = 4;

            string strCode = m_finish.txtCode.Text;
            string strName = m_finish.txtName.Text;

            byte retVal = SocketManager.UDBClient.dbRecordWrite("tWorkType", 97,
                    "C_Code", UDBClient.DefColType.COL_VCHAR, strCode, Common.GetLength(strCode),
                    "C_Name", UDBClient.DefColType.COL_VCHAR, strName, Common.GetLength(strName),
                    "C_BasicDay", UDBClient.DefColType.COL_CHAR, m_workinfo.WD.BasicDay, l_date,
                    "L_SpinCount", UDBClient.DefColType.COL_LONG, m_workinfo.WD.SpinCount, l_size,
                    "C_ShiftCode", UDBClient.DefColType.COL_VCHAR, m_workinfo.WD.ShiftCode, l_shift,
                    "C_HoliCode", UDBClient.DefColType.COL_CHAR, m_workinfo.WD.HoliCode, l_holicode,
                    "C_HoliShift", UDBClient.DefColType.COL_CHAR, m_workinfo.WD.HoliShift, l_holishift,
                    "L_WT1Unit", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT1.Unit, l_size,
                    "L_WT1AddTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT1.AddTime, l_size,
                    "L_WT1AddCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT1.AddCondi, l_size,
                    "L_WT1DelTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT1.DelTime, l_size,
                    "L_WT1DelCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT1.DelCondi, l_size,
                    "L_WT1Min", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT1.Min, l_size,
                    "L_WT1Max", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT1.Max, l_size,
                    "L_WT1Rate", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT1.Rate, l_size,
                    "L_ST1AddTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST1.AddTime, l_size,
                    "L_ST1AddCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST1.AddCondi, l_size,
                    "L_ST1DelTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST1.DelTime, l_size,
                    "L_ST1DelCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST1.DelCondi, l_size,
                    "L_ST1Min", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST1.Min, l_size,
                    "L_ST1Max", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST1.Max, l_size,
                    "L_ST1Trans", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST1.Trans, l_size,
                    "L_WT2Unit", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT2.Unit, l_size,
                    "L_WT2AddTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT2.AddTime, l_size,
                    "L_WT2AddCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT2.AddCondi, l_size,
                    "L_WT2DelTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT2.DelTime, l_size,
                    "L_WT2DelCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT2.DelCondi, l_size,
                    "L_WT2Min", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT2.Min, l_size,
                    "L_WT2Max", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT2.Max, l_size,
                    "L_WT2Rate", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT2.Rate, l_size,
                    "L_ST2AddTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST2.AddTime, l_size,
                    "L_ST2AddCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST2.AddCondi, l_size,
                    "L_ST2DelTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST2.DelTime, l_size,
                    "L_ST2DelCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST2.DelCondi, l_size,
                    "L_ST2Min", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST2.Min, l_size,
                    "L_ST2Max", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST2.Max, l_size,
                    "L_ST2Trans", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST2.Trans, l_size,
                    "L_WT3Unit", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT3.Unit, l_size,
                    "L_WT3AddTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT3.AddTime, l_size,
                    "L_WT3AddCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT3.AddCondi, l_size,
                    "L_WT3DelTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT3.DelTime, l_size,
                    "L_WT3DelCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT3.DelCondi, l_size,
                    "L_WT3Min", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT3.Min, l_size,
                    "L_WT3Max", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT3.Max, l_size,
                    "L_WT3Rate", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT3.Rate, l_size,
                    "L_ST3AddTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST3.AddTime, l_size,
                    "L_ST3AddCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST3.AddCondi, l_size,
                    "L_ST3DelTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST3.DelTime, l_size,
                    "L_ST3DelCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST3.DelCondi, l_size,
                    "L_ST3Min", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST3.Min, l_size,
                    "L_ST3Max", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST3.Max, l_size,
                    "L_ST3Trans", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST3.Trans, l_size,
                    "L_WT4Unit", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT4.Unit, l_size,
                    "L_WT4AddTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT4.AddTime, l_size,
                    "L_WT4AddCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT4.AddCondi, l_size,
                    "L_WT4DelTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT4.DelTime, l_size,
                    "L_WT4DelCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT4.DelCondi, l_size,
                    "L_WT4Min", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT4.Min, l_size,
                    "L_WT4Max", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT4.Max, l_size,
                    "L_WT4Rate", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT4.Rate, l_size,
                    "L_ST4AddTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST4.AddTime, l_size,
                    "L_ST4AddCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST4.AddCondi, l_size,
                    "L_ST4DelTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST4.DelTime, l_size,
                    "L_ST4DelCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST4.DelCondi, l_size,
                    "L_ST4Min", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST4.Min, l_size,
                    "L_ST4Max", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST4.Max, l_size,
                    "L_ST4Trans", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST4.Trans, l_size,
                    "L_WT5Unit", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT5.Unit, l_size,
                    "L_WT5AddTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT5.AddTime, l_size,
                    "L_WT5AddCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT5.AddCondi, l_size,
                    "L_WT5DelTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT5.DelTime, l_size,
                    "L_WT5DelCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT5.DelCondi, l_size,
                    "L_WT5Min", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT5.Min, l_size,
                    "L_WT5Max", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT5.Max, l_size,
                    "L_WT5Rate", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT5.Rate, l_size,
                    "L_ST5AddTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST5.AddTime, l_size,
                    "L_ST5AddCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST5.AddCondi, l_size,
                    "L_ST5DelTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST5.DelTime, l_size,
                    "L_ST5DelCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST5.DelCondi, l_size,
                    "L_ST5Min", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST5.Min, l_size,
                    "L_ST5Max", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST5.Max, l_size,
                    "L_ST5Trans", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST5.Trans, l_size,
                    "L_WT6Unit", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT6.Unit, l_size,
                    "L_WT6AddTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT6.AddTime, l_size,
                    "L_WT6AddCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT6.AddCondi, l_size,
                    "L_WT6DelTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT6.DelTime, l_size,
                    "L_WT6DelCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT6.DelCondi, l_size,
                    "L_WT6Min", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT6.Min, l_size,
                    "L_WT6Max", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT6.Max, l_size,
                    "L_WT6Rate", UDBClient.DefColType.COL_LONG, m_workinfo.WD.WT6.Rate, l_size,
                    "L_ST6AddTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST6.AddTime, l_size,
                    "L_ST6AddCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST6.AddCondi, l_size,
                    "L_ST6DelTime", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST6.DelTime, l_size,
                    "L_ST6DelCondi", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST6.DelCondi, l_size,
                    "L_ST6Min", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST6.Min, l_size,
                    "L_ST6Max", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST6.Max, l_size,
                    "L_ST6Trans", UDBClient.DefColType.COL_LONG, m_workinfo.WD.ST6.Trans, l_size);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                CodeName cn = new CodeName();
                cn.Code = m_finish.txtCode.Text;
                cn.Name = m_finish.txtName.Text;
                cn.ExInfo = m_workinfo.WD;
                SystemConfig.WorkTypeInfo.Add(cn);

                DBFunction dbFunction = new DBFunction();
                dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TNA, LOG.DETAIL_SHIFTCONFIG, LOG.PROC_INSERT, m_finish.txtCode.Text);

                SocketFunction sockFunction = new SocketFunction();
                sockFunction.BroadcastClientModify(JOB.CLASS_WORK, JOB.PROC_INSERT, m_finish.txtCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
            }
            else
            {
                log.Error("[W:wWorkShift] Fail to Regist Shift");
                return false;
            }

            return true;
        }

        private ShiftData GetShiftData(WorkSet ws)
        {

            ShiftData sd = new ShiftData();
            sd.InOutMode = 0;	//모드 구분없음
            sd.RangeTime1 = 1440; // " 00:00"
            sd.RangeTime2 = 1440; // " 00:00"
            sd.IgnoreAbsent = 0;	// 결근시 일단 결근으로 처리(무시안함)
            sd.MultiRange = 0;		// 다중 출퇴근 구간 미적용
            sd.LateTime = -1;
            sd.LackTime = -1;
            sd.AutoInTime = -1;
            sd.AutoOutTime = -1;
            sd.Range1TM1 = -1;
            sd.Range1TM2 = -1;
            sd.Range2TM1 = -1;
            sd.Range2TM2 = -1;
            sd.Range3TM1 = -1;
            sd.Range3TM2 = -1;
            sd.Range4TM1 = -1;
            sd.Range4TM2 = -1;
            sd.ExceptExit = 0; // 외근시간 제외없음
            sd.ExceptRtnMode = 0; // 모든 모드 적용
            sd.ExceptOut = 0; // 퇴근시간 제외없음
            sd.ExceptInMode = 0; // 모든 모드 적용
            sd.Except1TM1 = -1;
            sd.Except1TM2 = -1;
            sd.Except2TM1 = -1;
            sd.Except2TM2 = -1;
            sd.Except3TM1 = -1;
            sd.Except3TM2 = -1;
            sd.Except4TM1 = -1;
            sd.Except4TM2 = -1;
            sd.Except5TM1 = -1;
            sd.Except5TM2 = -1;
            sd.SF1.Work = 0;
            sd.SF1.Type = 0;
            sd.SF1.Time1 = 1440; // " 00:00"
            sd.SF1.Time2 = 1440; // " 00:00"
            sd.SF1.Range = 0;
            sd.SF1.AutoOut = 0;
            sd.SF1.Unit = 0;
            sd.SF1.Min = 0;
            sd.SF1.Max = 5940; // 99:00
            sd.SF1.Rate = 100;
            sd.SF2.Work = 0;
            sd.SF2.Type = 0;
            sd.SF2.Time1 = 1440; // " 00:00"
            sd.SF2.Time2 = 1440; // " 00:00"
            sd.SF2.Range = 0;
            sd.SF2.AutoOut = 0;
            sd.SF2.Unit = 0;
            sd.SF2.Min = 0;
            sd.SF2.Max = 5940; // 99:00
            sd.SF2.Rate = 100;
            sd.SF3.Work = 0;
            sd.SF3.Type = 0;
            sd.SF3.Time1 = 1440; // " 00:00"
            sd.SF3.Time2 = 1440; // " 00:00"
            sd.SF3.Range = 0;
            sd.SF3.AutoOut = 0;
            sd.SF3.Unit = 0;
            sd.SF3.Min = 0;
            sd.SF3.Max = 5940; // 99:00
            sd.SF3.Rate = 100;
            sd.SF4.Work = 0;
            sd.SF4.Type = 0;
            sd.SF4.Time1 = 1440; // " 00:00"
            sd.SF4.Time2 = 1440; // " 00:00"
            sd.SF4.Range = 0;
            sd.SF4.AutoOut = 0;
            sd.SF4.Unit = 0;
            sd.SF4.Min = 0;
            sd.SF4.Max = 5940; // 99:00
            sd.SF4.Rate = 100;
            sd.SF5.Work = 0;
            sd.SF5.Type = 0;
            sd.SF5.Time1 = 1440; // " 00:00"
            sd.SF5.Time2 = 1440; // " 00:00"
            sd.SF5.Range = 0;
            sd.SF5.AutoOut = 0;
            sd.SF5.Unit = 0;
            sd.SF5.Min = 0;
            sd.SF5.Max = 5940; // 99:00
            sd.SF5.Rate = 100;

            //string str;
            // 출퇴근 구간 확인
            sd.RangeTime1 = wUtil.ConvDHHMMtoMinute(ws.RangeTime1());
            sd.RangeTime2 = wUtil.ConvDHHMMtoMinute(ws.RangeTime2());

            sd.IgnoreAbsent = 0;
            // 다중 출퇴근 구간 사용
            sd.MultiRange = 0;
            // 출퇴근 인증모드
            sd.InOutMode = ws.AuthMode;

            // 지각 시간 체크
            // 조퇴 시간 체크

            // 제1설정 확인 (기본 근무)
            sd.SF1.Work = 1;
            sd.SF1.Type = 1;
            if (sd.SF1.Type == 1) // DHHMM 형태 입력
            {
                sd.SF1.Time1 = wUtil.ConvDHHMMtoMinute(ws.WorkTime1[0]);
                sd.SF1.Time2 = wUtil.ConvDHHMMtoMinute(ws.WorkTime1[1]);
            }
            else // HHMM 형태 입력
            {
                sd.SF1.Time1 = wUtil.ConvHHMMtoMinute(ws.WorkTime1[0]);
                sd.SF1.Time2 = wUtil.ConvHHMMtoMinute(ws.WorkTime1[1]);
            }

            // 제2설정 확인
            if (ws.IsWorkTime2)
            {
                sd.SF2.Work = 2;
                sd.SF2.Type = 1;
                if (sd.SF2.Type == 1) // DHHMM 형태 입력
                {
                    sd.SF2.Time1 = wUtil.ConvDHHMMtoMinute(ws.WorkTime2[0]);
                    sd.SF2.Time2 = wUtil.ConvDHHMMtoMinute(ws.WorkTime2[1]);
                }
                else // HHMM 형태 입력
                {
                    sd.SF2.Time1 = wUtil.ConvHHMMtoMinute(ws.WorkTime2[0]);
                    sd.SF2.Time2 = wUtil.ConvHHMMtoMinute(ws.WorkTime2[1]);
                }
            }
            // 제3설정 확인
            if (ws.IsWorkTime3)
            {
                sd.SF3.Work = 3;
                sd.SF3.Type = 1;
                if (sd.SF3.Type == 1) // DHHMM 형태 입력
                {
                    sd.SF3.Time1 = wUtil.ConvDHHMMtoMinute(ws.WorkTime3[0]);
                    sd.SF3.Time2 = wUtil.ConvDHHMMtoMinute(ws.WorkTime3[1]);
                }
                else // HHMM 형태 입력
                {
                    sd.SF3.Time1 = wUtil.ConvHHMMtoMinute(ws.WorkTime3[0]);
                    sd.SF3.Time2 = wUtil.ConvHHMMtoMinute(ws.WorkTime3[1]);

                }
            }
            // 제4설정 확인
            if (ws.IsWorkTime4)
            {
                sd.SF4.Work = 4;
                sd.SF4.Type = 1;
                if (sd.SF4.Type == 1) // DHHMM 형태 입력
                {
                    sd.SF4.Time1 = wUtil.ConvDHHMMtoMinute(ws.WorkTime4[0]);
                    sd.SF4.Time2 = wUtil.ConvDHHMMtoMinute(ws.WorkTime4[1]);
                }
                else // HHMM 형태 입력
                {
                    sd.SF4.Time1 = wUtil.ConvHHMMtoMinute(ws.WorkTime4[0]);
                    sd.SF4.Time2 = wUtil.ConvHHMMtoMinute(ws.WorkTime4[1]);
                }
            }
            // 제5설정 확인
            if (ws.IsWorkTime5)
            {
                sd.SF5.Work = 5;
                sd.SF5.Type = 1;
                if (sd.SF5.Type == 1) // DHHMM 형태 입력
                {
                    sd.SF5.Time1 = wUtil.ConvDHHMMtoMinute(ws.WorkTime5[0]);
                    sd.SF5.Time2 = wUtil.ConvDHHMMtoMinute(ws.WorkTime5[1]);
                }
                else // HHMM 형태 입력
                {
                    sd.SF5.Time1 = wUtil.ConvHHMMtoMinute(ws.WorkTime5[0]);
                    sd.SF5.Time2 = wUtil.ConvHHMMtoMinute(ws.WorkTime5[1]);

                }
            }
            return sd;
        }

        private bool GetAreaTimes(bool fCheck, ref int tm1, ref int tm2, TextBox pCtrl1, TextBox pCtrl2, int tmMin, int tmMax, string sTimeName)
        {
            //string str;
            string strTM1, strTM2;
            strTM1 = pCtrl1.Text;
            strTM2 = pCtrl2.Text;

            if (fCheck) // 범위 사용
            {
                tm1 = wUtil.ConvDHHMMtoMinute(strTM1);
                tm2 = wUtil.ConvDHHMMtoMinute(strTM2);

            }
            else
            {
                tm1 = tm2 = -1; // 미사용 시간
            }
            return true;
        }

        private bool GetWorkTypeValue()
        {
            //string str;

            // 공휴일 정보
            m_workinfo.WD.HoliCode = Global.NONE_DEFINED;
            m_workinfo.WD.HoliShift = Global.NONE_DEFINED2;
            // 기준일자 관련
            m_workinfo.WD.BasicDay = m_schedule.dtpBasicDay.Value.ToString("yyyyMMdd");
            m_workinfo.WD.SpinCount = m_schedule.cbbSpinCount.SelectedIndex + 1;
            // 근무 Shift 얻기 (먼저 직접 입력 항목 체크함)
            //m_workinfo.WD.ShiftCode = "";

            return true;
        }


    }

    public class WorkSet
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public int AuthMode { get; set; }

        //public bool IsWorkTime1 { get; set; }
        public bool IsWorkTime2 { get; set; }
        public bool IsWorkTime3 { get; set; }
        public bool IsWorkTime4 { get; set; }
        public bool IsWorkTime5 { get; set; }

        /// <summary>
        /// 기본 근무
        /// </summary>
        public string[] WorkTime1 { get; set; }
        /// <summary>
        /// 조기 근무
        /// </summary>
        public string[] WorkTime2 { get; set; }
        /// <summary>
        /// 연장 근무
        /// </summary>
        public string[] WorkTime3 { get; set; }
        /// <summary>
        /// 야간 근무
        /// </summary>
        public string[] WorkTime4 { get; set; }
        /// <summary>
        /// 휴일 근무
        /// </summary>
        public string[] WorkTime5 { get; set; }

        public WorkSet()
        {
            WorkTime1 = new string[2];
            WorkTime2 = new string[2];
            WorkTime3 = new string[2];
            WorkTime4 = new string[2];
            WorkTime5 = new string[2];

        }

        public string RangeTime1()
        {
            string str = "+23:55";

            WorkUtil wUtil = new WorkUtil();
            if (wUtil.ConvDHHMMtoMinute(str) > wUtil.ConvDHHMMtoMinute(WorkTime1[0]))
            {
                str = WorkTime1[0];
            }

            if (IsWorkTime2)
            {
                if (wUtil.ConvDHHMMtoMinute(str) > wUtil.ConvDHHMMtoMinute(WorkTime2[0]))
                {
                    str = WorkTime2[0];
                }
            }
            if (IsWorkTime3)
            {
                if (wUtil.ConvDHHMMtoMinute(str) > wUtil.ConvDHHMMtoMinute(WorkTime3[0]))
                {
                    str = WorkTime3[0];
                }
            }
            if (IsWorkTime4)
            {
                if (wUtil.ConvDHHMMtoMinute(str) > wUtil.ConvDHHMMtoMinute(WorkTime4[0]))
                {
                    str = WorkTime4[0];
                }
            }
            if (IsWorkTime5)
            {
                if (wUtil.ConvDHHMMtoMinute(str) > wUtil.ConvDHHMMtoMinute(WorkTime5[0]))
                {
                    str = WorkTime5[0];
                }
            }

            return str;
        }

        public string RangeTime2()
        {
            string str = "-23:55";

            WorkUtil wUtil = new WorkUtil();
            if (wUtil.ConvDHHMMtoMinute(str) < wUtil.ConvDHHMMtoMinute(WorkTime1[1]))
            {
                str = WorkTime1[1];
            }

            if (IsWorkTime2)
            {
                if (wUtil.ConvDHHMMtoMinute(str) < wUtil.ConvDHHMMtoMinute(WorkTime2[1]))
                {
                    str = WorkTime2[1];
                }
            }
            if (IsWorkTime3)
            {
                if (wUtil.ConvDHHMMtoMinute(str) < wUtil.ConvDHHMMtoMinute(WorkTime3[1]))
                {
                    str = WorkTime3[1];
                }
            }
            if (IsWorkTime4)
            {
                if (wUtil.ConvDHHMMtoMinute(str) < wUtil.ConvDHHMMtoMinute(WorkTime4[1]))
                {
                    str = WorkTime4[1];
                }
            }
            if (IsWorkTime5)
            {
                if (wUtil.ConvDHHMMtoMinute(str) < wUtil.ConvDHHMMtoMinute(WorkTime5[1]))
                {
                    str = WorkTime5[1];
                }
            }
            return str;
        }
    }

    public class WorkSetInfo
    {
        public WorkData WD { get; set; }

        private List<WorkSet> m_member = new List<WorkSet>();

        public void Add(WorkSet ag)
        {
            if (Contains(ag.Code))
            {
                Remove(ag.Code);
                m_member.Add(ag);
            }
            else
                m_member.Add(ag);
        }

        public void Remove(string code)
        {
            foreach (WorkSet item in m_member)
            {
                if (item.Code == code)
                {
                    m_member.Remove(item);
                    return;
                }
            }
        }

        public List<WorkSet> Gets()
        {
            return m_member;
        }

        public bool Contains(string code)
        {
            foreach (WorkSet item in m_member)
            {
                if (item.Code == code)
                    return true;
            }

            return false;
        }

        public int Count { get { return m_member.Count; } }


        public WorkSetInfo()
        {
            WD = new WorkData();
            WD.BasicDay = "20070101";
            WD.SpinCount = 7;
            WD.HoliCode = Global.NONE_DEFINED;
            WD.HoliShift = Global.NONE_DEFINED2;
            WD.WT1 = new WorkTimeDetail();
            WD.WT1.Unit = 0;
            WD.WT1.AddTime = 0;
            WD.WT1.AddCondi = 0;
            WD.WT1.DelTime = 0;
            WD.WT1.DelCondi = 0;
            WD.WT1.Min = 0;
            WD.WT1.Max = 5940; // 99:00
            WD.WT1.Rate = 100;
            WD.ST1 = new SumTimeDetail();
            WD.ST1.AddTime = 0;
            WD.ST1.AddCondi = 0;
            WD.ST1.DelTime = 0;
            WD.ST1.DelCondi = 0;
            WD.ST1.Min = 0;
            WD.ST1.Max = 59940; // 999:00
            WD.ST1.Trans = 0; // 미지정
            WD.WT2 = new WorkTimeDetail();
            WD.WT2.Unit = 0;
            WD.WT2.AddTime = 0;
            WD.WT2.AddCondi = 0;
            WD.WT2.DelTime = 0;
            WD.WT2.DelCondi = 0;
            WD.WT2.Min = 0;
            WD.WT2.Max = 5940; // 99:00
            WD.WT2.Rate = 100;
            WD.ST2 = new SumTimeDetail();
            WD.ST2.AddTime = 0;
            WD.ST2.AddCondi = 0;
            WD.ST2.DelTime = 0;
            WD.ST2.DelCondi = 0;
            WD.ST2.Min = 0;
            WD.ST2.Max = 59940; // 999:00
            WD.ST2.Trans = 0; // 미지정
            WD.WT3 = new WorkTimeDetail();
            WD.WT3.Unit = 0;
            WD.WT3.AddTime = 0;
            WD.WT3.AddCondi = 0;
            WD.WT3.DelTime = 0;
            WD.WT3.DelCondi = 0;
            WD.WT3.Min = 0;
            WD.WT3.Max = 5940; // 99:00
            WD.WT3.Rate = 100;
            WD.ST3 = new SumTimeDetail();
            WD.ST3.AddTime = 0;
            WD.ST3.AddCondi = 0;
            WD.ST3.DelTime = 0;
            WD.ST3.DelCondi = 0;
            WD.ST3.Min = 0;
            WD.ST3.Max = 59940; // 999:00
            WD.ST3.Trans = 0; // 미지정
            WD.WT4 = new WorkTimeDetail();
            WD.WT4.Unit = 0;
            WD.WT4.AddTime = 0;
            WD.WT4.AddCondi = 0;
            WD.WT4.DelTime = 0;
            WD.WT4.DelCondi = 0;
            WD.WT4.Min = 0;
            WD.WT4.Max = 5940; // 99:00
            WD.WT4.Rate = 100;
            WD.ST4 = new SumTimeDetail();
            WD.ST4.AddTime = 0;
            WD.ST4.AddCondi = 0;
            WD.ST4.DelTime = 0;
            WD.ST4.DelCondi = 0;
            WD.ST4.Min = 0;
            WD.ST4.Max = 59940; // 999:00
            WD.ST4.Trans = 0; // 미지정
            WD.WT5 = new WorkTimeDetail();
            WD.WT5.Unit = 0;
            WD.WT5.AddTime = 0;
            WD.WT5.AddCondi = 0;
            WD.WT5.DelTime = 0;
            WD.WT5.DelCondi = 0;
            WD.WT5.Min = 0;
            WD.WT5.Max = 5940; // 99:00
            WD.WT5.Rate = 100;
            WD.ST5 = new SumTimeDetail();
            WD.ST5.AddTime = 0;
            WD.ST5.AddCondi = 0;
            WD.ST5.DelTime = 0;
            WD.ST5.DelCondi = 0;
            WD.ST5.Min = 0;
            WD.ST5.Max = 59940; // 999:00
            WD.ST5.Trans = 0; // 미지정
            WD.WT6 = new WorkTimeDetail();
            WD.WT6.Unit = 0;
            WD.WT6.AddTime = 0;
            WD.WT6.AddCondi = 0;
            WD.WT6.DelTime = 0;
            WD.WT6.DelCondi = 0;
            WD.WT6.Min = 0;
            WD.WT6.Max = 5940; // 99:00
            WD.WT6.Rate = 100;
            WD.ST6 = new SumTimeDetail();
            WD.ST6.AddTime = 0;
            WD.ST6.AddCondi = 0;
            WD.ST6.DelTime = 0;
            WD.ST6.DelCondi = 0;
            WD.ST6.Min = 0;
            WD.ST6.Max = 59940; // 999:00
            WD.ST6.Trans = 0; // 미지정       

        }
    }
}

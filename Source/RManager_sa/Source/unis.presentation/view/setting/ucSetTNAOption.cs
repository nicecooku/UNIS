using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.common;
using unis.datamodel;
using unis.common.work;

namespace unis.presentation.view.setting
{
    public partial class ucSetTNAOption : UserControl, IBasicStyle
    {
        public delegate void UpdateDelegate(bool isNewValue);
        public event UpdateDelegate onUpdate;

        private TimeAttendance m_config;
        public TimeAttendance Config
        {
            set
            {
                m_config = value;

                if (m_config.autoExecTime < 0) // 사용 안함
                {
                    chkAutoExec.Checked = false;
                    txtAutoExecTime.Text = "00:00";
                }
                else
                {
                    chkAutoExec.Checked = true;
                    txtAutoExecTime.Text = new WorkUtil().ConvDHHMMfromMinute(m_config.autoExecTime);
                }
                txtMoneyDigit.Text = m_config.moneyDigit.ToString();
                cbbTimeShape.SelectedIndex = m_config.timeShape;
                txtMinuteDigit.Text = m_config.minuteDigit.ToString();
                cbbSumPeriodType.SelectedIndex = m_config.sumPeriodType;
                if ((m_config.sumStartDay > 1 && m_config.sumStartDay < 29) || (m_config.sumStartDay < -1 && m_config.sumStartDay > -29))
                    txtSumStartDay.Text = m_config.sumStartDay.ToString();
                else
                    txtSumStartDay.Text = "1";
                if (m_config.sumStartDay >= 1 && m_config.sumStartDay <= 7)
                    cbbSumStartDay.SelectedIndex = m_config.sumStartDay - 1;
                else
                    cbbSumStartDay.SelectedIndex = 0;

                dtpLastProc.Text = m_config.wLastResultDate.Insert(6, "-").Insert(4, "-");
                dtpLastSum.Text = m_config.wLastSumDate.Insert(6, "-").Insert(4, "-");

                cbbStartWeekDay.SelectedIndex = m_config.nStartWeekDay;
                txtAlarmWeekTotal.Text = new WorkUtil().ConvHHMMfromMinute(m_config.nAlarmWeekTotal);
                txtAlarmWeekExtra.Text = new WorkUtil().ConvHHMMfromMinute(m_config.nAlarmWeekExtra);

                //Neis
                txtNeisSavePath.Text = m_config.NeisSavePath;
                chkUseNeis.Checked = m_config.nNeisUsed == 1 ? true : false;
                chkAutoExec_CheckedChanged(this, new EventArgs());
                //새올
                chkUseSaeAll.Checked = m_config.nSaeAllUsed == 1 ? true : false;

            }
            get { return m_config; }
        }

        public ucSetTNAOption()
        {
            InitializeComponent();
        }

        #region IBasicStyle 멤버

        public void InitControlText()
        {
            //Title=(MultiLanguage.GetText(MultiLanUnique.TDS_ELSE_OPTION_SETTING)); // Title
            // 근태 관련 컨트롤
            //GetDlgItem(IDC_FR_WORK)->SetWindowText(MultiLanguage.GetText(MultiLanUnique.TDC_WORK_CONFIG));
            chkAutoExec.Text = MultiLanguage.GetText(MultiLanUnique.TDC_AUTOEXEC_WORK);
            lblMoneyDigit.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MONEY_DIGIT);
            lblTimeShape.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_SHAPE);
            lblMinuteDigit.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MINUTE_DIGIT);
            lblSumPeriodType.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SUMPERIOD_TYPE);
            lblSumStartDay.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SUMSTART_DAY);
            lblLastProcDate.Text = MultiLanguage.GetText(MultiLanUnique.TDC_LASTDATE_WORKPROC);
            lblLastSumDate.Text = MultiLanguage.GetText(MultiLanUnique.TDC_LASTDATE_WORKSUM);
            lblDate.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DATE);

            cbbTimeShape.Items.Clear();
            cbbTimeShape.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_SHAPE0));
            cbbTimeShape.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_SHAPE1));
            cbbSumPeriodType.Items.Clear();
            cbbSumPeriodType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SUMPERIOD_TYPE0));
            cbbSumPeriodType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SUMPERIOD_TYPE1));
            cbbSumPeriodType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SUMPERIOD_TYPE2));
            //cbbSumPeriodType.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDS_MANUAL));
            

            cbbSumStartDay.Items.Clear();
            cbbSumStartDay.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_SUN));
            cbbSumStartDay.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_MON));
            cbbSumStartDay.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_TUE));
            cbbSumStartDay.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_WED));
            cbbSumStartDay.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_THU));
            cbbSumStartDay.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_FRI));
            cbbSumStartDay.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_SAT));

            grbSetWeekAlarm.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDC_SET_WEEK_ALARM);
            lblStartWeekDay.Text = MultiLanguage.GetText(MultiLanUnique.TDC_START_WEEK_DAY);
            lblAlarmWeekTotal.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ALARM_WEEK_TOTAL);
            lblAlarmWeekExtra.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ALARM_WEEK_EXTRA);

            cbbStartWeekDay.Items.Clear();
            cbbStartWeekDay.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_SUN));
            cbbStartWeekDay.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_MON));
            cbbStartWeekDay.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_TUE));
            cbbStartWeekDay.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_WED));
            cbbStartWeekDay.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_THU));
            cbbStartWeekDay.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_FRI));
            cbbStartWeekDay.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_ST_SAT));

            // Neis
            grbSetNeis.GroupTitle = MultiLanguage.GetText(MultiLanUnique.TDS_SET_NEIS);
            chkUseNeis.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USED_NEIS);
            chkUseSaeAll.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USED_SAEALL);

            // 시도행정 기능 추가 - 191210 otk
            chkUseSido.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USED_SIDO);
        }

        public void InitFont(Font font)
        {
            this.Font = font;
        }

        public void InitData()
        { }

        public void Destroy()
        {
        }
        #endregion

        private void btnNeisSavePath_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fb = new FolderBrowserDialog();
            if (fb.ShowDialog(this) == DialogResult.OK)
            {
                txtNeisSavePath.Text = fb.SelectedPath;
            }
        }

        private void chkAutoExec_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAutoExec.Checked)
            {
                txtAutoExecTime.Enabled = true;
                int nAutoExecTime = new WorkUtil().ConvDHHMMtoMinute(txtAutoExecTime.Text);
                if (nAutoExecTime < 0)
                {
                    string str = string.Format("[{0}] : {1}\n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_AUTOEXEC_WORK), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE1));
                    MessageBoxEx.Show(str);
                    return;
                }
                m_config.autoExecTime = nAutoExecTime;
            }
            else
            {
                txtAutoExecTime.Enabled = false;
                m_config.autoExecTime = -1;
            }

            UpdateConfigValue();
        }

        private void cbbSumPeriodType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbSumPeriodType.SelectedIndex == 0 || cbbSumPeriodType.SelectedIndex ==3)
            {
                txtSumStartDay.Visible = true;
                lblDate.Visible = true;
                cbbSumStartDay.Visible = false;

                //if (string.IsNullOrEmpty(txtSumStartDay.Text))
                //    m_config.sumStartDay = 0;
                //else
                //    m_config.sumStartDay = Convert.ToInt32(txtSumStartDay.Text);
            }
            else
            {
                txtSumStartDay.Visible = false;
                lblDate.Visible = false;
                cbbSumStartDay.Visible = true;

                //m_config.sumStartDay = cbbSumStartDay.SelectedIndex + 1;
            }

            m_config.sumPeriodType = cbbSumPeriodType.SelectedIndex;

            UpdateConfigValue();
        }

        private void cbbTimeShape_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbTimeShape.SelectedIndex == 0)
                txtMinuteDigit.Enabled = false;
            else
                txtMinuteDigit.Enabled = true;

            m_config.timeShape = cbbTimeShape.SelectedIndex;

            UpdateConfigValue();
        }

        private void txtAutoExecTime_TextChanged(object sender, EventArgs e)
        {       
            int nAutoExecTime = new WorkUtil().ConvDHHMMtoMinute(txtAutoExecTime.Text);
            if (nAutoExecTime < 0)
            {
                string str = string.Format("[{0}] : {1}\n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_AUTOEXEC_WORK), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE1));
                MessageBoxEx.Show(str);
                return;
            }
            m_config.autoExecTime = nAutoExecTime;
            UpdateConfigValue();
        }

        private void txtMoneyDigit_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMoneyDigit.Text))
                m_config.moneyDigit = 0;
            else
            {
                int nRange = Convert.ToInt32(txtMoneyDigit.Text);
                if (nRange >= 0 && nRange <= 4)
                {
                    m_config.moneyDigit = nRange;
                }
                else
                {
                    m_config.moneyDigit = 0;
                    txtMoneyDigit.Text = m_config.moneyDigit.ToString();
                }
            }
                //m_config.moneyDigit = Convert.ToInt32(txtMoneyDigit.Text);
            UpdateConfigValue();
        }

        private void txtMinuteDigit_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMinuteDigit.Text))
                m_config.minuteDigit = 0;
            else
            {
                m_config.minuteDigit = Convert.ToInt32(txtMinuteDigit.Text);
            }
            UpdateConfigValue();
        }

        private void cbbSumStartDay_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_config.sumStartDay = cbbSumStartDay.SelectedIndex + 1;
            UpdateConfigValue();
        }

        private void txtSumStartDay_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSumStartDay.Text))
                m_config.sumStartDay = 1;
            else
                m_config.sumStartDay = Convert.ToInt32(txtSumStartDay.Text);
            UpdateConfigValue();
        }

        private void dtpLastProc_ValueChanged(object sender, EventArgs e)
        {
            if (SystemConfig.LogonInfo.auth.mgrScope == 2)
                m_config.wLastResultDate = dtpLastProc.Value.ToString("yyyyMMdd");
            UpdateConfigValue();
        }

        private void dtpLastSum_ValueChanged(object sender, EventArgs e)
        {
            if (SystemConfig.LogonInfo.auth.mgrScope == 2)
                m_config.wLastSumDate = dtpLastSum.Value.ToString("yyyyMMdd");
            UpdateConfigValue();
        }

        private void UpdateConfigValue()
        {
            if (m_config.autoExecTime != SystemConfig.ServerConfig.TNA.autoExecTime
                || m_config.minuteDigit != SystemConfig.ServerConfig.TNA.minuteDigit
                || m_config.moneyDigit != SystemConfig.ServerConfig.TNA.moneyDigit
                || m_config.sumPeriodType != SystemConfig.ServerConfig.TNA.sumPeriodType
                || m_config.sumStartDay != SystemConfig.ServerConfig.TNA.sumStartDay
                || m_config.timeShape != SystemConfig.ServerConfig.TNA.timeShape
                || m_config.wLastResultDate != SystemConfig.ServerConfig.TNA.wLastResultDate
                || m_config.wLastSumDate != SystemConfig.ServerConfig.TNA.wLastSumDate
                || m_config.wLastSumWeek != SystemConfig.ServerConfig.TNA.wLastSumWeek
                || m_config.nStartWeekDay != SystemConfig.ServerConfig.TNA.nStartWeekDay
                || m_config.nAlarmWeekTotal != SystemConfig.ServerConfig.TNA.nAlarmWeekTotal
                || m_config.nAlarmWeekExtra != SystemConfig.ServerConfig.TNA.nAlarmWeekExtra
                || m_config.nNeisUsed != SystemConfig.ServerConfig.TNA.nNeisUsed
                || m_config.nSaeAllUsed != SystemConfig.ServerConfig.TNA.nSaeAllUsed
                || m_config.NeisSavePath != SystemConfig.ServerConfig.TNA.NeisSavePath
                || m_config.SidoSavePath != SystemConfig.ServerConfig.TNA.SidoSavePath      // 시도행정 추가 - 191209 otk
                )
            {
                if (onUpdate != null) onUpdate(true); // 기존 설정값 변경됨
            }
            else
            {
                if (onUpdate != null) onUpdate(false); // 기존 설정값 변경 안됨
            }
        }


        private void chkAutoExec_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_AUTOWORKEXEC);
        }

        private void txtAutoExecTime_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_AUTOWORKEXECTIME);
        }

        private void txtMoneyDigit_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_WORKMONEYDIGIT);
        }

        private void cbbTimeShape_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_WORKTIMESHAPE);
        }

        private void txtMinuteDigit_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_WORKMINUTEDIGIT);
        }

        private void cbbSumPeriodType_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_WORKSUMPERIODTYPE);
        }

        private void cbbSumStartDay_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_WORKSUMSTARTDAY1);
        }

        private void txtSumStartDay_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_WORKSUMSTARTDAY2) + " (-2 ~ -28 || 2 ~ 28)";
        }

        private void dtpLastProc_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_WORKLASTPROC);
        }

        private void dtpLastSum_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDE_SET_WORKLASTSUM);
        }

        private void ucSetTNAOption_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = "";
        }

        private void txtNeisSavePath_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNeisSavePath.Text))
                m_config.NeisSavePath = "";
            else
            {                
                m_config.NeisSavePath = txtNeisSavePath.Text;
            }
            
            UpdateConfigValue();
        }

        private void chkUseNeis_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USED_NEIS);
        }

        private void chkUseNeis_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUseNeis.Checked)
            {
                txtNeisSavePath.Enabled = true;
                m_config.nNeisUsed = 1;
            }
            else
            {
                txtNeisSavePath.Enabled = false;
                m_config.nNeisUsed = 0;
            }
            UpdateConfigValue();
        }

        private void chkUseSaeAll_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText(MultiLanUnique.TDS_USED_SAEALL);
        }

        private void chkUseSaeAll_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUseSaeAll.Checked)
            {
                m_config.nSaeAllUsed = 1;
            }
            else
            {
                m_config.nSaeAllUsed = 0;
            }
            UpdateConfigValue();
        }

        private void cbbStartWeekDay_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_config.nStartWeekDay = cbbStartWeekDay.SelectedIndex;
            UpdateConfigValue();
        }

        private void txtAlarmWeekTotal_TextChanged(object sender, EventArgs e)
        {
            int nAlarmTime = new WorkUtil().ConvHHMMtoMinute(txtAlarmWeekTotal.Text);
            if (nAlarmTime < 0)
            {
                string str = string.Format("주간 전체근무 경고시간을 바르게 지정하십시오.!!!");
                MessageBoxEx.Show(str);
                return;
            }
            m_config.nAlarmWeekTotal = nAlarmTime;
            UpdateConfigValue();

        }

        private void txtAlarmWeekExtra_TextChanged(object sender, EventArgs e)
        {
            int nAlarmTime = new WorkUtil().ConvHHMMtoMinute(txtAlarmWeekExtra.Text);
            if (nAlarmTime < 0)
            {
                string str = string.Format("주간 초과근무 경고시간을 바르게 지정하십시오.!!!");
                MessageBoxEx.Show(str);
                return;
            }
            m_config.nAlarmWeekExtra = nAlarmTime;
            UpdateConfigValue();

        }

        // 시도행정 otk
        private void chkUseSido_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUseSido.Checked)
            {
                txtSidoSavePath.Enabled = true;
                m_config.nSidoUsed = 1;
            }
            else
            {
                txtSidoSavePath.Enabled = false;
                m_config.nSidoUsed = 0;
            }
            UpdateConfigValue();
        }

        // 시도행정 otk
        private void chkUseSido_MouseEnter(object sender, EventArgs e)
        {
            lblMessage.Text = MultiLanguage.GetText("시도행정 연동여부");
        }

        // 시도행정 otk
        private void btnSidoSavePath_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fb = new FolderBrowserDialog();
            if (fb.ShowDialog(this) == DialogResult.OK)
            {
                txtSidoSavePath.Text = fb.SelectedPath;
            }
        }     
    }
}

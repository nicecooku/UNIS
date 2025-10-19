using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using unis.datamodel;
using unis.common;
using unis.common.work;

namespace unis.presentation.view.work
{
    public partial class SetDetailWorkTimeFm : BasicStyleFm
    {
        public string Title { get; set; }
        public WorkTimeDetail WT { get; set; }
        public SumTimeDetail ST { get; set; }

        WorkUtil wUtil = new WorkUtil();

        public SetDetailWorkTimeFm()
        {
            InitializeComponent();

            //InitControlText();
        }

        private void SetDetailWorkTimeFm_Load(object sender, EventArgs e)
        {
            cbbTimeUnit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT0));
            cbbTimeUnit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT1));
            cbbTimeUnit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT2));
            cbbTimeUnit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT7));
            cbbTimeUnit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT8));
            cbbTimeUnit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT3));
            cbbTimeUnit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT4));
            cbbTimeUnit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT5));
            cbbTimeUnit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT6));

            cbbSummTrans.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT0TIME));
            cbbSummTrans.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT1TIME));
            cbbSummTrans.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT2TIME));
            cbbSummTrans.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT3TIME));
            cbbSummTrans.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT4TIME));
            cbbSummTrans.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT5TIME));
            cbbSummTrans.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT6TIME));

            RefreshData();

        }

        public override void InitControlText()
        {
            base.InitControlText();

            // Title 변경
            this.Text = Title;

            // Text 변경
            btnSet.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET);
            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CANCEL);
            lblAddTime.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ADD_TIME);
            lblAddTimeCondition.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ADDTIME_CONDI);
            lblDelTime.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DEL_TIME);
            lblDelTimeCondition.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DELTIME_CONDI);
            lblMinTime.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MIN);
            lblMaxTime.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MAX);
            lblTimeUnit.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT);
            lblTimeRate.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_RATE);
            lblPercent.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PERCENT);
            lblAddSumm.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ADD_SUM);
            lblAddSummCondition.Text = MultiLanguage.GetText(MultiLanUnique.TDC_ADDSUM_CONDI);
            lblDelSumm.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DEL_SUM);
            lblDelSummCondition.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DELSUM_CONDI);
            lblSummMinTime.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SUM_MIN);
            lblSummMaxTime.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SUM_MAX);
            lblSummTrans.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SUM_TRANS);



            // Frame 변경
            grbSetWorkTime.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_WORKTIME);
            grbSetSummary.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_SUMMARY);
        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;
            grbSetWorkTime.Font = base.Font;
            grbSetSummary.Font = base.Font;

            btnSet.Font = Font;
            btnCancel.Font = Font;
        }


        private void RefreshData()
        {
            // 근태처리 자료
            cbbTimeUnit.Text = wUtil.GetTimeUnitStringFromValue(WT.Unit);
            txtAddTime.Text = wUtil.ConvHHMMfromMinute(WT.AddTime);
            txtAddTimeCondition.Text = wUtil.ConvHHMMfromMinute(WT.AddCondi);
            txtDelTime.Text = wUtil.ConvHHMMfromMinute(WT.DelTime);
            txtDelTimeCondition.Text = wUtil.ConvHHMMfromMinute(WT.DelCondi);
            txtMinTime.Text = wUtil.ConvHHMMfromMinute(WT.Min);
            txtMaxTime.Text = wUtil.ConvHHMMfromMinute(WT.Max);
            txtTimeRate.Text = WT.Rate.ToString();

            // 집계처리 자료
            txtAddSumm.Text = wUtil.ConvHHMMfromMinute(ST.AddTime);
            txtAddSummCondition.Text = ST.AddCondi.ToString();
            txtDelSumm.Text = wUtil.ConvHHMMfromMinute(ST.DelTime);
            txtDelSummCondition.Text = ST.DelCondi.ToString();
            txtSummMinTime.Text = wUtil.ConvHHMMfromMinute(ST.Min);
            txtSummMaxTime.Text = wUtil.ConvHHMMfromMinute(ST.Max);
            cbbSummTrans.SelectedIndex = ST.Trans;
        }

        private void btnSet_Click(object sender, EventArgs e)
        {
            //string str;

            // 근태처리
            WT.Unit = wUtil.GetTimeUnitValueFromString(cbbTimeUnit.Text);
            if ((WT.AddTime = wUtil.ConvHHMMtoMinute(txtAddTime.Text)) < 0)
            {                
                txtAddTime.Focus(); 
              MessageBoxEx.Show(string.Format("{0}({1}) \n{2}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), MultiLanguage.GetText(MultiLanUnique.TDC_ADD_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2)));
                 return;
            }
            if ((WT.AddCondi = wUtil.ConvHHMMtoMinute(txtAddTimeCondition.Text)) < 0)
            {                
                txtAddTimeCondition.Focus();
                MessageBoxEx.Show(string.Format("{0}({1}) \n{2}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), MultiLanguage.GetText(MultiLanUnique.TDC_ADDTIME_CONDI), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2)));
                 return;
            }
            if ((WT.DelTime = wUtil.ConvHHMMtoMinute(txtDelTime.Text)) < 0)
            {                
                txtDelTime.Focus();
                MessageBoxEx.Show(string.Format("{0}({1}) \n{2}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), MultiLanguage.GetText(MultiLanUnique.TDC_DEL_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2)));
                 return;
            }
            if ((WT.DelCondi = wUtil.ConvHHMMtoMinute(txtDelTimeCondition.Text)) < 0)
            {                
                txtDelTimeCondition.Focus();
                MessageBoxEx.Show(string.Format("{0}({1}) \n{2}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), MultiLanguage.GetText(MultiLanUnique.TDC_DELTIME_CONDI), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2)));
                 return;
            }
            if ((WT.Min = wUtil.ConvHHMMtoMinute(txtMinTime.Text)) < 0)
            {                
                txtMinTime.Focus();
                MessageBoxEx.Show(string.Format("{0}({1}) \n{2}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MIN), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2)));
                 return;
            }
            if ((WT.Max = wUtil.ConvHHMMtoMinute(txtMaxTime.Text)) < 0)
            {                
                txtMaxTime.Focus();
                MessageBoxEx.Show(string.Format("{0}({1}) \n{2}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MAX), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2)));
                 return;
            }
            WT.Rate = Convert.ToInt32(txtTimeRate.Text);

            // 집계 처리
            if ((ST.AddTime = wUtil.ConvHHMMtoMinute(txtAddSumm.Text)) < 0)
            {                
                txtAddSumm.Focus();
                MessageBoxEx.Show(string.Format("{0}({1}) \n{2}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), MultiLanguage.GetText(MultiLanUnique.TDC_ADD_SUM), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2)));
                 return;
            }
            ST.AddCondi = Convert.ToInt32(txtAddSummCondition.Text);
            if ((ST.DelTime = wUtil.ConvHHMMtoMinute(txtDelSumm.Text)) < 0)
            {                
                txtDelSumm.Focus();
                MessageBoxEx.Show(string.Format("{0}({1}) \n{2}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), MultiLanguage.GetText(MultiLanUnique.TDC_DEL_SUM), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2)));
                 return;
            }
            ST.DelCondi = Convert.ToInt32(txtDelSummCondition.Text);
            if ((ST.Min = wUtil.ConvHHMMtoMinute(txtSummMinTime.Text)) < 0)
            {
                txtDelSummCondition.Focus();
                MessageBoxEx.Show(string.Format("{0}({1}) \n{2}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), MultiLanguage.GetText(MultiLanUnique.TDC_SUM_MIN), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2)));
                 return;
            }
            if ((ST.Max = wUtil.ConvHHMMtoMinute(txtSummMaxTime.Text)) < 0)
            {                
                txtSummMaxTime.Focus();
                MessageBoxEx.Show(string.Format("{0}({1}) \n{2}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), MultiLanguage.GetText(MultiLanUnique.TDC_SUM_MAX), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2)));
                 return;
            }
            ST.Trans =cbbSummTrans.SelectedIndex;

            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}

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
using System.Collections.Specialized;
using unis.common.work;

namespace unis.presentation.view.work.wizard
{
    public partial class ucSetSchedule : UserControl, IBasicStyle
    {
        public ucSetSchedule()
        {
            InitializeComponent();

            for (int i = 1; i <= 30; i++)
            {
                string str;
                str = string.Format("{0} {1}", i, MultiLanguage.GetText(MultiLanUnique.TDC_DATE));
                cbbSpinCount.Items.Add(str);
            }
            cbbSpinCount.SelectedIndex = 6;
        }

        public void InitControlText()
        {
            //lblSetSchedule.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_SCHEDULE);
            lblBasicDay.Text = MultiLanguage.GetText(MultiLanUnique.TDC_BASIC_DAY);
            lblSpinCount.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SPIN_COUNT);

            col_date.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WORKDATE);
            col_yoil.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK);
            col_specify.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_SHIFT);
            col_input.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DIRECT_INPUT);
        }

        public void InitFont(Font font)
        {
        }

        public void InitData()
        {
        }

        public void Destroy()
        {
        }

        public void SetData(WorkSetInfo info)
        {
            this.lsvSchedule.AddSubItem = true;
            StringCollection grades = new StringCollection();
            foreach (WorkSet item in info.Gets())
            {
                string str = string.Format("{0} : {1}", item.Code, item.Name);
                grades.Add(str);
            }

            // Set the combobox
            lsvSchedule.AddComboBoxCell(-1, 2, grades);
            lsvSchedule.AddEditableCell(-1, 3);

        }

        private void cbbSpinCount_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChangeSetValue();
        }

        private void dtpBasicDay_ValueChanged(object sender, EventArgs e)
        {
            ChangeSetValue();
        }

        private void ChangeSetValue()
        {
            // 모두 삭제하고 갯수 만큼 셋팅
            lsvSchedule.Items.Clear();

            DateTime tDay = dtpBasicDay.Value;

            //long shiftLen = WD.ShiftCode == null ? 0 : WD.ShiftCode.Length;
            string str;

            int nSpinCount = cbbSpinCount.SelectedIndex; // Convert.ToInt32(cbbSpinCount.Text.Split(' ')[0]);
            for (int i = 0; i < nSpinCount + 1; i++)
            {
                ListViewItem lvi = new ListViewItem(tDay.ToString("yyyy-MM-dd"));
                WorkUtil wUtil = new WorkUtil();
                lvi.SubItems.Add(wUtil.GetDayofWeekString((int)tDay.DayOfWeek));

                // 기존 근무코드 있으면 넣어주고 없으면 미지정으로
                //if ((i * 2) < shiftLen)
                //{
                //    string shiftCode = WD.ShiftCode.Substring(i * 2, 2);
                //    str = Common.GetCodeNameString(SystemConfig.WorkShiftInfo.GetCodeName(shiftCode));
                //    if (str == "") str = string.Format("{0} : {1}", Global.NONE_DEFINED2, MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE));
                //}
                //else
                //{
                str = string.Format("{0} : {1}", Global.NONE_DEFINED2, MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE));
                //}
                lvi.SubItems.Add(str);
                lvi.SubItems.Add("");
                lsvSchedule.Items.Add(lvi);

                tDay = tDay.AddDays(1); // 하루 증가
            }
        }

      
    }
}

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

namespace unis.presentation.view.work.wizard
{
    public partial class ucSetExpansionTime : UserControl, IBasicStyle
    {
        public ucSetExpansionTime()
        {
            InitializeComponent();

            tsTimeBeforeShift1.SetDivContext(0, MultiLanguage.GetText(MultiLanUnique.TDS_YESTERDAY), global::unis.presentation.Properties.Resources.btn_day1_1);
            tsTimeBeforeShift1.SetDivContext(1, MultiLanguage.GetText(MultiLanUnique.TDS_TODAY), global::unis.presentation.Properties.Resources.btn_day1_2);
            tsTimeBeforeShift1.SetDivContext(2, MultiLanguage.GetText(MultiLanUnique.TDS_OVERNIGHT), global::unis.presentation.Properties.Resources.btn_day1_3);
            tsOvertime1.SetDivContext(0, MultiLanguage.GetText(MultiLanUnique.TDS_YESTERDAY), global::unis.presentation.Properties.Resources.btn_day1_1);
            tsOvertime1.SetDivContext(1, MultiLanguage.GetText(MultiLanUnique.TDS_TODAY), global::unis.presentation.Properties.Resources.btn_day1_2);
            tsOvertime1.SetDivContext(2, MultiLanguage.GetText(MultiLanUnique.TDS_OVERNIGHT), global::unis.presentation.Properties.Resources.btn_day1_3);
            tsNightShift1.SetDivContext(0, MultiLanguage.GetText(MultiLanUnique.TDS_YESTERDAY), global::unis.presentation.Properties.Resources.btn_day1_1);
            tsNightShift1.SetDivContext(1, MultiLanguage.GetText(MultiLanUnique.TDS_TODAY), global::unis.presentation.Properties.Resources.btn_day1_2);
            tsNightShift1.SetDivContext(2, MultiLanguage.GetText(MultiLanUnique.TDS_OVERNIGHT), global::unis.presentation.Properties.Resources.btn_day1_3);
            tsOffDay1.SetDivContext(0, MultiLanguage.GetText(MultiLanUnique.TDS_YESTERDAY), global::unis.presentation.Properties.Resources.btn_day1_1);
            tsOffDay1.SetDivContext(1, MultiLanguage.GetText(MultiLanUnique.TDS_TODAY), global::unis.presentation.Properties.Resources.btn_day1_2);
            tsOffDay1.SetDivContext(2, MultiLanguage.GetText(MultiLanUnique.TDS_OVERNIGHT), global::unis.presentation.Properties.Resources.btn_day1_3);

            tsTimeBeforeShift2.SetDivContext(0, MultiLanguage.GetText(MultiLanUnique.TDS_YESTERDAY), global::unis.presentation.Properties.Resources.btn_day2_1);
            tsTimeBeforeShift2.SetDivContext(1, MultiLanguage.GetText(MultiLanUnique.TDS_TODAY), global::unis.presentation.Properties.Resources.btn_day2_2);
            tsTimeBeforeShift2.SetDivContext(2, MultiLanguage.GetText(MultiLanUnique.TDS_OVERNIGHT), global::unis.presentation.Properties.Resources.btn_day2_3);
            tsOvertime2.SetDivContext(0, MultiLanguage.GetText(MultiLanUnique.TDS_YESTERDAY), global::unis.presentation.Properties.Resources.btn_day2_1);
            tsOvertime2.SetDivContext(1, MultiLanguage.GetText(MultiLanUnique.TDS_TODAY), global::unis.presentation.Properties.Resources.btn_day2_2);
            tsOvertime2.SetDivContext(2, MultiLanguage.GetText(MultiLanUnique.TDS_OVERNIGHT), global::unis.presentation.Properties.Resources.btn_day2_3);
            tsNightShift2.SetDivContext(0, MultiLanguage.GetText(MultiLanUnique.TDS_YESTERDAY), global::unis.presentation.Properties.Resources.btn_day2_1);
            tsNightShift2.SetDivContext(1, MultiLanguage.GetText(MultiLanUnique.TDS_TODAY), global::unis.presentation.Properties.Resources.btn_day2_2);
            tsNightShift2.SetDivContext(2, MultiLanguage.GetText(MultiLanUnique.TDS_OVERNIGHT), global::unis.presentation.Properties.Resources.btn_day2_3);
            tsOffDay2.SetDivContext(0, MultiLanguage.GetText(MultiLanUnique.TDS_YESTERDAY), global::unis.presentation.Properties.Resources.btn_day2_1);
            tsOffDay2.SetDivContext(1, MultiLanguage.GetText(MultiLanUnique.TDS_TODAY), global::unis.presentation.Properties.Resources.btn_day2_2);
            tsOffDay2.SetDivContext(2, MultiLanguage.GetText(MultiLanUnique.TDS_OVERNIGHT), global::unis.presentation.Properties.Resources.btn_day2_3);


        }




        public void InitControlText()
        {
            lblSetTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_WORKING_TIME);
            lblStartTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_STARTTIME);
            lblEndTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ENDTIME);

            chkTimeBeforeShift.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WT2TIME);
            chkOvertime.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WT3TIME);
            chkNightShift.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WT4TIME);
            chkOffDay.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WT5TIME);



        }

        public void InitFont(Font font)
        {
        }

        public void InitData()
        {
            chkTimeBeforeShift.Checked = false;
            chkOvertime.Checked = false;
            chkNightShift.Checked = false;
            chkOffDay.Checked = false;

            tsTimeBeforeShift1.Time = "00:00";
            tsTimeBeforeShift2.Time = "00:00";

            tsOvertime1.Time = "00:00";
            tsOvertime2.Time = "00:00";

            tsNightShift1.Time = "00:00";
            tsNightShift2.Time = "00:00";

            tsOffDay1.Time = "00:00";
            tsOffDay2.Time = "00:00";
        }

        public void Destroy()
        {
        }

        private void ctmEve_Click(object sender, EventArgs e)
        {

        }

        private void ctmDay_Click(object sender, EventArgs e)
        {

        }

        private void ctmNext_Click(object sender, EventArgs e)
        {

        }

        //private void ucTimeSet1_TimeValueChanged(object sender, EventArgs e)
        //{
        //    string strMsg;
        //    timeLine.ChangeValue(0, 0, tsStart.Hour, tsStart.Minute, tsEnd.Hour, tsEnd.Minute, out strMsg);
        //    timeLine.Refresh();
        //}

        //private void ucTimeSet2_TimeValueChanged(object sender, EventArgs e)
        //{
        //    string strMsg;
        //    timeLine.ChangeValue(0, 0, tsStart.Hour, tsStart.Minute, tsEnd.Hour, tsEnd.Minute, out strMsg);
        //    timeLine.Refresh();
        //}
    }
}

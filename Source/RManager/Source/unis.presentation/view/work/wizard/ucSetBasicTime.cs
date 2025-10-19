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
    public partial class ucSetBasicTime : UserControl, IBasicStyle
    {
        public ucSetBasicTime()
        {
            InitializeComponent();

            tsStart.SetDivContext(0, MultiLanguage.GetText(MultiLanUnique.TDS_YESTERDAY), global::unis.presentation.Properties.Resources.btn_day1_1);
            tsStart.SetDivContext(1, MultiLanguage.GetText(MultiLanUnique.TDS_TODAY), global::unis.presentation.Properties.Resources.btn_day1_2);
            tsStart.SetDivContext(2, MultiLanguage.GetText(MultiLanUnique.TDS_OVERNIGHT), global::unis.presentation.Properties.Resources.btn_day1_3);

            tsEnd.SetDivContext(0, MultiLanguage.GetText(MultiLanUnique.TDS_YESTERDAY), global::unis.presentation.Properties.Resources.btn_day2_1);
            tsEnd.SetDivContext(1, MultiLanguage.GetText(MultiLanUnique.TDS_TODAY), global::unis.presentation.Properties.Resources.btn_day2_2);
            tsEnd.SetDivContext(2, MultiLanguage.GetText(MultiLanUnique.TDS_OVERNIGHT), global::unis.presentation.Properties.Resources.btn_day2_3);
        }

        public void InitControlText()
        {
            lblStartTime.Text = MultiLanguage.GetText(MultiLanUnique.TDC_INTIME);
            lblEndTime.Text = MultiLanguage.GetText(MultiLanUnique.TDC_OUTTIME);

            //ctmEve.Text = MultiLanguage.GetText(MultiLanUnique.TDS_YESTERDAY);
            //ctmDay.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TODAY);
            //ctmNext.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OVERNIGHT);
            //ctmEve1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_YESTERDAY);
            //ctmDay1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TODAY);
            //ctmNext1.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OVERNIGHT);

            lblWorktimeInfo.Text = string.Format("-{0} *{1} +{2}", MultiLanguage.GetText(MultiLanUnique.TDS_YESTERDAY), MultiLanguage.GetText(MultiLanUnique.TDS_TODAY), MultiLanguage.GetText(MultiLanUnique.TDS_OVERNIGHT));
        }

        public void InitFont(Font font)
        {
        }

        public void InitData()
        {
            tsStart.Time = "09:00";
            tsEnd.Time = "18:00";

            timer_msg.Start();
        }

        public void Destroy()
        {
        }

        private void timer_msg_Tick(object sender, EventArgs e)
        {
            if (timer_msg.Interval == 1000)
            {
                timer_msg.Stop();
                picClickInfo.Visible = false;
                return;
            }
            if (picClickInfo.Visible)
            {
                picClickInfo.Visible = false;
                timer_msg.Interval = 500;
            }
            else
            {
                picClickInfo.Visible = true;
                timer_msg.Interval = 1000;
            }
        }

        //private void ctmEve_Click(object sender, EventArgs e)
        //{
        //    tsStart.TimeDivImage = global::unis.presentation.Properties.Resources.btn_day1_1;
        //    tsStart.SelectedDivIndex = 0;
        //}

        //private void ctmDay_Click(object sender, EventArgs e)
        //{
        //    tsStart.TimeDivImage = global::unis.presentation.Properties.Resources.btn_day1_2;
        //    tsStart.SelectedDivIndex = 1;
        //}

        //private void ctmNext_Click(object sender, EventArgs e)
        //{
        //    tsStart.TimeDivImage = global::unis.presentation.Properties.Resources.btn_day1_3;
        //    tsStart.SelectedDivIndex = 2;
        //}

        //private void ctmEve1_Click(object sender, EventArgs e)
        //{
        //    tsEnd.TimeDivImage = global::unis.presentation.Properties.Resources.btn_day2_1;
        //    tsEnd.SelectedDivIndex = 0;
        //}

        //private void ctmDay1_Click(object sender, EventArgs e)
        //{
        //    tsEnd.TimeDivImage = global::unis.presentation.Properties.Resources.btn_day2_2;
        //    tsEnd.SelectedDivIndex = 1;
        //}

        //private void ctmNext1_Click(object sender, EventArgs e)
        //{
        //    tsEnd.TimeDivImage = global::unis.presentation.Properties.Resources.btn_day2_3;
        //    tsEnd.SelectedDivIndex = 2;
        //}




    }
}

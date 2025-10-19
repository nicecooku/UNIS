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
using unis.common.work;

namespace unis.presentation.view.work
{
    public partial class SetDetailWorkShiftFm : BasicStyle3Fm
    {
        public ShiftData SD { get; set; }

        WorkUtil wUtil = new WorkUtil();

        public SetDetailWorkShiftFm()
        {
            InitializeComponent();

            //InitControlText();
        }

        private void SetDetailWorkShiftFm_Load(object sender, EventArgs e)
        {
            cbbShift1Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT0TIME));
            cbbShift1Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT1TIME));
            cbbShift1Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT2TIME));
            cbbShift1Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT3TIME));
            cbbShift1Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT4TIME));
            cbbShift1Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT5TIME));
            cbbShift1Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT6TIME));
            cbbShift2Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT0TIME));
            cbbShift2Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT1TIME));
            cbbShift2Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT2TIME));
            cbbShift2Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT3TIME));
            cbbShift2Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT4TIME));
            cbbShift2Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT5TIME));
            cbbShift2Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT6TIME));
            cbbShift3Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT0TIME));
            cbbShift3Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT1TIME));
            cbbShift3Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT2TIME));
            cbbShift3Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT3TIME));
            cbbShift3Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT4TIME));
            cbbShift3Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT5TIME));
            cbbShift3Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT6TIME));
            cbbShift4Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT0TIME));
            cbbShift4Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT1TIME));
            cbbShift4Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT2TIME));
            cbbShift4Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT3TIME));
            cbbShift4Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT4TIME));
            cbbShift4Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT5TIME));
            cbbShift4Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT6TIME));
            cbbShift5Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT0TIME));
            cbbShift5Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT1TIME));
            cbbShift5Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT2TIME));
            cbbShift5Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT3TIME));
            cbbShift5Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT4TIME));
            cbbShift5Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT5TIME));
            cbbShift5Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT6TIME));

            cbbTime1Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT0));
            cbbTime1Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT1));
            cbbTime1Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT2));
            cbbTime1Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT7));
            cbbTime1Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT8));
            cbbTime1Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT3));
            cbbTime1Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT4));
            cbbTime1Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT5));
            cbbTime1Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT6));
            cbbTime2Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT0));
            cbbTime2Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT1));
            cbbTime2Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT2));
            cbbTime2Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT7));
            cbbTime2Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT8));
            cbbTime2Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT3));
            cbbTime2Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT4));
            cbbTime2Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT5));
            cbbTime2Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT6));
            cbbTime3Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT0));
            cbbTime3Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT1));
            cbbTime3Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT2));
            cbbTime3Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT7));
            cbbTime3Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT8));
            cbbTime3Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT3));
            cbbTime3Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT4));
            cbbTime3Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT5));
            cbbTime3Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT6));
            cbbTime4Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT0));
            cbbTime4Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT1));
            cbbTime4Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT2));
            cbbTime4Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT7));
            cbbTime4Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT8));
            cbbTime4Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT3));
            cbbTime4Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT4));
            cbbTime4Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT5));
            cbbTime4Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT6));
            cbbTime5Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT0));
            cbbTime5Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT1));
            cbbTime5Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT2));
            cbbTime5Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT7));
            cbbTime5Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT8));
            cbbTime5Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT3));
            cbbTime5Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT4));
            cbbTime5Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT5));
            cbbTime5Unit.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT6));

            cbbShift1Work.Enabled = false;
            cbbShift2Work.Enabled = false;
            cbbShift3Work.Enabled = false;
            cbbShift4Work.Enabled = false;
            cbbShift5Work.Enabled = false;

            // 구간 삽입
            cbbShift1Range.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_RANGE0)); // 전체구간 삽입
            cbbShift2Range.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_RANGE0));
            cbbShift3Range.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_RANGE0));
            cbbShift4Range.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_RANGE0));
            cbbShift5Range.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_RANGE0));
            if (SD.Range1TM1 != -1 && SD.Range1TM2 != 0)
            {
                cbbShift1Range.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_RANGE1));
                cbbShift2Range.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_RANGE1));
                cbbShift3Range.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_RANGE1));
                cbbShift4Range.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_RANGE1));
                cbbShift5Range.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_RANGE1));
            }
            if (SD.Range2TM1 != -1 && SD.Range2TM2 != 0)
            {
                cbbShift1Range.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_RANGE2));
                cbbShift2Range.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_RANGE2));
                cbbShift3Range.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_RANGE2));
                cbbShift4Range.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_RANGE2));
                cbbShift5Range.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_RANGE2));
            }
            if (SD.Range3TM1 != -1 && SD.Range3TM2 != 0)
            {
                cbbShift1Range.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_RANGE3));
                cbbShift2Range.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_RANGE3));
                cbbShift3Range.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_RANGE3));
                cbbShift4Range.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_RANGE3));
                cbbShift5Range.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_RANGE3));
            }

            RefreshData();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            // Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DETAIL_WORK_SHIFT);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_DETAIL_WORK_SHIFT);

            // Text 변경
            btnSet.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET);
            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CANCEL);
            lblShift1Work.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_WORK);
            lblShift2Work.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_WORK);
            lblShift3Work.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_WORK);
            lblShift4Work.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_WORK);
            lblShift5Work.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_WORK);
            lblTime1Unit.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT);
            lblTime2Unit.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT);
            lblTime3Unit.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT);
            lblTime4Unit.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT);
            lblTime5Unit.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_UNIT);
            lblTime1Min.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MIN);
            lblTime2Min.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MIN);
            lblTime3Min.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MIN);
            lblTime4Min.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MIN);
            lblTime5Min.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MIN);
            lblTime1Max.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MAX);
            lblTime2Max.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MAX);
            lblTime3Max.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MAX);
            lblTime4Max.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MAX);
            lblTime5Max.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MAX);
            lblTime1Rate.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_RATE);
            lblTime2Rate.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_RATE);
            lblTime3Rate.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_RATE);
            lblTime4Rate.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_RATE);
            lblTime5Rate.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME_RATE);
            lblPercent1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PERCENT);
            lblPercent2.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PERCENT);
            lblPercent3.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PERCENT);
            lblPercent4.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PERCENT);
            lblPercent5.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PERCENT);
            lblSelecteRange1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SELECT_RANGE);
            lblSelecteRange2.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SELECT_RANGE);
            lblSelecteRange3.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SELECT_RANGE);
            lblSelecteRange4.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SELECT_RANGE);
            lblSelecteRange5.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SELECT_RANGE);
            chkShift1AutoOut.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_AUTOOUT);
            chkShift2AutoOut.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_AUTOOUT);
            chkShift3AutoOut.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_AUTOOUT);
            chkShift4AutoOut.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_AUTOOUT);
            chkShift5AutoOut.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_AUTOOUT);

            // Frame 변경
            grbShift1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET1);
            grbShift2.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET2);
            grbShift3.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET3);
            grbShift4.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET4);
            grbShift5.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET5);

        }

        public override void InitFont()
        {
            base.InitFont();
            this.Font = base.Font;
            grbShift1.Font = base.Font;
            grbShift2.Font = base.Font;
            grbShift3.Font = base.Font;
            grbShift4.Font = base.Font;
            grbShift5.Font = base.Font;

            btnSet.Font = Font;
            btnCancel.Font = Font;
        }

        private void RefreshData()
        {
            cbbShift1Work.SelectedIndex = SD.SF1.Work;
            cbbTime1Unit.Text = wUtil.GetTimeUnitStringFromValue(SD.SF1.Unit);
            txtTime1Min.Text = wUtil.ConvHHMMfromMinute(SD.SF1.Min);
            txtTime1Max.Text = wUtil.ConvHHMMfromMinute(SD.SF1.Max);
            txtTime1Rate.Text = SD.SF1.Rate.ToString();
            cbbShift1Range.SelectedIndex = SD.SF1.Range;
            chkShift1AutoOut.Checked = SD.SF1.AutoOut == 0 ? false : true;
            if (cbbShift1Work.SelectedIndex == 0)
            {
                cbbTime1Unit.Enabled = false;
                txtTime1Min.Enabled = false;
                txtTime1Max.Enabled = false;
                txtTime1Rate.Enabled = false;
                cbbShift1Range.Enabled = false;
                chkShift1AutoOut.Enabled = false;
            }

            cbbShift2Work.SelectedIndex = SD.SF2.Work;
            cbbTime2Unit.Text = wUtil.GetTimeUnitStringFromValue(SD.SF2.Unit);
            txtTime2Min.Text = wUtil.ConvHHMMfromMinute(SD.SF2.Min);
            txtTime2Max.Text = wUtil.ConvHHMMfromMinute(SD.SF2.Max);
            txtTime2Rate.Text = SD.SF2.Rate.ToString();
            cbbShift2Range.SelectedIndex = SD.SF2.Range;
            chkShift2AutoOut.Checked = SD.SF2.AutoOut == 0 ? false : true;
            if (cbbShift2Work.SelectedIndex == 0)
            {
                cbbTime2Unit.Enabled = false;
                txtTime2Min.Enabled = false;
                txtTime2Max.Enabled = false;
                txtTime2Rate.Enabled = false;
                cbbShift2Range.Enabled = false;
                chkShift2AutoOut.Enabled = false;
            }
            cbbShift3Work.SelectedIndex = SD.SF3.Work;
            cbbTime3Unit.Text = wUtil.GetTimeUnitStringFromValue(SD.SF3.Unit);
            txtTime3Min.Text = wUtil.ConvHHMMfromMinute(SD.SF3.Min);
            txtTime3Max.Text = wUtil.ConvHHMMfromMinute(SD.SF3.Max);
            txtTime3Rate.Text = SD.SF3.Rate.ToString();
            cbbShift3Range.SelectedIndex = SD.SF3.Range;
            chkShift3AutoOut.Checked = SD.SF3.AutoOut == 0 ? false : true;
            if (cbbShift3Work.SelectedIndex == 0)
            {
                cbbTime3Unit.Enabled = false;
                txtTime3Min.Enabled = false;
                txtTime3Max.Enabled = false;
                txtTime3Rate.Enabled = false;
                cbbShift3Range.Enabled = false;
                chkShift3AutoOut.Enabled = false;
            }

            cbbShift4Work.SelectedIndex = SD.SF4.Work;
            cbbTime4Unit.Text = wUtil.GetTimeUnitStringFromValue(SD.SF4.Unit);
            txtTime4Min.Text = wUtil.ConvHHMMfromMinute(SD.SF4.Min);
            txtTime4Max.Text = wUtil.ConvHHMMfromMinute(SD.SF4.Max);
            txtTime4Rate.Text = SD.SF4.Rate.ToString();
            cbbShift4Range.SelectedIndex = SD.SF4.Range;
            chkShift4AutoOut.Checked = SD.SF4.AutoOut == 0 ? false : true;
            if (cbbShift4Work.SelectedIndex == 0)
            {
                cbbTime4Unit.Enabled = false;
                txtTime4Min.Enabled = false;
                txtTime4Max.Enabled = false;
                txtTime4Rate.Enabled = false;
                cbbShift4Range.Enabled = false;
                chkShift4AutoOut.Enabled = false;
            }

            cbbShift5Work.SelectedIndex = SD.SF5.Work;
            cbbTime5Unit.Text = wUtil.GetTimeUnitStringFromValue(SD.SF5.Unit);
            txtTime5Min.Text = wUtil.ConvHHMMfromMinute(SD.SF5.Min);
            txtTime5Max.Text = wUtil.ConvHHMMfromMinute(SD.SF5.Max);
            txtTime5Rate.Text = SD.SF5.Rate.ToString();
            cbbShift5Range.SelectedIndex = SD.SF5.Range;
            chkShift5AutoOut.Checked = SD.SF5.AutoOut == 0 ? false : true;
            if (cbbShift5Work.SelectedIndex == 0)
            {
                cbbTime5Unit.Enabled = false;
                txtTime5Min.Enabled = false;
                txtTime5Max.Enabled = false;
                txtTime5Rate.Enabled = false;
                cbbShift5Range.Enabled = false;
                chkShift5AutoOut.Enabled = false;
            }
            // 다중 출퇴근 구간 지정
            if (SD.MultiRange == 0) // 단일 출퇴근 구간
            {
                cbbShift1Range.Enabled = false;
                cbbShift2Range.Enabled = false;
                cbbShift3Range.Enabled = false;
                cbbShift4Range.Enabled = false;
                cbbShift5Range.Enabled = false;
                chkShift1AutoOut.Enabled = false;
                chkShift2AutoOut.Enabled = false;
                chkShift3AutoOut.Enabled = false;
                chkShift4AutoOut.Enabled = false;
                chkShift5AutoOut.Enabled = false;
            }

            cbbShift1Range_SelectedIndexChanged(this, new EventArgs());
            cbbShift2Range_SelectedIndexChanged(this, new EventArgs());
            cbbShift3Range_SelectedIndexChanged(this, new EventArgs());
            cbbShift4Range_SelectedIndexChanged(this, new EventArgs());
            cbbShift5Range_SelectedIndexChanged(this, new EventArgs());
        }

        private void cbbShift1Range_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbShift1Range.SelectedIndex == 0)
            {
                chkShift1AutoOut.Checked = false;
                chkShift1AutoOut.Enabled = false;
            }
            else
            {
                chkShift1AutoOut.Enabled = true;
            }
        }

        private void cbbShift2Range_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbShift2Range.SelectedIndex == 0)
            {
                chkShift2AutoOut.Checked = false;
                chkShift2AutoOut.Enabled = false;
            }
            else
            {
                chkShift2AutoOut.Enabled = true;
            }
        }

        private void cbbShift3Range_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbShift3Range.SelectedIndex == 0)
            {
                chkShift3AutoOut.Checked = false;
                chkShift3AutoOut.Enabled = false;
            }
            else
            {
                chkShift3AutoOut.Enabled = true;
            }
        }

        private void cbbShift4Range_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbShift4Range.SelectedIndex == 0)
            {
                chkShift4AutoOut.Checked = false;
                chkShift4AutoOut.Enabled = false;
            }
            else
            {
                chkShift4AutoOut.Enabled = true;
            }
        }

        private void cbbShift5Range_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbShift5Range.SelectedIndex == 0)
            {
                chkShift5AutoOut.Checked = false;
                chkShift5AutoOut.Enabled = false;
            }
            else
            {
                chkShift5AutoOut.Enabled = true;
            }
        }

        private void btnSet_Click(object sender, EventArgs e)
        {
            //string str;

            SD.SF1.Work = cbbShift1Work.SelectedIndex;
            SD.SF1.Unit = wUtil. GetTimeUnitValueFromString(cbbTime1Unit.Text);
            if ((SD.SF1.Min = wUtil.ConvHHMMtoMinute(txtTime1Min.Text)) < 0)
            {
                 txtTime1Min.Focus();
                 MessageBoxEx.Show(string.Format("{0}([{1}] : {2}) \n{3}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET1), MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MIN), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2)));
                 return;
            }
            if ((SD.SF1.Max = wUtil.ConvHHMMtoMinute(txtTime1Max.Text)) < 0)
            {
                 txtTime1Max.Focus();
                MessageBoxEx.Show(string.Format("{0}([{1}] : {2}) \n{3}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET1), MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MAX), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2)));
                 return;
            }
            SD.SF1.Rate = Convert.ToInt32(txtTime1Rate.Text);
            SD.SF1.Range = cbbShift1Range.SelectedIndex;
            SD.SF1.AutoOut = chkShift1AutoOut.Checked==false?0:1;

            SD.SF2.Work = cbbShift2Work.SelectedIndex;
            SD.SF2.Unit = wUtil.GetTimeUnitValueFromString(cbbTime2Unit.Text);
            if ((SD.SF2.Min = wUtil.ConvHHMMtoMinute(txtTime2Min.Text)) < 0)
            {
                txtTime2Min.Focus();
                MessageBoxEx.Show(string.Format("{0}([{1}] : {2}) \n{3}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET2), MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MIN), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2)));
                 return;
            }
            if ((SD.SF2.Max = wUtil.ConvHHMMtoMinute(txtTime2Max.Text)) < 0)
            {
                 txtTime2Max.Focus();
                MessageBoxEx.Show(string.Format("{0}([{1}] : {2}) \n{3}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET2), MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MAX), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2)));
                 return;
            }
            SD.SF2.Rate = Convert.ToInt32(txtTime2Rate.Text);
            SD.SF2.Range = cbbShift2Range.SelectedIndex;
            SD.SF2.AutoOut = chkShift2AutoOut.Checked==false?0:1;

            SD.SF3.Work = cbbShift3Work.SelectedIndex;
            SD.SF3.Unit = wUtil.GetTimeUnitValueFromString(cbbTime3Unit.Text);
            if ((SD.SF3.Min = wUtil.ConvHHMMtoMinute(txtTime3Min.Text)) < 0)
            {
                 txtTime3Min.Focus();
                MessageBoxEx.Show(string.Format("{0}([{1}] : {2}) \n{3}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET3), MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MIN), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2)));
                 return;
            }
            if ((SD.SF3.Max = wUtil.ConvHHMMtoMinute(txtTime3Max.Text)) < 0)
            {
                txtTime3Max.Focus();
                MessageBoxEx.Show(string.Format("{0}([{1}] : {2}) \n{3}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET3), MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MAX), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2)));
                 return;
            }
            SD.SF3.Rate = Convert.ToInt32(txtTime3Rate.Text);
            SD.SF3.Range = cbbShift3Range.SelectedIndex;
            SD.SF3.AutoOut = chkShift3AutoOut.Checked==false?0:1;

            SD.SF4.Work = cbbShift4Work.SelectedIndex;
            SD.SF4.Unit = wUtil.GetTimeUnitValueFromString(cbbTime4Unit.Text);
            if ((SD.SF4.Min = wUtil.ConvHHMMtoMinute(txtTime4Min.Text)) < 0)
            {
                 txtTime4Min.Focus();
                MessageBoxEx.Show(string.Format("{0}([{1}] : {2}) \n{3}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET4), MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MIN), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2)));
                 return;
            }
            if ((SD.SF4.Max = wUtil.ConvHHMMtoMinute(txtTime4Max.Text)) < 0)
            {
                txtTime4Max.Focus();
                MessageBoxEx.Show(string.Format("{0}([{1}] : {2}) \n{3}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET4), MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MAX), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2)));
                 return;
            }
            SD.SF4.Rate = Convert.ToInt32(txtTime4Rate.Text);
            SD.SF4.Range = cbbShift4Range.SelectedIndex;
            SD.SF4.AutoOut = chkShift4AutoOut.Checked==false?0:1;

            SD.SF5.Work = cbbShift5Work.SelectedIndex;
            SD.SF5.Unit = wUtil.GetTimeUnitValueFromString(cbbTime5Unit.Text);
            if ((SD.SF5.Min = wUtil.ConvHHMMtoMinute(txtTime5Min.Text)) < 0)
            {
                 txtTime5Min.Focus();
                MessageBoxEx.Show(string.Format("{0}([{1}] : {2}) \n{3}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET5), MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MIN), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2)));
                 return;
            }
            if ((SD.SF5.Max = wUtil.ConvHHMMtoMinute(txtTime5Max.Text)) < 0)
            {
                 txtTime5Max.Focus();
                MessageBoxEx.Show(string.Format("{0}([{1}] : {2}) \n{3}", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_ERROR), MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET5), MultiLanguage.GetText(MultiLanUnique.TDC_TIME_MAX), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2)));
                 return;
            }
            SD.SF5.Rate = Convert.ToInt32(txtTime5Rate.Text);
            SD.SF5.Range = cbbShift5Range.SelectedIndex;
            SD.SF5.AutoOut = chkShift5AutoOut.Checked==false?0:1;

            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

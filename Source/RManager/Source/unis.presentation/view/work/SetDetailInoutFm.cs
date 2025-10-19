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
    public partial class SetDetailInoutFm : BasicStyle3Fm
    {
        public ShiftData SD { get; set; }

        WorkUtil wUtil = new WorkUtil();

        public SetDetailInoutFm()
        {
            InitializeComponent();

            cbbExceptRtnMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_MODE0));
            cbbExceptRtnMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_MODE2));
            cbbExceptInMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_MODE0));
            cbbExceptInMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_MODE3));

            //InitControlText();         

        }

        private void SetDetailInoutFm_Load(object sender, EventArgs e)
        {
            RefreshData();
        }

        public override void InitControlText()
        {
            base.InitControlText();

            // Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DETAIL_INOUT);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_DETAIL_INOUT);

            // Text 변경            
            lblRangeTime.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RANGE_TIME);
            chkAutoIn.Text = MultiLanguage.GetText(MultiLanUnique.TDC_AUTO_IN);
            chkAutoOut.Text = MultiLanguage.GetText(MultiLanUnique.TDC_AUTO_OUT);
            chkRange1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RANGE1);
            chkRange2.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RANGE2);
            chkRange3.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RANGE3);
            chkRange4.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RANGE4);
            chkExcept1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT1_TIME);
            chkExcept2.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT2_TIME);
            chkExcept3.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT3_TIME);
            chkExcept4.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT4_TIME);
            chkExcept5.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT5_TIME);
            chkExceptExit.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT_EXIT);
            lblExceptRtnMode.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT_RTN_MODE);
            chkExceptOut.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT_OUT);
            lblExceptInMode.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT_IN_MODE);
            lblFromTo.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);
            lblFromTo1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);
            lblFromTo2.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);
            lblFromTo3.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);
            lblFromTo4.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);
            lblFromTo5.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);
            lblFromTo6.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);
            lblFromTo7.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);
            lblFromTo8.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);
            lblFromTo9.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);
            btnApply.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET);
            btnCancel.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CANCEL);

            // Frame 변경
            grbAutoRecord.Text = MultiLanguage.GetText(MultiLanUnique.TDC_AUTO_RECORD);
            grbExceptTime.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT_TIME);
            grbExceptRecord.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT_RECORD);
            grbMultiRange.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_MULTI_RANGE);

        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;
            grbAutoRecord.Font = base.Font;
            grbExceptRecord.Font = base.Font;
            grbExceptTime.Font = base.Font;
            grbMultiRange.Font = base.Font;

            btnApply.Font = Font;
            btnCancel.Font = Font;
        }

        private void RefreshData()
        {
            txtRangeTm1.Text = wUtil.ConvDHHMMfromMinute(SD.RangeTime1);
            txtRangeTm2.Text = wUtil.ConvDHHMMfromMinute(SD.RangeTime2);

            if (SD.MultiRange == 0) // 단일구간 적용
            {
                chkRange1.Enabled = false;
                chkRange2.Enabled = false;
                chkRange3.Enabled = false;
                chkRange4.Enabled = false;

                chkRange1.Checked = chkRange2.Checked = chkRange3.Checked = chkRange4.Checked = false;
                txtRange1Tm1.Text = txtRange1Tm2.Text = " 00:00";
                txtRange2Tm1.Text = txtRange2Tm2.Text = " 00:00";
                txtRange3Tm1.Text = txtRange3Tm2.Text = " 00:00";
                txtRange4Tm1.Text = txtRange4Tm2.Text = " 00:00";
                // 자동 기록 생성
                if (SD.AutoInTime == -1)
                {
                    chkAutoIn.Checked = false;
                    txtAutoInTime.Text = " 00:00";
                }
                else
                {
                    chkAutoIn.Checked = true;
                    txtAutoInTime.Text = wUtil.ConvDHHMMfromMinute(SD.AutoInTime);
                }
                if (SD.AutoOutTime == -1)
                {
                    chkAutoOut.Checked = false;
                    txtAutoOutTime.Text = " 00:00";
                }
                else
                {
                    chkAutoOut.Checked = true;
                    txtAutoOutTime.Text = wUtil.ConvDHHMMfromMinute(SD.AutoOutTime);
                }
            }
            else // 다중 구간 적용
            {
                if (SD.Range1TM1 == -1 || SD.Range1TM2 == -1)
                {
                    chkRange1.Checked = false;
                    txtRange1Tm1.Text = txtRange1Tm2.Text = " 00:00";
                }
                else
                {
                    chkRange1.Checked = true;
                    txtRange1Tm1.Text = wUtil.ConvDHHMMfromMinute(SD.Range1TM1);
                    txtRange1Tm2.Text = wUtil.ConvDHHMMfromMinute(SD.Range1TM2);
                }
                if (SD.Range2TM1 == -1 || SD.Range2TM2 == -1)
                {
                    chkRange2.Checked = false;
                    txtRange2Tm1.Text = txtRange2Tm2.Text = " 00:00";
                }
                else
                {
                    chkRange2.Checked = true;
                    txtRange2Tm1.Text = wUtil.ConvDHHMMfromMinute(SD.Range2TM1);
                    txtRange2Tm2.Text = wUtil.ConvDHHMMfromMinute(SD.Range2TM2);
                }
                if (SD.Range3TM1 == -1 || SD.Range3TM2 == -1)
                {
                    chkRange3.Checked = false;
                    txtRange3Tm1.Text = txtRange3Tm2.Text = " 00:00";
                }
                else
                {
                    chkRange3.Checked = true;
                    txtRange3Tm1.Text = wUtil.ConvDHHMMfromMinute(SD.Range3TM1);
                    txtRange3Tm2.Text = wUtil.ConvDHHMMfromMinute(SD.Range3TM2);
                }
                if (SD.Range4TM1 == -1 || SD.Range4TM2 == -1)
                {
                    chkRange4.Checked = false;
                    txtRange4Tm1.Text = txtRange4Tm2.Text = " 00:00";
                }
                else
                {
                    chkRange4.Checked = true;
                    txtRange4Tm1.Text = wUtil.ConvDHHMMfromMinute(SD.Range4TM1);
                    txtRange4Tm2.Text = wUtil.ConvDHHMMfromMinute(SD.Range4TM2);
                }
                // 자동 기록 생성 ==> 미사용
                chkAutoIn.Enabled = false;
                chkAutoOut.Enabled = false;
                chkAutoIn.Checked = false;
                chkAutoOut.Checked = false;
            }

            // 고정 제외시간 셋팅
            if (SD.Except1TM1 == -1 || SD.Except1TM2 == -1)
            {
                chkExcept1.Checked = false;
                txtExcept1Tm1.Text = txtExcept1Tm2.Text = " 00:00";
            }
            else
            {
                chkExcept1.Checked = true;
                txtExcept1Tm1.Text = wUtil.ConvDHHMMfromMinute(SD.Except1TM1);
                txtExcept1Tm2.Text = wUtil.ConvDHHMMfromMinute(SD.Except1TM2);
            }
            if (SD.Except2TM1 == -1 || SD.Except2TM2 == -1)
            {
                chkExcept2.Checked = false;
                txtExcept2Tm1.Text = txtExcept2Tm2.Text = " 00:00";
            }
            else
            {
                chkExcept2.Checked = true;
                txtExcept2Tm1.Text = wUtil.ConvDHHMMfromMinute(SD.Except2TM1);
                txtExcept2Tm2.Text = wUtil.ConvDHHMMfromMinute(SD.Except2TM2);
            }
            if (SD.Except3TM1 == -1 || SD.Except3TM2 == -1)
            {
                chkExcept3.Checked = false;
                txtExcept3Tm1.Text = txtExcept3Tm2.Text = " 00:00";
            }
            else
            {
                chkExcept3.Checked = true;
                txtExcept3Tm1.Text = wUtil.ConvDHHMMfromMinute(SD.Except3TM1);
                txtExcept3Tm2.Text = wUtil.ConvDHHMMfromMinute(SD.Except3TM2);
            }
            if (SD.Except4TM1 == -1 || SD.Except4TM2 == -1)
            {
                chkExcept4.Checked = false;
                txtExcept4Tm1.Text = txtExcept4Tm2.Text = " 00:00";
            }
            else
            {
                chkExcept4.Checked = true;
                txtExcept4Tm1.Text = wUtil.ConvDHHMMfromMinute(SD.Except4TM1);
                txtExcept4Tm2.Text = wUtil.ConvDHHMMfromMinute(SD.Except4TM2);
            }
            if (SD.Except5TM1 == -1 || SD.Except5TM2 == -1)
            {
                chkExcept5.Checked = false;
                txtExcept5Tm1.Text = txtExcept5Tm2.Text = " 00:00";
            }
            else
            {
                chkExcept5.Checked = true;
                txtExcept5Tm1.Text = wUtil.ConvDHHMMfromMinute(SD.Except5TM1);
                txtExcept5Tm2.Text = wUtil.ConvDHHMMfromMinute(SD.Except5TM2);
            }

            // 기록 제외시간 셋팅
            if (SD.ExceptExit == 0) chkExceptExit.Checked = false;
            else chkExceptExit.Checked = true;
            cbbExceptRtnMode.SelectedIndex = SD.ExceptRtnMode;
            if (SD.ExceptOut == 0) chkExceptOut.Checked = false;
            else chkExceptOut.Checked = true;
            cbbExceptInMode.SelectedIndex = SD.ExceptInMode;


            chkAutoIn_CheckedChanged(this, new EventArgs());
            chkAutoOut_CheckedChanged(this, new EventArgs());
            chkRange1_CheckedChanged(this, new EventArgs());
            chkRange2_CheckedChanged(this, new EventArgs());
            chkRange3_CheckedChanged(this, new EventArgs());
            chkRange4_CheckedChanged(this, new EventArgs());
            chkExcept1_CheckedChanged(this, new EventArgs());
            chkExcept2_CheckedChanged(this, new EventArgs());
            chkExcept3_CheckedChanged(this, new EventArgs());
            chkExcept4_CheckedChanged(this, new EventArgs());
            chkExcept5_CheckedChanged(this, new EventArgs());
            chkExceptExit_CheckedChanged(this, new EventArgs());
            chkExceptOut_CheckedChanged(this, new EventArgs());
        }

        private void chkAutoIn_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAutoIn.Checked)
            {
                txtAutoInTime.Enabled = true;
            }
            else
            {
                txtAutoInTime.Enabled = false;
                txtAutoInTime.Text = " 00:00";
            }
        }

        private void chkAutoOut_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAutoOut.Checked)
            {
                txtAutoOutTime.Enabled = true;
            }
            else
            {
                txtAutoOutTime.Enabled = false;
                txtAutoOutTime.Text = " 00:00";
            }
        }

        private void chkExceptExit_CheckedChanged(object sender, EventArgs e)
        {
            if (chkExceptExit.Checked)
            {
                cbbExceptRtnMode.Enabled = true;
            }
            else
            {
                cbbExceptRtnMode.Enabled = false;
                cbbExceptRtnMode.SelectedIndex = 0;
            }
        }

        private void chkExceptOut_CheckedChanged(object sender, EventArgs e)
        {
            if (chkExceptOut.Checked)
            {
                cbbExceptInMode.Enabled = true;
            }
            else
            {
                cbbExceptInMode.Enabled = false;
                cbbExceptInMode.SelectedIndex = 0;
            }
        }

        private void chkExcept1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkExcept1.Checked)
            {
                txtExcept1Tm1.Enabled = true;
                txtExcept1Tm2.Enabled = true;
            }
            else
            {
                txtExcept1Tm1.Enabled = false;
                txtExcept1Tm2.Enabled = false;
            }
        }

        private void chkExcept2_CheckedChanged(object sender, EventArgs e)
        {
            if (chkExcept2.Checked)
            {
                txtExcept2Tm1.Enabled = true;
                txtExcept2Tm2.Enabled = true;
            }
            else
            {
                txtExcept2Tm1.Enabled = false;
                txtExcept2Tm2.Enabled = false;
            }
        }

        private void chkExcept3_CheckedChanged(object sender, EventArgs e)
        {
            if (chkExcept3.Checked)
            {
                txtExcept3Tm1.Enabled = true;
                txtExcept3Tm2.Enabled = true;
            }
            else
            {
                txtExcept3Tm1.Enabled = false;
                txtExcept3Tm2.Enabled = false;
            }
        }

        private void chkExcept4_CheckedChanged(object sender, EventArgs e)
        {
            if (chkExcept4.Checked)
            {
                txtExcept4Tm1.Enabled = true;
                txtExcept4Tm2.Enabled = true;
            }
            else
            {
                txtExcept4Tm1.Enabled = false;
                txtExcept4Tm2.Enabled = false;
            }
        }

        private void chkExcept5_CheckedChanged(object sender, EventArgs e)
        {
            if (chkExcept5.Checked)
            {
                txtExcept5Tm1.Enabled = true;
                txtExcept5Tm2.Enabled = true;
            }
            else
            {
                txtExcept5Tm1.Enabled = false;
                txtExcept5Tm2.Enabled = false;
            }
        }

        private void chkRange1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkRange1.Checked)
            {
                txtRange1Tm1.Enabled = true;
                txtRange1Tm2.Enabled = true;
            }
            else
            {
                txtRange1Tm1.Enabled = false;
                txtRange1Tm2.Enabled = false;
            }
        }

        private void chkRange2_CheckedChanged(object sender, EventArgs e)
        {
            if (chkRange1.Checked)
            {
                txtRange2Tm1.Enabled = true;
                txtRange2Tm2.Enabled = true;
            }
            else
            {
                txtRange2Tm1.Enabled = false;
                txtRange2Tm2.Enabled = false;
            }
        }

        private void chkRange3_CheckedChanged(object sender, EventArgs e)
        {
            if (chkRange1.Checked)
            {
                txtRange3Tm1.Enabled = true;
                txtRange3Tm2.Enabled = true;
            }
            else
            {
                txtRange3Tm1.Enabled = false;
                txtRange3Tm2.Enabled = false;
            }
        }

        private void chkRange4_CheckedChanged(object sender, EventArgs e)
        {
            if (chkRange1.Checked)
            {
                txtRange4Tm1.Enabled = true;
                txtRange4Tm2.Enabled = true;
            }
            else
            {
                txtRange4Tm1.Enabled = false;
                txtRange4Tm2.Enabled = false;
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            //string str;
            // 전체 가능 구간 check
            if ((SD.RangeTime1 = wUtil.ConvDHHMMtoMinute(txtRangeTm1.Text)) < 0)
            {
                txtRangeTm1.Focus();
                MessageBoxEx.Show(string.Format("[{0}] : {1} \n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_RANGE_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE1)));
                return;
            }
            if ((SD.RangeTime2 = wUtil.ConvDHHMMtoMinute(txtRangeTm2.Text)) < 0)
            {
                txtRangeTm2.Focus();
                MessageBoxEx.Show(string.Format("[{0}] : {1} \n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_RANGE_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE1)));
                return;
            }
            if (SD.RangeTime1 >= SD.RangeTime2)
            {
                txtRangeTm1.Focus();
                MessageBoxEx.Show(string.Format("[{0}] : {1}", MultiLanguage.GetText(MultiLanUnique.TDC_RANGE_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_RANGE)));
                return;
            }
            // 세부 시간항목 체크
            // 자동 출퇴근 처리
            int nAutoinTime = SD.AutoInTime;
            int nAutoOutTime = SD.AutoOutTime;
            if (!GetClockTime(chkAutoIn.Checked, ref nAutoinTime, txtAutoInTime, SD.RangeTime1, SD.RangeTime2, MultiLanguage.GetText(MultiLanUnique.TDC_AUTO_IN)))
                return;
            SD.AutoInTime = nAutoinTime;
            if (!GetClockTime(chkAutoOut.Checked, ref nAutoOutTime, txtAutoOutTime, SD.RangeTime1, SD.RangeTime2, MultiLanguage.GetText(MultiLanUnique.TDC_AUTO_OUT)))
                return;
            SD.AutoOutTime = nAutoOutTime;

            // 기록 제외 시간 처리
            if (chkExceptExit.Checked) SD.ExceptExit = 1;
            else SD.ExceptExit = 0;
            SD.ExceptRtnMode = cbbExceptRtnMode.SelectedIndex;
            if (chkExceptOut.Checked) SD.ExceptOut = 1;
            else SD.ExceptOut = 0;
            SD.ExceptInMode = cbbExceptInMode.SelectedIndex;

            // 고정 제외 시간 처리
            int nExcept1tm1 = SD.Except1TM1; int nExcept1tm2 = SD.Except1TM2;
            int nExcept2tm1 = SD.Except2TM1; int nExcept2tm2 = SD.Except2TM2;
            int nExcept3tm1 = SD.Except3TM1; int nExcept3tm2 = SD.Except3TM2;
            int nExcept4tm1 = SD.Except4TM1; int nExcept4tm2 = SD.Except4TM2;
            int nExcept5tm1 = SD.Except5TM1; int nExcept5tm2 = SD.Except5TM2;

            if (!GetAreaTimes(chkExcept1.Checked, ref nExcept1tm1, ref nExcept1tm2, txtExcept1Tm1, txtExcept1Tm2, SD.RangeTime1, SD.RangeTime2, MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT1_TIME))) return;
            if (!GetAreaTimes(chkExcept2.Checked, ref nExcept2tm1, ref nExcept2tm2, txtExcept2Tm1, txtExcept2Tm2, SD.RangeTime1, SD.RangeTime2, MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT2_TIME))) return;
            if (!GetAreaTimes(chkExcept3.Checked, ref nExcept3tm1, ref nExcept3tm2, txtExcept3Tm1, txtExcept3Tm2, SD.RangeTime1, SD.RangeTime2, MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT3_TIME))) return;
            if (!GetAreaTimes(chkExcept4.Checked, ref nExcept4tm1, ref nExcept4tm2, txtExcept4Tm1, txtExcept4Tm2, SD.RangeTime1, SD.RangeTime2, MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT4_TIME))) return;
            if (!GetAreaTimes(chkExcept5.Checked, ref nExcept5tm1, ref nExcept5tm2, txtExcept5Tm1, txtExcept5Tm2, SD.RangeTime1, SD.RangeTime2, MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT5_TIME))) return;

            SD.Except1TM1 = nExcept1tm1; SD.Except1TM2 = nExcept1tm2;
            SD.Except2TM1 = nExcept2tm1; SD.Except2TM2 = nExcept2tm2;
            SD.Except3TM1 = nExcept3tm1; SD.Except3TM2 = nExcept3tm2;
            SD.Except4TM1 = nExcept4tm1; SD.Except4TM2 = nExcept4tm2;
            SD.Except5TM1 = nExcept5tm1; SD.Except5TM2 = nExcept5tm2;


            // 다중 구간 시간범위 체크
            int nRange1tm1 = SD.Range1TM1; int nRange1tm2 = SD.Range1TM2;
            int nRange2tm1 = SD.Range2TM1; int nRange2tm2 = SD.Range2TM2;
            int nRange3tm1 = SD.Range3TM1; int nRange3tm2 = SD.Range3TM2;
            int nRange4tm1 = SD.Range4TM1; int nRange4tm2 = SD.Range4TM2;

            if (!GetAreaTimes(chkRange1.Checked, ref nRange1tm1, ref nRange1tm2, txtRange1Tm1, txtRange1Tm2, SD.RangeTime1, SD.RangeTime2, MultiLanguage.GetText(MultiLanUnique.TDC_RANGE1))) return;
            if (!GetAreaTimes(chkRange2.Checked, ref  nRange2tm1, ref  nRange2tm2, txtRange2Tm1, txtRange2Tm2, SD.RangeTime1, SD.RangeTime2, MultiLanguage.GetText(MultiLanUnique.TDC_RANGE2))) return;
            if (!GetAreaTimes(chkRange3.Checked, ref nRange3tm1, ref nRange3tm2, txtRange3Tm1, txtRange3Tm2, SD.RangeTime1, SD.RangeTime2, MultiLanguage.GetText(MultiLanUnique.TDC_RANGE3))) return;
            if (!GetAreaTimes(chkRange4.Checked, ref nRange4tm1, ref  nRange4tm2, txtRange4Tm1, txtRange4Tm2, SD.RangeTime1, SD.RangeTime2, MultiLanguage.GetText(MultiLanUnique.TDC_RANGE4))) return;

            SD.Range1TM1 = nRange1tm1; SD.Range1TM2 = nRange1tm2;
            SD.Range2TM1 = nRange2tm1; SD.Range2TM2 = nRange2tm2;
            SD.Range3TM1 = nRange3tm1; SD.Range3TM2 = nRange3tm2;
            SD.Range4TM1 = nRange4tm1; SD.Range4TM2 = nRange4tm2;

            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private bool GetClockTime(bool fCheck, ref int tm, TextBox pCtrl, int tmMin, int tmMax, string sTimeName)
        {
            string strTM;
            strTM = pCtrl.Text;
            if (fCheck)
            {
                if ((tm = wUtil.ConvDHHMMtoMinute(strTM)) < 0)
                {
                    pCtrl.Focus();
                    MessageBoxEx.Show(string.Format("[{0}] : {1} \n{2}", sTimeName, MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE1)));
                    return false;
                }
                if ((tm < tmMin) || (tm > tmMax))
                {
                    pCtrl.Focus();
                    MessageBoxEx.Show(string.Format("[{0}] : {1}", sTimeName, MultiLanguage.GetText(MultiLanUnique.TDS_OUTOF_AREA)));
                    return false;
                }
            }
            else tm = -1;
            return true;
        }

        private bool GetAreaTimes(bool fCheck, ref int tm1, ref int tm2, TextBox pCtrl1, TextBox pCtrl2, int tmMin, int tmMax, string sTimeName)
        {
            string str;
            string strTM1, strTM2;
            strTM1 = pCtrl1.Text;
            strTM2 = pCtrl2.Text;

            if (fCheck) // 범위 사용
            {
                if ((tm1 = wUtil.ConvDHHMMtoMinute(strTM1)) < 0)
                {
                    pCtrl1.Focus();
                    str = string.Format("[{0}] : {1} \n{2}", sTimeName, MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE1));
                    MessageBoxEx.Show(str);
                    return false;
                }
                if ((tm2 = wUtil.ConvDHHMMtoMinute(strTM2)) < 0)
                {
                    pCtrl2.Focus();
                    str = string.Format("[{0}] : {1} \n{2}", sTimeName, MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE1));
                    MessageBoxEx.Show(str);
                    return false;
                }
                if (tm1 >= tm2)
                {
                    pCtrl1.Focus();
                    str = string.Format("[{0}] : {1}", sTimeName, MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_RANGE));
                    MessageBoxEx.Show(str);
                    return false;
                }
                if (tm1 < tmMin)
                {
                    pCtrl1.Focus();
                    str = string.Format("[{0}] : {1}", sTimeName, MultiLanguage.GetText(MultiLanUnique.TDS_OUTOF_AREA));
                    MessageBoxEx.Show(str);
                    return false;
                }
                if (tm2 > tmMax)
                {
                    pCtrl2.Focus();
                    str = string.Format("[{0}] : {1}", sTimeName, MultiLanguage.GetText(MultiLanUnique.TDS_OUTOF_AREA));
                    MessageBoxEx.Show(str);
                    return false;
                }
            }
            else
            {
                tm1 = tm2 = -1; // 미사용 시간
            }
            return true;
        }

       

    }
}

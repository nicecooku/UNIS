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
using unis.socket.client;
using unis.socket;
using unis.common.work;

namespace unis.presentation.view.work
{
    public partial class RegWorkShiftFm : BasicStyle3Fm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        ShiftData sd = new ShiftData();

        WorkUtil wUtil = new WorkUtil();

        public RegWorkShiftFm()
        {
            InitializeComponent();


            foreach (CodeName cn in SystemConfig.WorkShiftInfo.GetCodeNames())
            {
                if (cn.Code != Global.NONE_DEFINED2)
                {
                    ListViewItem lvi = new ListViewItem(cn.Code);
                    lvi.SubItems.Add(cn.Name);
                    lsvData.Items.Add(lvi);
                }
            }
        }

        private void RegWorkShiftFm_Load(object sender, EventArgs e)
        {
            RefreshData("");
        }

        public override void InitControlText()
        {
            base.InitControlText();

            // Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_REG_WORK_SHIFT);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_REGWORKSHIFT);

            cbbInoutMode.Items.Clear();
            cbbInoutMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_MODE0));
            cbbInoutMode.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SET_MODE1));

            cbbShift1_Work.Items.Clear();
            cbbShift1_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT0TIME));
            cbbShift1_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT1TIME));
            cbbShift1_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT2TIME));
            cbbShift1_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT3TIME));
            cbbShift1_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT4TIME));
            cbbShift1_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT5TIME));
            cbbShift1_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT6TIME));
            cbbShift2_Work.Items.Clear();
            cbbShift2_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT0TIME));
            cbbShift2_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT1TIME));
            cbbShift2_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT2TIME));
            cbbShift2_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT3TIME));
            cbbShift2_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT4TIME));
            cbbShift2_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT5TIME));
            cbbShift2_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT6TIME));
            cbbShift3_Work.Items.Clear();
            cbbShift3_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT0TIME));
            cbbShift3_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT1TIME));
            cbbShift3_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT2TIME));
            cbbShift3_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT3TIME));
            cbbShift3_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT4TIME));
            cbbShift3_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT5TIME));
            cbbShift3_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT6TIME));
            cbbShift4_Work.Items.Clear();
            cbbShift4_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT0TIME));
            cbbShift4_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT1TIME));
            cbbShift4_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT2TIME));
            cbbShift4_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT3TIME));
            cbbShift4_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT4TIME));
            cbbShift4_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT5TIME));
            cbbShift4_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT6TIME));
            cbbShift5_Work.Items.Clear();
            cbbShift5_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT0TIME));
            cbbShift5_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT1TIME));
            cbbShift5_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT2TIME));
            cbbShift5_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT3TIME));
            cbbShift5_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT4TIME));
            cbbShift5_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT5TIME));
            cbbShift5_Work.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_WT6TIME));

            cbbShift1_Type.Items.Clear();
            cbbShift1_Type.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTTYPE0));
            cbbShift1_Type.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTTYPE1));
            cbbShift1_Type.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTTYPE2));
            cbbShift1_Type.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTTYPE3));
            cbbShift2_Type.Items.Clear();
            cbbShift2_Type.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTTYPE0));
            cbbShift2_Type.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTTYPE1));
            cbbShift2_Type.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTTYPE2));
            cbbShift2_Type.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTTYPE3));
            cbbShift3_Type.Items.Clear();
            cbbShift3_Type.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTTYPE0));
            cbbShift3_Type.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTTYPE1));
            cbbShift3_Type.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTTYPE2));
            cbbShift3_Type.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTTYPE3));
            cbbShift4_Type.Items.Clear();
            cbbShift4_Type.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTTYPE0));
            cbbShift4_Type.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTTYPE1));
            cbbShift4_Type.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTTYPE2));
            cbbShift4_Type.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTTYPE3));
            cbbShift5_Type.Items.Clear();
            cbbShift5_Type.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTTYPE0));
            cbbShift5_Type.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTTYPE1));
            cbbShift5_Type.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTTYPE2));
            cbbShift5_Type.Items.Add(MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTTYPE3));

            // Text 변경
            lblCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            btnRegist.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnModify.Text = MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            btnDetailInout.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DETAIL_INOUT);
            btnDetailWorkShift.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DETAIL_WORK_SHIFT);
            lblTimeSample.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE);
            lblInoutMode.Text = MultiLanguage.GetText(MultiLanUnique.TDC_INOUT_MODE);
            lblRangeTime.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RANGE_TIME);
            chkIgnoreAbsent.Text = MultiLanguage.GetText(MultiLanUnique.TDC_IGNORE_ABSENT);
            chkLateTime.Text = MultiLanguage.GetText(MultiLanUnique.TDC_LATE_TIME);
            chkLackTime.Text = MultiLanguage.GetText(MultiLanUnique.TDC_LACK_TIME);
            chkMultiRange.Text = MultiLanguage.GetText(MultiLanUnique.TDC_MULTI_RANGE);
            lblShiftWork.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_WORK);
            lblShiftType.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_TYPE);
            lblFromTo1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);
            lblFromTo2.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);
            lblFromTo3.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);
            lblFromTo4.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);
            lblFromTo5.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);
            lblFromTo6.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FROMTO);
            lblTime1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME1);
            lblTime2.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TIME2);

            lblSet1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET1);
            lblSet2.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET2);
            lblSet3.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET3);
            lblSet4.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET4);
            lblSet5.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET5);

            // Frame 변경
            grbInputInfo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INPUTINFO);
            grbSetinOut.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_INOUT);
            grbSetWorkTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_WORKTIME);

            col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;
            grbInputInfo.Font = base.Font;
            grbSetinOut.Font = base.Font;
            grbSetWorkTime.Font = base.Font;

            btnRegist.Font = Font;
            btnModify.Font = Font;
            btnDelete.Font = Font;
            btnClose.Font = Font;

            btnDetailInout.Font = Font;
            btnDetailWorkShift.Font = Font;
        }

        private bool RefreshData(string code)
        {
            string strCode, strName;

            if (code.Length == 0) // 각 항목 초기화
            {
                strCode = "";
                strName = "";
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
            }
            else
            {
                DBFunction dbFunc = new DBFunction();
                CodeName cn = dbFunc.GetWorkShift(code);
                if (cn == null)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CODE));
                    SystemConfig.WorkShiftInfo.Remove(code);
                    int nIndex = GetItemIndex(code);
                    lsvData.Items.RemoveAt(nIndex);
                    return false;
                }
                strCode = cn.Code;
                strName = cn.Name;
                sd = new ShiftData();
                sd = (ShiftData)cn.ExInfo;
                //    srtCode = code;
                //    // 해당 코드의 데이타 DB에서 얻어오자
                //    byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
                //    byte[] d_InOutMode = new byte[4];	//모드 구분없음
                //    byte[] d_RangeTime1 = new byte[4]; // " 00:00"
                //    byte[] d_RangeTime2 = new byte[4]; // " 00:00"
                //    byte[] d_IgnoreAbsent = new byte[4];	// 결근시 일단 결근으로 처리(무시안함)
                //    byte[] d_MultiRange = new byte[4]; //다중 출퇴근 구간 미적용
                //    byte[] d_LateTime = new byte[4];
                //    byte[] d_LackTime = new byte[4];
                //    byte[] d_AutoInTime = new byte[4];
                //    byte[] d_AutoOutTime = new byte[4];
                //    byte[] d_Range1TM1 = new byte[4];
                //    byte[] d_Range1TM2 = new byte[4];
                //    byte[] d_Range2TM1 = new byte[4];
                //    byte[] d_Range2TM2 = new byte[4];
                //    byte[] d_Range3TM1 = new byte[4];
                //    byte[] d_Range3TM2 = new byte[4];
                //    byte[] d_Range4TM1 = new byte[4];
                //    byte[] d_Range4TM2 = new byte[4]; ;
                //    byte[] d_ExceptExit = new byte[4]; // 외근시간 제외없음
                //    byte[] d_ExceptRtnMode = new byte[4]; // 모든 모드 적용
                //    byte[] d_ExceptOut = new byte[4]; // 퇴근시간 제외없음
                //    byte[] d_ExceptInMode = new byte[4]; // 모든 모드 적용
                //    byte[] d_Except1TM1 = new byte[4];
                //    byte[] d_Except1TM2 = new byte[4];
                //    byte[] d_Except2TM1 = new byte[4];
                //    byte[] d_Except2TM2 = new byte[4];
                //    byte[] d_Except3TM1 = new byte[4];
                //    byte[] d_Except3TM2 = new byte[4];
                //    byte[] d_Except4TM1 = new byte[4];
                //    byte[] d_Except4TM2 = new byte[4];
                //    byte[] d_Except5TM1 = new byte[4];
                //    byte[] d_Except5TM2 = new byte[4];
                //    byte[] d_SF1Work = new byte[4];
                //    byte[] d_SF1Type = new byte[4];
                //    byte[] d_SF1Time1 = new byte[4]; // " 00:00"
                //    byte[] d_SF1Time2 = new byte[4]; // " 00:00"
                //    byte[] d_SF1Range = new byte[4];
                //    byte[] d_SF1AutoOut = new byte[4];
                //    byte[] d_SF1Unit = new byte[4];
                //    byte[] d_SF1Min = new byte[4];
                //    byte[] d_SF1Max = new byte[4]; // 99:00
                //    byte[] d_SF1Rate = new byte[4];
                //    byte[] d_SF2Work = new byte[4];
                //    byte[] d_SF2Type = new byte[4];
                //    byte[] d_SF2Time1 = new byte[4]; // " 00:00"
                //    byte[] d_SF2Time2 = new byte[4]; // " 00:00"
                //    byte[] d_SF2Range = new byte[4];
                //    byte[] d_SF2AutoOut = new byte[4];
                //    byte[] d_SF2Unit = new byte[4];
                //    byte[] d_SF2Min = new byte[4];
                //    byte[] d_SF2Max = new byte[4]; // 99:00
                //    byte[] d_SF2Rate = new byte[4];
                //    byte[] d_SF3Work = new byte[4];
                //    byte[] d_SF3Type = new byte[4];
                //    byte[] d_SF3Time1 = new byte[4]; // " 00:00"
                //    byte[] d_SF3Time2 = new byte[4]; // " 00:00"
                //    byte[] d_SF3Range = new byte[4];
                //    byte[] d_SF3AutoOut = new byte[4];
                //    byte[] d_SF3Unit = new byte[4];
                //    byte[] d_SF3Min = new byte[4];
                //    byte[] d_SF3Max = new byte[4]; // 99:00
                //    byte[] d_SF3Rate = new byte[4];
                //    byte[] d_SF4Work = new byte[4];
                //    byte[] d_SF4Type = new byte[4];
                //    byte[] d_SF4Time1 = new byte[4]; // " 00:00"
                //    byte[] d_SF4Time2 = new byte[4]; // " 00:00"
                //    byte[] d_SF4Range = new byte[4];
                //    byte[] d_SF4AutoOut = new byte[4];
                //    byte[] d_SF4Unit = new byte[4];
                //    byte[] d_SF4Min = new byte[4];
                //    byte[] d_SF4Max = new byte[4]; // 99:00
                //    byte[] d_SF4Rate = new byte[4];
                //    byte[] d_SF5Work = new byte[4];
                //    byte[] d_SF5Type = new byte[4];
                //    byte[] d_SF5Time1 = new byte[4]; // " 00:00"
                //    byte[] d_SF5Time2 = new byte[4]; // " 00:00"
                //    byte[] d_SF5Range = new byte[4];
                //    byte[] d_SF5AutoOut = new byte[4];
                //    byte[] d_SF5Unit = new byte[4];
                //    byte[] d_SF5Min = new byte[4];
                //    byte[] d_SF5Max = new byte[4]; // 99:00
                //    byte[] d_SF5Rate = new byte[4];
                //    int l_size = 4;
                //    byte[] len = new byte[4];

                //    string strQ;
                //    strQ = string.Format("where C_Code = '{0}'", srtCode);
                //    byte retVal = SocketManager.UDBClient.dbRecordRead("wWorkShift", 82, strQ,
                //            "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                //            "L_InOutMode", UDBClient.DefColType.COL_LONG, d_InOutMode, l_size, len,
                //            "L_RangeTime1", UDBClient.DefColType.COL_LONG, d_RangeTime1, l_size, len,
                //            "L_RangeTime2", UDBClient.DefColType.COL_LONG, d_RangeTime2, l_size, len,
                //            "L_IgnoreAbsent", UDBClient.DefColType.COL_LONG, d_IgnoreAbsent, l_size, len,
                //            "L_MultiRange", UDBClient.DefColType.COL_LONG, d_MultiRange, l_size, len,
                //            "L_LateTime", UDBClient.DefColType.COL_LONG, d_LateTime, l_size, len,
                //            "L_LackTime", UDBClient.DefColType.COL_LONG, d_LackTime, l_size, len,
                //            "L_AutoInTime", UDBClient.DefColType.COL_LONG, d_AutoInTime, l_size, len,
                //            "L_AutoOutTime", UDBClient.DefColType.COL_LONG, d_AutoOutTime, l_size, len,
                //            "L_Range1TM1", UDBClient.DefColType.COL_LONG, d_Range1TM1, l_size, len,
                //            "L_Range1TM2", UDBClient.DefColType.COL_LONG, d_Range1TM2, l_size, len,
                //            "L_Range2TM1", UDBClient.DefColType.COL_LONG, d_Range2TM1, l_size, len,
                //            "L_Range2TM2", UDBClient.DefColType.COL_LONG, d_Range2TM2, l_size, len,
                //            "L_Range3TM1", UDBClient.DefColType.COL_LONG, d_Range3TM1, l_size, len,
                //            "L_Range3TM2", UDBClient.DefColType.COL_LONG, d_Range3TM2, l_size, len,
                //            "L_Range4TM1", UDBClient.DefColType.COL_LONG, d_Range4TM1, l_size, len,
                //            "L_Range4TM2", UDBClient.DefColType.COL_LONG, d_Range4TM2, l_size, len,
                //            "L_ExceptExit", UDBClient.DefColType.COL_LONG, d_ExceptExit, l_size, len,
                //            "L_ExceptRtnMode", UDBClient.DefColType.COL_LONG, d_ExceptRtnMode, l_size, len,
                //            "L_ExceptOut", UDBClient.DefColType.COL_LONG, d_ExceptOut, l_size, len,
                //            "L_ExceptInMode", UDBClient.DefColType.COL_LONG, d_ExceptInMode, l_size, len,
                //            "L_Except1TM1", UDBClient.DefColType.COL_LONG, d_Except1TM1, l_size, len,
                //            "L_Except1TM2", UDBClient.DefColType.COL_LONG, d_Except1TM2, l_size, len,
                //            "L_Except2TM1", UDBClient.DefColType.COL_LONG, d_Except2TM1, l_size, len,
                //            "L_Except2TM2", UDBClient.DefColType.COL_LONG, d_Except2TM2, l_size, len,
                //            "L_Except3TM1", UDBClient.DefColType.COL_LONG, d_Except3TM1, l_size, len,
                //            "L_Except3TM2", UDBClient.DefColType.COL_LONG, d_Except3TM2, l_size, len,
                //            "L_Except4TM1", UDBClient.DefColType.COL_LONG, d_Except4TM1, l_size, len,
                //            "L_Except4TM2", UDBClient.DefColType.COL_LONG, d_Except4TM2, l_size, len,
                //            "L_Except5TM1", UDBClient.DefColType.COL_LONG, d_Except5TM1, l_size, len,
                //            "L_Except5TM2", UDBClient.DefColType.COL_LONG, d_Except5TM2, l_size, len,
                //            "L_SF1Work", UDBClient.DefColType.COL_LONG, d_SF1Work, l_size, len,
                //            "L_SF1Type", UDBClient.DefColType.COL_LONG, d_SF1Type, l_size, len,
                //            "L_SF1Time1", UDBClient.DefColType.COL_LONG, d_SF1Time1, l_size, len,
                //            "L_SF1Time2", UDBClient.DefColType.COL_LONG, d_SF1Time2, l_size, len,
                //            "L_SF1Range", UDBClient.DefColType.COL_LONG, d_SF1Range, l_size, len,
                //            "L_SF1AutoOut", UDBClient.DefColType.COL_LONG, d_SF1AutoOut, l_size, len,
                //            "L_SF1Unit", UDBClient.DefColType.COL_LONG, d_SF1Unit, l_size, len,
                //            "L_SF1Min", UDBClient.DefColType.COL_LONG, d_SF1Min, l_size, len,
                //            "L_SF1Max", UDBClient.DefColType.COL_LONG, d_SF1Max, l_size, len,
                //            "L_SF1Rate", UDBClient.DefColType.COL_LONG, d_SF1Rate, l_size, len,
                //            "L_SF2Work", UDBClient.DefColType.COL_LONG, d_SF2Work, l_size, len,
                //            "L_SF2Type", UDBClient.DefColType.COL_LONG, d_SF2Type, l_size, len,
                //            "L_SF2Time1", UDBClient.DefColType.COL_LONG, d_SF2Time1, l_size, len,
                //            "L_SF2Time2", UDBClient.DefColType.COL_LONG, d_SF2Time2, l_size, len,
                //            "L_SF2Range", UDBClient.DefColType.COL_LONG, d_SF2Range, l_size, len,
                //            "L_SF2AutoOut", UDBClient.DefColType.COL_LONG, d_SF2AutoOut, l_size, len,
                //            "L_SF2Unit", UDBClient.DefColType.COL_LONG, d_SF2Unit, l_size, len,
                //            "L_SF2Min", UDBClient.DefColType.COL_LONG, d_SF2Min, l_size, len,
                //            "L_SF2Max", UDBClient.DefColType.COL_LONG, d_SF2Max, l_size, len,
                //            "L_SF2Rate", UDBClient.DefColType.COL_LONG, d_SF2Rate, l_size, len,
                //            "L_SF3Work", UDBClient.DefColType.COL_LONG, d_SF3Work, l_size, len,
                //            "L_SF3Type", UDBClient.DefColType.COL_LONG, d_SF3Type, l_size, len,
                //            "L_SF3Time1", UDBClient.DefColType.COL_LONG, d_SF3Time1, l_size, len,
                //            "L_SF3Time2", UDBClient.DefColType.COL_LONG, d_SF3Time2, l_size, len,
                //            "L_SF3Range", UDBClient.DefColType.COL_LONG, d_SF3Range, l_size, len,
                //            "L_SF3AutoOut", UDBClient.DefColType.COL_LONG, d_SF3AutoOut, l_size, len,
                //            "L_SF3Unit", UDBClient.DefColType.COL_LONG, d_SF3Unit, l_size, len,
                //            "L_SF3Min", UDBClient.DefColType.COL_LONG, d_SF3Min, l_size, len,
                //            "L_SF3Max", UDBClient.DefColType.COL_LONG, d_SF3Max, l_size, len,
                //            "L_SF3Rate", UDBClient.DefColType.COL_LONG, d_SF3Rate, l_size, len,
                //            "L_SF4Work", UDBClient.DefColType.COL_LONG, d_SF4Work, l_size, len,
                //            "L_SF4Type", UDBClient.DefColType.COL_LONG, d_SF4Type, l_size, len,
                //            "L_SF4Time1", UDBClient.DefColType.COL_LONG, d_SF4Time1, l_size, len,
                //            "L_SF4Time2", UDBClient.DefColType.COL_LONG, d_SF4Time2, l_size, len,
                //            "L_SF4Range", UDBClient.DefColType.COL_LONG, d_SF4Range, l_size, len,
                //            "L_SF4AutoOut", UDBClient.DefColType.COL_LONG, d_SF4AutoOut, l_size, len,
                //            "L_SF4Unit", UDBClient.DefColType.COL_LONG, d_SF4Unit, l_size, len,
                //            "L_SF4Min", UDBClient.DefColType.COL_LONG, d_SF4Min, l_size, len,
                //            "L_SF4Max", UDBClient.DefColType.COL_LONG, d_SF4Max, l_size, len,
                //            "L_SF4Rate", UDBClient.DefColType.COL_LONG, d_SF4Rate, l_size, len,
                //            "L_SF5Work", UDBClient.DefColType.COL_LONG, d_SF5Work, l_size, len,
                //            "L_SF5Type", UDBClient.DefColType.COL_LONG, d_SF5Type, l_size, len,
                //            "L_SF5Time1", UDBClient.DefColType.COL_LONG, d_SF5Time1, l_size, len,
                //            "L_SF5Time2", UDBClient.DefColType.COL_LONG, d_SF5Time2, l_size, len,
                //            "L_SF5Range", UDBClient.DefColType.COL_LONG, d_SF5Range, l_size, len,
                //            "L_SF5AutoOut", UDBClient.DefColType.COL_LONG, d_SF5AutoOut, l_size, len,
                //            "L_SF5Unit", UDBClient.DefColType.COL_LONG, d_SF5Unit, l_size, len,
                //            "L_SF5Min", UDBClient.DefColType.COL_LONG, d_SF5Min, l_size, len,
                //            "L_SF5Max", UDBClient.DefColType.COL_LONG, d_SF5Max, l_size, len,
                //            "L_SF5Rate", UDBClient.DefColType.COL_LONG, d_SF5Rate, l_size, len);

                //    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                //    {
                //        log.Error("[R:wWorkShift] Fail to Read Shift Data.!!!");
                //        return false;
                //    }
                //    else
                //    {
                //        strName = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                //        sd.InOutMode = BitConverter.ToInt32(d_InOutMode, 0);	//모드 구분없음
                //        sd.RangeTime1 = BitConverter.ToInt32(d_RangeTime1, 0); // " 00:00"
                //        sd.RangeTime2 = BitConverter.ToInt32(d_RangeTime2, 0); // " 00:00"
                //        sd.IgnoreAbsent = BitConverter.ToInt32(d_IgnoreAbsent, 0);	// 결근시 일단 결근으로 처리(무시안함)
                //        sd.MultiRange = BitConverter.ToInt32(d_MultiRange, 0);		// 다중 출퇴근 구간 미적용
                //        sd.LateTime = BitConverter.ToInt32(d_LateTime, 0);
                //        sd.LackTime = BitConverter.ToInt32(d_LackTime, 0);
                //        sd.AutoInTime = BitConverter.ToInt32(d_AutoInTime, 0);
                //        sd.AutoOutTime = BitConverter.ToInt32(d_AutoOutTime, 0);
                //        sd.Range1TM1 = BitConverter.ToInt32(d_Range1TM1, 0);
                //        sd.Range1TM2 = BitConverter.ToInt32(d_Range1TM2, 0);
                //        sd.Range2TM1 = BitConverter.ToInt32(d_Range2TM1, 0);
                //        sd.Range2TM2 = BitConverter.ToInt32(d_Range2TM2, 0);
                //        sd.Range3TM1 = BitConverter.ToInt32(d_Range3TM1, 0);
                //        sd.Range3TM2 = BitConverter.ToInt32(d_Range3TM2, 0);
                //        sd.Range4TM1 = BitConverter.ToInt32(d_Range4TM1, 0);
                //        sd.Range4TM2 = BitConverter.ToInt32(d_Range4TM2, 0);
                //        sd.ExceptExit = BitConverter.ToInt32(d_ExceptExit, 0); // 외근시간 제외없음
                //        sd.ExceptRtnMode = BitConverter.ToInt32(d_ExceptRtnMode, 0); // 모든 모드 적용
                //        sd.ExceptOut = BitConverter.ToInt32(d_ExceptOut, 0); // 퇴근시간 제외없음
                //        sd.ExceptInMode = BitConverter.ToInt32(d_ExceptInMode, 0); // 모든 모드 적용
                //        sd.Except1TM1 = BitConverter.ToInt32(d_Except1TM1, 0);
                //        sd.Except1TM2 = BitConverter.ToInt32(d_Except1TM2, 0);
                //        sd.Except2TM1 = BitConverter.ToInt32(d_Except2TM1, 0);
                //        sd.Except2TM2 = BitConverter.ToInt32(d_Except2TM2, 0);
                //        sd.Except3TM1 = BitConverter.ToInt32(d_Except3TM1, 0);
                //        sd.Except3TM2 = BitConverter.ToInt32(d_Except3TM2, 0);
                //        sd.Except4TM1 = BitConverter.ToInt32(d_Except4TM1, 0);
                //        sd.Except4TM2 = BitConverter.ToInt32(d_Except4TM2, 0);
                //        sd.Except5TM1 = BitConverter.ToInt32(d_Except5TM1, 0);
                //        sd.Except5TM2 = BitConverter.ToInt32(d_Except5TM2, 0);
                //        sd.SF1.Work = BitConverter.ToInt32(d_SF1Work, 0);
                //        sd.SF1.Type = BitConverter.ToInt32(d_SF1Type, 0);
                //        sd.SF1.Time1 = BitConverter.ToInt32(d_SF1Time1, 0); // " 00:00"
                //        sd.SF1.Time2 = BitConverter.ToInt32(d_SF1Time2, 0); // " 00:00"
                //        sd.SF1.Range = BitConverter.ToInt32(d_SF1Range, 0);
                //        sd.SF1.AutoOut = BitConverter.ToInt32(d_SF1AutoOut, 0);
                //        sd.SF1.Unit = BitConverter.ToInt32(d_SF1Unit, 0);
                //        sd.SF1.Min = BitConverter.ToInt32(d_SF1Min, 0);
                //        sd.SF1.Max = BitConverter.ToInt32(d_SF1Max, 0); // 99:00
                //        sd.SF1.Rate = BitConverter.ToInt32(d_SF1Rate, 0);
                //        sd.SF2.Work = BitConverter.ToInt32(d_SF2Work, 0);
                //        sd.SF2.Type = BitConverter.ToInt32(d_SF2Type, 0);
                //        sd.SF2.Time1 = BitConverter.ToInt32(d_SF2Time1, 0); // " 00:00"
                //        sd.SF2.Time2 = BitConverter.ToInt32(d_SF2Time2, 0); // " 00:00"
                //        sd.SF2.Range = BitConverter.ToInt32(d_SF2Range, 0);
                //        sd.SF2.AutoOut = BitConverter.ToInt32(d_SF2AutoOut, 0);
                //        sd.SF2.Unit = BitConverter.ToInt32(d_SF2Unit, 0);
                //        sd.SF2.Min = BitConverter.ToInt32(d_SF2Min, 0);
                //        sd.SF2.Max = BitConverter.ToInt32(d_SF2Max, 0); // 99:00
                //        sd.SF2.Rate = BitConverter.ToInt32(d_SF2Rate, 0);
                //        sd.SF3.Work = BitConverter.ToInt32(d_SF3Work, 0);
                //        sd.SF3.Type = BitConverter.ToInt32(d_SF3Type, 0);
                //        sd.SF3.Time1 = BitConverter.ToInt32(d_SF3Time1, 0); // " 00:00"
                //        sd.SF3.Time2 = BitConverter.ToInt32(d_SF3Time2, 0); // " 00:00"
                //        sd.SF3.Range = BitConverter.ToInt32(d_SF3Range, 0);
                //        sd.SF3.AutoOut = BitConverter.ToInt32(d_SF3AutoOut, 0);
                //        sd.SF3.Unit = BitConverter.ToInt32(d_SF3Unit, 0);
                //        sd.SF3.Min = BitConverter.ToInt32(d_SF3Min, 0);
                //        sd.SF3.Max = BitConverter.ToInt32(d_SF3Max, 0); // 99:00
                //        sd.SF3.Rate = BitConverter.ToInt32(d_SF3Rate, 0);
                //        sd.SF4.Work = BitConverter.ToInt32(d_SF4Work, 0);
                //        sd.SF4.Type = BitConverter.ToInt32(d_SF4Type, 0);
                //        sd.SF4.Time1 = BitConverter.ToInt32(d_SF4Time1, 0); // " 00:00"
                //        sd.SF4.Time2 = BitConverter.ToInt32(d_SF4Time2, 0); // " 00:00"
                //        sd.SF4.Range = BitConverter.ToInt32(d_SF4Range, 0);
                //        sd.SF4.AutoOut = BitConverter.ToInt32(d_SF4AutoOut, 0);
                //        sd.SF4.Unit = BitConverter.ToInt32(d_SF4Unit, 0);
                //        sd.SF4.Min = BitConverter.ToInt32(d_SF4Min, 0);
                //        sd.SF4.Max = BitConverter.ToInt32(d_SF4Max, 0); // 99:00
                //        sd.SF4.Rate = BitConverter.ToInt32(d_SF4Rate, 0);
                //        sd.SF5.Work = BitConverter.ToInt32(d_SF5Work, 0);
                //        sd.SF5.Type = BitConverter.ToInt32(d_SF5Type, 0);
                //        sd.SF5.Time1 = BitConverter.ToInt32(d_SF5Time1, 0); // " 00:00"
                //        sd.SF5.Time2 = BitConverter.ToInt32(d_SF5Time2, 0); // " 00:00"
                //        sd.SF5.Range = BitConverter.ToInt32(d_SF5Range, 0);
                //        sd.SF5.AutoOut = BitConverter.ToInt32(d_SF5AutoOut, 0);
                //        sd.SF5.Unit = BitConverter.ToInt32(d_SF5Unit, 0);
                //        sd.SF5.Min = BitConverter.ToInt32(d_SF5Min, 0);
                //        sd.SF5.Max = BitConverter.ToInt32(d_SF5Max, 0); // 99:00
                //        sd.SF5.Rate = BitConverter.ToInt32(d_SF5Rate, 0);
                //    }
            }

            // 자료 화면 출력
            txtCode.Text = strCode;
            txtName.Text = strName;
            cbbInoutMode.SelectedIndex = sd.InOutMode;
            txtRangeTm1.Text = wUtil.ConvDHHMMfromMinute(sd.RangeTime1);
            txtRangeTm2.Text = wUtil.ConvDHHMMfromMinute(sd.RangeTime2);
            if (sd.LateTime == -1)
            {
                chkLateTime.Checked = false;
                txtLateTime.Enabled = false;
                txtLateTime.Text = " 00:00";
            }
            else
            {
                chkLateTime.Checked = true;
                txtLateTime.Enabled = true;
                txtLateTime.Text = wUtil.ConvDHHMMfromMinute(sd.LateTime);
            }
            if (sd.LackTime == -1)
            {
                chkLackTime.Checked = false;
                txtLackTime.Enabled = false;
                txtLackTime.Text = " 00:00";
            }
            else
            {
                chkLackTime.Checked = true;
                txtLackTime.Enabled = true;
                txtLackTime.Text = wUtil.ConvDHHMMfromMinute(sd.LackTime);
            }
            chkIgnoreAbsent.Checked = sd.IgnoreAbsent == 1 ? true : false;
            chkMultiRange.Checked = sd.MultiRange == 1 ? true : false;
            // 제1설정
            cbbShift1_Work.SelectedIndex = sd.SF1.Work;
            cbbShift1_Type.SelectedIndex = sd.SF1.Type;
            if (sd.SF1.Type == 1) // DHHMM 형태 입력
            {
                txtShift1_Tm1.Text = wUtil.ConvDHHMMfromMinute(sd.SF1.Time1);
                txtShift1_Tm2.Text = wUtil.ConvDHHMMfromMinute(sd.SF1.Time2);
            }
            else // HHMM 형태 입력
            {
                txtShift1_Tm1.Text = wUtil.ConvHHMMfromMinute(sd.SF1.Time1);
                txtShift1_Tm2.Text = wUtil.ConvHHMMfromMinute(sd.SF1.Time2);
            }
            // 제2설정
            cbbShift2_Work.SelectedIndex = sd.SF2.Work;
            cbbShift2_Type.SelectedIndex = sd.SF2.Type;
            if (sd.SF2.Type == 1) // DHHMM 형태 입력
            {
                txtShift2_Tm1.Text = wUtil.ConvDHHMMfromMinute(sd.SF2.Time1);
                txtShift2_Tm2.Text = wUtil.ConvDHHMMfromMinute(sd.SF2.Time2);
            }
            else // HHMM 형태 입력
            {
                txtShift2_Tm1.Text = wUtil.ConvHHMMfromMinute(sd.SF2.Time1);
                txtShift2_Tm2.Text = wUtil.ConvHHMMfromMinute(sd.SF2.Time2);
            }
            // 제3설정
            cbbShift3_Work.SelectedIndex = sd.SF3.Work;
            cbbShift3_Type.SelectedIndex = sd.SF3.Type;
            if (sd.SF3.Type == 1) // DHHMM 형태 입력
            {
                txtShift3_Tm1.Text = wUtil.ConvDHHMMfromMinute(sd.SF3.Time1);
                txtShift3_Tm2.Text = wUtil.ConvDHHMMfromMinute(sd.SF3.Time2);
            }
            else // HHMM 형태 입력
            {
                txtShift3_Tm1.Text = wUtil.ConvHHMMfromMinute(sd.SF3.Time1);
                txtShift3_Tm2.Text = wUtil.ConvHHMMfromMinute(sd.SF3.Time2);
            }
            // 제4설정
            cbbShift4_Work.SelectedIndex = sd.SF4.Work;
            cbbShift4_Type.SelectedIndex = sd.SF4.Type;
            if (sd.SF4.Type == 1) // DHHMM 형태 입력
            {
                txtShift4_Tm1.Text = wUtil.ConvDHHMMfromMinute(sd.SF4.Time1);
                txtShift4_Tm2.Text = wUtil.ConvDHHMMfromMinute(sd.SF4.Time2);
            }
            else // HHMM 형태 입력
            {
                txtShift4_Tm1.Text = wUtil.ConvHHMMfromMinute(sd.SF4.Time1);
                txtShift4_Tm2.Text = wUtil.ConvHHMMfromMinute(sd.SF4.Time2);
            }
            // 제5설정
            cbbShift5_Work.SelectedIndex = sd.SF5.Work;
            cbbShift5_Type.SelectedIndex = sd.SF5.Type;
            if (sd.SF5.Type == 1) // DHHMM 형태 입력
            {
                txtShift5_Tm1.Text = wUtil.ConvDHHMMfromMinute(sd.SF5.Time1);
                txtShift5_Tm2.Text = wUtil.ConvDHHMMfromMinute(sd.SF5.Time2);
            }
            else // HHMM 형태 입력
            {
                txtShift5_Tm1.Text = wUtil.ConvHHMMfromMinute(sd.SF5.Time1);
                txtShift5_Tm2.Text = wUtil.ConvHHMMfromMinute(sd.SF5.Time2);
            }

            cbbShift1_Work_SelectedIndexChanged(this, new EventArgs());
            cbbShift2_Work_SelectedIndexChanged(this, new EventArgs());
            cbbShift3_Work_SelectedIndexChanged(this, new EventArgs());
            cbbShift4_Work_SelectedIndexChanged(this, new EventArgs());
            cbbShift5_Work_SelectedIndexChanged(this, new EventArgs());
            return true;
        }


        private void chkMultiRange_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMultiRange.Checked)
            {
                chkLateTime.Enabled = false;
                chkLackTime.Enabled = false;

                chkLateTime.Checked = false;
                chkLackTime.Checked = false;
            }
            else
            {
                chkLateTime.Enabled = true;
                chkLackTime.Enabled = true;
            }
        }

        private void chkLateTime_CheckedChanged(object sender, EventArgs e)
        {
            if (chkLateTime.Checked)
            {
                txtLateTime.Enabled = true;
                txtLateTime.Text = " 00:00";
            }
            else
            {
                txtLateTime.Enabled = false;
            }
        }

        private void chkLackTime_CheckedChanged(object sender, EventArgs e)
        {
            if (chkLackTime.Checked)
            {
                txtLackTime.Enabled = true;
                txtLackTime.Text = " 00:00";
            }
            else
            {
                txtLackTime.Enabled = false;
            }
        }

        private void cbbShift1_Work_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbShift1_Work.SelectedIndex == 0)
            {
                cbbShift1_Type.Enabled = false;
                txtShift1_Tm1.Enabled = false;
                txtShift1_Tm2.Enabled = false;

                cbbShift1_Type.SelectedIndex = 0;
                txtShift1_Tm1.Text = " 00:00";
                txtShift1_Tm2.Text = " 00:00";
            }
            else
            {
                cbbShift1_Type.Enabled = true;
            }
        }

        private void cbbShift2_Work_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbShift2_Work.SelectedIndex == 0)
            {
                cbbShift2_Type.Enabled = false;
                txtShift2_Tm1.Enabled = false;
                txtShift2_Tm2.Enabled = false;

                cbbShift2_Type.SelectedIndex = 0;
                txtShift2_Tm1.Text = " 00:00";
                txtShift2_Tm2.Text = " 00:00";
            }
            else
            {
                cbbShift2_Type.Enabled = true;
            }
        }

        private void cbbShift3_Work_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbShift3_Work.SelectedIndex == 0)
            {
                cbbShift3_Type.Enabled = false;
                txtShift3_Tm1.Enabled = false;
                txtShift3_Tm2.Enabled = false;

                cbbShift3_Type.SelectedIndex = 0;
                txtShift3_Tm1.Text = " 00:00";
                txtShift3_Tm2.Text = " 00:00";
            }
            else
            {
                cbbShift3_Type.Enabled = true;
            }
        }

        private void cbbShift4_Work_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbShift4_Work.SelectedIndex == 0)
            {
                cbbShift4_Type.Enabled = false;
                txtShift4_Tm1.Enabled = false;
                txtShift4_Tm2.Enabled = false;

                cbbShift4_Type.SelectedIndex = 0;
                txtShift4_Tm1.Text = " 00:00";
                txtShift4_Tm2.Text = " 00:00";
            }
            else
            {
                cbbShift4_Type.Enabled = true;
            }
        }

        private void cbbShift5_Work_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbShift5_Work.SelectedIndex == 0)
            {
                cbbShift5_Type.Enabled = false;
                txtShift5_Tm1.Enabled = false;
                txtShift5_Tm2.Enabled = false;

                cbbShift5_Type.SelectedIndex = 0;
                txtShift5_Tm1.Text = " 00:00";
                txtShift5_Tm2.Text = " 00:00";
            }
            else
            {
                cbbShift5_Type.Enabled = true;
            }
        }

        private void cbbShift1_Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbShift1_Type.SelectedIndex == 0 || cbbShift1_Type.SelectedIndex == 2)
            {
                txtShift1_Tm1.Enabled = false;
                txtShift1_Tm2.Enabled = false;

                txtShift1_Tm1.Text = " 00:00";
                txtShift1_Tm2.Text = " 00:00";
            }
            else
            {
                txtShift1_Tm1.Enabled = true;
                txtShift1_Tm2.Enabled = true;
            }
        }

        private void cbbShift2_Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbShift2_Type.SelectedIndex == 0 || cbbShift2_Type.SelectedIndex == 2)
            {
                txtShift2_Tm1.Enabled = false;
                txtShift2_Tm2.Enabled = false;

                txtShift2_Tm1.Text = " 00:00";
                txtShift2_Tm2.Text = " 00:00";
            }
            else
            {
                txtShift2_Tm1.Enabled = true;
                txtShift2_Tm2.Enabled = true;
            }
        }

        private void cbbShift3_Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbShift3_Type.SelectedIndex == 0 || cbbShift3_Type.SelectedIndex == 2)
            {
                txtShift3_Tm1.Enabled = false;
                txtShift3_Tm2.Enabled = false;

                txtShift3_Tm1.Text = " 00:00";
                txtShift3_Tm2.Text = " 00:00";
            }
            else
            {
                txtShift3_Tm1.Enabled = true;
                txtShift3_Tm2.Enabled = true;
            }
        }

        private void cbbShift4_Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbShift4_Type.SelectedIndex == 0 || cbbShift4_Type.SelectedIndex == 2)
            {
                txtShift4_Tm1.Enabled = false;
                txtShift4_Tm2.Enabled = false;

                txtShift4_Tm1.Text = " 00:00";
                txtShift4_Tm2.Text = " 00:00";
            }
            else
            {
                txtShift4_Tm1.Enabled = true;
                txtShift4_Tm2.Enabled = true;
            }
        }

        private void cbbShift5_Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbShift5_Type.SelectedIndex == 0 || cbbShift5_Type.SelectedIndex == 2)
            {
                txtShift5_Tm1.Enabled = false;
                txtShift5_Tm2.Enabled = false;

                txtShift5_Tm1.Text = " 00:00";
                txtShift5_Tm2.Text = " 00:00";
            }
            else
            {
                txtShift5_Tm1.Enabled = true;
                txtShift5_Tm2.Enabled = true;
            }
        }

        private void btnRegist_Click(object sender, EventArgs e)
        {
            if (!CheckValidation()) return;

            if (GetItemIndex(txtCode.Text) >= 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CODE));
                txtCode.Focus();
                return;
            }

            if (!GetShiftData()) return;

            int l_size = 4;
            byte retVal = SocketManager.UDBClient.dbRecordWrite("wWorkShift", 83,
                        "C_Code", UDBClient.DefColType.COL_VCHAR, txtCode.Text, Common.GetLength(txtCode.Text),
                        "C_Name", UDBClient.DefColType.COL_VCHAR, txtName.Text, Common.GetLength(txtName.Text),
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
                ListViewItem lvi = new ListViewItem(txtCode.Text);
                lvi.SubItems.Add(txtName.Text);
                lsvData.Items.Insert(0, lvi);

                DBFunction dbFunction = new DBFunction();
                dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TNA, LOG.DETAIL_SHIFTCONFIG, LOG.PROC_INSERT, txtCode.Text);
                // View List 처리하고 ==> 서버로 변경내용 전파요청
                //((CViewWork*)theApp.pChildView[VIEW_WORK])->InsertViewItemWithShiftCode(m_sCode);
                //((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_SHIFT, JOB_PROC_INSERT, m_sCode);

                CodeName cn = new CodeName();
                cn.Code = txtCode.Text;
                cn.Name = txtName.Text;
                cn.ExInfo = sd;
                SystemConfig.WorkShiftInfo.Add(cn);


                SocketFunction sockFunction = new SocketFunction();
                sockFunction.BroadcastClientModify(JOB.CLASS_SHIFT, JOB.PROC_INSERT, txtCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_REGIST), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                log.Error("[W:wWorkShift] Fail to Regist Shift");
                return;
            }

        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            if (!CheckValidation()) return;

            int nIndex = GetItemIndex(txtCode.Text);
            if (nIndex < 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CODE));
                txtCode.Focus();
                return;
            }

            if (!GetShiftData()) return;

            int l_size = 4;
            string strQ;
            strQ = string.Format("where c_code = '{0}'", txtCode.Text);
            byte retVal = SocketManager.UDBClient.dbRecordUpdate("wWorkShift", 82, strQ,
                        "C_Name", UDBClient.DefColType.COL_VCHAR, txtName.Text, Common.GetLength(txtName.Text),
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
                lsvData.Items[nIndex].SubItems[1].Text = txtName.Text;
                DBFunction dbFunction = new DBFunction();
                dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TNA, LOG.DETAIL_SHIFTCONFIG, LOG.PROC_MODIFY, txtCode.Text);
                
                // View List 처리하고 ==> 서버로 통보
                //((CViewWork*)theApp.pChildView[VIEW_WORK])->ModifyViewItemWithShiftCode(m_sCode);
                //((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_SHIFT, JOB_PROC_MODIFY, m_sCode);
                
                CodeName cn = new CodeName();
                cn.Code = txtCode.Text;
                cn.Name = txtName.Text;
                cn.ExInfo = sd;
                SystemConfig.WorkShiftInfo.Update(cn);


                SocketFunction sockFunction = new SocketFunction();
                sockFunction.BroadcastClientModify(JOB.CLASS_SHIFT, JOB.PROC_MODIFY, txtCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_MODIFY), "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                log.Error("[U:wWorkShift] Fail to Modify Shift Data.!!!");
                return;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtCode.Text == Global.NONE_DEFINED2)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_DEFAULTCODE));
                txtCode.Focus();
                return;
            }
            if (txtCode.Text.Length > 2)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                txtCode.Focus();
                return;
            }

            int nItem = GetItemIndex(txtCode.Text);
            if (nItem < 0) // None
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CODE));
                txtCode.Focus();
                return;
            }

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE), "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            // 근태 코드의 해당 근무 미지정으로 변경(근무코드 읽어 해당 코드 '**'처리후 저장)
            // 나중에 메모리DB 쓸때 맹글자
            bool bResult = true;
            byte retVal = SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);

            string defcode;
            int codeLen = Common.GetLength(defcode = Global.NONE_DEFINED2);
            string strQ;
            strQ = string.Format("where C_ShiftCode = '{0}'", txtCode.Text);


            // 공휴일 근무 코드 변경
            strQ = string.Format("where C_HoliCode = '{0}'", txtCode.Text);
            retVal = SocketManager.UDBClient.dbRecordUpdate("tWorkType", 1, strQ,
                            "C_HoliShift", UDBClient.DefColType.COL_CHAR, defcode, codeLen);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[U:tWorkType] Fail to Delete Shift Code");
                bResult = false;
            }

            // DayShift 코드 삭제
            strQ = string.Format("where C_Code = '{0}'", txtCode.Text);
            retVal = SocketManager.UDBClient.dbRecordDelete("wWorkShift", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:wWorkShift] Fail to Delete Shift Code");
                bResult = false;
            }

            if (bResult)
            {
                 SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_COMMIT);
                SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                lsvData.Items.RemoveAt(nItem);

                DBFunction dbFunction = new DBFunction();
                dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TNA, LOG.DETAIL_SHIFTCONFIG, LOG.PROC_DELETE, txtCode.Text);
                
                // View List 처리하고 ==> 서버로 통보
                //((CViewWork*)theApp.pChildView[VIEW_WORK])->DeleteViewItemWithShiftCode(m_sCode);
                //((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB_CLASS_SHIFT, JOB_PROC_DELETE, m_sCode);

                SystemConfig.WorkShiftInfo.Remove(txtCode.Text);

                SocketFunction sockFunction = new SocketFunction();
                sockFunction.BroadcastClientModify(JOB.CLASS_SHIFT, JOB.PROC_DELETE, txtCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
            }
            else
            {
                 SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_ROLLBACK);
                SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);
            }
            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private bool CheckValidation()
        {
            if (txtCode.Text == Global.NONE_DEFINED)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_DEFAULTCODE));
                txtCode.Focus();
                return false;
            }


            //if (txtCode.Text.Length > 30 || !Common.IsNumeric(txtCode.Text))          by cider
            if (txtCode.Text.Length > 30 || !Common.IsRightCode(txtCode.Text, 0))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_CODEINVALID));
                txtCode.Focus();
                return false;
            }


            if (txtName.Text.Length == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_NAME));
                txtName.Focus();
                return false;
            }

            return true;
        }

        private int GetItemIndex(string code)
        {
            int nCount = lsvData.Items.Count;

            for (int i = 0; i < nCount; i++)
            {
                if (lsvData.Items[i].SubItems[0].Text == code)
                    return i;
            }
            return -1;
        }

        private bool GetShiftData()
        {
            string str;
            // 출퇴근 구간 확인
            if ((sd.RangeTime1 = wUtil.ConvDHHMMtoMinute(txtRangeTm1.Text)) < 0)
            {
                txtRangeTm1.Focus();
                str = string.Format("[{0}] : {1} \n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_RANGE_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE1));
                MessageBoxEx.Show(str); return false;
            }
            if ((sd.RangeTime2 = wUtil.ConvDHHMMtoMinute(txtRangeTm2.Text)) < 0)
            {
                txtRangeTm2.Focus();
                str = string.Format("[{0}] : {1} \n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_RANGE_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE1));
                MessageBoxEx.Show(str); return false;
            }
            if (sd.RangeTime2 <= sd.RangeTime1)
            {
                txtRangeTm1.Focus();
                str = string.Format("[{0}] : {1}", MultiLanguage.GetText(MultiLanUnique.TDC_RANGE_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME));
                MessageBoxEx.Show(str); return false;
            }
            sd.IgnoreAbsent = chkIgnoreAbsent.Checked == false ? 0 : 1;
            // 다중 출퇴근 구간 사용
            sd.MultiRange = chkMultiRange.Checked == false ? 0 : 1;
            // 출퇴근 인증모드
            sd.InOutMode = cbbInoutMode.SelectedIndex;

            // 지각 시간 체크
            if (chkLateTime.Checked)
            {
                sd.LateTime = wUtil.ConvDHHMMtoMinute(txtLateTime.Text);
                if (sd.LateTime == 1)
                {
                    txtLateTime.Focus();
                    MessageBoxEx.Show(string.Format("[{0}] : {1} \n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_LATE_TIME),
                        MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME),
                        MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE1)));
                    return false;

                }
                if ((sd.LateTime < sd.RangeTime1) || (sd.LateTime > sd.RangeTime2))
                {
                    txtLateTime.Focus();
                    MessageBoxEx.Show(string.Format("[{0}] : {1}", MultiLanguage.GetText(MultiLanUnique.TDC_LATE_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_OUTOF_AREA)));
                    return false;
                }
            }
            else
            {
                sd.LateTime = -1;
            }

            // 조퇴 시간 체크
            if (chkLackTime.Checked)
            {
                sd.LackTime = wUtil.ConvDHHMMtoMinute(txtLackTime.Text);
                if (sd.LateTime == 1)
                {
                    txtLackTime.Focus();
                    MessageBoxEx.Show(string.Format("[{0}] : {1} \n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_LACK_TIME),
                        MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME),
                        MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE1)));
                    return false;

                }
                if ((sd.LackTime < sd.RangeTime1) || (sd.LackTime > sd.RangeTime2))
                {
                    txtLackTime.Focus();
                    MessageBoxEx.Show(string.Format("[{0}] : {1}", MultiLanguage.GetText(MultiLanUnique.TDC_LACK_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_OUTOF_AREA)));
                    return false;
                }
            }
            else
            {
                sd.LackTime = -1;
            }

            // 제1설정 확인
            sd.SF1.Work = cbbShift1_Work.SelectedIndex;
            sd.SF1.Type = cbbShift1_Type.SelectedIndex;
            if (sd.SF1.Type == 1) // DHHMM 형태 입력
            {
                int time1 = sd.SF1.Time1;
                int time2 = sd.SF1.Time2;
                if (!GetAreaTimes(true, ref time1, ref time2, txtShift1_Tm1, txtShift1_Tm2, sd.RangeTime1, sd.RangeTime2, MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET1)))
                    return false;
                sd.SF1.Time1 = time1;
                sd.SF1.Time2 = time2;
            }
            else // HHMM 형태 입력
            {
                sd.SF1.Time1 = wUtil.ConvHHMMtoMinute(txtShift1_Tm1.Text);
                if (sd.SF1.Time1 < 0)
                {
                    txtShift1_Tm1.Focus();
                    str = string.Format("[{0}] : {1} \n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET1), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2));
                    MessageBoxEx.Show(str); return false;
                }
                sd.SF1.Time2 = wUtil.ConvHHMMtoMinute(txtShift1_Tm2.Text);
                if (sd.SF1.Time2 < 0)
                {
                    txtShift1_Tm2.Focus();
                    str = string.Format("[{0}] : {1} \n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET1), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2));
                    MessageBoxEx.Show(str); return false;
                }
            }
            // 제2설정 확인
            sd.SF2.Work = cbbShift2_Work.SelectedIndex;
            sd.SF2.Type = cbbShift2_Type.SelectedIndex;
            if (sd.SF2.Type == 1) // DHHMM 형태 입력
            {
                int time1 = sd.SF2.Time1;
                int time2 = sd.SF2.Time2;
                if (!GetAreaTimes(true, ref time1, ref time2, txtShift2_Tm1, txtShift2_Tm2, sd.RangeTime1, sd.RangeTime2, MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET2))) return false;
                sd.SF2.Time1 = time1;
                sd.SF2.Time2 = time2;
            }
            else // HHMM 형태 입력
            {
                sd.SF2.Time1 = wUtil.ConvHHMMtoMinute(txtShift2_Tm1.Text);
                if (sd.SF2.Time1 < 0)
                {
                    txtShift2_Tm1.Focus();
                    str = string.Format("[{0}] : {1} \n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET2), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2));
                    MessageBoxEx.Show(str); return false;
                }
                sd.SF2.Time2 = wUtil.ConvHHMMtoMinute(txtShift2_Tm2.Text);
                if (sd.SF2.Time2 < 0)
                {
                    txtShift2_Tm2.Focus();
                    str = string.Format("[{0}] : {1} \n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET2), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2));
                    MessageBoxEx.Show(str); return false;
                }
            }
            // 제3설정 확인
            sd.SF3.Work = cbbShift3_Work.SelectedIndex;
            sd.SF3.Type = cbbShift3_Type.SelectedIndex;
            if (sd.SF3.Type == 1) // DHHMM 형태 입력
            {
                int time1 = sd.SF3.Time1;
                int time2 = sd.SF3.Time2;
                if (!GetAreaTimes(true, ref time1, ref time2, txtShift3_Tm1, txtShift3_Tm2, sd.RangeTime1, sd.RangeTime2, MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET3))) return false;
                sd.SF3.Time1 = time1;
                sd.SF3.Time2 = time2;
            }
            else // HHMM 형태 입력
            {
                sd.SF3.Time1 = wUtil.ConvHHMMtoMinute(txtShift3_Tm1.Text);
                if (sd.SF3.Time1 < 0)
                {
                    txtShift3_Tm1.Focus();
                    str = string.Format("[{0}] : {1} \n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET3), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2));
                    MessageBoxEx.Show(str); return false;
                }
                sd.SF3.Time2 = wUtil.ConvHHMMtoMinute(txtShift3_Tm2.Text);
                if (sd.SF3.Time2 < 0)
                {
                    txtShift3_Tm2.Focus();
                    str = string.Format("[{0}] : {1} \n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET3), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2));
                    MessageBoxEx.Show(str); return false;
                }
            }
            // 제4설정 확인
            sd.SF4.Work = cbbShift4_Work.SelectedIndex;
            sd.SF4.Type = cbbShift4_Type.SelectedIndex;
            if (sd.SF4.Type == 1) // DHHMM 형태 입력
            {
                int time1 = sd.SF4.Time1;
                int time2 = sd.SF4.Time2;
                if (!GetAreaTimes(true, ref time1, ref time2, txtShift4_Tm1, txtShift4_Tm2, sd.RangeTime1, sd.RangeTime2, MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET4))) return false;
                sd.SF4.Time1 = time1;
                sd.SF4.Time2 = time2;
            }
            else // HHMM 형태 입력
            {
                sd.SF4.Time1 = wUtil.ConvHHMMtoMinute(txtShift4_Tm1.Text);
                if (sd.SF4.Time1 < 0)
                {
                    txtShift4_Tm1.Focus();
                    str = string.Format("[{0}] : {1} \n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET4), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2));
                    MessageBoxEx.Show(str); return false;
                }
                sd.SF4.Time2 = wUtil.ConvHHMMtoMinute(txtShift4_Tm2.Text);
                if (sd.SF4.Time2 < 0)
                {
                    txtShift4_Tm2.Focus();
                    str = string.Format("[{0}] : {1} \n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET4), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2));
                    MessageBoxEx.Show(str); return false;
                }
            }
            // 제5설정 확인
            sd.SF5.Work = cbbShift5_Work.SelectedIndex;
            sd.SF5.Type = cbbShift5_Type.SelectedIndex;
            if (sd.SF5.Type == 1) // DHHMM 형태 입력
            {
                int time1 = sd.SF5.Time1;
                int time2 = sd.SF5.Time2;
                if (!GetAreaTimes(true, ref time1, ref time2, txtShift5_Tm1, txtShift5_Tm2, sd.RangeTime1, sd.RangeTime2, MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET5))) return false;
                sd.SF5.Time1 = time1;
                sd.SF5.Time2 = time2;
            }
            else // HHMM 형태 입력
            {
                sd.SF5.Time1 = wUtil.ConvHHMMtoMinute(txtShift5_Tm1.Text);
                if (sd.SF5.Time1 < 0)
                {
                    txtShift5_Tm1.Focus();
                    str = string.Format("[{0}] : {1} \n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET5), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2));
                    MessageBoxEx.Show(str); return false;
                }
                sd.SF5.Time2 = wUtil.ConvHHMMtoMinute(txtShift5_Tm2.Text);
                if (sd.SF5.Time2 < 0)
                {
                    txtShift5_Tm2.Focus();
                    str = string.Format("[{0}] : {1} \n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_SHIFT_SET5), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE2));
                    MessageBoxEx.Show(str); return false;
                }
            }
            return true;
        }







































        // util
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

        private void btnDetailInout_Click(object sender, EventArgs e)
        {
            //string str;
            if ((sd.RangeTime1 = wUtil.ConvDHHMMtoMinute(txtRangeTm1.Text)) < 0)
            {
                txtRangeTm1.Focus();
                MessageBoxEx.Show(string.Format("[{0}] : {1} \n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_RANGE_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE1)));
                return;
            }
            if ((sd.RangeTime2 = wUtil.ConvDHHMMtoMinute(txtRangeTm2.Text)) < 0)
            {
                txtRangeTm2.Focus();
                MessageBoxEx.Show(string.Format("[{0}] : {1} \n{2}", MultiLanguage.GetText(MultiLanUnique.TDC_RANGE_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_TIME_SAMPLE1)));
                return;
            }
            if (sd.RangeTime2 <= sd.RangeTime1)
            {
                txtRangeTm1.Focus();
                MessageBoxEx.Show(string.Format("[{0}] : {1}", MultiLanguage.GetText(MultiLanUnique.TDC_RANGE_TIME), MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_TIME)));
                return;
            }
            // 결근 무시 옵션
            sd.IgnoreAbsent = chkIgnoreAbsent.Checked == false ? 0 : 1;
            // 다중 출퇴근 사용옵션
            sd.MultiRange = chkMultiRange.Checked == false ? 0 : 1;

            SetDetailInoutFm dlg = new SetDetailInoutFm();
            dlg.SD = sd;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                sd = dlg.SD;
                txtRangeTm1.Text = wUtil.ConvDHHMMfromMinute(sd.RangeTime1);
                txtRangeTm2.Text = wUtil.ConvDHHMMfromMinute(sd.RangeTime2);
            }
        }

        private void lsvData_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvData.SelectedItems.Count < 1 || lsvData.SelectedItems[0].Index < 0) return;

            RefreshData(lsvData.SelectedItems[0].SubItems[0].Text);
        }

        private void btnDetailWorkShift_Click(object sender, EventArgs e)
        {
            sd.IgnoreAbsent = chkIgnoreAbsent.Checked == false ? 0 : 1;
            sd.MultiRange = chkMultiRange.Checked == false ? 0 : 1;
            sd.SF1.Work = cbbShift1_Work.SelectedIndex;
            sd.SF1.Type = cbbShift1_Type.SelectedIndex;
            sd.SF2.Work = cbbShift2_Work.SelectedIndex;
            sd.SF2.Type = cbbShift2_Type.SelectedIndex;
            sd.SF3.Work = cbbShift3_Work.SelectedIndex;
            sd.SF3.Type = cbbShift3_Type.SelectedIndex;
            sd.SF4.Work = cbbShift4_Work.SelectedIndex;
            sd.SF4.Type = cbbShift4_Type.SelectedIndex;
            sd.SF5.Work = cbbShift5_Work.SelectedIndex;
            sd.SF5.Type = cbbShift5_Type.SelectedIndex;

            SetDetailWorkShiftFm dlg = new SetDetailWorkShiftFm();
            dlg.SD = sd;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                sd = dlg.SD;
            }
        }








    }
}

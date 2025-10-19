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
using System.Collections.Specialized;

namespace unis.presentation.view.work
{
    public partial class RegWorkTypeFm : BasicStyle3Fm
    {
        public delegate void UpdateDelegate(JOB info, int id);
        public event UpdateDelegate onUpdate;

        private LogManager log = new common.LogManager(LogType.Manager);

        public WorkData WD { get; set; }


        public RegWorkTypeFm()
        {
            InitializeComponent();

            this.lsvSchedule.AddSubItem = true;
            StringCollection grades = new StringCollection();
            //grades.AddRange(new string[] { "A", "B", "C", "D", "E" });
            foreach (CodeName cn in SystemConfig.WorkShiftInfo.GetCodeNames())
            {
                grades.Add(Common.GetCodeNameString(cn));
            }

            // Set the combobox
            lsvSchedule.AddComboBoxCell(-1, 2, grades);
            lsvSchedule.AddEditableCell(-1, 3);

            for (int i = 1; i <= 30; i++)
            {
                string str;
                str = string.Format("{0} {1}", i, MultiLanguage.GetText(MultiLanUnique.TDC_DATE));
                cbbSpinCount.Items.Add(str);
            }

            // 등록된 코드 리스트
            foreach (CodeName cn in SystemConfig.WorkTypeInfo.GetCodeNames())
            {
                if (cn.Code == Global.NONE_DEFINED) continue;

                ListViewItem lvi = new ListViewItem(cn.Code);
                lvi.SubItems.Add(cn.Name);
                lsvData.Items.Add(lvi);
            }
            //m_lcList.DeleteItem(0); 	// 기본코드 삭제
            
            //InitControlText();
            RefreshData("");
        }

        public override void InitControlText()
        {
            base.InitControlText();

            // Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_REG_WORK_TYPE);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_REGWORKTYPE);

            // Text 변경
            lblCode.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            lblName.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            btnRegist.Text = MultiLanguage.GetText(MultiLanUnique.TDM_ADD);
            btnModify.Text = MultiLanguage.GetText(MultiLanUnique.TDM_MODIFY);
            btnDelete.Text = MultiLanguage.GetText(MultiLanUnique.TDM_DELETE);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            lblHolidayCode.Text = MultiLanguage.GetText(MultiLanUnique.TDC_HOLI_CODE);
            lblHolidayShift.Text = MultiLanguage.GetText(MultiLanUnique.TDC_HOLI_SHIFT);
            lblBasicDay.Text = MultiLanguage.GetText(MultiLanUnique.TDC_BASIC_DAY);
            lblSpinCount.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SPIN_COUNT);

            btnDetailWorkTime1.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDC_WT1TIME), MultiLanguage.GetText(MultiLanUnique.TDC_DETAIL));
            btnDetailWorkTime2.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDC_WT2TIME), MultiLanguage.GetText(MultiLanUnique.TDC_DETAIL));
            btnDetailWorkTime3.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDC_WT3TIME), MultiLanguage.GetText(MultiLanUnique.TDC_DETAIL));
            btnDetailWorkTime4.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDC_WT4TIME), MultiLanguage.GetText(MultiLanUnique.TDC_DETAIL));
            btnDetailWorkTime5.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDC_WT5TIME), MultiLanguage.GetText(MultiLanUnique.TDC_DETAIL));
            btnDetailWorkTime6.Text = string.Format("{0} {1}", MultiLanguage.GetText(MultiLanUnique.TDC_WT6TIME), MultiLanguage.GetText(MultiLanUnique.TDC_DETAIL));

            // Frame 변경
            grbInputInfo.Text = MultiLanguage.GetText(MultiLanUnique.TDS_INPUTINFO);
            grbSetHoliday.Text = MultiLanguage.GetText(MultiLanUnique.TDC_HOLIDAYINFO);
            grbSetSchedule.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_SCHEDULE);
            grbDetailWorkTime.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DETAIL_WORKTIME);

            col_code.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);

            col_date.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WORKDATE);
            col_yoil.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK);
            col_specify.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_SHIFT);
            col_input.Text = MultiLanguage.GetText(MultiLanUnique.TDC_DIRECT_INPUT);

        }

        public override void InitFont()
        {
            base.InitFont();

            this.Font = base.Font;
            grbInputInfo.Font = base.Font;
            grbDetailWorkTime.Font = base.Font;
            grbSetSchedule.Font = base.Font;

            btnRegist.Font = Font;
            btnModify.Font = Font;
            btnDelete.Font = Font;
            btnClose.Font = Font;
        }

        private void RefreshData(string code)
        {
            GetCodeNameToCombo(cbbHolidayCode, "cHoliday", "", true);
            GetCodeNameToCombo(cbbHolidayShift, "wWorkShift", "", true);

            string strCode, strName;

            if (string.IsNullOrEmpty(code)) // 각 항목 초기화
            {
                strCode = "";
                strName = "";
                WD = new WorkData();
                WD.BasicDay = DateTime.Now.ToString("yyyyMMdd");// "20070101";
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
            else // 
            {
                CodeName cn = SystemConfig.WorkTypeInfo.GetCodeName(code);
                if (cn == null)
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CODE));
                    SystemConfig.WorkTypeInfo.Remove(code);
                    int nIndex = GetItemIndex(code);
                    lsvData.Items.RemoveAt(nIndex);
                    return;
                }
                DBFunction dbFunc = new DBFunction();
                cn = dbFunc.GetWorkType(code);
                strCode = code;
                strName = cn.Name;                
                WD = (WorkData)cn.ExInfo;

            }

            txtCode.Text = strCode;
            txtName.Text = strName;
            cbbHolidayCode.SelectedIndex = GetIndexToCombo(cbbHolidayCode, WD.HoliCode);
            cbbHolidayShift.SelectedIndex = GetIndexToCombo(cbbHolidayShift, WD.HoliShift);
            dtpBasicDay.Text = WD.BasicDay.Insert(6, "-").Insert(4, "-");
            cbbSpinCount.SelectedIndex = WD.SpinCount - 1;

            cbbSpinCount_SelectedIndexChanged(this, new EventArgs());
        }

        bool GetCodeNameToCombo(ComboBox pWnd, string tName, string wh, bool bReset)
        {
            if (bReset) pWnd.Items.Clear(); // 기존 내용 삭제

            //string str;
            byte[] d_code = new byte[SIZE.MAX_CODE_SIZE + 1];
            byte[] d_name = new byte[SIZE.NAME + 1];
            byte[] codeLen = new byte[4];
            byte[] nameLen = new byte[4];

            byte retVal;
            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead(tName, 2, wh,
                "c_code", UDBClient.DefColType.COL_VCHAR, d_code, d_code.Length, codeLen,
                "c_name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, nameLen);

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        string code = Common.GetString(d_code, 0, BitConverter.ToInt32(codeLen, 0));
                        string name = Common.GetString(d_name, 0, BitConverter.ToInt32(nameLen, 0));
                        pWnd.Items.Add(string.Format("{0} : {1}", code, name));
                    }
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }
            return true;
        }

        int GetIndexToCombo(ComboBox pWnd, string code)
        {
            for (int i = 0; i < pWnd.Items.Count; i++)
            {
                if (((string)pWnd.Items[i]).Split(':')[0].Trim() == code)
                    return i;
            }
            return -1;
        }

        private void lsvData_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvData.SelectedItems.Count < 1) return;
            RefreshData(lsvData.SelectedItems[0].SubItems[0].Text);
        }

        private void btnDetailWorkTime1_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtCode.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            SetDetailWorkTimeFm dlg = new SetDetailWorkTimeFm();
            dlg.Title = btnDetailWorkTime1.Text;
            dlg.WT = WD.WT1;
            dlg.ST = WD.ST1;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                WD.WT1 = dlg.WT;
                WD.ST1 = dlg.ST;

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_MODIFY));
            }
        }

        private void btnDetailWorkTime2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCode.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            SetDetailWorkTimeFm dlg = new SetDetailWorkTimeFm();
            dlg.Title = btnDetailWorkTime2.Text;
            dlg.WT = WD.WT2;
            dlg.ST = WD.ST2;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                WD.WT2 = dlg.WT;
                WD.ST2 = dlg.ST;

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_MODIFY));
            }
        }

        private void btnDetailWorkTime3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCode.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            SetDetailWorkTimeFm dlg = new SetDetailWorkTimeFm();
            dlg.Title = btnDetailWorkTime3.Text;
            dlg.WT = WD.WT3;
            dlg.ST = WD.ST3;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                WD.WT3 = dlg.WT;
                WD.ST3 = dlg.ST;

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_MODIFY));
            }
        }

        private void btnDetailWorkTime4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCode.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            SetDetailWorkTimeFm dlg = new SetDetailWorkTimeFm();
            dlg.Title = btnDetailWorkTime4.Text;
            dlg.WT = WD.WT4;
            dlg.ST = WD.ST4;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                WD.WT4 = dlg.WT;
                WD.ST4 = dlg.ST;

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_MODIFY));
            }
        }

        private void btnDetailWorkTime5_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCode.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            SetDetailWorkTimeFm dlg = new SetDetailWorkTimeFm();
            dlg.Title = btnDetailWorkTime5.Text;
            dlg.WT = WD.WT5;
            dlg.ST = WD.ST5;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                WD.WT5 = dlg.WT;
                WD.ST5 = dlg.ST;

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_MODIFY));
            }
        }

        private void btnDetailWorkTime6_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCode.Text))
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_NOSELECT));
                return;
            }

            SetDetailWorkTimeFm dlg = new SetDetailWorkTimeFm();
            dlg.Title = btnDetailWorkTime6.Text;
            dlg.WT = WD.WT6;
            dlg.ST = WD.ST6;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                WD.WT6 = dlg.WT;
                WD.ST6 = dlg.ST;

                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_MODIFY));
            }
        }

        private void btnRegist_Click(object sender, EventArgs e)
        {
            if (!CheckValidation()) return;

            // 기존 코드 체크

            int nItem = GetItemIndex(txtCode.Text);
            if (nItem >= 0) // Exist
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_EXIST_CODE));
                txtCode.Focus();
                return;
            }

            WorkData wd;
            if (!GetWorkTypeValue(out wd)) return;

            int l_shift = Common.GetLength(wd.ShiftCode);
            int l_holicode = 4; int l_holishift = 2;
            int l_date = 8; // YYYYMMDD
            int l_size = 4;

            byte retVal = SocketManager.UDBClient.dbRecordWrite("tWorkType", 97,
                    "C_Code", UDBClient.DefColType.COL_VCHAR, txtCode.Text, Common.GetLength(txtCode.Text),
                    "C_Name", UDBClient.DefColType.COL_VCHAR, txtName.Text, Common.GetLength(txtName.Text),
                    "C_BasicDay", UDBClient.DefColType.COL_CHAR, wd.BasicDay, l_date,
                    "L_SpinCount", UDBClient.DefColType.COL_LONG, wd.SpinCount, l_size,
                    "C_ShiftCode", UDBClient.DefColType.COL_VCHAR, wd.ShiftCode, l_shift,
                    "C_HoliCode", UDBClient.DefColType.COL_CHAR, wd.HoliCode, l_holicode,
                    "C_HoliShift", UDBClient.DefColType.COL_CHAR, wd.HoliShift, l_holishift,
                    "L_WT1Unit", UDBClient.DefColType.COL_LONG, wd.WT1.Unit, l_size,
                    "L_WT1AddTime", UDBClient.DefColType.COL_LONG, wd.WT1.AddTime, l_size,
                    "L_WT1AddCondi", UDBClient.DefColType.COL_LONG, wd.WT1.AddCondi, l_size,
                    "L_WT1DelTime", UDBClient.DefColType.COL_LONG, wd.WT1.DelTime, l_size,
                    "L_WT1DelCondi", UDBClient.DefColType.COL_LONG, wd.WT1.DelCondi, l_size,
                    "L_WT1Min", UDBClient.DefColType.COL_LONG, wd.WT1.Min, l_size,
                    "L_WT1Max", UDBClient.DefColType.COL_LONG, wd.WT1.Max, l_size,
                    "L_WT1Rate", UDBClient.DefColType.COL_LONG, wd.WT1.Rate, l_size,
                    "L_ST1AddTime", UDBClient.DefColType.COL_LONG, wd.ST1.AddTime, l_size,
                    "L_ST1AddCondi", UDBClient.DefColType.COL_LONG, wd.ST1.AddCondi, l_size,
                    "L_ST1DelTime", UDBClient.DefColType.COL_LONG, wd.ST1.DelTime, l_size,
                    "L_ST1DelCondi", UDBClient.DefColType.COL_LONG, wd.ST1.DelCondi, l_size,
                    "L_ST1Min", UDBClient.DefColType.COL_LONG, wd.ST1.Min, l_size,
                    "L_ST1Max", UDBClient.DefColType.COL_LONG, wd.ST1.Max, l_size,
                    "L_ST1Trans", UDBClient.DefColType.COL_LONG, wd.ST1.Trans, l_size,
                    "L_WT2Unit", UDBClient.DefColType.COL_LONG, wd.WT2.Unit, l_size,
                    "L_WT2AddTime", UDBClient.DefColType.COL_LONG, wd.WT2.AddTime, l_size,
                    "L_WT2AddCondi", UDBClient.DefColType.COL_LONG, wd.WT2.AddCondi, l_size,
                    "L_WT2DelTime", UDBClient.DefColType.COL_LONG, wd.WT2.DelTime, l_size,
                    "L_WT2DelCondi", UDBClient.DefColType.COL_LONG, wd.WT2.DelCondi, l_size,
                    "L_WT2Min", UDBClient.DefColType.COL_LONG, wd.WT2.Min, l_size,
                    "L_WT2Max", UDBClient.DefColType.COL_LONG, wd.WT2.Max, l_size,
                    "L_WT2Rate", UDBClient.DefColType.COL_LONG, wd.WT2.Rate, l_size,
                    "L_ST2AddTime", UDBClient.DefColType.COL_LONG, wd.ST2.AddTime, l_size,
                    "L_ST2AddCondi", UDBClient.DefColType.COL_LONG, wd.ST2.AddCondi, l_size,
                    "L_ST2DelTime", UDBClient.DefColType.COL_LONG, wd.ST2.DelTime, l_size,
                    "L_ST2DelCondi", UDBClient.DefColType.COL_LONG, wd.ST2.DelCondi, l_size,
                    "L_ST2Min", UDBClient.DefColType.COL_LONG, wd.ST2.Min, l_size,
                    "L_ST2Max", UDBClient.DefColType.COL_LONG, wd.ST2.Max, l_size,
                    "L_ST2Trans", UDBClient.DefColType.COL_LONG, wd.ST2.Trans, l_size,
                    "L_WT3Unit", UDBClient.DefColType.COL_LONG, wd.WT3.Unit, l_size,
                    "L_WT3AddTime", UDBClient.DefColType.COL_LONG, wd.WT3.AddTime, l_size,
                    "L_WT3AddCondi", UDBClient.DefColType.COL_LONG, wd.WT3.AddCondi, l_size,
                    "L_WT3DelTime", UDBClient.DefColType.COL_LONG, wd.WT3.DelTime, l_size,
                    "L_WT3DelCondi", UDBClient.DefColType.COL_LONG, wd.WT3.DelCondi, l_size,
                    "L_WT3Min", UDBClient.DefColType.COL_LONG, wd.WT3.Min, l_size,
                    "L_WT3Max", UDBClient.DefColType.COL_LONG, wd.WT3.Max, l_size,
                    "L_WT3Rate", UDBClient.DefColType.COL_LONG, wd.WT3.Rate, l_size,
                    "L_ST3AddTime", UDBClient.DefColType.COL_LONG, wd.ST3.AddTime, l_size,
                    "L_ST3AddCondi", UDBClient.DefColType.COL_LONG, wd.ST3.AddCondi, l_size,
                    "L_ST3DelTime", UDBClient.DefColType.COL_LONG, wd.ST3.DelTime, l_size,
                    "L_ST3DelCondi", UDBClient.DefColType.COL_LONG, wd.ST3.DelCondi, l_size,
                    "L_ST3Min", UDBClient.DefColType.COL_LONG, wd.ST3.Min, l_size,
                    "L_ST3Max", UDBClient.DefColType.COL_LONG, wd.ST3.Max, l_size,
                    "L_ST3Trans", UDBClient.DefColType.COL_LONG, wd.ST3.Trans, l_size,
                    "L_WT4Unit", UDBClient.DefColType.COL_LONG, wd.WT4.Unit, l_size,
                    "L_WT4AddTime", UDBClient.DefColType.COL_LONG, wd.WT4.AddTime, l_size,
                    "L_WT4AddCondi", UDBClient.DefColType.COL_LONG, wd.WT4.AddCondi, l_size,
                    "L_WT4DelTime", UDBClient.DefColType.COL_LONG, wd.WT4.DelTime, l_size,
                    "L_WT4DelCondi", UDBClient.DefColType.COL_LONG, wd.WT4.DelCondi, l_size,
                    "L_WT4Min", UDBClient.DefColType.COL_LONG, wd.WT4.Min, l_size,
                    "L_WT4Max", UDBClient.DefColType.COL_LONG, wd.WT4.Max, l_size,
                    "L_WT4Rate", UDBClient.DefColType.COL_LONG, wd.WT4.Rate, l_size,
                    "L_ST4AddTime", UDBClient.DefColType.COL_LONG, wd.ST4.AddTime, l_size,
                    "L_ST4AddCondi", UDBClient.DefColType.COL_LONG, wd.ST4.AddCondi, l_size,
                    "L_ST4DelTime", UDBClient.DefColType.COL_LONG, wd.ST4.DelTime, l_size,
                    "L_ST4DelCondi", UDBClient.DefColType.COL_LONG, wd.ST4.DelCondi, l_size,
                    "L_ST4Min", UDBClient.DefColType.COL_LONG, wd.ST4.Min, l_size,
                    "L_ST4Max", UDBClient.DefColType.COL_LONG, wd.ST4.Max, l_size,
                    "L_ST4Trans", UDBClient.DefColType.COL_LONG, wd.ST4.Trans, l_size,
                    "L_WT5Unit", UDBClient.DefColType.COL_LONG, wd.WT5.Unit, l_size,
                    "L_WT5AddTime", UDBClient.DefColType.COL_LONG, wd.WT5.AddTime, l_size,
                    "L_WT5AddCondi", UDBClient.DefColType.COL_LONG, wd.WT5.AddCondi, l_size,
                    "L_WT5DelTime", UDBClient.DefColType.COL_LONG, wd.WT5.DelTime, l_size,
                    "L_WT5DelCondi", UDBClient.DefColType.COL_LONG, wd.WT5.DelCondi, l_size,
                    "L_WT5Min", UDBClient.DefColType.COL_LONG, wd.WT5.Min, l_size,
                    "L_WT5Max", UDBClient.DefColType.COL_LONG, wd.WT5.Max, l_size,
                    "L_WT5Rate", UDBClient.DefColType.COL_LONG, wd.WT5.Rate, l_size,
                    "L_ST5AddTime", UDBClient.DefColType.COL_LONG, wd.ST5.AddTime, l_size,
                    "L_ST5AddCondi", UDBClient.DefColType.COL_LONG, wd.ST5.AddCondi, l_size,
                    "L_ST5DelTime", UDBClient.DefColType.COL_LONG, wd.ST5.DelTime, l_size,
                    "L_ST5DelCondi", UDBClient.DefColType.COL_LONG, wd.ST5.DelCondi, l_size,
                    "L_ST5Min", UDBClient.DefColType.COL_LONG, wd.ST5.Min, l_size,
                    "L_ST5Max", UDBClient.DefColType.COL_LONG, wd.ST5.Max, l_size,
                    "L_ST5Trans", UDBClient.DefColType.COL_LONG, wd.ST5.Trans, l_size,
                    "L_WT6Unit", UDBClient.DefColType.COL_LONG, wd.WT6.Unit, l_size,
                    "L_WT6AddTime", UDBClient.DefColType.COL_LONG, wd.WT6.AddTime, l_size,
                    "L_WT6AddCondi", UDBClient.DefColType.COL_LONG, wd.WT6.AddCondi, l_size,
                    "L_WT6DelTime", UDBClient.DefColType.COL_LONG, wd.WT6.DelTime, l_size,
                    "L_WT6DelCondi", UDBClient.DefColType.COL_LONG, wd.WT6.DelCondi, l_size,
                    "L_WT6Min", UDBClient.DefColType.COL_LONG, wd.WT6.Min, l_size,
                    "L_WT6Max", UDBClient.DefColType.COL_LONG, wd.WT6.Max, l_size,
                    "L_WT6Rate", UDBClient.DefColType.COL_LONG, wd.WT6.Rate, l_size,
                    "L_ST6AddTime", UDBClient.DefColType.COL_LONG, wd.ST6.AddTime, l_size,
                    "L_ST6AddCondi", UDBClient.DefColType.COL_LONG, wd.ST6.AddCondi, l_size,
                    "L_ST6DelTime", UDBClient.DefColType.COL_LONG, wd.ST6.DelTime, l_size,
                    "L_ST6DelCondi", UDBClient.DefColType.COL_LONG, wd.ST6.DelCondi, l_size,
                    "L_ST6Min", UDBClient.DefColType.COL_LONG, wd.ST6.Min, l_size,
                    "L_ST6Max", UDBClient.DefColType.COL_LONG, wd.ST6.Max, l_size,
                    "L_ST6Trans", UDBClient.DefColType.COL_LONG, wd.ST6.Trans, l_size);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                CodeName cn = new CodeName();
                cn.Code = txtCode.Text;
                cn.Name = txtName.Text;
                cn.ExInfo = wd;
                SystemConfig.WorkTypeInfo.Add(cn);

                ListViewItem lvi = new ListViewItem(txtCode.Text);
                lvi.SubItems.Add(txtName.Text);
                lsvData.Items.Add(lvi);

                DBFunction dbFunction = new DBFunction();
                dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TNA, LOG.DETAIL_SET_SCHEDULE, LOG.PROC_INSERT, txtCode.Text);

                // View List 처리하고 ==> 서버로 변경내용 전파요청
                //((CViewWork*)theApp.pChildView[VIEW_WORK])->InsertViewItemWithWorkCode(m_sCode);
                //((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB.CLASS_WORK, JOB.PROC_INSERT, m_sCode);

                SocketFunction sockFunction = new SocketFunction();
                sockFunction.BroadcastClientModify(JOB.CLASS_WORK, JOB.PROC_INSERT, txtCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                RefreshData("");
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

            // 기존 코드 체크

            int nItem = GetItemIndex(txtCode.Text);
            if (nItem < 0) // Exist
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CODE));
                txtCode.Focus();
                return;
            }

            WorkData wd;
            if (!GetWorkTypeValue(out wd)) return;

            int l_shift = wd.ShiftCode.Length;
            int l_holicode = 4; int l_holishift = 2;
            int l_date = 8; // YYYYMMDD
            int l_size = 4;
            string strQ;

            strQ = string.Format("where c_code = '{0}'", txtCode.Text);
            byte retVal = SocketManager.UDBClient.dbRecordUpdate("tWorkType", 96, strQ,
                        "C_Name", UDBClient.DefColType.COL_VCHAR, txtName.Text, Common.GetLength(txtName.Text),
                        "C_BasicDay", UDBClient.DefColType.COL_CHAR, wd.BasicDay, l_date,
                        "L_SpinCount", UDBClient.DefColType.COL_LONG, wd.SpinCount, l_size,
                        "C_ShiftCode", UDBClient.DefColType.COL_VCHAR, wd.ShiftCode, l_shift,
                        "C_HoliCode", UDBClient.DefColType.COL_CHAR, wd.HoliCode, l_holicode,
                        "C_HoliShift", UDBClient.DefColType.COL_CHAR, wd.HoliShift, l_holishift,
                        "L_WT1Unit", UDBClient.DefColType.COL_LONG, wd.WT1.Unit, l_size,
                        "L_WT1AddTime", UDBClient.DefColType.COL_LONG, wd.WT1.AddTime, l_size,
                        "L_WT1AddCondi", UDBClient.DefColType.COL_LONG, wd.WT1.AddCondi, l_size,
                        "L_WT1DelTime", UDBClient.DefColType.COL_LONG, wd.WT1.DelTime, l_size,
                        "L_WT1DelCondi", UDBClient.DefColType.COL_LONG, wd.WT1.DelCondi, l_size,
                        "L_WT1Min", UDBClient.DefColType.COL_LONG, wd.WT1.Min, l_size,
                        "L_WT1Max", UDBClient.DefColType.COL_LONG, wd.WT1.Max, l_size,
                        "L_WT1Rate", UDBClient.DefColType.COL_LONG, wd.WT1.Rate, l_size,
                        "L_ST1AddTime", UDBClient.DefColType.COL_LONG, wd.ST1.AddTime, l_size,
                        "L_ST1AddCondi", UDBClient.DefColType.COL_LONG, wd.ST1.AddCondi, l_size,
                        "L_ST1DelTime", UDBClient.DefColType.COL_LONG, wd.ST1.DelTime, l_size,
                        "L_ST1DelCondi", UDBClient.DefColType.COL_LONG, wd.ST1.DelCondi, l_size,
                        "L_ST1Min", UDBClient.DefColType.COL_LONG, wd.ST1.Min, l_size,
                        "L_ST1Max", UDBClient.DefColType.COL_LONG, wd.ST1.Max, l_size,
                        "L_ST1Trans", UDBClient.DefColType.COL_LONG, wd.ST1.Trans, l_size,
                        "L_WT2Unit", UDBClient.DefColType.COL_LONG, wd.WT2.Unit, l_size,
                        "L_WT2AddTime", UDBClient.DefColType.COL_LONG, wd.WT2.AddTime, l_size,
                        "L_WT2AddCondi", UDBClient.DefColType.COL_LONG, wd.WT2.AddCondi, l_size,
                        "L_WT2DelTime", UDBClient.DefColType.COL_LONG, wd.WT2.DelTime, l_size,
                        "L_WT2DelCondi", UDBClient.DefColType.COL_LONG, wd.WT2.DelCondi, l_size,
                        "L_WT2Min", UDBClient.DefColType.COL_LONG, wd.WT2.Min, l_size,
                        "L_WT2Max", UDBClient.DefColType.COL_LONG, wd.WT2.Max, l_size,
                        "L_WT2Rate", UDBClient.DefColType.COL_LONG, wd.WT2.Rate, l_size,
                        "L_ST2AddTime", UDBClient.DefColType.COL_LONG, wd.ST2.AddTime, l_size,
                        "L_ST2AddCondi", UDBClient.DefColType.COL_LONG, wd.ST2.AddCondi, l_size,
                        "L_ST2DelTime", UDBClient.DefColType.COL_LONG, wd.ST2.DelTime, l_size,
                        "L_ST2DelCondi", UDBClient.DefColType.COL_LONG, wd.ST2.DelCondi, l_size,
                        "L_ST2Min", UDBClient.DefColType.COL_LONG, wd.ST2.Min, l_size,
                        "L_ST2Max", UDBClient.DefColType.COL_LONG, wd.ST2.Max, l_size,
                        "L_ST2Trans", UDBClient.DefColType.COL_LONG, wd.ST2.Trans, l_size,
                        "L_WT3Unit", UDBClient.DefColType.COL_LONG, wd.WT3.Unit, l_size,
                        "L_WT3AddTime", UDBClient.DefColType.COL_LONG, wd.WT3.AddTime, l_size,
                        "L_WT3AddCondi", UDBClient.DefColType.COL_LONG, wd.WT3.AddCondi, l_size,
                        "L_WT3DelTime", UDBClient.DefColType.COL_LONG, wd.WT3.DelTime, l_size,
                        "L_WT3DelCondi", UDBClient.DefColType.COL_LONG, wd.WT3.DelCondi, l_size,
                        "L_WT3Min", UDBClient.DefColType.COL_LONG, wd.WT3.Min, l_size,
                        "L_WT3Max", UDBClient.DefColType.COL_LONG, wd.WT3.Max, l_size,
                        "L_WT3Rate", UDBClient.DefColType.COL_LONG, wd.WT3.Rate, l_size,
                        "L_ST3AddTime", UDBClient.DefColType.COL_LONG, wd.ST3.AddTime, l_size,
                        "L_ST3AddCondi", UDBClient.DefColType.COL_LONG, wd.ST3.AddCondi, l_size,
                        "L_ST3DelTime", UDBClient.DefColType.COL_LONG, wd.ST3.DelTime, l_size,
                        "L_ST3DelCondi", UDBClient.DefColType.COL_LONG, wd.ST3.DelCondi, l_size,
                        "L_ST3Min", UDBClient.DefColType.COL_LONG, wd.ST3.Min, l_size,
                        "L_ST3Max", UDBClient.DefColType.COL_LONG, wd.ST3.Max, l_size,
                        "L_ST3Trans", UDBClient.DefColType.COL_LONG, wd.ST3.Trans, l_size,
                        "L_WT4Unit", UDBClient.DefColType.COL_LONG, wd.WT4.Unit, l_size,
                        "L_WT4AddTime", UDBClient.DefColType.COL_LONG, wd.WT4.AddTime, l_size,
                        "L_WT4AddCondi", UDBClient.DefColType.COL_LONG, wd.WT4.AddCondi, l_size,
                        "L_WT4DelTime", UDBClient.DefColType.COL_LONG, wd.WT4.DelTime, l_size,
                        "L_WT4DelCondi", UDBClient.DefColType.COL_LONG, wd.WT4.DelCondi, l_size,
                        "L_WT4Min", UDBClient.DefColType.COL_LONG, wd.WT4.Min, l_size,
                        "L_WT4Max", UDBClient.DefColType.COL_LONG, wd.WT4.Max, l_size,
                        "L_WT4Rate", UDBClient.DefColType.COL_LONG, wd.WT4.Rate, l_size,
                        "L_ST4AddTime", UDBClient.DefColType.COL_LONG, wd.ST4.AddTime, l_size,
                        "L_ST4AddCondi", UDBClient.DefColType.COL_LONG, wd.ST4.AddCondi, l_size,
                        "L_ST4DelTime", UDBClient.DefColType.COL_LONG, wd.ST4.DelTime, l_size,
                        "L_ST4DelCondi", UDBClient.DefColType.COL_LONG, wd.ST4.DelCondi, l_size,
                        "L_ST4Min", UDBClient.DefColType.COL_LONG, wd.ST4.Min, l_size,
                        "L_ST4Max", UDBClient.DefColType.COL_LONG, wd.ST4.Max, l_size,
                        "L_ST4Trans", UDBClient.DefColType.COL_LONG, wd.ST4.Trans, l_size,
                        "L_WT5Unit", UDBClient.DefColType.COL_LONG, wd.WT5.Unit, l_size,
                        "L_WT5AddTime", UDBClient.DefColType.COL_LONG, wd.WT5.AddTime, l_size,
                        "L_WT5AddCondi", UDBClient.DefColType.COL_LONG, wd.WT5.AddCondi, l_size,
                        "L_WT5DelTime", UDBClient.DefColType.COL_LONG, wd.WT5.DelTime, l_size,
                        "L_WT5DelCondi", UDBClient.DefColType.COL_LONG, wd.WT5.DelCondi, l_size,
                        "L_WT5Min", UDBClient.DefColType.COL_LONG, wd.WT5.Min, l_size,
                        "L_WT5Max", UDBClient.DefColType.COL_LONG, wd.WT5.Max, l_size,
                        "L_WT5Rate", UDBClient.DefColType.COL_LONG, wd.WT5.Rate, l_size,
                        "L_ST5AddTime", UDBClient.DefColType.COL_LONG, wd.ST5.AddTime, l_size,
                        "L_ST5AddCondi", UDBClient.DefColType.COL_LONG, wd.ST5.AddCondi, l_size,
                        "L_ST5DelTime", UDBClient.DefColType.COL_LONG, wd.ST5.DelTime, l_size,
                        "L_ST5DelCondi", UDBClient.DefColType.COL_LONG, wd.ST5.DelCondi, l_size,
                        "L_ST5Min", UDBClient.DefColType.COL_LONG, wd.ST5.Min, l_size,
                        "L_ST5Max", UDBClient.DefColType.COL_LONG, wd.ST5.Max, l_size,
                        "L_ST5Trans", UDBClient.DefColType.COL_LONG, wd.ST5.Trans, l_size,
                        "L_WT6Unit", UDBClient.DefColType.COL_LONG, wd.WT6.Unit, l_size,
                        "L_WT6AddTime", UDBClient.DefColType.COL_LONG, wd.WT6.AddTime, l_size,
                        "L_WT6AddCondi", UDBClient.DefColType.COL_LONG, wd.WT6.AddCondi, l_size,
                        "L_WT6DelTime", UDBClient.DefColType.COL_LONG, wd.WT6.DelTime, l_size,
                        "L_WT6DelCondi", UDBClient.DefColType.COL_LONG, wd.WT6.DelCondi, l_size,
                        "L_WT6Min", UDBClient.DefColType.COL_LONG, wd.WT6.Min, l_size,
                        "L_WT6Max", UDBClient.DefColType.COL_LONG, wd.WT6.Max, l_size,
                        "L_WT6Rate", UDBClient.DefColType.COL_LONG, wd.WT6.Rate, l_size,
                        "L_ST6AddTime", UDBClient.DefColType.COL_LONG, wd.ST6.AddTime, l_size,
                        "L_ST6AddCondi", UDBClient.DefColType.COL_LONG, wd.ST6.AddCondi, l_size,
                        "L_ST6DelTime", UDBClient.DefColType.COL_LONG, wd.ST6.DelTime, l_size,
                        "L_ST6DelCondi", UDBClient.DefColType.COL_LONG, wd.ST6.DelCondi, l_size,
                        "L_ST6Min", UDBClient.DefColType.COL_LONG, wd.ST6.Min, l_size,
                        "L_ST6Max", UDBClient.DefColType.COL_LONG, wd.ST6.Max, l_size,
                        "L_ST6Trans", UDBClient.DefColType.COL_LONG, wd.ST6.Trans, l_size);

            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                CodeName cn = new CodeName();
                cn.Code = txtCode.Text;
                cn.Name = txtName.Text;
                cn.ExInfo = wd;
                SystemConfig.WorkTypeInfo.Update(cn);

                lsvData.Items[nItem].SubItems[1].Text = txtName.Text;

                DBFunction dbFunction = new DBFunction();
                dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TNA, LOG.DETAIL_SET_SCHEDULE, LOG.PROC_MODIFY, txtCode.Text);

                // View List 처리하고 ==> 서버로 변경내용 전파요청
                //((CViewWork*)theApp.pChildView[VIEW_WORK])->ModifyViewItemWithWorkCode(m_sCode);
                //((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB.CLASS_WORK, JOB_PROC_MODIFY, m_sCode);

                SocketFunction sockFunction = new SocketFunction();
                sockFunction.BroadcastClientModify(JOB.CLASS_WORK, JOB.PROC_MODIFY, txtCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_MODIFY));
            }
            else
            {
                log.Error("[U:tWorkType] Fail to Modify Work Type Data.!!!");
                return;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtCode.Text == Global.NONE_DEFINED)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_DEFAULTCODE));
                txtCode.Focus();
                return;
            }
           
            int nItem = GetItemIndex(txtCode.Text);
            if (nItem < 0) // Exist
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_CODE));
                txtCode.Focus();
                return;
            }

            if (MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_CONF_DELETE), "", MessageBoxButtons.OKCancel) == DialogResult.Cancel) return;

            // 사원 정보 중 해당 근태 코드 미지정으로 변경
            // 나중에 메모리DB 쓸때도 수정필요
            bool bResult = true;
            byte retVal = SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_OFF);
                                                
            List<int> usrList = new List<int>();
            byte[] d_id = new byte[4]; byte[] l_id = new byte[4];
            string wq = string.Format("where C_Work = '{0}'", txtCode.Text);

            retVal = SocketManager.UDBClient.dbFetchRead("tEmploye", 1, wq,
               "L_UID", UDBClient.DefColType.COL_LONG, d_id, d_id.Length, l_id
               );
            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                retVal = SocketManager.UDBClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    int nUid = BitConverter.ToInt32(d_id, 0);
                    //
                    usrList.Add(nUid);

                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    bResult = false;
                }
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                bResult = false;
            }
            SocketManager.UDBClient.dbFetchEnd();

            // 사원정보에서 근태코드 변경
            //SocketManager.UDBClient.dbExecuteQuery(string.Format("Update tEmploye Set C_Work = '{0}'  Where C_Work = '{1}'", Global.NONE_DEFINED, txtCode.Text));
            string defcode;
            defcode = Global.NONE_DEFINED;
            int codeLen = defcode.Length;
            string strQ;
            strQ = string.Format("where C_Work = '{0}'", txtCode.Text);
            retVal = SocketManager.UDBClient.dbRecordUpdate("tEmploye", 1, strQ,
                            "C_Work", UDBClient.DefColType.COL_CHAR, defcode, codeLen);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[U:tEmploye] Fail to Delete Work Type Code");
                bResult = false;
            }
            

            // Work Type 코드 삭제
            strQ = string.Format("where C_Code = '{0}'", txtCode.Text);
            retVal = SocketManager.UDBClient.dbRecordDelete("tWorkType", strQ);
            if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
            {
                log.Error("[D:tWorkType] Fail to Delete Work Type Code");
                bResult = false;
            }

            if (bResult)
            {
                SocketManager.UDBClient.dbExecuteTransact((byte)UDBClient.TransacMode.SQL_COMMIT);
                SocketManager.UDBClient.dbSetTransactMode((byte)UDBClient.TransacMode.SQL_AUTOCOMMIT_ON);

                lsvData.Items.RemoveAt(nItem);
                                
                SystemConfig.WorkTypeInfo.Remove(txtCode.Text);

                DBFunction dbFunction = new DBFunction();
                dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TNA, LOG.DETAIL_SET_SCHEDULE, LOG.PROC_DELETE, txtCode.Text);

                // View List 처리하고 ==> 서버로 변경내용 전파요청
                //((CViewWork*)theApp.pChildView[VIEW_WORK])->DeleteViewItemWithWorkCode(m_sCode);
                //((CMainFrame*)AfxGetMainWnd())->UpdateRegistCode(JOB.CLASS_WORK, JOB_PROC_DELETE, m_sCode);

                SocketFunction sockFunction = new SocketFunction();
                sockFunction.BroadcastClientModify(JOB.CLASS_WORK, JOB.PROC_DELETE, txtCode.Text, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());

                // 사용자 동기화                                                
                foreach (int uid in usrList)
                {
                    SystemConfig.EmployeeInfo.Update(uid, 5, Global.NONE_DEFINED);
                    sockFunction.BroadcastClientModify(JOB.CLASS_EMPLOYE, JOB.PROC_MODIFY, uid, new CHANGED_USERDATA_PROPERTY_1(), new CHANGED_USERDATA_PROPERTY_2());                    

                    if (onUpdate != null)
                        onUpdate(JOB.PROC_MODIFY, uid);

                    System.Threading.Thread.Sleep(50); 
                }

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

        private int GetItemIndex(string code)
        {
            for (int i = 0; i < lsvData.Items.Count; i++)
            {
                if (lsvData.Items[i].SubItems[0].Text == code)
                    return i;
            }
            return -1;
        }

        private bool CheckValidation()
        {
            if (txtCode.Text == Global.NONE_DEFINED)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MSG_DEFAULTCODE));
                txtCode.Focus();
                return false;
            }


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

        private bool GetWorkTypeValue(out WorkData wd)
        {
            wd = new WorkData();
            wd = WD.Clone(); // 복사값 만들기
            
            string str;
            
            // 공휴일 정보
            wd.HoliCode = cbbHolidayCode.Text.Remove(4);
            wd.HoliShift = cbbHolidayShift.Text.Remove(2);
            // 기준일자 관련
            wd.BasicDay = dtpBasicDay.Value.ToString("yyyyMMdd");
            wd.SpinCount = cbbSpinCount.SelectedIndex + 1;
            // 근무 Shift 얻기 (먼저 직접 입력 항목 체크함)
            wd.ShiftCode = "";
            string dayShiftCode;

            // 직접 입력부 체크
            int nItem;
            int nCount = lsvSchedule.Items.Count;
            for (nItem = 0; nItem < nCount; nItem++)
            {
                str = lsvSchedule.Items[nItem].SubItems[3].Text;
                if (!string.IsNullOrEmpty(str)) // 직접 입력 있음
                {
                    if (!Common.IsRightCode(str, 2)) // 근무코드 체크
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_SHIFT));
                        lsvSchedule.Focus();
                        lsvSchedule.Items[nItem].Selected = true;
                        return false;
                    }
                    // 직접입력 리스트에 적용
                    dayShiftCode = Common.GetCodeNameString(SystemConfig.WorkShiftInfo, str);
                    if (dayShiftCode == "")
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_SHIFT));
                        lsvSchedule.Focus();
                        lsvSchedule.Items[nItem].Selected = true;
                        return false;
                    }
                    lsvSchedule.Items[nItem].SubItems[2].Text = dayShiftCode;
                    lsvSchedule.Items[nItem].SubItems[3].Text = "";
                }
            }

            // 리스트의 근무 코드 생성
            for (nItem = 0; nItem < nCount; nItem++)
            {
                str = lsvSchedule.Items[nItem].SubItems[2].Text;
                if (str.Length < 2 || str.Remove(2) == "**")
                {
                    MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_SHIFT));
                    lsvSchedule.Focus();
                    lsvSchedule.Items[nItem].Selected = true;
                    return false;
                }
                wd.ShiftCode = wd.ShiftCode + str.Remove(2);
            }
            return true;
        }

        private void dtpBasicDay_ValueChanged(object sender, EventArgs e)
        {
            ChangeSetValue(); // 날짜가 변경되었기 때문에 기존 근무코드는 무시됨
        }

        private void cbbSpinCount_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 모두 삭제하고 갯수 만큼 셋팅
            lsvSchedule.Items.Clear();

            DateTime tDay = dtpBasicDay.Value;

            long shiftLen = WD.ShiftCode == null ? 0 : WD.ShiftCode.Length;
            string str;

            int nSpinCount = cbbSpinCount.SelectedIndex; // Convert.ToInt32(cbbSpinCount.Text.Split(' ')[0]);
            for (int i = 0; i < nSpinCount + 1; i++)
            {
                ListViewItem lvi = new ListViewItem(tDay.ToString("yyyy-MM-dd"));
                lvi.UseItemStyleForSubItems = false;
                WorkUtil wUtil = new WorkUtil();
                lvi.SubItems.Add(wUtil.GetDayofWeekString((int)tDay.DayOfWeek));

                // 기존 근무코드 있으면 넣어주고 없으면 미지정으로
                if ((i * 2) < shiftLen)
                {
                    string shiftCode = WD.ShiftCode.Substring(i * 2, 2);
                    str = Common.GetCodeNameString(SystemConfig.WorkShiftInfo.GetCodeName(shiftCode));
                    if (str == "") str = string.Format("{0} : {1}", Global.NONE_DEFINED2, MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE));
                }
                else
                {
                    str = string.Format("{0} : {1}", Global.NONE_DEFINED2, MultiLanguage.GetText(MultiLanUnique.TDC_NONE_DEFINE));
                }
                lvi.SubItems.Add(str);
                lvi.SubItems.Add("");
                lsvSchedule.Items.Add(lvi);

                tDay = tDay.AddDays(1); // 하루 증가
            }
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

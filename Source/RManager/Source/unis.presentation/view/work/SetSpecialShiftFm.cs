using Microsoft.Win32;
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
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view.work
{
    public partial class SetSpecialShiftFm : BasicStyle3Fm
    {
        DateTime m_dtStartDate;
        /// <summary>
        /// 날짜 시작 Column
        /// </summary>
        const int m_nColEdit = 6;

        Color m_crTxtNormal = Color.FromArgb(0, 0, 0);  // 평일 문자색
        Color m_crTxtHoliday = Color.FromArgb(255, 0, 0); // 휴일 문자색
        Color m_crBkDefault = Color.FromArgb(255, 255, 255); // 기본 Cell
        Color m_crBkSpecial = Color.FromArgb(0, 255, 0);  // 수정 Cell

        public SetSpecialShiftFm()
        {
            InitializeComponent();

            // 생성자에서 Size 변경 시 Form 속성중 AutScaleMode를 None으로 설정 해야한다. Font로 설정 시 Load 이벤트에서 Size 값이 변경 된다. by 이재우
            this.Size = new System.Drawing.Size((int)(Global.MainFormSize.Width * 0.9), (int)(Global.MainFormSize.Height * 0.9));
        }

        private void SetSpecialShiftFm_Load(object sender, EventArgs e)
        {
            foreach (CodeName cn in SystemConfig.BranchInfo.GetCodeNames())
            {
                cbbBranch.Items.Add(Common.GetCodeNameString(cn));
            }
            cbbBranch.SelectedIndex = 0;

            foreach (CodeName cn in SystemConfig.DepartmentInfo.GetCodeNames())
            {
                cbbDept.Items.Add(Common.GetCodeNameString(cn));
            }
            cbbDept.SelectedIndex = 0;

            int nPeriod = 14;
            try
            {
                RegistryKey regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\PeriodValue");
                if (regKey != null)
                {
                    nPeriod = Convert.ToInt32(regKey.GetValue("SetSpecialShiftDlg"));
                    regKey.Close();
                }
            }
            catch { }
            txtPeriod.Text = nPeriod.ToString();
            SetColumnProperty(nPeriod);
        }

        public override void InitControlText()
        {
            base.InitControlText();

            // Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDT_SET_SPECIAL_SHIFT);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_SETSPECIALSHIFT);

            // Text 변경
            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SAVE);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);
            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH);
            btnPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT);
            btnSaveFile.Text = MultiLanguage.GetText(MultiLanUnique.TDM_FILESAVE);
            btnReset.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RESET_COLUMN2);

            lblBranch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            lblDept.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
            lblStartDate.Text = MultiLanguage.GetText(MultiLanUnique.TDC_STARTDATE);
            lblPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SET_PERIOD);

            ctmPreview.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT_PREVIEW);
            ctmPageSetup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_PAPER);
            ctmPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT);

            col_id.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            col_name.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            col_unique.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            col_branch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            col_dept.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
            col_tna.Text = MultiLanguage.GetText(MultiLanUnique.TDS_CODE_TA);
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void SetColumnProperty(int nDays)
        {
            if (nDays < 0 || nDays > 31)
                nDays = 14;

            for (int i = lsvResult.Columns.Count - 1; i > 0; i--)
            {
                if (m_nColEdit <= i)
                    lsvResult.Columns.RemoveAt(i);
            }

            List<CodeName> cnList = SystemConfig.WorkShiftInfo.GetCodeNames();
            string[] stringArray = new string[cnList.Count];
            for (int i = 0; i < cnList.Count; i++)
            {
                stringArray[i] = Common.GetCodeNameString(cnList[i]);
            }

            //lsvResult.RemoveAllEditableCell();
            lsvResult.RemoveAllComboBoxCell();

            DateTime dt = dtpStart.Value;
            for (int i = 0; i < nDays; i++)
            {
                ColumnHeader col = new ColumnHeader();
                col.TextAlign = HorizontalAlignment.Center;
                DateTime cDate = dt.AddDays(i);
                col.Text = string.Format("{0:00} ({1})", cDate.Day, SystemConfig.yoil[(int)cDate.DayOfWeek]);
                lsvResult.Columns.Add(col);

                //lsvResult.AddEditableCell(-1, lsvResult.Columns.Count - 1);
                lsvResult.AddComboBoxCell(-1, lsvResult.Columns.Count - 1, stringArray, controls.ListViewEx.SubItemType.ComboBox_InputOnlyCode);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPeriod.Text) || Convert.ToInt32(txtPeriod.Text) > 31)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERR_PERIOD));
                txtPeriod.Focus();
                return;
            }

            // 이전 자료 모두 삭제
            lsvResult.Items.Clear();

            // 헤드부분 변경(날짜관련 정보)
            int nDays = Convert.ToInt32(txtPeriod.Text);
            if (nDays < 0 || nDays > 31)
            {
                nDays = 14;
                txtPeriod.Text = nDays.ToString();
            }
            SetColumnProperty(nDays);            
            m_dtStartDate = dtpStart.Value;

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            lsvResult.BeginUpdate();

            // 사용자 리스트 작성
            string str;
            List<User> usrList = SystemConfig.UserInfo.GetUsers(0, 1);
            int nListCount = usrList.Count;
            for (int nItem = 0; nItem < nListCount; nItem++)
            {
                Employee emp = SystemConfig.EmployeeInfo.GetEmployee(usrList[nItem].ID);
                if (Common.GetCode(cbbBranch.Text) != Global.NONE_DEFINED)
                {
                    if (Common.GetCode(cbbBranch.Text) != emp.Office) continue;
                }
                if (Common.GetCode(cbbDept.Text) != Global.NONE_DEFINED)
                {
                    if (Common.GetCode(cbbDept.Text) != emp.Post) continue;
                }

                // 하나씩 읽어서 집어넣자
                ListViewItem lvi = new ListViewItem(usrList[nItem].ID.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0'));
                lvi.UseItemStyleForSubItems = false;
                lvi.Name = usrList[nItem].ID.ToString();
                lvi.SubItems.Add(usrList[nItem].Name);
                lvi.SubItems.Add(usrList[nItem].Unique);
                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.BranchInfo, emp.Office));
                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo, emp.Post));
                lvi.SubItems.Add(Common.GetCodeNameString(SystemConfig.WorkTypeInfo, emp.Work));
                lsvResult.Items.Add(lvi);

                // 근태 규정 근무 코드 표시(수정플레그 Clear)
                int nCol, nRow;
                CodeName pCN = SystemConfig.WorkTypeInfo.GetCodeName(emp.Work);
                if (pCN != null && pCN.Code != Global.NONE_DEFINED)
                {
                    WorkData pwd = (WorkData)pCN.ExInfo;

                    DateTime dtBasicDay = new DateTime(Convert.ToInt32(pwd.BasicDay.Substring(0, 4)),
                        Convert.ToInt32(pwd.BasicDay.Substring(4, 2)),
                        Convert.ToInt32(pwd.BasicDay.Substring(6, 2)),
                        dtpStart.Value.Hour, dtpStart.Value.Minute, dtpStart.Value.Second);

                    TimeSpan tSpan = dtpStart.Value - dtBasicDay;
                    int step = tSpan.Days;
                    step = step % pwd.SpinCount;
                    if (step < 0) step += pwd.SpinCount;
                    // 주어진 기간동안 Looping
                    int nLoopPeriod = Convert.ToInt32(txtPeriod.Text);

                    // 휴일 근무 확인
                    CodeNames holidays = null;
                    DateTime nowDay = new DateTime(dtpStart.Value.Year, dtpStart.Value.Month, dtpStart.Value.Day);
                    if (!string.IsNullOrEmpty(pwd.HoliCode))
                    {
                        DBFunction dbFun = new DBFunction();
                        holidays = dbFun.GetiHoliday(pwd.HoliCode);
                    }

                    for (int idx = 0; idx < nLoopPeriod; idx++)
                    {
                        nCol = m_nColEdit + idx;
                        str = string.Format("{0:00}", pwd.ShiftCode.Substring(2 * step, 2));

                        // 휴일 근무 코드로 변경
                        bool isHoliday = false;
                        if (holidays.Count > 0)
                        {
                            nowDay = idx == 0 ? nowDay : nowDay.AddDays(1);
                            CodeName cn = holidays.GetCodeName(nowDay.ToString("MMdd"));
                            if (cn != null && cn.Code != Global.NONE_DEFINED)
                            {
                                str = pwd.HoliShift;
                                isHoliday = true;
                            }
                        }

                        lvi.SubItems.Add(str);

                        //memcpy(&nCellData, str.GetBuffer(0), 2);
                        //m_Grid.SetItemData(nRow, nCol, nCellData);

                        lvi.SubItems[nCol].Name = str;
                        str = lsvResult.Columns[nCol].Text;
                        if (str.Substring(4, MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK0).Length) == MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK0) || isHoliday)
                            lvi.SubItems[nCol].ForeColor = m_crTxtHoliday;
                        else
                            lvi.SubItems[nCol].ForeColor = m_crTxtNormal;

                        step++; if (step >= pwd.SpinCount) step = 0;
                    }

                }
                else // 모두 미지정으로 처리
                {
                    int nLoopPeriod = Convert.ToInt32(txtPeriod.Text);
                    for (int idx = 0; idx < nLoopPeriod; idx++)
                    {
                        nCol = m_nColEdit + idx;
                        str = Global.NONE_DEFINED2;
                        lvi.SubItems.Add(str);
                        //memcpy(&nCellData, str.GetBuffer(0), 2);
                        lvi.SubItems[nCol].Name = str;
                        str = lsvResult.Columns[nCol].Text;
                        if (str.Substring(4, MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK0).Length) == MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK0))
                            lvi.SubItems[nCol].ForeColor = m_crTxtHoliday;
                        else
                            lvi.SubItems[nCol].ForeColor = m_crTxtNormal;
                    }
                }

                WaitDialog.Message(Global.strProcessing, nItem, nListCount);
            }

            WaitDialog.Message( "Display special shift");

            // 특별 근무 읽어서 표시
            DisplaySpecialShift(nDays);

            lsvResult.EndUpdate();

            WaitDialog.Close();

        }

        private void DisplaySpecialShift(int nDays)
        {
            // 리스트에 있는 한사람씩 읽어서 처리함 ==> 사업장별 소량 사용자 처리필요
            int nRow, nCol;

            int nItemCount = lsvResult.Items.Count;

            for (nRow = 0; nRow < nItemCount; nRow++)
            {
                DateTime tDate1;
                DateTime tDate2;
                tDate1 = m_dtStartDate;
                string strPeriod1 = tDate1.ToString("yyyyMMdd");
                tDate2 = tDate1.AddDays(nDays);
                string strPeriod2 = tDate2.ToString("yyyyMMdd");

                long uid = Convert.ToInt32(lsvResult.Items[nRow].SubItems[0].Text);

                byte[] d_date = new byte[15]; byte[] l_date = new byte[4];
                byte[] d_code = new byte[SIZE.CODE4 + 1]; byte[] l_code = new byte[4];
                string strQ = string.Format("where C_WorkDate >= '{0}' and C_WorkDate <= '{1}' and L_UID = {2}", strPeriod1, strPeriod2, uid);
                byte retVal = SocketManager.UDBClient.dbFetchRead("wSpecialShift", 2, strQ,
                    "C_WorkDate", UDBClient.DefColType.COL_CHAR, d_date, d_date.Length, l_date,
                    "C_ShiftCode", UDBClient.DefColType.COL_CHAR, d_code, d_code.Length, l_code);
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        nCol = Common.GetDiffDays(strPeriod1, Common.GetString(d_date)) + m_nColEdit;
                        if (nCol >= lsvResult.Items[nRow].SubItems.Count) continue;
                        lsvResult.Items[nRow].SubItems[nCol].Text = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                        lsvResult.Items[nRow].SubItems[nCol].Name = Common.GetString(d_code, 0, BitConverter.ToInt32(l_code, 0));
                        lsvResult.Items[nRow].SubItems[nCol].BackColor = m_crBkSpecial;
                    }
                }
                SocketManager.UDBClient.dbFetchEnd();
            }

        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (lsvResult.Items.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SEARCH_RESULT));
                return;
            }

            //string str;
            //char	sDefCode[5] = {0,};
            string strCode;
            int nRow, nCol;
            int nCntRow = lsvResult.Items.Count;
            int nCntCol = lsvResult.Columns.Count;

            // 수정된 코드 이상 체크
            for (nRow = 0; nRow < nCntRow; nRow++)
            {
                if (lsvResult.Items[nRow].Tag == null || (int)lsvResult.Items[nRow].Tag == 0) continue; // 수정된것 없음
                for (nCol = m_nColEdit; nCol < nCntCol; nCol++)
                {
                    if (lsvResult.Items[nRow].SubItems[nCol].Tag == null || (int)lsvResult.Items[nRow].SubItems[nCol].Tag == 0) continue; // 수정된것 없음

                    strCode = lsvResult.Items[nRow].SubItems[nCol].Text;
                    if (strCode == Global.NONE_DEFINED2)
                    {
                        lsvResult.Items[nRow].Focused = true;
                        MessageBoxEx.Show(string.Format("{0} [Row:{1}, Col:{2}]", MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_SHIFT), nRow + 1, nCol + 1));
                        return;
                    }

                    CodeName pCN = SystemConfig.WorkShiftInfo.GetCodeName(strCode);
                    if (pCN == null)
                    {
                        lsvResult.Items[nRow].Focused = true;
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_INPUT_SHIFT));
                        return;
                    }
                }
            }
            // 특별 근무로 수정된것 저장(수정사용자 자료 일단 삭제 후 변경자료 저장)
            string strPeriod1, strPeriod2;
            DateTime tDate;

            tDate = m_dtStartDate;
            strPeriod1 = tDate.ToString("yyyyMMdd");
            tDate = tDate.AddDays(Convert.ToInt32(txtPeriod.Text) - 1);// 31);
            strPeriod2 = tDate.ToString("yyyyMMdd");
            byte retVal;
            string strQ;
            int nUid;
            string strDate;
            for (nRow = 0; nRow < nCntRow; nRow++)
            {
                if (lsvResult.Items[nRow].Tag == null || (int)lsvResult.Items[nRow].Tag == 0) continue; // 수정된것 없음 패스

                nUid = Convert.ToInt32(lsvResult.Items[nRow].SubItems[0].Text);
                // 이전 자료 삭제
                //strQ = string.Format("where L_UID = {0} and C_WorkDate >= '{1}' and C_WorkDate <= '{2}'", nUid, strPeriod1, strPeriod2);
                //retVal = SocketManager.UDBClient.dbRecordDelete("wSpecialShift", strQ);
                //if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                //{
                //    MessageBoxEx.Show("[D:wSpecialShift] Fail to Set Special Shift Code");
                //    break;
                //}

                //  변경된것 삽입
                for (nCol = m_nColEdit; nCol < nCntCol; nCol++)
                {
                    if (lsvResult.Items[nRow].SubItems[nCol].Tag == null || (int)lsvResult.Items[nRow].SubItems[nCol].Tag == 0) continue; // 수정된것 없음

                    strCode = lsvResult.Items[nRow].SubItems[nCol].Text;
                    string strCellData = lsvResult.Items[nRow].SubItems[nCol].Name;
                    //memcpy(sDefCode, &nCellData, 4);
                    if (strCode == strCellData) continue; // 기본 근태 규정 근무는 통과

                    int nSpan = nCol - m_nColEdit;
                    tDate = m_dtStartDate.AddDays(nSpan);
                    strDate = tDate.ToString("yyyyMMdd");

                    // 이전 자료 삭제
                    strQ = string.Format("where L_UID = {0} and C_WorkDate = '{1}'", nUid, strDate);
                    retVal = SocketManager.UDBClient.dbRecordDelete("wSpecialShift", strQ);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MessageBoxEx.Show("[D:wSpecialShift] Fail to Set Special Shift Code");
                        break;
                    }

                    // DB 에 삽입
                    retVal = SocketManager.UDBClient.dbRecordWrite("wSpecialShift", 3,
                        "L_UID", UDBClient.DefColType.COL_LONG, nUid, 4,
                        "C_WorkDate", UDBClient.DefColType.COL_CHAR, strDate, Common.GetLength(strDate),
                        "C_ShiftCode", UDBClient.DefColType.COL_CHAR, strCode, Common.GetLength(strCode));
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MessageBoxEx.Show("[W:wSpecialShift] Fail to Set Special Shift Code");
                        break;
                    }
                }
            }

            if (nRow >= nCntRow) // 모두 처리
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS));

                DBFunction dbFunction = new DBFunction();
                dbFunction.DBSaveAuditServerLog(SystemConfig.LogonInfo.uid, LOG.SECTION_TNA, LOG.DETAIL_SET_SPECIAL_SHIFT, LOG.PROC_MODIFY, "");

            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            ctmPrint.Show(btnPrint, new Point());
        }

        private void mnuPreview_Click(object sender, EventArgs e)
        {
            lsvResult.Preview(MultiLanguage.GetText(MultiLanUnique.TDS_SET_SPECIAL_SHIFT));
        }

        private void mnuPageSetup_Click(object sender, EventArgs e)
        {
            lsvResult.PageSetup();
        }

        private void mnuPrint_Click(object sender, EventArgs e)
        {
            lsvResult.Print(MultiLanguage.GetText(MultiLanUnique.TDS_SET_SPECIAL_SHIFT));
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            if (lsvResult.Items.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SEARCH_RESULT));
                return;
            }
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV Files (*.csv) |*.csv";
            sfd.FileName = string.Format("SpecialShift_{0}.csv", DateTime.Now.ToString("yyyyMMdd"));
            if (sfd.ShowDialog(this) == DialogResult.Cancel) return;

            if (sfd.FileName.EndsWith("csv") == false)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_FORMAT));
                return;
            }

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            lsvResult.SaveTextFile(sfd.FileName, 1);
            WaitDialog.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SetSpecialShiftFm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                RegistryKey regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\PeriodValue");
                if (regKey != null)
                {
                    regKey.SetValue("SetSpecialShiftDlg", txtPeriod.Text);
                    regKey.Close();
                }
            }
            catch { }
        }




    }
}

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
using Microsoft.Win32;
using unis.socket.client;
using unis.socket;
using unis.common.work;

namespace unis.presentation.view.work
{
    public partial class SearchWeekResultFm : BasicStyle3Fm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        /// <summary>
        /// Column Count
        /// </summary>
        int m_cntContent = 0;

        string[] strDayOfWeek = new string[7];
        string[] strDOW = new string[7];

        ColumnHeader[] colDOW = new ColumnHeader[7];

        stDefContent[] m_stDefContent = new stDefContent[50];
        stDefContent[] m_stUseContent = new stDefContent[50];

        /// <summary>
        /// 페이지 구분 Content Index(useContent 기준), 단 100은 구분없음
        /// </summary>
        byte nPageContent;
        /// <summary>
        /// 동일내용 Merge (0:안함, 1:함)
        /// </summary>
        byte fSameMerge;

        /// <summary>
        /// 달력 클릭 시 해당 날짜로 지정하기 위해 사용
        /// </summary>
        public DateTime m_setDateTime;

        public SearchWeekResultFm()
        {
            strDayOfWeek[0] = MultiLanguage.GetText(MultiLanUnique.TDC_ST_SUN);
            strDayOfWeek[1] = MultiLanguage.GetText(MultiLanUnique.TDC_ST_MON);
            strDayOfWeek[2] = MultiLanguage.GetText(MultiLanUnique.TDC_ST_TUE);
            strDayOfWeek[3] = MultiLanguage.GetText(MultiLanUnique.TDC_ST_WED);
            strDayOfWeek[4] = MultiLanguage.GetText(MultiLanUnique.TDC_ST_THU);
            strDayOfWeek[5] = MultiLanguage.GetText(MultiLanUnique.TDC_ST_FRI);
            strDayOfWeek[6] = MultiLanguage.GetText(MultiLanUnique.TDC_ST_SAT);

            strDOW[0] = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK0);
            strDOW[1] = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK1);
            strDOW[2] = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK2);
            strDOW[3] = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK3);
            strDOW[4] = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK4);
            strDOW[5] = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK5);
            strDOW[6] = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK6);

            InitializeComponent();

            this.Size = new System.Drawing.Size((int)(Global.MainFormSize.Width * 0.9), (int)(Global.MainFormSize.Height * 0.9));

            LoadUseOutputConfig();
            // 리스트 항목 지정
            RefreshListLayout();
            RefreshData();
            //if (!LoadGridColumnWidth("COutputWeekResultDlg"))
            //{
            //    btnReset.PerformClick();
            //}
        }

        public override void InitControlText()
        {
            base.InitControlText();

            //Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDC_OUTPUT_WEEK_RESULT);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_OUTPUT_WEEK_RESULT); // "주간단위로 근무시간을 출력하고 집계를 계산합니다.";

            //Text 변경
            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH);
            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDM_FILESAVE);
            btnPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT);
            btnSet.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETTINGS);
            btnReset.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RESET_COLUMN2);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);
            lblBranch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            lblDept.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
            rdbType0.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SEARCH_TYPE0);
            rdbType1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SHOW_ALARM_LIST);

            ctmPreview.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT_PREVIEW);
            ctmPageSetup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_PAPER);
            ctmPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT);

            grbPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SEARCH_PERIOD);
            dtpStart.CustomFormat = MultiLanguage.GetText(MultiLanUnique.TDF_SET_DTYYMMDD1);

            dtpStart.Value = DateTime.Now;
        }

        public override void InitFont()
        {
            base.InitFont();

            btnSearch.Font = Font;
            btnPrint.Font = Font;
            btnSet.Font = Font;
            btnSave.Font = Font;
            btnClose.Font = Font;

            ctmPrint.Font = Font;

        }

        private void LoadUseOutputConfig()
        {
            try
            {
                string str = "";
                RegistryKey regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\Column Width");
                if (regKey != null)
                {
                    str = Convert.ToString(regKey.GetValue("COutputWeekResultDlg"));
                    regKey.Close();
                }
                if (str.Length == (6 * m_cntContent))
                {
                    for (int idx = 0; idx < m_cntContent; idx++)
                    {
                        if (m_stUseContent[idx] == null)
                            m_stUseContent[idx] = new stDefContent();
                        m_stUseContent[idx].nDefIndex = (byte)Convert.ToInt32(str.Substring(6 * idx, 2));
                        m_stUseContent[idx].fOutput = (byte)Convert.ToInt32(str.Substring(6 * idx + 2, 1));
                        m_stUseContent[idx].nColSize = (byte)Convert.ToInt32(str.Substring(6 * idx + 3, 3));
                    }
                    //기타옵션 읽기
                    regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\PageContent");
                    str = Convert.ToString(regKey.GetValue("COutputWeekResultDlg"));
                    if (str.Equals("") == true)
                    {
                        str = "100";
                    }
                    nPageContent = (byte)Int32.Parse(str);
                    regKey.Close();

                    regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\SameMerge Option");
                    str = Convert.ToString(regKey.GetValue("COutputWeekResultDlg"));
                    if (str.Equals("") == true)
                    {
                        str = "0";
                    }
                    fSameMerge = (byte)Int32.Parse(str);
                    regKey.Close();
                }
                else   //기본옵션으로 처리            
                {
                    for (int idx = 0; idx < m_cntContent; idx++)
                    {
                        if (m_stUseContent[idx] == null)
                            m_stUseContent[idx] = new stDefContent();
                        m_stUseContent[idx].nDefIndex = m_stDefContent[idx].nDefIndex;
                        m_stUseContent[idx].fOutput = m_stDefContent[idx].fOutput;
                        m_stUseContent[idx].nColSize = m_stDefContent[idx].nColSize;
                    }
                    nPageContent = 100; //페이지 구분 index(100: 구분없음)
                    fSameMerge = 0; //Merge 사용 안함.
                }
            }
            catch
            {
                for (int idx = 0; idx < m_cntContent; idx++)
                {
                    if (m_stUseContent[idx] == null)
                        m_stUseContent[idx] = new stDefContent();
                    m_stUseContent[idx].nDefIndex = m_stDefContent[idx].nDefIndex;
                    m_stUseContent[idx].fOutput = m_stDefContent[idx].fOutput;
                    m_stUseContent[idx].nColSize = m_stDefContent[idx].nColSize;
                }
                nPageContent = 100; //페이지 구분 index(100: 구분없음)
                fSameMerge = 0; //Merge 사용 안함.
            }
        }

        private void RefreshListLayout()
        {
            lsvResult.Items.Clear();
            lsvResult.Columns.Clear();

            // 강제로 지정함.
            ColumnHeader column;

            column = new ColumnHeader();
            column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            column.TextAlign = HorizontalAlignment.Center;
            column.Width = 80;
            lsvResult.Columns.Add(column);
            column = new ColumnHeader();
            column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            column.TextAlign = HorizontalAlignment.Center;
            column.Width = 100;
            lsvResult.Columns.Add(column);
            column = new ColumnHeader();
            column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            column.TextAlign = HorizontalAlignment.Center;
            column.Width = 100;
            lsvResult.Columns.Add(column);
            column = new ColumnHeader();
            column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            column.TextAlign = HorizontalAlignment.Center;
            column.Width = 100;
            lsvResult.Columns.Add(column);
            column = new ColumnHeader();
            column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
            column.TextAlign = HorizontalAlignment.Center;
            column.Width = 80;
            lsvResult.Columns.Add(column);
            column = new ColumnHeader();
            column.Text = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE);
            column.TextAlign = HorizontalAlignment.Center;
            column.Width = 80;
            lsvResult.Columns.Add(column);

            // 기준요일부터 1주일간 자료출력함.
            int idx = SystemConfig.ServerConfig.TNA.nStartWeekDay;
            for (int i = 0; i < 7; i++)
            {
                colDOW[i] = new ColumnHeader();
                colDOW[i].Text = strDayOfWeek[idx];
                colDOW[i].TextAlign = HorizontalAlignment.Center;
                colDOW[i].Width = 90;
                lsvResult.Columns.Add(colDOW[i]);
                idx++; idx %= 7;
            }
            column = new ColumnHeader();
            column.Text = MultiLanguage.GetText(MultiLanUnique.TDC_TOTAL_SUMMARY);
            column.TextAlign = HorizontalAlignment.Center;
            column.Width = 80;
            lsvResult.Columns.Add(column);
            column = new ColumnHeader();
            column.Text = MultiLanguage.GetText(MultiLanUnique.TDC_EXTRA_SUMMARY);
            column.TextAlign = HorizontalAlignment.Center;
            column.Width = 80;
            lsvResult.Columns.Add(column);
        }

        private void RefreshData()
        {
            string str = "";
            // 권한에 따른 소속정보 리스트 작업
            if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서 관리자 ==> 사업장 정보변경 안됨
            {
                str = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL2));
                cbbBranch.Items.Add(str);
                cbbBranch.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice)));
                cbbBranch.SelectedIndex = 0;
                cbbBranch.Enabled = false;

                //cbbDept.Items.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(Global.NONE_DEFINED)));
                str = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL2));
                cbbDept.Items.Add(str);
                cbbDept.Items.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(SystemConfig.LogonInfo.cPost)));

                cbbDept.SelectedIndex = 1;
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 1) // 사업장 관리자
            {
                // 자기사업장 & 미지정만 표시
                foreach (CodeName cn in SystemConfig.BranchInfo.GetCodeNames())
                {
                    cbbBranch.Items.Add(Common.GetCodeNameString(cn));
                }
                cbbBranch.SelectedIndex = 1;

                foreach (CodeName cn in SystemConfig.DepartmentInfo.GetCodeNames())
                {
                    cbbDept.Items.Add(Common.GetCodeNameString(cn));
                }
                cbbDept.SelectedIndex = 0;

            }
            else // 전체 관리자
            {
                //str = string.Format("0000 : {0}", MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL2));
                //cbbBranch.Items.Add(str);
                CodeName[] cnArr = SystemConfig.BranchInfo.GetCodeNames().ToArray();
                for (int i = 0; i < cnArr.Length; i++)
                {
                    cbbBranch.Items.Add(Common.GetCodeNameString(cnArr[i]));
                }
                cbbBranch.SelectedText = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice));

                cbbBranch.SelectedIndex = 0;

                //str = string.Format("0000 : {0}", MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL2));
                //cbbDept.Items.Add(str);
                cnArr = SystemConfig.DepartmentInfo.GetCodeNames().ToArray();
                for (int j = 0; j < cnArr.Length; j++)
                {
                    cbbDept.Items.Add(Common.GetCodeNameString(cnArr[j]));
                }
                cbbDept.SelectedText = Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(SystemConfig.LogonInfo.cPost));

                cbbDept.SelectedIndex = 0;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (dtpStart.Focused) { this.TopLevelControl.Focus(); dtpStart.Focus(); }

            WorkUtil wUtil = new WorkUtil();
            string strPeriod1 = dtpStart.Value.ToString("yyyyMMdd");
            // 해당 날짜가 속한 주단위에서 최초 시작일 산정
            int ndayofweek = Common.GetDayOfWeek(strPeriod1);
            if (ndayofweek < SystemConfig.ServerConfig.TNA.nStartWeekDay)
                strPeriod1 = Common.GetDiffDate(strPeriod1, SystemConfig.ServerConfig.TNA.nStartWeekDay - ndayofweek - 7);
            else
                strPeriod1 = Common.GetDiffDate(strPeriod1, SystemConfig.ServerConfig.TNA.nStartWeekDay - ndayofweek);
            string strPeriod2 = Common.GetDiffDate(strPeriod1, 6);

            // 이전 자료 모두 삭제
            lsvResult.Items.Clear();
            lblStatus.Text = "";

            string str;
            string strDate;
            // 요일에 날짜 기입(월/일) 컬럼 새로 생성
            int idx = SystemConfig.ServerConfig.TNA.nStartWeekDay;
            for (int i = 0; i < 7; i++)
            {
                strDate = Common.GetDiffDate(strPeriod1, i);
                str = string.Format("{0}({1:d2}/{2:d2})", strDOW[idx], strDate.Substring(4, 2), strDate.Substring(6, 2));
                colDOW[i].Text = str;
                idx++; idx %= 7;
            }

            // 조회 Query 문 작성            
            string strQ = string.Format(" where C_WorkDate >= '{0}' and C_WorkDate <= '{1}'", strPeriod1, strPeriod2);

            //  사업장 선택에 따른 출력범위 지정(미지정시는 로그온 권한에 맞춰 출력)
            if (cbbBranch.Text.Remove(4) == Global.NONE_DEFINED)
            {
                if (SystemConfig.LogonInfo.auth.mgrScope == 1) // 사업장관리자
                {
                    strQ += string.Format(" and C_OfficeCode = '{0}'", SystemConfig.LogonInfo.cOffice);
                }
            }
            else
            {
                strQ += string.Format(" and C_OfficeCode = '{0}'", Common.GetCode(cbbBranch.Text));
            }

            //  부서 선택에 따른 출력범위 지정(미지정시는 로그온 권한에 맞춰 출력)
            if (cbbDept.Text.Remove(4) == Global.NONE_DEFINED)
            {
                if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서관리자
                {
                    strQ += string.Format(" and C_PostCode = '{0}'", SystemConfig.LogonInfo.cPost);
                }
            }
            else
            {
                strQ += string.Format(" and C_PostCode = '{0}'", Common.GetCode(cbbDept.Text));
            }

            int nTotalCount = 0;
            byte retVal = SocketManager.UDBClient.dbGetRecordCount("wWorkResult", strQ, ref nTotalCount);

            // 출력 순서 정의
            strQ += " order by L_UID, C_WorkDate";

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            // int nCol, nRow;
            //stWorkResult wr;
            byte[] len = new byte[4];
            int longLen = 4;
            //bool bResult = true;

            byte[] d_uid = new byte[4];
            byte[] d_name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            byte[] d_unique = new byte[SIZE.UNIQUEID + 1]; byte[] l_unique = new byte[4];
            byte[] d_dInclude = new byte[SIZE.DATEONLY + 1]; byte[] l_dInclude = new byte[4]; // 입사일
            byte[] d_dRetired = new byte[SIZE.DATEONLY + 1]; byte[] l_dRetired = new byte[4]; // 퇴사일
            byte[] d_cOffice = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_cOffice = new byte[4];
            byte[] d_nOffice = new byte[SIZE.NAME + 1]; byte[] l_nOffice = new byte[4];
            byte[] d_cPost = new byte[SIZE.POST_CODE + 1]; byte[] l_cPost = new byte[4];
            byte[] d_nPost = new byte[SIZE.NAME + 1]; byte[] l_nPost = new byte[4];
            byte[] d_cStaff = new byte[SIZE.STAFF_CODE + 1]; byte[] l_cStaff = new byte[4];
            byte[] d_nStaff = new byte[SIZE.NAME + 1]; byte[] l_nStaff = new byte[4];
            byte[] d_workDate = new byte[SIZE.DATEONLY + 1]; byte[] l_workDate = new byte[4];
            byte[] d_cShift = new byte[SIZE.CODE2 + 1]; byte[] l_cShift = new byte[4];
            byte[] d_nShift = new byte[SIZE.NAME + 1]; byte[] l_nShift = new byte[4];
            byte[] d_complete = new byte[4]; // 근태처리 완성여부(0:완성, 1:미완성)
            byte[] d_workState = new byte[4];	// 근태 결과 상태(0:무시, 1:출근, 2:결근)
            byte[] d_multiRange = new byte[4]; // 다중 출퇴근 구간 적용(0:단일 출퇴근 적용, 1:다중 출퇴근 적용)
            byte[] d_intime = new byte[4], d_outtime = new byte[4]; // 둘다 -1: 결근, 하나만 -1:미완성, 둘다 -1 아니면 정상 처리(단 동일한 값은 미완성으로 봄)
            byte[] d_latetime = new byte[4], d_lacktime = new byte[4];
            byte[] d_wt1in = new byte[4], d_wt1out = new byte[4], d_wt1late = new byte[4], d_wt1lack = new byte[4], d_wt1time = new byte[4];
            byte[] d_wt2in = new byte[4], d_wt2out = new byte[4], d_wt2late = new byte[4], d_wt2lack = new byte[4], d_wt2time = new byte[4];
            byte[] d_wt3in = new byte[4], d_wt3out = new byte[4], d_wt3late = new byte[4], d_wt3lack = new byte[4], d_wt3time = new byte[4];
            byte[] d_wt4in = new byte[4], d_wt4out = new byte[4], d_wt4late = new byte[4], d_wt4lack = new byte[4], d_wt4time = new byte[4];
            byte[] d_wt5in = new byte[4], d_wt5out = new byte[4], d_wt5late = new byte[4], d_wt5lack = new byte[4], d_wt5time = new byte[4];
            byte[] d_wt6in = new byte[4], d_wt6out = new byte[4], d_wt6late = new byte[4], d_wt6lack = new byte[4], d_wt6time = new byte[4];
            byte[] d_paymoney = new byte[8];
            byte[] d_fmodify = new byte[4];
            byte[] d_remark = new byte[251]; byte[] l_remark = new byte[4];

            ListViewItem lvi = null;
            int nSummaryTotalTime = 0; // 전체근무 합계
            int nSummaryExtraTime = 0; // 초과근무 합계

            int[] nTotalTime = new int[7];
            int[] nExtraTime = new int[7];
            
            for (int i = 0; i < 7; i++) nTotalTime[i] = nExtraTime[i] = 0;
            int prevUID = 0;

            int nIdx = 0;
            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead("wWorkResult", 26, strQ,
                           "L_UID", UDBClient.DefColType.COL_LONG, d_uid, longLen, len,
                           "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                           "C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
                           "C_OfficeCode", UDBClient.DefColType.COL_VCHAR, d_cOffice, d_cOffice.Length, l_cOffice,
                           "C_OfficeName", UDBClient.DefColType.COL_VCHAR, d_nOffice, d_nOffice.Length, l_nOffice,
                           "C_PostCode", UDBClient.DefColType.COL_VCHAR, d_cPost, d_cPost.Length, l_cPost,
                           "C_PostName", UDBClient.DefColType.COL_VCHAR, d_nPost, d_nPost.Length, l_nPost,
                           "C_StaffCode", UDBClient.DefColType.COL_VCHAR, d_cStaff, d_cStaff.Length, l_cStaff,
                           "C_StaffName", UDBClient.DefColType.COL_VCHAR, d_nStaff, d_nStaff.Length, l_nStaff,
                           "C_WorkDate", UDBClient.DefColType.COL_CHAR, d_workDate, d_workDate.Length, l_workDate,
                           "C_ShiftCode", UDBClient.DefColType.COL_CHAR, d_cShift, d_cShift.Length, l_cShift,
                           "C_ShiftName", UDBClient.DefColType.COL_VCHAR, d_nShift, d_nShift.Length, l_nShift,
                           "L_WorkState", UDBClient.DefColType.COL_LONG, d_workState, longLen, len,
                           "L_Complete", UDBClient.DefColType.COL_LONG, d_complete, longLen, len,
                           "L_InTime", UDBClient.DefColType.COL_LONG, d_intime, longLen, len,
                           "L_OutTime", UDBClient.DefColType.COL_LONG, d_outtime, longLen, len,
                           "L_LateTime", UDBClient.DefColType.COL_LONG, d_latetime, longLen, len,
                           "L_LackTime", UDBClient.DefColType.COL_LONG, d_lacktime, longLen, len,
                           "L_WT1Time", UDBClient.DefColType.COL_LONG, d_wt1time, longLen, len,
                           "L_WT2Time", UDBClient.DefColType.COL_LONG, d_wt2time, longLen, len,
                           "L_WT3Time", UDBClient.DefColType.COL_LONG, d_wt3time, longLen, len,
                           "L_WT4Time", UDBClient.DefColType.COL_LONG, d_wt4time, longLen, len,
                           "L_WT5Time", UDBClient.DefColType.COL_LONG, d_wt5time, longLen, len,
                           "L_WT6Time", UDBClient.DefColType.COL_LONG, d_wt6time, longLen, len,
                           "L_Modify", UDBClient.DefColType.COL_LONG, d_fmodify, longLen, len,
                           "C_Remark", UDBClient.DefColType.COL_VCHAR, d_remark, d_remark.Length, l_remark);
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        WorkResult wr = new WorkResult();
                        wr.uid = BitConverter.ToInt32(d_uid, 0);
                        wr.name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                        wr.unique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                        wr.dInclude = Common.GetString(d_dInclude, 0, BitConverter.ToInt32(l_dInclude, 0));
                        wr.dRetired = Common.GetString(d_dRetired, 0, BitConverter.ToInt32(l_dRetired, 0));
                        wr.cOffice = Common.GetString(d_cOffice, 0, BitConverter.ToInt32(l_cOffice, 0));
                        wr.nOffice = Common.GetString(d_nOffice, 0, BitConverter.ToInt32(l_nOffice, 0));
                        wr.cPost = Common.GetString(d_cPost, 0, BitConverter.ToInt32(l_cPost, 0));
                        wr.nPost = Common.GetString(d_nPost, 0, BitConverter.ToInt32(l_nPost, 0));
                        wr.cStaff = Common.GetString(d_cStaff, 0, BitConverter.ToInt32(l_cStaff, 0));
                        wr.nStaff = Common.GetString(d_nStaff, 0, BitConverter.ToInt32(l_nStaff, 0));
                        wr.workDate = Common.GetString(d_workDate, 0, BitConverter.ToInt32(l_workDate, 0));
                        wr.cShift = Common.GetString(d_cShift, 0, BitConverter.ToInt32(l_cShift, 0));
                        wr.nShift = Common.GetString(d_nShift, 0, BitConverter.ToInt32(l_nShift, 0));
                        wr.complete = BitConverter.ToInt32(d_complete, 0); // 근태처리 완성여부(0:완성, 1:미완성)
                        wr.workState = BitConverter.ToInt32(d_workState, 0);	// 근태 결과 상태(0:무시, 1:출근, 2:결근)
                        wr.multiRange = BitConverter.ToInt32(d_multiRange, 0);// 다중 출퇴근 구간 적용(0:단일 출퇴근 적용, 1:다중 출퇴근 적용)
                        wr.intime = BitConverter.ToInt32(d_intime, 0); wr.outtime = BitConverter.ToInt32(d_outtime, 0); // 둘다 -1: 결근, 하나만 -1:미완성, 둘다 -1 아니면 정상 처리(단 동일한 값은 미완성으로 봄)
                        wr.latetime = BitConverter.ToInt32(d_latetime, 0); wr.lacktime = BitConverter.ToInt32(d_lacktime, 0);
                        wr.wtin[0] = BitConverter.ToInt32(d_wt1in, 0); wr.wtout[0] = BitConverter.ToInt32(d_wt1out, 0); wr.wtlate[0] = BitConverter.ToInt32(d_wt1late, 0); wr.wtlack[0] = BitConverter.ToInt32(d_wt1lack, 0); wr.wttime[0] = BitConverter.ToInt32(d_wt1time, 0);
                        wr.wtin[1] = BitConverter.ToInt32(d_wt2in, 0); wr.wtout[1] = BitConverter.ToInt32(d_wt2out, 0); wr.wtlate[1] = BitConverter.ToInt32(d_wt2late, 0); wr.wtlack[1] = BitConverter.ToInt32(d_wt2lack, 0); wr.wttime[1] = BitConverter.ToInt32(d_wt2time, 0);
                        wr.wtin[2] = BitConverter.ToInt32(d_wt3in, 0); wr.wtout[2] = BitConverter.ToInt32(d_wt3out, 0); wr.wtlate[2] = BitConverter.ToInt32(d_wt3late, 0); wr.wtlack[2] = BitConverter.ToInt32(d_wt3lack, 0); wr.wttime[2] = BitConverter.ToInt32(d_wt3time, 0);
                        wr.wtin[3] = BitConverter.ToInt32(d_wt4in, 0); wr.wtout[3] = BitConverter.ToInt32(d_wt4out, 0); wr.wtlate[3] = BitConverter.ToInt32(d_wt4late, 0); wr.wtlack[3] = BitConverter.ToInt32(d_wt4lack, 0); wr.wttime[3] = BitConverter.ToInt32(d_wt4time, 0);
                        wr.wtin[4] = BitConverter.ToInt32(d_wt5in, 0); wr.wtout[4] = BitConverter.ToInt32(d_wt5out, 0); wr.wtlate[4] = BitConverter.ToInt32(d_wt5late, 0); wr.wtlack[4] = BitConverter.ToInt32(d_wt5lack, 0); wr.wttime[4] = BitConverter.ToInt32(d_wt5time, 0);
                        wr.wtin[5] = BitConverter.ToInt32(d_wt6in, 0); wr.wtout[5] = BitConverter.ToInt32(d_wt6out, 0); wr.wtlate[5] = BitConverter.ToInt32(d_wt6late, 0); wr.wtlack[5] = BitConverter.ToInt32(d_wt6lack, 0); wr.wttime[5] = BitConverter.ToInt32(d_wt6time, 0);
                        wr.paymoney = BitConverter.ToDouble(d_paymoney, 0);
                        wr.fmodify = BitConverter.ToInt32(d_fmodify, 0);
                        wr.remark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));

                        if (prevUID != wr.uid) // 다른 사람 정보 ==> 이전자료 출력 및 신규자료 생성
                        {
                            if (prevUID > 0) // 이전자료 출력
                            {
                                nSummaryTotalTime = nSummaryExtraTime = 0;
                                for (int i = 0; i < 7; i++)
                                {
                                    str = string.Format("{0} | {1}", wUtil.ConvHHMMfromMinute(nTotalTime[i], SystemConfig.ServerConfig.TNA.minuteDigit), wUtil.ConvHHMMfromMinute(nExtraTime[i], SystemConfig.ServerConfig.TNA.minuteDigit));
                                    lvi.SubItems.Add(str);
                                    nSummaryTotalTime += nTotalTime[i];
                                    nSummaryExtraTime += nExtraTime[i];
                                }
                                str = wUtil.ConvHHMMfromMinute(nSummaryTotalTime, SystemConfig.ServerConfig.TNA.minuteDigit);
                                lvi.SubItems.Add(str);
                                str = wUtil.ConvHHMMfromMinute(nSummaryExtraTime, SystemConfig.ServerConfig.TNA.minuteDigit);
                                lvi.SubItems.Add(str);
                                // 경고시간 초과시 레코드 색 변경
                                if (nSummaryTotalTime > SystemConfig.ServerConfig.TNA.nAlarmWeekTotal || nSummaryExtraTime > SystemConfig.ServerConfig.TNA.nAlarmWeekExtra)
                                {
                                    lvi.ForeColor = Color.Red;
                                    lsvResult.Items.Add(lvi);
                                }
                                else
                                {
                                    if (rdbType0.Checked) lsvResult.Items.Add(lvi); // 전체자료 출력시만 출력함
                                }
                                lvi = null;

                                // 주간 전체근무시간 초기화
                                for (int i = 0; i < 7; i++) nTotalTime[i] = nExtraTime[i] = 0;
                            }
                            //  신규자료 생성
                            str = wr.uid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                            lvi = new ListViewItem(str);
                            lvi.SubItems.Add(wr.name);
                            lvi.SubItems.Add(wr.unique);
                            lvi.SubItems.Add(wr.nOffice);
                            lvi.SubItems.Add(wr.nPost);
                            lvi.SubItems.Add(wr.nStaff);
                            prevUID = wr.uid;
                        }
                        int nDiffDays = Common.GetDiffDays(strPeriod1, wr.workDate);
                        nExtraTime[nDiffDays] = wr.wttime[1] + wr.wttime[2] + wr.wttime[3] + wr.wttime[4] + wr.wttime[5]; // 초과근무시간 = 기본근무 제외한 모든 근무시간 합
                        nTotalTime[nDiffDays] = wr.wttime[0] + nExtraTime[nDiffDays]; // 전체근무시간 = 기본근무시간 + 초과근무시간

                        nIdx++;
                        WaitDialog.Message(Global.strProcessing, nIdx, nTotalCount);
                    }
                    else if (retVal == (byte)UDBClient.DefRsp.RSP_NODATA)
                    {
                        if (prevUID > 0) // 마지막 자료 출력
                        {
                            nSummaryTotalTime = nSummaryExtraTime = 0;  //2019.02.21 by cider
                            for (int i = 0; i < 7; i++)
                            {
                                str = string.Format("{0} | {1}", wUtil.ConvHHMMfromMinute(nTotalTime[i], SystemConfig.ServerConfig.TNA.minuteDigit), wUtil.ConvHHMMfromMinute(nExtraTime[i], SystemConfig.ServerConfig.TNA.minuteDigit));
                                lvi.SubItems.Add(str);
                                nSummaryTotalTime += nTotalTime[i];
                                nSummaryExtraTime += nExtraTime[i];
                            }
                            str = wUtil.ConvHHMMfromMinute(nSummaryTotalTime, SystemConfig.ServerConfig.TNA.minuteDigit);
                            lvi.SubItems.Add(str);
                            str = wUtil.ConvHHMMfromMinute(nSummaryExtraTime, SystemConfig.ServerConfig.TNA.minuteDigit);
                            lvi.SubItems.Add(str);
                            // 경고시간 초과시 레코드 색 변경
                            if (nSummaryTotalTime > SystemConfig.ServerConfig.TNA.nAlarmWeekTotal || nSummaryExtraTime > SystemConfig.ServerConfig.TNA.nAlarmWeekExtra)
                            {
                                lvi.ForeColor = Color.Red;
                                lsvResult.Items.Add(lvi);
                            }
                            else
                            {
                                if (rdbType0.Checked) lsvResult.Items.Add(lvi); // 전체자료 출력시만 출력함
                            }
                            lvi = null;
                        }
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[FR:wWorkResult] Fail to get Period Result.!!!");
                    //bResult = false;
                }
            }
            finally
            {
                SocketManager.UDBClient.dbFetchEnd();
                WaitDialog.Close();
                lblStatus.Text = string.Format("{0} : {1}", MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_SEARCH), lsvResult.Items.Count);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            ctmPrint.Show(btnPrint, new Point());
        }

        private void mnuPreview_Click(object sender, EventArgs e)
        {
            lsvResult.Preview(MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERIOD_RESULT));
        }

        private void mnuPageSetup_Click(object sender, EventArgs e)
        {
            lsvResult.PageSetup();
        }

        private void mnuPrint_Click(object sender, EventArgs e)
        {
            lsvResult.Print(MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERIOD_RESULT));
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text Files (*.csv) |*.csv";
            sfd.FileName = string.Format("OUTPUT_WEEK_RESULT_{0}.csv", DateTime.Now.ToString("yyyyMMdd-HHmmss"));
            if (sfd.ShowDialog(this) == DialogResult.Cancel) return;
            if (lsvResult.SaveTextFile(sfd.FileName))
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_FILESAVE));
            else
                MessageBoxEx.Show("Please, Check file.!!!");
        }

        private void btnSet_Click(object sender, EventArgs e)
        {
            SetConfigFm setConfigFm = new SetConfigFm();
            setConfigFm.m_nCntContent = m_cntContent;
            setConfigFm.m_stDefContent = m_stDefContent;
            setConfigFm.m_stUseContent = m_stUseContent;
            setConfigFm.m_nPageContent = nPageContent;
            setConfigFm.m_fSameMerge = fSameMerge;
            if (setConfigFm.ShowDialog() == DialogResult.Cancel)
            {
                return;
            }

            m_stUseContent = setConfigFm.m_stUseContent;
            nPageContent = setConfigFm.m_nPageContent;
            fSameMerge = setConfigFm.m_fSameMerge;

            // 변경된 설정 처리
            SaveUseOutputConfig();  //사용자 정의 옵션 저장
            RefreshListLayout();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            lsvResult.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);

            //int nCol = 0;
            //for (int idx = 0; idx < m_cntContent; idx++)
            //{
            //    if (m_stUseContent[idx].fOutput != 0)
            //    {
            //        lsvResult.Columns[nCol].Width = m_stDefContent[m_stUseContent[idx].nDefIndex].nColSize;
            //        nCol++;
            //    }
            //}
        }

        private void SaveUseOutputConfig()
        {
            string str = "";
            string strTemp = "";
            for (int idx = 0; idx < m_cntContent; idx++)
            {
                strTemp = string.Format("{0:00}{1}{2:000}", m_stUseContent[idx].nDefIndex, m_stUseContent[idx].fOutput, m_stUseContent[idx].nColSize);
                str += strTemp;
            }

            RegistryKey regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\Column Width");
            if (regKey != null)
            {
                regKey.SetValue("COutputWeekResultDlg", str);
                regKey.Close();
            }

            str = string.Format("{0}", nPageContent);
            regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\PageContent");
            if (regKey != null)
            {
                regKey.SetValue("COutputWeekResultDlg", str);
                regKey.Close();
            }

            str = string.Format("{0}", fSameMerge);
            regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\SameMerge Option");
            if (regKey != null)
            {
                regKey.SetValue("COutputWeekResultDlg", str);
                regKey.Close();
            }
        }


        public enum IDX
        {
            OUPUT_PERIOD_RESULT_ID = 0,
            OUPUT_PERIOD_RESULT_NAME,
            OUPUT_PERIOD_RESULT_UNIQUE,
            OUPUT_PERIOD_RESULT_OFFICE,
            OUPUT_PERIOD_RESULT_POST,
            OUPUT_PERIOD_RESULT_STAFF,
            OUPUT_PERIOD_RESULT_WORKDATE,
            OUPUT_PERIOD_RESULT_WEEKOFDAY,
            OUPUT_PERIOD_RESULT_SHIFT,
            OUPUT_PERIOD_RESULT_IN,
            OUPUT_PERIOD_RESULT_OUT,
            OUPUT_PERIOD_RESULT_LATE,
            OUPUT_PERIOD_RESULT_LACK,
            OUPUT_PERIOD_RESULT_WT1IN,
            OUPUT_PERIOD_RESULT_WT1OUT,
            OUPUT_PERIOD_RESULT_WT1LATE,
            OUPUT_PERIOD_RESULT_WT1LACK,
            OUPUT_PERIOD_RESULT_WT1TIME,
            OUPUT_PERIOD_RESULT_WT2IN,
            OUPUT_PERIOD_RESULT_WT2OUT,
            OUPUT_PERIOD_RESULT_WT2LATE,
            OUPUT_PERIOD_RESULT_WT2LACK,
            OUPUT_PERIOD_RESULT_WT2TIME,
            OUPUT_PERIOD_RESULT_WT3IN,
            OUPUT_PERIOD_RESULT_WT3OUT,
            OUPUT_PERIOD_RESULT_WT3LATE,
            OUPUT_PERIOD_RESULT_WT3LACK,
            OUPUT_PERIOD_RESULT_WT3TIME,
            OUPUT_PERIOD_RESULT_WT4IN,
            OUPUT_PERIOD_RESULT_WT4OUT,
            OUPUT_PERIOD_RESULT_WT4LATE,
            OUPUT_PERIOD_RESULT_WT4LACK,
            OUPUT_PERIOD_RESULT_WT4TIME,
            OUPUT_PERIOD_RESULT_WT5IN,
            OUPUT_PERIOD_RESULT_WT5OUT,
            OUPUT_PERIOD_RESULT_WT5LATE,
            OUPUT_PERIOD_RESULT_WT5LACK,
            OUPUT_PERIOD_RESULT_WT5TIME,
            OUPUT_PERIOD_RESULT_WT6IN,
            OUPUT_PERIOD_RESULT_WT6OUT,
            OUPUT_PERIOD_RESULT_WT6LATE,
            OUPUT_PERIOD_RESULT_WT6LACK,
            OUPUT_PERIOD_RESULT_WT6TIME,
            OUPUT_PERIOD_RESULT_MONEY,
            OUPUT_PERIOD_RESULT_MODIFY,
            OUPUT_PERIOD_RESULT_REMARK
        }

    }
}

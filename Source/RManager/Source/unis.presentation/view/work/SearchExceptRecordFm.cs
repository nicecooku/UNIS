/*
 * 제외 기록 조회
 * */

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
    public partial class SearchExceptRecordFm : BasicStyle3Fm
    {
        private LogManager log = new common.LogManager(LogType.Manager);

        /// <summary>
        /// Column Count
        /// </summary>
        int m_cntContent = 0;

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


        public SearchExceptRecordFm()
        {
            InitializeComponent();

            this.Size = new System.Drawing.Size((int)(Global.MainFormSize.Width * 0.9), (int)(Global.MainFormSize.Height * 0.9));

            CreateDefaultOutputConfig();
            LoadUseOutputConfig();
            RefreshListLayout();
            RefreshData();

            //if (!LoadGridColumnWidth("COutputExceptRecordDlg"))
            //{
            //    btnReset.PerformClick();
            //}
        }

        public override void InitControlText()
        {
            base.InitControlText();

            //Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_EXCEPT_RECORD);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_OUTEXCEPT);

            //Text 변경
            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH);
            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDM_FILESAVE);
            btnPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT);
            btnSet.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETTINGS);
            btnReset.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RESET_COLUMN2);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);
            lblBranch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            lblDept.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
            //rdbType0.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SEARCH_TYPE0);
            //rdbType1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SEARCH_TYPE1);

            grbPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SEARCH_PERIOD);
            dtpStart.CustomFormat = MultiLanguage.GetText(MultiLanUnique.TDF_SET_DTYYMMDD1);
            dtpEnd.CustomFormat = MultiLanguage.GetText(MultiLanUnique.TDF_SET_DTYYMMDD1);

            ctmPreview.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT_PREVIEW);
            ctmPageSetup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_PAPER);
            ctmPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT);

            dtpStart.Value = dtpEnd.Value = DateTime.Now;
        }

        public override void InitFont()
        {
            base.InitFont();

            btnSearch.Font = Font;
            btnPrint.Font = Font;
            btnSet.Font = Font;
            btnSave.Font = Font;
            btnClose.Font = Font;
            //btnReset.Font = Font;
            ctmPrint.Font = Font;
        }

        private void CreateDefaultOutputConfig()
        {
            m_cntContent = 0;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WORKDATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTNAME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_TYPE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT_TM1);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT_TM2);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPTTIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
        }

        private void LoadUseOutputConfig()
        {
            string str = "";
            RegistryKey regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\Column Width");
            if (regKey != null)
            {
                str = Convert.ToString(regKey.GetValue("COutputExceptRecordDlg"));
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
                str = Convert.ToString(regKey.GetValue("COutputExceptRecordDlg"));
                if (str.Equals("") == true)
                {
                    str = "100";
                }
                nPageContent = (byte)Int32.Parse(str);
                regKey.Close();

                regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\SameMerge Option");
                str = Convert.ToString(regKey.GetValue("COutputExceptRecordDlg"));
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

        private void RefreshListLayout()
        {
            lsvResult.Items.Clear();
            lsvResult.Columns.Clear();

            //int nCol = 0;
            for (int idx = 0; idx < m_cntContent; idx++)
            {
                if (m_stUseContent[idx].fOutput != 0)
                {
                    ColumnHeader column = new ColumnHeader();
                    column.Text = m_stDefContent[m_stUseContent[idx].nDefIndex].strTitle;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.Width = m_stDefContent[m_stUseContent[idx].nDefIndex].nColSize;
                    column.Width = m_stUseContent[idx].nColSize;
                    lsvResult.Columns.Add(column);
                    //nCol++;
                }
            }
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
                cbbBranch.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(Global.NONE_DEFINED)));
                cbbBranch.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice)));
                cbbBranch.SelectedIndex = 1;

                foreach (CodeName cn in SystemConfig.DepartmentInfo.GetCodeNames())
                {
                    cbbDept.Items.Add(Common.GetCodeNameString(cn));
                }
                cbbDept.SelectedText = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice));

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

        //private bool LoadGridColumnWidth(string regValue)
        //{
        //    //COutputMealResultDlg

        //    string str = "";
        //    RegistryKey regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\Column Width");
        //    if (regKey != null)
        //    {
        //        str = Convert.ToString(regKey.GetValue("COutputExceptRecordDlg"));
        //        regKey.Close();
        //    }
        //    int width;

        //    int nColCount = lsvResult.Columns.Count;
        //    for (int nCol = 0; nCol < nColCount; nCol++)
        //    {
        //        if (nCol * 3 < str.Length)
        //        {
        //            width = Int32.Parse(str.Substring(nCol * 3, 3));
        //            lsvResult.Columns[nCol].Width = width;
        //        }
        //        else
        //        {
        //            lsvResult.Columns[nCol].Width = 50;
        //        }
        //    }

        //    return true;
        //}

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (dtpStart.Focused) { this.TopLevelControl.Focus(); dtpStart.Focus(); }
            if (dtpEnd.Focused) { this.TopLevelControl.Focus(); dtpEnd.Focus(); }

            lblStatus.Text = "";

            if (dtpStart.Value > dtpEnd.Value)
            {
                dtpStart.Focus();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERR_PERIOD));
                return;
            }

            TimeSpan ts = dtpEnd.Value - dtpStart.Value;
            if (ts.TotalDays > 31) // 기간 조회는 최대 한달치만
            {
                dtpEnd.Focus();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_BIG_PERIOD_31));
                return;
            }

            string strPeriod1 = dtpStart.Value.ToString("yyyyMMdd");
            string strPeriod2 = dtpEnd.Value.ToString("yyyyMMdd");

            // 이전 자료 모두 삭제
            lsvResult.Items.Clear();

            string str;
            // 조회 Query 문 작성            
            string strQ = string.Format(" where C_WorkDate >= '{0}' and C_WorkDate <= '{1}'", strPeriod1, strPeriod2);

            // 로그인 출력 범위 지정
            if (SystemConfig.LogonInfo.auth.mgrScope == 2) // 전체
            {
                str = "";
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 1) //사업장
            {
                str = string.Format(" and (C_OfficeCode = '{0}' or C_OfficeCode = '{1}')", Global.NONE_DEFINED, SystemConfig.LogonInfo.cOffice);
            }
            else // 부서
            {
                str = string.Format(" and (C_PostCode = '{0}' or C_PostCode = '{1}')", Global.NONE_DEFINED, SystemConfig.LogonInfo.cPost);
            }
            strQ += str;

            //  선택에 따른 출력범위 지정
            if (cbbBranch.Text.Remove(4) != Global.NONE_DEFINED)
            {
                strQ += string.Format(" and C_OfficeCode = '{0}'", Common.GetCode(cbbBranch.Text));
            }
            if (cbbDept.Text.Remove(4) != Global.NONE_DEFINED)
            {
                strQ += string.Format(" and C_PostCode = '{0}'", Common.GetCode(cbbDept.Text));
            }

            int nTotalCount = 0;
            byte retVal = SocketManager.UDBClient.dbGetRecordCount("wExceptRecord", strQ, ref nTotalCount);

            // 출력 순서 정의
            strQ += " order by L_UID, C_WorkDate";

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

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
            byte[] d_excepttype = new byte[4];
            byte[] d_excepttm1 = new byte[4];
            byte[] d_excepttm2 = new byte[4];
            byte[] d_excepttime = new byte[4];
            byte[] len = new byte[4];
            int longLen = 4;

            int nIdx = 0;
            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead("wExceptRecord", 16, strQ,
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
                           "L_ExceptType", UDBClient.DefColType.COL_LONG, d_excepttype, longLen, len,
                           "L_ExceptTM1", UDBClient.DefColType.COL_LONG, d_excepttm1, longLen, len,
                           "L_ExceptTM2", UDBClient.DefColType.COL_LONG, d_excepttm2, longLen, len,
                           "L_ExceptTime", UDBClient.DefColType.COL_LONG, d_excepttime, longLen, len
                           );
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();

                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        ExceptRecord er = new ExceptRecord();
                        er.uid = BitConverter.ToInt32(d_uid, 0);
                        er.name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                        er.unique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                        er.dInclude = Common.GetString(d_dInclude, 0, BitConverter.ToInt32(l_dInclude, 0));
                        er.dRetired = Common.GetString(d_dRetired, 0, BitConverter.ToInt32(l_dRetired, 0));
                        er.cOffice = Common.GetString(d_cOffice, 0, BitConverter.ToInt32(l_cOffice, 0));
                        er.nOffice = Common.GetString(d_nOffice, 0, BitConverter.ToInt32(l_nOffice, 0));
                        er.cPost = Common.GetString(d_cPost, 0, BitConverter.ToInt32(l_cPost, 0));
                        er.nPost = Common.GetString(d_nPost, 0, BitConverter.ToInt32(l_nPost, 0));
                        er.cStaff = Common.GetString(d_cStaff, 0, BitConverter.ToInt32(l_cStaff, 0));
                        er.nStaff = Common.GetString(d_nStaff, 0, BitConverter.ToInt32(l_nStaff, 0));
                        er.workDate = Common.GetString(d_workDate, 0, BitConverter.ToInt32(l_workDate, 0));
                        er.cShift = Common.GetString(d_cShift, 0, BitConverter.ToInt32(l_cShift, 0));
                        er.nShift = Common.GetString(d_nShift, 0, BitConverter.ToInt32(l_nShift, 0));
                        er.excepttype = BitConverter.ToInt32(d_excepttype, 0);
                        er.excepttm1 = BitConverter.ToInt32(d_excepttm1, 0);
                        er.excepttm2 = BitConverter.ToInt32(d_excepttm2, 0);
                        er.excepttime = BitConverter.ToInt32(d_excepttime, 0);

                        bool isFirstColumn = true;
                        ListViewItem lvi = null;
                        for (int idx = 0; idx < m_cntContent; idx++)
                        {
                            if (m_stUseContent[idx].fOutput == 0) continue;
                            str = GetContentString(m_stUseContent[idx].nDefIndex, er);
                            if (isFirstColumn)
                            {
                                lvi = new ListViewItem(str);
                                isFirstColumn = false;
                            }
                            else
                                lvi.SubItems.Add(str);
                        }
                        lsvResult.Items.Add(lvi);

                        nIdx++;
                        WaitDialog.Message(  Global.strProcessing, nIdx, nTotalCount);
                    }
                }
                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    log.Error("[FR:wWorkResult] Fail to get Period Result.!!!");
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
            lsvResult.Preview(MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_EXCEPT_RECORD));
        }

        private void mnuPageSetup_Click(object sender, EventArgs e)
        {
            lsvResult.PageSetup();
        }

        private void mnuPrint_Click(object sender, EventArgs e)
        {
            lsvResult.Print(MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_EXCEPT_RECORD));
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text Files (*.csv) |*.csv";
            sfd.FileName = string.Format("OUTPUT_PERIOD_RESULT_{0}.csv", DateTime.Now.ToString("yyyyMMdd-HHmmss"));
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
            if (setConfigFm.ShowDialog(this) == DialogResult.Cancel)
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

        string GetContentString(byte idx, ExceptRecord er)
        {
            string str;
            WorkUtil wUtil = new WorkUtil();

            switch (idx)
            {
                case (byte)IDX.OUPUT_EXCEPTRECORD_ID:
                    str = er.uid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                    break;
                case (byte)IDX.OUPUT_EXCEPTRECORD_NAME:
                    str = er.name;
                    break;
                case (byte)IDX.OUPUT_EXCEPTRECORD_UNIQUE:
                    str = er.unique;
                    break;
                case (byte)IDX.OUPUT_EXCEPTRECORD_OFFICE:
                    str = er.nOffice;
                    break;
                case (byte)IDX.OUPUT_EXCEPTRECORD_POST:
                    str = er.nPost;
                    break;
                case (byte)IDX.OUPUT_EXCEPTRECORD_STAFF:
                    str = er.nStaff;
                    break;
                case (byte)IDX.OUPUT_EXCEPTRECORD_WORKDATE:
                    str = string.Format("{0:d4}-{1:d2}-{2:d2}", er.workDate.Substring(0, 4), er.workDate.Substring(4, 2), er.workDate.Substring(6, 2));
                    break;
                case (byte)IDX.OUPUT_EXCEPTRECORD_WEEKOFDAY:
                    //str = SystemConfig.yoil[DateTime.Now. Common.GetDayOfWeek(er.workDate) - 1];
                    DateTime dt = new DateTime(Convert.ToInt32(er.workDate.Substring(0, 4)), Convert.ToInt32(er.workDate.Substring(4, 2)), Convert.ToInt32(er.workDate.Substring(6, 2)));
                    str = SystemConfig.yoil[(int)dt.DayOfWeek];
                    break;
                case (byte)IDX.OUPUT_EXCEPTRECORD_SHIFT:
                    str = er.nShift;
                    break;
                case (byte)IDX.OUPUT_EXCEPTRECORD_EXCEPTTYPE:
                    if (er.excepttype == 0) str = MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT_TYPE0);
                    else str = MultiLanguage.GetText(MultiLanUnique.TDC_EXCEPT_TYPE1);
                    break;
                case (byte)IDX.OUPUT_EXCEPTRECORD_EXCEPTTM1:
                    str = wUtil.ConvDHHMMfromMinute(er.excepttm1);
                    break;
                case (byte)IDX.OUPUT_EXCEPTRECORD_EXCEPTTM2:
                    str = wUtil.ConvDHHMMfromMinute(er.excepttm2);
                    break;
                case (byte)IDX.OUPUT_EXCEPTRECORD_EXCEPTTIME:
                    str = wUtil.ConvHHMMfromMinute(er.excepttime, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                default:
                    str = "error"; //Error 표시
                    break;
            }
            return str;
        }

        private void SaveUseOutputConfig()
        {
            string str = "";
            string strTemp = "";
            for (int idx = 0; idx < m_cntContent; idx++)
            {
                strTemp = string.Format("{0:00}{1}", m_stUseContent[idx].nDefIndex, m_stUseContent[idx].fOutput);
                str += strTemp;
            }

            RegistryKey regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\Column Width");
            if (regKey != null)
            {
                regKey.SetValue("COutputExceptRecordDlg", str);
                regKey.Close();
            }

            str = string.Format("{0}", nPageContent);
            regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\PageContent");
            if (regKey != null)
            {
                regKey.SetValue("COutputExceptRecordDlg", str);
                regKey.Close();
            }

            str = string.Format("{0}", fSameMerge);
            regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\SameMerge Option");
            if (regKey != null)
            {
                regKey.SetValue("COutputExceptRecordDlg", str);
                regKey.Close();
            }
        }


        public enum IDX
        {
            OUPUT_EXCEPTRECORD_ID = 0,
            OUPUT_EXCEPTRECORD_NAME,
            OUPUT_EXCEPTRECORD_UNIQUE,
            OUPUT_EXCEPTRECORD_OFFICE,
            OUPUT_EXCEPTRECORD_POST,
            OUPUT_EXCEPTRECORD_STAFF,
            OUPUT_EXCEPTRECORD_WORKDATE,
            OUPUT_EXCEPTRECORD_WEEKOFDAY,
            OUPUT_EXCEPTRECORD_SHIFT,
            OUPUT_EXCEPTRECORD_EXCEPTTYPE,
            OUPUT_EXCEPTRECORD_EXCEPTTM1,
            OUPUT_EXCEPTRECORD_EXCEPTTM2,
            OUPUT_EXCEPTRECORD_EXCEPTTIME
        }

    }



}

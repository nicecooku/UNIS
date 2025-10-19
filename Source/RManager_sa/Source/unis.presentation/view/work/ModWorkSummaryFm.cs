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
using unis.common.work;
using unis.datamodel;
using unis.socket;
using unis.socket.client;

namespace unis.presentation.view.work
{
    public partial class ModWorkSummaryFm : BasicStyle3Fm
    {
        byte nPageContent; // 페이지 구분 Content Index(useContent 기준), 단 100은 구분없음
        byte fSameMerge;  // 동일내용 Merge (0:안함, 1:함)
        /// <summary>
        /// Column Count
        /// </summary>
        int m_cntContent = 0;
        stDefContent[] m_stDefContent = new stDefContent[100];
        stDefContent[] m_stUseContent = new stDefContent[100];

        int colUserID, colModify;

        string m_strLastSearchDate;

        public ModWorkSummaryFm()
        {
            InitializeComponent();

            this.Size = new System.Drawing.Size((int)(Global.MainFormSize.Width * 0.9), (int)(Global.MainFormSize.Height * 0.9));
        }

        private void ModWorkSummaryFm_Load(object sender, EventArgs e)
        {

            //레지스트리 
            //RegistryKey regKey;
            //regKey = Registry.CurrentUser.CreateSubKey("Software").CreateSubKey("UnionCommunity");
            //if (regKey != null)
            //{
            //    regKey.Close();
            //}

            CreateDefaultOutputConfig();
            LoadUseOutputConfig(); // 사용자 정의 옵션 읽음

            colUserID = colModify = -1;

            if (SystemConfig.ServerConfig.TNA.sumPeriodType == 0)
            {
                cbbSumWeek.Enabled = false;
            }
            else
            {
                cbbSumWeek.Enabled = true;
            }

            RefreshListLayout();

            RefreshData();

            /*
            // 기준 날짜만 잡자 ==> 나머지는 Refresh에서 처리
            // 시작날짜 Setting ==> 마지막 처리일(로컬 날짜와 DB날짜 중 늦은것으로) 다음날
            CString str = theApp.GetProfileString("Work_Summary", "Last_Proc_Date", "20010101");
            long week = atol(theApp.GetProfileString("Work_Summary", "Last_Proc_Week", "1"));
            if (str < SystemConfig.ServerConfig.TNA.wLastSumDate) // 전체 처리가 후일이면 전체 처리일을 최종일로 함.
            {
                str = SystemConfig.ServerConfig.TNA.wLastSumDate;
                week = SystemConfig.ServerConfig.TNA.wLastSumWeek;
            }
            // 마지막 처리일 다음날을 기준날로 잡음
            int yy = atoi(str.Mid(0, 4));
            int mm = atoi(str.Mid(4, 2));
            int dd = atoi(str.Mid(6, 2));
            dtbSumDate.Value = new DateTime(yy, mm, dd);

            if (SystemConfig.ServerConfig.TNA.sumPeriodType == 1)  // 1주간 집계
            {
                m_nWeek = week - 1;
            }
            else if (SystemConfig.ServerConfig.TNA.sumPeriodType == 2)  // 2주간 집계
            {
                m_nWeek = week - 1;
            }
            else //월간 집계
            {
            }
            */

            //this.lsvResult.AddSubItem = true;

            //if (!LoadGridColumnWidth("CModifyWorkSummaryDlg"))
            //{
            //    btnReset.PerformClick();
            //}

            string strDate = SystemConfig.ServerConfig.TNA.wLastSumDate;
            int yyyy = Convert.ToInt32(strDate.Substring(0, 4));
            int mm = Convert.ToInt32(strDate.Substring(4, 2));
            int dd = Convert.ToInt32(strDate.Substring(6, 2));
            dtpSumDate.Value = new DateTime(yyyy, mm, dd);

            if (SystemConfig.ServerConfig.TNA.sumPeriodType != 0) // 1주단위 집계
            {
                cbbSumWeek.SelectedIndex = SystemConfig.ServerConfig.TNA.wLastSumWeek;
            }

            lblStatus.Text = "";
        }

        public override void InitControlText() // RefreshControls();
        {
            base.InitControlText();

            // Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY_WORK_SUMMARY);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_MODWORKSUMMARY);

            // Text 변경
            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH);
            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SAVE);
            btnSetting.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETTINGS);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);

            grbPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SEARCH_PERIOD);

            lblSumDate.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SUMMARY_DATE);
            lblSumWeek.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WEEK);

            btnReset.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RESET_COLUMN2);

            lblBranch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            lblDept.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);


            cbbSumWeek.Items.Clear();
            cbbSumWeek.Items.Add("1");
            cbbSumWeek.Items.Add("2");
            cbbSumWeek.Items.Add("3");
            cbbSumWeek.Items.Add("4");
            cbbSumWeek.Items.Add("5");
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (dtpSumDate.Focused) { this.TopLevelControl.Focus(); dtpSumDate.Focus(); }

            // 이전 자료 모두 삭제
            lsvResult.Items.Clear();
            lblStatus.Text = "";
            
            string str;
            // 조회 Query 문 작성
            string strQ;
            if (SystemConfig.ServerConfig.TNA.sumPeriodType == 1 || SystemConfig.ServerConfig.TNA.sumPeriodType == 2) // 주간
            {
                str = string.Format("{0}9{1}", dtpSumDate.Value.ToString("yyyyMM"), cbbSumWeek.SelectedIndex + 1);
            }
            else // 월간집계
            {
                str = string.Format("{0}99", dtpSumDate.Value.ToString("yyyyMM"));
            }
            strQ = string.Format(" where C_SumDate = '{0}'", str);
            m_strLastSearchDate = str;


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
            if (Common.GetCode(cbbBranch.Text) != Global.NONE_DEFINED)
            {
                str = string.Format(" and C_OfficeCode = '{0}'", Common.GetCode(cbbBranch.Text));
                strQ += str;
            }
            if (Common.GetCode(cbbDept.Text) != Global.NONE_DEFINED)
            {
                str = string.Format(" and C_PostCode = '{0}'", Common.GetCode(cbbDept.Text));
                strQ += str;
            }

            // 출력 순서 정의
            strQ += " order by L_UID ";

            byte[] uid = new byte[4];
            byte[] name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            byte[] unique = new byte[SIZE.UNIQUEID + 1]; byte[] l_unique = new byte[4];
            byte[] cOffice = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_cOffice = new byte[4];
            byte[] nOffice = new byte[SIZE.NAME + 1]; byte[] l_nOffice = new byte[4];
            byte[] cPost = new byte[SIZE.POST_CODE + 1]; byte[] l_cPost = new byte[4];
            byte[] nPost = new byte[SIZE.NAME + 1]; byte[] l_nPost = new byte[4];
            byte[] cStaff = new byte[SIZE.STAFF_CODE + 1]; byte[] l_cStaff = new byte[4];
            byte[] nStaff = new byte[SIZE.NAME + 1]; byte[] l_nStaff = new byte[4];
            byte[] cWork = new byte[SIZE.CODE4 + 1]; byte[] l_cWork = new byte[4];
            byte[] nWork = new byte[SIZE.NAME + 1]; byte[] l_nWork = new byte[4];
            byte[] sumDate = new byte[SIZE.DATEONLY + 1]; byte[] l_sumDate = new byte[4];
            byte[] period1 = new byte[SIZE.DATEONLY + 1]; byte[] l_period1 = new byte[4];
            byte[] period2 = new byte[SIZE.DATEONLY + 1]; byte[] l_period2 = new byte[4];
            byte[] latetime = new byte[4], lacktime = new byte[4];
            byte[] st1late = new byte[4], st1lack = new byte[4], st1time = new byte[4];
            byte[] st2late = new byte[4], st2lack = new byte[4], st2time = new byte[4];
            byte[] st3late = new byte[4], st3lack = new byte[4], st3time = new byte[4];
            byte[] st4late = new byte[4], st4lack = new byte[4], st4time = new byte[4];
            byte[] st5late = new byte[4], st5lack = new byte[4], st5time = new byte[4];
            byte[] st6late = new byte[4], st6lack = new byte[4], st6time = new byte[4];
            byte[] paymoney = new byte[8]; ;
            byte[] fmodify = new byte[4]; ;
            byte[] remark = new byte[251]; byte[] l_remark = new byte[4];


            int nCol, nRow;
            byte[] len = new byte[4];
            int longLen = 4;
            bool bResult = true;
            byte retVal = SocketManager.UDBClient.dbFetchRead("wWorkSummary", 36, strQ,
                            "L_UID", UDBClient.DefColType.COL_LONG, uid, uid.Length, len,
                            "C_Name", UDBClient.DefColType.COL_VCHAR, name, name.Length, l_name,
                            "C_Unique", UDBClient.DefColType.COL_VCHAR, unique, unique.Length, l_unique,
                            "C_OfficeCode", UDBClient.DefColType.COL_VCHAR, cOffice, cOffice.Length, l_cOffice,
                            "C_OfficeName", UDBClient.DefColType.COL_VCHAR, nOffice, nOffice.Length, l_nOffice,
                            "C_PostCode", UDBClient.DefColType.COL_VCHAR, cPost, cPost.Length, l_cPost,
                            "C_PostName", UDBClient.DefColType.COL_VCHAR, nPost, nPost.Length, l_nPost,
                            "C_StaffCode", UDBClient.DefColType.COL_VCHAR, cStaff, cStaff.Length, l_cStaff,
                            "C_StaffName", UDBClient.DefColType.COL_VCHAR, nStaff, nStaff.Length, l_nStaff,
                            "C_WorkCode", UDBClient.DefColType.COL_CHAR, cWork, cWork.Length, l_cWork,
                            "C_WorkName", UDBClient.DefColType.COL_VCHAR, nWork, nWork.Length, l_nWork,
                            "C_Period1", UDBClient.DefColType.COL_CHAR, period1, period1.Length, l_period1,
                            "C_Period2", UDBClient.DefColType.COL_CHAR, period2, period2.Length, l_period2,
                            "L_LateTime", UDBClient.DefColType.COL_LONG, latetime, longLen, len,
                            "L_LackTime", UDBClient.DefColType.COL_LONG, lacktime, longLen, len,
                            "L_ST1Late", UDBClient.DefColType.COL_LONG, st1late, longLen, len,
                            "L_ST1Lack", UDBClient.DefColType.COL_LONG, st1lack, longLen, len,
                            "L_ST1Time", UDBClient.DefColType.COL_LONG, st1time, longLen, len,
                            "L_ST2Late", UDBClient.DefColType.COL_LONG, st2late, longLen, len,
                            "L_ST2Lack", UDBClient.DefColType.COL_LONG, st2lack, longLen, len,
                            "L_ST2Time", UDBClient.DefColType.COL_LONG, st2time, longLen, len,
                            "L_ST3Late", UDBClient.DefColType.COL_LONG, st3late, longLen, len,
                            "L_ST3Lack", UDBClient.DefColType.COL_LONG, st3lack, longLen, len,
                            "L_ST3Time", UDBClient.DefColType.COL_LONG, st3time, longLen, len,
                            "L_ST4Late", UDBClient.DefColType.COL_LONG, st4late, longLen, len,
                            "L_ST4Lack", UDBClient.DefColType.COL_LONG, st4lack, longLen, len,
                            "L_ST4Time", UDBClient.DefColType.COL_LONG, st4time, longLen, len,
                            "L_ST5Late", UDBClient.DefColType.COL_LONG, st5late, longLen, len,
                            "L_ST5Lack", UDBClient.DefColType.COL_LONG, st5lack, longLen, len,
                            "L_ST5Time", UDBClient.DefColType.COL_LONG, st5time, longLen, len,
                            "L_ST6Late", UDBClient.DefColType.COL_LONG, st6late, longLen, len,
                            "L_ST6Lack", UDBClient.DefColType.COL_LONG, st6lack, longLen, len,
                            "L_ST6Time", UDBClient.DefColType.COL_LONG, st6time, longLen, len,
                            "D_PayMoney", UDBClient.DefColType.COL_DOUBLE, paymoney, paymoney.Length, len,
                            "L_Modify", UDBClient.DefColType.COL_LONG, fmodify, longLen, len,
                            "C_Remark", UDBClient.DefColType.COL_VCHAR, remark, remark.Length, len);
            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                nRow = -1; // Insert Row(-1:삽입전)
                retVal = SocketManager.UDBClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    WorkSummary ws = new WorkSummary();
                    ws.uid = BitConverter.ToInt32(uid, 0);
                    ws.name = Common.GetString(name, 0, BitConverter.ToInt32(l_name, 0));
                    ws.unique = Common.GetString(unique, 0, BitConverter.ToInt32(l_unique, 0));
                    ws.cOffice = Common.GetString(cOffice, 0, BitConverter.ToInt32(l_cOffice, 0));
                    ws.nOffice = Common.GetString(nOffice, 0, BitConverter.ToInt32(l_nOffice, 0));
                    ws.cPost = Common.GetString(cPost, 0, BitConverter.ToInt32(l_cPost, 0));
                    ws.nPost = Common.GetString(nPost, 0, BitConverter.ToInt32(l_nPost, 0));
                    ws.cStaff = Common.GetString(cStaff, 0, BitConverter.ToInt32(l_cStaff, 0));
                    ws.nStaff = Common.GetString(nStaff, 0, BitConverter.ToInt32(l_nStaff, 0));
                    ws.cWork = Common.GetString(cWork, 0, BitConverter.ToInt32(l_cWork, 0));
                    ws.nWork = Common.GetString(nWork, 0, BitConverter.ToInt32(l_nWork, 0));
                    ws.sumDate = Common.GetString(sumDate, 0, BitConverter.ToInt32(l_sumDate, 0));
                    ws.period1 = Common.GetString(period1, 0, BitConverter.ToInt32(l_period1, 0));
                    ws.period2 = Common.GetString(period2, 0, BitConverter.ToInt32(l_period2, 0));
                    ws.latetime = BitConverter.ToInt32(latetime, 0);
                    ws.lacktime = BitConverter.ToInt32(lacktime, 0);
                    ws.st1late = BitConverter.ToInt32(st1late, 0);
                    ws.st1lack = BitConverter.ToInt32(st1lack, 0);
                    ws.st1time = BitConverter.ToInt32(st1time, 0);
                    ws.st2late = BitConverter.ToInt32(st2late, 0);
                    ws.st2lack = BitConverter.ToInt32(st2lack, 0);
                    ws.st2time = BitConverter.ToInt32(st2time, 0);
                    ws.st3late = BitConverter.ToInt32(st3late, 0);
                    ws.st3lack = BitConverter.ToInt32(st3lack, 0);
                    ws.st3time = BitConverter.ToInt32(st3time, 0);
                    ws.st4late = BitConverter.ToInt32(st4late, 0);
                    ws.st4lack = BitConverter.ToInt32(st4lack, 0);
                    ws.st4time = BitConverter.ToInt32(st4time, 0);
                    ws.st5late = BitConverter.ToInt32(st5late, 0);
                    ws.st5lack = BitConverter.ToInt32(st5lack, 0);
                    ws.st5time = BitConverter.ToInt32(st5time, 0);
                    ws.st6late = BitConverter.ToInt32(st6late, 0);
                    ws.st6lack = BitConverter.ToInt32(st6lack, 0);
                    ws.st6time = BitConverter.ToInt32(st6time, 0);
                    ws.paymoney = BitConverter.ToDouble(paymoney, 0);
                    ws.fmodify = BitConverter.ToInt32(fmodify, 0);
                    ws.remark = Common.GetString(remark, 0, BitConverter.ToInt32(l_remark, 0));


                    nCol = 1;
                    ListViewItem lvi = null;
                    for (int idx = 0; idx < m_cntContent; idx++)
                    {
                        if (m_stUseContent[idx].fOutput == 0) continue;

                        str = GetContentString(m_stUseContent[idx].nDefIndex, ws);
                        if (lvi == null)
                        {
                            lvi = new ListViewItem(str);
                            lvi.UseItemStyleForSubItems = false;
                        }
                        else
                            lvi.SubItems.Add(str);
                    }
                    lsvResult.Items.Add(lvi);
                }
            }
            if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                MessageBoxEx.Show("[FR:wWorkSummary] Fail to get Work_Summary.!!!");
                bResult = false;
            }
            SocketManager.UDBClient.dbFetchEnd();

            lblStatus.Text = string.Format("{0} : {1}", MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_SEARCH), lsvResult.Items.Count);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (lsvResult.Items.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SEARCH_RESULT));
                return;
            }

            bool bResult = true;
            string strQ;
            string strMsg;
            string str;
            string strCode;
            int nRow, nCol;
            int nCntRow = lsvResult.Items.Count;
            int nCntCol = lsvResult.Columns.Count;

            // 수정된 코드 이상 체크
            for (nRow = 0; nRow < nCntRow; nRow++)
            {
                if (lsvResult.Items[nRow].Tag == null || (int)lsvResult.Items[nRow].Tag == 0) continue; // 수정된것 없음

                str = "";
                for (nCol = 0; nCol < nCntCol; nCol++)
                {
                    if (nCol == colUserID || lsvResult.Items[nRow].SubItems[nCol].Tag == null || (int)lsvResult.Items[nRow].SubItems[nCol].Tag == 0) continue; // 미수정 항목 건너뜀(ID 컬럼은 수정플레그임)
                    if (!AddQueryForModifyContent(nRow, nCol, ref str))
                    {
                        MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERROR_CONTENT));
                        lsvResult.Items[nRow].EnsureVisible();
                        lsvResult.Items[nRow].Focused = true;
                        return;
                    }
                }
                if (str == "") continue; // 수정항목 없음

                // 실제 자료 Update(SumDate는 최종 서치 날짜에서 생성함)
                string sUserID;
                sUserID = lsvResult.Items[nRow].SubItems[colUserID].Text;
                strQ = string.Format("update wWorkSummary set L_Modify = 1 {0} where L_UID = {1} and C_SumDate = '{2}'",
                    str, sUserID, m_strLastSearchDate);

                byte retVal = SocketManager.UDBClient.dbExecuteQuery(strQ);
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    // 수정표시
                    if (colModify >= 0)
                        lsvResult.Items[nRow].SubItems[colModify].Text = MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY);
                }
                else
                {
                    MessageBoxEx.Show("[E:wWorkSummary] Fail to Update Work Summary.!!!");
                    return;
                }
            }
            MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS));
        }

        private void btnSetting_Click(object sender, EventArgs e)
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

        private void CreateDefaultOutputConfig()
        {
            nPageContent = 100; // 기본 ID페이지 구분없음
            fSameMerge = 0;  // Merge 사용안함.

            m_cntContent = 0;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 2; // 필수항목
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_TITLE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WORKNAME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_SUM_PERIOD);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 150;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_LATETIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_LACKTIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT1LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT1LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT1TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT2LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT2LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT2TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT3LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT3LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT3TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT4LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT4LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT4TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT5LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT5LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT5TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT6LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT6LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT6TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_MONEY);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_REMARK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;

        }

        private void LoadUseOutputConfig()
        {
            string str = "";
            RegistryKey regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\Column Width");
            if (regKey != null)
            {
                str = Convert.ToString(regKey.GetValue("CModifyWorkSummaryDlg"));
                regKey.Close();
            }
            if (str.Length == (6 * m_cntContent)) // bEditable 추가
            {
                for (int idx = 0; idx < m_cntContent; idx++)
                {
                    if (m_stUseContent[idx] == null)
                        m_stUseContent[idx] = new stDefContent();
                    m_stUseContent[idx].nDefIndex = (byte)Convert.ToInt32(str.Substring(6 * idx, 2));
                    m_stUseContent[idx].fOutput = (byte)Convert.ToInt32(str.Substring(6 * idx + 2, 1));
                    m_stUseContent[idx].nColSize = (byte)Convert.ToInt32(str.Substring(6 * idx + 3, 3));
                    m_stUseContent[idx].bEditable = m_stDefContent[m_stUseContent[idx].nDefIndex].bEditable; // Convert.ToInt32(str.Substring(7 * idx + 2 + 1, 1)) == 1 ? true : false;
                }
                //기타옵션 읽기
                regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\PageContent");
                str = Convert.ToString(regKey.GetValue("CModifyWorkSummaryDlg"));
                if (str.Equals("") == true)
                {
                    str = "100";
                }
                nPageContent = (byte)Int32.Parse(str);
                regKey.Close();

                regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\SameMerge Option");
                str = Convert.ToString(regKey.GetValue("CModifyWorkSummaryDlg"));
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
                    m_stUseContent[idx].bEditable = m_stDefContent[idx].bEditable;
                }
                nPageContent = 100; //페이지 구분 index(100: 구분없음)
                fSameMerge = 0; //Merge 사용 안함.
            }
        }

        private void RefreshListLayout()
        {
            lsvResult.Items.Clear();
            lsvResult.Columns.Clear();

            lsvResult.RemoveAllEditableCell();

            int nCol = 0;
            for (int idx = 0; idx < m_cntContent; idx++)
            {
                if (m_stUseContent[idx].nDefIndex == (byte)IDX.MODIFY_WORKSUMMARY_ID) colUserID = nCol;
                if (m_stUseContent[idx].nDefIndex == (byte)IDX.MODIFY_WORKSUMMARY_MODIFY) colModify = nCol;
                if (m_stUseContent[idx].fOutput != 0)
                {
                    ColumnHeader column = new ColumnHeader();
                    column.Text = m_stDefContent[m_stUseContent[idx].nDefIndex].strTitle;
                    column.TextAlign = HorizontalAlignment.Center;
                    //column.Width = m_stDefContent[m_stUseContent[idx].nDefIndex].nColSize;
                    column.Width = m_stUseContent[idx].nColSize;
                    column.Tag = m_stDefContent[m_stUseContent[idx].nDefIndex].nDefIndex;
                    lsvResult.Columns.Add(column);

                    if (m_stUseContent[idx].bEditable)
                        lsvResult.AddEditableCell(-1, nCol);
                    nCol++;
                }
            }

        }

        private void RefreshData()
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
        }

        //private bool LoadGridColumnWidth(string regValue)
        //{
        //    //COutputMealResultDlg

        //    string str = "";
        //    RegistryKey regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\Column Width");
        //    if (regKey != null)
        //    {
        //        str = Convert.ToString(regKey.GetValue("CModifyWorkSummaryDlg"));
        //    }

        //    int width;

        //    int nColCount = lsvResult.Columns.Count;
        //    for (int nCol = 0; nCol < nColCount; nCol++)
        //    {
        //        if (nCol * 4 < str.Length)
        //        {
        //            width = Int32.Parse(str.Substring(nCol * 4, 3));
        //            lsvResult.Columns[nCol].Width = width;
        //        }
        //        else
        //        {
        //            lsvResult.Columns[nCol].Width = 50;
        //        }
        //    }
        //    if (regKey != null)
        //        regKey.Close();

        //    return true;
        //}

        private string GetContentString(byte idx, WorkSummary ws)
        {
            string str = "";
            WorkUtil wUtil = new WorkUtil();
            switch (idx)
            {
                case (int)IDX.MODIFY_WORKSUMMARY_ID:
                    str = ws.uid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_NAME:
                    str = ws.name;
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_UNIQUE:
                    str = ws.unique;
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_OFFICE:
                    str = ws.nOffice;
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_POST:
                    str = ws.nPost;
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_STAFF:
                    str = ws.nStaff;
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_WORKTYPE:
                    str = ws.nWork;
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_PERIOD:
                    str = string.Format("{0}/{1}/{2} ~ {3}/{4}/{5}",
                        ws.period1.Substring(0, 4), ws.period1.Substring(4, 2), ws.period1.Substring(6, 2),
                        ws.period2.Substring(0, 4), ws.period2.Substring(4, 2), ws.period2.Substring(6, 2));
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_LATE:
                    str = wUtil.ConvHHMMfromMinute(ws.latetime);
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_LACK:
                    str = wUtil.ConvHHMMfromMinute(ws.lacktime);
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST1LATE:
                    str = wUtil.ConvHHMMfromMinute(ws.st1late);
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST1LACK:
                    str = wUtil.ConvHHMMfromMinute(ws.st1lack);
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST1TIME:
                    str = wUtil.ConvHHMMfromMinute(ws.st1time);
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST2LATE:
                    str = wUtil.ConvHHMMfromMinute(ws.st2late);
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST2LACK:
                    str = wUtil.ConvHHMMfromMinute(ws.st2lack);
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST2TIME:
                    str = wUtil.ConvHHMMfromMinute(ws.st2time);
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST3LATE:
                    str = wUtil.ConvHHMMfromMinute(ws.st3late);
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST3LACK:
                    str = wUtil.ConvHHMMfromMinute(ws.st3lack);
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST3TIME:
                    str = wUtil.ConvHHMMfromMinute(ws.st3time);
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST4LATE:
                    str = wUtil.ConvHHMMfromMinute(ws.st4late);
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST4LACK:
                    str = wUtil.ConvHHMMfromMinute(ws.st4lack);
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST4TIME:
                    str = wUtil.ConvHHMMfromMinute(ws.st4time);
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST5LATE:
                    str = wUtil.ConvHHMMfromMinute(ws.st5late);
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST5LACK:
                    str = wUtil.ConvHHMMfromMinute(ws.st5lack);
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST5TIME:
                    str = wUtil.ConvHHMMfromMinute(ws.st5time);
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST6LATE:
                    str = wUtil.ConvHHMMfromMinute(ws.st6late);
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST6LACK:
                    str = wUtil.ConvHHMMfromMinute(ws.st6lack);
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST6TIME:
                    str = wUtil.ConvHHMMfromMinute(ws.st6time);
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_MONEY:
                    {
                        string strFmt = string.Format("0:F{0}", SystemConfig.ServerConfig.TNA.moneyDigit); strFmt = "{" + strFmt; strFmt = strFmt + "}";
                        str = string.Format(strFmt, ws.paymoney);
                    } break;
                case (int)IDX.MODIFY_WORKSUMMARY_MODIFY:
                    if (ws.fmodify == 1) str = MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY);
                    else str = "";
                    break;
                case (int)IDX.MODIFY_WORKSUMMARY_REMARK:
                    str = ws.remark;
                    break;
                default:
                    str = "error"; //Error 표시
                    break;
            }
            return str;
        }

        bool AddQueryForModifyContent(int nRow, int nCol, ref string strQuery)
        {
            string strCol, strTemp;
            int tm;
            WorkUtil wUtil = new WorkUtil();

            strCol = lsvResult.Items[nRow].SubItems[nCol].Text;
            int nidx = Convert.ToInt32(lsvResult.Columns[nCol].Tag); // Index
            strTemp = "";
            switch (nidx)
            {
                case (int)IDX.MODIFY_WORKSUMMARY_LATE:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_LateTime = {0}", tm); break;
                case (int)IDX.MODIFY_WORKSUMMARY_LACK:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_LackTime = {0}", tm); break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST1LATE:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_ST1Late = {0}", tm); break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST1LACK:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_ST1Lack = {0}", tm); break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST1TIME:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_ST1Time = {0}", tm); break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST2LATE:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_ST2Late = {0}", tm); break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST2LACK:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_ST2Lack = {0}", tm); break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST2TIME:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_ST2Time = {0}", tm); break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST3LATE:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_ST3Late = {0}", tm); break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST3LACK:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_ST3Lack = {0}", tm); break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST3TIME:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_ST3Time = {0}", tm); break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST4LATE:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_ST4Late = {0}", tm); break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST4LACK:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_ST4Lack = {0}", tm); break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST4TIME:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_ST4Time = {0}", tm); break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST5LATE:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_ST5Late = {0}", tm); break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST5LACK:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_ST5Lack = {0}", tm); break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST5TIME:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_ST5Time = {0}", tm); break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST6LATE:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_ST6Late = {0}", tm); break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST6LACK:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_ST6Lack = {0}", tm); break;
                case (int)IDX.MODIFY_WORKSUMMARY_ST6TIME:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_ST6Time = {0}", tm); break;
                case (int)IDX.MODIFY_WORKSUMMARY_MONEY:
                    strTemp = string.Format(", D_PayMoney = {0}", Convert.ToDouble(strCol)); break;
                case (int)IDX.MODIFY_WORKSUMMARY_REMARK:
                    strTemp = string.Format(", C_Remark = '{0}'", strCol); break;
            }
            if (strTemp == "") return false;
            strQuery += strTemp;
            return true;
        }

        private void SaveUseOutputConfig()
        {
            string str = "";
            string strTemp = "";
            for (int idx = 0; idx < m_cntContent; idx++)
            {
                //strTemp = string.Format("{0:00}{1}{2}", m_stUseContent[idx].nDefIndex, m_stUseContent[idx].fOutput, m_stUseContent[idx].bEditable ? 1 : 0);
                strTemp = string.Format("{0:00}{1}{2:000}", m_stUseContent[idx].nDefIndex, m_stUseContent[idx].fOutput, m_stUseContent[idx].nColSize);
                str += strTemp;
            }

            RegistryKey regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\Column Width");
            if (regKey != null)
            {
                regKey.SetValue("CModifyWorkSummaryDlg", str);
                regKey.Close();
            }

            str = string.Format("{0}", nPageContent);
            regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\PageContent");
            if (regKey != null)
            {
                regKey.SetValue("CModifyWorkSummaryDlg", str);
                regKey.Close();
            }

            str = string.Format("{0}", fSameMerge);
            regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\SameMerge Option");
            if (regKey != null)
            {
                regKey.SetValue("CModifyWorkSummaryDlg", str);
                regKey.Close();
            }
        }




        enum IDX : int
        {
            MODIFY_WORKSUMMARY_ID = 0,
            MODIFY_WORKSUMMARY_NAME,
            MODIFY_WORKSUMMARY_UNIQUE,
            MODIFY_WORKSUMMARY_OFFICE,
            MODIFY_WORKSUMMARY_POST,
            MODIFY_WORKSUMMARY_STAFF,
            MODIFY_WORKSUMMARY_WORKTYPE,
            MODIFY_WORKSUMMARY_PERIOD,
            MODIFY_WORKSUMMARY_LATE,
            MODIFY_WORKSUMMARY_LACK,
            MODIFY_WORKSUMMARY_ST1LATE,
            MODIFY_WORKSUMMARY_ST1LACK,
            MODIFY_WORKSUMMARY_ST1TIME,
            MODIFY_WORKSUMMARY_ST2LATE,
            MODIFY_WORKSUMMARY_ST2LACK,
            MODIFY_WORKSUMMARY_ST2TIME,
            MODIFY_WORKSUMMARY_ST3LATE,
            MODIFY_WORKSUMMARY_ST3LACK,
            MODIFY_WORKSUMMARY_ST3TIME,
            MODIFY_WORKSUMMARY_ST4LATE,
            MODIFY_WORKSUMMARY_ST4LACK,
            MODIFY_WORKSUMMARY_ST4TIME,
            MODIFY_WORKSUMMARY_ST5LATE,
            MODIFY_WORKSUMMARY_ST5LACK,
            MODIFY_WORKSUMMARY_ST5TIME,
            MODIFY_WORKSUMMARY_ST6LATE,
            MODIFY_WORKSUMMARY_ST6LACK,
            MODIFY_WORKSUMMARY_ST6TIME,
            MODIFY_WORKSUMMARY_MONEY,
            MODIFY_WORKSUMMARY_MODIFY,
            MODIFY_WORKSUMMARY_REMARK
        }
    }


}

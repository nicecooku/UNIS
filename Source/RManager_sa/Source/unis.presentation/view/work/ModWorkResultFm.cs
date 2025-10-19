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
    public partial class ModWorkResultFm : BasicStyle3Fm
    {
        byte nPageContent; // 페이지 구분 Content Index(useContent 기준), 단 100은 구분없음
        byte fSameMerge;  // 동일내용 Merge (0:안함, 1:함)
        /// <summary>
        /// Column Count
        /// </summary>
        int m_cntContent = 0;
        stDefContent[] m_stDefContent = new stDefContent[100];
        stDefContent[] m_stUseContent = new stDefContent[100];

        int colUserID, colWorkDate, colModify;
        int colWorkIn, colWorkOut;

        string m_strLastSearchDate;

        public ModWorkResultFm()
        {
            InitializeComponent();

            this.Size = new System.Drawing.Size((int)(Global.MainFormSize.Width * 0.9), (int)(Global.MainFormSize.Height * 0.9));
        }

        private void ModWorkSummaryFm_Load(object sender, EventArgs e)
        {

            //레지스트리 
            //RegistryKey reg;
            //reg = Registry.CurrentUser.CreateSubKey("Software").CreateSubKey("UnionCommunity");
            //if (reg != null)
            //{
            //    reg.Close();
            //}

            CreateDefaultOutputConfig();
            LoadUseOutputConfig(); // 사용자 정의 옵션 읽음

            colUserID = colWorkDate = colModify = -1;
            colWorkIn = colWorkOut = -1;


            RefreshListLayout();

            RefreshData();

            //if (!LoadGridColumnWidth("CModifyWorkResultDlg"))
            //{
            //    btnReset.PerformClick();
            //}

            dtpStart.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
            dtpEnd.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);

            lsvResult.onTextChanged += lsvResult_onTextChanged;

            lblStatus.Text = "";
        }



        public override void InitControlText() // RefreshControls();
        {
            base.InitControlText();

            // Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY_WORK_RESULT);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_MODWORKRESULT);

            // Text 변경
            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH);
            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SAVE);
            btnSetting.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETTINGS);
            btnProcess.Text = MultiLanguage.GetText(MultiLanUnique.TDC_PROCESS);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            btnReset.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RESET_COLUMN2);

            grbPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SEARCH_PERIOD);

            lblBranch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            lblDept.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);

            rdbType0.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SEARCH_TYPE0);
            rdbType1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SEARCH_TYPE1);
        }

        public override void InitFont()
        {
            base.InitFont();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (dtpStart.Focused) { this.TopLevelControl.Focus(); dtpStart.Focus(); }
            if (dtpEnd.Focused) { this.TopLevelControl.Focus(); dtpEnd.Focus(); }

            if (dtpStart.Value > dtpEnd.Value)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERR_PERIOD));
                return;
            }

            if (Common.GetDiffDays(dtpStart.Value.ToString("yyyyMMdd"), dtpEnd.Value.ToString("yyyyMMdd")) > 31) // 기간 조회는 최대 한달치만 ==> 나중에 근태처리 및 수정시 제한이 필요함
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_BIG_PERIOD_31));
                return;
            }

            // 이전 자료 모두 삭제
            lsvResult.Items.Clear();
            lblStatus.Text = "";

            string str;
            // 조회 Query 문 작성
            string strQ = string.Format(" where C_WorkDate >= '{0}' and C_WorkDate <= '{1}'", dtpStart.Value.ToString("yyyyMMdd"), dtpEnd.Value.ToString("yyyyMMdd"));
            if (rdbType1.Checked) strQ += " and L_Complete = 0"; // 미완성 자료출력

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
            strQ += " order by L_UID, C_WorkDate";

            byte[] uid = new byte[4];
            byte[] name = new byte[SIZE.NAME + 1]; byte[] l_name = new byte[4];
            byte[] unique = new byte[SIZE.UNIQUEID + 1]; byte[] l_unique = new byte[4];
            byte[] cOffice = new byte[SIZE.OFFICE_CODE + 1]; byte[] l_cOffice = new byte[4];
            byte[] nOffice = new byte[SIZE.NAME + 1]; byte[] l_nOffice = new byte[4];
            byte[] cPost = new byte[SIZE.POST_CODE + 1]; byte[] l_cPost = new byte[4];
            byte[] nPost = new byte[SIZE.NAME + 1]; byte[] l_nPost = new byte[4];
            byte[] cStaff = new byte[SIZE.STAFF_CODE + 1]; byte[] l_cStaff = new byte[4];
            byte[] nStaff = new byte[SIZE.NAME + 1]; byte[] l_nStaff = new byte[4];
            byte[] workDate = new byte[SIZE.DATEONLY + 1]; byte[] l_workDate = new byte[4];
            byte[] cShift = new byte[SIZE.CODE2 + 1]; byte[] l_cShift = new byte[4];
            byte[] nShift = new byte[SIZE.NAME + 1]; byte[] l_nShift = new byte[4];
            byte[] complete = new byte[4]; // 근태처리 완성여부(0:완성, 1:미완성)
            byte[] workState = new byte[4];	// 근태 결과 상태(0:무시, 1:출근, 2:결근)
            byte[] multiRange = new byte[4]; // 다중 출퇴근 구간 적용(0:단일 출퇴근 적용, 1:다중 출퇴근 적용)
            byte[] intime = new byte[4], outtime = new byte[4]; // 둘다 -1: 결근, 하나만 -1:미완성, 둘다 -1 아니면 정상 처리(단 동일한 값은 미완성으로 봄)
            byte[] latetime = new byte[4], lacktime = new byte[4];
            byte[] wt1in = new byte[4], wt1out = new byte[4], wt1late = new byte[4], wt1lack = new byte[4], wt1time = new byte[4];
            byte[] wt2in = new byte[4], wt2out = new byte[4], wt2late = new byte[4], wt2lack = new byte[4], wt2time = new byte[4];
            byte[] wt3in = new byte[4], wt3out = new byte[4], wt3late = new byte[4], wt3lack = new byte[4], wt3time = new byte[4];
            byte[] wt4in = new byte[4], wt4out = new byte[4], wt4late = new byte[4], wt4lack = new byte[4], wt4time = new byte[4];
            byte[] wt5in = new byte[4], wt5out = new byte[4], wt5late = new byte[4], wt5lack = new byte[4], wt5time = new byte[4];
            byte[] wt6in = new byte[4], wt6out = new byte[4], wt6late = new byte[4], wt6lack = new byte[4], wt6time = new byte[4];
            byte[] paymoney = new byte[8];
            byte[] fmodify = new byte[4];
            byte[] remark = new byte[251]; byte[] l_remark = new byte[4];
            byte[] len = new byte[4];
            int longLen = 4;
            bool bResult = true;
            int nCol, nRow;

            byte retVal = SocketManager.UDBClient.dbFetchRead("wWorkResult", 51, strQ,
                "L_UID", UDBClient.DefColType.COL_LONG, uid, uid.Length, len,
                "C_Name", UDBClient.DefColType.COL_VCHAR, name, name.Length, l_name,
                "C_Unique", UDBClient.DefColType.COL_VCHAR, unique, unique.Length, l_unique,
                "C_OfficeCode", UDBClient.DefColType.COL_VCHAR, cOffice, cOffice.Length, l_cOffice,
                "C_OfficeName", UDBClient.DefColType.COL_VCHAR, nOffice, nOffice.Length, l_nOffice,
                "C_PostCode", UDBClient.DefColType.COL_VCHAR, cPost, cPost.Length, l_cPost,
                "C_PostName", UDBClient.DefColType.COL_VCHAR, nPost, nPost.Length, l_nPost,
                "C_StaffCode", UDBClient.DefColType.COL_VCHAR, cStaff, cStaff.Length, l_cStaff,
                "C_StaffName", UDBClient.DefColType.COL_VCHAR, nStaff, nStaff.Length, l_nStaff,
                "C_WorkDate", UDBClient.DefColType.COL_CHAR, workDate, workDate.Length, l_workDate,
                "C_ShiftCode", UDBClient.DefColType.COL_CHAR, cShift, cShift.Length, l_cShift,
                "C_ShiftName", UDBClient.DefColType.COL_VCHAR, nShift, nShift.Length, l_nShift,
                "L_WorkState", UDBClient.DefColType.COL_LONG, workState, longLen, len,
                "L_Complete", UDBClient.DefColType.COL_LONG, complete, longLen, len,
                "L_InTime", UDBClient.DefColType.COL_LONG, intime, longLen, len,
                "L_OutTime", UDBClient.DefColType.COL_LONG, outtime, longLen, len,
                "L_LateTime", UDBClient.DefColType.COL_LONG, latetime, longLen, len,
                "L_LackTime", UDBClient.DefColType.COL_LONG, lacktime, longLen, len,
                "L_WT1In", UDBClient.DefColType.COL_LONG, wt1in, longLen, len,
                "L_WT1Out", UDBClient.DefColType.COL_LONG, wt1out, longLen, len,
                "L_WT1Late", UDBClient.DefColType.COL_LONG, wt1late, longLen, len,
                "L_WT1Lack", UDBClient.DefColType.COL_LONG, wt1lack, longLen, len,
                "L_WT1Time", UDBClient.DefColType.COL_LONG, wt1time, longLen, len,
                "L_WT2In", UDBClient.DefColType.COL_LONG, wt2in, longLen, len,
                "L_WT2Out", UDBClient.DefColType.COL_LONG, wt2out, longLen, len,
                "L_WT2Late", UDBClient.DefColType.COL_LONG, wt2late, longLen, len,
                "L_WT2Lack", UDBClient.DefColType.COL_LONG, wt2lack, longLen, len,
                "L_WT2Time", UDBClient.DefColType.COL_LONG, wt2time, longLen, len,
                "L_WT3In", UDBClient.DefColType.COL_LONG, wt3in, longLen, len,
                "L_WT3Out", UDBClient.DefColType.COL_LONG, wt3out, longLen, len,
                "L_WT3Late", UDBClient.DefColType.COL_LONG, wt3late, longLen, len,
                "L_WT3Lack", UDBClient.DefColType.COL_LONG, wt3lack, longLen, len,
                "L_WT3Time", UDBClient.DefColType.COL_LONG, wt3time, longLen, len,
                "L_WT4In", UDBClient.DefColType.COL_LONG, wt4in, longLen, len,
                "L_WT4Out", UDBClient.DefColType.COL_LONG, wt4out, longLen, len,
                "L_WT4Late", UDBClient.DefColType.COL_LONG, wt4late, longLen, len,
                "L_WT4Lack", UDBClient.DefColType.COL_LONG, wt4lack, longLen, len,
                "L_WT4Time", UDBClient.DefColType.COL_LONG, wt4time, longLen, len,
                "L_WT5In", UDBClient.DefColType.COL_LONG, wt5in, longLen, len,
                "L_WT5Out", UDBClient.DefColType.COL_LONG, wt5out, longLen, len,
                "L_WT5Late", UDBClient.DefColType.COL_LONG, wt5late, longLen, len,
                "L_WT5Lack", UDBClient.DefColType.COL_LONG, wt5lack, longLen, len,
                "L_WT5Time", UDBClient.DefColType.COL_LONG, wt5time, longLen, len,
                "L_WT6In", UDBClient.DefColType.COL_LONG, wt6in, longLen, len,
                "L_WT6Out", UDBClient.DefColType.COL_LONG, wt6out, longLen, len,
                "L_WT6Late", UDBClient.DefColType.COL_LONG, wt6late, longLen, len,
                "L_WT6Lack", UDBClient.DefColType.COL_LONG, wt6lack, longLen, len,
                "L_WT6Time", UDBClient.DefColType.COL_LONG, wt6time, longLen, len,
                "D_PayMoney", UDBClient.DefColType.COL_DOUBLE, paymoney, 8, len,
                "L_Modify", UDBClient.DefColType.COL_LONG, fmodify, longLen, len,
                "C_Remark", UDBClient.DefColType.COL_VCHAR, remark, remark.Length, l_remark);
            while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                nRow = -1; // Insert Row(-1:삽입전)
                retVal = SocketManager.UDBClient.dbFetchGet();
                if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    WorkResult wr = new WorkResult();
                    wr.uid = BitConverter.ToInt32(uid, 0);
                    wr.name = Common.GetString(name, 0, BitConverter.ToInt32(l_name, 0));
                    wr.unique = Common.GetString(unique, 0, BitConverter.ToInt32(l_unique, 0));
                    wr.cOffice = Common.GetString(cOffice, 0, BitConverter.ToInt32(l_cOffice, 0));
                    wr.nOffice = Common.GetString(nOffice, 0, BitConverter.ToInt32(l_nOffice, 0));
                    wr.cPost = Common.GetString(cPost, 0, BitConverter.ToInt32(l_cPost, 0));
                    wr.nPost = Common.GetString(nPost, 0, BitConverter.ToInt32(l_nPost, 0));
                    wr.cStaff = Common.GetString(cStaff, 0, BitConverter.ToInt32(l_cStaff, 0));
                    wr.nStaff = Common.GetString(nStaff, 0, BitConverter.ToInt32(l_nStaff, 0));
                    wr.workDate = Common.GetString(workDate, 0, BitConverter.ToInt32(l_workDate, 0));
                    wr.cShift = Common.GetString(cShift, 0, BitConverter.ToInt32(l_cShift, 0));
                    wr.nShift = Common.GetString(nShift, 0, BitConverter.ToInt32(l_nShift, 0));

                    wr.complete = BitConverter.ToInt32(complete, 0);
                    wr.workState = BitConverter.ToInt32(workState, 0);
                    wr.multiRange = BitConverter.ToInt32(multiRange, 0);
                    wr.intime = BitConverter.ToInt32(intime, 0);
                    wr.outtime = BitConverter.ToInt32(outtime, 0);
                    wr.latetime = BitConverter.ToInt32(latetime, 0);
                    wr.lacktime = BitConverter.ToInt32(lacktime, 0);
                    wr.wtin[0] = BitConverter.ToInt32(wt1in, 0);
                    wr.wtout[0] = BitConverter.ToInt32(wt1out, 0);
                    wr.wtlate[0] = BitConverter.ToInt32(wt1late, 0);
                    wr.wtlack[0] = BitConverter.ToInt32(wt1lack, 0);
                    wr.wttime[0] = BitConverter.ToInt32(wt1time, 0);
                    wr.wtin[1] = BitConverter.ToInt32(wt2in, 0);
                    wr.wtout[1] = BitConverter.ToInt32(wt2out, 0);
                    wr.wtlate[1] = BitConverter.ToInt32(wt2late, 0);
                    wr.wtlack[1] = BitConverter.ToInt32(wt2lack, 0);
                    wr.wttime[1] = BitConverter.ToInt32(wt2time, 0);
                    wr.wtin[2] = BitConverter.ToInt32(wt3in, 0);
                    wr.wtout[2] = BitConverter.ToInt32(wt3out, 0);
                    wr.wtlate[2] = BitConverter.ToInt32(wt3late, 0);
                    wr.wtlack[2] = BitConverter.ToInt32(wt3lack, 0);
                    wr.wttime[2] = BitConverter.ToInt32(wt3time, 0);
                    wr.wtin[3] = BitConverter.ToInt32(wt4in, 0);
                    wr.wtout[3] = BitConverter.ToInt32(wt4out, 0);
                    wr.wtlate[3] = BitConverter.ToInt32(wt4late, 0);
                    wr.wtlack[3] = BitConverter.ToInt32(wt4lack, 0);
                    wr.wttime[3] = BitConverter.ToInt32(wt4time, 0);
                    wr.wtin[4] = BitConverter.ToInt32(wt5in, 0);
                    wr.wtout[4] = BitConverter.ToInt32(wt5out, 0);
                    wr.wtlate[4] = BitConverter.ToInt32(wt5late, 0);
                    wr.wtlack[4] = BitConverter.ToInt32(wt5lack, 0);
                    wr.wttime[4] = BitConverter.ToInt32(wt5time, 0);
                    wr.wtin[5] = BitConverter.ToInt32(wt6in, 0);
                    wr.wtout[5] = BitConverter.ToInt32(wt6out, 0);
                    wr.wtlate[5] = BitConverter.ToInt32(wt6late, 0);
                    wr.wtlack[5] = BitConverter.ToInt32(wt6lack, 0);
                    wr.wttime[5] = BitConverter.ToInt32(wt6time, 0);
                    wr.paymoney = BitConverter.ToDouble(paymoney, 0);
                    wr.fmodify = BitConverter.ToInt32(fmodify, 0);
                    wr.remark = Common.GetString(remark, 0, BitConverter.ToInt32(l_remark, 0));


                    nCol = 1;
                    ListViewItem lvi = null;
                    for (int idx = 0; idx < m_cntContent; idx++)
                    {
                        if (m_stUseContent[idx].fOutput == 0) continue;

                        str = GetContentString(m_stUseContent[idx].nDefIndex, wr);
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
                MessageBoxEx.Show("[FR:wWorkResult] Fail to get Work_Result.!!!");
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

                // 실제 자료 Update
                string sUserID, sWorkDate, strTemp;
                sUserID = lsvResult.Items[nRow].SubItems[colUserID].Text;
                strTemp = lsvResult.Items[nRow].SubItems[colWorkDate].Text;
                sWorkDate = string.Format("{0}{1}{2}", strTemp.Substring(0, 4), strTemp.Substring(5, 2), strTemp.Substring(8, 2));

                strQ = string.Format("update wWorkResult set L_Modify = 1 {0} where L_UID = {1} and C_WorkDate = '{2}'",
                    str, Convert.ToInt32(sUserID), sWorkDate);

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

                //hwang:20151207 => 인증기록 수정후 근태처리시 반영되도록 수정
                int nAccessTime = 0;
                int nFirstIdx = str.IndexOf("L_InTime");
                int nLastIdx = str.LastIndexOf(',');

                //출근시간 수정값 저장
                if (nFirstIdx >= 0)
                {
                    strQ = string.Format("delete from wTempWorkResult where C_WorkDate = '{0}' and L_UID = {1} and L_Mode = {2}", sWorkDate, int.Parse(sUserID), 1);  //출근데이터 삭제
                    retVal = SocketManager.UDBClient.dbExecuteQuery(strQ);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MessageBox.Show("wTempWorkResult InTime delete Fail!", sWorkDate);
                    }

                    //nAccessTime = int.Parse(str.Substring(nFirstIdx + 11, nLastIdx - nFirstIdx + 11));
                    nAccessTime = int.Parse(str.Substring(nFirstIdx + 11, 4));

                    strQ = string.Format("Insert into wTempWorkResult (C_WorkDate, L_UID, L_AccessTime, L_Mode) values('{0}', {1}, {2}, {3})", sWorkDate, int.Parse(sUserID), nAccessTime, 1);
                    retVal = SocketManager.UDBClient.dbExecuteQuery(strQ);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MessageBox.Show("wTempWorkResult InTime Insert Fail!");
                    }
                }

                //퇴근시간 수정값 저장
                nFirstIdx = str.IndexOf("L_OutTime");
                if (nFirstIdx >= 0)
                {
                    strQ = string.Format("delete from wTempWorkResult where C_WorkDate = '{0}' and L_UID = {1} and L_Mode = {2}", sWorkDate, int.Parse(sUserID), 2);    //퇴근데이터 삭제
                    retVal = SocketManager.UDBClient.dbExecuteQuery(strQ);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MessageBox.Show("wTempWorkResult OutTime delete Fail!", sWorkDate);
                    }

                    nAccessTime = int.Parse(str.Substring(nFirstIdx + 12));
                    strQ = string.Format("insert into wTempWorkResult (C_WorkDate, L_UID, L_AccessTime, L_Mode) values('{0}', {1}, {2}, {3})", sWorkDate, int.Parse(sUserID), nAccessTime, 2);  //퇴근
                    retVal = SocketManager.UDBClient.dbExecuteQuery(strQ);
                    if (retVal != (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        MessageBox.Show("wTempWorkResult OutTime Insert Fail!");
                    }
                }
                //~hwang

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

        private void btnProcess_Click(object sender, EventArgs e)
        {
            // 출퇴근 시간 수정된 기록에 대해서만 다시 근태처리함.
            // 근태 처리 프로세서 클레스 생성(필요 정보 전달)

            if (lsvResult.Items.Count == 0)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_NONE_SEARCH_RESULT));
                return;
            }
            if (dtpStart.Value > dtpEnd.Value)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERR_PERIOD));
                return;
            }

            if (Common.GetDiffDays(dtpStart.Value.ToString("yyyyMMdd"), dtpEnd.Value.ToString("yyyyMMdd")) > 31) // 기간 조회는 최대 한달치만 ==> 나중에 근태처리 및 수정시 제한이 필요함
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_BIG_PERIOD_31));
                return;
            }

            UWorkProc uwp = new UWorkProc();
            if (!uwp.SetProcResultEnv(dtpStart.Value.ToString("yyyyMMdd"), dtpEnd.Value.ToString("yyyyMMdd")))
            {
                MessageBoxEx.Show(uwp.LastErrorMessage);
                return;
            }

            bool bResult = true;
            EmployeeInfo ei;
            int inTime, outTime;
            string strCol, strUID, str;
            string strWorkDate;
            int nRow;
            int nEmpRow;
            int nCntRow = lsvResult.Items.Count;
            int nCntCol = lsvResult.Columns.Count;
            long nCodeLen;

            WorkUtil wUtil = new WorkUtil();


            // 수정된 레코드만 근태 재처리함(colUserID 값에 따라 0:미수정, 1:일반 수정, 2:출퇴근 수정)
            for (nRow = 0; nRow < nCntRow; nRow++)
            {
                //if(m_grList.GetItemData(nRow, colUserID) != 2) continue; // 출퇴근 수정없음
                if (lsvResult.Items[nRow].SubItems[colUserID].Tag == null || (int)lsvResult.Items[nRow].SubItems[colUserID].Tag != 2) continue; // 출퇴근 수정없음

                strCol = lsvResult.Items[nRow].SubItems[colWorkIn].Text;
                inTime = wUtil.ConvDHHMMtoMinute(strCol);
                strCol = lsvResult.Items[nRow].SubItems[colWorkOut].Text;
                outTime = wUtil.ConvDHHMMtoMinute(strCol);
                str = lsvResult.Items[nRow].SubItems[colWorkDate].Text;
                strWorkDate = string.Format("{0}{1}{2}", str.Substring(0, 4), str.Substring(5, 2), str.Substring(8, 2));

                // 근태 처리 위한 사원 정보 획득
                strUID = lsvResult.Items[nRow].SubItems[colUserID].Text;
                User usr = SystemConfig.UserInfo.GetUser(Convert.ToInt32(strUID));
                if (usr == null) // List 변경됬음 ==> Error 처리 후 계속
                {
                    lsvResult.Items[nRow].SubItems[colModify].Text = MultiLanguage.GetText(MultiLanUnique.TDC_PROC_NO);
                    lsvResult.Items[nRow].BackColor = Color.PaleVioletRed;
                    bResult = false;
                    lsvResult.Items[nRow].SubItems[colUserID].Tag = 0; // 미수정으로 전환 ==> 추후 재 처리 안함
                    continue;
                }
                ei = new EmployeeInfo();
                // 사원 기본 정보 얻기
                ei.uid = Convert.ToInt32(strUID);
                ei.name = usr.Name;
                ei.unique = usr.Unique;
                Employee emp = SystemConfig.EmployeeInfo.GetEmployee(usr.ID);
                // 사원 Office 정보얻기
                if (emp == null || string.IsNullOrEmpty(emp.Office))
                {
                    ei.cOffice = Global.NONE_DEFINED;
                    ei.nOffice = MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE);
                }
                else
                {
                    ei.cOffice = emp.Office;
                    ei.nOffice = SystemConfig.BranchInfo.GetCodeName(emp.Office).Name;
                }
                // 사원 Post 정보얻기
                if (emp == null || string.IsNullOrEmpty(emp.Post))
                {
                    ei.cPost = Global.NONE_DEFINED;
                    ei.nPost = MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE);
                }
                else
                {
                    ei.cPost = emp.Post;
                    ei.nPost = SystemConfig.DepartmentInfo.GetCodeName(emp.Post).Name;
                }
                // 사원 Staff 정보얻기
                if (emp == null || string.IsNullOrEmpty(emp.Staff))
                {
                    ei.cStaff = Global.NONE_DEFINED;
                    ei.nStaff = MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE);
                }
                else
                {
                    ei.cStaff = emp.Staff;
                    ei.nStaff = SystemConfig.StaffInfo.GetCodeName(emp.Staff).Name;
                }
                // 사원 근태코드 얻기
                if (emp == null || string.IsNullOrEmpty(emp.Work))
                {
                    ei.cWork = Global.NONE_DEFINED;
                    ei.nWork = MultiLanguage.GetText(MultiLanUnique.TDS_UNASSIGNED_CODE);
                }
                else
                {
                    ei.cWork = emp.Work;
                    ei.nWork = SystemConfig.WorkTypeInfo.GetCodeName(emp.Work).Name;
                }
                // 사원 시급 코드 얻기
                if (emp == null || string.IsNullOrEmpty(emp.Money))
                {
                    ei.cMoney = Global.NONE_DEFINED;
                }
                else
                {
                    ei.cMoney = emp.Money;
                }

                if (uwp.ProcWorkTimeForModify(ei, strWorkDate, inTime, outTime))
                {
                    // 항목 다시 읽어서 표시함
                    ReloadGridItem(nRow, ei.uid, strWorkDate);
                    lsvResult.Items[nRow].SubItems[colUserID].Tag = 0; // 저장까지 완료된것으로 처리 ==> 추후 처리 및 저장에서 제외
                }
                else
                {
                    MessageBoxEx.Show(uwp.LastErrorMessage);
                    lsvResult.Items[nRow].SubItems[colModify].Text = MultiLanguage.GetText(MultiLanUnique.TDC_PROC_NG);
                    lsvResult.Items[nRow].SubItems[colModify].BackColor = Color.PaleVioletRed;
                    bResult = false;
                }
            }

            if (bResult) // 작업 성공시 로컬 날짜 변경(로그온 관리범위가 전체이면 DB값도 변경)
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_DONE_PROCESS));
            }
            else
            {
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_FAIL_PROCESS));
            }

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
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 2; // 필수항목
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
            m_stDefContent[m_cntContent].fOutput = 2;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_DAYOFWEEK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_SHIFTNAME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_INTIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_OUTTIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_LATETIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_LACKTIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT1IN);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT1OUT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT1LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT1LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT1TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT2IN);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT2OUT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT2LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT2LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT2TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT3IN);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT3OUT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT3LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT3LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT3TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT4IN);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT4OUT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT4LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT4LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT4TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT5IN);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT5OUT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT5LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT5LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT5TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT6IN);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT6OUT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT6LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT6LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT6TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_MONEY);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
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
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_stDefContent[m_cntContent].bEditable = true;
            m_cntContent++;

        }

        private void LoadUseOutputConfig()
        {
            string str = "";
            RegistryKey regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\Column Width");
            if (regKey != null)
            {
                str = Convert.ToString(regKey.GetValue("CModifyWorkResultDlg"));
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
                    m_stUseContent[idx].bEditable = m_stDefContent[m_stUseContent[idx].nDefIndex].bEditable; // Convert.ToInt32(str.Substring(7 * idx + 6, 1)) == 1 ? true : false;
                }
                //기타옵션 읽기
                regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\PageContent");
                str = Convert.ToString(regKey.GetValue("CModifyWorkResultDlg"));
                if (str.Equals("") == true)
                {
                    str = "100";
                }
                nPageContent = (byte)Int32.Parse(str);
                regKey.Close();

                regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\SameMerge Option");
                str = Convert.ToString(regKey.GetValue("CModifyWorkResultDlg"));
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
                if (m_stUseContent[idx].nDefIndex == (byte)IDX.MODIFY_WORKRESULT_ID) colUserID = nCol;
                if (m_stUseContent[idx].nDefIndex == (byte)IDX.MODIFY_WORKRESULT_WORKDATE) colWorkDate = nCol;
                if (m_stUseContent[idx].nDefIndex == (byte)IDX.MODIFY_WORKRESULT_MODIFY) colModify = nCol;

                if (m_stUseContent[idx].nDefIndex == (byte)IDX.MODIFY_WORKRESULT_IN) colWorkIn = nCol;
                if (m_stUseContent[idx].nDefIndex == (byte)IDX.MODIFY_WORKRESULT_OUT) colWorkOut = nCol;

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
        //        str = Convert.ToString(regKey.GetValue("CModifyWorkResultDlg"));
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
        //    if (regKey != null)
        //        regKey.Close();

        //    return true;
        //}

        private string GetContentString(byte idx, WorkResult wr)
        {
            string str = "";
            WorkUtil wUtil = new WorkUtil();
            switch (idx)
            {
                case (int)IDX.MODIFY_WORKRESULT_ID:
                    str = wr.uid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                    break;
                case (int)IDX.MODIFY_WORKRESULT_NAME:
                    str = wr.name;
                    break;
                case (int)IDX.MODIFY_WORKRESULT_UNIQUE:
                    str = wr.unique;
                    break;
                case (int)IDX.MODIFY_WORKRESULT_OFFICE:
                    str = wr.nOffice;
                    break;
                case (int)IDX.MODIFY_WORKRESULT_POST:
                    str = wr.nPost;
                    break;
                case (int)IDX.MODIFY_WORKRESULT_STAFF:
                    str = wr.nStaff;
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WORKDATE:
                    str = string.Format("{0}-{1}-{2}", wr.workDate.Substring(0, 4), wr.workDate.Substring(4, 2), wr.workDate.Substring(6, 2));
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WEEKOFDAY:
                    //str = SystemConfig.yoil[Common.GetDayOfWeek(wr.workDate) - 1];
                    DateTime dt = new DateTime(Convert.ToInt32(wr.workDate.Substring(0, 4)), Convert.ToInt32(wr.workDate.Substring(4, 2)), Convert.ToInt32(wr.workDate.Substring(6, 2)));
                    str = SystemConfig.yoil[(int)dt.DayOfWeek];
                    break;
                case (int)IDX.MODIFY_WORKRESULT_SHIFT:
                    str = wr.nShift;
                    break;
                case (int)IDX.MODIFY_WORKRESULT_IN:
                    str = wUtil.ConvDHHMMfromMinute(wr.intime);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_OUT:
                    str = wUtil.ConvDHHMMfromMinute(wr.outtime);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_LATE:
                    str = wUtil.ConvHHMMfromMinute(wr.latetime);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_LACK:
                    str = wUtil.ConvHHMMfromMinute(wr.lacktime);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT1IN:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtin[0]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT1OUT:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtout[0]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT1LATE:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlate[0]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT1LACK:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlack[0]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT1TIME:
                    str = wUtil.ConvHHMMfromMinute(wr.wttime[0]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT2IN:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtin[1]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT2OUT:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtout[1]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT2LATE:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlate[1]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT2LACK:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlack[1]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT2TIME:
                    str = wUtil.ConvHHMMfromMinute(wr.wttime[1]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT3IN:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtin[2]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT3OUT:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtout[2]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT3LATE:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlate[2]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT3LACK:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlack[2]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT3TIME:
                    str = wUtil.ConvHHMMfromMinute(wr.wttime[2]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT4IN:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtin[3]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT4OUT:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtout[3]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT4LATE:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlate[3]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT4LACK:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlack[3]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT4TIME:
                    str = wUtil.ConvHHMMfromMinute(wr.wttime[3]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT5IN:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtin[4]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT5OUT:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtout[4]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT5LATE:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlate[4]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT5LACK:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlack[4]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT5TIME:
                    str = wUtil.ConvHHMMfromMinute(wr.wttime[4]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT6IN:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtin[5]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT6OUT:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtout[5]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT6LATE:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlate[5]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT6LACK:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlack[5]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_WT6TIME:
                    str = wUtil.ConvHHMMfromMinute(wr.wttime[5]);
                    break;
                case (int)IDX.MODIFY_WORKRESULT_MONEY:
                    {
                        string strFmt = string.Format("0:F{0}", SystemConfig.ServerConfig.TNA.moneyDigit); strFmt = "{" + strFmt; strFmt = strFmt + "}";
                        str = string.Format(strFmt, wr.paymoney);
                    } break;
                case (int)IDX.MODIFY_WORKRESULT_MODIFY:
                    if (wr.fmodify == 1) str = MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY);
                    else str = "";
                    break;
                case (int)IDX.MODIFY_WORKRESULT_REMARK:
                    str = wr.remark;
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
                case (int)IDX.MODIFY_WORKRESULT_IN:
                    if ((tm = wUtil.ConvDHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_InTime = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_OUT:
                    if ((tm = wUtil.ConvDHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_OutTime = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_LATE:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_LateTime = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_LACK:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_LackTime = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT1IN:
                    if ((tm = wUtil.ConvDHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT1In = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT1OUT:
                    if ((tm = wUtil.ConvDHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT1Out = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT1LATE:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT1Late = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT1LACK:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT1Lack = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT1TIME:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT1Time = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT2IN:
                    if ((tm = wUtil.ConvDHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT2In = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT2OUT:
                    if ((tm = wUtil.ConvDHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT2Out = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT2LATE:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT2Late = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT2LACK:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT2Lack = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT2TIME:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT2Time = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT3IN:
                    if ((tm = wUtil.ConvDHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT3In = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT3OUT:
                    if ((tm = wUtil.ConvDHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT3Out = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT3LATE:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT3Late = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT3LACK:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT3Lack = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT3TIME:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT3Time = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT4IN:
                    if ((tm = wUtil.ConvDHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT4In = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT4OUT:
                    if ((tm = wUtil.ConvDHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT4Out = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT4LATE:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT4Late = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT4LACK:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT4Lack = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT4TIME:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT4Time = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT5IN:
                    if ((tm = wUtil.ConvDHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT5In = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT5OUT:
                    if ((tm = wUtil.ConvDHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT5Out = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT5LATE:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT5Late = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT5LACK:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT5Lack = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT5TIME:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT5Time = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT6IN:
                    if ((tm = wUtil.ConvDHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT6In = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT6OUT:
                    if ((tm = wUtil.ConvDHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT6Out = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT6LATE:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT6Late = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT6LACK:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT6Lack = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_WT6TIME:
                    if ((tm = wUtil.ConvHHMMtoMinute(strCol)) >= 0) strTemp = string.Format(", L_WT6Time = {0}", tm); break;
                case (int)IDX.MODIFY_WORKRESULT_MONEY:
                    //strTemp= string.Format(", D_PayMoney = %f", atof(strCol)); break;
                    strTemp = string.Format(", D_PayMoney = {0}", Convert.ToDouble(strCol)); break;
                case (int)IDX.MODIFY_WORKRESULT_REMARK:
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
                regKey.SetValue("CModifyWorkResultDlg", str);
                regKey.Close();
            }

            str = string.Format("{0}", nPageContent);
            regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\PageContent");
            regKey.SetValue("CModifyWorkResultDlg", str);
            regKey.Close();

            str = string.Format("{0}", fSameMerge);
            regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\SameMerge Option");
            regKey.SetValue("CModifyWorkResultDlg", str);
            regKey.Close();
        }

        void lsvResult_onTextChanged(int row, int col, string txt)
        {
            if (colUserID >= 0)
            {
                if ((colWorkIn > 0 && col == colWorkIn) || (colWorkOut > 0 && col == colWorkOut)) // 출퇴근시간 변경
                {
                    lsvResult.Items[row].SubItems[colUserID].Tag = 2; // 첫 칼럼에 수정 플레그 처리
                }
            }
        }


        private bool ReloadGridItem(int nRow, int uid, string strDate)
        {

            string str;
            // 조회 Query 문 작성
            string strQ = string.Format(" where L_UID = {0} and C_WorkDate = '{1}'", uid, strDate);

            int nCol;
            int longLen = 4;
            bool bResult = true;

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
            byte[] d_cWork = new byte[SIZE.CODE4 + 1]; byte[] l_cWork = new byte[4];
            byte[] d_nWork = new byte[SIZE.NAME + 1]; byte[] l_nWork = new byte[4];
            byte[] d_period1 = new byte[SIZE.DATEONLY + 1]; byte[] l_period1 = new byte[4];
            byte[] d_period2 = new byte[SIZE.DATEONLY + 1]; byte[] l_period2 = new byte[4];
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

            byte[] len = new byte[4];

            byte retVal = SocketManager.UDBClient.dbRecordRead("wWorkResult", 51, strQ,
                            "L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, len,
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
                            "L_WT1In", UDBClient.DefColType.COL_LONG, d_wt1in, longLen, len,
                            "L_WT1Out", UDBClient.DefColType.COL_LONG, d_wt1out, longLen, len,
                            "L_WT1Late", UDBClient.DefColType.COL_LONG, d_wt1late, longLen, len,
                            "L_WT1Lack", UDBClient.DefColType.COL_LONG, d_wt1lack, longLen, len,
                            "L_WT1Time", UDBClient.DefColType.COL_LONG, d_wt1time, longLen, len,
                            "L_WT2In", UDBClient.DefColType.COL_LONG, d_wt2in, longLen, len,
                            "L_WT2Out", UDBClient.DefColType.COL_LONG, d_wt2out, longLen, len,
                            "L_WT2Late", UDBClient.DefColType.COL_LONG, d_wt2late, longLen, len,
                            "L_WT2Lack", UDBClient.DefColType.COL_LONG, d_wt2lack, longLen, len,
                            "L_WT2Time", UDBClient.DefColType.COL_LONG, d_wt2time, longLen, len,
                            "L_WT3In", UDBClient.DefColType.COL_LONG, d_wt3in, longLen, len,
                            "L_WT3Out", UDBClient.DefColType.COL_LONG, d_wt3out, longLen, len,
                            "L_WT3Late", UDBClient.DefColType.COL_LONG, d_wt3late, longLen, len,
                            "L_WT3Lack", UDBClient.DefColType.COL_LONG, d_wt3lack, longLen, len,
                            "L_WT3Time", UDBClient.DefColType.COL_LONG, d_wt3time, longLen, len,
                            "L_WT4In", UDBClient.DefColType.COL_LONG, d_wt4in, longLen, len,
                            "L_WT4Out", UDBClient.DefColType.COL_LONG, d_wt4out, longLen, len,
                            "L_WT4Late", UDBClient.DefColType.COL_LONG, d_wt4late, longLen, len,
                            "L_WT4Lack", UDBClient.DefColType.COL_LONG, d_wt4lack, longLen, len,
                            "L_WT4Time", UDBClient.DefColType.COL_LONG, d_wt4time, longLen, len,
                            "L_WT5In", UDBClient.DefColType.COL_LONG, d_wt5in, longLen, len,
                            "L_WT5Out", UDBClient.DefColType.COL_LONG, d_wt5out, longLen, len,
                            "L_WT5Late", UDBClient.DefColType.COL_LONG, d_wt5late, longLen, len,
                            "L_WT5Lack", UDBClient.DefColType.COL_LONG, d_wt5lack, longLen, len,
                            "L_WT5Time", UDBClient.DefColType.COL_LONG, d_wt5time, longLen, len,
                            "L_WT6In", UDBClient.DefColType.COL_LONG, d_wt6in, longLen, len,
                            "L_WT6Out", UDBClient.DefColType.COL_LONG, d_wt6out, longLen, len,
                            "L_WT6Late", UDBClient.DefColType.COL_LONG, d_wt6late, longLen, len,
                            "L_WT6Lack", UDBClient.DefColType.COL_LONG, d_wt6lack, longLen, len,
                            "L_WT6Time", UDBClient.DefColType.COL_LONG, d_wt6time, longLen, len,
                            "D_PayMoney", UDBClient.DefColType.COL_DOUBLE, d_paymoney, 8, len,
                            "L_Modify", UDBClient.DefColType.COL_LONG, d_fmodify, longLen, len,
                            "C_Remark", UDBClient.DefColType.COL_VCHAR, d_remark, d_remark.Length, l_remark);
            if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
            {
                WorkResult wr = new WorkResult();
                wr.uid = BitConverter.ToInt32(d_uid, 0);
                wr.name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                wr.unique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                wr.cOffice = Common.GetString(d_cOffice, 0, BitConverter.ToInt32(l_cOffice, 0));
                wr.nOffice = Common.GetString(d_nOffice, 0, BitConverter.ToInt32(l_nOffice, 0));
                wr.cPost = Common.GetString(d_cPost, 0, BitConverter.ToInt32(l_cPost, 0));
                wr.nPost = Common.GetString(d_nPost, 0, BitConverter.ToInt32(l_nPost, 0));
                wr.cStaff = Common.GetString(d_cStaff, 0, BitConverter.ToInt32(l_cStaff, 0));
                wr.nStaff = Common.GetString(d_nStaff, 0, BitConverter.ToInt32(l_nStaff, 0));
                wr.workDate = Common.GetString(d_workDate, 0, BitConverter.ToInt32(l_workDate, 0));
                wr.cShift = Common.GetString(d_cShift, 0, BitConverter.ToInt32(l_cShift, 0));
                wr.nShift = Common.GetString(d_nShift, 0, BitConverter.ToInt32(l_nShift, 0));
                wr.complete = BitConverter.ToInt32(d_complete, 0);
                wr.intime = BitConverter.ToInt32(d_intime, 0);
                wr.outtime = BitConverter.ToInt32(d_outtime, 0);
                wr.latetime = BitConverter.ToInt32(d_latetime, 0);
                wr.lacktime = BitConverter.ToInt32(d_lacktime, 0);
                wr.wtin[0] = BitConverter.ToInt32(d_wt1in, 0); wr.wtout[0] = BitConverter.ToInt32(d_wt1out, 0); wr.wtlate[0] = BitConverter.ToInt32(d_wt1late, 0); wr.wtlack[0] = BitConverter.ToInt32(d_wt1lack, 0); wr.wttime[0] = BitConverter.ToInt32(d_wt1time, 0);
                wr.wtin[1] = BitConverter.ToInt32(d_wt2in, 0); wr.wtout[1] = BitConverter.ToInt32(d_wt2out, 0); wr.wtlate[1] = BitConverter.ToInt32(d_wt2late, 0); wr.wtlack[1] = BitConverter.ToInt32(d_wt2lack, 0); wr.wttime[1] = BitConverter.ToInt32(d_wt2time, 0);
                wr.wtin[2] = BitConverter.ToInt32(d_wt3in, 0); wr.wtout[2] = BitConverter.ToInt32(d_wt3out, 0); wr.wtlate[2] = BitConverter.ToInt32(d_wt3late, 0); wr.wtlack[2] = BitConverter.ToInt32(d_wt3lack, 0); wr.wttime[2] = BitConverter.ToInt32(d_wt3time, 0);
                wr.wtin[3] = BitConverter.ToInt32(d_wt4in, 0); wr.wtout[3] = BitConverter.ToInt32(d_wt4out, 0); wr.wtlate[3] = BitConverter.ToInt32(d_wt4late, 0); wr.wtlack[3] = BitConverter.ToInt32(d_wt4lack, 0); wr.wttime[3] = BitConverter.ToInt32(d_wt4time, 0);
                wr.wtin[4] = BitConverter.ToInt32(d_wt5in, 0); wr.wtout[4] = BitConverter.ToInt32(d_wt5out, 0); wr.wtlate[4] = BitConverter.ToInt32(d_wt5late, 0); wr.wtlack[4] = BitConverter.ToInt32(d_wt5lack, 0); wr.wttime[4] = BitConverter.ToInt32(d_wt5time, 0);
                wr.wtin[5] = BitConverter.ToInt32(d_wt6in, 0); wr.wtout[5] = BitConverter.ToInt32(d_wt6out, 0); wr.wtlate[5] = BitConverter.ToInt32(d_wt6late, 0); wr.wtlack[5] = BitConverter.ToInt32(d_wt6lack, 0); wr.wttime[5] = BitConverter.ToInt32(d_wt6time, 0);
                wr.paymoney = BitConverter.ToDouble(d_paymoney, 0);
                wr.fmodify = BitConverter.ToInt32(d_fmodify, 0);
                wr.remark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));

                nCol = 0;
                for (int idx = 0; idx < m_cntContent; idx++)
                {
                    if (m_stUseContent[idx].fOutput == 0) continue; // 표시안하는 아이템 ==> 통과
                    str = GetContentString(m_stUseContent[idx].nDefIndex, wr);
                    lsvResult.Items[nRow].SubItems[nCol].Text = str;
                    lsvResult.Items[nRow].SubItems[nCol].BackColor = Color.PaleVioletRed;
                    nCol++;
                }
            }
            else if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
            {
                MessageBoxEx.Show("[R:wWorkResult] Fail to get Work_Result for process.!!!");
                bResult = false;
            }
            return bResult;
        }


        enum IDX : int
        {
            MODIFY_WORKRESULT_ID = 0,
            MODIFY_WORKRESULT_NAME,
            MODIFY_WORKRESULT_UNIQUE,
            MODIFY_WORKRESULT_OFFICE,
            MODIFY_WORKRESULT_POST,
            MODIFY_WORKRESULT_STAFF,
            MODIFY_WORKRESULT_WORKDATE,
            MODIFY_WORKRESULT_WEEKOFDAY,
            MODIFY_WORKRESULT_SHIFT,
            MODIFY_WORKRESULT_IN,
            MODIFY_WORKRESULT_OUT,
            MODIFY_WORKRESULT_LATE,
            MODIFY_WORKRESULT_LACK,
            MODIFY_WORKRESULT_WT1IN,
            MODIFY_WORKRESULT_WT1OUT,
            MODIFY_WORKRESULT_WT1LATE,
            MODIFY_WORKRESULT_WT1LACK,
            MODIFY_WORKRESULT_WT1TIME,
            MODIFY_WORKRESULT_WT2IN,
            MODIFY_WORKRESULT_WT2OUT,
            MODIFY_WORKRESULT_WT2LATE,
            MODIFY_WORKRESULT_WT2LACK,
            MODIFY_WORKRESULT_WT2TIME,
            MODIFY_WORKRESULT_WT3IN,
            MODIFY_WORKRESULT_WT3OUT,
            MODIFY_WORKRESULT_WT3LATE,
            MODIFY_WORKRESULT_WT3LACK,
            MODIFY_WORKRESULT_WT3TIME,
            MODIFY_WORKRESULT_WT4IN,
            MODIFY_WORKRESULT_WT4OUT,
            MODIFY_WORKRESULT_WT4LATE,
            MODIFY_WORKRESULT_WT4LACK,
            MODIFY_WORKRESULT_WT4TIME,
            MODIFY_WORKRESULT_WT5IN,
            MODIFY_WORKRESULT_WT5OUT,
            MODIFY_WORKRESULT_WT5LATE,
            MODIFY_WORKRESULT_WT5LACK,
            MODIFY_WORKRESULT_WT5TIME,
            MODIFY_WORKRESULT_WT6IN,
            MODIFY_WORKRESULT_WT6OUT,
            MODIFY_WORKRESULT_WT6LATE,
            MODIFY_WORKRESULT_WT6LACK,
            MODIFY_WORKRESULT_WT6TIME,
            MODIFY_WORKRESULT_MONEY,
            MODIFY_WORKRESULT_MODIFY,
            MODIFY_WORKRESULT_REMARK
        }



    }


}

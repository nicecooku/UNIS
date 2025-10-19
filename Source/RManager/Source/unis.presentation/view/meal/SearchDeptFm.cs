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
using Microsoft.Win32;
using System.Collections;
using unis.common.file_IO;
using System.IO;
using System.Runtime.InteropServices;

namespace unis.presentation.view.meal
{
    public partial class SearchDeptFm : BasicStyle3Fm
    {
        /// <summary>
        /// Column Count
        /// </summary>
        int m_cntContent = 0;

        private class OUTPUT_MEALRESULT
        {
            public string sOffice;
            public string sPost;
            public string sDate;
            public int nBreakfastCnt;
            public int nBreakfastAmt;
            public int nLunchCnt;
            public int nLunchAmt;
            public int nDinnerCnt;
            public int nDinnerAmt;
            public int nLatesnackCnt;
            public int nLatesnackAmt;
            public int nSnackCnt;
            public int nSnackAmt;
            public int nTotalCnt;
            public int nTotalAmt;
        }

        enum IDX
        {
            OUTPUT_MEALRESULT_OFFICE = 0,
            OUTPUT_MEALRESULT_POST,
            OUTPUT_MEALRESULT_DATE,
            OUTPUT_MEALRESULT_BREAKFAST_CNT,
            OUTPUT_MEALRESULT_BREAKFAST_AMT,
            OUTPUT_MEALRESULT_LUNCH_CNT,
            OUTPUT_MEALRESULT_LUNCH_AMT,
            OUTPUT_MEALRESULT_DINNER_CNT,
            OUTPUT_MEALRESULT_DINNER_AMT,
            OUTPUT_MEALRESULT_LATESNACK_CNT,
            OUTPUT_MEALRESULT_LATESNACK_AMT,
            OUTPUT_MEALRESULT_SNACK_CNT,
            OUTPUT_MEALRESULT_SNACK_AMT,
            OUTPUT_MEALRESULT_TOTAL_CNT,
            OUTPUT_MEALRESULT_TOTAL_AMT
        }

        stDefContent[] m_stDefContent = new stDefContent[100];
        stDefContent[] m_stUseContent = new stDefContent[100];

        /// <summary>
        /// 페이지 구분 Content Index(useContent 기준), 단 100은 구분없음
        /// </summary>
        byte nPageContent;
        /// <summary>
        /// 동일내용 Merge (0:안함, 1:함)
        /// </summary>
        byte fSameMerge;

        public SearchDeptFm()
        {
            InitializeComponent();
            //InitControlText();
            this.Size = new System.Drawing.Size((int)(Global.MainFormSize.Width * 0.9), (int)(Global.MainFormSize.Height * 0.9));

            //레지스트리 
            try
            {
                RegistryKey regKey;
                regKey = Registry.CurrentUser.CreateSubKey("Software").CreateSubKey("UnionCommunity");
                if (regKey != null)
                {
                    regKey.Close();
                }
            }
            catch { }

            CreateDefaultOutputConfig();
            LoadUseOutputConfig();
            RefreshListLayout();
            RefreshData();

            //if (!LoadGridColumnWidth("COutputMealResultDlg"))
            //{
            //    btnReset.PerformClick();
            //}

            lblStatus.Text = "";
        }

        public override void InitControlText()
        {
            base.InitControlText();

            //Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_POST);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_MEAL_OUTDEPARTMENT);

            //Text 변경
            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH);
            btnFileSave.Text = MultiLanguage.GetText(MultiLanUnique.TDM_FILESAVE);
            btnPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT);
            btnConfig.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETTINGS);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            btnReset.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RESET_COLUMN2);
            lbOffice.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            lbPost.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);

            gbPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SEARCH_PERIOD);

            mnuPreview.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT_PREVIEW);
            mnuPageSetup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_PAPER);
            mnuPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT);

            dtStart.CustomFormat = MultiLanguage.GetText(MultiLanUnique.TDF_SET_DTYYMMDD1);
            dtEnd.CustomFormat = MultiLanguage.GetText(MultiLanUnique.TDF_SET_DTYYMMDD1);

            dtStart.Value = dtEnd.Value = DateTime.Now;
        }

        public override void InitFont()
        {
            base.InitFont();

            btnSearch.Font = Font;
            btnConfig.Font = Font;
            btnFileSave.Font = Font;
            btnPrint.Font = Font;
            btnClose.Font = Font;

        }

        private void btnConfig_Click(object sender, EventArgs e)
        {
            SetConfigFm setConfigFm = new SetConfigFm();
            //setConfigFm.InitData();
            setConfigFm.m_nCntContent = m_cntContent;
            setConfigFm.m_stDefContent = m_stDefContent;
            setConfigFm.m_stUseContent = m_stUseContent;
            setConfigFm.m_nPageContent = nPageContent;
            setConfigFm.m_fSameMerge = fSameMerge;
            //setConfigFm.InitView();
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

        private void CreateDefaultOutputConfig()
        {
            m_cntContent = 0;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 100;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 100;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_DATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 100;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_BREAKFAST_COUNT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_BREAKFAST_AMOUNT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LUNCH_COUNT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LUNCH_AMOUNT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_DINNER_COUNT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_DINNER_AMOUNT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LATESNACK_COUNT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LATESNACK_AMOUNT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_SNACK_COUNT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_SNACK_AMOUNT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_TOTAL_COUNT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_TOTAL_AMOUNT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
        }

        private void LoadUseOutputConfig()
        {
            string str = "";
            RegistryKey regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\Column Width");
            if (regKey != null)
            {
                str = Convert.ToString(regKey.GetValue("COutputMealResultDlg"));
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
                str = Convert.ToString(regKey.GetValue("COutputMealResultDlg"));
                if (str.Equals("") == true)
                {
                    str = "100";
                }
                nPageContent = (byte)Int32.Parse(str);
                regKey.Close();

                regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\SameMerge Option");
                str = Convert.ToString(regKey.GetValue("COutputMealResultDlg"));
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

            int nCol = 0;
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
                    nCol++;
                }
            }
        }


        private void RefreshData()
        {
            string str = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL2));

            if (SystemConfig.LogonInfo.auth.mgrScope == 2)   //사업장/부서 관리자 일경우  전체 검색 막기
            {
                cbOffice.Items.Add(str);
                cbPost.Items.Add(str);
            }

            str = "";
            // 권한에 따른 소속정보 리스트 작업
            if (SystemConfig.LogonInfo.auth.mgrScope == 0) // 부서 관리자 ==> 사업장 정보변경 안됨
            {
                cbOffice.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(Global.NONE_DEFINED)));
                cbOffice.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice)));
                cbOffice.SelectedIndex = 0;
                cbOffice.Enabled = false;

                cbPost.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(Global.NONE_DEFINED)));
                cbPost.Items.Add(Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(SystemConfig.LogonInfo.cPost)));

                cbPost.SelectedIndex = 1;
            }
            else if (SystemConfig.LogonInfo.auth.mgrScope == 1) // 사업장 관리자
            {
                // 자기사업장 & 미지정만 표시
                cbOffice.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(Global.NONE_DEFINED)));
                cbOffice.Items.Add(Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice)));
                cbOffice.SelectedIndex = 1;

                foreach (CodeName cn in SystemConfig.DepartmentInfo.GetCodeNames())
                {
                    cbPost.Items.Add(Common.GetCodeNameString(cn));
                }
                cbPost.SelectedText = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice));

            }
            else // 전체 관리자
            {
                //str = string.Format("0000 : {0}", MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL2));
                //cbOffice.Items.Add(str);
                CodeName[] cnArr = SystemConfig.BranchInfo.GetCodeNames().ToArray();
                for (int i = 0; i < cnArr.Length; i++)
                {
                    cbOffice.Items.Add(Common.GetCodeNameString(cnArr[i]));
                }
                cbOffice.SelectedText = Common.GetCodeNameString(SystemConfig.BranchInfo.GetCodeName(SystemConfig.LogonInfo.cOffice));

                cbOffice.SelectedIndex = 0;

                //str = string.Format("0000 : {0}", MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL2));
                //cbPost.Items.Add(str);
                cnArr = SystemConfig.DepartmentInfo.GetCodeNames().ToArray();
                for (int j = 0; j < cnArr.Length; j++)
                {
                    cbPost.Items.Add(Common.GetCodeNameString(cnArr[j]));
                }
                cbPost.SelectedText = Common.GetCodeNameString(SystemConfig.DepartmentInfo.GetCodeName(SystemConfig.LogonInfo.cPost));

                cbPost.SelectedIndex = 0;
            }

        }

        //private bool LoadGridColumnWidth(string regValue)
        //{
        //    //COutputMealResultDlg

        //    RegistryKey regKey;
        //    string str = "";
        //    try
        //    {
        //        regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\Column Width");
        //        if (regKey != null)
        //        {
        //            str = Convert.ToString(regKey.GetValue("COutputMealResultDlg"));
        //        }
        //    }
        //    catch { return false; }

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
        
        private void SaveUseOutputConfig()
        {
            string str = "";
            string strTemp = "";
            for (int idx = 0; idx < m_cntContent; idx++)
            {
                //strTemp = string.Format("{0:00}{1}", m_stUseContent[idx].nDefIndex, m_stUseContent[idx].fOutput);
                strTemp = string.Format("{0:00}{1}{2:000}", m_stUseContent[idx].nDefIndex, m_stUseContent[idx].fOutput, m_stUseContent[idx].nColSize);
                str += strTemp;
            }

            RegistryKey regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\Column Width");
            if (regKey != null)
            {
                regKey.SetValue("COutputMealResultDlg", str);
                regKey.Close();
            }

            str = string.Format("{0}", nPageContent);
            regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\PageContent");
            regKey.SetValue("COutputMealResultDlg", str);
            regKey.Close();

            str = string.Format("{0}", fSameMerge);
            regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\SameMerge Option");
            regKey.SetValue("COutputMealResultDlg", str);
            regKey.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (dtStart.Value > dtEnd.Value)
            {
                dtStart.Focus();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERR_PERIOD));
                return;
            }

            byte[] d_office = new byte[SIZE.OFFICE_CODE];
            byte[] l_office = new byte[4];

            byte[] d_post = new byte[SIZE.POST_CODE];
            byte[] l_post = new byte[4];

            byte[] d_date = new byte[8 + 1];
            byte[] l_date = new byte[4];

            byte[] d_mealtype = new byte[4];
            byte[] l_mealtype = new byte[4];

            byte[] d_mealpay = new byte[4];
            byte[] l_mealpay = new byte[4];

            byte[] d_mealcount = new byte[4];
            byte[] l_mealcount = new byte[4];

            string strPeriod1, strPeriod2;
            strPeriod1 = dtStart.Text;
            strPeriod1 = strPeriod1.Replace("/", "");

            strPeriod2 = dtEnd.Text;
            strPeriod2 = strPeriod2.Replace("/", "");


            if (Int32.Parse(strPeriod1) > Int32.Parse(strPeriod2))
            {
                dtStart.Focus();
                MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_ERR_PERIOD));
                return;
            }

            lsvResult.Items.Clear();
            lblStatus.Text = "";

            string strQ;
            strQ = string.Format(" where a.C_Date = b.C_Date AND a.C_Time = b.C_Time ");
            strQ += string.Format(" AND a.L_Tid = b.L_Tid and a.L_UID = b.L_UID ");
            strQ += string.Format(" AND a.L_Result = 0 ");
            strQ += string.Format(" AND b.C_StatsDate between '{0}' and '{1}' ", strPeriod1, strPeriod2);

            //사업장
            if (cbOffice.SelectedIndex != 0)
            {
                //if (cbOffice.Text.Substring(0, 4).CompareTo("0000") > 0)
                //{
                strQ += string.Format(" AND a.C_Office = '{0}' ", cbOffice.Text.Substring(0, Common.GetCodeSize(cbOffice.Text)));
                //}
            }
            else 
            {
                if(SystemConfig.LogonInfo.auth.mgrScope == 1)
                {
                    strQ += string.Format(" AND (a.C_Office = '{0}' or a.C_Office = '{1}') ", cbOffice.Text.Substring(0, Common.GetCodeSize(cbOffice.Text)), Global.NONE_DEFINED);
                }
            }
            //부서
            if (cbPost.SelectedIndex != 0)
            {
                //if (cbPost.Text.Substring(0, 4).CompareTo("0000") > 0)
                //{
                strQ += string.Format(" AND a.C_Post = '{0}' ", cbPost.Text.Substring(0, Common.GetCodeSize(cbPost.Text)));
                //}
            }
            else 
            {
                if(SystemConfig.LogonInfo.auth.mgrScope == 0)
                {
                    //strQ += string.Format(" AND (a.C_Post = '{0}' or a.C_Post = '{1}') ", cbPost.Text.Substring(0, Common.GetCodeSize(cbPost.Text)), Global.NONE_DEFINED);
                    strQ += string.Format(" AND (a.C_Post = '{0}') ", cbPost.Text.Substring(0, Common.GetCodeSize(cbPost.Text)));
                }
            }

            strQ += string.Format(" Group by a.C_Office, a.C_Post, b.C_StatsDate, b.L_MealType ");
            strQ += string.Format(" Order by a.C_Office, a.C_Post, b.C_StatsDate, b.L_MealType ");

            List<OUTPUT_MEALRESULT> listMealResult = new List<OUTPUT_MEALRESULT>();

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead(" tEnter a, tMealEnter b ", 6, strQ,
                "a.C_Office", UDBClient.DefColType.COL_CHAR, d_office, d_office.Length, l_office,
                "a.C_Post", UDBClient.DefColType.COL_CHAR, d_post, d_post.Length, l_post,
                "b.C_StatsDate", UDBClient.DefColType.COL_CHAR, d_date, d_date.Length, l_date,
                "b.L_MealType", UDBClient.DefColType.COL_LONG, d_mealtype, d_mealtype.Length, l_mealtype,
                "SUM(b.L_MealPay)", UDBClient.DefColType.COL_LONG, d_mealpay, d_mealpay.Length, l_mealpay,
                "SUM(b.L_MealCount)", UDBClient.DefColType.COL_LONG, d_mealcount, d_mealcount.Length, l_mealcount);

                string strOffice, strPost, strDate;
                string sTempOffice = "";
                string sTempPost = "";
                string sTempDate = "";
                OUTPUT_MEALRESULT pMealResult = new OUTPUT_MEALRESULT();
                OUTPUT_MEALRESULT pTotResult = new OUTPUT_MEALRESULT();
                OUTPUT_MEALRESULT pAllTotResult = new OUTPUT_MEALRESULT();

                //int nAllocTotCount = 0;
                //int nAllocAllTotCount = 0;
                //int nAllocMealCount = 0;


                int nRow = 0;//, nCol = 0;
                int nMealType = 0;
                int nMealCount = 0;
                int nMealPay = 0;
                //int nTempUid = -1;


                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    strOffice = "";
                    strPost = "";
                    strDate = "";

                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strOffice = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));
                        strPost = Common.GetString(d_post, 0, BitConverter.ToInt32(l_post, 0));
                        strDate = Common.GetString(d_date, 0, BitConverter.ToInt32(l_date, 0));

                        nMealType = BitConverter.ToInt32(d_mealtype, 0);
                        nMealCount = BitConverter.ToInt32(d_mealcount, 0);
                        nMealPay = BitConverter.ToInt32(d_mealpay, 0);

                        if (sTempOffice == strOffice && sTempPost == strPost && sTempDate == strDate)
                        {
                            SetMealInfo(ref pMealResult, nMealType, nMealCount, nMealPay);
                        }
                        else
                        {
                            if (nRow != 0)
                            {
                                listMealResult.Add(pMealResult);

                                AddResult(ref pTotResult, ref pMealResult);
                                AddResult(ref pAllTotResult, ref pMealResult);

                                if (sTempOffice != strOffice || sTempPost != strPost)
                                {
                                    listMealResult.Add(pTotResult);

                                    //한줄 띄우기                                
                                    pTotResult = new OUTPUT_MEALRESULT();
                                    listMealResult.Add(pTotResult);
                                    //합계
                                    pTotResult = new OUTPUT_MEALRESULT();
                                    pTotResult.sPost = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_TOTAL);
                                }
                            }
                            else
                            {
                                //합계
                                pTotResult = new OUTPUT_MEALRESULT();
                                pTotResult.sPost = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_TOTAL);

                                //총합계
                                pAllTotResult = new OUTPUT_MEALRESULT();
                                pAllTotResult.sPost = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_ALL_TOTAL);
                            }
                            pMealResult = new OUTPUT_MEALRESULT();

                            sTempOffice = strOffice;
                            sTempPost = strPost;
                            sTempDate = strDate;

                            GetOfficeName(strOffice, ref pMealResult.sOffice);
                            GetDepartmentName(strPost, ref pMealResult.sPost);
                            pMealResult.sDate = strDate;

                            SetMealInfo(ref pMealResult, nMealType, nMealCount, nMealPay);
                            nRow++;
                        }
                    }
                }

                if (nRow > 0)   //마지막 Row 저장
                {
                    listMealResult.Add(pMealResult);

                    AddResult(ref pTotResult, ref pMealResult);
                    AddResult(ref pAllTotResult, ref pMealResult);

                    listMealResult.Add(pTotResult);

                    //한줄 띄우기                
                    pTotResult = new OUTPUT_MEALRESULT();
                    listMealResult.Add(pTotResult);
                    //총합계
                    listMealResult.Add(pAllTotResult);
                }

                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    //Error
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            string str = "";
            int nCount = listMealResult.Count;

            for (int i = 0; i < nCount; i++)
            {
                if ((listMealResult[i].sOffice == null || listMealResult[i].sOffice.Length == 0) && (listMealResult[i].sPost == null || listMealResult[i].sPost.Length == 0))
                {
                    ListViewItem lvi_empty = new ListViewItem();
                    for (int idx = 0; idx < m_cntContent; idx++)
                    {
                        lvi_empty.SubItems.Add("");
                    }
                    lsvResult.Items.Add(lvi_empty);
                    continue;
                }

                ListViewItem lvi_valid = null;
                for (int idx = 0; idx < m_cntContent; idx++)
                {
                    if (m_stUseContent[idx].fOutput == 0)
                        continue;

                    str = GetContentString(m_stUseContent[idx].nDefIndex, listMealResult[i]);
                    if (lvi_valid == null)
                        lvi_valid = new ListViewItem(str);
                    else
                        lvi_valid.SubItems.Add(str);
                }
                lsvResult.Items.Add(lvi_valid);

                //if ((listMealResult[i].sOffice == null || listMealResult[i].sOffice.Length == 0) && (listMealResult[i].sPost == null || listMealResult[i].sPost.Length == 0))
                //{
                //    ListViewItem lvi_empty = new ListViewItem();
                //    for (int idx = 0; idx < m_cntContent; idx++)
                //    {
                //        lvi_empty.SubItems.Add("");
                //    }

                //    lsvResult.Items.Add(lvi_empty);
                //    continue;
                //}         

                //ListViewItem lvi2 = new ListViewItem("");
                //for (int idx = 1; idx < m_cntContent; idx++)
                //{
                //    lvi2.SubItems.Add("");
                //}
                //lsvResult.Items.Add(lvi2);

                //for (int idx = 0; idx < m_cntContent; idx++)
                //{
                //    if (m_stUseContent[idx].fOutput == 0)
                //    {
                //        continue;
                //    }
                //    str = GetContentString(m_stUseContent[idx].nDefIndex, listMealResult[i]);
                //    lsvResult.Items[i].SubItems[idx].Text = str;
                //}

            }

            lblStatus.Text = string.Format("{0} : {1}", MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_SEARCH), lsvResult.Items.Count);
        }

        private void SetMealInfo(ref OUTPUT_MEALRESULT pMealResult, int nMealType, int nMealCount, int nMealAmount)
        {
            switch (nMealType)
            {
                case 0:
                    pMealResult.nBreakfastCnt = nMealCount;
                    pMealResult.nBreakfastAmt = nMealAmount;
                    break;
                case 1:
                    pMealResult.nLunchCnt = nMealCount;
                    pMealResult.nLunchAmt = nMealAmount;
                    break;
                case 2:
                    pMealResult.nDinnerCnt = nMealCount;
                    pMealResult.nDinnerAmt = nMealAmount;
                    break;
                case 3:
                    pMealResult.nLatesnackCnt = nMealCount;
                    pMealResult.nLatesnackAmt = nMealAmount;
                    break;
                case 4:
                    //=================================
                    // '+=' 되어있어 '=' 로 변경
                    // 180123 otk
                    //=================================
                    pMealResult.nSnackCnt = nMealCount;
                    pMealResult.nSnackAmt = nMealAmount;
                    //=================================
                    break;
            }

            pMealResult.nTotalCnt += nMealCount;
            pMealResult.nTotalAmt += nMealAmount;
        }

        private void AddResult(ref OUTPUT_MEALRESULT pDest, ref OUTPUT_MEALRESULT pSrc)
        {
            pDest.nBreakfastCnt += pSrc.nBreakfastCnt;
            pDest.nBreakfastAmt += pSrc.nBreakfastAmt;
            pDest.nLunchCnt += pSrc.nLunchCnt;
            pDest.nLunchAmt += pSrc.nLunchAmt;
            pDest.nDinnerCnt += pSrc.nDinnerCnt;
            pDest.nDinnerAmt += pSrc.nDinnerAmt;
            pDest.nLatesnackCnt += pSrc.nLatesnackCnt;
            pDest.nLatesnackAmt += pSrc.nLatesnackAmt;
            pDest.nSnackCnt += pSrc.nSnackCnt;
            pDest.nSnackAmt += pSrc.nSnackAmt;
            pDest.nTotalCnt += pSrc.nTotalCnt;
            pDest.nTotalAmt += pSrc.nTotalAmt;
        }

        private void GetOfficeName(string pOfficeCode, ref string pOfficeName)
        {
            CodeName[] cnArr = SystemConfig.BranchInfo.GetCodeNames().ToArray();
            for (int i = 0; i < cnArr.Length; i++)
            {
                if (cnArr[i].Code.Equals(pOfficeCode))
                {
                    pOfficeName = cnArr[i].Name;
                    break;
                }
            }
        }

        private void GetDepartmentName(string pPostCode, ref string pPostName)
        {
            CodeName[] cnArr = SystemConfig.DepartmentInfo.GetCodeNames().ToArray();
            for (int i = 0; i < cnArr.Length; i++)
            {
                if (cnArr[i].Code.Equals(pPostCode))
                {
                    pPostName = cnArr[i].Name;
                    break;
                }
            }
        }

        private string GetContentString(byte idx, OUTPUT_MEALRESULT pMealResult)
        {
            string str = "";

            switch (idx)
            {
                case (int)IDX.OUTPUT_MEALRESULT_OFFICE:
                    str = string.Format("{0}", pMealResult.sOffice);
                    break;
                case (int)IDX.OUTPUT_MEALRESULT_POST:
                    str = string.Format("{0}", pMealResult.sPost);
                    break;
                case (int)IDX.OUTPUT_MEALRESULT_DATE:
                    if (pMealResult.sDate != null && pMealResult.sDate.Length == 8)
                    {
                        string strDate = pMealResult.sDate;
                        str = string.Format("{0}-{1}-{2}", strDate.Substring(0, 4),
                                                           strDate.Substring(4, 2),
                                                           strDate.Substring(6, 2));
                    }
                    break;
                case (int)IDX.OUTPUT_MEALRESULT_BREAKFAST_CNT:
                    str = string.Format("{0}", pMealResult.nBreakfastCnt);
                    break;
                case (int)IDX.OUTPUT_MEALRESULT_BREAKFAST_AMT:
                    str = string.Format("{0}", pMealResult.nBreakfastAmt);
                    break;
                case (int)IDX.OUTPUT_MEALRESULT_LUNCH_CNT:
                    str = string.Format("{0}", pMealResult.nLunchCnt);
                    break;
                case (int)IDX.OUTPUT_MEALRESULT_LUNCH_AMT:
                    str = string.Format("{0}", pMealResult.nLunchAmt);
                    break;
                case (int)IDX.OUTPUT_MEALRESULT_DINNER_CNT:
                    str = string.Format("{0}", pMealResult.nDinnerCnt);
                    break;
                case (int)IDX.OUTPUT_MEALRESULT_DINNER_AMT:
                    str = string.Format("{0}", pMealResult.nDinnerAmt);
                    break;
                case (int)IDX.OUTPUT_MEALRESULT_LATESNACK_CNT:
                    str = string.Format("{0}", pMealResult.nLatesnackCnt);
                    break;
                case (int)IDX.OUTPUT_MEALRESULT_LATESNACK_AMT:
                    str = string.Format("{0}", pMealResult.nLatesnackAmt);
                    break;
                case (int)IDX.OUTPUT_MEALRESULT_SNACK_CNT:
                    str = string.Format("{0}", pMealResult.nSnackCnt);
                    break;
                case (int)IDX.OUTPUT_MEALRESULT_SNACK_AMT:
                    str = string.Format("{0}", pMealResult.nSnackAmt);
                    break;
                case (int)IDX.OUTPUT_MEALRESULT_TOTAL_CNT:
                    str = string.Format("{0}", pMealResult.nTotalCnt);
                    break;
                case (int)IDX.OUTPUT_MEALRESULT_TOTAL_AMT:
                    str = string.Format("{0}", pMealResult.nTotalAmt);
                    break;
            }
            return str;
        }

        private int GetDiffDays(string start, string end)
        {
            return 0;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            int nCol = 0;
            for (int idx = 0; idx < m_cntContent; idx++)
            {
                if (m_stUseContent[idx].fOutput != 0)
                {
                    lsvResult.Columns[nCol].Width = m_stDefContent[m_stUseContent[idx].nDefIndex].nColSize;
                    nCol++;
                }
            }
        }

        private void btnFileSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text Files (*.csv) |*.csv";
            sfd.FileName = string.Format("OUTPUT_MEALRESULT_{0}.csv", DateTime.Now.ToString("yyyyMMdd"));

            if (sfd.ShowDialog(this) == DialogResult.Cancel) return;

            if (sfd.FileName.EndsWith("csv") == false) MessageBoxEx.Show(MultiLanguage.GetText(MultiLanUnique.TDS_MISMATCH_FILE_FORMAT));

            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            lsvResult.SaveTextFile(sfd.FileName);
            //string strData = "";
            //for (int i = 0; i < lsvResult.Items.Count; i++)
            //{
            //    for (int j = 0; j < lsvResult.Columns.Count; j++)
            //    {
            //        strData += lsvResult.Items[i].SubItems[j].Text + ",";
            //    }
            //    strData += "\r";

            //    WaitDialog.Message( string.Format("{0}/{1}", i, lsvResult.Items.Count);
            //}
            //FileManager fileMgr = new FileManager();
            //fileMgr.Write(sfd.FileName, strData, FileMode.CreateNew);
            WaitDialog.Close();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            ctmPrint.Show(btnPrint, new Point());
            //lsvResult.Print(MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_POST));
        }

        private void mnuPreview_Click(object sender, EventArgs e)
        {
            lsvResult.Preview(MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_POST));
        }

        private void mnuPageSetup_Click(object sender, EventArgs e)
        {
            lsvResult.PageSetup();
        }

        private void mnuPrint_Click(object sender, EventArgs e)
        {
            lsvResult.Print(MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_POST));
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SearchDeptFm_Move(object sender, EventArgs e)
        {
            Global.ParentDlgPoint = PointToScreen(this.Location);
        }

        private void SearchDeptFm_Resize(object sender, EventArgs e)
        {
            Global.ParentDlgSize = this.Size;
        }
    }
}

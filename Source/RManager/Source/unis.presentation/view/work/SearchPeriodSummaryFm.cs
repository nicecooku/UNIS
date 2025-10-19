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
    public partial class SearchPeriodSummaryFm : BasicStyle3Fm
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


        public SearchPeriodSummaryFm()
        {
            InitializeComponent();
            
            this.Size = new System.Drawing.Size((int)(Global.MainFormSize.Width * 0.9), (int)(Global.MainFormSize.Height * 0.9));

            InitControlText();

            cbbWeek.Items.Add("1");
            cbbWeek.Items.Add("2");
            cbbWeek.Items.Add("3");
            cbbWeek.Items.Add("4");
            cbbWeek.Items.Add("5");

            if (SystemConfig.ServerConfig.TNA.sumPeriodType == 0)
            {
                lblWeek.Enabled = false;
                cbbWeek.Enabled = false;
            }
            else
            {
                lblWeek.Enabled = true;
                cbbWeek.Enabled = true;
            }

            CreateDefaultOutputConfig();
            LoadUseOutputConfig();
            RefreshListLayout();
            RefreshData();

            //if (!LoadGridColumnWidth("COutputPeriodSummaryDlg"))
            //{
            //    btnReset.PerformClick();
            //}

            string strDate = SystemConfig.ServerConfig.TNA.wLastSumDate;
            int yyyy = Convert.ToInt32(strDate.Substring(0, 4));
            int mm = Convert.ToInt32(strDate.Substring(4, 2));
            int dd = Convert.ToInt32(strDate.Substring(6, 2));
            dtpStart.Value = new DateTime(yyyy, mm, dd);

            if (SystemConfig.ServerConfig.TNA.sumPeriodType != 0) // 1주단위 집계
            {
                cbbWeek.SelectedIndex = SystemConfig.ServerConfig.TNA.wLastSumWeek;
            }
        }

        public override void InitControlText()
        {
            base.InitControlText();

            //Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERIOD_SUMMARY);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_OUTPERIOD_SUMMARY);

            //Text 변경
            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH);
            btnSave.Text = MultiLanguage.GetText(MultiLanUnique.TDM_FILESAVE);
            btnPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT);
            btnSet.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETTINGS);
            btnReset.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RESET_COLUMN2);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDC_CLOSE);
            lblBranch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            lblDept.Text = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
            lblWeek.Text = MultiLanguage.GetText(MultiLanUnique.TDC_WEEK);

            grbPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SUMMARY_DATE);
            //dtpStart.CustomFormat = MultiLanguage.GetText(MultiLanUnique.TDF_SET_DTYYMMDD1);
            //dtpEnd.CustomFormat = MultiLanguage.GetText(MultiLanUnique.TDF_SET_DTYYMMDD1);

            ctmPreview.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT_PREVIEW);
            ctmPageSetup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_PAPER);
            ctmPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT);
        }

        public override void InitFont()
        {
            base.InitFont();

            btnSearch.Font = Font;
            btnPrint.Font = Font;
            btnSave.Font = Font;
            btnSet.Font = Font;
            btnClose.Font = Font;
        }

        private void CreateDefaultOutputConfig()
        {
            m_cntContent = 0;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 100;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 100;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 100;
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
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WORKNAME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_SUM_PERIOD);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 130;
            m_stDefContent[m_cntContent].fOutput = 1;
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
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT1LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT1LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT1TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT2LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT2LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT2TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT3LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT3LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT3TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 60;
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
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT5LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 1;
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
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_REMARK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 40;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;

        }

        private void LoadUseOutputConfig()
        {
            try
            {
                string str = "";
                RegistryKey regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\Column Width");
                if (regKey != null)
                {
                    str = Convert.ToString(regKey.GetValue("COutputPeriodSummaryDlg"));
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
                    str = Convert.ToString(regKey.GetValue("COutputPeriodSummaryDlg"));
                    if (str.Equals("") == true)
                    {
                        str = "100";
                    }
                    nPageContent = (byte)Int32.Parse(str);
                    regKey.Close();

                    regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\SameMerge Option");
                    str = Convert.ToString(regKey.GetValue("COutputPeriodSummaryDlg"));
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
            catch(Exception ex)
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
        //    string str = null;
        //    try
        //    {
        //        RegistryKey regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\Column Width");
        //        if (regKey != null)
        //        {
        //            str = Convert.ToString(regKey.GetValue("COutputPeriodSummaryDlg"));
        //            regKey.Close();
        //        }
        //    }
        //    catch { }

        //    int width;

        //    int nColCount = lsvResult.Columns.Count;
        //    for (int nCol = 0; nCol < nColCount; nCol++)
        //    {
        //        if (!string.IsNullOrEmpty(str) && nCol * 3 < str.Length)
        //        {
        //            //width = Int32.Parse(str.Substring(nCol * 6, 3));
        //            width = Convert.ToInt32(str.Substring(6 * nCol + 3, 3));                    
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

            // 이전 자료 모두 삭제
            lsvResult.Items.Clear();
            lblStatus.Text = "";

            string str, strQ;
            // 조회 Query 문 작성            
            //string strQ = string.Format(" where C_WorkDate >= '{0}' and C_WorkDate <= '{1}'", strPeriod1, strPeriod2);
            //if (rdbType1.Checked)
            //    strQ += " and L_Complete = 0 "; // 미완성 자료출력

            if (SystemConfig.ServerConfig.TNA.sumPeriodType == 1 || SystemConfig.ServerConfig.TNA.sumPeriodType == 2) // 주간
            {
                str = string.Format("{0:d4}{1:d2}9{2:d1}", dtpStart.Value.Year, dtpStart.Value.Month, cbbWeek.SelectedIndex + 1);
            }
            else // 월간집계
            {
                str = string.Format("{0:d4}{1:d2}99", dtpStart.Value.Year, dtpStart.Value.Month);
            }
            strQ = string.Format(" where C_SumDate = '{0}'", str);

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
            byte retVal = SocketManager.UDBClient.dbGetRecordCount("wWorkSummary", strQ, ref nTotalCount);

            // 출력 순서 정의
            strQ += " order by L_UID";
            
            WaitDialog.Show(true);
            WaitDialog.Message(Global.strProcessing);

            byte[] len = new byte[4];
            int longLen = 4;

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
            byte[] d_cWork = new byte[SIZE.CODE4 + 1]; byte[] l_cWork = new byte[4];
            byte[] d_nWork = new byte[SIZE.NAME + 1]; byte[] l_nWork = new byte[4];
            byte[] d_period1 = new byte[SIZE.DATEONLY + 1]; byte[] l_period1 = new byte[4];
            byte[] d_period2 = new byte[SIZE.DATEONLY + 1]; byte[] l_period2 = new byte[4];
            byte[] d_multiRange = new byte[4]; // 다중 출퇴근 구간 적용(0:단일 출퇴근 적용, 1:다중 출퇴근 적용)
            byte[] d_intime = new byte[4], d_outtime = new byte[4]; // 둘다 -1: 결근, 하나만 -1:미완성, 둘다 -1 아니면 정상 처리(단 동일한 값은 미완성으로 봄)
            byte[] d_latetime = new byte[4], d_lacktime = new byte[4];
            byte[] d_st1late = new byte[4], d_st1lack = new byte[4], d_st1time = new byte[4];
            byte[] d_st2late = new byte[4], d_st2lack = new byte[4], d_st2time = new byte[4];
            byte[] d_st3late = new byte[4], d_st3lack = new byte[4], d_st3time = new byte[4];
            byte[] d_st4late = new byte[4], d_st4lack = new byte[4], d_st4time = new byte[4];
            byte[] d_st5late = new byte[4], d_st5lack = new byte[4], d_st5time = new byte[4];
            byte[] d_st6late = new byte[4], d_st6lack = new byte[4], d_st6time = new byte[4];

            byte[] d_paymoney = new byte[8];
            byte[] d_fmodify = new byte[4];
            byte[] d_remark = new byte[251]; byte[] l_remark = new byte[4];

            int nIdx = 0;
            try
            {
                 retVal = SocketManager.UDBClient.dbFetchRead("wWorkSummary", 36, strQ,
                            "L_UID", UDBClient.DefColType.COL_LONG, d_uid, longLen, len,
                            "C_Name", UDBClient.DefColType.COL_VCHAR, d_name, d_name.Length, l_name,
                            "C_Unique", UDBClient.DefColType.COL_VCHAR, d_unique, d_unique.Length, l_unique,
                            "C_OfficeCode", UDBClient.DefColType.COL_VCHAR, d_cOffice, d_cOffice.Length, l_cOffice,
                            "C_OfficeName", UDBClient.DefColType.COL_VCHAR, d_nOffice, d_nOffice.Length, l_nOffice,
                            "C_PostCode", UDBClient.DefColType.COL_VCHAR, d_cPost, d_cPost.Length, l_cPost,
                            "C_PostName", UDBClient.DefColType.COL_VCHAR, d_nPost, d_nPost.Length, l_nPost,
                            "C_StaffCode", UDBClient.DefColType.COL_VCHAR, d_cStaff, d_cStaff.Length, l_cStaff,
                            "C_StaffName", UDBClient.DefColType.COL_VCHAR, d_nStaff, d_nStaff.Length, l_nStaff,
                    //"C_WorkDate", UDBClient.DefColType.COL_CHAR, d_workDate, d_workDate.Length, l_workDate,
                    //"C_ShiftCode", UDBClient.DefColType.COL_CHAR, d_cShift, d_cShift.Length, l_cShift,
                    //"C_ShiftName", UDBClient.DefColType.COL_VCHAR, d_nShift, d_nShift.Length, l_nShift,
                    //"L_WorkState", UDBClient.DefColType.COL_LONG, d_workState, longLen, len,
                            "C_WorkCode", UDBClient.DefColType.COL_VCHAR, d_cWork, d_cWork.Length, l_cWork,
                            "C_WorkName", UDBClient.DefColType.COL_VCHAR, d_nWork, d_nWork.Length, l_nWork,
                            "C_Period1", UDBClient.DefColType.COL_CHAR, d_period1, d_period1.Length, l_period1,
                            "C_Period2", UDBClient.DefColType.COL_CHAR, d_period2, d_period2.Length, l_period2,
                            "L_LateTime", UDBClient.DefColType.COL_LONG, d_latetime, longLen, len,
                            "L_LackTime", UDBClient.DefColType.COL_LONG, d_lacktime, longLen, len,
                            "L_ST1Late", UDBClient.DefColType.COL_LONG, d_st1late, longLen, len,
                            "L_ST1Lack", UDBClient.DefColType.COL_LONG, d_st1lack, longLen, len,
                            "L_ST1Time", UDBClient.DefColType.COL_LONG, d_st1time, longLen, len,
                            "L_ST2Late", UDBClient.DefColType.COL_LONG, d_st2late, longLen, len,
                            "L_ST2Lack", UDBClient.DefColType.COL_LONG, d_st2lack, longLen, len,
                            "L_ST2Time", UDBClient.DefColType.COL_LONG, d_st2time, longLen, len,
                            "L_ST3Late", UDBClient.DefColType.COL_LONG, d_st3late, longLen, len,
                            "L_ST3Lack", UDBClient.DefColType.COL_LONG, d_st3lack, longLen, len,
                            "L_ST3Time", UDBClient.DefColType.COL_LONG, d_st3time, longLen, len,
                            "L_ST4Late", UDBClient.DefColType.COL_LONG, d_st4late, longLen, len,
                            "L_ST4Lack", UDBClient.DefColType.COL_LONG, d_st4lack, longLen, len,
                            "L_ST4Time", UDBClient.DefColType.COL_LONG, d_st4time, longLen, len,
                            "L_ST5Late", UDBClient.DefColType.COL_LONG, d_st5late, longLen, len,
                            "L_ST5Lack", UDBClient.DefColType.COL_LONG, d_st5lack, longLen, len,
                            "L_ST5Time", UDBClient.DefColType.COL_LONG, d_st5time, longLen, len,
                            "L_ST6Late", UDBClient.DefColType.COL_LONG, d_st6late, longLen, len,
                            "L_ST6Lack", UDBClient.DefColType.COL_LONG, d_st6lack, longLen, len,
                            "L_ST6Time", UDBClient.DefColType.COL_LONG, d_st6time, longLen, len,
                            "D_PayMoney", UDBClient.DefColType.COL_DOUBLE, d_paymoney, sizeof(double), len,
                            "L_Modify", UDBClient.DefColType.COL_LONG, d_fmodify, longLen, len,
                            "C_Remark", UDBClient.DefColType.COL_VCHAR, d_remark, d_remark.Length, l_remark
                             );
                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    retVal = SocketManager.UDBClient.dbFetchGet();

                    WorkSummary ws = new WorkSummary();
                    ws.uid = BitConverter.ToInt32(d_uid, 0);
                    ws.name = Common.GetString(d_name, 0, BitConverter.ToInt32(l_name, 0));
                    ws.unique = Common.GetString(d_unique, 0, BitConverter.ToInt32(l_unique, 0));
                    ws.cOffice = Common.GetString(d_cOffice, 0, BitConverter.ToInt32(l_cOffice, 0));
                    ws.nOffice = Common.GetString(d_nOffice, 0, BitConverter.ToInt32(l_nOffice, 0));
                    ws.cPost = Common.GetString(d_cPost, 0, BitConverter.ToInt32(l_cPost, 0));
                    ws.nPost = Common.GetString(d_nPost, 0, BitConverter.ToInt32(l_nPost, 0));
                    ws.cStaff = Common.GetString(d_cStaff, 0, BitConverter.ToInt32(l_cStaff, 0));
                    ws.nStaff = Common.GetString(d_nStaff, 0, BitConverter.ToInt32(l_nStaff, 0));
                    ws.nWork = Common.GetString(d_nWork, 0, BitConverter.ToInt32(l_nWork, 0));
                    ws.cWork = Common.GetString(d_cWork, 0, BitConverter.ToInt32(l_cWork, 0));
                    ws.period1 = Common.GetString(d_period1, 0, BitConverter.ToInt32(l_period1, 0));
                    ws.period2 = Common.GetString(d_period2, 0, BitConverter.ToInt32(l_period2, 0));
                    ws.latetime = BitConverter.ToInt32(d_latetime, 0);
                    ws.lacktime = BitConverter.ToInt32(d_lacktime, 0);
                    ws.st1late = BitConverter.ToInt32(d_st1late, 0); ws.st2late = BitConverter.ToInt32(d_st2late, 0); ws.st3late = BitConverter.ToInt32(d_st3late, 0); ws.st4late = BitConverter.ToInt32(d_st4late, 0); ws.st5late = BitConverter.ToInt32(d_st5late, 0); ws.st6late = BitConverter.ToInt32(d_st6late, 0);
                    ws.st1lack = BitConverter.ToInt32(d_st1lack, 0); ws.st2lack = BitConverter.ToInt32(d_st2lack, 0); ws.st3lack = BitConverter.ToInt32(d_st3lack, 0); ws.st4lack = BitConverter.ToInt32(d_st4lack, 0); ws.st5lack = BitConverter.ToInt32(d_st5lack, 0); ws.st6lack = BitConverter.ToInt32(d_st6lack, 0);
                    ws.st1time = BitConverter.ToInt32(d_st1time, 0); ws.st2time = BitConverter.ToInt32(d_st2time, 0); ws.st3time = BitConverter.ToInt32(d_st3time, 0); ws.st4time = BitConverter.ToInt32(d_st4time, 0); ws.st5time = BitConverter.ToInt32(d_st5time, 0); ws.st6time = BitConverter.ToInt32(d_st6time, 0);
                    ws.paymoney = BitConverter.ToDouble(d_paymoney, 0);
                    ws.fmodify = BitConverter.ToInt32(d_fmodify, 0);
                    ws.remark = Common.GetString(d_remark, 0, BitConverter.ToInt32(l_remark, 0));

                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        bool isFirstColumn = true;
                        ListViewItem lvi = null;
                        for (int idx = 0; idx < m_cntContent; idx++)
                        {
                            if (m_stUseContent[idx].fOutput == 0) continue;
                            str = GetContentString(m_stUseContent[idx].nDefIndex, ws);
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
            lsvResult.Preview(MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERIOD_SUMMARY));
        }

        private void mnuPageSetup_Click(object sender, EventArgs e)
        {
            lsvResult.PageSetup();
        }

        private void mnuPrint_Click(object sender, EventArgs e)
        {
            lsvResult.Print(MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERIOD_SUMMARY));
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text Files (*.csv) |*.csv";
            sfd.FileName = string.Format("OUTPUT_PERIOD_SUMMARY_{0}.csv", DateTime.Now.ToString("yyyyMMdd-HHmmss"));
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

        string GetContentString(byte idx, WorkSummary ws)
        {
            string str;
            WorkUtil wUtil = new WorkUtil();

            switch (idx)
            {
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_ID:
                    str = ws.uid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_NAME:
                    str = ws.name;
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_UNIQUE:
                    str = ws.unique;
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_OFFICE:
                    str = ws.nOffice;
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_POST:
                    str = ws.nPost;
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_STAFF:
                    str = ws.nStaff;
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_WORKTYPE:
                    str = ws.nWork;
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_PERIOD:
                    str = string.Format("{0:d4}/{1:d2}/{2:d2}~{3:d4}/{4:d2}/{5:d2}", ws.period1.Substring(0, 4), ws.period1.Substring(4, 2), ws.period1.Substring(6, 2), ws.period2.Substring(0, 4), ws.period2.Substring(4, 2), ws.period2.Substring(6,2));
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_LATE:
                    str = wUtil.ConvHHMMfromMinute(ws.latetime, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_LACK:
                    str = wUtil.ConvHHMMfromMinute(ws.lacktime, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_ST1LATE:
                    str = wUtil.ConvHHMMfromMinute(ws.st1late, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_ST1LACK:
                    str = wUtil.ConvHHMMfromMinute(ws.st1lack, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_ST1TIME:
                    str = wUtil.ConvHHMMfromMinute(ws.st1time, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_ST2LATE:
                    str = wUtil.ConvHHMMfromMinute(ws.st2late, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_ST2LACK:
                    str = wUtil.ConvHHMMfromMinute(ws.st2lack, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_ST2TIME:
                    str = wUtil.ConvHHMMfromMinute(ws.st2time, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_ST3LATE:
                    str = wUtil.ConvHHMMfromMinute(ws.st3late, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_ST3LACK:
                    str = wUtil.ConvHHMMfromMinute(ws.st3lack, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_ST3TIME:
                    str = wUtil.ConvHHMMfromMinute(ws.st3time, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_ST4LATE:
                    str = wUtil.ConvHHMMfromMinute(ws.st4late, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_ST4LACK:
                    str = wUtil.ConvHHMMfromMinute(ws.st4lack, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_ST4TIME:
                    str = wUtil.ConvHHMMfromMinute(ws.st4time, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_ST5LATE:
                    str = wUtil.ConvHHMMfromMinute(ws.st5late, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_ST5LACK:
                    str = wUtil.ConvHHMMfromMinute(ws.st5lack, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_ST5TIME:
                    str = wUtil.ConvHHMMfromMinute(ws.st5time, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_ST6LATE:
                    str = wUtil.ConvHHMMfromMinute(ws.st6late, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_ST6LACK:
                    str = wUtil.ConvHHMMfromMinute(ws.st6lack, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_ST6TIME:
                    str = wUtil.ConvHHMMfromMinute(ws.st6time, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_MONEY:
                    {
                        str = ws.paymoney.ToString().PadLeft(SystemConfig.ServerConfig.TNA.moneyDigit, '0');
                    } break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_MODIFY:
                    if (ws.fmodify == 1) str = MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY);
                    else str = "";
                    break;
                case (byte)IDX.OUPUT_PERIOD_SUMMARY_REMARK:
                    str = ws.remark;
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
                strTemp = string.Format("{0:00}{1}{2:000}", m_stUseContent[idx].nDefIndex, m_stUseContent[idx].fOutput, m_stUseContent[idx].nColSize);
                str += strTemp;
            }

            RegistryKey regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\Column Width");
            if (regKey != null)
            {
                regKey.SetValue("COutputPeriodSummaryDlg", str);
                regKey.Close();
            }

            str = string.Format("{0}", nPageContent);
            regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\PageContent");
            if (regKey != null)
            {
                regKey.SetValue("COutputPeriodSummaryDlg", str);
                regKey.Close();
            }

            str = string.Format("{0}", fSameMerge);
            regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\SameMerge Option");
            if (regKey != null)
            {
                regKey.SetValue("COutputPeriodSummaryDlg", str);
                regKey.Close();
            }
        }


        public enum IDX
        {
            OUPUT_PERIOD_SUMMARY_ID = 0,
            OUPUT_PERIOD_SUMMARY_NAME,
            OUPUT_PERIOD_SUMMARY_UNIQUE,
            OUPUT_PERIOD_SUMMARY_OFFICE,
            OUPUT_PERIOD_SUMMARY_POST,
            OUPUT_PERIOD_SUMMARY_STAFF,
            OUPUT_PERIOD_SUMMARY_WORKTYPE,
            OUPUT_PERIOD_SUMMARY_PERIOD,
            OUPUT_PERIOD_SUMMARY_LATE,
            OUPUT_PERIOD_SUMMARY_LACK,
            OUPUT_PERIOD_SUMMARY_ST1LATE,
            OUPUT_PERIOD_SUMMARY_ST1LACK,
            OUPUT_PERIOD_SUMMARY_ST1TIME,
            OUPUT_PERIOD_SUMMARY_ST2LATE,
            OUPUT_PERIOD_SUMMARY_ST2LACK,
            OUPUT_PERIOD_SUMMARY_ST2TIME,
            OUPUT_PERIOD_SUMMARY_ST3LATE,
            OUPUT_PERIOD_SUMMARY_ST3LACK,
            OUPUT_PERIOD_SUMMARY_ST3TIME,
            OUPUT_PERIOD_SUMMARY_ST4LATE,
            OUPUT_PERIOD_SUMMARY_ST4LACK,
            OUPUT_PERIOD_SUMMARY_ST4TIME,
            OUPUT_PERIOD_SUMMARY_ST5LATE,
            OUPUT_PERIOD_SUMMARY_ST5LACK,
            OUPUT_PERIOD_SUMMARY_ST5TIME,
            OUPUT_PERIOD_SUMMARY_ST6LATE,
            OUPUT_PERIOD_SUMMARY_ST6LACK,
            OUPUT_PERIOD_SUMMARY_ST6TIME,
            OUPUT_PERIOD_SUMMARY_MONEY,
            OUPUT_PERIOD_SUMMARY_MODIFY,
            OUPUT_PERIOD_SUMMARY_REMARK
        }

       

    }



}

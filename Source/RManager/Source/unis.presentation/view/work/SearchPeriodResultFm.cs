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
    public partial class SearchPeriodResultFm : BasicStyle3Fm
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

        /// <summary>
        /// 달력 클릭 시 해당 날짜로 지정하기 위해 사용
        /// </summary>
        public DateTime m_setDateTime;

        public SearchPeriodResultFm()
        {
            InitializeComponent();

            this.Size = new System.Drawing.Size((int)(Global.MainFormSize.Width * 0.9), (int)(Global.MainFormSize.Height * 0.9));

            CreateDefaultOutputConfig();
            LoadUseOutputConfig();
            RefreshListLayout();
            RefreshData();
            //if (!LoadGridColumnWidth("COutputPeriodResultDlg"))
            //{
            //    btnReset.PerformClick();
            //}
        }

        public override void InitControlText()
        {
            base.InitControlText();

            //Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_PERIOD_RESULT);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_TNA_OUTPERIOD_RESULT);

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
            rdbType1.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SEARCH_TYPE1);

            ctmPreview.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT_PREVIEW);
            ctmPageSetup.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SET_PAPER);
            ctmPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT);

            grbPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SEARCH_PERIOD);
            dtpStart.CustomFormat = MultiLanguage.GetText(MultiLanUnique.TDF_SET_DTYYMMDD1);
            dtpEnd.CustomFormat = MultiLanguage.GetText(MultiLanUnique.TDF_SET_DTYYMMDD1);

            if (m_setDateTime.Ticks > 0)
                dtpStart.Value = dtpEnd.Value = m_setDateTime;
            else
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
            m_stDefContent[m_cntContent].nColSize = 90;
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
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_INTIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_OUTTIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_LATETIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_LACKTIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT1IN);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT1OUT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT1LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT1LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT1TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT2IN);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT2OUT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT2LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT2LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT2TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT3IN);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT3OUT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT3LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT3LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT3TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT4IN);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT4OUT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT4LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT4LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT4TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT5IN);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT5OUT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT5LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT5LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT5TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT6IN);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT6OUT);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT6LATE);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT6LACK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 0;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_WT6TIME);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_MONEY);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDC_REMARK);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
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
                    str = Convert.ToString(regKey.GetValue("COutputPeriodResultDlg"));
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
                    str = Convert.ToString(regKey.GetValue("COutputPeriodResultDlg"));
                    if (str.Equals("") == true)
                    {
                        str = "100";
                    }
                    nPageContent = (byte)Int32.Parse(str);
                    regKey.Close();

                    regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\SameMerge Option");
                    str = Convert.ToString(regKey.GetValue("COutputPeriodResultDlg"));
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

        //private bool LoadGridColumnWidth(string regValue)
        //{
        //    //COutputMealResultDlg
        //    string str = null;
        //    try
        //    {
        //        RegistryKey regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\Column Width");
        //        if (regKey != null)
        //        {
        //            str = Convert.ToString(regKey.GetValue("COutputPeriodResultDlg"));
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
            lblStatus.Text = "";

            string str;
            // 조회 Query 문 작성            
            string strQ = string.Format(" where C_WorkDate >= '{0}' and C_WorkDate <= '{1}'", strPeriod1, strPeriod2);
            if (rdbType1.Checked)
                strQ += " and L_Complete = 0 "; // 미완성 자료출력

            //  사업장 선택에 따른 출력범위 지정(미지정시는 로그온 권한에 맞춰 출력) by kks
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

            int nIdx = 0;
            try
            {
                retVal = SocketManager.UDBClient.dbFetchRead("wWorkResult", 51, strQ,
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
                                                
                        bool isFirstColumn = true;
                        ListViewItem lvi = null;
                        for (int idx = 0; idx < m_cntContent; idx++)
                        {
                            if (m_stUseContent[idx].fOutput == 0) continue;
                            str = GetContentString(m_stUseContent[idx].nDefIndex, wr);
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
                        WaitDialog.Message( Global.strProcessing, nIdx, nTotalCount);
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

        string GetContentString(byte idx, WorkResult wr)
        {
            string str;
            WorkUtil wUtil = new WorkUtil();

            switch (idx)
            {
                case (byte)IDX.OUPUT_PERIOD_RESULT_ID:
                    str = wr.uid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_NAME:
                    str = wr.name;
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_UNIQUE:
                    str = wr.unique;
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_OFFICE:
                    str = wr.nOffice;
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_POST:
                    str = wr.nPost;
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_STAFF:
                    str = wr.nStaff;
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WORKDATE:
                    str = string.Format("{0:d4}-{1:d2}-{2:d2}", wr.workDate.Substring(0, 4), wr.workDate.Substring(4, 2), wr.workDate.Substring(6, 2));
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WEEKOFDAY:
                    //str = SystemConfig.yoil[DateTime.Now. Common.GetDayOfWeek(wr.workDate) - 1];
                    DateTime dt = new DateTime(Convert.ToInt32(wr.workDate.Substring(0, 4)), Convert.ToInt32(wr.workDate.Substring(4, 2)), Convert.ToInt32(wr.workDate.Substring(6, 2)));
                    str = SystemConfig.yoil[(int)dt.DayOfWeek];
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_SHIFT:
                    str = wr.nShift;
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_IN:
                    str = wUtil.ConvDHHMMfromMinute(wr.intime);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_OUT:
                    str = wUtil.ConvDHHMMfromMinute(wr.outtime);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_LATE:
                    str = wUtil.ConvHHMMfromMinute(wr.latetime, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_LACK:
                    str = wUtil.ConvHHMMfromMinute(wr.lacktime, SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT1IN:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtin[0]);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT1OUT:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtout[0]);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT1LATE:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlate[0], SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT1LACK:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlack[0], SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT1TIME:
                    str = wUtil.ConvHHMMfromMinute(wr.wttime[0], SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT2IN:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtin[1]);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT2OUT:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtout[1]);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT2LATE:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlate[1], SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT2LACK:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlack[1], SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT2TIME:
                    str = wUtil.ConvHHMMfromMinute(wr.wttime[1], SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT3IN:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtin[2]);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT3OUT:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtout[2]);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT3LATE:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlate[2], SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT3LACK:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlack[2], SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT3TIME:
                    str = wUtil.ConvHHMMfromMinute(wr.wttime[2], SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT4IN:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtin[3]);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT4OUT:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtout[3]);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT4LATE:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlate[3], SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT4LACK:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlack[3], SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT4TIME:
                    str = wUtil.ConvHHMMfromMinute(wr.wttime[3], SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT5IN:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtin[4]);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT5OUT:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtout[4]);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT5LATE:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlate[4], SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT5LACK:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlack[4], SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT5TIME:
                    str = wUtil.ConvHHMMfromMinute(wr.wttime[4], SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT6IN:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtin[5]);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT6OUT:
                    str = wUtil.ConvDHHMMfromMinute(wr.wtout[5]);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT6LATE:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlate[5], SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT6LACK:
                    str = wUtil.ConvHHMMfromMinute(wr.wtlack[5], SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_WT6TIME:
                    str = wUtil.ConvHHMMfromMinute(wr.wttime[5], SystemConfig.ServerConfig.TNA.minuteDigit);
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_MONEY:
                    //str = wr.paymoney.ToString().PadLeft(SystemConfig.ServerConfig.TNA.moneyDigit, '0');
                    str = wr.paymoney.ToString(string.Format("f{0}", SystemConfig.ServerConfig.TNA.moneyDigit));
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_MODIFY:
                    if (wr.fmodify == 1)
                        str = MultiLanguage.GetText(MultiLanUnique.TDS_MODIFY);
                    else str = "";
                    break;
                case (byte)IDX.OUPUT_PERIOD_RESULT_REMARK:
                    str = wr.remark;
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
                regKey.SetValue("COutputPeriodResultDlg", str);
                regKey.Close();
            }

            str = string.Format("{0}", nPageContent);
            regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\PageContent");
            if (regKey != null)
            {
                regKey.SetValue("COutputPeriodResultDlg", str);
                regKey.Close();
            }

            str = string.Format("{0}", fSameMerge);
            regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\SameMerge Option");
            if (regKey != null)
            {
                regKey.SetValue("COutputPeriodResultDlg", str);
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

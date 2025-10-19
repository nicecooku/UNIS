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
    public partial class SearchPersonFm : BasicStyle3Fm
    {
        private class OUTPUT_MEALPERSON
        {
            //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 31)]
            //public char[] sOffice;
            //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 31)]
            //public char[] sPost;
            //public int nUid;
            //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 31)]
            //public char[] sName;
            //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 21)]
            //public char[] sUnique;
            //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 9)]
            //public char[] sDate;

            public string sOffice;
            public string sPost;
            public int nUid;
            public string sName;
            public string sUnique;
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
            OUTPUT_MEALPERSON_OFFICE = 0,
            OUTPUT_MEALPERSON_POST,
            OUTPUT_MEALPERSON_UID,
            OUTPUT_MEALPERSON_NAME,
            OUTPUT_MEALPERSON_UNIQUE,
            OUTPUT_MEALPERSON_DATE,
            OUTPUT_MEALPERSON_BREAKFAST_CNT,
            OUTPUT_MEALPERSON_BREAKFAST_AMT,
            OUTPUT_MEALPERSON_LUNCH_CNT,
            OUTPUT_MEALPERSON_LUNCH_AMT,
            OUTPUT_MEALPERSON_DINNER_CNT,
            OUTPUT_MEALPERSON_DINNER_AMT,
            OUTPUT_MEALPERSON_LATESNACK_CNT,
            OUTPUT_MEALPERSON_LATESNACK_AMT,
            OUTPUT_MEALPERSON_SNACK_CNT,
            OUTPUT_MEALPERSON_SNACK_AMT,
            OUTPUT_MEALPERSON_TOTAL_CNT,
            OUTPUT_MEALPERSON_TOTAL_AMT
        };

        stDefContent[] m_stDefContent = new stDefContent[100];
        stDefContent[] m_stUseContent = new stDefContent[100];

        /// <summary>
        /// Column Count
        /// </summary>
        int m_cntContent = 0;
        RegistryKey reg;
        byte nPageContent; // 페이지 구분 Content Index(useContent 기준), 단 100은 구분없음
        byte fSameMerge;  // 동일내용 Merge (0:안함, 1:함)

        public SearchPersonFm()
        {
            InitializeComponent();
            this.Size = new System.Drawing.Size((int)(Global.MainFormSize.Width * 0.9), (int)(Global.MainFormSize.Height * 0.9));

            //for (int i = 0; i < 100; i++)
            //{
            //    m_stDefContent[i] = new stDefContent();
            //    m_stUseContent[i] = new stDefContent();
            //}
                        

            //레지스트리 
            try
            {
                reg = Registry.CurrentUser.CreateSubKey("Software").CreateSubKey("UnionCommunity");
                if (reg != null)
                    reg.Close();
            }
            catch { }

            CreateDefaultOutputConfig();
            LoadUseOutputConfig();
            RefreshListLayout();
            //RefreshControls();
            RefreshData();

            //if (!LoadGridColumnWidth("COutputMealPersonDlg"))
            //{
            //    btnReset_Click(this, new EventArgs());
            //}

            lblStatus.Text = "";
        }

        public override void InitControlText()
        {
            base.InitControlText();

            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_PERSON);
            //this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_USER);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_MEAL_OUTPERSON);
            
            gbPeriod.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SEARCH_PERIOD);
            
            //Text 변경
            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH);
            btnFileSave.Text = MultiLanguage.GetText(MultiLanUnique.TDM_FILESAVE);
            btnPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT);
            btnConfig.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETTINGS);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            btnReset.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RESET_COLUMN2);
            lbPerson.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SELECT_EMPLOYE);
            lblFind.Text = MultiLanguage.GetText(MultiLanUnique.TDC_FIND);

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
            btnPrint.Font = Font;
            btnConfig.Font = Font;
            btnFileSave.Font = Font;
            btnClose.Font = Font;
        }

        private void CreateDefaultOutputConfig()
        {
            //string strText;
            m_cntContent = 0;

            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_BRANCH);
            m_stDefContent[m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 100;
            m_stDefContent[m_cntContent].fOutput = 1;
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[(byte)m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_DEPARTMENT);
            m_stDefContent[(byte)m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[(byte)m_cntContent].nColSize = 100;
            m_stDefContent[(byte)m_cntContent].fOutput = 1; // 출력유무
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[(byte)m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_ID);
            m_stDefContent[(byte)m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[(byte)m_cntContent].nColSize = 100;
            m_stDefContent[(byte)m_cntContent].fOutput = 1; // 출력유무
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[(byte)m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_NAME);
            m_stDefContent[(byte)m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[(byte)m_cntContent].nColSize = 100;
            m_stDefContent[(byte)m_cntContent].fOutput = 1; // 출력유무
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[(byte)m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_UNIQUEID);
            m_stDefContent[(byte)m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[(byte)m_cntContent].nColSize = 100;
            m_stDefContent[(byte)m_cntContent].fOutput = 1; // 출력유무
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[(byte)m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_DATE);
            m_stDefContent[(byte)m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[(byte)m_cntContent].nColSize = 100;
            m_stDefContent[(byte)m_cntContent].fOutput = 1; // 출력유무
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[(byte)m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_BREAKFAST_COUNT);
            m_stDefContent[(byte)m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[(byte)m_cntContent].nColSize = 80;
            m_stDefContent[(byte)m_cntContent].fOutput = 1; // 출력유무
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[(byte)m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_BREAKFAST_AMOUNT);
            m_stDefContent[(byte)m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[(byte)m_cntContent].nColSize = 80;
            m_stDefContent[(byte)m_cntContent].fOutput = 1; // 출력유무
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[(byte)m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LUNCH_COUNT);
            m_stDefContent[(byte)m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[(byte)m_cntContent].nColSize = 80;
            m_stDefContent[(byte)m_cntContent].fOutput = 1; // 출력유무
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[(byte)m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LUNCH_AMOUNT);
            m_stDefContent[(byte)m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[(byte)m_cntContent].nColSize = 80;
            m_stDefContent[(byte)m_cntContent].fOutput = 1; // 출력유무
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[(byte)m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_DINNER_COUNT);
            m_stDefContent[(byte)m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[(byte)m_cntContent].nColSize = 80;
            m_stDefContent[(byte)m_cntContent].fOutput = 1; // 출력유무
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[(byte)m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_DINNER_AMOUNT);
            m_stDefContent[(byte)m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[(byte)m_cntContent].nColSize = 80;
            m_stDefContent[(byte)m_cntContent].fOutput = 1; // 출력유무
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[(byte)m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LATESNACK_COUNT);
            m_stDefContent[(byte)m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[(byte)m_cntContent].nColSize = 80;
            m_stDefContent[(byte)m_cntContent].fOutput = 1; // 출력유무
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[(byte)m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_LATESNACK_AMOUNT);
            m_stDefContent[(byte)m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[(byte)m_cntContent].nColSize = 80;
            m_stDefContent[(byte)m_cntContent].fOutput = 1; // 출력유무
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[(byte)m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_SNACK_COUNT);
            m_stDefContent[(byte)m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[(byte)m_cntContent].nColSize = 80;
            m_stDefContent[(byte)m_cntContent].fOutput = 1; // 출력유무
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[(byte)m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_SNACK_AMOUNT);
            m_stDefContent[(byte)m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[(byte)m_cntContent].nColSize = 80;
            m_stDefContent[(byte)m_cntContent].fOutput = 1; // 출력유무
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[(byte)m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_TOTAL_COUNT);
            m_stDefContent[(byte)m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[(byte)m_cntContent].nColSize = 80;
            m_stDefContent[(byte)m_cntContent].fOutput = 1; // 출력유무
            m_cntContent++;
            m_stDefContent[m_cntContent] = new stDefContent();
            m_stDefContent[(byte)m_cntContent].strTitle = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_TOTAL_AMOUNT);
            m_stDefContent[(byte)m_cntContent].nDefIndex = (byte)m_cntContent;
            m_stDefContent[m_cntContent].nColSize = 80;
            m_stDefContent[m_cntContent].fOutput = 1; // 출력유무
            m_cntContent++; // 전체 갯수 표시
        }

        private void LoadUseOutputConfig()
        {
            string str = "";
            RegistryKey regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\Column Width");
            if (regKey != null)
            {
                str = Convert.ToString(regKey.GetValue("COutputMealPersonDlg"));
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
                str = Convert.ToString(regKey.GetValue("COutputMealPersonDlg"));
                if (str.Equals("") == true)
                {
                    str = "100";
                }
                nPageContent = (byte)Int32.Parse(str);
                regKey.Close();

                regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\SameMerge Option");
                str = Convert.ToString(regKey.GetValue("COutputMealPersonDlg"));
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

        private void RefreshControls()
        {
            //Title 변경
            this.Text = MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_PERSON);
            BasicStyleMessage = MultiLanguage.GetText(MultiLanUnique.TDE_MEAL_OUTPERSON);

            //Text 변경
            btnSearch.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH);
            btnFileSave.Text = MultiLanguage.GetText(MultiLanUnique.TDM_FILESAVE);
            btnPrint.Text = MultiLanguage.GetText(MultiLanUnique.TDS_PRINT);
            btnConfig.Text = MultiLanguage.GetText(MultiLanUnique.TDS_SETTINGS);
            btnClose.Text = MultiLanguage.GetText(MultiLanUnique.TDM_CLOSE);
            btnReset.Text = MultiLanguage.GetText(MultiLanUnique.TDC_RESET_COLUMN2);
            lbPerson.Text = MultiLanguage.GetText(MultiLanUnique.TDC_SELECT_EMPLOYE);

            dtStart.CustomFormat = MultiLanguage.GetText(MultiLanUnique.TDF_SET_DTYYMMDD1);
            dtEnd.CustomFormat = MultiLanguage.GetText(MultiLanUnique.TDF_SET_DTYYMMDD1);

            dtStart.Value = dtEnd.Value = DateTime.Now;
        }

        private void RefreshData()
        {
            string str = "";

            str = string.Format("{0} : {1}", Global.NONE_DEFINED, MultiLanguage.GetText(MultiLanUnique.TDS_SEARCH_ALL2));
            cbbPerson.Items.Add(str);

            SystemConfig.UserInfo.Sort();
            foreach(User user in SystemConfig.UserInfo.GetUsers(0, 1))
            {
                str = string.Format("{0} : {1}", user.ID, user.Name);
                cbbPerson.Items.Add(str);
            }
            
            //Employee[] empArr = SystemConfig.EmployeeInfo.GetEmployees().ToArray();
            //for (int i = 0; i < empArr.Length; i++)
            //{
            //    if (empArr[i].Authority != Global.NONE_DEFINED)
            //    {

            //    }
            //    User user = SystemConfig.UserInfo.GetUser(empArr[i].ID);
            //    str = string.Format("{0} : {1}", empArr[i].ID, user.Name);
            //    cbbPerson.Items.Add(str);
            //}

            cbbPerson.SelectedIndex = 0;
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
        //            str = Convert.ToString(regKey.GetValue("COutputMealPersonDlg"));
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            byte[] d_office = new byte[SIZE.OFFICE_CODE + 1];
            byte[] l_office = new byte[4];

            byte[] d_post = new byte[SIZE.POST_CODE + 1];
            byte[] l_post = new byte[4];

            byte[] d_uid = new byte[4];
            byte[] l_uid = new byte[4];

            //byte[] d_name = new byte[SIZE.NAME + 1];
            byte[] d_userName = new byte[SIZE.USER_NAME + 1];
            byte[] l_name = new byte[4];

            //byte[] d_unique = new byte[SIZE.UNIQUEID + 1];
            byte[] d_UserUnique = new byte[SIZE.USER_UNIQUEID + 1];
            byte[] l_unique = new byte[4];

            byte[] d_date = new byte[8 + 1];
            byte[] l_date = new byte[4];

            byte[] d_mealtype = new byte[4];
            byte[] l_mealtype = new byte[4];

            byte[] d_summealpay = new byte[4];
            byte[] l_summealpay = new byte[4];

            byte[] d_summealcount = new byte[4];
            byte[] l_summealcount = new byte[4];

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

            string strFrom;
            string strQ;

            strFrom = "";
            strFrom += string.Format("(select a.C_Office, a.C_Post, a.L_UID, b.C_StatsDate, b.L_MealType, SUM(b.L_MealPay) as L_SumMealPay, SUM(b.L_MealCount) as L_SumMealCount ");
            strFrom += string.Format(" from tEnter a, tMealEnter b ");
            strFrom += string.Format(" where a.C_Date = b.C_Date and a.C_Time = b.C_Time and a.L_Tid = b.L_Tid and a.L_UID = b.L_UID and a.L_Result = 0 and b.C_StatsDate between '{0}' and '{1}'", strPeriod1, strPeriod2);

            string strUser = cbbPerson.Text;
            if (strUser.Substring(0, GetCodeSize(strUser)).Equals("****") == false)
            {
                strFrom += string.Format(" and a.L_UID = {0}", strUser.Substring(0, GetCodeSize(strUser)));
            }

            if(SystemConfig.LogonInfo.auth.mgrScope == 1)   //사업장 관리자
            {
                strFrom += string.Format(" and (a.C_Office = '{0}' or a.C_Office = '{1}')", SystemConfig.LogonInfo.cOffice, Global.NONE_DEFINED);
            }
            if(SystemConfig.LogonInfo.auth.mgrScope == 0)   //부서 관리자
            {
                strFrom += string.Format(" and (a.C_Post = '{0}' or a.C_Post = '{1}')", SystemConfig.LogonInfo.cPost, Global.NONE_DEFINED);
            }


            strFrom += string.Format(" Group by a.C_Office, a.C_Post, a.L_UID, b.C_StatsDate, b.L_MealType) c ");
            strFrom += string.Format(" Left outer join tUser d ON c.L_UID = d.L_ID");
            strQ = string.Format(" ORDER BY c.C_Office, c.C_Post, c.L_UID, c.C_StatsDate, c.L_MealType ");

            List<OUTPUT_MEALPERSON> listMealPerson = new List<OUTPUT_MEALPERSON>();

            try
            {
                byte retVal = SocketManager.UDBClient.dbFetchRead(strFrom, 9, strQ,
                "c.C_Office", UDBClient.DefColType.COL_VCHAR, d_office, d_office.Length, l_office,
                "c.C_Post", UDBClient.DefColType.COL_VCHAR, d_post, d_post.Length, l_post,
                "c.L_UID", UDBClient.DefColType.COL_LONG, d_uid, d_uid.Length, l_uid,
                "d.C_Name", UDBClient.DefColType.COL_VCHAR, d_userName, d_userName.Length, l_name,
                "d.C_Unique", UDBClient.DefColType.COL_VCHAR, d_UserUnique, d_UserUnique.Length, l_unique,
                "c.C_StatsDate", UDBClient.DefColType.COL_CHAR, d_date, d_date.Length, l_date,
                "c.L_MealType", UDBClient.DefColType.COL_LONG, d_mealtype, d_mealtype.Length, l_mealtype,
                "c.L_SumMealPay", UDBClient.DefColType.COL_LONG, d_summealpay, d_summealpay.Length, l_summealpay,
                "c.L_SumMealCount", UDBClient.DefColType.COL_LONG, d_summealcount, d_summealcount.Length, l_summealcount);

                string strOffice, strPost, strDate, strName, strUnique;
                string sTempOffice = "";
                string sTempPost = "";
                string sTempDate = "";

                OUTPUT_MEALPERSON pMealPerson = new OUTPUT_MEALPERSON();
                OUTPUT_MEALPERSON pTotPerson = new OUTPUT_MEALPERSON();
                OUTPUT_MEALPERSON pAllTotPerson = new OUTPUT_MEALPERSON();

                //int nAllocTotCount = 0;
                //int nAllocAllTotCount = 0;
                //int nAllocMealCount = 0;


                int nRow = 0;//, nCol = 0;
                int nMealType = 0;
                int nMealCount = 0;
                int nMealPay = 0;
                int nTempUid = -1;

                while (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                {
                    strOffice = "";
                    strPost = "";
                    strDate = "";
                    strUnique = "";
                    strName = "";

                    retVal = SocketManager.UDBClient.dbFetchGet();
                    if (retVal == (byte)UDBClient.DefRsp.RSP_OK)
                    {
                        strOffice = Common.GetString(d_office, 0, BitConverter.ToInt32(l_office, 0));
                        strPost = Common.GetString(d_post, 0, BitConverter.ToInt32(l_post, 0));
                        strDate = Common.GetString(d_date, 0, BitConverter.ToInt32(l_date, 0));

                        strName = Common.GetString(d_userName, 0, BitConverter.ToInt32(l_name, 0));
                        strUnique = Common.GetString(d_UserUnique, 0, BitConverter.ToInt32(l_unique, 0));

                        if (SystemConfig.ServerConfig.Gerneral.encryptedUserinfo == 1)
                        {
                            // 이름
                            byte[] tmpArr = new byte[65];
                            unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strName);
                            strName = Common.GetString(tmpArr);
                            // 사원번호
                            Array.Clear(tmpArr, 0, tmpArr.Length);
                            unis.common.crypto.Seed256.RNativeAPI_DecrytoString(tmpArr, strUnique);
                            strUnique = Common.GetString(tmpArr);
                        }


                        nMealType = BitConverter.ToInt32(d_mealtype, 0);
                        nMealCount = BitConverter.ToInt32(d_summealcount, 0);
                        nMealPay = BitConverter.ToInt32(d_summealpay, 0);

                        if (sTempOffice == strOffice && sTempPost == strPost && sTempDate == strDate && nTempUid == Convert.ToInt32(BitConverter.ToInt32(d_uid, 0)))
                        {
                            SetMealInfo(ref pMealPerson, nMealType, nMealCount, nMealPay);
                        }
                        else
                        {
                            if (nRow != 0)
                            {
                                listMealPerson.Add(pMealPerson);

                                AddResult(ref pTotPerson, ref pMealPerson);
                                AddResult(ref pAllTotPerson, ref pMealPerson);

                                if (nTempUid != Convert.ToInt32(BitConverter.ToInt32(d_uid, 0)))
                                {
                                    listMealPerson.Add(pTotPerson);

                                    //한줄 띄우기                                
                                    pTotPerson = new OUTPUT_MEALPERSON();
                                    listMealPerson.Add(pTotPerson);
                                    //합계
                                    pTotPerson = new OUTPUT_MEALPERSON();
                                    pTotPerson.sName = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_TOTAL);
                                }
                            }
                            else
                            {
                                //합계
                                pTotPerson = new OUTPUT_MEALPERSON();
                                pTotPerson.sName = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_TOTAL);

                                //총합계
                                pAllTotPerson = new OUTPUT_MEALPERSON();
                                pAllTotPerson.sName = MultiLanguage.GetText(MultiLanUnique.TDS_MEAL_ALL_TOTAL);
                            }
                            pMealPerson = new OUTPUT_MEALPERSON();

                            sTempOffice = strOffice;
                            sTempPost = strPost;
                            sTempDate = strDate;

                            if (nTempUid != Convert.ToInt32(BitConverter.ToInt32(d_uid, 0)))
                            {
                                GetOfficeName(strOffice, ref pMealPerson.sOffice);
                                GetDepartmentName(strPost, ref pMealPerson.sPost);
                                pMealPerson.sName = strName;
                                pMealPerson.sUnique = strUnique;
                                pMealPerson.nUid = Convert.ToInt32(BitConverter.ToInt32(d_uid, 0));
                            }

                            pMealPerson.sDate = strDate;
                            nTempUid = Convert.ToInt32(BitConverter.ToInt32(d_uid, 0));

                            SetMealInfo(ref pMealPerson, nMealType, nMealCount, nMealPay);
                            nRow++;
                        }
                    }
                }

                if (nRow > 0)   //마지막 Row 저장
                {
                    listMealPerson.Add(pMealPerson);

                    AddResult(ref pTotPerson, ref pMealPerson);
                    AddResult(ref pAllTotPerson, ref pMealPerson);

                    listMealPerson.Add(pTotPerson);

                    //한줄 띄우기                
                    pTotPerson = new OUTPUT_MEALPERSON();
                    listMealPerson.Add(pTotPerson);
                    //총합계
                    listMealPerson.Add(pAllTotPerson);
                }

                if (retVal == (byte)UDBClient.DefRsp.RSP_ERROR)
                {
                    //Error
                }
            }
            finally
            { SocketManager.UDBClient.dbFetchEnd(); }

            string str = "";
            int nCount = listMealPerson.Count;

            for (int i = 0; i < nCount; i++)
            {
                if ((listMealPerson[i].sName == null || listMealPerson[i].sName.Length == 0) && (listMealPerson[i].sDate == null || listMealPerson[i].sDate.Length == 0))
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

                    str = GetContentString(m_stUseContent[idx].nDefIndex, listMealPerson[i]);
                    if (lvi_valid == null)
                        lvi_valid = new ListViewItem(str);
                    else
                        lvi_valid.SubItems.Add(str);
                }
                lsvResult.Items.Add(lvi_valid);

                //if ((listMealPerson[i].sName == null || listMealPerson[i].sName.Length == 0) && (listMealPerson[i].sDate == null || listMealPerson[i].sDate.Length == 0))
                //{
                //    ListViewItem lvi = new ListViewItem();
                //    for (int idx = 0; idx < cntContent; idx++)
                //    {
                //        lvi.SubItems.Add("");
                //    }

                //    lsvResult.Items.Add(lvi);
                //    continue;
                //}
                ////  nRow = -1;
                ////  nCol = 1;

                //ListViewItem lvi2 = new ListViewItem("");
                //for (int idx = 1; idx < cntContent; idx++)
                //{
                //    lvi2.SubItems.Add("");
                //}
                //lsvResult.Items.Add(lvi2);
                //for (int idx = 0; idx < cntContent; idx++)
                //{
                //    if (m_stUseContent[idx].fOutput == 0)
                //    {
                //        continue;
                //    }
                //    str = GetContentString(m_stUseContent[idx].nDefIndex, listMealPerson[i]);

                //    lsvResult.Items[i].SubItems[idx].Text = str;
                //}
            }

            lblStatus.Text = string.Format("{0} : {1}", MultiLanguage.GetText(MultiLanUnique.TDS_RESULT_SEARCH), lsvResult.Items.Count);
        }

        private string GetContentString(byte idx, OUTPUT_MEALPERSON pMealPerson)
        {
            string str = "";

            switch (idx)
            {
                case (int)IDX.OUTPUT_MEALPERSON_OFFICE:
                    str = string.Format("{0}", pMealPerson.sOffice);
                    break;
                case (int)IDX.OUTPUT_MEALPERSON_POST:
                    str = string.Format("{0}", pMealPerson.sPost);
                    break;
                case (int)IDX.OUTPUT_MEALPERSON_UID:
                    if (pMealPerson.nUid != 0)
                    {
                        str = pMealPerson.nUid.ToString().PadLeft(SystemConfig.ServerConfig.uidCipher, '0');
                    }
                    break;
                case (int)IDX.OUTPUT_MEALPERSON_NAME:
                    str = string.Format("{0}", pMealPerson.sName);
                    break;
                case (int)IDX.OUTPUT_MEALPERSON_UNIQUE:
                    str = string.Format("{0}", pMealPerson.sUnique);
                    break;
                case (int)IDX.OUTPUT_MEALPERSON_DATE:
                    if (pMealPerson.sDate != null && pMealPerson.sDate.Length == 8)
                    {
                        string strDate = pMealPerson.sDate;
                        str = string.Format("{0}-{1}-{2}", strDate.Substring(0, 4),
                                                           strDate.Substring(4, 2),
                                                           strDate.Substring(6, 2));
                    }
                    break;
                case (int)IDX.OUTPUT_MEALPERSON_BREAKFAST_CNT:
                    str = string.Format("{0}", pMealPerson.nBreakfastCnt);
                    break;
                case (int)IDX.OUTPUT_MEALPERSON_BREAKFAST_AMT:
                    str = string.Format("{0}", pMealPerson.nBreakfastAmt);
                    break;
                case (int)IDX.OUTPUT_MEALPERSON_LUNCH_CNT:
                    str = string.Format("{0}", pMealPerson.nLunchCnt);
                    break;
                case (int)IDX.OUTPUT_MEALPERSON_LUNCH_AMT:
                    str = string.Format("{0}", pMealPerson.nLunchAmt);
                    break;
                case (int)IDX.OUTPUT_MEALPERSON_DINNER_CNT:
                    str = string.Format("{0}", pMealPerson.nDinnerCnt);
                    break;
                case (int)IDX.OUTPUT_MEALPERSON_DINNER_AMT:
                    str = string.Format("{0}", pMealPerson.nDinnerAmt);
                    break;
                case (int)IDX.OUTPUT_MEALPERSON_LATESNACK_CNT:
                    str = string.Format("{0}", pMealPerson.nLatesnackCnt);
                    break;
                case (int)IDX.OUTPUT_MEALPERSON_LATESNACK_AMT:
                    str = string.Format("{0}", pMealPerson.nLatesnackAmt);
                    break;
                case (int)IDX.OUTPUT_MEALPERSON_SNACK_CNT:
                    str = string.Format("{0}", pMealPerson.nSnackCnt);
                    break;
                case (int)IDX.OUTPUT_MEALPERSON_SNACK_AMT:
                    str = string.Format("{0}", pMealPerson.nSnackAmt);
                    break;
                case (int)IDX.OUTPUT_MEALPERSON_TOTAL_CNT:
                    str = string.Format("{0}", pMealPerson.nTotalCnt);
                    break;
                case (int)IDX.OUTPUT_MEALPERSON_TOTAL_AMT:
                    str = string.Format("{0}", pMealPerson.nTotalAmt);
                    break;
            }
            return str;
        }

        private void SetMealInfo(ref OUTPUT_MEALPERSON pMealResult, int nMealType, int nMealCount, int nMealAmount)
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

        private void AddResult(ref OUTPUT_MEALPERSON pDest, ref OUTPUT_MEALPERSON pSrc)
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

        private int GetCodeSize(string strCodeName)
        {
            int nCodeLen = strCodeName.IndexOf(" : ");
            return nCodeLen;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            ctmPrint.Show(btnPrint, new Point());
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

        private void btnFileSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text Files (*.csv) |*.csv";
            sfd.FileName = string.Format("OUTPUT_PERSON_RESULT_{0}.csv", DateTime.Now.ToString("yyyyMMdd"));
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
                regKey.SetValue("COutputMealPersonDlg", str);
                regKey.Close();
            }

            str = string.Format("{0}", nPageContent);
            regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\PageContent");
            if (regKey != null)
            {
                regKey.SetValue("COutputMealPersonDlg", str);
                regKey.Close();
            }

            str = string.Format("{0}", fSameMerge);
            regKey = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\UnionCommunity\Remote Manager\SameMerge Option");
            if (regKey != null)
            {
                regKey.SetValue("COutputMealPersonDlg", str);
                regKey.Close();
            }
        }

        private void mnuPreview_Click(object sender, EventArgs e)
        {
            lsvResult.Preview(MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_USER));
        }

        private void mnuPrint_Click(object sender, EventArgs e)
        {
            lsvResult.Print(MultiLanguage.GetText(MultiLanUnique.TDS_OUTPUT_MEAL_USER));
        }

        private void mnuPageSetup_Click(object sender, EventArgs e)
        {
            lsvResult.PageSetup();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SearchPersonFm_Move(object sender, EventArgs e)
        {
            Global.ParentDlgPoint = PointToScreen(this.Location);
        }

        private void SearchPersonFm_Resize(object sender, EventArgs e)
        {
            Global.ParentDlgSize = this.Size;
        }

        private void txtFind_TextChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < cbbPerson.Items.Count; i++)
            {
                if (cbbPerson.Items[i].ToString().Contains(txtFind.Text))
                {
                    cbbPerson.SelectedIndex = i;
                    return;
                }
            }
        }
    }
}

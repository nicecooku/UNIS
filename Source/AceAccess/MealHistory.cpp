// MealHistory.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "MealHistory.h"
#include "GridFunc.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CMealHistory dialog


CMealHistory::CMealHistory(CWnd* pParent /*=NULL*/)
	: CDialog(CMealHistory::IDD, pParent)
{
	//{{AFX_DATA_INIT(CMealHistory)
	m_sKey = _T("");
	m_sMealType = _T("");
	m_sResult = _T("");
	m_sTarget = _T("");
	m_sOffice = _T("");
	m_sPost = _T("");
	m_tmTime1 = 0;
	m_tmTime2 = 0;
	m_edResult = _T("");
	//}}AFX_DATA_INIT
}


void CMealHistory::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CMealHistory)
	DDX_Control(pDX, IDC_DT_TIME2, m_dtTime2);
	DDX_Control(pDX, IDC_DT_TIME1, m_dtTime1);
	DDX_Control(pDX, IDC_CB_TARGET, m_cbTarget);
	DDX_Control(pDX, IDC_CB_RESULT, m_cbResult);
	DDX_Control(pDX, IDC_CB_MEALTYPE, m_cbMealType);
	DDX_Control(pDX, IDC_CB_KEY, m_cbKey);
	DDX_Control(pDX, IDC_CB_OFFICE, m_cbOffice);
	DDX_Control(pDX, IDC_CB_POST, m_cbPost);
	DDX_Control(pDX, IDC_LC_LIST, m_lcMeal);
	DDX_CBString(pDX, IDC_CB_KEY, m_sKey);
	DDX_CBString(pDX, IDC_CB_MEALTYPE, m_sMealType);
	DDX_CBString(pDX, IDC_CB_RESULT, m_sResult);
	DDX_CBString(pDX, IDC_CB_TARGET, m_sTarget);
	DDX_CBString(pDX, IDC_CB_OFFICE, m_sOffice);
	DDX_CBString(pDX, IDC_CB_POST, m_sPost);
	DDX_DateTimeCtrl(pDX, IDC_DT_TIME1, m_tmTime1);
	DDX_DateTimeCtrl(pDX, IDC_DT_TIME2, m_tmTime2);
	DDX_Text(pDX, IDC_ED_RESULT, m_edResult);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CMealHistory, CDialog)
	//{{AFX_MSG_MAP(CMealHistory)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_CBN_SELCHANGE(IDC_CB_TARGET, OnSelchangeCbTarget)
	ON_BN_CLICKED(IDC_BT_SEARCH, OnBtSearch)
	ON_BN_CLICKED(IDC_BT_EXCEL, OnBtExcel)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMealHistory message handlers

void CMealHistory::RefreshControls()
{

	GetDlgItem(IDC_ST_PERIOD)->SetWindowText(theApp.multiLang->GetTextItem(TDC_PERIOD));
	GetDlgItem(IDC_ST_TARGET)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BASIC_CONDITION));
	GetDlgItem(IDC_ST_KEY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DETAIL_CONDITION));
	GetDlgItem(IDC_ST_MEALTYPE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MEAL));
	GetDlgItem(IDC_ST_RESULT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_RESULT));

	GetDlgItem(IDC_BT_SEARCH)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FIND));
	GetDlgItem(IDC_BT_EXCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_FILESAVE));

	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CLOSE));

//	m_lcMeal.SetColumnWidth(0, 25); // Check Column
	m_lcMeal.SetColumnWidth(MEAL_HISTORY_STATSDATE, 120);
	m_lcMeal.SetColumnWidth(MEAL_HISTORY_DATE, 150);
	m_lcMeal.SetColumnWidth(MEAL_HISTORY_TERMINALID, 80);
	m_lcMeal.SetColumnWidth(MEAL_HISTORY_USERID, 80);
	m_lcMeal.SetColumnWidth(MEAL_HISTORY_USERNAME, 100);
	m_lcMeal.SetColumnWidth(MEAL_HISTORY_UNIQUEID, 100);
	m_lcMeal.SetColumnWidth(MEAL_HISTORY_OFFICE, 100);
	m_lcMeal.SetColumnWidth(MEAL_HISTORY_POST, 100);
	m_lcMeal.SetColumnWidth(MEAL_HISTORY_MEALTYPE, 80);
	m_lcMeal.SetColumnWidth(MEAL_HISTORY_MEALCNT, 50);
	m_lcMeal.SetColumnWidth(MEAL_HISTORY_MEALAMT, 100);
	m_lcMeal.SetColumnWidth(MEAL_HISTORY_RESULT, 80);


}

BOOL CMealHistory::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here

	this->SetWindowText(theApp.multiLang->GetTextItem(TDS_OUTPUT_MEAL_HISTORY));

	RefreshControls();

	m_dtTime1.SetFormat("yyyy-MM-dd HH:mm");
	m_dtTime2.SetFormat("yyyy-MM-dd HH:mm");
	CTime time = CTime::GetCurrentTime();
	m_tmTime1 = CTime(time.GetYear(), time.GetMonth(), time.GetDay(), 0, 0, 0);
	m_tmTime2 = CTime(time.GetYear(), time.GetMonth(), time.GetDay(), 23, 59, 59);

	m_cbTarget.AddString(theApp.multiLang->GetTextItem(TDS_SEARCH_ALL2));
	m_cbTarget.AddString(theApp.multiLang->GetTextItem(TDS_SEARCH_DEPARTMENT));
	m_cbTarget.AddString(theApp.multiLang->GetTextItem(TDS_SEARCH_GATE));
	m_cbTarget.AddString(theApp.multiLang->GetTextItem(TDS_SEARCH_USER));

	m_cbKey.EnableWindow(FALSE);

	m_cbMealType.AddString(theApp.multiLang->GetTextItem(TDS_SEARCH_ALL2));
	m_cbMealType.AddString(theApp.multiLang->GetTextItem(TDS_MEAL_BREAKFAST));
	m_cbMealType.AddString(theApp.multiLang->GetTextItem(TDS_MEAL_LUNCH));
	m_cbMealType.AddString(theApp.multiLang->GetTextItem(TDS_MEAL_DINNER));
	m_cbMealType.AddString(theApp.multiLang->GetTextItem(TDS_MEAL_LATESNACK));
	m_cbMealType.AddString(theApp.multiLang->GetTextItem(TDS_MEAL_SNACK));
	m_cbMealType.SetCurSel(0);

	m_cbResult.AddString(theApp.multiLang->GetTextItem(TDS_SEARCH_ALL2));
	m_cbResult.AddString(theApp.multiLang->GetTextItem(TDS_SUCCESS));
	m_cbResult.AddString(theApp.multiLang->GetTextItem(TDS_FAIL));
	m_cbResult.SetCurSel(0);

	m_lcMeal.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
//	m_lcMeal.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT); // Check Column
	m_lcMeal.InsertColumn(MEAL_HISTORY_STATSDATE, theApp.multiLang->GetTextItem(TDS_MEAL_DATE), LVCFMT_CENTER);
	m_lcMeal.InsertColumn(MEAL_HISTORY_DATE, theApp.multiLang->GetTextItem(TDS_TIME), LVCFMT_CENTER);
	m_lcMeal.InsertColumn(MEAL_HISTORY_TERMINALID, theApp.multiLang->GetTextItem(TDS_TERMINALID), LVCFMT_CENTER);
	m_lcMeal.InsertColumn(MEAL_HISTORY_USERID, theApp.multiLang->GetTextItem(TDS_USERID), LVCFMT_CENTER);
	m_lcMeal.InsertColumn(MEAL_HISTORY_USERNAME, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER);
	m_lcMeal.InsertColumn(MEAL_HISTORY_UNIQUEID, theApp.multiLang->GetTextItem(TDS_UNIQUEID), LVCFMT_CENTER);
	m_lcMeal.InsertColumn(MEAL_HISTORY_OFFICE, theApp.multiLang->GetTextItem(TDS_BRANCH), LVCFMT_CENTER);
	m_lcMeal.InsertColumn(MEAL_HISTORY_POST, theApp.multiLang->GetTextItem(TDS_DEPARTMENT), LVCFMT_CENTER);
	m_lcMeal.InsertColumn(MEAL_HISTORY_MEALTYPE, theApp.multiLang->GetTextItem(TDC_MEAL), LVCFMT_CENTER);
	m_lcMeal.InsertColumn(MEAL_HISTORY_MEALCNT, theApp.multiLang->GetTextItem(TDC_TIMES), LVCFMT_CENTER);
	m_lcMeal.InsertColumn(MEAL_HISTORY_MEALAMT, theApp.multiLang->GetTextItem(TDC_MONEY), LVCFMT_CENTER);
	m_lcMeal.InsertColumn(MEAL_HISTORY_RESULT, theApp.multiLang->GetTextItem(TDS_RESULT), LVCFMT_CENTER);
	m_lcMeal.SetRowHeight(11);
	GetDlgItem(IDC_ST_OFFICE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_BRANCH));
	GetDlgItem(IDC_ST_POST)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DEPARTMENT));

	// Row의 간격을 넓이기 위해 사용
	CImageList m_image;
	m_image.Create(1,15,ILC_COLORDDB,1,0); 
	m_lcMeal.SetImageList(&m_image,LVSIL_SMALL); 

	InitializeData();
	RefreshControls();

	ShowOfficePost(FALSE);

	UpdateData(FALSE);

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

HBRUSH CMealHistory::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	
	// TODO: Change any attributes of the DC here
	
	// TODO: Return a different brush if the default is not desired
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CMealHistory::OnBtClose() 
{
	// TODO: Add your control notification handler code here
	SendMessage(WM_CLOSE);
	
}

void CMealHistory::InitializeData()
{

	m_lcMeal.DeleteAllItems();
}

void CMealHistory::OnSelchangeCbTarget() 
{
	// TODO: Add your control notification handler code here
	UpdateData(TRUE);

	m_cbKey.ResetContent();
	if (!m_sTarget.Compare(theApp.multiLang->GetTextItem(TDS_SEARCH_DEPARTMENT)))
	{
		m_cbKey.EnableWindow(FALSE);
		ShowOfficePost(TRUE);
	}
	else if (!m_sTarget.Compare(theApp.multiLang->GetTextItem(TDS_SEARCH_GATE)))
	{
		m_cbKey.EnableWindow(TRUE);
		ShowOfficePost(FALSE);
	}
	else if (!m_sTarget.Compare(theApp.multiLang->GetTextItem(TDS_SEARCH_USER)))
	{
		m_cbKey.EnableWindow(TRUE);
		ShowOfficePost(FALSE);
	}
	else
	{
		m_cbKey.EnableWindow(FALSE);
		ShowOfficePost(FALSE);
	}
	ChangeKeyItemByTarget();

	UpdateData(FALSE);

}

void CMealHistory::ChangeKeyItemByTarget()
{
	CString str;
	CString sItem;
	CString sFormat;
	CString sTable;
	BYTE retVal = RSP_ERROR;
	BYTE retRead = RSP_ERROR;
	long d_id = 0;
	char d_code[SIZE_OFFICE_CODE+1] = {0,};
	long l_id = 0;
	char d_name[SIZE_NAME+1] = {0,};
	long l_name = 0;

	int nItem = 0;

	UpdateData(TRUE);

	if (!m_sTarget.Compare(theApp.multiLang->GetTextItem(TDS_SEARCH_DEPARTMENT)))
	{

		// 사업장
		SetCodeNameToCombo(GetDlgItem(IDC_CB_OFFICE), sc.listOffice);

		// 부서
		SetCodeNameToCombo(GetDlgItem(IDC_CB_POST), sc.listPost);
		
	}
	else if (m_sTarget.Compare(theApp.multiLang->GetTextItem(TDS_SEARCH_ALL2)))
	{
		if (!m_sTarget.Compare(theApp.multiLang->GetTextItem(TDS_SEARCH_GATE)))
		{
			str.Format("where L_FnMeal = 1 Order BY L_Id");
			sFormat.Format("%%0%dd %%s", sc.tidCipher);
			sTable = "tTerminal";


		}
		else if (!m_sTarget.Compare(theApp.multiLang->GetTextItem(TDS_SEARCH_USER)))
		{
			str.Format(" order by L_Id ");
			sFormat.Format("%%0%dd %%s", sc.uidCipher);
			sTable = "tUser";
		}

		retVal = theApp.udb.dbFetchRead(sTable, 2, str,
			"L_Id", COL_LONG, &d_id, sizeof LONG, &l_id,
			"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name);

		while(retVal == RSP_OK)
		{
			retVal = theApp.udb.dbFetchGet();
			if(retVal == RSP_OK)
			{
				sItem.Format(sFormat, d_id, d_name); 
				m_cbKey.AddString(sItem);
			}
		}
		if(retVal == RSP_ERROR )
		{
			theApp.udb.ErrorMessage("[FR:" + sTable + "] Fail to get " + sTable.Mid(1) + " List.!!!");
		}
		theApp.udb.dbFetchEnd();
	}


	UpdateData(FALSE);

}

void CMealHistory::OnBtSearch() 
{
	// TODO: Add your control notification handler code here
	CString sWhere;
	char d_statsdate[9] = {0,};
	char d_date[9] = {0,};
	char d_time[7] = {0,};
	long d_uid = 0, d_tid = 0;
	char d_name[31] = {0,};
	char d_unique[SIZE_UNIQUEID+1] = {0,};
	char d_office[SIZE_OFFICE_CODE+1] = {0,};
	char d_post[SIZE_POST_CODE+1] = {0,};
	char d_reason[3] = {0,};
	long d_mealType = -1;
	long d_mealCount = 0;
	long d_mealPay = 0;
	long d_result = 1;
	long len = 0;
	long l_statsdate = 0, l_date = 0, l_time = 0, l_name = 0, l_unique = 0, l_mealType = 0;
	long l_reason = 0, l_office = 0, l_post=0;
	BYTE retVal = 0;
	CString str;
	int i = 0;

	long nFoundCnt =0, nSuccess = 0, nFailed = 0, nMealCount = 0, nMealAmount = 0;

	UpdateData(TRUE);

	InitializeData();
	RefreshControls();

	sWhere = "";
	sWhere = sWhere + " WHERE a.C_Date = b.C_Date and a.C_Time = b.C_Time  ";
	sWhere = sWhere + " and a.L_TID = b.L_TID and a.L_UID = b.L_UID  ";

	MakeWhere(sWhere);

	TRACE1("sWhere : %s\n", sWhere);

	retVal = theApp.udb.dbFetchRead("tEnter a, tMealEnter b", 14, sWhere,
		"B.C_StatsDate",	COL_CHAR,	d_statsdate,	sizeof d_statsdate,	&l_statsdate,
		"a.C_Date",			COL_CHAR,	d_date,			sizeof d_date,		&l_date,
		"a.C_Time",			COL_CHAR,	d_time,			sizeof d_time,		&l_time,
		"a.L_TID",			COL_LONG,	&d_tid,			sizeof LONG,		&len,
		"a.L_UID",			COL_LONG,	&d_uid,			sizeof LONG,		&len,
		"a.C_Name",			COL_VCHAR,	d_name,			sizeof d_name,		&l_name,
		"a.C_Unique",		COL_VCHAR,	d_unique,		sizeof d_unique,	&l_unique,
		"a.C_Office",		COL_VCHAR,	d_office,		sizeof d_office,	&l_office,
		"a.C_Post",			COL_VCHAR,	d_post,			sizeof d_post,		&l_post,
		"b.L_mealType",		COL_LONG,	&d_mealType,	sizeof LONG,		&len,
		"b.L_mealCount",	COL_LONG,	&d_mealCount,	sizeof d_mealCount, &len,
		"b.L_mealPay",		COL_LONG,	&d_mealPay,		sizeof d_mealPay,	&len,
		"a.L_result",		COL_LONG,	&d_result,		sizeof d_result,	&len,
		"b.C_Reason",		COL_CHAR,	d_reason,		sizeof d_reason,	&l_reason);

	if (retVal == RSP_OK)
	{ 
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			str.Format("%c%c%c%c-%c%c-%c%c", 
				d_statsdate[0], d_statsdate[1], d_statsdate[2], d_statsdate[3], d_statsdate[4], d_statsdate[5], d_statsdate[6], d_statsdate[7]);
			m_lcMeal.InsertItem(i, str);
			str.Format("%c%c%c%c-%c%c-%c%c %c%c:%c%c:%c%c", 
				d_date[0], d_date[1], d_date[2], d_date[3], d_date[4], d_date[5], d_date[6], d_date[7],
				d_time[0], d_time[1], d_time[2], d_time[3], d_time[4], d_time[5]);
			m_lcMeal.SetItemText(i, MEAL_HISTORY_DATE, str);
			str = Val2Str(d_tid, sc.tidCipher);
			m_lcMeal.SetItemText(i, MEAL_HISTORY_TERMINALID, str);
			if (d_uid > 0 ) {
				str = Val2Str(d_uid, sc.uidCipher);
			}
			else {
				str.Empty();
			}
			m_lcMeal.SetItemText(i, MEAL_HISTORY_USERID, str);
			m_lcMeal.SetItemText(i, MEAL_HISTORY_USERNAME, d_name);
			m_lcMeal.SetItemText(i, MEAL_HISTORY_UNIQUEID, d_unique);
			m_lcMeal.SetItemText(i, MEAL_HISTORY_OFFICE, GetCodeNameString(sc.listOffice, d_office));
			m_lcMeal.SetItemText(i, MEAL_HISTORY_POST, GetCodeNameString(sc.listPost, d_post));
			
			switch(d_mealType)
			{
			case 0:
				str.Format("%s", theApp.multiLang->GetTextItem(TDS_MEAL_BREAKFAST));
				break;
			case 1:
				str.Format("%s", theApp.multiLang->GetTextItem(TDS_MEAL_LUNCH));
				break;
			case 2:
				str.Format("%s", theApp.multiLang->GetTextItem(TDS_MEAL_DINNER));
				break;
			case 3:
				str.Format("%s", theApp.multiLang->GetTextItem(TDS_MEAL_LATESNACK));
				break;
			case 4:
				str.Format("%s", theApp.multiLang->GetTextItem(TDS_MEAL_SNACK));
				break;
			default:
				str.Empty();
				break;
			}
			m_lcMeal.SetItemText(i,MEAL_HISTORY_MEALTYPE, str);
			str.Format("%d", d_mealCount);
			m_lcMeal.SetItemText(i,MEAL_HISTORY_MEALCNT, str);
			str.Format("%d", d_mealPay);
			m_lcMeal.SetItemText(i,MEAL_HISTORY_MEALAMT, str);
			if (d_result == 0) {
				str.Format("%s", theApp.multiLang->GetTextItem(TDS_SUCCESS));
				nMealCount += d_mealCount;
				nMealAmount += d_mealPay;
				nSuccess++;
			}
			else {

				if(!strcmp(d_reason, "01"))
				{
					str = theApp.multiLang->GetTextItem(TDS_INVALID_USER);
				}
				else if (!strcmp(d_reason, "02"))
				{
					str = theApp.multiLang->GetTextItem(TDS_MATCHING_FAILED);
				}
				else if (!strcmp(d_reason, "03"))
				{
					str = theApp.multiLang->GetTextItem(TDS_NO_PERMISSION);
				}
				else if (!strcmp(d_reason, "04"))
				{
					str = theApp.multiLang->GetTextItem(TDS_CAPTURE_FAILED);
				}
				else if (!strcmp(d_reason, "05"))
				{
					str = theApp.multiLang->GetTextItem(TDS_DUPLICATE);
				}
				else if (!strcmp(d_reason, "06"))
				{
					str = theApp.multiLang->GetTextItem(TDS_BAD_PASSBACK);
				}
				else if (!strcmp(d_reason, "09"))
				{
					str = theApp.multiLang->GetTextItem(TDS_FACE_DETECTION);
				}
				else if (!strcmp(d_reason, "10"))
				{
					str = theApp.multiLang->GetTextItem(TDC_BLACKLIST_ATTEMPT);
				}
				else if (!strcmp(d_reason, "11"))
				{
					str = theApp.multiLang->GetTextItem(TDS_FAIL_MEALPAY);
				}
				else if(!strcmp(d_reason, "12"))
				{
					str = theApp.multiLang->GetTextItem(TDS_FAIL_MEALTIME);
				}
				else if(!strcmp(d_reason, "13"))
				{
					str = theApp.multiLang->GetTextItem(TDS_FAIL_NOT_EXISTS_MEALCODE);
				}
				else if(!strcmp(d_reason, "14"))
				{
					str = theApp.multiLang->GetTextItem(TDS_FAIL_PERIOD);
				}
				else if(!strcmp(d_reason, "15"))
				{
					str = theApp.multiLang->GetTextItem(TDS_FAIL_MEAL_LIMIT);
				}
				else if(!strcmp(d_reason, "16"))
				{
					str = theApp.multiLang->GetTextItem(TDS_FAIL_DAY_LIMIT);
				}
				else if(!strcmp(d_reason, "17"))
				{
					str = theApp.multiLang->GetTextItem(TDS_FAIL_MONTH_LIMIT);
				}
				else
				{
					str.Format("%s", theApp.multiLang->GetTextItem(TDS_FAIL));
				}
				
				nFailed++;
			}
			m_lcMeal.SetItemText(i,MEAL_HISTORY_RESULT, str);
			i++;
		}
		
	}
	theApp.udb.dbFetchEnd();
	m_edResult.Format("%s(%d)   %s(%d) %s(%d)  %s(%d) %s(%d)",
		theApp.multiLang->GetTextItem(TDS_MEAL_FOUND_COUNT), i,
		theApp.multiLang->GetTextItem(TDS_SUCCESS), nSuccess,
		theApp.multiLang->GetTextItem(TDS_FAIL), nFailed,
		theApp.multiLang->GetTextItem(TDS_MEAL_COUNT), nMealCount,
		theApp.multiLang->GetTextItem(TDS_MEAL_AMOUNT), nMealAmount);

	UpdateData(FALSE);


}

void CMealHistory::ShowOfficePost(BOOL bShow)
{
	if (bShow) 
	{
		MoveToWindow(GetDlgItem(IDC_CB_TARGET), GetDlgItem(IDC_ST_OFFICE));
		MoveToWindow(GetDlgItem(IDC_ST_OFFICE), GetDlgItem(IDC_CB_OFFICE));
		MoveToWindow(GetDlgItem(IDC_CB_OFFICE), GetDlgItem(IDC_ST_POST));
		MoveToWindow(GetDlgItem(IDC_ST_POST), GetDlgItem(IDC_CB_POST));

		GetDlgItem(IDC_ST_OFFICE)->ShowWindow(SW_SHOW);
		GetDlgItem(IDC_ST_POST)->ShowWindow(SW_SHOW);
		GetDlgItem(IDC_CB_OFFICE)->ShowWindow(SW_SHOW);
		GetDlgItem(IDC_CB_POST)->ShowWindow(SW_SHOW);


		GetDlgItem(IDC_ST_KEY)->ShowWindow(SW_HIDE);
		GetDlgItem(IDC_CB_KEY)->ShowWindow(SW_HIDE);

	}
	else
	{
		GetDlgItem(IDC_ST_OFFICE)->ShowWindow(SW_HIDE);
		GetDlgItem(IDC_ST_POST)->ShowWindow(SW_HIDE);
		GetDlgItem(IDC_CB_OFFICE)->ShowWindow(SW_HIDE);
		GetDlgItem(IDC_CB_POST)->ShowWindow(SW_HIDE);

		GetDlgItem(IDC_ST_KEY)->ShowWindow(SW_SHOW);
		GetDlgItem(IDC_CB_KEY)->ShowWindow(SW_SHOW);
	}

}

void CMealHistory::MoveToWindow(CWnd *pSrcWin, CWnd *pDstWin)
{
	CRect rect;
	long nTop = 0;
	long nLeft = 0;
	long nWidth = 0;
	long nHeight = 0;

	pSrcWin->GetWindowRect(&rect);
	ScreenToClient(&rect);
	nTop = rect.top;
	nLeft = rect.right+6;
	pDstWin->GetWindowRect(&rect);
	ScreenToClient(&rect);
	nWidth = rect.Width();
	nHeight = rect.Height();
	rect.top = nTop;
	rect.left = nLeft;
	rect.right = nLeft + nWidth;
	rect.bottom = nTop + nHeight;
	pDstWin->MoveWindow(&rect);

}

void CMealHistory::MakeWhere(CString &strWhere)
{
	CString szTemp("");
	int	nId = 0;

	if (m_dtTime1.GetTime(m_tmTime1) == GDT_VALID)
	{

		szTemp.Format(" AND (a.C_Date > '%04d%02d%02d' OR (a.C_Date = '%04d%02d%02d' AND a.C_Time >= '%02d%02d00' ) ) ",
			m_tmTime1.GetYear(), m_tmTime1.GetMonth(), m_tmTime1.GetDay(),
			m_tmTime1.GetYear(), m_tmTime1.GetMonth(), m_tmTime1.GetDay(),
			m_tmTime1.GetHour(), m_tmTime1.GetMinute());
		strWhere += szTemp;

	}
	if (m_dtTime2.GetTime(m_tmTime2) == GDT_VALID)
	{
		szTemp.Format(" AND (a.C_Date < '%04d%02d%02d' OR (a.C_Date = '%04d%02d%02d' AND a.C_Time <= '%02d%02d59' ) ) ",
			m_tmTime2.GetYear(), m_tmTime2.GetMonth(), m_tmTime2.GetDay(),
			m_tmTime2.GetYear(), m_tmTime2.GetMonth(), m_tmTime2.GetDay(),
			m_tmTime2.GetHour(), m_tmTime2.GetMinute());
		strWhere += szTemp;
	}

	if (!m_sTarget.Compare(theApp.multiLang->GetTextItem(TDS_SEARCH_DEPARTMENT)))
	{
		if (m_sOffice.Compare("")) 
		{
			szTemp.Format(" AND a.C_Office = '%s' ", m_sOffice.Left(GetCodeSize(m_sOffice)));
			strWhere += szTemp;
		}
		if (m_sPost.Compare(""))
		{
			szTemp.Format(" AND a.C_Post = '%s' ", m_sPost.Left(GetCodeSize(m_sPost)));
			strWhere += szTemp;
		}
		
	}
	else if (!m_sTarget.Compare(theApp.multiLang->GetTextItem(TDS_SEARCH_GATE)))
	{
		if (m_sKey.Compare(""))
		{
			nId = atoi(m_sKey.Mid(0, sc.tidCipher));
			szTemp.Format(" AND a.L_TID = %d ", nId);
			strWhere += szTemp;
		}
	}
	else if (!m_sTarget.Compare(theApp.multiLang->GetTextItem(TDS_SEARCH_USER)))
	{
		if (m_sKey.Compare(""))
		{
			nId = atoi(m_sKey.Mid(0, sc.uidCipher));
			szTemp.Format(" AND a.L_UID = %d ", nId);
			strWhere += szTemp;
		}
	}

	if (m_sMealType.Compare(""))
	{
		if (!m_sMealType.Compare(theApp.multiLang->GetTextItem(TDS_MEAL_BREAKFAST)))
		{
			szTemp = " AND b.L_MealType = 0 ";
			strWhere += szTemp;
		}
		else if (!m_sMealType.Compare(theApp.multiLang->GetTextItem(TDS_MEAL_LUNCH)))
		{
			szTemp = " AND b.L_MealType = 1 ";
			strWhere += szTemp;
		}
		else if (!m_sMealType.Compare(theApp.multiLang->GetTextItem(TDS_MEAL_DINNER)))
		{
			szTemp = " AND b.L_MealType = 2 ";
			strWhere += szTemp;
		}
		else if (!m_sMealType.Compare(theApp.multiLang->GetTextItem(TDS_MEAL_LATESNACK)))
		{
			szTemp = " AND b.L_MealType = 3 ";
			strWhere += szTemp;
		}
		else if (!m_sMealType.Compare(theApp.multiLang->GetTextItem(TDS_MEAL_SNACK)))
		{
			szTemp = " AND b.L_MealType = 4 ";
			strWhere += szTemp;
		}
	}

	if (m_sResult.Compare(""))
	{
		if (!m_sResult.Compare(theApp.multiLang->GetTextItem(TDS_SUCCESS)))
		{
			szTemp = " AND a.L_Result = 0 ";
			strWhere += szTemp;
		}
		else if (!m_sResult.Compare(theApp.multiLang->GetTextItem(TDS_FAIL)))
		{
			szTemp = " AND a.L_Result <> 0 ";
			strWhere += szTemp;
		}
	}

	strWhere += " ORDER BY a.C_Date, a.C_Time ";

}

void CMealHistory::OnBtExcel() 
{
	// TODO: Add your control notification handler code here
//	CString sPath;
//	CString sFilter = "Text Files (*.csv;*.txt) |*.csv;*.txt||";
//	CTime time = CTime::GetCurrentTime();
//	CString sName;
//	sName.Format("OUPUT_MEALRESULT_%04d%02d%02d.csv", time.GetYear(), time.GetMonth(), time.GetDay());
//
//	CFileDialog dlgOpen(FALSE, "CSV", sName, OFN_HIDEREADONLY | OFN_OVERWRITEPROMPT, (LPCTSTR)sFilter, this );
//
//	if(dlgOpen.DoModal() == IDOK)
//	{
//		sPath = dlgOpen.GetPathName();
//		if(WriteGridToFile(m_grList, sPath)) AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_FILESAVE));
//		else AfxMessageBox("Please, Check file.!!!");
//	}

	m_hWait = CreateDialog(AfxGetInstanceHandle(), MAKEINTRESOURCE(IDD_PLEASEWAIT), this->m_hWnd, dlgProc);
 
	CString sPath;
	CString sFilter = "Text Files (*.csv;*.txt) |*.csv;*.txt||";

	CString sName;
	sName.Format("OUPUT_MEALRESULT_%04d%02d%02d-%04d%02d%02d.csv", 
		m_tmTime1.GetYear(), m_tmTime1.GetMonth(), m_tmTime1.GetDay(), 
		m_tmTime2.GetYear(), m_tmTime2.GetMonth(), m_tmTime2.GetDay());

	CFileDialog dlgOpen(FALSE, "CSV", sName, OFN_HIDEREADONLY | OFN_OVERWRITEPROMPT, (LPCTSTR)sFilter, this );

	if(dlgOpen.DoModal() == IDOK)
	{
		sPath = dlgOpen.GetPathName();
		SaveTextFile(sPath);
	}

	if(m_hWait) ::EndDialog(m_hWait, TRUE);
	m_hWait = NULL;
	
}

void CMealHistory::SaveTextFile(CString sPath)
{
	HANDLE	hwFile = NULL;
	char	szBuf[4096];
	DWORD	dwActBytes;
	char	szCol[15][51]; ZeroMemory(szCol, sizeof(szCol));
	int		i = 0, j = 0;
	int		nCol = 9;
	int     nTotal = 0 , nTitlePos = 0;

	hwFile = CreateFile(sPath, GENERIC_READ | GENERIC_WRITE,
					   0, //FILE_SHARE_READ,
					   (LPSECURITY_ATTRIBUTES) NULL,
					   CREATE_ALWAYS,
					   FILE_ATTRIBUTE_NORMAL,
					   (HANDLE) NULL);


	if(hwFile == INVALID_HANDLE_VALUE) 
	{
		char *ptr = NULL;
		FormatMessage(
			FORMAT_MESSAGE_ALLOCATE_BUFFER |
			FORMAT_MESSAGE_FROM_SYSTEM,
			0,
			GetLastError(),
			0,
			(char *)&ptr,
			1024,
			NULL);

		AfxMessageBox(ptr);
		LocalFree(ptr);
		return;
	}


	// Title 출력
	// List 내용 출력
	CString strMealStatsDate, strMealDate, strTid, strUid, strName, strUnique;
	CString strOffice, strPost;
	CString strMealType, strMealCount, strMealAmt, strResult;

	int nCount = m_lcMeal.GetItemCount();
	for(i = 0; i < nCount; i ++)
	{
		strMealStatsDate = m_lcMeal.GetItemText(i,MEAL_HISTORY_STATSDATE);
		strMealDate = m_lcMeal.GetItemText(i,MEAL_HISTORY_DATE);
		strTid = m_lcMeal.GetItemText(i,MEAL_HISTORY_TERMINALID);
		strUid = m_lcMeal.GetItemText(i,MEAL_HISTORY_USERID);
		strName = m_lcMeal.GetItemText(i,MEAL_HISTORY_USERNAME);
		strUnique = m_lcMeal.GetItemText(i,MEAL_HISTORY_UNIQUEID);
		strOffice = m_lcMeal.GetItemText(i,MEAL_HISTORY_OFFICE);
		strPost = m_lcMeal.GetItemText(i,MEAL_HISTORY_POST);
		strMealType = m_lcMeal.GetItemText(i,MEAL_HISTORY_MEALTYPE);
		strMealCount = m_lcMeal.GetItemText(i,MEAL_HISTORY_MEALCNT);
		strMealAmt = m_lcMeal.GetItemText(i,MEAL_HISTORY_MEALAMT);
		strResult = m_lcMeal.GetItemText(i,MEAL_HISTORY_RESULT);

		sprintf(szBuf, " %s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s\r\n",
				strMealStatsDate, strMealDate, strTid, strUid, strName, strUnique,
				strOffice, strPost,
				strMealType, strMealCount, strMealAmt, strResult);
		WriteFile(hwFile, szBuf, strlen(szBuf), &dwActBytes, NULL);
	}

	CloseHandle(hwFile);

//	m_status = theApp.multiLang->GetTextItem(TDS_DONE_FILESAVE);
}


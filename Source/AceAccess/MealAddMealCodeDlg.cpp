// MealAddMealCodeDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "MealAddMealCodeDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "ViewMeal.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CMealAddMealCodeDlg dialog


CMealAddMealCodeDlg::CMealAddMealCodeDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CMealAddMealCodeDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CMealAddMealCodeDlg)
	m_sCode = _T("");
	m_sName = _T("");
	m_tmDate1 = 0;
	m_tmDate2 = 0;
	m_bPeriod = FALSE;
	m_nDayLimit = 0;
	m_nMonthLimit = 0;
	//}}AFX_DATA_INIT
}


void CMealAddMealCodeDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CMealAddMealCodeDlg)
	DDX_Control(pDX, IDC_LIST_MEALCODE, m_lstList);
	DDX_Control(pDX, IDC_CB_CODE, m_cbCode);
	DDX_CBString(pDX, IDC_CB_CODE, m_sCode);
	DDX_Text(pDX, IDC_ED_NAME, m_sName);
	DDX_DateTimeCtrl(pDX, IDC_DT_DATE1, m_tmDate1);
	DDX_DateTimeCtrl(pDX, IDC_DT_DATE2, m_tmDate2);
	DDX_Check(pDX, IDC_CK_PERIOD, m_bPeriod);
	DDX_Text(pDX, IDC_ED_DAYLIMIT, m_nDayLimit);
	DDV_MinMaxUInt(pDX, m_nDayLimit, 0, 99);
	DDX_Text(pDX, IDC_ED_MONTHLIMIT, m_nMonthLimit);
	DDV_MinMaxUInt(pDX, m_nMonthLimit, 0, 9999);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CMealAddMealCodeDlg, CDialog)
	//{{AFX_MSG_MAP(CMealAddMealCodeDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_CK_PERIOD, OnCkPeriod)
	ON_CBN_SELCHANGE(IDC_CB_CODE, OnSelchangeCbCode)
	ON_BN_CLICKED(IDC_BT_RESET, OnBtReset)
	ON_BN_CLICKED(IDC_BT_MODIFY, OnBtModify)
	ON_BN_CLICKED(IDC_BT_REMOVE, OnBtRemove)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMealAddMealCodeDlg message handlers

BOOL CMealAddMealCodeDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();
	
	m_lstList.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lstList.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	m_lstList.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_LEFT, 50);
	m_lstList.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 100);
	m_lstList.InsertColumn(3, theApp.multiLang->GetTextItem(TDC_MEAL), LVCFMT_LEFT, 100);
	m_lstList.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_MEAL_MEAL_LIMIT), LVCFMT_LEFT, 50);
	m_lstList.InsertColumn(5, theApp.multiLang->GetTextItem(TDS_MEAL_MEAL_TIME), LVCFMT_CENTER, 150);

	RefreshData();

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

HBRUSH CMealAddMealCodeDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CMealAddMealCodeDlg::RefreshControls()
{


	SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL_ADD_MEALCODE));
	
	GetDlgItem(IDC_ST_LIMIT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SET_MEALLIMIT));
	GetDlgItem(IDC_ST_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));
	GetDlgItem(IDC_ST_DAYLIMIT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL_DAY_LIMIT));
	GetDlgItem(IDC_ST_MONTHLIMIT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL_MONTH_LIMIT));
	GetDlgItem(IDC_CK_PERIOD)->SetWindowText(theApp.multiLang->GetTextItem(TDC_PERIOD));

	GetDlgItem(IDC_BT_MODIFY)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SET));
	GetDlgItem(IDC_BT_REMOVE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DELETE));
	GetDlgItem(IDC_BT_RESET)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INITIALIZATION));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CLOSE));

	GetDlgItem(IDC_ST_MEALCODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL_ADD_CODE));

	((CEdit *)GetDlgItem(IDC_ED_DAYLIMIT))->SetLimitText(2);
	((CEdit *)GetDlgItem(IDC_ED_MONTHLIMIT))->SetLimitText(4);

	m_tmDate1.Format("%Y-%m-%d");
	m_tmDate2.Format("%Y-%m-%d");
	m_cbCode.LimitText(SIZE_CODE4);

}

void CMealAddMealCodeDlg::RefreshData()
{
	CString sWhere;
	CString sQry;
	CString str;
	CString sDiv1, sDiv2;
	char szCode[SIZE_CODE4+1] = {0,};
	char szName[SIZE_NAME+1] = {0,};
//	char szMealType[3] = {0,};
	long nMealType = -1;
	long nMealLimit = 0;
	char szMealTime1[6] = {0,};
	char szMealTime2[6] = {0,};
	long l_szCode=0, l_szName=0, l_szMealType=0, l_szMealTime1=0, l_szMealTime2=0, len=0;
	CTime tm = CTime::GetCurrentTime();

	int i = 0;

	BYTE retVal = RSP_ERROR;

	UpdateData(TRUE);

	sWhere = " WHERE C_Code <> '****' ORDER BY C_Code";

	retVal = theApp.udb.dbFetchRead("tMealType", 1, sWhere,
		"C_Code",		COL_CHAR,	szCode,			sizeof szCode,		&l_szCode
		);
	
	
	if (retVal == RSP_OK)
	{
		m_cbCode.ResetContent();
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			m_cbCode.AddString(szCode);
		}
	}
	theApp.udb.dbFetchEnd();

	
	m_lstList.DeleteAllItems();

	sWhere = " ORDER BY C_Code ";

	retVal = theApp.udb.dbFetchRead("iMeal", 6, sWhere,
		"C_Code",		COL_CHAR,	szCode,			sizeof szCode,		&l_szCode,
		"C_Name",		COL_CHAR,	szName,			sizeof szName,		&l_szName,
		"L_MealType",	COL_LONG,	&nMealType,		sizeof LONG,		&len,
		"L_MealLimit",	COL_LONG,	&nMealLimit,	sizeof LONG,		&len,
		"C_MealTime1",	COL_CHAR,	szMealTime1,	sizeof szMealTime1, &l_szMealTime1,
		"C_MealTime2",	COL_CHAR,	szMealTime2,	sizeof szMealTime2, &l_szMealTime2
		);

	if (retVal == RSP_OK)
	{
		m_lstList.DeleteAllItems();
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			m_lstList.InsertItem(i, "");
			m_lstList.SetItemText(i, 1, szCode);
			m_lstList.SetItemText(i, 2, szName);
			switch(nMealType)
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
			}

			m_lstList.SetItemText(i, 3, str);
			str.Format("%d", nMealLimit);
			m_lstList.SetItemText(i, 4, str);
			sDiv1 = "", sDiv2 = "";
			if (szMealTime1[0] == '+') sDiv1 = "+";
			if (szMealTime2[0] == '+') sDiv2 = "+";
			str.Format("%s%c%c:%c%c ~ %s%c%c:%c%c", 
				sDiv1,szMealTime1[1],szMealTime1[2],szMealTime1[3],szMealTime1[4],
				sDiv2,szMealTime2[1],szMealTime2[2],szMealTime2[3],szMealTime2[4]);
			m_lstList.SetItemText(i, 5, str);

			i++;

		}
	}
	theApp.udb.dbFetchEnd();

	m_nDayLimit = 0;
	m_nMonthLimit = 0;
	m_sName = "";

	m_tmDate1 = tm;
	m_tmDate2 = tm;

	GetDlgItem(IDC_DT_DATE1)->EnableWindow(FALSE);
	GetDlgItem(IDC_DT_DATE2)->EnableWindow(FALSE);
	m_bPeriod  = FALSE;

	UpdateData(FALSE);

}

void CMealAddMealCodeDlg::OnBtClose() 
{
	this->SendMessage(WM_CLOSE);	
}

void CMealAddMealCodeDlg::OnCkPeriod() 
{
	UpdateData(TRUE);

	GetDlgItem(IDC_DT_DATE1)->EnableWindow(m_bPeriod);
	GetDlgItem(IDC_DT_DATE2)->EnableWindow(m_bPeriod);

}

void CMealAddMealCodeDlg::OnSelchangeCbCode() 
{
	CString sWhere;
	CString	str;
	CTime tm;
	char szCode[SIZE_CODE4+1] = {0,};
	char szCode2[SIZE_CODE4+1] = {0,};
	char szName[SIZE_NAME+1] = {0,};
	char szPeriod[20] = {0,};
	long nDayLimit = 0, nMonthLimit = 0;
	long l_szName = 0, l_szCode = 0, l_szPeriod = 0;
	long len = 0;
	BYTE retVal = RSP_ERROR;
	int i = 0;
	int nYear=0, nMonth=0, nDay=0;

	char szbuffer[100] = {0,};
	
	UpdateData(TRUE);

	for (i =0; i < m_lstList.GetItemCount(); i++)
	{
		m_lstList.SetCheck(i, FALSE);
	}

	m_cbCode.GetLBText(m_cbCode.GetCurSel(), szCode);


	sWhere.Format(" WHERE C_Code = '%s' ", szCode);

	retVal = theApp.udb.dbRecordRead("tMealType", 4, sWhere,
		"C_NAME",		COL_CHAR,	szName,			sizeof szName,	&l_szName,
		"L_DayLimit",	COL_LONG,	&nDayLimit,		sizeof LONG,	&len,
		"L_MonthLimit",	COL_LONG,	&nMonthLimit,	sizeof LONG,	&len,
		"C_Period",		COL_CHAR,	szPeriod,		sizeof szPeriod,	&l_szPeriod);

	if (retVal == RSP_OK)
	{
		m_sName = szName;
		m_sCode = szCode;
	//	str.Format("%d", nDayLimit);
	//	m_sDayLimit = str;
		m_nDayLimit = nDayLimit;
	//	str.Format("%d", nMonthLimit);
	//	m_sMonthLimit = str;
		m_nMonthLimit = nMonthLimit;

		if (strlen(szPeriod) == 19)
		{
			if (szPeriod[0] == 'Y')
			{
				m_bPeriod = TRUE;
				GetDlgItem(IDC_DT_DATE1)->EnableWindow(TRUE);
				GetDlgItem(IDC_DT_DATE2)->EnableWindow(TRUE);
			}
			else
			{
				m_bPeriod = FALSE;
				GetDlgItem(IDC_DT_DATE1)->EnableWindow(FALSE);
				GetDlgItem(IDC_DT_DATE2)->EnableWindow(FALSE);
			}
			PeriodSringToCTime(szPeriod, m_tmDate1, m_tmDate2);
		}

		UpdateData(FALSE);

		sWhere.Format(" WHERE C_Code1 = '%s' ORDER BY C_Code2 ", szCode);

		retVal = theApp.udb.dbFetchRead("tMealInfo", 1, sWhere,
			"C_Code2", COL_CHAR,	szCode2,	sizeof szCode2,		&l_szCode);

		if (retVal == RSP_OK)
		{
			while(theApp.udb.dbFetchGet() == RSP_OK)
			{
				for (i = 0; i < m_lstList.GetItemCount(); i++)
				{
					if (!m_lstList.GetItemText(i,1).Compare(szCode2))
					{
						m_lstList.SetCheck(i, TRUE);
						break;
					}
				}
			}
		}
		theApp.udb.dbFetchEnd();

	}
	
}

void CMealAddMealCodeDlg::DateStringToCTime(char *szDate, CTime &tmDate)
{
	char szBuffer[100] = {0,};
	int nYear = 0, nMonth = 0, nDay;

	if (strlen(szDate) != 8 || !strcmp(szDate, "00000000"))
	{
		tmDate = CTime::GetCurrentTime();
		return;
	}


	strncpy(szBuffer, &szDate[0], 4);
	szBuffer[4] = NULL;
	nYear = atoi(szBuffer);

	strncpy(szBuffer, &szDate[4], 2);
	szBuffer[2] = NULL;
	nMonth = atoi(szBuffer);

	strncpy(szBuffer, &szDate[6], 2);
	szBuffer[2] = NULL;
	nDay = atoi(szBuffer);

	tmDate = CTime(nYear, nMonth, nDay, 0, 0, 0);

}

void CMealAddMealCodeDlg::PeriodSringToCTime(char *szPeriod, CTime &tm1, CTime &tm2)
{
	char szBuffer[100] = {0,};

	if (strlen(szPeriod)  != 19)
	{
		tm1 = CTime();
		tm2 = CTime();

		return;
	}

	strncpy(szBuffer, &szPeriod[2], 8);
	szBuffer[8] = NULL;
	DateStringToCTime(szBuffer, tm1);

	strncpy(szBuffer, &szPeriod[11], 8);
	szBuffer[8] = NULL;
	DateStringToCTime(szBuffer, tm2);

}

void CMealAddMealCodeDlg::OnBtReset() 
{

	RefreshData();
}

void CMealAddMealCodeDlg::OnBtModify() 
{

	CString sWhere;
	CString sQry;
	char szCode[SIZE_CODE4+1] = {0,};
	char szCode2[SIZE_CODE4+1] = {0,};
	char szPeriod[20] = {0,};

	long l_szCode = 0;
	int i = 0;
	int nJob = 0;
	BOOL IsSuccess = FALSE;

	BYTE retVal = RSP_ERROR;

	UpdateData(TRUE);

	CString strVal;
	GetDlgItem(IDC_ED_DAYLIMIT)->GetWindowText(strVal);
	if(strVal.IsEmpty())
	{		
//		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_NUMERIC));
		GetDlgItem(IDC_ED_DAYLIMIT)->SetFocus();
		return ;
	}
	GetDlgItem(IDC_ED_MONTHLIMIT)->GetWindowText(strVal);
	if(strVal.IsEmpty())
	{
//		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_NUMERIC));
		GetDlgItem(IDC_ED_MONTHLIMIT)->SetFocus();
		return ;
	}


	if(!IsRightCode(m_sCode, 4)) 
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_CODEINVALID));
		return;
	}

	m_sCode.TrimLeft(' ');
	if (m_sCode == "") return;

	if(m_tmDate1 > m_tmDate2)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_ERR_PERIOD));
		return ;
	}


	sprintf(szPeriod, "%c/%04d%02d%02d/%04d%02d%02d",
		(m_bPeriod ? 'Y': 'N'), 
		m_tmDate1.GetYear(), m_tmDate1.GetMonth(), m_tmDate1.GetDay(),
		m_tmDate2.GetYear(), m_tmDate2.GetMonth(), m_tmDate2.GetDay());

	sWhere.Format(" WHERE C_Code = '%s' ", m_sCode.GetBuffer(0));

	retVal = theApp.udb.dbRecordRead("tMealType", 1, sWhere,
		"C_Code", COL_CHAR, szCode, sizeof szCode, &l_szCode);

	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
	if (retVal == RSP_OK)
	{
#if 1	//hwang
		sQry.Format("UPDATE tMealType SET C_Name = '%s', L_DayLimit = %d, L_MonthLimit= %d, C_Period = '%s' WHERE C_Code = '%s' ",
			m_sName.GetBuffer(0), m_nDayLimit, m_nMonthLimit, szPeriod, szCode);
#else
		sQry.Format("UPDATE tMealType SET C_Name = '%s', L_DayLimit = %s, L_MonthLimit= %s, C_Period = '%s' WHERE C_Code = '%s' ",
			m_sName.GetBuffer(0), m_sDayLimit.GetBuffer(0), m_sMonthLimit.GetBuffer(0), szPeriod, szCode);
#endif

		nJob = 2;

	}
	else 
	{
#if 1	//hwang
		sQry.Format("INSERT INTO tMealType (C_Code, C_Name, L_DayLimit, l_MonthLimit, C_Period) VALUES ('%s', '%s', %d, %d, '%s') ",
			m_sCode.GetBuffer(0), m_sName.GetBuffer(0), m_nDayLimit, m_nMonthLimit, szPeriod);
#else
		sQry.Format("INSERT INTO tMealType (C_Code, C_Name, L_DayLimit, l_MonthLimit, C_Period) VALUES ('%s', '%s', %s, %s, '%s') ",
			m_sCode.GetBuffer(0), m_sName.GetBuffer(0), m_sDayLimit.GetBuffer(0), m_sMonthLimit.GetBuffer(0), szPeriod);
#endif
		nJob = 1;

	}

	retVal = theApp.udb.dbExecuteQuery(sQry);

	if (retVal == RSP_OK)
	{

		sQry.Format("DELETE FROM tMealInfo WHERE C_Code1 = '%s' ", szCode);
		retVal = theApp.udb.dbExecuteQuery(sQry);
		if (retVal == RSP_OK) 
		{
			IsSuccess = TRUE;
			for (i = 0; i < m_lstList.GetItemCount(); i++)
			{
				if (m_lstList.GetCheck(i))
				{
					sQry.Format(" INSERT INTO tMealInfo (C_Code1, C_Code2) VALUES ('%s', '%s')",
						m_sCode.GetBuffer(0), m_lstList.GetItemText(i,1).GetBuffer(0));
					retVal = theApp.udb.dbExecuteQuery(sQry);
					if (retVal == RSP_ERROR)
					{
						IsSuccess = FALSE;
						break;
					}
				}
			}
		}
		else
		{
			IsSuccess = FALSE;
		}
	}

	if (IsSuccess)
	{
		theApp.udb.dbExecuteTransact(SQL_COMMIT);
		switch(nJob)
		{
		case 1:
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_REGIST));
			break;
		case 2:
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_MODIFY));
			break;
		default:
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_SETTING));
			break;
		}
	}
	else
	{
		theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_SETTING));
	}
	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);

	RefreshData();
	OnSelchangeCbCode();

	((CViewMeal*)theApp.pChildView[VIEW_MEAL])->GetMealCode();

		
}

void CMealAddMealCodeDlg::OnBtRemove() 
{
	CString sQry;
	BYTE retVal = RSP_ERROR;
	BOOL IsSuccess = FALSE;

	
	UpdateData(TRUE);

	m_sCode.TrimLeft(' ');
	if (m_sCode == "") 
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_NONE_SELECTRECORD));
		return;
	}

	if (AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CONF_DELETE), MB_OKCANCEL) == IDCANCEL) return;
	
	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
	sQry.Format(" DELETE FROM tMealType WHERE C_Code = '%s'" , m_sCode.GetBuffer(0));
	retVal = theApp.udb.dbExecuteQuery(sQry);
	if (retVal == RSP_OK)
	{
		sQry.Format(" DELETE FROM tMealInfo WHERE C_Code1 = '%s' ", m_sCode.GetBuffer(0));
		retVal = theApp.udb.dbExecuteQuery(sQry);
		if (retVal == RSP_OK)
		{
			IsSuccess = TRUE;
		}
	}

	if (IsSuccess)
	{
		theApp.udb.dbExecuteTransact(SQL_COMMIT);
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_DONE_DELETE));
	}
	else
	{
		theApp.udb.dbExecuteTransact(SQL_ROLLBACK);
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_REMOVE));
	}
	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_ON);

	RefreshData();
	OnSelchangeCbCode();

	((CViewMeal*)theApp.pChildView[VIEW_MEAL])->GetMealCode();

}

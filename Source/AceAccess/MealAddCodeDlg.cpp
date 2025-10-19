// MealAddCodeDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "MealAddCodeDlg.h"
#include "ViewMeal.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CMealAddCodeDlg dialog


CMealAddCodeDlg::CMealAddCodeDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CMealAddCodeDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CMealAddCodeDlg)
	m_sMealType = _T("");
	m_sName = _T("");
	m_sCode = _T("");
	m_sTime1 = _T("");
	m_sTime2 = _T("");
	m_nMealLimit = 0;
	//}}AFX_DATA_INIT
}


void CMealAddCodeDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CMealAddCodeDlg)
	DDX_Control(pDX, IDC_CB_CODE, m_cbCode);
	DDX_Control(pDX, IDC_CB_MEALTYPE, m_cbMealType);
	DDX_CBString(pDX, IDC_CB_MEALTYPE, m_sMealType);
	DDX_Text(pDX, IDC_ED_NAME, m_sName);
	DDX_CBString(pDX, IDC_CB_CODE, m_sCode);
	DDV_MaxChars(pDX, m_sCode, 4);
	DDX_Text(pDX, IDC_ED_TIME1, m_sTime1);
	DDV_MaxChars(pDX, m_sTime1, 6);
	DDX_Text(pDX, IDC_ED_TIME2, m_sTime2);
	DDV_MaxChars(pDX, m_sTime2, 6);
	DDX_Text(pDX, IDC_ED_MEALLIMIT, m_nMealLimit);
	DDV_MinMaxUInt(pDX, m_nMealLimit, 0, 10000000);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CMealAddCodeDlg, CDialog)
	//{{AFX_MSG_MAP(CMealAddCodeDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_CBN_SELCHANGE(IDC_CB_CODE, OnSelchangeCbCode)
	ON_BN_CLICKED(IDC_BT_RESET, OnBtReset)
	ON_EN_KILLFOCUS(IDC_ED_TIME1, OnKillfocusEdTime1)
	ON_EN_KILLFOCUS(IDC_ED_TIME2, OnKillfocusEdTime2)
	ON_BN_CLICKED(IDC_BT_ADD, OnBtAdd)
	ON_BN_CLICKED(IDC_BT_REMOVE, OnBtRemove)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMealAddCodeDlg message handlers

HBRUSH CMealAddCodeDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

BOOL CMealAddCodeDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here

	RefreshControls();

	RefreshData();

	
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CMealAddCodeDlg::RefreshControls()
{

	SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL_ADD_CODE));

	GetDlgItem(IDC_ST_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CODE));
	GetDlgItem(IDC_ST_NAME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NAME));

	GetDlgItem(IDC_FR_MEAL)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL_MEAL_INFO));
	GetDlgItem(IDC_ST_MEALLIMIT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL_MEAL_LIMIT));
	GetDlgItem(IDC_ST_MEALTIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL_MEAL_TIME));
	GetDlgItem(IDC_ST_MEAL)->SetWindowText(theApp.multiLang->GetTextItem(TDC_MEAL));

	GetDlgItem(IDC_BT_ADD)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SET));
	GetDlgItem(IDC_BT_REMOVE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DELETE));
	GetDlgItem(IDC_BT_RESET)->SetWindowText(theApp.multiLang->GetTextItem(TDC_RESET));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CLOSE));

	m_cbCode.LimitText(SIZE_CODE4);

}

void CMealAddCodeDlg::OnBtClose() 
{
	SendMessage(WM_CLOSE);	
}

void CMealAddCodeDlg::RefreshData()
{
	CString sWhere;
	char szCode[5] = {0,};
	long l_szCode = 0;
	BYTE retVal = RSP_ERROR;

	sWhere = " ORDER BY C_Code ";

	retVal = theApp.udb.dbFetchRead("iMeal", 1, sWhere,
					"C_Code", COL_CHAR, szCode, sizeof szCode, &l_szCode);

	m_cbCode.ResetContent();
	if (retVal == RSP_OK)
	{
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			m_cbCode.AddString(szCode);
		}
	}
	theApp.udb.dbFetchEnd();

	m_sCode = "";
	
	m_sName = "";
	m_nMealLimit = 0;

	m_cbMealType.ResetContent();
	m_cbMealType.AddString(theApp.multiLang->GetTextItem(TDS_MEAL_BREAKFAST));
	m_cbMealType.AddString(theApp.multiLang->GetTextItem(TDS_MEAL_LUNCH));
	m_cbMealType.AddString(theApp.multiLang->GetTextItem(TDS_MEAL_DINNER));
	m_cbMealType.AddString(theApp.multiLang->GetTextItem(TDS_MEAL_LATESNACK));
	m_cbMealType.AddString(theApp.multiLang->GetTextItem(TDS_MEAL_SNACK));
	m_cbMealType.SetCurSel(0);

	m_sTime1 = "00:00";
	m_sTime2 = "00:00";

	UpdateData(FALSE);

}

void CMealAddCodeDlg::OnSelchangeCbCode() 
{
	CString sDiv;
	CString sWhere;
	char szName[31] = {0, };
//	char szMealType[3] = {0,};
	long nMealType = -1;
	char szMealTime1[6] = {0,};
	char szMealTime2[6] = {0,};
	long nMealLimit = 0;
	long l_szName = 0, l_szMealType = 0;
	long l_szMealTime1 = 0, l_szMealTime2 = 0;
	long len = 0;
	BYTE retVal = RSP_ERROR;
	char szCode[5] = {0,};
	UpdateData(TRUE);

	m_cbCode.GetLBText(m_cbCode.GetCurSel(), szCode);

	sWhere.Format(" WHERE C_Code = '%s' ", szCode);

	retVal = theApp.udb.dbRecordRead("iMeal", 5, sWhere,
		"C_Name",		COL_VCHAR,	szName,			sizeof szName,		&l_szName,
		"L_MealType",	COL_LONG,	&nMealType,		sizeof LONG,		&len,
		"L_MealLimit",	COL_LONG,	&nMealLimit,	sizeof LONG,		&len,
		"C_MealTime1",  COL_CHAR,	szMealTime1,	sizeof szMealTime1,	&l_szMealTime1,
		"C_MealTime2",	COL_CHAR,	szMealTime2,	sizeof szMealTime2,	&l_szMealTime2);

	if (retVal == RSP_OK)
	{
		m_sCode.Format("%s", szCode);
		m_sName.Format("%s", szName);
		//m_sMealLimit.Format("%d", nMealLimit);v
		m_nMealLimit = nMealLimit;
		if (strlen(szMealTime1) == 5)
		{
			sDiv = "";
			if (szMealTime1[0] == '+') sDiv = "+";
			m_sTime1.Format("%s%c%c:%c%c", sDiv, szMealTime1[1],szMealTime1[2],szMealTime1[3],szMealTime1[4]);
		}
		else
		{
			m_sTime1.Format("%s", szMealTime1);
		}
		if (strlen(szMealTime2) == 5)
		{
			sDiv = "";
			if (szMealTime2[0] == '+') sDiv = "+";
			m_sTime2.Format("%s%c%c:%c%c", sDiv,szMealTime2[1],szMealTime2[2],szMealTime2[3],szMealTime2[4]);
		}
		else
		{
			m_sTime2.Format("%s", szMealTime2);
		}

		UpdateData(FALSE);

		m_cbMealType.SetCurSel(nMealType);

		TRACE1("현재 선택 : %d\n", m_cbMealType.SetCurSel(nMealType));
//		UpdateData(TRUE);
TRACE2("현재 선택2 : %d, %s\n", m_cbMealType.GetCurSel(), m_sMealType);

//		m_cbMealType.SendMessage(CBN_SELCHANGE);
//		m_cbMealType.SendMessage(WM_COMMAND, MAKEWPARAM(m_cbMealType.GetDlgCtrlID(), CBN_SELCHANGE), LPARAM((HWND)m_cbMealType));

TRACE1("atoi(szMealType) : %d\n", nMealType);
TRACE1("현재 선택3 : %d\n", m_cbMealType.GetCurSel());

	}

	
}

void CMealAddCodeDlg::OnBtReset() 
{
	// TODO: Add your control notification handler code here
	RefreshData();
}


void CMealAddCodeDlg::OnKillfocusEdTime1() 
{
	CString sDiv;
	CString sHour;
	CString sMinute;
	CString sTime;
	int nHour = 0;
	int nMinute = 0;

	int size_of_time = 0;
	int start_hour = 0;
	int start_minute = 0;

	UpdateData(TRUE);

	sDiv = m_sTime1.Left(1);
	sTime = m_sTime1;
	sTime.Replace(":", "");

	if (sDiv == "+")
	{
		size_of_time = 5;
		start_hour = 1;
		start_minute = 3;
	}
	else
	{
		size_of_time = 4;
		start_hour = 0;
		start_minute = 2;
	}

	if (sTime.GetLength() < size_of_time)
	{
		sTime += "0000";
	}
	sTime = sTime.Left(size_of_time);
	
	sDiv = sTime.Mid(0, start_hour);
	sHour = sTime.Mid(start_hour,2);
	sMinute = sTime.Mid(start_minute,2);

	nHour = atoi(sHour);
	nMinute = atoi(sMinute);

	if (nHour < 0 || nHour > 23)
	{
		nHour = 0;
		sHour.Format("%02d", nHour);
	}

	if (nMinute < 0 || nMinute > 59)
	{
		nMinute = 0;
		sMinute.Format("%02d", nMinute);
	}

	m_sTime1 = sDiv + sHour + ":" + sMinute;

	UpdateData(FALSE);
	
}

void CMealAddCodeDlg::OnKillfocusEdTime2() 
{
	CString sDiv;
	CString sHour;
	CString sMinute;
	CString sTime;
	int nHour = 0;
	int nMinute = 0;
	
	int size_of_time = 0;
	int start_hour = 0;
	int start_minute = 0;

	UpdateData(TRUE);

	sDiv = m_sTime2.Left(1);
	sTime = m_sTime2;
	sTime.Replace(":", "");

	if (sDiv == "+")
	{
		size_of_time = 5;
		start_hour = 1;
		start_minute = 3;
	}
	else
	{
		size_of_time = 4;
		start_hour = 0;
		start_minute = 2;
	}

	if (sTime.GetLength() < size_of_time)
	{
		sTime += "00000";
	}
	sTime = sTime.Left(size_of_time);
	
	sDiv = sTime.Mid(0, start_hour);
	sHour = sTime.Mid(start_hour,2);
	sMinute = sTime.Mid(start_minute,2);

	nHour = atoi(sHour);
	nMinute = atoi(sMinute);

	if (nHour < 0 || nHour > 23)
	{
		nHour = 0;
		sHour.Format("%02d", nHour);
	}

	if (nMinute < 0 || nMinute > 59)
	{
		nMinute = 0;
		sMinute.Format("%02d", nMinute);
	}

	m_sTime2 = sDiv + sHour + ":" + sMinute;

	UpdateData(FALSE);	
}

void CMealAddCodeDlg::OnBtAdd() 
{
	CString sWhere, sQuery;
	char szCode[5] = {0,};
	long nMealType = 0;
	long l_szCode = 0, len = 0;
	BYTE retVal = RSP_ERROR;
	int nJob = 0;
	
	UpdateData(TRUE);

	if(m_nMealLimit > 10000000)
	{
		return ;
	}
	

	if(!IsRightCode(m_sCode, 4)) 
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_INPUT_CODEINVALID));
		return;
	}

	m_sCode.TrimRight(' ');
	if (m_sCode == "") return;

	nMealType = m_cbMealType.GetCurSel();
	m_sTime1.Replace(":", "");
	m_sTime2.Replace(":", "");
	
	if (m_sTime1.Left(1) != "+") m_sTime1 = "0" + m_sTime1;
	if (m_sTime2.Left(1) != "+") m_sTime2 = "0" + m_sTime2;

	sWhere.Format(" WHERE C_Code = '%s' ",  m_sCode);

	retVal = theApp.udb.dbRecordRead("iMeal", 1, sWhere,
			"C_Code", COL_CHAR, szCode, sizeof szCode, &l_szCode);


	if (retVal == RSP_OK) 
	{
#if 1	//hwang
		sQuery.Format("UPDATE iMeal SET C_Name = '%s', L_MealType = %d, L_MealLimit = %d, C_MealTime1 = '%s', C_MealTime2 = '%s' WHERE C_Code = '%s' ",
			m_sName.GetBuffer(0), nMealType, m_nMealLimit, m_sTime1.GetBuffer(0), m_sTime2.GetBuffer(0), m_sCode.GetBuffer(0));
#else
		sQuery.Format("UPDATE iMeal SET C_Name = '%s', L_MealType = %d, L_MealLimit = %s, C_MealTime1 = '%s', C_MealTime2 = '%s' WHERE C_Code = '%s' ",
			m_sName.GetBuffer(0), nMealType, m_sMealLimit.GetBuffer(0), m_sTime1.GetBuffer(0), m_sTime2.GetBuffer(0), m_sCode.GetBuffer(0));
#endif
		
		nJob = 2;
	}
	else 
	{
#if 1	//hwang
		sQuery.Format("INSERT INTO iMeal (C_Code, C_Name, L_MealType, L_MealLimit, C_MealTime1, C_MealTime2) VALUES ('%s', '%s', %d, %d, '%s', '%s') ",
			m_sCode.GetBuffer(0), m_sName.GetBuffer(0), nMealType, m_nMealLimit, m_sTime1.GetBuffer(0), m_sTime2.GetBuffer(0)); 
#else
		sQuery.Format("INSERT INTO iMeal (C_Code, C_Name, L_MealType, L_MealLimit, C_MealTime1, C_MealTime2) VALUES ('%s', '%s', %d, %s, '%s', '%s') ",
			m_sCode.GetBuffer(0), m_sName.GetBuffer(0), nMealType, m_sMealLimit.GetBuffer(0), m_sTime1.GetBuffer(0), m_sTime2.GetBuffer(0)); 
#endif
//		RefreshData();
		nJob = 1;

	}

	retVal = theApp.udb.dbExecuteQuery(sQuery);
	if (retVal == RSP_OK)
	{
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
		RefreshData();
	}
	else
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_SETTING));
	}

	((CViewMeal*)theApp.pChildView[VIEW_MEAL])->GetMealPay();

}

void CMealAddCodeDlg::OnBtRemove() 
{
	CString sQry;
	BYTE retVal = RSP_ERROR;
	BOOL IsSuccess = FALSE;

	UpdateData(TRUE);

	m_sCode.TrimLeft(' ');
	if (m_sCode == "") return;
	if (AfxMessageBox(theApp.multiLang->GetTextItem(TDS_CONF_DELETE), MB_OKCANCEL) == IDCANCEL) return;

	theApp.udb.dbSetTransactMode(SQL_AUTOCOMMIT_OFF);
	sQry.Format(" DELETE FROM iMeal WHERE C_Code = '%s' ", m_sCode.GetBuffer(0));
	retVal = theApp.udb.dbExecuteQuery(sQry);
	if (retVal == RSP_OK)
	{
		sQry.Format("DELETE FROM tMealInfo WHERE C_Code2 = '%s'", m_sCode.GetBuffer(0));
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

	((CViewMeal*)theApp.pChildView[VIEW_MEAL])->GetMealPay();

}

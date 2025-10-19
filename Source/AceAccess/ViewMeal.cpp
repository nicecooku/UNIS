// ViewMeal.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "ViewMeal.h"
#include "SetTerminalDlg.h"
#include "RegMealpay.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CViewMeal

IMPLEMENT_DYNCREATE(CViewMeal, CFormView)

CViewMeal::CViewMeal()
	: CFormView(CViewMeal::IDD)
{
	//{{AFX_DATA_INIT(CViewMeal)
	//}}AFX_DATA_INIT

	after_initial = 0;
	m_nTerminalCount = 0;

}

CViewMeal::~CViewMeal()
{
}

void CViewMeal::DoDataExchange(CDataExchange* pDX)
{
	CFormView::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CViewMeal)
	DDX_Control(pDX, IDC_LC_TERMINAL, m_lcList);
	DDX_Control(pDX, IDC_ST_VIEW_TITLE, m_stViewTitle);
	DDX_Control(pDX, IDC_LC_MEALPAY, m_lcMealPay);
	DDX_Control(pDX, IDC_BT_RESET_COLUMN, m_btnResetColumn);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CViewMeal, CFormView)
	//{{AFX_MSG_MAP(CViewMeal)
	ON_BN_CLICKED(IDC_BT_RESET_COLUMN, OnBtResetColumn)
	ON_WM_CTLCOLOR()
	ON_NOTIFY(NM_DBLCLK, IDC_LC_MEALPAY, OnDblclkLcMealpay)
	ON_WM_DESTROY()
	ON_WM_SIZE()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CViewMeal diagnostics

#ifdef _DEBUG
void CViewMeal::AssertValid() const
{
	CFormView::AssertValid();
}

void CViewMeal::Dump(CDumpContext& dc) const
{
	CFormView::Dump(dc);
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CViewMeal message handlers

void CViewMeal::OnBtResetColumn() 
{
	m_lcMealPay.SetColumnWidth(0, 150); 
	m_lcMealPay.SetColumnWidth(1, 150);
	m_lcMealPay.SetColumnWidth(2, 150);
	m_lcMealPay.SetColumnWidth(3, 150);
	m_lcMealPay.SetColumnWidth(4, 150);

	m_lcList.SetColumnWidth(0, 80);	// ID
	m_lcList.SetColumnWidth(1, 150); // 명칭
	m_lcList.SetColumnWidth(2, 150); // 일제한
	m_lcList.SetColumnWidth(3, 150); // 월제한
	m_lcList.SetColumnWidth(4, 250); // 기간지정
	m_lcList.SetColumnWidth(5, 150); // 끼니코드
	
}

HBRUSH CViewMeal::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CFormView::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CViewMeal::OnDblclkLcMealpay(NMHDR* pNMHDR, LRESULT* pResult) 
{
	CRegMealpay	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
	
	*pResult = 0;
}


void CViewMeal::OnDestroy() 
{
	theApp.pSocket->UnRegisterWnd(this->m_hWnd);

	CFormView::OnDestroy();
	
	// TODO: Add your message handler code here
	
}

void CViewMeal::OnInitialUpdate() 
{
	CFormView::OnInitialUpdate();
	
	RefreshControls();
	theApp.pSocket->RegisterWnd(this->m_hWnd);

	GetDlgItem(IDC_ST_MEALPAY)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEALPAY_INFO));
	GetDlgItem(IDC_ST_MEAL_CODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL_ADD_MEALCODE));

	m_lcMealPay.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lcMealPay.InsertColumn(0, "", LVCFMT_LEFT); 
	m_lcMealPay.InsertColumn(1, "Menu1", LVCFMT_CENTER);
	m_lcMealPay.InsertColumn(2, "Menu2", LVCFMT_CENTER);
	m_lcMealPay.InsertColumn(3, "Menu3", LVCFMT_CENTER);
	m_lcMealPay.InsertColumn(4, "Menu4", LVCFMT_CENTER);
	m_lcMealPay.SetRowHeight(16);

	m_lcList.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lcList.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER);
	m_lcList.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER);
	m_lcList.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_MEAL_DAY_LIMIT), LVCFMT_CENTER);
	m_lcList.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_MEAL_MONTH_LIMIT), LVCFMT_CENTER);
	m_lcList.InsertColumn(4, theApp.multiLang->GetTextItem(TDC_PERIOD), LVCFMT_CENTER);
	m_lcList.InsertColumn(5, theApp.multiLang->GetTextItem(TDS_MEAL_ADD_CODE), LVCFMT_CENTER);
	m_lcList.SetRowHeight(16);

	if(!LoadListColumnWidth(m_lcMealPay, "View Meal")) OnBtResetColumn();

	// Row의 간격을 넓이기 위해 사용
	CImageList m_image;
	m_image.Create(1,15,ILC_COLORDDB,1,0); 
	m_lcMealPay.SetImageList(&m_image,LVSIL_SMALL); 

	InitializeData();

	UpdateData(FALSE);

	after_initial = 1;	
}

void CViewMeal::OnSize(UINT nType, int cx, int cy) 
{
	CFormView::OnSize(nType, cx, cy);
	
	if(after_initial) // After InitialUpdate
	{
		RECT	rcClient, rcControl;

		GetClientRect(&rcClient);
		long hDivid = rcClient.bottom * 0.5;

		// View Title Width 확대
		m_stViewTitle.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_stViewTitle.MoveWindow(rcControl.left, rcControl.top, 
			rcClient.right-rcClient.left, rcControl.bottom-rcControl.top);

		// 리스트위치
		m_lcMealPay.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_lcMealPay.MoveWindow(rcControl.left, rcControl.top, 
			rcClient.right-rcClient.left-rcControl.left-10, 100);

		m_lcList.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_lcList.MoveWindow(rcControl.left, rcControl.top, rcClient.right- 20, rcClient.bottom - rcClient.top - rcControl.top - 10);

		// Reset Button 위치
		m_btnResetColumn.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_btnResetColumn.MoveWindow(rcClient.right-rcClient.left-(rcControl.right-rcControl.left)-10, 
			rcControl.top, rcControl.right-rcControl.left, rcControl.bottom-rcControl.top);

	}		
}

void CViewMeal::GetMealCode()
{
	CString sWhere;
	CString sQry;
	CString str;
	char szCode[SIZE_CODE4+1] = {0,};
	char szName[SIZE_NAME+1] = {0,};
	char szPeriod[20] = {0,};
	long nDayLimit = 0;
	long nMonthLimit = 0;
	long l_szCode=0, l_szName=0, len=0;
	long l_szPeriod = 0;
	CTime tm = CTime::GetCurrentTime();
	CString sMealCode;

	int i = 0;

	BYTE retVal = RSP_ERROR;

	UpdateData(TRUE);

	sWhere = " WHERE C_Code <> '****' ORDER BY C_Code";

	retVal = theApp.udb.dbFetchRead("tMealType", 5, sWhere,
		"C_Code",		COL_CHAR,	szCode,			sizeof szCode,		&l_szCode,
		"C_Name",		COL_VCHAR,	szName,			sizeof szName,		&l_szName,
		"L_DayLimit",	COL_LONG,	&nDayLimit,		sizeof LONG,		&len,
		"L_MonthLimit",	COL_LONG,	&nMonthLimit,	sizeof LONG,		&len,
		"C_Period",		COL_CHAR,	szPeriod,		sizeof szPeriod,	&l_szPeriod
		);
	
	
	if (retVal == RSP_OK)
	{
		m_lcList.DeleteAllItems();
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			m_lcList.InsertItem(i, szCode);
			m_lcList.SetItemText(i, 1, szName);
			str.Format("%d", nDayLimit);
			m_lcList.SetItemText(i, 2, str);
			str.Format("%d", nMonthLimit);
			m_lcList.SetItemText(i, 3, str);
			if (szPeriod[0] == 'Y')
			{
				str.Format("%c%c%c%c/%c%c/%c%c ~ %c%c%c%c/%c%c/%c%c",
					szPeriod[2],szPeriod[3],szPeriod[4],szPeriod[5],szPeriod[6],szPeriod[7],szPeriod[8],szPeriod[9],
					szPeriod[11],szPeriod[12],szPeriod[13],szPeriod[14],szPeriod[15],szPeriod[16],szPeriod[17],szPeriod[18]);
				m_lcList.SetItemText(i, 4, str);
			}
			else
			{
				m_lcList.SetItemText(i, 4, "-");
			}
			i++;
		}
	}
	theApp.udb.dbFetchEnd();


	for (i=0; i < m_lcList.GetItemCount(); i++)
	{
		str = m_lcList.GetItemText(i,0);
		sWhere = " WHERE C_Code1 = '" + str + "' ";

		retVal = theApp.udb.dbFetchRead("tMealInfo", 1, sWhere,
			"C_Code2",		COL_CHAR,	szCode,			sizeof szCode,		&l_szCode
			);

		if (retVal == RSP_OK)
		{
			sMealCode.Empty();
			while(theApp.udb.dbFetchGet() == RSP_OK)
			{
				sMealCode += ", " + CString(szCode);
			}
			if (sMealCode.GetLength() > 0 ) 
			{
				if (sMealCode.GetAt(0) == ',')
				{
					sMealCode = sMealCode.Mid(2);
				}
				m_lcList.SetItemText(i, 5, sMealCode);
			}
			
		}
		theApp.udb.dbFetchEnd();
	}


	UpdateData(FALSE);

}

void CViewMeal::GetMealPay()
{
	long d_nMealType = -1;
	long l_sMealType = 0;
	long d_nMenu1 = 0, d_nMenu2 = 0, d_nMenu3 = 0, d_nMenu4=0;
	long l_nMenu1 = 0, l_nMenu2 = 0, l_nMenu3 = 0, l_nMenu4=0;
	long len=0;
	BYTE retVal = 0;
	CString sWhere = "";
	CString sMenuPay = "";
	long nIndex = 0;

	sWhere = " Order by L_MealType ";

	retVal = theApp.udb.dbFetchRead("iMealPay", 5,  sWhere,
		"L_MealType",	COL_LONG, &d_nMealType,	sizeof LONG,		&len,
		"L_Menu1",		COL_LONG, &d_nMenu1,	sizeof LONG,		&len,
		"L_Menu2",		COL_LONG, &d_nMenu2,	sizeof LONG,		&len,
		"L_Menu3",		COL_LONG, &d_nMenu3,	sizeof LONG,		&len,
		"L_Menu4",		COL_LONG, &d_nMenu4,	sizeof LONG,		&len);

	if (retVal == RSP_OK) 
	{
		m_lcMealPay.DeleteAllItems();
		while (theApp.udb.dbFetchGet() == RSP_OK)
		{
			switch (d_nMealType)
			{
			case 0:
				m_lcMealPay.InsertItem(0, theApp.multiLang->GetTextItem(TDS_MEAL_BREAKFAST));
				break;
			case 1:
				m_lcMealPay.InsertItem(1, theApp.multiLang->GetTextItem(TDS_MEAL_LUNCH));
				break;
			case 2:
				m_lcMealPay.InsertItem(2, theApp.multiLang->GetTextItem(TDS_MEAL_DINNER));
				break;
			case 3:
				m_lcMealPay.InsertItem(3, theApp.multiLang->GetTextItem(TDS_MEAL_LATESNACK));
				break;
			case 4:
				m_lcMealPay.InsertItem(4, theApp.multiLang->GetTextItem(TDS_MEAL_SNACK));
				break;
			}
			
			sMenuPay.Format("%d", d_nMenu1);
			m_lcMealPay.SetItemText(d_nMealType, 1, sMenuPay);

			sMenuPay.Format("%d", d_nMenu2);
			m_lcMealPay.SetItemText(d_nMealType, 2, sMenuPay);

			sMenuPay.Format("%d", d_nMenu3);
			m_lcMealPay.SetItemText(d_nMealType, 3, sMenuPay);

			sMenuPay.Format("%d", d_nMenu4);
			m_lcMealPay.SetItemText(d_nMealType, 4, sMenuPay);

		}

	}
	theApp.udb.dbFetchEnd();

}

void CViewMeal::InitializeData()
{
	CString str;

	m_lcMealPay.DeleteAllItems();
	GetMealPay();
	
	m_lcList.DeleteAllItems();
	GetMealCode();

	long cnt = 0;

	
}

void CViewMeal::RefreshControls()
{
	// Button 변경
	m_btnResetColumn.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);

	// View Text 변경
	m_stViewTitle.SetText(theApp.multiLang->GetTextItem(TDS_MEAL_MANAGEMENT))
		.SetFontSize(16).SetFontBold(true);

	// Text 변경
	GetDlgItem(IDC_BT_RESET_COLUMN)->SetWindowText(theApp.multiLang->GetTextItem(TDM_RESET_COLUMN));
}


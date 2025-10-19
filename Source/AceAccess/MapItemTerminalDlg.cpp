// MapItemTerminalDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "MapItemTerminalDlg.h"
#include "MapFunc.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CMapItemTerminalDlg dialog

void CMapItemTerminalDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_SELECT_TERMINAL));

	// Text 변경
	GetDlgItem(IDC_BT_SELECT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SELECT));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));

	// 버턴 변경
	m_btnSelect.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

CMapItemTerminalDlg::CMapItemTerminalDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CMapItemTerminalDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CMapItemTerminalDlg)
	//}}AFX_DATA_INIT
}


void CMapItemTerminalDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CMapItemTerminalDlg)
	DDX_Control(pDX, IDC_BT_SELECT, m_btnSelect);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btnClose);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CMapItemTerminalDlg, CDialog)
	//{{AFX_MSG_MAP(CMapItemTerminalDlg)
	ON_BN_CLICKED(IDC_BT_SELECT, OnBtSelect)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_NOTIFY(NM_DBLCLK, IDC_LC_LIST, OnDblclkLcList)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMapItemTerminalDlg message handlers

BOOL CMapItemTerminalDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	RefreshControls();

	T_ID = 0; // 선택된 ID 없음

	CString	str;
	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_LEFT, 70);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER, 110);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDC_TYPE), LVCFMT_CENTER, 80);

	bool bResult;

	CString	strQ;
	strQ.Format("where (L_ID) not in (select L_TID from iMapTerminal where C_MapCode <> '%s')", mapCode);
	BYTE retVal = theApp.udb.dbFetchRead("tTerminal", 5, strQ, 
				"L_ID", COL_LONG, &d_id, sizeof d_id, &l_id,
				"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name,
				"L_FnWork", COL_LONG, &d_fnwork, sizeof d_fnwork, &l_fnwork,
				"L_FnMeal", COL_LONG, &d_fnmeal, sizeof d_fnmeal, &l_fnmeal,
				"L_FnSchool", COL_LONG, &d_fnschool, sizeof d_fnschool, &l_fnschool);

	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			// 미사용 단말기 정보 ListCtrl로 아이템을 Insert한다
			if(!FindItemInList(d_id, *pItemList))
			{
				m_lclist.InsertItem(0, Val2Str(d_id, sc.tidCipher));
				m_lclist.SetItemText(0, 1, d_name);
				if(d_fnmeal == 1) str = theApp.multiLang->GetTextItem(TDC_ITEM_MEAL);
				else if(d_fnschool == 1) str = theApp.multiLang->GetTextItem(TDC_ITEM_SCHOOL);
				else if(d_fnwork == 1) str = theApp.multiLang->GetTextItem(TDC_ITEM_WORK);
				else str = theApp.multiLang->GetTextItem(TDC_ITEM_ACCESS);
				m_lclist.SetItemText(0, 2, str);
			}
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[FR:tTerminal] Fail to Terminal Info");
		bResult = false;
	}
	retVal = theApp.udb.dbFetchEnd();
	m_lclist.SortTextItems(0, TRUE);
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CMapItemTerminalDlg::OnBtSelect() 
{
	CString str;
	int	nItem = (int)m_lclist.GetFirstSelectedItemPosition() - 1;
	if(nItem < 0) return;
	T_ID = atol(m_lclist.GetItemText(nItem, 0));
	str = m_lclist.GetItemText(nItem, 2);
	if(str == theApp.multiLang->GetTextItem(TDC_ITEM_MEAL)) T_Type = 3;
	else if(str == theApp.multiLang->GetTextItem(TDC_ITEM_WORK)) T_Type = 2;
	else if(str == theApp.multiLang->GetTextItem(TDC_ITEM_SCHOOL)) T_Type = 1;
	else T_Type = 0;
	EndDialog(TRUE);
}

void CMapItemTerminalDlg::OnBtClose() 
{
	T_ID = 0; // 선택된 ID 없음
	EndDialog(FALSE);
}

void CMapItemTerminalDlg::OnDblclkLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	
	*pResult = 0;
	OnBtSelect();
}

HBRUSH CMapItemTerminalDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

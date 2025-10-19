// MapItemDrawingDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "MapItemDrawingDlg.h"
#include "MapFunc.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CMapItemDrawingDlg dialog

void CMapItemDrawingDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDS_SELECT_DRAWING));

	// Text 변경
	GetDlgItem(IDC_BT_SELECT)->SetWindowText(theApp.multiLang->GetTextItem(TDM_SELECT));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));

	// 버턴 변경
	m_btnSelect.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btnClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

CMapItemDrawingDlg::CMapItemDrawingDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CMapItemDrawingDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CMapItemDrawingDlg)
	//}}AFX_DATA_INIT
}


void CMapItemDrawingDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CMapItemDrawingDlg)
	DDX_Control(pDX, IDC_BT_SELECT, m_btnSelect);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btnClose);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CMapItemDrawingDlg, CDialog)
	//{{AFX_MSG_MAP(CMapItemDrawingDlg)
	ON_BN_CLICKED(IDC_BT_SELECT, OnBtSelect)
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_NOTIFY(NM_DBLCLK, IDC_LC_LIST, OnDblclkLcList)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMapItemDrawingDlg message handlers

BOOL CMapItemDrawingDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	RefreshControls();

	m_code = "";
	m_name = "";
	CString	str;
	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lclist.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_CODE), LVCFMT_LEFT, 100);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER, 150);

	bool bResult;

	char d_code[SIZE_CODE4+1]; long l_code;
	char d_name[SIZE_NAME+1]; long l_name;

	CString	strQ;
	strQ.Format("where c_code <> '%s'", NONE_DEFINED);
	BYTE retVal = theApp.udb.dbFetchRead("tMapImage", 2, strQ, 
				"C_Code", COL_CHAR, d_code, sizeof d_code, &l_code,
				"C_Name", COL_VCHAR, d_name, sizeof d_name, &l_name);

	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			// 미사용 단말기 정보 ListCtrl로 아이템을 Insert한다
			if(!FindItemInList(d_code, *pItemList))
			{
				m_lclist.InsertItem(0, d_code);
				m_lclist.SetItemText(0, 1, d_name);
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

void CMapItemDrawingDlg::OnBtSelect() 
{
	CString str;
	int	nItem = (int)m_lclist.GetFirstSelectedItemPosition() - 1;
	if(nItem < 0) return;
	m_code = m_lclist.GetItemText(nItem, 0);
	m_name = m_lclist.GetItemText(nItem, 1);
	EndDialog(TRUE);
}

void CMapItemDrawingDlg::OnBtClose() 
{
	m_code = ""; // 선택된 코드 없음
	EndDialog(FALSE);
}

void CMapItemDrawingDlg::OnDblclkLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	*pResult = 0;
	OnBtSelect();
}

HBRUSH CMapItemDrawingDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

// SelectShiftDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SelectShiftDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;

/////////////////////////////////////////////////////////////////////////////
// CSelectShiftDlg dialog


CSelectShiftDlg::CSelectShiftDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSelectShiftDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSelectShiftDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
}


void CSelectShiftDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSelectShiftDlg)
	DDX_Control(pDX, IDC_LC_LIST, m_lcList);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSelectShiftDlg, CDialog)
	//{{AFX_MSG_MAP(CSelectShiftDlg)
	ON_WM_CTLCOLOR()
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LC_LIST, OnItemchangedLcList)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSelectShiftDlg message handlers

BOOL CSelectShiftDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RECT	rc;
	GetWindowRect(&rc);
	MoveWindow(m_posX, m_posY, rc.right-rc.left, rc.bottom-rc.top);

	m_lcList.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lcList.InsertColumn(0, theApp.multiLang->GetTextItem(TDC_CODE2), LVCFMT_LEFT, 40);
	m_lcList.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER, 100);
	m_lcList.SetRowHeight(16);

	RefreshControls();
	RefreshData();

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSelectShiftDlg::RefreshControls()
{
	// Title º¯°æ
	SetWindowText(theApp.multiLang->GetTextItem(TDS_SELECT_SHIFT));
}

bool CSelectShiftDlg::RefreshData(LPCSTR code)
{
	SetCodeNameToList(GetDlgItem(IDC_LC_LIST), sc.listShift);
	m_lcList.SetItemText(0, 1, 	theApp.multiLang->GetTextItem(TDC_ORIGIN_SHIFT));
	
	UpdateData(FALSE);
	return true;
}

HBRUSH CSelectShiftDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSelectShiftDlg::OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult) 
{
	NM_LISTVIEW* pNMListView = (NM_LISTVIEW*)pNMHDR;
	if(pNMListView->uNewState == 3)
	{
		int	nItem = pNMListView->iItem;
		m_strCode = m_lcList.GetItemText(nItem, 0);
		EndDialog(IDOK);
	}
	*pResult = 0;
}

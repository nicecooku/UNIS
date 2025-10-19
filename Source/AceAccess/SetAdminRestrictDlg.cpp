
// SetAdminRestrictDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "SetAdminRestrictDlg.h"
#include "ViewAccess.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetAdminRestrictDlg dialog


CSetAdminRestrictDlg::CSetAdminRestrictDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetAdminRestrictDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetAdminRestrictDlg)
	pUseAG = NULL;
	//}}AFX_DATA_INIT
}


void CSetAdminRestrictDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetAdminRestrictDlg)
	DDX_Control(pDX, IDC_BT_SAVE, m_btSave);
	DDX_Control(pDX, IDC_BT_CLOSE, m_btClose);
	DDX_Control(pDX, IDC_LC_LIST, m_lcList);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetAdminRestrictDlg, CDialog)
	//{{AFX_MSG_MAP(CSetAdminRestrictDlg)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_CLOSE, OnBtClose)
	ON_BN_CLICKED(IDC_BT_SAVE, OnBtSave)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetAdminRestrictDlg message handlers

BOOL CSetAdminRestrictDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	m_lcList.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT | LVS_EX_CHECKBOXES);
	m_lcList.InsertColumn(0, theApp.multiLang->GetTextItem(TDS_MARK_ALLCANCEL), LVCFMT_LEFT, 25); // Check Column
	m_lcList.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_CODE), LVCFMT_CENTER, 65); // Code
	m_lcList.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_LEFT, 200); // Name
	m_lcList.InsertColumn(3, theApp.multiLang->GetTextItem(TDC_REMARK), LVCFMT_CENTER, 70);
	m_lcList.SetRowHeight(16);

	RefreshControls();
	RefreshData();
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetAdminRestrictDlg::RefreshControls()
{
	// Title 변경
	SetWindowText(theApp.multiLang->GetTextItem(TDC_SET_ADMIN_RESTRICT));

	// Text 변경
	GetDlgItem(IDC_ST_SELECT_ADMIN_ACCESS)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SELECT_ADMIN_ACCESS));
	GetDlgItem(IDC_BT_SAVE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_SAVE));
	GetDlgItem(IDC_BT_CLOSE)->SetWindowText(theApp.multiLang->GetTextItem(TDC_CLOSE));

	// 버턴 번경
	m_btSave.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btClose.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
}

bool CSetAdminRestrictDlg::RefreshData()
{
	stCodeName *pCN = NULL;
	// 전체 Access Group 표시하면서 가능 Access Group에는 체크 표시
	CListCtrlView *plist;
	plist = &((CViewAccess*)theApp.pChildView[VIEW_ACCESS])->m_tabCtrl.m_tab4->m_lclist;

	int cnt = plist->GetItemCount();
	CString str;
	for(int i=0; i < cnt; i++)
	{
		m_lcList.InsertItem(i, ""); // 선택마크

		str = plist->GetItemText(i, 1); // Code
		m_lcList.SetItemText(i, 1, str);
		
		if(pUseAG) // Access Group 사용유무에 체크 표시
		{
			pCN = FindCodeNameWithCode(*pUseAG, str);
			if(pCN) m_lcList.SetCheck(i, TRUE);
			else m_lcList.SetCheck(i, FALSE);
		}

		str = plist->GetItemText(i, 2);	// Name
		m_lcList.SetItemText(i, 2, str);
	}
	UpdateData(FALSE);
	return true;
}

void CSetAdminRestrictDlg::OnBtClose() 
{
	EndDialog(0);
}

HBRUSH CSetAdminRestrictDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}


void CSetAdminRestrictDlg::OnBtSave() 
{
	UpdateData(TRUE);
	if(pUseAG == NULL) return;

	bool bResult = true;

	// 기존 Use Access Group 삭제
	RemoveCodeNameList(*pUseAG);

	// 체크된 Access Group List 생성
	int nCount = m_lcList.GetItemCount();
	for(int i =0; i < nCount; i++)
	{
		m_lcList.SetItemState(i, LVIS_SELECTED | LVIS_FOCUSED, LVIS_SELECTED | LVIS_FOCUSED);
		if(m_lcList.GetCheck(i))
		{
			stCodeName *pCN = (stCodeName*)malloc(sizeof stCodeName);
			strcpy(pCN->code, m_lcList.GetItemText(i, 1));
			strcpy(pCN->name, m_lcList.GetItemText(i, 2));
			pCN->pInfo = NULL;
			pUseAG->AddTail(pCN);
		}
	}
	EndDialog(1);
}


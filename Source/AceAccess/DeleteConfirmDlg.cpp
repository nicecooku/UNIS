// DeleteConfirmDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "DeleteConfirmDlg.h"
#include "ViewTerminal.h"
#include "ViewEmploye.h"
#include "ViewVisitor.h"
#include "ViewBlacklist.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CDeleteConfirmDlg dialog


CDeleteConfirmDlg::CDeleteConfirmDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CDeleteConfirmDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CDeleteConfirmDlg)
	m_strCount = _T("");
	//}}AFX_DATA_INIT
}


void CDeleteConfirmDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CDeleteConfirmDlg)
	DDX_Control(pDX, IDC_BT_DELETE, m_btDelete);
	DDX_Control(pDX, IDC_BT_CANCEL, m_btCancel);
	DDX_Control(pDX, IDC_LC_LIST, m_lclist);
	DDX_Text(pDX, IDC_ST_COUNT, m_strCount);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CDeleteConfirmDlg, CDialog)
	//{{AFX_MSG_MAP(CDeleteConfirmDlg)
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_BT_DELETE, OnBtDelete)
	ON_BN_CLICKED(IDC_BT_CANCEL, OnBtCancel)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CDeleteConfirmDlg message handlers

BOOL CDeleteConfirmDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	SetWindowText(theApp.multiLang->GetTextItem(TDS_CONFIRM_DELETE));
	m_btDelete.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);
	m_btCancel.bAttach(this, BUTTONCOLOR, BLACK, DKGRAY);


	if(jobType == JOB_CLASS_TERMINAL)
	{
		DisplayTerminalDeleteList();
	}
	else if(jobType == JOB_CLASS_EMPLOYE)
	{
		DisplayEmployeDeleteList();
	}
	else if(jobType == JOB_CLASS_VISITOR)
	{
		DisplayVisitorDeleteList();
	}
	else if(jobType == JOB_CLASS_BLACKLIST)
	{
		DisplayBlacklistDeleteList();
	}

	GetDlgItem(IDC_BT_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDM_DELETE));
	GetDlgItem(IDC_BT_CANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CANCEL));
	return TRUE;  // return TRUE unless you set the focus to a control
}

void CDeleteConfirmDlg::OnDestroy() 
{
	CDialog::OnDestroy();
}

void CDeleteConfirmDlg::DisplayTerminalDeleteList()
{
	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER, 80);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER, 100);
	m_lclist.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_BRANCH), LVCFMT_CENTER, 100);
	m_lclist.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_FUNCTION), LVCFMT_CENTER, 100);
	m_lclist.InsertColumn(5, theApp.multiLang->GetTextItem(TDS_LOCATION), LVCFMT_CENTER, 150);

	int nCount = 0;
	int nTotal = pViewList->GetItemCount();
	for(int idx=0; idx<nTotal; idx++)
	{
		if(!pViewList->GetCheck(idx)) continue;
		// 정보 복사
		m_lclist.InsertItem(nCount, "");
		m_lclist.SetItemText(nCount, 0, pViewList->GetItemText(idx, TNL_ID));
		m_lclist.SetItemText(nCount, 1, pViewList->GetItemText(idx, TNL_NAME));
		m_lclist.SetItemText(nCount, 2, pViewList->GetItemText(idx, TNL_OFFICE));
		m_lclist.SetItemText(nCount, 3, pViewList->GetItemText(idx, TNL_FUNCTION));
		m_lclist.SetItemText(nCount, 4, pViewList->GetItemText(idx, TNL_PLACE));
		nCount++;
	}
	GetDlgItem(IDC_ST_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONF_DEL_TERMINAL));
	CString str;
	str.Format("[Selected : %d]", nCount);
	GetDlgItem(IDC_ST_COUNT)->SetWindowText(str);
}

void CDeleteConfirmDlg::DisplayEmployeDeleteList()
{
	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER, 80);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER, 100);
	m_lclist.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_UNIQUEID), LVCFMT_CENTER, 80);
	m_lclist.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_BRANCH), LVCFMT_CENTER, 90);
	m_lclist.InsertColumn(5, theApp.multiLang->GetTextItem(TDS_DEPARTMENT), LVCFMT_CENTER, 90);
	m_lclist.InsertColumn(6, theApp.multiLang->GetTextItem(TDS_TITLE), LVCFMT_CENTER, 90);



	int nCount = 0;
	int nTotal = pViewList->GetItemCount();
	for(int idx=0; idx<nTotal; idx++)
	{
		if(!pViewList->GetCheck(idx)) continue;
		// 정보 복사
		m_lclist.InsertItem(nCount, "");
		m_lclist.SetItemText(nCount, 0, pViewList->GetItemText(idx, EMP_ID));
		m_lclist.SetItemText(nCount, 1, pViewList->GetItemText(idx, EMP_NAME));
		m_lclist.SetItemText(nCount, 2, pViewList->GetItemText(idx, EMP_UNIQUE));
		m_lclist.SetItemText(nCount, 3, pViewList->GetItemText(idx, EMP_OFFICE));
		m_lclist.SetItemText(nCount, 4, pViewList->GetItemText(idx, EMP_POST));
		m_lclist.SetItemText(nCount, 5, pViewList->GetItemText(idx, EMP_STAFF));
		nCount++;
	}
	GetDlgItem(IDC_ST_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONF_DEL_USER));
	CString str;
	str.Format("[Selected : %d]", nCount);
	GetDlgItem(IDC_ST_COUNT)->SetWindowText(str);
}

void CDeleteConfirmDlg::DisplayVisitorDeleteList()
{
	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER, 80);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER, 100);
	m_lclist.InsertColumn(3, theApp.multiLang->GetTextItem(TDS_SOCIALID), LVCFMT_CENTER, 100);
	m_lclist.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_VISITOR_COMPANY), LVCFMT_CENTER, 120);
	m_lclist.InsertColumn(5, theApp.multiLang->GetTextItem(TDS_VISITOR_INFO), LVCFMT_CENTER, 130);

	int nCount = 0;
	int nTotal = pViewList->GetItemCount();
	for(int idx=0; idx<nTotal; idx++)
	{
		if(!pViewList->GetCheck(idx)) continue;
		// 정보 복사
		m_lclist.InsertItem(nCount, "");
		m_lclist.SetItemText(nCount, 0, pViewList->GetItemText(idx, VST_ID));
		m_lclist.SetItemText(nCount, 1, pViewList->GetItemText(idx, VST_NAME));
		m_lclist.SetItemText(nCount, 2, pViewList->GetItemText(idx, VST_UNIQUE));
		m_lclist.SetItemText(nCount, 3, pViewList->GetItemText(idx, VST_COMPANY));
		m_lclist.SetItemText(nCount, 4, pViewList->GetItemText(idx, VST_INFO));
		nCount++;
	}
	GetDlgItem(IDC_ST_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONF_DEL_VISITOR));
	CString str;
	str.Format("[Selected : %d]", nCount);
	GetDlgItem(IDC_ST_COUNT)->SetWindowText(str);
}
void CDeleteConfirmDlg::DisplayBlacklistDeleteList()
{
	m_lclist.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	m_lclist.InsertColumn(1, theApp.multiLang->GetTextItem(TDS_ID), LVCFMT_CENTER, 80);
	m_lclist.InsertColumn(2, theApp.multiLang->GetTextItem(TDS_NAME), LVCFMT_CENTER, 100);
	m_lclist.InsertColumn(3, theApp.multiLang->GetTextItem(TDC_UNIQUE_NUMBER), LVCFMT_CENTER, 100);
	m_lclist.InsertColumn(4, theApp.multiLang->GetTextItem(TDS_CLASS), LVCFMT_CENTER, 100);
	m_lclist.InsertColumn(5, theApp.multiLang->GetTextItem(TDS_REGDATE), LVCFMT_CENTER, 150);

	int nCount = 0;
	int nTotal = pViewList->GetItemCount();
	for(int idx=0; idx<nTotal; idx++)
	{
		if(!pViewList->GetCheck(idx)) continue;
		// 정보 복사
		m_lclist.InsertItem(nCount, "");
		m_lclist.SetItemText(nCount, 0, pViewList->GetItemText(idx, BLK_ID));
		m_lclist.SetItemText(nCount, 1, pViewList->GetItemText(idx, BLK_NAME));
		m_lclist.SetItemText(nCount, 2, pViewList->GetItemText(idx, BLK_UNIQUE));
		m_lclist.SetItemText(nCount, 3, pViewList->GetItemText(idx, BLK_CLASS));
		m_lclist.SetItemText(nCount, 4, pViewList->GetItemText(idx, BLK_REGDATE));
		nCount++;
	}
	GetDlgItem(IDC_ST_DELETE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONF_DEL_BLACKLIST));
	CString str;
	str.Format("[Selected : %d]", nCount);
	GetDlgItem(IDC_ST_COUNT)->SetWindowText(str);
}

void CDeleteConfirmDlg::OnBtDelete() 
{
	EndDialog(IDOK);
}

void CDeleteConfirmDlg::OnBtCancel() 
{
	EndDialog(IDCANCEL);
}

HBRUSH CDeleteConfirmDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

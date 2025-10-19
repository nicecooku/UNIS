// MobileKeyManageDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "MobileKeyManageDlg.h"

#include "MobileKeyBatchDlg.h"
#include "MobileKeyHistoryDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CMobileKeyManageDlg dialog


CMobileKeyManageDlg::CMobileKeyManageDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CMobileKeyManageDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CMobileKeyManageDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
}


void CMobileKeyManageDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CMobileKeyManageDlg)
	DDX_Control(pDX, IDC_TAB_ISSUE, m_TabManage);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CMobileKeyManageDlg, CDialog)
	//{{AFX_MSG_MAP(CMobileKeyManageDlg)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMobileKeyManageDlg message handlers

BOOL CMobileKeyManageDlg::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	
	return CDialog::PreTranslateMessage(pMsg);
}

BOOL CMobileKeyManageDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	
	SetWindowText(theApp.multiLang->GetTextItem(TDS_MKEY_MANAGEMENT));

	m_TabManage.SetDlgPages(2, true);
	m_TabManage.AddDlgPages(new CMobileKeyBatchDlg, IDD_MOBILEKEY_BATCH, theApp.multiLang->GetTextItem(TDS_MOBILEKEY_BATCH));	
	m_TabManage.AddDlgPages(new CMobileKeyHistoryDlg, IDD_MOBILEKEY_HISTORY, theApp.multiLang->GetTextItem(TDS_MKEY_ISSUE_HISTORY));

	m_TabManage.Init();		
	
	DWORD dwFlags = 0;
	dwFlags |= ETC_FLAT;
	dwFlags |= ETC_COLOR;
	dwFlags |= ETC_SELECTION;
	
	m_TabManage.SetBkgndColor(BACKCOLOR);
	m_TabManage.EnableDraw(BTC_NONE);
	m_TabManage.EnableCustomLook(TRUE, dwFlags);
	m_TabManage.Invalidate();
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

HBRUSH CMobileKeyManageDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
// 	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
//    		pDC->SetBkMode(TRANSPARENT);
// 		return theApp.dlgBkBrush;
//   	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

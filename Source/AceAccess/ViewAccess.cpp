// ViewAccess.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "ViewAccess.h"
#include "MainFrm.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CViewAccess

IMPLEMENT_DYNCREATE(CViewAccess, CFormView)

void CViewAccess::RefreshControls()
{
	// View Text 변경
	m_stViewTitle.SetText(theApp.multiLang->GetTextItem(TDS_ACCESSCONTROL_INFO))
		.SetFontSize(16).SetFontBold(true);

	// Text 변경
}

CViewAccess::CViewAccess()
	: CFormView(CViewAccess::IDD)
{
	//{{AFX_DATA_INIT(CViewAccess)
	//}}AFX_DATA_INIT
	m_ctlmsg = &((CMainFrame*)AfxGetMainWnd())->m_wndStatusBar;
	after_initial = false;
}

CViewAccess::~CViewAccess()
{
}

void CViewAccess::DoDataExchange(CDataExchange* pDX)
{
	CFormView::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CViewAccess)
	DDX_Control(pDX, IDC_ST_VIEW_TITLE, m_stViewTitle);
	DDX_Control(pDX, IDC_TAB, m_tabCtrl);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CViewAccess, CFormView)
	//{{AFX_MSG_MAP(CViewAccess)
	ON_WM_SIZE()
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CViewAccess diagnostics

#ifdef _DEBUG
void CViewAccess::AssertValid() const
{
	CFormView::AssertValid();
}

void CViewAccess::Dump(CDumpContext& dc) const
{
	CFormView::Dump(dc);
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CViewAccess message handlers

void CViewAccess::OnInitialUpdate() 
{
	CFormView::OnInitialUpdate();
	
	// TODO: Add your specialized code here and/or call the base class
	RefreshControls();
	
	m_tabCtrl.InsertItem(0, theApp.multiLang->GetTextItem(TDS_TIMEZONE));
	m_tabCtrl.InsertItem(1, theApp.multiLang->GetTextItem(TDS_ACCESSTIME));
	m_tabCtrl.InsertItem(2, theApp.multiLang->GetTextItem(TDS_ACCESSAREA));
	m_tabCtrl.InsertItem(3, theApp.multiLang->GetTextItem(TDS_ACCESSGROUP));
	m_tabCtrl.Init();	

	DWORD dwFlags = 0;
	dwFlags |= ETC_FLAT;
	dwFlags |= ETC_COLOR;
	dwFlags |= ETC_SELECTION;
	
	m_tabCtrl.SetBkgndColor(BACKCOLOR);
	m_tabCtrl.EnableDraw(BTC_NONE); 
	m_tabCtrl.EnableCustomLook(TRUE, dwFlags);
	m_tabCtrl.Invalidate();

	after_initial = true;
}

void CViewAccess::OnSize(UINT nType, int cx, int cy) 
{
	CFormView::OnSize(nType, cx, cy);
	
	// TODO: Add your message handler code here
	if(after_initial) // After InitialUpdate
	{
		RECT	rcClient, rcControl;
		// View Title Width 확대
		GetClientRect(&rcClient);
		
		m_stViewTitle.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_stViewTitle.MoveWindow(rcControl.left, rcControl.top, rcClient.right-rcClient.left, rcControl.bottom-rcControl.top);

		// Tab Control 위치
		m_tabCtrl.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_tabCtrl.MoveWindow(rcControl.left, rcControl.top, rcClient.right-rcClient.left-rcControl.left-10, rcClient.bottom - rcClient.top - rcControl.top - 10);
		
/*
		// View List Width, Height 확대
		m_lclist.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_lclist.MoveWindow(rcControl.left, rcControl.top, rcClient.right-rcClient.left-rcControl.left-10, rcClient.bottom - rcClient.top - rcControl.top - 10);

		m_tabCtrl.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_tabCtrl.MoveWindow(rcControl.left, rcControl.top, rcClient.right-rcClient.left-rcControl.left-10, rcClient.bottom - rcClient.top - rcControl.top - 10);

		m_tabCtrl.m_tab1->GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_tabCtrl.m_tab1->MoveWindow(rcControl.left, rcControl.top, rcClient.right-rcClient.left-rcControl.left-10, rcClient.bottom - rcClient.top - rcControl.top - 10);

		// View List Width, Height 확대
		m_tabCtrl.m_tab1->m_lclist.GetWindowRect(&rcControl);
		ScreenToClient(&rcControl);
		m_tabCtrl.m_tab1->m_lclist.MoveWindow(rcControl.left, rcControl.top, rcClient.right-rcClient.left-rcControl.left-10, rcClient.bottom - rcClient.top - rcControl.top - 10);

*/
	}		
}


HBRUSH CViewAccess::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	/*
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	*/
	HBRUSH hbr = CFormView::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

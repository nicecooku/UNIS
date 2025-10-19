// ExternalControl.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "ViewExternalControl.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CViewExternalControl dialog


CViewExternalControl::CViewExternalControl(CWnd* pParent /*=NULL*/)
	: CDialog(CViewExternalControl::IDD, pParent)
{
	//{{AFX_DATA_INIT(CViewExternalControl)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
}

 
void CViewExternalControl::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CViewExternalControl)
	DDX_Control(pDX, IDC_TAB, m_tabCtrl);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CViewExternalControl, CDialog)
	//{{AFX_MSG_MAP(CViewExternalControl)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CViewExternalControl message handlers

BOOL CViewExternalControl::OnInitDialog() 
{
	CDialog::OnInitDialog();
	SetWindowText(theApp.multiLang->GetTextItem(TDS_EXCONTROL));
	m_tabCtrl.InsertItem(TAB_SYNC_USER, theApp.multiLang->GetTextItem(TDS_EXCONTROL_SYNCUSER));
	m_tabCtrl.InsertItem(TAB_ENVIRENMENT_SET, theApp.multiLang->GetTextItem(TDS_EXCONTROL_SETENVIRENMENT));
	m_tabCtrl.Init();

	DWORD dwFlags = 0;
	dwFlags |= ETC_FLAT;
	dwFlags |= ETC_COLOR;
	dwFlags |= ETC_SELECTION;
	
	m_tabCtrl.SetBkgndColor(BACKCOLOR);
	m_tabCtrl.EnableDraw(BTC_NONE); 
	m_tabCtrl.EnableCustomLook(TRUE, dwFlags);
	m_tabCtrl.Invalidate();

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}


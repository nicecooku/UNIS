// OutputWorkStateDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "PrePrintView.h"
#include "OutputWorkStateDlg.h"
#include "OutputStateLateDlg.h"
#include "OutputStateLackDlg.h"
#include "OutputStateAbsentDlg.h"

#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// COutputWorkStateDlg dialog


COutputWorkStateDlg::COutputWorkStateDlg(CWnd* pParent /*=NULL*/)
	: CDialog(COutputWorkStateDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(COutputWorkStateDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
	m_BasicTabID = -1;
}


void COutputWorkStateDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(COutputWorkStateDlg)
	DDX_Control(pDX, IDC_TB_CTRL, m_TabCtrl);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(COutputWorkStateDlg, CDialog)
	//{{AFX_MSG_MAP(COutputWorkStateDlg)
	ON_WM_DESTROY()
	ON_WM_CTLCOLOR()
	ON_NOTIFY(NM_CLICK, IDC_TB_CTRL, OnClickTbCtrl)
	ON_COMMAND(ID_FILE_PRINT, OnFilePrint)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// COutputWorkStateDlg message handlers

BOOL COutputWorkStateDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	SetWindowText(theApp.multiLang->GetTextItem(TDS_OUTPUT_WORK_STATE));

	m_TabCtrl.SetDlgPages(3, true);
	m_TabCtrl.AddDlgPages(new COutputStateLateDlg, IDD_OUTPUT_STATE_LATE, theApp.multiLang->GetTextItem(TDS_OUTPUT_STATE_LATE));
	m_TabCtrl.AddDlgPages(new COutputStateLackDlg, IDD_OUTPUT_STATE_LACK, theApp.multiLang->GetTextItem(TDS_OUTPUT_STATE_LACK));
	m_TabCtrl.AddDlgPages(new COutputStateAbsentDlg, IDD_OUTPUT_STATE_ABSENT, theApp.multiLang->GetTextItem(TDS_OUTPUT_STATE_ABSENT));

	m_TabCtrl.Init();

	DWORD dwFlags = 0;
	dwFlags |= ETC_FLAT;
	dwFlags |= ETC_COLOR;
	dwFlags |= ETC_SELECTION;

	m_TabCtrl.SetBkgndColor(BACKCOLOR);
	m_TabCtrl.EnableDraw(BTC_NONE); 
	m_TabCtrl.EnableCustomLook(TRUE, dwFlags);
	m_TabCtrl.Invalidate();	

	if(m_BasicTabID != -1)
		m_TabCtrl.ChangeTab(m_BasicTabID);

	UpdateData(FALSE);
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void COutputWorkStateDlg::OnDestroy() 
{
	CDialog::OnDestroy();
	
	// TODO: Add your message handler code here
	
}

HBRUSH COutputWorkStateDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void COutputWorkStateDlg::OnClickTbCtrl(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	//m_TabCtrl.ChangeTab(1);
	*pResult = 0;
}

void COutputWorkStateDlg::OnFilePrint() 
{
//	if(m_TabCtrl.m_tabCurrent == 0)
//		((COutputStateLateDlg*)(m_TabCtrl.m_tabPages[m_TabCtrl.m_tabCurrent]))->PrintProcess();
	m_TabCtrl.m_tabPages[m_TabCtrl.m_tabCurrent]->SendMessage(WM_COMMAND, MAKELONG(ID_FILE_PRINT, 0), 0L);
}

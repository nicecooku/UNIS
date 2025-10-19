// LogSearchMainDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "PrePrintView.h"
#include "LogSearchMainDlg.h"
#include "LogAccessDlg.h"
#include "LogAuditServerDlg.h"
#include "LogAuditTerminalDlg.h"
#include "LogAdminLogonDlg.h"
#include "LogMapEventDlg.h"
#include "LogTempRecordDlg.h"
#include "LogTerminalCommandDlg.h"
#include "LogSynchUserDlg.h"
#include "LogUserMessageDlg.h"


#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CLogSearchMainDlg dialog


CLogSearchMainDlg::CLogSearchMainDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CLogSearchMainDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CLogSearchMainDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
	m_BasicTabID = -1;
}


void CLogSearchMainDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CLogSearchMainDlg)
	DDX_Control(pDX, IDC_TB_CTRL, m_TabCtrl);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CLogSearchMainDlg, CDialog)
	//{{AFX_MSG_MAP(CLogSearchMainDlg)
	ON_WM_DESTROY()
	ON_WM_CTLCOLOR()
	ON_NOTIFY(NM_CLICK, IDC_TB_CTRL, OnClickTbCtrl)
	ON_COMMAND(ID_FILE_PRINT, OnFilePrint)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CLogSearchMainDlg message handlers

BOOL CLogSearchMainDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	SetWindowText(theApp.multiLang->GetTextItem(TDS_LOG_SEARCH));

	m_TabCtrl.SetDlgPages(7, true);

	m_TabCtrl.AddDlgPages(new CLogAccessDlg, IDD_LOG_ACCESS, theApp.multiLang->GetTextItem(TDS_SEARCH_ACCESSLOG));
	m_TabCtrl.AddDlgPages(new CLogAuditServerDlg, IDD_LOG_AUDITSERVER, theApp.multiLang->GetTextItem(TDS_SEARCH_AUDITSERVER));
	m_TabCtrl.AddDlgPages(new CLogAuditTerminalDlg, IDD_LOG_AUDITTERMINAL, theApp.multiLang->GetTextItem(TDS_SEARCH_AUDITTERMINAL));
	m_TabCtrl.AddDlgPages(new CLogAdminLogonDlg, IDD_LOG_ADMINLOGON, theApp.multiLang->GetTextItem(TDS_SEARCH_CLIENTLOG));
	m_TabCtrl.AddDlgPages(new CLogMapEventDlg, IDD_LOG_MAP_EVENT, theApp.multiLang->GetTextItem(TDC_MAP_EVENT_LOG));
	m_TabCtrl.AddDlgPages(new CLogTempRecordDlg, IDD_LOG_TEMP_RECORD, theApp.multiLang->GetTextItem(TDS_LOG_TEMP_RECORD));
	m_TabCtrl.AddDlgPages(new CLogTerminalCommandDlg, IDD_LOG_TERMINAL_COMMAND, theApp.multiLang->GetTextItem(TDS_LOG_TERMINAL_COMMAND));

	m_TabCtrl.Init(0);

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

void CLogSearchMainDlg::OnDestroy() 
{
	CDialog::OnDestroy();
	
	// TODO: Add your message handler code here
	
}

HBRUSH CLogSearchMainDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	/*
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	*/
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CLogSearchMainDlg::OnClickTbCtrl(NMHDR* pNMHDR, LRESULT* pResult) 
{
	// TODO: Add your control notification handler code here
	//m_TabCtrl.ChangeTab(1);
	*pResult = 0;
}

void CLogSearchMainDlg::OnFilePrint() 
{
	if(m_TabCtrl.m_tabCurrent == 0)
	{
		((CLogAccessDlg*)(m_TabCtrl.m_tabPages[m_TabCtrl.m_tabCurrent]))->OnPrintProcess();
	}
	else if(m_TabCtrl.m_tabCurrent == 4)
	{
		((CLogMapEventDlg*)(m_TabCtrl.m_tabPages[m_TabCtrl.m_tabCurrent]))->OnPrintProcess();
	}	
}

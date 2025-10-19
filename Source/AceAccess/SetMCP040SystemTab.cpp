// SetMCP040SystemTab.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetMCP040SystemTab.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040SystemTab dialog


CSetMCP040SystemTab::CSetMCP040SystemTab(CWnd* pParent /*=NULL*/)
	: CDialog(CSetMCP040SystemTab::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetMCP040SystemTab)
	m_forceArm = FALSE; 
	m_timeSync = FALSE;
	m_zoneReg = FALSE;
	m_tid = 0; 
	m_lineTime = 0;
	m_insoplog = FALSE;
	m_ConnectMode = -1;
	m_serverPassback = FALSE;
	//}}AFX_DATA_INIT
}


void CSetMCP040SystemTab::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetMCP040SystemTab)
	DDX_Check(pDX, IDC_CH_SYSTEM_FORCEARM, m_forceArm);
	DDX_Check(pDX, IDC_CH_SYSTEM_TIMESYNC, m_timeSync);
	DDX_Check(pDX, IDC_CH_SYSTEM_ZONE_REG, m_zoneReg);
	DDX_Text(pDX, IDC_ED_SYSTEM_TERMINALID, m_tid);
	DDV_MinMaxInt(pDX, m_tid, 1, 99999999);
	DDX_Text(pDX, IDC_ED_SYSTEM_LINETESTTIME, m_lineTime);
	DDV_MinMaxInt(pDX, m_lineTime, 0, 23);
	DDX_Check(pDX, IDC_CH_SYSTEM_INSIDEOPENLOG, m_insoplog);
	DDX_CBIndex(pDX, IDC_CONNECT_MODE, m_ConnectMode);
	DDX_Check(pDX, IDC_CH_PASSBACK_MODE, m_serverPassback);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetMCP040SystemTab, CDialog)
	//{{AFX_MSG_MAP(CSetMCP040SystemTab)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040SystemTab message handlers

BOOL CSetMCP040SystemTab::OnInitDialog() 
{
	CDialog::OnInitDialog();
	RefreshControls();

	((CEdit*)GetDlgItem(IDC_ED_SYSTEM_LINETESTTIME))->SetLimitText(2);
	// TODO: Add extra initialization here
	((CComboBox*)GetDlgItem(IDC_CONNECT_MODE))->SetCurSel(0);
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetMCP040SystemTab::RefreshControls()
{
	//GetDlgItem(IDC_FR_SYSTEM)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SYSTEM));
	GetDlgItem(IDC_CH_SYSTEM_FORCEARM)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MCP040_FORCEARM));	
	GetDlgItem(IDC_CH_SYSTEM_TIMESYNC)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MCP040_TIMESYNC));
	GetDlgItem(IDC_CH_SYSTEM_ZONE_REG)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MCP040_RESISTORS));
	GetDlgItem(IDC_CH_SYSTEM_INSIDEOPENLOG)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MCP040_INSIDEOPENLOG));
	GetDlgItem(IDC_ST_SYSTEM_TID)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TERMINALID));
	GetDlgItem(IDC_ST_SYSTEM_LINETESTTIME)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MCP040_LINETESTTIME));
	GetDlgItem(IDC_CH_PASSBACK_MODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SERVER_PASSBACK));
	GetDlgItem(IDC_ST_AUTHMODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTHENTICATION_MODE));
	

}

HBRUSH CSetMCP040SystemTab::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetMCP040SystemTab::ChangeControlStatus(BOOL status)
{
	HWND hChild = NULL;

	hChild = ::GetWindow(this->m_hWnd, GW_CHILD);
	while(hChild)
	{
		::EnableWindow(hChild, status);
		hChild = ::GetNextWindow(hChild, GW_HWNDNEXT);
	}
	
	// »èÁ¦ÇÔ
}

void CSetMCP040SystemTab::UpdateTab()
{
	UpdateData(FALSE);
}

BOOL CSetMCP040SystemTab::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_RETURN) return TRUE;
	}		
	return CDialog::PreTranslateMessage(pMsg);
}

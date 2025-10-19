// SetMCP040NetTab.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetMCP040NetTab.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040NetTab dialog


CSetMCP040NetTab::CSetMCP040NetTab(CWnd* pParent /*=NULL*/)
	: CDialog(CSetMCP040NetTab::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetMCP040NetTab)
	m_sport = 0;
	m_staticip = 1;  // static = Following IP address used = 0
	//}}AFX_DATA_INIT

	//memset(&m_netinfo,0,sizeof(netInfo));
}


void CSetMCP040NetTab::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetMCP040NetTab)
	DDX_Control(pDX, IDC_IPADDR_DHCPSUBNET, m_dhcpSubnet);
	DDX_Control(pDX, IDC_IPADDR_DHCPGW, m_dhcpGw);
	DDX_Control(pDX, IDC_IPADDR_DHCPCIP, m_dhcpCip);
	DDX_Control(pDX, IDC_IPADDR_SUBNET, m_subnet);
	DDX_Control(pDX, IDC_IPADDR_SIP, m_sip);
	DDX_Control(pDX, IDC_IPADDR_GW, m_gw);
	DDX_Control(pDX, IDC_IPADDR_CIP, m_cip);
	DDX_Text(pDX, IDC_ED_SPORT, m_sport);
	DDX_Radio(pDX, IDC_RD_NET_STATIC, m_staticip);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetMCP040NetTab, CDialog)
	//{{AFX_MSG_MAP(CSetMCP040NetTab)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_RD_NET_DHCP, OnNetworkMode)
	ON_BN_CLICKED(IDC_RD_NET_STATIC, OnNetworkMode)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetMCP040NetTab message handlers

BOOL CSetMCP040NetTab::OnInitDialog() 
{
	CDialog::OnInitDialog();
	RefreshControls();
	OnNetworkMode();
// 	GetDlgItem(IDC_RD_NET_DHCP)->EnableWindow(FALSE);
// 	GetDlgItem(IDC_RD_NET_STATIC)->EnableWindow(FALSE);


	//((CEdit*)GetDlgItem(IDC_ED_SPORT))->SetLimitText(3);

	// TODO: Add extra initialization here
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetMCP040NetTab::RefreshControls()
{	
	//GetDlgItem(IDC_FR_NETINFO)->SetWindowText(theApp.multiLang->GetTextItem(TDS_NETWORK));
	GetDlgItem(IDC_RD_NET_DHCP)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FR_NETWORKMODE1));
	GetDlgItem(IDC_RD_NET_STATIC)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FR_NETWORKMODE2));
	GetDlgItem(IDC_NI_ADDRCIP)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_TERMINALIP));
	GetDlgItem(IDC_NI_ADDRSUBNET)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_SUBNETMASK));
	GetDlgItem(IDC_NI_ADDRGW)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_GATEWAY));
	GetDlgItem(IDC_NI_ADDRSIP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_SERVERIP));
	GetDlgItem(IDC_ST_NI_SPORT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MCP040_NETSPORT));

}

HBRUSH CSetMCP040NetTab::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetMCP040NetTab::ChangeControlStatus(BOOL status)
{
	HWND hChild = NULL;

	hChild = ::GetWindow(this->m_hWnd, GW_CHILD);
	while(hChild)
	{
		::EnableWindow(hChild, status);
		hChild = ::GetNextWindow(hChild, GW_HWNDNEXT);
	}
	
	// 삭제함
}

void CSetMCP040NetTab::UpdateTab()
{
	UpdateData(FALSE);
	ChangeNetworkMode();

}

void CSetMCP040NetTab::OnNetworkMode() 
{
	UpdateData(TRUE);
	ChangeNetworkMode();
}

void CSetMCP040NetTab::ChangeNetworkMode() 
{
	if(m_staticip == 1) // dhcp = Automatic IP.. = 1
	{
		// 자동ip일때
		GetDlgItem(IDC_IPADDR_CIP)->EnableWindow(FALSE);
		GetDlgItem(IDC_IPADDR_SUBNET)->EnableWindow(FALSE);
		GetDlgItem(IDC_IPADDR_GW)->EnableWindow(FALSE);
		GetDlgItem(IDC_IPADDR_SIP)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_SPORT)->EnableWindow(TRUE);
	}
	else // static = Following IP address used = 0
	{
		// 수동ip일때
		GetDlgItem(IDC_IPADDR_CIP)->EnableWindow(TRUE);
		GetDlgItem(IDC_IPADDR_SUBNET)->EnableWindow(TRUE);
		GetDlgItem(IDC_IPADDR_GW)->EnableWindow(TRUE);
		GetDlgItem(IDC_IPADDR_SIP)->EnableWindow(TRUE);
		GetDlgItem(IDC_ED_SPORT)->EnableWindow(TRUE);

	}	
}

BOOL CSetMCP040NetTab::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	if(pMsg->message == WM_KEYDOWN)
	{
		if(pMsg->wParam == VK_RETURN) return TRUE;
	}		
	return CDialog::PreTranslateMessage(pMsg);
}

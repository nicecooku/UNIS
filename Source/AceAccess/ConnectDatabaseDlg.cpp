// ConnectDatabaseDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "ConnectDatabaseDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CConnectDatabaseDlg dialog
extern System_Config	sc;

CConnectDatabaseDlg::CConnectDatabaseDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CConnectDatabaseDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CConnectDatabaseDlg)
	m_udbServerPort = 0;
	m_aceServerPort = 0;
	//}}AFX_DATA_INIT
}


void CConnectDatabaseDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CConnectDatabaseDlg)
	DDX_Control(pDX, IDC_IP_ACESERVERIP, m_aceServerIP);
	DDX_Control(pDX, IDC_IP_UDBSERVERIP, m_udbServerIP);
	DDX_Text(pDX, IDC_ED_UDBSERVERPORT, m_udbServerPort);
	DDX_Text(pDX, IDC_ED_ACESERVERPORT, m_aceServerPort);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CConnectDatabaseDlg, CDialog)
	//{{AFX_MSG_MAP(CConnectDatabaseDlg)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CConnectDatabaseDlg message handlers


void CConnectDatabaseDlg::RefreshControls() 
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_NETWORK)); // Title
	GetDlgItem(IDC_FR_DATABASE_CONNECT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_DATABASE_SERVER));	//BY_SOHN_20080710
	GetDlgItem(IDC_ST_UDBSERVERIP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_IPADDRESS));
	GetDlgItem(IDC_ST_UDBSERVERPORT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TCPPORT));

	GetDlgItem(IDC_FR_SERVER_CONNECT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTH_SERVER));
	GetDlgItem(IDC_ST_ACESERVERIP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_IPADDRESS));
	GetDlgItem(IDC_ST_ACESERVERPORT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TCPPORT));

	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDCANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CANCEL));
}

BOOL CConnectDatabaseDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	RefreshControls();
	// TODO: Add extra initialization here

	char stemp[256];
	GetPrivateProfileString("Server Config", "UDBServerIP", "127.0.0.1", sc.udbServerIP, sizeof sc.udbServerIP, theApp.m_szINIPath);
	GetPrivateProfileString("Server Config", "UDBServerPort", "9872", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.udbServerPort = atol(stemp);

	// ¼­¹ö Config
	GetPrivateProfileString("Server Config", "UNIS_ServerIP", "127.0.0.1", sc.unisServerIP, sizeof sc.unisServerIP, theApp.m_szINIPath);
	GetPrivateProfileString("Server Config", "UNIS_ServerPort", "9871", stemp, sizeof stemp, theApp.m_szINIPath);
	sc.unisServerPort = atol(stemp);

	BYTE	ip[4];
	ipStrToAddr(sc.udbServerIP, ip);
	m_udbServerIP.SetAddress(ip[0], ip[1], ip[2], ip[3]);
	m_udbServerPort = sc.udbServerPort;

	ipStrToAddr(sc.unisServerIP, ip);
	m_aceServerIP.SetAddress(ip[0], ip[1], ip[2], ip[3]);
	m_aceServerPort = sc.unisServerPort;

	SetWindowPos(&CWnd::wndTopMost, 0, 0, 0, 0, SWP_NOMOVE|SWP_NOSIZE);

	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}


void CConnectDatabaseDlg::OnCancel() 
{
	// TODO: Add extra cleanup here
	
	CDialog::OnCancel();
}

void CConnectDatabaseDlg::OnOK() 
{
	// TODO: Add extra validation here
	// TODO: Add your control notification handler code here
	// Database Config
	UpdateData(TRUE);

	BYTE ip[4];
	
	m_udbServerIP.GetAddress(ip[0], ip[1], ip[2], ip[3]);
	sprintf(sc.udbServerIP, "%d.%d.%d.%d", ip[0], ip[1], ip[2], ip[3]);
	sc.udbServerPort = m_udbServerPort;

	m_aceServerIP.GetAddress(ip[0], ip[1], ip[2], ip[3]);
	sprintf(sc.unisServerIP, "%d.%d.%d.%d", ip[0], ip[1], ip[2], ip[3]);
	sc.unisServerPort = m_aceServerPort;

	char stemp[256];
	WritePrivateProfileString("Server Config", "UDBServerIP", sc.udbServerIP, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.udbServerPort);
	WritePrivateProfileString("Server Config", "UDBServerPort", stemp, theApp.m_szINIPath);

	// Server Config
	WritePrivateProfileString("Server Config", "UNIS_ServerIP", sc.unisServerIP, theApp.m_szINIPath);
	sprintf(stemp, "%d", sc.unisServerPort);
	WritePrivateProfileString("Server Config", "UNIS_ServerPort", stemp, theApp.m_szINIPath);

	CDialog::OnOK();
}

HBRUSH CConnectDatabaseDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 

	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

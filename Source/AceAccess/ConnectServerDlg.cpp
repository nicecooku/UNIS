// ConnectServerDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "ConnectServerDlg.h"
#include "../Common/UCSocketClient/UCSocketClient.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;

/////////////////////////////////////////////////////////////////////////////
// CConnectServerDlg dialog


CConnectServerDlg::CConnectServerDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CConnectServerDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CConnectServerDlg)
	//}}AFX_DATA_INIT
}


void CConnectServerDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CConnectServerDlg)
	DDX_Control(pDX, IDC_IPADDRESS1, m_ip);
	DDX_Control(pDX, IDC_ED_MESSAGE, m_ctlmsg);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CConnectServerDlg, CDialog)
	//{{AFX_MSG_MAP(CConnectServerDlg)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CConnectServerDlg message handlers

void CConnectServerDlg::RefreshControls() 
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_TITLE_CONNECTSERVER));

	GetDlgItem(IDC_ST_SERVERIP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_IPADDRESS));
	GetDlgItem(IDCANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CLOSE));
	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONNECT));
}

BOOL CConnectServerDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();
	// TODO: Add extra initialization here
	
	BYTE bip[4];
	char buf[4];

	int s = 0, e = 0;

	for(int i = 0; i < 4; i ++)
	{
		e = m_ipStr.Find(".", s);
		memset(buf, 0, sizeof buf);
		if(e == -1)
			e = m_ipStr.GetLength(); 
		memcpy(buf, m_ipStr.Mid(s), e-s);
		bip[i] = atoi(buf);		
		s = e+1;
	}
	
	m_ip.SetAddress(bip[0], bip[1], bip[2], bip[3]);

	SetWindowPos(&CWnd::wndTopMost, 0, 0, 0, 0, SWP_NOMOVE|SWP_NOSIZE);

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CConnectServerDlg::OnOK() 
{
	// TODO: Add extra validation here
	UpdateData(TRUE);

	char ip[20];
	BYTE bip[4];

	m_ip.GetAddress(bip[0], bip[1], bip[2], bip[3]);
	wsprintf(ip, "%d.%d.%d.%d", bip[0], bip[1], bip[2], bip[3]);
	if(!theApp.pSocket->ConnectServer(ip, sc.unisServerPort))
	//if(!theApp.pSocket->Connect(ip, sc.unisServerPort))
	{
		m_ctlmsg.SetWindowText("Server Connection Fail !!!");
		return;
	}
	
	CDialog::OnOK();
}

HBRUSH CConnectServerDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 

	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

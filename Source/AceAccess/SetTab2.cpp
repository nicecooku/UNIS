// SetTab2.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetTab2.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetTab2 dialog


CSetTab2::CSetTab2(CWnd* pParent /*=NULL*/)
	: CDialog(CSetTab2::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetTab2)
	m_staticip = 0;
	m_nPort = 9870;
	m_strName = _T("");
	m_Connect = 0;
	m_Work = 0;
	//}}AFX_DATA_INIT
}


void CSetTab2::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetTab2)
	DDX_Control(pDX, IDC_CONNECT_MODE, m_cbConnect);
	DDX_CBIndex(pDX, IDC_CONNECT_MODE, m_Connect);
	DDX_Control(pDX, IDC_WORKING_MODE, m_cbWork);
	DDX_CBIndex(pDX, IDC_WORKING_MODE, m_Work);
	DDX_Control(pDX, IDC_IPADDRESS4, m_ctlSIP);
	DDX_Control(pDX, IDC_IPADDRESS1, m_ctlTIP);
	DDX_Control(pDX, IDC_IPADDRESS3, m_ctlTGateway);
	DDX_Control(pDX, IDC_IPADDRESS2, m_ctlTSubnet);
	DDX_Radio(pDX, IDC_NETWORK_MODE1, m_staticip);
	DDX_Text(pDX, IDC_ED_PORT, m_nPort);
	DDX_Text(pDX, IDC_ED_NAME, m_strName);
//	DDX_Control(pDX, IDC_FRAME1, m_frame1);
//	DDX_Control(pDX, IDC_FRAME2, m_frame2);
//	DDX_Control(pDX, IDC_FRAME3, m_frame3);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetTab2, CDialog)
	//{{AFX_MSG_MAP(CSetTab2)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_NETWORK_MODE1, OnNetworkMode)
	ON_BN_CLICKED(IDC_NETWORK_MODE2, OnNetworkMode)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetTab2 message handlers

HBRUSH CSetTab2::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CSetTab2::RefreshControls()	//by_sohn_20080714
{
	GetDlgItem(IDC_NETWORK_MODE1)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FR_NETWORKMODE1));
	GetDlgItem(IDC_NETWORK_MODE2)->SetWindowText(theApp.multiLang->GetTextItem(TDC_FR_NETWORKMODE2));
	GetDlgItem(IDC_ST_TERMINALIP)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_TERMINALIP));
	GetDlgItem(IDC_ST_SUBNETMASK)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_SUBNETMASK));
	GetDlgItem(IDC_ST_GATEWAY)->SetWindowText(theApp.multiLang->GetTextItem(TDC_ST_GATEWAY));

	GetDlgItem(IDC_ST_AUTHMODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTHMODE));
	GetDlgItem(IDC_ST_OPMODE)->SetWindowText(theApp.multiLang->GetTextItem(TDS_OPMODE));
	GetDlgItem(IDC_ST_PRTTEXT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PRTTEXT));
	
	GetDlgItem(IDC_ST_SERVERIP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_IPADDRESS));
	GetDlgItem(IDC_ST_SOCKETPORT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TCPPORT));

	GetDlgItem(IDC_FRAME2)->SetWindowText(theApp.multiLang->GetTextItem(TDS_AUTH_SERVER));
	GetDlgItem(IDC_FRAME3)->SetWindowText(theApp.multiLang->GetTextItem(TDS_FUNCTION));
}

BOOL CSetTab2::OnInitDialog() 
{
	CDialog::OnInitDialog();

	RefreshControls();

	/*
	m_frame1.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER);

	m_frame2.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER);
	
	m_frame3.SetCatptionTextColor(FRAMETEXT).SetFontBold(TRUE)
	.SetBackgroundColor(BACKCOLOR)
	.SetBorderColor(FRAMEBORDER);
	*/

	m_cbWork.AddString(theApp.multiLang->GetTextItem(TDS_ACCESS_CONTROL));
	m_cbWork.AddString(theApp.multiLang->GetTextItem(TDS_TIME_ATTENDANCE));
	m_cbWork.AddString(theApp.multiLang->GetTextItem(TDS_MEAL));
	//m_cbWork.AddString(theApp.multiLang->GetTextItem(TDS_SHIFT));
	m_cbWork.AddString("Shift");
	m_cbWork.AddString(theApp.multiLang->GetTextItem(TDS_PEOPLECOUNT));
	
	m_cbConnect.SetCurSel(m_Connect);
	m_cbWork.SetCurSel(m_Work);
	
	// 현재 서버 IP 표시	2007.10.08 
	CString szServerIP;
	BYTE bip[4];
	char buf[4];
	
	int s = 0, e = 0;
	szServerIP = "127.0.0.1";

	for(int i = 0; i < 4; i ++)
	{
		e = szServerIP.Find(".", s);
		ZeroMemory(buf, sizeof buf);
		if(e == -1)
			e = szServerIP.GetLength(); 
		memcpy(buf, szServerIP.Mid(s), e-s);
		bip[i] = atoi(buf);		
		s = e+1;
	}
	
	m_ctlSIP.SetAddress(bip[0], bip[1], bip[2], bip[3]);
	
	UpdateTab();
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetTab2::UpdateTab()
{
	UpdateData(FALSE);
	OnNetworkMode();
}

void CSetTab2::OnNetworkMode() 
{
	UpdateData(TRUE);
	
	/*
	if(m_staticip == 0)
	{
		// 자동ip일때
		GetDlgItem(IDC_IPADDRESS1)->EnableWindow(FALSE);
		GetDlgItem(IDC_IPADDRESS2)->EnableWindow(FALSE);
		GetDlgItem(IDC_IPADDRESS3)->EnableWindow(FALSE);
	}
	else
	{
		// 수동ip일때
		GetDlgItem(IDC_IPADDRESS1)->EnableWindow(TRUE);
		GetDlgItem(IDC_IPADDRESS2)->EnableWindow(TRUE);
		GetDlgItem(IDC_IPADDRESS3)->EnableWindow(TRUE);
	}
	*/
}


void CSetTab2::ChangeControlStatus(BOOL status)
{
	HWND hChild = NULL;

	hChild = ::GetWindow(this->m_hWnd, GW_CHILD);
	while(hChild)
	{
		::EnableWindow(hChild, status);
		hChild = ::GetNextWindow(hChild, GW_HWNDNEXT);
	}
	
	GetDlgItem(IDC_NETWORK_MODE1)->EnableWindow(FALSE);
	GetDlgItem(IDC_NETWORK_MODE2)->EnableWindow(FALSE);
	GetDlgItem(IDC_IPADDRESS1)->EnableWindow(FALSE);
	GetDlgItem(IDC_IPADDRESS2)->EnableWindow(FALSE);
	GetDlgItem(IDC_IPADDRESS3)->EnableWindow(FALSE);
#ifndef _DEBUG	
	GetDlgItem(IDC_IPADDRESS4)->EnableWindow(FALSE);	
	GetDlgItem(IDC_ED_PORT)->EnableWindow(FALSE);	
#endif	
	// 삭제함
}
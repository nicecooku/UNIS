// CCTVLogonDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "CCTVLogonDlg.h"

#ifdef _NVR

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CCCTVLogonDlg dialog


CCCTVLogonDlg::CCCTVLogonDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CCCTVLogonDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CCCTVLogonDlg)
	m_strConnectID = _T("");
	m_strConnectPort = _T("");
	m_strConnectPwd = _T("");
	//}}AFX_DATA_INIT
}


void CCCTVLogonDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CCCTVLogonDlg)
	DDX_Control(pDX, IDC_IPADDR, m_ctrlIPAddr);
	DDX_Text(pDX, IDC_ED_ID, m_strConnectID);
	DDX_Text(pDX, IDC_ED_PORT, m_strConnectPort);
	DDX_Text(pDX, IDC_ED_PW, m_strConnectPwd);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CCCTVLogonDlg, CDialog)
	//{{AFX_MSG_MAP(CCCTVLogonDlg)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CCCTVLogonDlg message handlers

HBRUSH CCCTVLogonDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

BOOL CCCTVLogonDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	RefreshControls();

	BYTE ip[16]={0,};
	hostent *hent = gethostbyname(m_strConnectIP);
	memcpy(ip, *hent->h_addr_list, hent->h_length);
	m_ctrlIPAddr.SetAddress(ip[0], ip[1], ip[2], ip[3]);

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CCCTVLogonDlg::RefreshControls()
{
	SetWindowText(theApp.multiLang->GetTextItem(TDS_CAMERA_ACCOUNT));
	GetDlgItem(IDC_ST_PORT)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TCPPORT));
	GetDlgItem(IDC_ST_ID)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONNECT_ID));
	GetDlgItem(IDC_ST_PW)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PASSWORD));
	GetDlgItem(IDC_ST_IPADDR)->SetWindowText(theApp.multiLang->GetTextItem(TDS_IPADDRESS));
	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_OK));
	GetDlgItem(IDCANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CANCEL));
}

void CCCTVLogonDlg::OnOK() 
{
	// TODO: Add extra validation here
	UpdateData(TRUE);

	CCCTVConfigDlg* pParent = (CCCTVConfigDlg*)GetParent();
	pParent->m_strDetectID = m_strConnectID;
	pParent->m_strDetectPwd = m_strConnectPwd;
	pParent->m_strDetectPort = m_strConnectPort;

	BYTE ip[16]={0,};
	m_ctrlIPAddr.GetAddress(ip[0], ip[1], ip[2], ip[3]);

	CString str; str.Format("%d.%d.%d.%d", ip[0], ip[1], ip[2], ip[3]) ;
	pParent->m_strDetectIP = str;
	CDialog::OnOK();
}

#endif	//NVR
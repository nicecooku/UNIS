// AboutDlg.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "AppVersion.h"
#include "AboutDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[]  = __FILE__;
#endif

extern System_Config	sc;

/////////////////////////////////////////////////////////////////////////////
// CAboutDlg dialog

CAboutDlg::CAboutDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CAboutDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CAboutDlg)
	m_libVersion = _T("");
	m_makeCompany = _T("");
	//}}AFX_DATA_INIT
}

void CAboutDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CAboutDlg)
	DDX_Text(pDX, IDC_FPLIB_VERSION, m_libVersion);
	DDX_Text(pDX, IDC_MAKE_COMPANY, m_makeCompany);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CAboutDlg, CDialog)
	//{{AFX_MSG_MAP(CAboutDlg)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CAboutDlg message handlers
void CAboutDlg::RefreshControls()	//by_sohn_20080710
{
	SetWindowText("Program Information");
	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_OK));
}


BOOL CAboutDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	RefreshControls();
	
	// TODO: Add extra initialization here
	m_makeCompany = DEF_PRGM_COPYRIGHT;
	m_libVersion.Format("UCBioBSP Library Version : %d.%d.%d.%d", sc.verSDK.Major1, sc.verSDK.Major2, sc.verSDK.Minor1, sc.verSDK.Minor2);

	CString	str;

	str.Find(".", 0);



	str.Format("Product Version : %s", DEF_PRODUCT_VERSION);
	GetDlgItem(IDC_PRODUCT_VERSION)->SetWindowText(str);
	str.Format("Client Version : %s", theApp.m_szAppVersion);
	GetDlgItem(IDC_CLIENT_VERSION)->SetWindowText(str);
	str.Format("Server Version : %s", theApp.m_szSvrVersion);
	GetDlgItem(IDC_SERVER_VERSION)->SetWindowText(str);
	str.Format("UDB Version : %s", theApp.m_szUDBVersion);
	GetDlgItem(IDC_UDB_VERSION)->SetWindowText(str);

	UpdateData(FALSE);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

HBRUSH CAboutDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

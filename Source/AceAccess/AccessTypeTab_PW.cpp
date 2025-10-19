// AccessTypeTab_PW.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "AccessTypeTab_PW.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CAccessTypeTab_PW dialog


CAccessTypeTab_PW::CAccessTypeTab_PW(CWnd* pParent /*=NULL*/)
	: CDialog(CAccessTypeTab_PW::IDD, pParent)
{
	//{{AFX_DATA_INIT(CAccessTypeTab_PW)
	m_pwd0 = _T("");
	m_pwd1 = _T("");
	//}}AFX_DATA_INIT
}


void CAccessTypeTab_PW::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CAccessTypeTab_PW)
	DDX_Text(pDX, IDC_ED_PWD0, m_pwd0);
	DDX_Text(pDX, IDC_ED_PWD1, m_pwd1);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CAccessTypeTab_PW, CDialog)
	//{{AFX_MSG_MAP(CAccessTypeTab_PW)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CAccessTypeTab_PW message handlers

BOOL CAccessTypeTab_PW::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	
	RefreshControls();
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CAccessTypeTab_PW::RefreshControls()
{
	GetDlgItem(IDC_ST_INPUT_PASSWORD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_INPUTPWD));
	GetDlgItem(IDC_ST_CONFIRM_PASSWORD2)->SetWindowText(theApp.multiLang->GetTextItem(TDS_CONFIRMPWD));
	((CEdit*)GetDlgItem(IDC_ED_PWD0))->SetLimitText(SIZE_PASSWORD);
	((CEdit*)GetDlgItem(IDC_ED_PWD1))->SetLimitText(SIZE_PASSWORD);
}

void CAccessTypeTab_PW::SetDataToView(char * pPassword)
{
	m_pwd0 = m_pwd1 = pPassword;
	UpdateData(FALSE);
}

char * CAccessTypeTab_PW::GetDataFromView()
{
	UpdateData(TRUE);
	//l_password = sprintf(d_password, m_pwd0);
	return m_pwd0.GetBuffer(0);
}

HBRUSH CAccessTypeTab_PW::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

void CAccessTypeTab_PW::Initialize()
{
	m_pwd0 = m_pwd1 = "";
	UpdateData(FALSE);
}

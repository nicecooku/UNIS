// RegCompanyInfo.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "RegCompanyInfoDlg.h"
#include "RegOfficeDlg.h"
#include "RegPostDlg.h"
#include "RegStaffDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"


#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CRegCompanyInfoDlg dialog


CRegCompanyInfoDlg::CRegCompanyInfoDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CRegCompanyInfoDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CRegCompanyInfoDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
}


void CRegCompanyInfoDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CRegCompanyInfoDlg)
	DDX_Control(pDX, IDC_TB_CTRL, m_TabCtrl);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CRegCompanyInfoDlg, CDialog)
	//{{AFX_MSG_MAP(CRegCompanyInfoDlg)
	ON_WM_DESTROY()
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CRegCompanyInfoDlg message handlers

BOOL CRegCompanyInfoDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	SetWindowText(theApp.multiLang->GetTextItem(TDS_COMPANY_INFO));

	m_TabCtrl.SetDlgPages(3, true);

	m_TabCtrl.AddDlgPages(new CRegOfficeDlg, IDD_REG_OFFICE, theApp.multiLang->GetTextItem(TDS_BRANCH));
	m_TabCtrl.AddDlgPages(new CRegPostDlg, IDD_REG_POST, theApp.multiLang->GetTextItem(TDS_DEPARTMENT));
	m_TabCtrl.AddDlgPages(new CRegStaffDlg, IDD_REG_STAFF, theApp.multiLang->GetTextItem(TDS_TITLE));

	m_TabCtrl.Init();

	DWORD dwFlags = 0;
	dwFlags |= ETC_FLAT;
	dwFlags |= ETC_COLOR;
	dwFlags |= ETC_SELECTION;

	m_TabCtrl.SetBkgndColor(BACKCOLOR);
	m_TabCtrl.EnableDraw(BTC_NONE); 
	m_TabCtrl.EnableCustomLook(TRUE, dwFlags);
	m_TabCtrl.Invalidate();	

	UpdateData(FALSE);
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CRegCompanyInfoDlg::OnDestroy() 
{
	CDialog::OnDestroy();
	
	// TODO: Add your message handler code here
	
}

HBRUSH CRegCompanyInfoDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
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

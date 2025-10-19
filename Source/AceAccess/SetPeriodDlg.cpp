// SetPeriodDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetPeriodDlg.h"
#include "../Common/UCMultiLang/UCMultiLang.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetPeriodDlg dialog

CTime g_StartDate, g_EndDate;

CSetPeriodDlg::CSetPeriodDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetPeriodDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetPeriodDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
}


void CSetPeriodDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetPeriodDlg)
	DDX_Control(pDX, IDC_DT_TIME2, m_dttime2);
	DDX_Control(pDX, IDC_DT_TIME1, m_dttime1);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetPeriodDlg, CDialog)
	//{{AFX_MSG_MAP(CSetPeriodDlg)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetPeriodDlg message handlers

HBRUSH CSetPeriodDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

BOOL CSetPeriodDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	GetDlgItem(IDC_ST_PERIOD)->SetWindowText(theApp.multiLang->GetTextItem(TDS_PERIOD));
	GetDlgItem(IDOK)->SetWindowText(theApp.multiLang->GetTextItem(TDM_APPLY));
	GetDlgItem(IDCANCEL)->SetWindowText(theApp.multiLang->GetTextItem(TDM_CANCEL));
	
	m_dttime1.SetFormat("yyyy-MM-dd");
	m_dttime2.SetFormat("yyyy-MM-dd");

	CTime time = CTime::GetCurrentTime();

	if(g_StartDate.GetYear() < 2000)
	{
		m_dttime1.SetTime(&time);
		m_dttime2.SetTime(&time);
	}
	else
	{
		m_dttime1.SetTime(&g_StartDate);
		m_dttime2.SetTime(&g_EndDate);
	}
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CSetPeriodDlg::OnOK()
{
	m_dttime1.GetTime(g_StartDate);
	m_dttime2.GetTime(g_EndDate);
	CDialog::OnOK();
}
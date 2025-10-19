// SetOptionAlarmDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetOptionAlarmDlg.h"

#include "SetAlarmDlg.h"
#include "SetMailDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetOptionAlarmDlg dialog


CSetOptionAlarmDlg::CSetOptionAlarmDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetOptionAlarmDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetOptionAlarmDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
}


void CSetOptionAlarmDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetOptionAlarmDlg)
	DDX_Control(pDX, IDC_TB_CTRL, m_TabCtrl);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetOptionAlarmDlg, CDialog)
	//{{AFX_MSG_MAP(CSetOptionAlarmDlg)
	ON_WM_CTLCOLOR()
	ON_WM_DESTROY()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetOptionAlarmDlg message handlers

HBRUSH CSetOptionAlarmDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	
	// TODO: Change any attributes of the DC here
	
	// TODO: Return a different brush if the default is not desired
	return hbr;
}

BOOL CSetOptionAlarmDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	SetWindowText(theApp.multiLang->GetTextItem(TDS_ENVIRONMENT_SETTINGS));

	m_TabCtrl.SetDlgPages(SET_OPTION_ALARM_TABCOUNT, true);
	m_TabCtrl.AddDlgPages(new CSetAlarmDlg, IDD_SET_ALARM, theApp.multiLang->GetTextItem(TDS_ALARM_OPTION_SETTING));
	m_TabCtrl.AddDlgPages(new CSetMailDlg, IDD_SET_MAIL, theApp.multiLang->GetTextItem(TDS_MAIL_OPTION_SETTING));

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

void CSetOptionAlarmDlg::OnDestroy() 
{
	CDialog::OnDestroy();
	
	// TODO: Add your message handler code here
	
}
